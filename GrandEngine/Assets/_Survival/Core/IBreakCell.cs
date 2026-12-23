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

    // FLOOR-1 (Lead 12-20 grant): a wall cell with a floor on its top. The rule: the swarm does not climb a capped top, it gnaws it
    public interface ICapped { bool Capped { get; } }

    // the live wall cells: Register in OnEnable, Unregister in OnDisable. Version bumps on every change so the flow map knows to rebuild.
    public static class BreakCells
    {
        static readonly List<IBreakCell> all = new List<IBreakCell>();
        public static IReadOnlyList<IBreakCell> All => all;
        public static int Version { get; private set; }
        public static void Register(IBreakCell c) { if (c != null && !all.Contains(c)) { all.Add(c); Version++; } }
        public static void Unregister(IBreakCell c) { if (all.Remove(c)) Version++; }
        public static void Changed() => Version++; // a cell broke or was rebuilt (Blocking flipped)

        // GRID-2 (Lead 12-19): the wall's height where a body stands. Walls are stacked pieces, 1 m a piece. PiecesHigh = how many
        // standing pieces rise unbroken from the ground in the cell at this world point (0 = none); top = the highest of them.
        // A gap (a window's empty middle, a broken piece) ends the count: a piece hanging above a gap does not add to it.
        static readonly List<IWallStack> stacks = new List<IWallStack>();
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { all.Clear(); stacks.Clear(); Version = 0; }
        public static void RegisterStack(IWallStack s) { if (s != null && !stacks.Contains(s)) stacks.Add(s); }
        public static void UnregisterStack(IWallStack s) => stacks.Remove(s);
        public static int PiecesHigh(Vector3 world) => PiecesHigh(world, out _);
        public static int PiecesHigh(Vector3 world, out IBreakCell top)
        {
            top = null; int best = 0;
            foreach (var s in stacks) { int n = s.PiecesHigh(world, out var t); if (n > best) { best = n; top = t; } }
            return best;
        }
    }

    // whoever builds walls answers the height query (GridBuild); registered in BreakCells
    public interface IWallStack
    {
        int PiecesHigh(Vector3 world, out IBreakCell top);
    }
}
