using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 C1-5: what you may build and craft. Every hand recipe is a row of Resources/Data/recipes.csv with the unlock that
    // opens it: "start" (open from the start), one of the three free unlocks (Factorio's trigger technologies), or a technology id
    // (techs.csv, opened when that research is done). Nothing outside the file can be built or crafted.
    // The free unlocks count on events (a bar made by a smelter, a building placed): no scans, nothing per step.
    public static class Unlocks
    {
        public class Free { public string id, name, gives, what; public int need; public System.Func<int> have; }
        public static int CopperBarsMade, IronBarsMade, LabsBuilt;
        static readonly HashSet<string> open = new HashSet<string>();
        public static readonly Free[] Frees =
        {
            new Free { id = "finework", name = "Fine work", gives = "copper wire, control plate, arm, Lab", what = "make {0} copper bars", need = 10, have = () => CopperBarsMade },
            new Free { id = "heatpower", name = "Heat power", gives = "Tap, Ground Shaft", what = "make {0} iron bars", need = 50, have = () => IronBarsMade },
            new Free { id = "studypack", name = "First study pack", gives = "the study pack; T: research", what = "build {0} Lab", need = 1, have = () => LabsBuilt },
        };
        // the loud line: (what opened, what it gives)
        public static System.Action<string, string> Opened;

        public static bool Has(string unlock) => unlock == "ring1" ? Ring1.On : unlock == "start" || open.Contains(unlock) || Tech.Done.Contains(unlock);
        public static bool HasFree(string id) => open.Contains(id);

        // the smelter's output slot got a bar (Smelter.Tick: bars MADE, not picked up)
        public static void BarMade(OreType t)
        {
            if (t == OreType.CopperBar) { CopperBarsMade++; Check(0); }
            else if (t == OreType.IronBar) { IronBarsMade++; Check(1); }
        }
        public static void Built(BKind k) { if (k == BKind.Lab) { LabsBuilt++; Check(2); } }

        static void Check(int i)
        {
            var f = Frees[i];
            if (open.Contains(f.id) || f.have() < f.need) return;
            open.Add(f.id);
            Refresh();
            Telemetry.Log("unlock", "id", f.id);
            Opened?.Invoke(f.name.ToUpper() + " OPENED", f.gives);
        }

        // Tech.Unlocked (the build menu, quick bar, builder) follows the recipe rows. Also after a research is done.
        public static void Refresh()
        {
            foreach (var r in Craft.Builds) if (Has(r.unlock)) Tech.Unlocked[(int)r.kind] = true;
        }

        public static List<string> OpenList() => new List<string>(open); // SAVE-1
        public static void OpenAll(IEnumerable<string> ids) { foreach (var s in ids) open.Add(s); Refresh(); }
        public static void Reset()
        {
            CopperBarsMade = IronBarsMade = LabsBuilt = 0; open.Clear();
            for (int i = 0; i < Tech.Unlocked.Length; i++) Tech.Unlocked[i] = false;
            Refresh();
        }

        // why a recipe is locked, in the player's words
        public static string Why(string unlock)
        {
            foreach (var f in Frees)
                if (f.id == unlock) return $"Locked: {string.Format(f.what, f.need)} ({Mathf.Min(f.have(), f.need)}/{f.need})";
            foreach (var n in Tech.Nodes) if (n.id == unlock) return $"Locked: research \"{n.name}\" (T)";
            return "Locked";
        }

        // ---------------- recipes.csv ----------------
        public static Craft.Recipe[] Load(bool buildings)
        {
            var list = new List<Craft.Recipe>();
            var rows = Pacing.Read("recipes"); if (rows == null) return list.ToArray();
            foreach (var r in rows)
            {
                if (r.Length < 7 || string.IsNullOrWhiteSpace(r[0])) continue;
                string id = r[0].Trim(), outp = r[1].Trim(), unlock = r[6].Trim();
                bool isB = System.Enum.TryParse(outp, out BKind k);
                OreType item = default;
                if (!isB && !System.Enum.TryParse(outp, out item)) { Debug.LogWarning($"recipes.csv: '{id}' makes unknown '{outp}'"); continue; }
                if (isB != buildings) continue;
                var rec = new Craft.Recipe
                {
                    id = id, name = isB ? GameState.BNames[(int)k] : Ore.Name(item), building = isB, kind = k, item = item,
                    amount = Mathf.Max(1, Num(r[2], 1)), time = Flt(r[3], 0.5f), ins = Items(r[4], id), unlock = unlock,
                };
                var eats = Kinds(r[5], id); if (eats.Length > 0) rec.bins = eats;
                rec.on = () => Has(rec.unlock) && Ring1Make.Shows(rec); // R12: under ring 1 a recipe shows once a material was held
                list.Add(rec);
            }
            return list.ToArray();
        }
        static int Num(string s, int d) => int.TryParse(s.Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d;
        static float Flt(string s, float d) => float.TryParse(s.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d;
        static OreType[] Items(string s, string id)
        {
            var o = new List<OreType>();
            foreach (var tok in s.Split(new[] { ' ', ';' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                var b = tok.Split('*');
                if (!System.Enum.TryParse(b[0], out OreType t)) { Debug.LogWarning($"recipes.csv: '{id}' has unknown item '{b[0]}'"); continue; }
                for (int i = 0, n = b.Length > 1 ? Num(b[1], 1) : 1; i < n; i++) o.Add(t);
            }
            return o.ToArray();
        }
        static BKind[] Kinds(string s, string id)
        {
            var o = new List<BKind>();
            foreach (var tok in s.Split(new[] { ' ', ';' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                var b = tok.Split('*');
                if (!System.Enum.TryParse(b[0], out BKind k)) { Debug.LogWarning($"recipes.csv: '{id}' eats unknown building '{b[0]}'"); continue; }
                for (int i = 0, n = b.Length > 1 ? Num(b[1], 1) : 1; i < n; i++) o.Add(k);
            }
            return o.ToArray();
        }
    }
}
