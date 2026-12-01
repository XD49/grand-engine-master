# Level Designer: raid routes R1/R2/R3 on the L2 map + S2 forecourt. Writes PNGs to reports/board/img/.
import sys, math
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, Circle, FancyArrowPatch, Ellipse
from matplotlib.lines import Line2D

OUT = sys.argv[1]
E = 23.5; HALF = 112
ORE = {"coal": "#3a3a3a", "iron": "#5b7fa6", "copper": "#c8743a", "aurite": "#d6b23c"}
BG = "#efe9dd"; INK = "#2b2722"; RED = "#a33a2a"; GOLD = "#f0b03a"; ROAD = "#b89f78"
def Y(out): return -E - out

# fixed patches for these pictures (L2 rules): ring 0 (S2 start area), ring 1, ring 2
R0 = [(5, Y(18), "coal", 5, 2), (18, Y(16), "iron", 5, 2), (-13, Y(19), "iron", 5, 2), (-24, Y(21), "copper", 5, 2)]
R1 = [(-44, -62, "copper", 11, 3), (-22, -66, "iron", 11, 3), (22, -63, "iron", 11, 3), (46, -60, "coal", 11, 3), (-56, -38, "aurite", 3, 11), (58, -40, "copper", 3, 11)]
R2 = [(-70, -72, "coal", 7, 7), (-22, -78, "iron", 7, 7), (28, -76, "aurite", 7, 7), (78, -64, "iron", 7, 7), (-84, -48, "copper", 7, 7)]
RUIN = [((-31, Y(0)), (-31, Y(25))), ((-31, Y(25)), (-14, Y(25))), ((-6, Y(25)), (3, Y(25))), ((12, Y(25)), (26, Y(25))), ((33, Y(25)), (33, Y(14))), ((33, Y(9)), (33, Y(0)))]
GATES = {"SW": (-10, Y(25)), "S": (7.5, Y(25)), "SE": (29.5, Y(25)), "E": (33, Y(11.5))}
ROADS = {  # old roads: gate -> edge (draft name: the Ancients' pilgrim roads)
    "S":  [(7.5, Y(25)), (8, -66), (2, -80), (-4, -98), (-6, -112)],
    "SE": [(29.5, Y(25)), (40, -66), (58, -82), (76, -96), (92, -112)],
    "SW": [(-10, Y(25)), (-28, -64), (-50, -74), (-78, -88), (-112, -96)],
}
NEST = (66, -98)

def base(ax, xlim=(-112, 112), ylim=(-112, 4), labels=True):
    ax.set_facecolor("#e7e0d1")
    ax.add_patch(Rectangle((-HALF, -HALF), 2 * HALF, 2 * HALF, fc="#e7e0d1", ec=INK, lw=1, zorder=0))
    # danger band
    ax.add_patch(Rectangle((-HALF, -HALF), 2 * HALF, HALF - 85.5, fc="#7a3b2e", alpha=0.12, zorder=1))
    for x in (-HALF,): pass
    ax.add_patch(Rectangle((-HALF, -HALF), 2 * HALF, 8, fc="#5a4a44", alpha=0.35, zorder=1))
    if labels: ax.text(-HALF + 3, -HALF + 2, "Cold Smoke (map edge)", fontsize=7, color="white", zorder=2)
    # engine + sealed sides
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#6d6458", ec=INK, lw=1, zorder=6))
    ax.plot([-E, E], [-E, -E], color=GOLD, lw=3, zorder=8)
    for (x0, y0, x1, y1) in [(-E, E, E, E), (E, -E, E, E), (-E, -E, -E, E)]:
        ax.plot([x0, x1], [y0, y1], color="#4a443c", lw=2, zorder=8)
    if labels: ax.text(0, -6, "GRAND\nENGINE", color="white", fontsize=7, weight="bold", ha="center", va="center", zorder=9)
    for x, y, o, w, h in R0 + R1 + R2:
        ax.add_patch(Rectangle((x - w / 2, y - h / 2), w, h, fc=ORE[o], ec="#00000055", lw=0.4, zorder=5))
    ax.set_xlim(*xlim); ax.set_ylim(*ylim); ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])

