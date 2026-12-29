# .NET ThreadPool: lost throughput and CPU as workers increase (M5 Max)

Local study and candidate fix. Nothing was pushed, no PR was opened, and no network or HTTP test was run.

## Result

There are two separate mechanisms behind "more workers, less throughput". This branch fixes one of them and adds a starvation fix found on the way. The other is already addressed by an open upstream PR, which I measured but did not duplicate.

| Mechanism | Where it shows | Status |
|---|---|---|
| Contention on the head of the single global queue when work items are short | Many short items re-queued through the pool (8+ `Task.Yield` or `TaskCompletionSource` chains, a poller feeding 24+ connections) | **Fixed here**: 1.25x to 4.7x throughput at 0.2x to 0.8x CPU per item in steady state |
| Workers that find nothing spin, and every dispatch requests another worker | Serial work (one chain, ping-pong, 10 connections) | **Not fixed here.** Upstream PR dotnet/runtime#138808 gives 2.2x at 0.15x CPU on one chain in my runs. It applies cleanly on top of this branch and the gains stack |
| Work items in the shared queue never run while workers keep their assigned queue busy | Existing behaviour on machines with more than 32 processors | **Fixed here**, with a regression test. Costs 5 to 10% on saturated chains in that configuration |

One worker is still far cheaper per item than any multi-worker configuration for fine-grained work. The fix changes throughput under contention; it does not make 18 workers as CPU-efficient as one.

## Source and builds

- Base: dotnet/runtime `9dc8f5c93b2838af1b63d5c410698d6df3951b28` (equal to `upstream/main` and `origin/main` when checked).
- Branch: `threadpool-study-m5max`, local only, in `/workspace/runtime`.
- Runtime commits: `f377b7f349e`, `6fd3a4f388c`, `5de9e02c93a`, `ac9e55721f3`. 253 lines added, 19 removed, in 4 files.
- Build: `./build.sh clr+libs -rc Release -lc Release`, then `clr.corelib+clr.nativecorelib` per variant (`arm.sh`). Each variant is a clone of the stock testhost with only `System.Private.CoreLib.dll` replaced.
- Every benchmark launch records the CoreLib path and module ID it loaded. Stock is `186bf116`, the final fix is `e25e1015` (sha256 `4fe2392672247f5c…`).
- Machine: Apple M5 Max, 6 Super + 12 Performance cores, macOS 27.3. Default GC and tiering. `ThreadPool.GetMinThreads` is 18.

