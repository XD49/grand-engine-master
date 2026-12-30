# BUILD-SYSTEM-1: three support rules run over the same six builds. Pure arithmetic, no game code.
# One level of a build seen from above, squares of 1 m. A build is:
#   cols  {square: metres from the ground up to this level}   a column, wall stack or rock block right under the square
#   beams [(squareA, squareB)]   a beam lies on two squares    floors {squares}    walls {squares} (stand on a beam or a column top)
# RULE 1 "reach":  every lying piece holds within 3 squares (4 ways, along lying pieces) of a square with a column under it.
# RULE 2 "reach and span" (the pick): a FLOOR holds within 3 squares of a column top or of a beam that holds (today's 3).
#          A straight line of BEAMS holds up to OUT squares past its last support and SPAN squares between two supports.
#          A support of a beam line: a column under it, or its end against a beam that itself lies between two supports.
# RULE 3 "fading strength" (Valheim's way): a column top has 100 less UP for every metre of height; every square sideways
#          costs SIDE (along a beam: SIDE_BEAM); a piece holds while it has MIN or more.
# RULE H "his rule" (the director, 30 Dec; THE PICK): without a beam a piece reaches 1 square past what holds it; along a wood
#          beam, 3. Our reading: a beam holds when both its squares are at most 3 squares, counted along beam squares (round
#          corners too), from a square with a column under it; a floor holds on a column top or 1 square (4 ways) from a
#          column top or from a beam that holds. Nothing more between two columns: 3 from each side.
# RULE H- the same, but a beam counts only along its own straight line, from a column under that line.
# In every rule a wall holds if what it stands on holds.
import itertools
D4 = ((1, 0), (-1, 0), (0, 1), (0, -1))
D8 = D4 + ((1, 1), (1, -1), (-1, 1), (-1, -1))   # his answer of 30 Dec: a floor's 1 square counts corners too (beams stay along their row)
OUT, SPAN = 4, 8
UP, SIDE, SIDE_BEAM, MIN = 10, 25, 12, 10
def bfs(start, cells, lim):
    dist = dict(start); todo = sorted(dist, key=dist.get)
    while todo:
        c = todo.pop(0)
        for d in D4:
            q = (c[0] + d[0], c[1] + d[1])
            if q in cells and q not in dist and dist[c] + 1 <= lim: dist[q] = dist[c] + 1; todo.append(q)
    return dist
def rule1(cols, beams, floors):
    bs = {s for b in beams for s in b}; flat = bs | floors
    d = bfs({s: 0 for s in cols if s in flat}, flat, 3); return {s for s in bs if s in d}, {s for s in floors if s in d}
def lines(beams):
    # straight lines of beams: beams of one direction that touch end to end on one row
    out = []; left = [tuple(sorted(b)) for b in beams]
    while left:
        b = left.pop(); horiz = b[0][1] == b[1][1]; run = set(b); grew = True
        while grew:
            grew = False
            for o in left[:]:
                if (o[0][1] == o[1][1]) != horiz: continue
                if any(abs(p[0] - q[0]) + abs(p[1] - q[1]) == 1 and (p[1] == q[1] if horiz else p[0] == q[0]) for p in o for q in run): run |= set(o); left.remove(o); grew = True
        out.append(sorted(run))
    return out
def rule2(cols, beams, floors):
    ls = lines(beams); between = set(); held = set()
    for _ in range(6):
        nb, nh = set(), set()
        for run in ls:
            sup = [i for i, s in enumerate(run) if s in cols]
            horiz = len(run) > 1 and run[0][1] == run[1][1]
            for i in (0, len(run) - 1):       # an end against a beam that lies between two supports (or on a column)
                s = run[i]; step = (1, 0) if horiz else (0, 1); out = (s[0] - step[0], s[1] - step[1]) if i == 0 else (s[0] + step[0], s[1] + step[1])
                sides = [out] + [(s[0] + d[0], s[1] + d[1]) for d in D4 if (d[0] == 0) == horiz]
                if any(q in between and q not in run for q in sides) and i not in sup: sup.append(i)
            sup.sort()
            for i, s in enumerate(run):
                lo = [j for j in sup if j <= i]; hi = [j for j in sup if j >= i]
                if lo and hi and (hi[0] - lo[-1] - 1 <= SPAN): nb.add(s); nh.add(s)
                elif (lo and i - lo[-1] <= OUT) or (hi and hi[0] - i <= OUT): nh.add(s)
        if nb == between and nh == held: break
        between, held = nb, nh
    start = {s: 0 for s in cols if s in floors}
    for f in floors:
        if any((f[0] + d[0], f[1] + d[1]) in held for d in D4): start.setdefault(f, 1)
    d = bfs(start, floors, 3); return held, set(d)
