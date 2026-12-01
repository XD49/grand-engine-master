"""Level Designer: one face of the Gasket vs Systems' tray lanes (Y2). Three port options.
Usage: python ld_ports.py "<out dir>"
"""
import sys
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
E, C = 23.5, 48.5           # engine edge, Gasket centre line (south face, y negative)
BG, WALL, ENG = "#efe9df", "#6b5a4a", "#8c8c8c"
LANES = [  # (x0, x1, label, colour, crosses wall)
    (-12, -10, "ore tray", "#b5651d", True),
    (-8, -6, "stair apron", "#9db0c4", False),
    (-4, -2, "", "#c9a227", True),
    (-1, 2, "bar plates", "#c9a227", True),
    (3, 5, "", "#c9a227", True),
    (8, 10, "fuel tray", "#333333", True),
]
OPTIONS = [
    ("A  Triple intake port  (pick)", [(-13, -9), (-5, 5), (7, 11)],
     "3 openings per face: ore slit 4 m, gate 10 m\n(= the low centre bay), fuel slit 4 m.\nEvery belt goes straight. 18 m open per face.\nUnused slits: seal with your own steel wall."),
    ("B  One wide intake port", [(-13, 11)],
     "One 24 m port spans every lane.\nSimple, belts straight, but a third of\nthe face is open: the wall stops little."),
    ("C  One centre gate, bend belts", [(-5, 5)],
     "Keep 8 ports (gate widened 8 -> 10 m for the plates).\nOre and fuel would have to jog into the gate,\nbut the plate lanes already fill it: no room.\nWorks only if those belts go round by the corners."),
]

fig, axes = plt.subplots(1, 3, figsize=(15, 7), facecolor=BG)
for ax, (title, ports, note) in zip(axes, OPTIONS):
    ax.set_facecolor(BG); ax.set_aspect("equal")
    ax.set_xlim(-30, 30); ax.set_ylim(-75, -18); ax.axis("off")
    ax.add_patch(Rectangle((-30, -E), 60, 6, fc=ENG, zorder=2))
    ax.text(0, -20.5, "engine south face (1.5x edge)", ha="center", fontsize=8, color="white", zorder=3)
    ax.add_patch(Rectangle((-5, -E - 4), 10, 4, fc="none", ec="#555", ls="--", lw=1, zorder=3))
    ax.text(0, -E - 2.4, "low bay", ha="center", fontsize=6.5, color="#555", zorder=3)
    # Gasket: solid except ports
    edges = [-30] + [v for p in sorted(ports) for v in p] + [30]
    for a, b in zip(edges[0::2], edges[1::2]):
        ax.add_patch(Rectangle((a, -C - 0.5), b - a, 1, fc=WALL, zorder=5))
    for a, b in ports:
        ax.annotate("", xy=(a, -C - 2.2), xytext=(b, -C - 2.2),
                    arrowprops=dict(arrowstyle="<->", color="#a33", lw=1))
        ax.text((a + b) / 2, -C - 4.2, f"{b - a} m", ha="center", fontsize=7, color="#a33")
    # lanes
    for x0, x1, lab, col, crosses in LANES:
        if not crosses:
            ax.add_patch(Rectangle((x0, -E - 3), x1 - x0, 3, fc=col, alpha=0.8, zorder=4))
            continue
        straight = any(a <= x0 and x1 <= b for a, b in ports)
        if straight:
            ax.add_patch(Rectangle((x0, -60), x1 - x0, 60 - E, fc=col, alpha=0.75, zorder=4))
        else:  # no straight way out: stop in the yard, mark it
            ax.add_patch(Rectangle((x0, -44), x1 - x0, 44 - E, fc=col, alpha=0.75, zorder=4))
            ax.text((x0 + x1) / 2, -46.2, "x", ha="center", va="center", fontsize=14, color="#a33", weight="bold", zorder=6)
    for x0, x1, lab, col, crosses in LANES:
        if lab:
            ax.text((x0 + x1) / 2, -E - 3.8 - (0 if crosses else 0.6), lab, ha="center", va="top",
                    fontsize=6.5, rotation=90, color="#222", zorder=6)
    ax.text(-29, -C + 1.3, "the Gasket (25 m out)", fontsize=7, color=WALL)
    ax.text(-29, -60.5, "to ring 1 (30-38 m)", fontsize=7, color="#555")
    ax.set_title(title, fontsize=11, loc="left")
    ax.text(-29, -63, note, fontsize=8, va="top", color="#222",
            bbox=dict(fc="white", ec="#ccc", alpha=0.9))
fig.suptitle("One face of the Gasket vs the tray lanes (Systems Y2). Same on all 4 faces; ring 0 (14-20 m) sits inside, only ring-1 belts cross.",
             fontsize=11)
fig.tight_layout()
fig.savefig(f"{OUT}/Level Designer - Gasket ports vs tray lanes.png", facecolor=BG, dpi=110)
print("ok")
