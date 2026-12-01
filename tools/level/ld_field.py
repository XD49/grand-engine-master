"""Level Designer: the phase 1 build line (the power field outline) today vs symmetric.
Usage: python ld_field.py "<out dir>"
Today: Power.cs draws a 3-sided line in front of each open side: Half..Half+reach out, +-(Half+6) across.
A: a square ring split on the diagonals; each face's part lights when that face opens (sleeping faces dim).
B: the whole ring lit (powered) from phase 1.
"""
import sys
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
E, C, D, HW = 23.5, 48.5, 22.5, 29.5          # engine edge, Gasket line, field depth at start, today's half-width
F = E + D                                      # 46: outer edge of the field
BG, WALL, ENG, LINE, DIM = "#efe9df", "#6b5a4a", "#6d6458", "#1f8fd6", "#9fb7c9"
ORE = {"coal": "#2f2f2f", "iron": "#5a7fa8", "copper": "#c47a3c"}
L2_RING0 = [(5, 17, "coal"), (18, 16, "iron"), (-13, 19, "iron"), (-24, 21, "copper")]  # unchanged (S2 slots)


def R(p, k):
    x, y = p
    for _ in range(k):
        x, y = -y, x
    return x, y


def poly(ax, pts, k=0, **kw):
    ax.add_patch(Polygon([R(p, k) for p in pts], closed=True, **kw))


def line(ax, pts, k=0, **kw):
    q = [R(p, k) for p in pts]
    ax.plot([p[0] for p in q], [p[1] for p in q], **kw)


def court(ax, title):
    ax.set_facecolor(BG); ax.set_aspect("equal"); ax.axis("off")
    L = 55; ax.set_xlim(-L, L); ax.set_ylim(-L - 6, L)
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc=ENG, zorder=4))
    for k in range(4):
        for a0, a1 in [(-C + 3, -12), (12, C - 3)]:                    # Gasket, port B 24 m, corners 6 m
            poly(ax, [(a0, -C - 0.5), (a1, -C - 0.5), (a1, -C + 0.5), (a0, -C + 0.5)], k, fc=WALL, zorder=5)
        for t0 in (-11.5, 9.5):                                        # Z2 twin basins +-10..11
            poly(ax, [(t0, -E), (t0 + 2, -E), (t0 + 2, -E - 1.2), (t0, -E - 1.2)], k,
                 fc="#c9a227" if k == 0 else "#8f8778", zorder=5)
        for t0 in (-8.5, 6.5):                                         # stairs both sides
            poly(ax, [(t0, -E), (t0 + 2, -E), (t0 + 2, -E - 3), (t0, -E - 3)], k, fc="#9db0c4", zorder=5)
    for cx, out, ore in L2_RING0:
        for dx in (-2.5, 0.5):
            ax.add_patch(Rectangle((cx + dx, -E - out - 2), 2, 2, fc=ORE[ore], ec="white", lw=0.4, zorder=6))
    ax.text(0, 0, "ENGINE", ha="center", va="center", color="white", fontsize=9, weight="bold", zorder=6)
    ax.text(0, -E - 6, "SOUTH (open)", ha="center", fontsize=7.5, color="#7a5a1a", weight="bold", zorder=7)
    ax.set_title(title, fontsize=11.5, loc="left")


fig, axes = plt.subplots(1, 3, figsize=(17, 6.9), facecolor=BG)

# ---- today ----
a = axes[0]; court(a, "Today: a 3-sided line on the open face only")
poly(a, [(-HW, -E), (HW, -E), (HW, -F), (-HW, -F)], 0, fc=LINE, alpha=0.10, zorder=2)
line(a, [(HW, -E), (HW, -F), (-HW, -F), (-HW, -E)], 0, color=LINE, lw=2.6, zorder=6)
a.text(0, -C - 4.2, "59 m wide, 22.5 m deep; nothing on the other 3 faces", ha="center", fontsize=7.5, color=LINE)
a.text(-54, -61, "Power.cs: per open side, Half..Half+reach out, +-(Half+6) across.\n"
       "When a 2nd side opens you get an L with a notched corner.", fontsize=7.5, color="#333", va="bottom")

# ---- A: square ring, diagonal split, sleeping faces dim ----
b = axes[1]; court(b, "A (pick): one square ring, each face wakes")
for k in range(4):
    lit = k == 0
    pts = [(-E, -E), (E, -E), (F, -F), (-F, -F)]                       # this face's quarter of the ring (diagonal split)
    poly(b, pts, k, fc=LINE if lit else DIM, alpha=0.13 if lit else 0.10, zorder=2)
    line(b, [(-F, -F), (F, -F)], k, color=LINE if lit else DIM, lw=2.6 if lit else 1.6, ls="-" if lit else (0, (4, 3)), zorder=6)
    for sx in (-1, 1):
        line(b, [(sx * E, -E), (sx * F, -F)], k, color=LINE if lit else DIM, lw=2.6 if lit else 0.8, ls="-" if lit else ":", zorder=6 if lit else 3)
b.text(0, -C - 4.2, "lit: the open face's quarter, out to 46 m (2.5 m inside the Gasket)", ha="center", fontsize=7.5, color=LINE)
b.text(-54, -61, "Same line on every face; sealed faces' quarters dashed and dim,\n"
       "lit (powered) when that face opens. Corners split on the diagonals.", fontsize=7.5, color="#333", va="bottom")

# ---- B: whole ring lit ----
c = axes[2]; court(c, "B: the whole ring powered from phase 1")
poly(c, [(-F, -F), (F, -F), (F, F), (-F, F)], 0, fc=LINE, alpha=0.10, zorder=1)
line(c, [(-F, -F), (F, -F), (F, F), (-F, F), (-F, -F)], 0, color=LINE, lw=2.6, zorder=6)
c.text(0, -C - 4.2, "power everywhere inside 46 m", ha="center", fontsize=7.5, color=LINE)
c.text(-54, -61, "Sealed faces stay sealed (mouths shut, ore frozen), but you can\n"
       "build and run machines there from minute one. A Systems change.", fontsize=7.5, color="#333", va="bottom")

fig.suptitle("Phase 1 build line (the power field outline), on the Z2 trays and the 24 m port. Ring-0 ore unchanged (L2).",
             fontsize=12.5)
fig.tight_layout()
fig.savefig(f"{OUT}/Level Designer - phase 1 build line today vs symmetric.png", facecolor=BG, dpi=100)
print("ok")
