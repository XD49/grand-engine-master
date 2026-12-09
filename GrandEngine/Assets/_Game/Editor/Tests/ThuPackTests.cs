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
            Knobs.Set("ring1_start_plain", 0); Knobs.Set("ring1_heavy_on", 0); Assert.IsFalse(Ring1.Plain); Assert.IsFalse(Ring1Heavy.On); // (its own knobs: green with them on too)
            Assert.AreEqual(15f, Knobs.Get("ring1_heavy_hp_mult", 0f)); Assert.AreEqual(2f, Knobs.Get("ring1_wake_coal", -1f)); Assert.AreEqual(40f, Knobs.Get("ring1_plain_burn_s", 0f));
        }

        [Test]
        public void OnAPlainStart_TheHeavyFindsTheFireInTheHeatField_AndBreaksIt()
        {
            Knobs.Set("ring1_enemy_wreck_time_k", 1f); // RAID-FIX-1: this test pins the old wreck times (RaidFix1Tests checks the 2.5x)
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

        // THU-PACK-b (Lead): no dead end. A broken fire is back, standing but cold and empty, when you wake after a death.
        [Test]
        public void WakingAfterADeath_GivesBackAStandingFire_ColdAndEmpty()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_start_plain", 1);
            Ring1.Build(world.transform); en = Engineer.Make(Ring1.WakePos); Engineer.I = en; var p = Players.Get(0);
            var fire = Ring1.HomeHeatPos; Ruin.Break(HomeHeat.I);
            Assert.IsNull(HomeHeat.I, "the fire is broken"); Assert.IsNotNull(Ruin.At(HomeHeat.Tile), "a ruin stands there"); Assert.IsFalse(Heat.WarmAt(fire + Vector3.right * 2f));
            Assert.AreEqual(0, en.CountOf(OreType.Scrap), "alive, with no scrap, there is no way to rebuild it");
            WarmthMeter.Wake(p);
            var h = HomeHeat.I; Assert.IsNotNull(h, "a standing fire again"); Assert.IsTrue(h.Alive); Assert.AreEqual(HomeHeat.Tile, h.origin);
            Assert.IsNull(Ruin.At(HomeHeat.Tile), "the ruin is gone"); Assert.IsFalse(h.Lit, "cold"); Assert.AreEqual(0f, h.FuelS, 1e-3f, "and empty");
            Assert.IsFalse(Heat.WarmAt(fire + Vector3.right * 2f), "no warmth until you feed it"); Assert.AreEqual(2, en.CountOf(OreType.Coal), "with the wake coal in hand");
            h.SetFuelS(2f * h.StoveBurnS); Assert.IsTrue(h.Lit); Assert.IsTrue(Heat.WarmAt(fire + Vector3.right * 2f), "two coal: 80 s of fire");
            // a fire that is only out is left as it is; and the old start gives nothing back
            h.SetFuelS(0f); var same = h; WarmthMeter.Wake(p); Assert.AreSame(same, HomeHeat.I);
            Ruin.Break(HomeHeat.I); Ring1.PlainForTest = 0; WarmthMeter.Wake(p); Ring1.PlainForTest = -1; Assert.IsNull(HomeHeat.I, "not on the old start");
        }

        // THU-PACK-b: the every-third count is in the save. (A walking heavy is never in a save: you cannot sleep while a raider is out.)
        [Test]
        public void TheSaveKeepsTheHomeRaidCount_AndNoSleepWhileAHeavyWalks()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_start_plain", 1); Knobs.Set("ring1_heavy_on", 1);
            Ring1.Build(world.transform); Ring1Heavy.HomeVisits = 2;
            var d = Ring1Save.Capture(); Assert.AreEqual(2, d.homeVisits); Assert.AreEqual(Ring1Save.CurrentVersion, d.version);
            Ring1Visits.Reset(); Assert.AreEqual(0, Ring1Heavy.HomeVisits);
            Assert.IsTrue(Ring1Save.Load(d)); Assert.AreEqual(2, Ring1Heavy.HomeVisits, "a load does not reset the count");
            Assert.IsFalse(Ring1Heavy.Due(2)); Assert.IsTrue(Ring1Heavy.Due(Ring1Heavy.HomeVisits + 1), "the next home raid brings it");
            Assert.IsTrue(Ring1Save.CanSleep); Ring1Heavy.Spawn(Ring1.HomeHeatPos + Vector3.forward * 60f);
            Assert.IsFalse(Ring1Save.CanSleep, "no sleep, so no save, while a heavy is out there");
        }
    }
}
