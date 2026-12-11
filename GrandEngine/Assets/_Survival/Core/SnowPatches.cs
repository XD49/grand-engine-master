using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // PIT-1: finer snow where the player digs. The one snow grid (GroundData, 0.5 m) stays the snow's only store of truth;
    // where the shovel cuts a wall, a grid point gets a PATCH: the snow depth at the 5 x 5 points 0.1 m apart around it
    // (the point's own half-cell square). The rule that keeps one store:
    //  - the point's snow depth (loose + packed) is ALWAYS the mean of its patch (snow is conserved, nothing is counted twice);
    //  - the shovel writes the patch first and the point gets the mean (Dig2's patch field);
    //  - melt, drift, snowfall and packing write the point as before; the patch spreads that change over its 25 points the
    //    next time it is read (Sync): added snow fills the lowest points first (a pit drifts in from its floor up), taken snow
    //    comes off every point evenly (never below bare ground).
    // GroundData.SurfaceHeight looks into the patches, so the fire, its shelter rays and the camera see the sharp pit; the
    // footprint mesh (SnowPrints) draws them (the chunks hide under it). The collider stays the grid's (no second collider
    // at the join, so the walker cannot snag on it).
    // A patch whose every point is within DropBelowM of the plain grid surface is dropped (the pit drifted in, or was levelled).
    // At most Cap patches live: a new one beyond that flattens the oldest that is far, unseen, not under a living fire and not
    // under the player (Keep says which to keep); if every patch is kept, the cap is passed for now (OverCap counts it).
    public sealed class SnowPatches
    {
        public const int Div = 5, Half = 2, Points = Div * Div;
        public readonly GroundData Data;
        public float Fine => Data.Cell / Div;
        public int Cap = 64;
        public float DropBelowM = 0.03f;
        public Func<Vector2, bool> Keep;     // the rig: true = never flatten a patch here (the player, the camera's view)
        public int Count => patches.Count;
        public int OverCap { get; private set; } // times a patch was made past the cap (every older patch was kept)
        public int Evicted { get; private set; } // patches flattened by the cap
        public int Dropped { get; private set; } // patches dropped because they were flat
        public event Action<int, int> Changed;   // the patch at grid point (i, j) changed, was made or was dropped

        sealed class Patch { public readonly float[] S = new float[Points]; public float Synced; public long Order; }
        readonly Dictionary<int, Patch> patches = new Dictionary<int, Patch>();
        readonly byte[] near;                    // per grid point: patches at it or its 8 neighbours (drawn fine there)
        long order;

        public SnowPatches(GroundData data) { Data = data; near = new byte[data.Nx * data.Nz]; }

        // ---- fine indices: fine point (fi, fj) sits at Origin + (fi, fj) * Fine; grid point i owns fi in [5i - 2, 5i + 2] ----
        public static int Owner(int f) => FloorDiv(f + Half, Div);
        static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
        static int Slot(int fi, int fj, int i, int j) => (fj - j * Div + Half) * Div + (fi - i * Div + Half);

        public bool Has(int i, int j) => Data.InRange(i, j) && patches.ContainsKey(Data.Index(i, j));
        // a patch at this grid point or one of its 8 neighbours: the cells around it are drawn by the fine mesh
        public bool Near(int i, int j) => Data.InRange(i, j) && near[Data.Index(i, j)] > 0;
        public IEnumerable<int> Keys => patches.Keys;

        // ---- the plain grid at a fine point (bilinear over the grid points, as the chunks draw it) ----
        float Bil(int fi, int fj, Func<int, int, float> at)
        {
            float u = fi / (float)Div, v = fj / (float)Div;
            int i0 = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), j0 = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            float tx = Mathf.Clamp01(u - i0), tz = Mathf.Clamp01(v - j0);
            return Mathf.Lerp(Mathf.Lerp(at(i0, j0), at(i0 + 1, j0), tx), Mathf.Lerp(at(i0, j0 + 1), at(i0 + 1, j0 + 1), tx), tz);
        }
        public float PlainSnow(int fi, int fj) => Mathf.Max(0f, Bil(fi, fj, Data.SnowAt));
        public float GroundF(int fi, int fj) => Bil(fi, fj, Data.GroundAt);
        public float PackedF(int fi, int fj) => Mathf.Min(SnowF(fi, fj), Bil(fi, fj, Data.PackedAt));

        // ---- the fine snow ----
        // snow depth at a fine point: the patch's own where one is, else the plain grid
        public float SnowF(int fi, int fj)
        {
            int i = Owner(fi), j = Owner(fj);
            if (Data.InRange(i, j) && patches.TryGetValue(Data.Index(i, j), out var p)) { Sync(i, j, p); return p.S[Slot(fi, fj, i, j)]; }
            return PlainSnow(fi, fj);
        }
        // the walked top at a fine point (water points never hold a patch: the plain surface there)
        public float SurfaceF(int fi, int fj)
        {
            int i = Owner(fi), j = Owner(fj);
            if (Data.InRange(i, j) && patches.TryGetValue(Data.Index(i, j), out var p)) { Sync(i, j, p); return GroundF(fi, fj) + p.S[Slot(fi, fj, i, j)]; }
            return Bil(fi, fj, Data.SurfaceAt);
        }
        // true if (fi, fj) is inside a patch: its fine surface then
        public bool TryFine(int fi, int fj, out float surface)
        {
            int i = Owner(fi), j = Owner(fj);
            if (Data.InRange(i, j) && patches.TryGetValue(Data.Index(i, j), out var p)) { Sync(i, j, p); surface = GroundF(fi, fj) + p.S[Slot(fi, fj, i, j)]; return true; }
            surface = 0f; return false;
        }

        // GroundData.SurfaceHeight asks: inside a cell drawn fine, the surface bilinear over the 4 fine points around (x, z)
        public bool TryHeight(float x, float z, out float h)
        {
            h = 0f;
            if (patches.Count == 0) return false;
            float u = (x - Data.Origin.x) / Data.Cell, v = (z - Data.Origin.y) / Data.Cell;
            int ci = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), cj = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            if (!Near(ci, cj) && !Near(ci + 1, cj) && !Near(ci, cj + 1) && !Near(ci + 1, cj + 1)) return false;
            float fu = Mathf.Clamp(u * Div, 0f, (Data.Nx - 1) * Div - 0.0001f), fv = Mathf.Clamp(v * Div, 0f, (Data.Nz - 1) * Div - 0.0001f);
            int fi = (int)fu, fj = (int)fv; float tx = fu - fi, tz = fv - fj;
            h = Mathf.Lerp(Mathf.Lerp(SurfaceF(fi, fj), SurfaceF(fi + 1, fj), tx), Mathf.Lerp(SurfaceF(fi, fj + 1), SurfaceF(fi + 1, fj + 1), tx), tz);
            return true;
        }

        // ---- making, writing, dropping ----
        // a patch at grid point (i, j), made from the plain grid if there is none (false: off the grid or on water)
        public bool Ensure(int i, int j)
        {
            if (!Data.InRange(i, j) || Data.HasWater(i, j)) return false;
            int n = Data.Index(i, j);
            if (patches.ContainsKey(n)) return true;
            if (patches.Count >= Cap && !EvictOne()) OverCap++;
            var p = new Patch { Order = ++order };
            float sum = 0f;
            for (int b = -Half; b <= Half; b++) for (int a = -Half; a <= Half; a++)
            {
                float s = PlainSnow(i * Div + a, j * Div + b); p.S[(b + Half) * Div + a + Half] = s; sum += s;
            }
            // the point is the mean: the plain bilinear shape shifted to it (a few mm on untouched snow)
            p.Synced = sum / Points;
            patches[n] = p;
            Sync(i, j, p, true);
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (Data.InRange(i + di, j + dj)) near[Data.Index(i + di, j + dj)]++;
            Changed?.Invoke(i, j);
            return true;
        }

        // the shovel's write: `d` m of snow at fine point (fi, fj) (its patch must exist); the grid point is written by the caller
        // (Dig2's patch field sums its writes and puts the mean on the grid). Returns the change made (never below bare ground).
        public float AddFine(int fi, int fj, float d)
        {
            int i = Owner(fi), j = Owner(fj);
            if (!Data.InRange(i, j) || !patches.TryGetValue(Data.Index(i, j), out var p)) return 0f;
            Sync(i, j, p);
            int k = Slot(fi, fj, i, j); float was = p.S[k];
            p.S[k] = Mathf.Max(0f, was + d);
            float made = p.S[k] - was;
            p.Synced += made / Points; // the grid point will get this from the caller
            Changed?.Invoke(i, j);
            return made;
        }

        // the patch follows the grid point: whatever the grid gained or lost since the last look is spread over the 25 points
        // Holding: a write is under way (the shovel's fine writes, before the grid point gets their mean): no spreading meanwhile
        public bool Holding;
        void Sync(int i, int j, Patch p, bool force = false)
        {
            if (Holding && !force) return;
            float now = Data.SnowAt(i, j), d = now - p.Synced;
            if (Mathf.Abs(d) < 1e-6f) return;
            p.Synced = now;
            if (d > 0f) FillLowest(i, j, p, d * Points); else TakeEven(p, -d * Points);
        }
        // `vol` (in point-metres: m x 25 points) fills the lowest surface first, like water: the pit floor rises flat
        readonly float[] tops = new float[Points]; readonly float[] grounds = new float[Points];
        void FillLowest(int i, int j, Patch p, float vol)
        {
            for (int k = 0; k < Points; k++) { grounds[k] = GroundF(i * Div + k % Div - Half, j * Div + k / Div - Half); tops[k] = grounds[k] + p.S[k]; }
            float lo = float.MaxValue, hi = float.MinValue;
            for (int k = 0; k < Points; k++) { lo = Mathf.Min(lo, tops[k]); hi = Mathf.Max(hi, tops[k]); }
            float full = Filled(hi), level;
            if (full <= vol) level = hi + (vol - full) / Points; // everything flooded: level to the highest, the rest an even layer
            else
            {
                float a = lo, b = hi;
                for (int it = 0; it < 30; it++) { float m = 0.5f * (a + b); if (Filled(m) < vol) a = m; else b = m; }
                level = 0.5f * (a + b);
            }
            float put = 0f;
            for (int k = 0; k < Points; k++) if (tops[k] < level) { float add = level - tops[k]; p.S[k] += add; put += add; }
            // the bisection's last crumbs go on evenly (exact conservation)
            float rest = (vol - put) / Points;
            if (Mathf.Abs(rest) > 0f) for (int k = 0; k < Points; k++) p.S[k] = Mathf.Max(0f, p.S[k] + rest);
            Changed?.Invoke(i, j);
        }
        float Filled(float level) { float v = 0f; for (int k = 0; k < Points; k++) if (tops[k] < level) v += level - tops[k]; return v; }
        // `vol` comes off every point evenly; points that run out of snow hand their share to the rest
        void TakeEven(Patch p, float vol)
        {
            for (int it = 0; it < 6 && vol > 1e-7f; it++)
            {
                int n = 0; for (int k = 0; k < Points; k++) if (p.S[k] > 0f) n++;
                if (n == 0) return;
                float each = vol / n;
                for (int k = 0; k < Points; k++) { if (p.S[k] <= 0f) continue; float t = Mathf.Min(p.S[k], each); p.S[k] -= t; vol -= t; }
            }
        }

        // the most any point of the patch stands off the plain grid surface (0 = flat: it can go)
        public float Relief(int i, int j)
        {
            if (!Data.InRange(i, j) || !patches.TryGetValue(Data.Index(i, j), out var p)) return 0f;
            Sync(i, j, p); float worst = 0f;
            for (int b = -Half; b <= Half; b++) for (int a = -Half; a <= Half; a++)
                worst = Mathf.Max(worst, Mathf.Abs(p.S[(b + Half) * Div + a + Half] - PlainSnow(i * Div + a, j * Div + b)));
            return worst;
        }

        public void Remove(int i, int j)
        {
            if (!Data.InRange(i, j) || !patches.Remove(Data.Index(i, j))) return;
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (Data.InRange(i + di, j + dj)) near[Data.Index(i + di, j + dj)]--;
            Changed?.Invoke(i, j);
        }

        // a few patches a call: drop the flat ones (the rig calls it every frame)
        readonly List<int> scan = new List<int>(); int scanAt;
        public int Tick(int perCall = 8)
        {
            if (patches.Count == 0) return 0;
            if (scanAt >= scan.Count) { scan.Clear(); scan.AddRange(patches.Keys); scanAt = 0; }
            int dropped = 0;
            for (int c = 0; c < perCall && scanAt < scan.Count; c++, scanAt++)
            {
                int n = scan[scanAt]; if (!patches.ContainsKey(n)) continue;
                int i = n % Data.Nx, j = n / Data.Nx;
                if (Relief(i, j) < DropBelowM) { Remove(i, j); Dropped++; dropped++; }
            }
            return dropped;
        }

        // the cap: flatten the oldest patch that may go (false = every patch is kept)
        bool EvictOne()
        {
            int best = -1; long bestOrder = long.MaxValue;
            foreach (var kv in patches)
            {
                if (kv.Value.Order >= bestOrder) continue;
                int i = kv.Key % Data.Nx, j = kv.Key / Data.Nx;
                var at = new Vector2(Data.Origin.x + i * Data.Cell, Data.Origin.y + j * Data.Cell);
                if (Warm(at) || (Keep != null && Keep(at))) continue;
                best = kv.Key; bestOrder = kv.Value.Order;
            }
            if (best < 0) return false;
            Remove(best % Data.Nx, best / Data.Nx); Evicted++;
            return true;
        }

        // ---- living fires (FireView marks where it draws a burning fire; a patch within WarmR of one is never flattened) ----
        public const float WarmR = 2.5f, WarmHoldS = 3f;
        static readonly List<(Vector2 at, float until)> warm = new List<(Vector2, float)>();
        public static void MarkWarm(Vector3 at)
        {
            float now = Time.realtimeSinceStartup, until = now + WarmHoldS; var xz = new Vector2(at.x, at.z);
            for (int k = warm.Count - 1; k >= 0; k--)
            {
                if (warm[k].until < now) { warm.RemoveAt(k); continue; }
                if ((warm[k].at - xz).sqrMagnitude < 0.04f) { warm[k] = (xz, until); return; }
            }
            if (warm.Count < 64) warm.Add((xz, until));
        }
        public static bool Warm(Vector2 at)
        {
            float now = Time.realtimeSinceStartup;
            foreach (var w in warm) if (w.until >= now && (w.at - at).sqrMagnitude <= WarmR * WarmR) return true;
            return false;
        }
        public static void ClearWarm() => warm.Clear();

        // ---- saves: per patch the grid index and its 25 depths, with the format's version ----
        public const int SaveVersion = 1;
        [Serializable] public struct Saved { public int N; public float[] S; }
        public List<Saved> Save()
        {
            var l = new List<Saved>(patches.Count);
            foreach (var kv in patches) { int i = kv.Key % Data.Nx, j = kv.Key / Data.Nx; Sync(i, j, kv.Value); l.Add(new Saved { N = kv.Key, S = (float[])kv.Value.S.Clone() }); }
            return l;
        }
        // load after the grid's snow is loaded: each patch is shifted so its mean is the grid point (the grid wins)
        public void Load(List<Saved> l, int version)
        {
            foreach (var n in new List<int>(patches.Keys)) Remove(n % Data.Nx, n / Data.Nx);
            if (l == null || version != SaveVersion) return;
            foreach (var s in l)
            {
                if (s.S == null || s.S.Length != Points || s.N < 0 || s.N >= Data.Nx * Data.Nz) continue;
                int i = s.N % Data.Nx, j = s.N / Data.Nx;
                if (!Ensure(i, j)) continue;
                var p = patches[s.N]; float sum = 0f;
                for (int k = 0; k < Points; k++) { p.S[k] = Mathf.Max(0f, s.S[k]); sum += p.S[k]; }
                p.Synced = sum / Points; Sync(i, j, p);
                Changed?.Invoke(i, j);
            }
        }

        // ---- checks ----
        // the patch's mean and the grid point (they must agree after Sync)
        public float Mean(int i, int j)
        {
            if (!Data.InRange(i, j) || !patches.TryGetValue(Data.Index(i, j), out var p)) return Data.InRange(i, j) ? Data.SnowAt(i, j) : 0f;
            Sync(i, j, p); float s = 0f; for (int k = 0; k < Points; k++) s += p.S[k]; return s / Points;
        }
        public long Bytes => patches.Count * (Points * 4 + 16 + 40) + near.Length;
    }
}
