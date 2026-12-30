#!/usr/bin/env python3
"""Recreate the per-window CSV and tables from public results (standard library only).
python3 aws/web_tables.py local-state/run
"""
import csv
import json
import statistics as st
import sys
from pathlib import Path

NAMES = {"stock": "Stock", "deferopt": "Deferral", "defer5-base": "R5 on stock"}


def label(row):
    name = NAMES.get(row['arm'], row['arm'])
    for k, v in sorted(row.get('env', {}).items()):
        if k.startswith(("DOTNET_EventPipe", "DOTNET_EnableEventPipe")):
            continue  # Common instrumentation for the separate GC session
        k = k.rsplit('_', 1)[-1]
        name += " " + {"UnfairSemaphoreSpinLimit": "spin", "WorkerRequestDeferralMaxWorkItemUsec": "us",
                       "ForceMinWorkerThreads": "min", "ForceMaxWorkerThreads": "max",
                       "WorkerRequestDeferral": "level"}.get(k, k) + "=" + str(v)
    return name


def read(path):
    rows = list(map(json.loads, path.read_text().splitlines()))
    # Round one's x86 file log starts with an interrupted warm-up protocol.
    rows = rows[max(i for i, r in enumerate(rows) if r['type'] == 'begin'):]
    mode = rows[0]['config']['mode']
    return [dict(r, variant=label(r), db=mode) for r in rows if r['type'] == 'run']


def pct(n):
    return f"{100*n:.1f}%"


def cv(r):
    return st.pstdev(r['per_second']) / st.mean(r['per_second']) if sum(r['per_second']) else float("inf")


def cpu_us(r):
    return 1e6 * r['window_s'] * r['cpus'] / r['correct']


def switches(r):
    return r['window_s'] * r['vol_per_s'] / r['correct']


def suspect_switches(r):
    # A departed thread can disappear with its lifetime totals between the two /proc samples.
    return min(r['vol_per_s'], r['invol_per_s']) < 0 or any(min(v) < 0 for v in r['by_name'].values())


def flags(r):
    issues = []
    if r['dropped'] or r['errors'] or r['correct'] != r['offered']:
        issues.append('delivery')
    if r['rate'] and r['goodput'] < 0.99 * r['rate']:
        issues.append('rate')
    if cv(r) > 0.03:
        issues.append('CV')
    if r['ena_exceeded'] or any(r.get('client_ena', {}).values()):
        issues.append('ENA')
    if 'workers' in r:
        if r['server_ena_counters'] < 5 or len(r['client_ena']) < 5:
            issues.append('missing ENA')
        if max(r['client_mbps']) >= 3125:
            issues.append('bandwidth')
        if r['driver_cpus'] >= .8 * r['workers'] or r['db_cpus'] + r['driver_cpus'] >= .8 * 16:
            issues.append('client')
        if any(r[k] != r['lanes'] for k in ('reused_sockets', 'warm_sockets', 'drained_sockets')):
            issues.append('sockets')
    return issues


def record(session, r):
    # Service CPU time and switches use the server interval including barriers and drain.
    in_window = sum(r['per_second'])
    tail = r.get("tail")
    def share(key):
        return round(100 * tail[key + "_ns"] / tail["total_ns"], 3) if tail else None
    return dict(session=session, db=r['db'], seq=r['seq'], runtime=r['variant'], cpus_available=r['cores'] or 16,
                tag=r['tag'], mode=r['mode'], lanes=r['lanes'], k=r['k'], rate=r['rate'], seconds=r['seconds'],
                offered=r['offered'], admitted=r.get('admitted', r['offered'] - r['dropped']), correct=r['correct'],
                dropped=r['dropped'], errors=r['errors'], over_5ms=r['deadline_misses'], in_window=in_window,
                drain=r['correct'] - in_window, goodput=round(r['goodput'], 3), cv_pct=round(100 * cv(r), 3),
                service_cpus=r['cpus'], system_cpus=r['sys_cpus'], cpu_us_per_reply=round(cpu_us(r), 3),
                voluntary_per_reply=None if suspect_switches(r) else round(switches(r), 4),
                involuntary_per_reply=None if suspect_switches(r) else round(r['window_s'] * r['invol_per_s'] / r['correct'], 4),
                p50_us=r['p50'], p99_us=r['p99'], p999_us=r['p999'], due_release_p99_us=r.get('producer_us', {}).get('p99'),
                release_send_p99_us=r['dispatch_us']['p99'], send_validated_p99_us=r['service_us']['p99'],
                tail_producer_pct=share("producer"), tail_dispatch_pct=share("dispatch"), tail_exchange_pct=share("exchange"),
                driver_cpus=r['driver_cpus'], db_cpus=r.get('db_cpus'), driver_threads=r.get('workers'),
                client_rx_mbps=r.get('client_mbps', [None, None])[0], client_tx_mbps=r.get('client_mbps', [None, None])[1],
                reused=r.get('reused_sockets'), flags=" ".join(flags(r)), plan_sha256=r['plan_hash'], trace_sha256=r['trace_sha256'])


