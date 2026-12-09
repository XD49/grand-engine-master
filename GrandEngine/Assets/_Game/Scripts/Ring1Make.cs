using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R12: hand making from the scrap pile (walkthrough items 2 to 5). Behind ring1_on.
    //   The scrap pile in the base holds ring1_pile_scrap scrap, ring1_pile_coal coal and ring1_pile_clips clips. Walking within
    //   ring1_pile_take_m takes what fits: scrap goes to the pockets, coal to the sack, clips to the gun's clips.
    //   The ring 1 recipes are rows of recipes.csv with unlock "ring1" (pick, heater II, sledge, field burner; belt and drill are the
    //   old rows). Under ring 1 a recipe shows only once one of its materials has been held (Minecraft's recipe book). The first
    //   time a material opens recipes, the loud line names them (F1: "the picture flashes once; a soft chime").
    //   Pockets: ring1_pockets (8) slots for everything that is not sack ore (Pack.Cap, Pack.SlotsUsed).
    public static class Ring1Make
    {
        public static readonly HashSet<OreType> Held = new HashSet<OreType>();
        public static readonly HashSet<string> Popped = new HashSet<string>(); // START-1b: recipes the zero start has already called out
        public static int PileScrap, PileCoal, PileClips;

        public static void Reset()
        {
            Held.Clear(); Popped.Clear(); popT = 0f;
            PileScrap = Mathf.Max(0, Knobs.GetI("ring1_pile_scrap", 30));
            PileCoal = Mathf.Max(0, Knobs.GetI("ring1_pile_coal", 8));
            PileClips = Mathf.Max(0, Knobs.GetI("ring1_pile_clips", 2));
            if (Start1.On) PileScrap = PileCoal = PileClips = 0; // START-1: no scrap pile
        }

        // a recipe shows under ring 1 once any of its materials has been held (no materials: always)
        public static bool Shows(Craft.Recipe r)
        {
            if (Ring1FireOnly.On) return false; // ZERO-1: nothing is made in the fire-only build (no rows, no NEW RECIPE pops)
            if (!Ring1.On || r.ins == null || r.ins.Length == 0) return true;
            if (r.id == Turret1.RecipeId) return Turret1.Unlocked; // TUR-1: the ring 1 turret only once raid 2 has come (and ring1_turret_on)
            if (Turret1.Shows(r) is bool tur) return tur; // TUR-1: the old turret row hidden under the switch
            if (Inv1.RowOff(r)) return false; // INV-1: its rows only under ring1_inv_slots
            if (Start1.Row(r) is bool zero) return zero; // START-1: the axe, stove and bunk only under ring1_start_zero; the bench needs a standing stove
            if (r.id == "campfire" && !Campfire.On) return false; // GATHER-1: the campfire only under ring1_campfire_on
            if (r.id == "belt") return false; // R14 (Lead call): ring 1 belts are paid in ore per tile (R7), the old bar + gear recipe is hidden
            foreach (var t in r.ins) if (Held.Contains(t)) return true;
            return false;
        }

        // Engineer.Add calls this for every item put in the carry
        public static void OnHeld(OreType t)
        {
            if (!Ring1.On || Held.Contains(t)) return;
            var opened = new List<string>();
            void Look(Craft.Recipe[] rs) { foreach (var r in rs) if (Has(r) && !Shows(r) && r.id != Turret1.RecipeId && System.Array.IndexOf(r.ins, t) >= 0) opened.Add(r.name.Replace(" x2", "")); } // TUR-1: the turret opens by raids, not by a held material (its own line)
            Look(Craft.Parts); Look(Craft.Builds);
            Held.Add(t);
            if (Start1.On) return; // START-1b: the zero start calls a recipe out once it can be MADE (StepPop), not when a material is first held
            if (opened.Count == 0) return;
            Telemetry.Log("recipe_seen", "item", t.ToString(), "n", opened.Count);
            Unlocks.Opened?.Invoke("NEW RECIPE", string.Join(", ", opened));
            Sfx.Klink(1.5f, true);
        }
        static bool Has(Craft.Recipe r) => Unlocks.Has(r.unlock);

        // START-1b (Lead 12-09): under ring1_start_zero the loud line names a recipe the first time you hold all it takes (its player
        // name, "x2" cut), never one you cannot make yet. Checked every ring1_zero_pop_s (0.5) of sim time from Start1.Step. The
        // book still lists rows by the held-material rule (Shows). `quiet` = mark what is makeable now without a line (a loaded save).
        static float popT;
        public static List<string> StepPop(float dt, bool quiet = false)
        {
            if (!Start1.On) return null;
            popT -= dt; if (popT > 0f && !quiet) return null;
            popT = Mathf.Max(0.05f, Knobs.Get("ring1_zero_pop_s", 0.5f));
            List<string> opened = null;
            void Look(Craft.Recipe[] rs)
            {
                foreach (var r in rs)
                {
                    if (Popped.Contains(r.id) || !Has(r) || !r.On || r.id == Turret1.RecipeId || !Shows(r) || !Craft.HasStuff(r)) continue;
                    Popped.Add(r.id); (opened ??= new List<string>()).Add(r.name.Replace(" x2", ""));
                }
            }
            Look(Craft.Parts); Look(Craft.Builds);
            if (opened == null || quiet) return opened;
            Telemetry.Log("recipe_makeable", "n", opened.Count);
            Unlocks.Opened?.Invoke("NEW RECIPE", string.Join(", ", opened));
            Sfx.Klink(1.5f, true);
            return opened;
        }

        // the scrap pile: walking close takes what fits (a live player 0; Sim.Step via Sack.Step)
        public static void StepPile(Engineer en)
        {
            if (PileScrap + PileCoal + PileClips <= 0) return;
            var v = Ring1.ScrapPos - en.transform.position; v.y = 0f; float m = Knobs.Get("ring1_pile_take_m", 2.5f);
            if (v.sqrMagnitude > m * m || !Ring1Take.Go(Ring1Take.What.Pile)) return; // TUNE-1: only after E
            int s = 0, c = 0, k = PileClips;
            while (PileScrap > 0 && Pack.Room(OreType.Scrap, en, 0, null) > 0) { en.Add(OreType.Scrap); PileScrap--; s++; }
            while (PileCoal > 0 && Pack.Room(OreType.Coal, en, 0, null) > 0) { en.Add(OreType.Coal); PileCoal--; c++; } // (knob off: Pack.Room is Sack.Room for coal)
            if (Inv1.On) k = Mathf.Min(k, Inv1.Room(Item.Clip, en)); // INV-1: clips take slots too
            Fight.Clips += k; PileClips -= k;
            if (s + c + k == 0) return;
            Telemetry.Log("pile_take", "scrap", s, "coal", c, "clips", k);
            Sack.RaisePicked(s + c + k, Ring1.ScrapMake ? Ring1.ScrapMake.position : Ring1.ScrapPos, s >= c ? OreType.Scrap : OreType.Coal);
        }
    }
}
