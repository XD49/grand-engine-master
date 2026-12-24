using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // VEH-2: big solid things that move (a vehicle's hull). Machines are put out of them as they are out of a wall piece, and read this list only, so they never ask what the thing is.
    public static class SolidBodies
    {
        static readonly List<BoxCollider> all = new List<BoxCollider>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();
        public static IReadOnlyList<BoxCollider> All => all;
        public static void Add(BoxCollider b) { if (b && !all.Contains(b)) all.Add(b); }
        public static void Remove(BoxCollider b) => all.Remove(b);
    }
}