def ruin(ax, lw=4):
    for a, b in RUIN:
        ax.plot([a[0], b[0]], [a[1], b[1]], color="#8a7a63", lw=lw, solid_capstyle="butt", zorder=7)

def arrow(ax, a, b, c=RED, lw=1.6, ls="-", ms=11, z=12, rad=0.0):
    ax.add_patch(FancyArrowPatch(a, b, arrowstyle="-|>", mutation_scale=ms, color=c, lw=lw, ls=ls, zorder=z, connectionstyle=f"arc3,rad={rad}"))

def road(ax, pts, lw=7):
    ax.plot([p[0] for p in pts], [p[1] for p in pts], color=ROAD, lw=lw, solid_capstyle="round", solid_joinstyle="round", zorder=3)
    ax.plot([p[0] for p in pts], [p[1] for p in pts], color="#8f7a58", lw=0.6, ls=(0, (3, 3)), zorder=3)

def star(ax, x, y, s=13):
    ax.plot([x], [y], marker="*", ms=s, color="#ffcf33", mec=RED, mew=1.2, zorder=15)

def nest(ax, x, y):
    ax.add_patch(Circle((x, y), 5.5, fc=RED, ec=INK, lw=0.6, alpha=0.9, zorder=13))
    ax.text(x, y, "nest", color="white", fontsize=6.5, weight="bold", ha="center", va="center", zorder=14)

# ---------- comparison ----------
fig = plt.figure(figsize=(18, 4.9), dpi=100, facecolor=BG)
axs = [fig.add_axes([0.01 + i * 0.33, 0.13, 0.315, 0.72]) for i in range(3)]

# R1 open edge
ax = axs[0]; base(ax); ruin(ax)
for sx in (-80, -45, -10, 25, 60, 90):
    sy = -104
    tgt = min(R0 + R1, key=lambda p: math.hypot(p[0] - sx, p[1] - sy))
    arrow(ax, (sx, sy), (tgt[0], tgt[1] - 2))
ax.plot([-100, 100], [-104, -104], color=RED, lw=1.5, ls=(0, (5, 3)), zorder=11)
for x in (-14, 3, 22): star(ax, x, Y(25))
ax.set_title("R1  Open edge: from anywhere, straight in", fontsize=11.5, weight="bold", color=INK)

# R2 old roads (recommended)
ax = axs[1]; base(ax); ruin(ax)
for k, pts in ROADS.items(): road(ax, pts)
nest(ax, *NEST)
for k in ("S", "SE", "SW"):
    pts = ROADS[k]
    arrow(ax, pts[-1], pts[-2]); arrow(ax, pts[2], pts[1], lw=1.4)
    star(ax, *GATES[k])
arrow(ax, (-60, -108), (-30, -70), lw=1, ls=(0, (3, 2)), ms=8)   # off-line group
arrow(ax, (95, -60), (58, -42), lw=1, ls=(0, (3, 2)), ms=8)
ax.set_title("R2  Old roads: they follow the roads in  (recommended)", fontsize=11.5, weight="bold", color=INK)

# R3 smoke fronts
ax = axs[2]; base(ax); ruin(ax)
for cx, cy in ((-55, -106), (50, -106)):
    ax.add_patch(Ellipse((cx, cy), 50, 22, fc="#5a4a44", alpha=0.45, zorder=4))
    for dx in (-18, -6, 6, 18):
        arrow(ax, (cx + dx, cy + 6), (cx * 0.35 + dx * 0.8, -60), lw=1.2, ms=9)
ax.text(-55, -106, "front A", ha="center", va="center", color="white", fontsize=7, zorder=5)
ax.text(50, -106, "front B (moves each surge)", ha="center", va="center", color="white", fontsize=7, zorder=5)
for x in (-25, -14, 18, 24): star(ax, x, Y(25))
ax.set_title("R3  Smoke fronts: broad swarms from a moving front", fontsize=11.5, weight="bold", color=INK)

