using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Items
{
    // ITEMS-1 step 4: what the player carries off the ground. Kindling sources (reeds, twigs, bark, grass) become one counted item
    // "kindling"; pack things (cobble, boughs, and the flake of step 6) are counted by their own id. Physical things (the log jam,
    // trunks) and fixed ones are never taken here. Counts per take are the row's `count` (a placeholder: amounts are the director's).
    public sealed class ItemsPack
    {
        public const string Kindling = "kindling", Flake = "flake";
        readonly Dictionary<string, int> n = new Dictionary<string, int>();
        public IReadOnlyDictionary<string, int> All => n;
        public int Count(string id) => n.TryGetValue(id, out var c) ? c : 0;
        // the pack line a row's thing goes into (null: not taken into the pack)
        public static string Into(ItemRule row) => row == null ? null : row.carry == Carry.Kindling ? Kindling : row.carry == Carry.Pack ? row.id : null;
        public bool Add(ItemRule row) { var k = Into(row); if (k == null) return false; Add(k, Mathf.Max(1, row.count)); return true; }
        public void Add(string id, int c) { if (c > 0) n[id] = Count(id) + c; }
        public bool Use(string id, int c = 1) { int h = Count(id); if (h < c) return false; if (h == c) n.Remove(id); else n[id] = h - c; return true; }
        public void Clear() => n.Clear();
        public override string ToString() { var sb = new System.Text.StringBuilder(); foreach (var kv in n) sb.Append(sb.Length > 0 ? ", " : "").Append(kv.Key).Append(' ').Append(kv.Value); return sb.Length > 0 ? sb.ToString() : "empty"; }
    }
}
