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
        public Func<IReadOnlyList<Seen>> Players; public Func<IReadOnlyList<Collider>> PlayerBodies; public Action<int, float, Vector3> Harm; ShepherdShake shake; public ShepherdShake Shake => shake;
        /// <summary>Who shoots and from where: the gun's hit names neither yet</summary>
        public Func<(int player, Vector3 from)> Shooter;
        public PatrolSquad Squad { get; private set; } public SwarmMoves Moves { get; private set; } public CraneBody Crane { get; private set; } public WorldFeel Feel { get; private set; } public EnemyKind Kind { get; private set; } public ShepherdTier Tier => Squad.Tier;
        readonly Dictionary<int, RollerBody> bodies = new Dictionary<int, RollerBody>(); readonly List<int> gone = new List<int>(); ShepherdNumbers n; float gnawT; int stirs;
        // read-outs for a check
        public int Blows, Woke, Burst, Bites, Killed, MostAwake, MostInWall, Heaps, WentOver, PiecesBroken, Snaps; public float HighestPile; public bool Saw; public readonly List<string> Broken = new List<string>(); public readonly List<string> Log = new List<string>();

        public static ShepherdDriver Make(int id, int seed, Vector3 at, int tier, WorldFeel feel, float coneDeg, float plateX = 1f, IWalkLand land = null, Func<Vector3, bool> opens = null)
        {
            var g = new GameObject("Shepherd fight " + id); var d = g.AddComponent<ShepherdDriver>(); d.n = ShepherdNumbers.Now; d.shake = g.AddComponent<ShepherdShake>(); d.Feel = feel; var n = d.n;
            var enemies = TableReader.Get("enemies"); var parts = TableReader.Get("enemy_parts"); var kind = d.Kind = EnemyKind.From(enemies, parts, "shepherd"); foreach (var p in kind.Parts) if (p.Kind == EnemyPart.Plate) p.Health *= plateX;
            at.y = feel.Ground(at + Vector3.up * 5f, 1f); d.Moves = new SwarmMoves(n, feel); d.Walk = new ShepherdWalk(n, land ?? feel); d.Squad = new PatrolSquad(id, seed, at, ShepherdTier.From(TableReader.Get("shepherd_tiers"), tier), kind, EnemyKind.From(enemies, parts, "roller"), new RiseGround(seed, n, opens ?? feel.Open, p => feel.Ground(p + Vector3.up * 3f, 1f)), n, feel.Clear, feel.Way, d.Walk.Plan); d.Squad.Path.WayM = () => d.Walk.LengthM;
            d.Squad.Eyes.ConeDeg = coneDeg; foreach (var r in d.Squad.Rollers) { r.At.y = feel.Ground(r.At + Vector3.up * 3f, 1f); r.Goal = r.At; } d.Crane = CraneBody.Make(g.transform, d.Squad, n, d.HitCrane, feel.Ground, feel.Under);
            d.Crane.Trod += (a, b) => { d.Steps++; d.Trod?.Invoke(a, b); };
            d.Crane.Stepped += p => { Sfx.Play("breaker_step", p, 0.5f, 0.85f); FightBits.Burst(FightBits.Puff.Snow, p, Vector3.up, 10, 1.6f, 0.09f, 1f); d.shake.Hit(p, d.n.shakeStep); };
            d.Crane.Fell += p => { Sfx.Play("breaker_crash", p, 1f, 0.7f); FightBits.Ring(new Vector3(p.x, d.Squad.At.y, p.z), 1.2f, 24, 5f); d.shake.Hit(p, 0.8f); }; Shepherds.Add(d.Squad); d.Say($"made: tier {tier}, health {d.Squad.Life.Health:0}, {d.Squad.Rollers.Count} rollers walk with it"); return d;
        }
        public ShepherdWalk Walk { get; private set; }
        /// <summary>The scene's land answers: a foot came down (heel, toe); how the body leans into the wind (degrees about the world's axes)</summary>
        public Action<Vector3, Vector3> Trod; public Func<Vector3, Vector3> Lean; public int HeldUp, Steps; public float Walked;
        void Say(string s) { Log.Add($"{Time.time:0.0} {s}"); Debug.Log("SHEPHERD " + s); }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.1f); if (dt <= 0f || Players == null) return; var players = Players(); bool fought = Squad.Fights; var state = Squad.State;
            Walk.Begin(); Squad.Step(dt, players); Read(); if (Lean != null) Crane.Lean = Lean(Squad.At);
            if (Squad.Fights && !fought) { Saw = true; Say($"sees player {Squad.Target} at {Flat.Dist(Squad.At, Squad.LastSeen):0.0} m"); Sfx.Play("core_whine_rise_02", Squad.At + Vector3.up * 3f, 0.9f); } else if (fought && !Squad.Fights && Squad.State != ShepherdState.Dead) Say("lost him: it stands and looks round");
            if (Squad.State == ShepherdState.Walks && Squad.WalkSpeed > 0f)
            {
                var was = Squad.At; Squad.At = Walk.Step(dt, was, Squad.WalkSpeed, Crane.Yaw); Squad.Heading = Walk.Heading; Walked += Flat.Dist(was, Squad.At);
                if (Walk.Held) { HeldUp++; Say($"held up at {Squad.At}: no way on, it stands and picks another"); Squad.Path.Stand(n.wanderStandLeastS); }
            }
            else Squad.Heading = Vector3.zero;
            Moves.Step(dt, Squad.Rollers, players); ReadMoves(); var who = PlayerBodies?.Invoke() ?? Array.Empty<Collider>();
            gone.Clear(); foreach (var k in bodies.Keys) if (!Squad.Rollers.Exists(r => r.Id == k)) gone.Add(k); foreach (int k in gone) { bodies[k].Gone(false); bodies.Remove(k); }
            foreach (var r in Squad.Rollers) { if (!bodies.TryGetValue(r.Id, out var b)) bodies[r.Id] = b = new RollerBody(transform, r, HitRoller); b.Pose(dt, Moves, n, who); }
            Crane.Pose(dt); MostAwake = Mathf.Max(MostAwake, Squad.Rollers.Count); MostInWall = Mathf.Max(MostInWall, Squad.Wall.Count); gnawT -= dt; foreach (var h in Moves.Heaps) HighestPile = Mathf.Max(HighestPile, Moves.HeightOf(h));
        }

        void Read()
        {
            foreach (var e in Squad.Events)
                switch (e.Kind)
                {
                    case PatrolEventKind.WindUp: Say("winds up"); Sfx.Play("breaker_windup", e.At + Vector3.up * 3f, 1f, 0.8f); break;
                    case PatrolEventKind.Swing: Sfx.Play("dive_snow", e.At + Vector3.up * 4f, 0.8f, 0.5f); break;
                    case PatrolEventKind.Planted: { var p = Crane.StaffFoot; Say("the staff stands"); Crane.Vitals.Blow(); Sfx.Play("breaker_crash", p, 1f, 0.75f); FightBits.Ring(p, 0.6f, 26, 6f); shake.Hit(p, n.shakePlant); break; }
                    case PatrolEventKind.Winch: Sfx.Play("cant_thud", Crane.WeightAt, 0.35f, 1.5f); break;
                    case PatrolEventKind.Blow: { Blows++; Crane.Vitals.Blow(); var p = Crane.StaffFoot; Sfx.Play("pulse_1_big", p, 0.9f); Sfx.Play("breaker_hit", p, 0.8f, 0.8f); FightBits.Ring(p, 0.5f, 18, 4.5f); shake.Hit(p, n.shakeBlow); break; }
                    case PatrolEventKind.Woke: Woke++; Sfx.Play("ice_crack_big", e.At, 0.5f, 1.3f); break;
                    case PatrolEventKind.Moved: Sfx.Play("ice_crack_big", e.At, 0.4f, 1.5f); break;
                    case PatrolEventKind.Burst: Burst++; Sfx.Play("dive_snow", e.At, 0.9f); Sfx.Play("breaker_step", e.At, 0.4f, 1.5f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 34, 5f, 0.13f, 0.7f); break;
                    case PatrolEventKind.ShepherdDied: { var p = Shooter != null ? Shooter().from : Squad.At + Vector3.forward; Say($"dead; {Squad.Rollers.Count} rollers stand lost"); Crane.Die(p); Sfx.Play("machine_die", e.At + Vector3.up * 2f, 1f, 0.6f); Sfx.Play("core_blast_boom", e.At + Vector3.up * 2f, 1f); FightBits.Burst(FightBits.Puff.Spark, Crane.CoreAt, Vector3.up, 60, 8f, 0.07f, 1f); shake.Hit(e.At, 0.6f); break; }
                }
            Squad.Events.Clear();
        }
        void ReadMoves()
        {
            foreach (var e in Moves.Events)
                switch (e.Kind)
                {
                    case SwarmEventKind.WindUp: Sfx.Play("stone_clack", e.At, 0.6f, 1.6f); break;
                    case SwarmEventKind.Leap: Sfx.Play("swarm_scrabble_wood", e.At, 0.5f, 1.5f); FightBits.Burst(FightBits.Puff.Snow, e.At, Vector3.up, 8, 2.5f, 0.08f); break;
                    case SwarmEventKind.Bite: Bites++; Harm?.Invoke(e.Player, e.Harm, e.At); break;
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
            if (takes == null) { Squad.Struck(player, from, "shepherd_iron", dmg); Sfx.Play("bullet_hit_metal", point, 0.3f, 0.75f); FightBits.Burst(FightBits.Puff.Spark, point, back, 2, 2f, 0.025f); return; } // iron: a dull knock, a spark or two
            float left = Squad.Life.Left(takes); var a = Squad.HitShepherd(player, from, takes, dmg, side); Crane.Flash(takes); var kind = Squad.Life.Kind[takes].Kind;
            if (kind == EnemyPart.Plate) { Sfx.Play("bullet_hit_metal", point, 0.75f, 1f); FightBits.Burst(FightBits.Puff.Spark, point, back, 7, 4f, 0.04f); float half = Squad.Life.Kind[takes].Health * 0.5f; if (left > half && Squad.Life.Left(takes) <= half && a.Broke == null) Sfx.Play("ice_crack_big", point, 0.9f, 0.8f); }
            else if (kind == EnemyPart.Core) { Sfx.Play("core_pulse_knock", point, 1f, 1.2f); Sfx.Play("bullet_hit", point, 0.9f); FightBits.Burst(FightBits.Puff.Spark, point, back, 18, 6f, 0.06f, 0.8f); }
            else { Sfx.Play("bullet_hit", point, 0.8f, 0.8f); FightBits.Burst(FightBits.Puff.Iron, point, back, 5, 3f, 0.05f); FightBits.Burst(FightBits.Puff.Spark, point, back, 5, 4f, 0.04f); }
            if (a.Broke != null) Gave(a.Broke, side, from); Read();
        }
        void Gave(string id, string side, Vector3 from)
        {
            Broken.Add(id); var at = Crane.PlaceOf(id); bool plate = Squad.Life.Kind[id].Kind == EnemyPart.Plate, body = Array.IndexOf(Squad.Life.Kind[id].Covers, "shepherd_core") >= 0; Say($"{id} broke{(body ? ": the core lies open on that side" : "")}, health {Squad.Life.Health:0}");
            Crane.Broke(id, from); Sfx.Play(plate ? "breaker_crash" : "machine_die", at, 1f, plate ? 1.1f : 0.9f); FightBits.Burst(FightBits.Puff.Spark, at, Vector3.up, 40, 7f, 0.06f, 1f); FightBits.Burst(FightBits.Puff.Iron, at, Vector3.up, 14, 4f, 0.1f, 1f); if (body) Sfx.Play("core_whine_rise_02", at, 1f, 1.2f); if (!plate) Sfx.Play("core_blast_boom", at, 0.7f, 1.3f); shake.Hit(at, 0.3f);
        }
        void HitRoller(RollerPart part, float dmg, Vector3 point)
        {
            var (player, from) = Shooter != null ? Shooter() : (0, point); var back = (from - point).normalized; var a = Squad.HitRoller(player, part.Id, part.Core ? "roller_core" : "roller_body", dmg, out var r, out int fell); if (r == null) return; if (bodies.TryGetValue(r.Id, out var b)) b.Flash();
            Sfx.Play(part.Core ? "bullet_hit" : "bullet_hit_metal", point, part.Core ? 0.9f : 0.5f, 1.2f); FightBits.Burst(FightBits.Puff.Spark, point, back, part.Core ? 9 : 4, 4f, 0.035f);
            if (fell > 0) { Sfx.Play("stone_drop_snow", r.At, 0.9f); Say($"a wall roller died: {fell} above it fell"); }
            if (!a.Died) return; Killed++; if (b != null) { b.Gone(true); bodies.Remove(r.Id); } Sfx.Play("machine_die", r.At, 0.6f, 1.6f); Read();
        }
        public Vector3 BodyOf(Roller r) => r.At + Vector3.up * 0.45f; public Vector3 IrisOf(Roller r) => r.At + Vector3.up * 0.51f + r.Face * 0.5f;
        void OnDestroy() { Shepherds.Remove(Squad); foreach (var b in bodies.Values) b.Gone(false); bodies.Clear(); }
    }
}
