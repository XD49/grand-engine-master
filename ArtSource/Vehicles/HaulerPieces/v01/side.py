# blender -b --factory-startup -P side.py -- [piece ...] [+90 -45 ...]     study only: a hull rolled about its length. What does he walk on, does he get in, how high is it?
# roll +90 = the -y side goes down, roll -90 = the +y side goes down. The snow is flat at z = 0 and also lies inside. Sink = how deep the lowest part of the HULL (not wings, fin, beams) lies in the snow.
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); import bpy, numpy as np; from pieces import *; from mathutils.bvhtree import BVHTree; from collections import deque
R0, STEP, ST, SLOPE = .39, .25, .2, math.cos(math.radians(40)); NAMES = [*HULLS, "Hauler_HullSlice"]
def hull_pts(name):
    s, info = make(name)
    if name in HULLS: h, cx = info["h"], info["cx"]; a, b = h.rows[h.in0], h.rows[h.in1]; return [p for p in s.v if abs(p.y) < 2.95 and BOT-.05 < p.z < BOT+H+.12 and a-cx-.3 < p.x < b-cx+.3]
    return list(s.v)
def turn(name, roll, sink, pitch=0.):
    """-> the matrix that lays the piece down"""
    M = RY(pitch) @ RX(roll); return MV(0, 0, -sink-min((M @ p).z for p in hull_pts(name))) @ M
def test(name, roll, sink, parts, pitch=0.):
    M = turn(name, roll, sink, pitch); I = M.inverted(); v, f = [], []
    for V_, F in parts: n = len(v); v += [M @ p for p in V_]; f += [tuple(i+n for i in q) for q in F]
    B = BVHTree.FromPolygons(v, f); s, info = make(name); hp = hull_pts(name); lo, hi = min(p.x for p in hp), max(p.x for p in hp); X = np.arange(lo-4, hi+4, ST); Y = np.arange(-9, 9.01, ST); node = {}; UP = V((0, 0, 1))
    def free(x, y, g):
        for z in (g+STEP+.05+R0, g+1.05, g+1.80-R0):
            c = V((x, y, z)); q = B.find_nearest(c)
            if q[3] is not None and q[3] < R0: return False
            h = B.ray_cast(c, UP, 60)
            if h[0] and h[1].z > 0: return False
        return True
    for i, x in enumerate(X):
        for j, y in enumerate(Y):
            L = [0.]; z = 9.
            while True:
                q = B.ray_cast(V((x, y, z)), -UP, z+.01)
                if not q[0]: break
                if q[1].z > SLOPE: L.append(q[0].z)
                z = q[0].z-.02
                if z <= 0: break
            for g in L:
                if free(x, y, g): node.setdefault((i, j), []).append(g)
    seen = set(); Q = deque()
    for (i, j), L in node.items():
        if (i in (0, len(X)-1) or j in (0, len(Y)-1)) and 0. in L: seen.add((i, j, 0.)); Q.append((i, j, 0.))
    while Q:
        i, j, g = Q.popleft()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            for k in node.get((i+a, j+b), ()):
                if abs(k-g) <= STEP and (i+a, j+b, k) not in seen: seen.add((i+a, j+b, k)); Q.append((i+a, j+b, k))
    ins = []; roof = []; deep = []
    for i, j, g in seen:
        p = I @ V((X[i], Y[j], g+.9))
        if name in HULLS: h, cx = info["h"], info["cx"]; k = h.rows[h.in0]-cx+.3 < p.x < h.rows[h.in1]-cx-.3 and abs(p.y) < 2.5 and DECK < p.z < BOT+H-.1
        else: k = lo+.3 < p.x < hi-.3 and abs(p.y) < 2.5 and .1 < p.z < 4.4
        if not k: continue
        q = B.ray_cast(V((X[i], Y[j], g+1.)), UP, 30); ins.append((p.x, g)); roof.append(q[0].z-g if q[0] else 99)
    al = [1 for (i, j), L in node.items() for g in L if name in HULLS and (lambda p: info["h"].rows[info["h"].in0]-info["cx"]+.3 < p.x < info["h"].rows[info["h"].in1]-info["cx"]-.3 and abs(p.y) < 2.5 and DECK < p.z < BOT+H-.1)(I @ V((X[i], Y[j], g+.9)))]
    r = np.array(roof) if roof else np.zeros(0); a = ST*ST; T_ = max((M @ p).z for p in s.v); low = min((M @ p).z for p in s.v)
    return dict(inside=round(len(ins)*a, 1), standable=round(len(al)*a, 1), roofed=round(float((r < 90).sum())*a, 1), head=round(float(np.median(r[r < 90])), 1) if (r < 90).any() else 0, snow=round(100*sum(g < .01 for _, g in ins)/max(1, len(ins))), x=(round(min(p for p, _ in ins), 1), round(max(p for p, _ in ins), 1)) if ins else None, top=round(T_, 1), deepest=round(low, 1), pivot=round((M @ V((0, 0, -lift(name)))).z, 2))
if __name__ == "__main__":
    A = sys.argv[sys.argv.index("--")+1:]; bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link; N = [n for n in NAMES if n in A] or NAMES; RR = [int(a) for a in A if a.lstrip("+-").isdigit()] or [0, 30, 45, 60, 75, 90, 105, 120, 180, -30, -45, -60, -75, -90, -105, -120]
    for n in N:
        _, parts = solid(n, L)
        for r in RR:
            for sk in ((.30,) if "quick" in A else (.15, .30, .45, .60)): print("SIDE", n[7:], f"roll {r:+d} sink {sk:.2f}", test(n, r, sk, parts), flush=True)
