// V.cs - one value of the game's rules: a number, a text, yes/no, a thing, or nothing.
using System; using System.Collections.Generic; using System.Globalization; using System.Runtime.CompilerServices; using System.Text;
namespace Lantern;
public sealed class Tag { public readonly string Name; Tag(string n) { Name = n; } public static readonly Tag Num = new("number"), Null = new("object"), True = new("boolean"), False = new("boolean"); }
public readonly struct V : IEquatable<V> {
    public readonly object O; public readonly double N;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] public V(object o, double n = 0) { O = o; N = n; }
    public static readonly V Null = new(Tag.Null), True = new(Tag.True), False = new(Tag.False);
    [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(double n) => new(Tag.Num, n);
    public static implicit operator V(bool b) => b ? True : False;
    public static implicit operator V(string s) => new(s);
    public static implicit operator V(Obj o) => new(o);
    public bool U => O == null; public bool Nul => O == null || O == (object)Tag.Null; public bool IsN => O == (object)Tag.Num;
    public bool Equals(V b) => R.Same(this, b); public override bool Equals(object o) => o is V v && Equals(v);
    public override int GetHashCode() => O == null ? 0 : O == (object)Tag.Num ? (N == 0 ? 0 : N.GetHashCode()) : O is string s ? s.GetHashCode() : RuntimeHelpers.GetHashCode(O);
    public override string ToString() => R.S(this);
}
/// Where a name is used in the rules; remembers where it was found the last time.
public sealed class Site { public readonly string Name; public readonly M Id; internal Shape Sh; internal int At; internal Shape PSh; internal V PV; public Site(string n) { Name = n; if (!Enum.TryParse("_" + n, out Id)) Id = M.None; } }
public sealed class Shape {
    internal Dictionary<string, int> Map = new(); internal List<string> Keys = new(); Dictionary<string, Shape> next; internal bool Own, Ints;
    public static readonly Shape Empty = new();
    internal static bool IsInt(string k) { if (k.Length == 0 || k.Length > 10 || (k[0] == '0' && k.Length > 1)) return false; foreach (char c in k) if (c < '0' || c > '9') return false; return true; }
    internal Shape Add(string k) { if (Own) { Map[k] = Keys.Count; Keys.Add(k); if (IsInt(k)) Ints = true; return this; } if (Keys.Count >= 40) return Copy().Add(k); lock (this) { next ??= new(); if (!next.TryGetValue(k, out var s)) { s = Copy(); s.Own = false; s.Map[k] = s.Keys.Count; s.Keys.Add(k); if (IsInt(k)) s.Ints = true; if (next.Count > 64) return s; next[k] = s; } return s; } }
    internal Shape Copy() => new() { Map = new(Map), Keys = new(Keys), Own = true, Ints = Ints };
    public static Shape Of(params string[] k) { var s = Empty; foreach (var x in k) if (!s.Map.ContainsKey(x)) s = s.Add(x); return s; }
}
public sealed class Accessor { public Fn Get, Set; }
public class Obj {
    internal Shape Sh = Shape.Empty; internal V[] Sl = Array.Empty<V>(); public Obj Proto;
    public Obj() { } public Obj(Shape s, V[] v) { Sh = s; Sl = v; }
    public virtual string Kind => "Object";
    public V this[string k] { get => Get(k); set => Put(k, value); }
    public virtual V Get(string k) { for (var o = this; o != null; o = o.Proto) if (o.Sh.Map.TryGetValue(k, out int i)) { var v = o.Sl[i]; return v.O is Accessor a ? a.Get?.Call(this) ?? default : v; } return default; }
    public virtual bool Has(string k) { for (var o = this; o != null; o = o.Proto) if (o.Sh.Map.ContainsKey(k)) return true; return false; }
    public virtual bool HasOwn(string k) => Sh.Map.ContainsKey(k);
    public virtual void Put(string k, V v) {
        if (Sh.Map.TryGetValue(k, out int i)) { if (Sl[i].O is Accessor a) a.Set?.Call(this, v); else Sl[i] = v; return; }
        for (var p = Proto; p != null; p = p.Proto) if (p.Sh.Map.TryGetValue(k, out i) && p.Sl[i].O is Accessor a) { a.Set?.Call(this, v); return; }
        int n = Sh.Keys.Count; Sh = Sh.Add(k); if (n >= Sl.Length) Array.Resize(ref Sl, Math.Max(4, n * 2)); Sl[n] = v; }
    public Obj With(string k, V v) { if (Sh.Map.TryGetValue(k, out int i)) Sl[i] = v; else Put(k, v); return this; }
    public Obj Acc(string k, Fn g, Fn s) { var a = Sh.Map.TryGetValue(k, out int i) && Sl[i].O is Accessor o ? o : new Accessor(); if (g != null) a.Get = g; if (s != null) a.Set = s; if (i == 0 && !Sh.Map.ContainsKey(k)) { int n = Sh.Keys.Count; Sh = Sh.Add(k); if (n >= Sl.Length) Array.Resize(ref Sl, Math.Max(4, n * 2)); Sl[n] = new V(a); } else Sl[Sh.Map[k]] = new V(a); return this; }
    public Obj Spread(V from) { if (from.O is string s) { for (int i = 0; i < s.Length; i++) With(i.ToString(), s[i].ToString()); } else if (from.O is Obj o) foreach (var k in o.Keys()) With(k, o.Get(k)); return this; }
    public virtual bool Del(string k) { if (!Sh.Map.TryGetValue(k, out int i)) return true; var s = new Shape { Own = true }; var v = new V[Math.Max(4, Sl.Length)]; int n = 0; for (int j = 0; j < Sh.Keys.Count; j++) if (j != i) { s.Map[Sh.Keys[j]] = n; s.Keys.Add(Sh.Keys[j]); if (Shape.IsInt(Sh.Keys[j])) s.Ints = true; v[n++] = Sl[j]; } Sh = s; Sl = v; return true; }
    /// Names in the order JavaScript gives them: whole numbers first, then as they were added.
    public virtual List<string> Keys() { if (!Sh.Ints) return new(Sh.Keys); var a = new List<string>(); var b = new List<string>(); foreach (var k in Sh.Keys) (Shape.IsInt(k) ? a : b).Add(k); a.Sort((x, y) => double.Parse(x, CultureInfo.InvariantCulture).CompareTo(double.Parse(y, CultureInfo.InvariantCulture))); a.AddRange(b); return a; }
    public virtual V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { var f = R.Get(this, s); if (f.O is Fn g) return g.D(this, a, b, c, d, x); return R.Bad($"{s.Name} is not a function"); }
}
public delegate V Body(V self, V a, V b, V c, V d, V[] x);
public class Fn : Obj {
    public readonly Body D; public Obj Made; public Func<V[], V> New; public Fn(Body d) { D = d; } public override string Kind => "Function";
    public V Call(V self, V a = default, V b = default, V c = default, V d = default, V[] x = null) => D(self, a, b, c, d, x);
    public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { switch (s.Id) { case M._call: return D(a, b, c, d, R.At(x, 0), null); case M._apply: if (!Sh.Map.ContainsKey("apply")) return R.InvArr(this, a, b.O as Arr); break; case M._bind: { V me = a, p = b; int k = n; return new Fn((_, q, r, t, u, y) => k < 2 ? D(me, q, r, t, u, y) : D(me, p, q, r, t, null)); } } return base.Invoke(s, n, a, b, c, d, x); }
}
public sealed class JsErr : Exception { public readonly V Val; public JsErr(V v) : base(v.O is Obj o ? R.S(o.Get("message")) : R.S(v)) { Val = v; } }
public class Arr : Obj {
    public V[] A; public int Len; public Arr(int cap = 0) { A = cap > 0 ? new V[cap] : Array.Empty<V>(); } public Arr(V[] a) { A = a; Len = a.Length; } public override string Kind => "Array";
    public V At(int i) => (uint)i < (uint)Len ? A[i] : default;
    public void Push(V v) { if (Len == A.Length) Array.Resize(ref A, Math.Max(4, Len * 2)); A[Len++] = v; }
    public void SetAt(int i, V v) { if (i < 0) return; if (i >= Len) SetLen(i + 1); A[i] = v; }
    public void SetLen(int n) { if (n > A.Length) Array.Resize(ref A, Math.Max(n, A.Length * 2)); if (n < Len) Array.Clear(A, n, Len - n); Len = n; }
    public Arr P(V v) { Push(v); return this; }
    public Arr All(V v) { var it = new It(v); while (it.Next(out var q)) Push(q); return this; }
    public override V Get(string k) => k == "length" ? Len : Shape.IsInt(k) ? At(int.Parse(k)) : base.Get(k);
    public override bool Has(string k) => k == "length" || (Shape.IsInt(k) ? int.Parse(k) < Len : base.Has(k)); public override bool HasOwn(string k) => Has(k);
    public override void Put(string k, V v) { if (k == "length") SetLen((int)R.Num(v)); else if (Shape.IsInt(k)) SetAt(int.Parse(k), v); else base.Put(k, v); }
    public override List<string> Keys() { var l = new List<string>(Len); for (int i = 0; i < Len; i++) l.Add(i.ToString()); l.AddRange(Sh.Keys); return l; }
    public override bool Del(string k) { if (Shape.IsInt(k)) { int i = int.Parse(k); if (i < Len) A[i] = default; return true; } return base.Del(k); }
    public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { if (s.Id != M.None && ArrM.Call(this, s.Id, n, a, b, c, d, x, out var r)) return r; return base.Invoke(s, n, a, b, c, d, x); }
}
/// Goes over anything that can be gone over.
public struct It {
    Arr a; int i; IEnumerator<V> e;
    public It(V v) { a = null; i = 0; e = null; switch (v.O) { case Arr r: a = r; break; case string s: e = Chars(s); break; case MapObj m: e = m.Pairs(); break; case SetObj t: e = t.Each(); break; default: R.Bad($"{R.S(v)} is not iterable"); break; } }
    static IEnumerator<V> Chars(string s) { for (int i = 0; i < s.Length; i++) { if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length) { yield return s.Substring(i, 2); i++; } else yield return s[i].ToString(); } }
    public bool Next(out V v) { if (a != null) { if (i < a.Len) { v = a.A[i++]; return true; } v = default; return false; } if (e.MoveNext()) { v = e.Current; return true; } v = default; return false; }
}
public class Ordered : Obj {
    protected readonly Dictionary<V, int> At = new(); protected readonly List<V> Ks = new(), Vs = new(); protected readonly List<bool> Live = new(); public int Count => At.Count;
    protected void Put_(V k, V v) { if (At.TryGetValue(k, out int i)) { Vs[i] = v; return; } At[k] = Ks.Count; Ks.Add(k); Vs.Add(v); Live.Add(true); }
    protected bool Cut(V k) { if (!At.Remove(k, out int i)) return false; Live[i] = false; Ks[i] = Vs[i] = default; if (Ks.Count > 64 && At.Count * 4 < Ks.Count && busy == 0) Pack(); return true; } protected int busy;
    void Pack() { int n = 0; for (int i = 0; i < Ks.Count; i++) if (Live[i]) { Ks[n] = Ks[i]; Vs[n] = Vs[i]; Live[n] = true; At[Ks[n]] = n; n++; } Ks.RemoveRange(n, Ks.Count - n); Vs.RemoveRange(n, Vs.Count - n); Live.RemoveRange(n, Live.Count - n); }
    protected void Wipe() { At.Clear(); if (busy == 0) { Ks.Clear(); Vs.Clear(); Live.Clear(); } else for (int i = 0; i < Live.Count; i++) Live[i] = false; }
    public override V Get(string k) => k == "size" ? At.Count : base.Get(k);
    protected IEnumerator<V> Run(int how) { busy++; try { for (int i = 0; i < Ks.Count; i++) if (Live[i]) yield return how == 0 ? Ks[i] : how == 1 ? Vs[i] : new Arr(new[] { Ks[i], Vs[i] }); } finally { busy--; } }
    /// The one that has been here the longest.
    public V Oldest() { for (int i = 0; i < Ks.Count; i++) if (Live[i]) return Ks[i]; return default; }
    protected Arr List(int how) { var r = new Arr(At.Count); for (int i = 0; i < Ks.Count; i++) if (Live[i]) r.Push(how == 0 ? Ks[i] : how == 1 ? Vs[i] : new Arr(new[] { Ks[i], Vs[i] })); return r; }
}
public sealed class MapObj : Ordered {
    public override string Kind => "Map"; public MapObj(V from = default) { if (!from.Nul) { var it = new It(from); while (it.Next(out var q)) Put_(R.Idx(q, 0), R.Idx(q, 1)); } } public IEnumerator<V> Pairs() => Run(2);
    public bool Try(V k, out V v) { if (At.TryGetValue(k, out int i)) { v = Vs[i]; return true; } v = default; return false; }
    public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { switch (s.Id) { case M._get: return Try(a, out var v) ? v : default; case M._set: Put_(a, b); return this; case M._has: return At.ContainsKey(a); case M._delete: return Cut(a); case M._clear: Wipe(); return default; case M._keys: return List(0); case M._values: return List(1); case M._entries: return List(2); case M._forEach: for (int i = 0; i < Ks.Count; i++) if (Live[i]) R.Inv(a, Vs[i], Ks[i], this); return default; } return base.Invoke(s, n, a, b, c, d, x); }
}
public sealed class SetObj : Ordered {
    public override string Kind => "Set"; public SetObj(V from = default) { if (!from.Nul) { var it = new It(from); while (it.Next(out var q)) Put_(q, q); } } public IEnumerator<V> Each() => Run(0);
    public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { switch (s.Id) { case M._has: return At.ContainsKey(a); case M._add: Put_(a, a); return this; case M._delete: return Cut(a); case M._clear: Wipe(); return default; case M._keys: case M._values: return List(0); case M._forEach: for (int i = 0; i < Ks.Count; i++) if (Live[i]) R.Inv(a, Ks[i], Ks[i], this); return default; } return base.Invoke(s, n, a, b, c, d, x); }
}
