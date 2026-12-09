using System.Linq;
using UnityEngine;

namespace GrandEngine
{
    // WX-1 part 3 (Coder 3): sleep passes the night (director, 12:40). Behind ring1_sleep_night (ships 0) and the weather.
    // Sleeping at the bunk at night, or in the evening turn, jumps the weather clock to the dawn turn. The world does not stop
    // for it; the skipped minutes are paid:
    //   - every stove burns the coal those minutes cost (stepped through its own Tick, so it goes out the normal way);
    //   - if the HOME fire would go out inside the night, you wake at the moment it went out (cold);
    //   - a raid whose far call falls inside the night wakes you at its horn (its call is the next thing that happens);
    //   - a blizzard warning inside the night wakes you as it starts;
    //   - the raid sites' clocks, the play clock and the storm clock move on by the slept time.
    // By day (and in the dawn turn) sleep is what it was: a save (and Coder 1's heal and fade under ring1_sleep_fx).
    // Not paid (frank): belts, drills and machines do not run in the skipped time; the factory waits for morning.
    // WX-1 part 4 (ring1_sleep_factory, ships 0, needs ring1_sleep_night): the factory RUNS through the night. The factory part of
    // the sim step (the warm ring, the heat networks, every building in Grid order) is stepped for the slept seconds in fixed steps
    // of ring1_sleep_factory_step_s (a whole number of sim steps), coarsened up to ring1_sleep_factory_max_step_s when the jump
    // would take more than ring1_sleep_factory_wall_s of real time. Stoves burn inside that step (not twice). The home fire going
    // out is found by the steps themselves (an arm feeding it keeps it lit), and you wake at that step. Raiders, players, hand
    // crafting and research do not step. Waking with the home fire out: your warmth is what that many seconds without fire leave
    // (refilled while it burned), never under ring1_sleep_warm_floor of the meter.
    public static class WeatherSleep
    {
        public enum Woke { None, Dawn, Raid, Warning, FireOut }
        public static Woke LastWoke; public static float LastSlept; // tests / telemetry / the fade's text later
        public static System.Action<Woke, float> Slept; // the view (Coder 1's fade) may listen: why you woke and how long you slept

        public static bool On => Weather.On && Knobs.Get("ring1_sleep_night", 0f) > 0.5f;
        public static bool FactoryOn => On && Knobs.Get("ring1_sleep_factory", 0f) > 0.5f;
        public static int LastSteps; public static float LastStepS, LastWallS, LastColdS; // tests / telemetry: the factory jump
        // night, or the evening turn (the day is ending); not the dawn turn (it is morning already)
        public static bool NightNow => Weather.T >= 0f && Weather.Light < 1f && !InDawn;
        static bool InDawn => Weather.T >= Weather.CycleS - Weather.TurnS;
        public static float ToDawn => Mathf.Max(0f, Weather.CycleS - Weather.TurnS - Weather.T);
        // WX-2: a dawn wake waits until the light reaches wx_wake_light (ships 0 = the start of the dawn turn, as before; try 0.35):
        // the seconds into the dawn turn when Weather.Daylight (a smoothstep over the turn) reaches it. The stoves burn them too.
        public static float WakeLight => Mathf.Clamp(Knobs.Get("wx_wake_light", 0f), 0f, 0.99f);
        public static float DawnWakeS
        {
            get
            {
                float L = WakeLight; if (L <= 0f) return 0f;
                float lo = 0f, hi = 1f; // smoothstep is monotone on 0..1: halve to the light
                for (int i = 0; i < 30; i++) { float u = (lo + hi) * 0.5f; if (u * u * (3f - 2f * u) < L) lo = u; else hi = u; }
                return hi * Weather.TurnS;
            }
        }
        public static float ToWake => ToDawn + DawnWakeS;

        // Call when a sleep at the bunk takes (before the save, so the save holds the morning). Returns why you woke.
        public static Woke Sleep(int player = -1)
        {
            LastWoke = Woke.None; LastSlept = 0f; LastSteps = 0; LastStepS = 0f; LastWallS = 0f; LastColdS = 0f;
            if (!On || !NightNow) return Woke.None;
            float w = ToWake; var why = Woke.Dawn; // WX-2: at the wake light, not the first grey
            float r = ToRaidCall(); if (r < w) { w = r; why = Woke.Raid; }
            float s = ToWarning(); if (s < w) { w = s; why = Woke.Warning; }
            bool fac = FactoryOn; var home = HomeHeat.I; bool lit0 = home != null && home.Lit;
            if (!fac) { float f = ToHomeOut(); if (f < w) { w = f; why = Woke.FireOut; } }
            w = Mathf.Max(0f, w);
            float outAt = -1f; // part 4: seconds into the night the home fire went out (-1: it did not)
            if (fac) { outAt = RunFactory(w, lit0); if (outAt >= 0f) { w = outAt; why = Woke.FireOut; } }
            Pass(w, why, fac);
            LastWoke = why; LastSlept = w;
            if (fac) WakeWarm(player, home, lit0, w, why == Woke.FireOut ? w : outAt);
            Telemetry.Log("wx_sleep", "slept_s", Mathf.Round(w), "woke", why.ToString(), "t", Mathf.Round(Weather.T), "steps", LastSteps, "step_s", LastStepS, "wall_ms", Mathf.Round(LastWallS * 1000f));
            Slept?.Invoke(why, w);
            return why;
        }

