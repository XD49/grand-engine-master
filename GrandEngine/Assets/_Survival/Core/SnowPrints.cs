using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // S0-MOVE-3: the fine snow layer. The ground grid (GroundData, 0.5 m) carries the physics: packed and loose snow per point.
    // It is too coarse to draw a trench (a soft groove) or a footprint. SnowPrints keeps a second, finer grid (Div points per
    // ground cell, 0.1 m at Div 5) that only records PRESSES: how far below the untouched snow top the surface was pushed at
    // each fine point. Where something was pressed, the fine mesh draws the snow (walls up to the untouched top, a floor where
    // the feet went) and the ground chunks hide their own vertices under it (GroundChunks.HideUnder), so the cut has walls.
    // Sparse: only pressed places cost memory or meshes. Draw only: the collider stays the ground's firm mesh.
    // Footprints (ANIM-1) press here with PressBox at the sole's height instead of changing the ground's snow.
    public sealed class SnowPrints : MonoBehaviour
    {
        public GroundData Data { get; private set; }
        public int Div { get; private set; } = 5;
        public float Fine => Data.Cell / Div;
        // the surface drop per metre of packed snow ((1 - density) / density for the pack's density), so the untouched top of a
        // packed point is its surface + packed x this
        public float SqueezePerPacked = 1.5f;
        public int TileCells = 2;              // ground cells per side of one fine mesh tile (S0-MOVE-4: 1 m, was 4 m)
        [Tooltip("S0-MOVE-4: the most the fine mesh may spend rebuilding in one frame, ms; the rest waits for the next frames, nearest the focus first")]
        public float BudgetMs = 3f;
        public Vector3 Focus;                  // the tiles nearest this rebuild first (the rig sets the camera)
        public int Waiting => dirty.Count;     // tiles still to rebuild
        public float LastFlushMs { get; private set; } // the whole of the last frame's (budgeted) flush
        public float LastFullFlushMs { get; private set; }
        public int Rebuilds { get; private set; }
        public float LastRebuildMs { get; private set; }
        public int PressedPoints => press.Count;
        public int HiddenPoints => hidden.Count;
        public int Tiles => meshes.Count;

        readonly Dictionary<long, float> press = new Dictionary<long, float>(); // fine point -> metres below the untouched top
        readonly HashSet<int> hidden = new HashSet<int>();                       // ground points drawn by the fine mesh
        readonly Dictionary<int, MeshFilter> meshes = new Dictionary<int, MeshFilter>();
        readonly HashSet<int> dirty = new HashSet<int>();
        GroundChunks chunks; LookSettings look; Material material;
        int tilesX;

        public void Bind(GroundData data, GroundChunks groundChunks, LookSettings lookSettings, Material mat, int div = 5, float squeezePerPacked = 1.5f)
        {
            Clear();
            Data = data; chunks = groundChunks; look = lookSettings; material = mat; Div = Mathf.Max(1, div); SqueezePerPacked = squeezePerPacked;
            tilesX = Mathf.CeilToInt((data.Nx - 1) / (float)TileCells);
            Data.CellChanged += OnCellChanged;
            if (chunks) chunks.HideUnder = IsHidden;
        }

        public void Clear()
        {
            WatchDetail(null);
            if (Data != null) Data.CellChanged -= OnCellChanged;
            if (chunks && chunks.HideUnder == (System.Func<int, int, bool>)IsHidden) chunks.HideUnder = null;
            foreach (var m in meshes.Values) if (m) { if (m.sharedMesh) Kill(m.sharedMesh); Kill(m.gameObject); }
            meshes.Clear(); press.Clear(); hidden.Clear(); dirty.Clear(); Rebuilds = 0;
        }
        void OnDestroy() => Clear();
        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        // draw the fine layer or not (the checks' before/after; presses are still recorded while off)
        public bool Drawn { get; private set; } = true;
        public void SetDrawn(bool on)
        {
            if (on == Drawn) return; Drawn = on;
            foreach (var m in meshes.Values) if (m) m.gameObject.SetActive(on && m.sharedMesh && m.sharedMesh.vertexCount > 0);
            if (!chunks) return;
            chunks.HideUnder = on ? IsHidden : (System.Func<int, int, bool>)null;
            foreach (var n in hidden) chunks.Touch(n % Data.Nx, n / Data.Nx);
            chunks.Flush();
        }

        public bool IsHidden(int i, int j) => Data != null && Data.InRange(i, j) && (hidden.Contains(Data.Index(i, j)) || (Data.Detail != null && Data.Detail.Near(i, j)));

        // PIT-1: the dug patches (GroundData.Detail) are drawn here too: the cells round a patch are drawn fine, the chunks hide under them
        SnowPatches detail;
        void WatchDetail(SnowPatches d)
        {
            if (d == detail) return;
            if (detail != null) detail.Changed -= OnPatch;
            detail = d;
            if (detail == null) return;
            detail.Changed += OnPatch;
            foreach (var n in new List<int>(detail.Keys)) OnPatch(n % Data.Nx, n / Data.Nx);
        }
        void OnPatch(int i, int j)
        {
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                if (!Data.InRange(i + di, j + dj)) continue;
                if (chunks) chunks.Touch(i + di, j + dj);
                MarkTiles(i + di, j + dj);
            }
        }

        // ---- queries ----
        // the snow top as if nothing had pressed it (the packing in the ground grid squeezed the surface down; this undoes that)
        public float UntouchedTop(float x, float z) => Data.SurfaceHeight(x, z) + Data.PressedDepth(x, z) * SqueezePerPacked;
        float UntouchedTopAt(int i, int j) => Data.SurfaceAt(i, j) + Data.PressedAt(i, j) * SqueezePerPacked;
        // the drawn snow top here: the ground's surface where nothing pressed, else the untouched top minus the press
        public float TopHeight(float x, float z)
        {
            if (Data == null) return 0f;
            Data.Nearest(x, z, out int i, out int j);
            if (!hidden.Contains(Data.Index(i, j))) return Data.SurfaceHeight(x, z);
            return UntouchedTop(x, z) - PressAt(Mathf.RoundToInt((x - Data.Origin.x) / Fine), Mathf.RoundToInt((z - Data.Origin.y) / Fine));
        }
        // S0-MOVE-4: how far the snow at the nearest fine point was pressed below its untouched top (0 = not trodden)
        public float PressDepth(float x, float z) => Data == null ? 0f : PressAt(Mathf.RoundToInt((x - Data.Origin.x) / Fine), Mathf.RoundToInt((z - Data.Origin.y) / Fine));
        public float PressAt(int fi, int fj) => press.TryGetValue(Key(fi, fj), out var p) ? p : 0f;
        static long Key(int fi, int fj) => ((long)fi << 32) | (uint)fj;

        // ---- presses ----
        // a round press (a body's track): every fine point within r goes down to floorY (never below the firm support)
        public int PressDisc(float x, float z, float r, float floorY)
        {
            int c = Mathf.CeilToInt(r / Fine), n = 0;
            int ci = Mathf.RoundToInt((x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine, dx = px - x, dz = pz - z;
                if (dx * dx + dz * dz > r * r) continue;
                if (PressPoint(fi, fj, px, pz, floorY)) n++;
            }
            return n;
        }

        // a sole: a box `halfLength` along `forward` and `halfWidth` across, pressed to floorY (ANIM-1's footprints)
        public int PressBox(Vector3 centre, Vector3 forward, float halfLength, float halfWidth, float floorY)
        {
            var f = new Vector2(forward.x, forward.z); if (f.sqrMagnitude < 1e-6f) f = Vector2.up; f.Normalize();
            var side = new Vector2(f.y, -f.x);
            float reach = Mathf.Sqrt(halfLength * halfLength + halfWidth * halfWidth);
            int c = Mathf.CeilToInt(reach / Fine), n = 0;
            int ci = Mathf.RoundToInt((centre.x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((centre.z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine; var d = new Vector2(px - centre.x, pz - centre.z);
                if (Mathf.Abs(Vector2.Dot(d, f)) > halfLength || Mathf.Abs(Vector2.Dot(d, side)) > halfWidth) continue;
                if (PressPoint(fi, fj, px, pz, floorY)) n++;
            }
            return n;
        }

        bool PressPoint(int fi, int fj, float px, float pz, float floorY)
        {
            if (!Data.Contains(px, pz)) return false;
            float top = UntouchedTop(px, pz), floor = Mathf.Max(floorY, Data.FirmHeight(px, pz));
            float want = top - floor; if (want <= 0.005f) return false;
            long k = Key(fi, fj);
            if (press.TryGetValue(k, out var had) && had >= want - 0.002f) return false;
            press[k] = want;
            // S0-MOVE-4: all four corners of every ground cell the press point touches are drawn by the fine mesh from now on.
            // (S0-MOVE-3 hid the ground points within one cell, which left a far corner of some cells up: the ground's own
            // triangle then sloped from that corner through the trench floor, the dark notches every 0.5 m along the walls.)
            int ci0 = Mathf.FloorToInt(fi / (float)Div), cj0 = Mathf.FloorToInt(fj / (float)Div);
            int ciA = fi % Div == 0 ? ci0 - 1 : ci0, cjA = fj % Div == 0 ? cj0 - 1 : cj0; // on a cell edge: the cells on both sides
            for (int cj = cjA; cj <= cj0; cj++) for (int ci = ciA; ci <= ci0; ci++)
                for (int dj = 0; dj <= 1; dj++) for (int di = 0; di <= 1; di++)
                    if (Data.InRange(ci + di, cj + dj)) Hide(ci + di, cj + dj);
            MarkTiles(ci0, cj0);
            return true;
        }

        void Hide(int i, int j)
        {
            if (!hidden.Add(Data.Index(i, j))) return;
            if (chunks) chunks.Touch(i, j);
            MarkTiles(i, j);
        }

        // the ground changed (packing, digging, new snow): a packed point is drawn fine (its untouched top is above its surface)
        void OnCellChanged(int i, int j)
        {
            if (Data.PressedAt(i, j) > 0f) Hide(i, j); // PACKED-BASE: pressed over the born crust, not the crust itself
            if (hidden.Contains(Data.Index(i, j))) MarkTiles(i, j);
        }

        void MarkTiles(int i, int j)
        {
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di, jj = j + dj; if (!Data.InRange(ii, jj)) continue;
                dirty.Add(Mathf.Min(jj / TileCells, int.MaxValue) * tilesX + Mathf.Min(ii / TileCells, tilesX - 1));
            }
        }

        // ---- the fine mesh ----
        // every waiting tile now (tests, stills)
        public void Flush()
        {
            if (Data != null) WatchDetail(Data.Detail);
            if (dirty.Count == 0 || Data == null) return;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            foreach (var t in dirty) BuildOne(t);
            dirty.Clear();
            LastFullFlushMs = (float)sw.Elapsed.TotalMilliseconds; // not a frame's cost: the budgeted flush is (LastFlushMs)
        }
        // S0-MOVE-4: in Play, at most BudgetMs a frame, the tiles nearest Focus first; at least one tile a frame
        public void FlushBudget()
        {
            if (Data != null) WatchDetail(Data.Detail);
            if (dirty.Count == 0 || Data == null) { LastFlushMs = 0f; return; }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            order.Clear(); order.AddRange(dirty);
            if (order.Count > 1)
            {
                float span = TileCells * Data.Cell;
                order.Sort((a, b) => TileDist(a, span).CompareTo(TileDist(b, span)));
            }
            foreach (var t in order)
            {
                BuildOne(t); dirty.Remove(t);
                if (sw.Elapsed.TotalMilliseconds >= BudgetMs) break;
            }
            LastFlushMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        readonly List<int> order = new List<int>();
        float TileDist(int t, float span)
        {
            float cx = Data.Origin.x + (t % tilesX + 0.5f) * span - Focus.x, cz = Data.Origin.y + (t / tilesX + 0.5f) * span - Focus.z;
            return cx * cx + cz * cz;
        }
        void BuildOne(int t)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            BuildTile(t % tilesX, t / tilesX); Rebuilds++;
            LastRebuildMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        void LateUpdate() { if (Data != null) WatchDetail(Data.Detail); if (Application.isPlaying) FlushBudget(); else Flush(); }

        // S0-MOVE-4: a new look (the review light): every tile is drawn again in its colours
        public void SetLook(LookSettings lookSettings)
        {
            look = lookSettings; if (Data == null) return;
            foreach (var k in meshes.Keys) dirty.Add(k);
        }

        float HeightAt(int fi, int fj)
        {
            // PIT-1: inside a dug patch the fine snow is the patch's own (the untouched top adds back what packing squeezed, as below)
            if (detail != null && detail.TryFine(fi, fj, out float top))
                return top + Bil(fi, fj, Data.PressedAt) * SqueezePerPacked - PressAt(fi, fj);
            // bilinear untouched top on the ground grid, from the points (so a fine edge on a ground edge matches the chunk exactly)
            float u = fi / (float)Div, v = fj / (float)Div;
            int i0 = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), j0 = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            float tx = Mathf.Clamp01(u - i0), tz = Mathf.Clamp01(v - j0);
            float a = UntouchedTopAt(i0, j0), b = UntouchedTopAt(i0 + 1, j0), c = UntouchedTopAt(i0, j0 + 1), d = UntouchedTopAt(i0 + 1, j0 + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), tz) - PressAt(fi, fj);
        }

        float Bil(int fi, int fj, System.Func<int, int, float> at)
        {
            float u = fi / (float)Div, v = fj / (float)Div;
            int i0 = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), j0 = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            float tx = Mathf.Clamp01(u - i0), tz = Mathf.Clamp01(v - j0);
            return Mathf.Lerp(Mathf.Lerp(at(i0, j0), at(i0 + 1, j0), tx), Mathf.Lerp(at(i0, j0 + 1), at(i0 + 1, j0 + 1), tx), tz);
        }

        float[] heights;
        readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); readonly List<Color> cs = new List<Color>(); readonly List<Vector2> uvs = new List<Vector2>(); readonly List<int> tris = new List<int>();
        public float TroddenShade = 0.92f;      // the old drawing only (GroundChunks.OldDrawing)
        public float PressShowsPacked = 0.06f;  // LEVEL-PACK: pressed this deep, the fine mesh shows the snow as packed
        void BuildTile(int tx, int tz)
        {
            int key = tz * tilesX + tx;
            vs.Clear(); ns.Clear(); cs.Clear(); uvs.Clear(); tris.Clear(); // reused: no garbage per tile
            int ci0 = tx * TileCells, cj0 = tz * TileCells, ci1 = Mathf.Min(ci0 + TileCells, Data.Nx - 1), cj1 = Mathf.Min(cj0 + TileCells, Data.Nz - 1);
            float f = Fine; int w = Div + 1;
            Color snow = look != null ? GroundChunks.ToLinear(look.snow) : Color.white;
            // the heights of the tile's fine points (and a ring of one around them for the normals), worked out once
            int fx0 = ci0 * Div - 1, fz0 = cj0 * Div - 1, hwid = (ci1 - ci0) * Div + 3, hhei = (cj1 - cj0) * Div + 3;
            if (heights == null || heights.Length < hwid * hhei) heights = new float[hwid * hhei];
            for (int b2 = 0; b2 < hhei; b2++) for (int a2 = 0; a2 < hwid; a2++) heights[b2 * hwid + a2] = HeightAt(fx0 + a2, fz0 + b2);
            float H(int fi, int fj) => heights[(fj - fz0) * hwid + (fi - fx0)];
            for (int cj = cj0; cj < cj1; cj++) for (int ci = ci0; ci < ci1; ci++)
            {
                if (!IsHidden(ci, cj) && !IsHidden(ci + 1, cj) && !IsHidden(ci, cj + 1) && !IsHidden(ci + 1, cj + 1)) continue;
                int b = vs.Count;
                // LEVEL-PACK: as the chunks draw (SMOOTH-1): the ground colour per vertex, the snow cover and the packed share of the
                // top in uv0, all bilinear over the cell's four ground points, so the shader cuts the snow edge per pixel and nothing
                // is coloured cell by cell (the old way took one corner's whole colour for the cell: 0.5 m colour blocks)
                bool smooth = look != null && !GroundChunks.OldDrawing;
                Color g00 = default, g10 = default, g01 = default, g11 = default; float c00 = 0, c10 = 0, c01 = 0, c11 = 0, k00 = 0, k10 = 0, k01 = 0, k11 = 0;
                if (smooth)
                {
                    g00 = GroundChunks.GroundColourAt(Data, look, ci, cj); g10 = GroundChunks.GroundColourAt(Data, look, ci + 1, cj);
                    g01 = GroundChunks.GroundColourAt(Data, look, ci, cj + 1); g11 = GroundChunks.GroundColourAt(Data, look, ci + 1, cj + 1);
                    c00 = GroundChunks.CoverAt(Data, look, ci, cj); c10 = GroundChunks.CoverAt(Data, look, ci + 1, cj);
                    c01 = GroundChunks.CoverAt(Data, look, ci, cj + 1); c11 = GroundChunks.CoverAt(Data, look, ci + 1, cj + 1);
                    k00 = GroundChunks.PackedTopAt(Data, ci, cj); k10 = GroundChunks.PackedTopAt(Data, ci + 1, cj);
                    k01 = GroundChunks.PackedTopAt(Data, ci, cj + 1); k11 = GroundChunks.PackedTopAt(Data, ci + 1, cj + 1);
                }
                Color baseCol = look != null ? GroundChunks.ToLinear(GroundChunks.ColourAt(Data, look, ci, cj)) : snow;
                for (int sj = 0; sj <= Div; sj++) for (int si = 0; si <= Div; si++)
                {
                    int fi = ci * Div + si, fj = cj * Div + sj;
                    float h = H(fi, fj), p = PressAt(fi, fj);
                    vs.Add(new Vector3(Data.Origin.x + fi * f, h, Data.Origin.y + fj * f));
                    float l = H(fi - 1, fj), r = H(fi + 1, fj), dn = H(fi, fj - 1), up = H(fi, fj + 1);
                    ns.Add(new Vector3(-(r - l) / (2f * f), 1f, -(up - dn) / (2f * f)).normalized);
                    // trodden snow is a little greyer than fresh (S0-MOVE-4: 8% at most, was 22%: packed snow stays white)
                    if (smooth)
                    {
                        float u = si / (float)Div, t = sj / (float)Div;
                        cs.Add(GroundChunks.ToLinear(Color.Lerp(Color.Lerp(g00, g10, u), Color.Lerp(g01, g11, u), t)));
                        float cov = Mathf.Lerp(Mathf.Lerp(c00, c10, u), Mathf.Lerp(c01, c11, u), t);
                        // PIT-1: in a dug patch the cover follows the fine snow (a pit dug to the ground shows the ground, its walls stay white)
                        if (detail != null && detail.Has(SnowPatches.Owner(fi), SnowPatches.Owner(fj)))
                            cov = Mathf.Clamp01(detail.SnowF(fi, fj) / Mathf.Max(0.01f, look.snowCoverDepth));
                        // pressed snow (a footprint, a trench floor) is packed snow: it shows as packed
                        float pk = Mathf.Max(Mathf.Lerp(Mathf.Lerp(k00, k10, u), Mathf.Lerp(k01, k11, u), t), Mathf.Clamp01(p / PressShowsPacked));
                        uvs.Add(new Vector2(cov, 1f + pk));
                    }
                    else cs.Add(Color.Lerp(baseCol, baseCol * TroddenShade, Mathf.Clamp01(p / 0.3f)));
                }
                for (int sj = 0; sj < Div; sj++) for (int si = 0; si < Div; si++)
                {
                    int a = b + sj * w + si;
                    tris.Add(a); tris.Add(a + w); tris.Add(a + 1);
                    tris.Add(a + 1); tris.Add(a + w); tris.Add(a + w + 1);
                }
            }
            meshes.TryGetValue(key, out var mf);
            if (vs.Count == 0) { if (mf) { mf.sharedMesh.Clear(); mf.gameObject.SetActive(false); } return; }
            if (!mf)
            {
                var g = new GameObject($"Snow prints {tx},{tz}"); g.transform.SetParent(transform, false);
                mf = g.AddComponent<MeshFilter>(); mf.sharedMesh = new Mesh { name = $"Snow prints {tx},{tz}" };
                var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = material; meshes[key] = mf;
                if (look != null) { var block = new MaterialPropertyBlock(); block.SetColor("_SnowColor", look.snow); mr.SetPropertyBlock(block); } // as the chunks: the look's snow
            }
            mf.gameObject.SetActive(Drawn);
            var m = mf.sharedMesh; m.Clear();
            m.indexFormat = vs.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(vs); m.SetNormals(ns); m.SetColors(cs); if (uvs.Count == vs.Count) m.SetUVs(0, uvs); m.SetTriangles(tris, 0); m.RecalculateBounds();
        }
    }
}
