# LD - Playtest A yard check v01 (Level Designer, 2026-12-06). matplotlib only.
# Numbers read from main (Layout.cs, Tutorial.cs, Fight.cs, Fronts.cs, Data/trays.csv, Data/knobs.csv):
#   engine half 23.5 (R 23 at engine_scale 1.5), tray row T = 24 -> tray tiles z -24/-25 (depth 2)
#   trays.csv Z2: inL split x -14..-11, shelf out x -4..4, inR split x 11..14 (fuel half +-11..12, ore +-13..14)
#   spilled pile (Tutorial.Begin): (2.5, -Half-2.5) = 12 coal + 6 iron
#   ring 0 (L2): 14.5-16.5 m off the 23.5 square, bearing +-30 of south, 2x2 veins, heat <= 49 m from centre,
#     starter coal steered so StarterRun <= start_belts 14 (Manhattan vein -> south tray tile, minus 1)
#   ring 1: 32-38 m off the square, +-80 deg; heat_base_m 50 (radial from centre)
#   Gasket line 73.5, S port +-12.5; front at EdgeFar = max(23.5+66+6, 73.5+35) = 108.5 m; front width 30 + 32/10
#   raid 1 front bearing = S +-30 (only S open); off-line group +-30..60 but kept in the S sector
#   lever (deck D-in) ~(0, -22.75) at 3.9 m; stair feet +-7.5 at the face; walk 4.5 m/s, sprint 6.75 m/s
import os, math
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, Wedge, Polygon

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "explore", "level", "LD - Playtest A yard check v01.png")
H, T, REF = 23.5, 24, 23.5
WALK, SPRINT = 4.5, 6.75
STAIR_S = 4.0          # down the 20 risers
FRONT_R, PORT, GASKET, WARM = 108.5, 12.5, 73.5, 50.0


def refdist(x0, z0, x1, z1):  # tile rect [x0..x1] x [z0..z1] (inclusive tiles) -> m off the reference square (Layout.RefDist)
    ax = 0 if (x0 - .5 <= 0 <= x1 + .5) else min(abs(x0 - .5), abs(x1 + .5))
    az = 0 if (z0 - .5 <= 0 <= z1 + .5) else min(abs(z0 - .5), abs(z1 + .5))
    return math.hypot(max(ax - REF, 0), max(az - REF, 0))


trays = [(x, z) for x in list(range(-14, -10)) + list(range(11, 15)) for z in (-24, -25)]


def starter_run(vx, vz, size=2):
    best = 99
    for tx, tz in trays:
        dx = max(0, vx - tx, tx - (vx + size - 1)); dz = max(0, vz - tz, tz - (vz + size - 1))
        best = min(best, dx + dz - 1)
    return best


def bearing(x, z): return math.degrees(math.atan2(x, -z))


ring0, coal_ok = [], []
for vx in range(-40, 40):
    for vz in range(-60, -20):
        d = refdist(vx, vz, vx + 1, vz + 1)
        cx, cz = vx + .5, vz + .5
        far = max(math.hypot(a, b) for a in (vx - .5, vx + 1.5) for b in (vz - .5, vz + 1.5))
        if 14.5 <= d <= 16.5 + 2 and abs(bearing(cx, cz)) <= 32 and far <= 49:
            ring0.append((vx, vz))
            if starter_run(vx, vz) <= 14: coal_ok.append((vx, vz))

# ---- distances (ground, straight; the S yard is open)
F = (0.0, -H)                     # S face centre at the ground
STAIR = (7.5, -H)                 # nearest stair foot (right flight)
things = [
    ("Spilled pile (12 coal + 6 iron), step 1", (2.5, -26.0)),
    ("Fuel tray, inR fuel half (x 11..12)", (11.5, -24.5)),
    ("Ore tray, inR ore half (x 13..14)", (13.5, -24.5)),
    ("Bar shelf centre (x -4..4), step 5", (0.0, -24.5)),
    ("Starter coal, nearest legal spot", None),
    ("Starter coal, farthest legal spot", None),
    ("Ring-0 iron, far edge of the band", None),
    ("Ring-1 iron, nearest (frozen at stage 0)", (0.0, -(REF + 32 + 1.5))),
    ("Warm ring edge (R 50), due south", (0.0, -WARM)),
    ("Gasket S port (row 73)", (0.0, -GASKET)),
    ("Raid front (EdgeFar), due south", (0.0, -FRONT_R)),
]
cd = sorted(((math.hypot(vx + .5 - F[0], vz + .5 - F[1]), (vx + .5, vz + .5)) for vx, vz in coal_ok))
things[4] = (things[4][0], cd[0][1]); things[5] = (things[5][0], cd[-1][1])
r0far = max(((math.hypot(vx + .5, vz + .5), (vx + .5, vz + .5)) for vx, vz in ring0), key=lambda t: math.hypot(t[1][0] - F[0], t[1][1] - F[1]))
things[6] = (things[6][0], r0far[1])

