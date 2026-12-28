# ART-HAULER-PIECES-1: the drawing tools. Every call that draws steel also adds its solid (s.col, convex parts), so the two cannot drift apart.
# Metres. x = along the aircraft (front to -x), z = 0 is the snow line, DECK is the floor he walks on. BOT = the hull's own bottom, under the snow.
import math, random
from mathutils import Vector as V, Matrix, noise
PL, TR, IN, TI, CL = range(5)                              # plate outside, trim outside, plate inside, trim inside, cloth
DECK, BOT, T = .12, -.78, .16                              # floor height, hull bottom, wall thickness
STEEL, RUST, PALE, GLASS, SOOT, PAINT = (.60, .63, .68), (.62, .42, .30), (1., .97, .90), (.05, .06, .07), (.10, .10, .105), (.42, .47, .50)
class Shape:
    def __init__(s, seed=1): s.v, s.F, s.uv, s.mi, s.c, s.col, s.soot, s.r = [], [], [], [], [], [], [], random.Random(seed); s.indoor = False
    def dirt(s, p, tint, inside):
        """the colour at a corner: tint x blotches x soot from the fires x wet dirt low down"""
        n = noise.noise(p*.55+V((3.1, 7.7, 1.3))); m = noise.noise(p*1.7); k = 1+.28*n+.14*m; k *= .66+.34*min(1, max(0, (p.z+.2)/1.1)) if not inside else .80+.20*min(1, max(0, p.z/1.0)); b = max(0., noise.noise(p*.8+V((9., 2., 4.))))*.5
        c = V(tint)*k; c = c.lerp(V((c.x*1.05, c.y*.80, c.z*.62)), b)
        f = max([0.]+[q*min(1., max(0., 1.25-(p-V(a)).length/r+.25*n)) for a, r, q in s.soot]); return [max(.02, min(1., q)) for q in c.lerp(V(SOOT), min(.88, f))]
    def face(s, pts, uv, m=PL, away=None, tint=STEEL, inside=False):
        """away = a point the face looks away from"""
        pts = [V(p) for p in pts]; o = []; m = TI if m == TR and (inside or s.indoor) else m
        for p, u in zip(pts, uv):
            if not o or (p-o[-1][0]).length > 1e-4: o.append((p, u))
        if len(o) > 1 and (o[0][0]-o[-1][0]).length < 1e-4: o.pop()
        if len(o) < 3: return
        if tint is GLASS: o = [(p, (.52+u[0]*.004, .75+u[1]*.004)) for p, u in o]          # one plain spot of the picture: no bolts on glass
        pts, uv = zip(*o); n = V()
        for a, b in zip(pts, pts[1:]+pts[:1]): n += V(a).cross(V(b))
        if n.length < 1e-6: return
        if away is not None and n.dot(sum(pts, V())/len(pts)-V(away)) < 0: pts, uv = pts[::-1], uv[::-1]
        i = len(s.v); s.v += pts; s.F.append(tuple(range(i, i+len(pts)))); s.uv.append([(a/2, b/2) for a, b in uv]); s.mi.append(m); s.c.append([s.dirt(p, tint, inside) for p in pts])
    def flat(s, pts, m=PL, away=None, tint=STEEL, k=1., inside=False, o=(0, 0)):
        """k = 2 lays the picture at half size: 128 px/m for the small things"""
        pts = [V(p) for p in pts]; a = (pts[1]-pts[0]).normalized(); n = V()
        for p, q in zip(pts, pts[1:]+pts[:1]): n += p.cross(q)
        b = n.normalized().cross(a); s.face(pts, [((p-pts[0]).dot(a)*k+pts[0].x*.37+o[0], (p-pts[0]).dot(b)*k+pts[0].z*.31+o[1]) for p in pts], m, away, tint, inside)
    def solid(s, pts): s.col.append([V(p) for p in pts])
    def beam(s, a, b, w, h=None, m=TR, k=1., tint=STEEL, solid=True, ends=(1, 1), uvk=1., up=None):
        a, b = V(a), V(b); h = h or w; d = (b-a).normalized(); up = V(up) if up else V((0, 0, 1)) if abs(d.z) < .95 else V((1, 0, 0)); x = d.cross(up).normalized(); y = x.cross(d); mid = (a+b)/2
        R = [[c+x*p*w/2*q+y*r*h/2*q for p, r in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for c, q in ((a, 1), (b, k))]
        for i in range(4): j = (i+1) % 4; s.flat([R[0][i], R[1][i], R[1][j], R[0][j]], m, mid, tint, uvk)
        for e, q in zip(ends, R): s.flat(q, m, mid, tint, uvk) if e else 0
        if solid: s.solid(R[0]+R[1])
    def box(s, a, b, m=TR, tint=STEEL, solid=True, k=2., skip=(), inside=False, turn=0.):
        """skip: faces left out because they lie on something: 0 under, 1 top, 2 -y, 3 +x, 4 +y, 5 -x"""
        (x0, y0, z0), (x1, y1, z1) = [[f(p, q) for p, q in zip(a, b)] for f in (min, max)]; c = V((x0+x1, y0+y1, z0+z1))/2; Q = Matrix.Rotation(math.radians(turn), 3, "Z"); v = [c+Q @ (V((x, y, z))-c) for z in (z0, z1) for x, y in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))]
        for i, q in enumerate(((0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7))):
            if i not in skip: s.flat([v[t] for t in q], m, c, tint, k, inside)
        if solid: s.solid(v)
    def loft(s, rings, m=PL, caps=(True, True), tint=STEEL, solid=True, k=1.):
        n = len(rings[0]); per = [0.]
        for i in range(n): per.append(per[-1]+(max(rings, key=lambda r: (r[0]-r[n//2]).length)[(i+1) % n]-max(rings, key=lambda r: (r[0]-r[n//2]).length)[i]).length)
        C = [sum(r, V())/n for r in rings]; al = [0.]
        for a, b in zip(C, C[1:]): al.append(al[-1]+(b-a).length)
        for t, (A, B) in enumerate(zip(rings, rings[1:])):
            mid = (C[t]+C[t+1])/2
            for i in range(n): j = (i+1) % n; s.face([A[i], B[i], B[j], A[j]], [(al[t]*k, per[i]*k), (al[t+1]*k, per[i]*k), (al[t+1]*k, per[i+1]*k), (al[t]*k, per[i+1]*k)], m, mid, tint)
            if solid: s.solid(A+B)
        if caps[0]: s.flat(rings[0], m, C[1], tint, k)
        if caps[1]: s.flat(rings[-1], m, C[-2], tint, k)
    def spike(s, a, b, tip, th, m=PL, tint=SOOT):
        """a torn strip of skin: from the edge a-b to a narrower, crooked end"""
        a, b, tip = V(a), V(b), V(tip); n = (b-a).cross(tip-a).normalized()*th/2; f = s.r.uniform(.25, .6); g = s.r.uniform(0, 1-f); k = (tip-a.lerp(b, .5)); e, h = a.lerp(b, g)+k*s.r.uniform(.72, .9), a.lerp(b, g+f)+k; q = [a-n, b-n, b+n, a+n]; t = [e-n*.6, h-n*.6, h+n*.6, e+n*.6]; c = (a+b+e+h)/4
        for i in range(4): j = (i+1) % 4; s.flat([q[i], q[j], t[j], t[i]], m, c, tint)
        s.flat(t, m, c, tint); s.solid(q+t)
def octa(x, w, h, z, c=.9, y=0.):
    c = min(c, w*.3, h*.3); return [V((x, y+a, z+b)) for a, b in ((-w/2+c, 0), (w/2-c, 0), (w/2, c), (w/2, h-c), (w/2-c, h), (-w/2+c, h), (-w/2, h-c), (-w/2, c))]
def clip(P, ax, v, keep):
    """cut a convex outline by a plane across axis ax; keep = -1 below, 1 above"""
    o = []; f = lambda p: (p[ax]-v)*keep
    for a, b in zip(P, P[1:]+P[:1]):
        if f(a) >= 0: o.append(a)
        if f(a)*f(b) < 0: o.append(a.lerp(b, f(a)/(f(a)-f(b))))
    return o
COLS = [0, 1, "D", 2, 2.35, 2.7, 3, 3.5, 4, 4.5, 5, 5.5, 6, 6.3, 6.65, 7, "E"]; NC = 17
GROUP = [[2], [3, 4, 5], [6, 7], [8, 9], [10, 11], [12, 13, 14], [15]]          # the skin cells that lie on one flat side
class Hull:
    """a torn hull. table = [(x, width, height, lift)], rows = the x of each ring; gone = {(row, column cell)}; move = {(ring, column): (dx, ds)}; f, b = how far each column's front and back end sticks out"""
    def __init__(s, sh, table, rows, gone=(), move={}, f={}, b={}, inner=(0, None)):
        s.s, s.table, s.rows, s.gone = sh, table, rows, set(gone); n = len(rows)-1; s.n = n; s.in0, s.in1 = inner[0], n if inner[1] is None else inner[1]; s.par = {}
        for j, x in enumerate(rows):
            for i, c in enumerate(COLS): dx, ds = move.get((j, c), (0, 0)); dx += -f.get(c, 0) if j == 0 else b.get(c, 0) if j == n else 0; s.par[j, i] = (x+dx, c if ds == 0 else c+ds)
    def sec(s, x):
        t = s.table; x_ = min(max(x, t[0][0]), t[-1][0]); k = next(k for k in range(len(t)-1) if x_ <= t[k+1][0]); f = (x_-t[k][0])/(t[k+1][0]-t[k][0]); w, h, z = [a+(b-a)*f for a, b in zip(t[k][1:], t[k+1][1:])]; return w, h, z+BOT, min(1.17, w*.3, h*.3)
    def P(s, x, c, d=0.):
        w, h, z, k = s.sec(x); w, h, z, k = w-2*d, h-2*d, z+d, k-.586*d; O = [(-w/2+k, 0), (w/2-k, 0), (w/2, k), (w/2, h-k), (w/2-k, h), (-w/2+k, h), (-w/2, h-k), (-w/2, k)]
        if c in ("D", "E"): t = min(1, max(0, (DECK-z)/k)); c = 1+t if c == "D" else 8-t
        i = int(math.floor(c)); f = c-i; a, b = O[i % 8], O[(i+1) % 8]; return V((x, a[0]+(b[0]-a[0])*f, z+a[1]+(b[1]-a[1])*f))
    def N(s, j, i, d=0.): return s.P(*s.par[j, i], d)
    def axis(s, x): w, h, z, k = s.sec(x); return V((x, 0, max(z+h/2, DECK+.5)))
    def have(s, j, i): return 0 <= j < s.n and (j, i % NC) not in s.gone
    def inn(s, j): return s.in0 <= j < s.in1
    def build(s, tint=STEEL, tintin=PAINT, skins=True):
        S = s.s; Pm = [0.]; ref = max(s.table, key=lambda t: t[1])[0]; q = [s.P(ref, c) for c in COLS]
        for i in range(NC): Pm.append(Pm[-1]+(q[(i+1) % NC]-q[i]).length)
        s.per = Pm
        for j in range(s.n):
            for i in range(NC):
                if not s.have(j, i): continue
                i2 = (i+1) % NC; Q = ((j, i), (j, i2), (j+1, i2), (j+1, i)); u = [(s.par[a][0], Pm[i] if a[1] == i else Pm[i+1]) for a in Q]; o = [s.N(*a) for a in Q]; c = s.axis((o[0].x+o[2].x)/2); S.face(o, u, PL, c, tint)
                if i in (0, 1, 16) or not s.inn(j): continue
                n = [s.N(*a, T) for a in Q]; q_ = sum(n, V())/4; S.face(n, u, IN, q_+(q_-c), tintin, True); mid = (sum(o, V())+sum(n, V()))/8
                for a, b, ok in ((0, 3, s.have(j, i-1)), (1, 2, s.have(j, i+1)), (0, 1, s.have(j-1, i)), (3, 2, s.have(j+1, i))):
                    if not ok: L = (o[a]-o[b]).length; S.face([o[a], o[b], n[b], n[a]], [(0, .30), (L, .30), (L, .42), (0, .42)], TR, mid, SOOT)
        # the floor, and under it the closed belly
        for j in range(s.in0, s.in1): a, b, c, d = s.N(j, 16, T), s.N(j, 2, T), s.N(j+1, 2, T), s.N(j+1, 16, T); S.face([a, b, c, d], [(p.x+.5, p.y) for p in (a, b, c, d)], IN, V((a.x, 0, -9)), (.50, .50, .50), True)
        for j in range(s.in0, s.in1):                       # the deck's bare edge where the wall is gone
            for i, k in ((2, 2), (16, 15)):
                if not s.have(j, k): a, b = s.N(j, i), s.N(j+1, i); L = (a-b).length; S.face([a, b, s.N(j+1, i, T), s.N(j, i, T)], [(0, .30), (L, .30), (L, .42), (0, .42)], TR, V((a.x, 0, -9)), SOOT)
        for j, e in ((0, 1), (s.n, -1)):
            if (s.in0 <= j <= s.in1): S.flat([s.N(j, 16), s.N(j, 0), s.N(j, 1), s.N(j, 2), s.N(j, 2, T), s.N(j, 16, T)], TR, s.axis(s.par[j, 0][0])+V((e, 0, 0)), SOOT)
            else: S.flat([s.N(j, i) for i in range(NC)], PL, s.axis(s.par[j, 0][0])+V((e, 0, 0)), tint)
        s.solids()
    def along(s, j, i):
        """how far round the hull a corner lies, its shift counted"""
        c, d = COLS[i], s.par[j, i][1]
        if c == d: return s.per[i]
        k = i+1 if d > c else i-1; u = lambda q: {"D": 1.77, "E": 7.23}.get(COLS[q], COLS[q]); return s.per[i]+(s.per[k]-s.per[i])*(d-c)/(u(k)-u(i))
    def const(s, a, b): return max(abs(p-q) for p, q in zip(s.sec(a), s.sec(b))) < .003
    def solids(s):
        S = s.s; run = None
        for j in range(s.n+1):                              # the floor block, one for each straight run
            if j < s.n and s.inn(j):
                if run is not None and s.const(s.rows[run], s.rows[j+1]) and s.const(s.rows[j], s.rows[j+1]): continue
                if run is not None: s.belly(run, j)
                run = j
            elif run is not None: s.belly(run, j); run = None
            if j < s.n and not s.inn(j): S.solid([s.N(k, i) for k in (j, j+1) for i in range(NC)])
        for g in GROUP:
            A = [[(j, i), (j, i+1), (j+1, i+1), (j+1, i)] for j in range(s.in0, s.in1) for i in g if s.have(j, i)]; A = [[(k, i % NC) for k, i in a] for a in A]; m = lambda a: V((s.par[a][0], s.along(*a))); A = [(hull2([(m(a), a) for a in q]), {q[0][0]}) for q in A]
            while True:                                     # join neighbours while the joined outline covers no hole
                best = None
                for x in range(len(A)):
                    for y in range(x+1, len(A)):
                        (p, jp), (q, jq) = A[x], A[y]; js = jp | jq
                        if len({a for _, a in p} & {a for _, a in q}) < 2 or not all(s.const(s.rows[min(js)], s.rows[k]) for k in range(min(js), max(js)+2)) and len(js) > 1: continue
                        h = hull2(p+q); ex = area(h)-area(p)-area(q); lim = .012 if g[0] in (2, 3, 12, 15) else .10
                        if ex < lim and (best is None or ex < best[0]): best = (ex, x, y, h, js)
                if not best: break
                _, x, y, h, js = best; A = [a for k, a in enumerate(A) if k not in (x, y)]+[(h, js)]
            for h, _ in A: S.solid([s.N(*a, d) for _, a in h for d in (0, T)])
    def belly(s, a, b): s.s.solid([s.N(k, i, d) for k in (a, b) for i, d in ((16, 0), (0, 0), (1, 0), (2, 0), (16, T), (2, T))])
    def band(s, x, wd, d0, d1, cs, m=TR, tint=STEEL, inside=False):
        """a frame on the skin, mitred at the corners. cs = its columns, in order; d0 on the skin, d1 the raised face"""
        S = s.s; A, B = x-wd/2, x+wd/2; e = .012 if inside else -.012
        for c0, c1 in zip(cs, cs[1:]):
            p = [s.P(A, c0, d1), s.P(B, c0, d1), s.P(B, c1, d1), s.P(A, c1, d1)]; g = [s.P(A, c0, d0), s.P(B, c0, d0), s.P(B, c1, d0), s.P(A, c1, d0)]; m_ = sum(g, V())/4; L = (p[0]-p[3]).length; S.face(p, [(0, .02), (0, .02+wd), (L, .02+wd), (L, .02)], m, m_, tint, inside)
            for i, j in ((0, 3), (1, 2)): S.face([p[i], p[j], g[j], g[i]], [(0, .3), (L, .3), (L, .36), (0, .36)], m, (m_+sum(p, V())/4)/2, tint, inside)
        for c, i in ((cs[0], 0), (cs[-1], 1)):
            if inside and c in ("D", "E"): continue
            q = [s.P(A, c, d1), s.P(B, c, d1), s.P(B, c, d0), s.P(A, c, d0)]; S.flat(q, m, s.P(x, cs[1] if i == 0 else cs[-2], d0), tint, 1, inside)
    def pad(s, x0, x1, c0, c1, d0, d1, m=TR, tint=STEEL, inside=False, k=1.):
        """a plate, a pane or a strip lying on one flat side of the hull"""
        g, p = [[s.P(x, c, d) for x, c in ((x0, c0), (x1, c0), (x1, c1), (x0, c1))] for d in (d0, d1)]; S = s.s; m_ = sum(g, V())/4; S.flat(p, m, m_, tint, k, inside)
        for i in range(4): j = (i+1) % 4; S.flat([p[i], p[j], g[j], g[i]], TR, (m_+sum(p, V())/4)/2, tint, k, inside)
    def rags(s, end, cells, L=(.35, 1.), curl=.35):
        """bent strips of skin on a torn end, only over his head"""
        S = s.s; j = 0 if end < 0 else s.n
        for i in cells:
            a, b = s.N(j, i, T*.4), s.N(j, (i+1) % NC, T*.4); f, g = S.r.uniform(.0, .22), S.r.uniform(.70, 1.); p, q = a.lerp(b, f), a.lerp(b, g); m = (p+q)/2; o = m-s.axis(m.x); o.x = 0; S.spike(p, q, m+V((end*S.r.uniform(*L), 0, 0))+o.normalized()*S.r.uniform(-.2, 1)*curl, .05)
    def wall(s, x, th, door=None, tint=PAINT, solid_only=False):
        """a wall across the hull; door = (y0, y1, height over the floor)"""
        S = s.s; O = [s.P(x, c, T) for c in ("E", "D", 2, 3, 4, 5, 6, 7)]; parts = [O]; z = lambda P: [V((p.x+th, p.y, p.z)) for p in P]
        if door: y0, y1, h = door; h += DECK; parts = [clip(O, 1, y0, -1), clip(O, 1, y1, 1), clip(clip(clip(O, 1, y0, 1), 1, y1, -1), 2, h, 1)]
        c = V((x+th/2, 0, 2))
        for P in parts:
            uv = [(p.y+3, p.z) for p in P]; S.face(P, uv, IN, V((x+9, 0, 2)), tint, True); S.face(z(P), uv, IN, V((x-9, 0, 2)), tint, True); S.solid(P+z(P))
        if door:
            for a, b, aw in (((y0, DECK), (y0, h), y0-1), ((y1, DECK), (y1, h), y1+1), ((y0, h), (y1, h), None)): S.flat([(x, *a), (x+th, *a), (x+th, *b), (x, *b)], TR, (x+th/2, aw, 1) if aw is not None else (x+th/2, (y0+y1)/2, 9), RUST)
def hull2(P):
    """convex outline of [(point, name)]"""
    P = sorted({(round(p.x, 5), round(p.y, 5)): (p, a) for p, a in P}.values(), key=lambda q: (q[0].x, q[0].y)); X = lambda o, a, b: (a[0].x-o[0].x)*(b[0].y-o[0].y)-(a[0].y-o[0].y)*(b[0].x-o[0].x)
    def half(Q):
        h = []
        for q in Q:
            while len(h) > 1 and X(h[-2], h[-1], q) <= 1e-6: h.pop()
            h.append(q)
        return h[:-1]
    return half(P)+half(P[::-1])
def area(P): return abs(sum(a[0].x*b[0].y-b[0].x*a[0].y for a, b in zip(P, P[1:]+P[:1])))/2
def blade(s, a, b, n, m=PL, tint=STEEL, tips=(True, True), jag=None, root=None):
    """a wing or a fin from section a to b = (front edge, chord, thickness); jag = the torn end b, one length for each of its 7 corners"""
    n = V(n).normalized(); sec = lambda q: [V(q[0])+V((q[1]*f, 0, 0))+n*q[2]*g for f, g in ((0, 0), (.12, -.38), (.45, -.42), (1, -.02), (1, .02), (.45, .58), (.12, .48))]; A, B = sec(a), sec(b); d = (V(b[0])-V(a[0])); d.x = 0; d.normalize()
    if root: [setattr(p, "z", root(p.x)) for p in A]
    if jag: jag = [jag[i] for i in (0, 1, 2, 3, 3, 2, 1)]; B = [p+d*j for p, j in zip(B, jag)]
    c = (sum(A, V())+sum(B, V()))/14; L = (B[0]-A[0]).length
    for i in range(7): j = (i+1) % 7; w = (A[i]-A[j]).length; s.face([A[i], A[j], B[j], B[i]], [(A[i].x, 0), (A[j].x, 0), (B[j].x, L), (B[i].x, L)], m, c, tint) if w > .02 else 0
    if tips[0]: s.flat(A, m, c, tint)
    for q in ((0, 1, 6), (1, 2, 5, 6), (2, 3, 4, 5)) if jag else ():          # a torn end: three strips, each straight, so that each is a convex solid
        s.solid([p[i] for p in (A, B) for i in q]); s.flat([B[i] for i in q], TR, sum((B[i] for i in q), V())/len(q)-d*9, SOOT) if tips[1] else 0
    if not jag: s.solid(A+B); s.flat(B, m, c, tint) if tips[1] else 0
    return A, B
