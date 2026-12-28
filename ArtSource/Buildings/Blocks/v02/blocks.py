# v02: the same blocks as v01, with the gaps closed where a runner, a grate and a mould meet (fit).
# ART-BLOCKS-1, part 1: the block types on the 1 x 1 x 1 m grid. Plain Python, no Blender needed.
# A world is a dict: (x, y, z) -> (type, a). A block looks at its neighbours and takes its own shape, as the game's wall does (GridWall.cs). Level z runs from z to z+1.
import math
X, x_, Y, y_, Z, z_ = (1,0,0), (-1,0,0), (0,1,0), (0,-1,0), (0,0,1), (0,0,-1); D4 = (X, x_, Y, y_); D6 = D4+(Z, z_)
C, S = "PourConcrete", "CastSteel"
POURED = ("Block", "Cast", "Slope", "CastSlope", "Half", "Slot", "Channel", "Grate", "Basin", "Pipe"); BOLTED = ("Sheet", "Cloth", "Slit", "Bags", "Panel"); SHARED = ("Stair", "Rubble")
CUBE = ("Block", "Cast", "Slot", "Channel", "Grate", "Basin"); THIN = ("Sheet", "Cloth", "Slit"); METAL = ("Channel", "Grate", "Basin")
add = lambda p, q: (p[0]+q[0], p[1]+q[1], p[2]+q[2]); neg = lambda d: (-d[0], -d[1], -d[2]); dot = lambda a, b: a[0]*b[0]+a[1]*b[1]+a[2]*b[2]
cross = lambda a, b: (a[1]*b[2]-a[2]*b[1], a[2]*b[0]-a[0]*b[2], a[0]*b[1]-a[1]*b[0])
def covers(b, e):                                                        # does block b fill its whole face on side e
    if not b: return False
    t, a = b
    if t in ("Block", "Cast"): return True
    if t == "Slot": return e != a
    if t in METAL: return e != Z
    if t in ("Slope", "CastSlope"): return e in a if len(a) == 2 else e == a[2]
    if t == "Half": return e == (a or z_)
    if t == "Stair": return e in (z_, a)
    return False
