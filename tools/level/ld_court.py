# Level Designer: the symmetric engine court (start area v2) and R3 smoke fronts meeting the court wall.
# Usage: python ld_court.py "D:/Game Dev/Dopamine Factory/reports/board/img"
import sys, math, random
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, Circle, FancyArrowPatch, Ellipse
from matplotlib.lines import Line2D

OUT = sys.argv[1]
E = 23.5; C = 48.5; HALF = 112          # engine edge, court wall centre line (25 m out), map half
GATE = 4.0; CORNER = 3.0                 # centre gate half-width, corner opening per side
ORE = {"coal": "#3a3a3a", "iron": "#5b7fa6", "copper": "#c8743a", "aurite": "#d6b23c"}
BG = "#efe9dd"; INK = "#2b2722"; RED = "#a33a2a"; GOLD = "#f0b03a"; FOUND = "#8a7a63"; WALL = "#3f3a33"

def rot(p, k):  # rotate a south-face point by k*90 deg (k=0 south, 1 east, 2 north, 3 west)
    x, y = p
    for _ in range(k): x, y = -y, x
    return x, y

# south-face layout (x = offset east, y = world y); rotated for the other faces
SLOTS = [((5, -E - 18), "coal"), ((18, -E - 16), "iron"), ((-13, -E - 19), "iron"), ((-24, -E - 21), "copper")]
SEALED_ORE = {1: ["iron", "copper", "coal", "aurite"], 2: ["coal", "aurite", "iron", "copper"], 3: ["copper", "iron", "aurite", "coal"]}

def pair_rects(cx, cy, k):
    rs = []
    for dx in (-2.5, 0.5):
        pts = [(cx + dx, cy - 1), (cx + dx + 2, cy - 1), (cx + dx + 2, cy + 1), (cx + dx, cy + 1)]
        rs.append([rot(p, k) for p in pts])
    return rs

def wall_segments():
    # south side pieces, then rotated: from corner (-C+CORNER) to gate (-GATE), gate (GATE) to corner (C-CORNER)
    segs = []
    for k in range(4):
        for a, b in [((-C + CORNER, -C), (-GATE, -C)), ((GATE, -C), (C - CORNER, -C))]:
            segs.append((rot(a, k), rot(b, k)))
    return segs

def gaps():
    g = []
    for k in range(4):
        g.append(("gate", rot((0, -C), k)))
    for sx in (-1, 1):
        for sy in (-1, 1):
            g.append(("corner", (sx * C, sy * C)))
    return g

def draw_court(ax, sealed_walls=False, open_gaps=(), labels=True, frost=True, faces=True):
    for a, b in wall_segments():
        ax.plot([a[0], b[0]], [a[1], b[1]], color=FOUND, lw=5, solid_capstyle="butt", zorder=6)
    if sealed_walls:
        for a, b in wall_segments():
            ax.plot([a[0], b[0]], [a[1], b[1]], color=WALL, lw=2.6, solid_capstyle="butt", zorder=7)
        # walls built across the gaps too (full price there), except the ones left open
        for kind, (x, y) in gaps():
            if (kind, (x, y)) in open_gaps: continue
            if kind == "gate":
                if abs(y) > abs(x): ax.plot([x - GATE, x + GATE], [y, y], color=WALL, lw=2.6, zorder=7)
                else: ax.plot([x, x], [y - GATE, y + GATE], color=WALL, lw=2.6, zorder=7)
            else:
                sx, sy = math.copysign(1, x), math.copysign(1, y)
                ax.plot([x - sx * CORNER, x, x], [y, y, y - sy * CORNER], color=WALL, lw=2.6, zorder=7)
    # engine and faces
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#6d6458", ec=INK, lw=1, zorder=8))
    for s in (3.5, 7):
        ax.add_patch(Rectangle((-E + s, -E + s), 2 * (E - s), 2 * (E - s), fc="none", ec="#8f8577", lw=0.6, zorder=9))
    for k in range(4):
        a, b = rot((-E, -E), k), rot((E, -E), k)
        ax.plot([a[0], b[0]], [a[1], b[1]], color=GOLD if k == 0 else "#4a443c", lw=3 if k == 0 else 2.2, zorder=10)
        if not faces: continue
        # pulpit + stair + tray + mouths, the same on every face (rotated)
        for (x0, y0, w, h, fc) in [(-1.5, -E + 0.2, 3, 3, "#b9ab92"), (-8, -E + 0.2, 6.5, 1.5, "#a89a80"), (-1.5, -E - 2, 3, 2, "#f7d27a" if k == 0 else "#c9c0ae")]:
            pts = [rot(p, k) for p in [(x0, y0), (x0 + w, y0), (x0 + w, y0 + h), (x0, y0 + h)]]
            ax.add_patch(Polygon(pts, fc=fc, ec=INK, lw=0.4, zorder=11))
        for off in (5, 10, -11):
            pts = [rot(p, k) for p in [(off - 0.5, -E - 1), (off + 0.5, -E - 1), (off + 0.5, -E), (off - 0.5, -E)]]
            ax.add_patch(Polygon(pts, fc="#555" if k else ORE["coal" if off == 5 else "iron"], ec="white", lw=0.4, zorder=11))
    # ring-0 slots on every face
    for k in range(4):
        for i, ((x, y), ore) in enumerate(SLOTS):
            o = ore if k == 0 else SEALED_ORE[k][i]
            for r in pair_rects(x, y, k):
                ax.add_patch(Polygon(r, fc=ORE[o], ec="#00000055", lw=0.4, zorder=5))
                if k and frost:
                    ax.add_patch(Polygon(r, fc="#ffffff", alpha=0.55, ec="#9fb6c9", lw=0.6, zorder=5.5))
    if labels:
        ax.text(0, 0, "GRAND\nENGINE\n1.5x", ha="center", va="center", color="white", fontsize=8, weight="bold", zorder=12)

