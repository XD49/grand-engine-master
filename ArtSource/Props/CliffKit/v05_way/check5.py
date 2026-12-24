# the test of v03 (check3.py) for hand ways A and B with their cones and notches. blender -b --factory-startup -P check5.py -- <way blend> <steep blend>
# The top counts as reached when he stands 3.5 m behind the front of row 3, in the notch or higher. Floors on the cone itself do not count as "outside".
# Every spot can have several floors (a shelf lies under the rock of the next one). A place to stand: flatter than 40 degrees, 1.2 m of free room over it.
# A step: 0.35 to 3.2 m up, the edge within 0.9 m in front of him, 0.4 m of floor behind it, 0.25 m to each side, and free air above him and over the edge.
import bpy, sys, os, math, numpy as np; from collections import deque; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree
D = {}; REACH = float(os.environ.get("REACH", 3.2))
for f in sys.argv[-2:]:
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects})
ROW = lambda l, r, m="A": ([("Cliff_Hand_Cone_"+m, 0, 0, 0)] if type(m) is str else [("Cliff_Hand_Cone_A", 0, 0, 0)])+[(n, x, 2*k, 8*k) for k in range(3) for n, x in (("Cliff_Steep_"+l[k], -8), (f"Cliff_Hand_{m}{k+1}" if type(m) is str else "Cliff_Steep_"+m[k], 0), ("Cliff_Steep_"+r[k], 8))]
def test(name, items):
    v, f = [], []
    for n, x, y, z in items: k = len(v); v += [q.co+V((x, y, z)) for q in D[n].data.vertices]; f += [[i+k for i in p.vertices] for p in D[n].data.polygons]
    v += [V((-30, -30, 0)), V((30, -30, 0)), V((30, 30, 0)), V((-30, 30, 0))]; f.append([len(v)-4+i for i in range(4)]); T = BVHTree.FromPolygons(v, f); cn = D[items[0][0]].data; CT = BVHTree.FromPolygons([q.co for q in cn.vertices], [p.vertices[:] for p in cn.polygons]); hc = lambda c: (CT.ray_cast(V((x0+c[0]*G+.003, y0+c[1]*G+.002, 40)), V((0, 0, -1)))[0] or V((0, 0, 0))).z; G = .1; x0, y0, nx, ny = -11.95, -3.95, 240, 125; fl = {}
    free = lambda p, d, l: T.ray_cast(p, d, l)[0] is None
    hollow = lambda p: (lambda u: u[0] is not None and u[1].z > .05)(T.ray_cast(p+V((0, 0, .03)), V((0, 0, 1))))      # the first rock over him shows its upper side: he is inside a piece, not on it
    for i in range(nx):
        for j in range(ny):
            z = 40.
            for _ in range(30):
                h = T.ray_cast(V((x0+i*G+.003, y0+j*G+.002, z)), V((0, 0, -1)))
                if h[0] is None: break
                if h[1].z > .766 and h[0].z > -.01 and free(h[0]+V((0, 0, .03)), V((0, 0, 1)), 1.2) and not hollow(h[0]): fl.setdefault((i, j), []).append(h[0].z)
                z = h[0].z-.02
    near = lambda c, z, t: next((q for q in fl.get(c, ()) if abs(q-z) < t), None); seen = {}; Q = deque()
    for c, L in fl.items():
        for z in L:
            if z < .05 and c[1] < 30: seen[(c, z)] = None; Q.append((c, z))
    while Q:
        (i, j), z = Q.popleft(); p = V((x0+i*G+.003, y0+j*G+.002, z))
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            q = near((i+a, j+b), z, .15)
            if q is not None and ((i+a, j+b), q) not in seen: seen[((i+a, j+b), q)] = ((i, j), z); Q.append(((i+a, j+b), q))
            for k in range(1, 10):
                for q in fl.get((i+a*k, j+b*k), ()):
                    if not .35 < q-z <= REACH or near((i+a*(k-1), j+b*(k-1)), q, .15) is not None and k > 1: continue
                    run = [near((i+a*(k+m), j+b*(k+m)), q+0, .3) for m in range(5)]; t = ((i+a*(k+2), j+b*(k+2)), run[2])
                    if None in run or t in seen or any(near((t[0][0]+b*m, t[0][1]+a*m), run[2], .3) is None for m in (-2, 2)): continue
                    if free(p+V((0, 0, .05)), V((0, 0, 1)), q-z+.35) and free(p+V((0, 0, q-z+.35)), V((a, b, 0)), (k+4)*G): seen[t] = ((i, j), z); Q.append(t)
    X = lambda c: x0+c[0]*G; high = max(seen, key=lambda s: s[1]); top = [s for s in seen if s[1] > float(os.environ.get("TOP", 21.4)) and y0+s[0][1]*G > 7.5]; out = [s for s in seen if abs(X(s[0])) > 4.3 and max(1, hc(s[0])+.3) < s[1] < 23.2]
    print("CLIMB", name, "| highest floor reached %.1f m" % high[1], "| the top:", "REACHED" if top else "NOT reached", "| floors reached outside the hand column:", len(out), [(round(X(s[0]), 1), round(s[1], 1)) for s in out[::max(1, len(out)//5)]][:5])
    p = min(top, key=lambda s: abs(X(s[0]))) if top else high; L = []
    while seen[p] is not None:
        if p[1]-seen[p][1] > .35: L.append((round(X(p[0]), 1), round(p[1]-seen[p][1], 1), round(p[1], 1)))
        p = seen[p]
    print("   steps (x, step, height):", L[::-1])
    for lo in range(0, 24, 3): print("   floors %d-%d m:" % (lo, lo+3), sorted({(round(X(c)*2)/2, round(z, 1), "R" if (c, z) in seen else "-") for c, L in fl.items() if abs(X(c)) < 4 for z in L if max(lo, .4) <= z < lo+3})[::12]) if "-v" in sys.argv else 0
    return bool(top) and not out
ok = [test(m+" "+a+" "+b, ROW(a, b, m)) for m in "AB" for a, b in (("ABC", "BCA"), ("CCC", "AAA"), ("BAB", "CBC"))]
ctl = [test("CONTROL, cone but steep walls only: must fail", ROW("ABC", "BCA", ("B", "C", "A"))), test("CONTROL, cone and steep shelf column: must fail", ROW("ABC", "BCA", ("Shelf_6", "Shelf_4", "Shelf_2")))]
print("RESULT", "a bare-hand way exists in A and in B, and only there" if all(ok) and not any(ctl) else "FAULT")
