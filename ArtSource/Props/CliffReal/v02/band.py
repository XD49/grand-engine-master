# python band.py      lays the lumps on the Level Designer's piece of land (reports/level/ld-cliff-patch-1) and writes band.json.  Needs rims.json from: blender -b -P rims.py
# The rule: rock stands where the land is steeper than 42 degrees. Rows of lumps follow the lines of equal height, each lump looks straight downhill, give or take. Gullies run down through the rows and stay snow.
import json, math, os, random, numpy as np; from scipy import ndimage as nd; import contourpy
H = os.path.dirname(os.path.abspath(__file__)); LD = H+"/../../../../reports/level/ld-cliff-patch-1/"; J = json.load(open(LD+"patch.json")); R = json.load(open(H+"/rims.json")); r = random.Random(5)
h = np.load(LD+"patch_height.npy").astype(float); S = .5; gy, gx = np.gradient(nd.gaussian_filter(h, 6), S); st = np.degrees(np.arctan(np.hypot(*np.gradient(h, S)))); lab, _ = nd.label(st > 42)
at = lambda a, x, y: nd.map_coordinates(a, [np.atleast_1d(np.asarray(y, float)/S), np.atleast_1d(np.asarray(x, float)/S)], order=1, mode="nearest")
SOUTH = lab == lab[int(100/S), int(250/S)]; print("BAND ground steeper than 42: %.0f m2 seen from above, all of it %.0f" % (SOUTH.sum()*S*S, (lab > 0).sum()*S*S), "x", np.where(SOUTH.any(0))[0][[0, -1]]*S, "height %.0f to %.0f" % (h[SOUTH].min(), h[SOUTH].max()))
# gullies: water's own lines, from the top of the steep ground straight down
GUL = np.full(h.shape, 99.); x = 60.; FAN = np.zeros(h.shape); nr = np.random.default_rng(8); low = nd.gaussian_filter(nr.normal(size=h.shape), (22, 40)); low /= low.std(); fine = nd.gaussian_filter(nr.normal(size=h.shape), 5); fine /= fine.std()      # low: where the rock stands thick and where it stands thin
while x < 400:
    ys = np.where(SOUTH[:, int(x/S)])[0]
    if len(ys):
        p = np.array([x, ys[0]*S-6]); w = r.choice((1.4, 2.2, 3.2, 5.)); ph = r.uniform(0, 6); out = 0; Y, X = np.mgrid[0:801, 0:801]*S
        for k in range(160):
            g = np.array([-at(gx, *p)[0], -at(gy, *p)[0]]); g /= np.hypot(*g)+1e-9; n = np.array([-g[1], g[0]]); p = p+g+n*.35*math.sin(k*.16+ph); i, j = int(p[1]/S), int(p[0]/S)
            if not (0 <= i < 801 and 0 <= j < 801): break
            out = out+1 if st[i, j] < 41 and k > 15 else 0
            if out == 5: FAN = np.maximum(FAN, (1.2+.45*w)*np.exp(-(np.hypot(X-p[0], Y-p[1])/(5+1.6*w))**2)); break
            a, b, c, d = max(0, i-24), i+25, max(0, j-24), j+25; GUL[a:b, c:d] = np.minimum(GUL[a:b, c:d], np.hypot(X[a:b, c:d]-p[0], Y[a:b, c:d]-p[1])-w)
    x += r.uniform(24, 62)
foot = np.zeros(h.shape, bool); OUT = []; OI, OJ = np.array([0, 0, 1, 1, -1, 0, -1]), np.array([0, 1, 0, 1, 0, -1, -1])      # a square metre is four points of the land
def tryput(n, x, y, k, jit, need=.55, over=.34):
    t = math.atan2(-at(gx, x, y)[0], at(gy, x, y)[0])+math.radians(jit); c, s = math.cos(t), math.sin(t); P = np.array(R[n]["plan"])*k; X = x+P[:, 0]*c-P[:, 1]*s; Y = y+P[:, 0]*s+P[:, 1]*c
    if X.min() < 1 or Y.min() < 1 or X.max() > 399 or Y.max() > 399: return False
    i, j = (Y/S).astype(int), (X/S).astype(int)
    if (st[i, j] > 42).mean() < need or (low[i, j].mean() < -1.05 and R[n]['w'] > 12) or foot[i, j].mean() > over or (GUL[i, j] < 0).mean() > (.16 if need > .5 else .6): return False
    q = np.array(R[n]["rim"])*k; X = x+q[:, 0]*c-q[:, 1]*s; Y = y+q[:, 0]*s+q[:, 1]*c; z = float(np.min(at(h, X, Y)-q[:, 2]))-.25; foot[np.minimum(i[:, None]+OI, 800), np.minimum(j[:, None]+OJ, 800)] = True; OUT.append(dict(lump=n, x=round(x, 2), y=round(y, 2), z=round(z, 2), turn=round(t, 3), size=round(k, 2), down=round(float(at(h, x, y)[0])-z, 2), south=bool(SOUTH[int(y/S), int(x/S)]))); return True
