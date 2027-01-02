using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE ROLLER IS A BALL (ROLLER-FEEL-1, the director 2 Jan 2027, after he played the fight). Row roller.ball: 1 = this, 0 = the movement before it, to the digit.
    //   it drives itself   every roller keeps a real speed: it starts slow, gets faster, turns in a curve and runs down to a stop. Its turning (Roller.Turn) comes from the way it truly went: it never slides
    //   its eye            is a fixed place on the ball and rolls with it. Only when the ball stands still it turns itself so that the eye looks at somebody
    //   its attack         rolls in to roller.stop_m, stands, looks at its player for roller.aim_s (the time to shoot the eye), spins on the spot for roller.charge_s and aims on, and leaps to where he is THEN. The place is fixed in the instant it leaves the ground (roller.lock_at_leap 1, the director 3 Jan: "only the momeny it start the leap that we can dodge it"; 0 = fixed when it begins to spin, as on 2 Jan)
    //   after the leap     hit or miss it bounces off and runs its momentum down first; only then it hunts again
    //   a round stops it   body: it stands roller.stun_s, each round starts that again, nothing adds up. Eye: pushed roller.core_push_m along the shot and stunned roller.core_stun_s, and it does not turn meanwhile, so the eye stays where he aims (roller.eye_holds 1, 3 Jan; 0 = it rolls back); then it goes on from that same facing. Either one ends its aim or its charge (row roller.hit_breaks, the Coder's reading; 0 = it is only held up and goes on where it was)
    //   two never overlap  they meet as balls: pushed apart at once, and the speed they met with goes from one to the other
    // World state, per roller: whom it aims at, its locked place and its stun. How many attack at once, and the time between two aims, count for each player on his own.
    public sealed partial class SwarmMoves
    {
        public bool Ball => n.rollerBall > 0.5f;
        /// <summary>A place on the ground a roller will leap to: shown from the start of its spin to the landing. While it spins it goes with its player (lock_at_leap 1)</summary>
        public struct LockMark { public int Roller, Player; public Vector3 At; public float LeftS, WholeS, RadiusM; }
        public readonly List<LockMark> Marks = new List<LockMark>();
        const float G = 9.81f, Still = 0.12f, StunBrake = 12f, Least = 0.35f, FarM = 3f, WallKeeps = 0.45f, CrouchS = 0.16f;
        readonly Dictionary<int, int> attackers = new Dictionary<int, int>(); readonly Dictionary<int, float> nextAim = new Dictionary<int, float>(); float time; readonly Dictionary<int, Vector3> was = new Dictionary<int, Vector3>();

        // read-outs
        public Vector3 VelocityOf(int roller) => minds.TryGetValue(roller, out var m) ? m.V + Vector3.up * m.Vy : Vector3.zero;
        public int AimsAt(int roller) => minds.TryGetValue(roller, out var m) && (m.Act == RollerAct.Aims || m.Act == RollerAct.Charges || m.Act == RollerAct.Leaps) ? m.Prey : -1;
        public float StunOf(int roller) => minds.TryGetValue(roller, out var m) ? m.StunT : 0f;
        /// <summary>0..1 through its look, then 0..1 through its charge</summary>
        public float AimOf(int roller) => Ball && minds.TryGetValue(roller, out var m) ? m.Act == RollerAct.Aims ? 1f - Mathf.Clamp01(m.T / Mathf.Max(n.rollerAimS, 1e-3f)) : m.Act == RollerAct.Charges || m.Act == RollerAct.Leaps ? 1f : 0f : 0f;
        public float ChargeOf(int roller) => Ball && minds.TryGetValue(roller, out var m) && m.Act == RollerAct.Charges ? 1f - Mathf.Clamp01(m.T / Mathf.Max(n.rollerChargeS, 1e-3f)) : 0f;
        static bool Air(RollerAct a) => a == RollerAct.Leaps || a == RollerAct.Bounces || a == RollerAct.Jumps || a == RollerAct.Falls;
        static float Share(int id, int k) => Mathf.Repeat(Mathf.Sin(id * 12.9898f + k * 78.233f) * 43758.547f, 1f) * 2f - 1f; // -1..1, the same on every machine

        /// <summary>A round met it: the gun's owner calls this after the harm. from: where the shot came from. One in the wall or still under the snow is not moved by it</summary>
        public void Hit(Roller r, bool core, int player, Vector3 from)
        {
            if (!Ball || r == null || r.Under || r.State == RollerState.InWall || !minds.TryGetValue(r.Id, out var m)) return; var held = n.rollerHitBreaks < 0.5f && (m.Act == RollerAct.Aims || m.Act == RollerAct.Charges) ? m.Act : m.Act == RollerAct.Stunned ? m.Back : RollerAct.Rolls; Quit(m, r); m.HitBy = player; m.Back = held; bool air = Air(m.Act);
            m.StunT = Mathf.Max(m.StunT, core ? n.rollerCoreStunS : n.rollerStunS); // started again, never added; a body round does not shorten an eye's stun
            if (core && n.rollerEyeHolds > 0.5f) { m.Stiff = true; m.W = Vector3.zero; } if (core) { m.V = Flat.Dir(from, r.At) * Mathf.Sqrt(2f * StunBrake * n.rollerCorePushM); if (air) { m.Act = RollerAct.Bounces; m.Vy = Mathf.Max(0f, Mathf.Min(m.Vy, 1f)); } else m.Act = RollerAct.Stunned; Later(SwarmEventKind.PushedBack, r, player); }
            else { if (!air) m.Act = RollerAct.Stunned; Later(SwarmEventKind.Stopped, r, player); } // in the air nothing stops it: it stands when it has come down
        }

        // a round comes between two steps: it is told with the next one
        readonly List<SwarmEvent> later = new List<SwarmEvent>(); void Later(SwarmEventKind k, Roller r, int player) => later.Add(new SwarmEvent { Kind = k, Roller = r.Id, Player = player, At = r.At });
        void StepBalls(float dt, List<Roller> rollers, IReadOnlyList<Seen> players)
        {
            time += dt; Marks.Clear(); attackers.Clear(); was.Clear();
            foreach (var r in rollers) { var m = minds[r.Id]; was[r.Id] = r.At; if (!m.Made) { m.Made = true; r.Turn = Turned(Vector3.up, Flat.Yaw(r.Face.sqrMagnitude > 1e-4f ? r.Face : Vector3.forward)); } if (m.Act == RollerAct.Aims || m.Act == RollerAct.Charges || m.Act == RollerAct.Leaps) { attackers.TryGetValue(m.Prey, out int c); attackers[m.Prey] = c + 1; } }
            foreach (var r in rollers)
            {
                var m = minds[r.Id]; m.EyeTo = Vector3.zero;
                if (r.Under) { r.At.y = w.Ground(r.At, n.rollerOverM); m.Act = RollerAct.Rolls; m.V = Vector3.zero; continue; }
                if (r.FlungM > 0f) { Quit(m, r); m.Stiff = false; m.Act = RollerAct.Bounces; m.V = r.FlungWay * (r.FlungM * 1.15f); m.Vy = 3.2f; m.StunT = 0f; r.FlungM = 0f; }
                if (r.State == RollerState.InWall) { Quit(m, r); m.Stiff = false; Sit(dt, r, m); r.Busy = false; continue; }
                if (m.Act == RollerAct.Sits || m.Act == RollerAct.Jumps) { m.Act = RollerAct.Bounces; m.Vy = 0f; m.V = Flat.Turned(r.Look.sqrMagnitude > 1e-4f ? r.Look : r.Face, 60f * Share(r.Id, ++m.Turns)) * 1.2f; } // what held it is gone, or it is called off: it tumbles down
                DoBall(dt, r, m, rollers, players); r.Busy = m.Act != RollerAct.Rolls;
            }
            for (int i = Heaps.Count - 1; i >= 0; i--) StepHeap(dt, Heaps[i], rollers);
            Collide(rollers, players); foreach (var r in rollers) Spin(dt, r, minds[r.Id]);
        }

        void DoBall(float dt, Roller r, Mind m, List<Roller> all, IReadOnlyList<Seen> players)
        {
            switch (m.Act)
            {
                case RollerAct.Aims:
                {
                    bool there = r.Prey == m.Prey && Find(players, m.Prey, out var s) && Flat.Dist(r.Goal, s.At) < 1.2f; if (there) { m.To = r.Goal; Find(players, m.Prey, out s); m.Chest = s.TallM * 0.6f; } // it aims at where its player is seen, not through a wall
                    if (r.Prey != m.Prey || Flat.Dist(r.At, m.To) > n.rollerStopM + FarM) { Hunt(m, r); return; }
                    Brake(m, n.rollerBrake, dt); Coast(dt, r, m, 0.5f); r.Face = Flat.Toward(r.Face, Flat.Dir(r.At, m.To), 540f * dt); if (m.V.magnitude > Still) return; m.V = Vector3.zero;
                    m.EyeTo = (m.To + Vector3.up * m.Chest - Mid(r)).normalized; if (m.T == n.rollerAimS && Vector3.Angle(r.Turn * Vector3.forward, m.EyeTo) > 15f) return; // the time runs from when its eye is on him
                    if ((m.T -= dt) > 0f) return; if (w.Ahead(r.At, Flat.Dir(r.At, m.To), Mathf.Max(0.1f, Flat.Dist(r.At, m.To) - 0.3f), 0.6f, out _)) { Hunt(m, r); return; }
                    m.Act = RollerAct.Charges; m.T = n.rollerChargeS; m.To.y = w.Ground(m.To + Vector3.up * 0.3f, 0.3f); Say(SwarmEventKind.Locks, r, m.Prey); Shown(r, m, m.T + FlightS(r, m)); return;
                }
                case RollerAct.Charges:
                    // the one it looked at, by his id, where he is SEEN now. Out of its sight, or the squad sent it after another: the last place it had
                    if (n.rollerLockAtLeap > 0.5f && r.Prey == m.Prey && Find(players, m.Prey, out var he) && Flat.Dist(r.Goal, he.At) < 1.2f && Mathf.Abs(he.At.y - r.At.y) < n.rollerOverM) { m.To = he.At; m.To.y = w.Ground(m.To + Vector3.up * 0.3f, 0.3f); m.Chest = he.TallM * 0.6f; r.Face = Flat.Toward(r.Face, Flat.Dir(r.At, m.To), 540f * dt); }
                    Brake(m, StunBrake, dt); Coast(dt, r, m, 0.5f); m.T -= dt; if (m.T > 0f) { Shown(r, m, m.T + FlightS(r, m)); return; }
                    m.From = r.At; m.Whole = FlightS(r, m); { float d = Mathf.Min(Flat.Dist(r.At, m.To), n.rollerStopM + FarM); m.V = Flat.Dir(r.At, m.To) * (d / m.Whole); } m.Vy0 = (m.To.y - r.At.y) / m.Whole + G * m.Whole * 0.5f; m.T = 0f; m.Bit = false; m.Act = RollerAct.Leaps; Say(SwarmEventKind.Leap, r, m.Prey); Shown(r, m, m.Whole); return;
                case RollerAct.Leaps:
                {
                    float before = m.T; m.T += dt; var to = m.From + m.V * m.T; to.y = m.From.y + m.Vy0 * m.T - 0.5f * G * m.T * m.T; m.Vy = m.Vy0 - G * m.T; float d = m.V.magnitude * (m.T - before);
                    if (d > 1e-4f && w.Ahead(r.At, m.V.normalized, d + n.rollerRadiusM, 0.2f, out var b)) { m.V = Vector3.Reflect(m.V, b.Out) * WallKeeps; m.V.y = 0f; m.Act = RollerAct.Bounces; Say(SwarmEventKind.Bounced, r, -1, 4f); return; }
                    r.At = to; if (!m.Bit && Meets(r, players, n.rollerBiteM, p => r.At.y + n.rollerRadiusM > p.At.y - 0.3f && r.At.y < p.At.y + p.TallM, out var met)) { Bites(r, m, met); if (m.Act != RollerAct.Leaps) return; }
                    float g = w.Ground(r.At, 0.5f); if (r.At.y > g || m.Vy > 0f && m.T < m.Whole * 0.5f) { Shown(r, m, Mathf.Max(0f, m.Whole - m.T)); return; }
                    r.At.y = g; Say(SwarmEventKind.Landed, r); if (!m.Bit && Meets(r, players, n.rollerHitM, p => p.At.y < r.At.y + 1f && p.At.y + p.TallM > r.At.y, out met)) { Bites(r, m, met); if (m.Act != RollerAct.Leaps) return; }
                    m.Act = RollerAct.Bounces; m.V = Flat.Turned(m.V, 28f * Share(r.Id, ++m.Turns)) * (m.V.magnitude * n.rollerBounceShare); m.Vy = Mathf.Max(1.5f, -m.Vy * n.rollerBounceUp); return;
                }
                case RollerAct.Falls: m.Act = RollerAct.Bounces; m.V = Vector3.zero; m.Vy = 0f; goto case RollerAct.Bounces;
                case RollerAct.Bounces:
                {
                    m.Vy -= G * dt; Push(r, m, dt, 0.3f); r.At.y += m.Vy * dt; float g = w.Ground(new Vector3(r.At.x, Mathf.Max(r.At.y, was[r.Id].y), r.At.z), 0.3f); if (r.At.y > g || m.Vy > 0f) return; r.At.y = g; float hard = -m.Vy;
                    if (hard * n.rollerBounceUp > 1f) { m.Vy = hard * n.rollerBounceUp; m.V *= 0.85f; Say(SwarmEventKind.Bounced, r, -1, hard); return; }
                    m.Vy = 0f; m.Act = m.StunT > 0f ? RollerAct.Stunned : RollerAct.RunsOut; return;
                }
                case RollerAct.RunsOut: Brake(m, n.rollerRunDown, dt, 2f); Coast(dt, r, m, 0.5f); if (m.V.sqrMagnitude < Still * Still) Hunt(m, r); return;
                case RollerAct.Stunned: m.StunT -= dt; Brake(m, StunBrake, dt, 0f); Coast(dt, r, m, 0.5f); if (m.Back == RollerAct.Charges) Shown(r, m, m.StunT + m.T + FlightS(r, m)); if (m.StunT <= 0f) { m.StunT = 0f; m.Stiff = false; if (m.Back == RollerAct.Rolls) Hunt(m, r); else { m.Act = m.Back; m.Back = RollerAct.Rolls; } } return;
                case RollerAct.Rolls: if (Attack(dt, r, m, players)) return; break;
                case RollerAct.WindsUp: case RollerAct.Recovers: case RollerAct.Flung: Hunt(m, r); return; // the row was changed in the middle of the old movement
            }
            Do(dt, r, m, all, players); // its way: round things, stuck, eating, metal, piles: as before, on the ball's own speed
        }

        // near enough: it stands and looks at him, when it is its turn; until then it rolls round him
        bool Attack(float dt, Roller r, Mind m, IReadOnlyList<Seen> players)
        {
            if (r.State != RollerState.Free || r.Prey < 0 || !Find(players, r.Prey, out var s) || Flat.Dist(r.Goal, s.At) > 1.2f) return false; // where it goes is not where he is: a point of its way, or the place he was last seen
            float flat = Flat.Dist(r.At, r.Goal), v = m.V.magnitude, far = n.rollerStopM + v * v / (1.3f * Mathf.Max(0.1f, n.rollerBrake)); if (flat > far + 1.5f || Mathf.Abs(r.Goal.y - r.At.y) > n.rollerOverM || w.Ahead(r.At, Flat.Dir(r.At, r.Goal), Mathf.Max(0.1f, flat - 0.3f), 0.6f, out _)) return false;
            attackers.TryGetValue(r.Prey, out int c); nextAim.TryGetValue(r.Prey, out float next);
            if (flat <= far && c < n.rollerLeapMost && time >= next) { attackers[r.Prey] = c + 1; nextAim[r.Prey] = time + n.rollerAimSpreadS; m.Act = RollerAct.Aims; m.T = n.rollerAimS; m.Prey = r.Prey; m.To = r.Goal; m.Chest = s.TallM * 0.6f; Say(SwarmEventKind.WindUp, r, r.Prey); return true; }
            if (flat > far) return false; if (m.Round == 0f) m.Round = (r.Id & 1) == 0 ? 1f : -1f; var inward = Flat.Dir(r.At, r.Goal); var way = new Vector3(inward.z, 0f, -inward.x) * m.Round + inward * Mathf.Clamp((flat - n.rollerStopM) / 1.5f, -1f, 1f); float had = m.Round;
            if (w.Ahead(r.At, way.normalized, 1.2f, n.rollerOverM, out _)) m.Round = -had; RollBall(dt, r, m, r.At + way.normalized * 4f, n.rollerMs * 0.85f); return true;
        }
        void Hunt(Mind m, Roller r) { m.Act = RollerAct.Rolls; Fresh(m, r); }
        float FlightS(Roller r, Mind m) => Mathf.Max(Least, Mathf.Min(Flat.Dist(r.At, m.To), n.rollerStopM + FarM) / Mathf.Max(1f, n.rollerLeapMs));
        void Shown(Roller r, Mind m, float left) => Marks.Add(new LockMark { Roller = r.Id, Player = m.Prey, At = m.To, LeftS = left, WholeS = Mathf.Max(left, n.rollerChargeS + FlightS(r, m)), RadiusM = n.rollerHitM });
        Vector3 Mid(Roller r) => r.At + Vector3.up * n.rollerRadiusM;

        static bool Meets(Roller r, IReadOnlyList<Seen> players, float m, System.Func<Seen, bool> level, out Seen met) { met = default; float best = m; bool any = false; foreach (var p in players) if (p.There && Flat.Dist(r.At, p.At) is var d && d < best && level(p)) { best = d; met = p; any = true; } return any; }
        // one leap hurts one player at most. A roll on the moment saves him and it flies on; else it bounces off him
        void Bites(Roller r, Mind m, in Seen p)
        {
            m.Bit = true; if (Core.Dodge.Covers(p.RolledS)) { Say(SwarmEventKind.Dodged, r, p.Player); return; } Say(SwarmEventKind.Bite, r, p.Player, n.rollerBite);
            var off = Flat.Dist(p.At, r.At) > 0.1f ? Flat.Dir(p.At, r.At) : -m.V.normalized; if (Vector3.Dot(off, m.V) > 0f) off = (off - m.V.normalized).normalized; off.y = 0f; m.V = Flat.Turned(off, 30f * Share(r.Id, ++m.Turns)) * (m.V.magnitude * n.rollerBounceShare); m.Vy = 2.2f; m.Act = RollerAct.Bounces;
        }

        // ---------------- its speed ----------------
        // slow at first, then faster; and the last of its speed goes slowly too. Turning is a push to the side: a curve
        static float Shape(float v, float top) => 0.35f + 0.65f * Mathf.Clamp01(v / Mathf.Max(0.1f, top));
        void Brake(Mind m, float by, float dt, float top = -1f) { float v = m.V.magnitude; if (v < 1e-4f) { m.V = Vector3.zero; return; } m.V *= Mathf.Max(0f, v - by * (top == 0f ? 1f : Shape(v, top < 0f ? n.rollerMs : top)) * dt) / v; }
        void Drive(Mind m, Vector3 want, float dt)
        {
            float v = m.V.magnitude; var along = v > 0.05f ? m.V / v : want.sqrMagnitude > 1e-6f ? want.normalized : Vector3.forward; var d = want - m.V; float a = Vector3.Dot(d, along); var side = d - along * a; float k = Shape(v, n.rollerMs) * dt;
            m.V += along * Mathf.Clamp(a, -n.rollerBrake * k, n.rollerAccel * k) + Vector3.ClampMagnitude(side, n.rollerTurn * dt); m.V.y = 0f;
        }
        // it goes where its speed takes it; what stands in the way throws it back. True: it was thrown back
        bool Push(Roller r, Mind m, float dt, float over)
        {
            float d = m.V.magnitude * dt; if (d < 1e-5f) return false; if (w.Ahead(r.At, m.V.normalized, d + n.rollerRadiusM, over, out var b)) { float v = m.V.magnitude; m.V = Vector3.Reflect(m.V, b.Out) * WallKeeps; m.V.y = 0f; if (v > 1.5f) Say(SwarmEventKind.Bounced, r, -1, v); return true; }
            r.At += m.V * dt; return false;
        }
        void Coast(float dt, Roller r, Mind m, float over) { Push(r, m, dt, over); Settle(r, dt); }
        void RollBall(float dt, Roller r, Mind m, Vector3 goal, float ms)
        {
            var want = Flat.Dir(r.At, goal); float left = Flat.Dist(r.At, goal); var dir = Steer(r.At, want, Mathf.Min(1.2f, left + 0.1f), n.rollerOverM, m, dt, w); m.SideT -= dt; if (Ease != null && dir != Vector3.zero) ms *= Ease(r.At, dir);
            Drive(m, dir * Mathf.Min(ms, Mathf.Sqrt(n.rollerBrake * left)), dt); Coast(dt, r, m, n.rollerOverM); if (m.V.sqrMagnitude > 0.04f) r.Face = Flat.Toward(r.Face, m.V.normalized, 540f * dt);
        }
        /// <summary>It has nowhere to go: what speed it has runs down</summary>
        void StandBall(float dt, Roller r, Mind m, Vector3 look) { Brake(m, n.rollerBrake, dt); Coast(dt, r, m, n.rollerOverM); if (m.V.sqrMagnitude > Still * Still) return; m.V = Vector3.zero; if (look.sqrMagnitude > 0.1f) m.EyeTo = look.normalized; }

        static Quaternion Turned(Vector3 axis, float deg) { float h = deg * 0.5f * Mathf.Deg2Rad, k = Mathf.Sin(h); return new Quaternion(axis.x * k, axis.y * k, axis.z * k, Mathf.Cos(h)); } // plain sums: the tests run without Unity
        // the ball turns as it truly went. In the air it keeps its turning; in the charge it spins on the spot, faster and faster; standing it turns its eye
        void Spin(float dt, Roller r, Mind m)
        {
            if (dt <= 0f) return; if (m.Stiff) { m.W = Vector3.zero; return; } /* a round in its eye: it is pushed as it stands */ var v = (r.At - was[r.Id]) / dt; v.y = 0f; float ball = Mathf.Max(0.05f, n.rollerRadiusM);
            if (m.Act == RollerAct.Charges) { float k = ChargeOf(r.Id); m.W = Vector3.Cross(Vector3.up, Flat.Dir(r.At, m.To)) * Mathf.Lerp(3f, 38f, k * k); }
            else if (m.Act == RollerAct.Jumps) { if (m.T < CrouchS) m.W = Vector3.Cross(Vector3.up, Flat.Dir(r.At, r.Goal)) * (18f * m.T / CrouchS); }
            else if (m.Act == RollerAct.Sits) m.W = Vector3.Cross(Vector3.up, v) / ball * ((r.Layer & 1) == 0 ? 1f : -1f); // balls that touch turn against each other
            else if (!Air(m.Act)) m.W = v.magnitude > 1e-3f ? Vector3.Cross(Vector3.up, v) / ball : Vector3.zero;
            float deg = m.W.magnitude * Mathf.Rad2Deg * dt; if (deg > 1e-3f) r.Turn = Turned(m.W.normalized, deg) * r.Turn;
            if (m.EyeTo != Vector3.zero) { var eye = r.Turn * Vector3.forward; float off = Vector3.Angle(eye, m.EyeTo); if (off > 0.05f) { var about = Vector3.Cross(eye, m.EyeTo); if (about.sqrMagnitude < 1e-8f) about = Mathf.Abs(eye.y) < 0.9f ? Vector3.up : Vector3.right; r.Turn = Turned(about.normalized, Mathf.Min(off, (m.Act == RollerAct.Aims ? 420f : 150f) * dt)) * r.Turn; } }
            r.Turn = Quaternion.Normalize(r.Turn);
        }

        // ---------------- in the shield: it is seen to crouch, jump off the ground and land in its place ----------------
        void Sit(float dt, Roller r, Mind m)
        {
            m.V = Vector3.zero; m.Vy = 0f; m.StunT = 0f; if (m.Act != RollerAct.Jumps && (m.Act != RollerAct.Sits || (r.At - r.Goal).sqrMagnitude > 0.36f)) { m.Act = RollerAct.Jumps; m.T = 0f; m.From = r.At; m.Whole = Mathf.Clamp(Vector3.Distance(r.At, r.Goal) / 7f + 0.25f, 0.4f, 0.9f); Say(SwarmEventKind.Jumps, r); }
            if (m.Act == RollerAct.Jumps)
            {
                m.T += dt; if (m.T < CrouchS) return; float k = Mathf.Clamp01((m.T - CrouchS) / m.Whole), up = 0.45f + 0.3f * Mathf.Max(0f, r.Goal.y - m.From.y); r.At = Vector3.Lerp(m.From, r.Goal, k) + Vector3.up * (4f * k * (1f - k) * up + Mathf.Max(0f, r.Goal.y - m.From.y) * (Mathf.Sin(k * Mathf.PI * 0.5f) - k));
                if (k < 1f) return; r.At = r.Goal; m.Act = RollerAct.Sits; Say(SwarmEventKind.Seated, r); return;
            }
            r.At = r.Goal; m.EyeTo = r.Look.sqrMagnitude > 0.1f ? r.Look.normalized : Vector3.zero; r.Face = r.Look.sqrMagnitude > 0.1f ? r.Look : r.Face;
        }

        // ---------------- balls meet ----------------
        // those on a face, in a pile or in the shield stand fast; those in their jump into it pass
        static float Yields(Roller r, Mind m) => r.State == RollerState.InWall || m.Act == RollerAct.InPile || m.Act == RollerAct.Climbs || m.Act == RollerAct.Over ? 0f : m.Act == RollerAct.Aims || m.Act == RollerAct.Charges ? 0.3f : 1f;
        void Collide(List<Roller> rollers, IReadOnlyList<Seen> players)
        {
            float d0 = n.rollerRadiusM * 2f;
            for (int turn = 0; turn < 6; turn++)
            {
                bool any = false;
                for (int i = 0; i < rollers.Count; i++)
                {
                    var a = rollers[i]; var ma = minds[a.Id]; if (a.Under || ma.Act == RollerAct.Jumps) continue; float ya = Yields(a, ma);
                    for (int j = i + 1; j < rollers.Count; j++)
                    {
                        var b = rollers[j]; var v = b.At - a.At; if (Mathf.Abs(v.x) >= d0 || Mathf.Abs(v.z) >= d0 || Mathf.Abs(v.y) >= d0) continue; var mb = minds[b.Id]; if (b.Under || mb.Act == RollerAct.Jumps) continue; float yb = Yields(b, mb); if (ya + yb <= 0f) continue;
                        float d = v.magnitude; if (d >= d0 - 1e-4f) continue; any = true; bool air = Air(ma.Act) || Air(mb.Act); var nrm = d > 1e-3f ? v / d : Flat.Turned(Vector3.forward, a.Id * 67f); float gap = d0 - d;
                        if (!air || Mathf.Abs(nrm.y) < 0.5f) { float flat = Flat.Dist(a.At, b.At); nrm = flat > 1e-3f ? Flat.Dir(a.At, b.At) : Flat.Turned(Vector3.forward, a.Id * 67f); gap = Mathf.Sqrt(Mathf.Max(0f, d0 * d0 - v.y * v.y)) - flat; } // on the ground they part along it
                        gap += 2e-4f; float all = ya + yb; Move(a, ma, -nrm * (gap * ya / all)); Move(b, mb, nrm * (gap * yb / all)); if (turn > 0) continue; ma.Crowd = mb.Crowd = 0.6f;
                        var va = ma.V + Vector3.up * (Air(ma.Act) ? ma.Vy : 0f); var vb = mb.V + Vector3.up * (Air(mb.Act) ? mb.Vy : 0f); float meet = Vector3.Dot(va - vb, nrm); if (meet <= 0.05f) continue; var hit = nrm * (meet * 1.5f / all); Take(a, ma, -hit * ya); Take(b, mb, hit * yb); // half of it comes back
                        if (meet > 1.2f) Say(SwarmEventKind.Clash, a, -1, meet);
                    }
                    if (ya <= 0f || Air(ma.Act)) continue;
                    foreach (var p in players) { if (!p.There || Mathf.Abs(p.At.y - a.At.y) > 1f) continue; float d = Flat.Dist(a.At, p.At), keep = n.rollerRadiusM + 0.3f; if (d >= keep) continue; var off = d > 1e-3f ? Flat.Dir(p.At, a.At) : a.Face; Move(a, ma, off * (keep - d)); float into = -Vector3.Dot(ma.V, off); if (into > 0f) ma.V += off * (into * 1.4f); } // nor does it roll through him
                }
                if (!any) return;
            }
        }
        void Move(Roller r, Mind m, Vector3 by)
        {
            if (by.sqrMagnitude < 1e-10f) return; if (!Air(m.Act)) by.y = 0f; var flat = new Vector3(by.x, 0f, by.z); float d = flat.magnitude; if (d > 0.002f && w.Ahead(r.At, flat / d, d + n.rollerRadiusM * 0.9f, 0.3f, out _)) by.x = by.z = 0f; r.At += by; if (m.Act == RollerAct.Leaps) m.From += by;
        }
        void Take(Roller r, Mind m, Vector3 v)
        {
            if (m.Act == RollerAct.Leaps) { m.Act = RollerAct.Bounces; m.Vy += v.y; } else if (Air(m.Act)) m.Vy += v.y; v.y = 0f; m.V += v; // one it met in the air throws it out of its leap
            if (m.Act == RollerAct.Rolls && v.magnitude > 1.2f) m.Act = RollerAct.RunsOut; // knocked away: that speed runs down first
        }
    }
}
