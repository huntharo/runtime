#!/usr/bin/env python3
"""Server-side agent for the web service test. Runs as root on the server host.

Listens on TCP 17832 (reachable only from the load generator through a temporary security group).
One JSON object per line in, one per line out. It can only start/stop the test service from a fixed
directory layout, pin it and the network interrupts to the first N processors, and report counters.

  {"op":"start","arm":"stock","cores":4,"record":4096,"mode":"file","db_addr":"","env":{"DOTNET_x":"1"}}
  {"op":"snap"}    process and system CPU, context switches, per-thread-name CPU, network allowance counters
  {"op":"perf","seconds":5}   sampled profile of the service (needs perf installed)
  {"op":"stop"}

Layout under the directory holding this file: roots/<arm>/dotnet, app/ordersvc.dll, data/orders-<record>.db, logs/
"""
import glob, json, os, re, socketserver, subprocess, sys, time, urllib.request

BASE = os.path.dirname(os.path.abspath(__file__))
PORT, SERVICE_PORT = 17832, 17831
TICK = os.sysconf("SC_CLK_TCK")
NCPU = os.cpu_count()
state = {"proc": None, "n": 0, "irq_cores": None}


def sh(cmd):
    return subprocess.run(cmd, shell=True, capture_output=True, text=True).stdout


def nic():
    return sh("ip -o route get 192.0.2.1").split(" dev ")[1].split()[0]


def nic_irqs():
    dev, out = nic(), []
    for line in open("/proc/interrupts"):
        parts = line.split()
        if parts and parts[0].rstrip(":").isdigit() and (dev in parts[-1] or "ena" in parts[-1].lower()):
            out.append(int(parts[0].rstrip(":")))
    return out


def pin_irqs(cores):
    """Network interrupts round-robin over the first `cores` processors, so the kernel's share of the
    request path stays inside the processors the service may use."""
    subprocess.run("systemctl stop irqbalance 2>/dev/null", shell=True)
    done = {}
    for i, irq in enumerate(nic_irqs()):
        cpu = i % cores
        try:
            open(f"/proc/irq/{irq}/smp_affinity_list", "w").write(str(cpu))
            done[irq] = cpu
        except OSError as e:
            done[irq] = f"failed: {e}"
    state["irq_cores"] = cores
    return done


def stop():
    p = state["proc"]
    if p and p.poll() is None:
        p.terminate()
        try:
            p.wait(8)
        except subprocess.TimeoutExpired:
            p.kill()
            p.wait()
    state["proc"] = None


def start(req):
    stop()
    arm = req["arm"]
    root = os.path.join(BASE, "roots", arm)
    if not re.fullmatch(r"[A-Za-z0-9_.-]+", arm) or not os.path.exists(os.path.join(root, "dotnet")):
        raise ValueError(f"unknown arm {arm}")
    cores, record = int(req.get("cores") or 0), int(req["record"])
    env = {k: v for k, v in os.environ.items() if not k.startswith(("DOTNET_", "COMPlus_", "ASPNETCORE_"))}
    extra = {str(k): str(v) for k, v in (req.get("env") or {}).items()}
    if any(not k.startswith("DOTNET_") for k in extra):
        raise ValueError("only DOTNET_ settings may be passed")
    env.update(extra)
    env.update(ASPNETCORE_URLS=f"http://0.0.0.0:{SERVICE_PORT}", DOTNET_ROOT=root, HOME="/root",
               ORDERSVC_DB=os.path.join(BASE, "data", f"orders-{record}.db"), ORDERSVC_RECORD_BYTES=str(record),
               ORDERSVC_DB_MODE=req.get("mode", "file"), ORDERSVC_DB_ADDR=req.get("db_addr", ""))
    irqs = pin_irqs(cores or NCPU)
    cmd = [os.path.join(root, "dotnet"), os.path.join(BASE, "app", "ordersvc.dll")]
    if cores:
        cmd = ["taskset", "-c", f"0-{cores - 1}"] + cmd
    state["n"] += 1
    log = open(os.path.join(BASE, "logs", f"server-{state['n']:03d}-{arm}-c{cores}.log"), "w")
    state["proc"] = p = subprocess.Popen(cmd, env=env, stdout=log, stderr=subprocess.STDOUT, cwd=BASE)
    info, deadline = None, time.time() + 30
    while time.time() < deadline and p.poll() is None:
        try:
            info = json.load(urllib.request.urlopen(f"http://127.0.0.1:{SERVICE_PORT}/info", timeout=1))
            break
        except Exception:
            time.sleep(0.1)
    if info is None:
        stop()
        raise RuntimeError("service did not start: " + open(log.name).read()[-600:])
    return {"pid": p.pid, "info": info, "cmd": cmd[:-2] + ["dotnet", "ordersvc.dll"], "env": extra, "irq_cpus": sorted(set(map(str, irqs.values()))),
            "irqs": len(irqs), "affinity": sh(f"taskset -cp {p.pid}").strip().split(": ")[-1]}


