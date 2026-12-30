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
        public float NearAllM = 12f;           // GAP-1/2: tiles this near the focus are built in the frame they changed (no budget)
        // ONE-WORLD-1 1b fix 1: a box of snow changed at once (the drift, snowfall: GroundData.MarkSnowChanged) re-marks a trodden
        // point's tiles only when its untouched top moved more than this (m) since its tile was last built (as the chunks' RedrawEps:
        // checked against what was BUILT, so small changes add up). One-point edits (feet, shovel, fire) still mark at once. 0 = every box.
        public float RedrawEps = 0.003f;
        public int LastTiles { get; private set; } public int LastNearTiles { get; private set; } // built in the last flush (the gate's slow-frame note)
        public Vector3 Focus;                  // the tiles nearest this rebuild first (the rig sets the camera)
        public int Waiting => dirty.Count;     // tiles still to rebuild
        public float LastFlushMs { get; private set; } // the whole of the last frame's (budgeted) flush
        public float LastFullFlushMs { get; private set; }
        public int Rebuilds { get; private set; }
        public float LastRebuildMs { get; private set; }
        public int PressedPoints => press.Count;
        public int SoftEdgePoints => press.Rims; // LOAD-1: pressed points that are a soft edge only, not trail
        public int HiddenPoints => hidden.Count;
        public int Tiles => meshes.Count;
        public const uint LayerBit = 1u << 7; // on every piece's renderer (and its sheet's) besides the usual one: a pass can draw trodden snow alone

        readonly PrintBlocks press = new PrintBlocks(); // fine point (steady key) -> metres below the untouched top; also the rim-only flags
        readonly HashSet<int> hidden = new HashSet<int>();                       // ground points drawn by the fine mesh
        readonly Dictionary<int, MeshFilter> meshes = new Dictionary<int, MeshFilter>();
        readonly HashSet<int> dirty = new HashSet<int>();
        float[] drawnTop;                      // fix 1: per ground point, the untouched top its tiles were last built with (NaN = not yet)
        GroundChunks chunks; LookSettings look; Material material;
        int tilesX;

        public void Bind(GroundData data, GroundChunks groundChunks, LookSettings lookSettings, Material mat, int div = 5, float squeezePerPacked = 1.5f)
        {
            Clear();
            Data = data; chunks = groundChunks; look = lookSettings; material = mat; Div = Mathf.Max(1, div); SqueezePerPacked = squeezePerPacked;
            tilesX = Mathf.CeilToInt((data.Nx - 1) / (float)TileCells);
            drawnTop = new float[data.Nx * data.Nz]; System.Array.Fill(drawnTop, float.NaN);
            Data.CellChanged += OnCellChanged;
            Data.Shifted += OnShifted; Data.PageExported += OnPageOut; Data.PageImported += OnPageIn; Data.Reloading += OnReloading;
            rim = new byte[data.Nx * data.Nz]; if (chunks) { chunks.HideUnder = Dropped; chunks.JointTop = Joint; }
        }

        // ---- TERRAIN-1b: the ground window moved (di, dj) ground points; the world moved back by as many cells ----
        // Every fine press, lift, rim and hidden point moves with its land; the tile meshes move back (whole tiles) or are drawn again.
        // A page that leaves takes its prints into the page store (OnPageOut); they come back with it (OnPageIn).
        public int ShiftsTaken { get; private set; }
        // TERRAIN-1b: fine keys are in a steady frame (fine index + the window's running offset), so a shift changes only the offset
        int offI, offJ;
        int Fi(long k) => PrintBlocks.Sx(k) - offI;
        int Fj(long k) => PrintBlocks.Sy(k) - offJ;
        bool FineIn(int fi, int fj) => fi >= 0 && fj >= 0 && fi <= (Data.Nx - 1) * Div && fj <= (Data.Nz - 1) * Div;
        void OnShifted(int di, int dj)
        {
            ShiftsTaken++;
            if (drawnTop != null) GroundData.ShiftGrid(drawnTop, Data.Nx, Data.Nz, di, dj, float.NaN);
            int fdi = di * Div, fdj = dj * Div;
            offI += fdi; offJ += fdj;
            press.KeepOnly(offI, offJ, offI + (Data.Nx - 1) * Div, offJ + (Data.Nz - 1) * Div);
            var nl = new Dictionary<int, float>(lift.Count);
            foreach (var kv in lift) { int i = kv.Key % Data.Nx - di, j = kv.Key / Data.Nx - dj; if (Data.InRange(i, j)) nl[Data.Index(i, j)] = kv.Value; }
            lift.Clear(); foreach (var kv in nl) lift[kv.Key] = kv.Value;
            var nh = new List<int>(hidden.Count);
            foreach (var n in hidden) { int i = n % Data.Nx - di, j = n / Data.Nx - dj; if (Data.InRange(i, j)) nh.Add(Data.Index(i, j)); }
            hidden.Clear(); hidden.UnionWith(nh); System.Array.Clear(rim, 0, rim.Length); foreach (var n in hidden) Rim(n % Data.Nx, n / Data.Nx);
            fillAt.Clear();
            // the tile meshes: kept in place (ONE-WORLD-1 1b) and renumbered when the move is whole tiles, else drawn again
            int tilesZ = Mathf.CeilToInt((Data.Nz - 1) / (float)TileCells);
            if (di % TileCells == 0 && dj % TileCells == 0)
            {
                int dtx = di / TileCells, dtz = dj / TileCells;
                var nm = new Dictionary<int, MeshFilter>(meshes.Count);
                foreach (var kv in meshes)
                {
                    int tx = kv.Key % tilesX - dtx, tz = kv.Key / tilesX - dtz;
                    if (tx < 0 || tz < 0 || tx >= tilesX || tz >= tilesZ) { if (kv.Value) { sheets?.Gone(kv.Value); if (kv.Value.sharedMesh) Kill(kv.Value.sharedMesh); Kill(kv.Value.gameObject); } continue; }
                    nm[tz * tilesX + tx] = kv.Value;
                }
                meshes.Clear(); foreach (var kv in nm) meshes[kv.Key] = kv.Value;
                var nd = new List<int>(dirty.Count);
                foreach (var t in dirty) { int tx = t % tilesX - dtx, tz = t / tilesX - dtz; if (tx >= 0 && tz >= 0 && tx < tilesX && tz < tilesZ) nd.Add(tz * tilesX + tx); }
                dirty.Clear(); dirty.UnionWith(nd);
                if (late.Count > 0) { nd.Clear(); foreach (var t in late) { int tx = t % tilesX - dtx, tz = t / tilesX - dtz; if (tx >= 0 && tz >= 0 && tx < tilesX && tz < tilesZ) nd.Add(tz * tilesX + tx); } late.Clear(); late.UnionWith(nd); lateSorted = false; }
            }
            else
            {
                sheets?.Clear(); foreach (var m in meshes.Values) if (m) { if (m.sharedMesh) Kill(m.sharedMesh); Kill(m.gameObject); }
                meshes.Clear(); dirty.Clear(); if (drawnTop != null) System.Array.Fill(drawnTop, float.NaN); foreach (var n in hidden) MarkTiles(n % Data.Nx, n / Data.Nx);
                if (late.Count > 0) { late.Clear(); late.UnionWith(dirty); lateSorted = false; }
            }
        }
        const string PrintsKey = "prints.press", HiddenKey = "prints.hidden", LiftKey = "prints.lift", RimKey = "prints.rim"; // RimKey (LOAD-1): x, y of the soft-edge points among the presses; an older save has none
        void OnPageOut(GroundData.Page p, int i0, int j0)
        {
            int f0 = i0 * Div, g0 = j0 * Div, f1 = (i0 + p.W) * Div, g1 = (j0 + p.H) * Div;
            List<float> pr = press.Collect(f0 + offI, g0 + offJ, f1 + offI, g1 + offJ), hd = null, lf = null;
            if (pr != null) p.Changed = true;
            foreach (var n in hidden) { int i = n % Data.Nx - i0, j = n / Data.Nx - j0; if (i >= 0 && j >= 0 && i < p.W && j < p.H) { (hd ??= new List<float>()).Add(i); hd.Add(j); } }
            foreach (var kv in lift) { int i = kv.Key % Data.Nx - i0, j = kv.Key / Data.Nx - j0; if (i >= 0 && j >= 0 && i < p.W && j < p.H) { (lf ??= new List<float>()).Add(i); lf.Add(j); lf.Add(kv.Value); } }
            if (pr == null && hd == null && lf == null) return;
            if (p.Extra == null) p.Extra = new Dictionary<string, float[]>();
            if (pr != null) p.Extra[PrintsKey] = pr.ToArray(); if (hd != null) p.Extra[HiddenKey] = hd.ToArray(); if (lf != null) p.Extra[LiftKey] = lf.ToArray();
            if (pr != null && press.Rims > 0)
            {
                List<float> rm = null; for (int k = 0; k + 2 < pr.Count; k += 3) if (press.IsRim(Key(f0 + (int)pr[k], g0 + (int)pr[k + 1]))) { (rm ??= new List<float>()).Add(pr[k]); rm.Add(pr[k + 1]); }
                if (rm != null) p.Extra[RimKey] = rm.ToArray();
            }
        }
        void OnPageIn(GroundData.Page p, int i0, int j0)
        {
            if (p.Extra == null) return;
            int f0 = i0 * Div, g0 = j0 * Div;
            if (p.Extra.TryGetValue(PrintsKey, out var pr)) for (int k = 0; k + 2 < pr.Length; k += 3) { int fi = f0 + (int)pr[k], fj = g0 + (int)pr[k + 1]; if (FineIn(fi, fj)) press[Key(fi, fj)] = pr[k + 2]; }
            if (p.Extra.TryGetValue(RimKey, out var rm)) for (int k = 0; k + 1 < rm.Length; k += 2) { int fi = f0 + (int)rm[k], fj = g0 + (int)rm[k + 1]; if (FineIn(fi, fj) && press.ContainsKey(Key(fi, fj))) press.AddRim(Key(fi, fj)); }
            if (p.Extra.TryGetValue(LiftKey, out var lf)) for (int k = 0; k + 2 < lf.Length; k += 3) { int i = i0 + (int)lf[k], j = j0 + (int)lf[k + 1]; if (Data.InRange(i, j)) lift[Data.Index(i, j)] = lf[k + 2]; }
            if (p.Extra.TryGetValue(HiddenKey, out var hd)) for (int k = 0; k + 1 < hd.Length; k += 2) { int i = i0 + (int)hd[k], j = j0 + (int)hd[k + 1]; if (Data.InRange(i, j)) Hide(i, j); }
        }

        public void Clear()
        {
            if (Data != null) { Data.CellChanged -= OnCellChanged; Data.Shifted -= OnShifted; Data.PageExported -= OnPageOut; Data.PageImported -= OnPageIn; Data.Reloading -= OnReloading; } LoadEnds();
            if (chunks && chunks.HideUnder == (System.Func<int, int, bool>)Dropped) { chunks.HideUnder = null; chunks.JointTop = null; }
            if (rim != null) System.Array.Clear(rim, 0, rim.Length);
            sheets?.Clear(); foreach (var m in meshes.Values) if (m) { if (m.sharedMesh) Kill(m.sharedMesh); Kill(m.gameObject); }
            meshes.Clear(); press.Clear(); lift.Clear(); offI = offJ = 0; hidden.Clear(); dirty.Clear(); Rebuilds = 0;
        }
        void OnDestroy() => Clear();
        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        // draw the fine layer or not (the checks' before/after; presses are still recorded while off)
        public bool Drawn { get; private set; } = true;
        public void SetDrawn(bool on)
        {
            if (on == Drawn) return; Drawn = on; sheets?.Show(on);
            foreach (var m in meshes.Values) if (m) m.gameObject.SetActive(on && m.sharedMesh && m.sharedMesh.vertexCount > 0);
            if (!chunks) return;
            chunks.HideUnder = on ? Dropped : (System.Func<int, int, bool>)null; chunks.JointTop = on ? Joint : (System.Func<int, int, float, float>)null;
            foreach (var n in hidden) chunks.Touch(n % Data.Nx, n / Data.Nx);
            chunks.Flush();
        }

        public bool IsHidden(int i, int j) => Data != null && Data.InRange(i, j) && hidden.Contains(Data.Index(i, j));

        // ---- queries ----
        // the snow top as if nothing had pressed it (the packing in the ground grid squeezed the surface down; this undoes that)
        // SNOW-SMOTHER: packed snow THROWN here was never squeezed (the grid counts all packed snow over the born crust as pressed):
        // `lift` keeps that share per ground point and the untouched top leaves it out, so a thrown load is drawn at its own height
        public float UntouchedTop(float x, float z)
        {
            if (lift.Count == 0) return Data.SurfaceHeight(x, z) + Data.PressedDepth(x, z) * SqueezePerPacked;
            float fx = Mathf.Clamp((x - Data.Origin.x) / Data.Cell, 0f, Data.Nx - 1.001f), fz = Mathf.Clamp((z - Data.Origin.y) / Data.Cell, 0f, Data.Nz - 1.001f);
            int i = (int)fx, j = (int)fz; float tx = fx - i, tz = fz - j;
            float e = Mathf.Lerp(Mathf.Lerp(Squeezed(i, j), Squeezed(i + 1, j), tx), Mathf.Lerp(Squeezed(i, j + 1), Squeezed(i + 1, j + 1), tx), tz);
            return Data.SurfaceHeight(x, z) + e;
        }
        // HARD-1 C9: shade the fine mesh with the chunks' normals (off = its own slope from the fine heights, as before)
        public bool ChunkNormals = true;
        // the chunk's vertex normal at ground point (i, j), its formula (GroundChunks.Fill): the near stencil slerped to the wide one
        Vector3 ChunkNormal(int gi, int gj)
        {
            var d = Data; gi = Mathf.Clamp(gi, 0, d.Nx - 1); gj = Mathf.Clamp(gj, 0, d.Nz - 1);
            float l = d.SurfaceAt(Mathf.Max(gi - 1, 0), gj), r = d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), gj);
            float b = d.SurfaceAt(gi, Mathf.Max(gj - 1, 0)), fw = d.SurfaceAt(gi, Mathf.Min(gj + 1, d.Nz - 1));
            float sx = (Mathf.Min(gi + 1, d.Nx - 1) - Mathf.Max(gi - 1, 0)) * d.Cell, sz = (Mathf.Min(gj + 1, d.Nz - 1) - Mathf.Max(gj - 1, 0)) * d.Cell;
            var n = new Vector3(-(r - l) / sx, 1f, -(fw - b) / sz).normalized;
            if (GroundChunks.OldEdge || GroundChunks.OldDrawing) return n;
            int k = Mathf.Max(1, GroundChunks.EdgeWide), il = Mathf.Max(gi - k, 0), ir = Mathf.Min(gi + k, d.Nx - 1), jb = Mathf.Max(gj - k, 0), jf = Mathf.Min(gj + k, d.Nz - 1);
            var wide = new Vector3(-(d.SurfaceAt(ir, gj) - d.SurfaceAt(il, gj)) / ((ir - il) * d.Cell), 1f, -(d.SurfaceAt(gi, jf) - d.SurfaceAt(gi, jb)) / ((jf - jb) * d.Cell)).normalized;
            return Vector3.Slerp(n, wide, GroundChunks.EdgeBlend);
        }
        // SNOW-PLATE: the ground's bend at a ground point (GroundChunks.Fill's formula: lip light, foot dark), which the shader shades by.
        // Where nothing is pressed it is the chunk's own number, so the fine mesh meets the ground with no edge to see; under the prints
        // it is the bend of the snow as it was before the tread (the prints shade by their own slopes). false = none, as it was: at the
        // foot of a steep face the piece then stood out as a pale panel with straight sides.
        public bool GroundBend = true;
        float BendAt(int i, int j)
        {
            if (GroundChunks.OldEdge || GroundChunks.OldDrawing) return 0f;
            bool was = IsHidden(i, j); int nx = Data.Nx - 1, nz = Data.Nz - 1;
            float T(int a, int b) { a = Mathf.Clamp(a, 0, nx); b = Mathf.Clamp(b, 0, nz); return was ? UntouchedTopAt(a, b) : Data.SurfaceAt(a, b); }
            float dg = 0.5f * (T(i - 1, j - 1) + T(i + 1, j - 1) + T(i - 1, j + 1) + T(i + 1, j + 1));
            return Mathf.Clamp((T(i - 1, j) + T(i + 1, j) + T(i, j - 1) + T(i, j + 1) + dg - 6f * T(i, j)) / (6f * Data.Cell), -1f, 1f);
        }
        float UntouchedTopAt(int i, int j) => Data.SurfaceAt(i, j) + Squeezed(i, j);
        // HARD-1 (Lead 12-13): the packed look at a grid point as the snow was before the body packed it (its loose plus what the walk
        // squeezed out of it). In a thin fresh layer the body's packing took all the loose snow, so the chunks' own share read 'packed
        // crust' on every point under the walk and the fine mesh blended it into a metre-wide dark smear along the line; now only the
        // prints themselves (the press term) show as packed.
        float PackedLookAt(int i, int j)
        {
            if (!Data.InRange(i, j) || Data.PackedAt(i, j) <= 0.005f) return 0f;
            return 1f - Mathf.Clamp01((Data.LooseAt(i, j) + Squeezed(i, j)) / GroundChunks.LooseHidesPacked);
        }
        float Squeezed(int i, int j) { float e = Data.PressedAt(i, j) * SqueezePerPacked; return lift.Count > 0 && lift.TryGetValue(Data.Index(i, j), out var l) ? Mathf.Max(0f, e - l) : e; }
        readonly Dictionary<int, float> lift = new Dictionary<int, float>();
        // the drawn snow top here: the ground's surface where nothing pressed, else the untouched top minus the press
        public float TopHeight(float x, float z)
        {
            if (Data == null) return 0f;
            Data.Nearest(x, z, out int i, out int j);
            if (!hidden.Contains(Data.Index(i, j))) return Data.SurfaceHeight(x, z);
            return UntouchedTop(x, z) - PressAt(Mathf.RoundToInt((x - Data.Origin.x) / Fine), Mathf.RoundToInt((z - Data.Origin.y) / Fine));
        }
        // S0-MOVE-4: how far the snow at the nearest fine point was pressed below its untouched top (0 = not trodden)
        // SNOW-SMOTHER: a soft rim alone is drawn, not trail (the walk reads this: the rims cost what the snow beside a track always did)
        public float PressDepth(float x, float z) { if (Data == null) return 0f; int fi = Mathf.RoundToInt((x - Data.Origin.x) / Fine), fj = Mathf.RoundToInt((z - Data.Origin.y) / Fine); return press.Rims > 0 && press.IsRim(Key(fi, fj)) ? 0f : PressAt(fi, fj); }
        public float PressAt(int fi, int fj) => press.TryGetValue(Key(fi, fj), out var p) ? p : 0f;
        long Key(int fi, int fj) => PrintBlocks.Make(fi + offI, fj + offJ);

        // ---- presses ----
        // SNOW-SMOTHER (director 12-13: "footsteps on a pile must not leave knife edges"): a track's edge is a soft rim, not a wall. Past
        // the track's radius the cut rises from its floor to the untouched top over a band of 1.5 x its depth / RimSlope (at most
        // RimMaxM), eased at both ends (smoothstep: steepest RimSlope in the middle). Draw only, as the cut itself. 0 = the old wall.
        public float RimSlope = 1.2f, RimMaxM = 1f;
        // a round press (a body's track): every fine point within r goes down to floorY (never below the firm support), then the rim
        public int PressDisc(float x, float z, float r, float floorY)
        {
            float reach = r + (RimSlope > 0f ? RimMaxM : 0f);
            int c = Mathf.CeilToInt(reach / Fine), n = 0;
            int ci = Mathf.RoundToInt((x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine, dx = px - x, dz = pz - z, d2 = dx * dx + dz * dz;
                if (d2 > reach * reach) continue;
                if (d2 <= r * r) { if (PressPoint(fi, fj, px, pz, floorY)) n++; continue; }
                if (RimSlope > 0f && PressRim(fi, fj, px, pz, floorY, Mathf.Sqrt(d2) - r)) n++;
            }
            return n;
        }
        bool PressRim(int fi, int fj, float px, float pz, float floorY, float outM, float maxM = -1f)
        {
            if (!Data.Contains(px, pz)) return false;
            float top = UntouchedTop(px, pz), want = top - Mathf.Max(floorY, Data.FirmHeight(px, pz)); if (want <= 0.005f) return false;
            float band = Mathf.Clamp(1.5f * want / RimSlope, Mathf.Min(1.5f * Fine, maxM > 0f ? maxM : 1.5f * Fine), maxM > 0f ? maxM : RimMaxM), t = outM / band; if (t >= 1f) return false;
            return PressPoint(fi, fj, px, pz, top - want * (1f - Mathf.SmoothStep(0f, 1f, t)), true);
        }

        // SNOW-SMOTHER: snow landed on ground points (key i << 32 | j, metres; a shovel load): the prints under it fill first. A fine
        // point's press drops by k x the snow landed there (bilinear over its cell's points), but the drawn top never rises above the
        // grid's own snow surface (thrown snow lands part packed, which the untouched top counts as squeezed); a print filled to it is gone.
        readonly Dictionary<int, float> fillAt = new Dictionary<int, float>();
        public int Fill(List<(long K, float M, float Packed)> landed, float k)
        {
            if (Data == null || landed == null || landed.Count == 0 || k <= 0f) return 0;
            fillAt.Clear(); int i0 = int.MaxValue, j0 = int.MaxValue, i1 = int.MinValue, j1 = int.MinValue;
            foreach (var kv in landed)
            {
                int i = (int)(kv.K >> 32), j = (int)(uint)(kv.K & 0xffffffffL); if (!Data.InRange(i, j)) continue;
                if (kv.Packed > 0f) { int ix = Data.Index(i, j); lift[ix] = (lift.TryGetValue(ix, out var l0) ? l0 : 0f) + kv.Packed * SqueezePerPacked; MarkTiles(i, j); }
                if (kv.M <= 0f) continue;
                fillAt[Data.Index(i, j)] = kv.M; i0 = Mathf.Min(i0, i); j0 = Mathf.Min(j0, j); i1 = Mathf.Max(i1, i); j1 = Mathf.Max(j1, j);
            }
            if (fillAt.Count == 0) return 0;
            float L(int i, int j) => Data.InRange(i, j) && fillAt.TryGetValue(Data.Index(i, j), out var v) ? v : 0f;
            int n = 0;
            for (int fj = Mathf.Max(0, (j0 - 1) * Div); fj <= (j1 + 1) * Div; fj++) for (int fi = Mathf.Max(0, (i0 - 1) * Div); fi <= (i1 + 1) * Div; fi++)
            {
                long key = Key(fi, fj); if (!press.TryGetValue(key, out var had)) continue;
                int ci = fi / Div, cj = fj / Div; float tx = (fi - ci * Div) / (float)Div, tz = (fj - cj * Div) / (float)Div;
                float d = Mathf.Lerp(Mathf.Lerp(L(ci, cj), L(ci + 1, cj), tx), Mathf.Lerp(L(ci, cj + 1), L(ci + 1, cj + 1), tx), tz);
                if (d <= 0f) continue;
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine, least = Mathf.Max(0f, UntouchedTop(px, pz) - Data.SurfaceHeight(px, pz));
                float now = Mathf.Max(had - k * d, least); if (now <= 0.002f) press.Remove(key); else press[key] = now;
                MarkTiles(ci, cj); n++;
            }
            // Lead 12-13: a fill must not leave a knife edge either (a filled print beside one it did not reach): round the old
            // prints where it landed, by raising floors only, so no drawn step there is steeper than FillSlope
            if (n > 0 && FillSlope > 0f)
            {
                int a0 = Mathf.Max(0, (i0 - 1) * Div), b0 = Mathf.Max(0, (j0 - 1) * Div), a1 = (i1 + 1) * Div, b1 = (j1 + 1) * Div; float most = FillSlope * Fine;
                float Top(int fi, int fj) => UntouchedTop(Data.Origin.x + fi * Fine, Data.Origin.y + fj * Fine) - PressAt(fi, fj);
                for (int pass = 0; pass < 4; pass++)
                    for (int fj = b0; fj <= b1; fj++) for (int fi = a0; fi <= a1; fi++)
                    {
                        long key = Key(fi, fj); if (!press.TryGetValue(key, out var had)) continue;
                        float ut = UntouchedTop(Data.Origin.x + fi * Fine, Data.Origin.y + fj * Fine), top = ut - had;
                        float need = Mathf.Max(Mathf.Max(Top(fi + 1, fj), Top(fi - 1, fj)), Mathf.Max(Top(fi, fj + 1), Top(fi, fj - 1))) - most;
                        if (top >= need) continue;
                        float now = Mathf.Max(0f, ut - need); if (now <= 0.002f) press.Remove(key); else press[key] = now;
                        MarkTiles(fi / Div, fj / Div);
                    }
            }
            return n;
        }
        [System.NonSerialized] public float FillSlope = 2f; // Lead 12-13: steepest drawn step a fill leaves among old prints (rise over run)

        // HARD-1 C10 (director 12-13: "have it affected by the foot step"): one foot's print, an oval `halfLength` along `forward`
        // and `halfWidth` across, pressed to floorY, with the soft rim round it (PressRim: the cut eases up to the untouched top), so
        // a print has no square grid edge. The fine grid (Fine, 0.1 m at Div 5) is the limit: a sole is about 2 x 3 points, the rim
        // rounds it. Prints overlap into a path only where feet land again and again.
        public int PressSole(Vector3 centre, Vector3 forward, float halfLength, float halfWidth, float floorY, float rimMaxM = -1f)
        {
            if (Data == null) return 0;
            float rimMax = rimMaxM > 0f ? Mathf.Min(rimMaxM, 0.3f) : Mathf.Min(RimMaxM, 0.3f);
            var f = new Vector2(forward.x, forward.z); if (f.sqrMagnitude < 1e-6f) f = Vector2.up; f.Normalize();
            var side = new Vector2(f.y, -f.x);
            float reach = Mathf.Max(halfLength, halfWidth) + (RimSlope > 0f ? rimMax : 0f);
            int c = Mathf.CeilToInt(reach / Fine), n = 0;
            int ci = Mathf.RoundToInt((centre.x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((centre.z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine; var d = new Vector2(px - centre.x, pz - centre.z);
                float u = Vector2.Dot(d, f) / Mathf.Max(0.01f, halfLength), v = Vector2.Dot(d, side) / Mathf.Max(0.01f, halfWidth), e = Mathf.Sqrt(u * u + v * v);
                if (e <= 1f) { if (PressPoint(fi, fj, px, pz, floorY)) n++; continue; }
                // outside the oval: the distance out, measured across the sole's narrow side
                float outM = (e - 1f) * Mathf.Min(halfLength, halfWidth);
                if (RimSlope > 0f && outM < rimMax && PressRim(fi, fj, px, pz, floorY, outM, rimMax)) n++;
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

        // SNOW-PLATE: no print on ground steeper than he can stand on (the move rules' limit, handed over each frame by Loop/WorldFeet; 50 deg without it): pushing at a face pressed a cut into
        // it whose walls ran up to the high side. The slope is of the snow as it was before any tread, so his own trench walls do not count;
        // a point on a cell's edge is refused if a cell on either side is too steep. 0 = everywhere, as before. Old prints stay as saved.
        [System.NonSerialized] public float SteepDeg = 50f;
        bool TooSteep(int fi, int fj)
        {
            int c1 = Mathf.FloorToInt(fi / (float)Div), r1 = Mathf.FloorToInt(fj / (float)Div), c0 = fi % Div == 0 ? c1 - 1 : c1, r0 = fj % Div == 0 ? r1 - 1 : r1;
            float most = Mathf.Tan(SteepDeg * Mathf.Deg2Rad) * Data.Cell; most *= most;
            for (int j = r0; j <= r1; j++) for (int i = c0; i <= c1; i++)
            {
                if (!Data.InRange(i, j) || !Data.InRange(i + 1, j + 1)) continue;
                float a = UntouchedTopAt(i, j), b = UntouchedTopAt(i + 1, j), c = UntouchedTopAt(i, j + 1), d = UntouchedTopAt(i + 1, j + 1);
                float x = 0.5f * (b - a + d - c), z = 0.5f * (c - a + d - b); if (x * x + z * z > most) return true;
            }
            return false;
        }

        bool PressPoint(int fi, int fj, float px, float pz, float floorY, bool rim = false)
        {
            if (!Data.Contains(px, pz)) return false;
            float top = UntouchedTop(px, pz), floor = Mathf.Max(floorY, Data.FirmHeight(px, pz));
            float want = top - floor; if (want <= 0.005f) return false;
            if (SteepDeg > 0f && TooSteep(fi, fj)) return false;
            long k = Key(fi, fj);
            if (!rim) press.RemoveRim(k);
            if (press.TryGetValue(k, out var had) && had >= want - 0.002f) return false;
            if (rim && !press.ContainsKey(k)) press.AddRim(k);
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
            if (!hidden.Add(Data.Index(i, j))) return; Rim(i, j);
            if (chunks) chunks.Touch(i, j);
            MarkTiles(i, j);
        }

        // the ground changed (packing, digging, new snow): a packed point is drawn fine (its untouched top is above its surface)
        void OnCellChanged(int i, int j)
        {
            if (Data.PressedAt(i, j) > 0f) Hide(i, j); // PACKED-BASE: pressed over the born crust, not the crust itself
            int ix = Data.Index(i, j); bool own = hidden.Contains(ix); if (!own && (GroundChunks.OldSquare || rim[ix] == 0)) return; // SNOW-SQUARE: a point the edge stands on counts too: it is not trodden, but the fine piece ends on it
            // fix 1: a box mark (drift, snowfall) that left this point's drawn top as it was does not re-mark its tiles
            if (Data.InRegionMark && RedrawEps > 0f && drawnTop != null && !float.IsNaN(drawnTop[ix]) && Mathf.Abs(UntouchedTopAt(i, j) - drawnTop[ix]) <= RedrawEps) { SkippedMarks++; return; }
            MarkTiles(i, j); if (!own && Data.InRegionMark && chunks && NearJoint(i, j)) chunks.Redraw(i, j);
        }
        // SNOW-SQUARE: fine pieces and ground pieces are drawn again at different moments, each when IT moved 3 mm, so along a shared edge they stood up to 6 mm apart (dark dashes in the shape of the squares).
        // Every shared point has one height now (drawnTop), and it changes for all at once: whoever draws first after it moved more than RedrawEps sets it, the others read it.
        // rim: 1 = a trodden ground point or one beside it. Past JointFarM the ground keeps its own, coarser redraw (EpsFor): no more redraws there than before
        byte[] rim; const float JointFarM = 30f; readonly List<int> again = new List<int>();
        void Rim(int i, int j) { for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(Data.Nz - 1, j + 1); b++) for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(Data.Nx - 1, i + 1); a++) rim[Data.Index(a, b)] = 1; }
        bool NearJoint(int i, int j) { float x = Data.Origin.x + i * Data.Cell - Focus.x, z = Data.Origin.y + j * Data.Cell - Focus.z; return x * x + z * z < JointFarM * JointFarM; }
        float Shared(int i, int j)
        {
            int ix = Data.Index(i, j); float now = UntouchedTopAt(i, j), was = drawnTop[ix]; if (!float.IsNaN(was) && Mathf.Abs(now - was) <= RedrawEps) return was;
            drawnTop[ix] = now; return now;
        }
        float Joint(int i, int j, float y) => GroundChunks.OldSquare || rim[Data.Index(i, j)] == 0 || IsHidden(i, j) ? y : JointMoved(i, j);
        float JointMoved(int i, int j) { float was = drawnTop[Data.Index(i, j)], y = Shared(i, j); if (y != was && !float.IsNaN(was)) MarkTiles(i, j); return y; }
        // the height a piece draws its ground point at. On its own border, if that moves a height another piece still stands on, that piece is drawn again too
        float PieceTop(int i, int j, int tx, int tz)
        {
            int ix = Data.Index(i, j); bool bx = i % TileCells == 0, bz = j % TileCells == 0; if (GroundChunks.OldSquare || rim[ix] == 0 || IsHidden(i, j) && !bx && !bz) { float t = UntouchedTopAt(i, j); drawnTop[ix] = t; return t; }
            float was = drawnTop[ix], y = Shared(i, j); if (float.IsNaN(was) || y == was) return y;
            for (int b = bz ? j / TileCells - 1 : tz; b <= (bz ? j / TileCells : tz); b++) for (int a = bx ? i / TileCells - 1 : tx; a <= (bx ? i / TileCells : tx); a++) if ((a != tx || b != tz) && a >= 0 && b >= 0 && a < tilesX && meshes.ContainsKey(b * tilesX + a)) again.Add(b * tilesX + a);
            if (!IsHidden(i, j) && chunks && NearJoint(i, j)) chunks.Redraw(i, j); return y;
        }
        public int SkippedMarks { get; private set; } // fix 1: box marks that changed nothing drawn (gates)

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
            if (dirty.Count == 0 || Data == null) return;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int round = 0; dirty.Count > 0 && round < 4; round++) { order.Clear(); order.AddRange(dirty); foreach (var t in order) { BuildOne(t); dirty.Remove(t); } Again(); }
            dirty.Clear(); if (loading) LoadEnds();
            LastFullFlushMs = (float)sw.Elapsed.TotalMilliseconds; // not a frame's cost: the budgeted flush is (LastFlushMs)
        }
        // S0-MOVE-4: in Play, at most BudgetMs a frame, the tiles nearest Focus first; at least one tile a frame
        public void FlushBudget()
        {
            if (dirty.Count == 0 || Data == null) { LastFlushMs = 0f; return; }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            order.Clear(); if (late.Count == 0) order.AddRange(dirty); else { float sp = TileCells * Data.Cell; foreach (var t in dirty) if (!late.Contains(t) || TileDist(t, sp) <= NearAllM * NearAllM) order.Add(t); }
            if (order.Count > 1)
            {
                float span = TileCells * Data.Cell;
                order.Sort((a, b) => TileDist(a, span).CompareTo(TileDist(b, span)));
            }
            // GAP-1: the tiles within NearAllM of the focus are built this frame whatever the budget (their ground chunks are redrawn
            // this frame too: GroundChunks.NearAllM), so a trodden point is never dropped without its fine mesh over it
            float span2 = TileCells * Data.Cell, nearSq = NearAllM * NearAllM; LastTiles = 0; LastNearTiles = 0;
            foreach (var t in order)
            {
                bool near = TileDist(t, span2) <= nearSq;
                if (!near && LastTiles > LastNearTiles && sw.Elapsed.TotalMilliseconds >= BudgetMs) break; // at least one far tile a frame, as before
                BuildOne(t); dirty.Remove(t); LastTiles++; if (near) LastNearTiles++;
            }
            // SNOW-SQUARE: what those builds moved on a shared edge (the pieces beside them, the ground they stand on) is drawn in this same frame when it is near, or the edge stood open for one frame, as wide as the whole step (14 cm when a hollow becomes a pit)
            for (int round = 0; round < 4 && !GroundChunks.OldSquare; round++)
            {
                Again(); bool held = chunks && chunks.ShiftedThisFrame; if (chunks && !held) chunks.FlushNearNow();
                order.Clear(); foreach (var t in dirty) if (TileDist(t, span2) <= nearSq) order.Add(t); if (order.Count == 0) break;
                foreach (var t in order) { BuildOne(t); dirty.Remove(t); LastTiles++; LastNearTiles++; }
            }
            Again(); LastFlushMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        void Again() { foreach (var t in again) dirty.Add(t); again.Clear(); }
        readonly List<int> order = new List<int>();
        float TileDist(int t, float span)
        {
            float cx = Data.Origin.x + (t % tilesX + 0.5f) * span - Focus.x, cz = Data.Origin.y + (t / tilesX + 0.5f) * span - Focus.z;
            return cx * cx + cz * cz;
        }
        public const int RebuiltSoonFrames = 10; public int RebuiltSoon { get; private set; }
        readonly Dictionary<int, int> builtAt = new Dictionary<int, int>();
        void BuildOne(int t)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            BuildTile(t % tilesX, t / tilesX); Rebuilds++; if (loading) LateDone(t);
            LastRebuildMs = (float)sw.Elapsed.TotalMilliseconds;
            // PRINT-COST (profile): a tile built again within RebuiltSoonFrames of its last build (a foot still sinking)
            int fr = Time.frameCount; if (builtAt.TryGetValue(t, out int was) && fr - was <= RebuiltSoonFrames) RebuiltSoon++; builtAt[t] = fr;
        }
        // LOAD-1: a load drops the ground under every print at once; at 3 ms a frame a big raid's tracks stood as slabs for 17-57 s, and drawn
        // all at once they held the picture longer the more there were. So, from a load until every piece that waited then is drawn:
        // - all within LoadSeeM of him, all round (nearer in a thick fog: as far as it lets him see), is drawn in the loading frame;
        // - farther off the ground is not dropped until its pieces are ready: he sees the packed ground's own surface there, never a slab;
        // - the rest come nearest first in the frames after it, LoadBudgetMs a frame and less after a slow frame, in squares of LoadSq m, so each
        //   ground chunk is redrawn few times. The pieces, the joining into sheets and the ground's redraw each have a frame of their own
        public float LoadSeeM = 60f, LoadBudgetMs = 3f, LoadNearMs = 2f, LoadSlowMs = 21f; const float LoadSq = 16f, LoadLeastMs = 0.5f;
        readonly HashSet<int> late = new HashSet<int>(); readonly HashSet<Vector2Int> held = new HashSet<Vector2Int>(); readonly Queue<Vector2Int> done = new Queue<Vector2Int>();
        readonly Dictionary<Vector2Int, List<int>> lateIn = new Dictionary<Vector2Int, List<int>>(); readonly Dictionary<Vector2Int, int> lateOn = new Dictionary<Vector2Int, int>(); // the waiting pieces by their middle's square; how many lie in or on a square
        bool drawAll, loading, lateSorted; int loadAt, letAt, rested; float loadR, lateMs; Vector3 loadPos;
        public int WaitingFromLoad => late.Count;
        public int LoadFramePieces { get; private set; } public float LoadFrameMs { get; private set; } // drawn in the loading frame itself
        public int LoadLaterMost { get; private set; } public float LoadLaterMs { get; private set; }   // the most drawn, and the longest it took, in one frame after it
        void OnReloading() { held.Clear(); done.Clear(); drawAll = true; loadAt = Time.frameCount; if (!loading) { loading = true; Application.onBeforeRender += LoadNow; } }
        void LoadEnds()
        {
            bool cut = drawAll || held.Count > 0; late.Clear(); lateIn.Clear(); lateOn.Clear(); held.Clear(); done.Clear(); drawAll = false; if (loading) { loading = false; Application.onBeforeRender -= LoadNow; }
            if (cut && chunks && Data != null) foreach (var h in hidden) chunks.Touch(h % Data.Nx, h / Data.Nx);
        }
        static int Sq(float v) => Mathf.FloorToInt(v / LoadSq);
        // the load sets the chunks' focus to where he is put before it draws them
        bool Far(float x, float z) { var p = drawAll && chunks ? chunks.Focus : loadPos; float r = drawAll ? LoadReach() : loadR; x -= p.x; z -= p.z; return x * x + z * z > r * r; }
        float LoadReach() => Mathf.Min(LoadSeeM, FogHidesM() + 5f); // the camera stands a few metres behind him
        // the ground chunks ask this: drop the point under the fine mesh? Not while it is far and a square it lies in or on waits
        public bool Dropped(int i, int j)
        {
            if (!IsHidden(i, j)) return false; if (!drawAll && held.Count == 0) return true;
            float x = Data.Origin.x + i * Data.Cell, z = Data.Origin.y + j * Data.Cell; if (!Far(x, z)) return true; if (drawAll) return false;
            int x0 = Sq(x - 0.01f), x1 = Sq(x + 0.01f), z0 = Sq(z - 0.01f), z1 = Sq(z + 0.01f); bool H(int a, int b) => held.Contains(new Vector2Int(a, b));
            return !H(x0, z0) && (x1 == x0 || !H(x1, z0)) && (z1 == z0 || !H(x0, z1)) && (x1 == x0 || z1 == z0 || !H(x1, z1));
        }
        // the squares a piece lies in or on (its edge counts): one, two or four
        readonly Vector2Int[] on = new Vector2Int[4];
        int On(int t)
        {
            float span = TileCells * Data.Cell, x = Data.Origin.x + (t % tilesX) * span, z = Data.Origin.y + (t / tilesX) * span; int x0 = Sq(x - 0.01f), x1 = Sq(x + span + 0.01f), z0 = Sq(z - 0.01f), z1 = Sq(z + span + 0.01f), n = 0;
            on[n++] = new Vector2Int(x0, z0); if (x1 != x0) on[n++] = new Vector2Int(x1, z0); if (z1 != z0) { on[n++] = new Vector2Int(x0, z1); if (x1 != x0) on[n++] = new Vector2Int(x1, z1); } return n;
        }
        void SortLate()
        {
            lateSorted = true; lateIn.Clear(); lateOn.Clear(); done.Clear(); float span = TileCells * Data.Cell;
            foreach (var t in late)
            {
                var q = new Vector2Int(Sq(Data.Origin.x + (t % tilesX + 0.5f) * span), Sq(Data.Origin.y + (t / tilesX + 0.5f) * span)); if (!lateIn.TryGetValue(q, out var l)) lateIn[q] = l = new List<int>(); l.Add(t);
                for (int k = On(t) - 1; k >= 0; k--) { lateOn.TryGetValue(on[k], out int n); lateOn[on[k]] = n + 1; }
            }
            foreach (var q in held) if (!lateOn.ContainsKey(q)) done.Enqueue(q);
        }
        void LateDone(int t)
        {
            if (!late.Remove(t) || !lateSorted) return;
            for (int k = On(t) - 1; k >= 0; k--) if (lateOn.TryGetValue(on[k], out int n)) { if (n > 1) lateOn[on[k]] = n - 1; else { lateOn.Remove(on[k]); if (held.Contains(on[k])) done.Enqueue(on[k]); } }
        }
        // a mesh goes to the graphics card when it is first seen: thousands of new pieces did so in the frame he first turned or walked (50-90 ms)
        void ToCard(int t) { if (meshes.TryGetValue(t, out var mf) && mf && mf.sharedMesh && mf.sharedMesh.vertexCount > 0) mf.sharedMesh.UploadMeshData(false); }
        // the loading frame, after every LateUpdate and before the rendering
        void LoadNow()
        {
            if (Data == null || !Application.isPlaying) { LoadEnds(); return; } if (!drawAll) return;
            var sw = System.Diagnostics.Stopwatch.StartNew(); int n = 0; float span = TileCells * Data.Cell; loadPos = chunks ? chunks.Focus : Focus; loadR = LoadReach(); drawAll = false;
            late.Clear(); late.UnionWith(dirty); lateSorted = false; held.Clear(); LoadLaterMost = 0; LoadLaterMs = 0f; lateMs = LoadBudgetMs; rested = 0; order.Clear();
            foreach (var t in late)
            {   // the piece's nearest edge; a metre more than the ground was dropped, he may have moved a little since
                float x = Data.Origin.x + (t % tilesX) * span - loadPos.x, z = Data.Origin.y + (t / tilesX) * span - loadPos.z, dx = Mathf.Max(x, -x - span, 0f), dz = Mathf.Max(z, -z - span, 0f); if (dx * dx + dz * dz <= (loadR + 1f) * (loadR + 1f)) order.Add(t);
            }
            foreach (var t in order) { BuildOne(t); ToCard(t); dirty.Remove(t); n++; }
            SortLate(); foreach (var q in lateOn.Keys) held.Add(q);
            if (chunks) foreach (var h in hidden) { int i = h % Data.Nx, j = h / Data.Nx; if (Far(Data.Origin.x + i * Data.Cell, Data.Origin.y + j * Data.Cell) && Dropped(i, j)) chunks.Touch(i, j); }
            LoadFramePieces = n; LoadFrameMs = (float)sw.Elapsed.TotalMilliseconds; if (late.Count == 0) LoadEnds();
        }
        // a square with no waiting piece left: its ground is dropped, and redrawn in the next frame
        bool LetGo()
        {
            while (done.Count > 0)
            {
                var q = done.Dequeue(); if (lateOn.ContainsKey(q) || !held.Remove(q) || !chunks) continue; bool any = false; int c = Mathf.CeilToInt(LoadSq / Data.Cell), i0 = Mathf.FloorToInt((q.x * LoadSq - Data.Origin.x) / Data.Cell), j0 = Mathf.FloorToInt((q.y * LoadSq - Data.Origin.y) / Data.Cell);
                for (int j = j0; j <= j0 + c + 1; j++) for (int i = i0; i <= i0 + c + 1; i++) if (IsHidden(i, j) && Dropped(i, j)) { chunks.Touch(i, j); any = true; }
                if (any) return true;
            }
            return false;
        }
        // the waiting square nearest the camera, and how far off its nearest edge is
        float Next(out Vector2Int at)
        {
            at = default; float best = float.MaxValue;
            foreach (var q in lateIn.Keys) { float x = q.x * LoadSq - Focus.x, z = q.y * LoadSq - Focus.z, dx = Mathf.Max(x, -x - LoadSq, 0f), dz = Mathf.Max(z, -z - LoadSq, 0f), d = dx * dx + dz * dz; if (d < best) { best = d; at = q; } }
            return best == float.MaxValue ? best : Mathf.Sqrt(best);
        }
        // a frame after a load: true = this frame joins sheets. The pieces nearest him (the camera) first, by squares
        bool FlushLate()
        {
            if (!loading || drawAll) return true; if (Data == null) return false; if (!lateSorted) SortLate();
            float dt = Time.unscaledDeltaTime * 1000f; lateMs = dt > LoadSlowMs ? Mathf.Max(LoadLeastMs, lateMs * 0.5f) : Mathf.Min(LoadBudgetMs, lateMs + 0.25f);
            // he has walked and comes near a square that still waits: it may not wait any longer, whatever the frame costs. A share of the time
            // then, not of the frame, so slow frames do not starve it (standing, all within his reach was drawn in the loading frame)
            bool near = chunks && new Vector2(chunks.Focus.x - loadPos.x, chunks.Focus.z - loadPos.z).sqrMagnitude > 2.25f && Next(out _) < LoadReach() + LoadSq * 0.5f; float limit = near ? LoadNearMs * Mathf.Clamp(dt / 20f, 1f, 4f) : lateMs;
            if (!near && (letAt == Time.frameCount - 1 || chunks && chunks.Waiting > 0) && rested < 3) { rested++; return false; } rested = 0; // the ground is being redrawn
            bool join = Time.frameCount % 2 == 0; if (join && !near) return true;
            if (LetGo()) letAt = Time.frameCount; int n = 0; var sw = System.Diagnostics.Stopwatch.StartNew();
            while (late.Count > 0 && sw.Elapsed.TotalMilliseconds < limit)
            {
                if (Next(out var at) == float.MaxValue) { SortLate(); break; } var l = lateIn[at];
                while (l.Count > 0 && sw.Elapsed.TotalMilliseconds < limit) { int t = l[l.Count - 1]; l.RemoveAt(l.Count - 1); if (!late.Contains(t)) continue; dirty.Remove(t); BuildOne(t); ToCard(t); n++; }
                if (l.Count == 0) lateIn.Remove(at);
            }
            float ms = (float)sw.Elapsed.TotalMilliseconds; if (n > LoadLaterMost) LoadLaterMost = n; if (ms > LoadLaterMs) LoadLaterMs = ms;
            if (late.Count == 0 && held.Count == 0) LoadEnds(); return join;
        }
        // from here on the ground is the fog's own colour (all but 1 part in 500 of it; the ground's shader has the plain fog and no more)
        static float FogHidesM()
        {
            if (!RenderSettings.fog) return float.MaxValue; float d = Mathf.Max(1e-5f, RenderSettings.fogDensity), k = Mathf.Log(500f);
            return RenderSettings.fogMode == FogMode.Linear ? Mathf.Max(RenderSettings.fogStartDistance, RenderSettings.fogEndDistance) : RenderSettings.fogMode == FogMode.Exponential ? k / d : Mathf.Sqrt(k) / d;
        }
        void LateUpdate()
        {
            using (pLate.Auto())
            {
                if (!Application.isPlaying) { Flush(); return; }
                if (drawAll) { if (Time.frameCount <= loadAt + 1) return; LoadNow(); } // no picture was asked for since
                bool join = FlushLate(); FlushBudget(); if (join) JoinStill();
            }
        }
        // still tiles are drawn as sheets of 8 x 8 m (PrintSheets): a raid's tracks cost a few draw calls, not one a tile. Play only
        PrintSheets sheets;
        void JoinStill() { if (Data == null || meshes.Count == 0 || !ProbeJoins) return; sheets ??= new PrintSheets(transform); using (pJoin.Auto()) sheets.Tick(TileCells * Data.Cell); }
        static readonly Unity.Profiling.ProfilerMarker pJoin = new("GE.Prints.Join");
        public void ProbeApart(bool on) => sheets?.Apart(on); // the checks' before/after: each tile by itself again
        public bool ProbeJoins { get; private set; } = true; public void ProbeJoin(bool on) // the checks: off = as before there were sheets, none is made; on = made again
        { if (on == ProbeJoins) return; ProbeJoins = on; sheets?.Clear(); sheets = null; if (on) { sheets = new PrintSheets(transform); foreach (var m in meshes.Values) if (m && m.gameObject.activeSelf) sheets.Built(m, false); } }
        public (int sheets, int joined, int loose, float ms) JoinState => sheets == null ? (0, 0, meshes.Count, 0f) : (sheets.Count, sheets.Joined, sheets.Loose, sheets.LastMs);
        static readonly Unity.Profiling.ProfilerMarker pLate = new("GE.Prints.Late"), pHeights = new("GE.Prints.Heights"), pVerts = new("GE.Prints.Verts"), pUpload = new("GE.Prints.Upload");

        // S0-MOVE-4: a new look (the review light): every tile is drawn again in its colours
        public void SetLook(LookSettings lookSettings)
        {
            look = lookSettings; if (Data == null) return;
            foreach (var k in meshes.Keys) dirty.Add(k);
        }

        // LOAD-1: what a tile asks for again and again is worked out once a tile: the untouched tops and the chunk normals of its ground
        // points, and the presses of its fine points (the same numbers as before, bit for bit; a piece cost 0.36 ms, most of it these)
        float[] heights, presses, tops, bent; Vector3[] norms;
        readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); readonly List<Color> cs = new List<Color>(); readonly List<Vector2> uvs = new List<Vector2>(), bends = new List<Vector2>(); readonly List<int> tris = new List<int>();
        public float TroddenShade = 0.92f;      // the old drawing only (GroundChunks.OldDrawing)
        public float PressShowsPacked = 0.06f;  // LEVEL-PACK: pressed this deep, the fine mesh shows the snow as packed
        static bool Same(Color a, Color b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a; // Color == is only nearly equal
        void BuildTile(int tx, int tz)
        {
            int key = tz * tilesX + tx;
            vs.Clear(); ns.Clear(); cs.Clear(); uvs.Clear(); bends.Clear(); tris.Clear(); // reused: no garbage per tile
            int ci0 = tx * TileCells, cj0 = tz * TileCells, ci1 = Mathf.Min(ci0 + TileCells, Data.Nx - 1), cj1 = Mathf.Min(cj0 + TileCells, Data.Nz - 1);
            float f = Fine; int w = Div + 1;
            Color snow = look != null ? GroundChunks.ToLinear(look.snow) : Color.white;
            // the heights of the tile's fine points (and a ring of one around them for the normals), worked out once
            int fx0 = ci0 * Div - 1, fz0 = cj0 * Div - 1, hwid = (ci1 - ci0) * Div + 3, hhei = (cj1 - cj0) * Div + 3;
            if (heights == null || heights.Length < hwid * hhei) { heights = new float[hwid * hhei]; presses = new float[hwid * hhei]; }
            // the ground points under them: one more on each side
            int px0 = Mathf.Max(ci0 - 1, 0), pz0 = Mathf.Max(cj0 - 1, 0), pwid = Mathf.Min(ci1 + 1, Data.Nx - 1) - px0 + 1, phei = Mathf.Min(cj1 + 1, Data.Nz - 1) - pz0 + 1;
            if (tops == null || tops.Length < pwid * phei) { tops = new float[pwid * phei]; norms = new Vector3[pwid * phei]; bent = new float[pwid * phei]; }
            using (pHeights.Auto())
            {
                for (int b2 = 0; b2 < phei; b2++) for (int a2 = 0; a2 < pwid; a2++) { int pi = px0 + a2, pj = pz0 + b2; tops[b2 * pwid + a2] = pi >= ci0 && pi <= ci1 && pj >= cj0 && pj <= cj1 ? PieceTop(pi, pj, tx, tz) : UntouchedTopAt(pi, pj); }
                if (ChunkNormals) for (int b2 = cj0; b2 <= cj1; b2++) for (int a2 = ci0; a2 <= ci1; a2++) norms[(b2 - pz0) * pwid + a2 - px0] = ChunkNormal(a2, b2);
                if (GroundBend) for (int b2 = cj0; b2 <= cj1; b2++) for (int a2 = ci0; a2 <= ci1; a2++) bent[(b2 - pz0) * pwid + a2 - px0] = BendAt(a2, b2);
                for (int b2 = 0; b2 < hhei; b2++) for (int a2 = 0; a2 < hwid; a2++)
                {
                    // bilinear untouched top on the ground grid, from the points (so a fine edge on a ground edge matches the chunk exactly)
                    int fi = fx0 + a2, fj = fz0 + b2; float u = fi / (float)Div, v = fj / (float)Div;
                    int i0 = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), j0 = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2), q = (j0 - pz0) * pwid + i0 - px0;
                    float tx2 = Mathf.Clamp01(u - i0), tz2 = Mathf.Clamp01(v - j0), pq = PressAt(fi, fj); presses[b2 * hwid + a2] = pq;
                    heights[b2 * hwid + a2] = Mathf.Lerp(Mathf.Lerp(tops[q], tops[q + 1], tx2), Mathf.Lerp(tops[q + pwid], tops[q + pwid + 1], tx2), tz2) - pq;
                }
            }
            var vertsScope = pVerts.Auto();
            float H(int fi, int fj) => heights[(fj - fz0) * hwid + (fi - fx0)];
            float P(int fi, int fj) => presses[(fj - fz0) * hwid + (fi - fx0)];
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
                    k00 = PackedLookAt(ci, cj); k10 = PackedLookAt(ci + 1, cj);
                    k01 = PackedLookAt(ci, cj + 1); k11 = PackedLookAt(ci + 1, cj + 1);
                }
                bool oneColour = Same(g00, g10) && Same(g00, g01) && Same(g00, g11); Color gLin = smooth && oneColour ? GroundChunks.ToLinear(g00) : default;
                Vector3 n00 = default, n10 = default, n01 = default, n11 = default;
                if (ChunkNormals) { int q = (cj - pz0) * pwid + ci - px0; n00 = norms[q]; n10 = norms[q + 1]; n01 = norms[q + pwid]; n11 = norms[q + pwid + 1]; }
                float b00 = 0f, b10 = 0f, b01 = 0f, b11 = 0f;
                if (GroundBend) { int q = (cj - pz0) * pwid + ci - px0; b00 = bent[q]; b10 = bent[q + 1]; b01 = bent[q + pwid]; b11 = bent[q + pwid + 1]; }
                Color baseCol = look != null ? GroundChunks.ToLinear(GroundChunks.ColourAt(Data, look, ci, cj)) : snow;
                for (int sj = 0; sj <= Div; sj++) for (int si = 0; si <= Div; si++)
                {
                    int fi = ci * Div + si, fj = cj * Div + sj;
                    float h = H(fi, fj), p = P(fi, fj);
                    vs.Add(new Vector3(Data.Origin.x + fi * f, h, Data.Origin.y + fj * f));
                    // HARD-1 C9: the shader reads uv1.x as the bend (lip light / foot dark); with no uv1 the fine mesh read whatever
                    // the missing channel gave and drew its whole area darker than the chunks (the dark saw-tooth patch).
                    // SNOW-PLATE: the ground's own bend, not 0 (0 only fits flat snow).
                    bends.Add(new Vector2(Mathf.Lerp(Mathf.Lerp(b00, b10, si / (float)Div), Mathf.Lerp(b01, b11, si / (float)Div), sj / (float)Div), 0f));
                    float l = H(fi - 1, fj), r = H(fi + 1, fj), dn = H(fi, fj - 1), up = H(fi, fj + 1);
                    if (ChunkNormals)
                    {
                        // HARD-1 C9: the chunks' own normal (bilinear over the cell's four points, their formula), plus only what the
                        // presses add (the press's slope on the fine grid). Our own slope from the fine heights leaned a few degrees off
                        // the chunks' wide stencil: under a low sun that shaded the whole fine area darker, cut on the 0.5 m cells.
                        float u2 = si / (float)Div, t2 = sj / (float)Div;
                        var nb = Vector3.Lerp(Vector3.Lerp(n00, n10, u2), Vector3.Lerp(n01, n11, u2), t2).normalized;
                        float pl = P(fi - 1, fj), pr = P(fi + 1, fj), pd = P(fi, fj - 1), pu = P(fi, fj + 1);
                        ns.Add((nb / Mathf.Max(0.2f, nb.y) + new Vector3((pr - pl) / (2f * f), 0f, (pu - pd) / (2f * f))).normalized);
                    }
                    else ns.Add(new Vector3(-(r - l) / (2f * f), 1f, -(up - dn) / (2f * f)).normalized);
                    // trodden snow is a little greyer than fresh (S0-MOVE-4: 8% at most, was 22%: packed snow stays white)
                    if (smooth)
                    {
                        float u = si / (float)Div, t = sj / (float)Div;
                        cs.Add(oneColour ? gLin : GroundChunks.ToLinear(Color.Lerp(Color.Lerp(g00, g10, u), Color.Lerp(g01, g11, u), t)));
                        float cov = Mathf.Lerp(Mathf.Lerp(c00, c10, u), Mathf.Lerp(c01, c11, u), t);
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
            vertsScope.Dispose();
            using var uploadScope = pUpload.Auto();
            meshes.TryGetValue(key, out var mf);
            if (vs.Count == 0) { if (mf) { sheets?.Built(mf, true); mf.sharedMesh.Clear(); mf.gameObject.SetActive(false); } return; }
            if (!mf)
            {
                var g = new GameObject($"Snow prints {tx},{tz}"); g.transform.SetParent(transform, false);
                mf = g.AddComponent<MeshFilter>(); mf.sharedMesh = new Mesh { name = $"Snow prints {tx},{tz}" };
                var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = material; mr.renderingLayerMask |= LayerBit; meshes[key] = mf;
                if (look != null) { var block = new MaterialPropertyBlock(); block.SetColor("_SnowColor", look.snow); mr.SetPropertyBlock(block); } // as the chunks: the look's snow
            }
            mf.gameObject.SetActive(Drawn);
            // TRACK-1 (director 12-14: the path drawn somewhere else on the way back): the vertices are written where the land is NOW
            // (window frame), so the tile sits at the rig's origin. A shift moves a tile's transform back with its land; drawn again
            // later it kept that move and showed the path a page or more away, while the chunks dropped their points at the real place
            // (square plates, slanted quads to the dropped points)
            mf.transform.localPosition = Vector3.zero;
            var m = mf.sharedMesh; m.Clear();
            m.indexFormat = vs.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(vs); m.SetNormals(ns); m.SetColors(cs); if (uvs.Count == vs.Count) m.SetUVs(0, uvs); m.SetUVs(1, bends); m.SetTriangles(tris, 0); m.RecalculateBounds();
            if (Application.isPlaying && ProbeJoins) (sheets ??= new PrintSheets(transform)).Built(mf, false);
        }
    }
}
