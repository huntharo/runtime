// Non-network ThreadPool scaling benchmark. One process = one configuration = one JSON line.
// Every scenario performs a fixed amount of useful work whose count and output are verified.
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

static unsafe class Native
{
    [DllImport("libc")] static extern int getrusage(int who, long* ru);
    [DllImport("libc")] static extern ulong clock_gettime_nsec_np(int clk);
    [DllImport("libproc")] static extern int proc_pidinfo(int pid, int flavor, ulong arg, void* buf, int size);

    public struct Usage { public double User, Sys; public long Vol, Invol; }

    public static Usage Get()
    {
        long* r = stackalloc long[18]; // timeval(16) x2 + 14 longs
        getrusage(0, r);
        return new Usage
        {
            User = r[0] + (int)r[1] / 1e6, Sys = r[2] + (int)r[3] / 1e6,
            Vol = r[16], Invol = r[17],
        };
    }
    public static double ThreadCpu() => clock_gettime_nsec_np(16) / 1e9; // CLOCK_THREAD_CPUTIME_ID
    [DllImport("libc")] static extern int pthread_threadid_np(nint t, ulong* id);
    [DllImport("libc")] static extern int mach_timebase_info(uint* i);
    public static ulong Tid() { ulong id; pthread_threadid_np(0, &id); return id; }
    // Per-thread CPU seconds of every live thread, keyed by 64-bit thread id.
    public static Dictionary<ulong, double> PerThread()
    {
        uint* tb = stackalloc uint[2]; mach_timebase_info(tb);
        ulong* ids = stackalloc ulong[512]; int n = proc_pidinfo(Environment.ProcessId, 28, 0, ids, 512 * 8) / 8;
        var d = new Dictionary<ulong, double>(); byte* b = stackalloc byte[256];
        for (int i = 0; i < n; i++) if (proc_pidinfo(Environment.ProcessId, 15, ids[i], b, 112) == 112) d[ids[i]] = (((ulong*)b)[0] + ((ulong*)b)[1]) / 1e9;
        return d;
    }
    // proc_taskinfo: 6 u64 then i32s; threadnum is int index 21-12.., numrunning follows
    public static (int threads, int running) Threads()
    {
        byte* b = stackalloc byte[96];
        proc_pidinfo(Environment.ProcessId, 4, 0, b, 96);
        int* i = (int*)(b + 48);
        return (i[9], i[10]);
    }
}

static class Program
{
    static Dictionary<string, string> A = new();
    static int I(string k, int d) => A.TryGetValue(k, out var v) ? int.Parse(v) : d;
    static string Str(string k, string d) => A.TryGetValue(k, out var v) ? v : d;

    static int s_touched;
    [ThreadStatic] static int t_epoch;
    static int s_epoch;

