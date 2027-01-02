using System;
using System.Collections.Generic;
using UnityEngine;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Inventory
{
    /// <summary>What happens while he carries more than the limit. Slow is the director's (12-23); only it refuses to take more up, at its top</summary>
    public enum OverLimit { Nothing, NoRun, NoRunNoRest, Slow }

    // The director, 12-23: "similar to Valheim right now first, stack limit + weight limit". The one table of what a thing weighs, the
    // limit, and what being over it does. Systems replaces the numbers in the asset (Inventory/Resources/CarrySettings.asset), no code;
    // the menu 'GE/Playground/Carry weights from Systems' table' reads them from the csv.
    // The weight is by kind: Inventory.cs stays as it is and knows nothing of it.
    [CreateAssetMenu(menuName = "GE/Survival/Carry settings")]
    public sealed class CarrySettings : ScriptableObject
    {
        [Serializable]
        public sealed class Row
        {
            public string id;
            public float kg;
            [Tooltip("One place holds this many (0: what the game's own numbers say)")] public int stack;
            public Row(string id, float kg, int stack)
            {
                this.id = id;
                this.kg = kg;
                this.stack = stack;
            }
        }
        [Tooltip("Places in the pack, the bar's ten not counted")] public int packPlaces = 30;
        [Tooltip("He carries this much before the rule below begins, kg")] public float limitKg = 500f;
        [Tooltip("Over the limit. Slow (the director, 12-23): a slow walk, no run, no jump, no dodge, no stamina back, climbing costs more; the numbers below. NoRunNoRest: only no run and no stamina back (Valheim)")]
        public OverLimit over = OverLimit.Slow;
        [Tooltip("Slow only: his speed over the limit, times")] [Range(0.2f, 1f)] public float slowTimes = 0.6f;
        [Tooltip("Slow only: what climbing costs over the limit, times")] [Range(1f, 4f)] public float climbTimes = 2f;
        [Tooltip("Slow only: nothing more goes in over this, kg")] public float topKg = 600f;
        [Tooltip("F held: off, all of the nearest thing's kind; on, everything in reach, the small things first, the kinds below last (Systems' proposal)")]
        public bool holdTakesAll;
        [Tooltip("F held takes these last, in this order, whatever they weigh")] public List<string> takeLast = new List<string> { "metal", "stone" };
        [Tooltip("A kind that is not in the table, kg")] public float otherKg = 1f;
        [Tooltip("One of each kind. Systems' first table (reports/systems/sys-carry-1/weights.csv), not play-tested")]
        public List<Row> weights = new List<Row>();

        // REWORK-1 1c (home 12-29): the rows come from the thing table (StreamingAssets/Tables/things.csv, Items/ItemsTables.cs), loaded as
        // Play starts. The asset's weights are only the fallback when that table has no rows (refused with no last good copy, or outside
        // Play): new things go in things.csv, not here. The table-wide numbers (otherKg, packPlaces, the limit) stay in this asset.
        Row Of(string id)
        {
            var t = Things(); if (t == null) return weights.Find(r => r.id == id);
            var tr = t[id]; if (tr == null || tr.Text("today") != "carry") return null; // a "fallback" row: the fallbacks give it, as today
            if (!fromTable.TryGetValue(id, out var row) || row.kg != tr.Number("kg") || row.stack != tr.Whole("stack")) fromTable[id] = row = new Row(id, tr.Number("kg"), tr.Whole("stack"));
            return row;
        }
        readonly Dictionary<string, Row> fromTable = new Dictionary<string, Row>();
        static GE.Survival.Core.Table Things()
        {
            if (!Application.isPlaying) return null;
            var t = GE.Survival.Core.TableReader.Get("things"); return t.Rows.Count > 0 ? t : null;
        }
        public bool Knows(string id) => Of(id) != null;
        /// <summary>WOOD-SPLIT-1: with one_weight on, a thing another rule weighs (the one standard stick: what it weighs on the ground); 0 or null: not it</summary>
        public static System.Func<string, float> KgHook;
        public float KgOf(string id) => OneWeight && KgHook != null && KgHook(id) is float own && own > 0f ? own : OneWeight && (ByVolume(id, out float kg) || RealKg(id, out kg)) ? kg : Of(id)?.kg ?? otherKg;

        // ONE-WEIGHT-1 (home 12-29, switch haul.one_weight): on, a thing whose row names a material and a volume weighs volume x the
        // material's density (Tables/materials.csv), counted, never typed: the litres are the drawn thing's, measured. A row with no volume
        // (no model to measure) keeps its typed kg. A "fallback" row with a volume counts too (twig: kindling goes into the pack under that
        // name). Off: the typed kg as before. Stacks, the limit and the top are not touched.
        public static bool OneWeight;
        public static bool ByVolume(string id, out float kg)
        {
            kg = 0f; var t = Things(); var tr = t?[id];
            if (tr == null || !tr.Has("material") || !tr.Has("volume_l")) return false;
            var m = GE.Survival.Core.TableReader.Get("materials")[tr.Text("material")];
            if (m == null || !m.Has("density")) return false;
            kg = tr.Number("volume_l") / 1000f * m.Number("density"); return true;
        }
        // ONE-WEIGHT-1 ruling 2 (home 12-29): a thing with no measured piece weighs its real_kg column (the usual weight of the real thing),
        // only with the switch on; the play weight (kg) stays beside it. A row with neither keeps its typed kg.
        public static bool RealKg(string id, out float kg)
        {
            kg = 0f; var tr = Things()?[id];
            if (tr == null || !tr.Has("real_kg")) return false;
            kg = tr.Number("real_kg"); return true;
        }
        /// <summary>How many of a kind one place holds; 0: the table does not say</summary>
        public int StackOf(string id) => Of(id)?.stack ?? 0;
        public float Weigh(Inv inv)
        {
            float kg = 0f;
            foreach (var s in inv.Slots)
                if (!s.Empty) kg += s.Count * KgOf(s.Id);
            return kg;
        }
    }
}
