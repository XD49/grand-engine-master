using UnityEngine;

namespace GrandEngine
{
    // PLAY-2 item 4 (director 12-09: "our walking speed is too fast, it ruins the mood. Walk slow, run uses stamina, and enemies
    // walk slower"). Behind ring1_pace_v2 (1). Ring 1 only.
    //   Walk = ring1_walk_speed x ring1_pace_walk_mult (4.5 x 0.6 = 2.7 m/s); hold Shift to run at ring1_walk_speed x
    //   ring1_pace_run_mult (x1 = 4.5, the walk he played at today). Aiming or shooting: no faster than the walk.
    //   Stamina ring1_stamina_max (100): running drains ring1_stamina_drain a second; ring1_stamina_delay_s after you stop running it
    //   comes back at ring1_stamina_regen a second, x ring1_stamina_cold_mult out of the warm (the warmth meter draining). At 0
    //   you cannot run until it is back to ring1_stamina_unlock. A thin bar under the warmth and health bars, only while not full.
    //   Raiders close in at ring1_enemy_speed x ring1_pace_enemy_mult (7 x 0.75 = 5.25 m/s); the strike (lunge) is unchanged.
    public static class Ring1Pace
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_pace_v2", 1) == 1;
        public static float Walk => Knobs.Get("ring1_walk_speed", 4.5f) * (On ? Knobs.Get("ring1_pace_walk_mult", 0.6f) : 1f);
        public static float Run => On ? Knobs.Get("ring1_walk_speed", 4.5f) * Knobs.Get("ring1_pace_run_mult", 1f) : Knobs.Get("ring1_run_speed", 6f);
        public static float Max => Mathf.Max(1f, Knobs.Get("ring1_stamina_max", 100f));
        public static float Drain => Knobs.Get("ring1_stamina_drain", 12f);
        public static float Regen => Knobs.Get("ring1_stamina_regen", 8f);
        public static float Delay => Knobs.Get("ring1_stamina_delay_s", 1.5f);
        public static float ColdMult => Knobs.Get("ring1_stamina_cold_mult", 0.5f);
        public static float Unlock => Knobs.Get("ring1_stamina_unlock", 25f);
        public static float EnemyMult => On ? Knobs.Get("ring1_pace_enemy_mult", 0.75f) : 1f;

        public static float Stamina = -1f; // -1 = full (a new world)
        public static bool Spent;          // hit 0: no running until Unlock
        public static bool Running;        // ran this frame
        static float sinceRun = 99f;
        public static float K => Stamina < 0f ? 1f : Mathf.Clamp01(Stamina / Max);
        public static bool Full => Stamina < 0f || Stamina >= Max - 1e-3f;
        public static void Reset() { Stamina = -1f; Spent = false; Running = false; sinceRun = 99f; }

        // the speed this frame (not aiming); wantRun = Shift held and moving; cold = out of the warm
        public static float Step(bool wantRun, bool cold, float dt)
        {
            if (Stamina < 0f) Stamina = Max;
            if (Spent && Stamina >= Unlock) Spent = false;
            Running = wantRun && !Spent && Stamina > 0f;
            if (Running)
            {
                Stamina = Mathf.Max(0f, Stamina - Drain * dt); sinceRun = 0f;
                if (Stamina <= 0f) { Spent = true; Telemetry.Log("stamina_spent"); }
            }
            else
            {
                sinceRun += dt;
                if (sinceRun >= Delay) Stamina = Mathf.Min(Max, Stamina + Regen * (cold ? ColdMult : 1f) * dt);
            }
            return Running ? Run : Walk;
        }

        // the thin bar (Sack's HUD calls it under the warmth and health bars)
        public static void Bar(Rect r)
        {
            if (!On || Full) return;
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.45f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Spent ? new Color(0.55f, 0.5f, 0.45f, 0.8f) : new Color(0.9f, 0.86f, 0.74f, 0.85f);
            GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * K, r.height - 2), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
