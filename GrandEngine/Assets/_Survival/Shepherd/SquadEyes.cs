using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE SQUAD'S EYES (the director 1 Jan 2027: it fights only when it SEES a player; walls block its sight; it never searches for him).
    // Sight alone begins it: no fire light, no footstep comes in here (those belong to the searcher). Once it fights somebody it keeps them from much farther
    // (shepherd.known_day_m, known_night_m; the director 2 Jan: "the range should be far"); the far look is its own, a roller sees no farther than before, and it forgets them only when nobody saw them for shepherd.lose_s. The eyes are the rollers' irises and the
    // Shepherd's hood, never the top of its rail. What one eye sees the whole squad knows. Kept per player, by id.
    // With shepherd.sight_by_rollers 0 the Shepherd goes by its own hood alone (Own): what a roller sees sets the rollers on, and it does not know of it.
    public sealed class SquadEyes
    {
        public sealed class Known { public Vector3 At; public float Unseen; public bool Now; /* seen at the last look */ public int By; /* the roller that saw them, 0 = the Shepherd */ public bool OwnNow, Own; public float OwnUnseen; /* its own hood: sees them now, knows of them */ }
        readonly ShepherdNumbers n; readonly Func<Vector3, Vector3, bool> clear; float wait;
        /// <summary>The front cone in all, degrees. The game sets it from today's row patrol.sight_cone_deg: no second number</summary>
        public float ConeDeg = 110f;
        /// <summary>The part of its night sight the Shepherd's OWN eye has now (1 = its lamp burns). The rollers' eyes do not need the lamp</summary>
        public float HoodNightX = 1f;
        /// <summary>player id -> what the squad knows; forgotten after shepherd.lose_s without sight</summary>
        public readonly Dictionary<int, Known> Players = new Dictionary<int, Known>();
        public int Lines { get; private set; } // read-out: lines asked of the game so far (its cost)
        readonly List<int> gone = new List<int>();

        /// <summary>clear: is the straight line from an eye to a point free of ground, walls, rock and trunks (the game's answer); null = always</summary>
        public SquadEyes(ShepherdNumbers numbers, Func<Vector3, Vector3, bool> lineClear) { n = numbers; clear = lineClear; }

        public void Step(float dt, Vector3 at, Vector3 face, bool hood, List<Roller> rollers, IReadOnlyList<Seen> players)
        {
            bool mine = Alone, look = (wait -= dt) <= 0f; if (look) wait = Mathf.Max(wait + n.sightEveryS, 0f);
            foreach (var p in players)
            {
                Players.TryGetValue(p.Player, out var k); int by = 0; bool sees = look ? p.There && Any(at, face, hood, rollers, p, k != null, mine ? k != null && k.Own : k != null, out by) : p.There && k != null && k.Now;
                if (sees) { if (k == null) Players[p.Player] = k = new Known(); if (look) { k.By = by; k.OwnNow = by == 0; } if (k.OwnNow) { k.Own = true; k.OwnUnseen = 0f; } k.Now = true; k.At = p.At; k.Unseen = 0f; }
                else if (k != null) k.Now = k.OwnNow = false;
            }
            gone.Clear(); foreach (var k in Players) { if (k.Value.Now && !In(players, k.Key)) k.Value.Now = k.Value.OwnNow = false; if (!k.Value.OwnNow && k.Value.Own && (k.Value.OwnUnseen += dt) >= n.loseS) k.Value.Own = false; if (!k.Value.Now && (k.Value.Unseen += dt) >= n.loseS) gone.Add(k.Key); }
            foreach (int id in gone) Players.Remove(id);
        }
        static bool In(IReadOnlyList<Seen> players, int id) { foreach (var p in players) if (p.Player == id) return true; return false; }

        bool Any(Vector3 at, Vector3 face, bool hood, List<Roller> rollers, in Seen p, bool known, bool own, out int by)
        {
            by = 0; if (hood) { float x = p.Night ? HoodNightX : 1f; if (Sees(at, n.sightHoodM, face, p, own, x, own)) return true; }
            foreach (var r in rollers) if (!r.Under && Sees(r.At, n.sightRollerM, r.Face, p, known, 1f, false)) { by = r.Id; return true; }
            return false;
        }
        // known: one it fights already is not lost by standing beside the cone, only by distance or a blocked line (as today)
        bool Sees(Vector3 feet, float eyeM, Vector3 face, in Seen p, bool known, float x, bool far)
        {
            float d = Flat.Dist(feet, p.At); if (d > x * (far ? Mathf.Max(p.RangeM, p.Night || p.Fog ? n.knownNightM : n.knownDayM) : p.RangeM)) return false;
            if (!known && d > 0.5f && Mathf.Abs(Mathf.DeltaAngle(Flat.Yaw(face), Flat.Yaw(Flat.Dir(feet, p.At)))) > ConeDeg * 0.5f) return false;
            if (clear == null) return true; var eye = feet + Vector3.up * eyeM; Lines++;
            if (clear(eye, p.At + Vector3.up * (p.TallM * n.sightChestShare))) return true;
            Lines++; return clear(eye, p.At + Vector3.up * (p.TallM * n.sightHeadShare)); // over a low wall his head is enough
        }

        /// <summary>It goes by its own hood alone</summary>
        public bool Alone => n.sightByRollers < 0.5f;
        /// <summary>The nearest player one of its eyes sees now</summary>
        public bool NearestSeen(Vector3 from, out Vector3 at)
        {
            float best = float.PositiveInfinity; at = default; foreach (var k in Players) if (Alone ? k.Value.OwnNow : k.Value.Now) { float d = Flat.Dist(k.Value.At, from); if (d < best) { best = d; at = k.Value.At; } } return best < float.PositiveInfinity;
        }
        /// <summary>The nearest player the squad knows of, -1 = none. own: only those its own hood knows of</summary>
        public int Nearest(Vector3 from, out Vector3 at, bool own = false)
        {
            int who = -1; float best = float.PositiveInfinity; at = default;
            foreach (var k in Players) { if (own && !k.Value.Own) continue; float d = Flat.Dist(k.Value.At, from); if (d < best || (d == best && k.Key < who)) { best = d; who = k.Key; at = k.Value.At; } }
            return who;
        }
    }

    // THE WANDER: from point to point round the place it was made at, a stand and a look round at each. The points come from the seed, its id
    // and the number of the leg alone: no player, no fire and no building is asked, so it can never be drawn to one. To save: Home and Leg.
    public sealed class Wander
    {
        readonly int seed, id; readonly ShepherdNumbers n; readonly Func<Vector3, Vector3, bool> way; float left;
        public Vector3 Home; public int Leg; /// <summary>How long the way found really is, m (round things); null = straight</summary>
        public Func<float> WayM; public Vector3 To { get; private set; } public bool Walks { get; private set; }
        /// <summary>way: can it walk straight from here to there (the land's answer: no water, no cliff, nothing built in between); null = always</summary>
        public Wander(int worldSeed, int squad, Vector3 home, ShepherdNumbers numbers, Func<Vector3, Vector3, bool> wayFree) { seed = worldSeed; id = squad; Home = home; n = numbers; way = wayFree; left = 0f; }

        /// <summary>Stand here for so long, then go on</summary>
        public void Stand(float s) { Walks = false; left = s; }
        /// <summary>Straight to a place, if there is a way (a check's order)</summary>
        public bool Go(Vector3 at, Vector3 to, float seconds) { if (way != null && !way(at, to)) { Stand(StandS); return false; } To = to; Walks = true; left = seconds; return true; }
        /// <summary>It gives the way up after so long</summary>
        public void Limit(float seconds) => left = seconds;
        float StandS => Mathf.Lerp(n.wanderStandLeastS, n.wanderStandMostS, Roll.Share(seed, id, Leg, 23));
        public void Step(float dt, Vector3 at, float speed)
        {
            left -= dt;
            if (Walks) { if (Flat.Dist(at, To) <= n.wanderArriveM || left <= 0f) Stand(StandS); return; } // there, or something held it up too long
            if (left > 0f || speed <= 0f) return; Leg++;
            for (int k = 0; k < 16; k++)
            {
                float a = Roll.Share(seed, id, Leg, 100 + k) * Mathf.PI * 2f, m = Mathf.Lerp(n.wanderLegLeastM, n.wanderLegMostM, Roll.Share(seed, id, Leg, 200 + k));
                var to = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * m;
                if (Flat.Dist(to, Home) > n.wanderHomeM && Flat.Dist(to, Home) >= Flat.Dist(at, Home)) continue; // carried out past its ground: only legs that lead back
                if (way != null && !way(at, to)) continue;
                To = to; Walks = true; left = (WayM != null ? WayM() * 2.5f : m) / speed + n.wanderGiveUpS; return; // snow, slope and wind slow it
            }
            Stand(Mathf.Max(StandS, 1f)); // no way from here now: it stands and tries again
        }
    }
}
