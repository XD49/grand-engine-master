using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // The continuous smelter (spec v02 LOCKED rev 3): the ship ladder, the BONUS -> BASE -> COLD cycle, a shorter ship refused,
    // a melt losing the load (45 s of no revs, the stage runs on), smelting at the stage %, and the A2 hand crank relighting it.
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
            Set("smelt_on", 1); Set("ignite_min_load", 0);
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
        static void Run(float seconds) { int n = Mathf.CeilToInt(seconds / Sim.Dt); for (int i = 0; i < n; i++) Sim.Step(); }
        // a shift of the given grade, run until its spool lands
        static void Shift(EngineCore e, int grade) { Assert.IsTrue(e.ApplyShift(grade), "the shift is taken"); Run(Tune.SpoolTime + 0.1f); }

        // C4 P3b: a take-back can't farm credit. put, take back, put 20 times = one put (heat, fuel, value per minute, hopper)
        [Test]
        public void TakeBack_NoFarm()
        {
            try
            {
                var e = Engine();
                Assert.IsTrue(e.HandFeed(OreType.Iron, true), "a window put of iron goes in");
                float heat = e.Heat, fuel = e.Fuel; int vpm = GameState.ValuePerMinute, ore = e.ForgeInOf(OreType.Iron);
                for (int i = 0; i < 20; i++)
                {
                    Assert.IsTrue(e.TakeBack(OreType.Iron), "take back " + i);
                    Assert.IsTrue(e.HandFeed(OreType.Iron, true), "put again " + i);
                    Assert.IsTrue(e.LastFree, "the put after a take-back is credit-free " + i);
                }
                Assert.AreEqual(heat, e.Heat, 0.001f, "heat as after one put");
                Assert.AreEqual(fuel, e.Fuel, 0.001f, "fuel as after one put");
                Assert.AreEqual(vpm, GameState.ValuePerMinute, "value per minute as after one put");
                Assert.AreEqual(ore, e.ForgeInOf(OreType.Iron), "hopper as after one put");
                Assert.IsTrue(e.HandFeed(OreType.Iron, true));
                Assert.IsFalse(e.LastFree, "with the debt paid, a new put is credited again");
                Assert.Greater(GameState.ValuePerMinute, vpm);
            }
            finally { Cleanup(); }
        }

        // Lead review fix 1: the smelter never ends a run, so a take-back debt runs out (takeback_debt_s) instead of eating
        // the credit of the next ore in for ever
        [Test]
        public void TakeBack_DebtRunsOut()
        {
            try
            {
                var e = Engine();
                Set("takeback_debt_s", 30f);
                Assert.IsTrue(e.HandFeed(OreType.Iron, true));
                Assert.IsTrue(e.TakeBack(OreType.Iron));
                Assert.AreEqual(1, e.Owed(OreType.Iron), "one owed after a take-back");
                Run(10f);
                Assert.AreEqual(1, e.Owed(OreType.Iron), "still owed inside the time");
                Run(21f);
                Assert.AreEqual(0, e.Owed(OreType.Iron), "the debt has run out");
                Assert.IsTrue(e.HandFeed(OreType.Iron, true));
                Assert.IsFalse(e.LastFree, "the next iron is credited again");
            }
            finally { Cleanup(); }
        }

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

        // Lead review fix 3: the MAKE > FIGHT clip tile is a command; it queues as many clips as the bars allow
        [Test]
        public void CraftClip_Command()
        {
            try
            {
                Engine();
                Set("clip_iron_bars", 1); Set("pack_cap", 0);
                var en = Engineer.I;
                for (int i = 0; i < 3; i++) en.Add(OreType.IronBar);
                int q = Fight.ClipQueue;
                var r = Cmds.Apply(new Cmd { kind = CmdKind.CraftClip, b = 5 });
                Assert.IsTrue(r.Ok);
                Assert.AreEqual(3, r.n, "three bars, three clips");
                Assert.AreEqual(q + 3, Fight.ClipQueue);
                Assert.AreEqual(0, en.CountOf(OreType.IronBar));
                Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.CraftClip, b = 1 }).Ok, "no bars: refused");
            }
            finally { Cleanup(); }
        }

        // c4-d3 review item 5: belt-fed ore taken back and hand-fed counts as a hand_in; a hand-fed item taken back and put again doesn't
        [Test]
        public void Tutorial_HandInAfterTakeBack()
        {
            try
            {
                Tutorial.ResetHand();
                Tutorial.TookBack(OreType.Iron); // a belt-fed iron taken back: nothing hand-counted to owe
                Assert.IsTrue(Tutorial.HandIn(OreType.Iron), "belt-fed, taken back, hand-fed: counts");
                Tutorial.TookBack(OreType.Iron); // that hand-counted iron taken back
                Assert.IsFalse(Tutorial.HandIn(OreType.Iron), "the same item put again: no second count");
                Assert.IsTrue(Tutorial.HandIn(OreType.Iron), "a new iron counts");
            }
            finally { Tutorial.ResetHand(); }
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

        // lean HUD (12-06): the ring is ice "COLD" before the first light, yellow with the hot time once lit; nothing starves while dark
        [Test]
        public void Hud_RingStates()
        {
            try
            {
                var e = Engine();
                Assert.AreEqual(2, Hud.RingState(e), "never lit: cold ice");
                Assert.AreEqual(0, Hud.Starving(e, out _), "not running: no starving icon");
                e.Ignite();
                Assert.IsTrue(e.Running);
                Assert.AreEqual(0, Hud.RingState(e), "lit at base: normal yellow");
                Hud.RingTime(e, out float left, out float arc);
                Assert.Greater(left, 0f, "lit: the ring shows the hot time");
                Assert.That(arc, Is.InRange(0f, 1f));
            }
            finally { Cleanup(); }
        }

        // Lean HUD build sheet v01: at the full freeze the ring is frozen (3) and the steps go coal (8 in the chamber) > crank > ship
        [Test]
        public void Hud_FrozenRingAndSteps()
        {
            try
            {
                var e = Engine(); GoCold(e);
                Set("ignite_min_load", 8f);
                Power.WarmR = EngineCore.Half; Run(Sim.Dt);
                e.contents.Clear();
                Assert.IsTrue(Power.Frozen, "full freeze");
                Assert.AreEqual(3, Hud.RingState(e), "frozen ring");
                Assert.AreEqual(0, Hud.FreezeStep(e), "step 1: load coal");
                for (int i = 0; i < 8; i++) e.contents.Add(OreType.Coal);
                Assert.AreEqual(1, Hud.FreezeStep(e), "8 coal in: step 2, crank");
            }
            finally { Cleanup(); }
        }

        // Systems M1 v02 section 5: the COLD timer drains x cling_cold_mult while a Kindler clings, and x1 again after
        [Test]
        public void ColdTimer_ClingDrainsFaster()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running);
                float a = e.StageLeft; Run(1f); float plain = a - e.StageLeft;
                EngineCore.Clings = 1;
                a = e.StageLeft; Run(1f); float clung = a - e.StageLeft;
                Assert.AreEqual(plain * Knobs.Get("cling_cold_mult", 4f), clung, 0.15f, "a cling drains the timer x4");
                EngineCore.Clings = 0;
                a = e.StageLeft; Run(1f);
                Assert.AreEqual(plain, a - e.StageLeft, 0.1f, "the cling ends: x1 again");
            }
            finally { EngineCore.Clings = 0; Cleanup(); }
        }

        // Tutorial COLD steps (Systems COLD step v01 + UI tutorial lines sheet): C1 on the first COLD past step 7 owns the first
        // ENGINE STALLED flash, then its title and line; C4 on the first freeze takes over; a ship ends both; once per save
        [Test]
        public void Tutorial_ColdSteps_TitleLineAndDone()
        {
            try
            {
                if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; } // C4's line reads the chamber: no engine left by an earlier test
                Tutorial.ColdForTest(true);
                Assert.AreEqual("", Tutorial.ColdLine);
                Tutorial.Ev("cold_start");
                Assert.IsTrue(Tutorial.OwnsFlash(Hud.FlashStalled), "C1 due: it owns the first ENGINE STALLED flash");
                Tutorial.Tick(0.1f);
                Assert.IsTrue(Tutorial.TakeTitle(out var t, out _)); Assert.AreEqual(Tutorial.TitleC1, t);
                Assert.AreEqual("Crank the Engine awake", Tutorial.ColdLine);
                Assert.IsFalse(Tutorial.OwnsFlash(Hud.FlashStalled), "shown: later stalls get the flash");
                Tutorial.Ev("ring_zero"); Tutorial.Tick(0.1f);
                Assert.IsTrue(Tutorial.TakeTitle(out t, out _)); Assert.AreEqual(Tutorial.TitleC4, t);
                Assert.AreEqual("Bring coal to the fire", Tutorial.ColdLine, "no count on the line");
                Tutorial.Ev("ring_ship");
                Assert.AreEqual("", Tutorial.ColdLine, "a ship ends C4 and C1");
                Tutorial.Ev("cold_start"); Tutorial.Ev("ring_zero"); Tutorial.Tick(0.1f);
                Assert.IsFalse(Tutorial.TakeTitle(out _, out _), "once per save");
                Assert.IsTrue(Tutorial.IsPill("clips") && Tutorial.IsPill("cold_warmth") && Tutorial.IsPill("cold_frost"));
            }
            finally { Tutorial.ColdForTest(false); }
        }

        // Going dark (M1 one page v03 section 6): dark drains the COLD timer x1.5 (stacking with a cling), a shot or a craft
        // command relights, a down relights, StillFor counts time without moving
        [Test]
        public void GoingDark_DrainRelightAndStill()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running);
                float a = e.StageLeft; Run(1f); float plain = a - e.StageLeft;
                Players.SetDark(0, true, "test");
                Assert.IsTrue(Players.IsDark(0) && Players.AnyDark);
                a = e.StageLeft; Run(1f);
                Assert.AreEqual(plain * Knobs.Get("dark_cold_mult", 1.5f), a - e.StageLeft, 0.1f, "dark drains x1.5");
                EngineCore.Clings = 1;
                a = e.StageLeft; Run(1f);
                Assert.AreEqual(plain * Knobs.Get("dark_cold_mult", 1.5f) * Knobs.Get("cling_cold_mult", 4f), a - e.StageLeft, 0.3f, "dark and a cling stack");
                EngineCore.Clings = 2; // a Kindler on the Master and one on the Engine, and dark: never past cold_mult_cap
                Set("cold_mult_cap", 5f);
                Assert.AreEqual(5f, EngineCore.ColdDrain, 0.001f, "the cap holds the drain");
                Set("cold_mult_cap", 6f);
                Assert.LessOrEqual(EngineCore.ColdDrain, 6f, "x6 at most");
                EngineCore.Clings = 0;
                Assert.Greater(Players.StillFor(0), 1.5f, "standing still counts up");
                Engineer.I.transform.position += new Vector3(1f, 0f, 0f); Run(0.1f);
                Assert.Less(Players.StillFor(0), 0.2f, "a move resets it");
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Lamp, a = 0 }).Ok, "the lamp command lights it");
                Assert.IsFalse(Players.IsDark(0));
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Lamp, a = 1 }).Ok, "the lamp command darkens it");
                Assert.IsTrue(Players.IsDark(0));
                Players.RelightOnForTest(new Cmd { kind = CmdKind.Craft, player = 0 });
                Assert.IsFalse(Players.IsDark(0), "a craft relights");
                Players.SetDark(0, true, "test");
                Players.RelightOnForTest(new Cmd { kind = CmdKind.Shoot, player = 0 });
                Assert.IsFalse(Players.IsDark(0), "a shot relights");
                Players.SetDark(0, true, "test");
                Players.Hurt(0, 9999f); Run(0.1f);
                Assert.IsFalse(Players.AnyDark, "a down puts the lamp back on");
            }
            finally { EngineCore.Clings = 0; Players.Reset(); Cleanup(); }
        }

        // Systems M1 v02 section 5: COLD and outside the heat ring costs cold_hurt_hps with no regen; by the engine you're safe
        [Test]
        public void Cold_HurtsOutsideTheRing()
        {
            try
            {
                var e = Engine();
                Set("smelt_base_s", 1f);
                e.Ignite();
                Run(1.5f);
                Assert.IsTrue(e.NeedsCrank, "the base ran out: COLD");
                var p = Players.Get(0); p.hp = Fight.DiverHp; p.hurtT = 99f;
                Engineer.I.transform.position = new Vector3(0, 0, -200); // far past the heat
                Assert.IsTrue(Players.OutInTheCold(0));
                Run(1f);
                Assert.AreEqual(Fight.DiverHp - Knobs.Get("cold_hurt_hps", 4f), p.hp, 0.3f, "4 hp in 1 s, no regen");
                Engineer.I.transform.position = new Vector3(0, 0, -(EngineCore.Half + 0.5f)); // by the engine
                Assert.IsFalse(Players.OutInTheCold(0), "by the engine: safe");
                float hp = p.hp; Run(0.5f);
                Assert.GreaterOrEqual(p.hp, hp, "no cold damage inside");
            }
            finally { Players.Reset(); Cleanup(); }
        }

        // warm ring v01 (systems-warm-ring-v01 + systems-cold-shrink, Locked 2026-12-06)
        void GoCold(EngineCore e) { Set("smelt_base_s", 1f); e.Ignite(); Run(1.5f); Assert.IsTrue(e.NeedsCrank, "COLD"); }
        static Vector3 South(float out_) => new Vector3(0f, 0f, -(EngineCore.Half + out_));
        // PC1 12-06: the south face is open at the game start (Fight.Reset); a test world must open it too, or it has no face
        // radius (FaceR 0: every belt is frozen) and no hand-feed mouth (no spot reaches the chamber). Restore with CloseSouth.
        static bool[] openSaved;
        static void OpenSouth() { openSaved = (bool[])Fight.Open.Clone(); System.Array.Clear(Fight.Open, 0, 4); Fight.Open[2] = true; }
        static void CloseSouth() { if (openSaved != null) { System.Array.Copy(openSaved, Fight.Open, 4); openSaved = null; } }

        // rule 1: R = the chamber's average fuel radius x (1 + ring_stage_mult x stage)
        [Test]
        public void WarmRing_RadiusByFuelAndStage()
        {
            try
            {
                Engine();
                float mult = 1f + Knobs.Get("ring_stage_mult", 0.3f) * Power.Stage;
                Assert.AreEqual(Knobs.Get("fuel_r_coal", 50f) * mult, Power.HeatR, 0.01f, "coal: 50 m x the stage");
                Set("fuel_r_coal", 70f);
                Assert.AreEqual(70f * mult, Power.HeatR, 0.01f, "the knob moves it");
            }
            finally { Cleanup(); }
        }

        // rules 2 + 3: it rises at 2 m/s while lit; COLD = target 0, it falls at (R_full - face) / 300 per s
        [Test]
        public void WarmRing_RisesLit_FallsCold()
        {
            try
            {
                var e = Engine();
                e.Ignite(); Run(3f);
                Assert.AreEqual(EngineCore.Half + 6f, Power.WarmR, 0.5f, "2 m/s from the face");
                e = Engine(); GoCold(e);
                Assert.AreEqual(0f, Power.WarmTarget, "a cold engine's target is 0");
                Power.WarmR = 40f; Run(10f);
                float fall = (Power.HeatR - EngineCore.Half) / Knobs.Get("ring_fall_s", 300f);
                Assert.AreEqual(40f - 10f * fall, Power.WarmR, 0.1f, "falls at R_full/300");
            }
            finally { Cleanup(); }
        }

        // rule 3: past the edge a building freezes (belts too), keeps its items; nothing is built there; it thaws when the edge passes back
        [Test]
        public void WarmRing_FreezesPastTheEdge_Thaws()
        {
            try
            {
                OpenSouth();
                var e = Engine(); e.Ignite(); Run(25f); // lit: the face roll-out and the ring reach the full R
                var belt = BeltTile.Make(Grid.ToTile(South(20f)), 2);
                var chest = Chest.Make(Grid.ToTile(South(25f)));
                Power.WarmR = EngineCore.Half + 30f; Run(Sim.Dt);
                Assert.Greater(Power.At(belt), 0f, "inside the edge: the belt runs");
                Power.WarmR = EngineCore.Half + 10f; Run(Sim.Dt);
                Assert.AreEqual(0f, Power.At(belt), "past the edge: frozen");
                Assert.AreEqual(1f, Power.At(chest), "a chest keeps its items");
                Assert.IsTrue(Builder.TooCold(BKind.Drill, Grid.ToTile(South(20f)), null), "nothing placed past the edge");
                Assert.IsFalse(Builder.TooCold(BKind.Drill, Grid.ToTile(South(5f)), null), "inside it: fine");
                Power.WarmR = EngineCore.Half + 30f; Run(Sim.Dt);
                Assert.Greater(Power.At(belt), 0f, "the edge passed back: it thaws");
            }
            finally { CloseSouth(); Grid.Clear(); Cleanup(); }
        }

        // rule 4: zero = full freeze; a 4 m ember zone only while coal is in the chamber; the cold hurts everywhere else
        [Test]
        public void WarmRing_ZeroIsFullFreeze_EmberZone()
        {
            try
            {
                var e = Engine(); GoCold(e);
                var belt = BeltTile.Make(Grid.ToTile(South(2f)), 2);
                Power.WarmR = EngineCore.Half; Run(Sim.Dt);
                Assert.IsTrue(Power.Frozen, "at the face: zero");
                Assert.AreEqual(0f, Power.At(belt), "everything stops, even right by the engine");
                Assert.IsTrue(Power.Covers(South(3f)), "the ember zone is warm with coal in");
                Assert.IsFalse(Power.Covers(South(6f)), "past 4 m: cold");
                Engineer.I.transform.position = South(8f);
                Assert.IsTrue(Players.OutInTheCold(0), "8 m out at zero: the cold hurts");
                e.contents.Clear();
                Assert.IsFalse(Power.Covers(South(3f)), "no coal: no embers");
            }
            finally { Players.Reset(); Grid.Clear(); Cleanup(); }
        }

        // rule 5 + the no-dead-save guard (Lead 12-06: real commands only): from full freeze with an empty chamber, hand-mine 8 coal,
        // hand-put them in, crank (15 s+), rev and ship. The crank alone keeps the ring at zero; the ship brings it back.
        [Test]
        public void WarmRing_NoDeadSave()
        {
            Deposit dep = null;
            try
            {
                OpenSouth();
                var e = Engine(); GoCold(e);
                Set("ignite_min_load", 8f); Set("pack_cap", 0f);
                Power.WarmR = EngineCore.Half; Run(Sim.Dt);
                e.contents.Clear();
                Assert.IsTrue(Power.Frozen, "full freeze");
                Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Crank }).Ok, "an empty chamber can't crank");
                Assert.AreEqual("FROZEN: LOAD 8 MORE COAL TO CRANK", e.IgniteBlock);
                // hand-mine 8 at the seam
                dep = Deposit.Make(Grid.ToTile(South(18f)) + new Vector2Int(-1, -1), 2, OreType.Coal, 1f, null);
                var en = Engineer.I;
                en.transform.position = dep.Centre + new Vector3(1.5f, 0f, 0f);
                for (int i = 0; i < 8; i++) Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = dep.origin, a = 1 }).Ok, "the seam gives coal");
                Assert.AreEqual(8, en.CountOf(OreType.Coal), "8 coal carried");
                // walk to the engine and hand-put them in
                bool spot = false;
                for (float z = -1f; z <= 6f && !spot; z += 0.5f)
                    for (float x = -EngineCore.Half; x <= EngineCore.Half && !spot; x += 0.5f)
                    { var q = new Vector3(x, 0f, -(EngineCore.Half + z)); if (Cmds.InReachOf(e.Dock, q) && Layout.HandFeedOk(q, OreType.Coal)) { en.transform.position = q; spot = true; } } // a hand put needs a coal mouth within reach (EngineCore.HandAccepts), not only the dock's reach (the bar shelf counts at 6 m)
                Assert.IsTrue(spot, "a spot where the Driver reaches a coal mouth");
                Assert.IsTrue(e.HandAccepts(OreType.Coal), "at full freeze the chamber takes a hand feed");
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Put, id = e.Dock.id, a = (int)OreType.Coal, b = 8, dir = (int)Via.Hand }).Ok, "the hand put");
                Assert.AreEqual(8, e.Count, "8 coal in the chamber");
                // crank. GoCold set the base stage to 1 s (to go cold fast); put the real length back, or the caught engine
                // stalls cold again 1 s later ("ENGINE STALLED") and every Shift after it is refused (State not Burning)
                Set("smelt_base_s", 300f);
                float t0 = Sim.Time;
                while (Sim.Time - t0 < 40f && !e.Running) { Cmds.Apply(new Cmd { kind = CmdKind.Crank }); Run(0.1f); }
                Assert.IsTrue(e.Running, "it caught");
                Assert.GreaterOrEqual(Sim.Time - t0, Knobs.Get("jump_zero_min_s", 15f) - 0.2f, "a crank from zero takes 15 s or more");
                Run(3f);
                Assert.AreEqual(EngineState.Burning, e.State, "still lit 3 s after the catch");
                Assert.IsTrue(Power.Frozen, "the crank alone: the ring stays at zero, it waits for a ship");
                // rev and ship (no factory power needed: 1 coal a shift)
                for (int i = 0; i < 4; i++) { Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Shift, a = 2 }).Ok, "a shift at zero"); Run(Tune.SpoolTime + 0.1f); }
                Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Ship }).Ok, "the ship");
                Assert.AreEqual(SmeltStage.Bonus, e.Stage, "shipped");
                Run(3f);
                Assert.IsFalse(Power.Frozen, "the ship brings the ring back");
                Assert.Greater(Power.WarmR, EngineCore.Half + 4f, "and it rolls out");
            }
            finally { CloseSouth(); if (dep) { Deposit.All.Remove(dep); Object.DestroyImmediate(dep.gameObject); } Grid.Clear(); Cleanup(); }
        }

        // dead-save audit (Lead 12-06): at full freeze with an empty chamber, each open side has a spot where the Driver reaches a
        // coal mouth and the hand put of ignite_min_load coal goes in (the crank's need is met); a closed side's mouths take nothing.
        [Test]
        public void WarmRing_HandFeedAtFreeze_EachOpenSide()
        {
            try
            {
                for (int s = 0; s < 4; s++)
                {
                    openSaved = openSaved ?? (bool[])Fight.Open.Clone();
                    System.Array.Clear(Fight.Open, 0, 4); Fight.Open[s] = true;
                    var e = Engine(); GoCold(e);
                    Set("ignite_min_load", 8f); Set("pack_cap", 0f);
                    Power.WarmR = EngineCore.Half; Run(Sim.Dt);
                    e.contents.Clear();
                    Assert.IsTrue(Power.Frozen, $"side {s}: full freeze");
                    var en = Engineer.I;
                    for (int i = 0; i < 8; i++) en.Add(OreType.Coal);
                    var rot = LayoutModels.FaceRot(s); Vector3 spot = default; bool found = false;
                    for (float z = -1f; z <= 6f && !found; z += 0.5f)
                        for (float x = -EngineCore.Half; x <= EngineCore.Half && !found; x += 0.5f)
                        { var q = rot * new Vector3(x, 0f, -(EngineCore.Half + z)); if (Cmds.InReachOf(e.Dock, q) && Layout.HandFeedOk(q, OreType.Coal)) { spot = q; found = true; } }
                    Assert.IsTrue(found, $"side {s}: a spot where the Driver reaches a coal mouth");
                    var shut = LayoutModels.FaceRot((s + 2) % 4) * Quaternion.Inverse(rot) * spot; // the same spot on the opposite (closed) face
                    Assert.IsFalse(Layout.HandFeedOk(shut, OreType.Coal), $"side {s}: the closed opposite face takes no hand feed");
                    en.transform.position = spot;
                    Assert.IsTrue(e.HandAccepts(OreType.Coal), $"side {s}: at full freeze the chamber takes a hand feed");
                    Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Put, id = e.Dock.id, a = (int)OreType.Coal, b = 8, dir = (int)Via.Hand }).Ok, $"side {s}: the hand put");
                    Assert.AreEqual(8, e.Count, $"side {s}: 8 coal in the chamber");
                    Assert.AreEqual(0, e.ZeroNeed, $"side {s}: the crank's coal need is met");
                    Cleanup();
                }
            }
            finally { CloseSouth(); Grid.Clear(); Cleanup(); }
        }

        // 12-06 UI bug fix: the smelter stays lit, so the burn HUD keys off "at the lever" (seated), not Running
        [Test]
        public void Hud_AtLeverOnly()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running);
                Engineer.I.transform.position = Layout.LeverSouth; // near the engine, so the after-run rule can't show it either
                Engineer.Seated = false;
                Assert.IsFalse(e.AtLever, "lit, not seated: not at the lever");
                Assert.IsFalse(Hud.HotbarHidden, "lit, not seated: the hotbar shows");
                Assert.IsFalse(RevGauge.ShowFor(e), "lit, not seated: no rev gauge");
                Engineer.Seated = true;
                Assert.IsTrue(e.AtLever, "lit and seated: at the lever");
                Assert.IsTrue(Hud.HotbarHidden, "lit and seated: the hotbar hides");
                Assert.IsTrue(RevGauge.ShowFor(e), "lit and seated: the rev gauge shows");
            }
            finally { Engineer.Seated = false; Cleanup(); }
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
        public void Cycle_Ship_Refuse_Smelt_Cold_Crank()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running); Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.AreEqual(0.6f, e.StagePct, 0.001f);
                Assert.AreEqual(30f, e.Heat, 0.01f, "lit at idle heat");
                int coal0 = e.Count;
                for (int i = 0; i < 4; i++) Shift(e, 2); // 30 + 4 x 15 = 90 (the 4th is from 75, below the red)
                Assert.AreEqual(0f, e.Stress, "perfect shifts cost no stress");
                Assert.AreEqual(coal0 - 4, e.Count, 1, "1 coal per shift (smelting may burn one more)");
                Assert.Greater(e.Heat, 85f);
                float h = e.Heat, want = e.LadderPct(h), wantT = e.LadderTimer(h);
                Assert.AreEqual(want, e.ShipPctNow, "the gauge shows the % this ship would get");
                e.Ship();
                Assert.AreEqual(SmeltStage.Bonus, e.Stage); Assert.AreEqual(want, e.StagePct); Assert.AreEqual(wantT, e.StageLeft, 0.1f);
                Assert.AreEqual(30f, e.Heat, 0.01f, "the load is spent");
                Assert.IsTrue(e.Running, "the engine stays lit after a ship");
                // a shorter ship is refused and keeps its heat
                for (int i = 0; i < 3; i++) Shift(e, 2); // ~75: safe, 150 x 0.9 = 135 s < the running bonus
                float h2 = e.Heat; float left = e.StageLeft;
                e.Ship();
                Assert.AreEqual(SmeltStage.Bonus, e.Stage); Assert.AreEqual(want, e.StagePct, "the running bonus stays");
                Assert.AreEqual(h2, e.Heat, 0.5f, "the heat stays");
                // smelting at the stage %: 60 s at ~95% of 15 ore/min
                int bars0 = e.output.Count, ore0 = e.ForgeIn;
                Run(60f);
                int made = e.output.Count - bars0;
                Assert.AreEqual(ore0 - e.ForgeIn, made, "1 bar per ore");
                Assert.That(made, Is.InRange(12, 15), "~14 bars a minute at 93%");
                // the bonus runs out into BASE, BASE into COLD
                Run(left);
                Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.AreEqual(0.6f, e.StagePct, 0.001f);
                Set("smelt_base_s", 5f);
                Run(e.StageLeft + 0.2f);
                Assert.AreEqual(SmeltStage.Cold, e.Stage); Assert.IsFalse(e.Running); Assert.IsTrue(e.NeedsCrank);
                Assert.IsFalse(e.CanIgnite, "a cold engine needs the crank, not F");
                int oreCold = e.ForgeIn; Run(5f); Assert.AreEqual(oreCold, e.ForgeIn, "cold: smelting stopped, ore kept");
                Assert.IsFalse(e.ApplyShift(2), "no revs while cold");
                // A2: the crank (catch odds 1 for the test), tapping 3 a second; it relights within 60 s
                Set("jump_crank_catch_odds", 1f);
                float t = 0f; int taps = 0;
                while (!e.Running && t < 60f) { if (taps < t * 3f) { Cmds.Crank(); taps++; } Sim.Step(); t += Sim.Dt; }
                Assert.IsTrue(e.Running, $"relit by the crank ({taps} taps, {t:0} s)");
                Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.Greater(taps, 8, "many taps, not one");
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

        // M1-11 (Lead call 12-06): with the default knobs, tutorial step 1 asks for exactly the spilled pile, and the starting belts
        // reach from the nearest ring-0 coal (a drill on the vein, out of any side) to an open south tray, on 20 L2 seeds
        // (the guaranteed starter coal is placed in front of a south tray: Layout.ScatterRing, Lead call 12-06).
        // Belts for a run = the Manhattan gap from the vein's square to the tray tile, minus 1 (the drill's side to the tray's lip).
        [Test]
        public void M1_11_TutorialStart_PileGoalAndBeltsReachCoal()
        {
            Assert.AreEqual(1, Tutorial.Steps[0].id);
            Assert.AreEqual(Tutorial.PileSize, Tutorial.Steps[0].goal, "step 1's goal is the pile");
            Assert.AreEqual(Knobs.GetI("start_coal_pile", 12) + Knobs.GetI("start_ore_pile", 6), Tutorial.PileSize);
            if (Layout.OreSet != 4 || !Layout.TraysOn) Assert.Inconclusive("not L2 + Z2 trays");
            int oldR = EngineCore.R; float oldSeed = Knobs.Get("ore_seed", 0f);
            try
            {
                EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f); // as Bootstrap builds it (23 at 1.5x)
                var trays = new List<Vector2Int>();
                for (int x = -60; x <= 60; x++) for (int z = -Layout.T - 6; z <= -Layout.T; z++) { var t = new Vector2Int(x, z); if (Layout.TrayTile(t, out _)) trays.Add(t); }
                Assert.IsNotEmpty(trays, "the open south face has split tray tiles");
                int belts = Knobs.GetI("start_belts", 14), worst = 0, best = 999; var runs = new List<int>();
                for (int seed = 1; seed <= 20; seed++)
                {
                    Knobs.Set("ore_seed", seed);
                    var coal = new List<RectInt>();
                    Layout.PlaceVeins(null, (x, z, sz, ty, rate, par, ring) => { if (ring == 0 && ty == OreType.Coal && z < 0 && Mathf.Abs(x) < -z) coal.Add(new RectInt(x, z, sz, sz)); });
                    Assert.IsNotEmpty(coal, $"seed {seed}: ring 0 has coal on the south side");
                    int run = 999;
                    foreach (var r in coal) foreach (var t in trays)
                    {
                        int dx = Mathf.Max(0, Mathf.Max(r.xMin - t.x, t.x - (r.xMax - 1))), dz = Mathf.Max(0, Mathf.Max(r.yMin - t.y, t.y - (r.yMax - 1)));
                        run = Mathf.Min(run, dx + dz - 1);
                    }
                    runs.Add(run); worst = Mathf.Max(worst, run); best = Mathf.Min(best, run);
                }
                Debug.Log($"M1-11 shortest coal-to-tray belt run per seed 1-20: {string.Join(", ", runs)} (min {best}, max {worst}); start_belts {belts}");
                Assert.GreaterOrEqual(belts, worst, $"start_belts {belts} must reach the shortest coal run on every seed (runs: {string.Join(", ", runs)})");
            }
            finally { EngineCore.R = oldR; Knobs.Set("ore_seed", oldSeed); Layout.Patches.Clear(); }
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
                Assert.AreEqual(0, e.Owed(OreType.Iron), "no take-back debt");
                Assert.AreEqual(fuel, e.Fuel, 1e-4f, "the fuel value stays");
                Assert.AreEqual(0, e.SiphonOreLeft);
            }
            finally { Cleanup(); }
        }

        // Lead call 12-06: a stage ends on the ship that crosses the quota even while the Engine runs; the next stage starts, overflow dropped
        [Test]
        public void Stage_EndsOnTheShipPastQuota_WhileRunning()
        {
            var old = global::GrandEngine.Shift.I; global::GrandEngine.Shift sh = null;
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running);
                sh = global::GrandEngine.Shift.Make(); long q = sh.quota;
                sh.Shipped(q - 1);
                Assert.IsFalse(sh.CheckStageEnd(), "short of the quota: no stage end");
                sh.Shipped(q * 3);
                Assert.IsTrue(e.Running, "still running");
                Assert.IsTrue(sh.CheckStageEnd(), "the ship past the quota ends the stage, running or not");
                Assert.GreaterOrEqual(sh.LastRunS, 0f, "stage_end carries run_s");
                Assert.AreEqual(1, sh.index, "stage 2 starts");
                Assert.AreEqual(0, sh.shipped, "the overflow is dropped");
                Assert.Greater(sh.quota, q, "the next quota is bigger");
                Assert.IsFalse(sh.CheckStageEnd(), "one stage at a time");
            }
            finally { if (sh) Object.DestroyImmediate(sh.gameObject); global::GrandEngine.Shift.I = old; Cleanup(); }
        }
    }
}
