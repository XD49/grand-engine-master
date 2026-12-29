using System;
using UnityEngine;

namespace GE.Survival.Core
{
    /// <summary>What a device runs on: one power cell in it, drained only while the device is on, made full by one new cell. The head light has one; any other device makes its own.</summary>
    public sealed class CellPower
    {
        /// <summary>Takes one power cell from what he carries; false: he has none. The inventory sets this once the item exists; until then (null) the granted cells are used</summary>
        public static Func<bool> TakeCell;
        /// <summary>The granted stand-in cells left, for all devices together</summary>
        public static int DebugCells;

        readonly Func<float> full;
        /// <param name="fullS">Seconds of use in a full cell, for this device</param>
        public CellPower(Func<float> fullS) { full = fullS; }

        public float FullS => Mathf.Max(1f, full());
        public float LeftS { get; private set; }
        public float Share => Mathf.Clamp01(LeftS / FullS);
        public bool Empty => LeftS <= 0f;

        public void Set(float leftS) => LeftS = Mathf.Clamp(leftS, 0f, FullS);
        /// <summary>Call it only while the device is on. True: it ran empty just now</summary>
        public bool Drain(float dt) { if (Empty) return false; LeftS = Mathf.Max(0f, LeftS - dt); return Empty; }
        /// <summary>One cell taken, full again. False, and no cell is taken: it is full already, or he has none</summary>
        public bool Refill()
        {
            if (LeftS >= FullS) return false;
            if (TakeCell != null) { if (!TakeCell()) return false; } else if (DebugCells > 0) DebugCells--; else return false;
            LeftS = FullS; return true;
        }
    }
}
