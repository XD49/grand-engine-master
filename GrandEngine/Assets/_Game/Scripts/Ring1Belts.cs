using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R7 (mechanics sheet section 9, "slow belts paid per tile"). Behind ring1_on.
    //   Belts run at ring1_belt_speed_mult (0.5) of belt_speed.
    //   Laying a belt tile uses a belt from stock when you have one (the start kit's, or one picked back up: picking a tile up gives
    //   the belt back, no ore, Lead call). With none in stock, each tile costs ring1_belt_ore (2) iron ore, paid as it is laid:
    //   from the sack first, then from the sledge you are towing (sheet: one 60-ore sledge load buys 15 tiles). A tile you cannot
    //   pay for is not laid. While dragging, the status line shows the running price (Builder.DragBelt).
    public static class Ring1Belt
    {
        static readonly KnobF kOre = new KnobF("ring1_belt_ore", 2), kSpeed = new KnobF("ring1_belt_speed_mult", 0.5f);
        public static bool On => Ring1.On;
        public static int Cost => Mathf.Max(0, kOre.I);
        public static float SpeedMult => On ? Mathf.Max(0.01f, kSpeed.V) : 1f;
        public const OreType Pays = OreType.Iron;

        // iron ore the player can pay with now: the sack, then a sledge they tow
        public static int OreHeld(Engineer en, int player)
        {
            int n = 0;
            if (en) foreach (var t in en.carry) if (t == Pays) n++;
            var s = Sledge.HookedTo(player);
            if (s != null) foreach (var t in s.load) if (t == Pays) n++;
            return n;
        }
        // belt tiles the player can lay now: belts in stock, then whole tiles of ore
        public static int Tiles(Engineer en, int player) => GameState.Stock[(int)BKind.Belt] + (Inv1.On ? 0 : Cost > 0 ? OreHeld(en, player) / Cost : 1 << 20);
        public static bool CanLay(Engineer en, int player) => Tiles(en, player) > 0;

        // the sim lays one tile: a belt from stock, else Cost ore (sack first, then the sledge); false = nothing taken
        public static bool Pay(Engineer en, int player)
        {
            if (GameState.Stock[(int)BKind.Belt] > 0) { GameState.Stock[(int)BKind.Belt]--; return true; }
            if (Inv1.On || OreHeld(en, player) < Cost) return false; // INV-1: a tile is one belt item, never ore
            int left = Cost;
            for (int i = en.carry.Count - 1; i >= 0 && left > 0; i--) if (en.carry[i] == Pays) { en.carry.RemoveAt(i); left--; }
            var s = Sledge.HookedTo(player);
            if (s != null && left > 0) { for (int i = s.load.Count - 1; i >= 0 && left > 0; i--) if (s.load[i] == Pays) { s.load.RemoveAt(i); left--; } Sledge.Version++; }
            Paid += Cost;
            Telemetry.Log("ring1_belt_paid", "ore", Cost);
            return true;
        }
        public static int Paid; // ore paid for belt tiles this world (tests, telemetry)

        public static string NoPay(Engineer en, int player) => Inv1.On ? "No belts: make them at the scrap pile" : $"Belt: {Cost} iron ore a tile, you have {OreHeld(en, player)}";

        // the running price while dragging: `laid` tiles sent this drag, `fromStock` of them were belts in stock at the drag's start
        public static string PriceLine(int laid, int fromStock, Engineer en, int player)
        {
            if (Inv1.On) return $"Belt x{laid}   (have {GameState.Stock[(int)BKind.Belt]} belts{(Tiles(en, player) > 0 ? "" : ": NONE LEFT")})"; // INV-1
            int paid = Mathf.Max(0, laid - fromStock), ore = OreHeld(en, player);
            string have = GameState.Stock[(int)BKind.Belt] > 0 ? $"{GameState.Stock[(int)BKind.Belt]} belts + {ore} ore" : $"{ore} ore";
            return $"Belt x{laid}: {paid} x {Cost} = {paid * Cost} ore   (have {have}{(Tiles(en, player) > 0 ? "" : ": CAN'T PAY")})";
        }
    }
}