Historical work: none recoverable. `huntharo/runtime` had only `main` at the base commit, the local checkout has no other branches, and I found no upstream PR by Harold. The lambda-dispatch issues (#43, #108, #109, #120, PR #121) were read as leads only.

## Reproduction on stock

Steady state, medians of 3 shuffled blocks (`results/g5-headline.jsonl`). "One worker" is `SetMaxThreads(1)`.

| Case | Adaptive (stock) | One worker |
|---|---|---|
| One `Task.Yield` chain, ~100 ns steps | 3.03M/s at 5.9 CPUs | 9.16M/s at 1.0 CPU |
| 8 independent chains | 4.52M/s at 16.7 CPUs | 8.68M/s at 1.0 CPU |
| 64 independent chains | 4.87M/s at 17.3 CPUs | 8.87M/s at 1.0 CPU |
| Poller thread + 10 in-memory connections, 3 hops | 543k/s at 7.8 CPUs | 733k/s at 1.3 CPUs |
| Poller thread + 64 connections | 1.37M/s at 14.2 CPUs | 1.13M/s at 1.4 CPUs |
| Control: 64 independent ~10 µs items per wave | 1.17M/s | 139k/s |

The last two rows are why a blanket worker cap is wrong. The last row is from `results/stock-sweep.jsonl` (2 blocks, short warmup).

Installed .NET 8.0.1, same binary, 3 runs each (`results/net8-installed.jsonl`): the 10-connection case gives 440k/s at 16.6 CPUs adaptive and 714k/s at 1.09 CPUs on one worker. That is the remembered inversion, offline.

CPU accounting: `getrusage` matched per-thread clocks within 0.2% on known work at 1, 6, 12 and 18 threads (`results/calibration.jsonl`). `Process.TotalProcessorTime` is correct on main but reads 0.024 of the native value on .NET 8.0.1, consistent with dotnet/runtime#98121.

## Where the CPU goes

Counters come from a separately instrumented CoreLib (`patches/instrument*.patch`), per step.

**One chain** (`results/counters-stock.txt`, `results/profiles/stock-chain1.txt`): 1.24 `EnsureWorkerRequested` calls, 0.65 new requests, 0.65 signals, 0.009 unparks, 0.41 empty dispatches (63% of dispatches). Spinning is 72% of pool time; `Thread_SpinWait` is 55% of active samples.

**Eight chains at 18 workers** (`results/counters-dequeue.txt`, `results/profiles/stock-chain8.txt`): 8.2 lost compare-and-swap races on the queue head per successful dequeue (0.52 at 4 workers). `ConcurrentQueueSegment.TryDequeue` is 48% of active samples. There are no steals, 0.005 new worker requests per step and about 0.001 empty dispatches. Threads that never ran a user step used about 0 CPU (`results/cap-perthread.jsonl`). Disabling semaphore spinning changes nothing.

So the many-chain case is neither a wake storm nor stealing. The queue rarely looks empty, workers never leave, and they take items from each other.

## What changed

1. `ConcurrentQueue<T>` and its segment get an internal `TryDequeue` overload that reports how many head races the caller lost. Public behaviour is unchanged.
2. The assignable global queues, which exist today only above 32 processors, are created for 9 to 32 processors with 4 processors per queue. A worker is only assigned one while the global queue is measured to be contended: it lost 64 races within 64 µs. The state lasts 100 ms after the last detection.
3. A worker with an assigned queue checks the unassigned queue and one other queue every 16 dequeues, and every 4 while it keeps finding items there.
4. The scan of assignable queues is skipped while no worker has one assigned.
5. New test `WorkItemsAreNotStarvedByWorkItemsThatKeepQueuingWorkItemsTest`.

## Final results, fix against stock

Plans were committed before results (`6a05e9f8c1e`, seed 4242, shapes not used during development). 303 launches, none failed, median paired ratio with [min..max] across blocks.

Steady state, 5 blocks (`results/g1-steady.jsonl`, `results/g2-steady.jsonl`):

| Case | Throughput | CPU per item |
|---|---|---|
| 20 chains, 0.2 µs steps | 3.84x [3.21..3.91] | 0.28x |
| 6 chains | 1.67x [1.56..1.95] | 0.48x |
| 24 `TaskCompletionSource` chains | 2.52x [2.29..2.76] | 0.37x |
| 48 `TaskCompletionSource` chains | 2.76x [2.69..2.86] | 0.33x |
| Poller + 24 connections, 3 hops | 1.25x [1.22..1.37] | 0.78x |
| Poller + 96 connections, 2 hops | 1.67x [1.52..1.88] | 0.58x |
| One chain | 0.99x [0.92..1.15] | 0.98x |
| One `TaskCompletionSource` chain | 1.05x [0.86..1.14] | 0.93x |
| 24 ping-pong pairs | 1.00x [0.96..1.13] | 1.06x [0.85..1.94] |
| Waves of 48 items, 2 µs each | 1.01x [0.93..1.11] | 1.01x |
| Same, queued by a non-pool thread | 1.05x [1.02..1.52] | 0.97x |
| 40k/s in bursts of 8 | same rate | 1.01x [0.99..1.39] |

Controls, 4 blocks (`results/g4-controls.jsonl`). Completed rate equals offered rate in every case (0.99x to 1.01x).

| Control | CPU per item | Background CPU loops per second, fix against stock |
|---|---|---|
| Idle | both under 0.001 CPUs | - |
| 5k/s | 0.98x [0.94..1.08] | - |
| 150k/s | 1.01x [0.96..1.06] | - |
| 4 CPU loops + 8 blocking holders | 1.00x [1.00..1.01] | 1,918 against 1,940 |
| 18 CPU loops | 0.98x [0.92..1.06] | 10,099 against 10,038 |
| 2 CPU loops + 30 blocking holders | 1.33x [0.41..1.95] | 455 against 378 |

Two cells are unresolved. The 30-holder case is noisy in both directions; the earlier holdout measured 1.03x [0.93..1.06]. With 18 CPU loops the end-to-end p99 was 4.4 ms against 1.9 ms, while dispatch p99 was equal (406 against 380 µs) and the pacing thread itself was starved; the earlier holdout had the opposite sign (3.0 against 3.2 ms).

Reference arms, 3 blocks (`results/g6-combined.jsonl`; `results/g5-headline.jsonl` agrees for the first two columns):

| Case | Fix | PR #138808 | Both |
|---|---|---|---|
| One chain | 1.01x | 2.19x at 0.15x CPU | 2.30x at 0.15x CPU |
| 8 chains | 2.29x | 1.09x | 2.28x |
| 64 chains | 4.34x | 1.02x | 4.48x |
| 48 `TaskCompletionSource` chains | 2.73x | 1.00x | 2.71x |
| Poller + 10 connections | 1.21x at 0.85x CPU | 1.06x at 0.46x CPU | 1.05x at 0.53x CPU |
| Poller + 64 connections | 2.32x | 1.14x | 2.48x |

`ConcurrentQueue<object>` used directly from 1 and 4 threads: 1.03x [1.00..1.33] and 0.99x [0.88..1.23] over 8 blocks (`results/final-cq2.jsonl`).

## Negatives and costs

- **Tier-up transient.** While the JIT's call counting is in progress, the fix can run `TaskCompletionSource` chains slower than stock: 2 of 12 early-regime launches at about 0.7x (`results/g3-early.jsonl`), and all 5 in the earlier holdout (`results/final-holdout.jsonl`, 0.74x). One of 6 early poller launches was at 0.67x; I did not confirm it has the same cause. It lasts about 300 ms of load or one idle gap, after which the same process runs at about 3x stock (`results/tcs-series*.txt`). It never appeared in 9 runs with call counting off, started without delay, or with tier-0 jitting off, against 11 of 20 runs of patched builds with default tiering (`results/tcs-tiering-knobs.txt`). Queue counters are identical in slow and fast windows. I did not profile which part of call counting dominates.
- **More than 32 processors.** Simulated with `DOTNET_PROCESSOR_COUNT=36` on 18 cores, the fairness check costs 0.90x [0.71..0.93] on 144 chains, 0.95x on 96 `TaskCompletionSource` chains, 0.94x on one chain, and gains 1.07x on the poller case (`results/g7-procs36.jsonl`). Stock in that configuration never started any of 200 externally queued items while chains ran (`results/probe-final-stock36.jsonl`).
- **The single-chain inversion is unchanged by this fix.**
- Rejected designs, kept as patches with their results:
  - Backoff after a lost race: 0.91x to 0.95x (three paired runs, printed in the session and not saved).
  - Parking contending workers: 1.69x at 0.18x CPU on 8 chains, but less throughput than separate queues.
  - Always assigning queues: starves externally queued work (300 of 300 probes never started), which is how the existing starvation was found.
  - Always assigning with the fairness check: 0.55x to 0.78x on serial work.
  - Detecting contention by the ratio of lost to successful dequeues: 0.75x on one chain, because spinning workers lose most races even when the pool is not contended.

## Regression and liveness checks

- 5,893 tests in `System.Threading.ThreadPool`, `System.Threading`, `System.Threading.Tasks`, `System.Threading.Channels` and `System.Collections.Concurrent` pass on the final runtime and on a build with `Debug.Assert` in `ThreadPoolWorkQueue.cs` made fatal (`results/library-tests-final.txt`).
- The new test fails on stock in its 36-processor row after the 60 s timeout and passes on the fix (`results/newtest-on-stock.log`). Its default row passes on both, because stock has no assigned queues at 18 processors.
- Liveness probe: self-requeuing chains keep every queue busy while items arrive from a non-pool thread, from a worker, and from a worker that blocks until the item it queued has run. On the fix, 0 of 200 are left unstarted at 10, 18 and 36 processors (`results/probe-final*.jsonl`).

## Limits

- One machine, macOS arm64. Nothing was measured on Linux, Windows or x64, so there is no claim that macOS is worse.
- Synthetic, in-process, no sockets. The poller model queues one global item per ready connection; the real poller batches (below).
- 3 to 6 blocks per cell. No significance tests; ranges are given instead.
- The 64 µs threshold is absolute time and was chosen on this machine. So were 4 processors per queue, 100 ms, and the fairness intervals.
- The 10- and 36-processor configurations are simulated on 18 cores.
- The single-threaded (browser, WASI) configuration cannot be built for macOS. Only `ThreadPoolWorkQueue.cs` was compiled with multithreading undefined.
- The combined arm used the PR #138808 diff at head `8a6e0b5c` and is a comparison only.
- My first reproduction message used a harness that computed the expected checksum inside the timed window. Those numbers are invalid and kept in `results/invalid-harness-v1`. One run disturbed by another job's compiler is in `results/contaminated`; later runs wait for a quiet machine.

## Socket readiness path (source reading only)

- macOS and Linux: `PollThread` (`.NET I/O Events`) blocks in `kevent` or `epoll_wait`. For each event it first tries the operation on the poller thread (`ProcessInlineSpeculatively`). What remains is packed into trees of up to 32 events, and each tree root is queued to the **global** queue from the poller. The worker that runs a root pushes its children to its local queue. User continuations run on pool workers.
- Windows: `IOCompletionPoller` calls `GetQueuedCompletionStatusEx`, builds the same trees of up to 32 and queues the roots to the global queue. The poller usually runs above normal priority.
- `DOTNET_SYSTEM_NET_SOCKETS_INLINE_COMPLETIONS=1` runs continuations on the poller and also raises the default poller count to the processor count, unless `DOTNET_SYSTEM_NET_SOCKETS_THREAD_COUNT` is set. On this machine the default by formula is 2. I did not count pollers at run time because no socket test was run.
- A dedicated or inline completion path was not built. The falsifier would be a matched run with the poller count pinned, where inline completion fails to reduce CPU per request at equal throughput; the fairness test would be the long-poll and nested-dependency probes used here.

## Separate-host HTTP plan (not run)

Two hosts on one switch, load generator on the second. Kestrel minimal API and Harold's router at 10 and 64 keep-alive connections. Arms: stock, fix, PR #138808, both, and one worker. Fixed offered rate below capacity for CPU per request and tail latency, then closed loop for capacity. Native process CPU on the server. Pin `DOTNET_SYSTEM_NET_SOCKETS_THREAD_COUNT` and count poller threads.

## Lessons for Hyper, Tokio and Unslow (hypotheses, not measurements)

1. "One worker is faster" had two unrelated causes here. Per-step counts of worker requests, wakes, empty dispatches and lost queue races told them apart; thread caps and CPU totals did not.
2. Stealing was not involved in either. The many-chain case had zero steals.
3. A shared injection queue fails quietly: it never looks empty, so no idle or park logic ever engages. Counting lost pops per unit time detected it. Counting them per successful pop did not, because idle spinners lose most of their races anyway.
4. Splitting a shared queue needs a bounded fairness check. Without it, work that re-queues itself starves everything else indefinitely. The probe that found this (self-requeuing background, external arrivals, and a blocked parent waiting on a queued child) is cheap and transferable.
5. Measure startup and steady state separately. A JIT transient looked like a scheduler regression for an hour.
6. A CPU-headroom result is not a saturation result. The saturated mix here is the one cell I could not resolve.

## Reproduce

```
cd threadpool-study/bench && dotnet build -c Release -o <out>
ARMS=<dir> ./arm.sh <name>                               # build CoreLib from the current tree into a testhost clone
python3 drive.py results/<name>.jsonl <seed> <blocks> plans/<name>.json
./show.sh stock results/<name>.jsonl
```

Plans contain absolute paths to this session's scratch directory, which is temporary. Rebuild the arms and edit the `host` and `dll` paths to rerun.
