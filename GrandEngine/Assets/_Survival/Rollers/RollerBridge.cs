using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.Shepherd;
using GE.Survival.Swarm;
using UnityEngine;

[assembly: UnityEngine.Scripting.AlwaysLinkAssembly] // nothing names this assembly: it joins itself to the swarm
namespace GE.Survival.Rollers
{
    // ROLLER-1 (roller.on, OFF = the small machines as before): the tie between the swarm's list and Coder 3's roller.
    //   the list (SwarmRig, SwarmLife) says who lives, whom it hunts, where it is to go and which way the map leads
    //   SwarmMoves moves the roller there, leaps and eats; RollerBody draws it and takes the shots
    //   this writes the place back into the list, so the visit, the search, the sight, the sounds and the raids stay as they are
    // Co-op: the rollers are the world's, each with a number of its own that is never used twice; prey, leap and harm name the player.
    public sealed class RollerBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Join() { CoreWhole = null; SwarmRig.MakeRollers = Make; }
        static void Make(SwarmRig rig) { if (!rig.GetComponent<SwarmLife>()) return; var b = rig.gameObject.AddComponent<RollerBridge>(); b.Begin(rig); }

        /// <summary>A roller died with its core unbroken: who shot it, where, its number. THE PLACE for the lesser core fragment (the director 2 Jan: a 25 % chance); what it is comes from home</summary>
        public static event Action<int, Vector3, int> CoreWhole;

        sealed class One { public int Gen; public Roller R; public RollerBody Body; }
        readonly One[] ones = new One[SwarmRig.Max]; readonly Dictionary<int, int> slotOf = new Dictionary<int, int>(); readonly List<Roller> all = new List<Roller>(); readonly List<Seen> seen = new List<Seen>();
        readonly List<Transform> players = new List<Transform>(); readonly Dictionary<IBreakCell, int> eaters = new Dictionary<IBreakCell, int>(); readonly List<Collider> bodies = new List<Collider>(); readonly HashSet<Collider> bodySet = new HashSet<Collider>();
        SwarmRig rig; SwarmLife life; ShepherdNumbers n; EnemyKind kind; RollerWorld world; LandFeel land; WoodFireRig wood; MoveAct act; float lookT = -9f, gnawT; int made, dives = -1; bool viewHooked;
        public SwarmMoves Moves { get; private set; } public IReadOnlyList<Roller> Rollers => all; public WorldFeel Feel => world.Feel;
        // read-outs for a check
        public int Leaps, Hits, Dodged, Walled, Killed, CoreKills, PiecesEaten, RaidEats; public float StepMs { get; private set; }

        void Begin(SwarmRig r)
        {
            rig = r; life = GetComponent<SwarmLife>(); n = ShepherdNumbers.Now; kind = EnemyKind.From(TableReader.Get("enemies"), TableReader.Get("enemy_parts"), "roller"); var host = rig.Host;
            var feel = new WorldFeel((x, z) => host.Ground.SurfaceHeight(x, z), c => bodySet.Contains(c)) { BodyR = n.rollerRadiusM }; world = new RollerWorld(feel, (c, piece, harm) => { eaters.TryGetValue(c, out int k); eaters[c] = k + 1; return Eat(c, c.Bounds.center, harm); });
            land = new LandFeel(host, feel, n); Moves = new SwarmMoves(n, world) { Ease = land.RollerShare }; DodgeSign.Need();
            rig.Mover = Step; rig.Flung = (k, way, m) => { if (Of(k) is One o) { way.y = 0f; o.R.FlungWay = way.sqrMagnitude > 1e-4f ? way.normalized : -o.R.Face; o.R.FlungM = m; } };
            rig.Struck = (k, harm, at, weak) => { if (Of(k) is One o) Hurt(k, o, 0, weak ? "roller_core" : "roller_body", harm, at); }; rig.Died += Dies;
            Debug.Log($"ROLLER-1: on. The small machines rest; a roller has {kind.Health:0} health, its core {(kind.CoreShare > 0f ? $"{kind.Health * kind.CoreShare:0} of its own" : "no pool of its own yet (enemies.csv core_share 0)")}");
        }
        void OnDestroy() { if (rig) { rig.Died -= Dies; rig.Mover = null; rig.Flung = null; rig.Struck = null; } foreach (var o in ones) o?.Body.Gone(false); }

