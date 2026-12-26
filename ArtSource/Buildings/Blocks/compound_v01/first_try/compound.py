# ART-COMPOUND-1, part 2: the daughter laid by rule from a seed. Plain Python: python -B compound.py [seed ...] tests them.
# PLAN: a random walk of rectangles, thrown again until it fits. BUILD: the rectangles become blocks. The rules in words are on the page, reports/art/art-compound-1/ART-COMPOUND-1.md
import random, math; from stations import *; from collections import deque, Counter
CHAIN = ("ORE", "CRUSH", "FURN", "POUR", "PRESS", "COOL", "ASSEM", "STORE", "DOCK"); HOT = {("FURN", "POUR"), ("POUR", "PRESS")}
KINDS = {("ORE", "CRUSH"): "way", ("CRUSH", "FURN"): "yard", ("FURN", "POUR"): "yard", ("POUR", "PRESS"): "yard", ("PRESS", "COOL"): "way", ("COOL", "ASSEM"): "way", ("ASSEM", "STORE"): "yard", ("STORE", "DOCK"): "way", ("PRESS", "HEART"): "yard", ("FURN", "PUMP"): "way"}
hit = lambda a, b, m=0: a[0]-m <= b[2] and b[0]-m <= a[2] and a[1]-m <= b[3] and b[1]-m <= a[3]              # rectangles x0, y0, x1, y1, both ends in
class Link:                                                              # from side h of A to B. l runs along h from A's wall to B's, u runs across it
    def __init__(s, A, B, h, L, ua, ub, base, kind): s.A, s.B, s.h, s.L, s.ua, s.ub, s.base, s.kind = A, B, h, L, ua, ub, base, kind; s.g = 1 if ub > ua else -1
    def cell(s, l, u): dx, dy = D2[s.h]; v = s.base+(l+1)*(dx+dy); return (v, u) if dx else (u, v)
    def rect(s): a, b = s.cell(0, s.u0), s.cell(s.L-1, s.u1); return (min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1]))
