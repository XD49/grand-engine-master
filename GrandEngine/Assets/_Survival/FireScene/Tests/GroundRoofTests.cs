using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // ROOF-1, the ground (director 12-26): no snow falls on ground under a roof; the wind's snow and the snow that lay there are left alone
    public sealed class GroundRoofTests
    {
        const float Hour = 3600f, Fall = 0.03f / Hour; // 3 cm an hour
        readonly List<GameObject> made = new List<GameObject>();
        [TearDown] public void Away() { foreach (var g in made) if (g) Object.DestroyImmediate(g); made.Clear(); Physics.SyncTransforms(); }
        GameObject Slab(float x, float z, float wide, float deep) { var g = new GameObject("slab"); made.Add(g); g.AddComponent<BoxCollider>().size = new Vector3(wide, 0.1f, deep); g.transform.position = new Vector3(x, 6f, z); Physics.SyncTransforms(); return g; }
        static GroundData Hills(int n, bool flat = false)
        {
            var g = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) g.SetGenerated(i, j, flat ? 0f : 1.5f * Mathf.Sin(i * 0.11f) * Mathf.Cos(j * 0.07f), 0.3f, GroundKind.FrozenSoil);
            return g;
        }
        static void Fell(SnowField f, int hours, float wind = 0f) { var s = new DriftSettings { carryPerMs3 = 1e-5f }; for (int k = 0; k < hours * 10; k++) f.Step(s, new TrackSettings(), Hour / 10f, new Vector2(0.6f, 0.8f), wind, Fall); }

        // the Lead's condition 2: with no roof function, and with one that never says roof, the snow is the same to the last bit: snowfall, wind, a window that moves, the far ground that catches up
        [Test]
        public void WithNoRoofNothingChanges()
        {
            var ga = Hills(161); var gb = Hills(161); var a = new SnowField(ga, 2, 12f); var b = new SnowField(gb, 2, 12f); int asked = 0;
            Assert.IsNull(a.Roofed, "no roof function unless one is set"); Assert.IsNull(a.Drift.Grid.Covered, "no covered cells unless they are set"); b.Roofed = (x, z) => { asked++; return false; }; b.Drift.Grid.Covered = new bool[b.Drift.Nx * b.Drift.Nz];
            foreach (var at in new[] { new Vector3(20f, 0f, 20f), new Vector3(60f, 0f, 55f), new Vector3(30f, 0f, 40f) }) { a.SetFocus(at); b.SetFocus(at); Fell(a, 1, 9f); Fell(b, 1, 9f); }
            a.CatchUpSome(a.LatticeX * a.LatticeZ, 0f); b.CatchUpSome(b.LatticeX * b.LatticeZ, 0f); Assert.Greater(asked, 1000, "the function was never asked: the case proves nothing"); Assert.Greater(a.Total(), 0.31f * 161 * 161);
            for (int n = 0; n < ga.LooseLayer.Length; n++) if (ga.LooseLayer[n] != gb.LooseLayer[n]) Assert.Fail($"point {n}: {ga.LooseLayer[n]:R} without, {gb.LooseLayer[n]:R} with");
        }

        // one roof in the window, one far off: 3 hours at 3 cm; nothing lands under either, all of it beside them; the roof gone, snow lands there again
        [Test]
        public void NoSnowFallsOnGroundUnderARoofNearOrFar()
        {
            var g = Hills(241, true); var f = new SnowField(g, 2, 15f); var him = new Vector3(20f, 0f, 20f); f.SetFocus(him); var near = Slab(22f, 20f, 6f, 6f); Slab(95f, 95f, 6f, 6f);
            var r = new GroundRoof(new SnowOverhead(null)); int most = 0, frames = 0; r.Tick(f, him); while (r.Under < 36 && frames < 600) { int w = r.Looked; r.Tick(f, him); most = Mathf.Max(most, r.Looked - w); frames++; }
            Assert.LessOrEqual(most, GroundRoof.Looks, "looks in a frame"); int secondOf = frames; for (int k = 0; k < 400; k++) r.Tick(f, him);
            Fell(f, 3); float under = f.DepthAt(22f, 20f), beside = f.DepthAt(27f, 20f); f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f); float farUnder = f.DepthAt(95f, 95f), farBeside = f.DepthAt(103f, 95f);
            Debug.Log($"ROOF1 ground: {r.Under} cells of 1 m under a slab of 36 m2, all known after {secondOf} frames, at most {most} looks a frame; 3 h at 3 cm/h: under it {under * 100f:0.00} cm (30 before), beside it {beside * 100f:0.00}; far off {farUnder * 100f:0.00} and {farBeside * 100f:0.00}, {r.LookedFar} looks for the far ground");
            Assert.AreEqual(36, r.Under, 13, "the cells under it"); Assert.AreEqual(0.3f, under, 1e-4f); Assert.AreEqual(0.39f, beside, 1e-3f); Assert.AreEqual(0.3f, farUnder, 1e-4f); Assert.AreEqual(0.39f, farBeside, 1e-3f);
            Object.DestroyImmediate(near); Physics.SyncTransforms(); for (int k = 0; k < 60; k++) r.Tick(f, him); Fell(f, 1); Assert.AreEqual(0.33f, f.DepthAt(22f, 20f), 1e-3f, "the roof gone: it lands again (what fell before does not come after)");
        }

        // he walks off and the window follows: the roof stays with its ground, before a new look
        [Test]
        public void TheRoofStaysOverItsGroundWhenTheWindowMoves()
        {
            var g = Hills(321, true); var f = new SnowField(g, 2, 20f); var him = new Vector3(60f, 0f, 60f); f.SetFocus(him); Slab(66f, 62f, 6f, 6f); var r = new GroundRoof(new SnowOverhead(null)); for (int k = 0; k < 1200; k++) r.Tick(f, him); int was = r.Under, moves = f.WindowMoves;
            him.x += 14f; f.SetFocus(him); Assert.Greater(f.WindowMoves, moves, "the window did not move: the case proves nothing"); r.Tick(f, him);
            int wrong = 0; var c = f.Drift.Grid.Covered; for (int j = 0; j < f.Drift.Nz; j++) for (int i = 0; i < f.Drift.Nx; i++) { float x = (f.WinX0 + i) * 1f + 0.25f, z = (f.WinZ0 + j) * 1f + 0.25f; bool over = Mathf.Abs(x - 66f) < 3f && Mathf.Abs(z - 62f) < 3f; if (over != c[j * f.Drift.Nx + i]) wrong++; }
            Assert.Greater(was, 0); Assert.AreEqual(was, r.Under); Assert.AreEqual(0, wrong, "cells told wrongly right after the move");
        }

        // the GROUND's own window moves by whole pages (the Checker 12-27): the roof in it stays over its land, and land that comes in under a roof gets none of the snow fallen so far, land beside that roof all of it
        [TestCase(64, 0)] [TestCase(-64, 64)]
        public void TheRoofStaysOverItsGroundWhenTheGroundMoves(int di, int dj)
        {
            const int N = 257; var g = Hills(N, true); var f = new SnowField(g, 2, 12f); var him = new Vector3(64f, 0f, 64f); f.SetFocus(him); Slab(68f, 64f, 6f, 6f);
            var far = new Vector3(di > 0 ? 145f : -15f, 0f, dj > 0 ? 100f : 64f); Slab(far.x, far.z, 6f, 6f); var r = new GroundRoof(new SnowOverhead(null)); for (int k = 0; k < 600; k++) r.Tick(f, him); int was = r.Under; Fell(f, 2);
            Vector2 at0 = g.Origin; g.Shift(di, dj); Assert.AreEqual(di * 0.5f, g.Origin.x - at0.x, 1e-3f); for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int oi = i + di, oj = j + dj; if (oi < 0 || oj < 0 || oi >= N || oj >= N) g.SetGenerated(i, j, 0f, 0.3f, GroundKind.FrozenSoil); }
            f.SetFocus(him); r.Tick(f, him); int wrong = 0; var c = f.Drift.Grid.Covered; for (int j = 0; j < f.Drift.Nz; j++) for (int i = 0; i < f.Drift.Nx; i++) { float x = g.Origin.x + (f.WinX0 + i) + 0.25f, z = g.Origin.y + (f.WinZ0 + j) + 0.25f; if ((Mathf.Abs(x - 68f) < 3f && Mathf.Abs(z - 64f) < 3f) != c[j * f.Drift.Nx + i]) wrong++; }
            Assert.Greater(was, 0); Assert.AreEqual(was, r.Under); Assert.AreEqual(0, wrong, "cells told wrongly right after the ground moved");
            f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f); Fell(f, 1); Debug.Log($"ROOF1 ground moved by {di},{dj}: under the roof near him {f.DepthAt(68f, 64f) * 100f:0.00} cm (30 before), beside it {f.DepthAt(73f, 64f) * 100f:0.00}; land that came in, 2 h of snow at once: under its roof {f.DepthAt(far.x, far.z) * 100f:0.00}, beside it {f.DepthAt(far.x, far.z + 8f) * 100f:0.00}");
            Assert.AreEqual(0.3f, f.DepthAt(68f, 64f), 1e-4f); Assert.AreEqual(0.39f, f.DepthAt(73f, 64f), 1e-3f); Assert.AreEqual(0.3f, f.DepthAt(far.x, far.z), 1e-4f); Assert.AreEqual(0.36f, f.DepthAt(far.x, far.z + 8f), 1e-3f);
        }

        // a jump to land not known: the window's own catch-up looks at it all at once, and those answers are kept, so no cell counts as open until a second look (the Checker 12-27)
        [Test]
        public void AJumpKeepsWhatItLookedAt()
        {
            var g = Hills(401, true); var f = new SnowField(g, 2, 20f); var him = new Vector3(30f, 0f, 30f); f.SetFocus(him); Slab(160f, 150f, 6f, 6f); var r = new GroundRoof(new SnowOverhead(null)); for (int k = 0; k < 600; k++) r.Tick(f, him); Fell(f, 1);
            him = new Vector3(150f, 0f, 150f); int far0 = r.LookedFar; long t0 = r.TicksFar; f.SetFocus(him); int asked = r.LookedFar - far0; double ms = (r.TicksFar - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; r.Tick(f, him); int under = r.Under; Fell(f, 1);
            Debug.Log($"ROOF1 ground jump: {asked} looks in one frame, {ms:0.0} ms (in the editor, one slab in the world); {under} cells known under the roof in that frame; under it {f.DepthAt(160f, 150f) * 100f:0.00} cm, beside it {f.DepthAt(165f, 150f) * 100f:0.00}");
            Assert.AreEqual(f.Drift.Nx * f.Drift.Nz, asked); Assert.AreEqual(36, under, 13); Assert.AreEqual(0.3f, f.DepthAt(160f, 150f), 1e-4f); Assert.AreEqual(0.36f, f.DepthAt(165f, 150f), 1e-3f);
        }

        // a jump so long that the old window's land leaves the ground: the snow makes a NEW window, and the store must not start from empty then (the walk of 12-27: 0 of the hull's 50 cells were known)
        [Test]
        public void ALongJumpThatMakesANewWindowKeepsWhatItLookedAt()
        {
            const int N = 401; var g = Hills(N, true); var f = new SnowField(g, 2, 20f); var him = new Vector3(60f, 0f, 60f); f.SetFocus(him); Slab(230f, 70f, 6f, 6f); var r = new GroundRoof(new SnowOverhead(null)); for (int k = 0; k < 600; k++) r.Tick(f, him); Fell(f, 1); var was = f.Drift;
            // TRUNK-MERGE-1: counted from before the shift. The shift itself makes a window at the ground's middle and catches it up (asking the store);
            // the cells it shares with the window round him are up to date when he gets there and are rightly not asked again
            int far0 = r.LookedFar; g.Shift(300, 0); for (int j = 0; j < N; j++) for (int i = N - 300; i < N; i++) g.SetGenerated(i, j, 0f, 0.3f, GroundKind.FrozenSoil);
            int mx = f.WinX0, mz = f.WinZ0, mid = f.Drift.Nx * f.Drift.Nz; him = new Vector3(225f, 0f, 70f); f.SetFocus(him); int asked = r.LookedFar - far0;
            int both = Mathf.Max(0, Mathf.Min(mx, f.WinX0) + f.Drift.Nx - Mathf.Max(mx, f.WinX0)) * Mathf.Max(0, Mathf.Min(mz, f.WinZ0) + f.Drift.Nz - Mathf.Max(mz, f.WinZ0)); Assert.AreNotSame(was, f.Drift, "no new window: the case proves nothing"); r.Tick(f, him); int under = r.Under; Fell(f, 1);
            Debug.Log($"ROOF1 ground long jump: {asked} looks over the shift and the jump ({mid} the middle window, {both} shared with his); {under} cells known under the roof in that frame; under it {f.DepthAt(230f, 70f) * 100f:0.00} cm, beside it {f.DepthAt(235f, 70f) * 100f:0.00}");
            Assert.AreEqual(mid + f.Drift.Nx * f.Drift.Nz - both, asked, "every cell of both windows asked once"); Assert.AreEqual(36, under, 13); Assert.AreEqual(0.3f, f.DepthAt(230f, 70f), 1e-4f); Assert.AreEqual(0.36f, f.DepthAt(235f, 70f), 1e-3f);
        }

        // the wind is left alone: with no snow falling a roof changes nothing, to the last bit
        [Test]
        public void TheWindBringsSnowUnderARoofAsBefore()
        {
            var ga = Hills(121); var gb = Hills(121); var a = new SnowField(ga, 2); var b = new SnowField(gb, 2); var c = new bool[b.Drift.Nx * b.Drift.Nz]; for (int k = 0; k < c.Length; k += 3) c[k] = true; b.Drift.Grid.Covered = c; b.Roofed = (x, z) => true; var s = new DriftSettings { carryPerMs3 = 1e-5f }; double moved = 0;
            var was = (float[])ga.LooseLayer.Clone(); for (int k = 0; k < 20; k++) { a.Step(s, new TrackSettings(), 30f, new Vector2(0.6f, 0.8f), 12f, 0f); b.Step(s, new TrackSettings(), 30f, new Vector2(0.6f, 0.8f), 12f, 0f); }
            for (int n = 0; n < was.Length; n++) { moved += Mathf.Abs(ga.LooseLayer[n] - was[n]); if (ga.LooseLayer[n] != gb.LooseLayer[n]) Assert.Fail("point " + n); } Assert.Greater(moved, 1.0, "the wind moved nothing: the case proves nothing");
        }
    }
}
