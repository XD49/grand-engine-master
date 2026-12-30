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
        [TearDown] public void End() { HotStones.On = false; HotStones.Forget(); }

        static WoodFire FireAt(Vector3 at, float kw, float radius = 0.3f)
        {
            var w = new WoodFire(null);
            w.Groups.Add(new WoodGroup { At = at, Kw = kw, Radius = radius });
            return w;
        }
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
            HotStones.Tend(w, Stones(), -10f, 700f);
            Assert.AreEqual(1, HotStones.Warm, "not near and still hot: kept");
            HotStones.Tend(w, Stones(), -10f, 700f + 10f * 3600f);
            Assert.AreEqual(0, HotStones.Warm, "cooled to the air: forgotten");
        }
    }
}
