using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, W1 (the whole-slice walk): fixes for the things that blocked the chain.
    public class Ring1WalkTests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; Hopper keep;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Craft.Reload();
            Knobs.Set("ring1_build_circle", 0);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Ruin.ClearAll(); keep = Hopper.I;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hopper.I = keep;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Craft.Reload();
        }

        // the sledge cost 30 ore, but ore is carried only in the 10-ore sack: it could never be made
        [Test]
        public void W1_EveryRing1Recipe_AsksForNoMoreSackOreThanTheSackHolds()
        {
            foreach (var r in Craft.Parts)
            {
                if (r.unlock != "ring1" || r.ins == null) continue;
                int ore = 0; foreach (var t in r.ins) if (Sack.IsSackOre(t)) ore++;
                Assert.LessOrEqual(ore, Sack.Cap, r.id + " needs more ore than one sack carries");
            }
        }

        // a raid breaks the hopper; the held-E repair brought back a plain chest, so no sack or sledge could empty again
        [Test]
        public void W1_ARepairedHopper_IsTheHopperAgain()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            Knobs.Set("ring1_repair_share", 0); // the flat cost (HARD-1 has its own tests)
            var h = Hopper.Make(T, 1); Assert.AreSame(h, Hopper.I);
            Ruin.Break(h); Assert.IsNull(Grid.At(T), "the raid broke it");
            en = Engineer.Make(Grid.ToWorld(T) + new Vector3(1.2f, 0f, 0f)); Engineer.I = en;
            for (int i = 0; i < 3; i++) en.Add(OreType.Scrap);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 }).Ok, "repaired");
            var back = Grid.At(T) as Hopper;
            Assert.IsNotNull(back, "a hopper again, not a plain chest");
            Assert.AreSame(back, Hopper.I, "it is the base's hopper the sack and the sledge empty into");
            Assert.AreEqual(1, back.dir, "facing the same way");
        }

        // a raider standing by the bunk killed the player ~3 s after every wake, for ever (a death loop)
        [Test]
        public void W1_AWakingPlayer_IsLeftAloneForAMoment_ThenFairGame()
        {
            en = Engineer.Make(Grid.ToWorld(T)); Engineer.I = en; IFighter f = en; var p = Players.Get(en.id);
            Assert.IsFalse(f.Down, "before any death: a target");
            p.wokeT = Sim.Time; // just woke on the bunk
            Assert.IsTrue(f.Down, "just woke: no enemy picks or keeps them as a target");
            p.wokeT = Sim.Time - Knobs.Get("ring1_wake_safe_s", 6f) - 0.1f;
            Assert.IsFalse(f.Down, "after the window: a target again");
            Ring1.OnForTest = 0; p.wokeT = Sim.Time;
            Assert.IsFalse(f.Down, "outside ring 1 nothing changes");
        }
    }
}
