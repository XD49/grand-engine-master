using System.Collections.Generic;
using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Inventory.Make.MakeTables))]
[assembly: SheetRowsFrom(typeof(GE.Survival.Inventory.Make.MakeSheetRows))]

namespace GE.Survival.Inventory.Make
{
    // PACK-WINDOW-1 step 1 (home 12-30, the director's "approve this layout"): what the one window draws, as rows, not code.
    // Four tables in StreamingAssets/Tables, one row each; a new recipe, station, tab or slot is a new row:
    //   recipes:    what can be made: what it gives, its parts (id:amount, the inventory's own ids), the station it needs, its tab,
    //               make_s (today's play: 0 = made at once, as every maker does today), make_s_window (3 s: the director's stand-in,
    //               read only by the window's queue), maker (whose code makes it today; nothing reads it while the switch is off),
    //               shown (0: not in the window's list: the hammer and the bench, both builds), parts_no_coat (today's price without
    //               the coat worn, where there is one: the warm clothes).
    //   stations:   HAND (always there) and the BENCH; reach_m = how near HIM a station must be, near_m = how near THE STATION a
    //               lying material must be to count (today's craft.near_bench_m meaning, kept).
    //   craft_tabs: the tabs and their order (stand-in names; no build tab: building is not in this job).
    //   gear_slots: the equipment slots; side left / right / under; holds_today = the real thing that shows there today (empty: none,
    //               drawn empty); charge 1 = a device slot that shows its cell's charge. The head light in DEVICE is a stand-in.
    // Behind play.one_window (off): nothing reads these rows and nothing in play changes.
    // FOREST-ROWS-1 part 1 (home's yes 31 Dec, reports/office/forest-rows-1): three optional recipe columns. when = a switch name (the row
    // is used only with it on) or !name (only with it off), empty = always; about = the line he reads; said = what is said when it is made.
    // A recipe is one row; its behaviour is the maker cell: a case of the window (Hud/World/WindowMake), "pack" (gives into the pack) or the
    // id of a BenchMakes row (Core/BenchMakes.cs, home's code).
    public static class MakeTables
    {
        public static TableSpec Recipes() => new TableSpec("recipes")
            .Text("name", 40).Text("gives", 40).Whole("gives_n", 1, 999).Pairs("parts", 1f, 999f, 8, mayBeEmpty: false)
            .Text("station", 40).Text("tab", 40).Number("make_s", 0f, 3600f).Number("make_s_window", 0f, 3600f).Text("maker", 40, mayBeEmpty: true).Whole("shown", 0, 1)
            .Pairs("parts_no_coat", 1f, 999f, 8, mayBeEmpty: true).Text("when", 40, mayBeEmpty: true).Text("about", 120, mayBeEmpty: true).Text("said", 80, mayBeEmpty: true);
        public static TableSpec Stations() => new TableSpec("stations").Text("name", 20).Number("reach_m", 0f, 100f).Number("near_m", 0f, 100f).Whole("always", 0, 1);
        public static TableSpec Tabs() => new TableSpec("craft_tabs").Text("name", 20).Whole("order", 0, 99);
        public static TableSpec Slots() => new TableSpec("gear_slots").Text("name", 20).Text("side", 10).Whole("order", 0, 99).Text("holds_today", 40, mayBeEmpty: true).Whole("charge", 0, 1).Whole("key", 0, 9);
        static void Tables() { TableReader.Define(Recipes()); TableReader.Define(Stations()); TableReader.Define(Tabs()); TableReader.Define(Slots()); }
    }

