# blender -b --factory-startup -P ledges.py      for each find of the Level Designer: which ledge lies near it, and what is the longest climb without a resting place on the best way up?
# A resting place = a floor flatter than 40 degrees, at least two points of 0.5 m side by side, with 1.2 m free over it. A climb goes from one floor to a higher one: over ground of 42 degrees or steeper, at most 6.5 m sideways, free air over him all the way up, free air over the upper edge.
# NOT tested: how steep or smooth the face is, or whether the game's own climbing code finds a hold on it
import bpy, sys, os, math, json, heapq, numpy as np; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree
H = os.path.dirname(os.path.abspath(__file__)); LD = H+"/../../../../reports/level/ld-cliff-patch-1/"; J = json.load(open(LD+"patch.json")); LAND = np.load(LD+"patch_height.npy"); GH = LAND+np.load(H+"/heap.npy"); BAND = json.load(open(H+"/band.json"))
with bpy.data.libraries.load(H+"/Lumps_v02.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_") and not n.endswith(("_Mid", "_Far"))]
D = {o.name: ([v.co.copy() for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons]) for o in b.objects}; G, W, NL = .5, 48, 8; UP, DN = V((0, 0, 1)), V((0, 0, -1)); OUT = []
def hh(x, y): u, v = x/.5, y/.5; i, j = min(max(int(v), 0), 799), min(max(int(u), 0), 799); p, q = u-j, v-i; return (GH[i, j]*(1-p)+GH[i, j+1]*p)*(1-q)+(GH[i+1, j]*(1-p)+GH[i+1, j+1]*p)*q
for k, F in enumerate(J["patch"]["finds"]):
    cx, cy = F["patch_xy"]; vs, fs = [], []
    for o in BAND:
        if abs(o["x"]-cx) > W+14 or abs(o["y"]-cy) > W+14: continue
        M = Matrix.Translation((o["x"], o["y"], o["z"])) @ Matrix.Rotation(o["turn"], 4, "Z") @ Matrix.Scale(o["size"], 4)
        for e in ("", "_Snow"): v, f = D["Rock_"+o["lump"]+e]; n = len(vs); vs += [M @ q for q in v]; fs += [[i+n for i in p] for p in f]
    T = BVHTree.FromPolygons(vs, fs); X = np.arange(max(1, cx-W), min(399, cx+W), G); Y = np.arange(max(1, cy-W), min(399, cy+W), G); Z = np.full((len(X), len(Y), NL), np.nan); K = np.zeros(Z.shape, int); free = lambda p, d, l: T.ray_cast(p, d, l)[0] is None
    for i, x in enumerate(X):
        for j, y in enumerate(Y):
            g = hh(x, y); z = g+45; n = 0
            for _ in range(40):
                h = T.ray_cast(V((x, y, z)), DN)
                if h[0] is None or h[0].z < g+.02 or n == NL-1: break
                if h[1].z > .766 and free(h[0]+V((0, 0, .04)), UP, 1.2): Z[i, j, n] = h[0].z; K[i, j, n] = 1; n += 1
                z = h[0].z-.03
            u = T.ray_cast(V((x, y, g+.04)), UP); s = math.degrees(math.atan(math.hypot(hh(x+.5, y)-hh(x-.5, y), hh(x, y+.5)-hh(x, y-.5))))
            if s < 40 and (u[0] is None or (u[0].z-g > 1.2 and u[1].z < 0)): Z[i, j, n] = g; K[i, j, n] = 2
    ok = np.zeros(Z.shape, bool)                                         # a floor needs a neighbour at about its height
    for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)): N = np.roll(Z, (a, b), (0, 1)); ok |= np.nanmin(np.nan_to_num(np.abs(Z[:, :, :, None]-N[:, :, None, :]), nan=9.), axis=3) < .3
    Z[~ok] = np.nan; best = np.full(Z.shape, 99.); prev = {}; Q = []
    # he starts on open snow below the steep ground, on the valley's side
    I = [min(800, int(y/.5)) for y in Y]; JX = [min(800, int(x/.5)) for x in X]; base = LAND[np.ix_(I, JX)].T; low = F["height_m"]-F["climb"]*.8
    for q in zip(*np.where((K == 2) & ok & ((base < min(low, F["height_m"]-6))[:, :, None]))): best[q] = 0; heapq.heappush(Q, (0., 0., *map(int, q)))
    R = 13
    while Q:
        c, len_, i, j, n = heapq.heappop(Q)
        if c > best[i, j, n]: continue
        z = Z[i, j, n]; p = V((X[i], Y[j], z)); up = T.ray_cast(p+V((0, 0, .05)), UP, 12.); room = 99 if up[0] is None else up[0].z-z
        i0, i1, j0, j1 = max(0, i-R), min(len(X), i+R+1), max(0, j-R), min(len(Y), j+R+1); sub = Z[i0:i1, j0:j1]; dz = sub-z; ii, jj = np.mgrid[i0:i1, j0:j1]; d = np.hypot(ii-i, jj-j)[:, :, None]*G
        with np.errstate(invalid="ignore"): walk = (np.abs(dz) <= .5) & (d < .75); fall = (dz < 0) & (dz > -1.5) & (d < 1.1); cl = (dz > .5) & (dz < 11) & (d <= .9+1.1*dz) & (dz+.3 < room); m = walk | fall | cl
        cost = np.where(cl, np.maximum(c, np.nan_to_num(dz)), c); m &= cost < best[i0:i1, j0:j1]-.05
        for a, b, l in zip(*np.where(m)):
            q = (a+i0, b+j0, l); cc = float(cost[a, b, l])
            if cl[a, b, l]:
                t = V((X[q[0]], Y[q[1]], sub[a, b, l])); s_ = V((p.x, p.y, t.z+.3)); w = t-s_; w.z = 0
                if w.length > .01 and not free(s_, w.normalized(), w.length): continue
            best[q] = cc; prev[q] = (i, j, n); heapq.heappush(Q, (cc, len_+1, *map(int, q)))
    dd = np.hypot(X[:, None]-cx, Y[None, :]-cy)[:, :, None]; near = []
    for q in zip(*np.where(~np.isnan(Z) & (dd < 12) & (best < 98) & (K == 1))):
        i, j, n = q; area = sum(np.nanmin(np.append(np.abs(Z[i+a, j+b]-Z[q]), 9)) < .4 for a in (-1, 0, 1) for b in (-1, 0, 1) if 0 <= i+a < len(X) and 0 <= j+b < len(Y))
        if area >= 5: near.append((float(np.hypot(dd[i, j, 0], Z[q]-F["height_m"]))+1.5*max(0, best[q]-2.9), q))
    print(f"FIND {k+1}: floors {int((K == 1).sum())}, reached with no climb over 10 m {int(((best <= 10) & (K == 1)).sum())}, over 5 m {int(((best <= 5) & (K == 1)).sum())}, wide enough and near {len(near)}")
    if not near: continue
    _, q = min(near); way = [q]
    while way[-1] in prev: way.append(prev[way[-1]])
    way = [(float(X[i]), float(Y[j]), float(Z[i, j, n])) for i, j, n in way[::-1]]; st = [b[2]-a[2] for a, b in zip(way, way[1:]) if b[2]-a[2] > .5]; at = way[-1]
    print("   ledge at", [round(c, 1) for c in at], "%.1f m from the point," % math.dist((cx, cy, F["height_m"]), at), "longest climb without a rest %.1f m," % best[q], "climbs", [round(s, 1) for s in st], "up in all %.1f" % (at[2]-way[0][2])); OUT.append(dict(find=k+1, at=at, longest=float(best[q]), climbs=st, way=way))
json.dump(OUT, open(H+"/finds.json", "w"))
