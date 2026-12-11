using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // FIRE-WOOD-1: the fire lives on the wood (segments); catching takes real seconds and no wood; a campfire dries wood beside it
    public class WoodFireTests
    {
        const float Dt = 0.1f;
        static void Run(WoodFire f, float s, float wind = 0f) { for (float t = 0f; t < s; t += Dt) f.Step(Dt, Vector2.right, wind); }
        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg, float wet = 0.1f)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f); var p = f.Make(kind, wet, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static void LightAll(WoodFire f) { foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } }
        // a crossed pile: logs and branches in layers, all burning, settled for 20 s
        public static WoodFire FireOf(int logs, int branches, int sticks)
        {
            var f = new WoodFire(new WoodFireSettings()); float y = 0.05f; int n = 0;
            for (int k = 0; k < logs; k++) { Lay(f, "log", new Vector3(((k % 2) - 0.5f) * 0.18f, y + 0.09f * (k / 2), 0f), (k / 2) % 2 == 0 ? 0f : 90f); n++; }
            for (int k = 0; k < branches; k++) Lay(f, "branch", new Vector3(0f, y + 0.1f + 0.04f * k, ((k % 2) - 0.5f) * 0.1f), 45f + 90f * k);
            for (int k = 0; k < sticks; k++) Lay(f, "stick", new Vector3(((k % 2) - 0.5f) * 0.06f, y + 0.12f + 0.02f * k, 0f), 30f * k);
            LightAll(f); Run(f, 20f); return f;
        }
        static float TotalKw(WoodFire f) { float k = 0f; foreach (var g in f.Groups) k += g.Kw; return k; }
        static float CatchS(WoodFire f, WoodPiece p, float maxS = 300f)
        {
            for (float t = 0f; t < maxS; t += Dt) { f.Step(Dt, Vector2.right, 0f); foreach (var s in p.S) if (s.S == SegState.Burning) return t + Dt; }
            return -1f;
        }

        [Test]
        public void ThickerCatchesSlowerAndInLeadsRangeInABigFire()
        {
            string msg = ""; float last = 0f;
            foreach (var (kind, lo, hi) in new[] { ("twig", 0.5f, 3f), ("stick", 2f, 7f), ("branch", 4f, 14f), ("log", 10f, 35f), ("round", 20f, 70f) })
            {
                var f = FireOf(4, 3, 2); float kw = TotalKw(f); var p = Lay(f, kind, new Vector3(0f, 0.32f, 0f), 20f);
                float t = CatchS(f, p); msg += $"{kind} {t:0.0} s in {kw:0} kW; ";
                Assert.That(t, Is.InRange(lo, hi), $"{kind} on a Big fire catches in real seconds ({msg})"); Assert.Greater(t, last, "thicker slower"); last = t;
            }
            Debug.Log("FIRE-WOOD-1 catch on Big: " + msg);
        }

        [Test]
        public void APieceLosesNoWoodBeforeItCatches()
        {
            var f = FireOf(4, 3, 2); var p = Lay(f, "log", new Vector3(0f, 0.32f, 0f), 20f); float kg0 = p.Kg;
            for (float t = 0f; t < 60f && !p.AnyBurning; t += Dt) { f.Step(Dt, Vector2.right, 0f); if (!p.AnyBurning) Assert.AreEqual(kg0, p.Kg, 1e-6f, "heating takes no wood"); }
            Assert.IsTrue(p.AnyBurning, "and then it burns");
        }

        [Test]
        public void WoodDryingBesideACampfireNeverCatches()
        {
            var f = FireOf(2, 2, 2); float kw = TotalKw(f); Assert.That(kw, Is.InRange(8f, 35f), $"a campfire ({kw:0} kW)");
            var p = Lay(f, "log", new Vector3(0.75f, 0.05f, 0f), 0f, 0.4f); float w0 = p.S[0].Water;
            Run(f, 300f); Assert.IsFalse(p.AnyHot, "five minutes beside it: never caught"); Assert.Less(p.S[0].Water, w0, "but it dried");
        }

        [Test]
        public void AMatchLightsATwigNotALogAndALayGrowsIntoAFire()
        {
            var f = new WoodFire(new WoodFireSettings());
            var log = Lay(f, "log", new Vector3(0.5f, 0.05f, 0f), 0f); Assert.AreEqual(WoodFire.LightResult.TooThick, f.Light(log, log.Mid, true));
            var t1 = Lay(f, "twig", new Vector3(0f, 0.01f, 0f), 0f); Lay(f, "twig", new Vector3(0f, 0.025f, 0f), 60f); Lay(f, "stick", new Vector3(0f, 0.04f, 0f), 120f); Lay(f, "stick", new Vector3(0f, 0.06f, 0f), 30f);
            Assert.AreEqual(WoodFire.LightResult.Lit, f.Light(t1, t1.Mid, true));
            Run(f, 10f); int lit = 0; foreach (var p in f.Pieces) if (p.AnyHot) lit++;
            Assert.GreaterOrEqual(lit, 3, "the twigs and sticks caught from one match");
        }

        [Test]
        public void AWetPieceSteamsAndCatchesLater()
        {
            var a = FireOf(4, 3, 2); var dry = Lay(a, "branch", new Vector3(0f, 0.32f, 0f), 20f, 0.1f); float td = CatchS(a, dry);
            var b = FireOf(4, 3, 2); var wet = Lay(b, "branch", new Vector3(0f, 0.32f, 0f), 20f, 0.5f); b.Step(Dt, Vector2.right, 0f);
            Assert.Greater(wet.S[0].DryKgS + wet.S[wet.S.Length - 1].DryKgS, 0f, "it steams"); float tw = CatchS(b, wet);
            Assert.Greater(tw, td * 1.5f, $"wet {tw:0.0} s vs dry {td:0.0} s");
        }

        [Test]
        public void ALogAloneGoesOutThreeTogetherKeepBurning()
        {
            var one = new WoodFire(new WoodFireSettings()); Lay(one, "log", Vector3.zero, 0f); LightAll(one); Run(one, 120f);
            Assert.IsFalse(one.Pieces.Count > 0 && one.Pieces[0].AnyBurning, "a lone log loses its flame");
            var three = FireOf(3, 0, 0); Run(three, 60f); int burning = 0; foreach (var p in three.Pieces) if (p.AnyBurning) burning++;
            Assert.GreaterOrEqual(burning, 2, "three logs keep each other going");
        }

        [Test]
        public void AFedFireLastsMinutesAndOneCampIsCheap()
        {
            var f = FireOf(4, 3, 2); float t = 0f; double worst = 0, sum = 0; int n = 0; float flamesTill = 0f;
            while (TotalKw(f) > 0.5f && t < 7200f)
            {
                f.Step(Dt, Vector2.right, 0f); t += Dt; if (t > 1f) { sum += f.StepMs; n++; if (f.StepMs > worst) worst = f.StepMs; }
                foreach (var p in f.Pieces) if (p.AnyBurning) { flamesTill = t; break; }
            }
            double avg = sum / Mathf.Max(1, n);
            Debug.Log($"FIRE-WOOD-1 a Big fire left alone: flames till {flamesTill / 60f:0.0} real min, embers out at {t / 60f:0.0} real min; step avg {avg:0.0000} ms, worst {worst:0.000} ms");
            Assert.That(t / 60f, Is.InRange(5f, 90f), "minutes of real time, not seconds");
            Assert.Less(avg, 0.1, "one camp steps in well under a tenth of a ms");
        }

        [Test]
        public void Readout()
        {
            var o = "";
            foreach (var (name, lg, br, st) in new[] { ("Small", 0, 1, 2), ("Steady", 2, 2, 2), ("Big", 4, 3, 2) })
                foreach (var kind in new[] { "twig", "branch", "log" })
                {
                    var f = FireOf(lg, br, st); var p = Lay(f, kind, new Vector3(0f, 0.3f, 0f), 20f); float t = 0f, caught = -1f; o += $"{name} +{kind}:";
                    foreach (var at in new[] { 0f, 3f, 10f, 30f, 120f })
                    {
                        while (t < at - 1e-4f) { f.Step(Dt, Vector2.right, 0f); t += Dt; if (caught < 0f && p.AnyBurning) caught = t; }
                        float kw = TotalKw(f), fl = 0f; foreach (var g in f.Groups) fl = Mathf.Max(fl, g.FlameM); o += $" {at:0}s {kw:0.0}kW/{fl:0.00}m";
                    }
                    o += $" (caught {caught:0.0}s)\n";
                }
            // the match lay, second by second
            var f2 = new WoodFire(new WoodFireSettings());
            var t1 = Lay(f2, "twig", new Vector3(0f, 0.01f, 0f), 0f); Lay(f2, "twig", new Vector3(0f, 0.025f, 0f), 60f); Lay(f2, "stick", new Vector3(0f, 0.04f, 0f), 120f); Lay(f2, "stick", new Vector3(0f, 0.06f, 0f), 30f);
            f2.Light(t1, t1.Mid, true); o += "lay:";
            for (int k = 0; k <= 20; k++)
            {
                if (k % 2 == 0) { o += $"\n {k}s"; foreach (var p in f2.Pieces) { o += $" {p.Kind}["; foreach (var g in p.S) o += $"{g.S.ToString()[0]}{g.Heat:0.00}/{g.Q:0.00}kW/w{g.Wet:0.00} "; o += "]"; } }
                for (int j = 0; j < 10; j++) f2.Step(Dt, Vector2.right, 0f);
            }
            foreach (var (name, lg, br, st) in new[] { ("Small", 0, 1, 2), ("Steady", 2, 2, 2), ("Big", 4, 3, 2) }) o += $"\n{name} {TotalKw(FireOf(lg, br, st)):0} kW";
            Debug.Log("FIRE-WOOD-1 READOUT\n" + o);
        }
    }
}
