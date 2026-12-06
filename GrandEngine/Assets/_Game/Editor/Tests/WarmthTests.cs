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
        [TearDown] public void Down() { Warmth.Reset(); Fight.ClearPending(); Grid.Clear(); Knobs.Reload(); FreshStatics.End(); }

        static void Run(float s) { for (float t = 0f; t < s; t += Dt) Warmth.Step(Dt); }
        static void Smelters(int n) { for (int i = 0; i < n; i++) Grid.Register(new Smelter { origin = new Vector2Int(i * 3, 0), kind = BKind.Smelter }); }

        [Test]
        public void NoMachines_NoRaid_In30SimMinutes()
        {
            Run(30f * 60f);
            Assert.IsTrue(Warmth.SumpPlaced, "the Sump stands from the start");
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
            Knobs.Set("sump_cost_siphon", 4f); Knobs.Set("sump_group", 1f); Knobs.Set("warmth_soak_per_min", 0f);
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
        public void TheSump_StaysOnTheMap_ReadFromLayoutMapHalf()
        {
            Knobs.Set("warmth_sump_m", 5000f); Knobs.Set("warmth_sump_bearing_deg", 45f);
            Warmth.PlaceSump();
            float lim = Layout.MapHalf - Knobs.Get("warmth_sump_edge_m", 10f);
            Assert.LessOrEqual(Mathf.Abs(Warmth.SumpPos.x), lim + 1e-3f); Assert.LessOrEqual(Mathf.Abs(Warmth.SumpPos.z), lim + 1e-3f);
            Knobs.Set("warmth_sump_m", 100f); Knobs.Set("warmth_sump_bearing_deg", 0f);
            Warmth.PlaceSump();
            Assert.AreEqual(100f, Warmth.SumpPos.z, 1e-3f, "the 100 m knob fits inside today's map");
        }

        [Test]
        public void Spread_NeverCreatesWarmth()
        {
            Knobs.Set("warmth_soak_per_min", 0f); Knobs.Set("warmth_spread_per_s", 0.3f);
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