rows = []
for name, p in things:
    d = math.hypot(p[0] - F[0], p[1] - F[1])
    dl = 2.75 + math.hypot(p[0] - STAIR[0], p[1] - STAIR[1])          # from the lever: deck walk + stairs + ground
    rows.append((name, p, d, d / WALK, d / SPRINT, dl / SPRINT + STAIR_S, math.hypot(*p)))
for r in rows: print("%-45s (%6.1f,%6.1f)  face %5.1f m  walk %5.1f s  sprint %5.1f s  lever->sprint %5.1f s  centre %5.1f" % (r[0], r[1][0], r[1][1], r[2], r[3], r[4], r[5], r[6]))
print("starter coal legal tiles", len(coal_ok), "x range", min(v[0] for v in coal_ok), max(v[0] + 1 for v in coal_ok))

# ---- the sheet
fig = plt.figure(figsize=(17, 11), dpi=100)
ax = fig.add_axes([0.01, 0.02, 0.55, 0.92])
ax.set_aspect("equal"); ax.set_xlim(-80, 80); ax.set_ylim(-120, 28); ax.set_xticks([]); ax.set_yticks([])
ax.set_facecolor("#efece6")
ax.add_patch(Circle((0, 0), WARM, fc="#f6c98a", ec="#c07020", lw=1.5, alpha=.45, zorder=1))
ax.text(36, 36 * -1 - 4, "warm ring R 50\n(stage 0, coal)", color="#a05000", fontsize=9, zorder=8)
# Gasket
for s in (-1, 1):
    ax.plot([s * PORT, s * 69.5], [-GASKET, -GASKET], color="#555", lw=4, zorder=3)
ax.plot([-69.5, -73.5, -73.5], [-GASKET, -GASKET, -40], color="#555", lw=4, zorder=3); ax.plot([69.5, 73.5, 73.5], [-GASKET, -GASKET, -40], color="#555", lw=4, zorder=3)
ax.text(-PORT - 1, -GASKET + 2, "Gasket, S port 25 m", fontsize=8.5, ha="right", zorder=8)
# engine
ax.add_patch(Rectangle((-H, -H), 2 * H, 2 * H, fc="#8f897f", ec="#333", lw=1, zorder=4)); ax.text(0, 0, "ENGINE\n47 x 47 m", ha="center", va="center", fontsize=11, color="white", zorder=5)
ax.add_patch(Rectangle((-2.5, -H), 5, 2, fc="#c8b070", ec="#333", lw=.6, zorder=6)); ax.text(0, -18, "lever (deck 3.9 m)", ha="center", fontsize=8, color="white", zorder=6)
for s in (-1, 1): ax.add_patch(Rectangle((s * 7.5 - 1.5 if s > 0 else -7.5 - 1.5, -H), 3, 1.2, fc="#bbb", ec="#333", lw=.5, zorder=6))
# trays + shelf
for x0, x1, c in ((-14.5, -12.5, "#7a9ccc"), (-12.5, -10.5, "#e08040"), (10.5, 12.5, "#e08040"), (12.5, 14.5, "#7a9ccc"), (-4.5, 4.5, "#d8c060")):
    ax.add_patch(Rectangle((x0, -25.5), x1 - x0, 2, fc=c, ec="#333", lw=.6, zorder=6))
ax.add_patch(Circle((2.5, -26), 1.2, fc="#222", ec="#e08040", lw=1.2, zorder=7))
# ring 0 band + starter coal legal tiles
for vx, vz in ring0: ax.add_patch(Rectangle((vx - .5, vz - .5), 2, 2, fc="#9aa", ec="none", alpha=.25, zorder=2))
for vx, vz in coal_ok: ax.add_patch(Rectangle((vx - .5, vz - .5), 2, 2, fc="#222", ec="none", alpha=.55, zorder=3))
# ring 1 band (south part)
ax.add_patch(Wedge((0, 0), REF + 38 + 4, -90 - 80, -90 + 80, width=8, fc="#7a9ccc", alpha=.18, zorder=1))
ax.text(-44, -60, "ring 1 (32-38 m off the square)\nouter iron/copper: OUTSIDE R 50", fontsize=8.5, color="#335", zorder=8)
# raid 1 fronts
fw = 30 + 32 / 10
for b in (-30, 0, 30):
    ax.plot([FRONT_R * math.sin(math.radians(b))], [-FRONT_R * math.cos(math.radians(b))], "o", color="#c03030", ms=4, zorder=8)
ax.add_patch(Wedge((0, 0), FRONT_R + 3, -90 - 45, -90 + 45, width=6, fc="#c03030", alpha=.18, zorder=2))
ax.add_patch(Wedge((0, 0), FRONT_R + 3, -90 - 30 - 10, -90 + 30 + 10, width=6, fc="#c03030", alpha=.25, zorder=2))
ax.text(0, -116, "raid 1 front: 108.5 m out, bearing S +-30 (width ~33 m); the off-line group anywhere in the S quarter (+-45)", ha="center", fontsize=9, color="#a02020", zorder=8)
for gx in (-1, 1):
    a = math.radians(gx * 20)
    sx, sz = FRONT_R * math.sin(a), -FRONT_R * math.cos(a)
    ax.annotate("", (gx * 4, -GASKET + 1), (sx, sz + 3), arrowprops=dict(arrowstyle="->", color="#c03030", lw=1.6, ls="--"), zorder=8)
    ax.annotate("", (2.5 + gx * 2, -27.5), (gx * 4, -GASKET - 1), arrowprops=dict(arrowstyle="->", color="#c03030", lw=1.6), zorder=8)
