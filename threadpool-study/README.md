# ThreadPool study evidence

At the same four reference rates, worker wakeup deferral used **50.1–61.6% less service CPU** than stock with default spin settings. Latency and capacity were mixed. At four times the reference rate, TCP p99 increased by 289 µs on x86 and 227 µs on Arm. Earlier per-worker queues did not win on the service.

Start with the [web service report](REPORT-web.md), the [standalone comparison](results/web-round2/STANDALONE.md) and the [measurement audit](results/web-round2/CHECKS.md). The [x86](results/web-round2/x7/) and [Arm](results/web-round2/a7/) sessions contain the stock and standalone trials. Select `stock` and `defer5-base` in the raw logs. The other builds are historical controls.

The archive holds plans, measurements, checks, reports and build receipts. It keeps comparison names and digests so the data remains interpretable. The original procedures describe the study environment. Source patches, provisioning scripts and binaries are outside this evidence set. The [measurement harness](https://github.com/huntharo/runtime/pull/2) and [runtime change](https://github.com/huntharo/runtime/pull/3) have separate review histories.

## Study chronology

The abbreviated IDs below identify the original local experiments. Evidence commits retain the corresponding full ID in the `Study-Commit` trailer. Implementation-only steps are indexed here without importing their source.

| Step | Original revision | Experiment or finding |
| ---: | --- | --- |
| 1 | `f377b7f349e0` | Reduce global queue contention in the thread pool and prevent starvation between global queues |
| 2 | `3845faba786b` | ThreadPool study: benchmark, driver, diagnostic patches and holdout plan (seed 9101, before results) |
| 3 | `6fd3a4f388c7` | Skip checking the assignable queues when no worker thread has one assigned |
| 4 | `b456f3b61a9a` | ThreadPool study: holdout results for the first version, final plans (seed 7703, before results) |
| 5 | `5de9e02c93a2` | Avoid the cost of counting lost races for other users of ConcurrentQueue |
| 6 | `ac9e55721f33` | Compile the global queue contention detection only with multithreading |
| 7 | `6a05e9f8c1ea` | ThreadPool study: detection-rule comparison, tiering experiments, final plans (seed 4242, before results) |
| 8 | `cec6edf7892b` | ThreadPool study: final results (seed 4242), combined and 36-processor checks, report |
| 9 | `26e833cde066` | ThreadPool study: runtime change as one patch against 9dc8f5c |
| 10 | `feb2f0aeb0d1` | Import upstream PR dotnet/runtime#138808 (VSadov) at head 8a6e0b5c, unmodified |
| 11 | `ab3f48a60c66` | WIP, unvalidated: each worker thread keeps its own queue for work items it queues globally (2 to 32 processors) |
| 12 | `ddf759b1525b` | ThreadPool study: screen plans for the per-worker queue change (before results) |
| 13 | `3b89c289485d` | ThreadPool study: per-worker queue results under a full CPU reservation (scaling, screens, probes, tests) |
| 14 | `e7d18b0c849b` | WIP, unvalidated: leave the only work item in another worker thread's queue alone while that queue is being served |
| 15 | `1fd6536c5f14` | ThreadPool study: results for the leave-alone rule under a full CPU reservation |
| 16 | `b5f175246fc4` | Test more processor counts and that a work item queued by a worker that does not get back to it is run by another |
| 17 | `1ca565fc6b36` | ThreadPool study: final holdout plans for per-worker queues (seed 6161, before results), serial counters, standalone patch |
| 18 | `c0160101a443` | ThreadPool study: partial final holdout (seed 6161) that found the long-poll regression, burst repeat, alternation experiment (negative) |
| 19 | `0aef81adb5bc` | WIP, unvalidated: use a worker thread's own queue only while its work items are short |
| 20 | `69a8da5718c0` | ThreadPool study: development checks and final holdout plans for the short-items-only refinement (seed 7171, before results) |
| 21 | `06fb10ca718d` | WIP: tell a short work item that crosses a tick from a long one; final holdout plans now point at this build (seed 7171, before results) |
| 22 | `7ed10f198316` | ThreadPool study: final holdout results (seed 7171); benchmark now counts blocking-holder iterations; holder plan (before results) |
| 23 | `d3566db7bcc2` | ThreadPool study: report for the per-worker-queue change, JVM scheduler design notes, test summaries |
| 24 | `525b001d0a5c` | ThreadPool study: blocking-holder fairness check (seed 81) and report update |
| 25 | `7fc4063ffaaf` | Web service test: order-pricing service (file and socket database modes), database stub, AWS builder, server agent and load controller |
| 26 | `ee5df01fdf72` | Web service test: host setup, step generator, report script, lab helper fixes |
| 27 | `171947d6ae47` | Web service test: warm-up floor for small core counts, profile step options, wake-chain experiment patch |
| 28 | `e4cc136edcc7` | Take the per-worker queue change off this branch (it stays on threadpool-per-worker-queues); keep its tests |
| 29 | `9695a8de0173` | Thread pool: defer a worker request to a hot worker, with a watcher thread as the backstop; probe program; builder patches |
| 30 | `669423f33e34` | Thread pool deferral: hot workers by a moving average of work item time, no chain wake when a hot worker covers a single request; stock-based port; builder handles native patches |
| 31 | `be60c4d2b230` | Thread pool deferral: a worker's own deferred request is thread-local; hand off when a hot worker serves its own queue first; probe cases |
| 32 | `7253e9e303e0` | Thread pool study: handoff notes, round 1 web results without identifiers, rev 3 probe results, per-arm environment and native library in the web harness |
| 33 | `3966103e2ba6` | Thread pool study: library suite results for deferral rev 3, handoff notes updated |
| 34 | `6a863c6279d7` | Verify web study traces and run matched capacity and rate sessions under a shared host deadline |
| 35 | `297e50bedf35` | Record the x86 web trials, match arrival plans and audit delivery, latency and effective settings |
| 36 | `3e60b5c6783d` | Avoid idle-worker spinning when a short-running worker can take the next request |
| 37 | `16577124e59f` | Measure worker and spin settings, check GC overlap and prepare the validation comparison |
| 38 | `156a6d4d1acb` | Request help when short work items keep computing after their first enqueue |
| 39 | `c3487691543c` | Check matched blocks and build receipts across successive web service comparisons |
| 40 | `bb0c551f216b` | Record the x86 validation, reversed one-CPU check and link measurements |
| 41 | `0905af9b1f5d` | Measure the Arm web service and chart CPU used at the same request rate on both pairs |
| 42 | `6e6f43c8f9db` | Compare latency alongside CPU savings and reproduce the runtime mode checks |
| 43 | `b1fd8e692361` | Measure Arm worker settings and GC and record x86 revision 5 on the web workload |
| 44 | `9f708f3d4be0` | Count replies over 1, 2 and 5 ms from verified fixed-rate traces |
| 45 | `063e1bd0dad6` | Verify the Arm revision 4 and 5 builds against the original service bundle |
| 46 | `bcb0d65ecdf0` | Complete the Arm revision 4 comparison with matched rates and reverse-order capacity checks |
| 47 | `1a4ddba8ef48` | Reverse the eight-CPU runtime order and compare zero spin at identical loads |
| 48 | `7d2c015eaabd` | Record the R5 Arm service and compare equal load with x86 |
| 49 | `1ad87ce9abc5` | Repeat the x86 file and socket controls with zero spin and reversed orders |
| 50 | `d3930a1ae065` | Compare deferral against zero spin on both architectures and audit all service windows |
| 51 | `4217acc351ee` | Report the ThreadPool CPU savings, capacity limits and latency tradeoffs on EC2 |
| 52 | `0b6c7206849b` | Record verified fleet cleanup, final link checks and cumulative study costs |
| 53 | `55cef4ed8af6` | Record redacted EC2 windows and binary receipts for standalone R5 |
| 54 | `6269c3d25007` | Isolate R5 on stock spin settings and report CPU, latency and capacity |
