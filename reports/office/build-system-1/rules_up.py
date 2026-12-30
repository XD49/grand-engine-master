# BUILD-SYSTEM-1, PROPOSAL (30 Dec): how far up. A model on paper, whole metres, no floors.  python rules_up.py > rules_up.txt
# Pieces: a column or wall cell (x, y, z) fills z..z+1; a beam square (x, y, z, axis) lies at height z, on top of the cell z-1.
# A beam row = a straight run of beam squares of one axis. feet: {(x, y): ground z} where a column may stand on the ground.
# The answer is the least fixed point (grown from the ground), so it cannot depend on the order of placing.
import random
DRAFT = dict(name="the Lead's draft, as written", reach=9, L1=12, L2=18, C1=10, C2=20, T=10, cap=False)
FIXED = dict(DRAFT, name="the draft + 'nothing on one foot stands higher than a lone column'", cap=True)
TWO   = dict(FIXED, name="two values only: one foot 12, two feet 20", L1=12, L2=20, C1=12, C2=20)
TODAY = dict(DRAFT, name="the plan today (no count upward)", L1=10**6, L2=10**6, C1=10**6, C2=10**6, T=10**6)
def solve(cols, beams, feet, P):
    rows, seen = [], set()
    for b in sorted(beams):
        if b in seen: continue
        x, y, z, ax = b; dx, dy = (1, 0) if ax == 'x' else (0, 1)
        while (x - dx, y - dy, z, ax) in beams: x -= dx; y -= dy
        r = []
        while (x, y, z, ax) in beams: r.append((x, y, z, ax)); seen.add((x, y, z, ax)); x += dx; y += dy
        rows.append(r)
    bat = {}
    for b in beams: bat.setdefault(b[:3], []).append(b)
    held = {}; BIG = 10**6     # a grounded cell: ('G', its ground); anything else: ('N', the set of (count left, highest top allowed) no other pair beats)
    def prune(ps):
        ps = set(ps); return frozenset(p for p in ps if not any(q != p and q[0] >= p[0] and q[1] >= p[1] for q in ps))
    def put(p, pairs):
        old = held.get(p)
        if old and old[0] == 'G': return False
        new = prune(set(pairs) | (set(old[1]) if old else set()))
        if not new or (old and new == old[1]): return False
        held[p] = ('N', new); return True
    ch = True
    while ch:
        ch = False
        info = []
        for r in rows:
            sup = [(i, (q[0], q[1], q[2] - 1)) for i, q in enumerate(r) if (q[0], q[1], q[2] - 1) in held]
            info.append((sup, sum(1 for _, c in sup if held[c][0] == 'G')))
        for r, (sup, ng) in zip(rows, info):
            for i, q in enumerate(r):
                opts = []
                for j, c in sup:
                    d = abs(i - j)
                    if d > P['reach']: continue
                    if held[c][0] == 'G': vs = [((P['L2'] if ng >= 2 else P['L1']) - d, held[c][1] + (P['C2'] if ng >= 2 else P['C1']) if P['cap'] else BIG)]
                    else: vs = [(v[0] - d, v[1]) for v in held[c][1]]
                    opts += [v for v in vs if v[0] >= 0 and q[2] <= v[1]]
                if opts and put(q, opts): ch = True
        tie = set()   # (x, y, t): a held beam square over a grounded cell, in a row with two or more grounded columns under it
        for r, (sup, ng) in zip(rows, info):
            if ng >= 2:
                for i, c in sup:
                    if held[c][0] == 'G' and r[i] in held: tie.add((c[0], c[1], c[2] + 1))
        for c in sorted(cols, key=lambda c: c[2]):
            x, y, z = c
            if held.get(c, (0,))[0] == 'G': continue
            g0 = feet.get((x, y)) if z == feet.get((x, y), None) else (held[(x, y, z - 1)][1] if held.get((x, y, z - 1), (0,))[0] == 'G' else None)
            if g0 is not None:
                top = z + 1 - g0
                if top <= P['C1'] or (top <= P['C2'] and any((x, y, t) in tie and z + 1 - t <= P['T'] for t in range(g0 + 1, z + 1))): held[c] = ('G', g0); ch = True; continue
            src = [held[b] for b in bat.get((x, y, z), []) if b in held] + ([held[(x, y, z - 1)]] if (x, y, z - 1) in held else [])
            opts = [(v[0] - 1, v[1]) for h in src if h[0] == 'N' for v in h[1] if v[0] - 1 >= 0 and z + 1 <= v[1]]
            if opts and put(c, opts): ch = True
    return held
def col(x, y, z0, z1): return {(x, y, z) for z in range(z0, z1)}
def row(ax, a, b, other, z): return {((i, other, z, 'x') if ax == 'x' else (other, i, z, 'y')) for i in range(a, b + 1)}
def top(held, x, y):  # highest held cell top at a square
    zs = [c[2] + 1 for c in held if len(c) == 3 and c[:2] == (x, y)]; return max(zs) if zs else None
def show(name, cols, beams, feet, P, gnaw=True):
    h = solve(cols, beams, feet, P); n = len(cols) + len(beams); hc = sum(1 for p in h if len(p) == 3); hb = len(h) - hc
    sl = [max(p[0] for p in v[1]) for v in h.values() if v[0] != 'G']
    print(f"   {name}: stands {hc} of {len(cols)} m of column or wall, {hb} of {len(beams)} beam squares" + (f"; least count left {min(sl)}" if sl else ""))
    if gnaw:
        for f, gz in sorted(feet.items()):
            if (f[0], f[1], gz) not in cols: continue
            h2 = solve(cols - {(f[0], f[1], gz)}, beams, feet, P)
            print(f"      foot {f} gnawed: {hc - 1 - sum(1 for p in h2 if len(p) == 3)} more m of column or wall fall, {hb - sum(1 for p in h2 if len(p) == 4)} beam squares fall")
    return h
