# blender -b --factory-startup -P climb.py -- [reach]      which ledges can bare hands use? The rules of the old hand-way test (v05_way/check5.py): a floor flatter than 40 degrees with 1.2 m of free room over it;
# one step up = 0.35 m to the reach, the edge within 0.9 m in front of him, free air above him and over the edge. He may also walk between floors less than 0.35 m apart. He starts on the snow in front.
import bpy, sys, os, math, json, numpy as np; from collections import deque; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree
H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H); import crag; A = sys.argv[sys.argv.index("--")+1:]; REACH = float(A[0]) if A else 2.9; BACK = float(A[1]) if len(A) > 1 else 99.          # BACK: snow further into the hill than this is not walked on, so the way up must be on the rock
with bpy.data.libraries.load(H+"/Crag_v01.blend") as (a, b): b.objects = ["Crag_A", "Crag_A_Snow"]
v, f = [], []
for o in b.objects: k = len(v); v += [q.co.copy() for q in o.data.vertices]; f += [[i+k for i in p.vertices] for p in o.data.polygons]
T = BVHTree.FromPolygons(v, f); G = .2; X = np.arange(-20, 20, G); Y = np.arange(-8, 14, G); fl = {}; free = lambda p, d, l: T.ray_cast(p, d, l)[0] is None; UP, DN = V((0, 0, 1)), V((0, 0, -1))
for i, x in enumerate(X):
    for j, y in enumerate(Y):
        g = float(crag.ground(x, y)); L = []; z = 20.
        for _ in range(30):
            h = T.ray_cast(V((x, y, z)), DN)
            if h[0] is None or h[0].z < g+.02: break
            if h[1].z > .766 and free(h[0]+V((0, 0, .04)), UP, 1.2): L.append((h[0].z, 1))
            z = h[0].z-.03
        e = .3; n = math.hypot(float(crag.ground(x+e, y))-g, float(crag.ground(x, y+e))-g)/e; u = T.ray_cast(V((x, y, g+.04)), UP)
        if (u[0] is None or (u[0].z-g > 1.2 and u[1].z < 0)): L.append((g, 0 if n < math.tan(math.radians(42)) else 2))          # 0 = snow he can walk on, 2 = snow too steep to walk
        if L: fl[(i, j)] = L
seen, Q = {}, deque()
for j in range(0, 12):
    for i in range(len(X)):
        for z, k in fl.get((i, j), ()):
            if k == 0 and (i, j, z) not in seen: seen[(i, j, z)] = (None, 0.); Q.append((i, j, z))
D = [(a, b) for a in range(-4, 5) for b in range(-4, 5) if 0 < math.hypot(a, b)*G <= .9]
while Q:
    c = Q.popleft(); i, j, z = c; p = V((X[i], Y[j], z)); d0 = seen[c][1]; head = T.ray_cast(p+V((0, 0, .05)), UP, REACH+.4); room = 99 if head[0] is None else head[0].z-z
    for a, b in D:
        for z2, k in fl.get((i+a, j+b), ()):
            n = (i+a, j+b, z2); dz = z2-z
            if n in seen or k == 2 or (k == 0 and Y[j+b] > BACK) or dz > REACH or dz < -1.0: continue
            q = V((X[i+a], Y[j+b], z2))
            if abs(dz) <= .35:
                if max(abs(a), abs(b)) > 1: continue
            elif dz > 0:
                if room < dz+.3 or not free(V((p.x, p.y, z2+.3)), (q-p).to_2d().to_3d().normalized(), (q-p).to_2d().length+.05): continue
            elif max(abs(a), abs(b)) > 2: continue
            seen[n] = (c, max(d0, dz)); Q.append(n)
rockk = {(i, j, z): k for (i, j), L in fl.items() for z, k in L}
# join rock floors into ledges
todo = {c for c in rockk if rockk[c] == 1}; by = {}; [by.setdefault(c[:2], []).append(c) for c in todo]; out = []
while todo:
    s = [todo.pop()]; I = list(s)
    while s:
        i, j, z = s.pop()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            for c in by.get((i+a, j+b), ()):
                if c in todo and abs(c[2]-z) < .3: todo.discard(c); s.append(c); I.append(c)
    if len(I)*G*G >= .32: P = np.array([(X[i], Y[j], z) for i, j, z in I]); g = [z-float(crag.ground(X[i], Y[j]-.8)) for i, j, z in I]; out.append(dict(area=len(I)*G*G, mid=P.mean(0).tolist(), up=float(np.median(g)), hand=sum(c in seen for c in I) > len(I)*.4, top=max((c for c in I if c in seen), key=lambda c: -abs(X[c[0]]-P[:, 0].mean())-abs(Y[c[1]]-P[:, 1].mean()), default=None), pts=P.tolist()))
for d in out:
    c = d.pop("top"); w = []
    while c is not None: w.append(c); c = seen[c][0]
    w = w[::-1]; d["way"] = [(float(X[i]), float(Y[j]), z) for i, j, z in w]; st = [b[2]-a[2] for a, b in zip(w, w[1:]) if b[2]-a[2] > .35]; d["steps"] = [round(q, 1) for q in st]
out.sort(key=lambda d: d["mid"][2]); json.dump(out, open(H+"/ledges.json", "w")); hi = max((c[2] for c in seen if rockk[c] == 1), default=0); print("CLIMB reach", REACH, "ledges", len(out), "bare hands", sum(d["hand"] for d in out), "highest rock reached %.1f" % hi, "highest rock %.1f" % max(p.z for p in v))
for d in out: print("LEDGE %5.1f m2  at %5.1f %5.1f %5.1f  over the snow %4.1f  %s" % (d["area"], *d["mid"], d["up"], ("HAND %s" % d["steps"]) if d["hand"] else "-"))
