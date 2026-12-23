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
