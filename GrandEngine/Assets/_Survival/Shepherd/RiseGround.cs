using System;
using System.Collections.Generic;
using UnityEngine;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("GE.Survival.ShepherdPlay")]

namespace GE.Survival.Shepherd
{
    // WHERE A ROLLER COMES UP (the director 1 Jan: "i think roller need to come up from plain ground. Because we wont have it hide in plain sight
    // like that"). Nothing lies about and nothing is placed: at a blow a place is picked near the Shepherd, the snow there swells for
    // rise.bulge_s, then the roller bursts out. The pick comes from the seed, the Shepherd's id and its count of picks, so it is the same on every machine.
    public sealed class RiseGround
    {
        readonly int seed; readonly ShepherdNumbers n; readonly Func<Vector3, bool> open; readonly Func<Vector3, float> ground;
        /// <summary>openGround: may one come up here (the game's answer: bare ground or snow under the sky; no water, cliff, rock or trunk, nothing built
        /// on it, no floor and no roof over it); groundAt: the height there. Both may be null (flat, everywhere)</summary>
        public RiseGround(int worldSeed, ShepherdNumbers numbers, Func<Vector3, bool> openGround = null, Func<Vector3, float> groundAt = null) { seed = worldSeed; n = numbers; open = openGround; ground = groundAt; }

        /// <summary>A place between rise.near_m and rise.far_m of the Shepherd. way: nothing built between it and the Shepherd, so none comes up behind
        /// somebody's wall. players: all of them, seen or not. False: no good place, the blow wakes nobody</summary>
        public bool Pick(int squad, int turn, Vector3 from, IReadOnlyList<Seen> players, List<Roller> rollers, Roller self, Func<Vector3, Vector3, bool> way, out Vector3 at)
        {
            float lo = Mathf.Min(n.riseNearM, n.riseFarM), hi = Mathf.Max(n.riseNearM, n.riseFarM); at = from;
            for (int k = 0; k < n.riseTries; k++)
            {
                float a = Roll.Share(seed, squad, turn, 1000 + k) * Mathf.PI * 2f, m = Mathf.Sqrt(Mathf.Lerp(lo * lo, hi * hi, Roll.Share(seed, squad, turn, 2000 + k))); // evenly over the ring
                at = from + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * m; if (ground != null) at.y = ground(at);
                if (!Clear(at, players, n.riseFromPlayerM) || (way != null && !way(from, at))) continue;
                bool taken = false; foreach (var r in rollers) if (r != self && Flat.Dist(r.At, at) < n.riseApartM) { taken = true; break; }
                if (!taken) return true;
            }
            return false;
        }
        /// <summary>Asked again as it bursts: nobody stepped on the bulge and nothing was built there meanwhile</summary>
        public bool StillClear(Vector3 at, IReadOnlyList<Seen> players) => Clear(at, players, n.riseUnderM);
        bool Clear(Vector3 at, IReadOnlyList<Seen> players, float m)
        {
            if (players != null) foreach (var p in players) if (Flat.Dist(at, p.At) < m) return false;
            return open == null || open(at);
        }
    }

    /// <summary>A player as the game gives them. At: the feet. There: can be seen at all (not dead, not gone). RangeM: from how far a machine sees
    /// them where they stand now: today's rows patrol.sight_* (day, night or fog, forest), without the extra for a fire. TallM: as the body stands now</summary>
    public struct Seen { public int Player; public Vector3 At; public bool There; public float RangeM, TallM; /// <summary>RangeM is the night's number (dark, not snowfall): the Shepherd's own eye needs its lamp then</summary>
        public bool Night; /// <summary>Fog or thick snowfall lies between: it keeps nobody farther than at night</summary>
        public bool Fog;
        /// <summary>s since he pressed his roll, at the end of this step (Core's Dodge.Since): in its safe window no attack hurts him. How low he lies changes nothing</summary>
        float rolled1; public float RolledS { get => rolled1 > 0f ? rolled1 - 1f : Core.Dodge.Never; set => rolled1 = value + 1f; } /* one nobody asked about has not rolled (kept as s + 1, so an empty one says Never) */
    }

    static class Flat
    {
        public static float Dist(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }
        public static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        public static Vector3 Turned(Vector3 d, float deg) { float a = (Yaw(d) + deg) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        public static Vector3 Toward(Vector3 d, Vector3 want, float deg) => Turned(d, Mathf.Clamp(Mathf.DeltaAngle(Yaw(d), Yaw(want)), -deg, deg));
        public static Vector3 Dir(Vector3 from, Vector3 to) { float x = to.x - from.x, z = to.z - from.z, m = Mathf.Sqrt(x * x + z * z); return m < 1e-4f ? new Vector3(0f, 0f, 1f) : new Vector3(x / m, 0f, z / m); }
    }
}
