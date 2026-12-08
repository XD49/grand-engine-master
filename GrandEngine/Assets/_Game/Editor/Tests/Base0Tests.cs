using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // BASE-0 (ring1_start_plain, ships 0): ring 1 starts on plain snow. No engine in the world, one first heat source lit with
    // ring1_start_fuel_s of fuel, the bunk beside it. The rest of ring 1 must not need the engine.
    public class Base0Tests
    {
        const float Dt = 0.05f;
        GameObject world;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Kill(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ruin.ClearAll();
            world = new GameObject("test world"); Ring1.SavedPlain = -1;
            Ring1Save.PathForTest = System.IO.Path.Combine(System.IO.Path.GetFullPath("Temp"), "base0_test_save.json"); DropSave();
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Kill(); if (world) Object.DestroyImmediate(world);
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject); Gleaner.All.Clear(); Raider.PackReset(); Ruin.ClearAll();
            Raider.All.Clear(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            Ring1.SavedPlain = -1; DropSave(); Ring1Save.PathForTest = null;
            FreshStatics.End();
        }
        static void DropSave() { if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest); }
        static void Kill()
        {
            if (!EngineCore.I) { EngineCore.I = null; return; }
            var e = EngineCore.I; if (e.View && e.View.ring) Object.DestroyImmediate(e.View.ring.gameObject);
            Object.DestroyImmediate(e.gameObject); EngineCore.I = null;
        }
        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static int HomePoints => Heat.Points.FindAll(p => p.name == HomeHeat.PointNameC).Count;

        [Test]
        public void ItShipsOff()
        {
            Knobs.Set("ring1_start_plain", 0); Assert.IsFalse(Ring1.Plain); // (sets its own knob: the suite is green with the knob on too)
            Assert.AreEqual(90f, Ring1.StartFuelS, 1e-3f); Assert.AreEqual(40f, Ring1.PlainBurnS, 1e-3f);
            Knobs.Set("ring1_start_plain", 1); Assert.IsTrue(Ring1.Plain);
            Ring1.OnForTest = 0; Assert.IsFalse(Ring1.Plain, "only under ring 1");
        }

        [Test]
        public void PlainStart_HeatAtTheStartPoint_GoneWhenTheFuelIsOut()
        {
            Knobs.Set("ring1_start_plain", 1);
            Ring1.Build(world.transform);
            var h = HomeHeat.I; Assert.IsNotNull(h, "the first heat source is a building at the start");
            Assert.IsTrue(h.Lit, "lit from the first second"); Assert.AreEqual(90f, h.FuelS, 0.01f, "ring1_start_fuel_s of fuel, not the old 10 coal");
            Assert.AreEqual(40f, h.StoveBurnS, 1e-3f, "BASE-0b: a coal burns ring1_plain_burn_s on a plain start");
            Assert.AreEqual(2, h.Coal, "90 s at 40 s a coal: two waiting, one burning with 10 s left"); Assert.AreEqual(10f, h.burnLeft, 0.01f);
            Assert.AreEqual(1, HomePoints, "one point in the one heat field");
            Assert.IsTrue(Heat.WarmAt(Ring1.HomeHeatPos + Vector3.right * 2f), "warm by the fire"); Assert.IsTrue(Heat.WarmAt(Ring1.WakePos), "you wake in its warmth");
            Assert.Less((Ring1.BunkPos - Ring1.HomeHeatPos).magnitude, Ring1.HomeWarmM, "the bunk stands beside it, inside its warmth");
            Assert.IsNotNull(world.transform.Find("Ring1Base/Bunk"), "the bunk is there");

            Run(85f); Assert.IsTrue(h.Lit, "85 s: still burning"); Assert.AreEqual(0, h.Coal);
            Run(10f); Assert.IsFalse(h.Lit, "just past 90 s: out"); Assert.AreEqual(0, HomePoints, "its point has left the field");
            Assert.IsFalse(Heat.WarmAt(Ring1.HomeHeatPos + Vector3.right * 5f), "cold where the fire was warm");
            Assert.IsTrue(Heat.WarmAt(Ring1.BunkPos), "only the bunk's own small spot is left");
        }

        [Test]
        public void KnobOff_TheHomeFireStartsAsBefore()
        {
            Knobs.Set("ring1_start_plain", 0);
            Ring1.Build(world.transform);
            Assert.AreEqual(9, HomeHeat.I.Coal, "10 coal: one burning, nine waiting"); Assert.AreEqual(Knobs.Get("ring1_home_burn_s", 0f), HomeHeat.I.burnLeft, 0.01f);
            Assert.AreEqual(120f, HomeHeat.I.StoveBurnS, 1e-3f, "BASE-0b: today's start keeps its own burn time");
        }

        [Test]
        public void PlainStart_TheEngineIsOff_HoldsNoTiles_NoFooting()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // the engine's view makes materials in edit mode
            Knobs.Set("ring1_start_plain", 0); EngineCore.Make(); // knob off: as before
            Assert.IsTrue(EngineCore.I.gameObject.activeSelf); Assert.IsFalse(EngineCore.Hidden);
            Assert.AreSame(EngineCore.I.Dock, Grid.At(Vector2Int.zero), "the engine holds its tiles");
            Kill(); Grid.Clear();

            Knobs.Set("ring1_start_plain", 1);
            EngineCore.Make();
            Assert.IsTrue(EngineCore.I, "its logic object is still there for the code that reads it");
            Assert.IsFalse(EngineCore.I.gameObject.activeSelf, "switched off: not drawn, not solid, silent"); Assert.IsTrue(EngineCore.Hidden);
            Assert.IsNull(Grid.At(Vector2Int.zero), "it holds no tiles"); Assert.IsNull(Grid.At(new Vector2Int(EngineCore.R, 0)));
            Assert.IsFalse(Gasket.On, "no footing and no barrier row round it");
            Assert.AreEqual(0f, Heat.RingHeat, "no free heat ring where the engine stood"); Assert.IsFalse(Heat.InRing(new Vector2Int(0, -EngineCore.R - 3)));
            int taps = 0; foreach (var t in Heat.TapPlaces()) taps++; Assert.AreEqual(0, taps, "no Tap places");
            Assert.AreEqual(Builder.ColdHereSays, Builder.ColdSays, "the cold refusal does not speak of an engine");
            for (int i = 0; i < 40; i++) EngineCore.I.SimTick(Dt); // the sim still steps it: nothing throws
        }

        [Test]
        public void PlainStart_AFallHalvesTheFirstFire_AndRaidersGoForIt()
        {
            Knobs.Set("ring1_start_plain", 1);
            Ring1.Build(world.transform);
            var h = HomeHeat.I; WarmthMeter.BurnHalf(WarmthMeter.FuelLoss);
            Assert.AreEqual(45f, h.FuelS, 0.5f, "HARD-1: a fall costs half the fuel it has left"); Assert.IsTrue(h.Lit);
            var r = Ring1Enemy.Spawn(1, Ring1.HomeHeatPos + new Vector3(6f, 0f, 0f))[0];
            Assert.AreSame(h, Sides.Pick(r, Ring1Enemy.AggroM, Ring1Enemy.LoseM, null, true, true), "RAID-4: with no engine the heat source is the target");
        }

        // BASE-0b: the save says whether the world began plain; a load follows the save, whatever the knob says now
        [Test]
        public void TheSaveRecordsPlain_AndALoadFollowsTheSave_NotTheKnob()
        {
            Knobs.Set("ring1_start_plain", 0); Assert.AreEqual(-1, Ring1Save.PeekPlain(), "no save: the knob decides");
            Knobs.Set("ring1_start_plain", 1); Ring1.Build(world.transform);
            Assert.IsTrue(Ring1Save.Capture().plain); Assert.IsTrue(Ring1Save.Save());
            Knobs.Set("ring1_start_plain", 0); Assert.IsFalse(Ring1.Plain, "the knob is back at 0");
            Ring1.SavedPlain = Ring1Save.PeekPlain(); // what Bootstrap.Build does first
            Assert.AreEqual(1, Ring1.SavedPlain); Assert.IsTrue(Ring1.Plain, "a plain world loads plain with the knob at 0");
            Assert.AreEqual(40f, HomeHeat.I.StoveBurnS, 1e-3f, "and keeps its own burn time");

            Ring1.SavedPlain = -1; Kill(); foreach (var b in new System.Collections.Generic.List<Building>(Grid.all)) if (b != null) Grid.Remove(b);
            Ring1.Build(world.transform); Assert.IsFalse(Ring1Save.Capture().plain); Assert.IsTrue(Ring1Save.Save()); // a world with the engine
            Knobs.Set("ring1_start_plain", 1); Assert.IsTrue(Ring1.Plain);
            Ring1.SavedPlain = Ring1Save.PeekPlain();
            Assert.AreEqual(0, Ring1.SavedPlain); Assert.IsFalse(Ring1.Plain, "an engine world loads with its engine with the knob at 1");
        }

        [Test]
        public void TheFireLight_DimsAsTheFuelRunsLow_AndIsOutWhenOut()
        {
            Assert.AreEqual(0f, Ring1.FireK(0f)); Assert.AreEqual(1f, Ring1.FireK(500f), 1e-4f); Assert.AreEqual(1f, Ring1.FireK(Knobs.Get("ring1_fire_light_low_s", 0f)), 1e-4f);
            float last = 0f; for (float s = 1f; s <= 60f; s += 1f) { float k = Ring1.FireK(s); Assert.GreaterOrEqual(k, last); last = k; }
            Assert.AreEqual(Knobs.Get("ring1_fire_light_low_share", 0f), Ring1.FireK(0.001f), 0.01f, "it never fades to nothing before the fire is out");
            Assert.AreEqual(8f, Knobs.Get("ring1_fire_light_m", 0f));
        }
    }
}
