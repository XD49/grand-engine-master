# ART-COMPOUND-1, fifth version: the HAND-MADE VARIANTS. Three of the loading yard, three of the melt house, three of the joining hall. Variant A of each is the one in stations.py.
# Every variant keeps the joints of its station (joints.py says and tests them): so the rule may put any of them in the same place. python -B variants.py prints blocks and triangles.
import random; from stations import *; import stations as st_
# ---- what makes a station that station, in every variant.  LOAD: a rail in front, a platform 1 m over it, something that hangs over the wagons.  MELT: the biggest mass, corners cut, the furnace free in the middle, one stack.  JOIN: teeth on the roof, half-made machines on benches in rows
def dock(p, stairs=(4, 17, 30)):                                         # what every loading yard has: the rail's bed, the back wall, the platform, its stairs
    w, d = p.w, p.d; p.fill(range(w), range(d), (-1,), "Block"); p.cut(range(w), range(5), (-1,)); p.fill(range(w), (d-1,), range(6), "Block"); [p.fill((x,), (d-1,), range(9), "Cast") for x in ran(0, w-1, 6)]
    p.fill(range(w), ran(5, 11), (0,), "Block"); p.fill(range(w), (5,), (0,), "Cast"); [p.fill(ran(x, x+2), (12,), (0,), "Stair", y_) for x in stairs]; tell(p, *vol(ran(0, w-1), ran(5, 8), range(3)))
def LOAD_B(p):                                                           # THE BRIDGE CRANE: three portals stand over rail and platform, a crane travels on them. No canopy: only a lean-to at the back wall
    w, d = p.w, p.d; dock(p); T = 11
    for x in (6, 18, 30):
        for y in (0, 6): p.fill((x,), (y,), range(0 if y == 0 else 1, T+1), "Cast")
        p.fill((x,), ran(1, 5), (T,), "Cast"); p(x, 1, T-1, "CastSlope", (Z, y_)); p(x, 5, T-1, "CastSlope", (Z, Y)); p.fill((x,), (7,), range(1, 5), "Cast"); p(x, 7, 5, "CastSlope", (z_, y_)); p.fill((x-1, x+1), (6,), (1, 2), "Cast")
    for a in (7, 19): [p.fill(ran(a, a+10), (y,), (T,), "Beam", X) for y in (0, 6)]
    x = 11; p.fill((x, x+3), range(7), (T+1,), "Cast"); p.fill((x+1, x+2), (0, 6), (T+1,), "Cast"); p.fill(ran(x+1, x+2), (1, 2, 3), (T+1,), "Block"); p.prop("hook", x+2, 3.0, T+1); p.fill((24, 25), range(7), (T+1,), "Cast")      # the crane itself and a second, bare one
    p.fill(range(w), (d-1,), (6,), "Block"); p.fill(range(w), ran(d-4, d-2), (6,), "Half", 0, False); p.fill(range(w), (d-1,), (7,), "Slope", (z_, Y), False)
    [p.fill(ran(x, x+2), ran(9, 10), (1,), "Block") for x in (13, 26)]; p.fill((14,), (9, 10), (2,), "Half"); [p.prop("blank", x, y, 1, a) for x, y, a in ((3, 9.0, 80), (22.5, 9.4, 12), (33, 8.0, 95))]; [p.lamp(x, 8.4, 4.4, 60) for x in (6.5, 18.5, 30.5)]
def LOAD_C(p):                                                           # THE HOPPERS: two fat bins stand on the platform, a chute from each hangs over the wagons. A low roof between them
    w, d = p.w, p.d; dock(p)
    for x in (0, 6, 18, 30, 36): p.fill((x,), (8,), range(1, 5), "Cast"); p.fill((x,), (d-1,), range(6), "Cast")
    for x in (12, 24): octa(p, x, 9, 2, range(1, 13), "Block", 1); octa(p, x, 9, 2, (4, 9), "Cast", 1); p.fill(ran(x-1, x+1), ran(8, 10), (13,), "Cast")
    roof(p, 5)
    for x in (12, 24):
        p.cut(ran(x-1, x+1), ran(3, 6), (5,)); p.fill(ran(x-1, x+1), (5, 6), (7,), "Cast"); p.fill(ran(x-1, x+1), (6,), (8,), "CastSlope", (z_, Y)); p.fill(ran(x-1, x+1), (4,), (6,), "Cast"); p.fill(ran(x-1, x+1), (5,), (6,), "Cast"); p.fill(ran(x-1, x+1), (4,), (7,), "CastSlope", (z_, Y)); p.fill(ran(x-1, x+1), (6,), (6,), "CastSlope", (Z, Y)); p.fill((x,), (4,), (5,), "Slot", z_)      # the chute, its mouth 5 m over the rail
        p.fill((x-1, x+1), (6,), range(1, 6), "Cast")
    p.fill((17, 18, 19), (9,), (1,), "Rubble"); [p.prop("blank", x, y, 1, a) for x, y, a in ((20.4, 9.2, 80), (28, 9.6, 5))]; [p.lamp(x, 6.6, 3.8, 60) for x in (6.5, 18.5, 30.5)]
