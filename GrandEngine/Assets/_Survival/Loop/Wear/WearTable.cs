using System.Collections.Generic;
using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Loop.WearTables))]
[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.WearSheetRows))]

namespace GE.Survival.Loop
{
    // WORN-BY-HAND-1 (the director, 1 January: "Nothing will auto wear the item", "The item should be systemic. It all share the similar behavior"):
    // what can be worn is a row of Tables/wear.csv, never a name in the code. The id is the thing's row in things.csv (its kg and stack stay there),
    // the places are ids of gear_slots.csv. A warmer coat or better shoes are one more row.
    static class WearTables
    {
        static void Tables() => TableReader.Define(Spec());
        internal static TableSpec Spec() => new TableSpec("wear")
            .List("places", 8, mayBeEmpty: false)
            .OptionalText("does", 20)
            .OptionalWord("keeps", "cell", "hot", "rounds")
            .Optional("warm_c", 0f, 30f)
            .Optional("sink_kpa", 0.5f, 30f)
            .Optional("track_x", 1f, 3f)
            .OptionalText("ammo", 40)
            .Text("said_on", 90)
            .Text("said_off", 90)
            .OptionalText("look", 60);
    }

    public sealed class WearRow
    {
        public string Id;
        public IReadOnlyList<string> Places;
        // the device that works while it is worn (IWearEffect.Does); null: only its numbers count
        public string Does;
        // what it keeps of its own: "cell", "hot", "rounds"; null: nothing, it stays a bare name
        public string Keeps;
        // degrees warmer; his weight on the snow, kPa, and how much wider his print (0: as in boots)
        public float WarmC;
        public float SinkKPa;
        public float TrackX;
        public string Ammo;
        public string SaidOn;
        public string SaidOff;
        // the piece his body is drawn with while it is worn (an id of the BodyLookSet); null: nothing of it is seen on the body itself
        public string Look;

        static Dictionary<string, WearRow> all;
        public static Dictionary<string, WearRow> All
        {
            get => all ?? (all = Read(TableReader.Get("wear")));
            set => all = value;
        }
        /// <summary>null: it cannot be worn</summary>
        public static WearRow Of(string id) => id != null && All.TryGetValue(id, out var r) ? r : null;

        public static Dictionary<string, WearRow> Read(Table table)
        {
            var rows = new Dictionary<string, WearRow>();
            foreach (var r in table.Rows)
                rows[r.Id] = new WearRow
                {
                    Id = r.Id,
                    Places = r.List("places"),
                    Does = r.Has("does") ? r.Text("does") : null,
                    Keeps = r.Has("keeps") ? r.Text("keeps") : null,
                    WarmC = r.Has("warm_c") ? r.Number("warm_c") : 0f,
                    SinkKPa = r.Has("sink_kpa") ? r.Number("sink_kpa") : 0f,
                    TrackX = r.Has("track_x") ? r.Number("track_x") : 0f,
                    Ammo = r.Has("ammo") ? r.Text("ammo") : null,
                    SaidOn = r.Text("said_on"),
                    SaidOff = r.Text("said_off"),
                    Look = r.Has("look") ? r.Text("look") : null,
                };
            return rows;
        }
    }

    public sealed class WearSettings
    {
        public static readonly WearSettings Live = new WearSettings();
        /// <summary>The share of its kg a worn thing weighs. 0 (the director, 1 January): nothing; in the pack it weighs its kg</summary>
        public float wornWeighs;
    }

    static class WearSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.worn_by_hand", () => WornGear.ByHand, v => WornGear.ByHand = v);
            SheetRows.Where<WearSettings>(() => new[] { WearSettings.Live });
            SheetRows.H<WearSettings>("gear.worn_weighs", s => s.wornWeighs, (s, v) => s.wornWeighs = v);
        }
    }
}
