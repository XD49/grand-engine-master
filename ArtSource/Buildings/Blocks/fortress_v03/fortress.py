# ART-COMPOUND-1, fourth version: the fortress FROM A SEED, and carried by the rules of SYS-POSTS-1. The stations of ../compound_v03 on four level terraces over a 35 degree slope. Plain Python: python -B fortress.py <seed ...> tests it
# WHAT CARRIES IT: poured buttress walls run down the hill every 11 to 14 m, pierced by openings 5 wide. Machine beams lie from wall to wall (16 at most). A floor reaches 3 from a beam. Single posts stand only where the free length is 4 m or less.
# STEPS: from terrace to terrace, and from the gate to the snow, by flights whose every step is one block high. Nothing is cut out of the hill.
# +y is uphill. THE PLANT RUNS DOWNHILL: the charge goes up once, by a lift, to the melt house at the top; then the metal comes down a terrace at every step. The man goes up against it.
# THE SEED CHOOSES: which small houses hang where (three sorts), the order of the houses along every terrace, which way every stair runs, where every door is, the left or the right hand as a whole, the towers. FIXED: loading and waking at the foot, joining above them, casting and making above that, the melt house on top.
import os, sys, math; H0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H0+"/../compound_v03", H0+"/../kit_v02"]; sys.dont_write_bytecode = True
from collections import defaultdict; from compound import *; import posts as ps; Dug.Post = ps.Posted.Post
TAN = math.tan(math.radians(35)); X0, YF = 0, -4; BAND = 5
SORT = (dict(w=68, T=(["JOIN", "WATCH"], ["CAST", "MAKE"], ["MELT", "POWER"])), dict(w=79, T=(["JOIN", "POWER"], ["CAST", "MAKE"], ["MELT", "WATCH"])), dict(w=80, T=(["STORE", "JOIN"], ["CAST", "MAKE", "WATCH"], ["MELT", "POWER"])))
BOX = lambda n: SIZE[n][::-1] if n == "STORE" else SIZE[n]               # the store lies with its long side along the hill
def plan(seed, throw=0):                                                          # sets the terraces (first row, last row, floor) and the houses
    global R_, X1, XL, XR, TER, F3, F4, PUT, YB, ROW, MIR, SEED
    SEED = seed; R_ = random.Random(f"fortress {seed}"+(f" {throw//12}" if throw > 11 else "")); t = SORT[(seed-1) % 3]; X1 = X0+t["w"]-1; XL, XR = X0-1, X1+1; MIR = R_.random() < .5; ROW = [["LOAD", "WAKE"]]
    for a in t["T"]:
        a = a[:]; R_.random() < .5 and a.reverse(); ROW.append(a)
        if len(a) == 3 and R_.random() < .5: a.insert(0, a.pop()) if a[-1] == "WATCH" else a.append(a.pop(0))
    PUT = dict(LOAD=(0, 1, 4), WAKE=(0, X1-22, 0)); TER = [(-3, 20, 0)]
    for i in (1, 2, 3):
        y0 = TER[-1][1]+BAND+1; D = max(BOX(n)[1] for n in ROW[i]); y1 = y0+D-1; free = X1-X0-1-sum(BOX(n)[0] for n in ROW[i]); gaps = len(ROW[i])-1; g_ = 8 if gaps == 1 and free >= 8 else 6; e = free-g_*gaps; assert e >= 0, (ROW[i], free)
        cut = sorted(R_.randint(0, e) for _ in range(gaps+1)); x = X0+1+cut[0]//2                     # where the slack goes
        for j, n in enumerate(ROW[i]): w, d = BOX(n); PUT[n] = (i, x, y0+(R_.randint(0, min(2, D-d)))); x += w+g_+(cut[j+1]-cut[j] if j < gaps else 0)
        TER.append((y0, y1, 0))
    for i, (a, b, _) in enumerate(TER):                                 # each floor as low as the hill lets it: the stair behind it, its pits and its last row must clear the ground
        z = surf(0, b+4)+1 if i < 3 else surf(0, b)+1
        for n, (t_, x, y) in PUT.items():
            if t_ == i: U = World(); w, d = SIZE[n]; p = U.at(x, y, w, d, 1 if n == "STORE" else 0); p.name = n; KIND[n](p); z = max([z]+[surf(k[0], k[1])-k[2]+1 for k in U.AIR])
        TER[i] = (a, b, z if i else 0)
    F3, F4 = TER[2][2], TER[3][2]; YB = TER[3][1]+1
def out_(x, y): return (y-26)*TAN                                        # the hill as it is found, everywhere, also under the fortress
def lev(y):                                                              # the floor inside, by row. The band belongs to the terrace above it
    return next((z for a, b, z in reversed(TER) if y >= a-5 and a != -3), 0)      # band of 5: tall wall, stair 3 wide, wall
