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
            public bool IsWater(float x, float z) => z < 0f;
            public bool WaterWithin(float x, float z, float reach) => Water(x, z, reach).Kind != WaterKind.None;
            // the river's line: z = -5 (half width 5), in 20 m pieces, K = the piece's number from x = -10000
            public void RiverIn(Rect a, List<RiverSeg> into)
            {
                if (a.yMin > -5f || a.yMax < -5f) return;
                for (int i = Mathf.FloorToInt(a.xMin / 20f); i <= Mathf.FloorToInt(a.xMax / 20f); i++)
                    into.Add(new RiverSeg { K = i + 500, A = new Vector2(i * 20f, -5f), B = new Vector2(i * 20f + 20f, -5f), HalfWidth = 5f, ArcA = (i + 500) * 20f });
            }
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

        // ITEMS-TAKEN-1. The proof it could hurt: two seeds give things with the SAME key at other places...
        [Test]
        public void Two_seeds_share_keys_for_other_things()
        {
            var t = Table(); var land = new FakeLand(); var area = new Rect(-200f, -100f, 400f, 300f);
            var a = new Dictionary<string, Vector3>(); foreach (var it in new ItemPlacer(t, land, 3).Area(area)) a[it.Key] = it.At;
            int shared = 0, elsewhere = 0;
            foreach (var it in new ItemPlacer(t, land, 4).Area(area)) if (a.TryGetValue(it.Key, out var at)) { shared++; if ((at - it.At).sqrMagnitude > 0.01f) elsewhere++; }
            Assert.Greater(shared, 0, "a key has no seed in it: the same key comes on both seeds"); Assert.Greater(elsewhere, 0, "and names another thing there");
            Debug.Log($"ITEMS-TAKEN-1: seeds 3 and 4, {a.Count} things on seed 3: {shared} keys come on both seeds, {elsewhere} of them at another place");
        }
        // ...and the mend: the taken list is emptied when the land is another seed, and only then
        [Test]
        public void The_taken_list_is_emptied_for_another_seed_and_kept_for_the_same_one()
        {
            var go = new GameObject("rig"); var r = go.AddComponent<ItemsRig>();
            try
            {
                r.TakenForSeed(3); string key = ItemsRig.KeyOf(1, 2, "cobble", 5, 0); r.Taken.Add(key);
                r.TakenForSeed(3); Assert.IsTrue(r.Taken.Contains(key), "the same seed made again (a restart, a scale step): picked up stays picked up");
                r.TakenForSeed(4); Assert.AreEqual(0, r.Taken.Count, "another seed: the old land's list is gone"); Assert.AreEqual(0, r.TakenNow.Count);
                r.Taken.Add(key); r.TakenForSeed(3); Assert.AreEqual(0, r.Taken.Count, "and back on the first seed it is that land's again, empty");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // KEPT-SEED-1: the kept store's leftovers (rows dropped by the pairing, pages come in) go with the taken list when the seed changes in one Play
        [Test]
        public void The_kept_leftovers_are_emptied_for_another_seed_and_kept_for_the_same_one()
        {
            var go = new GameObject("rig"); var r = go.AddComponent<ItemsRig>();
            try
            {
                r.TakenForSeed(3); r.KeptRememberForCheck(7u, 1.5f, -2.25f, new Rect(0f, 0f, 64f, 64f));
                r.TakenForSeed(3); Assert.AreEqual(1, r.KeptDroppedKeys, "the same seed made again: the dropped rows stay"); Assert.AreEqual(1, r.KeptPagesKept);
                r.TakenForSeed(4); Assert.AreEqual(0, r.KeptDroppedKeys, "another seed: the old land's dropped rows are gone"); Assert.AreEqual(0, r.KeptPagesKept, "and its pages");
                r.KeptRememberForCheck(7u, 1.5f, -2.25f, new Rect(0f, 0f, 64f, 64f)); r.TakenForSeed(3);
                Assert.AreEqual(0, r.KeptDroppedKeys, "back on the first seed: that land's again, empty"); Assert.AreEqual(0, r.KeptPagesKept);
            }
            finally { Object.DestroyImmediate(go); }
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
        public void OpenPiecesKeepTheirSpacingAndGiveWayToTheRowsOwnSpots()
        {
            // OPEN-SPEED: open cobbles keep openSpacingM from each other and from the row's own (bank) spots; the bank spots are
            // the same with or without the open pieces
            var land = new FakeLand { Trees = false }; var area = new Rect(-128f, -40f, 256f, 160f);
            var t0 = Table(); var c0 = t0.Row("cobble"); c0.openPerHa = 0f;
            var bankOnly = new ItemPlacer(t0, land, 3).Area(area).FindAll(i => i.Id == "cobble");
            var t = Table(); var c = t.Row("cobble"); c.openPerHa = 450f; c.openSpacingM = 3f;
            var all = new ItemPlacer(t, land, 3).Area(area).FindAll(i => i.Id == "cobble");
            var open = all.FindAll(i => i.K >= 1 << 20); var bank = all.FindAll(i => i.K < 1 << 20);
            Assert.Greater(open.Count, 100); Assert.Greater(bank.Count, 0);
            CollectionAssert.AreEquivalent(bankOnly.ConvertAll(i => i.Key), bank.ConvertAll(i => i.Key), "the bank spots are unchanged by the open pieces");
            string near = null; float least = 999f;
            foreach (var o in open)
                foreach (var e in all)
                {
                    if (e.Key == o.Key || (e.K < 1 << 20 && e.Member > 0)) continue; // a bank patch's spread members are not spots
                    float dx = o.At.x - e.At.x, dz = o.At.z - e.At.z, d2 = dx * dx + dz * dz;
                    if (d2 < least * least) { least = Mathf.Sqrt(d2); if (least < 3f) near = $"{o.Key} vs {e.Key}"; }
                }
            Assert.IsNull(near, $"open pieces closer than 3 m: {near} ({least:0.00} m)");
        }

        [Test]
        public void HiddenIdsMakeNothingAndChangeNothingElse()
        {
            var land = new FakeLand(); var area = new Rect(-200f, -40f, 400f, 300f);
            var all = new ItemPlacer(Table(), land, 4).Area(area);
            var hid = new ItemPlacer(Table(), land, 4) { Hidden = new HashSet<string> { "cobble" } }.Area(area);
            Assert.Greater(all.FindAll(i => i.Id == "cobble").Count, 0);
            Assert.AreEqual(0, hid.FindAll(i => i.Id == "cobble").Count);
            CollectionAssert.AreEquivalent(all.FindAll(i => i.Id != "cobble").ConvertAll(i => i.Key), hid.ConvertAll(i => i.Key));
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
        public void BankThingsComeByMetresOfBank()
        {
            // edge rock alone, no spacing: about perBankM x line length x (the bank side's share: one side of the fake river is dry land)
            var t = Table(); var rock = t.Row("edge_rock"); rock.spacingM = 0f; rock.perBankM = 0.1f;
            t.rows.RemoveAll(r => r != rock);
            var items = new ItemPlacer(t, new FakeLand(), 5).Area(new Rect(-500f, -64f, 1000f, 128f));
            Assert.That(items.Count, Is.InRange(30, 70), "1000 m x 0.1 a metre x half (one bank)");
            rock.perBankM = 0.2f; var twice = new ItemPlacer(t, new FakeLand(), 5).Area(new Rect(-500f, -64f, 1000f, 128f));
            Assert.That(twice.Count, Is.InRange(items.Count * 3 / 2, items.Count * 5 / 2), "twice the rate, about twice the things");
        }

        [Test]
        public void RocksAreRealObjectsWithMassFromVolume()
        {
            var t = Table(); var b = t.Row("boulder"); var it = new PlacedItem { Row = t.rows.IndexOf(b), Id = b.id, At = Vector3.zero, Yaw = 30f };
            var go = ItemShapes.Make(b, it, 0f, Vector3.zero);
            try
            {
                var rb = go.GetComponent<Rigidbody>(); Assert.IsNotNull(rb); Assert.IsTrue(rb.isKinematic, "kinematic until disturbed");
                float v = Mathf.PI / 6f * b.size.x * b.size.y * b.size.z; Assert.AreEqual(v * 2600f, rb.mass, 1f, "ellipsoid volume x 2600 kg/m3");
                Assert.IsNotNull(go.GetComponent<Collider>()); Assert.AreEqual(rb.mass, go.GetComponent<ItemThing>().MassKg, 1e-3f);
                var twig = t.Row("twigs"); var g2 = ItemShapes.Make(twig, new PlacedItem { Row = t.rows.IndexOf(twig), Id = twig.id }, 0f, Vector3.zero);
                Assert.IsNull(g2.GetComponent<Rigidbody>()); Object.DestroyImmediate(g2);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void ItemTreesUseTheRuleTheTreeViewPlantsWith()
        {
            // the items read TerrainTrees.TreeInCell with TreeRule.Default; the view plants with its own fields: they must agree
            var go = new GameObject("tt"); var tt = go.AddComponent<TerrainTrees>(); var d = TerrainTrees.TreeRule.Default;
            try
            {
                Assert.AreEqual(d.CellM, tt.cellM); Assert.AreEqual(d.Chance, tt.chance);
                Assert.AreEqual(d.ClearM, tt.clearM); Assert.AreEqual(d.MaxSlopeDeg, tt.maxSlopeDeg);
            }
            finally { Object.DestroyImmediate(go); }
        }
    
        // ---------------- step 4 ----------------
        [Test]
        public void KindlingSourcesBecomeOneCountCobbleAndFlakeGoToThePack()
        {
            var t = ItemTable.CreateDefault(); var pack = new ItemsPack();
            foreach (var id in new[] { "reeds", "twigs", "charred_bark", "grass" }) { Assert.AreEqual(ItemsPack.Kindling, ItemsPack.Into(t.Row(id)), id); Assert.IsTrue(pack.Add(t.Row(id))); }
            Assert.AreEqual(4, pack.Count(ItemsPack.Kindling), "one counted item for all four kindling sources (count 1 each: placeholder)");
            Assert.AreEqual("cobble", ItemsPack.Into(t.Row("cobble"))); Assert.IsTrue(pack.Add(t.Row("cobble"))); Assert.AreEqual(1, pack.Count("cobble"));
            pack.Add(ItemsPack.Flake, 1); Assert.AreEqual(1, pack.Count(ItemsPack.Flake));
            foreach (var id in new[] { "log_jam", "dead_tree", "edge_rock", "boulder", "machine" }) { Assert.IsNull(ItemsPack.Into(t.Row(id)), id + " stays in the world"); Assert.IsFalse(pack.Add(t.Row(id))); }
            Assert.IsTrue(pack.Use("cobble")); Assert.IsFalse(pack.Use("cobble")); Assert.AreEqual(0, pack.Count("cobble"));
        }

        [Test]
        public void TheFTapIsUnchangedWithNoItemsHook()
        {
            Assert.IsNull(GE.Survival.FireScene.FireRig.ItemsCost, "no ItemsRig in an edit-mode test: the hook is empty");
            Assert.IsNull(GE.Survival.FireScene.FireRig.ItemsTake);
            // an empty hook gives MaxValue: never taken, whatever the fire pieces and trunk ends cost (the tap goes on as before)
            foreach (var e in new[] { 0f, 5f, float.MaxValue }) foreach (var p in new[] { 0f, 5f, float.MaxValue })
                Assert.IsFalse(GE.Survival.FireScene.FireRig.TapTakesItem(float.MaxValue, e, p));
            Assert.IsTrue(GE.Survival.FireScene.FireRig.TapTakesItem(3f, float.MaxValue, float.MaxValue), "an item alone in reach is taken");
            Assert.IsTrue(GE.Survival.FireScene.FireRig.TapTakesItem(3f, 9f, 9f), "the looked-at item wins");
            Assert.IsFalse(GE.Survival.FireScene.FireRig.TapTakesItem(9f, float.MaxValue, 3f), "a fire piece looked at wins over an item");
            Assert.IsFalse(GE.Survival.FireScene.FireRig.TapTakesItem(9f, 3f, float.MaxValue), "a trunk end looked at wins over an item");
        }

        [Test]
        public void SmallThingsGetATriggerBoxRealObjectsASolidOne()
        {
            var t = ItemTable.CreateDefault();
            for (int i = 0; i < t.rows.Count; i++)
            {
                var r = t.rows[i]; if (r.place == Place.TreeItself) continue;
                var go = ItemShapes.Make(r, new PlacedItem { Row = i, Id = r.id, Tree = Vector2.zero, HasTree = r.TreeRow }, 0f, Vector3.zero);
                try
                {
                    var box = go.GetComponent<BoxCollider>(); Assert.IsNotNull(box, r.id + " has a collider");
                    bool small = ItemsPack.Into(r) != null; Assert.AreEqual(small, box.isTrigger, r.id + (small ? ": a trigger (picked up, not walked into)" : ": solid"));
                    if (small) { Assert.IsNull(go.GetComponent<Rigidbody>(), r.id); Assert.Greater(box.size.x * box.size.y * box.size.z, 0f, r.id); }
                    Assert.AreEqual(i, go.GetComponent<ItemThing>().Row, r.id);
                }
                finally { Object.DestroyImmediate(go); }
            }
        }

        [Test]
        public void MadeInStepsIsTheSameThingAsMadeAtOnce()
        {
            var t = ItemTable.CreateDefault(); var steps = new List<ItemShapes.Step>();
            for (int i = 0; i < t.rows.Count; i++)
            {
                var r = t.rows[i]; if (r.place == Place.TreeItself) continue; var it = new PlacedItem { Row = i, Id = r.id, Tree = Vector2.zero, HasTree = r.TreeRow };
                var a = ItemShapes.Make(r, it, 0f, Vector3.zero); steps.Clear(); var b = ItemShapes.Make(r, it, 0f, Vector3.zero, steps);
                try
                {
                    Assert.AreEqual(0, b.transform.childCount, r.id + ": only the root at first"); Assert.IsNull(b.GetComponent<Collider>(), r.id);
                    foreach (var st in steps) ItemShapes.Run(st);
                    Assert.AreEqual(a.transform.childCount, b.transform.childCount, r.id);
                    Assert.AreEqual(a.GetComponent<BoxCollider>().size, b.GetComponent<BoxCollider>().size, r.id);
                    Assert.AreEqual(a.GetComponent<Rigidbody>() != null, b.GetComponent<Rigidbody>() != null, r.id);
                }
                finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
            }
        }
    
        [Test]
        public void TheFTapHooksNeverCallADeadRig()
        {
            var go = new GameObject("rig"); var r = go.AddComponent<ItemsRig>();
            try
            {
                ItemsRig.Hook(r); Assert.IsNotNull(GE.Survival.FireScene.FireRig.ItemsCost);
                Object.DestroyImmediate(go); // destroyed without its OnDisable (the worst case)
                Assert.AreEqual(float.MaxValue, GE.Survival.FireScene.FireRig.ItemsCost(Vector2.up, Vector2.zero, Vector2.zero), "a dead rig finds nothing");
                Assert.IsFalse(GE.Survival.FireScene.FireRig.ItemsTake(), "a dead rig takes nothing");
                Assert.IsFalse(GE.Survival.FireScene.FireRig.TapTakesItem(GE.Survival.FireScene.FireRig.ItemsCost(Vector2.up, Vector2.zero, Vector2.zero), 9f, 9f), "so the tap goes on as with no hook");
                ItemsRig.Unhook(r); // what OnDisable does on destroy and on a scene unload
                Assert.IsNull(GE.Survival.FireScene.FireRig.ItemsCost); Assert.IsNull(GE.Survival.FireScene.FireRig.ItemsTake);
                var other = new GameObject("other").AddComponent<ItemsRig>(); ItemsRig.Hook(other); ItemsRig.Unhook(r);
                Assert.IsNotNull(GE.Survival.FireScene.FireRig.ItemsCost, "unhooking an old rig leaves a newer rig's hook"); ItemsRig.Unhook(other); Object.DestroyImmediate(other.gameObject);
                Assert.IsNull(GE.Survival.FireScene.FireRig.ItemsCost);
            }
            finally { if (go) Object.DestroyImmediate(go); GE.Survival.FireScene.FireRig.ItemsCost = null; GE.Survival.FireScene.FireRig.ItemsTake = null; }
        }

        // ---------------- step 5 ----------------
        [Test]
        public void TakenThingsGoIntoTheirPageAndComeBackThroughASave()
        {
            var t = ItemTable.CreateDefault(); var hashes = new HashSet<int>();
            foreach (var r in t.rows) { int h = ItemsRig.IdHash(r.id); Assert.Less(h, 1 << 24, r.id); Assert.IsTrue(hashes.Add(h), "two ids share a hash: " + r.id); Assert.AreEqual(h, (int)(float)h, "exact in a float"); }
            var things = new List<ItemsRig.TakenThing>
            {
                new ItemsRig.TakenThing { Cx = -3, Cz = 7, IdHash = ItemsRig.IdHash("cobble"), K = 12, Member = 0, X = -170.25f, Z = 460.5f },
                new ItemsRig.TakenThing { Cx = -3, Cz = 7, IdHash = ItemsRig.IdHash("reeds"), K = 4, Member = 9, X = -150f, Z = 470f },
                new ItemsRig.TakenThing { Cx = 5, Cz = 5, IdHash = ItemsRig.IdHash("twigs"), K = 1, Member = 2, X = 330f, Z = 330f }, // another page
            };
            var page = new Rect(-200f, 448f, 64f, 64f);
            var a = ItemsRig.Encode(things, page); Assert.IsNotNull(a); Assert.AreEqual(2 * 7, a.Length, "only the things on the page");
            Assert.IsNull(ItemsRig.Encode(things, new Rect(0f, 0f, 10f, 10f)), "a page with none gets nothing");
            // through the save's own page format
            var p = new GE.Survival.Core.GroundData.Page { W = 1, H = 1, Loose = new float[1], Packed = new float[1], GroundEdits = new Dictionary<int, GE.Survival.Core.CellEdit>(), Extra = new Dictionary<string, float[]> { [ItemsRig.PageKey] = a } };
            var ms = new System.IO.MemoryStream(); p.Write(new System.IO.BinaryWriter(ms)); ms.Position = 0;
            var back = ItemsRig.Decode(GE.Survival.Core.GroundData.Page.Read(new System.IO.BinaryReader(ms)).Extra[ItemsRig.PageKey]);
            Assert.AreEqual(2, back.Count);
            for (int k = 0; k < 2; k++)
            {
                Assert.AreEqual(things[k].Cx, back[k].Cx); Assert.AreEqual(things[k].Cz, back[k].Cz); Assert.AreEqual(things[k].IdHash, back[k].IdHash);
                Assert.AreEqual(things[k].K, back[k].K); Assert.AreEqual(things[k].Member, back[k].Member); Assert.AreEqual(things[k].X, back[k].X); Assert.AreEqual(things[k].Z, back[k].Z);
            }
            Assert.AreEqual(new PlacedItem { Cx = -3, Cz = 7, Id = "cobble", K = 12, Member = 0 }.Key, ItemsRig.KeyOf(-3, 7, "cobble", 12, 0), "the key read back is the placer's key");
        }
    }
}
