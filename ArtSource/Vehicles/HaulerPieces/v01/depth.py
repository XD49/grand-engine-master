# blender -b --factory-startup -P depth.py     the scatter pieces: how much lies under the pivot, and which part reaches lowest
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); from pieces import *
for n in SMALL:
    s, _ = make(n); z = lift(n); d = V((*SLIDE[n], 0)); P = [p+V((0, 0, z)) for p in s.v]; A = [min(q.z for q in c)+z for c in s.col]
    print("DEPTH", n, f"below {min(p.z for p in P):.2f} above {max(p.z for p in P):.2f} | share of convex parts that reach under -.10 m: {sum(a < -.10 for a in A)}/{len(A)}")
    lo, hi = min(p.dot(d) for p in P), max(p.dot(d) for p in P); print("   lowest point along the slide, front to back:", [round(min((p.z for p in P if hi-(hi-lo)*(i+1)/6-.01 <= p.dot(d) <= hi-(hi-lo)*i/6+.01), default=9), 2) for i in range(6)], {k: [round(q, 2) for q in p] for k, p in slide(n).items() if k != "SlideTo"})
for n, mk in HULLS.items(): s, i = make(n); h = i["h"]; print("LENGTH", n, "whole", round(max(p.x for p in s.v)-min(p.x for p in s.v), 1), "hull alone", round(max(h.par[h.n, k][0] for k in range(17))-min(h.par[0, k][0] for k in range(17)), 1), "straight rows", round(h.rows[-1]-h.rows[0], 1), "floor", round(h.rows[h.in1]-h.rows[h.in0], 1), "width", round(max(p.y for p in s.v)-min(p.y for p in s.v), 1), "height over DECK", round(max(p.z for p in s.v)-DECK, 1))
