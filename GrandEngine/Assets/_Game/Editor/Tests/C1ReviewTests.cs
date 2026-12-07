using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 C1-5 Lead review: locked things refused through Cmd, the clip gate, hand-craft surplus, the research pull,
    // a Lab placed twice, a craft queue of 5, and a Fitter with a blocked output waking when the belt frees.
    public class C1ReviewTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en;
        static readonly Vector2Int O = new Vector2Int(0, -120);

        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Tech.Reset(); Craft.Queue.Clear(); Craft.T = 0f; }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null; Craft.Queue.Clear();
            Grid.Clear(); Cmds.Reset(); Players.Reset(); Tech.Reset(); Lab.All.Clear(); Building.SleepOn = true; FreshStatics.End();
        }
        Engineer Player(Vector3 at)
        {
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at;
            return en;
        }
        static int Index(Craft.Recipe[] a, Craft.Recipe r) => System.Array.IndexOf(a, r);
        static void CraftFor(float s) { for (float t = 0; t < s; t += 0.05f) Craft.Tick(0.05f); }

        [Test]
        public void Locked_PlaceAndCraft_RefusedThroughCmd()
        {
            Player(Grid.ToWorld(O));
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Assembler]);
            var p = Cmds.Apply(new Cmd { kind = CmdKind.Place, bkind = BKind.Assembler, tile = O + Vector2Int.right, dir = 0 });
            Assert.IsFalse(p.Ok, "a locked Fitter can't be placed");
            for (int i = 0; i < 40; i++) en.Add(OreType.IronBar);
            for (int i = 0; i < 20; i++) en.Add(OreType.CopperBar);
            var c = Cmds.Apply(new Cmd { kind = CmdKind.Craft, a = 1, b = Index(Craft.Builds, Craft.For(BKind.Assembler)), dir = 1 });
            Assert.IsFalse(c.Ok, "nor crafted"); Assert.AreEqual(0, Craft.Queue.Count);
            var w = Cmds.Apply(new Cmd { kind = CmdKind.Craft, a = 0, b = Index(Craft.Parts, Craft.ForItem(OreType.Cam)), dir = 1 });
            Assert.IsFalse(w.Ok, "copper wire waits for Fine work");
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.CraftClip, b = 1 }).Ok, "no clip before First guns");
            Assert.IsFalse(Fight.QueueClip(), "the J key path too");
            Tech.Done.Add("firstguns"); Tech.Find("firstguns").apply();
            Assert.IsTrue(Fight.QueueClip(), "open after First guns");
            Fight.ResetAmmo();
        }

        [Test]
        public void ControlPlate_ByHand_KeepsTheSpareWire()
        {
            Player(Grid.ToWorld(O));
            for (int i = 0; i < 10; i++) Unlocks.BarMade(OreType.CopperBar);
            en.Add(OreType.IronBar); en.Add(OreType.CopperBar); en.Add(OreType.CopperBar);
            Assert.IsTrue(Craft.Add(Craft.ForItem(OreType.Circuit)));
            Assert.AreEqual(3, Craft.Queue.Count, "wire, wire, plate");
            CraftFor(2f);
            Assert.AreEqual(1, en.CountOf(OreType.Circuit));
            Assert.AreEqual(1, en.CountOf(OreType.Cam), "4 wire made, 3 used: 1 comes back");
            Assert.AreEqual(0, en.CountOf(OreType.CopperBar)); Assert.AreEqual(0, en.CountOf(OreType.IronBar));
        }

        [Test]
        public void CraftQueue_OfFive()
        {
            Player(Grid.ToWorld(O));
            for (int i = 0; i < 10; i++) en.Add(OreType.IronBar);
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Craft, a = 0, b = Index(Craft.Parts, Craft.ForItem(OreType.Gear)), dir = 5 });
            Assert.IsTrue(r.Ok); Assert.AreEqual(5, Craft.Queue.Count, "shift-click: 5 queued");
            Assert.AreEqual(0, en.CountOf(OreType.IronBar), "the bars are taken when queued");
            CraftFor(2.4f); Assert.AreEqual(4, en.CountOf(OreType.Gear), "0.5 s each");
            CraftFor(0.2f); Assert.AreEqual(5, en.CountOf(OreType.Gear));
        }

        [Test]
        public void Lab_PlacedTwice_OpensTheStudyPackOnce()
        {
            int fired = 0; System.Action<string, string> f = (a, b) => fired++;
            Unlocks.Opened += f;
            try
            {
                Unlocks.Built(BKind.Lab); Unlocks.Built(BKind.Lab); // placed, picked up, placed again
                Assert.AreEqual(1, fired); Assert.IsTrue(Unlocks.HasFree("studypack"));
            }
            finally { Unlocks.Opened -= f; }
        }

        [Test]
        public void FinishedResearch_AsksForTheScreen_EvenWithOneQueued()
        {
            var l = new Lab { kind = BKind.Lab, TestPowered = true }; for (int i = 0; i < 20; i++) l.items.Add(OreType.Plug); Lab.All.Add(l);
            Tech.Click(Tech.Find("wall"));
            Assert.IsFalse(Tech.ScreenAsked);
            Tech.Node done = null; for (int i = 0; i < 10000 && done == null; i++) done = Tech.Tick(0.1f);
            Assert.IsNotNull(done); Assert.IsTrue(Tech.ScreenAsked, "the view opens the research screen");
            Assert.IsFalse(Fight.Tier1Done, "no old tier reward");
        }

        [Test]
        public void Fitter_BlockedOutput_Sleeps_AndWakesWhenTheBeltFrees()
        {
            int on = Run(true, out bool slept), off = Run(false, out _);
            Assert.IsTrue(slept, "blocked, it sleeps");
            Assert.AreEqual(20, on, "every gear arrives with sleep on");
            Assert.AreEqual(off, on, "the same as with sleep off");
        }
        int Run(bool sleep, out bool slept)
        {
            Grid.Clear(); Building.SleepOn = sleep; slept = false;
            Vector2Int P(int x) => O + new Vector2Int(x, 0);
            var src = Chest.Make(P(0)); for (int i = 0; i < 40; i++) src.Take(OreType.IronBar, src.origin);
            Inserter.Make(P(1), 1);
            var f = Assembler.Make(P(2), 1); f.TestShare = 1f; f.SetRecipe(Assembler.IndexOf(OreType.Gear)); // PF-6 A0: no recipe until set
            var m = P(2 + f.size.x); // PF-6 item 2: no mouth, an arm takes the product out
            Inserter.Make(m, 1);
            var dst = Chest.Make(m + Vector2Int.right); dst.Limit = 1;
            for (int k = 0; k < 4000; k++)
            {
                if (k == 1500) { slept = f.asleep; dst.Limit = Chest.Cap; }
                Sim.TickBuildings(0.05f, false);
            }
            int n = 0; foreach (var t in dst.items) if (t == OreType.Gear) n++;
            return n;
        }
    }
}
