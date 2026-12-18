using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // SWARM-1 (Lead 12-19): one wall cell enemies can gnaw or smash. Walls (Coder 2's build) implement it and register in BreakCells;
    // the swarm's flow map treats a Blocking cell as solid (costly to path through: it gnaws it) and calls Damage when it chews or charges.
    public interface IBreakCell
    {
        void Damage(float d);
        bool Blocking { get; }  // still standing (false once broken)
        Bounds Bounds { get; }  // world bounds, for the flow map's grid
    }

    // the live wall cells: Register in OnEnable, Unregister in OnDisable. Version bumps on every change so the flow map knows to rebuild.
    public static class BreakCells
    {
        static readonly List<IBreakCell> all = new List<IBreakCell>();
        public static IReadOnlyList<IBreakCell> All => all;
        public static int Version { get; private set; }
        public static void Register(IBreakCell c) { if (c != null && !all.Contains(c)) { all.Add(c); Version++; } }
        public static void Unregister(IBreakCell c) { if (all.Remove(c)) Version++; }
        public static void Changed() => Version++; // a cell broke or was rebuilt (Blocking flipped)
    }
}
