# BUILD-SYSTEM-1, PROPOSAL "real structure" (30 Dec), way W2: a small 2D frame calculation. A model on paper.  python frame2d.py > frame2d.txt
# Units: metres, and q = the weight one metre of beam carries (its own and what it bears). Strength is set so a BARE beam reaches 4 m.
# Every joint is stiff; a brace is nearly pin-ended (little bending stiffness). Feet are fixed in the ground.
# A piece is over its strength when  |push or pull| / Ncap + |bending| / Mcap > 1  (or it buckles between its joints).
import numpy as np, math, time
KIND = {  # weight per m, EA, EI, Mcap, Ncap
    'beam':   (1.0, 3.2e5, 800.0, 8.5, 320.0),
    'column': (2.0, 6.4e5, 3200.0, 24.0, 640.0),
    'brace':  (1.0, 3.2e5, 8.0, 8.5, 320.0),
    'wall':   (1.5, 3.2e5, 800.0, 8.5, 320.0),
}
PUSH = 0.25   # towers: a sideways push of this share of every weight (wind, a machine ramming), tried both ways
class B:
    def __init__(s): s.el = []; s.fix = set(); s.extra = {}
    def add(s, a, b, kind): s.el.append((tuple(a), tuple(b), kind)); return s
    def line(s, a, b, kind):   # split into 1 m pieces
        n = int(round(max(abs(b[0] - a[0]), abs(b[1] - a[1]))))
        for i in range(n): s.add((a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n), (a[0] + (b[0] - a[0]) * (i + 1) / n, a[1] + (b[1] - a[1]) * (i + 1) / n), kind)
        return s
    def foot(s, x): s.fix.add((float(x), 0.0)) if False else s.fix.add((x, 0)); return s
    def load(s, node, w): s.extra[tuple(node)] = s.extra.get(tuple(node), 0) + w; return s
def solve(el, fix, extra, push=0.0):
    key = lambda p: (round(p[0], 3), round(p[1], 3))
    fixk = {key(p) for p in fix}
    # keep only what is joined to a foot
    adj = {}
    for i, (a, b, k) in enumerate(el): adj.setdefault(key(a), []).append(i); adj.setdefault(key(b), []).append(i)
    seen, todo, keep = set(), [n for n in fixk if n in adj], set()
    while todo:
        n = todo.pop()
        if n in seen: continue
        seen.add(n)
        for i in adj[n]:
            keep.add(i); a, b, _ = el[i]; todo += [key(a), key(b)]
    loose = [i for i in range(len(el)) if i not in keep]
    idx = {n: j for j, n in enumerate(sorted(seen))}; N = len(idx)
    if N == 0: return {}, loose
    K = np.zeros((3 * N, 3 * N)); F = np.zeros(3 * N); loc = {}
    for i in keep:
        a, b, k = el[i]; w, EA, EI, Mc, Nc = KIND[k]; dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy); c, s_ = dx / L, dy / L
        kl = np.array([[EA / L, 0, 0, -EA / L, 0, 0], [0, 12 * EI / L**3, 6 * EI / L**2, 0, -12 * EI / L**3, 6 * EI / L**2], [0, 6 * EI / L**2, 4 * EI / L, 0, -6 * EI / L**2, 2 * EI / L],
                       [-EA / L, 0, 0, EA / L, 0, 0], [0, -12 * EI / L**3, -6 * EI / L**2, 0, 12 * EI / L**3, -6 * EI / L**2], [0, 6 * EI / L**2, 2 * EI / L, 0, -6 * EI / L**2, 4 * EI / L]])
        T = np.zeros((6, 6)); R = np.array([[c, s_, 0], [-s_, c, 0], [0, 0, 1]]); T[:3, :3] = R; T[3:, 3:] = R
        d = [3 * idx[key(a)] + j for j in range(3)] + [3 * idx[key(b)] + j for j in range(3)]
        K[np.ix_(d, d)] += T.T @ kl @ T; loc[i] = (kl, T, d, L)
        for n in (key(a), key(b)): F[3 * idx[n] + 1] -= w * L / 2; F[3 * idx[n]] += push * w * L / 2
    for n, wv in extra.items():
        if key(n) in idx: F[3 * idx[key(n)] + 1] -= wv; F[3 * idx[key(n)]] += push * wv
    free = [j for n, k in idx.items() if n not in fixk for j in (3 * k, 3 * k + 1, 3 * k + 2)]
    u = np.zeros(3 * N)
    if free: u[free] = np.linalg.solve(K[np.ix_(free, free)], F[free])
    util = {}
    for i, (kl, T, d, L) in loc.items():
        f = kl @ (T @ u[d]); k = el[i][2]; w, EA, EI, Mc, Nc = KIND[k]
        n = abs(f[0]); m = max(abs(f[2]), abs(f[5])); comp = f[0] > 0
        ut = n / Nc + m / Mc
        if comp: ut = max(ut, n / (math.pi**2 * max(EI, 800.0 if k == 'brace' else EI) / L**2))
        util[i] = ut
    return util, loose
