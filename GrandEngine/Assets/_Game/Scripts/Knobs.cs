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
        public static void Set(string key, float value) { Load(); v[key] = value; Version++; }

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
