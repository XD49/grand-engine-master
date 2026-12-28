# blender -b --factory-startup -P walk.py -- [map]     can he step in? 30 cm step with 5 cm to spare, every way in, every sinking depth, tilted eight ways; and how wide the lane is
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); import bpy, numpy as np; from pieces import *; from mathutils.bvhtree import BVHTree; from collections import deque
bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link; ST, STEP, R0 = .1, .25, .39
WAYS = {"Hauler_Nose": {"torn side": (11.0, -2.0), "back": (12.2, 0)}, "Hauler_Mid": {"front": (1.6, 0), "side bite": (9.1, 2.0), "back doorway": (18.4, .5)}, "Hauler_Tail": {"front": (1.2, 0), "side doorway": (2.7, -2.0)}}
OUT_ = {"torn side": (0, -1), "back": (1, 0), "front": (-1, 0), "side bite": (0, 1), "back doorway": (1, 0), "side doorway": (0, -1)}
for name in HULLS:
    s, info = make(name); o, parts = solid(name, L); tv, tf = [], []
    for v, F in parts: n = len(tv); tv += v; tf += [tuple(i+n for i in f) for f in F]
    B = BVHTree.FromPolygons(tv, tf); h = info["h"]; cx = info["cx"]; lo, hi = h.rows[h.in0]-cx, h.rows[h.in1]-cx; X = np.arange(lo-5, hi+5, ST); Y = np.arange(-7, 7.01, ST); XX, YY = np.meshgrid(X, Y, indexing="ij")
    top = np.full(XX.shape, -9.); blk = {}
    for i, x in enumerate(X):
        for j, y in enumerate(Y):
            q = B.ray_cast(V((x, y, DECK+.6)), V((0, 0, -1)), 3); top[i, j] = q[0].z if q[0] and q[1].z > .3 else -9.
    # what stands in the body's way over the step, from z = 0 up: the lowest and highest steel between floor + .30 and head
    def blocked(G):
        W = np.zeros(XX.shape, bool)
        for i, x in enumerate(X):
            for j, y in enumerate(Y):
                g = G[i, j]; k = (i, j, round(g, 1))
                if k not in blk: z0 = g+STEP+.06; blk[k] = B.ray_cast(V((x, y, z0)), V((0, 0, 1)), 1.84-STEP-.06)[0] is not None or any(B.ray_cast(V((x, y, z)), V((0, 0, 1)), 50)[1] is not None and B.ray_cast(V((x, y, z)), V((0, 0, 1)), 50)[1].z > 0 for z in (z0, g+1.1, g+1.7)) or any(B.find_nearest(V((x, y, z)))[3] < .06 for z in (z0+.03, g+.7, g+1.1, g+1.5))
                W[i, j] = blk[k]
        return W
    from math import tan, radians, cos, sin
    ins = (XX > lo) & (XX < hi) & (abs(YY) < 2.45); D = V((*SLIDE[name], 0))
    def grow(W, r):
        n = int(r/ST+.5); O = W.copy()
        for a in range(-n, n+1):
            for b in range(-n, n+1):
                if a*a+b*b <= (r/ST)**2: O |= np.roll(np.roll(W, a, 0), b, 1)
        return O
    def go(sink, t, a, r=R0, only=None, full=False):
        """-> which ways in work; a = the direction that goes down"""
        gr = sink-LIFT+tan(radians(t))*(XX*cos(a)+YY*sin(a)); G = np.where(ins & (top > -5), top, np.maximum(gr, top)); W = blocked(G); O = ~grow(W, r); hit = np.zeros(XX.shape, bool)
        res = {}
        for w, p in WAYS[name].items():
            if only and w not in only: continue
            ox, oy = OUT_[w]; c = (p[0]-cx, p[1]); box = (abs(XX-c[0]) < 3.4)*(abs(YY-c[1]) < 3.4) if not full else np.ones(XX.shape, bool); st = np.unravel_index(np.argmin((XX-c[0]-ox*3.0)**2+(YY-c[1]-oy*3.0)**2+99*(~O)), XX.shape)
            en = [e for e in zip(*np.where(ins & O & (abs(XX-c[0]) < .5) & (abs(YY-c[1]) < .5)))]; seen = np.zeros(XX.shape, bool); seen[st] = True; Q = deque([st])
            while Q:
                i, j = Q.popleft()
                for u, v in ((i+1, j), (i-1, j), (i, j+1), (i, j-1)):
                    if 0 <= u < len(X) and 0 <= v < len(Y) and O[u, v] and box[u, v] and not seen[u, v] and abs(G[u, v]-G[i, j]) <= STEP: seen[u, v] = True; Q.append((u, v))
            res[w] = any(seen[e] for e in en); hit |= seen
        return res, G, O, hit
    if "map" in sys.argv: _, G, O, hit = go(.25, 0, 0, full=True); print("\n".join("MAP "+name[7:]+" "+"".join("#" if not O[i, j] else "." if hit[i, j] else "x" for i in range(0, len(X), 2)) for j in range(len(Y)-1, -1, -3)))
    for sink in (.10, .25, .40): print("WALK", name, f"sunk {sink*100:.0f} cm, level:", go(sink, 0, 0)[0], flush=True)
    for w in WAYS[name]:
        b = 0
        for r in np.arange(.4, 2.6, .1):
            if go(.25, 0, 0, r, [w])[0][w]: b = r
        print("LANE", name, w, f"{2*b:.1f} m wide", flush=True)
    bel = [p for p in tv if p.z < BOT+.03]; base = math.atan2(D.y, D.x)
    LIM = {"Hauler_Nose": (4, 4), "Hauler_Mid": (4, 2), "Hauler_Tail": (4, 4)}[name]         # the page's limits: along the slide, across it
    for sink in (.10, .25, .35 if name == "Hauler_Mid" else .40):                            # eight ways of tilting at the page's limit, and half of it
        bad = []; off = []
        for k in range(8):
            a = base+k*math.pi/4; t = 1/math.hypot(cos(a-base)/LIM[0], sin(a-base)/LIM[1])
            for q in (t, t/2):
                r = go(sink, q, a)[0]; bad += [(k*45, round(q, 1), w) for w in r if not r[w]]; g = min(sink-LIFT+tan(radians(q))*(p.x*cos(a)+p.y*sin(a))-p.z for p in bel); off += [(k*45, round(q, 1), round(g, 2))] if g < .03 else []
        print("LIMIT", name, f"sunk {sink*100:.0f}, tilt {LIM}: ways that fail", bad, "| belly off the ground", off, flush=True)
    for sink in (.10, .15, .20, .25, .30, .35, .40):
        r = {}
        for lab, a in (("slide edge down", base), ("the other end down", base+math.pi), ("left down", base+math.pi/2), ("right down", base-math.pi/2)):
            t = 0; why = "over 6"
            for q in np.arange(.5, 6.1, .5):
                gz = lambda p: sink-LIFT+tan(radians(q))*(p.x*cos(a)+p.y*sin(a))
                ok = go(sink, q, a)[0]
                if not all(ok.values()): why = "step: "+", ".join(k for k in ok if not ok[k]); break
                if min(gz(p)-p.z for p in bel) < .03: why = "belly off the ground"; break
                t = q
            r[lab] = f"{t:.1f} ({why})"
        print("TILT", name, f"sunk {sink*100:.0f}:", r, flush=True)
