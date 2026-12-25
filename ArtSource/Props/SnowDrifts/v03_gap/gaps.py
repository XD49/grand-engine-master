# blender -b --factory-startup -P gaps.py -- <out.json>     the game's closed-gap rule (CrashWatchRig.NarrowGaps) again in Blender, on CrashSite_v05 as it lies on seed 1, but on LEVEL ground.
import sys, os, json, math, collections, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; R_ = H+"/../../../Levels/CrashSite/"; sys.path.insert(0, R_+"v04_nose"); from lay import *
OUT = sys.argv[sys.argv.index("--")+1]; O = load([R_+"v05_nose/CrashSite_v05.fbx", R_+"v05_nose/CrashDrifts_col.fbx"]); print(sorted(O))
c15, s15 = math.cos(math.radians(15)), math.sin(math.radians(15))
def mod(x, z): dx, dz = x-8.2, z+129.5; return -(dx*c15-dz*s15), -(dx*s15+dz*c15)
L, G, T = lay(O, (0, 0)); T = T[2]
for n, (v, t) in O.items():
    if n not in L and n.startswith("HULL"): L[n] = (v, t)
F = Field(L, G); F.h.update({n: B.FromPolygons(v, t) for n, (v, t) in O.items() if n.startswith(("DEB", "ENG", "WING", "MRK_Bench", "MRK_Mid", "MRK_Tail"))}); MID = (-23.3, -157.8); PILE = (-24.71, -152.06); KEEP = [MID, PILE]; TRUE = [(-25.50,-161.75),(-25.75,-161.50),(-25.50,-161.50),(-25.25,-161.25),(-25.00,-161.25),(-25.25,-161.00),(-23.50,-159.50),(-23.25,-159.50),(-25.75,-159.25),(-25.50,-159.25),(-25.50,-159.00),(-25.25,-158.25)]
n = 137; x0, z0 = round((MID[0]-17)*4)/4, round((MID[1]-17)*4)/4; hy = np.zeros(n*n); thin = np.zeros(n*n, bool)
def free(x, y, h, r=.25):
    for t in np.arange(h+.3+r, h+1.8-r+.01, .1):
        for b in list(F.h.values())+list(F.b.values()):
            if b.find_nearest(V((x, y, t)), r)[0] is not None: return False
    return True
for k in range(n*n):
    x, y = mod(x0+(k % n)*.25, z0+(k//n)*.25); hy[k] = F.stand(x, y); thin[k] = free(x, y, hy[k])
closed = set()
def gaps():
    ok = lambda a, b: thin[b] and abs(hy[b]-hy[a]) <= .3
    st = min((k for k in range(n*n) if thin[k]), key=lambda k: math.hypot(x0+(k % n)*.25-PILE[0], z0+(k//n)*.25-PILE[1])); seen = {st}; q = collections.deque([st])
    while q:
        k = q.popleft()
        for dj in (-1, 0, 1):
            for di in (-1, 0, 1):
                i, j = k % n+di, k//n+dj
                if 0 <= i < n and 0 <= j < n and (m := j*n+i) not in seen and ok(k, m): seen.add(m); q.append(m)
    def run(k, di, dj):
        c, cur = 0, k
        for _ in range(4):
            i, j = cur % n+di, cur//n+dj
            if not (0 <= i < n and 0 <= j < n): return 4
            m = j*n+i
            if not thin[m] or hy[m]-hy[cur] > .3: break
            if hy[cur]-hy[m] > .3: return 4
            c += 1; cur = m
        return c
    def step(k, di, dj): i, j = k % n+di, k//n+dj; return 0 <= i < n and 0 <= j < n and ok(k, j*n+i)
    sg = lambda a: (a > 0)-(a < 0); on = lambda k, pi, pj, di, dj: step(k, pi, pj) or step(k, sg(pi+di), sg(pj+dj)) or step(k, sg(pi-di), sg(pj-dj)); out = {}
    for k in seen:
        x, z = x0+(k % n)*.25, z0+(k//n)*.25
        if math.hypot(x-MID[0], z-MID[1]) > 15 or any(math.hypot(x-a, z-b) < 1 for a, b in KEEP): continue
        for di, dj, most in ((1, 0, 1), (0, 1, 1), (1, 1, 0), (1, -1, 0)):
            if run(k, di, dj)+run(k, -di, -dj) <= most and on(k, -dj, di, di, dj) and on(k, dj, -di, di, dj): out[k] = (di, dj); break
    return out
ALL = {}
for _ in range(6):
    g = {k: v for k, v in gaps().items() if k not in ALL}
    if not g: break
    ALL.update(g)
    for k in g:                                                             # a closed cell is a box 0.25 m square: it takes the thin body's room round it
        for d in range(n*n):
            if abs(d % n-k % n) <= 1 and abs(d//n-k//n) <= 1: thin[d] = False
def under(x, y, z): return any(b.ray_cast(V((x, y, z+.4)), V((0, 0, 1)), 8)[0] is not None for b in F.h.values())
res = []
for k, d in ALL.items():
    w = (x0+(k % n)*.25, z0+(k//n)*.25); p = mod(*w); a = V((*mod(w[0]+d[0], w[1]+d[1]), 0))-V((*p, 0)); a.normalize(); m = {}
    for s in (1, -1):                                                       # the true gap: straight across at 0.6 m, to the first wall, and what is behind it 0.35 m on
        best = min(((h[3], nm) for nm, b in {**F.h, **F.b}.items() if (h := b.ray_cast(V((*p, hy[k]+.6)), a*s, 2))[0] is not None), default=(9, "nothing")); m[s] = best
    res.append(dict(world=w, at=p, z=float(hy[k]), across=[a.x, a.y], left=m[-1], right=m[1], inside=bool(under(*p, hy[k]))))
ins = [r for r in res if r["inside"]]; near = sum(min(math.dist(r["world"], t) for t in TRUE) < .4 for r in ins); hit = sum(min((math.dist(r["world"], t) for r in ins), default=9) < .4 for t in TRUE)
print(f"{len(res)} cells, {len(ins)} inside; the game: 12 inside, 12 outside. Of the game's 12 inside, {hit} are found within 0.4 m; of mine, {near} are at one of the game's")
for r in sorted(res, key=lambda r: r["inside"]): print("in " if r["inside"] else "out", r["world"], "gap %.2f" % (r["left"][0]+r["right"][0]), r["left"][1], "|", r["right"][1])
json.dump(res, open(OUT, "w"), indent=1)
