# ART-COMPOUND-1, part 1: the stations. Each is one task of a foundry in its own building, made of the blocks of ../v02/blocks.py. Plain Python.
# Cells: the ground is the plane z = 0. A floor is a block at z = -1, so every door is level with the snow. AIR = dug-out cells under the ground.
# THE RULES OF EVERY STATION: 3 cells inside its walls stay free all round, so a door may be cut anywhere along a side. Doors are 3 x 3 m, square.
# A roof reaches 3 cells from anything that stands. Further in it stays open to the sky.
import os, sys; sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "v02")); sys.dont_write_bytecode = True
from blocks import *
import blocks as bk_; covers0 = bk_.covers
def covers(b, e): return bool(b) and (e == Z or abs(dot(e, b[1])) == 1) if b and b[0] == "Beam" else covers0(b, e)
class Dug(Mesh):                                                          # the block mesh of v02, and nothing is drawn against the earth
    COLD = set(); AIR = set(); EARTH = None                                            # EARTH: on a slope, the function that says whether an empty cell is earth
    def open(s, k, f):
        q = add(k, f)
        if Dug.EARTH(q) if Dug.EARTH else q[2] < 0 and q not in Dug.AIR and q not in s.G: return False
        return not covers(s.G.get(q), neg(f))                            # also the undersides of a ceiling below the ground, which v02 never draws
    def q(s, pts, n, m, off=(.5, .5, .5)): Mesh.q(s, pts, n, S if m == "Glow" and s.k in Dug.COLD else m, off)      # a cold runner, mould or mouth is plain steel
    def Beam(s, a):                                                       # THE MACHINE BEAM, cast steel, runs along a: a wide top, a web, a narrower foot, a rib every second metre
        u = cross(Z, a); P = lambda l, w, z: tuple(a[i]*l+u[i]*w+Z[i]*z for i in range(3)); e = [d for d in (a, neg(a)) if not s.open(s.k, d)]
        s.box(P(-.5, -.5, .30), P(.5, .5, .5), S, [Z]*(not s.open(s.k, Z))+e); s.box(P(-.5, -.36, -.5), P(.5, .36, -.34), S, e); s.box(P(-.5, -.13, -.34), P(.5, .13, .30), S, [Z, z_]+e)
        if sum(s.k[:2]) % 2 == 0: s.box(P(-.06, -.34, -.34), P(.06, .34, .30), S, (Z, z_))
ran = lambda a, b, s=1: range(a, b+1, s); D2 = ((1, 0), (0, 1), (-1, 0), (0, -1))                       # 0 = +x, 1 = +y, 2 = -x, 3 = -y
def rot(p, r):
    for _ in range(r % 4): p = (-p[1], p[0], p[2])
    return p
class World:
    def __init__(s): s.G = {}; s.AIR = set(); s.floor = set(); s.lamps = []; s.props = []; s.tell = {}; s.tracks = []
    def at(s, x0, y0, w, d, r):                                          # a frame of w x d cells, turned r quarter turns, its low corner at x0, y0
        ox, oy = ((0, 0), (d-1, 0), (w-1, d-1), (0, w-1))[r % 4]; G = s.G
        def turn(a): return tuple(turn(v) for v in a) if isinstance(a, tuple) and a and isinstance(a[0], tuple) else rot(a, r) if isinstance(a, tuple) else a
        def cell(x, y, z): q = rot((x, y, z), r); return (q[0]+ox+x0, q[1]+oy+y0, z)
        def put(x, y, z, t, a=0, over=True):
            k = cell(x, y, z)
            if over or k not in G: G[k] = (t, turn(a)); s.AIR.discard(k)
        def fill(xs, ys, zs, t, a=0, over=True): [put(x, y, z, t, a, over) for x in xs for y in ys for z in zs]
        def cut(xs, ys, zs): [G.pop(cell(x, y, z), None) for x in xs for y in ys for z in zs]
        def pt(x, y, z): q = cell(x-.5, y-.5, z); return (q[0]+.5, q[1]+.5, z)                            # a point given in the frame's own metres
        put.fill, put.cut, put.cell, put.pt, put.w, put.d, put.r, put.W = fill, cut, cell, pt, w, d, r, s
        put.lamp = lambda x, y, z, e: s.lamps.append((*pt(x, y, z), e)); put.prop = lambda n, x, y, z, a=0: s.props.append((n, *pt(x, y, z), a+90*r)); return put
