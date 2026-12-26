# ART-COMPOUND-1, part 2: the daughter laid by rule from a seed. Plain Python: python -B compound.py [seed ...] tests them.
# PLAN: a random walk of rectangles, thrown again until it fits. BUILD: the rectangles become blocks. The rules in words are on the page, reports/art/art-compound-1/ART-COMPOUND-1.md
import random, math; from stations import *; from collections import deque, Counter
import order as od, variants as vr
AGAIN = {}; ENOUGH = 120                                                   # a few orders hardly ever leave the pipes a way: after 120 layouts thrown away the seed picks its order again (seed > how often)
HOT = {("MAKE", "CAST"), ("CAST", "MELT")}                                 # the links with the hot runner in their floor. The order of all links comes from order.py; the scrap goes to the melt house over his head, by the pipe bridge
hit = lambda a, b, m=0: a[0]-m <= b[2] and b[0]-m <= a[2] and a[1]-m <= b[3] and b[1]-m <= a[3]              # rectangles x0, y0, x1, y1, both ends in
class Link:                                                              # from side h of A to B. l runs along h from A's wall to B's, u runs across it
    def __init__(s, A, B, h, L, ua, ub, base, kind): s.A, s.B, s.h, s.L, s.ua, s.ub, s.base, s.kind = A, B, h, L, ua, ub, base, kind; s.g = 1 if ub > ua else -1
    def cell(s, l, u): dx, dy = D2[s.h]; v = s.base+(l+1)*(dx+dy); return (v, u) if dx else (u, v)
    def rect(s): a, b = s.cell(0, s.u0), s.cell(s.L-1, s.u1); return (min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1]))
def span(r, h): return (r[1], r[3]) if D2[h][0] else (r[0], r[2])
def edge(r, h): return (r[2], r[3], r[0], r[1])[h]
def plan(seed, first=0):
    out, ORDER = od.order(seed, AGAIN.get(seed, 0)); V = vr.pick(seed); has = {'LOAD'}|{b for a, b, k in ORDER}; scrap = 'BREAK' if 'BREAK' in has else 'LOAD'; less = len(out)      # with fewer stations the yards grow, so every daughter is about as large
    for t in range(first, first+20000):
        R = random.Random(seed*100003+t); S = {}; L = []; ok = True; side = {}
        def turn_of(n, h): return (h+R.choice((0, 1))) % 4
        def free(q, but, m): return all(k in but or not hit(S[k][0], q, m) for k in S) and all(not hit(l.rect(), q, 2) for l in L if not {l.A, l.B} & but) 
        def hang(a, b, h, kind):                                               # put station b beside station a, on side h
            r = S[a][0]; e = edge(r, h); lo, hi = span(r, h); i = INSET.get(a, 5)
            if hi-lo < 2*i: return False
            ua = R.randint(lo+i, hi-i); ln = R.randint(18+2*less, 30+4*less) if kind == "yard" else R.randint(12, 26+2*less); g = R.choice((-1, 1)); ub = ua+g*(R.randint(9, 17) if kind == "yard" else R.randint(7, 16))
            tr = turn_of(b, h); w, d = vr.size(b, V[b]); W, D_ = (w, d) if tr % 2 == 0 else (d, w); ac = D_ if D2[h][0] else W; dp = W if D2[h][0] else D_; i = INSET.get(b, 5)
            if ac < 2*i+1: return False
            o = ub-R.randint(i, ac-1-i); s_ = sum(D2[h]); n0 = e+s_*(ln+1); n1 = n0+s_*(dp-1); n0, n1 = min(n0, n1), max(n0, n1); q = (n0, o, n1, o+ac-1) if D2[h][0] else (o, n0, o+ac-1, n1)
            l = Link(a, b, h, ln, ua, ub, e, kind)
            if kind == "yard": l.pocket = R.randint(7, 12); l.far = R.randint(6, 8)
            else: l.pocket = l.far = 2
            us = (ua-g*l.pocket, ub+g*l.far); l.u0, l.u1 = min(us), max(us); c = l.rect()
            if not free(q, {b}, 6) or not all(k in (a, b) or not hit(S[k][0], c, 2) for k in S) or any(hit(x.rect(), c, 2) for x in L) or any(hit(x.rect(), q, 3) for x in L): return False
            l.R = R.random(); S[b] = (q, tr); L.append(l); side.setdefault(a, []).append(h); side.setdefault(b, []).append((h+2) % 4); return True
        w, d = SIZE["LOAD"]; S["LOAD"] = ((0, 0, w-1, d-1), 0); side["LOAD"] = [0, 2, 3]                     # the loading yard lies along the rail; its one wall, with the door in it, is at the back
        for a, b, kind in ORDER:
            C = [k for k in range(4) if k not in side[a]]; R.shuffle(C)
            if not any(hang(a, b, k, kind) for k in C for _ in range(5)): ok = False; break
        if not ok: continue
        B = [q for q, _ in S.values()]+[l.rect() for l in L]; x0, y0, x1, y1 = min(b[0] for b in B), min(b[1] for b in B), max(b[2] for b in B), max(b[3] for b in B); W, D = x1-x0+1, y1-y0+1
        if not 226 <= max(W, D) <= 242 or min(W, D) < 140: continue
        rail = (x0-60, 0, -1, 5); B = [q for q in B if q != S["LOAD"][0]]
        if any(hit(b, rail, 3) or hit(b, (37, 0, 47, 5), 3) for b in B): continue
        taken = [rail, (37, 0, 47, 5)]; gates = {}
        flap = "BREAK" if "BREAK" in S else R.choice([n for n in ("STORE", "JOIN", "POWER", "WATCH", "COLD") if n in S])      # the low flap is at the breaking yard; without one, at another house
        for n, wide, name in (("WAKE", 3, "main"), (flap, 1, "flap"), ("MELT", 7, "slag")):    # a straight free strip from the station to the open ground: there the wall gets its opening
            r, C = S[n][0], []
            for h in range(4):
                if h in side[n]: continue
                lo, hi = span(r, h); e = edge(r, h); f_ = {0: x1+60, 1: y1+60, 2: x0-60, 3: y0-60}[h]
                for u in range(lo+INSET.get(n, 5), hi-INSET.get(n, 5)+1):
                    a, b = sorted((e+sum(D2[h]), f_)); q = (a, u-wide, b, u+wide) if D2[h][0] else (u-wide, a, u+wide, b)
                    if not any(hit(o, q, 2) for o in B if o != r) and not any(hit(o, q, 6) for o in taken+[S["LOAD"][0]]): C.append((h, u, q))
            if not C: break
            gates[name] = R.choice(C); taken.append(gates[name][2])
        if len(gates) < 3: continue
        return dict(seed=seed, throws=t+1, S=S, L=L, box=(x0, y0, x1, y1), rail=rail, gates=gates, R=R, flap=flap, V=V, scrap=scrap, out=out, order=ORDER)
    raise SystemExit(f"seed {seed}: nothing fits")
