# GRID-FRAME-1: sums for a floor on columns on a slope, and for the dead forest. Pure arithmetic, no game code.
# The floor is one flat level, n x n squares of 1 m, its uphill edge flush with the ground (the best case; a level that
# falls badly is up to 1 m higher: add 1 m to every column). The slope runs along the floor's own rows; row 0 is uphill.
# A floor square holds within REACH squares (4 ways) of a square with a column right under it (the rule of 20 Dec: 3).
# A column is a 0.5 x 0.5 m post in the middle of its square, built of parts 1 m and 2 m, its top at the floor's level.
# It must reach the lowest ground under its own foot, so no part of the foot hangs; what is too long sinks in.
import math, itertools, random
REACH = 3
def col(row, t):                      # length in whole m, and how far the foot's uphill edge sinks in
    need = (row + 0.75) * t; n = max(1, math.ceil(need - 1e-9)); return n, n - (row + 0.25) * t
def held(cols, n, holes=()):
    dist = {c: 0 for c in cols}; todo = list(cols)
    while todo:
        c = todo.pop(0)
        if dist[c] >= REACH: continue
        for d in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            q = (c[0] + d[0], c[1] + d[1])
            if 0 <= q[0] < n and 0 <= q[1] < n and q not in holes and q not in dist: dist[q] = dist[c] + 1; todo.append(q)
    return len(dist) == n * n - len(holes)
def fewest(n, t):
    cells = [(r, c) for r in range(n) for c in range(n)]
    for k in range(1, 6):
        best = None
        for cs in itertools.combinations(cells, k):
            if not held(cs, n): continue
            tot = sum(col(r, t)[0] for r, _ in cs)
            if best is None or tot < best[0]: best = (tot, cs)
        if best: return k, best
print("1. FEWEST COLUMNS that hold the whole floor (reach 3), the cheapest such set")
print("floor  slope | columns  their lengths (m)   wood, m  parts of 2 m + of 1 m | deepest sink of a foot, m | drop under the downhill edge, m")
for n in (3, 6):
    for deg in (10, 20, 35):
        t = math.tan(math.radians(deg)); k, (tot, cs) = fewest(n, t); ls = sorted(col(r, t)[0] for r, _ in cs)
        twos = sum(l // 2 for l in ls); ones = sum(l % 2 for l in ls); sink = max(col(r, t)[1] for r, _ in cs)
        print(f"{n} x {n}  {deg:2d}    | {k}        {str(ls):22} {tot:3d}      {twos} + {ones}                 | {sink:.2f}                      | {n * t:.2f}")
print()
print("2. A COLUMN UNDER EVERY CORNER AND EVERY 3rd SQUARE OF THE EDGE (a frame he would build by eye)")
for n in (3, 6):
    for deg in (10, 20, 35):
        t = math.tan(math.radians(deg)); idx = sorted(set([0, n - 1] + list(range(0, n, 3)))); cs = [(r, c) for r in idx for c in idx]
        ls = sorted(col(r, t)[0] for r, _ in cs); sink = max(col(r, t)[1] for r, _ in cs)
        print(f"{n} x {n}  {deg:2d}: {len(cs)} columns {ls}, wood {sum(ls)} m, tallest {max(ls)} m, deepest sink {sink:.2f} m, holds all: {held(cs, n)}")
print()
print("3. THE FOOT: a column of whole metres over ground that is not. Sink of the foot's uphill edge, any place on the slope")
for deg in (10, 20, 35):
    t = math.tan(math.radians(deg)); print(f"{deg} degrees: the ground drops {0.5 * t:.2f} m across a straight foot, {0.707 * t:.2f} m across a foot turned 45; the foot sinks at most {1 + 0.5 * t:.2f} m ({1 + 0.707 * t:.2f} m turned)")
print()
# ---- the dead forest (Terrain/DeadForest.cs at 835e42435: cells 3.4 m, jitter 0.36, a tree in 'thick' of the cells; forests.csv: 76 poles, 16 snags, 8 stumps in 100)
CELL, JIT, N = 3.4, 0.36, 120
def world(p, seed):
    rnd = random.Random(seed); tr = {}
    for cx in range(N):
        for cz in range(N):
            x = (cx + 0.5 + (2 * rnd.random() - 1) * JIT) * CELL; z = (cz + 0.5 + (2 * rnd.random() - 1) * JIT) * CELL
            if rnd.random() < p: tr[(cx, cz)] = (x, z, rnd.random() < 0.08)
    return tr
def squares(tr, x0, z0, n):           # per build square: 0 free, 1 a stump, 2 a standing tree (within 0.15 m of the square)
    out = {}
    for i in range(n):
        for j in range(n):
            ax, az = x0 + i, z0 + j; v = 0
            for cx in range(int((ax - 0.15) // CELL), int((ax + 1.15) // CELL) + 1):
                for cz in range(int((az - 0.15) // CELL), int((az + 1.15) // CELL) + 1):
                    q = tr.get((cx, cz))
                    if q and math.hypot(max(ax - q[0], 0, q[0] - ax - 1), max(az - q[1], 0, q[1] - az - 1)) <= 0.15: v = max(v, 1 if q[2] else 2)
            out[(i, j)] = v
    return out
def cols_exist(free, n, holes):       # can columns on free squares hold every floor square that is laid?
    return held([c for c in free if c not in holes], n, holes)
print("4. THE DEAD FOREST: share of places, in per cent, that take the build (20,000 places each)")
print("patch (thick) | build  | walls on the ground: all squares free | floor 1 m up: stumps may stay under it | and one hole left round a tree | and two holes")
rnd = random.Random(7)
for p, name in ((0.35, "thinnest"), (0.72, "normal"), (0.95, "thickest")):
    tr = world(p, 11)
    for n in (3, 6):
        a = b = c = d = 0; T = 20000 if n == 3 else 6000
        for _ in range(T):
            x0 = rnd.uniform(10, N * CELL - 20); z0 = rnd.uniform(10, N * CELL - 20); sq = squares(tr, x0, z0, n)
            trees = [k for k, v in sq.items() if v == 2]; free = [k for k, v in sq.items() if v == 0]
            a += all(v == 0 for v in sq.values())
            for lim, slot in ((0, 'b'), (1, 'c'), (2, 'd')):
                ok = len(trees) <= lim and cols_exist(free, n, set(trees))
                if slot == 'b': b += ok
                elif slot == 'c': c += ok
                else: d += ok
        print(f"{name:9} {p:.2f} | {n} x {n}  | {100 * a / T:5.0f} | {100 * b / T:5.0f} | {100 * c / T:5.0f} | {100 * d / T:5.0f}")
