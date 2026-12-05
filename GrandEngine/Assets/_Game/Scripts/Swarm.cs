using UnityEngine;
using UnityEngine.Rendering;

namespace GrandEngine
{
    // Swarm tech spike (Lead brief Sat 5 Dec, Fight Gym F3): Swarmlings as PLAIN DATA. No GameObject, collider or
    // MonoBehaviour per raider. One SwarmRunner ticks every Swarmling in flat arrays, a uniform grid keeps them apart,
    // the gun hits them with a ray against spheres (Fight.Shoot), and they are drawn with GPU instancing (one draw call
    // per 1023). This is the shape the raider sim would take in recode part 2 if the numbers hold.
    // Knobs (all fight_swarm_*): speed, hp, hit, hit gap, radius, shadows.
    public static class Swarm
    {
        public const int Max = 2048;
        public static int Count;
        public static readonly Vector3[] Pos = new Vector3[Max], Vel = new Vector3[Max];
        public static readonly float[] Hp = new float[Max], AtkT = new float[Max], Flash = new float[Max], Phase = new float[Max], Age = new float[Max];
        // the leave rule (like the Caller's and the ranged raider's): a raid's Swarmling leaves when its raid ends, or when it is
        // older than fight_swarm_leave_s. It runs out from the base, doesn't bite, and is gone past fight_swarm_gone_m.
        // Gym swarms (raid = false) never leave.
        public static readonly bool[] Raid = new bool[Max], Leaving = new bool[Max];
        public static int Kills, Hits, Left;
        public static float TickMs; // the last sim tick's cost (ms), for the meter

        static float K(string k, float d) => Knobs.Get(k, d);
        public static float Speed => K("fight_swarm_speed", 7f);
        public static float MaxHp => K("fight_swarm_hp", 1f);
        public static float Radius => K("fight_swarm_radius_m", 0.4f);

        public static void Clear() { Count = 0; Kills = Hits = Left = 0; }

