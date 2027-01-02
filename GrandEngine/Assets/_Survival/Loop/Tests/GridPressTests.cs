using System;
using System.Collections.Generic;
using System.Diagnostics;
using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // GROUND-PRESS-1 (grid.press): how blocks shape the land. The rule on a real GroundData, without a scene.
    public class GridPressTests
    {
        const float Level0Under = 0.03f;
        const float LetThrough = 0.25f;

        static LandPress.Rule Rule => new PressSettings().Rule;

        // 40 x 40 m, half a metre of snow, a slope that rises along z, with small bumps
        static GroundData Land(float slopeDeg, float cell = 0.5f, float bumps = 0.05f)
        {
            int n = Mathf.RoundToInt(40f / cell) + 1;
            var g = new GroundData(new Vector2(-20f, -20f), n, n, cell);
            float rise = Mathf.Tan(slopeDeg * Mathf.Deg2Rad);
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = -20f + i * cell;
                    float z = -20f + j * cell;
                    g.SetGenerated(i, j, 100f + z * rise + bumps * Mathf.Sin(x * 1.3f) * Mathf.Cos(z * 1.1f), 0.5f, default);
                }
            return g;
        }

        sealed class Build
        {
            public readonly GroundData G;
            public readonly float Yaw;
            public readonly float Level0;
            public readonly Dictionary<Vector2Int, LandPress.Block> Blocks = new Dictionary<Vector2Int, LandPress.Block>();

            public Build(GroundData g, float yaw)
            {
                G = g;
                Yaw = yaw;
                Level0 = g.SurfaceHeight(0f, 0f) + 0.5f * Mathf.Abs(g.SurfaceHeight(0f, 0.5f) - g.SurfaceHeight(0f, -0.5f)) - Level0Under;
            }

            // the turn of Quaternion.Euler(0, yaw, 0), in plain numbers
            Vector3 Mid(Vector2Int k)
            {
                float c = Mathf.Cos(Yaw * Mathf.Deg2Rad);
                float n = Mathf.Sin(Yaw * Mathf.Deg2Rad);
                return new Vector3(k.x * c + k.y * n, 0f, k.y * c - k.x * n);
            }

            readonly Dictionary<Vector2Int, int> levels = new Dictionary<Vector2Int, int>();

            public int Ask(Vector2Int k)
            {
                var sides = new List<int>();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    if (Blocks.ContainsKey(k + d))
                        sides.Add(levels[k + d]);
                return LandPress.LevelBySides(G, Mid(k), Yaw, 1f, Level0, LetThrough, null, Rule, sides, 3, out _);
            }

            public int Alone(Vector2Int k) => LandPress.Level(G, Mid(k), Yaw, 1f, Level0, LetThrough, null, Rule, out _);

            public int Set(Vector2Int k)
            {
                int lv = k == Vector2Int.zero ? 0 : Ask(k);
                levels[k] = lv;
                Blocks[k] = new LandPress.Block(Mid(k), Yaw, 1f, Level0 + lv * GridBuild.StepM);
                Write(Blocks[k]);
                return lv;
            }

            public bool Needed(Vector2Int k) => LandPress.SideNeeded(k, q => Blocks.ContainsKey(q) ? levels[q] : (int?)null, q => q != Vector2Int.zero && Alone(q) > levels[q], 3);

            public int OnFloor()
            {
                int n = 0;
                foreach (var k in Blocks.Keys)
                    if (levels[k] == 0)
                        n++;
                return n;
            }

            // a builder who knows the rule: what would step up is left for later, until nothing else goes
            public void Lay(List<Vector2Int> squares)
            {
                var todo = new List<Vector2Int>(squares);
                todo.RemoveAll(k => Blocks.ContainsKey(k));
                while (todo.Count > 0)
                {
                    int n = todo.FindIndex(k => Ask(k) == 0);
                    n = Mathf.Max(0, n);
                    Set(todo[n]);
                    todo.RemoveAt(n);
                }
            }

            public void Lift(Vector2Int k)
            {
                foreach (var o in new List<Vector2Int>(Blocks.Keys))
                    Blocks[o] = new LandPress.Block(Mid(o), Yaw, 1f, Level0 + (o == k ? 1f : 0f));
                foreach (var o in new List<Vector2Int>(Blocks.Keys))
                    Write(Blocks[o]);
            }

            public void Take(Vector2Int k)
            {
                var b = Blocks[k];
                Blocks.Remove(k);
                Write(b);
            }

            void Write(LandPress.Block b) => LandPress.Write(G, new List<LandPress.Block>(Blocks.Values), b.Box(Rule.ReachDeep), null, Rule);
        }

        static List<Vector2Int> Floor(int side)
        {
            var l = new List<Vector2Int>();
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++)
                    l.Add(new Vector2Int(i - side / 2, j - side / 2));
            l.Remove(Vector2Int.zero);
            l.Insert(0, Vector2Int.zero);
            return l;
        }

        static float[] Lie(GroundData g)
        {
            var a = new float[g.Nx * g.Nz];
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                    a[j * g.Nx + i] = g.GroundAt(i, j);
            return a;
        }

        static float Most(float[] a, float[] b)
        {
            float m = 0f;
            for (int i = 0; i < a.Length; i++)
                m = Mathf.Max(m, Mathf.Abs(a[i] - b[i]));
            return m;
        }

        [Test]
        public void NoBlockNoChange()
        {
            var g = Land(10f);
            var was = Lie(g);
            Assert.That(LandPress.Write(g, new List<LandPress.Block>(), new Rect(-5f, -5f, 10f, 10f), null, Rule), Is.Null);
            Assert.That(Most(was, Lie(g)), Is.EqualTo(0f));
        }

        [TestCase(0f)]
        [TestCase(10f)]
        [TestCase(20f)]
        public void TheOrderOfTheBlocksDoesNotMatter(float slope)
        {
            var g1 = Land(slope);
            var g2 = Land(slope);
            var a = new Build(g1, 27f);
            var b = new Build(g2, 27f);
            var l = Floor(5);
            a.Set(l[0]);
            a.Lay(l);
            b.Set(l[0]);
            l.Reverse();
            b.Lay(l);
            Assert.That(b.OnFloor(), Is.EqualTo(a.OnFloor()), "as many squares on the floor's level");
            Assert.That(Most(Lie(g1), Lie(g2)), Is.LessThan(1.5e-3f), "the same floor laid in two orders");
        }

        [Test]
        public void OneOutOfTheMiddleStaysFlat()
        {
            var b = new Build(Land(8f), 0f);
            foreach (var k in Floor(3))
                b.Set(k);
            float was = b.G.SurfaceHeight(0f, 1f);
            b.Blocks.TryGetValue(new Vector2Int(0, 0), out var mid);
            b.Take(Vector2Int.zero);
            Assert.That(b.G.SurfaceHeight(0f, 0f), Is.EqualTo(mid.Top - Rule.Lip).Within(0.01f), "the hole's land lies as the floor round it");
            Assert.That(b.G.SurfaceHeight(0f, 1f), Is.EqualTo(was).Within(0.01f));
        }

        [TestCase(0f)]
        [TestCase(15f)]
        [TestCase(25f)]
        public void AllTakenUpGivesTheSeedsLandBack(float slope)
        {
            var g = Land(slope);
            var was = Lie(g);
            var b = new Build(g, 13f);
            var l = Floor(5);
            foreach (var k in l)
                b.Set(k);
            Assert.That(Most(was, Lie(g)), Is.GreaterThan(0.02f));
            for (int i = l.Count - 1; i >= 0; i--)
                b.Take(l[i]);
            Assert.That(Most(was, Lie(g)), Is.EqualTo(0f));
        }

        [TestCase(0f)]
        [TestCase(5f)]
        [TestCase(10f)]
        [TestCase(20f)]
        [TestCase(30f)]
        public void TheLandNeverStandsOverABlockAndNeverMovesMoreThanItsCap(float slope)
        {
            var b = new Build(Land(slope), 31f);
            b.Set(Vector2Int.zero);
            b.Lay(Floor(5));
            var g = b.G;
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                {
                    Assert.That(g.LandAt(i, j), Is.InRange(-Rule.Deep - 1e-4f, Rule.Up + 1e-4f));
                    float x = g.Origin.x + i * g.Cell;
                    float z = g.Origin.y + j * g.Cell;
                    foreach (var o in b.Blocks.Values)
                        if (o.Off(x, z) <= 0f)
                            Assert.That(g.SurfaceAt(i, j), Is.LessThanOrEqualTo(o.Top + 0.01f), $"the land stands over a block at {x:0.0} {z:0.0}");
                }
        }

        [Test]
        public void UnderAFloorOnEvenLandItLiesALipUnderTheTops()
        {
            var b = new Build(Land(6f), 0f);
            foreach (var k in Floor(3))
                b.Set(k);
            foreach (var o in b.Blocks.Values)
                Assert.That(b.G.SurfaceHeight(o.X, o.Z), Is.EqualTo(o.Top - Rule.Lip).Within(0.01f));
        }

        [Test]
        public void PastTheCapTheNextBlockStepsAWholeMetreUp()
        {
            var b = new Build(Land(20f, 0.5f, 0f), 0f);
            b.Set(Vector2Int.zero);
            int last = 0;
            for (int i = 1; i <= 8; i++)
            {
                int lv = b.Set(new Vector2Int(0, i));
                Assert.That(lv % 2, Is.EqualTo(0), "a whole metre");
                Assert.That(lv - last, Is.InRange(0, 2), "never two metres at once on this slope");
                last = lv;
            }
            Assert.That(last, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void PastTheCapABlockGoesLevelOnlyWithThreeSidesOfFoundation()
        {
            // a knob in the hill, 1.5 m over the floor, half a metre behind one square: every other takes a block by itself
            var g = Land(0f, 0.5f, 0f);
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                {
                    float x = g.Origin.x + i * g.Cell;
                    float z = g.Origin.y + j * g.Cell;
                    if (Mathf.Abs(x) < 0.1f && Mathf.Abs(z - 3f) < 0.1f)
                        g.SetGenerated(i, j, 101.5f, 0.5f, default);
                }
            var b = new Build(g, 0f);
            var knob = new Vector2Int(0, 2);
            b.Set(Vector2Int.zero);
            b.Set(new Vector2Int(0, 1));
            Assert.That(b.Ask(knob), Is.EqualTo(2), "one side: a metre up, as ever");
            b.Set(new Vector2Int(1, 1));
            b.Set(new Vector2Int(1, 2));
            Assert.That(b.Ask(knob), Is.EqualTo(2), "two sides");
            b.Set(new Vector2Int(-1, 1));
            b.Set(new Vector2Int(-1, 2));
            Assert.That(b.Set(knob), Is.EqualTo(0), "three sides: level with the floor");
            Assert.That(g.SurfaceHeight(0f, 3f), Is.EqualTo(b.Blocks[knob].Top - Rule.Lip).Within(0.01f), "its land is cut down to the floor");

            // a neighbour taken up: it stays, and its land stays cut
            b.Take(new Vector2Int(1, 2));
            Assert.That(g.SurfaceHeight(0f, 3f), Is.EqualTo(b.Blocks[knob].Top - Rule.Lip).Within(0.01f), "it stays cut when a side is taken");
            // taken up itself it asks for its three sides again
            b.Take(knob);
            Assert.That(b.Set(knob), Is.EqualTo(2), "set anew with two sides");
        }

        [Test]
        public void DeeperThanTheDeepCapItStepsUpAlsoWithThreeSides()
        {
            var b = Notch(102.4f);
            b.Set(new Vector2Int(-1, 2));
            Assert.That(b.Ask(new Vector2Int(0, 2)), Is.EqualTo(4), "a cut of 2.4 m at the floor's level is too deep: as today it steps up");
        }

        // the same on an upper floor: three sides of ITS level, not of the lowest
        [Test]
        public void AnUpperFloorFillsItsOwnNotch()
        {
            var g = Land(0f, 0.5f, 0f);
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                    if (g.Origin.y + j * g.Cell > 2.2f)
                        g.SetGenerated(i, j, Mathf.Abs(g.Origin.x + i * g.Cell) < 0.1f && Mathf.Abs(g.Origin.y + j * g.Cell - 6f) < 0.1f ? 102.7f : 101.2f, 0.5f, default);
            var b = new Build(g, 0f);
            for (int z = 0; z <= 4; z++)
                b.Set(new Vector2Int(0, z));
            foreach (var k in new[] { new Vector2Int(1, 4), new Vector2Int(-1, 4), new Vector2Int(1, 5), new Vector2Int(-1, 5) })
                b.Set(k);
            int upper = b.Ask(new Vector2Int(1, 5));
            Assert.That(upper, Is.EqualTo(2));
            Assert.That(b.Alone(new Vector2Int(0, 5)), Is.GreaterThan(upper));
            Assert.That(b.Ask(new Vector2Int(0, 5)), Is.EqualTo(upper));
        }

        // can a 5 x 5 be laid on ONE level: from the middle, from the uphill edge, from the downhill edge; by a builder who leaves the
        // squares that would step up for last, and the worst of 20 orders by chance
        [Test]
        public void WhereAFloorMustBegin()
        {
            foreach (float bumps in new[] { 0f, 0.15f })
                foreach (float slope in new[] { 5f, 10f, 15f, 18f, 20f, 22f, 25f, 30f })
                {
                    string line = $"5 x 5 on {slope:0} degrees, bumps {bumps * 100f:0} cm, blocks on the floor's level:";
                    foreach (var (name, z0) in new[] { ("middle", -2), ("uphill edge", -4), ("downhill edge", 0) })
                    {
                        var l = new List<Vector2Int>();
                        for (int j = z0; j < z0 + 5; j++)
                            for (int i = -2; i <= 2; i++)
                                l.Add(new Vector2Int(i, j));
                        var b = new Build(Land(slope, 0.5f, bumps), 0f);
                        b.Set(Vector2Int.zero);
                        b.Lay(l);
                        int alone = 0;
                        foreach (var k in l)
                            if (k == Vector2Int.zero || b.Alone(k) == 0)
                                alone++;
                        int worst = 25;
                        var rnd = new System.Random(7);
                        for (int t = 0; t < 20; t++)
                        {
                            var o = new List<Vector2Int>(l);
                            for (int n = o.Count - 1; n > 0; n--)
                            {
                                int m = rnd.Next(n + 1);
                                (o[n], o[m]) = (o[m], o[n]);
                            }
                            var c = new Build(Land(slope, 0.5f, bumps), 0f);
                            c.Set(Vector2Int.zero);
                            foreach (var k in o)
                                if (k != Vector2Int.zero)
                                    c.Set(k);
                            worst = Mathf.Min(worst, c.OnFloor());
                        }
                        line += $" from the {name} {b.OnFloor()} of 25 ({alone} without the new rule, worst order {worst});";
                        Assert.That(b.OnFloor(), Is.GreaterThanOrEqualTo(alone));
                        Assert.That(worst, Is.GreaterThanOrEqualTo(alone));
                        if (name == "uphill edge" && slope <= 25f)
                            Assert.That(b.OnFloor(), Is.EqualTo(25), line);
                    }
                    Console.WriteLine(line);
                }
        }

        // flat land with one point that stands high half a metre behind the square (0, 2): only that square's own flat edge reaches it. And the floor round it but for its third side
        static Build Notch(float high)
        {
            var g = Land(0f, 0.5f, 0f);
            g.Nearest(0f, 3f, out int i, out int j);
            g.SetGenerated(i, j, high, 0.5f, default);
            var b = new Build(g, 0f);
            foreach (var k in new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(-1, 1), new Vector2Int(1, 2) })
                b.Set(k);
            return b;
        }

        // two players at the same moment: the order of the two calls decides, and every PC that gets them in that order has the same floor
        [Test]
        public void TwoPlayersAtOneNotch()
        {
            var a = Notch(101.5f);
            a.Set(new Vector2Int(-1, 2));
            Assert.That(a.Set(new Vector2Int(0, 2)), Is.EqualTo(0), "the side first: level");
            var b = Notch(101.5f);
            Assert.That(b.Set(new Vector2Int(0, 2)), Is.EqualTo(2), "the notch first: a metre up");
            b.Set(new Vector2Int(-1, 2));
            b.Take(new Vector2Int(0, 2));
            Assert.That(b.Set(new Vector2Int(0, 2)), Is.EqualTo(0), "taken up and set again: level");
            Assert.That(Most(Lie(a.G), Lie(b.G)), Is.LessThan(1.5e-3f), "then both lie the same");
        }

        // a side a deep block had to have is not taken from under it: that one first, then the side
        [Test]
        public void ADeepBlockKeepsItsThreeSides()
        {
            var b = Notch(101.5f);
            var deep = new Vector2Int(0, 2);
            var sides = new[] { new Vector2Int(1, 2), new Vector2Int(-1, 2), new Vector2Int(0, 1) };
            b.Set(sides[1]);
            foreach (var k in b.Blocks.Keys)
                Assert.That(b.Needed(k), Is.False, $"{k}: no deep block stands yet");
            Assert.That(b.Set(deep), Is.EqualTo(0));
            foreach (var k in b.Blocks.Keys)
                Assert.That(b.Needed(k), Is.EqualTo(Array.IndexOf(sides, k) >= 0), $"{k}: only its three sides are held, never itself");
            b.Take(deep);
            foreach (var k in b.Blocks.Keys)
                Assert.That(b.Needed(k), Is.False, $"{k}: free again when the deep block is gone");
        }

        // a fourth side: any one of the four may go, then none
        [Test]
        public void ADeepBlockWithFourSidesCanSpareOne()
        {
            var all = new HashSet<Vector2Int> { Vector2Int.zero, Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            bool Needed(Vector2Int k) => LandPress.SideNeeded(k, q => all.Contains(q) ? 0 : (int?)null, q => q == Vector2Int.zero, 3);
            Assert.That(Needed(Vector2Int.up), Is.False);
            all.Remove(Vector2Int.up);
            Assert.That(Needed(Vector2Int.down), Is.True);
            Assert.That(Needed(Vector2Int.zero), Is.False, "itself it may always be taken up");
        }

        // whatever order the floor was laid in, all of it can be taken up again, the first block last
        [Test]
        public void AFloorWithDeepBlocksCanAlwaysBeTakenUp()
        {
            foreach (float slope in new[] { 10f, 20f, 30f })
            {
                var b = new Build(Land(slope), 20f);
                b.Lay(Floor(5));
                int held = 0;
                while (b.Blocks.Count > 1)
                {
                    var free = new List<Vector2Int>();
                    foreach (var k in b.Blocks.Keys)
                        if (k != Vector2Int.zero && !b.Needed(k))
                            free.Add(k);
                    held += b.Blocks.Count - 1 - free.Count;
                    Assert.That(free.Count, Is.GreaterThan(0), $"{slope} degrees: {b.Blocks.Count} blocks left and none may go");
                    b.Take(free[free.Count - 1]);
                }
                Console.WriteLine($"{slope:0} degrees: taken up whole; a side was held {held} times on the way");
            }
        }

        // a deep block moves land farther out than the others. Taken up, all of it lies as the seed laid it, to the last bit
        [Test]
        public void ADeepBlockTakenUpLeavesNothingBehind()
        {
            var b = Notch(101.5f);
            b.Set(new Vector2Int(-1, 2));
            var was = Lie(b.G);
            var k = new Vector2Int(0, 2);
            b.Set(k);
            Assert.That(Most(Lie(b.G), was), Is.GreaterThan(0.5f), "it cuts deeper than its sides did");
            b.Take(k);
            Assert.That(Most(Lie(b.G), was), Is.EqualTo(0f));
        }

        // the walls of the deepest cut: how steep the bank stands behind a block 1, 1.5 and 2 m in the hill
        [Test]
        public void HowSteepTheDeepCutsBankIs()
        {
            foreach (float slope in new[] { 20f, 30f })
                foreach (float cut in new[] { 1f, 1.5f, 2f })
                {
                    var g = Land(slope, 0.25f, 0f);
                    float rise = Mathf.Tan(slope * Mathf.Deg2Rad);
                    // tops so that the highest land in the flat half metre lies "cut" over them
                    var l = new List<LandPress.Block>();
                    for (int i = -2; i <= 2; i++)
                        l.Add(new LandPress.Block(new Vector3(i, 0f, 0f), 0f, 1f, 100.5f + 1f * rise - cut + Rule.Lip));
                    LandPress.Write(g, l, new Rect(-6f, -4f, 12f, 8f), null, Rule);
                    float steep = 0f;
                    for (float z = 0.5f; z < 3.5f; z += 0.25f)
                        steep = Mathf.Max(steep, (g.SurfaceHeight(0f, z + 0.25f) - g.SurfaceHeight(0f, z)) / 0.25f);
                    Console.WriteLine($"the bank uphill of a cut of {cut:0.0} m on {slope:0} degrees: {Mathf.Atan(steep) * Mathf.Rad2Deg:0} degrees at its steepest");
                    Assert.That(g.LandAt(g.Nx / 2, g.Nz / 2), Is.LessThan(0f));
                    // his limit is 65 degrees; a cut of one metre, as every block makes it, stands at 48 and 53
                    Assert.That(Mathf.Atan(steep) * Mathf.Rad2Deg, Is.LessThan(57f), "a bank he can walk");
                }
        }

        // run 1 of the play gate: a spike of snow stood beside the one block that was a metre up
        [TestCase(0f)]
        [TestCase(10f)]
        [TestCase(18f)]
        [TestCase(25f)]
        public void NoLonePointStandsUpBesideARaisedBlock(float slope)
        {
            var g = Land(slope);
            var b = new Build(g, 30f);
            foreach (var k in Floor(5))
                b.Set(k);
            b.Lift(new Vector2Int(0, 2)); // alone in the middle of the uphill edge, as it stood in the game
            float worst = 0f;
            for (int j = 1; j < g.Nz - 1; j++)
                for (int i = 1; i < g.Nx - 1; i++)
                {
                    float h = LandPress.Natural(g, i, j) + g.LandAt(i, j);
                    float next = float.MinValue;
                    for (int n = 0; n < 9; n++)
                        if (n != 4)
                            next = Mathf.Max(next, LandPress.Natural(g, i + n % 3 - 1, j + n / 3 - 1) + g.LandAt(i + n % 3 - 1, j + n / 3 - 1));
                    worst = Mathf.Max(worst, h - next);
                }
            Assert.Less(worst, 0.12f);
        }

        [Test]
        public void WaterAndAHoldKeepTheLandStill()
        {
            var g = Land(10f);
            g.Nearest(2f, 0f, out int i, out int j);
            g.SetWater(i, j, 90f);
            var b = new Build(g, 0f);
            b.Set(Vector2Int.zero);
            Assert.That(g.LandAt(i, j), Is.EqualTo(0f), "at the water");
            var h = Land(10f);
            var block = new List<LandPress.Block> { new LandPress.Block(Vector3.zero, 0f, 1f, 100.9f) };
            LandPress.Write(h, block, block[0].Box(Rule.Reach), (x, z) => x > 0f ? 0f : 1f, Rule);
            h.Nearest(1f, 0f, out i, out j);
            Assert.That(h.LandAt(i, j), Is.EqualTo(0f), "under the wreck");
            h.Nearest(-1f, 0f, out i, out j);
            Assert.That(h.LandAt(i, j), Is.Not.EqualTo(0f));
        }

        [Test]
        public void ThePressedLandIsInNoPageAndMovesWithTheWindow()
        {
            var g = Land(10f);
            var b = new Build(g, 0f);
            foreach (var k in Floor(3))
                b.Set(k);
            float at = g.SurfaceHeight(1f, 1f);
            Assert.That(g.ExportPage(0, 0, 80, 80).Changed, Is.False, "a page knows nothing of it");
            Assert.That(g.Edits.Count, Is.EqualTo(0));
            g.Shift(8, -6);
            Assert.That(g.SurfaceHeight(1f, 1f), Is.EqualTo(at).Within(1e-4f), "the window moved over the same world");
        }

        // the snow at a tree's foot reaches to a block's edge and no further
        [TestCase(0f)]
        [TestCase(30f)]
        public void AFootOfSnowEndsAtTheBlocksEdge(float yaw)
        {
            var b = new LandPress.Block(new Vector3(3f, 0f, 0f), yaw, 1f, 0f);
            float straight = b.Enter(Vector2.zero, Vector2.right, 5f);
            var at = Vector2.right * straight;
            Assert.That(b.Off(at.x, at.y), Is.EqualTo(0f).Within(1e-3f), "it ends at the edge");
            Assert.That(b.Off(at.x - 0.1f, at.y), Is.GreaterThan(0.05f), "and not in the square");
            Assert.That(b.Enter(Vector2.zero, Vector2.right, 1f), Is.EqualTo(1f), "a block further off than it reaches changes nothing");
            Assert.That(b.Enter(Vector2.zero, Vector2.left, 5f), Is.EqualTo(5f), "nor does one behind it");
            Assert.That(b.Enter(Vector2.zero, Vector2.up, 5f), Is.EqualTo(5f), "nor one beside it");
        }

        // the cost: of the land alone (the redraw, the riders and the machines' map come on top: the play gate measures those)
        [TestCase(0.25f)]
        [TestCase(0.5f)]
        public void WhatOnePressCosts(float cell)
        {
            var b = new Build(Land(12f, cell), 20f);
            foreach (var k in Floor(3))
                b.Set(k);
            b = new Build(Land(12f, cell), 20f);
            double most = 0;
            double all = 0;
            foreach (var k in Floor(5))
            {
                long t0 = Stopwatch.GetTimestamp();
                b.Set(k);
                double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                most = Math.Max(most, ms);
                all += ms;
            }
            Console.WriteLine($"land points {cell:0.00} m apart: a 5 x 5 floor {all:0.00} ms over 25 presses, the dearest {most:0.00} ms");
            Assert.That(most, Is.LessThan(8.0));
        }
    }
}
