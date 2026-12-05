# Level Designer 2026-12-06: (1) World map v03, the map that IS one Engine (seen from above), and (2) the final-push
# arena at Home with run distances from the lever. PROPOSED. Run: python tools/level/ld_world_v03_push_arena.py
# Sources: GM Storyline v07 (s0, s1, the ending), GM Enemy bible v01 s7, Systems Final push v02, Studio - Locked.
import os, math, random, itertools
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Circle, Rectangle, Polygon, Ellipse, Wedge, FancyArrowPatch

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "explore", "level"); os.makedirs(OUT, exist_ok=True)
BG, INK, DIM, GOLD = "#1c1b1a", "#ece8e0", "#aaa49a", "#e8c020"
P = lambda r, az: (r * math.sin(math.radians(az)), r * math.cos(math.radians(az)))   # az: 0 = N, 90 = E (compass)
rnd = random.Random(7)

# ======================================================================= 1. WORLD MAP v03 (metres, Home = 0,0, +y = N)
R_HOME, R_RIM, R_RING, R_END = 150, 900, 650, 2250
ARMS = (("N", 0, "INTAKE: the Great Grille", "#7fb0d8"), ("E", 90, "COMPRESSION: the Crushed Gate", "#c89060"),
        ("S", 180, "POWER: the Drive Shaft", "#d0b050"), ("W", 270, "EXHAUST: the Stack Field", "#9a8a80"))
BOWL_STACKS = [P(480, a) for a in (67.5, 157.5, 247.5, 337.5)]           # off the spokes, one per quadrant
FIRST_STACK = BOWL_STACKS[0]
RIM_STACK = P(R_RIM, 225)
ARM_STACKS = []                                                         # each arm = a staggered bank of 4 cylinders
for _, az, _, _ in ARMS:
    for i, r in enumerate((1150, 1400, 1650, 1900)):
        off = (70 if i % 2 else -70) + rnd.uniform(-25, 25)
        x, y = P(r + rnd.uniform(-40, 40), az); ox, oy = P(off, az + 90); ARM_STACKS.append((x + ox, y + oy))
STACK_FIELD = [P(rnd.uniform(2000, 2450), 270 + rnd.uniform(-9, 9)) for _ in range(14)]
LAKE = (P(622, 45), 120)
GRAPHITE = P(354, 135)
WAKES = [P(r, a) for r, a in ((420, 70), (520, 150), (450, 250), (560, 330), (760, 20), (700, 115), (780, 205), (720, 290),
                               (1250, 60), (1300, 150), (1200, 230), (1350, 320))]
SUMPS = [P(r, a) for r, a in ((1150, 40), (1500, 130), (1250, 215), (1700, 320), (1800, 50), (1600, 230))] + \
        [P(2150, 262), P(2300, 280), P(2050, 285)]
BURST_PITS = [P(1650, 140), P(1700, 200), P(1600, 300)]
NICKEL = [P(1300, 22), P(1250, 112), P(1400, 200), P(1300, 292)]


