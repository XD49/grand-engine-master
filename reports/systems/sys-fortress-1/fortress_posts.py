# SYS-FORTRESS-1: Art's fortress (ArtSource/Buildings/Blocks/fortress_v02) with other ways to carry it. Reads Art's script, changes nothing there.
#   python -B fortress_posts.py            all variants, a few minutes
import sys, os, re; from collections import Counter; from multiprocessing import Pool
sys.dont_write_bytecode = True
B = os.path.abspath(os.path.dirname(os.path.abspath(__file__))+"/../../../ArtSource/Buildings/Blocks/fortress_v02"); sys.path.insert(0, B)
V = {"as Art drew it: 2 x 3, every 6 and 5": (6, 5, 2, 3), "2 x 3, every 6 and 4": (6, 4, 2, 3), "2 x 2, every 6 and 4": (6, 4, 2, 2), "2 x 2, every 5 and 4": (5, 4, 2, 2), "2 x 2, every 4 and 4": (4, 4, 2, 2), "2 x 2, every 5 and 5": (5, 5, 2, 2)}
def build(v):
    px, py, w, d = v; s = open(B+"/fortress.py", encoding="utf8").read()
    old = "pile([(x+i, y+j) for x in range(0, 67, 6) for y in list(range(-3, 98, 5))+[103] for i in (0, 1) for j in (-1, 0, 1)])"
    assert old in s; js = (-1, 0, 1) if d == 3 else (0, 1) if d == 2 else (0,)
    s = s.replace(old, f"W.pat = [[(x+i, y+j) for i in range({w}) for j in {js}] for x in range(0, 67, {px}) for y in list(range(-3, 98, {py}))+[103]]; pile([c for p in W.pat for c in p])")
    ns = {"__name__": "f", "__file__": B+"/fortress.py"}; exec(compile(s, "fortress.py", "exec"), ns); ns["W"] = ns["fort"](); return ns
def groups(cells):
    cells = set(cells); out = []
    while cells:
        q = [cells.pop()]; c = set(q)
        while q:
            x, y = q.pop()
            for k in ((x+1, y), (x-1, y), (x, y+1), (x, y-1)):
                if k in cells: cells.discard(k); c.add(k); q.append(k)
        out.append(c)
    return out
D6 = ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))
def fall(ns, W, cells, G0):                                          # take these columns of posts away: how many other blocks lose their hold
    # Exact, and local: no way to the ground is longer than 3 to the side, so only blocks within 3 of a cut can fall, and what may still hold them is within 6.
    G = W.G
    if not hasattr(W, "seed") or W.nG != len(G):
        W.nG = len(G); W.col = {}; [W.col.setdefault(k[:2], []).append(k) for k in G]; W.seed = {k for k in G if k in W.lid or any(W.earth((k[0]+d[0], k[1]+d[1], k[2]+d[2])) for d in D6 if d[2] != 1)}
    near = lambda r: {(x+i, y+j) for x, y in cells for i in range(-r, r+1) for j in range(-r, r+1)}
    cut = {k for c in cells for k in W.col.get(c, ()) if G[k][0] == "Post"}; big = {k for c in near(6) for k in W.col.get(c, ())}-cut; see = {k for c in near(3) for k in W.col.get(c, ())}-cut
    far = {k: 0 for k in big if k in W.seed}; now = list(far)
    for n in range(4):
        nxt = []
        while now:
            k = now.pop()
            if far[k] != n: continue
            for d in D6:
                q = (k[0]+d[0], k[1]+d[1], k[2]+d[2]); c = n+(d[2] == 0)
                if q in big and c <= 3 and far.get(q, 9) > c: far[q] = c; (now if c == n else nxt).append(q)
        now = nxt
    return sum(k not in far for k in see)
def run(a):
    name, v = a; ns = build(v); W = ns["W"]; G = W.G; P = [k for k in G if G[k][0] == "Post"]; L = Counter(k[:2] for k in P); gs = groups(L)
    pat = [set(p) & set(L) for p in W.pat]; pat = [p for p in pat if p]
    f1 = sorted(fall(ns, W, p, P) for p in pat); big = max(gs, key=len); f2 = sorted(fall(ns, W, g, P) for g in gs)
    one = sorted(fall(ns, W, {c}, P) for c in L); full = ns["held"]; import random; random.seed(1); t = []
    for p in random.sample(pat, 3): cut = {k: G.pop(k) for k in P if k[:2] in p}; F = full(W); n = sum(F.get(k, 99) > 3 for k in G); G.update(cut); t.append((n, fall(ns, W, p, P)))
    ln = sorted(fall(ns, W, g, P) for g in gs if len(g) == 1); L1 = [(fall(ns, W, g, P), min(g), len(g)) for g in gs]
    lone = [g for g in gs if len(g) == 1]
    q = lambda f: f"none {sum(x == 0 for x in f)} of {len(f)}, middle {f[len(f)//2]}, 9 of 10 under {f[int(len(f)*.9)]}, worst {f[-1]}"
    return (f"{name}\n   blocks {len(G)}, posts {len(P)}, columns {len(L)}, longest {max(L.values())}, added under walls {W.extra}, taken away before the test {W.fell}, lone columns {len(lone)}\n"
            f"   one column gone : {q(one)}\n   one pier gone: {q(f1)}\n   one joined group gone: {q(f2)} (largest group {len(big)} columns)\n   the lone columns: {q(ln) if ln else 'none'}\n   worst groups (blocks, place, columns): {sorted(L1)[-4:]}\n   same as Art's own full test on 3 piers: {t}")
