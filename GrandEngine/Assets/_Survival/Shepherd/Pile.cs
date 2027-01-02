using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // PILE HEIGHT COMES FROM THE NUMBER (the director 1 Jan): a flat pyramid of rollers, each layer one fewer than the one below, each roller in the
    // hollow between two. The places are filled in an order in which every roller has its two under it, and the first 1, 3, 6, 10, 15, 21 of them
    // are always a whole pyramid: so n rollers stand exactly as high as n can. It grows to both sides in turn. World state; ids are the rollers'.
    public sealed class Pile
    {
        struct Place { public int Layer, At; }
        readonly List<Place> order = new List<Place>(); readonly Dictionary<long, int> index = new Dictionary<long, int>();
        readonly Dictionary<int, int> unitAt = new Dictionary<int, int>(), slotOf = new Dictionary<int, int>(); readonly int footMost; int lo, hi, rows; float wait;
        /// <summary>footMost: how many lie side by side at the foot (the room there); the pile gets no higher than that many layers</summary>
        public Pile(int footMost = 64) { this.footMost = Mathf.Max(1, footMost); }

        public static int Layers(int count) { int l = 0; while ((l + 1) * (l + 2) / 2 <= count) l++; return l; }
        public static float HeightOf(int count, ShepherdNumbers n) => count <= 0 ? 0f : n.pileUnitM + (Layers(count) - 1) * n.pileLayerM;
        /// <summary>The fewest rollers that reach this height</summary>
        public static int UnitsFor(float height, ShepherdNumbers n) { if (height <= 0f) return 0; int l = 1; while (n.pileUnitM + (l - 1) * n.pileLayerM < height - 1e-4f) { if (++l > 200) return int.MaxValue; } return l * (l + 1) / 2; }
        /// <summary>How many side by side a foot this wide takes</summary>
        public static int FootFor(float metres, ShepherdNumbers n) => Mathf.Max(0, Mathf.FloorToInt(metres / n.pileUnitM + 1e-4f));

        static long Key(int layer, int at) => ((long)layer << 32) | (uint)at;
        void Put(int layer, int at) { index[Key(layer, at)] = order.Count; order.Add(new Place { Layer = layer, At = at }); }
        bool Grow()
        {
            if (rows >= footMost) return false; int d = rows++;
            if (d == 0) { Put(0, 0); return true; }
            if (d % 2 == 1) { hi++; for (int j = 0; j <= d; j++) Put(j, hi - j); } // one more at the right foot, then up its slope to a new top
            else { lo--; for (int j = 0; j <= d; j++) Put(j, lo); }
            return true;
        }

        public int Count => unitAt.Count;
        public bool Has(int unit) => slotOf.ContainsKey(unit);
        public float Height(ShepherdNumbers n) { int top = -1; foreach (var s in unitAt.Keys) top = Mathf.Max(top, order[s].Layer); return top < 0 ? 0f : n.pileUnitM + top * n.pileLayerM; }
        /// <summary>Takes the first free place in the order; false when the foot has no more room</summary>
        public bool Join(int unit)
        {
            if (slotOf.ContainsKey(unit)) return true;
            for (int s = 0; ; s++) { if (s >= order.Count && !Grow()) return false; if (unitAt.ContainsKey(s)) continue; unitAt[s] = unit; slotOf[unit] = s; return true; }
        }
        /// <summary>One joins each joinS, one at a time, while somebody waits at the foot. An empty foot starts the wait again</summary>
        public void Step(float dt, List<int> waiting, float joinS, List<int> joined)
        {
            if (waiting.Count == 0 && !Gap()) { wait = 0f; return; }
            wait += dt;
            while (waiting.Count == 0 && wait >= joinS && Gap()) { wait -= Mathf.Max(joinS, 1e-3f); Join(TakeLast()); } // nobody comes: a spare one from the foot climbs into the hole, so the height is always the number's
            while (wait >= joinS && waiting.Count > 0)
            {
                wait -= Mathf.Max(joinS, 1e-3f); int u = waiting[0]; waiting.RemoveAt(0);
                if (Join(u)) joined.Add(u); else { waiting.Insert(0, u); wait = 0f; return; }
            }
        }
        bool Gap() { foreach (var s in unitAt.Keys) if (s >= unitAt.Count) return true; return false; }
        /// <summary>It is killed or torn out: it goes, and every one that rested on it falls. fell: those, lowest first; they are out of the pile and must join again</summary>
        public void Remove(int unit, List<int> fell)
        {
            if (!slotOf.TryGetValue(unit, out int s)) return; Out(s);
            for (int k = s + 1; k < order.Count; k++) // what rests on a place always comes later in the order
            {
                if (!unitAt.TryGetValue(k, out int u) || order[k].Layer == 0) continue; var p = order[k];
                if (unitAt.ContainsKey(index[Key(p.Layer - 1, p.At)]) && unitAt.ContainsKey(index[Key(p.Layer - 1, p.At + 1)])) continue;
                Out(k); fell?.Add(u);
            }
        }
        void Out(int s) { slotOf.Remove(unitAt[s]); unitAt.Remove(s); }
        /// <summary>The last in the order lets go (nothing rests on it): how a pile comes apart from the top. -1: nobody left</summary>
        public int TakeLast() { int best = -1; foreach (var s in unitAt.Keys) best = Mathf.Max(best, s); if (best < 0) return -1; int u = unitAt[best]; Out(best); return u; }
        public void Clear(List<int> out_) { foreach (var u in unitAt.Values) out_?.Add(u); unitAt.Clear(); slotOf.Clear(); wait = 0f; }
        /// <summary>Its place in the order: which layer, and which one in it; it lies on (layer - 1, seat) and (layer - 1, seat + 1)</summary>
        public bool SeatOf(int unit, out int layer, out int seat) { layer = seat = 0; if (!slotOf.TryGetValue(unit, out int s)) return false; layer = order[s].Layer; seat = order[s].At; return true; }
        /// <summary>Where a roller's middle is: along the foot line from its middle, and up</summary>
        public bool PlaceOf(int unit, ShepherdNumbers n, out float along, out float up)
        {
            along = up = 0f; if (!slotOf.TryGetValue(unit, out int s)) return false; var p = order[s];
            along = (p.At + p.Layer * 0.5f) * n.pileUnitM; up = n.pileUnitM * 0.5f + p.Layer * n.pileLayerM; return true;
        }
    }
}
