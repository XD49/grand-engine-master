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
        public static int PileScrap, PileCoal, PileClips;

        public static void Reset()
        {
            Held.Clear();
            PileScrap = Mathf.Max(0, Knobs.GetI("ring1_pile_scrap", 30));
            PileCoal = Mathf.Max(0, Knobs.GetI("ring1_pile_coal", 8));
            PileClips = Mathf.Max(0, Knobs.GetI("ring1_pile_clips", 2));
            if (Start1.On) PileScrap = PileCoal = PileClips = 0; // START-1: no scrap pile
        }

        // a recipe shows under ring 1 once any of its materials has been held (no materials: always)
        public static bool Shows(Craft.Recipe r)
        {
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
            if (opened.Count == 0) return;
            Telemetry.Log("recipe_seen", "item", t.ToString(), "n", opened.Count);
            Unlocks.Opened?.Invoke("NEW RECIPE", string.Join(", ", opened));
            Sfx.Klink(1.5f, true);
        }
        static bool Has(Craft.Recipe r) => Unlocks.Has(r.unlock);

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
