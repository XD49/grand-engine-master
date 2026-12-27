using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // WATER-1 step B: wood in open water. It floats where the water is deeper than half its thickness, goes with the current (logFlow of it),
    // is soaked at once, and any fire on it goes out. While it floats the rest rule leaves it alone (WoodPiece.Afloat); where the water is
    // gone from under it, it settles by physics as any wood put down. A torch in his hands goes out only where it is under the water.
    public sealed partial class WoodFireRig
    {
        int waterNext;
        public int AfloatN { get; private set; }
        public int WentAfloat { get; private set; }
        public int WaterOut { get; private set; } // hot segments the water put out
        void WaterTick(float dt)
        {
            if (!(one.Valley.Ground is IWaterGround w) || W.Pieces.Count == 0) return; int n = W.Pieces.Count, slice = Mathf.Max(8, n / 10); AfloatN = 0;
            for (int i = 0; i < n; i++)
            {
                var p = W.Pieces[i]; bool air = airborne.ContainsKey(p), mine = p.Afloat || air || p.Held && p.AnyHot; int turn = i - waterNext; if (turn < 0) turn += n;
                if (!mine && turn >= slice || p.Fixed || p.AllAsh) continue;
                if (p.Held && !air || p == Dragged || p.Carried) { p.Afloat = false; if (p.AnyHot) Drown(p, w, false); continue; }
                float r = Mathf.Max(0.01f, VisR(p)); var m = p.Mid; bool deep = w.WaterDepth(m.x, m.z) > r && w.WaterLevel(m.x, m.z, out float l);
                if (!deep) { if (p.Afloat) { p.Afloat = false; PlaceAt(p, m, p.B - p.A); } continue; }
                w.WaterLevel(m.x, m.z, out l); if (air) { if (m.y > l) continue; airborne.Remove(p); p.Held = false; PlacedAt[p.Id] = SceneS; }
                var at = m; WaterCarry.Step(w, null, ref at, r, WaterSettings.Live.logFlow, true, dt);
                if (!p.Afloat) { p.Afloat = true; WentAfloat++; }
                var dir = p.B - p.A; dir.y = 0f; dir = dir.sqrMagnitude > 1e-4f ? dir.normalized : Vector3.right; at.y -= r * 0.2f; // it lies a little over half under
                p.A = at - dir * (p.Len * 0.5f); p.B = at + dir * (p.Len * 0.5f); p.Layout(); bodies?.Put(p, false); W.Moved(p); Drown(p, w, true); AfloatN++;
                var t = TwinOf(p); if (t != null) { if (!t.Frozen) t.Freeze(); Pose(t, p); }
            }
            waterNext = n > 0 ? (waterNext + slice) % n : 0;
        }
        // every part of it under the water: soaked, and out if it burned
        void Drown(WoodPiece p, IWaterGround w, bool all)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                var g = p.S[i]; if (g.S == SegState.Ash) continue; if (!all && !(w.WaterLevel(g.At.x, g.At.z, out float l) && g.At.y < l)) continue;
                if (g.S == SegState.Burning || g.S == SegState.Ember) { WaterOut++; g.S = SegState.Cold; g.Kw = 0f; g.Q = g.QOther = 0f; g.Heat = 0f; }
                g.Heat = 0f; g.SnowKg = 0f; g.Water = Mathf.Max(g.Water, Mathf.Min(W.Set.quenchWet, W.Set.soakMaxWet) * g.Kg); p.S[i] = g;
            }
        }
    }
}
