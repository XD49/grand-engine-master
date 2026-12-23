using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // VEH-2: where home is. The game has no such rule yet, so this is the smallest one: a circle on the ground that somebody puts down. What makes a place home in the game is not decided;
    // whatever it will be only has to add its circle here, and everything that works only at home asks this list.
    public sealed class HomeArea { public string Name = "home"; public Vector3 At; public float RadiusM = 15f; }
    public static class HomeAreas
    {
        static readonly List<HomeArea> all = new List<HomeArea>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();
        public static int Count => all.Count;
        public static void Add(HomeArea h) { if (!all.Contains(h)) all.Add(h); }
        public static void Remove(HomeArea h) => all.Remove(h);
        /// <summary>Inside one? If not, the nearest and how far its edge is, m (null: there is no home at all)</summary>
        public static bool Inside(Vector3 p, out HomeArea nearest, out float toEdge)
        {
            nearest = null;
            toEdge = float.MaxValue;
            foreach (var h in all)
            {
                float d = new Vector2(p.x - h.At.x, p.z - h.At.z).magnitude - h.RadiusM;
                if (d < toEdge) { toEdge = d; nearest = h; }
            }
            return nearest != null && toEdge <= 0f;
        }
    }
}
