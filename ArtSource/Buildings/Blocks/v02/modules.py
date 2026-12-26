# ART-BLOCKS-1, part 2: the looks, built from the blocks of blocks.py only. Plain Python.
# A daughter = modules on a pitch of 10 cells (or 8). Each has an inside of 9 x 9 cells (or 7 x 7); neighbours share the one wall between them.
# THE RULES OF EVERY MODULE: its work stands in the middle 5 x 5. The ring of cells round it is free and he can walk it. The door is the middle 3 cells of a side, 3 high, square: 3 m clear over its whole width.
# Hot metal may cross the ring only under a grate, in the middle cell of a door. The smoke crosses above the walls, on the middle line, at level 7.
import os, sys; sys.path.insert(1, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'v01'))
from blocks import *
FLUE = 7
def pitch(p): global PITCH, H, R3; PITCH, H = p, p//2; R3 = range(1-H, H)      # 10: a walk of 2 m round the machines (the Lead's pick, 26 Dec). 8: a walk of 1 m, as in v01
ROOF = ("POUR", "PRESS", "COOL"); OPEN = ("MELT", "STACK", "STORE", "DOCK", "GATE", "YARD")
def rot(p, r):                                                           # quarter turns, about the module's middle
    for _ in range(r % 4): p = (-p[1], p[0], p[2])
    return p
class Build:
    def __init__(s): s.G = {}; s.props = []; s.lamps = []; s.name = {}
    def at(s, cx, cy, r=0):
        def turn(a): return tuple(turn(v) for v in a) if isinstance(a, tuple) and a and isinstance(a[0], tuple) else rot(a, r) if isinstance(a, tuple) else a
        def put(x, y, z, t, a=0, over=True):
            q = rot((x, y, z), r); k = (q[0]+cx, q[1]+cy, z)
            if over or k not in s.G: s.G[k] = (t, turn(a))
        def fill(xs, ys, zs, t, a=0, over=True): [put(x, y, z, t, a, over) for x in xs for y in ys for z in zs]
        def cut(xs, ys, zs):
            for x in xs:
                for y in ys:
                    for z in zs: q = rot((x, y, z), r); s.G.pop((q[0]+cx, q[1]+cy, z), None)
        w = lambda x, y, z: (lambda q: (q[0]+cx+.5, q[1]+cy+.5, z))(rot((x, y, 0), r))
        put.fill, put.cut, put.w = fill, cut, w; put.prop = lambda n, x, y, z, a=0: s.props.append((n, *w(x, y, z), a+90*r)); put.lamp = lambda x, y, z, e: s.lamps.append((*w(x, y, z), e)); return put
def ran(a, b): return range(a, b+1)
R2 = ran(-2, 2); pitch(10)
# ---------------------------------------------------------------- the nine modules. Each is drawn in its middle 5 x 5; +x is the side the hot metal takes (MELT: out, POUR: in from -x)
def MELT(p, **k):                                                        # the heart: a mass of cast steel, three mouths to feed it, the tap to +x, the pool at the top
    p.fill(R2, R2, ran(1, 3), "Cast"); p.fill((-2,), ran(-1, 1), (1, 2), "Slot", x_); [p.fill(ran(-1, 1), (y,), (1, 2), "Slot", d) for y, d in ((-2, y_), (2, Y))]; p.fill((2,), ran(-1, 1), (2,), "Slot", X);
    for sx in (-1, 1):
        for sy in (-1, 1): [p(2*sx, 2*sy, z, "CastSlope", ((-sx, 0, 0), (0, -sy, 0))) for z in (2, 3)]; p(2*sx, 2*sy, 4, "CastSlope", ((-sx, 0, 0), (0, -sy, 0), z_)); p(sx, sy, 6, "CastSlope", ((-sx, 0, 0), (0, -sy, 0)))
    p.fill(ran(-1, 1), ran(-1, 1), (4, 5), "Cast"); [p.fill((2*s_,), ran(-1, 1), (4,), "CastSlope", (z_, (-s_, 0, 0))) for s_ in (-1, 1)]; [p.fill(ran(-1, 1), (2*s_,), (4,), "CastSlope", (z_, (0, -s_, 0))) for s_ in (-1, 1)]
    [p(x, y, 6, "Cast") for x, y in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))]; p.fill((2,), (0,), (0,), "Channel"); p.cut((2,), (0,), (1,)); p.fill(ran(3, H-1), (0,), (0,), "Grate"); p(1, 0, 1, "Slot", X)
    [p.lamp(x, y, 2.0, 40) for x, y in ((-3.2, 0), (0, -3.2), (0, 3.2), (3.4, 0))]
