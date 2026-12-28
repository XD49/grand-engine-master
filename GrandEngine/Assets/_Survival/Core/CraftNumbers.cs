using System.Collections.Generic;
using System.Globalization;

namespace GE.Survival.Core
{
    // CRAFT-WEIGHT-1 (Lead 12-29): crafting's numbers, every one a stand-in until the director tunes it in play.
    // They live here so the sheet can give each row a home and the playground (which has no sheet) can read the same file itself.
    public static class CraftNumbers
    {
        static readonly Dictionary<string, float> v = new Dictionary<string, float>(); static readonly List<string> names = new List<string>();
        static void D(string n, float x) { v[n] = x; names.Add(n); }
        static CraftNumbers() { Defaults(); }
        public static void Defaults()
        {
            v.Clear(); names.Clear();
            D("craftw.reach_m", 5f);            // materials within this of the bench count
            D("craftw.axe.stick_n", 1f); D("craftw.axe.hand_rock_n", 1f);
            D("craftw.bench.log_kg", 30f); D("craftw.bench.metal_kg", 10f);
            D("craftw.saw.log_kg", 20f); D("craftw.saw.metal_kg", 5f);
            D("craftw.clothes.coat_n", 1f); D("craftw.clothes.cloth_n", 4f);
            D("craftw.ammo.powder_n", 1f); D("craftw.ammo.plate_kg", 2f); D("craftw.ammo.rounds", 45f);
            D("craftw.bench2.plank_kg", 40f);   // 50 kg of logs through the saw
            D("craftw.pickaxe.part_n", 1f); D("craftw.flashbang.core_n", 1f); D("craftw.flashbang.gives_n", 4f); D("craftw.binoculars.glass_n", 1f); D("craftw.binoculars.plate_kg", 1f);
            // rows only: the thing itself is another owner's mechanic, these are its costs on the approved list
            D("craftw.rockring.rock_kg", 12f); D("craftw.hotfood.can_n", 1f); D("craftw.sledge.log_kg", 40f); D("craftw.sledge.stick_n", 6f);
            D("craftw.shelter.log_kg", 40f); D("craftw.shelter.stick_n", 10f); D("craftw.shelter.plank_kg", 10f);
            D("craftw.sawing.batch_kg", 20f); D("craftw.sawing.share", 0.8f); D("craftw.sawing.s_per_kg", 0.5f); D("craftw.sawing.reach_m", 2f);
            D("craftw.heating.batch_kg", 10f); D("craftw.heating.share", 1f); D("craftw.heating.s_per_kg", 2f); D("craftw.heating.reach_m", 2f);
            D("craftw.hammering.batch_kg", 10f); D("craftw.hammering.share", 0.7f); D("craftw.hammering.s_per_kg", 1f);
        }
        public static IReadOnlyList<string> Names => names;
        public static float Get(string n) => v.TryGetValue(n, out var x) ? x : 0f;
        public static void Set(string n, float x) { if (v.ContainsKey(n)) v[n] = x; }
        // the same 5-cell file the sheet reads; only rows that start with craftw. and that this table knows. Returns how many it took
        public static int ReadCsv(string text, List<string> faults = null)
        {
            int took = 0;
            foreach (var raw in text.Replace("\r", "").Split('\n'))
            {
                if (!raw.StartsWith("craftw.", System.StringComparison.Ordinal)) continue; var c = raw.Split(',');
                if (c.Length != 5) { faults?.Add($"{c[0]} has {c.Length} cells, not 5"); continue; }
                string n = c[0].Trim(); if (!v.ContainsKey(n)) { faults?.Add($"{n} is not a number crafting knows"); continue; }
                if (!F(c[1], out float x) || !F(c[3], out float lo) || !F(c[4], out float hi)) { faults?.Add($"{n} has no value, lowest or highest"); continue; }
                if (x < lo || x > hi) { faults?.Add($"{n} {c[1].Trim()} is outside {c[3].Trim()} to {c[4].Trim()}"); continue; }
                v[n] = x; took++;
            }
            return took;
        }
        static bool F(string s, out float x) => float.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out x);
    }
}
