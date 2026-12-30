// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Reflection;

// Each invocation is a new process. The runtime reads the setting only once.
var pool = typeof(ThreadPool).Assembly.GetType("System.Threading.PortableThreadPool", throwOnError: true)!;
var field = pool.GetField("s_workerRequestDeferral", BindingFlags.Static | BindingFlags.NonPublic)!;
int setting = (int)field.GetValue(null)!;
if (Environment.ProcessorCount != int.Parse(args[0]) || setting != int.Parse(args[1]))
{
    throw new InvalidOperationException("Unexpected processor count or mode");
}

using var done = new CountdownEvent(4);
int total = 0;
void Post(int count, bool local)
{
    ThreadPool.UnsafeQueueUserWorkItem(_ =>
    {
        Interlocked.Increment(ref total);
        if (count > 1)
        {
            Post(count - 1, local);
        }
        else
        {
            done.Signal();
        }
    }, 0, preferLocal: local);
}

for (int i = 0; i < 4; i++)
{
    Post(10000, i % 2 == 0);
}

done.Wait();
if (total != 40000)
{
    throw new InvalidOperationException("Incorrect number of work items");
}

// The signal queued by this worker must be able to run while the worker is blocked.
using var completed = new ManualResetEventSlim();
using var parked = new ManualResetEventSlim();
ThreadPool.UnsafeQueueUserWorkItem(_ =>
{
    ThreadPool.UnsafeQueueUserWorkItem(_ => parked.Set(), 0, preferLocal: true);
    parked.Wait();
    completed.Set();
}, 0, preferLocal: false);
completed.Wait();
Console.WriteLine($"processors={Environment.ProcessorCount} effective={setting} completed={total} blockingWait=passed");
