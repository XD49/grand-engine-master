using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE2-REST (the Lead 12-12): a piece's middle rising over 2 cm above the lowest it has been, classed.
    //   (the Lead 12-12, final classing) TIP: a lever: the lower end rose under 1.5 cm AND under a quarter of the higher end's rise
    //   (or stayed, or went down). Real wood, passes. POP: any other rise: the whole piece lifted (pushed out of another piece,
    //   bounced). A pop over 3 cm is a FAIL.
    //   Kept as numbers: OldPops (first classing: no end went down over 5 mm), BothUpPops (second: both ends up over 5 mm).
    // Shared by the gate (Fire2RestGate) and the headless crib (CribProbeTests).
    public sealed class RiseWatch
    {
        public const float RiseM = 0.02f, LeverM = 0.005f, PopFailM = 0.03f;
        struct Low { public float Mid; public Vector3 A, B; }
        readonly Dictionary<WoodPiece, Low> low = new Dictionary<WoodPiece, Low>();
        readonly HashSet<WoodPiece> popped = new HashSet<WoodPiece>();
        public const float LowEndM = 0.015f, LowEndShare = 0.25f;
        public int Tips, Pops, OldPops, BothUpPops; public float TipMax, PopMax, OldPopMax, BothUpPopMax; public string PopWho = "";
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
            if (Mathf.Min(dA, dB) >= -LeverM) { OldPops++; OldPopMax = Mathf.Max(OldPopMax, up); }
            float lo = Mathf.Min(dA, dB), hi = Mathf.Max(dA, dB);
            if (lo > LeverM) { BothUpPops++; BothUpPopMax = Mathf.Max(BothUpPopMax, up); }
            if (lo < LowEndM && lo < hi * LowEndShare) { Tips++; TipMax = Mathf.Max(TipMax, up); return; }
            Pops++;
            if (up > PopMax) { PopMax = up; PopWho = $"{p.Kind} {p.Id} at {tMin:0.0} min"; }
            if (popped.Add(p)) PopEvents.Add($"{p.Kind} {p.Id} at {tMin:0.0} min: up {up:0.000} m, ends {dA:+0.000;-0.000} / {dB:+0.000;-0.000} m" + (Context != null ? $" [last wakes: {Context(p)}]" : ""));
        }
        public bool Fail => PopMax > PopFailM;
        public string Line => $"rises over 2 cm: tips {Tips} (most {TipMax:0.000} m), pops {Pops} (most {PopMax:0.000} m {PopWho}); first classing's pops {OldPops} (most {OldPopMax:0.000} m), second's (both ends up) {BothUpPops} (most {BothUpPopMax:0.000} m)" + (PopEvents.Count > 0 ? "; popped: " + string.Join("; ", PopEvents) : "");
    }
}
