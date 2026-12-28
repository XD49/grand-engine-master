# ART-KIT-2: the building kit as finished pieces, and the rule that picks them. Plain Python, no Blender.
# PIECES: name -> [(points, material, side)]; the origin is the middle of the cell's floor, like GridWall's; side = the cell side a face lies on, or None.
# place(G): a world of blocks -> [(cell, piece name, quarter turns about the upright)]. build(G): the faces of that world, made of the pieces only.
# THE RULE: the sides are read in the order +x, +y, -x, -y. A state is one letter per side. The piece is stored once; the other turns of it are the same piece turned.
# A face on a side is left out when the neighbour covers that side whole, or carries the very same face from the other side (a slope beside its twin).
import os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_+"/../v02"); sys.dont_write_bytecode = True
from blocks import *
import blocks as bk
from itertools import product
RING = (X, Y, x_, y_); MASS = ("Block", "Cast"); INSET = ("Slot", "Channel", "Grate", "Basin"); W0 = (0, 0, 5)
class One(Mesh):                                                         # one block with nothing left out; mouths, runners, grates and moulds keep square edges, for they sit in a mass
    def open(s, k, f): return Mesh.open(s, k, f) if s.G[s.k][0] in MASS+("Half",) else True
    def cube(s, m, flat=(), skip=(), z=(-.5, .5), c=.09, op=None): Mesh.cube(s, m, flat, skip, z, 1e-9 if s.t in INSET else c, {f: True for f in D6} if s.t in INSET else op)
    def fit(s): pass
    def one(s): s.k = W0; s.t, a = s.G[W0]; getattr(s, s.t)(a); return s.out
def local(fs): return [([(p[0]-.5, p[1]-.5, p[2]-W0[2]) for p in f[0]], f[1]) for f in fs]
def side(p):
    for d in D6:
        i = [abs(v) for v in d].index(1); w = (0 if d[2] < 0 else 1) if i == 2 else .5*d[i]
        if all(abs(q[i]-w) < 1e-4 for q in p):
            n = (0, 0, 0)
            for a in range(1, len(p)-1): n = add(n, cross(tuple(p[a][j]-p[0][j] for j in range(3)), tuple(p[a+1][j]-p[0][j] for j in range(3))))
            return d if dot(n, d) > 0 else None
    return None
PIECES = {}; SET = {}
def new(name, fs, set_): PIECES[name] = [(p, m, side(p)) for p, m in fs]; SET[name] = set_; return name
def block(t, a, nb): G = {W0: (t, a)}; G.update({add(W0, d): v for d, v in nb.items()}); return local(One(G).one())
def least(s): return min((s[r:]+s[:r] for r in range(4)))
def turn(s, c): return next(r for r in range(4) if all(s[(i+r) % 4] == c[i] for i in range(4)))   # how often the stored piece c is turned to give s
rings = lambda letters: sorted({least("".join(p)) for p in product(letters, repeat=4)}); P = "poured"; B = "bolted"; BLK = ("Block", 0)
# ---------------------------------------------------------------- poured. o = open side, x = closed
for t in MASS:
    for r in rings("ox"):
        for up in "ox":
            for dn in "ox":
                if r+up+dn != "xxxxxx": new(f"{t}_{r}_{up}{dn}", block(t, 0, {d: BLK for d, c in zip(RING+(Z, z_), r+up+dn) if c == "x"}), P)
for r in rings("ox"):
    for dn in "ox": new(f"Half_{r}_{dn}", block("Half", 0, {**{d: ("Half", 0) for d, c in zip(RING, r) if c == "x"}, **({z_: BLK} if dn == "x" else {})}), P)
for t in ("Slope", "CastSlope"):
    for n, a in (("lying", (z_, X)), ("hanging", (Z, X)), ("standing", (X, Y)), ("cornerup", (X, Y, z_)), ("cornerdown", (X, Y, Z))): new(f"{t}_{n}", block(t, a, {}), P)
