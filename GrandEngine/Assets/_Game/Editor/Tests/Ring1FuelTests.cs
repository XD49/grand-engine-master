using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R11: fuel as the clock. The home heat source burns coal (one Stove path with the field burner), the coal
    // seam feeds the ore drills by belt, and a machine gives off its heat number only while it runs (Lead call from R6b).
    public class Ring1FuelTests
    {
        const float Dt = 0.05f;
        static readonly Vector2Int T = new Vector2Int(80, -160); // far from anything the world puts down
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            FreshStatics.End();
        }
        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static Vector3 W(Vector2Int t, float dx = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, 0f);
        static void Patch(OreType o, Vector2Int at) { var p = new OrePatch(o, at.x, at.y, 2, 2, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p); }
        static int HomePoints => Heat.Points.FindAll(p => p.name == HomeHeat.PointNameC).Count;

        [Test]
        public void R11_HomeHeat_StartsWith10Coal_OnePerMinute_EmptyGoesCold_SackAndBeltRelightIt()
        {
            Knobs.Set("ring1_start_plain", 0); // the old start's fuel numbers
            Assert.AreEqual(120f, Knobs.Get("ring1_home_burn_s", 0f), "W2 (Lead): 1 coal per 2 minutes in play");
            Knobs.Set("ring1_home_burn_s", 60f); // the clock below is written in minutes
            var h = HomeHeat.Make(T);
            Assert.AreEqual(20, h.Limit, "holds 20");
            Assert.IsTrue(h.Lit, "lit from the start"); Assert.AreEqual(9, h.Coal, "10 coal: one burning, nine waiting");
            Assert.AreEqual(1, HomePoints, "one point in the shared field");
            Assert.AreEqual(Knobs.Get("ring1_home_heat", 10f), Heat.Points.Find(p => p.name == HomeHeat.PointNameC).heat, "its heat number is on the point");
            Assert.IsTrue(Heat.WarmAt(W(T, 6f)), "warm round it");
            Assert.Greater(h.FuelK, 0.4f); Assert.Less(h.FuelK, 0.6f, "the needle: about half (10 of 21)");

            Run(570f); Assert.IsTrue(h.Lit, "9.5 min: still burning"); Assert.AreEqual(0, h.Coal, "the last coal is in");
            Run(40f); Assert.IsFalse(h.Lit, "about 10 min: empty");
            Assert.AreEqual(0, HomePoints, "empty: its point leaves the field (no heat number, no visits)");
            Assert.IsFalse(Heat.WarmAt(W(T, 3f)), "empty: the base goes cold");
            Assert.AreEqual(0f, h.FuelK, 1e-3f, "the needle at empty");

            var belt = BeltTile.Make(T + Vector2Int.down, 0); // runs north into the stove
            Assert.IsTrue(belt.CanTake(OreType.Coal, T + Vector2Int.down * 2));
            belt.Take(OreType.Coal, T + Vector2Int.down * 2); belt.Touch();
            Run(3f);
            Assert.IsFalse(h.Lit, "R14: a coal by belt alone does not relight it"); Assert.AreEqual(1, h.Coal, "it waits in the stove");
            if (!en) { en = Engineer.Make(h.Centre + new Vector3(1.5f, 0f, 0f)); Engineer.I = en; } else en.transform.position = h.Centre + new Vector3(1.5f, 0f, 0f); // W2 F7: the relight needs reach
            Cmds.Send(new Cmd { kind = CmdKind.Relight, id = h.id }); Cmds.ApplyAll();
            Assert.IsTrue(h.Lit, "R14: the held E relights it on that coal"); Assert.AreEqual(1, HomePoints); Assert.IsTrue(Heat.WarmAt(W(T, 3f)));

            en.transform.position = W(T, 2.5f); // W2: the engineer from the relight above
            for (int i = 0; i < 25; i++) en.Add(OreType.Coal);
            int got = en.CountOf(OreType.Coal);
            for (int i = 0; i < 60; i++) Stove.StepSack(en, 0.5f);
            Assert.AreEqual(20, h.Coal, "standing by it feeds it from the sack, up to 20");
            Assert.AreEqual(got - 20, en.CountOf(OreType.Coal), "the rest stays in the sack");
            Assert.IsFalse(h.CanTake(OreType.Iron, T + Vector2Int.down), "coal only");

            h.Wreck(); Assert.AreEqual(0, HomePoints, "destroyed: cold");
        }

        [Test]
        public void R11_CoalDrillOnTheSeam_BeltFeedsTheOreDrillsFuel_EndToEnd()
        {
            var seam = Ring1.Patches(5).Find(p => p.type == OreType.Coal);
            Assert.IsNotNull(seam, "ring 1 has a coal seam at the field");
            OrePatches.All.Add(seam); bool fits = false;
            for (int i = 0; i < seam.amt.Length && !fits; i++) fits = BurnerDrill.OreUnder(seam.TileAt(i));
            Assert.IsTrue(fits, "a drill can stand on the seam");
            OrePatches.Clear();

            // the chain: coal drill (out north) -> 2 belt tiles -> the iron drill's fuel slot; iron out east into a chest
            var c = T; Patch(OreType.Coal, c);
            var coalDrill = BurnerDrill.Make(c, 0);
            BeltTile.Make(c + new Vector2Int(0, 2), 0); BeltTile.Make(c + new Vector2Int(0, 3), 0);
            var io = c + new Vector2Int(0, 4); Patch(OreType.Iron, io);
            var ironDrill = BurnerDrill.Make(io, 1);
            var box = Chest.Make(ironDrill.OutTile);
            coalDrill.Take(OreType.Coal, c); coalDrill.Take(OreType.Coal, c); // a hand start, as the player does
            Assert.AreEqual(0, ironDrill.fuelN, "the iron drill starts with no coal");

            Run(120f);
            Assert.Greater(box.CountOf(OreType.Iron), 0, "the iron drill ran on belt coal and its iron came out");
            Assert.Greater(ironDrill.fuelN, 0, "coal is still coming up the belt");
        }

        [Test]
        public void R11_LeadCall_HeatNumberOnlyWhileRunning_DryOrStoppedHides()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            Patch(OreType.Iron, T);
            var d = BurnerDrill.Make(T, 0);
            Chest.Make(d.OutTile);
            Run(1f); Ring1Visits.SyncMachines();
            Assert.AreEqual(0, Heat.Points.FindAll(p => p.name == Ring1Visits.MachinePoint).Count, "no coal: not running, no heat number");

            d.Take(OreType.Coal, T); Run(1f); Ring1Visits.SyncMachines();
            Assert.IsTrue(d.Running);
            Assert.AreEqual(Knobs.Get("ring1_heat_drill", 15f), Heat.Points.Find(p => p.name == Ring1Visits.MachinePoint).heat, "running: 15");

            Run(30f); Ring1Visits.SyncMachines();
            Assert.IsFalse(d.Running, "one coal is about 27 s");
            Assert.AreEqual(0, Heat.Points.FindAll(p => p.name == Ring1Visits.MachinePoint).Count, "run dry: hidden again");

            var sm = Smelter.Make(T + new Vector2Int(10, 0), 0);
            Ring1Visits.SyncMachines();
            Assert.AreEqual(0, Heat.Points.FindAll(p => p.name == Ring1Visits.MachinePoint).Count, "an idle smelter gives off nothing");
            Ring1VisitsTests.Running(sm); Ring1Visits.SyncMachines();
            Assert.AreEqual(Knobs.Get("ring1_heat_smelter", 5f), Heat.Points.Find(p => p.name == Ring1Visits.MachinePoint).heat, "a working smelter: 5");
        }
    }
}
