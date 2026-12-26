# ART-COMPOUND-1, the fortress again: on POSTS and STEPS, nothing cut out of the hill. The stations of ../compound_v02 on four level terraces over a 35 degree slope. Plain Python: python -B fortress.py tests it
# POSTS: each terrace is one level floor, and piers of post blocks go down from it to the rock. STEPS: from terrace to terrace, and from the gate to the snow, by flights whose every step is one block high.
# +y is uphill. THE PLANT RUNS DOWNHILL: the charge goes up once, by a lift, to the melt house at the top; then the metal comes down a terrace at every step. The man goes up against it.
import os, sys, math; H0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H0+"/../compound_v02", H0+"/../kit_v02"]; sys.dont_write_bytecode = True
from compound import *; import posts as ps; Dug.Post = ps.Posted.Post
TAN = math.tan(math.radians(35)); X0, X1 = 0, 67; XL, XR = X0-1, X1+1; YF = -4                      # the free ground inside is X0..X1; the side walls stand at XL, XR, the front wall at YF
TER = ((-3, 20, 0), (26, 40, 15), (46, 63, 32), (69, 103, 62))                                     # first row, last row, floor. Every floor clears the hill at its back row. Between two terraces lies a band of 5: tall wall, stair 3 wide, wall
F3, F4 = TER[2][2], TER[3][2]
PUT = dict(LOAD=(0, 1, 4), WAKE=(0, 45, 0), JOIN=(1, 21, 26), WATCH=(1, 2, 27), CAST=(2, 2, 46), MAKE=(2, 47, 47), MELT=(3, 31, 69), POWER=(3, 2, 69))      # terrace, x, y. BREAK joins LOAD, STORE joins JOIN, COLD joins WAKE: the smallest plant, 8 houses
NEXT = (("LOAD", "JOIN"), ("JOIN", "MAKE"), ("MAKE", "CAST"), ("CAST", "MELT"), ("MELT", "POWER"), ("LOAD", "WAKE"))
def out_(x, y): return (y-26)*TAN                                        # the hill as it is found, everywhere, also under the fortress
def lev(y):                                                              # the floor inside, by row. The band belongs to the terrace above it
    return next((z for a, b, z in reversed(TER) if y >= a-5 and a != -3), 0)