def shell(p, h, m="Block", rib=6, foot=True, top="slope"):               # floor, walls, ribs of cast steel, a flared foot, a sloping top edge
    w, d = p.w, p.d; p.fill(range(w), range(d), (-1,), "Block")
    p.fill(range(w), (0, d-1), range(h), m); p.fill((0, w-1), range(d), range(h), m)
    for x in range(0, w, rib) if rib else (): p.fill((x,), (0, d-1), range(h), "Cast")
    for y in range(0, d, rib) if rib else (): p.fill((0, w-1), (y,), range(h), "Cast")
    p.fill((0, w-1), (0, d-1), range(h+1), "Cast")
    if top == "slope": p.fill(ran(1, w-2), (0,), (h,), "Slope", (z_, Y)); p.fill(ran(1, w-2), (d-1,), (h,), "Slope", (z_, y_)); p.fill((0,), ran(1, d-2), (h,), "Slope", (z_, X)); p.fill((w-1,), ran(1, d-2), (h,), "Slope", (z_, x_))
SPAN = 16                                                                # the longest machine beam, in blocks
def spans(G):                                                            # every beam as (its cells, what stands at its two ends)
    for k, (t, a) in G.items():
        if t != "Beam" or G.get(add(k, neg(a))) == (t, a): continue
        run = [k]
        while G.get(add(run[-1], a)) == (t, a): run.append(add(run[-1], a))
        yield run, add(k, neg(a)), add(run[-1], a)
def flood(G, ground, par=None):                                          # how far each block hangs out from the nearest one that stands. A beam stands when both its ends rest on something that stands and it is no longer than SPAN: a floor reaches 3 from it as from a wall
    seed = set(ground); B_ = list(spans(G))
    while True:
        far = {k: 0 for k in seed}; B = [list(far)]; n = 0; par is not None and par.clear()
        while n < len(B):
            Q = list(B[n])
            while Q:
                k = Q.pop()
                if far[k] != n: continue
                for d in D6:
                    q = add(k, d); c = n+(d[2] == 0)
                    if q in G and far.get(q, 999) > c:
                        far[q] = c
                        if par is not None: par[q] = k
                        if c == n: Q.append(q)
                        else: len(B) <= c and B.append([]); B[c].append(q)
            n += 1
        new = [r for r, a, b in B_ if r[0] not in seed and len(r) <= SPAN and far.get(a) == 0 and far.get(b) == 0]
        if not new: return far
        [seed.update(r) for r in new]
def reach(G, AIR=()):                                                    # on flat ground: a block stands when earth lies under it or beside it. A ceiling over a dug room does not
    return flood(G, [k for k in G if k[2] <= 0 and any(q[2] < 0 and q not in G and q not in AIR for q in (add(k, d) for d in D6 if d != Z))])
def roof(p, z, t="Half"):                                                # spreads from whatever stands under it, or passes through it, and stops 3 cells out from what stands on the ground
    G = p.W.G; C = {p.cell(x, y, z) for x in range(p.w) for y in range(p.d)}; q0, q1 = min(C), max(C); F = reach({k: v for k, v in G.items() if q0[0]-3 <= k[0] <= q1[0]+3 and q0[1]-3 <= k[1] <= q1[1]+3}, p.W.AIR); far = {}
    for k in C: far[k] = F.get(k, 99) if k in G else F.get((k[0], k[1], z-1), 99)
    for n in range(4):
        for k in C:
            if far[k] == n:
                for a, b in D2:
                    q = (k[0]+a, k[1]+b, z)
                    if q in far and q not in G and far[q] > n+1: far[q] = n+1
    for k in C:
        if far[k] <= 3 and k not in G: G[k] = (t, 0)
