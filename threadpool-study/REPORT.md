# .NET ThreadPool: per-worker queues (M5 Max)

Local work only. Nothing was pushed, no PR was opened, and no network or HTTP test was run. This report supersedes `REPORT-first-approach.md`, which describes an earlier contention-detector fix that this change replaces.

## Result

Two workers used to run independent short work slower than one. They now run it at about 1.9x of one worker, and four workers at about 3.5x.

| 10 independent `Task.Yield` chains | 1 worker | 2 workers | 4 workers |
|---|---|---|---|
| Stock | 13.2M steps/s | 7.8M (0.59x) | 10.7M (0.81x) |
| This change | 12.2M | 22.8M (1.87x) | 42.2M (3.46x) |

Against stock's own single worker, two workers are 1.73x, because the change costs 10 to 17% on one worker in this queue-only microbenchmark.

With all 18 workers available, the change is 1.3x to 13x of stock on queue-bound cases and within a few percent on the rest, in a holdout whose plans were committed before it ran.

Three things are **not** fixed and are described under Costs:

- Serial work (one chain, ping-pong) still uses about two CPUs where one worker uses one.
- For roughly the first 300 ms after a freshly compiled code path is saturated, `TaskCompletionSource` chains run at about 0.8x of stock.
- At a simulated 36 processors the change costs 11 to 14%.

## Where the code is

| Branch | Contents |
|---|---|
| `threadpool-per-worker-queues` (`cd8b8ee6d36`) | **The change**, one commit on dotnet/runtime `9dc8f5c93b28`. 330 lines added, 28 removed, 4 files. Also as `runtime-fix-per-worker-queues.patch` |
| `threadpool-serial-cpu` | This study, with the same change on top of upstream PR dotnet/runtime#138808, imported unmodified as its own commit |
| `threadpool-study-m5max` | The first approach, superseded |

Worktree: `/workspace/runtime`. Machine: Apple M5 Max, 6 Super + 12 Performance cores, macOS 27.3. Every launch records the CoreLib module ID it loaded: stock `186bf116`, this change `156a0f0c`, this change with the upstream PR `55be7d3d`.

## What the change does

1. **One queue per worker.** With 2 to 32 processors, each worker thread keeps one of the runtime's existing "assignable" global queues to itself for its lifetime. Work items that it queues globally, such as `Task.Yield` continuations, go there instead of the shared queue. Before, every such item passed through one shared queue, so the queue and the item's state moved between processors on every step.
2. **Only while items are short.** A worker uses its own queue after 16 work items in a row complete without the millisecond tick changing. When an item takes long, it queues to the shared queue again, which is stock behaviour. A single tick change is treated as a short item straddling a tick unless the tick moved by more than one or also changed during the previous item.
3. **Leave a lone item alone while its queue is being served.** A worker with nothing else to do takes from other workers' queues. If a queue holds exactly one item, it watches that queue's dequeue position for 16 spin-wait iterations. If the position moved, the item it counted was necessarily taken, so it moves on. If not, the owner is blocked or busy and it takes the item.
4. **Bounded fairness.** A busy worker checks the shared queue and one other queue every 16 dequeues (every 4 while the shared queue keeps yielding items), and whenever the tick changes.
5. **More than 32 processors.** The existing grouped assignment is kept. Workers now also do the periodic check in point 4, which removes an existing starvation.

`ConcurrentQueue<T>` gains one internal method, `GetDequeuePosition`. Nothing else in it changes.

## Evidence

All timing was taken while holding all 18 CPU slots of the machine. Plans, seed 7171 and case shapes were committed before the run (`06fb10ca718`). 345 launches, none failed. Ratios are the median of per-block ratios to stock, with [min..max]. "This change" is the standalone branch.

Steady state, 4 blocks (`results/m1-capacity.jsonl`, `results/m2-capacity.jsonl`):

| Case | Throughput | CPU per item | With upstream PR too |
|---|---|---|---|
| 40 chains | 12.98x [11.01..15.48] | 0.07x | 14.92x |
| 7 chains | 3.90x [3.33..4.02] | 0.21x | 5.21x at 0.09x |
| 3 chains | 2.21x [2.04..3.07] | 0.40x | 5.24x at 0.05x |
| 16 `TaskCompletionSource` chains | 4.02x [3.96..4.18] | 0.19x | 4.86x |
| 4 `TaskCompletionSource` chains | 1.33x [1.20..1.59] | 0.79x | 4.89x at 0.07x |
| Poller + 50 connections, 3 hops | 2.33x [2.24..2.44] | 0.51x | 2.35x |
| Poller + 8 connections, 3 hops | 1.51x [1.23..1.60] | 0.81x | 1.66x at 0.37x |
| Poller + 2 connections, 4 hops | 0.95x [0.88..1.03] | 0.97x | 1.31x at 0.37x |
| 9 ping-pong pairs | 1.12x [0.92..1.24] | 0.96x | 1.03x |
| 20 chains, 3 µs steps | 0.97x [0.90..1.22] | 0.91x | 1.12x |
| Waves of 40 items, 3 µs each | 0.94x [0.91..1.00] | 1.03x | 0.84x at 0.48x |
| Same, queued by a non-pool thread | 1.10x [0.59..1.73] | 1.02x | 1.16x |

