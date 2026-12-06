using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1-05 push 2 (one page v03 §6): what the raid's hunters see as warm.
    // DarkRead is a stub for Coder 1's going-dark reads (Players.IsDark / Players.StillFor, coder1/going-dark): until those are on
    // main every Master reads lit and moving. Swap the two funcs when the Lead says going-dark is on main.
    public static class DarkRead
    {
        public static Func<int, bool> IsDark = _ => false;
        public static Func<int, float> StillFor = _ => 0f;
        public static void Reset() { IsDark = _ => false; StillFor = _ => 0f; }
    }

    // Running machines (powered, awake, nothing wrong), cached once a sim second.
    public static class HeatSeek
    {
        static readonly List<Vector3> machines = new List<Vector3>();
        static float at = -99f;
        public static int Count { get { Fresh(); return machines.Count; } }

        public static bool Running(Building b) => Building.Live(b) && !b.wrecked && Power.Needs(b) && !b.asleep && b.RawState == 0;

        public static void Refresh()
        {
            machines.Clear();
            foreach (var b in Grid.all) if (Running(b)) machines.Add(b.Centre);
            at = Sim.Time;
        }
        public static void TestSet(params Vector3[] ps) { machines.Clear(); machines.AddRange(ps); at = Sim.Time; } // tests: these are the running machines
        static void Fresh() { float t = Sim.Time; if (t - at >= 1f || t < at) Refresh(); }

        // the nearest running machine within range m of p
        public static bool Nearest(Vector3 p, float m, out Vector3 at0)
        {
            Fresh();
            at0 = default; float bd = m * m; bool found = false;
            for (int k = 0; k < machines.Count; k++) { var d = machines[k] - p; d.y = 0f; float s = d.sqrMagnitude; if (s <= bd) { bd = s; at0 = machines[k]; found = true; } }
            return found;
        }
    }
}
