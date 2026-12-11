using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // TRUNK7 (PC1 hand check of 8425a1a5): F tap goes to what is looked at (5 per metre), and never to the trunk's end with anything in the hands
    public class TapPickTests
    {
        static Vector2 At(float m, float degOff) { float a = degOff * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * m; }
        static float Cost(float m, float degOff) => FireRig.AimCostOf(Vector2.up, Vector2.zero, At(m, degOff));

        [Test]
        public void ARoundLookedAtBeatsANearerPieceOffTheAim()
        {
            float round = Cost(1.2f, 5f), branch = Cost(0.5f, 15f);
            Assert.Less(round, branch, $"round 1.2 m looked at {round:0} vs a branch 0.5 m, 15 deg off {branch:0}");
            Assert.Greater(5f + 1.2f * 15f, 15f + 0.5f * 15f, "at the old 15 per metre the branch won: the PC1 case");
        }

        [Test]
        public void ALogLookedAtBeatsTheTrunkEndBeside()
        {
            float log = Cost(1.5f, 3f), end = Cost(0.9f, 20f);
            Assert.Less(log, end);
            Assert.IsFalse(FireRig.TapTakesEnd(0, end, log), "empty hands, looking at the log: the log");
        }

        [Test]
        public void APieceUnderTheFeetDoesNotBeatOneLookedAt()
        {
            float underFeet = Cost(0.2f, 120f), round = Cost(1.4f, 4f), end = Cost(0.9f, 5f);
            Assert.Less(round, underFeet, "gate run 6, step 6: the round looked at vs a split log underfoot");
            Assert.Less(end, underFeet, "gate run 6, step 8: the trunk's end looked at vs a twig underfoot");
            Assert.Less(underFeet, Cost(1.5f, 60f), "underfoot still beats a piece far off the aim");
        }

        [Test]
        public void TheAngleIsSeenFromTheCamera()
        {
            // the camera 2.5 m behind and 0.7 m right of the body, looking straight ahead (+z)
            var eye = new Vector2(0.7f, -2.5f); var body = Vector2.zero;
            var round = new Vector2(0.6f, 0.3f); var log = new Vector2(-0.5f, 0.8f); // the round under the crosshair 0.7 m off, a log off the aim
            float r = FireRig.AimCostOf(Vector2.up, eye, body, round), l = FireRig.AimCostOf(Vector2.up, eye, body, log);
            Assert.Less(r, l, $"round under the crosshair {r:0} vs a log beside {l:0}");
            Assert.Greater(FireRig.AimCostOf(Vector2.up, body, round), FireRig.AimCostOf(Vector2.up, body, log), "seen from the body (the old way) the log won");
        }

        // FOREST-1 Lead (gate run step 6: a fresh round on the pole's end lost the tap to the end)
        [Test]
        public void ALoosePieceWithinTenDegreesOfAnEndWinsTheTap()
        {
            Assert.IsFalse(FireRig.TapTakesEnd(0, 20f, 29f), "the end 9 better: the piece");
            Assert.IsFalse(FireRig.TapTakesEnd(0, 20f, 30f), "10 better: still the piece");
            Assert.IsTrue(FireRig.TapTakesEnd(0, 20f, 30.5f), "more than 10 better: the end");
            Assert.IsTrue(FireRig.TapTakesEnd(0, 20f, float.MaxValue), "no piece: the end");
        }

        [Test]
        public void ARoundOffAnEndLandsHalfAMetreClearOnThePlayersSide()
        {
            foreach (float r in new[] { 0.05f, 0.2f })
            {
                var cut = new Vector3(2f, 0f, 3f); var axis = new Vector3(0f, 0f, -4f); var player = new Vector3(3.2f, 0f, 2.5f);
                var at = FireRig.RoundSpot(cut, axis, player, r);
                float gap = Mathf.Abs(at.x - cut.x) - r - r; // round centre to its edge, the trunk's axis to its side
                Assert.AreEqual(FireRig.RoundClearM, gap, 1e-4f, $"r {r}: 0.5 m clear of the trunk");
                Assert.Greater(Vector3.Dot(at - cut, player - cut), 0f, "on the player's side");
                var left = FireRig.RoundSpot(cut, axis, new Vector3(0.5f, 0f, 3f), r); Assert.Less(left.x, cut.x, "player on the other side: that side");
            }
        }

        // FEED-HINT (Lead 12-11): the hint says "too low" exactly when Burn's own step leaves the piece unlit
        [Test]
        public void TheTooLowHintAgreesWithTheBurnCatch()
        {
            var s = new GE.Survival.Fire.BurnSettings();
            var pieces = new (string name, GE.Survival.Fire.FuelPiece p)[] {
                ("twig", GE.Survival.Fire.FuelPiece.Wood(0.05f, 1f, 0f)), ("log", GE.Survival.Fire.FuelPiece.Wood(1.5f, 8f, 0f)),
                ("pole round", GE.Survival.Fire.FuelPiece.Wood(1.12f, 11f, 0f)), ("15 kg round", GE.Survival.Fire.FuelPiece.Wood(15f, 40f, 0f)) };
            int low = 0;
            foreach (var kw in new[] { 2f, 5f, 8f, 25f })
                foreach (var (name, p0) in pieces)
                {
                    var b = new GE.Survival.Fire.Burn(Vector2.zero) { Kw = kw };
                    bool hint = FireRig.TooLowFor(s, b, p0); if (hint) low++;
                    var p = p0; p.Warm = s.thickCatchS; b.Pieces.Add(p); // warmed through: a piece that would catch slowly catches in this one step
                    b.Step(s, 0.001f, new GE.Survival.Fire.FireWeather(0f));
                    Assert.AreEqual(!b.Pieces[0].Lit, hint, $"{name} at {kw} kW: hint 'too low' {hint}, the burn lit it {b.Pieces[0].Lit}");
                }
            Assert.AreEqual(5, low, "too low: log, pole round and 15 kg round at 2 kW; the pole round and the 15 kg round at 5 kW");
        }

        // ARMFUL (Lead 12-11): small rounds stack like logs; a big round needs empty hands
        [Test]
        public void SmallRoundsStackInTheHandsBigOnesNeedEmptyHands()
        {
            Assert.IsTrue(FireRig.CanTake(0, 4, false, false), "a small round into empty hands");
            Assert.IsTrue(FireRig.CanTake(3, 4, false, false), "a fourth small round on three: yes");
            Assert.IsFalse(FireRig.CanTake(4, 4, false, false), "the hands full: no");
            Assert.IsTrue(FireRig.CanTake(0, 4, false, true), "a big round into empty hands");
            Assert.IsFalse(FireRig.CanTake(1, 4, false, true), "a big round on a log: no");
            Assert.IsFalse(FireRig.CanTake(1, 4, true, false), "anything on a big round: no");
            Assert.IsTrue(FireRig.HeldSplits(1, true, true), "a big round held: F splits it");
            Assert.IsTrue(FireRig.HeldSplits(1, false, true), "one small round alone: F splits it (the taught way)");
            Assert.IsFalse(FireRig.HeldSplits(3, false, true), "an armful of small rounds: F cuts the trunk, the round drops at the feet");
            Assert.IsFalse(FireRig.HeldSplits(2, false, false), "logs: never a split from the hands");
        }

        [Test]
        public void WithPiecesInTheHandsTheTrunkEndIsNeverTaken()
        {
            Assert.IsFalse(FireRig.TapTakesEnd(1, 0f, float.MaxValue), "a log in the hands, the end right under the aim");
            Assert.IsFalse(FireRig.TapTakesEnd(3, 0f, 50f));
            Assert.IsTrue(FireRig.TapTakesEnd(0, 0f, 50f), "empty hands and looking at the end: the end");
        }
    }
}
