using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-FOREST-SIDE-1, the proof that OFF is bit for bit as before. For every seed it makes the land and the crash and takes one print (a 64 bit hash) of
    // every number of the layout, its pieces, fires and stamps, and of the cut land's height and snow share on a 1 m grid 700 m wide, plus the kept land's key.
    // The switch is reached by name, so this same file runs on the code from before the switch too: the two runs' SIDE lines must be the same text.
    // -executeMethod GE.Survival.CrashWatch.EditorTools.CwForestSide.RunAndQuit [-cwSeeds=1,2,3] [-crashForestSide: must give OTHER prints on the 12 km land, or the proof sees nothing]
    public static class CwForestSide
    {
        static ulong h; static void Add(uint v) { for (int i = 0; i < 4; i++) { h ^= (v >> (8 * i)) & 0xff; h *= 1099511628211UL; } }
        static void Add(float f) => Add(BitConverter.ToUInt32(BitConverter.GetBytes(f), 0));
        static void Text(string s) { if (s == null) { Add(7u); return; } foreach (char c in s) Add((uint)c); Add((uint)s.Length); }
        static readonly HashSet<string> added = new HashSet<string> { "FirstTry" }; // what the switch's own change adds to a layout: named here, never left out in silence
        static void Any(object o, int deep)
        {
            if (o == null) { Add(3u); return; } var t = o.GetType();
            if (o is float f) { Add(f); return; } if (o is double d) { Add(BitConverter.ToUInt32(BitConverter.GetBytes(d), 0)); Add(BitConverter.ToUInt32(BitConverter.GetBytes(d), 4)); return; }
            if (o is bool b) { Add(b ? 1u : 0u); return; } if (o is string s) { Text(s); return; } if (t.IsPrimitive || t.IsEnum) { Text(Convert.ToString(o, System.Globalization.CultureInfo.InvariantCulture)); return; }
            if (o is UnityEngine.Object u) { Text(u ? u.name : "none"); return; } if (o is Delegate || o is TerrainGen || o is CrashLane || t.Name == "WaterField" || deep > 5) return;
            if (o is IEnumerable e) { uint n = 0; foreach (var x in e) { Any(x, deep + 1); n++; } Add(n); return; }
            foreach (var fi in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) { if (added.Contains(fi.Name)) continue; Text(fi.Name); Any(fi.GetValue(o), deep + 1); }
        }
        const ulong Start = 14695981039346656037UL;
        public static void RunAndQuit()
        {
            int code = 0; try
            {
                var ids = new List<int>(); foreach (var a in Environment.GetCommandLineArgs()) if (a.StartsWith("-cwSeeds=")) foreach (var x in a.Substring(9).Split(',')) ids.Add(int.Parse(x)); if (ids.Count == 0) for (int i = 1; i <= 12; i++) ids.Add(i);
                CrashWatchRig.ForceOn = true; var keyOf = typeof(CrashLayout).GetMethod("KeyOf", BindingFlags.Static | BindingFlags.NonPublic); var first = typeof(CrashLayout).GetField("FirstTry");
                foreach (bool on in new[] { false, true })
                {
                    var t = CwLayerSheets.LandSet(on); t.shape.valley.deadForest = on; CrashLayout.ReadSheet(); h = Start; Text((string)keyOf.Invoke(null, null)); Debug.Log($"SIDE {(on ? "12K" : "TODAY")} key {h:x16}");
                    foreach (int id in ids)
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew(); var g = t.GameLand(id); if (t.bornSnowM > 0f) g.BornSnowM = t.bornSnowM; var site = CwLayerSheets.At(t, id); g.Stamps = new LandStamps();
                        var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)); if (l.Ok) CrashLayout.Dress(g, l);
                        h = Start; Any(l, 0); ulong lay = h; h = Start; foreach (var s in g.Stamps.List) Any(s, 0); ulong st = h;
                        h = Start; for (int j = -350; j <= 350; j++) for (int i = -350; i <= 350; i++) { Add(g.Height(site.x + i, site.z + j)); Add(g.Stamps.SnowShareAt(site.x + i, site.z + j)); } ulong land = h;
                        Debug.Log($"SIDE {(on ? "12K" : "TODAY")} seed {id:00} {(l.Ok ? "placed" : "REFUSED")} layout {lay:x16} stamps {g.Stamps.Count} {st:x16} land {land:x16} he wakes at ({l.Stand.x:R}, {l.Stand.y:R})");
                        string side = ""; if (on && first != null && g.Valley?.Forest != null) { var c0 = new Vector2(site.x, site.z); var ft = (Vector2)first.GetValue(l); float fb = CrashLayout.Bearing(g.Valley.Forest.Centre - c0); side = $"; the first try {(ft - c0).magnitude:0} m out, {Mathf.DeltaAngle(fb, CrashLayout.Bearing(ft - c0)):+0;-0;0} deg off the forest's middle; he wakes {Mathf.DeltaAngle(fb, CrashLayout.Bearing(l.Stand - c0)):+0;-0;0} deg off it"; }
                        Debug.Log($"SIDENOTE seed {id:00} {sw.Elapsed.TotalSeconds:0} s{side}");
                    }
                }
            }
            catch (Exception e) { code = 1; Debug.LogException(e); }
            Debug.Log($"SIDEDONE {code}"); EditorApplication.Exit(code);
        }
    }
}
