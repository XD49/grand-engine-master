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
        public static float Raid1T = -1f; // START-1b: LitT when the first raid came (-1 = not yet): raid 2 waits ring1_zero_raid2_gap_s after it
        public static bool HasBunk => !On || BunkBuilt;
        public static bool RaidsHeld => On && (LitT < 0f || Ring1FireOnly.On); // ZERO-1: no raids at all in the fire-only build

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
            if (k == Gather.Kind.Snag) return HasAxe(en) || Ring1FireOnly.On ? null : NoAxeText; // ZERO-1: nothing can be made, so trees give sticks by hand
            if (k == Gather.Kind.Coal) return HasPick(en) ? null : NoPickText;
            return null;
        }
        public static string MineWhy(Engineer en) => On && !HasPick(en) ? NoPickText : null;

        public static void Reset() { Ring1.BunkAt = null; BunkBuilt = false; LitT = -1f; Raid1T = -1f; }

        // ---- START-1b (Lead call 12-09): no death spiral, and a gentler raid ramp
        //   Down under the zero start: the axe and the pick stay with you (the pistol is never in the sack); the rest drops where you
        //   fell, as before. You wake at the nearest LIT fire to where you fell (campfire, field burner or stove; the bunk if it is built
        //   and the stove is lit); with no lit fire anywhere, at the home spot beside a new dying fire (ring1_zero_fire_s, as the start).
        //   Raids: the first ring1_zero_one_raids (2) raids are one raider, then ring1_zero_raid_n (2); raid 2 comes
        //   ring1_zero_raid2_gap_s (480) after raid 1.
        public static bool KeepOnDown(OreType t) => On && (t == OreType.Axe || t == OreType.Pick);
        public static float Raid2GapS => Mathf.Max(0f, Knobs.Get("ring1_zero_raid2_gap_s", 480f));
        public static int RaidSize(int visitsBefore, int usual)
        {
            if (visitsBefore < Mathf.Max(0, Knobs.GetI("ring1_zero_one_raids", 2))) return 1;
            int n = Knobs.GetI("ring1_zero_raid_n", 2);
            return n > 0 ? n : usual; // 0 = the usual growth
        }
        // Ring1Visits.Tick: the clock of a site, so the first raid lands FirstRaidS after the first lit stove and raid 2 Raid2GapS after raid 1
        public static float HoldClock(int visits, float iv, float t)
        {
            if (visits == 0) return iv - (FirstRaidS - LitT);
            if (visits >= 1 && Raid1T < 0f) Raid1T = Mathf.Max(0f, LitT); // a save from before START-1b (no raid1T): raid 2 counts from now
            if (visits == 1) return iv - (Raid1T + Raid2GapS - LitT);
            return t;
        }
        public static void OnRaid(int visitsBefore) { if (On && visitsBefore == 0) Raid1T = Mathf.Max(0f, LitT); }

        // director's play 12-09 ("no ammo when I respawn so I die again"): you wake with at least a full pistol and
        // ring1_zero_wake_clips - 1 spare clips; a top-up, never an add (no ammo farm by going down)
        public static void WakeAmmo()
        {
            if (!On || Ring1FireOnly.On) return;
            int k = Mathf.Max(0, Knobs.GetI("ring1_zero_wake_clips", 2)); if (k == 0) return;
            if (Fight.Ammo < Fight.Mag) Fight.Ammo = Fight.Mag;
            Fight.Clips = Mathf.Max(Fight.Clips, k - 1);
        }
        public static float WakeSafeM => Mathf.Max(0f, Knobs.Get("ring1_zero_wake_safe_m", 25f));
        // flat metres from p to the nearest live raider (a big number when none)
        public static float RaiderM(Vector3 p)
        {
            float m = 1e6f; foreach (var r in Raider.All) { if (r == null || r.hp <= 0f) continue; var v = r.pos - p; v.y = 0f; m = Mathf.Min(m, v.magnitude); }
            return m;
        }
        static Vector3 DyingFireSpot => Grid.ToWorld(FireTile);
        // WarmthMeter.Wake under the knob: where you wake (the view's respawn follows PlayerState.wakeAt)
        public static Vector3 WakeAt(Vector3 fell)
        {
            fell.y = 0f;
            if (BunkBuilt && HomeHeat.I != null && HomeHeat.I.Lit && RaiderM(Ring1.WakePos) >= WakeSafeM) return Ring1.WakePos;
            // the nearest lit fire with no raider within ring1_zero_wake_safe_m (else you wake beside the one that downed you, over and
            // over: the 12-09 run went down 9 times in 2 min at the ore camp); none safe: the lit fire farthest from the raiders
            Stove best = null; float bd = float.MaxValue; Stove far = null; float fm = -1f;
            foreach (var s in Stove.Stoves)
            {
                if (s == null || !s.Alive || !s.Lit) continue;
                float rm = RaiderM(s.Centre); if (rm > fm) { fm = rm; far = s; }
                if (rm < WakeSafeM) continue;
                var v = s.Centre - fell; v.y = 0f; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = s; }
            }
            if (best == null && far != null && (RaiderM(DyingFireSpot) < WakeSafeM)) { best = far; bd = (far.Centre - fell).sqrMagnitude; } // the home spot is no safer
            if (best != null)
            {
                var c = best.Centre; c.y = 0f; var d = fell - c; d.y = 0f; d = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.forward;
                float m = Mathf.Clamp(best.StoveWarmM * 0.45f, 1.4f, 2.2f); // inside its warm circle, clear of it
                Telemetry.Log("zero_wake", "at", best.PointName, "m", Mathf.Round(Mathf.Sqrt(bd)));
                return Ground.Snap(c + d * m);
            }
            var f = DyingFire();
            Telemetry.Log("zero_wake", "at", "new_fire");
            if (f != null && Grid.ToTile(f.Centre) != FireTile) { var c = f.Centre; c.y = 0f; return Ground.Snap(c + Vector3.forward * 1.6f); }
            return Ground.Snap(Ring1.PlainStartPos);
        }
        // a dying fire at the start's fire spot (a cold campfire there is refuelled, a ruin there is cleared), else on a free tile next to it
        public static Campfire DyingFire()
        {
            var t = FireTile;
            var ru = Ruin.At(t); if (ru) ru.Clear();
            Campfire f = Grid.At(t) as Campfire;
            if (f == null || f.wrecked)
            {
                if (!Grid.Free(t)) { f = null; foreach (var o in new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, -1), new Vector2Int(1, -1), new Vector2Int(-1, -1), new Vector2Int(2, 0), new Vector2Int(-2, 0) }) if (Grid.Free(t + o) && t + o != HomeHeat.Tile && !Ruin.At(t + o)) { t += o; break; } }
                if (!Grid.Free(t)) return null;
                f = Campfire.Make(t);
            }
            Fuel(f);
            return f;
        }
        static void Fuel(Campfire f)
        {
            f.items.Clear();
            f.SetFuelS(Mathf.Min(FireS, Campfire.BurnS)); // seconds on the wood that is burning (no wood waiting)
            if (FireS > Campfire.BurnS) for (int i = 0; i < Mathf.Min(Campfire.Cap, Mathf.CeilToInt(FireS / Campfire.BurnS) - 1); i++) f.items.Add(OreType.Wood);
            f.burntOut = false; Stove.SyncHeat(f.PointName);
        }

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
            Fuel(Campfire.Make(t));
            Ring1FarShapes.Build(Grid.ToWorld(t)); // ZERO-1 polish 3
            Telemetry.Log("zero_start", "fire_s", FireS);
        }

        // Sack.Step (player 0): a made stove or bunk is set down where it belongs; the raid clock
        public static void Step(Engineer en, float dt)
        {
            if (!On || !en) return;
            Ring1Make.StepPop(dt); // START-1b: the NEW RECIPE line once a recipe can be made
            if (SetDown.On) return; // SET-1: the stove and the bunk wait in the sack; the player sets them down like any building (SetDown)
            var stoveT = ColdRule.On ? Grid.ToTile(ColdRule.SetDownAt(en)) : HomeHeat.Tile; // PLAY3-4: anywhere (in front of the player) under the one rule
            if (en.CountOf(OreType.HomeStove) > 0 && HomeHeat.I == null && Grid.At(stoveT) == null)
            {
                en.RemoveAt(en.carry.LastIndexOf(OreType.HomeStove));
                HomeHeat.Make(stoveT);
                Telemetry.Log("zero_stove_set");
            }
            if (en.CountOf(OreType.Bunk) > 0 && !BunkBuilt)
            {
                en.RemoveAt(en.carry.LastIndexOf(OreType.Bunk));
                if (ColdRule.On) Ring1.BunkAt = ColdRule.SetDownAt(en) + Vector3.right * 1.5f; // PLAY3-4: beside the player, not on the stove spot
                MakeBunk();
            }
        }

        // Ring1Visits.Tick: the clock starts the first time a stove is lit
        public static void Tick(float dt)
        {
            Ring1FarShapes.Draw(); // ZERO-1 polish 3: the far lamp by night
            if (!On) return;
            if (LitT >= 0f) { LitT += dt; return; }
            if (HomeHeat.I != null && HomeHeat.I.Lit) { LitT = 0f; Telemetry.Log("zero_stove_lit"); }
        }

        // SET-1: the tiles the made bunk lies on (1 x 2.1 m along z): nothing else is set down there
        public static readonly Vector2Int[] BunkSpan = { new Vector2Int(0, -1), Vector2Int.zero, new Vector2Int(0, 1) };
        public static bool BunkCovers(Vector2Int origin, int size)
        {
            if (!On || !BunkBuilt) return false;
            var bt = Grid.ToTile(Ring1.BunkPos);
            foreach (var o in BunkSpan) { var d = bt + o - origin; if (d.x >= 0 && d.y >= 0 && d.x < size && d.y < size) return true; }
            return false;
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
