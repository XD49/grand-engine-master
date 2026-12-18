using System.Collections.Generic;
using System.Diagnostics;
using GE.Survival.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GE.Survival.Swarm
{
    // SWARM-1 (Lead 12-19): many cheap swarm machines. No per-enemy pathfinding, Animator, rigidbody or GameObject: plain arrays,
    // one shared flow map toward the target (rebuilt when the target moves a cell or a wall cell changes), a spatial hash for
    // keeping apart, procedural spike-leg motion, all drawn instanced (body, 4 legs, the eye). Only the nearest few get a pooled
    // collider each (body + eye) so the gun can hit them through IHit. Grey box; every number is a start value.
    [System.Serializable]
    public sealed class SwarmSettings
    {
        [Tooltip("Run speed on the snow, m/s (min, max)")] public Vector2 speedMs = new Vector2(4.2f, 5.4f);
        [Tooltip("Turn rate toward the flow, deg/s")] public float turnDeg = 360f;
        [Tooltip("Keep this far apart, m, and how hard")] public float apartM = 0.9f, apartPush = 6f;
        [Tooltip("Body: length, width, height of the shell, m; its belly above the snow, m")] public Vector3 bodyM = new Vector3(0.7f, 0.42f, 0.22f); public float bellyM = 0.42f;
        [Tooltip("Spike legs: stride, lift, steps per metre")] public float strideM = 0.32f, liftM = 0.12f, stepsPerM = 1.6f;
        [Tooltip("Hit points (a rifle shot ~55: 1-2 shots), an eye shot kills")] public float hp = 100f;
        [Tooltip("Colliders for the nearest this many (the gun's targets), within this range, m")] public int colliders = 96; public float colliderRangeM = 90f;
        [Tooltip("Flow map: cell size, m; rebuilt at most this often, s")] public float flowCellM = 1f, flowEveryS = 0.2f;
        [Tooltip("Flow map: a local window this wide round the site (the sleeper), m; outside it they run straight at the window")] public float windowM = 128f;
        [Tooltip("A step higher than this between neighbouring cells blocks (a rock face), m per cell (0.9 at 1 m = 42 deg)")] public float maxStepM = 0.9f;
        [Tooltip("Uphill: each metre of rise adds this many cells' cost; speed x (1 - this x the slope) going up")] public float climbCost = 4f, climbSlow = 0.8f;
        [Tooltip("A wall cell in the way costs this many open cells (they go round if it is shorter, else gnaw through)")] public int wallCost = 25;
        [Tooltip("Stop this far from the target, m")] public float reachM = 1.1f;
    }

    public sealed class SwarmRig : MonoBehaviour
    {
        public SwarmSettings settings = new SwarmSettings();
        public static SwarmRig I { get; private set; }
        public IGroundHost Host;

        // ---------------- the agents (struct of arrays) ----------------
        public const int Max = 1024;
        public int Count { get; private set; }
        public readonly Vector3[] Pos = new Vector3[Max];
        readonly Vector3[] vel = new Vector3[Max];
        readonly float[] yaw = new float[Max], gait = new float[Max], speed = new float[Max];
        public readonly float[] Hp = new float[Max];
        readonly byte[] alive = new byte[Max];
        public int Alive { get; private set; }
        public float UpdateMs { get; private set; }   // the swarm's own CPU time this frame (move + flow + draw lists)
        public float FlowMs { get; private set; }
        int stuck; public int StuckNow => stuck; // agents in the window on a cell the target cannot be reached from
        public Vector3 Target;                         // where the flow leads (the player, the pulse source)
        public bool FollowPlayer = true;
        public Vector3 Site;              // the flow window's centre (the sleeper); unset = the player's start
        bool siteSet; public void SetSite(Vector3 p) { Site = p; siteSet = true; cost = null; }
        // the world's own blocks the flat ground cannot see (the one world: open water; rocks): true = no way through
        public System.Func<float, float, bool> Blocked;

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        public int Spawn(Vector3 at, float yawDeg)
        {
            int k = -1; for (int i = 0; i < Count; i++) if (alive[i] == 0) { k = i; break; }
            if (k < 0) { if (Count >= Max) return -1; k = Count++; }
            Pos[k] = at; vel[k] = Vector3.zero; yaw[k] = yawDeg; gait[k] = Random.value * 10f; speed[k] = Random.Range(settings.speedMs.x, settings.speedMs.y);
            Hp[k] = settings.hp; alive[k] = 1; Alive++;
            return k;
        }
        public void Kill(int k) { if (k < 0 || k >= Count || alive[k] == 0) return; alive[k] = 0; Alive--; }
        public void Clear() { for (int i = 0; i < Count; i++) alive[i] = 0; Count = 0; Alive = 0; }
        public bool IsAlive(int k) => k >= 0 && k < Count && alive[k] != 0;

        // ---------------- the flow map ----------------
        int fnx, fnz; Vector2 fo; float fc; int[] cost; Vector2[] flow; byte[] wall; float flowT = -1f; Vector2Int flowAt = new Vector2Int(int.MinValue, 0); int wallsVer = -1;
        readonly Queue<int> q = new Queue<int>(); readonly List<int>[] buckets = new List<int>[64];
        void FlowSetup()
        {
            if (!siteSet) Site = Host.StartPoint;
            fc = settings.flowCellM; fnx = fnz = Mathf.Max(8, Mathf.RoundToInt(settings.windowM / fc)); fo = new Vector2(Site.x - fnx * fc * 0.5f, Site.z - fnz * fc * 0.5f);
            cost = new int[fnx * fnz]; flow = new Vector2[fnx * fnz]; wall = new byte[fnx * fnz]; hgt = new float[fnx * fnz]; open = new byte[fnx * fnz];
            ReadGround();
            hashHead = new int[fnx * fnz]; hashNext = new int[Max];
        }
        float[] hgt; byte[] open; // the ground under each cell centre (the snow surface), and whether a body can stand there at all
        public bool InWindow(Vector3 p) => cost != null && p.x >= fo.x && p.z >= fo.y && p.x < fo.x + fnx * fc && p.z < fo.y + fnz * fc;
        // the same ground the one world reads (the host's GroundData: firm ground + snow); off its grid or blocked by the world = closed
        public void ReadGround()
        {
            var g = Host.Ground;
            for (int z = 0; z < fnz; z++)
                for (int x = 0; x < fnx; x++)
                {
                    float wx = fo.x + (x + 0.5f) * fc, wz = fo.y + (z + 0.5f) * fc; int c = z * fnx + x;
                    bool on = g.Contains(wx, wz) && (Blocked == null || !Blocked(wx, wz));
                    open[c] = (byte)(on ? 1 : 0); hgt[c] = on ? g.SurfaceHeight(wx, wz) : 0f;
                }
            flowAt = new Vector2Int(int.MinValue, 0);
        }
        // a step from cell a to its neighbour b: -1 = no way (a rock face, closed ground), else its cost
        int StepCost(int a, int b)
        {
            if (open[b] == 0) return -1; float rise = hgt[b] - hgt[a]; if (Mathf.Abs(rise) > settings.maxStepM * fc) return -1;
            return 1 + Mathf.RoundToInt(Mathf.Max(0f, rise) * settings.climbCost) + (wall[b] != 0 ? settings.wallCost : 0);
        }
        Vector2Int CellOf(Vector3 p) => new Vector2Int(Mathf.Clamp(Mathf.FloorToInt((p.x - fo.x) / fc), 0, fnx - 1), Mathf.Clamp(Mathf.FloorToInt((p.z - fo.y) / fc), 0, fnz - 1));
        void Walls()
        {
            System.Array.Clear(wall, 0, wall.Length);
            foreach (var c in BreakCells.All)
            {
                if (c == null || !c.Blocking) continue; var b = c.Bounds; var a0 = CellOf(b.min); var a1 = CellOf(b.max);
                for (int j = a0.y; j <= a1.y; j++) for (int i = a0.x; i <= a1.x; i++) wall[j * fnx + i] = 1;
            }
        }
        // Dijkstra on a grid with small integer costs (open 1, wall wallCost): a bucket queue, 4 neighbours; then each cell's flow
        // points at its cheapest of 8 neighbours (smooth diagonals)
        void BuildFlow(Vector2Int t)
        {
            var sw = Stopwatch.StartNew();
            if (BreakCells.Version != wallsVer) { wallsVer = BreakCells.Version; Walls(); }
            for (int i = 0; i < cost.Length; i++) cost[i] = int.MaxValue;
            int nb = buckets.Length; for (int i = 0; i < nb; i++) { if (buckets[i] == null) buckets[i] = new List<int>(256); else buckets[i].Clear(); }
            int t0 = t.y * fnx + t.x; cost[t0] = 0; buckets[0].Add(t0); int cur = 0, left = 1;
            while (left > 0)
            {
                var bk = buckets[cur % nb];
                for (int bi = 0; bi < bk.Count; bi++)
                {
                    int c = bk[bi]; left--; if (cost[c] != cur) continue;
                    int cx = c % fnx, cz = c / fnx;
                    for (int d = 0; d < 4; d++)
                    {
                        int x = cx + (d == 0 ? 1 : d == 1 ? -1 : 0), z = cz + (d == 2 ? 1 : d == 3 ? -1 : 0);
                        if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                        int n = z * fnx + x, w = StepCost(n, c); if (w < 0) continue; w = Mathf.Clamp(w, 1, nb - 1); int nc = cur + w;
                        if (nc < cost[n]) { cost[n] = nc; buckets[nc % nb].Add(n); left++; }
                    }
                }
                bk.Clear(); cur++;
            }
            for (int z = 0; z < fnz; z++)
                for (int x = 0; x < fnx; x++)
                {
                    int c = z * fnx + x, best = cost[c]; Vector2 dir = Vector2.zero;
                    for (int dz = -1; dz <= 1; dz++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dz == 0) continue; int xx = x + dx, zz = z + dz; if (xx < 0 || zz < 0 || xx >= fnx || zz >= fnz) continue;
                            int v = cost[zz * fnx + xx]; if (StepCost(c, zz * fnx + xx) < 0) continue; if (dx != 0 && dz != 0 && (StepCost(c, z * fnx + xx) < 0 || StepCost(c, zz * fnx + x) < 0)) continue;
                            if (v < best) { best = v; dir = new Vector2(dx, dz); }
                        }
                    flow[c] = dir.normalized;
                }
            FlowMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        public Vector2 FlowAt(Vector3 p) { var c = CellOf(p); return flow != null ? flow[c.y * fnx + c.x] : Vector2.zero; }
        public bool WallAt(Vector3 p) { var c = CellOf(p); return wall != null && wall[c.y * fnx + c.x] != 0; }

        // ---------------- the spatial hash (keeping apart) ----------------
        int[] hashHead, hashNext;
        void Hash()
        {
            for (int i = 0; i < hashHead.Length; i++) hashHead[i] = -1;
            for (int k = 0; k < Count; k++) { if (alive[k] == 0 || !InWindow(Pos[k])) continue; var c = CellOf(Pos[k]); int h = c.y * fnx + c.x; hashNext[k] = hashHead[h]; hashHead[h] = k; }
        }

        // ---------------- update ----------------
        void Update()
        {
            if (Host == null) Host = FindAnyObjectByType<SwarmHost>();
            if (Host == null || !Host.Ready || Host.Ground == null) return;
            if (cost == null) FlowSetup();
            var sw = Stopwatch.StartNew(); float dt = Mathf.Min(Time.deltaTime, 0.05f); var S = settings; var g = Host.Ground;
            if (FollowPlayer && Host.Player) Target = Host.Player.transform.position;
            var tc = CellOf(Target);
            if ((tc != flowAt || BreakCells.Version != wallsVer) && Time.time - flowT >= S.flowEveryS) { flowAt = tc; flowT = Time.time; BuildFlow(tc); }
            Hash(); stuck = 0;
            float apart2 = S.apartM * S.apartM, turn = S.turnDeg * dt;
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0) continue;
                var p = Pos[k]; var to = Target - p; to.y = 0f; float dist = to.magnitude;
                Vector2 f;
                if (!InWindow(p)) { var tw = Site - p; tw.y = 0f; f = new Vector2(tw.x, tw.z).normalized; }
                else if (dist < 6f && Mathf.Abs(Target.y - p.y) < 1f) f = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist);
                else { f = FlowAt(p); if (f == Vector2.zero && cost[CellOf(p).y * fnx + CellOf(p).x] == int.MaxValue) stuck++; }
                Vector3 want = new Vector3(f.x, 0f, f.y) * (dist > S.reachM ? speed[k] : 0f);
                // keep apart: the 3x3 cells round it
                var c = CellOf(p); Vector3 push = Vector3.zero;
                for (int dz = -1; dz <= 1; dz++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int x = c.x + dx, z = c.y + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                        for (int o = hashHead[z * fnx + x]; o >= 0; o = hashNext[o])
                        {
                            if (o == k) continue; var d = p - Pos[o]; d.y = 0f; float d2 = d.sqrMagnitude;
                            if (d2 < apart2 && d2 > 1e-6f) { float dd = Mathf.Sqrt(d2); push += d / dd * (S.apartM - dd); }
                        }
                    }
                var v = Vector3.MoveTowards(vel[k], want + push * S.apartPush, 18f * dt);
                var np = p + v * dt;
                if (InWindow(p) && InWindow(np))
                {
                    int a = CellOf(p).y * fnx + CellOf(p).x, b = CellOf(np).y * fnx + CellOf(np).x;
                    if (a != b && StepCost(a, b) < 0) { v = Vector3.zero; np = p; } // a rock face: no way up or down here
                    else if (a != b) { float rise = hgt[b] - hgt[a]; if (rise > 0f) { float slow = Mathf.Clamp(1f - S.climbSlow * rise / fc, 0.4f, 1f); v *= slow; np = p + v * dt; } }
                }
                vel[k] = v; p = np;
                if (!g.Contains(p.x, p.z)) { p.x = Mathf.Clamp(p.x, g.Origin.x + 0.5f, g.Origin.x + g.SizeX - 0.5f); p.z = Mathf.Clamp(p.z, g.Origin.y + 0.5f, g.Origin.y + g.SizeZ - 0.5f); }
                p.y = g.SurfaceHeight(p.x, p.z); Pos[k] = p;
                float hs = new Vector2(v.x, v.z).magnitude;
                if (hs > 0.2f) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, turn);
                gait[k] += hs * dt * S.stepsPerM * Mathf.PI * 2f;
            }
            Colliders();
            Draw();
            UpdateMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        // ---------------- drawing (instanced) ----------------
        Mesh cube, ball; Material bodyMat, legMat, eyeMat; RenderParams rpBody, rpLeg, rpEye;
        readonly List<Matrix4x4> mBody = new List<Matrix4x4>(Max), mLeg = new List<Matrix4x4>(Max * 4), mEye = new List<Matrix4x4>(Max);
        static readonly Vector3[] hips = { new Vector3(-0.5f, 0f, 0.38f), new Vector3(0.5f, 0f, 0.38f), new Vector3(-0.5f, 0f, -0.38f), new Vector3(0.5f, 0f, -0.38f) };
        void Draw()
        {
            if (!cube)
            {
                var a = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = a.GetComponent<MeshFilter>().sharedMesh; Destroy(a);
                var b = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball = b.GetComponent<MeshFilter>().sharedMesh; Destroy(b);
                bodyMat = Mat(new Color(0.16f, 0.16f, 0.17f), Color.black); legMat = Mat(new Color(0.10f, 0.10f, 0.11f), Color.black); eyeMat = Mat(new Color(1f, 0.45f, 0.15f), new Color(4f, 1.4f, 0.4f));
                rpBody = new RenderParams(bodyMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(Vector3.zero, Vector3.one * 5000f) };
                rpLeg = new RenderParams(legMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, worldBounds = rpBody.worldBounds };
                rpEye = new RenderParams(eyeMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, worldBounds = rpBody.worldBounds };
            }
            mBody.Clear(); mLeg.Clear(); mEye.Clear(); var S = settings; var bm = S.bodyM;
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0) continue;
                float bob = Mathf.Abs(Mathf.Sin(gait[k])) * 0.04f;
                var rot = Quaternion.Euler(0f, yaw[k], 0f); var c = Pos[k] + Vector3.up * (S.bellyM + bm.z * 0.5f + bob);
                mBody.Add(Matrix4x4.TRS(c, rot, new Vector3(bm.y, bm.z, bm.x)));
                mEye.Add(Matrix4x4.TRS(c + rot * new Vector3(0f, bm.z * 0.25f, bm.x * 0.5f), rot, Vector3.one * 0.13f));
                for (int l = 0; l < 4; l++)
                {
                    var h = hips[l]; var hip = c + rot * new Vector3(h.x * bm.y, -bm.z * 0.3f, h.z * bm.x);
                    float ph = gait[k] + (l == 0 || l == 3 ? 0f : Mathf.PI); float sw = Mathf.Sin(ph), up = Mathf.Max(0f, Mathf.Cos(ph));
                    var foot = Pos[k] + rot * new Vector3(h.x * bm.y * 1.7f, 0f, h.z * bm.x * 1.25f + sw * S.strideM * 0.5f) + Vector3.up * up * S.liftM;
                    // a knee: the spike bends up and out (two segments)
                    var knee = (hip + foot) * 0.5f + Vector3.up * 0.16f + rot * new Vector3(Mathf.Sign(h.x) * 0.12f, 0f, 0f);
                    Seg(hip, knee, 0.05f); Seg(knee, foot, 0.035f);
                }
            }
            if (mBody.Count > 0) { Graphics.RenderMeshInstanced(rpBody, cube, 0, mBody); Graphics.RenderMeshInstanced(rpLeg, cube, 0, mLeg); Graphics.RenderMeshInstanced(rpEye, ball, 0, mEye); }
        }
        void Seg(Vector3 a, Vector3 b, float w) { var d = b - a; float n = d.magnitude; if (n < 1e-4f) return; mLeg.Add(Matrix4x4.TRS((a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d / n), new Vector3(w, n, w))); }
        static Material Mat(Color c, Color glow)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { enableInstancing = true }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.15f);
            if (glow.maxColorComponent > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); }
            return m;
        }

        // ---------------- hit colliders (pooled, the nearest only) ----------------
        sealed class Proxy : MonoBehaviour, IHit
        {
            public SwarmRig Rig; public int K = -1; public bool Eye;
            public void Hit(float dmg, Vector3 point, bool weakPoint) { if (Rig) Rig.HitAgent(K, dmg, point, weakPoint || Eye); }
        }
        readonly List<(Proxy body, Proxy eye)> pool = new List<(Proxy, Proxy)>(); readonly List<int> near = new List<int>(); float[] nearD;
        void Colliders()
        {
            var S = settings; if (S.colliders <= 0 || !Host.Player) return;
            while (pool.Count < S.colliders)
            {
                var go = new GameObject("swarm hit " + pool.Count); go.transform.SetParent(transform, false); go.layer = gameObject.layer;
                var bc = go.AddComponent<BoxCollider>(); bc.isTrigger = false; var pb = go.AddComponent<Proxy>(); pb.Rig = this;
                var ego = new GameObject("eye"); ego.transform.SetParent(go.transform, false); var sc = ego.AddComponent<SphereCollider>(); sc.radius = 0.5f; var pe = ego.AddComponent<Proxy>(); pe.Rig = this; pe.Eye = true;
                var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true;
                pool.Add((pb, pe));
            }
            var me = Host.Player.transform.position; float r2 = S.colliderRangeM * S.colliderRangeM; near.Clear();
            if (nearD == null || nearD.Length < Max) nearD = new float[Max];
            for (int k = 0; k < Count; k++) { if (alive[k] == 0) continue; float d = (Pos[k] - me).sqrMagnitude; if (d <= r2) { near.Add(k); nearD[k] = d; } }
            if (near.Count > pool.Count) near.Sort((a, b) => nearD[a].CompareTo(nearD[b]));
            var bm = S.bodyM;
            for (int i = 0; i < pool.Count; i++)
            {
                var (pb, pe) = pool[i]; bool on = i < near.Count;
                if (pb.gameObject.activeSelf != on) pb.gameObject.SetActive(on);
                if (!on) { pb.K = pe.K = -1; continue; }
                int k = near[i]; pb.K = pe.K = k; var rot = Quaternion.Euler(0f, yaw[k], 0f);
                var c = Pos[k] + Vector3.up * (S.bellyM + bm.z * 0.5f);
                pb.transform.SetPositionAndRotation(c, rot); pb.transform.localScale = new Vector3(bm.y, bm.z * 1.6f, bm.x);
                pe.transform.localPosition = new Vector3(0f, 0.25f, 0.5f); pe.transform.localScale = new Vector3(0.13f / bm.y, 0.13f / (bm.z * 1.6f), 0.13f / bm.x);
            }
        }
        public System.Action<int, Vector3, bool, bool> OnHit; // agent, point, weak point, killed (the swarm's own seen/heard hook)
        public void HitAgent(int k, float dmg, Vector3 point, bool weak)
        {
            if (!IsAlive(k)) return; Hp[k] -= weak ? Hp[k] + 1f : dmg; bool dead = Hp[k] <= 0f;
            Sfx.Play(dead ? "machine_die" : "bullet_hit", point, 1f, Random.Range(0.9f, 1.15f));
            if (dead) Kill(k);
            OnHit?.Invoke(k, point, weak, dead);
        }
    }
}