def ties(ns, step=4):                                                # beams of one block between neighbouring piers, every `step` m down from the floor
    W = ns["W"]; G = W.G; P = {k for k in G if G[k][0] == "Post"}; H = {}
    for x, y, z in P: H.setdefault((x, y), []).append(z)
    new = set(); cols = set(H)
    for (x, y), zs in H.items():
        if (x, y) not in W.inside: continue
        for dx, dy in ((1, 0), (0, 1)):
            if (x+dx, y+dy) in cols: continue
            for n in range(2, 6):
                c = (x+dx*n, y+dy*n)
                if c in cols:
                    if dx and (y-W.pat[0][0][1]) % 5 != 1 or dy and x % 6: break      # one beam a pier, not one a column
                    f = ns["lev"](y)-1
                    for z in range(f-step, -99, -step):
                        if z in zs and z in H[c]: new |= {(x+dx*i, y+dy*i, z) for i in range(1, n) if (x+dx*i, y+dy*i, z) not in G and not W.earth((x+dx*i, y+dy*i, z))}
                    break
    return new
def other():
    ns = build(V["as Art drew it: 2 x 3, every 6 and 5"]); W = ns["W"]; G = W.G; lev, surf, TER = ns["lev"], ns["surf"], ns["TER"]; P = [k for k in G if G[k][0] == "Post"]; L = Counter(k[:2] for k in P); print("---- the other ways, on the fortress as drawn"); I = W.inside
    vol = sum(max(0, lev(y)-1-surf(x, y)) for x, y in I); print("space under the floors", vol, "m3 over", len(I), "m2")
    for i, (a, b, z) in enumerate(TER): a2 = a-(5 if i else 0); print("  terrace", i+1, "rows", a2, "to", b, "=", b-a2+1, "m deep, floor", z, "| hill under the front edge", z-1-surf(30, a2), "m down, at the back", z-1-surf(30, b))
    # A: every terrace cut into n steps, each clearing the hill at its own back row
    for deep in (99, 18, 12, 7):
        posts = 0; mx = 0; walls = 0; n_ = 0; cut = []
        for i, (a, b, z) in enumerate(TER):
            a2 = a-(5 if i else 0); D = b-a2+1; n = max(1, -(-D//deep)); top = {}; gap = z-1-surf(30, b)
            for y in range(a2, b+1): e = min(b, a2+((y-a2)*n//D+1)*D//n-1); top[y] = min(z, surf(30, e)+1+gap)
            r = len({top[y] for y in top}); n_ += r; walls += sum(top[y+1]-top[y] for y in range(a2, b))*len({x for x, _ in I})
            for (x, y), h in L.items():
                if a2 <= y <= b and (x, y) in I: q = max(0, h-(z-top[y])); posts += q; mx = max(mx, q)
            for s, r_ in W.name.items():
                if W.lev[s] == z: k = len({top[y] for y in range(r_[1], r_[3]+1)}); k > 1 and cut.append(f"{s} {k}")
        print(f"A steps no deeper than {deep}: {n_} levels, posts inside {posts}, longest {mx}, new walls between the steps {walls}, stations that must stand on several levels: {', '.join(cut) or 'none'}")
    # B: ties
    T = ties(ns); print("B ties every 4 m: beams", len(T), "blocks"); Pn = P; pat = [set(p) & set(L) for p in W.pat]; pat = [p for p in pat if p]
    f0 = sorted(fall(ns, W, p, Pn) for p in pat); [G.__setitem__(k, ("Block", 0)) for k in T]; f1 = sorted(fall(ns, W, p, Pn) for p in pat); print("   whole pier gone: worst", f0[-1], "without ties,", f1[-1], "with, beams that fall with it counted")
    low = lambda k: k[2] < lev(k[1])-5                               # only the foot is bitten away: the 3 lowest blocks of each column
    def foot(cells): m = {c: min(k[2] for k in Pn if k[:2] == c) for c in cells}; cut = {k: G[k] for k in Pn if k[:2] in cells and k[2] < m[k[:2]]+3}; [G.pop(k) for k in cut]; F = ns["held"](W); n = sum(F.get(k, 99) > 3 for k in G); G.update(cut); return n
    ft = sorted(foot(p) for p in pat[::4]); [G.pop(k) for k in T]; ft0 = sorted(foot(p) for p in pat[::4]); print("   only the lowest 3 blocks of a pier gone, every 4th pier: without ties middle", ft0[len(ft0)//2], "worst", ft0[-1], "| with ties middle", ft[len(ft)//2], "worst", ft[-1])
    # C: foundation blocks
    foot_ = [k for k in P if k[2] < (lev(k[1]) if k[:2] in I else 0)-1-4]; print("C1 full fill:", vol, "foundation blocks"); print("C2 piers of foundation blocks up to 4 m under the floor:", len(foot_), "foundation blocks and", len(P)-len(foot_), "post blocks; no post longer than 4 inside the wall")
    import count; count.ft = type("X", (), {"fort": staticmethod(lambda: W)}); s = count.s; EARTH = W.earth; s.Dug.AIR = W.AIR; s.Dug.EARTH = EARTH
    def tris(): F = s.Dug(W.G).run(); T_ = Counter(); [T_.update({f[3]: len(f[0])-2}) for f in F]; a, b = count.merged(W, EARTH); return 2*b+sum(v for k, v in T_.items() if k not in ("Block", "Cast")), T_["Post"]
    print("   triangles with cubes merged: as drawn", tris()); old = {k: G[k] for k in foot_}; [G.__setitem__(k, ("Block", 0)) for k in foot_]; print("   with foundation piers", tris()); G.update(old)
def found(name="2 x 2, every 5 and 4"):                                  # C2 on another pattern, and what can still be reached from the ground
    ns = build(V[name]); W = ns["W"]; G = W.G; I = W.inside; lev = ns["lev"]; P = [k for k in G if G[k][0] == "Post"]; L = Counter(k[:2] for k in P); lo = {}; [lo.__setitem__(k[:2], min(k[2], lo.get(k[:2], 999))) for k in P]
    top = lambda c: lev(c[1]) if c in I else max(k[2] for k in P if k[:2] == c)+2
    T = {c: top(c) for c in L}; f = {k for k in P if k[2] < T[k[:2]]-5}; pat = [set(p) & set(L) for p in W.pat]; pat = [p for p in pat if p]; inp = set().union(*pat); q = lambda a: f"none {sum(x == 0 for x in a)}, middle {a[len(a)//2]}, worst {a[-1]}"
    print("C2 on", name, ": foundation", len(f), "posts", len(P)-len(f)); lone = [g for g in groups(L) if len(g) == 1]; print("   lone columns", len(lone), "over 8 m", sum(L[next(iter(g))] > 8 for g in lone))
    import math
    for side in (0, 1):
        for r in (2, 3, 5):                                          # a biter stands on the ground at most `side` m beside the column and reaches r m up: does it get at the post part?
            gr = {c: max([lo[c]] + [math.floor(ns["surf"](c[0]+i, c[1]+j))+1 for i in range(-side, side+1) for j in range(-side, side+1) if side and (i or j)]) for c in L}; low = {c for c in L if max(lo[c], T[c]-5)-gr[c] <= r}
            pl = [p for p in pat if p & low]; a = sorted(fall(ns, W, p & low, P) for p in pl); o = sorted(fall(ns, W, {c}, P) for c in low-inp)
            if side: print("   block right up to the floor there: posts turned into foundation", sum(k[:2] in low for k in P if k not in f), "in", len(low), "columns")
            print(f"   ground within {side} m, reach {r} m: piers {len(pl)} of {len(pat)}, all bitten columns of one pier gone: {q(a)} | other columns {len(o)} of {len(set(L)-inp)}, one gone: {q(o)}")
    import count; count.ft = type("X", (), {"fort": staticmethod(lambda: W)}); s = count.s; EARTH = W.earth; s.Dug.AIR = W.AIR; s.Dug.EARTH = EARTH
    def tris(): F = s.Dug(W.G).run(); T_ = Counter(); [T_.update({q[3]: len(q[0])-2}) for q in F]; a, b = count.merged(W, EARTH); return 2*b+sum(v for k, v in T_.items() if k not in ("Block", "Cast")), T_["Post"]
    print("   triangles (all, posts) as posts", tris()); [G.__setitem__(k, ("Block", 0)) for k in f]; print("   with foundation", tris())
if __name__ == "__main__":
    if '--found' in sys.argv: found(); found('as Art drew it: 2 x 3, every 6 and 5'); sys.exit()
    if '--piers' not in sys.argv: other()
    with Pool(6) as p: [print(r, flush=True) for r in p.imap(run, V.items())]
