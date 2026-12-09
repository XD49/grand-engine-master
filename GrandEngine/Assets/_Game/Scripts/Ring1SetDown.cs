using UnityEngine;

namespace GrandEngine
{
    // PLAY-2 item 2 (director 12-09: "should be placed down the same as other buildings"). Behind ring1_place_as_building (1).
    //   The field burner and the field mast are pocket items (OreType), not stock buildings, but with this knob on they go down
    //   through the Builder like any building: take one in hand (a hotbar slot, or click it in the pack), its ghost sits on the
    //   cursor / crosshair, left mouse sets it down, the same refusal lines (too far, tile taken, standing here, past the edge),
    //   Q or right-click puts it away. N stays only as the burner's on/off switch. 0 = the old N set-down in front of you.
    //   Neither needs a build circle (the mast is how you make one; the burner is how you stay warm out there), as before.
    public static class SetDown
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_place_as_building", 1) == 1;
        public static bool IsPocketBuilding(OreType t) => t == OreType.FieldBurner || t == OreType.FieldMast || t == OreType.Bench || t == OreType.Campfire; // INV-1: the bench; GATHER-1: the campfire
        // the pocket building an item id stands for (null: not one, or the knob is off)
        public static OreType? Of(int itemId) => On && Item.IsOre(itemId) && IsPocketBuilding(Item.OreOf(itemId)) ? Item.OreOf(itemId) : (OreType?)null;
        // the kind the building really is (its ghost: 1 x 1, no facing)
        public static BKind KindOf(OreType t) => t == OreType.FieldBurner || t == OreType.Campfire ? BKind.Chest : BKind.Wall;

        public static string Check(OreType t, Vector2Int origin, Vector3 from, Engineer en)
        {
            if (!en || en.CountOf(t) <= 0) return $"No {Ore.Name(t).ToLower()} left: make one (TAB)";
            if (!Tune.InReach(from, origin, Vector2Int.one)) return Tune.TooFar;
            float mh = Layout.MapHalf - 1;
            if (Mathf.Abs(origin.x) > mh || Mathf.Abs(origin.y) > mh) return "Past the edge of the ground";
            if (!en.Dead && Grid.ToTile(en.transform.position) == origin) return Builder.StandingHere;
            if (!Grid.Free(origin)) return "Tile is taken";
            return null;
        }

        // the build bar: a pocket building you carry gets a row-1 slot (the first empty or locked one) if it has none
        public static void Slot(Engineer en)
        {
            if (!On || !en) return;
            foreach (var t in new[] { OreType.FieldBurner, OreType.FieldMast, OreType.Bench, OreType.Campfire })
            {
                int id = Item.Of(t);
                if (en.CountOf(t) <= 0 || System.Array.IndexOf(Quick.Slot, id) >= 0) continue;
                for (int i = 0; i < Quick.Slot.Length; i++)
                {
                    int k = Quick.Slot[i];
                    bool free = k < 0 || (Item.IsBuilding(k) && !Tech.Unlocked[k] && GameState.Stock[k] <= 0);
                    if (free) { Quick.Slot[i] = id; break; }
                }
            }
        }
    }

    // PLAY-2 item 3 (director 12-09: "we have to bring all resources home"). Behind ring1_field_build_only (1). Inside a field
    // mast's circle only the drill, the belt (and the field burner and mast, which go down anywhere, SetDown) may be built;
    // everything else (smelter, hopper, assembler, chest, turret...) only inside the home build circle. 0 = any circle.
    public static class FieldRule
    {
        public const string HomeOnly = "Home only: carry it back";
        public static bool On => BuildCircle.On && Knobs.GetI("ring1_field_build_only", 1) == 1;
        public static bool FieldKind(BKind k) => k == BKind.Belt || k == BKind.Drill || k == BKind.BigDrill;
        public static bool AtHome(Vector2Int origin, int size)
        {
            var p = Grid.ToWorld(origin) + new Vector3((size - 1) * 0.5f, 0f, (size - 1) * 0.5f) - BuildCircle.BaseAt; p.y = 0f;
            return p.sqrMagnitude <= BuildCircle.BaseM * BuildCircle.BaseM;
        }
        // null = allowed (called after the build-circle check passed)
        public static string Why(BKind k, Vector2Int origin, int size) => !On || FieldKind(k) || (k == BKind.Turret && Turret1.On) || AtHome(origin, size) ? null : HomeOnly; // TUR-1: the ring 1 turret says its own home line (Turret1.PlaceWhy)
    }

    public static partial class Cmds
    {
        // PLAY-2 item 2: a = the OreType; the sim checks again, takes the item from the pockets and builds it
        static CmdResult ApplySetDown(Cmd c)
        {
            var en = Who(c.player);
            var t = (OreType)c.a;
            if (!SetDown.IsPocketBuilding(t)) return No("not a pocket building");
            if (!en) return No("nobody");
            if (SetDown.Check(t, c.tile, en.transform.position, en) is string why) return No(why);
            int i = en.carry.LastIndexOf(t);
            if (i < 0) return No("none in the pockets");
            en.RemoveAt(i);
            if (t == OreType.Campfire && !Campfire.On) return No("off");
            if (t == OreType.FieldBurner) FieldBurner.Make(c.tile); else if (t == OreType.Campfire) Campfire.Make(c.tile); else if (t == OreType.Bench) Bench.Make(c.tile); else FieldMast.Make(c.tile);
            return Done();
        }
    }
}
