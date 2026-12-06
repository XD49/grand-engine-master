using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-08b (Lead call on lead-enemy-attacks-v01): a Siphon kneels 5 s ONCE per raid at the warm ring's edge of a running Engine,
    // then rushes on; a COLD Engine (or a ring at zero) gets no kneel. Edit mode lights no Engine, so the edge and the fire are passed in.
    public class SiphonKneelTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.Kneels = 0; }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            Raider.All.Clear(); Gleaner.All.Clear(); FreshStatics.End();
        }

        static Raider Siphon() => Gleaner.Make(new Vector3(40f, 0f, 40f), 0, false, false, false).r;
        static float KneelS => Knobs.Get("fight_siphon_kneel_s", 5f);

        [Test]
        public void Kneels_OnceAtTheEdge_ForFiveSeconds_ThenRushes()
        {
            var r = Siphon();
            Assert.IsFalse(r.StartKneel(-3f, true), "outside the warm edge: walks on");
            Assert.IsTrue(r.StartKneel(0.1f, true), "reaches the edge of a running fire: kneels");
            Assert.IsTrue(r.Kneeling);
            Assert.AreEqual(5f, KneelS, 1e-4f, "5 s");
            float t = 0f;
            while (r.KneelTick(0.1f)) t += 0.1f;
            Assert.AreEqual(KneelS, t + 0.1f, 0.11f, "it stays down the whole kneel");
            Assert.IsFalse(r.Kneeling, "then rushes the coal");
            Assert.AreEqual(Vector3.one, r.bodyScale, "stands up");
            Assert.IsFalse(r.KneelTick(0.1f), "and moves on");
            Assert.IsFalse(r.StartKneel(5f, true), "once per raid: deeper in, no second kneel");
            Assert.AreEqual(1, Raider.Kneels);
        }

        [Test]
        public void ColdEngine_NoKneel_ItRushesAtOnce()
        {
            var r = Siphon();
            Assert.IsFalse(r.StartKneel(0.1f, false), "the fire is out: nothing to kneel to");
            Assert.IsFalse(r.Kneeling);
            Assert.IsFalse(r.StartKneel(2f, true), "the edge was reached cold: no kneel later in the same raid");
            Assert.IsFalse(r.StartKneel(-1000f, true), "a ring at zero is never reached");
            Assert.AreEqual(0, Raider.Kneels);
        }

        [Test]
        public void AHit_DoesNotBreakTheKneel()
        {
            var r = Siphon();
            Assert.IsTrue(r.StartKneel(0.1f, true));
            r.Hit(0.01f, Vector3.forward);
            Assert.IsTrue(r.Kneeling, "shot while kneeling: still down");
        }

        [Test]
        public void KnockersAndTheKnobOff_NeverKneel()
        {
            Assert.IsFalse(Gleaner.Make(new Vector3(40f, 0f, 40f), 0, true, false, false).r.StartKneel(0.1f, true), "a Knocker");
            float was = Knobs.Get("fight_siphon_kneel", 1f);
            try { Knobs.Set("fight_siphon_kneel", 0f); Assert.IsFalse(Siphon().StartKneel(0.1f, true), "knob off"); }
            finally { Knobs.Set("fight_siphon_kneel", was); }
        }
    }
}