def melt(p, wall, furnace=16):                                           # the parts every melt house has, taken from MELT itself: draw it, take away what stands over the ground except the furnace and the stack, and keep the boss's room, its stair and its lid as they are
    st_.MELT(p); c = 17; k0 = {p.cell(x, y, 0)[:2]: (x-c, y-c) for x in range(35) for y in range(35)}; G = p.W.G
    keep = lambda x, y, z: z < 0 or max(abs(x), abs(y)) <= 5 and abs(x)+abs(y) <= 7 or z == 0 and (y == -8 or y == -12) and -3 <= x <= 6
    for k in [k for k in G if k[:2] in k0 and not keep(*k0[k[:2]], k[2])]: del G[k]
    return c
def ring(p, r, cc, zs, m="Block", c=17):
    for x in ran(-r, r):
        for y in ran(-r, r):
            e = abs(x)+abs(y)-(2*r-cc)
            if e == 0: p.fill((c+x,), (c+y,), zs, "Slope" if m == "Block" else "CastSlope", ((-1 if x > 0 else 1, 0, 0), (0, -1 if y > 0 else 1, 0)))
            elif e < 0 and (e == -1 or max(abs(x), abs(y)) == r): p.fill((c+x,), (c+y,), zs, m)
def clip(p, zs, c=17):                                                   # nothing outside the cut corners
    for x in range(35):
        for y in range(35):
            if abs(x-c)+abs(y-c) > 24: [p.W.G.pop(p.cell(x, y, z), None) for z in zs if p.W.G.get(p.cell(x, y, z), ("",))[0] in ("Half", "Block")]
def MELT_B(p):                                                           # THE STEPPED ONE: a low skirt all round, out of it a square drum of 17 m, the stack out of that. Inside a dark low way round a high hall
    c = melt(p, 7); ring(p, 17, 9, range(7)); legs = [(s*a, t*13) for s in (-1, 1) for t in (-1, 1) for a in (3, 10)]; legs += [(b, a) for a, b in legs]
    for x, y in legs: p.fill((c+x,), (c+y,), range(16), "Cast")
    ring(p, 13, 3, (7, 8, 9, 10, 11, 12, 13, 14, 15)); [p.fill((c+x,), (c+y,), range(17), "Cast") for x, y in legs]
    roof(p, 7, t="Block"); [p.W.G.pop(p.cell(c+x, c+y, 7), None) for x in ran(-12, 12) for y in ran(-12, 12) if abs(x)+abs(y) < 22 and max(abs(x), abs(y)) > 5]; clip(p, (7,)); 
    roof(p, 16, t="Block"); [p.W.G.pop(p.cell(c+x, c+y, 16), None) for x in ran(-17, 17) for y in ran(-17, 17) if max(abs(x), abs(y)) > 13 or abs(x)+abs(y) > 23]
    for a in (-6, 0, 6):
        for q, b in ((-13, y_), (13, Y)): p.fill((c+a,), (c+q,), (11, 12), "Slot", b)
        for q, b in ((-13, x_), (13, X)): p.fill((c+q,), (c+a,), (11, 12), "Slot", b)
    for s_ in (-1, 1): [p.fill((c+s_*q,), (c+2,), (9,), "Pipe") for q in ran(6, 12)]; p.fill((c+s_*9,), (c+2,), range(9), "Pipe")
    for a in (-6, 6): p.fill((c+a,), (0, 34), range(9), "Cast"); p.fill((0, 34), (c+a,), range(9), "Cast")
    [p.lamp(c+.5+a, c+.5+b, 9.5, 90) for a, b in ((8, 8), (-8, -8))]
