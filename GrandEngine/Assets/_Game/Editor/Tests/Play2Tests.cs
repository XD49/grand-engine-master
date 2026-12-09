using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // PLAY-2 (director's 12-09 play): burner / mast placed like buildings, factory machines home only, slow walk + stamina.
    public class Play2Tests
    {
        Engineer en; int chests, belts, smelters;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldMast.Reset(); FieldBurner.Reset(); Ring1Pace.Reset();
            chests = GameState.Stock[(int)BKind.Chest]; belts = GameState.Stock[(int)BKind.Belt]; smelters = GameState.Stock[(int)BKind.Smelter];
            GameState.Stock[(int)BKind.Chest] = 10; GameState.Stock[(int)BKind.Belt] = 20; GameState.Stock[(int)BKind.Smelter] = 5;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Grid.Clear(); FieldMast.Reset(); FieldBurner.Reset(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Ring1Pace.Reset();
            GameState.Stock[(int)BKind.Chest] = chests; GameState.Stock[(int)BKind.Belt] = belts; GameState.Stock[(int)BKind.Smelter] = smelters;
            Ring1.OnForTest = -1; FreshStatics.End();
        }
        static Vector2Int BaseTile => Grid.ToTile(BuildCircle.BaseAt);
        void Stand(Vector2Int t) { if (!en) { en = Engineer.Make(Grid.ToWorld(t)); Engineer.I = en; } en.transform.position = Grid.ToWorld(t + new Vector2Int(-2, 0)); }
        CmdResult SetDownAt(OreType o, Vector2Int t) { Stand(t); return Cmds.Apply(new Cmd { kind = CmdKind.SetDown, tile = t, a = (int)o }); }
        bool Place(BKind k, Vector2Int t) { Stand(t); var r = Cmds.Apply(new Cmd { kind = CmdKind.Place, tile = t, bkind = k }); return r.Ok && Grid.At(t) != null && Grid.At(t).kind == k; }

        // ---- item 1 ----
        [Test]
        public void Item1_Sleep_HealsToFull_AndTellsTheView()
        {
            Ring1Save.PathForTest = System.IO.Path.Combine(Application.temporaryCachePath, "ring1_save_play2.json");
            try
            {
                if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest);
                en = Engineer.Make(Ring1.BunkPos + new Vector3(0.8f, 0f, 0f)); Engineer.I = en;
                var ps = Players.Get(0); ps.hp = 20f; int fired = 0; System.Action f = () => fired++;
                Ring1Save.Slept += f;
                try { Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Sleep }).Ok, "slept"); } finally { Ring1Save.Slept -= f; }
                Assert.AreEqual(Fight.DiverHp, ps.hp, 1e-3f, "sleep heals to full (Lead call)");
                Assert.AreEqual(1, fired, "the fade and the line are told");
                Knobs.Set("ring1_sleep_fx", 0); ps.hp = 20f;
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Sleep }).Ok); Assert.AreEqual(20f, ps.hp, 1e-3f, "knob 0: the silent save");
            }
            finally { if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest); Ring1Save.PathForTest = null; }
        }

        // ---- item 2 ----
        [Test]
        public void Item2_BurnerAndMast_GoDownThroughTheBuilder_FromThePockets()
        {
            var at = BaseTile + new Vector2Int(0, -80); // the field, outside every circle
            Stand(at); en.Add(OreType.FieldBurner); en.Add(OreType.FieldMast);
            Assert.AreEqual(OreType.FieldBurner, SetDown.Of(Item.Of(OreType.FieldBurner)), "a burner in hand is a pocket building");
            Assert.AreEqual(OreType.FieldMast, SetDown.Of(Item.Of(OreType.FieldMast)));
            Assert.IsNull(SetDown.Of(Item.Of(OreType.Coal)), "coal is not");
            Assert.IsTrue(SetDownAt(OreType.FieldBurner, at).Ok, "goes down out here (no circle needed)");
            Assert.IsTrue(Grid.At(at) is FieldBurner); Assert.AreEqual(0, en.CountOf(OreType.FieldBurner), "taken from the pockets");
            var r = SetDownAt(OreType.FieldBurner, at + Vector2Int.right);
            Assert.IsFalse(r.Ok, "none left"); StringAssert.StartsWith("No field burner left", r.why);
            Assert.AreEqual("Tile is taken", SetDownAt(OreType.FieldMast, at).why, "the same refusal lines as buildings");
            Assert.AreEqual(Tune.TooFar, SetDown.Check(OreType.FieldMast, at + new Vector2Int(30, 0), en.transform.position, en));
            Assert.IsTrue(SetDownAt(OreType.FieldMast, at + new Vector2Int(3, 0)).Ok); Assert.AreEqual(1, FieldMast.All.Count);
        }

        [Test]
        public void Item2_N_OnlySwitchesABurner_WhileTheKnobIsOn()
        {
            var at = BaseTile + new Vector2Int(0, -80); Stand(at); en.Add(OreType.FieldBurner); en.Add(OreType.FieldMast);
            Assert.IsNull(FieldBurner.Press(en, at), "N does not set a burner down");
            Assert.IsNull(FieldMast.Press(en, at), "nor a mast");
            Assert.AreEqual(1, en.CountOf(OreType.FieldBurner));
            SetDownAt(OreType.FieldBurner, at); var b = (FieldBurner)Grid.At(at);
            en.transform.position = b.Centre + Vector3.right; bool was = b.on;
            Assert.AreSame(b, FieldBurner.Press(en, at + Vector2Int.up * 3), "next to one, N switches it");
            Assert.AreNotEqual(was, b.on);
            Knobs.Set("ring1_place_as_building", 0);
            Assert.IsNull(SetDown.Of(Item.Of(OreType.FieldMast)), "knob 0: not a pocket building");
            en.transform.position = Grid.ToWorld(at + new Vector2Int(0, -20));
            Assert.IsNotNull(FieldMast.Press(en, at + new Vector2Int(0, -18)), "knob 0: N sets the mast down as before");
        }

        // ---- item 3 ----
        [Test]
        public void Item3_InAMastsCircle_OnlyDrillsAndBelts_FactoryMachinesHomeOnly()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            var at = BaseTile + new Vector2Int(0, -80);
            Stand(at); en.Add(OreType.FieldMast); Assert.IsTrue(SetDownAt(OreType.FieldMast, at).Ok);
            var t = at + new Vector2Int(4, 0);
            Assert.IsFalse(Place(BKind.Chest, t), "a chest in the field: refused");
            Assert.AreEqual(FieldRule.HomeOnly, Builder.Check(BKind.Chest, t, null, en.transform.position, 0, null), "with its line");
            Assert.AreEqual(FieldRule.HomeOnly, Builder.Check(BKind.Smelter, t, null, en.transform.position, 0, null), "a smelter too");
            Assert.IsTrue(Place(BKind.Belt, t), "a belt: yes");
            Assert.IsTrue(FieldRule.FieldKind(BKind.Drill) && FieldRule.FieldKind(BKind.BigDrill), "drills: yes");
            Assert.AreEqual(10, GameState.Stock[(int)BKind.Chest], "nothing spent on the refusal");
            var home = BaseTile + new Vector2Int(5, 3);
            Assert.IsTrue(Place(BKind.Chest, home), "at home: yes");
            Knobs.Set("ring1_field_build_only", 0);
            Assert.IsTrue(Place(BKind.Chest, t + Vector2Int.up), "knob 0: any circle");
        }

        // ---- item 4 ----
        [Test]
        public void Item4_SlowWalk_ShiftRunsOnStamina_LockedAtZeroUntil25()
        {
            Assert.AreEqual(2.7f, Ring1Pace.Walk, 1e-3f, "walk 4.5 x 0.6");
            Assert.AreEqual(4.5f, Ring1Pace.Run, 1e-3f, "run = the old walk");
            Assert.AreEqual(0.75f, Ring1Pace.EnemyMult, 1e-4f);
            const float dt = 0.02f;
            Assert.AreEqual(4.5f, Ring1Pace.Step(true, false, dt), 1e-3f, "Shift: run");
            float t = dt; while (!Ring1Pace.Spent && t < 30f) { Ring1Pace.Step(true, false, dt); t += dt; }
            Assert.AreEqual(100f / 12f, t, 0.1f, "100 stamina at 12 a second");
            Assert.AreEqual(2.7f, Ring1Pace.Step(true, false, dt), 1e-3f, "spent: Shift walks");
            float s0 = Ring1Pace.Stamina; for (int i = 0; i < 50; i++) Ring1Pace.Step(false, false, dt); // 1 s
            Assert.AreEqual(s0, Ring1Pace.Stamina, 1e-3f, "nothing back for 1.5 s");
            for (int i = 0; i < 50; i++) Ring1Pace.Step(false, false, dt); // to 2 s: 0.5 s of regen
            Assert.AreEqual(4f, Ring1Pace.Stamina, 0.2f, "then 8 a second");
            Assert.IsTrue(Ring1Pace.Spent, "still locked under 25");
            while (Ring1Pace.Stamina < 25f) Ring1Pace.Step(false, false, dt);
            Assert.AreEqual(4.5f, Ring1Pace.Step(true, false, dt), 1e-3f, "back to 25: runs again");
        }

        [Test]
        public void Item4_StaminaComesBackAtHalfRateInTheCold_AndTheKnobTurnsItAllOff()
        {
            Ring1Pace.Stamina = 50f; for (int i = 0; i < 100; i++) Ring1Pace.Step(false, true, 0.02f); // 2 s cold, no run before it: 2 s of regen at 4
            Assert.AreEqual(58f, Ring1Pace.Stamina, 0.2f, "half rate out of the warm");
            Knobs.Set("ring1_pace_v2", 0);
            Assert.AreEqual(4.5f, Ring1Pace.Walk, 1e-3f); Assert.AreEqual(6f, Ring1Pace.Run, 1e-3f); Assert.AreEqual(1f, Ring1Pace.EnemyMult);
        }
    }
}
