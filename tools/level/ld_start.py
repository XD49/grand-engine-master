# Level Designer: the start area (south forecourt) for the 15 tutorial lessons, options S1/S2/S3, at L2 ring distances.
import sys, math
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, Circle, FancyArrowPatch
from matplotlib.lines import Line2D

OUT = sys.argv[1]
E = 23.5                      # engine edge (1.5x); south face at y = -E
ORE = {"coal": "#3a3a3a", "iron": "#5b7fa6", "copper": "#c8743a", "aurite": "#d6b23c"}
BG = "#efe9dd"; INK = "#2b2722"; RED = "#a33a2a"; GOLD = "#f0b03a"
def Y(out): return -E - out    # metres out from the south face -> world y

def pair(ax, x, out, ore, rot=False):
    # two 2x2 veins with a 1-tile lane; centred on x, near edge at `out` metres
    if not rot:
        for dx in (-2.5, 0.5):
            ax.add_patch(Rectangle((x + dx, Y(out) - 2), 2, 2, fc=ORE[ore], ec="#00000066", lw=0.5, zorder=5))
    else:
        for dy in (0, 3):
            ax.add_patch(Rectangle((x - 1, Y(out) - 2 - dy), 2, 2, fc=ORE[ore], ec="#00000066", lw=0.5, zorder=5))

def line3(ax, x, out, ore):
    for dx in (-5.5, -1.5, 2.5):
        ax.add_patch(Rectangle((x + dx, Y(out) - 3), 3, 3, fc=ORE[ore], ec="#00000066", lw=0.5, zorder=5))

def belt(ax, pts, c="#7d6b4f"):
    ax.plot([p[0] for p in pts], [p[1] for p in pts], color=c, lw=2.2, ls=(0, (2, 1.2)), zorder=4, solid_capstyle="butt")

def badge(ax, x, y, n, c="#2b2722"):
    ax.add_patch(Circle((x, y), 1.6, fc=c, ec="white", lw=0.8, zorder=20))
    ax.text(x, y, str(n), color="white", ha="center", va="center", fontsize=7, weight="bold", zorder=21)

def base(ax, title, opts):
    ax.set_facecolor("#e7e0d1")
    ax.set_xlim(-48, 48); ax.set_ylim(Y(50), -E + 10)
    # power field at start (south rectangle, field_base_m 46 from centre)
    ax.add_patch(Rectangle((-29.5, -46), 59, 46 - E, fc="#f0b03a14", ec="#d08a2c", ls=(0, (4, 3)), lw=1.1, zorder=2))
    # reserve ring / yard edge
    ax.plot([-48, 48], [Y(14.5), Y(14.5)], color="#6b6b6b", ls=(0, (2, 2)), lw=0.8, zorder=2)
    ax.text(46, Y(14.5) + 0.8, "yard edge (reserve 14.5 m)", ha="right", fontsize=6.5, color="#555")
    # 2x outline
    ax.plot([-30.5, 30.5], [-30.5, -30.5], color=INK, ls=(0, (3, 2)), lw=0.8, zorder=3)
    ax.text(-30, -30.0, "2x face", fontsize=6.5, color=INK, va="bottom")
    # ring 1 band glimpse
    ax.add_patch(Rectangle((-48, Y(42)), 96, 12, fc="#c9b46a", alpha=0.25, zorder=1))
    ax.text(-46, Y(31.5), "ring 1 (30-38 m)", fontsize=7, color="#6b5a20", va="top")
    # engine face, stepped
    ax.add_patch(Rectangle((-E, -E), 2 * E, 12, fc="#6d6458", ec=INK, lw=1, zorder=6))
    for k in (3.5, 7):
        ax.plot([-E + k, E - k], [-E + k, -E + k], color="#8f8577", lw=0.8, zorder=7)
    ax.plot([-E, E], [-E, -E], color=GOLD, lw=3.5, zorder=8)
    ax.text(14, -E + 6.5, "GRAND ENGINE (south face, open)", color="white", fontsize=7.5, weight="bold", ha="center", zorder=9)
    # pulpit (3x3, 2 m set back) and stair along the face to the west, foot at -7..-8
    ax.add_patch(Rectangle((-1.5, -E + 0.2), 3, 3, fc="#b9ab92", ec=INK, lw=0.7, zorder=9))
    ax.text(0, -E + 1.7, "lever", fontsize=5.5, ha="center", va="center", zorder=10)
    ax.add_patch(Rectangle((-8, -E + 0.2), 6.5, 1.5, fc="#a89a80", ec=INK, lw=0.5, hatch="||||", zorder=9))
    ax.add_patch(Rectangle((-8.5, Y(3)), 2, 3, fc="none", ec=INK, lw=0.6, hatch="////", zorder=9))
    ax.text(-7.5, Y(3.8), "stair\napron", fontsize=5.5, ha="center", va="top", zorder=9)
    # tray (3 wide x 2 deep) + mouths
    ax.add_patch(Rectangle((-1.5, Y(2)), 3, 2, fc="#f7d27a", ec=INK, lw=0.6, zorder=9))
    ax.text(0, Y(2.6), "tray", fontsize=6, ha="center", va="top", zorder=9)
    for off, c, lab in [(5, ORE["coal"], "fuel"), (10, ORE["iron"], "ore"), (-11, ORE["iron"], "ore")]:
        ax.add_patch(Rectangle((off - 0.5, Y(1)), 1, 1, fc=c, ec="white", lw=0.6, zorder=9))
        ax.text(off, Y(1.4), lab, fontsize=5.5, ha="center", va="top", zorder=9)
    ax.set_title(title, fontsize=11.5, weight="bold", color=INK, pad=6)
    ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])
    # scale bar
    ax.plot([-46, -36], [Y(48), Y(48)], color=INK, lw=2); ax.text(-41, Y(47), "10 m", ha="center", fontsize=6.5)

