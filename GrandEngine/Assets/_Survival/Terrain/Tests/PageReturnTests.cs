using NUnit.Framework;
using GE.Survival.Core;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // OFFICE-SNOW-RELOAD-1: a page that leaves the window and comes back (the walk back: Shift -> FillPage, then the stored page on
    // top) must have the born snow and crust the first fill gave it, and a walked point must read as it did before it left. The
    // fault: GroundWindow.Make kept the snow share only on the water points of a page with water, so every dry point there came
    // back with no born snow and no crust, and its packed snow then counted as pressed by walking.
    // The land of the game's loop scene (LoopTerrainSettings: the valley, born snow 0.35 m with a 0.15 m crust), seed 1.
    public sealed class PageReturnTests
    {
        const string SettingsPath = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset";
        const float Density = 0.4f; // MoveSettings.pack.density: what the feet add back for snow pressed by walking where nothing is trodden

        static GroundWindow Window(out TerrainSettings s)
        {
            s = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            Assert.IsNotNull(s, "the loop scene's terrain settings");
            var gen = new TerrainGen(1, s.shape) { BornSnowM = s.bornSnowM, BornPackedM = s.bornPackedM };
            int page = Mathf.RoundToInt(s.chunkSize / s.cellSize);
            return new GroundWindow(gen, page, Mathf.Max(8, s.windowChunks), s.cellSize); // as TerrainOne makes it
        }
        static float Feet(GroundData d, int i, int j) => d.LooseAt(i, j) + d.PressedAt(i, j) / Density; // untouched: no fine print trodden

        // every point of a window as the generator left it: ground, kind, ice, water, born snow, born crust, loose, packed
        sealed class Snap
        {
            public float[][] F; public GroundKind[] K; public int N;
            public static readonly string[] Names = { "ground", "ice", "water", "born snow", "born crust", "loose", "packed" };
            public Snap(GroundData d)
            {
                N = d.Nx; int n = N; F = new float[Names.Length][]; for (int f = 0; f < F.Length; f++) F[f] = new float[n * n]; K = new GroundKind[n * n];
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    int k = j * n + i; K[k] = d.KindAt(i, j);
                    F[0][k] = d.BaseGroundAt(i, j); F[1][k] = d.BaseIceAt(i, j); F[2][k] = d.WaterAt(i, j); F[3][k] = d.BaseSnowAt(i, j);
                    F[4][k] = d.BasePackedAt(i, j); F[5][k] = d.LooseAt(i, j); F[6][k] = d.PackedAt(i, j);
                }
            }
        }

        // the pages of the reference sorted three ways: with water; dry, with a shore's snow lip (land snow between none and the
        // full born snow); dry, plain. Each kind must be there, and each must match point for point. Returns what differed.
        static string Compare(Snap want, Snap got, int pg, float born, string how)
        {
            int n = want.N, pages = n / pg; var count = new int[3]; var bad = new int[3]; var first = new string[3];
            for (int pj = 0; pj < pages; pj++) for (int pi = 0; pi < pages; pi++)
            {
                bool wet = false, lip = false;
                for (int j = pj * pg; j < (pj + 1) * pg; j++) for (int i = pi * pg; i < (pi + 1) * pg; i++)
                {
                    int k = j * n + i; if (want.F[2][k] > want.F[0][k]) wet = true;
                    float sn = want.F[3][k]; if (!(want.F[2][k] > want.F[0][k]) && want.K[k] != GroundKind.Rock && sn > 1e-4f && sn < born - 1e-4f) lip = true;
                }
                int c = wet ? 0 : lip ? 1 : 2; count[c]++;
                for (int j = pj * pg; j < (pj + 1) * pg; j++) for (int i = pi * pg; i < (pi + 1) * pg; i++)
                {
                    int k = j * n + i; string diff = want.K[k] != got.K[k] ? $"kind {want.K[k]} -> {got.K[k]}" : null;
                    for (int f = 0; f < Snap.Names.Length && diff == null; f++)
                        if (!(Mathf.Abs(want.F[f][k] - got.F[f][k]) <= 1e-4f) && !(want.F[f][k] == got.F[f][k])) diff = $"{Snap.Names[f]} {want.F[f][k]:0.000} -> {got.F[f][k]:0.000}";
                    if (diff != null) { bad[c]++; if (first[c] == null) first[c] = $"({i}, {j}) {diff}"; }
                }
            }
            string[] kind = { "pages with water", "dry pages with a shore lip", "plain dry pages" };
            var msg = new System.Text.StringBuilder($"{how}: ");
            for (int c = 0; c < 3; c++) msg.Append($"{kind[c]} {count[c]}, points that differ {bad[c]}{(first[c] != null ? " (first " + first[c] + ")" : "")}; ");
            TestContext.WriteLine(msg.ToString());
            for (int c = 0; c < 3; c++) Assert.Greater(count[c], 0, $"the window must hold {kind[c]}: {msg}");
            Assert.AreEqual(0, bad[0] + bad[1] + bad[2], msg.ToString());
            return msg.ToString();
        }

        [Test]
        public void ARefilledPageHasTheFirstFillsBornSnowAndCrust()
        {
            var w = Window(out var s); var d = w.Data;
            try
            {
                var first = new Snap(d);
                int away = w.Pages * w.Page; w.Shift(away, 0); w.Shift(-away, 0); // every page out, then every page back by FillPage
                Compare(first, new Snap(d), w.Page, s.bornSnowM, "walked back (FillPage) against the first fill (Generate)");
            }
            finally { w.Dispose(); }
        }

        // FillPage also makes the pages first reached on foot: a window moved onto new land must be what a load there gives
        // (Jump, which fills the whole window through Generate)
        [Test]
        public void AFirstFilledPageIsWhatTheGeneratorGives()
        {
            var w = Window(out var s); GroundWindow g = null;
            try
            {
                int away = w.Pages * w.Page; w.Shift(away, 0); // every page new, filled by FillPage
                var ms = new System.IO.MemoryStream(); var bw = new System.IO.BinaryWriter(ms); w.WriteTo(bw); bw.Flush(); ms.Position = 0;
                var (oi, oj, _, _) = GroundWindow.ReadFrom(new System.IO.BinaryReader(ms));
                g = Window(out _); g.Jump(oi, oj, new System.Collections.Generic.Dictionary<(long, long), GroundData.Page>());
                Compare(new Snap(g.Data), new Snap(w.Data), w.Page, s.bornSnowM, "first reached on foot (FillPage) against a load there (Generate)");
            }
            finally { w.Dispose(); g?.Dispose(); }
        }

        [Test]
        public void AWalkedPageLeavesAndComesBackTheSame()
        {
            var w = Window(out _); var d = w.Data;
            try
            {
                // a few dry points with a born crust on a page that holds water, walked on: some loose pressed into the pack
                int n = d.Nx, pg = w.Page, found = 0; var pts = new (int i, int j)[4];
                for (int pj = 0; pj < w.Pages && found == 0; pj++) for (int pi = 0; pi < w.Pages && found == 0; pi++)
                {
                    bool wet = false; for (int j = 0; j < pg && !wet; j++) for (int i = 0; i < pg; i++) if (d.HasWater(pi * pg + i, pj * pg + j)) { wet = true; break; }
                    if (!wet) continue;
                    for (int j = 0; j < pg && found < pts.Length; j += 7) for (int i = 0; i < pg && found < pts.Length; i += 7)
                    { int gi = pi * pg + i, gj = pj * pg + j; if (!d.HasWater(gi, gj) && d.BasePackedAt(gi, gj) > 0.1f) pts[found++] = (gi, gj); }
                    if (found < pts.Length) found = 0;
                }
                Assert.AreEqual(pts.Length, found, "dry points with a born crust on a page with water");
                var before = new float[pts.Length, 4];
                for (int q = 0; q < pts.Length; q++)
                {
                    var (i, j) = pts[q]; d.SetSnow(i, j, d.LooseAt(i, j) - 0.11f, d.PackedAt(i, j) + 0.044f); // a footstep: 0.11 loose -> 0.044 packed
                    before[q, 0] = d.LooseAt(i, j); before[q, 1] = d.PackedAt(i, j); before[q, 2] = d.PressedAt(i, j); before[q, 3] = Feet(d, i, j);
                }
                int away = w.Pages * pg; w.Shift(away, 0); w.Shift(-away, 0);
                Same(d, pts, before, "walked back");
                // the other way a page returns: a save read back (GroundWindow.Jump refills the whole window through Generate)
                var ms = new System.IO.MemoryStream(); var bw = new System.IO.BinaryWriter(ms); w.WriteTo(bw); bw.Flush(); ms.Position = 0;
                var (oi, oj, _, pages) = GroundWindow.ReadFrom(new System.IO.BinaryReader(ms));
                w.Shift(away, 0); w.Jump(oi, oj, pages);
                Same(d, pts, before, "a save loaded");
            }
            finally { w.Dispose(); }
        }
        static void Same(GroundData d, (int i, int j)[] pts, float[,] before, string how)
        {
            for (int q = 0; q < pts.Length; q++)
            {
                var (i, j) = pts[q];
                string at = $"{how}, point ({i}, {j})";
                Assert.AreEqual(before[q, 0], d.LooseAt(i, j), 1e-4f, at + ": loose");
                Assert.AreEqual(before[q, 1], d.PackedAt(i, j), 1e-4f, at + ": packed");
                Assert.AreEqual(before[q, 2], d.PressedAt(i, j), 1e-4f, at + ": pressed by walking");
                Assert.AreEqual(before[q, 3], Feet(d, i, j), 1e-4f, at + ": what the feet read");
            }
        }
    }
}
