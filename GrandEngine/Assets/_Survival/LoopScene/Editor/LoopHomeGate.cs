using System.Collections.Generic;
using System.IO;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // HOME-A gate (Lead 12-17): the home rule alone, on the Loop land, seeds 1-8 by default (-homeSeeds 1,2,...). Per seed: a home found
    // on the asked seed, the game spawn = the page dot (the net's start), the nearest water and the home's height over it, the flat
    // 60 m circle (height range and steepest slope). Lines start "HOMEGATE".
    public static class LoopHomeGate
    {
        const float FlatR = 60f, Step = 2f, WaterSearchM = 400f, Bank = 14f;

        public static void RunAndQuit()
        {
            int fails = 0; var lines = new List<string>();
            try
            {
                var seeds = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
                var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-homeSeeds");
                if (ai >= 0 && ai + 1 < args.Length) { seeds.Clear(); foreach (var s in args[ai + 1].Split(',')) seeds.Add(int.Parse(s)); }
                var t = LoopSceneTools.Land();
                foreach (int seed in seeds)
                {
                    var g = new TerrainGen(seed, t.shape); var v = g.Valley;
                    if (v == null) { Log(ref fails, lines, false, $"seed {seed}: the land is not the valley"); continue; }
                    var net = v.Net;
                    Log(ref fails, lines, net != null && net.HasStart && net.UsedSeed == seed, $"seed {seed}: a home found on the asked seed (used {net?.UsedSeed}, tries {net?.Tries})");
                    var dot = net != null ? new Vector2(net.StartX, net.StartZ) : Vector2.zero;
                    Log(ref fails, lines, (v.SpawnM - dot).magnitude < 0.01f, $"seed {seed}: game spawn = page dot ({v.SpawnM.x:0.0},{v.SpawnM.y:0.0} vs {dot.x:0.0},{dot.y:0.0})");

                    // the nearest wet ground (water over the ground) within 400 m
                    float h0 = g.Height(0f, 0f), best = float.MaxValue, lvl = 0f; Vector2 wp = Vector2.zero;
                    int n = Mathf.RoundToInt(WaterSearchM / Step);
                    for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
                    {
                        float x = i * Step, z = j * Step, d = x * x + z * z; if (d >= best || d > WaterSearchM * WaterSearchM) continue;
                        float wl = g.WaterLevel(x, z); if (wl > g.Height(x, z) + 0.05f) { best = d; lvl = wl; wp = new Vector2(x, z); }
                    }
                    bool wet = best < float.MaxValue; float dist = wet ? Mathf.Sqrt(best) : -1f;
                    Log(ref fails, lines, wet, $"seed {seed}: nearest water {dist:0} m ({(wet ? v.Sub(wp.x, wp.y).ToString() : "none within 400 m")})");
                    Log(ref fails, lines, wet && h0 - lvl >= 1.5f, $"seed {seed}: home {h0 - lvl:0.00} m over that water (needs 1.5)");

                    // the flat circle: height range and the steepest 2 m slope inside 60 m, on dry ground clear of the water's bank (14 m; the page
                    // rule skips water cells too); the share that is water or bank told
                    int m = Mathf.RoundToInt(FlatR / Step), w2 = Mathf.RoundToInt(Bank / Step), side = 2 * (m + w2) + 1; var wetG = new bool[side * side];
                    for (int j = -m - w2; j <= m + w2; j++) for (int i = -m - w2; i <= m + w2; i++) { float x = i * Step, z = j * Step; wetG[(j + m + w2) * side + i + m + w2] = g.WaterLevel(x, z) > g.Height(x, z) + 0.05f; }
                    float lo = float.MaxValue, hi = float.MinValue, steep = 0f; int wetIn = 0, bankIn = 0, all = 0;
                    for (int j = -m; j <= m; j++) for (int i = -m; i <= m; i++)
                    {
                        float x = i * Step, z = j * Step; if (x * x + z * z > FlatR * FlatR) continue; all++;
                        if (wetG[(j + m + w2) * side + i + m + w2]) { wetIn++; continue; }
                        bool nearW = false; for (int b = -w2; b <= w2 && !nearW; b++) for (int a = -w2; a <= w2; a++) if (a * a + b * b <= w2 * w2 && wetG[(j + b + m + w2) * side + i + a + m + w2]) { nearW = true; break; }
                        if (nearW) { bankIn++; continue; }
                        float h = g.Height(x, z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h);
                        float sx = (g.Height(x + 1f, z) - g.Height(x - 1f, z)) / 2f, sz = (g.Height(x, z + 1f) - g.Height(x, z - 1f)) / 2f;
                        steep = Mathf.Max(steep, Mathf.Atan(Mathf.Sqrt(sx * sx + sz * sz)) * Mathf.Rad2Deg);
                    }
                    Log(ref fails, lines, hi - lo <= 5.5f, $"seed {seed}: flat circle {FlatR:0} m, dry ground past the bank: height range {hi - lo:0.0} m (page rule 5), steepest {steep:0} deg; water {100f * wetIn / all:0}%, bank {100f * bankIn / all:0}% of the circle");
                }
            }
            catch (System.Exception e) { fails++; lines.Add("HOMEGATE FAIL exception " + e); }
            lines.Add($"HOMEGATE {(fails == 0 ? "PASS" : $"FAIL ({fails})")}");
            foreach (var l in lines) Debug.Log(l);
            Directory.CreateDirectory("../reports/loopscene"); File.WriteAllLines("../reports/loopscene/home_gate.txt", lines);
            EditorApplication.Exit(fails == 0 ? 0 : 1);
        }

        static void Log(ref int fails, List<string> lines, bool ok, string s) { if (!ok) fails++; lines.Add($"HOMEGATE {(ok ? "ok  " : "FAIL")} {s}"); }
    }
}