def octa(p, cx, cy, r, zs, m, c):                                        # a solid with its four corners cut; r = half its width, c = the size of the cut
    for x in ran(-r, r):
        for y in ran(-r, r):
            e = abs(x)+abs(y)-(2*r-c)
            if e < 0 or c == 0: p.fill((cx+x,), (cy+y,), zs, m)
            elif e == 0: p.fill((cx+x,), (cy+y,), zs, "CastSlope" if m == "Cast" else "Slope", ((-1 if x > 0 else 1, 0, 0), (0, -1 if y > 0 else 1, 0)))
def tell(p, *cells): p.W.tell.setdefault(p.name, set()).update(p.cell(*c) for c in cells)
def vol(xs, ys, zs): return [(x, y, z) for x in xs for y in ys for z in zs]
# ---------------------------------------------------------------- the stations, in the order of the work
def BREAK(p):                                                              # 31 x 17, THE BREAKING YARD, open, a roof only along its back: bins of scrap under forked cranes that stand over the wall
    w, d = p.w, p.d; shell(p, 5); p.fill(range(w), ran(d-4, d-1), (5,), "Half", 0, False)
    p.fill(ran(7, 23), (9, 12), range(2), "Block"); [p.fill((x,), (10, 11), range(3), "Block") for x in (7, 12, 18, 23)]; [p.fill(a, (10, 11), (0,), "Rubble") for a in (ran(8, 11), ran(13, 17), ran(19, 22))]; p.fill(ran(14, 16), (10, 11), (1,), "Rubble")
    for x in (7, 15, 23): p.fill((x,), (9, 12), range(11), "Cast"); p.fill((x,), ran(6, 15), (10,), "Cast"); p(x, 8, 9, "CastSlope", (Z, Y)); p(x, 13, 9, "CastSlope", (Z, y_)); p.prop("hook", x+.5, 7.0, 10)
    tell(p, *vol(ran(7, 23), ran(9, 12), range(3))); [p.lamp(x, 5, 3, 60) for x in (6, 18, 27)]
def WATCH(p):                                                            # 13 x 13, 24 m, THE WATCH HOUSE: tall and thin, its head wider than its shaft, mouths looking out on all four sides
    w, d = p.w, p.d; shell(p, 21, rib=0, top="")
    for n, z in enumerate((14, 15)):
        o = n+1; p.fill(ran(-o, w-1+o), (-o, d-1+o), (z+1,), "Block"); p.fill((-o, w-1+o), ran(-o, d-1+o), (z+1,), "Block")
        for q, a in ((-o, Y), (d-1+o, y_)): p.fill(range(-n, w+n), (q,), (z,), "Slope", (Z, a)); 
        for q, a in ((-o, X), (w-1+o, x_)): p.fill((q,), range(-n, d+n), (z,), "Slope", (Z, a))
    p.fill(ran(-2, w+1), (-2, d+1), ran(17, 21), "Block"); p.fill((-2, w+1), ran(-2, d+1), ran(17, 21), "Block"); [p.fill(ran(2, w-3), (q,), (19,), "Slot", a) for q, a in ((-2, y_), (d+1, Y))]; [p.fill((q,), ran(2, d-3), (19,), "Slot", a) for q, a in ((-2, x_), (w+1, X))]
    for x, y in ((4, 6), (8, 6), (6, 4), (6, 8)): p.fill((x,), (y,), range(22), "Cast")
    p.cut((-2, w+1), (-2, d+1), range(30)); p.fill((-1, w), (-1, d), ran(16, 20), "Block")
    p.fill(ran(4, 8), ran(4, 8), (4, 5, 6), "Cast"); p.fill((6,), (6,), range(4), "Pipe"); p.fill(ran(5, 7), ran(5, 7), (0,), "Block"); roof(p, 15); roof(p, 21); [p(x, y, 21, "Half", 0, False) for x in ran(-1, w) for y in ran(-1, d)]; p.fill(ran(4, 8), ran(4, 8), (22, 23), "Cast"); tell(p, *vol(ran(4, 8), ran(4, 8), range(7))); [p.lamp(x, y, 2.6, 50) for x, y in ((2.5, 2.5), (10.5, 10.5))]
