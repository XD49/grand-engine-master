using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ONE SHEPHERD IN A SCENE: it steps the rules (PatrolSquad, SwarmMoves), shows them (CraneBody, RollerBody), and gives every event something seen and heard.
    // It is given the players and the world; it looks for nothing itself, so a room or the crash world can hold it. All state is the world's; a player is an id.
    public sealed class ShepherdDriver : MonoBehaviour
    {
        /// <summary>What the scene gives: everyone it could meet; their bodies; harm to one of them; a jolt felt at a place (0..1)</summary>
        public Func<IReadOnlyList<Seen>> Players; public Func<IReadOnlyList<Collider>> PlayerBodies; public Action<int, float, Vector3> Harm; /// <summary>The charged strike throws this player: which way, m, s on the ground. Told after the harm</summary>
        public Action<int, Vector3, float, float> Thrown; /// <summary>The pulse pushes this player, who stays on his feet: which way, m. Told after the harm</summary>
        public Action<int, Vector3, float> Pushed; /// <summary>What did the last harm: "strike" or "roller"</summary>
        public string HarmBy { get; private set; } = ""; StrikeRing ring; RollerMarks marks; public RollerMarks Marks => marks; public int EyeHits, Stopped, Clashes, Jumps; float clashT, clankT, letsByTill, leftWas = 9f; public StrikeRing Ring => ring; ShepherdShake shake; public ShepherdShake Shake => shake;
        /// <summary>Who shoots and from where: the gun's hit names neither yet</summary>
        public Func<(int player, Vector3 from)> Shooter;
        public PatrolSquad Squad { get; private set; } public SwarmMoves Moves { get; private set; } public CraneBody Crane { get; private set; } public WorldFeel Feel { get; private set; } public EnemyKind Kind { get; private set; } public ShepherdTier Tier => Squad.Tier;
        readonly Dictionary<int, RollerBody> bodies = new Dictionary<int, RollerBody>(); readonly List<int> gone = new List<int>(); ShepherdNumbers n; float gnawT; int stirs;
        // read-outs for a check
        public Vector3 LastThrow; public int Throws, Pushes, StrikeHits, StrikesDodged, BitesDodged, StrikesWalled, Scattered, Blows, Woke, Burst, Bites, Killed, MostAwake, MostInWall, Heaps, WentOver, PiecesBroken, Snaps; public readonly int[] Strikes = new int[3]; /* by kind */ public StrikeKind LastHit; public float HighestPile; public bool Saw; public readonly List<string> Broken = new List<string>(); public readonly List<string> Log = new List<string>();

        public static ShepherdDriver Make(int id, int seed, Vector3 at, int tier, WorldFeel feel, float coneDeg, IWalkLand land = null, Func<Vector3, bool> opens = null)
        {
            var g = new GameObject("Shepherd fight " + id); var d = g.AddComponent<ShepherdDriver>(); d.n = ShepherdNumbers.Now; DodgeSign.Need(); d.shake = g.AddComponent<ShepherdShake>(); d.Feel = feel; var n = d.n;
            var enemies = TableReader.Get("enemies"); var parts = TableReader.Get("enemy_parts"); var kind = d.Kind = EnemyKind.From(enemies, parts, "shepherd", n.PlateHealth);
            at.y = feel.Ground(at + Vector3.up * 5f, 1f); feel.BodyR = n.rollerRadiusM; d.Moves = new SwarmMoves(n, feel); d.Walk = new ShepherdWalk(n, land ?? feel); d.Squad = new PatrolSquad(id, seed, at, ShepherdTier.From(TableReader.Get("shepherd_tiers"), tier), kind, EnemyKind.From(enemies, parts, "roller"), new RiseGround(seed, n, opens ?? feel.Open, p => feel.Ground(p + Vector3.up * 3f, 1f)), n, feel.Clear, feel.Way, d.Walk.Plan); d.Squad.Path.WayM = () => d.Walk.LengthM;
            d.Squad.Eyes.ConeDeg = coneDeg; foreach (var r in d.Squad.Rollers) { r.At.y = feel.Ground(r.At + Vector3.up * 3f, 1f); r.Goal = r.At; } d.Crane = CraneBody.Make(g.transform, d.Squad, n, d.HitCrane, feel.Ground, feel.Under);
            d.ring = new StrikeRing(g.transform, feel.Ground); d.marks = new RollerMarks(g.transform, feel.Ground); d.Squad.Wall.Ground = p => feel.Ground(p, 1.5f); d.Crane.Trod += (a, b) => { d.Steps++; d.Trod?.Invoke(a, b); };
            d.Crane.Stepped += p => { Sfx.Play("breaker_step", p, 0.5f, 0.85f); FightBits.Burst(FightBits.Puff.Snow, p, Vector3.up, 10, 1.6f, 0.09f, 1f); d.shake.Hit(p, d.n.shakeStep); };
            d.Crane.Fell += p => { Sfx.Play("breaker_crash", p, 1f, 0.7f); FightBits.Ring(new Vector3(p.x, d.Squad.At.y, p.z), 1.2f, 24, 5f); d.shake.Hit(p, 0.8f); }; Shepherds.Add(d.Squad); d.Crane.Vitals.Wounds.Opened += (i, p) => { d.Say($"wound {i} of 3: the body has {d.Squad.Life.Health:0} of {d.Squad.Life.Full:0}"); Sfx.Play("breaker_windup", p, 1f, 0.5f - 0.07f * i); Sfx.Play("ice_crack_big", p, 0.9f, 0.7f); d.shake.Hit(p, 0.25f); };
            d.Squad.Shows += d.Critical; d.Crane.Vitals.CoreSays += i => { var p = d.Crane.CoreAt; if (i > 0) { d.Say($"the core has {d.Squad.Life.Left("shepherd_core"):0} of {d.Squad.Life.Most("shepherd_core"):0}: {(i == 3 ? "about to go" : i == 2 ? "badly cracked" : "cracked")}"); Sfx.Play("core_whine_rise_02", p, 1f, 0.85f + 0.25f * i); } else if (i == 0) Sfx.Play("core_pulse_knock", p, d.Crane.Vitals.CoreStage == 3 ? 0.7f : 0.45f, d.Crane.Vitals.CoreStage == 3 ? 1.5f : 1.15f); else Sfx.Play("bullet_hit_metal", p, 0.3f, 1.9f); };
            d.Say($"made: tier {tier}, health {d.Squad.Life.Health:0}, {d.Squad.Rollers.Count} rollers walk with it"); return d;
        }
        public ShepherdWalk Walk { get; private set; }
        /// <summary>The scene's land answers: a foot came down (heel, toe); how the body leans into the wind (degrees about the world's axes)</summary>
        public Action<Vector3, Vector3> Trod; public Func<Vector3, Vector3> Lean; public int HeldUp, Steps, Crits; public float Walked;
        void Say(string s) { Log.Add($"{Time.time:0.0} {s}"); Debug.Log("SHEPHERD " + s); }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.1f); if (dt <= 0f || Players == null) return; var players = Players(); bool fought = Squad.Fights; var state = Squad.State;
            Walk.Begin(); if (Squad.Life.Dead && !fallen) Read(); /* harm that did not come through this driver */ Squad.Step(dt, players); Read(); Coming(dt); if (Lean != null) Crane.Lean = Lean(Squad.At);
            if (Squad.Fights && !fought) { Saw = true; Say($"sees player {Squad.Target} at {Flat.Dist(Squad.At, Squad.LastSeen):0.0} m"); Sfx.Play("core_whine_rise_02", Squad.At + Vector3.up * 3f, 0.9f); } else if (fought && !Squad.Fights && Squad.State != ShepherdState.Dead) Say($"lost them all: nobody seen for {n.loseS:0} s");
            if (Squad.State == ShepherdState.Walks && Squad.WalkSpeed > 0f)
            {
                var was = Squad.At; Squad.At = Walk.Step(dt, was, Squad.WalkSpeed, Crane.Yaw); Squad.Heading = Walk.Heading; Walked += Flat.Dist(was, Squad.At);
                if (Walk.Held) { HeldUp++; Say($"held up at {Squad.At}: no way on, it stands and picks another"); Squad.Path.Stand(n.wanderStandLeastS); }
            }
            else Squad.Heading = Vector3.zero;
            Moves.Step(dt, Squad.Rollers, players); ReadMoves(); marks.Step(Moves.Marks); clashT -= dt; Burnouts(dt); var who = PlayerBodies?.Invoke() ?? Array.Empty<Collider>(); Crane.Through(who);
            gone.Clear(); foreach (var k in bodies.Keys) if (!Squad.Rollers.Exists(r => r.Id == k)) gone.Add(k); foreach (int k in gone) { bodies[k].Gone(false); bodies.Remove(k); }
            foreach (var r in Squad.Rollers) { if (!bodies.TryGetValue(r.Id, out var b)) bodies[r.Id] = b = new RollerBody(transform, r, HitRoller); b.Pose(dt, Moves, n, who, Time.time < letsByTill); }
            Crane.Pose(dt); MostAwake = Mathf.Max(MostAwake, Squad.Rollers.Count); MostInWall = Mathf.Max(MostInWall, Squad.Wall.Count); gnawT -= dt; foreach (var h in Moves.Heaps) HighestPile = Mathf.Max(HighestPile, Moves.HeightOf(h));
        }

        /// <summary>The next strike is seen and heard before it lands</summary>
        void Coming(float dt)
        {
            bool any = Squad.NextStrike(out var m); ring.Step(dt, any ? m : (StrikeMark?)null); if (!any) { leftWas = 9f; return; } var w = Crane.WeightAt;
            if (m.Kind == StrikeKind.Charged)
            {
                float k = 1f - m.LeftS / Mathf.Max(0.1f, m.WholeS); clankT -= dt; if (clankT <= 0f && m.LeftS > 0.8f) { clankT = Mathf.Lerp(0.55f, 0.13f, k); Sfx.Play("cant_thud", w, 0.5f + 0.4f * k, 0.9f + 0.9f * k); shake.Hit(m.At, 0.04f + 0.06f * k); } // the winch goes faster and faster
                if (m.LeftS <= 0.8f && leftWas > 0.8f) { Sfx.Play("cant_thud", w, 1f, 0.45f); Sfx.Play("breaker_windup", w, 1f, 0.9f); } // it hangs at the top
                if (m.LeftS <= 0.25f && leftWas > 0.25f) Sfx.Play("dive_snow", w, 1f, 1.3f); // it falls
            }
            else if (m.Kind == StrikeKind.Pulse && m.LeftS <= 0.75f && leftWas > 0.75f) Sfx.Play("cant_thud", w, 0.55f, 1.25f);
            leftWas = m.LeftS;
        }
        void Landed(PatrolEvent e)
        {
            Strikes[(int)e.Strike]++; var p = e.At; p.y = Feel.Ground(p + Vector3.up * 1.5f, 1f); Crane.Vitals.Blow();
            if (e.Strike == StrikeKind.Call) { FightBits.Ring(p, e.M * 0.45f, 30, 4f); FightBits.Ring(p, e.M * 0.9f, 36, 2.5f); return; } // its crash is the planting's
            if (e.Strike == StrikeKind.Pulse) { FightBits.Ring(p, e.M * 0.85f, 36, 2.2f); return; } // its sound is the blow's
            Say($"the charged strike, {e.M:0.0} m"); Sfx.Play("breaker_crash", p, 1f, 0.55f); Sfx.Play("core_blast_boom", p, 1f, 0.8f); Sfx.Play("pulse_1_big", p, 1f, 0.7f); for (int i = 1; i <= 4; i++) FightBits.Ring(p, e.M * (0.24f * i), 14 + 12 * i, 7f - i); FightBits.Burst(FightBits.Puff.Snow, p, Vector3.up, 60, 9f, 0.18f, 0.9f, 1.4f); shake.Hit(p, n.shakeStrike);
        }
        bool fallen; // its end is shown once
        void Read()
        {
            foreach (var e in Squad.Events)
                switch (e.Kind)
                {
                    case PatrolEventKind.Heeds: Say($"shot enough ({Squad.Search.Sum:0} harm): it looks for who did it, {Flat.Dist(Squad.At, Squad.Search.Source):0} m off"); Sfx.Play("breaker_windup", e.At + Vector3.up * 3f, 1f, 0.45f); Sfx.Play("core_pulse_knock", e.At + Vector3.up * 2f, 0.9f, 0.6f); break;
                    case PatrolEventKind.GaveUp: Say("found nobody: it wanders on"); Sfx.Play("breaker_windup", e.At + Vector3.up * 3f, 0.6f, 0.35f); break;
                    case PatrolEventKind.WindUp: Say("winds up"); Sfx.Play("breaker_windup", e.At + Vector3.up * 3f, 1f, 0.8f); break;
                    case PatrolEventKind.Swing: Sfx.Play("dive_snow", e.At + Vector3.up * 4f, 0.8f, 0.5f); break;
                    case PatrolEventKind.Planted: { var p = Crane.StaffFoot; Say("the staff stands"); Crane.Vitals.Blow(); Sfx.Play("breaker_crash", p, 1f, 0.75f); FightBits.Ring(p, 0.6f, 26, 6f); shake.Hit(p, n.shakePlant); break; }
                    case PatrolEventKind.Strikes: Landed(e); break;
                    case PatrolEventKind.PullsOut: { var p = Crane.StaffFoot; Say(Squad.Follows ? "player out of its reach: it draws its staff out and comes" : "it draws its staff out: back to its patrol"); Sfx.Play("breaker_windup", p + Vector3.up * 2f, 1f, 0.55f); Sfx.Play("ice_crack_big", p, 0.8f, 0.6f); FightBits.Ring(p, 0.4f, 18, 3f); break; }
                    case PatrolEventKind.GuardForms: Say($"{Squad.Guard.Count} of its {Squad.Rollers.Count} rollers guard it while it walks"); Sfx.Play("core_pulse_knock", e.At + Vector3.up * 2f, 0.8f, 1.5f); break; // stand-in
                    case PatrolEventKind.CoreBursts: { var c = Crane.CoreAt; Say("its core bursts"); Crane.CoreGone(); Sfx.Play("core_blast_big", c, 1f); Sfx.Play("core_blast_boom", c, 1f); FightBits.Burst(FightBits.Puff.Spark, c, Vector3.up, 140, 11f, 0.08f, 1.3f, 1.4f); FightBits.Burst(FightBits.Puff.Iron, c, Vector3.up, 30, 7f, 0.12f, 1.3f, 1.4f); shake.Hit(e.At, 1f); break; }
                    case PatrolEventKind.Wreck: Say($"it is a wreck, {Squad.DeathT:0.0} s after its death"); break;
                    case PatrolEventKind.ChargeBegins: clankT = 0f; Say((e.Player < 0 ? $"its last hit before it comes, {Squad.Rollers.Count} of {Tier.Cap} awake:" : $"player {e.Player} stays near:") + $" it charges, {Squad.Strike.ChargeS:0.0} s"); Sfx.Play("breaker_windup", e.At + Vector3.up * 3f, 1f, 0.4f); Sfx.Play("core_whine_rise_02", e.At + Vector3.up * 3f, 1f, 0.55f); break;
                    case PatrolEventKind.ChargeStops: Say("its arm drive broke: the charge is off"); Sfx.Play("machine_die", Crane.WeightAt, 0.8f, 0.7f); FightBits.Burst(FightBits.Puff.Spark, Crane.WeightAt, Vector3.down, 30, 4f, 0.05f, 0.8f); break;
                    case PatrolEventKind.Scattered: Scattered++; Sfx.Play("bullet_hit_metal", e.At, 0.6f, 0.6f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 12, 4f, 0.1f, 0.7f); break;
                    case PatrolEventKind.Crushed: Killed++; if (bodies.TryGetValue(e.Roller, out var flat)) { flat.Gone(true); bodies.Remove(e.Roller); } Sfx.Play("machine_die", e.At, 0.6f, 1.6f); break;
                    case PatrolEventKind.StrikeHits: { StrikeHits++; LastHit = e.Strike; HarmBy = "strike"; Say($"{e.Strike} hits player {e.Player}: {e.Harm:0}"); Sfx.Play("breaker_hit", e.At, e.Strike == StrikeKind.Pulse ? 0.5f : 1f, 0.7f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, e.Strike == StrikeKind.Charged ? 26 : 10, 4f, 0.1f, 0.5f); Harm?.Invoke(e.Player, e.Harm, e.At); if (e.M <= 0f) break; letsByTill = Time.time + 0.5f; LastThrow = e.Way; float m = Feel.Solid(BodyAt(e.Player, e.At), e.Way, e.M); if (e.DownS > 0f) { Throws++; Thrown?.Invoke(e.Player, e.Way, m, e.DownS); } else { Pushes++; Pushed?.Invoke(e.Player, e.Way, m); } break; }
                    case PatrolEventKind.StrikeDodged: StrikesDodged++; Say($"player {e.Player} rolls through the {e.Strike}"); Dodge.Tell(e.Player, BodyAt(e.Player, e.At), "strike"); break;
                    case PatrolEventKind.StrikeWalled: StrikesWalled++; Say($"something keeps the {e.Strike} from player {e.Player}"); Sfx.Play("cant_thud", e.At, 0.8f, 0.7f); break;
                    case PatrolEventKind.Winch: Sfx.Play("cant_thud", Crane.WeightAt, 0.35f, 1.5f); break;
                    case PatrolEventKind.Blow: { Blows++; Crane.Vitals.Blow(); var p = Crane.StaffFoot; Sfx.Play("pulse_1_big", p, 0.9f); Sfx.Play("breaker_hit", p, 0.8f, 0.8f); FightBits.Ring(p, 0.5f, 18, 4.5f); shake.Hit(p, n.shakeBlow); break; }
                    case PatrolEventKind.Woke: Woke++; Sfx.Play("ice_crack_big", e.At, 0.5f, 1.3f); break;
                    case PatrolEventKind.Moved: Sfx.Play("ice_crack_big", e.At, 0.4f, 1.5f); break;
                    case PatrolEventKind.Burst: Burst++; Sfx.Play("dive_snow", e.At, 0.9f); Sfx.Play("breaker_step", e.At, 0.4f, 1.5f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 34, 5f, 0.13f, 0.7f); break;
                    case PatrolEventKind.ShepherdDied: { if (fallen) break; fallen = true; var p = Shooter != null ? Shooter().from : Squad.At + Vector3.forward; bool gone = Squad.Life.Lost("shepherd_core"); var c = Crane.CoreAt; Say($"dead; its core is {(gone ? "destroyed: nothing of it to take" : $"whole, {Squad.Life.Left("shepherd_core"):0} of {Squad.Life.Most("shepherd_core"):0} left: there to take")}; {Squad.Rollers.Count} rollers stand lost"); Crane.Die(p, gone); Sfx.Play("machine_die", e.At + Vector3.up * 2f, 1f, gone ? 0.6f : 0.4f);
                        if (gone) { Sfx.Play("core_whine_rise_02", c, 1f, 1.9f); Sfx.Play("ice_crack_big", c, 1f, 0.9f); } // it blazes up; CoreBursts comes
                        else { Sfx.Play("core_pulse_knock", c, 1f, 0.6f); FightBits.Burst(FightBits.Puff.Spark, c, Vector3.up, 24, 4f, 0.05f, 1f); shake.Hit(e.At, 0.5f); } break; } // it goes down quietly and the core glows on
                }
            Squad.Events.Clear();
        }
        Vector3 BodyAt(int player, Vector3 or) { if (Players != null) foreach (var p in Players()) if (p.Player == player) return p.At; return or; }
        /// <summary>Each one that spins on the spot throws the snow out behind it, more and more</summary>
        void Burnouts(float dt) { foreach (var m in Moves.Marks) if (Moves.ActOf(m.Roller) == RollerAct.Charges && Squad.Rollers.Find(r => r.Id == m.Roller) is Roller r) { float k = Moves.ChargeOf(r.Id); if (UnityEngine.Random.value < dt * (15f + 45f * k)) FightBits.Burst(FightBits.Puff.Snow, r.At + Vector3.up * 0.05f, Vector3.up * 0.45f - Flat.Dir(r.At, m.At), 2, 2f + 5f * k, 0.07f + 0.05f * k, 0.25f, 0.7f); } }
        void ReadMoves()
        {
            foreach (var e in Moves.Events)
                switch (e.Kind)
                {
                    case SwarmEventKind.WindUp: Sfx.Play("stone_clack", e.At, 0.6f, 1.6f); break;
                    case SwarmEventKind.Leap: Sfx.Play("swarm_scrabble_wood", e.At, 0.5f, 1.5f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2.5f, 0.08f); break;
                    case SwarmEventKind.Bite: Bites++; HarmBy = "roller"; Harm?.Invoke(e.Player, e.Harm, e.At); break;
                    case SwarmEventKind.Dodged: BitesDodged++; Dodge.Tell(e.Player, BodyAt(e.Player, e.At), "roller"); break;
                    case SwarmEventKind.Locks: Sfx.Play("breaker_windup", e.At, 0.7f, 1.7f); break; // stand-ins all: Sound makes the real ones
                    case SwarmEventKind.Bounced: if (e.Harm > 2f) { Sfx.Play("cant_thud", e.At, Mathf.Clamp01(e.Harm / 8f), 1.2f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 5, 1.6f, 0.08f); } break;
                    case SwarmEventKind.Clash: Clashes++; if (clashT <= 0f) { clashT = 0.12f; Sfx.Play("bullet_hit_metal", e.At, Mathf.Clamp01(0.2f + e.Harm / 8f), 0.55f); if (e.Harm > 2.5f) FightBits.Burst(FightBits.Puff.Spark, e.At + Vector3.up * 0.45f, Vector3.up, 4, 2f, 0.03f); } break;
                    case SwarmEventKind.Stopped: Stopped++; break; // the hit itself sounds
                    case SwarmEventKind.PushedBack: EyeHits++; Sfx.Play("core_pulse_knock", e.At, 0.8f, 1.7f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2f, 0.08f); break;
                    case SwarmEventKind.Jumps: Jumps++; Sfx.Play("swarm_scrabble_wood", e.At, 0.5f, 1.3f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 9, 2.4f, 0.09f); break;
                    case SwarmEventKind.Seated: Sfx.Play("bullet_hit_metal", e.At, 0.6f, 0.6f); FightBits.Burst(FightBits.Puff.Spark, e.At + Vector3.up * 0.3f, Vector3.up, 4, 2f, 0.03f); break;
                    case SwarmEventKind.Landed: Sfx.Play("bullet_snow", e.At, 0.6f, 0.7f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2f, 0.09f); break;
                    case SwarmEventKind.Snapped: Snaps++; Sfx.Play("bullet_hit_metal", e.At, 0.8f, 0.6f); FightBits.Burst(FightBits.Puff.Spark, e.At + Vector3.up * 0.5f, Vector3.up, 8, 2.5f, 0.035f); break;
                    case SwarmEventKind.Pile: Heaps++; Say("a pile begins"); break;
                    case SwarmEventKind.Joined: Sfx.Play("cant_thud", e.At, 0.6f, 1.3f); break;
                    case SwarmEventKind.Over: WentOver++; Sfx.Play("swarm_scrabble_wood", e.At, 0.8f); break;
                    case SwarmEventKind.Gnaw: if (gnawT <= 0f) { gnawT = 0.35f; Sfx.Play("swarm_scrabble_wood", e.At, 0.7f, 0.8f); FightBits.Burst(FightBits.Puff.Wood, e.At + Vector3.up * 0.5f, Vector3.up, 5, 2f, 0.05f); } break;
                    case SwarmEventKind.Broke: PiecesBroken++; Say("they ate through a piece"); Sfx.Play("wall_smash_wood", e.At, 1f); break;
                    case SwarmEventKind.PileFell: Sfx.Play("stone_drop_snow", e.At, 0.8f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 12, 2.5f, 0.1f, 1f); break;
                }
        }

        void HitCrane(CranePart part, float dmg, Vector3 point)
        {
            var (player, from) = Shooter != null ? Shooter() : (0, point - Vector3.forward); var back = (from - point).normalized; if (Squad.Life.Dead) { Sfx.Play("bullet_hit_metal", point, 0.4f, 0.8f); return; }
            string side = Crane.SideOf(from, point), takes = HitSide.Part(Squad.Life, part.Id, side);
            if (takes == "shepherd_body" && part.Id == takes && !Squad.Life.Lost("shepherd_core") && Squad.Life.Open("shepherd_core", side) && Crane.LineMeetsCore(from, point, n.coreNearM)) takes = "shepherd_core"; // the cage is thin bars: on an open side a round aimed at the core goes between them
            if (takes == "shepherd_lamp" && n.lampOn < 0.5f) takes = null; if (takes == null) { if (part.Id == "shepherd_lamp") Squad.KickLamp(player, from, point, false); Squad.Struck(player, from, "shepherd_iron", dmg); Sfx.Play("bullet_hit_metal", point, 0.3f, 0.75f); FightBits.Burst(FightBits.Puff.Spark, point, back, 2, 2f, 0.025f); return; } // iron: a dull knock, a spark or two
            float left = Squad.Life.Left(takes); bool weak = takes == "shepherd_head" && part.Canister && Crane.IntoPort(from, point); var a = Squad.HitShepherd(player, from, takes, dmg, side, weak); if (!weak) Crane.Flash(takes); var kind = Squad.Life.Kind[takes].Kind; if (kind == EnemyPart.Lamp) Squad.KickLamp(player, from, point, a.Broke != null);
            if (kind == EnemyPart.Plate) { Sfx.Play("bullet_hit_metal", point, 0.75f, 1f); FightBits.Burst(FightBits.Puff.Spark, point, back, 7, 4f, 0.04f); float half = Squad.Life.Kind[takes].Health * 0.5f; if (left > half && Squad.Life.Left(takes) <= half && a.Broke == null) Sfx.Play("ice_crack_big", point, 0.9f, 0.8f); }
            else if (kind == EnemyPart.Lamp) { Sfx.Play("ice_crack_big", point, 0.7f, 1.8f); FightBits.Burst(FightBits.Puff.Spark, point, back, 12, 4f, 0.05f, 1f); }
            else if (kind == EnemyPart.Core) { Sfx.Play("core_pulse_knock", point, 1f, 1.2f); Sfx.Play("bullet_hit", point, 0.9f); FightBits.Burst(FightBits.Puff.Spark, point, back, 18, 6f, 0.06f, 0.8f); }
            else if (weak) { } // Critical() answers
            else { Sfx.Play("bullet_hit", point, 0.8f, 0.8f); FightBits.Burst(FightBits.Puff.Iron, point, back, 5, 3f, 0.05f); FightBits.Burst(FightBits.Puff.Spark, point, back, 5, 4f, 0.04f); }
            if (a.Broke != null) Gave(a.Broke, side, from); Read();
        }
        // the critical hit: the brain and the light behind it flash deep blue (CraneBrain), blue drops leave the glass, and it rings high. STAND-INS: the drops and both sounds. Sound hangs the real one on the sign CriticalHit (IShepherdSigns.Shows). A body or module hit: a dull thud, a few sparks, the part itself flashes
        void Critical(ShepherdSign s)
        {
            if (s.Kind != ShepherdSignKind.CriticalHit) return; var p = Crane.PortAt; Crits++; Crane.Brain?.Hit(); Sfx.Play("ice_crack_big", p, 0.9f, 2f); Sfx.Play("bullet_hit_metal", p, 1f, 1.7f);
            FightBits.Burst(FightBits.Puff.Cold, p + Crane.PortLooks * 0.14f, Crane.PortLooks, 14, 5f, 0.045f, 0.7f, 0.7f);
        }
        void Gave(string id, string side, Vector3 from)
        {
            Broken.Add(id); var at = Crane.PlaceOf(id); if (Squad.Life.Kind[id].Kind == EnemyPart.Lamp) { Say($"its lamp is out: at night its own eye sees x{n.lampNightSightX:0.00} as far"); Crane.Broke(id, from); Sfx.Play("ice_crack_big", at, 1f, 1.5f); Sfx.Play("machine_die", at, 0.5f, 1.8f); FightBits.Burst(FightBits.Puff.Spark, at, Vector3.down, 50, 4f, 0.07f, 1.1f, 1.3f); return; } bool plate = Squad.Life.Kind[id].Kind == EnemyPart.Plate, body = Array.IndexOf(Squad.Life.Kind[id].Covers, "shepherd_core") >= 0; Say($"{id} broke{(body ? ": the core lies open on that side" : "")}, health {Squad.Life.Health:0}");
            Crane.Broke(id, from); Sfx.Play(plate ? "breaker_crash" : "machine_die", at, 1f, plate ? 1.1f : 0.9f); FightBits.Burst(FightBits.Puff.Spark, at, Vector3.up, 40, 7f, 0.06f, 1f); FightBits.Burst(FightBits.Puff.Iron, at, Vector3.up, 14, 4f, 0.1f, 1f); if (body) Sfx.Play("core_whine_rise_02", at, 1f, 1.2f); if (!plate) Sfx.Play("core_blast_boom", at, 0.7f, 1.3f); shake.Hit(at, 0.3f);
        }
        void HitRoller(RollerPart part, float dmg, Vector3 point)
        {
            var (player, from) = Shooter != null ? Shooter() : (0, point); var back = (from - point).normalized; var a = Squad.HitRoller(player, part.Id, part.Core ? "roller_core" : "roller_body", dmg, out var r, out int fell); if (r == null) return; if (bodies.TryGetValue(r.Id, out var b)) b.Flash();
            Sfx.Play(part.Core ? "bullet_hit" : "bullet_hit_metal", point, part.Core ? 0.9f : 0.5f, 1.2f); FightBits.Burst(FightBits.Puff.Spark, point, back, part.Core ? 9 : 4, 4f, 0.035f);
            if (fell > 0) { Sfx.Play("stone_drop_snow", r.At, 0.9f); Say($"a wall roller died: {fell} above it fell"); }
            if (!a.Died) { if (!a.Blocked) Moves.Hit(r, part.Core, player, from); return; } Killed++; if (b != null) { b.Gone(true); bodies.Remove(r.Id); } Sfx.Play("machine_die", r.At, 0.6f, 1.6f); Read();
        }
        public Vector3 BodyOf(Roller r) => r.At + Vector3.up * 0.45f; public Vector3 IrisOf(Roller r) => Moves.Ball ? BodyOf(r) + r.Turn * Vector3.forward * 0.48f : r.At + Vector3.up * 0.51f + r.Face * 0.5f;
        void OnDestroy() { Shepherds.Remove(Squad); foreach (var b in bodies.Values) b.Gone(false); bodies.Clear(); }
    }
}