def wake_and_pile(ax):
    # spilled pile between fuel and ore mouths, 3-5 m out; you wake 2 m west of it
    for i, (dx, dy, c) in enumerate([(0, 0, "coal"), (1.2, -0.6, "coal"), (-0.8, -1.1, "iron"), (0.6, -1.6, "coal"), (1.8, -1.9, "iron"), (-0.3, -2.3, "coal")]):
        ax.add_patch(Circle((7.5 + dx, Y(3.2) + dy), 0.55, fc=ORE[c], ec="none", zorder=10))
    ax.text(10.5, Y(5.3), "spilled pile\n20 coal + 10 ore", fontsize=6, va="top", zorder=10)
    ax.add_patch(Polygon([(2.6, Y(4.6)), (4.2, Y(4.0)), (2.6, Y(3.4))], fc="#e2b400", ec=INK, lw=0.6, zorder=11))
    ax.text(1.8, Y(5.2), "you wake\nhere", fontsize=6, ha="right", va="top", zorder=11)

def siphon_lane(ax, target, src=(40, Y(62))):
    ax.add_patch(FancyArrowPatch(src, target, arrowstyle="-|>", mutation_scale=12, color=RED, lw=1.6, ls=(0, (4, 2)), zorder=12))

fig = plt.figure(figsize=(18, 6.4), dpi=100, facecolor=BG)
axes = [fig.add_axes([0.01 + i * 0.33, 0.1, 0.315, 0.8]) for i in range(3)]

# ---- S1 Straight Lines (open ground) ----
ax = axes[0]; base(ax, "S1  Straight Lines, open ground", {})
wake_and_pile(ax)
pair(ax, 5, 17, "coal"); pair(ax, 18, 15, "iron"); pair(ax, -13, 18, "iron"); pair(ax, -24, 20, "copper")
belt(ax, [(5, Y(17)), (5, Y(1))]); belt(ax, [(18, Y(15)), (18, Y(8)), (10, Y(8)), (10, Y(1))]); belt(ax, [(-13, Y(18)), (-13, Y(8)), (-11, Y(8)), (-11, Y(1))])
siphon_lane(ax, (6.5, Y(20)))
ax.text(40, Y(43), "first thieves\n(lesson 13)", fontsize=6.5, color=RED, ha="right", va="top")

# ---- S2 Straight Lines + Old Forecourt (recommended) ----
ax = axes[1]; base(ax, "S2  Straight Lines + old forecourt ruin  (recommended)", {})
wake_and_pile(ax)
pair(ax, 5, 17, "coal"); pair(ax, 18, 15, "iron"); pair(ax, -13, 18, "iron"); pair(ax, -24, 20, "copper")
belt(ax, [(5, Y(17)), (5, Y(1))]); belt(ax, [(18, Y(15)), (18, Y(8)), (10, Y(8)), (10, Y(1))]); belt(ax, [(-13, Y(18)), (-13, Y(8)), (-11, Y(8)), (-11, Y(1))])
# ruined forecourt wall foundation at 25 m out, returning to the engine corners; 3 gaps (SE, S, SW)
ruin = [((-31, Y(0)), (-31, Y(25))), ((-31, Y(25)), (-14, Y(25))), ((-6, Y(25)), (6 - 3, Y(25))), ((12, Y(25)), (26, Y(25))), ((33, Y(25)), (33, Y(14))), ((33, Y(9)), (33, Y(0)))]
for a, b in ruin:
    ax.plot([a[0], b[0]], [a[1], b[1]], color="#8a7a63", lw=5, solid_capstyle="butt", zorder=6)
    ax.plot([a[0], b[0]], [a[1], b[1]], color="#5d5140", lw=1, ls=(0, (1, 1)), zorder=7)
for gx, gy, t in [(-10, Y(25), "gap"), (7.5, Y(25), "gap"), (29.5, Y(25), "gap"), (33, Y(11.5), "gap")]:
    ax.text(gx, gy - 1.2, t, fontsize=6, ha="center", va="top", color="#5d5140")