def WAKE(p):                                                             # 23 x 21, THE WAKING HOUSE: a warm stepped block in the middle, fire in its four sides, a wide way round it
    w, d = p.w, p.d; shell(p, 8); xs, ys = ran(7, 15), ran(7, 13); p.fill(xs, ys, range(13), "Cast"); 
    for q, a in ((7, y_), (13, Y)): p.fill(ran(9, 13), (q,), (1, 2), "Slot", a)
    for q, a in ((7, x_), (15, X)): p.fill((q,), ran(8, 12), (1, 2), "Slot", a)
    p.fill(ran(8, 14), (7,), (13,), "CastSlope", (z_, Y)); p.fill(ran(8, 14), (13,), (13,), "CastSlope", (z_, y_)); p.fill((7,), ran(8, 12), (13,), "CastSlope", (z_, X)); p.fill((15,), ran(8, 12), (13,), "CastSlope", (z_, x_)); [p(x, y, 13, "CastSlope", ((1 if x == 7 else -1, 0, 0), (0, 1 if y == 7 else -1, 0), z_)) for x in (7, 15) for y in (7, 13)]
    p.fill(ran(8, 14), ran(8, 12), (13,), "Cast"); p.fill(ran(9, 13), ran(9, 11), (14,), "Cast")
    for x in (3, w-4): p.fill((x,), (0,), range(8), "Cast"); 
    for q, a in ((0, y_), (d-1, Y)): p.fill(ran(8, 10), (q,), (5,), "Slot", a); p.fill(ran(13, 16), (q,), (5,), "Slot", a)
    roof(p, 8); tell(p, *vol(xs, ys, range(6))); [p.lamp(x, y, 2.2, 90) for x, y in ((5.4, 10.5), (17.6, 10.5), (11.5, 5.4), (11.5, 15.6))]
def CAST(p):                                                             # 33 x 18, THE CASTING HALL, sunk: a gallery level with the snow, the pouring pit 3 m under it, a low roof with a long slit
    w, d = p.w, p.d; shell(p, 3, rib=8, top=""); X0, X1, Y0, Y1 = 4, w-5, 4, d-5; p.cut(ran(X0, X1), ran(Y0, Y1), (-1,)); p.W.AIR |= {p.cell(*c) for c in vol(ran(X0, X1), ran(Y0, Y1), (-1, -2, -3))}; p.fill(ran(X0-1, X1+1), ran(Y0-1, Y1+1), (-4,), "Block"); p.fill(ran(X0-1, X1+1), (Y0-1, Y1+1), (-2, -3), "Block"); p.fill((X0-1, X1+1), ran(Y0-1, Y1+1), (-2, -3), "Block")
    for n in range(3): [(p.fill((x,), ys, (-1-n,), "Stair", a), p.fill((x,), ys, range(-3, -1-n), "Block")) for x, ys, a in ((X0+n, (Y0, Y0+1), x_), (X1-n, (Y1-1, Y1), X))]
    m = (Y0+Y1)//2; p.fill(ran(X0+3, X1-3), (m,), (-4,), "Channel"); [p.fill((x,), ys, (-4,), "Basin", "hot") for x in ran(X0+5, X1-5, 3) for ys in (ran(m-3, m-1), ran(m+1, m+3))]; p.fill((X0+2,), (m,), (-3, -2, -1, 0, 1), "Cast"); p(X0+3, m, -3, "Slot", X)
    [p.fill((x,), (y,), range(-3, 3), "Cast") for x in ran(X0+7, X1-7, 5) for y in (Y0, Y1)]; roof(p, 3); p.fill(range(w), (0,), (4,), "Slope", (z_, Y)); p.fill(range(w), (d-1,), (4,), "Slope", (z_, y_)); p.fill(range(w), (0, d-1), (3,), "Cast")
    tell(p, *vol(ran(X0+3, X1-3), ran(m-3, m+3), (-4,))); [p.lamp(x, m+.5, -1.4, 110) for x in ran(X0+5, X1-4, 6)]
