"""Level Designer: ore patches further from the Gasket + non-square patch outlines.
Usage: python ld_patch.py "<out dir>"
Makes: 'Level Designer - ore further from the wall.png' and 'Level Designer - ore patch shapes.png'.
South face; x across from the face centre, y negative = south. Engine edge 23.5 (the fixed 1.5x square), Gasket line 48.5.
"""
import sys, math, random
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, Circle

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
E, C, F, HW = 23.5, 48.5, 46.0, 29.5
BG, WALL, ENG, LINE, RED, GREEN = "#efe9df", "#6b5a4a", "#6d6458", "#1f8fd6", "#c0392b", "#2e8b57"
ORE = {"coal": "#2f2f2f", "iron": "#5a7fa8", "copper": "#c47a3c"}
OLD = [(5, 17, "coal"), (18, 16, "iron"), (-13, 19, "iron"), (-24, 21, "copper")]     # as drawn on ld-buildline (near edge, m out)
NEW = [(5, 15.0, "coal"), (18, 14.5, "iron"), (-13, 16.5, "iron"), (-24, 16.5, "copper")]  # clamped into 14.5..16.5
PAD = 1.0


def court(ax, title, ylo=-C - 8):
    ax.set_facecolor(BG); ax.set_aspect("equal"); ax.axis("off")
    ax.set_xlim(-C - 1, C + 1); ax.set_ylim(ylo, -E + 7)
    ax.add_patch(Rectangle((-C - 1, -E), 2 * C + 2, 7, fc=ENG, zorder=2))
    ax.text(0, -E + 3.5, "engine, south face", ha="center", va="center", color="white", fontsize=9, zorder=3)
    ax.add_patch(Polygon([(-E, -E), (E, -E), (F, -F), (-F, -F)], closed=True, fc=LINE, alpha=0.08, zorder=1))
    ax.plot([-E, -F, F, E], [-E, -F, -F, -E], color=LINE, lw=1.8, zorder=3)
    for a0, a1 in [(-C + 3, -12), (12, C - 3)]:
        ax.add_patch(Rectangle((a0, -C - 0.5), a1 - a0, 1, fc=WALL, zorder=5))
    for t0 in (-11.5, 9.5):
        ax.add_patch(Rectangle((t0, -E - 1.2), 2, 1.2, fc="#c9a227", zorder=4))
    for t0 in (-8.5, 6.5):
        ax.add_patch(Rectangle((t0, -E - 3), 2, 3, fc="#9db0c4", zorder=4))
    ax.set_title(title, fontsize=12, loc="left")


def pair(ax, cx, out, ore, alpha=1.0, z=6):
    for dx in (-2.5, 0.5):
        ax.add_patch(Rectangle((cx + dx, -E - out - 2), 2, 2, fc=ORE[ore], ec="white", lw=0.4, alpha=alpha, zorder=z))


# ---------- picture 1: further from the wall ----------
fig, (a, b) = plt.subplots(1, 2, figsize=(15, 4.4), facecolor=BG)
court(a, "Ring 0 on ld-buildline (L2 band 14-20 m)")
for cx, out, ore in OLD:
    pair(a, cx, out, ore)
a.add_patch(Rectangle((-29.5, -E - 22), 59, 8, fc="#d98a2b", alpha=0.10, zorder=1))
a.annotate("", xy=(-22, -C + 0.5), xytext=(-22, -E - 23), arrowprops=dict(arrowstyle="<->", color=RED))
a.text(-19.5, -E - 23.2, "only 1.5 m to the wall", color=RED, fontsize=8.5, weight="bold", va="center", zorder=8, bbox=dict(fc=BG, ec="none", pad=0.5))
a.text(-C, -C - 3.5, "Patches can reach 22 m out; the wall's inner face is at 24.5 m.\n"
       "The copper pair here ends 1.5 m from the wall.", fontsize=8, color="#333", va="top")

court(b, "New: ring 0 at 14.5-16.5 m, at least 5 m clear of the Gasket")
for cx, out, ore in OLD:
    pair(b, cx, out, ore, alpha=0.18, z=3)
for cx, out, ore in NEW:
    pair(b, cx, out, ore)
b.add_patch(Rectangle((-29.5, -E - 19.5), 59, 5, fc=GREEN, alpha=0.10, zorder=1))
b.add_patch(Rectangle((-C + 3, -C + 0.5), 2 * C - 6, 5, fc="none", ec=GREEN, hatch="///", lw=0, alpha=0.5, zorder=2))
b.annotate("", xy=(-35, -C + 0.5), xytext=(-35, -E - 19.5), arrowprops=dict(arrowstyle="<->", color=GREEN))
b.text(8, -E - 22.2, "5 m clear (ore_gasket_clear_m)", color=GREEN, fontsize=8.5, weight="bold", va="center", zorder=8, bbox=dict(fc=BG, ec="none", pad=0.5))
b.text(-C, -C - 3.5, "Near edge 14.5-16.5 m (reserve 14.5 stays), veins end <= 18.5 m, the blob <= 19.5 m.\n"
       "Faded = where they were. Inside L2's 14-20 band; first coal belt about 15-17 tiles.", fontsize=8, color="#333", va="top")
fig.suptitle("Ore further from the wall (director on ld-buildline). Outside the wall, ring 1 starts at 32 m (was 30), same 5 m rule.", fontsize=12.5)
fig.tight_layout()
fig.savefig(f"{OUT}/Level Designer - ore further from the wall.png", facecolor=BG, dpi=105)


