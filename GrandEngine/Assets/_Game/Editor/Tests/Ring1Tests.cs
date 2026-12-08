using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R1: the small warm base (no ore inside) and one ore field ring1_field_m out with a coal seam beside it.
    public class Ring1Tests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Ring1.OnForTest = 1; Heat.Points.Clear(); }
        [TearDown] public void Down() { Heat.Points.Clear(); FreshStatics.End(); }

        [Test]
        public void R1_OneFieldOutInTheCold_CoalSeamBeside_NoOreInTheWarm()
        {
            Ring1.SetHeat();
            var m = OrePatches.Generate(77);
            Assert.AreEqual(2, m.Count, "one ore field and one coal seam; the four starting patches are off");
            Assert.AreEqual(OreType.Iron, m[0].type); Assert.AreEqual(OreType.Coal, m[1].type);

            var b = Ring1.Base; var c = Grid.ToWorld(m[0].Centre) - b; c.y = 0f;
            Assert.AreEqual(Knobs.Get("ring1_field_m", 80f), c.magnitude, 2f, "the field's centre is ring1_field_m from the base");
            int sz = Knobs.GetI("ring1_field_size", 16);
            Assert.GreaterOrEqual(m[0].Tiles, 6 * 4 + 20, "room for at least 6 drills (2 x 2) with space between");
            Assert.Greater(m[1].Tiles, 0, "the seam has coal");

            // the seam sits beside the field (within a seam's width of its box), not out in the cold elsewhere
            var f = m[0]; var s = m[1];
            float gapX = Mathf.Max(0, Mathf.Max(s.x0 - (f.x0 + f.w), f.x0 - (s.x0 + s.w)));
            float gapY = Mathf.Max(0, Mathf.Max(s.y0 - (f.y0 + f.h), f.y0 - (s.y0 + s.h)));
            Assert.LessOrEqual(Mathf.Max(gapX, gapY), Knobs.Get("ring1_coal_gap_m", 2f) + 2f, "the coal seam is at the field");

            // no ore tile anywhere in the warm (home heat source, bunk, the Engine's ring)
            foreach (var p in m)
                for (int i = 0; i < p.amt.Length; i++)
                    if (p.amt[i] > 0) Assert.IsFalse(Heat.WarmAt(Grid.ToWorld(p.TileAt(i))), $"ore at {p.TileAt(i)} is inside the warm area");
        }

        [Test]
        public void R1_WarmBase_HomeHeatAndScrapPileInside_FieldIsCold_OffMeansOldMap()
        {
            Ring1.SetHeat();
            Assert.IsTrue(Heat.WarmAt(Ring1.HomeHeatPos), "the home heat source is warm");
            Assert.IsTrue(Heat.WarmAt(Ring1.ScrapPos), "the scrap pile is inside the warm area");
            Assert.IsTrue(Heat.WarmAt(Ring1.BunkPos), "the bunk is warm");
            Assert.IsFalse(Heat.WarmAt(Grid.ToWorld(Ring1.FieldCentre)), "the field is out in the cold");
            var home = Heat.Points.Find(p => p.name == "home"); var bunk = Heat.Points.Find(p => p.name == "bunk");
            Assert.AreEqual(Knobs.Get("ring1_home_heat", 10f), home.heat, "the home heat source has heat number 10 (sheet section 7)");
            Assert.AreEqual(0f, bunk.heat, "the bunk's warm spot calls no visit");

            Ring1.OnForTest = 0; Ring1.SetHeat();
            Assert.AreEqual(0, Heat.Points.Count, "off: no ring 1 heat points");
            Assert.AreEqual(4, OrePatches.Generate(77).Count, "off: the old four patches");
        }
    }
}