def door(W, S, n, h, u, k=1):                                                 # 3 x 3 m, square, with cast jambs and a cast head
    r, tr = S[n]; e = edge(r, h); f = lambda a: (e, a) if D2[h][0] else (a, e)
    for a in ran(u-k, u+k): [W.G.pop((*f(a), z), None) for z in range(2+k)]
    for a in ran(u-k-1, u+k+1): W.G[(*f(a), 2+k)] = ("Cast", 0)
    for a in (u-k-1, u+k+1): [W.G.__setitem__((*f(a), z), ("Cast", 0)) for z in range(2+k)]
    for a in (u-k-2, u+k+2): [W.G.__setitem__((*f(a), z), ("Block", 0)) for z in range(2+k) if W.G.get((*f(a), z), (0,))[0] == "Slot"]
def build(seed, first=0):
    P = plan(seed, first); W = World(); W.P = P; S, L, R = P["S"], P["L"], P["R"]; G = W.G; W.name = {}; W.route = {}; W.covered = []
    for n, (r, tr) in S.items(): v = P['V'][n]; p = W.at(r[0], r[1], *vr.size(n, v), tr); p.name = n; vr.VAR[n][v](p); W.name[n] = r; [vr.guest(g, p, v) for g in P['out'] if GUEST[g][0] == n]
    W.doors = []; W.walks = []; W.open = []; first_walk = max((l for l in L if l.kind == "yard"), key=lambda l: l.pocket)      # every daughter has one raised walk at least
    for l in L:
        door(W, S, l.A, l.h, l.ua); door(W, S, l.B, (l.h+2) % 4, l.ub); W.doors += [(l.A, l.B, l.h, l.cell(-1, l.ua), l), (l.B, l.A, (l.h+2) % 4, l.cell(l.L, l.ub), l)]; f = l.cell; put = lambda c, z, t, a=0, over=False: (over or (*c, z) not in G) and G.__setitem__((*c, z), (t, a))
        g, ua, ub, n = l.g, l.ua, l.ub, l.L; H = D2[l.h]; hh = (*H, 0); uu = (0, g, 0) if H[0] else (g, 0, 0); hot = (l.A, l.B) in HOT; lo, hi = l.u0, l.u1
        if l.kind == "way":                                              # A COVERED WAY: 3 m wide and high, two corners in it, so no door looks into the next
            m = max(4, min(n-5, round(n*(.35+.3*l.R)))); path = [(q, ua) for q in range(0, m)]+[(m, u) for u in range(ua, ub+g, g)]+[(q, ub) for q in range(m+1, n)]; C = {(a+i, b+j) for a, b in path for i in (-1, 0, 1) for j in (-1, 0, 1) if 0 <= a+i < n}
            shut = {(a+i, b+j) for a, b in C for i in (-1, 0, 1) for j in (-1, 0, 1) if 0 <= a+i < n}-C
            for c in C|shut: put(f(*c), -1, "Block")
            for a, b in shut: [put(f(a, b), z, "Cast" if (a+b) % 5 == 0 else "Block") for z in range(3)]
            hole = {(m, ua+g*k) for k in ((abs(ub-ua)//2),)}              # one place where the roof has fallen in
            for a, b in C|shut:
                if not any(max(abs(a-x), abs(b-y)) < 2 for x, y in hole) or (a, b) in shut: put(f(a, b), 3, "Half")
            W.route[l.A, l.B] = path; W.covered.append((l, C)); W.lamps += [(*[v+.5 for v in f(*c)], 2.5, 26) for c in ((1, ua), (n-2, ub), (m, ua+g*2))]
            for c in path[1:-1]: put(f(*c), -1, "Grate", 0 if hot else "dark", True)
        else:                                                            # A YARD: open sky, a wall round it, and one mass across the middle that hides the far door. The way round it is at the far end
            m = n//2; far = ub+g*(l.far-1); near = ua-g*(l.pocket-1); gap = ub+g*2; h = 5
            for a in range(n):
                for u in (lo, hi): [put(f(a, u), z, "Cast" if a % 6 == 3 else "Block") for z in range(4 if a % 6 != 3 else 5)]
            for a in (0, n-1):
                for u in range(lo, hi+1):
                    x = f(a-1 if a == 0 else a+1, u)
                    if (*x, 0) not in G and (*x, 1) not in G and not (a == 0 and abs(u-ua) < 2 or a == n-1 and abs(u-ub) < 2): [put(f(a, u), z, "Block") for z in range(4)]
            style = "walk" if l is first_walk else ("walk", "duct", "wall")[int(l.R*3)] if l.pocket >= 9 else ("duct", "wall")[int(l.R*2)]; l.style = style; U = [u for u in range(min(near-g, ub+g), max(near-g, ub+g)+1) if u not in (lo, hi)]
            for u in U:
                k = (u-ua)*g; [put(f(a, u), z, "Cast" if k % 5 == 0 else "Block") for a in (m, m+1) for z in range(h if style != "walk" else 4)]
                if style == "duct": [put(f(a, u), h, "CastSlope", (z_, neg(hh) if a == m+1 else hh)) for a in (m, m+1)]
                if style == "wall" and k % 5 == 0: [put(f(m-1, u), z, "Cast") for z in range(3)]; put(f(m-1, u), 3, "CastSlope", (z_, hh))
            if style == "walk":                                          # A RAISED WALK: up a stair, along the top of the mass, over the yard's wall and down outside it. The side path
                top = 4; e0 = near; st = [near+g*k for k in range(5, 1, -1)]   # the stair climbs toward the yard's side wall
                for k, u in enumerate(st): [put(f(a, u), k, "Stair", neg(uu), True) or [put(f(a, u), z, "Block", 0, True) for z in range(k)] for a in (m-1, m-2)]
                for u in (near+g, near): [put(f(a, u), z, "Block", 0, True) for a in (m-1, m-2) for z in range(4)]
                over = [near-g*k for k in range(1, 5)]
                free_out = all((*f(a, u), 0) not in G for a in (m, m+1) for u in [near-g*k for k in range(2, 11)]); l.walk = "over" if free_out else "lookout"; W.walks += [f(a, u) for a in (m, m+1) for u in [near-g*k for k in range(1, 10)]] if free_out else []
                for u in over if free_out else over[:1]: [put(f(a, u), z, "Block", 0, True) for a in (m, m+1) for z in ((3,) if u != over[-1] and u != over[0] else range(4))]; [G.pop((*f(a, u), 4), None) for a in (m, m+1)]
                if free_out:
                    for k in range(4): [put(f(a, over[-1]-g*(k+1)), 3-k, "Stair", uu, True) or [put(f(a, over[-1]-g*(k+1)), z, "Block", 0, True) for z in range(3-k)] for a in (m, m+1)]
                for u in U: put(f(m+1, u), 4, "Half", 0)
            for (d0, u, s_) in ((0, ua, 1), (n-1, ub, -1)):              # the hood over each door: 4 m deep, 3 m clear under it. It keeps the next roof out of sight from the door
                [put(f(d0+s_*a, u+b), 3, "Half", 0, True) for a in range(4) for b in ran(-2, 2)]; [put(f(d0+s_*a, u+b), z, "Cast", 0, True) for a in (0, 3) for b in (-2, 2) for z in range(3)]
            a1, a2 = max(4, m-3), min(n-5, m+4); way = ub+g*(l.far//2+1); path = [(q, ua) for q in range(0, a1)]+[(a1, u) for u in range(ua, way, g)]+[(q, way) for q in range(a1, a2)]+[(a2, u) for u in range(way, ub, -g)]+[(q, ub) for q in range(a2, n)]
            for a, b in {(a+i, b+j) for a, b in path for i in (-1, 0, 1) for j in (-1, 0, 1) if 0 <= a+i < n}: (*f(a, b), 0) not in G and put(f(a, b), -1, "Block")
            for c in path: put(f(*c), -1, "Grate", 0 if hot else "dark", True)
            W.route[l.A, l.B] = path; W.lamps += [(*[v+.5 for v in f(*c)], 2.5, 30) for c in ((2, ua), (n-3, ub))]+([(*[v+.5 for v in f(*c)], .5, 26) for c in (path[len(path)//3], path[len(path)//2], path[2*len(path)//3])] if hot else [])
            k = 0
            for a in ran(m+3, n-2):                                      # a slag heap in the blind corner behind the mass
                for u in range(ua-g*(l.pocket-1), ua+g*2, g):
                    if (*f(a, u), 0) not in G and (*f(a, u), -1) not in G and abs(u-ub) > 4: put(f(a, u), 0, "Rubble"); k += 1; m+4 < a < n-3 and abs(u-(ua-g*(l.pocket//2-1))) < l.pocket//2-1 and put(f(a, u), 1, "Rubble")
            if l.R*7 % 1 < .6 and style != "walk":                 # a side door: the yard's wall has fallen, the back lots lie behind it
                q = [a for a in ran(2, m-3)]; u = near-g; [G.pop((*f(a, u), z), None) for a in q[:4] for z in range(6)]; put(f(q[0], u), 0, "Rubble"); W.open.append((l, "fallen side"))
    door(W, S, 'WAKE', *P['gates']['main'][:2], 2); door(W, S, P['flap'], *P['gates']['flap'][:2]); outer(W, R); pipes(W, R); masts(W); slag(W, R)
    W.fell = 0
    while True:                                                          # the game's own rule: what hangs out more than 3 cells falls
        F = reach(G, W.AIR); o = [k for k in G if F.get(k, 99) > 3]; W.fell += len(o)
        if not o: break
        for k in o: del G[k]
    for (x, y, z) in list(G):
        if z >= 0: W.floor.add((x, y))
    return W
WALL = 7
def outer(W, R):                                                         # THE OUTER WALL: one line round everything, 7 cells off, 7 m high, whole. Three openings, one slag tip he can climb, and its senses
    P = W.P; N = set(); 
    for q in [r for r, _ in P["S"].values()]+[l.rect() for l in P["L"]]: N |= {(x, y) for x in ran(q[0]-7, q[2]+7) for y in ran(q[1]-7, q[3]+7)}
    N |= {(x+a, y+b) for x, y in W.walks for a in ran(-4, 4) for b in ran(-4, 4)}
    x0, y0, x1, y1 = P["box"]; grow = {(x+a, y) for x, y in N for a in ran(-9, 9)}; grow = {(x, y+a) for x, y in grow for a in ran(-9, 9)}; inn = lambda c: c in grow
    keep = {(x, y) for x, y in grow if all((x+a, y) in grow for a in ran(-9, 9))}; keep = {(x, y) for x, y in keep if all((x, y+a) in keep for a in ran(-9, 9))}|N; x0, y0, x1, y1 = min(c[0] for c in keep)-1, min(c[1] for c in keep)-1, max(c[0] for c in keep)+1, max(c[1] for c in keep)+1; out = {(x0, y0)}; Q = [(x0, y0)]
    while Q:                                                             # no holes: what is not reached from outside is inside
        c = Q.pop()
        for a, b in D2:
            q = (c[0]+a, c[1]+b)
            if x0 <= q[0] <= x1 and y0 <= q[1] <= y1 and q not in keep and q not in out: out.add(q); Q.append(q)
    keep = {(x, y) for x in ran(x0, x1) for y in ran(y0, y1)}-out; W.inside = keep
    E = [c for c in keep if any((c[0]+a, c[1]+b) not in keep for a in (-1, 0, 1) for b in (-1, 0, 1))]; left = set(E); runs = []
    while left:                                                          # walk along the edge, so it can be cut in lengths
        c = min(left); run = [c]; left.discard(c)
        while True:
            q = next((d for d in ((run[-1][0]+a, run[-1][1]+b) for a, b in D2) if d in left), None)
            if q is None: break
            run.append(q); left.discard(q)
        runs.append(run)
    G = W.G; W.wall = 0; W.sense = []; W.piers = set(); rail = P["rail"]; g = P["gates"]; Wall = set(E); W.gate = {}
    for run in runs:
        for j, c in enumerate(run):
            for z in range(WALL): G[(*c, z)] = ("Cast" if j % 7 == 0 else "Block", 0)
            G[(*c, WALL)] = ("Half", 0); W.wall += 1
    def frame(q, h, name):                                               # where the strip q crosses the wall: the wall cells on its middle line, outermost first
        dx, dy = D2[h]; m = ((q[0]+q[2])//2, (q[1]+q[3])//2); L_ = [c for c in E if (c[1] == m[1] if dx else c[0] == m[0]) and hit((*c, *c), q)]; c = max(L_, key=lambda c: c[0]*dx+c[1]*dy); W.gate[name] = (c, h); return c, (lambda a, b: (c[0]+a*dx+b*dy, c[1]+a*dy+b*dx))      # a = outward, b = along the wall
    def clear_(f, wide, high, deep=4): [G.pop((*f(a, b), z), None) for a in ran(-deep, deep) for b in ran(-wide, wide) for z in range(high)]
    def tower(f, b0, s_, n, h):                                          # n x 3 cells, standing over the wall
        for a in ran(-1, 1):
            for b in range(n): [G.__setitem__((*f(a, b0+s_*b), z), ("Cast" if a == 1 or b == 0 else "Block", 0)) for z in range(h)]
    c, f = frame(rail, 2, "rail"); clear_(f, 2, 12); [tower(f, s_*3, s_, 3, 10) for s_ in (-1, 1)]; [G.__setitem__((*f(a, b), z), ("Cast", 0)) for a in (0, 1) for b in ran(-2, 2) for z in (7, 8)]; W.sense += [("lamp", *f(1, 4), 10, 2), ("lamp", *f(1, -4), 10, 2)]
    h, u, q = g["main"]; c, f = frame(q, h, "main"); clear_(f, 3, 12); [tower(f, s_*4, s_, 4, 12) for s_ in (-1, 1)]; W.sense += [("lamp", *f(1, 5), 12, h), ("lamp", *f(1, -5), 12, h), ("ear", *f(1, 7), 12, h), ("eye", *f(1, -7), 12, h)]; W.props += [("leaf", *[v+.5 for v in f(0, s_*3)], 0, 90*(h % 2)) for s_ in (-1, 1)]
    h, u, q = g["flap"]; c, f = frame(q, h, "flap"); [G.pop((*f(0, b), z), None) for b in (0, 1) for z in (0, 1)]; [G.__setitem__((*f(0, b), 1), ("Half", Z)) for b in (0, 1)]; [G.__setitem__((*f(0, b), z), ("Cast", 0)) for b in (-1, 2) for z in range(3)]; [G.__setitem__((*f(0, b), 2), ("Cast", 0)) for b in (0, 1)]
    h, u, q = g["slag"]; c, f = frame(q, h, "slag")                      # the slag of the melt house is tipped over the wall here: the heap lies up to 6 m deep on both sides of it, so the wall is one step high there
    for a in ran(-6, 10):
        for b in ran(-7, 7):
            k = f(a, b); e = 7-abs(a-2 if a > 2 else 0 if a > 0 else a)-max(0, abs(b)-3)
            if k not in Wall and (*k, 0) not in G and (*k, -1) not in G: [G.__setitem__((*k, z), ("Rubble", 0)) for z in range(min(6, e))]
    gates = [v[0] for v in W.gate.values()]; k = 0; since = 20
    for run in runs:                                                     # a watch post every 26 m of wall or so: a pier 3 m over the wall, its sense on top. Lamp, eye, lamp, ear
        for j, c in enumerate(run):
            since += 1; out_ = next((h for h in range(4) if (c[0]+D2[h][0], c[1]+D2[h][1]) not in keep), None); o = (c[0]+D2[out_][0], c[1]+D2[out_][1]) if out_ is not None else None
            if since < 26 or o is None or any(abs(c[0]-q[0])+abs(c[1]-q[1]) < 13 for q in gates): continue
            t = (abs(D2[out_][1]), abs(D2[out_][0]))
            if not all((c[0]+t[0]*b, c[1]+t[1]*b) in Wall for b in (-1, 0, 1)): continue
            W.piers |= {(o[0]+q[0], o[1]+q[1]) for q in ((0, 0), t, (-t[0], -t[1]))}
            for q in ((0, 0), t, (-t[0], -t[1])): [G.__setitem__((o[0]+q[0], o[1]+q[1], z), ("Cast", 0)) for z in range(WALL+3 if q == (0, 0) else WALL)]; [G.__setitem__((c[0]+q[0], c[1]+q[1], z), ("Cast", 0)) for z in range(WALL, WALL+(3 if q == (0, 0) else 1))]
            W.sense.append((("lamp", "eye", "lamp", "ear")[k % 4], *o, WALL+3, out_)); k += 1; since = 0
    W.line = runs; W.E = Wall
def pipes(W, R):                                                         # the pipe bridge: scrap from the breaking yard and power from the power house go to the melt house over everything. Follow the pipes and you find it
    G = W.G; S = W.P["S"]; hr = S["MELT"][0]; c = ((hr[0]+hr[2])//2, (hr[1]+hr[3])//2); W.bridge = 0; W.nopipe = []; W.why = Counter(); z = 14
    busy = {(x, y) for r, n in ((S[n][0], n) for n in ("WATCH", "WAKE", "MAKE")) for x in ran(r[0]-3, r[2]+3) for y in ran(r[1]-3, r[3]+3)}
    walk = {(l.cell(a+i, b+j)) for l in W.P["L"] for a, b in W.route[l.A, l.B] for i in ran(-1, 1) for j in ran(-1, 1)}
    walk |= {(x+dx*k+i*abs(dy), y+dy*k+i*abs(dx)) for a, b, h, (x, y), l in W.doors for dx, dy in (D2[(h+2) % 4],) for k in range(6) for i in ran(-1, 1)}
    laid = []
    for n in (W.P["scrap"], "POWER"):
        r = S[n][0]; best = None; m_ = ((r[0]+r[2])//2, (r[1]+r[3])//2)
        go = lambda a, b: range(a, b+(1 if b >= a else -1), 1 if b >= a else -1)
        for way in (0, 1):
          for e in (0, -2, 2, -4, 4, -6, 6):
            t = (m_[0]+e, m_[1]) if way == 0 else (m_[0], m_[1]+e)
            if best and not best[0][0] or not any((*t, v) in G for v in range(3, z)): continue      # it comes down on something that stands; the first good route is taken
            for o in list(range(-5, 6))+laid[::3]:                                       # routes with one corner, from the melt house or, for the second pipe, from any place on the first; the one that needs no long reach, then the shortest, is taken
                a = o if isinstance(o, tuple) else (c[0], c[1]+o) if way == 0 else (c[0]+o, c[1]); C = [(x, a[1]) for x in go(a[0], t[0])]+[(t[0], y) for y in go(a[1], t[1])] if way == 0 else [(a[0], y) for y in go(a[1], t[1])]+[(x, t[1]) for x in go(a[0], t[0])]
                C = list(dict.fromkeys(q for q in C if (*q, z) not in G and not (hr[0]+12 <= q[0] <= hr[2]-12 and hr[1]+12 <= q[1] <= hr[3]-12)))
                W.why['all'] += 1; W.why['short'] += len(C) < 4; W.why['busy'] += any(q in busy and not (r[0]-3 <= q[0] <= r[2]+3 and r[1]-3 <= q[1] <= r[3]+3) for q in C); W.why['z'] += any((*q, z+1) in G for q in C)
                if len(C) < 4 or any(q not in W.inside or q in W.E for q in C) or any(q in busy and not (r[0]-3 <= q[0] <= r[2]+3 and r[1]-3 <= q[1] <= r[3]+3) for q in C) or any((*q, z) in G or (*q, z+1) in G for q in C): continue
                def foot(q):                                             # where a pylon would stand: on the ground, a floor or a solid wall. It may go down through a roof
                    if q in walk or (q[0], q[1], -1) in W.AIR or (q[0], q[1], -2) in W.AIR: return None
                    for y in range(z-1, -1, -1):
                        o = G.get((*q, y))
                        if o and all((*q, v) in G for v in range(y)): return y if o[0] in ("Block", "Cast", "Half") else None
                        if o and (y < 3 or o[0] not in ("Block", "Half")): return None
                    return -1
                can = [i for i, q in enumerate(C) if foot(q) is not None and (q[0], q[1], -1) not in W.AIR]; posts = []; last = -1; miss = 0
                while last < len(C)-1:
                    n_ = [i for i in can if last < i <= last+(7 if posts else 4)]
                    if not n_: miss += 1; last += 7; continue
                    last = n_[-1]; posts.append(last)
                    if last >= len(C)-4: break
                W.why['miss', n, miss] += 1; k = (miss, len(C)); best = min(best, (k, C, [(C[i], foot(C[i])) for i in posts], t), key=lambda v: v[0]) if best else (k, C, [(C[i], foot(C[i])) for i in posts], t)
        if not best or best[0][0]: W.nopipe.append(n); continue
        for q in best[1]: G[(*q, z)] = ("Pipe", 0)
        for q, y in best[2]: [G.__setitem__((*q, v), ("Cast", 0)) for v in range(y+1 if y < 0 or G[(*q, y)][0] != "Half" else y, z)]      # on a half block it takes the half block's place, or it would float
        t = best[3]; top = max(k[2] for k in G if k[:2] == t and k[2] != z)
        for v in range(top+1, z): G[(*t, v)] = ("Pipe", 0)
        W.bridge += len(best[1]); laid = list(best[1])
def masts(W):                                                            # THE LINE TO THE MOTHER (Systems): it leaves the head of the watch house and goes to her side, here +y, a mast every 40 m
    G = W.G; r = W.P["S"]["WATCH"][0]; x, y = (r[0]+r[2])//2, (r[1]+r[3])//2; W.mast = [(x, y, 26)]; W.nomast = 0; busy = {l.cell(a+i, b+j) for l in W.P["L"] for a, b in W.route[l.A, l.B] for i in ran(-2, 2) for j in ran(-2, 2)}
    end = W.P["box"][3]+75; y += 40
    while y < end:
        C = [(x+a, y+b) for a in sorted(ran(-9, 9), key=abs) for b in sorted(ran(-8, 8), key=abs) if all((x+a+i, y+b+j) not in busy and not any((x+a+i, y+b+j, z) in G for z in (-1, 0, 1, 2)) and (x+a+i, y+b+j) not in W.E for i in ran(-2, 2) for j in ran(-2, 2)) and not any((x+a+i, y+b, z) in G for i in ran(-3, 3) for z in range(24)) and not any(hit((x+a-2, y+b-2, x+a+2, y+b+2), g[2]) for g in W.P["gates"].values())]
        if not C: W.nomast += 1; y += 40; continue
        a, b = C[0]; mast(W, a, b, 0); y = b+40
def mast(W, a, b, z0):                                                   # a cast post on a 3 x 3 foot, one crossbeam: 21 m
    G = W.G; [G.__setitem__((a+i, b+j, z0+z), ("Cast", 0)) for i in (-1, 0, 1) for j in (-1, 0, 1) for z in range(2 if i and j else 3)]; [G.__setitem__((a, b, z0+z), ("Cast", 0)) for z in range(21)]; [G.__setitem__((a+i, b, z0+19), ("Cast", 0)) for i in ran(-3, 3)]; W.piers |= {(a+i, b+j) for i in ran(-3, 3) for j in (-1, 0, 1)}; W.mast.append((a, b, z0+19))
def slag(W, R):                                                          # heaps and dead ends in the back lots: only where nothing is, never on a way through
    G = W.G; I = sorted(W.inside); W.heaps = 0
    block = set(W.route) and {l.cell(a+i, b+j) for l in W.P["L"] for a, b in W.route[l.A, l.B] for i in ran(-2, 2) for j in ran(-2, 2)}; rail = [W.P["rail"], (37, 0, 47, 5)]+[g[2] for g in W.P["gates"].values()]
    for _ in range(900):
        if W.heaps >= 9: break
        x, y = R.choice(I); a, b = R.randint(3, 6), R.randint(3, 5); C = [(x+i, y+j) for i in ran(-a, a) for j in ran(-b, b) if (i/a)**2+(j/b)**2 <= 1.05]; M_ = [(x+i, y+j) for i in ran(-a-3, a+3) for j in ran(-b-3, b+3)]
        if any(q not in W.inside or q in block or any((*q, z) in G for z in (-1, 0, 1, 3)) or any(hit((*q, *q), t, 1) for t in rail) for q in M_): continue
        W.heaps += 1
        for q in C:
            e = ((q[0]-x)/a)**2+((q[1]-y)/b)**2; [G.__setitem__((*q, z), ("Rubble", 0)) for z in range(3 if e < .22 else 2 if e < .55 else 1)]
# ---------------------------------------------------------------- the tests
SOLID = lambda G, k: k in G
in_ = lambda n, r, k: n != 'MELT' or abs(k[0]-(r[0]+r[2])/2)+abs(k[1]-(r[1]+r[3])/2) < 23      # the heart's cut corners lie outside it
def stand(W, x, y, z):
    G = W.G; o = G.get((x, y, z-1))
    if any((x, y, z+i) in G for i in (0, 1, 2)): return False             # 2.4 m must be clear; the test asks for 3 whole cells
    if o is None: return z == 0 and (x, y, -1) not in W.AIR
    return o[0] in ("Block", "Cast", "Stair", "Grate") or o[0] == "Basin" and o[1] == "cold" or o[0] == "Half" and z == 99
def walk(W, starts):
    D = {s: 0 for s in starts if stand(W, *s)}; Q = deque(D); x0, y0, x1, y1 = W.P["box"]
    while Q:
        x, y, z = k = Q.popleft()
        for dx, dy in D2:
            for dz in (0, 1, -1):
                q = (x+dx, y+dy, z+dz)
                if q in D or not (x0-14 < q[0] < x1+14 and y0-14 < q[1] < y1+14) or not stand(W, *q): continue
                if dz and "Stair" not in (W.G.get((x, y, z-1), (0,))[0], W.G.get((q[0], q[1], q[2]-1), (0,))[0]): continue
                D[q] = D[k]+1; Q.append(q)
    return D
def ray(W, a, b, skip=1e-6):                                             # does anything stand between two points. Every block counts as a full cube, a half as half, a slope or a pipe as nothing (so it can only see too much)
    G = W.G; d = [b[i]-a[i] for i in range(3)]; n = int(max(map(abs, d))*5)+1
    end = tuple(math.floor(v) for v in b)
    for i in range(1, n):
        t = i/n; p = [a[j]+d[j]*t for j in range(3)]; k = tuple(math.floor(v) for v in p); o = G.get(k)
        if k == end: return True
        if o and (o[0] in CUBE or o[0] == "Half" and p[2]-k[2] < .5): return False
    return True
def make(seed):                                                          # the whole rule: throw, build, test; a daughter that fails a test is thrown away and the next throw is tried
    import pickle; K = os.environ.get('CACHE'); K = K and f'{K}/world{seed}.pkl'                 # CACHE=<folder>: a finished daughter is kept there, so the next picture of her starts at once. Empty it after any change to the rules
    if K and os.path.exists(K): return pickle.load(open(K, 'rb'))
    first = n = 0; W_ = Counter(); AGAIN.pop(seed, None)
    while True:
        T = test(seed, True, first)
        if not T[1]:
            T[0].rejected = W_; K and __name__ != '__main__' and pickle.dump(T, open(K, 'wb')); return T
        W_.update(b[0] for b in T[1]); first = T[0].P["throws"]; n += 1
        if n % ENOUGH == 0: AGAIN[seed] = AGAIN.get(seed, 0)+1
def look(W, D, say=False):                                                 # from every door, standing in it, 5 places and 2 eye heights: is the NEXT station's door, or its work, in sight; and how much of its outside
    G = W.G; bad = []; share = {}; cols = {}
    for k in G: cols.setdefault((k[0], k[1]), []).append(k)
    for a, b, h, (x, y), l in W.doors:
        r = W.name[b]; dx, dy = D2[h]; E = []
        for o in (-1, 0, 1): E += [(x+.5+o*dy, y+.5+o*dx, e) for e in (1.65, 2.3)]                         # 2.3: about where a camera behind him sits
        E += [(x+.5+dx*.9, y+.5+dy*.9, 1.65)]; skin = [k for c in cols if r[0]-2 <= c[0] <= r[2]+2 and r[1]-2 <= c[1] <= r[3]+2 for k in cols[c] if k[2] >= 0 and any(add(k, d) not in G for d in D4)]; R = random.Random(5); skin = R.sample(skin, min(260, len(skin)))
        o = next(q for q in W.doors if q[4] is l and q[0] == b)[3]; dr = [(o[0]+.5+s_*(dy and 1), o[1]+.5+s_*(dx and 1), z+.5) for s_ in (-1, 0, 1) for z in (0, 1, 2)]; T = R.sample(sorted(W.tell[b]), min(60, len(W.tell[b])))
        if any(ray(W, e, t) for e in E for t in dr): bad.append(("SEES THE DOOR", a, b))
        if any(ray(W, e, tuple(v+.5 for v in t)) for e in E[:4] for t in T): bad.append(("SEES THE WORK", a, b))
        seen = sum(any(ray(W, e, tuple(v+.5+.45*q for v, q in zip(k, d))) for e in E for d in [d for d in D4 if add(k, d) not in G and sum((e[i]-k[i]-.5)*d[i] for i in range(3)) > .5][:2]) for k in skin); share[a, b] = seen/len(skin)
    return bad, share
def test(seed, full=True, first=0):
    W = build(seed, first); P = W.P; G = W.G; bad = []; x0, y0, x1, y1 = P["box"]
    if full and (W.nopipe or W.nomast): return W, [("PIPE MISSING",)] if W.nopipe else [("MAST MISSING",)], {}, {}, {}, {}, {}      # the cheap tests first
    c, h = W.gate["rail"]
    rail_in = (c[0]-4, c[1], 0); D0 = walk(W, [rail_in]); D = {}
    for a, b, h, (x, y), l in W.doors:
        for o in (-1, 0, 1):
            if (x+o*abs(D2[h][1]), y+o*abs(D2[h][0]), 0) not in D0: bad.append(("DOOR SHUT", a, b, x, y))
    # depth: from any place outside the wall, or in the back lots, that he can stand on
    outside = [(x, y, 0) for x in ran(x0-13, x1+13) for y in ran(y0-13, y1+13) if (x, y) not in W.inside and (x, y) not in W.E]; Do = walk(W, outside); depth = {}
    for n, (r, _) in P["S"].items(): c = [Do[k] for k in Do if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3]]; depth[n] = min(c) if c else 9999
    main = {n: min([D0[k] for k in D0 if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3]] or [9999]) for n, (r, _) in P["S"].items()}
    if max(depth, key=depth.get) != "MELT": bad.append(("HEART NOT DEEPEST", depth))
    far = reach(G, W.AIR); over = [k for k in G if far.get(k, 99) > 3]
    if over: bad.append(("HANGS OUT", len(over), Counter((G[k][0], k[2]) for k in over).most_common(5), over[:3]))
    if W.nomast: bad.append(("MAST MISSING", W.nomast))
    if W.room not in D0: bad.append(("BOSS ROOM SHUT",))
    if any(k not in G for k in W.lid): bad.append(("BOSS ROOM OPEN TO THE SKY",))
    if W.nopipe: bad.append(("PIPE MISSING", W.nopipe))
    for n, (c, h) in W.gate.items():                                     # the rail gate and the main gate let him in; the wall is whole everywhere else
        k = (c[0], c[1], 0); (n in ("rail", "main")) == (k in Do) or bad.append(("GATE", n))
    if any(sum((c[0]+a, c[1]+b) in W.E for a, b in D2) != 2 for c in W.E): bad.append(("WALL LINE FORKS",))
    if any(z >= 0 and (x, y) not in W.inside and not any(abs(x-q[0])+abs(y-q[1]) < 20 for q, _ in W.gate.values()) and (x, y) not in W.piers for x, y, z in G): bad.append(("SOMETHING OUTSIDE THE WALL",))
    if any((*c, z) not in G for c in W.E for z in range(WALL) if not any(abs(c[0]-q[0])+abs(c[1]-q[1]) < 9 for q, _ in W.gate.values())): bad.append(("HOLE IN THE WALL",))
    if not any(getattr(l, "walk", 0) for l in P["L"]): bad.append(("NO RAISED WALK",))
    if W.fell > 90: bad.append(("TOO MUCH FELL", W.fell))
    share = {}
    if full and not bad: b2, share = look(W, D0); bad += b2
    return W, bad, depth, main, share, Do, D0
if __name__ == "__main__":
    import sys, time
    for s_ in [int(v) for v in sys.argv[1:] if int(v) > 0] or (1, 2, 3):
        t = time.time(); W, bad, depth, main, share, Do, D0 = test(s_) if '-1' in sys.argv else make(s_); x0, y0, x1, y1 = W.P["box"]; print("SEED", s_, "| throws", W.P["throws"], "|", *(n+" "+"ABC"[W.P["V"][n]] for n in ("LOAD", "MELT", "JOIN")), "| without", W.P["out"], "| walled", max(c[0] for c in W.E)-min(c[0] for c in W.E)+1, "x", max(c[1] for c in W.E)-min(c[1] for c in W.E)+1, "| blocks", len(W.G), "| thrown away", dict(getattr(W, "rejected", {})), "| pipes", W.bridge, W.nopipe, "masts", len(W.mast)-1, "heaps", W.heaps, "wall", W.wall, "senses", len(W.sense), "fell", W.fell, "| flap", W.P["flap"], "| styles", [(l.A, getattr(l, "style", "way"), getattr(l, "walk", "")) for l in W.P["L"]], round(time.time()-t, 1), "s"); print("  FAULTS", len(bad), bad[:8]); print("  steps from outside", depth); print("  share of the next one seen", {f"{a}>{b}": round(v, 2) for (a, b), v in share.items()})
