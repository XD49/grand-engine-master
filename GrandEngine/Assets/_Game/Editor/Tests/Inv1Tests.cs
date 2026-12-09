using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // INV-1 (Coder 4, Lead/director 12-09): the sack rule behind ring1_inv_slots (ships 0). 10 slots, one kind a slot up to its
    // stack (raw 2, bar 5, belt 10, clip 5, small machine 1), worn pick/pistol free; hand recipes anywhere, the rest at a made work
    // bench (sack + chests by it); big machines onto a sledge by the bench or the home stock; belts crafted; the sledge 20 slots.
    public class Inv1Tests
    {
        Engineer en; int[] stock0, pile0; int clips0, queue0;
        static void Q() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

        [SetUp] public void Up()
        {
            Q();
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1; Knobs.Set("ring1_stacks_v2", 0f); /* PLAY3: these check the INV-1 sizes (2) */ Inv1.Reload();
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Bench.Reset(); Ruin.ClearAll(); Hopper.All.Clear(); Hopper.I = null; Craft.Queue.Clear(); Ring1Make.Held.Clear();
            Knobs.Set("ring1_build_circle", 0); Knobs.Set("ring1_bench_wood", 0); Craft.Reload(); // no wood in ring 1 yet (GATHER-1)
            pile0 = new[] { Ring1Make.PileScrap, Ring1Make.PileCoal, Ring1Make.PileClips }; Ring1Make.PileScrap = Ring1Make.PileCoal = Ring1Make.PileClips = 0; // the pile is next to us
            stock0 = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length);
            clips0 = Fight.Clips; Fight.Clips = 0; queue0 = Fight.ClipQueue; Fight.ClipQueue = 0;
            en = Engineer.Make(Ring1.ScrapPos + new Vector3(1f, 0f, 0f)); Engineer.I = en; en.DropAll();
        }
        [TearDown] public void Down()
        {
            Q();
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            foreach (var c in Chest.All.ToArray()) Grid.Remove(c);
            Chest.All.Clear(); Grid.Clear(); Craft.Queue.Clear(); Ring1Make.Held.Clear();
            System.Array.Copy(stock0, GameState.Stock, stock0.Length); Fight.Clips = clips0; Fight.ClipQueue = queue0;
            Ring1Make.PileScrap = pile0[0]; Ring1Make.PileCoal = pile0[1]; Ring1Make.PileClips = pile0[2];
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Bench.Reset(); Ruin.ClearAll(); Hopper.All.Clear(); Hopper.I = null; Knobs.Reload(); Inv1.Reload(); Craft.Reload();
            FreshStatics.End();
        }
        void On() => Knobs.Set("ring1_inv_slots", 10);
        void Give(OreType t, int n) { for (int i = 0; i < n; i++) en.Add(t); }
        void Far() => en.transform.position = Ring1.ScrapPos + new Vector3(30f, 0f, 0f);
        static Craft.Recipe Row(string id) { foreach (var r in Craft.Builds) if (r.id == id) return r; foreach (var r in Craft.Parts) if (r.id == id) return r; return null; }
        Chest ChestAt(Vector3 p) => Chest.Make(Grid.ToTile(p));
        Bench PutBench() => Bench.Make(Grid.ToTile(en.transform.position) + new Vector2Int(2, 0));

        // 1 knob 0 = today's sack and pockets exactly
        [Test]
        public void Inv1_Off_IsToday()
        {
            Q();
            Assert.IsFalse(Inv1.On);
            Assert.AreEqual(Knobs.GetI("ring1_pockets", 8), Pack.Cap, "pockets");
            Assert.AreEqual(Sack.Cap, Pack.Room(OreType.Iron, en, 0, null), "the sack: 10 ore");
            Assert.AreEqual(50, Item.StackSize(Item.Of(OreType.Iron)));
            Assert.AreEqual("burner_drill", Craft.For(BKind.Drill).id, "the old drill row");
            Assert.AreEqual("belt", Craft.For(BKind.Belt).id, "the old belt row");
            Give(OreType.Iron, 4);
            Assert.AreEqual(Ring1Belt.Cost > 0 ? 4 / Ring1Belt.Cost : 1 << 20, Ring1Belt.Tiles(en, 0), "belts paid in ore");
            Far(); Assert.IsNull(Inv1.BenchWhy(Row("pick"), en), "crafting anywhere");
            Assert.AreEqual("Pack full", Pack.FullText);
        }

        // 2 slots and stack sizes; worn and home things take none
        [Test]
        public void Inv1_Slots_StackSizes_WornAndHomeFree()
        {
            Q(); On();
            Assert.AreEqual(10, Pack.Cap);
            Give(OreType.Iron, 3); Assert.AreEqual(2, Inv1.SlotsUsed(en), "3 ore = 2 slots of 2");
            Give(OreType.IronBar, 5); Assert.AreEqual(3, Inv1.SlotsUsed(en), "5 bars = 1 slot");
            GameState.Stock[(int)BKind.Belt] = 10; Assert.AreEqual(4, Inv1.SlotsUsed(en), "10 belts = 1 slot");
            Fight.Clips = 6; Assert.AreEqual(6, Inv1.SlotsUsed(en), "6 clips = 2 slots of 5");
            GameState.Stock[(int)BKind.Drill] = 2; Assert.AreEqual(8, Inv1.SlotsUsed(en), "a drill = a slot each");
            GameState.Stock[(int)BKind.Smelter] = 3; GameState.Stock[(int)BKind.Turret] = 1; Give(OreType.Pick, 1);
            Assert.AreEqual(8, Inv1.SlotsUsed(en), "smelter, turret (home stock) and the pick (worn): no slot");
            Assert.AreEqual(1 + 2 * 2, Inv1.Room(OreType.Iron, en), "the half slot of iron, then two free slots of 2");
            Give(OreType.Coal, 4); Assert.AreEqual(10, Inv1.SlotsUsed(en));
            Give(OreType.Iron, 1); Assert.AreEqual(0, Inv1.Room(OreType.Iron, en)); Assert.AreEqual(0, Inv1.Room(OreType.Scrap, en));
            Assert.AreEqual(Inv1.Full, Pack.FullSlots); Assert.AreEqual("Sack full", Pack.FullText);
            Assert.Greater(Inv1.Room(BKind.Smelter, en), 1000, "home stock has no limit");
            Assert.AreEqual(5, Inv1.Stack(Item.Of(OreType.Gear)), "anything not listed: inv1_stack_other");
            Assert.AreEqual(Inv1.Group.Big, Inv1.GroupOf((int)BKind.Turret)); Assert.AreEqual(Inv1.Group.Big, Inv1.GroupOf((int)BKind.Smelter));
        }

        // 3 a full sack refuses pick-ups: a dropped heap stays on the ground; an old save past the limit keeps its items
        [Test]
        public void Inv1_Full_RefusesPickups_OldSaveKeepsItems()
        {
            Q(); On();
            Give(OreType.Iron, 20); Assert.AreEqual(10, Inv1.SlotsUsed(en));
            var d = Sack.Leave(en.transform.position, OreType.Scrap, 2);
            Sack.Step(); Assert.AreEqual(2, d.ore.Count, "nothing taken"); Assert.AreEqual(0, en.CountOf(OreType.Scrap));
            en.Take(OreType.Iron, 2); Sack.Step(); Assert.AreEqual(2, en.CountOf(OreType.Scrap), "room for one slot: both scrap");
            Give(OreType.Iron, 10); Assert.AreEqual(28, en.CountOf(OreType.Iron), "past the limit (an old save): kept");
            Assert.AreEqual(0, Inv1.Room(OreType.Iron, en)); Assert.IsFalse(Inv1.Fits(OreType.IronBar, 1, en));
            Inv1.Give(en, OreType.Coal); Assert.AreEqual(0, en.CountOf(OreType.Coal), "Give: no room, it drops at your feet");
        }

        // 4 hand recipes anywhere from the sack; bench recipes need a made bench nearby; the bench is made by hand and set down
        [Test]
        public void Inv1_Bench_HandAnywhere_BenchRecipesNeedABench()
        {
            Q(); On();
            Ring1Make.Held.Add(OreType.Scrap); Ring1Make.Held.Add(OreType.IronBar);
            var burner = Row("field_burner"); var pick = Row("pick"); var bench = Row("bench_r1");
            Assert.IsNotNull(burner); Assert.IsNotNull(bench); Assert.IsTrue(bench.On, "the bench row shows under the knob");
            Far(); Give(OreType.Scrap, 11); Give(OreType.IronBar, 2);
            Assert.IsNull(Inv1.BenchWhy(pick, en), "pick: by hand"); Assert.IsNull(Inv1.BenchWhy(bench, en), "the bench: by hand");
            Assert.IsNull(Inv1.BenchWhy(new Craft.Recipe { id = "campfire", name = "Campfire" }, en), "campfire: by hand");
            Assert.AreEqual(Inv1.NeedsBench, Inv1.BenchWhy(burner, en)); Assert.AreEqual(0, Craft.CountCanMake(burner, 5), "greyed");
            Assert.IsFalse(Craft.Add(burner)); Assert.AreEqual(Inv1.NeedsBench, Craft.Denied); Assert.AreEqual(11, en.CountOf(OreType.Scrap), "nothing taken");
            Assert.IsTrue(Craft.Add(bench)); Craft.Tick(99f);
            Assert.AreEqual(1, en.CountOf(OreType.Bench)); Assert.AreEqual(5, en.CountOf(OreType.Scrap), "6 scrap");
            Assert.IsTrue(SetDown.IsPocketBuilding(OreType.Bench)); Assert.AreEqual(BKind.Wall, SetDown.KindOf(OreType.Bench));
            Assert.IsFalse(Ore.IsBuild(OreType.Bench), "not a building item");
            int used = Inv1.SlotsUsed(en);
            var b = PutBench(); en.Take(OreType.Bench, 1); Assert.AreEqual(used - 1, Inv1.SlotsUsed(en), "the bench took a slot");
            Assert.IsNull(Inv1.BenchWhy(burner, en), "at the bench"); Assert.IsTrue(Craft.Add(burner));
            Assert.IsNull(Inv1.PickUpWhy(b, en)); Assert.AreEqual(b, Bench.Near(en.transform.position, Inv1.BenchM));
            en.transform.position += new Vector3(0f, 0f, 30f); Assert.AreEqual(Inv1.NeedsBench, Inv1.BenchWhy(burner, en), "walked away");
        }

        // 5 chests near the bench feed it (a far chest does not); a big machine goes onto a sledge by the bench, else the home
        // stock (a bench at home), else refused; from a sledge near you it can be placed (home only, today's rule)
        [Test]
        public void Inv1_BigMachine_SledgeOrHomeStock_ChestsByTheBench()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            Q(); On();
            var sm = Row("smelter_r1"); Assert.IsNotNull(sm); Ring1Make.Held.Add(OreType.Scrap);
            en.transform.position = BuildCircle.BaseAt + new Vector3(60f, 0f, 0f); var b = PutBench();
            var far = ChestAt(b.Centre + new Vector3(12f, 0f, 0f)); for (int i = 0; i < 10; i++) far.items.Add(OreType.Iron);
            var c = ChestAt(b.Centre + new Vector3(0f, 0f, 2f)); for (int i = 0; i < 10; i++) c.items.Add(OreType.Iron);
            Give(OreType.Scrap, 6);
            Assert.AreEqual(Inv1.NeedsSledge, Inv1.BenchWhy(sm, en), "a field bench, no sledge"); Assert.IsFalse(Craft.Add(sm));
            var s = new Sledge.Sled { pos = b.Centre + new Vector3(-2f, 0f, 0f) }; Sledge.All.Add(s);
            Assert.AreEqual(1, Craft.CountCanMake(sm, 5), "sack scrap + the near chest's iron");
            Assert.IsTrue(Craft.Add(sm)); Assert.AreEqual(0, c.CountOf(OreType.Iron), "the near chest paid"); Assert.AreEqual(10, far.CountOf(OreType.Iron));
            Craft.Tick(99f);
            Assert.AreEqual(1, s.load.Count); Assert.AreEqual(Ore.OfKind(BKind.Smelter), s.load[0], "on the sledge");
            Assert.AreEqual(Inv1.SledgeBig, Sledge.Used(s)); Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter]); Assert.AreEqual(0, Inv1.SlotsUsed(en));
            Assert.AreEqual(1, Inv1.OnSledge(BKind.Smelter, en.transform.position));
            Assert.AreEqual(0, Inv1.OnSledge(BKind.Smelter, en.transform.position + new Vector3(20f, 0f, 0f)), "too far from the sledge");
            Knobs.Set("ring1_build_circle", 1);
            Assert.IsNotNull(Builder.Check(BKind.Smelter, Grid.ToTile(en.transform.position) + new Vector2Int(0, 2), null, en.transform.position, 0, null), "out here: not allowed (home only)");
            Inv1.UseBuilt(BKind.Smelter, en.transform.position); Assert.AreEqual(0, s.load.Count, "placing takes it off the sledge");
            // a bench at home, no sledge: the home stock
            en.transform.position = BuildCircle.BaseAt + new Vector3(4f, 0f, 4f); PutBench(); Sledge.All.Clear();
            Give(OreType.Scrap, 6); for (int i = 0; i < 10; i++) en.Add(OreType.Iron);
            Assert.IsTrue(Inv1.BenchAtHome(en)); Assert.IsNull(Inv1.BenchWhy(sm, en));
            Assert.IsTrue(Craft.Add(sm)); Craft.Tick(99f); Assert.AreEqual(1, GameState.Stock[(int)BKind.Smelter], "home stock");
            Assert.AreEqual(1 + 0, GameState.Stock[(int)BKind.Smelter] + Inv1.OnSledge(BKind.Smelter, en.transform.position));
        }

        // 6 no room for what a craft makes: refused, every input goes back where it was
        [Test]
        public void Inv1_NoRoomForTheOutput_Refused_InputsBack()
        {
            Q(); On();
            var mast = Row("field_mast"); Assert.IsNotNull(mast); Ring1Make.Held.Add(OreType.IronBar);
            Give(OreType.Iron, 20);
            var bn = PutBench(); var c = ChestAt(bn.Centre + new Vector3(0f, 0f, 2f)); for (int i = 0; i < 5; i++) c.items.Add(OreType.IronBar);
            Assert.IsFalse(Craft.Add(mast)); Assert.AreEqual(Inv1.Full, Craft.Denied);
            Assert.AreEqual(5, c.CountOf(OreType.IronBar), "the bars went back into the chest"); Assert.AreEqual(0, Craft.Queue.Count);
            en.Take(OreType.Iron, 2);
            Assert.IsTrue(Craft.Add(mast)); Craft.Tick(99f); Assert.AreEqual(1, en.CountOf(OreType.FieldMast));
        }

        // 7 the starter recipes all fit a sack of 10 slots (Lead: report any that do not)
        [Test]
        public void Inv1_StarterRecipes_FitTheSackAlone()
        {
            Q(); On();
            foreach (var id in new[] { "pick", "sledge", "field_burner", "field_mast", "drill_r1", "belt_r1", "heater_ii", "smelter_r1", "bench_r1" }) // turret_r1 (11 slots) and heater_iii come from chests by the bench (Lead 12-09)
            {
                var r = Row(id); Assert.IsNotNull(r, id);
                var n = new System.Collections.Generic.Dictionary<OreType, int>(); foreach (var t in r.ins) { n.TryGetValue(t, out int k); n[t] = k + 1; }
                int slots = 0; foreach (var kv in n) { int st = Inv1.Stack(Inv1.IdOf(kv.Key)); slots += (kv.Value + st - 1) / st; }
                Assert.LessOrEqual(slots, Inv1.Slots, $"{id} needs {slots} slots");
            }
        }

        // 8 belts are crafted (1 bar -> 2) and a tile uses one; no ore path; the ring 1 drill eats no smelter
        [Test]
        public void Inv1_Belts_Crafted_TileUsesABelt_DrillR1()
        {
            Q(); On();
            Assert.AreEqual("belt_r1", Craft.For(BKind.Belt).id); Assert.AreEqual("drill_r1", Craft.For(BKind.Drill).id);
            Assert.IsNull(Craft.For(BKind.Drill).Bins, "no smelter eaten");
            Give(OreType.Iron, 4);
            Assert.AreEqual(0, Ring1Belt.Tiles(en, 0), "ore no longer pays"); Assert.IsFalse(Ring1Belt.Pay(en, 0)); Assert.AreEqual(4, en.CountOf(OreType.Iron));
            StringAssert.Contains("bench", Ring1Belt.NoPay(en, 0));
            Ring1Make.Held.Add(OreType.IronBar); Give(OreType.IronBar, 1); PutBench();
            Assert.IsTrue(Craft.Add(Craft.For(BKind.Belt))); Craft.Tick(99f);
            Assert.AreEqual(2, GameState.Stock[(int)BKind.Belt]); Assert.AreEqual(2, Ring1Belt.Tiles(en, 0));
            Assert.IsTrue(Ring1Belt.Pay(en, 0)); Assert.AreEqual(1, GameState.Stock[(int)BKind.Belt]);
        }

        // 9 the sledge: 20 slots of the same stacks (40 ore), not 60
        [Test]
        public void Inv1_Sledge_20Slots()
        {
            Q();
            var s = new Sledge.Sled(); for (int i = 0; i < 39; i++) s.load.Add(OreType.Iron);
            Assert.IsTrue(Sledge.HasRoom(s, OreType.Iron), "knob 0: 60 ore");
            On();
            Assert.AreEqual(20, Sledge.Used(s)); Assert.IsTrue(Sledge.HasRoom(s, OreType.Iron), "the half slot");
            s.load.Add(OreType.Iron); Assert.IsFalse(Sledge.HasRoom(s, OreType.Iron)); Assert.IsFalse(Sledge.HasRoom(s, OreType.Copper));
            Assert.AreEqual(20, Sledge.Max);
            var t = new Sledge.Sled(); t.load.Add(Ore.OfKind(BKind.Turret)); t.load.Add(OreType.Iron); Assert.AreEqual(Inv1.SledgeBig + 1, Sledge.Used(t), "a big machine: 4 slots");
        }

        // 10 picking a building up needs a slot (a big machine does not); clips need room (by hand, anywhere)
        [Test]
        public void Inv1_PickUpNeedsASlot_ClipsNeedRoom()
        {
            Q(); On();
            var m = FieldMast.Make(Grid.ToTile(Ring1.ScrapPos) + new Vector2Int(40, 0));
            Give(OreType.Iron, 20);
            Assert.AreEqual(Inv1.Full, Inv1.PickUpWhy(m, en));
            en.Take(OreType.Iron, 2); Assert.IsNull(Inv1.PickUpWhy(m, en));
            Give(OreType.Iron, 2); Fight.Clips = 0;
            Assert.AreEqual(Inv1.Full, Inv1.ClipWhy(en), "no room for a clip");
            en.Take(OreType.Iron, 2); Assert.IsNull(Inv1.ClipWhy(en));
            Far(); Assert.IsNull(Inv1.ClipWhy(en), "the clip is made by hand, anywhere");
            Knobs.Set("ring1_inv_slots", 0); Assert.IsNull(Inv1.ClipWhy(en)); Assert.IsNull(Inv1.PickUpWhy(m, en));
        }

        // ---- INV-1b ----
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }

        // 11 the build bar counts big machines on a sledge near you (and only near)
        [Test]
        public void Inv1b_BuildBar_CountsMachinesOnASledgeNearby()
        {
            Q(); On();
            var s = new Sledge.Sled { pos = en.transform.position + new Vector3(2f, 0f, 0f) }; s.load.Add(Ore.OfKind(BKind.Smelter)); Sledge.All.Add(s);
            Assert.AreEqual(1, Inv1.OnSledgeNear(BKind.Smelter)); Assert.AreEqual(0, Inv1.OnSledgeNear(BKind.Turret));
            Far(); Assert.AreEqual(0, Inv1.OnSledgeNear(BKind.Smelter), "too far from it");
            Knobs.Set("ring1_inv_slots", 0); en.transform.position = s.pos; Assert.AreEqual(0, Inv1.OnSledgeNear(BKind.Smelter), "knob off: nothing");
        }

        // 12 a big craft queued for a sledge reserves its room: a second one at a field bench is refused, not sent home
        [Test]
        public void Inv1b_SledgeReservation_SecondBigCraftRefused()
        {
            Q(); On();
            var sm = Row("smelter_r1"); Ring1Make.Held.Add(OreType.Scrap);
            en.transform.position = BuildCircle.BaseAt + new Vector3(60f, 0f, 0f); var b = PutBench();
            var c = ChestAt(b.Centre + new Vector3(0f, 0f, 2f)); for (int i = 0; i < 20; i++) c.items.Add(OreType.Iron);
            var s = new Sledge.Sled { pos = b.Centre + new Vector3(-2f, 0f, 0f) }; for (int i = 0; i < 32; i++) s.load.Add(OreType.Iron); Sledge.All.Add(s);
            Assert.AreEqual(16, Sledge.Used(s), "room for one machine (4 slots)");
            Give(OreType.Scrap, 12);
            Assert.IsTrue(Craft.Add(sm)); Assert.AreEqual(1, Inv1.Reserved(s));
            Assert.AreEqual(Inv1.NeedsSledge, Inv1.BenchWhy(sm, en), "its room is taken"); Assert.IsFalse(Craft.Add(sm)); Assert.AreEqual(1, Craft.Queue.Count);
            Assert.AreEqual(6, en.CountOf(OreType.Scrap), "the second paid nothing");
            Craft.Tick(99f); Assert.AreEqual(20, Sledge.Used(s)); Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter], "nothing sent home");
            Assert.AreEqual(0, Inv1.Reserved(s));
        }

        // 13 a wrecked bench leaves a ruin; a repair by hand (half its price in scrap) brings the bench back
        [Test]
        public void Inv1b_BenchRuin_RepairBringsItBack()
        {
            Q(); On();
            var b = PutBench(); var tile = b.origin;
            Ruin.Break(b);
            var r = Ruin.At(tile); Assert.IsNotNull(r, "a ruin"); Assert.AreEqual(Bench.PointNameC, r.stove); Assert.AreEqual(0, Bench.All.Count);
            Assert.AreEqual("bench", Ring1Hold.RuinName(r)); Assert.AreEqual(Craft.ForItem(OreType.Bench).ins.Length, Ring1Hold.PriceOf(r));
            int cost = Ring1Hold.ScrapCostFor(r); Assert.Greater(cost, 0);
            Give(OreType.Scrap, cost);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = tile, b = 1 });
            Assert.IsNull(Ruin.At(tile), "repaired"); Assert.AreEqual(1, Bench.All.Count); Assert.AreEqual(tile, Bench.All[0].origin);
            Assert.AreEqual(0, en.CountOf(OreType.Scrap), "paid");
        }

        // 14 (Coder 3's find) a pour into the hopper bumps its Version, so the view redraws its cubes
        [Test]
        public void Inv1b_HopperPour_BumpsVersion()
        {
            Q();
            var h = Hopper.Make(Grid.ToTile(en.transform.position) + new Vector2Int(5, 0), 0);
            int v = h.Version; var load = new System.Collections.Generic.List<OreType> { OreType.Iron, OreType.Iron };
            Assert.AreEqual(2, h.Pour(load)); Assert.Greater(h.Version, v);
            v = h.Version; Assert.AreEqual(0, h.Pour(load)); Assert.AreEqual(v, h.Version, "nothing poured: no redraw");
        }
    }
}
