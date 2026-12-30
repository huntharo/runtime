#!/usr/bin/env python3
"""Load-generator-side controller for the web service test. Runs on the client host, on its own.

  ctl.py CONFIG.json     appends one JSON row per step to results.jsonl next to the config

CONFIG: {"server": "10.x.x.x", "source": "10.x.x.y", "record": 4096, "mode": "file", "db_addr": "",
         "routes": "routes-4096.json", "driver": "./crush-driver", "workers": 12, "deadline_us": 5000,
         "stop_at": <unix time after which no new step starts>, "steps": [ ... ]}
Steps, run in order:
  {"server": {"arm": "stock", "cores": 4, "env": {}}}         start the service (cores 0 = no restriction)
  {"warm": {"lanes": 128, "seconds": 4, "min": 5, "max": 24, "tol": 0.03}}  closed-loop passes: at least min, then until throughput stops rising
  {"run": {"mode": "capacity", "lanes": 128, "seconds": 8, "tag": "cap"}}
  {"run": {"mode": "queued", "lanes": 256, "seconds": 10, "rate": 8000}}     or "rate": "R1*2"
  {"ref": {"name": "R1", "where": {"arm": "stock", "cores": 1, "tag": "cap"}, "agg": "max", "scale": 1.0}}
  {"perf": {"seconds": 5, "lanes": 128, "label": "..."}}       profile the service under closed-loop load
The driver (crush-driver measure) reports "warm", waits for "start", reports "drained", waits for "close", then
prints its summary. Server counters are read from the agent at "warm" and at "drained".
"""
import hashlib, json, os, socket, subprocess, sys, threading, time
from pathlib import Path

cfg = json.load(open(sys.argv[1]))
if "budget_s" in cfg:  # A later session in a chain gets its own interval under the same hard cutoff.
    cfg["stop_at"] = min(cfg.get("stop_at", 1e18), int(time.time()) + cfg["budget_s"])
HERE = os.path.dirname(os.path.abspath(sys.argv[1]))
OUT = open(os.path.join(HERE, cfg.get("results", "results.jsonl")), "a")
PREFIX = Path(OUT.name).stem + "-"
ROUTES = json.load(open(os.path.join(HERE, cfg["routes"])))
refs, rows, cur = {}, [], {}
seq = [0]


def emit(row):
    row["at"] = round(time.time(), 3)
    rows.append(row)
    OUT.write(json.dumps(row) + "\n")
    OUT.flush()
    short = {k: row[k] for k in ("type", "arm", "cores", "mode", "lanes", "rate", "goodput", "cpus", "sys_cpus", "p50", "p99", "error", "name", "value") if k in row}
    print(time.strftime("%H:%M:%S"), json.dumps(short), flush=True)


def agent(req, timeout=60):
    with socket.create_connection((cfg["server"], 17832), timeout=timeout) as s:
        s.sendall((json.dumps(req) + "\n").encode())
        out = json.loads(s.makefile().readline())
    if not out.get("ok"):
        raise RuntimeError("agent: " + str(out.get("error")))
    return out


def delta(a, b):
    dt = (b["t_ns"] - a["t_ns"]) / 1e9
    busy = lambda s: sum(v for k, v in s["sys"].items() if k not in ("idle", "iowait"))
    names = {}
    for name, v in b["by_name"].items():
        u = a["by_name"].get(name, [0, 0, 0, 0, 0])
        d = [v[0], round((v[1] - u[1]) / dt, 3), round((v[2] - u[2]) / dt, 3), round((v[3] - u[3]) / dt), round((v[4] - u[4]) / dt)]
        if d[1] + d[2] >= 0.005 or d[3] > 50:
            names[name] = d  # threads, user CPUs, kernel CPUs, voluntary switches/s, involuntary switches/s
    return {"window_s": round(dt, 3), "cpus": round((b["utime"] + b["stime"] - a["utime"] - a["stime"]) / dt, 3),
            "user_cpus": round((b["utime"] - a["utime"]) / dt, 3), "kernel_cpus": round((b["stime"] - a["stime"]) / dt, 3),
            "sys_cpus": round((busy(b) - busy(a)) / dt, 3), "softirq_cpus": round((b["sys"]["softirq"] + b["sys"]["irq"] - a["sys"]["softirq"] - a["sys"]["irq"]) / dt, 3),
            "steal_cpus": round((b["sys"]["steal"] - a["sys"]["steal"]) / dt, 3),
            "vol_per_s": round((b["vol"] - a["vol"]) / dt), "invol_per_s": round((b["invol"] - a["invol"]) / dt), "threads": b["threads"], "rss_mb": b["rss_kb"] // 1024,
            "ena_exceeded": {k: b["ena"][k] - a["ena"].get(k, 0) for k in b["ena"] if "exceeded" in k and b["ena"][k] != a["ena"].get(k, 0)}, "by_name": names}


