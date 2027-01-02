# ThreadPool CPU and throughput on a web service

**R5 cut service CPU by 50.1–61.6% at the four reference rates with stock spin settings.** This worked without #138808 and without turning off spinning. R5 alone used 18.7–40.4% less CPU than #138808 alone at those rates. Its CPU use was within 4% of the combined build on each workload.

**The tradeoff was clearest on Arm TCP.** At 128 connections R5 alone served 4.5% and 2.0% fewer replies per second than stock in the two orders. At four times the reference rate, TCP p99 rose by 227 µs on Arm and 289 µs on x86. The CPU saving held up, but latency and capacity did not improve consistently.

[R5 on stock](#r5-with-stock-spin-settings) · [Runtime change and charts](https://github.com/huntharo/runtime/pull/3) · [Interactive study archive](https://github.com/huntharo/runtime/pull/1) · [Original R5 comparison](#revision-5-at-equal-demand) · [Measurement audit](results/web-round2/CHECKS.md)

| Workload | Requests/s | Stock CPUs | R5 alone CPUs | CPU change | p99 ms, stock → R5 alone | Δp99 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| x86 file | 18,962 | 3.45 | 1.32 | −61.6% | 0.532 → 0.584 | +52 µs |
| x86 TCP | 16,454 | 3.30 | 1.46 | −55.9% | 0.425 → 0.501 | +76 µs |
| Arm file | 12,648 | 3.04 | 1.22 | −59.7% | 0.558 → 0.482 | −76 µs |
| Arm TCP | 11,730 | 3.25 | 1.62 | −50.1% | 0.276 → 0.349 | +73 µs |

## Earlier results

**At the same file request rate, revision 3 cut service CPU by 59% on x86 and 52% on Arm.** That comparison lets the service use all 16 CPUs. The offered rate equals the most work stock completed on one CPU. At that rate x86 p99 increased by 162 µs and Arm p99 decreased by 115 µs. At eight times the rate, the CPU savings shrank to 1% and 4%.

**Deferral saved CPU consistently at partial load. Some tests also showed lower peak throughput or higher p99 latency.** R3 used less CPU than stock and upstream #138808 in **all 29** comparable partial-load windows on the first two pairs. At the same time, R3 lost one-CPU capacity in both orders on both machines. Its Arm file p99 increased in both blocks at four times the reference rate. [Disabling spin and capping the workers](#which-settings-help) saved CPU but had different effects on capacity. We rebuilt twice to address small-machine overhead and tasks that keep computing after they queue more work.

On the original R5 pairs, **R5 on #138808** saved **51–63% versus stock and 22–35% versus #138808** at the reference rates. The practical trade depends on the latency target. All 717,528 R5 replies at those rates met 5 ms. At four times that demand, 1.074% of x86 socket replies exceeded 2 ms on R5, compared with 0.218% on stock. A 2 ms p99 target would change the decision.

**If spin is already off**, the [direct comparison](#reversing-the-order-and-turning-off-spin) is more relevant. With that setting on both builds, R5 saved another 13–24% at 1× and between −1.4% and 4.4% at 4×. I would keep deferral experimental and test zero spin on stock first where the service still uses the defaults.

[Recommendation](#what-i-would-use) · [Latest matched comparison](#revision-5-at-equal-demand) · [Scaling and peak throughput](#capacity-and-cpu-scaling) · [Why p99 matters](#what-did-the-p99-differences-mean-in-practice) · [Revision 4](#what-revision-4-changes) · [Revision 5](#revision-5-and-forkjoin-work) · [Spin controls](#reversing-the-order-and-turning-off-spin) · [Spend and cleanup](#spend-and-cleanup)

## Primary comparison at identical demand

Each cell gives **service CPUs used / p99 in milliseconds**. One CPU means one processor busy for the duration of the window. Every runtime in a row received the same arrival schedule with 16 CPUs available. The last two columns compare R3 with stock using unrounded values. #139674 ran with both features enabled.

| Mode | Requests/s | Stock | #138808 | #139674 on | Deferral R3 | CPU change | Δp99 µs |
|---|---:|---:|---:|---:|---:|---:|---:|
| x86 file | 18,928 | 3.452 / 0.729 | 1.925 / 0.703 | 2.692 / 0.694 | 1.418 / 0.891 | −58.9% | +162 |
| x86 socket | 16,480 | 3.357 / 0.986 | 1.830 / 0.971 | 3.130 / 1.015 | 1.472 / 0.965 | −56.2% | −21 |
| Arm file | 12,978 | 3.058 / 0.743 | 2.128 / 0.635 | 2.718 / 0.631 | 1.470 / 0.628 | −52.0% | −115 |
| Arm socket | 11,841 | 3.248 / 0.322 | 1.965 / 0.329 | 3.106 / 0.318 | 1.431 / 0.347 | −55.9% | +25 |

At these rates R3 saved another **20–31% of CPU relative to #138808**. All 737,064 R3 replies finished within 2 ms. Those observations describe a service dominated by short continuations. Long or blocking work exposes [other costs](#deferral-and-its-costs-outside-http).

![CPU consumed and p99 at equal file demand, with percentage savings at six loads](results/web-round2/file-cpu.png)

With a database round trip, R3 cut CPU by 56% on both architectures at 1×. X86 p99 decreased by 21 µs and Arm p99 increased by 25 µs. The file results are the midpoint of two windows per variant. The two socket comparisons used one window per variant. The [graphs of measured CPU](results/web-round2/service-cpu.png), [p99 by load](results/web-round2/tail.png) and [complete matched samples](results/web-round2/MATCHED.md) show the full range.

![CPU used, p99 and percentage savings at identical socket request rates](results/web-round2/socket-cpu.png)

## The experiment

A private client sent HTTP/1.1 orders to Kestrel on another EC2 guest. The [ASP.NET Core handler](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/websvc/Program.cs) reads the JSON body, prepares a profile lookup, awaits the record, deserializes it, builds a price dictionary, computes eight line items, discounts and tax, then serializes a JSON reply. The [fixture generator](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/websvc/gen.py) computes the expected reply independently. Crush Test checks the status, body bytes and sequence echo. Request logging is off.

* **File** uses asynchronous random reads of 4,096-byte records from a 16 MiB file. Sixteen deterministic orders select a small working set. The file fits in the Linux page cache. This case exercises async completion and CPU work with very little storage delay.
* **Socket** sends an eight-byte key over pooled TCP connections to a [Rust database stub](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/websvc/dbstub.rs) on the client guest. It returns a 2,048-byte record from memory. This adds a network round trip and shifts work to the client guest. Different record sizes mean that a file-to-socket difference cannot be attributed solely to the extra hop.

Each pair consisted of two On-Demand guests on one subnet in one availability zone. In the evidence, `x` and `a` identify x86 and Arm. Pair 2 tested R3, pair 3 varied settings, pairs 4 and 5 tested the two new builds, and pair 6 repeated selected tests with and without spin. Pair 7 tested R5 directly on stock as well as on adaptive spin. The x86 hosts were c7a.4xlarge in us-east-1b. The launcher did not offer c7i.4xlarge. The Arm hosts were c7g.4xlarge in us-east-2b, where the lab had enabled Arm. Each guest exposed 16 processors with one hardware thread per core. Placement checks distinguish guests, disks and boots. They do not establish separate physical chassis. Architecture, host and region change together, so compare runtimes **within** a pair.

**What is a lane?** One persistent HTTP/1.1 connection, with at most one request in flight. At 512 lanes a single driver process normally uses 12 driver workers on a single client guest. The live checks saw 13 OS threads including the control thread. Separate checks of the load generator used eight workers. [The controller](https://github.com/huntharo/runtime/blob/bf9b67663324ca5b9c8b755db3ef3ee2ae260168/threadpool-study/websvc/aws/ctl.py) directly starts the Rust executable on that guest for each run. Changing the lane count does not provision additional AWS resources or set the server worker count. We ran no Lambda functions and provisioned no Lambda pool. The socket backend used a single TCP stub process on the same client guest.

### Two different questions

1. **How much work can the service finish?** Restrict the server process to the first 1, 2, 4, 8 or 16 CPUs for file reads, or 1 and 16 for sockets. Place network interrupts on that same CPU set. Managed worker counts remain under ThreadPool control. The runtime derives its processor count and defaults from the available CPUs, including GC mode. At each width the driver keeps 32, 128 or 512 requests in flight, issuing another on a lane as soon as its reply validates. Report the highest in-window correct replies/s observed across those settings. This is a sampled peak. Crush Test rejected a proposed 768-lane plan in its offline check, so 512 was the highest concurrency tested. Closed-loop p99 includes the queueing produced by that concurrency.
2. **How much CPU does the same demand cost?** Within each architecture, mode and pair, take the integer part of stock’s best one-CPU rate as **R1**. Restart with all 16 CPUs, no process affinity restriction and no worker-count overrides. At ¼, ½, 1, 2, 4 and 8 times R1, schedule identical arrivals across 256 persistent lanes. Skip a rate above 85% of the measured stock 16-CPU peak. Compare process CPU, delivery and p99 at the same offered rate. R1 describes *throughput*. An unrestricted process can use several processors to serve that same demand.

In the primary sessions each measured process outside the smoke tests warms on 128 lanes in four-second passes. At least 12 passes on one or two CPUs avoid a false plateau before tiered compilation takes effect. Other widths start with at least five. The controller waits for two passes without a greater-than-3% improvement over the high-water mark, up to 26 passes. Measurement windows use one more second of socket warm-up, then six measured seconds for capacity or eight for fixed arrivals. The driver uses 12 workers and the same route order. The [settings](#which-settings-help) and [rebuild](#what-revision-4-changes) sessions use six-second measurement windows for both protocols. In the primary round 2 sessions we shuffled the seven variants with a fixed seed and reversed their order for the second file block. The socket session has one block. Each block uses a fresh service process per variant and ascending rates within that process. After the first ladder, 128 and 512 closed-loop lanes also test every variant on the unrestricted service.

Service CPU is process user plus kernel CPU seconds divided by elapsed server time from just before release through drain. One unit means one busy processor. Whole-guest and interrupt counts are diagnostics. CPU time per correct reply includes the short control barriers. Goodput counts only replies validated inside the window. Fixed-rate latency runs from the intended due time through validation, including late release and any wait behind the preceding request on its lane. The 5 ms deadline is diagnostic. A late correct reply still counts as correct. We report the median of per-window values, including for p99, and retain the individual measurements. Two windows give a midpoint. Requests in one window are not independent replications.

### What would count as a win?

Deferral must use less service CPU than stock from ¼× through 4× R1 without a reproducible loss of closed-loop capacity or higher matched-load p99. A CPU saving versus stock also needs to be compared with the upstream patch underneath deferral. Short windows and few blocks can show large effects. Small differences and the absence of a visible difference need repeat runs. A higher closed-loop peak alone says little about latency at equal demand.

### Measurement checks

* Before load testing, we checked the launch records, service settings, binary hashes, fixtures and connection reuse. Three file smoke windows and one socket window each scheduled 8,000 requests per pair. We stopped starting new measurement steps at least five minutes before mandatory termination. The spin controls allowed 37 minutes from launch and the standalone R5 runs allowed 33 minutes to start new steps. We exported complete controller rows, driver plans, totals and binary traces while the sessions ran.
* Each trace audit verified digests, reconstructed arrivals, reconciled reply counts including drain, and recomputed latency and goodput. The [cross-check](results/web-round2/CHECKS.md) compares the public receipts. The [measurement audit](results/web-round2/CHECKS.md) covers 56 sessions and 2,153 windows. Of 755,710,884 measured offers, 755,710,883 returned correct replies. One expired before dispatch. There were no incorrect replies. Screening flagged 122 capacity windows and one fixed-rate window. A failed check on an offered rate removes the same rate and block from **every** variant in the matched table. Individual pair tables retain flagged windows. Closed-loop peaks in this report are observed maxima, including flagged ones.
* We flag a dropped or incorrect reply, under 99% in-window delivery at a scheduled rate, a coefficient of variation over 3% across one-second throughputs, a socket mismatch or a missing or exceeded network allowance counter. Client checks flag CPU use of at least 80% of the driver thread budget or of the full guest including the database stub.
* We also flag traffic reaching 3,125 Mbit/s in either direction, half the lower of the [published baseline rates](https://docs.aws.amazon.com/ec2/latest/instancetypes/co.html) of 6.25 Gbit/s on c7a and 7.5 Gbit/s on c7g at this size. That is a conservative warning. After HTTP stopped, we measured burst throughput with eight TCP flows in each direction. Allowance counters in those separate tests can rise while the HTTP counters stay flat. A brief burst does not tell us how fast a pair could run indefinitely.

## Round 1 — per-worker queues

**The earlier change did not win.** Queues helped some local scheduling workloads, but on the service they saved little CPU and lost substantial capacity on two CPUs. Adding the queues to #138808 largely reproduced that patch’s CPU usage. The comparison below is from the [original windows](results/web-round1/). In the x86 file log the initial seven records precede a restart after insufficient warm-up. Only the complete run starting at the second begin record is used.

| File, validated replies/s | 1 CPU | 2 CPUs | 4 CPUs | 8 CPUs | 16 CPUs |
|---|---:|---:|---:|---:|---:|
| x86 stock | 19,035 | 35,577 | 69,949 | 130,397 | 204,971 |
| x86 queues | 18,966 | 32,829 | 68,009 | 133,705 | 201,560 |
| Arm stock | 12,842 | 24,402 | 45,472 | 89,716 | 153,723 |
| Arm queues | 13,398 | 20,857 | 42,258 | 84,090 | 153,723 |

On x86 the two-CPU queue result was 7.7% below stock. On Arm it was 14.5% below, with losses of 7.1% and 6.3% at four and eight CPUs. Stock’s per-processor throughput relative to its one-CPU rate was 93%, 92%, 86% and 67% at 2, 4, 8 and 16 CPUs on x86, and 95%, 89%, 87% and 75% on Arm. Total throughput grew at every width. The loss was in work done **per processor**.

| Service CPUs at 1× R1 | R1/s | Stock | Queues | #138808 | Queues + #138808 |
|---|---:|---:|---:|---:|---:|
| x86 file | 19,034 | 3.56 | 3.51 | 1.95 | 1.98 |
| x86 socket | 16,528 | 3.33 | 3.37 | 1.84 | 1.82 |
| Arm file | 12,842 | 3.01 | 3.12 | 2.11 | 2.17 |
| Arm socket | 11,473 | 3.21 | 3.16 | 1.92 | 1.89 |

The [x86 diagnostic run](results/web-round1/x1-results-diag.jsonl) put about 48% of stock’s samples at two instructions in the runtime spin loop at 1×. The stock file runs recorded 2.54–2.81 voluntary ThreadPool worker switches per correct reply. This is consistent with repeated handoffs between socket polling, async file completion and sending the reply. Switch counters alone cannot identify which item caused each wake.

Disabling semaphore spin on stock cost 1.63 CPUs on x86 and 1.82 on Arm at 1× file load. The [x86 peak](results/web-round1/x1-results-diag.jsonl) was 204,196/s unrestricted, close to 204,971/s on stock, but the two- and four-CPU observations were 2.6% and 3.5% lower. The Arm two-CPU result was 6.5% lower and its unrestricted peak was 2.9% lower. These separate [x86](results/web-round1/x1-results-diag2.jsonl) and [Arm](results/web-round1/a1-results-diag.jsonl) diagnostics motivated an explicit zero-spin control in round 2.

## Deferral and its costs outside HTTP

Revision 3 builds on upstream [#138808](https://github.com/dotnet/runtime/pull/138808), which adapts semaphore spinning. When a worker’s exponentially weighted mean work-item duration falls below 50 µs, the worker can cover a new request. It can defer the first wake for work it queues itself. Other producers can defer up to the number of eligible workers. On return, a worker takes responsibility for pending work or asks for help if it must serve its own queue. A known blocking wait relinquishes that responsibility. A watcher checks for stranded work roughly every millisecond. These are the non-Windows defaults. Windows defaults to off.

The [local probe](results/deferral/rev3-table.txt) explains why this looked promising. A serial chain of 1 µs work items used 1.01 CPUs at 912–948 thousand items/s on revision 3, against 7.7 CPUs at 630–679 thousand/s on stock and 1.65 CPUs at 684–745 thousand/s on #138808. Two and four chains used about two and four CPUs. The sixteen-chain local-queue case reached 13.49 million/s versus 12.94 million/s for stock. These are prior whole-machine Mac measurements of a scheduling probe, separate from the two-host HTTP results.

* A worker can appear ready and then sleep, wait outside a recognized blocking path or run a long item. In the [stall probe](results/deferral/deferprobe-stall3.txt) a queued item waited as long as about 1.15 ms on revision 3. Longer stalls are possible. The stock-based port also recorded a 2.49 ms outlier.
* The 10 µs fork/join case took 20 µs per round versus 11 µs on stock. At 25 µs the stock-based port took 44 µs versus 27 µs. Revision 3 on #138808 took 27 µs in that case.
* The watcher adds a thread, timer wakeups and bookkeeping. The [recorded library runs](results/deferral/rev3-library-suites.txt) for both ports had no failures in Channels, Concurrent, Tasks or Threading. The 75-case ThreadPool suite had one failure in each port, the 36-processor starvation test. The handoff records the same failure on stock and #138808. The earlier queues change fixed it. Deferral does not.

## Capacity and CPU scaling

![Closed-loop throughput at each processor limit and CPU cost per reply at equal rates](results/web-round2/comparison.png)

**Throughput rose at every CPU count.** With 16 processors the primary stock service achieved 10.24 times its one-CPU rate on x86 and 12.10 times its one-CPU rate on Arm. Per processor that is 64% and 76% of the one-CPU figure. Revision 3 reached 72% and 78% of its own one-CPU rate per processor. This is a whole-service measurement. At 16 CPUs, GC, network, application work and available concurrency also limit scaling.

### Why half the CPU can mean nearly the same peak

The percentage saved changes with demand. A wake can be expensive if another worker takes the only item and the newly woken worker spins. With a backlog, the second worker has more chances to do useful work. The zero-spin control supports this explanation. On x86 at 1×, changing only stock’s spin setting cut CPU time per reply from 182.6 to 85.9 µs. At 8× that difference was 73.9 versus 67.5 µs. This is evidence for a large load-dependent cost. It does not attribute every CPU cycle to the semaphore.

| CPU µs per validated file reply | 1× | 4× | 8× | Own unrestricted peak | CPUs at that peak | Peak replies/s |
|---|---:|---:|---:|---:|---:|---:|
| x86 stock | 182.6 | 128.8 | 73.9 | 66.8 | 13.75 | 206,102 |
| x86 #138808 | 101.8 | 90.1 | 75.2 | 65.6 | 13.84 | 211,269 |
| x86 R3 | 75.0 | 77.7 | 73.2 | 65.1 | 14.02 | 215,670 |
| Arm stock | 236.0 | 178.5 | 118.5 | 95.7 | 14.50 | 151,822 |
| Arm #138808 | 164.2 | 132.1 | 115.4 | 93.1 | 14.72 | 158,272 |
| Arm R3 | 113.4 | 123.2 | 113.3 | 94.3 | 14.26 | 151,389 |

The first three columns compare identical arrival schedules. The last three use a separate closed-loop test at 512 lanes where each server sets its own pace. There the R3 difference in CPU per reply shrank to about **2.5% on x86 and 1.4% on Arm**. At 1× the work itself could fit on one CPU under the calibration protocol. With one processor, stock took 52.7 µs per reply on x86 and 77.0 µs on Arm. Expanding the CPU set also changes GC configuration and available parallelism. The two protocols have different arrival patterns.

At the six unrestricted file peaks above, the clients used at most 2.77 CPUs for 12 driver threads, with at most 1.17 Gbit/s in either direction and no network allowance increments. On a separate x86 pair, lowering the driver to eight threads moved stock from 204,010 to 206,594/s and R3 from 207,950 to 221,268/s. The first stock trial was variable. On the Arm settings pair the same reduction moved stock from 152,626 to 161,648/s and R3 from 155,592 to 164,297/s. We always ran the eight-worker control second, so this could reflect warm-up, arrival spacing, scheduling or run order. Treat small peak differences cautiously. These controls make a simple client CPU or link ceiling unlikely for the file test. Server CPU stayed below 16, so a sampled peak cannot establish the theoretical CPU ceiling.

## Round 2 on x86

### Closed-loop capacity

Each cell gives peak correct replies/s over the measured concurrency settings. The last column uses unrestricted affinity after the fixed-rate ladder. The preceding 16-CPU column uses an explicit mask during the scale test. Both give the process access to all processors. They differ in load history and process lifetime. A dash marks a combination we did not test.

| Database and variant | 1 CPU | 2 | 4 | 8 | 16 | Unrestricted |
|---|---:|---:|---:|---:|---:|---:|
| File stock | 18,928 | 34,312 | 69,783 | 137,270 | 193,740 | 206,102 |
| File R3 | 18,419 | 35,523 | 69,452 | 136,531 | 212,876 | 215,670 |
| File #138808 | — | — | — | — | — | 211,269 |
| File #139674 on | — | — | — | — | — | 207,837 |
| Socket stock | 16,480 | — | — | — | 187,642 | 187,571 |
| Socket R3 | 16,135 | — | — | — | 184,728 | 192,466 |
| Socket #138808 | — | — | — | — | — | 178,605 |
| Socket #139674 on | — | — | — | — | — | 183,585 |

* **Increasing concurrency eventually buys queueing.** With stock on one CPU, 32, 128 and 512 lanes gave 18,520, 18,928 and 17,964 file replies/s. P99 rose from 2.81 to 11.58 to 43.34 ms. On two CPUs the rates were 33,462, 34,312 and 33,086, with p99 of 1.92, 6.80 and 21.40 ms. Beyond 128 lanes neither width collapsed or got faster. With 16 CPUs, concurrency still helped at 512 lanes.
* **The one-CPU file test favored stock in both orders.** R3 trailed by 2.7% in the scale pass. In [reverse order](results/web-round2/x2/TABLES.md#recheck) it reached 18,527 against 18,759, down 1.2%. R3 was 2.1% lower with one CPU and sockets. In the file test with 2, 4 and 8 CPUs it was 3.5% ahead, 0.5% behind and 0.5% behind.
* **A 16-CPU gain depends on the comparison.** R3 was 9.9% ahead of the first stock file peak but only 4.6% ahead on unrestricted affinity. Stock itself differed by 6.4% between these two tests. R3 led #138808 by 2.1% unrestricted. At the same 128 lanes, R3 handled 214,972 replies/s against 176,554 on stock, with p99 of 1.62 versus 2.08 ms. See [the full concurrency sweep](results/web-round2/x2/TABLES.md#file).
* **Socket peaks require caution.** R3 trailed stock by 1.6% at 16 CPUs and led by 2.6% unrestricted. Twelve capacity windows crossed the bandwidth screen. These are achieved rates on this pair. They do not establish the ThreadPool's CPU limit.

### Equal requests per second

[All seven variants at all six loads](results/web-round2/MATCHED.md) include the same arrival plans in each block. From ¼× to 4×, R3 saved 40–67% of stock CPU on file reads and 41–66% on sockets. Against #138808 alone those ranges were 14–31% and 17–27%. The extra saving faded at 8×. R3 used 11.06 versus 11.17 stock CPUs for files, and 10.54 versus 10.29 for sockets.

At 1× file load the respective process costs were 182.60 µs per validated reply on stock, 101.83 µs on #138808 and 75.01 µs on R3. But R3's two p99 measurements were 1.113 and 0.670 ms, versus 0.674 and 0.783 for stock and 0.737 and 0.668 for #138808. The high R3 tail lasted throughout the window. The slower run spent over 99% of its slowest 1% of replies' elapsed time between sending and validating the response. That interval includes the network as well as the service. A separate high tail on stock with spin disabled cautions against blaming the watcher from timing alone.

At 8× file load stock's two p99 values were 6.70 and 2.94 ms. Waiting between release and send accounted for 81% and 41% of the total elapsed time in the slowest 1% of replies. A lane can wait behind an earlier request, so reporting from send alone would hide some of the cost of saturation.

### Where the x86 CPU saving came from

At the same 18,928 file requests/s, #138808 cut user-mode CPU from 3.02 to 1.47 while kernel CPU rose from 0.43 to 0.46. With R3 the corresponding figures were 1.12 and 0.30. The [process counters](results/web-round2/x2/results-file.jsonl) include all service threads. These changes are consistent with avoiding both spinning and some cross-thread handoffs.

Two controls help separate the mechanisms.

* Adding deferral directly to stock took 1.60 CPUs with 0.857 ms p99. The enabled upstream draft took 2.69 CPUs with 0.694 ms p99. Both reduced CPU compared with stock. The draft's p99 was 9 µs below #138808 and 197 µs below R3 in this comparison.
* With spin disabled on **both** builds, R3 used 1.32 CPUs against stock's 1.62, about 18% less. In the two windows, voluntary switches on ThreadPool workers fell from 3.50–3.51 per reply to 1.18–1.19. Those per-thread estimates use the tasks still visible in Linux at sample time. Departing threads can take their counters with them. Several default-setting windows have negative counter differences and cannot support this comparison. Process CPU accounting survives thread exit.

## Round 2 on Arm

### Closed-loop capacity

| Database and variant | 1 CPU | 2 | 4 | 8 | 16 | Unrestricted |
|---|---:|---:|---:|---:|---:|---:|
| File stock | 12,978 | 22,865 | 45,211 | 82,169 | 157,014 | 151,822 |
| File R3 | 12,792 | 22,461 | 45,379 | 84,489 | 159,159 | 151,389 |
| File #138808 | — | — | — | — | — | 158,272 |
| File #139674 on | — | — | — | — | — | 153,820 |
| Socket stock | 11,842 | — | — | — | 159,198 | 154,769 |
| Socket R3 | 11,107 | — | — | — | 156,244 | 163,610 |
| Socket #138808 | — | — | — | — | — | 155,950 |
| Socket #139674 on | — | — | — | — | — | 152,899 |

On stock with one CPU, the 32-, 128- and 512-lane file tests completed **12,734, 12,978 and 10,980 replies/s**. P99 rose from 4.57 to 17.50 to 61.58 ms. With two CPUs, 32 lanes already reached 22,865/s, followed by 22,794 and 22,176/s. P99 climbed from 3.30 to 9.73 to 31.15 ms. Moving from 128 to 512 lanes thus gave a visible throughput loss on one CPU and mostly bought queueing on two.

On one CPU R3 also lost throughput at 512 lanes, from 12,792 down to 10,868/s. Against the best stock observations, the R3 file peaks were 1.4% lower on one CPU, 1.8% lower on two, 0.4% higher on four, 2.8% higher on eight and 1.4% higher on sixteen. At 16 CPUs and 128 lanes, R3 completed 149,040/s at 2.82 ms p99 against 144,854/s at 2.94 ms on stock. See the [individual Arm sweeps](results/web-round2/a2/TABLES.md#file).

In [reverse order](results/web-round2/a2/TABLES.md#recheck), R3 reached 12,611/s and stock reached 13,214/s on one CPU. That 4.6% loss reinforced the small-core concern. R3 trailed stock by 6.2% with one CPU and the socket backend. At 16 CPUs the socket result was 1.9% lower with a fixed mask and 5.7% higher in the unrestricted run. Twelve socket capacity windows crossed the bandwidth screen. There was no allowance counter increase during HTTP.

### Equal requests per second

At 12,978/s, stock, #138808, the enabled draft and R3 used 3.058, 2.128, 2.718 and 1.470 CPUs respectively. R3 saved 52% against stock and 31% against #138808. Median p99 fell from 0.743 to 0.628 ms against stock, yet the first block was 75 µs slower and the second 305 µs faster. At 4× both blocks were slower on R3, by 413 and 212 µs. This is a meaningful counterexample to a claim of universally unchanged latency. At 8×, R3’s CPU advantage over stock fell to 4.4%.

R3 directly on stock took 1.597 CPUs at 1×, with 0.540 ms p99. Stock with spin disabled took 1.860 CPUs and 0.962 ms. R3 with spin disabled took 1.419 CPUs and 0.698 ms. At 4×, stock with spin off cost 122.0 µs per reply against 123.2 µs for R3 with default spin. The ranking depends on load and spin policy.

On sockets at 11,841/s, stock used 3.248 CPUs, #138808 used 1.965, the enabled draft used 3.106 and R3 used 1.431. Their p99 values were 0.322, 0.329, 0.318 and 0.347 ms. R3 saved 38–69% of stock CPU through 4×, and still saved 12% at 8×. Against #138808, R3 saved 27% at 1×. The one-CPU capacity table rounds the peak to the nearest reply/s. The controller truncates it when setting the offered rate.

### What did the p99 differences mean in practice?

In the primary sessions there was one expired arrival in a 75,712-request stock x86 file window at ½×, in the reversed block. No incorrect reply was observed. All seven variants use only the first block at that rate in the matched table. We kept the expired arrival in the [underlying results](results/web-round2/x2/windows.csv). No fixed-rate window on the primary pairs crossed the network or driver limits.

The [latency and CPU comparisons](results/web-round2/LATENCY.md) show p50, p99, p99.9 and counts over 5 ms for individual pairs, including the later experiments. The following counts sum correct replies taking more than 5 ms across both primary pairs and both database modes. Within each row every variant received the same set of arrival plans. These totals weight higher-rate tests more heavily and give file mode two blocks to socket mode's one. They describe this sample. They cannot estimate the error rate of a future service.

| Load | Requests per build | Stock | #138808 | #139674 on | R3 |
|---|---:|---:|---:|---:|---:|
| ¼× | 184,256 | 15 | 0 | 0 | 0 |
| ½× | 292,816 | 0 | 0 | 0 | 0 |
| 1× | 737,064 | 11 | 0 | 23 | 0 |
| 2× | 1,474,128 | 0 | 63 | 14 | 14 |
| 4× | 2,948,256 | 43 | 27 | 731 | 235 |
| 8× | 5,896,512 | 26,933 | 10,641 | 9,946 | 4,220 |

At 1× R3 had zero replies over 5 ms despite the higher x86 file p99. At 4× R3 had more such replies than stock. A single x86 file window accounts for 132 of those 235 replies, and a single Arm socket window accounts for another 83. At 8× stock had more. The answer depends on which part of the tail matters.

The [counts over 1, 2 and 5 ms](results/web-round2/THRESHOLDS.md) put the p99 change in context. We counted the first two thresholds after the test. At 1× **all 737,064 R3 replies were within 2 ms**. The same was true of #138808. On x86 file reads, 1,976 R3 replies took more than 1 ms, compared with 47 on stock and 17 on #138808 out of 302,848 each. Of the R3 total, 1,975 came from the first block. At 4× on Arm file reads, the increase was visible in both blocks. Across them 2.71% of R3 replies exceeded 1 ms, compared with 0.31% on stock and 0.84% on #138808.

## Which settings help?

The follow-up used a fresh pair per architecture, an independent R1 and six-second windows. The [settings matrix](results/web-round2/TUNING.md) shows the observations, flags, block counts and matched differences. Most file variants ran twice in opposite order. The threshold and combined settings are single-pass screens. The socket comparison used one block. Each CPU number below is the cost of the service process, including the runtime's other threads.

### x86

Stock, #138808, #139674 with both switches on, and R3 used **3.47, 1.91, 2.62 and 1.35 CPUs** at the new file R1 of 19,107/s. The respective p99 values were **0.494, 0.500, 0.561 and 0.674 ms**. Both R3 runs lost latency to stock at that rate. At the new socket R1 of 16,551/s the same order gave 3.31, 1.77, 3.09 and 1.45 CPUs, with p99 of 0.472, 0.496, 0.460 and 0.431 ms. This repeated the CPU savings. File latency remained a problem.

* A 10 µs threshold largely removed R3's advantage over #138808 at 1× file demand (1.91 CPUs each). Raising the default 50 µs threshold to 100 µs used 1.35 CPUs and gave 0.607 ms p99. Allowing only the executing worker to defer a request, level 1, took 1.40 CPUs and 0.639 ms. Level 1 plus zero spin used 1.30 CPUs and gave 0.518 ms in a single block.
* Capping R3 spin at 4 µs took 1.32 CPUs and gave 0.518 ms p99 at 1×. At 4× its p99 reached 1.177 ms versus 0.788 ms on stock. Zero spin on R3 took 1.29 CPUs and gave 0.528 ms p99 at 1×. With one, two and four processors the same variant peaked at 18,672, 33,098 and 70,091 replies/s, down 2.3%, 5.4% and 1.4% from stock. #138808 achieved 19,221, 35,843 and 72,081. With one processor the semaphore already skips spinning.
* Turning spin off on #138808 itself gave 1.63 CPUs and 0.502 ms, close to 1.62 CPUs and 0.471 ms on stock with spin off. At 1× socket load the cheapest configuration in the comparison was R3 without spin, 1.28 CPUs and 0.420 ms. None of these settings established a win across both modes and the small CPU counts.

### Worker limits versus processor limits

These targeted file comparisons used stock with **all 16 CPUs available**. We set both `DOTNET_ThreadPool_ForceMinWorkerThreads` and `DOTNET_ThreadPool_ForceMaxWorkerThreads` where indicated. The service's info endpoint confirmed both values. These limits apply to managed workers. Network polling, GC and other runtime threads can still run. The first block at 1× gives a matched comparison with the single worker-limit trials.

| x86 stock setting | Service CPUs | p99 ms | Correct replies/s at 512 lanes |
|---|---:|---:|---:|
| Defaults | 3.46 | 0.506 | 204,010† |
| Spin off | 1.62 | 0.445 | 212,434 |
| Spin off, min 1 max 1 | 1.10 | 1.878 | 20,322 |
| Spin off, min 2 max 2 | 1.46 | 0.732 | 39,360 |
| Spin off, min 1 max 4 | 1.24 | 0.994 | 67,860† |

† The per-second throughput CV exceeded 3%. The best observed rates with one and two workers were 21,686 and 40,075/s, both at 128 lanes. The one-to-four setting varied substantially at both concurrencies. A hard cap can fit a known, narrow load envelope. It sacrifices the service's ability to absorb a surge. Turning spin off alone left much more headroom.

### Arm settings

At 13,090/s, the Arm file medians for stock, #138808, #139674 with both switches and R3 were **3.09, 2.17, 2.72 and 1.49 CPUs**. P99 was 0.541, 0.592, 0.604 and 0.524 ms respectively. R3's p99 was lower than stock in each block, by 28 and 8 µs.

* Zero spin alone cost 1.83 CPUs on stock and 1.84 on #138808. On R3 it reduced CPU to 1.40 and increased p99 to 0.655 ms. The capacity sweep with R3 spin off was 4.6%, 1.8% and 3.0% below stock at one, two and four CPUs. #138808 alone trailed by 4.1% at one and led by 4.4% and 3.2% at two and four.
* R3 with a 10 µs threshold cost 2.20 CPUs at 1×. At 100 µs it used 1.46 and p99 was 0.601 ms. Restricting deferral to the executing worker and disabling spin gave 1.42 CPUs with p99 of 0.477 ms. By 4× that variant had a p99 of 1.189 ms versus 1.045 on stock. These single-block tests did not establish a better default.

The [Arm socket comparison](results/web-round2/TUNING.md#arm-socket) scheduled 11,633/s for a single block. Stock used 3.21 CPUs and #138808 used 1.95. Turning off spin on stock got it down to 1.66, versus 1.45 for R3 and **1.25 for R3 with spin off**. Their p99 values in the same order were 0.299, 0.333, 0.328, 0.352 and 0.337 ms. Across the five offered rates, R3 with spin off saved 43–73% of stock's CPU and changed p99 by −59 to +38 µs. At 4× it recorded two replies over 5 ms against zero on stock. All 512-lane socket measurements crossed the bandwidth screen. This setting merits a workload-specific trial, especially where the pool already runs with spin off.

### Worker limits on Arm

Here too, all 16 CPUs remained available. The first block scheduled 13,090 requests/s for six seconds. Each variant eventually returned 78,540 correct replies.

| Arm stock setting | Service CPUs | p99 ms | Replies over 5 ms | Correct replies/s at 512 lanes |
|---|---:|---:|---:|---:|
| Defaults | 3.08 | 0.533 | 0 | 152,626 |
| Spin off | 1.83 | 0.641 | 0 | 145,707 |
| Spin off, min 1 max 1 | 1.05 | 27.691 | 77,870 | 12,121† |
| Spin off, min 2 max 2 | 1.45 | 0.868 | 0 | 28,176 |
| Spin off, min 1 max 4 | 1.36 | 5.539 | 1,709 | 46,297 |

† High CV. At 128 lanes the single worker handled 13,845/s. At the scheduled 13,090/s that same worker delivered 13,047/s inside the window and median latency rose to 18 ms. Almost all of the slowest 1% of elapsed time was between sending the request and validating its reply. Running out of queueing headroom can hurt latency before it costs much average throughput. Two workers carried this rate well but left substantially less spare throughput than an uncapped pool. The one-to-four range also showed why a higher maximum alone does not guarantee a fast response.

## What drives p99?

On x86 we saw occasional runs where file p99 remained high for a whole window, even though the median barely changed. The pattern also occurred on stock without spin. To test for a GC contribution, we ran a separate [EventPipe diagnostic](results/web-round2/x3/gc-overlap.csv) at 19,107/s. The same two guests were still running. We made no changes to the HTTP driver or service binary. Each row covers one six-second window with tracing enabled.

| Runtime | Dynamic GC adaptation | Suspensions | Median suspension µs | p99 ms | Slowest replies near GC | Shifted control |
|---|---|---:|---:|---:|---:|---:|
| Stock | Default | 138 | 590 | 0.555 | 1,140 / 1,147 | 0 / 1,147 |
| R3 | Default | 139 | 596 | 0.589 | 1,134 / 1,147 | 20 / 1,147 |
| R3 | Off | 11 | 1,160 | 0.212 | 438 / 1,147 | 19 / 1,147 |
| Stock | Off | 9 | 755 | 0.193 | 181 / 1,147 | 3 / 1,147 |

We selected the slowest 1% by scheduled latency. For each, we checked whether the send-to-validation interval touched a GC suspension through restart, with a 1 ms margin for cross-host and event timestamp alignment. Both clocks reported synchronization, with absolute offsets below 10 µs at the checks. We shifted each request interval by 7 ms as a control. The reader reported no lost events. About 6% of all exchanges were near a suspension with adaptive GC, compared with about 99% of the slowest replies.

With `DOTNET_GCDynamicAdaptationMode=0` the service reported 16 GC heaps in every heap event. With the default setting the observed counts ranged from 6 to 14. Less frequent suspensions moved some of the impact beyond the 99th percentile. R3 still had a higher p99 in both traced comparisons. These data implicate GC in the tail. They cannot isolate why the scheduler affected any particular request. Tracing adds work, and turning adaptation off also changes memory behavior. The uninstrumented comparisons with default GC remain the basis of the verdict.

The [Arm diagnostic](results/web-round2/a3/gc-overlap.csv) repeated this test at 13,090/s. With default GC, **all 786 of the slowest replies** on stock and all 786 on R3 were near a suspension. The shifted control found zero in both windows. Only 4.2% of all replies were near a suspension. Stock recorded 82 suspensions with p99 latency of 639 µs, R3 recorded 85 with p99 of 561 µs. With adaptation off, each recorded seven suspensions. Then 141 of 786 slow replies on stock and 125 on R3 were near one, and p99 fell to 191 and 232 µs. The order of the two runtimes changed with the GC setting. These are four short diagnostic windows with no lost events.

## What revision 4 changes

1. The runtime now defaults to no deferral when it sees only one processor. This avoids timing every item and running a watcher when there is no second processor available. The explicit setting still takes precedence.
2. A worker about to wait skips spinning when another worker is processing short items, the watcher is running and fewer shared requests are pending than there are eligible workers. Under that condition the next external enqueue can defer its wake, so the retiring worker would be polling for a signal that might never arrive. The existing semaphore still handles races. This changes only the wait policy, and leaves the normal adaptive spin path available otherwise.

The [local revision 4 checks](results/deferral/rev4-library-suites.txt) reproduced the same library results including the known 36-processor failure. Twelve process-isolated checks verified default and explicitly selected modes on one, two and sixteen reported processors. Each completed four interleaved chains and a local signal while another worker waited. This is functional coverage, with no performance inference from those checks.

Under a whole-Mac reservation, we ran the [cost probe](results/deferral/rev4-cost1.txt) and [reversed its order](results/deferral/rev4-cost2.txt). On the 1 µs serial chain, R4 used 1.01 CPUs at 908–951 thousand items/s. The same stock runs used 5.77–8.08 CPUs at 603–672 thousand/s and #138808 used 1.19–1.67 at 697–731 thousand/s. R4's sixteen local chains reached 12.72–13.57 million/s versus stock's 12.21–12.71 million/s. R4 still took 20 µs in the 10 µs fork/join case versus 11 µs for stock and 12 µs for #138808. The [stall probe](results/deferral/rev4-stall.txt) still saw a 1,144 µs maximum on R4, compared with 1,154 µs on R3, 117 µs on stock and 79 µs on #138808. A short recent history is a fallible predictor of how long the next item will run.

### Revision 4 on x86

On the [fresh x86 pair](results/web-round2/x4/TABLES.md), the file reference was 18,905/s. With the same two blocks in opposite orders for all five variants, the median CPU / p99 in ms at that rate was **3.535 / 0.795** on stock, **1.923 / 1.107** on #138808, **2.686 / 0.626** on #139674, **1.436 / 0.711** on R3 and **1.313 / 0.750** on R4. The R4 CPU savings were 63% versus stock and 32% versus #138808. P99 moved from 659 to 825 µs in the first stock-to-R4 comparison and from 930 to 675 µs in the second. The direction reversed. Against stock, median R4 p99 was 7 µs higher at ½×, 6 µs higher at 2× and 133 µs lower at 4×. The [five-way validation table](results/web-round2/VALIDATION.md) includes every rate.

The 1-, 2-, 4-, 8- and 16-CPU file peaks were 18,930, 34,542, 70,123, 135,259 and 204,179/s on R4. The stock equivalents were 18,905, 35,045, 69,799, 139,296 and 193,004/s. The 16-CPU R4 peak exceeded the variability screen. With unrestricted affinity, R4 peaked at 216,233/s against stock's 209,399, #138808's 211,154, #139674's 208,541 and R3's 217,929. At 128 lanes the same R4 process managed 184,478/s, close to stock's 181,947 but far short of #138808's 206,916 and R3's 217,929. A peak across lane counts conceals this difference.

On sockets, the p99 increase was measurable and small in absolute time. At 16,605/s, the R4 p99 exceeded stock in **both** blocks (1.082 versus 0.886 ms and 1.023 versus 0.955 ms). Its median was higher at every scheduled rate from ¼× through 8×. At 1× it cost 1.386 CPUs versus stock's 3.375, #138808's 1.823, the draft's 3.109 and R3's 1.460. The two-block p99 values in that order were 1.053, 0.921, 0.902, 0.927 and 0.954 ms. The unrestricted peaks were 191,468/s for R4 versus 188,515/s for stock. Both crossed the bandwidth screen. Avoiding spin when an eligible worker might take the next request saved CPU without meeting the joint target.

The [reversed one-CPU file run](results/web-round2/x4/TABLES.md#recheck) gave 18,689 for R4 against 19,038 for stock, a 1.8% loss after a 0.1% lead in the first sweep. R4 does not defer on that CPU count. This reversal illustrates how much short single-CPU measurements can move even when deferral is inactive.

**Is the socket penalty material?** That depends on the service's latency target. At 1× on this pair the increase in p99 was 132 µs and the median delay increased 18 µs. Neither runtime exceeded the 5 ms diagnostic threshold in 199,260 requests apiece, and R4 needed 59% less CPU. At 4×, p99 rose by 142 µs, but p99.9 fell from 3.102 to 2.544 ms and the count over 5 ms fell from 71 to 1 out of 797,040. At 8× those counts were 4,603 versus 3,699 per 1,594,080. A service with enough latency margin could reasonably prefer this tradeoff. These short samples cannot predict a production error budget, and the strict test still counts a repeated p99 increase as a loss.

### Revision 4 on Arm

The [Arm validation pair](results/web-round2/a4/TABLES.md) scheduled 12,759 file requests/s at 1×. Stock used 3.035 CPUs, #138808 used 2.038, the enabled draft 2.587, R3 1.391 and **R4 1.345**. Median p99 in the same order was 0.790, 0.766, 0.564, 0.662 and **0.616 ms**. Against stock, R4 was 12 µs slower in the first block and 360 µs faster in the second. R4 saved 39–62% of stock CPU through 4×. At 4× p99 improved in both blocks, yet 14 replies exceeded 5 ms compared with three on stock in 612,432 each. At 8× R4 saved only 7.8% of CPU.

| Arm file | 1 CPU | 2 | 4 | 8 | 16 | Unrestricted 128 lanes | Unrestricted 512 lanes |
|---|---:|---:|---:|---:|---:|---:|---:|
| Stock | 12,760 | 22,200 | 45,244 | 84,956 | 157,284 | 143,078 | 152,101 |
| #138808 | 13,017 | 22,763 | 44,132 | — | — | 150,229 | 154,740 |
| #139674 on | — | — | — | — | — | 142,242 | 152,272 |
| R3 | 12,162 | 21,835 | 43,898 | — | — | 141,915 | 157,566 |
| R4 | 12,889 | 21,096 | 43,121 | 82,867 | 159,088 | 141,113 | 157,414 |

The one-CPU change recovered the 4.7% R3 loss in this sweep. R4 was 1.0% ahead of stock at one CPU but behind by **5.0%, 4.7% and 2.5%** at two, four and eight. The process used 1.98, 3.95 and 7.89 CPUs at those three peaks. At sixteen R4 led by 1.1%, and at the unrestricted peak by 3.5%. The only flagged file window in the entire session was R3 at 512 lanes on one CPU, away from its peak.

In the [reverse-order file repeat](results/web-round2/a4/TABLES.md#recheck), the one-CPU peaks were 12,834/s on stock, 12,870 on #138808 and 12,954 on R4. R4 was again within 1% of stock.

At **11,270 socket requests/s**, stock, #138808, the draft, R3 and R4 took 3.101, 1.859, 3.010, 1.418 and **1.289 CPUs** respectively. The corresponding p99 values were 0.333, 0.350, 0.353, 0.374 and **0.361 ms**. The 28 µs median increase over stock appeared in both blocks. R4 saved 58% of stock CPU and 31% relative to #138808. All 135,240 replies per runtime met 5 ms. At 2× R4 added 153 µs at p99 and at 4× it was within 4 µs of stock. At 8× the 293 µs increase at p99 coincided with a 1.03 ms decrease at p99.9. R4 had 205 replies over 5 ms versus 1,040 on stock out of 1,081,920 each.

In the socket capacity test, R4 trailed stock at one CPU (11,162 versus 11,270/s). At unrestricted 128 lanes R4 handled 142,710/s, **4.9% below stock** at 150,078 and behind #138808 at 150,379. At 512 lanes it reached 156,325/s versus 157,721 for stock. All seven 512-lane socket windows on the full machine crossed the bandwidth screen.

[Matched data for R4](results/web-round2/VALIDATION.md) · [Service CPU](results/web-round2/validation-service-cpu.png) · [p99 by offered load](results/web-round2/validation-tail.png)

## Revision 5 and fork/join work

A worker can post a short task and then do equally long work on its own. If we defer its first wake, those two pieces can run serially. R5 records the first enqueue time on the worker. At completion it updates the average remaining time after that enqueue, giving the latest sample one eighth of the weight. If the average reaches one eighth of the short-item threshold (6.25 µs by default), R5 asks for help. It keeps sampling so it can defer again after a return to short continuations. This adds a timestamp read to the first enqueue on an eligible worker. The policy for external producers is unchanged.

Across [the first run](results/deferral/rev5-cost1.txt) and [the reverse order](results/deferral/rev5-cost2.txt) under the whole-machine checkout, the 10 µs fork/join case improved from 20 µs on R4 to 14–15 µs on R5. Stock took 12 µs. The 25 µs case still took 27–30 µs against 27 µs for stock. R5's single chain used 1.00–1.01 CPUs at 899–944 thousand items/s across global and local queues. Sixteen local chains varied from 12.49 to 13.19 million/s on R5. R4's 7.95–11.25 million/s in this run was below its earlier result, so these measurements cannot establish a parallel-throughput gain. The [blocking probe](results/deferral/rev5-stall.txt) still reached 1,163 µs. The [library and override checks](results/deferral/rev5-library-suites.txt) reproduced the R4 outcome.

### Revision 5 at equal demand

Two blocks per row on fresh pairs, one in each order. Each cell shows the **median service CPUs / p99 ms**. These reference rates come from a new stock calibration. Compare R5 with R4 on these same hosts. [All five runtimes and six loads](results/web-round2/REVISION5.md) include the individual p99 observations at 1×.

| Mode | Requests/s | Stock | #138808 | #139674 on | R4 | R5 | R5 vs stock CPU | Δp99 µs |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| x86 file | 18,962 | 3.458 / 0.723 | 1.895 / 0.616 | 2.642 / 0.698 | 1.281 / 0.657 | 1.271 / 0.655 | −63.2% | −69 |
| x86 socket | 16,454 | 3.343 / 0.788 | 1.793 / 0.901 | 3.182 / 0.936 | 1.417 / 0.913 | 1.388 / 0.946 | −58.5% | +159 |
| Arm file | 12,648 | 3.037 / 0.556 | 2.110 / 0.670 | 2.584 / 0.617 | 1.386 / 0.633 | 1.379 / 0.698 | −54.6% | +142 |
| Arm socket | 11,730 | 3.088 / 0.417 | 1.927 / 0.436 | 2.999 / 0.410 | 1.379 / 0.457 | 1.506 / 0.443 | −51.3% | +26 |

From ¼× through 4×, R5 used less CPU than stock in **40 of 40** matched windows on these two pairs and less than #138808 in **39 of 40**. P99 exceeded stock in 25 windows, eight by more than 100 µs. At 1×, stock had 1,603 replies over 1 ms and six over 2 ms. R5 had 2,313 and 16 respectively. Only one of the 717,528 stock replies exceeded 5 ms, compared with zero on R5. These counts combine two architectures and two kinds of request and weight each reply equally. See the [threshold tables](results/web-round2/THRESHOLDS.md) for each comparison.

![R5 file CPU, p99 and percentage savings relative to stock](results/web-round2/revision5-file-cpu.png)

![R5 socket CPU, p99 and percentage savings relative to stock](results/web-round2/revision5-socket-cpu.png)

### Revision 5 on x86

The [R5 validation pair on x86](results/web-round2/x5/TABLES.md) used the same protocol as the R4 pair. R5 replaced R4 as the candidate, and R4 replaced R3 as the previous version. All five variants received the same fixed-rate requests within each block. See the [matched windows](results/web-round2/REVISION5.md).

At 18,962 file requests/s, R5 used **1.271 CPUs** against 3.458 on stock, 1.895 on #138808, 2.642 on the draft and 1.281 on R4. R5's p99 was 0.655 ms versus 0.723 on stock, 0.616 on #138808, 0.698 on the draft and 0.657 on R4. Stock and R5 each had zero replies over 5 ms. At twice that rate R5's p99 rose by 228 µs relative to stock. The two R5 windows were 0.819 and 1.354 ms against 0.967 and 0.750 ms on stock. At 4× R5's p99 was 149 µs lower. R5 saved 43–67% of stock's CPU across ¼× through 4×. The differences from R4 at 1× were too small to call an improvement in HTTP.

| x86 file | 1 CPU | 2 | 4 | 8 | 16 | Unrestricted 128 lanes | Unrestricted 512 lanes |
|---|---:|---:|---:|---:|---:|---:|---:|
| Stock | 18,963 | 34,148 | 69,949 | 138,533 | 201,099 | 180,221 | 204,533 |
| #138808 | 19,096 | 35,593 | 71,895 | — | — | 196,895 | 209,932 |
| #139674 on | — | — | — | — | — | 177,208 | 203,486 |
| R4 | 19,112 | 34,803 | 69,826 | — | — | 186,118† | 212,486 |
| R5 | 19,012 | 35,646 | 70,343 | 134,471 | 209,920 | 180,831 | 206,424 |

† The per-second CV exceeded 3%. The R5 one- and four-CPU results were within 1% of stock. R5 led by 4.4% at two CPUs, trailed by 2.9% at eight and led by 4.4% at sixteen. R4 also trailed stock by 2.9% at eight on its own pair. On unrestricted affinity R5's best throughput was 0.9% over stock, 1.7% under #138808 and 2.9% under R4.

In the [reverse-order one-CPU repeat](results/web-round2/x5/TABLES.md#recheck), the best rates were 18,876/s for stock and 19,097/s for R5, a 1.2% lead. Neither ordering reproduced the R3 single-CPU loss.

At **16,454 socket requests/s**, R5 used 1.388 CPUs, down 58.5% from 3.343 on stock and 22.6% from 1.793 on #138808. The draft used 3.182 and R4 used 1.417. P99 increased in both blocks against stock. The medians were 0.788 ms on stock, 0.901 on #138808, 0.936 on the draft, 0.913 on R4 and **0.946 on R5**. R5 added 159 µs at p99 and 15 µs at p50. Of 197,448 requests each, stock had one over 5 ms and R5 had none.

The socket latency penalty grew at 4×. R5 saved 45% of CPU but p99 was **2.010 versus 1.329 ms**. In [789,792 replies per runtime](results/web-round2/x5/latency-counts.csv), 8,485 took more than 2 ms on R5 (1.074%) against 1,725 on stock (0.218%) and 947 on #138808 (0.120%). R5 had more than stock in both blocks. Neither R5 nor stock exceeded 5 ms. At 8×, the smaller CPU saving of 14% came with 5,043 replies over 5 ms versus 3,516 out of 1,579,584 on stock. Of those 5,043 on R5, 4,932 came from the first block. The [full traces summarized by load](results/web-round2/x5/TABLES.md#net) show why the tail needs repeated measurement.

Socket capacity at one CPU was 16,346/s on R5 against 16,454 on stock. With unrestricted affinity at 128 lanes, R5 reached 142,820/s, 4.8% below stock's 150,002/s. R4 reached 143,688, the draft 151,175 and #138808 170,302. The last rate crossed the bandwidth screen. At 512 lanes R5 led stock by 4.9%, but every variant crossed that screen and stock also had high variability. A clear capacity win remains unproven.

### Revision 5 on Arm

The [R5 Arm pair](results/web-round2/a5/TABLES.md) scheduled 12,648 file requests/s at 1×. R5 used **1.379 CPUs** versus 3.037 on stock, 2.110 on #138808, 2.584 on the draft and 1.386 on R4. R5 saved 55% versus stock and 35% versus #138808. The respective p99 values for R5, stock, #138808, the draft and R4 were 0.698, 0.556, 0.670, 0.617 and 0.633 ms. Compared with stock, R5 added 63 and 220 µs in the two blocks at 1×, and 233 and 313 µs at 2×. At 4× the same comparison favored R5 by 84 and 75 µs. Neither R5 nor stock exceeded 5 ms in any scheduled file trial through 4×. At 8× R5 saved 10% CPU and had 1,077 replies over 5 ms versus 868 on stock, with 1,066 of the R5 misses in one block.

| Arm file | 1 CPU | 2 | 4 | 8 | 16 | Unrestricted 128 lanes | Unrestricted 512 lanes |
|---|---:|---:|---:|---:|---:|---:|---:|
| Stock | 12,649 | 22,608 | 43,635 | 85,311 | 154,537 | 138,796 | 146,698 |
| #138808 | 12,677 | 22,671 | 43,283 | — | — | 146,431 | 153,513 |
| #139674 on | — | — | — | — | — | 144,260 | 153,157 |
| R4 | 12,737 | 22,661 | 43,407 | — | — | 146,274 | 144,222 |
| R5 | 12,779 | 22,106 | 44,359 | 82,312 | 153,132 | 145,615 | 151,916 |

R5 was within 2.3% of the best observed stock throughput at every width except eight CPUs, where it trailed by 3.5%. R4's 5% loss at two CPUs on the previous pair shrank to a 0.2% lead on this pair. The one observation per width and concurrency cannot resolve differences this small. Unrestricted, R5 beat stock by 3.6% at 512 lanes but fell about 1% below each upstream patch.

In the [one-CPU reverse order](results/web-round2/a5/TABLES.md#recheck) R5 fell to 12,354/s against 12,888 for stock. That is a 4.1% loss after a 1.0% lead in the first order. The two sweeps disagree even though R5 turns deferral off on one CPU. These measurements cannot show a consistent one-CPU advantage.

At **11,730 socket requests/s** R5 used 1.506 CPUs versus 3.088 on stock, 1.927 on #138808, 2.999 on the draft and 1.379 on R4. R5 saved 51% versus stock and 22% versus #138808, but it cost 9% more than R4. P99 was 0.443 ms for R5, 0.417 for stock, 0.436 for #138808, 0.410 for the draft and 0.457 for R4. The median p99 increases over stock ranged from 4 to 35 µs through 4×. Across those rates R5 had zero replies over 5 ms. At ¼× the CPU lead over #138808 was less than 1% and reversed between blocks. R4 used less CPU than R5 in every block through 4×.

At **8× socket load**, R5 saved 19.5% CPU against stock. The p99 penalty was 395 µs in one block and 940 µs in the other. R5 had 608 replies over 5 ms, stock 105 and #138808 two, in 1,126,080 replies per runtime.

With one CPU on sockets R5 reached 11,676/s versus 11,730 on stock. With a fixed 16-CPU mask it reached 145,007 versus 149,427/s. R5 led by 4.5% at 128 lanes unrestricted, 150,656 versus 144,160. The enabled draft reached 144,479, R4 reached 145,388 and #138808 reached 159,598. Only the last crossed the bandwidth screen here. At 512 lanes the R5 rate of 157,053/s was 2.1% above stock's 153,782, both flagged.

## Reversing the order and turning off spin

Two issues warranted a focused check. The eight-CPU sweeps always ran the candidate first. R4 and R5 both trailed stock there on both architectures. Also, a service already running with semaphore spin disabled starts from a much cheaper baseline. How much did R5 add in that case?

We took a fresh pair per architecture and replayed [the same driver plans](results/web-round2/CONTROLS.md) at 1×, 2× and 4× of the **preceding R5 pair’s** stock one-CPU rate. We reversed the order of the five runtime settings in each second block and started a fresh service process for each setting. The eight-CPU file test and the unrestricted socket test used different orders from the fixed-rate file test. Both fixed-rate modes kept all 16 CPUs available. The socket capacity test followed the 4× window. The previous pair had continued to 8× first. Each comparison below uses the new pair’s own stock measurements.

![Incremental CPU savings at matched spin settings, with measured service CPU consumption](results/web-round2/spin-controls.png)

### x86 controls

At 18,962 file requests/s, [the new x86 pair](results/web-round2/x6/TABLES.md) used 3.502 CPUs on stock and 1.292 on R5, a 63% saving. With spin disabled on both, the difference was **1.643 versus 1.320 CPUs**, or 19.7%. At 4× the zero-spin advantage was down to 3.3%. The 1× p99 with spin off was 0.443 ms for stock versus 0.509 for R5. The original 228 µs increase at 2× on defaults disappeared here. At 4×, R5 defaults had 184 replies over 5 ms versus zero on stock. On the first R5 pair the counts were zero and two. The CPU result repeated more consistently than the tail.

At 16,454 socket requests/s, stock with spin off used **1.489 CPUs**, less than #138808's 1.785. R5 defaults used 1.412 and R5 with spin off used 1.300. With spin off on both builds, R5 saved 12.7% at 1× and 7.5% at 2×, then used 1.4% more at 4×. At 1× it had 15 replies over 5 ms versus zero for stock with spin off. At 4× its p99 was lower, 1.160 versus 1.502 ms. At 128 unrestricted lanes R5 defaults reached a median 166,877/s versus 168,052 stock and 183,222 on #138808. All ten socket capacity windows exceeded the bandwidth screen.

On eight CPUs, R5 beat stock at 128 file connections in both orders. At 512 connections it trailed by 8.2% in the first order and 1.4% in the second. Both second-block 512-lane measurements exceeded the throughput variability screen. Comparing the highest observed rate per block, R5 reached 132,756 and 134,961/s versus 140,746 and 136,881 on stock. At 32 lanes even the stock rates differed greatly across pairs. The original x86 R5 pair had reached 91,675/s on stock versus 119,883 and 124,809 here. All reported eight processors and used the same affinity and interrupt settings. The pattern depends on concurrency as well as order and host.

### Arm controls

At 12,648 file requests/s, [the Arm control](results/web-round2/a6/TABLES.md) gave 2.933 CPUs on stock, 2.109 on #138808 and 1.298 on R5. With spin disabled on both builds, R5 used 1.333 versus 1.760 CPUs on stock, **24.3% less**, with p99 of 0.385 versus 0.328 ms. At 2× and 4× the saving against stock with the same zero-spin setting fell to 14.7% and 4.4%. At 4× the corresponding p99 values were 1.256 versus 0.947 ms. Every file window passed screening and no scheduled file reply took more than 5 ms.

On eight CPUs the peak loss seen on the previous Arm pair did **not** reproduce. At 512 lanes R5 reached 84,686 versus 84,401/s on stock and, in reverse order, 88,488 versus 87,585/s. At 32 connections R5 trailed stock by 4.2% and 4.5%. At 128 the gaps were 1.7% and 1.6%. The gap at moderate concurrency persisted even though R5 matched peak capacity.

At 11,730 socket requests/s, stock used 3.203 CPUs, #138808 used 1.990 and R5 used 1.476. With spin disabled on both, R5 used **1.414 versus 1.648 CPUs** on stock, saving 14.2% with a p99 of 0.350 versus 0.344 ms. The saving fell to 8.0% at 2× and 2.1% at 4×. No R5 or stock socket reply at any of those rates exceeded 5 ms with either spin setting. The #138808 run recorded 120 such replies at 4×. At 128 connections without affinity, R5 defaults handled 144,753 and 145,206/s versus 147,664 and 144,630 on stock. The ordering changed between blocks.

## R5 with stock spin settings

We compared four builds on each fresh pair. **R5 alone** adds wakeup deferral directly to stock. **R5 + #138808** is the combined build in [PR #3](https://github.com/huntharo/runtime/pull/3). The other two builds are stock and [#138808](https://github.com/dotnet/runtime/pull/138808) alone. Every build used its defaults.

The standalone port keeps stock’s semaphore, backoff and spin limit. It also keeps R5’s decision to park for an individual wait when a busy worker can cover the next request. The test isolates the full deferral policy on stock. It cannot separate that conditional decision from the other parts of R5.

The same Kestrel service handled a cached 4 KiB file read or a 2 KiB TCP lookup on separate EC2 client and server guests. The x86 pair used c7a.4xlarge and the Arm pair used c7g.4xlarge. Each service had 16 vCPUs. We left minimum and maximum workers at their defaults. The launcher cleared inherited .NET settings, the app had no ThreadPool settings, and each launch reported 16 minimum workers and 32,767 maximum workers.

For each workload, 1× replays the best stock one-CPU rate from the earlier R5 pair. We reused its request schedule and ran all four builds again on the new hosts. Each process warmed up on 128 connections, served six fixed rates over 256 connections, then ran closed loop at 128 and 512 connections. The second block reversed runtime order with fresh processes. Each window lasted six seconds. One service CPU means one processor busy throughout the measurement. The two blocks share a pair of machines, so small differences may be noise.

All 110,311,657 offers in the follow-up returned correct replies, including the smoke tests. Every scheduled comparison passed screening. Twenty capacity windows raised a variability or bandwidth flag. We retained them in the detailed tables. No HTTP measurement exhausted an ENA allowance. The driver ran on EC2, with no Lambda invocations.

### One-CPU reference demand on a 16-vCPU service

Each runtime cell shows **service CPUs / p99 in milliseconds**. Both percentage columns compare the standalone port to the named control at identical arrival rates. Values are medians from two opposite orders.

| Workload | Requests/s | Stock | R5 alone | #138808 | R5 + #138808 | Alone vs stock CPU | Alone vs #138808 CPU |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| x86 file | 18,962 | 3.447 / 0.532 | 1.323 / 0.584 | 1.905 / 0.524 | 1.272 / 0.505 | −61.6% | −30.6% |
| x86 TCP | 16,454 | 3.302 / 0.425 | 1.455 / 0.501 | 1.790 / 0.597 | 1.407 / 0.519 | −55.9% | −18.7% |
| Arm file | 12,648 | 3.041 / 0.558 | 1.224 / 0.482 | 2.056 / 0.585 | 1.249 / 0.451 | −59.7% | −40.4% |
| Arm TCP | 11,730 | 3.247 / 0.276 | 1.619 / 0.349 | 1.993 / 0.315 | 1.576 / 0.327 | −50.1% | −18.8% |

### CPU and latency across loads

From ¼× through 4×, standalone R5 used less CPU than stock in **40 of 40** matched windows and less than #138808 in 30 of 40. P99 exceeded stock in 19 windows, five by over 100 µs. At 1×, all 717,528 standalone replies finished within 5 ms. The changes overlap. At ¼× on Arm TCP, #138808 alone used 0.516 CPUs and R5 alone used 0.859. At 1×, the ordering reversed.

Savings against stock were 37.0–47.8% at 4× and 10.9–15.0% at 8×. At high demand more CPU goes to serving requests and less can be saved between them.

The table shows the CPU change from stock to R5 alone. Negative values mean less CPU.

| Workload | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| x86 file | −52.1% | −52.4% | −61.6% | −58.5% | −45.0% | −11.9% |
| x86 TCP | −46.5% | −48.8% | −55.9% | −56.4% | −47.8% | −13.4% |
| Arm file | −52.8% | −53.3% | −59.7% | −52.4% | −41.6% | −10.9% |
| Arm TCP | −27.6% | −50.7% | −50.1% | −45.4% | −37.0% | −15.0% |

### Replies past the latency target

The table reads **stock → R5 alone**. Compare 65,816 TCP requests/s on x86. R5 alone cut CPU by 47.8%, but p99 went from 0.940 to 1.229 ms. Across 789,792 replies per runtime, 1,063 exceeded 2 ms on R5 alone, up from 652 on stock. Yet zero exceeded 5 ms on R5 alone, down from 288. The 5 ms threshold was part of the test. We counted 2 ms afterward.

P99 is the median of the two window p99s measured from scheduled arrival to validated reply. The last two columns count individual replies across both windows. A positive Δp99 means slower replies.

| Workload | Load | Replies each | p99 ms | Δp99 | Share over 2 ms | Count over 5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| x86 file | 1× | 227,544 | 0.532 → 0.584 | +52 µs | 0.000% → 0.000% | 0 → 0 |
| x86 file | 4× | 910,176 | 1.021 → 0.990 | −31 µs | 0.081% → 0.081% | 4 → 15 |
| x86 file | 8× | 1,820,352 | 4.883 → 2.784 | −2099 µs | 10.571% → 2.606% | 19,272 → 4,382 |
| x86 TCP | 1× | 197,448 | 0.425 → 0.501 | +76 µs | 0.000% → 0.003% | 0 → 0 |
| x86 TCP | 4× | 789,792 | 0.940 → 1.229 | +289 µs | 0.083% → 0.135% | 288 → 0 |
| x86 TCP | 8× | 1,579,584 | 3.225 → 3.251 | +26 µs | 4.952% → 5.939% | 5,035 → 5,537 |
| Arm file | 1× | 151,776 | 0.558 → 0.482 | −76 µs | 0.006% → 0.000% | 0 → 0 |
| Arm file | 4× | 607,104 | 1.085 → 0.973 | −112 µs | 0.098% → 0.031% | 37 → 0 |
| Arm file | 8× | 1,214,208 | 2.458 → 2.225 | −233 µs | 2.094% → 1.467% | 198 → 176 |
| Arm TCP | 1× | 140,760 | 0.276 → 0.349 | +73 µs | 0.001% → 0.021% | 0 → 0 |
| Arm TCP | 4× | 563,040 | 1.132 → 1.359 | +227 µs | 0.005% → 0.053% | 0 → 0 |
| Arm TCP | 8× | 1,126,080 | 2.145 → 2.923 | +778 µs | 1.497% → 4.439% | 511 → 565 |

### Closed-loop throughput

At **512 file connections**, R5 alone served 7.6% and 4.8% more replies/s on x86 and 7.4% and 0.5% more on Arm. All four comparisons passed screening. At **128 TCP connections on Arm**, it served 4.5% and 2.0% fewer replies/s. Both comparisons passed screening. The Arm deficit persisted at 512 connections, though one stock window crossed the bandwidth screen. All x86 TCP capacity windows crossed that screen, so they cannot establish a capacity win.

Each lane is one persistent HTTP connection. Rates are medians of two six-second windows. Changes compare R5 alone with stock within each order. Flags apply to at least one of the displayed trials. CV marks more than 3% variation in one-second throughput. Bandwidth marks at least 3,125 Mbit/s in either direction.

| Workload | Lanes | Stock/s | R5 alone/s | First order | Reverse order | Flags |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| x86 file | 128 | 179,067 | 188,162 | +9.6% | +0.9% | CV |
| x86 file | 512 | 201,410 | 213,852 | +7.6% | +4.8% | None |
| x86 TCP | 128 | 167,531 | 169,256 | −2.1% | +4.2% | bandwidth |
| x86 TCP | 512 | 183,901 | 190,296 | −2.9% | +10.4% | CV, bandwidth |
| Arm file | 128 | 144,205 | 149,437 | +4.8% | +2.5% | None |
| Arm file | 512 | 156,214 | 162,258 | +7.4% | +0.5% | None |
| Arm TCP | 128 | 146,135 | 141,346 | −4.5% | −2.0% | None |
| Arm TCP | 512 | 147,304 | 139,454 | −6.5% | −4.1% | bandwidth |

See [all six rates and both orders](results/web-round2/STANDALONE.md). [Build checks](results/web-round2/build/README.md#r5-on-stock) · Standalone patch

## What I would use

**If #138808 never ships, R5 is still worth evaluating on stock.** It reduced CPU at the same demand without requiring a global spin change. The standalone port needs the missing hooks in stock. The four-file patch in PR #3 still depends on the baseline in PR #2. Test the service’s latency target and burst behavior before choosing a default.

* **For a service that spins by default**, first measure stock with `DOTNET_ThreadPool_UnfairSemaphoreSpinLimit=0`, keeping the worker count unrestricted. At the reference load this alone saved 40–55% on the last four comparisons. Stock with spin disabled used less CPU than #138808 with its default settings in all four. Validate p99 on the actual service, including bursts and slow dependencies. A pin to one or two workers substantially reduced headroom here.
* **For a service that already disables spin**, use that configuration as the baseline. With spin off on both builds, R5 saved another 13–24% at 1×. At 4× the differences ranged from 1.4% more CPU to 4.4% less. Those smaller effects matter when deciding whether to take on a custom runtime. Worker caps and a smaller CPU allocation can change the comparison further.
* **For a runtime default**, I would keep deferral experimental. Its CPU benefit is real on this workload and survives comparison with #138808. That upstream change often delivered excellent throughput with fewer changes to wake policy. The enabled #139674 draft sometimes led on p99 but saved much less CPU at 1×, especially on sockets. Neither local revision consistently dominated the other. R5 reduced the short fork/join delay and sometimes gave back CPU relative to R4. The watcher, blocking delay and repeated p99 increases need a better solution before general rollout.

A next experiment would replay bursts and slow responses with the production service's latency target, worker limits and GC settings. I would record request-to-wake timing, queue ownership and actual dispatch delay alongside GC events. That would help separate any delayed wake from a pause affecting every runtime thread. These results cover a real HTTP stack and a synthetic order workload. They do not establish production latency, cold-start cost or the behavior of a deployed function.

## Evidence and reproducibility

Stock is a Release build of dotnet/runtime at `9dc8f5c93b2838af1b63d5c410698d6df3951b28`. Each comparison uses a frozen patch on that base. The deployed variants are described by the patches, regardless of later changes to the linked upstream PRs. Reapplying the patches to an isolated Git index gave the following source trees. The revision 3 CoreLib source is preserved in the patch and in the handoff commit `3966103e2ba`.

| Label | Source and settings | Git tree on the study base |
|---|---|---|
| #138808 | Adaptive spin patch, defaults | `0d3bde876d6f0122b42392faca977c390e21fc14` |
| R3 | Deferral on #138808, defaults | `ea667311f43a97a5d112b317870edf9f3c3da9f7` |
| R4 | [Rebuild instructions](websvc/aws/ROUND2.md#rebuilding-the-candidate), local commit `3e60b5c6783` | `67bc442a4fb06a016d2409810e960b69d6c68420` |
| R5 | Post-enqueue time check, local commit `156a6d4d1ac` | `365048a58fd8f411e8f35ae9bb688c10e0b69956` |
| R5 on stock | Standalone deferral with stock spin defaults | `3173df944eacfddbdcff9dbb24c07daa1562c490` |
| R3 on stock | Same idea without #138808 | `f5a08ccbdc5988b9250762386666d4a0e6079622` |
| #139674 on | Draft patch, both features enabled | `7b1ac22ec69f7260991d79edd0990b40edc8e7d9` |

At the 29 December 2026 check, both upstream PRs were drafts. [#138808](https://github.com/dotnet/runtime/pull/138808) at `8a6e0b5c` keeps spinning enabled. It lets workers park immediately after certain empty dispatches, limits how many can spin, and adjusts spin time in response to measured wake times and work arrivals. The default ceiling is 250 µs. A worker can stop earlier. This build still accepts zero to disable worker semaphore spinning and skips it when the runtime sees a single CPU. The upstream diff matched the patch hunks applied to this study base. Git blob IDs differed on two files. The #139674 patch matched the live diff at `3f1f17d4` byte for byte.

The upstream [draft #139674](https://github.com/dotnet/runtime/pull/139674) includes a run-next slot and a 100 µs watcher setting. We set both `DOTNET_ThreadPool_RunNext=1` and `DOTNET_ThreadPool_DeferWorkerRequests=1` and installed the draft’s own `libSystem.Native.so`. The other arms shared the same native code. “Spin 0” means `DOTNET_ThreadPool_UnfairSemaphoreSpinLimit=0`. No other worker or spin settings apply unless shown. All variants used the same published service, .NET 12 development runtime family and ASP.NET Core framework within a pair.

The [build record](results/web-round2/build/README.md) covers the original and rebuilt bundles. The [archive digests](results/web-round2/build/artifacts.sha256), [source digests](results/web-round2/build/inputs.sha256) and per-binary SHA-256 manifests for [x86](results/web-round2/build/SHA256SUMS-b2-x64.txt) and [Arm](results/web-round2/build/SHA256SUMS-b2-arm64.txt) include the CoreLibs, shared runtime, native libraries, database stub and Crush Test driver. The service assembly SHA-256 was `ddddf6794b65237d1ad0c61912c48dfad3350d752ecd313a9e7b66d9528e298c`. The driver was built from revision `d069dbc`. The [reproduction notes](websvc/aws/ROUND2.md) cover the controller, export and audit.

Crush Test Dev MCP 0.2.0 validated the profiles offline. Its independent quick reference estimate was 32 trials, 1,094 seconds of measurements and administration, 1,494 seconds scheduled, 954,097,152 bytes of trace storage and a $3.62 planning reserve. That reference uses a different application. The actual experiments used the custom order profiles in the result directories. The driver ran on EC2, with one controller at a time per pair. Private traces, credentials and deployment records stay outside Git. The public results include per-window counts, timing distributions, trace digests and checked plan hashes so the reported tables can be recomputed.

## Spend and cleanup

The cost estimate uses the AWS Price List for Linux On-Demand. The hourly rates were USD 0.82112 per c7a.4xlarge and 0.57810 per c7g.4xlarge. The corresponding 8xlarge builders cost twice as much. Each table row sums host seconds from the EC2 launch receipt through the local shutdown record, rounded up to the one-minute minimum per guest. The disk and address column allows for 100 GiB of [gp3](https://aws.amazon.com/ebs/pricing/) at USD 0.08 per GiB-month using 720 hours, plus one [public IPv4](https://aws.amazon.com/vpc/pricing/) at USD 0.005 per hour per host.

| Study run | Host type | Host seconds | EC2 USD | Disk and address USD | Total USD |
|---|---|---:|---:|---:|---:|
| x2 | c7a.4xlarge | 6,641 | 1.5147 | 0.0297 | 1.5445 |
| x3 | c7a.4xlarge | 6,753 | 1.5403 | 0.0302 | 1.5705 |
| x86 R4 build | c7a.8xlarge | 771 | 0.3517 | 0.0035 | 0.3552 |
| x4 | c7a.4xlarge | 6,634 | 1.5131 | 0.0297 | 1.5428 |
| a2 | c7g.4xlarge | 6,603 | 1.0603 | 0.0296 | 1.0899 |
| x86 R4 and R5 build | c7a.8xlarge | 835 | 0.3809 | 0.0037 | 0.3846 |
| a3 | c7g.4xlarge | 6,535 | 1.0494 | 0.0292 | 1.0787 |
| x5 | c7a.4xlarge | 6,645 | 1.5157 | 0.0297 | 1.5454 |
| Arm R4 and R5 build | c7g.8xlarge | 968 | 0.3109 | 0.0043 | 0.3152 |
| a4 | c7g.4xlarge | 6,669 | 1.0709 | 0.0298 | 1.1008 |
| a5 | c7g.4xlarge | 6,602 | 1.0602 | 0.0295 | 1.0897 |
| x6 | c7a.4xlarge | 3,725 | 0.8496 | 0.0167 | 0.8663 |
| a6 | c7g.4xlarge | 5,084 | 0.8164 | 0.0228 | 0.8392 |
| x7 | c7a.4xlarge | 3,497 | 0.7976 | 0.0157 | 0.8133 |
| a7 | c7g.4xlarge | 3,463 | 0.5561 | 0.0155 | 0.5716 |
| New work | | 71,425 | 14.3879 | 0.3196 | 14.7076 |

**Estimated cumulative spend is USD 19.51 of USD 20.** The two standalone R5 comparisons added USD 1.3849, with all four CoreLibs per architecture built locally. The estimate carries USD 4.80 for round 1 and both original round 2 builders. Pricing all launches from their receipts gives USD 18.97. The higher carry leaves room for incidental costs.

The service and its client communicated over private interfaces in the [same availability zone](https://docs.aws.amazon.com/en_en/vpc/latest/userguide/vpc-share-billing.html). [Session Manager](https://aws.amazon.com/systems-manager/pricing/) adds no session fee on EC2. Any [internet transfer](https://aws.amazon.com/ec2/pricing/on-demand/) for collecting artifacts depends on account-wide usage. The estimate excludes unverified transfer charges and tax. Actual billing may differ.

The a6 total includes about 12 minutes after the HTTP export while we renewed the AWS sign-in and ran the final checks. We verified both boots, collected the idle link data and closed the pair before the reaper. The delay added no measured service windows.

We verified termination before releasing each checkout. The final sweep checked 35 study launch receipts, all 28 recorded peer groups and the possible temporary group names. It found no live study hosts or temporary groups. All 27 boot volumes recorded for the new runs were gone. Each shared lab group had zero inbound rules. The final inventory showed zero held or queued checkouts for this study in either regional pool or the Mac CPU pool.

## Implications for Tokio and Hyper

These are hypotheses to test in Rust. All the measurements here are of .NET.

* Track **wakes per useful poll** and CPU per validated reply as well as peak throughput. A faster queue on a local microbenchmark failed to predict the HTTP result. Repeat the same due times with a separate driver, include an off-host dependency, and compare reactor-to-worker handoffs with continuations submitted by the worker itself.
* Test **local continuation and wake policy separately**. A next-task slot or local FIFO can improve locality. Independently vary whether an idle worker is notified when the current worker will probably take that task. A socket readiness notification from another thread has different urgency from a task rescheduling itself.
* Keep an escape path when that worker enters a long poll, a blocking call, or a fork/join dependency. Measure how long the waiting request stalls, what it costs to detect the stall and whether throughput of the long-running work falls. The [earlier fairness experiments](REPORT.md) and [scheduler design notes](JVM-IDEAS.md) explain why both sides matter.
* Separate generator delay, waiting for a reusable connection and the exchange itself. Near saturation a delayed response can postpone many later sends on the same lane. Removing this waiting from the headline latency would hide real queueing. Treating it all as server execution would misdiagnose the bottleneck.
