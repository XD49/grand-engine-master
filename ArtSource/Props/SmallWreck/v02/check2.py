# blender -b --factory-startup -P check2.py      can the GAME'S body get in: 1.80 m tall, radius .35 + skin .04 (ValleySettings, Walker.cs), over a sill of up to .30. The pack reaches about .35 behind his middle, so it stays inside that round body
import sys, os, math, bpy; HC = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HC, HC+"/../v01"]; import wreck, tail2; from wreck import V; from mathutils.bvhtree import BVHTree
src = open(HC+"/../v01/check_wreck.py").read(); exec(src[src.index("def tree"):src.index("def clear_")])
def gap(T, p):
    """from his middle line to the nearest wall; the floor and the sill (its top is .34) are stepped over, not walls"""
    return min([d for z in [.45+i*.08 for i in range(14)] for q, n, i_, d in T.find_nearest_range(V((p[0], p[1], p[2]+z)), .9) if q.z > .36] or [.9])
def best(T, a, b, z, lo=-1.5, hi=1.5, ax=0):
    """the widest way: for each step along the hull the best place across it"""
    out = []
    for i in range(int((b-a)/.1)+1): y = a+i*.1; out.append((max(gap(T, (x, y, z(x, y)) if ax == 0 else (y, x, z(y, x))) for x in [lo+q*.05 for q in range(int((hi-lo)/.05)+1)]), round(y, 2)))
    return min(out)
s, w, pl, li, f = wreck.nose(); T = tree(s); print("N, mouth to the bed: tightest %.2f at y %.2f, needs .39" % best(T, -1.0, 3.4, lambda x, y: .05))
for nm, mk in [("v01", wreck.tail)]+[(f"door {d}", lambda d=d: tail2.tail2(0, d)) for d in (1.3, 1.5, 1.8)]:
    s, w, pl, li, f = mk(); T = tree(s); sill = lambda x, y: .30 if nm == 'v01' and -2.25 < x < -1.20 else .05; q = best(T, -2.6, -.6, sill, 1.8, 3.1, ax=1); top = [T.ray_cast(V((-1.45, y, 1.0)), V((0, 0, 1)))[0] for y in (2.2, 2.4, 2.6)]; r = best(T, 1.6, 2.9, lambda x, y: .05, -1.2, .6)
    print("T", nm, "| through the door: tightest %.2f at x %.2f |" % q, "inside past the bed %.2f at y %.2f |" % r, "needs .39 | headroom in the door", [round(p.z-(.34 if nm == 'v01' else .05), 2) if p else "open" for p in top])
    if nm != "v01": fl = .05; [print("   SHELTER", what, "mean %.2f worst %.2f" % (sum(z)/24, min(z))) for what, at, lo, hi in (("fire", f["fire"], .25, .65), ("standing beside the fire", f["man"], .5, 1.3), ("sitting on the case", (.98, 2.88), .3, .9), ("bed", f["bed"], .5, 1.3)) for z in [[rays(T, (*at, fl), a, lo, hi) for a in range(0, 360, 15)]]]
