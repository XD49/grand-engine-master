using System.Globalization;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // The game's reader of Balance/numbers.csv knows no quotes: one comma inside a unit refuses the whole file, and the game then runs on the numbers built into it
    public sealed class BalanceFileTests
    {
        [Test]
        public void EveryLineHasFiveCellsAndANumberInsideItsLimits()
        {
            var lines = File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"));
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue; var c = lines[i].Split(','); Assert.AreEqual(5, c.Length, $"line {i + 1}: {lines[i]}");
                if (c[0] == "sheet.date") continue; float N(int k) => float.Parse(c[k], NumberStyles.Float, CultureInfo.InvariantCulture);
                if (!c[0].StartsWith("check.")) Assert.IsTrue(N(1) >= N(3) && N(1) <= N(4), $"line {i + 1}: {lines[i]}");
            }
        }
    }
}
