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
    public static class WeatherSleep
    {
        public enum Woke { None, Dawn, Raid, Warning, FireOut }
        public static Woke LastWoke; public static float LastSlept; // tests / telemetry / the fade's text later
        public static System.Action<Woke, float> Slept; // the view (Coder 1's fade) may listen: why you woke and how long you slept

        public static bool On => Weather.On && Knobs.Get("ring1_sleep_night", 0f) > 0.5f;
        // night, or the evening turn (the day is ending); not the dawn turn (it is morning already)
        public static bool NightNow => Weather.T >= 0f && Weather.Light < 1f && !InDawn;
        static bool InDawn => Weather.T >= Weather.CycleS - Weather.TurnS;
        public static float ToDawn => Mathf.Max(0f, Weather.CycleS - Weather.TurnS - Weather.T);

        // Call when a sleep at the bunk takes (before the save, so the save holds the morning). Returns why you woke.
        public static Woke Sleep()
        {
            LastWoke = Woke.None; LastSlept = 0f;
            if (!On || !NightNow) return Woke.None;
            float w = ToDawn; var why = Woke.Dawn;
            float r = ToRaidCall(); if (r < w) { w = r; why = Woke.Raid; }
            float s = ToWarning(); if (s < w) { w = s; why = Woke.Warning; }
            float f = ToHomeOut(); if (f < w) { w = f; why = Woke.FireOut; }
            w = Mathf.Max(0f, w);
            Pass(w, why);
            LastWoke = why; LastSlept = w;
            Telemetry.Log("wx_sleep", "slept_s", Mathf.Round(w), "woke", why.ToString(), "t", Mathf.Round(Weather.T));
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

        static void Pass(float w, Woke why)
        {
            if (w <= 0f) return;
            // the stoves burn through the night, one second at a time through their own Tick (coal taken, out = burnt out)
            const float step = 1f;
            foreach (var b in Grid.all.ToArray())
                if (b is Stove st) for (float left = w; left > 1e-4f; left -= step) st.Tick(Mathf.Min(step, left));
            if (why == Woke.FireOut && HomeHeat.I != null && HomeHeat.I.burnLeft > 0f && HomeHeat.I.Coal == 0)
                HomeHeat.I.Tick(HomeHeat.I.burnLeft / Mathf.Max(0.01f, Weather.FuelMult) + 0.01f); // the last sliver: it is out as you wake
            // the raid clocks (stopping at a call: the next Ring1Visits tick sounds it), the play clock
            foreach (var s in Ring1Visits.Sites) s.t += w;
            Ring1Visits.PlayT += w;
            // the storm clock: a storm on runs down; a warning lands just inside its window, so the world shows it at once
            if (Storm.On) { if (w >= Storm.Left) { Storm.Left = 0f; Storm.ToNext = -1f; } else Storm.Left -= w; }
            else if (Storm.ToNext >= 0f) Storm.ToNext = why == Woke.Warning ? Storm.WarnS - 0.01f : Mathf.Max(Storm.WarnS + 0.01f, Storm.ToNext - w);
            Weather.Set(Weather.T + w);
        }
    }
}
