# python cut_ground.py <folder with gN_0.bin> [more folders]      cuts 41 x 41 m of the Level Designer's 1 m land (LD-WRECK-SEEN-1) round each place of the small wreck, turned so that +Y runs down the hill -> ground.npz
import sys, os, json, numpy as np; from scipy.ndimage import map_coordinates; H = os.path.dirname(os.path.abspath(__file__)); W = json.load(open(H+"/../../../../reports/level/ld-wreck-seen-1/wreck_places.json"))["worlds"]; O = {}
for w in W:
    p = w.get("soonest_from_pilot"); s = w["seed"]; f = next((d+f"/g{s}_0.bin" for d in sys.argv[1:] if os.path.exists(d+f"/g{s}_0.bin")), None)
    if not p or not f: print("SKIP", s, bool(p), bool(f)); continue
    h = np.fromfile(f, "<f4").reshape(3, 2001, 2001)[0].astype(float); x, z = p["xz"]; at = lambda e, n: map_coordinates(h, [np.asarray(n)+1000, np.asarray(e)+1000], order=1); g = np.arange(-7, 8); E, N = np.meshgrid(x+g, z+g); q = at(E, N); c = np.linalg.lstsq(np.c_[E.ravel()-x, N.ravel()-z, np.ones(E.size)], q.ravel(), rcond=None)[0]
    off = abs(q-(c[0]*(E-x)+c[1]*(N-z)+c[2])).max(); sl = np.hypot(*c[:2]); d = -c[:2]/sl; v = np.arange(-20, 21.); X, Y = np.meshgrid(v, v)            # local: y down the hill, x to its right hand; the place is the middle of the wreck, y = 3.7
    L = at(x+X*d[1]+(Y-3.7)*d[0], z-X*d[0]+(Y-3.7)*d[1]); O[str(s)] = np.r_[[[np.degrees(np.arctan(sl)), off]+[0]*39], L-c[2]]; print("SEED", s, "slope %.0f hump %.2f" % (np.degrees(np.arctan(sl)), off), "LD says", p["slope"], p["hump"])
np.savez_compressed(H+"/ground.npz", **O)
