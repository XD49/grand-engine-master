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

        TerrainOne T; Material bark; readonly Dictionary<Vector2Int, Transform> cells = new Dictionary<Vector2Int, Transform>();
        Transform start; readonly Dictionary<string, Mesh> cones = new Dictionary<string, Mesh>();
        public int Count { get; private set; }
        public int StartTrees { get; private set; }

        public void Bind(TerrainOne t)
        {
            if (T != null) T.WorldShifted -= OnShift;
            T = t; T.WorldShifted += OnShift; Clear();
        }
        void OnDestroy() { if (T != null) T.WorldShifted -= OnShift; Clear(); if (bark) Destroy(bark); foreach (var m in cones.Values) if (m) Destroy(m); }
        void OnShift(Vector3 back) { foreach (Transform c in transform) c.localPosition += back; }
        public void Clear()
        {
            foreach (var c in cells.Values) if (c) Destroy(c.gameObject); cells.Clear();
            if (start) Destroy(start.gameObject); start = null; Count = 0; StartTrees = 0;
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
            start = new GameObject("Ruler trees (Night1 spacing)").transform; start.SetParent(transform, false);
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

        void Plant(Transform parent, Vector3 world, float buttCm, float topCm, float h, string name)
        {
            world.y = GroundY(world);
            var go = new GameObject(name).transform; go.SetParent(parent, false); go.localPosition = Local(world) - parent.localPosition;
            var mf = go.gameObject.AddComponent<MeshFilter>(); mf.sharedMesh = Cone(buttCm * 0.005f, topCm * 0.005f, h);
            go.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Bark(); Count++;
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
                var rng = new System.Random(seed * 7919 + c.x * 73856093 ^ c.y * 19349663);
                if (rng.NextDouble() > chance) continue;
                var at = new Vector3((c.x + (float)rng.NextDouble()) * cellM, 0f, (c.y + (float)rng.NextDouble()) * cellM);
                if (new Vector2(at.x, at.z).magnitude < clearM || T.Gen.SlopeDeg(at.x, at.z) > maxSlopeDeg) continue;
                float k = (float)rng.NextDouble();
                Plant(holder, at, Mathf.Lerp(standButtCm.x, standButtCm.y, k), Mathf.Lerp(standTopCm.x, standTopCm.y, k), Mathf.Lerp(standH.x, standH.y, (float)rng.NextDouble()), "dead tree");
            }
        }
    }
}
