using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // S0-FIRE stage 1: the eight rules as pure functions. Game minutes are stepped 60 s at a time.
    public class FireTests
    {
        static readonly BurnSettings S = new BurnSettings();
        static readonly FireWeather Calm = new FireWeather(0f);

        // a snow grid stand-in: one even depth that the fire can melt
        sealed class EvenSnow : IFireSnow
        {
            public float Depth; public EvenSnow(float d) { Depth = d; }
            public float DepthAt(Vector2 xz) => Depth;
            public float Melt(Vector2 xz, float r, float m) { float got = Mathf.Min(Depth, m); Depth -= got; return got; }
        }

        static FuelPiece Tinder => FuelPiece.Wood(0.1f, 0.3f, 0.05f);
        static FuelPiece Twig(float wet = 0.1f) => FuelPiece.Wood(0.2f, 1f, wet);
        static FuelPiece Branch(float wet = 0.15f) => FuelPiece.Wood(0.8f, 3f, wet);
        static FuelPiece Log(float wet = 0.2f) => FuelPiece.Wood(2.5f, 8f, wet);

        // the campfire of most tests: tinder, 3 twigs, 2 branches, 2 logs
        static Burn Campfire(bool hasBase = true, float logWet = 0.2f)
        {
            var f = new Burn(Vector2.zero, hasBase);
            f.Add(Tinder); for (int i = 0; i < 3; i++) f.Add(Twig()); for (int i = 0; i < 2; i++) f.Add(Branch()); for (int i = 0; i < 2; i++) f.Add(Log(logWet));
            return f;
        }

        // a small fire: tinder and 4 thick twigs, lit and burning for 5 minutes
        static Burn SmallFire()
        {
            var f = new Burn(Vector2.zero, true);
            f.Add(Tinder); for (int i = 0; i < 4; i++) f.Add(FuelPiece.Wood(0.3f, 1.5f, 0.1f));
            int m = 1; Assert.AreEqual(Burn.LightResult.Lit, f.Strike(S, ref m, Calm));
            Minutes(f, 5, Calm);
            return f;
        }

        static void Minutes(Burn f, int min, FireWeather w, IFireSnow snow = null) { for (int i = 0; i < min; i++) f.Step(S, 60f, w, snow); }

        static float WoodPlusBurned(Burn f) => f.WoodKg + f.BurnedKg;

        // ---------------- lighting: matches you can count ----------------
        [Test]
        public void AMatchIsCountedAndLightsOnlyDryTinderOutOfTheWind()
        {
            int matches = S.startMatches;
            var f = Campfire();
            Assert.AreEqual(Burn.LightResult.BlownOut, f.Strike(S, ref matches, new FireWeather(10f)), "10 m/s blows the match out");
            Assert.AreEqual(S.startMatches - 1, matches, "a blown-out match is still used up");
            Assert.AreEqual(Burn.LightResult.Lit, f.Strike(S, ref matches, new FireWeather(10f, 0.75f)), "behind shelter the same wind is fine");
            Assert.AreEqual(S.startMatches - 2, matches);

            var wet = new Burn(Vector2.zero); wet.Add(FuelPiece.Wood(0.1f, 0.3f, 0.6f)); wet.Add(Log());
            Assert.AreEqual(Burn.LightResult.NoDryTinder, wet.Strike(S, ref matches, Calm), "wet tinder and a log do not take a match");
            Assert.AreEqual(S.startMatches - 3, matches);

            int none = 0;
            Assert.AreEqual(Burn.LightResult.NoMatches, Campfire().Strike(S, ref none, Calm));
            Assert.AreEqual(0, none);
        }

        [Test]
        public void ALitCampfireGrowsThenBurnsDownAndKeepsItsWood()
        {
            var f = Campfire(); float start = f.WoodKg; int m = 1;
            f.Strike(S, ref m, Calm);
            Assert.AreEqual(FireSize.Ember, f.Size, "a fresh match flame is an ember-sized fire");
            Minutes(f, 10, Calm);
            Assert.GreaterOrEqual((int)f.Size, (int)FireSize.Steady, $"it grows to steady or big in 10 min ({f.Kw:0.0} kW)");
            Assert.AreEqual(start, WoodPlusBurned(f), 1e-3f, "burned + left = the wood put in");
            Minutes(f, 240, Calm);
            Assert.LessOrEqual((int)f.Size, (int)FireSize.Small, $"4 h later it has burned down ({f.Kw:0.0} kW)");
            Assert.AreEqual(start, WoodPlusBurned(f), 1e-3f);
        }

        // ---------------- rule 1: fuel and wetness ----------------
        [Test]
        public void WetWoodStealsHeatAndSteamsUntilItIsDry()
        {
            var dry = Campfire(logWet: 0.2f); var wet = Campfire(logWet: 0.6f); int m = 2;
            dry.Strike(S, ref m, Calm); wet.Strike(S, ref m, Calm);
            float dryHeat = 0f, wetHeat = 0f, steam = 0f;
            for (int i = 0; i < 30; i++) { dry.Step(S, 60f, Calm); wet.Step(S, 60f, Calm); dryHeat += dry.Kw; wetHeat += wet.Kw; steam = Mathf.Max(steam, wet.Looks(S).Steam); }
            Debug.Log($"FIRE wet logs: heat over 30 min {wetHeat / 30f:0.0} kW vs dry {dryHeat / 30f:0.0} kW, steam {steam:0.00}");
            Assert.Less(wetHeat, 0.75f * dryHeat, "wet logs give clearly less heat");
            Assert.Greater(steam, 0.1f, "and it steams");
        }

        [Test]
        public void WoodDriedBesideTheFireBurnsLikeDryWood()
        {
            var log = Log(0.6f);
            for (int i = 0; i < 60; i++) Burn.DryBeside(S, ref log, 15f, 60f); // 1 h at 15 deg C felt (about 2 m from a steady fire)
            Debug.Log($"FIRE a log dried beside the fire: wet 0.60 -> {log.Wet:0.00}");
            Assert.LessOrEqual(log.Wet, S.burnWet, "1 h beside a steady fire dries a soaked log");
            var cold = Log(0.6f); Burn.DryBeside(S, ref cold, 0f, 3600f);
            Assert.AreEqual(0.6f, cold.Wet, 1e-5f, "no heat, no drying");
            Assert.IsTrue(Spread.Catches(S, 15f, 0.2f, log), "and now it catches like dry wood");
        }

        // ---------------- rule 3: size, embers, dead ----------------
        [Test]
        public void EmbersReviveWithDryTinderButADeadFireNeedsAMatch()
        {
            var f = SmallFire(); Minutes(f, 40, Calm);
            Assert.AreEqual(FireSize.Ember, f.Size, $"the small fire is down to embers after 40 min ({f.Kw:0.0} kW, coals {f.CoalsKg:0.00})");
            f.Add(Tinder); f.Add(Twig()); f.Add(Twig());
            Minutes(f, 5, Calm);
            Assert.GreaterOrEqual((int)f.Size, (int)FireSize.Small, $"dry tinder on embers revives it without a match ({f.Kw:0.0} kW)");

            var d = SmallFire(); int min = 0;
            while (d.Alive && min < 1000) { d.Step(S, 60f, Calm); min++; }
            Debug.Log($"FIRE the small fire was dead after {min} min");
            Assert.IsFalse(d.Alive, "left alone it dies");
            d.Add(Tinder); d.Add(Twig()); Minutes(d, 10, Calm);
            Assert.IsFalse(d.Alive, "a dead fire does not light by itself");
            int m = 1; Assert.AreEqual(Burn.LightResult.Lit, d.Strike(S, ref m, Calm), "it takes a match");
        }

        // ---------------- rule 4: wind ----------------
        [Test]
        public void WindBlowsOutASmallFireUnlessItIsSheltered()
        {
            var open = SmallFire(); var lee = SmallFire();
            Assert.GreaterOrEqual((int)open.Size, (int)FireSize.Small);
            Minutes(open, 6, new FireWeather(10f)); Minutes(lee, 6, new FireWeather(10f, 0.8f));
            Debug.Log($"FIRE small fire in 10 m/s for 6 min: open {open.Kw:0.0} kW {open.Size} ({open.Fading}), sheltered {lee.Kw:0.0} kW {lee.Size}");
            Assert.LessOrEqual((int)open.Size, (int)FireSize.Ember, "open: blown down to embers");
            Assert.AreEqual(Fading.Wind, open.Fading, "and the reason is the wind");
            Assert.GreaterOrEqual((int)lee.Size, (int)FireSize.Small, "sheltered: still burning");
        }

        [Test]
        public void WindFeedsABigFireAndItEatsItsFuelFaster()
        {
            // PILE-2: on a heap (no draw of its own); an open teepee already draws as much air as a 10 m/s wind brings (the larger
            // of the two counts, not both): see WindAndDrawDoNotStack
            float dm = S.drawMax; S.drawMax = 1f;
            try { WindFeedsAHeap(); } finally { S.drawMax = dm; }
        }

        [Test]
        public void WindAndDrawDoNotStack()
        {
            var calm = Campfire(); var windy = Campfire(); int m = 2;
            calm.Strike(S, ref m, Calm); windy.Strike(S, ref m, Calm);
            Minutes(calm, 5, Calm); Minutes(windy, 5, Calm);
            float c0 = calm.BurnedKg, w0 = windy.BurnedKg;
            Minutes(calm, 10, Calm); Minutes(windy, 10, new FireWeather(10f));
            Debug.Log($"FIRE teepee 10 min: calm burned {calm.BurnedKg - c0:0.00} kg (draw {calm.DrawOf(S):0.00}), 10 m/s burned {windy.BurnedKg - w0:0.00} kg");
            Assert.Less(windy.BurnedKg - w0, 1.3f * (calm.BurnedKg - c0), "the wind adds little to a fire that already draws");
            Assert.GreaterOrEqual((int)windy.Size, (int)FireSize.Steady, "and does not blow it out");
        }

        void WindFeedsAHeap()
        {
            var calm = Campfire(); var windy = Campfire(); int m = 2;
            calm.Strike(S, ref m, Calm); windy.Strike(S, ref m, Calm);
            Minutes(calm, 5, Calm); Minutes(windy, 5, Calm);
            Assert.GreaterOrEqual((int)calm.Size, (int)FireSize.Steady);
            float c0 = calm.BurnedKg, w0 = windy.BurnedKg;
            Minutes(calm, 10, Calm); Minutes(windy, 10, new FireWeather(10f));
            Debug.Log($"FIRE big fire 10 min: calm burned {calm.BurnedKg - c0:0.00} kg at {calm.Kw:0.0} kW, 10 m/s burned {windy.BurnedKg - w0:0.00} kg at {windy.Kw:0.0} kW");
            Assert.Greater(windy.BurnedKg - w0, 1.1f * (calm.BurnedKg - c0), "the wind makes a big fire eat its wood faster");
            Assert.GreaterOrEqual((int)windy.Size, (int)FireSize.Steady, "and does not blow it out");
        }

        // ---------------- rule 5: snow and water ----------------
        [Test]
        public void OnDeepSnowItSinksAndDrownsUnlessItHasABase()
        {
            var snowA = new EvenSnow(1f); var snowB = new EvenSnow(1f);
            var bare = Campfire(hasBase: false); var based = Campfire(hasBase: true); int m = 2;
            bare.Strike(S, ref m, Calm); based.Strike(S, ref m, Calm);
            float poolMax = 0f;
            for (int i = 0; i < 45; i++) { bare.Step(S, 60f, Calm, snowA); based.Step(S, 60f, Calm, snowB); poolMax = Mathf.Max(poolMax, bare.PoolKg); }
            Debug.Log($"FIRE 45 min on 1 m of snow: no base {bare.Kw:0.0} kW {bare.Size}, sunk {bare.SinkM:0.00} m, pool max {poolMax:0.0} kg; base {based.Kw:0.0} kW {based.Size}, pit {1f - snowB.Depth:0.00} m");
            Assert.Greater(bare.SinkM, 0.05f, "it sinks into its own pit");
            Assert.Greater(poolMax, 1f, "meltwater pools at it");
            Assert.LessOrEqual((int)bare.Size, (int)FireSize.Ember, "and it drowns");
            Assert.GreaterOrEqual((int)based.Size, (int)FireSize.Steady, "on a base it keeps burning");
            Assert.Greater(1f - snowB.Depth, 0.01f, "a based fire still melts a pit");
            Assert.AreEqual(0f, based.SinkM, "but does not sink");
        }

        [Test]
        public void OnThinSnowTheMeltwaterDrainsAway()
        {
            var snow = new EvenSnow(0.05f); var f = Campfire(hasBase: false); int m = 1;
            f.Strike(S, ref m, Calm); Minutes(f, 45, Calm, snow);
            Assert.GreaterOrEqual((int)f.Size, (int)FireSize.Steady, $"5 cm of snow melts to bare ground and drains ({f.Kw:0.0} kW)");
            Assert.AreEqual(0f, snow.Depth, 1e-4f);
        }

        [Test]
        public void ThrownSnowAndHeavySnowfallKillASmallFire()
        {
            var thrown = SmallFire(); thrown.ThrowSnow(S, 4f); Minutes(thrown, 3, Calm);
            Assert.LessOrEqual((int)thrown.Size, (int)FireSize.Ember, $"4 kg of snow thrown on it puts it out ({thrown.Kw:0.0} kW)");

            var falling = SmallFire(); var clear = SmallFire();
            var heavy = new FireWeather(0f, 0f, FireWeather.SnowfallFromMmPerHour(5f));
            Minutes(falling, 20, heavy); Minutes(clear, 20, Calm);
            Debug.Log($"FIRE small fire 20 min: heavy snowfall {falling.Kw:0.0} kW {falling.Size}, clear {clear.Kw:0.0} kW {clear.Size}");
            Assert.Less(falling.Kw, 0.5f * clear.Kw, "heavy snowfall slowly kills an unsheltered small fire");
        }

        // burn clock (director 12-11): the same fire on x48 puts out the same kW but its wood goes 48 times faster
        [Test]
        public void TheBurnClockSpeedsTheWoodNotTheHeat()
        {
            var fast = new BurnSettings { burnClock = 48f }; var day = new BurnSettings { DayS = 1800f };
            Assert.AreEqual(48f, day.Clock, 1e-3f, "default: 24 h / a 30 min day = x48");
            Assert.AreEqual(1f, S.Clock, 1e-3f, "no day clock: x1");
            Burn Lit() { var f = new Burn(Vector2.zero, true); for (int k = 0; k < 3; k++) { var q = FuelPiece.Wood(2f, 8f, 0.12f); f.Add(q); var r = f.Pieces[k]; r.Lit = true; f.Pieces[k] = r; } f.Kw = 15f; f.CoalsKg = 0.4f; return f; }
            var a = Lit(); var b = Lit(); a.Step(S, 0.5f, Calm); b.Step(fast, 0.5f, Calm); // one short step from the same state
            Debug.Log($"FIRE burn clock x48, same fire: gross {b.GrossKw:0.0} kW vs x1 {a.GrossKw:0.0} kW; wood {b.BurnedKg / 0.5f * 3600f:0} vs {a.BurnedKg / 0.5f * 3600f:0.0} kg an hour");
            Assert.AreEqual(a.GrossKw, b.GrossKw, 0.02f * a.GrossKw, "the same fire gives the same heat");
            Assert.AreEqual(48f, b.BurnedKg / a.BurnedKg, 0.5f, "its wood goes 48x faster");

            var piece = new Burn(Vector2.zero, true); piece.Add(Tinder); piece.Add(FuelPiece.Wood(2f, 8f, 0.12f)); int mm = 1; piece.Strike(fast, ref mm, Calm);
            // the fire held at 12 kW (every 0.1 s: on x48 a 5 s step lets the output fall to what the lone log gives, and it would go out)
            float t = 0f; while (piece.Pieces.Count > 0 && t < 3600f) { piece.Kw = Mathf.Max(piece.Kw, 12f); piece.Step(fast, 0.1f, new FireWeather(0f)); t += 0.1f; }
            Debug.Log($"FIRE a 2 kg 8 cm log in a 12 kW fire on x48: gone in {t / 60f:0.0} game min");
            Assert.Less(t, 3600f, "a log burns through within a game hour on x48");
        }

        // director 12-11: a big round (15 kg, 40 cm across) catches only in an established fire. The existing rule covers it:
        // a piece catches when the fire's kW + its coals' kW reach igniteKwPerCm x its thickness (0.6 x 40 = 24 kW: a big fire)
        [Test]
        public void ABigRoundCatchesOnlyInAnEstablishedFire()
        {
            var round = FuelPiece.Wood(15f, 40f, 0.12f);
            var bare = new Burn(Vector2.zero, true); bare.Add(round); int m = 2;
            Assert.AreEqual(Burn.LightResult.NoDryTinder, bare.Strike(S, ref m, Calm), "a match does not light a round");
            // Lead call 12-11: embers and a small fire never; a steady fire catches it after a while (thickCatchS); a big one at once
            foreach (var (kw, minS, maxS) in new[] { (1f, -1f, -1f), (5f, -1f, -1f), (7f, -1f, -1f), (12f, 30f, 120f), (30f, 0f, 1f) })
            {
                var f = new Burn(Vector2.zero, true); f.Add(round); float t = 0f, caught = -1f;
                for (; t < 600f && caught < 0f; t += 0.5f) { f.Kw = kw; f.CoalsKg = 0.3f; f.Step(S, 0.5f, Calm); if (f.Pieces[0].Lit) caught = t + 0.5f; }
                if (minS < 0f) Assert.Less(caught, 0f, $"a round on a {kw} kW fire does not catch in 10 min");
                else Assert.That(caught, Is.InRange(minS, maxS), $"a round on a {kw} kW fire catches after {caught} s");
            }
        }

        // Lead call 12-11: a lit piece goes out when the fire can no longer keep it; it stays as charred wood that can be lit again,
        // and a fire with nothing lit and no coals is Dead (no "Ember 0 kW, round burning" for an hour)
        [Test]
        public void ARoundGoesOutWhenTheFireCannotKeepIt()
        {
            var f = new Burn(Vector2.zero, true); var r = FuelPiece.Wood(15f, 40f, 0.12f); r.Lit = true; r.LitS = 999f; f.Add(r);
            var q = f.Pieces[0]; q.Lit = true; q.LitS = 999f; f.Pieces[0] = q; f.Kw = 1f;
            Seconds(f, 120f, Calm);
            Assert.AreEqual(1, f.Pieces.Count); Assert.IsFalse(f.Pieces[0].Lit, "the round went out");
            Assert.Greater(f.Pieces[0].Kg, 14f, "with its wood left");
            for (int k = 0; k < 600 && f.Alive; k++) f.Step(S, 5f, Calm);
            Assert.AreEqual(FireSize.Dead, f.Size, "nothing lit, no coals: Dead");
            f.Kw = 30f; f.CoalsKg = 0.5f; f.Step(S, 0.5f, Calm);
            Assert.IsTrue(f.Pieces[0].Lit, "the charred round lights again in a big fire");
        }

        // a big fire: the campfire with 3 more logs, burning 20 min in calm
        static Burn BigFire()
        {
            var f = Campfire(); for (int i = 0; i < 3; i++) f.Add(FuelPiece.Wood(2f, 8f, 0.12f));
            int m = 1; Assert.AreEqual(Burn.LightResult.Lit, f.Strike(S, ref m, Calm));
            for (int i = 0; i < 20 && f.Size < FireSize.Big; i++) Minutes(f, 1, Calm);
            return f;
        }

        static void Seconds(Burn f, float s, FireWeather w, System.Action each = null) { for (float t = 0f; t < s; t += 5f) { f.Step(S, 5f, w); each?.Invoke(); } }

        // fix a: one real shovelful (5 kg, FireSceneSettings.throwMaxKg) never drowns a big fire; it lies on it and boils off over minutes
        [Test]
        public void OneShovelOfSnowNeverDrownsABigFire()
        {
            var f = BigFire(); Assert.AreEqual(FireSize.Big, f.Size, $"the big fire ({f.Kw:0.0} kW)");
            float kw0 = f.Kw; f.ThrowSnow(S, 5f);
            Assert.Greater(f.Kw, kw0 * 0.9f, "no sudden drop: the snow lies on it first");
            float low = f.Kw; Seconds(f, 600f, Calm, () => low = Mathf.Min(low, f.Kw));
            Debug.Log($"FIRE one 5 kg shovel on a {kw0:0.0} kW big fire: lowest {low:0.0} kW, after 10 min {f.Kw:0.0} kW {f.Size}, snow left on it {f.SnowOnKg:0.00} kg");
            Assert.GreaterOrEqual((int)f.Size, (int)FireSize.Small, "one shovel only knocks a big fire back");
            Assert.Greater(low, S.smallKw * 0.5f, "it never goes near dead");

            var g = BigFire(); int n = 0;
            while (g.Alive && n < 40) { g.ThrowSnow(S, 5f); n++; Seconds(g, 10f, Calm); }
            Seconds(g, 120f, Calm);
            Debug.Log($"FIRE shovels of 5 kg, one every 10 s, to drown a big fire: {n} ({g.Size}, {g.Kw:0.0} kW)");
            Assert.That(n, Is.InRange(3, 20), "a believable number of shovels drowns it");
        }

        // fix b: a fire never reads Dead while a piece in it is lit; damp lit pieces go out in a fire too cold to keep them
        [Test]
        public void ADeadFireHasNothingLit()
        {
            foreach (float kg in new[] { 2f, 5f, 10f, 20f })
            {
                var f = BigFire(); f.ThrowSnow(S, kg); string bad = null;
                System.Action look = () => { if (f.Size == FireSize.Dead && f.LitCount > 0 && bad == null) bad = $"Dead {f.Kw:0.0} kW with {f.LitCount}/{f.Pieces.Count} lit"; };
                look(); for (int k = 0; k < 6; k++) { f.ThrowSnow(S, kg); look(); Seconds(f, 30f, Calm, look); }
                Seconds(f, 1800f, Calm, look);
                Assert.IsNull(bad, $"{kg} kg shovels: {bad}");
            }
            var damp = new Burn(Vector2.zero, true); var p = FuelPiece.Wood(1f, 3f, 0.6f); p.Lit = true; damp.Add(p);
            var q = damp.Pieces[0]; q.Lit = true; damp.Pieces[0] = q; damp.Kw = 0f;
            Minutes(damp, 2, Calm);
            Assert.AreEqual(0, damp.LitCount, "a damp piece left lit in a cold fire goes out");
            Assert.AreEqual(FireSize.Dead, damp.Size);
        }

        // ---------------- rule 2: one heat field ----------------
        [Test]
        public void HeatIsOneNumberThatGrowsWithTheFireAndLeansDownwind()
        {
            var f = Campfire(); int m = 1; f.Strike(S, ref m, Calm); Minutes(f, 30, Calm);
            float h = f.HeatC(S);
            Debug.Log($"FIRE steady fire {f.Kw:0.0} kW: heat at 1 m {h:0.0} C, reach {f.Reach(S):0.0} m");
            Assert.That(h, Is.InRange(20f, 70f), "a steady campfire feels like the Snow scene's fire (30 C at 1 m)");
            var ember = SmallFire(); Minutes(ember, 40, Calm);
            Assert.Less(ember.HeatC(S), 0.3f * h, "embers warm far less");

            Vector2 wind = Vector2.right;
            float lee = f.HeatAt(S, new Vector2(2f, 0f), wind, 10f), up = f.HeatAt(S, new Vector2(-2f, 0f), wind, 10f), calm = f.HeatAt(S, new Vector2(2f, 0f), wind, 0f);
            Assert.Greater(lee, calm, "the lee side is warmer in wind");
            Assert.Less(up, calm, "the windward side is colder");
            Assert.Greater(f.HeatAt(S, new Vector2(0f, 2f), wind, 0f, wallBehind: 1f), calm, "a wall behind you reflects heat");
            Assert.Less(f.HeatAt(S, new Vector2(0f, 2f), wind, 0f, blockedShare: 0.25f), calm, "a wall in between blocks it");
            Assert.AreEqual(0f, f.HeatAt(S, new Vector2(f.Reach(S) + 0.1f, 0f), wind, 0f), "nothing beyond the reach");
        }

        // ---------------- rule 6: spread to dry neighbours only ----------------
        [Test]
        public void FireSpreadsOnlyToDryNeighboursCloseBy()
        {
            float kw = 15f;
            Assert.IsTrue(Spread.Catches(S, kw, 0.3f, Branch(0.15f)), "a dry branch at 30 cm catches");
            Assert.IsFalse(Spread.Catches(S, kw, 0.3f, Branch(0.5f)), "a wet one does not");
            Assert.IsFalse(Spread.Catches(S, kw, 3f, Branch(0.15f)), "a dry one 3 m away does not");
            Assert.IsTrue(Spread.Catches(S, 3f, 0.3f, Branch(0.15f)), "a small fire lights a branch beside it");
            Assert.IsFalse(Spread.Catches(S, 3f, 0.3f, Log(0.15f)), "but not a log: thick wood needs more fire");
            var oiled = Branch(0.5f); oiled.OilL = 0.1f;
            Assert.IsTrue(Spread.Catches(S, kw, 0.3f, oiled), "oil makes even wet wood catch");
        }

        // ---------------- rule 7: oil ----------------
        [Test]
        public void OilSoaksIntoSnowAndASparkLightsOnlyWhatIsOnTop()
        {
            var spill = new OilSpill(S, Vector2.zero, 2f, onSnow: true);
            Assert.AreEqual(1f, spill.AreaM2, 1e-4f, "it spreads with its volume");
            for (int i = 0; i < 10; i++) spill.Step(S, 60f);
            Assert.AreEqual(2f, spill.Litres, 1e-4f, "soaking keeps the oil");
            Assert.Greater(spill.SoakedL, 1.5f, "most of it is in the snow after 10 min");
            for (int i = 0; i < 50; i++) spill.Step(S, 60f);
            Assert.IsFalse(spill.LightBySpark(S), "a spark cannot light oil soaked into snow");
            Assert.IsTrue(spill.LightByFlame(), "a flame can");

            var water = new OilSpill(S, Vector2.zero, 2f, onSnow: true, onWater: true);
            for (int i = 0; i < 60; i++) water.Step(S, 60f);
            Assert.AreEqual(2f, water.TopL, 1e-4f, "on meltwater it floats and stays on top");
            Assert.IsTrue(water.LightBySpark(S));
        }

        [Test]
        public void ABulletNeverLightsOilButASparkFromMetalOrStoneCan()
        {
            foreach (Surface hit in System.Enum.GetValues(typeof(Surface)))
            {
                bool any = false;
                for (float roll = 0f; roll < 1f; roll += 0.01f) any |= Spread.ShotSparks(S, hit, roll);
                Assert.AreEqual(hit == Surface.Metal || hit == Surface.Stone, any, $"{hit}: sparks only off metal or stone");
            }
            Assert.IsTrue(Spread.ShotSparks(S, Surface.Metal, 0.1f)); Assert.IsFalse(Spread.ShotSparks(S, Surface.Metal, 0.9f));
        }

        [Test]
        public void BurningOilIsHotFastAndSooty()
        {
            var spill = new OilSpill(S, Vector2.zero, 2f, onSnow: false); spill.LightByFlame();
            spill.Step(S, 1f);
            Debug.Log($"FIRE 2 litres of oil alight: {spill.Kw:0} kW");
            Assert.Greater(spill.Kw, 5f * S.bigKw, "a burning spill is far hotter than a campfire");
            int sec = 1; while (spill.Lit && sec < 3600) { spill.Step(S, 1f); sec++; }
            Assert.Less(sec, 600, $"and it is gone in minutes ({sec} s)");
            Assert.AreEqual(2f, spill.BurnedL, 1e-3f, "all of it burned");

            var f = SmallFire(); Minutes(f, 40, Calm); f.Add(Log(0.6f)); f.PourOil(0.3f);
            Minutes(f, 1, Calm);
            Assert.Greater(f.Looks(S).Soot, 0f, "oil on the fire smokes black");
            Assert.Greater(f.OilBurnedL, 0f);
        }

        // ---------------- rule 8: it burns you ----------------
        [Test]
        public void StandingInTheFlameHurtsEmbersLessAndDeadNot()
        {
            var f = Campfire(); int m = 1; f.Strike(S, ref m, Calm); Minutes(f, 10, Calm);
            float flame = f.HurtPerS(S, 0.1f);
            Assert.Greater(flame, 0f, "in the flame");
            Assert.AreEqual(0f, f.HurtPerS(S, f.HurtRadius(S) + 0.5f), "beside it");
            var e = SmallFire(); Minutes(e, 40, Calm);
            Assert.AreEqual(FireSize.Ember, e.Size, "burned down to embers");
            float ember = e.HurtPerS(S, 0.2f);
            Assert.Greater(ember, 0f, "a bed of embers still burns underfoot (the hurt follows the heat)");
            Assert.Less(ember, flame, "embers burn less than open flame");
            Assert.AreEqual(0f, e.HurtPerS(S, S.emberBedR + 0.3f), "beside the embers it does not");
            var d = SmallFire(); Minutes(d, 240, Calm);
            if (d.Size == FireSize.Dead) Assert.AreEqual(0f, d.HurtPerS(S, 0f), "a dead fire does not hurt");
        }

        // ---------------- looks and repeatability ----------------
        [Test]
        public void TheFireShowsItsStateItself()
        {
            var f = Campfire(); int m = 1; f.Strike(S, ref m, Calm); Minutes(f, 10, Calm);
            var big = f.Looks(S);
            var e = SmallFire(); Minutes(e, 40, Calm); var small = e.Looks(S);
            Assert.Greater(big.FlameM, small.FlameM + 0.3f, "a steady fire stands taller than embers");
            Assert.Greater(small.Glow, 0f, "embers glow");
            Assert.AreEqual(FireSize.Ember, small.Size);
        }

        [Test]
        public void SameInputSameFire()
        {
            Burn Run() { var f = Campfire(false); int m = 1; f.Strike(S, ref m, Calm); var snow = new EvenSnow(0.5f); for (int i = 0; i < 90; i++) f.Step(S, 37f, new FireWeather(6f, 0.3f, 0.0005f), snow); return f; }
            var a = Run(); var b = Run();
            Assert.AreEqual(a.Kw, b.Kw); Assert.AreEqual(a.CoalsKg, b.CoalsKg); Assert.AreEqual(a.WoodKg, b.WoodKg); Assert.AreEqual(a.SinkM, b.SinkM);
        }
    }
}
