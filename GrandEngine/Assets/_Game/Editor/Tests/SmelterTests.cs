using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // DEL-1 review (Lead, 7 Dec): what is left of the smelter tests after the old Engine loop went.
    // - Live code with the Engine only as a fixture: chest take + pack cap, chest reach, the CraftClip command.
    // - The rev sim (kept for M2) driven directly: Sim.Step no longer ticks the Engine, so Run ticks EngineCore.SimTick itself.
    // - SiphonOre (Coder 2's Raider still takes ore from the Engine).
    public class SmelterTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() => FreshStatics.End();
        readonly List<GameObject> objs = new List<GameObject>();
        readonly Dictionary<string, float> saved = new Dictionary<string, float>();
        void Set(string k, float v) { if (!saved.ContainsKey(k)) saved[k] = Knobs.Get(k, -12345f); Knobs.Set(k, v); }

        EngineCore Engine()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make builds its look too (edit-mode material warnings)
            Set("ignite_min_load", 0);
            GameState.Integrity = Tune.IntegrityMax; // a run or an earlier test can leave it cracked low (a melt at 10 goes dark)
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Grid.Clear(); Cmds.Reset();
            var e = EngineCore.Make();
            var enGo = new GameObject("test engineer"); objs.Add(enGo);
            var en = enGo.AddComponent<Engineer>(); Engineer.I = en;
            en.transform.position = new Vector3(0, 0, -200); // far outside any blast
            for (int i = 0; i < 40; i++) e.AddFuel(OreType.Coal);
            for (int i = 0; i < 30; i++) e.AddFuel(OreType.Iron);
            return e;
        }
        void Cleanup()
        {
            foreach (var kv in saved) { if (kv.Value == -12345f) Knobs.Reload(); else Knobs.Set(kv.Key, kv.Value); }
            saved.Clear();
            Power.Reset(); // a melt leaves a blackout in the statics (FreshStatics doesn't reset Power)
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear();
        }
        // DEL-1: Sim.Step no longer ticks the Engine; the rev sim is driven here until M2 puts SimTick back in Sim.Step
        static void Run(float seconds) { int n = Mathf.CeilToInt(seconds / Sim.Dt); for (int i = 0; i < n; i++) EngineCore.I.SimTick(Sim.Dt); }
        // a shift of the given grade, run until its spool lands
        static void Shift(EngineCore e, int grade) { Assert.IsTrue(e.ApplyShift(grade), "the shift is taken"); Run(Tune.SpoolTime + 0.1f); }

        // Lead review fixes 2 + 6: a mixed take is capped by the command player's pack, counting every ore it has taken
        [Test]
        public void PackCap_MixedTake()
        {
            try
            {
                Engine();
                var en = Engineer.I;
                Set("pack_cap", 0); int used = Pack.SlotsUsed(en, null);
                Set("pack_cap", used + 1); // one free slot
                var ch = Chest.Make(new Vector2Int(30, 30));
                for (int i = 0; i < 3; i++) { ch.Take(OreType.Iron, ch.origin); ch.Take(OreType.Copper, ch.origin); }
                en.transform.position = ch.Centre + new Vector3(2f, 0f, 0f); // review item 7: the host checks reach, so stand at the chest
                var r = Cmds.Apply(new Cmd { kind = CmdKind.Take, id = ch.id, a = -1, b = 10, dir = (int)Via.Window });
                Assert.IsTrue(r.Ok, "something is taken");
                Assert.LessOrEqual(Pack.SlotsUsed(en, null), used + 1, "no more than the one free slot is filled");
            }
            finally { Grid.Clear(); Cleanup(); }
        }

        // c4-d3 review item 7: a window put (or take) from out of reach is refused by the host, the same as a hand put
        [Test]
        public void Put_NeedsReach()
        {
            try
            {
                Engine();
                var en = Engineer.I; Set("pack_cap", 0);
                var ch = Chest.Make(new Vector2Int(30, 30));
                en.Add(OreType.Iron); en.Add(OreType.Iron);
                en.transform.position = ch.Centre + new Vector3(30f, 0f, 0f);
                var far = Cmds.Apply(new Cmd { kind = CmdKind.Put, id = ch.id, a = (int)OreType.Iron, b = 1, dir = (int)Via.Window });
                Assert.IsFalse(far.Ok, "30 m away: refused");
                Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Take, id = ch.id, a = -1, b = 1, dir = (int)Via.Window }).Ok, "take from 30 m: refused");
                en.transform.position = ch.Centre + new Vector3(2f, 0f, 0f);
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Put, id = ch.id, a = (int)OreType.Iron, b = 1, dir = (int)Via.Window }).Ok, "2 m away: it goes in");
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Put, id = ch.id, a = (int)OreType.Iron, b = 1, dir = (int)Via.Hand }).Ok, "a hand put in reach: it goes in");
            }
            finally { Grid.Clear(); Cleanup(); }
        }

        // Lead review fix 3: the MAKE > FIGHT clip tile is a command; it queues as many clips as the bars allow
        [Test]
        public void CraftClip_Command()
        {
            try
            {
                Engine();
                Set("pack_cap", 0); // C2-B: a clip is 4 iron bars from recipes.csv
                var en = Engineer.I;
                for (int i = 0; i < 12; i++) en.Add(OreType.IronBar);
                int q = Fight.ClipQueue;
                Tech.Done.Add("firstguns"); // C1-5 review: the clip opens with First guns
                var r = Cmds.Apply(new Cmd { kind = CmdKind.CraftClip, b = 5 });
                Assert.IsTrue(r.Ok);
                Assert.AreEqual(3, r.n, "twelve bars, three clips");
                Assert.AreEqual(q + 3, Fight.ClipQueue);
                Assert.AreEqual(0, en.CountOf(OreType.IronBar));
                Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.CraftClip, b = 1 }).Ok, "no bars: refused");
            }
            finally { Tech.Done.Remove("firstguns"); Cleanup(); }
        }

        [Test]
        public void Ladder_PctAndTimer()
        {
            try
            {
                var e = Engine();
                Assert.AreEqual(80f, e.RedStart, 0.01f, "red start 80 (spec heat scale)");
                Assert.AreEqual(0f, e.LadderPct(49f), "under half charge: a cold ship, no bonus");
                Assert.AreEqual(0.75f, e.LadderPct(60f), 0.001f, "safe ship 75% (rev 5)");
                Assert.AreEqual(0.8f, e.LadderPct(80f), 0.001f, "red entry 80%");
                Assert.AreEqual(0.85f, e.LadderPct(90f), 0.001f, "85% at 90");
                Assert.AreEqual(0.91f, e.LadderPct(95f), 0.001f, "91% at 95");
                Assert.AreEqual(0.92f, e.LadderPct(96f), 0.001f, "back-loaded to the wall");
                Assert.AreEqual(1f, e.LadderPct(100f), 0.001f, "100% at the wall (the optimum)");
                Assert.AreEqual(1f, e.LadderPct(110f), 0.001f, "capped at 100%");
                Assert.AreEqual(150f * 0.8f, e.LadderTimer(70f), 0.01f, "safe timer 150 x k");
                Assert.AreEqual(150f, e.LadderTimer(80f), 0.01f);
                Assert.AreEqual(187.5f, e.LadderTimer(90f), 0.1f, "x1.25 at 90");
                Assert.AreEqual(232.5f, e.LadderTimer(95f), 0.1f, "x1.55 at 95");
                Assert.AreEqual(300f, e.LadderTimer(100f), 0.1f, "x2 at the wall");
                Assert.AreEqual(300f, e.LadderTimer(120f), 0.1f, "past the wall heat alone pays no more time (shifts do)");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void Melt_LosesLoad_CoolsRevs_StageRunsOn()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                float integ = GameState.Integrity;
                int guard = 0;
                Shift(e, 3); Assert.AreEqual(30f, e.Heat, 0.5f, "a yellow miss loses heat (not under idle)");
                Assert.AreEqual(10f, e.Stress, 0.1f, "a yellow miss costs 10");
                for (int i = 0; i < 4; i++) Shift(e, 2); // perfect to ~89
                // over-revs in the red: ~89 (d 0.45: ~59) then ~91 (d 0.55: ~66) fills the meter
                while (e.SmeltMelts == 0 && guard++ < 12) Shift(e, 3);
                Assert.AreEqual(1, e.SmeltMelts, "it melted");
                Assert.AreEqual(2, guard, "on the 2nd over-rev in the red (no dice)");
                Assert.AreEqual("stress", e.LastMeltCause);
                Assert.AreEqual(0f, e.Stress, "the melt vents the stress");
                Assert.AreEqual(30f, e.Heat, 0.01f, "the load is lost");
                Assert.Less(GameState.Integrity, integ, "the engine cracked");
                Assert.IsTrue(e.Running); Assert.AreEqual(SmeltStage.Base, e.Stage, "the running stage carries on");
                Assert.AreEqual(45f, e.MeltCool, 1f, "45 s (less the rest of the spool it melted on)");
                Assert.IsFalse(e.ApplyShift(1), "no revs while it cools");
                Run(46f);
                Assert.IsTrue(e.ApplyShift(1), "revs again after 45 s");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void Stress_PerfectFree_WallCosts_Bleeds()
        {
            try
            {
                var e = Engine();
                Assert.AreEqual(0f, e.StressFor(2, 95f), "perfect in the red: free");
                Assert.AreEqual(12f, e.StressFor(1, 90f), 0.01f, "clean at d 0.5: 6 -> 18");
                Assert.AreEqual(81.25f, e.StressFor(0, 95f), 0.01f, "a miss at d 0.75");
                Assert.AreEqual(100f, e.StressFor(3, 100f), 0.01f, "a miss at the wall ends it");
                Assert.AreEqual(10f, e.StressFor(3, 60f), 0.01f, "below the red only a miss costs (10)");
                Assert.AreEqual(15f, e.StressFor(2, 105f), 0.01f, "past the wall even perfect: the 1st costs 15");
                Assert.AreEqual(15f, e.StressFor(1, 105f), 0.01f, "clean costs the same: by the shift's number");
                Assert.AreEqual(100f, e.StressFor(0, 105f), 0.01f, "a miss past the wall melts");
                Assert.AreEqual(5f, e.SmeltStep(2, 90f), 0.01f, "fixed red steps");
                Assert.AreEqual(2f, e.SmeltStep(3, 90f), 0.01f, "an over-rev in the red: +2");
                Assert.AreEqual(-5f, e.SmeltStep(0, 60f), 0.01f, "below the red a miss loses heat");
                e.Ignite();
                for (int i = 0; i < 6; i++) Shift(e, 2); // 45 60 75 90 95 100: perfect play reaches the wall
                Assert.AreEqual(0f, e.Stress, "perfect play reaches 100% with zero stress");
                Assert.GreaterOrEqual(e.ShipPctNow, 0.99f);
                Shift(e, 2); Assert.AreEqual(0f, e.Stress, 0.01f, "a perfect shift from the wall itself is still free");
                Shift(e, 2);
                Assert.AreEqual(15f, e.Stress, 0.01f, "the 1st shift past the wall costs 15");
                Assert.AreEqual(1f, e.ShipPctNow, 0.001f, "past the wall: time only, the % stays 100");
                Assert.AreEqual(330f, e.ShipTimerNow, 0.5f, "+0.2 x 150 s for the shift past the wall");
                Assert.AreEqual(20f, e.StressFor(2, e.Heat), 0.01f, "the 2nd costs 20");
                Assert.AreEqual(0, e.SmeltMelts);
                float s = e.Stress;
                Run(30f); Assert.AreEqual(s, e.Stress, 0.01f, "no bleed while in the red");
                e.Ship(); Assert.AreEqual(SmeltStage.Bonus, e.Stage);
                Assert.AreEqual(s, e.Stress, 0.01f, "the stress carries across a ship");
                Run(30f); Assert.AreEqual(s - 10f, e.Stress, 0.1f, "20 a minute bleeds out of the red");
                Assert.AreEqual(0.4f + 0.7f * e.EngineStress, e.Tell, 0.001f, "the tells follow the stress");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void PastWall_CountResets_AtTheWall()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                for (int i = 0; i < 8; i++) Shift(e, 2); // ~110: one shift landed past the wall
                Assert.AreEqual(1, e.WallShifts);
                Run(15f); Assert.LessOrEqual(e.Heat, 100f, "leaked back to the wall");
                Assert.AreEqual(0, e.WallShifts, "back at the wall or under, the count starts again");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void PastWall_TimerCap_HardMelt()
        {
            try
            {
                var e = Engine();
                Set("smelt_wall_stress_1", 5f); Set("smelt_wall_stress_2", 5f); Set("smelt_wall_stress_3", 5f); Set("smelt_wall_stress_4", 5f);
                Set("smelt_timer_cap_h", 108f); Set("smelt_hard_melt_h", 113f);
                e.Ignite();
                for (int i = 0; i < 7; i++) Shift(e, 2); // to ~105, past the wall
                int guard = 0; float tMax = 0f;
                while (e.SmeltMelts == 0 && guard++ < 12) { tMax = Mathf.Max(tMax, e.ShipTimerNow); Shift(e, 2); }
                Assert.AreEqual(1, e.SmeltMelts, "it melted");
                Assert.AreEqual("hard_h", e.LastMeltCause, "at the hard-melt heat, whatever the stress");
                Assert.AreEqual(150f * (2f + 0.2f), tMax, 0.5f, "only the shift from ~105 (under the cap 108) paid time; the one from ~110 did not");
            }
            finally { Cleanup(); }
        }

        // Lead 12-06: Siphons take raw ore off the hopper only: never the chamber's coal, no take-back debt, no fuel change
        [Test]
        public void SiphonOre_TakesOnlyHopperOre_NoDebt()
        {
            try
            {
                var e = Engine(); // the helper loads 40 coal + 30 iron: empty the ore half first, then 5 iron
                for (int i = 0; i < 100 && e.SiphonOre(out _); i++) { }
                Assert.AreEqual(0, e.SiphonOreLeft, "the ore half is empty");
                for (int i = 0; i < 5; i++) e.AddFuel(OreType.Iron);
                int coal = e.Count; float fuel = e.Fuel;
                Assert.AreEqual(5, e.SiphonOreLeft);
                for (int i = 0; i < 5; i++) { Assert.IsTrue(e.SiphonOre(out var t), $"take {i + 1}"); Assert.AreEqual(OreType.Iron, t); }
                Assert.IsFalse(e.SiphonOre(out _), "the 6th take fails: no ore left");
                Assert.AreEqual(coal, e.Count, "the chamber's coal is untouched");
                Assert.AreEqual(fuel, e.Fuel, 1e-4f, "the fuel value stays");
                Assert.AreEqual(0, e.SiphonOreLeft);
            }
            finally { Cleanup(); }
        }
    }
}