for n, l, r in (("alone", 0, 0), ("left", 0, 1), ("middle", 1, 1), ("right", 1, 0)): S_ = ("Slot", X); new(f"Slot_{n}", block("Slot", X, {**({y_: S_} if l else {}), **({Y: S_} if r else {})}), P)
def ends(fs, r, L, H, t):                                                # the low edges that show where a runner, a grate and a mould meet
    for d, c in zip(RING, r):
        u = cross(Z, d); Q = lambda w, z, d=d, u=u: tuple(d[i]*.5+u[i]*w+Z[i]*(1+z) for i in range(3)); q = lambda pts, n: fs.append((pts if dot(cross(tuple(pts[1][i]-pts[0][i] for i in range(3)), tuple(pts[2][i]-pts[0][i] for i in range(3))), n) > 0 else pts[::-1], S))
        if t == "Channel" and c == "m": [q([Q(a, 0), Q(b, 0), Q(b, .04), Q(a, .04)], d) for a, b in ((-.32, -.22), (.22, .32))]
        if t == "Grate" and c == "m": q([Q(-.4, -.4), Q(.4, -.4), Q(.4, -.12), Q(-.4, -.12)], neg(d)); [q([Q(a, -.12), Q(b, -.12), Q(b, 0), Q(a, 0)], neg(d)) for a, b in ((-.4, -.22), (.22, .4))]
    return fs
for r in rings("xm"): new(f"Channel_{r}", ends(block("Channel", 0, {d: ("Channel", 0) for d, c in zip(RING, r) if c == "m"}), r, 0, 0, "Channel"), P)     # m = metal goes on
for h in ("hot", "dark"):
    for r in rings("xgm"): new(f"Grate_{h}_{r}", ends(block("Grate", 0 if h == "hot" else "dark", {d: ("Grate" if c == "g" else "Channel", 0) for d, c in zip(RING, r) if c != "x"}), r, 0, 0, "Grate"), P)   # g = another grate
for h in ("hot", "cold"):
    for r in rings("xbr"): new(f"Basin_{h}_{r}", block("Basin", h, {d: ("Basin", h) if c == "b" else ("Channel", 0) for d, c in zip(RING, r) if c != "x"}), P)        # b = the same mould goes on, r = a runner or grate
def pipe(a, nb): return block("Pipe", a, {d: ("Pipe", 0) for d in nb})
new("Pipe_upright", pipe(0, (Z, z_)), P); new("Pipe_level", pipe(0, (X, x_)), P)
J_ = pipe(0, (X, Y, Z)); new("Pipe_joint", [f for f in J_ if all(max(abs(p[0]), abs(p[1]), abs(p[2]-.5)) < .3601 for p in f[0]) and len(f[0]) == 4 and any(all(abs(p[i]-(.5 if i == 2 else 0)-s_*.36) < 1e-4 for p in f[0]) for i in range(3) for s_ in (-1, 1))], P)
for n, d in (("side", X), ("up", Z), ("down", z_)):
    q = Mesh({W0: ("Pipe", 0)}); q.k, q.t = W0, "Pipe"; q.G = {W0: ("Pipe", (d,)), add(W0, X if d != X else Y): ("Pipe", 0), add(W0, Y if d != X else Z): ("Pipe", 0)}; q.Pipe((d,)); f = local(q.out); i = [abs(v) for v in d].index(1); c = lambda p: (p[i]-(.5 if i == 2 else 0))*d[i]
    tube = [g for g in f if min(c(p) for p in g[0]) > .29 and max(c(p) for p in g[0]) > .49 and not all(abs(c(p)-c(g[0][0])) < 1e-6 for p in g[0])]; far = lambda g: min(c(p) for p in g[0]); new(f"Pipe_arm_{n}", [g for g in tube if far(g) > .35], P)
    lip = [g for g in f if g not in tube and min(c(p) for p in g[0]) > .29 and all(abs(c(p)-.30) < 1e-4 for p in g[0])]; new(f"Pipe_collar_{n}", [g for g in tube if far(g) < .35]+lip, P)
new("Stair", block("Stair", X, {}), "shared")
class Rub(One):                                                          # rubble with fixed corner heights: h where all four cells round the corner are filled, l where not
    st = ""
    def Rubble(s, a):
        R = [(0, 0), (1, 0), (1, 1), (0, 1)]; full = s.st == "top"; h = {q: .5 if full or s.st[i] == "h" else -.27 for i, q in enumerate(R)}; F = lambda i, j, z=None: (i-.5, j-.5, h[i, j] if z is None else z)
        n_ = s.st.count("h"); top = (.03, -.06, .5 if full else [-.05, .12, .30, .42, .44][n_])
        for n in range(4): a_, b = R[n], R[(n+1) % 4]; d = (y_, X, Y, x_)[n]; s.q([F(*a_), F(*b), top], Z, "Rubble"); s.q([F(*a_, -.5), F(*b, -.5), F(*b), F(*a_)], d, "Rubble")
