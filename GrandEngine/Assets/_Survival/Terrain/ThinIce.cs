using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Terrain
{
    // ICE-CRACK-1 (director 12-26): ice near its limit warns, then breaks under him. Under iceWarnCm it creaks and thin lines open at his
    // feet; under iceBreakCm it cracks loudly, long lines run out, and iceBreakS later a hole opens where he stands (or where it cracked,
    // if he got off it in time). For him only. The hole is a change of the ground's ice, so the save keeps it; it does not freeze over.
    // The rule is the ice scene's (Loop/IcePlay), which is tied to its own flat pond. Every number is in WaterSettings.
    public sealed class ThinIce : MonoBehaviour
    {
        public Walker Player; public GroundData Ground;
        public int Creaks { get; private set; } public int Cracks { get; private set; } public int Breaks { get; private set; }
        public bool Going { get; private set; }              // it has cracked and will break
        public bool Pending => Going || due;                 // a crack or a break is on its way
        public Vector3 LastHole { get; private set; }
        public int HoleQuads { get; private set; }
        const float CreakBeforeCrackS = 0.3f; // stand-in: a crack never comes sooner than this after a creak, so it is never the first he hears
        bool wasThin, due; float dueAt, creakedAt = -99f; Vector3 dueP;
        float breakAt, creakAt, cm; Vector3 crackAt, creakPos; int seenVersion = -1;
        Mesh holeMesh; Material water, white, dark;
        readonly List<Vector2Int> open = new List<Vector2Int>();

        public static ThinIce Make(Transform parent, Walker player, GroundData ground)
        {
            var t = new GameObject("Thin ice").AddComponent<ThinIce>(); t.transform.SetParent(parent, false); t.Player = player; t.Ground = ground; return t;
        }
        void Awake()
        {
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            water = new Material(lit) { name = "ice hole, water" }; water.SetColor("_BaseColor", WaterSurfaces.StandIn); water.SetFloat("_Smoothness", 0.85f); water.SetFloat("_Metallic", 0f); water.SetFloat("_Cull", 0f);
            white = new Material(lit) { name = "ice crack, white" }; white.SetColor("_BaseColor", new Color(0.93f, 0.97f, 1f)); white.SetFloat("_Smoothness", 0.2f); white.SetFloat("_Cull", 0f);
            white.EnableKeyword("_EMISSION"); white.SetColor("_EmissionColor", new Color(0.09f, 0.105f, 0.12f)); white.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; // read at night, not a lamp
            dark = new Material(lit) { name = "ice crack, core" }; dark.SetColor("_BaseColor", new Color(0.01f, 0.02f, 0.03f)); dark.SetFloat("_Smoothness", 0.6f); dark.SetFloat("_Cull", 0f);
            holeMesh = new Mesh { name = "Ice holes, water" };
            var go = new GameObject("Ice holes (water)"); go.transform.SetParent(transform, false); go.AddComponent<MeshFilter>().sharedMesh = holeMesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = water; r.shadowCastingMode = ShadowCastingMode.Off;
        }
        void OnDestroy() { foreach (var w in webs) Destroy(w.M); Destroy(holeMesh); Destroy(water); Destroy(white); Destroy(dark); }

        /// <summary>The ice under a point that carries him, cm; false = none there (dry, or open water). It ends where the drawn ice ends:
        /// the drawn ice of the last point falls to the lake bed within the next half metre and goes under the water sheet at once</summary>
        public bool IceUnder(Vector3 p, out float thickCm)
        {
            Ground.Nearest(p.x, p.z, out int i, out int j); thickCm = 0f; if (!Carries(i, j) || Ground.DrawnHeight(p.x, p.z) < Ground.WaterAt(i, j) - SheetUnderM) return false; thickCm = Ground.IceAt(i, j) * 100f; return true;
        }
        public const float SheetUnderM = 0.02f; // WaterSurfaces draws a frozen body's water this far under its level
        bool Seen(Vector3 p) => IceUnder(p, out _);
        Vector3 NearestSeen(Vector3 p)
        {
            if (Seen(p)) return p;
            for (float r = 0.15f; r < 1.3f; r += 0.15f) for (int k = 0; k < 16; k++) { float a = k * Mathf.PI / 8f; var q = p + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r; if (Seen(q)) return q; }
            return p;
        }
        static readonly float[] bends = { 0f, 35f, -35f, 65f, -65f, 95f, -95f };
        bool Carries(int i, int j) => Ground.InRange(i, j) && Ground.HasWater(i, j) && Ground.IceAt(i, j) >= GroundData.MinWalkIce;

        void Update()
        {
            if (Ground == null) return;
            if (Ground.IceVersion != seenVersion) { seenVersion = Ground.IceVersion; DrawHoles(); }
            Grow(); if (!Player) return;
            var s = WaterSettings.Live; var p = Player.transform.position;
            bool on = s.thinIce && Time.time >= Player.SafeIceUntil && Player.CanSwim && !Player.Held && !Player.Swimming && Player.Grounded && IceUnder(p, out cm) && Ground.WaterAtPoint(p) - 0.15f <= p.y;
            if (Going)
            {
                if (Time.time < breakAt) return;
                Going = false; if (s.thinIce) Break(on && cm < s.iceBreakCm ? p : crackAt, s.iceHoleM * 0.5f); return;
            }
            bool thin = on && cm < s.iceWarnCm, fresh = thin && !wasThin; wasThin = thin;
            if (fresh && Time.time > creakedAt + CreakBeforeCrackS) creakAt = -1f; // stepping onto ice that warns: a creak at once, however thin it is already
            if (thin && cm < s.iceBreakCm && !due)
            {
                due = true; dueP = p; if (creakAt < 0f) Creak(p, s); dueAt = Mathf.Max(Time.time, creakedAt + CreakBeforeCrackS);
            }
            if (due) // cracks in this same frame when the last creak is old enough
            {
                if (Time.time < dueAt) return; due = false; if (!s.thinIce) return;
                if (!(on && cm < s.iceBreakCm)) p = dueP;
                Going = true; crackAt = p; breakAt = Time.time + s.iceBreakS; Cracks++;
                Sfx.Play("ice_crack_big", p, 0.9f); Lines(p, 2.4f, false); return;
            }
            if (!thin) return;
            var d = p - creakPos; d.y = 0f; // a creak at once on new ice, then now and then while he is on it
            if (creakAt >= 0f && (Time.time < creakAt || d.sqrMagnitude < 0.36f && Time.time < creakAt + s.iceCreakS * 2f)) return;
            Creak(p, s);
        }
        void Creak(Vector3 p, WaterSettings s)
        {
            creakedAt = Time.time; creakAt = Time.time + s.iceCreakS; creakPos = p; Creaks++;
            float near = Mathf.InverseLerp(s.iceWarnCm, s.iceBreakCm, cm); // the nearer the limit, the longer and louder
            Sfx.Play("wood_crack", p, Mathf.Lerp(0.35f, 0.7f, near), 0.8f); Lines(p, Mathf.Lerp(0.7f, 1.5f, near), true);
        }

        /// <summary>Opens the ice round a point: the points within r that are near the limit, and always the ones under it</summary>
        public void Break(Vector3 at, float r)
        {
            float c = Ground.Cell, most = WaterSettings.Live.iceWarnCm * 0.01f; int n = 0, reach = Mathf.CeilToInt(r / c) + 1;
            Ground.Nearest(at.x, at.z, out int ci, out int cj);
            for (int j = cj - reach; j <= cj + reach; j++) for (int i = ci - reach; i <= ci + reach; i++)
            {
                if (!Carries(i, j)) continue; float dx = Ground.Origin.x + i * c - at.x, dz = Ground.Origin.y + j * c - at.z, dd = dx * dx + dz * dz;
                bool under = Mathf.Abs(dx) <= c && Mathf.Abs(dz) <= c;
                if (!under && (dd > r * r || Ground.IceAt(i, j) >= most)) continue;
                Open(i, j); n++;
            }
            if (n > 0) Scraps(ci, cj, reach + 3);
            if (n == 0) return; Breaks++; LastHole = at; Sfx.Play("ice_crack_big", at, 1f, 0.85f); CutLines();
        }

        void Open(int i, int j) { Ground.SetSnow(i, j, 0f, 0f); Ground.ChangeIce(i, j, -Ground.IceAt(i, j)); }
        // What the break leaves cut off goes too: a single point hanging by one side or none, and a loose piece under 3 m2 that touches no land.
        // Left standing, such a scrap stopped him as he swam and was too small to climb (swim gate, seed 1, row 15: 46 s against one)
        const int ScrapPoints = 12;
        static readonly Vector2Int[] four = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
        bool Land(int i, int j) => Ground.InRange(i, j) && !Ground.HasWater(i, j);
        void Scraps(int ci, int cj, int box)
        {
            for (bool again = true; again;)
            {
                again = false;
                for (int j = cj - box; j <= cj + box; j++) for (int i = ci - box; i <= ci + box; i++)
                {
                    if (!Carries(i, j)) continue; int by = 0; foreach (var f in four) if (Carries(i + f.x, j + f.y) || Land(i + f.x, j + f.y)) by++;
                    if (by <= 1) { Open(i, j); again = true; }
                }
            }
            var piece = new List<Vector2Int>();
            for (int j = cj - box; j <= cj + box; j++) for (int i = ci - box; i <= ci + box; i++)
            {
                if (!Carries(i, j)) continue; piece.Clear(); piece.Add(new Vector2Int(i, j)); bool held = false;
                for (int k = 0; k < piece.Count && !held; k++) foreach (var f in four)
                {
                    var q = piece[k] + f; if (Land(q.x, q.y)) { held = true; break; }
                    if (!Carries(q.x, q.y) || piece.Contains(q)) continue; piece.Add(q); if (piece.Count >= ScrapPoints) { held = true; break; }
                }
                if (!held) foreach (var q in piece) Open(q.x, q.y);
            }
        }

        // the open-water sheet is made once from the map; a new hole gets its own patch at the same height and colour
        void DrawHoles()
        {
            Ground.IceTaken(open); var set = new HashSet<Vector2Int>(); var vs = new List<Vector3>(); var ts = new List<int>(); float c = Ground.Cell;
            foreach (var q in open) if (!Carries(q.x, q.y)) for (int b = -1; b <= 0; b++) for (int a = -1; a <= 0; a++) set.Add(new Vector2Int(q.x + a, q.y + b));
            foreach (var q in set)
            {
                float y = float.MaxValue; for (int b = 0; b <= 1; b++) for (int a = 0; a <= 1; a++) if (Ground.InRange(q.x + a, q.y + b) && Ground.HasWater(q.x + a, q.y + b)) y = Mathf.Min(y, Ground.WaterAt(q.x + a, q.y + b));
                if (y == float.MaxValue) continue; float x = Ground.Origin.x + q.x * c, z = Ground.Origin.y + q.y * c; y -= 0.022f; int n = vs.Count;
                vs.Add(new Vector3(x, y, z)); vs.Add(new Vector3(x + c, y, z)); vs.Add(new Vector3(x, y, z + c)); vs.Add(new Vector3(x + c, y, z + c));
                ts.Add(n); ts.Add(n + 2); ts.Add(n + 1); ts.Add(n + 1); ts.Add(n + 2); ts.Add(n + 3);
            }
            HoleQuads = set.Count; holeMesh.Clear(); holeMesh.indexFormat = vs.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            holeMesh.SetVertices(vs); holeMesh.SetTriangles(ts, 0); holeMesh.RecalculateNormals(); holeMesh.RecalculateBounds();
        }

        // ---- the lines: strips on top of the ice and its dusting of snow; they run out from his feet ----
        struct Seg { public Vector3 A, B; public float Wa, Wb, From; }
        sealed class Web { public GameObject Go; public Mesh M; public readonly List<Seg> S = new List<Seg>(); public float Shown, Far, Speed; public bool Dirty = true, Core; }
        readonly List<Web> webs = new List<Web>(); const int MaxWebs = 40;
        /// <summary>Gates: how many drawn pieces of line are on drawn ice inside a camera's picture (what stands before them is not counted)</summary>
        public int LinesInPicture(Camera cam)
        {
            int n = 0; foreach (var w in webs) foreach (var s in w.S)
            {
                if (s.From > w.Shown) break; var m = (s.A + s.B) * 0.5f; if (!Seen(m)) continue; m.y = Ground.SurfaceHeight(m.x, m.z); var v = cam.WorldToViewportPoint(m); if (v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f) n++;
            }
            return n;
        }
        public int LinesNow { get { int n = 0; foreach (var w in webs) n += w.S.Count; return n; } }
        readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); readonly List<int> t0 = new List<int>(), t1 = new List<int>();
        void Lines(Vector3 at, float reach, bool small)
        {
            var w = new Web { Speed = small ? 4f : 9f, Core = !small }; int arms = small ? 6 : 11; float a0 = Random.value * 360f;
            at = NearestSeen(at);
            for (int k = 0; k < arms; k++) Arm(w, at, a0 + (k + Random.Range(-0.3f, 0.3f)) * 360f / arms, reach * Random.Range(0.6f, 1f), small ? 0.045f : 0.065f, 0f, small ? 1 : 2);
            if (w.S.Count == 0) return; w.S.Sort((x, y) => x.From.CompareTo(y.From)); w.Far = w.S[w.S.Count - 1].From + 0.4f;
            w.M = new Mesh { name = "ice lines" }; w.Go = new GameObject("ice lines"); w.Go.transform.SetParent(transform, false); w.Go.AddComponent<MeshFilter>().sharedMesh = w.M;
            var r = w.Go.AddComponent<MeshRenderer>(); r.sharedMaterials = new[] { white, dark }; r.shadowCastingMode = ShadowCastingMode.Off; webs.Add(w);
            if (webs.Count > MaxWebs) Drop(0);
        }
        void Drop(int k) { Destroy(webs[k].Go); Destroy(webs[k].M); webs.RemoveAt(k); }
        void Arm(Web w, Vector3 p, float deg, float len, float wide, float from, int forks)
        {
            for (float run = 0f; run < len;)
            {
                float step = Mathf.Min(len - run + 0.02f, Random.Range(0.14f, 0.42f)), dir = deg + Random.Range(-26f, 26f), side = Random.value < 0.5f ? -1f : 1f; var q = p; bool ok = false;
                // at the edge of the ice a line turns along it: ending there, the crack ran out behind the camera only
                foreach (float bend in bends) { float to = dir + bend * side; q = p + new Vector3(Mathf.Sin(to * Mathf.Deg2Rad), 0f, Mathf.Cos(to * Mathf.Deg2Rad)) * step; if (!Seen(q)) continue; if (bend != 0f) deg = to; dir = to; ok = true; break; }
                float a = wide * (1f - 0.75f * run / len), b = wide * (1f - 0.75f * Mathf.Min(1f, (run + step) / len)); if (!ok || !Seen(p)) return;
                w.S.Add(new Seg { A = p, B = q, Wa = a, Wb = b, From = from + run }); p = q; run += step;
                if (forks > 0 && run > 0.4f && Random.value < 0.22f) Arm(w, p, dir + (Random.value < 0.5f ? -1f : 1f) * Random.Range(30f, 60f), (len - run) * 0.55f, b * 0.8f, from + run, forks - 1);
            }
        }
        void Grow()
        {
            foreach (var w in webs)
            {
                if (!w.Dirty && w.Shown >= w.Far) continue; w.Shown = Mathf.Min(w.Far, w.Shown + w.Speed * Mathf.Min(0.05f, Time.deltaTime)); w.Dirty = false; vs.Clear(); ns.Clear(); t0.Clear(); t1.Clear();
                foreach (var s in w.S)
                {
                    if (s.From > w.Shown) break; var b = Vector3.Lerp(s.A, s.B, Mathf.Clamp01((w.Shown - s.From) / 0.3f));
                    Strip(t0, s.A, b, s.Wa, s.Wb, 0.02f); if (w.Core && s.Wa > 0.03f) Strip(t1, s.A, b, s.Wa * 0.35f, s.Wb * 0.35f, 0.026f);
                }
                w.M.Clear(); w.M.SetVertices(vs); w.M.SetNormals(ns); w.M.subMeshCount = 2; w.M.SetTriangles(t0, 0); w.M.SetTriangles(t1, 1); w.M.RecalculateBounds();
            }
        }
        void Strip(List<int> t, Vector3 a, Vector3 b, float wa, float wb, float up)
        {
            var d = b - a; d.y = 0f; if (d.sqrMagnitude < 1e-8f) return; d.Normalize(); var s = new Vector3(d.z, 0f, -d.x) * 0.5f; int n = vs.Count;
            a.y = Ground.SurfaceHeight(a.x, a.z) + up; b.y = Ground.SurfaceHeight(b.x, b.z) + up;
            vs.Add(a - s * wa); vs.Add(a + s * wa); vs.Add(b - s * wb); vs.Add(b + s * wb); for (int i = 0; i < 4; i++) ns.Add(Vector3.up); t.Add(n); t.Add(n + 2); t.Add(n + 1); t.Add(n + 1); t.Add(n + 2); t.Add(n + 3);
        }
        void CutLines()
        {
            for (int k = webs.Count - 1; k >= 0; k--) { var w = webs[k]; if (w.S.RemoveAll(s => !IceUnder(s.A, out _) || !IceUnder(s.B, out _)) > 0) w.Dirty = true; if (w.S.Count == 0) Drop(k); }
        }
    }
}