def STACK(p, top=12, **k):                                               # solid. A foot 5 x 5 with its corners cut, a shaft 3 x 3 on it. top = the level it ends at: 12 to 30, the foot grows with it
    f = 3 if top < 20 else top//2-3; E = ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)); p.fill(R2, ran(-1, 1), ran(1, f), "Block"); p.fill(ran(-1, 1), (-2, 2), ran(1, f), "Block")
    for z in [2]+([f-1] if f > 6 else []): [p.fill(ran(-1, 1), (2*s_,), (z,), "Slot", (0, s_, 0)) for s_ in (-1, 1)]; [p.fill((2*s_,), ran(-1, 1), (z,), "Slot", (s_, 0, 0)) for s_ in (-1, 1)]
    for sx in (-1, 1):
        for sy in (-1, 1): c = ((-sx, 0, 0), (0, -sy, 0)); p.fill((2*sx,), (2*sy,), ran(1, f), "Slope", c); p(2*sx, 2*sy, f+1, "Slope", (*c, z_)); p.fill((sx,), (sy,), ran(f+2, top-3), "Slope", c); p.fill((sx,), (sy,), (top-2, top-1), "CastSlope", c)
    [p.fill((2*s_,), ran(-1, 1), (f+1,), "Slope", (z_, (-s_, 0, 0))) for s_ in (-1, 1)]; [p.fill(ran(-1, 1), (2*s_,), (f+1,), "Slope", (z_, (0, -s_, 0))) for s_ in (-1, 1)]; p.fill(ran(-1, 1), ran(-1, 1), (f+1,), "Block")
    for x, y in E: p.fill((x,), (y,), ran(f+2, top-3), "Block"); p.fill((x,), (y,), (top-2, top-1), "Cast")
    p(0, 0, top-1, "Basin", "hot"); [p.lamp(x, y, 2.4, 26) for x, y in ((3.2, 0), (-3.2, 0), (0, 3.2), (0, -3.2))]
def POUR(p, **k):                                                        # the runner comes in from -x and fills four moulds, each two cells long
    p.fill(ran(1-H, -3), (0,), (0,), "Grate"); p.fill(R2, (0,), (0,), "Channel"); [p(x, y, 0, "Basin", "hot") for x in (-1, 1) for y in (-2, -1, 1, 2)]; p.fill((-2, 2), (-2, 2), ran(1, 3), "Cast"); [p.lamp(x, y, 2.2, 95) for x, y in ((-1, 0), (1, 0))]
def PRESS(p, **k):                                                       # it joins: two cast frames, a bed, a head that stands up through the roof
    p.fill((-2, 2), ran(-1, 1), ran(1, 6), "Cast"); p.fill(ran(-1, 1), ran(-1, 1), (1,), "Cast"); p.fill(ran(-1, 1), (0,), (1,), "Basin", "hot"); p.fill(ran(-1, 1), ran(-1, 1), (3, 4, 5), "Cast"); p.fill(ran(-1, 1), ran(-1, 1), (6,), "Block")
    p.fill((0,), (-1, 1), (3, 4, 5), "Cast"); [p.fill(R2, (y,), (6,), "CastSlope", (z_, (0, -y, 0))) for y in (-1, 1)]; p.lamp(0, -2.6, 2.3, 60); p.lamp(0, 2.6, 2.3, 60); [p.prop("blank", x, y, 1, 0) for x, y in ((-1.4, 2.3), (1.4, -2.3))]
