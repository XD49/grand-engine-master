using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R2: the player's warmth meter (mechanics sheet: Subnautica's oxygen). Behind ring1_on. Plain sim data in
    // PlayerState (warm), ticked by Players.Tick on the fixed step.
    //   In the open the meter runs down ring1_warm_drain_k (1.5, TUNE-1) seconds a second: ring1_warm_s (90) full, ring1_warm_heater_s (135) while a heater II is
    //   carried. Near any heat in the ONE shared field (Heat.WarmAt; build rule 1: never ask what the source is) it refills from
    //   empty in ring1_warm_refill_s (10). Warnings at ring1_warm_warn1_s (30) and ring1_warm_warn2_s (10) left.
    //   Empty: health drains, full to nothing in ring1_cold_dead_s (20), no regen. Down: the sack stays where you fell (Sack.Drop),
    //   the pockets stay with you, and you wake at the bunk after ring1_wake_s with a full meter.
    public static class WarmthMeter
    {
        public static bool On => Ring1.On;
        public static float FullS => Mathf.Max(1f, Knobs.Get("ring1_warm_s", 90f));
        public static float HeaterS => Mathf.Max(1f, Knobs.Get("ring1_warm_heater_s", 135f));
        public static float RefillS => Mathf.Max(0.1f, Knobs.Get("ring1_warm_refill_s", 10f));
        public static float DeadS => Mathf.Max(0.1f, Knobs.Get("ring1_cold_dead_s", 20f));
        public static float DrainK => Mathf.Max(0f, Knobs.Get("ring1_warm_drain_k", 1.5f)); // TUNE-1: the cold bites (bare 60 s, heater II 90 s)
        public static float WakeS => Mathf.Max(0.1f, Knobs.Get("ring1_wake_s", 5f));
        public static float Warn1 => Knobs.Get("ring1_warm_warn1_s", 30f);
        public static float Warn2 => Knobs.Get("ring1_warm_warn2_s", 10f);
        // HARD-1: warmth with no heat in it (the bunk's spot) only holds you just above freezing: it lifts an empty meter to
        // ring1_bunk_floor_s and lets a fuller one run down to it. ring1_bunk_cold 0 = it refills like any warmth.
        public static bool BunkCold => Knobs.Get("ring1_bunk_cold", 1f) > 0f;
        public static float BunkFloor => Mathf.Max(0.1f, Knobs.Get("ring1_bunk_floor_s", 5f));
        // HARD-1: a fall leaves the pockets with the sack (ring1_death_drop_pockets) and the home fire loses ring1_death_fuel_loss
        // of the fuel it has left (coal and the burning one)
        public static bool DropPockets => Knobs.Get("ring1_death_drop_pockets", 1f) > 0f;
        public static float FuelLoss => Mathf.Clamp01(Knobs.Get("ring1_death_fuel_loss", 0.5f));

        public static bool HasHeater(Engineer en) => en && en.CountOf(OreType.HeaterII) > 0;
        public static float Max(int id) => HasHeater(Cmds.Who(id)) ? HeaterS : FullS;
        public static System.Action<int, int> Warned; // the view: (player, seconds left)

        // Players.Tick, for a live player under ring 1. Returns the hp the cold takes this step (0 while the meter holds).
        public static float Tick(PlayerState p, float dt)
        {
            float max = Max(p.id);
            if (p.warm < 0f) p.warm = max; // a new player starts full
            var en = Cmds.Who(p.id);
            bool warm = en && Heat.WarmAt(en.transform.position);
            float was = p.warm;
            bool hold = warm && BunkCold && !Heat.HotAt(en.transform.position); // HARD-1: warm but no heat: just above freezing
            if (hold) { float f = Mathf.Min(BunkFloor, max); p.warm = p.warm < f ? Mathf.Min(f, p.warm + max / RefillS * dt) : Mathf.Max(f, Mathf.Min(p.warm, max) - dt * Weather.ColdMult * DrainK); }
            else if (warm) p.warm = Mathf.Min(max, p.warm + max / RefillS * dt);
            else p.warm = Mathf.Max(0f, Mathf.Min(p.warm, max) - dt * Weather.ColdMult * Gather.DrainK * DrainK); // STORM-1: x2 in a storm; GATHER-1: x0.5 on a ration
            Gather.Tick(p, dt);
            if (!warm || hold) { Cross(p, was, Warn1); Cross(p, was, Warn2); }
            if (was > 0f && p.warm <= 0f) Telemetry.Log("warm_empty", "player", p.id);
            return p.warm <= 0f ? Fight.DiverHp / DeadS * dt : 0f;
        }
        static void Cross(PlayerState p, float was, float at)
        {
            if (at <= 0f || was <= at || p.warm > at) return;
            Telemetry.Log("warm_warn", "player", p.id, "left", at);
            Warned?.Invoke(p.id, Mathf.RoundToInt(at));
        }

        // Players.Down under ring 1: the sack is left where you fell; the rest stays with you. Returns the down time.
        public static float Down(PlayerState p)
        {
            var en = Cmds.Who(p.id);
            var d = en ? Sack.Drop(p.id, en.transform.position, DropPockets) : null;
            BurnHalf(FuelLoss);
            p.spilled = d == null ? 0 : d.ore.Count;
            Sledge.Unhook(p.id); // W2 F4: a fall drops the harness; the sledge stays where it was
            p.warm = -1f; // full again on waking
            return WakeS;
        }
        // HARD-1: the home fire loses `share` of the fuel it has left (whole coals out of the store, the rest off the burning one)
        public static void BurnHalf(float share)
        {
            var h = HomeHeat.I;
            if (h == null || share <= 0f) return;
            float burn = h.StoveBurnS, left = h.Coal * burn + Mathf.Max(0f, h.burnLeft), keep = left * (1f - share);
            int coal = h.burnLeft > 0f ? Mathf.Max(0, Mathf.CeilToInt(keep / burn - 1e-4f) - 1) : Mathf.FloorToInt(keep / burn + 1e-4f);
            while (h.Coal > coal) h.TakeAt(h.Coal - 1);
            if (h.burnLeft > 0f) h.burnLeft = Mathf.Max(0.01f, keep - coal * burn);
            Stove.SyncHeat(h.PointName);
            Telemetry.Log("death_fuel_loss", "left_s", Mathf.Round(left), "keep_s", Mathf.Round(keep));
        }
        // the sim puts you at the bunk as you wake (the view only follows): you never wake on top of the sack you left
        public static void Wake(PlayerState p)
        {
            var en = Cmds.Who(p.id); if (!en) return;
            if (Start1.On) { var w = Start1.WakeAt(en.transform.position); p.wakeAt = w; en.transform.position = w; return; } // START-1b: the nearest lit fire, else a new dying fire at home (no free stove, no wake coal)
            p.wakeAt = null;
            en.transform.position = Engineer.WakePos;
            // THU-PACK (Lead): a plain start's death loop, softened not removed: wake with the fire out = a few coal in hand
            int n = Ring1.Plain ? Knobs.GetI("ring1_wake_coal", 2) : 0; var h = HomeHeat.I;
            // THU-PACK-b (Lead): on a plain start a death always gives back a STANDING fire, cold and empty. Alive, a broken fire is
            // still rebuilt with scrap; death is the one free way back (it already cost the pockets and half the fuel).
            if (Ring1.Plain && (h == null || !h.Alive))
            {
                var ru = Ruin.At(HomeHeat.Tile); if (ru && ru.stove == HomeHeat.PointNameC) ru.Clear();
                if (Grid.Free(HomeHeat.Tile)) { h = HomeHeat.Make(HomeHeat.Tile); h.SetFuelS(0f); Telemetry.Log("ring1_wake_fire"); }
            }
            if (n > 0 && (h == null || !h.Lit)) { for (int i = 0; i < n; i++) en.Add(OreType.Coal); Telemetry.Log("ring1_wake_coal", "n", n); }
        }
    }
}
