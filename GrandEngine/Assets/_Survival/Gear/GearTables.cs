using System.Runtime.CompilerServices;
using GE.Survival.Core;

[assembly: InternalsVisibleTo("GE.Survival.Gear.Tests")]
[assembly: TablesFrom(typeof(GE.Survival.Gear.GearTables))]

namespace GE.Survival.Gear
{
    // ITEM-BASE-1 (the director, 1 January: every weapon, mod and magazine is a systematic item of its class, many more to come, in co-op too).
    // One more weapon, mod or magazine is one more row here and one in things.csv (its weight and stack). The id is the same in both.
    //   weapon_types: what every weapon of a type shares. full_m: full damage up to there, then down in a straight line
    //                 to far_x of it at far_m, and no lower. spread_deg: from the middle to the edge. harm: the kind of hit, a column of materials.csv.
    //   weapons:      base damage of one shot, least to most; shots a second; seconds to reload; the family of magazine it takes.
    //   magazines:    the family it belongs to, its rounds, and what it gives the gun it is loaded in.
    //   mods:         one pool for all weapons. kind: a gun takes one of each. fits: weapon types, empty for all. harm: replaces the type's.
    //   bonuses:      what a find can roll (effect x a number from least to most). No rows yet: the director has not seen them.
    //   gun_builds:   the nine named builds with the numbers promised for them. The tests hold the game to these; play does not read them.
    //   looks:        what a player picks for his body. The first row of a part is what he has before he picks. shape: the model's name, empty for none.
    //   body_sliders: how far each slider goes, as a scale; along: all, length or width of the bones.
    // "gives" is stat.step:number, many with ";". GearStats has the stats and the three steps.
    internal static class GearTables
    {
        internal static readonly string[] Parts = { "suit", "body", "hair", "face" };

        static void Tables()
        {
            TableReader.Define(new TableSpec("weapon_types")
                .Text("name", 30)
                .Whole("pellets", 1, 50)
                .Number("full_m", 1f, 1000f)
                .Number("far_m", 1f, 2000f)
                .Number("far_x", 0f, 1f)
                .Number("spread_deg", 0f, 45f)
                .Text("harm", 20));
            TableReader.Define(new TableSpec("weapons")
                .Text("name", 30)
                .Text("type", 30)
                .Whole("level", 1, 8)
                .Number("base_min", 0f, 100000f)
                .Number("base_max", 0f, 100000f)
                .Number("fire_rate", 0.01f, 100f)
                .Number("reload_s", 0f, 60f)
                .Text("takes", 30)
                .Whole("mod_slots", 0, 8));
            TableReader.Define(new TableSpec("magazines")
                .Text("name", 30)
                .Text("family", 30)
                .Whole("rounds", 1, 1000)
                .List("gives", 8, mayBeEmpty: true));
            TableReader.Define(new TableSpec("mods")
                .Text("name", 30)
                .Text("kind", 20)
                .List("fits", 12, mayBeEmpty: true)
                .List("gives", 8, mayBeEmpty: true)
                .OptionalText("harm", 20)
                .Text("about", 90));
            TableReader.Define(new TableSpec("bonuses")
                .Text("name", 30)
                .Text("effect", 40)
                .Number("least", -10f, 10000f)
                .Number("most", -10f, 10000f)
                .Number("weight", 0f, 1000f)
                .List("fits", 12, mayBeEmpty: true));
            TableReader.Define(new TableSpec("gun_builds")
                .Text("name", 30)
                .Text("weapon", 64)
                .List("mods", 8, mayBeEmpty: false)
                .Number("shot", 0f, 100000f)
                .Number("a_second", 0f, 1000f)
                .Number("paper", 0f, 100f)
                .Number("one_magazine", 0f, 1000000f)
                .Text("harm", 20));
            TableReader.Define(new TableSpec("looks")
                .OptionalWord("part", Parts)
                .Text("name", 30)
                .Optional("r", 0f, 1f)
                .Optional("g", 0f, 1f)
                .Optional("b", 0f, 1f)
                .OptionalText("shape", 60));
            TableReader.Define(new TableSpec("body_sliders")
                .Text("name", 30)
                .Number("least", 0.5f, 1f)
                .Number("most", 1f, 2f)
                .OptionalWord("along", "all", "length", "width")
                .List("bones", 12, mayBeEmpty: false));
        }
    }
}
