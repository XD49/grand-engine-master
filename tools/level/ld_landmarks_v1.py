# Landmarks v1 (Level Designer, 2026-12-03): world-scale test (4 km diameter, engine at the centre), PROPOSED rings
# (Home / Outskirts / Wilds / Deep, GM regions + Valheim "distance band + noise"), near set + world layer.
# One top-down panel per ring (each zoomed to that ring; the ring itself highlighted).
# Run: python tools/level/ld_landmarks_v1.py "D:/Game Dev/Dopamine Factory/reports/board/img"
import sys, os, math
import numpy as np
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, RegularPolygon, Polygon

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
# ---- PROPOSED numbers (shared with tools/blender/make_ld_landmarks_v1.py) ----
RINGS = [("Home", 0, 150, "#7a5a3a"), ("Outskirts", 150, 600, "#5e5a52"), ("Wilds", 600, 1400, "#4e5862"), ("Deep", 1400, 2000, "#3a3e46")]
EDGE_NOISE = 60            # ring edges wobble +-60 m (about one 64 m zone); Home is the locked court, no wobble
WORLD_R = 2000
FACES = {"S": ((0, -1), "#e8c020"), "E": ((1, 0), "#d8783a"), "N": ((0, 1), "#7fb0e0"), "W": ((-1, 0), "#b98ad8")}
WALL, PORT_HALF, ENGINE = 73, 12.5, 23.5
PYLON_R, FALLEN_R, STACK_R = 400, 1000, 1700        # one per wedge, near the face's road (along the face axis)
PYLON_OFF, FALLEN_OFF, STACK_OFF = 20, 150, -150   # sideways from the road (m); big ones >=150 m off so the road keeps its view home


def wobble(theta, i):
    return EDGE_NOISE * (0.6 * np.sin(3 * theta + i) + 0.4 * np.sin(7 * theta + 2.1 * i))


def place(face, r, off):
    (dx, dy), _ = FACES[face]
    return dx * r - dy * off, dy * r + dx * off


def draw(ax, focus):
    th = np.linspace(0, 2 * np.pi, 720)
    for i in range(len(RINGS) - 1, -1, -1):
        name, r0, r1, col = RINGS[i]
        rr = r1 + (wobble(th, i) if i > 0 and i < len(RINGS) - 1 else 0)
        a = 1.0 if name == focus else 0.55
        ax.fill(rr * np.cos(th), rr * np.sin(th), color=col, alpha=a, lw=0, zorder=1)
        ax.plot(rr * np.cos(th), rr * np.sin(th), color="#d9d2c5" if name == focus else "#6b665e", lw=1.4 if name == focus else 0.6, zorder=2)
    ax.add_patch(Circle((0, 0), WORLD_R + 60, fc="none", ec="#9fb4c0", lw=6, alpha=0.5, zorder=2))      # Cold Smoke wall
    for f, ((dx, dy), col) in FACES.items():                                                           # pilgrim roads
        ax.plot([dx * WALL, dx * WORLD_R], [dy * WALL, dy * WORLD_R], color=col, lw=1.2, alpha=0.8, zorder=3)
        for (r, off, shape, s) in ((PYLON_R, PYLON_OFF, 4, 1.0), (FALLEN_R, FALLEN_OFF, 6, 1.6), (STACK_R, STACK_OFF, 3, 1.3)):
            x, y = place(f, r, off)
            ax.add_patch(RegularPolygon((x, y), shape, radius=s * VIEW[focus] / 45, fc=col, ec="#1c1b1a", lw=1, zorder=6))
        for sgn in (-1, 1):                                                                            # A: port masts
            x, y = (sgn * 14.5, dy * WALL) if dx == 0 else (dx * WALL, sgn * 14.5)
            ax.add_patch(Circle((x, y), VIEW[focus] / 140, fc=col, ec="none", zorder=7))
    ax.add_patch(Rectangle((-WALL, -WALL), 2 * WALL, 2 * WALL, fc="none", ec="#d9d2c5", lw=1.0, zorder=4))   # the Gasket (ports not drawn at world scale)
    for sx in (-1, 1):
        for sy in (-1, 1):
            ax.add_patch(RegularPolygon((sx * (WALL + 5), sy * (WALL + 5)), 6, radius=VIEW[focus] / 90, fc="#9a9086", ec="#e8e2d6", lw=0.8, zorder=7))
    ax.add_patch(Rectangle((-ENGINE, -ENGINE), 2 * ENGINE, 2 * ENGINE, fc="#8e877d", ec="none", zorder=5))
    ax.add_patch(Circle((0, 0), VIEW[focus] / 60, fc="#ffd34a", ec="#1c1b1a", lw=1, zorder=8))
    v = VIEW[focus]; ax.set_xlim(-v, v); ax.set_ylim(-v, v); ax.set_aspect("equal")
    ax.set_facecolor("#1c1b1a"); ax.tick_params(colors="#8a8378", labelsize=7)
    for s in ax.spines.values(): s.set_color("#55514b")
    r0, r1 = [(a, b) for (n, a, b, c) in RINGS if n == focus][0]
    ax.set_title("%s  %d-%d m  (PROPOSED)" % (focus, r0, r1), color="#ece8e0", fontsize=12, weight="bold", loc="left")


VIEW = {"Home": 170, "Outskirts": 650, "Wilds": 1450, "Deep": 2120}
NOTES = {"Home": "Locked court (wall 73, map +-120). Near set: A port masts (face colour), B corner ruins, C beacon at the centre.",
         "Outskirts": "Pylons (25 m, square) at 400 m beside each road. Thin seams. On foot: the road home is the face's colour.",
         "Wilds": "Fallen Engines (35 m wreck, hexagon) at 1 km, 150 m off each road (so the road keeps its view home) = the outpost sites (warm halts).",
         "Deep": "Stacks (90 m, triangle) at 1.7 km pierce the Cold Smoke: the goal you see from the Wilds. Train only."}
fig, axs = plt.subplots(2, 2, figsize=(14, 15), dpi=110)
fig.patch.set_facecolor("#1c1b1a")
for ax, n in zip(axs.flat, ["Home", "Outskirts", "Wilds", "Deep"]):
    draw(ax, n)
    import textwrap; ax.text(0.01, -0.07, "\n".join(textwrap.wrap(NOTES[n], 78)), transform=ax.transAxes, color="#cfc8bc", fontsize=9, va="top")
fig.text(0.02, 0.975, "Landmarks v1: rings and landmarks in a 4 km test world (engine at the centre)", color="#ece8e0", fontsize=17, weight="bold")
fig.text(0.02, 0.945, "Yellow dot = engine + home beacon.  Coloured lines = the four pilgrim roads (one per face, in that face's colour).  "
                      "\nSquare = Pylon, hexagon = Fallen Engine, triangle = Stack (one per wedge).  Pale ring = Cold Smoke wall.  Ring edges wobble +-60 m (noise).",
         color="#cfc8bc", fontsize=9.5)
fig.subplots_adjust(top=0.915, bottom=0.06, hspace=0.26, wspace=0.12)
p = os.path.join(OUT, "Level Designer - Landmarks v1 rings top-down.png")
fig.savefig(p, facecolor=fig.get_facecolor()); print("WROTE", p)
