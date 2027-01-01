using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // RIGHT-START-1, numbers for a rule proposal, nothing built: where the crash lies on many seeds with land.start_low on, for a few values of the crash's own forest limit (CrashLayout.ForestShareLeast, 0.5 in the game;
    // set here for the count only and put back). For each: placed or refused, how far from the start place, the forest's share where he wakes, how uneven, the water near him, and how much of the forest round him he can walk to dry.
    // -executeMethod GE.Survival.Place.EditorTools.StartCount.RunAndQuit -scOut <file> [-scSeeds 1-50] [-scShares 0.5,0.8,0.99] [-scOld 1 = today's start too, at the first share]
    public static class StartCount
    {
        const float Cell = 4f, Round = 300f, SteepRise = 0.84f; // the walk test's own limits: dry, no steeper than 40 degrees
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        // the dry walk from him over 4 m cells: of the full forest's cells within Round, the share he reaches; the shortest walk to full forest at least 60 m from him (-1 = none); water's share within 100 m and the nearest water
        static void Walk(TerrainGen g, Vector2 me, out float reached, out float shortest, out float wet100, out float wetNear)
        {
            int h = Mathf.CeilToInt(Round / Cell), W = 2 * h + 1; var y = new float[W * W]; var wet = new bool[W * W]; var full = new bool[W * W]; var far = new float[W * W]; int n100 = 0, w100 = 0; wetNear = -1f;
            for (int i = 0; i < W * W; i++)
            {
                var d = new Vector2(i % W - h, i / W - h) * Cell; far[i] = d.magnitude; if (far[i] > Round) continue; var q = me + d; y[i] = g.Height(q.x, q.y); wet[i] = g.WaterLevel(q.x, q.y) > y[i]; full[i] = !wet[i] && g.Valley.Forest.Share(q.x, q.y) > 0.99f;
                if (far[i] <= 100f) { n100++; if (wet[i]) w100++; } if (wet[i] && (wetNear < 0f || far[i] < wetNear)) wetNear = far[i];
            }
            wet100 = 100f * w100 / n100; var cost = new float[W * W]; for (int i = 0; i < cost.Length; i++) cost[i] = float.MaxValue; int s0 = h * W + h; cost[s0] = 0f; var open = new SortedSet<(float c, int i)> { (0f, s0) };
            while (open.Count > 0)
            {
                var t = open.Min; open.Remove(t); int cx = t.i % W, cz = t.i / W;
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                {
                    if ((dx == 0 && dz == 0) || cx + dx < 0 || cz + dz < 0 || cx + dx >= W || cz + dz >= W) continue; int m = (cz + dz) * W + cx + dx; if (far[m] > Round || wet[m]) continue;
                    float run = Cell * Mathf.Sqrt(dx * dx + dz * dz); if (Mathf.Abs(y[m] - y[t.i]) > run * SteepRise) continue; float c = t.c + run; if (c >= cost[m]) continue; if (cost[m] < float.MaxValue) open.Remove((cost[m], m)); cost[m] = c; open.Add((c, m));
                }
            }
            int all = 0, got = 0; shortest = -1f; for (int i = 0; i < cost.Length; i++) { if (far[i] > Round || !full[i]) continue; all++; if (cost[i] == float.MaxValue) continue; got++; if (far[i] >= 60f && (shortest < 0f || cost[i] < shortest)) shortest = cost[i]; }
            reached = all == 0 ? 0f : 100f * got / all;
        }
        // today's start alone, every bit of the crash the search makes and of the ground it cuts: two commits' files must be the same. -executeMethod ...StartCount.OffAndQuit -scOut <file> -scList 1,2,4,7,19
        public static void OffAndQuit()
        {
            int code = 0; var o = new List<string>(); bool on0 = LandGeo.On, low0 = LandGeo.StartLow; try
            {
                LandGeo.On = true; LandGeo.StartLow = false; foreach (int seed in Arg("-scList").Split(',').Select(int.Parse))
                {
                    CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(true); t.shape.valley.deadForest = true; var g = t.GameLand(seed); var site = CwLayerSheets.At(t, seed); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)); if (l.Ok) CrashLayout.Dress(g, l);
                    ulong h = 1469598103934665603UL; int n = 0; void Mix(float v) { h ^= (uint)System.BitConverter.SingleToInt32Bits(v); h *= 1099511628211UL; n++; } void Mix2(Vector2 v) { Mix(v.x); Mix(v.y); }
                    Mix2(l.Stand); Mix2(l.OpenEdge); Mix2(l.Pile); Mix2(l.HullFire); Mix(l.SlideDeg); Mix(l.RoughM); foreach (var p in l.Puts) { Mix2(p.At); Mix(p.Sink); for (int e = 0; e < 4; e++) Mix2(p.Corner(e)); } foreach (var f in l.Fires) Mix2(f.At);
                    for (float z = -200f; z <= 200f; z++) for (float x = -200f; x <= 200f; x++) Mix(g.Height(l.Stand.x + x, l.Stand.y + z)); if (g.Stamps.SShare != null) foreach (float v in g.Stamps.SShare) Mix(v);
                    string s = $"OFF seed {seed}: placed {l.Ok}, {n} numbers {h:x16}; {l.Describe()}".Replace("\r", " ").Replace("\n", " "); o.Add(s); Debug.Log("STARTCOUNT " + s);
                }
            }
            catch (System.Exception e) { code = 3; o.Add("exception " + e); Debug.Log("STARTCOUNT exception " + e); }
            finally { LandGeo.On = on0; LandGeo.StartLow = low0; File.WriteAllLines(Arg("-scOut"), o); EditorApplication.Exit(code); }
        }
        public static void RunAndQuit()
        {
            int code = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("STARTCOUNT " + s); } bool on0 = LandGeo.On, low0 = LandGeo.StartLow; float share0 = CrashLayout.ForestShareLeast;
            try
            {
                var word = (Arg("-scSeeds") ?? "1-50").Split('-'); int from = int.Parse(word[0]), to = int.Parse(word[word.Length - 1]); var inv = System.Globalization.CultureInfo.InvariantCulture; var shares = (Arg("-scShares") ?? "0.5,0.8,0.99").Split(',').Select(x => float.Parse(x, inv)).ToArray(); bool old = Arg("-scOld") == "1";
                LandGeo.On = true; Say("start,limit,seed,placed,from_start_m,share,uneven_m,water_within_100m_pct,nearest_water_m,full_forest_within_300m_reached_dry_pct,shortest_dry_walk_to_full_forest_60m_off_m,search_s");
                foreach (bool low in old ? new[] { false, true } : new[] { true }) for (int seed = from; seed <= to; seed++)
                {
                    LandGeo.StartLow = low; CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(true); t.shape.valley.deadForest = true; var g = t.GameLand(seed); var site = CwLayerSheets.At(t, seed); float wind = CrashLayout.WindTowardDeg(g, site);
                    foreach (float share in low ? shares : new[] { shares[0] })
                    {
                        CrashFullForest.LeftOut = share > 0f; /* 0 = the game's own rule */ CrashLayout.ForestShareLeast = share > 0f ? share : share0; g.Stamps = new LandStamps(); var sw = System.Diagnostics.Stopwatch.StartNew(); var l = CrashLayout.Make(g, site, wind); double sec = sw.Elapsed.TotalSeconds; var me = l.Stand; string k = $"{(low ? "new" : "today")},{share.ToString(inv)},{seed},";
                        if (!l.Ok) { Say(k + $"NO,,,,,,,,{sec.ToString("0.0", inv)}"); continue; }
                        Walk(g, me, out float reached, out float shortest, out float wet100, out float wetNear);
                        Say(k + string.Join(",", new[] { "yes", (me - new Vector2(site.x, site.z)).magnitude.ToString("0", inv), g.Valley.Forest.Share(me.x, me.y).ToString("0.00", inv), l.RoughM.ToString("0.0", inv), wet100.ToString("0.0", inv), wetNear.ToString("0", inv), reached.ToString("0", inv), shortest.ToString("0", inv), sec.ToString("0.0", inv) }));
                    }
                }
            }
            catch (System.Exception e) { code = 3; Say("exception " + e); }
            finally { CrashFullForest.LeftOut = false; CrashLayout.ForestShareLeast = share0; LandGeo.On = on0; LandGeo.StartLow = low0; File.WriteAllLines(Arg("-scOut"), o); EditorApplication.Exit(code); }
        }
    }
}