def MAKE(p):                                                            # 19 x 17, THE PRODUCT HALL (The Cut makes legs): a square hall, two great frames stand out through its roof
    w, d = p.w, p.d; shell(p, 9, rib=9); p.fill((6, 12), ran(6, 10), range(17), "Cast"); p.fill(ran(7, 11), ran(6, 10), range(13, 17), "Cast"); p.fill(ran(7, 11), ran(6, 10), (0,), "Cast"); p.fill(ran(8, 10), ran(7, 9), (0,), "Basin", "hot"); p.fill(ran(7, 11), ran(7, 9), range(5, 13), "Cast")
    [p.fill((x,), (y,), (17,), "CastSlope", (z_, a)) for x in ran(6, 12) for y, a in ((6, Y), (10, y_))]; p.fill(ran(6, 12), ran(7, 9), (17,), "Cast"); 
    for q, a in ((0, y_), (d-1, Y)): p.fill(ran(4, 7), (q,), (6,), "Slot", a); p.fill(ran(11, 14), (q,), (6,), "Slot", a)
    for q, a in ((0, x_), (w-1, X)): p.fill((q,), ran(5, 11), (7,), "Slot", a)
    roof(p, 9); tell(p, *vol(ran(6, 12), ran(6, 10), range(8))); [p.lamp(9.5, y, 2.4, 95) for y in (4.8, 12.2)]; [p.prop("blank", x, y, 0, a) for x, y, a in ((4.6, 12.6, 0), (4.6, 13.2, 8), (14.5, 4.4, 80))]
def COLD(p):                                                             # 31 x 25, THE COLD YARD, open: a low wall, five tall fins side by side, finished machines in rows between them
    w, d = p.w, p.d; shell(p, 3, rib=0)
    for x in ran(5, 25, 5): p.fill((x,), ran(5, 19), range(10), "Block"); p.fill((x,), (5, 12, 19), range(11), "Cast"); p.fill((x,), ran(6, 18), (10,), "Half", 0, False); p.fill((x,), ran(11, 13), range(3), "Cast"); p.cut((x,), ran(11, 13), range(3))
    for x in ran(6, 21, 5): p.fill(ran(x, x+3), ran(6, 9), (-1,), "Basin", "cold"); p.fill(ran(x, x+3), ran(15, 18), (-1,), "Basin", "cold"); [p.fill(ran(x, x+3), (y,), (6,), "Pipe") for y in (7, 17)]; [p(q, y, 6, "Pipe", (a,)) for q, a in ((x, x_), (x+3, X)) for y in (7, 17)]
    tell(p, *vol(ran(5, 25), ran(5, 19), range(4))); [p.lamp(x, 12.5, 2.2, 45) for x in (8, 18)]; [p.prop("machine", x+.5+q, y+.5, 0, 0) for x in ran(6, 21, 5) for q in (.6, 2.4) for y in (6, 8, 16, 18)]
def JOIN(p):                                                            # 45 x 15, THE JOINING HALL: the long low one, a saw-toothed roof, half-made machines down its middle
    w, d = p.w, p.d; shell(p, 5, rib=5, top=""); p.fill(ran(5, w-6), ran(6, 8), (0,), "Cast")
    for x in ran(5, w-6, 5): p.fill((x,), ran(6, 8), range(5), "Cast"); p(x, 5, 3, "CastSlope", (Z, Y)); p(x, 9, 3, "CastSlope", (Z, y_)); p.fill((x,), (5, 9), (4,), "Cast")
    for x in ran(7, w-8, 5): p(x, 7, 1, "Half"); p.prop("blank", x+.5, 7.5, 1.5, 90)
    roof(p, 5, t="Block")
    for x in range(0, w-1, 5):
        c = [y for y in range(d) if all(p.W.G.get(p.cell(q, y, 5)) for q in ran(x, min(x+2, w-1)))]; p.fill((x,), c, (6, 7), "Block"); p.fill((x+1,), c, (6,), "Block"); p.fill((x+1,), c, (7,), "Slope", (z_, x_)); p.fill((x+2,), c, (6,), "Slope", (z_, x_))
    for x in range(1, w-4, 5): [p.fill(ran(x, x+3), (q,), (3,), "Slot", a) for q, a in ((0, y_), (d-1, Y))]
    tell(p, *vol(ran(5, w-6), ran(6, 8), range(3))); [p.lamp(x, y, 2.6, 45) for x in ran(7, w-7, 10) for y in (3.4, 11.6)]