def world_card():
    fig, ax = plt.subplots(figsize=(15, 15), facecolor=BG)
    ax.set_facecolor("#4a4844"); ax.set_aspect("equal"); L = 2650; ax.set_xlim(-L, L); ax.set_ylim(-L, L)
    ax.tick_params(colors=DIM, labelsize=8)
    for s in ax.spines.values(): s.set_color("#444")
    # the Deep under everything (the sump), dashed
    ax.add_patch(Ellipse((0, -250), 3300, 2500, fc="#3060a0", ec="#6090d0", alpha=0.08, lw=1.4, ls="--", zorder=1))
    ax.text(-1550, -1450, "THE DEEP (below): the sump.\nWays down: the silent door (lake)\n+ the burst pits", color="#8fb0e0", fontsize=9, zorder=2)
    # arm valleys (natural glacial troughs) from the rim to the ends
    for nm, az, lab, col in ARMS:
        a0 = P(R_RIM - 60, az); a1 = P(R_END + 150, az); w0 = P(260, az + 90); w1 = P(330, az + 90)
        poly = [(a0[0] - w0[0], a0[1] - w0[1]), (a0[0] + w0[0], a0[1] + w0[1]), (a1[0] + w1[0], a1[1] + w1[1]), (a1[0] - w1[0], a1[1] - w1[1])]
        ax.add_patch(Polygon(poly, fc=col, alpha=0.13, ec=col, lw=0.8, zorder=2))
    # the bowl (crater) and its rim with gaps: arms + the Overflow gap
    ax.add_patch(Circle((0, 0), R_RIM, fc="#5a5650", ec="none", zorder=2))
    for a in range(0, 360, 3):
        if any(abs(((a - g + 180) % 360) - 180) < w for g, w in ((0, 14), (90, 14), (180, 14), (270, 14), (135, 6))): continue
        x0, y0 = P(R_RIM + rnd.uniform(-20, 20), a); x1, y1 = P(R_RIM + rnd.uniform(-20, 20), a + 3)
        ax.plot([x0, x1], [y0, y1], color="#c8bfb0", lw=4, solid_capstyle="round", zorder=4)
    ax.text(*P(R_RIM + 80, 128), "Overflow gap", color=INK, fontsize=8.5, zorder=6)
    # spokes = the Ancients' causeways (8, dead straight to the engine)
    for a in range(0, 360, 45):
        r1 = R_END if a % 90 == 0 else R_RIM
        x, y = P(r1, a); ax.plot([0, x], [0, y], color="#d8d0c0", lw=1.6, ls=(0, (6, 3)), alpha=0.85, zorder=3)
    dx, dy = P(1500, 45); ax.plot([0, dx], [0, dy], color="#88b8e8", lw=2.2, ls=(0, (2, 2)), zorder=3)
    ax.text(*P(1000, 38), "the drowned causeway", color="#a8c8f0", fontsize=8.5, rotation=-45, zorder=6)
    # the Line: a ring line (the flywheel rim) + rails out along the arms, stations at the Stacks
    ax.add_patch(Circle((0, 0), R_RING, fc="none", ec="#e06040", lw=2.4, zorder=5))
    for _, az, _, _ in ARMS:
        x0, y0 = P(R_RING, az); x1, y1 = P(R_END - 120, az); ax.plot([x0, x1], [y0, y1], color="#e06040", lw=2.4, zorder=5)
    for s in ARM_STACKS[::2] + BOWL_STACKS: ax.plot(*s, marker="s", ms=6, mfc="none", mec="#ffffff", mew=1.2, zorder=7)
    # the frozen lake + the split stack (the silent door)
    ax.add_patch(Circle(LAKE[0], LAKE[1], fc="#9cc4e0", ec="#d8ecf8", alpha=0.6, lw=1.2, zorder=4))
    ax.plot(*LAKE[0], marker="o", ms=11, mfc="#3c3a36", mec=INK, zorder=8)
    ax.text(LAKE[0][0] + 60, LAKE[0][1] + 140, "frozen lake + split stack\n(the silent door)", color="#d8ecf8", fontsize=8.5, zorder=8)
    # Stacks (cylinders): bowl stacks, rim stack, arm banks, the Stack Field
    for s in BOWL_STACKS + ARM_STACKS + [RIM_STACK]: ax.plot(*s, marker="o", ms=10, mfc="#2e2c29", mec="#f0e8d8", mew=1.6, zorder=8)
    for s in STACK_FIELD: ax.plot(*s, marker="o", ms=7, mfc="#2e2c29", mec="#b8a898", mew=1.2, zorder=8)
    ax.text(FIRST_STACK[0] + 50, FIRST_STACK[1] - 90, "first Stack (S2.6)", color=GOLD, fontsize=9, weight="bold", zorder=9)
    ax.add_patch(Circle(FIRST_STACK, 900, fc="none", ec=GOLD, lw=1.0, ls=(0, (4, 4)), alpha=0.8, zorder=6))
    ax.text(*P(980, 75), "fog lifts 900 m\nfrom its top", color=GOLD, fontsize=8, zorder=9)
    ax.text(RIM_STACK[0] - 360, RIM_STACK[1] - 90, "rim Stack (lift)", color=INK, fontsize=8.5, zorder=9)
    # Home
    ax.add_patch(Circle((0, 0), R_HOME, fc="#ff9a40", alpha=0.35, ec="#ffb070", lw=1.5, zorder=9))
    ax.add_patch(Rectangle((-73.5, -73.5), 147, 147, fc="none", ec=INK, lw=1, zorder=10))
    ax.text(0, 190, "HOME (hub)\nthe Grand Engine = the starter", color="#ffd0a0", ha="center", fontsize=10, weight="bold", zorder=10)
    # Graphite, Wakes, Sumps, burst pits, nickel
    ax.add_patch(Ellipse(GRAPHITE, 130, 60, angle=45, fc="#111", ec="#c0c0c0", lw=1.2, zorder=8))
    ax.text(GRAPHITE[0] + 70, GRAPHITE[1] - 60, "Graphite seam ~350 m\n(Ancient pits, black scree)", color="#e0e0e0", fontsize=8.5, zorder=9)
    for w in WAKES: ax.plot(*w, marker="*", ms=13, color="#ff7a2a", mec="#1a1a1a", zorder=8)
    for s in SUMPS: ax.plot(*s, marker="D", ms=9, color="#b04030", mec="#1a1a1a", zorder=8)
    for b in BURST_PITS: ax.add_patch(Circle(b, 70, fc="#141414", ec="#6090d0", lw=1.4, zorder=7))
    for n in NICKEL: ax.add_patch(Ellipse(n, 160, 80, angle=rnd.uniform(0, 180), fc="#8aa0a0", alpha=0.6, ec="none", zorder=6))
    # named lands
    lands = [((1150, 1250), "SPALL FIELDS\n(the Tender grazes)"), ((1050, -1150), "FLYWHEEL HILLS\ngear-towns"),
             ((-1250, 1050), "RADIATOR FIN\nMARSHES"), ((-1200, -1200), "RADIATOR FIN\nMARSHES"),
             ((1850, -1850), "dead engines,\nfrozen solid"), ((-1900, 1650), "dead engines,\nfrozen solid")]
    for (x, y), t in lands: ax.text(x, y, t, color="#d8d0c0", ha="center", fontsize=9, style="italic", zorder=6)
    for nm, az, lab, col in ARMS:
        x, y = P(R_END + 230, az)
        if az in (0, 180): x, y = 720, (2250 if az == 0 else -2250)
        ax.text(x, y, lab, color=col, ha="center", va="center", fontsize=11, weight="bold", zorder=9,
                                         rotation=0, bbox=dict(fc="#000", ec="none", alpha=0.5, pad=2))
    gx, gy = P(R_END, 0); ax.add_patch(Rectangle((gx - 330, gy - 30), 660, 60, fc="#bcd4e8", ec="none", zorder=7))      # the Grille
    ax.add_patch(Circle(P(R_END, 180), 70, fc="#d0b050", ec="#fff0c0", lw=1.5, zorder=7))                            # the Drive Shaft
    ex, ey = P(R_END, 90); ax.add_patch(Polygon([(ex - 120, ey - 260), (ex + 40, ey - 30), (ex + 40, ey + 30), (ex - 120, ey + 260),
                                                 (ex - 60, ey + 40), (ex - 60, ey - 40)], fc="#c89060", alpha=0.7, ec="none", zorder=7))
    # the Firewall across the N arm, warding stones facing out (N)
    ax.plot([-470, 470], [1500, 1530], color="#ff5030", lw=5, zorder=7)
    for x in range(-420, 421, 105): ax.annotate("", xy=(x, 1600), xytext=(x, 1530), arrowprops=dict(arrowstyle="->", color="#ff9070", lw=1), zorder=7)
    ax.text(-1300, 1580, "the FIREWALL (scree below,\nwarding stones face out)", color="#ff9070", fontsize=8.5, zorder=9)
    # the Witness / Governor beyond the Grille
    ax.add_patch(Polygon([(-260, 2500), (0, 2650), (260, 2500)], fc="#111", ec="#888", lw=1, zorder=9))
    ax.text(330, 2560, "the Witness (the Governor):\na mountain shape in the Smoke", color="#bbb", fontsize=8.5, zorder=9)
    # the Tender: its grazing loop + the drowned causeway under the lake; ending walk into the Grille
    t = [P(1200 + 250 * math.sin(i / 8), 45 + 25 * math.cos(i / 6)) for i in range(0, 60)]
    ax.plot([p[0] for p in t], [p[1] for p in t], color="#e8e0a0", lw=1.6, ls=(0, (1, 2)), zorder=6)
    ax.annotate("", xy=LAKE[0], xytext=P(1050, 45), arrowprops=dict(arrowstyle="->", color="#e8e0a0", lw=1.6, ls="--"), zorder=6)
    ax.annotate("", xy=P(R_END - 60, 0), xytext=P(1250, 20), arrowprops=dict(arrowstyle="->", color="#e8e0a0", lw=1.2, ls=":",
                connectionstyle="arc3,rad=0.25"), zorder=6)
    ax.text(1250, 1720, "the Tender's walk (every ~40 min\nover the drowned causeway; at the\nend it walks into the Grille)", color="#e8e0a0", fontsize=8.5, zorder=9)
    # rings
    for r, lab in ((R_RING, "the Line: ring at 650 m"), (1600, "")):
        if lab: ax.text(*P(r + 20, 205), lab, color="#ff8a6a", fontsize=8.5, zorder=9)
    ax.add_patch(Circle((0, 0), 1600, fc="none", ec="#888", lw=0.8, ls=":", zorder=3))
    ax.text(*P(1610, 250), "Side 3 / Side 4 (1.6 km)", color=DIM, fontsize=8)
    ax.text(*P(R_RIM - 40, 300), "the RIM (crater wall), 900 m", color=INK, fontsize=8.5, zorder=9)
    # legend
    lg = [("o", "#2e2c29", "Stack (a cylinder): bowl x4, rim x1, arm banks x4 each, the Stack Field"),
          ("*", "#ff7a2a", "Wake (god heat leaking through the ice)"), ("D", "#b04030", "Sump (burst fragment the Siphons feed)"),
          ("s", "none", "Line station (at a Stack)")]
    for i, (m, c, t) in enumerate(lg):
        y = -2380 - i * 85; ax.plot(-2550, y, marker=m, ms=10, mfc=c, mec="#f0e8d8", color=c, zorder=9)
        ax.text(-2480, y, t, color=INK, fontsize=9, va="center", zorder=9)
    ax.plot([-2550, -2250], [2450, 2450], color="#d8d0c0", lw=1.6, ls=(0, (6, 3))); ax.text(-2200, 2450, "causeway (a flywheel spoke)", color=INK, fontsize=9, va="center")
    ax.plot([-2550, -2250], [2360, 2360], color="#e06040", lw=2.4); ax.text(-2200, 2360, "the Line (rail)", color=INK, fontsize=9, va="center")
    ax.add_patch(Circle((-2400, 2270), 40, fc="#141414", ec="#6090d0")); ax.text(-2200, 2270, "burst pit (down to the Deep)   grey-green = Nickel", color=INK, fontsize=9, va="center")
    ax.plot([2300, 2300], [-2550, -2300], color=INK, lw=2); ax.text(2300, -2270, "N", color=INK, ha="center", fontsize=12, weight="bold")
    ax.plot([1300, 2300], [-2600, -2600], color=INK, lw=3); ax.text(1800, -2570, "1 km", color=INK, ha="center", fontsize=9)
    ax.set_title("World map v03: the map IS one Engine (top-down, ~5 x 5 km, Home = the hub). PROPOSED", color=INK, fontsize=15, weight="bold", loc="left")
    fig.text(0.01, 0.955, "Hub = Home + the bowl (the flywheel: 8 causeway spokes, the Line as its rim).  Four arms = four strokes, each a bank of Stack cylinders.  "
                          "The Deep = the sump below.", color=GOLD, fontsize=10.5, weight="bold")
    fig.tight_layout(rect=(0, 0, 1, 0.95))
    out = os.path.join(OUT, "LD - World map v03 (the map is one Engine).png"); fig.savefig(out, dpi=110, facecolor=BG); print("WROTE", out)


