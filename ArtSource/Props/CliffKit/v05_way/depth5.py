# how deep and wide the places to rest are. blender -b --factory-startup -P depth5.py -- <way blend> <old hand blend> <steep blend>
# Floor counts when flatter than 40 degrees with 1.2 m of free room over it. Depth = unbroken floor front to back, at each 0.1 m of width.
import bpy, sys, numpy as np; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree
D = {}
for f in sys.argv[-3:]:
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects})
def way(name, cols):
    v, f = [], []
    for k in range(3):
        for n, x in ((cols[k], 0), ("Cliff_Steep_"+"ABC"[k], -8), ("Cliff_Steep_"+"BCA"[k], 8)): b = len(v); v += [q.co+V((x, 2*k, 8*k)) for q in D[n].data.vertices]; f += [[i+b for i in p.vertices] for p in D[n].data.polygons]
    T = BVHTree.FromPolygons(v, f); G = .1; fl = {}
    hollow = lambda p: (lambda u: u[0] is not None and u[1].z > .05)(T.ray_cast(p+V((0, 0, .03)), V((0, 0, 1))))      # the first rock over him shows its upper side: he is inside a piece, not on it
    for i in range(80):
        for j in range(125):
            z = 40.
            for _ in range(30):
                h = T.ray_cast(V((-3.95+i*G+.003, -3.95+j*G+.002, z)), V((0, 0, -1)))
                if h[0] is None: break
                if h[1].z > .766 and h[0].z > .5 and T.ray_cast(h[0]+V((0, 0, .03)), V((0, 0, 1)), 1.2)[0] is None and not hollow(h[0]): fl.setdefault((i, j), []).append(h[0].z)
                z = h[0].z-.02
    left = {(c, z) for c, L in fl.items() for z in L}; print("WAY", name)
    out = []
    while left:                                             # floors that join within 0.15 m are one place
        s = left.pop(); S = [s]; Q = [s]
        while Q:
            (i, j), z = Q.pop()
            for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                for q in fl.get((i+a, j+b), ()):
                    t = ((i+a, j+b), q)
                    if abs(q-z) < .15 and t in left: left.remove(t); S.append(t); Q.append(t)
        runs = []
        for i in {c[0] for c, _ in S}:
            J = sorted({c[1] for c, _ in S if c[0] == i}); best = n = 1
            for a, b in zip(J, J[1:]): n = n+1 if b == a+1 else 1; best = max(best, n)
            runs.append(best*G)
        out.append((np.median([z for _, z in S]), min(z for _, z in S), max(z for _, z in S), len(runs)*G, max(runs), float(np.median(runs)), len(S)*G*G))
    for m, a, b, w, d, t, ar in sorted(out):
        if ar > 1.0 and m < 22: print("   at %.1f m (%.1f to %.1f) | wide %.1f | deepest %.1f | typical %.1f | area %.1f" % (m, a, b, w, d, t, ar))
way("1b", ["Cliff_Hand_1", "Cliff_Hand_2", "Cliff_Hand_3"])
for m in "AB": way(m, [f"Cliff_Hand_{m}{k}" for k in (1, 2, 3)])
