using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>One hit on a Shepherd. Player: who shot. From: where they stood. Strength: the damage as it arrived, before any plate. Part: what it met ("shepherd_iron" = frame that nothing can hurt)</summary>
    public struct ShepherdHit { public int Shepherd, Player; public Vector3 From; public float Strength; public string Part; }

    // WHAT OTHERS MAY READ FROM A SHEPHERD (the Lead's order of 2 Jan, for the office's rollers). Names here are fixed: change what is behind them, never them.
    // World state: every machine reads the same.
    public interface IShepherdFacts
    {
        int Id { get; }
        /// <summary>Where it stands (its feet)</summary>
        Vector3 Place { get; }
        bool Dead { get; }
        /// <summary>Its staff stands in the ground and the weight still falls</summary>
        bool Hammering { get; }
        /// <summary>It can strike no blow and wake nobody any more</summary>
        bool ArmDriveBroken { get; }
        /// <summary>Each hit on it, once, when it lands</summary>
        event Action<ShepherdHit> WasHit;
    }

    /// <summary>Every Shepherd in the world now</summary>
    public static class Shepherds
    {
        static readonly List<IShepherdFacts> all = new List<IShepherdFacts>();
        public static IReadOnlyList<IShepherdFacts> All => all;
        public static void Add(IShepherdFacts s) { if (s != null && !all.Contains(s)) all.Add(s); }
        public static void Remove(IShepherdFacts s) => all.Remove(s);
        /// <summary>The nearest living one within m of a place; null = none</summary>
        public static IShepherdFacts Near(Vector3 at, float m) { IShepherdFacts best = null; foreach (var s in all) { float d = Flat.Dist(s.Place, at); if (!s.Dead && d <= m) { m = d; best = s; } } return best; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => all.Clear();
    }
}
