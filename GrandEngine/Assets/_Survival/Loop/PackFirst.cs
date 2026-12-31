using GE.Survival.Core;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.PackFirstSheetRows))]

namespace GE.Survival.Loop
{
    // PACK-FIRST-1 (the director 12-31: "things should enter inventory first and we need to be the one put the item in to hot bar itself").
    // The switch pack.pickups_to_pack, OFF by default (off: the bar fills first, as he played it). On: every thing that comes in by itself (picked up,
    // looted, made, taken from a box) joins a stack of its kind wherever that lies, else takes a pack place; a full pack refuses it and it stays where it
    // was. The rule itself is Inventory.RoomFor; each player's pack takes the switch in LoopInventory. What he wakes with (the matches) stays on the bar,
    // and a thing that replaces the one in his hand stays in his hand (Inventory.AddAt). Things carried in the arms never pass here.
    public static class PackFirst { public static bool On; }

    static class PackFirstSheetRows
    {
        static void Rows() => SheetRows.SwStatic("pack.pickups_to_pack", () => PackFirst.On, v => PackFirst.On = v);
    }
}
