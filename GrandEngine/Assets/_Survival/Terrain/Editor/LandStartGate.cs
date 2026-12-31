using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // RIGHT-START-1: where he starts on each seed with land.start_low off and on, from the game's own land: how high over home, the cliffs round it, the mountain's peak and whether the ground hides it,
    // and where the Watcher's seat comes to lie by the crash rig's own walk from the peak (CrashWatchRig.Seat, its numbers 4000 m, 1000 m, 0.965 written here again).
    // -executeMethod ...LandStartGate.CheckAndQuit -lsOut <file> [-lsSeeds 1,2,4,7,19]. The OFF lines hold every fact's bits: two commits' files must be the same there.
    public static class LandStartGate
    {
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static ulong Mix(ulong h, float v) { h ^= (uint)BitConverter.SingleToInt32Bits(v); return h * 1099511628211UL; }
        // another check run on the land with the new start, that check untouched: -executeMethod ...LandStartGate.LowThen -lsThen GE.Survival.Place.EditorTools.PlaceCheck.RunAndQuit [its own arguments]
        public static void LowThen()
        {
            string want = Arg("-lsThen"); int dot = want == null ? -1 : want.LastIndexOf('.'); System.Reflection.MethodInfo m = null;
            if (dot > 0) foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType(want.Substring(0, dot)); if (t != null) m = t.GetMethod(want.Substring(dot + 1), System.Type.EmptyTypes); if (m != null) break; }
            if (m == null) { Debug.Log($"LANDSTART FAIL no check named {want}"); EditorApplication.Exit(4); return; }
            LandGeo.On = true; Low(true); Debug.Log($"LANDSTART {want} runs on row {LandGeo.FactsRow}"); m.Invoke(null, null);
        }
        static void Low(bool on) { var f = typeof(LandGeo).GetField("StartLow"); if (f != null) f.SetValue(null, on); else if (on) throw new Exception("this build has no land.start_low"); }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new StringBuilder(); void Say(string s) { o.AppendLine(s); Debug.Log("LANDSTART " + s); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            bool on0 = LandGeo.On; try
            {
                LandGeo.On = true; var set = Land12kGate.Copy(); set.shape.valley.land12k = set.shape.valley.deadForest = true; bool has = typeof(LandGeo).GetField("StartLow") != null;
                foreach (int s in (Arg("-lsSeeds") ?? "1,2,4,7,19").Split(',').Select(int.Parse)) foreach (bool on in has ? new[] { false, true } : new[] { false })
                {
                    Low(on); var g = set.GameLand(s); var geo = g.Valley.Geo; var a = geo.Start; float y0 = g.Height(a.x, a.y), home = g.Height(0f, 0f); string w = $"{(on ? "ON " : "OFF")} seed {s}: "; Check(geo.Fault == "" && geo.StartCell >= 0, w + "a start is found: " + geo.Summary().Split(new[] { ", unpacked", ", made" }, StringSplitOptions.None)[0].Split(" (")[0]);
                    ulong h = 1469598103934665603UL; for (int z = -290; z <= 290; z++) for (int x = -290; x <= 290; x++) h = Mix(h, g.Height(x * 20.3f, z * 20.3f)); ulong t = 1469598103934665603UL; int trees = 0; foreach (var q in g.Valley.Forest.Near(a.x, a.y, 600f)) { trees++; t = Mix(Mix(Mix(t, q.Pos.x), q.Pos.y), q.HeightM); }
                    Say(w + $"bits: map {geo.Fingerprint():x16}, tiers {geo.Tiers.Fingerprint():x16}, heights of the whole land {h:x16}, {trees} trees within 600 m {t:x16}, start {BitConverter.SingleToInt32Bits(a.x):x8} {BitConverter.SingleToInt32Bits(a.y):x8}, the land's wind blows toward {g.Valley.RegionalWindDeg:0.0}, the map's comes from {geo.WindFromDeg:0.0}");
                    // cliffs: the ground over 10 m steeper than 45 degrees
                    int n = 0, cl = 0; float near = float.MaxValue, lo = float.MaxValue, hi = float.MinValue; for (float z = -500f; z <= 500f; z += 10f) for (float x = -500f; x <= 500f; x += 10f) { float d = Mathf.Sqrt(x * x + z * z); if (d > 500f) continue; float px = a.x + x, pz = a.y + z, gx = (g.Height(px + 5f, pz) - g.Height(px - 5f, pz)) / 10f, gz = (g.Height(px, pz + 5f) - g.Height(px, pz - 5f)) / 10f, y = g.Height(px, pz); n++; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); if (gx * gx + gz * gz > 1f) { cl++; near = Mathf.Min(near, d); } }
                    Say(w + $"start ({a.x:0}, {a.y:0}), {y0 - home:0.0} m over home, {a.magnitude:0} m from home; within 500 m: {100f * cl / n:0.0} % steeper than 45 deg, the nearest {(cl == 0 ? "none" : $"{near:0} m")}, ground from {lo - y0:0} to {hi - y0:+0} m against the start");
                    // the peak as the crash rig finds it, from the start (the real one looks from where he wakes, 100 to 150 m off)
                    float best = float.MinValue; Vector2 p = a; for (float z = -4000f; z <= 4000f; z += 32f) for (float x = -4000f; x <= 4000f; x += 32f) { float d = Mathf.Sqrt(x * x + z * z); if (d > 4000f || d < 500f) continue; float y = g.Height(a.x + x, a.y + z); if (y > best) { best = y; p = new Vector2(a.x + x, a.y + z); } }
                    { var c = p; for (float z = -32f; z <= 32f; z += 8f) for (float x = -32f; x <= 32f; x += 8f) { float y = g.Height(c.x + x, c.y + z); if (y > best) { best = y; p = new Vector2(c.x + x, c.y + z); } } }
                    var tw = geo.Place(geo.Tiers.Tower); float D = (p - a).magnitude, eye = y0 + 1.6f, top = (best - eye) / D, ridge = float.MinValue, at = 0f; var dir = (p - a) / D; for (float d = 10f; d < D - 30f; d += 5f) { var q = a + dir * d; float k = (g.Height(q.x, q.y) - eye) / d; if (k > ridge) { ridge = k; at = d; } }
                    float foot = float.MinValue; for (float d = 10f; d < D * 0.5f; d += 5f) { var q = a + dir * d; foot = Mathf.Max(foot, (g.Height(q.x, q.y) - eye) / d); }
                    Say(w + $"peak ({p.x:0}, {p.y:0}), {best - y0:0} m over the start, {D:0} m away, {Mathf.Atan(top) * Mathf.Rad2Deg:0.0} deg up; the land's own highest cell ({tw.x:0}, {tw.y:0}) is {(tw - p).magnitude:0} m from it; the ground {(ridge >= top ? $"HIDES the peak, at {at:0} m" : "leaves the peak open")}; over the near half's ground {(best - eye - foot * D):0} m of the mountain stand clear (trees and fog not counted)");
                    float want = 965f, got = 0f, reach = Mathf.Min(D - 300f, 900f), out_ = 0f; for (float d = 0f; d <= reach; d += 8f) { var q = p - dir * d; float drop = best - g.Height(q.x, q.y); if (drop > got) { got = drop; out_ = d; } if (drop >= want) break; }
                    Say(w + $"the giant's seat by the rig's walk: {out_:0} m out from the peak toward him, {got:0} m under it (wanted {want:0}); its head top {1000f - got:+0;-0} m against the peak");
                }
            }
            catch (Exception e) { Check(false, "exception " + e); }
            finally { try { Low(false); } catch (Exception) { } LandGeo.On = on0; Say(bad == 0 ? "GATE PASS" : $"GATE FAIL: {bad}"); File.WriteAllText(Arg("-lsOut"), o.ToString()); EditorApplication.Exit(bad == 0 ? 0 : 1); }
        }
    }
}