def span(r, h): return (r[1], r[3]) if D2[h][0] else (r[0], r[2])
def edge(r, h): return (r[2], r[3], r[0], r[1])[h]
def plan(seed, first=0):
    for t in range(first, first+6000):
        R = random.Random(seed*100003+t); S = {}; L = []; ok = True; side = {}
        def turn_of(n, h): return dict(ORE=h, DOCK=(h-1) % 4).get(n, (h+R.choice((0, 1))) % 4)               # ORE takes the rail in at its back; the dock is entered through its one wall
        def free(q, but, m): return all(k in but or not hit(S[k][0], q, m) for k in S) and all(not hit(l.rect(), q, 2) for l in L if not {l.A, l.B} & but) 
        def hang(a, b, h):                                               # put station b beside station a, on side h
            r = S[a][0]; e = edge(r, h); lo, hi = span(r, h); i = INSET.get(a, 5)
            if hi-lo < 2*i: return False
            ua = R.randint(lo+i, hi-i); kind = KINDS[a, b]; ln = R.randint(16, 24) if kind == "yard" else R.randint(11, 20); g = R.choice((-1, 1)); ub = ua+g*(R.randint(9, 17) if kind == "yard" else R.randint(7, 16))
            tr = turn_of(b, h); w, d = SIZE[b]; W, D_ = (w, d) if tr % 2 == 0 else (d, w); ac = D_ if D2[h][0] else W; dp = W if D2[h][0] else D_; i = INSET.get(b, 5)
            if ac < 2*i+1: return False
            o = ub-R.randint(i, ac-1-i); s_ = sum(D2[h]); n0 = e+s_*(ln+1); n1 = n0+s_*(dp-1); n0, n1 = min(n0, n1), max(n0, n1); q = (n0, o, n1, o+ac-1) if D2[h][0] else (o, n0, o+ac-1, n1)
            l = Link(a, b, h, ln, ua, ub, e, kind)
            if kind == "yard": l.pocket = R.randint(7, 12); l.far = R.randint(6, 8)
            else: l.pocket = l.far = 2
            us = (ua-g*l.pocket, ub+g*l.far); l.u0, l.u1 = min(us), max(us); c = l.rect()
            if not free(q, {b}, 6) or not all(k in (a, b) or not hit(S[k][0], c, 2) for k in S) or any(hit(x.rect(), c, 2) for x in L) or any(hit(x.rect(), q, 3) for x in L): return False
            l.R = R.random(); S[b] = (q, tr); L.append(l); side.setdefault(a, []).append(h); side.setdefault(b, []).append((h+2) % 4); return True
        w, d = SIZE["ORE"]; S["ORE"] = ((0, 0, w-1, d-1), 0); h = 0; side["ORE"] = [2]
        for a, b in zip(CHAIN, CHAIN[1:]):
            back = side[a]; C = [k for k in range(4) if k not in back]; R.shuffle(C)
            if not any(hang(a, b, k) for k in C for _ in range(3)): ok = False; break
        if not ok: continue
        for a, b in (("PRESS", "HEART"), ("FURN", "PUMP")):
            C = [k for k in range(4) if k not in side[a]]; R.shuffle(C)
            if not any(hang(a, b, k) for k in C for _ in range(12)): ok = False; break
        if not ok: continue
        B = [q for q, _ in S.values()]+[l.rect() for l in L]; x0, y0, x1, y1 = min(b[0] for b in B), min(b[1] for b in B), max(b[2] for b in B), max(b[3] for b in B); W, D = x1-x0+1, y1-y0+1
        if max(W, D) > 205 or min(W, D) < 105: continue
        rail = (x0-40, 3, -1, 5); r, tr = S["DOCK"]; out = None
        if any(hit(b, rail, 3) for b in B[1:]): continue
        for s_ in R.sample((0, 1), 2):                                   # the rail out of the dock: whichever of its two ends looks out on open ground
            hh = (tr+2*s_) % 4; f = World(); p = f.at(r[0], r[1], *SIZE["DOCK"], tr); a, b = p.cell(-1 if s_ else 37, 1, 0), p.cell(-160 if s_ else 196, 3, 0); q = (min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1]))
            if not any(hit(b, q, 3) for k, b in enumerate(B) if b != r) and not hit(q, rail, 4): out = (hh, q); break
        if not out: continue
        return dict(seed=seed, throws=t+1, S=S, L=L, box=(x0, y0, x1, y1), out=out, R=R)
    raise SystemExit(f"seed {seed}: nothing fits")
def door(W, S, n, h, u):                                                 # 3 x 3 m, square, with cast jambs and a cast head
    r, tr = S[n]; e = edge(r, h); f = lambda a: (e, a) if D2[h][0] else (a, e)
    for a in ran(u-1, u+1): [W.G.pop((*f(a), z), None) for z in range(3)]
    for a in ran(u-2, u+2): W.G[(*f(a), 3)] = ("Cast", 0)
    for a in (u-2, u+2): [W.G.__setitem__((*f(a), z), ("Cast", 0)) for z in range(3)]
    for a in (u-3, u+3): [W.G.__setitem__((*f(a), z), ("Block", 0)) for z in range(3) if W.G.get((*f(a), z), (0,))[0] == "Slot"]
