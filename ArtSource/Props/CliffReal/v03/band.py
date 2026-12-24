# python band.py [seed]     ART-CLIFF-REAL-3: the same eight lumps as v02, laid as a composition: a few giants, middle ones leaning on them, many small ones spilling down, and two snow paths through the band.
# Writes band.json (lump, place, turn, size, mesh) and heap.npy (what the land must add or take away, 0.5 m a point: heaped snow, fans and the benches of the paths). Reads the lumps' edges from ../v02/rims.json
import json, math, os, random, sys, numpy as np; from scipy import ndimage as nd; from scipy.spatial import cKDTree
H = os.path.dirname(os.path.abspath(__file__)); LD = H+"/../../../../reports/level/ld-cliff-patch-1/"; J = json.load(open(LD+"patch.json")); R = json.load(open(H+"/../v02/rims.json")); R.update(json.load(open(H+"/rims_path.json"))); SEED = int(sys.argv[1]) if len(sys.argv) > 1 else 5; r = random.Random(SEED); S = .5
h = np.load(LD+"patch_height.npy").astype(float); sm = nd.gaussian_filter(h, 12); gy, gx = np.gradient(nd.gaussian_filter(h, 6), S); st = np.degrees(np.arctan(np.hypot(*np.gradient(h, S)))); lab, _ = nd.label(st > 42); SOUTH = lab == lab[200, 500]; ridge = -nd.gaussian_laplace(h, 16); ridge /= ridge.std(); Y, X = np.mgrid[0:801, 0:801]*S
at = lambda a, x, y: nd.map_coordinates(a, [np.atleast_1d(np.asarray(y, float)/S), np.atleast_1d(np.asarray(x, float)/S)], order=1, mode="nearest"); on = lambda a, x, y: a[min(800, max(0, int(y/S))), min(800, max(0, int(x/S)))]
def up(x, y): g = np.array([at(gx, x, y)[0], at(gy, x, y)[0]]); s = np.hypot(*g)+1e-9; return g/s, s
# ---- the paths: a line that climbs 19 degrees across the hill, whatever the hill does under it. Its bench is 3 m wide, cut on the upper side and filled on the lower
GRADE = math.tan(math.radians(19)); PATH = []
for x, y, side in ((196., 137., 1), (172., 152., -1)):
    p = np.array([x, y]); L = [p.copy()]; flat = 0; u = np.array([side*1., 0])
    for k in range(700):
        g, s = up(*p); c = min(1, GRADE/s); t = np.array([-g[1], g[0]]); t = t if t @ u > 0 else -t; u = .85*u+.15*(g*c+t*math.sqrt(1-c*c)); u /= np.hypot(*u); p = p+u*S; L.append(p.copy()); flat = flat+1 if on(st, *p) < 36 and k > 120 else 0
        if flat > 24 or not (4 < p[0] < 396 and 4 < p[1] < 396): break
    PATH.append(np.array(L))
D = np.full(h.shape, 99.); PZ = np.zeros(h.shape)
for L in PATH:
    z = nd.gaussian_filter1d(at(h, L[:, 0], L[:, 1]), 8, mode="nearest"); u = np.linspace(0, len(L)-1, len(L)*6); Lx, Ly, Lz = [np.interp(u, range(len(L)), a) for a in (L[:, 0], L[:, 1], z)]; d, i = cKDTree(np.c_[Lx, Ly]).query(np.c_[X.ravel(), Y.ravel()], distance_upper_bound=12, workers=-1); i = np.minimum(i, len(u)-1); d = np.minimum(d, 99).reshape(h.shape); k = d < D; D = np.where(k, d, D); PZ = np.where(k, Lz[i].reshape(h.shape), PZ)
    print("PATH %.0f m long, from %.0f to %.0f m high, x %.0f to %.0f" % (len(L)*S, z[0], z[-1], L[0, 0], L[-1, 0]))
w = np.clip((4.2-D)/2.6, 0, 1); w = w*w*(3-2*w); bench = lambda a: a*(1-w)+PZ*w; HB = np.minimum(h, bench(h))          # rocks are seated on the lower of the two
# ---- gullies, as in v02
GUL = np.full(h.shape, 99.); x = 60.; FAN = np.zeros(h.shape); nr = np.random.default_rng(8); fine = nd.gaussian_filter(nr.normal(size=h.shape), 5); fine /= fine.std()
while x < 400:
    ys = np.where(SOUTH[:, int(x/S)])[0]
    if len(ys):
        p = np.array([x, ys[0]*S-6]); wd = r.choice((2.2, 3.5, 6., 8.)); ph = r.uniform(0, 6); out = 0
        for k in range(160):
            g = -up(*p)[0]; n = np.array([-g[1], g[0]]); p = p+g+n*.35*math.sin(k*.16+ph)
            if not (0 <= p[0] < 400 and 0 <= p[1] < 400): break
            out = out+1 if on(st, *p) < 41 and k > 15 else 0
            if out == 5: FAN = np.maximum(FAN, (1.2+.35*wd)*np.exp(-(np.hypot(X-p[0], Y-p[1])/(5+1.4*wd))**2)); break
            GUL = np.minimum(GUL, np.hypot(X-p[0], Y-p[1])-wd)
    x += r.uniform(45, 80)
