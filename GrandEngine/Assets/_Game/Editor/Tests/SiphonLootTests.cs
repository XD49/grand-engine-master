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
            // C2-B: off by default (trays gone); the old rule still works
            Knobs.Set("siphon_take_ore_tray", 1f); Assert.AreEqual(8, Knobs.GetI("siphon_carry", -1));
            var e = Engine(24, 10);
            Assert.AreEqual(24, e.SiphonOreLeft); int chamber = e.Count; float fuel = e.Fuel;
            Siphons(6, 35f);
            var most = Run(40f);
            Assert.AreEqual(0, e.SiphonOreLeft, "the ore half is robbed empty");
            int got = 0, sum = 0; foreach (var kv in most) { sum += kv.Value; if (kv.Value > 0) got++; Assert.LessOrEqual(kv.Value, 8, "a Siphon carries at most siphon_carry 8"); }
            // PF-7 item 7: none swings on the far wall of the Engine any more, so they reach the tray together and share it
            // (before, the stuck ones came late and one early Siphon filled up to 8)
            Assert.GreaterOrEqual(got, 3, "the Siphons from round the Engine reach the tray: got " + got);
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
        public void NearestLootFirst_AnyKind_ABeltBeforeAFarSpill()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var spill = Spill.MakeAt(new Vector3(-30f, 0f, 0f), OreType.Iron, 8); // far
            var belt = BeltTile.Make(new Vector2Int(28, 0), 1);
            belt.Take(OreType.Iron, belt.origin + Vector2Int.up);
            Gleaner.Make(new Vector3(35f, 0f, 0f), 0, false, false, false);
            for (float t = 0f; t < 4f && belt.Count > 0; t += 0.05f) Raider.StepAll(0.05f);
            Assert.AreEqual(0, belt.Count, "the nearest loot (a belt) goes first");
            Assert.AreEqual(8, spill.ore.Count, "the far spill is untouched so far (no fixed order between kinds)");
            Object.DestroyImmediate(spill.gameObject); Spill.All.Clear();
        }

        [Test]
        public void NoLootLeft_EmptySiphonsWreckTheNearestBuilding_ThenTheNext()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Assert.AreEqual(1, Knobs.GetI("siphon_wreck_when_empty", -1));
            var near = new Chest { origin = new Vector2Int(20, 0) }; Grid.Register(near); // empty: no loot, a factory building
            var far = new Chest { origin = new Vector2Int(20, 12) }; Grid.Register(far);
            Gleaner.Make(new Vector3(32f, 0f, 0f), 0, false, false, false);
            Gleaner.Make(new Vector3(32f, 0f, 2f), 0, false, false, false);
            bool seenWreck = false;
            for (float t = 0f; t < 200f && (near.Alive && !near.wrecked || far.Alive && !far.wrecked); t += 0.05f)
            {
                Raider.StepAll(0.05f); Cmds.ApplyAll();
                foreach (var r in Raider.All) { Assert.IsFalse(r.idle && (near.Alive && !near.wrecked), "with a building left it does not wait"); seenWreck |= r.wrecking; }
            }
            Assert.IsTrue(seenWreck, "the empty Siphons turn on the factory");
            Assert.IsTrue(!near.Alive || near.wrecked, "the nearest building is wrecked");
            Assert.IsTrue(!far.Alive || far.wrecked, "then the next");
            for (float t = 0f; t < 1.7f; t += 0.05f) Raider.StepAll(0.05f);
            foreach (var r in Raider.All) Assert.IsTrue(r.fleeing || r.dead, "every building gone: home");
            Assert.AreEqual(0, Fight.Bites, "never the Engine itself");
        }

        [Test]
        public void Wrecker_StaysUntilKilled_NoAgeOut_AndSystemsNumbers()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Assert.AreEqual(5f, Knobs.Get("siphon_wreck_dmg", -1f)); Assert.AreEqual(2.5f, Knobs.Get("siphon_wreck_period_s", -1f));
            Assert.AreEqual(3, Knobs.GetI("raid_held_wrecked", -1));
            Assert.AreEqual(150f, Fight.HpOf(BKind.Chest)); Assert.AreEqual(400f, Fight.HpOf(BKind.Turret)); Assert.AreEqual(350f, Fight.HpOf(BKind.Wall)); // C2-B [memory]
            Assert.AreEqual(100f, Fight.HpOf(BKind.Belt)); Assert.AreEqual(80f, Fight.HpOf(BKind.Inserter));
            Assert.AreEqual(200f, Fight.HpOf(BKind.Drill)); Assert.AreEqual(200f, Fight.HpOf(BKind.Smelter));
            var c = new Chest { origin = new Vector2Int(20, 0) }; Grid.Register(c);
            var r = Gleaner.Make(new Vector3(24f, 0f, 0f), 0, false, false, false).r;
            for (float t = 0f; t < 2f; t += 0.05f) Raider.StepAll(0.05f); // no Cmds.ApplyAll: the chest never breaks
            Assert.IsTrue(r.wrecking);
            typeof(Raider).GetField("age", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(r, 200f); // past the 150 s raid age-out
            for (float t = 0f; t < 3f; t += 0.05f) Raider.StepAll(0.05f);
            Assert.IsFalse(r.fleeing, "a wrecker stays until killed");
            Assert.IsTrue(r.wrecking);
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
