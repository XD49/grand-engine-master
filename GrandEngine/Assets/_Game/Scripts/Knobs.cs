using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace GrandEngine
{
    // Build A: every loop number in one tunable place, Resources/Data/knobs.csv (knob,value,what it does).
    // Code passes its own default, so a missing row never breaks the game; the sheet wins when the row is there.
    // Re-read at the start of every world (Pacing.Begin).
    public static class Knobs
    {
        static Dictionary<string, float> v;

        public static float Get(string key, float def)
        {
            Load();
            return v.TryGetValue(key, out var x) ? x : def;
        }
        public static int GetI(string key, int def) => Mathf.RoundToInt(Get(key, def));

        public static int Version; // M1 v2 C1-2: bumps on every Reload / Set, so hot code caches its knobs and re-reads only then
        public static void Reload() { v = null; Version++; }

        // For tests and the bot: change a knob for this session (lost on the next Reload).
        public static void Set(string key, float value) { Load(); v[key] = value; if (key == FireOnlyKey && value >= 0.5f) FireOnlyApply(); Version++; }

        // ZERO-1 (Lead/director 12-10): ONE line for the stripped "fire only" build. ring1_fire_only 1 sets the start-zero look/weather/gather set on
        // and the base / fight extras off, so PLAY-NOW needs only this knob. What has no knob of its own is gated in code by Ring1FireOnly.On.
        public const string FireOnlyKey = "ring1_fire_only";
        public static readonly (string k, float v)[] FireOnlySet = {
            ("ring1_start_zero", 1), ("ring1_gather_on", 1), ("ring1_campfire_on", 1), ("ring1_weather_on", 1), ("ring1_sleep_night", 1),
            ("ring1_look_v2", 1), ("ring1_hud_lean", 1), ("ring1_art_props", 1), ("ring1_look_wash", 1), ("ring1_fire_shrink", 1), ("ring1_zero_far_on", 1),
            ("ring1_turret_on", 0), ("ring1_sled_window", 0), ("ring1_sleep_factory", 0), ("ring1_gather_coal_n", 0),
            ("ring1_gather_crate_min", 0), ("ring1_zero_coal_n", 0), ("ring1_gather_crate_max", 0) }; // no crates: the dark box behind the fire was a supply crate (SET-1)
        // ZERO-1 polish 2, trip length: the warmth meter (ring1_warm_s, full) drains at ring1_warm_drain_k x the weather's cold. Under fire-only
        // the zero knobs take those places, so a full meter lasts warm_s / drain_k (day), / x night_cold (night), / x 2 (blizzard).
        static void FireOnlyApply()
        {
            foreach (var (k, x) in FireOnlySet) v[k] = x;
            v["ring1_warm_drain_k"] = v.TryGetValue("ring1_zero_drain_k", out var d) ? d : 1.2f;
            v["ring1_wx_night_cold"] = v.TryGetValue("ring1_zero_night_cold", out var n) ? n : 1.6f;
        }

        static void Load()
        {
            if (v != null) return;
            v = new Dictionary<string, float>();
            var ta = Resources.Load<TextAsset>("Data/knobs");
            if (ta == null) return;
            var rows = Pacing.Csv(ta.text);
            for (int i = 1; i < rows.Count; i++)
            {
                var r = rows[i];
                if (r.Length < 2) continue;
                if (float.TryParse(r[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)) v[r[0].Trim()] = x;
            }
            if (v.TryGetValue(FireOnlyKey, out var fo) && fo >= 0.5f) FireOnlyApply(); // ZERO-1
        }
    }

    // M1 v2 C1-3: one knob for code that runs every step. It looks the sheet up once, then again only after a Knobs.Reload or
    // Knobs.Set (Knobs.Version), so a building's tick costs no string hashing. Make it once: static readonly KnobF x = new KnobF(..).
    public sealed class KnobF
    {
        readonly string key; readonly float def; int seen = -1; float val;
        public KnobF(string key, float def) { this.key = key; this.def = def; }
        public float V { get { if (seen != Knobs.Version) { seen = Knobs.Version; val = Knobs.Get(key, def); } return val; } }
        public int I => Mathf.RoundToInt(V);
    }
}
