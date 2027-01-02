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
        /// <summary>A charged strike threw it about: so long it attacks nobody and joins no wall. FlungWay, FlungM: the throw itself, taken up by SwarmMoves</summary>
        public float ScatterS, FlungM; public Vector3 FlungWay;
    }

    public enum ShepherdState { Walks, Looks, Plants, Stands, Dead, Charges } // Looks: it stands without a fight and looks round. Plants: one heavy swing drives the staff into the ground. Charges: somebody stayed near: the weight goes up for the big strike; it wakes nobody meanwhile
    public enum PatrolEventKind { WindUp, Swing, Planted, Winch, Blow, Woke, Moved, Burst, Stood, FellBack, ShepherdDied, Heeds, GaveUp, Strikes, StrikeHits, StrikeDodged, StrikeWalled, ChargeBegins, ChargeStops, Scattered, Crushed } // Woke: the snow begins to swell; Moved: somebody stood on it, it swells elsewhere; Heeds: it has been shot enough and begins to look for who did it; GaveUp: it found nobody
    public struct PatrolEvent { public PatrolEventKind Kind; public Vector3 At; public int Roller, Player; public float Late; public Vector3 Way; public StrikeKind Strike; public float Harm, M, DownS; } // Late: how long before the end of this step it happened. Way, M, DownS: how a strike throws or pushes him, and how long he lies (0 = he stays on his feet); Strikes: M = its radius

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
        public float PlantT => plant; public float BeatT => beat; public float WinchS => Mathf.Min(n.HaulS, Tier.WakeS * 0.6f);
        float plant, beat, sweepT; bool struck, swung; Vector3 sweepMid;
        public readonly SquadEyes Eyes; public readonly Wander Path; public readonly ShotSearch Search; public readonly GroundStrikes Strike; float pulse, fell; Vector3 hammer;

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
            Id = id; seed = worldSeed; At = at; Tier = tier; n = numbers; waking = new Waking(id, worldSeed, numbers, roller, riseGround, Rollers, wayFree, Say); Wall = new GuardWall(numbers); Eyes = new SquadEyes(numbers, lineClear); Path = new Wander(worldSeed, id, at, numbers, walkFree ?? wayFree); Search = new ShotSearch(numbers, worldSeed, id); Strike = new GroundStrikes(numbers, worldSeed, id, lineClear);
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
        public float WakeEvery => Can("blows") ? Tier.WakeS : 0f;
        public float WalkSpeed => State == ShepherdState.Walks && Can("walk") ? PaceMs : 0f; /// <summary>0 whole to 3: how badly its body is hurt</summary>
        public int Hurt => VitalRule.Hurt(Life, n); float PaceMs => n.walkMs * Mathf.Lerp(1f, n.hurtWalkX, Hurt / 3f);
        bool CanWalk => Can("walk");

        /// <summary>One step. players: everyone it could meet, seen or not (the squad looks for itself). othersAwake: rollers of other Shepherds that count
        /// in the same cap (0 = the cap is this Shepherd's own)</summary>
        public void Step(float dt, IReadOnlyList<Seen> players, int othersAwake = 0)
        {
            Events.Clear(); fell += dt; foreach (var r in Rollers) if (r.ScatterS > 0f) r.ScatterS = Mathf.Max(0f, r.ScatterS - dt);
            waking.Step(dt, players);
            bool dead = State == ShepherdState.Dead;
            if (dead && LostLeft > 0f) { LostLeft = Mathf.Max(0f, LostLeft - dt); foreach (var r in Rollers) { r.Prey = -1; r.Goal = r.At; } return; }
            Eyes.HoodNightX = n.lampOn > 0.5f && Life.Lost("shepherd_lamp") ? n.lampNightSightX : 1f; Eyes.Step(dt, At, Face, !dead, Rollers, players); Target = Eyes.Nearest(At, out var at); if (Target >= 0) LastSeen = at;
            if (!dead) { Work(dt, players, othersAwake); Turn(dt); Wall.Step(dt, At, Can("wall"), Tier.Wall, Rollers, players, OpenSides); }
            Send();
        }

        void Say(PatrolEventKind kind, Vector3 at, int roller = 0, float late = 0f) => Events.Add(new PatrolEvent { Kind = kind, At = at, Roller = roller, Late = late });

        // every free roller: at the nearest player the squad knows of, to where they were last seen; nobody known: back beside the Shepherd
        void Send()
        {
            int i = 0; foreach (var r in Rollers)
            {
                int place = i++; if (r.State != RollerState.Free) { r.Prey = -1; if (r.Under) r.Goal = r.At; continue; }
                if (r.ScatterS > 0f) { r.Prey = -1; r.Goal = r.At; continue; } // thrown about: it comes to itself first
                r.Prey = Eyes.Nearest(r.At, out var at); r.Goal = r.Prey >= 0 ? at : State == ShepherdState.Dead ? r.At : At + Beside(place, Rollers.Count);
            }
        }

        // the hood: at whom it fights; else slowly to where the shots came from; else the way it walks; standing, it sweeps
        void Turn(float dt)
        {
            Vector3 want; bool still = State != ShepherdState.Walks;
            if (Fights) want = Flat.Dir(At, LastSeen); else if (Search.Phase == SearchPhase.Turns) want = Flat.Dir(At, Search.Aim); else if (!still) want = Heading.sqrMagnitude > 0.1f ? Heading : Flat.Dir(At, Path.To);
            else { sweepT += dt; want = Flat.Turned(sweepMid, n.wanderLookDeg * Mathf.Sin(sweepT * 0.9f)); }
            if (Fights || Search.Phase == SearchPhase.Turns || !still) { sweepMid = want; sweepT = 0f; }
            Face = Flat.Toward(Face, want, (Search.On ? Mathf.Min(n.searchTurnDegS, n.turnDegS) : n.turnDegS) * dt);
        }
        /// <summary>Only its hood turns now; the body waits</summary>
        public bool HoodOnly => Search.Phase == SearchPhase.Turns;

        void Work(float dt, IReadOnlyList<Seen> players, int others)
        {
            float every = WakeEvery;
            if (State == ShepherdState.Charges) // once begun it comes: also when he leaves, hides or is lost
            {
                Search.Step(dt, At, Face, Path, 0f); if (!Can("rail")) { Say(PatrolEventKind.ChargeStops, Hammer); State = ShepherdState.Stands; return; } // the arm drive broke: the weight sinks back and nothing strikes any more
                if (!Strike.Step(dt, out float over)) return; Land(StrikeKind.Charged, over, players); Strike.Rest(n.chargeRestS + n.hurtRestS * Hurt); State = ShepherdState.Stands; beat = 0f; struck = false; return;
            }
            if (State == ShepherdState.Walks || State == ShepherdState.Looks)
            {
                if (Fights && Search.On) Search.Stop();
                if (Search.Step(dt, At, Face, Path, CanWalk ? PaceMs : 0f)) { Say(PatrolEventKind.GaveUp, At); Path.Stand(n.lostStandS); }
                if (!Fights && Search.On) { State = Search.Phase == SearchPhase.Goes && Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                if (!Fights) { Path.Step(dt, At, CanWalk ? PaceMs : 0f); State = Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                if (!Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // it has no use for its staff: it stands and faces him, only its rollers fight
                State = ShepherdState.Plants; plant = 0f; swung = false; Say(PatrolEventKind.WindUp, At); return;
            }
            Search.Step(dt, At, Face, Path, 0f);
            if (!Fights) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); beat = 0f; struck = false; return; } // the swing costs its time again
            if (State == ShepherdState.Plants && !Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // the arm drive broke before the staff stood
            if (State == ShepherdState.Plants)
            {
                plant += dt; if (!swung && plant >= n.WindS) { swung = true; hammer = HammerNow; Say(PatrolEventKind.Swing, At, 0, plant - n.WindS); }
                dt = plant - n.WindS - n.SwingS; if (dt < 0f) return; State = ShepherdState.Stands; Say(PatrolEventKind.Planted, At, 0, dt); Land(StrikeKind.Call, dt, players); beat = 0f; struck = false; Strike.Forget(); pulse = n.pulseS - WinchS; if (every > 0f) Say(PatrolEventKind.Winch, At, 0, dt);
            }
            if (n.plantedTurnDegS > 0f) hammer = HammerNow;
            if (every <= 0f || !Can("rail")) { beat = 0f; struck = false; return; } // its arm drive is broken: it stands, wakes nobody and strikes nobody; only its rollers fight
            if (Strike.RestLeft > 0f) { if (Strike.Resting(ref dt)) return; pulse = n.pulseS - WinchS; Say(PatrolEventKind.Winch, At, 0, dt); }
            if (Strike.Stays(dt, hammer, Eyes, players) is int near && near >= 0) { Strike.Begin(); State = ShepherdState.Charges; Events.Add(new PatrolEvent { Kind = PatrolEventKind.ChargeBegins, Strike = StrikeKind.Charged, At = hammer, Player = near, M = n.chargeRadiusM }); return; }
            float winch = Mathf.Min(n.HaulS, every * 0.6f); bool blew = false; beat += dt; // a fast tier winches faster
            while (true)
            {
                if (!struck && beat >= winch) { struck = blew = true; Blow(players, others, beat - winch); }
                if (beat < every) break; beat -= every; struck = false; Say(PatrolEventKind.Winch, At, 0, beat);
            }
            // the pulse goes with its first blow after the planting and then has its own beat; with no roller out the ground is still
            bool any = Out; pulse += dt; if (blew && pulse > n.pulseS - 0.02f) pulse = Mathf.Max(pulse, n.pulseS); // together, not a frame apart
            while (pulse >= n.pulseS) { pulse -= Mathf.Max(0.05f, n.pulseS); if (any) Land(StrikeKind.Pulse, pulse, players); }
        }

        bool Out { get { foreach (var r in Rollers) if (!r.Under) return true; return false; } }
        Vector3 HammerNow => Strike.HammerAt(At, BodyFace.sqrMagnitude > 0.01f ? BodyFace : Face);
        /// <summary>Where the hammer meets the ground: fixed from the moment the planting swing comes down</summary>
        public Vector3 Hammer => State == ShepherdState.Plants && swung || State == ShepherdState.Stands || State == ShepherdState.Charges ? hammer : HammerNow;
        void Land(StrikeKind k, float late, IReadOnlyList<Seen> players)
        {
            hammer.y = At.y; fell = late; Strike.Land(k, hammer, late, players, Events); if (k != StrikeKind.Charged) return; List<int> dead = null;
            foreach (var r in Rollers)
            {
                if (r.Under || Flat.Dist(r.At, hammer) > n.chargeRadiusM || Mathf.Abs(r.At.y - hammer.y) > n.strikeUpM) continue;
                r.ScatterS = n.scatterS; r.FlungM = n.scatterM; r.FlungWay = Flat.Dir(hammer, r.At); Say(PatrolEventKind.Scattered, r.At, r.Id); if (n.scatterHarm > 0f && r.Life.Hit(-1, "roller_body", n.scatterHarm).Died) (dead ??= new List<int>()).Add(r.Id);
            }
            foreach (var r in Rollers) if (r.ScatterS > 0f && (r.State == RollerState.InWall || r.State == RollerState.ToWall)) { if (r.State == RollerState.InWall) Wall.Lost(r.Id, Rollers); r.State = RollerState.Free; } // those that lay on it drop and are free
            if (dead != null) foreach (int i in dead) { var r = Rollers.Find(x => x.Id == i); Rollers.Remove(r); Say(PatrolEventKind.Crushed, r.At, i); }
        }
        /// <summary>The strike that is coming and can be seen and heard coming; false = none</summary>
        public bool NextStrike(out StrikeMark m)
        {
            m = new StrikeMark { At = hammer }; m.At.y = At.y; if (Life.Dead || !Can("rail")) return false;
            if (State == ShepherdState.Plants && swung) { m.Kind = StrikeKind.Call; m.WholeS = n.SwingS; m.LeftS = n.WindS + n.SwingS - plant; }
            else if (State == ShepherdState.Charges) { m.Kind = StrikeKind.Charged; m.WholeS = Strike.ChargeS; m.LeftS = Strike.ChargeS - Strike.ChargeT; }
            else if (State == ShepherdState.Stands && Strike.RestLeft <= 0f && Out) { m.Kind = StrikeKind.Pulse; m.WholeS = n.pulseS; m.LeftS = n.pulseS - pulse; }
            else return false; m.RadiusM = Strike.Radius(m.Kind); m.LeftS = Mathf.Max(0f, m.LeftS); return true;
        }
        /// <summary>How far the weight is on its way from its last fall to its next, 0..1 (looks)</summary>
        public float WeightShare
        {
            get
            {
                if (State == ShepherdState.Charges) return Mathf.Clamp01(Strike.ChargeT / Strike.ChargeS); if (State != ShepherdState.Stands || WakeEvery <= 0f || Strike.RestLeft > 0f) return 0f;
                float next = struck ? WakeEvery - beat + WinchS : WinchS - beat; if (Out) next = Mathf.Min(next, n.pulseS - pulse); next = Mathf.Max(0f, next); return fell + next > 1e-4f ? Mathf.Clamp01(fell / (fell + next)) : 0f;
            }
        }

        void Blow(IReadOnlyList<Seen> players, int others, float late)
        {
            fell = late; Say(PatrolEventKind.Blow, At, 0, late);
            for (int i = 0; i < n.wakesABlow; i++) waking.Call(At, players, Tier.Cap, others, late); // enough are awake, or there is no good ground: the hammer falls for nothing
        }

        // what others may read (ShepherdFacts.cs)
        int IShepherdFacts.Id => Id; public Vector3 Place => At; public bool Dead => Life.Dead; public bool Hammering => State == ShepherdState.Stands && WakeEvery > 0f; public bool ArmDriveBroken => Life.Lost("shepherd_arm_drive"); public bool Searching => Search.On; public Vector3 SearchPlace => Search.Source;
        public event System.Action<ShepherdHit> WasHit; public event System.Action<PlateLoss> PlateLost;
        /// <summary>The way its body stands (the hood may look elsewhere); the game writes it. Zero = as Face</summary>
        public Vector3 BodyFace; readonly List<OpenSide> opens = new List<OpenSide>();
        Vector3 WayOf(string side) { var f = BodyFace.sqrMagnitude > 0.01f ? BodyFace : Face; var right = new Vector3(f.z, 0f, -f.x); return side == EnemyPart.Front ? f : side == EnemyPart.Back ? -f : side == EnemyPart.Right ? right : side == EnemyPart.Left ? -right : Vector3.zero; }
        public IReadOnlyList<OpenSide> OpenSides { get { opens.Clear(); foreach (var p in Life.Kind.Parts) if (p.Kind == EnemyPart.Plate && p.Side.Length > 0 && Life.Lost(p.Id)) opens.Add(new OpenSide { Side = p.Side, Way = WayOf(p.Side) }); return opens; } }
        /// <summary>A round met it, whatever it did: on the frame too, where it hurts nothing</summary>
        public void Struck(int player, Vector3 from, string part, float dmg) => WasHit?.Invoke(new ShepherdHit { Shepherd = Id, Player = player, From = from, Strength = dmg, Part = part });
        /// <summary>A round met the Shepherd. from: where the shooter stands. It does not know them by that. A little harm it does not heed; enough of it, by all players together, and it comes to look (ShotSearch). The wall goes up on that side at any hit</summary>
        public HitAnswer HitShepherd(int player, Vector3 from, string part, float dmg, string side = null)
        {
            Events.Clear(); if (Life.Dead) return new HitAnswer { Blocked = true };
            var a = Life.Hit(player, part, dmg, side); Struck(player, from, part, dmg); if (a.Died) { Die(); return a; }
            if (Search.Hurt(from, dmg, a.Broke != null, Fights)) Say(PatrolEventKind.Heeds, At); bool plate = a.Broke != null && Life.Kind[a.Broke].Kind == EnemyPart.Plate; string opened = plate ? Life.Kind[a.Broke].Side : "";
            Wall.ShotAtShepherd(player, from, dmg, opened.Length > 0); if (plate) PlateLost?.Invoke(new PlateLoss { Shepherd = Id, Player = player, Plate = a.Broke, Side = opened, Way = WayOf(opened), From = from }); return a;
        }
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
            State = ShepherdState.Dead; Target = -1; Search.Stop(); Strike.Forget(); Eyes.Players.Clear(); LostLeft = n.swarmLostS; Wall.Break(Rollers); Say(PatrolEventKind.ShepherdDied, At);
            waking.Stop();
        }
    }
}