def finish(ax, lim):
    ax.set_xlim(*lim[0]); ax.set_ylim(*lim[1]); ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])

# ================= picture 1: the symmetric court =================
fig = plt.figure(figsize=(11, 12), dpi=100, facecolor=BG)
ax = fig.add_axes([0.04, 0.17, 0.92, 0.76]); ax.set_facecolor("#e7e0d1")
# ring 1 band outside the court
ax.add_patch(Rectangle((-64, -64), 128, 128, fc="#c9b46a", alpha=0.22, zorder=0))
ax.add_patch(Rectangle((-53.5, -53.5), 107, 107, fc="#e7e0d1", zorder=0))
# power field (south, open)
ax.add_patch(Rectangle((-29.5, -46), 59, 46 - E, fc="#f0b03a18", ec="#d08a2c", ls=(0, (4, 3)), lw=1, zorder=2))
draw_court(ax)
for k, name in enumerate(["SOUTH (opens first)", "EAST (sealed)", "NORTH (sealed)", "WEST (sealed)"]):
    x, y = rot((0, -E - 8.5), k)
    ax.text(x, y, name, ha="center", va="center", fontsize=8, weight="bold", color="#7a5a10" if k == 0 else "#4a5560",
            rotation=[0, 90, 0, -90][k], zorder=12)
for kind, (x, y) in gaps():
    ax.plot([x], [y], marker="v" if kind == "gate" else "D", ms=6, color="#5d5140", zorder=12)
ax.text(-C + 1, -C - 2.2, "old court wall: knee-high foundation, 97 x 97 m, 25 m out from every face", fontsize=8, color="#5d5140", va="top")
ax.text(0, -C - 2.2 - 3.2, "centre gate 8 m", fontsize=7, color="#5d5140", ha="center", va="top")
ax.text(C - 1, -C - 6, "corner opening 6 m", fontsize=7, color="#5d5140", ha="right", va="top")
ax.text(-62, -58, "ring 1 starts 5 m outside the wall", fontsize=7.5, color="#6b5a20")
ax.text(-60, 60, "N", fontsize=11, weight="bold", color=INK)
ax.plot([-60, -50], [-62, -62], color=INK, lw=2); ax.text(-55, -61, "10 m", ha="center", fontsize=7)
finish(ax, ((-64, 64), (-64, 64)))
fig.text(0.5, 0.965, "Start area v2: one court, the same on every face", ha="center", fontsize=15, weight="bold", color=INK)
notes = ["Every face: the same pulpit, stair, tray, mouths, ring-0 slots and wall gaps (the south layout turned 90 deg each time).",
         "Only the south opens first. On sealed faces the ring-0 slots hold that side's richer ore under a frost crust (white).",
         "8 gaps: a centre gate on each face, an opening at each corner. Walls on the foundation cost half (Systems).",
         "The tutorial runs as S2 on the south face: coal pair 17 m ahead on the fuel-mouth line, first belt ~20 tiles."]
