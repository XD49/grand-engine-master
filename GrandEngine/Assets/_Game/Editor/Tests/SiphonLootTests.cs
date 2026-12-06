using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 push 2 (Systems: raid 1 what is at stake; Lead 12-06): the Siphon loot order is spills and chests -> the ORE half of the
    // Engine's twin tray (siphon_take_ore_tray) -> drill buffers -> loaded belts (siphon_rob_belts). Never the fuel chamber.
    public class SiphonLootTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Fight.Bites = 0; }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Raider.All.Clear(); Gleaner.All.Clear(); Grid.Clear(); Fight.Bites = 0; Power.Reset(); Knobs.Reload(); FreshStatics.End();
        }

        static EngineCore Engine(int ore, int coal)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make builds its look; an escaped Siphon's Destroy logs
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Grid.Clear();
            var e = EngineCore.Make();
            for (int i = 0; i < 200 && e.SiphonOre(out _); i++) { }
            for (int i = 0; i < coal; i++) e.AddFuel(OreType.Coal);
            for (int i = 0; i < ore; i++) e.AddFuel(OreType.Iron);
            return e;
        }

        static void Siphons(int n, float r) { for (int i = 0; i < n; i++) Gleaner.Make(Quaternion.Euler(0, i * 360f / n, 0) * Vector3.forward * r, 0, false, false, false); }

        // run, and note the most each Siphon ever carried
        static Dictionary<Raider, int> Run(float s)
        {
            var most = new Dictionary<Raider, int>();
            for (float t = 0f; t < s; t += 0.05f)
            {
                Raider.StepAll(0.05f);
                foreach (var r in Raider.All) most[r] = Mathf.Max(most.TryGetValue(r, out var m) ? m : 0, r.loot.Count);
            }
            return most;
        }

        [Test]
        public void OreTray_24Ore_6Siphons_RobbedBy8Each_FuelChamberUntouched()
        {
            Assert.AreEqual(1, Knobs.GetI("siphon_take_ore_tray", -1)); Assert.AreEqual(8, Knobs.GetI("siphon_carry", -1));
            var e = Engine(24, 10);
            Assert.AreEqual(24, e.SiphonOreLeft); int chamber = e.Count; float fuel = e.Fuel;
            Siphons(6, 35f);
            var most = Run(40f);
            Assert.AreEqual(0, e.SiphonOreLeft, "the ore half is robbed empty");
            int full = 0, sum = 0; foreach (var kv in most) { sum += kv.Value; if (kv.Value == 8) full++; Assert.LessOrEqual(kv.Value, 8, "a Siphon carries at most siphon_carry 8"); }
            Assert.GreaterOrEqual(full, 1, "a Siphon fills up to 8 (those arriving together share the rest)");
            Assert.AreEqual(24, sum, "all 24 taken, none twice");
            Assert.AreEqual(chamber, e.Count, "the fuel chamber count never changes");
            Assert.AreEqual(fuel, e.Fuel, 1e-4f, "the fuel value stays");
            Assert.AreEqual(0, Fight.Bites, "no Engine bite");
        }

        [Test]
        public void OreTray_KnobOff_TrayUntouched()
        {
            Knobs.Set("siphon_take_ore_tray", 0);
            var e = Engine(24, 10);
            Siphons(6, 35f);
            var most = Run(10f);
            Assert.AreEqual(24, e.SiphonOreLeft, "knob 0: the tray is untouched");
            foreach (var kv in most) Assert.AreEqual(0, kv.Value, "nothing else to steal: nothing taken");
        }

        [Test]
        public void Belts_LoadedTiles_AreRobbed()
        {
            Assert.AreEqual(1, Knobs.GetI("siphon_rob_belts", -1));
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var row = new List<BeltTile>();
            for (int x = 0; x < 6; x++) row.Add(BeltTile.Make(new Vector2Int(20 + x, 0), 1));
            foreach (var b in row) { var side = b.origin + Vector2Int.up; Assert.IsTrue(b.CanTake(OreType.Iron, side)); b.Take(OreType.Iron, side); }
            int onBelts() { int n = 0; foreach (var b in row) n += b.Count; return n; }
            Assert.AreEqual(6, onBelts());
            Siphons(2, 35f);
            var most = Run(30f);
            Assert.AreEqual(0, onBelts(), "the loaded belt tiles are robbed");
            int sum = 0; foreach (var kv in most) sum += kv.Value;
            Assert.AreEqual(6, sum, "all 6 belt items taken");
        }
    }
}
