using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // HEAT-1 step 2: cobbles round a fire take, keep and give back heat (fire.hot_stones)
    public class HotStonesTests
    {
        readonly object a = new object(), b = new object();
        [SetUp] public void Begin() { HotStones.Forget(); }
        [TearDown] public void End() { HotStones.On = false; HotStones.Forget(); FireRocks.Lies = null; }

        static WoodFire FireAt(Vector3 at, float kw, float radius = 0.3f)
        {
            var w = new WoodFire(null);
            w.Groups.Add(new WoodGroup { At = at, Kw = kw, Radius = radius });
            return w;
        }
        static float Rock(float c, float src, float exp, float chargeS, float awayS) => HeatRule.Away(c, HeatRule.Of("rock"), 2f, src, exp, -10f, chargeS, awayS);
        List<FireRocks.Stone> Stones(params (object t, Vector3 at)[] s)
        {
            var l = new List<FireRocks.Stone>(); foreach (var (t, at) in s) l.Add(new FireRocks.Stone { At = at, Thing = t, Kg = 2f }); return l;
        }

        [Test]
        public void OffNothingHappensAndTheWarmthIsTheWoodsAlone()
        {
            HotStones.On = false;
            HotStones.Tend(FireAt(Vector3.zero, 10f), Stones((a, new Vector3(0.4f, 0f, 0f))), -10f, 600f);
            Assert.AreEqual(0, HotStones.Warm);
            Assert.AreEqual(0f, HotStones.FeltC(Vector3.zero, -10f, 2.75f));
            Assert.AreEqual(-10f, HotStones.C(a, -10f));
        }

        [Test]
        public void ACobbleInTheFlamesHeatsANearerOneMoreThanAFarOne()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f);
            var s = Stones((a, new Vector3(0.4f, 0f, 0f)), (b, new Vector3(1.5f, 0f, 0f)));
            HotStones.Tend(w, s, -10f, 0f);
            for (int i = 1; i <= 60; i++) HotStones.Tend(w, s, -10f, i * 10f); // ten minutes
            float near = HotStones.C(a, -10f), far = HotStones.C(b, -10f);
            Assert.Greater(near, 200f, "touching the flames for ten minutes: hot");
            Assert.Less(near, HotStones.WoodFireC(10f));
            Assert.Greater(far, -10f); Assert.Less(far, near * 0.5f, "1.5 m off: much less");
        }

        [Test]
        public void OutOfTheFireItStaysWarmForAboutAnHourAndGivesWarmthNearIt()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f); var s = Stones((a, new Vector3(0.4f, 0f, 0f)));
            for (int i = 0; i <= 90; i++) HotStones.Tend(w, s, -10f, i * 10f);
            float hot = HotStones.C(a, -10f);
            Assert.Greater(HotStones.FeltC(new Vector3(0.9f, 0f, 0f), -10f, 2.75f), 0f, "standing by it: a little warmth");
            var dead = new WoodFire(null);
            HotStones.Tend(dead, s, -10f, 900f + 3600f);
            float after = HotStones.C(a, -10f);
            Assert.Less(after, hot); Assert.Greater(after - -10f, (hot - -10f) * 0.2f, "an hour later it is still warm");
            Assert.Greater(HotStones.FeltC(new Vector3(0.9f, 0f, 0f), -10f, 2.75f), 0f);
        }

        [Test]
        public void ACobbleThatNeverWarmsHasNoNumber()
        {
            HotStones.On = true;
            HotStones.Tend(new WoodFire(null), Stones((a, Vector3.zero)), -10f, 0f);
            HotStones.Tend(new WoodFire(null), Stones((a, Vector3.zero)), -10f, 60f);
            Assert.AreEqual(0, HotStones.Warm, "kept sparse");
        }

        [Test]
        public void ACobbleTakenAwayIsForgottenOnceCool()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f);
            for (int i = 0; i <= 60; i++) HotStones.Tend(w, Stones((a, new Vector3(0.4f, 0f, 0f))), -10f, i * 10f);
            Assert.AreEqual(1, HotStones.Warm);
            FireRocks.Lies = t => false; // taken into the pack: it lies nowhere
            HotStones.Tend(w, Stones(), -10f, 700f);
            Assert.AreEqual(1, HotStones.Warm, "not near and still hot: kept");
            HotStones.Tend(w, Stones(), -10f, 700f + 10f * 3600f);
            Assert.AreEqual(0, HotStones.Warm, "cooled to the air: forgotten");
        }

        // step 3: away
        [Test]
        public void ItsFiresPageLeavesAndItChargesUntilTheFireDiesThenCools()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f); var s = Stones((a, new Vector3(0.4f, 0f, 0f)));
            for (int i = 0; i <= 30; i++) HotStones.Tend(w, s, -10f, i * 10.0);
            float c0 = HotStones.C(a, -10f), src = HotStones.WoodFireC(10f);
            HotStones.FireLeft(Vector3.zero, 300.0 + 1800.0); // the page leaves; the fire dies half an hour later
            FireRocks.Lies = t => false;                     // the cobble went with its page
            var gone = new WoodFire(null);
            HotStones.Tend(gone, Stones(), -10f, 300.0 + 1800.0);
            Assert.AreEqual(Rock(c0, src, 1f, 1800f, 1800f), HotStones.C(a, -10f), 0.5f, "charged by its fire for the half hour");
            Assert.Greater(HotStones.C(a, -10f), c0);
            HotStones.Tend(gone, Stones(), -10f, 300.0 + 1800.0 + 3600.0);
            Assert.AreEqual(Rock(c0, src, 1f, 1800f, 5400f), HotStones.C(a, -10f), 0.5f, "then an hour of cooling");
        }

        [Test]
        public void WithoutItsFireLeavingATakenCobbleOnlyCools()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f); var s = Stones((a, new Vector3(0.4f, 0f, 0f)));
            for (int i = 0; i <= 30; i++) HotStones.Tend(w, s, -10f, i * 10.0);
            float c0 = HotStones.C(a, -10f);
            FireRocks.Lies = t => false; HotStones.Tend(w, Stones(), -10f, 310.0); // taken
            HotStones.FireLeft(Vector3.zero, 310.0 + 1800.0);                      // its fire's page leaves later: not its fire any more
            HotStones.Tend(new WoodFire(null), Stones(), -10f, 310.0 + 1800.0);
            Assert.Less(HotStones.C(a, -10f), c0);
            Assert.AreEqual(Rock(Rock(c0, 0f, 0f, 0f, 10f), 0f, 0f, 0f, 1800f), HotStones.C(a, -10f), 0.5f);
        }

        [Test]
        public void HeWalksOffAndTheFireBurnsOnItStillCharges()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f); var s = Stones((a, new Vector3(0.4f, 0f, 0f)));
            for (int i = 0; i <= 30; i++) HotStones.Tend(w, s, -10f, i * 10.0);
            float c0 = HotStones.C(a, -10f);
            FireRocks.Lies = t => true; // it lies on, he is just too far to list it
            HotStones.Tend(w, Stones(), -10f, 300.0 + 600.0);
            Assert.AreEqual(Rock(c0, HotStones.WoodFireC(10f), 1f, 600f, 600f), HotStones.C(a, -10f), 0.5f);
        }

        [Test]
        public void ItsPageComesBackAndTheSameCobbleIsFoundByItsKey()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f);
            var key = "cell:cobble:0.1"; System.Func<object, List<FireRocks.Stone>> one = t => new List<FireRocks.Stone> { new FireRocks.Stone { At = new Vector3(0.4f, 0f, 0f), Thing = t, Kg = 2f, Key = key } };
            for (int i = 0; i <= 30; i++) HotStones.Tend(w, one(a), -10f, i * 10.0);
            float c0 = HotStones.C(key, -10f);
            HotStones.FireLeft(Vector3.zero, 300.0 + 600.0); FireRocks.Lies = t => false;
            var gone = new WoodFire(null);
            HotStones.Tend(gone, new List<FireRocks.Stone>(), -10f, 300.0 + 1200.0);
            HotStones.Tend(gone, one(b), -10f, 300.0 + 1800.0); // back: a new thing with the same key, the fire long dead
            Assert.AreEqual(1, HotStones.Warm, "one cobble, not two");
            Assert.AreEqual(Rock(c0, HotStones.WoodFireC(10f), 1f, 600f, 1800f), HotStones.C(key, -10f), 0.5f, "charged 10 min, then cooled 20");
        }

        // HOT-STONES-SPEED-1: the old way (every frame, no reach, forgotten only with no heat at all) against the new (stepped every
        // fire.stone_step_s, a farthest reach, forgotten when it would never pass keepC) for the same stone near, in the middle, at the farthest
        // reach and past it, over a whole fire: an hour of a big fire (26.1 kW, his big fire as measured), then an hour after it died
        [Test]
        public void AStoneHeatsAndCoolsAsBeforeNearMiddleAndFar()
        {
            HotStones.On = true; var rock = HeatRule.Of("rock"); const float air = -10f, dt = 1f / 30f;
            var rk = HeatRule.Of("rock"); float reach = HotStones.ReachM(HotStones.WoodFireC(26.1f), 0.3f + HotStones.S.edgeM, air, rk.TakesWm2K, rk.LosesWm2K); // about 38 m
            var dist = new[] { 0.4f, 3f, reach - 0.5f, reach + 1f }; var names = new[] { "near", "middle", "farthest reach", "past the reach" };
            var things = new object[dist.Length]; var old = new float[dist.Length]; var most = new float[dist.Length]; var any = new float[dist.Length]; var peak = new float[dist.Length];
            var l = new List<FireRocks.Stone>();
            for (int i = 0; i < dist.Length; i++) { things[i] = new object(); old[i] = air; peak[i] = air; l.Add(new FireRocks.Stone { At = new Vector3(dist[i], 0f, 0f), Thing = things[i], Kg = 2f }); }
            var burning = FireAt(Vector3.zero, 26.1f); var dead = new WoodFire(null);
            float srcC = HotStones.WoodFireC(26.1f); int frames = (int)(7200f / dt); double last = double.NegativeInfinity;
            for (int f = 1; f <= frames; f++)
            {
                double now = f * dt; bool lit = now <= 3600.0; var w = lit ? burning : dead;
                HotStones.Tend(w, l, air, now); bool stepped = now - last >= HotStones.S.stepS - 1e-9; if (stepped) last = now; // the frames a step ran
                for (int i = 0; i < dist.Length; i++)
                {
                    float e = lit ? HeatRule.Exposure(dist[i], 0.3f + HotStones.S.edgeM) : 0f; // the old way: every frame, any distance
                    old[i] = HeatRule.Step(old[i], rock, 2f, lit ? srcC : 0f, e, air, dt);
                    float d = Mathf.Abs(HotStones.C(things[i], air) - old[i]); any[i] = Mathf.Max(any[i], d); if (stepped) most[i] = Mathf.Max(most[i], d); peak[i] = Mathf.Max(peak[i], old[i]);
                }
            }
            for (int i = 0; i < dist.Length; i++) Debug.Log($"HOTSTONES OLD AND NEW {names[i]} ({dist[i]:0.0} m): largest difference {most[i]:0.000} C when a step runs, {any[i]:0.000} C at any frame (a reading up to one step old), over the whole fire; the old way's warmest {peak[i]:0.0} C, air {air:0} C");
            // a step uses the fire as it is at the step for the whole quarter second, so by the fire the stone is at most what it gains or loses in one step off
            Assert.Less(most[0], 0.5f, "near: as before, within one step"); Assert.Less(most[1], 0.5f, "middle: as before, within one step");
            Assert.Less(any[0], 1f, "near, between two steps: under a degree behind");
            Assert.LessOrEqual(most[2], HotStones.S.keepC + 0.05f, "at the farthest reach: no more than keepC");
            Assert.LessOrEqual(most[3], HotStones.S.keepC + 0.05f, "past the reach: what the old way gave it there was no more than keepC");
        }

        [Test]
        public void AWarmStoneCarriedPastTheReachKeepsCoolingAndNeverDropsToColdAtOnce()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 26.1f); const float air = -10f;
            for (int i = 0; i <= 60; i++) HotStones.Tend(w, Stones((a, new Vector3(0.4f, 0f, 0f))), air, i * 10.0); // ten minutes by the fire
            float warm = HotStones.C(a, air); Assert.Greater(warm, 100f, "it took the fire's heat");
            var rk = HeatRule.Of("rock"); var far = new Vector3(HotStones.ReachM(HotStones.WoodFireC(26.1f), 0.3f + HotStones.S.edgeM, air, rk.TakesWm2K, rk.LosesWm2K) + 20f, 0f, 0f);
            HotStones.Tend(w, Stones((a, far)), air, 600.5);
            float c1 = HotStones.C(a, air); Assert.Less(warm - c1, 1f, "half a second later, past the reach: it has hardly cooled");
            HotStones.Tend(w, Stones((a, far)), air, 900.0);
            float c2 = HotStones.C(a, air); Assert.Less(c2, c1, "it cools"); Assert.Greater(c2, air + 50f, "five minutes on it is still warm");
            for (int i = 1; i <= 100; i++) HotStones.Tend(w, Stones((a, far)), air, 900.0 + i * 600.0); // with no fire it cools slowly: over an hour each e-fold
            Assert.AreEqual(air, HotStones.C(a, air), 1e-3f, "hours later it is at the air and forgotten"); Assert.AreEqual(0, HotStones.Warm);
        }

        [Test]
        public void FiftyWarmCobblesInViewCostPerFrame()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f);
            var l = new List<FireRocks.Stone>();
            for (int k = 0; k < 50; k++) { float an = k * 0.1257f, r = 0.4f + 0.05f * (k % 10); l.Add(new FireRocks.Stone { At = new Vector3(Mathf.Cos(an) * r, 0f, Mathf.Sin(an) * r), Thing = new object(), Kg = 2f }); }
            for (int i = 0; i < 200; i++) HotStones.Tend(w, l, -10f, i / 60.0); // warm up, and the cobbles take heat
            Assert.AreEqual(50, HotStones.Warm);
            const int frames = 3000; float sink = 0f;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < frames; i++) { HotStones.Tend(w, l, -10f, (200 + i) / 60.0); sink += HotStones.FeltC(new Vector3(1f, 0f, 0f), -10f, 2.75f); }
            sw.Stop();
            double us = sw.Elapsed.TotalMilliseconds * 1000.0 / frames;
            Debug.Log($"HOTSTONES COST 50 cobbles: {us:F2} us per frame (Tend + one felt warmth), {frames} frames, check {sink:F0}");
            Assert.Less(us, 2000.0, "far under a frame's budget");
        }

        [Test]
        public void ATakenCobbleLeavesNoWarmthBehindAndSaysWhatItHeld()
        {
            HotStones.On = true; var w = FireAt(Vector3.zero, 10f); var s = Stones((a, new Vector3(0.4f, 0f, 0f)));
            for (int i = 0; i <= 60; i++) HotStones.Tend(w, s, -10f, i * 10f);
            float hot = HotStones.C(a, -10f);
            Assert.AreEqual(hot, HotStones.Taken(a, -10f), "the heat it had goes with him");
            Assert.AreEqual(0, HotStones.Warm);
            Assert.AreEqual(0f, HotStones.FeltC(new Vector3(0.9f, 0f, 0f), -10f, 2.75f), "the empty place is cold");
            Assert.AreEqual(-10f, HotStones.Taken(b, -10f), "one never kept: the air");
        }

        [Test]
        public void ACobbleSetDownHotStartsAtItsHeatAndCoolsFromThere()
        {
            HotStones.On = true; var at = new Vector3(3f, 0f, 0f);
            HotStones.Put(a, at, 300f, 2f, -10f, 100f);
            Assert.AreEqual(300f, HotStones.C(a, -10f));
            Assert.Greater(HotStones.FeltC(at + new Vector3(0.6f, 0f, 0f), -10f, 2.75f), 0f, "laid in a ring, it warms");
            HotStones.Tend(new WoodFire(null), Stones((a, at)), -10f, 100f + 1800f);
            float later = HotStones.C(a, -10f);
            Assert.Less(later, 300f); Assert.AreEqual(Rock(300f, 0f, 0f, 0f, 1800f), later, 0.5f, "the one heat rule from 300 C");
        }

        [Test]
        public void OffPutAndTakenDoNothing()
        {
            HotStones.On = false;
            HotStones.Put(a, Vector3.zero, 300f, 2f, -10f, 0f);
            Assert.AreEqual(0, HotStones.Warm);
            Assert.AreEqual(-10f, HotStones.Taken(a, -10f));
        }
    }
}
