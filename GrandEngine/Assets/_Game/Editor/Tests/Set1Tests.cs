using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SET-1 (Coder 3, Thursday evening's play): every building in the sack goes down by the one action (its hotbar key, the ghost,
    // left mouse = the SetDown command), the stove and the bunk too; the bunk's spot, the home stove and a cold-stopped machine survive a save.
    public class Set1Tests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from the start spot: the player's own base
        const float Dt = 0.25f;
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Start1.Saved = -1; Ring1.SavedPlain = -1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear(); Stove.Stoves.Clear(); HomeHeat.I = null;
            Raider.All.Clear(); Raider.PackReset(); Ring1Visits.Reset(); OrePatches.Clear(); Ruin.ClearAll(); Belts.Reset(); Sledge.All.Clear();
            System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); Quick.Reset();
            Knobs.Set("ring1_start_zero", 1); Start1.OnForTest = 1; Start1.Reset(); Knobs.Set("ring1_place_cold", 1f); Knobs.Set("ring1_place_as_building", 1f);
            Ring1Save.PathForTest = System.IO.Path.Combine(Application.temporaryCachePath, "ring1_save_set1.json");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            en = Engineer.Make(Grid.ToWorld(T)); Engineer.I = en;
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest);
            Ring1Save.PathForTest = null;
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; HomeHeat.I = null; Stove.Stoves.Clear();
            foreach (var r in Ruin.All.ToArray()) if (r) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Raider.All.Clear(); Raider.PackReset(); Grid.Clear(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear();
            OrePatches.Clear(); Ring1Visits.Reset(); Sledge.All.Clear(); Belts.Reset(); ColdLook.Kill();
            Start1.OnForTest = -1; Start1.Saved = -1; Start1.Reset(); Ring1.OnForTest = -1;
            Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Quick.Reset();
            FreshStatics.End();
        }
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }
        static void SetDownAt(OreType t, Vector2Int at) => Send(new Cmd { kind = CmdKind.SetDown, a = (int)t, tile = at });
        static float Flat(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.magnitude; }

        [Test]
        public void StoveAndBunk_WaitInTheSack_GoDownByTheOneAction()
        {
            en.Add(OreType.HomeStove); Start1.Step(en, 0.1f);
            Assert.IsNull(HomeHeat.I, "made: it waits in the sack, nothing drops where you stand");
            Assert.AreEqual(1, en.CountOf(OreType.HomeStove));
            foreach (var t in new[] { OreType.HomeStove, OreType.Bunk, OreType.Bench, OreType.FieldBurner, OreType.Campfire, OreType.FieldMast })
                Assert.IsTrue(SetDown.IsPocketBuilding(t), t + ": the one action");
            SetDown.Slot(en);
            int slot = System.Array.IndexOf(Quick.Slot, Item.Of(OreType.HomeStove));
            Assert.GreaterOrEqual(slot, 0, "a build-bar key");
            Assert.AreEqual($"{(slot + 1) % 10}: Stove", SetDown.Prompt(en), "the lean prompt: key and name");

            var at = T + new Vector2Int(2, 0);
            SetDownAt(OreType.HomeStove, at);
            Assert.IsNotNull(HomeHeat.I, "set down"); Assert.AreEqual(at, HomeHeat.I.origin, "where the player chose");
            Assert.AreEqual(0, en.CountOf(OreType.HomeStove)); Assert.IsNull(SetDown.Prompt(en), "nothing left to set down");
            en.Add(OreType.HomeStove);
            Assert.AreEqual(SetDown.OneStove, SetDown.Check(OreType.HomeStove, T + new Vector2Int(0, 2), en.transform.position, en));
            en.Take(OreType.HomeStove, 1);

            en.Add(OreType.Bunk); Start1.Step(en, 0.1f); Assert.IsFalse(Start1.BunkBuilt, "the bunk waits too");
            var bt = T + new Vector2Int(-2, 0);
            SetDownAt(OreType.Bunk, bt);
            Assert.IsTrue(Start1.BunkBuilt); Assert.Less(Flat(Ring1.BunkPos, Grid.ToWorld(bt)), 0.01f, "the bunk lies where it was set");
            Assert.AreEqual(0, en.CountOf(OreType.Bunk));
            GameState.Stock[(int)BKind.Chest] = 1;
            Assert.AreEqual("Tile is taken", Builder.Check(BKind.Chest, bt + new Vector2Int(0, 1), null, en.transform.position, 0, null), "nothing goes down on the bunk");
            en.Add(OreType.Campfire);
            Assert.AreEqual("Tile is taken", SetDown.Check(OreType.Campfire, bt, en.transform.position, en));
            Assert.IsNull(SetDown.Check(OreType.Campfire, bt + new Vector2Int(-1, 0), en.transform.position, en), "beside it is free");
        }

        [Test]
        public void Save_KeepsTheBunkSpot_TheHomeStove_AndAColdStoppedMachine()
        {
            en.Add(OreType.HomeStove); SetDownAt(OreType.HomeStove, T + new Vector2Int(2, 0));
            for (int i = 0; i < 4; i++) HomeHeat.I.Take(OreType.Coal, HomeHeat.I.origin);
            HomeHeat.I.Tick(0.1f); Assert.IsTrue(HomeHeat.I.Lit);
            en.Add(OreType.Bunk); SetDownAt(OreType.Bunk, T + new Vector2Int(-2, 0));
            var bunkAt = Ring1.BunkPos;
            Assert.Less(Flat(ColdRule.HomePos, HomeHeat.I.HeatPos), 0.01f, "home = the player's lit stove");
            Assert.Greater(Flat(ColdRule.HomePos, Ring1.HomeHeatPos), 20f, "not the start spot");

            var sAt = T + new Vector2Int(40, 0); // far out: cold
            var sm = Smelter.Make(sAt, 0);
            for (int i = 0; i < 10; i++) sm.Take(OreType.Iron, sm.origin);
            sm.Take(OreType.Coal, sm.origin); sm.Take(OreType.Coal, sm.origin);
            for (int i = 0; i < 40; i++) Sim.TickBuildings(Dt, true);
            Assert.IsTrue(ColdRule.Stopped(sm)); int ore = sm.oreN, fuel = sm.fuelN; float burn = sm.BurnLeft;

            var d = JsonUtility.FromJson<Ring1Save.Data>(JsonUtility.ToJson(Ring1Save.Capture()));
            Assert.IsTrue(d.bunkAtSet);

            Start1.Reset(); // a new game: the bunk spot forgotten, nothing made
            Assert.IsFalse(Start1.BunkBuilt);
            Assert.IsTrue(Ring1Save.Load(d));

            Assert.IsTrue(Start1.BunkBuilt, "the bunk"); Assert.Less(Flat(Ring1.BunkPos, bunkAt), 0.01f, "where it was set down");
            Assert.Less(Flat(Ring1.WakePos, bunkAt), 2f, "you wake at it");
            Assert.IsNotNull(HomeHeat.I); Assert.AreEqual(T + new Vector2Int(2, 0), HomeHeat.I.origin, "the stove where it was set");
            Assert.IsTrue(HomeHeat.I.Lit, "still burning");
            Assert.Less(Flat(ColdRule.HomePos, HomeHeat.I.HeatPos), 0.01f, "home still follows it");
            var sm2 = Grid.At(sAt) as Smelter; Assert.IsNotNull(sm2);
            Assert.IsTrue(ColdRule.Stopped(sm2), "still stopped by the cold");
            Assert.AreEqual(ore, sm2.oreN); Assert.AreEqual(fuel, sm2.fuelN); Assert.AreEqual(burn, sm2.BurnLeft, 1e-4f, "nothing lost, nothing moved on");
            for (int i = 0; i < 40; i++) Sim.TickBuildings(Dt, true);
            Assert.AreEqual(0, sm2.outN, "loaded cold: still nothing made");
        }

        [Test]
        public void OlderSave_NoBunkSpot_TheDefaultSpot()
        {
            var d = JsonUtility.FromJson<Ring1Save.Data>("{\"version\":1,\"zero\":1,\"bunk\":true}");
            Assert.IsFalse(d.bunkAtSet);
            Assert.IsTrue(Ring1Save.Load(d));
            Assert.IsTrue(Start1.BunkBuilt); Assert.IsFalse(Ring1.BunkAt.HasValue, "an older save: the default spot");
        }
    }
}
