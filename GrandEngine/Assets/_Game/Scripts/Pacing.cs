using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace GrandEngine
{
    // Pacing lives in data, not code: Resources/Data/techs.csv, knobs.csv and tiers.csv (exported from the pacing sheet).
    // techs.csv sets each tech's name, place, prerequisites, parts, embers and time; what a tech DOES stays in code, by id.
    // knobs.csv holds the global multipliers. tiers.csv says when each tier counts as reached, and its target minute.
    public static class Pacing
    {
        public static float ResearchCost = 1f, ResearchTime = 1f, Quota = 1f, Threat = 1f, Richness = 1f;

        public class Tier { public int index; public string name, when; public float target; public float reachedAt = -1f; }
        public static readonly List<Tier> Tiers = new List<Tier>();
        public static float T; // game time this world, scaled
        static bool knobsLoaded;

        // ---------------- loading ----------------
        internal static List<string[]> Read(string name) // C1-5: Unlocks reads recipes.csv through it
        {
            var ta = Resources.Load<TextAsset>("Data/" + name);
            if (ta == null) { Debug.LogWarning($"Pacing: Data/{name}.csv not found, using built-in values"); return null; }
            var rows = Csv(ta.text);
            if (rows.Count > 0) rows.RemoveAt(0); // header
            return rows;
        }

        public static void LoadKnobs()
        {
            if (knobsLoaded) return; knobsLoaded = true;
            var rows = Read("knobs"); if (rows == null) return;
            foreach (var r in rows)
            {
                if (r.Length < 2 || !float.TryParse(r[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) continue;
                switch (r[0].Trim())
                {
                    case "research_cost": ResearchCost = v; break;
                    case "research_time": ResearchTime = v; break;
                    case "quota": Quota = v; break;
                    case "threat": Threat = v; break;
                    case "richness": Richness = v; break;
                }
            }
        }

        // Builds the live tree: only techs listed in the sheet exist, in the sheet's order, with the sheet's numbers.
        public static Tech.Node[] LoadTechs(Tech.Node[] builtin)
        {
            LoadKnobs();
            var rows = Read("techs"); if (rows == null) return builtin;
            var byId = new Dictionary<string, Tech.Node>();
            foreach (var n in builtin) byId[n.id] = n;
            var list = new List<Tech.Node>();
            foreach (var r in rows)
            {
                if (r.Length < 9 || string.IsNullOrWhiteSpace(r[0])) continue;
                if (r.Length > 10 && r[10].Trim() == "1") continue; // the "off" column: parked (the row stays in the sheet)
                var id = r[0].Trim();
                if (!byId.TryGetValue(id, out var n)) { Debug.LogWarning($"Pacing: tech '{id}' has no effect in code yet, skipped"); continue; }
                n.name = r[1];
                n.col = Int(r[2], n.col); n.row = Int(r[3], n.row);
                n.req = r[4].Split(new[] { ' ', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
                n.parts = Parts(r[5], id);
                n.embers = Int(r[6], 0);
                n.time = Flt(r[7], 30f);
                n.desc = r[8];
                list.Add(n);
            }
            // drop prerequisites that point at techs not in the sheet
            var ids = new HashSet<string>(); foreach (var n in list) ids.Add(n.id);
            foreach (var n in list)
            {
                var keep = new List<string>();
                foreach (var q in n.req) if (ids.Contains(q)) keep.Add(q); else Debug.LogWarning($"Pacing: '{n.id}' needs unknown tech '{q}', ignored");
                n.req = keep.ToArray();
            }
            return list.ToArray();
        }

        static OreType[] Parts(string s, string id)
        {
            var outp = new List<OreType>();
            foreach (var tok in s.Split(new[] { ' ', ';', '+' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                var bits = tok.Split('*');
                if (!System.Enum.TryParse(bits[0], true, out OreType t)) { Debug.LogWarning($"Pacing: '{id}' has unknown part '{bits[0]}'"); continue; }
                int k = bits.Length > 1 ? Int(bits[1], 1) : 1;
                k = Mathf.Max(1, Mathf.RoundToInt(k * ResearchCost));
                for (int i = 0; i < k; i++) outp.Add(t);
            }
            return outp.ToArray();
        }

        // ---------------- tiers and the pace line ----------------
        public static void Begin()
        {
            knobsLoaded = false; LoadKnobs(); Knobs.Reload(); Tech.ReloadNodes(); // re-read the sheet every new world (Play mode may keep statics)
            T = 0; Tiers.Clear();
            var rows = Read("tiers"); if (rows == null) return;
            foreach (var r in rows)
            {
                if (r.Length < 4) continue;
                Tiers.Add(new Tier { index = Int(r[0], Tiers.Count), name = r[1], target = Flt(r[2], 0), when = r[3].Trim() });
            }
            Check();
        }

        public static void Tick(float dt) { T += dt; Check(); }
        public static bool Tier0 => Tiers.Count < 2 || Tiers[1].reachedAt < 0; // Hands: before tier 1 Automation

        static void Check()
        {
            // Tiers are a ladder: a tier counts only once the one before it is reached.
            // (Before, winning breaches opened sides 2 and 3 and "reached" tiers 2-3 ahead of tier 1 Automation.)
            foreach (var t in Tiers)
            {
                if (t.reachedAt >= 0) continue;
                if (!Reached(t.when)) break;
                t.reachedAt = T;
                Telemetry.Log("tier", "index", t.index, "name", t.name, "minute", T / 60f, "target", t.target);
            }
        }

        static bool Reached(string w)
        {
            if (w == "start") return true;
            int c = w.IndexOf(':'); if (c < 0) return false;
            string k = w.Substring(0, c), v = w.Substring(c + 1);
            switch (k)
            {
                case "tech": return Tech.Done.Contains(v);
                case "sides": return Fight.OpenCount >= Int(v, 99);
                case "stage": return Shift.I != null && Shift.I.index >= Int(v, 99); // stage N cleared
            }
            return false;
        }

        static string Clock(float min) { int m = Mathf.FloorToInt(min); return $"{m / 60}:{m % 60:00}"; }

        // "PACE: tier 1 Automation at 0:12 (target 0:30, -18m) | tier 2 ... not reached (target 1:45)"
        public static string PaceLine()
        {
            var sb = new StringBuilder("PACE (knobs cost x" + ResearchCost.ToString("0.##", CultureInfo.InvariantCulture) + " time x" + ResearchTime.ToString("0.##", CultureInfo.InvariantCulture) + " quota x" + Quota.ToString("0.##", CultureInfo.InvariantCulture) + " threat x" + Threat.ToString("0.##", CultureInfo.InvariantCulture) + " rich x" + Richness.ToString("0.##", CultureInfo.InvariantCulture) + "):");
            foreach (var t in Tiers)
            {
                if (t.index == 0 && t.when == "start") continue;
                sb.Append($"  tier {t.index} {t.name} ");
                if (t.reachedAt >= 0) { float m = t.reachedAt / 60f; int d = Mathf.RoundToInt(m - t.target); sb.Append($"at {Clock(m)} (target {Clock(t.target)}, {(d >= 0 ? "+" : "")}{d}m)"); }
                else sb.Append($"not reached (target {Clock(t.target)})");
                sb.Append(" |");
            }
            return sb.ToString().TrimEnd('|', ' ');
        }

        // ---------------- helpers ----------------
        static int Int(string s, int d) => int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : d;
        static float Flt(string s, float d) => float.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : d;

        // A small CSV reader: commas, quoted fields with "" escapes and line breaks.
        public static List<string[]> Csv(string text)
        {
            var rows = new List<string[]>(); var row = new List<string>(); var f = new StringBuilder(); bool q = false;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (q)
                {
                    if (ch == '"') { if (i + 1 < text.Length && text[i + 1] == '"') { f.Append('"'); i++; } else q = false; }
                    else f.Append(ch);
                    continue;
                }
                if (ch == '"') q = true;
                else if (ch == ',') { row.Add(f.ToString()); f.Clear(); }
                else if (ch == '\r') { }
                else if (ch == '\n') { row.Add(f.ToString()); f.Clear(); if (row.Count > 1 || row[0].Length > 0) rows.Add(row.ToArray()); row = new List<string>(); }
                else f.Append(ch);
            }
            row.Add(f.ToString()); if (row.Count > 1 || row[0].Length > 0) rows.Add(row.ToArray());
            return rows;
        }
    }
}
