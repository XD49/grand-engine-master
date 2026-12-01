# Level Designer: top-down map pictures for ore ring options L1/L2/L3 (from Systems' O1/O2/O3).
# Same rules as the report "Level Designer - Ore rings and map size.md". Writes PNGs to reports/board/img/.
import math, random, sys
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, FancyBboxPatch, Circle, Wedge
from matplotlib.lines import Line2D

OUT = sys.argv[1]
REF = 23.5     # ring reference square = the 1.5x footprint, fixed so the world doesn't move when the engine is 2x
H2 = 30.5      # 2x edge
WALK = 4.5

ORE = {"coal": "#3a3a3a", "iron": "#5b7fa6", "copper": "#c8743a", "aurite": "#d6b23c"}
BG = "#efe9dd"; INK = "#2b2722"; MUTED = "#8a8174"

def dedge(x, y, h=REF):
    dx = max(abs(x) - h, 0); dy = max(abs(y) - h, 0)
    return math.hypot(dx, dy)

def at(bearing_deg, d):
    # bearing: 0 = south, +90 = east, -90 = west, 180 = north. Returns the point at distance d from the ref square.
    a = math.radians(bearing_deg)
    ux, uy = math.sin(a), -math.cos(a)
    lo, hi = 0.0, 400.0
    for _ in range(60):
        m = (lo + hi) / 2
        if dedge(ux * m, uy * m) < d: lo = m
        else: hi = m
    return ux * lo, uy * lo

# patch = cluster of veins of one ore, laid along a shared belt lane
SHAPES = {
    "pair2": [(0, 0, 2), (3, 0, 2)],                                   # ring 0: 2 x 2x2, 1 lane between -> 5x2
    "line3": [(0, 0, 3), (4, 0, 3), (8, 0, 3)],                        # ring 1: 3 x 3x3 in a line -> 11x3
    "block4": [(0, 0, 3), (4, 0, 3), (0, 4, 3), (4, 4, 3)],             # ring 2: 2x2 block of 3x3 -> 7x7
    "single2": [(0, 0, 2)],
    "pocket": [(0, 0, 3), (4, 0, 3), (0, 4, 3)],                        # sealed-side rich pocket
}

def footprint(shape):
    v = SHAPES[shape]
    w = max(x + s for x, y, s in v); h = max(y + s for x, y, s in v)
    return w, h

def place_patch(ax, cx, cy, bearing, shape, ore, placed, gap, draw=True, rich=None):
    w, h = footprint(shape)
    # orient tangent to the ring: long side across the bearing
    a = math.radians(bearing)
    tx, ty = math.cos(a), math.sin(a)     # tangent
    nx, ny = math.sin(a), -math.cos(a)    # outward
    r = max(w, h) / 2 + gap / 2
    for (px, py, pr) in placed:
        if math.hypot(px - cx, py - cy) < r + pr: return False
    if draw:
        for (vx, vy, s) in SHAPES[shape]:
            ox = vx - w / 2; oy = vy - h / 2
            corners = []
            for (qx, qy) in [(ox, oy), (ox + s, oy), (ox + s, oy + s), (ox, oy + s)]:
                corners.append((cx + qx * tx + qy * nx, cy + qx * ty + qy * ny))
            ax.add_patch(Polygon(corners, closed=True, fc=ORE[ore], ec="#00000055", lw=0.4, zorder=5))
    placed.append((cx, cy, r))
    return True

def ring_band(ax, d0, d1, color, alpha, label=None):
    # draw a rounded-square band between d0 and d1 from the ref square
    def outline(d):
        pts = []
        for i in range(361):
            pts.append(at(i, d))
        return pts
    o = outline(d1); inner = outline(d0)[::-1]
    ax.add_patch(Polygon(o + inner, closed=True, fc=color, ec="none", alpha=alpha, zorder=1))

def ring_line(ax, d, color, ls="-", lw=0.8, z=2):
    pts = [at(i, d) for i in range(361)]
    ax.plot([p[0] for p in pts], [p[1] for p in pts], color=color, ls=ls, lw=lw, zorder=z)