# ---------- picture 2: patch shapes ----------
def blob(cx, cy, hx, hy, seed, pad=PAD, noise=0.15, n=28):
    """the shape rule: an ellipse round the vein box, 2-3 lobes of noise, never inside the veins, at most pad of spill"""
    rnd = random.Random(seed)
    p1, p2, p3 = rnd.uniform(0, 6.3), rnd.uniform(0, 6.3), rnd.uniform(0, 6.3)
    pts = []
    for i in range(n):
        t = 2 * math.pi * i / n
        c, s = math.cos(t), math.sin(t)
        box = min(hx / max(abs(c), 1e-6), hy / max(abs(s), 1e-6))           # distance to the vein box along t
        ell = 1.0 / math.sqrt((c / (hx * 1.12)) ** 2 + (s / (hy * 1.25)) ** 2)
        k = 0.5 * math.sin(2 * t + p1) + 0.3 * math.sin(3 * t + p2) + 0.2 * math.sin(5 * t + p3)
        r = ell * (1 + noise * k) + pad * 0.35
        r = max(r, box + 0.25)                                               # never cut into a vein
        cap = 1.0 / math.sqrt((c / (hx + pad)) ** 2 + (s / (hy + pad)) ** 2) if True else r
        r = min(r, max(cap, box + 0.25))                                     # at most pad of spill
        pts.append((cx + r * c, cy + r * s))
    return pts, rnd


def veins(ax, cx, cy, ore, sz=2, layout=((-2.5, 0), (0.5, 0)), base="square"):
    for dx, dy in layout:
        x0, y0 = cx + dx, cy + dy - sz / 2
        if base == "square":
            ax.add_patch(Rectangle((x0, y0), sz, sz, fc="#5a4c40", zorder=3))
        for i in range(7):
            r = random.Random(int(x0 * 13 + i))
            ax.add_patch(Rectangle((x0 + r.uniform(0.1, sz - 0.5), y0 + r.uniform(0.1, sz - 0.5)), 0.35, 0.35, fc=ORE[ore], zorder=5))
        ax.add_patch(Rectangle((x0, y0), sz, sz, fc="none", ec="#ffffff", ls=":", lw=0.8, zorder=6))


fig, axs = plt.subplots(2, 3, figsize=(15, 8.6), facecolor=BG)
titles = ["Today: square bases (looks cheap)", "1 Blob (pick): one ragged outline", "2 Cluster: lumpy mounds, loose rubble"]
cases = [("pair 5x2 (ring 0)", 2, ((-2.5, 0), (0.5, 0)), 2.5, 1.0, "copper"),
         ("block 7x7 (ring 2)", 3, ((-3.5, -2), (0.5, -2), (-3.5, 2), (0.5, 2)), 3.5, 3.5, "iron")]
for row, (nm, sz, lay, hx, hy, ore) in enumerate(cases):
    for col in range(3):
        ax = axs[row][col]; ax.set_facecolor("#8c8478"); ax.set_aspect("equal")
        ax.set_xticks([]); ax.set_yticks([])
        ax.set_xlim(-7, 7); ax.set_ylim(-6, 6)
        for g in range(-7, 8):
            ax.axvline(g + 0.5, color="#9a9286", lw=0.4, zorder=0); ax.axhline(g + 0.5, color="#9a9286", lw=0.4, zorder=0)
        cy = 0 if sz == 2 else 0
        if col == 0:
            veins(ax, 0, cy, ore, sz, lay, "square")
        elif col == 1:
            pts, rnd = blob(0, cy, hx, hy, seed=7 + row)
            ax.add_patch(Polygon(pts, closed=True, fc="#5a4c40", ec="#3d332b", lw=1.2, zorder=2))
            for i in range(4):                                               # patch_scatter_n stones in the spill
                t = rnd.uniform(0, 6.3); r = 1.0 / math.sqrt((math.cos(t) / (hx + 0.6)) ** 2 + (math.sin(t) / (hy + 0.6)) ** 2)
                ax.add_patch(Circle((r * math.cos(t), cy + r * math.sin(t)), rnd.uniform(0.15, 0.3), fc=ORE[ore], zorder=4))
            veins(ax, 0, cy, ore, sz, lay, "none")
        else:
            rnd = random.Random(31 + row)
            for k, (dx, dy) in enumerate(lay):
                vx, vy = dx + sz / 2, cy + dy
                pts, _ = blob(vx, vy, sz / 2, sz / 2, seed=50 + k + row * 10, pad=0.5, noise=0.25)
                ax.add_patch(Polygon(pts, closed=True, fc="#5a4c40", ec="#3d332b", lw=1.0, zorder=2))
            for i in range(7):
                t = rnd.uniform(0, 6.3); r = rnd.uniform(0.6, 1.0) * (hx + 0.8)
                ax.add_patch(Circle((r * math.cos(t), cy + 0.8 * r * math.sin(t)), rnd.uniform(0.12, 0.28), fc="#5a4c40", zorder=3))
            veins(ax, 0, cy, ore, sz, lay, "none")
        if row == 0:
            ax.set_title(titles[col], fontsize=11.5, loc="left")
        if col == 0:
            ax.set_ylabel(nm, fontsize=10)
fig.text(0.01, 0.01, "Grid = 1 m game tiles. Dotted squares = the vein tiles a drill sits on: they do not change (gameplay is the same). "
         "Only the look changes.\nBlob rule: an ellipse round the vein box with 2-3 lobes of noise (patch_noise 0.15), never cutting a vein, "
         "at most patch_pad_m 1.0 of spill (Art's 1 m frost creep limit), patch_scatter_n 4 loose stones.",
         fontsize=8.5, color="#333")
fig.suptitle("Ore patch outline: not square (director on art-frost-crust-r3). Plan view; Art makes the real look.", fontsize=13)
fig.tight_layout(rect=(0, 0.05, 1, 1))
fig.savefig(f"{OUT}/Level Designer - ore patch shapes.png", facecolor=BG, dpi=100)
print("ok")
