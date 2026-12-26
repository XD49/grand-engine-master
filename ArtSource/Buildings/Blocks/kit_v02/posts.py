# ART-KIT-2 addition: how a building stands on a slope. Two things only: a POST block (Post = poured, PostB = bolted) under a level floor, and a STEP one block high.
# Plain Python: python -B posts.py lists the pieces and tests the small building
import os, sys, math; sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "v02")); sys.dont_write_bytecode = True
import blocks; blocks.THIN += ("PanelStep",)                              # the side wall runs up to the roof's step
from blocks import *
T_ = .36                                                                 # half the thickness of a poured post that stands alone: 0.72 m
class Posted(Mesh):                                                      # the block mesh with the two posts. earth(k): is this empty cell earth
    earth = staticmethod(lambda k: False)
    def open(s, k, f): q = add(k, f); return False if q not in s.G and s.earth(q) else not covers(s.G.get(q), neg(f))
    def Post(s, a):                                                      # poured: posts side by side run into one thick pier. A flared head under a floor, a wide foot in the ground
        N = [bool(s.nb(d) and s.nb(d)[0] == "Post") for d in D4]; e = lambda i, r: .5 if N[i] else r; up, dn = s.nb(Z), s.nb(z_); hd, ft = not (up and up[0] == "Post"), not (dn and dn[0] == "Post")
        L = ([(-.5, .5), (-.22, .5), (-.12, T_)] if ft else [(-.5, T_)])+([(.14, T_), (.38, .5), (.5, .5)] if hd else [(.5, T_)]); R = lambda r: (e(0, r), -e(1, r), e(2, r), -e(3, r))
        for (z0, r0), (z1, r1) in zip(L, L[1:]):
            A, B = R(r0), R(r1)
            for i, d in enumerate(D4):
                if N[i]: continue
                j, k = ((2, 3) if i < 2 else (0, 1)); P = (lambda Q, t, z, i=i: (Q[i], Q[t], z) if i < 2 else (Q[t], Q[i], z)); s.q([P(A, j, z0), P(A, k, z0), P(B, k, z1), P(B, j, z1)], (d[0], d[1], (r0-r1)*2), C)
        if hd and not covers(up, z_): s.q([(R(.5)[i], R(.5)[j], .5) for i, j in ((0, 2), (1, 2), (1, 3), (0, 3))], Z, C)
        if ft and s.open(s.k, z_) and not covers(dn, Z): s.q([(R(.5)[i], R(.5)[j], -.5) for i, j in ((0, 2), (1, 2), (1, 3), (0, 3))], z_, C)
    def PostB(s, a):                                                     # bolted: an open steel section, a plate over every joint, a head plate with two knees, a foot plate
        F = "FrameSteel"; up, dn = s.nb(Z), s.nb(z_); hd, ft = not (up and up[0] == "PostB"), not (dn and dn[0] == "PostB"); s.box((-.03, -.10, -.5), (.03, .10, .5), F, (Z, z_, Y, y_)); [s.box((-.12, y-.025, -.5), (.12, y+.025, .5), F, (Z, z_)) for y in (-.12, .12)]
        if ft: s.box((-.30, -.30, -.5), (.30, .30, -.44), F, (z_,))
        else: [s.box((-.10, y-.02, -.5), (.10, y+.02, -.26), "Tape", ((y_, Y)[y < 0],)) for y in (-.165, .165)]
        if hd:
            s.box((-.26, -.26, .44), (.26, .26, .5), F)
            for g in (-1, 1):
                for n, w in ((Y, .04), (y_, -.04)): s.q([(g*.12, w, -.10), (g*.12, w, .02), (g*.38, w, .44), (g*.46, w, .44)], n, F)
                s.q([(g*.12, -.04, -.10), (g*.12, .04, -.10), (g*.46, .04, .44), (g*.46, -.04, .44)], (g, 0, -1), F)
    def PanelStep(s, a):                                                 # bolted: a roof panel with a sheet one block high on its side a, where the next roof level starts
        s.Panel(0); u = cross(Z, a); P = lambda l, w, z: tuple(a[k]*l+u[k]*w+Z[k]*z for k in range(3)); s.box(P(.44, -.5, -.44), P(.47, .5, .44), "SalvageSheet", (Z, z_, u, neg(u))); [s.box(P(.40, -.5, z), P(.5, .5, z+.06), "FrameSteel", (u, neg(u))) for z in (-.5, .38)]
def pieces():                                                            # every shape the two posts can take: name -> faces round the middle of the cell's floor. Sides +x +y -x -y: o = open, x = a post beside it
    O = {}; k = (0, 0, 9)
    for sd in ("oooo", "xooo", "xoxo", "xxoo", "xxxo"):                  # the fifth, xxxx, is inside a pier and draws nothing but a head or a foot
        for v in ("middle", "head", "foot", "both"):
            G = {k: ("Post", 0)}
            for c, d in zip(sd, (X, Y, x_, y_)):
                if c == "x": G[add(k, d)] = ("Post", 0)
            if v in ("middle", "foot"): G[add(k, Z)] = ("Post", 0)
            if v in ("middle", "head"): G[add(k, z_)] = ("Post", 0)
            O[f"Post_{sd}_{v}"] = G
    for v in ("middle", "head", "foot", "both"): O["PostB_"+v] = {k: ("PostB", 0), **({add(k, Z): ("PostB", 0)} if v in ("middle", "foot") else {}), **({add(k, z_): ("PostB", 0)} if v in ("middle", "head") else {})}
    O["PanelStep"] = {k: ("PanelStep", X)}
    return {n: [([(p[0]-.5, p[1]-.5, p[2]-9) for p in f[0]], f[1]) for f in Posted(G).run() if f[2] == k] for n, G in O.items()}