for i, n in enumerate(notes):
    fig.text(0.05, 0.135 - i * 0.027, "- " + n, fontsize=9.2, color=INK)
items = [Line2D([], [], color=FOUND, lw=5, label="old court foundation"), Line2D([], [], marker="v", ls="", color="#5d5140", label="centre gate"),
         Line2D([], [], marker="D", ls="", color="#5d5140", label="corner opening"), Line2D([], [], color=GOLD, lw=3, label="open face"),
         Line2D([], [], marker="s", ls="", color="#c9d6e0", mec="#9fb6c9", ms=8, label="frozen ore (sealed side)"),
         Line2D([], [], color="#d08a2c", ls=(0, (4, 3)), label="power field at start")]
fig.legend(handles=items, loc="lower center", ncol=6, fontsize=8.5, frameon=False, bbox_to_anchor=(0.5, 0.005))
fig.savefig(f"{OUT}/Level Designer - start area v2 symmetric court.png", facecolor=BG)
plt.close(fig)

# ================= picture 2: R3 fronts meet the court =================
SEEK = 20.0; GATHER = 12.0
def south_gaps(open_set):
    out = []
    for kind, (x, y) in gaps():
        if y < -C + 0.1 and ((kind, (x, y)) in open_set):
            out.append(x if kind == "gate" else x - math.copysign(CORNER / 2, x))
    return out

def front(ax, cx, w=40, label=None):
    ax.add_patch(Ellipse((cx, -104), w + 10, 16, fc="#4d403b", alpha=0.55, zorder=4))
    if label: ax.text(cx, -104, label, ha="center", va="center", color="white", fontsize=7.5, weight="bold", zorder=5)

def arrow(ax, pts, c=RED, lw=1.3, ms=9):
    for a, b in zip(pts[:-2], pts[1:-1]):
        ax.plot([a[0], b[0]], [a[1], b[1]], color=c, lw=lw, zorder=13)
    ax.add_patch(FancyArrowPatch(pts[-2], pts[-1], arrowstyle="-|>", mutation_scale=ms, color=c, lw=lw, zorder=13))

def star(ax, x, y, s=14):
    ax.plot([x], [y], marker="*", ms=s, color="#ffcf33", mec=RED, mew=1.2, zorder=15)

def run_front(ax, cx, targets, open_set, sealed, n=6, w=40, seed=3):
    rnd = random.Random(seed)
    chew = []
    opens = south_gaps(open_set)
    for i in range(n):
        sx = cx - w / 2 + w * (i + 0.5) / n + rnd.uniform(-2, 2); sy = -101
        tx, ty = targets[i % len(targets)]
        t = (-C - sy) / (ty - sy); hx = sx + (tx - sx) * t      # where the straight line meets the south wall
        ax.scatter([sx + rnd.uniform(-1.5, 1.5) for _ in range(4)], [sy + rnd.uniform(-1.5, 1.5) for _ in range(4)], s=6, color=RED, zorder=12)
        in_gap = any(abs(hx - g) <= (GATE if abs(g) < 10 else CORNER) for g in opens)
        if in_gap:
            arrow(ax, [(sx, sy), (tx, ty + 1.5)]); continue
        near = [g for g in opens if abs(g - hx) <= SEEK]
        if near:
            g = min(near, key=lambda g: abs(g - hx))
            arrow(ax, [(sx, sy), (g, -C - 1), (g, -C + 1), (tx, ty + 1.5)]); continue
        if sealed:
            j = next((c for c in chew if abs(c - hx) <= GATHER), None)
            if j is None: chew.append(hx); j = hx
            arrow(ax, [(sx, sy), (j, -C - 1.2)])
    for c in chew: star(ax, c, -C - 0.5)
    return chew

def base(ax):
    ax.set_facecolor("#e7e0d1")
    ax.add_patch(Rectangle((-HALF, -HALF), 2 * HALF, HALF - 85.5, fc="#7a3b2e", alpha=0.12, zorder=1))
    ax.add_patch(Rectangle((-HALF, -HALF), 2 * HALF, 8, fc="#5a4a44", alpha=0.35, zorder=1))
    ax.text(-HALF + 3, -HALF + 2, "Cold Smoke (map edge)", fontsize=7, color="white", zorder=2)

