using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // The sleeping shells under the snow: laid by the world's seed alone, one to a square at most, no list of places. A shell's id IS its
    // square, so it is the same for every player and after every load. Only what changed is kept: the shells that woke (Spent). World state.
    public sealed class ShellField
    {
        public struct Shell { public int Id; public Vector3 At; }
        public sealed class Woken { public float Day; public bool Alive; }
        readonly int seed; readonly ShepherdNumbers n; readonly Func<Vector3, bool> lies; readonly Func<Vector3, float> ground;
        /// <summary>To save: shell id -> the day it woke, and whether its roller lives</summary>
        public readonly Dictionary<int, Woken> Spent = new Dictionary<int, Woken>();

        /// <summary>lies: may a shell lie here (the land's answer: no water, no cliff); ground: the height there. Both may be null (flat, everywhere)</summary>
        public ShellField(int worldSeed, ShepherdNumbers numbers, Func<Vector3, bool> liesHere = null, Func<Vector3, float> groundAt = null) { seed = worldSeed; n = numbers; lies = liesHere; ground = groundAt; }

        static int IdOf(int x, int z) => unchecked(((x + 32768) << 16) | ((z + 32768) & 0xffff));
        public bool At(int x, int z, out Shell s)
        {
            s = new Shell { Id = IdOf(x, z) }; if (Roll.Share(seed, x, z, 1) >= n.shellFill) return false;
            // the middle six tenths of its square: two shells never touch
            float fx = 0.2f + 0.6f * Roll.Share(seed, x, z, 2), fz = 0.2f + 0.6f * Roll.Share(seed, x, z, 3);
            s.At = new Vector3((x + fx) * n.shellCellM, 0f, (z + fz) * n.shellCellM); if (ground != null) s.At.y = ground(s.At);
            return lies == null || lies(s.At);
        }

        /// <summary>The nearest shell that can wake, between shell.near_m and shell.far_m of the Shepherd and not by a player. With shell.endless on, when
        /// every sleeping one there is used up, a spent one whose roller is dead stands for one from deeper down (the director: "infinite swarm")</summary>
        public bool Nearest(Vector3 from, IReadOnlyList<Seen> players, float day, out Shell best)
        {
            best = default; if (Find(from, players, day, false, ref best)) return true;
            return n.shellEndless > 0.5f && Find(from, players, day, true, ref best);
        }
        bool Find(Vector3 from, IReadOnlyList<Seen> players, float day, bool again, ref Shell best)
        {
            float c = Mathf.Max(0.5f, n.shellCellM), bd = float.PositiveInfinity; bool got = false;
            int x0 = Mathf.FloorToInt((from.x - n.shellFarM) / c), x1 = Mathf.FloorToInt((from.x + n.shellFarM) / c), z0 = Mathf.FloorToInt((from.z - n.shellFarM) / c), z1 = Mathf.FloorToInt((from.z + n.shellFarM) / c);
            for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++)
            {
                if (!At(x, z, out var s)) continue; float d = Flat.Dist(s.At, from); if (d < n.shellNearM || d > n.shellFarM || d >= bd) continue;
                bool spent = Spent.TryGetValue(s.Id, out var w) && (w.Alive || day < w.Day + n.shellBackDays);
                if (spent != again || (again && w.Alive)) continue;
                bool near = false; if (players != null) foreach (var p in players) if (Flat.Dist(s.At, p.At) < n.shellFromPlayerM) { near = true; break; }
                if (near) continue;
                bd = d; best = s; got = true;
            }
            return got;
        }
        public void Wake(int id, float day) => Spent[id] = new Woken { Day = day, Alive = true };
        public void Died(int id) { if (Spent.TryGetValue(id, out var w)) w.Alive = false; }
        /// <summary>It fell back before it stood: it sleeps again</summary>
        public void Back(int id) => Spent.Remove(id);
    }

    /// <summary>A player as the game gives them. At: the feet. There: can be seen at all (not dead, not gone). RangeM: from how far a machine sees
    /// them where they stand now: today's rows patrol.sight_* (day, night or fog, forest), without the extra for a fire. TallM: as the body stands now</summary>
    public struct Seen { public int Player; public Vector3 At; public bool There; public float RangeM, TallM; }

    static class Flat
    {
        public static float Dist(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }
        public static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        public static Vector3 Turned(Vector3 d, float deg) { float a = (Yaw(d) + deg) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        public static Vector3 Toward(Vector3 d, Vector3 want, float deg) => Turned(d, Mathf.Clamp(Mathf.DeltaAngle(Yaw(d), Yaw(want)), -deg, deg));
        public static Vector3 Dir(Vector3 from, Vector3 to) { float x = to.x - from.x, z = to.z - from.z, m = Mathf.Sqrt(x * x + z * z); return m < 1e-4f ? new Vector3(0f, 0f, 1f) : new Vector3(x / m, 0f, z / m); }
    }
}