fig.text(0.5, 0.94, "Raid routes on the L2 map with the S2 forecourt (south half shown)", ha="center", fontsize=14, weight="bold", color=INK)
items = [Line2D([], [], color=RED, lw=1.6, label="raiders' route"), Line2D([], [], color=RED, lw=1, ls=(0, (3, 2)), label="off-line group (1 in 4)"),
         Line2D([], [], color=ROAD, lw=6, label="old road (flush, 4 m wide)"), Line2D([], [], color="#8a7a63", lw=4, label="forecourt foundation (wall line)"),
         Line2D([], [], marker="*", ls="", color="#ffcf33", mec=RED, ms=12, label="where break-ins happen"),
         Line2D([], [], marker="o", ls="", color=RED, ms=9, label="nest (from tier 1)"),
         Line2D([], [], marker="s", ls="", color="#7a3b2e", alpha=0.4, ms=9, label="danger band")]
fig.legend(handles=items, loc="lower center", ncol=7, fontsize=8.5, frameon=False, bbox_to_anchor=(0.5, 0.01))
fig.savefig(f"{OUT}/Level Designer - raid routes options.png", facecolor=BG)
plt.close(fig)

# ---------- R2 in detail: three moments ----------
fig = plt.figure(figsize=(18, 6.4), dpi=100, facecolor=BG)
axs = [fig.add_axes([0.01 + i * 0.33, 0.33, 0.315, 0.56]) for i in range(3)]
titles = ["~10 min  the first thieves: one road, small groups", "~50 min  the first nest digs in beside the SE road", "~1 h 47  the big raid: two roads, Knockers straight in"]
for i, ax in enumerate(axs):
    base(ax); ruin(ax, 5)
    for k, pts in ROADS.items(): road(ax, pts)
    ax.set_title(titles[i], fontsize=11, weight="bold", color=INK)
# moment 1
ax = axs[0]
pts = ROADS["SE"]
arrow(ax, pts[-1], pts[-2]); arrow(ax, pts[-2], pts[1]); arrow(ax, pts[1], (6.5, Y(21)), rad=0.15)
ax.text(70, -105, "rumble + dust\nfrom here", fontsize=7, color=RED, ha="center")
fig.text(ax.get_position().x0 + 0.01, 0.30, "Walk-in about 14 s\n(88 m at 5 m/s, edge spawn).\nThey leave the road\nat the gate for the\ncoal drill's buffer.", fontsize=9, color=INK, va="top")
star(ax, *GATES["SE"])
# moment 2
ax = axs[1]
nest(ax, *NEST)
arrow(ax, NEST, (58, -82), lw=1.2); arrow(ax, (58, -82), (46, -64), lw=1.2)
ax.add_patch(Circle(NEST, 16, fc="none", ec=RED, ls=(0, (2, 2)), lw=0.8, zorder=12))
fig.text(ax.get_position().x0 + 0.01, 0.30, "A nest digs in 6-12 m off a road\nin the danger band, so you can\nfind it by walking the road.\nRaids from that side now start\nat the nest (shorter walk-in).\nThe roadside patch (coal, ring 1)\nis the first thing it raids.", fontsize=9, color=INK, va="top")
star(ax, *GATES["SE"])
# moment 3
ax = axs[2]
nest(ax, *NEST)
for k in ("S", "SW"):
    pts = ROADS[k]
    for a, b in zip(pts[::-1][:-1], pts[::-1][1:]):
        arrow(ax, a, b, lw=1.8)
    star(ax, *GATES[k], s=16)
# knockers straight in
arrow(ax, (-6, -110), (2, Y(26)), c="#5b1c12", lw=2.6, ms=14)
fig.text(ax.get_position().x0 + 0.01, 0.30, "Two roads at once: you can't\nstand at both gates.\nKnockers walk the straight line\nto the engine and break the wall\nwhere the road meets it.\nWall the gates thick; that's where\nthe fight is.", fontsize=9, color=INK, va="top")
fig.text(0.5, 0.95, "R2 Old roads: how raids read across the first side (Milestone 1)", ha="center", fontsize=14, weight="bold", color=INK)
fig.legend(handles=items + [Line2D([], [], color="#5b1c12", lw=2.6, label="Knocker")], loc="lower center", ncol=8, fontsize=8.5, frameon=False, bbox_to_anchor=(0.5, 0.01))
fig.savefig(f"{OUT}/Level Designer - raid routes R2 moments.png", facecolor=BG)
print("ok")
