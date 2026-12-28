# blender -b --factory-startup -P under.py     can he ever look into a piece from outside? rays from all round, from below too. Steel is drawn on one side only, so a ray that first meets the back of a face shows a hollow
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); from pieces import *; from mathutils.bvhtree import BVHTree
for name in [*HULLS, *SMALL]:
    s, _ = make(name); v = [V(p) for p in s.v]; T_ = BVHTree.FromPolygons(v, s.F); lo, hi = [V([f(p[i] for p in v) for i in range(3)]) for f in (min, max)]; c = (lo+hi)/2; R = (hi-lo).length; r = random.Random(1); H = {"below": [0, 0], "above": [0, 0]}; B = {}
    for k in range(60000):
        d = V((r.gauss(0, 1), r.gauss(0, 1), r.gauss(0, 1))).normalized(); t = V([r.uniform(a, b) for a, b in zip(lo, hi)]); o = t-d*R; p, n, i, _ = T_.ray_cast(o, d)
        if p is None: continue
        g = "below" if d.z > 0 else "above"; H[g][0] += 1
        if n.dot(d) > 1e-3: H[g][1] += 1; b = B.setdefault(i, [0, p.copy(), g]); b[0] += 1
    print("UNDER", name, "z", round(lo.z, 2), round(hi.z, 2), {k: f"{b} of {a} rays" for k, (a, b) in H.items()})
    for i, (k, p, g) in sorted(B.items(), key=lambda q: -q[1][0])[:8]: print("   BACK n", k, g, tuple(round(q, 2) for q in p), "face", [tuple(round(q, 2) for q in v[j]) for j in s.F[i]][:4])