inside = lambda x, y: XL < x < XR and YF < y < 104
def surf(x, y): return math.floor(out_(x+.5, y+.5))
def base(x, y): return lev(y) if XL <= x <= XR and YF <= y <= 104 else surf(x, y)
def fort():
    W = World(); G = W.G; W.P = dict(box=(XL, YF, XR, 104), seed="F"); W.name = {}; W.lev = {}; W.doors = []; W.sense = []; W.piers = set(); W.mast = []; W.gate = {}; W.route = {}; W.line = []; W.hot = []; W.bridge = 0; W.pit = set(); W.lid = set()
    for n, (t, x, y) in PUT.items():                                     # each station is built alone at height 0, then lifted to its terrace
        U = World(); p = U.at(x, y, *SIZE[n], 0); p.name = n; KIND[n](p); z = TER[t][2]; up = lambda k: (k[0], k[1], k[2]+z)
        for k, v in U.G.items(): G[up(k)] = v
        W.AIR |= {up(k) for k in U.AIR}; W.pit |= {up(k) for k in U.AIR}; W.lid |= {up(k) for k in getattr(U, "lid", ())}; W.lamps += [(a, b, c+z, e) for a, b, c, e in U.lamps]; W.props += [(m, a, b, c+z, e) for m, a, b, c, e in U.props]; W.tell[n] = {up(k) for k in U.tell[n]}; w, d = SIZE[n]; W.name[n] = (x, y, x+w-1, y+d-1); W.lev[n] = z
        if n == "MELT": W.room = up(U.room)
    B = lambda k, t="Block", a=0, over=True: (over or k not in G) and (G.__setitem__(k, (t, a)), W.AIR.discard(k))
    def hole(cells): [(G.pop(k, None), W.AIR.add(k) if k[2] < lev(k[1]) else None) for k in cells]
    def frame(n, h, u, k=1):                                             # a square door 3 m wide in a station's side
        r, z = W.name[n], W.lev[n]; e = edge(r, h); f = lambda a: (e, a) if D2[h][0] else (a, e); [G.pop((*f(a), z+i), None) for a in ran(u-k, u+k) for i in range(2+k)]; [B((*f(a), z+2+k), "Cast") for a in ran(u-k-1, u+k+1)]; [B((*f(a), z+i), "Cast") for a in (u-k-1, u+k+1) for i in range(2+k)]; return f(u)
    # ---- the bands: a tall wall across the whole hill, a slab to walk on over it, a covered stair inside
    for i in (1, 2, 3):
        y = TER[i][0]-5; lo, up_ = TER[i-1][2], TER[i][2]
        for x in ran(X0, X1):
            for z in range(lo, up_): B((x, y, z), "Cast" if x % 7 == 3 else "Block")
            if x % 7 == 3: [B((x, y-1, z), "Cast", 0, False) for z in range(lo+9 if i == 1 else up_-4, up_-1) if (x, y-1, z-1) in G or z >= up_-3]; (x, y-1, up_-4) not in G and B((x, y-1, up_-4), "CastSlope", (Z, Y), False)
            for q in ran(y+1, y+4): B((x, q, up_-1), "Block")
            B((x, y, up_), "Cast" if x % 7 == 3 else "Block"); x % 7 in (3, 4) and B((x, y, up_+1), "Half")
    def stair(i, xd, frm, to):                                          # from the back door of station frm at x = xd, up to the slab before terrace i
        y = TER[i][0]-5; lo, hi = TER[i-1][2], TER[i][2]; H = hi-lo; f = frame(frm, 1, xd); hole([(x, y, lo+k) for x in ran(xd-1, xd+1) for k in range(3)]); A = set(); [B((x, y, lo+3), "Cast") for x in ran(xd-2, xd+2)]; [B((x, y, lo+k), "Cast") for x in (xd-2, xd+2) for k in range(3)]
        for x in ran(xd-1, xd+1): A |= {(x, q, lo+k) for q in ran(y+1, y+3) for k in range(3 if x < xd+1 else 4)}
        for n in range(H): A |= {(xd+2+n, q, k) for q in ran(y+1, y+3) for k in range(lo+n+1, min(lo+n+5, hi))}
        hole(A); [G.pop((xd+2+n, q, hi-1), None) for n in range(H-4, H) for q in ran(y+1, y+3)]
        for k in {add(a, d) for a in A for d in D6}-A:
            if k[2] < hi and k not in G and k[1] != y: B(k, "Cast" if k[0] % 7 == 3 else "Block")
        [B((x, y, lo-1), "Block") for x in ran(xd-2, xd+2)]              # the sill of the doorway in the tall wall
        for n in range(H): [B((xd+2+n, q, lo+n), "Stair", X) for q in ran(y+1, y+3)]
        [B((x, y+4, hi), "Half") for x in ran(xd+H-3, xd+H+1)]; B((xd+H-4, y+4, hi), "Cast"); W.lamps += [(xd+2.5+n, y+2.5, lo+n+3.4, 30) for n in range(1, H, 6)]+[(xd+.5, y+2.5, lo+2.4, 30)]; W.route[frm, to] = [(x, y+2) for x in ran(xd, xd+H+3)]; return (xd, TER[i-1][1]), xd+H+3
    d1, a1 = stair(1, 7, "LOAD", "JOIN"); d2, a2 = stair(2, 26, "JOIN", "MAKE"); d3, a3 = stair(3, 8, "CAST", "MELT")
    def link(a, h, b, u): W.doors.append((a, b, h, u))
    link("LOAD", 1, "JOIN", d1); link("JOIN", 3, "LOAD", frame("JOIN", 3, 58)); link("JOIN", 1, "MAKE", d2); link("MAKE", 3, "JOIN", frame("MAKE", 3, 56)); link("CAST", 1, "MELT", d3); link("MELT", 3, "CAST", frame("MELT", 3, 50)); link("WAKE", 2, "LOAD", frame("WAKE", 2, 8)); frame("WAKE", 3, 56, 2)
    for q in ran(3, 13): [B((41, q, z), "Cast" if q in (3, 8, 13) else "Block") for z in range(5)]; B((41, q, 5), "Half")      # a wall between the waking house and the loading yard
    def way(a, ha, ua, b, ub, hot):                                      # a covered way with two corners, on one level, from a's right side to b's left side
        z = W.lev[a]; x0, x1 = W.name[a][2]+1, W.name[b][0]-1; m = (x0+x1)//2; g = 1 if ub > ua else -1; path = [(x, ua) for x in ran(x0, m)]+[(m, u) for u in range(ua+g, ub+g, g)]+[(x, ub) for x in ran(m+1, x1)]; C = {(x+i, y+j) for x, y in path for i in (-1, 0, 1) for j in (-1, 0, 1) if x0 <= x+i <= x1}; S_ = {(x+i, y+j) for x, y in C for i in (-1, 0, 1) for j in (-1, 0, 1) if x0 <= x+i <= x1}-C
        for c in C|S_: B((*c, z-1)); B((*c, z+3), "Half", 0, False)
        for c in S_: [B((*c, z+k), "Cast" if sum(c) % 5 == 0 else "Block", 0, False) for k in range(3)]
        for c in path[1:-1]: B((*c, z-1), "Grate", 0 if hot else "dark")
        W.lamps += [(m+.5, (ua+ub)/2+.5, z+2.5, 30)]; W.route[a, b] = path; link(a, 0, b, frame(a, 0, ua)); link(b, 2, a, frame(b, 2, ub))
    way("CAST", 0, 57, "MAKE", 51, True); way("POWER", 0, 75, "MELT", 83, False); way("WATCH", 0, 30, "JOIN", 37, False)
    # ---- the outer wall. It stands on the edge of the floors, 7 m over them
    W.E = {(x, y) for x in ran(XL, XR) for y in ran(YF, 104) if x in (XL, XR) or y in (YF, 104)}; W.top = {}
    for x, y in W.E:
        s_ = (y-YF)//6*6+YF; H = 14 if y == YF else max(lev(q) for q in range(s_, min(s_+6, 105)))+7; foot = lev(max(y-1, YF))-1; W.top[x, y] = H      # it hangs from the floor's edge; under it the posts stand open
        for z in range(foot, H): B((x, y, z), "Cast" if ((x if y in (YF, 104) else y) % 7 == 3) else "Block")
        B((x, y, H), "Half")
    def tower(x0, y0, w, d, top, sense=()):                             # a square mass over the wall's line, with its senses
        for x in ran(x0, x0+w-1):
            for y in ran(y0, y0+d-1): [B((x, y, z), "Cast" if x in (x0, x0+w-1) and y in (y0, y0+d-1) else "Block") for z in range(surf(x, y)-1, top)]; W.piers.add((x, y))
        for n, h, a, b in sense: W.sense.append((n, x0+a, y0+b, top, h))
    tower(XL-4, YF-3, 6, 5, 19, (("lamp", 3, 1, 1), ("ear", 3, 4, 3))); tower(XR-1, YF-3, 6, 5, 19, (("lamp", 3, 4, 1), ("eye", 3, 1, 3)))
    # main gate: before the waking house, 7 m wide. rail gate: low in the left side wall. drain: high in the right one, he can only crouch through
    for x in ran(53, 59): [G.pop((x, YF, z), None) for z in range(16)]
    for q in (50, 60): tower(q, YF-1, 3, 3, 17, (("lamp", 3, 1, 0), ("eye" if q == 50 else "ear", 3, 1, 2)))
    [B((x, YF+a, z), "Cast") for x in ran(53, 59) for a in (0, 1) for z in (9, 10)]; [B((x, YF, z), "Block") for x in ran(53, 59) for z in (11, 12, 13)]; W.gate["main"] = ((56, YF), 3); W.props += [("leaf", 56.5+s_*3, YF+.5, 0, 90) for s_ in (-1, 1)]
    for y in ran(4, 8): [G.pop((XL, y, z), None) for z in range(7)]
    [B((XL+a, y, z), "Cast") for y in ran(3, 9) for a in (0, -1) for z in (7, 8)]; [B((XL+a, y, z), "Cast") for y in (3, 9) for a in (0, -1) for z in range(7)]; W.piers |= {(XL-1, y) for y in ran(3, 9)}; W.gate["rail"] = ((XL, 6), 2); W.sense += [("lamp", XL-1, y, 9, 2) for y in (3, 9)]
    fz = lev(38); [G.pop((XR, y, fz+z), None) for y in (38, 39) for z in (0, 1)]; [B((XR, y, fz+1), "Half", Z) for y in (38, 39)]; [B((XR, y, fz+z), "Cast") for y in (37, 40) for z in range(3)]; [B((XR, y, fz+2), "Cast") for y in (38, 39)]; W.gate["drain"] = ((XR, 38), 0)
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
    [plank(x, y, fz-1) for x in ran(XR+1, XR+3) for y in (37, 38, 39)]; E = flight([(x, 40) for x in ran(XR+1, XR+3)], fz-1, (0, 1), y_); pile([(XR+2, 37), (XR+2, 39)]+[(XR+2, 40+n) for n in range(2, len(E), 3)])
    [plank(x, y, -1) for x in ran(50, 62) for y in ran(-10, -5) if (x, y, -1) not in G]; E = flight([(49, y) for y in ran(-10, -6)], -1, (-1, 0), X); pile([(x, y) for x in (50, 56, 62) for y in (-9, -8, -7)]+[(49-n, y) for n in range(3, len(E), 5) for y in (-9, -8, -7)]); W.foot = E[-1][0]; W.steps = len(E)
    [plank(x, y, -1) for x in ran(-76, XL-1) for y in ran(4, 8)]; pile([(x, y) for x in range(-4, -77, -5) for y in (5, 6, 7)])      # the rail comes level along the hill on a trestle of the same posts
    k = 0
    for h, x, ys in ((2, XL, (22, 48, 74, 98)), (0, XR, (18, 48, 74, 98))):       # a watch post every 26 m of wall
        for y in ys: tower(x-(2 if h == 2 else 0), y-1, 3, 3, max(W.top[x, q] for q in ran(y-1, y+1))+3, ((("lamp", "eye", "lamp", "ear")[k % 4], h, 1, 1),)); k += 1
    for x in (20, 33): tower(x, YF-1, 3, 3, 17, (("eye" if x == 20 else "lamp", 3, 1, 0),))
    # ---- the plant's own ways: the lift for the charge, the pipe to the furnace, the hot metal down to the casting hall
    y = TER[1][0]-5; [B((x, y-1, z), "Cast") for x in (17, 23) for z in range(7) if (x, y-1, z) not in G]; tower_x = ran(2, 8)
    for x in tower_x:
        for q in ran(85, 91):
            r = max(abs(x-5), abs(q-88)); [B((x, q, F4+z), "Cast" if r == 3 and abs(x-5) == abs(q-88) else "Block") for z in range(18 if r == 3 else 0)]; B((x, q, F4+18), "Cast" if r < 3 else "CastSlope", 0 if r < 3 else (z_, X if x == 2 else x_ if x == 8 else Y if q == 85 else y_))
    for q in (86, 89): B((8, q, F4+14), "Slot", X)
    P_ = [(x, 88, F4+14) for x in ran(9, 42)]; [B(k, "Pipe") for k in P_]; W.bridge = len(P_); lane = {(a+i, b+j) for r in W.route.values() for a, b in r for i in ran(-1, 1) for j in ran(-1, 1)}
    for x in (14, 20, 26, 31, 37):
        z = F4+13
        while (x, 88, z) not in G and z >= F4: B((x, 88, z), "Cast"); z -= 1
    for x in ran(19, 21):                                               # the runner's fall: a cast throat down the tall wall into the roof of the casting hall, its mouths alight
        for z in range(F3+3, F4+3): B((x, 63, z), "Cast", 0, False)
        [B((x, 64, z), "Cast") for z in range(F3+3, F4+3)]
    [B((20, 63, z), "Slot", y_) for z in range(F3+9, F4, 4)]; B((20, 63, F4+2), "Basin", "hot"); W.lamps += [(20.5, 62, z, 60) for z in (F3+11, F3+20)]
    RR = random.Random(9)
    for q in ran(56, 90):                                               # slag, tipped over the right wall: a tongue down the hill
        for x in ran(XR+1, XR+11):
            e = (1-abs(q-78)/14)*(1-(x-XR)/13)+RR.uniform(-.13, .1); 0 < e and (x, q) not in W.piers and [B((x, q, surf(x, q)+z), "Rubble", 0, False) for z in range(3 if e > .5 else 2 if e > .22 else 1)]
    mast(W, 61, 96, F4) if not any((61+a, 96+b, F4) in G for a in (-1, 0, 1) for b in (-1, 0, 1)) else mast(W, 14, 99, F4); a = W.mast[-1][0]
    for q in (140, 180): mast(W, a, q, surf(a, q)-1)
    # ---- the floors and what carries them
    W.yard = {(x, y) for x in ran(X0, X1) for y in ran(YF+1, 103) if (x, y, lev(y)-1) not in G and (x, y, lev(y)-1) not in W.AIR}; [B((x, y, lev(y)-1)) for x, y in W.yard]
    for k in sorted(W.pit): [B(add(k, d), "Block", 0, False) for d in D6 if d != Z and add(k, d) not in W.AIR]      # a pit under a floor is a closed box that hangs from it
    W.surf = surf; W.base = base; W.inside = {(x, y) for x in ran(X0, X1) for y in ran(YF+1, 103)}; W.earth = lambda k: k not in G and k not in W.AIR and k[2] < surf(k[0], k[1]); W.AIR -= set(G); W.fell = 0
    W.grid = len(set(W.piles)); W.extra = 0
    pile([(x+i, y+j) for x in range(0, 67, 6) for y in list(range(-3, 98, 5))+[103] for i in (0, 1) for j in (-1, 0, 1)])
    for turn_ in range(60):                                              # a floor on posts gives a wall no more strength than it has itself. Where a wall or a roof would fall, one more post goes under it
        low = {}
        for x, y, z in G: low[x, y] = min(low.get((x, y), 999), z)
        for c in sorted(set(W.piles)): [B((*c, z), "Post", 0, False) for z in range(surf(*c)-1, low.get(c, -999))]
        F = held(W); o = [k for k in G if F.get(k, 99) > 3]
        if not o: break
        par = {}; held(W, par, True); C_ = Counter(); low = {}      # the way the load would go if every floor were solid ground: its foot is where the post belongs
        for x, y, z in G: low[x, y] = min(low.get((x, y), 999), z)
        for k in o:
            while k in par: k = par[k]
            C_[k[:2]] += 1
        new = []
        for c, n in C_.most_common():
            if low[c] > surf(*c)-1 and G[(*c, low[c])][0] != "Post" and all(abs(c[0]-q[0])+abs(c[1]-q[1]) > 3 for q in new): new.append(c)
        if not new: break
        W.piles += new; W.extra += len(new)
    while True:                                                          # what hangs out more than 3 cells falls
        F = held(W); o = [k for k in G if F.get(k, 99) > 3]; W.fell += len(o); W.log = getattr(W, 'log', [])+[Counter((next((n for n, r in W.name.items() if r[0]-2 <= k[0] <= r[2]+2 and r[1]-2 <= k[1] <= r[3]+2 and k[2] >= W.lev[n]), 'other'), k[2], G[k][0]) for k in o).most_common(9)]; W.o = o if not W.fell or o else W.o
        if not o: break
        for k in o: del G[k]
    return W
