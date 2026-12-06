using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 1c (Lead CHECK): the idle branch never catches a Siphon while loot remains. One loaded drill buffer + one spill,
    // 6 Siphons: they rob both, none idles while anything is left. Plus the held/lost rule: only loot-carrying escapes count.
    public class SiphonRobTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Fight.Bites = 0; }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            foreach (var s in Spill.All) if (s) Object.DestroyImmediate(s.gameObject);
            Spill.All.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Grid.Clear(); Fight.Bites = 0; FreshStatics.End();
        }

        [Test]
        public void BufferAndSpill_6Siphons_RobBoth_NoneIdlesWhileLootRemains()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // edit mode: an escaped Siphon's Destroy logs an error
            var spill = Spill.MakeAt(new Vector3(-20f, 0f, 0f), OreType.Iron, 8);
            var drill = new Drill { origin = new Vector2Int(20, 0) }; Grid.Register(drill);
            for (int i = 0; i < 8; i++) drill.buffer.Enqueue(OreType.Iron);
            for (int i = 0; i < 6; i++) Gleaner.Make(Quaternion.Euler(0, i * 60f, 0) * Vector3.forward * 35f, 0, false, false, false);
            Assert.AreEqual(6, Raider.All.Count);
            int stolenStart = Fight.Stolen;
            for (float t = 0f; t < 40f; t += 0.05f)
            {
                Raider.StepAll(0.05f);
                if (spill.ore.Count + drill.buffer.Count > 0)
                    foreach (var r in Raider.All) Assert.IsFalse(!r.dead && r.idle, $"a Siphon idled at {t:0.00}s with {spill.ore.Count} in the spill and {drill.buffer.Count} in the buffer");
            }
            Assert.AreEqual(0, spill.ore.Count, "the spill is robbed");
            Assert.AreEqual(0, drill.buffer.Count, "the drill buffer is robbed");
            int carried = 0; foreach (var r in Raider.All) if (!r.dead) carried += r.loot.Count;
            Assert.AreEqual(16, Fight.Stolen - stolenStart + carried, "all 16 taken (escaped or still on the way home)");
            Assert.AreEqual(0, Fight.Bites, "no Engine bite");
        }

        [TestCase(12, 4, 0, 0, true, TestName = "Raid held 1c: a third got away with loot")]
        [TestCase(12, 5, 0, 0, false, TestName = "Raid lost 1c: more than a third got away with loot")]
        [TestCase(12, 0, 1, 0, false, TestName = "Raid lost 1c: a down")]
        [TestCase(12, 0, 0, 3, true, TestName = "Raid held: 3 buildings destroyed (raid_held_wrecked 3)")]
        [TestCase(12, 0, 0, 4, false, TestName = "Raid lost: 4 buildings destroyed")]
        public void RaidHeld_LootEscapesDownsWrecks(int size, int escaped, int downs, int wrecked, bool held)
            => Assert.AreEqual(held, Fight.RaidHeld(size, escaped, downs, wrecked));
    }
}