# ======================================================================= 2. FINAL-PUSH ARENA (engine-local m, S = the first face)
E, WALL, PORT = 23.5, 73.5, 12.5                      # engine half size, Gasket wall line, port half width
V_GROUND, V_ROOF, T_DOWN, T_UP, T_REV = 6.0, 6.0, 3.0, 4.0, 3.0   # sprint 6.75 -> 6.0 m/s with turns; stairs; one rev
BLOCK = 26.0                                          # engine + its trays/stairs: go round this square


def seg_hits_square(a, b, h=BLOCK):
    for i in range(41):
        t = i / 40; x = a[0] + (b[0] - a[0]) * t; y = a[1] + (b[1] - a[1]) * t
        if abs(x) < h - 0.01 and abs(y) < h - 0.01: return True
    return False


def ground_path(a, b):
    corners = [(sx * (BLOCK + 1), sy * (BLOCK + 1)) for sx in (-1, 1) for sy in (-1, 1)]
    best = None
    cands = [[a, b]] + [[a, c, b] for c in corners] + [[a, c1, c2, b] for c1, c2 in itertools.permutations(corners, 2)]
    for pth in cands:
        if any(seg_hits_square(pth[i], pth[i + 1]) for i in range(len(pth) - 1)): continue
        d = sum(math.dist(pth[i], pth[i + 1]) for i in range(len(pth) - 1))
        if best is None or d < best[0]: best = (d, pth)
    return best


