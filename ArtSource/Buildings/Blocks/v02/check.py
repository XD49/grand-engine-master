"""python -B check.py: walks both daughters on the grid, without Blender. A cell he can stand in: a solid top or a stair under it, no open hot metal, 3 cells free above, everywhere, no exception (v01 let the cut door corners through).
Tested: every ring cell of every module and every door reached from the gate; the metal reaches the eight hot moulds of the pour (the press bed and the stack's top glow by themselves and are not fed); nothing hangs (every block joined to the ground); roofs within 3 cells of a wall or pier. Not tested: jumping, how it feels, enemies."""
import modules as m
from blocks import *
from collections import deque, Counter
def test(name, b, gate, say=True):
    G = b.G; bad = []; get = lambda *k: G.get(k); solid = lambda k: k in G
    free = lambda x, y, z: all(get(x, y, z+i) is None for i in (0, 1, 2)); H, P_ = m.H, m.PITCH
    def stand(x, y, z):
        o = get(x, y, z-1)
        if o is None: return z == 0 and free(x, y, z)
        return o[0] in ("Block", "Cast", "Half", "Grate", "Stair") and not (o[0] == "Half") and free(x, y, z) or o[0] == "Basin" and o[1] == "cold" and free(x, y, z)
    start = (gate[0], gate[1], 0); assert stand(*start), start; seen = {start}; Q = deque([start])
    while Q:
        x, y, z = Q.popleft()
        for dx, dy, _ in D4:
            for dz in (0, 1, -1):
                k = (x+dx, y+dy, z+dz)
                if k in seen or not stand(*k) or abs(x) > 60 or abs(y) > 60: continue
                if dz and "Stair" not in ((get(x, y, z-1) or (0,))[0], (get(k[0], k[1], k[2]-1) or (0,))[0]): continue
                seen.add(k); Q.append(k)
    for (i, j), n in b.name.items():
        for t in [(x, y) for x in m.R3 for y in m.R3 if max(abs(x), abs(y)) > 2]:
            for x, y in (t,):
                if (i*P_+x, j*P_+y, 1) not in seen: bad.append(("RING", n, x, y))
        for dx, dy in ((1, 0), (0, 1)):
            if (i+dx, j+dy) in b.name:
                for t in (-1, 0, 1):
                    k = (i*P_+H*dx+t*dy, j*P_+H*dy+t*dx, 1)
                    if k not in seen: bad.append(("DOOR", n, k))
    hot = {k for k, v in G.items() if k[2] == 0 and (v[0] in ("Channel", "Grate") or v == ("Basin", "hot")) and v[1] != "dark"}; tap = next(k for k in hot if G[k][0] in ("Channel", "Grate") and any(G.get((k[0]+dx, k[1]+dy, 1), (0,))[0] == "Slot" for dx, dy, _ in D4)); s2 = {tap}; Q = deque([tap])
    while Q:
        k = Q.popleft()
        for d in D4:
            q = add(k, d)
            if q in hot and q not in s2: s2.add(q); Q.append(q)
    bad += [("NO METAL", k) for k in hot-s2]
    hold = {k for k in G if k[2] == 0}; Q = deque(hold)
    while Q:
        k = Q.popleft()
        for d in D6:
            q = add(k, d)
            if q in G and q not in hold: hold.add(q); Q.append(q)
    bad += [("HANGS", k, G[k]) for k in G if k not in hold]
    far = {k: 0 for k in G if G[k][0] == "Half" and k[2] == 4 and G.get((k[0], k[1], 3), (0,))[0] in CUBE}; HF = {k for k in G if G[k][0] == "Half" and k[2] == 4}
    for k in HF:
        for d in D4:
            if G.get(add(k, d), (0,))[0] in CUBE+("Slope",): far.setdefault(k, 1)   # the sloping edge stands on the wall itself
    Q = deque(sorted(far, key=far.get))
    while Q:
        k = Q.popleft()
        for d in D4:
            q = add(k, d)
            if q in HF and q not in far: far[q] = far[k]+1; Q.append(q)
    bad += [("ROOF TOO FAR", k) for k in HF if far.get(k, 99) > 3]
    if not say: return bad
    xs = [k[0] for k in G if k[2] < 2]; ys = [k[1] for k in G if k[2] < 2]; T = tris(Mesh(G).run()); buried = sum(all(covers(G.get(add(k, d)), neg(d)) or (k[2] == 0 and d == z_) for d in D6) for k in G)
    print(name, "faults", len(bad), bad[:6]); print("  blocks", len(G), "types", len({v[0] for v in G.values()}), "| triangles", T, "| never seen, wholly covered", buried, "| cells", max(xs)-min(xs)+1, "x", max(ys)-min(ys)+1, "| top", max(k[2] for k in G)+1, "| roof reach", max(far.values(), default=0)); print("  ", dict(Counter(v[0] for v in G.values()))); return len(bad)
def swaps(n=300, seed=1):                                                 # other 3 x 3 layouts by the page's rules, drawn at random
    import random; from itertools import permutations; R = random.Random(seed); C = [(i, j) for j in range(3) for i in range(3)]; near = lambda a, b: abs(a[0]-b[0])+abs(a[1]-b[1]) == 1
    ok = [q for q in (dict(zip(m.KIND, p)) for p in permutations(C)) if all(near(q[a], q[b]) for a, b in (("DOCK", "MELT"), ("MELT", "STACK"), ("MELT", "POUR"), ("POUR", "PRESS"), ("PRESS", "GATE"))) and (1, 1) not in (q["GATE"], q["DOCK"])]
    S = [(0, -1), (1, 0), (0, 1), (-1, 0)]; out = lambda c: [s for s, d in enumerate(S) if (c[0]+d[0], c[1]+d[1]) not in C]; bad = 0; pick = R.sample(ok, min(n, len(ok)))
    for q in pick:
        g, d = R.choice(out(q["GATE"])), R.choice(out(q["DOCK"])); b = m.daughter({v: k for k, v in q.items()}, (q["MELT"], q["POUR"]), {q["GATE"]: g}, {q["DOCK"]: d}); f = test("", b, (q["GATE"][0]*m.PITCH+(m.H+5)*S[g][0], q["GATE"][1]*m.PITCH+(m.H+5)*S[g][1]), False); bad += bool(f); f and bad < 4 and print(q, g, d, f[:4])
    print("layouts the rules allow on 3 x 3:", len(ok), "| tested", len(pick), "| with a fault", bad); return bad
if __name__ == "__main__":
    import sys; n = 0
    for p in (10, 8): print("PITCH", p); n += test("A", m.A(12, p), (2*p, -p//2-5)) + test("B", m.B(12, p), (3*p, -p//2-5)) + swaps()
    sys.exit(1 if n else 0)
