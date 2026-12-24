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
        public void WindGrowthWithHeightIsCapped()
        {
            // COLD-H (Lead 12-16): 0.033 per 10 m doubles the wind at about 300 m; above that it stays x2 (windMaxGain)
            var s = new FeltSettings { floorY = 0f, coolPerM = 0.06f, windPer10m = 0.033f, windMaxGain = 2f, shelterCut = 0f, windUpMaxMs = 0f }; // WIND-HEIGHT-1's extra off: its own test is below
            Assert.AreEqual(4f * (1f + 0.033f * 15f), Felt.Wind(s, 4f, 150f, 0f), 1e-3f, "below the cap the wind grows with height");
            Assert.AreEqual(8f, Felt.Wind(s, 4f, 600f, 0f), 1e-3f, "x2 at 600 m, not x2.98");
            Assert.AreEqual(Felt.Wind(s, 4f, 400f, 0f), Felt.Wind(s, 4f, 1100f, 0f), 1e-3f, "flat above the cap");
            s.windMaxGain = 0f; Assert.Greater(Felt.Wind(s, 4f, 600f, 0f), 11f, "0 = no cap");
            Assert.AreEqual(-15f - 36f, Felt.Air(s, -15f, 600f), 1e-3f, "6 C per 100 m");
        }

        [Test]
        public void WindHeight1ExtraWindAndClothes()
        {
            // SYS-COLD-GATE-1 v2: as today up to 20 m, +0.05 m/s per m from 20 to 50 m, flat at +1.5; the table's calm day (1.2 m/s)
            var s = new FeltSettings { floorY = 0f, shelterCut = 0.85f };
            Assert.AreEqual(0f, Felt.Up(s, 20f), 1e-4f); Assert.AreEqual(0.5f, Felt.Up(s, 30f), 1e-4f); Assert.AreEqual(1f, Felt.Up(s, 40f), 1e-4f);
            Assert.AreEqual(1.5f, Felt.Up(s, 50f), 1e-4f); Assert.AreEqual(1.5f, Felt.Up(s, 200f), 1e-4f, "flat above 50 m");
            Assert.AreEqual(1.2f * (1f + 0.033f * 2f), Felt.Wind(s, 1.2f, 20f, 0f), 1e-3f, "as today up to 20 m");
            Assert.AreEqual(1.8f, Felt.Wind(s, 1.2f, 30f, 0f), 0.05f); Assert.AreEqual(2.4f, Felt.Wind(s, 1.2f, 40f, 0f), 0.05f);
            Assert.AreEqual(2.9f, Felt.Wind(s, 1.2f, 50f, 0f), 0.05f); Assert.AreEqual(3.1f, Felt.Wind(s, 1.2f, 100f, 0f), 0.05f); Assert.AreEqual(3.5f, Felt.Wind(s, 1.2f, 200f, 0f), 0.05f);
            Assert.AreEqual(3.8f, Felt.Wind(s, 2f, 50f, 0f), 0.05f, "the windy day at 50 m");
            Assert.AreEqual((1.2f * (1f + 0.033f * 5f) + 1.5f) * 0.15f, Felt.Wind(s, 1.2f, 50f, 1f), 1e-3f, "the extra is cut by shelter like the rest");
            Assert.AreEqual(0.5f, Felt.Up(s, 130f, 100f), 1e-4f, "counted from the host's cold floor (the crash) when it gives one");
            // clothes: nothing under what they keep out, whole 1 m/s above
            Assert.AreEqual(1f, Felt.Through(s, 0f, 0.5f), 1e-4f, "no clothes: all of it");
            Assert.AreEqual(0f, Felt.Through(s, 2f, 2f), 1e-4f); Assert.AreEqual(0.5f, Felt.Through(s, 2f, 2.5f), 1e-4f); Assert.AreEqual(1f, Felt.Through(s, 2f, 3f), 1e-4f);
            Assert.AreEqual(0f, Felt.Through(s, 4f, 3.8f), 1e-4f, "the suit keeps out the windy day at 50 m"); Assert.AreEqual(1f, Felt.Through(s, 4f, 5.2f), 1e-4f);
            s.windUpMaxMs = 0f; Assert.AreEqual(0f, Felt.Up(s, 500f), 1e-4f, "0 = off");
        }

        [Test]
        public void ShelterHeightAndFireMoveTheNumber()
        {
            var s = new FeltSettings(); var f = new FireSettings();
            var open = Felt.At(s, -15f, 10f, 0f, 0f, 0f);
            var sheltered = Felt.At(s, -15f, 10f, 0f, 1f, 0f);
            var high = Felt.At(s, -15f, 10f, 100f, 0f, 0f); // COLD-H 12-16: 6 C per 100 m (was 18 m at the old 0.25 C/m)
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

        // S0-SNOW-MERGE: one footprint model (Move's): the foot packs the loose snow; new snow lands loose on top and fills the track,
        // so the loose depth (what slows you) comes back while the packed floor stays under it.
        [Test]
        public void FootprintsPackAndNewSnowFillsThemLoose()
        {
            var g = Flat(41, 0.5f, 0.4f); var f = new SnowField(g, 2); var t = new TrackSettings();
            float pressed = f.Press(t, 10f, 10f);
            Assert.Greater(pressed, 0.15f, "a footprint in 40 cm of snow");
            g.Nearest(10f, 10f, out int i, out int j);
            float packed0 = g.PackedAt(i, j), loose0 = g.LooseAt(i, j);
            Assert.Greater(packed0, 0.1f, "the print's floor is packed snow");
            Assert.Less(loose0, 0.05f, "little loose snow left in the print");
            // an hour of light snow, no wind
            var s = new DriftSettings();
            for (int k = 0; k < 20; k++) f.Step(s, t, 180f, Vector2.right, 0f, 0.05f / 3600f);
            float fresh = f.DepthAt(4f, 4f) - 0.4f;
            Assert.AreEqual(0.05f, fresh, 0.005f, "an hour at 5 cm/h");
            Assert.AreEqual(packed0, g.PackedAt(i, j), 1e-5f, "the packed floor stays");
            Assert.AreEqual(loose0 + fresh, g.LooseAt(i, j), 0.01f, "the new snow lies loose in the track");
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
        // S0-SNOW-MERGE: the drift runs on a window; snowfall outside it catches up, so a far place has the same snow when reached
        [Test]
        public void SnowfallOutsideTheWindowCatchesUp()
        {
            var g = Flat(161, 0.5f, 0.3f); var f = new SnowField(g, 2, 10f); var t = new TrackSettings(); var s = new DriftSettings();
            f.SetFocus(new Vector3(5f, 0f, 5f));
            Assert.Less(f.Drift.Nx, f.LatticeX, "the window is smaller than the grid");
            Assert.IsFalse(f.InWindow(70f, 70f));
            for (int k = 0; k < 10; k++) f.Step(s, t, 360f, Vector2.right, 0f, 0.03f / 3600f); // an hour at 3 cm/h, no wind
            Assert.AreEqual(0.33f, f.DepthAt(5f, 5f), 0.002f, "in the window: it fell");
            Assert.AreEqual(0.3f, f.DepthAt(70f, 70f), 1e-5f, "far away: not yet");
            f.SetFocus(new Vector3(70f, 0f, 70f));
            Assert.IsTrue(f.InWindow(70f, 70f));
            Assert.AreEqual(0.33f, f.DepthAt(70f, 70f), 0.002f, "caught up when the window came");
            Assert.AreEqual(0.33f, f.DepthAt(5f, 5f), 0.002f, "the old place keeps its snow");
            f.CatchUpSome(f.LatticeX * f.LatticeZ, 0.001f);
            Assert.AreEqual(0.33f, f.DepthAt(5f, 75f), 0.002f, "the slow pass reaches the rest");
        }

        [Test]
        public void AWindowsUpwindEdgeIsNotScoured()
        {
            // the same wind over a long flat strip: a window in the middle should look like the open snow, not scoured at its edge
            var g = new GroundData(Vector2.zero, 241, 21, 0.5f);
            for (int j = 0; j < 21; j++) for (int i = 0; i < 241; i++) g.SetGenerated(i, j, 0f, 0.3f, GroundKind.FrozenSoil);
            var f = new SnowField(g, 2, 15f); f.SetFocus(new Vector3(60f, 0f, 5f));
            Assert.IsTrue(f.Drift.OpenXMin && f.Drift.OpenXMax, "a window inside the strip is open on both ends");
            var s = new DriftSettings { carryPerMs3 = 1e-5f }; var t = new TrackSettings();
            for (int k = 0; k < 40; k++) f.Step(s, t, 30f, Vector2.right, 12f, 0f);
            float edge = f.DepthAt(f.WinX0 * 1f + 1.5f, 5f);
            Assert.Greater(edge, 0.2f, "the upwind edge of the window keeps its snow (air from beyond carries snow in)");
            Assert.Greater(f.Drift.CameInOverEdge, 0f);
        }

        // S0-SNOW-MERGE: snow blown over a window's edge is not lost: what leaves downwind lands just outside, what comes in upwind
        // is taken from just outside. The whole grid keeps its snow (nothing reaches the grid's own edge here).
        [Test]
        public void AWindowKeepsTheSnowThatCrossesItsEdges()
        {
            var g = Flat(161, 0.5f, 0.3f); var f = new SnowField(g, 2, 10f); f.SetFocus(new Vector3(40f, 0f, 40f));
            Assert.IsTrue(f.Drift.OpenXMin && f.Drift.OpenXMax && f.Drift.OpenZMin && f.Drift.OpenZMax);
            var s = new DriftSettings { carryPerMs3 = 1e-5f }; var t = new TrackSettings();
            double before = f.Total(); var wind = new Vector2(1f, 0.5f).normalized;
            for (int k = 0; k < 40; k++) f.Step(s, t, 30f, wind, 12f, 0f);
            Assert.Greater(f.Drift.WentOutOverEdge, 0.05f, "snow went out over the downwind edges");
            Assert.Greater(f.Drift.CameInOverEdge, 0.05f, "snow came in over the upwind edges");
            Assert.AreEqual(0f, f.Drift.LostOffEdge, "nothing reached the grid's edge");
            Assert.AreEqual(before, f.Total(), before * 1e-5, "the grid keeps its snow");
            float lee = f.DepthAt((f.WinX0 + f.Drift.Nx) * 1f + 0.5f, 40f);
            Assert.Greater(lee, 0.3f, "what left the window lies just downwind of it");
            Assert.Less(f.DepthAt((f.WinX0 - 1) * 1f + 0.5f, 40f), 0.3f, "what came in was taken from just upwind of it");
        }

        // the window's step spread over frames gives exactly the snow of one whole step; a window move drops it and keeps its time
        [Test]
        public void ASlicedStepIsTheSameAsOneStep()
        {
            GroundData Hilly() { var g = Flat(121, 0.5f, 0.3f); for (int j = 0; j < 121; j++) for (int i = 0; i < 121; i++) g.SetGenerated(i, j, 1.5f * Mathf.Sin(i * 0.11f) * Mathf.Cos(j * 0.07f), 0.3f, GroundKind.FrozenSoil); return g; }
            var ga = Hilly(); var gb = Hilly();
            var fa = new SnowField(ga, 2, 12f); var fb = new SnowField(gb, 2, 12f);
            fa.SetFocus(new Vector3(30f, 0f, 30f)); fb.SetFocus(new Vector3(30f, 0f, 30f));
            var s = new DriftSettings { carryPerMs3 = 1e-5f }; var t = new TrackSettings(); var wind = new Vector2(-0.6f, 0.8f);
            for (int k = 0; k < 5; k++)
            {
                fa.Step(s, t, 30f, wind, 12f, 0.02f / 3600f);
                fb.BeginStep(s, 30f, wind, 12f, 0.02f / 3600f); int frames = 1; while (!fb.WorkStep(3)) frames++;
                Assert.Greater(frames, 10, "the step took several slices");
            }
            for (int n = 0; n < ga.LooseLayer.Length; n++) Assert.AreEqual(ga.LooseLayer[n], gb.LooseLayer[n], 1e-6f, "point " + n);
            Assert.AreEqual(fa.Fallen, fb.Fallen, 1e-9);
            // dropped by a window move: no snow written, the time kept for the next step
            fb.CatchUpSome(fb.LatticeX * fb.LatticeZ, 0f); double before = fb.Total(); // (a moved window catches up the snowfall)
            fb.BeginStep(s, 30f, wind, 12f, 0f); fb.WorkStep(5);
            fb.SetFocus(new Vector3(5f, 0f, 55f));
            Assert.IsFalse(fb.Stepping); Assert.AreEqual(30f, fb.TakeAbortedDt(), 1e-5f); Assert.AreEqual(0f, fb.TakeAbortedDt());
            Assert.AreEqual(before, fb.Total(), before * 1e-6, "a dropped step changes nothing");
        }
    }
}
