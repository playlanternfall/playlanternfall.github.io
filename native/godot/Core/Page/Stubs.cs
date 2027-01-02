// Stubs.cs - parts of the game that this program does in its own way.
namespace Lantern.Page;
public sealed class Mute : Obj { public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { var f = Get(s.Name); return f.O is Fn g ? g.Call(this, a, b, c, d, x) : default; } }
public static class Stubs {
    /// The running game, once it runs.
    public static Obj Game => R.World.TryGetValue("lanternGame", out var g) ? g.O as Obj : null;
    static V F(System.Func<V, V, V> f) => R.F((z, a, b, c, d, x) => f(a, b));
    sealed class DateObj : Obj { public override void Put(string k, V v) { if (k == "now" && v.O is Fn f) R.Now = () => R.Num(f.Call(default)); else base.Put(k, v); } }
    static void Define(Obj o, string k, Obj d) { if (d.Has("get") || d.Has("set")) o.Acc(k, d.Get("get").O as Fn, d.Get("set").O as Fn); else o.With(k, d.Get("value")); }
    public static void Setup() { var W = R.World; W["Date"] = new DateObj(); W["Math"] = new Obj(); W["Object"] = new Obj().With("defineProperties", F((a, b) => { var o = (Obj)a.O; var q = (Obj)b.O; foreach (var k in q.Keys()) Define(o, k, (Obj)q.Get(k).O); return a; })).With("defineProperty", R.F((z, a, b, c, d, x) => { Define((Obj)a.O, R.S(b), (Obj)c.O); return a; })).With("assign", R.F((z, a, b, c, d, x) => { R.Assign(a, b, c, d); if (x != null) R.Assign(a, x); return a; })); W["online/armour.js:shield"] = F((a, b) => a); W["online/armour.js:parseSafe"] = F((a, b) => { if (a.O is not string t || t.Length > 20000) return V.Null; try { return R.ParseJson(t); } catch { return V.Null; } }); foreach (var n in new[] { "core/audio.js:Chimes", "core/music.js:Music" }) { var k = new Fn((z, a, b, c, d, x) => default) { New = (_) => new Mute() }; k.With("prototype", new Obj()); W[n] = k; }
}
    }
