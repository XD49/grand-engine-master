using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    public struct FieldPoint { public long Key; public float X, Z; }

    // A height field the tools work on: the land grid itself (A, B) or the fine layer (C, and the snow everywhere).
    // Points are keyed by two ints (packed in a long) so one set of rules runs on any grid.
    public interface IDigField
    {
        float Spacing { get; }
        void Near(Vector2 c, float r, List<FieldPoint> into); // every point within r of c
        bool Valid(long k);
        long Step(long k, int da, int db);
        Vector2 Position(long k);
        float Ground(long k);
        float BaseGround(long k);
        float Snow(long k);
        GroundKind Kind(long k);
        void AddGround(long k, float d);
        void AddSnow(long k, float d);
        bool Edited(long k);
    }

    public static class FieldKey
    {
        public static long Of(int a, int b) => ((long)a << 32) | (uint)b;
        public static int A(long k) => (int)(k >> 32);
        public static int B(long k) => (int)(uint)(k & 0xffffffffL);
    }

    // The land grid as a field (options A and B dig it directly).
    // LEVEL-PACK: a snow field that knows loose from packed snow (the one grid). Fields without it (the old fine benches) keep the
    // old level rule (the snow is thrown aside).
    public interface IPackField
    {
        float Loose(long k);
        float Packed(long k);
        void ShiftSnow(long k, float dLoose, float dPacked);
    }

    public sealed class CoarseField : IDigField, IPackField
    {
        readonly GroundData d;
        public CoarseField(GroundData data) { d = data; }
        public float Spacing => d.Cell;
        public void Near(Vector2 c, float r, List<FieldPoint> into)
        {
            into.Clear();
            int i0 = Mathf.Max(0, Mathf.FloorToInt((c.x - r - d.Origin.x) / d.Cell)), i1 = Mathf.Min(d.Nx - 1, Mathf.CeilToInt((c.x + r - d.Origin.x) / d.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((c.y - r - d.Origin.y) / d.Cell)), j1 = Mathf.Min(d.Nz - 1, Mathf.CeilToInt((c.y + r - d.Origin.y) / d.Cell));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float x = d.Origin.x + i * d.Cell, z = d.Origin.y + j * d.Cell, dx = x - c.x, dz = z - c.y;
                if (dx * dx + dz * dz <= r * r) into.Add(new FieldPoint { Key = FieldKey.Of(i, j), X = x, Z = z });
            }
        }
        public bool Valid(long k) => d.InRange(FieldKey.A(k), FieldKey.B(k));
        public long Step(long k, int da, int db) => FieldKey.Of(FieldKey.A(k) + da, FieldKey.B(k) + db);
        public Vector2 Position(long k) => new Vector2(d.Origin.x + FieldKey.A(k) * d.Cell, d.Origin.y + FieldKey.B(k) * d.Cell);
        public float Ground(long k) => d.GroundAt(FieldKey.A(k), FieldKey.B(k));
        public float BaseGround(long k) => d.BaseGroundAt(FieldKey.A(k), FieldKey.B(k));
        public float Snow(long k) => d.SnowAt(FieldKey.A(k), FieldKey.B(k));
        public GroundKind Kind(long k) => d.KindAt(FieldKey.A(k), FieldKey.B(k));
        public void AddGround(long k, float v) => d.ChangeGround(FieldKey.A(k), FieldKey.B(k), v);
        public void AddSnow(long k, float v) => d.ChangeSnow(FieldKey.A(k), FieldKey.B(k), v);
        public bool Edited(long k) => d.EditAt(FieldKey.A(k), FieldKey.B(k)).Ground != 0f;
        public float Loose(long k) => d.LooseAt(FieldKey.A(k), FieldKey.B(k));
        public float Packed(long k) => d.PackedAt(FieldKey.A(k), FieldKey.B(k));
        public void ShiftSnow(long k, float dLoose, float dPacked) => d.ShiftSnow(FieldKey.A(k), FieldKey.B(k), dLoose, dPacked);
    }

    // The fine edit layer: a grid Div times finer than the land grid that exists only where something was edited (a sparse
    // dictionary, the same idea as SnowPrints). Every fine point stores what was changed there: G = metres of ground added
    // (only when OwnsGround, option C) and S = metres of snow added. Untouched fine points read the land grid's GENERATED values,
    // bilinear, so an edit is always relative to the world as made.
    //  - The snow tools write S in every option: the shovel's crisp cut and its heap.
    //  - In C the ground tools write G too; in A/B they change the land grid (CoarseField) and the fine layer draws that bilinear.
    // After a tool has written, Commit() writes a coarse summary into the land grid so everything that reads the grid (the walker's
    // snow, saves of A/B, other systems) stays right: the snow = the average of the fine snow around a grid point; the ground (C) =
    // the LOWEST fine ground around it, so the land mesh, hidden under the fine mesh where it was edited, can never poke through it.
    // Land points next to an edit are hidden (GroundChunks.HideUnder) and the fine mesh (FineMesh) draws those cells instead.
    public sealed class FineGround
    {
        public readonly GroundData Data;
        public readonly int Div;
        public readonly bool OwnsGround;
        public float Fine => Data.Cell / Div;
        public readonly IDigField GroundField, SnowField;

        struct P { public float G, S; }
        readonly Dictionary<long, P> pts = new Dictionary<long, P>();
        readonly HashSet<int> hidden = new HashSet<int>();
        readonly HashSet<long> touched = new HashSet<long>();
        public int Points => pts.Count;
        public int HiddenCount => hidden.Count;
        public event Action<int, int> HiddenAdded;              // a land point is now drawn by the fine mesh
        public event Action<int, int, int, int> Changed;        // fine box (fi0, fj0, fi1, fj1) changed at the last Commit

        public FineGround(GroundData data, int div, bool ownsGround)
        {
            Data = data; Div = Mathf.Max(1, div); OwnsGround = ownsGround;
            var view = new FineView(this);
            SnowField = view; GroundField = ownsGround ? (IDigField)view : new CoarseField(data);
        }

        // S0-SNOW-MERGE (Survival_One): no fine layer at all. Both tools work on the land grid itself, so the snow they move is the
        // one snow layer in GroundData (loose first, then packed) and there is no second copy. Nothing is ever stored here, so no
        // land point is hidden, the queries fall through to the grid and Commit() writes nothing.
        public readonly bool OnGrid;
        public static FineGround OnTheGrid(GroundData data) => new FineGround(data);
        FineGround(GroundData data)
        {
            Data = data; Div = 1; OwnsGround = false; OnGrid = true;
            var coarse = new CoarseField(data);
            SnowField = coarse; GroundField = coarse;
        }

        public static long Key(int fi, int fj) => FieldKey.Of(fi, fj);
        public int MaxFi => (Data.Nx - 1) * Div;
        public int MaxFj => (Data.Nz - 1) * Div;
        public bool InRange(int fi, int fj) => fi >= 0 && fj >= 0 && fi <= MaxFi && fj <= MaxFj;

        // ---- heights ----
        // bilinear over the land grid at a fine point: 0 = generated ground, 1 = current ground, 2 = generated snow
        float Bil(int fi, int fj, int what)
        {
            int i0 = Mathf.Clamp(fi / Div, 0, Data.Nx - 2), j0 = Mathf.Clamp(fj / Div, 0, Data.Nz - 2);
            float tx = Mathf.Clamp01(fi / (float)Div - i0), tz = Mathf.Clamp01(fj / (float)Div - j0);
            float a = At(i0, j0, what), b = At(i0 + 1, j0, what), c = At(i0, j0 + 1, what), d = At(i0 + 1, j0 + 1, what);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), tz);
        }
        float At(int i, int j, int what) => what == 0 ? Data.BaseGroundAt(i, j) : what == 1 ? Data.GroundAt(i, j) : Data.BaseSnowAt(i, j);

        public float BaseGroundF(int fi, int fj) => Bil(fi, fj, 0);
        public float GroundF(int fi, int fj)
        {
            if (!OwnsGround) return Bil(fi, fj, 1);
            float g = Bil(fi, fj, 0);
            return pts.TryGetValue(Key(fi, fj), out var p) ? g + p.G : g;
        }
        public float SnowF(int fi, int fj)
        {
            float s = Bil(fi, fj, 2);
            if (pts.TryGetValue(Key(fi, fj), out var p)) s += p.S;
            return Mathf.Max(0f, s);
        }
        public float SurfaceF(int fi, int fj) => GroundF(fi, fj) + SnowF(fi, fj);
        public bool Edited(int fi, int fj) => pts.ContainsKey(Key(fi, fj));
        public GroundKind KindF(int fi, int fj)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(fi / (float)Div), 0, Data.Nx - 1), j = Mathf.Clamp(Mathf.RoundToInt(fj / (float)Div), 0, Data.Nz - 1);
            return Data.KindAt(i, j);
        }

        // ---- the land points the fine mesh draws instead ----
        public bool IsHidden(int i, int j) => Data.InRange(i, j) && hidden.Contains(Data.Index(i, j));
        // a land cell (its lower-left point i, j) is drawn fine if any of its corners is hidden
        public bool CellDrawn(int i, int j) => IsHidden(i, j) || IsHidden(i + 1, j) || IsHidden(i, j + 1) || IsHidden(i + 1, j + 1);

        // ---- world queries (the walker, the camera, the aim ring) ----
        public float SurfaceHeight(float x, float z) => Query(x, z, 0);
        public float GroundHeight(float x, float z) => Query(x, z, 1);
        public float SnowDepth(float x, float z) => Mathf.Max(0f, SurfaceHeight(x, z) - GroundHeight(x, z));
        float Query(float x, float z, int what)
        {
            float u = (x - Data.Origin.x) / Data.Cell, v = (z - Data.Origin.y) / Data.Cell;
            int ci = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), cj = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            if (!CellDrawn(ci, cj)) return what == 0 ? Data.SurfaceHeight(x, z) : Data.GroundHeight(x, z);
            float fu = Mathf.Clamp((x - Data.Origin.x) / Fine, 0f, MaxFi - 0.0001f), fv = Mathf.Clamp((z - Data.Origin.y) / Fine, 0f, MaxFj - 0.0001f);
            int fi = (int)fu, fj = (int)fv; float tx = fu - fi, tz = fv - fj;
            float H(int a, int b) => what == 0 ? SurfaceF(a, b) : GroundF(a, b);
            return Mathf.Lerp(Mathf.Lerp(H(fi, fj), H(fi + 1, fj), tx), Mathf.Lerp(H(fi, fj + 1), H(fi + 1, fj + 1), tx), tz);
        }

        // ---- edits ----
        public void AddG(int fi, int fj, float d)
        {
            if (!OwnsGround || d == 0f || !InRange(fi, fj)) return;
            var k = Key(fi, fj); pts.TryGetValue(k, out var p); p.G += d; Store(fi, fj, k, p);
        }
        public void AddS(int fi, int fj, float d)
        {
            if (d == 0f || !InRange(fi, fj)) return;
            var k = Key(fi, fj); pts.TryGetValue(k, out var p);
            p.S = Mathf.Max(p.S + d, -Bil(fi, fj, 2)); // never less snow than none
            Store(fi, fj, k, p);
        }
        void Store(int fi, int fj, long k, P p)
        {
            bool had = pts.ContainsKey(k);
            pts[k] = p; touched.Add(k);
            if (had) return;
            // every corner of every land cell this fine point touches is drawn by the fine mesh from now on (as SnowPrints)
            int ci0 = fi / Div, cj0 = fj / Div;
            int ciA = fi % Div == 0 ? ci0 - 1 : ci0, cjA = fj % Div == 0 ? cj0 - 1 : cj0;
            for (int cj = cjA; cj <= cj0; cj++) for (int ci = ciA; ci <= ci0; ci++)
                for (int dj = 0; dj <= 1; dj++) for (int di = 0; di <= 1; di++)
                {
                    int i = ci + di, j = cj + dj; if (!Data.InRange(i, j)) continue;
                    if (hidden.Add(Data.Index(i, j))) HiddenAdded?.Invoke(i, j);
                }
        }

        // write the coarse summary of what changed into the land grid; returns the land points written
        readonly HashSet<int> affected = new HashSet<int>();
        public int Commit()
        {
            if (touched.Count == 0) return 0;
            affected.Clear();
            int fi0 = int.MaxValue, fj0 = int.MaxValue, fi1 = int.MinValue, fj1 = int.MinValue;
            foreach (var k in touched)
            {
                int fi = FieldKey.A(k), fj = FieldKey.B(k);
                fi0 = Mathf.Min(fi0, fi); fj0 = Mathf.Min(fj0, fj); fi1 = Mathf.Max(fi1, fi); fj1 = Mathf.Max(fj1, fj);
                // land points whose neighbourhood (the cells around them) holds this fine point
                int ia = Mathf.CeilToInt(fi / (float)Div) - 1, ib = fi / Div + 1, ja = Mathf.CeilToInt(fj / (float)Div) - 1, jb = fj / Div + 1;
                for (int j = ja; j <= jb; j++) for (int i = ia; i <= ib; i++) if (Data.InRange(i, j)) affected.Add(Data.Index(i, j));
            }
            touched.Clear();
            int written = 0, half = Div / 2;
            foreach (var n in affected)
            {
                int i = n % Data.Nx, j = n / Data.Nx;
                // snow: the average over the fine points within half a cell
                float sum = 0f; int cnt = 0;
                for (int b = j * Div - half; b <= j * Div + half; b++) for (int a = i * Div - half; a <= i * Div + half; a++)
                {
                    if (!InRange(a, b)) continue; cnt++;
                    if (pts.TryGetValue(Key(a, b), out var p)) sum += p.S;
                }
                var e = Data.EditAt(i, j); var was = e;
                e.Snow = cnt > 0 ? sum / cnt : 0f;
                if (OwnsGround)
                {
                    // ground: the lowest fine ground over the land cells around the point (keeps the hidden land under the fine mesh)
                    float lo = 0f;
                    for (int b = (j - 1) * Div; b <= (j + 1) * Div; b++) for (int a = (i - 1) * Div; a <= (i + 1) * Div; a++)
                        if (pts.TryGetValue(Key(a, b), out var p) && p.G < lo) lo = p.G;
                    e.Ground = lo;
                }
                if (Mathf.Abs(e.Snow - was.Snow) > 1e-6f || Mathf.Abs(e.Ground - was.Ground) > 1e-6f) { Data.SetEdit(i, j, e); written++; }
            }
            Changed?.Invoke(fi0, fj0, fi1, fj1);
            return written;
        }

        // ---- saves (the measures read it) ----
        public void ForEach(Action<long, float, float> f) { foreach (var kv in pts) f(kv.Key, kv.Value.G, kv.Value.S); }

        // ---- the fine field (C's ground, and the snow everywhere) ----
        sealed class FineView : IDigField
        {
            readonly FineGround f;
            public FineView(FineGround fine) { f = fine; }
            public float Spacing => f.Fine;
            public void Near(Vector2 c, float r, List<FieldPoint> into)
            {
                into.Clear(); var o = f.Data.Origin; float s = f.Fine;
                int a0 = Mathf.Max(0, Mathf.FloorToInt((c.x - r - o.x) / s)), a1 = Mathf.Min(f.MaxFi, Mathf.CeilToInt((c.x + r - o.x) / s));
                int b0 = Mathf.Max(0, Mathf.FloorToInt((c.y - r - o.y) / s)), b1 = Mathf.Min(f.MaxFj, Mathf.CeilToInt((c.y + r - o.y) / s));
                for (int b = b0; b <= b1; b++) for (int a = a0; a <= a1; a++)
                {
                    float x = o.x + a * s, z = o.y + b * s, dx = x - c.x, dz = z - c.y;
                    if (dx * dx + dz * dz <= r * r) into.Add(new FieldPoint { Key = Key(a, b), X = x, Z = z });
                }
            }
            public bool Valid(long k) => f.InRange(FieldKey.A(k), FieldKey.B(k));
            public long Step(long k, int da, int db) => Key(FieldKey.A(k) + da, FieldKey.B(k) + db);
            public Vector2 Position(long k) => new Vector2(f.Data.Origin.x + FieldKey.A(k) * f.Fine, f.Data.Origin.y + FieldKey.B(k) * f.Fine);
            public float Ground(long k) => f.GroundF(FieldKey.A(k), FieldKey.B(k));
            public float BaseGround(long k) => f.BaseGroundF(FieldKey.A(k), FieldKey.B(k));
            public float Snow(long k) => f.SnowF(FieldKey.A(k), FieldKey.B(k));
            public GroundKind Kind(long k) => f.KindF(FieldKey.A(k), FieldKey.B(k));
            public void AddGround(long k, float d) => f.AddG(FieldKey.A(k), FieldKey.B(k), d);
            public void AddSnow(long k, float d) => f.AddS(FieldKey.A(k), FieldKey.B(k), d);
            public bool Edited(long k) => f.pts.TryGetValue(k, out var p) && p.G != 0f;
        }
    }

    // What the walker asks of the ground in this scene: the fine layer where it draws, the land grid elsewhere.
    public sealed class Dig2Ground : IGroundQuery
    {
        readonly FineGround f;
        public Dig2Ground(FineGround fine) { f = fine; }
        public bool Contains(float x, float z) => f.Data.Contains(x, z);
        public float GroundHeight(float x, float z) => f.GroundHeight(x, z);
        public float SurfaceHeight(float x, float z) => f.SurfaceHeight(x, z);
        public float SnowDepth(float x, float z) => f.SnowDepth(x, z);
        public GroundKind Kind(float x, float z) => f.Data.Kind(x, z);
    }
}
