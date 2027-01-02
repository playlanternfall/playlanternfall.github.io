// More.cs - small helpers of the translated rules, and the pictures they paint.
using System; using System.Collections.Generic; using System.Linq; using System.Runtime.CompilerServices; using System.Text;
namespace Lantern;
public static partial class R {
    public static bool T(double n) => n != 0 && n == n; public static bool T(string s) => !string.IsNullOrEmpty(s); public static bool T(bool b) => b;
    public static readonly V FnString = F((z, a, b, c, d, x) => S(a)), FnNumber = F((z, a, b, c, d, x) => Num(a)), FnBoolean = F((z, a, b, c, d, x) => T(a)), FnparseInt = F((z, a, b, c, d, x) => ParseInt(a, b.U ? 10 : Num(b))), FnparseFloat = F((z, a, b, c, d, x) => ParseFloat(a));
    public static readonly Dictionary<string, V> World = new(); static readonly HashSet<string> told = new(); public static V G(string n) { if (World.TryGetValue(n, out var v)) return v; if (told.Add(n)) Warn?.Invoke("not here: " + n); return default; }
    public static V Gm(string n) => n switch { "Number.isFinite" => F((z, a, b, c, d, x) => IsFin(a)), "Number.isInteger" => F((z, a, b, c, d, x) => IsInt(a)), "Array.isArray" => F((z, a, b, c, d, x) => a.O is Arr), "Object.values" => F((z, a, b, c, d, x) => Values(a)), "Object.keys" => F((z, a, b, c, d, x) => Keys(a)), "Math.round" => F((z, a, b, c, d, x) => Round(Num(a))), "Math.floor" => F((z, a, b, c, d, x) => Math.Floor(Num(a))), "Math.sin" => F((z, a, b, c, d, x) => Math.Sin(Num(a))), "Math.cos" => F((z, a, b, c, d, x) => Math.Cos(Num(a))), "Math.abs" => F((z, a, b, c, d, x) => Math.Abs(Num(a))), "Math.ceil" => F((z, a, b, c, d, x) => Math.Ceiling(Num(a))), "Math.sqrt" => F((z, a, b, c, d, x) => Math.Sqrt(Num(a))), "Math.hypot" => F((z, a, b, c, d, x) => Hypot(Num(a), b.U ? 0 : Num(b), c.U ? 0 : Num(c))), "Math.atan2" => F((z, a, b, c, d, x) => Math.Atan2(Num(a), Num(b))), "Math.max" => F((z, a, b, c, d, x) => MaxOf(Rest(0, a, b, c, d, x))), "Math.min" => F((z, a, b, c, d, x) => MinOf(Rest(0, a, b, c, d, x))), "Math.imul" => F((z, a, b, c, d, x) => Imul(Num(a), Num(b))), "Math.log" => F((z, a, b, c, d, x) => Math.Log(Num(a))), "Math.pow" => F((z, a, b, c, d, x) => Math.Pow(Num(a), Num(b))), "Date.now" => F((z, a, b, c, d, x) => Now()), "Math.random" => F((z, a, b, c, d, x) => Rand()), _ => G(n) };
    public static readonly V DecimalClass = new Fn((z, a, b, c, d, x) => Dec.Of(a)) { New = (a) => Dec.Of(a.Length > 0 ? a[0] : default) };
    [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double Len(V v) => v.O is Arr a ? a.Len : v.O is string s ? s.Length : v.Nul ? Num(Bad($"Cannot read properties of {S(v)} (reading 'length')")) : Num(Get(v, LenSite)); static readonly Site LenSite = new("length");
    public static V FromCodes(Arr a) { var b = new StringBuilder(); for (int i = 0; i < a.Len; i++) b.Append((char)(int)Num(a.A[i])); return b.ToString(); }
    public static V NewRx(V s, V f = default) => s.O is Rx r ? new Rx(r.Source, f.U ? r.Flags : S(f)) : new Rx(S(s), f.U ? "" : S(f));
    public static V Class(Obj proto, Func<V[], V> make) { var f = new Fn((z, a, b, c, d, x) => Bad("use new")) { New = make }; f.With("prototype", proto); return f; }
    public static readonly Shape ErrShape = Shape.Of("message"); public static V Caught(Exception e) { if (e is JsErr j) return j.Val; return new Obj(ErrShape, new V[] { e.Message }).With("stack", e.ToString()); }
    public static V ToA(V v) => v.O is Arr ? v : new Arr().All(v); public static V Tail(V v, int i) { var a = (Arr)v.O; var r = new Arr(); for (; i < a.Len; i++) r.Push(a.A[i]); return r; }
    public static V InvOn(V f, V self, V a = default, V b = default, V c = default, V d = default, V[] x = null) => f.O is Fn g ? g.D(self, a, b, c, d, x) : f.O is string or null && self.O is not null ? Bad("not a function") : Bad("not a function");
    public static V CallIArr(V r, V k, Arr a) => InvArr(Idx(r, k), r, a); public static V Log(params V[] a) { Warn?.Invoke(string.Join(" ", a.Select(S))); return default; }
    public static V Later(V what) { var never = new Obj(); never.With("then", F((z, a, b, c, d, x) => never)).With("catch", F((z, a, b, c, d, x) => never)); return never; } public static V Await(V v) => v;
    public static Dec Decmax(Dec a, Dec b) => a.Lt(b) ? b : a; public static Dec Decmin(Dec a, Dec b) => a.Gt(b) ? b : a;
}
/// A finished picture: its size and its points, ready for the graphics card.
public sealed class Pic { public string Id; public int W, H; public byte[] Px; }
public static class Pics {
    static readonly Dictionary<string, Pic> all = new(); static int no; public static Pic Get(string id) { lock (all) return all.GetValueOrDefault(id); } public static void Drop(string id) { lock (all) all.Remove(id); }
    static readonly Site W = new("w"), H = new("h"), D = new("d");
    public static V Make(V p) { int w = (int)R.Num(R.Get(p, W)), h = (int)R.Num(R.Get(p, H)); var b = new byte[w * h * 4]; var d = (Arr)R.Get(p, D).O; for (int i = 0; i < d.Len && i < w * h; i++) { if (d.A[i].O is not Arr c) continue; var v = (Arr)Rules.m_engine_art.vivid(c).O; int o = i * 4; b[o] = (byte)R.Num(v.A[0]); b[o + 1] = (byte)R.Num(v.A[1]); b[o + 2] = (byte)R.Num(v.A[2]); b[o + 3] = c.Len > 3 && !c.A[3].Nul ? (byte)R.Num(c.A[3]) : (byte)255; } lock (all) { string id = "pic:" + ++no; all[id] = new Pic { Id = id, W = w, H = h, Px = b }; return id; } }
}