inside = lambda x, y: XL < x < XR and YF < y < YB
def surf(x, y): return math.floor(out_(x+.5, y+.5))
def base(x, y): return lev(y) if XL <= x <= XR and YF <= y <= YB else surf(x, y)
def fort(seed=1, throw=0, bare=False):
    global R_
    plan(seed, throw); R_ = random.Random(f"doors {seed} {throw}"); W = World(); G = W.G; W.P = dict(box=(XL, YF, XR, YB), seed="F", F=seed); W.name = {}; W.lev = {}; W.doors = []; W.sense = []; W.piers = set(); W.mast = []; W.gate = {}; W.route = {}; W.line = []; W.hot = []; W.bridge = 0; W.pit = set(); W.lid = set()
    for n, (t, x, y) in PUT.items():                                     # each station is built alone at height 0, then lifted to its terrace
        U = World(); p = U.at(x, y, *SIZE[n], 1 if n == "STORE" else 0); p.name = n; KIND[n](p); [GUEST[g][1](p) for g in GUEST if g not in PUT and GUEST[g][0] == n]; z = TER[t][2]; up = lambda k: (k[0], k[1], k[2]+z)
        for k, v in U.G.items(): G[up(k)] = v
        W.AIR |= {up(k) for k in U.AIR}; W.pit |= {up(k) for k in U.AIR}; W.lid |= {up(k) for k in getattr(U, "lid", ())}; W.lamps += [(a, b, c+z, e) for a, b, c, e in U.lamps]; W.props += [(m, a, b, c+z, e) for m, a, b, c, e in U.props]; W.tell[n] = {up(k) for k in U.tell[n]}; w, d = BOX(n); W.name[n] = (x, y, x+w-1, y+d-1); W.lev[n] = z
        if n == "MELT": W.room = up(U.room)
    B = lambda k, t="Block", a=0, over=True: (over or k not in G) and (G.__setitem__(k, (t, a)), W.AIR.discard(k))
    def hole(cells): [(G.pop(k, None), W.AIR.add(k) if k[2] < lev(k[1]) else None) for k in cells]
    def frame(n, h, u, k=1):                                             # a square door 3 m wide in a station's side. Its lintel is a machine beam, so the roof over the door still stands
        r, z = W.name[n], W.lev[n]; e = edge(r, h); f = lambda a: (e, a) if D2[h][0] else (a, e); [G.pop((*f(a), z+i), None) for a in ran(u-k, u+k) for i in range(2+k)]; [B((*f(a), z+2+k), "Beam", Y if D2[h][0] else X) for a in ran(u-k-1, u+k+1)]; [B((*f(a), z+i), "Cast") for a in (u-k-1, u+k+1) for i in range(2+k)]; return f(u)
    # ---- the bands: a tall wall across the whole hill, a slab to walk on over it, a covered stair inside
    for i in (1, 2, 3):
        y = TER[i][0]-5; lo, up_ = TER[i-1][2], TER[i][2]
        for x in ran(X0, X1):
            for z in range(lo, up_): B((x, y, z), "Cast" if x % 7 == 3 else "Block")
            if x % 7 == 3: [B((x, y-1, z), "Cast", 0, False) for z in range(lo+9 if i == 1 else up_-4, up_-1) if (x, y-1, z-1) in G or z >= up_-3]; (x, y-1, up_-4) not in G and B((x, y-1, up_-4), "CastSlope", (Z, Y), False)
            for q in ran(y+1, y+4): B((x, q, up_-1), "Block")
            B((x, y, up_), "Cast" if x % 7 == 3 else "Block"); x % 7 in (3, 4) and B((x, y, up_+1), "Half")
    def stair(i, frm, to, xd, s):                                              # from the back door of station frm up to the slab before terrace i, to the right or to the left
        lo, hi = TER[i-1][2], TER[i][2]; H = hi-lo; r = W.name[frm]; y = TER[i][0]-5; f = frame(frm, 1, xd); hole([(x, q, lo+k) for x in ran(xd-1, xd+1) for k in range(3) for q in ran(f[1]+1, y)]); A = set(); [B((x, y, lo+3), "Cast") for x in ran(xd-2, xd+2)]; [B((x, y, lo+k), "Cast") for x in (xd-2, xd+2) for k in range(3)]
        for x in ran(xd-1, xd+1): A |= {(x, q, lo+k) for q in ran(y+1, y+3) for k in range(3 if x != xd+s else 4)}
        for n in range(H): A |= {(xd+s*(2+n), q, k) for q in ran(y+1, y+3) for k in range(lo+n+1, min(lo+n+5, hi))}
        hole(A); [G.pop((xd+s*(2+n), q, hi-1), None) for n in range(H-4, H) for q in ran(y+1, y+3)]
        for k in {add(a, d) for a in A for d in D6}-A:
            if k[2] < hi and k not in G and k[1] != y: B(k, "Cast" if k[0] % 7 == 3 else "Block")
        [B((x, y, lo-1), "Block") for x in ran(xd-2, xd+2)]              # the sill of the doorway in the tall wall
        for n in range(H): [B((xd+s*(2+n), q, lo+n), "Stair", X if s > 0 else x_) for q in ran(y+1, y+3)]
        [B((xd+s*k, y+4, hi), "Half") for k in ran(H-3, H+1)]; B((xd+s*(H-4), y+4, hi), "Cast"); W.lamps += [(xd+.5+s*(2+n), y+2.5, lo+n+3.4, 30) for n in range(1, H, 6)]+[(xd+.5, y+2.5, lo+2.4, 30)]; W.route[frm, to] = [(xd+s*k, y+2) for k in ran(0, H+3)]; W.stairs.append((frm, xd, s, H)); return xd, xd+s*(H+3)
    W.stairs = []
    def link(a, h, b, u): W.doors.append((a, b, h, u))
    def up_to(i, A_, B_):                                                  # a stair and the front door it leads to, the door well away from the stair's end
        H = TER[i][2]-TER[i-1][2]; C = [(xd, s, x, a, b) for a in A_ for b in B_ for r, q in [(W.name[a], W.name[b])] for s in (1, -1) for xd in ran(r[0]+5, r[2]-5) if X0+2 <= xd+s*(H+3) <= X1-2 for x in ran(q[0]+4, q[2]-4) if s*(x-xd-s*(H+3)) >= 0]      # the door lies beyond the stair's end: he cannot pass back beside the open stairwell
        m = min(8, max(abs(x-xd-s*(H+3)) for xd, s, x, *_ in C)); C = [c for c in C if abs(c[2]-c[0]-c[1]*(H+3)) >= m]; pair = R_.choice(sorted({c[3:] for c in C})); xd, s, x, a, b = R_.choice([c for c in C if c[3:] == pair]); d, e = stair(i, a, b, xd, s); link(a, 1, b, (d, W.name[a][3])); link(b, 3, a, frame(b, 3, x))
    # the seed picks which house a stair leaves and which it enters
    up_to(1, ["LOAD"], ROW[1]); up_to(2, ROW[1], ["CAST", "MAKE"]); up_to(3, ["CAST", "MAKE"], [n for n in ROW[3] if n != "WATCH"]); wk = W.name["WAKE"][0]
    link("WAKE", 2, "LOAD", frame("WAKE", 2, 8)); frame("WAKE", 3, wk+11, 2)
    for q in ran(3, 13): [B((wk-4, q, z), "Cast" if q in (3, 8, 13) else "Block") for z in range(5)]; B((wk-4, q, 5), "Half")      # a wall between the waking house and the loading yard
    def way(a, ha, ua, b, ub, hot):                                      # a covered way with two corners, on one level, from a's right side to b's left side
        z = W.lev[a]; x0, x1 = W.name[a][2]+1, W.name[b][0]-1; m = (x0+x1)//2; g = 1 if ub > ua else -1; path = [(x, ua) for x in ran(x0, m)]+[(m, u) for u in range(ua+g, ub+g, g)]+[(x, ub) for x in ran(m+1, x1)]; C = {(x+i, y+j) for x, y in path for i in (-1, 0, 1) for j in (-1, 0, 1) if x0 <= x+i <= x1}; S_ = {(x+i, y+j) for x, y in C for i in (-1, 0, 1) for j in (-1, 0, 1) if x0 <= x+i <= x1}-C
        for c in C|S_: B((*c, z-1)); B((*c, z+3), "Half", 0, False)
        for c in S_: [B((*c, z+k), "Cast" if sum(c) % 5 == 0 else "Block", 0, False) for k in range(3)]
        for c in path[1:-1]: B((*c, z-1), "Grate", 0 if hot else "dark")
        W.lamps += [(m+.5, (ua+ub)/2+.5, z+2.5, 30)]; W.route[a, b] = path; link(a, 0, b, frame(a, 0, ua)); link(b, 2, a, frame(b, 2, ub))
    for row in ROW[1:]:                                                  # neighbours on a terrace are joined by a covered way with two corners. Where a door cannot be cut straight, another row is tried
        for a, b in zip(row, row[1:]):
            p, q = W.name[a], W.name[b]; C = [(u, v) for u in ran(p[1]+4, p[3]-4) for v in ran(q[1]+4, q[3]-4) ]; m = max(abs(u-v) for u, v in C); u, v = R_.choice([c for c in C if abs(c[0]-c[1]) >= min(m, 7) and abs(c[0]-c[1]) < 15]); way(a, 0, u, b, v, {a, b} == {"CAST", "MAKE"})
    # ---- the outer wall. It stands on the edge of the floors, 7 m over them
    W.E = {(x, y) for x in ran(XL, XR) for y in ran(YF, YB) if x in (XL, XR) or y in (YF, YB)}; W.top = {}
    bay = lambda x: min((x-XL)//12, (XR-XL)//12); up7 = [R_.choice((7, 9, 12)) for _ in range(12)]; gb = {bay(wk+11+a) for a in (-7, 0, 7)}; up7 = [9 if i in gb else h if h != (up7+[0])[i-1] or i == 0 else {7: 12, 9: 7, 12: 9}[h] for i, h in enumerate(up7)]      # the front's bays end at three heights, so its outline is broken
    for x, y in W.E:
        s_ = (y-YF)//6*6+YF; H = up7[bay(x)] if y == YF else max(lev(q) for q in range(s_, min(s_+6, YB+1)))+7; foot = lev(max(y-1, YF))-1; W.top[x, y] = H      # it hangs from the floor's edge; under it the posts stand open
        for z in range(foot, H): B((x, y, z), "Cast" if ((x if y in (YF, YB) else y) % 7 == 3) else "Block")
        B((x, y, H), "Half")
    def tower(x0, y0, w, d, top, sense=()):                             # a square mass over the wall's line, with its senses
        for x in ran(x0, x0+w-1):
            for y in ran(y0, y0+d-1): [B((x, y, z), "Cast" if x in (x0, x0+w-1) and y in (y0, y0+d-1) else "Block") for z in range(surf(x, y)-1, top)]; W.piers.add((x, y))
        for n, h, a, b in sense: W.sense.append((n, x0+a, y0+b, top, h))
    ta, tb = R_.sample((13, 17, 22, 27), 2); tower(XL-4, YF-3, 6, 5, ta, (("lamp", 3, 1, 1), ("ear", 3, 4, 3))); tower(XR-1, YF-3, 6, 5, tb, (("lamp", 3, 4, 1), ("eye", 3, 1, 3)))
    # main gate: before the waking house, 7 m wide, its house higher than the wall. rail gate: low in the left side wall. drain: high in the right one, he can only crouch through
    gx = wk+11
    for x in ran(gx-3, gx+3): [G.pop((x, YF, z), None) for z in range(16)]
    for q in (gx-6, gx+4): tower(q, YF-1, 3, 3, 21 if q < gx else 18, (("lamp", 3, 1, 0), ("eye" if q < gx else "ear", 3, 1, 2)))
    [B((x, YF+a, z), "Cast") for x in ran(gx-3, gx+3) for a in (0, 1) for z in (9, 10)]; [B((x, YF, z), "Block") for x in ran(gx-3, gx+3) for z in (11, 12, 13)]; [B((x, YF, 14), "Half") for x in ran(gx-3, gx+3)]; W.gate["main"] = ((gx, YF), 3); W.props += [("leaf", gx+.5+s_*3, YF+.5, 0, 90) for s_ in (-1, 1)]
    for y in ran(4, 8): [G.pop((XL, y, z), None) for z in range(7)]
    [B((XL+a, y, z), "Cast") for y in ran(3, 9) for a in (0, -1) for z in (7, 8)]; [B((XL+a, y, z), "Cast") for y in (3, 9) for a in (0, -1) for z in range(7)]; W.piers |= {(XL-1, y) for y in ran(3, 9)}; W.gate["rail"] = ((XL, 6), 2); W.sense += [("lamp", XL-1, y, 9, 2) for y in (3, 9)]
    dy = TER[1][1]-2; fz = lev(dy); [G.pop((XR, y, fz+z), None) for y in (dy, dy+1) for z in (0, 1)]; [B((XR, y, fz+1), "Half", Z) for y in (dy, dy+1)]; [B((XR, y, fz+z), "Cast") for y in (dy-1, dy+2) for z in range(3)]; [B((XR, y, fz+2), "Cast") for y in (dy, dy+1)]; W.gate["drain"] = ((XR, dy), 0)
    W.deck = set(); W.piles = []; plank = lambda x, y, z, t="Block", a=0: (B((x, y, z), t, a), W.deck.add((x, y)))
    def flight(cells, z, d, a):                                          # steps of one block, down from z till every row stands on the snow. Under each step lies a block that carries the next one
        n = 0; E = []
        while True:
            C = [(x+d[0]*n, y+d[1]*n) for x, y in cells]; C = [c for c in C if z-n >= surf(*c)]
            if not C: return E
            for c in C: plank(*c, z-n, "Stair", a); z-n-1 >= surf(*c) and B((*c, z-n-1), "Block", 0, False)
            E.append(C); n += 1
    def pile(cells):                                                     # post blocks under these cells, from the lowest block down into the rock
        for x, y in cells: W.piles.append((x, y))
    [plank(x, y, fz-1) for x in ran(XR+1, XR+3) for y in (dy-1, dy, dy+1)]; E = flight([(x, dy+2) for x in ran(XR+1, XR+3)], fz-1, (0, 1), y_); pile([(XR+2, dy-1), (XR+2, dy+1)]+[(XR+2, dy+2+n) for n in range(2, len(E), 3)])
    [plank(x, y, -1) for x in ran(gx-6, gx+6) for y in ran(-10, -5) if (x, y, -1) not in G]; E = flight([(gx-7, y) for y in ran(-10, -6)], -1, (-1, 0), X); pile([(x, y) for x in (gx-6, gx, gx+6) for y in (-9, -8, -7)]+[(gx-7-n, y) for n in range(3, len(E), 5) for y in (-9, -8, -7)]); W.foot = E[-1][0]; W.steps = len(E)
    [plank(x, y, -1) for x in ran(-76, XL-1) for y in ran(4, 8)]; pile([(x, y) for x in range(-4, -77, -5) for y in (5, 6, 7)])      # the rail comes level along the hill on a trestle of the same posts
    k = 0
    for h, x, ys in ((2, XL, (22, 48, 74, YB-6)), (0, XR, (18, 48, 74, YB-6))):       # a watch post every 26 m of wall
        for y in ys: tower(x-(2 if h == 2 else 0), y-1, 3, 3, max(W.top[x, q] for q in ran(y-1, y+1))+3, ((("lamp", "eye", "lamp", "ear")[k % 4], h, 1, 1),)); k += 1
    fr = R_.sample(ran(6, wk-8), 40 if wk-13 >= 40 else wk-13); fr = [fr[0], next(q for q in fr if 9 < abs(q-fr[0]) < 22)]
    for x in fr: tower(x, YF-1, 3, 3, R_.choice((14, 16, 19)), (("eye" if x == fr[0] else "lamp", 3, 1, 0),))
    # ---- the plant's own ways: the lift for the charge, the pipe to the furnace, the hot metal down to the casting hall
    y = TER[1][0]-5; [B((x, y-1, z), "Cast") for x in (17, 23) for z in range(7) if (x, y-1, z) not in G]; left = W.name["MELT"][0] > X0+X1-W.name["MELT"][2]; s_ = 1 if left else -1; cx = X0+5 if left else X1-5; cy = TER[3][0]+19
    for x in ran(cx-3, cx+3):
        for q in ran(cy-3, cy+3):
            r = max(abs(x-cx), abs(q-cy)); [B((x, q, F4+z), "Cast" if r == 3 and abs(x-cx) == abs(q-cy) else "Block") for z in range(18 if r == 3 else 0)]; B((x, q, F4+18), "Cast" if r < 3 else "CastSlope", 0 if r < 3 else (z_, X if x == cx-3 else x_ if x == cx+3 else Y if q == cy-3 else y_))
    for q in (cy-2, cy+1): B((cx+3*s_, q, F4+14), "Slot", X if left else x_)
    ex = W.name["MELT"][0]+10 if left else W.name["MELT"][2]-10; P_ = [(x, cy, F4+14) for x in range(cx+4*s_, ex+s_, s_)]; [B(k, "Pipe") for k in P_]; W.bridge = len(P_)
    out = W.name["MELT"][0]-3 if left else W.name["MELT"][2]+3
    for x in [*range(cx+8*s_, out-3*s_, 6*s_), out]:
        z = F4+13
        while (x, cy, z) not in G and z >= F4: B((x, cy, z), "Cast"); z -= 1
    rx, ry = W.name["CAST"][0]+18, TER[3][0]-5
    for x in ran(rx-1, rx+1):                                               # the runner's fall: a cast throat down the tall wall into the roof of the casting hall, its mouths alight
        for z in range(F3+3, F4+3): B((x, ry-1, z), "Cast", 0, False)
        [B((x, ry, z), "Cast") for z in range(F3+3, F4+3)]
    [B((rx, ry-1, z), "Slot", y_) for z in range(F3+9, F4, 4)]; B((rx, ry-1, F4+2), "Basin", "hot"); W.lamps += [(rx+.5, ry-2, z, 60) for z in (F3+11, F3+20)]
    RR = random.Random(SEED+9); sy = TER[3][0]+9
    for q in ran(sy-22, sy+12):                                               # slag, tipped over the right wall: a tongue down the hill
        for x in ran(XR+1, XR+11):
            e = (1-abs(q-sy)/14)*(1-(x-XR)/13)+RR.uniform(-.13, .1); 0 < e and (x, q) not in W.piers and [B((x, q, surf(x, q)+z), "Rubble", 0, False) for z in range(3 if e > .5 else 2 if e > .22 else 1)]
    C = [(x, y) for y in range(YB-3, TER[3][0]+3, -1) for x in ran(X0+3, X1-3) if not any((x+a, y+b, F4) in G for a in ran(-2, 2) for b in (-1, 0, 1))]; mast(W, *C[0], F4); a = W.mast[-1][0]
    for q in (next(q for q in range(YB+v, YB+v+9) if surf(a, q+1) == surf(a, q)) for v in (36, 76)): mast(W, a, q, surf(a, q)-1)
    # ---- the floors and what carries them
    W.yard = {(x, y) for x in ran(X0, X1) for y in ran(YF+1, YB-1) if (x, y, lev(y)-1) not in G and (x, y, lev(y)-1) not in W.AIR}; [B((x, y, lev(y)-1)) for x, y in W.yard]
    for k in sorted(W.pit): [B(add(k, d), "Block", 0, False) for d in D6 if d != Z and add(k, d) not in W.AIR]      # a pit under a floor is a closed box that hangs from it
    W.surf = surf; W.base = base; W.inside = {(x, y) for x in ran(X0, X1) for y in ran(YF+1, YB-1)}; W.earth = lambda k: k not in G and k not in W.AIR and k[2] < surf(k[0], k[1]); W.AIR -= set(G); W.fell = 0
    if bare: return W
    carry(W)
    while True:                                                          # what hangs out more than 3 cells falls
        F = held(W); o = [k for k in G if F.get(k, 99) > 3]; W.fell += len(o); W.o = getattr(W, "o", [])+o
        if not o: break
        for k in o: del G[k]
    return mirror(W) if MIR else W
def lows(G):
    low = {}
    for x, y, z in G:
        if low.get((x, y), 999) > z: low[x, y] = z
    return low
def carry(W):                                                            # buttress walls, beams, short posts
    G = W.G; n = max(5, round((XR-XL)/12.5)); W.fin = [round(XL+(XR-1-XL)*i/n) for i in range(n+1)]; cols = {f+i: f for f in W.fin for i in (0, 1)}; W.ledge = {}; low = lows(G)
    for c in sorted(set(W.piles)): [G.setdefault((*c, z), ("Post", 0)) for z in range(surf(*c)-1, low.get(c, -999))]                # under the stairs and the rail: three posts side by side, tied like a wall
    for c in sorted(set(W.piles)):                                       # never one alone: a second one beside it
        z = low.get(c, -999)
        if z-surf(*c) > 3 and not any(G.get((c[0]+a, c[1]+b, z-1), (0,))[0] == "Post" for a, b in D2):
            for a, b in D2:
                q = (c[0]+a, c[1]+b); t = low.get(q, z)
                if t > surf(*q)+1 and abs(t-z) < 3: [G.setdefault((*q, k), ("Post", 0)) for k in range(surf(*q)-1, t)]; break
    W.pier = Counter(); W.post = Counter(); W.beams = 0; opening = lambda y: (y-YF) % 9 > 3
    def fin(x, y, top, whole=False):
        for z in range(surf(x, y)-1, top):
            if (x, y, z) not in G and (x, y, z) not in W.AIR and (whole or not opening(y) or z >= top-3 or z < surf(x, y)+1): G[x, y, z] = ("Cast" if (y-YF) % 9 in (0, 3) else "Block", 0)
    for x in cols:
        for y in ran(YF, YB):
            if (x, y) in low and low[x, y] > surf(x, y)+1: fin(x, y, low[x, y])
    fx = sorted(cols)
    def beam(x, y):                                                      # under the lowest block of this column, from one buttress to the next
        z = low.get((x, y), 999)-1
        if z < surf(x, y) or z > 900 or (x, y, z) in G: return False
        run = [x]
        for s in (-1, 1):
            q = x+s
            while (q, y, z) not in G and q not in cols and XL <= q <= XR: run.append(q); q += s
            if q in cols and (q, y, z) not in G:                         # an opening, or the buttress ends lower here
                if (q, y) not in low or low[q, y] <= z: return False
                fin(q, y, low[q, y], True)
            elif q in cols and opening(y): fin(q, y, z, True)
            if (q, y, z) not in G: return False
        if len(run) > SPAN or any((q, y, z) in W.AIR or z < surf(q, y) for q in run): return False
        for q in run: G[q, y, z] = ("Beam", X); low[q, y] = min(low.get((q, y), 999), z)
        W.beams += 1; return True
    def post(c, most):
        z = low.get(c, 999); h = z-surf(*c)
        if not 0 < h <= most or (*c, z-1) in G: return False
        [G.setdefault((*c, q), ("Post", 0)) for q in range(surf(*c)-1, z)]; low[c] = surf(*c)-1; W.post[h] += 1; return True
    for y in ran(YF, YB):
        if opening(y) or (y-YF) % 9 not in (0, 3): continue
        for x in ran(XL, XR):
            if x in cols or (x, y) not in low: continue
            h = low[x, y]-surf(x, y)
            if h > 4: beam(x, y)
            elif 0 < h and x % 4 == 0: post((x, y), 4)
    shut = set(); l0 = lows(G); hope = flood(G, [k for k in G if l0[k[:2]] == k[2] or k[2] == lev(k[1])-1 and k[:2] in W.inside or W.earth((k[0], k[1], k[2]-1))])      # what hangs too far out even over a solid floor (a roof whose wall was cut for a door) is left to fall
    for turn_ in range(80):                                              # where a wall or a roof would still fall, one more beam or post goes under it
        F = held(W); o = [k for k in G if F.get(k, 99) > 3 and hope.get(k, 99) <= 3]; par = {}; bad = {e[:2] for r, a, b in spans(G) for e in (a, b) if F.get(e) != 0}
        if not o and not bad: break
        held(W, par, True); C_ = Counter({c: 40 for c in bad})
        for k in o:
            while k in par: k = par[k]
            C_[k[:2]] += 1
        new = []
        for c, _ in C_.most_common():
            if any(abs(c[1]-q[1]) < 2 and abs(c[0]-q[0]) < 9 for q in new) or c not in low: continue
            if c in cols and opening(c[1]) and c not in shut:            # over an opening of a buttress: the opening is closed at this row
                fin(*c, low[c], True); shut.add(c); new.append(c); continue
            if post(c, 4) or beam(*c): new.append(c); continue
            z = low[c]
            if z > surf(*c) and (*c, z-1) not in G:                      # neither goes: a pier of the wall's own blocks, two thick
                for d in ((0, 0), (0, 1)):
                    q = (c[0]+d[0], c[1]+d[1])
                    if low.get(q, -999) > surf(*q): [G.setdefault((*q, k), ("Block", 0)) for k in range(surf(*q)-1, low[q]) if (*q, k) not in W.AIR]; low[q] = surf(*q)-1
                W.pier[c] += 1; new.append(c)
        if not new: break
    W.turns = turn_; W.stuck = [(c, low.get(c), surf(*c), G.get((*c, low.get(c, 0)-1))) for c, _ in C_.most_common(12)] if o or bad else []
    for f in W.fin:                                                      # THE FRONT: every buttress comes out of the wall in steps, further out the lower it goes. Each step ends in a slope that holds snow
        for x in (f, f+1):
            for p in range(1, 7):
                y = YF-p; top = 3-4*p if p > 1 else 2
                if (x, y) in low and any((x, y, z) in G for z in range(-40, 20)): continue
                if top <= surf(x, y): break
                for z in range(surf(x, y)-1, top): G.setdefault((x, y, z), ("Cast" if x == f and p % 2 else "Block", 0))
                (x, y, top) not in G and G.__setitem__((x, y, top), ("Slope", (z_, Y))); W.ledge[x, y, top] = 1
    for x in ran(XL+2, XR-2):                                            # a ledge under the wall's foot, and alight slits in some of its bays
        if (x, YF-1, -1) not in G and (x, YF, -1) in G and x not in cols: G[x, YF-1, -1] = ("Slope", (z_, Y)); W.ledge[x, YF-1, -1] = 1
    slits = R_.sample(range(len(W.fin)-1), 3)
    for i in slits:
        for x in ran(W.fin[i]+4, W.fin[i+1]-3):
            for z in (3, 5):
                if G.get((x, YF, z), (0,))[0] == "Block" and (x, YF-1, z) not in G: G[x, YF, z] = ("Slot", y_)
        W.lamps.append(((W.fin[i]+W.fin[i+1])/2+1, YF-1.3, 3.2, 150))
def held(W, par=None, solid=False):                                      # the kit's rule, with the hill as the ground
    G = W.G; return flood(G, [k for k in G if any(W.earth(add(k, d)) for d in D6 if d != Z) or solid and k[2] == lev(k[1])-1 and k[:2] in W.inside], par)
def mirror(W):                                                           # the whole fortress left for right
    m = X0+X1; c = lambda k: (m-k[0], *k[1:]); at = lambda a: tuple(at(v) for v in a) if isinstance(a, tuple) and a and isinstance(a[0], tuple) else (-a[0], *a[1:]) if isinstance(a, tuple) and len(a) == 3 else a; h = {0: 2, 2: 0}
    G2 = {c(k): (t, at(a)) for k, (t, a) in W.G.items()}; W.G.clear(); W.G.update(G2); A = {c(k) for k in W.AIR}; W.AIR.clear(); W.AIR.update(A)
    for n in ("pit", "lid", "E", "piers", "deck", "yard", "inside"): setattr(W, n, {c(k) for k in getattr(W, n)})
    W.tell = {n: {c(k) for k in v} for n, v in W.tell.items()}; W.lamps = [(m+1-x, *q) for x, *q in W.lamps]; W.props = [(n, m+1-x, y, z, 180-a) for n, x, y, z, a in W.props]; W.name = {n: (m-r[2], r[1], m-r[0], r[3]) for n, r in W.name.items()}
    W.sense = [(n, m-x, y, z, h.get(d, d)) for n, x, y, z, d in W.sense]; W.mast = [c(k) for k in W.mast]; W.gate = {n: (c(k), h.get(d, d)) for n, (k, d) in W.gate.items()}; W.route = {n: [c(k) for k in r] for n, r in W.route.items()}; W.top = {c(k): v for k, v in W.top.items()}; W.piles = [c(k) for k in W.piles]
    W.doors = [(a, b, h.get(d, d), c(u)) for a, b, d, u in W.doors]; W.room = c(W.room); W.foot = c(W.foot); W.ledge = {c(k): 1 for k in W.ledge}; W.fin = sorted(m-f-1 for f in W.fin); return W
def low_(G): return {k[:2] for k in G if k[2] > surf(*k[:2])}
def stand(W, x, y, z):
    G = W.G; o = G.get((x, y, z-1))
    if any((x, y, z+i) in G or W.earth((x, y, z+i)) for i in (0, 1, 2)): return False
    return W.earth((x, y, z-1)) if o is None else o[0] in ("Block", "Cast", "Stair", "Grate") or o == ("Basin", "cold")
def walk(W, starts):
    D = {s: 0 for s in starts if stand(W, *s)}; Q = deque(D)
    while Q:
        x, y, z = k = Q.popleft()
        for dx, dy in D2:
            for dz in (0, 1, -1):
                q = (x+dx, y+dy, z+dz)
                if q in D or not (XL-80 < q[0] < XR+40 and YF-50 < q[1] < YB+21) or not stand(W, *q): continue
                out = W.earth((x, y, z-1)) and W.earth((q[0], q[1], q[2]-1))
                if dz and not out and "Stair" not in (W.G.get((x, y, z-1), (0,))[0], W.G.get((*q[:2], q[2]-1), (0,))[0]): continue
                D[q] = D[k]+1; Q.append(q)
    return D
def sees(W, a, b):
    d = [b[i]-a[i] for i in range(3)]; n = int(max(map(abs, d))*5)+1; end = tuple(math.floor(v) for v in b)
    for i in range(1, n):
        p = [a[j]+d[j]*i/n for j in range(3)]; k = tuple(math.floor(v) for v in p); o = W.G.get(k)
        if k == end: return True
        if o and (o[0] in CUBE or o[0] == "Beam" or o[0] == "Half" and p[2]-k[2] < .5) or o is None and W.earth(k): return False
    return True
def test(seed=1, throw=0):
    W = fort(seed, throw); G = W.G; bad = []; hill = [(x, y, surf(x, y)) for x in ran(XL-20, XR+20) for y in ran(YF-12, YB+16) if not (XL <= x <= XR and YF <= y <= YB)]; D = walk(W, hill); depth = {}
    for n, r in W.name.items(): c = [v for k, v in D.items() if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3] and k[2] == W.lev[n]]; depth[n] = min(c) if c else 9999
    if max(depth.values()) == 9999: bad.append(("SHUT", [n for n in depth if depth[n] == 9999]))
    if sorted((n for n in depth if n != "WATCH"), key=depth.get)[-1] not in ("MELT", "POWER"): bad.append(("HEART NOT DEEPEST",))
    if W.room not in D: bad.append(("BOSS ROOM SHUT",))
    F = held(W); any(F.get(k, 99) > 3 for k in G) and bad.append(("HANGS OUT",)); low = [c for c in W.E if any((*c, z) not in G for z in range(lev(c[1])-1, W.top[c])) and not any(abs(c[0]-g[0])+abs(c[1]-g[1]) < 6 for g, _ in W.gate.values())]; low and bad.append(("HOLE IN THE WALL", low[:4]))
    ups = [c for c in W.E if any(c not in W.piers and W.top[c]+.5-max(out_(c[0]+.5+a*1.5, c[1]+.5+b*1.5), 0) < 5 for a, b in D2 if (c[0]+a, c[1]+b) not in W.inside and (c[0]+a, c[1]+b) not in W.E)]; ups and bad.append(("WALL TOO LOW", len(ups), ups[:4]))
    cut = [k for k in set(G)|W.AIR if k[2] < surf(*k[:2])-(1 if k in G and G[k][0] in ("Post", "Block", "Cast") else 0)]; cut and bad.append(("CUT INTO THE HILL", len(cut), sorted(cut)[:5]))      # a foot may stand one cell deep, nothing else
    W.long = Counter()                                                  # single posts: how long is each one free
    P = {k for k in G if G[k][0] == "Post"}; col = defaultdict(list); [col[k[:2]].append(k[2]) for k in P]
    for c, Z_ in col.items():
        if not any((c[0]+a, c[1]+b) in col for a, b in D2): W.long[max(Z_)-surf(*c)+1] += 1
    max(W.long, default=0) > 4 and bad.append(("LONG LONE POST", max(W.long)))
    f, share = sights(W); return W, bad+f, depth, share
