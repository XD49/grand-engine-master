using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R2: the player's warmth meter (mechanics sheet: Subnautica's oxygen). Behind ring1_on. Plain sim data in
    // PlayerState (warm), ticked by Players.Tick on the fixed step.
    //   In the open the meter runs down one second a second: ring1_warm_s (90) full, ring1_warm_heater_s (150) while a heater II is
    //   carried. Near any heat in the ONE shared field (Heat.WarmAt; build rule 1: never ask what the source is) it refills from
    //   empty in ring1_warm_refill_s (10). Warnings at ring1_warm_warn1_s (30) and ring1_warm_warn2_s (10) left.
    //   Empty: health drains, full to nothing in ring1_cold_dead_s (20), no regen. Down: the sack stays where you fell (Sack.Drop),
    //   the pockets stay with you, and you wake at the bunk after ring1_wake_s with a full meter.
    public static class WarmthMeter
    {
        public static bool On => Ring1.On;
        public static float FullS => Mathf.Max(1f, Knobs.Get("ring1_warm_s", 90f));
        public static float HeaterS => Mathf.Max(1f, Knobs.Get("ring1_warm_heater_s", 150f));
        public static float RefillS => Mathf.Max(0.1f, Knobs.Get("ring1_warm_refill_s", 10f));
        public static float DeadS => Mathf.Max(0.1f, Knobs.Get("ring1_cold_dead_s", 20f));
        public static float WakeS => Mathf.Max(0.1f, Knobs.Get("ring1_wake_s", 5f));
        public static float Warn1 => Knobs.Get("ring1_warm_warn1_s", 30f);
        public static float Warn2 => Knobs.Get("ring1_warm_warn2_s", 10f);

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
            if (warm) p.warm = Mathf.Min(max, p.warm + max / RefillS * dt);
            else p.warm = Mathf.Max(0f, Mathf.Min(p.warm, max) - dt);
            if (!warm) { Cross(p, was, Warn1); Cross(p, was, Warn2); }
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
            var d = en ? Sack.Drop(p.id, en.transform.position) : null;
            p.spilled = d == null ? 0 : d.ore.Count;
            Sledge.Unhook(p.id); // W2 F4: a fall drops the harness; the sledge stays where it was
            p.warm = -1f; // full again on waking
            return WakeS;
        }
        // the sim puts you at the bunk as you wake (the view only follows): you never wake on top of the sack you left
        public static void Wake(PlayerState p) { var en = Cmds.Who(p.id); if (en) en.transform.position = Engineer.WakePos; }
    }
}