def table(headings, data):
    return ["| " + " | ".join(map(str, line)) + " |" for line in [headings, ["---"] + ["---:"]*(len(headings)-1), *data]] + [""]


def capacity(rows, workers=12):
    data = []
    cap = [r for r in rows if r['mode'] == 'capacity' and r.get("workers", 12) == workers]
    for n in sorted({r['cores'] for r in cap}, key=lambda n: n or 100):
        group = [r for r in cap if r['cores'] == n]
        for name in sorted({r['variant'] for r in group}, key=order):
            measurements = [r for r in group if r['variant'] == name]
            line = [name, n or "Default"]
            for lane in (32, 128, 512):
                vals = [r for r in measurements if r['lanes'] == lane]
                if vals:
                    line.append(f"{st.median(r['goodput'] for r in vals):,.0f} / {st.median(r['p99'] for r in vals)/1000:.2f}")
                else:
                    line.append('—')
            data.append(line)
    if not data:
        return []
    return [f"### Closed loop with {workers} driver workers", "", "Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. "
            "A dash marks an unmeasured combination.", ""] + table(['Runtime', 'CPUs', '32 lanes', '128 lanes', '512 lanes'], data)


def order(name):
    priority = list(NAMES.values())
    return (priority.index(name) if name in priority else len(priority), name)


def paired(session, runs):
    """Use the same rate and block for both members. Keep rejected pairs visible."""
    queued = [r for r in runs if r["mode"] == "queued"]
    for r in queued:
        if r["variant"] == "Stock":
            continue
        peers = [s for s in queued if s["variant"] == "Stock" and s["tag"] == r["tag"]
                 and s["k"] == r["k"] and s["plan_hash"] == r["plan_hash"]]
        if len(peers) != 1:
            raise ValueError("Expected exactly one matched stock window")
        s = peers[0]
        yield dict(session=session, db=r["db"], block=r["tag"], k=r["k"], rate=r["rate"],
                   variant=r["variant"], stock_seq=s["seq"], variant_seq=r["seq"],
                   stock_cpus=s["cpus"], variant_cpus=r["cpus"], cpu_change_pct=round(100*(r["cpus"]/s["cpus"]-1), 3),
                   stock_p99_us=s["p99"], variant_p99_us=r["p99"], p99_change_us=round(r["p99"]-s["p99"], 3),
                   stock_flags=" ".join(flags(s)), variant_flags=" ".join(flags(r)),
                   kept=not flags(s) and not flags(r))


def ladder(rows):
    data = []
    queued = [r for r in rows if r['mode'] == 'queued' and r['k'] is not None]
    if not queued:
        return []
    for k in sorted({r['k'] for r in queued}):
        group = [r for r in queued if r['k'] == k]
        for name in sorted({r['variant'] for r in group}, key=order):
            t = [r for r in group if r['variant'] == name]
            def median(field):
                return st.median(r[field] for r in t)
            sw = "—" if any(map(suspect_switches, t)) else f"{st.median(map(switches, t)):.2f}"
            data.append([name, f"{k:g}×", f"{median('rate'):,.0f}", len(t), f"{median('cpus'):.3f}", f"{median('sys_cpus'):.3f}",
                         f"{st.median(map(cpu_us, t)):.1f}", sw, f"{median('p50'):.0f}",
                         f"{median('p99'):.0f}", f"{median('p999'):.0f}", sum(r['deadline_misses'] for r in t)])
    return ["### Matched scheduled arrivals", "", "CPU and latency columns use the median of window values. "
            "The last column counts late validated replies across all windows in the cell. "
            "Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. "
            "Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. "
            "CPU comes from separate process counters.", ""] + table(
            ["Runtime", "Load", "Offered/s", "Windows", "Service CPUs", "Host CPUs", "CPU µs/reply", "Switches", "p50 µs",
             "p99 µs", "p99.9 µs", ">5 ms"], data)


