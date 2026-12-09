using UnityEngine;

namespace GrandEngine
{
    // START-1 (Lead 12-09, director's "zero start"), behind ring1_start_zero (ships 0; 0 = today exactly). When 1 it implies the
    // plain start (BASE-0), gathering (GATHER-1) and the campfire. The start, need by need:
    //   1. You wake on plain snow beside a DYING campfire (ring1_zero_fire_s of fuel; wood only). Pistol + one clip (ring1_zero_clips),
    //      an empty sack. No bars, no scrap pile, no stove, bunk, bench, hopper, chest or stored buildings.
    //   2. Bare hands: log piles (a little wood) and loose scrap near the fire. Standing trees need the AXE, coal lumps and ore the PICK
    //      (the prompt names the missing tool).
    //   3. The campfire: the hand recipe from wood (GATHER-1).
    //   4. Axe and pick: hand recipes, scrap + wood. A tree takes ring1_zero_tree_swings swings, then falls (its stump stays) and
    //      gives ring1_zero_tree_wood wood; it never grows back. Tools are sack items with no wear.
    //   5. The stove (the home heat): a hand recipe (coal + scrap), set down at the home spot when made; it burns long
    //      (ring1_zero_stove_burn_s a coal). The bench is a hand recipe that shows only while a stove stands (Coder 3's call).
    //   6. No raid before the first stove is lit; that starts the raid clock (ring1_zero_first_raid_s), and the first raid is one raider.
    //   7. The smelter is made at the bench (ore + coal -> bars -> clips: the only ammo, plus crates).
    //   8. Bunk, chest, sledge, drill/belt, turret: none free, each has a recipe (the bunk: bunk_r1, at the bench).
    public static class Start1
    {
        static readonly KnobF kOn = new KnobF("ring1_start_zero", 0);
        public static int OnForTest = -1; // tests: 1 = on, 0 = off, -1 = the knob
        public static int Saved = -1;     // a saved world's own answer (Ring1Save.PeekZero): 1 / 0, -1 = no save
        public static bool On => Ring1.On && (Saved >= 0 ? Saved == 1 : OnForTest >= 0 ? OnForTest == 1 : kOn.I == 1);

        public static bool BunkBuilt;     // the bunk was made (until then there is no bed, no bunk warmth, no bunk heal)
        public static float LitT = -1f;   // seconds since the first stove was lit (-1 = never lit: no raids)
        public static bool HasBunk => !On || BunkBuilt;
        public static bool RaidsHeld => On && LitT < 0f;

        public static float FireS => Mathf.Max(1f, Knobs.Get("ring1_zero_fire_s", 90f));
        public static float StoveBurnS => Mathf.Max(1f, Knobs.Get("ring1_zero_stove_burn_s", 120f));
        public static float FirstRaidS => Mathf.Max(0f, Knobs.Get("ring1_zero_first_raid_s", 240f));
        public static int StartClips => Mathf.Max(0, Knobs.GetI("ring1_zero_clips", 1));
        public static bool Hopper => Knobs.GetI("ring1_zero_hopper", 0) == 1;
        public static int TreeSwings => Mathf.Max(1, Knobs.GetI("ring1_zero_tree_swings", 5));
        public static float SwingS => Mathf.Max(0.1f, Knobs.Get("ring1_zero_swing_s", 0.8f));
        // the dying fire: in front of you as you wake (you face the home spot), a step past it
        public static Vector3 FirePos => Ring1.HomeHeatPos + new Vector3(Knobs.Get("ring1_zero_fire_dx_m", 0f), 0f, Knobs.Get("ring1_zero_fire_dz_m", -1f));
        public static Vector2Int FireTile
        {
            get { var t = Grid.ToTile(FirePos); if (t == HomeHeat.Tile) t += new Vector2Int(0, -1); return t; } // never on the stove's spot
        }

        public const string NoPickText = "Needs a pick", NoAxeText = "Needs an axe";
        public static bool HasPick(Engineer en) => en && en.CountOf(OreType.Pick) > 0;
        public static bool HasAxe(Engineer en) => en && en.CountOf(OreType.Axe) > 0;
        // null = the hands (or the tool) can work it; else the missing tool
        public static string ToolWhy(Gather.Kind k, Engineer en)
        {
            if (!On) return null;
            if (k == Gather.Kind.Snag) return HasAxe(en) ? null : NoAxeText;
            if (k == Gather.Kind.Coal) return HasPick(en) ? null : NoPickText;
            return null;
        }
        public static string MineWhy(Engineer en) => On && !HasPick(en) ? NoPickText : null;

        public static void Reset() { BunkBuilt = false; LitT = -1f; }

        // Ring1Make.Shows: null = the usual rules; false = hidden
        public static bool? Row(Craft.Recipe r)
        {
            if (r.id == "axe_r1" || r.id == "stove_r1" || r.id == "bunk_r1") { if (!On) return false; }
            if (r.id == "stove_r1" && HomeHeat.I != null) return false; // one stove
            if (r.id == "bench_r1" && On && HomeHeat.I == null) return false; // the bench needs a standing stove
            return null;
        }

        // Ring1.Build under the knob: the dying fire (made before the gather scatter, so its warm circle is kept clear)
        public static void Build()
        {
            Reset();
            if (!On) return;
            var t = FireTile;
            if (Grid.At(t) != null) return;
            var f = Campfire.Make(t);
            f.SetFuelS(Mathf.Min(FireS, Campfire.BurnS)); // seconds on the wood that is burning (no wood waiting)
            if (FireS > Campfire.BurnS) for (int i = 0; i < Mathf.Min(Campfire.Cap, Mathf.CeilToInt(FireS / Campfire.BurnS) - 1); i++) f.items.Add(OreType.Wood);
            Telemetry.Log("zero_start", "fire_s", FireS);
        }

        // Sack.Step (player 0): a made stove or bunk is set down where it belongs; the raid clock
        public static void Step(Engineer en, float dt)
        {
            if (!On || !en) return;
            if (en.CountOf(OreType.HomeStove) > 0 && HomeHeat.I == null && Grid.At(HomeHeat.Tile) == null)
            {
                en.RemoveAt(en.carry.LastIndexOf(OreType.HomeStove));
                HomeHeat.Make(HomeHeat.Tile);
                Telemetry.Log("zero_stove_set");
            }
            if (en.CountOf(OreType.Bunk) > 0 && !BunkBuilt)
            {
                en.RemoveAt(en.carry.LastIndexOf(OreType.Bunk));
                MakeBunk();
            }
        }

        // Ring1Visits.Tick: the clock starts the first time a stove is lit
        public static void Tick(float dt)
        {
            if (!On) return;
            if (LitT >= 0f) { LitT += dt; return; }
            if (HomeHeat.I != null && HomeHeat.I.Lit) { LitT = 0f; Telemetry.Log("zero_stove_lit"); }
        }

        public static void MakeBunk()
        {
            if (BunkBuilt) return;
            BunkBuilt = true;
            Heat.Points.RemoveAll(p => p.name == "bunk");
            Heat.Points.Add(new Heat.Point { pos = Ring1.BunkPos, r = Ring1.BunkWarmM, heat = 0f, name = "bunk" });
            if (Ring1.BaseRoot) Ring1.MakeBunkView(Ring1.BaseRoot);
            Telemetry.Log("zero_bunk_set");
        }
    }
}