for q in J["patch"]["finds"]:                                           # first a lump with many ledges at every find, its foot a little below the point
    x, y = q["patch_xy"]; g = np.array([at(gx, x, y)[0], at(gy, x, y)[0]]); g /= np.hypot(*g)
    if not any(tryput(n, x-g[0]*e, y-g[1]*e, k, 0, .4, .34) for n in ("Step", "Corner", "Low") for e in (3.5, 2., 5.) for k in (1.1, .95)): print("NO LUMP at the find", x, y)
z = h[lab > 0].min()+1; T = contourpy.contour_generator(z=nd.gaussian_filter(h, 3)); last = None
while z < h[lab > 0].max():
    for L in T.lines(z):
        L = L*S; d = np.r_[0, np.cumsum(np.hypot(*np.diff(L, axis=0).T))]; u = r.uniform(0, 8); lift = 0
        while u < d[-1]:
            x, y = np.interp(u, d, L[:, 0]), np.interp(u, d, L[:, 1])
            if at((lab > 0).astype(float), x, y)[0] < .5: u += 2; continue
            lift = .6*lift+r.uniform(-3, 3); g = np.array([at(gx, x, y)[0], at(gy, x, y)[0]]); g2 = g/np.hypot(*g)**2; x, y = x+g2[0]*lift, y+g2[1]*lift; big = ["Wall", "Tower", "Broad", "Step", "Fin", "Corner"]; use = {n: sum(o['lump'] == n for o in OUT)/dict(Step=.7).get(n, 1)+r.uniform(0, 3) for n in big}; big = [n for n in sorted(big, key=use.get) if n != last and all(o['lump'] != n or math.dist((o['x'], o['y']), (x, y)) > 15 for o in OUT)]          # the one used least comes first, and never the same one within 15 m+["Low", "Knob"]
            for n in big:
                k = r.uniform(1.3, 1.6) if r.random() < .3 else r.uniform(.85, 1.2)
                if tryput(n, x, y, k, r.gauss(0, 11)): last = n; u += R[n]["w"]*k*.42; break
            u += 2.5
    z += r.uniform(8, 13)
for n in ("Low", "Knob"):                                                # then small ones where bare steep ground is left
    for _ in range(9000):
        x, y = r.uniform(5, 395), r.uniform(5, 395)
        if st[int(y/S), int(x/S)] > 43 and GUL[int(y/S), int(x/S)] > 1: tryput(n, x, y, r.uniform(.8, 1.25), r.gauss(0, 18), .7, .12)
# what the land must do: snow heaped against the rock and a fan of snow under each gully
d = nd.distance_transform_edt(~foot)*S; HEAP = np.where(foot, 1., np.exp(-(d/3.2)**2))*np.clip(1.05+.45*fine, .25, 2.)+FAN*(1+.12*fine); HEAP = nd.gaussian_filter(HEAP, 2); np.save(H+"/heap.npy", HEAP.astype("f2")); print("HEAP most %.1f m, half of the foot over %.1f m" % (HEAP.max(), np.median(HEAP[(d > 0) & (d < 1)])))
json.dump(OUT, open(H+"/band.json", "w"), indent=0); s = [o for o in OUT if o["south"]]
print("LUMPS all", len(OUT), "south band", len(s), {n: sum(o["lump"] == n for o in s) for n in R}, "covered %.2f of the band" % foot[SOUTH].mean(), "sunk", np.percentile([o["down"] for o in s], (0, 50, 100)).round(1))
tri = lambda q, e: sum(R[o["lump"]]["tris"+e] for o in q); print("TRIANGLES near, mid, far: south", *[tri(s, e) for e in ("", "_mid", "_far")], "all", *[tri(OUT, e) for e in ("", "_mid", "_far")])
