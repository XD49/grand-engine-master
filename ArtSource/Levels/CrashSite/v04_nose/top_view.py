# python top_view.py <two.json: the solid shapes of v03 and v04> <out jpg>      top view with the colliders drawn
import json, sys, numpy as np, matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt; from matplotlib.tri import Triangulation; from matplotlib.patches import Circle
D = json.load(open(sys.argv[1])); fig, ax = plt.subplots(1, 2, figsize=(17, 9.6), facecolor="white")
def cut(v, T, h):
    for t in T:
        p = v[t]; d = p[:, 2]-h; q = [(p[i]+(p[(i+1) % 3]-p[i])*d[i]/(d[i]-d[(i+1) % 3]))[:2] for i in range(3) if d[i]*d[(i+1) % 3] < 0]
        if len(q) == 2: yield q
for a, k, title in ((ax[0], "old", "BEFORE (v03): the solid snow runs into the right wall"), (ax[1], "new", "AFTER (v04): the solid snow stops short of it")):
    for n, (v, T) in D[k].items():
        v = np.array(v); T = np.array(T)
        if n.startswith("COL"):
            top = T[[np.cross(v[t[1]]-v[t[0]], v[t[2]]-v[t[0]])[2] > 1e-6 and v[t][:, 2].min() > -.5 for t in T]]; c = a.tricontourf(Triangulation(v[:, 0], v[:, 1], top), v[:, 2], levels=[.02, .15, .3, .5, .8, 1.2, 1.7], cmap="Blues", vmin=-.3, vmax=1.7, zorder=1); a.triplot(Triangulation(v[:, 0], v[:, 1], top), color="#5b87b5", lw=.5, zorder=2)
        else:
            for h, w in ((.3, 2.6), (1., 1.2), (1.7, .7)):
                for q in cut(v, T, h): a.plot(*zip(*q), color="#b3261e", lw=w, zorder=3)
    a.add_patch(Circle((24.65, 29.52), .39, fill=False, ec="k", lw=2, zorder=5)); a.annotate("where he was held on seed 1\n(ring = his body, 0.78 m)", (24.95, 29.25), (24.3, 27.15), fontsize=12, arrowprops=dict(arrowstyle="->"), zorder=6)
    if k == "new": a.annotate("", (24.02, 30.5), (22.62, 30.75), arrowprops=dict(arrowstyle="<->", lw=2, color="#0a6b2d"), zorder=6); a.text(22.62, 30.95, "1.40 m", color="#0a6b2d", fontsize=13, weight="bold", zorder=6)
    a.text(22.3, 35.45, "bulkhead door", fontsize=11, ha="left"); a.text(18.1, 36.2, "blue = solid snow, darker = higher\nred = solid steel at 0.3, 1.0 and 1.7 m", fontsize=11, bbox=dict(fc="white", ec="none", alpha=.9), zorder=7)
    a.set_title(title, fontsize=14); a.set_xlim(18, 28); a.set_ylim(26.9, 36.9); a.set_aspect("equal"); a.set_xlabel("metres"); a.grid(alpha=.3)
fig.suptitle("The nose's open end from above, drawn from the two collision files (level ground; the game leans the hull with the slope)", fontsize=13); fig.tight_layout(); fig.savefig(sys.argv[2], dpi=85)