def STORE(p):                                                            # 21 x 27, THE PARTS STORE: a blind bunker with leaning sides, no mouth, no window
    w, d = p.w, p.d; shell(p, 5, rib=0); 
    for y in (6, 13, 20): p.fill(ran(4, w-5), (y,), range(5), "Block"); p.fill((4, w-5), (y,), range(5), "Cast")
    [p.fill(a, (y,), (0,), "Half") for a in (ran(4, 8), ran(12, 16)) for y in (8, 11, 15, 18)]; [p.prop("blank", x+.5, y+.5, .5+.28*n, 90*(n % 2)) for x in (5, 7, 13, 15) for y in (8, 11, 15, 18) for n in range((x*3+y) % 4)]
    roof(p, 5, t="Block"); p.fill(ran(4, w-5), ran(6, d-7), (6, 7), "Block"); [p.fill(ran(3, w-4), (q,), (6,), "Slope", (z_, a)) for q, a in ((5, Y), (d-6, y_))]; [p.fill((q,), ran(6, d-7), (6,), "Slope", (z_, a)) for q, a in ((3, X), (w-4, x_))]
    tell(p, *vol(ran(4, 16), ran(8, 18), range(2))); [p.lamp(10.5, y, 2.6, 40) for y in (4, 10, 17, 23)]
def LOAD(p):                                                             # 37 x 17, THE LOADING YARD, open: no walls but the back one. A platform 1 m over the rail, a high canopy on posts, two crane arms over the wagons
    w, d = p.w, p.d; p.fill(range(w), range(d), (-1,), "Block"); p.cut(range(w), range(5), (-1,)); p.floor_cut = 5; p.fill(range(w), (d-1,), range(6), "Block"); [p.fill((x,), (d-1,), range(9), "Cast") for x in ran(0, w-1, 6)]
    p.fill(range(w), ran(5, 11), (0,), "Block"); p.fill(range(w), (5,), (0,), "Cast"); [p.fill(ran(x, x+2), (12,), (0,), "Stair", y_) for x in (4, 17, 30)]
    for x in ran(0, w-1, 6): p.fill((x,), (8,), range(1, 9), "Cast"); p.fill((x,), ran(5, 11), (8,), "Cast"); p.fill((x,), ran(13, d-1), (8,), "Cast"); p(x, 7, 7, "CastSlope", (Z, Y)); p(x, 9, 7, "CastSlope", (Z, y_))
    roof(p, 9)
    for x in (12, 24): p.fill((x,), (6,), range(1, 13), "Cast"); p.fill((x,), ran(3, 7), (12,), "Cast"); p(x, 5, 11, "CastSlope", (Z, Y)); p.prop("hook", x+.5, 3.2, 12)
    p.fill((6, 7), (6,), (1,), "Block"); [p.prop("blank", x, y, 1, a) for x, y, a in ((9, 9.6, 80), (10, 9.4, 92), (20.5, 6.8, 10), (27, 10, 90))]; tell(p, *vol(ran(0, w-1), ran(5, 8), range(3))); [p.lamp(x, 7, 5, 60) for x in (7, 19, 31)]
