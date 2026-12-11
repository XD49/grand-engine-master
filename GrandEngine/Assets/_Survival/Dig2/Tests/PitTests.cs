using System.Collections.Generic;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    // PIT-1: finer snow where the player digs (SnowPatches + the shovel's PatchField on the one 0.5 m grid).
    public class PitTests
    {
        const float Cell = 0.5f, Snow = 0.8f;
        static readonly Vector2 C = new Vector2(10f, 10f);
        static GroundData Land()
        {
            int n = 41; var d = new GroundData(Vector2.zero, n, n, Cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0.02f * i * Cell, Snow, GroundKind.FrozenSoil);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGeneratedPacked(i, j, 0.1f);
            return d;
        }
        static float Total(GroundData d) { float s = 0f; for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) s += d.SnowAt(i, j); return s * Cell * Cell; }
        static void AssertMeans(GroundData d, string when)
        {
            foreach (var n in new List<int>(d.Detail.Keys))
            {
                int i = n % d.Nx, j = n / d.Nx;
                Assert.AreEqual(d.SnowAt(i, j), d.Detail.Mean(i, j), 2e-4f, $"{when}: the point ({i},{j}) is the mean of its patch");
            }
        }
        // a 1.5 m pit: big-size scoops (0.6 m, 0.44 m deep, the flat bowl) over a 0.75 m circle, until the floor is near the ground
        static float DigPit(GroundData d, PatchField f)
        {
            var s = new ShovelSettings(); float taken = 0f;
            for (int pass = 0; pass < 3; pass++)
            {
                foreach (var o in new[] { Vector2.zero, new Vector2(0.3f, 0f), new Vector2(-0.3f, 0f), new Vector2(0f, 0.3f), new Vector2(0f, -0.3f) })
                {
                    var p = Dig2Rules.Scoop(f, C + o, 0.45f, 0.44f, s.bowl, 10f, s.packedTake); p.Apply(); f.Commit(); taken += p.SnowTaken;
                }
            }
            return taken;
        }

        [Test]
        public void A_pit_dug_in_fine_snow_has_steep_walls_and_keeps_every_bit_of_snow()
        {
            var d = Land(); var P = d.AttachDetail(); var f = new PatchField(P);
            float before = Total(d), rim0 = d.SurfaceHeight(C.x + 1.0f, C.y);
            float taken = DigPit(d, f);
            Assert.Greater(taken, 0.5f, "the pit took snow");
            Assert.AreEqual(before - taken, Total(d), 2e-3f, "the grid lost exactly what the blade took");
            AssertMeans(d, "after the dig");
            Assert.Greater(P.Count, 9); Assert.LessOrEqual(P.Count, P.Cap);
            float floor = d.SurfaceHeight(C.x, C.y), rim = d.SurfaceHeight(C.x + 1.0f, C.y), ground = d.GroundHeight(C.x, C.y);
            Assert.Less(floor - ground, 0.25f, $"the floor is near the ground (snow left {floor - ground:0.00} m)");
            Assert.AreEqual(rim0, rim, 0.06f, "a step outside the pit the snow is as it was");
            // the wall: from the edge of the cut (0.6 m) to 0.2 m further out the surface climbs most of the pit's depth
            float inner = d.SurfaceHeight(C.x + 0.55f, C.y), outer = d.SurfaceHeight(C.x + 0.85f, C.y);
            var plain = d.Detail; d.Detail = null;
            float blurInner = d.SurfaceHeight(C.x + 0.55f, C.y), blurOuter = d.SurfaceHeight(C.x + 0.85f, C.y); d.Detail = plain;
            Assert.Greater(outer - inner, 1.4f * (blurOuter - blurInner), $"steeper than the 0.5 m grid alone ({outer - inner:0.00} vs {blurOuter - blurInner:0.00} m over 0.3 m)");
            Assert.AreEqual(d.SurfaceHeight(C.x + 0.4f, C.y + 0.1f) - d.GroundHeight(C.x + 0.4f, C.y + 0.1f), d.SnowDepth(C.x + 0.4f, C.y + 0.1f), 1e-5f, "snow depth reads the patch too");
        }

        [Test]
        public void Melt_and_drift_written_on_the_grid_spread_over_the_patch_and_drift_fills_the_floor_first()
        {
            var d = Land(); var P = d.AttachDetail(); var f = new PatchField(P); DigPit(d, f);
            d.Nearest(C.x, C.y, out int ci, out int cj);
            // melt at the centre (the fire): taken evenly, mean still the point
            d.AddSnow(ci, cj, -0.02f); d.AddSnow(ci + 1, cj, -0.05f); AssertMeans(d, "after the melt");
            // the patch with the tallest wall inside it: its lowest and highest fine points
            int wi = 0, wj = 0; float best = -1f;
            foreach (var n in new List<int>(P.Keys)) { int i = n % d.Nx, j = n / d.Nx; float lo = 9f, hi = -9f; Span(P, i, j, ref lo, ref hi, out _, out _); if (hi - lo > best) { best = hi - lo; wi = i; wj = j; } }
            Assert.Greater(best, 0.15f, "a wall stands inside one patch");
            float l0 = 9f, h0 = -9f; Span(P, wi, wj, ref l0, ref h0, out int kl, out int kh);
            // drift: loose snow onto every point of the pit
            float floor0 = d.SurfaceHeight(C.x, C.y);
            for (int j = cj - 2; j <= cj + 2; j++) for (int i = ci - 2; i <= ci + 2; i++) d.AddSnow(i, j, 0.06f);
            AssertMeans(d, "after the drift");
            Assert.Greater(d.SurfaceHeight(C.x, C.y), floor0 + 0.04f, "the floor rose");
            float lowUp = P.SurfaceF(wi * 5 + kl % 5 - 2, wj * 5 + kl / 5 - 2) - l0, highUp = P.SurfaceF(wi * 5 + kh % 5 - 2, wj * 5 + kh / 5 - 2) - h0;
            Assert.Greater(lowUp, highUp + 0.05f, $"inside the wall's patch the foot filled first (foot +{lowUp:0.000}, top +{highUp:0.000} m)");
            // a full blizzard: the pit fills, the patches go flat and are dropped
            for (int k = 0; k < 40; k++) { for (int j = cj - 3; j <= cj + 3; j++) for (int i = ci - 3; i <= ci + 3; i++) d.AddSnow(i, j, Mathf.Max(0f, Snow + 0.3f - d.SnowAt(i, j)) * 0.5f); P.Tick(64); }
            for (int k = 0; k < 20; k++) P.Tick(64);
            Assert.AreEqual(0, P.Count, "a drifted-in pit leaves no patch");
            Assert.Greater(P.Dropped, 0);
        }

        static void Span(SnowPatches P, int i, int j, ref float lo, ref float hi, out int kl, out int kh)
        {
            kl = kh = 0;
            for (int k = 0; k < SnowPatches.Points; k++)
            {
                float h = P.SurfaceF(i * 5 + k % 5 - 2, j * 5 + k / 5 - 2);
                if (h < lo) { lo = h; kl = k; }
                if (h > hi) { hi = h; kh = k; }
            }
        }

        [Test]
        public void The_cap_flattens_the_oldest_unkept_patch_and_never_a_kept_one()
        {
            var d = Land(); var P = d.AttachDetail(); P.Cap = 4;
            for (int k = 0; k < 4; k++) Assert.True(P.Ensure(5 + 3 * k, 5));
            var keep = new Vector2(5 * Cell, 5 * Cell); P.Keep = at => (at - keep).sqrMagnitude < 0.01f; // the oldest is under the player
            P.Ensure(30, 30);
            Assert.True(P.Has(5, 5), "the kept one stays"); Assert.False(P.Has(8, 5), "the oldest unkept one went");
            Assert.AreEqual(1, P.Evicted); Assert.AreEqual(4, P.Count);
            P.Keep = at => true; P.Ensure(30, 34);
            Assert.AreEqual(5, P.Count, "every patch kept: the cap is passed for now"); Assert.AreEqual(1, P.OverCap);
            // flattening keeps the snow: the grid point never changed
            Assert.AreEqual(Snow, d.SnowAt(8, 5), 1e-5f);
        }

        [Test]
        public void Patches_save_and_load_and_an_old_save_loads_with_none()
        {
            var d = Land(); var P = d.AttachDetail(); DigPit(d, new PatchField(P));
            var saved = P.Save(); var probe = new[] { C + new Vector2(0.55f, 0.05f), C, C + new Vector2(-0.8f, 0.3f) };
            var want = new float[probe.Length]; for (int k = 0; k < probe.Length; k++) want[k] = d.SurfaceHeight(probe[k].x, probe[k].y);
            var loose = (float[])d.LooseLayer.Clone(); var packed = (float[])d.PackedLayer.Clone();
            var e = Land(); for (int n = 0; n < loose.Length; n++) { e.LooseLayer[n] = loose[n]; e.PackedLayer[n] = packed[n]; }
            e.AttachDetail().Load(saved, SnowPatches.SaveVersion);
            Assert.AreEqual(P.Count, e.Detail.Count);
            for (int k = 0; k < probe.Length; k++) Assert.AreEqual(want[k], e.SurfaceHeight(probe[k].x, probe[k].y), 1e-4f, $"surface at probe {k}");
            var old = Land(); old.AttachDetail().Load(saved, 0);
            Assert.AreEqual(0, old.Detail.Count, "another version: no patches");
        }

        [Test]
        public void A_fresh_patch_joins_the_plain_grid_without_a_step()
        {
            var d = Land(); var P = d.AttachDetail();
            Assert.True(P.Ensure(20, 20));
            // the patch ring (fine points 2 from the point) against the plain bilinear just outside it
            for (int a = -2; a <= 2; a++)
            {
                float inside = P.SurfaceF(100 + 2, 100 + a), outside = P.SurfaceF(100 + 3, 100 + a);
                Assert.AreEqual(inside, outside, 0.03f, "a fresh patch meets the plain grid smoothly");
            }
            // walking reads: the firm height is the grid's (the collider), the surface the patch's
            Assert.AreEqual(d.FirmAt(20, 20), d.FirmHeight(20 * Cell, 20 * Cell), 1e-5f);
        }
    }
}
