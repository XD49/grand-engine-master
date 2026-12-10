using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    // Draws the fine layer (FineGround) in 1 m tiles: a mesh AND a collider per tile, only over land cells that have a hidden corner.
    // The land chunks drop their hidden points under it (GroundChunks.HideUnder), so the fine surface is what you see and stand on.
    public sealed class FineMesh : MonoBehaviour
    {
        public FineGround Fine { get; private set; }
        public int TileCells { get; private set; }
        public float LastFlushMs { get; private set; }
        public int LastTilesBuilt { get; private set; }
        public int LastTrisBuilt { get; private set; }
        public int Tiles => tiles.Count;
        public float CoverDepth = 0.05f;

        sealed class Tile { public MeshFilter F; public MeshCollider C; public int Tris; }
        readonly Dictionary<int, Tile> tiles = new Dictionary<int, Tile>();
        readonly HashSet<int> dirty = new HashSet<int>();
        GroundChunks chunks; LookSettings look; Material mat; int tilesX;

        public void Bind(FineGround fine, GroundChunks groundChunks, LookSettings lookSettings, Material material, float coverDepth)
        {
            Fine = fine; chunks = groundChunks; look = lookSettings; mat = material; CoverDepth = coverDepth;
            TileCells = Mathf.Max(1, Mathf.RoundToInt(1f / fine.Data.Cell));
            tilesX = Mathf.CeilToInt((fine.Data.Nx - 1) / (float)TileCells);
            if (fine.OnGrid) { Fine = null; return; } // the one grid: no fine layer to draw, and the chunks' HideUnder stays the footprints'
            Fine.HiddenAdded += OnHidden;
            Fine.Changed += OnChanged;
            Fine.Data.CellChanged += OnCell;
            if (chunks) chunks.HideUnder = Fine.IsHidden;
        }
        void OnDestroy()
        {
            if (Fine != null) { Fine.HiddenAdded -= OnHidden; Fine.Changed -= OnChanged; Fine.Data.CellChanged -= OnCell; }
            if (chunks && Fine != null && chunks.HideUnder == (System.Func<int, int, bool>)Fine.IsHidden) chunks.HideUnder = null;
            foreach (var t in tiles.Values) if (t.F) { if (t.F.sharedMesh) Destroy(t.F.sharedMesh); }
        }

        public void SetLook(LookSettings l, float coverDepth) { look = l; CoverDepth = coverDepth; foreach (var k in tiles.Keys) dirty.Add(k); }
        // the land chunks were rebuilt (a new look): hand them the hide rule again
        public void Rehook(GroundChunks c) { chunks = c; if (chunks && Fine != null) chunks.HideUnder = Fine.IsHidden; }

        void OnHidden(int i, int j) { if (chunks) chunks.Touch(i, j); Mark(i, j); }
        void OnCell(int i, int j) { Mark(i, j); }
        void OnChanged(int fi0, int fj0, int fi1, int fj1)
        {
            int d = Fine.Div;
            for (int j = fj0 / d - 1; j <= fj1 / d + 1; j++) for (int i = fi0 / d - 1; i <= fi1 / d + 1; i++) Mark(i, j);
        }
        void Mark(int i, int j)
        {
            var D = Fine.Data;
            for (int dj = -1; dj <= 0; dj++) for (int di = -1; di <= 0; di++)
            {
                int ii = i + di, jj = j + dj; if (ii < 0 || jj < 0 || ii >= D.Nx - 1 || jj >= D.Nz - 1) continue;
                if (!Fine.CellDrawn(ii, jj) && !tiles.ContainsKey(TileOf(ii, jj))) continue;
                dirty.Add(TileOf(ii, jj));
            }
        }
        int TileOf(int ci, int cj) => (cj / TileCells) * tilesX + ci / TileCells;

        void LateUpdate() => Flush();

        public void Flush()
        {
            LastTilesBuilt = 0; LastTrisBuilt = 0;
            if (dirty.Count == 0) { LastFlushMs = 0f; return; }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            foreach (var t in dirty) { LastTrisBuilt += Build(t % tilesX, t / tilesX); LastTilesBuilt++; }
            dirty.Clear();
            LastFlushMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        public int TotalTris() { int n = 0; foreach (var t in tiles.Values) n += t.Tris; return n; }
        public long MeshBytes() { long n = 0; foreach (var t in tiles.Values) if (t.F && t.F.sharedMesh) n += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t.F.sharedMesh); return n; }

        float[] hs;
        readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); readonly List<Color> cs = new List<Color>(); readonly List<int> tris = new List<int>();
        int Build(int tx, int tz)
        {
            var D = Fine.Data; int div = Fine.Div; float f = Fine.Fine; int w = div + 1, key = tz * tilesX + tx;
            vs.Clear(); ns.Clear(); cs.Clear(); tris.Clear();
            int ci0 = tx * TileCells, cj0 = tz * TileCells, ci1 = Mathf.Min(ci0 + TileCells, D.Nx - 1), cj1 = Mathf.Min(cj0 + TileCells, D.Nz - 1);
            int fx0 = ci0 * div - 1, fz0 = cj0 * div - 1, hw = (ci1 - ci0) * div + 3, hh = (cj1 - cj0) * div + 3;
            if (hs == null || hs.Length < hw * hh) hs = new float[hw * hh];
            for (int b = 0; b < hh; b++) for (int a = 0; a < hw; a++)
            {
                int fi = Mathf.Clamp(fx0 + a, 0, Fine.MaxFi), fj = Mathf.Clamp(fz0 + b, 0, Fine.MaxFj);
                hs[b * hw + a] = Fine.SurfaceF(fi, fj);
            }
            float H(int fi, int fj) => hs[(fj - fz0) * hw + (fi - fx0)];
            Color snowC = look != null ? GroundChunks.ToLinear(look.snow) : Color.white;
            for (int cj = cj0; cj < cj1; cj++) for (int ci = ci0; ci < ci1; ci++)
            {
                if (!Fine.CellDrawn(ci, cj)) continue;
                int b0 = vs.Count;
                for (int sj = 0; sj <= div; sj++) for (int si = 0; si <= div; si++)
                {
                    int fi = ci * div + si, fj = cj * div + sj;
                    vs.Add(new Vector3(D.Origin.x + fi * f, H(fi, fj), D.Origin.y + fj * f));
                    ns.Add(new Vector3(-(H(fi + 1, fj) - H(fi - 1, fj)) / (2f * f), 1f, -(H(fi, fj + 1) - H(fi, fj - 1)) / (2f * f)).normalized);
                    var kind = look != null ? GroundChunks.ToLinear(GroundChunks.KindColour(look, Fine.KindF(fi, fj))) : Color.grey;
                    float cover = Mathf.SmoothStep(0f, 1f, Fine.SnowF(fi, fj) / Mathf.Max(0.005f, CoverDepth));
                    cs.Add(Color.Lerp(kind, snowC, cover));
                }
                for (int sj = 0; sj < div; sj++) for (int si = 0; si < div; si++)
                {
                    int a = b0 + sj * w + si;
                    tris.Add(a); tris.Add(a + w); tris.Add(a + 1);
                    tris.Add(a + 1); tris.Add(a + w); tris.Add(a + w + 1);
                }
            }
            tiles.TryGetValue(key, out var t);
            if (vs.Count == 0)
            {
                if (t != null) { t.F.sharedMesh.Clear(); t.C.sharedMesh = null; t.F.gameObject.SetActive(false); t.Tris = 0; }
                return 0;
            }
            if (t == null)
            {
                var g = new GameObject($"Fine {tx},{tz}"); g.transform.SetParent(transform, false);
                t = new Tile { F = g.AddComponent<MeshFilter>(), C = g.AddComponent<MeshCollider>() };
                t.F.sharedMesh = new Mesh { name = $"Fine {tx},{tz}" };
                g.AddComponent<MeshRenderer>().sharedMaterial = mat;
                tiles[key] = t;
            }
            t.F.gameObject.SetActive(true);
            var m = t.F.sharedMesh; m.Clear();
            m.indexFormat = vs.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(vs); m.SetNormals(ns); m.SetColors(cs); m.SetTriangles(tris, 0); m.RecalculateBounds();
            t.C.sharedMesh = null; t.C.sharedMesh = m;
            t.Tris = tris.Count / 3;
            return t.Tris;
        }
    }
}
