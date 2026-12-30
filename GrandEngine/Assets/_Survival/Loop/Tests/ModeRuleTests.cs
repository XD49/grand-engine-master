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
            Assert.AreEqual(Key.I, LoopModes.PackKeyWith(true));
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
        static float Flames(float cm, float left, float wind, bool keptLit)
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
            return s * 0.1f;
        }

        // the ruling: a burning stick laid at his feet for the rifle stays lit there, in the wind that leaves it lit in his hand
        [TestCase(0.95f, 60f)]
        [TestCase(0.6f, 60f)]
        [TestCase(0.4f, 40f)]
        public void ATorchLaidForTheRifleStaysLit(float left, float atLeastS)
        {
            foreach (float wind in new[] { 0f, 2f, 4f, 6f })
            {
                float s = Flames(2.5f, left, wind, true);
                Assert.Greater(s, atLeastS, $"{left} of it left, wind {wind} m/s");
            }
        }

        // the wind that blows it out is the one that blows it out in his hand, no more and no less
        [Test]
        public void LaidDownItStandsTheSameWindAsInHisHand()
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = w.MakeOf("stick", 2.5f, 0.7f, 0.1f, Vector3.zero, Vector3.right * 0.7f);
            float most = TorchRule.OutAtMs(w, p);
            Assert.That(most, Is.InRange(6.5f, 8f));
            Assert.Greater(Flames(2.5f, 0.6f, most - 0.2f, true), 60f, $"just under {most:0.0} m/s");
            Assert.Less(Flames(2.5f, 0.6f, most + 0.2f, true), 1f, $"just over {most:0.0} m/s");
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