# ---------------------------------------------------------------- the small building: 11 x 7 m, the slope runs up along +x, the door is in the low end
W_, D_, H_ = 11, 7, 4
def hill(x, deg): return (x-W_)*math.tan(math.radians(deg))
def small(side, deg, way):                                               # side "poured" or "bolted"; way "flat", "posts" or "steps"
    G = {}; h = lambda x: hill(x, deg); P = side == "poured"; L = [0 if way != "steps" else math.ceil(h(x+1)-1e-6) for x in range(W_)]; R = [max(L[x], L[min(x+1, W_-1)])+H_ for x in range(W_)]; post = "Post" if P else "PostB"
    edge = lambda x, y: x in (0, W_-1) or y in (0, D_-1); wall = lambda x, y, z: "Cast" if (x in (0, W_-1) and y in (0, D_-1)) or (x == 5 and y in (0, D_-1)) else "Block"
    for x in range(W_):
        for y in range(D_):
            l = L[x]; door = x == 0 and 2 <= y <= 4; up = x+1 < W_ and L[x+1] > l
            if P: G[x, y, l-1] = ("Block", 0)
            if edge(x, y):
                for z in range(l+3 if door else l, R[x]):
                    if P: G[x, y, z] = (wall(x, y, z), 0) if not (y == 0 and x in (7, 8) and z == l+1 and way != "steps") else ("Slot", y_)
                    else: G[x, y, z] = ("Slit" if z == l+1 and x in (3, 7) else "Cloth" if (x*2+y+z-l) % 5 == 0 else "Sheet", "band" if x == 0 and z == l+2 else 0)
                if door and not P: G[x, y, l] = ("Panel", 0)
            elif up: G[x, y, l] = ("Stair", X)
            elif not P: G[x, y, l] = ("Panel", 0)
            if P and not edge(x, y) and x and R[x] > R[x-1]: G[x, y, R[x]-1] = ("Block", 0)                                    # the roof's own step
            G[x, y, R[x]] = ("Half", 0) if P else ("PanelStep", X) if x+1 < W_ and R[x+1] > R[x] else ("Panel", 0)
    if way != "flat":
        for x in range(W_):
            for y in range(D_):
                z = L[x]-(2 if P else 1); low = h(x)
                on = way == "steps" and (P or edge(x, y) and (x % 2 == 0 or x == W_-1)) or way == "posts" and x in (0, 5, 10) and y in (0, 3, 6)
                while on and z+1 > low-.5: G[x, y, z] = ("Block" if P and way == "steps" else post, 0); z -= 1            # poured steps stand on their own block, a bolted step on a short post
        n = 1
        while L[0]-n+1 > h(-n)+.3:                                       # the way up to the door: steps of one block
            for y in (2, 3, 4):
                G[-n, y, L[0]-n] = ("Stair", X); z = L[0]-n-1
                while z+1 > h(-n)-.5 and (P or y != 3): G[-n, y, z] = (post if way == "posts" or not P else "Block", 0); z -= 1
            n += 1
    return G, L
def test(G, deg, way):                                                   # he can walk from the snow to the far end with 3 clear cells over him, and every block reaches the ground
    from collections import deque
    h = lambda x: hill(x, deg) if way != "flat" else 0; earth = lambda k: k not in G and k[2]+.6 < h(k[0]+.5)
    def stand(x, y, z):
        o = G.get((x, y, z-1)); here = G.get((x, y, z)); body = [G.get((x, y, z+i)) for i in range(3)]
        if any(b and b[0] != "Panel" for b in body) or any(b for b in body[1:]): return False
        return bool(here and here[0] == "Panel" or o and o[0] in ("Block", "Cast", "Stair")) or (x < 0 and abs(z-h(x+.5)) <= 1)
    s = [(-7, 3, z) for z in range(-14, 3) if stand(-7, 3, z)]; D = set(s); Q = deque(s)
    while Q:
        x, y, z = Q.popleft()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            for c in (0, 1, -1):
                q = (x+a, y+b, z+c)
                if -9 < q[0] < W_ and 0 <= q[1] < D_ and q not in D and stand(*q): D.add(q); Q.append(q)
    return any(k[0] == W_-2 for k in D)
WAYS = ((0, "flat"), (15, "posts"), (30, "steps"))
if __name__ == "__main__":
    P = pieces(); print(len(P), "pieces", {n: tris(f) for n, f in P.items()})
    for side in ("poured", "bolted"):
        for deg, way in WAYS: G, L = small(side, deg, way); f = Posted(G).run(); print(side, deg, way, "blocks", len(G), "tris", tris(f), "posts", sum(v[0].startswith("Post") for v in G.values()), "stairs", sum(v[0] == "Stair" for v in G.values()), "floor", L, "walked", test(G, deg, way))