    static class MakeSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("play.one_window", () => GE.Survival.Inventory.OneWindow.On, v => { if (v) Keys(); GE.Survival.Inventory.OneWindow.On = v; }); // the value lives in Inventory/Moves.cs (the view reads it)
            SheetRows.SwStatic("forest.rows", () => MakeBook.ForestRows, v => MakeBook.ForestRows = v); // FOREST-ROWS-1: the forest draft's rows (when = forest.rows)
        }
        // the fight keys read from the slot rows; a slot without a row has no key
        static void Keys()
        {
            GE.Survival.Inventory.OneWindow.KeyOf = id => { var b = MakeBook.Live; var g = b?.Slots.Find(x => x.Id == id); return g == null ? 0 : g.Key; };
            GE.Survival.Inventory.OneWindow.GearOf = id => { var b = MakeBook.Live; return b == null ? -1 : b.Slots.FindIndex(x => x.Id == id); };
        }
    }

    public struct Part { public string Id; public int N; }

    public sealed class Recipe
    {
        public string Id, Name, Gives, Station, Tab, Maker; public int GivesN; public float MakeS, MakeSWindow; public bool Shown;
        /// <summary>FOREST-ROWS-1: the switch the row waits for (!name: only with it off; "" always), its line, what is said when made</summary>
        public string When = "", About = "", Said = "";
        public readonly List<Part> Parts = new List<Part>();
        /// <summary>The price without the coat worn, where today's rule has one (the warm clothes: cloth 6, not 3); empty: Parts always</summary>
        public readonly List<Part> PartsNoCoat = new List<Part>();
        /// <summary>How long a make takes: the window's stand-in with the switch on, else today's</summary>
        public float Seconds(bool window) => window ? MakeSWindow : MakeS;
    }

    public sealed class Station { public string Id, Name; public float ReachM, NearM; public bool Always; }
    public sealed class Tab { public string Id, Name; public int Order; }
    public sealed class GearSlot { public string Id, Name, Side, HoldsToday; public int Order, Key; public bool Charge; }

    /// <summary>The rows, read once from the tables; From() builds a book from given tables (tests)</summary>
    public sealed class MakeBook
    {
        public readonly List<Recipe> Recipes = new List<Recipe>();
        public readonly List<Station> Stations = new List<Station>();
        public readonly List<Tab> Tabs = new List<Tab>();
        public readonly List<GearSlot> Slots = new List<GearSlot>();
        /// <summary>Rows that point at nothing (a recipe's station or tab that has no row, a slot's side that is not left / right / under)</summary>
        public readonly List<string> Faults = new List<string>();

        static MakeBook live;
        public static MakeBook Live => live ??= From(TableReader.Get("recipes"), TableReader.Get("stations"), TableReader.Get("craft_tabs"), TableReader.Get("gear_slots"));
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { live = null; ForestRows = false; SwitchHook = null; MakerKnown = null; noMakerSaid.Clear(); }

        public Station StationOf(string id) { foreach (var s in Stations) if (s.Id == id) return s; return null; }
        public Recipe RecipeOf(string id) { foreach (var r in Recipes) if (r.Id == id) return r; return null; }
        // the recipes the window lists: a row with shown 0 waits; a row whose when is not met waits too (the hammer: when grid.frame, was BUILD-1's ShownWith map)
        public List<Recipe> Listed() => Recipes.FindAll(r => r.Shown && WhenMet(r) && HasMaker(r));
        /// <summary>FOREST-ROWS-1: is a maker known to the game now (the window's built-in ones, a BenchMakes row); null: every maker counts.
        /// A row whose maker is not known is shown nowhere, and the log names it once ("no dead recipe reaches him")</summary>
        public static System.Func<string, bool> MakerKnown;
        static readonly HashSet<string> noMakerSaid = new HashSet<string>();
        static bool HasMaker(Recipe r)
        {
            if (MakerKnown == null || MakerKnown(r.Maker)) return true;
            if (noMakerSaid.Add(r.Id)) UnityEngine.Debug.Log($"recipes.csv: {r.Id} has no maker now ({(string.IsNullOrEmpty(r.Maker) ? "none named" : r.Maker)}), not shown");
            return false;
        }
        /// <summary>FOREST-ROWS-1: the forest draft's rows (switch forest.rows, off)</summary>
        public static bool ForestRows;
        /// <summary>Is a switch on (tests set it; null: the sheet's switch of that name, off when there is none)</summary>
        public static System.Func<string, bool> SwitchHook;
        public static bool SwitchOn(string name)
        {
            if (SwitchHook != null) return SwitchHook(name);
            var h = SheetRows.switches.Find(x => x.Name == name); return h != null && h.Get(SheetRows.StaticSwitch.One) > 0.5f;
        }
        public static bool WhenMet(Recipe r) => string.IsNullOrEmpty(r.When) || (r.When[0] == '!' ? !SwitchOn(r.When.Substring(1)) : SwitchOn(r.When));
        // fight mode: the slot (index in Slots, so gear place Size + index) a number key draws, or -1 (key 1-9 in the row; 0 = none)
        public int SlotOfKey(int key) { if (key <= 0) return -1; for (int i = 0; i < Slots.Count; i++) if (Slots[i].Key == key) return i; return -1; }
        public Tab TabOf(string id) { foreach (var t in Tabs) if (t.Id == id) return t; return null; }

        public static MakeBook From(Table recipes, Table stations, Table tabs, Table slots)
        {
            var b = new MakeBook();
            if (stations != null) foreach (var r in stations.Rows) b.Stations.Add(new Station { Id = r.Id, Name = r.Text("name"), ReachM = r.Number("reach_m"), NearM = r.Number("near_m"), Always = r.Whole("always") == 1 });
            if (tabs != null) foreach (var r in tabs.Rows) b.Tabs.Add(new Tab { Id = r.Id, Name = r.Text("name"), Order = r.Whole("order") });
            b.Tabs.Sort((x, y) => x.Order != y.Order ? x.Order.CompareTo(y.Order) : string.CompareOrdinal(x.Id, y.Id));
            if (recipes != null) foreach (var r in recipes.Rows)
            {
                var k = new Recipe { Id = r.Id, Name = r.Text("name"), Gives = r.Text("gives"), GivesN = r.Whole("gives_n"), Station = r.Text("station"), Tab = r.Text("tab"),
                                     MakeS = r.Number("make_s"), MakeSWindow = r.Number("make_s_window"), Maker = r.Text("maker"), Shown = r.Whole("shown") == 1,
                                     When = r.Text("when"), About = r.Text("about"), Said = r.Text("said") };
                foreach (var p in r.Pairs("parts")) k.Parts.Add(new Part { Id = p.Key, N = UnityEngine.Mathf.RoundToInt(p.Value) });
                foreach (var p in r.Pairs("parts_no_coat")) k.PartsNoCoat.Add(new Part { Id = p.Key, N = UnityEngine.Mathf.RoundToInt(p.Value) });
                if (b.StationOf(k.Station) == null) b.Faults.Add($"recipes line {r.Line}: station {k.Station} has no row in stations");
                if (b.TabOf(k.Tab) == null) b.Faults.Add($"recipes line {r.Line}: tab {k.Tab} has no row in craft_tabs");
                b.Recipes.Add(k);
            }
            if (slots != null) foreach (var r in slots.Rows)
            {
                var g = new GearSlot { Id = r.Id, Name = r.Text("name"), Side = r.Text("side"), Order = r.Whole("order"), HoldsToday = r.Text("holds_today"), Charge = r.Whole("charge") == 1, Key = r.Whole("key") };
                if (g.Side != "left" && g.Side != "right" && g.Side != "under") b.Faults.Add($"gear_slots line {r.Line}: side {g.Side} is not left, right or under");
                if (g.Key > 0 && b.SlotOfKey(g.Key) >= 0) b.Faults.Add($"gear_slots line {r.Line}: key {g.Key} is already {b.Slots[b.SlotOfKey(g.Key)].Id}'s");
                b.Slots.Add(g);
            }
            return b;
        }
    }
}
