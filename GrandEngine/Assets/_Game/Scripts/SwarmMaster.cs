using UnityEngine;
using UnityEngine.Rendering;

namespace GrandEngine
{
    // The swarm master (Systems v02 §3, the director's yes; "swarm master" is a working name, the GM names it). FIGHT GYM ONLY for now:
    // where it sits in the progression (first sighting, roamers, the side boss raid, master_debut_tier) is PARKED, and live raids
    // stay 40 loose Swarmlings. Plain host-sim data (co-op ready): position, hp, order, timers. Orders are brood state every
    // Swarmling reads (Swarm.cs), nothing per client.
    //   Leads from the back: keeps master_keep_m from you, drifting round; links its brood within master_link_m. Unlinked = instinct.
    //   Orders (each with a master_tell_s crest glow + a call): Surround <-> Rush every master_order_s; Rush on your reload;
    //   Split when you sprint at it; Burrow every master_burrow_s; Defend me when it is hit.
    //   Defend me = a LIVING SHIELD (Lead's proposal, director confirmed): guards rear up in a full ring, bunched toward you
    //   (master_guard_bunch on your half, the far half thin), and block bullets (flank to the thin side, or spray a hole); come within master_burst_m and every guard lunges at once, then they reform;
    //   guards don't bite while guarding (master_guard_bite); it lasts master_guard_s_min-max, then master_guard_cd_s before the next.
    //   The ring turns toward you at only master_guard_turn_dps, so a fast flank reaches the open side. Knob names: Systems v02 §3.5.
    //   Death: a master_frenzy_s frenzy (faster, quicker lunges, red), then the brood flees; a fleer you shoot is a kill.
    public static class SwarmMaster
    {
        public const int MM = 8;
        public const int Surround = 0, Rush = 1, Defend = 2, Split = 3, Burrow = 4;
        public static readonly string[] Names = { "Surround", "Rush", "Defend me", "Split", "Burrow" };
        public static readonly bool[] Used = new bool[MM], Alive = new bool[MM];
        public static readonly Vector3[] P = new Vector3[MM];
        public static readonly float[] Hp = new float[MM], Yaw = new float[MM], OrderT = new float[MM], TellT = new float[MM], CycleT = new float[MM],
            BurrowT = new float[MM], DefendCd = new float[MM], BurstCd = new float[MM], SplitCd = new float[MM], FrenzyT = new float[MM],
            Angle = new float[MM], RingYaw = new float[MM], Drift = new float[MM], FirstOrderAt = new float[MM], HurtT = new float[MM];
        public static readonly int[] Order = new int[MM], Pending = new int[MM];
        static readonly string[] Trig = new string[MM];
        public static int Kills, Orders, Bursts;
        static bool prevReload;

        static float K(string k, float d) => Knobs.Get(k, d);
        public static float H => K("master_h_m", 2.5f);
        public static float R => K("master_radius_m", 0.8f);

        public static bool Any { get { for (int m = 0; m < MM; m++) if (Used[m]) return true; return false; } }
        public static void Clear() { for (int m = 0; m < MM; m++) Used[m] = Alive[m] = false; Kills = Orders = Bursts = 0; }

        static bool Ok(int m) => m >= 0 && m < MM && Used[m];
        public static bool Linked(int m, Vector3 p) { if (!Ok(m) || !Alive[m]) return false; var o = p - P[m]; o.y = 0f; float l = K("master_link_m", 30f); return o.sqrMagnitude < l * l; }
        public static bool Frenzy(int m) => Ok(m) && !Alive[m] && FrenzyT[m] > 0f;
        public static bool Defending(int m) => Ok(m) && Alive[m] && Order[m] == Defend;
        public static bool Splitting(int m) => Ok(m) && Alive[m] && Order[m] == Split;
        public static float FlankShare(int m, float loose) => !Ok(m) || !Alive[m] ? loose : Order[m] == Surround ? K("master_surround_share", 0.5f) : 0f;
        public static float SpeedMult(int m, Vector3 p)
        {
            float k = Order[m] == Rush ? K("master_rush_mult", 1.15f) : 1f;
            var o = p - P[m]; o.y = 0f; float pm = K("swarm_push_m", 10f);
            if (o.sqrMagnitude < pm * pm) k *= K("swarm_push_mult", 1.1f); // locusts: the back pushes the front
            return k;
        }
        // a guard's place on the ring: 'deg' off RingYaw (0 = toward you), which turns slowly toward you
        public static Vector3 GuardSpot(int m, float deg, float r)
        {
            return P[m] + Quaternion.Euler(0f, RingYaw[m] + deg, 0f) * Vector3.forward * r;
        }

