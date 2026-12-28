# blender -b --factory-startup -P test.py -- [piece ...]     does the solid follow the drawing, can he walk in, do the faces look outward?
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); import bpy, numpy as np, pieces; from pieces import *; from mathutils.bvhtree import BVHTree; from collections import deque
bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link; A = [a for a in sys.argv[sys.argv.index("--")+1:]]; R0, TALL = .39, 1.84
def samples(v, F, step=.12):
    for fi, f in enumerate(F):
        for k in range(1, len(f)-1):
            a, b, c = v[f[0]], v[f[k]], v[f[k+1]]; n = max(1, int(max((b-a).length, (c-a).length)/step))
            for i in range(n+1):
                for j in range(n+1-i): yield fi, a+(b-a)*(i/n)+(c-a)*(j/n)
def inside(planes, p, e): return any(all(n.dot(p)-d < -e for n, d in q) for q in planes)
for name in A or [*HULLS, *SMALL]:
    s, info = make(name); o, parts = solid(name, L); tv, tf = [], []
    for v, F in parts: n = len(tv); tv += v; tf += [tuple(i+n for i in f) for f in F]
    T_ = BVHTree.FromPolygons(tv, tf); planes = []; box = []
    for v, F in parts:
        c = sum(v, V())/len(v); q = []
        for f in F: n = (v[f[1]]-v[f[0]]).cross(v[f[2]]-v[f[0]]); n = n.normalized() if n.length > 1e-9 else None; q.append((n, n.dot(v[f[0]]))) if n else 0
        planes.append(q); bad = sum(n.dot(c)-d > 1e-4 for n, d in q); box.append([(min(p[i] for p in v), max(p[i] for p in v)) for i in range(3)])
    def inn(p, e): return any(all(n.dot(p)-d < -e for n, d in q) for q, b in zip(planes, box) if all(l+e < p[i] < h-e for i, (l, h) in enumerate(b)))
    # 1 how far the drawn steel lies from the solid, by where it can be touched
    D = {"low": [], "high": []}; worst = (0, None); bad1 = {}
    for fi, p in samples([V(p) for p in s.v], s.F):
        if p.z < -.05: continue
        q, _, _, d = T_.find_nearest(p); d = 0 if d > .05 and inn(p, 0) else d; k = "low" if p.z < 2.4 else "high"; D[k].append(d)
        if d > .056: bad1.setdefault(fi, [d, p.copy(), 0]); b = bad1[fi]; b[2] += 1; b[0], b[1] = max((b[0], b[1]), (d, p.copy()), key=lambda q: q[0])
        if d > worst[0]: worst = (d, tuple(round(t, 2) for t in p))
    print("TEST", name, "| drawn to solid:", " ".join(f"{k} worst {max(v)*100:.1f} cm, over 5.6 cm {100*np.mean(np.array(v) > .056):.2f}%" for k, v in D.items() if v), "at", worst[1])
    # 2 and the solid from the drawn steel: air that stops him
    N_ = BVHTree.FromPolygons([V(p) for p in s.v], s.F); tn = [(tv[f[1]]-tv[f[0]]).cross(tv[f[2]]-tv[f[0]]).normalized() for f in tf]; bad2 = {}; E = {"low": [], "high": []}; w2 = (0, None)
    for fi, p in samples(tv, tf):
        if p.z < -.05: continue
        q, _, _, d = N_.find_nearest(p)
        if inn(p, .01) or inn(p+tn[fi]*.012, -.004): continue
        k = "low" if p.z < 2.4 else "high"; E[k].append(d)
        if d > .056: g = tuple(round(t, 1) for t in tv[tf[fi][0]]); b = bad2.setdefault(fi, [d, p.copy(), 0]); b[2] += 1; b[0], b[1] = max((b[0], b[1]), (d, p.copy()), key=lambda q: q[0])
        if d > w2[0]: w2 = (d, tuple(round(t, 2) for t in p))
    print("TEST", name, "| solid to drawn:", " ".join(f"{k} worst {max(v)*100:.1f} cm, over 5.6 cm {100*np.mean(np.array(v) > .056):.2f}%" for k, v in E.items() if v), "at", w2[1])
    for lab, b in (("drawn, no solid", bad1), ("solid, not drawn", bad2)):
        for fi, (d, p, n) in sorted(b.items(), key=lambda q: -q[1][2]*q[1][0])[:14]: print("BAD", name, lab, f"{d*100:.0f} cm n{n} at", tuple(round(t, 2) for t in p), "hull x", round(p.x+info.get("cx", 0), 2))
    # 3 a face whose front lies in steel and whose back lies in air is drawn the wrong way round
    wrong = []
    for f in s.F:
        p = [V(s.v[i]) for i in f]; c = sum(p, V())/len(p); n = V()
        for a, b in zip(p, p[1:]+p[:1]): n += a.cross(b)
        n.normalize()
        if inn(c+n*.02, .002) and not inn(c-n*.02, .002): wrong.append(tuple(round(q, 1) for q in c))
    print("TEST", name, "| faces the wrong way round:", len(wrong), wrong[:6], "of", len(s.F))
    # 4 where the body can stand and walk (flood from outside), and how much room is over him
    if name in HULLS:
        st = .1; h = info["h"]; x0, x1 = h.rows[0]-info["cx"]-3, h.rows[-1]-info["cx"]+3; X = np.arange(x0, x1, st); Y = np.arange(-6, 6.01, st)
        def free(x, y, r, GZ=-.03):
            z0 = T_.ray_cast(V((x, y, 1.0)), V((0, 0, -1)), 1.6); g = max(GZ, z0[0].z if z0[0] and z0[1].z > .6 else GZ)
            if inn(V((x, y, 1.0)), 0): return False
            if z0[0] and z0[0].z > .45: g = z0[0].z; return False
            for z in np.arange(g+.42+r*.0, g+TALL-r+.001, .2).tolist()+[g+TALL-r]:
                if T_.find_nearest(V((x, y, max(z, DECK+.05+r))))[3] < r-.001: return False
            return True
        for r, lab, GZ in ((R0, "the body", -.03), (R0+.10, "the body and 10 cm each side", -.03), (R0, "the body, piece sunk 10 cm,", .10-LIFT), (R0, "the body, piece sunk 40 cm,", .40-LIFT)):
            G = np.array([[free(x, y, r, GZ) for y in Y] for x in X]); seen = np.zeros_like(G); Q = deque([(0, 0)]); seen[0, 0] = True
            while Q:
                i, j = Q.popleft()
                for a, b in ((i+1, j), (i-1, j), (i, j+1), (i, j-1)):
                    if 0 <= a < len(X) and 0 <= b < len(Y) and G[a, b] and not seen[a, b]: seen[a, b] = True; Q.append((a, b))
            hi, lo = h.rows[h.in1]-info["cx"], h.rows[h.in0]-info["cx"]; ins = np.array([[lo < x < hi and abs(y) < 2.2 for y in Y] for x in X]); print("TEST", name, "|", lab, "stands inside on", round((G & ins).sum()*st*st, 1), "m2, reached from outside", round((G & ins & seen).sum()*st*st, 1), "m2")
            if r == R0 and GZ == -.03: print("\n".join("MAP "+"".join("#" if not G[i, j] else "." if seen[i, j] else "x" for i in range(0, len(X), 2)) for j in range(len(Y)-1, -1, -3)))
        for x in np.arange(lo+.7, hi, 1.6): up = T_.ray_cast(V((x, .1, 1.)), V((0, 0, 1)), 9); a = T_.ray_cast(V((x, .1, 1.3)), V((0, 1, 0)), 9); b = T_.ray_cast(V((x, .1, 1.3)), V((0, -1, 0)), 9); fl_ = [c[0] for c in (T_.ray_cast(V((x, .1, .2)), V((0, d, 0)), 9) for d in (1, -1))]; print("ROOM", name, f"x {x:.1f}: roof {up[0].z-DECK:.2f} m" if up[0] else f"x {x:.1f}: open sky", "| width at the chest", f"{a[0].y-b[0].y:.2f}" if a[0] and b[0] else "open on a side", "| at the floor", f"{fl_[0].y-fl_[1].y:.2f}" if all(fl_) else "open")