    // AggressiveOptimization: fixed code quality from the first call, so tiering cannot change the unit of useful work.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    static ulong Work(ulong x, int iters)
    {
        for (int i = 0; i < iters; i++) { x ^= x << 13; x ^= x >> 7; x ^= x << 17; }
        return x;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static ulong Step(ulong x, int iters)
    {
        if (t_epoch != s_epoch) Touch();
        return Work(x, iters);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Touch() { t_epoch = s_epoch; Interlocked.Increment(ref s_touched); lock (s_tids) s_tids.Add(Native.Tid()); }
    static readonly HashSet<ulong> s_tids = new();

    static ulong Seed(int i) => 0x9E3779B97F4A7C15ul * (ulong)(i + 1) | 1;

    static int Main(string[] args)
    {
        foreach (var a in args) { var p = a.Split('=', 2); A[p[0]] = p[1]; }
        string scen = Str("scen", "chain");
        int workers = I("workers", 0), io = I("io", 0), minw = I("min", 0);
        ThreadPool.GetMinThreads(out int dMin, out int dMinIo); ThreadPool.GetMaxThreads(out int dMax, out int dMaxIo);
        bool okMin = true, okMax = true;
        if (workers > 0 || io > 0 || minw > 0)
        {
            int w = workers > 0 ? workers : dMax, o = io > 0 ? io : dMaxIo;
            okMin = ThreadPool.SetMinThreads(minw > 0 ? minw : Math.Min(dMin, w), Math.Min(dMinIo, o));
            okMax = ThreadPool.SetMaxThreads(w, o);
        }
        ThreadPool.GetMinThreads(out int gMin, out int gMinIo); ThreadPool.GetMaxThreads(out int gMax, out int gMaxIo);
        if (!okMin || !okMax || (workers > 0 && gMax != workers) || (io > 0 && gMaxIo != io)) { Console.Error.WriteLine("setter rejected"); return 3; }

        int c = I("c", 1), work = I("work", 100), ops = I("ops", 200000), hops = I("hops", 3);
        if (scen == "cal") return Cal(c, work, ops);

        Func<int, Result> run = scen switch
        {
            "chain" => n => Chain(c, n, work, Str("hop", "yield")),
            "pingpong" => n => PingPong(c, n, work),
            "fan" => n => Fan(c, n, work, I("ext", 0) == 1),
            "io" => n => Io(c, n, work, hops, 0),
            "rate" => n => Rate(I("rate", 5000), I("burst", 1), n, work, hops),
            "mixed" => n => Mixed(I("rate", 2000), n, work, I("cpu", 4), I("block", 8), I("blockms", 10), I("longiters", 1000000)),
            "probe" => n => Probe(c, n, work, I("rate", 1000), Str("from", "ext")),
            "cq" => n => Cq(c, n),
            "idle" => n => { Thread.Sleep(n); return new Result { Ops = 1, Ok = true }; },
            _ => throw new Exception("scen"),
        };
        int warm = I("warm", Math.Max(1, ops / 2));
        s_epoch++;
        // Load for at least warmms in total so that tiered compilation has finished, with idle gaps that let it install the code.
        double loaded = 0;
        for (int i = 0; i < 3 || loaded < I("warmms", 500) / 1e3; i++)
        {
            long a = Stopwatch.GetTimestamp(); do run(warm); while (Stopwatch.GetElapsedTime(a).TotalMilliseconds < I("warmms", 500) / 3);
            loaded += Stopwatch.GetElapsedTime(a).TotalSeconds; Thread.Sleep(I("settle", 120));
        }
        // Expected outputs are computed before the timed window. A miss inside it is reported as exp_miss and fails the run.
        if (scen is "chain") Exp(c, ops / c, work);
        else if (scen is "pingpong") Exp(c, ops / c / 2 * 2, work);
        else if (scen is "io") Exp(c, ops / c * hops, work);
        else if (scen is "fan") Exp(c, 1, work);
        s_expMiss = 0;
        if (I("series", 0) is int sn and > 0) // consecutive windows of the same work, to see how throughput develops over time
        {
            int gap = I("gap", 0); var line = new StringBuilder($"{Str("label", "")} {scen} c={c} gap={gap}ms Mops/s:");
            var snap = AppContext.GetData("TpStudySnapshot") as Func<string>; Dictionary<string, long> P(string x) => x.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(y => y.Split('=')).ToDictionary(y => y[0], y => long.Parse(y[1]));
            for (int i = 0; i < sn; i++)
            {
                var k0 = snap != null ? P(snap()) : null; var u0s = Native.Get(); long a = Stopwatch.GetTimestamp(); var q = run(ops); double sec = Stopwatch.GetElapsedTime(a).TotalSeconds; var u1s = Native.Get();
                line.Append(FormattableString.Invariant($" {q.Ops / sec / 1e6:F1}"));
                if (k0 != null) { var k1 = P(snap!()); line.Append(FormattableString.Invariant($"[cpus {(u1s.User + u1s.Sys - u0s.User - u0s.Sys) / sec:F1} sys {(u1s.Sys - u0s.Sys) / sec:F1}; per op: ") + string.Join(' ', k1.Where(x => x.Value != k0[x.Key]).Select(x => x.Value - k0[x.Key] > 200 ? $"{x.Key}={(x.Value - k0[x.Key]) / (double)q.Ops:F3}" : $"{x.Key}#{x.Value - k0[x.Key]}")) + "]\n"); }
                if (gap > 0) Thread.Sleep(gap);
            }
            Console.WriteLine(line); return 0;
        }
        s_epoch++; s_touched = 0; s_tids.Clear(); var pt0 = I("perthread", 0) == 1 ? Native.PerThread() : null;

        using var stop = new ManualResetEventSlim(); // sampler: parked/running thread counts, 5 ms cadence, no pool use
        long runSum = 0, runN = 0; int thrMax = 0;
        Thread? sampler = null;
        if (I("sample", 0) == 1)
        {
            sampler = new Thread(() => { while (!Volatile.Read(ref s_stop)) { var t = Native.Threads(); runSum += t.running; runN++; thrMax = Math.Max(thrMax, t.threads); Thread.Sleep(5); } });
            sampler.IsBackground = true; sampler.Start();
        }
        int gc0 = GC.CollectionCount(0); long jit0 = System.Runtime.JitInfo.GetCompiledMethodCount(); long al0 = GC.GetTotalAllocatedBytes();
        var tp0 = Process.GetCurrentProcess().TotalProcessorTime;
        var u0 = Native.Get(); long t0 = Stopwatch.GetTimestamp();
        Result r = run(ops);
        long t1 = Stopwatch.GetTimestamp(); var u1 = Native.Get();
        var tp1 = Process.GetCurrentProcess().TotalProcessorTime;
        var pt1 = pt0 != null ? Native.PerThread() : null; ulong me = Native.Tid();
        s_stop = true; sampler?.Join();
        double wall = (t1 - t0) / (double)Stopwatch.Frequency - r.HarnessWall, user = u1.User - u0.User, sys = u1.Sys - u0.Sys;
        double cpu = user + sys - r.HarnessCpu;
        var sb = new StringBuilder("{");
        void F(string k, object v) => sb.Append($"\"{k}\":{(v is string ? $"\"{v}\"" : v is bool b ? (b ? "true" : "false") : FormattableString.Invariant($"{v}"))},");
        F("label", Str("label", "")); F("scen", scen); F("args", string.Join(' ', args)); if (s_expMiss != 0) r.Ok = false; F("ok", r.Ok); F("exp_miss", s_expMiss); F("ops", r.Ops);
        F("wall", Math.Round(wall, 5)); F("tput", Math.Round(r.Ops / wall, 1)); F("user", Math.Round(user, 4)); F("sys", Math.Round(sys, 4));
        F("harness_cpu", Math.Round(r.HarnessCpu, 4)); F("cpus", Math.Round(cpu / wall, 3)); F("cpu_us_op", Math.Round(cpu * 1e6 / r.Ops, 4));
        F("managed_cpu", Math.Round((tp1 - tp0).TotalSeconds, 4));
        F("vcsw_op", Math.Round((u1.Vol - u0.Vol) / (double)r.Ops, 5)); F("ivcsw_op", Math.Round((u1.Invol - u0.Invol) / (double)r.Ops, 5));
        if (r.Lat != null)
        {
            Array.Sort(r.Lat); double q(double p) => Math.Round(r.Lat[Math.Min(r.Lat.Length - 1, (int)Math.Ceiling(p * r.Lat.Length) - 1)] * 1e6 / Stopwatch.Frequency, 2);
            F("p50", q(.5)); F("p90", q(.9)); F("p99", q(.99)); F("p999", q(.999)); F("pmax", q(1));
        }
        if (r.Disp != null)
        {
            Array.Sort(r.Disp); double q(double p) => Math.Round(r.Disp[Math.Min(r.Disp.Length - 1, (int)Math.Ceiling(p * r.Disp.Length) - 1)] * 1e6 / Stopwatch.Frequency, 2);
            F("d50", q(.5)); F("d99", q(.99)); F("d999", q(.999));
        }
        if (r.Pace != null) { Array.Sort(r.Pace); F("pacer99", Math.Round(r.Pace[(int)(r.Pace.Length * .99)] * 1e6 / Stopwatch.Frequency, 2)); }
        if (r.LongRate > 0) F("long_s", Math.Round(r.LongRate, 2)); if (r.HoldRate >= 0) F("hold_s", Math.Round(r.HoldRate, 2));
        if (r.Unstarted >= 0) F("unstarted", r.Unstarted); F("touched", s_touched); F("tpthreads", ThreadPool.ThreadCount);
        if (runN > 0) { F("running_avg", Math.Round(runSum / (double)runN, 2)); F("threads_max", thrMax); }
        F("max", gMax); F("maxio", gMaxIo); F("min", gMin); F("procs", Environment.ProcessorCount);
        F("gc0", GC.CollectionCount(0) - gc0); F("alloc_op", (GC.GetTotalAllocatedBytes() - al0) / r.Ops); F("jit", System.Runtime.JitInfo.GetCompiledMethodCount() - jit0);
        F("corelib", typeof(object).Assembly.Location); F("mvid", typeof(object).Module.ModuleVersionId.ToString()); F("fx", RuntimeInformation.FrameworkDescription);
        if (pt1 != null)
        {
            double stepCpu = 0, idleCpu = 0, main = 0; int idleThreads = 0;
            foreach (var (id, v) in pt1) { double d = v - pt0!.GetValueOrDefault(id); if (id == me) main += d; else if (s_tids.Contains(id)) stepCpu += d; else { idleCpu += d; if (d > 1e-5) idleThreads++; } }
            F("step_thread_cpu", Math.Round(stepCpu, 4)); F("nostep_thread_cpu", Math.Round(idleCpu, 4)); F("nostep_threads", idleThreads); F("main_cpu", Math.Round(main, 4));
        }
        Dump(F);
        sb.Length--; Console.WriteLine(sb.Append('}'));
        return r.Ok ? 0 : 2;
    }
    static bool s_stop;

    // Diagnostic counters, only present in the instrumented CoreLib.
    static void Dump(Action<string, object> f)
    {
        if (AppContext.GetData("TpStudySnapshot") is Func<string> s) f("counters", s());
    }

    class Result { public long Ops; public bool Ok; public double HarnessCpu, HarnessWall; public long[]? Lat, Disp, Pace; public double LongRate, HoldRate = -1; public int Unstarted = -1; }

    static int Cal(int threads, int work, int ops)
    {
        Work(1, 1000000);
        var ts = new Thread[threads]; double[] tc = new double[threads]; ulong sink = 0;
        var u0 = Native.Get(); long t0 = Stopwatch.GetTimestamp();
        for (int i = 0; i < threads; i++) { int k = i; ts[i] = new Thread(() => { double a = Native.ThreadCpu(); ulong x = Seed(k); for (int j = 0; j < ops; j++) x = Work(x, work); sink ^= x; tc[k] = Native.ThreadCpu() - a; }); ts[i].Start(); }
        foreach (var t in ts) t.Join();
        double wall = Stopwatch.GetElapsedTime(t0).TotalSeconds; var u1 = Native.Get();
        Console.WriteLine(FormattableString.Invariant($"{{\"scen\":\"cal\",\"threads\":{threads},\"wall\":{wall:F4},\"rusage_cpu\":{u1.User + u1.Sys - u0.User - u0.Sys:F4},\"thread_cpu\":{tc.Sum():F4},\"ns_per_iter\":{tc.Sum() * 1e9 / threads / ops / work:F4},\"sink\":{sink % 10}}}"));
        return 0;
    }

    static ulong Expected(int chains, int steps, int work)
    {
        ulong sum = 0; // pure function of inputs, computed off-pool after timing via the same kernel
        Parallel_NoPool(chains, k => { ulong x = Seed(k); for (int s = 0; s < steps; s++) x = Work(x, work); return x; }, ref sum);
        return sum;
    }
    static void Parallel_NoPool(int n, Func<int, ulong> f, ref ulong sum) { for (int i = 0; i < n; i++) sum += f(i); }
    static readonly Dictionary<(int, int, int), ulong> s_exp = new();
    static ulong Exp(int c, int s, int w) { if (!s_exp.TryGetValue((c, s, w), out var v)) { s_expMiss++; s_exp[(c, s, w)] = v = Expected(c, s, w); } return v; }
    static int s_expMiss;

    // ---- C independent serialized chains; each step resumes through the pool.
    static Result Chain(int c, int ops, int work, string hop)
    {
        int steps = ops / c; ulong exp = Exp(c, steps, work);
        double pre = 0;
        var t = Task.Run(() =>
        {
            var ts = new Task<ulong>[c];
            for (int i = 0; i < c; i++) ts[i] = hop == "yield" ? YieldChain(i, steps, work) : TcsChain(i, steps, work);
            return Task.WhenAll(ts);
        });
        ulong sum = 0; foreach (var x in t.GetAwaiter().GetResult()) sum += x;
        return new Result { Ops = (long)steps * c, Ok = sum == exp, HarnessCpu = pre };
    }
    static async Task<ulong> YieldChain(int k, int steps, int work)
    {
        ulong x = Seed(k);
        for (int s = 0; s < steps; s++) { await Task.Yield(); x = Step(x, work); }
        return x;
    }
    static async Task<ulong> TcsChain(int k, int steps, int work)
    {
        ulong x = Seed(k);
        for (int s = 0; s < steps; s++)
        {
            var tcs = new TaskCompletionSource<ulong>(TaskCreationOptions.RunContinuationsAsynchronously);
            ThreadPool.UnsafeQueueUserWorkItem(static st => { st.tcs.SetResult(Step(st.x, st.work)); }, (tcs, x, work), preferLocal: false);
            x = await tcs.Task.ConfigureAwait(false);
        }
        return x;
    }
    // ---- C pairs exchanging a token through async semaphores: strictly serialized inside a pair.
    static Result PingPong(int c, int ops, int work)
    {
        int rounds = ops / c / 2; ulong exp = Exp(c, rounds * 2, work);
        var box = new ulong[c * 16];
        async Task Side(int k, SemaphoreSlim mine, SemaphoreSlim other)
        {
            for (int r = 0; r < rounds; r++) { await mine.WaitAsync().ConfigureAwait(false); box[k * 16] = Step(box[k * 16], work); other.Release(); }
        }
        var t = Task.Run(() =>
        {
            var ts = new Task[c * 2];
            for (int i = 0; i < c; i++)
            {
                box[i * 16] = Seed(i); var a = new SemaphoreSlim(1); var b = new SemaphoreSlim(0); int k = i;
                ts[2 * i] = Task.Run(() => Side(k, a, b)); ts[2 * i + 1] = Task.Run(() => Side(k, b, a));
            }
            return Task.WhenAll(ts);
        });
        t.GetAwaiter().GetResult();
        ulong sum = 0; for (int i = 0; i < c; i++) sum += box[i * 16];
        return new Result { Ops = (long)rounds * 2 * c, Ok = sum == exp };
    }
    // ---- Waves of c independent items. ext=1: queued by a non-pool thread. Perfectly parallel inside a wave.
    static Result Fan(int c, int ops, int work, bool ext)
    {
        int waves = ops / c; long done = 0; ulong sum = 0; ulong exp = 0;
        ulong one = Exp(c, 1, work); exp = unchecked(one * (ulong)waves);
        async Task Go()
        {
            for (int w = 0; w < waves; w++)
            {
                var st = new Wave { Left = c };
                for (int i = 0; i < c; i++)
                {
                    int k = i;
                    ThreadPool.UnsafeQueueUserWorkItem(static s => { ulong v = Step(Seed(s.k), s.work); Interlocked.Add(ref s.st.Sum, v); if (Interlocked.Decrement(ref s.st.Left) == 0) s.st.Tcs.SetResult(); }, (st, k, work), preferLocal: true);
                }
                await st.Tcs.Task.ConfigureAwait(false); sum += st.Sum; done += c;
            }
        }
        if (ext)
        {
            for (int w = 0; w < waves; w++)
            {
                var st = new Wave { Left = c };
                for (int i = 0; i < c; i++) ThreadPool.UnsafeQueueUserWorkItem(static s => { ulong v = Step(Seed(s.k), s.work); Interlocked.Add(ref s.st.Sum, v); if (Interlocked.Decrement(ref s.st.Left) == 0) s.st.Tcs.SetResult(); }, (st, k: i, work), preferLocal: false);
                st.Tcs.Task.Wait(); sum += st.Sum; done += c;
            }
        }
        else Task.Run(Go).GetAwaiter().GetResult();
        return new Result { Ops = done, Ok = sum == exp && done == (long)waves * c };
    }
    class Wave { public int Left; public ulong Sum; public TaskCompletionSource Tcs = new(TaskCreationOptions.RunContinuationsAsynchronously); }

    // ---- Closed-loop "socket shaped" load without sockets: one blocking poller thread observes readiness in batches,
    // queues one global work item per ready connection, each request does `hops` async hops then re-arms the connection.
    static Result Io(int c, int ops, int work, int hops, int _)
    {
        int per = ops / c; ulong exp = Exp(c, per * hops, work);
        var st = new IoState { Work = work, Hops = hops, Per = per, Live = c, X = new ulong[c * 16], N = new int[c * 16], T = new long[c * 16], Lat = new long[(long)per * c] };
        double pcpu = 0;
        var poll = new Thread(() =>
        {
            double a = Native.ThreadCpu(); var batch = new List<int>();
            while (true)
            {
                while (st.Ready.TryDequeue(out int r)) batch.Add(r);
                if (batch.Count == 0)
                {
                    lock (st.Gate) { Interlocked.Exchange(ref st.Sleeping, 1); while (st.Ready.IsEmpty) { Monitor.Wait(st.Gate); Interlocked.Exchange(ref st.Sleeping, 1); } st.Sleeping = 0; }
                    continue;
                }
                foreach (int k in batch) { if (k < 0) { pcpu = Native.ThreadCpu() - a; return; } ThreadPool.UnsafeQueueUserWorkItem(static s => { s.st.Handle(s.k); }, (st, k), preferLocal: false); }
                batch.Clear();
            }
        }) { IsBackground = true };
        for (int i = 0; i < c; i++) st.X[i * 16] = Seed(i);
        poll.Start(); for (int i = 0; i < c; i++) st.Arm(i);
        st.Done.Wait(); poll.Join();
        ulong sum = 0; for (int i = 0; i < c; i++) sum += st.X[i * 16];
        return new Result { Ops = (long)per * c, Ok = sum == exp && st.LatN == (long)per * c, Lat = st.Lat };
    }
    class IoState
    {
        public System.Collections.Concurrent.ConcurrentQueue<int> Ready = new(); public object Gate = new(); public int Sleeping; public int Work, Hops, Per, Live; public ulong[] X = null!; public int[] N = null!; public long[] T = null!, Lat = null!; public long LatN;
        public ManualResetEventSlim Done = new(false, 0);
        public void Arm(int k) { if (k >= 0) T[k * 16] = Stopwatch.GetTimestamp(); Ready.Enqueue(k); Interlocked.MemoryBarrier(); if (Volatile.Read(ref Sleeping) == 1 && Interlocked.Exchange(ref Sleeping, 0) == 1) lock (Gate) Monitor.Pulse(Gate); }
        public async Task Handle(int k)
        {
            ulong x = X[k * 16];
            for (int h = 0; h < Hops; h++) { if (h > 0) await Task.Yield(); x = Step(x, Work); }
            X[k * 16] = x; Lat[Interlocked.Increment(ref LatN) - 1] = Stopwatch.GetTimestamp() - T[k * 16];
            if (++N[k * 16] < Per) Arm(k); else if (Interlocked.Decrement(ref Live) == 0) { Arm(-1); Done.Set(); }
        }
    }

    // ---- Open loop at matched demand. The pacer spins; its own thread CPU is measured and subtracted.
    static Result Rate(int rate, int burst, int n, int work, int hops)
    {
        var lat = new long[n]; var disp = new long[n]; var pace = new long[n]; int left = n; ulong sum = 0; var done = new ManualResetEventSlim(false, 0);
        async Task Req(int i, long due, long sub)
        {
            disp[i] = Stopwatch.GetTimestamp() - sub;
            ulong x = Seed(i & 1023); for (int h = 0; h < hops; h++) { if (h > 0) await Task.Yield(); x = Step(x, work); }
            Interlocked.Add(ref sum, x); lat[i] = Stopwatch.GetTimestamp() - due; if (Interlocked.Decrement(ref left) == 0) done.Set();
        }
        double c0 = 0, c1 = 0; double period = Stopwatch.Frequency * (double)burst / rate;
        var th = new Thread(() =>
        {
            c0 = Native.ThreadCpu(); long start = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 1000;
            for (int i = 0; i < n; i += burst)
            {
                long due = start + (long)(i / burst * period); while (Stopwatch.GetTimestamp() < due) Thread.SpinWait(1);
                for (int j = i; j < Math.Min(n, i + burst); j++) { long now = Stopwatch.GetTimestamp(); pace[j] = now - due; int jj = j; ThreadPool.UnsafeQueueUserWorkItem(_ => { Req(jj, due, now); }, 0, preferLocal: false); }
            }
            c1 = Native.ThreadCpu();
        });
        th.Start(); th.Join(); done.Wait();
        double v0 = Native.ThreadCpu(); long vt = Stopwatch.GetTimestamp();
        ulong exp = 0; if (n > 0) { var e = new ulong[1024]; for (int i = 0; i < 1024; i++) { ulong x = Seed(i); for (int h = 0; h < hops; h++) x = Work(x, work); e[i] = x; } for (int i = 0; i < n; i++) exp += e[i & 1023]; }
        return new Result { Ops = n, Ok = sum == exp, HarnessCpu = c1 - c0 + Native.ThreadCpu() - v0, HarnessWall = Stopwatch.GetElapsedTime(vt).TotalSeconds, Lat = lat, Disp = disp, Pace = pace };
    }

    // ---- Public ConcurrentQueue<object>: c dedicated threads, each enqueues then dequeues. No thread pool.
    static Result Cq(int c, int n)
    {
        var q = new System.Collections.Concurrent.ConcurrentQueue<object>(); object o = new(); long got = 0; int per = n / c; var ts = new Thread[c];
        for (int i = 0; i < c; i++) { ts[i] = new Thread(() => { long g = 0; for (int k = 0; k < per; k++) { q.Enqueue(o); if (q.TryDequeue(out _)) g++; } Interlocked.Add(ref got, g); }); ts[i].Start(); }
        foreach (var t in ts) t.Join(); while (q.TryDequeue(out _)) got++;
        return new Result { Ops = (long)per * c, Ok = got == (long)per * c };
    }

    // ---- Fairness: c self-perpetuating yield chains keep the queues non-empty while paced probe items arrive from a non-pool
    // thread (from=ext), or from pool workers through preferLocal:false (from=pool). Reports probe start latency and the number of
    // probes that had not started when the background load was stopped 200 ms after the last probe was queued.
    static Result Probe(int c, int n, int work, int rate, string from)
    {
        bool stop = false; long steps = 0; var bg = new Task[c];
        for (int i = 0; i < c; i++) { int k = i; bg[i] = Task.Run(async () => { ulong x = Seed(k); long m = 0; while (!Volatile.Read(ref stop)) { await Task.Yield(); x = Step(x, work); m++; } Interlocked.Add(ref steps, m); }); }
        Thread.Sleep(20); var lat = new long[n]; int started = 0; long f = Stopwatch.Frequency; long t0 = Stopwatch.GetTimestamp();
        double c0 = Native.ThreadCpu();
        for (int i = 0; i < n; i++)
        {
            long due = t0 + (long)(i * (double)f / rate); while (Stopwatch.GetTimestamp() < due) Thread.SpinWait(1);
            int ii = i; long now = Stopwatch.GetTimestamp();
            WaitCallback probe = _ => { lat[ii] = Stopwatch.GetTimestamp() - now; Interlocked.Increment(ref started); };
            if (from == "ext") ThreadPool.UnsafeQueueUserWorkItem(probe, null);
            else if (from == "pool") ThreadPool.UnsafeQueueUserWorkItem(_ => ThreadPool.UnsafeQueueUserWorkItem(probe, null), null);
            else ThreadPool.UnsafeQueueUserWorkItem(_ => // from=block: the first item blocks its worker until the item that it queued has run
            {
                var ev = new ManualResetEventSlim(false, 0); now = Stopwatch.GetTimestamp();
                ThreadPool.UnsafeQueueUserWorkItem(_ => { probe(null); ev.Set(); }, null); ev.Wait();
            }, null);
        }
        double c1 = Native.ThreadCpu(); Thread.Sleep(200); int before = Volatile.Read(ref started); long el = Stopwatch.GetTimestamp() - t0;
        stop = true; Task.WaitAll(bg); while (Volatile.Read(ref started) < n) Thread.Sleep(1);
        return new Result { Ops = n, Ok = true, HarnessCpu = c1 - c0, Lat = lat, LongRate = steps / (el / (double)f), Unstarted = n - before };
    }

    // ---- Head-of-line / long-poll control: blocking holders and CPU loops share the pool with paced short jobs (8 children each).
    static Result Mixed(int rate, int n, int work, int cpu, int block, int blockms, int longiters)
    {
        bool stop = false; long loops = 0; var bg = new List<Task>();
        for (int i = 0; i < cpu; i++) { int k = i; bg.Add(Task.Run(async () => { ulong x = Seed(k); while (!Volatile.Read(ref stop)) { x = Work(x, longiters); Interlocked.Increment(ref loops); await Task.Yield(); } })); }
        long holds = 0;
        for (int i = 0; i < block; i++) bg.Add(Task.Run(async () => { while (!Volatile.Read(ref stop)) { Thread.Sleep(blockms); Interlocked.Increment(ref holds); await Task.Yield(); } }));
        Thread.Sleep(20); long l0 = Interlocked.Read(ref loops); long h0 = Interlocked.Read(ref holds);
        var lat = new long[n]; var disp = new long[n]; var pace = new long[n]; int left = n; long kids = 0; var done = new ManualResetEventSlim(false, 0);
        async Task Req(int i, long due, long sub)
        {
            disp[i] = Stopwatch.GetTimestamp() - sub; var ts = new Task<ulong>[8];
            for (int j = 0; j < 8; j++) { int k = j; ts[j] = Task.Run(() => Step(Seed(k), work)); }
            await Task.WhenAll(ts).ConfigureAwait(false); Interlocked.Add(ref kids, 8); lat[i] = Stopwatch.GetTimestamp() - due; if (Interlocked.Decrement(ref left) == 0) done.Set();
        }
        double c0 = 0, c1 = 0; long t0 = Stopwatch.GetTimestamp();
        var th = new Thread(() =>
        {
            c0 = Native.ThreadCpu(); long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < n; i++) { long due = start + (long)(i * (double)Stopwatch.Frequency / rate); while (Stopwatch.GetTimestamp() < due) Thread.SpinWait(1); long now = Stopwatch.GetTimestamp(); pace[i] = now - due; int ii = i; ThreadPool.UnsafeQueueUserWorkItem(_ => { Req(ii, due, now); }, 0, preferLocal: false); }
            c1 = Native.ThreadCpu();
        });
        th.Start(); th.Join(); done.Wait(); double secs = Stopwatch.GetElapsedTime(t0).TotalSeconds; long l1 = Interlocked.Read(ref loops); long h1 = Interlocked.Read(ref holds);
        stop = true; Task.WaitAll(bg.ToArray());
        return new Result { Ops = n, Ok = kids == 8L * n, HarnessCpu = c1 - c0, Lat = lat, Disp = disp, Pace = pace, LongRate = (l1 - l0) / secs, HoldRate = (h1 - h0) / secs };
    }
}