def MELT_C(p):                                                           # THE FINNED ONE: a low wall, open to the sky, and four great fins that lean on the stack from all sides
    c = melt(p, 8); ring(p, 17, 9, range(8)); roof(p, 8, t="Block"); clip(p, (8,)); [p.W.G.pop(p.cell(c+x, c+y, 8), None) for x in ran(-9, 9) for y in ran(-9, 9) if max(abs(x), abs(y)) > 5 or abs(x)+abs(y) > 7]
    for h in range(4):
        dx, dy = D2[h]; hh = (dx, dy, 0); at = lambda l, u: (c+dx*l+dy*u, c+dy*l+dx*u)
        for u in (-1, 0, 1):
            f = lambda l, z, t, a=0, over=True: p(*at(l, u), z, t, a, over)
            [f(13, z, "Cast") for z in range(12)]; [f(l, 11, "Beam", tuple(map(abs, hh))) for l in ran(2 if h == 3 else 3, 12)]      # they reach into the furnace to where it stands on its foot in the boss's room
            for l in ran(3, 13):                                         # the fin: 12 m at its foot, 28 m at the stack, two steps up for each step in
                top = 12+(13-l)*2 if l > 4 else 29; lo = 12 if l > 5 else 16      # l = 3 closes the gap to the thin stack
                [f(l, z, "Cast" if u == 0 or z >= top-2 else "Block", 0, False) for z in range(lo, top)]; l > 4 and f(l, top, "CastSlope", (z_, neg(hh)), False)
        [p.fill((c+dx*17+dy*a,), (c+dy*17+dx*a,), range(10), "Cast") for a in (-6, 6)]
    [p.lamp(c+.5+a, c+.5+b, 9.0, 90) for a, b in ((8, 8), (-8, 8), (8, -8), (-8, -8))]
def teeth(p, xs, z, ok):                                                 # the saw: every fifth metre a tooth, one steep side, one sloping
    for x in xs:
        c = [y for y in range(p.d) if ok(y) and all(p.W.G.get(p.cell(q, y, z)) for q in ran(x, min(x+2, p.w-1)))]; p.fill((x,), c, (z+1, z+2), "Block"); p.fill((x+1,), c, (z+1,), "Block"); p.fill((x+1,), c, (z+2,), "Slope", (z_, x_)); p.fill((x+2,), c, (z+1,), "Slope", (z_, x_))
def JOIN_B(p):                                                           # 35 x 21, THE DOUBLE ONE: shorter and wider, two benches side by side, a clear aisle between them, the teeth over both
    w, d = p.w, p.d; shell(p, 5, rib=5, top="")
    for y in (5, 13):
        p.fill(ran(5, w-6), ran(y, y+2), (0,), "Cast"); p.cut(ran(16, 18), ran(y, y+2), (0,))
        for x in ran(5, w-5, 5): p.fill((x,), ran(y, y+2) if x != 15 else (y+1,), range(5), "Cast"); p.fill((x,), (y-1, y+3), (4,), "Cast"); p(x, y-1, 3, "CastSlope", (Z, Y)); p(x, y+3, 3, "CastSlope", (Z, y_))
        for x in (7, 12, 22, 27): p(x, y+1, 1, "Half"); p.prop("blank", x+.5, y+1.5, 1.5, 90)
    roof(p, 5, t="Block"); teeth(p, range(0, w-1, 5), 5, lambda y: True)
    for x in range(1, w-3, 5): [p.fill(ran(x, x+3), (q,), (3,), "Slot", a) for q, a in ((0, y_), (d-1, Y))]
    tell(p, *vol(ran(5, w-6), [5, 6, 7, 13, 14, 15], range(3))); [p.lamp(x, 10.5, 2.8, 60) for x in (6, 17.5, 29)]; [p.lamp(x, y, 2.6, 35) for x in (12, 24) for y in (2.4, 18.6)]
