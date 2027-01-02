// Watch.cs - only for measuring (LF_ALLOC=1): which things are made most often, and which are large.
using System; using System.Collections.Generic; using System.Diagnostics.Tracing; using System.Linq;
namespace Lantern.Game;
public sealed class Watch : EventListener {
    static readonly Dictionary<string, double> all = new(), big = new(); protected override void OnEventSourceCreated(EventSource s) { if (s.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(s, EventLevel.Verbose, (EventKeywords)1); }
    protected override void OnEventWritten(EventWrittenEventArgs e) { if (e.EventName?.StartsWith("GCAllocationTick") != true) return; var n = (string)e.Payload[5]; var b = Convert.ToDouble(e.Payload[3]); bool large = Convert.ToInt32(e.Payload[1]) == 1; lock (all) { var d = large ? big : all; d[n] = d.GetValueOrDefault(n) + b; } }
    public static void Clear() { lock (all) { all.Clear(); big.Clear(); } } public static string Tell() { lock (all) { string F(Dictionary<string, double> d) => string.Join("\n", d.OrderByDescending((x) => x.Value).Take(16).Select((x) => $"   {x.Value / 1e6:0.0} MB {x.Key}")); return "small:\n" + F(all) + "\nlarge:\n" + F(big); } }
}
