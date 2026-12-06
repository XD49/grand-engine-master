using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-1 "Smelters in a row": the Engine no longer smelts (knob engine_smelter_on 0); stone smelters do,
    // Factorio's stone furnace: 5 stone by hand, coal-fired, 3.2 s a bar. FreshStatics puts the knob at 1 for the old tests,
    // so every test here says which side it runs on.
    public class StoneSmelterTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); }
        [TearDown] public void Down() { Grid.Clear(); EngineCore.SmelterOnForTest = 1; Tech.Reset(); FreshStatics.End(); }

        static Smelter New() { var s = new Smelter { origin = new Vector2Int(0, -70), kind = BKind.Smelter }; Grid.Register(s); return s; }
        static Vector2Int Back(Smelter s) => s.origin + Vector2Int.down; // not the front (dir 0 faces up)
        static void Tick(Smelter s, float seconds) { int n = Mathf.RoundToInt(seconds / Sim.Dt); for (int i = 0; i < n; i++) s.Tick(Sim.Dt); }

        [Test]
        public void Recipe_IsFiveStone_HalfASecond_ByHand()
        {
            var r = Craft.For(BKind.Smelter);
            Assert.IsNotNull(r, "the stone smelter has a hand recipe");
            Assert.AreEqual(0.5f, r.time, 1e-4f);
            Assert.AreEqual(5, r.ins.Length);
            foreach (var t in r.ins) Assert.AreEqual(OreType.Stone, t);
        }

        [Test]
        public void Smelter_NeedsCoal_AndMakesOneBarIn3_2s()
        {
            var s = New();
            s.Take(OreType.Iron, Back(s)); s.Take(OreType.Iron, Back(s));
            Tick(s, 5f);
            Assert.AreEqual(0, s.outN, "no coal, no bar");
            Assert.IsFalse(s.Running);
            Assert.IsTrue(s.CanTake(OreType.Coal, Back(s)), "coal goes to the fuel slot");
            s.Take(OreType.Coal, Back(s));
            Assert.AreEqual(1, s.fuelN);
            Tick(s, 3.1f);
            Assert.AreEqual(0, s.outN, "3.1 s: not yet");
            Assert.AreEqual(0, s.fuelN, "the coal is burning");
            Tick(s, 0.15f);
            Assert.AreEqual(1, s.outN, "3.25 s: one bar");
            Assert.AreEqual(OreType.IronBar, s.outType);
            Tick(s, 3.2f);
            Assert.AreEqual(2, s.outN, "the same coal smelts on");
        }

        [Test]
        public void Smelter_Products_IronCopperStone()
        {
            Assert.AreEqual(OreType.IronBar, Smelter.Product(OreType.Iron));
            Assert.AreEqual(OreType.CopperBar, Smelter.Product(OreType.Copper));
            Assert.AreEqual(OreType.Brick, Smelter.Product(OreType.Stone));
            var s = New();
            s.Take(OreType.Coal, Back(s)); s.Take(OreType.Stone, Back(s));
            Assert.AreEqual(OreType.Brick, s.Making, "the world icon shows what it makes");
            Tick(s, 3.3f);
            Assert.AreEqual(OreType.Brick, s.outType);
            Assert.IsNull(s.Making, "idle: no icon");
        }

        [Test]
        public void Smelter_OneOreAtATime_AutoFeedTopsUpTwo_HandTakesAStack()
        {
            var s = New();
            s.Take(OreType.Iron, Back(s));
            Assert.IsFalse(s.CanTake(OreType.Copper, Back(s)), "one ore kind in the slot");
            Assert.IsFalse(s.CanTake(OreType.Iron, s.Front), "never from the front");
            s.Take(OreType.Iron, Back(s));
            Assert.IsFalse(s.CanTake(OreType.Iron, Back(s)), "inserters stop at smelter_auto_ore (2)");
            Assert.IsTrue(s.Accepts(OreType.Iron, false), "by hand the slot takes more");
            Assert.IsFalse(s.CanTake(OreType.Gear, Back(s)), "a part is not smelted");
            Assert.IsTrue(s.TakeOne(0, out var o)); Assert.AreEqual(OreType.Iron, o);
            Assert.AreEqual(OreType.Iron, s.PeekSlot(0));
            Assert.IsNull(s.PeekSlot(2), "nothing made yet");
        }

        [Test]
        public void Stone_IsItsOwnResource_StackedBy50()
        {
            CollectionAssert.Contains(Ore.All, OreType.Stone);
            CollectionAssert.Contains(Ore.All, OreType.Brick);
            Assert.IsFalse(Ore.Raw(OreType.Stone), "not an Engine ore");
            Assert.IsFalse(Ore.Processed(OreType.Stone));
            Assert.IsFalse(Ore.Part(OreType.Stone));
            Assert.IsTrue(Ore.Processed(OreType.Brick));
            Assert.AreEqual(OreType.Brick, Ore.Process(OreType.Stone));
            Assert.AreEqual(50, Item.StackSize(Item.Of(OreType.Stone)));
            Assert.IsTrue(Item.IsOre(Item.Of(OreType.Brick)), "carried like any item");
        }

        [Test]
        public void KnobAt0_EngineLoopIsOff_MiningOpen_SmelterUnlocked_RingRuleOff()
        {
            EngineCore.SmelterOnForTest = 0;
            Assert.IsFalse(EngineCore.SmelterOn);
            Assert.IsTrue(Tutorial.CanMine, "hand mining from the first second");
            Tech.Reset();
            Assert.IsTrue(Tech.Unlocked[(int)BKind.Smelter], "stone smelters from the start");
            var s = New();
            Assert.AreEqual(1f, Power.At(s), 1e-4f, "no Engine power tie");
            Assert.IsFalse(Builder.TooCold(BKind.Drill, new Vector2Int(400, 400), null), "the ring rule is off");
        }

        [Test]
        public void KnobAt0_NoEngineZoneRules_AroundTheEngine()
        {
            EngineCore.SmelterOnForTest = 0;
            int T = Layout.T;
            for (int s = 0; s < 4; s++)
                for (int row = 0; row < 8; row++)
                    for (int a = -T - 2; a <= T + 2; a++)
                    {
                        var d = Grid.Dirs[s]; var side = new Vector2Int(-d.y, d.x);
                        var t = d * (T + row) + side * a; // the stair feet, the centre bay, the footing and the sill rows
                        Assert.IsNull(Layout.ZoneSays(BKind.Smelter, t), "no Engine-face zone at " + t);
                        Assert.IsNull(Gasket.BuildSays(BKind.Smelter, t), "no footing or sill rule at " + t);
                    }
        }

        [Test]
        public void KnobAt0_IntegrityZero_IsNotDark()
        {
            float was = GameState.Integrity;
            try
            {
                EngineCore.SmelterOnForTest = 0;
                GameState.Integrity = 0f;
                Assert.IsFalse(Power.Dark, "nothing can mend it at knob 0, so it never goes dark");
                Assert.AreEqual(1f, Power.At(New()), 1e-4f, "the smelter runs");
                EngineCore.SmelterOnForTest = 1;
                Assert.IsTrue(Power.Dark, "knob 1: the old rule");
            }
            finally { GameState.Integrity = was; }
        }

        [Test]
        public void KnobAt1_OldLoop_SmelterNotFree()
        {
            EngineCore.SmelterOnForTest = 1;
            Assert.IsTrue(EngineCore.SmelterOn);
            Tech.Reset();
            Assert.IsFalse(Tech.Unlocked[(int)BKind.Smelter], "the old loop: no smelter from the start");
        }

        [Test]
        public void KnobAt0_TheEngineTakesNoOre_AndRefusesItsCommands()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make builds its look too (edit-mode material warnings)
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Cmds.Reset();
            var e = EngineCore.Make();
            try
            {
                EngineCore.SmelterOnForTest = 1;
                Assert.IsTrue(e.HandAccepts(OreType.Iron, true), "knob 1: the trays take ore");
                EngineCore.SmelterOnForTest = 0;
                Assert.IsFalse(e.HandAccepts(OreType.Iron, true), "knob 0: no trays in play");
                Assert.IsFalse(e.HandAccepts(OreType.Coal, true));
                var r = Cmds.Apply(new Cmd { kind = CmdKind.Ignite });
                Assert.IsFalse(r.Ok, "no ignite");
                Assert.AreEqual("the Engine does not smelt", r.why);
            }
            finally { if (EngineCore.I) Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; Cmds.Reset(); }
        }
    }
}
