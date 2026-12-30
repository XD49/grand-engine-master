using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Thaw.ThawTables))]

namespace GE.Survival.Thaw
{
    // THAW-1 (the director 31 Dec): StreamingAssets/Tables/thaw_sites.csv, one row a step of the ladder. The steps differ by their row only.
    //   word: what he reads. model: a CrashWatch/ model, or "machine" (grey boxes) until Art's pieces come. x_m, y_m, z_m: the ice block.
    //   stall_c, full_c: the warmth at the ice, none below stall, full speed from full. nights: the time at full speed, in lengths of one
    //   night (1 = a whole night, whatever a night lasts). gifts: a source in drop_lists.csv. draws: how strongly the thaw calls the
    //   patrol, 0 = the site calls nobody (a fire there is still a fire). back_days: game days until it lies at another place.
    //   count, apart_m: how many in the world and how far apart; the placement rows (PLACE-1) take these two over.
    //   Every number is a stand-in for the director to tune.
    static class ThawTables
    {
        static void Tables() => TableReader.Define(new TableSpec("thaw_sites")
            .Text("word", 40).Text("model", 60)
            .Number("x_m", 0.2f, 10f).Number("y_m", 0.2f, 10f).Number("z_m", 0.2f, 10f)
            .Number("stall_c", 0f, 200f).Number("full_c", 0.1f, 400f).Number("nights", 0.001f, 10f)
            .Text("gifts", 40).Number("draws", 0f, 10f).Number("back_days", 0f, 1000f)
            .Whole("count", 0, 1000).Number("apart_m", 0f, 5000f));
    }
}
