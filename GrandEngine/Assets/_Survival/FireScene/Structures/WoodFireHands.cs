using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene.Build
{
    // LEAN-TO 1: Fire2's hands (WoodFireRig: Hands, PlaceAt, the wood's bodies) behind the build's interface. The trim makes the kept
    // piece and the off-cut new, the way WoodAxe cuts (cold wood only: a hot piece is refused before it gets here)
    public sealed class WoodFireHands : IBuildHands
    {
        readonly WoodFireRig rig; readonly Transform body;
        readonly Dictionary<int, WoodPiece> byId = new Dictionary<int, WoodPiece>();
        WoodFire seen; int world;
        public WoodFireHands(WoodFireRig r, Transform player) { rig = r; body = player; }
        public bool Ready => rig && rig.Ready && rig.W != null && rig.Bodies != null;
        public int World { get { if (rig && rig.W != seen) { seen = rig.W; world++; byId.Clear(); } return world; } }
        public bool HandsEmpty => rig.Hands.Count == 0 && rig.Dragged == null;
        public bool Offered(out HeldWood w)
        {
            w = default; if (rig.Dragged != null || rig.Hands.Count == 0) return false;
            var p = rig.Hands[rig.Hands.Count - 1]; w = new HeldWood { Id = p.Id, LenM = p.Len, Cm = p.Cm, Hot = p.AnyHot }; return true;
        }
        int offCuts;
        public int Fill(Vector3 a, Vector3 b, float lenM)
        {
            var p = rig.Hands[rig.Hands.Count - 1]; rig.Hands.RemoveAt(rig.Hands.Count - 1);
            var W = rig.W; var kept = p;
            float off = p.Len - lenM;
            if (off > 0.05f)
            {
                // trimmed: the kept piece and the off-cut, both new, same wood (thickness, wetness)
                float wet = p.Wet; W.Pieces.Remove(p);
                kept = W.MakeOf(p.Kind, p.Cm, lenM, wet, a, b); W.Pieces.Add(kept);
                var me = body.position; var fwd = body.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 1e-4f ? fwd.normalized : Vector3.forward;
                // (off-cuts from one standing place go side by side, not into one heap that keeps settling)
                var side = Vector3.Cross(Vector3.up, fwd); int k = offCuts++ % 12;
                var at = me + fwd * (0.7f + 0.22f * (k / 4)) + side * (0.4f + 0.3f * (k % 4)); var dir = fwd;
                var cut = W.MakeOf(WoodFire.KindOf(p.Cm), p.Cm, off, wet, at - dir * off * 0.5f, at + dir * off * 0.5f); W.Pieces.Add(cut);
                rig.PlaceAt(cut, at, dir);
                LastOffCut = cut;
            }
            else LastOffCut = null;
            // from the slot's foot along the slot (a piece up to 5 cm long is not trimmed: it sticks out that much past b)
            kept.A = a; kept.B = a + (b - a).normalized * kept.Len;
            kept.Held = false; kept.Fixed = true; kept.Layout();
            rig.Bodies.Put(kept, false);
            byId[kept.Id] = kept; return kept.Id;
        }
        public WoodPiece LastOffCut { get; private set; }
        public WoodPiece Piece(int id) => byId.TryGetValue(id, out var p) ? p : null;
        public bool Burning(int id) { if (!byId.TryGetValue(id, out var p)) return false; foreach (var s in p.S) if (s.S == SegState.Burning) return true; return false; }
        public float FeltC(Vector3 at) => rig.W != null ? rig.W.FeltC(at) : 0f;
        public float MeltKwM2(Vector3 at) => rig.W != null ? GE.Survival.Fire.FirePits.NetKwM2(rig.W, at) : 0f;
        public bool Alive(int id)
        {
            if (!byId.TryGetValue(id, out var p) || !rig.W.Pieces.Contains(p)) return false;
            foreach (var s in p.S) if (s.S == SegState.Ash) return false; return true;
        }
        public void Loosen(int id, Vector3 at, Vector3 dir)
        {
            if (!byId.TryGetValue(id, out var p)) return; byId.Remove(id);
            if (!rig.W.Pieces.Contains(p)) return;
            // level, on what is under it, dropped the rest rule's few cm (no launch)
            p.Fixed = false; rig.PlaceAt(p, at, dir);
        }
        bool skipped, wasOn;
        public void SkipKeysThisFrame() { GE.Survival.Core.FKey.Acted(); if (skipped) return; skipped = true; wasOn = rig.InputOn; rig.InputOn = false; }
        // after the hands' frame: their keys back on
        public void EndFrame() { if (!skipped) return; skipped = false; rig.InputOn = wasOn; }
    }
}