def build(seed, first=0):
    P = plan(seed, first); W = World(); W.P = P; S, L, R = P["S"], P["L"], P["R"]; G = W.G; W.name = {}; W.route = {}; W.covered = []
    for n, (r, tr) in S.items(): p = W.at(r[0], r[1], *SIZE[n], tr); p.name = n; KIND[n](p); W.name[n] = r
    W.doors = []; W.open = []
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
            for c in path[1:-1]: put(f(*c), -1, "Grate", "dark", True)
        else:                                                            # A YARD: open sky, a wall round it, and one mass across the middle that hides the far door. The way round it is at the far end
            m = n//2; far = ub+g*(l.far-1); near = ua-g*(l.pocket-1); gap = ub+g*2; h = 5
            for a in range(n):
                for u in (lo, hi): [put(f(a, u), z, "Cast" if a % 6 == 3 else "Block") for z in range(4 if a % 6 != 3 else 5)]
            for a in (0, n-1):
                for u in range(lo, hi+1):
                    x = f(a-1 if a == 0 else a+1, u)
                    if (*x, 0) not in G and (*x, 1) not in G and not (a == 0 and abs(u-ua) < 2 or a == n-1 and abs(u-ub) < 2): [put(f(a, u), z, "Block") for z in range(4)]
            style = ("walk", "duct", "wall")[int(l.R*3)] if l.pocket >= 9 else ("duct", "wall")[int(l.R*2)]; l.style = style; U = [u for u in range(min(near-g, ub+g), max(near-g, ub+g)+1) if u not in (lo, hi)]
            for u in U:
                k = (u-ua)*g; [put(f(a, u), z, "Cast" if k % 5 == 0 else "Block") for a in (m, m+1) for z in range(h if style != "walk" else 4)]
                if style == "duct": [put(f(a, u), h, "CastSlope", (z_, neg(hh) if a == m+1 else hh)) for a in (m, m+1)]
                if style == "wall" and k % 5 == 0: [put(f(m-1, u), z, "Cast") for z in range(3)]; put(f(m-1, u), 3, "CastSlope", (z_, hh))
            if style == "walk":                                          # A RAISED WALK: up a stair, along the top of the mass, over the yard's wall and down outside it. The side path
                top = 4; e0 = near; st = [near+g*k for k in range(5, 1, -1)]   # the stair climbs toward the yard's side wall
                for k, u in enumerate(st): [put(f(a, u), k, "Stair", neg(uu), True) or [put(f(a, u), z, "Block", 0, True) for z in range(k)] for a in (m-1, m-2)]
                for u in (near+g, near): [put(f(a, u), z, "Block", 0, True) for a in (m-1, m-2) for z in range(4)]
                over = [near-g*k for k in range(1, 5)]
                free_out = all((*f(a, u), 0) not in G for a in (m, m+1) for u in [near-g*k for k in range(2, 11)]); l.walk = "over" if free_out else "lookout"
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
            if l.R*7 % 1 < .6 and "HEART" not in (l.A, l.B) and "PRESS" not in (l.A, l.B) and style != "walk":                 # a side door: the yard's wall has fallen, the back lots lie behind it
                q = [a for a in ran(2, m-3)]; u = near-g; [G.pop((*f(a, u), z), None) for a in q[:4] for z in range(6)]; put(f(q[0], u), 0, "Rubble"); W.open.append((l, "fallen side"))
    outer(W, R); pipes(W, R); slag(W, R)
    W.fell = 0
    while True:                                                          # the game's own rule: what hangs out more than 3 cells falls
        F = reach(G); o = [k for k in G if F.get(k, 99) > 3]; W.fell += len(o)
        if not o: break
        for k in o: del G[k]
    for (x, y, z) in list(G):
        if z >= 0: W.floor.add((x, y))
    return W