        // a master + its brood (Fight Gym)
        public static int Spawn(Vector3 at, int brood, Vector3 target)
        {
            int m = -1; for (int q = 0; q < MM; q++) if (!Used[q]) { m = q; break; }
            if (m < 0) return -1;
            at.y = 0f; target.y = 0f;
            Used[m] = Alive[m] = true; P[m] = at; Hp[m] = K("master_hp", 40f);
            var o = at - target; Angle[m] = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg; Yaw[m] = Angle[m] + 180f;
            Drift[m] = Random.value < 0.5f ? -1f : 1f;
            Order[m] = Surround; Pending[m] = -1; TellT[m] = OrderT[m] = 0f; CycleT[m] = K("master_order_s", 5f); BurrowT[m] = K("master_burrow_s", 12f);
            DefendCd[m] = BurstCd[m] = SplitCd[m] = FrenzyT[m] = HurtT[m] = 0f; FirstOrderAt[m] = -1f;
            var toT = (target - at).normalized;
            Swarm.SpawnBlob(brood, at + toT * 6f, 5f, target, false, m);
            Telemetry.Log("master_spawn", "brood", brood, "dist", Mathf.RoundToInt(o.magnitude));
            return m;
        }

        static void Queue(int m, int o, string trig)
        {
            if (Pending[m] == Defend) return;            // Defend me outranks everything
            if (Pending[m] >= 0 && o != Defend) return;  // one order at a time
            if (o == Order[m] && o != Burrow) return;
            Pending[m] = o; Trig[m] = trig; TellT[m] = K("master_tell_s", 0.6f);
            Sfx.Squeal(true); // placeholder order call (Sound's cue later)
        }
        public static void Force(int o) { for (int m = 0; m < MM; m++) if (Used[m] && Alive[m]) { Pending[m] = -1; Queue(m, o, "gym"); } }

        public static void Tick(float dt, Vector3 tp, bool playerOk, Vector3 pv, Engineer en)
        {
            bool rl = Fight.Reloading, reloadEdge = rl && !prevReload; prevReload = rl; // co-op hook: each player's reload Cmd
            if (!Any) return;
            float pvs = pv.magnitude; Vector3 pvn = pvs > 0.1f ? pv / pvs : Vector3.zero;
            for (int m = 0; m < MM; m++)
            {
                if (!Used[m]) continue;
                if (!Alive[m])
                {
                    if (FrenzyT[m] > 0f && (FrenzyT[m] -= dt) <= 0f)
                    {
                        int n = 0;
                        for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m && !Swarm.Leaving[i]) { Swarm.Flee[i] = true; Swarm.Guard[i] = false; n++; }
                        Telemetry.Log("swarm_flee", "count", n);
                        Used[m] = n > 0; // the slot stays while its brood is still fleeing (they read Frenzy/Flee off it)
                    }
                    else if (FrenzyT[m] <= 0f) { bool any = false; for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m) { any = true; break; } if (!any) Used[m] = false; }
                    continue;
                }
                var to = tp - P[m]; to.y = 0f; float d = to.magnitude;
                if (HurtT[m] > 0f) HurtT[m] -= dt;
                DefendCd[m] -= dt; BurstCd[m] -= dt; SplitCd[m] -= dt;

