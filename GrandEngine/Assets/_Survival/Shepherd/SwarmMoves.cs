using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum BarrierKind { Natural, Stone, Wood, Metal }
    /// <summary>What stands in a roller's way. Out: flat, away from its face. Top: the world height of its top there. Piece: the game's number of a built piece, 0 = none</summary>
    public struct Barrier { public Vector3 At, Out; public float Top; public BarrierKind Kind; public int Piece; }
    /// <summary>The world as the rollers feel it; the game answers with casts, a test with sums. Machines and players are never in an answer</summary>
    public interface IRollerWorld
    {
        /// <summary>The height a body stands on at this place: the highest floor not more than `over` above at.y</summary>
        float Ground(Vector3 at, float over);
        /// <summary>The first thing in the way within `reach` m along dir that is higher than `over` above the feet</summary>
        bool Ahead(Vector3 feet, Vector3 dir, float reach, float over, out Barrier b);
        /// <summary>Spikes on a built piece. True: it broke</summary>
        bool Gnaw(int piece, float harm);
    }

    public enum RollerAct { Rolls, WindsUp, Leaps, Recovers, Climbs, ToPile, InPile, Over, Falls, Flung, /* the ball, BallMoves.cs: */ Aims, Charges, Bounces, RunsOut, Stunned, Jumps, Sits }
    public enum SwarmEventKind { WindUp, Leap, Bite, Landed, Snapped, Pile, Joined, Over, Gnaw, Broke, PileFell, Dodged, Locks, Bounced, Clash, Stopped, PushedBack, Jumps, Seated } // Snapped: it snaps onto metal. The ball: WindUp = it begins to look; Locks = the place is locked, it charges; Bounced, Clash: Harm = how fast, m/s; Stopped, PushedBack: a round of Player; Jumps, Seated: into the shield
    public struct SwarmEvent { public SwarmEventKind Kind; public int Roller, Player, Piece; public Vector3 At; public float Harm; }

    // HOW THE ROLLERS MOVE AND ATTACK. PatrolSquad says who goes where (Goal) and at whom (Prey); this moves them there and is the only one that writes At.
    //   on the level     it rolls at him; near him it winds up, leaps at where he stood THEN (a step aside saves him), and lies a moment
    //   he stands high   on wood, stone or a natural face they pile up at its foot: the height comes from the number, one joins each pile.join_s. High enough: one after another goes over.
    //                    On metal they need no pile: they snap onto it and climb
    //   he is behind it  they go round. Stuck for roller.stuck_s: they pile there too, and if it is wood their spikes eat it
    // World state: nothing in here belongs to one player; a bite names whom it met.
    public sealed partial class SwarmMoves
    {
        sealed class Mind { public RollerAct Act; public float T, Side, SideT, Stuck, Up; public Vector3 From, To, In; public int Prey; public bool Bit; public Heap Heap; public Vector3 Mark, For; public float MarkT, Best, Crowd; /* the ball */ public Vector3 V, W, EyeTo; public float Vy, Vy0, Whole, StunT, Chest, Round; public int HitBy, Turns; public RollerAct Back; public bool Made, Stiff; }
        /// <summary>One pile against one thing</summary>
        public sealed class Heap
        {
            internal readonly Pile P = new Pile(); internal readonly List<int> Waiting = new List<int>(), Joined = new List<int>(), Fell = new List<int>();
            public Vector3 Foot { get; internal set; } public Vector3 Out { get; internal set; } public float Top { get; internal set; } public int Piece { get; internal set; } public BarrierKind Kind { get; internal set; }
            internal float OverT, Idle, ApartT, Base; internal bool High;
            public int Count => P.Count;
            internal Vector3 Along => new Vector3(Out.z, 0f, -Out.x);
        }
        readonly ShepherdNumbers n; readonly IRollerWorld w; readonly Dictionary<int, Mind> minds = new Dictionary<int, Mind>(); readonly List<int> gone = new List<int>();
        /// <summary>The part of its speed the snow, a slope and the wind leave a roller here, going that way; null = all of it</summary>
        public Func<Vector3, Vector3, float> Ease;
        /// <summary>They pile up (row pile.on). Off: no pile is begun, the ones there come apart; they go round, snap onto metal and eat the wood in their way as before</summary>
        public bool Piles;
        public readonly List<Heap> Heaps = new List<Heap>(); public readonly List<SwarmEvent> Events = new List<SwarmEvent>();
        readonly Dictionary<int, int> gnawers = new Dictionary<int, int>(); int leaping;
        public SwarmMoves(ShepherdNumbers numbers, IRollerWorld world) { n = numbers; w = world; Piles = n.pileOn > 0.5f; }

        public RollerAct ActOf(int roller) => minds.TryGetValue(roller, out var m) ? m.Act : RollerAct.Rolls;
        /// <summary>0..1 through its wind-up (looks)</summary>
        public float WindOf(int roller) => minds.TryGetValue(roller, out var m) && m.Act == RollerAct.WindsUp ? 1f - m.T / Mathf.Max(n.rollerWindupS, 1e-3f) : 0f;
        public float HeightOf(Heap h) => h.P.Height(n);
        void Say(SwarmEventKind k, Roller r, int player = -1, float harm = 0f, int piece = 0) => Events.Add(new SwarmEvent { Kind = k, Roller = r?.Id ?? 0, Player = player, At = r?.At ?? default, Harm = harm, Piece = piece });

        public void Step(float dt, List<Roller> rollers, IReadOnlyList<Seen> players)
        {
            Events.Clear(); Events.AddRange(later); later.Clear(); gnawers.Clear(); leaping = 0;
            gone.Clear(); foreach (var k in minds.Keys) if (!rollers.Exists(r => r.Id == k)) gone.Add(k);
            foreach (int k in gone) { Lost(k, rollers); minds.Remove(k); }
            foreach (var r in rollers) { if (!minds.ContainsKey(r.Id)) minds[r.Id] = new Mind { Act = RollerAct.Rolls, Prey = -1, Mark = r.At, For = r.Goal, Best = float.MaxValue }; var a = minds[r.Id].Act; if (a == RollerAct.WindsUp || a == RollerAct.Leaps) leaping++; }
            if (Ball) { StepBalls(dt, rollers, players); return; } if (Marks.Count > 0) Marks.Clear();
            foreach (var r in rollers)
            {
                var m = minds[r.Id]; if (r.Under) { r.At.y = w.Ground(r.At, n.rollerOverM); m.Act = RollerAct.Rolls; continue; }
                if (r.FlungM > 0f) { Quit(m, r); m.Act = RollerAct.Flung; m.T = 0f; m.From = r.At; m.To = r.FlungWay * r.FlungM; r.FlungM = 0f; } // a charged strike of the hammer throws it: out of a pile, off a face, out of its leap
                if (m.Act >= RollerAct.Aims) { m.Act = RollerAct.Falls; m.Up = 0f; } /* the row was changed meanwhile */ if (r.State == RollerState.InWall) { Quit(m, r); r.At = Vector3.MoveTowards(r.At, r.Goal, n.rollerClimbMs * dt); m.Act = RollerAct.Rolls; m.Up = r.At.y; continue; } // the guard wall's place for it
                Do(dt, r, m, rollers, players);
                r.Busy = m.Act != RollerAct.Rolls && m.Act != RollerAct.Recovers;
            }
            for (int i = Heaps.Count - 1; i >= 0; i--) StepHeap(dt, Heaps[i], rollers);
            Apart(rollers, dt);
        }

        const float FlungS = 0.5f; // the throw itself
        static bool Find(IReadOnlyList<Seen> players, int id, out Seen s) { foreach (var p in players) if (p.Player == id && p.There) { s = p; return true; } s = default; return false; }

        void Do(float dt, Roller r, Mind m, List<Roller> all, IReadOnlyList<Seen> players)
        {
            switch (m.Act)
            {
                case RollerAct.WindsUp:
                    m.T -= dt; if (Find(players, m.Prey, out var s)) { r.Face = Flat.Toward(r.Face, Flat.Dir(r.At, s.At), 540f * dt); m.To = s.At; }
                    if (m.T > 0f) return;
                    m.From = r.At; var way = Flat.Dir(r.At, m.To); float far = Mathf.Min(Flat.Dist(r.At, m.To) + n.rollerOvershootM, n.rollerLeapM + 1f); m.To = new Vector3(r.At.x, m.To.y, r.At.z) + way * far; // through the place he stood in
                    m.Act = RollerAct.Leaps; m.T = 0f; m.Bit = false; Say(SwarmEventKind.Leap, r, m.Prey); return;
                case RollerAct.Leaps:
                {
                    float whole = Mathf.Max(0.05f, Flat.Dist(m.From, m.To) / n.rollerLeapMs); m.T += dt; float k = Mathf.Clamp01(m.T / whole); var to = Vector3.Lerp(m.From, m.To, k); to.y += Mathf.Sin(k * Mathf.PI) * n.rollerLeapUpM;
                    var step = Flat.Dir(r.At, to); float d = Flat.Dist(r.At, to); bool hitWall = d > 1e-4f && w.Ahead(r.At, step, d + n.rollerRadiusM, 0.2f, out _);
                    if (hitWall) { to.x = r.At.x; to.z = r.At.z; }
                    r.At = to;
                    if (!m.Bit) foreach (var p in players) if (p.There && Flat.Dist(r.At, p.At) < n.rollerBiteM && r.At.y + n.rollerRadiusM > p.At.y - 0.3f && r.At.y < p.At.y + p.TallM) { m.Bit = true; if (Core.Dodge.Covers(p.RolledS)) Say(SwarmEventKind.Dodged, r, p.Player); else Say(SwarmEventKind.Bite, r, p.Player, n.rollerBite); break; }
                    if (k < 1f && !hitWall) return; m.Act = RollerAct.Falls; m.Up = 0f; return;
                }
                case RollerAct.Falls:
                {
                    float g = w.Ground(r.At, 0.3f); m.Up += 12f * dt; r.At.y -= m.Up * dt; if (r.At.y > g) return;
                    r.At.y = g; Say(SwarmEventKind.Landed, r); m.Act = RollerAct.Recovers; m.T = n.rollerRecoverS; return;
                }
                case RollerAct.Flung:
                {
                    m.T += dt; float k = Mathf.Clamp01(m.T / FlungS), gone = k * (2f - k); var to = m.From + m.To * gone; to.y = Mathf.Max(m.From.y + Mathf.Sin(k * Mathf.PI) * 0.7f, w.Ground(r.At, n.rollerOverM)); var step = Flat.Dir(r.At, to); float d = Flat.Dist(r.At, to);
                    if (d > 1e-4f && w.Ahead(r.At, step, d + n.rollerRadiusM, 0.2f, out _)) { to.x = r.At.x; to.z = r.At.z; } r.At = to; if (k < 1f) return; m.Act = RollerAct.Falls; m.Up = 0f; return;
                }
                case RollerAct.Recovers: m.T -= dt; Settle(r, dt); if (m.T <= 0f) { m.Act = RollerAct.Rolls; Fresh(m, r); } return;
                case RollerAct.Climbs: // on metal, or from the top of a pile: up the face, then in over the edge
                case RollerAct.Over:
                    if (r.At.y < m.Up) { r.At.y = Mathf.Min(m.Up, r.At.y + n.rollerClimbMs * dt); return; }
                    r.At = Flat3(Vector3.MoveTowards(Level(r.At), Level(m.To), n.rollerMs * dt), r.At.y); r.Face = m.In; if (Flat.Dist(r.At, m.To) > 0.05f) return;
                    m.Act = RollerAct.Falls; m.Up = 0f; return;
                case RollerAct.InPile: if (m.Heap == null || !m.Heap.P.PlaceOf(r.Id, n, out float al, out float up)) { m.Heap = null; m.Act = RollerAct.Falls; m.Up = 0f; return; }
                    r.At = Vector3.MoveTowards(r.At, m.Heap.Foot + m.Heap.Along * al + Vector3.up * (up - n.pileUnitM * 0.5f), n.rollerClimbMs * dt); if (up < n.pileUnitM) Eat(dt, r, m.Heap.Piece); return;
                case RollerAct.ToPile:
                    if (m.Heap == null || !Heaps.Contains(m.Heap)) { m.Heap = null; m.Act = RollerAct.Rolls; Fresh(m, r); return; }
                    Roll(dt, r, m, m.Heap.Foot, n.rollerMs, false); return;
            }

            // it rolls: to its place in the wall, beside the Shepherd, or at him
            bool hunts = r.State == RollerState.Free && r.Prey >= 0; var goal = r.Goal; float flat = Flat.Dist(r.At, goal), rise = goal.y - r.At.y; bool high = hunts && rise > n.rollerOverM;
            if (!Ball && hunts && !high && flat < n.rollerLeapM && Mathf.Abs(rise) <= n.rollerOverM && leaping < n.rollerLeapMost && Find(players, r.Prey, out _) && !w.Ahead(r.At, Flat.Dir(r.At, goal), Mathf.Max(0.1f, flat - 0.3f), 0.6f, out _))
            { leaping++; m.Act = RollerAct.WindsUp; m.T = n.rollerWindupS; m.Prey = r.Prey; m.To = goal; Say(SwarmEventKind.WindUp, r, r.Prey); return; }
            bool guards = r.Guards && r.Prey < 0; // in the walking guard: it keeps pace with its slot, its eye turned out
            if (flat < (guards ? 0.05f : 0.4f) && !high) { if (guards) r.Face = Flat.Toward(r.Face, r.Look, 360f * dt); if (Ball) StandBall(dt, r, m, guards ? r.Look : Vector3.zero); else Settle(r, dt); return; }

            // stuck: something stands between, and it is no nearer than it ever was. On its way round a thing, or jostled by others, the time counts at 0.4
            if (!hunts || flat < m.Best - 0.2f || Flat.Dist(m.For, goal) > 2f) { m.Best = flat; m.For = goal; m.Stuck = 0f; }
            m.Crowd -= dt; m.MarkT += dt; if (m.MarkT >= 0.5f) { bool moved = Flat.Dist(m.Mark, r.At) > n.rollerMs * 0.5f * 0.35f, shut = w.Ahead(r.At, Flat.Dir(r.At, goal), Mathf.Max(0.1f, flat - 0.5f), n.rollerOverM, out _); m.Stuck = shut ? m.Stuck + m.MarkT * (moved || m.Crowd > 0f ? 0.4f : 1f) : 0f; m.Mark = r.At; m.MarkT = 0f; }
            if (hunts && (high ? flat < n.pileFarM : m.Stuck >= n.rollerStuckS))
            {
                var dir = Flat.Dir(r.At, goal); var near = Piles ? Near(r.At, goal, high) : null;
                if (near != null && Flat.Dist(r.At, near.Foot) < n.pileFarM) { m.Heap = near; m.Act = RollerAct.ToPile; return; }
                if (w.Ahead(r.At, dir, 1.2f, n.rollerOverM, out var b))
                {
                    if (b.Kind == BarrierKind.Metal) { Snap(r, m, b); return; }
                    if (!Piles) { if (Eat(dt, r, b.Piece)) { r.Face = Flat.Toward(r.Face, dir, 360f * dt); if (Ball) StandBall(dt, r, m, Vector3.zero); else Settle(r, dt); return; } Roll(dt, r, m, goal, n.rollerMs, high); return; }
                    var h = new Heap { Foot = Flat3(b.At + b.Out * (n.rollerRadiusM + 0.05f), w.Ground(r.At, 0.3f)), Out = b.Out, Top = b.Top, Piece = b.Piece, Kind = b.Kind, High = high }; h.Base = h.Foot.y; Heaps.Add(h); m.Heap = h; m.Act = RollerAct.ToPile; Say(SwarmEventKind.Pile, r, r.Prey, 0f, b.Piece); return;
                }
            }
            else if (hunts && w.Ahead(r.At, Flat.Dir(r.At, goal), 1.2f, n.rollerOverM, out var mb) && mb.Kind == BarrierKind.Metal) { Snap(r, m, mb); return; }
            bool there = guards && flat < 1f; var eye = r.Face; Roll(dt, r, m, goal, there ? Mathf.Min(n.rollerMs, flat * 3f) : n.rollerMs, high); if (there) r.Face = Flat.Toward(eye, r.Look, 360f * dt);
        }
        void Snap(Roller r, Mind m, in Barrier b)
        {
            m.Act = RollerAct.Climbs; m.Up = b.Top; m.In = -b.Out; r.At = Flat3(b.At + b.Out * n.rollerRadiusM, r.At.y); m.To = b.At - b.Out * 0.6f; r.Face = -b.Out; Say(SwarmEventKind.Snapped, r, r.Prey, 0f, b.Piece);
        }
        Heap Near(Vector3 at, Vector3 goal, bool high) { Heap best = null; float bd = float.MaxValue; foreach (var h in Heaps) { if (h.High != high || Flat.Dist(h.Foot, goal) > n.pileFarM) continue; float d = Flat.Dist(at, h.Foot); if (d < bd) { bd = d; best = h; } } return best; }
        static Vector3 Level(Vector3 a) => new Vector3(a.x, 0f, a.z);
        static Vector3 Flat3(Vector3 a, float y) => new Vector3(a.x, y, a.z);
        void Fresh(Mind m, Roller r) { m.Mark = r.At; m.MarkT = m.Stuck = 0f; m.Best = float.MaxValue; m.For = r.Goal; }
        void Settle(Roller r, float dt) { float g = w.Ground(r.At, n.rollerOverM); r.At.y = r.At.y > g ? Mathf.Max(g, r.At.y - 8f * dt) : Mathf.Min(g, r.At.y + 5f * dt); }

        // one step along the ground; round what is higher than it gets over
        void Roll(float dt, Roller r, Mind m, Vector3 goal, float ms, bool toFace)
        {
            if (Ball) { RollBall(dt, r, m, goal, ms); return; }
            var want = Flat.Dir(r.At, goal); float left = Flat.Dist(r.At, goal), reach = Mathf.Min(1.2f, left + 0.1f); var dir = Steer(r.At, want, reach, n.rollerOverM, m, dt, w); m.SideT -= dt;
            if (dir == Vector3.zero) { Settle(r, dt); return; }
            if (Ease != null) ms *= Ease(r.At, dir); r.Face = Flat.Toward(r.Face, dir, 360f * dt); var to = r.At + dir * Mathf.Min(left, ms * dt); r.At = new Vector3(to.x, r.At.y, to.z); Settle(r, dt);
        }
        static readonly float[] turns = { 0f, 30f, 60f, 90f, 120f, 150f };
        static Vector3 Steer(Vector3 at, Vector3 want, float reach, float over, Mind m, float dt, IRollerWorld w)
        {
            float side = m.SideT > 0f ? m.Side : 0f;
            foreach (float t in turns)
                for (int k = 0; k < (t == 0f || side != 0f ? 1 : 2); k++)
                {
                    float sg = side != 0f ? side : k == 0 ? 1f : -1f; var d = Flat.Turned(want, t * sg); if (w.Ahead(at, d, reach, over, out _)) continue;
                    if (t > 0f) { m.Side = sg; m.SideT = 1.5f; } return d;
                }
            m.Side = -m.Side; m.SideT = side != 0f ? 1.5f : 0f; return Vector3.zero; // that side is closed: the other one
        }
        /// <summary>Only a roller that knows of a player eats, and only what stands between them or under him. False: it does not eat</summary>
        bool Eat(float dt, Roller r, int piece)
        {
            if (piece == 0 || r.Prey < 0) return false; gnawers.TryGetValue(piece, out int c); if (c >= n.rollerGnawMost) return false; gnawers[piece] = c + 1; Say(SwarmEventKind.Gnaw, r, -1, n.rollerGnawS * dt, piece);
            if (!w.Gnaw(piece, n.rollerGnawS * dt)) return true; Say(SwarmEventKind.Broke, r, -1, 0f, piece);
            foreach (var h in Heaps) if (h.Piece == piece) h.Idle = float.PositiveInfinity; // what it leaned on is gone
            return true;
        }

        void StepHeap(float dt, Heap h, List<Roller> rollers)
        {
            // somebody it is for: a roller that hunts still has prey high or behind it near the foot
            bool wanted = false; if (Piles) foreach (var r in rollers) if (r.Prey >= 0 && Flat.Dist(r.Goal, h.Foot) < n.pileFarM && (!h.High || r.Goal.y > h.Base + n.rollerOverM)) { wanted = true; break; }
            h.Idle = wanted && !float.IsPositiveInfinity(h.Idle) ? 0f : h.Idle + dt;
            if (float.IsPositiveInfinity(h.Idle)) { h.Fell.Clear(); h.P.Clear(h.Fell); Drop(h, rollers); End(h, rollers); return; }
            if (h.Idle > 1f) { for (h.ApartT += dt; h.ApartT >= 0.3f && h.P.Count > 0; h.ApartT -= 0.3f) { int u = h.P.TakeLast(); Fall(u, rollers); } if (h.P.Count == 0) End(h, rollers); return; }
            h.ApartT = 0f; h.Waiting.Clear(); h.Joined.Clear();
            foreach (var r in rollers) if (minds.TryGetValue(r.Id, out var m) && m.Act == RollerAct.ToPile && m.Heap == h && Flat.Dist(r.At, h.Foot) < n.pileWaitM) h.Waiting.Add(r.Id);
            float need = h.Top - h.Base - 0.15f; // the last hand's breadth it rolls over
            if (h.P.Height(n) >= need)
            {
                h.OverT += dt; if (h.OverT < n.pileOverS) return; h.OverT = 0f; int id = h.Waiting.Count > 0 ? h.Waiting[0] : h.P.TakeLast(); if (id < 0) return; // a spare one climbs over the others; none: the top one goes and the pile is one short again
                var r = rollers.Find(x => x.Id == id); if (r == null) return; var mm = minds[id]; mm.Heap = null; mm.Act = RollerAct.Over; mm.Up = h.Top; mm.In = -h.Out; mm.To = h.Foot - h.Out * (n.rollerRadiusM + 0.65f); Say(SwarmEventKind.Over, r); return;
            }
            h.OverT = 0f; h.P.Step(dt, h.Waiting, n.pileJoinS, h.Joined); foreach (int id in h.Joined) { minds[id].Act = RollerAct.InPile; Say(SwarmEventKind.Joined, rollers.Find(x => x.Id == id)); }
        }
        void End(Heap h, List<Roller> rollers) { Heaps.Remove(h); foreach (var r in rollers) if (minds.TryGetValue(r.Id, out var m) && m.Heap == h) { m.Heap = null; if (m.Act == RollerAct.ToPile) { m.Act = RollerAct.Rolls; Fresh(m, r); } } }
        void Fall(int id, List<Roller> rollers) { if (minds.TryGetValue(id, out var m)) { m.Heap = null; m.Act = RollerAct.Falls; m.Up = 0f; } }
        void Drop(Heap h, List<Roller> rollers) { if (h.Fell.Count > 0) Events.Add(new SwarmEvent { Kind = SwarmEventKind.PileFell, At = h.Foot, Harm = h.Fell.Count }); foreach (int u in h.Fell) Fall(u, rollers); h.Fell.Clear(); }
        void Quit(Mind m, Roller r) { if (m.Heap == null) return; var h = m.Heap; m.Heap = null; if (h.P.Has(r.Id)) { h.Fell.Clear(); h.P.Remove(r.Id, h.Fell); foreach (int u in h.Fell) if (minds.TryGetValue(u, out var q)) { q.Heap = null; q.Act = RollerAct.Falls; q.Up = 0f; } h.Fell.Clear(); } }
        /// <summary>A roller is dead: if it lay in a pile, those on it fall</summary>
        void Lost(int id, List<Roller> rollers) { foreach (var h in Heaps) if (h.P.Has(id)) { h.Fell.Clear(); h.P.Remove(id, h.Fell); Drop(h, rollers); } }

        // those that roll keep a body's width from each other
        void Apart(List<Roller> rollers, float dt)
        {
            float d0 = n.rollerRadiusM * 2f;
            for (int i = 0; i < rollers.Count; i++)
            {
                var a = rollers[i]; if (!Loose(a)) continue;
                for (int j = i + 1; j < rollers.Count; j++)
                {
                    var b = rollers[j]; if (!Loose(b) || Mathf.Abs(a.At.y - b.At.y) > d0) continue; float d = Flat.Dist(a.At, b.At); if (d >= d0) continue;
                    var v = d > 1e-3f ? Flat.Dir(a.At, b.At) : Flat.Turned(Vector3.forward, a.Id * 67f); minds[a.Id].Crowd = minds[b.Id].Crowd = 0.6f; float push = Mathf.Min((d0 - d) * 0.5f, 2f * dt);
                    if (!w.Ahead(b.At, v, push + n.rollerRadiusM, 0.3f, out _)) b.At += v * push; if (!w.Ahead(a.At, -v, push + n.rollerRadiusM, 0.3f, out _)) a.At -= v * push;
                }
            }
        }
        bool Loose(Roller r) { if (r.Under || r.State == RollerState.InWall) return false; var a = ActOf(r.Id); return a == RollerAct.Rolls || a == RollerAct.Recovers || a == RollerAct.ToPile || a == RollerAct.WindsUp; }
    }
}
