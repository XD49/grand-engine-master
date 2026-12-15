using System.Collections.Generic;
using GE.Survival.Terrain;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Items.Tests
{
    // ITEMS-1 steps 1-2: the table and the placement rules on a made-up land (no valley needed).
    public class ItemsTests
    {
        // a flat strip: Open floor everywhere, a river along z = 0 (water for z < 0), a pond around (200, 200); one tree per 40 m cell
        sealed class FakeLand : ILandFacts
        {
            public SubBiome Everywhere = SubBiome.Open; public float Wind = 1.3f; public bool Trees = true;
            public SubBiome Sub(float x, float z) => z < 0f ? SubBiome.Water : Everywhere;
            public float Height(float x, float z) => 0f;
            public float SlopeDeg(float x, float z) => 0f;
            public float WindShare(float x, float z) => Wind;
            public WaterFact Water(float x, float z, float reach)
            {
                if (Mathf.Abs(z) > reach) return WaterFact.None;
                return new WaterFact { Kind = WaterKind.Running, Edge = z, Level = 0f, Bend = x < 0f ? -1 : +1 };
            }
            public bool NearRunning(float x, float z, float reach) => Mathf.Abs(z) <= reach;
            public void TreesIn(Rect a, List<TreeFact> into)
            {
                if (!Trees) return;
                for (int cz = Mathf.FloorToInt(a.yMin / 40f); cz <= Mathf.FloorToInt(a.yMax / 40f); cz++)
                    for (int cx = Mathf.FloorToInt(a.xMin / 40f); cx <= Mathf.FloorToInt(a.xMax / 40f); cx++)
                    { var p = new Vector2(cx * 40f + 20f, cz * 40f + 20f); if (a.Contains(p) && p.y > 0f) into.Add(new TreeFact { At = p, Kind = TreeKind.LiveSpruce, Cx = cx, Cz = cz }); }
            }
            public bool NearestTree(float x, float z, float reach, out TreeFact tree)
            {
                var l = new List<TreeFact>(); TreesIn(new Rect(x - reach, z - reach, 2f * reach, 2f * reach), l);
                tree = default; float best = reach; bool f = false;
                foreach (var t in l) { float d = Vector2.Distance(t.At, new Vector2(x, z)); if (d <= best) { best = d; tree = t; f = true; } }
                return f;
            }
            public Vector2 Spawn => Vector2.zero;
        }

        static ItemTable Table() => ItemTable.CreateDefault();

        [Test]
        public void TheTableHasTheSheetsElevenThings()
        {
            var t = Table(); Assert.AreEqual(11, t.rows.Count);
            var ids = new HashSet<string>(); foreach (var r in t.rows) Assert.IsTrue(ids.Add(r.id), "ids are unique: " + r.id);
            Assert.AreEqual(25f, t.beatM, "the Lead's beat");
            Assert.IsTrue(t.Row("boulder").beat && t.Row("machine").beat);
        }

        [Test]
        public void SameSeedSameThingsWhateverTheCellOrder()
        {
            var t = Table(); var land = new FakeLand(); var area = new Rect(-200f, -100f, 400f, 300f);
            var a = new ItemPlacer(t, land, 3).Area(area);
            var b = new ItemPlacer(t, land, 3); var back = new List<PlacedItem>();
            b.CellOf(area.xMin, area.yMin, out int x0, out int z0); b.CellOf(area.xMax, area.yMax, out int x1, out int z1);
            for (int cz = z1; cz >= z0; cz--) for (int cx = x1; cx >= x0; cx--) b.Cell(cx, cz, back);
            Assert.Greater(a.Count, 20);
            var set = new HashSet<string>(); foreach (var it in a) set.Add(it.Key + it.At);
            Assert.AreEqual(a.Count, back.Count); foreach (var it in back) Assert.IsTrue(set.Contains(it.Key + it.At), it.Key);
            var c = new ItemPlacer(t, land, 4).Area(area); int same = 0; foreach (var it in c) if (set.Contains(it.Key + it.At)) same++;
            Assert.Less(same, c.Count / 4, "another seed, other places");
        }

        [Test]
        public void KeysAreUniqueAndStable()
        {
            var items = new ItemPlacer(Table(), new FakeLand(), 1).Area(new Rect(-300f, -100f, 600f, 400f));
            var keys = new HashSet<string>(); foreach (var it in items) Assert.IsTrue(keys.Add(it.Key), "unique " + it.Key);
            var one = items[items.Count / 2]; var again = new ItemPlacer(Table(), new FakeLand(), 1).Cell(one.Cx, one.Cz);
            Assert.IsTrue(again.Exists(i => i.Key == one.Key && i.At == one.At), "the same key comes back from its cell alone");
        }

        [Test]
        public void SpacingAndTheBeatHold()
        {
            var t = Table(); var land = new FakeLand { Trees = false };
            t.Row("boulder").perHa = 5f; t.Row("machine").perHa = 5f; t.Row("machine").maxM = 0f;
            var items = new ItemPlacer(t, land, 2).Area(new Rect(-400f, 20f, 800f, 600f));
            var beat = items.FindAll(i => i.Id == "boulder" || i.Id == "machine");
            Assert.Greater(beat.Count, 10);
            for (int i = 0; i < beat.Count; i++) for (int j = i + 1; j < beat.Count; j++)
            {
                float d = Vector2.Distance(new Vector2(beat[i].At.x, beat[i].At.z), new Vector2(beat[j].At.x, beat[j].At.z));
                Assert.GreaterOrEqual(d, beat[i].Id == beat[j].Id ? t.Row(beat[i].Id).spacingM : t.beatM, $"{beat[i].Key} vs {beat[j].Key}");
            }
        }

        [Test]
        public void BankThingsKeepToTheirSideOfTheBend()
        {
            var t = Table(); var land = new FakeLand { Everywhere = SubBiome.River };
            var items = new ItemPlacer(t, land, 1).Area(new Rect(-300f, -20f, 600f, 40f));
            int cob = 0, jam = 0, rock = 0;
            foreach (var it in items)
            {
                if (it.Id == "cobble" && it.Member == 0) { cob++; Assert.Less(it.At.x, 0f, "gravel on the inside"); Assert.That(it.At.z, Is.InRange(0f, 3f)); }
                if (it.Id == "log_jam") { jam++; Assert.Greater(it.At.x, 0f, "jams on the outside"); }
                if (it.Id == "edge_rock") { rock++; Assert.That(it.At.z, Is.InRange(-0.6f, 0.4f), "on the water line"); }
            }
            Assert.Greater(cob, 0); Assert.Greater(jam, 0); Assert.Greater(rock, 0);
        }

        [Test]
        public void TreeThingsFollowTheirTrees()
        {
            var t = Table(); var land = new FakeLand { Everywhere = SubBiome.Spruce };
            var items = new ItemPlacer(t, land, 1).Area(new Rect(0f, 0f, 400f, 400f));
            int twigs = 0;
            foreach (var it in items)
            {
                if (it.Id != "twigs" && it.Id != "boughs") continue; twigs++;
                Assert.IsTrue(land.NearestTree(it.At.x, it.At.z, 2.01f, out _), "next to a trunk: " + it.Key);
            }
            Assert.Greater(twigs, 50);
            Assert.IsFalse(items.Exists(i => i.Id == "dead_tree"), "no burned trees in a spruce island");
        }

        [Test]
        public void StandInTreesUseTerrainTreesOwnNumbers()
        {
            // STAND-IN check: the copied rule must use TerrainTrees' current values (the rule's code is copied; see LandFacts.cs)
            var go = new GameObject("tt"); var tt = go.AddComponent<TerrainTrees>();
            try
            {
                Assert.AreEqual(ValleyLandFacts.DefTreeCellM, tt.cellM); Assert.AreEqual(ValleyLandFacts.DefTreeChance, tt.chance);
                Assert.AreEqual(ValleyLandFacts.DefTreeClearM, tt.clearM); Assert.AreEqual(ValleyLandFacts.DefTreeMaxSlopeDeg, tt.maxSlopeDeg);
                Assert.AreEqual(ValleyLandFacts.DefTreeSeed, tt.seed);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
