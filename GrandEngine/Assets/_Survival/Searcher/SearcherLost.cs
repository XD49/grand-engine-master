using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Searcher
{
    // SEARCHER-LOST (the director 1 Jan: dead trees may hide him, but on foot he never outruns it), behind watch.searcher_last_seen, OFF = it waits on the lost spot and searches round it.
    // ON: a trunk between for a moment (lostAfterS) is no loss. Then no wait: at full speed to where it last saw him, then on along the way he was moving, as far as he can have come, for lostS; then back to where it last saw him (he may have stopped there) and in widening turns round it, lostM wide.
    // It is never told where he is after it lost him: only the last place, the way and the pace it SAW. Each player has his own record. A flash goes as before.
    // While it searches it may see a player outside its light too (Notice; the Lead 1 Jan): in plain sight near the light, as far as the patrol's own rule lets a machine see in the dark and in fog. That is a new last seen place to fly to, never a lock.
    public sealed class SearcherLost
    {
        public static bool On;
        /// <summary>What it saw last of one player: the place, the way he moved (flat, length 1, zero = he stood), his pace, when</summary>
        public sealed class Seen { public Vector3 At, Way; public float Ms, T; }
        public readonly Dictionary<Transform, Seen> Last = new Dictionary<Transform, Seen>();
        readonly Dictionary<Transform, (Vector3 at, Vector3 vel, float s)> moves = new Dictionary<Transform, (Vector3, Vector3, float)>();
        readonly List<Transform> gone = new List<Transform>();
        readonly SearcherSettings s; enum Leg { There, Along, Round } Leg leg; Seen now; Vector3 middle, to, given; int turns; bool searching;
        public SearcherLost(SearcherSettings settings) { s = settings; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>Each frame, every living player: how he moves, from place to place over a quarter of a second: from frame to frame one long frame made it nonsense</summary>
        public void Track(List<Transform> players, float dt, float fastest)
        {
            foreach (var p in players)
            {
                var at = Flat(p.position); if (!moves.TryGetValue(p, out var m)) { moves[p] = (at, Vector3.zero, 0f); continue; }
                m.s += dt; if (m.s >= 0.25f) { var v = (at - m.at) / m.s; m = (at, v.magnitude > 2f * fastest ? Vector3.zero : v, 0f); } moves[p] = m; // put elsewhere at once: not a pace
            }
            gone.Clear(); foreach (var p in moves.Keys) if (!p || !players.Contains(p)) gone.Add(p); foreach (var p in gone) { moves.Remove(p); Last.Remove(p); }
        }
        /// <summary>It sees this player now</summary>
        public void See(Transform p, float time)
        {
            if (!Last.TryGetValue(p, out var l)) Last[p] = l = new Seen(); moves.TryGetValue(p, out var m); l.At = Flat(p.position); l.Ms = m.vel.magnitude; l.Way = l.Ms > 0.5f ? m.vel / l.Ms : Vector3.zero; l.T = time;
        }
        /// <summary>The gaze asks for the next place to search. first = it has lost him just now. null = the gaze's own search</summary>
        public Vector3? Next(Transform him, bool first, Vector3 light, float time)
        {
            if (first) { searching = false; if (!Last.TryGetValue(him, out var l)) return null; now = new Seen { At = l.At, Way = l.Way, Ms = l.Ms, T = l.T }; searching = true; leg = Leg.There; turns = 0; to = now.At; return Give(Flat(light)); }
            if (!searching) return null;
            if ((to - given).sqrMagnitude > 0.01f) return Give(given);
            if (leg == Leg.There && now.Way != Vector3.zero) { leg = Leg.Along; to = now.At + now.Way * (now.Ms * s.lostS); return Give(given); }
            if (leg != Leg.Round) { leg = Leg.Round; middle = now.At; }
            float r = s.lostM * Mathf.Sqrt(turns % 9 / 8f), a = (now.Way == Vector3.zero ? 0f : Mathf.Atan2(now.Way.x, now.Way.z)) + turns * 137.5f * Mathf.Deg2Rad; turns++; // the first one is the place itself
            to = middle + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r; return Give(given);
        }
        // the way there is given in steps of 2 m, so that a new sighting turns the light at once and not only at the end of its way
        Vector3 Give(Vector3 from) => given = Vector3.MoveTowards(from, to, 2f);
        /// <summary>It has seen this player while it searched: the new last seen place. Not a lock</summary>
        public void Notice(Transform p, float time) { See(p, time); if (!searching) return; var l = Last[p]; now = new Seen { At = l.At, Way = l.Way, Ms = l.Ms, T = l.T }; leg = Leg.There; turns = 0; to = now.At; Noticed = p; NoticedT = time; }
        /// <summary>Whom it noticed last, and when</summary>
        public Transform Noticed { get; private set; } public float NoticedT { get; private set; } = -99f;
        /// <summary>How fast the light goes: full speed, but along his way not past where he can have come by now</summary>
        public float Ms(Vector3 light, float top, float time) => searching && leg == Leg.Along && Vector3.Dot(Flat(light) - now.At, now.Way) >= now.Ms * (time - now.T) ? Mathf.Min(top, now.Ms) : top;
    }
}
