using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-PLAY-3: one catch curve in a living fire; poured oil burns by the litre; a lit piece laid on a dry lay lights it
    public class FirePlay3Tests
    {
        static BurnSettings X48() => new BurnSettings { burnClock = 48f };
        static float CatchAt(BurnSettings s, FuelPiece p, float kw, float maxS = 900f, float dt = 0.02f)
        {
            var b = new Burn(Vector2.zero, true); b.Add(p);
            for (float t = 0f; t < maxS; t += dt) { b.Kw = kw; b.CoalsKg = 0f; b.Step(s, dt, new FireWeather(0f)); if (b.Pieces.Count > 0 && b.Pieces[0].Lit) return t + dt; }
            return -1f;
        }
        static Burn FireOf(BurnSettings s, int logs, int branches)
        {
            var b = new Burn(Vector2.zero, true);
            for (int k = 0; k < branches; k++) { var p = FuelPiece.Wood(0.4f, 2.5f, 0.08f); p.Lit = true; b.AddKeepLit(s, p); }
            for (int k = 0; k < logs; k++) { var p = FuelPiece.Wood(2f, 8f, 0.08f); p.Lit = true; b.AddKeepLit(s, p); }
            for (int k = 0; k < 200; k++) b.Step(s, 0.05f, new FireWeather(2f)); return b;
        }

        [Test]
        public void EveryDryPieceCatchesInALivingFireThickerSlower()
        {
            var s = X48(); float twig = CatchAt(s, FuelPiece.Wood(0.05f, 0.4f, 0.08f), 2f), branch = CatchAt(s, FuelPiece.Wood(0.4f, 2.5f, 0.08f), 2f);
            float log = CatchAt(s, FuelPiece.Wood(2f, 8f, 0.08f), 2f), round = CatchAt(s, FuelPiece.Wood(15f, 40f, 0.08f), 2f);
            Assert.That(twig, Is.InRange(0f, 0.5f), "a twig at once, even on a 2 kW fire");
            Assert.Greater(branch, twig); Assert.Greater(log, branch); Assert.Greater(round, log); Assert.Greater(round, 0f, "a round catches too, slowly");
            float log5 = CatchAt(s, FuelPiece.Wood(2f, 8f, 0.08f), 5f), log20 = CatchAt(s, FuelPiece.Wood(2f, 8f, 0.08f), 20f);
            Assert.That(log5 / log20, Is.InRange(3f, 5f), "above the floor the time goes as 1 / output (5 kW vs 20 kW: x4)");
            Assert.AreEqual(log, CatchAt(s, FuelPiece.Wood(2f, 8f, 0.08f), s.catchFloorKw), 0.05f, "under catchFloorKw a living fire heats like the floor");
        }

        [Test]
        public void ADampPieceDriesBeforeItCatches()
        {
            var s = X48(); var b = new Burn(Vector2.zero, true); b.Add(FuelPiece.Wood(0.4f, 2.5f, 0.45f)); float caught = -1f;
            for (float t = 0f; t < 600f && caught < 0f; t += 0.1f) { b.Kw = 10f; b.Step(s, 0.1f, new FireWeather(0f)); if (b.Pieces[0].Lit) caught = t; }
            Assert.Greater(caught, CatchAt(s, FuelPiece.Wood(0.4f, 2.5f, 0.08f), 10f) * 3f, "damp: it dries first, then catches");
            Assert.Greater(caught, 0f, "it does catch once dry");
        }

        static (float peakKw, float peakR, float goneS, float[] rAt) Pour(BurnSettings s, Burn b, float litres)
        {
            float poured = 0f, peak = 0f, pr = 0f, gone = -1f; const float dt = 0.05f; var rAt = new float[3];
            for (float t = 0f; t < 600f; t += dt)
            {
                if (poured < litres) { float d = Mathf.Min(litres - poured, 0.25f * dt); b.PourOil(d); poured += d; }
                b.Step(s, dt, new FireWeather(2f)); if (b.Kw > peak) peak = b.Kw; pr = Mathf.Max(pr, b.FlameRadius(s));
                for (int k = 0; k < 3; k++) if (Mathf.Abs(t - 2f * (k + 1)) < dt * 0.5f) rAt[k] = b.FlameRadius(s);
                if (gone < 0f && poured >= litres && b.OilOnWoodL() < 1e-3f) gone = t;
            }
            return (peak, pr, gone, rAt);
        }

        [Test]
        public void PouredOilBurnsByTheLitreNotByThePiece()
        {
            var s = X48(); var few = Pour(s, FireOf(s, 1, 1), 1f); var many = Pour(s, FireOf(s, 6, 4), 1f);
            Assert.Greater(few.goneS, 0f); Assert.That(many.goneS / few.goneS, Is.InRange(0.75f, 1.33f), $"1 l lasts the same on 2 or 10 pieces ({few.goneS:0} s vs {many.goneS:0} s)");
        }

        [Test]
        public void OneLitreOnABigFireIsAFlareTheWholeCanMayBurnYou()
        {
            var s = X48(); var big = FireOf(s, 6, 4); float kw0 = big.Kw, r0 = big.FlameRadius(s);
            var one = Pour(s, big, 1f);
            Assert.Greater(one.peakKw, 3f * kw0, "1 l is a strong flare");
            Assert.Less(one.peakR, 2.0f, $"1 l: the flame ({one.peakR:0.00} m) does not reach a player feeding from 2 m");
            var all = Pour(s, FireOf(s, 6, 4), 3f);
            Assert.Greater(all.peakR, 2.0f, $"the whole 3 l can: the flame ({all.peakR:0.00} m) reaches 2 m");
            Assert.Less(all.rAt[0], all.rAt[1]); Assert.Less(all.rAt[1], all.rAt[2], $"the flame grows as you pour (2, 4, 6 s: {all.rAt[0]:0.00}, {all.rAt[1]:0.00}, {all.rAt[2]:0.00} m)");
            Assert.Less(all.rAt[1], 2.0f, "after the first litre it has not reached the player yet: the warning comes before the burn");
            Assert.Greater(r0, 0.5f);
        }

        [Test]
        public void APitIsCountedOnceWhenTheShelterAlreadyReadsIt()
        {
            var s = new BurnSettings(); var f = new Burn(Vector2.zero, false) { SinkM = s.pitFullM }; var w = new FireWeather(8f, 0.59f);
            float both = f.WindAt(s, w); f.PitInShelter = true; float once = f.WindAt(s, w);
            Assert.AreEqual(8f * (1f - 0.59f), once, 0.01f, "the rays' 0.59 alone"); Assert.Less(both, once, "the old double count sheltered it more");
        }

        [Test]
        public void ALitPieceLaidOnADryLayLightsIt()
        {
            var s = X48(); var lay = new Burn(Vector2.zero, false);
            lay.Add(FuelPiece.Wood(0.05f, 0.4f, 0.08f)); lay.Add(FuelPiece.Wood(0.05f, 0.4f, 0.08f)); lay.Add(FuelPiece.Wood(0.4f, 2.5f, 0.08f));
            var brand = FuelPiece.Wood(0.35f, 2.5f, 0.08f); brand.Lit = true; lay.AddKeepLit(s, brand);
            for (int k = 0; k < 60; k++) lay.Step(s, 0.05f, new FireWeather(3f));
            Assert.GreaterOrEqual(lay.LitCount, 3, "the twigs caught from the brand within 3 s");
            for (int k = 0; k < 200; k++) lay.Step(s, 0.05f, new FireWeather(3f));
            Assert.AreEqual(lay.Pieces.Count, lay.LitCount, "and the branch of the lay too");
        }
    }
}
