using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Job 2 (Lead calls after W2): a stove that is out shows the no-fuel state icon; the pick-up icon exists for the prompt band.
    public class Job2Tests
    {
        static readonly Vector2Int T = new Vector2Int(80, -160);

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
        }
        [TearDown] public void Down()
        {
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            FreshStatics.End();
        }

        [Test]
        public void Job2a_AStoveThatIsOut_ShowsTheNoFuelIcon()
        {
            Knobs.Set("ring1_start_plain", 0); Knobs.Set("ring1_home_burn_s", 1f);
            var h = HomeHeat.Make(T);
            Assert.IsTrue(h.Lit); Assert.AreEqual(0, h.RawState, "lit: no icon");
            for (int i = 0; i < 400; i++) Sim.TickBuildings(0.05f, false);
            Assert.IsFalse(h.Lit, "out of coal");
            Assert.AreEqual(3, h.RawState, "out: the no-fuel icon (StateIcons 3)");
            Assert.AreEqual("NoFuel", StateIcons.Names[h.RawState]);
            h.on = false; Assert.AreEqual(0, h.RawState, "switched off by hand: no icon");
        }

        [Test]
        public void Job2e_ThePickUpIcon_IsDrawnInCode()
        {
            Assert.IsNotNull(StateIcons.Pick); Assert.AreEqual(32, StateIcons.Pick.width);
        }
    }
}
