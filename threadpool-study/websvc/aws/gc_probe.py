#!/usr/bin/env python3
"""Stage a separate GC diagnostic on the existing client after the file run.
Usage: python3 aws/gc_probe.py local-state/PAIR GUEST_EPOCH_SECONDS

The driver and app are untouched. An extra client timestamp before release and
EventPipe on the server let us compare request tails with GC suspensions.
"""
from pathlib import Path
import json
import sys

from mkcfg import DEFAULT_CANDIDATE, start

TRACE = {"DOTNET_EnableEventPipe": "1", "DOTNET_EventPipeRundown": "0",
         "DOTNET_EventPipeConfig": "Microsoft-Windows-DotNETRuntime:1:4",
         "DOTNET_EventPipeOutputPath": "gc-{pid}.nettrace"}
FIXED = "+DOTNET_GCDynamicAdaptationMode=0"


def config(root, now):
    cfg = json.loads((root / "file.json").read_text())
    remaining = cfg["stop_at"] - now
    if remaining < 84:
        return None
    ref, = [r["value"] for r in map(json.loads, (root / "results-file.jsonl").open())
            if r["type"] == "ref" and r["name"] == "R1"]
    steps = [{"set": {"name": "R1", "value": ref}}]
    order = ["stock", DEFAULT_CANDIDATE]
    if root.name.startswith("a"):
        order.reverse()
    if remaining >= 155:
        order += [s + FIXED for s in order[::-1]]
    for spec in order:
        server, warm = start(spec)
        server["server"]["env"].update(TRACE)
        steps.extend([server, warm, {"run": {"mode": "queued", "rate": "R1*1", "k": 1, "lanes": 256,
                                             "seconds": 6, "tag": "ladder0"}}])
    return dict(cfg, steps=steps, results="results-gc.jsonl", budget_s=remaining)


def clock_controller():
    source = Path(__file__).with_name("ctl.py").read_text()
    mark = '        p.stdin.write("start\\n"); p.stdin.flush()'
    after = '    out.update(delta(s0, s1))'
    if source.count(mark) != 1 or source.count(after) != 1:
        raise ValueError("controller release point changed")
    return source.replace(mark, '        start_ns = time.time_ns()\n' + mark).replace(
        after, after + '\n    if keep:\n        Path(HERE, f"release-{seq[0]}.txt").write_text(str(start_ns))')


if __name__ == "__main__":
    folder = Path(sys.argv[1])
    result = config(folder, int(sys.argv[2]))
    if result is not None:
        (folder / "gc.json").write_text(json.dumps(result))
        (folder / "ctl-gc.py").write_text(clock_controller())
        print((len(result["steps"]) - 1) // 3, "GC diagnostic windows")
    else:
        print("Insufficient time for the supplementary GC observations")
