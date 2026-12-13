using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // CUT-1: the swing counts and what a tree gives (density 500, swings doubled)
    public class WoodCutTests
    {
        // the CUT-1 sketch numbers (workMul 1, no CUT-1c buck / split share); CUT-1b's x2 and CUT-1c's share are checked on their own below
        static readonly WoodCutSettings S = new WoodCutSettings { workMul = 1f, buckMul = 1f, splitMul = 1f };

        [Test]
        public void WorkMulDoublesEveryCutThinOnesToo()
        {
            var x2 = new WoodCutSettings { workMul = 2f, buckMul = 1f, splitMul = 1f };
            Assert.That(WoodCut.FellSwings(x2, 0.40f), Is.EqualTo(2 * WoodCut.FellSwings(S, 0.40f)));
            Assert.That(WoodCut.FellSwings(x2, 0.07f), Is.EqualTo(4), "a pole: fellMin x2");
            Assert.That(WoodCut.CutSwings(x2, 0.10f), Is.EqualTo(2), "a thin cut: one swing x2");
            Assert.That(WoodCut.CutSwings(x2, 0.40f), Is.EqualTo(16));
            Assert.That(WoodCut.SplitSwings(x2, 0.40f), Is.EqualTo(18));
            var a = WoodCut.Totals(S, 40f, 10f, 6.75f); var b = WoodCut.Totals(x2, 40f, 10f, 6.75f);
            Assert.That(b.All, Is.InRange(2 * a.All - 4, 2 * a.All + 4));
        }

        // CUT-1c (director 12-13): the game's own settings; felling and thin cuts keep workMul 2, bucking and splitting thick wood x0.6
        [Test]
        public void BuckAndSplitShareLeavesFellAndThinCutsAlone()
        {
            var g = new WoodCutSettings(); var old = new WoodCutSettings { buckMul = 1f, splitMul = 1f };
            Assert.That(WoodCut.FellSwings(g, 0.40f), Is.EqualTo(WoodCut.FellSwings(old, 0.40f)), "felling the thick tree unchanged");
            Assert.That(WoodCut.FellSwings(g, 0.07f), Is.EqualTo(WoodCut.FellSwings(old, 0.07f)), "felling a pole unchanged");
            Assert.That(WoodCut.CutSwings(g, 0.10f), Is.EqualTo(WoodCut.CutSwings(old, 0.10f)), "a thin cut unchanged");
            Assert.That(WoodCut.CutSwings(g, 0.14f), Is.EqualTo(WoodCut.CutSwings(old, 0.14f)), "a thin cut unchanged");
            Assert.That(WoodCut.CutSwings(g, 0.40f), Is.EqualTo(10), "a cross cut through 40 cm: 16 -> 10");
            Assert.That(WoodCut.SplitSwings(g, 0.40f), Is.EqualTo(11), "splitting a 40 cm round: 18 -> 11");
            var a = WoodCut.Totals(old, 40f, 10f, 6.75f); var b = WoodCut.Totals(g, 40f, 10f, 6.75f);
            var line = new System.Text.StringBuilder("CUT-1c swings by diameter, cm: cross cut old -> new / split old -> new:");
            foreach (var cm in new[] { 10, 15, 20, 25, 30, 35, 40 }) line.Append($"  {cm}: {WoodCut.CutSwings(old, cm * 0.01f)}->{WoodCut.CutSwings(g, cm * 0.01f)} / {WoodCut.SplitSwings(old, cm * 0.01f)}->{WoodCut.SplitSwings(g, cm * 0.01f)}");
            Debug.Log(line + $"\nthe 40 cm tree: fell {a.Fell}->{b.Fell}, cuts {a.CutSwings}->{b.CutSwings}, splits {a.SplitSwings}->{b.SplitSwings}, all {a.All}->{b.All}");
            Assert.That(b.Fell, Is.EqualTo(a.Fell));
            Assert.That(b.CutSwings, Is.InRange(a.CutSwings * 0.5f, a.CutSwings * 0.7f));
            Assert.That(b.SplitSwings, Is.InRange(a.SplitSwings * 0.5f, a.SplitSwings * 0.7f));
        }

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