fig = plt.figure(figsize=(18, 6.9), dpi=100, facecolor=BG)
axs = [fig.add_axes([0.01 + i * 0.33, 0.30, 0.315, 0.58]) for i in range(3)]
TG_S = [(5, -E - 18), (18, -E - 16), (5, -E - 18)]
TG_W = [(-13, -E - 19), (-24, -E - 21), (5, -E - 18)]
all_open = set(gaps())
# A: no walls yet (first raids): every gap open, the front funnels through gaps
ax = axs[0]; base(ax); draw_court(ax, faces=False, labels=False)
front(ax, 52, label="front"); run_front(ax, 52, TG_S, all_open, sealed=False)
ax.set_title("A  First raids, no walls yet: the front squeezes through the gaps", fontsize=10.5, weight="bold", color=INK)
# B: walls on the foundation and in every gap: the front gathers into 1-3 holes; Knocker straight in; off-line group
ax = axs[1]; base(ax); draw_court(ax, sealed_walls=True, faces=False, labels=False)
front(ax, -45, label="front (moved)"); run_front(ax, -45, TG_W, set(), sealed=True, seed=5)
arrow(ax, [(-45, -101), (-12.6, -C - 1.5)], c="#5b1c12", lw=2.4, ms=13); star(ax, -12.6, -C - 0.5, 16)
arrow(ax, [(-106, -70), (-C - 1.5, -38)], lw=1, ms=8); star(ax, -C - 0.5, -38)
ax.text(-104, -76, "off-line group\n(1 in 4)", fontsize=7, color=RED)
ax.set_title("B  Walled all round: groups from one front share a hole", fontsize=10.5, weight="bold", color=INK)
# C: walled, one gate left open on purpose: the near part of the front funnels to it
openC = {("gate", (0.0, -C))}
ax = axs[2]; base(ax); draw_court(ax, sealed_walls=True, open_gaps=openC, faces=False, labels=False)
front(ax, 25, w=44, label="front"); run_front(ax, 25, TG_S, openC, sealed=True, n=7, w=44, seed=8)
ax.add_patch(Circle((0, -C - 4), 7, fc="none", ec="#2b6b8a", ls=(0, (2, 2)), lw=1.2, zorder=14))
ax.text(9, -C - 13, "kill zone at\nthe open gate", fontsize=7.5, color="#2b6b8a", zorder=14)
ax.set_title("C  One gate left open on purpose: a kill funnel", fontsize=10.5, weight="bold", color=INK)
for ax in axs:
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#6d6458", ec=INK, lw=1, zorder=8))
    ax.plot([-E, E], [-E, -E], color=GOLD, lw=3, zorder=10)
    finish(ax, ((-112, 112), (-112, 8)))
texts = ["Groups walk straight at their target (ore, drill buffers, drills).\nWhere that line meets the foundation, they use a gap\nwithin 20 m. Nothing is built yet, so a 40 m front\nnarrows into 1-2 streams at the nearest gates.",
         "Every gap walled: each group meets the wall and joins\nany hole its front is already chewing within 12 m.\nOne front = 1-3 holes, not 6. Knockers walk straight\nat the engine and make their own. 1 group in 4 comes\nfrom 30-60 deg off and opens a surprise hole.",
         "An open gap within 20 m beats chewing, so a gate left\nopen pulls the near half of the front into one spot.\nThe far end still chews its own hole. The front moves\neach surge, so one gate never covers everything."]
for i, t in enumerate(texts):
    fig.text(0.02 + i * 0.33, 0.27, t, fontsize=8.8, color=INK, va="top")
fig.text(0.5, 0.95, "R3 Smoke fronts meet the old court wall (south half of the L2 map)", ha="center", fontsize=14, weight="bold", color=INK)
items = [Line2D([], [], color=RED, lw=1.3, label="a group's path"), Line2D([], [], color="#5b1c12", lw=2.4, label="Knocker"),
         Line2D([], [], marker="*", ls="", color="#ffcf33", mec=RED, ms=12, label="hole being chewed"),
         Line2D([], [], color=FOUND, lw=5, label="old foundation"), Line2D([], [], color=WALL, lw=2.6, label="wall the player built"),
         Line2D([], [], marker="o", ls="", color="#4d403b", alpha=0.6, ms=10, label="smoke front (~40 m)")]
fig.legend(handles=items, loc="lower center", ncol=6, fontsize=8.5, frameon=False, bbox_to_anchor=(0.5, 0.0))
fig.savefig(f"{OUT}/Level Designer - R3 fronts and the court wall.png", facecolor=BG)
print("ok")
