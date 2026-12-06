using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Rebuild step 1 (sim/view split): the sim core. Edit mode, no scene.
    // Run: unity command test run --mode editor --filter GrandEngine.Tests
    public class SimTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() => FreshStatics.End();

        [Test]
        public void Ids_AreStable_Unique_AndNeverReused()
        {
            Grid.Clear();
            var objs = new List<GameObject>();
            T Make<T>(string n, Vector2Int t) where T : Building, new() => new T { origin = t }; // plain-data base: plain objects
            try
            {
                var a = Make<Chest>("test chest a", new Vector2Int(0, -40)); var b = Make<Chest>("test chest b", new Vector2Int(2, -40));
                Grid.Register(a); Grid.Register(b);
                Assert.AreNotEqual(0, a.id, "registered buildings get an id");
                Assert.AreNotEqual(a.id, b.id, "ids are unique");
                Assert.AreSame(a, Grid.Get(a.id), "look up by id");
                int ida = a.id;
                Grid.Unregister(a);
                Assert.IsNull(Grid.Get(ida), "an unregistered building is gone from the id map");
                Grid.Register(a);
                Assert.AreEqual(ida, a.id, "a building moved or re-registered keeps its id");
                var c = Make<Chest>("test chest c", new Vector2Int(4, -40)); Grid.Register(c);
                Assert.Greater(c.id, b.id, "a new building never reuses an old id");
                Assert.IsNull(Grid.Get(0), "id 0 means none");
            }
            finally { foreach (var g in objs) Object.DestroyImmediate(g); Grid.Clear(); }
        }

        // Office brief 12e item 3: ids stay unique through remove -> build again cycles (what the Remove and Place commands do),
        // a removed id is never handed out again, and only a save-free restart (Grid.Clear) starts again at 1.
        [Test]
        public void Ids_NeverReused_ThroughRemoveAndRebuild()
        {
            Grid.Clear();
            var seen = new HashSet<int>(); int max = 0;
            try
            {
                for (int round = 0; round < 50; round++)
                {
                    var t = new Vector2Int(round % 5 * 2, -40);
                    var b = round % 2 == 0 ? (Building)Chest.Make(t) : BeltTile.Make(t, 1);
                    Assert.IsTrue(seen.Add(b.id), $"round {round}: id {b.id} was handed out before");
                    Assert.Greater(b.id, max, "ids only go up");
                    max = b.id;
                    if (round % 3 != 2) { int gone = b.id; Grid.Remove(b); Assert.IsNull(Grid.Get(gone), "a removed id resolves to nothing"); }
                }
                Grid.Clear();
                var fresh = Chest.Make(new Vector2Int(0, -40));
                Assert.AreEqual(1, fresh.id, "a save-free restart starts again at 1");
            }
            finally { Grid.Clear(); }
        }

        [Test]
        public void Sim_StepsAtAFixedRate_WhateverTheFrameRate()
        {
            Grid.Clear();
            float hz = Knobs.Get("sim_hz", Sim.DefaultHz), dt = 1f / hz;
            for (int i = 0; i < 60; i++) Sim.Advance(1f / 60f);   // one second of 60 fps frames
            long at60 = Sim.TickNo;
            Sim.Reset();
            for (int i = 0; i < 7; i++) Sim.Advance(1f / 7f);     // one second of 7 fps frames
            long at7 = Sim.TickNo;
            Assert.That(Mathf.Abs(at60 - hz), Is.LessThanOrEqualTo(1), "60 fps: about Hz steps a second");
            Assert.That(Mathf.Abs(at7 - hz), Is.LessThanOrEqualTo(1), "7 fps: the same steps a second");
            Sim.Reset();
            Sim.Advance(dt * (Sim.MaxStepsPerFrame + 10)); // a long hitch
            Assert.AreEqual(Sim.MaxStepsPerFrame, Sim.StepsLastFrame, "a hitch is capped, not caught up all at once");
            Assert.Greater(Sim.Dropped, 0, "and the extra time is counted as dropped");
            Grid.Clear();
        }

        [Test]
        public void Cmds_ApplyAtTheStartOfTheNextStep_AndTheSimRechecksThem()
        {
            Grid.Clear();
            CmdResult last = default; int got = 0;
            System.Action<Cmd, CmdResult> on = (c, r) => { last = r; got++; };
            Cmds.OnResult += on;
            var g = new GameObject("test turnable");
            try
            {
                // Sim.Step applies the queue first (an empty factory here, so nothing else ticks)
                Cmds.Send(new Cmd { kind = CmdKind.ClearRuin, tile = new Vector2Int(0, -44) });
                Assert.AreEqual(1, Cmds.Pending);
                Sim.Step();
                Assert.AreEqual(0, Cmds.Pending, "the next step applies the queue");
                Assert.AreEqual(1, got); Assert.IsFalse(last.Ok, "no ruin there: refused, with a reason");
                Assert.IsNotEmpty(last.why);

                var b = new Assembler { origin = new Vector2Int(0, -44) }; // a building that can turn
                Grid.Register(b);
                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin, dir = -1 });
                Assert.AreEqual(0, b.dir, "sending changes nothing by itself");
                Assert.IsTrue(Cmds.IsPending(CmdKind.Rotate, b.origin));
                Cmds.ApplyAll();
                Assert.AreEqual(1, b.dir, "applied");
                Assert.IsTrue(last.Ok);

                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin, dir = 3, b = 1 });
                Cmds.ApplyAll();
                Assert.AreEqual(1, b.dir, "a drag turn only turns the belt this player just laid");
                Assert.IsFalse(last.Ok);

                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin + Vector2Int.right * 9, dir = -1 });
                Cmds.Send(new Cmd { kind = CmdKind.Place, tile = b.origin, bkind = BKind.Chest });
                Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = b.id, a = 0, b = 1 });
                Cmds.ApplyAll();
                Assert.AreEqual(6, got, "every command gets an answer");
                Assert.AreEqual(1, Cmds.Applied);
                Assert.AreEqual(5, Cmds.Refused, "no ruin, the drag turn, an empty tile, no engineer, not an inserter");
                Assert.AreEqual(1, b.dir);
            }
            finally { Cmds.OnResult -= on; Object.DestroyImmediate(g); Grid.Clear(); }
        }

        [Test]
        public void ChestInserterChest_RunWithNoViews_AndViewsOnlyRead()
        {
            Grid.Clear();
            var objs = new List<GameObject>();
            T Add<T>(Vector2Int at, int dir = 0) where T : Building, new() { var b = new T { origin = at, dir = dir }; Grid.Register(b); return b; }
            try
            {
                // headless: plain components, no views at all. chest (0,-50) -> inserter facing +y -> chest (0,-48)
                var from = Add<Chest>(new Vector2Int(0, -50)); var ins = Add<Inserter>(new Vector2Int(0, -49), 0); var to = Add<Chest>(new Vector2Int(0, -48));
                for (int i = 0; i < 5; i++) from.Take(OreType.Iron, from.origin);
                Assert.AreEqual(5, from.Version, "every change bumps the version a view watches");
                Assert.AreEqual(0, Views.Count, "no views");
                // 30 sim seconds at full power (no engine here, so no heat field: tick directly instead of Sim.Step)
                for (int i = 0; i < 20 * 30; i++) foreach (var b in Grid.all) b.Tick(Sim.Dt);
                Assert.AreEqual(0, from.items.Count, "the inserter emptied the first chest");
                Assert.AreEqual(5, to.items.Count, "into the second, with no view anywhere");
                Assert.IsNull(ins.Hand);

                // a view reads its building and is found by id; removing it changes nothing in the sim
                var v = Views.Spawn<ChestView>(to, "test chest view", Grid.ToWorld(to.origin)); objs.Add(v.gameObject);
                Assert.AreSame(v, Views.Get(to.id));
                Object.DestroyImmediate(v);
                Assert.IsNull(Views.Get(to.id), "a destroyed view leaves the registry");
                Assert.AreEqual(5, to.items.Count);
            }
            finally { foreach (var g in objs) Object.DestroyImmediate(g); Grid.Clear(); }
        }

        [Test]
        public void Smelter_RunsHeadless_AndItsRunningFlagIsWhatTheViewGlowsFrom()
        {
            Grid.Clear();
            var g = new GameObject("test smelter");
            try
            {
                var s = new Smelter { origin = new Vector2Int(0, -60), kind = BKind.Smelter }; Grid.Register(s);
                Assert.IsTrue(s.CanTake(OreType.Iron, s.origin + Vector2Int.down));
                s.Take(OreType.Iron, s.origin + Vector2Int.down);
                s.Tick(Sim.Dt);
                Assert.IsFalse(s.Running, "M1 v2: no coal, no smelting");
                s.Take(OreType.Coal, s.origin + Vector2Int.down);
                s.Tick(Sim.Dt);
                Assert.IsTrue(s.Running, "ore and coal in: it works");
                for (int i = 0; i < 20 * 5; i++) s.Tick(Sim.Dt); // 5 s: one smelt done (3.2 s), the bar waits in the output slot
                Assert.IsFalse(s.Running, "no ore left, so it stops");
                var l = s.Drain();
                Assert.AreEqual(1, l.Count); Assert.AreEqual(OreType.IronBar, l[0]);
                Assert.IsNull(Views.Get(s.id), "no view anywhere");
            }
            finally { Object.DestroyImmediate(g); Grid.Clear(); }
        }

        // day 9 (API freeze): raiders hurt buildings only by id, through a command applied at the next step
        [Test]
        public void DamageBuilding_IsACommand_ById_AndABiteOnAGoneBuildingIsNoRefusal()
        {
            Grid.Clear();
            var ch = Chest.Make(new Vector2Int(0, -44));
            try
            {
                Cmds.DamageBuilding(ch.id, 1f, DmgSource.Gleaner);
                Assert.IsTrue(ch.hp < 0f, "sending changes nothing by itself (full health)");
                Sim.Step();
                Assert.AreEqual(ch.MaxHp - 1f, ch.hp, 1e-4f, "applied at the next step");
                long refused = Cmds.Refused;
                Cmds.DamageBuilding(9999, 1f, DmgSource.Brute);
                Cmds.DamageBuilding(ch.id, -5f, DmgSource.Unknown);
                Sim.Step();
                Assert.AreEqual(refused, Cmds.Refused, "no building / bad amount: dropped quietly");
                Assert.AreEqual(ch.MaxHp - 1f, ch.hp, 1e-4f);
            }
            finally { Grid.Clear(); } // plain-data base: Grid.Clear removes the views
        }

        // day 10: the chest window and the repair aura are commands, applied at the next step and re-checked by the sim
        [Test]
        public void ChestLimitFilterAndRepair_AreCommands_CheckedWhenApplied()
        {
            Grid.Clear();
            var ch = Chest.Make(new Vector2Int(0, -44));
            try
            {
                int lim = ch.Limit;
                Cmds.SetLimit(ch.id, lim + 5);
                Assert.AreEqual(lim, ch.Limit, "sending changes nothing by itself");
                Sim.Step();
                Assert.AreEqual(Mathf.Clamp(lim + 5, 10, Chest.Cap), ch.Limit);
                Cmds.SetLimit(ch.id, 1); Sim.Step();
                Assert.AreEqual(10, ch.Limit, "the sim clamps it");

                Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = ch.id, a = (int)OreType.Coal, b = 1 });
                Sim.Step();
                Assert.IsTrue(ch.Filtered && ch.Filter[(int)OreType.Coal]);
                Assert.IsFalse(ch.Accepts(OreType.Iron), "the filter is live");

                ch.Damage(1f); Assert.Greater(ch.hp, 0f);
                Cmds.Repair(ch.id); Sim.Step();
                Assert.AreEqual(-1f, ch.hp, "scratches mended");
                ch.Wreck(); Assert.IsTrue(ch.wrecked);
                Cmds.Repair(ch.id); Sim.Step();
                Assert.IsFalse(ch.wrecked, "a wreck mended");
            }
            finally { Grid.Clear(); } // plain-data base: Grid.Clear removes the views
        }

        // Plain-data base: a building is plain data (never a UnityEngine.Object), and no view is left drawing a removed building.
        [Test]
        public void Buildings_ArePlainData_AndEveryViewsBuildingIsAlive()
        {
            foreach (var t in typeof(Building).Assembly.GetTypes())
                if (typeof(Building).IsAssignableFrom(t))
                    Assert.IsFalse(typeof(Object).IsAssignableFrom(t), $"{t.Name} is a UnityEngine.Object; a building must be plain data");
            Grid.Clear();
            try
            {
                var a = Chest.Make(new Vector2Int(0, -40));
                var gone = Chest.Make(new Vector2Int(2, -40)); // C1-3 part 3: a plain belt has no view object now (BeltDraw)
                var c = Inserter.Make(new Vector2Int(4, -40), 1);
                int goneId = gone.id;
                Grid.Remove(gone);
                Assert.IsFalse(gone.Alive, "a removed building is not alive");
                Assert.IsFalse(Building.Live(gone), "Live: a removed building");
                Assert.IsFalse(Building.Live(null), "Live: none");
                Assert.IsNull(Views.Get(goneId), "a removed building's view goes with it");
                Assert.IsTrue(a.Alive && c.Alive, "the others stay");
                int n = 0;
                foreach (var v in Object.FindObjectsByType<View>(FindObjectsSortMode.None))
                {
                    if (v.b == null) continue;
                    n++;
                    Assert.IsTrue(v.b.Alive, $"view {v.name} draws building {v.b.id}, which is not in the grid (an orphan view)");
                }
                Assert.AreEqual(2, n, "one view per live building");
            }
            finally { Grid.Clear(); }
        }
    }
}
