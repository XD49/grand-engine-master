# BUILD-SYSTEM-1: the DECIDED count rule with braces (way 1 of 7e; the director, 30 Dec: "Use the counted rule with braces, plus your two additions").
# A model on paper, not game code.   python rules_brace.py > rules_brace.txt
# Grid: squares 1 m, heights in HALF metres (k). Pieces:
#   ('c',x,y,k) column, ('w',..) wall, ('d',..) door, ('n',..) window: one half-metre cell from k to k+1 (a 1 m wall is two cells)
#   ('b',x,y,k,a) a beam square lying at height k along axis a (0 = x, 1 = y);  ('f',x,y,k) a floor square at height k
#   ('r',x,y,k,a,s) a brace in the bay from square (x,y) to the next along a, from height k to k+2; s=+1: low end at (x,y); s=-1: low end at the far square
# The rule, in twelfths of a square so every cost is whole:
#   a beam counts 48 from a support; a square along costs 12 (so 4 squares, the support's included); a square holds while what is left covers its own cost
#   B1  where a brace whose foot is on the ground's own pieces meets a beam, the beam counts 48 from there (two in a line at most)
#   B2  rows 1 m apart joined by a filled bay count as one: a square costs 12 / rows (3 at most), while the chain from the support is unbroken;
#       the rows count no more than the columns braced together under the support (the base)
#   B2 upright: a column on the ground counts 192; half a metre up costs 12 / columns braced together (3 at most) at that level (so 8, 16, 24 m)
#   a bay is FILLED by a brace, or by two neighbours of which one is a wall (a door or a window does not fill)
#   both ends: a whole row between two supports gets ONE square more, where the two counts meet (so it can still be placed a piece at a time)
#   a wall is heavy: where a wall and no brace fills the bay, a square (or a half metre up) costs half as much again
#   what stands on a beam and not on the ground pays 6 / rows for each half metre up, from what the beam square has left; the count never starts again
#   a floor holds on, or 1 square beside (corners too), a holding beam, a top, or the ground; a wall may hang 1 square sideways from a standing one
import random, itertools
E = ((1, 0), (0, 1)); VERT = "cwdn"
class W:
    def __init__(s, ground=None): s.p = set(); s.g = dict(ground or {})
    def col(s, x, y, k0, k1, kind='c'):
        for k in range(k0, k1): s.p.add((kind, x, y, k))
        return s
    def row(s, x0, x1, y, k, a=0):
        for i in range(x0, x1 + 1): s.p.add(('b', i, y, k, 0) if a == 0 else ('b', y, i, k, 1))
        return s
    def brace(s, x, y, k, a=0, sgn=1): s.p.add(('r', x, y, k, a, sgn)); return s
    def floor(s, x, y, k): s.p.add(('f', x, y, k)); return s
    def flat(s, x0, x1, y0=0, y1=0, h=0):
        for x in range(x0, x1 + 1):
            for y in range(y0, y1 + 1): s.g[(x, y)] = h
        return s
