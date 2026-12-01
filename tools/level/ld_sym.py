"""Level Designer: the phase 1 yard made symmetric, with the port B Gasket.
Usage: python ld_sym.py "<out dir>"
Makes: 'Level Designer - phase 1 yard now vs symmetric.png' and 'Level Designer - court with port B.png'.
South face; x = tiles/metres across from the face centre, y = metres out from the centre (negative = south).
"""
import sys
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
E, C, FIELD_D, FIELD_HW = 23.5, 48.5, 22.5, 29.5
BG, WALL, ENG, FIELD = "#efe9df", "#6b5a4a", "#6d6458", "#d98a2b"
INNER_OUTER = [(-10.5, 16, "coal+iron"), (10.5, 16, "iron+coal"), (-24, 19, "copper"), (24, 19, "iron")]  # Z2: coal + iron mirrored to both ends
ORE = {"coal": "#2f2f2f", "iron": "#5a7fa8", "copper": "#c47a3c", "frozen": "#cfdbe6"}


def tile_rect(ax, t0, t1, out0, out1, **kw):
    """tiles t0..t1 across (inclusive, centre convention), out0..out1 metres out from the engine edge"""
    ax.add_patch(Rectangle((t0 - 0.5, -E - out1), t1 - t0 + 1, out1 - out0, **kw))


def pair(ax, cx, out, ore, label=True):
    """a ring-0 pair: two 2x2 veins, 5 x 2 footprint, centred at cx, its near edge 'out' m from the edge.
    ore is one name, or 'a+b' for a mixed pair (left vein a, right vein b)"""
    ores = ore.split("+") if "+" in ore else [ore, ore]
    for dx, o in zip((-2.5, 0.5), ores):
        ax.add_patch(Rectangle((cx + dx, -E - out - 2), 2, 2, fc=ORE[o], ec="white", lw=0.4, zorder=6))
    if label:
        ax.text(cx, -E - out - 3.4, ore, ha="center", va="top", fontsize=7, zorder=7)


def wall(ax, gaps):
    edges = [-C] + [v for g in sorted(gaps) for v in g] + [C]
    for a, b in zip(edges[0::2], edges[1::2]):
        ax.add_patch(Rectangle((a, -C - 0.5), b - a, 1, fc=WALL, zorder=5))


def base(ax, title):
    ax.set_facecolor(BG); ax.set_aspect("equal"); ax.axis("off")
    ax.set_xlim(-C - 2, C + 2); ax.set_ylim(-C - 7, -E + 9)
    ax.add_patch(Rectangle((-C - 2, -E), 2 * C + 4, 9, fc=ENG, zorder=2))
    ax.text(0, -E + 4.5, "engine, south face", ha="center", va="center", color="white", fontsize=9, zorder=3)
    ax.add_patch(Rectangle((-FIELD_HW, -E - FIELD_D), 2 * FIELD_HW, FIELD_D, fc="none", ec=FIELD, ls="--", lw=1.2, zorder=3))
    ax.text(FIELD_HW + 0.6, -E - 1.5, "power\nfield", ha="left", va="top", fontsize=7, color=FIELD, zorder=3)
    ax.axvline(0, color="#999", lw=0.6, ls=":", zorder=1)
    ax.set_title(title, fontsize=12, loc="left")


fig, (a, b) = plt.subplots(1, 2, figsize=(15, 5.4), facecolor=BG)

# ---------- NOW: start area v1/v2 south face (S2) ----------
base(a, "Now (S2 + the game's ring 0): built for one side")
tile_rect(a, -1, 1, 0, 1.2, fc="#c9a227", zorder=4)                     # one tray
for x, col in [(5, ORE["coal"]), (10, ORE["iron"]), (-11, ORE["iron"])]:  # mouths
    tile_rect(a, x, x, 0, 0.9, fc=col, ec="white", lw=0.5, zorder=4)