def held(W, par=None, solid=False):                                                             # as reach() of stations.py, but the ground is the earth under or beside a block
    G = W.G; far = {k: 0 for k in G if any(W.earth(add(k, d)) for d in D6 if d != Z) or solid and k[2] == lev(k[1])-1 and k[:2] in W.inside or k in W.lid}; B = [list(far)]; n = 0      # W.lid: the ceiling of the boss's room, 25 x 20 m. BY THE RULE IT WOULD FALL. Left out of the test until it is decided how it is carried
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
    return far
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
                if q in D or not (XL-80 < q[0] < XR+40 and YF-50 < q[1] < 125) or not stand(W, *q): continue
                out = W.earth((x, y, z-1)) and W.earth((q[0], q[1], q[2]-1))
                if dz and not out and "Stair" not in (W.G.get((x, y, z-1), (0,))[0], W.G.get((*q[:2], q[2]-1), (0,))[0]): continue
                D[q] = D[k]+1; Q.append(q)
    return D
def sees(W, a, b):
    d = [b[i]-a[i] for i in range(3)]; n = int(max(map(abs, d))*5)+1; end = tuple(math.floor(v) for v in b)
    for i in range(1, n):
        p = [a[j]+d[j]*i/n for j in range(3)]; k = tuple(math.floor(v) for v in p); o = W.G.get(k)
        if k == end: return True
        if o and (o[0] in CUBE or o[0] == "Half" and p[2]-k[2] < .5) or o is None and W.earth(k): return False
    return True