        One Of(int k) { var o = ones[k]; return o != null && rig.IsAlive(k) && o.Gen == rig.Gen[k] ? o : null; }
        float Tall(int player) { var c = players[player].GetComponentInChildren<CharacterController>(); return c ? c.height : 1.8f; } // his capsule: as tall when he crouches
        static Vector3 Level(Vector3 a) { a.y = 0f; return a; }

        void Look()
        {
            if (Time.time - lookT < 1f) return; lookT = Time.time; wood = life.Wood; bodies.Clear(); bodySet.Clear();
            foreach (var t in players) { if (!t) continue; t.GetComponentsInChildren(true, found); bodies.AddRange(found); } foreach (var c in bodies) bodySet.Add(c); if (wood && wood.Hold != null && wood.Hold.KeepOut) bodySet.Add(wood.Hold.KeepOut);
            if (!act && Players.Local is var me && me) act = me.GetComponent<MoveAct>();
            // a roller beside him does not push his view about. A whole answer of its own, as in the fight room (his body keep-out and held wood too), NOT a hand-on to the rule it found: the pack wraps whatever it finds here, and two that wrap each other never end
            var cam = rig.Host.Camera; if (cam && !viewHooked && cam.SeeThrough != null) { viewHooked = true; cam.SeeThrough = c => c && (c.gameObject.layer == FightBits.Layer || wood && wood.Hold != null && c == wood.Hold.KeepOut || c.GetComponent<GE.Survival.Hold.HoldPiece>() != null); }
        }
        readonly List<Collider> found = new List<Collider>();
        void LateUpdate() { if (!act) return; if (dives >= 0 && act.Dives > dives) Dodge.Rolled(Players.LocalId, Time.time); dives = act.Dives; } // his roll opens its safe window (the player of this PC)

