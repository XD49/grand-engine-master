using System.IO;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // ONE-WEIGHT-1 step 1 (home 12-29): the densities moved into one place, Tables/materials.csv, with the same numbers as before.
    public class MaterialsTests
    {
        static readonly (string id, float kgM3)[] Before = { ("wood", 500f), ("rock", 2600f), ("ore", 4000f), ("metal", 7800f), ("plank", 500f), ("plate", 7800f) };

        [Test]
        public void EveryDensityIsInTheTableWithTodaysNumber()
        {
            var t = TableReader.Get("materials");
            Assert.IsFalse(t.Refused, "materials.csv is read");
            foreach (var (id, kg) in Before)
            {
                Assert.IsNotNull(t[id], $"{id} has a row");
                Assert.IsTrue(t[id].Has("density"), $"{id} has a density (not the code's number)");
                Assert.AreEqual(kg, t[id].Number("density"), 0f, $"{id} keeps today's density");
                Assert.AreEqual(kg, Materials.KgM3(id, -1f), 0f, $"{id} is read from the table");
            }
        }

        [Test]
        public void TheFireStartsFromTheTable()
        {
            var w = new WoodFire(new WoodFireSettings());
            Assert.AreEqual(500f, w.WoodKgM3, 0f); Assert.AreEqual(2600f, w.RockKgM3, 0f); Assert.AreEqual(4000f, w.OreKgM3, 0f);
            Assert.AreEqual(7800f, w.MetalKgM3, 0f); Assert.AreEqual(500f, w.PlankKgM3, 0f); Assert.AreEqual(7800f, w.PlateKgM3, 0f);
        }

        [Test]
        public void TheSheetHasNoDensityRowsAnyMore()
        {
            var sheet = File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"));
            foreach (var (id, _) in Before) StringAssert.DoesNotContain($"haul.{id}_kg_m3,", sheet, "one place: the density is only in materials.csv");
        }

        [Test]
        public void AMaterialWithNoRowKeepsTheNumberGiven()
        {
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("MATERIALS: no density for no_such_stuff"));
            Assert.AreEqual(123f, Materials.KgM3("no_such_stuff", 123f), 0f);
        }
    }
}
