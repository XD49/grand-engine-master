using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // DRY-1 (director 12-12): wood by the fire dries (about 5 min for a wet log by a campfire), out to a reach that grows with the
    // fire; snow sits on open wood as snow and soaks in only where heat melts it; picking a piece up shakes most of it off; under a
    // roof no snow lands. Lighting, burning and the wet-wood catching rules do not move (the A/B test runs them with the new drying off)
    public class WoodDryTests
    {
        const float Dt = 0.1f;
        static void Run(WoodFire f, float s, float snow = 0f) { for (float t = 0f; t < s; t += Dt) f.Step(Dt, Vector2.right, 0f, snow); }
        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg, float wet)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f); var p = f.Make(kind, wet, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static WoodFire Campfire(WoodFireSettings s)
        {
            var f = new WoodFire(s);
            Lay(f, "log", new Vector3(-0.09f, 0.05f, 0f), 0f, 0.1f); Lay(f, "log", new Vector3(0.09f, 0.05f, 0f), 0f, 0.1f); Lay(f, "branch", new Vector3(0f, 0.15f, 0f), 90f, 0.1f);
            Lay(f, "stick", new Vector3(0f, 0.18f, 0f), 45f, 0.1f); Lay(f, "stick", new Vector3(0f, 0.2f, 0f), 135f, 0.1f);
            foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.S = SegState.Burning; g.Heat = 1f; g.Charred = true; p.S[i] = g; }
            Run(f, 10f); return f;
        }
        static float Kw(WoodFire f) { float k = 0f; foreach (var g in f.Groups) k += g.Kw; return k; }
        // the fire is kept the same size: its wood is topped back up each second (the gate feeds it with real keys)
        static float DryS(WoodFire f, WoodPiece p, float to, float maxS)
        {
            var kg0 = new float[f.Pieces.Count][]; for (int k = 0; k < f.Pieces.Count; k++) { kg0[k] = new float[f.Pieces[k].S.Length]; for (int i = 0; i < kg0[k].Length; i++) kg0[k][i] = f.Pieces[k].S[i].Kg; }
            for (float t = 0f; t < maxS; t += Dt)
            {
                f.Step(Dt, Vector2.right, 0f);
                if (Mathf.Repeat(t, 1f) < Dt) for (int k = 0; k < kg0.Length; k++) { var q = f.Pieces[k]; if (q == p) continue; for (int i = 0; i < q.S.Length; i++) { var g = q.S[i]; if (g.S == SegState.Burning) { g.Kg = kg0[k][i]; q.S[i] = g; } } }
                if (p.Wet <= to) return t + Dt;
            }
            return -1f;
        }

        [Test]
        public void AWetLogByACampfireIsDryInAboutFiveMinutesAndNotAtThreeMetres()
        {
            var f = Campfire(new WoodFireSettings()); float kw = Kw(f); Assert.That(kw, Is.InRange(8f, 30f), $"a campfire ({kw:0} kW)");
            // the tuning point: a step back from the flames, 1 m from the middle of a 15 kW campfire, 5 min (a bigger campfire: quicker, as 1 / kW)
            var near = Lay(f, "log", new Vector3(0f, 0.055f, 1.0f), 90f, 0.35f); var far = Lay(f, "log", new Vector3(0f, 0.055f, -3f), 90f, 0.35f);
            float s = DryS(f, near, 0.15f, 1800f);
            var f6 = Campfire(new WoodFireSettings()); var n6 = Lay(f6, "log", new Vector3(0f, 0.055f, 0.6f), 90f, 0.35f); float s6 = DryS(f6, n6, 0.15f, 900f);
            Debug.Log($"DRY-1 a {kw:0} kW campfire: 35% wet log dry (15%) after {s / 60f:0.0} min at 1 m, {s6 / 60f:0.0} min at 0.6 m; at 3 m {far.Wet * 100f:0}%; drying reach {WoodFire.DryReachM(f.Set, kw):0.0} m");
            Assert.That(s * kw / 15f, Is.InRange(3.5f * 60f, 7f * 60f), $"about 5 min of play a step back from a 15 kW campfire (this one {kw:0.0} kW: {s:0} s; at 0.6 m {s6:0} s)");
            Assert.IsFalse(near.AnyHot, "it dried; it did not catch");
            Assert.Greater(far.Wet, 0.34f, "3 m off a campfire: no drying");
        }

        [Test]
        public void TheDryingReachGrowsWithTheFire()
        {
            var s = new WoodFireSettings();
            Assert.That(WoodFire.DryReachM(s, 15f), Is.InRange(1.0f, 1.4f)); Assert.That(WoodFire.DryReachM(s, 100f), Is.InRange(2.7f, 3.4f)); Assert.That(WoodFire.DryReachM(s, 250f), Is.InRange(4.5f, 5.5f));
        }

        [Test]
        public void SnowSitsOnOpenWoodAsSnowAndSoaksInOnlyNearHeat()
        {
            var f = new WoodFire(new WoodFireSettings()); var log = Lay(f, "log", new Vector3(0f, 0.055f, 0f), 0f, 0.1f); float w0 = log.Wet;
            Run(f, 3600f, 8f);
            Assert.Greater(log.SnowKg, 0.05f, "a cap grew"); Assert.AreEqual(w0, log.Wet, 1e-5f, "the wood stays dry inside in the cold");
            float cap = log.SnowKg, side = log.Cm / 100f * log.Len; Assert.LessOrEqual(cap, f.Set.snowCapKgM2 * side + 1e-4f, "up to the cap");
            // brought to the fire: the cap melts, half soaks in, then it dries
            var c = Campfire(new WoodFireSettings()); c.Pieces.Add(log); log.A += new Vector3(0f, 0f, 0.6f); log.B += new Vector3(0f, 0f, 0.6f); log.Layout();
            float peak = log.Wet; for (float t = 0f; t < 60f; t += Dt) { c.Step(Dt, Vector2.right, 0f); peak = Mathf.Max(peak, log.Wet); }
            Debug.Log($"DRY-1 a capped log ({cap:0.00} kg snow) by the campfire: wet {w0 * 100f:0}% -> peak {peak * 100f:0}%, snow left {log.SnowKg:0.000} kg");
            Assert.Less(log.SnowKg, cap * 0.2f, "the cap melts by the fire"); Assert.Greater(peak, w0 + 0.03f, "the melt soaks in");
        }

        [Test]
        public void PickingItUpShakesTheSnowOffAndARoofKeepsItOff()
        {
            var f = new WoodFire(new WoodFireSettings());
            var open = Lay(f, "log", new Vector3(0f, 0.055f, 0f), 0f, 0.1f); var roofed = Lay(f, "log", new Vector3(3f, 0.055f, 0f), 0f, 0.1f);
            var b = new Bounds(); b.SetMinMax(new Vector3(2.4f, -1f, -0.6f), new Vector3(3.6f, 0.9f, 0.6f)); f.Roofs.Add(b);
            Run(f, 1800f, 8f);
            Assert.Greater(open.SnowKg, 0.02f); Assert.AreEqual(0f, roofed.SnowKg, 1e-6f, "under the board: no snow");
            float cap = open.SnowKg; open.Held = true; f.Step(Dt, Vector2.right, 0f, 8f);
            Assert.AreEqual(cap * (1f - f.Set.shakeShare), open.SnowKg, cap * 0.02f, "picked up: most of it shaken off");
            roofed.S[0].Water = 0.35f * roofed.S[0].Kg; Run(f, 600f, 8f); Assert.Less(roofed.S[0].Wet, 0.35f, "under the board it dries, slowly"); Assert.Greater(roofed.S[0].Wet, 0.2f, "slowly");
        }

        // A/B: the same fires with the new drying on and off. Wood put on a fire (wet or dry) catches at the same second, a pile burns
        // down at the same second, a match lights the same lay: DRY-1 only touches wood no flame touches
        [Test]
        public void LightingAndBurningDoNotMove()
        {
            string Trace(float awayBoost)
            {
                var s = new WoodFireSettings { dryAwayBoost = awayBoost };
                var o = "";
                foreach (var wet in new[] { 0.1f, 0.35f, 0.5f })
                {
                    var f = Campfire(s); var p = Lay(f, "log", new Vector3(0f, 0.27f, 0f), 30f, wet); float t = 0f;
                    while (!p.AnyBurning && t < 300f) { f.Step(Dt, Vector2.right, 0f); t += Dt; } o += $"log {wet:0.00} on the fire catches {t:0.0} s; ";
                    while (Kw(f) > 0.5f && t < 7200f) { f.Step(Dt, Vector2.right, 0f); t += Dt; } o += $"out {t:0} s; ";
                }
                var m = new WoodFire(s); var tw = Lay(m, "twig", new Vector3(0f, 0.01f, 0f), 0f, 0.12f); Lay(m, "stick", new Vector3(0f, 0.03f, 0f), 60f, 0.12f); Lay(m, "log", new Vector3(0f, 0.09f, 0f), 120f, 0.12f);
                o += $"match {m.Light(tw, tw.Mid, true)}; "; float u = 0f; while (u < 120f) { m.Step(Dt, Vector2.right, 0f); u += Dt; } int hot = 0; foreach (var q in m.Pieces) if (q.AnyHot) hot++; o += $"{hot} alight after 2 min";
                return o;
            }
            string off = Trace(0f), on = Trace(new WoodFireSettings().dryAwayBoost);
            Debug.Log("DRY-1 A/B lighting and burning\n off: " + off + "\n on:  " + on);
            Assert.AreEqual(off, on);
        }
    }
}
