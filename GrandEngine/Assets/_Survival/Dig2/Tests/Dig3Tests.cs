using GE.Survival.Core;
using GE.Survival.Dig2;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    // S0-DIG-3 rules: aim at the impact, the shovel's scoop and throw, the big sizes, the stake, level's spoil balance, the save.
    public class Dig3Tests
    {
        // a 20 m square of frozen soil on the 0.5 m grid (option A), optionally sloped along x and snowed
        static FineGround Land(float snow = 0f, float slope = 0f, float size = 20f)
        {
            const float cell = 0.5f; int n = Mathf.RoundToInt(size / cell) + 1; var d = new GroundData(Vector2.zero, n, n, cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, i * cell * slope, snow, GroundKind.FrozenSoil);
            return new FineGround(d, 4, false);
        }
        static readonly Vector2 C = new Vector2(10f, 10f);

        [Test]
        public void TheHitLandsWhereTheCrosshairIsAtTheImpact()
        {
            var chest = new Vector3(10f, 1.2f, 7f);
            var atClick = new Vector3(10f, 0f, 9f); var atImpact = new Vector3(11.5f, 0f, 9.2f); // he turned during the wind-up
            Assert.True(Dig2Rules.ImpactPoint(chest, true, atImpact, 4f, out var at));
            Assert.AreEqual(atImpact, at, "the impact point, not the click point");
            Assert.AreNotEqual(atClick, at);
            Assert.False(Dig2Rules.ImpactPoint(chest, true, new Vector3(10f, 0f, 14f), 4f, out _), "turned away to beyond reach: the swing misses");
            Assert.False(Dig2Rules.ImpactPoint(chest, false, atImpact, 4f, out _), "nothing under the crosshair: a miss");
        }

        [Test]
        public void TheThrowLandsAtTheAimPointUpTo3m()
        {
            var body = new Vector2(10f, 10f); var fwd = Vector2.up;
            Assert.AreEqual(new Vector2(11.5f, 11.5f), Dig2Rules.ThrowPoint(body, true, new Vector2(11.5f, 11.5f), fwd, 3f), "within 3 m: at the aim");
            var far = Dig2Rules.ThrowPoint(body, true, new Vector2(10f, 18f), fwd, 3f);
            Assert.AreEqual(new Vector2(10f, 13f), far, "beyond 3 m: 3 m toward the aim");
            var sky = Dig2Rules.ThrowPoint(body, false, Vector2.zero, new Vector2(1f, 0f), 3f);
            Assert.AreEqual(new Vector2(13f, 10f), sky, "no aim: 3 m straight ahead");
        }

        [Test]
        public void ScoopThenThrowPutsTheHeapAtTheAimAndKeepsTheSnow()
        {
            var f = Land(snow: 0.4f); var s = new ShovelSettings(); float before = Dig2Rules.SnowVolume(f.SnowField, C, 6f);
            float R = s.radius * 2f, depth = s.depth * 2f, pileR = s.pileRadius * 2f; // the big sizes
            var scoop = Dig2Rules.Scoop(f.SnowField, C, R, depth, s.bowl, float.MaxValue); scoop.Apply();
            Assert.Greater(scoop.SnowTaken, 0f);
            Assert.AreEqual(before - scoop.SnowTaken, Dig2Rules.SnowVolume(f.SnowField, C, 6f), 2e-3f, "the scoop is on the blade, not on the ground");
            var aim = C + new Vector2(-2.2f, 1.4f);
            var t = Dig2Rules.Throw(f.SnowField, aim, scoop.SnowTaken, pileR); t.Apply();
            Assert.AreEqual(aim, t.PileAt);
            Assert.AreEqual(scoop.SnowTaken, t.SnowPiled, 1e-4f, "all of the load lands");
            Assert.AreEqual(before, Dig2Rules.SnowVolume(f.SnowField, C, 6f), 2e-3f, "snow is moved, never made or lost");
            // the heap's top is at the aim point
            float top = f.SnowDepth(aim.x, aim.y);
            foreach (var d in new[] { new Vector2(0.4f, 0f), new Vector2(-0.4f, 0f), new Vector2(0f, 0.4f), new Vector2(0f, -0.4f) })
                Assert.Greater(top, f.SnowDepth(aim.x + d.x, aim.y + d.y), $"highest at the aim, not at {d}");
            Assert.Greater(top, 0.4f + 0.05f, "a heap stands on the snow there");
        }

        [Test]
        public void TheBladeHoldsOnlyWhatItHasRoomFor()
        {
            var f = Land(snow: 0.6f); var s = new ShovelSettings();
            float full = s.depth * Dig2Rules.BowlVolume(s.radius, s.bowl), room = full * 0.4f;
            var p = Dig2Rules.Scoop(f.SnowField, C, s.radius, s.depth, s.bowl, room);
            Assert.AreEqual(room, p.SnowTaken, room * 0.05f, "a part-full blade takes a shallower scoop");
            Assert.True(Dig2Rules.Scoop(f.SnowField, C, s.radius, s.depth, s.bowl, 0f).Empty, "a full blade takes nothing");
        }

        [Test]
        public void BigSizesMoveAbout8xTheGround()
        {
            var ps = new PickSettings();
            var a = Land(); var small = Dig2Rules.Pick(a.GroundField, a.SnowField, C, Vector2.right, ps, ps.radius, ps.depth);
            var b = Land(); var big = Dig2Rules.Pick(b.GroundField, b.SnowField, C, Vector2.right, ps, ps.radius * 2f, ps.depth * 2f);
            Assert.AreEqual(8f, big.SoilGained / small.SoilGained, 1.2f, $"pick: {small.SoilGained:0.000} -> {big.SoilGained:0.000} m3");
            Assert.Greater(big.CentreCut, small.CentreCut * 1.6f, "deeper");
            big.Apply(); Assert.Greater(Dig2Rules.DugVolume(b.GroundField, C + new Vector2(0.9f, 0f), 0.3f), 0f, "and wider: dug 0.9 m from the centre");

            var sh = new ShapeSettings(); var r1 = Land(); var r2 = Land();
            var low = Dig2Rules.Raise(r1.GroundField, C, sh.radius, sh.raiseVolume, ps, 10f);
            var high = Dig2Rules.Raise(r2.GroundField, C, sh.radius * 2f, sh.raiseVolume * 8f, ps, 10f);
            Assert.AreEqual(8f, high.SoilSpent / low.SoilSpent, 0.1f, "raise: x2 wide, x2 high");
            low.Apply(); high.Apply(); r1.Commit(); r2.Commit();
            Assert.AreEqual(2.3f, r2.GroundHeight(C.x, C.y) / r1.GroundHeight(C.x, C.y), 0.5f, $"about twice as high (the 0.5 m grid spreads the small heap a little wider) at the centre ({r1.GroundHeight(C.x, C.y):0.000} -> {r2.GroundHeight(C.x, C.y):0.000} m)");
        }

        [Test]
        public void TheStakeHeightIsTheGroundUnderTheSnow()
        {
            var f = Land(snow: 0.5f, slope: 0.1f);
            var st = Stake.Plant(f, C);
            Assert.AreEqual(f.GroundHeight(C.x, C.y), st.Target, 1e-4f, "the ground, not the snow top");
            Assert.AreEqual(1.0f, st.Target, 0.01f);
            Assert.Less(st.Target, f.SurfaceHeight(C.x, C.y) - 0.45f);
            st = st.Nudged(3f * 0.05f, 2f); Assert.AreEqual(1.15f, st.Target, 1e-4f, "three wheel clicks up");
            Assert.AreEqual(2f, st.Nudged(10f, 2f).Offset, 1e-5f, "the nudge stops at 2 m");
        }

        [Test]
        public void TheStakeHeightOnAPlatformIsThePlatformTop()
        {
            var f = Land(); var ps = new PickSettings(); var sh = new ShapeSettings();
            for (int k = 0; k < 10; k++) Dig2Rules.Raise(f.GroundField, C, 1.6f, 0.96f, ps, 100f).Apply(); // a raised platform
            f.Commit();
            float top = f.GroundHeight(C.x, C.y); Assert.Greater(top, 0.5f);
            var st = Stake.Plant(f, C);
            Assert.AreEqual(top, st.Target, 1e-4f, "the stake reads the platform it is driven into");
            // levelling 6 m away flattens the bare ground there up to the stake's height, whoever stands where
            var at = C + new Vector2(6f, 0f); float soil = 50f;
            Assert.True(Dig2Rules.LevelTarget(LevelMode.Stake, st, 25f, at, false, 0f, f.GroundHeight(at.x, at.y), out float target, out _));
            Assert.AreEqual(st.Target, target);
            for (int k = 0; k < 40; k++) { var p = Dig2Rules.Level(f.GroundField, f.SnowField, at, 1f, target, Vector2.up, sh, ps, soil); p.Apply(); soil += p.NetSoil; }
            Assert.AreEqual(st.Target, f.GroundHeight(at.x, at.y), 0.02f);
        }

        [Test]
        public void TheStakeReachesOnly25m()
        {
            var st = new Stake { Planted = true, At = C, Base = 1f };
            Assert.True(Dig2Rules.LevelTarget(LevelMode.Stake, st, 25f, C + new Vector2(24f, 0f), false, 0f, 3f, out float t, out _)); Assert.AreEqual(1f, t);
            Assert.False(Dig2Rules.LevelTarget(LevelMode.Stake, st, 25f, C + new Vector2(18f, 18f), false, 0f, 3f, out _, out string why)); StringAssert.Contains("reach", why);
            Assert.False(Dig2Rules.LevelTarget(LevelMode.Stake, default, 25f, C, false, 0f, 3f, out _, out why)); StringAssert.Contains("stake", why);
            Assert.True(Dig2Rules.LevelTarget(LevelMode.FirstHit, default, 25f, C, false, 0f, 3f, out t, out _)); Assert.AreEqual(3f, t, "first hit: the ground at the first swing");
            Assert.True(Dig2Rules.LevelTarget(LevelMode.FirstHit, default, 25f, C, true, 2.2f, 3f, out t, out _)); Assert.AreEqual(2.2f, t, "then it holds");
        }

        [Test]
        public void LevelSpoilBalances()
        {
            var f = Land(snow: 0.3f, slope: 0.15f, size: 30f); var sh = new ShapeSettings(); var ps = new PickSettings();
            var c = new Vector2(15f, 15f); float target = 2.25f, soil = 0.2f, R = 4f; // the large brush on a slope, little soil carried
            float groundBefore = Dig2Rules.DugVolume(f.GroundField, c, R + 1f), snowBefore = Dig2Rules.SnowVolume(f.SnowField, c, 14f);
            float gained = 0f, spent = 0f;
            for (int k = 0; k < 25; k++)
            {
                var p = Dig2Rules.Level(f.GroundField, f.SnowField, c, R, target, Vector2.down, sh, ps, soil); p.Apply();
                Assert.LessOrEqual(p.SoilSpent, soil + p.SoilGained + 1e-4f, "never fills with more than carried + just cut");
                soil += p.NetSoil; gained += p.SoilGained; spent += p.SoilSpent;
                Assert.GreaterOrEqual(soil, -1e-4f);
            }
            f.Commit();
            float dug = Dig2Rules.DugVolume(f.GroundField, c, R + 1f) - groundBefore;
            Assert.Greater(gained, 1f, "it cut");
            Assert.AreEqual(gained - spent, dug, 2e-3f, "carried soil change = ground taken away");
            Assert.AreEqual(0.2f + gained - spent, soil, 1e-3f);
            Assert.AreEqual(snowBefore, Dig2Rules.SnowVolume(f.SnowField, c, 14f), snowBefore * 0.003f, "the snow is thrown aside, kept");
            Assert.Less(Dig2Rules.SnowVolume(f.SnowField, c, R * 0.8f), 0.01f, "the patch is cleared of snow");
            Dig2Rules.CutFill(f.GroundField, c, R * 0.7f, target, out float cut, out float fill, out float flat);
            Assert.Greater(flat, 0.9f, $"flat inside (cut {cut:0.00}, fill {fill:0.00})");
        }

        [Test]
        public void FillWithoutSoilDoesNothing()
        {
            var f = Land(); // flat at 0: a target above means fill only
            var p = Dig2Rules.Level(f.GroundField, f.SnowField, C, 2f, 0.5f, Vector2.up, new ShapeSettings(), new PickSettings(), 0f);
            Assert.True(p.Empty); Assert.True(p.NoSoil);
        }

        [Test]
        public void CutFillPreviewNumbers()
        {
            var f = Land(slope: 0.2f); // ground = 0.2 x
            Dig2Rules.CutFill(f.GroundField, C, 2f, 2f, out float cut, out float fill, out _); // target at the centre's height
            Assert.AreEqual(cut, fill, cut * 0.1f, "a plane through the centre: as much to cut as to fill");
            Assert.Greater(cut, 0.3f);
        }

        [Test]
        public void TheSaveKeepsTheStakeAndTheOps()
        {
            var sv = new DigSave { Option = GroundOption.A, Big = true, Mode = LevelMode.Stake, Stake = new Stake { Planted = true, At = new Vector2(3f, 4f), Base = 1.25f, Offset = 0.1f } };
            sv.Ops.Add(new DigOp { Tool = Dig2Tool.Shovel, Act = DigAct.Throw, At = new Vector2(1f, 2f), Radius = 1.1f });
            sv.Ops.Add(new DigOp { Tool = Dig2Tool.Level, At = new Vector2(5f, 5f), Radius = 4f, Target = 1.35f });
            var back = DigSave.FromJson(sv.ToJson());
            Assert.True(back.Stake.Planted); Assert.AreEqual(new Vector2(3f, 4f), back.Stake.At); Assert.AreEqual(1.35f, back.Stake.Target, 1e-5f);
            Assert.AreEqual(2, back.Ops.Count); Assert.AreEqual(DigAct.Throw, back.Ops[0].Act); Assert.AreEqual(1.35f, back.Ops[1].Target, 1e-5f);
            Assert.True(back.Big); Assert.AreEqual(GroundOption.A, back.Option);
        }

        // S0-SNOW-MERGE: Survival_One digs the one grid. The shovel's snow is the land grid's own snow layer (loose first, then
        // packed), there is no second copy and no fine point, and a scoop and throw still keeps every bit of snow.
        [Test]
        public void OnTheOneGridTheShovelMovesTheLayersOwnSnow()
        {
            const float cell = 0.5f; int n = 41; var d = new GroundData(Vector2.zero, n, n, cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.4f, GroundKind.FrozenSoil);
            int ci = 20, cj = 20; d.PackSnow(ci, cj, 0.2f, 0.5f); // a footprint at the centre: 0.1 m packed under 0.2 m loose
            float looseC = d.LooseLayer[d.Index(ci, cj)], packedC = d.PackedLayer[d.Index(ci, cj)];
            Assert.Greater(packedC, 0f);
            var f = FineGround.OnTheGrid(d); var s = new ShovelSettings();
            Assert.True(f.OnGrid); Assert.AreEqual(cell, f.SnowField.Spacing, 1e-6f, "the tools work on the 0.5 m grid");
            float before = Dig2Rules.SnowVolume(f.SnowField, C, 6f);
            var scoop = Dig2Rules.Scoop(f.SnowField, C, s.radius, 0.1f, s.bowl, float.MaxValue); scoop.Apply();
            Assert.Greater(scoop.SnowTaken, 0f);
            Assert.Less(d.LooseLayer[d.Index(ci, cj)], looseC, "the scoop took the layer's loose snow");
            Assert.AreEqual(packedC, d.PackedLayer[d.Index(ci, cj)], 1e-5f, "loose first: the packed print is still there");
            var aim = C + new Vector2(2f, 0f);
            var t = Dig2Rules.Throw(f.SnowField, aim, scoop.SnowTaken, s.pileRadius); t.Apply();
            Assert.AreEqual(0, f.Commit(), "nothing to summarise: the grid is the record");
            Assert.AreEqual(0, f.Points); Assert.AreEqual(0, f.HiddenCount, "no fine layer, no hidden land");
            Assert.AreEqual(before, Dig2Rules.SnowVolume(f.SnowField, C, 6f), 2e-3f, "snow is moved, never made or lost");
            Assert.Greater(d.SnowAt(40 / 2 + 4, 20), 0.4f, "the heap is in the land grid's own snow");
            Assert.AreEqual(d.SurfaceHeight(aim.x, aim.y), f.SurfaceHeight(aim.x, aim.y), 1e-5f, "the walker reads the grid");
        }
    }
}
