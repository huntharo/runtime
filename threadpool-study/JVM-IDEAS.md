# What the JVM stack does differently, and what to take from it

A reading of the scheduling paths in a typical Scala/Java service stack, to explain why such services tend not to show "more workers, less throughput", and what .NET, Tokio and Unslow could borrow.

Everything below was read from source at these versions: OpenJDK 25 (`ForkJoinPool`, `VirtualThread`), Scala 2.13.18 (`BatchingExecutor`, the global execution context), Apache Pekko 1.0.1 (`Mailbox`, fork-join dispatcher, `reference.conf`), Netty 4.1.140 (`SingleThreadEventExecutor`, `NioEventLoop`), grpc-java 1.82.4 (`SerializingExecutor`) and Vert.x 4.5.36 (`ContextImpl`, `EventLoopExecutor`). **None of it was measured.** These are design readings and hypotheses, not results.

## The short version

The JVM stack avoids the problem in five ways. The .NET thread pool, as shipped, does none of the first four for work queued through its global queue.

| # | JVM mechanism | Where | Effect |
|---|---|---|---|
| 1 | A worker's own submissions go to its own queue | `ForkJoinPool` | No shared queue on the hot path |
| 2 | Wake another worker only when pushing into an empty queue, and unpark only a worker that has actually parked | `ForkJoinPool` | Few kernel wakes |
| 3 | Submit without any wake when the submitter is about to look at its queue anyway | `ForkJoinPool.lazySubmit`, used by virtual threads | No wake for work the submitter will run itself |
| 4 | Run many continuations per pool task | Scala `BatchingExecutor`, Pekko mailbox `throughput`, grpc-java `SerializingExecutor` | One queue operation per batch, not per continuation |
| 5 | Pin a connection to one thread | Netty and Vert.x event loops | I/O for a connection never crosses threads |

## 1. A worker's submissions stay on that worker

`ForkJoinPool.poolSubmit` checks whether the calling thread is one of the pool's workers. If so the task goes onto that worker's own queue; only outside threads use the shared submission queues, and those are striped, not single. Scala's global execution context, Pekko's default dispatcher and the virtual-thread scheduler are all `ForkJoinPool`s created with `asyncMode = true`, which makes each worker's own queue first-in-first-out.

So a continuation queued by a worker is normally run by that same worker, in order, without touching shared state.

**.NET today:** `Task.Yield`, `ThreadPool.QueueUserWorkItem` and other `preferLocal: false` submissions from a worker go to one global queue shared by all workers. That is the mechanism measured in `REPORT.md`, where two workers ran independent chains at 0.59x of one.

**Status:** this is what the per-worker-queue change implements. Two workers now reach 1.87x.

## 2. Signal sparingly

`WorkQueue.push` calls `signalWork` only when the slot before the new task is empty, that is, when the queue "may have appeared empty". Pushing onto a queue that already has work wakes nobody. The design notes give the reason: active workers keep scanning after each task, so a signal is often unnecessary, and for externally submitted tasks "overprovisioning may cause very noticeable slowdowns due to contention and resource wastage".

Two further details:

- `signalWork` does nothing once the number of released workers reaches the parallelism level.
- A worker that goes idle first rescans for a bounded number of iterations (the larger of three times the queue count and 256), and sets a `parking` flag only when it truly blocks. `signalWork` calls `unpark` only if that flag is set. A worker still in its rescan is reactivated by a plain memory write, with no system call.

**.NET today:** every enqueue calls `EnsureWorkerRequested`. Whenever no request is outstanding, that signals a semaphore and, if the target has parked, wakes it through the kernel. On one serial chain I measured roughly one kernel wake per 36 steps, about 250,000 per second, each of which exposes the owner's one queued item to being taken.

**Idea for .NET:** make the request conditional on the destination queue having been empty before the push, when the pusher is a worker pushing to its own queue. This is weaker than idea 3 and has the same hazard, discussed there.

## 3. Lazy submission

`ForkJoinPool.lazySubmit` (public since JDK 19) pushes a task with no signal at all. Its documentation says it relies on "context-specific knowledge that existing threads (possibly including the calling thread if operating in this pool) will eventually be available to execute the task".

Virtual threads use it in `VirtualThread.lazySubmitRunContinuation`: when a virtual thread is made runnable on a carrier whose own queue is empty, its continuation is lazily submitted. The carrier is about to return to its run loop, so it will run the continuation itself and no other worker needs to wake.

One related detail: for `Thread.yield`, if the carrier's own queue is empty the continuation goes to a *shared* submission queue instead. A yield with nothing else queued locally would otherwise just run itself again.

**Why the JDK can do this safely and .NET cannot do it in general.** In the JDK the submitter is the scheduler itself, at a point where it knows the carrier is unmounting and will poll its queue next. In .NET a work item is arbitrary code: after queuing something it may block or run for a long time, and if no worker was requested the queued item waits. That is why I concluded in `REPORT.md` that removing these wakes in general needs a sub-millisecond watchdog.

**A narrower version that needs no watchdog.** There is one case where .NET does know the worker is about to return to its dispatch loop: a work item that re-queues *itself*. When an async method resumed by the pool awaits `Task.Yield()`, the object queued is the same state-machine box the dispatch loop is currently running, and compiler-generated code returns immediately after scheduling it. So the rule would be:

