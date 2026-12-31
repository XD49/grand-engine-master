using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Inventory;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.Tests
{
    // REWORK-1 1b: the thing table (StreamingAssets/Tables/things.csv) loads clean and reads exactly what the running game gives today:
    // its "carry" rows are the carry table's rows (CarrySettings.asset), row for row, same order, same kilos, same stack; its "fallback"
    // rows carry the numbers the fallbacks give today (the thing dumps). material and volume: set for Coder 6's measured pieces (ONE-WEIGHT-1).
    // The materials table has its shape and (ONE-WEIGHT-1 step 1) the six densities. Until step 1c moves the readers, this keeps the table and the asset from drifting apart.
    public class ThingTableTests
    {
        static Table Load(string name) => TableReader.Parse(TableReader.Spec(name), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables", name + ".csv")), name + ".csv");
        static CarrySettings Carry() => AssetDatabase.LoadAssetAtPath<CarrySettings>("Assets/_Survival/Inventory/Resources/CarrySettings.asset");

        [Test]
        public void TheThingTableLoadsWithNoFault()
        {
            var t = Load("things");
            Assert.IsFalse(t.Refused, t.Why + " " + string.Join(" | ", t.Faults));
            Assert.AreEqual(0, t.Faults.Count, string.Join(" | ", t.Faults));
            foreach (var r in t.Rows) Assert.That(r.Text("today"), Is.EqualTo("carry").Or.EqualTo("fallback"), $"{r.Id}: today");
        }

        [Test]
        public void EveryCarryRowReadsWhatTheCarryTableGivesToday()
        {
            var carry = Carry(); Assert.IsNotNull(carry, "the carry table asset");
            var rows = Load("things").Rows.Where(r => r.Text("today") == "carry").ToList();
            // new things go in things.csv only, after the old ones (CarrySettings.cs). FOREST-ROWS-1: a rule, not the full list, so a new row
            // does not break it: today's new things are there in their order (Coder 6's snowshoes, shovel and plate kept), and any other new
            // row comes after the asset's rows too
            var newer = rows.Skip(carry.weights.Count).Select(r => r.Id).ToList(); int at = -1;
            foreach (var id in Parts.Append("charcoal").Append("head_lamp").Append("snowshoes").Append("shovel").Append("plate"))
            { int i = newer.IndexOf(id); Assert.Greater(i, at, $"{id}: a new carry row, after the asset's rows and in today's order"); at = i; }
            for (int i = 0; i < carry.weights.Count; i++)
            {
                var r = rows[i]; var c = carry.weights[i];
                Assert.AreEqual(c.id, r.Id, $"row {i + 1}: id");
                Assert.AreEqual(c.kg, r.Number("kg"), 0f, $"{r.Id}: kg");
                Assert.AreEqual(c.stack, r.Whole("stack"), $"{r.Id}: stack");
            }
        }

        // LOOT-1 (director 12-29): the five parts. Common ones stack high, rare ones low; nothing drops them yet and the land never lays them
        static readonly string[] Parts = { "wire", "moving_part", "power_cell", "chip", "lens" };
        [Test]
        public void TheFivePartsAreThingsHeCanCarryAndLayDown()
        {
            var t = Load("things"); var items = Resources.Load<ItemTable>("ItemTable"); Assert.IsNotNull(items);
            foreach (var id in Parts)
            {
                Assert.IsNotNull(t[id], id); Assert.AreEqual("pack", t[id].Text("carried"), $"{id}: carried"); Assert.Greater(t[id].Number("kg"), 0f, $"{id}: kg");
                var row = items.Row(id); Assert.IsNotNull(row, $"{id}: its row on the ground"); Assert.AreEqual(id, ItemsPack.Into(row), $"{id}: goes into the pack as itself");
                Assert.AreEqual(0f, row.perHa + row.perBankM + row.openPerHa + row.perTree, $"{id}: the land lays none");
                Assert.AreEqual(GreyShape.Box, row.shape, $"{id}: a plain box"); Assert.AreEqual(id == "chip" || id == "lens" ? "rare" : "normal", row.rarity, $"{id}: its rarity");
            }
            foreach (var rare in new[] { "chip", "lens" }) foreach (var common in new[] { "wire", "moving_part" })
                Assert.Less(t[rare].Whole("stack"), t[common].Whole("stack"), $"{rare} stacks lower than {common}");
            Assert.IsFalse(Rarities.Colour(items.Row("cobble").rarity, out _), "the old things keep their grey");
        }

        [Test]
        public void EveryRarityHasItsOwnColourInOneTable()
        {
            var t = Load("rarities"); Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults)); var items = Resources.Load<ItemTable>("ItemTable");
            CollectionAssert.AreEqual(new[] { "normal", "rare", "special", "unique" }, t.Rows.Select(r => r.Id).ToArray());
            Assert.AreEqual(4, t.Rows.Select(r => (r.Number("r"), r.Number("g"), r.Number("b"))).Distinct().Count(), "four colours");
            foreach (var row in items.rows) if (!string.IsNullOrEmpty(row.rarity)) Assert.IsTrue(t.Has(row.rarity), $"{row.id}: its rarity {row.rarity} is no row of rarities.csv");
            Assert.IsTrue(Rarities.Colour("rare", out var c)); Assert.AreEqual(t["rare"].Number("b"), c.b, 1e-4f, "the game reads the table");
        }

        [Test]
        public void EveryCellKindIsAThingAndHoldsCharge()
        {
            var t = Load("cells"); Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults)); var things = Load("things");
            Assert.IsNotNull(t["power_cell"], "the first cell");
            foreach (var r in t.Rows) { Assert.IsTrue(things.Has(r.Id), $"{r.Id}: no row in things.csv"); Assert.Greater(r.Number("charge"), 0f, $"{r.Id}: charge"); }
        }

        [Test]
        public void EveryFallbackRowHasNoCarryRowAndTodaysFallbackNumbers()
        {
            var carry = Carry(); var t = Load("things");
            var fb = t.Rows.Where(r => r.Text("today") == "fallback").ToList();
            // ONE-WEIGHT-1: twig, the kindling piece's pack name in the play world (LoopInventory.IdOf), so it weighs by volume with the switch on
            var today = new[] { "boughs", "flake", "machine_scrap", "ammo_box", "powder_tin", "magazine", "twig" };
            CollectionAssert.IsSubsetOf(today, fb.Select(r => r.Id).ToArray(), "today's fallback rows (FOREST-ROWS-1: a rule; a new fallback row may join)");
            foreach (var r in fb.Where(x => today.Contains(x.Id)))
            {
                Assert.IsFalse(carry.Knows(r.Id), $"{r.Id}: a fallback row must have no carry row (the reader would then skip a live number)");
                Assert.AreEqual(carry.otherKg, r.Number("kg"), 0f, $"{r.Id}: kg is the carry table's fallback");
                Assert.AreEqual(r.Id == "magazine" ? 6 : r.Id == "twig" ? 20 : 5, r.Whole("stack"), $"{r.Id}: stack is what the packs give today (magazine: the crash world's 6; twig: LoopSettings.stackTwig 20)");
            }
        }

        // carried comes from Coder 6's list (survival/haul-weight-1 reports/world/things-1/things.csv), matched by id; the things not in
        // that list stay not set (reports/office/rework-1). Any word but pack / hands / hauled / fixed is refused.
        [Test]
        public void CarriedIsOneOfFourWordsOrNotSet()
        {
            var t = Load("things");
            var notSet = t.Rows.Where(r => !r.Has("carried")).Select(r => r.Id).ToArray();
            // FOREST-ROWS-1: rules, not the full lists. Today's not-set things stay not set, today's hands things stay hands, and every
            // other one of today's rows is pack; a new row may be any of the four words
            CollectionAssert.IsSubsetOf(new[] { "burnt", "rifle_mag", "component", "powder", "flashbang", "shotgun", "sniper", "mg", "pistol_mag",
                "shotgun_shells", "sniper_clip", "mg_belt", "mod", "pickaxe", "mount", "coal" }, notSet, "not in Coder 6's list");
            var hands = new[] { "rifle", "launcher", "pistol" };
            foreach (var id in hands) Assert.AreEqual("hands", t[id].Text("carried"), id);
            foreach (var r in t.Rows.Where(r => r.Has("carried") && Today.Contains(r.Id) && !hands.Contains(r.Id))) Assert.AreEqual("pack", r.Text("carried"), $"{r.Id}: today's things are pack or hands");
            var bad = TableReader.Parse(TableReader.Spec("things"), "id,kg,stack,material,volume_l,today,carried\nx,1,1,,,carry,pocket\n", "t.csv");
            Assert.IsTrue(bad.Refused, "a word outside the four is refused");
        }

        // FOREST-ROWS-1: the rows of today (31 Dec), so the rules above can tell an old row from a new one
        static readonly string[] Today = { "stick", "kindling", "burnt", "cobble", "reeds", "matches", "scrap", "core", "axe", "tin", "bar", "officer", "injector",
            "rifle_mag", "mag", "shell", "rifle", "launcher", "stone", "metal", "component", "powder", "flare", "flashbang", "blanket", "pistol", "shotgun", "sniper",
            "mg", "pistol_mag", "shotgun_shells", "sniper_clip", "mg_belt", "mod", "coat", "clothes", "pickaxe", "mount", "coal", "boughs", "flake", "machine_scrap",
            "ammo_box", "powder_tin", "magazine", "wire", "moving_part", "power_cell", "chip", "lens", "charcoal", "head_lamp", "twig", "snowshoes", "shovel", "plate" };

        // FOREST-ROWS-1 job 2: every thing a recipe gives or takes is a row of things.csv, so no recipe can name a thing the pack does not know
        // FOREST-ITEMS-B item 5: the empty tin (its things.csv row is FOREST-ITEMS-B's) has a row on the ground, so it can lie at his feet
        [Test]
        public void TheEmptyTinCanLieOnTheGround()
        {
            var row = Resources.Load<ItemTable>("ItemTable").Row("empty_tin"); Assert.IsNotNull(row, "its row on the ground");
            Assert.AreEqual("empty_tin", ItemsPack.Into(row), "goes into the pack as itself"); Assert.AreEqual(0f, row.perHa + row.perBankM + row.openPerHa + row.perTree, "the land lays none");
        }

        [Test]
        public void EveryIdARecipeNamesIsAThing()
        {
            var t = Load("things");
            var lines = File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "Tables", "recipes.csv")).Where(l => l.Trim().Length > 0).ToList();
            var head = lines[0].Split(','); int gives = System.Array.IndexOf(head, "gives"), parts = System.Array.IndexOf(head, "parts"), noCoat = System.Array.IndexOf(head, "parts_no_coat");
            Assert.That(gives, Is.GreaterThanOrEqualTo(0)); Assert.That(parts, Is.GreaterThanOrEqualTo(0));
            int named = 0;
            foreach (var l in lines.Skip(1))
            {
                var c = l.Split(','); string id = c[0];
                var ids = new System.Collections.Generic.List<string>(); if (id != "bench" && id != "hauler") ids.Add(c[gives]); // the bench is a build (a hammer piece) and the hauler the haul's sledge in the world, not things
                foreach (int col in new[] { parts, noCoat }) if (col >= 0 && col < c.Length) foreach (var p in c[col].Split(';')) if (p.Trim().Length > 0) ids.Add(p.Split(':')[0].Trim());
                foreach (var x in ids) if (x.Length > 0) { named++; Assert.IsTrue(t.Has(x), $"recipes.csv {id}: {x} is not a row of things.csv"); }
            }
            Assert.Greater(named, 0);
        }

        [Test]
        public void IdsAreUniqueTodaysRowsAreThereAndEveryValueIsInRange()
        {
            var t = Load("things"); var ids = t.Rows.Select(r => r.Id).ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "every id once: " + string.Join(", ", ids.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key)));
            foreach (var id in Today) Assert.IsTrue(t.Has(id), $"{id}: today's row is there");
            foreach (var r in t.Rows) { Assert.That(r.Number("kg"), Is.InRange(0f, 500f), $"{r.Id}: kg"); Assert.That(r.Whole("stack"), Is.InRange(1, 999), $"{r.Id}: stack"); }
        }

        [Test]
        public void MaterialAndVolumeAreSetOnlyForTheMeasuredPieces()
        {
            // ONE-WEIGHT-1 step 2: Coder 6's measured pieces (reports/world/weights-1) and the small hand rock; the rest stay not set (OneWeightTests)
            var set = new[] { "stick", "kindling", "cobble", "flake", "twig", "charcoal" }; // CHARCOAL-1: the lump
            // BUILD-1: scrap and metal, by name, also name a material (the hammer pays by it) but no volume
            foreach (var r in Load("things").Rows) { Assert.AreEqual(set.Contains(r.Id) || OneWeightTests.PaysByMaterial.Contains(r.Id), r.Has("material"), $"{r.Id}: material"); Assert.AreEqual(set.Contains(r.Id), r.Has("volume_l"), $"{r.Id}: volume_l"); }
        }

        [Test]
        public void TheMaterialsTableHasItsShapeAndTheSixDensities()
        {
            var t = Load("materials"); // ONE-WEIGHT-1 step 1: the densities moved in (Fire/Tests/MaterialsTests checks their numbers)
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults));
            // FOREST-ROWS-1: today's materials first and in this order; a new one (FOREST-ITEMS-B's embers) comes after them and keeps this green
            CollectionAssert.AreEqual(new[] { "wood", "rock", "ore", "metal", "plank", "plate", "charcoal", "wood_frozen", "wood_dry_trunk" }, t.Rows.Select(r => r.Id).Take(9).ToArray());
            foreach (var r in t.Rows) { Assert.IsTrue(r.Has("density"), r.Id); Assert.IsTrue(r.Has("source"), r.Id); Assert.IsFalse(r.Has("heat"), $"{r.Id}: no heat harm is set"); } // HARM-1: bullet and blast are set to 1 on every row (Items/Tests/HarmTests checks them)
            var cols = TableReader.Spec("materials").Columns.Select(c => c.Name).ToArray();
            CollectionAssert.AreEqual(new[] { "density", "bullet", "blast", "cut", "crush", "heat", "takes_heat", "holds_heat", "loses_heat", "at", "hit_sound", "debris", "source" }, cols);
            var one = TableReader.Parse(TableReader.Spec("materials"), "id,density,bullet,blast,cut,crush,heat,takes_heat,holds_heat,loses_heat,at,hit_sound,debris,source\nsteel,7850,,,,,,,,,soften:600;melt:1510,,,test\n", "m.csv");
            Assert.IsFalse(one.Refused, string.Join(" | ", one.Faults));
            Assert.IsFalse(one["steel"].Has("bullet"), "an empty harm share is not set, never 0");
            Assert.AreEqual(2, one["steel"].Pairs("at").Count); Assert.AreEqual(600f, one["steel"].Pairs("at")[0].Value);
        }
    }
}