def rule3(cols, beams, floors):
    bs = {s for b in beams for s in b}; flat = bs | floors; st = {s: 100 - UP * h for s, h in cols.items() if s in flat}
    mate = {}
    for a, b in beams: mate[a] = b; mate[b] = a
    todo = list(st)
    while todo:
        c = todo.pop(0)
        for d in D4:
            q = (c[0] + d[0], c[1] + d[1])
            if q not in flat: continue
            v = st[c] - (SIDE_BEAM if (q in bs and c in bs) else SIDE)
            if v >= MIN and v > st.get(q, -1): st[q] = v; todo.append(q)
    return {s for s in bs if s in st}, {s for s in floors if s in st}
NOBEAM, BEAM = 1, 9   # 30 Dec, later: a beam reaches further than Valheim (stand-in 10 m of beam from its column: its own square and 9 more); floors stay 1
def his_floors(cols, held, floors):
    out = {f for f in floors if f in cols}
    return out | {f for f in floors if any((f[0] + d[0], f[1] + d[1]) in held or (f[0] + d[0], f[1] + d[1]) in cols for d in D8)} if NOBEAM == 1 else out
def ruleH(cols, beams, floors):
    live = [tuple(b) for b in beams]
    while True:
        bs = {s for b in live for s in b}; d = bfs({s: 0 for s in cols if s in bs}, bs, BEAM)
        keep = [b for b in live if b[0] in d and b[1] in d]
        if len(keep) == len(live): break
        live = keep
    held = {s for b in live for s in b}; return held, his_floors(cols, held, floors)
def ruleHs(cols, beams, floors):
    held = set(); allb = [tuple(sorted(b)) for b in beams]
    for run in lines(beams):
        sup = [i for i, s in enumerate(run) if s in cols]; ok = {s for i, s in enumerate(run) if any(abs(i - j) <= BEAM for j in sup)}
        held |= {s for b in allb if b[0] in run and b[1] in run and b[0] in ok and b[1] in ok for s in b}
    return held, his_floors(cols, held, floors)
RULES = (("H  his rule (pick)", ruleH), ("H- straight only", ruleHs), ("1 flat 3 (20 Dec)", rule1), ("2 reach and span", rule2), ("3 fading strength", rule3))
def show(name, cols, beams, floors, walls=()):
    bs = {s for b in beams for s in b}; res = []
    for rn, r in RULES:
        hb, hf = r(cols, beams, floors); hw = {w for w in walls if w in hb or w in cols}
        res.append(f"   rule {rn:18}: beam squares {len(hb)} of {len(bs)}, floors {len(hf)} of {len(floors)}, walls {len(hw)} of {len(walls)}" + ("   ALL HOLD" if len(hb) == len(bs) and len(hf) == len(floors) and len(hw) == len(walls) else ""))
    print(name); print("\n".join(res))
def ring(n):                                    # beams round the edge of an n x n floor, each two squares
    sq = [(i, 0) for i in range(n - 1)] + [(n - 1, j) for j in range(n - 1)] + [(i, n - 1) for i in range(n - 1, 0, -1)] + [(0, j) for j in range(n - 1, 0, -1)]
    return [(sq[i], sq[i + 1]) for i in range(0, len(sq), 2)]
def hut(n, cols):
    b = ring(n); bs = {s for x in b for s in x}; fl = {(i, j) for i in range(n) for j in range(n)} - bs; return cols, b, fl, bs
