# One-page sheet for the Ground Shaft kit s0 v01 (Level Designer, 2026-12-06). Light: matplotlib only, no Blender render.
# Sizes mirror tools/blender/make_ld_groundshaft_s0.py. Strip widths: Systems fuel v04 (f).
import os
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, FancyArrow

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "Buildings", "GroundShaft", "LD - Ground Shaft kit s0 v01 sheet.png")
STEEL, STEEL_D, BRONZE, ROD, BELT, HOLE, MARK, WARM = "#8a8378", "#5e5952", "#a8783c", "#b0aaa0", "#336b75", "#151515", "#d8b040", "#f2a03c"

fig = plt.figure(figsize=(16, 10), dpi=110)
fig.suptitle("Ground Shaft kit, stage 0 grey box v01 (working names), top views on the 1 m build grid", fontsize=15, weight="bold", x=0.02, ha="left")
fig.text(0.02, 0.915, "Origin = tile centre on the ground (whole metres). Shaft axis 0.42 m up, every piece tops at 0.6 m (hop, blocks walking). "
         "Belt/shaft run = +Z in Unity.\nEach FBX has a COL_ box (magenta wire) and empties (SHAFT_In/Out, SHAFT_Spin, ...).", fontsize=9.5)


def R(ax, x0, y0, x1, y1, c, z=2, **k):
    ax.add_patch(Rectangle((x0, y0), x1 - x0, y1 - y0, fc=c, ec="#222", lw=0.6, zorder=z, **k))


def grid(ax, x0, x1, y0, y1):
    for v in range(x0, x1 + 1): ax.plot([v - 0.5, v - 0.5], [y0 - 0.5, y1 + 0.5], color="#ccc", lw=0.5, zorder=0)
    for v in range(y0, y1 + 1): ax.plot([x0 - 0.5, x1 + 0.5], [v - 0.5, v - 0.5], color="#ccc", lw=0.5, zorder=0)
    ax.set_xlim(x0 - 0.6, x1 + 0.6); ax.set_ylim(y0 - 0.6, y1 + 0.6); ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])


def col(ax, x0, y0, x1, y1):
    ax.add_patch(Rectangle((x0, y0), x1 - x0, y1 - y0, fc="none", ec="#e000e0", lw=1.3, ls="--", zorder=9))


def shaft(ax, cx, cy, horiz=False):
    if not horiz:
        R(ax, cx - .42, cy - .5, cx + .42, cy + .5, STEEL); R(ax, cx - .30, cy - .5, cx + .30, cy + .5, STEEL_D)
        R(ax, cx - .11, cy - .5, cx + .11, cy + .5, ROD, 3); R(ax, cx - .22, cy - .5, cx + .22, cy - .36, STEEL_D, 4)
    else:
        R(ax, cx - .5, cy - .42, cx + .5, cy + .42, STEEL); R(ax, cx - .5, cy - .30, cx + .5, cy + .30, STEEL_D)
        R(ax, cx - .5, cy - .11, cx + .5, cy + .11, ROD, 3); R(ax, cx - .5, cy - .22, cx - .36, cy + .22, STEEL_D, 4)


def bevel(ax, cx, cy, ports):
    R(ax, cx - .42, cy - .42, cx + .42, cy + .42, STEEL_D); ax.add_patch(Circle((cx, cy), .24, fc=BRONZE, ec="#222", lw=.6, zorder=4))
    R(ax, cx - .22, cy - .03, cx + .22, cy + .03, MARK, 5)
    for p in ports:
        dx, dy = {"S": (0, -1), "N": (0, 1), "E": (1, 0), "W": (-1, 0)}[p]
        if dx == 0: R(ax, cx - .15, cy + dy * .42 - (.08 if dy < 0 else 0), cx + .15, cy + dy * .42 + (.08 if dy > 0 else 0), BRONZE, 5)
        else: R(ax, cx + dx * .42 - (.08 if dx < 0 else 0), cy - .15, cx + dx * .42 + (.08 if dx > 0 else 0), cy + .15, BRONZE, 5)


def tunnel(ax, cx, cy, flip=False):
    s = -1 if flip else 1
    R(ax, cx - .46, cy - .5 * s, cx + .46, cy - .05 * s, BELT)
    R(ax, cx - .48, cy - .12 * s, cx + .48, cy + .5 * s, STEEL_D); R(ax, cx - .48, cy - .12 * s, cx + .48, cy - .05 * s, BRONZE, 3)
    ax.add_patch(FancyArrow(cx, cy + .05 * s, 0, .25 * s, width=.08, head_width=.28, head_length=.1, color=MARK, zorder=5))


