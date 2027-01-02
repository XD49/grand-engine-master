using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // SCALE-1 (director 12-14: "add trees ... similar to the first night ... so I can judge the distance"): standing dead trees as a
    // ruler, the same plain bark cones and sizes as Survival_Night1 (WoodAxe.Plant). At the start, laid as Night1 lays its forest
    // from the camp (2 m ahead of the player, facing up the valley here as Night1 faces upwind): snags at 8 / 14 / 21 / 28 m either
    // side of the line, the dead stand of 22 trees 40-52 m out over a 110 deg arc. Further out a thin scatter on gentle ground.
    // The trees never scale with the world scale (F6): they are the ruler. Draw only, no cutting, no collider.
    public sealed class TerrainTrees : MonoBehaviour
    {
        [Tooltip("The thin scatter: one chance per cell of this size, m")] public float cellM = 40f;
        [Tooltip("The chance a cell has a tree")] [Range(0f, 1f)] public float chance = 0.35f;
        [Tooltip("Kept within this of the player, m")] public float radiusM = 300f;
        [Tooltip("No scatter tree within this of the start, m (the start's own trees are there)")] public float clearM = 60f;
        [Tooltip("No tree on ground steeper than this, deg")] public float maxSlopeDeg = 30f;
        // Night1's numbers (NightSettings): the camp ahead of the player, snags, the stand
        public float campAhead = 2f;
        public float[] snagM = { 8f, 14f, 21f, 28f }; public float snagSpreadDeg = 25f, snagCm = 15f, snagTopCm = 6f, snagH = 4f;
        public float forestM = 40f, forestDepthM = 12f, forestArcDeg = 110f; public int standTrees = 22;
        public Vector2 standButtCm = new Vector2(24f, 40f), standTopCm = new Vector2(8f, 12f), standH = new Vector2(6f, 9f);
        public int seed = 1;

        // TREES-Q (Lead 12-15): the scatter as a pure, thread-safe read, so the view and the items read the same trees without this
        // file. Seeded from the land's seed (gen.Seed). One chance per cell; no sub-biome rule today: every kind of land under
        // maxSlopeDeg, clear of the start, not in open water. Kind is one dead tree for now. The start's snags and stand are not in it.
        public struct TreeSpot { public Vector2 Pos; public string Kind; public float ButtCm, TopCm, HeightM; }
        public struct TreeRule
        {
            public float CellM, Chance, ClearM, MaxSlopeDeg; public Vector2 ButtCm, TopCm, HeightM;
            public static TreeRule Default => new TreeRule { CellM = 40f, Chance = 0.35f, ClearM = 60f, MaxSlopeDeg = 30f, ButtCm = new Vector2(24f, 40f), TopCm = new Vector2(8f, 12f), HeightM = new Vector2(6f, 9f) };
        }
        TreeRule Rule => new TreeRule { CellM = cellM, Chance = chance, ClearM = clearM, MaxSlopeDeg = maxSlopeDeg, ButtCm = standButtCm, TopCm = standTopCm, HeightM = standH };
        public static Vector2Int CellOf(float x, float z, float cellM = 40f) => new Vector2Int(Mathf.FloorToInt(x / cellM), Mathf.FloorToInt(z / cellM));
        public static bool TreeInCell(TerrainGen gen, Vector2Int c, out TreeSpot t) => TreeInCell(gen, c, out t, TreeRule.Default);
        public static bool TreeInCell(TerrainGen gen, Vector2Int c, out TreeSpot t, TreeRule r)
        {
            t = default; var rng = new System.Random(gen.Seed * 7919 + c.x * 73856093 ^ c.y * 19349663);
            if (rng.NextDouble() > r.Chance) return false;
            var at = new Vector2((c.x + (float)rng.NextDouble()) * r.CellM, (c.y + (float)rng.NextDouble()) * r.CellM);
            if (at.magnitude < r.ClearM || gen.SlopeDeg(at.x, at.y) > r.MaxSlopeDeg) return false;
            if (gen.WaterLevel(at.x, at.y) > gen.Height(at.x, at.y)) return false;
            if (gen.Valley != null && gen.Valley.WaterWithin(at.x, at.y, 2f)) return false; // FAST-1: none on the ice either
            if (gen.Valley?.Forest != null && gen.Valley.Forest.Share(at.x, at.y) > 0f) return false; // LAND-12K-1: the forest has its own trees
            float k = (float)rng.NextDouble();
            t = new TreeSpot { Pos = at, Kind = "dead tree", ButtCm = Mathf.Lerp(r.ButtCm.x, r.ButtCm.y, k), TopCm = Mathf.Lerp(r.TopCm.x, r.TopCm.y, k), HeightM = Mathf.Lerp(r.HeightM.x, r.HeightM.y, (float)rng.NextDouble()) };
            return true;
        }
        // the scatter trees within radius of a world point (nearest first is the caller's sort)
        public static List<TreeSpot> TreesNear(TerrainGen gen, float x, float z, float radiusM, List<TreeSpot> into = null)
        {
            into ??= new List<TreeSpot>(); var r = TreeRule.Default; var lo = CellOf(x - radiusM, z - radiusM, r.CellM); var hi = CellOf(x + radiusM, z + radiusM, r.CellM);
            for (int cz = lo.y; cz <= hi.y; cz++) for (int cx = lo.x; cx <= hi.x; cx++)
                if (TreeInCell(gen, new Vector2Int(cx, cz), out var t, r) && (t.Pos - new Vector2(x, z)).sqrMagnitude <= radiusM * radiusM) into.Add(t);
            return into;
        }

        TerrainOne T; Material bark; readonly Dictionary<Vector2Int, Transform> cells = new Dictionary<Vector2Int, Transform>();
        Transform start; readonly Dictionary<string, Mesh> cones = new Dictionary<string, Mesh>();
        public int Count { get; private set; }
        public int StartTrees { get; private set; }

        public void Bind(TerrainOne t)
        {
            T = t; Clear();
        }
        void OnDestroy() { Clear(); if (bark) Destroy(bark); foreach (var m in cones.Values) if (m) Destroy(m); }
        public void Clear()
        {
            foreach (var c in cells.Values) if (c) Destroy(c.gameObject); cells.Clear();
            if (start) Destroy(start.gameObject); start = null; Count = 0; StartTrees = 0; startSpots.Clear();
        }

        Material Bark()
        {
            if (bark) return bark;
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            bark = new Material(lit) { name = "Bark (CUT-1, SCALE-1 ruler)" }; bark.SetColor("_BaseColor", new Color(0.24f, 0.22f, 0.2f)); bark.SetFloat("_Smoothness", 0.1f);
            return bark;
        }
        Vector3 Local(Vector3 world) => T.LocalPos(world);
        float GroundY(Vector3 world) { var l = Local(world); return T.Ground.Contains(l.x, l.z) ? T.Ground.SurfaceHeight(l.x, l.z) : T.Gen.Height(world.x, world.z); }

        // the start's trees, laid as Night1 lays them (world metres, from the start at the world's origin)
        void LayStart()
        {
            start = new GameObject("Ruler trees (Night1 spacing)").transform; start.SetParent(transform, false); if (T.Gen.Valley?.Forest != null) return;
            float yaw = Mathf.Atan2(T.Gen.Axis.x, T.Gen.Axis.y) * Mathf.Rad2Deg; var up = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var camp = up * campAhead; var rng = new System.Random(seed * 31 + 7);
            for (int i = 0; i < snagM.Length; i++)
            {
                var d = Quaternion.Euler(0f, (i % 2 == 0 ? 1f : -1f) * snagSpreadDeg * (0.5f + 0.5f * (float)rng.NextDouble()), 0f) * up;
                Plant(start, camp + d * snagM[i], snagCm, snagTopCm, snagH, $"snag {snagM[i]:0} m"); StartTrees++;
            }
            var placed = new List<Vector3>();
            for (int n = 0, tries = 0; n < standTrees && tries < 600; tries++)
            {
                float a = ((float)rng.NextDouble() - 0.5f) * forestArcDeg, rr = forestM + (float)rng.NextDouble() * forestDepthM;
                var at = camp + Quaternion.Euler(0f, a, 0f) * up * rr;
                bool clear = true; foreach (var s in placed) if (Vector2.Distance(new Vector2(s.x, s.z), new Vector2(at.x, at.z)) < 3f) { clear = false; break; }
                if (!clear) continue;
                float k = (float)rng.NextDouble();
                Plant(start, at, Mathf.Lerp(standButtCm.x, standButtCm.y, k), Mathf.Lerp(standTopCm.x, standTopCm.y, k), Mathf.Lerp(standH.x, standH.y, (float)rng.NextDouble()), $"dead tree {rr:0} m");
                placed.Add(at); n++; StartTrees++;
            }
        }

        // WOOD-PLENTY-1 (Lead 12-17): the trees standing near a scene point, as (scene position, drawn trunk radius m): the start's
        // snags and stand, and the map's scatter (the same cells and rule as drawn). For the dead-wood scatter (Items/WoodScatter.Under)
        public void StandingNear(Vector3 scenePos, float radiusM, List<(Vector3 at, float r)> into)
        {
            if (T == null || !T.Ready || into == null) return; float r2 = radiusM * radiusM;
            foreach (var s in startSpots) if ((new Vector2(s.at.x - scenePos.x, s.at.z - scenePos.z)).sqrMagnitude <= r2) into.Add(s);
            var w = T.WorldPos(scenePos); var rule = Rule; var lo = CellOf(w.x - radiusM, w.z - radiusM, rule.CellM); var hi = CellOf(w.x + radiusM, w.z + radiusM, rule.CellM);
            for (int cz = lo.y; cz <= hi.y; cz++) for (int cx = lo.x; cx <= hi.x; cx++)
                if (TreeInCell(T.Gen, new Vector2Int(cx, cz), out var t, rule) && (t.Pos - new Vector2(w.x, w.z)).sqrMagnitude <= r2)
                    into.Add((T.LocalPos(new Vector3(t.Pos.x, 0f, t.Pos.y)), t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood));
        }
        /// <summary>GROUND-PRESS-1: a foundation moved the land in this box (scene metres): the trees on it go with it. Returns how many</summary>
        public int LandMoved(Rect box, System.Func<float, float, float> by)
        {
            int n = LandMoved(start, box, by);
            foreach (var c in cells.Values)
                n += LandMoved(c, box, by);
            for (int i = 0; i < startSpots.Count; i++)
            {
                var s = startSpots[i];
                startSpots[i] = (s.at + Vector3.up * by(s.at.x, s.at.z), s.r);
            }
            return n;
        }
        static int LandMoved(Transform holder, Rect box, System.Func<float, float, float> by)
        {
            int n = 0;
            if (!holder)
                return n;
            for (int i = 0; i < holder.childCount; i++)
            {
                var t = holder.GetChild(i);
                var p = t.position;
                if (!box.Contains(new Vector2(p.x, p.z)))
                    continue;
                float dy = by(p.x, p.z);
                if (dy == 0f)
                    continue;
                t.position = p + Vector3.up * dy;
                n++;
            }
            return n;
        }

        readonly List<(Vector3 at, float r)> startSpots = new List<(Vector3, float)>();

        void Plant(Transform parent, Vector3 world, float buttCm, float topCm, float h, string name)
        {
            world.y = GroundY(world);
            if (T.Gen.WaterLevel(world.x, world.z) > world.y) return; // BIOME-1: none stands in open water
            if (T.Gen.Valley != null && T.Gen.Valley.WaterWithin(world.x, world.z, 2f)) return; // FAST-1: nor on the ice
            var go = new GameObject(name).transform; go.SetParent(parent, false); go.localPosition = Local(world) - parent.localPosition;
            float wk = GE.Survival.Core.SizeLook.Wood, hk = GE.Survival.Core.SizeLook.Tall; // SIZE-C: drawn bigger, and then they also stop the body
            var mf = go.gameObject.AddComponent<MeshFilter>(); mf.sharedMesh = Cone(buttCm * 0.005f * wk, topCm * 0.005f * wk, h * hk);
            go.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Bark(); Count++;
            if (parent == start) startSpots.Add((go.position, buttCm * 0.005f * wk));
            if (GE.Survival.Core.SizeLook.On) { var col = go.gameObject.AddComponent<CapsuleCollider>(); col.radius = buttCm * 0.005f * wk * 0.85f; col.height = h * hk; col.center = Vector3.up * h * hk * 0.5f; }
        }
        Mesh Cone(float r0, float r1, float h)
        {
            string key = $"{r0:0.000}/{r1:0.000}/{h:0.00}"; if (cones.TryGetValue(key, out var m0)) return m0;
            const int n = 8; var v = new Vector3[n * 2 + 2]; var tri = new List<int>();
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v[i] = d * r0; v[n + i] = d * r1 + Vector3.up * h; }
            v[2 * n] = Vector3.zero; v[2 * n + 1] = Vector3.up * h;
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; tri.AddRange(new[] { i, n + i, j, j, n + i, n + j, 2 * n + 1, n + j, n + i }); }
            var m = new Mesh { name = "tree cone" }; m.vertices = v; m.triangles = tri.ToArray(); m.RecalculateNormals(); m.RecalculateBounds(); cones[key] = m; return m;
        }

        void Update()
        {
            if (T == null || !T.Ready) return;
            if (!start) LayStart();
            var pw = T.WorldPos(T.Player.transform.position); int r = Mathf.CeilToInt(radiusM / cellM);
            int cx = Mathf.FloorToInt(pw.x / cellM), cz = Mathf.FloorToInt(pw.z / cellM);
            List<Vector2Int> drop = null;
            foreach (var kv in cells) if (Mathf.Abs(kv.Key.x - cx) > r + 1 || Mathf.Abs(kv.Key.y - cz) > r + 1) (drop ??= new List<Vector2Int>()).Add(kv.Key);
            if (drop != null) foreach (var k in drop) { if (cells[k]) { Count -= cells[k].childCount; Destroy(cells[k].gameObject); } cells.Remove(k); }
            int made = 0;
            for (int dz = -r; dz <= r && made < 24; dz++) for (int dx = -r; dx <= r && made < 24; dx++)
            {
                var c = new Vector2Int(cx + dx, cz + dz); if (cells.ContainsKey(c)) continue;
                var holder = new GameObject($"trees {c.x},{c.y}").transform; holder.SetParent(transform, false); cells[c] = holder; made++;
                if (TreeInCell(T.Gen, c, out var t, Rule)) Plant(holder, new Vector3(t.Pos.x, 0f, t.Pos.y), t.ButtCm, t.TopCm, t.HeightM, "dead tree");
            }
        }
    }
}
