using System.IO;
using GE.Survival.Core;
using NUnit.Framework;

namespace GE.Survival.Items.Tests
{
    // TREE-HARM: a standing tree has a row of its own in Tables/materials.csv, so its numbers never reach what is built of wood
    public sealed class StandingWoodTests
    {
        [Test]
        public void AStandingTreeHasItsOwnRowAndWoodStaysAtOne()
        {
            var t = TableReader.Load(TableReader.Spec("materials"), Path.Combine(TableReader.Dir, "materials.csv"), null);
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults));
            Assert.IsTrue(t["wood_standing"].Has("bullet") && t["wood_standing"].Has("blast"));
            Assert.Less(t["wood_standing"].Number("bullet"), 1f, "a rifle is no faster axe");
            foreach (var id in new[] { "wood", "plank" }) { Assert.AreEqual(1f, t[id].Number("bullet"), id); Assert.AreEqual(1f, t[id].Number("blast"), id); }
        }
    }
}