tile_rect(a, -8, -7, 0, 3, fc="#9db0c4", zorder=4); a.text(-7.5, -E - 3.6, "stair\n(west only)", ha="center", va="top", fontsize=6.5)
a.add_patch(Rectangle((6.5, -E - 4), 2, 2, fc="#8a6a3a", zorder=4)); a.text(7.5, -E - 4.6, "pile", ha="center", va="top", fontsize=6.5)
for cx, out, ore in [(5, 17, "coal"), (18, 16, "iron"), (-13, 19, "iron"), (-24, 21, "copper")]:
    pair(a, cx, out, ore)
wall(a, [(-4, 4)])
a.text(-C, -C - 3.5, "8 m gate; ore and fuel lanes have no straight way out", fontsize=8, color="#a33")
a.text(-C, -C - 6, "In game (Layout.cs L2): ring-0 bearings jitter, distances roll 14-20 m, patches flip at random.", fontsize=7.5, color="#444")

# ---------- PROPOSED: symmetric ----------
base(b, "Proposed: mirror-symmetric, same on every face")
for t0, t1 in [(-4, -3), (-1, 1), (3, 4)]:
    tile_rect(b, t0, t1, 0, 1.2, fc="#c9a227", zorder=4)
for t, col in [(-11, ORE["iron"]), (-10, ORE["coal"]), (10, ORE["coal"]), (11, ORE["iron"])]:  # Z2 twin basins: fuel inside, ore outside
    tile_rect(b, t, t, 0, 1.2, fc=col, ec="white", lw=0.4, zorder=4)
b.text(-10.5, -E + 0.6, "basin", ha="center", fontsize=6, color="white", zorder=5); b.text(10.5, -E + 0.6, "basin", ha="center", fontsize=6, color="white", zorder=5)
for s in (-1, 1):
    t0, t1 = (7, 8) if s > 0 else (-8, -7)
    tile_rect(b, t0, t1, 0, 3, fc="#9db0c4", zorder=4)
    b.text(s * 7.5, -E - 3.6, "stair", ha="center", va="top", fontsize=6.5)
b.add_patch(Rectangle((-5.5, -E - 4), 11, 4, fc="none", ec="#555", ls="--", lw=0.8, zorder=4))
b.text(0, -E - 2, "low bay", ha="center", fontsize=6.5, color="#555", zorder=5)
b.add_patch(Rectangle((-1, -E - 7), 2, 2, fc="#8a6a3a", zorder=4)); b.text(0, -E - 7.4, "pile", ha="center", va="top", fontsize=6.5)
for cx, out, ore in INNER_OUTER:
    pair(b, cx, out, ore)
for cx, out in [(-10.5, 16), (10.5, 16)]:                            # belt lines straight in
    b.plot([cx, cx], [-E - 1.2, -E - out], color="#777", ls=(0, (2, 2)), lw=1.2, zorder=3)
for cx in (-24, 24):
    b.plot([cx, cx, cx * 0.46], [-E - 19, -E - 12, -E - 12], color="#777", ls=(0, (2, 2)), lw=1.2, zorder=3)
b.text(-14.5, -E - 12.8, "belt", fontsize=6.5, color="#666")
wall(b, [(-12, 12)])
b.annotate("", xy=(-12, -C - 2.2), xytext=(12, -C - 2.2), arrowprops=dict(arrowstyle="<->", color="#a33"))
b.text(0, -C - 4.2, "port B: 24 m, centred: every basin lane goes straight out (0.5 m spare each side)", ha="center", fontsize=8, color="#a33")
b.text(-C, -C - 6.5, "ring 0 fixed (no jitter, no flips); ring 1 and beyond stay seeded.", fontsize=7.5, color="#444")

fig.suptitle("Phase 1 yard (the south face, ring 0 inside the Gasket): now vs symmetric", fontsize=13)
fig.tight_layout()
fig.savefig(f"{OUT}/Level Designer - phase 1 yard now vs symmetric (Z2).png", facecolor=BG, dpi=105)

