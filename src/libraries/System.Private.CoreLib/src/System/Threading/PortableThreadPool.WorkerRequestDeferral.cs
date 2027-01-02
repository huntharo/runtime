// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Threading
{
    internal sealed partial class PortableThreadPool
    {
        // A worker handling short items may cover its first enqueue if it usually returns to the queue
        // soon afterwards. Other threads can defer at most one request per hot worker. A worker that
        // blocks or stops dispatching requests help for work it can no longer cover.
        //
        // Defer only while the watcher is active. It checks for work left behind by workers that
        // block without notifying the pool or take longer than expected.
        private const int WorkerRequestDeferralOff = 0;
        private const int WorkerRequestDeferralForAll = 1;
        private const int WorkerRequestDeferralForWorkers = 2;

        private static readonly int s_workerRequestDeferral = GetWorkerRequestDeferral();

        // A worker is hot while its moving average work item duration is below this threshold.
        private static readonly long s_maxHotWorkItemTicks =
            Stopwatch.Frequency *
            AppContextConfigHelper.GetInt32Config(
                "System.Threading.ThreadPool.WorkerRequestDeferralMaxWorkItemUsec",
                "DOTNET_ThreadPool_WorkerRequestDeferralMaxWorkItemUsec",
                50,
                allowNegative: false) / 1_000_000;

        // The moving average gives each work item a weight of 1/8
        private const int WorkItemTicksAverageShift = 3;

        // The time of a deferred request is recorded at most this often, to keep threads from contending on it
        private static readonly long s_deferralActivityGranularityTicks = Stopwatch.Frequency / 1000;

        // Layout of CacheLineSeparated.deferralState
        private const int DeferralPendingShift = 16;
        private const long DeferralHotMask = 0xFFFF;
        private const long DeferralPendingMask = 0xFFFFL << DeferralPendingShift;
        private const long DeferralPendingOne = 1L << DeferralPendingShift;
        private const long DeferralWatcherRunning = 1L << 32;

        private sealed class WorkerDeferralState
        {
            public long lastWorkItemTimestamp;
            public long averageWorkItemTicks = long.MaxValue >> 1; // not hot until work items have proven to be short
            public long firstQueueTimestamp;
            public long averageRemainingTicks;
            public bool isHot;
            public bool deferredOwnRequest; // this worker queued a work item during its current one and requested no worker
            public ThreadPoolWorkQueue.WorkStealingQueue? workStealingQueue;
        }

        [ThreadStatic]
        private static WorkerDeferralState? t_workerDeferralState;

        private static int GetWorkerRequestDeferral()
        {
            int mode = AppContextConfigHelper.GetInt32Config(
                "System.Threading.ThreadPool.WorkerRequestDeferral",
                "DOTNET_ThreadPool_WorkerRequestDeferral",
                WorkerRequestDeferralOff);

            return mode is WorkerRequestDeferralForWorkers or WorkerRequestDeferralForAll ? mode : WorkerRequestDeferralOff;
        }

        private static bool HasCapacityForDeferredRequest(long state) =>
            (state & DeferralHotMask) > ((state & DeferralPendingMask) >> DeferralPendingShift);

        private bool CanDeferNextExternalRequest()
        {
            long state = Volatile.Read(ref _separated.deferralState);
            return (state & DeferralWatcherRunning) != 0 && HasCapacityForDeferredRequest(state);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool TryDeferWorkerRequest() =>
            (Volatile.Read(ref _separated.deferralState) & DeferralHotMask) != 0 && TryDeferWorkerRequestSlow();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool TryDeferWorkerRequestSlow()
        {
            WorkerDeferralState? workerState = t_workerDeferralState;
            if (workerState is not null && workerState.isHot)
            {
                if (workerState.firstQueueTimestamp != 0)
                {
                    // A second enqueue needs another worker.
                    return false;
                }

                // Keep sampling even when requesting a worker, so the next chain of continuations can defer again.
                long queuedAt = Stopwatch.GetTimestamp();
                workerState.firstQueueTimestamp = queuedAt;
                // If the producer keeps computing after enqueue, a helper can run the work in parallel.
                if (workerState.averageRemainingTicks >= s_maxHotWorkItemTicks / 32)
                {
                    return false;
                }

                if ((Volatile.Read(ref _separated.deferralState) & DeferralWatcherRunning) == 0)
                {
                    DeferredRequestWatcher.EnsureRunning(queuedAt);
                    return false;
                }

                workerState.deferredOwnRequest = true;
                return true;
            }

            if (s_workerRequestDeferral != WorkerRequestDeferralForAll)
            {
                return false;
            }

            long timestamp = Stopwatch.GetTimestamp();
            long state = Volatile.Read(ref _separated.deferralState);
            while (true)
            {
                if ((state & DeferralWatcherRunning) == 0)
                {
                    DeferredRequestWatcher.EnsureRunning(timestamp);
                    return false;
                }

                if (!HasCapacityForDeferredRequest(state))
                {
                    // Every hot worker already has a request pending for it. More work is queued than they are known to
                    // take, so request a worker.
                    return false;
                }

                long stateBeforeUpdate =
                    Interlocked.CompareExchange(ref _separated.deferralState, state + DeferralPendingOne, state);
                if (stateBeforeUpdate == state)
                {
                    NoteDeferralActivity(timestamp);
                    return true;
                }

                state = stateBeforeUpdate;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void NoteDeferralActivity(long timestamp)
        {
            if (timestamp - Volatile.Read(ref _separated.deferralActivityTimestamp) >= s_deferralActivityGranularityTicks)
            {
                Volatile.Write(ref _separated.deferralActivityTimestamp, timestamp);
            }
        }

        private WorkerDeferralState StartDispatchForDeferral()
        {
            WorkerDeferralState workerState = t_workerDeferralState ??= new WorkerDeferralState();
            workerState.lastWorkItemTimestamp = Stopwatch.GetTimestamp();
            if (workerState.averageWorkItemTicks < s_maxHotWorkItemTicks)
            {
                EnterHot(workerState);
            }

            return workerState;
        }

        // Called by a worker after each work item, when it is going to look for another one
        private void TrackWorkItemForDeferral()
        {
            WorkerDeferralState? workerState = t_workerDeferralState;
            if (workerState is null)
            {
                return;
            }

            long timestamp = Stopwatch.GetTimestamp();
            long workItemTicks = timestamp - workerState.lastWorkItemTimestamp;
            workerState.lastWorkItemTimestamp = timestamp;
            if (workerState.firstQueueTimestamp != 0)
            {
                long remainingTicks = timestamp - workerState.firstQueueTimestamp;
                workerState.firstQueueTimestamp = 0;
                workerState.averageRemainingTicks += (remainingTicks - workerState.averageRemainingTicks) >> WorkItemTicksAverageShift;
            }

            long averageWorkItemTicks = workerState.averageWorkItemTicks;
            averageWorkItemTicks += (workItemTicks - averageWorkItemTicks) >> WorkItemTicksAverageShift;
            workerState.averageWorkItemTicks = averageWorkItemTicks;

            if (averageWorkItemTicks >= s_maxHotWorkItemTicks)
            {
                if (workerState.isHot)
                {
                    LeaveHot(workerState);
                }

                return;
            }

            if (!workerState.isHot)
            {
                EnterHot(workerState);
            }

            bool deferredOwnRequest = workerState.deferredOwnRequest;
            long state = Volatile.Read(ref _separated.deferralState);
            if (!deferredOwnRequest && (state & DeferralPendingMask) == 0)
            {
                return;
            }

            workerState.deferredOwnRequest = false;
            if (deferredOwnRequest)
            {
                NoteDeferralActivity(timestamp);
            }

            // This worker is about to take a work item, so it takes over a pending request. It takes from its own queue
            // first though, and in that case requests a worker for what was deferred to it in the shared queues.
            ThreadPoolWorkQueue.WorkStealingQueue? workStealingQueue =
                workerState.workStealingQueue ??= ThreadPoolWorkQueueThreadLocals.threadLocals?.workStealingQueue;
            bool servesOwnQueue = workStealingQueue is not null && workStealingQueue.CanSteal;
            bool requestWorker = servesOwnQueue && deferredOwnRequest && ThreadPool.s_workQueue.HasSharedWorkItems();

            while ((state & DeferralPendingMask) != 0)
            {
                long stateBeforeUpdate =
                    Interlocked.CompareExchange(ref _separated.deferralState, state - DeferralPendingOne, state);
                if (stateBeforeUpdate == state)
                {
                    requestWorker |= servesOwnQueue;
                    break;
                }

                state = stateBeforeUpdate;
            }

            if (requestWorker)
            {
                RequestWorkerWithoutDeferral();
            }
        }

        private void EnterHot(WorkerDeferralState workerState)
        {
            Debug.Assert(!workerState.isHot);

            workerState.isHot = true;
            Interlocked.Increment(ref _separated.deferralState);
        }

        private void LeaveHot(WorkerDeferralState workerState)
        {
            Debug.Assert(workerState.isHot);

            workerState.isHot = false;
            workerState.firstQueueTimestamp = 0;
            bool deferredOwnRequest = workerState.deferredOwnRequest;
            workerState.deferredOwnRequest = false;

            long state = Volatile.Read(ref _separated.deferralState);
            while (true)
            {
                long hotCount = (state & DeferralHotMask) - 1;
                long pendingCount = (state & DeferralPendingMask) >> DeferralPendingShift;
                Debug.Assert(hotCount >= 0);

                // No more requests may remain pending than there are hot workers. A worker is requested for the rest,
                // and for the work item that this worker queued and expected to take itself.
                long newState = state - 1;
                bool requestWorker = deferredOwnRequest || pendingCount > hotCount;
                if (pendingCount > hotCount)
                {
                    newState -= (pendingCount - hotCount) << DeferralPendingShift;
                }

                long stateBeforeUpdate = Interlocked.CompareExchange(ref _separated.deferralState, newState, state);
                if (stateBeforeUpdate == state)
                {
                    if (requestWorker)
                    {
                        RequestWorkerWithoutDeferral();
                    }

                    return;
                }

                state = stateBeforeUpdate;
            }
        }

        private void NotifyThreadBlockedForDeferral()
        {
            WorkerDeferralState? workerState = t_workerDeferralState;
            if (workerState is not null && workerState.isHot)
            {
                LeaveHot(workerState);
            }
        }

        private static class DeferredRequestWatcher
        {
            // Stop polling after 50 ms without activity. The thread waits for the next signal.
            private static readonly long s_lingerTicks = Stopwatch.Frequency / 20;

            private static readonly AutoResetEvent s_runEvent = new AutoResetEvent(initialState: false);
            private static int s_threadState; // 0: not created, 1: created, -1: could not be created
            private static long s_lastWakeTimestamp;

            internal static void EnsureRunning(long timestamp)
            {
                // Limit contention among producers waking the watcher.
                int threadState = s_threadState;
                if (threadState < 0 ||
                    (threadState != 0 &&
                        timestamp - Volatile.Read(ref s_lastWakeTimestamp) < s_deferralActivityGranularityTicks))
                {
                    return;
                }

                Volatile.Write(ref s_lastWakeTimestamp, timestamp);
                ThreadPoolInstance.NoteDeferralActivity(timestamp);
                if (threadState == 0 && Interlocked.CompareExchange(ref s_threadState, 1, 0) == 0)
                {
                    try
                    {
                        // Thread pool threads must start in the default execution context without transferring the
                        // context, so using UnsafeStart() instead of Start()
                        Thread watcherThread = new Thread(WatcherThreadStart, SmallStackSizeBytes)
                        {
                            IsThreadPoolThread = true,
                            IsBackground = true,
                            Name = ".NET TP Watcher"
                        };
                        watcherThread.UnsafeStart();
                    }
                    catch (Exception)
                    {
                        // Worker requests are not deferred without the watcher
                        Volatile.Write(ref s_threadState, -1);
                        return;
                    }
                }

                s_runEvent.Set();
            }

            private static void WatcherThreadStart()
            {
                PortableThreadPool threadPoolInstance = ThreadPoolInstance;
                ThreadPoolWorkQueue workQueue = ThreadPool.s_workQueue;

                while (true)
                {
                    s_runEvent.WaitOne();
                    Interlocked.Or(ref threadPoolInstance._separated.deferralState, DeferralWatcherRunning);

                    do
                    {
                        Thread.Sleep(1);
                        RequestWorkerIfWorkIsWaiting(threadPoolInstance, workQueue);
                    } while (
                        Stopwatch.GetTimestamp() - Volatile.Read(ref threadPoolInstance._separated.deferralActivityTimestamp)
                            <= s_lingerTicks);

                    // Nothing watches from here on, so no request may remain deferred
                    long stateBeforeUpdate =
                        Interlocked.And(
                            ref threadPoolInstance._separated.deferralState,
                            ~(DeferralWatcherRunning | DeferralPendingMask));
                    if ((stateBeforeUpdate & DeferralPendingMask) != 0)
                    {
                        threadPoolInstance.RequestWorkerWithoutDeferral();
                    }
                    else
                    {
                        RequestWorkerIfWorkIsWaiting(threadPoolInstance, workQueue);
                    }
                }
            }

            private static void RequestWorkerIfWorkIsWaiting(PortableThreadPool threadPoolInstance, ThreadPoolWorkQueue workQueue)
            {
                // A worker that is on its way after a request will see to the work items. Otherwise they may be waiting
                // for a hot worker that is not coming back soon.
                if (Volatile.Read(ref threadPoolInstance._separated._hasOutstandingThreadRequest) == 0 &&
                    workQueue.HasWorkItems())
                {
                    threadPoolInstance.RequestWorkerWithoutDeferral();
                }
            }
        }
    }
}
