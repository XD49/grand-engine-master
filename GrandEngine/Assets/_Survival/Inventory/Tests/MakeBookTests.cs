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
        static MakeBook Book() => MakeBook.From(T(MakeTables.Recipes()), T(MakeTables.Stations()), T(MakeTables.Tabs()), T(MakeTables.Slots()));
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
            var am = b.RecipeOf("ammo"); Assert.That(PartOf(am, "powder_tin"), Is.EqualTo((int)s["craft.ammo_powder"])); Assert.That(PartOf(am, "metal"), Is.EqualTo((int)s["craft.ammo_metal"]));
            var hl = b.RecipeOf("head_light"); Assert.That(PartOf(hl, "lens"), Is.EqualTo((int)s["lamp.cost_lens"])); Assert.That(PartOf(hl, "wire"), Is.EqualTo((int)s["lamp.cost_wire"])); Assert.That(PartOf(hl, "scrap"), Is.EqualTo((int)s["lamp.cost_cloth"]));
            foreach (var r in b.Recipes) if (r.Station != "hand") Assert.That(r.Station, Is.EqualTo("bench"), r.Id);
        }

        [Test] public void TwelveSlotsAndOnlyRealThingsBehindThem()
        {
            var b = Book(); Assert.That(b.Slots.Count, Is.EqualTo(12));
            var real = new HashSet<string> { "clothes", "head_lamp", "axe", "rifle" };
            foreach (var g in b.Slots) if (g.HoldsToday.Length > 0) Assert.That(real.Contains(g.HoldsToday), $"{g.Id} holds {g.HoldsToday}: not a thing of today");
            Assert.That(b.Slots.FindAll(g => g.Side == "under").Count, Is.EqualTo(2), "two weapons at most");
            Assert.That(b.Slots.Find(g => g.Id == "device_1").HoldsToday, Is.EqualTo("head_lamp"), "the head light is a device (stand-in)");
        }

        [Test] public void ARowThatPointsAtNothingIsAFault()
        {
            var r = TableReader.Parse(MakeTables.Recipes(), "id,name,gives,gives_n,parts,station,tab,make_s,make_s_window,maker\nx,X,x,1,stick:1,forge,tools,0,3,\n", "recipes.csv");
            var b = MakeBook.From(r, T(MakeTables.Stations()), T(MakeTables.Tabs()), T(MakeTables.Slots()));
            Assert.That(b.Faults.Count, Is.EqualTo(1)); StringAssert.Contains("forge", b.Faults[0]);
        }

        [Test] public void ThePackIsThirtyByDefault() { var v = new Inventory(); Assert.That(v.PackSlots, Is.EqualTo(30)); Assert.That(v.Size, Is.EqualTo(40)); }

        [Test] public void TheSwitchIsOffByDefault() => Assert.That(OneWindow.On, Is.False);
    }
}