def health(rows):
    data = []
    for mode in ('capacity', 'queued'):
        t = [r for r in rows if r['mode'] == mode]
        if not t:
            continue
        def total(field):
            return f"{sum(r[field] for r in t):,}"
        data.append([mode, len(t), total('offered'), f"{sum(r['offered'] - r['dropped'] for r in t):,}", total('correct'),
                     total('dropped'), total('errors'), total('deadline_misses'), f"{sum(sum(r['per_second']) for r in t):,}"])
    out = table(['Workload', 'Windows', 'Offered', 'Admitted', 'Correct', 'Dropped', 'Errors', '>5 ms', 'In window'], data)
    if 'client_mbps' in rows[0]:
        out += [f"Maximum driver and database usage were {max(r['driver_cpus'] for r in rows):.2f} and "
                f"{max(r['db_cpus'] for r in rows):.2f} CPUs. Client receive and transmit peaked at "
                f"{max(r['client_mbps'][0] for r in rows):,.0f} and {max(r['client_mbps'][1] for r in rows):,.0f} Mbit/s "
                f"over a window. The largest p99 producer delay was {max(r['producer_us']['p99'] for r in rows):.1f} µs.", ""]
    flagged = [f"{r['seq']} ({', '.join(flags(r))})" for r in rows if flags(r)]
    if flagged:
        out += ["The following window numbers warrant review for the reasons shown in parentheses. " + ", ".join(flagged) + ".", ""]
    else:
        out += ["All windows passed the listed screening checks.", ""]
    return out


def summarize(root):
    out = ["# Web service measurements on " + root.name, "", "See [all windows](windows.csv) for timing phases, "
           "per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag "
           "incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, "
           "client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. "
           "The link threshold screens against half the lower baseline across the two instance types.", ""]
    if (root / "link-server.json").exists() and (root / "link-client.json").exists():
        data = []
        for role in ("server", "client"):
            link = json.loads((root / f"link-{role}.json").read_text())
            data.append([f"[{role}](link-{role}.json)",
                         *(f"{st.median(link['gbps'][d]):.2f}" for d in ("client_to_server", "server_to_client")),
                         sum(link["ena"].values())])
        out += ["After the service stopped, eight parallel TCP flows measured burst throughput in each direction. "
                "These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. "
                "They are separate from the counters recorded during the HTTP runs.", ""]
        out += table(["Observer", "Toward server", "Toward client", "Allowance counter increase"], data)
    recs, pairs = [], []
    for f in sorted(root.glob("results-*.jsonl")):
        name = f.stem.removeprefix("results-")
        if "smoke" in name:
            continue
        runs = read(f)
        links = [f"[Controller rows]({f.name})"]
        for label, filename in (("Config", f"{name}.json"), ("Plan checks", f"{name}-plans.json")):
            if (root / filename).exists():
                links.append(f"[{label}]({filename})")
        out += [f"## {name.capitalize()}", "", " · ".join(links), ""]
        if name == "gc":
            out += ["All variants in this diagnostic used GC event tracing. "
                    "The separate GCDynamicAdaptationMode=0 controls disable dynamic adaptation. "
                    "The reference rate comes from the file configuration for this pair.", ""]
        out.extend(health(runs))
        for workers in sorted({r.get("workers", 12) for r in runs if r["mode"] == "capacity"}, reverse=True):
            out.extend(capacity(runs, workers))
        out.extend(ladder(runs))
        recs.extend(record(name, r) for r in runs)
        pairs.extend(paired(name, runs))
    if pairs:
        out += ["[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. "
                "Positive changes mean the candidate used more CPU or had higher p99. The kept column requires "
                "both windows to pass the screening checks.", ""]
    (root / "TABLES.md").write_text("\n".join(out).rstrip() + "\n")
    for name, data in (("windows.csv", recs), ("paired.csv", pairs)):
        if data:
            with (root / name).open('w', newline='') as f:
                writer = csv.DictWriter(f, fieldnames=data[0], lineterminator='\n')
                writer.writeheader()
                writer.writerows(data)


if __name__ == '__main__':
    for path in sys.argv[1:]:
        summarize(Path(path))