> If the item being queued is the item this worker is running, it is an async state-machine box, the worker is using its own queue, and that queue is empty, then queue it without requesting a worker. If the worker's next dequeue takes anything else, request a worker then.

That mirrors the JDK condition ("lazy submit if the local queue is empty") exactly. I have not built it. Its reach is narrow: it covers `Task.Yield`-style self-requeues, not continuations queued by a *different* work item, such as `TaskCompletionSource` completions or socket callbacks. It would make my single-chain benchmark look much better than it would make most real services, which is a reason to be careful about presenting it as a general fix.

**For Tokio and Unslow:** this is the `yield_now` and self-wake case. A task that wakes itself while being polled can go to the local run queue with no wake of another worker, because the worker is about to return to its loop. Tokio's "LIFO slot" is a related idea.

## 4. Batch continuations into one pool task

Three independent implementations of the same idea:

- **Scala `BatchingExecutor`.** A future callback submitted from inside a running batch on the same thread is appended to a thread-local batch and run by that thread in a loop, up to 1,024 per batch "to prevent starvation of other tasks on the pool". If a task blocks inside `scala.concurrent.blocking`, the rest of the batch is resubmitted to the pool so other workers can take it. Its header comment states the trade-off plainly: batching "keeps related (nested) code on a single thread which may improve CPU affinity", but "if tasks passed to the Executor are blocking or expensive, this optimization can prevent work-stealing and make performance worse".
- **Pekko mailbox.** When an actor is scheduled it processes up to `throughput` messages (default 5) before giving the thread back, with an optional time deadline. The configuration comment says to set it to 1 "for as fair as possible".
- **grpc-java `SerializingExecutor`.** Each call has its own serial queue. It submits itself to the application executor only when it is not already running, then drains its queue in a loop. Several callbacks for one call become one executor task.

**.NET today:** each continuation is its own work item, with its own enqueue, dequeue and possible wake.

**Idea for .NET:** bounded batching of a worker's own queue is already implicit in the per-worker change (a worker drains its own queue without contention). The explicit equivalent would be a per-connection or per-operation serial executor in the networking stack, so that a burst of completions for one connection becomes one work item. The socket poller already does a version of this by packing up to 32 ready events into one work item.

**The warning applies directly.** The Scala comment describes the regression I hit and fixed: keeping long or blocking items on the worker that queued them caused a 4x tail-latency regression in a long-poll mix, and the fix was to use the per-worker queue only while items are short. The count limit (1,024, or 5 for Pekko) and Pekko's time deadline are the same kind of fairness bound as my "check other queues every 16 items or every tick".

## 5. Pin a connection to a thread

In Netty every channel is bound to one event-loop thread for its lifetime. `SingleThreadEventExecutor.execute` adds the task to that loop's queue; `NioEventLoop.wakeup` issues a selector wakeup only if the caller is *not* the loop thread **and** the loop is actually asleep (`nextWakeupNanos.getAndSet(AWAKE) != AWAKE`). A task submitted from the loop's own thread never wakes anything.

Vert.x builds its model on this: `ContextImpl.execute` runs a task directly if already on the context's thread, and otherwise posts it to that one event loop. A handler for a given connection always runs on the same thread.

grpc-java sits on Netty for transport and by default hands application callbacks to a separate executor through the per-call `SerializingExecutor` described above.

**.NET today:** on Linux and macOS, socket readiness is observed by a small number of poller threads, which queue work to the global queue, where any worker may pick it up. Successive events for one connection can land on different workers.

**Idea for .NET:** this is a larger architectural choice and not something to change in the thread pool. The nearest lever inside the pool is the per-worker queue: once a worker has picked up a connection's work, its continuations stay with it while they are short.

**For Hyper and Tokio:** Tokio's current-thread runtime and a per-core runtime with one reactor each are this model. The lambda-dispatch observation that current-thread was faster and cheaper than multi-thread is consistent with it.

## Why these services would not show the problem

Putting the five together for a request in this kind of stack: the bytes arrive on the connection's event loop; the transport hands one serial task per call to the application executor; future callbacks run in batches on the thread that produced them; anything a worker submits lands on its own queue; and a wake is issued only for an empty queue and only to a thread that is really asleep. At no point does routine work pass through a single queue that every worker contends on.

That is a plausible explanation, not a demonstrated one. I did not run any JVM workload, and the `ForkJoinPool` design notes themselves say that "signal contention and overhead effects still occur during ramp-up and ramp-down of small computations".

## What I would try next, in order

1. **Self-requeue lazy submission** (idea 3, narrow version). Small, no watchdog, and it removes the wake cycle on `Task.Yield` chains. Needs the liveness tests already written, plus a control showing no gain is claimed for `TaskCompletionSource` or socket paths.
2. **Unpark only a parked worker** (idea 2). .NET's semaphore already has a fast path for spinners; the question is whether a worker in its pre-park spin can be reactivated without a system call in more cases.
3. **Per-call or per-connection serial executors** in the networking layers (idea 4). Outside the thread pool, larger, and needs a real socket benchmark on separate hosts.
4. **General deferred requests with a watchdog.** The full fix for serial work. Needs native sub-millisecond timed parking and has a real latency trade-off. Upstream draft PR dotnet/runtime#139674 is already exploring it.
