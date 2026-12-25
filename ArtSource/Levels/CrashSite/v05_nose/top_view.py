# python top_view.py <top5.json from check_walk.py> <out jpg>      the nose's open end from above as it lies on seed 1, with both colliders and the 14 walks
import json, sys, numpy as np, matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt; from matplotlib.tri import Triangulation; from matplotlib.patches import Circle
D = json.load(open(sys.argv[1])); fig, ax = plt.subplots(1, 2, figsize=(17, 8.6), facecolor="white")
for a, k, title in ((ax[0], "v03", "BEFORE (v03, in the game now)"), (ax[1], "v05", "AFTER (v05)")):
    for n, (v, T) in D[k]["snow"].items():
        v = np.array(v); T = np.array(T); top = T[[np.cross(v[t[1]]-v[t[0]], v[t[2]]-v[t[0]])[2] > 1e-6 and v[t][:, 2].min() > -.5 for t in T]]; tr = Triangulation(v[:, 0], v[:, 1], top)
        a.tricontourf(tr, v[:, 2], levels=[.02, .15, .3, .5, .8, 1.2, 1.7], cmap="Blues", vmin=-.3, vmax=1.7, zorder=1); a.triplot(tr, color="#5b87b5", lw=.4, zorder=2)
    for h, w in (("0.3", 2.8), ("1.0", 1.4), ("1.7", .8)):
        for q in D[k]["steel"][h]: a.plot(*zip(*q), color="#b3261e", lw=w, zorder=4)
    st = 0
    for w in D[k]["walks"]:
        a.plot(*zip(*w["line"]), color="#0a6b2d" if not w["stops"] else "#e08a00", lw=1.3, zorder=3)
        for s in w["stops"]: st += 1; a.add_patch(Circle(s, .39, fill=False, ec="k", lw=1.3, zorder=5))
    a.set_title(f"{title}: {st} of 14 walks come to a full stop", fontsize=15); a.set_xlim(20.6, 28); a.set_ylim(28, 34.6); a.set_aspect("equal"); a.set_xlabel("metres"); a.grid(alpha=.3)
    a.annotate("the end of the right wall", (24.6, 30.1) if k == "v03" else (24.6, 31.4), (25.5, 32.6), fontsize=12, arrowprops=dict(arrowstyle="->"), zorder=6); a.text(26.3, 30.1, "from the\nwood pile", fontsize=11, zorder=6, bbox=dict(fc="white", ec="none", alpha=.8)); a.text(22.7, 33.9, "into the nose", fontsize=11, zorder=6, bbox=dict(fc="white", ec="none", alpha=.8))
fig.suptitle("Blue = solid snow, darker is higher.   Red = solid steel at 0.3 m (thick), 1.0 m and 1.7 m (thin) over the snow.   Green = a walk, orange = a walk that stops, ring = his body (0.78 m) where it first stops.", fontsize=12); fig.tight_layout(); fig.savefig(sys.argv[2], dpi=85)
