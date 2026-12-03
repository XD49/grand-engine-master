# Landmarks plan v0 (Level Designer, 2026-12-02): top-down of the locked layout (row 73 Gasket, map +-120) with the
# proposed landmarks. Plan view, metres from the engine centre; south (the face open in phase 1) is down.
# Run: python tools/level/ld_landmarks.py "D:/Game Dev/Dopamine Factory/reports/board/img"
import sys, os
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, RegularPolygon
sys.path.insert(0, os.path.dirname(__file__))
from ld_gasket_far import sq_band, wall, E, RING0

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
ROW, MAP = 73, 120
RING1, RING2 = (32, 41), (56, 66)
FACES = {"S": (0, -1), "E": (1, 0), "N": (0, 1), "W": (-1, 0)}
MAST = {"S": ("#e8c020", "ring"), "E": ("#d8783a", "fork"), "N": ("#7fb0e0", "disc"), "W": ("#b98ad8", "cross")}

fig, ax = plt.subplots(figsize=(11, 11.6), dpi=120)
fig.patch.set_facecolor("#1c1b1a"); ax.set_facecolor("#2a2826")
ax.add_patch(Rectangle((-MAP, -MAP), 2 * MAP, 2 * MAP, fc="#33302c", ec="#8a8378", ls="--", lw=1.2, zorder=0))
sq_band(ax, MAP - 8, MAP, "#5a6a74", 0.45, z=1)                                    # Cold Smoke at the edge (raid fronts)
sq_band(ax, E + RING0[0], E + RING0[1], "#c9772e", 0.8)
sq_band(ax, E + RING1[0], E + RING1[1], "#c9772e", 0.5)
sq_band(ax, E + RING2[0], E + RING2[1] + 3, "#c9772e", 0.3)
ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#8e877d", ec="#d9d2c5", lw=1.5, zorder=4))
wall(ax, ROW)

# C: the home beacon (engine plume): a sight circle = seen over the wall from anywhere on the map
ax.add_patch(Circle((0, 0), 4, fc="#ffd34a", ec="none", zorder=7))
ax.text(0, 0, "C", ha="center", va="center", fontsize=11, weight="bold", color="#1c1b1a", zorder=8)
# A: port masts, a pair on the piers of every port, one colour + top shape per face
for f, (dx, dy) in FACES.items():
    col, top = MAST[f]
    for s in (-1, 1):
        if dx == 0: x, y = s * 14.5, dy * ROW
        else: x, y = dx * ROW, s * 14.5
        ax.add_patch(RegularPolygon((x, y), 4 if top in ("ring", "disc") else 3, radius=3.2, fc=col, ec="#1c1b1a", lw=1, zorder=8))
    lx, ly = dx * (ROW + 9), dy * (ROW + 9)
    ax.text(lx, ly, "A-%s" % f, ha="center", va="center", fontsize=10, weight="bold", color=col, zorder=8)
# B: corner ruins at the four open wall corners (the diagonals = the quarter borders)
for sx in (-1, 1):
    for sy in (-1, 1):
        ax.add_patch(RegularPolygon((sx * (ROW + 5), sy * (ROW + 5)), 6, radius=5, fc="#9a9086", ec="#e8e2d6", lw=1.2, zorder=8))
        ax.text(sx * (ROW + 5), sy * (ROW + 5), "B", ha="center", va="center", fontsize=10, weight="bold", color="#1c1b1a", zorder=9)
        ax.plot([0, sx * MAP], [0, sy * MAP], color="#8a8378", lw=0.6, ls=":", zorder=2)
# the phase 1 open face (south): lit; others sealed
ax.text(0, -E - 6, "open face (phase 1)", ha="center", fontsize=8, color="#ffd34a", zorder=8)
ax.text(MAP - 3, -MAP + 3, "Cold Smoke (raids)", ha="right", fontsize=8, color="#b8d0d8", zorder=8)

ax.set_xlim(-MAP - 6, MAP + 6); ax.set_ylim(-MAP - 6, MAP + 6); ax.set_aspect("equal")
ax.tick_params(colors="#8a8378", labelsize=7)
for s in ax.spines.values(): s.set_color("#55514b")
fig.text(0.02, 0.975, "Landmarks plan v0: what tells you where you are", color="#ece8e0", fontsize=16, weight="bold")
fig.text(0.02, 0.95, "A = port masts (2 per port; colour + top shape per face, lit when that face opens)   "
                     "B = corner ruins at the open wall corners   C = engine plume (home beacon)", color="#cfc8bc", fontsize=9)
fig.text(0.02, 0.93, "Orange = ore rings 0/1/2   pale bars = the Gasket (row 73, port 25 m)   dotted = diagonals (quarter borders)   "
                     "map +-120 m", color="#8a8378", fontsize=8.5)
p = os.path.join(OUT, "Level Designer - Landmarks plan v0.png")
fig.savefig(p, facecolor=fig.get_facecolor()); print("WROTE", p)