def snap():
    p = state["proc"]
    if not p or p.poll() is not None:
        raise RuntimeError("service is not running")
    pid, t = p.pid, time.monotonic_ns()
    st = open(f"/proc/{pid}/stat").read().rsplit(")", 1)[1].split()
    by_name, vol, invol = {}, 0, 0
    for task in glob.glob(f"/proc/{pid}/task/*"):
        try:
            raw = open(task + "/stat").read()
            name = raw[raw.index("(") + 1:raw.rindex(")")]
            f = raw.rsplit(")", 1)[1].split()
            v = i = 0
            for line in open(task + "/status"):
                if line.startswith("voluntary_ctxt_switches"):
                    v = int(line.split()[1])
                elif line.startswith("nonvoluntary_ctxt_switches"):
                    i = int(line.split()[1])
        except (OSError, ValueError):
            continue
        name = re.sub(r"[-\d]+$", "", name).strip() or name
        b = by_name.setdefault(name, [0, 0.0, 0.0, 0, 0])
        b[0] += 1; b[1] += int(f[11]) / TICK; b[2] += int(f[12]) / TICK; b[3] += v; b[4] += i
        vol += v; invol += i
    cpu = [int(x) / TICK for x in open("/proc/stat").readline().split()[1:9]]
    ena = {}
    for line in sh(f"ethtool -S {nic()}").splitlines():
        if "allowance_exceeded" in line or "allowance_available" in line:
            k, v = line.split(":")
            ena[k.strip()] = int(v)
    rss = next((int(line.split()[1]) for line in open(f"/proc/{pid}/status") if line.startswith("VmRSS")), 0)
    return {"t_ns": t, "pid": pid, "utime": int(st[11]) / TICK, "stime": int(st[12]) / TICK, "threads": int(st[17]), "vol": vol, "invol": invol,
            "rss_kb": rss, "sys": dict(zip(["user", "nice", "system", "idle", "iowait", "irq", "softirq", "steal"], cpu)),
            "by_name": by_name, "ena": ena, "snap_ms": (time.monotonic_ns() - t) / 1e6}


def perf(req):
    p = state["proc"]
    seconds = min(int(req.get("seconds", 5)), 20)
    data = os.path.join(BASE, "logs", "perf.data")
    r = subprocess.run(f"perf record -F 499 -g -o {data} -p {p.pid} -- sleep {seconds} 2>&1 | tail -2; "
                       f"perf report -i {data} --stdio --no-children --sort comm,dso,symbol 2>/dev/null | grep -v '^$' | grep -v '^#' | grep '%' | head -{int(req.get('rows', 70))}",
                       shell=True, capture_output=True, text=True)
    return {"report": r.stdout[-12000:], "err": r.stderr[-500:]}


class Handler(socketserver.StreamRequestHandler):
    def handle(self):
        for line in self.rfile:
            try:
                req = json.loads(line)
                op = req.get("op")
                out = start(req) if op == "start" else snap() if op == "snap" else perf(req) if op == "perf" else (stop() or {}) if op == "stop" else None
                if out is None:
                    raise ValueError("unknown op")
                out["ok"] = True
            except Exception as e:  # report every failure to the caller
                out = {"ok": False, "error": f"{type(e).__name__}: {e}"}
            self.wfile.write((json.dumps(out) + "\n").encode())
            self.wfile.flush()


if __name__ == "__main__":
    os.makedirs(os.path.join(BASE, "logs"), exist_ok=True)
    socketserver.ThreadingTCPServer.allow_reuse_address = True
    with socketserver.ThreadingTCPServer(("0.0.0.0", int(sys.argv[1]) if len(sys.argv) > 1 else PORT), Handler) as server:
        server.serve_forever()
