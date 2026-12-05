# Gym sketches v01: labelled top-down plans (Fight Gym, B1, B2) + the eye shots in one card per map.
# Run: python tools/level/ld_gyms_plan.py   (after tools/blender/make_ld_gyms_v01.py)
import os, sys, math
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, Polygon
from matplotlib.transforms import Affine2D
sys.path.insert(0, os.path.dirname(__file__))
import ld_gyms_layout as G

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Gyms", "renders")
OUT = os.path.join(ROOT, "ArtSource", "Environment", "Gyms")
INK, DIM = "#ece8e0", "#b8b0a4"


def draw_items(ax, items, grid=True):
    for it in items:
        if it["t"] == "box":
            cx, cy, _ = it["c"]; sx, sy, sz = it["s"]
            if it.get("tag") == "disc":
                ax.add_patch(Circle((cx, cy), sx / 2, fc=it["col"], ec="none", zorder=1)); continue
            if it["name"] == "Floor":
                ax.add_patch(Rectangle((cx - sx / 2, cy - sy / 2), sx, sy, fc=it["col"], ec="#d9d2c5", lw=1.2, zorder=0)); continue
            r = Rectangle((cx - sx / 2, cy - sy / 2), sx, sy, fc=it["col"], ec="#1c1b1a", lw=0.4, zorder=3 + min(sz, 5) / 10)
            r.set_transform(Affine2D().rotate_deg_around(cx, cy, it["rot"]) + ax.transData); ax.add_patch(r)
        elif it["t"] == "ring":
            cx, cy = it["c"]
            ax.add_patch(Circle((cx, cy), it["r"], fc="none", ec=it["col"], lw=1.0 if "Turret" not in it["name"] else 0.9,
                                ls="-" if "Turret" not in it["name"] else "--", zorder=2))
        elif it["t"] == "grid" and grid:
            x0, y0, x1, y1 = it["b"]
            for k in range(int(x0), int(x1) + 1, 8):
                ax.plot([k, k], [y0, y1], color=G.COL["grid8"], lw=0.5, zorder=0.5)
            for k in range(int(y0), int(y1) + 1, 8):
                ax.plot([x0, x1], [k, k], color=G.COL["grid8"], lw=0.5, zorder=0.5)
        elif it["t"] == "pt" and it["name"].startswith("SP_"):
            x, y, _ = it["c"]; ax.plot(x, y, marker="x", color="#ffffff", ms=5, mew=1.4, zorder=9)


def style(ax, b, title):
    x0, y0, x1, y1 = b; pad = 6
    ax.set_xlim(x0 - pad, x1 + pad); ax.set_ylim(y0 - pad, y1 + pad); ax.set_aspect("equal")
    ax.set_facecolor("#1c1b1a"); ax.tick_params(colors="#8a8378", labelsize=7)
    for s in ax.spines.values(): s.set_color("#55514b")
    ax.set_title(title, color=INK, fontsize=11, weight="bold", loc="left")


def lab(ax, x, y, t, col=INK, fs=7.5, ha="center"):
    bg = None if col == "#1c1b1a" else dict(fc="#1c1b1a", ec="none", alpha=0.75, pad=1.5)
    ax.text(x, y, t, color=col, fontsize=fs, ha=ha, va="center", zorder=10, weight="bold", bbox=bg)


def card(name, plan_fn, shots, title, sub, figsize):
    fig = plt.figure(figsize=figsize, dpi=110); fig.patch.set_facecolor("#1c1b1a")
    n = len(shots)
    ax = fig.add_axes([0.03, 0.05, 0.47, 0.85]); plan_fn(ax)
    for i, (f, cap) in enumerate(shots):
        h = 0.85 / n
        a2 = fig.add_axes([0.53, 0.05 + (n - 1 - i) * h + 0.03, 0.45, h - 0.045])
        a2.imshow(plt.imread(os.path.join(RD, "LD_Gyms_v01_%s.png" % f))); a2.axis("off")
        a2.set_title(cap, color=INK, fontsize=9.5, loc="left", weight="bold")
    fig.text(0.03, 0.965, title, color=INK, fontsize=15, weight="bold")
    fig.text(0.03, 0.935, sub, color=DIM, fontsize=9)
    p = os.path.join(OUT, "LD - Gym sketch v01 %s.png" % name); fig.savefig(p, facecolor=fig.get_facecolor()); plt.close(fig)
    print("WROTE", p)