def sights(W):                                                           # no door shows the next house's door or its work
    G = W.G; bad = []
    share = {}
    for a, b, h, (x, y) in W.doors:
        z = W.lev[a]; dx, dy = D2[h]; E = [(x+.5+o*dy, y+.5+o*dx, z+e) for o in (-1, 0, 1) for e in (1.65, 2.3)]+[(x+.5+dx*.9, y+.5+dy*.9, z+1.65)]; R = random.Random(5); T = R.sample(sorted(W.tell[b]), min(60, len(W.tell[b]))); any(sees(W, e, tuple(v+.5 for v in t)) for e in E for t in T) and bad.append(("SEES THE WORK", a, b))
        o = [q for q in W.doors if q[0] == b and q[1] == a]
        if o and any(sees(W, e, (o[0][3][0]+.5, o[0][3][1]+.5, W.lev[b]+i+.5)) for e in E for i in (0, 1, 2)): bad.append(("SEES THE DOOR", a, b))
        r = W.name[b]; skin = [k for k in G if r[0]-2 <= k[0] <= r[2]+2 and r[1]-2 <= k[1] <= r[3]+2 and k[2] >= W.lev[b] and any(add(k, d) not in G for d in D4)]; skin = R.sample(skin, 260); share[a, b] = sum(any(sees(W, e, tuple(v+.5+.45*q for v, q in zip(k, d))) for e in E for d in D4 if add(k, d) not in G) for k in skin)/260
    return bad, share
