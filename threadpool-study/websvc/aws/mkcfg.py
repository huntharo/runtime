#!/usr/bin/env python3
"""Generate a runtime comparison for ctl.py. Keep the config with the private run files."""
import argparse
import json
import time
from pathlib import Path


DEFERRAL = "deferopt+DOTNET_ThreadPool_WorkerRequestDeferral="
DEFAULT_CANDIDATE = DEFERRAL + "1"


def start(spec, cores=0):
    name, *flags = spec.split("+")
    env = dict(p.split("=", 1) for p in flags)
    # Lower CPU limits need more time for tiering even after throughput flattens.
    return [{"server": {"arm": name, "cores": cores, "env": env}},
            {"warm": {"lanes": 128, "seconds": 4, "min": 12 if cores in (1, 2) else 5, "max": 26}}]


def capacity(lanes, tag):
    return {"run": {"mode": "capacity", "lanes": lanes, "seconds": 6, "tag": tag, "workers": 12}}


def steps(mode, candidate, reference, scale, compare_modes=False):
    arms = ("stock", candidate)
    if reference is None:
        # Calibrate on stock alone unless the full closed-loop sweep was requested.
        limits = (1, 2, 4, 8, 16) if mode == "file" else (1, 16)
        for i, cores in enumerate(limits if scale else (1,)):
            order = arms if i % 2 == 0 else arms[::-1]
            for arm in order if scale else ("stock",):
                yield from start(arm, cores)
                for lanes in (32, 128, 512):
                    yield capacity(lanes, "cap")
        yield {"ref": {"name": "R1", "where": {"arm": "stock", "env": {}, "cores": 1, "tag": "cap"}}}
    else:
        yield {"set": {"name": "R1", "value": reference}}

    if compare_modes:
        # Rotate the outer pair between handlers and reverse the entire order below.
        arms = ("stock", DEFAULT_CANDIDATE, DEFERRAL + "0", DEFERRAL + "2")
        if mode == "net":
            arms = arms[2:] + arms[:2]

    # Give each runtime the full server and reverse the order in the second block.
    for block, order in enumerate((arms, arms[::-1])):
        for arm in order:
            yield from start(arm)
            for k in (0.25, 0.5, 1, 2, 4, 8):
                yield {"run": {"mode": "queued", "lanes": 256, "rate": f"R1*{k}", "k": k,
                               "seconds": 6, "tag": f"ladder{block}"}}
            for lanes in (128, 512):
                yield capacity(lanes, f"unrestricted{block}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("server")
    parser.add_argument("client")
    parser.add_argument("mode", choices=("file", "net"))
    comparison = parser.add_mutually_exclusive_group()
    comparison.add_argument("--compare-modes", action="store_true", help="Compare stock and deferral modes 1, 0 and 2")
    comparison.add_argument("--candidate", default=DEFAULT_CANDIDATE, help="Server runtime directory, optionally +DOTNET_NAME=value")
    calibration = parser.add_mutually_exclusive_group()
    calibration.add_argument("--reference", type=int, help="Reuse a stock one-CPU rate in requests/s")
    calibration.add_argument("--scale", action="store_true", help="Run the full capacity sweep during calibration")
    parser.add_argument("--stop-at", type=int, help="Hard cutoff for starting steps, in Unix seconds")
    args = parser.parse_args()
    if args.reference is not None and args.reference <= 0:
        parser.error("--reference must be positive")
    if args.candidate == "stock":
        parser.error("specify a distinct candidate")
    record = 4096 if args.mode == "file" else 2048
    budget = 2400 if args.scale else 820
    cfg = dict(server=args.server, source=args.client, mode=args.mode, record=record,
               db_addr=f"{args.client}:17833" if args.mode == "net" else "",
               routes=f"routes-{record}.json", driver="./crush-driver", workers=12, deadline_us=5000,
               results=f"results-{args.mode}.jsonl", keep=True, audit_client=True, budget_s=budget,
               stop_at=args.stop_at if args.stop_at is not None else int(time.time()) + budget,
               steps=list(steps(args.mode, args.candidate, args.reference, args.scale, args.compare_modes)))
    args.folder.mkdir(parents=True, exist_ok=True)
    (args.folder / f"{args.mode}.json").write_text(json.dumps(cfg) + "\n")


if __name__ == "__main__":
    main()
