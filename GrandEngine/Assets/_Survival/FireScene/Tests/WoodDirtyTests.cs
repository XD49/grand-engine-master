using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // WOOD-DRAW b (the Lead 12-12): no stale wood. A cold, still piece is not drawn again; a piece that starts burning, moves, chars,
    // dries, gets snowed on or is removed says so
    public class WoodDirtyTests
    {
        WoodFire w; WoodDirty d; WoodPiece p;
        [SetUp]
        public void Make()
        {
            w = new WoodFire(null); d = new WoodDirty();
            p = w.Make("log", 0.2f, new Vector3(0f, 0.06f, 0f), new Vector3(0.45f, 0.06f, 0f)); w.Pieces.Add(p);
            d.Sweep(w.Pieces);
            Assert.That(d.Changed(p), Is.True, "a new piece is drawn");
            Assert.That(d.Changed(p), Is.False, "a cold piece that did not change is not drawn again");
            Assert.That(WoodDirty.Live(p), Is.False, "a cold piece is not live");
        }

        [Test]
        public void StartingToBurnMakesItLive() { p.S[0].S = SegState.Burning; Assert.That(WoodDirty.Live(p), Is.True); }
        [Test]
        public void HeatingTillItGlowsMakesItLive() { p.S[1].Heat = 0.7f; Assert.That(WoodDirty.Live(p), Is.True); }
        [Test]
        public void EmbersAreLive() { p.S[0].S = SegState.Ember; Assert.That(WoodDirty.Live(p), Is.True); }
        [Test]
        public void MovingMarksIt() { p.A.y += 0.001f; p.B.y += 0.001f; p.Layout(); Assert.That(d.Changed(p), Is.True); Assert.That(d.Changed(p), Is.False); }
        [Test]
        public void CharringMarksIt() { p.S[1].Charred = true; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void WarmingBelowTheGlowMarksIt() { p.S[0].Heat = 0.3f; Assert.That(WoodDirty.Live(p), Is.False); Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void DryingMarksIt() { p.S[0].Water *= 0.99f; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void BurningThinnerMarksIt() { p.S[0].Kg *= 0.99f; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void SnowOnItMarksIt() { p.S[1].SnowKg += 0.003f; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void TakenInHandMarksIt() { p.Held = true; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void AshMarksIt() { p.S[1].S = SegState.Ash; Assert.That(d.Changed(p), Is.True); }
        [Test]
        public void RemovedIsReported()
        {
            w.Pieces.Remove(p); d.Sweep(w.Pieces);
            Assert.That(d.Removed, Does.Contain(p));
            d.Sweep(w.Pieces); Assert.That(d.Removed, Is.Empty, "reported once");
        }
        [Test]
        public void AFireOfManyPiecesMarksOnlyWhatChanged()
        {
            for (int k = 0; k < 50; k++) { var q = w.Make("stick", 0.1f, new Vector3(k, 0.01f, 1f), new Vector3(k + 0.7f, 0.01f, 1f)); w.Pieces.Add(q); }
            d.Sweep(w.Pieces); foreach (var q in w.Pieces) d.Changed(q);
            w.Pieces[10].S[0].SnowKg += 0.01f; w.Pieces[20].A.x += 0.01f;
            int n = 0; foreach (var q in w.Pieces) if (d.Changed(q) || WoodDirty.Live(q)) n++;
            Assert.That(n, Is.EqualTo(2));
        }
    }
}