def make(seed):                                                          # the first throw of the seed that passes: the houses stay and the doors and stairs are thrown again; after 12 throws the houses are thrown again too
    best = None
    for t in range(40):
        W = fort(seed, t, True)
        if sights(W)[0]: continue
        q = test(seed, t); q[0].throws = t
        if best is None or len(q[1]) < len(best[1]): best = q
        if not q[1] or t > 8: break
    if best is None: raise SystemExit(f"seed {seed}: no throw passes")
    return best
if __name__ == "__main__":
    for sd in map(int, sys.argv[1:] or (1,)):
        W, bad, depth, share = make(sd); Dug.AIR = W.AIR; Dug.EARTH = W.earth; print("SEED", sd, "throws", W.throws, "rows", ROW, "mirrored" if MIR else "", "terraces", TER, "wide", XR-XL+1, "long", YB-YF+1, "stairs", W.stairs); print("  buttresses", len(W.fin), "beams", W.beams, "single posts by free length", sorted(W.long.items()), "piers", len(W.pier), "turns", W.turns, "gate steps", W.steps, "fell", W.fell, Counter((k[2], W.o and '') for k in W.o).most_common(5)); print("  blocks", len(W.G), Counter(v[0] for v in W.G.values()).most_common(), "tris", tris(Dug(W.G).run()), "senses", len(W.sense), "\n  FAULTS", bad, "\n  depth", depth, "\n  share", {f"{a}>{b}": round(v, 2) for (a, b), v in share.items()}, flush=True)
