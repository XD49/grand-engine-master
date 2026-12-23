# reads the finished pieces, builds walls out of them and looks for any place a bare hand could take. blender -b --factory-startup -P check2.py -- <blend>
# A hold is 0.5 m wide or more (the game wants 0.24 m free on each side of the hand); the last 1.2 m under the wall's own top is left out, the top is where he wants to be.
# A hold = going up at most 0.69 m the face goes back 0.4 m or more (0.4 m deep, no steeper than 60 degrees). Read with level rays every 5 cm, from three sides, so tops hidden behind a lip count too.
import bpy, os, sys, math, numpy as np; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
with bpy.data.libraries.load(sys.argv[-1]) as (s, d): d.objects = [n for n in s.objects]
D = {o.name: o for o in d.objects if o}; P = "Cliff_Steep_"; ST = .05; TAN = math.tan(math.radians(60)); BAD = 0
def wall(items):
    v, f = [], []
    for n, x, y, z, yaw in items:
        M = Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(yaw), 4, "Z"); k = len(v); v += [M @ q.co for q in D[P+n].data.vertices]; f += [[i+k for i in p.vertices] for p in D[P+n].data.polygons]
    return BVHTree.FromPolygons(v, f)
def holds(T, x0, x1, top, yaw=0, org=(0, 0)):
    a = math.radians(yaw); d = V((-math.sin(a), math.cos(a), 0)); r = V((math.cos(a), math.sin(a), 0)); X = np.arange(x0, x1, ST); Z = np.arange(.05, top-.02, ST); Y = np.full((len(X), len(Z)), np.nan)
    for i, x in enumerate(X):
        for j, z in enumerate(Z):
            h = T.ray_cast(V((*org, z))+r*float(x)-d*25, d, 60)[0]
            if h: Y[i, j] = (h-V((*org, z))).dot(d)
    n = int(.4*TAN/ST); run = np.full(Y.shape, -9.)
    for k in range(1, n+1): run[:, :-k] = np.fmax(run[:, :-k], np.where(k*ST <= (Y[:, k:]-Y[:, :-k])*TAN+1e-6, Y[:, k:]-Y[:, :-k], -9))
    return X, Z, Y, run
def report(name, items, x0, x1, top, want=(), bow=None, **k):
    global BAD
    T = wall(items); X, Z, Y, run = holds(T, x0, x1, top, **k); H = run >= .4; H[:, Z > top-1.2] = False; W = 10
    if bow:                                                                # an end piece: look only at the part of the bow that faces this way
        a = math.radians(k["yaw"]); r = 5.2/math.radians(70); px = (X[:, None]*math.cos(a)-Y*math.sin(a))*bow; H &= np.abs(np.degrees(np.arcsin(np.clip((px+1.2)/r, 0, 1)))-abs(k["yaw"])) <= 14
    ok = np.zeros(H.shape, bool)
    for i in range(len(X)-W+1): q = H[i:i+W].all(0); ok[i:i+W] |= q
    raw = int(H.sum()); H = ok; gaps = int(np.isnan(Y).sum()); left = H.copy()
    for cx, z, w in want: left &= ~((np.abs(X-cx)[:, None] < w) & (Z-z > -1.15)[None, :] & (Z-z < .6)[None, :])
    i, j = np.nonzero(left); near = [(round(float(X[a]), 1), round(float(Z[b]), 1), round(float(run[a, b]), 2)) for a, b in zip(i, j)][::max(1, len(i)//8)]; lv = sorted({round(float(Z[b]), 1) for b in j}); BAD += len(i); print("WALL", name, "| rays through:", gaps, "| single rays", raw, "| holds off the shelves:", len(i), "e.g. x, z, depth", near, "| deepest run off shelf %.2f" % max(-9, np.nanmax(np.where(H & ~left, -9, run))), end=" ")
    for cx, z, w in want: q = H & (np.abs(X-cx)[:, None] < w) & (np.abs(Z-z)[None, :] < .55); print("| shelf at", round(float(Z[np.nonzero(q)[1]].mean()), 2) if q.any() else None, "wide", round(float(q.any(1).sum()*ST), 1), "deep", round(float(np.max(run[q])), 2) if q.any() else 0, end=" ")
    print()
def border():
    import face as F; z = np.linspace(0, 8, 121)[None, :]*np.ones((2, 1)); x = np.array([[-4.], [4.]])*np.ones((1, 121)); b = F.legal(F.shared(x, z)[0], x, z); k = np.abs(b[0]-b[1]).argmax(); print("ENDS law", np.abs(b[0]-b[1]).max(), "at", z[0, k], b[:, k])
    E = {}
    for n, o in D.items():
        if "_Out" in n or "_In" in n or "flat" in n: continue
        c = [v.co for v in o.data.vertices]
        for side, x in (("L", -4), ("R", 4)):
            if ("End_L" in n and side == "L") or ("End_R" in n and side == "R"): continue
            E[n+side] = sorted((round(p.z, 4), round(p.y, 4)) for p in c if abs(p.x-x) < 1e-4 and p.y < 2.6 and p.z > -.01)
    r = E[P+"AL"]; w = max(max(abs(a-b) for p, q in zip(sorted(set(e)), sorted(set(r))) for a, b in zip(p, q)) if len(set(e)) == len(set(r)) else 9 for e in E.values()); print("ENDS", len(E), "ends, worst difference %.4f m" % w)
if __name__ == "__main__":
    border()
    for n in ("A", "B", "C"): report("three rows of "+n, [(n, x, 2*r, 8*r, 0) for r in range(3) for x in (-8, 0, 8)], -4, 4, 24)
    report("mixed A B C", [("ABC"[(i+r) % 3], 8*i, 2*r, 8*r, 0) for r in range(3) for i in range(4)], -4, 28, 24)
    report("shelf column", [(("Shelf_6", "Shelf_4", "Shelf_2")[r] if i == 1 else "ABC"[(i+r) % 3], 8*i, 2*r, 8*r, 0) for r in range(3) for i in range(3)], -4, 20, 24, [(8, 5.75, 3.7), (7.8, 11.9, 3.7), (8.2, 18.05, 3.7)])
    c = math.cos(math.pi/4)
    for nm, s in (("Out", 1), ("In", -1)):
        it = [q for r in range(3) for q in ((f"{nm}_Row{r+1}", 0, 2*r, 8*r, 0), ("A", -8, 2*r, 8*r, 0), ("B", 8*c-s*2*r*c, s*8*c+2*r*c, 8*r, 45*s))]
        report(nm+" corner, first arm", it, -6, -.0, 24); report(nm+" corner, second arm", it, 0, 6, 24, yaw=45*s); report(nm+" corner, from the middle", it, -3, 3, 24, yaw=22.5*s)
    for nm, s in (("End_R", 1), ("End_L", -1)):
        it = [q for r in range(3) for q in ((nm, 0, 2*r, 8*r, 0), ("A", -8*s, 2*r, 8*r, 0))]
        for y in (0, 23, 46, 69): report(f"{nm} turned {y}", it, *((-4, 2) if y == 0 else (-3, 9) if s > 0 else (-9, 3)), 24, yaw=y*s, bow=s)
    print("RESULT", "NO bare-hand way found" if not BAD else f"FAULT: {BAD} holds")
