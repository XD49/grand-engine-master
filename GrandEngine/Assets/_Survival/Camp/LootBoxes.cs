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
    //   box_pools.csv: a kind of box, one of its pools, how many different rows of that pool it gives (least to most)
    //   box_items.csv: a kind of box, the pool, the thing, how many (least to most), its chance against the other rows of the same pool
    // A new kind of box or a new thing in one is a row; no name of either stands in code. All numbers are stand-ins.
    static class BoxTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("box_pools").Text("box", 40).Text("pool", 40).Whole("least", 0, 20).Whole("most", 0, 20));
            TableReader.Define(new TableSpec("box_items").Text("box", 40).Text("pool", 40).Text("item", 60).Whole("least", 1, 99).Whole("most", 1, 99).Number("chance", 0f, 1000f));
        }
    }

    /// <summary>One box of the world: which one (the save knows it by Id), its kind (the tables' word), where it is, and how its looks follow open or shut</summary>
    public sealed class LootBox
    {
        public int Id; public string Kind; public Vector3 At; public float DropM = 1.2f; public bool Open; public Action<bool> Show;
        public readonly Dictionary<int, ItemThing> Lying = new Dictionary<int, ItemThing>(); // by member number: the dropped things not picked up
    }

    // Every loot box of the world, whatever laid it: the seeded pick, the drop on the ground, and the save. Made by the Expedition only while the switch box.loot is on.
    // The save is the ground's pages (GroundData, as ItemsKeep does): an opened box is written on its own page; picked-up things are kept by ItemsRig already, by
    // their key. After a load each open box lays again what its seed gives, less what was picked up, so nothing of the pick itself needs saving.
    public sealed class LootBoxes : MonoBehaviour
    {
        public static bool On; // my-switches box.loot (CampSheetRows), off: the box opens and nothing is in it
        public const string PageKey = "boxes"; public const int MemberBase = 980000, MaxPer = 64; const int Per = 3;
        public readonly List<LootBox> All = new List<LootBox>(); readonly Dictionary<int, Vector2> opened = new Dictionary<int, Vector2>();
        public readonly List<string> StandIns = new List<string>(); // things with no row in the item table yet: grey boxes until the office's rows are in
        ItemsRig items; TerrainOne T; GroundData data; bool dirty; public int Reloads { get; private set; }

        /// <summary>Called before the land is ready: the item table's worker reads its rows from then on, so none may be added later</summary>
        public void Begin(ItemsRig rig, TerrainOne land)
        {
            items = rig; T = land;
            foreach (var r in TableReader.Get("box_items").Rows)
            {
                string id = r.Text("item"); if (items.Table.Row(id) != null) continue;
                if (T.Ready) { Debug.LogError($"BOXES: {id} has no row in the item table and the land is already made: it is not dropped"); continue; }
                items.Table.rows.Add(new ItemRule { id = id, thing = id.Replace('_', ' '), place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.16f, 0.1f, 0.12f), grey = 0.3f, carry = Carry.Pack, note = "BOX-LOOT-1 stand-in: no row in the item table yet" });
                StandIns.Add(id);
            }
            if (StandIns.Count > 0) Debug.Log($"BOXES: {StandIns.Count} things have no row in the item table yet, a small grey box each: {string.Join(", ", StandIns)}");
        }

        /// <summary>What a box gives: the same world seed, box and kind give the same things on every PC</summary>
        public static List<(string item, int n)> Contents(string kind, int seed, int boxId)
        {
            var got = new List<(string, int)>(); ulong s = Mix((ulong)(uint)seed << 32 | (uint)boxId); foreach (char ch in kind) s = Mix(s ^ ch);
            float R() { s = Mix(s); return (s >> 40) / (float)(1UL << 24); }
            int Pick(int a, int b) => b <= a ? a : a + Mathf.Min(b - a, Mathf.FloorToInt(R() * (b - a + 1)));
            foreach (var p in TableReader.Get("box_pools").Rows)
            {
                if (p.Text("box") != kind) continue; var left = new List<TableRow>(); foreach (var r in TableReader.Get("box_items").Rows) if (r.Text("box") == kind && r.Text("pool") == p.Text("pool") && r.Number("chance") > 0f) left.Add(r);
                for (int k = Pick(p.Whole("least"), p.Whole("most")); k > 0 && left.Count > 0; k--)
                {
                    float sum = 0f; foreach (var r in left) sum += r.Number("chance"); float at = R() * sum; int i = 0; while (i < left.Count - 1 && (at -= left[i].Number("chance")) >= 0f) i++;
                    got.Add((left[i].Text("item"), Pick(left[i].Whole("least"), left[i].Whole("most")))); left.RemoveAt(i);
                }
            }
            return got;
        }
        static ulong Mix(ulong z) { z += 0x9E3779B97F4A7C15UL; z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL; z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL; return z ^ (z >> 31); }

        public LootBox Add(int id, string kind, Vector3 at, float dropM, Action<bool> show)
        {
            var b = new LootBox { Id = id, Kind = kind, At = at, DropM = dropM, Show = show }; All.Add(b); if (opened.ContainsKey(id)) dirty = true; return b;
        }
        /// <summary>The world is laid again from the start: no box, none opened (the camp has taken the things set by hand away)</summary>
        public void Clear() { All.Clear(); opened.Clear(); dirty = false; }

        public void OpenBox(LootBox b)
        {
            if (b.Open) return; b.Open = true; opened[b.Id] = new Vector2(b.At.x, b.At.z); Lay(b);
            var c = Contents(b.Kind, T.Seed, b.Id); if (c.Count == 0) Debug.LogError($"BOXES: box {b.Id} of kind {b.Kind} is empty: no rows for it in box_pools.csv and box_items.csv");
            string what = string.Join(", ", c.ConvertAll(x => $"{x.n} {x.item}")); Debug.Log($"BOXES: box {b.Id} ({b.Kind}) dropped {what}"); PlayLog.Note($"box {b.Id} dropped {what}");
        }

        // each thing has its own fixed place round the box; one that was picked up, or lies there already, is not laid again
        void Lay(LootBox b)
        {
            int n = 0, all = 0; var c = Contents(b.Kind, T.Seed, b.Id); foreach (var x in c) all += x.n; float turn = (Mix((ulong)(uint)T.Seed ^ (ulong)(uint)b.Id << 32) >> 40) / (float)(1UL << 24) * 360f;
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
                if (want) Lay(b);
            }
        }
        void OnDestroy() => Unhook();
        void Unhook() { if (data != null) { data.PageExported -= PageOut; data.PageImported -= PageIn; data.Reloading -= OnReloading; } data = null; }
        void OnReloading() { opened.Clear(); dirty = true; Reloads++; }
        void PageOut(GroundData.Page p, int i0, int j0)
        {
            float x0 = data.Origin.x + i0 * data.Cell, z0 = data.Origin.y + j0 * data.Cell; List<float> a = null;
            foreach (var kv in opened) if (kv.Value.x >= x0 && kv.Value.x < x0 + p.W * data.Cell && kv.Value.y >= z0 && kv.Value.y < z0 + p.H * data.Cell) { (a ??= new List<float>()).Add(kv.Key); a.Add(kv.Value.x); a.Add(kv.Value.y); }
            if (a != null) { (p.Extra ??= new Dictionary<string, float[]>())[PageKey] = a.ToArray(); p.Changed = true; }
        }
        void PageIn(GroundData.Page p, int i0, int j0)
        {
            if (p.Extra == null || !p.Extra.TryGetValue(PageKey, out var a)) return;
            for (int k = 0; k + Per <= a.Length; k += Per) if (!opened.ContainsKey((int)a[k])) { opened[(int)a[k]] = new Vector2(a[k + 1], a[k + 2]); dirty = true; }
        }
    }
}