# the lever options. A (pick): a central Turnover pulpit on the engine top, roof catwalks to all 4 face stairs.
# B: today's lever on the S face Pulpit (3.9 m), one pair of stairs down.
FOOT = {"S": (0, -E - 2.5), "N": (0, E + 2.5), "E": (E + 2.5, 0), "W": (-E - 2.5, 0)}
ROOF_RUN = E - 2.0


def rot(p, face):
    x, y = p
    return {"S": (x, y), "N": (-x, -y), "E": (-y, x), "W": (y, -x)}[face]


PULLS = [  # (name, wave, point in S-face frame, face, fight s)
    ("Siphons on the feed belts", "1, 4", (12, -47), "S", 12),
    ("Whistle planted at the N wall", "2, 4, 7", (0, -WALL - 10), "N", 12),
    ("Whistle planted at the E wall", "2", (0, -WALL - 10), "E", 12),
    ("Knockers breach the W wall", "3, 5", (40, -WALL), "W", 18),
    ("Stokers lobbing at the S turrets", "3, 5", (19, -WALL - 14), "S", 10),
    ("Ladle (Titan) at the E face", "4:30", (10, -E - 6), "E", 30),
    ("2nd face down: crank it yourself", "any", (0, -E - 2.5), "N", 10),
    ("Kindlers at the lever", "6", None, None, 15)]


