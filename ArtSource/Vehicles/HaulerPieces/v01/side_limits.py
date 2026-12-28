# blender -b --factory-startup -P side_limits.py      study only: how far a piece on its side may roll, sink and pitch and still be walked into
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); from side import *
bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link
for n in NAMES:
    _, parts = solid(n, L)
    for s in (1, -1):
        for sk in (.1, .2, .3, .4, .5, .6, .8, 1.0): print("SINK", n[7:], f"{s*90:+d}", sk, {k: v for k, v in test(n, s*90, sk, parts).items() if k in ("inside", "roofed", "head", "snow", "pivot", "x")}, flush=True)
        for sk in (.2, .4, .6):
            print("ROLL", n[7:], f"{'+' if s > 0 else '-'} sink {sk}", {r: test(n, s*r, sk, parts)["inside"] for r in range(20, 181, 10)}, flush=True)
            print("PITCH", n[7:], f"{'+' if s > 0 else '-'} sink {sk}", {p: test(n, s*90, sk, parts, p)["inside"] for p in (-10, -8, -6, -4, -2, 0, 2, 4, 6, 8, 10)}, flush=True)
# the page's limits, all together: roll x sink x pitch. The least and the most floor he reaches (square metres)
LIM = {("Hauler_Nose", 1): (-4, 4), ("Hauler_Nose", -1): (-2, 4), ("Hauler_Mid", 1): (-4, 0), ("Hauler_Mid", -1): (-2, 0), ("Hauler_Tail", 1): (-4, 2), ("Hauler_Tail", -1): (-4, 2), ("Hauler_HullSlice", 1): (-6, 6), ("Hauler_HullSlice", -1): (-6, 6)}
for (n, s), pp in LIM.items():
    _, parts = solid(n, L); R = {(r, k, p): test(n, s*r, k, parts, p) for r in (80, 85, 90, 95, 100, 105, 110) for k in (.3, .4, .5, .6) for p in sorted({pp[0], pp[0]/2, 0, pp[1]/2, pp[1]})}
    w = min(R, key=lambda q: R[q]["inside"]); print("BOX", n[7:], f"{s*90:+d}", "pitch", pp, "cases", len(R), "least", R[w]["inside"], "at", w, "most", max(q["inside"] for q in R.values()), "roofed least", min(q["roofed"] for q in R.values()), "headroom least", min(q["head"] for q in R.values()), "deepest", min(q["deepest"] for q in R.values()), "top", max(q["top"] for q in R.values()), flush=True)
