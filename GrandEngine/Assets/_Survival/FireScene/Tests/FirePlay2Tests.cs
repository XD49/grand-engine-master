using GE.Survival.Fire;
using GE.Survival.Haul;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-PLAY-2: a lying trunk's part in a fire is fuel in it; oil on snow is weak and sputters; the flame runs along a trail
    public class FirePlay2Tests
    {
        static FireSceneSettings S() => ScriptableObject.CreateInstance<FireSceneSettings>();

        [Test]
        public void ThePartOfATrunkInsideAFirePlaceIsTheChordThroughIt()
        {
            float m = FireRig.ChordIn(new Vector2(-2f, 0f), new Vector2(2f, 0f), Vector2.zero, 0.8f, out float t0, out float t1);
            Assert.AreEqual(1.6f, m, 1e-3f, "across the middle"); Assert.AreEqual(0.3f, t0, 1e-3f); Assert.AreEqual(0.7f, t1, 1e-3f);
            m = FireRig.ChordIn(new Vector2(0.2f, 0f), new Vector2(3.2f, 0f), Vector2.zero, 0.8f, out t0, out t1);
            Assert.AreEqual(0.6f, m, 1e-3f, "an end in the fire"); Assert.AreEqual(0f, t0, 1e-4f);
            Assert.AreEqual(0f, FireRig.ChordIn(new Vector2(-2f, 1f), new Vector2(2f, 1f), Vector2.zero, 0.8f, out _, out _), "beside it, not in it");
            var part = FireRig.TrunkPart(new TrunkSettings(), 0.14f, 0.12f, 1f, 7);
            Assert.AreEqual(Mathf.PI * 0.14f * 0.14f * 360f, part.Kg, 0.05f, "dry wood of one metre of a 28 cm trunk"); Assert.AreEqual(28f, part.Cm, 1e-3f); Assert.AreEqual(7, part.Tag);
        }

        // the director's case: a whole log dragged into the fire, oil poured on it, and nothing happened
        [Test]
        public void ATrunkAcrossAFireCatchesWithOilAndBurnsThroughOnce()
        {
            var s = new BurnSettings { burnClock = 48f }; var wind = new FireWeather(3f); // the game's burn clock (30 min day)
            float[] noOil = Run(s, wind, 0f, 15f, 4), oil = Run(s, wind, 1f, 15f, 4), lowDry = Run(s, wind, 0f, 5f, 1), lowOil = Run(s, wind, 1f, 5f, 1);
            Debug.Log($"TRUNKFIRE low fire (5 kW, one log): dry caught at {lowDry[0]:0.0} s (out {lowDry[1]:0}x, through {lowDry[2] / 60f:0.0} min); 1 l oil caught at {lowOil[0]:0.0} s (out {lowOil[1]:0}x, through {lowOil[2] / 60f:0.0} min)");
            Debug.Log($"TRUNKFIRE no oil: caught at {noOil[0]:0.0} s, out {noOil[1]:0}x, burned through at {noOil[2]:0} s ({noOil[2] / 60f:0.0} min), kg0 {noOil[3]:0.0}");
            Debug.Log($"TRUNKFIRE 1 l oil: caught at {oil[0]:0.0} s, out {oil[1]:0}x, burned through at {oil[2]:0} s ({oil[2] / 60f:0.0} min), oil flare peak {oil[4]:0} kW");
            Assert.Less(oil[0], 15f, "oiled, it catches in seconds (a quarter of the need)");
            Assert.Less(noOil[0], 120f, "an established fire catches it dry too");
            Assert.That(lowOil[0], Is.GreaterThanOrEqualTo(0f).And.LessThan(15f), "a low fire: oil on it makes it catch");
            Assert.That(lowDry[0] < 0f || lowDry[0] > lowOil[0], "a low fire: dry, it catches later or never");
            Assert.AreEqual(0f, oil[1], "once caught, it does not go out while the fire holds");
            Assert.Greater(oil[2], 0f, "it burns through");
        }
        // game seconds: [catch, times it went out after catching, burn-through, part kg, peak kW]
        static float[] Run(BurnSettings s, FireWeather w, float oilL, float kw, int logs)
        {
            var f = new Burn(Vector2.zero) { Kw = kw, CoalsKg = kw / 10f };
            for (int k = 0; k < logs; k++) { var log = FuelPiece.Wood(2f, 8f, 0f); log.Lit = true; log.LitS = 300f; f.Pieces.Add(log); }
            var part = FireRig.TrunkPart(new TrunkSettings(), 0.14f, 0.12f, 1.6f, 1); float kg0 = part.Kg; f.Add(part);
            if (oilL > 0f) f.PourOil(oilL);
            float t = 0f, caught = -1f, through = -1f, outs = 0f, peak = 0f; bool was = false; const float dt = 0.1f;
            while (t < 6f * 3600f)
            {
                // the player keeps the fire fed with a 2 kg log whenever it has under 3 kg besides the trunk's part
                float other = 0f; int idx = -1; for (int k = 0; k < f.Pieces.Count; k++) { if (f.Pieces[k].Tag == 1) idx = k; else other += f.Pieces[k].Kg; }
                if (idx < 0 || f.Pieces[idx].Kg <= 0.03f * kg0) { through = t; break; }
                if (other < 1.5f * logs) f.Add(FuelPiece.Wood(2f, 8f, 0f));
                bool lit = f.Pieces[idx].Lit; if (lit && caught < 0f) caught = t; if (was && !lit) outs++; was = lit;
                f.Step(s, dt, w); t += dt; peak = Mathf.Max(peak, f.Kw);
            }
            return new[] { caught, outs, through, kg0, peak };
        }

        [Test]
        public void OilOnSnowBurnsWeakAndSputtersOutOnBareGroundItBurnsAway()
        {
            var s = new BurnSettings();
            var ground = new OilSpill(s, Vector2.zero, 1f, false); ground.LightByFlame();
            var snow = new OilSpill(s, Vector2.zero, 1f, true); for (int k = 0; k < 100; k++) snow.Step(s, 0.1f); snow.LightByFlame(); // 10 s on the snow before it is lit
            snow.Step(s, 0.1f); ground.Step(s, 0.1f);
            Assert.That(snow.Kw / ground.Kw, Is.InRange(0.45f, 0.7f), "on snow it burns at about half the rate (the top half rate, the soaked part with it)");
            float tg = 0.1f, ts = 0.1f; while (ground.Lit && tg < 600f) { ground.Step(s, 0.1f); tg += 0.1f; } while (snow.Lit && ts < 600f) { snow.Step(s, 0.1f); ts += 0.1f; }
            Debug.Log($"OIL 1 l: bare ground burns {tg:0} s ({ground.BurnedL:0.00} l); on snow (10 s soaking first) {ts:0} s, burned {snow.BurnedL:0.00} l, sputtered out with {snow.SoakedL:0.00} l soaked in");
            Assert.AreEqual(1f, ground.BurnedL, 0.01f, "bare ground: it all burns");
            Assert.IsTrue(snow.Sputtered, "snow: it sputters out"); Assert.Greater(snow.SoakedL, 0.01f, "the soaked oil stays");
            Assert.IsFalse(snow.LightByFlame(), "a sputtered patch in the snow will not take a flame again");
            snow.Pour(s, 0.2f); Assert.IsTrue(snow.LightByFlame(), "fresh oil poured on it takes");
        }

        [Test]
        public void TheFlameRunsAlongATrailFasterOnBareGroundThanOnSnow()
        {
            var s = S();
            Assert.AreEqual(s.trailStepM / s.runMs, FireRig.RunDelayS(s, s.trailStepM, false), 1e-4f);
            Assert.Greater(FireRig.RunDelayS(s, s.trailStepM, true), FireRig.RunDelayS(s, s.trailStepM, false), "slower on snow");
            Debug.Log($"RUN patch every {s.trailStepM} m: {s.runMs} m/s on bare ground, {s.runSnowMs} m/s on snow; pour {s.pourLps} l/s, walking 1.4 m/s lays {1.4f / s.pourLps:0.0} m a litre");
        }
    }
}
