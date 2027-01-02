using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // What the hard ground is made of. Snow is NOT a kind: it is its own layer on top.
    public enum GroundKind : byte { FrozenSoil = 0, Rock = 1, Rubble = 2, Ice = 3, TornEarth = 4 } // TornEarth (crash rebuild 5b, Lead 12-29): frozen soil in every rule, only its colour differs; laid only where a landmark's stamps mark torn ground

    // What the walker and other movers ask of the ground: one grid (GroundData) or a streamed world answers it.
    public interface IGroundQuery
    {
        bool Contains(float x, float z);
        float GroundHeight(float x, float z);
        float SurfaceHeight(float x, float z);
        float SnowDepth(float x, float z);
        GroundKind Kind(float x, float z);
    }

    // BIOME-1: a ground with open water on it (you wade through it: Walker slows by its depth)
    public interface IWaterGround
    {
        float WaterDepth(float x, float z);
        /// <summary>WATER-1: the height of the open water's surface here; false = no open water (dry, or ice that carries)</summary>
        bool WaterLevel(float x, float z, out float level);
    }

    // S0-MOVE-2: a ground that also knows what will hold a body up. Firm = ground + packed snow (+ walkable lake ice);
    // loose = the snow on top of that, which legs sink into. A walker that opts in (Walker.SinkInLooseSnow) stands on FirmHeight.
    public interface IFirmGround : IGroundQuery
    {
        float FirmHeight(float x, float z);
        float LooseDepth(float x, float z);
    }

    // S0-MOVE-3: a ground whose grid points can be read and changed one by one: one grid (local indices) or a streamed world
    // (global indices, the change kept for its save). The movers' packing (MovePack) writes through this, so a path packed in
    // the world is in the world's save.
    public interface IPointGround : IFirmGround
    {
        float PointCell { get; }
        bool NearestPoint(float x, float z, out int gx, out int gz);
        Vector2 PointPosition(int gx, int gz);
        float PointLoose(int gx, int gz);
        float PointPacked(int gx, int gz);
        float PointPressed(int gx, int gz); // packed by walking, over the generated crust (CRUSTWALK)
        CellEdit PointEdit(int gx, int gz);
        void SetPointEdit(int gx, int gz, CellEdit e);
    }

    // The player's change to one cell, kept apart from what the generator made (saves store only these).
    [Serializable]
    public struct CellEdit
    {
        public float Ground; // metres added to the ground height (negative = dug)
        public float Snow;   // metres added to the snow depth (negative = cleared); GroundData: now - generated, never below zero snow
        public float Ice;    // metres added to the ice thickness (negative = broken)
        public float Packed; // metres of the snow here that are packed firm (trodden); never more than the snow (S0-MOVE-2; in world saves since S0-MOVE-3)
        public bool IsEmpty => Ground == 0f && Snow == 0f && Ice == 0f && Packed == 0f;
    }

    // A grid of ground cells. Each sample point (i, j) sits at Origin + (i, j) * Cell in world x, z and carries:
    // ground height, ground kind and ice thickness from the generator, plus a separate sparse layer of the player's ground/ice edits.
    // S0-SNOW-MERGE step 1: the snow is ONE dense layer per point, two numbers in metres: Loose (soft, on top) and Packed (firm,
    // under it). Snow depth = Loose + Packed. New snow is always loose; taking snow away takes loose first, then packed; packing
    // turns loose into packed. Feet, shovel, snowfall and drift all write this one layer. The generated depth is kept apart
    // (BaseSnowAt) so EditAt/Edits can still report the snow change as CellEdit.Snow/Packed (saves, tests, debug).
    // A point may also hold still water (a lake) at a level above its ground: with ice at least MinWalkIce thick the walked surface
    // is the ice top (the water level); without it the surface is the lake bed (you fall in).
    // Heights are real world y. Between sample points the heights are bilinear; kind is the nearest point.
    public sealed class GroundData : IPointGround, IWaterGround
    {
        public const float MinWalkIce = 0.05f;
        public const float NoWater = -1e6f;
        const float SnowEps = 1e-5f; // a snow change smaller than this is "no change" in the edit view
        public readonly float Cell;
        public readonly int Nx, Nz;
        public Vector2 Origin { get; private set; } // ONE-WORLD-1 1b: moves with Shift (fixed world coordinates)

        readonly float[] ground, snowGen, ice, water;
        readonly float[] packedGen; // the generator's packed base (PACKED-BASE: born snow's wind-packed crust); part of snowGen, not an edit
        readonly float[] loose, packed; // the one snow layer (S0-SNOW-MERGE)
        readonly GroundKind[] kind;
        readonly Dictionary<int, CellEdit> groundEdits = new Dictionary<int, CellEdit>(); // Ground and Ice only
        readonly EditView view;

        // (i, j) of a cell whose effective values changed through an edit
        public event Action<int, int> CellChanged;

        public GroundData(Vector2 origin, int nx, int nz, float cell)
        {
            if (nx < 2 || nz < 2) throw new ArgumentException("a ground grid needs at least 2 x 2 points");
            if (cell <= 0f) throw new ArgumentException("cell size must be positive");
            Origin = origin; Nx = nx; Nz = nz; Cell = cell;
            int n = nx * nz;
            ground = new float[n]; snowGen = new float[n]; packedGen = new float[n]; ice = new float[n]; kind = new GroundKind[n];
            loose = new float[n]; packed = new float[n];
            water = new float[n]; for (int k = 0; k < n; k++) water[k] = NoWater;
            view = new EditView(this);
        }

        public float SizeX => (Nx - 1) * Cell;
        public float SizeZ => (Nz - 1) * Cell;
        public int Index(int i, int j) => j * Nx + i;
        public bool InRange(int i, int j) => i >= 0 && j >= 0 && i < Nx && j < Nz;
        public Vector3 PointAt(int i, int j) => new Vector3(Origin.x + i * Cell, SurfaceAt(i, j), Origin.y + j * Cell);

        // ---- the generator writes the base layer (the snow starts all loose) ----
        public void SetGenerated(int i, int j, float groundY, float snowDepth, GroundKind k, float iceThickness = 0f)
        {
            int n = Index(i, j); ground[n] = groundY; kind[n] = k; ice[n] = Mathf.Max(0f, iceThickness);
            float s = Mathf.Max(0f, snowDepth); snowGen[n] = s; loose[n] = s; packed[n] = 0f; packedGen[n] = 0f;
        }
        // B2 walk (the shift frame's fill): a block of points as SetGenerated sets them, whole rows at a time; arrays w x h, row
        // by row (no water: the caller sets it where there is some)
        public void SetGeneratedBlock(int i0, int j0, int w, int h, float[] groundY, GroundKind[] k, float[] snowDepth, float[] iceThickness)
        {
            for (int j = 0; j < h; j++)
            {
                int n = Index(i0, j0 + j), s = j * w;
                Array.Copy(groundY, s, ground, n, w); Array.Copy(k, s, kind, n, w); Array.Copy(iceThickness, s, ice, n, w);
                Array.Copy(snowDepth, s, snowGen, n, w); Array.Copy(snowDepth, s, loose, n, w);
                Array.Clear(packed, n, w); Array.Clear(packedGen, n, w);
            }
        }
        // PACKED-BASE: after SetGenerated, this much of the generated snow is a packed base (clamped to the snow); it is what the
        // generator made, so it is not an edit, and ClearEdits / an empty snow edit go back to it
        public void SetGeneratedPacked(int i, int j, float packedDepth)
        {
            int n = Index(i, j); float p = Mathf.Clamp(packedDepth, 0f, snowGen[n]);
            packedGen[n] = p; packed[n] = p; loose[n] = snowGen[n] - p;
        }

        // ---- per point ----
        public float GroundAt(int i, int j) { int n = Index(i, j); float g = land == null ? ground[n] : ground[n] + land[n]; return groundEdits.TryGetValue(n, out var e) ? g + e.Ground : g; }
        // GROUND-PRESS-1: how far a foundation has pressed the land up or down at a point. Worked out anew from the standing blocks by who
        // writes it (Loop/Grid/LandPress), so it is never in a page, a save or an edit. Null while nothing is pressed.
        float[] land;
        public float LandAt(int i, int j) => land == null ? 0f : land[Index(i, j)];
        /// <summary>The ground before any digging: the seed's, moved by a foundation. A hole's depth and a heap's height count from here</summary>
        public float LandGroundAt(int i, int j) => BaseGroundAt(i, j) + LandAt(i, j);
        /// <summary>Whoever writes it calls MarkSnowChanged on the area</summary>
        public void SetLand(int i, int j, float offset) { if (land == null) { if (offset == 0f) return; land = new float[ground.Length]; } land[Index(i, j)] = offset; }
        public float SnowAt(int i, int j) { int n = Index(i, j); return loose[n] + packed[n]; }
        public float IceAt(int i, int j) { int n = Index(i, j); return Mathf.Max(0f, groundEdits.TryGetValue(n, out var e) ? ice[n] + e.Ice : ice[n]); }
        public void SetWater(int i, int j, float level) => water[Index(i, j)] = level;
        public float WaterAt(int i, int j) => water[Index(i, j)];
        public bool HasWater(int i, int j) { float w = water[Index(i, j)]; return w > GroundAt(i, j); }
        // BIOME-1: a point the generator gave open water (by index; snow keeps off it)
        // open water here (BIOME-1: frozen-over water is not: snow lies on it, you walk on it)
        public bool WaterPoint(int n) => water[n] != NoWater && ice[n] < MinWalkIce;
        // the water's depth over the ground at (i, j), m (0 when dry or iced over)
        public float WaterDepthAt(int i, int j) { float w = water[Index(i, j)]; if (w == NoWater || IceAt(i, j) >= MinWalkIce) return 0f; return Mathf.Max(0f, w - GroundAt(i, j)); }
        // the walked top: ice top over water when the ice holds, the lake bed when it is open, else ground + snow
        public float SurfaceAt(int i, int j)
        {
            float g = GroundAt(i, j), w = water[Index(i, j)];
            if (w > g) return IceAt(i, j) >= MinWalkIce ? w + SnowAt(i, j) : g;
            return g + SnowAt(i, j);
        }
        // packed (firm) and loose snow: packed is the bottom part of the snow, loose the rest on top
        public float PackedAt(int i, int j) => packed[Index(i, j)];
        public float LooseAt(int i, int j) => loose[Index(i, j)];
        // what holds a body up: the surface minus the loose snow (open water: the lake bed, as SurfaceAt)
        public float FirmAt(int i, int j)
        {
            float g = GroundAt(i, j), w = water[Index(i, j)];
            if (w > g && IceAt(i, j) < MinWalkIce) return g;
            return SurfaceAt(i, j) - LooseAt(i, j);
        }
        public GroundKind KindAt(int i, int j) => kind[Index(i, j)];
        public float BaseGroundAt(int i, int j) => ground[Index(i, j)];
        public float BaseSnowAt(int i, int j) => snowGen[Index(i, j)];
        public float BasePackedAt(int i, int j) => packedGen[Index(i, j)];
        // packing over the generated crust: what feet (or a shovel) pressed. The born crust is not a print, so its surface is not squeezed
        public float PressedAt(int i, int j) { int n = Index(i, j); return Mathf.Max(0f, packed[n] - packedGen[n]); }
        public float BaseIceAt(int i, int j) => ice[Index(i, j)];

        // ---- the snow layer: every write goes through here (one event per point) ----
        // add new snow (loose, on top); negative takes loose first, then packed. Returns metres actually added (< 0 when taken).
        public float AddSnow(int i, int j, float delta)
        {
            if (!InRange(i, j) || delta == 0f) return 0f;
            int n = Index(i, j); float was = loose[n] + packed[n];
            SnowDelta(n, delta);
            if (delta < 0f) SnowTaken?.Invoke(i, j, was - loose[n] - packed[n]);
            CellChanged?.Invoke(i, j);
            return loose[n] + packed[n] - was;
        }
        public event Action<int, int, float> SnowTaken; // SOOT-1: snow dug away at a point, m (what lies on it goes with it). Not for melt, drift or footprints
        // PERF-1: AddSnow without the event, for bulk rules that mark their box once after (the fire's melt). Returns the change.
        public float AddSnowQuiet(int i, int j, float delta)
        {
            if (!InRange(i, j) || delta == 0f) return 0f;
            int n = Index(i, j); float was = loose[n] + packed[n];
            SnowDelta(n, delta);
            return loose[n] + packed[n] - was;
        }
        // press `take` m of loose snow into packed snow `keep` x as thick (0..1; 1 = no squeeze). Returns m of loose pressed.
        public float PackSnow(int i, int j, float take, float keep)
        {
            if (!InRange(i, j) || take <= 0f) return 0f;
            int n = Index(i, j); take = Mathf.Min(take, loose[n]); if (take <= 0f) return 0f;
            loose[n] -= take; packed[n] += take * Mathf.Clamp01(keep);
            CellChanged?.Invoke(i, j);
            return take;
        }
        // LEVEL-PACK: change both parts at once by deltas (the level tool packs loose snow in place and evens the packed snow
        // across its patch); each part is kept >= 0. One event.
        public void ShiftSnow(int i, int j, float dLoose, float dPacked)
        {
            if (!InRange(i, j) || (dLoose == 0f && dPacked == 0f)) return;
            int n = Index(i, j); loose[n] = Mathf.Max(0f, loose[n] + dLoose); packed[n] = Mathf.Max(0f, packed[n] + dPacked);
            CellChanged?.Invoke(i, j);
        }
        // set both parts at once (the saves, the debug tools)
        public void SetSnow(int i, int j, float looseM, float packedM)
        {
            if (!InRange(i, j)) return;
            int n = Index(i, j); loose[n] = Mathf.Max(0f, looseM); packed[n] = Mathf.Max(0f, packedM);
            CellChanged?.Invoke(i, j);
        }
        // WORLD-DRIFT: the generated LOOSE snow at point n is now genLoose (the slow world drift moved it). The packed crust stays;
        // a player's change here is kept (it moves by the same amount). No event: the caller marks the area. True if it changed.
        public bool RegenerateLoose(int n, float genLoose, float minStep = 0f)
        {
            float d = Mathf.Max(0f, genLoose) - (snowGen[n] - packedGen[n]);
            if (d == 0f || Mathf.Abs(d) < minStep) return false;
            snowGen[n] += d; loose[n] = Mathf.Max(0f, loose[n] + d); return true;
        }
        public float GeneratedLooseAt(int n) => snowGen[n] - packedGen[n];
        // the raw layer, for bulk rules on a region (drift, born-drifted). Whoever writes it calls MarkSnowChanged on the area.
        public float[] LooseLayer => loose;
        public float[] PackedLayer => packed;
        public float[] BasePackedLayer => packedGen; // the generated crust (read only): packed snow that is not an edit
        // A box changed at once: RegionChanged once (listeners that handle boxes), then CellChanged per point with InRegionMark set
        // (a box-aware listener skips those). Cheap for the chunks even when a drift step marks thousands of points.
        public void MarkSnowChanged(int i0, int j0, int i1, int j1)
        {
            i0 = Mathf.Max(0, i0); j0 = Mathf.Max(0, j0); i1 = Mathf.Min(Nx - 1, i1); j1 = Mathf.Min(Nz - 1, j1);
            if (i1 < i0 || j1 < j0) return;
            RegionChanged?.Invoke(i0, j0, i1, j1);
            if (CellChanged == null) return;
            InRegionMark = true;
            try { for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) CellChanged(i, j); }
            finally { InRegionMark = false; }
        }
        public event Action<int, int, int, int> RegionChanged;
        public bool InRegionMark { get; private set; }
        void SnowDelta(int n, float delta)
        {
            if (delta > 0f) { loose[n] += delta; return; }
            float take = -delta, fromLoose = Mathf.Min(loose[n], take);
            loose[n] -= fromLoose; take -= fromLoose;
            if (take > 0f) packed[n] = Mathf.Max(0f, packed[n] - take);
        }

        // ---- the player's changes, as one CellEdit per point (ground/ice: a sparse layer; snow: now vs generated) ----
        // Edits is a view: Count and enumeration scan the grid (debug, saves, tests only, never per frame); lookups are O(1).
        public IReadOnlyDictionary<int, CellEdit> Edits => view;
        public void ChangeGround(int i, int j, float delta) => EditGround(i, j, e => { e.Ground += delta; return e; });
        public void ChangeSnow(int i, int j, float delta) => AddSnow(i, j, delta);
        /// <summary>ICE-CRACK-1: goes up whenever the changed ice in the window may be other than before (who draws the holes looks at it)</summary>
        public int IceVersion { get; private set; }
        /// <summary>The points whose ice somebody took (the holes among them)</summary>
        public void IceTaken(List<UnityEngine.Vector2Int> into) { into.Clear(); foreach (var kv in groundEdits) if (kv.Value.Ice < 0f) into.Add(new UnityEngine.Vector2Int(kv.Key % Nx, kv.Key / Nx)); }
        /// <summary>The water's level at the nearest point, NoWater = none</summary>
        public float WaterAtPoint(UnityEngine.Vector3 p) { Nearest(p.x, p.z, out int i, out int j); return WaterAt(i, j); }
        public void ChangeIce(int i, int j, float delta) => EditGround(i, j, e => { e.Ice += delta; return e; });
        // more or less of the snow here packed (the snow depth stays): packed is taken from / given back to the loose part
        public void ChangePacked(int i, int j, float delta)
        {
            if (!InRange(i, j) || delta == 0f) return;
            int n = Index(i, j); float total = loose[n] + packed[n];
            float p = Mathf.Clamp(packed[n] + delta, 0f, total); packed[n] = p; loose[n] = total - p;
            CellChanged?.Invoke(i, j);
        }
        // the player's edit at a point (empty if none)
        public CellEdit EditAt(int i, int j) => InRange(i, j) ? EditOf(Index(i, j)) : default;
        // set a point to base + e: Ground/Ice as before; the snow to max(0, base + e.Snow) with e.Packed of it packed
        public void SetEdit(int i, int j, CellEdit e)
        {
            if (!InRange(i, j)) return;
            int n = Index(i, j);
            var ge = new CellEdit { Ground = e.Ground, Ice = e.Ice };
            IceVersion++; if (ge.IsEmpty) groundEdits.Remove(n); else groundEdits[n] = ge;
            float total = Mathf.Max(0f, snowGen[n] + e.Snow), p = Mathf.Clamp(e.Snow == 0f && e.Packed == 0f ? packedGen[n] : e.Packed, 0f, total); // no snow edit: the generated packed base
            packed[n] = p; loose[n] = total - p;
            CellChanged?.Invoke(i, j);
        }
        // back to what the generator made (O(grid): Play start, tests)
        public void ClearEdits()
        {
            var keys = new List<int>(groundEdits.Keys); groundEdits.Clear(); IceVersion++;
            var hit = new HashSet<int>(keys);
            for (int n = 0; n < loose.Length; n++)
                if (packed[n] != packedGen[n] || loose[n] != snowGen[n] - packedGen[n]) { loose[n] = snowGen[n] - packedGen[n]; packed[n] = packedGen[n]; hit.Add(n); }
            foreach (var n in hit) CellChanged?.Invoke(n % Nx, n / Nx);
        }
        void EditGround(int i, int j, Func<CellEdit, CellEdit> f)
        {
            if (!InRange(i, j)) return;
            int n = Index(i, j); groundEdits.TryGetValue(n, out var e); float ice0 = e.Ice; e = f(e); if (e.Ice != ice0) IceVersion++; e.Snow = 0f; e.Packed = 0f;
            if (e.IsEmpty) groundEdits.Remove(n); else groundEdits[n] = e;
            CellChanged?.Invoke(i, j);
        }
        CellEdit EditOf(int n)
        {
            groundEdits.TryGetValue(n, out var e);
            float ds = loose[n] + packed[n] - snowGen[n];
            e.Snow = Mathf.Abs(ds) < SnowEps ? 0f : ds;
            e.Packed = packed[n] < SnowEps || !SnowEdited(n) ? 0f : packed[n]; // absolute packed, when the snow here was changed
            return e;
        }
        bool Edited(int n) => groundEdits.ContainsKey(n) || SnowEdited(n);
        bool SnowEdited(int n) => Mathf.Abs(packed[n] - packedGen[n]) >= SnowEps || Mathf.Abs(loose[n] + packed[n] - snowGen[n]) >= SnowEps;

        sealed class EditView : IReadOnlyDictionary<int, CellEdit>
        {
            readonly GroundData d;
            public EditView(GroundData d) { this.d = d; }
            public CellEdit this[int key] => TryGetValue(key, out var e) ? e : throw new KeyNotFoundException();
            public IEnumerable<int> Keys { get { for (int n = 0; n < d.loose.Length; n++) if (d.Edited(n)) yield return n; } }
            public IEnumerable<CellEdit> Values { get { foreach (var n in Keys) yield return d.EditOf(n); } }
            public int Count { get { int c = 0; for (int n = 0; n < d.loose.Length; n++) if (d.Edited(n)) c++; return c; } }
            public bool ContainsKey(int key) => key >= 0 && key < d.loose.Length && d.Edited(key);
            public bool TryGetValue(int key, out CellEdit value)
            {
                if (ContainsKey(key)) { value = d.EditOf(key); return true; }
                value = default; return false;
            }
            public IEnumerator<KeyValuePair<int, CellEdit>> GetEnumerator() { foreach (var n in Keys) yield return new KeyValuePair<int, CellEdit>(n, d.EditOf(n)); }
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
        }

        // ---- TERRAIN-1b: the sliding window ----
        // Shift(di, dj): the window moves di, dj points on over a world that stays put (ONE-WORLD-1 1b: fixed world coordinates):
        // Origin moves by (di, dj) cells and new point (i, j) holds what old point (i + di, j + dj) held, so every point stays over
        // the same land and every world position stays where it is. Points with no source are left blank (no ground, no snow, no
        // water) for the caller to fill (Import a stored page, or SetGenerated). Shifted(di, dj) then tells whoever keeps point
        // indices to subtract (di, dj); nothing in the world moves. A grid that never shifts is the old one-grid path.
        public event Action<int, int> Shifted;
        public void Shift(int di, int dj)
        {
            if (di == 0 && dj == 0) return;
            long ts0 = System.Diagnostics.Stopwatch.GetTimestamp();
            ShiftLayer(ground, di, dj, 0f); ShiftLayer(snowGen, di, dj, 0f); ShiftLayer(packedGen, di, dj, 0f); ShiftLayer(ice, di, dj, 0f);
            ShiftLayer(loose, di, dj, 0f); ShiftLayer(packed, di, dj, 0f); ShiftLayer(water, di, dj, NoWater); ShiftLayer(kind, di, dj, GroundKind.FrozenSoil);
            if (land != null) ShiftLayer(land, di, dj, 0f); // GROUND-PRESS-1
            if (groundEdits.Count > 0)
            {
                var moved = new List<KeyValuePair<int, CellEdit>>(groundEdits.Count);
                foreach (var kv in groundEdits)
                {
                    int i = kv.Key % Nx - di, j = kv.Key / Nx - dj;
                    if (InRange(i, j)) moved.Add(new KeyValuePair<int, CellEdit>(Index(i, j), kv.Value));
                }
                groundEdits.Clear(); IceVersion++; foreach (var kv in moved) groundEdits[kv.Key] = kv.Value;
            }
            Origin += new Vector2(di * Cell, dj * Cell);
            ShiftCoreMs += MsSince(ts0); long ts1 = System.Diagnostics.Stopwatch.GetTimestamp();
            Shifted?.Invoke(di, dj);
            ShiftListenMs += MsSince(ts1);
        }
        void ShiftLayer<T>(T[] a, int di, int dj, T blank) => ShiftGrid(a, Nx, Nz, di, dj, blank);
        // the same move on any nx x nz grid of its own (rigs keep per-point or per-cell arrays: SnowField's lattice, its wall points)
        public static void ShiftGrid<T>(T[] a, int Nx, int Nz, int di, int dj, T blank)
        {
            // row by row, in the order that never overwrites a source row before it is read (Array.Copy is overlap-safe in a row)
            int w = Nx - Math.Abs(di), si = Math.Max(0, di), ti = Math.Max(0, -di);
            for (int k = 0; k < Nz; k++)
            {
                int j = dj >= 0 ? k : Nz - 1 - k, sj = j + dj;
                if (sj < 0 || sj >= Nz || w <= 0) { Array.Fill(a, blank, j * Nx, Nx); continue; }
                Array.Copy(a, sj * Nx + si, a, j * Nx + ti, w);
                if (di > 0) Array.Fill(a, blank, j * Nx + w, di); else if (di < 0) Array.Fill(a, blank, j * Nx, -di);
            }
        }

        // a page of the player's changes (what is not the generator's): the snow as it stands and the ground/ice edits,
        // kept while the page is out of the window and put back when it comes in again
        public sealed class Page
        {
            public int W, H;
            public float[] Loose, Packed;                   // the snow as it was (loose on top, packed under)
            public Dictionary<int, CellEdit> GroundEdits;   // key = local j * W + i
            public float[] Water;                           // null when the page had no water
            public bool Changed;                            // the player changed something here (else it need not be kept)
            // what rigs keep of their own for this page (SnowField: its snowfall clocks), by name; filled by PageExported listeners
            public Dictionary<string, float[]> Extra;

            // TERRAIN-1b step 4: a page in the save, versioned. Extra goes as name + floats, so a rig adds entries without a new
            // format; a name nobody reads is kept and written back.
            const int PageVersion = 1;
            public void Write(System.IO.BinaryWriter w)
            {
                w.Write(PageVersion); w.Write(W); w.Write(H);
                for (int k = 0; k < W * H; k++) { w.Write(Loose[k]); w.Write(Packed[k]); }
                w.Write(GroundEdits.Count);
                foreach (var kv in GroundEdits) { w.Write(kv.Key); w.Write(kv.Value.Ground); w.Write(kv.Value.Snow); w.Write(kv.Value.Ice); w.Write(kv.Value.Packed); }
                w.Write(Water != null); if (Water != null) foreach (var v in Water) w.Write(v);
                w.Write(Extra != null ? Extra.Count : 0);
                if (Extra != null) foreach (var kv in Extra) { w.Write(kv.Key); w.Write(kv.Value.Length); foreach (var v in kv.Value) w.Write(v); }
            }
            public static Page Read(System.IO.BinaryReader r)
            {
                if (r.ReadInt32() != PageVersion) throw new System.IO.InvalidDataException("not a ground page of this version");
                var p = new Page { W = r.ReadInt32(), H = r.ReadInt32(), Changed = true, GroundEdits = new Dictionary<int, CellEdit>() };
                int n = p.W * p.H; p.Loose = new float[n]; p.Packed = new float[n];
                for (int k = 0; k < n; k++) { p.Loose[k] = r.ReadSingle(); p.Packed[k] = r.ReadSingle(); }
                int ne = r.ReadInt32();
                for (int e = 0; e < ne; e++) { int key = r.ReadInt32(); p.GroundEdits[key] = new CellEdit { Ground = r.ReadSingle(), Snow = r.ReadSingle(), Ice = r.ReadSingle(), Packed = r.ReadSingle() }; }
                if (r.ReadBoolean()) { p.Water = new float[n]; for (int k = 0; k < n; k++) p.Water[k] = r.ReadSingle(); }
                int nx = r.ReadInt32();
                if (nx > 0) p.Extra = new Dictionary<string, float[]>();
                for (int e = 0; e < nx; e++) { string name = r.ReadString(); var a = new float[r.ReadInt32()]; for (int k = 0; k < a.Length; k++) a[k] = r.ReadSingle(); p.Extra[name] = a; }
                return p;
            }
        }
        // a page was read out (before the window moves: i0, j0 in the old indices) / put back (after: the new indices)
        public event Action<Page, int, int> PageExported;
        public event Action<Page, int, int> PageImported;
        // TERRAIN-1b step 4, the save. PlayTime: game seconds this ground has been played (pages freeze with it; saved with the
        // window). Saving: raised before a save reads the pages (a rig that keeps page things in its own memory puts them into
        // Extra). SaveExport: on while a save reads the window's own pages (PageExported listeners copy, never take away).
        // Reloading: a load is about to replace the whole window (a rig drops what it keeps on it).
        public double PlayTime;
        public bool SaveExport { get; private set; }
        public event Action Saving, Reloading;
        public void BeginSave() { Saving?.Invoke(); SaveExport = true; }
        public void EndSave() => SaveExport = false;
        public void RaiseReloading() => Reloading?.Invoke();
        // read a page out (w x h points from i0, j0); no change to the grid
        // shift cost split (ms, summed since the window's shift began; the walk gate reads them)
        public double ExportCoreMs, ExportListenMs, ShiftCoreMs, ShiftListenMs, ImportCoreMs, ImportListenMs;
        public void ClearShiftCost() { ExportCoreMs = ExportListenMs = ShiftCoreMs = ShiftListenMs = ImportCoreMs = ImportListenMs = 0; }
        static double MsSince(long t) => (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        public Page ExportPage(int i0, int j0, int w, int h)
        {
            long ts0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var p = new Page { W = w, H = h, GroundEdits = new Dictionary<int, CellEdit>() };
            // B2 walk (the shift frame's keep, 7-22 ms): first only look (a page nobody changed is most of them), the ground edits
            // found from the edits (few), not looked up per point; the snow and water are copied, whole rows, only for a page that
            // is kept (Changed, by the data or by a listener: the listeners never read them)
            int a0 = Mathf.Max(0, i0), a1 = Mathf.Min(Nx, i0 + w);
            for (int j = 0; j < h && !p.Changed; j++)
            {
                int gj = j0 + j; if (gj < 0 || gj >= Nz || a1 <= a0) continue;
                int n0 = Index(a0, gj), len = a1 - a0;
                for (int q = 0; q < len; q++) if (SnowEdited(n0 + q)) { p.Changed = true; break; }
            }
            foreach (var kv in groundEdits)
            {
                int gi = kv.Key % Nx, gj = kv.Key / Nx, i = gi - i0, j = gj - j0;
                if (i >= 0 && j >= 0 && i < w && j < h) { p.GroundEdits[j * w + i] = kv.Value; p.Changed = true; }
            }
            ExportCoreMs += MsSince(ts0); long ts1 = System.Diagnostics.Stopwatch.GetTimestamp();
            PageExported?.Invoke(p, i0, j0);
            ExportListenMs += MsSince(ts1); ts0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (p.Changed || SaveExport) CopyPage(p, i0, j0, a0, a1);
            ExportCoreMs += MsSince(ts0);
            return p;
        }
        void CopyPage(Page p, int i0, int j0, int a0, int a1)
        {
            int w = p.W, h = p.H; p.Loose = new float[w * h]; p.Packed = new float[w * h]; bool wet = false;
            for (int j = 0; j < h; j++)
            {
                int gj = j0 + j; if (gj < 0 || gj >= Nz || a1 <= a0) continue;
                int n0 = Index(a0, gj), k0 = j * w + (a0 - i0), len = a1 - a0;
                System.Array.Copy(loose, n0, p.Loose, k0, len); System.Array.Copy(packed, n0, p.Packed, k0, len);
                if (!wet) for (int q = 0; q < len; q++) if (water[n0 + q] != NoWater) { wet = true; break; }
            }
            if (wet)
            {
                p.Water = new float[w * h];
                for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int gi = i0 + i, gj = j0 + j; p.Water[j * w + i] = InRange(gi, gj) ? water[Index(gi, gj)] : NoWater; }
            }
        }
        // put a stored page back over freshly generated points (no events: the caller marks the area)
        public void ImportPage(Page p, int i0, int j0)
        {
            long ts0 = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int j = 0; j < p.H; j++) for (int i = 0; i < p.W; i++)
            {
                int gi = i0 + i, gj = j0 + j; if (!InRange(gi, gj)) continue;
                int n = Index(gi, gj), k = j * p.W + i;
                if (p.Loose != null) { loose[n] = p.Loose[k]; packed[n] = p.Packed[k]; }
                if (p.GroundEdits.TryGetValue(k, out var e)) { groundEdits[n] = e; if (e.Ice != 0f) IceVersion++; } else groundEdits.Remove(n);
                if (p.Water != null) water[n] = p.Water[k];
            }
            ImportCoreMs += MsSince(ts0); long ts1 = System.Diagnostics.Stopwatch.GetTimestamp();
            PageImported?.Invoke(p, i0, j0);
            ImportListenMs += MsSince(ts1);
        }

        // ---- world queries ----
        public bool Contains(float x, float z) => x >= Origin.x && z >= Origin.y && x <= Origin.x + SizeX && z <= Origin.y + SizeZ;
        public void Nearest(float x, float z, out int i, out int j)
        {
            i = Mathf.Clamp(Mathf.RoundToInt((x - Origin.x) / Cell), 0, Nx - 1);
            j = Mathf.Clamp(Mathf.RoundToInt((z - Origin.y) / Cell), 0, Nz - 1);
        }
        public float GroundHeight(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(GroundAt(i, j), GroundAt(i + 1, j), GroundAt(i, j + 1), GroundAt(i + 1, j + 1), u, v); }
        public float SurfaceHeight(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(SurfaceAt(i, j), SurfaceAt(i + 1, j), SurfaceAt(i, j + 1), SurfaceAt(i + 1, j + 1), u, v); }
        // ICE-CRACK-1: the surface as the chunk mesh really has it: two flat triangles a cell, split as GroundChunks.TrianglesInto splits them
        // (SurfaceHeight is smooth over the cell: beside open water the two differ by up to half the drop)
        public float DrawnHeight(float x, float z)
        {
            float fx = Mathf.Clamp((x - Origin.x) / Cell, 0f, Nx - 1), fz = Mathf.Clamp((z - Origin.y) / Cell, 0f, Nz - 1);
            int i = Mathf.Min((int)fx, Nx - 2), j = Mathf.Min((int)fz, Nz - 2); float tx = fx - i, tz = fz - j;
            float h00 = SurfaceAt(i, j), h10 = SurfaceAt(i + 1, j), h01 = SurfaceAt(i, j + 1), h11 = SurfaceAt(i + 1, j + 1);
            if (Mathf.Abs(h00 - h11) < Mathf.Abs(h10 - h01) - 1e-4f)
                return tz >= tx ? h00 + (h01 - h00) * tz + (h11 - h01) * tx : h00 + (h10 - h00) * tx + (h11 - h10) * tz;
            return tx + tz <= 1f ? h00 + (h10 - h00) * tx + (h01 - h00) * tz : h11 + (h01 - h11) * (1f - tx) + (h10 - h11) * (1f - tz);
        }
        public float SnowDepth(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(SnowAt(i, j), SnowAt(i + 1, j), SnowAt(i, j + 1), SnowAt(i + 1, j + 1), u, v); }
        public float IceThickness(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(IceAt(i, j), IceAt(i + 1, j), IceAt(i, j + 1), IceAt(i + 1, j + 1), u, v); }
        public float FirmHeight(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(FirmAt(i, j), FirmAt(i + 1, j), FirmAt(i, j + 1), FirmAt(i + 1, j + 1), u, v); }
        public float LooseDepth(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(LooseAt(i, j), LooseAt(i + 1, j), LooseAt(i, j + 1), LooseAt(i + 1, j + 1), u, v); }
        public float WaterDepth(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(WaterDepthAt(i, j), WaterDepthAt(i + 1, j), WaterDepthAt(i, j + 1), WaterDepthAt(i + 1, j + 1), u, v); }
        // WATER-1: the level of the open points round here, by nearness (a dry or iced point has no say: a river's level falls along it)
        public bool WaterLevel(float x, float z, out float level)
        {
            float fx = Mathf.Clamp((x - Origin.x) / Cell, 0f, Nx - 1), fz = Mathf.Clamp((z - Origin.y) / Cell, 0f, Nz - 1);
            int i0 = Mathf.Min((int)fx, Nx - 2), j0 = Mathf.Min((int)fz, Nz - 2); float tx = fx - i0, tz = fz - j0, sum = 0f, w = 0f;
            for (int b = 0; b <= 1; b++) for (int a = 0; a <= 1; a++)
            {
                float k = (a == 0 ? 1f - tx : tx) * (b == 0 ? 1f - tz : tz); if (k <= 1e-5f || WaterDepthAt(i0 + a, j0 + b) <= 0f) continue;
                sum += k * WaterAt(i0 + a, j0 + b); w += k;
            }
            level = w > 0f ? sum / w : NoWater; return w > 0f;
        }
        public float PackedDepth(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(PackedAt(i, j), PackedAt(i + 1, j), PackedAt(i, j + 1), PackedAt(i + 1, j + 1), u, v); }
        public float PressedDepth(float x, float z) { Quad(x, z, out int i, out int j, out float u, out float v); return Mix(PressedAt(i, j), PressedAt(i + 1, j), PressedAt(i, j + 1), PressedAt(i + 1, j + 1), u, v); }
        // IPointGround: the grid's own indices
        float IPointGround.PointCell => Cell;
        bool IPointGround.NearestPoint(float x, float z, out int gx, out int gz) { Nearest(x, z, out gx, out gz); return Contains(x, z); }
        Vector2 IPointGround.PointPosition(int gx, int gz) => new Vector2(Origin.x + gx * Cell, Origin.y + gz * Cell);
        float IPointGround.PointLoose(int gx, int gz) => InRange(gx, gz) ? LooseAt(gx, gz) : 0f;
        float IPointGround.PointPacked(int gx, int gz) => InRange(gx, gz) ? PackedAt(gx, gz) : 0f;
        float IPointGround.PointPressed(int gx, int gz) => InRange(gx, gz) ? PressedAt(gx, gz) : 0f;
        CellEdit IPointGround.PointEdit(int gx, int gz) => EditAt(gx, gz);
        void IPointGround.SetPointEdit(int gx, int gz, CellEdit e) { if (InRange(gx, gz)) SetEdit(gx, gz, e); }
        public GroundKind Kind(float x, float z) { Nearest(x, z, out int i, out int j); return KindAt(i, j); }

        // slope of the walked surface at a world point, degrees from level
        public float Slope(float x, float z)
        {
            var n = SurfaceNormal(x, z); return Mathf.Acos(Mathf.Clamp01(n.y)) * Mathf.Rad2Deg;
        }
        public Vector3 SurfaceNormal(float x, float z)
        {
            float d = Cell;
            return new Vector3(SurfaceHeight(x - d, z) - SurfaceHeight(x + d, z), 2f * d, SurfaceHeight(x, z - d) - SurfaceHeight(x, z + d)).normalized;
        }

        // GROUND-GARBAGE-1: the nine readers between the points. They went through one shared method that was handed the point's
        // reader, and that handing over made a new small object at every call (about 6,600 a frame, 750 KB, in the crash scene).
        // Now each reader takes its own four points: the same cell, the same shares, the same four numbers mixed in the same order.
        // Nothing is kept between calls, so there is nothing to make again after a load, a new world or a shift.
        void Quad(float x, float z, out int i, out int j, out float u, out float v)
        {
            float fx = Mathf.Clamp((x - Origin.x) / Cell, 0f, Nx - 1.0001f), fz = Mathf.Clamp((z - Origin.y) / Cell, 0f, Nz - 1.0001f);
            i = (int)fx; j = (int)fz; u = fx - i; v = fz - j;
        }
        static float Mix(float a, float b, float c, float d, float u, float v) => Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }
}
