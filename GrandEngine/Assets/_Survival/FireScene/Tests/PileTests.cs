using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // PILE-1 (director 12-11): wood put on a fire stacks into a pile that spreads out, not all in one place
    public class PileTests
    {
        // n pieces of this thickness, fed one after the other: their cells and their heights (the base each lies on)
        static (int[] cell, float[] y0, float[] h) Feed(int n, System.Func<int, (float thick, bool flat)> piece)
        {
            var h = new float[FirePile.CellCount]; var cell = new int[n]; var y0 = new float[n];
            for (int i = 0; i < n; i++) { var (t, f) = piece(i); int c = FirePile.Choose(h, t, f, i); cell[i] = c; y0[i] = h[c]; h[c] += t; }
            return (cell, y0, h);
        }
        static float RingMean(float[] h, int ring) { float s = 0f; int n = 0; for (int c = 0; c < FirePile.CellCount; c++) if (FirePile.RingOf(c) == ring) { s += h[c]; n++; } return s / n; }

        [Test]
        public void TwigsOnAFireStackUpBeforeTheySpread()
        {
            var (cell, y0, _) = Feed(4, i => (0.024f, false));
            Assert.That(cell[0], Is.EqualTo(0), "the first goes in the middle");
            int onTop = 0; for (int i = 1; i < 4; i++) if (y0[i] > 0.01f) onTop++;
            Assert.That(onTop, Is.GreaterThan(0), "the next ones lie on top of what is there, not beside it on the ground");
        }

        [Test]
        public void ABigFeedIsAConeNoSteeperThanItsSlopeAndSpreadsOutward()
        {
            var (cell, _, h) = Feed(60, i => (i % 3 == 0 ? 0.096f : 0.03f, false));
            int maxRing = 0; foreach (var c in cell) maxRing = Mathf.Max(maxRing, FirePile.RingOf(c));
            Assert.That(maxRing, Is.GreaterThanOrEqualTo(2), "60 pieces spread over at least three rings");
            for (int r = 0; r < maxRing; r++)
                Assert.That(RingMean(h, r) - RingMean(h, r + 1), Is.LessThanOrEqualTo(FirePile.Step * FirePile.Slope + 0.1f), $"ring {r} over ring {r + 1}: no steeper than the slope (plus one piece)");
            Assert.That(RingMean(h, 0), Is.GreaterThan(RingMean(h, maxRing)), "highest in the middle");
        }

        [Test]
        public void NoTwoPiecesShareAPlace()
        {
            var (cell, y0, _) = Feed(60, i => (0.03f + 0.01f * (i % 5), i % 10 == 9));
            for (int i = 0; i < cell.Length; i++) for (int j = i + 1; j < cell.Length; j++)
                Assert.That(cell[i] == cell[j] && Mathf.Abs(y0[i] - y0[j]) < 1e-4f, Is.False, $"pieces {i} and {j} in one cell at one height");
        }

        [Test]
        public void ARoundGoesLowOnTheBedNotOnTopOfTheKindling()
        {
            var h = new float[FirePile.CellCount];
            for (int i = 0; i < 8; i++) h[FirePile.Choose(h, 0.03f, false, i)] += 0.03f;
            int c = FirePile.Choose(h, 0.4f, true, 8);
            Assert.That(h[c], Is.LessThanOrEqualTo(FirePile.FlatLowM), "a round lies low");
        }

        [Test]
        public void TheSamePiecesMakeTheSamePile()
        {
            var a = Feed(30, i => (0.02f + 0.004f * (i % 7), i % 9 == 0)); var b = Feed(30, i => (0.02f + 0.004f * (i % 7), i % 9 == 0));
            Assert.That(a.cell, Is.EqualTo(b.cell));
        }

        // TEEPEE (director 12-12): long pieces stand up; an upright open pile draws harder than a flat heap
        [Test]
        public void BranchesAndLogsAreLongEnoughToStandInATeepee()
        {
            Assert.That(FirePieces.StickCap(0.4f), Is.LessThan(0.6f), "kindling short");
            Assert.That(FirePieces.StickCap(2.5f), Is.GreaterThanOrEqualTo(1.0f), "a branch about a metre");
            Assert.That(FirePieces.StickCap(8f), Is.LessThanOrEqualTo(1.3f));
        }

        [Test]
        public void AnOpenTeepeeDrawsHarderThanAFlatHeap()
        {
            Assert.That(FireView.DrawOf(0.3f, 0.6f), Is.EqualTo(1f).Within(1e-4f), "a heap half as high as it is wide: no extra draw");
            Assert.That(FireView.DrawOf(0.9f, 0.35f), Is.EqualTo(1.5f).Within(1e-4f), "a teepee 2.5x as high as its base radius: the most");
            Assert.That(FireView.DrawOf(0.5f, 0.5f), Is.InRange(1.1f, 1.3f));
        }

        [Test]
        public void TheNearestCellIsTheOneUnderThePoint()
        {
            for (int c = 0; c < FirePile.CellCount; c += 7) Assert.That(FirePile.Nearest(FirePile.CellXZ(c)), Is.EqualTo(c));
        }

        [Test]
        public void CellsSitOnTheirRings()
        {
            for (int c = 0; c < FirePile.CellCount; c++) Assert.That(FirePile.CellXZ(c).magnitude, Is.EqualTo(FirePile.RingOf(c) * FirePile.Step).Within(1e-4f));
        }
    }
}