def outer(W, R):                                                         # the outer wall: round everything, 6 cells off. Broken in places; the rails go through it
    P = W.P; N = set(); 
    for q in [r for r, _ in P["S"].values()]+[l.rect() for l in P["L"]]: N |= {(x, y) for x in ran(q[0]-7, q[2]+7) for y in ran(q[1]-7, q[3]+7)}
    x0, y0, x1, y1 = P["box"]; grow = {(x+a, y) for x, y in N for a in ran(-9, 9)}; grow = {(x, y+a) for x, y in grow for a in ran(-9, 9)}; inn = lambda c: c in grow
    keep = {(x, y) for x, y in grow if all((x+a, y) in grow for a in (-9, 9, -5, 5))}; keep = {(x, y) for x, y in keep if all((x, y+a) in keep for a in (-9, 9, -5, 5))}|N; x0, y0, x1, y1 = min(c[0] for c in keep)-1, min(c[1] for c in keep)-1, max(c[0] for c in keep)+1, max(c[1] for c in keep)+1; out = {(x0, y0)}; Q = [(x0, y0)]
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
    rail = [(-60, 2, 0, 6), P["out"][1]]; W.wall = 0; W.gone = 0; W.breach = []
    for run in runs:
        i = 0
        while i < len(run):
            n = R.randint(9, 17); part = run[i:i+n]; i += n; k = R.random(); state = "gone" if k < .16 else "low" if k < .34 else "whole"
            if state == "gone": W.breach.append(part[len(part)//2])
            for j, c in enumerate(part):
                if any(hit((*c, *c), q, 1) for q in rail): continue
                h = 5 if state == "whole" else max(0, min(5, min(j, len(part)-1-j)-(1 if state == "gone" else -1)+R.randint(-1, 1))) if state == "gone" else R.choice((2, 3, 3, 4)); h = max(0, h) if state != "gone" or 2 < j < len(part)-3 or True else h
                if state == "gone": h = max(0, 3-min(j, len(part)-1-j))
                for z in range(h): W.G[(*c, z)] = ("Cast" if j % 6 == 0 else "Block", 0)
                if state == "whole" and j % 6 == 0: W.G[(*c, 5)] = ("Cast", 0)
                W.wall += h > 0; W.gone += h == 0
                if state != "whole":
                    for a, b in D2:
                        q = (c[0]+a, c[1]+b, 0)
                        if R.random() < .35 and q not in W.G and (q[0], q[1], -1) not in W.G: W.G[q] = ("Rubble", 0)
def pipes(W, R):                                                         # the pipe bridge: the heart feeds the furnace, the press and the pump house. Follow the pipes and you find it
    G = W.G; S = W.P["S"]; hr = S["HEART"][0]; c = ((hr[0]+hr[2])//2, (hr[1]+hr[3])//2); W.bridge = 0; W.nopipe = []; W.why = Counter(); z = 14
    busy = {(x, y) for r, n in ((S[n][0], n) for n in ("CRUSH", "FURN", "PRESS")) for x in ran(r[0]-3, r[2]+3) for y in ran(r[1]-3, r[3]+3)}
    walk = {(l.cell(a+i, b+j)) for l in W.P["L"] for a, b in W.route[l.A, l.B] for i in ran(-1, 1) for j in ran(-1, 1)}
    walk |= {(x+dx*k+i*abs(dy), y+dy*k+i*abs(dx)) for a, b, h, (x, y), l in W.doors for dx, dy in (D2[(h+2) % 4],) for k in range(6) for i in ran(-1, 1)}
    for n in ("PRESS", "FURN", "PUMP"):
        r = S[n][0]; best = None; m_ = ((r[0]+r[2])//2, (r[1]+r[3])//2)
        go = lambda a, b: range(a, b+(1 if b >= a else -1), 1 if b >= a else -1)
        for way in (0, 1):
          for e in (0, -3, 3, -2, 2) if n == 'PRESS' else (0,):
            t = (m_[0]+e, m_[1]) if way == 0 else (m_[0], m_[1]+e)
            for o in range(-5, 6):                                       # up to 110 routes with one corner; the one that needs no long reach, then the shortest, is taken
                a = (c[0], c[1]+o) if way == 0 else (c[0]+o, c[1]); C = [(x, a[1]) for x in go(a[0], t[0])]+[(t[0], y) for y in go(a[1], t[1])] if way == 0 else [(a[0], y) for y in go(a[1], t[1])]+[(x, t[1]) for x in go(a[0], t[0])]
                C = list(dict.fromkeys(q for q in C if (*q, z) not in G and not (hr[0]+12 <= q[0] <= hr[2]-12 and hr[1]+12 <= q[1] <= hr[3]-12)))
                W.why['all'] += 1; W.why['short'] += len(C) < 4; W.why['busy'] += any(q in busy and not (r[0]-3 <= q[0] <= r[2]+3 and r[1]-3 <= q[1] <= r[3]+3) for q in C); W.why['z'] += any((*q, z+1) in G for q in C)
                if len(C) < 4 or any(q in busy and not (r[0]-3 <= q[0] <= r[2]+3 and r[1]-3 <= q[1] <= r[3]+3) for q in C) or any((*q, z) in G or (*q, z+1) in G for q in C): continue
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
        for q, y in best[2]: [G.__setitem__((*q, v), ("Cast", 0)) for v in range(y+1, z)]
        t = best[3]; top = max(k[2] for k in G if k[:2] == t and k[2] != z)
        for v in range(top+1, z): G[(*t, v)] = ("Pipe", 0)
        W.bridge += len(best[1])
def slag(W, R):                                                          # heaps and dead ends in the back lots: only where nothing is, never on a way through
    G = W.G; I = sorted(W.inside); W.heaps = 0
    block = set(W.route) and {l.cell(a+i, b+j) for l in W.P["L"] for a, b in W.route[l.A, l.B] for i in ran(-2, 2) for j in ran(-2, 2)}; rail = [(-60, 1, 0, 7), W.P["out"][1]]
    for _ in range(900):
        if W.heaps >= 9: break
        x, y = R.choice(I); a, b = R.randint(3, 6), R.randint(3, 5); C = [(x+i, y+j) for i in ran(-a, a) for j in ran(-b, b) if (i/a)**2+(j/b)**2 <= 1.05]; M_ = [(x+i, y+j) for i in ran(-a-3, a+3) for j in ran(-b-3, b+3)]
        if any(q not in W.inside or q in block or any((*q, z) in G for z in (-1, 0, 1, 3)) or any(hit((*q, *q), t, 1) for t in rail) for q in M_): continue
        W.heaps += 1
        for q in C:
            e = ((q[0]-x)/a)**2+((q[1]-y)/b)**2; [G.__setitem__((*q, z), ("Rubble", 0)) for z in range(3 if e < .22 else 2 if e < .55 else 1)]
# ---------------------------------------------------------------- the tests
SOLID = lambda G, k: k in G
in_ = lambda n, r, k: n != 'HEART' or abs(k[0]-(r[0]+r[2])/2)+abs(k[1]-(r[1]+r[3])/2) < 23      # the heart's cut corners lie outside it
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
    first = 0; W_ = Counter()
    while True:
        T = test(seed, True, first)
        if not T[1]: T[0].rejected = W_; return T
        W_.update(b[0] for b in T[1]); first = T[0].P["throws"]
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
    W = build(seed, first); P = W.P; G = W.G; bad = []; x0, y0, x1, y1 = P["box"]; r = P["S"]["DOCK"][0]; q = P["out"][1]
    rail_in = (x0-12, 4, 0); D0 = walk(W, [rail_in]); D = {}
    for a, b, h, (x, y), l in W.doors:
        for o in (-1, 0, 1):
            if (x+o*abs(D2[h][1]), y+o*abs(D2[h][0]), 0) not in D0: bad.append(("DOOR SHUT", a, b, x, y))
    # depth: from any place outside the wall, or in the back lots, that he can stand on
    outside = [(x, y, 0) for x in ran(x0-13, x1+13) for y in ran(y0-13, y1+13) if (x, y) not in W.inside]; Do = walk(W, outside); depth = {}
    for n, (r, _) in P["S"].items(): c = [Do[k] for k in Do if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3]]; depth[n] = min(c) if c else 9999
    main = {n: min([D0[k] for k in D0 if in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3]] or [9999]) for n, (r, _) in P["S"].items()}
    if max(depth, key=depth.get) != "HEART": bad.append(("HEART NOT DEEPEST", depth))
    far = reach(G); over = [k for k in G if far.get(k, 99) > 3]
    if over: bad.append(("HANGS OUT", len(over), Counter((G[k][0], k[2]) for k in over).most_common(5), over[:3]))
    if len(W.nopipe) > 1: bad.append(('TWO PIPES MISSING', W.nopipe))
    share = {}
    if full: b2, share = look(W, D0); bad += b2
    return W, bad, depth, main, share, Do, D0
if __name__ == "__main__":
    import sys, time
    for s_ in [int(v) for v in sys.argv[1:] if int(v) > 0] or (1, 2, 3):
        t = time.time(); W, bad, depth, main, share, Do, D0 = test(s_) if '-1' in sys.argv else make(s_); x0, y0, x1, y1 = W.P["box"]; print("SEED", s_, "| throws", W.P["throws"], "|", x1-x0+1, "x", y1-y0+1, "| blocks", len(W.G), "| thrown away", dict(getattr(W, "rejected", {})), "| pipes", W.bridge, W.nopipe, "heaps", W.heaps, "wall", W.wall, "gone", W.gone, "| styles", [(l.A, getattr(l, "style", "way"), getattr(l, "walk", "")) for l in W.P["L"]], round(time.time()-t, 1), "s"); print("  FAULTS", len(bad), bad[:8]); print("  steps from outside", depth); print("  share of the next one seen", {f"{a}>{b}": round(v, 2) for (a, b), v in share.items()})