Poller latency, stock to this change: 50 connections p50 27 to 12 µs and p99 96 to 76 µs; 8 connections p50 13 to 9 µs and p99 57 to 39 µs; 2 connections unchanged.

Controls, 4 blocks (`results/m3-controls.jsonl`). Completed rate equals offered rate in every case.

| Control | Job p50, stock to change | Job p99 | Background CPU loops per second |
|---|---|---|---|
| 4k/s | 9 to 9 µs | 16 to 18 µs | - |
| 25k/s in bursts of 6 | 15 to 13 µs | 22 to 20 µs | - |
| 110k/s | 3 to 3 µs | 6 to 7 µs | - |
| 5 CPU loops + 10 blocking holders | 20 to 17 µs | 47 to 41 µs | 3,473 to 3,515 |
| 18 CPU loops (saturated) | 74 to 72 µs | 4.1 to 4.3 ms | 10,925 to 10,967 |
| 2 CPU loops + 28 blocking holders | 6.3 to 4.3 ms | 10.6 to 10.5 ms | 220 to 468 |
| 3 CPU loops + 20 blocking holders | 3.0 to 0.36 ms | 8.3 to 7.0 ms | 691 to 1,415 |
| 24 chains with 3 ms steps | throughput 1.03x [0.98..1.15] | | |
| Idle | both under 0.001 CPUs | | |

The first version of the controls did not measure the blocking holders themselves, so better job latency could have come at their expense. A follow-up run counted their iterations (`results/holders.jsonl`, seed 81, 4 blocks, 32 launches, none failed):

| Mix | Holder iterations per second, stock to change | Ratio [min..max] | Background CPU loops, ratio |
|---|---|---|---|
| 6 CPU loops + 12 holders | 1,110 to 1,110 | 1.00x [0.99..1.00] | 1.00x |
| 3 CPU loops + 20 holders | 1,601 to 1,662 | 1.04x [0.90..1.08] | 1.26x [0.39..2.41] |
| 2 CPU loops + 24 holders | 1,625 to 1,671 | 1.02x [1.00..1.15] | 1.09x [0.99..2.46] |
| 2 CPU loops + 28 holders | 1,656 to 1,889 | 1.05x [0.96..1.52] | 1.74x [0.85..4.50] |

Holders are not starved. The background-loop rate is too noisy in the blocking-heavy mixes to claim a gain.

Liveness (`results/m-probes.jsonl`): self-requeuing chains keep every queue busy while items arrive from a non-pool thread, from a worker, and from a worker that blocks until the item it queued has run. 45 launches at 2, 4, 10, 18 and 36 processors on three builds, 0 of 9,000 probes left unstarted, worst single start 489 µs.

Tests (`results/library-tests-final-per-worker.txt`): 5,896 tests in the five threading and concurrent-collection suites pass on the change, on a build with `Debug.Assert` in `ThreadPoolWorkQueue.cs` made fatal, and on the with-PR build. Two tests are new:

- `WorkItemsAreNotStarvedByWorkItemsThatKeepQueuingWorkItemsTest`, at default, 2, 4 and 36 processors. The 36 row fails on stock after a 60 s timeout.
- `WorkItemQueuedByWorkerThatThenBlocksOrKeepsRunningIsRunByAnotherWorkerTest`. It passes on stock. A deliberately broken build, in which an idle worker always leaves a lone item alone, fails it after 60 s.

Both final trees compile with multithreading undefined for `ThreadPoolWorkQueue.cs`.

## Costs and negatives

- **One worker.** On a benchmark where a step is almost only queue operations, one worker runs at 0.83x of stock in the final run (10.9M against 13.2M steps/s, 8 runs each) and 0.90x in an earlier one. Not profiled.
- **Early after start.** With a short warmup, 16 `TaskCompletionSource` chains ran at 0.81x [0.75..0.84] of stock in 5 of 5 blocks, and 40 plain chains at only 1.53x instead of 12.98x (`results/m4-early.jsonl`). This is the JIT tier-up transient described in `REPORT-first-approach.md`: it requires the runtime's call counting to be in progress and ends after about 300 ms of load. Removing the queue bottleneck lets all workers run tier-0 code at once, which the call counting handles badly.
- **More than 32 processors**, simulated with `DOTNET_PROCESSOR_COUNT=36` on 18 cores (`results/m5-procs36.jsonl`): 0.87x on 108 chains, 0.89x on coarse waves, 0.86x on the poller case, 0.97x on one chain. Stock in this configuration never starts externally queued items while chains run. Real hardware of that size was not measured.
- **Simulated 4 processors** (`results/m5-procs4.jsonl`): 3.31x on 12 chains, 1.21x on one chain at 0.53x CPU, 1.12x on the poller case, 0.89x [0.80..1.13] on coarse waves.
- **Coarse fan-out** is 6% slower at 18 processors (0.94x [0.91..1.00]).
- **Serial work is not fixed.** See the next section.
- **With the upstream PR added**, coarse waves drop to 0.84x. That cost is the PR's own; the standalone change is at 0.94x.