        // the raid is over: every raid Swarmling still alive heads out (Fight.EndRaid)
        public static void RaidOver()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Raid[i] && !Leaving[i]) { Leaving[i] = true; n++; }
            if (n > 0) Telemetry.Log("swarm_leave", "n", n, "why", "raid_end");
        }

        // n Swarmlings on an arc of radius r around 'centre', facing direction 'fwd' (spread = the arc's half angle)
        public static void SpawnArc(int n, Vector3 centre, Vector3 fwd, float r, float spreadDeg = 50f, bool raid = true)
        {
            fwd.y = 0f; if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
            float baseYaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
            for (int i = 0; i < n && Count < Max; i++)
            {
                float a = (baseYaw + Random.Range(-spreadDeg, spreadDeg)) * Mathf.Deg2Rad, rr = r + Random.Range(-4f, 8f);
                int k = Count++;
                Pos[k] = centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * rr; Pos[k].y = 0f;
                Vel[k] = Vector3.zero; Hp[k] = MaxHp; AtkT[k] = Random.Range(0f, 1f); Flash[k] = 0f; Phase[k] = Random.value * 10f;
                Age[k] = 0f; Raid[k] = raid; Leaving[k] = false;
            }
            SwarmRunner.Ensure(); // the game has no Gym runner: this is what makes a raid's swarm move
            Telemetry.Log("swarm_spawn", "n", n, "alive", Count);
        }

        static void RemoveAt(int i)
        {
            int last = --Count;
            Pos[i] = Pos[last]; Vel[i] = Vel[last]; Hp[i] = Hp[last]; AtkT[i] = AtkT[last]; Flash[i] = Flash[last]; Phase[i] = Phase[last];
            Age[i] = Age[last]; Raid[i] = Raid[last]; Leaving[i] = Leaving[last];
        }

        // ---------------- the gun ----------------
        // The nearest Swarmling a shot from 'from' along 'dir' (normalised) hits within 'range'; -1 = none.
        public static int Ray(Vector3 from, Vector3 dir, float range, out float dist)
        {
            dist = range; int best = -1;
            float r = Radius, r2 = r * r;
            for (int i = 0; i < Count; i++)
            {
                var c = Pos[i]; c.y = r;
                var oc = c - from;
                float t = Vector3.Dot(oc, dir);
                if (t < 0f || t > dist + r) continue;
                float d2 = oc.sqrMagnitude - t * t;
                if (d2 > r2) continue;
                float th = t - Mathf.Sqrt(r2 - d2);
                if (th < dist) { dist = Mathf.Max(0f, th); best = i; }
            }
            return best;
        }

        public static void Hit(int i, float dmg, Vector3 dir)
        {
            if (i < 0 || i >= Count) return;
            Hits++;
            Hp[i] -= dmg; Flash[i] = 0.08f;
            dir.y = 0f; Vel[i] += dir.normalized * 3f; // a small shove
            if (Hp[i] <= 0f) { Kills++; Tracer.Spark(Pos[i] + Vector3.up * 0.3f, Vector3.up); RemoveAt(i); }
        }

        // ---------------- the sim ----------------
        const float Cell = 1.5f; const int GridN = 256; // 384 m square (a swarm can start 150 m out) around the target, hashed into GridN x GridN cells
        static readonly int[] head = new int[GridN * GridN], next = new int[Max];
        static Vector3 gridO;

        public static void Tick(float dt)
        {
            if (Count == 0 || dt <= 0f) { TickMs = 0f; return; }
            var t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var en = Gleaner.Target(Vector3.zero); // the co-op hook: the one place an enemy picks its player
            bool playerOk = en && !en.Dead;
            Vector3 tp = playerOk ? en.transform.position : Pos[0]; tp.y = 0f;
            float speed = Speed, r = Radius, sep = r * 2.5f, sep2 = sep * sep, reach = K("fight_swarm_reach_m", 1.1f) + r;
            float hit = K("fight_swarm_hit", 3f), gap = Mathf.Max(0.1f, K("fight_swarm_hit_gap_s", 0.8f));
            float steer = 1f - Mathf.Exp(-6f * dt);
            float leaveS = K("fight_swarm_leave_s", 150f), goneM = K("fight_swarm_gone_m", 75f);
            Vector3 home = EngineCore.I ? EngineCore.I.transform.position : Vector3.zero; home.y = 0f;

            // bucket everyone into the grid
            gridO = tp - new Vector3(GridN * Cell * 0.5f, 0f, GridN * Cell * 0.5f);
            System.Array.Clear(head, 0, head.Length);
            for (int i = 0; i < Count; i++)
            {
                int c = CellOf(Pos[i]);
                next[i] = head[c]; head[c] = i + 1; // 1-based so 0 = empty
            }

            for (int i = 0; i < Count; i++)
            {
                var p = Pos[i];
                Age[i] += dt;
                if (Raid[i] && !Leaving[i] && leaveS > 0f && Age[i] > leaveS) { Leaving[i] = true; Telemetry.Log("swarm_leave", "n", 1, "why", "age"); }
                var to = tp - p; to.y = 0f; float d = to.magnitude;
                Vector3 want = d > 0.01f ? to / d * speed : Vector3.zero;
                if (d < reach * 0.8f) want = Vector3.zero; // at the player: stop and bite
                if (Leaving[i])
                {
                    var o0 = p - home; o0.y = 0f; float od0 = o0.magnitude;
                    want = (od0 > 0.01f ? o0 / od0 : Vector3.forward) * speed;
                    d = float.MaxValue; // no bite on the way out
                }
                // separation from neighbours in the 3x3 cells around
                Vector3 push = Vector3.zero;
                int cx = Mathf.Clamp((int)((p.x - gridO.x) / Cell), 0, GridN - 1), cz = Mathf.Clamp((int)((p.z - gridO.z) / Cell), 0, GridN - 1);
                for (int z = cz - 1; z <= cz + 1; z++)
                {
                    if (z < 0 || z >= GridN) continue;
                    for (int x = cx - 1; x <= cx + 1; x++)
                    {
                        if (x < 0 || x >= GridN) continue;
                        for (int j = head[z * GridN + x] - 1; j >= 0; j = next[j] - 1)
                        {
                            if (j == i) continue;
                            var o = p - Pos[j]; o.y = 0f; float o2 = o.sqrMagnitude;
                            if (o2 >= sep2) continue;
                            if (o2 < 1e-6f) { o = new Vector3(Mathf.Sin(i), 0f, Mathf.Cos(i)) * 0.01f; o2 = 1e-4f; }
                            float od = Mathf.Sqrt(o2);
                            push += o / od * (sep - od) / sep;
                        }
                    }
                }
                want += push * speed * 1.5f;
                Vel[i] = Vector3.Lerp(Vel[i], want, steer);
                p += Vel[i] * dt; p.y = 0f;
                Pos[i] = p;
                if (Flash[i] > 0f) Flash[i] -= dt;
                Phase[i] += dt * (4f + Vel[i].magnitude * 2f);
                // the bite
                if ((AtkT[i] -= dt) <= 0f && playerOk && d < reach) { AtkT[i] = gap; en.Hurt(hit); }
            }
            // leavers out of sight are gone (not kills); after the loop so the grid's indices stay good
            for (int i = Count - 1; i >= 0; i--)
            {
                if (!Leaving[i]) continue;
                var o = Pos[i] - home; o.y = 0f;
                if (o.sqrMagnitude > goneM * goneM) { RemoveAt(i); Left++; }
            }
            TickMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        static int CellOf(Vector3 p)
        {
            int x = Mathf.Clamp((int)((p.x - gridO.x) / Cell), 0, GridN - 1), z = Mathf.Clamp((int)((p.z - gridO.z) / Cell), 0, GridN - 1);
            return z * GridN + x;
        }

        // ---------------- drawing ----------------
        static Mesh mesh; static Material bodyM, flashM;
        static readonly Matrix4x4[] mats = new Matrix4x4[Max], flashMats = new Matrix4x4[Max];
        static readonly Quaternion lie = Quaternion.Euler(90f, 0f, 0f);

        public static void Draw()
        {
            if (Count == 0) return;
            if (!mesh)
            {
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Capsule); mesh = tmp.GetComponent<MeshFilter>().sharedMesh; Prim.Kill(tmp);
                bodyM = new Material(Prim.Lit) { color = new Color(0.30f, 0.16f, 0.12f), enableInstancing = true };
                bodyM.SetFloat("_Smoothness", 0.2f);
                flashM = new Material(Prim.Lit) { color = Color.white, enableInstancing = true };
                flashM.EnableKeyword("_EMISSION"); flashM.SetColor("_EmissionColor", Color.white * 2f);
            }
            int nb = 0, nf = 0; float r = Radius;
            var scale = new Vector3(r * 1.5f, r * 1.1f, r * 1.0f); // a low, long body (capsule lying along its run)
            for (int i = 0; i < Count; i++)
            {
                var v = Vel[i]; v.y = 0f;
                var rot = (v.sqrMagnitude > 0.04f ? Quaternion.LookRotation(v) : Quaternion.identity) * lie;
                var p = Pos[i]; p.y = r * 0.8f + Mathf.Abs(Mathf.Sin(Phase[i])) * 0.12f; // a scuttle bob
                var m = Matrix4x4.TRS(p, rot, scale);
                if (Flash[i] > 0f) flashMats[nf++] = m; else mats[nb++] = m;
            }
            var shadows = K("fight_swarm_shadows", 1f) > 0f ? ShadowCastingMode.On : ShadowCastingMode.Off;
            Batch(bodyM, mats, nb, shadows); Batch(flashM, flashMats, nf, shadows);
        }

        static void Batch(Material m, Matrix4x4[] arr, int n, ShadowCastingMode sh)
        {
            var rp = new RenderParams(m) { shadowCastingMode = sh, receiveShadows = true, worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f) };
            for (int s = 0; s < n; s += 1023) Graphics.RenderMeshInstanced(rp, mesh, 0, arr, Mathf.Min(1023, n - s), s);
        }
    }

    // Ticks and draws the swarm once a frame. The Fight Gym adds one to its root; in the game Swarm.SpawnArc calls Ensure()
    // (raid 1's pack, a Caller's call), which makes one if none is live. Only one ever ticks. The scene swap destroys it.
    public class SwarmRunner : MonoBehaviour
    {
        static SwarmRunner I;
        public static void Ensure() { if (!I) new GameObject("SwarmRunner").AddComponent<SwarmRunner>(); }
        void Awake() { if (!I) I = this; }
        void OnDestroy() { if (I == this) { I = null; Swarm.Clear(); } }
        void Update() { if (!I) I = this; if (I != this) return; Swarm.Tick(Time.deltaTime); Swarm.Draw(); }
    }
}