class Mesh:
    def __init__(s, G): s.G = G; s.out = []; s.k = None
    def q(s, pts, n, m, off=(.5, .5, .5)):                               # a face in block coordinates (-.5 to .5), turned to look along n
        p = [tuple(s.k[i]+off[i]+v[i] for i in range(3)) for v in pts]; r = (0, 0, 0)
        for i in range(1, len(p)-1): r = add(r, cross(tuple(p[i][j]-p[0][j] for j in range(3)), tuple(p[i+1][j]-p[0][j] for j in range(3))))
        if dot(r, r) < 1e-12: return
        s.out.append((p if dot(r, n) > 0 else p[::-1], m, s.k, s.t))
    def box(s, a, b, m, skip=()):
        lo = [min(p, q) for p, q in zip(a, b)]; hi = [max(p, q) for p, q in zip(a, b)]
        for f in D6:
            if f in skip: continue
            i = [abs(v) for v in f].index(1); j, k = [n for n in range(3) if n != i]; P = []
            for u, v in ((lo[j], lo[k]), (hi[j], lo[k]), (hi[j], hi[k]), (lo[j], hi[k])): w = [0]*3; w[i] = hi[i] if f[i] > 0 else lo[i]; w[j] = u; w[k] = v; P.append(tuple(w))
            s.q(P, f, m)
    def nb(s, d): return s.G.get(add(s.k, d))
    def open(s, k, f): return not (k[2] == s.floor(k) and f == z_) and not covers(s.G.get(add(k, f)), neg(f))
    def floor(s, k): return min(0, k[2]) if k[2] <= 0 else 0
    def cube(s, m, flat=(), skip=(), z=(-.5, .5), c=.09, op=None):       # the plain block: an edge is cut only where both its faces are free
        E = op or {f: s.open(s.k, f) for f in D6}; ch = lambda f, g, E=E: E[f] and E[g] and f not in flat and g not in flat
        zz = lambda p: (p[0], p[1], z[0]+(p[2]+.5)*(z[1]-z[0])); pt = lambda f, g, h: zz(tuple(.5*f[i]+(.5-c*ch(f, g))*g[i]+(.5-c*ch(f, h))*h[i] for i in range(3)))
        for f in D6:
            i = D6.index(f)//2; T = [D6[2*j] for j in range(3) if j != i]
            if E[f] and f not in skip: s.q([pt(f, g, h) for g, h in ((neg(T[0]), neg(T[1])), (T[0], neg(T[1])), (T[0], T[1]), (neg(T[0]), T[1]))], f, m)
        for a in range(6):
            for b in range(a//2*2+2, 6):
                f, g = D6[a], D6[b]
                if not ch(f, g): continue
                h = D6[2*(3-a//2-b//2)]; s.q([pt(f, g, h), pt(f, g, neg(h)), pt(g, f, neg(h)), pt(g, f, h)], add(f, g), m)
                for e in (h, neg(h)):                                    # the end of a cut edge: a small corner, or a cap where the next block is not cut
                    if E[e]:
                        if a//2 == 0 and b//2 == 1: s.q([pt(f, g, e), pt(g, f, e), pt(e, f, g)], add(add(f, g), e), m)
                    else:
                        k = add(s.k, e); o = s.G.get(k)
                        if o and (o[0] not in CUBE or not (s.open(k, f) and s.open(k, g))): v = zz(tuple(.5*(f[i]+g[i]+e[i]) for i in range(3))); s.q([v, pt(f, g, e), pt(g, f, e)], neg(e), m)
    def wedge(s, m, a):                                                  # half a block, cut from edge to edge. a = its two whole sides: it lies, hangs or stands
        if len(a) == 3: return s.wedge3(m, a)
        f, g = a; h = cross(f, g); P = lambda u, v, w: tuple(.5*(u*f[i]+v*g[i]+w*h[i]) for i in range(3))
        for q_, (u, v) in ((f, (1, 0)), (g, (0, 1))):
            if s.open(s.k, q_): s.q([P(1, 1, -1), P(1, 1, 1), P(u*2-1, v*2-1, 1), P(u*2-1, v*2-1, -1)], q_, m)
        s.q([P(1, -1, -1), P(1, -1, 1), P(-1, 1, 1), P(-1, 1, -1)], neg(add(f, g)), m)
        for w in (1, -1):
            e = h if w > 0 else neg(h); o = s.nb(e)
            if s.open(s.k, e) and not (o and o[0] in ("Slope", "CastSlope") and set(o[1]) == set(a)): s.q([P(1, 1, w), P(1, -1, w), P(-1, 1, w)], e, m)
    def wedge3(s, m, a):                                                 # where two slopes meet at an outside corner: the foot whole, one corner standing
        f, g, d = a; P = lambda u, v, w: tuple(.5*(u*f[i]+v*g[i]+w*d[i]) for i in range(3)); T = P(1, 1, -1); A, B, D, E = P(1, 1, 1), P(1, -1, 1), P(-1, -1, 1), P(-1, 1, 1)
        s.open(s.k, d) and s.q([A, B, D, E], d, m); s.q([A, B, T], f, m); s.q([A, E, T], g, m); s.q([B, D, T], neg(add(g, d)), m); s.q([D, E, T], neg(add(f, d)), m)
    def tray(s, L, H, MM, wall=S):                                       # a top made of steps: runners, moulds, grates. L = the cuts, H = heights below the top
        n = len(L)-1
        for i in range(n):
            for j in range(n):
                h = .5+H(i, j); s.q([(L[i], L[j], h), (L[i+1], L[j], h), (L[i+1], L[j+1], h), (L[i], L[j+1], h)], Z, MM(i, j))
                if i < n-1 and H(i, j) != H(i+1, j): a, b = H(i, j), H(i+1, j); s.q([(L[i+1], L[j], .5+a), (L[i+1], L[j+1], .5+a), (L[i+1], L[j+1], .5+b), (L[i+1], L[j], .5+b)], x_ if a < b else X, wall)
                if j < n-1 and H(i, j) != H(i, j+1): a, b = H(i, j), H(i, j+1); s.q([(L[i], L[j+1], .5+a), (L[i+1], L[j+1], .5+a), (L[i+1], L[j+1], .5+b), (L[i], L[j+1], .5+b)], y_ if a < b else Y, wall)
    # ---- the poured ones
    def Block(s, a): s.cube(C)
    def Cast(s, a): s.cube(S)
    def Slope(s, a): s.wedge(C, a)
    def CastSlope(s, a): s.wedge(S, a)
    def Half(s, a):                                                      # half a block high: a roof, a shelf, a table. a: which side it lies on
        lo = (a or z_) == z_; E = {}
        for f in D4: o = s.nb(f); E[f] = not (covers(o, neg(f)) or o and o[0] == "Half" and (o[1] or z_) == (a or z_))
        E[z_] = s.open(s.k, z_) if lo else True; E[Z] = True if lo else s.open(s.k, Z); s.cube(C, z=(-.5, 0) if lo else (0, .5), op=E)
    def Slot(s, a):                                                      # a low mouth with the heat behind it; mouths side by side run into one
        s.cube(C, flat=(a,), skip=(a,)); u = cross(Z, a); P = lambda x, d, z: tuple(u[i]*x+a[i]*(.5-d)+Z[i]*z for i in range(3)); j = [(lambda o: bool(o and o == ("Slot", a)))(s.nb(e)) for e in (neg(u), u)]
        if s.nb(a) and covers(s.nb(a), neg(a)): return
        l, r = [e*(.5 if q else .36) for e, q in zip((-1, 1), j)]; l2, r2 = [e*(.5 if q else .28) for e, q in zip((-1, 1), j)]
        s.q([P(-.5, 0, -.5), P(.5, 0, -.5), P(.5, 0, -.26), P(-.5, 0, -.26)], a, C); s.q([P(-.5, 0, .26), P(.5, 0, .26), P(.5, 0, .5), P(-.5, 0, .5)], a, C)
        if not j[0]: s.q([P(-.5, 0, -.26), P(l, 0, -.26), P(l, 0, .26), P(-.5, 0, .26)], a, C); s.q([P(l, 0, -.26), P(l, 0, .26), P(l2, .16, .15), P(l2, .16, -.15)], u, C); s.q([P(l2, .16, -.15), P(l2, .16, .15), P(l2, .34, .15), P(l2, .34, -.15)], u, S)
        if not j[1]: s.q([P(r, 0, -.26), P(.5, 0, -.26), P(.5, 0, .26), P(r, 0, .26)], a, C); s.q([P(r, 0, -.26), P(r, 0, .26), P(r2, .16, .15), P(r2, .16, -.15)], neg(u), C); s.q([P(r2, .16, -.15), P(r2, .16, .15), P(r2, .34, .15), P(r2, .34, -.15)], neg(u), S)
        for z, n in ((-1, Z), (1, z_)): s.q([P(l, 0, .26*z), P(r, 0, .26*z), P(r2, .16, .15*z), P(l2, .16, .15*z)], n, C); s.q([P(l2, .16, .15*z), P(r2, .16, .15*z), P(r2, .34, .15*z), P(l2, .34, .15*z)], n, S)
        s.q([P(l2, .34, -.15), P(r2, .34, -.15), P(r2, .34, .15), P(l2, .34, .15)], a, "Glow")
    def rim(s, L, H, MM):                                                # the top, and its height along each side kept for fit()
        s.tray(L, H, MM); n = len(L)-1; s.edge = getattr(s, "edge", {})
        for d in D4: s.edge[s.k, d] = [(L[i], L[i+1], H(*((n-1 if sum(d) > 0 else 0, i) if d[0] else (i, n-1 if sum(d) > 0 else 0)))) for i in range(n)]
    def fit(s):                                                          # where two of them meet at different heights, the higher one gets a side down to the lower
        for (k, d), E in getattr(s, "edge", {}).items():
            O = s.edge.get((add(k, d), neg(d)))
            if not O: continue
            s.k = k; s.t = s.G[k][0]; c = sorted({v for a, b, _ in E+O for v in (a, b)}); at = lambda Q, u: next(h for a, b, h in Q if a <= u <= b)
            for u, v in zip(c, c[1:]):
                h, g = at(E, (u+v)/2), at(O, (u+v)/2); P = lambda w, z: (d[0]*.5, w, .5+z) if d[0] else (w, d[1]*.5, .5+z)
                if h > g: s.q([P(u, g), P(v, g), P(v, h), P(u, h)], d, S)
    def arms(s): return [bool(s.nb(d) and s.nb(d)[0] in METAL) for d in D4]
    def Channel(s, a):                                                   # the runner: it joins on its four sides by the wall's own rule
        s.cube(C, flat=(Z,), skip=(Z,)); A = s.arms(); L = (-.5, -.32, -.22, .22, .32, .5)
        def on(i, j, r):
            c = (3-r, 1+r); mi, mj = c[0] <= i <= c[1], c[0] <= j <= c[1]; return mi and mj or mj and (A[0] and i > c[1] or A[1] and i < c[0]) or mi and (A[2] and j > c[1] or A[3] and j < c[0])
        hot = lambda i, j: on(i, j, 1); lip = lambda i, j: on(i, j, 2); s.rim(L, lambda i, j: -.12 if hot(i, j) else .04 if lip(i, j) else 0, lambda i, j: "Glow" if hot(i, j) else S if lip(i, j) else C)
    def Grate(s, a):                                                     # the same runner, deep under cast bars: he walks on it
        s.cube(C, flat=(Z,), skip=(Z,)); A = s.arms(); ew = A[0] or A[1] or not (A[2] or A[3]); L = (-.5, -.4, .4, .5); hot = a != "dark"
        f = lambda i, j: (1 <= j <= 1 and (i == 1 or i == 2 and A[0] or i == 0 and A[1])) or (i == 1 and (j == 2 and A[2] or j == 0 and A[3])); s.rim(L, lambda i, j: -.4 if f(i, j) else 0, lambda i, j: ("Glow" if hot else S) if f(i, j) else S)
        for n in range(5):
            u = -.4+.2*n; w = .055; p, q_ = ((u-w, -.4), (u+w, .4)) if ew else ((-.4, u-w), (.4, u+w)); s.box((*p, .40), (*q_, .5), S, skip=(z_,)+((Y, y_) if ew else (X, x_)))
    def Basin(s, a):                                                     # a mould let into the floor; moulds side by side are one long mould. a: hot, cold (a blank lies in it)
        s.cube(C, flat=(Z,), skip=(Z,)); L = (-.5, -.36, -.22, .22, .36, .5); N = [s.nb(d) for d in D4]; B = [bool(o and o == ("Basin", a)) for o in N]; R = [bool(o and o[0] in ("Channel", "Grate")) for o in N]
        def f(i, j):
            i1, j1 = 1 <= i <= 3, 1 <= j <= 3
            if i1 and j1: return True
            d = 0 if j1 and i == 4 else 1 if j1 and i == 0 else 2 if i1 and j == 4 else 3 if i1 and j == 0 else None
            return d is not None and (B[d] or R[d] and (j if d < 2 else i) == 2)
        s.rim(L, lambda i, j: (-.12 if a != "cold" else -.10) if f(i, j) else 0, lambda i, j: ("Glow" if a != "cold" else S) if f(i, j) else S)
    def Pipe(s, a):                                                      # a heavy cast pipe in the middle of its cell; it finds its neighbours on all six sides. a: sides where it runs into a wall
        A = [d for d in D6 if (s.nb(d) and s.nb(d)[0] == "Pipe") or d in (a or ())] or [Z, z_]; r = .33; ring = lambda d, u, v, l, r: [tuple(d[i]*l+r*(math.cos(t)*u[i]+math.sin(t)*v[i]) for i in range(3)) for t in [math.pi/8+math.pi/4*n for n in range(8)]]
        def tube(d, a0, a1, r0, r1):
            u = Z if not d[2] else X; v = cross(d, u); P, Q = ring(d, u, v, a0, r0), ring(d, u, v, a1, r1)
            for n in range(8): t = math.pi/8+math.pi/4*(n+.5); s.q([P[n], P[(n+1) % 8], Q[(n+1) % 8], Q[n]], tuple(math.cos(t)*u[i]+math.sin(t)*v[i]+(d[i]*(r0-r1)*9 if a0 != a1 else (d[i] if r1 < r0 else -d[i])*9) for i in range(3)), S)
            return Q
        if len(A) == 2 and A[0] == neg(A[1]): tube(A[0], -.5, .5, r, r)
        else:
            s.box((-.36,)*3, (.36,)*3, S, skip=()); [tube(d, .36, .5, r, r) for d in A]
        for d in A:
            if d in (a or ()): tube(d, .30, .30, r, .44); tube(d, .30, .5, .44, .44)
    # ---- both sides
    def Stair(s, a):                                                     # the game's stair: four steps of 0.25 m, the high side toward a. A bolted one (a = (side, "b")) is made of plates
        u = cross(Z, a); P = lambda x, l, z: tuple(u[i]*x+a[i]*l+Z[i]*z for i in range(3))
        for n in range(4): l0, l1, z = -.5+.25*n, -.25+.25*n, -.25+.25*n; s.q([P(-.5, l0, z), P(.5, l0, z), P(.5, l1, z), P(-.5, l1, z)], Z, C); s.q([P(-.5, l0, z-.25), P(.5, l0, z-.25), P(.5, l0, z), P(-.5, l0, z)], neg(a), S)
        for e, w in ((u, .5), (neg(u), -.5)):
            o = s.nb(e)
            if s.open(s.k, e) and not (o and o == ("Stair", a)): s.q([P(w, -.5, -.5), P(w, .5, -.5)]+[P(w, l, z) for l, z in ((.5, .5), (.25, .5), (.25, .25), (0, .25), (0, 0), (-.25, 0), (-.25, -.25), (-.5, -.25))], e, C)
        s.open(s.k, a) and s.q([P(-.5, .5, -.5), P(.5, .5, -.5), P(.5, .5, .5), P(-.5, .5, .5)], a, C)
    def Rubble(s, a):                                                    # frozen earth and broken concrete: it falls away by itself where nothing stands beside it
        def hgt(cx, cy):
            n = 0
            if any(s.G.get((s.k[0]+cx-dx, s.k[1]+cy-dy, s.k[2]+1), (0,))[0] == "Rubble" for dx in (0, 1) for dy in (0, 1)): return .5
            for dx in (0, 1):
                for dy in (0, 1): n += (s.k[0]+cx-dx, s.k[1]+cy-dy, s.k[2]) in s.G and s.G[(s.k[0]+cx-dx, s.k[1]+cy-dy, s.k[2])][0] in CUBE+THIN+("Rubble",)
            j = math.sin((s.k[0]+cx)*12.9+(s.k[1]+cy)*78.2+s.k[2])*.5+.5; return -.5+(.86+.14*j if n == 4 else .10+.22*j if n < 3 else .38+.25*j)
        h = {(i, j): hgt(i, j) for i in (0, 1) for j in (0, 1)}
        m = sum(h.values())/4+.10; P = lambda i, j, z=None: (i-.5, j-.5, h[i, j] if z is None else z); R = [(0, 0), (1, 0), (1, 1), (0, 1)]
        for n in range(4):
            a_, b = R[n], R[(n+1) % 4]; s.q([P(*a_), P(*b), (0.06, -.05, min(.5, m))], Z, "Rubble"); d = (y_, X, Y, x_)[n]; o = s.nb(d)
            if not (o and o[0] in CUBE+("Rubble",)): s.q([P(*a_, -.5), P(*b, -.5), P(*b), P(*a_)], d, "Rubble")
    # ---- the bolted ones: the game's wall rule: a post alone and at ends, corners, T and cross; no post where the wall runs straight on
    def thin(s, fn):
        A = [bool(o and (o[0] in THIN+("Bags",) or o[0] in CUBE)) for o in (s.nb(d) for d in D4)]; st = A in ([True, True, False, False], [False, False, True, True]); F = "FrameSteel"
        if not st:
            s.box((-.07, -.07, -.5), (.07, .07, .5), F, skip=(Z, z_)); up = s.nb(Z)
            if not s.nb(z_) and s.k[2] >= 0: s.box((-.19, -.19, -.5), (.19, .19, -.46), F, skip=(z_,))
            for z in (-.42, .30): s.box((-.095, -.095, z), (.095, .095, z+.10), "Tape" if z > 0 else F)
            if s.G[s.k][1] == "band": s.box((-.082, -.082, -.12), (.082, .082, .16), "Band", skip=(Z, z_))
            if not (up and up[0] in THIN): s.box((-.12, -.12, .46), (.12, .12, .5), F)
        for i, d in enumerate(D4):
            if A[i]: u = cross(Z, d); fn(lambda l, w, z, d=d, u=u: tuple(d[k]*l+u[k]*w+Z[k]*z for k in range(3)), d, u, 0 if st else .07)
    def bar(s, P, a, b, m, skip=()): s.box(P(*a), P(*b), m, skip)
    def rails(s, P, d, l0, zs=(-.5, .44)):
        F = "FrameSteel"; [s.bar(P, (l0, -.05, z), (.5, .05, z+.06), F, (d, neg(d))) for z in zs]; s.bar(P, (.465, -.045, -.44), (.5, .045, .44), F, (Z, z_, d))
    def diag(s, P, u, l0, z0, z1, w=.05, t=.035):
        F = "FrameSteel"
        for sg in (1,): s.q([P(l0, t, z0), P(l0+.05, t, z0), P(.47, t, z1), P(.42, t, z1)], u, F); s.q([P(l0, t, z0), P(.42, t, z1), P(.42, 0, z1), P(l0, 0, z0)], P(-1, 0, 1), F)
    def Sheet(s, a):
        def f(P, d, u, l0):
            s.rails(P, d, l0); s.bar(P, (l0, -.03, -.44), (.47, .0, .44), "SalvageSheet", (Z, z_, d, neg(d))); s.diag(P, u, l0, -.44, .44)
            for z in (-.34, .34): s.bar(P, (.40, -.045, z-.022), (.444, -.03, z+.022), "Tape", (u,))
            if (s.k[0]*3+s.k[1]*5+s.k[2]*7) % 4 == 0: s.bar(P, (l0+.05, -.05, -.30), (.36, -.03, .12), "SalvageSheet", (u,))
        s.thin(f)
    def Cloth(s, a):
        def f(P, d, u, l0):
            s.rails(P, d, l0); L = [l0+(.47-l0)*n/3 for n in range(4)]; w = lambda l, z: -.02-.05*math.sin((l+.5)*9+s.k[0]*2+s.k[1]*3)*(1-abs(z)*1.6)
            for i in range(3):
                for z0, z1 in ((-.46, 0), (0, .47)): q_ = [P(L[i], w(L[i], z0), z0), P(L[i+1], w(L[i+1], z0), z0), P(L[i+1], w(L[i+1], z1), z1), P(L[i], w(L[i], z1), z1)]; [(s.q(t_, neg(u), "Canvas"), s.q([tuple(p[k]+u[k]*.012 for k in range(3)) for p in t_], u, "Canvas")) for t_ in (q_[:3], [q_[0], q_[2], q_[3]])]   # both sides split along the same diagonal, or the bent cloth crosses itself
            for l in (l0+.04, .30): s.bar(P, (l, -.06, .42), (l+.04, .06, .515), "Tape", (z_,))
        s.thin(f)
    def Slit(s, a):                                                      # the firing slot
        def f(P, d, u, l0):
            s.rails(P, d, l0); [s.bar(P, (l0, -.05, z0), (.47, .05, z1), "SalvageSheet", (d, neg(d))) for z0, z1 in ((-.44, -.02), (.26, .44))]; s.bar(P, (l0, -.16, .24), (.5, -.05, .28), "FrameSteel", (d, neg(d), u))
        s.thin(f)
    def Bags(s, a):                                                      # sandbags: four courses, the joints staggered; they join by the same rule
        A = [bool(o and o[0] in THIN+("Bags",)+CUBE) for o in (s.nb(d) for d in D4)]
        def bag(c, d, l, w, h, n): u = cross(Z, d); P = lambda x, y, z: tuple(c[i]+d[i]*x+u[i]*y+Z[i]*z for i in range(3)); e = .06; A0, B0 = [P(*p, 0) for p in ((-l, -w+e), (-l, w-e), (l, w-e), (l, -w+e))], [P(*p, h) for p in ((-l+e, -w+2*e), (-l+e, w-2*e), (l-e, w-2*e), (l-e, -w+2*e))]; M_ = [P(*p, h*.45) for p in ((-l-.01, -w), (-l-.01, w), (l+.01, w), (l+.01, -w))]; [s.q([Q[i], Q[(i+1) % 4], R[(i+1) % 4], R[i]], [neg(d), u, d, neg(u)][i], "Canvas") for Q, R in ((A0, M_), (M_, B0)) for i in range(4)]; s.q(B0, Z, "Canvas")
        L = [i for i in range(4) if A[i]]; ax = D4[L[0]] if L else X; along = {D6.index(D4[i])//2 for i in L} or {0}
        for n in range(4):
            z = -.5+.235*n; ax = (X, Y)[sorted(along)[n % len(along)]]
            if n % 2: bag((0, 0, z), ax, .30, .21, .25, n); [bag(tuple(D4[i][k]*.40+Z[k]*z for k in range(3)), D4[i], .12, .20, .25, n) for i in L]
            else: [bag(tuple(d[k]*.25+Z[k]*z for k in range(3)), d, .25, .22, .25, n) for d in ([D4[i] for i in L] if len(L) > 1 else (ax, neg(ax)))]
    def Panel(s, a):                                                     # the game's floor unit, its top flush with the level: boards on an open frame, also the roof
        F = "FrameSteel"; t = -.5
        for q_ in (-1, 1): s.box((q_*.5, -.5, t-.09), (q_*.44, .5, t-.02), F, skip=(Z,)); s.box((-.44, q_*.5, t-.09), (.44, q_*.44, t-.02), F, skip=(Z, X, x_))
        for n, (y0, y1) in enumerate(((-.5, -.18), (-.16, .17), (.19, .5))): d = .012*((s.k[0]+s.k[1]*2+n) % 3); s.box((-.5, y0, t-.02), (.5, y1, t+.004+d), "SalvageSheet", skip=())
    def run(s):
        for s.k in sorted(s.G): t, a = s.G[s.k]; s.t = t; getattr(s, t)(a)
        s.fit(); return s.out
def tris(faces): return sum(len(f[0])-2 for f in faces)
