using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 stage 3: draws the dead forest (DeadForest.cs) round the player: one mesh per tile of cells, the same 8-sided cones and
    // drawn sizes as the axe's trees. A tree that has been made real (Camp/ForestWood: the axe's own tree stands there) or felled is left
    // out of its tile. Draw only: the real trees near him carry the collider, the cutting and the fire.
    public sealed class DeadForestView : MonoBehaviour
    {
        public static DeadForestView I { get; private set; }
        public const int TileCells = 8; const float TileM = TileCells * DeadForest.CellM;
        [Tooltip("Drawn within this of the player, m (the fog hides a thin pole long before)")] public float drawM = 140f;
        [Tooltip("Tiles made in one frame at most")] public int tilesAFrame = 2;
        const int AtWork = 6; // tiles asked of the worker threads at once: where the trees stand is the dear part, and it is pure
        sealed class Tile { public GameObject Go; public Mesh Mesh; public List<ForestTree> Trees = new List<ForestTree>(); public List<float> FarY, LandY; public List<Vector4> Lie; public bool Dirty; public readonly List<int> Low = new List<int>(); public Mesh Feet; public float[] FeetY; public System.Threading.Tasks.Task<(List<ForestTree>, List<float>, List<float>, List<Vector4>)> Job; }
        readonly Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>(); readonly HashSet<Vector2Int> hidden = new HashSet<Vector2Int>();
        TerrainOne T; TerrainGen gen; Material bark; readonly List<Vector2Int> drop = new List<Vector2Int>();
        static readonly List<Vector3> V = new List<Vector3>(), Nm = new List<Vector3>(); static readonly List<Vector2> Bv = new List<Vector2>(); static readonly List<int> IxLive = new List<int>(), IxBurnt = new List<int>(); Material charred;
        public int TilesUp => tiles.Count; public int TreesUp { get { int n = 0; foreach (var t in tiles.Values) n += t.Trees.Count; return n; } }
        public DeadForest Forest => gen?.Valley?.Forest;
        public Material Bark { get { if (!bark) { bark = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Dead forest bark" }; bark.SetColor("_BaseColor", Color.white); bark.SetTexture("_BaseMap", barkMap = BarkMap(Forest?.K)); bark.SetFloat("_Smoothness", 0.08f); } return bark; } }

        // BARK: eight tones side by side in one small picture, dark to pale and grey to brown by the forest's row, streaked along the trunk; a tree takes one by its cell, so one material draws them all
        const int Tones = 8, ToneW = 16, ToneH = 64; Texture2D barkMap; MaterialPropertyBlock toneBlock; static readonly int idST = Shader.PropertyToID("_BaseMap_ST");
        static Texture2D BarkMap(ForestRow k)
        {
            var m = new Texture2D(Tones * ToneW, ToneH, TextureFormat.RGBA32, 3, false) { name = "Dead forest bark", wrapModeU = TextureWrapMode.Clamp, wrapModeV = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear }; var px = new Color[Tones * ToneW * ToneH]; float lo = k != null ? k.BarkDark : 0.11f, hi = k != null ? k.BarkLight : 0.11f, br = k != null ? k.BarkBrown : 0f;
            for (int t = 0; t < Tones; t++)
            {
                float v = Mathf.Lerp(lo, hi, t / (Tones - 1f)), warm = br * ((t * 5) % Tones) / (Tones - 1f); var c = new Color(v * (1f + 0.12f * warm), v * (1f - 0.04f * warm), v * (1f - 0.26f * warm));
                for (int y = 0; y < ToneH; y++) for (int x = 0; x < ToneW; x++) { float s = Hash(new Vector2Int(t * 100 + x, y / 16), 5), f = Hash(new Vector2Int(t * 100 + x, y), 6); px[y * Tones * ToneW + t * ToneW + x] = c * (0.72f + 0.42f * s + 0.14f * f); px[y * Tones * ToneW + t * ToneW + x].a = 1f; }
            }
            m.SetPixels(px); m.Apply(true, true); return m;
        }
        static int ToneOf(in ForestTree t) => Mathf.Min(Tones - 1, (int)(Hash(t.Cell, 160) * Tones));
        static Vector2 ToneUv(int tone, float around, float up) => new Vector2((tone + 0.1f + 0.8f * around) / Tones, 0.5f * up); // a picture's height is 2 m of trunk
        /// <summary>A tree the axe planted wears the same tone as its drawn copy: its own parts' points get their place on the bark, and the tone is told per tree</summary>
        public void Tone(Transform tree, in ForestTree t)
        {
            int tone = ToneOf(t); if (toneBlock == null) toneBlock = new MaterialPropertyBlock(); toneBlock.SetVector(idST, new Vector4(1f, 1f, (float)tone / Tones, 0f));
            foreach (var f in tree.GetComponentsInChildren<MeshFilter>())
            {
                var m = f.sharedMesh; if (!m) continue; if (m.uv.Length != m.vertexCount) { var v = m.vertices; var uv = new Vector2[v.Length]; float sy = Mathf.Abs(f.transform.localScale.y); for (int i = 0; i < v.Length; i++) uv[i] = ToneUv(0, Around(v[i]), v[i].y * sy); m.uv = uv; }
                var r = f.GetComponent<MeshRenderer>(); if (r) r.SetPropertyBlock(toneBlock);
            }
        }
        static float Around(Vector3 d) => Mathf.Abs(Mathf.Atan2(d.z, d.x)) / Mathf.PI; // there and back: no seam where the trunk closes
        public Material Charred { get { if (!charred) { charred = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Dead forest charred" }; charred.SetColor("_BaseColor", new Color(0.045f, 0.04f, 0.038f)); charred.SetFloat("_Smoothness", 0.04f); } return charred; } }
        public void Bind(TerrainOne t) { T = t; I = this; Clear(); }
        void OnDestroy() { Clear(); if (bark) Destroy(bark); if (barkMap) Destroy(barkMap); if (charred) Destroy(charred); if (I == this) I = null; }
        void Free(Tile t) { if (t.Go) Destroy(t.Go); if (t.Mesh) Destroy(t.Mesh); if (t.Feet) Destroy(t.Feet); }
        public void Clear() { foreach (var t in tiles.Values) Free(t); tiles.Clear(); hidden.Clear(); gen = null; }
        /// <summary>The forest's answer has changed somewhere (PLACE-4: a loaded world with other places): the drawn tiles this is so for are made again, and those being made now. What is hidden stays hidden: a felled tree does not come back, the axe's own is not drawn twice. How many went</summary>
        public int Remake(System.Func<Rect, bool> changed)
        {
            drop.Clear(); foreach (var kv in tiles) if (kv.Value.Job != null || changed(new Rect(kv.Key.x * TileM, kv.Key.y * TileM, TileM, TileM))) drop.Add(kv.Key);
            foreach (var k in drop) { Free(tiles[k]); tiles.Remove(k); } return drop.Count;
        }
        /// <summary>A cell's tree is drawn by someone else now (made real), or by nobody (felled): out of the tile, or back in</summary>
        public void Hide(Vector2Int cell, bool hide)
        {
            if (hide ? !hidden.Add(cell) : !hidden.Remove(cell)) return;
            if (tiles.TryGetValue(new Vector2Int(Mathf.FloorToInt((float)cell.x / TileCells), Mathf.FloorToInt((float)cell.y / TileCells)), out var t)) t.Dirty = true;
        }
        /// <summary>GROUND-PRESS-1: how far a foot's snow may reach from a place in a direction before it meets a stone block (place, direction, the reach it wants). Null = nobody asks</summary>
        public sealed class FeetEnd { public System.Func<Vector2, Vector2, float, float> Reach; }
        public static readonly FeetEnd FeetAt = new FeetEnd();
        /// <summary>GROUND-PRESS-1: this cell's tree is drawn by the forest itself (not hidden: no real tree stands for it and nobody felled it)</summary>
        public bool Draws(Vector2Int cell) => !hidden.Contains(cell);
        /// <summary>GROUND-PRESS-1: a foundation moved the land in this box (scene metres): the drawn trees on it are made again</summary>
        public void LandMoved(Rect box)
        {
            foreach (var kv in tiles)
                if (new Rect(kv.Key.x * TileM, kv.Key.y * TileM, TileM, TileM).Overlaps(box))
                    kv.Value.Dirty = true;
        }
        public float GroundY(float x, float z) => T.Ground.Contains(x, z) ? T.Ground.SurfaceHeight(x, z) : FarGroundY(T.Gen, Forest, x, z);

        /// <summary>What this frame's drawing work took, ms (the gates read it)</summary>
        public float WorkMs { get; private set; }
        void Update() { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Work(); WorkMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; }
        void Work()
        {
            if (T == null || !T.Ready || T.Gen == null) return;
            if (gen != T.Gen) { Clear(); gen = T.Gen; }
            var f = Forest; if (f == null) return; var p = T.Player.transform.position; float r = drawM;
            int x0 = Mathf.FloorToInt((p.x - r) / TileM), x1 = Mathf.FloorToInt((p.x + r) / TileM), z0 = Mathf.FloorToInt((p.z - r) / TileM), z1 = Mathf.FloorToInt((p.z + r) / TileM);
            drop.Clear(); foreach (var k in tiles.Keys) if (k.x < x0 - 1 || k.x > x1 + 1 || k.y < z0 - 1 || k.y > z1 + 1) drop.Add(k);
            foreach (var k in drop) { Free(tiles[k]); tiles.Remove(k); }
            int built = 0; foreach (var t in tiles.Values) if (t.Dirty && t.Go && built < tilesAFrame) { Build(t); built++; }
            int waiting = 0; foreach (var kv in tiles)
            {
                var t = kv.Value; if (t.Job == null) continue; if (!t.Job.IsCompleted || built >= tilesAFrame) { waiting++; continue; }
                var k = kv.Key; (t.Trees, t.FarY, t.LandY, t.Lie) = t.Job.Result; t.Job = null; if (t.Trees.Count == 0) continue; built++;
                t.Go = new GameObject($"forest {k.x},{k.y}"); t.Go.transform.SetParent(transform, false); t.Go.transform.position = new Vector3((k.x + 0.5f) * TileM, 0f, (k.y + 0.5f) * TileM);
                t.Mesh = new Mesh { name = "forest tile" }; t.Go.AddComponent<MeshFilter>().sharedMesh = t.Mesh; t.Go.AddComponent<MeshRenderer>().sharedMaterials = new[] { Bark, Charred }; Build(t); FeetOf(t);
            }
            FeetFollow(p);
            int cx = Mathf.FloorToInt(p.x / TileM), cz = Mathf.FloorToInt(p.z / TileM), reach = Mathf.CeilToInt(r / TileM) + 1;
            for (int ring = 0; ring <= reach && waiting < AtWork; ring++) for (int dz = -ring; dz <= ring && waiting < AtWork; dz++) for (int dx = -ring; dx <= ring && waiting < AtWork; dx++)
            {
                if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) != ring) continue; var k = new Vector2Int(cx + dx, cz + dz); if (k.x < x0 || k.x > x1 || k.y < z0 || k.y > z1 || tiles.ContainsKey(k)) continue;
                tiles[k] = new Tile { Job = Ask(gen, f, k) }; waiting++;
            }
        }
        // TERRAIN-GARBAGE-1: the worker's start in its own method. Written inside the loop above, the small object that carries the tile's place to the
        // worker was made at every place looked at (680 a frame, 27 KB), also where no tile was missing. Here it is made only when a tile starts
        static System.Threading.Tasks.Task<(List<ForestTree>, List<float>, List<float>, List<Vector4>)> Ask(TerrainGen g, DeadForest f, Vector2Int k) => System.Threading.Tasks.Task.Run(() => Place(g, f, k));
        // on a worker thread: the tile's trees, and the ground under each from the land itself (used where the near ground does not reach)
        static (List<ForestTree>, List<float>, List<float>, List<Vector4>) Place(TerrainGen g, DeadForest f, Vector2Int k)
        {
            var l = new List<ForestTree>(); var y = new List<float>(); var land = new List<float>(); var lie = new List<Vector4>(); for (int j = 0; j < TileCells; j++) for (int i = 0; i < TileCells; i++) if (f.TreeInCell(new Vector2Int(k.x * TileCells + i, k.y * TileCells + j), out var tr)) { l.Add(tr); y.Add(FarGroundY(g, f, tr.Pos.x, tr.Pos.y)); float hh = g.Height(tr.Pos.x, tr.Pos.y); land.Add(hh); if (tr.Kind == ForestTreeKind.Fallen) { var tip = Tip(tr); lie.Add(new Vector4(FarGroundY(g, f, tip.x, tip.y), 0f, 0f, 0f)); continue; } /* where its tip lies on the far ground */ var w = g.Valley.Wind(tr.Pos.x, tr.Pos.y, out _); lie.Add(new Vector4(g.Height(tr.Pos.x + 0.6f, tr.Pos.y) - hh, g.Height(tr.Pos.x, tr.Pos.y + 0.6f) - hh, w.x, w.y)); }
            return (l, y, land, lie);
        }
        public static Vector2 Tip(in ForestTree t) => t.Pos + new Vector2(Mathf.Sin(t.LeanYaw * Mathf.Deg2Rad), Mathf.Cos(t.LeanYaw * Mathf.Deg2Rad)) * t.HeightM;
        static float FarGroundY(TerrainGen g, DeadForest f, float x, float z) => g.Height(x, z) + g.BornSnowM * (f != null ? 1f + (f.K.SnowMul - 1f) * f.Alive(x, z) : 1f);
        /// <summary>The trees within a radius, from the tiles already placed: nothing is worked out again. False = a tile there is not placed yet</summary>
        public bool Near(float x, float z, float radiusM, List<ForestTree> into)
        {
            bool all = true; int x0 = Mathf.FloorToInt((x - radiusM) / TileM), x1 = Mathf.FloorToInt((x + radiusM) / TileM), z0 = Mathf.FloorToInt((z - radiusM) / TileM), z1 = Mathf.FloorToInt((z + radiusM) / TileM); var c = new Vector2(x, z);
            for (int j = z0; j <= z1; j++) for (int i = x0; i <= x1; i++) { if (!tiles.TryGetValue(new Vector2Int(i, j), out var t) || t.Job != null) { all = false; continue; } foreach (var tr in t.Trees) if ((tr.Pos - c).sqrMagnitude <= radiusM * radiusM) into.Add(tr); }
            return all;
        }
        // THE FOOT (Lead 29 Dec: no trunk may look like a cut cylinder standing on the snow): a low pile of snow round every trunk, uneven,
        // longer on the lee side, in the ground's own material so it shades as the snow round it. Made for every tree of a tile, also the ones
        // the axe stands (a felled one's stump keeps it). It follows the snow: where that is dug, trodden or melted the pile sinks with it.
        const float FootShade = 0.55f; const int FootN = 8; int feetAt; float feetNext; MaterialPropertyBlock feetBlock; static readonly List<Vector2> Uv = new List<Vector2>(), Uv1 = new List<Vector2>(); static readonly List<Color> Cl = new List<Color>(); static readonly List<int> IxF = new List<int>();
        static float Hash(Vector2Int c, int k) { unchecked { uint h = (uint)(c.x * 73856093 ^ c.y * 19349663 ^ k * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return (h & 0xffff) / 65535f; } }
        void FeetOf(Tile t)
        {
            var mat = T.Settings ? ((IGroundHost)T).GroundMaterial : null; if (!mat || !t.Go) return; var o = t.Go.transform.position;
            if (!t.Feet) { t.Feet = new Mesh { name = "forest feet" }; var g = new GameObject("feet"); g.transform.SetParent(t.Go.transform, false); g.AddComponent<MeshFilter>().sharedMesh = t.Feet; var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (feetBlock == null) feetBlock = new MaterialPropertyBlock(); if (T.Chunks && T.Chunks.Look != null) feetBlock.SetColor("_SnowColor", T.Chunks.Look.snow); mr.SetPropertyBlock(feetBlock); t.FeetY = new float[t.Trees.Count]; }
            V.Clear(); Nm.Clear(); Uv.Clear(); Uv1.Clear(); Cl.Clear(); IxF.Clear(); var grid = T.Ground; var plain = (T.Chunks && T.Chunks.Look != null ? T.Chunks.Look.snow : new Color(0.9f, 0.91f, 0.94f)).linear; var rim = plain * FootShade; rim.a = plain.a; // the snow's own colour at the edge, darker against the trunk: a contact that shows by day and by a fire at night alike
            for (int m = 0; m < t.Trees.Count; m++)
            {
                var tr = t.Trees[m]; bool near = grid.Contains(tr.Pos.x, tr.Pos.y); float y = near ? grid.SurfaceHeight(tr.Pos.x, tr.Pos.y) : t.FarY[m]; t.FeetY[m] = y; float snow = y - t.LandY[m]; if (snow < 0.05f || tr.Kind == ForestTreeKind.Fallen) continue;
                float r0 = tr.ButtCm * 0.005f * SizeLook.Wood, up = Mathf.Min(0.45f * tr.HeightM * SizeLook.Tall, Mathf.Clamp01(snow / 0.3f) * (0.12f + 0.16f * Hash(tr.Cell, 99) + 0.6f * r0)); var L = t.Lie[m]; var gr = new Vector2(L.x, L.y) / 0.6f; var flat = new Vector3(-gr.x, 1f, -gr.y).normalized; var lee = new Vector2(L.z, L.w).normalized; int b = V.Count;
                for (int i = 0; i < FootN; i++)
                {
                    float a = (i + 0.5f * Hash(tr.Cell, i)) * Mathf.PI * 2f / FootN; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float side = Vector2.Dot(d, lee), out1 = r0 + (0.22f + 0.9f * r0 + 0.16f * Hash(tr.Cell, 20 + i)) * (1f + 0.7f * Mathf.Max(0f, side)), hi = up * (0.65f + 0.35f * Hash(tr.Cell, 40 + i) + 0.3f * side);
                    if (FeetAt.Reach != null)
                        out1 = Mathf.Max(r0 * 0.9f, FeetAt.Reach(tr.Pos, d, out1)); // GROUND-PRESS-1
                    var pi = tr.Pos + d * (r0 * 0.8f); var po = tr.Pos + d * out1; float yo = near && grid.Contains(po.x, po.y) ? grid.SurfaceHeight(po.x, po.y) : y + Vector2.Dot(gr, d) * out1;
                    V.Add(new Vector3(pi.x, y + Vector2.Dot(gr, d) * r0 + hi, pi.y) - o); V.Add(new Vector3(po.x, yo - 0.03f, po.y) - o); var tilt = (flat * (out1 - r0) + new Vector3(d.x, 0f, d.y) * (0.12f * hi)).normalized; Nm.Add(tilt); Nm.Add(flat);
                    for (int e = 0; e < 2; e++) { Uv.Add(Vector2.zero); Uv1.Add(Vector2.zero); Cl.Add(e == 0 ? rim : plain); }
                }
                for (int i = 0; i < FootN; i++) { int k = (i + 1) % FootN, a0 = b + 2 * i, a1 = a0 + 1, c0 = b + 2 * k, c1 = c0 + 1; IxF.Add(a0); IxF.Add(c0); IxF.Add(a1); IxF.Add(c0); IxF.Add(c1); IxF.Add(a1); }
            }
            t.Feet.Clear(); t.Feet.SetVertices(V); t.Feet.SetNormals(Nm); t.Feet.SetUVs(0, Uv); t.Feet.SetUVs(1, Uv1); t.Feet.SetColors(Cl); t.Feet.SetTriangles(IxF, 0); t.Feet.RecalculateBounds();
        }
        // one of the nine tiles round him looked at each 0.1 s: a pile whose snow has moved 4 cm is made again
        void FeetFollow(Vector3 p)
        {
            if (Time.time < feetNext) return; feetNext = Time.time + 0.1f; feetAt = (feetAt + 1) % 9; var k = new Vector2Int(Mathf.FloorToInt(p.x / TileM) + feetAt % 3 - 1, Mathf.FloorToInt(p.z / TileM) + feetAt / 3 - 1);
            if (!tiles.TryGetValue(k, out var t) || !t.Feet) return; for (int m = 0; m < t.Trees.Count; m++) { var q = t.Trees[m].Pos; if (T.Ground.Contains(q.x, q.y) && Mathf.Abs(T.Ground.SurfaceHeight(q.x, q.y) - t.FeetY[m]) > 0.04f) { FeetOf(t); return; } }
        }
        /// <summary>The gates: piles standing, and how many of their points are wrong (the top ring not over the snow, the outer ring showing over it), against the snow as it is</summary>
        public void Feet(out int feet, out int wrong)
        {
            feet = wrong = 0; foreach (var t in tiles.Values) if (t.Feet) { var o = t.Go.transform.position; var v = t.Feet.vertices; feet += v.Length / (2 * FootN); for (int i = 0; i < v.Length; i++) { var q = v[i] + o; if (!T.Ground.Contains(q.x, q.z)) continue; float s = T.Ground.SurfaceHeight(q.x, q.z); if ((i & 1) == 0 ? q.y < s + 0.01f : q.y > s + 0.02f) wrong++; } }
        }
        /// <summary>How far a trunk goes on under its foot, m: through the snow, 0.45 m into the ground, and across its width the fall of the steepest slope it may stand on plus the tilt of the strongest lean</summary>
        public static float RootM(float footY, float landY, float r0) => Mathf.Max(0f, footY - landY) + 0.45f + 1.1f * r0;
        /// <summary>FAR-LAND-1: a drawn trunk goes on this much under its root, m. The far land is drawn lower than the land (0.5 to 0.6 m, more on a slope), so a trunk past the near ground ended over it</summary>
        public const float FarRootM = 1.8f;
        static Mesh rootMesh; static float rootFlare; public const int RootLow = 16; // the first 16 points of the root: lower rim and snow line in turn
        // the part under the snow of a tree the axe planted: a unit tube, drawn only (no collider, and the axe's own trunk is as it was)
        public GameObject Root(Transform tree, Vector3 foot, float buttCm)
        {
            const int n = 8; float flare = Forest != null ? Forest.K.FootFlare : 0f; if (!rootMesh || rootFlare != flare)
            {
                var v = new List<Vector3>(); var nm = new List<Vector3>(); var ix = new List<int>();
                for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); float k1 = 1f + flare * (0.6f + Hash(new Vector2Int(i, 7), 3)); v.Add(d * k1 - Vector3.up); v.Add(d * Mathf.Lerp(1.03f, k1, 0.4f)); nm.Add(d); nm.Add(d); }
                for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v.Add(d * 1.03f + Vector3.up * 0.5f); nm.Add(d); } rootFlare = flare;
                for (int i = 0; i < n; i++) { int k = (i + 1) % n; ix.AddRange(new[] { 2 * i, 2 * i + 1, 2 * k, 2 * k, 2 * i + 1, 2 * k + 1, 2 * i + 1, 2 * n + i, 2 * k + 1, 2 * k + 1, 2 * n + i, 2 * n + k }); }
                rootMesh = new Mesh { name = "tree root" }; rootMesh.SetVertices(v); rootMesh.SetNormals(nm); rootMesh.SetTriangles(ix, 0); rootMesh.RecalculateBounds();
            }
            float r0 = buttCm * 0.005f * SizeLook.Wood; var go = new GameObject("root"); go.transform.SetParent(tree, false); go.transform.localScale = new Vector3(r0, RootM(foot.y, T.Gen.Height(foot.x, foot.z), r0 * (1f + 1.6f * flare)), r0);
            go.AddComponent<MeshFilter>().sharedMesh = rootMesh; go.AddComponent<MeshRenderer>(); return go;
        }
        /// <summary>The gates: the lower rim points of every trunk drawn here, in the world, read from the meshes themselves</summary>
        public void Ends(List<Vector3> into) { foreach (var t in tiles.Values) if (t.Mesh) { var v = t.Mesh.vertices; foreach (int b in t.Low) for (int i = 0; i < 6; i++) into.Add(v[b + i] + t.Go.transform.position); } }
        void Build(Tile t)
        {
            t.Dirty = false; if (!t.Mesh) return; V.Clear(); Nm.Clear(); Bv.Clear(); IxLive.Clear(); IxBurnt.Clear(); t.Low.Clear(); float flare = Forest != null ? Forest.K.FootFlare : 0f; var o = t.Go.transform.position;
            for (int m = 0; m < t.Trees.Count; m++)
            {
                var tr = t.Trees[m]; if (hidden.Contains(tr.Cell)) continue; var Ix = tr.Burnt ? IxBurnt : IxLive; float wk = SizeLook.Wood, hk = SizeLook.Tall, r0 = tr.ButtCm * 0.005f * wk, r1 = tr.TopCm * 0.005f * wk, h = tr.HeightM * hk;
                bool near = T.Ground.Contains(tr.Pos.x, tr.Pos.y); float y = near ? T.Ground.SurfaceHeight(tr.Pos.x, tr.Pos.y) : t.FarY[m]; const int n = 6; int b = V.Count, tone = ToneOf(tr); float turn(int i) => 1f - Mathf.Abs(2f * i / n - 1f);
                if (tr.Kind == ForestTreeKind.Fallen)
                {
                    var tip = Tip(tr); float yt = near && T.Ground.Contains(tip.x, tip.y) ? T.Ground.SurfaceHeight(tip.x, tip.y) : t.Lie[m].x; Vector3 A = new Vector3(tr.Pos.x, y + 0.6f * r0, tr.Pos.y) - o, B = new Vector3(tip.x, yt + 0.6f * r0, tip.y) - o; var ax = (B - A).normalized; var sd = Vector3.Cross(Vector3.up, ax).normalized; var up = Vector3.Cross(ax, sd);
                    for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = sd * Mathf.Cos(a) + up * Mathf.Sin(a); V.Add(A + d * r0); V.Add(B + d * r0); Nm.Add(d); Nm.Add(d); Bv.Add(ToneUv(tone, turn(i), 0f)); Bv.Add(ToneUv(tone, turn(i), tr.HeightM)); }
                    V.Add(A); Nm.Add(-ax); V.Add(B); Nm.Add(ax); Bv.Add(ToneUv(tone, 0.5f, 0f)); Bv.Add(ToneUv(tone, 0.5f, 0f));
                    for (int i = 0; i < n; i++) { int k = (i + 1) % n, a0 = b + 2 * i, a1 = a0 + 1, c0 = b + 2 * k, c1 = c0 + 1; Ix.Add(a0); Ix.Add(c0); Ix.Add(a1); Ix.Add(c0); Ix.Add(c1); Ix.Add(a1); Ix.Add(b + 2 * n); Ix.Add(c0); Ix.Add(a0); Ix.Add(b + 2 * n + 1); Ix.Add(a1); Ix.Add(c1); }
                    continue;
                }
                var at = new Vector3(tr.Pos.x, y - 0.05f, tr.Pos.y) - o; var q = Lean(tr); var down = Vector3.up * -RootM(y - 0.05f, t.LandY[m], r0 * (1f + 1.6f * flare)); var knee = Vector3.up * Mathf.Min(0.4f, 0.6f * h); t.Low.Add(b);
                // three rings: under the snow and wide, uneven as roots are; at the knee; at the top
                for (int r = 0; r < 3; r++) for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); V.Add(at + q * (r == 0 ? d * (r0 * (1f + flare * (0.6f + Hash(tr.Cell, 60 + i)))) + down : r == 1 ? d * Mathf.Lerp(r0, r1, knee.y / h) + knee : d * r1 + Vector3.up * h)); Nm.Add(q * d); Bv.Add(ToneUv(tone, turn(i), r == 0 ? down.y : r == 1 ? knee.y : h)); }
                V.Add(at + q * (Vector3.up * h)); Nm.Add(q * Vector3.up); Bv.Add(ToneUv(tone, 0.5f, h));
                for (int i = 0; i < n; i++) { int k = (i + 1) % n; for (int r = 0; r < 2; r++) { int a0 = b + r * n + i, a1 = a0 + n, c0 = b + r * n + k, c1 = c0 + n; Ix.Add(a0); Ix.Add(a1); Ix.Add(c0); Ix.Add(c0); Ix.Add(a1); Ix.Add(c1); } Ix.Add(b + 3 * n); Ix.Add(b + 2 * n + k); Ix.Add(b + 2 * n + i); }
                {   // the far root: a plain tube on from the lower rim, under the ground wherever the near ground is drawn, so a near tree looks as it did
                    int e = V.Count; for (int i = 0; i < n; i++) { V.Add(V[b + i]); Nm.Add(Nm[b + i]); Bv.Add(Bv[b + i]); V.Add(V[b + i] + q * (Vector3.down * FarRootM)); Nm.Add(Nm[b + i]); Bv.Add(Bv[b + i] - new Vector2(0f, 0.5f * FarRootM)); }
                    for (int i = 0; i < n; i++) { int k = (i + 1) % n, a0 = e + 2 * i, a1 = a0 + 1, c0 = e + 2 * k, c1 = c0 + 1; Ix.Add(a1); Ix.Add(a0); Ix.Add(c1); Ix.Add(c1); Ix.Add(a0); Ix.Add(c0); }
                }
                StubsOf(Forest.K, tr, V, Nm, Ix, at, q); while (Bv.Count < V.Count) Bv.Add(ToneUv(tone, 0.13f * (Bv.Count % 7), 0.3f * (Bv.Count % 5)));
            }
            t.Mesh.Clear(); t.Mesh.SetVertices(V); t.Mesh.SetNormals(Nm); t.Mesh.SetUVs(0, Bv); t.Mesh.subMeshCount = 2; t.Mesh.SetTriangles(IxLive, 0); t.Mesh.SetTriangles(IxBurnt, 1); t.Mesh.RecalculateBounds();
        }
        // the broken-off branches: short thin cones up the trunk, how many and how long by the forest's row; the same ones whether the tree is drawn here or is the axe's own
        static void StubsOf(ForestRow row, in ForestTree tr, List<Vector3> v, List<Vector3> nm, List<int> ix, Vector3 at, Quaternion q)
        {
            if (row == null || tr.Burnt || tr.Kind == ForestTreeKind.Stump || tr.Kind == ForestTreeKind.Fallen) return; int n = Mathf.RoundToInt(Mathf.Lerp(row.StubLo, row.StubHi, Hash(tr.Cell, 70)) * (tr.Kind == ForestTreeKind.Snag ? 0.5f : 1f)); float h = tr.HeightM * SizeLook.Tall, r0 = tr.ButtCm * 0.005f * SizeLook.Wood, r1 = tr.TopCm * 0.005f * SizeLook.Wood;
            if (tr.Broken) for (int s = 0; s < 4; s++)
            {   // where it broke: splinters of uneven height standing round the edge
                float a = (s + 0.7f * Hash(tr.Cell, 180 + s)) * Mathf.PI * 0.5f, hi = r1 * (0.8f + 5f * Hash(tr.Cell, 190 + s) * Hash(tr.Cell, 190 + s)); var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var sd = new Vector3(-d.z, 0f, d.x); int b = v.Count; var low = Vector3.up * (h - 0.02f);
                v.Add(at + q * (low + d * r1)); v.Add(at + q * (low + d * (0.1f * r1) + sd * (0.6f * r1))); v.Add(at + q * (low + d * (0.1f * r1) - sd * (0.6f * r1))); v.Add(at + q * (low + d * (0.75f * r1) + Vector3.up * hi)); nm.Add(q * d); nm.Add(q * sd); nm.Add(q * -sd); nm.Add(q * d);
                for (int i = 0; i < 3; i++) { int j = (i + 1) % 3; ix.Add(b + i); ix.Add(b + 3); ix.Add(b + j); ix.Add(b + i); ix.Add(b + j); ix.Add(b + 3); }
            }
            for (int s = 0; s < n; s++)
            {
                float k = Mathf.Lerp(0.18f, 0.94f, (s + Hash(tr.Cell, 80 + s)) / n), a = Hash(tr.Cell, 100 + s) * Mathf.PI * 2f, r = Mathf.Lerp(r0, r1, k), len = Mathf.Lerp(row.StubLongLo, row.StubLongHi, Hash(tr.Cell, 120 + s)) * (1.1f - 0.6f * k), th = Mathf.Max(0.014f, 0.2f * r);
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var way = (d + Vector3.up * (0.7f * Hash(tr.Cell, 140 + s) - 0.1f)).normalized; var sd = Vector3.Cross(Vector3.up, d); var up = Vector3.Cross(way, sd).normalized; var root = Vector3.up * (k * h) + d * (0.7f * r); int b = v.Count;
                for (int i = 0; i < 3; i++) { float e = i * Mathf.PI * 2f / 3f; var c = sd * Mathf.Cos(e) + up * Mathf.Sin(e); v.Add(at + q * (root + c * th)); nm.Add(q * c); } v.Add(at + q * (root + way * (len + 0.3f * r))); nm.Add(q * way);
                for (int i = 0; i < 3; i++) { int j = (i + 1) % 3; ix.Add(b + i); ix.Add(b + 3); ix.Add(b + j); ix.Add(b + i); ix.Add(b + j); ix.Add(b + 3); }
            }
        }
        /// <summary>The branch stubs of a tree the axe planted: drawn only, they fall with it</summary>
        public void Stubs(Transform tree, in ForestTree t)
        {
            var v = new List<Vector3>(); var nm = new List<Vector3>(); var ix = new List<int>(); StubsOf(Forest?.K, t, v, nm, ix, Vector3.zero, Quaternion.identity); if (v.Count == 0) return;
            var m = new Mesh { name = "stubs" }; m.SetVertices(v); m.SetNormals(nm); m.SetTriangles(ix, 0); m.RecalculateBounds(); var go = new GameObject("stubs"); go.transform.SetParent(tree, false); go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>(); go.AddComponent<OwnMesh>().Mine = m;
        }
        sealed class OwnMesh : MonoBehaviour { public Mesh Mine; void OnDestroy() { if (Mine) Destroy(Mine); } }
        public static Quaternion Lean(in ForestTree t) => Quaternion.AngleAxis(t.LeanDeg, new Vector3(Mathf.Cos(t.LeanYaw * Mathf.Deg2Rad), 0f, Mathf.Sin(t.LeanYaw * Mathf.Deg2Rad)));
    }
}
