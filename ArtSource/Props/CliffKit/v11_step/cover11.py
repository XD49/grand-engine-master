# how much bare rock sticks out of the snow cap behind the first 0.8 m of the edge, and do the caps meet their neighbours? blender -b --factory-startup -P cover11.py -- <game blend of the step pieces>
import bpy, sys, os, numpy as np; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree; H = os.path.dirname(os.path.abspath(__file__)); D = {}
for p in (sys.argv[-1], H+"/../v08_game/CliffGame_v08.blend"):
    with bpy.data.libraries.load(p) as (s, d): d.objects = [n for n in s.objects if n.startswith("COL_") is False]
    D.update({o.name: o for o in d.objects})
T = lambda o: BVHTree.FromPolygons([v.co for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons]); dn = V((0, 0, -1)); BAD = 0
for r, c in [("Cliff_Steep_Top_"+k, "Cliff_Snow_Cap_"+k) for k in "ABCDE"]+[(f"Cliff_Step_{L}_{t}3", f"Cliff_Snow_Cap_Step_{L}_{t}") for L in ("Gully", "Nose") for t in ("Up", "Down")]:
    A, B = T(D[r]), T(D[c]); n = up = 0; m = 0.; P = []; y1 = max(v.co.y for v in D[c].data.vertices)
    for x in np.arange(-3.95, 4, .1):
        for y in np.arange(-2, y1, .1):
            h = A.ray_cast(V((x, y, 20)), dn)[0]; bk = A.ray_cast(V((x, y-.8, 20)), dn)[0]
            if h is None or h.z < 5.6 or bk is None or bk.z < h.z-1.0: continue
            k = B.ray_cast(V((x, y, 20)), dn)[0]; n += 1; q = h.z-(k.z if k else -9)
            if q > .02: up += 1; m = max(m, min(q, 9)); P.append((round(x, 1), round(y, 1)))
    print("COVER", r, "rock showing %.1f%%, highest %.2f m" % (100*up/max(n, 1), m), P[::max(1, len(P)//8)][:8]); BAD += up > .01*n
    if "Step" in c:
        d = 1 if "Up" in c else -1; N = D["Cliff_Snow_Cap_A"]
        for x in (-4, 4): e = lambda o: np.array(sorted((round(v.co.y, 3), round(v.co.z, 3)) for v in o.data.vertices if abs(v.co.x-x) < 1e-3)); a, b = e(D[c]), e(N); b[:, 1] += 2 if x*d > 0 else 0; g = np.abs(a-b).max() if a.shape == b.shape else 9; print("CAP SIDE", c, x, "gap %.3f m" % g); BAD += g > .005
print("RESULT", "PASS" if not BAD else "FAULT %d" % BAD)
