using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // GroundChunks redraws only the touched part of a piece: what it draws must be what a whole redraw gives, number for number
    public class PartRedrawTests
    {
        static GroundData Land(int n)
        {
            var g = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                g.SetGenerated(i, j, Mathf.Sin(i * 0.3f) * Mathf.Cos(j * 0.2f), 0.4f, (i + j) % 7 == 0 ? GroundKind.Rock : GroundKind.FrozenSoil);
            return g;
        }
        static GroundChunks Make(GroundData g, List<GameObject> made, float size = 5f)
        {
            var go = new GameObject("chunks"); made.Add(go); var ch = go.AddComponent<GroundChunks>();
            ch.Build(g, size, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader")));
            return ch;
        }
        static void Clean(List<GameObject> made) { foreach (var go in made) Object.DestroyImmediate(go); }

        // Coder 3's exception (GroundChunks.cs:214, a death far from camp): a piece at the window's edge remembers fewer points than
        // one further in; after a shift it is further in, and the next box mark read past the end of what it remembers
        [TestCase(10, 0)] [TestCase(-10, 0)] [TestCase(0, 10)] [TestCase(0, -10)] [TestCase(-10, -10)]
        public void ABoxMarkAfterAShiftReadsNoPointItNeverRemembered(int di, int dj)
        {
            var made = new List<GameObject>();
            try
            {
                var g = Land(41); var ch = Make(g, made);
                g.Shift(di, dj);
                Assert.DoesNotThrow(() => g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1));
                ch.Flush();
            }
            finally { Clean(made); }
        }

        // Coder 2's case (IndexOutOfRange 406 times out of Recheck): a jump of 1 km in one shift, then the ring and the far recheck.
        // 64 pieces: the pieces drawn at the window's edge stay in it, 1 km further in. 16 (the game's window): every piece leaves.
        [TestCase(64, -1, 0)] [TestCase(64, 1, 0)] [TestCase(64, 0, -1)] [TestCase(64, 0, 1)] [TestCase(64, -1, -1)] [TestCase(16, 1, 0)] [TestCase(16, -1, -1)]
        public void AOneKilometreJumpThenTheRecheckReadsNoPointItNeverRemembered(int pieces, int sx, int sz)
        {
            const float cell = 2f; const int per = 16, jump = 32 * per; int n = per * pieces + 1; // 32 m pieces, 1024 m
            var made = new List<GameObject>(); var look = new LookSettings();
            bool fog = RenderSettings.fog; var mode = RenderSettings.fogMode; float f0 = RenderSettings.fogStartDistance, f1 = RenderSettings.fogEndDistance;
            try
            {
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 5f; RenderSettings.fogEndDistance = 9000f; // the recheck only runs in a fog; every piece nearer than its end
                System.Action<GroundData> land = d => { for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.4f, GroundKind.FrozenSoil); }; // flat: on rough land the misread points differ at once and the compare stops before it runs off the end
                var g = new GroundData(Vector2.zero, n, n, cell); land(g);
                var go = new GameObject("chunks"); made.Add(go); var ch = go.AddComponent<GroundChunks>();
                float side = (n - 1) * cell; System.Func<int, float> at = s => s > 0 ? side - 1f : s < 0 ? 1f : side / 2f; // the edge on the side the window moves to
                ch.RingNear = 80f; ch.RingFar = 5000f; ch.Focus = new Vector3(at(sx), 0f, at(sz));
                ch.Build(g, per * cell, look, new Material(Shader.Find("Hidden/InternalErrorShader")));
                g.Shift(sx * jump, sz * jump); land(g); ch.Focus += new Vector3(sx * 200f, 0f, sz * 200f);
                Assert.DoesNotThrow(() => { for (int k = 0; k <= ch.ChunksX * ch.ChunksZ / ch.RecheckPerFrame + 1; k++) ch.Tick(); }, "a whole sweep of the recheck");
                Assert.DoesNotThrow(() => g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1));
                ch.Flush(); Same(ch, g, look, "after the jump");
            }
            finally { RenderSettings.fog = fog; RenderSettings.fogMode = mode; RenderSettings.fogStartDistance = f0; RenderSettings.fogEndDistance = f1; Clean(made); }
        }

        // every drawn piece against the plain whole fill, number for number (off = how far a height may be from it)
        static void Same(GroundChunks ch, GroundData g, LookSettings look, string when, float off = 0f)
        {
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++)
            {
                var f = ch.ChunkFilter(cx, cz); if (!f) continue; int i0 = cx * ch.CellsPerChunk, j0 = cz * ch.CellsPerChunk;
                var a = GroundChunks.ChunkArrays(g, look, i0, j0, ch.CellsPerChunk); var m = f.sharedMesh; int w = Mathf.Min(i0 + ch.CellsPerChunk, g.Nx - 1) - i0 + 1;
                var vs = m.vertices; var ns = m.normals; var uv = m.uv; var bend = m.uv2; var cs = m.colors; Assert.AreEqual(a.VertexCount, vs.Length, when);
                for (int v = 0; v < vs.Length; v++)
                {
                    int gi = i0 + v % w, gj = j0 + v / w;
                    if (ch.HideUnder != null && ch.HideUnder(gi, gj)) a.Vertices[v].y = Mathf.Min(g.FirmAt(gi, gj), g.GroundAt(gi, gj)) - GroundChunks.HiddenDrop;
                    if (off > 0f) { Assert.AreEqual(a.Vertices[v].y, vs[v].y, off, $"{when}: height at {gi},{gj}"); continue; }
                    if (a.Vertices[v] != vs[v] || a.Vertices[v].y != vs[v].y || a.Normals[v] != ns[v] || a.Cover[v] != uv[v] || a.Bend[v] != bend[v] || a.Colors[v] != cs[v])
                        Assert.Fail($"{when}: piece {cx},{cz} point {gi},{gj}: drawn {vs[v]} {ns[v]} {uv[v]} {bend[v]}, whole {a.Vertices[v]} {a.Normals[v]} {a.Cover[v]} {a.Bend[v]}");
                }
                if (off <= 0f) CollectionAssert.AreEqual(a.Triangles, m.triangles, when + ": triangles");
            }
        }

        // footprints, digging, packing, snowfall and shifts in a random order, the budgeted frames between them
        [TestCase(1, false, false)] [TestCase(2, false, false)] [TestCase(3, true, false)] [TestCase(4, true, false)] [TestCase(1, false, true)] [TestCase(3, true, true)]
        public void PartsDrawWhatAWholeRedrawDraws(int seed, bool firm, bool old)
        {
            GroundChunks.WholePieces = old;
            var made = new List<GameObject>(); SnowPrints pr = null;
            try
            {
                var g = Land(97); var look = new LookSettings(); var go = new GameObject("chunks"); made.Add(go); var ch = go.AddComponent<GroundChunks>();
                ch.SetCollideOnFirm(firm, false); ch.RedrawEps = 0f; // every change is drawn, so the two must be equal
                ch.Build(g, 16f, look, new Material(Shader.Find("Hidden/InternalErrorShader")));
                var po = new GameObject("prints"); made.Add(po); pr = po.AddComponent<SnowPrints>(); pr.Bind(g, ch, look, null);
                var rnd = new System.Random(seed); int parts = 0, shifts = 0;
                for (int step = 0; step < 400; step++)
                {
                    float x = g.Origin.x + 1f + (float)rnd.NextDouble() * 46f, z = g.Origin.y + 1f + (float)rnd.NextDouble() * 46f; g.Nearest(x, z, out int i, out int j);
                    int what = rnd.Next(100);
                    if (what < 40) { pr.PressDisc(x, z, 0.35f, g.SurfaceHeight(x, z) - 0.2f); g.PackSnow(i, j, 0.1f, 0.5f); }
                    else if (what < 60) g.ChangeGround(i, j, -0.3f);
                    else if (what < 75) g.AddSnow(i, j, (float)rnd.NextDouble() * 0.3f - 0.1f);
                    else if (what < 85) g.ShiftSnow(i, j, -0.05f, 0.05f);
                    else if (what < 97) { for (int b = 0; b < 6; b++) for (int a = 0; a < 6; a++) g.AddSnowQuiet(i + a, j + b, 0.02f); g.MarkSnowChanged(i, j, i + 5, j + 5); }
                    else if (what < 99) { g.Shift(rnd.Next(2) == 0 ? 32 : -32, 0); shifts++; g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1); }
                    else { g.Shift(0, 7); shifts++; g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1); } // not whole pieces: they are redrawn before the prints moved their list (the old way too); the game only shifts whole pages
                    if (rnd.Next(3) == 0) { ch.Flush(); parts = ch.PartRebuilds; if (step % 5 == 0) Same(ch, g, look, "step " + step); }
                }
                ch.Flush(); Same(ch, g, look, "end");
                if (old) Assert.AreEqual(0, parts); else Assert.Greater(parts, 40, "parts were redrawn"); Assert.Greater(shifts, 0, "the window moved");
            }
            finally { GroundChunks.WholePieces = false; if (pr) pr.Clear(); Clean(made); }
        }

        // with the redraw threshold on, a change too small to redraw stays undrawn, as before: never further off than the threshold
        [Test]
        public void NothingIsFurtherOffThanTheThreshold()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Land(97); var look = new LookSettings(); var ch = Make(g, made, 16f); var rnd = new System.Random(7);
                for (int step = 0; step < 300; step++)
                {
                    int i = rnd.Next(1, 90), j = rnd.Next(1, 90);
                    if (step % 3 == 0) { for (int b = 0; b < 97; b++) for (int a = 0; a < 97; a++) g.AddSnowQuiet(a, b, 0.0007f); g.MarkSnowChanged(0, 0, 96, 96); }
                    else g.ChangeGround(i, j, -0.1f);
                    ch.Flush(); if (step % 10 == 0) Same(ch, g, look, "step " + step, ch.RedrawEps + 1e-4f);
                }
                Assert.Greater(ch.PartRebuilds, 50);
                Assert.Greater(ch.CompareKept(out float gap, out int over, out _, out _), 0); Assert.AreEqual(0, over, "gap " + gap);
            }
            finally { Clean(made); }
        }

        [Test]
        public void TheOldWayRedrawsWholePieces()
        {
            var made = new List<GameObject>();
            try
            {
                GroundChunks.WholePieces = true;
                var g = Land(97); var look = new LookSettings(); var ch = Make(g, made, 16f);
                for (int k = 0; k < 20; k++) { g.ChangeGround(10 + k, 40, -0.2f); ch.Flush(); }
                Assert.AreEqual(0, ch.PartRebuilds); Same(ch, g, look, "old way");
                GroundChunks.WholePieces = false;
                for (int k = 0; k < 20; k++) { g.ChangeGround(10 + k, 42, -0.2f); ch.Flush(); }
                Assert.Greater(ch.PartRebuilds, 10); Same(ch, g, look, "back to parts");
            }
            finally { GroundChunks.WholePieces = false; Clean(made); }
        }

        // another look, or a finer layer taken away, is drawn whole at the next redraw
        [Test]
        public void AnotherLookIsDrawnWhole()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Land(97); var look = new LookSettings(); var go = new GameObject("chunks"); made.Add(go); var ch = go.AddComponent<GroundChunks>();
                ch.Build(g, 64f, look, new Material(Shader.Find("Hidden/InternalErrorShader"))); ch.HideUnder = (i, j) => i == 20 && j == 20;
                for (int k = 0; k < 5; k++) { g.ChangeGround(10 + k, 40, -0.2f); ch.Flush(); }
                look.rock = Color.red; ch.HideUnder = null; g.ChangeGround(10, 10, -0.2f); ch.Flush(); Same(ch, g, look, "another look");
            }
            finally { Clean(made); }
        }
    }
}
