using UnityEngine;
using UnityEngine.Rendering;

namespace GrandEngine
{
    // Swarmlings as PLAIN DATA (swarm spike, Sat 5 Dec): no GameObject, collider or MonoBehaviour per Swarmling. One SwarmRunner
    // ticks every Swarmling in flat arrays, a uniform grid finds neighbours, the gun hits them with a ray (Fight.Shoot), and they
    // are drawn with GPU instancing. Host sim, co-op ready: every behaviour below is per-agent data + timers, nothing per client.
    //
    // Behaviour (Systems "Swarmling behaviour + swarm master v02", the director's ★ mix; all knobs swarm_* / master_*):
    //   A  flow + spacing: separation, a weave (±deg, own phase), ±speed spread, look-ahead obstacle flow round solid buildings
    //      (stuck too long = climb over, slow), starling alignment to the 7 nearest (the pack turns as one) and the flinch wave
    //      (shoot one and its neighbours flinch outward in a ripple).
    //   D  the lunge: tell (stops, glows, hiss) -> leap at where you WERE when the tell began -> recover. Sidestep the tell to dodge.
    //   B  flank/surround: a share of each pack runs to a slot 70-160° off the direct line, then collapses in.
    //   Fish split (raid 2+ / Gym): sprint into them and they part round you, then close behind.
    //   Bee bite mark (raid 2+ / Gym): a bite marks that player; nearby Swarmlings drop their flank slot and come straight at them.
    //   Master (SwarmMaster.cs, FIGHT GYM ONLY for now): a brood member near its master obeys its orders.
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
        // behaviour state (plain data)
        public const byte Run = 0, Tell = 1, Leap = 2, Recover = 3, Under = 4;
        public static readonly byte[] St = new byte[Max];
        public static readonly float[] StT = new float[Max], LungeCd = new float[Max];
        public static readonly Vector3[] LungeAim = new Vector3[Max], LungeDir = new Vector3[Max];
        public static readonly bool[] LungeBit = new bool[Max];
        public static readonly float[] Seed = new float[Max], SpeedK = new float[Max];      // weave phase, speed spread
        public static readonly float[] FlinchT = new float[Max]; public static readonly Vector3[] FlinchO = new Vector3[Max];
        public static readonly float[] SlotDeg = new float[Max], SlotBase = new float[Max], Roll = new float[Max]; // B: slot angle, base yaw, share roll
        public static readonly bool[] SlotDone = new bool[Max];
        public static readonly float[] StuckT = new float[Max], ClimbT = new float[Max]; public static readonly sbyte[] Side = new sbyte[Max];
        public static readonly short[] Brood = new short[Max];                               // master index, -1 = loose
        public static readonly bool[] Guard = new bool[Max], Flee = new bool[Max];
        public static readonly float[] GuardK = new float[Max];                              // place on the guard ring, deg off the side facing you

        public static int Kills, Hits, Left, Lunges, LungeHits, Fled, FleeShot;
        public static float TickMs; // the last sim tick's cost (ms), for the meter
        public static readonly float[] MarkT = new float[4]; // bee bite mark, per player id

        static float K(string k, float d) => Knobs.Get(k, d);
        public static float Speed => K("fight_swarm_speed", 7f);
        public static float MaxHp => K("fight_swarm_hp", 1f);
        public static float Radius => K("fight_swarm_radius_m", 0.4f);
        public static float GuardH => K("master_guard_h_m", 1.8f); // a guard rears up into a living wall this tall

        public static void Clear() { Count = 0; Kills = Hits = Left = Lunges = LungeHits = Fled = FleeShot = 0; System.Array.Clear(MarkT, 0, MarkT.Length); SwarmMaster.Clear(); }

