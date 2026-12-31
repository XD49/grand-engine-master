using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Thaw.ThawTables))]

namespace GE.Survival.Thaw
{
    // THAW-1 (the director 31 Dec): StreamingAssets/Tables/thaw_sites.csv, one row a step of the ladder. The steps differ by their row only.
    //   word: what he reads. model: a CrashWatch/ model, or "machine" (grey boxes) until Art's pieces come. x_m, y_m, z_m: the ice block.
    //   A BIGGER FIRE THAWS FASTER (the director 31 Dec). stall_c: the warmth at the ice where the thaw starts. full_c: the warmth for the top
    //   speed; between them the speed rises evenly. top_speed: that speed, 1 = as "nights" says. nights: the time at speed 1, in lengths of one
    //   night (1 = a whole night, whatever a night lasts). The warmth is the fire's own, not capped as it is for his body: 11 degrees a kW at it. draws: how strongly the thaw calls the
    //   patrol, 0 = the site calls nobody (a fire there is still a fire). back_days: game days until it lies at another place.
    //   count, apart_m: how many in the world and how far apart; the placement rows (PLACE-1) take these two over.
    //   The row "sleeper" gives only the thaw of the sleeper (switch thaw.sleeper_big_fire); its place, raid and core are its own.
    //   Every number is a stand-in for the director to tune.
    static class ThawTables
    {
        // thaw_gifts.csv: what a thawed site holds, a row a thing: site = a row of thaw_sites, item = a row of things.csv, chance 0 to 1 (each row rolled alone,
        // by the seed), least to most of it. Its own table, not drops.csv: that one is for things that lie on the ground and need a shape there.
        static void Tables()
        {
            TableReader.Define(new TableSpec("thaw_gifts").Text("site", 40).Text("item", 40).Number("chance", 0f, 1f).Whole("least", 1, 1000).Whole("most", 1, 1000));
            TableReader.Define(new TableSpec("thaw_sites")
            .Text("word", 40).Text("model", 60)
            .Number("x_m", 0.2f, 10f).Number("y_m", 0.2f, 10f).Number("z_m", 0.2f, 10f)
            .Number("stall_c", 0f, 2000f).Number("full_c", 0.1f, 5000f).Number("top_speed", 0.1f, 100f).Number("nights", 0.001f, 10f)
            .Number("draws", 0f, 10f).Number("back_days", 0f, 1000f)
            .Whole("count", 0, 1000).Number("apart_m", 0f, 5000f));
        }
    }
}
