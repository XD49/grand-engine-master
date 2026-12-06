using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 1b (lead-enemy-attacks-v01: a Siphon is a thief only): with nothing to steal a Siphon waits at the warm edge
    // for siphon_idle_leave_s, then goes home empty. It never bites the Engine (siphon_bite_engine 0).
    public class SiphonIdleTests
    {
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Raider.All.Clear(); Gleaner.All.Clear(); Fight.Bites = 0;
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; } // an earlier test's engine: its tray would be loot
            Grid.Clear(); foreach (var s in Spill.All) if (s) Object.DestroyImmediate(s.gameObject); Spill.All.Clear(); // nothing to steal, nothing to wreck
        }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            Raider.All.Clear(); Gleaner.All.Clear(); Fight.Bites = 0; Knobs.Reload(); FreshStatics.End();
        }

        [Test]
        public void NothingToSteal_24Siphons_NoEngineBite_AllLeave()
        {
            Assert.AreEqual(0, Knobs.GetI("siphon_bite_engine", -1));
            float leave = Knobs.Get("siphon_idle_leave_s", -1f);
            Assert.AreEqual(12f, leave);
            Knobs.Set("siphon_wreck_when_empty", 0); // the wait-then-leave fallback (with wrecking on, no building left = straight home)
            for (int i = 0; i < 24; i++) Gleaner.Make(Quaternion.Euler(0, i * 15f, 0) * Vector3.forward * 30f, 0, false, false, false);
            Assert.AreEqual(24, Raider.All.Count);
            for (float t = 0f; t < 3f; t += 0.05f) Raider.StepAll(0.05f);
            foreach (var r in Raider.All) Assert.IsTrue(r.idle && !r.fleeing, "nothing to steal: it waits");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // edit mode: an escaped Siphon's Destroy logs an error
            for (float t = 3f; t < leave + 2f; t += 0.05f) Raider.StepAll(0.05f);
            Assert.AreEqual(0, Fight.Bites, "no Siphon bites the Engine");
            foreach (var r in Raider.All) Assert.IsTrue(r.fleeing || r.dead, "after the wait it goes home empty (the rest already got away)");
        }
    }
}