ax.text(14, -95, "group 1 / group 2 (20-40 s apart)\nthrough the port to the pile + trays:\n~85 m, Siphons 6.5 m/s = ~13 s", fontsize=8.5, color="#a02020", zorder=8)
# distance rings from the face
for r in (10, 20, 30):
    ax.add_patch(Wedge(F, r, 180, 360, width=.15, fc="#444", alpha=.5, zorder=2))
    ax.text(-r * .72 - .5, -H - r * .72 - 1, "%d m" % r, fontsize=7, ha="right", color="#444", zorder=8)
# labels with numbers
lab = {0: (6, -32), 1: (8, -17), 4: (24, -35), 5: (24, -45), 6: (-46, -40)}
for i, (name, p, d, w, s, l, c) in enumerate(rows[:7]):
    ax.plot(*p, "x", color="#000", ms=7, mew=1.6, zorder=9)
    if i in lab:
        ax.annotate("%d" % (i + 1), p, lab[i], fontsize=10, weight="bold", arrowprops=dict(arrowstyle="-", lw=.7), zorder=9)
for i, (x, z) in ((2, (14.5, -21.5)), (3, (-1.5, -21.5))):
    ax.text(x, z, "%d" % (i + 1), fontsize=10, weight="bold", zorder=9)
ax.set_title("Playtest A yard, top view (north up, the open S face at the bottom of the engine); main 75ea7dbf", fontsize=11, loc="left")

# ---- table + findings
tx = fig.add_axes([0.57, 0.02, 0.42, 0.92]); tx.axis("off")
tx.text(0, 1.0, "LD - Playtest A yard check v01", fontsize=15, weight="bold", va="top")
tx.text(0, .965, "Metres from the S face centre at the ground. Walk 4.5 / sprint 6.75 m/s.\n'From lever' = deck 2.75 m + stairs ~4 s + sprint from the stair foot (x 7.5).", fontsize=9, va="top")
y = .90
tx.text(0, y, "#  thing", fontsize=9, weight="bold"); tx.text(.52, y, "m", fontsize=9, weight="bold"); tx.text(.6, y, "walk s", fontsize=9, weight="bold"); tx.text(.71, y, "sprint s", fontsize=9, weight="bold"); tx.text(.84, y, "from lever s", fontsize=9, weight="bold")
for i, (name, p, d, w, s, l, c) in enumerate(rows):
    y -= .032
    tx.text(0, y, "%d  %s" % (i + 1, name), fontsize=8.6); tx.text(.52, y, "%.0f" % d, fontsize=8.6); tx.text(.6, y, "%.1f" % w, fontsize=8.6)
    tx.text(.71, y, "%.1f" % s, fontsize=8.6); tx.text(.84, y, "%.1f" % l, fontsize=8.6)
FIND = [
    ("Too far / outside the ring", [
        "Gasket S port is 50 m from the face, 23.5 m OUTSIDE the stage-0 warm ring: the first wall can't close the port. It must sit at <= 49 m from the centre, in the open.",
        "Ring-1 iron (and every copper past ring 0) is outside R 50: builds there freeze. That is the 0:20 'ring too small' lesson, but a first-timer meets it with no warning sign on the ground."]),
    ("Hides behind something", [
        "The lever is 3.9 m up inside the face slot: from the yard you can't see it, and from the lever you lose the pile and the coal behind the deck lip. Raid 1's 13 s run-in is mostly out of sight.",
        "The spilled pile sits 2.5 m in front of the bar shelf: until step 1 clears it, it covers the shelf's front edge, the spot where step 5 sends you to pick up bars."]),
    ("Blocks a belt run / a lane", [
        "Starter coal only lands in two small pockets straight south of the trays (x +-9..16, 16-17 m off the face): its 14-belt run goes straight north into the tray, across the walk lane (row 5) and up the raid line.",
        "Raid 1 runs port -> pile/trays down the same 25 m lane: the drill, belt and pile all sit in it. Fine for the lesson; it also means the first Ground Shaft must NOT leave the S face centre (it would fence the lane)."]),
]
y -= .05
for head, items in FIND:
    tx.text(0, y, head, fontsize=10.5, weight="bold", color="#a03000", va="top"); y -= .03
    for it in items:
        import textwrap
        t = textwrap.fill("- " + it, 88); tx.text(0, y, t, fontsize=8.6, va="top"); y -= .021 * (t.count("\n") + 1) + .008
fig.savefig(OUT, facecolor="white"); print(OUT)