def takeoff(ax, cx, cy):
    R(ax, cx - .5, cy - .7, cx + .5, cy - .32, BRONZE); R(ax, cx - .3, cy - .32, cx + .3, cy - .22, STEEL, 3)
    R(ax, cx - .42, cy - .1, cx + .42, cy + .5, STEEL); R(ax, cx - .11, cy - .22, cx + .11, cy + .5, ROD, 4); R(ax, cx - .22, cy + .3, cx + .22, cy + .44, STEEL_D, 5)


# ---- row 1: the four pieces, one tile each, with sizes
names = [("(1) Ground Shaft", "1 x 1 m tile, laid by the metre\ntrough 0.84 wide, rod d 0.22,\nsaddle every 1 m, top 0.6 m\ncost 1 IronBar per 2 m"),
         ("(2) Bevel Box  L / T", "1 x 1 m gearbox, 0.84 housing\nL = 90 turn (in S, out E)\nT = split (in S, out E + W)\nbronze sun-wheel spins on top"),
         ("(3) Belt Tunnel (one end)", "1 x 1 m; belt 0.92 wide at 0.12 m\ndives under the hood (top 0.59)\npair = 2 ends, gap 1-4 tiles\nCOL on the hood half only"),
         ("(4) Take-off", "1 x 1 m tile against the face\nbronze socket block 0.9 m tall\n(sunk 0.2 m into the face stone)\nflange + first rod, then shafts")]
for i, (t, sub) in enumerate(names):
    ax = fig.add_axes([0.02 + i * 0.125, 0.50, 0.115, 0.36]); grid(ax, 0, 0, -1, 1)
    if i == 0: shaft(ax, 0, 0); col(ax, -.5, -.5, .5, .5)
    if i == 1: bevel(ax, 0, 0.55, "SE"); bevel(ax, 0, -0.55, "SEW"); col(ax, -.5, .05, .5, 1.05); col(ax, -.5, -1.05, .5, -.05)
    if i == 2: tunnel(ax, 0, 0); col(ax, -.5, -.12, .5, .5)
    if i == 3:
        R(ax, -.6, -1.1, .6, -.5, "#9c968c", 1); ax.text(0, -.85, "ENGINE FACE", ha="center", fontsize=7, color="#333", zorder=6)
        takeoff(ax, 0, 0); col(ax, -.5, -.5, .5, .5)
    ax.set_title(t, fontsize=10.5, weight="bold"); ax.text(0, -1.75, sub, ha="center", va="top", fontsize=8.2, clip_on=False)
    ax.annotate("", (.5, .62 if i != 1 else 1.12), (-.5, .62 if i != 1 else 1.12), arrowprops=dict(arrowstyle="<->", lw=.8))
    ax.text(0, (.66 if i != 1 else 1.16), "1 m", ha="center", fontsize=7.5)

# ---- side elevation: heights against the Master (1.8 m)
ax = fig.add_axes([0.02, 0.06, 0.48, 0.28]); ax.set_aspect("equal"); ax.set_xticks([]); ax.set_ylim(-0.4, 2.1); ax.set_xlim(-0.6, 8.6)
ax.axhline(0, color="#555", lw=1)
R(ax, -.5, 0, .5, .34, STEEL); R(ax, -.5, .31, .5, .53, ROD, 3); R(ax, -.5, .53, -.36, .6, STEEL_D, 4); ax.text(0, -.25, "shaft", ha="center", fontsize=8)
R(ax, 1.08, 0, 1.92, .5, STEEL_D); R(ax, 1.26, .5, 1.74, .6, BRONZE); ax.text(1.5, -.25, "bevel box", ha="center", fontsize=8)
R(ax, 2.5, 0, 2.95, .12, BELT); R(ax, 2.88, 0, 3.5, .56, STEEL_D); ax.text(3, -.25, "belt tunnel end", ha="center", fontsize=8)
R(ax, 4.0, 0, 4.38, 1.02, BRONZE); R(ax, 4.38, 0, 5.0, .34, STEEL); R(ax, 4.38, .31, 5.0, .53, ROD, 3); ax.text(4.5, -.25, "take-off", ha="center", fontsize=8)
R(ax, 3.6, 0, 3.98, 2.1, "#9c968c", 1); ax.text(3.79, 1.5, "face", rotation=90, ha="center", fontsize=7)
R(ax, 6.0, 0, 6.4, 1.8, "#3f6fa0"); ax.text(6.2, -.25, "Master 1.8", ha="center", fontsize=8)
for h, lab in ((.6, "0.6 hop line (shaft_ground_h)"), (.42, "0.42 shaft axis"), (.12, "0.12 belt top")):
    ax.plot([-.6, 8.6], [h, h], ls=":", color="#c33" if h == .6 else "#888", lw=.8); ax.text(6.6, h + .03, lab, fontsize=7.5)
