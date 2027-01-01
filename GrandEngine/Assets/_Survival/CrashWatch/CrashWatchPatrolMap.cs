using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // PATROL-MAP-1 (enemy.patrol_map_stays, OFF; the Lead 1 January). Every 5 s the patrol counts the wreck's solids, and another number threw the machines' whole map away: 260 ms in one frame as he came home,
    // 105 ms as he left. The number changed because of the wreck's burnt trees that still stand: they are the axe's, and the axe's trees are hidden while the fine ground under them is gone (WoodFireFreeze,
    // TreesInWindow; about 316 m out, back at about 245 m). The map was so read twice at the worst moment: without its ground as he left, and with a part of it as he came back.
    public sealed partial class CrashWatchPatrol
    {
        public static bool MapStays;
        // what the map was read with, each solid and its box; and what is there at this count
        readonly Dictionary<Collider, Bounds> wreckHas = new Dictionary<Collider, Bounds>(), wreckNow = new Dictionary<Collider, Bounds>();
        /// <summary>gates: burnt trees of the wreck that were only hidden at the last count</summary>
        public int TreesOnlyHidden { get; private set; }
        void WreckKnown() { wreckHas.Clear(); foreach (var kv in wreckNow) wreckHas[kv.Key] = kv.Value; }

        /// <summary>a burnt tree that is on the map and is only hidden now is still there. One that was never on the map is not counted: it comes as a new one when it is shown</summary>
        int OnlyHidden(ref Bounds all)
        {
            TreesOnlyHidden = 0; var logs = r.LogsNow; if (!logs) return 0; int n = 0;
            foreach (var s in logs.Snags)
            {
                if (s.S == null || !s.S.Go || s.S.Go.gameObject.activeInHierarchy) continue; bool had = false;
                foreach (var c in s.S.Go.GetComponentsInChildren<Collider>(true)) if (!wreckNow.ContainsKey(c) && wreckHas.TryGetValue(c, out var box)) { wreckNow[c] = box; all.Encapsulate(box); n++; had = true; }
                if (had) TreesOnlyHidden++;
            }
            return n;
        }
    }
}
