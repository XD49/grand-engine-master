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

        // GATES-3: a sliced step sends its marks a few a call, the same boxes as the step in one call, each once
        [Test]
        public void ASlicedStepSpreadsItsMarks()
        {
            var ga = Ground(121, 0.3f); var fa = new SnowField(ga, 2, 10f); fa.SetFocus(new Vector3(30f, 0f, 30f)); var whole = new HashSet<string>();
            ga.RegionChanged += (a, b, c, d) => whole.Add($"{a},{b},{c},{d}");
            fa.Step(Drift, new TrackSettings(), 2f, Wind, 14f, 2e-5f, 0.01f);
            var gb = Ground(121, 0.3f); var fb = new SnowField(gb, 2, 10f); fb.SetFocus(new Vector3(30f, 0f, 30f)); var seen = new HashSet<string>(); int now = 0, dup = 0, most = 0, calls = 0;
            gb.RegionChanged += (a, b, c, d) => { now++; if (!seen.Add($"{a},{b},{c},{d}")) dup++; };
            fb.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f);
            for (bool done = false; !done;) { now = 0; done = fb.WorkStep(2); most = Mathf.Max(most, now); if (now > 0) { calls++; Assert.IsTrue(done || fb.Showing, "marks only once the snow is all put back"); } }
            Debug.Log($"GATES-3 marks: {seen.Count} boxes over {calls} calls, {most} at most in one");
            Assert.LessOrEqual(most, 2 * SnowField.MarksPerUnit); Assert.Greater(calls, 1); Assert.AreEqual(0, dup); Assert.IsTrue(whole.SetEquals(seen), "the same boxes"); Assert.AreEqual(0, fb.MarksWaiting);
            for (int n = 0; n < ga.LooseLayer.Length; n++) Assert.AreEqual(ga.LooseLayer[n], gb.LooseLayer[n], 0f, "point " + n);
        }

        // GATES-3: cells that are current are not caught up (nor marked) again: the clock is a float, the fall a double
        [Test]
        public void ACurrentCellIsNotCaughtUpAgain()
        {
            var f = new SnowField(Ground(121, 0.3f), 2); Assert.IsTrue(f.WholeGrid); int c0 = f.CaughtUp;
            for (int k = 0; k < 20; k++) f.Step(Drift, new TrackSettings(), 7f, Wind, 0f, 0.031f / 3600f, 0.01f);
            Assert.Greater(f.Fallen, 0); Assert.AreEqual(c0, f.CaughtUp);
        }

        // GATES-3: a window that moves onto snow far behind brings only the land round him up to date at once; the rest comes with the next
        // step, spread, and the snow is the same to the last digit as when all of it was brought up to date before the step
        [Test]
        public void AMovedWindowCatchesUpWithTheNextStep()
        {
            SnowField Made(out GroundData g) { g = Ground(301, 0.3f); var f = new SnowField(g, 2, 30f); f.SetFocus(new Vector3(30f, 0f, 30f)); for (int k = 0; k < 5; k++) f.Step(Drift, new TrackSettings(), 60f, Wind, 0f, 0.03f / 3600f, 0.01f); return f; }
            var fa = Made(out var ga); var fb = Made(out var gb); var to = new Vector3(110f, 0f, 110f);
            fa.CatchUpSome(fa.LatticeX * fa.LatticeZ, 0f); fa.SetFocus(to); // the old way: all of it current before the step
            int all = 0; for (int z = 0; z < fa.Drift.Nz; z++) all += fa.Drift.Nx;
            int now = 0, most = 0; var got = new HashSet<(int, int)>(); gb.RegionChanged += (a, b, c, d) => { now++; for (int j = b; j <= d; j++) for (int i = a; i <= c; i++) got.Add((i, j)); };
            int c0 = fb.CaughtUp; var was = (float[])gb.LooseLayer.Clone(); fb.SetFocus(to); int atOnce = fb.CaughtUp - c0;
            Assert.AreEqual(ga.LooseLayer[ga.Index(220, 220)], gb.LooseLayer[gb.Index(220, 220)], 0f, "the snow under him is current at once");
            Assert.Greater(atOnce, 0); Assert.Less(atOnce, all / 2); Assert.AreEqual(atOnce, now, "and marked at once");
            fa.Step(Drift, new TrackSettings(), 2f, Wind, 14f, 2e-5f, 0.01f);
            fb.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f); for (bool done = false; !done;) { now = 0; done = fb.WorkStep(2); if (fb.Showing) most = Mathf.Max(most, now); }
            fb.CatchUpSome(fb.LatticeX * fb.LatticeZ, 0f); fa.CatchUpSome(fa.LatticeX * fa.LatticeZ, 0f); while (fb.MarksWaiting > 0) fb.CatchUpSome(0, 0f);
            float worst = 0f; int unmarked = 0; for (int n = 0; n < ga.LooseLayer.Length; n++) { worst = Mathf.Max(worst, Mathf.Abs(ga.LooseLayer[n] - gb.LooseLayer[n])); if (Mathf.Abs(gb.LooseLayer[n] - was[n]) > 0.01f && !got.Contains((n % gb.Nx, n / gb.Nx))) unmarked++; }
            Debug.Log($"GATES-3 moved window: {atOnce} of {all} cells at once, {most} boxes at most in one call while showing, snow differs by {worst * 1000f:0.0000} mm at most, {unmarked} points changed over 10 mm and not marked");
            Assert.LessOrEqual(most, 2 * SnowField.MarksPerUnit); Assert.Less(worst, 1e-6f); Assert.AreEqual(0, unmarked);
        }

        // the world shifts while the marks go out: the rest are sent after it, over the same land (the land's points are renumbered)
        [TestCase(16, 0)] [TestCase(-16, 32)] [TestCase(3, -5)]
        public void AShiftTakesTheWaitingMarksWithIt(int di, int dj)
        {
            HashSet<(int, int)> Cells(bool shift, out int before)
            {
                var g = Ground(121, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(30f, 0f, 30f)); var got = new HashSet<(int, int)>(); int oi = 0, oj = 0, sends = 0;
                g.RegionChanged += (a, b, c, d) => { for (int j = b; j <= d; j++) for (int i = a; i <= c; i++) got.Add((i + oi, j + oj)); };
                f.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f); while (!f.Showing) f.WorkStep(1); f.WorkStep(3); before = got.Count; Assert.IsTrue(f.Showing);
                if (shift) { oi = di; oj = dj; g.Shift(di, dj); Assert.IsFalse(f.Stepping); Assert.AreEqual(0f, f.TakeAbortedDt()); int n = 0; do { int w = f.MarksWaiting; f.CatchUpSome(0, 0.01f); if (di % 2 == 0 && dj % 2 == 0) { sends++; Assert.LessOrEqual(w - f.MarksWaiting, SnowField.MarksPerCall, "spread after a shift"); } } while (f.MarksWaiting > 0 && ++n < 100); if (di == 16) Assert.Greater(sends, 1); Assert.AreEqual(0, f.MarksWaiting); }
                else while (!f.WorkStep(1)) { }
                return got;
            }
            var whole = Cells(false, out int b0); var moved = Cells(true, out int b1); Assert.AreEqual(b0, b1); Assert.Greater(moved.Count, b1);
            whole.RemoveWhere(p => p.Item1 - di < 0 || p.Item2 - dj < 0 || p.Item1 - di > 120 || p.Item2 - dj > 120);
            int missed = 0; foreach (var p in whole) if (!moved.Contains(p)) missed++;
            Debug.Log($"GATES-3 shift {di},{dj}: {whole.Count} changed points still on the grid, {missed} not marked");
            Assert.AreEqual(0, missed, "changed points left unmarked by the shift");
        }

        // a step dropped while its snow is put back: every cell has the snowfall once, whatever dropped it
        [TestCase("move")] [TestCase("wall")] [TestCase("unwall")] [TestCase("shift")]
        public void AStepDroppedWhilePuttingBackSnowsOnce(string by)
        {
            const float fall = 1e-3f, dt = 2f; int rows = 0; var under = new HashSet<int>(); // under: the ground the wall taken away stood on
            float[] Run(bool drop)
            {
                var g = Ground(121, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(30f, 0f, 30f));
                int id = by == "unwall" ? f.SetWall(new Vector3(30f, 0f, 30f), 0f, 4f, 0.5f, 5f) : 0; double was = f.Fallen;
                f.BeginStep(Drift, dt, Vector2.zero, 0f, fall, 0.01f); while (f.Fallen == was) f.WorkStep(1);
                if (drop) { f.WorkStep(5); Assert.IsTrue(f.Stepping && !f.Showing); rows++; } else while (!f.WorkStep(1)) { }
                if (by == "move") f.SetFocus(new Vector3(42f, 0f, 30f)); else if (by == "wall") f.SetWall(new Vector3(30f, 0f, 30f), 0f, 4f, 0.5f, 5f); else if (by == "unwall") { for (int n = 0; n < 121 * 121; n++) if (f.WallAt(n)) under.Add(n); f.RemoveWall(id); } else g.Shift(16, 0);
                Assert.IsFalse(f.Stepping);
                f.BeginStep(Drift, dt + f.TakeAbortedDt(), Vector2.zero, 0f, fall, 0.01f); while (!f.WorkStep(1)) { }
                f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f); return f.DepthSnapshot();
            }
            var whole = Run(false); var cut = Run(true); Assert.AreEqual(1, rows); float most = 0f; int off = 0, foot = 0;
            for (int n = 0; n < whole.Length; n++) { float d = Mathf.Abs(cut[n] - whole[n]); most = Mathf.Max(most, d); if (d <= fall * dt * 0.1f) continue; if (under.Contains(n) && d < fall * dt * 1.01f) foot++; else off++; }
            Debug.Log($"GATES-3 dropped while putting back ({by}): {off} of {whole.Length} points off by more than a tenth of a step's snowfall, {most * 1000f:0.000} mm at most (a step's fall is {fall * dt * 1000f:0.0} mm); {foot} of the {under.Count} points the wall stood on got that step's snow");
            Assert.AreEqual(0, off, "points with the step's snowfall twice, or without it");
        }

        // a window move while the marks go out: they go out over the next calls, none lost; the step's snow stays, its time is not given to the next step too
        [Test]
        public void AStepDroppedWhileShowingIsDone()
        {
            var g = Ground(121, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(30f, 0f, 30f));
            f.BeginStep(Drift, 2f, Wind, 14f, 2e-5f, 0.01f); while (!f.Showing) f.WorkStep(1);
            Assert.Greater(f.MarksWaiting, SnowField.MarksPerUnit); f.WorkStep(1); Assert.IsTrue(f.Showing);
            f.SetFocus(new Vector3(45f, 0f, 30f));
            Assert.IsFalse(f.Stepping); int left = f.MarksWaiting; Assert.Greater(left, 0); f.CatchUpSome(0, 0.01f); Assert.AreEqual(Mathf.Max(0, left - SnowField.MarksPerCall), f.MarksWaiting); Assert.AreEqual(0f, f.TakeAbortedDt(), "no time given twice"); Assert.AreEqual(2f, f.TakeWrittenDt(), 1e-6f, "its melt time is still there, once"); Assert.AreEqual(0f, f.TakeWrittenDt());
        }
    }
}