def fewest(n, hts, rule):
    b = ring(n); bs = {s for x in b for s in x}; fl = {(i, j) for i in range(n) for j in range(n)} - bs; cells = sorted(bs | fl)
    for k in range(1, 7):
        for cs in itertools.combinations(cells, k):
            hb, hf = rule({c: hts(c) for c in cs}, b, fl)
            if len(hb) == len(bs) and len(hf) == len(fl): return k, cs
    return None, None
print(f"numbers: rule H: {NOBEAM} without a beam, {BEAM} along a wood beam; rules 1 to 3: floor reach 3; rule 2: a beam line {OUT} out past a support, {SPAN} between two; rule 3: 100 at the ground, -{UP} a metre up, -{SIDE} a square sideways (-{SIDE_BEAM} along a beam), holds from {MIN}\n")
# --- A. the hut on 20 degrees: 3 x 3, beams round the edge with walls on them, a floor in the middle; row j = 0 uphill
h20 = lambda c: 1 if c[1] == 0 else 2
c4 = {c: h20(c) for c in ((0, 0), (2, 0), (0, 2), (2, 2))}
show("A. HUT 3 x 3 on 20 degrees, 4 corner columns (1, 1, 2, 2 m), 4 beams, walls on all 8 edge squares", *hut(3, c4))
show("A2. the same hut on ONE column under a corner", *hut(3, {(0, 0): 1}))
show("A3. the same hut on ONE column under the middle (the floor's square)", *hut(3, {(1, 1): 2}))
for rn, r in RULES: k, cs = fewest(3, h20, r); print(f"   fewest columns for the whole hut, rule {rn}: {k} at {cs}")
# --- B. 6 x 6 on 20 degrees
h6 = lambda c: 1 + c[1] // 2
c9 = {(i, j): h6((i, j)) for i in (0, 3, 5) for j in (0, 3, 5)}
show("\nB. 6 x 6 on 20 degrees, 9 columns by eye, beams round the edge (10), walls on the edge (20), 16 floors inside", *hut(6, c9))
show("B2. the same on the 4 corner columns only", *hut(6, {c: h6(c) for c in ((0, 0), (5, 0), (0, 5), (5, 5))}))
for rn, r in RULES[:4]: k, cs = fewest(6, h6, r); print(f"   fewest columns for the whole 6 x 6, rule {rn}: {k} at {cs}")
# --- C. off a cliff: columns at x = 0 and x = -3 on the cliff top (1 m), a line of beams and then floors straight out
print("\nC. OFF A CLIFF: a line straight out past the last column (at x = 0), one square wide")
for rn, r in RULES:
    bm = fm = 0
    for nb in range(0, 8):
        for nf in range(0, 3):
            for lay in (0, 1):                  # 0: the first beam starts past the column; 1: a beam lies on the column and goes on out
                beams = [((-3 - lay, 0), (-2 - lay, 0)), ((-1 - lay, 0), (0 - lay, 0))] + [((1 - lay + 2 * i, 0), (2 - lay + 2 * i, 0)) for i in range(nb)]
                last = 2 * nb - lay if nb else 0; fl = {(last + 1 + i, 0) for i in range(nf)}
                if nb == 0 and lay: continue
                hb, hf = r({(0, 0): 1, (-3 - lay, 0): 1}, beams, fl)
                if len(hb) == 4 + 2 * nb and len(hf) == nf: bm = max(bm, last); fm = max(fm, last + nf)
    f0 = max(nf for nf in range(8) if len(r({(0, 0): 1}, [], {(i, 0) for i in range(nf + 1)})[1]) == nf + 1)
    print(f"   rule {rn:18}: floors alone reach {f0} m out; beams reach {bm} m out (walls may stand that far); beams then floors: a deck {fm} m out")
# --- D. a bridge between two columns
print("\nD. A BRIDGE between two columns of 2 m: the longest clear gap between them, one square wide")
for rn, r in RULES:
    best = {}
    for kind in ("floors", "beams"):
        for gap in range(0, 21, 2):
            a, b = (0, 0), (gap + 1, 0); cols = {a: 2, b: 2}
            if kind == "floors": hb, hf = r(cols, [], {(i, 0) for i in range(gap + 2)}); ok = len(hf) == gap + 2
            else: bl = [((i, 0), (i + 1, 0)) for i in range(0, gap + 2, 2)]; hb, hf = r(cols, bl, set()); ok = len(hb) == gap + 2
            if ok: best[kind] = gap
    print(f"   rule {rn:18}: floors alone {best.get('floors')} m, beams {best.get('beams')} m")
