using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    public class MoveTests
    {
        static MoveSettings S() => ScriptableObject.CreateInstance<MoveSettings>();

        static GroundData Flat(float snow, int n = 21, GroundKind k = GroundKind.FrozenSoil)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, snow, k);
            return d;
        }

        [Test]
        public void TheSnowCurveMatchesTheBriefForThePlayer()
        {
            var s = S(); var p = s.player;
            var a = MoveRules.Ground(s.ground, p, 0.15f, GroundKind.FrozenSoil);
            var k = MoveRules.Ground(s.ground, p, 0.45f, GroundKind.FrozenSoil);
            var t = MoveRules.Ground(s.ground, p, 0.75f, GroundKind.FrozenSoil);
            var f = MoveRules.Ground(s.ground, p, 0f, GroundKind.FrozenSoil);
            Assert.AreEqual(1f, f.Speed, 1e-4f); Assert.AreEqual(1f, f.Effort, 1e-4f);
            Assert.AreEqual(0.8f, a.Speed, 0.03f); Assert.AreEqual(1.5f, a.Effort, 0.15f); Assert.IsTrue(a.CanRun);
            // S0-MOVE-4: knee and thigh are past the plough band, so the snow curve's numbers x the full plough (speed 0.85, effort 1.2)
            Assert.AreEqual(0.5f * 0.85f, k.Speed, 0.03f); Assert.That(k.Effort, Is.InRange(3.6f, 6f)); Assert.IsTrue(k.CanRun);
            Assert.That(t.Speed, Is.InRange(0.2f * 0.85f, 0.25f * 0.85f)); Assert.That(t.Effort, Is.GreaterThanOrEqualTo(7.2f)); Assert.IsFalse(t.CanRun);
        }

        [Test]
        public void OneCurveByLegLengthForAllThreeMovers()
        {
            var s = S();
            var player = MoveRules.Ground(s.ground, s.player, 0.75f, GroundKind.FrozenSoil);
            var tall = MoveRules.Ground(s.ground, s.tallWalker, 0.75f, GroundKind.FrozenSoil);
            var box = MoveRules.Ground(s.ground, s.box, 0.75f, GroundKind.FrozenSoil);
            Assert.Greater(tall.Speed, player.Speed * 2f, "long legs wade the same snow far better");
            Assert.AreEqual(0f, box.Speed, 1e-4f, "snow 2.7 x its clearance: the box is stuck");
            // the same ratio gives the same answer whoever it is
            var a = MoveRules.Ground(s.ground, s.player, 0.85f * 0.5f, GroundKind.FrozenSoil);
            var b = MoveRules.Ground(s.ground, s.tallWalker, 1.6f * 0.5f, GroundKind.FrozenSoil);
            Assert.AreEqual(a.Speed, b.Speed, 1e-5f); Assert.AreEqual(a.Effort, b.Effort, 1e-5f);
        }

        [Test]
        public void IceAndRockShowOnlyWhenBare()
        {
            var s = S();
            var ice = MoveRules.Ground(s.ground, s.player, 0f, GroundKind.Ice);
            Assert.IsTrue(ice.Ice); Assert.AreEqual(1f, ice.Speed, 1e-4f);
            var snowyIce = MoveRules.Ground(s.ground, s.player, 0.2f, GroundKind.Ice);
            Assert.IsFalse(snowyIce.Ice);
            Assert.AreEqual(s.ground.rubbleSpeed, MoveRules.Ground(s.ground, s.player, 0f, GroundKind.Rubble).Speed, 1e-4f);
        }

        [Test]
        public void SlopesSlowThenScrambleThenRefuse()
        {
            var s = S(); var p = s.player;
            MoveRules.Slope(s.slope, p, 0f, out float flat, out float e0, out bool r0, out _);
            MoveRules.Slope(s.slope, p, 10f, out float up10, out float e10, out _, out bool sc10);
            MoveRules.Slope(s.slope, p, 34f, out float up30, out float e30, out bool r30, out bool sc30); // a scramble from 32 deg
            MoveRules.Slope(s.slope, p, 40f, out float up40, out _, out bool r40, out _);
            MoveRules.Slope(s.slope, p, -4f, out float down4, out float ed, out _, out _);
            Assert.AreEqual(1f, flat, 1e-4f); Assert.IsFalse(r0);
            Assert.Less(up10, 0.9f); Assert.Greater(e10, e0); // was 0.8: the director 12-31 wants half the uphill loss (move.uphill_loss_share 0.5), so the rule at 10 deg keeps 0.85, not 0.70. In play he keeps 0.87 there: his angle is eased by walkCapDeg / refuseUpDeg (50 / 42) first Assert.IsFalse(sc10);
            Assert.IsTrue(sc30); Assert.IsFalse(r30); Assert.Less(up30, up10); Assert.Greater(e30, e10);
            Assert.IsTrue(r40); Assert.AreEqual(0f, up40);
            Assert.Greater(down4, 1f); Assert.Less(ed, 1f);
            // wheels lose more on the same slope and give up sooner
            MoveRules.Slope(s.slope, s.box, 10f, out float box10, out _, out _, out _);
            MoveRules.Slope(s.slope, s.box, 25f, out _, out _, out bool boxRefused, out _);
            Assert.Less(box10, up10); Assert.IsTrue(boxRefused);
        }

        [Test]
        public void SlidesStartLowerOnIceAndLaterInDeepSnow()
        {
            var s = S();
            float ice = MoveRules.SlideFrom(s.slope, GroundKind.Ice, 0f, s.ground.bareUnder);
            float snow = MoveRules.SlideFrom(s.slope, GroundKind.FrozenSoil, 0.1f, s.ground.bareUnder);
            float deep = MoveRules.SlideFrom(s.slope, GroundKind.FrozenSoil, 0.6f, s.ground.bareUnder);
            Assert.Less(ice, 15f); Assert.Less(ice, snow); Assert.Less(snow, deep);
        }

        [Test]
        public void StaminaDrainsByEffortEmptiesAndRecoversAtRest()
        {
            var r = S().stamina; r.drain = 0.35f; r.drainPerMetre = 0f; bool ex = false; float st = r.max; // the per-second form
            float firm = MoveRules.Stamina(r, st, 1f, true, 10f, ref ex);
            Assert.AreEqual(r.max, firm, 1e-3f, "a firm walk never tires");
            int secs = 0; while (!ex && secs < 1000) { st = MoveRules.Stamina(r, st, 4f, true, 1f, ref ex); secs++; }
            Assert.IsTrue(ex); Assert.That(secs, Is.InRange(60, 120), "knee-deep wading empties the bar in about a minute and a half");
            st = MoveRules.Stamina(r, st, 0f, false, 1f, ref ex); Assert.IsTrue(ex, "still exhausted under recoverAt");
            st = MoveRules.Stamina(r, st, 0f, false, r.recoverAt / r.refillRest, ref ex); Assert.IsFalse(ex, "rested back over recoverAt"); // STAM-2: the refill is halved
            float sprint = MoveRules.Stamina(r, r.max, 1f * r.sprintEffort, true, 1f, ref ex);
            Assert.Less(sprint, r.max, "a sprint costs");
        }

        [Test]
        public void PassesPackTheSnowKeepItAndNewSnowUndoesIt()
        {
            var s = S(); var d = Flat(0.45f); var pack = new MovePack(d);
            float before = d.SnowAt(10, 10);
            pack.Pass(s.pack, 0, 5f, 5f, 0.3f, 0f);
            float loose1 = pack.LooseAt(10, 10), packed1 = pack.PackedAt(10, 10);
            Assert.AreEqual(0.45f * (1f - s.pack.passShare), loose1, 1e-4f);
            Assert.AreEqual(0.45f * s.pack.passShare * s.pack.density, packed1, 1e-4f);
            Assert.Less(d.SnowAt(10, 10), before, "the surface drops");
            // the same mover within passGap does not count again; after it, it does
            pack.Pass(s.pack, 0, 5f, 5f, 0.3f, 1f); Assert.AreEqual(loose1, pack.LooseAt(10, 10), 1e-6f);
            pack.Pass(s.pack, 0, 5f, 5f, 0.3f, 10f); float loose2 = pack.LooseAt(10, 10);
            Assert.Less(loose2, loose1);
            var g = s.ground; var p = s.player;
            float v0 = MoveRules.Ground(g, p, 0.45f, GroundKind.FrozenSoil).Speed, v1 = MoveRules.Ground(g, p, loose1, GroundKind.FrozenSoil).Speed, v2 = MoveRules.Ground(g, p, loose2, GroundKind.FrozenSoil).Speed;
            Assert.Less(v0, v1); Assert.Less(v1, v2);
            // the untouched point next door is untouched
            Assert.AreEqual(0.45f, pack.LooseAt(18, 18), 1e-6f);
            // new snow falls loose on the path
            pack.Fall(0.1f); Assert.AreEqual(loose2 + 0.1f, pack.LooseAt(10, 10), 1e-4f);
        }

        [Test]
        public void TheCourseIsStampedTheSameEveryTime()
        {
            uint Make(out GroundData d, out MoveCourse c)
            {
                var gen = new ValleyGen(1, 0.5f); d = gen.Build(new SnowSettings()); c = new MoveCourse(gen, d); return c.Stamp();
            }
            uint a = Make(out var d1, out var c1), b = Make(out _, out _);
            Assert.AreEqual(a, b);
            foreach (var L in MoveCourse.Lanes)
                for (float z = MoveCourse.LaneZ0; z <= MoveCourse.LaneZ1; z += 10f)
                {
                    d1.Nearest(c1.X(L.U, z), z, out int i, out int j);
                    Assert.AreEqual(L.Depth, d1.SnowAt(i, j), 1e-4f, $"{L.Name} at z {z}");
                    Assert.AreEqual(L.Kind, d1.KindAt(i, j), $"{L.Name} at z {z}");
                }
            // lanes are graded: the firm lane rises less than 1 m over its 100 m
            float h0 = d1.SurfaceHeight(c1.X(-12.5f, MoveCourse.LaneZ0), MoveCourse.LaneZ0), h1 = d1.SurfaceHeight(c1.X(-12.5f, MoveCourse.LaneZ1), MoveCourse.LaneZ1);
            Assert.Less(Mathf.Abs(h1 - h0), 1f);
            Assert.AreEqual(12f * Mathf.Tan(40f * Mathf.Deg2Rad), c1.RampHeight(40f), 1e-4f);
            Assert.Greater(Length(c1.RouteB()), Length(c1.RouteA()) * 1.1f, "route B is the long way round");
        }

        [Test]
        public void StartValuesAreTheS0Move3Ones()
        {
            var s = S();
            Assert.AreEqual(0f, s.stamina.drain, 1e-6f); Assert.AreEqual(0f, s.stamina.drainPerMetre, 1e-6f); Assert.AreEqual(5f, s.slope.upEffortPerGrade, 1e-6f);
            Assert.AreEqual(32f, s.slope.scrambleFromDeg, 1e-6f); Assert.AreEqual(1.8f, s.slope.scrambleEffortMul, 1e-6f);
            Assert.IsTrue(s.sinkIntoLooseSnow);
            MoveRules.Slope(s.slope, s.player, 30f, out _, out _, out _, out bool sc30);
            Assert.IsFalse(sc30, "30 deg is a steep walk now, not a scramble");
#if UNITY_EDITOR
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset");
            Assert.IsNotNull(asset);
            Assert.AreEqual(0f, asset.stamina.drain, 1e-6f); Assert.AreEqual(0f, asset.stamina.drainPerMetre, 1e-6f); Assert.AreEqual(5f, asset.slope.upEffortPerGrade, 1e-6f); Assert.AreEqual(35f, asset.slope.scrambleFromDeg, 1e-6f); Assert.AreEqual(0.25f, asset.slope.scrambleSpeed, 1e-6f); Assert.AreEqual(2f, asset.slope.toblerK, 1e-6f); Assert.AreEqual(42f, asset.player.refuseUpDeg, 1e-6f); Assert.AreEqual(1.8f, asset.slope.scrambleEffortMul, 1e-6f);
            Assert.IsTrue(asset.sinkIntoLooseSnow); Assert.AreEqual(1.5f, asset.player.walkSpeed, 1e-6f); Assert.AreEqual(2.4f, asset.player.sprintSpeed, 1e-6f); // director 12-14: run 3 -> 2.4 m/s (f6c1ce5e)
#endif
        }

        [Test]
        public void StaminaByTheMetreCostsTheWayGoneNotTheTime()
        {
            var r = S().stamina; r.drain = 0f; r.drainPerMetre = 0.3f; bool ex = false;
            // knee-deep wading 10 m, fast or slow: the same cost
            float fast = r.max, slow = r.max;
            for (int k = 0; k < 10; k++) fast = MoveRules.Stamina(r, fast, 4f, true, 1f, 1f, ref ex);
            for (int k = 0; k < 40; k++) slow = MoveRules.Stamina(r, slow, 4f, true, 1f, 0.25f, ref ex);
            Assert.AreEqual(r.max - 10f * 2.4f * 0.3f, fast, 1e-3f); Assert.AreEqual(fast, slow, 1e-3f);
            // standing in the snow costs nothing by the metre (and the per-s form still works alone)
            Assert.AreEqual(r.max, MoveRules.Stamina(r, r.max, 4f, true, 5f, 0f, ref ex), 1e-4f);
        }

        [Test]
        public void TheDriftHasASharpEdgeNoRamp()
        {
            var gen = new ValleyGen(1, 0.5f); var d = gen.Build(new SnowSettings()); var c = new MoveCourse(gen, d); c.Stamp();
            float u = MoveCourse.PlayerPatchU;
            Assert.AreEqual(MoveCourse.PatchDepth, d.SnowDepth(c.X(u, MoveCourse.PatchZ0 + 0.5f), MoveCourse.PatchZ0 + 0.5f), 1e-3f, "full depth half a metre in");
            var plain = new ValleyGen(1, 0.5f).Build(new SnowSettings()); float zo = MoveCourse.PatchZ0 - 1f, xo = c.X(u, zo);
            Assert.AreEqual(plain.SnowDepth(xo, zo), d.SnowDepth(xo, zo), 1e-4f, "a metre outside the edge: the valley's own snow, no ramp of drift snow");
        }

        static float Length(Vector3[] r) { float s = 0f; for (int k = 1; k < r.Length; k++) { var d = r[k] - r[k - 1]; d.y = 0f; s += d.magnitude; } return s; }
    }
}
