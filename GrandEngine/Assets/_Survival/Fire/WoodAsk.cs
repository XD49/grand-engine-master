using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    /// <summary>What a landmark may ask of the wood</summary>
    public enum WoodDo
    {
        Lay,    // a new piece, laid at At along Dir, let go (Settle) or held where it lies
        Shift,  // the piece moved by By as it lies, and let go
        Put,    // the piece's ends set to A and B, and let go (Settle) or held there
        Still,  // the piece held at A and B; it was not laid anew: when it was laid and when it caught stay as they were
        Again,  // a piece that is there already, laid anew at At along Dir
        Light,  // the piece burns, along its whole length
        Embers, // what still flames of the piece goes down to its glowing share
        Take,   // the piece is taken out of the world
        Char,   // the piece is burnt wood, cold: its bark is char, its wood is all there
    }

    public struct WoodAsk
    {
        public WoodDo Do; public WoodPiece P; public string Kind; public float Cm, Len; public bool Alone, Settle, Moving; public Vector3 At, Dir, A, B, By;
        /// <summary>A new piece. cm 0 = the kind's own thickness</summary>
        public static WoodAsk Lay(string kind, float cm, float len, Vector3 at, Vector3 dir, bool alone, bool settle = true) => new WoodAsk { Do = WoodDo.Lay, Kind = kind, Cm = cm, Len = len, At = at, Dir = dir, Alone = alone, Settle = settle };
        public static WoodAsk Shift(WoodPiece p, Vector3 by) => new WoodAsk { Do = WoodDo.Shift, P = p, By = by, Settle = true };
        /// <param name="moving">the piece may be on the move (its body already falls): a held one is set twice, as the first reads the body's pose back into the piece</param>
        public static WoodAsk Put(WoodPiece p, Vector3 a, Vector3 b, bool settle, bool moving) => new WoodAsk { Do = WoodDo.Put, P = p, A = a, B = b, Settle = settle, Moving = moving };
        public static WoodAsk Still(WoodPiece p, Vector3 a, Vector3 b) => new WoodAsk { Do = WoodDo.Still, P = p, A = a, B = b };
        public static WoodAsk Again(WoodPiece p, Vector3 at, Vector3 dir) => new WoodAsk { Do = WoodDo.Again, P = p, At = at, Dir = dir, Settle = true };
        public static WoodAsk Light(WoodPiece p) => new WoodAsk { Do = WoodDo.Light, P = p };
        public static WoodAsk Embers(WoodPiece p) => new WoodAsk { Do = WoodDo.Embers, P = p };
        public static WoodAsk Char(WoodPiece p) => new WoodAsk { Do = WoodDo.Char, P = p };
        public static WoodAsk Take(WoodPiece p) => new WoodAsk { Do = WoodDo.Take, P = p };
    }

    // THE WOOD CONTRACT (the Lead 12-28, granted 20:12; written by Coder 3 in CRASH-REBUILD-1 layer 7): a landmark that wants wood laid, moved,
    // lit or taken asks here, through one call, and never writes into a piece itself. No rule of the wood is made here: a piece is made by
    // WoodFire, laid by the rig's own PlaceAt and handed to its own bodies, in the order the crash did it by hand before.
    public sealed class WoodAsks
    {
        readonly Func<WoodFire> fire; readonly Action<WoodPiece, Vector3, Vector3, bool> place; readonly Action<WoodPiece, bool> body; readonly Dictionary<int, float> laidAt, caughtAt;
        /// <param name="place">the rig's PlaceAt</param><param name="body">its bodies' Put (does nothing while there are none)</param>
        public WoodAsks(Func<WoodFire> fire, Action<WoodPiece, Vector3, Vector3, bool> place, Action<WoodPiece, bool> body, Dictionary<int, float> laidAt, Dictionary<int, float> caughtAt) { this.fire = fire; this.place = place; this.body = body; this.laidAt = laidAt; this.caughtAt = caughtAt; }

        /// <summary>The one call. Gives back the piece, or null when there was nothing to do (a piece to take that is not there, nothing left that flames)</summary>
        public WoodPiece Ask(in WoodAsk k)
        {
            var W = fire(); var p = k.P; if (W == null || (p == null && k.Do != WoodDo.Lay)) return null;
            switch (k.Do)
            {
                case WoodDo.Lay:
                    var end = k.At + k.Dir * k.Len; /* along its own way: Make measures the length from the ends, and one last bit of it changes how the piece falls */ p = k.Cm > 0f ? W.MakeOf(k.Kind, k.Cm, k.Len, StartWet, k.At, end) : W.Make(k.Kind, StartWet, k.At, end);
                    p.Alone = k.Alone; W.Pieces.Add(p); place(p, k.At, k.Dir, k.Settle); return p;
                case WoodDo.Shift: p.A += k.By; p.B += k.By; p.Layout(); body(p, true); return p;
                case WoodDo.Put:
                    p.A = k.A; p.B = k.B; p.Layout(); body(p, k.Settle);
                    if (!k.Settle && k.Moving) { p.A = k.A; p.B = k.B; p.Layout(); body(p, false); }
                    return p;
                case WoodDo.Still:
                    bool had = laidAt.TryGetValue(p.Id, out float t0), caught = caughtAt.TryGetValue(p.Id, out float c0); place(p, (k.A + k.B) * 0.5f, k.B - k.A, false); p.A = k.A; p.B = k.B; p.Layout();
                    if (had) laidAt[p.Id] = t0; if (caught) caughtAt[p.Id] = c0; return p;
                case WoodDo.Again: place(p, k.At, k.Dir, k.Settle); return p;
                case WoodDo.Light:
                    for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; } return p;
                case WoodDo.Embers:
                    bool any = false; for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; if (g.S != SegState.Burning) continue; g.S = SegState.Ember; g.Kg = Mathf.Min(g.Kg, W.Set.emberShare * g.Kg0); p.S[i] = g; any = true; } // down to its glowing share, so the fire's own rule keeps it an ember
                    return any ? p : null;
                case WoodDo.Char: for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Charred = true; p.S[i] = g; } return p;
                case WoodDo.Take: return W.Pieces.Remove(p) ? p : null;
            }
            return null;
        }
        /// <summary>The water in wood laid by a landmark, kg to a kg of wood (as the crash has always laid it)</summary>
        public const float StartWet = 0.1f;
    }
}
