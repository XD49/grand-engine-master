using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SNOW-GROUND-1 (way A): the cheaper chunk fill draws the mesh the old one drew, at every point: tracks, dug points, water,
    // hidden points, chunk and grid edges, land shifts; and the kept ground colour is made again when it must be.
    public class GroundFillTests
    {
        // the fill as it was before way A (c2008b634), word for word
        static GroundChunks.MeshArrays OldFill(GroundData d, LookSettings look, int i0, int j0, int n, GroundChunks.MeshArrays a)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1, nv = w * h, ni = (w - 1) * (h - 1) * 6;
            if (a.Vertices == null || a.Vertices.Length < nv) { a.Vertices = new Vector3[nv]; a.Normals = new Vector3[nv]; a.Colors = new Color[nv]; a.Cover = new Vector2[nv]; }
            if (a.Bend == null || a.Bend.Length < a.Vertices.Length) a.Bend = new Vector2[a.Vertices.Length];
            if (a.Triangles == null || a.Triangles.Length < ni) a.Triangles = new int[ni];
            a.VertexCount = nv; a.IndexCount = ni;
            var vs = a.Vertices; var ns = a.Normals; var cs = a.Colors; var uv = a.Cover;
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                int gi = i0 + i, gj = j0 + j, v = j * w + i;
                vs[v] = d.PointAt(gi, gj);
                float l = d.SurfaceAt(Mathf.Max(gi - 1, 0), gj), r = d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), gj);
                float b = d.SurfaceAt(gi, Mathf.Max(gj - 1, 0)), f = d.SurfaceAt(gi, Mathf.Min(gj + 1, d.Nz - 1));
                float sx = (Mathf.Min(gi + 1, d.Nx - 1) - Mathf.Max(gi - 1, 0)) * d.Cell, sz = (Mathf.Min(gj + 1, d.Nz - 1) - Mathf.Max(gj - 1, 0)) * d.Cell;
                ns[v] = new Vector3(-(r - l) / sx, 1f, -(f - b) / sz).normalized;
                a.Bend[v] = default;
                if (!GroundChunks.OldEdge && !GroundChunks.OldDrawing)
                {
                    int k = Mathf.Max(1, GroundChunks.EdgeWide), il = Mathf.Max(gi - k, 0), ir = Mathf.Min(gi + k, d.Nx - 1), jb = Mathf.Max(gj - k, 0), jf = Mathf.Min(gj + k, d.Nz - 1);
                    var wide = new Vector3(-(d.SurfaceAt(ir, gj) - d.SurfaceAt(il, gj)) / ((ir - il) * d.Cell), 1f, -(d.SurfaceAt(gi, jf) - d.SurfaceAt(gi, jb)) / ((jf - jb) * d.Cell)).normalized;
                    ns[v] = Vector3.Slerp(ns[v], wide, GroundChunks.EdgeBlend);
                    // the bend, m of height per m: + = a hollow's foot (concave), - = a lip (convex); four sides and the diagonals
                    float c0 = d.SurfaceAt(gi, gj), dg = 0.5f * (d.SurfaceAt(Mathf.Max(gi - 1, 0), Mathf.Max(gj - 1, 0)) + d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), Mathf.Max(gj - 1, 0)) + d.SurfaceAt(Mathf.Max(gi - 1, 0), Mathf.Min(gj + 1, d.Nz - 1)) + d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), Mathf.Min(gj + 1, d.Nz - 1)));
                    float lap = (l + r + b + f + dg - 6f * c0) / (6f * d.Cell);
                    a.Bend[v] = new Vector2(Mathf.Clamp(lap, -1f, 1f), 0f);
                }
                // the shader reads vertex colour as linear; the bare ground here, the snow cover in uv0 (the shader cuts the edge)
                if (look != null && GroundChunks.OldDrawing) cs[v] = GroundChunks.ToLinear(GroundChunks.ColourAt(d, look, gi, gj));
                else if (look != null) { cs[v] = GroundChunks.ToLinear(GroundChunks.GroundColourAt(d, look, gi, gj)); uv[v] = new Vector2(GroundChunks.CoverAt(d, look, gi, gj), 1f + GroundChunks.PackedTopAt(d, gi, gj)); }
                else cs[v] = Color.white;
                if (look == null || GroundChunks.OldDrawing) uv[v] = default; // a reused buffer: clear what this path does not write
            }
            GroundChunks.TrianglesInto(d, i0, j0, w, h, a.Triangles);
            return a;
        }
        const float Same = 1e-5f;
        static GroundKind Kind(int i, int j) => (i / 5 + j / 3) % 4 == 0 ? GroundKind.Rock : (i + 2 * j) % 11 == 0 ? GroundKind.Rubble : i % 17 == 3 ? GroundKind.Ice : GroundKind.FrozenSoil;
        static float Land(int i, int j) => Mathf.Sin(i * 0.31f) * 1.3f + Mathf.Cos(j * 0.23f) * 0.9f + (i % 13 == 6 ? 1.5f : 0f);
        static void Put(GroundData d, int i, int j, int wi, int wj) => d.SetGenerated(i, j, Land(wi, wj), (wi * 7 + wj * 3) % 10 * 0.05f, Kind(wi, wj), Kind(wi, wj) == GroundKind.Ice ? 0.2f : 0f);
        static GroundData Make(int nx, int nz)
        {
            var d = new GroundData(new Vector2(-7.5f, 3f), nx, nz, 0.5f);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) Put(d, i, j, i, j);
            return d;
        }
        static void Marks(GroundData d)
        {
            for (int k = 0; k < Mathf.Min(d.Nx, d.Nz); k++) d.PackSnow(k, (k * 2) % d.Nz, 0.2f, 0.5f);           // tracks, over every chunk edge
            for (int j = 0; j < 3; j++) for (int i = 0; i < 4; i++) d.ChangeGround(8 + i, 9 + j, -0.6f);          // a hole across a chunk corner
            for (int k = 0; k < 5; k++) { d.SetWater(2 + k, 14, 1f); d.ChangeIce(2 + k, 14, 0.12f); }              // water with ice
            d.ChangeGround(0, 0, -1f); d.ChangeGround(d.Nx - 1, d.Nz - 1, 1f); d.SetSnow(d.Nx - 1, 3, 0f, 0f);    // the grid's own edge
        }
        static bool Hidden(int i, int j) => (i * j) % 9 == 4;
        static int Compare(GroundChunks.MeshArrays o, IList<Vector3> v, IList<Vector3> n, IList<Color> c, IList<Vector2> uv, IList<Vector2> bend, IList<int> t, string at)
        {
            for (int k = 0; k < o.VertexCount; k++)
            {
                if (o.Vertices[k] != v[k] || Mathf.Abs(o.Vertices[k].y - v[k].y) > 0f) Assert.Fail($"{at}: vertex {k}: {o.Vertices[k]:F5} was, {v[k]:F5} is");
                var dn = o.Normals[k] - n[k]; if (Mathf.Max(Mathf.Abs(dn.x), Mathf.Max(Mathf.Abs(dn.y), Mathf.Abs(dn.z))) > Same) Assert.Fail($"{at}: normal {k}: {o.Normals[k]:F6} was, {n[k]:F6} is");
                if (!o.Colors[k].Equals(c[k])) Assert.Fail($"{at}: colour {k}: {o.Colors[k]:F5} was, {c[k]:F5} is");
                if (!o.Cover[k].Equals(uv[k])) Assert.Fail($"{at}: cover {k}");
                if (Mathf.Abs(o.Bend[k].x - bend[k].x) > Same || o.Bend[k].y != bend[k].y) Assert.Fail($"{at}: bend {k}");
            }
            for (int k = 0; k < o.IndexCount; k++) if (o.Triangles[k] != t[k]) Assert.Fail($"{at}: triangle index {k}");
            return o.VertexCount;
        }
        // every drawn chunk against the old fill (with the hidden points dropped as Rebuild drops them)
        static int CompareDrawn(GroundChunks ch, GroundData d, LookSettings look, string at)
        {
            int pts = 0, n = ch.CellsPerChunk, undrawn = 0;
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++)
            {
                if (!ch.Drawn(cx, cz)) { undrawn++; continue; }
                var o = OldFill(d, look, cx * n, cz * n, n, new GroundChunks.MeshArrays()); int w = Mathf.Min(cx * n + n, d.Nx - 1) - cx * n + 1;
                if (ch.HideUnder != null) for (int k = 0; k < o.VertexCount; k++) { int i = cx * n + k % w, j = cz * n + k / w; if (ch.HideUnder(i, j)) { o.Vertices[k].y = Mathf.Min(d.FirmAt(i, j), d.GroundAt(i, j)) - GroundChunks.HiddenDrop; o.Bend[k].y = 1f; } }
                var m = ch.ChunkFilter(cx, cz).sharedMesh; Assert.AreEqual(o.VertexCount, m.vertexCount, at + ": points"); Assert.AreEqual(o.IndexCount, m.triangles.Length, at + ": triangles");
                pts += Compare(o, m.vertices, m.normals, m.colors, m.uv, m.uv2, m.triangles, $"{at}, chunk {cx},{cz}");
            }
            if (ch.RingMode) Assert.AreEqual(0, undrawn, at + ": every chunk is drawn");
            return pts;
        }
        static GroundChunks Draw(GroundData d, LookSettings look, bool hide, bool ring = false)
        {
            var ch = new GameObject("chunks").AddComponent<GroundChunks>(); ch.RedrawEps = 0f; if (hide) ch.HideUnder = Hidden; if (ring) { ch.RingNear = 500f; ch.RingFar = 600f; } // the ring draws the chunks a shift brings in
            ch.Build(d, 5f, look, new Material(Shader.Find("Hidden/InternalErrorShader"))); Assert.AreEqual(10, ch.CellsPerChunk); return ch;
        }
        static void RedrawAll(GroundChunks ch, GroundData d) { d.MarkSnowChanged(0, 0, d.Nx - 1, d.Nz - 1); ch.Flush(); }
        static void Refill(GroundData d, int di, int dj, int oi, int oj) // the points a shift brought in; oi, oj = the window's whole move
        {
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) if (!d.InRange(i + di, j + dj)) Put(d, i, j, i + oi, j + oj);
        }

        [Test] public void TheFillGivesTheOldMeshAtEveryPoint([Values("game", "old edge", "old drawing", "reach 1", "reach 3", "no look")] string mode)
        {
            int wide = GroundChunks.EdgeWide;
            try
            {
                GroundChunks.OldEdge = mode == "old edge"; GroundChunks.OldDrawing = mode == "old drawing"; GroundChunks.EdgeWide = mode == "reach 1" ? 1 : mode == "reach 3" ? 3 : wide;
                var look = mode == "no look" ? null : new LookSettings(); var d = Make(47, 39); Marks(d); int pts = 0;
                var a = new GroundChunks.MeshArrays(); // reused, as the game does; sizes 10 and 7 (corners off the chunk grid), short ends at the grid's edge
                foreach (int n in new[] { 10, 7, 64 }) for (int j = 0; j < d.Nz - 1; j += n) for (int i = 0; i < d.Nx - 1; i += n)
                {
                    var o = OldFill(d, look, i, j, n, new GroundChunks.MeshArrays()); GroundChunks.FillChunkArrays(d, look, i, j, n, a);
                    Assert.AreEqual(o.VertexCount, a.VertexCount); Assert.AreEqual(o.IndexCount, a.IndexCount);
                    pts += Compare(o, a.Vertices, a.Normals, a.Colors, a.Cover, a.Bend, a.Triangles, $"{mode}, {n} from {i},{j}");
                }
                TestContext.WriteLine($"{mode}: {pts} points the same");
            }
            finally { GroundChunks.OldEdge = GroundChunks.OldDrawing = false; GroundChunks.EdgeWide = wide; }
        }

        [TestCase(false)] [TestCase(true)]
        public void TheDrawnChunksStayTheOldOnesThroughMarksAndShifts(bool hide)
        {
            var look = new LookSettings(); var d = Make(47, 39); var ch = Draw(d, look, hide, true);
            try
            {
                int pts = CompareDrawn(ch, d, look, "built"); Marks(d); ch.Flush(); pts += CompareDrawn(ch, d, look, "tracks, hole, water");
                int oi = 0, oj = 0; // whole chunks one way, back over it, both ways at once; then a step that is no whole chunk
                foreach (var (di, dj) in new[] { (10, 0), (-20, 10), (10, -20), (3, -4) })
                {
                    d.Shift(di, dj); oi += di; oj += dj; Refill(d, di, dj, oi, oj); ch.UpdateRing(true); RedrawAll(ch, d); pts += CompareDrawn(ch, d, look, $"shift {di},{dj}");
                    d.PackSnow(12, 12, 0.1f, 0.5f); d.ChangeGround(20, 20, -0.4f); ch.Flush(); pts += CompareDrawn(ch, d, look, $"marks after shift {di},{dj}");
                }
                TestContext.WriteLine($"hidden points {hide}: {pts} points the same");
            }
            finally { Object.DestroyImmediate(ch.gameObject); }
        }

        // a track on the snow does not make the colour again; a new kind of ground does, in each chunk that reads it and no other
        [Test] public void TheKeptColourIsMadeAgainWhenTheKindChanges()
        {
            var look = new LookSettings(); var d = Make(41, 41); var ch = Draw(d, look, false);
            try
            {
                Assert.AreEqual(1, ch.ColoursMade(1, 1), "made once at the build");
                for (int k = 0; k < 5; k++) { d.PackSnow(15, 15, 0.02f, 0.5f); d.ChangeGround(14, 14, -0.1f); ch.Flush(); }
                Assert.AreEqual(1, ch.ColoursMade(1, 1), "tracks and digging leave the kept colour");
                void Turn(int i, int j) { var k = d.KindAt(i, j) == GroundKind.Rock ? GroundKind.Ice : GroundKind.Rock; d.SetGenerated(i, j, d.BaseGroundAt(i, j), 0f, k, 0.2f); } // no event: the generator's way
                Turn(15, 15); RedrawAll(ch, d);
                Assert.AreEqual(2, ch.ColoursMade(1, 1), "a kind inside changed"); Assert.AreEqual(1, ch.ColoursMade(2, 2), "not this chunk's"); CompareDrawn(ch, d, look, "kind inside");
                Turn(21, 15); RedrawAll(ch, d); // one point past chunk 1's last vertex (20): its edge colour reads it
                Assert.AreEqual(3, ch.ColoursMade(1, 1), "a kind one point outside changed"); Assert.AreEqual(2, ch.ColoursMade(2, 1)); CompareDrawn(ch, d, look, "kind beside");
            }
            finally { Object.DestroyImmediate(ch.gameObject); }
        }

        // after a shift a chunk's colour is its new land's: moved with it where the land only changed slot, made again where the land is new
        [Test] public void TheKeptColourFollowsAShift()
        {
            var look = new LookSettings(); var d = Make(41, 41); var ch = Draw(d, look, false);
            try
            {
                d.Shift(10, 0); Refill(d, 10, 0, 10, 0); RedrawAll(ch, d); CompareDrawn(ch, d, look, "shift");
                Assert.AreEqual(1, ch.ColoursMade(1, 1), "the same land one slot on: kept");
                // the slot that stood at the window's edge now has a neighbour: its edge colour is made again
                Assert.AreEqual(2, ch.ColoursMade(2, 1), "the old edge of the window");
            }
            finally { Object.DestroyImmediate(ch.gameObject); }
        }

        [Test] public void TheKeptColourIsMadeAgainWhenTheLookChanges()
        {
            var look = new LookSettings(); var d = Make(41, 41); var ch = Draw(d, look, false);
            try { look.rock = new Color(0.9f, 0.1f, 0.2f); RedrawAll(ch, d); Assert.AreEqual(2, ch.ColoursMade(1, 1)); CompareDrawn(ch, d, look, "new rock colour"); }
            finally { Object.DestroyImmediate(ch.gameObject); }
        }

        // off in the game: nothing sets it but a measuring run
        [Test] public void ThePartTimersAreOffAndChangeNothing()
        {
            var look = new LookSettings(); var d = Make(41, 41); var ch = Draw(d, look, true);
            try { Assert.IsFalse(ch.TimeParts); ch.TimeParts = true; Marks(d); int waits = ch.Waiting; Assert.Greater(waits, 2); ch.FlushBudget(); Assert.AreEqual(waits, ch.LastWaiting, "the count before the redraws"); CompareDrawn(ch, d, look, "timers on"); }
            finally { Object.DestroyImmediate(ch.gameObject); }
        }

        // no limit here (a time in a test depends on the PC): it prints what one 32 m chunk's sums cost, old and new
        [Test] public void PrintTheCost()
        {
            var look = new LookSettings(); var d = Make(200, 200); Marks(d); var a = new GroundChunks.MeshArrays(); var kept = new GroundChunks.KeptColour(); double was = 1e9, now = 1e9;
            for (int k = 0; k < 40; k++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); OldFill(d, look, 64, 64, 64, a); was = System.Math.Min(was, sw.Elapsed.TotalMilliseconds);
                sw.Restart(); GroundChunks.FillChunkArrays(d, look, 64, 64, 64, a, kept); now = System.Math.Min(now, sw.Elapsed.TotalMilliseconds);
            }
            TestContext.WriteLine($"the sums of one 32 m chunk, best of 40: {was:0.00} ms was, {now:0.00} ms is"); Assert.AreEqual(1, kept.Made);
        }
    }
}