                // the reactive triggers
                if (playerOk && reloadEdge && d < K("master_rush_reload_m", 25f) && Order[m] != Defend) Queue(m, Rush, "reload");
                if (playerOk && SplitCd[m] <= 0f && pvs > K("swarm_split_speed", 5.6f) && d < K("master_split_m", 18f) && d > 0.1f
                    && Vector3.Dot(pvn, -to / d) > Mathf.Cos(35f * Mathf.Deg2Rad)) Queue(m, Split, "sprint");
                if ((CycleT[m] -= dt) <= 0f) { CycleT[m] = K("master_order_s", 5f); if (Order[m] == Surround) Queue(m, Rush, "cycle"); else if (Order[m] == Rush) Queue(m, Surround, "cycle"); }
                if (K("master_burrow_s", 12f) > 0f && (BurrowT[m] -= dt) <= 0f) { BurrowT[m] = K("master_burrow_s", 12f); if (Order[m] != Defend) Queue(m, Burrow, "cycle"); }
                if (Pending[m] >= 0 && (TellT[m] -= dt) <= 0f) Apply(m, tp, en);

                // the timed orders run out back to Surround
                if (Order[m] != Surround && (OrderT[m] -= dt) <= 0f)
                {
                    if (Order[m] == Defend) { for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m) Swarm.Guard[i] = false; DefendCd[m] = K("master_guard_cd_s", 8f); }
                    Order[m] = Surround; CycleT[m] = K("master_order_s", 5f);
                }
                if (Order[m] == Defend) { var td = tp - P[m]; td.y = 0f; if (td.sqrMagnitude > 0.01f) RingYaw[m] = Mathf.MoveTowardsAngle(RingYaw[m], Mathf.Atan2(td.x, td.z) * Mathf.Rad2Deg, K("master_guard_turn_dps", 25f) * dt); }
                // Defend me: come too close and the ring bursts out (every guard lunges at once), then reforms
                if (Order[m] == Defend && playerOk && BurstCd[m] <= 0f && d < K("master_burst_m", 10f))
                {
                    int n = 0; float tell = K("master_burst_tell_s", 0.35f);
                    for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m && Swarm.Guard[i] && Swarm.St[i] == Swarm.Run) { Swarm.StartLunge(i, tp, tell); n++; }
                    BurstCd[m] = tell + 0.6f + K("master_burst_reform_s", 1.5f); Bursts++; // the next burst only once they have reformed
                    Telemetry.Log("master_burst", "guards", n, "dist", Mathf.RoundToInt(d));
                }

                // leads from the back: hold keep_m from you, drifting round; backs off when hurt
                bool hurt = Order[m] == Defend;
                float keep = hurt ? K("master_hurt_keep_m", 27f) : K("master_keep_m", 22f), spd = hurt ? K("master_hurt_speed", 6f) : K("master_speed", 4.5f);
                Angle[m] += K("master_drift_dps", 6f) * Drift[m] * dt;
                float a = Angle[m] * Mathf.Deg2Rad;
                var goal = tp + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * keep;
                var mv = goal - P[m]; mv.y = 0f; float ml = mv.magnitude;
                if (ml > 0.05f) P[m] += mv / ml * Mathf.Min(spd * dt, ml);
                if (d > 0.1f) Yaw[m] = Mathf.MoveTowardsAngle(Yaw[m], Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 120f * dt); // the crest faces you
            }
        }

        static void Apply(int m, Vector3 tp, Engineer en)
        {
            int o = Pending[m]; Pending[m] = -1;
            if (FirstOrderAt[m] < 0f) FirstOrderAt[m] = Time.time;
            Orders++;
            Telemetry.Log("master_order", "type", Names[o], "trigger", Trig[m]);
            switch (o)
            {
                case Surround:
                {
                    Order[m] = Surround; CycleT[m] = K("master_order_s", 5f);
                    var bo = P[m] - tp; float baseYaw = Mathf.Atan2(bo.x, bo.z) * Mathf.Rad2Deg; // flank relative to the master's side
                    for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m && Linked(m, Swarm.Pos[i])) { Swarm.SlotDone[i] = false; Swarm.SlotBase[i] = baseYaw; Swarm.Age[i] = Mathf.Min(Swarm.Age[i], 5f); }
                    break;
                }
                case Rush: Order[m] = Rush; OrderT[m] = K("master_rush_s", 3f); CycleT[m] = K("master_order_s", 5f); break;
                case Split: Order[m] = Split; OrderT[m] = K("master_split_s", 2f); SplitCd[m] = OrderT[m] + 2f; break;
                case Defend: PickGuards(m, tp); Order[m] = Defend; OrderT[m] = Random.Range(K("master_guard_s_min", 4f), K("master_guard_s_max", 6f)); BurstCd[m] = 0.5f; break;
                case Burrow: DoBurrow(m, tp, en); break;
            }
        }

        static readonly System.Collections.Generic.List<int> tmp = new System.Collections.Generic.List<int>();
        static readonly System.Collections.Generic.List<(float a, int i)> pairs = new System.Collections.Generic.List<(float a, int i)>();

        // Defend me: a share of the linked brood plus everyone near it; placed on the arc in their current angular order (no crossing)
        static void PickGuards(int m, Vector3 tp)
        {
            // master_guard_share of the linked brood guards (the nearest to the master first); the rest keep following orders
            float share = K("master_guard_share", 0.33f);
            int linked = 0; tmp.Clear();
            for (int i = 0; i < Swarm.Count; i++)
                if (Swarm.Brood[i] == m && !Swarm.Flee[i] && Swarm.St[i] != Swarm.Under && Linked(m, Swarm.Pos[i])) linked++;
            int want = Mathf.CeilToInt(linked * share);
            while (tmp.Count < want)
            {
                int best = -1; float bd = float.MaxValue;
                for (int i = 0; i < Swarm.Count; i++)
                {
                    if (Swarm.Brood[i] != m || Swarm.Flee[i] || Swarm.St[i] == Swarm.Under || tmp.Contains(i) || !Linked(m, Swarm.Pos[i])) continue;
                    var o = Swarm.Pos[i] - P[m]; o.y = 0f; float d2 = o.sqrMagnitude; if (d2 < bd) { bd = d2; best = i; }
                }
                if (best < 0) break; tmp.Add(best);
            }
            var dir = tp - P[m]; dir.y = 0f;
            RingYaw[m] = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; // the ring starts square on to you
            // a full ring: master_guard_bunch of the guards on your half (bunched toward the shooter), the rest thin on the far half.
            // The ones already nearest your side take the near half; each half is filled in angular order, so nobody crosses.
            pairs.Clear();
            for (int q = 0; q < tmp.Count; q++) { var o = Swarm.Pos[tmp[q]] - P[m]; o.y = 0f; pairs.Add((Vector3.SignedAngle(dir, o, Vector3.up), tmp[q])); }
            int n = pairs.Count, nNear = Mathf.Clamp(Mathf.RoundToInt(n * Mathf.Clamp01(K("master_guard_bunch", 0.7f))), 0, n), nFar = n - nNear;
            pairs.Sort((x, y) => Mathf.Abs(x.a).CompareTo(Mathf.Abs(y.a)));
            near.Clear(); far.Clear();
            for (int q = 0; q < n; q++) (q < nNear ? near : far).Add(pairs[q]);
            near.Sort((x, y) => x.a.CompareTo(y.a));
            far.Sort((x, y) => Mathf.Repeat(x.a, 360f).CompareTo(Mathf.Repeat(y.a, 360f)));
            for (int q = 0; q < nNear; q++) SetGuard(near[q].i, -90f + 180f * (q + 0.5f) / nNear);
            for (int q = 0; q < nFar; q++) SetGuard(far[q].i, 90f + 180f * (q + 0.5f) / nFar);
            Telemetry.Log("master_guards", "n", n, "linked", linked);
        }

        static readonly System.Collections.Generic.List<(float a, int i)> near = new System.Collections.Generic.List<(float a, int i)>(), far = new System.Collections.Generic.List<(float a, int i)>();
        static void SetGuard(int i, float deg) { Swarm.Guard[i] = true; Swarm.GuardK[i] = deg; Swarm.Flee[i] = false; }

        // Burrow: the linked Swarmlings farthest from you dive and come up behind you (a dirt tell first)
        static void DoBurrow(int m, Vector3 tp, Engineer en)
        {
            int n = Knobs.GetI("master_burrow_n", 6);
            float mn = K("master_burrow_min_m", 10f), mx = K("master_burrow_max_m", 14f), t = K("master_burrow_travel_s", 1f) + K("master_burrow_tell_s", 1f);
            var back = en ? -en.transform.forward : Vector3.back; back.y = 0f; back = back.sqrMagnitude > 0.01f ? back.normalized : Vector3.back;
            int done = 0;
            for (; done < n; done++)
            {
                int best = -1; float bd = -1f;
                for (int i = 0; i < Swarm.Count; i++)
                {
                    if (Swarm.Brood[i] != m || Swarm.St[i] != Swarm.Run || Swarm.Guard[i] || Swarm.Flee[i] || !Linked(m, Swarm.Pos[i])) continue;
                    var o = Swarm.Pos[i] - tp; o.y = 0f; float d2 = o.sqrMagnitude; if (d2 > bd) { bd = d2; best = i; }
                }
                if (best < 0) break;
                var at = tp + Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f) * back * Random.Range(mn, mx);
                Swarm.Pos[best] = at; Swarm.Vel[best] = Vector3.zero; Swarm.St[best] = Swarm.Under; Swarm.StT[best] = t; Swarm.SlotDone[best] = true;
            }
            Telemetry.Log("master_burrow", "n", done);
        }

        // ---------------- the gun ----------------
        public static int Ray(Vector3 from, Vector3 dir, float maxDist, out float dist)
        {
            dist = maxDist; int best = -1;
            for (int m = 0; m < MM; m++)
            {
                if (!Used[m] || !Alive[m]) continue;
                if (Swarm.RayCapsule(from, dir, P[m], H, R, out float t) && t < dist) { dist = t; best = m; }
            }
            return best;
        }

        public static void Hit(int m, float dmg, Vector3 dir)
        {
            if (!Ok(m) || !Alive[m]) return;
            var fwd = Quaternion.Euler(0f, Yaw[m], 0f) * Vector3.forward; dir.y = 0f;
            bool front = dir.sqrMagnitude > 0.01f && Vector3.Dot(-dir.normalized, fwd) > Mathf.Cos(60f * Mathf.Deg2Rad); // the bony crest
            if (front) dmg *= K("master_front_mult", 0.5f);
            Hp[m] -= dmg; HurtT[m] = 0.08f;
            if (Hp[m] <= 0f) { Die(m, front); return; }
            if (DefendCd[m] <= 0f && Order[m] != Defend) Queue(m, Defend, "hit");
        }

        static void Die(int m, bool front)
        {
            Alive[m] = false; Pending[m] = -1; FrenzyT[m] = K("master_frenzy_s", 3f); Kills++;
            int guards = 0;
            for (int i = 0; i < Swarm.Count; i++)
                if (Swarm.Brood[i] == m)
                {
                    if (Swarm.Guard[i]) guards++;
                    Swarm.Guard[i] = false; Swarm.SlotDone[i] = true;
                    if (Swarm.St[i] == Swarm.Run) Swarm.LungeCd[i] = Mathf.Min(Swarm.LungeCd[i], Random.Range(0f, 0.4f)); // the spike
                }
            Sfx.Die(true); Tracer.Spark(P[m] + Vector3.up * 1.5f, Vector3.up);
            var en = Engineer.I; float d = en ? Vector3.Distance(en.transform.position, P[m]) : -1f;
            Telemetry.Log("master_killed", "t_since_order", FirstOrderAt[m] >= 0f ? Time.time - FirstOrderAt[m] : -1f, "dist", d, "guards", guards, "side", front ? "front" : "side");
        }

        public static string Status()
        {
            var sb = new System.Text.StringBuilder();
            for (int m = 0; m < MM; m++)
            {
                if (!Used[m]) continue;
                int brood = 0, linked = 0, guards = 0, fleeing = 0;
                for (int i = 0; i < Swarm.Count; i++) if (Swarm.Brood[i] == m) { brood++; if (Linked(m, Swarm.Pos[i])) linked++; if (Swarm.Guard[i]) guards++; if (Swarm.Flee[i]) fleeing++; }
                if (sb.Length > 0) sb.Append("\n");
                if (Alive[m])
                {
                    sb.Append($"master hp {Hp[m]:0}/{K("master_hp", 40f):0}  {Names[Order[m]]}");
                    if (Pending[m] >= 0) sb.Append($"  (tell: {Names[Pending[m]]})");
                    sb.Append($"  brood {linked}/{brood} linked");
                    if (guards > 0) sb.Append($", {guards} guards");
                }
                else sb.Append(FrenzyT[m] > 0f ? $"master DEAD: frenzy {FrenzyT[m]:0.0}s, brood {brood}" : $"master DEAD: {fleeing} fleeing");
            }
            if (sb.Length == 0) sb.Append("no master");
            sb.Append($"   (kills {Kills}, fled {Swarm.Fled}, shot fleeing {Swarm.FleeShot}, lunges {Swarm.Lunges}/{Swarm.LungeHits} hit)");
            return sb.ToString();
        }

        // ---------------- drawing (grey-box: a tall capsule, a bony front plate, a crest that glows on every order) ----------------
        static Mesh cube; static Material bodyM, plateM, crestM, crestHotM, hurtM;
        static readonly Matrix4x4[] one = new Matrix4x4[1];

        public static void ResetDrawCache() { cube = null; bodyM = plateM = crestM = crestHotM = hurtM = null; }

        public static void Draw()
        {
            if (!Any) return;
            if (!cube || !bodyM || !plateM || !crestM || !crestHotM || !hurtM) // remade if an earlier Play session destroyed them
            {
                var t = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = t.GetComponent<MeshFilter>().sharedMesh; Prim.Kill(t);
                bodyM = new Material(Prim.Lit) { color = new Color(0.22f, 0.10f, 0.20f) };
                plateM = new Material(Prim.Lit) { color = new Color(0.75f, 0.70f, 0.60f) };
                crestM = Swarm.Glow(new Color(0.6f, 0.2f, 0.9f), 0.6f);
                crestHotM = Swarm.Glow(new Color(0.9f, 0.5f, 1f), 4f);
                hurtM = Swarm.Glow(Color.white, 2f);
            }
            var caps = Swarm.Capsule; float h = H, r = R;
            for (int m = 0; m < MM; m++)
            {
                if (!Used[m] || !Alive[m]) continue;
                var rot = Quaternion.Euler(0f, Yaw[m], 0f);
                var p = P[m];
                One(HurtT[m] > 0f ? hurtM : bodyM, caps, Matrix4x4.TRS(p + Vector3.up * h * 0.5f, rot, new Vector3(r * 2f, h * 0.5f, r * 2f)));
                One(plateM, cube, Matrix4x4.TRS(p + Vector3.up * h * 0.55f + rot * Vector3.forward * r * 0.95f, rot, new Vector3(r * 2.1f, h * 0.6f, 0.25f)));
                bool hot = Pending[m] >= 0 ? Mathf.Repeat(Time.time * 8f, 1f) < 0.6f : Mathf.Repeat(Time.time * 0.7f, 1f) < 0.15f;
                One(hot ? crestHotM : crestM, cube, Matrix4x4.TRS(p + Vector3.up * (h + 0.35f) + rot * Vector3.forward * 0.2f, rot * Quaternion.Euler(-20f, 0f, 0f), new Vector3(0.25f, 1.0f, r * 2f)));
            }
        }
        static void One(Material mat, Mesh mesh, Matrix4x4 mx)
        {
            var rp = new RenderParams(mat) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true };
            Graphics.RenderMesh(rp, mesh, 0, mx);
        }
    }
}
