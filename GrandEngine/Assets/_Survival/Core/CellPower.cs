using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    /// <summary>
    /// The place for one power cell in a device: the same for every device (the director 12-29: one common part, one shape). The device says how fast it drains, and drains it only while it is on.
    /// The cell's kind says how much it holds, so a better cell runs any device longer. Nothing here wears out: a device without charge is only dark or cold until a new cell goes in.
    /// A device: make one, call Drain each frame while it is on, Refill when he puts a cell in, Keep and Put for a save. The head light is the first.
    /// </summary>
    public sealed class CellPower
    {
        public const string PowerCell = "power_cell";
        /// <summary>What a full power cell holds while there is no table of cells. The unit is ours: 100 = 30 minutes of the head light (its drain is lamp.drain_per_s)</summary>
        public const float NoTable = 100f;
        /// <summary>A gate's own made-up kinds; empty in the game</summary>
        public static readonly Dictionary<string, float> GateKinds = new Dictionary<string, float>();
        // the kinds of cell are the rows of Tables/cells.csv (id, charge): a better cell is one more row there, no code
        static Table Rows => TableReader.Spec("cells") != null ? TableReader.Get("cells") : null;
        /// <summary>What a full cell of this kind holds; 0: there is no such cell</summary>
        public static float ChargeOf(string kind)
        {
            if (string.IsNullOrEmpty(kind)) return 0f; if (GateKinds.TryGetValue(kind, out float g)) return g;
            var t = Rows; if (t == null || t.Rows.Count == 0) return kind == PowerCell ? NoTable : 0f;
            var r = t[kind]; return r != null ? r.Number("charge") : 0f;
        }
        static List<string> KindNames()
        {
            var l = new List<string>(GateKinds.Keys); var t = Rows; if (t == null || t.Rows.Count == 0) l.Add(PowerCell); else foreach (var r in t.Rows) l.Add(r.Id); return l;
        }

        /// <summary>Takes one cell of this kind from what he carries; false: he has none of it. The inventory sets this once the item exists; until then (null) the granted cells are used</summary>
        public static Func<string, bool> TakeCell;
        /// <summary>The granted stand-in power cells left, for all devices together</summary>
        public static int DebugCells;

        readonly Func<float> drainPerS;
        /// <param name="drainPerS">Charge this device uses in a second of being on</param>
        public CellPower(Func<float> drainPerS) { this.drainPerS = drainPerS; }

        /// <summary>The kind of the cell in it; "" when it never had one</summary>
        public string Kind { get; private set; } = "";
        public float Charge { get; private set; }
        public bool Empty => Charge <= 0f;
        public float Share { get { float f = ChargeOf(Kind); return f > 0f ? Mathf.Clamp01(Charge / f) : 0f; } }
        float PerS => Mathf.Max(1e-5f, drainPerS());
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
            var order = KindNames(); order.Sort((a, b) => ChargeOf(a).CompareTo(ChargeOf(b)));
            foreach (var k in order) if (Refill(k)) return true; return false;
        }

        /// <summary>What a save keeps of it</summary>
        [Serializable] public struct Kept { public string kind; public float charge; }
        public Kept Keep() => new Kept { kind = Kind, charge = Charge };
        public void Put(Kept k) { Kind = k.kind ?? ""; Charge = Mathf.Clamp(k.charge, 0f, ChargeOf(Kind)); }
    }
}
