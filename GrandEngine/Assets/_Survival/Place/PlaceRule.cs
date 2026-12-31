using System.Collections.Generic;
using System.Globalization;
using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Place.PlaceTables))]
[assembly: SheetRowsFrom(typeof(GE.Survival.Place.PlaceSheetRows))]

namespace GE.Survival.Place
{
    // PLACE-1: where things lie in the world, by one table (StreamingAssets/Tables/places.csv). One row a kind; a new kind that uses the conditions below is one row, no code.
    // Design and what is proven: reports/office/place-1/README.md
    static class PlaceTables { static void Tables() { TableReader.Define(PlaceRule.Spec()); TableReader.Define(PlaceFill.Spec()); } }

    static class PlaceSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("place.shadow", () => PlaceSwitch.Shadow, v => PlaceSwitch.Shadow = v); // PLACE-1 step 1, off: nothing is worked out and nothing is made
            SheetRows.SwStatic("place.fill", () => PlaceSwitch.Fill, v => PlaceSwitch.Fill = v); // PLACE-4, off: the land as it was, the forest is not asked and not one byte is saved
            SheetRows.Where<PlaceLand.Numbers>(() => PlaceLand.Numbers.All);
            SheetRows.H<PlaceLand.Numbers>("place.tuned_reaches_old_save", _ => PlaceLand.TunedReachesOld ? 1f : 0f, (_, v) => PlaceLand.TunedReachesOld = v > 0.5f);
        }
    }

    public static class PlaceSwitch
    {
        public static bool Fill;
        static bool shadow; public static System.Action ShadowOn; // the shadow's own start (Place/Shadow); with the switch off it is never called
        public static bool Shadow { get => shadow; set { bool was = shadow; shadow = value; if (value && !was) ShadowOn?.Invoke(); } }
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => ShadowOn = null; // never the switch itself: SheetRows.EarlyStatics sets it at this same moment, in no fixed order, and puts it back at the end of Play
    }

    /// <summary>A wish: kept while the count can be reached with it, dropped when it cannot. way_25: the straight way from the row's point has no step over 25 degrees; turn_60: at least 60 degrees from the others, seen from that point</summary>
    public struct PlaceWish { public string Word, Kind; public float Value; }

    /// <summary>One row of places.csv, read and judged</summary>
    public sealed class PlaceRule
    {
        public string Id; public int Count, Key, Tries; public float ApartM;
        public string From; public float FromMinM, FromMaxM;               // the named point the ring lies round; or an earlier row's id: a ring round each of its places
        public string Ground; public float PerKm2, ClearM, BackDays, BeyondM;                 // Ground: a ground the world can name (forest), empty = any. PerKm2 over 0: the count is that many for each km2 of the row's ground, count is then only the most and key the least
        public List<PlaceRule> Above;                                      // the usable rows above it in the table: the ones ClearM keeps off, and the ones From may name
        public float SlopeDeg, SlopeReachM, SlopeMeanM, StepDeg, WaterM; public string SeenBy;  // the musts; SeenBy empty: need not be seen
        public readonly List<PlaceWish> Wishes = new List<PlaceWish>();    // in the order they are dropped

        internal static TableSpec Spec() => new TableSpec("places")
            .OptionalWord("scope", "world")                 // district and cell come with the kinds that need them
            .Whole("count", 1, 1000)                        // how many the world gets, if so many places fit
            .Whole("key", 0, 1000, true, 0)                 // how many MUST exist for the game to be playable: fewer is red in the check over many seeds
            .Whole("tries", 1, 4096)                        // how many spots the seed gives the row
            .Number("apart_m", 0f, 12000f)
            .Text("from", 40).Number("from_min_m", 0f, 12000f).Number("from_max_m", 1f, 12000f)
            .Number("slope_deg", 1f, 90f).Number("slope_reach_m", 0f, 60f)
            .Number("slope_mean_m", 0f, 200f, true, 0f)     // 0 or empty: slope_deg is the steepest 1 m step within slope_reach_m. Over 0: slope_deg is the mean slope of a square this wide, measured on the land's net as the Level Designer does it
            .Number("step_deg", 0f, 90f, true, 0f)          // only with slope_mean_m, which does not see a single bank: no 1 m step within slope_reach_m may be over this; 0 or empty: not asked
            .Number("water_m", 0f, 60f)
            .Text("seen_by", 40, true)
            .List("wishes", 4)
            .Text("ground", 40, true)                       // empty: any ground
            .Number("beyond_m", 0f, 12000f, true, 0f)       // when its ground gives fewer than wanted: the search goes on over the cells of any ground he can walk to, the nearest to the point first, up to this far from it; every other must holds. 0 or empty: never leaves its ground
            .Number("per_km2", 0f, 1000f, true, 0f)         // 0 or empty: count is the count
            .Number("clear_m", 0f, 2000f, true, 0f)         // not nearer than this to a place of any row above it
            .Number("back_days", 0f, 10000f, true, 0f)      // game days until a taken one is there again; 0 or empty: not by this sheet (a thaw site has its own in thaw_sites.csv)
            .Text("note", 200, true);                       // for the reader; a number nobody has decided says stand-in

        /// <summary>null and why, when the row says something the code does not know</summary>
        public static PlaceRule Read(TableRow r, out string why)
        {
            why = null; var p = new PlaceRule { Id = r.Id, Count = r.Whole("count"), Key = r.Whole("key"), Tries = r.Whole("tries"), ApartM = r.Number("apart_m"), From = r.Text("from"), FromMinM = r.Number("from_min_m"), FromMaxM = r.Number("from_max_m"), SlopeDeg = r.Number("slope_deg"), SlopeReachM = r.Number("slope_reach_m"), SlopeMeanM = r.Number("slope_mean_m"), StepDeg = r.Number("step_deg"), WaterM = r.Number("water_m"), SeenBy = r.Text("seen_by"), Ground = r.Text("ground"), PerKm2 = r.Number("per_km2"), BeyondM = r.Number("beyond_m"), ClearM = r.Number("clear_m"), BackDays = r.Number("back_days") };
            if (!r.Has("scope")) why = "scope is empty (write world)";
            else if (p.Key > p.Count) why = $"key {p.Key} is over count {p.Count}";
            else if (p.Tries < p.Count) why = $"tries {p.Tries} is under count {p.Count}";
            else if (p.StepDeg > 0f && p.SlopeMeanM <= 0f) why = "step_deg is only for a row with slope_mean_m (without it slope_deg already is the steepest step)";
            else if (p.BeyondM > 0f && p.Ground.Length == 0) why = "beyond_m is only for a row with a ground";
            else if (p.BeyondM > 0f && p.BeyondM <= p.FromMinM) why = $"beyond_m {p.BeyondM} is not over from_min_m {p.FromMinM}";
            else if (p.FromMaxM <= p.FromMinM) why = $"from_max_m {p.FromMaxM} is not over from_min_m {p.FromMinM}";
            else foreach (var w in r.List("wishes"))
            {
                int u = w.LastIndexOf('_'); string kind = u > 0 ? w.Substring(0, u) : w;
                if (kind != "way" && kind != "turn" || !TableReader.Num(w.Substring(u + 1), out float v) || v <= 0f || v > 180f) { why = $"the wish \"{w}\" is not known (way_<degrees>, turn_<degrees>)"; break; }
                p.Wishes.Add(new PlaceWish { Word = w, Kind = kind, Value = v });
            }
            return why == null ? p : null;
        }

        /// <summary>The table's rows in its order; a row that cannot be used is named in faults and left out</summary>
        public static List<PlaceRule> All(Table t, List<string> faults)
        {
            var l = new List<PlaceRule>(); foreach (var r in t.Rows) { var p = Read(r, out var why); if (p != null) { p.Above = l.GetRange(0, l.Count); l.Add(p); } else faults.Add(string.Format(CultureInfo.InvariantCulture, "TABLE places.csv refused row: line {0} (id {1}): {2}", r.Line, r.Id, why)); }
            return l;
        }
    }
}
