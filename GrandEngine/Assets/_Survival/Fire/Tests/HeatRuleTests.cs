using NUnit.Framework;

namespace GE.Survival.Fire.Tests
{
    // HEAT-1 step 1: the temperature rule, read from Tables/materials.csv
    public class HeatRuleTests
    {
        static MaterialHeat Rock => HeatRule.Of("rock");

        [Test]
        public void RockHasItsHeatCellsAndWoodItsFireRange()
        {
            var r = Rock;
            Assert.IsTrue(r.Known, "rock's heat cells are set");
            Assert.AreEqual(790f, r.HoldsJkgK, 0f); Assert.AreEqual(40f, r.TakesWm2K, 0f); Assert.AreEqual(10f, r.LosesWm2K, 0f); Assert.AreEqual(2600f, r.KgM3, 0f);
            Assert.AreEqual(600f, HeatRule.At("wood", "fire_low", -1f), 0f);
            Assert.AreEqual(900f, HeatRule.At("wood", "fire_high", -1f), 0f);
            Assert.AreEqual(-1f, HeatRule.At("wood", "melt", -1f), 0f, "a temperature not in the row: the given number");
            Assert.IsFalse(HeatRule.Of("ore").Known, "an unset row is not known, never 0");
            Assert.IsFalse(HeatRule.Of("no_such_material").Known);
        }

        [Test]
        public void FireTemperatureMovesWithinTheRowsRange()
        {
            Assert.AreEqual(0f, HeatRule.FireC(0f, 600f, 900f, 30f), 0f, "no fire, no temperature");
            Assert.AreEqual(600f, HeatRule.FireC(1e-4f, 600f, 900f, 30f), 0.01f);
            Assert.AreEqual(750f, HeatRule.FireC(15f, 600f, 900f, 30f), 0.01f);
            Assert.AreEqual(900f, HeatRule.FireC(30f, 600f, 900f, 30f), 0.01f);
            Assert.AreEqual(900f, HeatRule.FireC(300f, 600f, 900f, 30f), 0.01f, "the row's high is its high");
            Assert.AreEqual(1350f, HeatRule.FireC(30f, 600f, 900f, 30f, 1.5f), 0.01f, "what is round it raises it (not built: 1 today)");
        }

        [Test]
        public void ExposureIsFullTouchingAndFallsWithDistanceSquared()
        {
            Assert.AreEqual(1f, HeatRule.Exposure(0.2f, 0.5f)); Assert.AreEqual(1f, HeatRule.Exposure(0.5f, 0.5f));
            Assert.AreEqual(0.25f, HeatRule.Exposure(1f, 0.5f), 1e-6f); Assert.AreEqual(0.0625f, HeatRule.Exposure(2f, 0.5f), 1e-6f);
            Assert.AreEqual(0f, HeatRule.Exposure(1f, 0f));
        }

        [Test]
        public void AStoneInTheFlamesSettlesBetweenFireAndAirAndTakesMinutes()
        {
            var r = Rock; float kg = 2f;
            float to = HeatRule.Settles(r, 750f, 1f, -10f);
            Assert.AreEqual((40f * 750f + 10f * -10f) / 50f, to, 0.01f);
            float tau = HeatRule.TimeS(r, kg, 1f);
            Assert.That(tau, Is.InRange(5f * 60f, 30f * 60f), "a cobble in the flames: minutes, not seconds or hours");
            float cool = HeatRule.TimeS(r, kg, 0f);
            Assert.That(cool, Is.InRange(30f * 60f, 3f * 3600f), "out of the fire it keeps warm for about an hour");
            float c = HeatRule.Step(-10f, r, kg, 750f, 1f, -10f, tau);
            Assert.AreEqual(to + (-10f - to) * UnityEngine.Mathf.Exp(-1f), c, 0.05f, "one time constant: 63 % of the way");
        }

        [Test]
        public void OneLongStepIsManyShortOnes()
        {
            var r = Rock; float a = 5f, b = 5f;
            a = HeatRule.Step(a, r, 2f, 750f, 0.4f, -15f, 600f);
            for (int i = 0; i < 600; i++) b = HeatRule.Step(b, r, 2f, 750f, 0.4f, -15f, 1f);
            Assert.AreEqual(a, b, 0.01f);
        }

        [Test]
        public void ItOnlyCoolsWithNoSourceAndNeverPassesTheAir()
        {
            var r = Rock; float c = 300f;
            for (int i = 0; i < 48; i++) { float n = HeatRule.Step(c, r, 2f, 0f, 0f, -20f, 600f); Assert.Less(n, c); Assert.Greater(n, -20f); c = n; }
            Assert.AreEqual(-20f, HeatRule.Step(300f, r, 2f, 0f, 0f, -20f, 1e7f), 0.01f);
        }

        [Test]
        public void AnUnknownMaterialKeepsItsTemperature()
        {
            Assert.AreEqual(42f, HeatRule.Step(42f, HeatRule.Of("ore"), 2f, 750f, 1f, -10f, 600f));
            Assert.AreEqual(42f, HeatRule.Step(42f, Rock, 0f, 750f, 1f, -10f, 600f), "no weight: nothing to heat");
        }

        [Test]
        public void AwayItChargesUntilTheFireDiedThenCoolsFromThatMoment()
        {
            var r = Rock; float air = -15f;
            float diedAfter = 1800f, away = 5400f;
            float charged = HeatRule.Step(air, r, 2f, 750f, 1f, air, diedAfter);
            float expect = HeatRule.Step(charged, r, 2f, 0f, 0f, air, away - diedAfter);
            Assert.AreEqual(expect, HeatRule.Away(air, r, 2f, 750f, 1f, air, diedAfter, away), 0.01f);
            Assert.AreEqual(charged, HeatRule.Away(air, r, 2f, 750f, 1f, air, diedAfter, diedAfter), 0.01f, "back the moment it died");
            Assert.AreEqual(HeatRule.Step(air, r, 2f, 750f, 1f, air, 600f), HeatRule.Away(air, r, 2f, 750f, 1f, air, 1e9f, 600f), 0.01f, "still burning when he is back: it charged the whole time");
        }

        [Test]
        public void AreaIsABallsOfItsWeight()
        {
            float a = HeatRule.AreaM2(2f, 2600f); // 0.77 L, r 5.7 cm
            Assert.AreEqual(0.0405f, a, 0.001f);
            Assert.AreEqual(0f, HeatRule.AreaM2(0f, 2600f));
        }

        [Test]
        public void TheCatchingStepIsWoodsOldLineToTheLastBit()
        {
            var r = new System.Random(7);
            float F() => (float)(r.NextDouble() * 4.0 - 1.0);
            for (int k = 0; k < 20000; k++)
            {
                float h = UnityEngine.Mathf.Abs(F()), q = F() * 3f, self = F(), cool = UnityEngine.Mathf.Abs(F()), cap = 0.5f + UnityEngine.Mathf.Abs(F()) * 40f, dt = 0.1f, snow = UnityEngine.Mathf.Abs(F()), cover = UnityEngine.Mathf.Abs(F());
                float share = 0.12f;
                Assert.AreEqual(UnityEngine.Mathf.Max(0f, h + (q - cool * h) * dt / cap), HeatRule.Catching(h, q, cool, cap, dt), "the plain step, input " + k);
                Assert.AreEqual(UnityEngine.Mathf.Max(0f, h + (q + self - cool * h - snow * share - cover) * dt / cap), HeatRule.Catching(h, q, self, cool, cap, dt, snow, share, cover), "the ember step, input " + k);
            }
        }
    }
}
