using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // WIND-RAYS-1 (Lead 12-26): when each place's wind rays are asked anew. An answer is good for GoodS (2 s) and is never used older than that.
    // Asked all together, all places come round in one step for good. Here they are asked a little early, oldest first, only as many a step as are
    // needed for none to be late: at most Share a step (places / 18 at 0.1 s a step, rounded up, never under Least; / 20 left nothing over for
    // uneven frames when the places are 40, 120 or 300: up to 19 of 120 came in one step). If that cannot hold the 2 s
    // (many places turned up at once, a long frame), more are asked: the 2 s comes first. A place never asked before is asked at once.
    public sealed class RayPlan
    {
        public const float GoodS = 2f, ShareS = 1.8f; const float UsedS = 0.5f;   // a place nobody asked for this long is not kept fresh
        sealed class Place { public int X, Z; public float At, V, Used; }
        readonly Dictionary<long, Place> all = new Dictionary<long, Place>(); readonly List<Place> live = new List<Place>(); readonly List<long> old = new List<long>();
        readonly System.Func<int, int, float> ask; float last = -1f, step = 0.1f;
        public int Least = 2, Asked, Live, Share, Over; public float OldestS;   // Over: times more than Share were asked to hold the 2 s; OldestS: the oldest answer given
        public RayPlan(System.Func<int, int, float> ask) { this.ask = ask; }

        public float At(int x, int z, float now)
        {
            if (now != last) Plan(now);
            long k = ((long)x << 32) ^ (uint)z; if (!all.TryGetValue(k, out var p)) { p = new Place { X = x, Z = z, At = float.NegativeInfinity }; all[k] = p; }
            if (now < p.At || now - p.At >= GoodS) Ask(p, now); p.Used = now; OldestS = Mathf.Max(OldestS, now - p.At); return p.V;
        }
        void Ask(Place p, float now) { Asked++; p.V = ask(p.X, p.Z); p.At = now; }
        void Plan(float now)
        {
            if (last >= 0f && now > last) step = Mathf.Lerp(step, Mathf.Clamp(now - last, 0.001f, 0.5f), 0.2f); last = now;
            live.Clear(); old.Clear();
            foreach (var e in all) { if (now >= e.Value.Used && now - e.Value.Used <= UsedS) live.Add(e.Value); else old.Add(e.Key); }
            foreach (long k in old) all.Remove(k);
            Live = live.Count; Share = Mathf.Max(Least, Mathf.CeilToInt(live.Count * step / ShareS - 1e-3f)); if (live.Count == 0) return;
            live.Sort((a, b) => a.At.CompareTo(b.At));
            // the k-th oldest may wait as many steps as it has left; before its turn k others go, Share a step
            int need = 0; for (int k = 0; k < live.Count; k++) need = Mathf.Max(need, k + 1 - Share * Mathf.Max(0, Mathf.FloorToInt((GoodS - (now - live[k].At)) / step + 1e-2f)));
            if (need > Share) Over++;
            for (int k = 0; k < need && k < live.Count; k++) Ask(live[k], now);
        }
    }
}
