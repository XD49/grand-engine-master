using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SLED-1 (Coder 4, director 12-09): the sledge window behind ring1_sled_window (ships 0). Capacity as slots, Shift (the stack)
    // and Ctrl (every one of that kind) moves in each pairing (sack, chest, smelter <-> sledge), the panel with range and hook.
    public class Sled1Tests
    {
        Engineer en; int[] stock0;
        static void Q() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

        [SetUp] public void Up()
        {
            Q();
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1; Knobs.Set("ring1_stacks_v2", 0f); /* PLAY3: these check the INV-1 sizes (2) */ Ring1Take.AutoForTest = 0; Inv1.Reload();
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Hopper.I = null; Hud.Open = null; Hud.SledOpen = null;
            stock0 = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length);
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en; en.DropAll();
            SledWin.OnForTest = 1;
        }
        [TearDown] public void Down()
        {
            Q();
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hud.Open = null; Hud.SledOpen = null;
            foreach (var c in Chest.All.ToArray()) Grid.Remove(c);
            Chest.All.Clear(); Grid.Clear();
            System.Array.Copy(stock0, GameState.Stock, stock0.Length);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Hopper.I = null; Knobs.Reload(); Inv1.Reload();
            SledWin.OnForTest = -1; FreshStatics.End();
        }

        Sledge.Sled Park(float dx) { var s = new Sledge.Sled { pos = en.transform.position + new Vector3(dx, 0f, 0f) }; s.pos.y = 0f; Sledge.All.Add(s); return s; }
        void Give(OreType t, int n) { for (int i = 0; i < n; i++) en.Add(t); }
        static void Load(Sledge.Sled s, OreType t, int n) { for (int i = 0; i < n; i++) s.load.Add(t); }
        static CmdResult Move(SledWin.Dest d, Sledge.Sled s, int b, OreType t, int n, int zone = -1) =>
            Cmds.Apply(new Cmd { kind = CmdKind.SledMove, id = b, a = (int)t, b = n, dir = (int)d, tile = new Vector2Int(Sledge.All.IndexOf(s), zone) });
        Vector2Int Beside => Grid.ToTile(en.transform.position) + new Vector2Int(1, 0);

        [Test]
        public void ShipsOff_NothingChanges()
        {
            Q(); SledWin.OnForTest = -1; Knobs.Reload();
            Assert.IsFalse(SledWin.On, "ring1_sled_window ships 0");
            var s = Park(1.5f); Give(OreType.Iron, 2);
            Assert.IsNull(SledWin.For(en), "no sledge goes with the windows");
            Assert.IsFalse(Move(SledWin.Dest.FromSack, s, 0, OreType.Iron, 2).Ok, "the move is refused");
            Assert.AreEqual(0, s.load.Count);
            Hud.Open = Chest.Make(Beside); Assert.IsNull(Hud.SledPanel, "no panel under the chest");
            Knobs.Set("ring1_sled_window", 1f); Assert.IsTrue(SledWin.On, "1 = the window");
        }

        [Test]
        public void Capacity_AsSlots_Inv1OnAndOff()
        {
            Q();
            var s = Park(1.5f);
            Load(s, OreType.Iron, 3);
            Assert.AreEqual(Sledge.Cap, 60); Assert.AreEqual("3 / 60", SledWin.CountText(s), "without INV-1 the sledge counts ore");
            Assert.AreEqual(1, SledWin.SlotsUsed(s), "3 ore = one stack (50 a stack)");
            Knobs.Set("ring1_inv_slots", 10); Inv1.Reload();
            Assert.AreEqual(20, SledWin.SlotsMax, "INV-1: inv1_sledge_slots");
            Assert.AreEqual(2, SledWin.SlotsUsed(s), "3 ore = 2 slots of 2, like the sack");
            Assert.AreEqual(2, SledWin.Stacks(s).Count); Assert.AreEqual(2, SledWin.Stacks(s)[0].n); Assert.AreEqual(1, SledWin.Stacks(s)[1].n);
            Assert.AreEqual("2 / 20", SledWin.CountText(s));
            Load(s, OreType.Iron, 37); // 40 ore = 20 slots: full
            Assert.IsFalse(Sledge.HasRoom(s, OreType.Iron), "full");
            Give(OreType.Iron, 1);
            var r = Move(SledWin.Dest.FromSack, s, 0, OreType.Iron, 1);
            Assert.IsFalse(r.Ok); Assert.AreEqual("Sledge full", r.why);
        }

        [Test]
        public void SackAndSledge_ShiftMovesTheStack_CtrlMovesAll()
        {
            Q(); Knobs.Set("ring1_inv_slots", 10); Inv1.Reload();
            var s = Park(1.5f); Give(OreType.Iron, 6);
            int stack = SledWin.StackOf(OreType.Iron); Assert.AreEqual(2, stack);
            Assert.IsTrue(Move(SledWin.Dest.FromSack, s, 0, OreType.Iron, stack).Ok, "Shift: one stack onto the sledge");
            Assert.AreEqual(2, s.load.Count); Assert.AreEqual(4, en.CountOf(OreType.Iron));
            Assert.IsTrue(Move(SledWin.Dest.FromSack, s, 0, OreType.Iron, 9999).Ok, "Ctrl: all of that kind");
            Assert.AreEqual(6, s.load.Count); Assert.AreEqual(0, en.CountOf(OreType.Iron));
            Assert.IsTrue(Move(SledWin.Dest.ToSack, s, 0, OreType.Iron, stack).Ok, "Shift on the sledge: one stack back");
            Assert.AreEqual(2, en.CountOf(OreType.Iron)); Assert.AreEqual(4, s.load.Count);
            Assert.IsTrue(Move(SledWin.Dest.ToSack, s, 0, OreType.Iron, 9999).Ok, "Ctrl: all back");
            Assert.AreEqual(6, en.CountOf(OreType.Iron)); Assert.AreEqual(0, s.load.Count);
            // coal rides too (the window moves anything in the sack); the hopper's tip still takes only ore
            Give(OreType.Coal, 2); Assert.IsTrue(Move(SledWin.Dest.FromSack, s, 0, OreType.Coal, 2).Ok);
            Assert.AreEqual(2, SledWin.Count(s, OreType.Coal));
            // a big machine rides the sledge only
            s.load.Add(Ore.OfKind(BKind.Smelter));
            var r = Move(SledWin.Dest.ToSack, s, 0, Ore.OfKind(BKind.Smelter), 1);
            Assert.IsFalse(r.Ok, "big machines stay on the sledge"); Assert.AreEqual(1, SledWin.Count(s, Ore.OfKind(BKind.Smelter)));
        }

        [Test]
        public void ChestAndSledge_BothWays()
        {
            Q();
            var s = Park(1.5f); var ch = Chest.Make(Beside);
            for (int i = 0; i < 70; i++) ch.Take(OreType.Iron, ch.origin);
            ch.Take(OreType.Copper, ch.origin);
            int stack = SledWin.StackOf(OreType.Iron); Assert.AreEqual(50, stack);
            Assert.IsTrue(Move(SledWin.Dest.FromBuilding, s, ch.id, OreType.Iron, stack).Ok, "Shift on the chest: one stack onto the sledge");
            Assert.AreEqual(50, SledWin.Count(s, OreType.Iron)); Assert.AreEqual(21, ch.items.Count);
            Assert.IsTrue(Move(SledWin.Dest.FromBuilding, s, ch.id, OreType.Iron, 9999).Ok, "Ctrl: the rest, up to the sledge's room");
            Assert.AreEqual(60, s.load.Count, "60 ore: the sledge is full"); Assert.AreEqual(11, ch.items.Count, "what does not fit stays in");
            Assert.IsFalse(Move(SledWin.Dest.FromBuilding, s, ch.id, OreType.Copper, 1).Ok, "full: nothing more");
            Assert.IsTrue(Move(SledWin.Dest.ToBuilding, s, ch.id, OreType.Iron, 9999).Ok, "Ctrl on the sledge: all of it into the chest");
            Assert.AreEqual(0, s.load.Count); Assert.AreEqual(71, ch.items.Count);
            Assert.AreEqual(1, Pack.CountIn(ch.items, OreType.Copper));
            // too far from the chest: refused
            en.transform.position += new Vector3(-30f, 0f, 0f); s.hookedBy = en.id;
            Assert.IsFalse(Move(SledWin.Dest.FromBuilding, s, ch.id, OreType.Iron, 1).Ok, "the chest is out of reach");
        }

        [Test]
        public void SmelterAndSledge_BothWays()
        {
            Q();
            var s = Park(1.5f); var sm = Smelter.Make(Beside, 0);
            sm.outType = OreType.IronBar; sm.outN = 7;
            Assert.IsTrue(Move(SledWin.Dest.FromBuilding, s, sm.id, OreType.IronBar, 9999, 2).Ok, "Ctrl on the output: every bar onto the sledge");
            Assert.AreEqual(7, SledWin.Count(s, OreType.IronBar)); Assert.AreEqual(0, sm.outN);
            Load(s, OreType.Iron, 5);
            Assert.IsTrue(Move(SledWin.Dest.ToBuilding, s, sm.id, OreType.Iron, 5).Ok, "the sledge's ore into the smelter's ore slot");
            Assert.AreEqual(5, sm.oreN); Assert.AreEqual(0, SledWin.Count(s, OreType.Iron));
            var r = Move(SledWin.Dest.ToBuilding, s, sm.id, OreType.IronBar, 1);
            Assert.IsFalse(r.Ok, "a smelter does not take bars"); Assert.AreEqual(7, SledWin.Count(s, OreType.IronBar));
        }

        [Test]
        public void Panel_OpensWithRangeAndHook_ClosesWhenYouWalkOff()
        {
            Q();
            var s = Park(5f);
            Assert.IsNull(SledWin.For(en), "parked 5 m away: out of ring1_sled_window_m (3)");
            s.pos = en.transform.position + new Vector3(2f, 0f, 0f); s.pos.y = 0f;
            Assert.AreSame(s, SledWin.For(en), "parked 2 m away: it comes with the windows");
            Hud.Open = Chest.Make(Beside);
            Assert.AreSame(s, Hud.SledPanel, "a chest window opens the sledge panel under it");
            Hud.Open = Smelter.Make(Beside + new Vector2Int(0, 3), 0);
            Assert.AreSame(s, Hud.SledPanel, "and a smelter window");
            Hud.Open = Inserter.Make(Beside + new Vector2Int(0, -3), 0);
            Assert.IsNull(Hud.SledPanel, "not an inserter's settings (no slots)");
            Hud.Open = null;
            s.pos = en.transform.position + new Vector3(20f, 0f, 0f); s.pos.y = 0f;
            Assert.IsNull(SledWin.For(en), "far away");
            s.hookedBy = en.id;
            Assert.AreSame(s, SledWin.For(en), "hooked: it is always with you");
            Assert.AreSame(s, SledWin.Faced(en), "E opens the one you pull");
            s.hookedBy = -1; s.pos = en.transform.position + new Vector3(1.5f, 0f, 0f); s.pos.y = 0f;
            Hud.OpenSled(s);
            Assert.AreSame(s, Hud.SledOpen); Assert.IsTrue(Hud.WindowOpen, "the sledge window is a window");
            Hud.SledRules(); Assert.AreSame(s, Hud.SledOpen, "in range: stays open");
            en.transform.position += new Vector3(-10f, 0f, 0f);
            Hud.SledRules(); Assert.IsNull(Hud.SledOpen, "walked off: it closes");
            Hud.OpenSled(s); Hud.OpenWindow(Chest.All[0]); Assert.IsNull(Hud.SledOpen, "a building window takes over");
        }

        [Test]
        public void TheEQuickPathStays()
        {
            Q();
            var s = Park(1.5f); Give(OreType.Iron, 2);
            Assert.AreEqual(Ring1Take.What.Sledge, Ring1Take.Offer(en), "carrying ore by the sledge: E loads it (TUNE-1 quick path)");
            Ring1Take.Ask(en, Ring1Take.What.Sledge);
            Sledge.Step(en, 5f);
            Assert.AreEqual(2, s.load.Count, "the quick path still loads");
        }
    }
}