# --- E. a tower: one column stack, a floor on top, how far the floor reaches
print("\nE. A TOWER: a platform on one column stack; how far its floor reaches from the column")
for rn, r in RULES:
    row = []
    for h in (1, 2, 3, 5, 8):
        n = max(k for k in range(0, 6) if len(r({(0, 0): h}, [], {(i, 0) for i in range(k + 1)})[1]) == k + 1); row.append(f"{h} m high: {n}")
    print(f"   rule {rn:18}: " + ", ".join(row))
# --- F. one foot gnawed: the hut of A loses a downhill corner column
c3 = dict(c4); del c3[(2, 2)]
show("\nF. ONE FOOT GNAWED: the hut of A without its downhill corner column (2, 2)", *hut(3, c3))
c2 = dict(c3); del c2[(0, 2)]
show("F2. both downhill columns gone", *hut(3, c2))

# --- G. what stands today (flat 3) and what his rule does to it: a room of walls with a roof of floor units
print("\nG. A ROOM: walls round the edge, a roof of floor units over all of it; roof squares that hold")
for n in (3, 4, 5, 6, 8):
    edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}; fl = {(i, j) for i in range(n) for j in range(n)}
    a = len(ruleH({c: 2 for c in edge}, [], fl)[1]); b = len(rule1({c: 2 for c in edge}, [], fl)[1])
    print(f"   {n} x {n} outside ({n - 2} x {n - 2} clear inside): his rule {a} of {n * n}, today {b} of {n * n}")
print("   a platform on ONE post: his rule", len(ruleH({(0, 0): 1}, [], {(i, j) for i in range(-4, 5) for j in range(-4, 5)})[1]), "squares, today", len(rule1({(0, 0): 1}, [], {(i, j) for i in range(-4, 5) for j in range(-4, 5)})[1]))
# a 5 x 5 room with one beam line across the middle, on the wall tops
n = 5; edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}
bm = [((0, 2), (1, 2)), ((2, 2), (3, 2))]; fl = {(i, j) for i in range(n) for j in range(n)} - {s for b in bm for s in b}
hb, hf = ruleH({c: 2 for c in edge}, bm, fl); print(f"   5 x 5 room with two beams across the middle: beam squares {len(hb)} of 4, roof {len(hf)} of {len(fl)}")
n = 8; edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}
bm = [((i, j), (i + 1, j)) for j in (2, 5) for i in (0, 2, 4, 6)]; fl = {(i, j) for i in range(n) for j in range(n)} - {s for b in bm for s in b}
hb, hf = ruleH({c: 2 for c in edge}, bm, fl); print(f"   8 x 8 room (6 clear) with two beam lines across: beam squares {len(hb)} of 16, roof {len(hf)} of {len(fl)}")
n = 6; edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}
bm = [((0, 2), (1, 2)), ((2, 2), (3, 2))]; fl = {(i, j) for i in range(n) for j in range(n)} - {s for b in bm for s in b}
for nm, r in (("H", ruleH), ("H-", ruleHs)):
    hb, hf = r({c: 2 for c in edge}, bm, fl); print(f"   6 x 6 room (4 clear) with two beams from one wall, rule {nm}: beam squares {len(hb)} of 4, roof {len(hf)} of {len(fl)}")
n = 5; edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}
bm = [((0, 2), (1, 2)), ((2, 2), (3, 2))]; fl = {(i, j) for i in range(n) for j in range(n)} - {s for b in bm for s in b}
hb, hf = ruleHs({c: 2 for c in edge}, bm, fl); print(f"   5 x 5 room with two beams, rule H-: beam squares {len(hb)} of 4, roof {len(hf)} of {len(fl)}")
bm = [((1, 2), (2, 2))]; fl = {(i, j) for i in range(n) for j in range(n)} - {s for b in bm for s in b}
hb, hf = ruleH({c: 2 for c in edge}, bm, fl); print(f"   5 x 5 room with ONE beam laid inside, not on a wall top: beam squares {len(hb)} of 2, roof {len(hf)} of {len(fl)}")

