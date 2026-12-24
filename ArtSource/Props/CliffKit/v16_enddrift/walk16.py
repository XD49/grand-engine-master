# python walk16.py <ld-cliff-test-2>      can he walk up the end drifts? 0.5 m grid, only where the surface is 42 degrees or less, from the ground in front. Before and after. Rock counts as snow at its top (kinder to the walker than the real rock)
import sys, csv, json, math, numpy as np; sys.path.insert(0, __file__.replace("\\", "/").rsplit("/", 1)[0]); import drift16 as D
R = sys.argv[1]; J = json.load(open(R+"/ground.json")); G = np.fromfile(R+"/ground.bin", "<f4").reshape(J["nz"], J["nx"], 2)[:, :, 0].astype(float); c = J["cell"]; X, Z = np.meshgrid(J["x0"]+np.arange(J["nx"])*c, J["z0"]+np.arange(J["nz"])*c)
def flood(H, seed, box):
    gy, gx = np.gradient(H, c); sl = np.hypot(gx, gy); ok = np.zeros(H.shape, bool); ok[seed] = True; st = [seed]
    while st:
        i, j = st.pop()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)):
            p, q = i+a, j+b
            if 0 <= p < H.shape[0] and 0 <= q < H.shape[1] and box[p, q] and not ok[p, q] and sl[p, q] <= math.tan(math.radians(42)): ok[p, q] = True; st.append((p, q))
    return ok
for p in csv.DictReader(open(R+"/pieces.csv")):
    if p["row"] == "1" and "Steep_End_" in p["file"]:
        s = p["file"][-1]; k = "S" if s == "L" else "W"; m = -1 if s == "L" else 1; a = math.radians(float(p["turn"])-180); dx, dz = X-float(p["x"]), Z-float(p["z"]); x = m*(dx*math.cos(a)-dz*math.sin(a)); y = dx*math.sin(a)+dz*math.cos(a); f = float(p["height"])
        box = (x > -14) & (x < 60) & (y > -45) & (y < 4) & ~((y > -1.5) & (x < 6)); bankarea = np.hypot(x-D.C0[0], y-D.C0[1]) < 24; q = np.argmin(np.hypot(x-10, y+44)); seed = np.unravel_index(q, X.shape); H1 = np.maximum(G, D.snow(k, x, y)+f)
        for n, H in (("before", G), ("after", H1)): ok = flood(H, seed, box) & bankarea; print("WALK", p["stretch"], s, k, n, "highest he reaches on the bank: %.1f m over the foot; the crest is %.1f" % ((H[ok].max() if ok.any() else np.nan)-f, H[bankarea & box].max()-f))
        print("   cap over the ground inside 20 m of the crest: least %.2f m" % (H1-G)[(np.hypot(x-D.C0[0], y-D.C0[1]) < 20) & (y < 0) & (x > 6)].min(), "| gap to raw cap %.2f" % (D.snow(k, x, y)+f-G)[(np.hypot(x-D.C0[0], y-D.C0[1]) < 18) & (y < 0) & (x > 6)].min())
