using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C2-A "Warmth brings them": no machines no raid; N smelters give the expected warmth; the Sump sends a Siphon
    // when it has sump_cost_siphon; spread moves warmth and never makes it.
    public class WarmthTests
    {
        const float Dt = 0.05f;
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Warmth.Reset(); Fight.ClearPending();
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Knobs.Set("raid_source", 1f);
        }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset();
            Warmth.Reset(); Fight.ClearPending(); Grid.Clear(); Knobs.Reload(); FreshStatics.End();
        }

        static void Run(float s) { for (float t = 0f; t < s; t += Dt) Warmth.Step(Dt); }
        static void Smelters(int n) { for (int i = 0; i < n; i++) Grid.Register(new Smelter { origin = new Vector2Int(i * 3, 0), kind = BKind.Smelter }); }

        [Test]
        public void NoMachines_NoRaid_In30SimMinutes()
        {
            Run(30f * 60f);
            Assert.AreEqual(0f, Warmth.Added); Assert.AreEqual(0, Warmth.LiveCells);
            Assert.AreEqual(0, Warmth.Raids); Assert.AreEqual(0, Warmth.Sent); Assert.AreEqual(0, Fight.PendingRaiders);
        }

        [Test]
        public void NSmelters_GiveTheExpectedWarmth()
        {
            Smelters(5); Warmth.Working = b => b.kind == BKind.Smelter;
            Knobs.Set("warmth_rate_smelter", 2f); Knobs.Set("warmth_spread_per_s", 0f); Knobs.Set("warmth_soak_per_min", 0f);
            Run(60f * 3f);
            float want = 5 * 2f * 3f; // 5 smelters x 2 a minute x 3 minutes
            Assert.AreEqual(want, Warmth.Added, want * 0.01f);
            Assert.AreEqual(want, Warmth.Total, want * 0.01f, "no spread, no soak: it all stays in the smelters' cells");
            // with spread and soak on, nothing is lost or made: added = held + soaked + reached the Sump
            Warmth.Reset(); Smelters(0); Warmth.Working = b => b.kind == BKind.Smelter; Knobs.Reload(); Knobs.Set("raid_source", 1f);
            Run(60f * 3f);
            Assert.AreEqual(Warmth.Added, Warmth.Total + Warmth.Soaked + Warmth.Absorbed, Warmth.Added * 0.001f);
        }

        [Test]
        public void TheSump_SendsASiphon_WhenItHasFour()
        {
            Knobs.Set("sump_cost_siphon", 4f); Knobs.Set("sump_group", 1f); Knobs.Set("warmth_soak_per_min", 0f); Knobs.Set("sump_store_max", 100f);
            Warmth.PlaceSump();
            Warmth.Add(Warmth.SumpPos, 3.9f); Warmth.Step(Dt);
            Assert.AreEqual(0, Warmth.Sent, "3.9 is not enough");
            Assert.AreEqual(3.9f, Warmth.Stored, 1e-3f);
            Warmth.Add(Warmth.SumpPos, 0.2f); Warmth.Step(Dt);
            Assert.AreEqual(1, Warmth.Sent); Assert.AreEqual(1, Warmth.Raids);
            Assert.AreEqual(1, Fight.PendingRaiders, "a Siphon is on its way from the Sump");
            Assert.AreEqual(0.1f, Warmth.Stored, 1e-3f);
        }

        [Test]
        public void TheSump_OutsideTheSpawnRing_OnTheMap_OffBuildings()
        {
            float gap = Knobs.Get("warmth_sump_ring_gap_m", 10f);
            Knobs.Set("warmth_sump_m", 5000f); Knobs.Set("warmth_sump_bearing_deg", 45f);
            Warmth.PlaceSump();
            float lim = Layout.MapHalf - Knobs.Get("warmth_sump_edge_m", 10f);
            Assert.LessOrEqual(Mathf.Abs(Warmth.SumpPos.x), lim + 1e-3f); Assert.LessOrEqual(Mathf.Abs(Warmth.SumpPos.z), lim + 1e-3f);
            // a small map (map half 60): the Sump stays outside the spawn ring, even past the map edge
            Knobs.Set("map_half_m", 60f); Knobs.Set("warmth_sump_m", 30f); Knobs.Set("warmth_sump_bearing_deg", 0f);
            Warmth.PlaceSump();
            Assert.GreaterOrEqual(Warmth.SumpPos.magnitude, Fight.EdgeFar + gap - 1e-3f, "outside the 57 m ring");
            // a building on the spot: it steps outward until its square is free
            Knobs.Reload(); Knobs.Set("raid_source", 1f); Knobs.Set("warmth_sump_bearing_deg", 0f); // PF-7: the default is random
            float r0 = Mathf.Max(100f, Fight.EdgeFar + gap);
            var w = new Wall { origin = new Vector2Int(0, Mathf.RoundToInt(r0)), kind = BKind.Wall }; Grid.Register(w);
            Warmth.PlaceSump();
            Assert.Greater(Warmth.SumpPos.z, r0, "moved outward off the building");
            int h = Mathf.CeilToInt(Knobs.Get("warmth_sump_clear_m", 5f)), px = Mathf.RoundToInt(Warmth.SumpPos.x), pz = Mathf.RoundToInt(Warmth.SumpPos.z);
            for (int x = px - h; x <= px + h; x++) for (int z = pz - h; z <= pz + h; z++) Assert.IsFalse(Grid.map.ContainsKey(new Vector2Int(x, z)), "its square is free");
        }

        [Test]
        public void ABurstOfWarmth_OneRaidOfAGroup_TheNextOnlyWhenTheFirstIsGone()
        {
            Knobs.Set("warmth_soak_per_min", 0f);
            Warmth.PlaceSump();
            Warmth.Add(Warmth.SumpPos, 10000f); Warmth.Step(Dt);
            Assert.AreEqual(1, Warmth.Raids); Assert.AreEqual(6, Fight.PendingRaiders, "exactly sump_group");
            Assert.LessOrEqual(Warmth.Stored, 48f); Assert.Greater(Warmth.Lost, 9000f, "over the store cap is lost");
            for (int i = 0; i < 200; i++) Warmth.Step(Dt);
            Assert.AreEqual(1, Warmth.Raids, "no second raid while the first is still out");
            Assert.AreEqual(6, Warmth.Waiting, "the next group waits");
            Fight.ClearPending(); // they spawned:
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var g = Gleaner.Make(new Vector3(0f, 0f, 60f), 0, false, false); g.raider = true; g.r.fromSump = true;
            Warmth.Step(Dt);
            Assert.AreEqual(1, Warmth.Raids, "one of them is alive");
            g.r.dead = true;
            Warmth.Step(Dt);
            Assert.AreEqual(2, Warmth.Raids, "the first is gone: the next leaves");
            Assert.AreEqual(6, Fight.PendingRaiders);
        }

        [Test]
        public void NoiseSource_BrutesAndHuntersStillSpawn_WarmthSourceTheyAreOff()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("raid_source", 0f);
            Fight.SpawnNow(new Vector3(0f, 0f, 50f), true, false); Fight.SpawnNow(new Vector3(5f, 0f, 50f), false, true);
            Assert.AreEqual(2, Object.FindObjectsByType<Gleaner>().Length, "raid_source 0: a Knocker and a Kindler spawn as before");
            Knobs.Set("raid_source", 1f);
            Fight.SpawnNow(new Vector3(0f, 0f, 60f), true, false); Fight.SpawnNow(new Vector3(5f, 0f, 60f), false, true);
            Assert.AreEqual(2, Object.FindObjectsByType<Gleaner>().Length, "warmth: off by enemy_*_on 0");
        }

        [Test]
        public void Spread_NeverCreatesWarmth()
        {
            Knobs.Set("warmth_soak_per_min", 0f); Knobs.Set("warmth_spread_per_s", 0.3f); Knobs.Set("warmth_spread_min", 0.001f);
            Warmth.PlaceSump();
            Warmth.Add(new Vector3(-200f, 0f, -200f), 50f); Warmth.Add(new Vector3(-150f, 0f, -230f), 20f); // far from the Sump
            float prev = Warmth.Total;
            for (int i = 0; i < 4000; i++)
            {
                Warmth.Step(Dt);
                float now = Warmth.Total;
                Assert.LessOrEqual(now, prev + 1e-3f, $"step {i}: the total grew");
                prev = now;
            }
            Assert.Greater(Warmth.LiveCells, 20, "it did spread");
            Assert.AreEqual(70f, Warmth.Total + Warmth.Soaked + Warmth.Absorbed, 0.05f, "everything is held, soaked (dust) or at the Sump");
        }
    }
}
