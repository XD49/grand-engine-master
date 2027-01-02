using NUnit.Framework;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    // LEVEL-PACK: the level tool packs the loose snow on its patch in place (a third of the loose depth, flat, nothing moved
    // off the patch); the shovel's press = one scoop, hold grows that load (capped, from the press's spot), release throws it.
    // Snow volume: packing keeps the MASS (loose becomes packed keep x as thick: denser), so packed gained = keep x loose taken;
    // the shovel moves snow without changing it, so the snow thrown = the snow removed.
    public class LevelPackTests
    {
        const float Cell = 0.5f;
        static GroundData Flat(int n, float loose, float packed = 0f)
        {
            var g = new GroundData(Vector2.zero, n, n, Cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { g.SetGenerated(i, j, 0f, loose + packed, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, packed); }
            return g;
        }
        static float Dist(GroundData g, int i, int j, Vector2 c) => Vector2.Distance(new Vector2(i * Cell, j * Cell), c);

        [Test] public void LevelPacksLooseInPlaceAtAThirdFlat()
        {
            var g = Flat(21, 0.3f); var f = new CoarseField(g); var c = new Vector2(5f, 5f); var sh = new ShapeSettings(); float R = 1f;
            var p = Dig2Rules.Level(f, f, c, R, 0f, Vector2.up, sh, new PickSettings(), 0f); p.Apply();
            int inside = 0;
            for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++)
            {
                if (Dist(g, i, j, c) > R) continue; inside++;
                Assert.AreEqual(0f, g.LooseAt(i, j), 1e-5f, "no loose snow left on the patch");
                Assert.AreEqual(0.3f * sh.levelPackKeep, g.PackedAt(i, j), 1e-4f, "packed to a third of the loose depth");
            }
            Assert.Greater(inside, 8);
            Assert.AreEqual(0f, p.SnowTaken, "nothing is taken away"); Assert.AreEqual(0f, p.SnowPiled, "nothing is piled");
        }

        // GROUND-PRESS-1 step 2: where a foundation moved the land, the pick's depth and a heap's height count from the land as it lies now
        [TestCase(-1f)]
        [TestCase(0f)]
        [TestCase(1f)]
        public void ThePicksDepthAndTheHeapCountFromThePressedLand(float pressedBy)
        {
            var lim = new PickSettings();
            var sh = new ShapeSettings();
            var c = new Vector2(5f, 5f);
            var hole = Flat(21, 0f);
            var heap = Flat(21, 0f);
            float was = hole.GroundAt(10, 10);
            foreach (var d in new[] { hole, heap })
                for (int j = 0; j < 21; j++)
                    for (int i = 0; i < 21; i++)
                        d.SetLand(i, j, pressedBy);
            var fh = new CoarseField(hole);
            var fp = new CoarseField(heap);
            for (int n = 0; n < 400; n++)
            {
                Dig2Rules.Pick(fh, fh, c, Vector2.up, lim).Apply();
                Dig2Rules.Raise(fp, c, 1f, sh, lim, 1000f).Apply();
            }
            Assert.AreEqual(was + pressedBy - lim.maxDepth, hole.GroundAt(10, 10), 1e-3f, "the deepest");
            Assert.AreEqual(was + pressedBy + lim.maxRaise, heap.GroundAt(10, 10), 1e-3f, "the highest");
            Assert.AreEqual(-lim.maxDepth, hole.EditAt(10, 10).Ground, 1e-3f, "the save keeps what he dug and not what the blocks did");
        }

        [Test] public void UnevenSnowEndsFlat()
        {
            var g = Flat(21, 0.2f, 0.05f); var f = new CoarseField(g); var c = new Vector2(5f, 5f); float R = 1.2f;
            g.SetSnow(10, 10, 0.6f, 0.05f); g.SetSnow(11, 10, 0.05f, 0.2f); // a drift and a packed lump inside the patch
            Dig2Rules.Level(f, f, c, R, 0f, Vector2.up, new ShapeSettings(), new PickSettings(), 0f).Apply();
            float lo = float.MaxValue, hi = float.MinValue;
            for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++) if (Dist(g, i, j, c) <= R) { lo = Mathf.Min(lo, g.SurfaceAt(i, j)); hi = Mathf.Max(hi, g.SurfaceAt(i, j)); }
            Assert.Less(hi - lo, 1e-4f, "the packed patch is flat");
        }

        [Test] public void NoSnowAppearsOutsideThePatchAndTheMassIsKept()
        {
            var g = Flat(21, 0.3f, 0.04f); var f = new CoarseField(g); var c = new Vector2(5.2f, 4.9f); float R = 1.1f; var sh = new ShapeSettings();
            var loose0 = (float[])g.LooseLayer.Clone(); var packed0 = (float[])g.PackedLayer.Clone();
            var p = Dig2Rules.Level(f, f, c, R, 0f, Vector2.up, sh, new PickSettings(), 0f); p.Apply();
            float looseTaken = 0f, packedGained = 0f;
            for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++)
            {
                int n = g.Index(i, j);
                if (Dist(g, i, j, c) > R) { Assert.AreEqual(loose0[n], g.LooseAt(i, j), 1e-6f); Assert.AreEqual(packed0[n], g.PackedAt(i, j), 1e-6f); continue; }
                looseTaken += loose0[n] - g.LooseAt(i, j); packedGained += g.PackedAt(i, j) - packed0[n];
            }
            Assert.Greater(looseTaken, 0f);
            Assert.AreEqual(looseTaken * sh.levelPackKeep, packedGained, 1e-4f, "the same snow, packed: keep x as thick");
            Assert.AreEqual(looseTaken * Cell * Cell, p.SnowPacked, 1e-4f); Assert.AreEqual(p.SnowPacked * sh.levelPackKeep, p.PackedGained, 1e-5f);
        }

        // ---- JOB 3: the shovel takes loose snow easily, packed crust slowly ----
        [Test] public void ShovelTakesLooseWholeButOnlyAQuarterOfThePackedCrust()
        {
            var sv = new ShovelSettings(); var c = new Vector2(5f, 5f);
            // 5 cm loose on 15 cm crust: a 22 cm bite would reach 17 cm into the crust if the crust came away like loose snow
            var gAll = Flat(21, 0.05f, 0.15f); var fAll = new CoarseField(gAll); var all = Dig2Rules.Scoop(fAll, c, sv.radius, sv.depth, sv.bowl, float.MaxValue, 1f); all.Apply();
            var g = Flat(21, 0.05f, 0.15f); var f = new CoarseField(g); var loose0 = (float[])g.LooseLayer.Clone(); var packed0 = (float[])g.PackedLayer.Clone();
            var p = Dig2Rules.Scoop(f, c, sv.radius, sv.depth, sv.bowl, float.MaxValue, sv.packedTake); p.Apply();
            Assert.AreEqual(0.25f, sv.packedTake, 1e-6f, "the setting: a quarter per scoop");
            float looseTaken = 0f, packedTaken = 0f, looseAll = 0f, packedAll = 0f;
            for (int n = 0; n < loose0.Length; n++)
            {
                looseTaken += loose0[n] - g.LooseLayer[n]; packedTaken += packed0[n] - g.PackedLayer[n];
                looseAll += loose0[n] - gAll.LooseLayer[n]; packedAll += packed0[n] - gAll.PackedLayer[n];
            }
            Assert.Greater(looseTaken, 0f); Assert.Greater(packedAll, 0f);
            Assert.AreEqual(looseAll, looseTaken, 1e-5f, "the loose snow comes away whole");
            Assert.AreEqual(packedAll * sv.packedTake, packedTaken, 1e-5f, "only a quarter of the bite into the crust comes away");
            Assert.AreEqual((looseTaken + packedTaken) * Cell * Cell, p.SnowTaken, 1e-5f, "the load is what left the ground");
            Assert.AreEqual(packedTaken * Cell * Cell, p.PackedTaken, 1e-5f);
            for (int n = 0; n < loose0.Length; n++) Assert.GreaterOrEqual(g.PackedLayer[n], 0.15f * 0.75f - 1e-5f, "one scoop never cuts more than a quarter of the crust");
        }

        [Test] public void ShovelOnAllLooseSnowIsUnchanged()
        {
            var sv = new ShovelSettings(); var c = new Vector2(5f, 5f);
            var g1 = Flat(21, 0.4f, 0f); var a = Dig2Rules.Scoop(new CoarseField(g1), c, sv.radius, sv.depth, sv.bowl, float.MaxValue, 1f);
            var g2 = Flat(21, 0.4f, 0f); var b = Dig2Rules.Scoop(new CoarseField(g2), c, sv.radius, sv.depth, sv.bowl, float.MaxValue, sv.packedTake);
            Assert.AreEqual(a.SnowTaken, b.SnowTaken, 1e-6f, "deep loose snow: a full scoop as before"); Assert.AreEqual(0f, b.PackedTaken);
        }

        // ---- the shovel press ----
        static ShovelPress NewPress() => new ShovelPress { Scoop = 0.02f, CapScoops = 2.5f, GrowTime = 0.8f, Steps = 4 };

        [Test] public void OnePressScoopsOnceWhereverTheAimGoes()
        {
            var s = NewPress(); int swings = 0, grows = 0; float last = 0f; const float dt = 1f / 60f;
            Assert.AreEqual(ShovelPress.Act.Swing, s.Step(true, false, true, dt, out _)); swings++;
            for (int k = 0; k < 30; k++) s.Step(true, true, k % 2 == 0, dt, out _);                 // the swing plays; the aim wanders
            s.Struck(new Vector2(3f, 4f), true);
            for (int k = 0; k < 240; k++)
            {
                var a = s.Step(true, false, k % 3 == 0, dt, out float t);
                if (a == ShovelPress.Act.Swing) swings++;
                if (a == ShovelPress.Act.Grow) { grows++; Assert.Greater(t, last); last = t; Assert.AreEqual(new Vector2(3f, 4f), s.At, "growth comes from the press's spot"); }
            }
            Assert.AreEqual(1, swings, "one press = one scoop"); Assert.AreEqual(4, grows);
            Assert.AreEqual(0.02f * 2.5f, last, 1e-6f, "held load is capped at CapScoops normal scoops");
            Assert.AreEqual(ShovelPress.Act.Throw, s.Step(false, false, true, dt, out _), "release = throw");
            Assert.AreEqual(ShovelPress.Act.None, s.Step(false, false, true, dt, out _));
            Assert.AreEqual(ShovelPress.Act.Swing, s.Step(true, false, true, dt, out _), "the next press is the next scoop");
        }

        [Test] public void ATapIsOneNormalScoopThrownAtOnce()
        {
            var s = NewPress(); const float dt = 1f / 60f;
            Assert.AreEqual(ShovelPress.Act.Swing, s.Step(true, false, true, dt, out _));
            s.Step(true, true, true, dt, out _); s.Step(false, true, true, dt, out _);   // let go during the swing
            s.Struck(Vector2.zero, true);
            Assert.AreEqual(ShovelPress.Act.Throw, s.Step(false, false, true, dt, out _));
            Assert.AreEqual(0, s.Grown, "a tap does not grow");
        }

        [Test] public void APressOutOfReachDoesNotScoopLater()
        {
            var s = NewPress(); const float dt = 1f / 60f;
            Assert.AreEqual(ShovelPress.Act.TooFar, s.Step(true, false, false, dt, out _));
            for (int k = 0; k < 120; k++) Assert.AreNotEqual(ShovelPress.Act.Swing, s.Step(true, false, true, dt, out _), "the press was spent");
        }

        [Test] public void TheSnowThrownEqualsTheSnowRemoved()
        {
            var g = Flat(31, 0.4f); var f = new CoarseField(g); var sv = new ShovelSettings();
            float R = sv.radius * 2f, d = sv.depth * 2f, scoop = d * Dig2Rules.BowlVolume(R, sv.bowl), a = Cell * Cell;
            float before = 0f; for (int n = 0; n < g.LooseLayer.Length; n++) before += (g.LooseLayer[n] + g.PackedLayer[n]) * a;
            var at = new Vector2(5f, 5f); float load = 0f; var s = NewPress(); s.Scoop = scoop; s.CapScoops = sv.holdMaxScoops;
            var p0 = Dig2Rules.Scoop(f, at, R, d, sv.bowl, scoop); p0.Apply(); load += p0.SnowTaken;
            for (int step = 1; step <= s.Steps; step++)
            {
                float target = s.TargetAt(step);
                var p = Dig2Rules.Scoop(f, at, R * Mathf.Sqrt(target / scoop), d, sv.bowl, target - load); p.Apply(); load += p.SnowTaken;
                foreach (var x in p.Deltas) Assert.LessOrEqual(Vector2.Distance(f.Position(x.K), at), R * Mathf.Sqrt(sv.holdMaxScoops) + Cell * 1.5f, "taken around the press's spot only");
            }
            Assert.LessOrEqual(load, scoop * sv.holdMaxScoops + 1e-4f, "capped"); Assert.Greater(load, scoop * 1.5f, "the hold really grew it");
            var t = Dig2Rules.Throw(f, new Vector2(10f, 10f), load, sv.pileRadius); t.Apply();
            float after = 0f; for (int n = 0; n < g.LooseLayer.Length; n++) after += (g.LooseLayer[n] + g.PackedLayer[n]) * a;
            Assert.AreEqual(before, after, 1e-3f, "the snow thrown = the snow removed");
        }
    }
}