def client_snapshot():
    # Read client counters outside the service CPU interval. Only retain counts, never peer identities.
    iface = next(l.split()[0] for l in open("/proc/net/route") if l.split()[1] == "00000000")
    dest = socket.inet_aton(cfg["server"])[::-1].hex().upper() + f":{17831:04X}"
    ports = {r[1] for r in (l.split() for l in open("/proc/net/tcp")) if r[2] == dest and r[3] == "01"}
    byte_counts = [int(Path(f"/sys/class/net/{iface}/statistics/{d}_bytes").read_text()) for d in ("rx", "tx")]
    db_ticks = 0
    if cfg.get("mode") == "net":
        pid = int(Path(HERE, "dbstub.pid").read_text())
        db_ticks = sum(map(int, Path(f"/proc/{pid}/stat").read_text().split()[13:15]))
    ena = {}
    for line in subprocess.check_output(["sudo", "-n", "ethtool", "-S", iface], text=True).splitlines():
        if "allowance_exceeded" in line:
            k, v = line.split(":")
            ena[k.strip()] = int(v)
    return time.monotonic(), ports, byte_counts, db_ticks, ena


def client_delta(start, end):
    dt = end[0] - start[0]
    return dict(warm_sockets=len(start[1]), drained_sockets=len(end[1]), reused_sockets=len(start[1] & end[1]),
                client_mbps=[round((b - a) * 8e-6 / dt, 3) for a, b in zip(start[2], end[2])],
                db_cpus=round((end[3] - start[3]) / os.sysconf("SC_CLK_TCK") / dt, 3),
                client_ena={k: v - start[4][k] for k, v in end[4].items()})


def measure(mode, lanes, seconds, rate=0, warmup_ms=1000, keep=False, workers=None):
    seq[0] += 1
    plan = {"mode": mode, "lanes": lanes, "rate": rate, "seconds": seconds, "warmup_ms": warmup_ms, "burst": 1,
            "deadline_us": cfg.get("deadline_us", 5000), "workers": workers or cfg.get("workers", 12), "routes": ROUTES, "seed": 20261229}
    plan_path, trace = os.path.join(HERE, f"plans/{PREFIX}{seq[0]:04d}.json"), os.path.join(HERE, f"traces/{PREFIX}{seq[0]:04d}.bin")
    json.dump(plan, open(plan_path, "w"))
    err = open(os.path.join(HERE, "driver.err"), "w+")
    p = subprocess.Popen([cfg["driver"], "measure", plan_path, trace, cfg["source"], f"{cfg['server']}:17831"],
                         stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=err, text=True, bufsize=1)
    killer = threading.Timer(seconds + warmup_ms / 1000 + 45, p.kill)
    killer.start()
    try:
        def stage(name):
            line = p.stdout.readline()
            if not line:
                err.seek(0)
                raise RuntimeError("driver: " + err.read()[-300:].strip().replace("\n", " | "))
            row = json.loads(line)
            if name and row.get("stage") != name:
                raise RuntimeError(f"driver said {line.strip()[:200]} instead of {name}")
            return row
        warm = stage("warm")
        c0 = client_snapshot() if cfg.get("audit_client") else None
        s0 = agent({"op": "snap"})
        p.stdin.write("start\n"); p.stdin.flush()
        drained = stage("drained")
        s1 = agent({"op": "snap"})
        c1 = client_snapshot() if c0 else None
        p.stdin.write("close\n"); p.stdin.flush()
        total = stage(None)["total"]
        if p.wait(30):
            raise RuntimeError("driver exited unsuccessfully after drain")
    finally:
        killer.cancel()
        if p.poll() is None:
            p.kill()
    out = {"seq": seq[0], "plan_hash": warm["plan_hash"], "mode": mode, "lanes": lanes, "rate": rate, "seconds": seconds,
           "goodput": total["goodput"], "offered": total["offered"], "correct": total["correct"], "errors": total["errors"], "dropped": total["dropped"],
           "deadline_misses": total["deadline_misses"], "per_second": total["per_second"],
           "latency_us": total["due_validated_us"], "service_us": total["send_validated_us"], "dispatch_us": total["release_send_us"],
           "driver_cpus": round((drained["user_us"] + drained["sys_us"]) * 1000 / drained["elapsed_ns"], 3), "drained_s": round(drained["elapsed_ns"] / 1e9, 3)}
    lat = total["due_validated_us"] or {}
    out.update(p50=lat.get("p50"), p99=lat.get("p99"), p999=lat.get("p999"))
    out.update(delta(s0, s1))
    out.update(workers=plan["workers"], admitted=total.get("admitted", total["offered"] - total["dropped"]),
               producer_us=total.get("due_release_us"),
               server_ena_counters=sum("exceeded" in k for k in s1["ena"]))
    if c0:
        out.update(client_delta(c0, c1))
    if keep:
        Path(HERE, f"plans/{PREFIX}{seq[0]:04d}.total").write_text(json.dumps(total))
    try:
        size = os.path.getsize(trace)
        h = hashlib.sha256()
        with open(trace, "rb") as f:
            for chunk in iter(lambda: f.read(1 << 22), b""):
                h.update(chunk)
        out.update(trace_bytes=size, trace_sha256=h.hexdigest())
        if not keep:
            os.remove(trace)
    except OSError:
        if keep:
            raise
    return out


