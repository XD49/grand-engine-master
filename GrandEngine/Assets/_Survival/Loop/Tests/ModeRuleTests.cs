using System.Linq;
using GE.Survival.Fire;
using GE.Survival.Loop;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.Tests
{
    // MODES-1: the two modes and the draw time
    public class ModeRuleTests
    {
        [Test]
        public void TheDrawTakesItsTimeAndTheRifleIsOnItsWayFromThePress()
        {
            var r = new ModeRule();
            Assert.IsFalse(r.Weapon);
            r.ToWeapon(-1, 0.5f);
            Assert.IsTrue(r.Weapon);
            Assert.IsTrue(r.Changing);
            Assert.IsFalse(r.Tick(0.49f));
            Assert.IsTrue(r.Changing);
            Assert.IsFalse(r.Tick(0.02f));
            Assert.IsFalse(r.Changing);
        }

        [Test]
        public void BackInWorkModeTheLastPlaceComesBackOnceAndOnlyAfterTheTime()
        {
            var r = new ModeRule();
            r.ToWeapon(3, 0.5f);
            r.Tick(1f);
            r.ToWork(true, 0.5f);
            Assert.IsFalse(r.Weapon);
            Assert.IsFalse(r.Tick(0.3f));
            Assert.IsTrue(r.Tick(0.3f));
            Assert.AreEqual(3, r.TakePlace());
            Assert.AreEqual(-1, r.TakePlace());
            Assert.IsFalse(r.Tick(0.3f));
        }

        [Test]
        public void WhenWoodFillsHisHandsThePlaceDoesNotComeBack()
        {
            var r = new ModeRule();
            r.ToWeapon(3, 0.5f);
            r.ToWork(false, 0.5f);
            Assert.IsTrue(r.Tick(1f));
            Assert.AreEqual(-1, r.TakePlace());
        }

        [Test]
        public void ANewWorldStartsInWorkMode()
        {
            var r = new ModeRule();
            r.ToWeapon(2, 0.5f);
            r.Reset();
            Assert.IsFalse(r.Weapon || r.Changing);
            Assert.AreEqual(-1, r.Place);
        }

        [Test]
        public void WithTheSwitchOffNothingSaysWeapon()
        {
            Assert.IsFalse(LoopModes.Active);
            Assert.IsFalse(LoopModes.WeaponOut);
            Assert.IsFalse(LoopModes.Changing);
        }

        [Test]
        public void TabIsThePackWithTheSwitchOffAndTheModeWithItOn()
        {
            Assert.AreEqual(Key.Tab, LoopModes.PackKeyWith(false));
            Assert.AreEqual(Key.E, LoopModes.PackKeyWith(true)); // PLAY-FIX-1: the director, 31 Dec (I before)
            Assert.AreEqual(Key.Tab, LoopModes.SwitchKey);
            Assert.AreEqual(Key.Tab, LoopModes.PackKey, "off as the game stands");
            Assert.AreEqual("Tab", LoopModes.PackKeyName);
        }

        [Test]
        public void NoDrawBehindAScreen()
        {
            Assert.IsTrue(LoopModes.KeyCounts(false, false, true, true, false));
            Assert.IsFalse(LoopModes.KeyCounts(true, false, true, true, false), "the pack is open");
            Assert.IsFalse(LoopModes.KeyCounts(false, true, true, true, false), "a list is open");
            Assert.IsFalse(LoopModes.KeyCounts(false, false, false, true, false), "the mouse is free");
            Assert.IsFalse(LoopModes.KeyCounts(false, false, true, false, false), "a list closed on this same press");
            Assert.IsFalse(LoopModes.KeyCounts(false, false, true, true, true), "Alt+Tab");
        }

        // how long a torch with this share of it left flames once it lies on the snow with nothing near it, s
        static float Flames(float cm, float left, float wind, bool keptLit) => Flames(cm, left, wind, keptLit, out _);
        static float Flames(float cm, float left, float wind, bool keptLit, out SegState[] end)
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = w.MakeOf("stick", cm, 0.7f, 0.1f, Vector3.zero, Vector3.right * 0.7f);
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
            TorchRule.Write(p, true, left, 99f);
            w.Pieces.Add(p);
            var t = new LoopTorch.Torch { HandAtA = true, Alight = true, KeepLit = true, FadeS = 9f, Drawn = 1f };
            var was = TorchHook.Step;
            int s = 0;
            try
            {
                if (keptLit)
                {
                    TorchHook.Step = (fire, stick, dt, ms) =>
                    {
                        if (!t.Alight || LoopTorch.UnderSnow(fire, stick)) return false;
                        LoopTorch.Burn(fire, stick, t, dt, ms, -1f);
                        return true;
                    };
                }
                while (s < 4000 && p.S.Any(x => x.S == SegState.Burning))
                {
                    w.Step(0.1f, Vector2.right, wind);
                    s++;
                }
            }
            finally
            {
                TorchHook.Step = was;
            }
            end = p.S.Select(x => x.S).ToArray();
            return s * 0.1f;
        }

        // the Lead's ruling: a burning stick laid at his feet stands the wind it stands in his hand, about 10.8 m/s for a found stick
        // (2 cm), and never goes out as it is laid. Above that it is embers, not dead wood
        [TestCase(0f, true)]
        [TestCase(6f, true)]
        [TestCase(8f, true)]
        [TestCase(10f, true)]
        [TestCase(12f, false)]
        public void AFoundStickLaidForTheRifle(float wind, bool lit)
        {
            foreach (float left in new[] { 0.95f, 0.6f, 0.4f })
            {
                float s = Flames(2f, left, wind, true, out var end);
                if (lit) Assert.Greater(s, 40f, $"{left} of it left, wind {wind} m/s");
                else
                {
                    Assert.Less(s, 1f, $"{left} of it left, wind {wind} m/s");
                    Assert.IsTrue(end.Any(x => x == SegState.Ember), $"embers at {wind} m/s");
                }
            }
        }

        // every thickness: laid down it goes out in the wind that blows it out of his hand, no sooner and no later
        [TestCase(2f)]
        [TestCase(2.5f)]
        [TestCase(4f)]
        public void LaidDownItStandsTheSameWindAsInHisHand(float cm)
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = w.MakeOf("stick", cm, 0.7f, 0.1f, Vector3.zero, Vector3.right * 0.7f);
            float most = TorchRule.OutAtMs(w, p);
            Assert.Greater(Flames(cm, 0.6f, most - 0.2f, true), 40f, $"{cm} cm, just under {most:0.0} m/s");
            Assert.Less(Flames(cm, 0.6f, most + 0.2f, true), 1f, $"{cm} cm, just over {most:0.0} m/s");
        }

        [Test]
        public void TheWindThatBlowsATorchOutByThickness()
        {
            var w = new WoodFire(new WoodFireSettings());
            float Most(float cm, float len = 0.7f) => TorchRule.OutAtMs(w, w.MakeOf("stick", cm, len, 0.1f, Vector3.zero, Vector3.right * len));
            Assert.AreEqual(11.1f, Most(2f), 0.1f, "a found stick");
            Assert.AreEqual(Most(2f), Most(2.5f), 0.01f, "a split stick");
            Assert.AreEqual(Most(2f), Most(2.5f, 1f), 0.01f, "a split stick a metre long");
            Assert.AreEqual(Most(2f), Most(2.5f, 0.45f), 0.01f, "a split stick off a short log");
        }

        // from the hand to his feet: in the very next step of the fire it warms him no less than it did in his hand
        [Test]
        public void LaidAtHisFeetItWarmsHimAtOnce()
        {
            var w = new WoodFire(new WoodFireSettings());
            var chest = new Vector3(0f, 1.2f, 0f);
            var p = w.MakeOf("stick", 2f, 0.7f, 0.1f, new Vector3(0f, 1.2f, 0.5f), new Vector3(0f, 1.6f, 1f));
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
            p.Held = true;
            w.Pieces.Add(p);
            w.Step(0.1f, Vector2.right, 0f);
            float hand = w.FeltC(chest);
            p.Held = false;
            p.A = new Vector3(-0.35f, 0.02f, 0.8f);
            p.B = new Vector3(0.35f, 0.02f, 0.8f);
            p.Layout();
            Assert.GreaterOrEqual(w.FeltC(chest), hand - 0.01f, "before the next step");
            w.Step(0.1f, Vector2.right, 0f);
            Assert.Greater(w.FeltC(chest), hand + 2f, "one step later");
        }

        // frame by frame at 60 and at 20 frames a second: the draw is never over early
        [TestCase(60)]
        [TestCase(20)]
        public void NoFrameInsideTheDrawTimeIsFree(int fps)
        {
            var r = new ModeRule();
            r.ToWeapon(-1, 0.5f);
            int n = 0;
            while (r.Changing)
            {
                r.Tick(1f / fps);
                n++;
            }
            Assert.That(n, Is.InRange(fps / 2, fps / 2 + 1));
        }

        [Test]
        public void ALooseStickGoesOutThatIsWhyItIsKeptLit()
        {
            Assert.Less(Flames(2.5f, 0.6f, 2f, false), 1f);
        }

        [Test]
        public void AGaleStillBlowsItOut()
        {
            Assert.Less(Flames(2.5f, 0.6f, 20f, true), 1f);
        }

        [Test]
        public void UnderTheSnowItIsNoTorch()
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = w.MakeOf("stick", 2.5f, 0.7f, 0.1f, Vector3.zero, Vector3.right * 0.7f);
            p.S[1].S = SegState.Burning;
            Assert.IsFalse(LoopTorch.UnderSnow(w, p));
            p.S[1].Cover = 1f;
            Assert.IsTrue(LoopTorch.UnderSnow(w, p));
        }
    }
}
