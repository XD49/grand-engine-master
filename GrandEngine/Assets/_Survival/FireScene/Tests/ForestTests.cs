using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FOREST-1 (director 12-11): the first camp at the edge of a dead-tree stand
    public class ForestTests
    {
        [Test]
        public void TheStandIsTenTreesOnOneSideOfTheCampUnevenlySpaced()
        {
            var fire = new Vector2(3f, -2f); var dir = new Vector2(1f, 1f).normalized;
            for (int seed = 0; seed < 20; seed++)
            {
                var s = FireRig.StandSpots(fire, dir, 10, 12f, 30f, new Vector2(2.5f, 6f), 8f, new System.Random(seed));
                Assert.AreEqual(10, s.Count, $"seed {seed}: ten trees");
                Assert.AreEqual(12f, Vector2.Distance(s[0], fire), 1e-3f, "the nearest 12 m from the fire");
                for (int k = 0; k < s.Count; k++)
                {
                    float d = Vector2.Distance(s[k], fire), nb = float.MaxValue;
                    for (int j = 0; j < s.Count; j++) if (j != k) nb = Mathf.Min(nb, Vector2.Distance(s[k], s[j]));
                    Assert.That(d, Is.InRange(12f - 1e-3f, 30f + 1e-3f), $"seed {seed} tree {k}: 12-30 m from the fire, none within 8 m");
                    Assert.That(nb, Is.InRange(2.5f - 1e-3f, 6f + 1e-3f), $"seed {seed} tree {k}: 2.5-6 m from its nearest neighbour");
                    Assert.LessOrEqual(Vector2.Angle(s[k] - fire, dir), 45f + 1e-3f, "on the stand's side of the camp");
                }
            }
        }

        [Test]
        public void TheSameSeedGivesTheSameStand()
        {
            var a = FireRig.StandSpots(Vector2.zero, Vector2.up, 10, 12f, 30f, new Vector2(2.5f, 6f), 8f, new System.Random(5));
            var b = FireRig.StandSpots(Vector2.zero, Vector2.up, 10, 12f, 30f, new Vector2(2.5f, 6f), 8f, new System.Random(5));
            for (int k = 0; k < a.Count; k++) Assert.AreEqual(a[k], b[k]);
        }

        [Test]
        public void FellingBlowsFollowTheCrossSection()
        {
            var s = ScriptableObject.CreateInstance<FireSceneSettings>();
            Assert.AreEqual(s.chopsToFell, FireRig.FellBlows(s, s.treeDiaM), "today's tree: as before");
            Assert.AreEqual(2, FireRig.FellBlows(s, 0.1f), "a thin pole: never under 2");
            Assert.Greater(FireRig.FellBlows(s, 0.44f), s.chopsToFell, "thicker: more");
            Object.DestroyImmediate(s);
        }
    }
}
