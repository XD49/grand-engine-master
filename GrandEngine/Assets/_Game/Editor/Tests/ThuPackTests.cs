using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // THU-PACK: the plain start (BASE-0) and the heavy (HEAVY-1) together, and the Lead's softened death loop (ring1_wake_coal).
    public class ThuPackTests
    {
        GameObject world; Engineer en;

        [SetUp] public void Up()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // a ruin left by the test before uses Destroy
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Ring1.SavedPlain = -1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ruin.ClearAll(); Ring1Visits.Reset();
            world = new GameObject("test world");
            Ring1Save.PathForTest = System.IO.Path.Combine(System.IO.Path.GetFullPath("Temp"), "thupack_test_save.json");
            if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest);
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject); if (world) Object.DestroyImmediate(world);
            Engineer.I = null; en = null; HomeHeat.I = null; Stove.Stoves.Clear(); Ring1.SavedPlain = -1; Ring1Save.PathForTest = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); OrePatches.Clear(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset();
            Heat.Points.Clear(); Ring1Visits.Reset(); Knobs.Reload(); FreshStatics.End();
        }
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); } }

        [Test]
        public void BothShipOff_AndTheLeadsNumbers()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Assert.AreEqual(0f, Knobs.Get("ring1_start_plain", -1f)); Assert.AreEqual(0f, Knobs.Get("ring1_heavy_on", -1f));
            Assert.AreEqual(15f, Knobs.Get("ring1_heavy_hp_mult", 0f)); Assert.AreEqual(2f, Knobs.Get("ring1_wake_coal", -1f)); Assert.AreEqual(40f, Knobs.Get("ring1_plain_burn_s", 0f));
        }

        [Test]
        public void OnAPlainStart_TheHeavyFindsTheFireInTheHeatField_AndBreaksIt()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_start_plain", 1); Knobs.Set("ring1_heavy_on", 1);
            Ring1.Build(world.transform); var h = HomeHeat.I; Assert.IsTrue(h.Lit);
            var fire = Ring1.HomeHeatPos; fire.y = 0f;
            Assert.IsTrue(Ring1Heavy.Goal(out var goal), "the lit fire is a heat number in the field"); Assert.Less((goal - fire).magnitude, 0.01f);
            var r = Ring1Heavy.Spawn(fire + new Vector3(0f, 0f, 30f)); Run(0.1f);
            Assert.Less((r.HeavyGoal - fire).magnitude, 0.01f, "its one line ends at the fire");
            Run(13f); Assert.IsTrue(h.Alive, "not there yet (30 m at 2 m/s)");
            Run(6f); Assert.IsFalse(h.Alive, "three blows break the fire (there at 13.5 s, blows at 15, 16.5 and 18 s)");
            Run(3f); Assert.IsTrue(r.r1Leaving, "then it goes back");
            Assert.IsFalse(Ring1Heavy.Goal(out _), "no heat left at home"); Assert.IsFalse(Heat.WarmAt(fire + Vector3.right * 2f), "the base is cold: the fire-out loop begins");
        }

        [Test]
        public void WakingWithTheFireOut_GivesCoal_OncePerDeath_PlainStartOnly()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_start_plain", 1);
            Ring1.Build(world.transform); var h = HomeHeat.I; en = Engineer.Make(Ring1.WakePos); Engineer.I = en; var p = Players.Get(0);
            WarmthMeter.Wake(p); Assert.AreEqual(0, en.CountOf(OreType.Coal), "the fire is lit: nothing");
            h.SetFuelS(0f); Assert.IsFalse(h.Lit);
            WarmthMeter.Wake(p); Assert.AreEqual(2, en.CountOf(OreType.Coal), "ring1_wake_coal coal in hand");
            Assert.Less((en.transform.position - Ring1.WakePos).magnitude, 0.01f, "at the bunk");
            en.DropAll(); Knobs.Set("ring1_wake_coal", 0); WarmthMeter.Wake(p); Assert.AreEqual(0, en.CountOf(OreType.Coal), "0 = off");
            Knobs.Set("ring1_wake_coal", 2); Ring1.PlainForTest = 0; WarmthMeter.Wake(p); Ring1.PlainForTest = -1;
            Assert.AreEqual(0, en.CountOf(OreType.Coal), "not on the old start");
            // once per death: the sim wakes you once a life (Players.Tick), so one death = one gift
            int life = p.life; Players.Die(0); for (int i = 0; i < 4000 && p.life == life; i++) Players.Tick(0.05f);
            Assert.AreEqual(life + 1, p.life); Assert.AreEqual(WarmthMeter.On ? 2 : 0, en.CountOf(OreType.Coal), "one wake, one gift");
            for (int i = 0; i < 200; i++) Players.Tick(0.05f); Assert.AreEqual(WarmthMeter.On ? 2 : 0, en.CountOf(OreType.Coal), "and no more until the next death");
        }
    }
}