def rub(st): m = Rub({W0: ("Rubble", 0)}); m.st = st; return local(m.one())
for r in rings("hl"): new(f"Rubble_{r}", rub(r), "shared")
new("Rubble_top", rub("top"), "shared")
# ---------------------------------------------------------------- bolted: a post, and an arm from the post (or from the middle, where the wall runs straight on) to the side
def arm(t, k, straight):                                                 # drawn toward +x
    m = Mesh({k: (t, 0)}); m.k, m.t = k, t; real = m.thin
    def thin(fn): fn(lambda l, w, z: (l, w, z), X, Y, 0 if straight else .07)
    m.thin = thin; getattr(m, t)(0); return [([tuple(p[i]-k[i]-(0 if i == 2 else .5) for i in range(3)) for p in f[0]], f[1]) for f in m.out]
for st, n in ((False, "arm"), (True, "run")):
    for i, k in enumerate(((1, 0, 5), (0, 0, 4))): new(f"Sheet_{n}_{'ab'[i]}", arm("Sheet", k, st), B)   # b carries a patch
    for i, k in enumerate(((0, 0, 5), (1, 0, 5), (2, 1, 5))): new(f"Cloth_{n}_{'abc'[i]}", arm("Cloth", k, st), B)
    new(f"Slit_{n}", arm("Slit", (0, 0, 5), st), B)
