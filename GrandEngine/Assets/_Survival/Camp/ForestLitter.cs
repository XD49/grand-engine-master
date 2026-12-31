using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // LAND-12K-1 (Lead 12-30): what lies under the dead forest's trees, by the forest's row and seed: a heap for some trees and nothing for most, on the lee side, the game's own
    // sticks and kindling, a share of them half under the snow. Laid as the game's own wood when he comes near and taken up again behind him while nobody has touched it; what he took or burnt never comes back.
    // The general scatter (Items/WoodScatter) lays only round trees that stood as the axe's own the moment its cell was made, 18 m off, so most of a forest got nothing: what it lays round the forest's trees goes, and this lies there instead.
    public sealed class ForestLitter
    {
        public struct Bit { public Vector2 At; public float Yaw, LenM, Cm, SinkM; public string Kind; }
        public delegate WoodPiece Asking(in WoodAsk k);
        const float LayM = 26f, LiftM = 34f; const int ATick = 12;
        sealed class Down { public WoodPiece P; public Vector3 A; public float Kg; }
        readonly Asking ask; readonly Dictionary<Vector2Int, Down[]> laid = new Dictionary<Vector2Int, Down[]>(); readonly Dictionary<Vector2Int, int> used = new Dictionary<Vector2Int, int>(); // used: a bit per piece that is gone for good
        readonly List<ForestTree> near = new List<ForestTree>(); readonly List<Vector2Int> gone = new List<Vector2Int>(); readonly List<Bit> bits = new List<Bit>(); WoodFire builtFor; TerrainGen gen; GE.Survival.Loop.LoopRig loop; int seen;
        public int Lying { get { int n = 0; foreach (var l in laid.Values) foreach (var d in l) if (d != null) n++; return n; } } public int Swept { get; private set; }
        public ForestLitter(Asking a) { ask = a; }
        LitterField field;
        // LITTER-BACK-1 (forest.litter_back, off): what he took lies there again after BackDays game days, at its own place, the next time he comes from outside LayM; what he took is kept in the save (Place/TakenThings, kind "litter", the tree's cell and the piece's number under it).
        // A piece that only rolled or was carried off a few metres and still lies there is the same piece: no second one is laid beside it. Off: nothing here runs, no list is kept and not one byte is saved
        // A load makes every piece anew, so the save also says which piece of wood (WoodPiece.Id) is which one of a tree's: what lay untouched is known again and not laid twice, and what only rolled is still that piece
        public sealed class Numbers { public static readonly Numbers[] All = { new Numbers() }; } // where the sheet finds BackDays
        public static bool Back; public static float BackDays = 20f; const float StillHereM = 10f;
        readonly Dictionary<ulong, (WoodPiece P, Vector2 O)> moved = new Dictionary<ulong, (WoodPiece, Vector2)>(); readonly Dictionary<ulong, (int N, Vector2 Page)> known = new Dictionary<ulong, (int, Vector2)>(); /* the save's notes that still wait for him to come to their tree, each with the middle of the page it came on */ const string PageKey = "litter"; const int Quiet = 4; int quiet; GE.Survival.Core.GroundData kept; GE.Survival.One.OneRig one; bool reloaded; float dayS;
        void Reloading() { reloaded = true; moved.Clear(); known.Clear(); }
        void BackReady(GE.Survival.Core.GroundData g, WoodFire W)
        {
            if (kept != g) { Drop(); kept = g; g.Reloading += Reloading; g.PageExported += Out; g.PageImported += In; GE.Survival.Place.TakenThings.Use(g); moved.Clear(); known.Clear(); reloaded = false; }
            if (!one) one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); dayS = one && one.DaySettings ? GE.Survival.One.DayClock.CycleS(one.DaySettings.clock) : 0f;
            if (quiet > 0) quiet--; if (!reloaded) return; reloaded = false; laid.Clear(); quiet = Quiet; // a load: the wood that lay is gone and the save's comes; nothing is laid until it is there
        }
        // a page goes into a save or leaves the window: which of the wood on it is whose. A piece that has just left with its page counts from the page's corner
        void Out(GE.Survival.Core.GroundData.Page page, int i0, int j0)
        {
            var c = new Vector2(kept.Origin.x + i0 * kept.Cell, kept.Origin.y + j0 * kept.Cell); float w = page.W * kept.Cell, h = page.H * kept.Cell; List<float> a = null;
            void Note(ulong id, int n) { a ??= new List<float>(); for (int k = 48; k >= 0; k -= 16) a.Add(id >> k & 0xFFFF); a.Add(n >> 16); a.Add(n & 0xFFFF); }
            void Add(ulong id, WoodPiece p, Vector2 o)
            {
                if (p.Held) return; var m = new Vector2(p.Mid.x, p.Mid.z); bool Here(Vector2 v) => v.x >= c.x && v.x < c.x + w && v.y >= c.y && v.y < c.y + h && (v - o).sqrMagnitude < StillHereM * StillHereM; if (!Here(m) && !Here(m + c)) return;
                Note(id, p.Id);
            }
            foreach (var kv in moved) Add(kv.Key, kv.Value.P, kv.Value.O);
            if (kept.SaveExport) foreach (var kv in laid) for (int i = 0; i < kv.Value.Length; i++) { var d = kv.Value[i]; if (d != null) Add(Id(kv.Key, i), d.P, new Vector2(d.A.x, d.A.z)); }
            foreach (var kv in known) { var v = kv.Value.Page; if (v.x >= c.x && v.x < c.x + w && v.y >= c.y && v.y < c.y + h) Note(kv.Key, kv.Value.N); } // still waiting: back on the page it came from, or the next load lays its wood twice
            if (a != null) { (page.Extra ??= new Dictionary<string, float[]>())[PageKey] = a.ToArray(); page.Changed = true; } else page.Extra?.Remove(PageKey);
        }
        void In(GE.Survival.Core.GroundData.Page page, int i0, int j0)
        {
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out var a)) return; page.Extra.Remove(PageKey); var mid = new Vector2(kept.Origin.x + (i0 + page.W * 0.5f) * kept.Cell, kept.Origin.y + (j0 + page.H * 0.5f) * kept.Cell);
            for (int k = 0; k + 6 <= a.Length; k += 6) { ulong id = 0; for (int q = 0; q < 4; q++) id = id << 16 | (ulong)a[k + q]; if (!moved.ContainsKey(id)) known[id] = ((int)a[k + 4] << 16 | (int)a[k + 5], mid); }
        }
        // the wood the save says is this one, if it is there
        WoodPiece Known(ulong id, WoodFire W) { if (!known.TryGetValue(id, out var n)) return null; known.Remove(id); foreach (var q in W.Pieces) if (q.Id == n.N) return q; return null; }
        static ulong Id(Vector2Int cell, int i) => GE.Survival.Place.TakenThings.Id(cell.x, cell.y, i);
        void Took(Vector2Int cell, int i, Down d) { ulong id = Id(cell, i); GE.Survival.Place.TakenThings.Take("litter", id, d.A.x, d.A.z); moved[id] = (d.P, new Vector2(d.A.x, d.A.z)); }
        bool Gone(Vector2Int cell, int i, Vector2 at, WoodFire W)
        {
            ulong id = Id(cell, i); if (GE.Survival.Place.TakenThings.TakenAt("litter", id, out _)) { var q0 = Known(id, W); if (q0 != null) moved[id] = (q0, at); } if (dayS <= 0f || GE.Survival.Place.TakenThings.DaysLeft("litter", id, BackDays, dayS) > 0.0) return dayS > 0f || GE.Survival.Place.TakenThings.TakenAt("litter", id, out _);
            if (moved.TryGetValue(id, out var was)) { var q = was.P; if (!q.Held && (new Vector2(q.Mid.x, q.Mid.z) - at).sqrMagnitude < StillHereM * StillHereM && W.Pieces.Contains(q)) return true; moved.Remove(id); }
            return GE.Survival.Place.TakenThings.IsGone("litter", id, BackDays, dayS);
        }
        /// <summary>ForestWood calls it as it goes</summary>
        public void Drop() { if (Deadfall.ForestTrunks == trunks) Deadfall.ForestTrunks = null; if (kept != null) { kept.Reloading -= Reloading; kept.PageExported -= Out; kept.PageImported -= In; } kept = null; }
        // FOREST-ROCKS-1: the capped litter of this land: the trees from the placed tiles, dry and outside every trunk
        public static LitterField Field(ForestRow K, TerrainOne T, DeadForestView view)
        {
            var near = new List<ForestTree>(); float search = GE.Survival.Items.ItemPlacer.TrunkSearchM(K);
            return new LitterField(K, (x, z, r, l) => view.Near(x, z, r, l), at => T.Gen.Valley.Wind(at.x, at.y, out _), at =>
            {
                if (T.Gen.Valley.WaterWithin(at.x, at.y, 0.3f)) return true; near.Clear(); view.Near(at.x, at.y, search, near);
                foreach (var t in near) if (GE.Survival.Items.ItemPlacer.OutsideTrunkM(K, t, at) < 0.15f) return true; return false;
            });
        }

        // LESS-WOOD-1: what the wreck's trees ask before they lay their wood (forest.wreck_spread): the forest's trunks round a spot
        Deadfall.TrunksNear trunks; readonly List<ForestTree> asked = new List<ForestTree>();
        bool Trunks(Vector2 at, float r, List<Deadfall.Trunk> into)
        {
            var view = DeadForestView.I; if (!view || view.Forest == null) return true; var K = view.Forest.K; asked.Clear(); if (!view.Near(at.x, at.y, r + GE.Survival.Items.ItemPlacer.TrunkSearchM(K), asked)) return false;
            foreach (var t in asked) into.Add(new Deadfall.Trunk { A = t.Pos, B = t.Kind == ForestTreeKind.Fallen ? DeadForestView.Tip(t) : t.Pos, R = GE.Survival.Items.ItemPlacer.TrunkReachM(K, t), Stands = t.Kind != ForestTreeKind.Fallen }); return true;
        }

        static float Hash(Vector2Int c, int k) { unchecked { uint h = (uint)(c.x * 73856093 ^ c.y * 19349663 ^ k * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return (h & 0xffff) / 65535f; } }
        /// <summary>What lies under one tree. Pure</summary>
        public static void Under(ForestRow K, in ForestTree t, Vector2 lee, List<Bit> into)
        {
            into.Clear(); if (t.Burnt || t.Kind == ForestTreeKind.Stump) return; int n = Mathf.Min(30, Mathf.RoundToInt(Mathf.Lerp(K.LitterLo, K.LitterHi, Mathf.Pow(Hash(t.Cell, 300), K.LitterSkew)))); if (n == 0) return;
            var from = t.Kind == ForestTreeKind.Fallen ? Vector2.Lerp(t.Pos, DeadForestView.Tip(t), 0.8f) : t.Pos; float r0 = t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood; lee = lee.sqrMagnitude > 1e-4f ? lee.normalized : Vector2.up;
            float swing = (Hash(t.Cell, 301) - 0.5f) * 1.6f; var way = new Vector2(lee.x * Mathf.Cos(swing) - lee.y * Mathf.Sin(swing), lee.x * Mathf.Sin(swing) + lee.y * Mathf.Cos(swing)); var mid = from + way * (r0 + K.LitterOffM * (0.4f + 0.9f * Hash(t.Cell, 302))); float lie = 360f * Hash(t.Cell, 303);
            for (int i = 0; i < n; i++)
            {
                int k = 310 + 8 * i; float a = Hash(t.Cell, k) * Mathf.PI * 2f, u = Hash(t.Cell, k + 1), r = K.LitterWideM * 1.6f * u * u; var at = mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; // most near the middle, a few well out
                var off = at - from; if (off.magnitude < r0 + 0.15f) at = from + (off.sqrMagnitude > 1e-4f ? off.normalized : way) * (r0 + 0.15f);
                bool stick = Hash(t.Cell, k + 2) < K.LitterStick; if (stick && K.LitterStickRate < 1f && Hash(t.Cell, 9000 + i) >= K.LitterStickRate) continue; /* FOREST-ROCKS-1 (director 12-30, "around 0.7 of the current rate"): only this share of the sticks lies; the rest, their places and sizes as before */ string kind = stick ? "stick" : "twig"; float len = 0f, cm = 0f; foreach (var q in WoodFire.Kinds) if (q.kind == kind) { len = q.len; cm = q.cm; } // THE game's stick and kindling, its size and no other (director 29 Dec, Lead 30 Dec)
                into.Add(new Bit { At = at, Yaw = lie + 140f * (Hash(t.Cell, k + 5) - 0.5f), LenM = len, Cm = cm, Kind = kind, SinkM = Hash(t.Cell, k + 6) < K.LitterBuried ? 0.3f + 0.4f * Hash(t.Cell, k + 7) : 0f });
            }
        }

        public void Work(WoodFireRig fire, TerrainOne T, DeadForestView view, Vector3 p, HashSet<Vector2Int> felled)
        {
            if (Deadfall.ForestTrunks == null) Deadfall.ForestTrunks = trunks ??= Trunks;
            var W = fire.W; if (W != builtFor || gen != T.Gen) { builtFor = W; gen = T.Gen; laid.Clear(); used.Clear(); seen = 0; Swept = 0; field = null; }
            if (Back) { BackReady(T.Ground, W); if (quiet > 0) return; }
            Sweep(view); var K = view.Forest.K; gone.Clear();
            foreach (var kv in laid)
            {
                bool any = false; for (int i = 0; i < kv.Value.Length; i++)
                {
                    var d = kv.Value[i]; if (d == null) continue;
                    if (d.P.Held || d.P.AnyHot || d.P.Kg < d.Kg - 0.01f || (d.P.A - d.A).sqrMagnitude > 0.04f || !W.Pieces.Contains(d.P)) { if (Back) Took(kv.Key, i, d); else { used.TryGetValue(kv.Key, out int u); used[kv.Key] = u | 1 << i; } kv.Value[i] = null; continue; }
                    any = true;
                }
                var c = (new Vector2(kv.Key.x, kv.Key.y) + new Vector2(0.5f, 0.5f)) * DeadForest.CellM; if ((c - new Vector2(p.x, p.z)).sqrMagnitude < LiftM * LiftM) continue;
                if (any) foreach (var d in kv.Value) if (d != null) ask(WoodAsk.Take(d.P)); gone.Add(kv.Key);
            }
            foreach (var c in gone) laid.Remove(c);
            near.Clear(); view.Near(p.x, p.z, LayM, near); int made = 0; var g = T.Ground;
            foreach (var t in near)
            {
                if (made >= ATick) break; if (laid.ContainsKey(t.Cell)) continue; if (LitterField.On(K)) { field ??= Field(K, T, view); if (!field.Final(t, bits)) continue; } else Under(K, t, T.Gen.Valley.Wind(t.Pos.x, t.Pos.y, out _), bits); bool all = true; foreach (var b in bits) if (!g.Contains(b.At.x, b.At.y)) all = false; if (!all) continue;
                var l = new Down[bits.Count]; laid[t.Cell] = l; used.TryGetValue(t.Cell, out int u);
                for (int i = 0; i < l.Length; i++)
                {
                    if (Back ? Gone(t.Cell, i, bits[i].At, W) : (u & 1 << i) != 0) continue; var b = bits[i]; if (Back) { var had = Known(Id(t.Cell, i), W); if (had != null) { l[i] = new Down { P = had, A = had.A, Kg = had.Kg }; continue; } } if (T.Gen.Valley.WaterWithin(b.At.x, b.At.y, 0.3f)) continue;
                    var dir = Quaternion.Euler(0f, b.Yaw, 0f) * Vector3.forward; var q = ask(WoodAsk.Lay(b.Kind, b.Cm, b.LenM, new Vector3(b.At.x, 0f, b.At.y), dir, false, false)); if (q == null) continue; made++;
                    // half under the snow: one end goes down into it, the middle stays where it shows
                    if (b.SinkM > 0f) { var A = q.A; var B = q.B; A.y = g.SurfaceHeight(A.x, A.z) - b.SinkM * 0.35f * b.LenM; B.y = Mathf.Max(B.y, g.SurfaceHeight(B.x, B.z) + q.R + 0.1f * b.LenM); ask(WoodAsk.Put(q, A, B, false, false)); }
                    l[i] = new Down { P = q, A = q.A, Kg = q.Kg };
                }
            }
        }
        // what the general scatter laid round the forest's own trees since last asked
        void Sweep(DeadForestView view)
        {
            if (!loop) loop = Object.FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var l = loop ? loop.TheScatter?.Pieces : null; if (l == null) return; if (l.Count < seen) seen = 0;
            for (; seen < l.Count; seen++) { var q = l[seen]; if (q.Held || q.AnyHot) continue; near.Clear(); view.Near(q.Mid.x, q.Mid.z, 4.2f, near); bool ours = false; foreach (var t in near) if (!t.Burnt) ours = true; if (ours && ask(WoodAsk.Take(q)) != null) Swept++; }
        }
    }
    // FOREST-ROCKS-1 (director 12-30, "someplace have like 20 sticks under 1 tree. It just too much. I think have some around"): the heaps came from neighbours, not one tree:
    // every tree lays its litter on its lee side, the wind is the same for all, and trees stand 1.8 m apart, so the heaps of several trees lie on top of each other.
    // This caps the SUM: in any circle of litter_area_m radius at most litter_cap_area pieces of a kind, and within litter_area_m of one standing trunk at most litter_cap_tree.
    // A piece keeps its own place unless that many pieces of a higher rank (any tree's) lie within twice the radius (or under its trunk); then it goes to the first of eight
    // spots litter_spread_lo_m to _hi_m out from its tree that is dry, outside every trunk and still under the cap (the pieces kept there and every higher one that may
    // move there counted). So the total stays; a piece with no such spot lies at its last one (Forced). The answer for a tree depends only on the ground within about 32 m:
    // the same on every PC whatever order the trees are asked in. Pure but for its cache.
    public sealed class LitterField
    {
        public delegate bool Trees(float x, float z, float r, List<ForestTree> into);
        public delegate Vector2 Lee(Vector2 at);
        public delegate bool Bad(Vector2 at);
        const float SqM = 8f, BucketM = 1.5f, FromBucketM = 4f; const int Tries = 8, Most = 40000;
        sealed class Raw { public ForestTree T; public Vector2 From; public float R0; public ForestLitter.Bit[] B; public uint[] H; public sbyte[] Kept; public int[] At; public Vector2[] Final; }
        readonly ForestRow K; readonly Trees trees; readonly Lee lee; readonly Bad bad; readonly float reach;
        readonly Dictionary<Vector2Int, Raw> raw = new Dictionary<Vector2Int, Raw>(); readonly HashSet<Vector2Int> squares = new HashSet<Vector2Int>();
        readonly Dictionary<Vector2Int, List<(Raw r, int i)>> bits = new Dictionary<Vector2Int, List<(Raw, int)>>(); readonly Dictionary<Vector2Int, List<Raw>> standing = new Dictionary<Vector2Int, List<Raw>>(), from = new Dictionary<Vector2Int, List<Raw>>();
        readonly List<ForestTree> tmpT = new List<ForestTree>(); readonly List<ForestLitter.Bit> tmpB = new List<ForestLitter.Bit>();
        public int Moved { get; private set; } public int Forced { get; private set; } public int Pieces { get; private set; }
        public LitterField(ForestRow k, Trees t, Lee l, Bad b)
        {
            K = k; trees = t; lee = l; bad = b;
            reach = Mathf.Max(k.PoleHighHi * Mathf.Max(1f, k.FallenLongHi), 2f) + 1f + k.LitterOffM * 1.3f + k.LitterWideM * 1.6f + 0.5f; // the farthest a piece lies from its tree's foot
        }
        public static bool On(ForestRow k) => k != null && (k.LitterCapArea > 0f || k.LitterTwigCap > 0f) && k.LitterAreaM > 0f;
        float Cap(string kind) => kind == "stick" ? K.LitterCapArea : K.LitterTwigCap;
        float TreeCap(string kind) => kind == "stick" ? (K.LitterCapTree > 0f ? K.LitterCapTree : K.LitterCapArea) : K.LitterTwigCap;
        static uint H32(Vector2Int c, int k) { unchecked { uint h = (uint)(c.x * 73856093 ^ c.y * 19349663 ^ k * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; h *= 0x27d4eb2d; h ^= h >> 16; return h; } }
        static bool Higher(Raw a, int i, Raw b, int j) { if (a.H[i] != b.H[j]) return a.H[i] > b.H[j]; if (a.T.Cell.x != b.T.Cell.x) return a.T.Cell.x > b.T.Cell.x; if (a.T.Cell.y != b.T.Cell.y) return a.T.Cell.y > b.T.Cell.y; return i > j; }
        static Vector2Int Key(Vector2 p, float m) => new Vector2Int(Mathf.FloorToInt(p.x / m), Mathf.FloorToInt(p.y / m));
        static void Into<T>(Dictionary<Vector2Int, List<T>> d, Vector2Int k, T v) { if (!d.TryGetValue(k, out var l)) d[k] = l = new List<T>(); l.Add(v); }
        // the trunk's gap: from the piece to the standing trunk's bark (a fallen tree has no cap of its own: the circle's covers it)
        static float Gap(Raw t, Vector2 p) => (p - t.T.Pos).magnitude - t.R0;

        /// <summary>The pieces under one tree, in Under's order, at their capped places. False: the ground round it is not all known yet (ask again later)</summary>
        public bool Final(in ForestTree t, List<ForestLitter.Bit> into)
        {
            into.Clear(); if (raw.Count > Most) { raw.Clear(); squares.Clear(); bits.Clear(); standing.Clear(); from.Clear(); }
            var f = FromOf(t); if (!Ensure(f, 2f * K.LitterSpreadHiM + 6f * K.LitterAreaM + 9f)) return false;
            if (!raw.TryGetValue(t.Cell, out var r)) return true; // no litter
            for (int i = 0; i < r.B.Length; i++) { var b = r.B[i]; b.At = Place(r, i); into.Add(b); }
            return true;
        }
        Vector2 FromOf(in ForestTree t) => t.Kind == ForestTreeKind.Fallen ? Vector2.Lerp(t.Pos, DeadForestView.Tip(t), 0.8f) : t.Pos;
        bool Ensure(Vector2 c, float r)
        {
            var lo = Key(c - Vector2.one * r, SqM); var hi = Key(c + Vector2.one * r, SqM);
            for (int j = lo.y; j <= hi.y; j++) for (int i = lo.x; i <= hi.x; i++)
            {
                var q = new Vector2Int(i, j); if (squares.Contains(q)) continue; var mid = (new Vector2(i, j) + new Vector2(0.5f, 0.5f)) * SqM;
                tmpT.Clear(); if (!trees(mid.x, mid.y, SqM * 0.7072f + reach, tmpT)) return false;
                foreach (var t in tmpT) if (!raw.ContainsKey(t.Cell)) Load(t);
                squares.Add(q);
            }
            return true;
        }
        void Load(in ForestTree t)
        {
            ForestLitter.Under(K, t, lee(t.Pos), tmpB); var r = new Raw { T = t, From = FromOf(t), R0 = t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood, B = tmpB.ToArray() };
            int n = r.B.Length; r.H = new uint[n]; r.Kept = new sbyte[n]; r.At = new int[n]; r.Final = new Vector2[n];
            for (int i = 0; i < n; i++) { r.H[i] = H32(t.Cell, 9500 + i); r.Kept[i] = -1; r.At[i] = -1; Into(bits, Key(r.B[i].At, BucketM), (r, i)); }
            raw[t.Cell] = r; Pieces += n; if (n > 0) Into(from, Key(r.From, FromBucketM), r);
            if (t.Kind != ForestTreeKind.Fallen) Into(standing, Key(t.Pos, FromBucketM), r);
        }
        IEnumerable<(Raw r, int i)> Around(Vector2 p, float m)
        {
            var lo = Key(p - Vector2.one * m, BucketM); var hi = Key(p + Vector2.one * m, BucketM); float m2 = m * m;
            for (int j = lo.y; j <= hi.y; j++) for (int i = lo.x; i <= hi.x; i++) if (bits.TryGetValue(new Vector2Int(i, j), out var l)) foreach (var x in l) if ((x.r.B[x.i].At - p).sqrMagnitude <= m2) yield return x;
        }
        IEnumerable<Raw> Near(Dictionary<Vector2Int, List<Raw>> d, Vector2 p, float m)
        {
            var lo = Key(p - Vector2.one * m, FromBucketM); var hi = Key(p + Vector2.one * m, FromBucketM);
            for (int j = lo.y; j <= hi.y; j++) for (int i = lo.x; i <= hi.x; i++) if (d.TryGetValue(new Vector2Int(i, j), out var l)) foreach (var x in l) yield return x;
        }
        bool Kept(Raw r, int i)
        {
            if (r.Kept[i] >= 0) return r.Kept[i] == 1; var b = r.B[i]; float cap = Cap(b.Kind), tcap = TreeCap(b.Kind), A = K.LitterAreaM; bool keep = true;
            if (cap > 0f)
            {
                int n = 0; foreach (var o in Around(b.At, 2f * A)) if (o.r.B[o.i].Kind == b.Kind && Higher(o.r, o.i, r, i)) n++; if (n >= cap) keep = false;
                if (keep && tcap > 0f) foreach (var s in Near(standing, b.At, A + 1f)) { if (Gap(s, b.At) > A) continue; int m = 0; foreach (var o in Around(s.T.Pos, A + s.R0)) if (o.r.B[o.i].Kind == b.Kind && Gap(s, o.r.B[o.i].At) <= A && Higher(o.r, o.i, r, i)) m++; if (m >= tcap) { keep = false; break; } }
            }
            r.Kept[i] = (sbyte)(keep ? 1 : 0); return keep;
        }
        Vector2 Spot(Raw r, int i, int k)
        {
            float a = H32(r.T.Cell, 700 + 16 * i + 2 * k) / 4294967296f * Mathf.PI * 2f, u = H32(r.T.Cell, 701 + 16 * i + 2 * k) / 4294967296f;
            return r.From + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(K.LitterSpreadLoM, K.LitterSpreadHiM, Mathf.Sqrt(u));
        }
        Vector2 Place(Raw r, int i)
        {
            if (r.At[i] >= 0) return r.Final[i]; var b = r.B[i];
            if (Kept(r, i)) { r.At[i] = Tries; return r.Final[i] = b.At; }
            Vector2 last = b.At; bool any = false;
            for (int k = 0; k < Tries; k++) { var s = Spot(r, i, k); if (bad(s)) continue; last = s; any = true; if (Fits(r, i, s)) { r.At[i] = k; Moved++; return r.Final[i] = s; } }
            r.At[i] = Tries + 1; Moved++; Forced++; return r.Final[i] = any ? last : b.At;
        }
        // may piece (r,i) lie at s: the kept pieces there, and every higher one that may move there, under the caps
        bool Fits(Raw r, int i, Vector2 s)
        {
            var b = r.B[i]; float cap = Cap(b.Kind), tcap = TreeCap(b.Kind), A = K.LitterAreaM, D = 2f * A;
            int n = 0; foreach (var o in Around(s, D)) if (o.r.B[o.i].Kind == b.Kind && Kept(o.r, o.i)) n++;
            foreach (var m in Near(from, s, K.LitterSpreadHiM + D)) for (int j = 0; j < m.B.Length; j++)
            {
                if (m.B[j].Kind != b.Kind || !Higher(m, j, r, i) || Kept(m, j)) continue;
                for (int k = 0; k < Tries; k++) if ((Spot(m, j, k) - s).sqrMagnitude <= D * D) { n++; break; }
            }
            if (n >= cap) return false;
            if (tcap > 0f) foreach (var t in Near(standing, s, A + 1f))
            {
                if (Gap(t, s) > A) continue; int c = 0;
                foreach (var o in Around(t.T.Pos, A + t.R0)) if (o.r.B[o.i].Kind == b.Kind && Gap(t, o.r.B[o.i].At) <= A && Kept(o.r, o.i)) c++;
                foreach (var m in Near(from, t.T.Pos, K.LitterSpreadHiM + A + 1f)) for (int j = 0; j < m.B.Length; j++)
                {
                    if (m.B[j].Kind != b.Kind || !Higher(m, j, r, i) || Kept(m, j)) continue;
                    for (int k = 0; k < Tries; k++) if (Gap(t, Spot(m, j, k)) <= A) { c++; break; }
                }
                if (c >= tcap) return false;
            }
            return true;
        }
    }
}