def MELT(p):                                                            # 35 x 35, 41 m, THE MELT HOUSE: the biggest mass, its corners cut. The furnace stands free in a round hall, the one stack goes up from it; the sky shows as a ring round it
    w = d = 35; c = 17; p.fill(range(w), range(d), (-1,), "Block")
    def ringwall(r, cc, zs, m):
        for x in ran(-r, r):
            for y in ran(-r, r):
                e = abs(x)+abs(y)-(2*r-cc)
                if e > 0: continue
                if e == 0: p.fill((c+x,), (c+y,), zs, "Slope" if m == "Block" else "CastSlope", ((-1 if x > 0 else 1, 0, 0), (0, -1 if y > 0 else 1, 0)))
                elif e == -1 or max(abs(x), abs(y)) == r: p.fill((c+x,), (c+y,), zs, m)
    ringwall(17, 9, range(11), "Block")
    for a in (-6, 6):
        for q in (0, w-1): p.fill((c+a,), (q,), range(13), "Cast"); p.fill((q,), (c+a,), range(13), "Cast")
    G = p.W.G; ins = lambda x, y: abs(x-c)+abs(y-c) <= 25-1
    octa(p, c, c, 5, range(0, 16), "Cast", 3); octa(p, c, c, 4, range(16, 21), "Cast", 2); octa(p, c, c, 2, range(21, 38), "Block", 1); octa(p, c, c, 2, range(38, 41), "Cast", 1)
    for z in ((1, 2), (6,), (10,), (18,)):
        r = 5 if z[0] < 16 else 4; k = 2 if r == 5 else 1; [p.fill(ran(c-k, c+k), (c+s_*r,), z, "Slot", (0, s_, 0)) for s_ in (-1, 1)]; [p.fill((c+s_*r,), ran(c-k, c+k), z, "Slot", (s_, 0, 0)) for s_ in (-1, 1)]
    p(c, c, 40, "Basin", "hot"); roof(p, 11, t="Block")
    for k in [p.cell(x, y, z) for x in range(w) for y in range(d) for z in (-1, 11) if not ins(x, y)]: G.pop(k, None)
    for s_ in (-1, 1): [p.fill((c+s_*q,), (c,), (9,), "Pipe") for q in ran(6, 16)]; p(c+s_*6, c, 9, "Pipe", (-s_, 0, 0) and ((-s_, 0, 0),)); p(c+s_*16, c, 9, "Pipe", ((s_, 0, 0),)); p.fill((c+s_*9, c+s_*13), (c,), range(9), "Pipe")
    for a in (-3, 3): [p.fill((c+a,), (q,), (8,), "Slot", b) for q, b in ((0, y_), (d-1, Y))]; [p.fill((q,), (c+a,), (8,), "Slot", b) for q, b in ((0, x_), (w-1, X))]
    # THE BOSS'S ROOM (Systems): closed, 25 x 20 m and 7 m high, under the hall. A stair of 8 steps goes down beside the furnace to a door of its own. The furnace's foot stands in the room
    F_ = -9; hall = (ran(c-12, c+12), ran(c-7, c+12)); stair = (ran(c-9, c+5), ran(c-11, c-9)); A = {(x, y, z) for x in hall[0] for y in hall[1] for z in range(F_+1, -1)}|{(x, y, z) for x in stair[0] for y in stair[1] for z in range(F_+1, 0 if x >= c-2 else -1)}|{(x, c-8, z) for x in ran(c-8, c-6) for z in range(F_+1, F_+4)}
    for n in range(8): A -= {(c+5-n, y, z) for y in stair[1] for z in range(F_+1, -1-n)}
    A = {k for k in A if not (k[0] >= c-2 and k[1] in stair[1] and k[2] < 0 and k[2] <= -1-(c+5-k[0]))}; skin = {add(k, q) for k in A for q in D6 if add(k, q)[2] < 0}-A
    p.cut(ran(c-2, c+5), stair[1], (-1,)); p.W.AIR |= {p.cell(*k) for k in A if k[2] < 0}; [p(*k, "Cast" if k[2] > F_ and (k[0]+k[1]) % 6 == 0 else "Block", 0, False) for k in skin if k[2] < -1 or k[0] < c-2 or k[1] not in stair[1]]; p.W.lid = [p.cell(*k[:2], -1) for k in A if k[2] == -2 and not (k[0] >= c-2 and k[1] in stair[1])]; [p.W.G.setdefault(k, ("Block", 0)) for k in p.W.lid]
    for n in range(8): p.fill((c+5-n,), stair[1], (-1-n,), "Stair", X)
    p.fill(ran(c-3, c+6), (c-8, c-12), (0,), "Half"); p.fill((c+6,), stair[1], (-1,), "Block"); octa(p, c, c+2, 3, range(F_+1, -1), "Cast", 1); [p.fill((c+a,), (c+2+b,), range(F_+1, -1), "Cast") for a in (-8, 8) for b in (-5, 5)]; [p.fill((c+a,), (c+2+3*s_,), (-7, -6), "Slot", (0, s_, 0)) for a in (-1, 0, 1) for s_ in (-1, 1)]; [p.lamp(c+.5+a, c+2.5, -5, 120) for a in (-6, 6)]; [p.W.G.setdefault(p.cell(x, y, -2), ("Beam", tuple(map(abs, rot(X, p.r))))) for y in (c-3, c+2, c+7) for x in hall[0]]; p.W.room = p.cell(c-7, c+8, F_+1)      # three beams carry the ceiling
    tell(p, *vol(ran(c-5, c+5), ran(c-5, c+5), range(8))); [p.lamp(c+.5+a, c+.5+b, 2.6, 150) for a, b in ((7.5, 0), (-7.5, 0), (0, 7.5), (0, -7.5))]