def post(a, up): return block("Sheet", a, {z_: ("Sheet", 0), **({Z: ("Sheet", 0)} if up else {})})
p0 = post(0, True); new("Post", p0, B); new("Post_cap", [f for f in post(0, False) if f not in p0], B); new("Post_band", [f for f in post("band", True) if f[1] == "Band"], B); new("Post_foot", [f for f in block("Sheet", 0, {Z: ("Sheet", 0)}) if f not in p0], B)
for r in rings("ox"): new(f"Bags_{r}", block("Bags", 0, {d: ("Bags", 0) for d, c in zip(RING, r) if c == "x"}), B)
for i in range(3): m = Mesh({(i, 0, 5): ("Panel", 0)}); m.k, m.t = (i, 0, 5), "Panel"; m.Panel(0); new(f"Panel_{'abc'[i]}", [([(p[0]-i-.5, p[1]-.5, p[2]-5) for p in f[0]], f[1]) for f in m.out], B)
# the far pieces: only for the bolted set, the poured one is light already
def far_box(a, b, m, skip=()): q = Mesh({W0: BLK}); q.k, q.t = W0, "far"; q.box(tuple(a[i]-(.5 if i == 2 else 0) for i in range(3)), tuple(b[i]-(.5 if i == 2 else 0) for i in range(3)), m, skip); return local(q.out)
for t, m in (("Sheet", "SalvageSheet"), ("Cloth", "Canvas")): new(f"{t}_far", far_box((0, -.04, 0), (.5, .04, 1), m, (x_,)), "far")
new("Slit_far", far_box((0, -.04, .06), (.5, .04, .48), "SalvageSheet", (x_,))+far_box((0, -.04, .76), (.5, .04, 1), "SalvageSheet", (x_,)), "far"); new("Post_far", far_box((-.09, -.09, 0), (.09, .09, 1), "FrameSteel", (z_,)), "far")
new("Bags_far_arm", far_box((-.21, -.21, 0), (.5, .21, .94), "Canvas", (z_,)), "far"); new("Bags_far_alone", far_box((-.42, -.21, 0), (.42, .21, .94), "Canvas", (z_,)), "far"); new("Panel_far", far_box((-.5, -.5, -.09), (.5, .5, .01), "SalvageSheet"), "far")
# ---------------------------------------------------------------- the rule
def opens(G, k): m = Mesh(G); return {f: m.open(k, f) for f in D6}
def place(G, far=False):
    out = []; T = lambda k, d: G.get(add(k, d), (0, 0))
    for k in sorted(G):
        t, a = G[k]; put = lambda n, r=0, k=k: out.append((k, n, r)); ring = lambda f, name: (lambda s: (lambda c: put(name(c), turn(s, c)))(least(s)))("".join(f(d) for d in RING)); yaw = RING.index
        if t in MASS: E = opens(G, k); any(E.values()) and ring(lambda d: "xo"[E[d]], lambda c: f"{t}_{c}_{'xo'[E[Z]]}{'xo'[E[z_]]}")
        elif t == "Half": E = opens(G, k); ring(lambda d: "x" if covers(T(k, d) if T(k, d)[0] else None, neg(d)) or T(k, d)[0] == "Half" else "o", lambda c: f"Half_{c}_{'xo'[E[z_]]}")
        elif t in ("Slope", "CastSlope"):
            flat = [d for d in a if d[2]]; h = [d for d in a if not d[2]]
            if len(h) == 1: put(f"{t}_{'lying' if flat[0] == z_ else 'hanging'}", yaw(h[0]))
            else: r = next(r for r in range(4) if {RING[r], RING[(r+1) % 4]} == set(h)); put(f"{t}_{'standing' if not flat else 'cornerup' if flat[0] == z_ else 'cornerdown'}", r)
        elif t == "Slot": u = cross(Z, a); l, r = T(k, neg(u)) == (t, a), T(k, u) == (t, a); put("Slot_"+("middle" if l and r else "left" if r else "right" if l else "alone"), yaw(a))
        elif t == "Channel": ring(lambda d: "m" if T(k, d)[0] in METAL else "x", lambda c: f"Channel_{c}")
        elif t == "Grate": ring(lambda d: "g" if T(k, d)[0] == "Grate" else "m" if T(k, d)[0] in METAL else "x", lambda c: f"Grate_{'dark' if a == 'dark' else 'hot'}_{c}")
        elif t == "Basin": ring(lambda d: "b" if T(k, d) == (t, a) else "r" if T(k, d)[0] in ("Channel", "Grate") else "x", lambda c: f"Basin_{'cold' if a == 'cold' else 'hot'}_{c}")
        elif t == "Pipe":
            A = [d for d in D6 if T(k, d)[0] == "Pipe" or d in (a or ())] or [Z, z_]; nm = lambda d: ("up", 0) if d == Z else ("down", 0) if d == z_ else ("side", yaw(d))
            if len(A) == 2 and A[0] == neg(A[1]): put("Pipe_upright" if A[0][2] else "Pipe_level", 0 if A[0][2] else yaw(A[0]))
            else: put("Pipe_joint"); [put("Pipe_arm_"+nm(d)[0], nm(d)[1]) for d in A]
            [put("Pipe_collar_"+nm(d)[0], nm(d)[1]) for d in A if d in (a or ())]
        elif t == "Stair": put("Stair", yaw(a))
        elif t == "Rubble":
            if any(G.get((k[0]+i, k[1]+j, k[2]+1), (0,))[0] == "Rubble" for i in (0,) for j in (0,)): put("Rubble_top"); continue
            fill = lambda x, y: G.get((x, y, k[2]), (0,))[0] in CUBE+THIN+("Rubble",); hi = lambda cx, cy: "h" if all(fill(k[0]+cx-i, k[1]+cy-j) for i in (0, 1) for j in (0, 1)) or any(G.get((k[0]+cx-i, k[1]+cy-j, k[2]+1), (0,))[0] == "Rubble" for i in (0, 1) for j in (0, 1)) else "l"
            s = "".join(hi(*c) for c in ((0, 0), (1, 0), (1, 1), (0, 1))); c = least(s); put(f"Rubble_{c}", turn(s, c))
        elif t in THIN:
            A = [T(k, d)[0] in THIN+("Bags",)+CUBE for d in RING]; straight = A in ([True, False, True, False], [False, True, False, True]); h = (k[0]*3+k[1]*5+k[2]*7)
            if not straight:
                put("Post_far" if far else "Post"); up = T(k, Z)[0] in THIN
                if not far: up or put("Post_cap"); a == "band" and put("Post_band"); not T(k, z_)[0] and k[2] >= 0 and put("Post_foot")
            for r in range(4):
                if A[r]: put(f"{t}_far" if far else f"{t}_{'run' if straight else 'arm'}"+("" if t == "Slit" else "_"+("b" if h % 4 == 0 else "a") if t == "Sheet" else "_"+"abc"[(h+r) % 3]), r)
        elif t == "Bags":
            A = [T(k, d)[0] in THIN+("Bags",)+CUBE for d in RING]
            if far: [put("Bags_far_arm", r) for r in range(4) if A[r]] or put("Bags_far_alone")
            else: ring(lambda d: "xo"[not A[RING.index(d)]], lambda c: f"Bags_{c}")
        elif t == "Panel": put("Panel_far" if far else f"Panel_{'abc'[(k[0]+k[1]*2) % 3]}")
    return out
