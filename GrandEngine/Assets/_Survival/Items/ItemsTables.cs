[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Items.ItemsTables))]

namespace GE.Survival.Items
{
    // REWORK-1 1b (home 12-29, data-model-v1): the thing table and the materials table, StreamingAssets/Tables/things.csv and materials.csv.
    //
    // things: one row a thing, what the running game gives today (the thing dumps, REWORK-1 1a, plain Play and the crash world).
    //   kg, stack: the carry table's 39 rows (Inventory/Resources/CarrySettings.asset), today = carry.
    //   today = fallback: things with no carry row, written with the numbers the fallbacks give them today (1 kg, stack 5; magazine 6, the
    //   crash world's CrashWatchMags.cs:73). The readers skip these rows, so nothing changes in play; they are here so every thing has a row.
    //   material, volume_l: every thing names its material, and its one weight will be volume x the material's density (the director 12-29).
    //   Both stay empty ("not set", never 0) until Coder 6's measured pieces come in.
    //   carried: pack / hands / hauled / fixed, from Coder 6's list (survival/haul-weight-1 reports/world/things-1/things.csv), matched by id;
    //   a thing not in that list stays not set (listed on reports/office/rework-1). Any other word is refused. Nothing reads it yet.
    //   hit_sound, debris (materials): text, empty today; later they replace guessing "wood" from an object's name. Not harm.
    // materials: the shape the materials principle (director 12-29) asks for: density, the share taken from each of the five
    //   harms (bullet, blast, cut, crush, heat), how fast it takes heat, how much it holds, how fast it loses it, and "at": what happens
    //   at which temperature, as result:C pairs (catch:300;soften:600;melt:1538). Every number is Optional: an empty cell is NOT SET,
    //   never 0 (a 0 share would mean "cannot be harmed"). ONE-WEIGHT-1: the six densities live here (wood, rock, ore, metal, plank, plate;
    //   they left numbers.csv haul.*_kg_m3), read by Fire/Materials.cs; the other columns are not read yet.
    // rarities (LOOT-1): the one place for the colour of each rarity (0 to 1, as picked on screen); boxes, and later the drop lights, read it.
    //   The four colours are home's stand-ins until the director has seen them on snow.
    // cells (LOOT-1): the kinds of battery, one row a kind, by thing id: how much charge a full one holds (100 is a stand-in; the unit is
    //   set by what drains it). One cell shape fits every device; a better cell is a new row with more charge. Nothing reads it yet.
    // drop_lists, drops (LOOT-1 step 2): what a source leaves (DropTable reads them). A list belongs to a source and has one chance; when it
    //   comes up, one of its items is picked by weight, least to most of it. To move an item, change its list; to change how often, the chance.
    static class ItemsTables
    {
        static void Tables()
        {
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("things")
                .Number("kg", 0f, 500f).Whole("stack", 1, 999)
                .OptionalText("material", 40).Optional("volume_l", 0f, 100000f)
                .Text("today", 10)
                .OptionalWord("carried", "pack", "hands", "hauled", "fixed")
                .Optional("real_kg", 0f, 500f) // ONE-WEIGHT-1 (below)
                .Optional("hauled", 0f, 1f, whole: true)); // HAUL-ONE-PUTDOWN-1: 1 = put down by the one path (ghost, reach, facing turn; switch haul.one_putdown). ONE-WEIGHT-1 (home 12-29): the real weight beside the play weight, for a thing with no measured piece; read only with haul.one_weight on
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("materials")
                .Optional("density", 0f, 30000f)
                .Optional("bullet", 0f, 100f).Optional("blast", 0f, 100f).Optional("cut", 0f, 100f).Optional("crush", 0f, 100f).Optional("heat", 0f, 100f)
                .Optional("takes_heat", 0f, 1e9f).Optional("holds_heat", 0f, 1e9f).Optional("loses_heat", 0f, 1e9f)
                .Pairs("at", -273f, 10000f, 8, mayBeEmpty: true, whole: false)
                .OptionalText("hit_sound", 60).OptionalText("debris", 60)
                .OptionalText("source", 300));
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("rarities")
                .Text("name", 30).Number("r", 0f, 1f).Number("g", 0f, 1f).Number("b", 0f, 1f));
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("cells").Number("charge", 0.01f, 1000000f));
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("drop_lists").Text("source", 40).Number("chance", 0f, 1f));
            GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("drops")
                .Text("list", 40).Text("item", 40).Number("weight", 0f, 1000f).Whole("least", 1, 999).Whole("most", 1, 999));
        }
    }

    /// <summary>LOOT-1: a rarity's colour, from Tables/rarities.csv</summary>
    public static class Rarities
    {
        public static bool Colour(string rarity, out UnityEngine.Color c)
        {
            c = default; if (string.IsNullOrEmpty(rarity)) return false;
            var r = GE.Survival.Core.TableReader.Get("rarities")[rarity]; if (r == null) return false;
            c = new UnityEngine.Color(r.Number("r"), r.Number("g"), r.Number("b")); return true;
        }
    }
}