# --- G2. after his answers of 30 Dec: corners count for a floor's 1; a beam needs a column or wall under its own row (H-)
print("\nG2. ROOMS under the decided rule (H-, corners count): the fewest beams, searched")
def room_ok(n, bm):
    edge = {(i, j) for i in range(n) for j in range(n) if i in (0, n - 1) or j in (0, n - 1)}; bs = {s for b in bm for s in b}
    fl = {(i, j) for i in range(n) for j in range(n)} - bs; hb, hf = ruleHs({c: 2 for c in edge}, bm, fl); return len(hb) == len(bs) and len(hf) == len(fl)
for n in (5, 6, 7, 8):
    cand = [((i, j), (i + 1, j)) for j in range(1, n - 1) for i in range(0, n - 1)] + [((i, j), (i, j + 1)) for i in range(1, n - 1) for j in range(0, n - 1)]
    found = None
    for k in range(0, 5 if n < 8 else 4):
        for bm in itertools.combinations(cand, k):
            sq = [s for b in bm for s in b]
            if len(sq) == len(set(sq)) and room_ok(n, list(bm)): found = bm; break
        if found is not None: break
    print(f"   {n} x {n} outside ({n - 2} clear): " + (f"{len(found)} beam(s), for example {found}" if found is not None else f"more than {4 if n < 8 else 3} beams"))
print("   8 x 8 with two beam lines across (8 beams):", room_ok(8, [((i, j), (i + 1, j)) for j in (2, 5) for i in (0, 2, 4, 6)]))
def lined(n):   # full beam lines wall to wall on every third row from row 2 (n even)
    rows = list(range(2, n - 1, 3)); bm = [((i, j), (i + 1, j)) for j in rows for i in range(0, n, 2)]; return rows, bm, room_ok(n, bm)
for n in (8, 10, 12, 20):
    rows, bm, ok = lined(n); print(f"   {n} x {n} outside ({n - 2} clear) with full beam lines on rows {rows} ({len(bm)} beams): holds {ok}")
# what one gnawed support drops, under the decided rule: a long row on its supports
for name, cols, n in (("a row of 10 beam squares on ONE column at its end", [0], 10), ("the same row on two columns, one at each end", [0, 9], 10), ("a row of 20 on two end columns", [0, 19], 20), ("a row of 19 on ONE column in its middle", [9], 19)):
    bm = [((i, 0), (i + 1, 0)) for i in range(0, n - 1, 2)] if n % 2 == 0 else [((i, 0), (i + 1, 0)) for i in range(1, n - 1, 2)]
    bs = {q for b in bm for q in b}; hb, _ = ruleHs({(c, 0): 1 for c in cols}, bm, set())
    drop = [len(bs) - len(ruleHs({(c, 0): 1 for c in cols if c != g}, bm, set())[0]) for g in cols]
    print(f"   {name}: {len(hb)} of {len(bs)} beam squares hold; one column gnawed drops {drop} squares (and every wall on them)")
print("   a platform on ONE post, corners counted:", len(ruleHs({(0, 0): 1}, [], {(i, j) for i in range(-4, 5) for j in range(-4, 5)})[1]), "squares (3 x 3)")

# --- V. VALHEIM beside ours, in metres. A MODEL of their rule from the numbers in BUILD-RESEARCH-1, not their code.
#   Their pieces are 2 m (pole, beam, floor). A piece on the ground has its material's max. Each piece further on loses a share:
#   going up `up`, going sideways `side`. It holds while it has more than `min`. The sources disagree on how the loss adds up:
#   reading S (subtracting): each piece loses max x share.   reading M (multiplying): each piece keeps (1 - share) of the last.
VAL = {"wood": (100, 10, 1 / 8, 1 / 5), "core wood": (140, 10, 1 / 10, 1 / 6)}
def links(mx, mn, start, share, mode):
    k = 0; s = start
    while True:
        s = s - mx * share if mode == "S" else s * (1 - share)
        if s <= mn: return k
        k += 1
