using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R10: the receiving hopper (the one way in for ore) and the sack cap counting a whole command.
    public class HopperTests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(0, -90);

        [SetUp] public void Up() { Grid.Clear(); FreshStatics.Begin(); Ring1.OnForTest = 1; Cmds.Reset(); Players.Reset(); Sack.Reset(); Hopper.I = null; }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hopper.I = null;
            Grid.Clear(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FreshStatics.End();
        }
        static void TickAll(float dt) { var l = new List<Building>(Grid.all); foreach (var b in l) if (!b.wrecked && !b.asleep) b.Tick(dt); }
        static int OnBelts() { Belts.Ensure(); int n = 0; foreach (var l in Belts.Lines) n += l.Count; return n; }

        [Test]
        public void R10_StandByTheHopperOneSecond_SackGoesIn_ItHolds200_AndFeedsTheBeltInFront()
        {
            var h = Hopper.Make(T, 0);
            Assert.AreEqual(Knobs.GetI("ring1_hopper_cap", 200), h.Limit);
            Assert.IsFalse(h.CanTake(OreType.IronBar, T + Vector2Int.down), "ore only");

            en = Engineer.Make(Grid.ToWorld(T) + new Vector3(0f, 0f, -5f));
            for (int i = 0; i < 7; i++) en.Add(OreType.Iron);
            en.Add(OreType.Coal); en.Add(OreType.Scrap);
            Hopper.StepSack(en, 2f); Assert.AreEqual(0, h.items.Count, "too far");
            en.transform.position = Grid.ToWorld(T) + new Vector3(0f, 0f, -1.5f);
            Hopper.StepSack(en, 0.5f); Assert.AreEqual(0, h.items.Count, "not a second yet");
            Hopper.StepSack(en, 0.6f);
            Assert.AreEqual(7, h.items.Count, "the sack's ore goes in after 1 s");
            Assert.AreEqual(1, Sack.Count(en), "W2 (Lead): the coal stays in the sack"); Assert.AreEqual(1, en.CountOf(OreType.Scrap), "pocket things stay with you");

            // the one entry point (the sledge in R4 calls it too): what fits goes in, the rest stays in the load
            var load = new List<OreType>(); for (int i = 0; i < 250; i++) load.Add(OreType.Iron);
            Assert.AreEqual(193, h.Pour(load)); Assert.AreEqual(200, h.items.Count); Assert.AreEqual(57, load.Count, "the rest stays on the sledge");

            // a belt on its front tile carries the ore on (to the smelter)
            BeltTile.Make(T + Grid.Dirs[0], 0); BeltTile.Make(T + Grid.Dirs[0] * 2, 0);
            h.Touch();
            for (int i = 0; i < 20; i++) TickAll(0.1f);
            Assert.AreEqual(4, OnBelts(), 1, "about one ore every ring1_hopper_out_s (0.5 s)");
            Assert.AreEqual(200 - OnBelts(), h.items.Count, "what goes on the belt leaves the hopper");
        }

        [Test]
        public void R10_TheSackCapCountsWhatTheSameCommandAlreadyTook()
        {
            en = Engineer.Make(Grid.ToWorld(T)); Engineer.I = en;
            for (int i = 0; i < 8; i++) en.Add(OreType.Iron);
            Assert.AreEqual(2, Pack.Room(OreType.Iron, en, 0, null));
            Assert.AreEqual(1, Pack.Room(OreType.Iron, en, 1, null), "one already promised");
            Assert.AreEqual(0, Pack.Room(OreType.Iron, en, 1, new List<OreType> { OreType.Coal }), "and a coal taken by this command: full");
            Assert.AreEqual(2, Pack.Room(OreType.Iron, en, 0, new List<OreType> { OreType.IronBar }), "a plate is not sack ore");
        }
    }
}