def resolve(rate):
    if isinstance(rate, str):
        name, _, k = rate.partition("*")
        return max(1, int(refs[name] * float(k or 1)))
    return int(rate)


def step(s):
    kind, a = next(iter(s.items()))
    base = {"arm": cur.get("arm"), "cores": cur.get("cores"), "env": cur.get("env"), "tag": a.get("tag") if isinstance(a, dict) else None}
    if kind == "server":
        cur.clear(); cur.update(arm=a["arm"], cores=a.get("cores", 0), env=a.get("env") or {})
        r = agent({"op": "start", "arm": a["arm"], "cores": a.get("cores", 0), "env": a.get("env") or {}, "record": cfg["record"],
                   "mode": cfg.get("mode", "file"), "db_addr": cfg.get("db_addr", "")})
        emit({"type": "server", "arm": a["arm"], "cores": a.get("cores", 0), "env": a.get("env") or {}, **{k: r[k] for k in ("pid", "info", "cmd", "irq_cpus", "irqs", "affinity")}})
    elif kind == "warm":
        best, flat, passes = 0.0, 0, []
        for i in range(a.get("max", 20)):
            r = measure("capacity", a.get("lanes", 128), a.get("seconds", 4), warmup_ms=300)
            passes.append(round(r["goodput"]))
            flat = flat + 1 if r["goodput"] <= best * (1 + a.get("tol", 0.03)) else 0
            best = max(best, r["goodput"])
            if i + 1 >= a.get("min", 3) and flat >= 2:
                break
        emit({"type": "warm", **base, "passes": passes, "goodput": passes[-1]})
    elif kind == "run":
        rate = resolve(a.get("rate", 0))
        if a["mode"] != "capacity" and "limit" in a and rate > refs.get(a["limit"], 1e12):
            emit({"type": "skip", **base, "mode": a["mode"], "rate": rate, "error": f"above {a['limit']}={refs.get(a['limit'])}"})
            return
        r = measure(a["mode"], a["lanes"], a["seconds"], rate, a.get("warmup_ms", 1000),
                    a.get("keep", cfg.get("keep", False)), a.get("workers"))
        emit({"type": "run", **base, "k": a.get("k"), **r})
    elif kind == "ref":
        w = a["where"]
        vals = [r["goodput"] for r in rows if r.get("type") == "run" and all(r.get(k) == v for k, v in w.items())]
        v = (max(vals) if a.get("agg", "max") == "max" else sorted(vals)[len(vals) // 2]) * a.get("scale", 1.0)
        refs[a["name"]] = v = int(v) if "value" not in a else a["value"]
        emit({"type": "ref", "name": a["name"], "value": v, "from": len(vals)})
    elif kind == "set":
        refs[a["name"]] = a["value"]
        emit({"type": "ref", "name": a["name"], "value": a["value"], "from": 0})
    elif kind == "perf":
        t = threading.Thread(target=lambda: measure(a.get("mode", "capacity"), a.get("lanes", 128), a.get("seconds", 5) + 4, resolve(a.get("rate", 0)), warmup_ms=300))
        t.start(); time.sleep(2.5)
        r = agent({"op": "perf", "seconds": a.get("seconds", 5), "rows": a.get("rows", 70)}, timeout=90)
        t.join()
        emit({"type": "perf", **base, "label": a.get("label"), "mode": a.get("mode", "capacity"), "rate": resolve(a.get("rate", 0)), "report": r["report"]})


os.makedirs(os.path.join(HERE, "plans"), exist_ok=True)
os.makedirs(os.path.join(HERE, "traces"), exist_ok=True)
emit({"type": "begin", "config": {k: v for k, v in cfg.items() if k != "steps"}, "steps": len(cfg["steps"])})
for n, s in enumerate(cfg["steps"]):
    if time.time() > cfg.get("stop_at", 1e18):
        emit({"type": "stopped", "error": f"deadline reached before step {n} of {len(cfg['steps'])}"})
        break
    for attempt in (1, 2):
        try:
            step(s)
            break
        except Exception as e:
            emit({"type": "error", "arm": cur.get("arm"), "cores": cur.get("cores"), "step": s, "attempt": attempt, "error": f"{type(e).__name__}: {e}"[:400]})
            time.sleep(1)
            if "server" in s or "ref" in s:
                break
try:
    agent({"op": "stop"})
except Exception:
    pass
emit({"type": "end"})
