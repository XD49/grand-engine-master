using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 (Lead call): no nests in M1. With nests_on 0 no nest digs in and the herald Knocker never spawns, however long the run.
    public class NestOffTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Nest.ResetAll(); Raider.All.Clear(); Gleaner.All.Clear(); }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            Nest.ResetAll(); Tech.Done.Remove("automation"); Raider.All.Clear(); Gleaner.All.Clear(); Fight.T = 0f; Knobs.Reload(); FreshStatics.End();
        }

        [Test]
        public void NestsOff_60SimMinutesAfterAutomation_NoNest_NoKnocker()
        {
            Assert.AreEqual(0, Knobs.GetI("nests_on", -1), "M1 default: no nests");
            Tech.Done.Add("automation"); // nests come with tier 1: the gate is open
            for (Fight.T = 0f; Fight.T < 3600f; Fight.T += 1f) Nest.Tick();
            Assert.IsFalse(Nest.I, "no nest dug in");
            Assert.AreEqual(0, Nest.Made);
            foreach (var r in Raider.All) Assert.IsFalse(r.brute, "no herald Knocker");
        }
    }
}
