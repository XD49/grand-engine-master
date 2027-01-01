using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum RollerState { Rising, Free, ToWall, InWall }

    /// <summary>One roller of a Shepherd's swarm. The game moves the body and writes At and Busy; the rules write State and Goal</summary>
    public sealed class Roller
    {
        public int Id, Shell; public EnemyLife Life; public RollerState State; public float RiseLeft;
        /// <summary>Woken in a fight: it drops nothing and leaves no body. Those the patrol walked with do drop</summary>
        public bool Woken; public bool Drops => !Woken;
        public Vector3 At, Goal; // Goal: where it is to go now: its place in the wall, where its prey was last SEEN, or its place beside the walking Shepherd
        /// <summary>The way its eye looks; the game writes it from the body</summary>
        public Vector3 Face;
        /// <summary>The player it attacks, -1 = nobody. It runs to Goal, never to where the player truly is once out of sight</summary>
        public int Prey = -1;
        /// <summary>In its wind-up or leap: it is not called to the wall</summary>
        public bool Busy;
    }

    public enum ShepherdState { Walks, Looks, RaisesRail, Stands, Dead } // Looks: it stands without a fight and looks round
    public enum PatrolEventKind { RailUp, Winch, Blow, Woke, Stood, FellBack, ShepherdDied }
    public struct PatrolEvent { public PatrolEventKind Kind; public Vector3 At; public int Roller; public float Late; } // Late: how long before the end of this step it happened

    // ONE SHEPHERD AND ITS SWARM (the director 1 Jan): it patrols with 5 to 7 awake; in a fight it plants its rail, winches the hammer and drops it, and
    // each blow wakes the nearest sleeping shell, one each 2 s, to the tier's cap. All of it is the world's state; players are ids.
    // It WANDERS and does not hunt (the director 1 Jan): it never walks at a player or at a building. One of its eyes sees a player: it plants where it
    // stands and fights. Nobody seen for shepherd.lose_s: it stands a while (shepherd.lost_stand_s) and wanders on.
    public sealed class PatrolSquad
    {
        public readonly int Id; public readonly ShepherdTier Tier; public readonly EnemyLife Life; public readonly GuardWall Wall; public readonly List<Roller> Rollers = new List<Roller>();
        /// <summary>What happened in the last Step or hit, in order (sound and looks hang on these)</summary>
        public readonly List<PatrolEvent> Events = new List<PatrolEvent>();
        readonly ShepherdNumbers n; readonly EnemyKind rollerKind; readonly ShellField shells; readonly int seed; int made;
        float rail, beat, hitLook, sweepT; bool struck; Vector3 hitWay, sweepMid;
        public readonly SquadEyes Eyes; public readonly Wander Path;

        public Vector3 At; public ShepherdState State { get; private set; } = ShepherdState.Looks;
        /// <summary>The way its hood looks, turned by the rules</summary>
        public Vector3 Face { get; private set; } = Vector3.forward;
        /// <summary>Whom it goes for, -1 = nobody; and where it last saw them</summary>
        public int Target { get; private set; } = -1; public Vector3 LastSeen { get; private set; }
        public bool Fights => Target >= 0;
        /// <summary>After its death the swarm stands lost this long, then attacks</summary>
        public float LostLeft { get; private set; }

        public PatrolSquad(int id, int worldSeed, Vector3 at, ShepherdTier tier, EnemyKind shepherd, EnemyKind roller, ShellField field, ShepherdNumbers numbers,
            System.Func<Vector3, Vector3, bool> lineClear = null, System.Func<Vector3, Vector3, bool> wayFree = null)
        {
            Id = id; seed = worldSeed; At = at; Tier = tier; n = numbers; rollerKind = roller; shells = field; Wall = new GuardWall(numbers); Eyes = new SquadEyes(numbers, lineClear); Path = new Wander(worldSeed, id, at, numbers, wayFree);
            float look = Roll.Share(worldSeed, id, 12) * Mathf.PI * 2f; Face = sweepMid = new Vector3(Mathf.Sin(look), 0f, Mathf.Cos(look));
            Life = new EnemyLife(shepherd, id * 4096, worldSeed, tier.Health);
            int walk = tier.WalkLeast + (int)(Roll.Of(worldSeed, id, 11) % (uint)(tier.WalkMost - tier.WalkLeast + 1));
            for (int i = 0; i < walk; i++)
            {
                var o = Beside(i, walk); var r = Add(at + o, false, 0); r.Face = o.normalized; // round it, 4 m off; the game sets them on free ground
            }
        }
        static Vector3 Beside(int i, int all) { float a = i * Mathf.PI * 2f / Mathf.Max(1, all); return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 4f; }
        Roller Add(Vector3 at, bool woken, int shell)
        {
            int id = Id * 4096 + ++made; var r = new Roller { Id = id, At = at, Goal = at, Face = Flat.Dir(At, at), Woken = woken, Shell = shell, Life = new EnemyLife(rollerKind, id, seed), State = woken ? RollerState.Rising : RollerState.Free, RiseLeft = woken ? n.shellRiseS : 0f };
            Rollers.Add(r); return r;
        }

        int Knees => Life.Works("knee"); int Grips => Life.Works("grip");
        /// <summary>Seconds from blow to blow; 0 = it can wake nobody any more: the hammer catch or both arms are gone, or the hoist motor is (shepherd.hoist_broken_wake_s 0)</summary>
        public float WakeEvery
        {
            get
            {
                if (Life.Dead || Life.Works("hammer") == 0 || Grips == 0) return 0f;
                if (Life.Works("hoist") > 0) return Tier.WakeS;
                return n.hoistBrokenWakeS > 0f && Grips >= 2 ? n.hoistBrokenWakeS : 0f; // by hand, if he ever wants that: it needs both arms
            }
        }
        public float WalkSpeed => State != ShepherdState.Walks || Life.Works("walk") == 0 || Knees == 0 ? 0f : n.walkMs * (Knees == 1 ? 0.5f : 1f);
        bool CanWalk => Life.Works("walk") > 0 && Knees > 0;

        /// <summary>One step. players: everyone it could meet, seen or not (the squad looks for itself). othersAwake: rollers of other Shepherds that count
        /// in the same cap (0 = the cap is this Shepherd's own). day: the world's day, for the shells that come back</summary>
        public void Step(float dt, IReadOnlyList<Seen> players, float day = 0f, int othersAwake = 0)
        {
            Events.Clear();
            foreach (var r in Rollers) if (r.State == RollerState.Rising && (r.RiseLeft -= dt) <= 0f) { r.State = RollerState.Free; Events.Add(new PatrolEvent { Kind = PatrolEventKind.Stood, At = r.At, Roller = r.Id }); }
            bool dead = State == ShepherdState.Dead;
            if (dead && LostLeft > 0f) { LostLeft = Mathf.Max(0f, LostLeft - dt); foreach (var r in Rollers) { r.Prey = -1; r.Goal = r.At; } return; }
            Eyes.Step(dt, At, Face, !dead, Rollers, players); Target = Eyes.Nearest(At, out var at); if (Target >= 0) LastSeen = at;
            if (!dead) { Work(dt, players, day, othersAwake); Turn(dt); Wall.Step(dt, At, Life.Works("orders") > 0, Tier.Wall, Rollers, players); }
            Send();
        }

        // every free roller: at the nearest player the squad knows of, to where they were last seen; nobody known: back beside the Shepherd
        void Send()
        {
            int i = 0; foreach (var r in Rollers)
            {
                int place = i++; if (r.State != RollerState.Free) { r.Prey = -1; if (r.State == RollerState.Rising) r.Goal = r.At; continue; }
                r.Prey = Eyes.Nearest(r.At, out var at); r.Goal = r.Prey >= 0 ? at : State == ShepherdState.Dead ? r.At : At + Beside(place, Rollers.Count);
            }
        }

        // the hood: at whom it fights; else the way the last hit came from; else the way it walks; standing, it sweeps
        void Turn(float dt)
        {
            hitLook = Mathf.Max(0f, hitLook - dt); Vector3 want;
            if (Fights) want = Flat.Dir(At, LastSeen); else if (hitLook > 0f) want = hitWay; else if (State == ShepherdState.Walks) want = Flat.Dir(At, Path.To);
            else { sweepT += dt; want = Flat.Turned(sweepMid, n.wanderLookDeg * Mathf.Sin(sweepT * 0.9f)); }
            if (Fights || hitLook > 0f || State == ShepherdState.Walks) { sweepMid = want; sweepT = 0f; }
            Face = Flat.Toward(Face, want, n.turnDegS * dt);
        }

        void Work(float dt, IReadOnlyList<Seen> players, float day, int others)
        {
            float every = WakeEvery;
            if (State == ShepherdState.Walks || State == ShepherdState.Looks)
            {
                if (!Fights) { Path.Step(dt, At, CanWalk ? n.walkMs * (Knees == 1 ? 0.5f : 1f) : 0f); State = Path.Walks && CanWalk ? ShepherdState.Walks : ShepherdState.Looks; return; }
                State = ShepherdState.RaisesRail; rail = Knees < 2 || Grips < 2 ? n.railUpHurtS : n.railUpS; Events.Add(new PatrolEvent { Kind = PatrolEventKind.RailUp, At = At }); return;
            }
            if (!Fights) { State = ShepherdState.Looks; Path.Stand(n.lostStandS); beat = 0f; struck = false; return; } // the rail costs its time again
            if (State == ShepherdState.RaisesRail) { rail -= dt; if (rail > 0f) return; State = ShepherdState.Stands; dt = -rail; beat = 0f; struck = false; if (every > 0f) Events.Add(new PatrolEvent { Kind = PatrolEventKind.Winch, At = At, Late = dt }); }
            if (every <= 0f) { beat = 0f; struck = false; return; } // it can wake nobody: it stands
            float winch = Mathf.Min(n.winchS, every * 0.6f); beat += dt; // a fast tier winches faster
            while (true)
            {
                if (!struck && beat >= winch) { struck = true; Blow(players, day, others, beat - winch); }
                if (beat < every) break; beat -= every; struck = false; Events.Add(new PatrolEvent { Kind = PatrolEventKind.Winch, At = At, Late = beat });
            }
        }

        void Blow(IReadOnlyList<Seen> players, float day, int others, float late)
        {
            Events.Add(new PatrolEvent { Kind = PatrolEventKind.Blow, At = At, Late = late });
            if (Rollers.Count + others >= Tier.Cap || !shells.Nearest(At, players, day, out var s)) return; // the field is full or no shell lies there: the hammer falls for nothing
            shells.Wake(s.Id, day); var r = Add(s.At, true, s.Id); r.RiseLeft -= late; Events.Add(new PatrolEvent { Kind = PatrolEventKind.Woke, At = s.At, Roller = r.Id, Late = late });
        }

        /// <summary>A round met the Shepherd. from: where the shooter stands. It does not know them by that: it looks that way, and the wall goes up on that side</summary>
        public HitAnswer HitShepherd(int player, Vector3 from, string part, float dmg)
        {
            Events.Clear(); if (Life.Dead) return new HitAnswer { Blocked = true };
            var a = Life.Hit(player, part, dmg); if (a.Died) { Die(); return a; }
            LookAt(from); Wall.ShotAtShepherd(player, from, dmg); return a;
        }
        void LookAt(Vector3 from) { if (n.hitLookS <= 0f) return; hitWay = Flat.Dir(At, from); hitLook = n.hitLookS; }
        /// <summary>A round met a roller. One that still rises is soft: every hit counts as its core's. Dead: it leaves the list (ask drops before, by the roller)</summary>
        public HitAnswer HitRoller(int player, int id, string part, float dmg, out Roller hit, out int fell)
        {
            fell = 0; hit = Rollers.Find(r => r.Id == id); if (hit == null) return new HitAnswer { Blocked = true };
            var a = hit.Life.Hit(player, hit.State == RollerState.Rising ? hit.Life.Kind.CorePart.Id : part, dmg); if (hit.State == RollerState.InWall) Wall.ShotAtWall();
            if (!a.Died) return a;
            Rollers.Remove(hit); if (hit.Woken) shells.Died(hit.Shell); fell = Wall.Lost(id, Rollers); return a;
        }

        void Die()
        {
            State = ShepherdState.Dead; Target = -1; Eyes.Players.Clear(); LostLeft = n.swarmLostS; Wall.Break(Rollers); Events.Add(new PatrolEvent { Kind = PatrolEventKind.ShepherdDied, At = At });
            for (int i = Rollers.Count - 1; i >= 0; i--) if (Rollers[i].State == RollerState.Rising) { var r = Rollers[i]; shells.Back(r.Shell); Rollers.RemoveAt(i); Events.Add(new PatrolEvent { Kind = PatrolEventKind.FellBack, At = r.At, Roller = r.Id }); }
        }
    }
}
