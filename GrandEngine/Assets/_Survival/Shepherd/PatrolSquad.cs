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
        public Vector3 At, Goal; // Goal: only in ToWall and InWall
        /// <summary>In its wind-up or leap: it is not called to the wall</summary>
        public bool Busy;
    }

    public enum ShepherdState { Walks, RaisesRail, Stands, Dead }
    public enum PatrolEventKind { RailUp, Winch, Blow, Woke, Stood, FellBack, ShepherdDied }
    public struct PatrolEvent { public PatrolEventKind Kind; public Vector3 At; public int Roller; public float Late; } // Late: how long before the end of this step it happened

    // ONE SHEPHERD AND ITS SWARM (the director 1 Jan): it patrols with 5 to 7 awake; in a fight it plants its rail, winches the hammer and drops it, and
    // each blow wakes the nearest sleeping shell, one each 2 s, to the tier's cap. All of it is the world's state; players are ids.
    public sealed class PatrolSquad
    {
        public readonly int Id; public readonly ShepherdTier Tier; public readonly EnemyLife Life; public readonly GuardWall Wall; public readonly List<Roller> Rollers = new List<Roller>();
        /// <summary>What happened in the last Step or hit, in order (sound and looks hang on these)</summary>
        public readonly List<PatrolEvent> Events = new List<PatrolEvent>();
        readonly ShepherdNumbers n; readonly EnemyKind rollerKind; readonly ShellField shells; readonly int seed; int made;
        float unseen = float.PositiveInfinity, rail, beat; bool struck;

        public Vector3 At; public ShepherdState State { get; private set; } = ShepherdState.Walks;
        /// <summary>Whom it goes for, -1 = nobody; and where it last saw them</summary>
        public int Target { get; private set; } = -1; public Vector3 LastSeen { get; private set; }
        public bool Hunts => Target >= 0;
        /// <summary>After its death the swarm stands lost this long, then attacks</summary>
        public float LostLeft { get; private set; }

        public PatrolSquad(int id, int worldSeed, Vector3 at, ShepherdTier tier, EnemyKind shepherd, EnemyKind roller, ShellField field, ShepherdNumbers numbers)
        {
            Id = id; seed = worldSeed; At = at; Tier = tier; n = numbers; rollerKind = roller; shells = field; Wall = new GuardWall(numbers);
            Life = new EnemyLife(shepherd, id * 4096, worldSeed, tier.Health);
            int walk = tier.WalkLeast + (int)(Roll.Of(worldSeed, id, 11) % (uint)(tier.WalkMost - tier.WalkLeast + 1));
            for (int i = 0; i < walk; i++)
            {
                float a = i * Mathf.PI * 2f / walk; // round it, 4 m off; the game sets them on free ground
                Add(at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 4f, false, 0);
            }
        }
        Roller Add(Vector3 at, bool woken, int shell)
        {
            int id = Id * 4096 + ++made; var r = new Roller { Id = id, At = at, Woken = woken, Shell = shell, Life = new EnemyLife(rollerKind, id, seed), State = woken ? RollerState.Rising : RollerState.Free, RiseLeft = woken ? n.shellRiseS : 0f };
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

        /// <summary>One step. players: everyone it could meet, with Visible as the game's sight rules say. othersAwake: rollers of other Shepherds that count
        /// in the same cap (0 = the cap is this Shepherd's own). day: the world's day, for the shells that come back</summary>
        public void Step(float dt, IReadOnlyList<Seen> players, float day = 0f, int othersAwake = 0)
        {
            Events.Clear();
            foreach (var r in Rollers) if (r.State == RollerState.Rising && (r.RiseLeft -= dt) <= 0f) { r.State = RollerState.Free; Events.Add(new PatrolEvent { Kind = PatrolEventKind.Stood, At = r.At, Roller = r.Id }); }
            if (State == ShepherdState.Dead) { LostLeft = Mathf.Max(0f, LostLeft - dt); return; }
            Look(dt, players); Work(dt, players, day, othersAwake);
            Wall.Step(dt, At, Life.Works("orders") > 0, Tier.Wall, Rollers, players);
        }

        void Look(float dt, IReadOnlyList<Seen> players)
        {
            float best = float.PositiveInfinity; int who = -1; Vector3 at = default;
            foreach (var p in players) if (p.Visible) { float d = Flat.Dist(p.At, At); if (d < best) { best = d; who = p.Player; at = p.At; } }
            if (who >= 0) { Target = who; LastSeen = at; unseen = 0f; return; }
            unseen += dt; if (unseen >= n.loseS) Target = -1; // silence tells him it has lost him
        }

        void Work(float dt, IReadOnlyList<Seen> players, float day, int others)
        {
            float every = WakeEvery; bool far = Hunts && Flat.Dist(LastSeen, At) > n.plantMaxM;
            if (State == ShepherdState.Walks)
            {
                if (!Hunts || (far && CanWalk)) return;
                State = ShepherdState.RaisesRail; rail = Knees < 2 || Grips < 2 ? n.railUpHurtS : n.railUpS; Events.Add(new PatrolEvent { Kind = PatrolEventKind.RailUp, At = At }); return;
            }
            if ((!Hunts || far) && CanWalk) { State = ShepherdState.Walks; beat = 0f; struck = false; return; } // the rail costs its time again
            if (State == ShepherdState.RaisesRail) { rail -= dt; if (rail > 0f) return; State = ShepherdState.Stands; dt = -rail; beat = 0f; struck = false; if (every > 0f) Events.Add(new PatrolEvent { Kind = PatrolEventKind.Winch, At = At, Late = dt }); }
            if (!Hunts || every <= 0f) { beat = 0f; struck = false; return; } // it cannot walk and sees nobody, or cannot wake: it stands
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

        /// <summary>A round met the Shepherd. from: where the shooter stands. It knows then where they are, and the wall goes up on that side</summary>
        public HitAnswer HitShepherd(int player, Vector3 from, string part, float dmg)
        {
            Events.Clear(); if (Life.Dead) return new HitAnswer { Blocked = true };
            var a = Life.Hit(player, part, dmg); if (a.Died) { Die(); return a; }
            Target = player; LastSeen = from; unseen = 0f; Wall.ShotAtShepherd(player, from, dmg); return a;
        }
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
            State = ShepherdState.Dead; Target = -1; LostLeft = n.swarmLostS; Wall.Break(Rollers); Events.Add(new PatrolEvent { Kind = PatrolEventKind.ShepherdDied, At = At });
            for (int i = Rollers.Count - 1; i >= 0; i--) if (Rollers[i].State == RollerState.Rising) { var r = Rollers[i]; shells.Back(r.Shell); Rollers.RemoveAt(i); Events.Add(new PatrolEvent { Kind = PatrolEventKind.FellBack, At = r.At, Roller = r.Id }); }
        }
    }
}
