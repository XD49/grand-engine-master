using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // ENEMY-GROUND-1 office (29 Dec): the machines' own new rows of the balance sheet, read from the same file the crash world reads
    // (StreamingAssets/Balance/numbers.csv, or -sheetFile), in the same form (name,value,unit,lowest,highest; 5 cells a row).
    // Why here: the sheet's table lives in CrashWatch/CrashWatchSheet.cs, which is crash code (not ours to touch). A row that table does
    // not know is only warned of there ("a name the game does not know"), never refused, so these rows ride in the same file.
    // Only in the crash world (its sheet is live). A row missing, unreadable or out of its range is said and left as the code has it.
    // Every row starts at the value that gives the behaviour from before: switches 0 (off), charger shares 0.
    public static class SwarmSheetRows
    {
        static readonly string[] rigRows = { "enemy.slope_every_frame", "enemy.slope_stretch", "enemy.trail_reread_s", "enemy.water_closes" };
        static readonly string[] chargerRows = { "enemy.charger_snow_share", "enemy.charger_slope_share" };
        static Dictionary<string, float> rows; static string said;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { rows = null; said = null; }

        // the crash world's sheet is up (read by name: Swarm may not reference CrashWatch)
        public static bool CrashOn
        {
            get
            {
                var t = Type.GetType("GE.Survival.CrashWatch.CrashWatchSheet, GE.Survival.CrashWatch"); var p = t?.GetProperty("I", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                return p != null && p.GetValue(null) is UnityEngine.Object o && o;
            }
        }

        public static void Apply(SwarmRig r)
        {
            if (!r || !Read()) return; var s = r.settings;
            if (Get("enemy.slope_every_frame", out float v)) s.slopeEveryFrame = v >= 0.5f;
            if (Get("enemy.slope_stretch", out v)) s.slopeStretch = v >= 0.5f;
            if (Get("enemy.trail_reread_s", out v)) s.trailRereadS = v;
            if (Get("enemy.water_closes", out v)) s.waterCloses = v >= 0.5f;
            Debug.Log($"SWARM SHEET rows (ENEMY-GROUND-1 office): slope every frame {(s.slopeEveryFrame ? "ON" : "off")}, slope stretch {(s.slopeStretch ? "ON" : "off")}, trail re-read {(s.trailRereadS > 0f ? $"every {s.trailRereadS:0.#} s" : "off")}, water closed {(s.waterCloses ? "ON" : "off")}");
        }
        public static void Apply(SwarmBreaker b)
        {
            if (!b || !Read()) return; var s = b.settings;
            if (Get("enemy.charger_snow_share", out float v)) s.snowShare = v;
            if (Get("enemy.charger_slope_share", out v)) s.slopeShare = v;
            Debug.Log($"SWARM SHEET rows (ENEMY-GROUND-1 office): charger snow share {s.snowShare:0.##}, slope share {s.slopeShare:0.##}");
        }

        static bool Get(string n, out float v) => rows.TryGetValue(n, out v);
        static bool Read()
        {
            if (rows != null) return rows.Count > 0; rows = new Dictionary<string, float>();
            if (!CrashOn) return false;
            string from = Arg("-sheetFile") ?? Path.Combine(Application.streamingAssetsPath, "Balance/numbers.csv"); var faults = new List<string>();
            try
            {
                var want = new HashSet<string>(rigRows); want.UnionWith(chargerRows);
                foreach (var line in File.ReadAllText(from).Replace("\r", "").Split('\n'))
                {
                    var c = line.Split(','); if (c.Length == 0 || !want.Contains(c[0].Trim())) continue; string n = c[0].Trim();
                    if (c.Length != 5) { faults.Add($"{n} has {c.Length} cells, not 5"); continue; }
                    if (!Num(c[1], out float v) || !Num(c[3], out float lo) || !Num(c[4], out float hi)) { faults.Add($"{n} is not a number"); continue; }
                    if (v < lo || v > hi) { faults.Add($"{n} {v} is outside {lo} to {hi}"); continue; }
                    rows[n] = v;
                }
                foreach (var n in want) if (!rows.ContainsKey(n) && !faults.Exists(f => f.StartsWith(n))) faults.Add($"{n} is not in the file");
            }
            catch (Exception e) { faults.Add(e.Message); }
            if (faults.Count > 0 && said != from) { said = from; Debug.LogWarning($"SWARM SHEET (ENEMY-GROUND-1 office): {Path.GetFileName(from)}: {string.Join("; ", faults)}. Those rows keep the code's own values (the behaviour from before)"); }
            return rows.Count > 0;
        }
        static bool Num(string s, out float v) => float.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v);
        static string Arg(string name) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
    }
}
