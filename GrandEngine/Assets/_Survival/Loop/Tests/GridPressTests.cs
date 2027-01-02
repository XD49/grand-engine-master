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

            public int Set(Vector2Int k)
            {
                int lv = k == Vector2Int.zero ? 0 : LandPress.Level(G, Mid(k), Yaw, 1f, Level0, LetThrough, null, Rule, out _);
                Blocks[k] = new LandPress.Block(Mid(k), Yaw, 1f, Level0 + lv * GridBuild.StepM);
                Write(Blocks[k]);
                return lv;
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

            void Write(LandPress.Block b) => LandPress.Write(G, new List<LandPress.Block>(Blocks.Values), b.Box(Rule.Reach), null, Rule);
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
            foreach (var k in l)
                a.Set(k);
            b.Set(l[0]);
            for (int i = l.Count - 1; i > 0; i--)
                b.Set(l[i]);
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
            foreach (var k in Floor(5))
                b.Set(k);
            var g = b.G;
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                {
                    Assert.That(g.LandAt(i, j), Is.InRange(-Rule.Down - 1e-4f, Rule.Up + 1e-4f));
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
