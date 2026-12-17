using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // OPEN-SPEED (Lead 12-17): what the placer's cells cost, and where the time goes (batch, no Play).
    //   Unity.exe -batchmode -projectPath GrandEngine -logFile <log> -executeMethod GE.Survival.Items.EditorTools.ItemsSpeed.Run
    //   [-speedSeed N] [-speedOpen perHa] [-speedTag name] [-speedArea m]
    // The land is TerrainSettings' shape (as the loop scene makes it), the table is the Resources table (a copy, openPerHa set
    // in memory only). Cells in Area's order on one placer (the first cells also fill their neighbours, as in the game).
    // Prints the slowest cell, the mean, the time in each land call, the open-ground cobbles per 100 m2 (80 m disc round the
    // spawn, as LoopGate counts them, and the whole square), and writes every thing's key + spot to <tag>_keys.txt so two
    // versions of the placer can be compared thing by thing. Lines start ITEMS speed.
    public static class ItemsSpeed
    {
        const string TerrainSettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/items/speed"));

        sealed class TimedLand : ILandFacts
        {
            readonly ILandFacts L; readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            public readonly double[] Ms = new double[10]; public readonly long[] N = new long[10];
            public static readonly string[] Names = { "Sub", "Height", "SlopeDeg", "WindShare", "Water", "IsWater", "RiverIn", "TreesIn", "NearestTree", "WaterWithin" };
            public TimedLand(ILandFacts l) { L = l; }
            void Go() => sw.Restart();
            void End(int i) { Ms[i] += sw.Elapsed.TotalMilliseconds; N[i]++; }
            public SubBiome Sub(float x, float z) { Go(); var r = L.Sub(x, z); End(0); return r; }
            public float Height(float x, float z) { Go(); var r = L.Height(x, z); End(1); return r; }
            public float SlopeDeg(float x, float z) { Go(); var r = L.SlopeDeg(x, z); End(2); return r; }
            public float WindShare(float x, float z) { Go(); var r = L.WindShare(x, z); End(3); return r; }
            public WaterFact Water(float x, float z, float reach) { Go(); var r = L.Water(x, z, reach); End(4); return r; }
            public bool IsWater(float x, float z) { Go(); var r = L.IsWater(x, z); End(5); return r; }
            public void RiverIn(Rect a, List<RiverSeg> into) { Go(); L.RiverIn(a, into); End(6); }
            public void TreesIn(Rect a, List<TreeFact> into) { Go(); L.TreesIn(a, into); End(7); }
            public bool NearestTree(float x, float z, float reach, out TreeFact t) { Go(); var r = L.NearestTree(x, z, reach, out t); End(8); return r; }
            public bool WaterWithin(float x, float z, float reach) { Go(); var r = L.WaterWithin(x, z, reach); End(9); return r; }
            public Vector2 Spawn => L.Spawn;
        }

        public static void Run()
        {
            var args = System.Environment.GetCommandLineArgs(); int seed = 1; float open = -1f, area = 1000f; string tag = "now", terrain = TerrainSettingsPath;
            for (int k = 0; k < args.Length - 1; k++)
            {
                if (args[k] == "-speedSeed") int.TryParse(args[k + 1], out seed);
                if (args[k] == "-speedOpen") float.TryParse(args[k + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out open);
                if (args[k] == "-speedArea") float.TryParse(args[k + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out area);
                if (args[k] == "-speedTag") tag = args[k + 1];
                if (args[k] == "-speedTerrain") terrain = args[k + 1]; // e.g. Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset
            }
            var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(terrain); if (!ts) { Debug.LogError($"ITEMS speed: no TerrainSettings at {terrain}"); EditorApplication.Exit(1); return; }
            var table = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ItemTable>(ItemsTools.TablePath)); // a copy: nothing saved
            var cob = table.Row("cobble"); if (open >= 0f) cob.openPerHa = open;
            var shape = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(ts.shape));
            var gen = new TerrainGen(seed, shape); var valley = new ValleyLandFacts(gen); var land = new TimedLand(valley);
            var placer = new ItemPlacer(table, land, seed);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var items = new List<PlacedItem>(); float slowest = 0f; int cells = 0, slowX = 0, slowZ = 0; var cellMs = new List<float>();
            placer.CellOf(-area / 2f, -area / 2f, out int x0, out int z0); placer.CellOf(area / 2f, area / 2f, out int x1, out int z1);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++)
            {
                double m0 = sw.Elapsed.TotalMilliseconds; placer.Cell(cx, cz, items); cells++;
                float ms = (float)(sw.Elapsed.TotalMilliseconds - m0); cellMs.Add(ms); if (ms > slowest) { slowest = ms; slowX = cx; slowZ = cz; }
            }
            double all = sw.Elapsed.TotalMilliseconds;
            // a fresh placer, one lone cell (cold: it also fills its eight neighbours): the worst case of the streaming rig
            var land1 = new ValleyLandFacts(gen); var lone = new ItemPlacer(table, land1, seed); /* a fresh land too: its water squares cold */ var swl = System.Diagnostics.Stopwatch.StartNew(); lone.Cell(slowX, slowZ); float loneMs = (float)swl.Elapsed.TotalMilliseconds;
            var land2 = new ValleyLandFacts(gen); swl.Restart(); var lone2 = new ItemPlacer(table, land2, seed); lone2.Cell(0, 0); float spawnMs = (float)swl.Elapsed.TotalMilliseconds;
            cellMs.Sort();
            int openAll = 0, openNear = 0, bank = 0; const float R = 80f; int[] rows = new int[table.rows.Count];
            foreach (var it in items)
            {
                rows[it.Row]++;
                if (it.Id != "cobble") continue; if (it.K < 1 << 20) { bank++; continue; }
                openAll++; if (new Vector2(it.At.x, it.At.z).magnitude <= R) openNear++;
            }
            float discHa = Mathf.PI * R * R / 100f, squareHa = (x1 - x0 + 1) * (z1 - z0 + 1) * table.cellM * table.cellM / 100f;
            Debug.Log($"ITEMS speed {tag}: {System.IO.Path.GetFileNameWithoutExtension(terrain)}, seed {seed}, cobble openPerHa {cob.openPerHa}, openSpacingM {cob.openSpacingM}, {cells} cells of {table.cellM} m, all {all:0} ms; " +
                      $"slowest cell {slowest:0.0} ms (cell {slowX},{slowZ}; alone on a fresh placer {loneMs:0.0} ms; the spawn's cell alone {spawnMs:0.0} ms), " +
                      $"p50 {cellMs[cellMs.Count / 2]:0.0} p90 {cellMs[cellMs.Count * 9 / 10]:0.0} ms");
            var calls = new StringBuilder(); for (int i = 0; i < TimedLand.Names.Length; i++) if (land.N[i] > 0) calls.Append($"{TimedLand.Names[i]} {land.N[i]} calls {land.Ms[i]:0} ms ({land.Ms[i] * 1000.0 / land.N[i]:0.0} us); ");
            Debug.Log($"ITEMS speed {tag} land calls: {calls}");
            Debug.Log($"ITEMS speed {tag} open cobbles: {openNear} within {R:0} m of the spawn = {openNear / discHa:0.00} per 100 m2; {openAll} in the {(x1 - x0 + 1) * table.cellM:0} m square = {openAll / squareHa:0.00} per 100 m2; bank cobbles {bank}");
            var rl = new StringBuilder(); for (int r = 0; r < rows.Length; r++) rl.Append($"{table.rows[r].id} {rows[r]}  "); Debug.Log($"ITEMS speed {tag} counts: {rl}");
            {   // SIZE-C: things whose spot is inside an edge rock / boulder drawn x the land's sizeCRock (ItemsRig skips drawing them)
                float rk = ts.sizeCRock; var rocks = new List<PlacedItem>(); foreach (var it in items) if (ItemShapes.IsRock(it.Id)) rocks.Add(it);
                var inside = new Dictionary<string, int>(); int nIn = 0; var swr = System.Diagnostics.Stopwatch.StartNew();
                foreach (var it in items)
                {
                    if (ItemShapes.IsRock(it.Id)) continue;
                    foreach (var r in rocks) if (ItemShapes.InsideRock(table.rows[r.Row], r.At, r.Yaw, rk, it.At)) { inside.TryGetValue(it.Id, out int c); inside[it.Id] = c + 1; nIn++; break; }
                }
                var sb = new StringBuilder(); foreach (var kv in inside) sb.Append($"{kv.Key} {kv.Value}  ");
                Debug.Log($"ITEMS speed {tag} SIZE-C: {rocks.Count} rocks at x{rk} (sizeC {(ts.sizeC ? "on" : "off")} in this land): {nIn} things inside one, not drawn: {sb}(counted in {swr.Elapsed.TotalMilliseconds:0} ms after placement: the placement time is not touched)");
            }
            Directory.CreateDirectory(Out);
            var keys = new List<string>(); foreach (var it in items) keys.Add($"{it.Key} {it.At.x:F3} {it.At.y:F3} {it.At.z:F3}"); keys.Sort(System.StringComparer.Ordinal);
            File.WriteAllLines(Path.Combine(Out, $"{tag}_seed{seed}_keys.txt"), keys);
            Debug.Log($"ITEMS speed {tag} done: {keys.Count} things, keys in {Out}");
            EditorApplication.Exit(0);
        }
    }
}