        // seconds until the soonest raid's far call (0: one is already called; the horn has sounded)
        public static float ToRaidCall()
        {
            float best = float.MaxValue;
            foreach (var s in Ring1Visits.Sites)
            {
                if (s.called) return 0f;
                float iv = Ring1Visits.IntervalS(s.heat), call = iv - Ring1Visits.CallS;
                float t = call - s.t, gate = Ring1Visits.FirstS - Ring1Visits.CallS - Ring1Visits.PlayT; // W2: none before the first-visit gate
                best = Mathf.Min(best, Mathf.Max(0f, Mathf.Max(t, gate)));
            }
            return best;
        }
        // seconds until the next blizzard warning starts (0: it is already on; none if a storm is on or none is drawn yet)
        public static float ToWarning()
        {
            if (!Storm.Enabled || Storm.On || Storm.ToNext < 0f) return float.MaxValue;
            return Mathf.Max(0f, Storm.ToNext - Storm.WarnS);
        }
        // seconds until the home fire goes out at tonight's burn rate (none if it is out already: you sleep cold)
        public static float ToHomeOut()
        {
            var h = HomeHeat.I; if (h == null || !h.Lit) return float.MaxValue;
            return (h.Coal * h.StoveBurnS + h.burnLeft) / Mathf.Max(0.01f, Weather.FuelMult);
        }

        // part 4: step the factory for up to w seconds; stops early at the step the home fire goes out (if it was lit).
        // Returns the seconds into the night it went out, or -1.
        public static float RunFactory(float w, bool homeLit)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            float sd = Sim.Dt;
            int k = Mathf.Max(1, Mathf.RoundToInt(Knobs.Get("ring1_sleep_factory_step_s", 0.05f) / sd));
            int kMax = Mathf.Max(k, Mathf.RoundToInt(Knobs.Get("ring1_sleep_factory_max_step_s", 0.25f) / sd));
            float wall = Mathf.Max(0.001f, Knobs.Get("ring1_sleep_factory_wall_s", 2f));
            float t = 0f, outAt = -1f; int n = 0; var h = HomeHeat.I;
            while (w - t > 1e-4f)
            {
                // the time cap: after a few steps, if the rest at this step size would pass the wall budget, take bigger steps
                if (n >= 8 && k < kMax)
                {
                    double per = sw.Elapsed.TotalSeconds / n, rest = (w - t) / (k * sd) * per, left = wall - sw.Elapsed.TotalSeconds;
                    if (rest > left) { float need = left > 1e-3 ? (float)(rest / left) : kMax; k = Mathf.Min(kMax, Mathf.CeilToInt(k * need)); }
                }
                int kk = Mathf.Min(k, Mathf.Max(1, Mathf.CeilToInt((w - t) / sd - 1e-3f)));
                float dt = Mathf.Min(kk * sd, w - t);
                Power.SimTick(dt);
                Building.SleepOn = Knobs.Get("sim_sleep", 1f) > 0.5f;
                Sim.TickBuildings(dt, true);
                Sim.Skip(kk);
                t += dt; n++;
                if (homeLit && h != null && !h.Lit) { outAt = t; break; }
            }
            LastSteps = n; LastStepS = k * sd; LastWallS = (float)sw.Elapsed.TotalSeconds;
            return outAt;
        }

        // part 4: waking with the home fire out: the meter as `cold` seconds without fire leave it (full while it burned),
        // never under ring1_sleep_warm_floor of the meter. `outAt` = when it went out in the night (-1 = it burned all night).
        static void WakeWarm(int player, HomeHeat h, bool lit0, float slept, float outAt)
        {
            if (!WarmthMeter.On || h == null || h.Lit) return; // the fire is lit as you wake: the meter is the game's as usual
            if (player < 0) { if (!Engineer.I) return; player = Engineer.I.id; }
            var p = Players.Get(player); float max = WarmthMeter.Max(player);
            float cold = lit0 ? Mathf.Max(0f, slept - Mathf.Max(0f, outAt)) : slept;
            float from = lit0 ? max : (p.warm < 0f ? max : Mathf.Min(p.warm, max));
            float floor = max * Mathf.Clamp01(Knobs.Get("ring1_sleep_warm_floor", 0.2f));
            p.warm = Mathf.Max(floor, from - cold * Weather.ColdMult);
            LastColdS = cold;
        }

        static void Pass(float w, Woke why, bool fac = false)
        {
            if (w <= 0f) return;
            // the stoves burn through the night, one second at a time through their own Tick (coal taken, out = burnt out)
            // (part 4: with the factory on, they burnt inside its steps)
            const float step = 1f;
            if (!fac) foreach (var b in Grid.all.ToArray())
                if (b is Stove st) for (float left = w; left > 1e-4f; left -= step) st.Tick(Mathf.Min(step, left));
            if (!fac && why == Woke.FireOut && HomeHeat.I != null && HomeHeat.I.burnLeft > 0f && HomeHeat.I.Coal == 0)
                HomeHeat.I.Tick(HomeHeat.I.burnLeft / Mathf.Max(0.01f, Weather.FuelMult) + 0.01f); // the last sliver: it is out as you wake
            // the raid clocks (stopping at a call: the next Ring1Visits tick sounds it), the play clock
            foreach (var s in Ring1Visits.Sites) s.t += w;
            Ring1Visits.PlayT += w; if (Start1.LitT >= 0f) Start1.LitT += w; // START-1: the raid clock sleeps with you
            // the storm clock: a storm on runs down; a warning lands just inside its window, so the world shows it at once
            if (Storm.On) { if (w >= Storm.Left) { Storm.Left = 0f; Storm.ToNext = -1f; } else Storm.Left -= w; }
            else if (Storm.ToNext >= 0f) Storm.ToNext = why == Woke.Warning ? Storm.WarnS - 0.01f : Mathf.Max(Storm.WarnS + 0.01f, Storm.ToNext - w);
            Weather.Set(Weather.T + w);
        }
    }
}
