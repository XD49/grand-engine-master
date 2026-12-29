using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // BOX-LOOT-1: how many boxes the 12 km land gets, seed by seed, nothing played. The crash is taken at the start point (0, 0): the crash's own place needs a played world.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.BoxCount.RunAndQuit -bcOut <file> [-bcSeeds 1,8,21,85]
    public static class BoxCount
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            int bad = 0; string file = Arg("-bcOut"); File.WriteAllText(file, ""); void Say(string s) { Debug.Log("BOXCOUNT " + s); File.AppendAllText(file, s + "\n"); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            try
            {
                var asset = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"); var bi = TableReader.Get("box_biomes").Rows; var ki = TableReader.Get("box_kinds").Rows; var crash = Vector2.zero;
                foreach (int seed in (Arg("-bcSeeds") ?? "1,8,21,85").Split(',').Select(int.Parse))
                {
                    var s = Object.Instantiate(asset); s.shape.valley.land12k = s.shape.valley.deadForest = true; var gen = s.GameLand(seed); var v = gen.Valley; string w = $"seed {seed}: "; Check(v.Tiers != null, w + "the 12 km land with its tiers"); if (v.Tiers == null) continue; Check(v.Forest != null, w + "and its forest");
                    var note = new List<string>(); var sw = System.Diagnostics.Stopwatch.StartNew(); var l = BoxSites.Pick(gen, seed, crash, bi, ki, note); Say($"{w}{l.Count} boxes in the world, worked out in {sw.ElapsedMilliseconds} ms"); foreach (var n in note) Say("    " + n);
                    float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude; var far = l.Select(x => Flat(x.At, Vector3.zero)).OrderBy(x => x).ToList(); var next = l.Select(x => l.Where(y => y.Id != x.Id).Min(y => Flat(x.At, y.At))).OrderBy(x => x).ToList();
                    if (l.Count > 1) Say($"    from the crash: nearest {far[0]:0} m, {far.Count(x => x < 1000f)} within 1 km, {far.Count(x => x < 2000f)} within 2 km; box to nearest box: least {next[0]:0} m, middle {next[next.Count / 2]:0} m");
                    var sum = new Dictionary<string, int>(); foreach (var b in l) foreach (var (item, n) in LootBoxes.Contents(b.Kind, seed, b.Id)) sum[item] = sum.TryGetValue(item, out int c) ? c + n : n; Say("    all of them opened give: " + string.Join(", ", sum.OrderBy(x => x.Key).Select(x => $"{x.Value} {x.Key}")));
                    int forced = l.Count(x => x.Forced); Check(l.Count > 0 && (forced > 0 || far[0] >= 300f && next[0] >= 600f), w + "none within 300 m of the crash, none within 600 m of another" + (forced > 0 ? $" (not asked: {forced} laid for a biome's least)" : ""));
                    // a biome's least holds wherever the crash lies in the forest: 12 places in it
                    var spots = new List<Vector2>(); for (int k = 0; k < 4000 && spots.Count < 12; k++) { var q = new Vector2(Mathf.Sin(k * 2.4f), Mathf.Cos(k * 2.4f)) * (Mathf.Sqrt(k) * 25f); if (LandBiome.At(v, q.x, q.y) == "dead_tree_forest" && !spots.Any(z => (z - q).magnitude < 90f)) spots.Add(q); }
                    var rows = bi.Where(x => x.Whole("least") > 0).ToList(); var near = new List<string>(); bool all = spots.Count > 0; foreach (var c in spots) { var m = BoxSites.Pick(gen, seed, c, rows, ki); foreach (var x in rows) all &= m.Count(y => y.Biome == x.Id) >= x.Whole("least"); near.Add(m.Count == 0 ? "none" : $"{m.Min(y => Flat(y.At, new Vector3(c.x, 0f, c.y))):0}{(m.Any(y => y.Forced) ? "*" : "")}"); }
                    Check(all, w + $"the crash put at {spots.Count} places in the forest: each biome with a least has it"); Say("    the forest's box lies this far from the crash, m (* = nearer than the rule asks): " + string.Join(", ", near));
                    Check(l.All(b => v.Tiers.Way(b.At.x, b.At.z) != 0 && LandBiome.At(v, b.At.x, b.At.z) == b.Biome), w + "every box stands where he can get to, in the biome its row names"); var again = BoxSites.Pick(gen, seed, crash, bi, ki); Check(again.Count == l.Count && again.Zip(l, (a, b) => a.At == b.At).All(x => x), w + "asked again: the same boxes");
                    Object.DestroyImmediate(s);
                }
            }
            catch (System.Exception e) { bad++; Say("FAIL " + e); }
            Say(bad == 0 ? "GATE PASS" : $"GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
