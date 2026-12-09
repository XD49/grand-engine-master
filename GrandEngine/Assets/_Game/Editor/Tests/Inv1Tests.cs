using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // INV-1 (Coder 4, Lead/director 12-09): the sack rule behind ring1_inv_slots (ships 0). 10 slots, one kind a slot up to its
    // stack (raw 2, bar 5, belt 10, clip 5, small machine 1), worn pick/pistol free, big machines to the home stock, crafting at
    // the scrap pile from the sack + chests near it, belts crafted, the sledge 20 slots.
    public class Inv1Tests
    {
        Engineer en; int[] stock0, pile0; int clips0, queue0;
        static void Q() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

        [SetUp] public void Up()
        {
            Q();
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1; Inv1.Reload();
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Craft.Queue.Clear(); Ring1Make.Held.Clear();
            Knobs.Set("ring1_build_circle", 0);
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
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Knobs.Reload(); Inv1.Reload();
            FreshStatics.End();
        }
        void On() => Knobs.Set("ring1_inv_slots", 10);
        void Give(OreType t, int n) { for (int i = 0; i < n; i++) en.Add(t); }
        void Far() => en.transform.position = Ring1.ScrapPos + new Vector3(30f, 0f, 0f);
        static Craft.Recipe Row(string id) { foreach (var r in Craft.Builds) if (r.id == id) return r; foreach (var r in Craft.Parts) if (r.id == id) return r; return null; }
        Chest ChestAt(Vector3 p) => Chest.Make(Grid.ToTile(p));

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
            Assert.AreEqual(Inv1.Group.Home, Inv1.GroupOf((int)BKind.Turret));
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

        // 4 crafting only at the scrap pile; a hand recipe anywhere
        [Test]
        public void Inv1_Bench_CraftOnlyAtThePile_HandRecipesAnywhere()
        {
            Q(); On();
            var pick = Row("pick"); Assert.IsNotNull(pick); Give(OreType.Scrap, 3);
            Far();
            Assert.AreEqual(Inv1.AtPile, Inv1.BenchWhy(pick, en)); Assert.AreEqual(0, Craft.CountCanMake(pick, 5), "greyed away from the pile");
            Assert.IsFalse(Craft.Add(pick)); Assert.AreEqual(Inv1.AtPile, Craft.Denied); Assert.AreEqual(3, en.CountOf(OreType.Scrap), "nothing taken");
            Assert.IsNull(Inv1.BenchWhy(new Craft.Recipe { id = "campfire", name = "Campfire" }, en), "campfire: by hand anywhere (inv1_items.csv)");
            en.transform.position = Ring1.ScrapPos + new Vector3(3f, 0f, 0f);
            Assert.IsNull(Inv1.BenchWhy(pick, en)); Assert.IsTrue(Craft.Add(pick), "at the pile");
        }

        // 5 chests near the pile feed crafting; a big machine lands in the home stock; a far chest does not count
        [Test]
        public void Inv1_ChestsByThePile_FeedCrafting_BigMachineToHomeStock()
        {
            Q(); On();
            var sm = Row("smelter_r1"); Assert.IsNotNull(sm); Ring1Make.Held.Add(OreType.Scrap);
            var far = ChestAt(Ring1.ScrapPos + new Vector3(12f, 0f, 0f)); for (int i = 0; i < 10; i++) far.items.Add(OreType.Iron);
            Give(OreType.Scrap, 6);
            Assert.IsFalse(Craft.Add(sm), "10 iron only in a far chest");
            var c = ChestAt(Ring1.ScrapPos + new Vector3(-2f, 0f, 2f)); Assert.LessOrEqual(Vector3.Distance(c.Centre, Ring1.ScrapPos), Inv1.ChestM + 0.01f);
            for (int i = 0; i < 10; i++) c.items.Add(OreType.Iron);
            Assert.AreEqual(1, Craft.CountCanMake(sm, 5), "sack scrap + chest iron");
            Assert.IsTrue(Craft.Add(sm)); Assert.AreEqual(0, c.CountOf(OreType.Iron), "the chest paid"); Assert.AreEqual(0, en.CountOf(OreType.Scrap));
            Assert.AreEqual(10, far.CountOf(OreType.Iron), "the far chest untouched");
            Craft.Tick(99f); Assert.AreEqual(1, GameState.Stock[(int)BKind.Smelter], "home stock"); Assert.AreEqual(0, Inv1.SlotsUsed(en));
            Knobs.Set("ring1_build_circle", 1);
            Assert.AreEqual(Inv1.HomeOnly, Inv1.PlaceWhy(BKind.Smelter, Grid.ToTile(BuildCircle.BaseAt) + new Vector2Int(80, 0)), "not out in the field");
            Assert.IsNull(Inv1.PlaceWhy(BKind.Smelter, Grid.ToTile(BuildCircle.BaseAt) + new Vector2Int(3, 3)), "in the home circle");
            Assert.IsNull(Inv1.PlaceWhy(BKind.Drill, Grid.ToTile(BuildCircle.BaseAt) + new Vector2Int(80, 0)), "a drill is small: anywhere");
        }

        // 6 no room for what a craft makes: refused, every input goes back where it was
        [Test]
        public void Inv1_NoRoomForTheOutput_Refused_InputsBack()
        {
            Q(); On();
            var mast = Row("field_mast"); Assert.IsNotNull(mast); Ring1Make.Held.Add(OreType.IronBar);
            Give(OreType.Iron, 20);
            var c = ChestAt(Ring1.ScrapPos + new Vector3(2f, 0f, 0f)); for (int i = 0; i < 5; i++) c.items.Add(OreType.IronBar);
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
            foreach (var id in new[] { "pick", "sledge", "field_burner", "field_mast", "drill_r1", "belt_r1", "heater_ii", "smelter_r1" })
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
            StringAssert.Contains("scrap pile", Ring1Belt.NoPay(en, 0));
            Ring1Make.Held.Add(OreType.IronBar); Give(OreType.IronBar, 1);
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
        }

        // 10 picking a building up needs a slot (a big machine does not); clips need room and the pile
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
            Far(); Assert.AreEqual(Inv1.AtPile, Inv1.ClipWhy(en));
            Knobs.Set("ring1_inv_slots", 0); Assert.IsNull(Inv1.ClipWhy(en)); Assert.IsNull(Inv1.PickUpWhy(m, en));
        }
    }
}
