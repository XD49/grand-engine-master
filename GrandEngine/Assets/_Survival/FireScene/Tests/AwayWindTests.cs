using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-AWAY-WIND (home's ruling 12-29): the away fire's wood is eaten by the wind as near him, with the model's own eat
    // (WoodFire.WindEat), at each piece's wind after its shelter kept at the freeze. Off: the death time as before, to the last bit.
    // A save with the switch off is as before; the kept winds go into a save and come back.
    public class AwayWindTests
    {
        [TearDown] public void End() { WoodFireRig.AwayWind = false; }

        static WoodFire Fire(float windMs, float eatPerMs = 0.1f)
        {
            var w = new WoodFire(new WoodFireSettings { windEatPerMs = eatPerMs });
            w.Step(0.01f, Vector2.right, windMs); // the last step's wind (WindNow), as the live fire leaves it at the freeze
            return w;
        }
        // three split logs side by side, burning, as a page leaves the window
        static WoodFireRig.FrozenPage Page(WoodFire w, List<float> wind = null)
        {
            var f = new WoodFireRig.FrozenPage { FrozenAt = 100.0, ClockT = 300f };
            for (int k = 0; k < 3; k++)
            {
                var p = w.MakeOf("log", 11f, 0.45f, 0.1f, new Vector3(k * 0.12f, 0.06f, 0f), new Vector3(k * 0.12f, 0.06f, 0.45f));
                for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Charred = true; p.S[i].Rate = 1f; p.S[i].Kw = 2f; p.S[i].Q = 3f; p.S[i].QOther = 2f; }
                f.Pieces.Add(p);
            }
            f.Fires.Add(new WoodFireRig.FrozenFire { At = new Vector3(0.12f, 0.06f, 0.22f), Kw = 6f, WoodKg = 6f });
            f.WindMs = wind; return f;
        }
        static WoodFireRig.FrozenPage Load(WoodFire w, float[] saved)
        {
            var go = new GameObject("away wind"); go.SetActive(false);
            try { var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); return rig.Decode(saved); }
            finally { Object.DestroyImmediate(go); }
        }
        static double Dies(float windMs, bool on, List<float> kept = null, float eatPerMs = 0.1f)
        {
            WoodFireRig.AwayWind = on; var w = Fire(windMs, eatPerMs); return Load(w, WoodFireRig.Encode(Page(w, kept))).DiesAt;
        }

        [Test]
        public void OffTheDeathTimeIsAsBeforeWhateverTheWind()
        {
            // the away fire already felt the wind before (its keep need and its cooling, at the wind of the freeze): that stays; the eat is not asked
            double noEat = Dies(6f, false, null, 0f), eat = Dies(6f, false, null, 0.1f), kept = Dies(6f, false, new List<float> { 6f, 6f, 6f }, 0.1f);
            Assert.That(noEat, Is.GreaterThan(100.0), "the pile burns a while");
            Assert.That(eat, Is.EqualTo(noEat), "switch off: the wind's eat is not asked while away (as before)");
            Assert.That(kept, Is.EqualTo(noEat), "switch off: kept winds change nothing");
        }

        [Test]
        public void OnTheWindShortensItAndShelterGivesItBack()
        {
            double off = Dies(6f, false), open = Dies(6f, true), sheltered = Dies(6f, true, new List<float> { 0f, 0f, 0f }), half = Dies(6f, true, new List<float> { 3f, 3f, 3f });
            Assert.That(open, Is.LessThan(off), "on, a 6 m/s wind with no shelter kept: it dies sooner");
            Assert.That(half, Is.GreaterThan(open).And.LessThan(off), "half the wind after its shelter: in between");
            Assert.That(sheltered, Is.EqualTo(off), "full shelter at the freeze: no eat, the same to the last bit");
            Assert.That(Dies(0f, true), Is.EqualTo(Dies(0f, false)), "no wind: the switch changes nothing");
        }

        [Test]
        public void TheSameEatAsNearHim()
        {
            var w = Fire(6f);
            Assert.That(w.WindEat(6f), Is.EqualTo(1f + 0.1f * 6f).Within(1e-6f), "the model's eat: 1 + windEatPerMs x wind");
            Assert.That(w.WindEat(20f), Is.EqualTo(1f + 0.1f * 12f).Within(1e-6f), "capped at 12 m/s as near him");
        }

        [Test]
        public void TheKeptWindsGoIntoASaveAndASaveWithoutThemIsAsBefore()
        {
            var w = Fire(6f);
            var plain = WoodFireRig.Encode(Page(w)); var kept = WoodFireRig.Encode(Page(w, new List<float> { 1f, 2f, 3f }));
            Assert.That(kept.Length, Is.EqualTo(plain.Length + 3), "three winds more, at the end");
            WoodFireRig.AwayWind = true; var back = Load(w, kept);
            CollectionAssert.AreEqual(new[] { 1f, 2f, 3f }, back.WindMs, "they come back");
            Assert.That(Load(w, plain).WindMs, Is.Null, "a save without them knows none (the open wind of the freeze is used)");
        }
    }
}
