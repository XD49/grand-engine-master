# blender -b --factory-startup -P check5.py      does the snow's foot reach the ground, does the ground come through the floor, is the door free: 40 real places (ground.npz), and made humps and hollows
import sys, os, math, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H); import tail5; from tail5 import *; from mathutils.bvhtree import BVHTree
from collections import Counter; Z = np.load(H+"/ground.npz"); DN, UP = V((0, 0, -1)), V((0, 0, 1)); SH = {(sl, k): (tail5 if k else OLD3)(sl) for sl in tail3.SLOPES for k in (0, 1)}
def real(k):
    a = Z[k][1:]; 
    def g(x, y): u, v = min(max(x+20, 0), 39.999), min(max(y+20, 0), 39.999); i, j = int(v), int(u); p, q = u-j, v-i; return float((a[i, j]*(1-p)+a[i, j+1]*p)*(1-q)+(a[i+1, j]*(1-p)+a[i+1, j+1]*p)*q)
    return g, float(Z[k][0, 0]), float(Z[k][0, 1])
def made(kind, sl, A=.6):
    t = math.tan(math.radians(sl)); e = {"flat": lambda x, y: 0, "hump": lambda x, y: A*(2*math.exp(-(x*x+(y-3.7)**2)/18)-1), "hollow": lambda x, y: -A*(2*math.exp(-(x*x+(y-3.7)**2)/18)-1), "leans to the door": lambda x, y: A*math.tanh(x/3), "leans from the door": lambda x, y: -A*math.tanh(x/3), "saddle": lambda x, y: A*math.cos(x*.45)*math.sin((y-3.7)*.45)}[kind]; return lambda x, y: (3.7-y)*t+e(x, y)
def test(g, sl, new=1):
    s, w, pl, li, f = SH[sl, new]; G = rise(sl); base = G(3.7); up = seat(lambda x, y: g(x, y)+base, sl) if new else 0; hi = lambda x, y: g(x, y)+base-up      # the ground, seen from the wreck
    E = Counter(tuple(sorted((tuple(np.round(w.v[a], 3)), tuple(np.round(w.v[b], 3))))) for F in w.F for a, b in zip(F, F[1:]+F[:1])); pts = [tuple(np.array(e[0])*(1-t)+np.array(e[1])*t) for e, k in E.items() if k == 1 for t in np.linspace(.03, .97, 21)]; out = [p for p in pts if (abs(p[0]) > 2.2 or p[1] < -.6 or p[1] > 7.9) and p[2] < hi(p[0], p[1])+3]
    T = BVHTree.FromPolygons(w.v, w.F); bad = [p[2]-hi(p[0], p[1]) for p in out if p[2] > hi(p[0], p[1])-.02 and not (lambda h: h[0] is not None and h[0].z > p[2]+.005)(T.ray_cast(V((p[0], p[1], 9)), DN))]
    fl = max(hi(x*.2, y*.2) for x in range(-6, 7) for y in range(1, 27))-.05; run = f["ramp"][0]; n = []; x = -1.7
    top = lambda x, y: max(hi(x, y), (lambda h: h[0].z if h[0] else -99)(T.ray_cast(V((x, y, .6)), DN)))
    way = [top(-1.75-.25*i, MID) for i in range(45)]; st = max(abs(b-a)/.25 for a, b in zip(way, way[1:])); return dict(up=up, gap=max(bad, default=0), nbad=len(bad), floor=fl, sill=max(way[:3])-.05, steep=math.degrees(math.atan(st)), foot=min(G(MID)-hi(-6, MID), 9))
if __name__ == "__main__":
    for new in (0, 1):
        print("==== ", "NEW" if new else "TODAY'S"); R = []
        for k in sorted(Z.files, key=int): g, sl, h = real(k); q = test(g, FILE(sl), new); R.append(q); int(k) < 4 and print("SEED", k, "slope %.0f file %d hump %.2f" % (sl, FILE(sl), h), {a: round(b, 2) for a, b in q.items()})
        c = lambda n: np.array([q[n] for q in R]); print("40 SEEDS lift %.2f to %.2f | places with a gap under the snow %d, worst %.2f m | ground over the floor in %d, worst %.2f | door sill buried %d | ramp steepest %.0f, over 42 in %d" % (c("up").min(), c("up").max(), (c("nbad") > 0).sum(), c("gap").max(), (c("floor") > 0).sum(), c("floor").max(), (c("sill") > .3).sum(), c("steep").max(), (c("steep") > 42).sum()))
        for sl in tail3.SLOPES:
            for kd in ("flat", "hump", "hollow", "leans to the door", "leans from the door", "saddle"): print("MADE %2d deg %-20s" % (sl, kd), {a: round(b, 2) for a, b in test(made(kd, sl), sl, new).items()})
    for sl in tail3.SLOPES: print("TRIS", sl, *[sum(len(F)-2 for F in SH[sl, k][1].F) for k in (0, 1)])
