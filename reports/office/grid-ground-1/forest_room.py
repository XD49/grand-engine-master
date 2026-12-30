# GRID-GROUND-1: how much of the dead forest is left to build on if a tree near a square refuses it. Pure arithmetic, no game code.
# The forest's own rule (Terrain/DeadForest.cs at 835e42435, lines 16, 78-81; Tables/forests.csv row dead_tree):
#   cells of 3.4 m, one tree at most per cell, at the cell's middle moved by up to 0.36 of a cell each way,
#   a cell has a tree with the chance "thick": 0.72 in the middle of the row's range, 0.35 in the thinnest patch, 0.95 in the thickest.
# Left out: the 1.8 m least gap (it takes a few trees away, so a little more room than shown) and the forest's soft edge.
# A square of 1 m is refused when a trunk stands within r of its outline. A build of n x n is free when all its squares are.
import random, math
CELL, JIT, N = 3.4, 0.36, 120          # 120 x 120 cells = 408 m a side
def world(p, seed):
    rnd = random.Random(seed); trees = {}
    for cx in range(N):
        for cz in range(N):
            x = (cx + 0.5 + (2 * rnd.random() - 1) * JIT) * CELL; z = (cz + 0.5 + (2 * rnd.random() - 1) * JIT) * CELL
            if rnd.random() < p: trees[(cx, cz)] = (x, z)
    return trees
def free_share(trees, r, n, tries, rnd):
    ok = 0
    for _ in range(tries):
        x0 = rnd.uniform(3 * CELL, (N - 3) * CELL - n); z0 = rnd.uniform(3 * CELL, (N - 3) * CELL - n); good = True
        c0x, c1x = int((x0 - r) // CELL), int((x0 + n + r) // CELL); c0z, c1z = int((z0 - r) // CELL), int((z0 + n + r) // CELL)
        for cx in range(c0x, c1x + 1):
            for cz in range(c0z, c1z + 1):
                t = trees.get((cx, cz))
                if t is None: continue
                dx = max(x0 - t[0], 0, t[0] - (x0 + n)); dz = max(z0 - t[1], 0, t[1] - (z0 + n))
                if math.hypot(dx, dz) <= r: good = False; break
            if not good: break
        ok += good
    return ok / tries
rnd = random.Random(7)
print("share of places that are FREE, in per cent (20,000 random places each; a build's squares all free)")
print("thick  trees per 100 m2 | tree within  | one square  3 x 3 build  6 x 6 build")
for p in (0.35, 0.72, 0.95):
    tr = world(p, 11)
    for r, name in ((0.15, "on the square"), (1.0, "1 m"), (2.0, "2 m")):
        row = [100 * free_share(tr, r, n, 20000, rnd) for n in (1, 3, 6)]
        print(f"{p:5.2f} {100 * p / CELL ** 2:12.1f}     | {name:13}| {row[0]:9.0f} {row[1]:11.0f} {row[2]:11.0f}")
