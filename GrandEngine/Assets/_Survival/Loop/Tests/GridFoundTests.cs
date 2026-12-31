using System.Collections.Generic;
using NUnit.Framework;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // FOUNDATION-1 (grid.foundation): the level a block or a piece on the ground takes in a build of blocks, and the squares a build has.
    public class GridFoundTests
    {
        const float Air = 0.25f; // GridBuild.flatSpreadM: a piece may stand this deep in its square's lowest ground

        [TestCase(0.03f, 0)]    // the first square: level 0 lies 3 cm under its highest ground
        [TestCase(-0.20f, 0)]   // lower ground: level 0, the piece reaches down
        [TestCase(-3.00f, 0)]   // far lower: still level 0 (how far it may reach is the sheet's grid.reach_down_m, asked apart)
        [TestCase(0.25f, 0)]    // 25 cm higher: level 0, sunk 25 cm
        [TestCase(0.26f, 2)]    // 26 cm higher: one metre up
        [TestCase(1.00f, 2)]
        [TestCase(1.25f, 2)]
        [TestCase(1.30f, 4)]
        public void TheLevelOfASquare(float groundOverLevel0, int foot)
        {
            Assert.That(GridBuild.FoundFootOf(10f + groundOverLevel0, 10f, Air), Is.EqualTo(foot));
        }

        [Test]
        public void ALevelIsAWholeMetreNeverUnderLevel0AndNeverSunkDeeperThanTheLetThrough()
        {
            for (float g = -3f; g <= 3f; g += 0.01f)
            {
                int f = GridBuild.FoundFootOf(g, 0f, Air);
                Assert.That(f % 2, Is.EqualTo(0), $"ground {g:0.00}");
                Assert.That(f, Is.GreaterThanOrEqualTo(0), $"ground {g:0.00}");
                Assert.That(g - f * GridBuild.StepM, Is.LessThanOrEqualTo(Air + 0.001f), $"ground {g:0.00}: sunk");
                if (f > 0) Assert.That(f * GridBuild.StepM - g, Is.LessThan(1f - Air + 0.001f), $"ground {g:0.00}: one metre too high");
            }
        }

        [Test]
        public void OnePieceHasTheSquaresRoundIt()
        {
            var one = GridBuild.SquaresRound(new[] { new Vector2Int(3, -2) }, 2);
            Assert.That(one.Count, Is.EqualTo(25));
            Assert.That(one.Contains(new Vector2Int(5, 0)) && one.Contains(new Vector2Int(1, -4)));
            Assert.That(one.Contains(new Vector2Int(6, -2)), Is.False);
        }

        [Test]
        public void ARowHasSquaresAllAlongItHoweverLong()
        {
            var row = new List<Vector2Int>(); for (int i = 0; i < 40; i++) row.Add(new Vector2Int(i, 0));
            var all = GridBuild.SquaresRound(row, 2);
            Assert.That(all.Count, Is.EqualTo(44 * 5));               // no range: 40 m from the first block there are squares as beside it
            Assert.That(all.Contains(new Vector2Int(41, 2)) && all.Contains(new Vector2Int(-2, -2)));
            Assert.That(all.Contains(new Vector2Int(42, 0)), Is.False);
        }

        [Test]
        public void NoPieceNoSquare()
        {
            Assert.That(GridBuild.SquaresRound(new Vector2Int[0], 2).Count, Is.EqualTo(0));
        }
    }
}