def fight_plan(ax):
    draw_items(ax, G.fight())
    style(ax, G.F_BOUNDS, "Fight Gym  140 x 300 m  (top-down, north up)")
    for kind, a in G.GATES:
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        lab(ax, 57 * ca, 57 * sa, kind, G.KIND_COL[kind][0], 7)
    for r in G.RINGS:
        lab(ax, r * math.cos(math.radians(-60)) + 1, r * math.sin(math.radians(-60)), "%d" % r, DIM, 6.5)
    lab(ax, 0, -30, "F1 dummies 5/12/25 m", DIM, 6.5)
    lab(ax, 0, 4, "player pad", "#1c1b1a", 6)
    lab(ax, 0, 58, "wall 40 m, 2.2 h, 4 m gap; step 1 m", INK, 6.5)
    lab(ax, 0, 40, "turret pads x2 (range 18)", G.COL["turret"], 6.5)
    lab(ax, 0, G.CALLER_SPOT[1] + 4, "Caller plant", G.KIND_COL["Caller"][0], 6.5)
    lab(ax, 0, G.RANGED_SPOT[1] + 4, "ranged stand (35 m)", G.KIND_COL["Ranged"][0], 6.5)
    lab(ax, 0, 140, "SWARM LANE\n40 x 180 m\nposts every 25 m\nberms 2.5 m", INK, 8)
    lab(ax, 0, 213, "300 Swarmlings\n36 x 26 box", "#1c1b1a", 7)
    lab(ax, 0, 236, "smoke front (end)", DIM, 6.5)
    lab(ax, -45, -52, "x = spawn / marker point", "#ffffff", 6.5, "left")


def b1_plan(ax):
    draw_items(ax, G.b1())
    style(ax, G.B1_BOUNDS, "B1 Placement yard  64 x 64 m (1 zone)")
    lab(ax, 0, -1.8, "start", "#1c1b1a", 6.5)
    lab(ax, 19, 43, "ore 10x10", INK, 7)
    lab(ax, 0.5, 11.5, "2x2 ghost", G.COL["ghost"], 7)
    lab(ax, -6, 14.5, "8 belts + chest", INK, 7)
    lab(ax, 0, 56, "1 m grid, bold every 8 m; kerb 0.3 m", DIM, 7)


def b2_plan(ax):
    draw_items(ax, G.b2())
    style(ax, G.B2_BOUNDS, "B2 Layout field  128 x 128 m (2 x 2 zones)")
    for i, (c, x, y) in enumerate(G.ORES):
        lab(ax, x, y, "ore %d\n12x12" % (i + 1), INK, 7)
    lab(ax, 0, -4.5, "start (centre)", INK, 7)
    lab(ax, 0, 60, "1 m grid, bold every 8 m; ores 40 m out on the diagonals", DIM, 7)


card("Fight Gym", fight_plan, [("fight_lane_from_step", "On the firing step, looking down the swarm lane (300 at 150 m)"),
                               ("fight_pen_gates_west", "Raider pen: Knocker / Glowplug / Siphon gates (body stand-ins)"),
                               ("fight_pen_from_north", "Pen from the wall side: cover, rings, pad")],
     "Fight Gym v01 (LD grey box, PROPOSED sizes)", "F1 range + F2 pen (6 gates, one per raider kind) + F3 swarm lane + F4 wall/turret stretch, "
     "all on one floor. Third-person eye: 4.5 m behind, 2.4 m up, 28 mm.", (16, 13))
card("Build Gym B1", b1_plan, [("b1_yard_eye", "Third person at the start pad, looking north")],
     "Build Gym B1 placement yard v01 (PROPOSED)", "Flat thawed ground, full inventory. Third-person placing.", (16, 8))
card("Build Gym B2", b2_plan, [("b2_field_eye", "Third person at the centre, looking at ore 2"), ("b2_field_iso", "Iso (35 deg, 45 deg yaw), the build view")],
     "Build Gym B2 layout field v01 (PROPOSED)", "Big empty field for iso belt-dragging; 4 ore patches to connect.", (16, 9.5))