        // the raid is over: every raid Swarmling still alive heads out (Fight.EndRaid)
        public static void RaidOver()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Raid[i] && !Leaving[i]) { Leaving[i] = true; n++; }
            if (n > 0) Telemetry.Log("swarm_leave", "n", n, "why", "raid_end");
        }

        // n Swarmlings on an arc of radius r around 'centre', facing direction 'fwd' (spread = the arc's half angle)
        public static void SpawnArc(int n, Vector3 centre, Vector3 fwd, float r, float spreadDeg = 50f, bool raid = true, int brood = -1)
        {
            fwd.y = 0f; if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
            float baseYaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
            float spdVar = K("swarm_speed_var", 0.15f), fMin = K("swarm_flank_min_deg", 70f), fMax = K("swarm_flank_max_deg", 160f);
            for (int i = 0; i < n && Count < Max; i++)
            {
                float a = (baseYaw + Random.Range(-spreadDeg, spreadDeg)) * Mathf.Deg2Rad, rr = r + Random.Range(-4f, 8f);
                int k = Count++;
                Pos[k] = centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * rr; Pos[k].y = 0f;
                Init(k, raid, brood, spdVar, fMin, fMax);
                SlotBase[k] = a * Mathf.Rad2Deg; // the direct line: from the target out to where it came from
            }
            SwarmRunner.Ensure(); // the game has no Gym runner: this is what makes a raid's swarm move
            Telemetry.Log("swarm_spawn", "n", n, "alive", Count, "brood", brood);
        }

        // n Swarmlings in a blob round 'at' (a master's brood)
        public static void SpawnBlob(int n, Vector3 at, float r, Vector3 target, bool raid, int brood)
        {
            float spdVar = K("swarm_speed_var", 0.15f), fMin = K("swarm_flank_min_deg", 70f), fMax = K("swarm_flank_max_deg", 160f);
            var o = at - target; float baseYaw = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg;
            for (int i = 0; i < n && Count < Max; i++)
            {
                var c = Random.insideUnitCircle * r;
                int k = Count++;
                Pos[k] = at + new Vector3(c.x, 0f, c.y); Pos[k].y = 0f;
                Init(k, raid, brood, spdVar, fMin, fMax);
                SlotBase[k] = baseYaw;
            }
            SwarmRunner.Ensure();
            Telemetry.Log("swarm_spawn", "n", n, "alive", Count, "brood", brood);
        }

        static void Init(int k, bool raid, int brood, float spdVar, float fMin, float fMax)
        {
            Vel[k] = Vector3.zero; Hp[k] = MaxHp; AtkT[k] = Random.Range(0f, 1f); Flash[k] = 0f; Phase[k] = Random.value * 10f;
            Age[k] = 0f; Raid[k] = raid; Leaving[k] = false;
            St[k] = Run; StT[k] = 0f; LungeCd[k] = Random.Range(0f, 2f); LungeBit[k] = false;
            Seed[k] = Random.value * 6.2832f; SpeedK[k] = 1f + Random.Range(-spdVar, spdVar);
            FlinchT[k] = 0f; SlotDeg[k] = Random.Range(fMin, fMax) * (Random.value < 0.5f ? -1f : 1f); Roll[k] = Random.value; SlotDone[k] = false;
            StuckT[k] = ClimbT[k] = 0f; Side[k] = (sbyte)(Random.value < 0.5f ? -1 : 1);
            Brood[k] = (short)brood; Guard[k] = false; Flee[k] = false; GuardK[k] = 0f;
        }

        static void RemoveAt(int i)
        {
            int l = --Count;
            Pos[i] = Pos[l]; Vel[i] = Vel[l]; Hp[i] = Hp[l]; AtkT[i] = AtkT[l]; Flash[i] = Flash[l]; Phase[i] = Phase[l];
            Age[i] = Age[l]; Raid[i] = Raid[l]; Leaving[i] = Leaving[l];
            St[i] = St[l]; StT[i] = StT[l]; LungeCd[i] = LungeCd[l]; LungeAim[i] = LungeAim[l]; LungeDir[i] = LungeDir[l]; LungeBit[i] = LungeBit[l];
            Seed[i] = Seed[l]; SpeedK[i] = SpeedK[l]; FlinchT[i] = FlinchT[l]; FlinchO[i] = FlinchO[l];
            SlotDeg[i] = SlotDeg[l]; SlotBase[i] = SlotBase[l]; Roll[i] = Roll[l]; SlotDone[i] = SlotDone[l];
            StuckT[i] = StuckT[l]; ClimbT[i] = ClimbT[l]; Side[i] = Side[l];
            Brood[i] = Brood[l]; Guard[i] = Guard[l]; Flee[i] = Flee[l]; GuardK[i] = GuardK[l];
        }

        public static bool Hittable(int i) => i >= 0 && i < Count && St[i] != Under;
        // a guard of a living master that is holding the ring (reared up, a living wall)
        public static bool Guarding(int i) => Guard[i] && St[i] == Run && SwarmMaster.Defending(Brood[i]);

        // ---------------- the gun ----------------
        // The nearest Swarmling (or master: index Max + m) a shot from 'from' along 'dir' (normalised) hits within 'range'; -1 = none.
        public static int Ray(Vector3 from, Vector3 dir, float range, out float dist)
        {
            dist = range; int best = -1;
            float r = Radius, r2 = r * r, gh = GuardH; bool block = Knobs.Get("master_guard_block", 1f) > 0f; // guards block bullets
            float gr = Knobs.Get("master_guard_hit_r_m", 0.7f); // a guard's hit radius (a Swarmling's body)
            for (int i = 0; i < Count; i++)
            {
                if (St[i] == Under) continue;
                if (Guarding(i) && block)
                {
                    if (RayCapsule(from, dir, Pos[i], gh, gr, out float tg) && tg < dist) { dist = tg; best = i; }
                    continue;
                }
                var c = Pos[i]; c.y = r;
                var oc = c - from;
                float t = Vector3.Dot(oc, dir);
                if (t < 0f || t > dist + r) continue;
                float d2 = oc.sqrMagnitude - t * t;
                if (d2 > r2) continue;
                float th = t - Mathf.Sqrt(r2 - d2);
                if (th < dist) { dist = Mathf.Max(0f, th); best = i; }
            }
            int m = SwarmMaster.Ray(from, dir, dist, out float md);
            if (m >= 0) { dist = md; best = Max + m; }
            return best;
        }

        // a ray against an upright capsule standing on 'b' (height h, radius r); t = the entry distance
        public static bool RayCapsule(Vector3 from, Vector3 dir, Vector3 b, float h, float r, out float t)
        {
            t = 0f;
            // the vertical cylinder, in XZ
            float ox = from.x - b.x, oz = from.z - b.z, dx = dir.x, dz = dir.z;
            float a = dx * dx + dz * dz, bb = ox * dx + oz * dz, c = ox * ox + oz * oz - r * r;
            if (a > 1e-6f)
            {
                float disc = bb * bb - a * c;
                if (disc >= 0f)
                {
                    float tt = (-bb - Mathf.Sqrt(disc)) / a; if (tt < 0f && c < 0f) tt = 0f;
                    if (tt >= 0f) { float y = from.y + dir.y * tt - b.y; if (y >= 0f && y <= h) { t = tt; return true; } }
                }
            }
            // the top cap (a sphere)
            var top = b + Vector3.up * h; var oc = top - from; float tc = Vector3.Dot(oc, dir);
            if (tc < 0f) return false;
            float d2 = oc.sqrMagnitude - tc * tc; if (d2 > r * r) return false;
            t = Mathf.Max(0f, tc - Mathf.Sqrt(r * r - d2)); return true;
        }

        public static void Hit(int i, float dmg, Vector3 dir)
        {
            if (i >= Max) { SwarmMaster.Hit(i - Max, dmg, dir); return; }
            if (!Hittable(i)) return;
            Hits++;
            Hp[i] -= dmg; Flash[i] = 0.08f;
            dir.y = 0f; if (St[i] != Leap) Vel[i] += dir.normalized * 3f; // a small shove
            FlinchWave(Pos[i]);
            if (Hp[i] <= 0f)
            {
                Kills++; if (Flee[i]) FleeShot++; // a fleeing Swarmling you shoot is a kill
                Tracer.Spark(Pos[i] + Vector3.up * 0.3f, Vector3.up); RemoveAt(i);
            }
        }

        // starlings: shoot one and its neighbours flinch outward, in a ripple (the farther, the later)
        static void FlinchWave(Vector3 at)
        {
            float fm = K("swarm_flinch_m", 2.4f), fs = K("swarm_flinch_s", 0.35f), lag = K("swarm_flinch_lag_s", 0.08f), fm2 = fm * fm;
            if (fm <= 0f || fs <= 0f) return;
            for (int j = 0; j < Count; j++)
            {
                var o = Pos[j] - at; o.y = 0f; float o2 = o.sqrMagnitude;
                if (o2 > fm2 || o2 < 0.01f || St[j] == Leap || St[j] == Under) continue;
                FlinchT[j] = fs + Mathf.Sqrt(o2) * lag; FlinchO[j] = at;
            }
        }

        // ---------------- the sim ----------------
        const float Cell = 1.5f; const int GridN = 256; // 384 m square (a swarm can start 150 m out) around the target, hashed into GridN x GridN cells
        static readonly int[] head = new int[GridN * GridN], next = new int[Max];
        static Vector3 gridO;
        static readonly int[] nnI = new int[16]; static readonly float[] nnD = new float[16];
        static float hissAt;

        static bool Solid(Vector3 q) { var b = Grid.At(Grid.ToTile(q)); return b != null && !b.wrecked && Gleaner.Solid(b); }

        // A: look ahead along 'dir' and slide round solid buildings; keeps to one side (wall following). false = boxed in.
        static bool Avoid(int i, Vector3 p, ref Vector3 dir, float look)
        {
            float near = Mathf.Min(1.1f, look);
            if (!Solid(p + dir * near) && !Solid(p + dir * look)) return true;
            for (int k = 1; k <= 5; k++)
                for (int s = 0; s < 2; s++)
                {
                    int sd = s == 0 ? Side[i] : -Side[i];
                    var d2 = Quaternion.Euler(0f, 30f * k * sd, 0f) * dir;
                    if (Solid(p + d2 * near) || Solid(p + d2 * look * 0.6f)) continue;
                    if (s == 1) Side[i] = (sbyte)-Side[i];
                    dir = d2; return true;
                }
            return false;
        }

        // M1-05 push 2: true (with where to go) when this Swarf's nearest heat is not the Master: a running machine within m, or with
        // neither in reach the Engine face. False: the Master is the nearest heat, so the old chase runs.
        public static bool SeekHeat(Vector3 p, float d, float m, bool masterLit, Vector3 home, out Vector3 at)
        {
            bool master = masterLit && d <= m;
            if (HeatSeek.Nearest(p, master ? d : m, out at)) { var dm = at - p; dm.y = 0f; if (!master || dm.magnitude < d) return true; }
            if (master) return false;
            var o = p - home; o.y = 0f;
            at = home + (o.sqrMagnitude > 0.01f ? o.normalized : Vector3.forward) * (EngineCore.Half + 1.5f);
            return true;
        }

        public static void Tick(float dt)
        {
            if (dt <= 0f) { TickMs = 0f; return; }
            if (Count == 0 && !SwarmMaster.Any) { TickMs = 0f; return; }
            var t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var en = Gleaner.Target(Vector3.zero); // the co-op hook: the one place an enemy picks its player
            bool playerOk = en && !en.Dead;
            int pid = en ? Mathf.Clamp(en.id, 0, MarkT.Length - 1) : 0;
            Vector3 tp = playerOk ? en.transform.position : (Count > 0 ? Pos[0] : Vector3.zero); tp.y = 0f;
            Vector3 pv = Fight.PlayerVel; pv.y = 0f; float pvs = pv.magnitude; Vector3 pvn = pvs > 0.1f ? pv / pvs : Vector3.zero;
            for (int k = 0; k < MarkT.Length; k++) if (MarkT[k] > 0f) MarkT[k] -= dt;

            SwarmMaster.Tick(dt, tp, playerOk, pv, en);

            float speed = Speed, r = Radius, reach = K("fight_swarm_reach_m", 1.1f) + r;
            float sepM = K("swarm_sep_m", 1.4f), sep2 = sepM * sepM, sepW = K("swarm_sep_w", 1.5f);
            float hit = K("fight_swarm_hit", 3f), gap = Mathf.Max(0.1f, K("fight_swarm_hit_gap_s", 0.8f));
            float steer = 1f - Mathf.Exp(-6f * dt);
            float leaveS = K("fight_swarm_leave_s", 150f), goneM = K("fight_swarm_gone_m", 75f);
            float weaveDeg = K("swarm_weave_deg", 20f), weaveHz = K("swarm_weave_hz", 0.5f), look = K("swarm_avoid_m", 4f);
            int nn = Mathf.Clamp(Knobs.GetI("swarm_nn", 7), 0, 16); float alignW = Mathf.Clamp01(K("swarm_align_w", 0.5f));
            float flinchS = K("swarm_flinch_s", 0.35f), flinchPush = K("swarm_flinch_push", 5f);
            float climbAfter = K("swarm_climb_after_s", 2f), climbS = K("swarm_climb_s", 1.5f), climbMult = K("swarm_climb_mult", 0.5f);
            float lungeM = K("swarm_lunge_m", 4f), tellS = K("swarm_lunge_tell_s", 0.35f), lungeSpd = K("swarm_lunge_speed", 13f);
            float lungeCd = K("swarm_lunge_cd_s", 2.5f), recS = K("swarm_lunge_recover_s", 0.8f), lungeBite = K("swarm_lunge_bite", 1f);
            int lungeMax = Knobs.GetI("swarm_lunge_max", 4);
            float flankShare = K("swarm_flank_share", 0.4f), flankR = K("swarm_flank_r_m", 9f), collapseM = K("swarm_collapse_m", 6f);
            int raidNo = Fight.Raids;
            bool splitRaid = raidNo >= Knobs.GetI("swarm_split_from_raid", 2), markRaid = raidNo >= Knobs.GetI("swarm_mark_from_raid", 2);
            float splitSpd = K("swarm_split_speed", 5.6f), splitR = K("swarm_split_r_m", 5f), splitPush = K("swarm_split_push", 9f);
            float markS = K("swarm_mark_s", 3f), markM = K("swarm_mark_m", 14f);
            bool sprinting = playerOk && pvs > splitSpd, marked = MarkT[pid] > 0f;
            float fleeSpd = K("swarm_flee_speed", 8f), fleeGone = K("swarm_flee_gone_m", 45f);
            float frenzySpd = K("swarm_frenzy_speed", 1.3f), frenzyCd = K("swarm_frenzy_lunge_cd_s", 0.8f);
            float guardM = K("master_guard_m", 3.5f), reformS = K("master_burst_reform_s", 1.5f); bool guardBite = K("master_guard_bite", 0f) > 0f;
            Vector3 home = EngineCore.I ? EngineCore.I.transform.position : Vector3.zero; home.y = 0f;
            // M1-05 push 2 (one page v03 §6): raid Swarf go for the nearest heat within swarf_seek_m (a lit Master or a running machine),
            // else flow to the Engine face. 0 = the old rule (every Swarf chases the Master).
            float seekM = K("swarf_seek_m", 20f); bool masterLit = playerOk && !DarkRead.IsDark(en.id);

            // bucket everyone into the grid
            gridO = tp - new Vector3(GridN * Cell * 0.5f, 0f, GridN * Cell * 0.5f);
            System.Array.Clear(head, 0, head.Length);
            int lunging = 0;
            for (int i = 0; i < Count; i++)
            {
                if (St[i] == Tell || St[i] == Leap) lunging++;
                if (St[i] == Under) { next[i] = 0; continue; }
                int c = CellOf(Pos[i]);
                next[i] = head[c]; head[c] = i + 1; // 1-based so 0 = empty
            }

            for (int i = 0; i < Count; i++)
            {
                Age[i] += dt;
                if (St[i] == Under) // burrowed (master order): travelling underground, comes up at Pos when the timer ends
                {
                    if ((StT[i] -= dt) <= 0f) { St[i] = Run; Vel[i] = Vector3.zero; LungeCd[i] = 0.3f; Sfx.Chip(); }
                    continue;
                }
                var p = Pos[i];
                if (Raid[i] && !Leaving[i] && leaveS > 0f && Age[i] > leaveS) { Leaving[i] = true; Telemetry.Log("swarm_leave", "n", 1, "why", "age"); }
                var to = tp - p; to.y = 0f; float d = to.magnitude;
                int m = Brood[i];
                bool linked = SwarmMaster.Linked(m, p), frenzy = SwarmMaster.Frenzy(m);
                bool guard = Guard[i] && SwarmMaster.Defending(m);
                if (Guard[i] && !guard) Guard[i] = false;
                float spd = speed * SpeedK[i];
                if (frenzy) spd *= frenzySpd;
                if (linked) spd *= SwarmMaster.SpeedMult(m, p);

                Vector3 dir; float mag = spd; bool canBite = playerOk, canLunge = playerOk, avoid = true;
                if (Leaving[i] || Flee[i])
                {
                    // the leave rule runs from the engine; a fleeing brood runs from you
                    var o0 = Leaving[i] ? p - home : p - tp; o0.y = 0f; float od0 = o0.magnitude;
                    dir = od0 > 0.01f ? o0 / od0 : Vector3.forward;
                    if (Flee[i]) mag = fleeSpd;
                    canBite = canLunge = false; d = float.MaxValue;
                }
                else if (guard && St[i] == Run)
                {
                    // Defend me: a living shield. Hold a place on the ring round the master (bunched toward you).
                    var g = SwarmMaster.GuardSpot(m, GuardK[i], guardM) - p; g.y = 0f; float gd = g.magnitude;
                    dir = gd > 0.01f ? g / gd : Vector3.zero; mag = Mathf.Min(spd * 1.2f, gd * 4f);
                    canBite = guardBite; canLunge = false; avoid = gd > 1.5f; // master_guard_bite 0: guards don't bite while guarding
                }
                else if (Raid[i] && seekM > 0f && SeekHeat(p, d, seekM, masterLit, home, out var heat))
                {
                    var tg = heat - p; tg.y = 0f; float gd = tg.magnitude;
                    dir = gd > 0.01f ? tg / gd : Vector3.zero;
                    if (gd < 1.5f) mag = 0f; // at the heat: it gathers there
                    canBite = canLunge = false; d = float.MaxValue;
                }
                else
                {
                    var goal = tp; bool onSlot = false;
                    // B: flank slot (the master's Surround uses its own share; Rush drops the slots)
                    float share = linked ? SwarmMaster.FlankShare(m, flankShare) : flankShare;
                    if (!SlotDone[i] && Roll[i] < share)
                    {
                        if ((markRaid || !Raid[i]) && marked && d < markM) SlotDone[i] = true; // bees: the bite mark pulls them straight in
                        else
                        {
                            float a = (SlotBase[i] + SlotDeg[i]) * Mathf.Deg2Rad;
                            var slot = tp + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * flankR;
                            var ts = slot - p; ts.y = 0f;
                            if (ts.sqrMagnitude < 4f || d < collapseM || Age[i] > 20f) SlotDone[i] = true;
                            else { goal = slot; onSlot = true; }
                        }
                    }
                    var tg = goal - p; tg.y = 0f; float gd = tg.magnitude;
                    dir = gd > 0.01f ? tg / gd : Vector3.zero;
                    if (d < reach * 0.8f) mag = 0f; // at the player: stop and bite
                    // A: the weave (fades out close in, so the bite lands)
                    float wk = Mathf.Clamp01((d - 3f) / 6f);
                    if (wk > 0f && weaveDeg > 0f) dir = Quaternion.Euler(0f, weaveDeg * wk * Mathf.Sin(Age[i] * weaveHz * 6.2832f + Seed[i]), 0f) * dir;
                    // A: starlings. Align with the 7 nearest (topological, not metric), so the pack turns as one.
                    // (a flanker running to its slot doesn't align, or the stream drags it back onto the direct line)
                    if (nn > 0 && alignW > 0f && St[i] == Run && !onSlot)
                    {
                        var al = Align(i, p, nn);
                        float aw = alignW * Mathf.Clamp01((d - 2f) / 6f);
                        if (al.sqrMagnitude > 0.01f && aw > 0f) { var nd = dir * (1f - aw) + al.normalized * aw; if (nd.sqrMagnitude > 0.01f) dir = nd.normalized; }
                    }
                }

                // A: obstacle flow (or climb over when boxed in too long)
                if (ClimbT[i] > 0f) { ClimbT[i] -= dt; mag *= climbMult; }
                else if (avoid && dir.sqrMagnitude > 0.01f && mag > 0.1f)
                {
                    if (!Avoid(i, p, ref dir, Mathf.Min(look, Mathf.Max(1.2f, d))))
                    {
                        StuckT[i] += dt; mag *= 0.3f;
                        if (StuckT[i] > climbAfter) { ClimbT[i] = climbS; StuckT[i] = 0f; }
                    }
                    else StuckT[i] = Mathf.Max(0f, StuckT[i] - dt);
                }
                Vector3 want = dir * mag;
                if (ClimbT[i] <= 0f && Solid(p)) { var c0 = Grid.ToWorld(Grid.ToTile(p)); var po = p - c0; po.y = 0f; want += (po.sqrMagnitude > 1e-4f ? po.normalized : Vector3.forward) * spd; } // pushed out of a wall

                // D: the lunge. tell -> leap -> recover
                bool leap = false;
                switch (St[i])
                {
                    case Tell:
                        want *= 0.15f;
                        if ((StT[i] -= dt) <= 0f)
                        {
                            var ld = LungeAim[i] - p; ld.y = 0f; float ll = ld.magnitude;
                            LungeDir[i] = ll > 0.01f ? ld / ll : (dir.sqrMagnitude > 0.01f ? dir : Vector3.forward);
                            St[i] = Leap; StT[i] = Mathf.Min(0.6f, (ll + 1.5f) / Mathf.Max(1f, lungeSpd)); LungeBit[i] = false;
                        }
                        canBite = false; break;
                    case Leap:
                        leap = true; want = LungeDir[i] * lungeSpd;
                        if (!LungeBit[i] && playerOk && d < reach)
                        {
                            LungeBit[i] = true; LungeHits++; en.Hurt(hit * lungeBite); AtkT[i] = gap; Mark(pid, markRaid || !Raid[i], markS);
                            var fwd = en.transform.forward; fwd.y = 0f;
                            Telemetry.Log("swarm_lunge_bite", "from_deg", Mathf.RoundToInt(Vector3.SignedAngle(fwd, -to, Vector3.up)), "frenzy", frenzy);
                        }
                        if ((StT[i] -= dt) <= 0f) { St[i] = Recover; StT[i] = guard ? reformS : recS; } // a burst guard reforms after master_burst_reform_s
                        canBite = false; break;
                    case Recover:
                        want *= 0.3f; canBite = false;
                        if ((StT[i] -= dt) <= 0f) { St[i] = Run; LungeCd[i] = (frenzy ? frenzyCd : lungeCd) * Random.Range(0.8f, 1.3f); }
                        break;
                    default:
                        LungeCd[i] -= dt;
                        if (canLunge && !guard && LungeCd[i] <= 0f && d > reach + 0.3f && d < lungeM && lunging < lungeMax)
                            StartLunge(i, tp, tellS);
                        if (St[i] == Tell) lunging++;
                        break;
                }
                if (guard && St[i] != Run) { canBite = false; } // a guard bursting out bites only with the lunge itself

                // starlings: the flinch wave (outward from the hit, after a ripple delay)
                if (FlinchT[i] > 0f)
                {
                    FlinchT[i] -= dt;
                    if (!leap && FlinchT[i] <= flinchS) { var fo = p - FlinchO[i]; fo.y = 0f; if (fo.sqrMagnitude > 1e-4f) want += fo.normalized * flinchPush * (FlinchT[i] / Mathf.Max(0.01f, flinchS)); }
                }

                // fish: sprint into them and they part round you, then close behind (raid 2+ / Gym; the master's Split order too)
                bool splitOrder = linked && SwarmMaster.Splitting(m);
                if (!leap && !guard && (splitOrder || (sprinting && (splitRaid || !Raid[i]))) && pvn.sqrMagnitude > 0.5f)
                {
                    float sr = splitOrder ? K("master_split_r_m", 7f) : splitR;
                    var rel = p - tp; rel.y = 0f; float along = Vector3.Dot(rel, pvn);
                    if (along > -1f && along < sr * 2f)
                    {
                        var lat = rel - pvn * along; float ld = lat.magnitude;
                        if (ld < sr) { var ln = ld > 0.05f ? lat / ld : Vector3.Cross(Vector3.up, pvn) * Side[i]; want += ln * splitPush * (1f - ld / sr); if (St[i] == Run && LungeCd[i] < 0.5f) LungeCd[i] = 0.5f; }
                    }
                }

                // A: separation from neighbours in the 3x3 cells around
                if (!leap)
                {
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
                                push += o / od * (sepM - od) / sepM;
                            }
                        }
                    }
                    want += push * speed * sepW;
                    Vel[i] = Vector3.Lerp(Vel[i], want, steer);
                }
                else Vel[i] = want;
                p += Vel[i] * dt; p.y = 0f;
                Pos[i] = p;
                if (Flash[i] > 0f) Flash[i] -= dt;
                Phase[i] += dt * (4f + Vel[i].magnitude * 2f);
                // the bite
                if ((AtkT[i] -= dt) <= 0f && canBite && d < reach) { AtkT[i] = gap; en.Hurt(hit); Mark(pid, markRaid || !Raid[i], markS); }
            }
            // leavers and fleers out of sight are gone (not kills); after the loop so the grid's indices stay good
            for (int i = Count - 1; i >= 0; i--)
            {
                if (Leaving[i]) { var o = Pos[i] - home; o.y = 0f; if (o.sqrMagnitude > goneM * goneM) { RemoveAt(i); Left++; } }
                else if (Flee[i]) { var o = Pos[i] - tp; o.y = 0f; if (o.sqrMagnitude > fleeGone * fleeGone) { RemoveAt(i); Fled++; } }
            }
            TickMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        static void Mark(int pid, bool on, float s) { if (on && s > 0f) MarkT[pid] = s; }

        // D: start a lunge: it locks onto where you are NOW, so moving during the tell makes it miss
        public static void StartLunge(int i, Vector3 tp, float tellS)
        {
            St[i] = Tell; StT[i] = tellS; LungeAim[i] = tp; Lunges++;
            if (Time.time - hissAt > 0.12f) { hissAt = Time.time; Sfx.Squeal(false); } // placeholder hiss (Sound's cue later)
        }

        // the average heading of the nn nearest neighbours (5x5 cells), zero if none
        static Vector3 Align(int i, Vector3 p, int nn)
        {
            int n = 0;
            int cx = Mathf.Clamp((int)((p.x - gridO.x) / Cell), 0, GridN - 1), cz = Mathf.Clamp((int)((p.z - gridO.z) / Cell), 0, GridN - 1);
            for (int z = cz - 2; z <= cz + 2; z++)
            {
                if (z < 0 || z >= GridN) continue;
                for (int x = cx - 2; x <= cx + 2; x++)
                {
                    if (x < 0 || x >= GridN) continue;
                    for (int j = head[z * GridN + x] - 1; j >= 0; j = next[j] - 1)
                    {
                        if (j == i || Guard[j] || Flee[j] || Leaving[j]) continue;
                        var o = Pos[j] - p; o.y = 0f; float o2 = o.sqrMagnitude;
                        if (n < nn) { nnI[n] = j; nnD[n] = o2; n++; }
                        else
                        {
                            int w = 0; for (int q = 1; q < n; q++) if (nnD[q] > nnD[w]) w = q;
                            if (o2 < nnD[w]) { nnI[w] = j; nnD[w] = o2; }
                        }
                    }
                }
            }
            Vector3 s = Vector3.zero;
            for (int q = 0; q < n; q++) { var v = Vel[nnI[q]]; v.y = 0f; float vm = v.magnitude; if (vm > 0.2f) s += v / vm; }
            return s;
        }

        static int CellOf(Vector3 p)
        {
            int x = Mathf.Clamp((int)((p.x - gridO.x) / Cell), 0, GridN - 1), z = Mathf.Clamp((int)((p.z - gridO.z) / Cell), 0, GridN - 1);
            return z * GridN + x;
        }

        // ---------------- drawing ----------------
        static Mesh mesh; static Material bodyM, flashM, tellM, frenzyM, dirtM;
        static readonly Matrix4x4[] mats = new Matrix4x4[Max], flashMats = new Matrix4x4[Max], tellMats = new Matrix4x4[Max], frenzyMats = new Matrix4x4[Max], dirtMats = new Matrix4x4[Max];
        static readonly Quaternion lie = Quaternion.Euler(90f, 0f, 0f);
        public static Mesh Capsule { get { Make(); return mesh; } }
        public static Material Body { get { Make(); return bodyM; } } // for the test
        // statics survive leaving Play when domain reload is off: start every Play session with a fresh draw cache
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetDrawCache() { mesh = null; bodyM = flashM = tellM = frenzyM = dirtM = null; SwarmMaster.ResetDrawCache(); }

        static void Make()
        {
            if (mesh && bodyM && flashM && tellM && frenzyM && dirtM) return; // a Material made in an earlier Play session is destroyed (PC1 QA 12-06): make them again
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Capsule); mesh = tmp.GetComponent<MeshFilter>().sharedMesh; Prim.Kill(tmp);
            bodyM = new Material(Prim.Lit) { color = new Color(0.30f, 0.16f, 0.12f), enableInstancing = true };
            bodyM.SetFloat("_Smoothness", 0.2f);
            flashM = Glow(Color.white, 2f);
            tellM = Glow(new Color(1f, 0.55f, 0.1f), 2.5f);   // placeholder lunge glow (Art's cue later)
            frenzyM = Glow(new Color(0.9f, 0.08f, 0.05f), 1.2f); // placeholder frenzy red
            dirtM = new Material(Prim.Lit) { color = new Color(0.22f, 0.16f, 0.10f), enableInstancing = true };
        }
        public static Material Glow(Color c, float k)
        {
            var m = new Material(Prim.Lit) { color = c, enableInstancing = true };
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * k); return m;
        }

        public static void Draw()
        {
            SwarmMaster.Draw();
            if (Count == 0) return;
            Make();
            int nb = 0, nf = 0, nt = 0, nr = 0, nd = 0; float r = Radius, gh = GuardH, gw = 2f * K("master_guard_hit_r_m", 0.7f), burT = K("master_burrow_tell_s", 1f);
            var scale = new Vector3(r * 1.5f, r * 1.1f, r * 1.0f); // a low, long body (capsule lying along its run)
            for (int i = 0; i < Count; i++)
            {
                if (St[i] == Under)
                {
                    if (StT[i] <= burT) // the dirt tell where it will come up
                    {
                        float k = 1f - StT[i] / Mathf.Max(0.01f, burT);
                        dirtMats[nd++] = Matrix4x4.TRS(Pos[i] + Vector3.up * 0.05f, Quaternion.identity, new Vector3(1.2f, 0.12f + 0.25f * k, 1.2f));
                    }
                    continue;
                }
                var v = Vel[i]; v.y = 0f;
                Matrix4x4 m;
                if (Guarding(i)) // reared up: a living wall
                    m = Matrix4x4.TRS(Pos[i] + Vector3.up * gh * 0.5f, Quaternion.identity, new Vector3(gw, gh * 0.5f, gw));
                else
                {
                    var rot = (v.sqrMagnitude > 0.04f ? Quaternion.LookRotation(v) : Quaternion.identity) * lie;
                    var p = Pos[i]; p.y = r * 0.8f + Mathf.Abs(Mathf.Sin(Phase[i])) * 0.12f; // a scuttle bob
                    if (St[i] == Leap) p.y += 0.35f;
                    if (ClimbT[i] > 0f && Solid(Pos[i])) p.y += 1.2f; // climbing over a wall
                    m = Matrix4x4.TRS(p, rot, St[i] == Tell ? scale * 1.25f : scale);
                }
                if (Flash[i] > 0f) flashMats[nf++] = m;
                else if (St[i] == Tell) tellMats[nt++] = m;
                else if (SwarmMaster.Frenzy(Brood[i])) frenzyMats[nr++] = m;
                else mats[nb++] = m;
            }
            var shadows = K("fight_swarm_shadows", 1f) > 0f ? ShadowCastingMode.On : ShadowCastingMode.Off;
            Batch(bodyM, mats, nb, shadows); Batch(flashM, flashMats, nf, shadows); Batch(tellM, tellMats, nt, shadows);
            Batch(frenzyM, frenzyMats, nr, shadows); Batch(dirtM, dirtMats, nd, ShadowCastingMode.Off);
        }

        public static void Batch(Material m, Matrix4x4[] arr, int n, ShadowCastingMode sh)
        {
            if (n <= 0) return;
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