BIG = np.zeros(h.shape, bool); SMALL = BIG.copy(); KM = np.zeros(h.shape); OUT = []
def tryput(n, x, y, k, jit, need=.5, over=.25, gul=.16, minst=42, kind="", deep=99, clear=1.6):
    g, _ = up(x, y); t = math.atan2(-g[0], g[1])+math.radians(jit); c, s = math.cos(t), math.sin(t); q = max(1, math.ceil(k*2)); o = (np.arange(q)+.5)/q-.5; P = (np.array(R[n]["plan"], float)[:, None, None, :]+np.stack(np.meshgrid(o, o), -1)[None]).reshape(-1, 2)*k; px, py = x+P[:, 0]*c-P[:, 1]*s, y+P[:, 0]*s+P[:, 1]*c
    if px.min() < 1 or py.min() < 1 or px.max() > 399 or py.max() > 399: return False
    i, j = (py/S).astype(int), (px/S).astype(int)
    if (st[i, j] > minst).mean() < need or (BIG|SMALL)[i, j].mean() > over or (GUL[i, j] < 0).mean() > gul or (D[i, j] < clear).any(): return False
    q = np.array(R[n]["rim"])*k; rx, ry = x+q[:, 0]*c-q[:, 1]*s, y+q[:, 0]*s+q[:, 1]*c; z = float(np.min(at(HB, rx, ry)-q[:, 2]))-.12-.1*min(k, 1.5); dn = float(at(h, x, y)[0])-z
    if dn > deep*k: return False
    (BIG if k > .7 else SMALL)[i, j] = True; KM[i, j] = np.maximum(KM[i, j], k); OUT.append(dict(lump=n, x=round(x, 2), y=round(y, 2), z=round(z, 2), turn=round(t, 3), size=round(k, 2), down=round(dn, 2), south=bool(on(SOUTH, x, y)), mesh="" if k > .7 else "_Mid", kind=kind)); return True
# ---- 1. a lump with many ledges at every find, as in v02
for q in J["patch"]["finds"]:
    x, y = q["patch_xy"]; g, _ = up(x, y)
    if not any(tryput(n, x-g[0]*e, y-g[1]*e, k, 0, .4, .34, .6, kind="find") for n in ("Step", "Corner", "Low") for e in (3.5, 2., 5.) for k in (1.1, .95)): print("NO LUMP at the find", x, y)
# ---- 2. the giants: few, far apart, on the noses of the hill, no two of one kind side by side
GI = []; want = ["Tower", "Corner", "Fin", "Wall", "Broad"]; sz = dict(Tower=(2.1, 2.7), Corner=(2.4, 3.1), Fin=(2.4, 3.2), Wall=(1.7, 2.1), Broad=(1.8, 2.3)); C = [(x, y) for x in range(6, 396, 4) for y in range(6, 396, 4) if on(lab, x, y) > 0 and on(GUL, x, y) > 0]; C.sort(key=lambda p: -on(ridge, *p)-r.uniform(0, 1.6))
for x, y in C:
    if any(math.dist((x, y), g[:2]) < 44 for g in GI): continue
    for n in sorted(want, key=lambda n: (sum(g[2] == n for g in GI), r.random())):
        k = r.uniform(*sz[n])
        if tryput(n, x, y, k, r.gauss(0, 12), .62, .12, .12, kind="giant", deep=2.2): GI.append((x, y, n, k)); break
print("GIANTS", [(g[0], g[1], g[2], round(g[3], 1), "%.0f m high" % (dict(Tower=17, Corner=11, Fin=12.5, Wall=15, Broad=12)[g[2]]*g[3])) for g in GI])
# ---- 4. rocks along the paths: a broken wall above, a low curb below
for L in PATH:
    i = 12
    while i < len(L)-8:
        p = L[i]; g, _ = up(*p)
        if r.random() < .8:                                             # as near to the walking line as it goes, so its foot stands on the flat of the bench and not on the slope
            n, k, jit = r.choice(("Knob", "Low", "Fin", "Corner", "Step", "Tower")), r.choice((.4, .55, .7, .9, 1.15)), r.gauss(0, 14)
            for e in np.arange(1.8, 9, .3):
                if tryput(n, *(p+g*e), k, jit, 0, .3, .5, 34, "path", clear=2.): break
        if r.random() < .8: k = r.uniform(.24, .55); tryput(r.choice(("Knob", "Low", "Knob", "Step")), *(p-g*(2.+7*k)), k, r.gauss(0, 25), .2, .3, .6, 34, "path")
        i += int(r.uniform(4, 13))
