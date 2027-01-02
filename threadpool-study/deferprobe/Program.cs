// Probes for deferred worker requests: how long a queued work item waits when the worker that was expected to take it
// does something else, and how much processor time serial and fork-join work costs.
using System.Diagnostics;

static class P
{
    static void Q(Action a, bool preferLocal) => ThreadPool.UnsafeQueueUserWorkItem(static x => x(), a, preferLocal);

    static double Us(long from) => (Stopwatch.GetTimestamp() - from) * 1e6 / Stopwatch.Frequency;

    static void Spin(double us)
    {
        long end = Stopwatch.GetTimestamp() + (long)(us * Stopwatch.Frequency / 1e6);
        while (Stopwatch.GetTimestamp() < end) { }
    }

    // Runs `links` short work items one after another, each queued by the previous one, then `last` on the same path
    static void Chain(int links, bool preferLocal, Action last)
    {
        if (links == 0) { last(); return; }
        Q(() => Chain(links - 1, preferLocal, last), preferLocal);
    }

    static string Stats(List<double> v)
    {
        v.Sort();
        return $"n={v.Count} p50={v[v.Count / 2]:F0}us p90={v[(int)(v.Count * 0.9)]:F0}us max={v[^1]:F0}us";
    }

    // A work item queues another one and then does `then`; reports how long the queued one waited to start
    static void QueueThen(string name, int rounds, bool preferLocal, Action<ManualResetEventSlim, ManualResetEvent> then)
    {
        var delays = new List<double>();
        using var done = new ManualResetEvent(false);
        for (int r = 0; r < rounds; r++)
        {
            done.Reset();
            Chain(64, preferLocal, () =>
            {
                var slim = new ManualResetEventSlim(false);
                var kernel = new ManualResetEvent(false);
                long t0 = Stopwatch.GetTimestamp();
                Q(() => { lock (delays) delays.Add(Us(t0)); slim.Set(); kernel.Set(); }, preferLocal);
                then(slim, kernel);
                done.Set();
            });
            done.WaitOne();
            Thread.Sleep(3);
        }
        Console.WriteLine($"{name,-44} local={preferLocal,-5} {Stats(delays)}");
    }

    // The only busy worker runs a long work item while another thread queues a work item
    static void ExternalDuringLong(int rounds, double longUs)
    {
        var delays = new List<double>();
        using var started = new ManualResetEvent(false);
        using var done = new ManualResetEvent(false);
        using var ran = new ManualResetEvent(false);
        for (int r = 0; r < rounds; r++)
        {
            started.Reset(); done.Reset(); ran.Reset();
            Chain(64, false, () => { started.Set(); Spin(longUs); done.Set(); });
            started.WaitOne();
            long t0 = Stopwatch.GetTimestamp();
            Q(() => { lock (delays) delays.Add(Us(t0)); ran.Set(); }, false);
            ran.WaitOne(); done.WaitOne();
            Thread.Sleep(3);
        }
        Console.WriteLine($"{"queued from outside during a long item",-44} local=False {Stats(delays)}");
    }

    static (double wallMs, double cpuMs) Measure(Action a)
    {
        var p = Process.GetCurrentProcess();
        TimeSpan c0 = p.TotalProcessorTime; long t0 = Stopwatch.GetTimestamp();
        a();
        double wall = Us(t0) / 1000; p.Refresh();
        return (wall, (p.TotalProcessorTime - c0).TotalMilliseconds);
    }

    static void Chains(int chains, int links, double workUs, bool preferLocal)
    {
        using var all = new CountdownEvent(chains);
        void Link(int left)
        {
            Spin(workUs);
            if (left == 0) { all.Signal(); return; }
            Q(() => Link(left - 1), preferLocal);
        }
        var (wall, cpu) = Measure(() =>
        {
            for (int c = 0; c < chains; c++) Q(() => Link(links), false);
            all.Wait();
        });
        Console.WriteLine($"chains={chains,-2} links={links} work={workUs}us local={preferLocal,-5} wall={wall:F0}ms cpu={cpu:F0}ms cpus={cpu / wall:F2} items/s={chains * (double)links / wall * 1000:F0}");
    }

    // Many work items queued at once from outside the pool: how fast the pool spreads them over its workers
    static void Burst(int items, double workUs)
    {
        Thread.Sleep(30);
        using var all = new CountdownEvent(items);
        var (wall, cpu) = Measure(() =>
        {
            for (int i = 0; i < items; i++) Q(() => { Spin(workUs); all.Signal(); }, false);
            all.Wait();
        });
        Console.WriteLine($"burst items={items} work={workUs}us: wall={wall:F1}ms cpu={cpu:F0}ms (one worker would take {items * workUs / 1000:F0}ms, {Environment.ProcessorCount} workers {items * workUs / 1000 / Environment.ProcessorCount:F1}ms)");
    }