ax.text(-30, Y(26.3), "old forecourt wall (foundation, knee high)", fontsize=6.5, color="#5d5140", va="top")
siphon_lane(ax, (6.5, Y(20)), src=(38, Y(62)))
ax.text(40, Y(43), "first thieves come\nthrough the S gap", fontsize=6.5, color=RED, ha="right", va="top")
# research desk spot
ax.add_patch(Rectangle((20, Y(11)), 3, 3, fc="none", ec="#2b6b8a", lw=1, ls=(0, (2, 1)), zorder=8))
ax.text(23.5, Y(9.2), "flat spot\n(desk, l.12)", fontsize=6, color="#2b6b8a", va="top")

# ---- S3 Fan ----
ax = axes[2]; base(ax, "S3  Fan: patches to the sides, belts turn", {})
wake_and_pile(ax)
pair(ax, 27, 15, "coal", rot=True); pair(ax, -27, 16, "iron", rot=True); pair(ax, 15, 20, "iron"); pair(ax, -17, 19, "copper")
belt(ax, [(27, Y(15)), (27, Y(6)), (5, Y(6)), (5, Y(1))]); belt(ax, [(-27, Y(16)), (-27, Y(5)), (-11, Y(5)), (-11, Y(1))])
siphon_lane(ax, (28, Y(22)))
ax.text(40, Y(43), "first thieves\n(lesson 13)", fontsize=6.5, color=RED, ha="right", va="top")

fig.text(0.5, 0.955, "The start area (south forecourt) for the 15 tutorial lessons, at L2 distances", ha="center", fontsize=14, weight="bold", color=INK)
items = [Line2D([], [], marker="s", ls="", color=ORE[k], ms=8, label=k) for k in ("coal", "iron", "copper")] + [
    Line2D([], [], color="#7d6b4f", lw=2.2, ls=(0, (2, 1.2)), label="the first belts (ghost)"),
    Line2D([], [], color="#d08a2c", ls=(0, (4, 3)), lw=1.2, label="power field at start"),
    Line2D([], [], color=RED, ls=(0, (4, 2)), lw=1.6, label="first thieves' approach"),
    Line2D([], [], color="#8a7a63", lw=5, label="ruined forecourt wall"),
    Line2D([], [], color=GOLD, lw=3.5, label="open face")]
fig.legend(handles=items, loc="lower center", ncol=8, fontsize=8.5, frameon=False, bbox_to_anchor=(0.5, 0.02))
fig.savefig(f"{OUT}/Level Designer - start area options.png", facecolor=BG)

# ---- big S2 with the lesson route ----
fig = plt.figure(figsize=(12, 10.5), dpi=100, facecolor=BG)
ax = fig.add_axes([0.03, 0.2, 0.94, 0.74])
base(ax, "", {})
wake_and_pile(ax)
pair(ax, 5, 17, "coal"); pair(ax, 18, 15, "iron"); pair(ax, -13, 18, "iron"); pair(ax, -24, 20, "copper")
belt(ax, [(5, Y(17)), (5, Y(1))]); belt(ax, [(18, Y(15)), (18, Y(8)), (10, Y(8)), (10, Y(1))])
for a, b in ruin:
    ax.plot([a[0], b[0]], [a[1], b[1]], color="#8a7a63", lw=6, solid_capstyle="butt", zorder=6)
siphon_lane(ax, (6.5, Y(20)), src=(38, Y(62)))
ax.add_patch(Rectangle((20, Y(11)), 3, 3, fc="none", ec="#2b6b8a", lw=1, ls=(0, (2, 1)), zorder=8))
# lesson route
route = [(1, 12.5, Y(2.2)), (2, 5, Y(2.6)), (3, -5.5, Y(0.9)), (4, 0, -E + 4.6), (5, -3.4, Y(1.4)), (6, 2, Y(16.5)),
         (7, 5, Y(9)), (8, 8.5, Y(17.5)), (9, 3, Y(11)), (10, -11, Y(3.2)), (11, 18, Y(19)), (12, 21.5, Y(12.6)),
         (13, 12, Y(28)), (14, 24, Y(33)), (15, 9, Y(21.5))]
for n, x, y in route:
    badge(ax, x, y, n, RED if n >= 13 else "#2b2722")
ax.text(-46, -E + 8.5, "", fontsize=7)
fig.text(0.5, 0.965, "S2 (recommended): where each tutorial lesson happens", ha="center", fontsize=14, weight="bold", color=INK)
lines = [
    "1 gather the spilled pile   2 feed past the line (fuel + ore mouths, 1-3 m)   3 climb the stair to the lever (15 m, ~4 s)   4 rev and shift on the pulpit",
    "5 walk down, bars on the tray   6 mine coal by hand: the coal pair dead ahead, 17 m (~4 s)   7 feed again before it cools   8 drill on the coal pair",
    "9 belt it straight into the fuel mouth: ~20 tiles, no turns   10 inserter at a mouth   11 iron pair in view to the east, its belt has one turn   12 desk on the flat spot",
    "13 thieves come through the south gap of the old wall to your coal drill (~10 s in view)   14 hunters flank through the SE gap   15 rebuild; then walls go on the old foundation",
]
for i, l in enumerate(lines):
    fig.text(0.04, 0.16 - i * 0.03, l, fontsize=8.6, color=INK)
fig.savefig(f"{OUT}/Level Designer - start area S2 lessons.png", facecolor=BG)
print("ok")