def trip(lever, target_face, pt):
    if pt is None: return 0, 0, T_REV
    tgt = rot(pt, target_face)
    if lever == "A":
        foot = FOOT[target_face]; d_g, _ = ground_path(foot, tgt)
        one = ROOF_RUN / V_ROOF + T_DOWN + d_g / V_GROUND; back = d_g / V_GROUND + T_UP + ROOF_RUN / V_ROOF
        return ROOF_RUN + d_g, one, back + T_REV
    foot = FOOT["S"]; d_g, _ = ground_path(foot, tgt)
    return d_g, T_DOWN + d_g / V_GROUND, d_g / V_GROUND + T_UP + T_REV


def arena_card():
    rows = []
    for name, wave, pt, face, fight in PULLS:
        da, oa, ba = trip("A", face, pt); db, ob, bb = trip("B", face, pt)
        rows.append((name, wave, da, oa + fight + ba, db, ob + fight + bb, fight))
    fig = plt.figure(figsize=(19, 11.5), facecolor=BG)
    ax = fig.add_axes((0.01, 0.05, 0.5, 0.86)); ax.set_facecolor("#5d5953"); ax.set_aspect("equal")
    ax.set_xlim(-95, 95); ax.set_ylim(-95, 95); ax.tick_params(colors=DIM, labelsize=8)
    for s in ax.spines.values(): s.set_color("#444")
    ax.grid(True, color="#6c675f", lw=0.4)
    # Gasket wall with 4 ports; gun slots for the Hands; turret pads
    for f in "SNEW":
        for x0, x1 in ((-WALL, -PORT), (PORT, WALL)):
            a, b = rot((x0, -WALL), f), rot((x1, -WALL - 1), f)
            ax.add_patch(Rectangle((min(a[0], b[0]), min(a[1], b[1])), abs(b[0] - a[0]), abs(b[1] - a[1]), fc="#b8b0a4", ec="none", zorder=4))
        for x in (-52.5, -28.5, -14, 14, 28.5, 52.5):
            p = rot((x, -WALL + 0.8), f); ax.plot(*p, marker="^" if f == "S" else ("v" if f == "N" else (">" if f == "W" else "<")),
                                                ms=7, color="#80c0ff", mec="#102030", zorder=6)
        for x in (-19, 19):
            c = rot((x, -68), f); ax.add_patch(Rectangle((c[0] - 1, c[1] - 1), 2, 2, fc="#8a8378", ec="#ffd34a", lw=1.3, zorder=6))
        # feed belts: from the port to the face trays (2 per face), the Siphons' target
        for s in (-1, 1):
            pts = [rot((s * 9, -WALL + 2), f), rot((s * 9, -48), f), rot((s * 17, -32), f), rot((s * 17, -E - 3), f)]
            ax.plot([p[0] for p in pts], [p[1] for p in pts], color="#e0a040", lw=3, alpha=0.9, zorder=5)
            tr = rot((s * 17, -E - 2), f); ax.add_patch(Rectangle((tr[0] - 2, tr[1] - 2), 4, 4, fc="#c08030", alpha=0.6, ec="none", zorder=5))
        st = rot((0, -E - 1.5), f); ax.add_patch(Rectangle((st[0] - 4, st[1] - 4), 8, 8, fc="none", ec="#d8d0c0", lw=1, ls="--", zorder=5))
    ax.add_patch(Rectangle((-E, -E), 2 * E, 2 * E, fc="#3a3733", ec="#999", lw=1.2, zorder=4))
    for f in "SNEW":                                       # roof catwalks to the centre (option A)
        a = rot((0, -E + 1.5), f); ax.plot([0, a[0]], [0, a[1]], color="#ffd070", lw=3, zorder=6)
        lab = rot((0, -E + 5.5), f); ax.text(*lab, {"S": "S face", "N": "N face", "E": "E face", "W": "W face"}[f], color=INK, fontsize=8, ha="center", va="center", zorder=7, rotation={"S": 0, "N": 0, "E": 90, "W": 90}[f])
    ax.plot(0, 0, marker="*", ms=22, color=GOLD, mec="#000", zorder=8)
    ax.text(2.5, 3, "LEVER (A)\nTurnover pulpit\non the engine top", color=GOLD, fontsize=8.5, weight="bold", zorder=8)
    ax.plot(0, -E + 1.6, marker="*", ms=13, color="#ff8060", mec="#000", zorder=8)
    ax.text(-22, -E + 4.5, "B: today's S Pulpit", color="#ff9a80", fontsize=8, zorder=8)
    # pulls
    cols = ["#e0a040", "#ff6060", "#ff6060", "#c080ff", "#ffa080", "#60e0a0", "#a0c0ff"]
    for (name, wave, pt, face, fight), c, r in zip(PULLS, cols, rows):
        if pt is None: continue
        q = rot(pt, face); ax.plot(*q, marker="o", ms=10, color=c, mec="#000", zorder=9)
        d, pth = ground_path(FOOT[face], q); ax.plot([p[0] for p in pth], [p[1] for p in pth], color=c, lw=1.2, ls="--", zorder=7)
        ax.text(q[0] + 2, q[1] + 2.5, "%s  %.0f s" % (name.split(" (")[0].split(":")[0], r[3]), color=c, fontsize=8, weight="bold", zorder=9,
                bbox=dict(fc="#000", ec="none", alpha=0.5, pad=1))
    ax.add_patch(Circle(rot((0, -110), "E"), 0.1))
    ax.annotate("", xy=rot((10, -E - 6), "E"), xytext=(92, -92), arrowprops=dict(arrowstyle="->", color="#60e0a0", lw=1.5))
    ax.text(62, -92, "Ladle from the SE burst pit", color="#60e0a0", fontsize=8)
    ax.set_title("Final-push arena at Home (engine-local m, top-down): option A, the lever on the engine top", color=INK, fontsize=12.5, weight="bold", loc="left")
    # table
    tx = fig.add_axes((0.53, 0.05, 0.46, 0.86)); tx.axis("off"); tx.set_xlim(0, 1); tx.set_ylim(0, 1)
    tx.text(0, 0.985, "Run distances and trip time, lever -> pull -> lever", color=INK, fontsize=13, weight="bold", va="top")
    tx.text(0, 0.95, "Trip = down (roof %.0f m + stairs %.0f s) + run out + fight + run back + up (%.0f s) + one rev (%.0f s).\nSprint 6.75 m/s, counted as %.1f m/s with turns. "
                     "Target %s." % (ROOF_RUN, T_DOWN, T_UP, T_REV, V_GROUND, "40-60 s (inside the 50/45/38 s bonus + the step drop)"), color=DIM, fontsize=9, va="top")
    hdr = ("Pull", "wave", "fight", "A: path", "A: trip", "B: path", "B: trip")
    xs = (0, 0.40, 0.49, 0.57, 0.68, 0.79, 0.90)
    for x, h in zip(xs, hdr): tx.text(x, 0.88, h, color=GOLD, fontsize=10, weight="bold")
    for i, (name, wave, da, ta, db, tb, fight) in enumerate(rows):
        y = 0.84 - i * 0.045
        ok = lambda t: "#90e090" if t <= 60 else ("#ffd060" if t <= 66 else "#ff7060")
        vals = (name, wave, "%d s" % fight, "%.0f m" % da, "%.0f s" % ta, "%.0f m" % db, "%.0f s" % tb)
        for j, (x, v) in enumerate(zip(xs, vals)):
            c = INK if j < 4 else (ok(ta) if j == 4 else (INK if j == 5 else ok(tb)))
            tx.text(x, y, v, color=c, fontsize=9.5)
    notes = [
        "A (pick): one Turnover pulpit on the engine top, four roof catwalks to the four face stairs. Every face is the same",
        "  distance away, so every pull fits 40-60 s. B (today's S Pulpit) is fine on the S side but the N wall is 144 m round the engine (70 s): over.",
        "The four faces: each has its stair slot (dashed), 2 intake trays and 2 feed belts from its port (orange).",
        "  The Siphons go for the belts between the port and the trays: -5% base per group of 4 (LIVE buses).",
        "The walls: the Gasket square (row 73), a 25 m port in each face. Hands' gun slots (blue) 6 per side = 24;",
        "  2 turret pads inside each port (yellow, from Turret pads v01). Whistles plant 10 m out of a port.",
        "Short trips (Siphons 37 s, crank 27 s) leave bonus in hand; long ones (Knockers, Titan) eat it. That is the choice.",
        "The Ladle (30 s fight) breaks the 60 s on purpose: it is the Titan moment.",
        "",
        "FIGHT GYM 'Push drill': the lever on a 3.9 m platform at the player pad + 4 stair foots 21 m out on the",
        "  diagonals; pull posts at the A path lengths along the pen rays and the north lane (all fit the 140 x 300 Gym):",
        "  feed 46 m, crank 22 m, Whistle 79 m, Knocker breach 84 m, Stokers 86 m. Spawns = the wave table.",
        "Assumed: the engine top is walkable (3.9 m deck level) over Open Bore v03b; Coder/Art to check. Speeds = Systems."]
    for i, n in enumerate(notes): tx.text(0, 0.45 - i * 0.033, n, color=INK if not n.startswith("  ") else DIM, fontsize=9.2, va="top")
    fig.text(0.01, 0.955, "Final push arena v01: lever, four faces, walls + gun slots, feed belts, and run distances. PROPOSED", color=INK, fontsize=15, weight="bold")
    out = os.path.join(OUT, "LD - Final push arena v01.png"); fig.savefig(out, dpi=100, facecolor=BG); print("WROTE", out)
    for r in rows: print("%-36s A %5.0f m %4.0f s | B %5.0f m %4.0f s" % (r[0], r[2], r[3], r[4], r[5]))


