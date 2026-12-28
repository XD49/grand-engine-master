# what falls when the swarm bites through ONE pier: python -B bite.py <seed> [reach]. A biter reaches so many metres over the ground beside it (SYS-FORTRESS-1 counts 2)
# a pier = one stretch of a buttress wall between two openings (2 wide, 4 deep), or one group of posts that touch each other
import sys; import fortress as f; from collections import Counter
W = f.make(int(sys.argv[1])); W = W[0]; reach = int(sys.argv[2]) if len(sys.argv) > 2 else 2; G = W.G; near = lambda x, y: max(f.surf(x+a, y+b) for a in (-1, 0, 1) for b in (-1, 0, 1))
F0 = f.held(W); base = {k for k in G if F0.get(k, 99) > 3}
def gone(cells):
    s = {k: G.pop(k) for k in cells}; F = f.held(W); n = [k for k in G if F.get(k, 99) > 3 and k not in base]; G.update(s); return n
fins = {}
for (x, y, z), (t, a) in G.items():
    if t in ("Block", "Cast") and z < f.lev(y)-1 and f.YF <= y <= f.YB:
        for q in W.fin:
            if x in (q, q+1) and z <= near(x, y)+reach-1: fins.setdefault((q, (y-f.YF)//9), set()).add((x, y, z))
P = {k for k, v in G.items() if v[0] == "Post"}; low = {}
for x, y, z in P: low.setdefault((x, y), []).append(z)
grp = []; left = set(low)
while left:
    Q = [left.pop()]; g = set(Q)
    while Q:
        x, y = Q.pop()
        for a, b in f.D2:
            c = (x+a, y+b)
            if c in left: left.discard(c); g.add(c); Q.append(c)
    grp.append({(x, y, z) for x, y in g for z in low[x, y] if z <= near(x, y)+reach-1})
def tell(name, L):
    r = sorted((len(gone(c)) for c in L if c), reverse=True); print(f"  {name}: {len(r)} piers, to bite through one takes {sorted(map(len, L))[len(L)//2]} blocks (the middle one); one gone, falls: worst {r[:5]}, middle {r[len(r)//2]}, none at all {sum(v == 0 for v in r)}", flush=True)
print("SEED", sys.argv[1], "blocks", len(G), "reach", reach); tell("buttress piers", list(fins.values())); tell("post groups", grp)
