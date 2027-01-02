# ThreadPool measurement harness

The library tests exercise worker progress when a producer keeps posting, blocks after enqueue or continues computing. The standalone probes cover local and global queues, continuations and fork/join work. Only `deferral-check` needs a runtime with the worker request deferral setting. The service and controller can compare any two compatible builds.

## Comparing the opt-in policy

Use an unmodified runtime under `stock` and the patched runtime under `deferopt`. Start a new process for each setting. Leave the spin limit and worker counts unset. The switch uses one underscore after `DOTNET`.

| Build | WorkerRequestDeferral | Policy |
| --- | --- | --- |
| Stock | Unset | Original scheduling |
| Patched | Unset or 0 | Original scheduling |
| Patched | 1 | Full deferral, including requests from external producers |
| Patched | 2 | Only eligible workers can defer their own enqueue. Requests from I/O pollers and other external producers wake workers normally |

Run `bash deferral-check/run.sh deferopt` with `ARMS` pointing to the directory containing complete runtime roots. The probe checks the effective setting at 1, 2 and 16 reported processors. It uses reflection and needs the patched build.

For local queue and fork/join comparisons, publish the probe from `deferprobe` and run the same assembly with each runtime. Use identical machines or exclusive access to the same machine. Alternate process order to check for drift.

```sh
dotnet publish -c Release -o ../websvc/local-state/probe
probe=../websvc/local-state/probe/deferprobe.dll
unset DOTNET_ThreadPool_WorkerRequestDeferral
"$ARMS/stock/dotnet" "$probe" compare
"$ARMS/deferopt/dotnet" "$probe" compare
DOTNET_ThreadPool_WorkerRequestDeferral=1 "$ARMS/deferopt/dotnet" "$probe" compare
```

Use `fork` in place of `compare` to vary the work per side from 1 to 100 µs. Compare elapsed time with process CPU time. These probes isolate scheduling decisions. They do not simulate the mix of operations in a web service.

## HTTP measurements

Run the client and server on separate, isolated Linux hosts. This harness assumes an existing private connection between the two hosts. The test agent controls processes and CPU affinity and has no authentication. Restrict it to the load generator. Keep generated files, host details and logs in `websvc/local-state/`.

1. From `websvc`, publish the order service with the pinned SDK using `dotnet publish -c Release -o local-state/app`. Generate the two data sets with `python3 gen.py local-state/data 4096` and `python3 gen.py local-state/data 2048`. The generator computes the expected responses independently.
2. On the server, stage `aws/agent.py` beside `app/`, `data/` and two complete runtime roots under `roots/stock/` and `roots/deferopt/`. Start the agent with the permissions needed to set interrupt affinity. The control and HTTP ports are 17832 and 17831.
3. On the client, stage `aws/ctl.py`, the two generated routes files and the external Crush Test `crush-driver` executable with the `measure` command. For TCP lookups, build the stub with `rustc -O dbstub.rs` and start `./dbstub orders-2048.db 2048 "$CLIENT:17833"` on the client. The file workload reads the server's local 4 KiB records instead.
4. Generate one configuration at a time. In the example below, `SERVER` and `CLIENT` hold the private host addresses. Put the generated JSON beside the routes files and run `python3 ctl.py file.json` from that directory. Repeat with `net` for TCP. Use a fresh directory for each run because the controller appends to its log. Keep the absolute cutoff within the host reservation.
5. Run `python3 aws/web_tables.py local-state/run` after collecting the controller logs. Inspect `windows.csv` for delivery and screening flags. The rows in `paired.csv` match stock and candidate by block, rate multiplier and arrival plan digest.

```sh
python3 aws/mkcfg.py local-state/run "$SERVER" "$CLIENT" file
```

To replay the four configurations on a 16-vCPU server, pass `--compare-modes --reference RATE` to `mkcfg.py`. The file session runs stock, full, off and worker-only, then reverses that order. The TCP session starts with off and worker-only. The reference rates for the file and TCP demos were 18,962 and 16,454 requests/s on x86 and 12,648 and 11,730 on Arm.

The default candidate is `deferopt+DOTNET_ThreadPool_WorkerRequestDeferral=1`. To compare stock with the patched default, use `--candidate deferopt` in a separate run directory. To check explicit off, use `--candidate deferopt+DOTNET_ThreadPool_WorkerRequestDeferral=0`. The server clears inherited runtime variables, so exporting a setting only on the controller will not configure the service.

By default the controller finds the best stock rate on one CPU over 32, 128 and 512 persistent connections. Use `--scale` to measure both builds across CPU limits, or `--reference 18962` to replay an existing request rate. Use `--candidate NAME` to select a different directory under `roots/`.

At fixed demand the service has all CPUs available. The driver replays the same arrivals on 256 connections at ¼, ½, 1, 2, 4 and 8 times the reference rate. It then measures closed-loop capacity on 128 and 512 connections. Each window lasts six seconds. The second block reverses the runtime order. A connection carries at most one in-flight request.

Service CPU measures process CPU time per elapsed second through drain. Latency starts at the scheduled arrival. Capacity counts correct responses per second with each connection issuing its next request on completion. Compare CPU at equal demand separately from peak throughput.
