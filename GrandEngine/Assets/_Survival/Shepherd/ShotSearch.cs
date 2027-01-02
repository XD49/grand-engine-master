using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum SearchPhase { None, Turns, Goes, Looks } // Turns: the hood alone comes round, slowly: its tell

    // SHOT ENOUGH, IT COMES TO LOOK (the director 2 Jan: "if only small amount of damage. It wont turn. But if it exceed something ... it search", "it doesnt
    // matter who shot. It the total number of anyone shot"). The harm of ALL shooters in the last shepherd.search_hit_s is added up; over shepherd.search_hit, or
    // at once when a plate or a drive is lost, its hood turns slowly to where the last shot came from, then it walks there at its own pace and looks round.
    // It knows a place, never a player: it fights only what one of its eyes sees. Nobody found: it gives up and wanders. World state; no player is kept.
    public sealed class ShotSearch
    {
        readonly ShepherdNumbers n; readonly int seed, id; readonly Queue<(float at, float dmg)> hits = new Queue<(float, float)>(); float clock, sum, t, left; bool there; int places;
        public SearchPhase Phase { get; private set; } public bool On => Phase != SearchPhase.None;
        /// <summary>Where the last shot came from, and what it goes by now</summary>
        public Vector3 Source { get; private set; } public Vector3 Aim { get; private set; }
        /// <summary>The harm that still counts</summary>
        public float Sum => sum; public int Times; /// <summary>The last shot made it begin</summary>
        public bool Began { get; private set; }
        public ShotSearch(ShepherdNumbers numbers, int worldSeed, int squad) { n = numbers; seed = worldSeed; id = squad; }

        /// <summary>It was hurt. lost: a plate or a drive went with it. busy: it fights somebody it sees. True: it begins to look now</summary>
        public bool Hurt(Vector3 from, float dmg, bool lost, bool busy)
        {
            Began = false; hits.Enqueue((clock, dmg)); sum += dmg; if (busy) return false;
            if (On) { Source = from; if (Flat.Dist(from, Aim) > Mathf.Max(1f, n.searchM * 0.5f)) Turn(from); else if (there) left = n.searchS; return false; } // from elsewhere now: it looks there
            if (!lost && sum < n.searchHit) return false; Times++; places = 0; Source = from; Turn(from); return Began = true;
        }
        void Turn(Vector3 to) { Aim = to; Phase = SearchPhase.Turns; t = 0f; there = false; left = n.searchS; }
        public void Stop() { Phase = SearchPhase.None; hits.Clear(); sum = 0f; }

        /// <summary>One step. True: it gives up now. walk: m/s, 0 = it cannot</summary>
        public bool Step(float dt, Vector3 at, Vector3 face, Wander path, float walk)
        {
            clock += dt; while (hits.Count > 0 && hits.Peek().at < clock - n.searchHitS) sum -= hits.Dequeue().dmg; if (hits.Count == 0) sum = 0f; if (!On) return false;
            if (there && (left -= dt) <= 0f) { Stop(); return true; }
            switch (Phase)
            {
                case SearchPhase.Turns: if (Vector3.Angle(face, Flat.Dir(at, Aim)) > 8f) break; if ((t += dt) >= n.searchHoldS) Go(at, path, walk, Aim); break;
                case SearchPhase.Goes: path.Step(dt, at, walk); if (!path.Walks) { Phase = SearchPhase.Looks; t = 0f; there = true; } break; // there, or no way on
                case SearchPhase.Looks:
                    if ((t += dt) < n.searchLookS || walk <= 0f) break; t = 0f;
                    for (int k = 0; k < 6; k++) { float a = Roll.Share(seed, id, Times * 64 + places, 300 + k) * Mathf.PI * 2f, m = n.searchM * Mathf.Lerp(0.5f, 1f, Roll.Share(seed, id, Times * 64 + places, 310 + k)); if (path.Go(at, Aim + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * m, left)) { Phase = SearchPhase.Goes; break; } }
                    places++; break;
            }
            return false;
        }
        // as near as there is a way; none at all: it stands and looks that way
        void Go(Vector3 at, Wander path, float walk, Vector3 to)
        {
            if (walk > 0f) foreach (float u in Shares) { var p = Vector3.Lerp(at, to, u); if (Flat.Dist(at, p) > n.wanderArriveM && path.Go(at, p, 9999f)) { path.Limit((path.WayM != null ? path.WayM() * 2.5f : Flat.Dist(at, p)) / walk + n.wanderGiveUpS); Phase = SearchPhase.Goes; return; } }
            path.Stand(9999f); Phase = SearchPhase.Looks; t = 0f; there = true;
        }
        static readonly float[] Shares = { 1f, 0.75f, 0.5f, 0.25f };
    }
}