# ---- 3. the middle ones lean on one side of a giant and thin out away from it
ME = []
for x, y, n0, k0 in GI:                                                  # first the giant is rooted: rocks against both of its lower flanks, so it grows out of the hill and is not a ball on the snow
    g, _s = up(x, y); t = np.array([-g[1], g[0]]); W = R[n0]["w"]*k0
    for a, b in ((-.34, -.8), (.34, -.8), (-.52, 3), (.52, 3), (0, -3.5), (-.6, 9), (.6, 9)):
        for _ in range(12):
            q = np.array([x, y])+t*(a*W+r.uniform(-2, 2))+g*(b+r.uniform(-2, 2)); n = r.choice(("Broad", "Step", "Corner", "Fin", "Low", "Tower")); k = r.uniform(.72, 1.35)
            if 5 < q[0] < 395 and 5 < q[1] < 395 and tryput(n, *q, k, r.gauss(0, 14), .3, .6, .3, 38, kind="middle"): ME.append((*q, n, k)); break
for x, y, n0, k0 in GI:
    side = r.choice((-1, 1)); W = R[n0]["w"]*k0; last = None; got = 0; most = r.choice((3, 5, 8, 10))
    for _ in range(160):
        if got >= most: break
        g, _s = up(x, y); t = np.array([-g[1], g[0]])*side*(1 if r.random() < .8 else -1); a = W*.45+r.expovariate(1/11); b = r.uniform(-.5, .8)*26; q = np.array([x, y])+t*a+g*b; n = r.choice([m for m in ("Tower", "Broad", "Step", "Fin", "Corner", "Wall", "Low") if m != last]); k = max(.75, 1.45-a/60)*r.uniform(.75, 1.15)
        if 5 < q[0] < 395 and 5 < q[1] < 395 and tryput(n, *q, k, r.gauss(0, 15), .5, .36, kind="middle"): last = n; ME.append((*q, n, k)); got += 1
R0 = list(ME)
for _ in range(500):                                                     # and a few alone, so the clusters do not look counted
    x, y = r.uniform(5, 395), r.uniform(5, 395)
    if len(ME) < len(R0)+16 and on(lab, x, y) > 0 and all(math.dist((x, y), m[:2]) > 17 for m in ME+GI): n = r.choice(("Fin", "Corner", "Step", "Low", "Tower")); k = r.uniform(.75, 1.25); tryput(n, x, y, k, r.gauss(0, 18), .6, .05, kind="middle") and ME.append((x, y, n, k))
# ---- 5. the small ones: thick at the foot of the big ones, thinner outward, some rolled out onto the open snow
for x, y, n0, k0 in GI+ME:
    W = R[n0]["w"]*k0
    for _ in range(int((16 if k0 > 1.6 else 4)*r.uniform(.5, 1.6))):
        g, _s = up(x, y); t = np.array([-g[1], g[0]]); q = np.array([x, y])+t*r.gauss(0, .42)*W-g*(r.expovariate(1/(3.5+4*k0))-1.); k = min(.7, .16+r.expovariate(1/.16))
        if 5 < q[0] < 395 and 5 < q[1] < 395: tryput(r.choice(("Knob", "Low", "Knob", "Fin", "Step", "Corner")), *q, k, r.gauss(0, 32), .5, .4, .5, 27, "small")
# ---- 6. beside the paths: a lump whose foot stood on the slope just over the path showed that foot as hanging points. Those lumps go (never a giant, never one at a find), and rocks with a level foot stand on the path's flat instead
r2 = random.Random(SEED+100); FOOT = np.zeros(h.shape); gone = []; KEEP = np.zeros(h.shape, bool)
def wp(o):
    q = max(1, math.ceil(o["size"]*2)); u = (np.arange(q)+.5)/q-.5; P = (np.array(R[o["lump"]]["plan"], float)[:, None, None, :]+np.stack(np.meshgrid(u, u), -1)[None]).reshape(-1, 2)*o["size"]; c, s = math.cos(o["turn"]), math.sin(o["turn"]); return o["x"]+P[:, 0]*c-P[:, 1]*s, o["y"]+P[:, 0]*s+P[:, 1]*c
for o in OUT:
    x, y = wp(o); i, j = (y/S).astype(int), (x/S).astype(int); over_ = h[i, j] > PZ[i, j]
    if o["kind"] not in ("giant", "find") and over_.mean() > .5 and D[i, j].min() < 5.5: gone.append(o)
