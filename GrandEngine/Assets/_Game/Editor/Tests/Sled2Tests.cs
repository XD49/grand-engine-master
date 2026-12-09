using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SLED-2 (director-approved 12-09, the "hooked sledge" rule), behind ring1_sled_window, built against ring1_inv_slots on.
    // A: a made item goes sack > hooked sledge > nearest chest or parked sledge > waits in the maker (never dropped).
    // B: materials come from the sack > hooked sledge > chests by the bench. C: the build bar counts machines on the sledge.
    public class Sled2Tests
    {
        Engineer en; int[] stock0;
        static void Q() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

        [SetUp] public void Up()
        {
            Q();
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1; Knobs.Set("ring1_stacks_v2", 0f); /* PLAY3: these check the INV-1 sizes (2) */ Ring1Take.AutoForTest = 0; Inv1.Reload();
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Bench.Reset(); Hopper.I = null; Craft.Queue.Clear(); Ring1Make.Held.Clear();
            Knobs.Set("ring1_build_circle", 0); Knobs.Set("ring1_bench_wood", 0); Knobs.Set("ring1_inv_slots", 10); Craft.Reload();
            stock0 = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length);
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en; en.DropAll();
            Ring1Make.Held.Add(OreType.IronBar); Ring1Make.Held.Add(OreType.Scrap); // seen before (a recipe shows once its parts were held)
            SledWin.OnForTest = 1;
        }
        [TearDown] public void Down()
        {
            Q();
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hud.Open = null; Hud.SledOpen = null;
            foreach (var c in Chest.All.ToArray()) Grid.Remove(c);
            Chest.All.Clear(); Grid.Clear(); Craft.Queue.Clear(); Ring1Make.Held.Clear();
            System.Array.Copy(stock0, GameState.Stock, stock0.Length);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Bench.Reset(); Hopper.I = null; Knobs.Reload(); Inv1.Reload(); Craft.Reload();
            SledWin.OnForTest = -1; FreshStatics.End();
        }

        Sledge.Sled Sled(float dx, bool hooked = false) { var s = new Sledge.Sled { pos = en.transform.position + new Vector3(dx, 0f, 0f) }; s.pos.y = 0f; if (hooked) s.hookedBy = en.id; Sledge.All.Add(s); return s; }
        void Give(OreType t, int n) { for (int i = 0; i < n; i++) en.Add(t); }
        static void Load(Sledge.Sled s, OreType t, int n) { for (int i = 0; i < n; i++) s.load.Add(t); }
        static int On(Sledge.Sled s, OreType t) { int n = 0; foreach (var u in s.load) if (u == t) n++; return n; }
        Bench PutBench() => Bench.Make(Grid.ToTile(en.transform.position) + new Vector2Int(0, 2));
        Chest ChestAt(int dx, int dz = 0) => Chest.Make(Grid.ToTile(en.transform.position) + new Vector2Int(dx, dz));
        void FillSack() { Give(OreType.Copper, 2 * Inv1.Slots); Assert.IsTrue(Inv1.FullNow(en), "the sack is full"); }
        static Craft.Recipe Drill => Craft.For(BKind.Drill);
        static OreType DrillT => Ore.OfKind(BKind.Drill);
        void Make() { Assert.IsTrue(Craft.Add(Drill), "queued: " + Craft.Denied); Craft.Tick(99f); }

        [Test]
        public void ShipsOff_SackFullStillRefuses()
        {
            Q(); SledWin.OnForTest = -1; Knobs.Reload(); Knobs.Set("ring1_stacks_v2", 0f); Knobs.Set("ring1_inv_slots", 10); Craft.Reload();
            Assert.IsFalse(SledRoute.On);
            PutBench(); var s = Sled(1.5f, true); Load(s, OreType.IronBar, 6); Load(s, OreType.Scrap, 4); FillSack();
            Assert.IsFalse(Craft.Add(Drill), "knob 0: the sledge does not pay and nothing routes");
            Assert.AreEqual(10, s.load.Count);
        }

        [Test]
        public void A1_SackFirst()
        {
            Q(); PutBench(); Give(OreType.IronBar, 6); Give(OreType.Scrap, 4); var s = Sled(1.5f, true);
            Make();
            Assert.AreEqual(1, GameState.Stock[(int)BKind.Drill], "the drill is in the sack");
            Assert.AreEqual(0, s.load.Count); Assert.AreEqual(SledRoute.Where.Sack, SledRoute.LastW);
        }

        [Test]
        public void A2_HookedSledge_AndB_MaterialsFromIt()
        {
            Q(); PutBench(); FillSack(); var s = Sled(1.5f, true); Load(s, OreType.IronBar, 6); Load(s, OreType.Scrap, 4);
            Assert.AreEqual(1, Craft.CountCanMake(Drill, 5), "the sledge you pull pays");
            Make();
            Assert.AreEqual(0, On(s, OreType.IronBar)); Assert.AreEqual(0, On(s, OreType.Scrap));
            Assert.AreEqual(1, On(s, DrillT), "sack full: onto the hooked sledge");
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Drill]); Assert.AreEqual(SledRoute.Where.Sledge, SledRoute.LastW);
            Assert.AreEqual(1, Sledge.Used(s), "a small machine takes one slot on the sledge (a big one inv1_sledge_big)");
        }

        [Test]
        public void A3_NearestChest_ParkedSledgeCountsAsAChest()
        {
            Q(); PutBench(); FillSack(); Give(OreType.IronBar, 0);
            var ch = ChestAt(-2); var park = Sled(3f);
            var bars = ChestAt(0, 3); for (int i = 0; i < 6; i++) bars.Take(OreType.IronBar, bars.origin); for (int i = 0; i < 4; i++) bars.Take(OreType.Scrap, bars.origin);
            Assert.AreEqual(SledRoute.Where.Chest, SledRoute.Find(en, DrillT).w, "the chest is nearer");
            park.pos = en.transform.position + new Vector3(0.8f, 0f, 0f); park.pos.y = 0f;
            var sp = SledRoute.Find(en, DrillT); Assert.AreEqual(SledRoute.Where.Sledge, sp.w, "the parked sledge is nearer now"); Assert.AreSame(park, sp.s);
            Make();
            Assert.AreEqual(1, On(park, DrillT), "into the nearest: the parked sledge");
            park.pos = en.transform.position + new Vector3(30f, 0f, 0f);
            Assert.IsTrue(SledRoute.Give(en, OreType.IronBar)); Assert.AreEqual(1, ch.CountOf(OreType.IronBar), "then the chest");
            foreach (var c in Chest.All.ToArray()) Grid.Remove(c); Chest.All.Clear();
            var far = ChestAt(8); Assert.AreEqual(SledRoute.Where.None, SledRoute.Find(en, OreType.IronBar).w, "a chest beyond ring1_route_chest_m does not count");
        }

        [Test]
        public void A4_NowhereToGo_WaitsInTheMaker_NothingDropped()
        {
            Q(); PutBench(); Give(OreType.IronBar, 6); Give(OreType.Scrap, 4); int spills = Spill.All.Count;
            Assert.IsTrue(Craft.Add(Drill));
            Give(OreType.Copper, 2 * Inv1.Slots); // the sack fills while it is being made
            Craft.Tick(99f);
            Assert.IsTrue(Craft.Waiting, "made, nowhere to go: it waits at the bench"); Assert.AreEqual(1, Craft.Queue.Count);
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Drill]); Assert.AreEqual(spills, Spill.All.Count, "nothing dropped");
            Assert.AreEqual(SledRoute.Where.None, SledRoute.LastW);
            Craft.Cancel(0); Assert.AreEqual(1, Craft.Queue.Count, "a made item can't be cancelled back into parts");
            var s = Sled(1.5f, true); Craft.Tick(0.1f);
            Assert.IsFalse(Craft.Waiting); Assert.AreEqual(0, Craft.Queue.Count); Assert.AreEqual(1, On(s, DrillT), "hook a sledge: it lands");
        }

        [Test]
        public void B_MaterialsOrder_SackThenSledgeThenChests()
        {
            Q(); PutBench(); var s = Sled(1.5f, true);
            var ch = ChestAt(0, 3); for (int i = 0; i < 6; i++) ch.Take(OreType.IronBar, ch.origin);
            Give(OreType.IronBar, 2); Load(s, OreType.IronBar, 2); Give(OreType.Scrap, 4);
            Make();
            Assert.AreEqual(0, en.CountOf(OreType.IronBar), "the sack first"); Assert.AreEqual(0, On(s, OreType.IronBar), "then the sledge");
            Assert.AreEqual(4, ch.CountOf(OreType.IronBar), "then the chest by the bench: 2 of 6");
        }

        [Test]
        public void A_SmelterOutput_TakenByThePlayer_Routes()
        {
            Q(); FillSack();
            var sm = Smelter.Make(Grid.ToTile(en.transform.position) + new Vector2Int(-3, 1), 0); sm.outType = OreType.IronBar; sm.outN = 4;
            CmdResult Take() => Cmds.Apply(new Cmd { kind = CmdKind.Take, id = sm.id, a = -1, b = 99, dir = (int)Via.Window, tile = new Vector2Int(2, 0) });
            Assert.IsFalse(Take().Ok, "sack full, no sledge, no chest: the bars stay in the smelter"); Assert.AreEqual(4, sm.outN);
            var s = Sled(1.5f, true);
            Assert.IsTrue(Take().Ok); Assert.AreEqual(4, On(s, OreType.IronBar), "onto the sledge you pull"); Assert.AreEqual(0, sm.outN);
        }

        [Test]
        public void C_BuildFromTheSledge_HookedOrNear()
        {
            Q(); var s = Sled(10f); Load(s, DrillT, 1);
            Assert.AreEqual(0, Inv1.OnSledgeNear(BKind.Drill), "a parked sledge 10 m off: no");
            s.hookedBy = en.id; Assert.AreEqual(1, Inv1.OnSledgeNear(BKind.Drill), "hooked: its drill is in the build bar");
            var why = Builder.Check(BKind.Drill, Grid.ToTile(en.transform.position) + new Vector2Int(2, 0), null, en.transform.position, 0, null);
            Assert.IsFalse(why != null && why.StartsWith("No "), "not refused as none left: " + why);
            Inv1.UseBuilt(BKind.Drill, en.transform.position);
            Assert.AreEqual(0, On(s, DrillT), "placing one takes it off the sledge"); Assert.AreEqual(0, GameState.Stock[(int)BKind.Drill]);
            s.hookedBy = -1; s.pos = en.transform.position + new Vector3(2f, 0f, 0f); Load(s, Ore.OfKind(BKind.Smelter), 1);
            Assert.AreEqual(1, Inv1.OnSledgeNear(BKind.Smelter), "parked within inv1_sledge_m");
            Assert.IsFalse(SledRoute.SackFits(en, Ore.OfKind(BKind.Smelter)), "a big machine never goes into the sack");
            Assert.AreEqual(Inv1.SledgeBig, Sledge.Used(s));
        }
    }
}