def order_ok(cols, beams, feet, P, n=12):
    full = set(solve(cols, beams, feet, P)); rnd = random.Random(7)
    for _ in range(n):
        todo = list(cols | beams); rnd.shuffle(todo); pc, pb = set(), set(); go = True
        while go:
            go = False
            for p in list(todo):
                c2, b2 = (pc | {p}, pb) if len(p) == 3 else (pc, pb | {p})
                if p in solve(c2, b2, feet, P): pc, pb = c2, b2; todo.remove(p); go = True
        if pc | pb != full: return False
    return True
def hut5(floors=2):
    feet = {(0, 0): -1, (4, 0): -1, (0, 4): -2, (4, 4): -2}; cols, beams = set(), set()
    for (x, y), g in feet.items(): cols |= col(x, y, g, 0)
    edge = [(x, y) for x in range(5) for y in range(5) if x in (0, 4) or y in (0, 4)]
    ring = lambda z: row('x', 0, 3, 0, z) | row('y', 0, 3, 4, z) | row('x', 1, 4, 4, z) | row('y', 1, 4, 0, z)   # beams of 2, pinwheel: each side its own row
    for f in range(floors):
        beams |= ring(2 * f)
        for (x, y) in edge: cols |= col(x, y, 2 * f, 2 * f + 2)
    beams |= ring(2 * floors); return cols, beams, feet
for P in (TODAY, DRAFT, FIXED, TWO):
    print(f"\n== {P['name']}: reach {P['reach']}; out + up on one foot {P['L1']}, held from both sides {P['L2']}; a lone column {P['C1']} m, tied {P['C2']} m")
    F1 = {(0, 0): 0}
    # 1 the tip
    base = col(0, 0, 0, 2); bm = row('x', 0, 9, 0, 2)
    for x in (9, 5, 1):
        h = solve(base | col(x, 0, 2, 60), bm, F1, P); print(f"   1. a beam 9 out on a 2 m column; a column on the beam at {x} out stands {top(h, x, 0) - 2 if top(h, x, 0) else 0} m up from the beam")
    h = solve(base | col(9, 0, 2, 3), bm | row('x', 9, 40, 0, 3), F1, P); print(f"   1b. a 1 m column on the tip and a new beam on it: the new beam goes {max([p[0] for p in h if len(p) == 4 and p[2] == 3] + [9]) - 9} squares further out")
    h = solve(col(0, 0, 0, 10) | col(1, 0, 10, 80), row('x', 0, 1, 0, 10), F1, P); print(f"   1c. a 10 m column, a beam on its top, a column on the beam one square out: its top stands {top(h, 1, 0)} m over the ground")
    # 2 the bridge
    F2 = {(0, 0): 0, (19, 0): 0}; base = col(0, 0, 0, 2) | col(19, 0, 0, 2); bm = row('x', 0, 19, 0, 2)
    for x in (9, 5, 1):
        h = solve(base | col(x, 0, 2, 60), bm, F2, P); print(f"   2. an 18 clear bridge on 2 m columns; a column on it {x} from a column stands {top(h, x, 0) - 2 if top(h, x, 0) else 0} m up from the beam")
    c = base | col(9, 0, 2, 2 + (top(solve(base | col(9, 0, 2, 60), bm, F2, P), 9, 0) or 2) - 2) if P is not TODAY else base | col(9, 0, 2, 11)
    show("2. the bridge with that column in its middle", c, bm, F2, P)
    # 3 a lone tower
    h = solve(col(0, 0, 0, 80), set(), F1, P); print(f"   3. a lone column stands {top(h, 0, 0)} m")
    if P is TODAY: continue
    # 4 a frame of two columns
    F4 = {(0, 0): 0, (3, 0): 0}
    for t in (10, 5, 20):
        cc = col(0, 0, 0, 40) | col(3, 0, 0, 40); h = solve(cc, row('x', 0, 3, 0, t), F4, P); print(f"   4. two columns 2 clear apart, tied by a beam line at {t} m: they stand {top(h, 0, 0)} m")
    hh = P['C2']; show(f"4. the two-column frame, {hh} m, tied at 10 m", col(0, 0, 0, hh) | col(3, 0, 0, hh), row('x', 0, 3, 0, 10), F4, P)
    # 5 a tower of four columns: ties along x at 10 m, along y at 9 m (two beams cannot share the square over a column)
    F5 = {(0, 0): 0, (3, 0): 0, (0, 3): 0, (3, 3): 0}; cc = set()
    for f in F5: cc |= col(f[0], f[1], 0, hh)
    rings = row('x', 0, 3, 0, 10) | row('x', 0, 3, 3, 10) | row('y', 0, 3, 0, 9) | row('y', 0, 3, 3, 9)
    show(f"5. four columns, {hh} m, tied along x at 10 m and along y at 9 m", cc, rings, F5, P)
    show("5b. the same with ties along x only", cc, row('x', 0, 3, 0, 10) | row('x', 0, 3, 3, 10), F5, P)
    # 6 the 5 x 5 hut on a slope
    for fl in (1, 2, 3):
        c, b, f = hut5(fl); show(f"6. the 5 x 5 hut on a slope (columns 1 and 2 m), {fl} floor(s) of 2 m walls, beams round each level", c, b, f, P, gnaw=(fl == 2))
    c, b, f = hut5(2); print("   placing order (12 random orders each, pieces that do not hold yet are tried again): hut", order_ok(c, b, f, P), " four-column tower", order_ok(cc, rings, F5, P), " bridge", order_ok(base | col(9, 0, 2, 8), bm, F2, P))
