# Original web service measurement procedure

This records the commands used during the study. The source files, historical patches and private run state referenced below are excluded from the archive. Use the [two-runtime harness](https://github.com/huntharo/runtime/pull/2) to compare stock and standalone deferral.

Start in `threadpool-study/websvc`. The [web report](../../REPORT-web.md) explains interpretation. [Round 2 results](../../results/web-round2/) contain the exact step lists and per-window data. The public configuration omits deployment fields and absolute cutoffs.

## Offline

Each result directory corresponds to a distinct pair. Keep them separate when aggregating. From `threadpool-study/websvc`, use Python 3.10 or later. Only the chart command needs Matplotlib.

```sh
results=../results/web-round2
python3 aws/test_analysis.py
python3 aws/web_tables.py "$results"/{x2,a2,x3,a3,x4,a4,x5,a5,x6,a6}
python3 aws/overview.py "$results"
python3 aws/tails.py "$results"
python3 aws/thresholds.py "$results"
python3 aws/compare.py "$results"
python3 aws/compare.py "$results" x4 a4
python3 aws/compare.py "$results" x5 a5
python3 aws/controls.py "$results"
python3 aws/sensitivity.py "$results"
python3 aws/charts.py "$results"
```

The overview checks public digests and counts. The comparisons use seven variants in the primary test and five in each of the two validation tests. The sensitivity results show all observations, including flagged settings. Use `python3 aws/report.py ../results/web-round2/x2/results-file.jsonl` to see pass-by-pass warm-up and individual fixed-rate windows.

On the original controller, `python3 aws/audit_traces.py local-state/x2 smoke netsmoke file net` replays the private CT01 data using NumPy. Add any extra session names as arguments. It checks file and plan digests, arrival times, outcome counts, in-window throughput, expected response byte totals, percentiles and deadline misses. The independent checker sees the driver's recorded verdicts. The live driver checks the body bytes.

`python3 aws/thresholds.py "$results" --traces local-state` repeats the trace audit for all fixed-rate file and socket windows and counts validated replies strictly over 1, 2 and 5 ms from the scheduled arrival. The first two thresholds are retrospective. Without `--traces` the command runs offline using each pair's `latency-counts.csv`. It checks the count order, configured 5 ms misses, bounds from the recorded percentiles, trace digests and block identities. The public summaries alone do not contain enough information to recalculate an arbitrary new threshold.

## New measurements

A new run needs its own authorization, budget, dedicated two-host checkout, private state and unique launch tokens. Follow the fleet runbook and handoff for placement and the `lab.sh` helpers. Use the approved region and On-Demand type for both roles. Verify the matching account, two distinct guests, private addresses, boot IDs, disks and common subnet and AZ before measuring. Only the temporary peer groups may provide access. Reserve time to copy the data, shut down the exact hosts, remove both peer groups, check the disks and shared ingress, then release the reservation.

Use the base and patches from the report. Verify the architecture-specific bundle and service archive before use, plus the installed CoreLib, native support library, driver and database stub hashes. Use `setup-server.sh 4096 2048` on the server. On the client, install the matching `crush-driver`, `dbstub`, `gen.py` and `ctl.py` together. From that directory, generate and verify the same data as the server. Record the stub PID to enable the CPU counter.

```sh
python3 gen.py data 4096 4096
python3 gen.py data 2048 4096
cp data/routes-*.json .
nohup ./dbstub data/orders-2048.db 2048 "$CLIENT_PRIVATE:17833" >dbstub.log 2>&1 </dev/null &
echo $! >dbstub.pid
```

The client variable in this example denotes the guest's private interface. Access is through SSM. The original stub listened on all interfaces behind the peer rule. The real HTTP load must originate from the separate client. The server agent's startup check is only a readiness query.

On the controller create a new private directory and run the following with private variables filled from the verified placement. The last argument is the earlier EC2 launch time in ISO 8601 format.

```sh
python3 aws/round2.py "$PAIR_DIR" "$SERVER_PRIVATE" "$CLIENT_PRIVATE" "$FIRST_LAUNCH"
```

The helper generates `smoke.json`, `file.json` and `net.json`. The file smoke uses three short windows on stock, the enabled upstream draft and revision 3 with spin disabled. The supplementary `netsmoke.json` is a separate two-step launch and 4,000/s request check using the socket configuration. Its redacted form is under each pair directory. Supply the same private fields and cutoff as for `net.json`. Check plans against Crush Test Dev MCP using the generated routes and the parameters in the corresponding `*-plans.json` file. Use the numeric profile fields with `routes`, omitting `record` and `sha256` when passing the plan to `crush_test_check`.

Copy the configs to the client and run each with `python3 ctl.py CONFIG.json` from that directory. After verifying both smokes, run file then socket in sequence. The client enforces the earlier of the per-session budget from process start and 55 minutes from first launch. Do not launch another controller until the previous one has exited. Only with enough time left after both sessions, `python3 aws/recheck.py "$PAIR_DIR" "$GUEST_NOW"` generates a reversed one-CPU repeat. The second argument is the guest epoch in seconds.

For the follow-up pairs x3 and a3 run `python3 aws/knobs.py "$PAIR_DIR"` after config generation and before upload. This changes the test matrix and uses six-second measurements for both load types. The file workload includes runs with a worker cap. Only the service environment changes for these, and the server's info endpoint reports the effective worker limits. Eight-worker driver measurements are separate closed-loop controls.

For an independent burst bandwidth check, stop both HTTP controllers and the application. Check that the service port is free and spread the network interrupts back over 16 CPUs with `agent.pin_irqs(16)` on the server. Use the same peer rule. Start `python3 link.py server "$SERVER_PRIVATE" "$CLIENT_PRIVATE"` there. On the client run `python3 link.py client "$CLIENT_PRIVATE" "$SERVER_PRIVATE"`. Preserve each side's output as `link-server.json` or `link-client.json` in private state. Each side measures the same traffic. Do not sum the two rates. This is a short transfer, so it cannot establish a sustained bandwidth ceiling.

## Checkpoints and export

Copy `results-SESSION.jsonl` with `h_get` repeatedly during each run. Read only complete lines. For every completed run of sequence number N, use the session filename without `.jsonl`, a dash and N padded to four digits as the stem. Pull `traces/STEM.bin`, `plans/STEM.json` and `plans/STEM.total` from the client's working directory. Check the trace digest before treating that window as saved. Also save both route files, setup and controller logs, server hashes and system info, build manifests, archive hashes and matching fixture hashes. The controller deletes warm-up traces. Never publish private state, raw traces or guest identities.

For each session save the parameters of each distinct verified plan, with `record` and the returned digest in place of its routes, as a JSON list in `mcp-SESSION.json`. Run `python3 aws/export_results.py "$PAIR_DIR" "$PUBLIC_DIR" smoke netsmoke file net`, adding any extra session names. It requires complete ordered runs, replays the traces, verifies the plan receipts and removes private fields. Independently scan the files before committing. A partial session should be preserved privately and investigated, never presented as a complete block.

## Optional GC diagnostics

When the tuning pair has enough time after the socket session, use `python3 aws/gc_probe.py "$PAIR_DIR" "$GUEST_NOW"`. The helper uses the measured file R1. It needs at least 84 seconds left for two fresh processes and 155 seconds for four. It writes a separate controller with a UTC timestamp just before signaling the driver, plus a session file. Verify time synchronization on both guests. Copy `gc.json` and `ctl-gc.py` to the client. Run `python3 ctl-gc.py gc.json` once. Export as for other sessions. For each run with sequence number N, copy `release-N.txt` from the client. From the server take only the trace corresponding to that service process, name it `gc-N.nettrace` locally and verify the digests. Keep these files private.

With the .NET SDK selected by the reader's global.json, build in `../gc-reader` using `dotnet build -c Release`. Back in websvc, run the following against the private traces and the exported pair directory.

```sh
dotnet ../gc-reader/bin/Release/net8.0/gc-reader.dll "$PAIR_DIR"/gc-*.nettrace
python3 aws/gc_metrics.py "$PAIR_DIR" "$PUBLIC_DIR"
```

The first command records UTC microseconds for GC events in private files. It fails on lost events. The second compares each request's send-to-validation interval with GC suspension through restart, allowing 1 ms at both ends for the event clock origin and release marker. It also shifts the request starts by 7 ms modulo the measured duration as a control. Only the aggregate overlap counts, relative durations and file digests go into `gc-overlap.csv`. The last percentile comprises the slowest 1% by due-to-validation time, rounded up. These diagnostics are separate from the primary results.

## Rebuilding the candidate

Revisions 4 and 5 are independent managed CoreLib diffs from the same study base. Each includes the adaptive spin patch. Generate them at the repository root.

```sh
git diff --abbrev=11 9dc8f5c93b2838af1b63d5c410698d6df3951b28 3e60b5c6783 -- src/libraries/System.Private.CoreLib >threadpool-study/websvc/local-state/defer4.patch
git diff --abbrev=11 9dc8f5c93b2838af1b63d5c410698d6df3951b28 156a6d4d1ac -- src/libraries/System.Private.CoreLib >threadpool-study/websvc/local-state/defer5.patch
```

Use a separately checked-out single On-Demand 8xlarge build guest in the same family and region. No benchmark guests may be in use by this study in that region. Use the same launch and cleanup helpers. For the first x86 validation bundle, use only the first patch. For the combined bundle, send both patches in the same build session. Send the patch files to `~/in/patches/` and the build script to `~/in/`. Run it there with Bash. Compare the input digests, copy `extra.tar.zst` and `extra.sha` back, verify and close the guest and checkout. Run `bash aws/repack.sh ORIGINAL_DIR EXTRA_DIR OUTPUT_DIR ARCH` from websvc. The helper adds candidate and repeat stock libraries to a copy of the original bundle. Check all original digests and the new manifest. Use `python3 aws/confirm.py "$PAIR_DIR"` on freshly generated primary configs to compare R4 against R3. For the R5 versus R4 comparison, append `5` to the command and use the combined bundle. Switch the socket smoke to the same candidate. Recheck the short-width result in reverse order only if sufficient time remains.

The validation sessions use six-second windows, two fixed-rate blocks in opposite order for each database and the original 128- and 512-lane unrestricted tests after the first block. The file calibration runs all four default variants on one, two and four processors. At wider settings and for sockets it compares stock with the candidate. The draft runs with both features enabled in the unrestricted tests.

## Eight-CPU and spin controls

On a fresh pair use the combined R5 bundle and the same original `round2.py` generation step. Run `python3 aws/spincheck.py local-state/x6 ../results/web-round2/x5` for x86 or `python3 aws/spincheck.py local-state/a6 ../results/web-round2/a5` on Arm. Keep the same candidate in the socket smoke. The controller gets 37 minutes after the first launch, including setup. Close the hosts immediately after export, boot verification and the idle link check.

The fixed rates reuse the preceding R5 pair's stock one-CPU reference for each mode. They leave all 16 CPUs available. Each block uses fresh service processes, keeps the same within-process order and reverses the order of the five runtime settings between blocks. The file sweep uses eight CPUs and each of 32, 128 and 512 connections. The socket control uses unrestricted affinity and 128 connections immediately after the 4× fixed-rate window. The earlier R5 pair had also run 8× before this point. Compare variants within the new pair. The offline control script checks the driver plan hashes against the earlier pair. The paired CSV uses default stock as the baseline, and the controls table also compares each setting to stock with zero spin.

## Local functional checks

The five library suites use a previously built Release testhost and test assemblies as described in the handoff. The [mode checks](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/deferral-check/Program.cs) use separate processes for each worker request mode and processor count. On the Mac, from the repository root, after installing each matching testhost under `artifacts/tp-arms`, run the following. Neither command measures performance.

```sh
bash threadpool-study/deferprobe/suites.sh defer5
bash threadpool-study/deferral-check/run.sh defer5
```

Use `defer4` in both commands to verify that version. The one-processor default in these two versions differs from revision 3. Any run of the [timing probe](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/deferprobe/Program.cs) on the study machine requires its own whole-machine CPU reservation through command exit.

## R5 on stock

The comparison uses four Release CoreLibs. Stock, #138808, R5 alone and R5 on #138808 form a two-by-two design. Apply the standalone patch directly to stock at `9dc8f5c93b2838af1b63d5c410698d6df3951b28`. Its source tree is `3173df944eacfddbdcff9dbb24c07daa1562c490`. The [build record](../../results/web-round2/build/README.md#r5-on-stock) identifies the other three controls and the checks on cross-compilation.

Generate the usual three private configs using `round2.py` on a fresh verified pair. Then run one of these commands before upload. These use the earlier one-CPU stock reference rates. Each pair gets its own fresh stock measurements at those rates.

```sh
python3 aws/standalone.py local-state/x7 ../results/web-round2/x5
python3 aws/standalone.py local-state/a7 ../results/web-round2/a5
```

Leave spin and worker settings at their defaults. Use the standalone build in the socket smoke. Each mode uses all 16 vCPUs and two opposite orders of the four runtimes. The fixed schedule goes from ¼× to 8× on 256 persistent connections. Each service process then runs a closed loop at 128 and 512 connections. Each window lasts six seconds. The 820-second per-mode budget sits under a hard cutoff for starting new steps 33 minutes after launch. Copy the traces and driver plans during the run, then check both boots and the idle link and close the pair.

Run the normal audit, redaction and table generation steps. Extract counts from the private traces before reproducing the standalone report. The last two commands only need the redacted files.

```sh
for pair in x7 a7; do
    PYTHONPATH=aws python3 -c 'from pathlib import Path
import sys, thresholds
thresholds.load(Path("../results/web-round2") / sys.argv[1], Path("local-state"))' "$pair"
done
python3 aws/standalone_results.py ../results/web-round2
python3 aws/overview.py ../results/web-round2
```
