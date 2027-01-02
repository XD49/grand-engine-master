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
        /// <summary>It goes round the walking Shepherd (WalkGuard.cs) and looks this way</summary>
        public bool Guards; public Vector3 Look;
        /// <summary>How the ball lies (row roller.ball): its eye is at Turn * forward. SwarmMoves writes it. Layer, Seat: its place in the shield</summary>
        public Quaternion Turn = Quaternion.identity; public int Layer, Seat;
    }

    public enum ShepherdState { Walks, Looks, Plants, Stands, Dead, Charges, Pulls } // Pulls: nobody is left to fight: it draws the staff out and goes back to walking. Looks: it stands without a fight and looks round. Plants: one heavy swing drives the staff into the ground. Charges: somebody stayed near: the weight goes up for the big strike; it wakes nobody meanwhile
    public enum PatrolEventKind { WindUp, Swing, Planted, Winch, Blow, Woke, Moved, Burst, Stood, FellBack, ShepherdDied, Heeds, GaveUp, Strikes, StrikeHits, StrikeDodged, StrikeWalled, ChargeBegins, ChargeStops, Scattered, Crushed, PullsOut, CoreBursts, Wreck, GuardForms } // Woke: the snow begins to swell; Moved: somebody stood on it, it swells elsewhere; Heeds: it has been shot enough and begins to look for who did it; GaveUp: it found nobody
    public struct PatrolEvent { public PatrolEventKind Kind; public Vector3 At; public int Roller, Player; public float Late; public Vector3 Way; public StrikeKind Strike; public float Harm, M, DownS; } // Late: how long before the end of this step it happened. Way, M, DownS: how a strike throws or pushes him, and how long he lies (0 = he stays on his feet); Strikes: M = its radius

    // ONE SHEPHERD AND ITS SWARM (the director 1 Jan): it patrols with 5 to 7 awake; in a fight one heavy swing plants its staff upright,
    // then a weight goes up it and drops, and at each drop rollers come up out of plain snow near it, to the tier's cap. All of it is the world's state; players are ids.
    // It WANDERS and does not hunt (the director 1 Jan): it never walks at a player or at a building. One of its eyes sees a player: it plants where it
    // stands and fights. Nobody seen for shepherd.lose_s: it stands a while (shepherd.lost_stand_s) and wanders on.
    // TWO FORMS, TWO ATTACKS (the director 2 Jan). WALKING, its staff on its back: the attack is the planting itself, once a fight. WAKING, its staff in the ground:
    // each drop of the hammer wakes rollers and beats the ground round it, and for somebody who stays near the same hammer goes to the top and comes down hard.
    // THREE BANDS decide which (the director 2 Jan: "Yes the three band"), worked out from all players:
    //   1 the nearest player it SEES is inside shepherd.keep_m: it stays planted.
    //   2 the nearest it sees is beyond that (and the margin) for shepherd.follow_after_s: it draws its staff out, walks to them, and plants again at shepherd.plant_range_m.
    //   3 it sees nobody for shepherd.lose_s: it has lost them, draws its staff out and goes back to its patrol.
    // And it does not walk for ever (the director 2 Jan: "lets have it plant every 10 second"): after shepherd.walk_max_s of walking it plants wherever it stands, stays
    // shepherd.plant_hold_s, and comes on if the nearest it sees is still beyond. While its staff is out part of its rollers guard it (WalkGuard.cs).
    // THE LAST HIT (the director 2 Jan: "maybe the last hit is a big hit. That wake many swarm", a try): before it draws its staff out to follow, the charged drop comes once more and
    // wakes shepherd.last_wakes at once, never above the tier's cap. Is the cap reached it wakes only what is missing, or nobody; the blow comes all the same.
    // The edges do not flutter: the time of band 2 starts again only inside keep_m, and it comes much nearer than keep_m before it plants again.
    // A shot from somebody it does not see changes no band: that is the search (ShotSearch.cs), and only while it fights nobody.
    public sealed class PatrolSquad : IShepherdFacts, IShepherdSigns, IShepherdLamp
    {
        public readonly int Id; public readonly ShepherdTier Tier; public readonly EnemyLife Life; public readonly GuardWall Wall; public readonly List<Roller> Rollers = new List<Roller>();
        /// <summary>What happened in the last Step or hit, in order (sound and looks hang on these)</summary>
        public readonly List<PatrolEvent> Events = new List<PatrolEvent>();
        readonly ShepherdNumbers n; readonly int seed; readonly Waking waking;
        /// <summary>For the clips: seconds into the wind-up and swing; seconds since the winch began; seconds of one winch</summary>
        public float PlantT => plant; public float BeatT => beat; public float WinchS => Mathf.Min(n.HaulS, Tier.WakeS * 0.6f);
        float plant, beat, sweepT; bool struck, swung; Vector3 sweepMid;
        public readonly WalkGuard Guard; public readonly SquadEyes Eyes; public readonly Wander Path; public readonly ShotSearch Search; public readonly GroundStrikes Strike; float fell, pull, seenT, beyondT, wayT, walkedT, heldT; bool angry, follows, early, guarding, last; Vector3 hammer, wayTo;

        public Vector3 At; public ShepherdState State { get; private set; } = ShepherdState.Looks;
        /// <summary>The way its hood looks, turned by the rules</summary>
        public Vector3 Face { get; private set; } = Vector3.forward;
        /// <summary>Whom it goes for, -1 = nobody; and where it last saw them</summary>
        public int Target { get; private set; } = -1; public Vector3 LastSeen { get; private set; }
        public bool Fights => Target >= 0;
        /// <summary>Walking: its staff on its back, its attack is the planting. Waking: the staff stands, its attacks are the drops of the hammer</summary>
        public ShepherdForm Form => State == ShepherdState.Stands || State == ShepherdState.Charges || State == ShepherdState.Pulls ? ShepherdForm.Waking : ShepherdForm.Walking;
        /// <summary>It walks after a player it sees who is too far off (band 2)</summary>
        public bool Follows => follows && Fights; /// <summary>How long the nearest player it sees has been beyond its reach, s</summary>
        public float BeyondS => beyondT; /// <summary>Seconds it has walked after them since its staff came out; and: it planted because that was long enough</summary>
        public bool LastHit => last; /// <summary>The hammer goes up for its last hit before it comes after them</summary>
        public float WalkedS => walkedT; public bool PlantedEarly => early;
        /// <summary>How far it has drawn its staff out, 0..1</summary>
        public float PullShare => State == ShepherdState.Pulls ? Mathf.Clamp01(pull / Mathf.Max(0.05f, n.PullS)) : 0f;
        /// <summary>The way it walks just now (round things); zero = straight at its stop</summary>
        public Vector3 Heading;
        /// <summary>After its death the swarm stands lost this long, then attacks</summary>
        public float LostLeft { get; private set; }

        /// <summary>What its rollers are made of: its health counts for those that wake from now on</summary>
        public EnemyKind RollerKind { get; }
        public PatrolSquad(int id, int worldSeed, Vector3 at, ShepherdTier tier, EnemyKind shepherd, EnemyKind roller, RiseGround riseGround, ShepherdNumbers numbers,
            System.Func<Vector3, Vector3, bool> lineClear = null, System.Func<Vector3, Vector3, bool> wayFree = null, System.Func<Vector3, Vector3, bool> walkFree = null)
        {
            Id = id; seed = worldSeed; RollerKind = roller; At = at; Tier = tier; n = numbers; waking = new Waking(id, worldSeed, numbers, roller, riseGround, Rollers, wayFree, Say); Wall = new GuardWall(numbers); Guard = new WalkGuard(numbers); Eyes = new SquadEyes(numbers, lineClear); Wall.Sees = who => Eyes.Players.TryGetValue(who, out var k) && k.Now ? k.At : (Vector3?)null; Path = new Wander(worldSeed, id, at, numbers, walkFree ?? wayFree); Search = new ShotSearch(numbers, worldSeed, id); Strike = new GroundStrikes(numbers, worldSeed, id, lineClear);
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
        public int Hurt => VitalRule.Hurt(Life, n); float PaceMs => (Follows ? n.followX : 1f) * n.walkMs * Mathf.Lerp(1f, n.hurtWalkX, Hurt / 3f);
        bool CanWalk => Can("walk");

        /// <summary>One step. players: everyone it could meet, seen or not (the squad looks for itself). othersAwake: rollers of other Shepherds that count
        /// in the same cap (0 = the cap is this Shepherd's own)</summary>
        public void Step(float dt, IReadOnlyList<Seen> players, int othersAwake = 0)
        {
            Events.Clear(); Clock += dt; kicks.RemoveAll(k => Clock - k.T >= Mathf.Max(n.lampKickSettleS, LampHead.FlinchS(n))); fell += dt; foreach (var r in Rollers) if (r.ScatterS > 0f) r.ScatterS = Mathf.Max(0f, r.ScatterS - dt);
            waking.Step(dt, players);
            bool dead = State == ShepherdState.Dead; if (dead) { guarding = false; Guard.Step(false, At, Rollers, Eyes); Dying(dt); }
            if (dead && LostLeft > 0f) { LostLeft = Mathf.Max(0f, LostLeft - dt); foreach (var r in Rollers) { r.Prey = -1; r.Goal = r.At; } return; }
            Eyes.HoodNightX = n.lampOn > 0.5f && Life.Lost("shepherd_lamp") ? n.lampNightSightX : 1f; Eyes.Step(dt, At, Face, !dead, Rollers, players); Target = Eyes.Nearest(At, out var at, Eyes.Alone); if (Target >= 0) LastSeen = at;
            if (!dead) { Work(dt, players, othersAwake); Turn(dt); if (!Fights || !Can("rail") || State == ShepherdState.Stands || State == ShepherdState.Charges) guarding = false; else if (follows) guarding = true; Guard.Step(guarding, At, Rollers, Eyes); if (Guard.Formed) Say(PatrolEventKind.GuardForms, At); Wall.Step(dt, At, Can("wall") && !Follows && Guard.Count == 0, Tier.Wall, Rollers, players, OpenSides); }
            Lamp(dt); Send();
        }

        void Say(PatrolEventKind kind, Vector3 at, int roller = 0, float late = 0f) => Events.Add(new PatrolEvent { Kind = kind, At = at, Roller = roller, Late = late });

        // every free roller: at the nearest player the squad knows of, to where they were last seen; nobody known: back beside the Shepherd
        void Send()
        {
            int i = 0; foreach (var r in Rollers)
            {
                int place = i++; if (r.State != RollerState.Free) { r.Prey = -1; if (r.Under) r.Goal = r.At; continue; }
                if (r.ScatterS > 0f) { r.Prey = -1; r.Goal = r.At; continue; } // thrown about: it comes to itself first
                if (r.Guards) continue; // it has its slot, or the player who came too near
                r.Prey = Eyes.Nearest(r.At, out var at); r.Goal = r.Prey >= 0 ? at : State == ShepherdState.Dead ? r.At : At + Beside(place, Rollers.Count);
            }
        }

        // the hood: at whom it fights; else slowly to where the shots came from; else the way it walks; standing, it sweeps
        void Turn(float dt)
        {
            Vector3 want; bool still = State != ShepherdState.Walks;
            if (Fights && !(Follows && !still && Heading.sqrMagnitude > 0.1f)) want = Flat.Dir(At, LastSeen); else if (Search.Phase == SearchPhase.Turns) want = Flat.Dir(At, Search.Aim); else if (!still) want = Heading.sqrMagnitude > 0.1f ? Heading : Flat.Dir(At, Path.To);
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
                Search.Step(dt, At, Face, Path, 0f); if (!Can("rail")) { Say(PatrolEventKind.ChargeStops, Hammer); last = false; State = ShepherdState.Stands; return; } // the arm drive broke: the weight sinks back and nothing strikes any more
                if (!Strike.Step(dt, out float over)) return; Land(StrikeKind.Charged, over, players); Strike.Rest(n.chargeRestS + n.hurtRestS * Hurt); State = ShepherdState.Stands; beat = 0f; struck = false; if (!last) return;
                last = false; if (!Fights) return; for (int i = 0; i < n.lastWakes; i++) waking.Call(At, players, Tier.Cap, others, over);
                if (Eyes.NearestSeen(At, out var still) && Flat.Dist(At, still) > n.keepM && CanWalk) { Strike.Forget(); follows = true; PullOut(); } return; // he came back inside its reach meanwhile: it stays
            }
            if (State == ShepherdState.Pulls) { if (!Search.On) Search.Step(dt, At, Face, Path, 0f); if ((pull += dt) < n.PullS && Can("rail")) return; State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // a search that began meanwhile waits for its legs
            if (State == ShepherdState.Walks || State == ShepherdState.Looks)
            {
                if (Fights && Search.On) Search.Stop();
                if (Search.Step(dt, At, Face, Path, CanWalk ? PaceMs : 0f)) { Say(PatrolEventKind.GaveUp, At); Path.Stand(n.lostStandS); }
                if (!Fights) { seenT = walkedT = 0f; follows = early = false; if (!Search.On) angry = false; }
                if (!Fights && Search.On) { State = Search.Phase == SearchPhase.Goes && Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                if (!Fights) { Path.Step(dt, At, CanWalk ? PaceMs : 0f); State = Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                if (!Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // it has no use for its staff: it stands and faces him, only its rollers fight
                seenT += dt; bool sees = Eyes.NearestSeen(At, out var who); float off = sees ? Flat.Dist(At, who) : 0f; if (sees && off > n.keepM + n.keepMarginM) follows = true;
                bool enough = follows && n.walkMaxS > 0f && walkedT >= n.walkMaxS;
                if (!sees && !enough) { if (!(follows && Path.Walks && CanWalk)) { State = ShepherdState.Looks; return; } walkedT += dt; Path.Step(dt, At, PaceMs); State = Path.Walks ? ShepherdState.Walks : ShepherdState.Looks; return; } // out of its sight for a moment: on to where they were, and it stands there
                if (!enough && follows && off > n.plantRangeM && CanWalk && After(dt, who)) { walkedT += dt; State = ShepherdState.Walks; return; } // band 2. No way to them, or it cannot walk: it plants where it is
                if (!follows && !angry && seenT < n.plantWaitS && off > n.plantRangeM) { State = ShepherdState.Looks; return; } // it stands and faces them. Near, or shot at, or after a while it plants
                State = ShepherdState.Plants; early = enough; seenT = plant = beyondT = wayT = walkedT = heldT = 0f; follows = false; swung = false; Say(PatrolEventKind.WindUp, At); return;
            }
            Search.Step(dt, At, Face, Path, 0f);
            if (!Fights)
            {
                beat = 0f; struck = false; Strike.Forget(); if (State == ShepherdState.Stands && Can("rail")) { PullOut(); return; }
                State = ShepherdState.Looks; Path.Stand(n.lostStandS); return;
            }
            if (State == ShepherdState.Plants && !Can("rail")) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); return; } // the arm drive broke before the staff stood
            if (State == ShepherdState.Plants)
            {
                plant += dt; if (!swung && plant >= n.WindS) { swung = true; hammer = HammerNow; Say(PatrolEventKind.Swing, At, 0, plant - n.WindS); }
                dt = plant - n.WindS - n.SwingS; if (dt < 0f) return; State = ShepherdState.Stands; Say(PatrolEventKind.Planted, At, 0, dt); Land(StrikeKind.Call, dt, players); beat = 0f; struck = false; Strike.Forget(); if (every > 0f) Say(PatrolEventKind.Winch, At, 0, dt);
            }
            if (n.plantedTurnDegS > 0f) hammer = HammerNow;
            if (every <= 0f || !Can("rail")) { beat = 0f; struck = false; return; } // its arm drive is broken: it stands, wakes nobody and strikes nobody; only its rollers fight
            heldT += dt; if (Beyond(dt)) { beat = 0f; struck = false; Strike.Forget(); if (n.lastWakes > 0) { last = true; Strike.Begin(); State = ShepherdState.Charges; Events.Add(new PatrolEvent { Kind = PatrolEventKind.ChargeBegins, Strike = StrikeKind.Charged, At = hammer, Player = -1, M = n.chargeRadiusM }); return; } follows = true; PullOut(); return; }
            if (Strike.RestLeft > 0f) { if (Strike.Resting(ref dt)) return; Say(PatrolEventKind.Winch, At, 0, dt); }
            if (Strike.Stays(dt, hammer, Eyes, players) is int near && near >= 0) { Strike.Begin(); State = ShepherdState.Charges; Events.Add(new PatrolEvent { Kind = PatrolEventKind.ChargeBegins, Strike = StrikeKind.Charged, At = hammer, Player = near, M = n.chargeRadiusM }); return; }
            float winch = Mathf.Min(n.HaulS, every * 0.6f); beat += dt; // a fast tier winches faster
            while (true)
            {
                if (!struck && beat >= winch) { struck = true; Blow(players, others, beat - winch); }
                if (beat < every) break; beat -= every; struck = false; Say(PatrolEventKind.Winch, At, 0, beat);
            }
        }

        void PullOut() { State = ShepherdState.Pulls; pull = beyondT = wayT = walkedT = 0f; Say(PatrolEventKind.PullsOut, hammer); }
        // band 2: the nearest player it sees has been out of its reach long enough, the hammer has just dropped (a strike that is seen coming comes), and there is a way to them
        bool Beyond(float dt)
        {
            if (Eyes.NearestSeen(At, out var who)) { float d = Flat.Dist(At, who); if (d <= n.keepM) { beyondT = 0f; early = false; } else if (d > n.keepM + n.keepMarginM) beyondT += dt; else if (early) return false; } else return false;
            if ((early ? heldT < n.plantHoldS - (n.lastWakes > 0 ? n.chargeS : 0f) : beyondT < n.followAfterS) || !CanWalk || !(struck || Strike.RestLeft > 0f)) return false; if (To(who)) return true; beyondT = Mathf.Max(0f, n.followAfterS - WayEveryS); heldT = Mathf.Max(0f, n.plantHoldS - WayEveryS); return false;
        }
        const float WayEveryS = 2f; static readonly float[] Shares = { 1f, 0.75f, 0.5f, 0.25f };
        // as near to a place as there is a way
        bool To(Vector3 who) { foreach (float u in Shares) { var p = Vector3.Lerp(At, who, u); if (Flat.Dist(At, p) > n.wanderArriveM && Path.Go(At, p, 9999f)) { Path.Limit((Path.WayM != null ? Path.WayM() * 2.5f : Flat.Dist(At, p)) / Mathf.Max(0.01f, PaceMs) + n.wanderGiveUpS); wayTo = who; return true; } } Path.Stand(9999f); return false; }
        // one step after them; the way is asked for again when they have moved, at most every 2 s. False: no way on
        bool After(float dt, Vector3 who)
        {
            wayT -= dt; if (!Path.Walks && wayT > 0f) return false; if (wayT <= 0f && (!Path.Walks || Flat.Dist(wayTo, who) > 2f)) { wayT = WayEveryS; if (!To(who)) return false; }
            Path.Step(dt, At, PaceMs); return Path.Walks;
        }

        /// <summary>Seconds until the weight drops next, while it stands planted</summary>
        float ToDrop => Mathf.Max(0f, struck ? WakeEvery - beat + WinchS : WinchS - beat);
        Vector3 HammerNow => Strike.HammerAt(At, BodyFace.sqrMagnitude > 0.01f ? BodyFace : Face);
        /// <summary>Where the hammer meets the ground: fixed from the moment the planting swing comes down</summary>
        public Vector3 Hammer => State == ShepherdState.Plants && swung || State == ShepherdState.Stands || Form == ShepherdForm.Waking ? hammer : HammerNow;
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
            else if (State == ShepherdState.Stands && Strike.RestLeft <= 0f) { m.Kind = StrikeKind.Pulse; m.WholeS = WakeEvery; m.LeftS = ToDrop; }
            else return false; m.RadiusM = Strike.Radius(m.Kind); m.LeftS = Mathf.Max(0f, m.LeftS); return true;
        }
        /// <summary>Seconds until its hammer next comes down by itself, its rest after a charged strike in it; below 0: it does not (looks)</summary>
        public float DropIn => State == ShepherdState.Stands && WakeEvery > 0f && Can("rail") ? Strike.RestLeft + ToDrop : -1f;
        /// <summary>How far the weight is on its way from its last fall to its next, 0..1 (looks)</summary>
        public float WeightShare
        {
            get
            {
                if (State == ShepherdState.Charges) return Mathf.Clamp01(Strike.ChargeT / Strike.ChargeS); if (State != ShepherdState.Stands || WakeEvery <= 0f || Strike.RestLeft > 0f) return 0f;
                float next = ToDrop; return fell + next > 1e-4f ? Mathf.Clamp01(fell / (fell + next)) : 0f;
            }
        }

        void Blow(IReadOnlyList<Seen> players, int others, float late)
        {
            fell = late; Say(PatrolEventKind.Blow, At, 0, late);
            for (int i = 0; i < n.wakesABlow; i++) waking.Call(At, players, Tier.Cap, others, late); // enough are awake, or there is no good ground: the hammer wakes nobody
            Land(StrikeKind.Pulse, late, players); // and the same drop beats the ground
        }

        // what others may read (ShepherdFacts.cs)
        int IShepherdFacts.Id => Id; public Vector3 Place => At; public bool Dead => Life.Dead; public bool Hammering => State == ShepherdState.Stands && WakeEvery > 0f; public bool ArmDriveBroken => Life.Lost("shepherd_arm_drive"); public bool Searching => Search.On; public Vector3 SearchPlace => Search.Source;
        public event System.Action<ShepherdHit> WasHit; public event System.Action<PlateLoss> PlateLost;
        /// <summary>The way its body stands (the hood may look elsewhere); the game writes it. Zero = as Face</summary>
        public Vector3 BodyFace; readonly List<OpenSide> opens = new List<OpenSide>();
        Vector3 WayOf(string side) { var f = BodyFace.sqrMagnitude > 0.01f ? BodyFace : Face; var right = new Vector3(f.z, 0f, -f.x); return side == EnemyPart.Front ? f : side == EnemyPart.Back ? -f : side == EnemyPart.Right ? right : side == EnemyPart.Left ? -right : Vector3.zero; }
        public IReadOnlyList<OpenSide> OpenSides { get { opens.Clear(); foreach (var p in Life.Kind.Parts) if (p.Kind == EnemyPart.Plate && p.Side.Length > 0 && Life.Lost(p.Id)) opens.Add(new OpenSide { Side = p.Side, Way = WayOf(p.Side) }); return opens; } }
        /// <summary>A round met it, whatever it did: on the frame too, where it hurts nothing</summary>
        public void Struck(int player, Vector3 from, string part, float dmg)
        {
            if (!Life.Dead) { if (moods) Mood.Hurt(player, from, Knows(player) || Search.On); }
            if (!Life.Dead && Fights) angry = true;
            WasHit?.Invoke(new ShepherdHit { Shepherd = Id, Player = player, From = from, Strength = dmg, Part = part });
        }
        /// <summary>A round met the Shepherd. from: where the shooter stands. It does not know them by that. A little harm it does not heed; enough of it, by all players together, and it comes to look (ShotSearch). The wall goes up on that side at any hit</summary>
        public HitAnswer HitShepherd(int player, Vector3 from, string part, float dmg, string side = null, bool weak = false)
        {
            if (Life.Dead) return new HitAnswer { Blocked = true }; Events.Clear(); // a round into the dead one wipes nothing nobody has read
            int body = BodyStage, core = CoreStage; bool head = weak && Life.Kind[part].Kind == EnemyPart.Head && Life.Lost("shepherd_hood"); /* weak: it went into the small ball in the canister (HeadPort), and the cowl is gone */ var a = Life.Hit(player, part, head ? dmg * n.headCritX : dmg, side); Struck(player, from, part, dmg); if (moods && a.Broke != null && !Life.Dead) Mood.Hurt(player, from, Knows(player) || Search.On, true); if (head && !a.Blocked) { a.Critical = true; Show(ShepherdSignKind.CriticalHit, part); } if (a.Died) { Die(a.ThroughCore); return a; }
            while (body < BodyStage) Show(ShepherdSignKind.BodyStage, "shepherd_body", ++body); while (core < CoreStage) Show(ShepherdSignKind.CoreStage, "shepherd_core", ++core); if (a.Broke != null && Life.Kind[a.Broke].Kind == EnemyPart.Component) Show(ShepherdSignKind.ModuleBroken, a.Broke);
            if (Search.Hurt(from, dmg, a.Broke != null, Fights)) angry = true; if (Search.Began) Say(PatrolEventKind.Heeds, At); bool plate = a.Broke != null && Life.Kind[a.Broke].Kind == EnemyPart.Plate; string opened = plate ? Life.Kind[a.Broke].Side : "";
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

        // its lamp (LampSwing.cs)
        int IShepherdLamp.Id => Id; /// <summary>Seconds of its own life: what the facts about it are timed by</summary>
        public float Clock { get; private set; } public bool LampBroken => Life.Lost("shepherd_lamp"); float lampOutT = -99f; public float LampBrokenS => LampBroken ? Mathf.Max(1e-3f, Clock - lampOutT) : 0f;
        readonly List<LampKick> kicks = new List<LampKick>(); int kickNr; public IReadOnlyList<LampKick> Kicks => kicks; public event System.Action<LampKick> LampKicked;
        /// <summary>Its lamp's neck and head (LampHead.cs)</summary>
        public readonly LampHead LampHead = new LampHead(); public float LampUp => LampHead.Up; public Vector2 LampAim => LampHead.Aim; bool planted => State == ShepherdState.Plants || State == ShepherdState.Stands || State == ShepherdState.Charges; float stillT;
        /// <summary>Its neck is up: planted, and while it stands and looks (shepherd.lamp_up_standing); on the walk, and when it pulls its staff out to come after somebody, it hangs</summary>
        bool moods => n.lampMoods > 0.5f; bool NeckUp => planted || moods && n.lampUpStanding > 0.5f && !follows && (State == ShepherdState.Pulls || State == ShepherdState.Looks && (stillT > 0.5f || LampUp > 0f));
        /// <summary>What its neck shows: its mood (NeckMood.cs)</summary>
        public NeckMood Mood => mood ?? (mood = new NeckMood(n, seed, Id)); NeckMood mood; LampMood IShepherdLamp.LampMood => moods ? Mood.Kind : LampMood.Watch; public int LampMoodOf => Mood.Who;
        bool Knows(int player) => player >= 0 && Eyes.Players.TryGetValue(player, out var k) && (!Eyes.Alone || k.Own); System.Func<int, Vector3?> where; Vector3? Where(int player) => Knows(player) ? Eyes.Players[player].At : (Vector3?)null;
        public int LampOn => NeckUp && !LampBroken && n.lampTurnDegS > 0f ? lampTo : -1; int lampTo = -1; float lampOther;
        // which player its one lamp is on: the nearest it knows of, and that one still until another has been nearer for shepherd.lamp_hold_s, or it has lost him
        void LampWho(float dt) { if (Mood.Kind == LampMood.Angry && Knows(Mood.Who)) { lampTo = Mood.Who; lampOther = 0f; return; } /* whoever hurt it */ bool has = lampTo >= 0 && Eyes.Players.TryGetValue(lampTo, out var k) && (!Eyes.Alone || k.Own); if (!has || Target == lampTo) { if (!has) lampTo = Target; lampOther = 0f; } else if ((lampOther += dt) >= n.lampHoldS) { lampTo = Target; lampOther = 0f; } }
        void Lamp(float dt)
        {
            bool dead = State == ShepherdState.Dead, works = !LampBroken && !dead; stillT = State == ShepherdState.Looks ? stillT + dt : 0f; if (!dead) LampWho(dt); var front = BodyFace.sqrMagnitude > 0.01f ? BodyFace : Face; bool up = dead ? LampUp > 0f : NeckUp, moves = n.lampTurnDegS > 0f;
            if (lampTo >= 0 && !Eyes.Players.ContainsKey(lampTo)) lampTo = -1; LampHead.Bare = Life.Lost("shepherd_hood"); if (!moods) { Mood.Off(); bool on = LampOn >= 0; LampHead.Step(dt, up, works, At, front, on, on ? Eyes.Players[lampTo].At : At, kicks, Clock, n); return; } Mood.Step(dt, LampUp > 0.5f, works, lampTo, lampTo >= 0 ? Eyes.Players[lampTo].At : At, Search.On, Search.Aim, At, front, LastSeen, where ?? (where = Where)); var pose = Mood.Pose(Clock); if (!moves) pose = default; LampHead.Step(dt, up, works, At, front, pose.On, pose.To, kicks, Clock, n, pose);
        }
        /// <summary>A round met its lamp, whole or broken: it swings away from the shot. from, at: the shooter and the place it was met. Harm is HitShepherd's</summary>
        public void KickLamp(int player, Vector3 from, Vector3 at, bool broke)
        {
            if (broke) lampOutT = Clock; if (Life.Dead) return; float hard = broke ? n.lampBreakKickX : 1f; var k = new LampKick { Shepherd = Id, Player = player, Nr = ++kickNr, T = Clock, Way = Flat.Dir(from, at), Deg = n.lampKickDeg * hard, Hard = hard }; kicks.Add(k); LampKicked?.Invoke(k);
        }
        /// <summary>On another machine: the same fact, told</summary>
        public void Told(LampKick k) { if (k.Shepherd != Id || k.Nr <= kickNr) return; kickNr = k.Nr; kicks.Add(k); LampKicked?.Invoke(k); }

        // what its view hangs on (ShepherdSigns.cs)
        int IShepherdSigns.Id => Id; public int BodyStage => Hurt; public int CoreStage => VitalRule.CoreHurt(Life, n); public float CoreBright => VitalRule.CoreBright(Life, n); public DeathWay Death { get; private set; } public float DeathT { get; private set; }
        public float BurstLeft => Death == DeathWay.Core ? Mathf.Max(0f, n.deathBurstS - DeathT) : 0f; public float WreckIn => Death == DeathWay.None ? 0f : Mathf.Max(0f, (Death == DeathWay.Core ? n.deathCoreS : n.deathBodyS) - DeathT); public bool Wrecked { get; private set; }
        public event System.Action<ShepherdSign> Shows; bool burst;
        void Show(ShepherdSignKind k, string part, int stage = 0) => Shows?.Invoke(new ShepherdSign { Shepherd = Id, Kind = k, Part = part, Stage = stage, At = At });
        void Dying(float dt)
        {
            DeathT += dt; if (Death == DeathWay.Core && !burst && DeathT >= n.deathBurstS) { burst = true; Say(PatrolEventKind.CoreBursts, At); Show(ShepherdSignKind.CoreBursts, "shepherd_core"); }
            if (!Wrecked && WreckIn <= 0f && (burst || Death == DeathWay.Body)) { Wrecked = true; Say(PatrolEventKind.Wreck, At); Show(ShepherdSignKind.Wreck, ""); }
        }
        void Die(bool core)
        {
            Death = core ? DeathWay.Core : DeathWay.Body; State = ShepherdState.Dead; Target = -1; Search.Stop(); Strike.Forget(); Eyes.Players.Clear(); LostLeft = n.swarmLostS; Wall.Break(Rollers); Say(PatrolEventKind.ShepherdDied, At);
            waking.Stop(); Show(core ? ShepherdSignKind.DiesByCore : ShepherdSignKind.DiesByBody, core ? "shepherd_core" : "shepherd_body");
        }
    }
}
