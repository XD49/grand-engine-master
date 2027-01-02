using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Inventory.Make;
using NUnit.Framework;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1 step 1: the four tables load clean, point at each other, and say what today's makers take (the window must not
    // disagree with play while both live). The costs today live in numbers.csv (craft.*, clothes.cloth, lamp.cost_*) and LoopSettings
    // (axe: 1 stick + 1 cobble); a change there without the row fails here.
    public sealed class MakeBookTests
    {
        static string Dir => Path.Combine(UnityEngine.Application.streamingAssetsPath, "Tables");
        static Table T(TableSpec s)
        {
            var t = TableReader.Parse(s, File.ReadAllText(Path.Combine(Dir, s.Name + ".csv")), s.Name + ".csv");
            Assert.That(t.Refused, Is.False, $"{s.Name}: {t.Why} {string.Join("; ", t.Faults)}"); return t;
        }
        internal static MakeBook Book() => MakeBook.From(T(MakeTables.Recipes()), T(MakeTables.Stations()), T(MakeTables.Tabs()), T(MakeTables.Slots()));
        static Dictionary<string, float> Sheet()
        {
            var d = new Dictionary<string, float>();
            foreach (var line in File.ReadAllLines(Path.Combine(UnityEngine.Application.streamingAssetsPath, "Balance", "numbers.csv")))
            {
                var c = line.Split(','); if (c.Length > 1 && float.TryParse(c[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v)) d[c[0]] = v;
            }
            return d;
        }
        static int PartOf(Recipe r, string id) { foreach (var p in r.Parts) if (p.Id == id) return p.N; return 0; }

        [Test] public void TheFourTablesLoadAndPointAtEachOther()
        {
            var b = Book(); Assert.That(b.Faults, Is.Empty, string.Join("\n", b.Faults));
            Assert.That(b.Recipes.Count, Is.GreaterThanOrEqualTo(4)); Assert.That(b.Tabs.Count, Is.EqualTo(4));
            CollectionAssert.DoesNotContain(b.Tabs.ConvertAll(t => t.Id), "build", "no build tab: building is not in this job");
        }

        [Test] public void HandIsAlwaysThereAndTheBenchReachesFiveMetres()
        {
            var b = Book(); var hand = b.StationOf("hand"); var bench = b.StationOf("bench");
            Assert.That(hand.Always, Is.True); Assert.That(bench.Always, Is.False);
            var s = Sheet(); Assert.That(bench.NearM, Is.EqualTo(s["craft.near_bench_m"]), "materials count round the bench as today (craft.near_bench_m)");
            Assert.That(bench.ReachM, Is.EqualTo(5f));
        }

        [Test] public void TodayEveryMakeIsInstantAndTheWindowsStandInIsThreeSeconds()
        {
            foreach (var r in Book().Recipes) { Assert.That(r.MakeS, Is.EqualTo(0f), r.Id); Assert.That(r.Seconds(false), Is.EqualTo(0f)); Assert.That(r.Seconds(true), Is.EqualTo(3f), r.Id); }
        }

        [Test] public void TheRowsTakeWhatTodaysMakersTake()
        {
            var b = Book(); var s = Sheet();
            var axe = b.RecipeOf("axe"); Assert.That(axe.Station, Is.EqualTo("hand")); Assert.That(PartOf(axe, "stick"), Is.EqualTo(1)); Assert.That(PartOf(axe, "cobble"), Is.EqualTo(1));
            var cl = b.RecipeOf("clothes"); Assert.That(PartOf(cl, "scrap"), Is.EqualTo((int)s["clothes.cloth"])); Assert.That(PartOf(cl, "metal"), Is.EqualTo((int)s["craft.clothes_metal"]));
            Assert.That(cl.PartsNoCoat.Find(p => p.Id == "scrap").N, Is.EqualTo((int)s["clothes.cloth_no_coat"]), "without the coat: today's no-coat price");
            Assert.That(cl.PartsNoCoat.Find(p => p.Id == "metal").N, Is.EqualTo((int)s["craft.clothes_metal"]));
            foreach (var r in b.Recipes) if (r.Id != "clothes") Assert.That(r.PartsNoCoat, Is.Empty, r.Id + ": one price only");
            var am = b.RecipeOf("ammo"); Assert.That(PartOf(am, "powder_tin"), Is.EqualTo((int)s["craft.ammo_powder"])); Assert.That(PartOf(am, "metal"), Is.EqualTo((int)s["craft.ammo_metal"]));
            var hl = b.RecipeOf("head_light"); Assert.That(PartOf(hl, "lens"), Is.EqualTo((int)s["lamp.cost_lens"])); Assert.That(PartOf(hl, "wire"), Is.EqualTo((int)s["lamp.cost_wire"])); Assert.That(PartOf(hl, "scrap"), Is.EqualTo((int)s["lamp.cost_cloth"]));
            foreach (var r in b.Recipes) if (r.Station != "hand") Assert.That(r.Station, Is.EqualTo("bench"), r.Id);
            var be = b.RecipeOf("bench"); Assert.That(be.Station, Is.EqualTo("hand")); Assert.That(be.Parts.Count, Is.EqualTo(1), "one thing pays the bench: no metal (the director 12-31)"); { var p = GE.Survival.Core.TableReader.Get("pieces")["bench"]; Assert.That(PartOf(be, p.Text("pay")), Is.EqualTo(p.Whole("cost")), "the bench costs what its piece costs (pieces.csv, the price the hammer takes)"); Assert.That(p.Text("pay"), Is.EqualTo("stick")); Assert.That(p.Number("kg"), Is.EqualTo(0f)); Assert.That(p.Pairs("also_kg"), Is.Empty); Assert.That(s.ContainsKey("craft.bench_metal"), Is.False, "no second price"); }
            var ha = b.RecipeOf("hammer"); Assert.That(ha.Station, Is.EqualTo("hand")); Assert.That(PartOf(ha, "stick"), Is.EqualTo(1)); Assert.That(PartOf(ha, "cobble"), Is.EqualTo(1));
        }

        [Test] public void TheOldListsRowsTakeWhatTheOldListTakes()
        {
            // WINDOW-ROWS-1: the four rows the old bench list had (BenchMakes); each row's maker is that BenchMakes row, so the window calls the same code. The cost lives twice
            // (here and in numbers.csv, which the old list reads): this keeps them equal. One source for both is a proposal for after joint-16
            var b = Book(); var s = Sheet();
            var sh = b.RecipeOf("snowshoes"); Assert.That(PartOf(sh, "stick"), Is.EqualTo((int)s["shoes.cost_stick"])); Assert.That(PartOf(sh, "scrap"), Is.EqualTo((int)s["shoes.cost_cloth"])); Assert.That(sh.Parts.Count, Is.EqualTo(2));
            var sv = b.RecipeOf("shovel"); Assert.That(PartOf(sv, "stick"), Is.EqualTo((int)s["shovel.cost_stick"])); Assert.That(PartOf(sv, "plate"), Is.EqualTo((int)s["shovel.cost_plate"])); Assert.That(sv.Parts.Count, Is.EqualTo(2));
            var pl = b.RecipeOf("plate"); Assert.That(PartOf(pl, "metal"), Is.EqualTo((int)s["plate.cost_metal"])); Assert.That(pl.Parts.Count, Is.EqualTo(1));
            var he = b.RecipeOf("heater"); Assert.That(PartOf(he, "plate"), Is.EqualTo((int)s["heater.cost_plate"])); Assert.That(PartOf(he, "wire"), Is.EqualTo((int)s["heater.cost_wire"]));
            Assert.That(PartOf(he, "moving_part"), Is.EqualTo((int)s["heater.cost_moving_part"])); Assert.That(PartOf(he, "chip"), Is.EqualTo((int)s["heater.cost_chip"])); Assert.That(he.Parts.Count, Is.EqualTo(4));
            foreach (var id in new[] { "snowshoes", "shovel", "plate", "heater" }) { var r = b.RecipeOf(id); Assert.That(r.Maker, Is.EqualTo(id), id + ": made by its own BenchMakes row"); Assert.That(r.Gives, Is.EqualTo(id)); Assert.That(r.Station, Is.EqualTo("bench")); Assert.That(r.When, Is.Empty, id + ": shown by its own switch, not by a when"); }
            var hl = b.RecipeOf("head_light"); Assert.That(hl.Parts.Count, Is.EqualTo(3), "the head light takes only lens, wire and cloth (TheRowsTakeWhatTodaysMakersTake checks the numbers)");
        }

        [Test] public void TheHammerAndTheBenchAreBuildsNotInTheList()
        {
            var b = Book(); var listed = b.Listed().ConvertAll(r => r.Id);
            CollectionAssert.DoesNotContain(listed, "hammer", "no tool that does nothing: hidden until build mode exists");
            CollectionAssert.DoesNotContain(listed, "bench", "the bench is a build (a hammer piece, director): built by hand at the hull until the hammer exists");
            foreach (var id in new[] { "axe", "head_light", "clothes", "ammo" }) CollectionAssert.Contains(listed, id);
            CollectionAssert.DoesNotContain(b.Recipes.ConvertAll(r => r.Id), "torch_wrap", "no torch wrap thing exists today: no row");
        }

        // FOREST-ROWS-1: a row waits for the switch its when cell names (!name: only with it off)
        // FOREST-ROWS-1: BUILD-1's ShownWith map is the hammer row's when column; a row whose maker the game does not know is shown nowhere
        [Test] public void TheHammerShowsWithTheFrameAndARowWithNoMakerIsNotListed()
        {
            var b = Book(); var ha = b.RecipeOf("hammer");
            Assert.That(ha.When, Is.EqualTo("grid.frame")); Assert.That(ha.Maker, Is.EqualTo("pack"), "it only goes into the pack");
            try
            {
                MakeBook.SwitchHook = n => false; CollectionAssert.DoesNotContain(b.Listed().ConvertAll(r => r.Id), "hammer", "the frame off: no hammer");
                MakeBook.SwitchHook = n => n == "grid.frame"; CollectionAssert.Contains(b.Listed().ConvertAll(r => r.Id), "hammer", "the frame on: the hammer is made in the window");
                MakeBook.MakerKnown = m => m != "pack"; CollectionAssert.DoesNotContain(b.Listed().ConvertAll(r => r.Id), "hammer", "its maker unknown: not listed");
                CollectionAssert.Contains(b.Listed().ConvertAll(r => r.Id), "axe", "the others stay");
            }
            finally { MakeBook.SwitchHook = null; MakeBook.MakerKnown = null; }
        }

        // JOB 3a: the hauler is the haul's one sledge, made from a row of its own at the bench with forest.rows on (sticks + cloth + wreck metal, no planks)
        [Test] public void TheHaulerIsTheSledgeMadeFromItsRowWithTheForestRows()
        {
            var b = Book(); var h = b.RecipeOf("hauler");
            Assert.That(h.Maker, Is.EqualTo("loop_sledge"), "the one sledge of the haul (LoopHaul)"); Assert.That(h.When, Is.EqualTo("forest.rows")); Assert.That(h.Station, Is.EqualTo("bench"));
            Assert.That(PartOf(h, "stick"), Is.GreaterThan(0)); Assert.That(PartOf(h, "scrap"), Is.GreaterThan(0)); Assert.That(PartOf(h, "metal"), Is.GreaterThan(0));
            Assert.That(PartOf(h, "plank"), Is.EqualTo(0), "no planks: they need hauled logs");
            try
            {
                MakeBook.SwitchHook = n => false; CollectionAssert.DoesNotContain(b.Listed().ConvertAll(r => r.Id), "hauler", "forest.rows off: today's sledge from the old bench only");
                MakeBook.SwitchHook = n => n == "forest.rows"; CollectionAssert.Contains(b.Listed().ConvertAll(r => r.Id), "hauler", "forest.rows on: made in the window");
            }
            finally { MakeBook.SwitchHook = null; }
        }

        [Test] public void TheForestClothesStandBesideTodaysAndTheSwitchPicksOne()
        {
            var b = Book(); var today = b.RecipeOf("clothes"); var forest = b.RecipeOf("clothes_forest");
            Assert.That(today.When, Is.EqualTo("!forest.rows")); Assert.That(forest.When, Is.EqualTo("forest.rows"));
            Assert.That(PartOf(forest, "coat"), Is.EqualTo(1)); Assert.That(PartOf(forest, "scrap"), Is.EqualTo(4)); Assert.That(PartOf(forest, "metal"), Is.EqualTo(0), "the decided clothes: the coat and four cloth, no metal");
            Assert.That(forest.Maker, Is.EqualTo(today.Maker), "the same behaviour: worn as today");
            try
            {
                MakeBook.SwitchHook = n => false; var off = b.Listed().ConvertAll(r => r.Id);
                CollectionAssert.Contains(off, "clothes"); CollectionAssert.DoesNotContain(off, "clothes_forest");
                MakeBook.SwitchHook = n => n == "forest.rows"; var on = b.Listed().ConvertAll(r => r.Id);
                CollectionAssert.Contains(on, "clothes_forest"); CollectionAssert.DoesNotContain(on, "clothes");
            }
            finally { MakeBook.SwitchHook = null; }
        }

        [Test] public void EveryWhenNamesASwitchOfTheSheet()
        {
            var names = new HashSet<string>(SheetRows.Switches);
            foreach (var r in Book().Recipes) if (r.When.Length > 0) Assert.That(names.Contains(r.When.TrimStart('!')), $"{r.Id}: when {r.When} names no switch");
            Assert.That(MakeBook.ForestRows, Is.False, "forest.rows is off by default");
        }

        [Test] public void FourteenSlotsAndOnlyRealThingsBehindThem()
        {
            var b = Book(); Assert.That(b.Slots.Count, Is.EqualTo(14), "the twelve of the layout, the pistol's own slot (director 12-30) and the hands (director 2 Jan)");
            var real = new HashSet<string> { "clothes", "head_lamp", "axe", "rifle", "pistol" };
            foreach (var g in b.Slots) if (g.HoldsToday.Length > 0) Assert.That(real.Contains(g.HoldsToday), $"{g.Id} holds {g.HoldsToday}: not a thing of today");
            Assert.That(b.Slots.FindAll(g => g.Side == "under").Count, Is.EqualTo(3), "two weapons and the pistol");
            Assert.That(b.Slots.Find(g => g.Id == "device_1").HoldsToday, Is.EqualTo("head_lamp"), "the head light is a device (stand-in)");
        }

        [Test] public void ARowThatPointsAtNothingIsAFault()
        {
            var r = TableReader.Parse(MakeTables.Recipes(), "id,name,gives,gives_n,parts,station,tab,make_s,make_s_window,maker,shown,parts_no_coat,when,about,said\nx,X,x,1,stick:1,forge,tools,0,3,,1,,,,\n", "recipes.csv");
            var b = MakeBook.From(r, T(MakeTables.Stations()), T(MakeTables.Tabs()), T(MakeTables.Slots()));
            Assert.That(b.Faults.Count, Is.EqualTo(1)); StringAssert.Contains("forge", b.Faults[0]);
        }

        [Test] public void TheFightKeysComeFromTheRows()
        {
            var b = Book();
            Assert.That(b.Slots[b.SlotOfKey(1)].Id, Is.EqualTo("weapon_1")); Assert.That(b.Slots[b.SlotOfKey(2)].Id, Is.EqualTo("weapon_2"));
            Assert.That(b.Slots[b.SlotOfKey(3)].Id, Is.EqualTo("pistol")); Assert.That(b.Slots[b.SlotOfKey(4)].Id, Is.EqualTo("throw"));
            for (int k = 5; k <= 9; k++) Assert.That(b.SlotOfKey(k), Is.EqualTo(-1), $"key {k} has no slot");
            Assert.That(b.Slots[b.SlotOfKey(1)].HoldsToday, Is.EqualTo("rifle"), "1 is the rifle, as in the two modes (MODES-1)");
        }

        [Test] public void TwoSlotsOnOneKeyIsAFault()
        {
            var g = TableReader.Parse(MakeTables.Slots(), "id,name,side,order,holds_today,charge,key\na,A,under,1,,0,3\nb,B,under,2,,0,3\n", "gear_slots.csv");
            var b = MakeBook.From(T(MakeTables.Recipes()), T(MakeTables.Stations()), T(MakeTables.Tabs()), g);
            Assert.That(b.Faults.Count, Is.EqualTo(1)); StringAssert.Contains("key 3", b.Faults[0]); Assert.That(b.SlotOfKey(3), Is.EqualTo(0), "the first row keeps the key");
        }

        [Test] public void ThePackIsThirtyByDefault() { var v = new Inventory(); Assert.That(v.PackSlots, Is.EqualTo(30)); Assert.That(v.Size, Is.EqualTo(40)); }

        [Test] public void TheSwitchIsOffByDefault() => Assert.That(OneWindow.On, Is.False);
    }
}
