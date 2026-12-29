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
    // rows carry the numbers the fallbacks give today (the thing dumps). material and volume stay "not set" until Coder 6's pieces.
    // The materials table has its shape and no rows. Until step 1c moves the readers, this keeps the table and the asset from drifting apart.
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
            foreach (var r in t.Rows) Assert.That(r.Text("today"), Is.EqualTo("carry").Or.EqualTo("fallback").Or.EqualTo("made"), $"{r.Id}: today");
        }

        [Test]
        public void EveryCarryRowReadsWhatTheCarryTableGivesToday()
        {
            var carry = Carry(); Assert.IsNotNull(carry, "the carry table asset");
            var rows = Load("things").Rows.Where(r => r.Text("today") == "carry").ToList();
            Assert.AreEqual(carry.weights.Count, rows.Count, "one carry row a carry-table row");
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i]; var c = carry.weights[i];
                Assert.AreEqual(c.id, r.Id, $"row {i + 1}: id");
                Assert.AreEqual(c.kg, r.Number("kg"), 0f, $"{r.Id}: kg");
                Assert.AreEqual(c.stack, r.Whole("stack"), $"{r.Id}: stack");
            }
        }

        [Test]
        public void EveryFallbackRowHasNoCarryRowAndTodaysFallbackNumbers()
        {
            var carry = Carry(); var t = Load("things");
            var fb = t.Rows.Where(r => r.Text("today") == "fallback").ToList();
            CollectionAssert.AreEquivalent(new[] { "boughs", "flake", "machine_scrap", "ammo_box", "powder_tin", "magazine" }, fb.Select(r => r.Id).ToArray());
            foreach (var r in fb)
            {
                Assert.IsFalse(carry.Knows(r.Id), $"{r.Id}: a fallback row must have no carry row (the reader would then skip a live number)");
                Assert.AreEqual(carry.otherKg, r.Number("kg"), 0f, $"{r.Id}: kg is the carry table's fallback");
                Assert.AreEqual(r.Id == "magazine" ? 6 : 5, r.Whole("stack"), $"{r.Id}: stack is what the packs give today (magazine: the crash world's 6)");
            }
        }

        // carried comes from Coder 6's list (survival/haul-weight-1 reports/world/things-1/things.csv), matched by id; the things not in
        // that list stay not set (reports/office/rework-1). Any word but pack / hands / hauled / fixed is refused.
        [Test]
        public void CarriedIsOneOfFourWordsOrNotSet()
        {
            var t = Load("things");
            var notSet = t.Rows.Where(r => !r.Has("carried")).Select(r => r.Id).ToArray();
            CollectionAssert.AreEquivalent(new[] { "burnt", "rifle_mag", "component", "powder", "flashbang", "shotgun", "sniper", "mg", "pistol_mag",
                "shotgun_shells", "sniper_clip", "mg_belt", "mod", "pickaxe", "mount", "coal" }, notSet, "not in Coder 6's list");
            CollectionAssert.AreEquivalent(new[] { "rifle", "launcher", "pistol" }, t.Rows.Where(r => r.Has("carried") && r.Text("carried") == "hands").Select(r => r.Id).ToArray());
            Assert.IsTrue(t.Rows.Where(r => r.Has("carried") && r.Text("today") != "made").All(r => r.Text("carried") == "pack" || r.Text("carried") == "hands"), "today's things are pack or hands");
            var bad = TableReader.Parse(TableReader.Spec("things"), "id,kg,stack,material,volume_l,today,carried\nx,1,1,,,carry,pocket\n", "t.csv");
            Assert.IsTrue(bad.Refused, "a word outside the four is refused");
        }

        // ASH-1: one made row, of ash; it is never carried
        [Test]
        public void OneMadeRowOfAsh()
        {
            var t = Load("things");
            var made = t.Rows.Where(r => r.Text("today") == "made").ToArray();
            Assert.AreEqual(1, made.Length);
            Assert.AreEqual("ash", made[0].Text("material"));
            Assert.AreEqual("fixed", made[0].Text("carried"));
        }

        [Test]
        public void MaterialAndVolumeAreNotSetYet()
        {
            foreach (var r in Load("things").Rows.Where(r => r.Text("today") != "made")) { Assert.IsFalse(r.Has("material"), $"{r.Id}: material"); Assert.IsFalse(r.Has("volume_l"), $"{r.Id}: volume_l"); }
        }

        [Test]
        public void TheMaterialsTableHasItsShapeAndNoRows()
        {
            var t = Load("materials");
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults)); Assert.AreEqual(0, t.Rows.Count);
            var cols = TableReader.Spec("materials").Columns.Select(c => c.Name).ToArray();
            CollectionAssert.AreEqual(new[] { "density", "bullet", "blast", "cut", "crush", "heat", "takes_heat", "holds_heat", "loses_heat", "at", "hit_sound", "debris", "source" }, cols);
            var one = TableReader.Parse(TableReader.Spec("materials"), "id,density,bullet,blast,cut,crush,heat,takes_heat,holds_heat,loses_heat,at,hit_sound,debris,source\nsteel,7850,,,,,,,,,soften:600;melt:1510,,,test\n", "m.csv");
            Assert.IsFalse(one.Refused, string.Join(" | ", one.Faults));
            Assert.IsFalse(one["steel"].Has("bullet"), "an empty harm share is not set, never 0");
            Assert.AreEqual(2, one["steel"].Pairs("at").Count); Assert.AreEqual(600f, one["steel"].Pairs("at")[0].Value);
        }
    }
}
