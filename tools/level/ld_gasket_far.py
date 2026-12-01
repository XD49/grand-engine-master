# Gasket twice as far: today vs reading 1 (double the gap from the engine face) vs reading 2 (double from the centre).
# Level Designer, 2026-12-02. Plan view, same scale, metres from the engine centre; south (the open face) is down.
# Run: python tools/level/ld_gasket_far.py "D:/Game Dev/Dopamine Factory/reports/board/img"
import sys, os, math
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Polygon, Wedge, PathPatch
from matplotlib.path import Path

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
E = 23.5                     # engine edge / ring reference square (1.5x)
SIPHON, WALK, RUN = 5.0, 4.5, 6.75

OPTS = [
    dict(key="today", title="Today (locked v05)", row=49, ring1=(32, 41), ring2=(45, 55), front=84.5, mapH=112, field=46, ring3=None),
    dict(key="R1", title="Reading 1 (pick): double the gap from the face", row=73, ring1=(32, 41), ring2=(56, 66), front=108.5, mapH=120, field=46, ring3=None),
    dict(key="R2", title="Reading 2: double from the centre", row=97, ring1=(45, 58), ring2=(80, 90), front=132.5, mapH=140, field=46, ring3=None),
]
RING0, RING1 = (14.5, 16.5 + 2), (32, 38 + 3)


def sq_band(ax, r0, r1, color, alpha, clip=None, z=1):
    """square annulus between half-sizes r0 and r1 (from the centre)"""
    verts = [(-r1, -r1), (r1, -r1), (r1, r1), (-r1, r1), (-r1, -r1), (-r0, -r0), (-r0, r0), (r0, r0), (r0, -r0), (-r0, -r0)]
    codes = [Path.MOVETO] + [Path.LINETO] * 3 + [Path.CLOSEPOLY] + [Path.MOVETO] + [Path.LINETO] * 3 + [Path.CLOSEPOLY]
    p = PathPatch(Path(verts, codes), fc=color, ec="none", alpha=alpha, zorder=z)
    ax.add_patch(p)
    if clip is not None: p.set_clip_path(clip)
    return p


def wall(ax, row, c="#d9d2c5"):
    """the Gasket: 1 m thick on tile row `row`, port tiles -12..+12, corner tiles row-3..row open"""
    t0, t1 = row - 0.5, row + 0.5
    pe, ce = 12.5, row - 3.5          # piece runs from the port edge to the corner gap
    for s in (-1, 1):
        for a0, a1 in ((-ce, -pe), (pe, ce)):
            ax.add_patch(Rectangle((a0, s * t0 if s > 0 else -t1), a1 - a0, 1.0, fc=c, ec="none", zorder=5))
            ax.add_patch(Rectangle((s * t0 if s > 0 else -t1, a0), 1.0, a1 - a0, fc=c, ec="none", zorder=5))


def panel(ax, o, lim):
    ax.set_facecolor("#2a2c2f"); ax.set_xlim(-lim, lim); ax.set_ylim(-lim, lim * 0.8); ax.set_aspect("equal")
    ax.set_xticks([]); ax.set_yticks([])
    for s in ax.spines.values(): s.set_color("#555")
    m = o["mapH"]
    ax.add_patch(Rectangle((-m, -m), 2 * m, 2 * m, fc="#3a3d41", ec="#888", lw=1, ls="--", zorder=0))
    # ore rings (square distance from the reference square); ring 0 +-30 deg, ring 1 +-80 deg round south, ring 2 all round
    w0 = Wedge((0, 0), 400, 270 - 30, 270 + 30, transform=ax.transData); w1 = Wedge((0, 0), 400, 270 - 80, 270 + 80, transform=ax.transData)
    sq_band(ax, E + RING0[0], E + RING0[1], "#c9772e", 0.85, w0)
    sq_band(ax, E + o["ring1"][0], E + o["ring1"][1], "#c9772e", 0.55, w1)
    sq_band(ax, E + o["ring2"][0], E + o["ring2"][1] + 3, "#c9772e", 0.32)
    if o["ring3"]: sq_band(ax, E + o["ring3"][0], E + o["ring3"][1], "#c9772e", 0.2)
    # the start build ring (south quarter, out to field_base_m)
    F = o["field"]
    ax.add_patch(Polygon([(-E, -E), (E, -E), (F, -F), (-F, -F)], closed=True, fc="#4fa3e0", ec="#7cc4ff", lw=1.5, alpha=0.28, zorder=3))
    # engine
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#77706a", ec="#cfc6b8", lw=1, zorder=4))
    ax.text(0, 0, "engine", ha="center", va="center", color="w", fontsize=9, zorder=6)
    wall(ax, o["row"])
    # front (fog bank) arc in the south sector
    fr = o["front"]
    ax.plot([-20, 20], [-fr, -fr], color="#b8d0d8", lw=5, alpha=0.8, solid_capstyle="round", zorder=6)
    ax.text(24, -fr, "front", color="#b8d0d8", fontsize=9, va="center", zorder=6)
    # dimension: engine face to wall
    gap = o["row"] - 0.5 - E
    ax.annotate("", xy=(-30, -E), xytext=(-30, -(o["row"] - 0.5)), arrowprops=dict(arrowstyle="<->", color="#ffd34a", lw=1.5), zorder=7)
    ax.text(-32, -(E + gap / 2), "%g m" % gap, color="#ffd34a", fontsize=10, ha="right", va="center", weight="bold", zorder=7)
    ax.set_title(o["title"], color="w", fontsize=11.5, weight="bold", loc="left")


