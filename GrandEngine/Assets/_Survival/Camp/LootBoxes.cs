using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Items;
using GE.Survival.Terrain;
using UnityEngine;

[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Camp.BoxTables))]

namespace GE.Survival.Camp
{
    // BOX-LOOT-1 (the director, 29 Dec: "we can have more box in the world giving more things"): what a box holds is data, StreamingAssets/Tables.
    //   box_items.csv: the drop table's own four columns: source, item, count (2, or 1-3), chance (against the other rows of the same source)
    //   box_pools.csv: a pool (a biome's row names the one its boxes give from), a source it gives from, how many different rows of that source (least to most)
    //   box_biomes.csv: a biome (LandBiome's word), the kind of box there (its looks), the pool it gives from, the fewest there may be however small it is, boxes a square km of dry land (least to most), the share on ledges and at cliff feet, how far
    //     from each other and from the crash, the steepest ground. A biome with no row gets no box
    //   box_kinds.csv: how far a kind's steam is made for, how near he is when it exists, what counts as a cliff beside it (this much up or down within that), how far its middle keeps from a tree's foot or a lying trunk
    // A new kind of box or a new thing in one is a row; no name of either stands in code. All numbers are stand-ins.
    static class BoxTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("box_pools").Text("pool", 40).Text("source", 60).Whole("least", 0, 20).Whole("most", 0, 20));
            TableReader.Define(new TableSpec("box_items").Text("source", 60).Text("item", 60).Text("count", 9).Number("chance", 0f, 1000f));
            TableReader.Define(new TableSpec("box_biomes").Text("box", 40).Text("pool", 40).Whole("least", 0, 1000).Number("least_km2", 0f, 50f).Number("most_km2", 0f, 50f).Number("ledge_share", 0f, 1f).Number("apart_m", 0f, 5000f).Number("crash_m", 0f, 5000f).Number("slope_deg", 1f, 45f));
            TableReader.Define(new TableSpec("box_kinds").Number("steam_m", 10f, 1000f).Number("near_m", 20f, 230f).Number("cliff_m", 1f, 200f).Number("cliff_within_m", 2f, 60f).Number("tree_m", 0f, 10f));
        }
    }

    /// <summary>One box of the world: which one (the save knows it by Id), its kind (how it looks), its pool (what its biome gives), where it is, and how its looks follow open or shut</summary>
    public sealed class LootBox
    {
        public int Id; public string Kind, Pool; public Vector3 At; public float DropM = 1.2f; public bool Open; public Action<bool> Show;
        public bool Here = true; // its ground is there and he is near: its things may lie. The world's boxes come and go (WorldBoxes)
        public readonly Dictionary<int, ItemThing> Lying = new Dictionary<int, ItemThing>(); // by member number: the dropped things not picked up
    }

    // Every loot box of the world, whatever laid it: the seeded pick, the drop on the ground, and the save. Made by the Expedition only while the switch box.loot is on.
    // The save is the ground's pages (GroundData, as ItemsKeep does): an opened box is written on its own page; picked-up things are kept by ItemsRig already, by
    // their key. After a load each open box lays again what its seed gives, less what was picked up, so nothing of the pick itself needs saving.
    public sealed class LootBoxes : MonoBehaviour
    {
        public static bool On; // my-switches box.loot (CampSheetRows), off: the box opens and nothing is in it
        public const string PageKey = "boxes", HumpKey = "boxes_hump"; public const int MemberBase = 980000, MaxPer = 64; const int Per = 3;
        public readonly List<LootBox> All = new List<LootBox>(); readonly Dictionary<int, Vector2> opened = new Dictionary<int, Vector2>(), humps = new Dictionary<int, Vector2>();
        ItemsRig items; TerrainOne T; GroundData data; bool dirty; public int Reloads { get; private set; }

        public void Begin(ItemsRig rig, TerrainOne land)
        {
            items = rig; T = land; foreach (var r in TableReader.Get("box_items").Rows) if (items.Table.Row(r.Text("item")) == null) Debug.LogError($"BOXES: box_items row {r.Id}: {r.Text("item")} has no row in the item table; it cannot be dropped");
        }

        /// <summary>What a box gives: the same world seed, box and pool give the same things on every PC. The pool is its biome's (box_biomes.csv)</summary>
        public static List<(string item, int n)> Contents(string pool, int seed, int boxId) => Contents(pool, seed, boxId, TableReader.Get("box_pools").Rows, TableReader.Get("box_items").Rows);
        public static List<(string item, int n)> Contents(string pool, int seed, int boxId, IReadOnlyList<TableRow> pools, IReadOnlyList<TableRow> things)
        {
            var got = new List<(string, int)>(); ulong s = Mix((ulong)(uint)seed << 32 | (uint)boxId); foreach (char ch in pool) s = Mix(s ^ ch);
            float R() { s = Mix(s); return (s >> 40) / (float)(1UL << 24); }
            int Pick(int a, int b) => b <= a ? a : a + Mathf.Min(b - a, Mathf.FloorToInt(R() * (b - a + 1)));
            foreach (var p in pools)
            {
                if (p.Text("pool") != pool) continue; var left = new List<TableRow>(); foreach (var r in things) if (r.Text("source") == p.Text("source") && r.Number("chance") > 0f) left.Add(r);
                for (int k = Pick(p.Whole("least"), p.Whole("most")); k > 0 && left.Count > 0; k--)
                {
                    float sum = 0f; foreach (var r in left) sum += r.Number("chance"); float at = R() * sum; int i = 0; while (i < left.Count - 1 && (at -= left[i].Number("chance")) >= 0f) i++;
                    var c = CountOf(left[i]); got.Add((left[i].Text("item"), Pick(c.x, c.y))); left.RemoveAt(i);
                }
            }
            return got;
        }
        /// <summary>A row's count cell: "2" is always two, "1-3" one to three. Anything else is said as an error and gives one</summary>
        public static Vector2Int CountOf(TableRow r)
        {
            var p = r.Text("count").Split('-'); if (int.TryParse(p[0], out int a) && a > 0 && p.Length <= 2) { int b = a; if (p.Length == 1 || (int.TryParse(p[1], out b) && b >= a)) return new Vector2Int(a, b); }
            Debug.LogError($"TABLE box_items row {r.Id}: count \"{r.Text("count")}\" is neither a number nor a range like 1-3; one is given"); return Vector2Int.one;
        }
        internal static ulong Mix(ulong z) { z += 0x9E3779B97F4A7C15UL; z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL; z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL; return z ^ (z >> 31); }

        public LootBox Add(int id, string kind, string pool, Vector3 at, float dropM, Action<bool> show)
        {
            var b = new LootBox { Id = id, Kind = kind, Pool = pool, At = at, DropM = dropM, Show = show }; All.Add(b); if (opened.ContainsKey(id)) dirty = true; return b;
        }
        /// <summary>The world is laid again from the start: no box, none opened (the camp has taken the things set by hand away)</summary>
        public void Clear() { All.Clear(); opened.Clear(); humps.Clear(); dirty = false; SeenChanges++; }
        /// <summary>BOX-RULES-1: goes up whenever the save brings in a box he has been near or opened, or all are forgotten</summary>
        public int SeenChanges { get; private set; }
        /// <summary>BOX-RULES-1: every box he has been near (its hump was laid) or opened, with its place</summary>
        public List<KeyValuePair<int, Vector2>> Seen() { var l = new List<KeyValuePair<int, Vector2>>(humps); foreach (var kv in opened) if (!humps.ContainsKey(kv.Key)) l.Add(kv); l.Sort((a, b) => a.Key.CompareTo(b.Key)); return l; }
        /// <summary>BOX-RULES-1: a box is taken out of the list (it comes back under the number the save knows it by)</summary>
        public void Remove(LootBox b) { if (b == null) return; foreach (var t in b.Lying.Values) if (t) { items.ByHand.Remove(t); Destroy(t.gameObject); } b.Lying.Clear(); All.Remove(b); }
        /// <summary>Is the snow hump over this box still to be laid? Once laid the ground's pages carry it, dug or not</summary>
        public bool HumpDue(LootBox b) { if (humps.ContainsKey(b.Id)) return false; humps[b.Id] = new Vector2(b.At.x, b.At.z); return true; }
        /// <summary>He comes near a box of the world, or goes: its dropped things lie only while its ground is there</summary>
        public void Near(LootBox b, bool here)
        {
            b.Here = here; if (here) { b.Open = opened.ContainsKey(b.Id); if (b.Open) Lay(b); return; }
            foreach (var t in b.Lying.Values) if (t) { items.ByHand.Remove(t); Destroy(t.gameObject); } b.Lying.Clear();
        }

        public void OpenBox(LootBox b)
        {
            if (b.Open) return; b.Open = true; opened[b.Id] = new Vector2(b.At.x, b.At.z); Lay(b);
            var c = Contents(b.Pool, T.Seed, b.Id); if (c.Count == 0) Debug.LogError($"BOXES: box {b.Id} of pool {b.Pool} is empty: no rows for it in box_pools.csv and box_items.csv");
            string what = string.Join(", ", c.ConvertAll(x => $"{x.n} {x.item}")); Debug.Log($"BOXES: box {b.Id} ({b.Pool}) dropped {what}"); PlayLog.Note($"box {b.Id} dropped {what}");
        }

        // each thing has its own fixed place round the box; one that was picked up, or lies there already, is not laid again
        void Lay(LootBox b)
        {
            int n = 0, all = 0; var c = Contents(b.Pool, T.Seed, b.Id); foreach (var x in c) all += x.n; float turn = (Mix((ulong)(uint)T.Seed ^ (ulong)(uint)b.Id << 32) >> 40) / (float)(1UL << 24) * 360f;
            foreach (var x in c) for (int k = 0; k < x.n && n < MaxPer; k++, n++)
            {
                int member = MemberBase + b.Id * MaxPer + n; if (items.Taken.Contains(ItemsRig.KeyOf(-999999, -999999, x.item, 0, member)) || b.Lying.TryGetValue(member, out var t) && t) continue;
                float a = (turn + n * 360f / Mathf.Max(1, all)) * Mathf.Deg2Rad, r = b.DropM + (n % 2) * 0.3f; var at = new Vector3(b.At.x + Mathf.Sin(a) * r, 0f, b.At.z + Mathf.Cos(a) * r); at.y = T.Ground.SurfaceHeight(at.x, at.z) + 0.02f;
                var th = items.SetByHand(x.item, at, turn + n * 77f, member); if (th) b.Lying[member] = th;
            }
        }

        void Update()
        {
            if (!T || !items) return;
            if (T.Ground != data) { Unhook(); data = T.Ground; if (data != null) { data.PageExported += PageOut; data.PageImported += PageIn; data.Reloading += OnReloading; } }
            if (!dirty || !T.Ready || data == null) return; dirty = false;
            foreach (var b in All)
            {
                bool want = opened.ContainsKey(b.Id); if (b.Open != want) { b.Open = want; b.Show?.Invoke(want); }
                foreach (var kv in new List<KeyValuePair<int, ItemThing>>(b.Lying)) if (!kv.Value || !want || items.Taken.Contains(kv.Value.Key)) { if (kv.Value) { items.ByHand.Remove(kv.Value); Destroy(kv.Value.gameObject); } b.Lying.Remove(kv.Key); }
                if (want && b.Here) Lay(b);
            }
        }
        void OnDestroy() => Unhook();
        void Unhook() { if (data != null) { data.PageExported -= PageOut; data.PageImported -= PageIn; data.Reloading -= OnReloading; } data = null; }
        void OnReloading() { opened.Clear(); humps.Clear(); dirty = true; Reloads++; SeenChanges++; }
        void PageOut(GroundData.Page p, int i0, int j0)
        {
            Out(p, i0, j0, PageKey, opened); Out(p, i0, j0, HumpKey, humps);
        }
        void Out(GroundData.Page p, int i0, int j0, string key, Dictionary<int, Vector2> of)
        {
            float x0 = data.Origin.x + i0 * data.Cell, z0 = data.Origin.y + j0 * data.Cell; List<float> a = null;
            foreach (var kv in of) if (kv.Value.x >= x0 && kv.Value.x < x0 + p.W * data.Cell && kv.Value.y >= z0 && kv.Value.y < z0 + p.H * data.Cell) { (a ??= new List<float>()).Add(kv.Key); a.Add(kv.Value.x); a.Add(kv.Value.y); }
            if (a != null) { (p.Extra ??= new Dictionary<string, float[]>())[key] = a.ToArray(); p.Changed = true; }
        }
        void PageIn(GroundData.Page p, int i0, int j0) { bool o = In(p, PageKey, opened), h = In(p, HumpKey, humps); if (o) dirty = true; if (o || h) SeenChanges++; }
        static bool In(GroundData.Page p, string key, Dictionary<int, Vector2> to)
        {
            if (p.Extra == null || !p.Extra.TryGetValue(key, out var a)) return false; bool any = false;
            for (int k = 0; k + Per <= a.Length; k += Per) if (!to.ContainsKey((int)a[k])) { to[(int)a[k]] = new Vector2(a[k + 1], a[k + 2]); any = true; }
            return any;
        }
    }
}