def worst(b, push=0.0):
    m = 0.0
    for p in ([0.0] if push == 0 else [push, -push]):
        ut, loose = solve(b.el, b.fix, b.extra, p); m = max([m] + list(ut.values()))
    return m
def reach(make, lo, hi, push=0.0):
    best = None
    for n in range(lo, hi + 1):
        if worst(make(n), push) <= 1.0: best = n
        else: break
    return best
def collapse(b, gone, push=0.0):
    el = [e for i, e in enumerate(b.el) if i not in gone]; n0 = len(el); fix = set(b.fix)
    gk = [b.el[i] for i in gone]
    for (a, bb, k) in gk:       # a gnawed foot no longer holds
        for p in (a, bb):
            if tuple(p) in fix and k == 'column': fix.discard(tuple(p))
    while True:
        ut = {}; loose = []
        for p in ([0.0] if push == 0 else [push, -push]):
            u, loose = solve(el, fix, b.extra, p)
            for i, v in u.items(): ut[i] = max(ut.get(i, 0), v)
        if loose: el = [e for i, e in enumerate(el) if i not in set(loose)]; continue
        if not ut or max(ut.values()) <= 1.0: break
        w = max(ut, key=ut.get); el = [e for i, e in enumerate(el) if i != w]
    return n0 - len(el), n0
def find(b, a, c):
    for i, (p, q, k) in enumerate(b.el):
        if {tuple(p), tuple(q)} == {tuple(a), tuple(c)}: return i
    raise KeyError((a, c))
# ---- the builds
def cant(L, knee=0, wall=0.0, nb=0):
    b = B().line((0, 0), (0, 2), 'column').line((-nb, 2), (L, 2), 'beam').foot(0); base(b, nb, 2)
    if knee == 1: b.add((0, 1), (1, 2), 'brace')
    if knee == 2: b.add((0, 0), (1, 1), 'brace').add((1, 1), (2, 2), 'brace')
    if wall: b.load((L, 2), wall)
    return b
def base(b, n, top):   # a stronger base: n more columns behind the first, a brace in every metre, the beams carried back over them
    for k in range(1, n + 1):
        b.line((-k, 0), (-k, top), 'column').foot(-k)
        for y in range(top): b.add((-k, y), (-k + 1, y + 1), 'brace') if (y + k) % 2 == 0 else b.add((-k, y + 1), (-k + 1, y), 'brace')
    return b
def truss(L, deep, skip=None, wall=0.0, nb=0):   # chords at 2 .. 2 + deep, a brace in every bay, alternating
    b = B().line((0, 0), (0, 2 + deep), 'column').foot(0); base(b, nb, 2 + deep)
    for d in range(deep + 1): b.line((-nb, 2 + d), (L, 2 + d), 'beam')
    for d in range(deep):
        for i in range(L):
            if skip == (i, d): continue
            lo, hi = 2 + d, 3 + d
            b.add((i, lo), (i + 1, hi), 'brace') if (i + d) % 2 == 0 else b.add((i, hi), (i + 1, lo), 'brace')
    if wall: b.load((L, 2 + deep), wall)
    return b
def bridge(D, deep=0):
    b = B()
    for x in (0, D): b.line((x, 0), (x, 2 + deep), 'column').foot(x)
    for d in range(deep + 1): b.line((0, 2 + d), (D, 2 + d), 'beam')
    for d in range(deep):
        for i in range(D): b.add((i, 2 + d), (i + 1, 3 + d), 'brace') if (i + d) % 2 == 0 else b.add((i, 3 + d), (i + 1, 2 + d), 'brace')
    return b
def tower(H, cols=(0,), tie=0, brace=False, gap=1):
    b = B()
    for x in cols: b.line((x, 0), (x, H), 'column').foot(x)
    for a, c in zip(cols, cols[1:]):
        if tie:
            for y in range(tie, H + 1, tie): b.line((a, y), (c, y), 'beam')
        if brace:
            for y in range(H): b.add((a, y), (c, y + 1), 'brace') if y % 2 == 0 else b.add((c, y), (a, y + 1), 'brace')
    return b
def hut(floors=2, braced=False):   # a section along the slope: columns 1 and 2.5 m... drawn level: feet at y = 0 and the floor at 1 (uphill) / 2 (downhill is modelled as a 2 m column)
    b = B().line((0, 1), (0, 2), 'column').line((4, 0), (4, 2), 'column'); b.fix.add((0, 1)); b.fix.add((4, 0))
    y = 2
    for f in range(floors):
        b.line((0, y), (4, y), 'beam')
        for x in (0, 4): b.line((x, y), (x, y + 2), 'wall')
        for x in (1, 2, 3): b.load((x, y), 1.0)          # the floor it carries
        y += 2
    b.line((0, y), (4, y), 'beam')
    for x in (1, 2, 3): b.load((x, y), 1.0)
    return b