def rot(p, r):
    for _ in range(r % 4): p = (-p[1], p[0], p[2])
    return p
def caps(G):                                                             # where a cut edge of a block or a half runs into something that is not cut: one small triangle closes it
    out = []
    for k, (t, a) in G.items():
        if t not in MASS+("Half",): continue
        def E(k):
            t = G[k][0]; e = opens(G, k)
            if t == "Half": e = {f: (not (covers(G.get(add(k, f)), neg(f)) or G.get(add(k, f), (0,))[0] == "Half")) if f in D4 else True if f == Z else e[f] for f in D6}
            return e
        e = E(k); zz = (lambda z: z*.5) if t == "Half" else (lambda z: z)
        for i in range(6):
            for j in range(i//2*2+2, 6):
                f, g = D6[i], D6[j]
                if not (e[f] and e[g]): continue
                h = D6[2*(3-i//2-j//2)]
                for d in (h, neg(h)):
                    if e[d]: continue
                    q = add(k, d); o = G.get(q)
                    if o and (o[0] in MASS and t in MASS or o[0] == t == "Half"):
                        e2 = E(q)
                        if e2[f] and e2[g]: continue
                    if not o: continue                                   # under the lowest block: the ground
                    v = lambda a_, b_, c_: (lambda p: (p[0], p[1], zz(p[2]+.5)))(tuple(a_*f[n]+b_*g[n]+c_*d[n] for n in range(3))); T3 = [v(.5, .5, .5), v(.5, .41, .5), v(.41, .5, .5)]; n = cross(tuple(T3[1][w]-T3[0][w] for w in range(3)), tuple(T3[2][w]-T3[0][w] for w in range(3)))
                    out.append((T3 if dot(n, neg(d)) > 0 else T3[::-1], S if t == "Cast" else C, k, t))
    return out
def build(G, far=False):
    F = []; seen = {}; R4 = lambda p: tuple(round(v, 3)+0. for v in p)
    for k, n, r in place(G, far):
        for p, m, sd in PIECES[n]:
            d = sd and rot(sd, r)
            if d and n[:4] not in ("Pipe", "Post", "Shee", "Clot", "Slit", "Bags", "Pane") and (k[2] <= 0 and d == z_ or covers(G.get(add(k, d)), neg(d))): continue
            q = [add(add(rot(v, r), k), (.5, .5, 0)) for v in p]; F.append((q, m, k, G[k][0])); d and seen.setdefault(frozenset(map(R4, q)), []).append((len(F)-1, d))
    drop = {i for v in seen.values() if len(v) == 2 and v[0][1] == neg(v[1][1]) for i, _ in v}; return [f for i, f in enumerate(F) if i not in drop]+[(tuple(add(add(v, k), (.5, .5, 0)) for v in p), m, k, t) for p, m, k, t in caps(G)]
if __name__ == "__main__":
    import modules as md; from collections import Counter; n3 = lambda n: sum(len(p)-2 for p, _, _ in PIECES[n]); print("pieces", dict(Counter(SET.values())), "| empty", [n for n in PIECES if not PIECES[n]])
    fam = {}
    for n in PIECES: fam.setdefault((SET[n], n.split("_")[0]), []).append(n3(n))
    for (s, t), v in fam.items(): print(f"| {s} | {t} | {len(v)} | {min(v)} to {max(v)} |")
    for nm, G in (("A 33x34", md.A(12, 10).G), ("B", md.B(12, 10).G), ("wall", md.machine_wall().G), ("post", md.rebel_post().G)): print(nm, "blocks", len(G), "| pieces used", len({n for _, n, _ in place(G)}), "| triangles from the kit", tris(build(G)), "| far", tris(build(G, True)), "| drawn before", tris(Mesh(G).run()))
