using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>Bulging: still under the snow, which swells; no body, nothing can hit it. Rising: it bursts out, and every hit is a core hit</summary>
    public enum RollerState { Bulging, Rising, Free, ToWall, InWall }

    /// <summary>One roller of a Shepherd's swarm. The game moves the body and writes At and Busy; the rules write State and Goal</summary>
    public sealed class Roller
    {
        public int Id; public EnemyLife Life; public RollerState State; public float RiseLeft;
        /// <summary>Woken in a fight: it drops nothing and leaves no body. Those the patrol walked with do drop</summary>
        public bool Woken; public bool Under => State == RollerState.Bulging || State == RollerState.Rising; public bool Drops => !Woken;
        public Vector3 At, Goal; // Goal: where it is to go now: its place in the wall, where its prey was last SEEN, or its place beside the walking Shepherd
        /// <summary>The way its eye looks; the game writes it from the body</summary>
        public Vector3 Face;
        /// <summary>The player it attacks, -1 = nobody. It runs to Goal, never to where the player truly is once out of sight</summary>
        public int Prey = -1;
        /// <summary>In its wind-up or leap: it is not called to the wall</summary>
        public bool Busy;
    }

    public enum ShepherdState { Walks, Looks, Plants, Stands, Dead } // Looks: it stands without a fight and looks round. Plants: one heavy swing drives the staff into the ground
    public enum PatrolEventKind { WindUp, Swing, Planted, Winch, Blow, Woke, Moved, Burst, Stood, FellBack, ShepherdDied } // Woke: the snow begins to swell; Moved: somebody stood on it, it swells elsewhere
    public struct PatrolEvent { public PatrolEventKind Kind; public Vector3 At; public int Roller; public float Late; } // Late: how long before the end of this step it happened

    // ONE SHEPHERD AND ITS SWARM (the director 1 Jan): it patrols with 5 to 7 awake; in a fight one heavy swing plants its staff upright,
    // then a weight goes up it and drops, and at each blow a roller comes up out of plain snow near it, one each 2 s, to the tier's cap. All of it is the world's state; players are ids.
    // It WANDERS and does not hunt (the director 1 Jan): it never walks at a player or at a building. One of its eyes sees a player: it plants where it
    // stands and fights. Nobody seen for shepherd.lose_s: it stands a while (shepherd.lost_stand_s) and wanders on.
    public sealed class PatrolSquad : IShepherdFacts
    {
        public readonly int Id; public readonly ShepherdTier Tier; public readonly EnemyLife Life; public readonly GuardWall Wall; public readonly List<Roller> Rollers = new List<Roller>();
        /// <summary>What happened in the last Step or hit, in order (sound and looks hang on these)</summary>
        public readonly List<PatrolEvent> Events = new List<PatrolEvent>();
        readonly ShepherdNumbers n; readonly int seed; readonly Waking waking;
        /// <summary>For the clips: seconds into the wind-up and swing; seconds since the winch began; seconds of one winch</summary>
        public float PlantT => plant; public float BeatT => beat; public float WinchS => Mathf.Min(n.HaulS, n.Slowed(Tier.WakeS) * 0.6f);
        float plant, beat, hitLook, sweepT; bool struck, swung; Vector3 hitWay, sweepMid;
        public readonly SquadEyes Eyes; public readonly Wander Path;

        public Vector3 At; public ShepherdState State { get; private set; } = ShepherdState.Looks;
        /// <summary>The way its hood looks, turned by the rules</summary>
        public Vector3 Face { get; private set; } = Vector3.forward;
        /// <summary>Whom it goes for, -1 = nobody; and where it last saw them</summary>
        public int Target { get; private set; } = -1; public Vector3 LastSeen { get; private set; }
        public bool Fights => Target >= 0;
        /// <summary>The way it walks just now (round things); zero = straight at its stop</summary>
        public Vector3 Heading;
        /// <summary>After its death the swarm stands lost this long, then attacks</summary>
        public float LostLeft { get; private set; }

        public PatrolSquad(int id, int worldSeed, Vector3 at, ShepherdTier tier, EnemyKind shepherd, EnemyKind roller, RiseGround riseGround, ShepherdNumbers numbers,
            System.Func<Vector3, Vector3, bool> lineClear = null, System.Func<Vector3, Vector3, bool> wayFree = null, System.Func<Vector3, Vector3, bool> walkFree = null)
        {
            Id = id; seed = worldSeed; At = at; Tier = tier; n = numbers; waking = new Waking(id, worldSeed, numbers, roller, riseGround, Rollers, wayFree, Say); Wall = new GuardWall(numbers); Eyes = new SquadEyes(numbers, lineClear); Path = new Wander(worldSeed, id, at, numbers, walkFree ?? wayFree);
            float look = Roll.Share(worldSeed, id, 12) * Mathf.PI * 2f; Face = sweepMid = new Vector3(Mathf.Sin(look), 0f, Mathf.Cos(look));
            Life = new EnemyLife(shepherd, id * 4096, worldSeed, tier.Health);
            int walk = tier.WalkLeast + (int)(Roll.Of(worldSeed, id, 11) % (uint)(tier.WalkMost - tier.WalkLeast + 1));
            for (int i = 0; i < walk; i++)
            {
                var o = Beside(i, walk); var r = waking.Add(at + o, false); r.Face = o.normalized; // round it, 4 m off; the game sets them on free ground
            }
        }
        // round it, as it faces, but not behind it on its right: there the staff drags
        Vector3 Beside(int i, int all) { float a = (Flat.Yaw(Face) + Mathf.Lerp(-172f, 122f, all > 1 ? i / (all - 1f) : 0f)) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 4f; }
        bool Can(string job) => !Life.Dead && Life.Works(job) > 0; // the jobs of enemy_parts.csv
        /// <summary>Seconds from blow to blow; 0 = it can wake nobody any more: its arm drive is broken</summary>
        public float WakeEvery => Can("blows") ? n.Slowed(Tier.WakeS) : 0f;
        public float WalkSpeed => State == ShepherdState.Walks && Can("walk") ? n.walkMs : 0f;
        bool CanWalk => Can("walk");

        /// <summary>One step. players: everyone it could meet, seen or not (the squad looks for itself). othersAwake: rollers of other Shepherds that count
        /// in the same cap (0 = the cap is this Shepherd's own)</summary>
        public void Step(float dt, IReadOnlyList<Seen> players, int othersAwake = 0)
        {
            Events.Clear();
            waking.Step(dt, players);
            bool dead = State == ShepherdState.Dead;
            if (dead && LostLeft > 0f) { LostLeft = Mathf.Max(0f, LostLeft - dt); foreach (var r in Rollers) { r.Prey = -1; r.Goal = r.At; } return; }
            Eyes.Step(dt, At, Face, !dead, Rollers, players); Target = Eyes.Nearest(At, out var at); if (Target >= 0) LastSeen = at;
            if (!dead) { Work(dt, players, othersAwake); Turn(dt); Wall.Step(dt, At, Can("wall"), Tier.Wall, Rollers, players); }
            Send();
        }

        void Say(PatrolEventKind kind, Vector3 at, int roller = 0, float late = 0f) => Events.Add(new PatrolEvent { Kind = kind, At = at, Roller = roller, Late = late });

        // every free roller: at the nearest player the squad knows of, to where they were last seen; nobody known: back beside the Shepherd
        void Send()
        {
            int i = 0; foreach (var r in Rollers)
            {
                int place = i++; if (r.State != RollerState.Free) { r.Prey = -1; if (r.Under) r.Goal = r.At; continue; }
                r.Prey = Eyes.Nearest(r.At, out var at); r.Goal = r.Prey >= 0 ? at : State == ShepherdState.Dead ? r.At : At + Beside(place, Rollers.Count);
            }
        }

        // the hood: at whom it fights; else the way the last hit came from; else the way it walks; standing, it sweeps
        void Turn(float dt)
        {
            hitLook = Mathf.Max(0f, hitLook - dt); Vector3 want;
            if (Fights) want = Flat.Dir(At, LastSeen); else if (hitLook > 0f) want = hitWay; else if (State == ShepherdState.Walks) want = Heading.sqrMagnitude > 0.1f ? Heading : Flat.Dir(At, Path.To);
            else { sweepT += dt; want = Flat.Turned(sweepMid, n.wanderLookDeg * Mathf.Sin(sweepT * 0.9f)); }
            if (Fights || hitLook > 0f || State == ShepherdState.Walks) { sweepMid = want; sweepT = 0f; }
            Face = Flat.Toward(Face, want, n.turnDegS * dt);
        }

        void Work(float dt, IReadOnlyList<Seen> players, int others)
        {
            float every = WakeEvery;
            if (State == ShepherdState.Walks || State == ShepherdState.Looks)
            {
                if (!Fights) { Path.Step(dt, At, CanWalk ? n.walkMs : 0f); State = Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                if (!Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // it has no use for its staff: it stands and faces him, only its rollers fight
                State = ShepherdState.Plants; plant = 0f; swung = false; Say(PatrolEventKind.WindUp, At); return;
            }
            if (!Fights) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); beat = 0f; struck = false; return; } // the swing costs its time again
            if (State == ShepherdState.Plants && !Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // the arm drive broke before the staff stood
            if (State == ShepherdState.Plants)
            {
                plant += dt; if (!swung && plant >= n.WindS) { swung = true; Say(PatrolEventKind.Swing, At, 0, plant - n.WindS); }
                dt = plant - n.WindS - n.SwingS; if (dt < 0f) return; State = ShepherdState.Stands; Say(PatrolEventKind.Planted, At, 0, dt); beat = 0f; struck = false; if (every > 0f) Say(PatrolEventKind.Winch, At, 0, dt);
            }
            if (every <= 0f) { beat = 0f; struck = false; return; } // it can wake nobody: it stands
            float winch = Mathf.Min(n.HaulS, every * 0.6f); beat += dt; // a fast tier winches faster
            while (true)
            {
                if (!struck && beat >= winch) { struck = true; Blow(players, others, beat - winch); }
                if (beat < every) break; beat -= every; struck = false; Say(PatrolEventKind.Winch, At, 0, beat);
            }
        }

        void Blow(IReadOnlyList<Seen> players, int others, float late)
        {
            Say(PatrolEventKind.Blow, At, 0, late);
            for (int i = 0; i < n.wakesABlow; i++) waking.Call(At, players, Tier.Cap, others, late); // enough are awake, or there is no good ground: the hammer falls for nothing
        }

        // what others may read (ShepherdFacts.cs)
        int IShepherdFacts.Id => Id; public Vector3 Place => At; public bool Dead => Life.Dead; public bool Hammering => State == ShepherdState.Stands && WakeEvery > 0f; public bool ArmDriveBroken => Life.Lost("shepherd_arm_drive");
        public event System.Action<ShepherdHit> WasHit;
        /// <summary>A round met it, whatever it did: on the frame too, where it hurts nothing</summary>
        public void Struck(int player, Vector3 from, string part, float dmg) => WasHit?.Invoke(new ShepherdHit { Shepherd = Id, Player = player, From = from, Strength = dmg, Part = part });
        /// <summary>A round met the Shepherd. from: where the shooter stands. It does not know them by that: it looks that way, and the wall goes up on that side</summary>
        public HitAnswer HitShepherd(int player, Vector3 from, string part, float dmg, string side = null)
        {
            Events.Clear(); if (Life.Dead) return new HitAnswer { Blocked = true };
            var a = Life.Hit(player, part, dmg, side); Struck(player, from, part, dmg); if (a.Died) { Die(); return a; }
            LookAt(from); Wall.ShotAtShepherd(player, from, dmg); return a;
        }
        void LookAt(Vector3 from) { if (n.hitLookS <= 0f) return; hitWay = Flat.Dir(At, from); hitLook = n.hitLookS; }
        /// <summary>A round met a roller. One that still rises is soft: every hit counts as its core's. Dead: it leaves the list (ask drops before, by the roller)</summary>
        public HitAnswer HitRoller(int player, int id, string part, float dmg, out Roller hit, out int fell)
        {
            fell = 0; hit = Rollers.Find(r => r.Id == id); if (hit == null || hit.State == RollerState.Bulging) return new HitAnswer { Blocked = true };
            var a = hit.Life.Hit(player, hit.State == RollerState.Rising ? hit.Life.Kind.CorePart.Id : part, dmg); if (hit.State == RollerState.InWall) Wall.ShotAtWall();
            if (!a.Died) return a;
            Rollers.Remove(hit); fell = Wall.Lost(id, Rollers); return a;
        }

        void Die()
        {
            State = ShepherdState.Dead; Target = -1; Eyes.Players.Clear(); LostLeft = n.swarmLostS; Wall.Break(Rollers); Say(PatrolEventKind.ShepherdDied, At);
            waking.Stop();
        }
    }
}
