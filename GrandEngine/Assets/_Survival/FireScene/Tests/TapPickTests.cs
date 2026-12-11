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
        public void WithPiecesInTheHandsTheTrunkEndIsNeverTaken()
        {
            Assert.IsFalse(FireRig.TapTakesEnd(1, 0f, float.MaxValue), "a log in the hands, the end right under the aim");
            Assert.IsFalse(FireRig.TapTakesEnd(3, 0f, 50f));
            Assert.IsTrue(FireRig.TapTakesEnd(0, 0f, 50f), "empty hands and looking at the end: the end");
        }
    }
}
