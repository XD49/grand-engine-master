using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE2-REST (the Lead 12-12): a piece's middle rising over 2 cm above the lowest it has been, classed.
    //   TIP: one end went down (over 5 mm) while it rose: something levered it (wood under one end burned or slid away). Real wood.
    //   POP: both ends stayed or went up: nothing levered it (pushed out of another piece, bounced). A pop over 3 cm is a FAIL.
    // Shared by the gate (Fire2RestGate) and the headless crib (CribProbeTests).
    public sealed class RiseWatch
    {
        public const float RiseM = 0.02f, LeverM = 0.005f, PopFailM = 0.03f;
        struct Low { public float Mid; public Vector3 A, B; }
        readonly Dictionary<WoodPiece, Low> low = new Dictionary<WoodPiece, Low>();
        readonly HashSet<WoodPiece> popped = new HashSet<WoodPiece>();
        public int Tips, Pops; public float TipMax, PopMax; public string PopWho = "";
        public readonly List<string> PopEvents = new List<string>();
        public System.Func<WoodPiece, string> Context;   // what a pop's line adds (a gate: the piece's last wakes)

        public void Start(IEnumerable<WoodPiece> pieces) { low.Clear(); popped.Clear(); foreach (var p in pieces) low[p] = new Low { Mid = p.Mid.y, A = p.A, B = p.B }; }
        public void Check(WoodPiece p, float tMin)
        {
            if (!low.TryGetValue(p, out var l)) return;
            float y = p.Mid.y;
            if (y < l.Mid) { low[p] = new Low { Mid = y, A = p.A, B = p.B }; return; }
            float up = y - l.Mid; if (up <= RiseM) return;
            float dA = p.A.y - l.A.y, dB = p.B.y - l.B.y;
            if (Mathf.Min(dA, dB) < -LeverM) { Tips++; TipMax = Mathf.Max(TipMax, up); return; }
            Pops++;
            if (up > PopMax) { PopMax = up; PopWho = $"{p.Kind} {p.Id} at {tMin:0.0} min"; }
            if (popped.Add(p)) PopEvents.Add($"{p.Kind} {p.Id} at {tMin:0.0} min: up {up:0.000} m, ends {dA:+0.000;-0.000} / {dB:+0.000;-0.000} m" + (Context != null ? $" [last wakes: {Context(p)}]" : ""));
        }
        public bool Fail => PopMax > PopFailM;
        public string Line => $"rises over 2 cm: tips {Tips} (most {TipMax:0.000} m), pops {Pops} (most {PopMax:0.000} m {PopWho})" + (PopEvents.Count > 0 ? "; popped: " + string.Join("; ", PopEvents) : "");
    }
}