OPTIONS = {
 "L1": dict(title="L1  Tight Yard  (from O1)", half=80, r0=(8, 14), r1=(20, 26), r2=(30, 38),
            n0=4, n1=4, n2=6, s0=60, s1=140, sealed=(6, 20), field=40, pair=None,
            gap=(6, 8, 10), danger_from=46, nest=(52, 48), reserve=None),
 "L2": dict(title="L2  Three Rings, South First  (from O2)  - recommended", half=112, r0=(14, 20), r1=(30, 38), r2=(45, 55),
            n0=4, n1=6, n2=8, s0=60, s1=160, sealed=(16, 30), field=46, pair=None,
            gap=(8, 10, 12), danger_from=62, nest=(70, 48), reserve=14.5),
 "L3": dict(title="L3  Starter Pocket, Far Fields  (from O3)", half=128, r0=(30, 32), r1=(40, 48), r2=(60, 72),
            n0=4, n1=6, n2=10, s0=90, s1=170, sealed=(16, 40), field=36, pair=10,
            gap=(8, 10, 14), danger_from=79, nest=(86, 48), reserve=14.5),
}
R0_ORE = ["iron", "coal", "copper", "iron"]
R1_ORE = ["copper", "iron", "coal", "iron", "aurite", "copper"]
R2_ORE = ["iron", "copper", "coal", "aurite", "iron", "copper", "coal", "iron", "copper", "aurite"]