OUT[:] = [o for o in OUT if not any(o is q for q in gone)]; new = 0
BIG[:] = SMALL[:] = False; KM[:] = 0
for o in OUT: x, y = wp(o); i, j = (y/S).astype(int), (x/S).astype(int); (BIG if o["size"] > .7 else SMALL)[i, j] = True; KM[i, j] = np.maximum(KM[i, j], o["size"]); KEEP[i, j] |= o["kind"] in ("giant", "find")
KEEP = nd.binary_dilation(KEEP, iterations=5)
for L in PATH:
    s_ = 5.; last = None; z = nd.gaussian_filter1d(at(h, L[:, 0], L[:, 1]), 8, mode="nearest")
    while True:
        n = r2.choice([q for q in ("PathLong", "PathTall", "PathLow", "PathLong") if q != last]); k = r2.uniform(.75, 1.25); half = R[n]["w"]*k/2; i = int((s_+half)/S)
        if i+int(half/S) >= len(L)-4: break
        t = L[min(i+4, len(L)-1)]-L[i-4]; t /= np.hypot(*t); g, _ = up(*L[i]); m = np.array([-t[1], t[0]]); m = m if m @ g > 0 else -m; e = 2.15+r2.uniform(0, .3); x, y = L[i]+m*e
        if at(h, *(L[i]+m*7))[0]-z[i] > 3.2:                                 # only where the hill does stand over the path
            a = math.atan2(-m[0], m[1])+math.radians(r2.gauss(0, 4)); o = dict(lump=n, x=round(x, 2), y=round(y, 2), z=round(float(z[i])-.4*k, 2), turn=round(a, 3), size=round(k, 2), down=0, south=True, mesh="", kind="wall"); OUT.append(o); new += 1; last = n
            u = (X-x)*t[0]+(Y-y)*t[1]; v = (X-x)*m[0]+(Y-y)*m[1]; FOOT = np.maximum(FOOT, np.clip((half-.2-np.abs(u))/1., 0, 1)*np.clip((1.3-v)/.8, 0, 1)*(v > -3)*(D < 5))
        s_ += 2*half*r2.uniform(.86, 1.)+(r2.uniform(2.5, 8) if r2.random() < .4 else 0)
FOOT[KEEP] = 0; print("BESIDE THE PATHS", len(gone), "lumps with a foot on the slope taken away,", new, "rocks with a level foot put in")
# the snow drifts higher and wider against a bigger rock, so its foot is buried and not seen as hanging points
dB, (iB, jB) = nd.distance_transform_edt(~BIG, return_indices=True); KS = nd.gaussian_filter(KM[iB, jB], 3); A = (.25+1.15*KS)*np.exp(-(dB*S/(1.6+2.*KS))**2)*np.clip(1.05+.35*fine, .45, 1.8); B = .3*np.exp(-(nd.distance_transform_edt(~SMALL)*S/.9)**2); HEAP = nd.gaussian_filter(np.maximum(np.maximum(A, B)+FAN*(1+.12*fine), 0), 1.6); FIN = bench(h+HEAP); FIN = np.where(h > PZ, FIN*(1-FOOT)+PZ*FOOT, FIN); np.save(H+"/heap.npy", (FIN-h).astype("f2")); np.save(H+"/paths.npy", np.concatenate([np.c_[L, np.full(len(L), i)] for i, L in enumerate(PATH)]))
for i, L in enumerate(PATH):
    z = at(FIN, L[:, 0], L[:, 1]); al = np.degrees(np.arctan(np.abs(np.diff(nd.uniform_filter1d(z, 5)))/S)); n = np.gradient(L, axis=0); n = np.c_[-n[:, 1], n[:, 0]]/np.hypot(*n.T)[:, None]; cr = np.degrees(np.arctan(np.abs(at(FIN, *(L+n*1.2).T)-at(FIN, *(L-n*1.2).T))/2.4)); print("PATH", i+1, "steepest along %.0f deg, half %.0f, worst tilt sideways %.0f deg, half %.0f" % (al.max(), np.median(al), cr.max(), np.median(cr)))
print("CUT deepest %.1f m, fill highest %.1f m" % ((FIN-h).min(), (FIN-h)[D < 4].max()))
json.dump(OUT, open(H+"/band.json", "w"), indent=0); so = [o for o in OUT if o["south"]]; foot = BIG | SMALL; tri = lambda q: sum(R[o["lump"]]["tris"+o["mesh"].lower()] for o in q)
for nm, q in (("south", so), ("all", OUT)): k = np.array([o["size"] for o in q]); print(nm, len(q), "giants", sum(o["kind"] == "giant" for o in q), "middle", int(((k > .7) & (k < 1.65)).sum()), "small", int((k <= .7).sum()), "size %.2f to %.2f" % (k.min(), k.max()), "triangles", tri(q))
print("rock hides %.2f of the south band" % foot[SOUTH].mean())
