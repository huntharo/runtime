// Export only GC events from a private EventPipe stream. Output timestamps stay private.
using System.Text.Json;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;

static long EpochUs(TraceEvent e) => (e.TimeStamp.ToUniversalTime().Ticks - DateTime.UnixEpoch.Ticks) / 10;

if (args.Length == 0)
    throw new ArgumentException("Supply one or more private .nettrace files");
foreach (var input in args)
{
    using var source = new EventPipeEventSource(input);
    var records = new List<object>();
    source.Clr.GCSuspendEEStart += e => records.Add(new { kind = "suspend", us = EpochUs(e), reason = e.Reason.ToString() });
    source.Clr.GCSuspendEEStop += e => records.Add(new { kind = "suspended", us = EpochUs(e) });
    source.Clr.GCRestartEEStop += e => records.Add(new { kind = "running", us = EpochUs(e) });
    source.Clr.GCStart += e => records.Add(new { kind = "start", us = EpochUs(e), gen = e.Depth, number = e.Count });
    source.Clr.GCGlobalHeapHistory += e => records.Add(new { kind = "heaps", us = EpochUs(e), heaps = e.NumHeaps });
    source.Process();
    if (source.EventsLost != 0 || records.Count == 0)
        throw new InvalidDataException($"Events lost {source.EventsLost}, records {records.Count}");
    File.WriteAllText(Path.ChangeExtension(input, ".pauses.json"), JsonSerializer.Serialize(records));
    Console.WriteLine($"{records.Count} records, no events lost");
}
