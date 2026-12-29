using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEditor;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1: where the seconds of a first start's river net go, per seed and per try. It calls ValleyNet's own steps in the constructor's order (no game code changed),
    // times each, and checks on -costCheck seeds that the land it made is the constructor's own.
    //   -executeMethod GE.Survival.Terrain.EditorTools.NetCost.RunAndQuit -costOut <file> -costSeeds 1,21,85,91 [-costCheck 85] | -costPair 1,21,85,91 -costToday 1,2
    public static class NetCost
    {
        const BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static object Call(ValleyNet v, string m, params object[] a) { try { return typeof(ValleyNet).GetMethod(m, B).Invoke(v, a); } catch (TargetInvocationException e) { throw e.InnerException; } }
        static ValleyNetSettings Today(int seed) => ValleyMap.NetSettingsOf(AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").shape.valley.netJson);
        public static void RunAndQuit()
        {
            int code = 0; string file = Arg("-costOut");
            void Say(string s) { UnityEngine.Debug.Log("NETCOST " + s); File.AppendAllText(file, s + "\n"); }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllText(file, ""); var check = new List<string>((Arg("-costCheck") ?? "").Split(','));
                var warm = new ValleyNet(1, Land12k.Net(1)); Say($"warm up: seed 1 once ({warm.BuildMs / 1000:0.0} s, the cutting jobs compiled in it; not counted below); other Unity programs {Process.GetProcessesByName("Unity").Length - 1} (its own workers among them)");
                // -costPair: each seed made by the plain search and by the list of spots, on the 12 km land and (-costToday) on today's: everything a start and a land hang on must be equal
                if (Arg("-costPair") != null)
                {
                    int all = 0, red = 0; var was = ValleyNet.PlainSearch;
                    foreach (var kind in new[] { "12 km", "today" }) foreach (var one in (Arg(kind == "today" ? "-costToday" : "-costPair") ?? "").Split(','))
                    {
                        if (one == "") continue; int seed = int.Parse(one); var got = new string[2]; var took = new double[2]; float at = 0f;
                        for (int k = 0; k < 2; k++) { ValleyNet.PlainSearch = k == 0; var s = kind == "today" ? Today(seed) : Land12k.Net(seed); var v = new ValleyNet(seed, s); took[k] = v.BuildMs / 1000; at = v.StartUneven; got[k] = $"net {v.Fingerprint()}, start {v.StartX:R} {v.StartZ:R} (found {v.HasStart}), used seed {v.UsedSeed}, try {v.Tries}, uneven {v.StartUneven:R}, no pocket {v.StartNoPocket}, front {s.startFrontTan:R}, levelled {s.startLevelM:R}, {v.Rivers.Count} rivers, {v.HomeFilledCells} filled, {v.HomeCheck}"; }
                        bool same = got[0] == got[1]; all++; if (!same) red++; Say($"{(same ? "PASS" : "FAIL")} {kind} seed {seed}: {(same ? "the same" : "DIFFERENT")}; plain {took[0]:0.0} s, now {took[1]:0.0} s; {got[1]}{(same ? "" : "\n     plain: " + got[0])}");
                    }
                    ValleyNet.PlainSearch = was; Say(red == 0 && all > 0 ? $"PASS {all} lands, all the same" : $"FAIL {red} of {all} differ"); EditorApplication.Exit(red == 0 && all > 0 ? 0 : 1); return;
                }
                foreach (var one in Arg("-costSeeds").Split(','))
                {
                    int seed = int.Parse(one); var s = Land12k.Net(seed); int tries = s.maxTries; float level = s.startLevelM; s.maxTries = 0; var v = new ValleyNet(seed, s); s.maxTries = tries; // the empty net; its tries are made below
                    double all = 0; string lines = ""; bool got = false; int used = 0, t = 1;
                    for (; t <= tries && !got; t++)
                    {
                        used = t == 1 ? seed : seed * 7919 + t * 104729; v.UsedSeed = used; v.Tries = t; var sw = Stopwatch.StartNew(); typeof(ValleyNet).GetField("spots", B).SetValue(v, null); Call(v, "Build", used); double build = sw.Elapsed.TotalSeconds, cut = v.ErodeMs / 1000;
                        // FindStart, step by step as ValleyNet has it
                        sw.Restart(); double look = 0, slow = 0, mend = 0; int looks = 0; string where = "no main junction";
                        var big = (bool[])Call(v, "BigLakes"); var water = v.Area; float rma = s.riverMinArea; var sea = (bool[])typeof(ValleyNet).GetField("sea", B).GetValue(v); int n = v.N;
                        Func<int, bool> lake = i => big[i], river = i => water[i] >= rma, none = i => false, isSea = i => sea[i];
                        var dLake = Call(v, "Chamfer", lake, null); var dRiver = Call(v, "Chamfer", river, null); var js = new List<int>(); foreach (var j in v.Junctions) if (j.Major) js.Add((int)Call(v, "Ci", j.Z) * n + (int)Call(v, "Ci", j.X));
                        double maps = 0;
                        if (js.Count > 0)
                        {
                            var dJunc = Call(v, "Chamfer", none, js); var dSea = sea != null ? Call(v, "Chamfer", isSea, null) : null; maps = sw.Elapsed.TotalSeconds; float front0 = s.startFrontTan, level0 = s.startLevelM;
                            bool At(float inl) { var q = Stopwatch.StartNew(); bool ok = (bool)Call(v, "FindStartAt", inl, dSea, big, dLake, dRiver, dJunc); double d = q.Elapsed.TotalSeconds; look += d; looks++; slow = Math.Max(slow, d); return ok; }
                            for (float inl = sea != null ? s.startInlandM : 0f; ; inl = (float)(inl - 250f))
                            {
                                float ff = s.startFlatM; got = At(inl); for (float q = (float)(ff + 2f); !got && q <= s.startLevelM; q = (float)(q + 2f)) { s.startFlatM = q; got = At(inl); }
                                v.StartUneven = s.startFlatM; s.startFlatM = ff; where = $"at {inl:0} m from the shore, uneven by {v.StartUneven:0} m, front {s.startFrontTan:0.0}, levelled up to {s.startLevelM:0} m";
                                if (got) { if (v.StartUneven > ff) { var q = Stopwatch.StartNew(); Call(v, s.mend ? "LevelMended" : "LevelStart"); mend = q.Elapsed.TotalSeconds; } break; }
                                if (!(sea == null || inl <= s.startEdgeM)) continue;
                                if (s.startFrontTan > 0f && s.startFrontTan < 0.89f) { s.startFrontTan = Math.Min(0.9f, (float)(s.startFrontTan + 0.2f)); inl = (float)(s.startInlandM + 250f); continue; }
                                if (s.startRefuse && s.startSeesPocket > 0f) { if (s.startLevelM >= (float)(level0 + 8f)) break; s.startLevelM = (float)(s.startLevelM + 8f); s.startFrontTan = front0; inl = (float)(s.startInlandM + 250f); continue; }
                                if (s.startSeesPocket > 0f && s.startFrontTan > 0f) { v.StartNoPocket = true; s.startSeesPocket = 0f; s.startFrontTan = front0; inl = (float)(s.startInlandM + 250f); continue; }
                                break;
                            }
                        }
                        double sum = build + maps + look + mend; all += sum;
                        lines += $"\n  try {t} (seed {used}): {(got ? "a start found" : "NO start")}, {sum:0.0} s = making the land {build:0.0} (cutting {cut:0.0}) + distance maps {maps:0.0} + {looks} searches {look:0.0} (the slowest {slow:0.0}) + levelling the start {mend:0.0}; last search {where}; ground filled in {v.HomeFilledCells} cells, river leaks {v.Leaks}";
                    }
                    Say($"seed {seed}: {(got ? "a start" : "NO START")} after {t - 1} of {tries} tries, {all:0.0} s in all; levelling allowed {level:0} m at first, {s.startLevelM:0} m at the end{lines}");
                    if (check.Contains(one)) { var w = new ValleyNet(seed, Land12k.Net(seed)); bool same = w.Fingerprint() == v.Fingerprint() && w.StartX == v.StartX && w.StartZ == v.StartZ && w.Tries == t - 1; if (!same) code = 1; Say($"{(same ? "PASS" : "FAIL")} seed {seed}: this probe's land is the game's own (tries {w.Tries}, {w.BuildMs / 1000:0.0} s made in one go)"); }
                }
            }
            catch (Exception e) { code = 1; Say("FAIL " + e); }
            EditorApplication.Exit(code);
        }
    }
}