def draw_option(ax, key, o, seed=7, compact=False):
    random.seed(seed)
    half = o["half"]
    ax.set_facecolor(BG)
    ax.add_patch(Rectangle((-half, -half), 2 * half, 2 * half, fc="#e7e0d1", ec=INK, lw=1.2, zorder=0))
    # danger band (Cold Smoke side) shading by distance
    ring_band(ax, o["danger_from"], 400, "#7a3b2e", 0.13)
    # ring bands
    ring_band(ax, *o["r0"], "#9cbf8a", 0.35)
    ring_band(ax, o["r1"][0], o["r1"][1] + 4, "#c9b46a", 0.30)
    ring_band(ax, o["r2"][0], o["r2"][1] + 6, "#c98a5a", 0.28)
    # clip square
    ax.set_xlim(-half, half); ax.set_ylim(-half, half)
    # warm field (power field)
    ax.add_patch(Rectangle((-29.5, -o["field"]), 59, o["field"] - REF, fc="#f0b03a18", ec="#d08a2c", ls=(0, (4, 3)), lw=1.1, zorder=3))
    # reserve ring
    if o["reserve"]:
        ring_band(ax, 0, o["reserve"], "#ffffff", 0.55)
        ring_line(ax, o["reserve"], "#6b6b6b", ls=(0, (2, 2)), lw=0.8, z=3)
    # engine 1.5x + 2x outline
    ax.add_patch(Rectangle((-REF, -REF), 2 * REF, 2 * REF, fc="#6d6458", ec=INK, lw=1.0, zorder=6))
    ax.add_patch(Rectangle((-H2, -H2), 2 * H2, 2 * H2, fc="none", ec=INK, ls=(0, (3, 2)), lw=0.8, zorder=6))
    for s in range(1, 4):
        k = REF * (1 - s * 0.22)
        ax.add_patch(Rectangle((-k, -k), 2 * k, 2 * k, fc="none", ec="#8f8577", lw=0.6, zorder=7))
    # open side (south) + sealed sides
    ax.plot([-REF, REF], [-REF, -REF], color="#f0b03a", lw=3.2, zorder=8)
    for (x0, y0, x1, y1) in [(-REF, REF, REF, REF), (REF, -REF, REF, REF), (-REF, -REF, -REF, REF)]:
        ax.plot([x0, x1], [y0, y1], color="#4a443c", lw=2.2, zorder=8)
    # output tray + mouths on the south face (Systems defaults: fuel +5, ore +10, -11; tray -1..+1)
    ax.add_patch(Rectangle((-1.5, -REF - 2.2), 3, 2, fc="#f7d27a", ec=INK, lw=0.5, zorder=9))
    for off, c in [(5, ORE["coal"]), (10, ORE["iron"]), (-11, ORE["iron"])]:
        ax.add_patch(Rectangle((off - 0.5, -REF - 1.2), 1, 1, fc=c, ec="white", lw=0.5, zorder=9))
    placed = [(0, 0, REF * 1.3)]
    gap0, gap1, gap2 = o["gap"]
    # starter pair (L3)
    if o["pair"]:
        for b, ore in [(-8, "coal"), (8, "iron")]:
            x, y = at(b, o["pair"] + 1)
            place_patch(ax, x, y, b, "single2", ore, placed, 4)
    # sealed-side rich pockets (2 per sealed side), shown with a lock ring
    for side_b in (90, 180, -90):
        for j, off in enumerate((-22, 22)):
            for t in range(20):
                d = random.uniform(*o["sealed"]); b = side_b + off + random.uniform(-6, 6)
                x, y = at(b, d)
                ore = ["iron", "copper", "coal", "aurite"][(int(side_b) // 90 + j) % 4]
                if place_patch(ax, x, y, b, "pocket", ore, placed, gap1):
                    ax.add_patch(Circle((x, y), 7.2, fc="none", ec="#4a443c", ls=(0, (1, 1.5)), lw=0.7, zorder=4))
                    break
    def ring(n, rr, spread, shape, ores, gap, centre=0.0):
        for k in range(n):
            for t in range(40):
                b = centre - spread / 2 + spread * (k + 0.5) / n + random.uniform(-6, 6) + (t * 3 if t else 0) * (1 if k % 2 else -1)
                d = random.uniform(rr[0], rr[1])
                x, y = at(b, d + footprint(shape)[1] / 2)
                if abs(x) > half - 6 or abs(y) > half - 6: continue
                if place_patch(ax, x, y, b, shape, ores[k % len(ores)], placed, gap): break
    ring(o["n0"], o["r0"], o["s0"], "pair2", R0_ORE, gap0)
    ring(o["n1"], o["r1"], o["s1"], "line3", R1_ORE, gap1)
    ring(o["n2"], o["r2"], 360 * (o["n2"] - 1) / o["n2"], "block4", R2_ORE, gap2)
    # raid spawn arc + nest site
    d_sp = o["r2"][1] + 10
    pts = [at(b, d_sp) for b in range(-75, 76, 3)]
    pts = [(x, y) for x, y in pts if abs(x) < half - 2 and abs(y) < half - 2]
    ax.plot([p[0] for p in pts], [p[1] for p in pts], color="#a33a2a", lw=2.0, ls=(0, (5, 3)), zorder=10)
    for b in (-45, 0, 45):
        x, y = at(b, d_sp)
        if abs(x) < half - 4 and abs(y) < half - 4:
            ax.annotate("", xy=at(b, d_sp - 10), xytext=(x, y), arrowprops=dict(arrowstyle="-|>", color="#a33a2a", lw=1.3), zorder=10)
    nx_, ny_ = at(o["nest"][1], o["nest"][0])
    nx_ = max(min(nx_, half - 8), -half + 8); ny_ = max(min(ny_, half - 8), -half + 8)
    ax.add_patch(Circle((nx_, ny_), 6, fc="#a33a2a", ec=INK, lw=0.6, alpha=0.85, zorder=10))
    ax.text(nx_, ny_, "nest", color="white", ha="center", va="center", fontsize=6 if compact else 7, weight="bold", zorder=11)
    # labels
    if not compact:
        def lab(b, d, txt, c=INK):
            x, y = at(b, d)
            ax.text(x, y, txt, fontsize=7.5, color=c, ha="center", va="center", zorder=12,
                    bbox=dict(boxstyle="round,pad=0.2", fc="#ffffffcc", ec="none"))
        lab(-62, (o["r0"][0] + o["r0"][1]) / 2, f"ring 0  {o['r0'][0]}-{o['r0'][1]} m\n{o['r0'][0]/WALK:.1f}-{o['r0'][1]/WALK:.1f} s walk")
        lab(-112, (o["r1"][0] + o["r1"][1]) / 2, f"ring 1  {o['r1'][0]}-{o['r1'][1]} m\n{o['r1'][0]/WALK:.0f}-{o['r1'][1]/WALK:.0f} s walk")
        lab(-135, (o["r2"][0] + o["r2"][1]) / 2 + 3, f"ring 2  {o['r2'][0]}-{o['r2'][1]} m\n{o['r2'][0]/WALK:.0f}-{o['r2'][1]/WALK:.0f} s walk")
        lab(180, (o["danger_from"] + (half - REF)) / 2 + 2, "danger band: nests, Cold Smoke", "#7a2a1e")
        ax.text(0, -REF + 6, "OPEN\nSIDE", ha="center", va="center", fontsize=7, color="#f7e7c0", weight="bold", zorder=12)
        ax.text(0, 0, "GRAND\nENGINE\n1.5x", ha="center", va="center", fontsize=7.5, color="white", weight="bold", zorder=12)
        ax.text(0, half - 5, "N", ha="center", va="center", fontsize=9, weight="bold", color=INK)
        # scale bar 20 m
        ax.plot([-half + 6, -half + 26], [-half + 6, -half + 6], color=INK, lw=2)
        ax.text(-half + 16, -half + 9, "20 m", ha="center", fontsize=7)
    ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])
    for s in ax.spines.values(): s.set_visible(False)