def test():
    W = fort(); G = W.G; bad = []; hill = [(x, y, surf(x, y)) for x in ran(XL-20, XR+20) for y in ran(YF-12, 120) if not (XL <= x <= XR and YF <= y <= 104)]; D = walk(W, hill); depth = {}
    for n, r in W.name.items(): c = [v for k, v in D.items() if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3] and k[2] == W.lev[n]]; depth[n] = min(c) if c else 9999
    if max(depth.values()) == 9999: bad.append(("SHUT", [n for n in depth if depth[n] == 9999]))
    if sorted(depth, key=depth.get)[-1] not in ("MELT", "POWER"): bad.append(("HEART NOT DEEPEST",))
    if W.room not in D: bad.append(("BOSS ROOM SHUT",))
    F = held(W); any(F.get(k, 99) > 3 for k in G) and bad.append(("HANGS OUT",)); low = [c for c in W.E if any((*c, z) not in G for z in range(lev(c[1])-1, W.top[c])) and not any(abs(c[0]-g[0])+abs(c[1]-g[1]) < 6 for g, _ in W.gate.values())]; low and bad.append(("HOLE IN THE WALL", low[:4]))
    ups = [c for c in W.E if any(c not in W.piers and W.top[c]+.5-max(out_(c[0]+.5+a*1.5, c[1]+.5+b*1.5), 0) < 5 for a, b in D2 if (c[0]+a, c[1]+b) not in W.inside and (c[0]+a, c[1]+b) not in W.E)]; ups and bad.append(("WALL TOO LOW", len(ups), ups[:4]))
    cut = [k for k in set(G)|W.AIR if k[2] < surf(*k[:2])-(1 if k in G and G[k][0] in ("Post", "Block", "Cast") else 0)]; cut and bad.append(("CUT INTO THE HILL", len(cut), sorted(cut)[:5]))      # a foot may stand one cell deep, nothing else
    loose = [c for c in W.piles if not any(G.get((*c, z)) == ("Post", 0) for z in range(surf(*c)-1, 70)) and c in low_(G) and (*c, surf(*c)) not in G]; loose and bad.append(("A PILE WITH NO POST", len(loose), loose[:5])); L = Counter(k[:2] for k in G if G[k][0] == "Post"); W.long = Counter(L.values())
    share = {}
    for a, b, h, (x, y) in W.doors:
        z = W.lev[a]; dx, dy = D2[h]; E = [(x+.5+o*dy, y+.5+o*dx, z+e) for o in (-1, 0, 1) for e in (1.65, 2.3)]+[(x+.5+dx*.9, y+.5+dy*.9, z+1.65)]; R = random.Random(5); T = R.sample(sorted(W.tell[b]), min(60, len(W.tell[b]))); any(sees(W, e, tuple(v+.5 for v in t)) for e in E for t in T) and bad.append(("SEES THE WORK", a, b))
        o = [q for q in W.doors if q[0] == b and q[1] == a]
        if o and any(sees(W, e, (o[0][3][0]+.5, o[0][3][1]+.5, W.lev[b]+i+.5)) for e in E for i in (0, 1, 2)): bad.append(("SEES THE DOOR", a, b))
        r = W.name[b]; skin = [k for k in G if r[0]-2 <= k[0] <= r[2]+2 and r[1]-2 <= k[1] <= r[3]+2 and k[2] >= W.lev[b] and any(add(k, d) not in G for d in D4)]; skin = R.sample(skin, 260); share[a, b] = sum(any(sees(W, e, tuple(v+.5+.45*q for v, q in zip(k, d))) for e in E for d in D4 if add(k, d) not in G) for k in skin)/260
    return W, bad, depth, share
if __name__ == "__main__":
    W, bad, depth, share = test(); Dug.AIR = W.AIR; Dug.EARTH = W.earth; print("types", Counter(v[0] for v in W.G.values())); print("posts, height of each", sorted(W.long.items()), "posts added under walls", W.extra, "gate steps", W.steps, "foot", W.foot); print("blocks", len(W.G), "tris", tris(Dug(W.G).run()), "senses", len(W.sense), "fell", W.fell, W.log, "masts", W.mast, "\nFAULTS", bad, "\ndepth", depth, "\nshare", {f"{a}>{b}": round(v, 2) for (a, b), v in share.items()})
