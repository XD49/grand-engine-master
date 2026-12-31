using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // ART-ROCK-1: Art's seven cover rocks. LD-ROCK-1: they stand in the Level Designer's three groups, placed by his rule from the seed alone (Lead's order 12-24).
    // Not built from the rule: the sled roads and the first sleeper (neither exists in the crash world yet), so also not step 7, the way home. Groups are laid once, near the wake spot; cells are not streamed.
    public static class CrashWatchRocks
    {
        public static readonly string[] Names = { "CoverRock_A", "CoverRock_B", "CoverRock_C", "CoverRock_D", "CoverRock_E", "CoverRock_Low_A", "CoverRock_Low_B" };
        static readonly string[] Pic = { "CoverRocks_Big1_Snow_1024", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big1_Snow_1024", "CoverRocks_Small_Snow_512", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big2_Snow_1024" };
        static readonly float[] Wide = { 6.7f, 4.6f, 5.4f, 7.3f, 5.2f, 3.8f, 3.5f }, Deep = { 4.2f, 3.3f, 3.4f, 2.7f, 3.5f, 1.6f, 2.0f }; // Art's sizes, m
        public static int Drifts;
        // a drift at a rock's foot, on the Watcher's (snowy) side: one of Art's v03 trail banks (ART-BANK-1), sized to the rock and laid on the snow in the ground's own material
        static void Drift(CrashWatchRig r, Transform root, string name, Vector3 centre, Vector3 along, Vector3 across, float length, float height)
        {
            var prefab = Resources.Load<GameObject>("CrashWatch/CrashSite_v02"); MeshFilter src = null;
            if (prefab) foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>(true)) if (mf.name.StartsWith("BERM_") && !mf.name.Contains("Wedge") && !mf.name.Contains("Nose") && mf.sharedMesh && mf.sharedMesh.isReadable) { src = mf; break; }
            var gr = r.T && r.T.Chunks ? r.T.Chunks.GetComponentInChildren<MeshRenderer>() : null; if (!src || !gr) { Debug.LogError("ART-ROCK-1: no drift for " + name + (src ? ": no ground material" : ": no bank in the model")); return; }
            var m0 = src.sharedMesh; var M = src.transform.localToWorldMatrix; var v = m0.vertices; var mn = Vector3.one * 1e9f; var mx = -mn;
            for (int i = 0; i < v.Length; i++) { v[i] = M.MultiplyPoint3x4(v[i]); mn = Vector3.Min(mn, v[i]); mx = Vector3.Max(mx, v[i]); }
            var sz = mx - mn; bool longZ = sz.z > sz.x; float k = length / Mathf.Max(0.1f, longZ ? sz.z : sz.x), ky = height / Mathf.Max(0.05f, sz.y); var c0 = (mn + mx) * 0.5f; float kz = Mathf.Min(k, 2.2f / Mathf.Max(0.1f, longZ ? sz.x : sz.z)); // 2.2 m deep at most: it lies at the foot on the Watcher's side and does not reach round behind the rock
            for (int i = 0; i < v.Length; i++)
            {
                float lx = v[i].x - c0.x, lz = v[i].z - c0.z, ly = v[i].y - mn.y; if (longZ) { float t = lx; lx = lz; lz = -t; }
                var w = centre + along * (lx * k) + across * (lz * kz); w.y = r.GroundY(w.x, w.z) + ly * ky; v[i] = w;
            }
            var m = new Mesh { name = name }; m.vertices = v; m.triangles = m0.triangles; if (m0.uv.Length == v.Length) m.uv = m0.uv; if (m0.uv2.Length == v.Length) m.uv2 = m0.uv2; m.RecalculateNormals(); m.RecalculateBounds();
            if (Vector3.Dot(Vector3.Cross(along, across), Vector3.up) > 0f) { var tr = m.triangles; for (int i = 0; i < tr.Length; i += 3) { int t = tr[i]; tr[i] = tr[i + 1]; tr[i + 1] = t; } m.triangles = tr; m.RecalculateNormals(); } // a mirrored frame turns the faces: turn them back
            var go = new GameObject(name); go.transform.SetParent(root, true); go.AddComponent<MeshFilter>().sharedMesh = m; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = gr.sharedMaterial; var pb = new MaterialPropertyBlock(); gr.GetPropertyBlock(pb); mr.SetPropertyBlock(pb);
            go.AddComponent<MeshCollider>().sharedMesh = m; Drifts++;
        }
        public static readonly List<Transform> Rocks = new List<Transform>();
        public static string Note = "";
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        static Material Mat(string pic)
        {
            if (mats.TryGetValue(pic, out var m) && m) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "CW " + pic }; var tex = Resources.Load<Texture2D>("CrashWatch/" + pic);
            if (tex) { m.SetTexture("_BaseMap", tex); m.mainTexture = tex; } else Debug.LogError("ART-ROCK-1: picture missing: " + pic);
            m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", 0.05f); m.SetFloat("_Metallic", 0f); mats[pic] = m; return m;
        }

        public static int BySleeper; // refused: within the sleeper's free ground (LD-ROCK-1: 28 m, room for the raid)
        static Transform laidRoot;
        public static void Tick(CrashWatchRig r) { if (!r.CrashLaid || !r.Built || !r.CrashRoot || laidRoot == r.CrashRoot) return; if (r.S.sleepersOn && !CrashWatchSleepers.Picked) return; laidRoot = r.CrashRoot; BySleeper = 0; Lay(r); }
        // ONE-WORLD-1: the first start laid its rocks before the world's dead trees stood, so one group (3 rocks) lay ON a tree; a new start saw the tree and refused it (73 rocks, then 70: cw31 check 7).
        // The lay looks again 2, 6 and 15 s later: a group where something of the world now stands is taken away, as the rule would have refused it. Things that move (a body, a machine, wood) do not count.
        public static int LateOut { get; private set; } static float laidT; static int looked; static Transform rocksRoot;
        public static void Late(CrashWatchRig r)
        {
            if (!rocksRoot || looked >= 3 || Time.time - laidT < (looked == 0 ? 2f : looked == 1 ? 6f : 15f)) return; looked++;
            for (int k = Groups.Count - 1; k >= 0; k--)
            {
                var gr = Groups[k]; string by = null;
                foreach (var c in Physics.OverlapSphere(gr.Spot + Vector3.up * 1.5f, 8f, ~0, QueryTriggerInteraction.Ignore)) if (!c.name.StartsWith("Chunk") && !c.transform.IsChildOf(rocksRoot) && !c.attachedRigidbody && !(c is CharacterController) && !c.GetComponentInParent<CharacterController>()) { by = c.name; break; }
                if (by == null) continue;
                foreach (var t in gr.Rocks) Rocks.Remove(t); foreach (var g in gr.Made) if (g) Object.Destroy(g); Groups.RemoveAt(k); LateOut += gr.Rocks.Count; why[6]++;
                Debug.Log($"CRASHWATCH cover rocks: a group of {gr.Rocks.Count} taken away {Time.time - laidT:0} s after the lay: {by} stands on its spot (it came after the rocks); the group stood {(r.SpawnAt - gr.Spot).magnitude:0} m from the wake spot; {Rocks.Count} rocks stand");
            }
            if (looked == 3) { double sx = 0, sz = 0; long h = 17; foreach (var t in Rocks) { if (!t) continue; var p = t.position; sx += p.x; sz += p.z; h = h * 31 + Mathf.RoundToInt(p.x * 100f); h = h * 31 + Mathf.RoundToInt(p.z * 100f); } Debug.Log($"CRASHWATCH cover rocks settled 15 s after the lay: {Rocks.Count} rocks in {Groups.Count} groups; the sum of their places ({sx:0.00}, {sz:0.00}); places code {h}"); }
        }

        // ---- LD-ROCK-1 (Level Designer, approved 12-24): the rule for rocks to hide behind, from the seed alone ----
        public sealed class Group { public int Kind, Cx, Cz, K; public Vector3 Spot; public float Rank; public readonly List<Transform> Rocks = new List<Transform>(); public readonly List<GameObject> Made = new List<GameObject>(); }
        public static readonly string[] KindName = { "Lone rock", "Two stones", "Long wall" };
        // rock (index in Names), along the wall, away from the Watcher, turn in degrees: the Level Designer's groups (rock_groups.py)
        static readonly (int rock, float x, float y, float turn)[][] Kinds =
        {
            new[] { (1, 0f, 0f, 0f), (6, 4.0f, 1.2f, -15f) },
            new[] { (2, -2.6f, 0f, 0f), (4, 2.9f, 0.8f, 0f), (5, 6.6f, 1.6f, 20f) },
            new[] { (0, -3.2f, 0f, 0f), (3, 3.2f, 0.6f, 0f) },
        };
        public static readonly List<Group> Groups = new List<Group>();
        public static float RuleMs; public static int Tried, Allowed;
        const float CellM = 64f; const int Tries = 4;
        public static float H01(params int[] a) { uint v = 2166136261u; foreach (int q in a) { v = unchecked((v ^ (uint)q) * 16777619u); v ^= v >> 13; v = unchecked(v * 1540483477u); v ^= v >> 15; } return (float)(v / 4294967296.0); }
        static float Field(int s, float x, float z, float L)
        {
            float gx = x / L, gz = z / L; int i = Mathf.FloorToInt(gx), j = Mathf.FloorToInt(gz); float u = gx - i, w = gz - j; u = u * u * (3f - 2f * u); w = w * w * (3f - 2f * w);
            return (H01(s, i, j, 77) * (1f - u) + H01(s, i + 1, j, 77) * u) * (1f - w) + (H01(s, i, j + 1, 77) * (1f - u) + H01(s, i + 1, j + 1, 77) * u) * w;
        }
        // the land alone: does the Watcher's eye see a standing man's head here? (a march over the ground's own height, as the Level Designer's map did)
        public static bool LandSeen(CrashWatchRig r, float x, float z) => LandSeen(r.T.Gen, r.EyeAt, x, z);
        public static bool LandSeen(TerrainGen gen, Vector3 eye, float x, float z)
        {
            var p = new Vector3(x, gen.Height(x, z) + 1.6f, z); var d = eye - p; float len = new Vector2(d.x, d.z).magnitude; int n = Mathf.Max(2, Mathf.CeilToInt(len / 10f));
            for (int k = 1; k < n; k++) { var q = p + d * (k / (float)n); if (gen.Height(q.x, q.z) > q.y) return false; }
            return true;
        }
        public static float SlopeDeg(CrashWatchRig r, float x, float z) => SlopeDeg(r.T.Gen, x, z);
        public static float SlopeDeg(TerrainGen gen, float x, float z) { float gx = (gen.Height(x + 5f, z) - gen.Height(x - 5f, z)) / 10f, gz = (gen.Height(x, z + 5f) - gen.Height(x, z - 5f)) / 10f; return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }

        // START-WAIT-1 (Coder 3, 12-31): the rule's list of allowed spots on the land's own numbers. The old way (OneByOne, kept for the proof, never in the game)
        // traced all 8,649 points of the sight grid to the Watcher's eye before it asked for one. Now only the points an open spot asks for are traced, and the traces
        // run on several threads (the land's height is read on other threads elsewhere too: FarLand, GroundWindow). Same tests, same order, same counts, same spots
        public static bool OneByOne; public static int Traced; // the sight grid's points traced by the last rule
        public static int[] Refused => why;
        public static List<Group> Allow(TerrainGen gen, Vector3 eye, Vector3 sp, int seed, CrashWatchSettings S)
        {
            Tried = Allowed = Traced = BySleeper = 0; System.Array.Clear(why, 0, why.Length); float R = S.coverRockRuleM, reach = R + 2f * CellM;
            return OneByOne ? AllowOld(gen, eye, sp, seed, S, reach) : AllowNew(gen, eye, sp, seed, S, reach);
        }
        static List<Group> AllowNew(TerrainGen gen, Vector3 eye, Vector3 sp, int seed, CrashWatchSettings S, float reach)
        {
            // "cover within one sprint (45 m)" is unseen ground that near, on a 15 m grid
            const float g = 15f; int n = Mathf.CeilToInt((reach + 60f) * 2f / g) + 1; float x0 = sp.x - (n - 1) * g * 0.5f, z0 = sp.z - (n - 1) * g * 0.5f;
            int c0x = Mathf.FloorToInt((sp.x - reach) / CellM), c1x = Mathf.FloorToInt((sp.x + reach) / CellM), c0z = Mathf.FloorToInt((sp.z - reach) / CellM), c1z = Mathf.FloorToInt((sp.z + reach) / CellM);
            int w = c1x - c0x + 1, all = w * (c1z - c0z + 1) * Tries; var no = new int[all]; var at = new Vector2[all]; // no: -1 passed so far, else the test that refused it
            System.Threading.Tasks.Parallel.For(0, all, q =>
            {
                int k = q % Tries, cx = c0x + q / Tries % w, cz = c0z + q / Tries / w; float x = (cx + H01(seed, cx, cz, k, 1)) * CellM, z = (cz + H01(seed, cx, cz, k, 2)) * CellM; at[q] = new Vector2(x, z);
                float ds = new Vector2(x - sp.x, z - sp.z).magnitude; if (ds > reach) { no[q] = Out; return; }
                if (ds <= S.coverRockStartM) { no[q] = 0; return; }
                foreach (var sl in CrashWatchSleepers.Spots) if (new Vector2(x - sl.At.x, z - sl.At.z).magnitude < S.sleeperRockFreeM) { no[q] = Sleeper; return; }
                no[q] = SlopeDeg(gen, x, z) > 25f ? 1 : Field(seed, x, z, S.coverRockFieldM) >= S.coverRockBare ? 2 : !LandSeen(gen, eye, x, z) ? 3 : -1;
            });
            // the grid points within 45 m of a spot still open: only these are traced
            void Near(Vector2 p, System.Func<int, bool> f)
            {
                int ci = Mathf.RoundToInt((p.x - x0) / g), cj = Mathf.RoundToInt((p.y - z0) / g);
                for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++)
                { int i = ci + di, j = cj + dj; if (i < 0 || j < 0 || i >= n || j >= n) continue; float ex = x0 + i * g - p.x, ez = z0 + j * g - p.y; if (ex * ex + ez * ez <= 45f * 45f && f(j * n + i)) return; }
            }
            var ask = new bool[n * n]; var seen = new bool[n * n]; var list = new List<int>();
            for (int q = 0; q < all; q++) if (no[q] == -1) Near(at[q], c => { if (!ask[c]) { ask[c] = true; list.Add(c); } return false; });
            System.Threading.Tasks.Parallel.For(0, list.Count, a => { int c = list[a]; seen[c] = LandSeen(gen, eye, x0 + c % n * g, z0 + c / n * g); }); Traced = list.Count;
            var cand = new List<Group>();
            for (int q = 0; q < all; q++)
            {
                Tried++; if (no[q] == Out) continue; if (no[q] == Sleeper) { BySleeper++; continue; } if (no[q] >= 0) { why[no[q]]++; continue; }
                bool cover = false; Near(at[q], c => cover = !seen[c]); if (cover) { why[4]++; continue; }
                float x = at[q].x, z = at[q].y; if (gen.Info(x, z, 16f).WaterDist <= 12f) { why[5]++; continue; }
                int k = q % Tries, cx = c0x + q / Tries % w, cz = c0z + q / Tries / w; Allowed++; float pick = H01(seed, cx, cz, k, 4);
                cand.Add(new Group { Cx = cx, Cz = cz, K = k, Rank = H01(seed, cx, cz, k, 3), Spot = new Vector3(x, gen.Height(x, z), z), Kind = pick < S.coverRockShares.x ? 0 : pick < S.coverRockShares.x + S.coverRockShares.y ? 1 : 2 });
            }
            return cand;
        }
        const int Out = 100, Sleeper = 101;
        // the way it was until 12-31, word for word
        static List<Group> AllowOld(TerrainGen gen, Vector3 eye, Vector3 sp, int seed, CrashWatchSettings S, float reach)
        {
            // the land the Watcher sees, on a 15 m grid: "cover within one sprint (45 m)" is unseen ground that near
            const float g = 15f; int n = Mathf.CeilToInt((reach + 60f) * 2f / g) + 1; float x0 = sp.x - (n - 1) * g * 0.5f, z0 = sp.z - (n - 1) * g * 0.5f; var seen = new bool[n * n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) seen[j * n + i] = LandSeen(gen, eye, x0 + i * g, z0 + j * g);
            bool CoverNear(float x, float z)
            {
                int ci = Mathf.RoundToInt((x - x0) / g), cj = Mathf.RoundToInt((z - z0) / g);
                for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++)
                { int i = ci + di, j = cj + dj; if (i < 0 || j < 0 || i >= n || j >= n || seen[j * n + i]) continue; float ex = x0 + i * g - x, ez = z0 + j * g - z; if (ex * ex + ez * ez <= 45f * 45f) return true; }
                return false;
            }
            var cand = new List<Group>();
            int c0x = Mathf.FloorToInt((sp.x - reach) / CellM), c1x = Mathf.FloorToInt((sp.x + reach) / CellM), c0z = Mathf.FloorToInt((sp.z - reach) / CellM), c1z = Mathf.FloorToInt((sp.z + reach) / CellM);
            for (int cz = c0z; cz <= c1z; cz++) for (int cx = c0x; cx <= c1x; cx++) for (int k = 0; k < Tries; k++)
            {
                float x = (cx + H01(seed, cx, cz, k, 1)) * CellM, z = (cz + H01(seed, cx, cz, k, 2)) * CellM; Tried++;
                float ds = new Vector2(x - sp.x, z - sp.z).magnitude; if (ds > reach) continue;
                if (ds <= S.coverRockStartM) { why[0]++; continue; }
                { bool bySleeper = false; foreach (var sl in CrashWatchSleepers.Spots) if (new Vector2(x - sl.At.x, z - sl.At.z).magnitude < S.sleeperRockFreeM) bySleeper = true; if (bySleeper) { BySleeper++; continue; } }
                if (SlopeDeg(gen, x, z) > 25f) { why[1]++; continue; }
                if (Field(seed, x, z, S.coverRockFieldM) >= S.coverRockBare) { why[2]++; continue; }
                if (!LandSeen(gen, eye, x, z)) { why[3]++; continue; }
                if (CoverNear(x, z)) { why[4]++; continue; }
                if (gen.Info(x, z, 16f).WaterDist <= 12f) { why[5]++; continue; }
                Allowed++; float pick = H01(seed, cx, cz, k, 4);
                cand.Add(new Group { Cx = cx, Cz = cz, K = k, Rank = H01(seed, cx, cz, k, 3), Spot = new Vector3(x, gen.Height(x, z), z), Kind = pick < S.coverRockShares.x ? 0 : pick < S.coverRockShares.x + S.coverRockShares.y ? 1 : 2 });
            }
            Traced = n * n; return cand;
        }

        public static void Lay(CrashWatchRig r)
        {
            Rocks.Clear(); Groups.Clear(); Drifts = 0; Note = ""; System.Array.Clear(why, 0, why.Length); Tried = Allowed = 0; var S = r.S; if (!S.coverRocks || !r.CrashRoot) return;
            var sw = System.Diagnostics.Stopwatch.StartNew(); var root = new GameObject("CW cover rocks").transform; root.SetParent(r.CrashRoot, true); rocksRoot = root; laidT = Time.time; looked = 0; LateOut = 0;
            var sp = r.SpawnAt; int seed = r.T.Seed; float R = S.coverRockRuleM;
            var cand = Allow(r.T.Gen, r.EyeAt, sp, seed, S);
            // the beat rule: of two spots too close the higher rank stays; three rounds, so gaps fill up
            var kept = new List<Group>(); var left = cand; float sp2 = S.coverRockSpaceM * S.coverRockSpaceM;
            for (int round = 0; round < 3 && left.Count > 0; round++)
            {
                left = left.FindAll(c => { foreach (var q in kept) if ((q.Spot.x - c.Spot.x) * (q.Spot.x - c.Spot.x) + (q.Spot.z - c.Spot.z) * (q.Spot.z - c.Spot.z) <= sp2) return false; return true; });
                var win = left.FindAll(c => { foreach (var q in left) if (q != c && q.Rank > c.Rank && (q.Spot.x - c.Spot.x) * (q.Spot.x - c.Spot.x) + (q.Spot.z - c.Spot.z) * (q.Spot.z - c.Spot.z) <= sp2) return false; return true; });
                kept.AddRange(win); left = left.FindAll(c => !win.Contains(c));
            }
            RuleMs = (float)sw.Elapsed.TotalMilliseconds;
            foreach (var gr in kept)
            {
                if (new Vector2(gr.Spot.x - sp.x, gr.Spot.z - sp.z).magnitude > R) continue; // laid only this near today; the spots farther out only kept the spacing honest at the rim
                var toEye = r.EyeAt - gr.Spot; toEye.y = 0f; toEye.Normalize();
                toEye = Quaternion.Euler(0f, (H01(seed, gr.Cx, gr.Cz, gr.K, 5) * 2f - 1f) * 30f, 0f) * toEye; // a long side to the Watcher, plus or minus 30 degrees
                var away = -toEye; var along = Vector3.Cross(Vector3.up, away); var set = Kinds[gr.Kind]; float mx = 0f, my = 0f; foreach (var m in set) { mx += m.x; my += m.y; } mx /= set.Length; my /= set.Length; // the middle of the whole group on the spot
                bool clear = true; foreach (var c in Physics.OverlapSphere(gr.Spot + Vector3.up * 1.5f, 8f, ~0, QueryTriggerInteraction.Ignore)) if (!c.name.StartsWith("Chunk") && c.name != "marker" /* 12-25 (the office's find): a frozen body's rifle pole has no collider, but the one it is made with lives to the end of its frame; seeing it or not made the same seed lay 70 or 67 rocks */ && !(c.name.StartsWith("CoverRock") && !c.transform.IsChildOf(root)) /* SLEEPER-FIX-1: the last lay's rocks, going away this frame, are not "something standing" (a new start laid 5 rocks for 73) */) { clear = false; whyName = c.name; break; }
                if (!clear) { why[6]++; continue; } int child0 = root.childCount; // something of the world already stands here (a tree, a find): the rule does not know them
                foreach (var m in set)
                {
                    int i = m.rock; var at = gr.Spot + along * (m.x - mx) + away * (m.y - my); at.y = r.GroundY(at.x, at.z);
                    var src = Resources.Load<GameObject>("CrashWatch/" + Names[i]); if (!src) { Debug.LogError("ART-ROCK-1: model missing: " + Names[i]); continue; }
                    var go = Object.Instantiate(src, root, false); go.name = Names[i]; bool low = Names[i].Contains("Low");
                    // the snowy side (-Z) to the Watcher, he stands behind +Z. The Lead 12-24: no rock sits ON the snow like a set-down block: it leans with the ground, sinks 10 to 30 cm, and a drift lies at its foot
                    float gx = (r.GroundY(at.x + 3f, at.z) - r.GroundY(at.x - 3f, at.z)) / 6f, gz = (r.GroundY(at.x, at.z + 3f) - r.GroundY(at.x, at.z - 3f)) / 6f;
                    var lean = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, new Vector3(-gx, 1f, -gz).normalized), S.coverRockLeanDeg);
                    var face = Quaternion.Euler(0f, -m.turn, 0f) * toEye;
                    go.transform.SetPositionAndRotation(at + Vector3.down * (low ? S.coverRockLowSinkM : S.coverRockSinkM), lean * Quaternion.LookRotation(-face, Vector3.up));
                    if (S.coverRockDrift) Drift(r, root, Names[i] + " drift", at + face * (Deep[i] * 0.5f + 0.3f), new Vector3(-face.z, 0f, face.x), face, Wide[i] * 1.15f, low ? 0.4f : 0.7f);
                    foreach (var mr in go.GetComponentsInChildren<Renderer>(true)) mr.sharedMaterial = Mat(Pic[i]);
                    foreach (var col in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(col);
                    foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true)) if (mf.sharedMesh) { var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; mc.convex = false; }
                    Rocks.Add(go.transform); gr.Rocks.Add(go.transform);
                }
                for (int c2 = child0; c2 < root.childCount; c2++) gr.Made.Add(root.GetChild(c2).gameObject);
                Groups.Add(gr);
            }
            Note = $"LD-ROCK-1 within {R:0} m: {Tried} spots tried, {Allowed} allowed, {Groups.Count} groups laid ({Rocks.Count} rocks); refused: near the start {why[0]}, over 25 degrees {why[1]}, bare field {why[2]}, not seen by the Watcher {why[3]}, cover within 45 m {why[4]}, near water {why[5]}, something stands there {why[6]}{(why[6] > 0 ? " (last: " + whyName + ")" : "")}; the rule took {RuleMs:0} ms ({Traced} sight points traced), all of it {sw.Elapsed.TotalMilliseconds:0} ms";
            Debug.Log("CRASHWATCH cover rocks: " + Note);
        }

        static readonly int[] why = new int[7]; static string whyName = "";
    }
}
