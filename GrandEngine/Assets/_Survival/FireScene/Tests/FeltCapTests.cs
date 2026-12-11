using NUnit.Framework;

namespace GE.Survival.FireScene.Tests
{
    // Lead call 12-11: the felt fire heat eases toward the cap (+35) and never passes it; small heat is left alone
    public class FeltCapTests
    {
        [Test]
        public void FeltHeatEasesTowardTheCap()
        {
            Assert.AreEqual(10f, FireRig.FeltCap(10f, 35f), 1e-4f, "under half the cap: unchanged");
            Assert.AreEqual(0f, FireRig.FeltCap(0f, 35f), 1e-4f);
            float big = FireRig.FeltCap(81f, 35f), mid = FireRig.FeltCap(27f, 35f);
            Assert.That(big, Is.LessThanOrEqualTo(35f).And.GreaterThan(33f), "a 24 kW fire at 1.5 m: about +35");
            Assert.That(mid, Is.LessThan(big).And.GreaterThan(17.5f), "still ordered: lee hotter than windward");
            Assert.That(FireRig.FeltCap(1000f, 35f), Is.LessThanOrEqualTo(35f));
            Assert.AreEqual(81f, FireRig.FeltCap(81f, 0f), 1e-4f, "cap 0 = off");
        }

        // fix c: a twig piece's size and mass agree: it is a handful of real 0.4 cm twigs
        [Test]
        public void ATwigPieceIsAHandfulOfRealTwigs()
        {
            var s = UnityEngine.ScriptableObject.CreateInstance<FireSceneSettings>();
            int n = FireRig.TwigsInHandful(s.twig, s.twigLenM, s.deadWet); float th = FireRig.HandfulM(s.twig, s.twigLenM, s.deadWet);
            float one = s.twig.x / n, vol = UnityEngine.Mathf.PI * UnityEngine.Mathf.Pow(s.twig.y / 200f, 2f) * s.twigLenM;
            UnityEngine.Debug.Log($"FIRE twig piece {s.twig.x * 1000f:0} g = {n} twigs of {s.twig.y} cm x {s.twigLenM * 100f:0} cm ({one * 1000f:0.0} g dry each, {one / vol:0} kg/m3 dry), a handful {th * 100f:0.0} cm thick");
            Assert.That(n, Is.InRange(15, 80), "a handful, not one ten-metre twig");
            Assert.That(one / vol, Is.InRange(330f, 400f), "one twig weighs what dry spruce of its size weighs");
            Assert.That(th, Is.InRange(0.015f, 0.06f), "a handful 1.5-6 cm thick");
            UnityEngine.Object.DestroyImmediate(s);
        }
    }
}
