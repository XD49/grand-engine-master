using System.Collections.Generic;
using GE.Survival.Haul;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // TRUNK9 (gate run 7, step 5): split logs landed past the trunk's end and against it, out of the reach the body could get to
    public class SplitLogTests
    {
        static readonly (Vector2 a, Vector2 b, float r)[] Trunk1 = { (new Vector2(0f, 0f), new Vector2(0f, -6f), 0.2f) };

        static IEnumerable<Vector2> Spots(Vector2 round, Vector2 player, IReadOnlyList<(Vector2 a, Vector2 b, float r)> trunks)
        {
            for (int i = 0; i <= 10; i++) for (int j = 0; j <= 4; j++) yield return FireRig.LogSpot(round, player, i / 10f, j / 4f, trunks);
        }

        [Test]
        public void SplitLogsLandOnThePlayersSideClearOfTheTrunk()
        {
            // the gate's case: the round set down by the trunk's end, the player beside it; and a round lying right against the trunk
            var cases = new[] { (round: new Vector2(0.55f, -0.3f), player: new Vector2(1.1f, 0.3f)), (round: new Vector2(0.25f, -2f), player: new Vector2(1.2f, -2f)), (round: new Vector2(0.1f, -3f), player: new Vector2(0.9f, -3.5f)) };
            foreach (var (round, player) in cases)
                foreach (var p in Spots(round, player, Trunk1))
                {
                    var (a, b, r) = Trunk1[0]; var q = TrunkRules.Closest(a, b, p);
                    Assert.GreaterOrEqual(Vector2.Distance(p, q), r + FireRig.LogClearM - 1e-4f, $"{p}: against or under the trunk");
                    float k = Vector2.Dot(p - a, b - a) / (b - a).sqrMagnitude;
                    if (k > 0f && k < 1f) Assert.Greater(p.x, 0f, $"{p}: on the far side of the trunk from the player");
                    Assert.LessOrEqual(Vector2.Distance(p, player), 2f, $"{p}: within the pick reach of where the player stands");
                }
        }

        [Test]
        public void ARoundInTheOpenSplitsTowardThePlayer()
        {
            var none = new (Vector2, Vector2, float)[0]; var round = Vector2.zero; var player = new Vector2(0f, 1.2f);
            foreach (var p in Spots(round, player, none))
            {
                float d = p.magnitude; Assert.That(d, Is.InRange(0.3f - 1e-4f, 0.7f + 1e-4f));
                Assert.LessOrEqual(Vector2.Angle(p, player), 60f + 1e-3f, "within 60 deg of the way to the player");
            }
        }

        // a piece lying against the trunk's far side is still in the normal pick reach from a body held off by the trunk's near side
        [Test]
        public void APieceAgainstTheTrunkIsInReachAcrossIt()
        {
            var set = ScriptableObject.CreateInstance<FireSceneSettings>(); var ts = new TrunkSettings();
            const float thickest = 0.3f, logR = 0.08f; // the dead tree's trunk radius is 0.2 m; a heavier trunk up to 0.3 m
            float bodyOff = thickest + ts.bodyR, pieceOff = thickest + FireRig.LogClearM + logR;
            Assert.LessOrEqual(bodyOff + pieceOff, set.reachM, "across the trunk, within reach");
            Object.DestroyImmediate(set);
        }
    }
}