def main():
    fig = plt.figure(figsize=(18, 12.5), dpi=100); fig.patch.set_facecolor("#1d1f22")
    lim = 152
    for i, o in enumerate(OPTS):
        ax = fig.add_axes([0.01 + i * 0.33, 0.30, 0.32, 0.62]); panel(ax, o, lim)
    fig.text(0.01, 0.965, "The Gasket twice as far, with the ore moved out too: some rings inside the wall, some outside (same scale; south is down)", color="w", fontsize=17, weight="bold")
    fig.text(0.01, 0.94, "Orange = ore rings 0 / 1 / 2 (darker = nearer)   blue = the start build quarter (46 m)   pale bars = the wall (port 25 m, corners open)   dashed = map edge   grey-blue = raid front",
             color="#ccc", fontsize=10.5)
    rows = [["", "Today", "Reading 1 (pick)", "Reading 2"],
            ["Wall row / inner face out from the engine", "49 / 25 m", "73 / 49 m", "97 / 73 m"],
            ["Court (outside) / wall pieces", "99 m / 8 x 33 tiles = 264 m", "147 m / 8 x 57 tiles = 456 m (x1.7)", "195 m / 8 x 81 tiles = 648 m (x2.5)"],
            ["Ore rings, metres out (in = inside the wall)", "0: 14.5-16.5 in | 1: 32-38 out | 2: 45-55 out", "0: 14.5-16.5 in | 1: 32-38 in | 2: 56-66 out", "0: 14.5-16.5 in | 1: 45-55 in | 2: 80-90 out"],
            ["Map", "224 x 224", "240 x 240 (x1.15)", "280 x 280 (x1.56)"],
            ["First 10 min (Systems)", "iron line ~6 min, attack by 12", "unchanged", "unchanged"],
            ["Engine to wall: walk / run", "5.6 / 3.7 s", "10.9 / 7.3 s", "16.2 / 10.8 s"],
            ["Raid: front to wall / wall to engine", "7 s / 5 s", "7 s / 10 s", "7 s / 15 s"],
            ["Power reaches ring 1 / the wall (stage)", "- / 1", "2 / 4", "3 / 7"]]
    ax = fig.add_axes([0.01, 0.01, 0.98, 0.27]); ax.axis("off")
    tb = ax.table(cellText=rows, loc="center", cellLoc="left", colWidths=[0.21, 0.25, 0.26, 0.28])
    tb.auto_set_font_size(False); tb.set_fontsize(10); tb.scale(1, 1.55)
    for (r, c), cell in tb.get_celld().items():
        cell.set_edgecolor("#444"); cell.set_text_props(color="w")
        cell.set_facecolor("#2d4a2d" if c == 2 and r > 0 else ("#33363a" if r == 0 else "#26282b"))
        if r == 0: cell.set_text_props(color="w", weight="bold")
    fig.savefig(os.path.join(OUT, "Level Designer - Gasket twice as far.png"), facecolor=fig.get_facecolor()); print("ok")


main()