if __name__ == "__main__":
    print("W2: a 2D frame calculation. Reach = the longest that has no piece over its strength. Lengths from the column's middle.")
    for nb, nm in ((0, "ON ONE COLUMN"), (2, "ON A STRONG BASE (three columns, braced)")):
        print(nm)
        print(f"1. bare beam out from a 2 m column: {reach(lambda L: cant(L, nb=nb), 1, 30)} m")
        print(f"2. with a knee brace 1 by 1: {reach(lambda L: cant(L, 1, nb=nb), 2, 30)} m; with a brace two long (2 by 2): {reach(lambda L: cant(L, 2, nb=nb), 3, 30)} m")
        r = [reach(lambda L: truss(L, d, nb=nb), 2, 80) for d in (1, 2, 3)]
        print(f"3. truss, a brace in every bay: 1 m deep {r[0]} m; 2 m deep (two layers) {r[1]} m; 3 m deep {r[2]} m")
        print(f"10. a wall and roof (3 q) on the tip: bare {reach(lambda L: cant(L, 0, 3.0, nb=nb), 1, 30)} m; knee brace {reach(lambda L: cant(L, 1, 3.0, nb=nb), 2, 30)} m; truss 1 m deep {reach(lambda L: truss(L, 1, wall=3.0, nb=nb), 2, 60)} m; truss 2 m deep {reach(lambda L: truss(L, 2, wall=3.0, nb=nb), 2, 60)} m")
    r1 = r[0]; nb = 2
    for nm, sk in (("first", 0), ("middle", r1 // 2), ("last", r1 - 1)):
        t = truss(r1, 1, skip=(sk, 0), nb=nb); f, n = collapse(truss(r1, 1, nb=nb), {find(truss(r1, 1, nb=nb), (sk, 2 if sk % 2 == 0 else 3), (sk + 1, 3 if sk % 2 == 0 else 2))})
        lim = reach(lambda L: truss(L, 1, skip=((0 if nm == "first" else L // 2 if nm == "middle" else L - 1), 0), nb=nb), 2, 80)
        print(f"4. the 1 m truss of {r1} m on the strong base, the brace of the {nm} bay missing: worst piece at {worst(t):.2f} of its strength; gnawed out of the standing truss, {f} of {n} pieces come down; built so from the start it reaches {lim} m")
    print(f"5. bridge between two columns: bare {reach(bridge, 2, 60)} m; trussed 1 m deep {reach(lambda D: bridge(D, 1), 2, 80)} m")
    print(f"TOWERS, with a sideways push of {PUSH} of the weight:")
    hl = reach(lambda H: tower(H), 1, 80, PUSH); print(f"6. lone column: {hl} m")
    for gp in (1, 2):
        print(f"7. two columns {gp} m apart, tied by a beam every 2 m: {reach(lambda H: tower(H, (0, gp), tie=2), 2, 120, PUSH)} m; tied every 5 m: {reach(lambda H: tower(H, (0, gp), tie=5), 5, 120, PUSH)} m")
    hb = reach(lambda H: tower(H, (0, 1), brace=True), 2, 150, PUSH); print(f"8. two columns 1 m apart, a brace in every metre: {hb} m")
    hw = reach(lambda H: tower(H, (0, 1, 2), brace=True), 2, 200, PUSH); print(f"9. three columns, base 2 m wide, braced: {hw} m; four columns, base 3 m: {reach(lambda H: tower(H, (0, 1, 2, 3), brace=True), 2, 260, PUSH)} m")
    H = min(hb, 40); t = tower(H, (0, 1), brace=True)
    f, n = collapse(t, {find(t, (0, 0), (1, 1))}, PUSH); print(f"   the braced pair at {H} m, its lowest brace gnawed: {f} of {n} pieces come down")
    f, n = collapse(t, {find(t, (0, 0), (0, 1))}, PUSH); print(f"   the braced pair at {H} m, one foot gnawed: {f} of {n} pieces come down")
    t = tower(H, (0, 1), brace=True); mid = H // 2 - (H // 2) % 2; f, n = collapse(t, {find(t, (0, mid), (1, mid + 1))}, PUSH); print(f"   the braced pair at {H} m, a brace half way up taken out: {f} of {n} pieces come down")
    for fl in (1, 2, 3):
        h = hut(fl); print(f"11. the hut's section (4 m between columns, {fl} floor(s) of 2 m walls, floors and roof loaded), no brace: worst piece at {worst(h):.2f} of its strength, with the push {worst(h, PUSH):.2f}")
    h = hut(2); f, n = collapse(h, {find(h, (4, 0), (4, 1))}, PUSH); print(f"   the two-floor hut, its downhill foot gnawed: {f} of {n} pieces come down")
    print("COST: one solve of a 2D frame here (dense, numpy), by size:")
    for H in (17, 84, 334):
        t = tower(H, (0, 1, 2), brace=True); t0 = time.time(); solve(t.el, t.fix, t.extra); print(f"   {len(t.el)} pieces, {3 * (3 * (H + 1))} numbers to solve: {1000 * (time.time() - t0):.0f} ms")
