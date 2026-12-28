# what falls when the swarm bites: python -B bite.py <seed> [reach] [v03]. A biter reaches so many metres over the ground beside it (2; 5 = a pile of machines)
# Every place is tried, not only piers: the ground is cut into squares of 3 x 3 m, and in each one EVERYTHING that can be broken within reach is taken away at once. Foundation blocks stay. "Falls" = blocks that then hang out more than 3
# held near the cut: only blocks within R of it are flooded again; the ones at the edge keep their old value, and a beam counts as gone when an end of it is
import os, sys; A = sys.argv[1:]; OLD = "v03" in A; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../fortress_v03" if OLD else H); sys.dont_write_bytecode = True
if OLD: sys.path = [p for p in sys.path if os.path.abspath(p or ".") != H]
import fortress as f; from collections import defaultdict, Counter
W = f.make(int(A[0]))[0]; reach = int(A[1]) if len(A) > 1 else 2; G = W.G; F0 = f.held(W); base = {k for k in G if F0.get(k, 99) > 3}; safe = getattr(f, "F_", None)
near = lambda x, y: max(f.surf(x+a, y+b) for a in (-1, 0, 1) for b in (-1, 0, 1)); C = defaultdict(set); COL = defaultdict(list); [COL[k[:2]].append(k) for k in G]
for (x, y, z), v in G.items():
    if v != safe and v[0] not in ("Rubble", "Slope", "CastSlope", "Stair") and f.surf(x, y)-1 <= z <= near(x, y)+reach-1: C[x//3, y//3].add((x, y, z))
def gone(cells):                                                         # the whole fortress held again: slow but sure
    s = {k: G.pop(k) for k in cells}; F = f.held(W); n = [k for k in G if F.get(k, 99) > 3 and k not in base]; G.update(s); return n
SPN = [(set(r), a, b) for r, a, b in f.spans(G)]; rock = {k for k in G if F0.get(k) == 0}
def quick(cells, R=22):                                                  # the same near the cut
    xs = [k[0] for k in cells]; ys = [k[1] for k in cells]; x0, x1, y0, y1 = min(xs)-R, max(xs)+R, min(ys)-R, max(ys)+R; H_ = {}
    for x in range(x0, x1+1):
        for y in range(y0, y1+1):
            for k in COL.get((x, y), ()):
                if k not in cells: H_[k] = G[k]
    edge = [k for k in H_ if F0.get(k) == 0 and (k[0] in (x0, x1) or k[1] in (y0, y1))]; g = [k for k in H_ if H_[k] == safe or any(W.earth(f.add(k, d)) for d in f.D6 if d != f.Z)]; F = f.flood(H_, set(g+edge)); return [k for k in H_ if F.get(k, 99) > 3 and k not in base and x0+4 < k[0] < x1-4 and y0+4 < k[1] < y1-4]
L = sorted(((len(gone(c)) if quick(c) else 0, q) for q, c in C.items()), reverse=True)      # the quick test never says too little, only too much: what it finds is counted again on the whole fortress
def where(q): x, y = q[0]*3+1, q[1]*3+1; return "under the floors" if f.XL+2 < x < f.XR-2 and f.YF+2 < y < f.YB-2 else "outer wall and towers" if f.XL-6 < x < f.XR+6 and f.YF-6 < y < f.YB+4 else "outside: steps, rail, masts"
print("SEED", A[0], "v03" if OLD else "v04", "blocks", len(G), "reach", reach, "| squares with something to bite", len(L), "| nothing falls in", sum(n == 0 for n, q in L), "| worst", [n for n, q in L[:5]], "| place", L[0][1])
for w in ("under the floors", "outer wall and towers", "outside: steps, rail, masts"): l = [n for n, q in L if where(q) == w]; print("  ", w, ":", len(l), "squares, falls", dict(Counter("none" if n == 0 else "1-5" if n < 6 else "6-25" if n < 26 else "26-100" if n < 101 else "over 100" for n in l)), "worst", max(l, default=0), "blocks bitten away in the worst", len(C[next((q for n, q in L if where(q) == w), None)]) if l else 0, flush=True)