## What is still open: CPU for serial work

For one chain, in development runs of earlier iterations of this change (`results/pw2-vs-stock.jsonl`, `results/dev-short-only-short.jsonl`):

| One chain | Steps per second | CPUs |
|---|---|---|
| Stock | 3.8M | 5.9 |
| This change alone | 4.2M | 7.7 |
| This change with the upstream PR | 9.6M | 2.1 |
| One worker | 12.2M | 1.0 |

So for serial work the change alone does nothing, and the upstream PR is what brings the CPU down. Counters from an instrumented build of the change with the PR (`results/counters-pw2-serial.txt`, a diagnostic run taken without a reservation) show what is left. The chain stays on its owner for 98% of steps, but about every 36 steps the owner's request for another worker wakes a parked thread through the kernel. That costs the owner several microseconds, during which its one queued item is exposed and is usually taken. In steady state that is roughly 250,000 kernel wakes per second to pass one chain back and forth.

Removing those wakes means not requesting a worker for an item its owner is about to run, and having something else notice within a bounded time if the owner does not come back for it. The parking primitive only has millisecond timeouts, so this needs a sub-millisecond watchdog in native code, and it delays a single hand-off to a busy worker by up to the watchdog period. Upstream draft PR dotnet/runtime#139674 explores this. I did not attempt it.

## What was tried and rejected in this phase

| Variant | Outcome |
|---|---|
| Always assign queues in groups of 4 | 2 workers still at 0.62x of one (taken without a reservation, direction only) |
| One queue per worker, taken and released on every dispatch | 2.09x on 2 workers (same caveat) |
| One queue per worker for its lifetime, no leave-alone rule | Serial cases 0.78x to 0.95x of the combined runtime; 8 chains used 12 CPUs for 20M steps/s |
| Plus the leave-alone rule | 8 chains 41M steps/s on 8 CPUs. The first holdout (seed 6161) then found a long-poll regression: job p99 38.8 ms against 9.2 ms |
| Alternating own and shared queue for long items | Did not fix it (31 ms) |
| Own queue only while items are short | Long-poll mix back to stock; cost 4 to 7% on chains |
| Telling a tick-straddling short item from a long one | Recovered that cost. This is the final version |

In the seed-6161 holdout, four launches of a paced-burst case showed millisecond stalls on both per-worker builds and none on stock. Sixteen further launches showed none, and one stock launch in that batch showed the same signature while an unrelated system process was busy. I attribute them to the machine. They are kept in `results/k3-controls.jsonl` and `results/k3b-rate30k-repeat.jsonl`.

## Limits

- One machine, macOS arm64. Nothing was measured on Linux, Windows or x64.
- Synthetic, in-process load. No sockets. The real poller batches readiness; this model does not.
- 3 to 5 blocks per cell. Ranges are given; there are no significance tests.
- The constants (16 short items, 16 and 4 dequeues, 16 spin iterations) were chosen on this machine and not swept.
- 4, 10 and 36 processors are simulated on 18 cores.
- The Windows native thread pool path was reasoned about, not built or run.
- The single-threaded configuration cannot be built for macOS; only `ThreadPoolWorkQueue.cs` was compiled that way.
- The with-PR arm uses the PR's diff at head `8a6e0b5c`.
- Several interim latency comparisons made during the session were wrong, because a table reformatting step shifted the reference build's columns. Every figure in this report was recomputed directly from the result files.
- Earlier result files in `results/contaminated` were disturbed by another job on the machine and are not used.

## For Hyper, Tokio and Unslow (hypotheses, not measurements)

A separate note, `JVM-IDEAS.md`, reads the scheduling paths of a typical JVM service stack from source and maps five mechanisms onto .NET, Tokio and Unslow.

1. Two workers losing to one on independent work was a shared-queue effect, not stealing and not wake storms. A per-worker first-in-first-out queue for re-queued tasks fixed it.
2. Stealing the single task a busy worker just queued for itself is worse than useless. Watching the victim queue's dequeue position for a fraction of a microsecond distinguishes "owner is about to run it" from "owner is stuck", with no cooperation from the owner.
3. Affinity only pays when tasks are short. For long or blocking tasks, a shared first-in-first-out queue served by whichever worker is free is better, and applying affinity there caused a 4x tail-latency regression that only a long-poll control caught.
4. Measure the holders as well as the short jobs in a head-of-line control. I initially did not, and had to add it before I could say the long-poll result was not bought at their expense.
5. The remaining serial cost is wake requests for work the requester is about to do itself. Avoiding it needs a bounded-time watchdog; there is no free version.

## Reproduce

```
cd threadpool-study/bench && dotnet build -c Release -o <out>
ARMS=<dir> ./arm.sh <name>            # build CoreLib from the current tree into a clone of the stock testhost
python3 drive.py results/<name>.jsonl <seed> <blocks> plans/<name>.json
python3 summ.py stock results/<name>.jsonl
```

Plans hold absolute paths to this session's temporary directory. Rebuild the arms and edit `host` and `dll` to rerun. Take timing only while holding the whole machine.
