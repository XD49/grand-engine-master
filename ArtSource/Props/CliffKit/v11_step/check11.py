# the wall test of v02 on the step columns, between plain walls that stand 2 m apart in height. blender -b --factory-startup -P check11.py -- <step blend> <top blend> <ledge blend> <steep blend>
import sys, os; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))+"/../v02"]; NEW = sys.argv[-4:-1]
import bpy, check2 as K, numpy as np
for f in NEW:
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    K.D.update({o.name.replace("Cliff_Step_", K.P+"Step_"): o for o in d.objects})
for n, o in K.D.items():                                                   # the sides must be the same as every other piece's, 2 m higher on the high side
    if "Step_" not in n or n[-1] == "3": continue
    ref = [v.co for v in K.D[K.P+"A"].data.vertices]; d = 1 if "Up" in n else -1; w = 0
    for x in (-4, 4):
        up = 2. if x*d > 0 else 0.; a = sorted({(round(v.co.z-up, 3), round(v.co.y, 3)) for v in o.data.vertices if abs(v.co.x-x) < 1e-4 and v.co.y < 2.6 and v.co.z-up > -.01}); b = sorted({(round(p.z, 3), round(p.y, 3)) for p in ref if abs(p.x-x) < 1e-4 and p.y < 2.6 and p.z > -.01}); w = max(w, max(abs(p-q) for i, j in zip(a, b) for p, q in zip(i, j)) if len(a) == len(b) else 9)
    print("SIDES", n, "worst difference %.4f m" % w, "" if w < .003 else "FAULT"); K.BAD += w >= .003
from mathutils import Vector as V
def floors(name, it, x0=-10, x1=10, top=24, tan=1.7321):
    """rays straight down every 5 cm, through all layers: is there a place 0.5 m wide and 0.4 m deep, no steeper than 60 degrees, with 0.25 m of free air over it, that a hand could reach from the front? It sees every side of a pillar or gully"""
    T = K.wall(it); X, Y = np.arange(x0, x1, .05), np.arange(-3, 9.5, .05); best = []
    H = {}
    for i, x in enumerate(X):
        for j, y in enumerate(Y):
            z = 40.
            while True:
                h = T.ray_cast(V((float(x), float(y), z)), V((0, 0, -1)), 60)
                if h[0] is None: break
                if h[1].z > 0 and h[0].z < top-1.2+lift(x) and h[0].z > .3: H.setdefault((i, j), []).append(h[0].z)
                z = h[0].z-.02
    for (i, j), zs in H.items():
        for z in zs:                                                        # a patch 0.5 m wide and 0.4 m deep, rising 0.69 m at most, whose every point lies within 60 degrees of this one, open to the front: 0.5 m in front of it there is air at hand height
            ok, zz = True, []
            for a in range(0, 11, 2):
                for b in range(0, 9, 2):
                    q = [w for w in H.get((i+a, j+b), ()) if abs(w-z) <= max(.05*np.hypot(a, b)*tan, .02)]; ok = ok and bool(q); zz += q[:1]
                if not ok: break
            if ok and max(zz)-min(zz) <= .69:
                c = V((float(X[i])+.2, float(Y[j])+.2, z+.35)); free = T.ray_cast(c, V((0, -1, 0)), 40)[0] is None and T.ray_cast(c, V((0, 0, 1)), .5)[0] is None
                if free: best.append((round(float(X[i])+.2, 1), round(float(Y[j])+.2, 1), round(z, 1)))
    s = sorted(set(best), key=lambda q: q[2]); print("FLOOR", name, "| places", len(s), "e.g. x, y, z", s[::max(1, len(s)//8)]); return len(s)
def plain(lo, hi): return [((("Top_" if r == 2 else "")+q), x, 2*r, 8*r+h, 0) for r in range(3) for q, x, h in (("A", -16, lo), ("B", -8, lo), ("C", 8, hi), ("A", 16, hi))]
lift = lambda x: 0
if "base" in os.environ.get("ONLY", "base"):
    it = [((("Top_" if r == 2 else "")+q), x, 2*r, 8*r, 0) for r in range(3) for q, x in (("A", -16), ("B", -8), ("A", 0), ("C", 8), ("A", 16))]
    b = K.BAD
    for yaw in (0, -30, 30): K.report(f"plain wall for comparison, seen {yaw} degrees round", it, *((-10, 10) if not yaw else (-4.5, 4.5)), 24, yaw=yaw)
    print("the slanted view of a plain wall: these are not counted"); K.BAD = b; floors("plain wall", it); floors("a wall with ledges, the test must find them", [(q, x, 2*r, 8*r, 0) for r in range(3) for q, x in (("B", -8), (("Ledge_4b", "Ledge_4", "Ledge_2")[r], 0), ("C", 8))])
for L in ("Gully", "Nose"):
    for t, d in (("Up", 1), ("Down", -1)):
        lo, hi = (0, 2) if d > 0 else (2, 0); it = []
        for r in range(3): it += [((("Top_" if r == 2 else "")+q), x, 2*r, 8*r+h, 0) for q, x, h in (("A", -16, lo), ("B", -8, lo), ("C", 8, hi), ("A", 16, hi))]+[(f"Step_{L}_{t}{r+1}", 0, 2*r, 8*r, 0)]
        K.report(f"{L} {t}, from the front", it, -10, 10, 24); lift = lambda x, d=d, c=dict(Gully=(.35, .75), Nose=(1.75, .55))[L]: 2*min(1, max(0, ((x-c[0])*d+c[1])/(2*c[1]))); K.BAD += floors(f"{L} {t}", it)
print("RESULT", "NO bare-hand way found" if not K.BAD else f"FAULT: {K.BAD} holds")
