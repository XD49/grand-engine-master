using System.Text;
using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.CrashWatch.CrashTables))]

namespace GE.Survival.CrashWatch
{
    // The director 12-29: "when we build new system we build it for the whole game". What the crash lays is a row of a table: a new berm, fire or lane, or another wreck's, is a new row, no code.
    // The columns and their limits; the rows are in StreamingAssets/Tables, read by Core/TableReader. The land asks for them when it is cut, before the crash world is switched on: TableReader.Get loads at the first ask.
    static class CrashTables
    {
        static void Tables()
        {
            // the ground's berms (CrashBerm)
            TableReader.Define(new TableSpec("berms").Number("high_m", 0f, 6f).Number("high_vary", 0f, 1f).Number("half_m", 0f, 10f).Number("falloff_m", 0.5f, 20f)
                .Number("run_lo_m", 0f, 200f).Number("run_hi_m", 0f, 200f).Number("gap_lo_m", 0f, 200f).Number("gap_hi_m", 0f, 200f));
            // where a crash's fires burn (CrashLayout, FireRows)
            TableReader.Define(new TableSpec("crash_fires").Text("name", 12).Text("kind", 12).Text("from", 12).Number("bearing_deg", -180f, 180f).Number("dist_m", 0f, 300f).Number("up_m", -100f, 300f).Number("right_m", -100f, 100f).Number("jitter_m", 0f, 20f));
            // what lies at the wreck (CrashFinds): what it is, what it holds, near which part, how many, how far off, how far apart, how many of them in a fire's light and how near that fire
            TableReader.Define(new TableSpec("crash_finds").Text("what", 16).Text("holds", 60, true).Text("near", 8).Whole("count", 0, 40).Number("from_m", 0f, 60f).Number("to_m", 1f, 60f).Number("apart_m", 0f, 20f).Whole("lit_n", 0, 40).Number("lit_m", 0f, 20f));
            // the burnt lane through the forest and its felled trees (CrashLane)
            TableReader.Define(new TableSpec("crash_lanes").Number("half_m", 2f, 40f).Number("entry_m", 0f, 300f).Number("own_entry_m", 0f, 300f).Number("singe_m", 0f, 40f).Number("fire_ring_m", 0f, 120f).Number("wake_ring_m", 0f, 120f).Number("lee_from_m", 0f, 200f).Number("bed_clear_m", 0f, 40f).Number("felled_share", 0f, 1f)
                .Number("hull_clear_m", 0f, 20f).Number("piece_clear_m", 0f, 20f).Number("fire_clear_m", 0f, 20f).Number("pile_clear_m", 0f, 20f).Number("way_half_m", 0f, 10f).Number("stand_clear_m", 0f, 20f).Number("float_m", 0f, 3f));
        }
        /// <summary>the rows as they are in use, in one line: part of what the kept land depends on</summary>
        public static string Key(string table)
        {
            var sb = new StringBuilder(table); var s = TableReader.Spec(table);
            foreach (var r in TableReader.Get(table).Rows) { sb.Append('|').Append(r.Id); foreach (var c in s.Columns) sb.Append(',').Append(c.Kind == CellKind.Text ? r.Text(c.Name) : r.Number(c.Name).ToString("R", System.Globalization.CultureInfo.InvariantCulture)); }
            return sb.ToString();
        }
    }
}
