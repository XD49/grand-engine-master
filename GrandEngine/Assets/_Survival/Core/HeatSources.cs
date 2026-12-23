using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // VEH-2: everything that gives off heat machines can notice: burning wood, a running engine, whatever comes next. A machine reads this list and nothing else,
    // so it never asks what the thing is, only where it is and from how far it is noticed.
    public interface IHeatSource
    {
        /// <summary>Its nearest hot place, seen from here</summary>
        Vector3 HotPlace(Vector3 from);
        /// <summary>Noticed from this far, m. 0 = a small open fire: the machine's own number for that counts</summary>
        float NoticeM { get; }
    }
    /// <summary>Something that has heat sources: asked a few times a second for the ones that are hot now</summary>
    public interface IHeatGiver { void HotNow(List<IHeatSource> into); }

    public static class HeatSources
    {
        static readonly List<IHeatGiver> givers = new List<IHeatGiver>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => givers.Clear();
        public static int Givers => givers.Count;
        public static void Add(IHeatGiver g) { if (!givers.Contains(g)) givers.Add(g); }
        public static void Remove(IHeatGiver g) => givers.Remove(g);
        public static void HotNow(List<IHeatSource> into)
        {
            into.Clear();
            foreach (var g in givers) g.HotNow(into);
        }
    }
}
