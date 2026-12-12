using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // CUT-1: the swing counts and what a tree gives (density 500, swings doubled)
    public class WoodCutTests
    {
        static readonly WoodCutSettings S = new WoodCutSettings();

        [Test]
        public void AThick40cmTreeIsAbout180SwingsInAll()
        {
            var t = WoodCut.Totals(S, 40f, 10f, 6.75f);
            Debug.Log($"40 cm tree: fell {t.Fell}, {t.Cuts} cuts {t.CutSwings} swings, {t.Rounds} rounds ({t.Splits} split {t.SplitSwings} swings, {t.Small} small), {t.Logs} logs, all {t.All} swings; stem {t.StemKg:0} kg, top {t.TopKg:0} kg");
            Assert.That(t.All, Is.InRange(165, 195));
            Assert.That(t.Fell, Is.EqualTo(12));
            Assert.That(t.Logs, Is.EqualTo(t.Splits * 6));
        }

        [Test]
        public void AThinPoleStaysQuick()
        {
            var t = WoodCut.Totals(S, 7f, 6f, 2.6f);
            Assert.That(t.Fell, Is.EqualTo(2));
            Assert.That(t.CutSwings, Is.EqualTo(t.Cuts), "one swing a cut");
            Assert.That(t.All, Is.LessThanOrEqualTo(6));
            Assert.That(t.StemKg + t.TopKg, Is.InRange(4f, 6f), "a pole near camp is about 5 kg");
        }

        [Test]
        public void CutsFollowThickness()
        {
            Assert.That(WoodCut.CutSwings(S, 0.10f), Is.EqualTo(1));
            Assert.That(WoodCut.CutSwings(S, 0.40f), Is.EqualTo(8));
            Assert.That(WoodCut.CutSwings(S, 0.25f), Is.InRange(3, 6));
            Assert.That(WoodCut.SplitSwings(S, 0.18f), Is.EqualTo(0), "a small round is not split");
            Assert.That(WoodCut.SplitSwings(S, 0.40f), Is.EqualTo(9));
        }

        [Test]
        public void TheNextCutIsARoundOnAThickStemAndALengthOnAThinOne()
        {
            Assert.That(WoodCut.NextCutM(S, new Stem { ButtCm = 30f, TopCm = 20f, Len = 3f }), Is.EqualTo(S.roundM));
            Assert.That(WoodCut.NextCutM(S, new Stem { ButtCm = 7f, TopCm = 6f, Len = 2.6f }), Is.EqualTo(S.poleCutM));
            Assert.That(WoodCut.NextCutM(S, new Stem { ButtCm = 30f, TopCm = 29f, Len = 0.5f }), Is.EqualTo(-1f), "the rest goes as one piece");
        }

        [Test]
        public void MassIsKeptThroughTheEquivalentCylinder()
        {
            float kg = WoodCut.FrustumKg(S, 40f, 35f, 0.33f), cm = WoodCut.EqCm(S, kg, 0.33f);
            float back = Mathf.PI * (cm / 200f) * (cm / 200f) * 0.33f * 500f;
            Assert.That(back, Is.EqualTo(kg).Within(0.01f));
            Assert.That(kg, Is.InRange(17f, 20f), "a butt round off a 40 cm tree");
        }
    }
}