def POWER(p):                                                             # 23 x 13, THE POWER HOUSE: a small one, three fat boilers through its roof. A dead end
    w, d = p.w, p.d; shell(p, 4, rib=0, top="")
    for x in (5, 11, 17): octa(p, x, 6, 2, range(0, 9 if x != 11 else 12), "Cast", 1)
    p.fill(ran(8, 8), (6,), (7,), "Pipe", 0, False); p.fill(ran(14, 14), (6,), (7,), "Pipe", 0, False); p(8, 6, 7, "Pipe", (x_, X)); p(14, 6, 7, "Pipe", (x_, X)); roof(p, 4); tell(p, *vol(ran(3, 19), ran(4, 8), range(3))); [p.lamp(x, 2.6, 2.4, 30) for x in (5, 17)]
# ---------------------------------------------------------------- the work of a station that is left out goes on in its neighbour
def BREAK_in(p): [p.fill(ran(x, x+3), ys, (1, 2) if ys != (10,) else (1,), "Block" if ys != (10,) else "Rubble") for x in (8, 21) for ys in ((9,), (10,), (11,))]; [p.fill((q,), (10,), (1, 2), "Cast") for q in (8, 11, 21, 24)]      # two bins of scrap on the loading platform
def STORE_in(p): [p.fill((x,), (6, 7, 8), range(4), "Cast") for x in (31, 36)]; p.fill(ran(32, 35), (6, 7, 8), (1, 3), "Half"); [p.prop("blank", x+.5, y+.5, 1.5+.28*n, 90*(n % 2)) for x in (32, 34) for y in (6, 8) for n in range(2)]      # a rack of parts at the end of the joining bench
def COLD_in(p):                                                           # two cooling fins, finished machines beside them
    for x in (5, 17): p.fill((x,), ran(14, 16), range(6), "Block"); p.fill((x,), (14, 16), range(6), "Cast"); [p.prop("machine", x+.5+s_*1.2, y, 0, 0) for s_ in (-1, 1) for y in (15, 16.4)]
GUEST = dict(BREAK=("LOAD", BREAK_in), STORE=("JOIN", STORE_in), COLD=("WAKE", COLD_in))
SIZE = dict(LOAD=(37, 17), BREAK=(31, 17), MAKE=(19, 17), CAST=(33, 18), MELT=(35, 35), STORE=(21, 27), JOIN=(45, 15), WAKE=(23, 21), COLD=(31, 25), POWER=(23, 13), WATCH=(13, 13)); KIND = {n: globals()[n] for n in SIZE}
OPEN = ("LOAD", "BREAK", "COLD"); INSET = dict(MELT=13); FULL = dict(LOAD="Loading yard", BREAK="Breaking yard", POWER="Power house", MELT="Melt house", CAST="Casting hall", MAKE="Product hall", STORE="Parts store", JOIN="Joining hall", WAKE="Waking house", COLD="Cold yard", WATCH="Watch house"); FLOW = ("LOAD", "BREAK", "POWER", "MELT", "CAST", "MAKE", "STORE", "JOIN", "WAKE", "COLD", "WATCH")      # the number of a station = its place in the flow
if __name__ == "__main__":
    for n, (w, d) in SIZE.items(): W = World(); Dug.AIR = W.AIR; p = W.at(0, 0, w, d, 0); p.name = n; KIND[n](p); print(n, w, d, "blocks", len(W.G), "tris", tris(Dug(W.G).run()), "top", max(k[2] for k in W.G)+1)