        void Step(float dt)
        {
            if (dt <= 0f) return; var sw = System.Diagnostics.Stopwatch.StartNew(); float now = Time.time; players.Clear(); foreach (var t in SwarmLife.Players) if (t) players.Add(t); if (players.Count == 0) foreach (var p in Players.All) if (p) players.Add(p.transform); Look();
            seen.Clear(); for (int i = 0; i < players.Count; i++) seen.Add(new Seen { Player = i, At = players[i].position, There = !life.Lost, TallM = Tall(i), RolledS = Dodge.Since(i, now) });
            all.Clear(); eaters.Clear();
            for (int k = 0; k < SwarmRig.Max; k++)
            {
                var o = ones[k]; if (o != null && (k >= rig.Count || !rig.IsAlive(k) || o.Gen != rig.Gen[k])) { slotOf.Remove(o.R.Id); o.Body.Gone(false); ones[k] = o = null; }
                if (k >= rig.Count || !rig.IsAlive(k)) continue; if (o == null) ones[k] = o = Born(k);
                if (Level(o.R.At - rig.Pos[k]).sqrMagnitude > 0.01f) o.R.At = rig.Pos[k]; // somebody put it elsewhere
                Aim(k, o.R, dt); all.Add(o.R);
            }
            foreach (var r in all) r.ScatterS = Mathf.Max(0f, r.ScatterS - dt);
            Moves.Step(dt, all, seen);
            for (int k = 0; k < rig.Count; k++)
            {
                if (!(Of(k) is One o)) continue; var r = o.R; var was = rig.Pos[k]; var a = Moves.ActOf(r.Id);
                if (rig.BodyRule != null && (a == RollerAct.Rolls || a == RollerAct.Recovers)) { var to = rig.BodyRule(was, r.At); r.At.x = to.x; r.At.z = to.z; } // never inside the wreck's steel or a trunk
                rig.Vel[k] = (r.At - was) / dt; rig.Pos[k] = r.At; if (Level(r.Face).sqrMagnitude > 1e-4f) rig.SetYaw(k, Mathf.Atan2(r.Face.x, r.Face.z) * Mathf.Rad2Deg);
            }
            Told(); RaidersEat(dt); gnawT -= dt; foreach (var r in all) if (slotOf.TryGetValue(r.Id, out int k) && Of(k) is One o) o.Body.Pose(dt, Moves, n, bodies); StepMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        One Born(int k)
        {
            int id = ++made; var r = new Roller { Id = id, State = RollerState.Free, At = rig.Pos[k], Goal = rig.Pos[k], Face = Quaternion.Euler(0f, rig.Yaw(k), 0f) * Vector3.forward, Life = new EnemyLife(kind, id, 0) };
            rig.Hp[k] = r.Life.Health; slotOf[id] = k; return new One { Gen = rig.Gen[k], R = r, Body = new RollerBody(rig.transform, r, Shot) }; // under the swarm: its sight and the patrol's light skip what hangs there
        }

        // where it is to go now: the next point of our map's way; at whom
        void Aim(int k, Roller r, float dt)
        {
            int prey = rig.Doing[k] == SwarmRig.Mode.Chase ? life.HuntOf(k) : -1; if (prey >= players.Count || rig.Downed(k) || r.ScatterS > 0f) prey = -1; r.Prey = prey; wall[k] = null; if (rig.Downed(k)) { r.Goal = r.At; return; }
            var him = prey >= 0 ? players[prey].position : players.Count > 0 ? players[0].position : rig.Target; float far = n.rollerLeapM + 1f;
            if (prey < 0 && rig.HasRunTo[k] != 0 && Level(rig.RunTo[k] - r.At) is var turn && turn.magnitude < 0.6f) { r.Goal = r.At; if (turn.sqrMagnitude > 1e-3f) r.Face = Vector3.RotateTowards(Level(r.Face), turn.normalized, 2f * Mathf.PI * dt, 1f); return; } // "stand and look there"
            bool end = rig.NextWay(k, him, far, out var at, out var dir);
            if (prey >= 0) { if (!end) { var way = Level(at - r.At); at = way.sqrMagnitude < 1e-4f ? r.At : r.At + way.normalized * Mathf.Max(way.magnitude, far) + Vector3.up * (at.y - r.At.y); } r.Goal = at; return; } // a point of the way is never near enough to be leapt at: it leaps at him only
            r.Goal = at; if (!rig.FromRaid[k] || rig.Leaving[k]) return;
            // a raider with nobody in sight: the wall it was given, or the one its way leads through
            var w = life.OwnWall(k, WallM, out var face) ?? rig.WoodAhead(k, dir, n.rollerOverM, WallM, out face); if (w == null) return; var off = Level(r.At - face); float d = off.magnitude; wall[k] = w; wallAt[k] = face;
            r.Goal = d > n.rollerRadiusM + 0.5f ? face + off / d * (n.rollerRadiusM + 0.1f) : r.At; r.Goal.y = r.At.y; if (d > 0.05f && d <= n.rollerRadiusM + 0.5f) r.Face = Vector3.RotateTowards(Level(r.Face), -off / d, 2f * Mathf.PI * dt, 1f);
        }
        const float WallM = 2.2f; readonly IBreakCell[] wall = new IBreakCell[SwarmRig.Max]; readonly Vector3[] wallAt = new Vector3[SwarmRig.Max];

        void RaidersEat(float dt)
        {
            for (int k = 0; k < rig.Count; k++)
            {
                var w = wall[k]; if (w == null || !w.Blocking || !(Of(k) is One o) || Moves.ActOf(o.R.Id) != RollerAct.Rolls || Level(wallAt[k] - o.R.At).magnitude > n.rollerRadiusM + 0.55f) continue;
                eaters.TryGetValue(w, out int c); if (c >= n.rollerGnawMost) continue; eaters[w] = c + 1; RaidEats++; Spikes(wallAt[k]); Eat(w, wallAt[k], n.rollerGnawS * dt);
            }
        }
        bool Eat(IBreakCell c, Vector3 at, float harm) { if (!life.Eaten(c, at, harm)) return false; PiecesEaten++; Sfx.Play("wall_smash_wood", at, 1f); return true; }
        void Spikes(Vector3 at) { if (gnawT > 0f) return; gnawT = 0.35f; Sfx.Play("swarm_scrabble_wood", at, 0.7f, 0.8f); FightBits.Burst(FightBits.Puff.Wood, at, Vector3.up, 5, 2f, 0.05f); }

        // what the moves tell: the same sounds and bits as in the fight room
        void Told()
        {
            foreach (var e in Moves.Events)
                switch (e.Kind)
                {
                    case SwarmEventKind.WindUp: Sfx.Play("stone_clack", e.At, 0.6f, 1.6f); break;
                    case SwarmEventKind.Leap: Leaps++; Sfx.Play("swarm_scrabble_wood", e.At, 0.5f, 1.5f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2.5f, 0.08f); break;
                    case SwarmEventKind.Bite: Bites(e); break;
                    case SwarmEventKind.Dodged: Dodged++; if (e.Player < players.Count) Dodge.Tell(e.Player, players[e.Player].position, "roller"); break;
                    case SwarmEventKind.Landed: Sfx.Play("bullet_snow", e.At, 0.6f, 0.7f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2f, 0.09f); break;
                    case SwarmEventKind.Gnaw: Spikes(e.At + Vector3.up * 0.5f); break;
                }
        }
        void Bites(SwarmEvent e)
        {
            if (e.Player < 0 || e.Player >= players.Count || !slotOf.TryGetValue(e.Roller, out int k)) return; var him = players[e.Player].position; float chest = Tall(e.Player) * 0.55f;
            if (!world.Feel.Clear(e.At + Vector3.up * 0.6f, him + Vector3.up * chest) || !life.LeapHits(k, e.Player, him, e.Harm)) { Walled++; return; } Hits++; // steel, stone and wood protect: a leap needs a clear line
        }

        void Shot(RollerPart part, float harm, Vector3 at) { if (slotOf.TryGetValue(part.Id, out int k) && Of(k) is One o) Hurt(k, o, 0, part.Core ? "roller_core" : "roller_body", harm, at); } // who shot: the gun's hit does not say yet
        void Hurt(int k, One o, int player, string part, float harm, Vector3 at)
        {
            bool core = part == "roller_core"; var a = o.R.Life.Hit(player, part, harm); o.Body.Flash(); rig.Hp[k] = o.R.Life.Health; Sfx.Play(core ? "bullet_hit" : "bullet_hit_metal", at, core ? 0.9f : 0.5f, 1.2f); FightBits.Burst(FightBits.Puff.Spark, at, Vector3.up, core ? 9 : 4, 4f, 0.035f);
            if (!a.Died) return; Killed++; if (a.ThroughCore) CoreKills++; var where = o.R.At; int id = o.R.Id; rig.DieRolling(k); if (!a.ThroughCore) CoreWhole?.Invoke(player, where, id);
        }
        void Dies(int k, Vector3 at) { var o = ones[k]; if (o == null) return; ones[k] = null; slotOf.Remove(o.R.Id); o.Body.Gone(true); Sfx.Play("machine_die", at, 0.6f, 1.6f); } // shot, or crushed by another thing
    }
}
