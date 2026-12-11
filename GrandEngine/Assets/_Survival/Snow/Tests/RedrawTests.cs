using System.Collections.Generic;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // PERF-1 (a): the drift's redraw marks. Drawing only: the snow amounts are what they were; a chunk is rebuilt once its drawn
    // surface has moved more than RedrawEps since it was built (small changes add up); a band cell is marked once a step.
    public class RedrawTests
    {
        static GroundData Ground(int n, float snow)
        {
            var g = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                g.SetGenerated(i, j, 0.8f * Mathf.Sin(i * 0.05f) * Mathf.Cos(j * 0.04f), snow, GroundKind.FrozenSoil);
            return g;
        }
        static GroundChunks Chunks(GroundData g, float eps, List<GameObject> made)
        {
            var go = new GameObject("chunks"); made.Add(go);
            var ch = go.AddComponent<GroundChunks>(); ch.RedrawEps = eps;
            ch.Build(g, 8f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader")));
            return ch;
        }
        static void Clean(List<GameObject> made) { foreach (var go in made) Object.DestroyImmediate(go); }
        static readonly DriftSettings Drift = new DriftSettings();
        static readonly Vector2 Wind = new Vector2(1f, 0.35f).normalized;

        // sliced steps with wind and snowfall, the window moving, the slow catch-up running: like SnowRig, frame by frame
        static int Run(GroundData g, GroundChunks ch, int frames, float stepS = 2f)
        {
            var f = new SnowField(g, 2, 10f); int rebuilt = 0;
            for (int t = 0; t < frames; t++)
            {
                f.SetFocus(new Vector3(30f + t * 0.15f, 0f, 30f));
                if (!f.Stepping) f.BeginStep(Drift, stepS, Wind, 14f, 2e-5f, 0.01f);
                f.WorkStep(6); f.CatchUpSome(40, 0.01f);
                if (ch) { int r = ch.Rebuilds; ch.Flush(); rebuilt += ch.Rebuilds - r; }
            }
            return rebuilt;
        }

        [Test]
        public void TheSnowIsExactlyWhatItWasWithoutTheFilter()
        {
            var made = new List<GameObject>();
            try
            {
                var ga = Ground(121, 0.3f); var gb = Ground(121, 0.3f); var gc = Ground(121, 0.3f);
                Run(ga, Chunks(ga, 0.003f, made), 300); Run(gb, Chunks(gb, 0f, made), 300); Run(gc, null, 300);
                for (int n = 0; n < ga.LooseLayer.Length; n++)
                {
                    Assert.AreEqual(gc.LooseLayer[n], ga.LooseLayer[n], 0f, "loose, point " + n);
                    Assert.AreEqual(gb.LooseLayer[n], ga.LooseLayer[n], 0f, "loose against the old marking, point " + n);
                    Assert.AreEqual(gc.PackedLayer[n], ga.PackedLayer[n], 0f, "packed, point " + n);
                }
            }
            finally { Clean(made); }
        }

        [Test]
        public void SteadyWindRebuildsFewerChunks()
        {
            var made = new List<GameObject>();
            try
            {
                var ga = Ground(121, 0.3f); var gb = Ground(121, 0.3f);
                // long steps (a sped-up clock): enough drift that some of it must still show
                int filtered = Run(ga, Chunks(ga, 0.003f, made), 300, 60f), old = Run(gb, Chunks(gb, 0f, made), 300, 60f);
                Debug.Log($"PERF-1 redraw test: 300 frames of wind, rebuilds old {old}, filtered {filtered}");
                Assert.Greater(old, 0); Assert.Greater(filtered, 0, "a drift that adds up still shows");
                Assert.Less(filtered, old * 0.6f, "the filter skips the sub-threshold redraws");
            }
            finally { Clean(made); }
        }

        // a slow drift, 1 mm a time: nothing redrawn until it adds up past 3 mm; then the chunk shows the whole of it
        [Test]
        public void ASlowDriftShowsOncePastTheThreshold()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Ground(41, 0.3f); var ch = Chunks(g, 0.003f, made); ch.Flush();
                int i = 5, j = 5;
                for (int k = 1; k <= 3; k++)
                {
                    g.LooseLayer[g.Index(i, j)] += 0.001f; g.MarkSnowChanged(i, j, i, j);
                    Assert.AreEqual(0, ch.Waiting, k + " mm: under the threshold, not redrawn yet");
                }
                g.LooseLayer[g.Index(i, j)] += 0.001f; g.MarkSnowChanged(i, j, i, j);
                Assert.Greater(ch.Waiting, 0, "4 mm in all: past 3 mm, redrawn");
                ch.Flush();
                var mesh = ch.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh; var vs = mesh.vertices;
                int w = ch.CellsPerChunk + 1;
                Assert.AreEqual(g.SurfaceAt(i, j), vs[j * w + i].y, 1e-6f, "the drawn surface is the whole 4 mm, not the last 1 mm");
                // the ring: a point just outside a chunk (its normals read it) still counts for that chunk
                g.LooseLayer[g.Index(ch.CellsPerChunk + 1, 3)] += 0.01f; g.MarkSnowChanged(ch.CellsPerChunk + 1, 3, ch.CellsPerChunk + 1, 3);
                Assert.Greater(ch.Waiting, 1, "both the chunk and its neighbour whose ring holds the point");
                // a single-point edit (a foot, the shovel) is never held back
                ch.Flush(); g.AddSnow(20, 20, 0.0005f); Assert.Greater(ch.Waiting, 0, "one-point edits mark at once");
            }
            finally { Clean(made); }
        }

        // the fire's melt: the same snow taken as a point-by-point melt, its redraw held until it shows
        [Test]
        public void TheFireMeltTakesTheSameSnowAndRedrawsOnceItShows()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Ground(41, 0.3f); var h = Ground(41, 0.3f); var ch = Chunks(g, 0.003f, made); ch.Flush();
                var f = new SnowField(g, 2); var fh = new SnowField(h, 2);
                float v1 = f.Melt(6f, 6f, 1f, 0.001f);
                Assert.AreEqual(0, ch.Waiting, "1 mm melted: not redrawn yet");
                float v2 = f.Melt(6f, 6f, 1f, 0.004f);
                Assert.Greater(ch.Waiting, 0, "5 mm in all: redrawn");
                // the same melt done the old way, point by point (AddSnow): the same snow
                float r = 1f, m = 0.005f, a = h.Cell * h.Cell, vol = 0f;
                for (int j = 0; j < h.Nz; j++) for (int i = 0; i < h.Nx; i++)
                {
                    float dx = i * h.Cell - 6f, dz = j * h.Cell - 6f, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > r) continue;
                    float w = Mathf.SmoothStep(0f, 1f, 1f - d / r);
                    float t1 = Mathf.Min(h.SnowAt(i, j), 0.001f * Mathf.Clamp01(w / 0.3f)); if (t1 > 0f) vol -= h.AddSnow(i, j, -t1) * a;
                    float t2 = Mathf.Min(h.SnowAt(i, j), 0.004f * Mathf.Clamp01(w / 0.3f)); if (t2 > 0f) vol -= h.AddSnow(i, j, -t2) * a;
                }
                Assert.AreEqual(vol, v1 + v2, 1e-6f, "melted volume");
                for (int n = 0; n < g.LooseLayer.Length; n++) Assert.AreEqual(h.LooseLayer[n], g.LooseLayer[n], 0f, "point " + n);
            }
            finally { Clean(made); }
        }

        // one drift step marks each box once (the band's catch-up, supply sum and take used to mark it two or three times)
        [Test]
        public void AStepMarksEachBoxOnce()
        {
            var g = Ground(121, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(30f, 0f, 30f));
            var seen = new HashSet<long>(); int dup = 0, marks = 0;
            g.RegionChanged += (a, b, c, d) => { marks++; if (!seen.Add(((long)a << 48) | ((long)b << 32) | ((long)c << 16) | (long)d)) dup++; };
            f.Step(Drift, new TrackSettings(), 2f, Wind, 14f, 2e-5f, 0.01f);
            Assert.Greater(marks, 0);
            Assert.AreEqual(0, dup, "no box marked twice in one step");
            Assert.AreEqual(0, f.MarksWaiting, "all sent when the step is done");
        }

        // DRIFT-A: a sliced step sends its redraw marks a slice at a time at its end: every mark arrives, in the same order as the
        // whole step sends them, none twice, never more than MarksPerUnit in one unit, and the step is done only once all are sent
        [Test]
        public void SlicedStepSendsAllMarksInOrderOnce()
        {
            var ga = Ground(121, 0.3f); var fa = new SnowField(ga, 2, 10f); fa.SetFocus(new Vector3(30f, 0f, 30f));
            var gb = Ground(121, 0.3f); var fb = new SnowField(gb, 2, 10f); fb.SetFocus(new Vector3(30f, 0f, 30f));
            var whole = new List<long>(); var sliced = new List<long>(); int inUnit = 0, mostInUnit = 0;
            long Key(int a, int b, int c, int d) => ((long)a << 48) | ((long)b << 32) | ((long)c << 16) | (long)d;
            ga.RegionChanged += (a, b, c, d) => whole.Add(Key(a, b, c, d));
            gb.RegionChanged += (a, b, c, d) => { sliced.Add(Key(a, b, c, d)); inUnit++; };
            fa.Step(Drift, new TrackSettings(), 2f, Wind, 14f, 2e-5f, 0.01f);
            fb.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f); int units = 0; bool done = false;
            while (!done && units < 100000) { inUnit = 0; done = fb.WorkStep(1); units++; mostInUnit = Mathf.Max(mostInUnit, inUnit); if (!done) Assert.IsTrue(fb.Stepping); }
            Assert.IsTrue(done, "the step ends");
            Assert.Greater(whole.Count, SnowField.MarksPerUnit, "enough marks to need several slices");
            CollectionAssert.AreEqual(whole, sliced, "the same marks, in the same order");
            Assert.AreEqual(sliced.Count, new HashSet<long>(sliced).Count, "none twice");
            Assert.LessOrEqual(mostInUnit, SnowField.MarksPerUnit, "at most one slice of marks a unit");
            Assert.AreEqual(0, fb.MarksWaiting);
            for (int n = 0; n < ga.LooseLayer.Length; n++) Assert.AreEqual(ga.LooseLayer[n], gb.LooseLayer[n], 0f, "the snow itself, point " + n);
        }

        // DRIFT-A: a step stopped while its marks are going out (the window moved) sends the rest at once and is not counted as
        // an aborted step (its snow is all written: re-running its time would drift it twice)
        [Test]
        public void AbortDuringMarksSendsTheRestAndKeepsTheStep()
        {
            var g = Ground(121, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(30f, 0f, 30f));
            var got = new List<long>(); g.RegionChanged += (a, b, c, d) => got.Add(((long)a << 48) | ((long)b << 32) | ((long)c << 16) | (long)d);
            f.TakeAbortedDt(); f.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f);
            int guard = 0; while (!f.SendingMarks && f.Stepping && guard++ < 100000) f.WorkStep(1);
            Assert.IsTrue(f.SendingMarks, "the step reached its marks"); f.WorkStep(1);
            Assert.IsTrue(f.SendingMarks, "still sending after one slice");
            int waiting = f.MarksWaiting; Assert.Greater(waiting, 0, "marks left to send");
            int before = got.Count; f.AbortStep();
            Assert.IsFalse(f.Stepping); Assert.AreEqual(0, f.MarksWaiting);
            Assert.AreEqual(before + waiting, got.Count, "the rest sent at once");
            Assert.AreEqual(got.Count, new HashSet<long>(got).Count, "none twice");
            Assert.AreEqual(0f, f.TakeAbortedDt(), 0f, "not an aborted step");
        }
    }
}
