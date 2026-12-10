using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // S0-SNOW rules (not the feel): the cold number, the drift, tracks, the shovel, the fire.
    public class SnowTests
    {
        static GroundData Flat(int n, float cell, float snow)
        {
            var g = new GroundData(Vector2.zero, n, n, cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) g.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil);
            return g;
        }

        [Test]
        public void WindChillMatchesTheTable()
        {
            // the published index: -20 C in 30 km/h feels about -33
            Assert.AreEqual(-32.6f, Felt.WindChill(-20f, 30f / 3.6f), 0.3f);
            Assert.AreEqual(-10f, Felt.WindChill(-10f, 0.5f), 1e-4f, "no chill in still air");
            Assert.Less(Felt.WindChill(-15f, 15f), Felt.WindChill(-15f, 5f), "more wind, colder");
        }

        [Test]
        public void ShelterHeightAndFireMoveTheNumber()
        {
            var s = new FeltSettings(); var f = new FireSettings();
            var open = Felt.At(s, -15f, 10f, 0f, 0f, 0f);
            var sheltered = Felt.At(s, -15f, 10f, 0f, 1f, 0f);
            var high = Felt.At(s, -15f, 10f, 18f, 0f, 0f);
            var warm = Felt.At(s, -15f, 10f, 0f, 0f, Felt.FireHeat(f, 1.5f));
            Assert.Greater(sheltered.FeltC, open.FeltC + 5f, "shelter takes the wind off");
            Assert.Less(high.FeltC, open.FeltC - 3f, "the rim is colder than the floor");
            Assert.Greater(warm.FeltC, open.FeltC + 15f, "a fire at 1.5 m warms a lot");
            Assert.AreEqual(0f, Felt.FireHeat(f, f.heatReach + 0.1f));
            Assert.Greater(Felt.FireHeat(f, 1f), Felt.FireHeat(f, 3f));
        }

        [Test]
        public void MeltRingGrowsWithBurnTimeUpToItsCap()
        {
            var f = new FireSettings();
            Assert.AreEqual(f.startRadius, Felt.MeltRadius(f, 0f), 1e-4f);
            Assert.Greater(Felt.MeltRadius(f, 600f), Felt.MeltRadius(f, 60f));
            Assert.AreEqual(f.maxRadius, Felt.MeltRadius(f, 1e7f), 1e-4f);
        }

        [Test]
        public void DriftKeepsSnowAndPilesItBehindAWall()
        {
            // a flat strip, wind toward +x, a wall across it in the middle; no snowfall
            var d = new DriftSim(60, 8, 1f); var s = new DriftSettings { carryPerMs3 = 1e-5f };
            for (int k = 0; k < d.Snow.Length; k++) d.Snow[k] = 0.3f;
            for (int j = 0; j < d.Nz; j++) { int w = d.Index(30, j); d.Blocked[w] = true; d.ObstacleTop[w] = 2f; d.Snow[w] = 0f; }
            d.FinishGround();
            double before = d.TotalSnow();
            for (int k = 0; k < 40; k++) d.Step(s, 30f, Vector2.right, 15f, 0f);
            double after = d.TotalSnow();
            Assert.AreEqual(before, after + d.LostOffEdge, before * 1e-3, "snow is moved, not made or lost (except off the edge)");
            float lee = 0f, open = 0f, front = 0f;
            for (int j = 0; j < d.Nz; j++) { lee += d.Snow[d.Index(31, j)] + d.Snow[d.Index(32, j)] + d.Snow[d.Index(33, j)]; front += d.Snow[d.Index(27, j)] + d.Snow[d.Index(28, j)] + d.Snow[d.Index(29, j)]; open += 3f * d.Snow[d.Index(45, j)]; }
            Assert.Greater(lee, front, "the lee pile is bigger than the one in front");
            Assert.Greater(lee, open + 0.3f * d.Nz, "deeper just behind the wall than in the open");
            Assert.Less(d.Snow[d.Index(2, 3)], 0.3f, "the upwind edge is scoured");
        }

        [Test]
        public void SnowSlidesOffWhatIsTooSteep()
        {
            var d = new DriftSim(10, 3, 1f); var s = new DriftSettings { reposeDeg = 38f };
            d.Snow[d.Index(5, 1)] = 5f; d.FinishGround();
            for (int k = 0; k < 50; k++) d.Step(s, 1f, Vector2.right, 0f, 0f);
            Assert.Less(d.Snow[d.Index(5, 1)], 2f, "a 5 m column spreads out");
            Assert.AreEqual(5f, (float)d.TotalSnow(), 1e-3f);
        }

        [Test]
        public void FootprintsPressAndNewSnowFillsThem()
        {
            var g = Flat(41, 0.5f, 0.4f); var f = new SnowField(g, 2); var t = new TrackSettings();
            float pressed = f.Press(t, 10f, 10f);
            Assert.Greater(pressed, 0.15f, "a footprint in 40 cm of snow");
            float inTrack = f.DepthAt(10f, 10f);
            // an hour of light snow, no wind
            var s = new DriftSettings();
            for (int k = 0; k < 20; k++) f.Step(s, t, 180f, Vector2.right, 0f, 0.05f / 3600f);
            float fresh = f.DepthAt(4f, 4f) - 0.4f, filled = f.DepthAt(10f, 10f) - inTrack;
            Assert.Greater(filled, fresh * 1.5f, "the track fills faster than open snow rises");
        }

        [Test]
        public void ShovelMovesSnowWithoutLosingIt()
        {
            var g = Flat(41, 0.5f, 0.5f); var f = new SnowField(g, 2);
            double before = f.Total();
            float vol = f.Scoop(10f, 10f, 0.6f, 0.6f); f.Pile(11.4f, 10f, 0.8f, vol);
            Assert.Less(f.DepthAt(10f, 10f), 0.25f);
            Assert.Greater(f.DepthAt(11.4f, 10f), 0.6f);
            Assert.AreEqual(before, f.Total(), before * 1e-4);
        }

        [Test]
        public void TheSnowLayerIsWrittenAsAnEditNotIntoTheBase()
        {
            var g = Flat(41, 0.5f, 0.5f); var f = new SnowField(g, 2);
            f.Melt(10f, 10f, 1f, 1f); f.WriteAround(10f, 10f, 1f);
            g.Nearest(10f, 10f, out int i, out int j);
            Assert.AreEqual(0f, g.SnowAt(i, j), 1e-4f, "melted to the ground");
            Assert.AreEqual(0.5f, g.BaseSnowAt(i, j), 1e-4f, "the generated snow is untouched");
            Assert.IsTrue(g.Edits.Count > 0);
        }
    }
}
