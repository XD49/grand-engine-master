using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    /// <summary>What one power cell of each kind holds, in charge. Rows cell.* in numbers.csv; stand-ins</summary>
    public sealed class CellCharges
    {
        public static readonly CellCharges Live = new CellCharges();
        public float powerCell = 30f;
    }

    /// <summary>
    /// The place for one power cell in a device: the same for every device (the director 12-29: one common part, one shape). The device says how fast it drains, and drains it only while it is on.
    /// The cell's kind says how much it holds, so a better cell runs any device longer. Nothing here wears out: a device without charge is only dark or cold until a new cell goes in.
    /// A device: make one, call Drain each frame while it is on, Refill when he puts a cell in, Keep and Put for a save. The head light is the first.
    /// </summary>
    public sealed class CellPower
    {
        public const string PowerCell = "power_cell";
        /// <summary>The kinds there are, by item id, with their charge. A better cell is one more line here and one more row</summary>
        public static readonly Dictionary<string, Func<float>> Kinds = new Dictionary<string, Func<float>> { { PowerCell, () => CellCharges.Live.powerCell } };
        public static float ChargeOf(string kind) => !string.IsNullOrEmpty(kind) && Kinds.TryGetValue(kind, out var c) ? Mathf.Max(0f, c()) : 0f;

        /// <summary>Takes one cell of this kind from what he carries; false: he has none of it. The inventory sets this once the item exists; until then (null) the granted cells are used</summary>
        public static Func<string, bool> TakeCell;
        /// <summary>The granted stand-in power cells left, for all devices together</summary>
        public static int DebugCells;

        readonly Func<float> drainPerMin;
        /// <param name="drainPerMin">Charge this device uses in a minute of being on</param>
        public CellPower(Func<float> drainPerMin) { this.drainPerMin = drainPerMin; }

        /// <summary>The kind of the cell in it; "" when it never had one</summary>
        public string Kind { get; private set; } = "";
        public float Charge { get; private set; }
        public bool Empty => Charge <= 0f;
        public float Share { get { float f = ChargeOf(Kind); return f > 0f ? Mathf.Clamp01(Charge / f) : 0f; } }
        float PerS => Mathf.Max(1e-5f, drainPerMin() / 60f);
        /// <summary>Seconds this device still runs, and seconds a full cell of the kind in it runs it</summary>
        public float LeftS => Charge / PerS;
        public float FullS => ChargeOf(Kind) / PerS;

        /// <summary>Call it only while the device is on. True: it ran empty just now</summary>
        public bool Drain(float dt) { if (Empty) return false; Charge = Mathf.Max(0f, Charge - PerS * dt); return Empty; }

        /// <summary>A new cell of this kind. Only an empty device takes one, and a cell never comes out again, so no part-used cell exists anywhere (the Lead 12-29, a stand-in the director judges). False, and no cell is taken: the device still has charge, or he has none</summary>
        public bool Refill(string kind)
        {
            float c = ChargeOf(kind); if (!Empty || c <= 0f) return false;
            if (TakeCell != null) { if (!TakeCell(kind)) return false; } else if (kind == PowerCell && DebugCells > 0) DebugCells--; else return false;
            Kind = kind; Charge = c; return true;
        }
        /// <summary>The same with whatever he has, the plainest cell first</summary>
        public bool Refill()
        {
            var order = new List<string>(Kinds.Keys); order.Sort((a, b) => ChargeOf(a).CompareTo(ChargeOf(b)));
            foreach (var k in order) if (Refill(k)) return true; return false;
        }

        /// <summary>What a save keeps of it</summary>
        [Serializable] public struct Kept { public string kind; public float charge; }
        public Kept Keep() => new Kept { kind = Kind, charge = Charge };
        public void Put(Kept k) { Kind = k.kind ?? ""; Charge = Mathf.Clamp(k.charge, 0f, ChargeOf(Kind)); }
    }
}
