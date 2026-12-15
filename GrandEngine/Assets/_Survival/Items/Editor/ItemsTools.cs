using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // ITEMS-1 tools (batch, no Play):
    //   -executeMethod GE.Survival.Items.EditorTools.ItemsTools.MakeTable   the table asset from the sheet's defaults (kept if it exists)
    //   -executeMethod GE.Survival.Items.EditorTools.ItemsTools.Proof       top-down pictures: river net seeds 1-4 + the hand-built valley
    // Lines logged start ITEMS.
    public static class ItemsTools
    {
        const string TerrainSettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";
        public const string TablePath = "Assets/_Survival/Items/Resources/ItemTable.asset"; // Resources: the scene rig loads it (ItemsRig)
        const string Out = "../reports/playtest/2026-12-15_items1/";
        const float AreaM = 1000f; const int Px = 1000; // 1 m a pixel, centred on the spawn

        public static readonly Color[] Colours =
        {
            new Color(0.25f, 0.3f, 0.45f), new Color(0f, 0f, 0f), new Color(0.55f, 0.3f, 0.1f), new Color(1f, 0.9f, 0.2f), new Color(1f, 0.55f, 0.1f),
            new Color(0.2f, 0.95f, 0.3f), new Color(0.95f, 0.15f, 0.8f), new Color(0.9f, 0.1f, 0.1f), new Color(0.75f, 1f, 0.55f), new Color(0.1f, 0.95f, 0.95f), new Color(1f, 1f, 1f)
        };
        static readonly int[] Marker = { 1, 2, 4, 1, 1, 1, 2, 1, 1, 5, 4 }; // half size, px

        [MenuItem("Survival/ITEMS-1/Make item table")]
        public static void MakeTable()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Survival/Items/Resources")) AssetDatabase.CreateFolder("Assets/_Survival/Items", "Resources");
            if (AssetDatabase.LoadAssetAtPath<ItemTable>(TablePath) == null) { AssetDatabase.CreateAsset(ItemTable.CreateDefault(), TablePath); AssetDatabase.SaveAssets(); }
            Debug.Log("ITEMS table: " + TablePath);
        }

        [MenuItem("Survival/ITEMS-1/Proof pictures")]
        public static void Proof()
        {
            MakeTable();
            var table = AssetDatabase.LoadAssetAtPath<ItemTable>(TablePath);
            var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(TerrainSettingsPath);
            Directory.CreateDirectory(Out);
            var runs = new List<(string name, bool net, int seed)> { ("net_seed1", true, 1), ("net_seed2", true, 2), ("net_seed3", true, 3), ("net_seed4", true, 4), ("valley_seed1", false, 1) };
            var counts = new Dictionary<string, int[]>(); var times = new Dictionary<string, string>();
            foreach (var run in runs)
            {
                var shape = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(ts.shape)); shape.valley.fromNet = run.net; // a copy, in memory only
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var gen = new TerrainGen(run.seed, shape); long tLand = sw.ElapsedMilliseconds;
                var land = new ValleyLandFacts(gen); var placer = new ItemPlacer(table, land, run.seed);
                sw.Restart();
                // cell by cell (Area's order), counting the point calls each cell makes (a cell also fills its neighbours' candidates
                // for spacing, so the first cells pay more than the later ones)
                var items = new List<PlacedItem>(); int callsMax = 0, cellsN = 0; float cellMsMax = 0f;
                placer.CellOf(-AreaM / 2f, -AreaM / 2f, out int ax0, out int az0); placer.CellOf(AreaM / 2f, AreaM / 2f, out int ax1, out int az1);
                for (int cz = az0; cz <= az1; cz++) for (int cx = ax0; cx <= ax1; cx++)
                {
                    int c0 = land.InfoCalls; double m0 = sw.Elapsed.TotalMilliseconds; placer.Cell(cx, cz, items); cellsN++;
                    callsMax = Mathf.Max(callsMax, land.InfoCalls - c0); cellMsMax = Mathf.Max(cellMsMax, (float)(sw.Elapsed.TotalMilliseconds - m0));
                }
                long tPlace = sw.ElapsedMilliseconds; int callsAll = land.InfoCalls;
                // again, cells in the opposite order, on a fresh placer: the same things?
                var again = new ItemPlacer(table, land, run.seed); var back = new List<PlacedItem>();
                placer.CellOf(-AreaM / 2f, -AreaM / 2f, out int x0, out int z0); placer.CellOf(AreaM / 2f, AreaM / 2f, out int x1, out int z1);
                for (int cz = z1; cz >= z0; cz--) for (int cx = x1; cx >= x0; cx--) again.Cell(cx, cz, back);
                var a = new HashSet<string>(); foreach (var it in items) a.Add(it.Key + it.At.ToString("F3"));
                int same = 0; foreach (var it in back) if (a.Contains(it.Key + it.At.ToString("F3"))) same++;
                var c = new int[table.rows.Count]; foreach (var it in items) c[it.Row]++;
                counts[run.name] = c;
                int cells = (x1 - x0 + 1) * (z1 - z0 + 1);
                times[run.name] = $"land {tLand} ms, placement {tPlace} ms for {cells} cells ({(float)tPlace / cells:0.0} ms a cell, slowest {cellMsMax:0.0} ms), point calls {callsAll} ({(float)callsAll / cellsN:0.0} a cell, most in one cell {callsMax}), reverse order same: {same}/{items.Count}";
                Debug.Log($"ITEMS {run.name}: {items.Count} things; " + times[run.name]);
                var line = new StringBuilder(); for (int r = 0; r < c.Length; r++) line.Append($"{table.rows[r].id} {c[r]}  "); Debug.Log($"ITEMS {run.name} counts: {line}");
                Picture(gen, land, table, items, Out + run.name + ".png");
            }
            Page(table, runs, counts, times);
            Debug.Log("ITEMS proof done: " + Path.GetFullPath(Out));
        }

        static void Picture(TerrainGen gen, ValleyLandFacts land, ItemTable table, List<PlacedItem> items, string path)
        {
            var v = gen.Valley; var px = new Color32[Px * Px]; float m = AreaM / Px; const int B = 2; // background every 2 m
            for (int j = 0; j < Px; j += B) for (int i = 0; i < Px; i += B)
            {
                float x = -AreaM / 2f + (i + 0.5f) * m, z = -AreaM / 2f + (j + 0.5f) * m;
                float h = v.Height(x, z), hx = v.Height(x + 2f, z), hz = v.Height(x, z + 2f);
                float shade = Mathf.Clamp(0.85f + ((h - hx) + (h - hz)) * 0.18f, 0.5f, 1.15f);
                float wl = v.WaterLevel(x, z); Color col = wl != GroundData.NoWater && wl > h ? TerrainMap.WaterTint : TerrainMap.SubTint(v.Sub(x, z));
                col = Color.Lerp(col, Color.white, 0.35f) * shade; col.a = 1f;
                for (int b = 0; b < B; b++) for (int a = 0; a < B; a++) px[(j + b) * Px + i + a] = col;
            }
            // the stand-in trees, as small dark crosses
            var trees = new List<TreeFact>(); land.TreesIn(new Rect(-AreaM / 2f, -AreaM / 2f, AreaM, AreaM), trees);
            foreach (var t in trees) { int ti = Mathf.FloorToInt((t.At.x + AreaM / 2f) / m), tj = Mathf.FloorToInt((t.At.y + AreaM / 2f) / m); for (int d = -2; d <= 2; d++) { Put(px, ti + d, tj, new Color(0.15f, 0.15f, 0.15f)); Put(px, ti, tj + d, new Color(0.15f, 0.15f, 0.15f)); } }
            // the spawn
            for (int d = -6; d <= 6; d++) { Put(px, Px / 2 + d, Px / 2, Color.red); Put(px, Px / 2, Px / 2 + d, Color.red); }
            // things: outlined squares in the thing's colour
            foreach (var it in items)
            {
                int ci = Mathf.FloorToInt((it.At.x + AreaM / 2f) / m), cj = Mathf.FloorToInt((it.At.z + AreaM / 2f) / m); int s = Marker[Mathf.Min(it.Row, Marker.Length - 1)];
                var col = Colours[it.Row % Colours.Length];
                for (int b = -s - 1; b <= s + 1; b++) for (int a = -s - 1; a <= s + 1; a++) Put(px, ci + a, cj + b, Mathf.Abs(a) > s || Mathf.Abs(b) > s ? Color.black : col);
            }
            var tex = new Texture2D(Px, Px, TextureFormat.RGBA32, false); tex.SetPixels32(px); tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        static void Put(Color32[] px, int i, int j, Color c) { if (i >= 0 && j >= 0 && i < Px && j < Px) px[j * Px + i] = c; }

        // the counts on the stand-in march (commit b2cdc0ae), shown against the point call's: old -> new
        static readonly Dictionary<string, int[]> OldCounts = new Dictionary<string, int[]>
        {
            ["net_seed1"] = new[] { 214, 88, 8, 0, 117, 45, 80, 55, 0, 1, 22 }, ["net_seed2"] = new[] { 111, 49, 6, 9, 71, 26, 63, 37, 0, 2, 9 },
            ["net_seed3"] = new[] { 162, 73, 7, 12, 131, 50, 87, 56, 23, 2, 18 }, ["net_seed4"] = new[] { 79, 46, 4, 5, 82, 32, 55, 34, 0, 2, 18 },
            ["valley_seed1"] = new[] { 22, 30, 2, 20, 110, 47, 82, 56, 14, 4, 30 },
        };
        // rows held down by a known fault in the land read (none since POINT-2, 44e4fad3)
        static readonly HashSet<string> LowByBug = new HashSet<string>();
        static void Page(ItemTable table, List<(string name, bool net, int seed)> runs, Dictionary<string, int[]> counts, Dictionary<string, string> times)
        {
            string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);
            var h = new StringBuilder();
            h.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><title>ITEMS-1 placement proof</title><style>body{font:14px sans-serif;background:#222;color:#ddd;margin:20px}" +
                     "table{border-collapse:collapse;margin:10px 0}td,th{border:1px solid #555;padding:3px 8px;text-align:right}td:first-child,th:first-child{text-align:left}" +
                     "img{width:760px;image-rendering:pixelated;border:1px solid #555}.sw{display:inline-block;width:12px;height:12px;border:1px solid #000;margin-right:6px}</style></head><body>");
            h.Append("<h2>ITEMS-1: placement proof on the point call (gen.Info, TerrainTrees.TreeInCell)</h2><p>Each cell: old -> new. Old = the stand-in march (commit b2cdc0ae), new = the point call. Point call with POINT-2 (44e4fad3: dry-side WaterDist to the real wet edge) and HANG-1.</p><p>Top-down, 1 km square centred on the spawn (red cross), 1 m a pixel, north (+z) up. Tint = sub-biome (BIOME-1 legend), blue = open water, dark crosses = trees.</p>");
            h.Append("<p><b>Stand-ins:</b> ").Append(ValleyLandFacts.StandIns).Append(".</p>");
            h.Append("<table><tr><th>thing</th><th>place rule</th>"); foreach (var r in runs) h.Append($"<th>{r.name}</th>"); h.Append("</tr>");
            for (int i = 0; i < table.rows.Count; i++)
            {
                var row = table.rows[i]; h.Append($"<tr><td><span class='sw' style='background:{Hex(Colours[i % Colours.Length])}'></span>{row.thing}{(LowByBug.Contains(row.id) ? " <b>(low: WaterDist bug)</b>" : "")}</td><td style='text-align:left'>{row.place} ({string.Join(", ", row.subs)})</td>");
                foreach (var r in runs) h.Append($"<td>{(OldCounts.TryGetValue(r.name, out var o) && i < o.Length ? o[i] + " -> " : "")}{counts[r.name][i]}</td>"); h.Append("</tr>");
            }
            h.Append("</table>");
            foreach (var r in runs) h.Append($"<h3>{r.name}</h3><p>{times[r.name]}</p><img src='{r.name}.png'>");
            h.Append("</body></html>");
            File.WriteAllText(Out + "proof.html", h.ToString());
        }
    }
}