    // A work item queues a burst and returns: the same from inside the pool
    static void BurstFromWorker(int items, double workUs)
    {
        Thread.Sleep(30);
        using var all = new CountdownEvent(items);
        var (wall, cpu) = Measure(() =>
        {
            Chain(64, false, () => { for (int i = 0; i < items; i++) Q(() => { Spin(workUs); all.Signal(); }, false); });
            all.Wait();
        });
        Console.WriteLine($"burst from a worker items={items} work={workUs}us: wall={wall:F1}ms cpu={cpu:F0}ms");
    }

    static void ForkJoin(int rounds, double workUs)
    {
        var (wall, cpu) = Measure(() =>
        {
            using var done = new ManualResetEvent(false);
            void Round(int left)
            {
                if (left == 0) { done.Set(); return; }
                Task t = Task.Run(() => Spin(workUs));
                Spin(workUs);
                t.ContinueWith(_ => Round(left - 1), TaskContinuationOptions.ExecuteSynchronously);
            }
            Q(() => Round(rounds), false);
            done.WaitOne();
        });
        Console.WriteLine($"fork-join rounds={rounds} work={workUs}us each: wall={wall:F0}ms cpu={cpu:F0}ms per round={wall * 1000 / rounds:F0}us (serial would be {2 * workUs:F0}us)");
    }

    static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all";
        ThreadPool.GetMinThreads(out int w, out _);
        Console.WriteLine($"procs={Environment.ProcessorCount} minWorkers={w} corelib={typeof(object).Assembly.ManifestModule.ModuleVersionId} deferral={Environment.GetEnvironmentVariable("DOTNET_ThreadPool_WorkerRequestDeferral") ?? "default"}");
        // Let every worker see short work items first
        using (var warm = new CountdownEvent(20000))
        {
            for (int i = 0; i < 20000; i++) Q(() => warm.Signal(), false);
            warm.Wait();
        }
        Chains(8, 20000, 1, false);

        if (what == "compare")
        {
            // Keep the work fixed across stock, the default build and the opt-in setting.
            Chains(1, 200000, 1, false);
            Chains(1, 200000, 1, true);
            Chains(8, 100000, 1, false);
            Chains(1, 20000, 20, false);
            ForkJoin(20000, 10);
            return;
        }

        if (what == "fork")
        {
            // Sweep both sides of the same fork/join across short and longer work items.
            foreach (int workUs in new[] { 1, 5, 10, 25, 50, 100 })
            {
                ForkJoin(Math.Min(20000, 250000 / workUs), workUs);
            }
            return;
        }

        if (what is "all" or "stall")
        {
            foreach (bool local in new[] { false, true })
            {
                QueueThen("queue, then return", 60, local, (s, k) => { });
                QueueThen("queue, then wait on a kernel event", 60, local, (s, k) => k.WaitOne());
                QueueThen("queue, then wait on a slim event", 60, local, (s, k) => s.Wait());
                QueueThen("queue, then Thread.Sleep(20)", 30, local, (s, k) => Thread.Sleep(20));
                QueueThen("queue, then compute for 20 ms", 30, local, (s, k) => Spin(20000));
                QueueThen("queue two, then compute for 20 ms", 30, local, (s, k) => { Q(() => { }, local); Spin(20000); });
                QueueThen("Task.Run(...).Wait()", 60, local, (s, k) => Task.Run(() => { }).Wait());
            }
            ExternalDuringLong(30, 20000);
        }
        if (what is "all" or "cost")
        {
            foreach (bool local in new[] { false, true })
                foreach (int c in new[] { 1, 2, 4, 8, 16 })
                    Chains(c, 400000, 1, local);
            Chains(1, 100000, 20, false);
            Chains(4, 100000, 20, false);
            ForkJoin(20000, 10);
            ForkJoin(20000, 25);
            ForkJoin(20000, 50);
            ForkJoin(10000, 100);
            ForkJoin(10000, 200);
            ForkJoin(2000, 2000);
            for (int i = 0; i < 3; i++) Burst(20000, 20);
            for (int i = 0; i < 3; i++) Burst(2000, 200);
            for (int i = 0; i < 3; i++) BurstFromWorker(20000, 20);
        }
    }
}
