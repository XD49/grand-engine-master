using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // What the hard ground is made of. Snow is NOT a kind: it is its own layer on top.
    public enum GroundKind : byte { FrozenSoil = 0, Rock = 1, Rubble = 2, Ice = 3 }

    // What the walker and other movers ask of the ground: one grid (GroundData) or a streamed world answers it.
    public interface IGroundQuery
    {
        bool Contains(float x, float z);
        float GroundHeight(float x, float z);
        float SurfaceHeight(float x, float z);
        float SnowDepth(float x, float z);
        GroundKind Kind(float x, float z);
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
        CellEdit PointEdit(int gx, int gz);
        void SetPointEdit(int gx, int gz, CellEdit e);
    }

    // The player's change to one cell, kept apart from what the generator made (saves store only these).
    [Serializable]
    public struct CellEdit
    {
        public float Ground; // metres added to the ground height (negative = dug)
        public float Snow;   // metres added to the snow depth (negative = cleared)
        public float Ice;    // metres added to the ice thickness (negative = broken)
        public float Packed; // metres of the snow here that are packed firm (trodden); never more than the snow (S0-MOVE-2; in world saves since S0-MOVE-3)
        public bool IsEmpty => Ground == 0f && Snow == 0f && Ice == 0f && Packed == 0f;
    }

    // A grid of ground cells. Each sample point (i, j) sits at Origin + (i, j) * Cell in world x, z and carries:
    // ground height, snow depth, ground kind and ice thickness from the generator, plus a separate sparse layer of the player's edits.
    // A point may also hold still water (a lake) at a level above its ground: with ice at least MinWalkIce thick the walked surface
    // is the ice top (the water level); without it the surface is the lake bed (you fall in).
    // Heights are real world y. Between sample points the heights are bilinear; kind is the nearest point.
    public sealed class GroundData : IPointGround
    {
        public const float MinWalkIce = 0.05f;
        public const float NoWater = -1e6f;
        public readonly float Cell;
        public readonly int Nx, Nz;
        public readonly Vector2 Origin;

        readonly float[] ground, snow, ice, water;
        readonly GroundKind[] kind;
        readonly Dictionary<int, CellEdit> edits = new Dictionary<int, CellEdit>();

        // (i, j) of a cell whose effective values changed through an edit
        public event Action<int, int> CellChanged;

        public GroundData(Vector2 origin, int nx, int nz, float cell)
        {
            if (nx < 2 || nz < 2) throw new ArgumentException("a ground grid needs at least 2 x 2 points");
            if (cell <= 0f) throw new ArgumentException("cell size must be positive");
            Origin = origin; Nx = nx; Nz = nz; Cell = cell;
            ground = new float[nx * nz]; snow = new float[nx * nz]; ice = new float[nx * nz]; kind = new GroundKind[nx * nz];
            water = new float[nx * nz]; for (int n = 0; n < water.Length; n++) water[n] = NoWater;
        }

        public float SizeX => (Nx - 1) * Cell;
        public float SizeZ => (Nz - 1) * Cell;
        public int Index(int i, int j) => j * Nx + i;
        public bool InRange(int i, int j) => i >= 0 && j >= 0 && i < Nx && j < Nz;
        public Vector3 PointAt(int i, int j) => new Vector3(Origin.x + i * Cell, SurfaceAt(i, j), Origin.y + j * Cell);

        // ---- the generator writes the base layer ----
        public void SetGenerated(int i, int j, float groundY, float snowDepth, GroundKind k, float iceThickness = 0f)
        {
            int n = Index(i, j); ground[n] = groundY; snow[n] = Mathf.Max(0f, snowDepth); kind[n] = k; ice[n] = Mathf.Max(0f, iceThickness);
        }

        // ---- per point, base + edit ----
        public float GroundAt(int i, int j) { int n = Index(i, j); return edits.TryGetValue(n, out var e) ? ground[n] + e.Ground : ground[n]; }
        public float SnowAt(int i, int j) { int n = Index(i, j); return Mathf.Max(0f, edits.TryGetValue(n, out var e) ? snow[n] + e.Snow : snow[n]); }
        public float IceAt(int i, int j) { int n = Index(i, j); return Mathf.Max(0f, edits.TryGetValue(n, out var e) ? ice[n] + e.Ice : ice[n]); }
        public void SetWater(int i, int j, float level) => water[Index(i, j)] = level;
        public float WaterAt(int i, int j) => water[Index(i, j)];
        public bool HasWater(int i, int j) { float w = water[Index(i, j)]; return w > GroundAt(i, j); }
        // the walked top: ice top over water when the ice holds, the lake bed when it is open, else ground + snow
        public float SurfaceAt(int i, int j)
        {
            float g = GroundAt(i, j), w = water[Index(i, j)];
            if (w > g) return IceAt(i, j) >= MinWalkIce ? w + SnowAt(i, j) : g;
            return g + SnowAt(i, j);
        }
        // packed (firm) and loose snow (S0-MOVE-2): packed is the bottom part of the snow, loose the rest on top
        public float PackedAt(int i, int j) { int n = Index(i, j); return edits.TryGetValue(n, out var e) && e.Packed > 0f ? Mathf.Min(e.Packed, SnowAt(i, j)) : 0f; }
        public float LooseAt(int i, int j) => Mathf.Max(0f, SnowAt(i, j) - PackedAt(i, j));
        // what holds a body up: the surface minus the loose snow (open water: the lake bed, as SurfaceAt)
        public float FirmAt(int i, int j)
        {
            float g = GroundAt(i, j), w = water[Index(i, j)];
            if (w > g && IceAt(i, j) < MinWalkIce) return g;
            return SurfaceAt(i, j) - LooseAt(i, j);
        }
        public GroundKind KindAt(int i, int j) => kind[Index(i, j)];
        public float BaseGroundAt(int i, int j) => ground[Index(i, j)];
        public float BaseSnowAt(int i, int j) => snow[Index(i, j)];
        public float BaseIceAt(int i, int j) => ice[Index(i, j)];

        // ---- the player's changes (a separate layer) ----
        public IReadOnlyDictionary<int, CellEdit> Edits => edits;
        public void ChangeGround(int i, int j, float delta) => Edit(i, j, e => { e.Ground += delta; return e; });
        public void ChangeSnow(int i, int j, float delta) => Edit(i, j, e => { e.Snow += delta; return e; });
        public void ChangeIce(int i, int j, float delta) => Edit(i, j, e => { e.Ice += delta; return e; });
        public void ChangePacked(int i, int j, float delta) => Edit(i, j, e => { e.Packed = Mathf.Max(0f, e.Packed + delta); return e; });
        // the player's edit at a point (empty if none)
        public CellEdit EditAt(int i, int j) => InRange(i, j) && edits.TryGetValue(Index(i, j), out var e) ? e : default;
        public void SetEdit(int i, int j, CellEdit e) => Edit(i, j, _ => e);
        public void ClearEdits()
        {
            var keys = new List<int>(edits.Keys); edits.Clear();
            foreach (var n in keys) CellChanged?.Invoke(n % Nx, n / Nx);
        }
        void Edit(int i, int j, Func<CellEdit, CellEdit> f)
        {
            if (!InRange(i, j)) return;
            int n = Index(i, j); edits.TryGetValue(n, out var e); e = f(e);
            if (e.IsEmpty) edits.Remove(n); else edits[n] = e;
            CellChanged?.Invoke(i, j);
        }

        // ---- world queries ----
        public bool Contains(float x, float z) => x >= Origin.x && z >= Origin.y && x <= Origin.x + SizeX && z <= Origin.y + SizeZ;
        public void Nearest(float x, float z, out int i, out int j)
        {
            i = Mathf.Clamp(Mathf.RoundToInt((x - Origin.x) / Cell), 0, Nx - 1);
            j = Mathf.Clamp(Mathf.RoundToInt((z - Origin.y) / Cell), 0, Nz - 1);
        }
        public float GroundHeight(float x, float z) => Bilinear(x, z, GroundAt);
        public float SurfaceHeight(float x, float z) => Bilinear(x, z, SurfaceAt);
        public float SnowDepth(float x, float z) => Bilinear(x, z, SnowAt);
        public float IceThickness(float x, float z) => Bilinear(x, z, IceAt);
        public float FirmHeight(float x, float z) => Bilinear(x, z, FirmAt);
        public float LooseDepth(float x, float z) => Bilinear(x, z, LooseAt);
        public float PackedDepth(float x, float z) => Bilinear(x, z, PackedAt);
        // IPointGround: the grid's own indices
        float IPointGround.PointCell => Cell;
        bool IPointGround.NearestPoint(float x, float z, out int gx, out int gz) { Nearest(x, z, out gx, out gz); return Contains(x, z); }
        Vector2 IPointGround.PointPosition(int gx, int gz) => new Vector2(Origin.x + gx * Cell, Origin.y + gz * Cell);
        float IPointGround.PointLoose(int gx, int gz) => InRange(gx, gz) ? LooseAt(gx, gz) : 0f;
        float IPointGround.PointPacked(int gx, int gz) => InRange(gx, gz) ? PackedAt(gx, gz) : 0f;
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

        float Bilinear(float x, float z, Func<int, int, float> at)
        {
            float fx = Mathf.Clamp((x - Origin.x) / Cell, 0f, Nx - 1.0001f), fz = Mathf.Clamp((z - Origin.y) / Cell, 0f, Nz - 1.0001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(at(i, j), at(i + 1, j), u), Mathf.Lerp(at(i, j + 1), at(i + 1, j + 1), u), v);
        }
    }
}
