# Reproducing the web-service measurements

Start in `threadpool-study/websvc`. The [web report](../../REPORT-web.md) explains interpretation. [Round 2 results](../../results/web-round2/) contain the exact step lists and per-window data. The public configuration omits deployment fields and absolute cutoffs.

## Offline

Run `python3 aws/web_tables.py ../results/web-round2/{x2,a2,x3,a3}` to regenerate the per-pair tables and CSV files. Run `python3 aws/compare.py ../results/web-round2` for the seven-way common sample. Run `python3 aws/charts.py ../results/web-round2` with Matplotlib for the figures. Use `python3 aws/report.py ../results/web-round2/x2/results-file.jsonl` to see pass-by-pass warm-up and individual fixed-rate windows. Each result directory corresponds to a distinct pair. Keep them separate when aggregating.

On the original controller, `python3 aws/audit_traces.py local-state/x2 smoke netsmoke file net` replays the private CT01 data using NumPy. Add any extra session names as arguments. It checks file and plan digests, arrival times, outcome counts, in-window throughput, expected response byte totals, percentiles and deadline misses. The independent checker sees the driver's recorded verdicts. The live driver checks the body bytes.

## New measurements

A new run needs its own authorization, budget, dedicated two-host checkout, private state and unique launch tokens. Follow the fleet runbook and [handoff](../../HANDOFF.md) for placement and the `lab.sh` helpers. Use the approved region and On-Demand type for both roles. Verify the matching account, two distinct guests, private addresses, boot IDs, disks and common subnet and AZ before measuring. Only the temporary peer groups may provide access. Reserve time to copy the data, shut down the exact hosts, remove both peer groups, check the disks and shared ingress, then release the reservation.

Use the [base and patches](patches3/) from the report. Verify the architecture-specific bundle and service archive before use, plus the installed CoreLib, native support library, driver and database stub hashes. Use `setup-server.sh 4096 2048` on the server. On the client, install the matching `crush-driver`, `dbstub`, `gen.py` and `ctl.py` together. From that directory, generate and verify the same data as the server. Record the stub PID to enable the CPU counter.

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