def JOIN_C(p):                                                           # 45 x 15, THE SPINE: islands instead of one bench, he can cross between them. A hoist line stands out through the roof from end to end, whole machines hang from it
    w, d = p.w, p.d; shell(p, 5, rib=5, top=""); P_ = ran(5, w-6, 11); T = 10
    for x in P_: p.fill((x,), (6, 8), range(T+1), "Cast"); p.fill((x,), (7,), (T, T-1, 4), "Cast"); p.fill((x,), (5, 9), (4,), "Cast"); p(x, 5, 3, "CastSlope", (Z, Y)); p(x, 9, 3, "CastSlope", (Z, y_)); p.fill((x,), (6, 7, 8), (T+1,), "CastSlope" if 0 else "Half")
    for a, b in zip(P_, P_[1:]): p.fill(ran(a+1, b-1), (6,), (T,), "Beam", X); p.fill(ran(a+1, b-1), (8,), (T,), "Beam", X)
    for x in (10, 21, 32): p.fill(ran(x-1, x+1), (6, 7, 8), (0,), "Cast"); p(x, 7, 1, "Half"); p.prop("blank", x+.5, 7.5, 1.5, 90); p.fill((x, x+1), (6, 7, 8), (T+1,), "Cast"); p.prop("hook", x+1, 7.5, T)
    for x in (10, 21, 32): p.fill((x,), (4, 10), range(5), "Cast")
    roof(p, 5, t="Block"); p.cut([x for x in ran(4, w-5) if x not in P_], (6, 7, 8), (5,)); teeth(p, range(0, w-1, 5), 5, lambda y: not 5 <= y <= 9)
    for x in range(1, w-4, 5): [p.fill(ran(x, x+3), (q,), (3,), "Slot", a) for q, a in ((0, y_), (d-1, Y))]
    tell(p, *vol(ran(5, w-6), ran(6, 8), range(3))); [p.lamp(x, y, 2.6, 45) for x in (7.5, 21.5, 36) for y in (2.8, 12.2)]
VAR = {n: [f] for n, f in KIND.items()}; VAR["LOAD"] += [LOAD_B, LOAD_C]; VAR["MELT"] += [MELT_B, MELT_C]; VAR["JOIN"] += [JOIN_B, JOIN_C]; import variants2 as v2; [VAR[n].extend(f) for n, f in v2.NEW.items()]
WHAT = dict(LOAD=("canopy", "bridge crane", "hoppers"), MELT=("round", "stepped", "finned"), JOIN=("one long bench", "double", "spine"), **v2.WHAT2)
size = lambda n, v=0: (35, 21) if (n, v) == ("JOIN", 1) else SIZE[n]
def pick(seed): R = random.Random(f"variant {seed}"); Q = random.Random(f"variant2 {seed}"); return {n: q if n in ("LOAD", "MELT", "JOIN") else Q.randrange(len(VAR[n])) for n, q in [(n, R.randrange(3 if n in ("LOAD", "MELT", "JOIN") else 1)) for n in VAR]}      # the seed picks one of each
SPOT = {("LOAD", 0): ((8, 21), 9), ("LOAD", 1): ((8, 21), 9), ("LOAD", 2): ((1, 32), 7)}
def guest(g, p, v):                                                      # the work of a station that is left out, set where this variant has room for it
    if g == "BREAK":
        X_, y = SPOT["LOAD", v]
        for x in X_: [p.fill(ran(x, x+3), (y+i,), (1, 2) if i != 1 else (1,), "Block" if i != 1 else "Rubble") for i in range(3)]; p.fill((x, x+3), (y+1,), (1, 2), "Cast")
    elif g == "STORE" and v:
        x0, ys = (25, (13, 14, 15)) if v == 1 else (34, (6, 7, 8)); 
        if v == 1: p.fill(ran(26, 28), ys, (1,), "Half", 0, False); p.fill(ran(26, 29), (14,), (2, 3), "Half", 0, False); [p.prop("blank", x+.5, 14.5, 2.5, 90) for x in (26, 28)]
        else: p.fill((35, 37), ys, range(1), "Cast"); p.fill((36,), ys, (0,), "Half"); [p.prop("blank", 36.5, y+.5, .5+.28*n, 90*(n % 2)) for y in (6, 8) for n in range(2)]
    else: GUEST[g][1](p)
if __name__ == "__main__":
    for n in VAR:
        for v, f in enumerate(VAR[n]):
            W = World(); Dug.AIR = W.AIR; p = W.at(0, 0, *size(n, v), 0); p.name = n; f(p); F = reach(W.G, W.AIR); o = [k for k in W.G if F.get(k, 99) > 3]; print(n, "ABC"[v], WHAT[n][v], size(n, v), "blocks", len(W.G), "tris", tris(Dug(W.G).run()), "top", max(k[2] for k in W.G)+1, "hangs", len(o), sorted(o)[:6], [W.G[k][0] for k in sorted(o)[:6]])
