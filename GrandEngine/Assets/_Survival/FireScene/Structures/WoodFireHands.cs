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
                var at = me + fwd * 0.7f + Vector3.Cross(Vector3.up, fwd) * 0.4f; var dir = Vector3.Cross(Vector3.up, fwd);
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
        public bool Alive(int id) => byId.TryGetValue(id, out var p) && rig.W.Pieces.Contains(p) && !p.AllAsh;
        public void Loosen(int id)
        {
            if (!byId.TryGetValue(id, out var p)) return; byId.Remove(id);
            if (!rig.W.Pieces.Contains(p)) return;
            p.Fixed = false; var d = p.B - p.A; d.y = 0f;
            // put down at rest where it is: level, on what is under it, dropped the rest rule's few cm (no launch)
            rig.PlaceAt(p, p.Mid, d.sqrMagnitude > 1e-4f ? d : Vector3.forward);
        }
        bool skipped, wasOn;
        public void SkipKeysThisFrame() { if (skipped) return; skipped = true; wasOn = rig.InputOn; rig.InputOn = false; }
        // after the hands' frame: their keys back on
        public void EndFrame() { if (!skipped) return; skipped = false; rig.InputOn = wasOn; }
    }
}
