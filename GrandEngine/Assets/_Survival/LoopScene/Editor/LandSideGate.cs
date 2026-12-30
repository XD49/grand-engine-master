using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // The wind's bearing at the start (Terrain/LandSide, Lead 29 Dec). Today's land, seeds 1 to 12: not one bearing moves, in the camp nor in the crash.
    // The 12 km land, seeds 1 to 40: the camp and the crash agree, and no one bearing takes the seeds.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.LandSideGate.WriteAndQuit -sideOut <file>                  (the code before the crash's edit: the reference)
    //   -executeMethod GE.Survival.LoopScene.EditorTools.LandSideGate.CheckAndQuit -sideRef <file> -sideOut <file>
    public static class LandSideGate
    {
        const int TodaySeeds = 12, BigSeeds = 40, MostPerBearing = 6;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static float Toward(int b, int nb) => Mathf.Repeat(b * 360f / nb + 180f, 360f);
        // the pick as it stood before LandSide, word for word: what "before" means
        static int Old(float[] reach) { int nb = reach.Length, best = 0; float bs = -1f; for (int b = 0; b < nb; b++) { float s = reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; if (s > bs) { bs = s; best = b; } } return best; }
        // the crash's own answer, from its own code (this folder does not know its assembly)
        static float Crash(TerrainGen g, Vector3 site, CampSettings c) => (float)System.Type.GetType("GE.Survival.CrashWatch.CrashLayout, GE.Survival.CrashWatch", true).GetMethod("WindTowardDeg").Invoke(null, new object[] { g, site, c.bearings, c.landLookM, c.landSteepDeg });
        static CampSettings Camp() => AssetDatabase.FindAssets("t:CampSettings").Select(q => AssetDatabase.LoadAssetAtPath<CampSettings>(AssetDatabase.GUIDToAssetPath(q))).Single();
        static TerrainGen Land(bool big, int seed, out Vector3 site)
        {
            var t = Object.Instantiate(AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset")); t.shape.valley.land12k = big; var p = t.StartPlaceM(seed); site = new Vector3(p.x, 0f, p.y); return t.GameLand(seed);
        }
        public static void WriteAndQuit()
        {
            int code = 0; var o = new List<string>();
            try { var c = Camp(); for (int s = 1; s <= TodaySeeds; s++) { var g = Land(false, s, out var site); o.Add($"today seed {s}: the camp's wind blows toward {Toward(Old(CampRig.LandReach(g, site, c)), Mathf.Max(8, c.bearings)):R}, the crash's toward {Crash(g, site, c):R}"); } }
            catch (System.Exception e) { o.Add("FAIL " + e); code = 3; }
            foreach (var l in o) Debug.Log("SIDEG " + l); File.WriteAllLines(Arg("-sideOut"), o); EditorApplication.Exit(code);
        }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("SIDEG " + s); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            try
            {
                var c = Camp(); int nb = Mathf.Max(8, c.bearings); var want = File.ReadAllLines(Arg("-sideRef")).Where(l => l.StartsWith("today seed")).ToArray(); Check(want.Length == TodaySeeds, $"the reference holds {want.Length} lands");
                for (int s = 1; s <= TodaySeeds; s++)
                {
                    var g = Land(false, s, out var site); string now = $"today seed {s}: the camp's wind blows toward {Toward(LandSide.Best(g, CampRig.LandReach(g, site, c)), nb):R}, the crash's toward {Crash(g, site, c):R}";
                    Check(s <= want.Length && now == want[s - 1], now + (s <= want.Length && now == want[s - 1] ? ", as before" : "; before: " + (s <= want.Length ? want[s - 1] : "none")));
                }
                var was = new Dictionary<float, int>(); var isNow = new Dictionary<float, int>(); int apart = 0, tiedN = 0, first = 0;
                for (int s = 1; s <= BigSeeds; s++)
                {
                    var g = Land(true, s, out var site); var reach = CampRig.LandReach(g, site, c); int tied = LandSide.Tied(reach); float old = Toward(Old(reach), nb), camp = Toward(LandSide.Best(g, reach), nb), crash = Crash(g, site, c), reg = g.Valley.RegionalWindDeg;
                    was[old] = was.TryGetValue(old, out int w0) ? w0 + 1 : 1; isNow[camp] = isNow.TryGetValue(camp, out int n0) ? n0 + 1 : 1; if (tied > 1) tiedN++; bool same = Mathf.Abs(Mathf.DeltaAngle(camp, crash)) < 0.01f; if (!same) apart++;
                    float far = Mathf.Abs(Mathf.DeltaAngle(camp, reg)); if (tied == nb && far > 180f / nb + 0.01f) first++;
                    Say($"  12 km seed {s}: {tied} of {nb} bearings tied; the regional wind toward {reg:0}; before {old:0}, now the camp {camp:0} ({far:0} off it), the crash {crash:0}{(same ? "" : " APART")}");
                }
                string Shares(Dictionary<float, int> d) => string.Join(", ", d.OrderByDescending(q => q.Value).ThenBy(q => q.Key).Select(q => $"{q.Key:0} deg {q.Value}"));
                Say($"  before, seeds per bearing of {BigSeeds}: {Shares(was)}"); Say($"  now, seeds per bearing of {BigSeeds}: {Shares(isNow)}"); Say($"  {tiedN} of {BigSeeds} seeds have a tie for the pick to settle");
                Check(isNow.Values.Max() <= MostPerBearing, $"12 km: the bearing with the most seeds has {isNow.Values.Max()} of {BigSeeds} (before {was.Values.Max()}), {isNow.Count} bearings used (before {was.Count})");
                Check(first == 0, $"12 km: with every bearing tied the pick is the nearest to the regional wind ({first} are not)"); Check(apart == 0, $"12 km: the camp and the crash read one wind ({apart} of {BigSeeds} apart)");
            }
            catch (System.Exception e) { bad++; Say("FAIL " + e); }
            Say(bad == 0 ? "GATE PASS" : $"GATE FAIL {bad}"); var p = Arg("-sideOut"); if (p != null) File.WriteAllLines(p, o); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
