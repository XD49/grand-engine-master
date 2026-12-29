using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // FIRE-FAT-STICKS-1 (the director 29 Dec, "Let the fat stick burn longer"): switch fire.fat_sticks. Off: the fire as before. On, with the drops
    // rows at 1.6: sticks and kindling burn 1.6 times as thick and hold 2.56 times the wood; the drawn size, the body and the gaps stay.
    public class FatSticksTests
    {
        const float Dt = 0.1f;
        static WoodFire Fire() => new WoodFire(new WoodFireSettings());
        static void On(float k) { WoodFire.FatSticksOn = true; WoodFire.FireKHook = kind => kind == "stick" || kind == "twig" ? k : 1f; }
        [TearDown] public void Off() { WoodFire.FatSticksOn = false; WoodFire.FireKHook = null; }

        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var p = f.Make(kind, 0.1f, mid - Vector3.forward * len * 0.5f, mid + Vector3.forward * len * 0.5f); f.Pieces.Add(p); return p;
        }
        static float Kg0(WoodPiece p) { float k = 0f; foreach (var s in p.S) k += s.Kg0; return k; }

        [Test]
        public void OffAMatchLightsKindlingNotAStick()
        {
            var f = Fire();
            Assert.AreEqual(WoodFire.LightResult.Lit, f.Light(Lay(f, "twig", Vector3.zero), Vector3.zero, true), "off: a match lights one kindling (1 cm)");
            Assert.AreEqual(WoodFire.LightResult.TooThick, f.Light(Lay(f, "stick", Vector3.right), Vector3.right, true), "off: a match does not light one stick (2 cm)");
        }

        [Test]
        public void OnAt16AMatchLightsKindlingNotAStick()
        {
            On(1.6f); var f = Fire();
            var tw = Lay(f, "twig", Vector3.zero); var st = Lay(f, "stick", Vector3.right);
            Assert.AreEqual(1.6f, tw.FireCm, 1e-4f, "on: the fire counts a kindling 1.6 cm"); Assert.AreEqual(3.2f, st.FireCm, 1e-4f, "on: the fire counts a stick 3.2 cm");
            Assert.AreEqual(WoodFire.LightResult.Lit, f.Light(tw, Vector3.zero, true), "on: a match still lights one kindling");
            Assert.AreEqual(WoodFire.LightResult.TooThick, f.Light(st, Vector3.right, true), "on: a match does not light one stick");
        }

        [Test]
        public void OnAt1NothingChanges()
        {
            On(1f); var f = Fire();
            var st = Lay(f, "stick", Vector3.right);
            Assert.AreEqual(2f, st.FireCm, 1e-4f);
            Assert.AreEqual(WoodFire.LightResult.TooThick, f.Light(st, Vector3.right, true), "on with the drops rows at 1: a match still does not light a stick");
            Off(); var g = Fire(); Assert.AreEqual(Kg0(g.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f)), Kg0(f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f)), 1e-6f);
        }

        [Test]
        public void OnTheFuelFollowsButTheSizeStays()
        {
            var f = Fire(); var thin = f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f); var log0 = f.Make("log", 0.1f, Vector3.zero, Vector3.right * 0.45f);
            On(1.6f); var fat = f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f); var log1 = f.Make("log", 0.1f, Vector3.zero, Vector3.right * 0.45f);
            Assert.AreEqual(2.56f, Kg0(fat) / Kg0(thin), 1e-3f, "a fat stick holds 2.56 times the wood");
            Assert.AreEqual(thin.Cm, fat.Cm, 1e-6f, "Cm stays (the look, the body and the gaps build on it)");
            Assert.AreEqual(thin.R, fat.R, 1e-6f, "R stays");
            Assert.AreEqual(Kg0(log0), Kg0(log1), 1e-6f, "a split log does not change");
            Assert.AreEqual(log0.Cm, log1.FireCm, 1e-6f);
        }

        [Test]
        public void ThrowingTheSwitchRefuelsColdWoodOnly()
        {
            var f = Fire(); var cold = Lay(f, "stick", Vector3.zero); var lit = Lay(f, "stick", Vector3.right * 2f);
            float c0 = Kg0(cold), l0 = Kg0(lit); for (int i = 0; i < lit.S.Length; i++) { var s = lit.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; lit.S[i] = s; }
            On(1.6f); f.FireThickAgain();
            Assert.AreEqual(2.56f, Kg0(cold) / c0, 1e-3f, "a cold, whole stick takes the fat fuel");
            Assert.AreEqual(l0, Kg0(lit), 1e-6f, "a burning stick keeps what it has");
            Off(); f.FireThickAgain();
            Assert.AreEqual(c0, Kg0(cold), 1e-5f, "back off: the cold stick is as it was");
        }

        [Test]
        public void OnFourSticksTogetherFlameLonger()
        {
            float Flame(bool on)
            {
                if (on) On(1.6f); else Off();
                var f = Fire();
                for (int k = 0; k < 4; k++) { var p = f.Make("stick", 0f, Vector3.forward * 0.02f * k, Vector3.forward * 0.02f * k + Vector3.right * 0.7f); for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } p.Layout(); f.Pieces.Add(p); }
                float t = 0f, flame = 0f;
                while (t < 20000f) { f.Step(Dt, Vector2.up, 0f); t += Dt; bool any = false, hot = false; foreach (var p in f.Pieces) foreach (var s in p.S) { if (s.S == SegState.Burning) any = true; if (s.S == SegState.Burning || s.S == SegState.Ember) hot = true; } if (any) flame = t; if (!hot) break; }
                return flame;
            }
            float off = Flame(false), on = Flame(true);
            Assert.Greater(on, off * 1.5f, $"four fat sticks flame clearly longer (off {off:0} s, on {on:0} s)");
        }
    }
}