def legend(fig, y=0.035):
    items = [
        Line2D([], [], marker="s", ls="", color=ORE["coal"], ms=8, label="coal"),
        Line2D([], [], marker="s", ls="", color=ORE["iron"], ms=8, label="iron"),
        Line2D([], [], marker="s", ls="", color=ORE["copper"], ms=8, label="copper"),
        Line2D([], [], marker="s", ls="", color=ORE["aurite"], ms=8, label="aurite"),
        Line2D([], [], color="#f0b03a", lw=3, label="open side (south)"),
        Line2D([], [], color=INK, ls=(0, (3, 2)), lw=1, label="2x fallback outline"),
        Line2D([], [], color="#6b6b6b", ls=(0, (2, 2)), lw=1, label="reserved clear ring"),
        Line2D([], [], color="#d08a2c", ls=(0, (4, 3)), lw=1.2, label="power field at start (south side)"),
        Line2D([], [], color="#4a443c", ls=(0, (1, 1.5)), lw=1, label="sealed-side rich pocket"),
        Line2D([], [], color="#a33a2a", ls=(0, (5, 3)), lw=2, label="raid spawn arc"),
        Line2D([], [], marker="o", ls="", color="#a33a2a", ms=8, label="nest site"),
    ]
    fig.legend(handles=items, loc="lower center", ncol=6, fontsize=8, frameon=False, bbox_to_anchor=(0.5, y))

notes = {
 "L1": ["Map 160 x 160 m. Everything is in view from the engine.",
        "Fast tutorial; hand carrying barely hurts, so the belt lesson is weak.",
        "Ring 0 sits inside the 2x footprint's yard: if 2x is chosen, ring 0 must move.",
        "Danger band only ~14 m deep: raids arrive almost at once."],
 "L2": ["Map 224 x 224 m. Ring 0 in sight, rings 1-2 a short trip out.",
        "Ore stays put if the engine goes 2x (rings measured from a fixed square).",
        "Ring 0: 4 pairs (south only). Ring 1: 6 lines (south half). Ring 2: 8 blocks (all round).",
        "Danger band ~30 m deep: walk-in time for raid tells; one nest site SE."],
 "L3": ["Map 256 x 256 m. One coal + one iron 2x2 close, the rest far.",
        "Lessons 1-12 play on the pair; the real map opens at ~10 min.",
        "Long belts, a trunk/bus and outposts; more line to defend in raids.",
        "The starter pair sits inside the 2x yard: it goes if 2x is chosen."],
}

for key, o in OPTIONS.items():
    fig = plt.figure(figsize=(10, 11.2), dpi=110, facecolor=BG)
    ax = fig.add_axes([0.04, 0.17, 0.92, 0.77])
    draw_option(ax, key, o)
    fig.text(0.5, 0.965, o["title"], ha="center", fontsize=14, weight="bold", color=INK)
    for i, line in enumerate(notes[key]):
        fig.text(0.06, 0.145 - i * 0.022, "- " + line, fontsize=9, color=INK)
    legend(fig, 0.0)
    fig.savefig(f"{OUT}/Level Designer - map {key}.png", facecolor=BG)
    plt.close(fig)

# side by side, same scale
fig = plt.figure(figsize=(16, 6.4), dpi=100, facecolor=BG)
big = 128
widths = [OPTIONS[k]["half"] for k in ("L1", "L2", "L3")]
x = 0.02
for k in ("L1", "L2", "L3"):
    w = 0.30 * OPTIONS[k]["half"] / big
    ax = fig.add_axes([x + (0.30 - w) / 2, 0.16 + (0.72 - 0.72 * OPTIONS[k]["half"] / big) / 2, w, 0.72 * OPTIONS[k]["half"] / big])
    draw_option(ax, k, OPTIONS[k], compact=True)
    fig.text(x + 0.15, 0.91, OPTIONS[k]["title"].replace("  - recommended", "\n(recommended)"), ha="center", fontsize=11, weight="bold", color=INK)
    fig.text(x + 0.15, 0.13, f"{2*OPTIONS[k]['half']} x {2*OPTIONS[k]['half']} m", ha="center", fontsize=10, color=INK)
    x += 0.33
fig.text(0.5, 0.975, "Ore rings and map size: the three options at the same scale", ha="center", fontsize=14, weight="bold", color=INK)
legend(fig, 0.0)
fig.savefig(f"{OUT}/Level Designer - map options compared.png", facecolor=BG)
print("ok")