# ---------- whole court with port B ----------
fig, ax = plt.subplots(figsize=(9.5, 10), facecolor=BG)
ax.set_facecolor(BG); ax.set_aspect("equal"); ax.axis("off")
L = 58; ax.set_xlim(-L, L); ax.set_ylim(-L - 4, L)
ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc=ENG, zorder=2))
ax.text(0, 0, "GRAND\nENGINE\n1.5x", ha="center", va="center", color="white", fontsize=10, weight="bold", zorder=3)


def R(p, k):
    x, y = p
    for _ in range(k):
        x, y = -y, x
    return x, y


def poly(pts, k, **kw):
    ax.add_patch(Polygon([R(p, k) for p in pts], closed=True, **kw))


for k in range(4):  # k=0 south, then turned 90 deg each time
    is_s = k == 0
    # Gasket: two pieces per face between the port (+-12) and the corner openings (3 m)
    for a0, a1 in [(-C + 3, -12), (12, C - 3)]:
        poly([(a0, -C - 0.5), (a1, -C - 0.5), (a1, -C + 0.5), (a0, -C + 0.5)], k, fc=WALL, zorder=5)
    for cx, out, ore in INNER_OUTER:
        ores = ore.split("+") if "+" in ore else [ore, ore]
        for dx, o in zip((-2.5, 0.5), ores):
            y0 = -E - out - 2
            poly([(cx + dx, y0), (cx + dx + 2, y0), (cx + dx + 2, y0 + 2), (cx + dx, y0 + 2)], k,
                 fc=ORE[o] if is_s else ORE["frozen"], ec="white" if is_s else "#8aa", lw=0.5, zorder=6)
    for s in (-1, 1):  # stairs both sides
        t0 = 6.5 if s > 0 else -8.5
        poly([(t0, -E), (t0 + 2, -E), (t0 + 2, -E - 3), (t0, -E - 3)], k, fc="#9db0c4", zorder=4)
    poly([(-11.5, -E), (11.5, -E), (11.5, -E - 1.2), (-11.5, -E - 1.2)], k, fc="#c9a227" if is_s else "#8f8778", zorder=4)
poly([(-FIELD_HW, -E), (FIELD_HW, -E), (FIELD_HW, -E - FIELD_D), (-FIELD_HW, -E - FIELD_D)], 0, fc="none", ec=FIELD, ls="--", lw=1.2, zorder=3)
ax.text(0, -E - 9, "SOUTH (opens first)", ha="center", fontsize=9, color="#7a5a1a", weight="bold", zorder=7)
for k, nm in [(1, "EAST"), (2, "NORTH"), (3, "WEST")]:
    x, y = R((0, -E - 9), k)
    ax.text(x, y, nm + " (sealed)", ha="center", va="center", fontsize=8, color="#555", rotation=90 if k % 2 else 0, zorder=7)
ax.text(0, -C - 2.8, "intake port 24 m", ha="center", fontsize=8, color="#a33")
ax.text(C - 1, -C - 2.8, "exhaust port 6 m", ha="right", fontsize=8, color="#a33")
ax.text(-L + 1, -L - 2, "The Gasket, 97 x 97 m: 4 intake ports (24 m, centred) + 4 exhaust ports (corners, 6 m). "
        "Every face mirror-symmetric;\nsealed faces show the same 4 slots frozen. Field dashed (south only at start). "
        "Trays: Systems' symmetric Y2, Z2 twin basins at +-10..11 (fuel inner, ore outer).", fontsize=7.5, color="#333", va="top")
ax.set_title("The court with port B: the same on every face", fontsize=13)
fig.tight_layout()
fig.savefig(f"{OUT}/Level Designer - court with port B (Z2).png", facecolor=BG, dpi=105)
print("ok")
