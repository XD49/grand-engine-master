# The scout tower on the 1 m grid. Plain Python: python -B tower.py runs the test.
# Two upright slabs, 2 x 7 m each, a gap of 4 m between them, a stair in the gap, a platform on top. x runs across the gap: low slab x 0-1, gap 2-5, tall slab 6-7.
# FIVE MODULES: FOOT (8 m, once), SHAFT (4 m of both slabs), TURN (4 m of stair, one per 4 m of height), HEAD (platform, lamp, lookout), CROWN (the tall slab's last 5 m).
import os, sys, random; sys.dont_write_bytecode = True; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../compound_v04")
from stations import *; from collections import deque
D = range(7)
def foot(G, x=0, z=0):
    for s, x0, d in ((-1, 0, X), (1, 7, x_)):
        for y in D:
            for h in range(8): G[x+(0 if s < 0 else 6), y, z+h] = G[x+(1 if s < 0 else 7), y, z+h] = ("Block", 0)
            for k in range(1, 5):                                        # the foot spreads 4 m in steps: one slope, one upright block
                t = 9-2*k
                for h in range(t): G[x+x0+s*k, y, z+h] = ("Block", 0)
                G[x+x0+s*k, y, z+t] = ("Slope", (z_, d))
def shaft(G, x=0, z=0, n=4, both=True): [G.__setitem__((x+a, y, z+h), ("Block", 0)) for a in ((0, 1, 6, 7) if both else (6, 7)) for y in D for h in range(n)]
def turn(G, x=0, z=0):                                                   # up 2 m in the front lane, a landing at the tall slab, up 2 m in the back lane, a landing at the low slab
    for y in (0, 1): G[x+3, y, z] = G[x+4, y, z+1] = ("Stair", X); G[x+4, y, z] = ("Half", Z)
    for y in (2, 3): G[x+4, y, z+2] = G[x+3, y, z+3] = ("Stair", x_); G[x+3, y, z+2] = ("Half", Z)
    for y in range(4): G[x+5, y, z+1] = G[x+2, y, z+3] = ("Beam", X)
def head(G, x=0, z=0): [G.__setitem__((x+a, y, z-1), ("Beam", X)) for a in range(2, 6) for y in (4, 5, 6)]
def tower(turns=6, state="RUNNING", seed=1):
    G = {}; top = 4*turns; foot(G); [shaft(G, 0, z) for z in range(8, top, 4)]; [turn(G, 0, z) for z in range(0, top, 4)]; head(G, 0, top); shaft(G, 0, top, 5, False); R = random.Random(seed); keep = lambda k: True
    if state == "CRIPPLED":                                              # struck, still up: bites out of the edges, never near the stair
        for cx, cy, cz, r in ((0, 0, top-1, 2.3), (7, 6, top+4, 2.6), (7, 0, 14, 2.2), (0, 6, 11, 1.9)):
            for k in list(G):
                if G[k][0] == "Block" and sum((a-b)**2 for a, b in zip(k, (cx, cy, cz)))**.5 < r+R.uniform(-.5, .4) and not (k[0] in (1, 6) and k[1] < 5): del G[k]
    if state == "DEAD":                                                  # the low slab has snapped at 12 m, a tooth of it still stands behind the landings. Its upper half lies against the foot
        for k in list(G):
            x, y, z = k
            if x < 2 and z >= 12 and not (x == 1 and 1 <= y <= 3 and z < top-3-(y == 1)*3): del G[k]
            elif 2 <= x <= 5 and y < 4 and z < 11 or x == 2 and z == top-1 or z == top-1 and (x, y) in ((3, 6), (3, 5), (4, 6)): del G[k]
            elif x > 5 and z > top+1 and z > top+4-(y > 3)*R.randint(1, 3): del G[k]
        G[5, 3, top-2] = ("Block", 0)                                    # a broken block that holds up half of the last flight; from there it is one 1 m pull to the platform
        w = [(1, 5), (1, 5), (0, 4), (1, 5), (1, 5), (2, 6), (2, 6), (1, 5), (1, 4), (2, 5), (2, 4), (3, 4)]
        for i, (a, b) in enumerate(w):
            for y in range(a, b+1):
                h = 11-i+(1 if y in (a, b) and R.random() < .3 else 0)-(R.randint(1, 3) if y in (a, b) and i > 3 else 0)
                for z in range(max(h, 0)):
                    if (-1-i, y, z) not in G or G[-1-i, y, z][0] == "Slope": G[-1-i, y, z] = ("Block", 0)
        [G.setdefault(k, ("Rubble", 0)) for k in ((-13, 2, 0), (-12, 5, 0), (-9, 6, 0), (-10, 0, 0), (-6, -1, 0), (-14, 4, 0), (2, 5, 0), (3, 1, 0), (4, 2, 0), (-3, 7, 0))]
    F = reach(G); fell = [k for k in G if F.get(k, 99) > 3]; [G.pop(k) for k in fell]; return G, fell, max(F[k] for k in G)
def room(G, x, y, z):                                                    # free height over a floor at z, in metres
    for i in range(6):
        o = G.get((x, y, z+i))
        if o: return i+(.5 if o == ("Half", Z) else 0)
    return 9
def stand(G, x, y, z): o = G.get((x, y, z-1)); return room(G, x, y, z) >= 2.4 and (z == 0 if o is None else o[0] in ("Block", "Cast", "Stair", "Beam"))
def climb(G, hands, goal):                                               # from the snow to the platform. hands: he may also pull himself up 1 m
    Q = deque([(-16, 3, 0)]); P = {Q[0]: None}
    while Q:
        k = Q.popleft()
        if k == goal:
            w = []
            while k: w.append(k); k = P[k]
            return w[::-1]
        for a, b in D2:
            for d in (0, 1, -1):
                q = (k[0]+a, k[1]+b, k[2]+d)
                if q in P or abs(q[0]) > 18 or abs(q[1]) > 12 or not stand(G, *q) or d and not hands and "Stair" not in (G.get((k[0], k[1], k[2]-1), (0,))[0], G.get((q[0], q[1], q[2]-1), (0,))[0]): continue
                P[q] = k; Q.append(q)
if __name__ == "__main__":
    for n in (5, 6, 7):
        for st in ("RUNNING", "CRIPPLED", "DEAD"):
            G, fell, far = tower(n, st); g = (4, 4, 4*n); w = climb(G, st == "DEAD", g); lo = min(room(G, *k) for k in w) if w else 0; t = Mesh and sum(len(f[0])-2 for f in Dug(G).run())
            print(st, "turns", n, "| platform", 4*n, "m, top", max(k[2] for k in G)+1, "m | blocks", len(G), "tris", t, "| fell", len(fell), "farthest from support", far, "| way up", len(w) if w else None, "steps, least headroom", lo, "| hands needed" if w and climb(G, False, g) is None else "| stairs only")
