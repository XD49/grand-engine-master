using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Machines.MachineTables))]

namespace GE.Survival.Machines
{
    // The damage model as data (ENEMY-NUMBERS-1, ENEMY-PARTS-2, the director 1 January: a hit is damage against health, never a number of rounds).
    //   machines:      health; tier_x: times this for each tier above the first. stop_s, rest_s: a hit stops it so long, then nothing stops it for so long.
    //                  push_m: how far a core hit throws it back. stagger_s: its halt when a plate breaks.
    //                  core_spoils: the chance, for each part he did not shoot, that a kill through the core ruins it. core_blast: the blast of such a kill.
    //   machine_parts: what it is made of. core: no health of its own. part: its own health, and a hit hurts the body too. plate: nothing passes it.
    //                  material: a row of materials.csv, its share for each kind of harm. covers: the parts behind this plate.
    //                  gives, works: the thing a saved one is, and the chance that it still works.
    // One more machine is one row there and its parts here.
    static class MachineTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("machines")
                .Text("name", 30)
                .Number("health", 1f, 1000000f)
                .Number("tier_x", 1f, 10f)
                .Number("stop_s", 0f, 10f)
                .Number("rest_s", 0f, 10f)
                .Number("push_m", 0f, 20f)
                .Number("stagger_s", 0f, 10f)
                .Whole("hit_breaks_bite", 0, 1)
                .Number("bite", 0f, 1000f)
                .Number("bite_wind_s", 0f, 10f)
                .Number("bite_every_s", 0f, 60f)
                .Number("core_spoils", 0f, 1f)
                .Number("core_blast", 0f, 100000f)
                .Number("core_blast_m", 0f, 50f));
            TableReader.Define(new TableSpec("machine_parts")
                .Text("machine", 30)
                .Text("kind", 10)
                .Number("health", 0f, 1000000f)
                .Text("material", 30)
                .List("covers")
                .OptionalText("gives", 30)
                .Number("works", 0f, 1f)
                .Text("about", 80));
        }
    }
}