ax.set_title("Side view: everything a Master meets in a walk line tops at 0.6 m (hop 0.5 s, no sprint)", fontsize=10, loc="left")
for s in ("top", "right", "left"): ax.spines[s].set_visible(False)

# ---- right: a small layout with the warm strip (coal = 1 tile each side, total 3 m)
ax = fig.add_axes([0.53, 0.06, 0.46, 0.80]); grid(ax, -3, 9, -1, 12)
R(ax, -3.5, -1.5, 9.5, -0.5, "#9c968c", 1); ax.text(3, -1, "ENGINE FACE  (socket tiles: Lead/Systems to fix)", ha="center", fontsize=8.5, zorder=6)
run = [(0, y) for y in range(1, 7)]                 # take-off at (0,0), shaft north
strip = set()
for y in range(0, 8):
    for d in (-1, 0, 1): strip.add((d, y))
for x in range(0, 8):
    for d in (-1, 0, 1): strip.add((x, 7 + d))
for (x, y) in strip: R(ax, x - .5, y - .5, x + .5, y + .5, WARM, 1, alpha=.35)
takeoff(ax, 0, 0)
for (x, y) in run:
    if y != 4: shaft(ax, x, y)
bevel(ax, 0, 7, "SE")
for x in range(1, 8): shaft(ax, x, 7, horiz=True)
# a belt crossing the shaft at y = 4 with a tunnel pair (gap = 1 tile, the shaft)
shaft(ax, 0, 4)
for x in (-3, -2): R(ax, x - .46, 3.54, x + .46, 4.46, BELT)
for x in (2, 3): R(ax, x - .46, 3.54, x + .46, 4.46, BELT)
ax_t = lambda cx, flip: (R(ax, cx - .5 * (-1 if flip else 1), 3.54, cx - .05 * (-1 if flip else 1), 4.46, BELT),
                         R(ax, cx - .12 * (-1 if flip else 1), 3.52, cx + .5 * (-1 if flip else 1), 4.48, STEEL_D),
                         R(ax, cx - .12 * (-1 if flip else 1), 3.52, cx - .05 * (-1 if flip else 1), 4.48, BRONZE, 3))
ax_t(-1, False); ax_t(1, True)
ax.annotate("Belt Tunnel pair: belt dives at x-1, comes up at x+1\n(gap here 1 tile = the shaft; max 4)", (0, 4.6), (2.6, 5.6), fontsize=8.5,
            arrowprops=dict(arrowstyle="->", lw=.8), zorder=10)
ax.annotate("Bevel Box L: 90 turn", (0, 7.3), (-2.8, 9.0), fontsize=8.5, arrowprops=dict(arrowstyle="->", lw=.8), zorder=10)
ax.annotate("Take-off on the face socket", (0.3, 0), (2.4, 1.6), fontsize=8.5, arrowprops=dict(arrowstyle="->", lw=.8), zorder=10)
ax.annotate("", (-1.5, 2.5), (1.5, 2.5), arrowprops=dict(arrowstyle="<->", lw=1.1, color="#a05000"), zorder=10)
ax.text(1.6, 2.4, "warm strip, COAL: 3 m\n(shaft tile + 1 each side)", fontsize=8.5, color="#a05000", zorder=10)
for half, lab in ((2, "Pitch 5 m"), (3, "Spirit 7 m"), (4, "Primer 9 m")):
    ax.plot([7 - .5, 9.5], [7 + half + .5] * 2, ls="--", color="#c07020", lw=.9); ax.plot([7 - .5, 9.5], [7 - half - .5] * 2, ls="--", color="#c07020", lw=.9)
    ax.text(9.45, 7 + half + .55, lab, fontsize=7.5, ha="right", color="#a05000")
ax.text(-3.4, 11.9, "Example run, top view, 1 m grid. Orange = warm strip (you can build in it; nothing in it freezes).\n"
        "M1 burns coal only: strip 3 m; the reach shrinks with the ring (reach x R / R_full). Dashed = later fuels.",
        fontsize=8.5, va="top", zorder=10)
ax.set_title("Layout + warm strip", fontsize=11, weight="bold", loc="left")

fig.savefig(OUT, facecolor="white"); print(OUT)
