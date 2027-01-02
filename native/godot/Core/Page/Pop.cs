// Pop.cs - the small battle window and the strip. There is one window: it changes its shape, and the page shows only the part that belongs in it.
using System; using System.Collections.Generic; using System.Linq; using System.Text.RegularExpressions;
namespace Lantern.Page;
public sealed class Pop : Target {
    /* what the real window does; set by the program */ public static Action<double, double> Small = (_, _) => { }; public static Action Full = () => { }; public static Action<bool, double, double> Strip = (_, _, _) => { }; public static Action Drag = () => { };
    public static Pop Now; readonly Elem body = new("div"), head = new("div"), root = new("div"); readonly Obj doc; bool closed; public Pop() { doc = new Obj().With("title", "").With("body", body).With("head", head).With("documentElement", root); }
    public override V Get(string k) => k switch { "document" => doc, "closed" => closed, "innerWidth" or "outerWidth" => Doc.W, "innerHeight" or "outerHeight" => Doc.H, _ => base.Get(k) };
    public override V Invoke(Site s, int n, V a, V b, V c, V d, V[] x) { switch (s.Name) { case "close": Close(); return default; case "resizeTo": Small(R.Num(a), R.Num(b)); return default; case "focus": return default; } return base.Invoke(s, n, a, b, c, d, x); }
    public static V Open(string features) { if (Now != null) Now.Close(); var p = Now = new Pop(); var w = Regex.Match(features, @"width=(\d+)"); var h = Regex.Match(features, @"height=(\d+)"); var top = Doc.The.Body; top.Append(p.body); top.Cls.Add("popwin"); top.Cls.Add("onewindow"); Small(w.Success ? double.Parse(w.Groups[1].Value) : 500, h.Success ? double.Parse(h.Groups[1].Value) : 580); return p; }
    /// Back to the whole game: by the button, by Escape, or by closing the small window.
    public void Close() { if (closed) return; closed = true; Now = null; Send(new Ev("pagehide")); body.Remove(); var top = Doc.The.Body; top.Cls.Cut("popwin"); top.Cls.Cut("onewindow"); Full(); }
    public static void Setup() { Look.Sheet("body.onewindow > *:not(.popwin):not(dialog) { display: none !important } body.onewindow > .popwin { display: block; position: fixed; inset: 0 } .fold > summary { display: flex; align-items: center } .fold > summary::before { content: ''; display: inline-block; margin-right: 10px; border-left: 9px solid currentColor; border-top: 6px solid #0000; border-bottom: 6px solid #0000 } .fold[open] > summary::before { rotate: 90deg }"); var W = R.World; V F(Func<V, V, V, V> f) => R.F((z, a, b, c, d, x) => f(a, b, c)); var was = W["open"]; W["open"] = F((u, n, f) => R.S(u) == "" ? Open(R.S(f)) : ((Fn)was.O).Call(default, u, n, f));
        var pc = (Obj)W["LanternPC"].O; pc.With("dock", F((o, _, _) => { var q = (Obj)o.O; if (R.T(q.Get("drag"))) Drag(); else Strip(R.T(q.Get("on")), R.Num(q.Get("h")), q.Get("wide").Nul ? 1 : R.Num(q.Get("wide"))); return default; })).With("popSize", F((w, h, _) => { Small(R.Num(w), R.Num(h)); return default; }));
        Doc.The?.Win.On("resize", F((e, _, _) => { Now?.Send(new Ev("resize")); return default; })); }
    public static bool Key(Ev e) { Now?.Send(e); return e.Prevented; }
}
