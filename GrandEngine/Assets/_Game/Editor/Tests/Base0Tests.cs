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
            world = new GameObject("test world");
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Kill(); if (world) Object.DestroyImmediate(world);
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject); Gleaner.All.Clear(); Raider.PackReset(); Ruin.ClearAll();
            Raider.All.Clear(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            FreshStatics.End();
        }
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
            Assert.AreEqual(0f, Knobs.Get("ring1_start_plain", -1f), "ships off"); Assert.IsFalse(Ring1.Plain);
            Assert.AreEqual(300f, Ring1.StartFuelS, 1e-3f);
            Knobs.Set("ring1_start_plain", 1); Assert.IsTrue(Ring1.Plain);
            Ring1.OnForTest = 0; Assert.IsFalse(Ring1.Plain, "only under ring 1");
        }

        [Test]
        public void PlainStart_HeatAtTheStartPoint_GoneWhenTheFuelIsOut()
        {
            Knobs.Set("ring1_start_plain", 1);
            Ring1.Build(world.transform);
            var h = HomeHeat.I; Assert.IsNotNull(h, "the first heat source is a building at the start");
            Assert.IsTrue(h.Lit, "lit from the first second"); Assert.AreEqual(300f, h.FuelS, 0.01f, "ring1_start_fuel_s of fuel, not the old 10 coal");
            Assert.AreEqual(2, h.Coal, "300 s at 120 s a coal: two waiting, one burning with 60 s left"); Assert.AreEqual(60f, h.burnLeft, 0.01f);
            Assert.AreEqual(1, HomePoints, "one point in the one heat field");
            Assert.IsTrue(Heat.WarmAt(Ring1.HomeHeatPos + Vector3.right * 2f), "warm by the fire"); Assert.IsTrue(Heat.WarmAt(Ring1.WakePos), "you wake in its warmth");
            Assert.Less((Ring1.BunkPos - Ring1.HomeHeatPos).magnitude, Ring1.HomeWarmM, "the bunk stands beside it, inside its warmth");
            Assert.IsNotNull(world.transform.Find("Ring1Base/Bunk"), "the bunk is there");

            Run(290f); Assert.IsTrue(h.Lit, "290 s: still burning"); Assert.AreEqual(0, h.Coal);
            Run(15f); Assert.IsFalse(h.Lit, "just past 300 s: out"); Assert.AreEqual(0, HomePoints, "its point has left the field");
            Assert.IsFalse(Heat.WarmAt(Ring1.HomeHeatPos + Vector3.right * 5f), "cold where the fire was warm");
            Assert.IsTrue(Heat.WarmAt(Ring1.BunkPos), "only the bunk's own small spot is left");
        }

        [Test]
        public void KnobOff_TheHomeFireStartsAsBefore()
        {
            Ring1.Build(world.transform);
            Assert.AreEqual(9, HomeHeat.I.Coal, "10 coal: one burning, nine waiting"); Assert.AreEqual(Knobs.Get("ring1_home_burn_s", 0f), HomeHeat.I.burnLeft, 0.01f);
        }

        [Test]
        public void PlainStart_TheEngineIsOff_HoldsNoTiles_NoFooting()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // the engine's view makes materials in edit mode
            EngineCore.Make(); // knob off: as before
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
            Assert.AreEqual(150f, h.FuelS, 0.5f, "HARD-1: a fall costs half the fuel it has left"); Assert.IsTrue(h.Lit);
            var r = Ring1Enemy.Spawn(1, Ring1.HomeHeatPos + new Vector3(6f, 0f, 0f))[0];
            Assert.AreSame(h, Sides.Pick(r, Ring1Enemy.AggroM, Ring1Enemy.LoseM, null, true, true), "RAID-4: with no engine the heat source is the target");
        }
    }
}
