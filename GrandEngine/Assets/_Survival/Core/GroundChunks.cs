using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // Draws a GroundData as square chunks (one mesh + MeshCollider each) and rebuilds only the chunks whose cells changed.
    // The mesh is the walked SURFACE (ground + snow). Colour is per vertex: the ground kind (blended over the neighbours, so rock
    // edges are smooth, not stepped per quad) covered by white as the snow deepens.
    // SMOOTH-1 (drawing only): the vertex colour is the bare ground's; the snow cover rides in uv0 (x = cover 0..1, y = 1 "cut the
    // snow edge in the shader"), so GroundVertexLit draws the snow edge per pixel on a soft, noisy line inside the cell, not
    // per 0.5 m vertex. Each quad is split on the diagonal whose two corners are closest in height, so ridges and drift edges
    // running across the grid do not saw-tooth. The data, the walker (bilinear on the data) and the rules are untouched.
    // S0-MOVE-2 (opt-in): with CollideOnFirm the collider is a second mesh on the FIRM heights (ground + packed snow), so walkers
    // sink into loose snow while the drawn surface stays the loose snow top. Off (default) = the collider is the drawn mesh, as before.
    public sealed class GroundChunks : MonoBehaviour
    {
        public GroundData Data { get; private set; }
        public int CellsPerChunk { get; private set; }
        public int ChunksX { get; private set; }
        public int ChunksZ { get; private set; }
        public int Rebuilds { get; private set; }  // chunk rebuilds after the first build (checks read it)
        public float LastRebuildMs { get; private set; }

        public bool CollideOnFirm { get; private set; }
        // switch the collider between the drawn surface and the firm support; rebuilds every chunk now (or at the next Flush/Build)
        public void SetCollideOnFirm(bool on, bool rebuildNow = true)
        {
            if (on == CollideOnFirm) return;
            CollideOnFirm = on;
            if (filters == null) return;
            for (int n = 0; n < filters.Length; n++) dirty.Add(n);
            if (rebuildNow) Flush();
        }

        // S0-MOVE-3 (opt-in): points a finer layer draws instead (SnowPrints). Their drawn vertex drops under the firm support,
        // so the chunk hides beneath the fine mesh there; the collider is not touched. Null (default) = everything drawn as before.
        public System.Func<int, int, bool> HideUnder;
        public const float HiddenDrop = 0.3f;
        // mark the chunks around a point for a rebuild (a hidden point changed)
        public void Touch(int i, int j) { if (Data != null && filters != null) OnCellChanged(i, j); }

        LookSettings look; Material material;
        public LookSettings Look => look; // the look the chunks are drawn in now (a rig's review light may swap it)
        static readonly int SnowColorId = Shader.PropertyToID("_SnowColor");
        Mesh[] firmMeshes;
        MeshFilter[] filters; MeshCollider[] colliders; readonly HashSet<int> dirty = new HashSet<int>();

        public void Build(GroundData data, float chunkSize, LookSettings lookSettings, Material mat)
        {
            Clear();
            Data = data; look = lookSettings; material = mat;
            CellsPerChunk = Mathf.Clamp(Mathf.RoundToInt(chunkSize / data.Cell), 2, 250);
            ChunksX = Mathf.CeilToInt((data.Nx - 1) / (float)CellsPerChunk); ChunksZ = Mathf.CeilToInt((data.Nz - 1) / (float)CellsPerChunk);
            filters = new MeshFilter[ChunksX * ChunksZ]; colliders = new MeshCollider[ChunksX * ChunksZ]; firmMeshes = new Mesh[ChunksX * ChunksZ];
            shownTop = new float[ChunksX * ChunksZ][]; shownCover = new float[ChunksX * ChunksZ][]; shownPacked = new float[ChunksX * ChunksZ][];
            var block = new MaterialPropertyBlock(); if (look != null) block.SetColor(SnowColorId, look.snow); // SetColor takes sRGB and makes it linear itself
            for (int cz = 0; cz < ChunksZ; cz++) for (int cx = 0; cx < ChunksX; cx++)
            {
                var g = new GameObject($"Chunk {cx},{cz}"); g.transform.SetParent(transform, false);
                int n = cz * ChunksX + cx;
                filters[n] = g.AddComponent<MeshFilter>(); var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = material; mr.SetPropertyBlock(block);
                colliders[n] = g.AddComponent<MeshCollider>();
                Rebuild(cx, cz);
            }
            Rebuilds = 0;
            Data.CellChanged += OnCellChanged; Data.RegionChanged += OnRegionChanged;
        }

        // S0-SNOW-MERGE: a box of points changed at once (the drift, snowfall): mark its chunks (+ one cell around) in one go
        // PERF-1: ...but only the chunks whose drawn look in that box has moved by more than RedrawEps (m of surface) or
        // RedrawCoverEps (of the snow cover or packed-top share, 0..1) since the chunk was last built. The test is against what the
        // chunk was BUILT from, so many small changes add up and nothing is lost. Drawing only: the data is not touched. One-point
        // edits (feet, shovel, fire, dig) still mark at once. RedrawEps 0 = mark every box as before.
        public float RedrawEps = 0.003f, RedrawCoverEps = 0.05f;
        float[][] shownTop, shownCover, shownPacked;   // per chunk: what it was built from, on its points plus one ring (normals)
        void OnRegionChanged(int i0, int j0, int i1, int j1)
        {
            // a point moves the normals of the vertices beside it, and a chunk's last vertex is shared with the next: so -2 / +1
            int cx0 = Mathf.Clamp((i0 - 2) / CellsPerChunk, 0, ChunksX - 1), cx1 = Mathf.Clamp((i1 + 1) / CellsPerChunk, 0, ChunksX - 1);
            int cz0 = Mathf.Clamp((j0 - 2) / CellsPerChunk, 0, ChunksZ - 1), cz1 = Mathf.Clamp((j1 + 1) / CellsPerChunk, 0, ChunksZ - 1);
            for (int cz = cz0; cz <= cz1; cz++) for (int cx = cx0; cx <= cx1; cx++)
            {
                int n = cz * ChunksX + cx;
                if (RedrawEps <= 0f || dirty.Contains(n) || shownTop?[n] == null || Moved(cx, cz, i0, j0, i1, j1)) Mark(n);
            }
        }
        // the chunk's points plus one ring, clamped to the grid
        void Ring(int cx, int cz, out int ri0, out int rj0, out int ri1, out int rj1)
        {
            ri0 = Mathf.Max(0, cx * CellsPerChunk - 1); rj0 = Mathf.Max(0, cz * CellsPerChunk - 1);
            ri1 = Mathf.Min(Data.Nx - 1, (cx + 1) * CellsPerChunk + 1); rj1 = Mathf.Min(Data.Nz - 1, (cz + 1) * CellsPerChunk + 1);
        }
        bool Moved(int cx, int cz, int i0, int j0, int i1, int j1)
        {
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int rw = ri1 - ri0 + 1, n = cz * ChunksX + cx;
            int a0 = Mathf.Max(i0, ri0), a1 = Mathf.Min(i1, ri1), b0 = Mathf.Max(j0, rj0), b1 = Mathf.Min(j1, rj1);
            var top = shownTop[n]; var cov = shownCover[n]; var pk = shownPacked[n];
            for (int j = b0; j <= b1; j++) for (int i = a0; i <= a1; i++)
            {
                int k = (j - rj0) * rw + (i - ri0);
                if (Mathf.Abs(Data.SurfaceAt(i, j) - top[k]) > RedrawEps) return true;
                if (look != null && (Mathf.Abs(CoverAt(Data, look, i, j) - cov[k]) > RedrawCoverEps || Mathf.Abs(PackedTopAt(Data, i, j) - pk[k]) > RedrawCoverEps)) return true;
            }
            return false;
        }
        void Remember(int cx, int cz)
        {
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int rw = ri1 - ri0 + 1, len = rw * (rj1 - rj0 + 1), n = cz * ChunksX + cx;
            if (shownTop[n] == null || shownTop[n].Length != len) { shownTop[n] = new float[len]; shownCover[n] = new float[len]; shownPacked[n] = new float[len]; }
            var top = shownTop[n]; var cov = shownCover[n]; var pk = shownPacked[n];
            for (int j = rj0; j <= rj1; j++) for (int i = ri0; i <= ri1; i++)
            {
                int k = (j - rj0) * rw + (i - ri0); top[k] = Data.SurfaceAt(i, j);
                cov[k] = look != null ? CoverAt(Data, look, i, j) : 0f; pk[k] = look != null ? PackedTopAt(Data, i, j) : 0f;
            }
        }

        // S0-SNOW-MERGE: the most chunks rebuilt per frame by LateUpdate (0 = all of them, as before), nearest Focus first.
        // Flush() (the checks) still rebuilds everything waiting.
        public int MaxRebuildsPerFrame;
        public Vector3 Focus;
        public int Waiting => dirty.Count;
        readonly List<int> order = new List<int>();
        public void FlushBudget()
        {
            if (MaxRebuildsPerFrame <= 0 || dirty.Count <= MaxRebuildsPerFrame) { Flush(); return; }
            float t0 = Time.realtimeSinceStartup;
            order.Clear(); order.AddRange(dirty);
            float cs = CellsPerChunk * Data.Cell;
            order.Sort((a, b) => Dist(a, cs).CompareTo(Dist(b, cs)));
            for (int k = 0; k < MaxRebuildsPerFrame; k++) { int n = order[k]; Rebuild(n % ChunksX, n / ChunksX); Rebuilds++; dirty.Remove(n); }
            LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        float Dist(int n, float cs)
        {
            float x = Data.Origin.x + (n % ChunksX + 0.5f) * cs - Focus.x, z = Data.Origin.y + (n / ChunksX + 0.5f) * cs - Focus.z;
            return x * x + z * z;
        }

        void OnCellChanged(int i, int j)
        {
            if (Data.InRegionMark) return; // OnRegionChanged has it
            // a point on a chunk edge belongs to both chunks; its neighbours' normals change too, so mark every chunk within one cell
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di, jj = j + dj; if (!Data.InRange(ii, jj)) continue;
                int cx = Mathf.Min(ii / CellsPerChunk, ChunksX - 1), cz = Mathf.Min(jj / CellsPerChunk, ChunksZ - 1);
                Mark(cz * ChunksX + cx);
                if (ii % CellsPerChunk == 0 && cx > 0) Mark(cz * ChunksX + cx - 1);
                if (jj % CellsPerChunk == 0 && cz > 0) Mark((cz - 1) * ChunksX + cx);
                if (ii % CellsPerChunk == 0 && jj % CellsPerChunk == 0 && cx > 0 && cz > 0) Mark((cz - 1) * ChunksX + cx - 1);
            }
        }

        // SMOOTH-1: a player's edit (a scoop, a swing) rebuilds only the chunks it marked itself. Before, the strike called Flush()
        // and paid for every chunk the drift, snowfall or fire had queued for the per-frame budget too (81 ms, 14 chunks, laptop).
        readonly HashSet<int> tracked = new HashSet<int>(); bool tracking;
        void Mark(int n) { dirty.Add(n); if (tracking) tracked.Add(n); }
        public void BeginTrack() { tracked.Clear(); tracking = true; }
        public int FlushTracked()
        {
            tracking = false; int built = 0; float t0 = Time.realtimeSinceStartup;
            foreach (var n in tracked) if (dirty.Remove(n)) { Rebuild(n % ChunksX, n / ChunksX); Rebuilds++; built++; }
            tracked.Clear();
            if (built > 0) LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
            return built;
        }

        // rebuild what changed now (the checks call it; LateUpdate calls it every frame)
        public void Flush()
        {
            if (dirty.Count == 0) return;
            float t0 = Time.realtimeSinceStartup;
            foreach (var n in dirty) { Rebuild(n % ChunksX, n / ChunksX); Rebuilds++; }
            dirty.Clear();
            LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        void LateUpdate() => FlushBudget();

        void Rebuild(int cx, int cz)
        {
            int n = cz * ChunksX + cx;
            var mesh = filters[n].sharedMesh;
            if (!mesh) { mesh = new Mesh { name = $"Ground {cx},{cz}" }; filters[n].sharedMesh = mesh; }
            if (HideUnder == null) BuildChunkMesh(Data, look, cx * CellsPerChunk, cz * CellsPerChunk, CellsPerChunk, mesh);
            else
            {
                int i0 = cx * CellsPerChunk, j0 = cz * CellsPerChunk, w = Mathf.Min(i0 + CellsPerChunk, Data.Nx - 1) - i0 + 1;
                var a = ChunkArrays(Data, look, i0, j0, CellsPerChunk);
                for (int v = 0; v < a.Vertices.Length; v++)
                {
                    int gi = i0 + v % w, gj = j0 + v / w;
                    if (HideUnder(gi, gj)) a.Vertices[v].y = Mathf.Min(Data.FirmAt(gi, gj), Data.GroundAt(gi, gj)) - HiddenDrop;
                }
                a.ApplyTo(mesh);
            }
            colliders[n].sharedMesh = null;
            if (CollideOnFirm)
            {
                var fm = firmMeshes[n]; if (!fm) { fm = new Mesh { name = $"Firm {cx},{cz}" }; firmMeshes[n] = fm; }
                BuildFirmMesh(Data, cx * CellsPerChunk, cz * CellsPerChunk, CellsPerChunk, fm);
                colliders[n].sharedMesh = fm;
            }
            else colliders[n].sharedMesh = mesh;
            Remember(cx, cz);
        }

        // Pure: fills `mesh` with the surface points [i0..i0+n] x [j0..j0+n] (clamped to the data). Normals come from the whole
        // grid, so neighbouring chunks meet without a seam.
        public static void BuildChunkMesh(GroundData d, LookSettings look, int i0, int j0, int n, Mesh mesh)
        {
            var a = ChunkArrays(d, look, i0, j0, n);
            a.ApplyTo(mesh);
        }

        // Pure: the collider mesh on the firm heights (FirmAt) of the same points, same triangles; no normals or colours.
        public static void BuildFirmMesh(GroundData d, int i0, int j0, int n, Mesh mesh)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1;
            var vs = new Vector3[w * h];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
                vs[j * w + i] = new Vector3(d.Origin.x + (i0 + i) * d.Cell, d.FirmAt(i0 + i, j0 + j), d.Origin.y + (j0 + j) * d.Cell);
            mesh.Clear();
            mesh.indexFormat = vs.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices = vs; mesh.triangles = Triangles(d, i0, j0, w, h); mesh.RecalculateBounds();
        }

        // SMOOTH-1: each quad split on the diagonal whose corners are closest in (drawn surface) height; the firm collider mesh
        // uses the same split, so the two meshes keep the same triangles. Clockwise from above, as before.
        // SMOOTH-1 A/B only (the before/after stills): draw as before SMOOTH-1 (whole colour per vertex, one fixed diagonal)
        public static bool OldDrawing;

        public static int[] Triangles(GroundData d, int i0, int j0, int w, int h)
        {
            var tris = new int[(w - 1) * (h - 1) * 6]; int t = 0;
            for (int j = 0; j < h - 1; j++) for (int i = 0; i < w - 1; i++)
            {
                int a = j * w + i, gi = i0 + i, gj = j0 + j;
                float h00 = d.SurfaceAt(gi, gj), h10 = d.SurfaceAt(gi + 1, gj), h01 = d.SurfaceAt(gi, gj + 1), h11 = d.SurfaceAt(gi + 1, gj + 1);
                if (!OldDrawing && Mathf.Abs(h00 - h11) < Mathf.Abs(h10 - h01) - 1e-4f)
                {
                    tris[t++] = a; tris[t++] = a + w; tris[t++] = a + w + 1;
                    tris[t++] = a; tris[t++] = a + w + 1; tris[t++] = a + 1;
                }
                else
                {
                    tris[t++] = a; tris[t++] = a + w; tris[t++] = a + 1;
                    tris[t++] = a + 1; tris[t++] = a + w; tris[t++] = a + w + 1;
                }
            }
            return tris;
        }

        // The mesh as plain arrays: no engine calls, so a worker thread may build it.
        public sealed class MeshArrays
        {
            public Vector3[] Vertices, Normals; public Color[] Colors; public Vector2[] Cover; public int[] Triangles;
            public void ApplyTo(Mesh mesh)
            {
                mesh.Clear();
                mesh.indexFormat = Vertices.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.vertices = Vertices; mesh.normals = Normals; mesh.colors = Colors; mesh.uv = Cover; mesh.triangles = Triangles; mesh.RecalculateBounds();
            }
        }

        public static MeshArrays ChunkArrays(GroundData d, LookSettings look, int i0, int j0, int n)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1;
            var vs = new Vector3[w * h]; var ns = new Vector3[w * h]; var cs = new Color[w * h]; var uv = new Vector2[w * h];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                int gi = i0 + i, gj = j0 + j, v = j * w + i;
                vs[v] = d.PointAt(gi, gj);
                float l = d.SurfaceAt(Mathf.Max(gi - 1, 0), gj), r = d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), gj);
                float b = d.SurfaceAt(gi, Mathf.Max(gj - 1, 0)), f = d.SurfaceAt(gi, Mathf.Min(gj + 1, d.Nz - 1));
                float sx = (Mathf.Min(gi + 1, d.Nx - 1) - Mathf.Max(gi - 1, 0)) * d.Cell, sz = (Mathf.Min(gj + 1, d.Nz - 1) - Mathf.Max(gj - 1, 0)) * d.Cell;
                ns[v] = new Vector3(-(r - l) / sx, 1f, -(f - b) / sz).normalized;
                // the shader reads vertex colour as linear; the bare ground here, the snow cover in uv0 (the shader cuts the edge)
                if (look != null && OldDrawing) cs[v] = ToLinear(ColourAt(d, look, gi, gj));
                else if (look != null) { cs[v] = ToLinear(GroundColourAt(d, look, gi, gj)); uv[v] = new Vector2(CoverAt(d, look, gi, gj), 1f + PackedTopAt(d, gi, gj)); }
                else cs[v] = Color.white;
            }
            return new MeshArrays { Vertices = vs, Normals = ns, Colors = cs, Cover = uv, Triangles = Triangles(d, i0, j0, w, h) };
        }

        // sRGB to linear in plain C# (Color.linear calls into the engine; this runs on any thread)
        public static Color ToLinear(Color c) => new Color(Lin(c.r), Lin(c.g), Lin(c.b), c.a);
        static float Lin(float v) => v <= 0.04045f ? v / 12.92f : (float)System.Math.Pow((v + 0.055) / 1.055, 2.4);

        public static Color KindColour(LookSettings look, GroundKind k) =>
            k == GroundKind.Rock ? look.rock : k == GroundKind.Rubble ? look.rubble : k == GroundKind.Ice ? look.ice : look.frozenSoil;

        public const float PackedCoverDepth = 0.02f; // packed snow this thick hides the ground's colour fully
        // the ground colour averaged over the 3 x 3 neighbours, then covered by snow (the whole colour, per vertex: SnowPrints)
        public static Color ColourAt(GroundData d, LookSettings look, int i, int j) =>
            Color.Lerp(GroundColourAt(d, look, i, j), look.snow, Mathf.SmoothStep(0f, 1f, CoverAt(d, look, i, j)));

        // the bare ground colour: the kinds averaged over the 3 x 3 neighbours
        public static Color GroundColourAt(GroundData d, LookSettings look, int i, int j)
        {
            Color sum = Color.clear; int c = 0;
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di, jj = j + dj; if (!d.InRange(ii, jj)) continue;
                sum += KindColour(look, d.KindAt(ii, jj)); c++;
            }
            return sum / c;
        }

        // how much snow covers the ground here, 0..1 (1 = the ground colour is hidden)
        public static float CoverAt(GroundData d, LookSettings look, int i, int j)
        {
            float cover = d.SnowAt(i, j) / Mathf.Max(0.01f, look.snowCoverDepth);
            // S0-MOVE-4: packed snow is still snow: a trodden path stays white even when packing left it thinner than the cover
            // depth (it let the dark ground colour through: the "black" paths). Only bare ground or ice shows its own colour.
            float packed = d.PackedAt(i, j); if (packed > 0f) cover = Mathf.Max(cover, packed / PackedCoverDepth);
            return Mathf.Clamp01(cover);
        }

        // LEVEL-PACK: how much of the top here is packed snow, 0..1 (rides in uv0.y - 1): packed snow with no loose snow on it
        // shows as packed (a levelled patch, a trodden path, wind-scoured crust); LooseHidesPacked of loose snow over it hides it
        public const float LooseHidesPacked = 0.04f;
        public static float PackedTopAt(GroundData d, int i, int j) => d.PackedAt(i, j) > 0.005f ? 1f - Mathf.Clamp01(d.LooseAt(i, j) / LooseHidesPacked) : 0f;

        void Clear()
        {
            if (Data != null) { Data.CellChanged -= OnCellChanged; Data.RegionChanged -= OnRegionChanged; }
            dirty.Clear();
            if (filters != null) foreach (var f in filters) if (f && f.sharedMesh) Destroy(f.sharedMesh);
            if (firmMeshes != null) foreach (var m in firmMeshes) if (m) Destroy(m);
            firmMeshes = null;
            for (int c = transform.childCount - 1; c >= 0; c--) Destroy(transform.GetChild(c).gameObject);
            filters = null; colliders = null; Data = null; shownTop = shownCover = shownPacked = null;
        }
        void OnDestroy() => Clear();
    }
}
