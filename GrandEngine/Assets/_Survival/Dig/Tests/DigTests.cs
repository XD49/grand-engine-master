using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Dig.Tests
{
    public class DigRuleTests
    {
        // a flat 20 x 20 m patch at y = 5 (real height), 0.5 m cells, kind and snow as given
        static GroundData Flat(GroundKind kind = GroundKind.FrozenSoil, float snow = 0f, float slopeX = 0f)
        {
            var d = new GroundData(new Vector2(-10f, -10f), 41, 41, 0.5f);
            for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) d.SetGenerated(i, j, 5f + i * 0.5f * slopeX, snow, kind);
            return d;
        }
        static GroundToolSettings S() => new GroundToolSettings();
        static float Changed(GroundData d) => d.Edits.Values.Sum(e => e.Ground) * d.Cell * d.Cell;
        static float SnowChanged(GroundData d) => d.Edits.Values.Sum(e => e.Snow) * d.Cell * d.Cell;
        static void Settle(GroundData d, GroundToolSettings s) => DigRules.SlumpUntilStable(d, 0, 0, d.Nx - 1, d.Nz - 1, s);

        [Test] public void WeightIsFlatInTheCoreAndSmoothToZero()
        {
            Assert.AreEqual(1f, DigRules.Weight(0.2f, 1f, 0.45f), 1e-5f);
            Assert.AreEqual(0f, DigRules.Weight(1f, 1f, 0.45f), 1e-5f);
            Assert.AreEqual(0.5f, DigRules.Weight(0.725f, 1f, 0.45f), 1e-3f);
            float last = 1f; for (float r = 0f; r < 1f; r += 0.05f) { float w = DigRules.Weight(r, 1f, 0.45f); Assert.LessOrEqual(w, last + 1e-6f); last = w; }
        }

        [Test] public void DigLowersTheGroundAndTheSoilIsCarried()
        {
            var d = Flat(); var s = S();
            var p = DigRules.Dig(d, Vector2.zero, 1f, s); p.Apply(d);
            Assert.AreEqual(5f - s.digPerSwing * s.frozenSoil, d.GroundHeight(0f, 0f), 1e-4f, "the centre is cut by one swing on frozen soil");
            Assert.AreEqual(5f, d.BaseGroundAt(20, 20), 1e-5f, "the made ground is untouched");
            Assert.Greater(p.SoilGained, 0f);
            Assert.AreEqual(-p.SoilGained, Changed(d), 1e-4f, "what is carried is exactly what was dug");
        }

        // GROUND-PRESS-1 step 2: a foundation has moved the land: a hole may go as deep, and a heap as high, over the land as it lies now
        [TestCase(-1f)]
        [TestCase(0f)]
        [TestCase(1f)]
        public void DepthAndHeightCountFromThePressedLand(float pressedBy)
        {
            var s = S();
            var hole = Flat();
            var heap = Flat();
            foreach (var d in new[] { hole, heap })
                for (int j = 0; j < 41; j++)
                    for (int i = 0; i < 41; i++)
                        d.SetLand(i, j, pressedBy);
            for (int n = 0; n < 400; n++)
            {
                DigRules.Dig(hole, Vector2.zero, 1f, s).Apply(hole);
                DigRules.Raise(heap, Vector2.zero, 1f, s, 1000f).Apply(heap);
            }
            Assert.AreEqual(5f + pressedBy - s.maxDepth, hole.GroundHeight(0f, 0f), 1e-3f, "the deepest");
            Assert.AreEqual(5f + pressedBy + s.maxRaise, heap.GroundHeight(0f, 0f), 1e-3f, "the highest");
            Assert.AreEqual(-s.maxDepth, hole.EditAt(20, 20).Ground, 1e-3f, "the save keeps what he dug and not what the blocks did");
        }

        [Test] public void RockDoesNotGive_RubbleIsFasterThanFrozenSoil()
        {
            var s = S();
            var rock = Flat(GroundKind.Rock); var pr = DigRules.Dig(rock, Vector2.zero, 1f, s);
            Assert.IsTrue(pr.Empty); Assert.IsTrue(pr.HitRock); Assert.Greater(pr.Blocked, 0);
            var soil = Flat(GroundKind.FrozenSoil); DigRules.Dig(soil, Vector2.zero, 1f, s).Apply(soil);
            var rub = Flat(GroundKind.Rubble); DigRules.Dig(rub, Vector2.zero, 1f, s).Apply(rub);
            Assert.Greater(5f - rub.GroundHeight(0f, 0f), 2f * (5f - soil.GroundHeight(0f, 0f)));
        }

        [Test] public void SnowGoesFirstAndLandsOnTheRim()
        {
            var d = Flat(snow: 1f); var s = S();
            var p = DigRules.Dig(d, Vector2.zero, 1f, s); p.Apply(d);
            Assert.AreEqual(5f, d.GroundHeight(0f, 0f), 1e-5f, "the ground is not touched while snow is over it");
            Assert.AreEqual(1f - s.snowPerSwing, d.SnowDepth(0f, 0f), 1e-4f);
            Assert.Greater(d.SnowDepth(1.5f, 0f), 1f, "the rim is higher than the snow around");
            Assert.AreEqual(0f, SnowChanged(d), 1e-4f, "the snow is moved, not lost");
            Assert.AreEqual(0f, p.SoilGained, 1e-6f);
        }

        [Test] public void ThinSnowThenGroundInTheSameSwing()
        {
            var d = Flat(snow: 0.1f); var s = S();
            DigRules.Dig(d, Vector2.zero, 1f, s).Apply(d);
            Assert.AreEqual(0f, d.SnowDepth(0f, 0f), 1e-5f);
            Assert.Less(d.GroundHeight(0f, 0f), 5f, "the rest of the swing bites the ground");
        }

        [Test] public void DepthLimitAndSlumpKeepThePitSafe()
        {
            var d = Flat(GroundKind.Rubble); var s = S();
            for (int k = 0; k < 80; k++) { DigRules.Dig(d, Vector2.zero, 0.8f, s).Apply(d); DigRules.Slump(d, 0, 0, 40, 40, s); }
            Settle(d, s);
            float deepest = 0f; for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) deepest = Mathf.Max(deepest, 5f - d.GroundAt(i, j));
            Assert.LessOrEqual(deepest, s.maxDepth + 1e-4f);
            Assert.LessOrEqual(DigRules.SteepestDeg(d, 0, 0, 40, 40, true), s.slumpDeg + 0.5f, "no dug wall steeper than the slump angle");
        }

        [Test] public void SlumpKeepsVolumeAndNeverTouchesTheWorldAsMade()
        {
            var d = Flat(GroundKind.FrozenSoil, 0f, slopeX: 2f); // a 63 deg made slope: steeper than the slump angle
            var s = S(); Settle(d, s);
            Assert.AreEqual(0, d.Edits.Count, "slump only acts where the player changed the ground");
            for (int k = 0; k < 6; k++) DigRules.Dig(d, Vector2.zero, 1f, s).Apply(d);
            float before = Changed(d); Settle(d, s);
            Assert.AreEqual(before, Changed(d), 1e-3f, "slumping moves ground, it never makes or loses it");
        }

        [Test] public void RaiseSpendsWhatYouCarry()
        {
            var d = Flat(); var s = S();
            var none = DigRules.Raise(d, Vector2.zero, 1f, s, 0f);
            Assert.IsTrue(none.Empty); Assert.IsTrue(none.NoSoil);
            var p = DigRules.Raise(d, Vector2.zero, 1f, s, 100f); p.Apply(d);
            Assert.AreEqual(5f + s.raisePerSwing, d.GroundHeight(0f, 0f), 1e-4f);
            Assert.AreEqual(p.SoilSpent, Changed(d), 1e-4f);
            var d2 = Flat(); var little = DigRules.Raise(d2, Vector2.zero, 1f, s, 0.01f); little.Apply(d2);
            Assert.AreEqual(0.01f, Changed(d2), 1e-4f, "a small bag puts down only what is in it");
            Assert.IsTrue(little.NoSoil);
        }

        [Test] public void DigThenRaiseGivesTheVolumeBack()
        {
            var d = Flat(); var s = S(); float bag = 0f;
            for (int k = 0; k < 5; k++) { var p = DigRules.Dig(d, Vector2.zero, 1f, s); p.Apply(d); bag += p.NetSoil; }
            for (int k = 0; k < 40 && bag > 0f; k++) { var p = DigRules.Raise(d, new Vector2(4f, 0f), 1f, s, bag); p.Apply(d); bag += p.NetSoil; }
            Assert.AreEqual(0f, bag, 1e-4f); Assert.AreEqual(0f, Changed(d), 1e-3f);
        }

        [Test] public void NothingIsPiledOnRock()
        {
            var d = Flat(GroundKind.Rock); var p = DigRules.Raise(d, Vector2.zero, 1f, S(), 10f);
            Assert.IsTrue(p.Empty); Assert.Greater(p.Blocked, 0);
        }

        [Test] public void LevelFlattensASlopeToTheStartHeight()
        {
            var d = Flat(GroundKind.FrozenSoil, 0f, slopeX: 0.25f); var s = S();
            float target = d.GroundHeight(0f, 0f), bag = 0f;
            for (int k = 0; k < 60; k++) { var p = DigRules.Level(d, Vector2.zero, 1.5f, target, s, bag); p.Apply(d); bag += p.NetSoil; }
            for (float x = -0.5f; x <= 0.5f; x += 0.25f) for (float z = -0.5f; z <= 0.5f; z += 0.25f) Assert.AreEqual(target, d.GroundHeight(x, z), 0.02f);
            Assert.AreEqual(0f, Changed(d) + bag, 1e-3f, "cut and fill add up with the bag");
            Assert.GreaterOrEqual(bag, 0f);
        }

        [Test] public void LevelFillNeedsSoil()
        {
            var d = Flat(); var s = S(); var p = DigRules.Level(d, Vector2.zero, 1f, 6f, s, 0f);
            Assert.IsTrue(p.Empty); Assert.IsTrue(p.NoSoil);
        }
    }

    public class PieceRuleTests
    {
        static readonly PieceSettings Set = new PieceSettings();
        static GroundData Slope()
        {
            var d = new GroundData(new Vector2(-10f, -10f), 41, 41, 0.5f);
            for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) d.SetGenerated(i, j, 3f + i * 0.5f * 0.3f, 0.2f, GroundKind.FrozenSoil);
            return d;
        }

        [Test] public void FloorRestsOnTheHighestCornerAndPostsReachTheHardGround()
        {
            var d = Slope(); var shape = PieceShape.Make(PieceKind.Floor, Set);
            float y = PieceRules.RestHeight(d, shape, Vector2.zero, 0f, Set);
            Assert.AreEqual(d.SurfaceHeight(1f, 0f) + Set.floorClearance, y, 1e-3f, "the top is over the highest snow under it");
            var len = PieceRules.PostLengths(d, new PiecePose { Shape = shape, Pos = new Vector3(0f, y, 0f), Yaw = 0f });
            Assert.AreEqual(4, len.Length);
            float low = len.Max(), high = len.Min();
            Assert.Greater(low - high, 0.4f, "the downhill posts are longer");
            Assert.AreEqual(y - shape.Size.y - d.GroundHeight(-0.9f, 0.9f), low, 1e-3f, "a post goes through the snow to the ground");
        }

        [Test] public void WallIsSetIntoTheLowestSnowAlongIt()
        {
            var d = Slope(); var shape = PieceShape.Make(PieceKind.Wall, Set);
            float y = PieceRules.RestHeight(d, shape, Vector2.zero, 0f, Set);
            Assert.AreEqual(d.SurfaceHeight(-1f, 0f) - 0.05f, y, 1e-3f);
        }

        [Test] public void FloorsSnapEdgeToEdge()
        {
            var shape = PieceShape.Make(PieceKind.Floor, Set);
            var a = new PiecePose { Shape = shape, Pos = new Vector3(0f, 2f, 0f), Yaw = 30f };
            var q = Quaternion.Euler(0f, 30f, 0f);
            var g = new PiecePose { Shape = shape, Pos = a.Pos + q * new Vector3(2.2f, 0.3f, 0.15f), Yaw = 41f };
            int n = PieceRules.Snap(g, new[] { a }, Set.snapDistance, out var pos, out float yaw);
            Assert.AreEqual(0, n);
            Assert.AreEqual(30f, Mathf.Repeat(yaw, 90f), 1e-3f, "it turns to the placed floor's grid");
            Assert.AreEqual(0f, Vector3.Distance(a.Pos + q * new Vector3(2f, 0f, 0f), pos), 1e-3f, "edge to edge, same height");
        }

        [Test] public void WallStandsOnAFloorEdge_RoofOnAWallTop()
        {
            var floor = new PiecePose { Shape = PieceShape.Make(PieceKind.Floor, Set), Pos = new Vector3(0f, 1f, 0f), Yaw = 0f };
            var wall = new PiecePose { Shape = PieceShape.Make(PieceKind.Wall, Set), Pos = new Vector3(0.15f, 1.05f, -0.9f), Yaw = 5f };
            Assert.AreEqual(0, PieceRules.Snap(wall, new[] { floor }, Set.snapDistance, out var wp, out _));
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(0f, 1f, -1f), wp), 1e-3f);
            var placedWall = new PiecePose { Shape = wall.Shape, Pos = wp, Yaw = 0f };
            var roof = new PiecePose { Shape = PieceShape.Make(PieceKind.Roof, Set), Pos = wp + new Vector3(0.1f, Set.wallSize.y + 0.1f, 1.3f), Yaw = 0f };
            Assert.AreEqual(0, PieceRules.Snap(roof, new[] { placedWall }, Set.snapDistance, out var rp, out _));
            Assert.AreEqual(wp.y + Set.wallSize.y, rp.y, 1e-3f, "the roof's edge rests on the wall top");
        }

        [Test] public void FarPiecesDoNotSnap()
        {
            var shape = PieceShape.Make(PieceKind.Floor, Set);
            var a = new PiecePose { Shape = shape, Pos = Vector3.zero, Yaw = 0f };
            var g = new PiecePose { Shape = shape, Pos = new Vector3(5f, 0f, 0f), Yaw = 0f };
            Assert.AreEqual(-1, PieceRules.Snap(g, new[] { a }, Set.snapDistance, out _, out _));
        }
    }
}