def COOL(p, **k):                                                        # beds of cold moulds, pipes over them and down into the floor
    [p.fill(R2, (y,), (0,), "Basin", "cold") for y in (-2, 0, 2)]; [p.fill(R2, (y,), (3,), "Pipe", 0) for y in (-1, 1)]; [p.fill((x,), (y,), (1, 2), "Pipe") for x in (-2, 2) for y in (-1, 1)]; [p(x, y, 1, "Pipe", (z_,)) for x in (-2, 2) for y in (-1, 1)]; p.fill((0,), (-1, 1), ran(1, 3), "Cast"); p.lamp(0, 0, 2.0, 34)
def STORE(p, **k):                                                       # cast shelves, the blanks stacked crosswise
    for sx in (-1, 1):
        for sy in (-1, 1): p.fill((sx, 2*sx), (sy, 2*sy), (1,), "Half"); [p.prop("blank", 1.5*sx+(0 if l % 2 else a), 1.5*sy+(a if l % 2 else 0), 1.5+.28*l, 0 if l % 2 else 90) for l in range((3, 5, 4, 2)[(sx+1)+(sy+1)//2]) for a in (-.5, 0, .5)]
def YARD(p, **k): p.fill(R2, R2, (1,), "Rubble"); p.fill(ran(-1, 1), ran(-1, 1), (2,), "Rubble"); p.prop("slag", 0, 0, 1.3)
def GATE(p, **k): p.fill((0,), R3, (0,), "Grate", "dark"); [p.fill((s_*2,), (y,), ran(1, 2), "Cast") for s_ in (-1, 1) for y in (-2, 1)]
def DOCK(p, **k): p.prop("blank", -1.6, -1.2, 1, 20); p.prop("blank", -1.5, -.6, 1, -12); p.prop("blank", 1.5, .9, 1, 80); p.fill((-2, 2), (1, 2), (1,), "Half")
KIND = dict(MELT=MELT, STACK=STACK, POUR=POUR, PRESS=PRESS, COOL=COOL, STORE=STORE, YARD=YARD, GATE=GATE, DOCK=DOCK)
# ---------------------------------------------------------------- the walls between and round them
def wall(p, kind, way=True, hot=False, h=3):                             # drawn for the side toward -y of the module it is turned to: cells x -3..3 at y -4. The four corners are drawn by corner()
    if kind == "hall":                                                   # the outside wall of a hall: two wide mouths, a rib between, a sloping edge on top, a flared foot
        p.fill(R3, (-H,), ran(1, 3), "Block"); [p.fill(q, (-H,), (2,), "Slot", y_) for q in (ran(2-H, -1), ran(1, H-2))]; p.fill((0,), (-H,), ran(1, 3), "Cast"); p.fill(R3, (-H,), (4,), "Slope", (z_, Y)); p.fill(ran(-H, H), (-H-1,), (0,), "Slope", (z_, Y)); p.lamp(0, -H-1.2, 2.4, 14)
    if kind == "yard": p.fill(R3, (-H,), (1, 2), "Block"); p.fill(R3, (-H,), (3,), "Slope", (z_, Y)); p.fill(ran(-H, H), (-H-1,), (0,), "Slope", (z_, Y))
    if kind == "in":                                                     # between two modules: a door in the middle. h 3: one of them has a roof; h 2: both are open
        p.fill(R3, (-H,), ran(1, h), "Block"); p.cut(ran(-1, 1), (-H,), ran(1, 3)); [p.fill((s_*2,), (-H,), ran(1, 3), "Cast") for s_ in (-1, 1)]
        if h == 3: p.fill(R3, (-H,), (4,), "Block")
        if hot: p(0, -H, 0, "Grate")
    if kind == "gate":                                                   # the way in and out: two towers, a heavy head, stairs up to the floor
        p.fill(R3, (-H,), ran(1, 6), "Block"); p.fill(R3, (-H-1,), ran(0, 6), "Block"); p.cut(ran(-1, 1), (-H-1, -H), ran(1, 4)); p.cut(ran(-1, 1), (-H-1,), (0,)); [p.fill((s_*2,), (-H-1, -H), ran(1, 5), "Cast") for s_ in (-1, 1)]; [p.fill((s_,), (-H-1, -H), (4,), "CastSlope", (Z, (s_, 0, 0))) for s_ in (-1, 1)]
        p.fill(ran(-1, 1), (-H-1,), (5,), "Slot", y_); p.fill(R3, (-H-1,), (7,), "Slope", (z_, Y)); p.fill(R3, (-H,), (7,), "Slope", (z_, y_)); p.fill(ran(-1, 1), (-H-1,), (0,), "Stair", Y); [p(s_, -H-2, 0, "Slope", (z_, Y)) for s_ in R3 if abs(s_) > 1]; [p(s_, -H-1, 0, "Slope", (z_, Y)) for s_ in (-H, H)]; p.lamp(0, -H-2.2, 5.0, 40)
    if kind == "dock":                                                   # the platform's edge, one level over the rails; two posts and an arm over the track
        p.fill(R3, (-H,), (0,), "Cast"); p.fill((1-H, H-1), (-H,), ran(1, 5), "Cast"); p.fill(R3, (-H,), (6,), "Cast"); [p.fill((s_*2,), (-H,), (5,), "CastSlope", (Z, (s_, 0, 0))) for s_ in (-1, 1)]; p.fill((0,), (-H-1, -H-2, -H-3), (6,), "Cast"); p(0, -H-1, 5, "CastSlope", (Z, Y)); p(0, -H-3, 5, "Pipe", (Z,)); p.prop("hook", 0, -H-3, 5); p.prop("rail", 0, -H-3, 0)
        p.fill((-H, H), (-H-1,), (0,), "Slope", (z_, Y))
def daughter(place, tap, gates, docks, top=12):                          # place {(i, j): module}; tap = (from, to); gates, docks {(i, j): side}. Sides are quarter turns: 0 = -y, 1 = +x, 2 = +y, 3 = -x
    b = Build(); G = b.G; SIDE = [(0, -1), (1, 0), (0, 1), (-1, 0)]; hot = (tap[1][0]-tap[0][0], tap[1][1]-tap[0][1]); stack = next(k for k, v in place.items() if v == "STACK"); melt = tap[0]
    for (i, j), n in place.items(): b.at(i*PITCH, j*PITCH).fill(ran(-H, H), ran(-H, H), (0,), "Block")       # the floor: one solid level
    for (i, j), n in place.items():
        r = [(1, 0), (0, 1), (-1, 0), (0, -1)].index(hot) if n in ("MELT", "POUR") else gates.get((i, j), 0) if n == "GATE" else docks.get((i, j), 0) if n == "DOCK" else 0
        p = b.at(i*PITCH, j*PITCH, r); KIND[n](p, top=top); b.name[(i, j)] = n
        if n in ROOF:                                                    # the roof, half a block thick, open over the press
            p.fill(R3, R3, (4,), "Half", 0, False); n == "POUR" and p.cut((0,), (0,), (4,))   # over the middle of the runner one cell stays open: no wall or pier is near enough to hold it, and the heat goes out there
    for (i, j), n in place.items():
        for sd, (dx, dy) in enumerate(SIDE):
            o = place.get((i+dx, j+dy)); p = b.at(i*PITCH, j*PITCH, sd)
            if o is None: wall(p, "gate" if gates.get((i, j)) == sd else "dock" if docks.get((i, j)) == sd else "hall" if n in ROOF else "yard")
            elif sd in (1, 2): wall(p, "in", hot={(i, j), (i+dx, j+dy)} == set(tap), h=3 if n in ROOF or o in ROOF else 2)
    for i, j in {(2*i+a, 2*j+c) for i, j in place for a in (-1, 1) for c in (-1, 1)}:                 # the corners: a cast pier; its foot flared where the ground is outside
        x, y = i*H, j*H; near = {(sx, sy): place.get(((i+sx)//2, (j+sy)//2)) for sx in (-1, 1) for sy in (-1, 1)}; hall = any(v in ROOF for v in near.values()); p = b.at(x, y); p.fill((0,), (0,), ran(0, 4 if hall else 3), "Cast")
        for (sx, sy), v in near.items():
            if v is None:
                a, c = near[(-sx, sy)], near[(sx, -sy)]; q = (x+sx, y+sy, 0)
                if a is None and c is None: G[q] = ("Slope", ((-sx, 0, 0), (0, -sy, 0), z_))
    d = (stack[0]-melt[0], stack[1]-melt[1]); m = (melt[0]*PITCH, melt[1]*PITCH)                              # the smoke: from the heart's top over the wall into the stack
    for n in range(0, PITCH-1): G[(m[0]+d[0]*n, m[1]+d[1]*n, FLUE)] = ("Pipe", ((d[0], d[1], 0),) if n == PITCH-2 else (z_,) if n == 0 else 0)
    return b
def A(top=12, p=10): pitch(p); return daughter({(0, 0): "DOCK", (1, 0): "YARD", (2, 0): "GATE", (0, 1): "MELT", (1, 1): "POUR", (2, 1): "PRESS", (0, 2): "STACK", (1, 2): "COOL", (2, 2): "STORE"}, ((0, 1), (1, 1)), {(2, 0): 0}, {(0, 0): 0}, top)
def B(top=12, p=10): pitch(p); return daughter({(0, 1): "DOCK", (1, 1): "MELT", (1, 2): "STACK", (2, 2): "STORE", (2, 1): "POUR", (3, 1): "COOL", (1, 0): "YARD", (2, 0): "PRESS", (3, 0): "GATE"}, ((1, 1), (2, 1)), {(3, 0): 0}, {(0, 1): 3}, top)
def machine_wall():                                                      # a run of the outside wall with its corner piers, and the stack behind it
    pitch(8); b = Build(); [b.at(i*8, 0).fill(ran(-4, 4), ran(-4, 4), (0,), "Block") for i in (0, 1)]; [wall(b.at(i*8, 0), "hall") for i in (0, 1)]; wall(b.at(8, 0, 1), "hall"); wall(b.at(0, 0, 3), "yard")
    [b.at(i*8, 0).fill(R3, ran(-3, 4), (4,), "Half", 0, False) for i in (0, 1)]; b.at(4, 0).fill((0,), ran(-3, 4), (4,), "Half", 0, False)
    for x in (-4, 4, 12): b.at(x, -4).fill((0,), (0,), ran(0, 4), "Cast")
    [b.at(i*8, 0).fill(ran(-4, 4), (4,), ran(1, 3), "Block", 0, False) for i in (0, 1)]; b.G[(13, -5, 0)] = ("Slope", (x_, Y, z_)); b.at(0, 8).fill(ran(-4, 4), ran(-3, 4), (0,), "Block"); STACK(b.at(0, 8), top=16); return b
def rebel_post():                                                        # a dug-in post, 7 x 5 cells. The floor is one level under the snow, a stair goes down to the door. Walls 3 levels, the roof 2 m over the snow. The front looks to -y
    b = Build(); p = b.at(0, 0); W, D = 6, 4
    for z in ran(-1, 1):
        for x in ran(0, W):
            for y in ran(0, D):
                if x in (0, W) or y in (0, D): p(x, y, z, "Sheet" if z < 1 else "Cloth")
    p.fill((2, 3, 4, 5), (0,), (0,), "Slit"); p(0, 0, 0, "Sheet", "band"); p(2, 0, 0, "Sheet", "band"); p.fill((3,), (2,), ran(-1, 1), "Sheet")
    p.fill(ran(1, W-1), ran(1, D-1), (-1,), "Panel", 0, False); p.cut((1,), (0,), ran(-1, 1)); p(1, 0, -1, "Panel"); p(1, -1, -1, "Stair", y_); p.fill((0, 2), (-1,), (-1,), "Sheet")
    p.fill(ran(0, W), ran(0, D), (2,), "Panel")
    p.fill(ran(-2, -1), ran(0, D+2), (0,), "Rubble"); p.fill(ran(W+1, W+2), ran(0, D+2), (0,), "Rubble"); p.fill(ran(-2, W+2), ran(D+1, D+2), (0,), "Rubble"); p.fill((-1,), ran(1, D+1), (1,), "Rubble"); p.fill((W+1,), ran(1, D+1), (1,), "Rubble"); p.fill(ran(-1, W+1), (D+1,), (1,), "Rubble")
    p.fill((-2, -1), (-2,), (0,), "Bags"); p(-1, -1, 0, "Bags"); p.fill((W, W+1), (-2,), (0,), "Bags"); p(W+1, -1, 0, "Bags"); return b