def first_up(mx, share, mode): return mx - mx * share if mode == "S" else mx * (1 - share)
def valheim(mat, mode):
    mx, mn, up, side = VAL[mat]
    col = 2 * (1 + links(mx, mn, mx, up, mode))                       # poles stacked from the ground
    out = 2 * links(mx, mn, first_up(mx, up, mode), side, mode)       # pieces past the one lying on a 2 m wall or pole
    return col, out
print("\nV. VALHEIM (a model, 2 m pieces) beside OURS (1 m squares), all in metres")
print(f"   ours: column any height; floor out 1; beam out {BEAM} ({BEAM + 1} with the column's own square); bridge {2 * BEAM} clear; flat roof 2 clear with nothing, {2 * BEAM} with beams from the walls")
for mat in VAL:
    for mode in "SM":
        col, out = valheim(mat, mode)
        print(f"   {mat:9} reading {mode}: column {col} m; a floor or beam out past a 2 m wall {out} m; a bridge between two 2 m columns {2 * out} m clear; a flat roof with nothing under it {2 * out} m clear")

# --- R. TAKE-DOWN ROUNDED DOWN (his answer 6): what mending should cost. Three ways, each tried in 20 000 random orders.
#   U "by lines, rounded UP" (DECIDED 30 Dec): a piece holds exactly ceil(cost x health share); a mend that lifts health across a line takes a stick.
#   L "by lines, rounded down": a piece holds exactly floor(cost x health share); a mend that lifts health across a line takes a stick.
#   A "pay first": the piece counts the wood in it as a fraction; a mend takes a stick BEFORE health may pass the wood in it.
#   B "pay last" (the pick while rounding was down; not needed now): the same count; mending runs ahead of the wood by up to one stick's worth, THEN takes a stick.
#   In A and B: wood = what was paid, less cost x (health lost) / full health; take-down gives floor(wood).
import random
def bk(way, C, h, H): return -(-C * h // H) if way == "U" else C * h // H   # U: rounded up (his later answer, 30 Dec); L: rounded down
def trial(way, C, H, rnd, steps=40):
    h = H; W = C * H; paid = C; got = 0; alive = True     # W = wood in the piece, in 1/H sticks
    for _ in range(steps):
        op = rnd.choice("dmmt")
        if not alive: paid += C; h = H; W = C * H; alive = True; continue
        if op == "d":
            d = rnd.randint(1, 12); d = min(d, h); h -= d; W -= C * d
            if way in "UL": W = bk(way, C, h, H) * H
            if h == 0: alive = False
        elif op == "m":
            for _ in range(6):                               # one hit = 6 health, a point at a time
                if h == H: break
                if way in "UL":
                    if bk(way, C, h + 1, H) > bk(way, C, h, H): paid += 1
                    h += 1; W = bk(way, C, h, H) * H
                elif way == "A":
                    if C * (h + 1) > W: paid += 1; W += H
                    h += 1
                else:
                    h += 1
                    if C * h - W >= H: paid += 1; W += H
        else:
            got += max(0, W // H); alive = False
    return paid, got
for C, H in ((1, 60), (2, 40), (3, 60), (4, 120)):
    row = []
    for way in "ULAB":
        rnd = random.Random(7); worst = max(g - p for p, g in (trial(way, C, H, rnd) for _ in range(20000)))
        # the bad case: one point of damage, mended, 60 times over on one piece
        h = H; W = C * H; paid = 0
        for _ in range(60):
            h -= 1; W -= C
            if way in "UL":
                W = bk(way, C, h, H) * H
                if bk(way, C, h + 1, H) > bk(way, C, h, H): paid += 1
                h += 1; W = bk(way, C, h, H) * H
            elif way == "A":
                if C * (h + 1) > W: paid += 1; W += H
                h += 1
            else:
                h += 1
                if C * h - W >= H: paid += 1; W += H
        row.append(f"{way}: most gained {worst}, 60 scratches mended cost {paid}, then take-down gives {max(0, W // H)}")
    print(f"R. cost {C}, health {H}: " + "; ".join(row))
