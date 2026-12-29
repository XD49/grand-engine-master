using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1 stage 6's gate: the four tiers on the 12 km land, seeds 1 to 8 and the four worst crash rings (DeadForestGate.Hard), nothing played. The land is the game's own (it levels hollows after the net is made). The checks read the finished map, they do not ask the rule.
    //   -executeMethod GE.Survival.Terrain.EditorTools.LandTiersGate.CheckAndQuit -tiersOut <file>
    public static class LandTiersGate
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("TIERG " + s); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            try
            {
                var asset = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"); var off = Object.Instantiate(asset); off.shape.valley.land12k = false; Check(off.GameLand(1).Valley.Tiers == null, "today's land has no tiers");
                foreach (int seed in Enumerable.Range(1, 8).Concat(DeadForestGate.Hard))
                {
                    int bad0 = bad; string w = $"seed {seed}: "; var s = Object.Instantiate(asset); s.shape.valley.land12k = true; var v = s.GameLand(seed).Valley; var net = v.Net; var t = v.Tiers; int N = net.N; float ha = net.Cell * net.Cell / 1e4f; var km = new float[5]; var foot = new float[5];
                    int near = 0, low = 0, topLow = 0; float far = LandTiers.BeltM * 100f;
                    for (int i = 0; i < N * N; i++)
                    {
                        int k = t.TierOf(i); km[k] += ha / 100f; if (t.WayOf(i) == 1) foot[k] += ha / 100f; if (k < 2) continue; float up = net.H[i] - net.H[t.Home]; bool crown = k == 4 && Mathf.Abs(i % N - t.Tower % N) * net.Cell <= LandTiers.TopWithinM && Mathf.Abs(i / N - t.Tower / N) * net.Cell <= LandTiers.TopWithinM;
                        if (up < LandTiers.UpM[k - 2]) low++; if (!crown && t.WayOf(i) != 0 && t.WalkCmOf(i) < LandTiers.WalkM[k - 2] * 100f - far) near++; if (crown && up < LandTiers.UpM[2]) topLow++;
                    }
                    Say($"  {w}km2 of tier 1 to 4: {km[1]:0.0}, {km[2]:0.0}, {km[3]:0.0}, {km[4]:0.0}; on foot {foot[1]:0.0}, {foot[2]:0.0}, {foot[3]:0.0}, {foot[4]:0.0}; made in {t.BuildMs:0} ms; fingerprint {t.Fingerprint():x}");
                    Check(km[1] > 10f && km[2] > 10f && km[3] > 10f && km[4] > 10f, w + "all four tiers, each over 10 km2"); Check(foot[2] > 1f && foot[3] > 1f && foot[4] > 1f, w + "each has over 1 km2 he can reach on foot");
                    Check(low == 0 && topLow == 0, w + $"{low} cells of tier 2 to 4 lie too low"); Check(near == 0, w + $"{near} cells lie nearer than the walk line less {LandTiers.BeltM} m (the tower's own ground left out)");
                    Check(t.Tier(0f, 0f) == 1 && t.Walk(0f, 0f) == 0f, w + "home is tier 1, walk 0"); float up0 = net.H[t.Tower] - net.H[t.Home]; Check(up0 > 1000f && t.WayOf(t.Tower) != 0, w + $"the tower's ground is {up0:0} m up and can be climbed to, {t.WalkCmOf(t.Tower) / 100f:0} m");
                    Check(t.SummitCells * ha > 2f && t.SummitCells * ha < 12f, w + $"the summit is {t.SummitCells * ha:0.0} ha");
                    // the walk itself, counted another way: straight lines are never longer than it, and a neighbour is never more than one step away
                    int shorter = 0, gap = 0; float hx = t.Home % N, hz = t.Home / N; for (int z = 1; z < N - 1; z++) for (int x = 1; x < N - 1; x++) { int i = z * N + x; if (t.WayOf(i) != 1) continue; float line = Mathf.Sqrt((x - hx) * (x - hx) + (z - hz) * (z - hz)) * net.Cell; if (t.WalkCmOf(i) / 100f < line - 1f - line * 1e-4f) shorter++; if (t.WayOf(i + 1) == 1 && Mathf.Abs(t.WalkCmOf(i) - t.WalkCmOf(i + 1)) > 100f * 1.02f * Mathf.Sqrt(net.Cell * net.Cell + (net.H[i] + net.Water[i] - net.H[i + 1] - net.Water[i + 1]) * (net.H[i] + net.Water[i] - net.H[i + 1] - net.Water[i + 1])) + 2f) gap++; }
                    Check(shorter == 0 && gap == 0, w + $"the walk holds: {shorter} shorter than the straight line, {gap} broken between neighbours");
                    if (seed <= 2) Check(s.GameLand(seed).Valley.Tiers.Fingerprint() == t.Fingerprint(), w + "the land made anew gives the same tiers");
                    if (DeadForestGate.Hard.Contains(seed)) Say($"HARD LAND {w}{(bad == bad0 ? "all its checks pass" : $"{bad - bad0} of its checks FAIL")}");
                    Object.DestroyImmediate(s);
                }
            }
            catch (System.Exception e) { bad++; Say("FAIL " + e); }
            Say(bad == 0 ? "GATE PASS" : $"GATE FAIL {bad}"); var p = Arg("-tiersOut"); if (p != null) File.WriteAllLines(p, o); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