if __name__ == "__main__":
    world_card(); arena_card()


# ======================================================================= 3. map-screen spoiler check (Lead question 12-06)
def spoiler_card():
    from matplotlib.path import Path
    from matplotlib.patches import PathPatch

    def explored_patch(ax):
        # a typical Side 3-4 player: the bowl, plus 60 m either side of the Line + the walked arm corridors
        verts, codes = [], []
        def circ(cx, cy, r, n=60):
            for i in range(n + 1):
                a = 2 * math.pi * i / n; verts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
                codes.append(Path.MOVETO if i == 0 else Path.LINETO)
        circ(0, 0, R_RIM + 120)
        for _, az, _, _ in ARMS:
            for r in range(1000, 2300, 120): circ(*P(r, az), 330)
        for p in [LAKE[0], P(1250, 45), P(1300, 135)] + SUMPS[:4] + BURST_PITS: circ(*p, 260)
        return PathPatch(Path(verts, codes), transform=ax.transData, fc="none", ec="none")

    def draw(ax, clip):
        items = []
        items.append(ax.add_patch(Circle((0, 0), R_RIM, fc="#6a665e", ec="#d8cfc0", lw=3)))
        for nm, az, lab, col in ARMS:
            a0 = P(R_RIM - 60, az); a1 = P(R_END + 150, az); w0 = P(260, az + 90); w1 = P(330, az + 90)
            items.append(ax.add_patch(Polygon([(a0[0] - w0[0], a0[1] - w0[1]), (a0[0] + w0[0], a0[1] + w0[1]), (a1[0] + w1[0], a1[1] + w1[1]),
                                               (a1[0] - w1[0], a1[1] - w1[1])], fc="#6a665e", ec="#8a857c", lw=0.8)))
            x0, y0 = P(R_RING, az); x1, y1 = P(R_END - 120, az); items += ax.plot([x0, x1], [y0, y1], color="#e06040", lw=2.2)
        for a in range(0, 360, 45):
            x, y = P(R_END if a % 90 == 0 else R_RIM, a); items += ax.plot([0, x], [0, y], color="#d8d0c0", lw=1.2, ls="--")
        items.append(ax.add_patch(Circle((0, 0), R_RING, fc="none", ec="#e06040", lw=2.2)))
        for s in BOWL_STACKS + ARM_STACKS + STACK_FIELD + [RIM_STACK]: items += ax.plot(*s, marker="o", ms=6, mfc="#2e2c29", mec="#f0e8d8")
        items.append(ax.add_patch(Circle(LAKE[0], LAKE[1], fc="#9cc4e0", ec="none", alpha=0.7)))
        items.append(ax.add_patch(Circle((0, 0), 120, fc="#ff9a40", ec="none", alpha=0.6)))
        if clip is not None:
            ax.add_patch(clip)
            for it in items: it.set_clip_path(clip)

    fig, axs = plt.subplots(1, 3, figsize=(19, 7.4), facecolor=BG)
    me = P(1400, 90)
    for i, ax in enumerate(axs):
        ax.set_facecolor("#1e1d1b"); ax.set_aspect("equal"); ax.set_xticks([]); ax.set_yticks([])
        for s in ax.spines.values(): s.set_color("#555")
    axs[0].set_xlim(-2650, 2650); axs[0].set_ylim(-2650, 2650); draw(axs[0], None)
    axs[0].set_title("The truth (never on the map screen)", color=DIM, fontsize=12, loc="left")
    axs[1].set_xlim(-2650, 2650); axs[1].set_ylim(-2650, 2650); draw(axs[1], explored_patch(axs[1]))
    axs[1].set_title("Explored ground ~35%, full zoom-out: the Engine READS", color="#ff7060", fontsize=12, weight="bold", loc="left")
    axs[1].text(-2550, -2550, "Your own rails and builds on the map draw\nthe ring + the cross by themselves.", color=INK, fontsize=10)
    W = 1000
    axs[2].set_xlim(me[0] - W, me[0] + W); axs[2].set_ylim(me[1] - W, me[1] + W); draw(axs[2], explored_patch(axs[2]))
    axs[2].plot(*me, marker="^", ms=12, color="#6fa0e0", mec="#000", zorder=20)
    axs[2].set_title("PICK: zoom-out stops at a 2 km window round you", color="#90e090", fontsize=12, weight="bold", loc="left")
    axs[2].text(me[0] - 960, me[1] - 960, "Same ground, same player (E arm, 1.4 km):\none valley, a rail, some towers. No shape.", color=INK, fontsize=10)
    fig.suptitle("Map screen spoiler check: when does the world Engine show on the in-game map?", color=INK, fontsize=15, weight="bold", x=0.01, ha="left")
    fig.tight_layout(rect=(0, 0, 1, 0.93))
    out = os.path.join(OUT, "LD - Map spoiler check v01.png"); fig.savefig(out, dpi=90, facecolor=BG); print("WROTE", out)


spoiler_card()