def solve(w, bonus=True, wallbrace=True):
    P, G = w.p, w.g; gh = lambda x, y: G.get((x, y), -10**6)
    cell = {(q[1], q[2], q[3]): q[0] for q in P if q[0] in VERT}
    beams = {q for q in P if q[0] == 'b'}; braces = {q for q in P if q[0] == 'r'}
    # cells that reach the ground through cells
    founded = set()
    for (x, y, k) in sorted(cell, key=lambda c: c[2]):
        if k == gh(x, y) or (x, y, k - 1) in founded: founded.add((x, y, k))
    hold = set()                                # pieces that hold
    def fill(x, y, a, lv):                      # is the bay from (x,y) to the next square along a filled at half-level lv?
        for k0 in (lv, lv - 1):
            for sg in (1, -1):
                if ('r', x, y, k0, a, sg) in hold: return 2
        if not wallbrace: return 0
        c1 = (x, y, lv); c2 = (x + E[a][0], y + E[a][1], lv); k1, k2 = cell.get(c1), cell.get(c2)
        if k1 in ('c', 'w') and k2 in ('c', 'w') and 'w' in (k1, k2) and (k1, *c1) in hold and (k2, *c2) in hold: return 1
        return 0
    def fillf(x, y, a, lv):                     # the same for the ground's own stacks, by what is placed (used for how high a stack may go)
        for k0 in (lv, lv - 1):
            for sg in (1, -1):
                if ('r', x, y, k0, a, sg) in P: return 2
        if not wallbrace: return 0
        c1 = (x, y, lv); c2 = (x + E[a][0], y + E[a][1], lv); k1, k2 = cell.get(c1), cell.get(c2)
        return 1 if (k1 in ('c', 'w') and k2 in ('c', 'w') and 'w' in (k1, k2)) else 0
    def group(x, y, k):                         # columns braced together at this half-level, in a line, 3 at most
        best = (1, False)
        for a in (0, 1):
            n = 1; heavy = False
            for d in (1, -1):
                cx, cy = x, y
                while n < 3:
                    nx, ny = cx + d * E[a][0], cy + d * E[a][1]; ox, oy = (cx, cy) if d > 0 else (nx, ny); fl = fillf(ox, oy, a, k)
                    nk = k if (nx, ny, k) in cell else k - 1             # the neighbour may be one cell behind, so two stacks can be raised in turn;
                    if not fl and wallbrace and (nx, ny, nk) in cell:    # it may itself stand on a beam (a hut's wall beside its corner post)
                        k1, k2 = cell.get((cx, cy, k)), cell.get((nx, ny, nk))
                        if k1 in ('c', 'w') and k2 in ('c', 'w') and 'w' in (k1, k2): fl = 1
                    if ((nx, ny, nk) in cell or gh(nx, ny) == k) and fl: n += 1; cx, cy = nx, ny; heavy = heavy or fl == 1
                    else: break
            if (12 // n) * (3 if heavy and n > 1 else 2) < (12 // best[0]) * (3 if best[1] and best[0] > 1 else 2): best = (n, heavy)
        return best
    valid = set()                               # the ground's own stacks, as high as their bracing lets them stand
    for (x, y, k) in founded:
        if k != gh(x, y): continue
        left, kk = 192, k
        while (x, y, kk) in founded:
            g, heavy = group(x, y, kk)           # each half metre pays by the bracing at its own level (the calculation agrees: frame2d_sweep.txt, PART)
            left -= (12 // g) * (3 if heavy and g > 1 else 2) // 2
            if left < 0: break
            valid.add((x, y, kk)); kk += 1
    for c in valid: hold.add((cell[c], *c))
    def support(q):                             # a beam square that lies on the ground or on a stack that stands on the ground
        _, x, y, k, a = q; return gh(x, y) == k or (x, y, k - 1) in valid
    st = {}                                     # beam square -> {mode: count left}; mode 'S' support, ('T', base, dir, rows) unbroken truss, 'N' bare
    up = {}                                     # a cell not on the ground -> {rows: count left}
    hang = set()
    def put(d, key, mode, v):
        e = d.setdefault(key, {})
        if e.get(mode, -1) < v: e[mode] = v; return True
        return False
    def rows(q, d, placed=False):               # the heights of the rows braced together at square q toward d, and whether a wall does the bracing
        _, x, y, k, a = q; ox, oy = (x, y) if d > 0 else (x - E[a][0], y - E[a][1]); hs = [k]; heavy = False
        there = beams if placed else hold; fl = fillf if placed else fill
        h = k
        while (('b', x, y, h + 2, a) in there) and fl(ox, oy, a, h) and fl(ox, oy, a, h + 1): heavy = heavy or 1 in (fl(ox, oy, a, h), fl(ox, oy, a, h + 1)); h += 2; hs.append(h)
        h = k
        while (('b', x, y, h - 2, a) in there) and fl(ox, oy, a, h - 2) and fl(ox, oy, a, h - 1): heavy = heavy or 1 in (fl(ox, oy, a, h - 2), fl(ox, oy, a, h - 1)); h -= 2; hs.append(h)
        return sorted(hs), heavy
    def basecount(q, d, hs):                    # columns (or ground) braced together behind the support, the rows carried back over them
        _, x, y, k, a = q; lo, hi = hs[0], hs[-1]; b = 1; px, py = x, y
        for j in (1, 2):
            sx, sy = px - d * E[a][0], py - d * E[a][1]; ox, oy = (sx, sy) if d > 0 else (px, py)
            ok = all(('b', sx, sy, h, a) in hold for h in hs) and (gh(sx, sy) == lo or (sx, sy, lo - 1) in valid)
            ok = ok and all(fill(ox, oy, a, lv) for lv in range(max(gh(sx, sy), gh(px, py), lo - 10**3), hi))
            if not ok: break
            b += 1; px, py = sx, sy
        return b
    changed = True
    while changed:
        changed = False
        for q in beams:                         # supports
            if support(q) and put(st, q, 'S', 48): changed = True
        for q in braces:                        # B1, and whether a brace holds at all
            _, x, y, k, a, sg = q; fx, fy = (x, y) if sg > 0 else (x + E[a][0], y + E[a][1]); tx, ty = (x + E[a][0], y + E[a][1]) if sg > 0 else (x, y)
            def footok(fx, fy, k): return gh(fx, fy) >= k or (fx, fy, k) in valid or (fx, fy, k - 1) in valid
            lowx, lowy = fx - (tx - fx), fy - (ty - fy)                     # the foot of a brace below, in the same line
            below = ('r', min(lowx, fx), min(lowy, fy), k - 2, a, sg)
            b1 = footok(fx, fy, k) or (below in hold and footok(lowx, lowy, k - 2))
            def meets(mx, my, h): return any(('b', mx, my, h, aa) in hold for aa in (0, 1)) or (cell.get((mx, my, h)), mx, my, h) in hold or (cell.get((mx, my, h - 1)), mx, my, h - 1) in hold or gh(mx, my) >= h
            if (b1 or meets(fx, fy, k) or meets(tx, ty, k + 2)) and q not in hold: hold.add(q); changed = True
            top = ('b', tx, ty, k + 2, a)
            if b1 and top in beams and put(st, top, 'N', 48): changed = True
        for q in list(st):
            if q not in hold: hold.add(q); changed = True
        def step(q, d, relax=False):
            nonlocal changed
            _, x, y, k, a = q; nq = ('b', x + d * E[a][0], y + d * E[a][1], k, a)
            if nq not in beams: return
            hs, heavy = rows(q, d); m = min(3, len(hs))
            for mode, pv in list(st[q].items()):
                if mode == 'S': b = basecount(q, d, hs) if m > 1 else 1; me = min(m, b)
                elif mode != 'N' and mode[2] == d: b = mode[1]; me = min(m, b)
                else: b = 1; me = 1
                cost = (12 // me) * (3 if heavy and me > 1 else 2) // 2; v = pv - cost
                if v < (0 if relax else cost): continue
                if relax: v = cost
                nm = ('T', b, d, me) if me > 1 else 'N'
                for h in (hs if me > 1 else [k]):
                    t = ('b', nq[1], nq[2], h, a)
                    if t in beams and put(st, t, nm, v): changed = True
        for q in list(st):                      # steps along a row
            for d in (1, -1): step(q, d)
        if bonus:                               # both ends: a whole row between two supports gets ONE square more, where the two counts meet
            for q in [q for q in st if 'S' in st[q]]:
                _, x, y, k, a = q; run = [q]; cx, cy = x, y
                while True:
                    cx, cy = cx + E[a][0], cy + E[a][1]; t = ('b', cx, cy, k, a)
                    if t not in beams: run = None; break
                    run.append(t)
                    if support(t): break
                if not run or len(run) < 3: continue
                miss = [i for i in range(1, len(run) - 1) if run[i] not in st]
                if len(miss) == 1:
                    i = miss[0]
                    if run[i - 1] in st: step(run[i - 1], 1, True)
                    if run[i + 1] in st: step(run[i + 1], -1, True)
        for c, kind in cell.items():            # what stands on a beam, and what hangs sideways
            if c in founded: continue           # a stack that stands on the ground holds by its own count only: a beam on it gives it no new one
            x, y, k = c
            for a in (0, 1):
                for mode, pv in st.get(('b', x, y, k, a), {}).items():
                    me = 1 if mode in ('S', 'N') else mode[3]; cost = 6 // me
                    if pv - cost >= cost and put(up, c, me, pv - cost): changed = True
            for me, pv in list(up.get((x, y, k - 1), {}).items()):
                cost = 6 // me
                if pv - cost >= cost and put(up, c, me, pv - cost): changed = True
            if c not in up and c not in hang and kind in "wdn":
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    n = (x + dx, y + dy, k)
                    if n in valid or n in up: hang.add(c); changed = True; break
            if (c in up or c in hang) and (kind, *c) not in hold: hold.add((kind, *c)); changed = True
        for q in beams:                         # a beam on a stack that stands on a beam: the count goes on, it never starts again
            _, x, y, k, a = q
            for me, pv in up.get((x, y, k - 1), {}).items():
                if put(st, q, 'N', pv): changed = True
    for q in P:
        if q[0] != 'f': continue
        _, x, y, k = q
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                nx, ny = x + dx, y + dy
                if gh(nx, ny) == k or (nx, ny, k - 1) in valid or (nx, ny, k - 1) in up or ('b', nx, ny, k, 0) in hold or ('b', nx, ny, k, 1) in hold: hold.add(q)
    return hold
def fallen(w, **kw):                            # what falls, and what falls after that, until the rest stands
    v = W(w.g); v.p = set(w.p)
    while True:
        h = solve(v, **kw)
        if h == v.p: return w.p - v.p
        v.p = h
def stands(w, **kw): return not fallen(w, **kw)
def rowreach(w, y, k, x0=0, a=0, **kw):         # how many squares of the row at height k hold, counted from x0 outward
    h = w.p - fallen(w, **kw); n = 0
    while (('b', x0 + n, y, k, 0) if a == 0 else ('b', y, x0 + n, k, 1)) in h: n += 1
    return n
def gnaw(w, gone, **kw):
    v = W(w.g); v.p = set(w.p) - set(gone); f = fallen(v, **kw); return len(f), len(v.p), f
def order_ok(w, tries=12, seed=1, **kw):        # any order of placing ends in the same build, if each piece is only placed when it would hold
    rnd = random.Random(seed); want = solve(w, **kw)
    for _ in range(tries):
        todo = list(w.p); rnd.shuffle(todo); v = W(w.g); moved = True
        while moved and todo:
            moved = False
            for q in list(todo):
                v.p.add(q)
                if q in solve(v, **kw): todo.remove(q); moved = True
                else: v.p.discard(q)
        if v.p != want: return False
    return True
# ---------- builds (2 m columns: cells 0..3, the beam at k = 4)
def cant(L=30, knee=0, colh=4):
    w = W().flat(-3, L + 2).col(0, 0, 0, colh).row(0, L, 0, colh)
    for j in range(knee): w.brace(j, 0, colh - 2 * (knee - j), 0, 1)
    return w
def truss(L=30, deep=1, ncol=2, skip=None, wall=False, lone_rows=None):
    top = 4 + 2 * deep; w = W().flat(-4, L + 2)
    for c in range(ncol):
        w.col(-c, 0, 0, top)
        if c:
            for k in range(0, top, 2): w.brace(-c, 0, k, 0, 1 if (k // 2 + c) % 2 == 0 else -1)
    for d in range(deep + 1): w.row(-(ncol - 1), L, 0, 4 + 2 * d)
    for d in range(deep):
        for i in range(L):
            if skip == i and d == 0: continue
            if wall: w.col(i, 0, 4 + 2 * d, 6 + 2 * d, 'w'); w.col(i + 1, 0, 4 + 2 * d, 6 + 2 * d, 'w')
            else: w.brace(i, 0, 4 + 2 * d, 0, 1 if (i + d) % 2 == 0 else -1)
    return w
def bridge(D, deep=0, ncol=1):
    top = 4 + 2 * deep; w = W().flat(-4, D + 4)
    for x in (0, D): w.col(x, 0, 0, top)
    for d in range(deep + 1): w.row(0, D, 0, 4 + 2 * d)
    for d in range(deep):
        for i in range(D): w.brace(i, 0, 4 + 2 * d, 0, 1 if (i + d) % 2 == 0 else -1)
    return w
def tower(H, n=1, tie=0, brace=False, braceto=None, kind='c'):      # H in metres
    w = W().flat(0, n)
    for c in range(n): w.col(c, 0, 0, 2 * H, kind)
    for c in range(n - 1):
        if tie:
            for k in range(2 * tie, 2 * H + 1, 2 * tie): w.row(c, c + 1, 0, k)
        if brace:
            for k in range(0, 2 * (braceto or H), 2): w.brace(c, 0, k, 0, 1 if (k // 2) % 2 == 0 else -1)
    return w
def towerh(**kw):
    best = 0
    for H in range(1, 40):
        if stands(tower(H, **kw)): best = H
        else: break
    return best
def span(deep=0, **kw):
    best = 0
    for D in range(2, 60):
        if stands(bridge(D, deep), **kw): best = D
        else: break
    return best
def tipwall(make, L0=1, wallm=2, k=4, **kw):   # the furthest square that carries a wall of wallm metres with a roof beam square on it
    best = 0
    for L in range(L0, 30):
        w = make(L); w.col(L - 1, 0, k, k + 2 * wallm, 'w'); w.p.add(('b', L - 1, 0, k + 2 * wallm, 1))
        if stands(w, **kw): best = L
    return best
def hut(floors=1, door=True, n=5):              # n by n on a slope of half a metre a square; 6 columns; floors of 2 m walls
    g = {(x, y): x for x in range(-2, n + 2) for y in range(-2, n + 2)}; w = W(g); F = n          # the floor's height: half a metre over the uphill ground
    posts = [(0, 0), (n - 1, 0), (0, n - 1), (n - 1, n - 1), (0, n // 2), (n - 1, n // 2)]
    for (x, y) in posts: w.col(x, y, g[(x, y)], F)
    k = F
    for f in range(floors + 1):
        for y in (0, n // 2, n - 1): w.row(0, n - 1, y, k, 0)
        for x in (0, n - 1): w.row(0, n - 1, x, k, 1)
        for x in range(n):
            for y in range(n): w.floor(x, y, k)
        if f == floors: break
        for x in range(n):
            for y in range(n):
                if x in (0, n - 1) or y in (0, n - 1):
                    kind = 'd' if (door and f == 0 and (x, y) == (n - 1, 1)) else 'n' if (x, y) == (2, n - 1) else 'w'
                    w.col(x, y, k, k + 4, kind)
        k += 4
    return w, posts
def cnt(f): 
    c = {}
    for q in f: c[q[0]] = c.get(q[0], 0) + 1
    names = dict(c='column', w='wall', d='door', n='window', b='beam', f='floor', r='brace')
    return ", ".join(f"{v} {names[k]} piece(s)" for k, v in sorted(c.items())) or "nothing"
if __name__ == "__main__":
    W2 = {}   # the calculation's numbers (frame2d.txt, frame2d_sweep.txt first block), to check "never above"
    out = []
    def line(name, v, calc=None):
        flag = "" if calc is None else ("   calculation: " + str(calc) + ("" if v <= calc else "   ABOVE THE CALCULATION"))
        if name.startswith("truss 1 m deep on ONE"): flag += "   (ABOVE: the one case, see the page)"
        print(f"{name}: {v}{flag}"); out.append((name, v, calc))
    print("THE COUNT RULE WITH BRACES. Wood: bare beam 4 m, lone column 8 m. Lengths in m of beam from the column's square; heights in m.")
    print("A. Out from a column")
    line("bare beam", rowreach(cant(), 0, 4), 4)
    line("knee brace 1 by 1", rowreach(cant(knee=1), 0, 4), 5)
    line("brace two long", rowreach(cant(knee=2), 0, 4), 6)
    line("three braces in a line, 3 m column (only two count, so this line does not reach the beam's count)", rowreach(cant(knee=3, colh=6), 0, 6), 6)
    line("truss 1 m deep on 2 braced columns", rowreach(truss(deep=1, ncol=2), 0, 6), 8)
    line("truss 2 m deep on 3 braced columns", rowreach(truss(deep=2, ncol=3), 0, 8), 13)
    line("truss 3 m deep on 3 braced columns", rowreach(truss(deep=3, ncol=3), 0, 10), 13)
    line("truss 2 m deep on 2 braced columns", rowreach(truss(deep=2, ncol=2), 0, 8), 10)
    line("truss 1 m deep on ONE column (its first brace is a knee brace)", rowreach(truss(deep=1, ncol=1), 0, 6), None)
    print("   calculation: 3. ABOVE THE CALCULATION, the one case: two rows are heavier than one and the lone column bends. The count never takes reach away when a piece is added.")
    for nm, sk, calc in (("first", 0, 4), ("middle (bay 5 of 7)", 4, 8), ("last (bay 7)", 6, 10)):
        line(f"1 m truss, the {nm} brace missing", rowreach(truss(L=8, deep=1, ncol=2, skip=sk), 0, 6), calc)
    t = truss(L=7, deep=1, ncol=2)
    for nm, q in (("first bay's brace", ('r', 0, 0, 4, 0, 1)), ("the brace of bay 5", ('r', 4, 0, 4, 0, 1)), ("the column under the support", [('c', 0, 0, k) for k in range(6)]), ("the base's lowest brace", ('r', -1, 0, 0, 0, -1))):
        gone = q if isinstance(q, list) else [q]; assert all(g in t.p for g in gone), q
        n, tot, f = gnaw(t, gone); print(f"   the standing 8 m truss, gnawed: {nm}: {n} of {tot} pieces fall ({cnt(f)})")
    print("B. Between two columns (m from column to column)")
    line("bridge, bare, WITHOUT the both-ends bonus", span(0, bonus=False), 10)
    line("bridge, bare", span(0), 10)
    line("bridge, trussed 1 m deep, on lone columns (each end counts as a knee brace)", span(1), 18)
    line("bridge, trussed 2 m deep, on lone columns", span(2), 21)
    def bspan(deep, ncol):
        best = 0
        for D in range(2, 60):
            w = bridge(D, deep)
            for x0, sg in ((0, -1), (D, 1)):
                for c in range(1, ncol):
                    x = x0 + sg * c; w.col(x, 0, 0, 4 + 2 * deep)
                    for k in range(0, 4 + 2 * deep, 2): w.brace(min(x, x - sg), 0, k, 0, 1)
                    for d in range(deep + 1): w.p.add(('b', x, 0, 4 + 2 * d, 0))
            if stands(w): best = D
            else: break
        return best
    line("bridge, trussed 1 m deep, each end on 2 braced columns", bspan(1, 2), 24)
    line("bridge, trussed 2 m deep, each end on 2 braced columns", bspan(2, 2), 26)
    line("bridge, trussed 2 m deep, each end on 3 braced columns", bspan(2, 3), 26)
    for D, deep in ((8, 0), (span(1), 1)):
        b = bridge(D, deep); n, tot, f = gnaw(b, [q for q in b.p if q[0] == 'c' and q[1] == D]); print(f"   the {D} m bridge{' (trussed)' if deep else ''}, one end column gnawed: {n} of {tot} pieces fall ({cnt(f)}); {sum(1 for q in b.p if q[0] == 'b' and q[3] == 4) - sum(1 for q in f if q[0] == 'b' and q[3] == 4)} m of its deck still stands")
    print("C. Up")
    line("lone column", towerh(), 9)
    line("two columns tied by a beam every 2 m (a tie earns nothing)", towerh(n=2, tie=2), 11)
    line("two columns, a brace every metre", towerh(n=2, brace=True), 24)
    line("three columns braced", towerh(n=3, brace=True), 25)
    line("four columns braced", towerh(n=4, brace=True), 27)
    line("two WALLS side by side (a wall fills its bay, and is heavy)", towerh(n=2, kind='w'), 21)
    line("three WALLS side by side", towerh(n=3, kind='w'), 22)
    line("a lone wall", towerh(kind='w'), None)
    best = 0
    for H in range(8, 30):
        if stands(tower(H, n=2, brace=True, braceto=8)): best = H
    line("two columns braced up to 8 m, bare above", best, 16)
    def part(lo, skip=()):
        best = 0
        for H in range(4, 40):
            w = tower(H, n=2, brace=True); w.p -= {q for q in w.p if q[0] == 'r' and (q[3] < 2 * lo or q[3] // 2 in skip)}
            if stands(w): best = H
        return best
    line("two columns braced only above 4 m", part(4), 12)
    line("two columns braced only above 2 m", part(2), 14)
    line("two columns, the lowest brace missing", part(0, (0,)), 17)
    t = tower(16, n=2, brace=True)
    for nm, gone in (("its lowest brace", [('r', 0, 0, 0, 0, 1)]), ("a brace half way up", [('r', 0, 0, 16, 0, 1)]), ("one foot", [('c', 0, 0, 0)])):
        assert all(g in t.p for g in gone); n, tot, f = gnaw(t, gone); print(f"   the 16 m braced pair, gnawed: {nm}: {n} of {tot} pieces fall ({cnt(f)})")
    print("D. A 2 m wall with a roof beam on it, on the furthest square that carries it (m from the column)")
    line("on a bare beam", tipwall(lambda L: cant(L)), 2)
    line("on a knee brace", tipwall(lambda L: cant(L, knee=1)), 3)
    line("on a truss 1 m deep", tipwall(lambda L: truss(L, 1, 2), k=6), 9)
    line("on a truss 2 m deep", tipwall(lambda L: truss(L, 2, 3), k=8), 12)
    print("E. Walls as braces: beam rows with WALLS between them and no brace")
    line("walls 1 m high between 2 rows, on 2 braced columns", rowreach(truss(deep=1, ncol=2, wall=True), 0, 4), 7)
    w = W().flat(-4, 34)
    for c in (0, -1): w.col(c, 0, 0, 8)
    for k in (0, 2, 4, 6): w.brace(-1, 0, k, 0, 1)
    w.row(-1, 30, 0, 4).row(-1, 30, 0, 8)
    for i in range(31): w.col(i, 0, 4, 8, 'w')
    line("walls 2 m high between 2 rows (no row between)", rowreach(w, 0, 4), 8)
    line("walls 2 m high, 3 rows, on 3 braced columns", rowreach(truss(deep=2, ncol=3, wall=True), 0, 4), 10)
    line("the same rows, walls NOT counted as braces", rowreach(truss(deep=2, ncol=3, wall=True), 0, 4, wallbrace=False), None)
    line("for comparison, the real truss: 1 m deep", rowreach(truss(deep=1, ncol=2), 0, 6), 8)
    line("for comparison, the real truss: 2 m deep", rowreach(truss(deep=2, ncol=3), 0, 8), 13)
    for kind, nm in (('d', 'doors'), ('n', 'windows')):
        w = truss(deep=1, ncol=2, wall=True); w.p = {((kind,) + q[1:]) if q[0] == 'w' else q for q in w.p}
        line(f"the 1 m rows with {nm} in place of walls", rowreach(w, 0, 4), None)
    w = W().flat(-4, 34).col(0, 0, 0, 4).row(0, 30, 0, 4)
    for i in range(31): w.col(i, 0, 4, 5, 'w')
    w.row(0, 30, 0, 5)
    line("HALF walls (0.5 m) between two rows half a metre apart, one column", rowreach(w, 0, 4), None)
    print("F. Huts, 5 by 5 on a slope (half a metre a square), 6 columns, a door and a window, NO brace")
    for fl in (1, 2, 3, 4):   # the downhill corner stands 2.5 m of column and 2 m of wall for each floor
        h, posts = hut(fl); f = fallen(h); f0 = fallen(h, wallbrace=False)
        print(f"   {fl} floor(s) ({len(h.p)} pieces): {'all stands' if not f else str(len(f)) + ' fall: ' + cnt(f)}; with walls NOT counted as braces: {'all stands' if not f0 else str(len(f0)) + ' fall: ' + cnt(f0)}")
        if f and len(f) < 8: print("      fallen:", sorted(f))
    for fl in (5, 6):
        h, posts = hut(fl); f = fallen(h); print(f"   {fl} floors: {'all stands' if not f else str(len(f)) + ' fall: ' + cnt(f)}")
    h, posts = hut(2)
    for (x, y) in posts[:2] + posts[4:5]:
        gone = [q for q in h.p if q[0] == 'c' and (q[1], q[2]) == (x, y)]; n, tot, f = gnaw(h, gone); print(f"   two floors, the column at {(x, y)} gnawed: {n} of {tot} fall ({cnt(f)})")
    print("G. Builds he has played, at the 4 m beam (walls on the edge, a flat roof of floor squares; n by n outside)")
    for n in (3, 4, 5, 6, 7, 8, 9, 10, 12):
        g = {(x, y): 0 for x in range(-1, n + 1) for y in range(-1, n + 1)}; w = W(g)
        for x in range(n):
            for y in range(n):
                if x in (0, n - 1) or y in (0, n - 1): w.col(x, y, 0, 4, 'w')
                w.floor(x, y, 4)
        f = fallen(w); nb = 0; cols = 0; note = ""
        while f and nb < n:                      # add full beam lines across, from wall to wall, until the roof holds
            nb += 1; w2 = W(g); w2.p = set(w.p)
            ys = [round(i * (n - 1) / (nb + 1)) for i in range(1, nb + 1)]
            for y in ys: w2.row(0, n - 1, y, 4, 0)
            f = fallen(w2)
            if f and all(q[0] in 'bf' for q in f) and nb >= (n - 2 + 2) // 3:      # the lines are enough but too long: one column under the middle of each
                w3 = W(g); w3.p = set(w2.p)
                for y in ys: w3.col(n // 2, y, 0, 4)
                if not fallen(w3): f = set(); cols = len(ys); note = f", each with one column under its middle ({cols} columns)"
        print(f"   room {n} by {n}: roof alone {'holds' if nb == 0 else 'loses its middle'}; beam lines across to hold it: {nb}{note}{'' if not f else ' (still falling: ' + cnt(f) + ')'}")
    print("H. Small pieces: half steps and sideways walls")
    w = W().flat(-2, 6).col(0, 0, 0, 3).row(0, 3, 0, 3).floor(4, 0, 3).floor(5, 0, 3); f = fallen(w); print(f"   a 1.5 m column, a beam at 1.5 m: {rowreach(w, 0, 3)} m of beam; a floor 1 past its end {'holds' if ('f', 4, 0, 3) not in f else 'falls'}, 2 past {'holds' if ('f', 5, 0, 3) not in f else 'falls'}")
    w = W().flat(-2, 6).col(0, 0, 0, 4, 'w').col(1, 0, 2, 4, 'w').col(2, 0, 2, 4, 'w'); f = fallen(w); print(f"   a wall hanging sideways from a standing wall: 1 square {'holds' if ('w', 1, 0, 2) not in f else 'falls'}, 2 squares {'holds' if ('w', 2, 0, 2) not in f else 'falls'}")
    w = W().flat(-2, 6).col(0, 0, 0, 4).floor(0, 0, 4).floor(1, 0, 4).col(1, 0, 4, 8, 'w'); f = fallen(w); print(f"   a wall on a plain floor: {'holds' if ('w', 1, 0, 4) not in f else 'falls'}")
    print("I. Order of placing (12 random orders each; a piece is placed only when it would hold)")
    for nm, w in (("truss 1 m deep", truss(L=7, deep=1, ncol=2)), ("bare bridge 8 m", bridge(8, 0)), ("trussed bridge", bridge(span(1), 1)), ("braced pair 16 m", tower(16, n=2, brace=True)), ("two-floor hut", hut(2)[0]), ("wall rows", truss(L=6, deep=1, ncol=2, wall=True))):
        full = W(w.g); full.p = solve(w); print(f"   {nm}: {order_ok(full)}")
    print("J. Never above the calculation:", "TRUE for every row that has one" if all(c is None or isinstance(c, str) or v <= c for _, v, c in out) else "BROKEN, see above")
