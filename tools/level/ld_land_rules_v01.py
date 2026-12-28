"""LAND-RULES-1 (Level Designer, 2026-12-14).

Two top-down pictures that show RULES for procedural generation:
  1. the starter area, 300 m across, three seeds;
  2. the wider land, 5 km across, one seed + a small second seed.

This is a sketch generator (numpy noise + simple rules), NOT the game's code.
Out: reports/design/land-rules/land_rules_v01.html (+ .svg + .png per picture).
Run: python tools/level/ld_land_rules_v01.py
"""
import base64, heapq, io, math, os, subprocess, sys
import numpy as np
from PIL import Image
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "design", "land-rules")
CHROME = r"C:/Program Files/Google/Chrome/Application/chrome.exe"

# ---- fixed numbers (Lead's brief) -------------------------------------------
SIGHT = 38.0        # starter weather sight, m
WARM = 70.0         # one warm bar, out and back from a fire, m
WALK = 1.16         # m/s in 20 cm snow
SNAG = (8, 28)      # thin dead trees today
STAND = (40, 52)    # big trees today
WORLD = 5000.0
# ---- rule values (start values, guesses) ------------------------------------
BEAT = (22.0, 28.0)     # place spacing (Lead's start value, ~2/3 of sight)
GAP = 50.0              # empty gap round an important place
GAP_MAX = 65.0          # longest allowed gap
IMP_R = (90.0, 140.0)   # important places from spawn
PATCH_R = (40.0, 55.0)  # big-tree patch band
PATCH_GAP = 70.0        # largest angle between neighbouring patches, deg
THIN_MIN = 5.0          # thin tree spacing

# ---- colours ----------------------------------------------------------------
INK = "#2b3136"; MID = "#5a646c"; FAINT = "#9aa4ab"; PAPER = "#f4f6f7"
FIRE = "#e4761b"; FIRE_D = "#8a4308"; WATER = "#c4d2dc"; WATER_D = "#7d93a2"
TREE = "#3f474d"; PATCH = "#8a939a"
FONT = 'font-family="Segoe UI, Arial, sans-serif"'


def esc(s):
    return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")


def text(x, y, s, size=15, fill=INK, anchor="start", weight="400", halo=True, extra=""):
    h = f' stroke="{PAPER}" stroke-width="4" paint-order="stroke" stroke-linejoin="round"' if halo else ""
    return (f'<text x="{x:.1f}" y="{y:.1f}" font-size="{size}" fill="{fill}" text-anchor="{anchor}" '
            f'font-weight="{weight}"{h} {extra}>{esc(s)}</text>')


class Labels:
    """Very small label placer: avoid boxes already used."""
    def __init__(self):
        self.boxes = []

    def block(self, x0, y0, x1, y1):
        self.boxes.append((x0, y0, x1, y1))

    def block_pt(self, x, y, r):
        self.boxes.append((x - r, y - r, x + r, y + r))

    @staticmethod
    def size(s, fs):
        return len(s) * fs * 0.53, fs * 1.05

    def hits(self, b):
        n = 0
        for c in self.boxes:
            if b[0] < c[2] and b[2] > c[0] and b[1] < c[3] and b[3] > c[1]:
                n += 1
        return n

    def place(self, x, y, s, fs=15, bounds=None, cands=None, must=True, **kw):
        w, h = self.size(s, fs)
        cands = cands or [(10, -8), (10, 14), (-10 - w, -8), (-10 - w, 14), (-w / 2, -14), (-w / 2, 24),
                          (16, 4), (-16 - w, 4), (20, -22), (-20 - w, -22), (20, 30), (-20 - w, 30)]
        best = None
        for dx, dy in cands:
            bx, by = x + dx, y + dy
            b = (bx, by - h * 0.8, bx + w, by + h * 0.2)
            pen = self.hits(b) * 10
            if bounds and (b[0] < bounds[0] or b[2] > bounds[2] or b[1] < bounds[1] or b[3] > bounds[3]):
                pen += 100
            if best is None or pen < best[0]:
                best = (pen, bx, by, b)
        pen, bx, by, b = best
        if pen > 0 and not must:
            return None
        self.boxes.append(b)
        return text(bx, by, s, fs, **kw)


def contour_paths(X, Y, H, levels, tx):
    fig, ax = plt.subplots()
    cs = ax.contour(X, Y, H, levels=levels)
    out = []
    for lev, path in zip(cs.levels, cs.get_paths()):
        for poly in path.to_polygons(closed_only=False):
            if len(poly) < 3:
                continue
            pts = " ".join(f"{tx(p[0], p[1])[0]:.1f},{tx(p[0], p[1])[1]:.1f}" for p in poly[::2])
            out.append((lev, pts))
    plt.close(fig)
    return out


# =============================================================================
# PICTURE 1: starter area rule, three seeds
# =============================================================================
def in_ellipse(p, c, rx, ry, rot, grow=0.0):
    d = p - c
    cr, sr = math.cos(-rot), math.sin(-rot)
    x = d[0] * cr - d[1] * sr
    y = d[0] * sr + d[1] * cr
    return (x / (rx + grow)) ** 2 + (y / (ry + grow)) ** 2 <= 1.0


def gen_starter(seed):
    rng = np.random.default_rng(seed)
    S = np.array([0.0, 0.0])
    # pond: fully inside sight, beside the spawn
    a = rng.uniform(0, 2 * math.pi)
    rx, ry = rng.uniform(13, 16), rng.uniform(8, 11)
    dist = rng.uniform(18, 21)   # far edge <= dist + rx <= 37 m: inside the 38 m sight
    rot = a + rng.uniform(-0.5, 0.5)
    pc = S + dist * np.array([math.cos(a), math.sin(a)])
    pond = dict(c=pc, rx=rx, ry=ry, rot=rot)
    # important places
    imps = []
    n_imp = 2
    tries = 0
    while len(imps) < n_imp and tries < 500:
        tries += 1
        r = rng.uniform(*IMP_R); t = rng.uniform(0, 2 * math.pi)
        p = np.array([r * math.cos(t), r * math.sin(t)])
        if np.max(np.abs(p)) > 138:
            continue
        if any(np.linalg.norm(p - q) < 110 for q in imps):
            continue
        if abs(((t - a + math.pi) % (2 * math.pi)) - math.pi) < 0.6:   # not straight past the pond
            continue
        imps.append(p)
    # big-tree patches in the band, no angle gap > PATCH_GAP
    patches = []
    t0 = rng.uniform(0, 360); t = t0
    while True:
        r = rng.uniform(*PATCH_R)
        rad = rng.uniform(6, 9)
        patches.append((np.array([r * math.cos(math.radians(t)), r * math.sin(math.radians(t))]), rad))
        t += rng.uniform(38, PATCH_GAP - 4)
        if t - t0 > 360 - 30:
            break
    # a few outer patches: the biome continues
    k = 0
    while k < 5:
        r = rng.uniform(70, 145); t = rng.uniform(0, 2 * math.pi)
        p = np.array([r * math.cos(t), r * math.sin(t)])
        if np.max(np.abs(p)) > 140 or any(np.linalg.norm(p - q) < GAP + 5 for q in imps):
            continue
        if any(np.linalg.norm(p - q) < 30 for q, _ in patches):
            continue
        patches.append((p, rng.uniform(6, 10))); k += 1

    def blocked(p, mind):
        if np.max(np.abs(p)) > 145:
            return True
        if in_ellipse(p, pc, rx, ry, rot, grow=6):
            return True
        for q in imps:
            if np.linalg.norm(p - q) < GAP:
                return True
        for q, rr in patches:
            if np.linalg.norm(p - q) < rr + 2:
                return True
        return False

    # places: grow from the spawn, each new one 22-28 m from a parent, >= 22 m from all
    nodes = [S.copy()]
    fails = 0
    while fails < 4000:
        par = nodes[rng.integers(len(nodes))]
        d = rng.uniform(*BEAT); t = rng.uniform(0, 2 * math.pi)
        p = par + d * np.array([math.cos(t), math.sin(t)])
        if blocked(p, BEAT[0]):
            fails += 1; continue
        arr = np.array(nodes)
        if np.min(np.linalg.norm(arr - p, axis=1)) < BEAT[0]:
            fails += 1; continue
        nodes.append(p); fails = 0 if len(nodes) % 5 else fails
    nodes = np.array(nodes)
    # thin trees
    thin = []
    fails = 0
    while fails < 3000 and len(thin) < 260:
        p = rng.uniform(-148, 148, 2)
        r = np.linalg.norm(p)
        w = 1.0 if SNAG[0] <= r <= 60 else 0.28
        if r < SNAG[0] - 2 or rng.random() > w:
            fails += 1; continue
        if in_ellipse(p, pc, rx, ry, rot, grow=2):
            fails += 1; continue
        if any(np.linalg.norm(p - q) < rr + 1 for q, rr in patches):
            fails += 1; continue
        if len(nodes) and np.min(np.linalg.norm(nodes - p, axis=1)) < 3.5:
            fails += 1; continue
        if thin and np.min(np.linalg.norm(np.array(thin) - p, axis=1)) < THIN_MIN:
            fails += 1; continue
        thin.append(p)
    # stats
    D = np.linalg.norm(nodes[:, None] - nodes[None], axis=2)
    np.fill_diagonal(D, 1e9)
    nn = D.min(axis=1)
    imp_gap = [float(np.min(np.linalg.norm(nodes - q, axis=1))) for q in imps]
    angs = sorted(math.degrees(math.atan2(q[1], q[0])) % 360 for q, _ in patches
                  if PATCH_R[0] - 1 <= np.linalg.norm(q) <= PATCH_R[1] + 1)
    gaps = [(angs[(i + 1) % len(angs)] - angs[i]) % 360 for i in range(len(angs))]
    return dict(seed=seed, S=S, pond=pond, imps=imps, patches=patches, nodes=nodes, thin=np.array(thin),
                nn=nn, imp_gap=imp_gap, max_patch_gap=max(gaps), n_band=len(angs))


def starter_ground(g):
    """Gentle bowl, lowest at the pond: for faint 0.5 m contours."""
    rng = np.random.default_rng(g["seed"] + 99)
    xs = np.linspace(-150, 150, 151)
    X, Y = np.meshgrid(xs, xs)
    pc = g["pond"]["c"]
    d = np.hypot(X - pc[0], Y - pc[1])
    H = 4.0 * (1 - np.exp(-(d / 70) ** 2)) + 0.012 * d
    co = rng.uniform(-1, 1, (8, 8))
    from numpy import kron
    up = np.kron(co, np.ones((19, 19)))[:151, :151]
    k = np.ones(25) / 25
    for _ in range(2):
        up = np.apply_along_axis(lambda m: np.convolve(m, k, mode="same"), 0, up)
        up = np.apply_along_axis(lambda m: np.convolve(m, k, mode="same"), 1, up)
    H += 1.2 * up * np.clip(d / 40, 0, 1)
    return X, Y, H


def panel_starter(g, ox, oy, size, title, full_labels):
    k = size / 300.0
    tx = lambda x, y: (ox + size / 2 + x * k, oy + size / 2 - y * k)
    L = Labels()
    bounds = (ox + 4, oy + 4, ox + size - 4, oy + size - 4)
    s = []
    s.append(f'<clipPath id="clip{g["seed"]}"><rect x="{ox}" y="{oy}" width="{size}" height="{size}"/></clipPath>')
    s.append(f'<rect x="{ox}" y="{oy}" width="{size}" height="{size}" fill="{PAPER}" stroke="#c3cad0" rx="4"/>')
    s.append(f'<g clip-path="url(#clip{g["seed"]})">')
    # faint ground contours (0.5 m)
    X, Y, H = starter_ground(g)
    for lev, pts in contour_paths(X, Y, H, np.arange(0.5, 8, 0.5), tx):
        s.append(f'<polyline points="{pts}" fill="none" stroke="#d6dce0" stroke-width="1"/>')
    cx, cy = tx(0, 0)
    # guide rings
    s.append(f'<circle cx="{cx}" cy="{cy}" r="{WARM * k:.1f}" fill="none" stroke="{FIRE}" stroke-opacity="0.45" stroke-width="1.5" stroke-dasharray="8 6"/>')
    s.append(f'<circle cx="{cx}" cy="{cy}" r="{SIGHT * k:.1f}" fill="#ffffff" fill-opacity="0.5" stroke="{MID}" stroke-opacity="0.55" stroke-width="1.3" stroke-dasharray="3 4"/>')
    # important gaps
    for q in g["imps"]:
        qx, qy = tx(*q)
        s.append(f'<circle cx="{qx:.1f}" cy="{qy:.1f}" r="{GAP * k:.1f}" fill="#e2e6e9" fill-opacity="0.7" stroke="{MID}" stroke-width="1" stroke-dasharray="2 4"/>')
    # patches
    for q, rr in g["patches"]:
        qx, qy = tx(*q)
        s.append(f'<circle cx="{qx:.1f}" cy="{qy:.1f}" r="{rr * k:.1f}" fill="{PATCH}" fill-opacity="0.45" stroke="#5f686f" stroke-width="1"/>')
        rng = np.random.default_rng(int(abs(q[0] * 7 + q[1] * 13)))
        for _ in range(5):
            u = rng.uniform(0, 2 * math.pi); v = rr * 0.65 * math.sqrt(rng.uniform())
            s.append(f'<circle cx="{qx + v * k * math.cos(u):.1f}" cy="{qy + v * k * math.sin(u):.1f}" r="2.6" fill="{TREE}"/>')
        L.block_pt(qx, qy, rr * k)
    # thin trees
    for p in g["thin"]:
        px, py = tx(*p)
        s.append(f'<circle cx="{px:.1f}" cy="{py:.1f}" r="1.8" fill="{TREE}" fill-opacity="0.75"/>')
    # pond
    pd = g["pond"]; pcx, pcy = tx(*pd["c"])
    s.append(f'<ellipse cx="{pcx:.1f}" cy="{pcy:.1f}" rx="{pd["rx"] * k:.1f}" ry="{pd["ry"] * k:.1f}" '
             f'transform="rotate({-math.degrees(pd["rot"]):.1f} {pcx:.1f} {pcy:.1f})" fill="{WATER}" stroke="{WATER_D}" stroke-width="1.5"/>')
    L.block_pt(pcx, pcy, pd["rx"] * k)
    # network edges
    N = g["nodes"]
    D = np.linalg.norm(N[:, None] - N[None], axis=2)
    edges = [(i, j) for i in range(len(N)) for j in range(i + 1, len(N)) if D[i, j] <= 32]
    for i, j in edges:
        a, b = tx(*N[i]), tx(*N[j])
        s.append(f'<line x1="{a[0]:.1f}" y1="{a[1]:.1f}" x2="{b[0]:.1f}" y2="{b[1]:.1f}" stroke="{FAINT}" stroke-width="1"/>')
    # long gap edges to important places
    gap_lines = []
    for q in g["imps"]:
        j = int(np.argmin(np.linalg.norm(N - q, axis=1)))
        a, b = tx(*q), tx(*N[j])
        s.append(f'<line x1="{a[0]:.1f}" y1="{a[1]:.1f}" x2="{b[0]:.1f}" y2="{b[1]:.1f}" stroke="{INK}" stroke-width="1.4" stroke-dasharray="2 5"/>')
        gap_lines.append((a, b, float(np.linalg.norm(N[j] - q))))
    # nodes
    for i, p in enumerate(N):
        if i == 0:
            continue
        px, py = tx(*p)
        s.append(f'<circle cx="{px:.1f}" cy="{py:.1f}" r="3.6" fill="#ffffff" stroke="{INK}" stroke-width="1.6"/>')
        L.block_pt(px, py, 4)
    for q in g["imps"]:
        qx, qy = tx(*q)
        s.append(f'<rect x="{qx - 8:.1f}" y="{qy - 8:.1f}" width="16" height="16" fill="{INK}" transform="rotate(45 {qx:.1f} {qy:.1f})"/>')
        L.block_pt(qx, qy, 12)
    # spawn + fire
    s.append(f'<circle cx="{cx}" cy="{cy}" r="7" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
    L.block_pt(cx, cy, 9)
    s.append("</g>")
    # labels
    lab = []
    if full_labels:
        lab.append(L.place(cx, cy, "spawn + fire", 15, bounds, fill=FIRE_D, weight="700"))
        lab.append(L.place(pcx, pcy + pd["ry"] * k, "big pond (low point)", 15, bounds, fill="#4f6675"))
        q = g["imps"][0]; qx, qy = tx(*q)
        lab.append(L.place(qx, qy, "important place", 15, bounds, weight="700"))
        # ring labels at fixed angles
        lab.append(L.place(cx + SIGHT * k * 0.71, cy + SIGHT * k * 0.71, "sight 38 m", 15, bounds, fill=MID,
                           cands=[(2, 14), (-80, 26), (4, -4)]))
        lab.append(L.place(cx - WARM * k * 0.71, cy + WARM * k * 0.71, "warm bar 70 m", 15, bounds, fill=FIRE_D,
                           cands=[(-40, 22), (-110, 10), (-50, -8)]))
        pq = min(g["patches"][:g["n_band"]], key=lambda z: -z[0][1])
        bx, by = tx(*pq[0])
        lab.append(L.place(bx, by - pq[1] * k, "big trees", 15, bounds, cands=[(-36, -6), (8, -6), (-36, 40)]))
    # distances on a few edges (spread out: pick edges near spawn first, then far)
    cand = sorted(edges, key=lambda e: np.linalg.norm((N[e[0]] + N[e[1]]) / 2))
    picks = []
    for e in cand:
        m = (N[e[0]] + N[e[1]]) / 2
        if np.linalg.norm(m) < 20:
            continue
        if all(np.linalg.norm(m - (N[f[0]] + N[f[1]]) / 2) > 70 for f in picks):
            picks.append(e)
        if len(picks) >= (4 if full_labels else 3):
            break
    for i, j in picks:
        mx, my = tx(*((N[i] + N[j]) / 2))
        lab.append(L.place(mx, my, f"{D[i, j]:.0f} m", 15, bounds, cands=[(-14, -5), (-14, 18), (4, 4), (-36, 4)], fill=INK))
    for a, b, d in gap_lines:
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        lab.append(L.place(mx, my, f"{d:.0f} m empty", 15, bounds, weight="700"))
    s.extend(lab)
    # title + stats under the panel
    nn = g["nn"][1:]
    s.append(text(ox, oy - 34, title, 18, weight="700", halo=False))
    gtxt = "-".join(sorted({f"{v:.0f}" for v in g["imp_gap"]}))
    s.append(text(ox, oy - 12, f'{len(N) - 1} places; nearest {nn.min():.0f}-{nn.max():.0f} m; empty {gtxt} m; tree gap max {g["max_patch_gap"]:.0f}°',
                  15, fill=MID, halo=False))
    return "\n".join(s)


def legend_starter(x, y):
    s = []
    items = [
        ("fire", "spawn + fire (camp)"), ("node", "place (rock, deadfall, ruin...)"), ("imp", "important place"),
        ("patch", "big-tree patch"), ("thin", "thin dead trees"), ("pond", "big pond"),
        ("gap", "50 m empty gap"), ("ring", "sight 38 m / warm bar 70 m (guides)"),
    ]
    cx = x
    for i, (kind, lab) in enumerate(items):
        col = i % 4; row = i // 4
        ix = x + col * 345; iy = y + row * 28
        if kind == "fire":
            s.append(f'<circle cx="{ix + 8}" cy="{iy}" r="7" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
        elif kind == "node":
            s.append(f'<circle cx="{ix + 8}" cy="{iy}" r="4" fill="#fff" stroke="{INK}" stroke-width="1.6"/>'
                     f'<line x1="{ix + 12}" y1="{iy}" x2="{ix + 30}" y2="{iy}" stroke="{FAINT}"/>')
        elif kind == "imp":
            s.append(f'<rect x="{ix + 1}" y="{iy - 7}" width="14" height="14" fill="{INK}" transform="rotate(45 {ix + 8} {iy})"/>')
        elif kind == "patch":
            s.append(f'<circle cx="{ix + 8}" cy="{iy}" r="8" fill="{PATCH}" fill-opacity="0.45" stroke="#5f686f"/>'
                     f'<circle cx="{ix + 6}" cy="{iy - 2}" r="2.6" fill="{TREE}"/><circle cx="{ix + 11}" cy="{iy + 3}" r="2.6" fill="{TREE}"/>')
        elif kind == "thin":
            s.append("".join(f'<circle cx="{ix + 2 + d}" cy="{iy + (d % 7) - 3}" r="1.4" fill="{TREE}"/>' for d in (0, 6, 12, 18)))
        elif kind == "pond":
            s.append(f'<ellipse cx="{ix + 12}" cy="{iy}" rx="13" ry="7" fill="{WATER}" stroke="{WATER_D}" stroke-width="1.5"/>')
        elif kind == "gap":
            s.append(f'<circle cx="{ix + 10}" cy="{iy}" r="9" fill="#e2e6e9" stroke="{MID}" stroke-dasharray="2 3"/>')
        elif kind == "ring":
            s.append(f'<line x1="{ix}" y1="{iy - 4}" x2="{ix + 26}" y2="{iy - 4}" stroke="{MID}" stroke-dasharray="3 4" stroke-width="1.5"/>'
                     f'<line x1="{ix}" y1="{iy + 4}" x2="{ix + 26}" y2="{iy + 4}" stroke="{FIRE}" stroke-opacity="0.6" stroke-dasharray="8 6" stroke-width="1.5"/>')
        s.append(text(ix + 38, iy + 5, lab, 15, halo=False))
    return "\n".join(s)


RULES_1 = [
    "1. Spawn at the lowest point of the area, beside ONE big pond that sits fully inside the 38 m sight.",
    "2. Every place is 22-28 m from its nearest place (one beat, ~20 s walk): the next place is always in sight.",
    "3. An important place keeps everything else 50-65 m away: from the last place you cannot see it (50 > 38 m).",
    "4. Important places sit 90-140 m from spawn, past one warm bar (70 m): reaching one needs a second fire.",
    "5. Big trees grow in patches 40-55 m from spawn, never more than 70° apart: every heading passes one in sight.",
    "6. Thin dead trees fill the rest at 5 m+ spacing, thickest 8-28 m from spawn; nothing grows on the pond.",
    "7. The lines are only a drawing aid: the game stores places and their spacing, never a path.",
]
BAD_1 = [
    "BAD SEED, and what the rule does:",
    "- A heading with no big trees (patch gap over 70°): you walk that way and find nothing. Re-roll the patch angles.",
    "- A place with no neighbour within 28 m (a hole) or one closer than 22 m (a clump). Re-roll that place.",
    "- An important place with a place inside 50 m (seen too early), or none within 65 m (out of reach). Move it.",
    "- The pond outside 38 m, or the spawn not at the lowest point. Throw the whole seed away.",
]


def picture1():
    seeds = [11, 23, 47]
    gs = [gen_starter(sd) for sd in seeds]
    size, gap, ox0, oy0 = 470, 26, 24, 118
    W = ox0 * 2 + size * 3 + gap * 2
    H = oy0 + size + 330
    s = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}" width="{W}" height="{H}" {FONT}>',
         f'<rect width="{W}" height="{H}" fill="#e9ecee"/>',
         text(ox0, 34, "Picture 1: the starter area as a RULE, three seeds (each square is 300 m across)", 22, weight="700", halo=False),
         text(ox0, 60, "Same rule, three different seeds. Nothing here is hand-placed. North up; scale bar in each square.", 16, fill=MID, halo=False)]
    for i, g in enumerate(gs):
        ox = ox0 + i * (size + gap)
        s.append(panel_starter(g, ox, oy0, size, f"Seed {'ABC'[i]}", full_labels=(i == 0)))
        # scale bar 50 m
        k = size / 300
        bx, by = ox + 14, oy0 + size - 16
        s.append(f'<rect x="{bx - 6}" y="{by - 18}" width="{50 * k + 150:.0f}" height="28" fill="{PAPER}" fill-opacity="0.92" rx="3"/>')
        s.append(f'<path d="M{bx},{by} L{bx + 50 * k:.1f},{by}" stroke="{INK}" stroke-width="3"/>')
        s.append(text(bx + 50 * k + 8, by + 5, "50 m = 43 s walk", 15))
    y = oy0 + size + 34
    s.append(legend_starter(ox0, y))
    y += 82
    s.append(text(ox0, y, "THE RULE (start values; tuned on the laptop)", 17, weight="700", halo=False))
    for i, r in enumerate(RULES_1):
        s.append(text(ox0, y + 26 + i * 23, r, 15, halo=False))
    bx = ox0 + 840
    s.append(f'<rect x="{bx - 12}" y="{y - 22}" width="{W - bx - 12}" height="{30 + 23 * 8}" fill="#f4f6f7" stroke="#c3cad0" rx="4"/>')
    s.append(text(bx, y, BAD_1[0], 17, weight="700", halo=False))
    import textwrap
    yy = y + 26
    for line in BAD_1[1:]:
        for j, part in enumerate(textwrap.wrap(line, 72)):
            s.append(text(bx + (12 if j else 0), yy, part, 15, halo=False)); yy += 21
        yy += 3
    s.append("</svg>")
    for g in gs:
        print(f"seed {g['seed']}: places {len(g['nodes']) - 1}, nn {g['nn'][1:].min():.1f}-{g['nn'][1:].max():.1f}, "
              f"imp gaps {[round(x) for x in g['imp_gap']]}, patch gap max {g['max_patch_gap']:.0f}, band patches {g['n_band']}")
    return "\n".join(s), W, H


# =============================================================================
# PICTURE 2: the wider land, 5 km
# =============================================================================
N2 = 256                 # grid cells across
CELL = WORLD / N2        # ~19.5 m
FOG_TOP = 60.0           # low fog top above the start (guess)
NB = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]


def smoothstep(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def spectral(rng, beta, fmin=0.0, fmax=0.5, aniso=1.0, ang=0.0):
    """Noise with a power spectrum f^-beta (smooth, no grid marks). Std 1."""
    w = rng.normal(size=(N2, N2))
    fx = np.fft.fftfreq(N2)[None, :]; fy = np.fft.fftfreq(N2)[:, None]
    u = fx * math.cos(ang) + fy * math.sin(ang); v = -fx * math.sin(ang) + fy * math.cos(ang)
    f = np.hypot(u, v * aniso); f[0, 0] = 1
    amp = f ** (-beta / 2) * ((f >= fmin) & (f <= fmax))
    amp[0, 0] = 0
    out = np.real(np.fft.ifft2(np.fft.fft2(w) * amp))
    return out / out.std()


def gen_land(seed):
    rng = np.random.default_rng(seed)
    xs = (np.arange(N2) + 0.5) * CELL - WORLD / 2
    X, Y = np.meshgrid(xs, xs)            # row 0 = south, Y up = north
    R = np.hypot(X, Y)
    ramp = smoothstep(R, 500, 2300)       # 0 near the start, 1 far out
    trend = rng.uniform(0, math.pi)       # ranges run along one main direction
    # where the mountains are: big elongated blobs
    m = spectral(rng, 4.0, fmax=0.03, aniso=2.6, ang=trend)
    m = (m - m.min()) / (m.max() - m.min())
    mt = smoothstep(m, 0.52, 0.80) * (0.25 + 0.75 * ramp)
    # ridges and gullies inside the mountains
    r1 = spectral(rng, 2.4, fmin=0.006, fmax=0.03, aniso=1.6, ang=trend)
    ridged = (1 - np.clip(np.abs(r1) / 2.2, 0, 1)) ** 2
    detail = spectral(rng, 2.0, fmin=0.04, fmax=0.2)
    A = 70 + 520 * ramp                   # range height grows outward
    H_m = A * mt ** 1.3 * (0.35 + 0.65 * ridged) * (1 + 0.03 * detail)
    # tundra: low, wide, flat where the mountain mask is lowest (away from the start)
    tundra = smoothstep(0.40 - m, 0.0, 0.10) * smoothstep(R, 700, 1300)
    hills = spectral(rng, 3.2, fmin=0.004, fmax=0.05)
    base = 0.010 * R + 22 * (1 - np.exp(-(R / 800) ** 2))
    H = base + H_m + hills * (6 + 26 * ramp) * (1 - 0.85 * tundra)
    H = H * (1 - 0.6 * tundra) + (base + 12) * 0.6 * tundra
    # passes: a notch across a range, so a crossing stays a fair climb
    passes = []
    pr = rng.permutation(N2 * N2)
    pd_ = (math.cos(trend + math.pi / 2), math.sin(trend + math.pi / 2))
    for idx in pr:
        i, j = divmod(int(idx), N2)
        if mt[i, j] < 0.7 or not (1300 < R[i, j] < 2200):
            continue
        px, py = X[i, j], Y[i, j]
        if any(math.hypot(px - a, py - b) < 1200 for a, b, _ in passes):
            continue
        s_ = (X - px) * pd_[0] + (Y - py) * pd_[1]          # along the crossing
        dl = -(X - px) * pd_[1] + (Y - py) * pd_[0]          # across it
        floor = base + 12
        ph = float(floor[i, j] + rng.uniform(120, 200))
        T = floor + (ph - floor) * np.exp(-(s_ / 900) ** 2)
        cut = np.minimum(H, T + 0.004 * dl ** 2)
        wgt = np.exp(-(s_ / 1000) ** 2) * np.exp(-(dl / 600) ** 2)
        H = H - (H - cut) * wgt
        passes.append((px, py, ph - float(H[N2 // 2, N2 // 2])))
        if len(passes) >= 3:
            break
    # frozen lakes: flood the lowest flat dips in the tundra and the valley floors
    water = np.zeros(H.shape, bool)
    gy, gx = np.gradient(H, CELL)
    slope = np.hypot(gx, gy)
    Hs = H.copy()
    cand = [(Hs[i, j], i, j) for i in range(8, N2 - 8, 4) for j in range(8, N2 - 8, 4)
            if slope[i, j] < 0.03 and 400 < R[i, j] < 2300 and H_m[i, j] < 20]
    rng.shuffle(cand)
    lakes = []
    for _, i, j in cand:
        # walk downhill to a dip
        for _s in range(60):
            w = H[i - 1:i + 2, j - 1:j + 2]
            a, b = np.unravel_index(np.argmin(w), w.shape)
            if a == 1 and b == 1:
                break
            i, j = i + a - 1, j + b - 1
            if not (2 <= i < N2 - 2 and 2 <= j < N2 - 2):
                break
        if not (8 <= i < N2 - 8 and 8 <= j < N2 - 8) or R[i, j] < 400:
            continue
        if any(math.hypot(X[i, j] - lx, Y[i, j] - ly) < 900 for lx, ly in lakes):
            continue
        near = np.hypot(X - X[i, j], Y - Y[i, j]) < 260
        m_ = near & (H < H[i, j] + 2.5)
        if m_.sum() < 12:
            continue
        H[m_] = H[i, j]; water |= m_
        lakes.append((X[i, j], Y[i, j]))
        if len(lakes) >= 4:
            break
    H -= H[N2 // 2, N2 // 2]
    return dict(seed=seed, passes=passes, X=X, Y=Y, R=R, H=H, Hm=H_m, mt=mt, tundra=tundra, water=water, lakes=lakes)


def dijkstra(H, start, theta0, cap_deg, water):
    n = H.shape[0]
    dist = np.full(H.shape, np.inf); prev = -np.ones(H.shape + (2,), int)
    dist[start] = 0; pq = [(0.0, start)]
    tcap = math.tan(math.radians(cap_deg)); t0 = math.tan(math.radians(theta0))
    while pq:
        d, (i, j) = heapq.heappop(pq)
        if d > dist[i, j]:
            continue
        for di, dj in NB:
            a, b = i + di, j + dj
            if not (0 <= a < n and 0 <= b < n):
                continue
            run = CELL * math.hypot(di, dj)
            g = abs(H[a, b] - H[i, j]) / run
            if g > tcap:
                continue
            c = run * (1 + (g / t0) ** 2)
            nd = d + c
            if nd < dist[a, b]:
                dist[a, b] = nd; prev[a, b] = (i, j); heapq.heappush(pq, (nd, (a, b)))
    return dist, prev


def trace(prev, end):
    path = [end]; cur = end
    while True:
        p = tuple(prev[cur])
        if p[0] < 0:
            break
        path.append(p); cur = p
    return path[::-1]


def path_xy(g, p):
    xy = np.array([(g["X"][q], g["Y"][q]) for q in p])
    if len(xy) > 7:          # light smoothing of the 8-neighbour zigzag
        k = np.ones(5) / 5
        sm = np.stack([np.convolve(xy[:, 0], k, "same"), np.convolve(xy[:, 1], k, "same")], 1)
        sm[:3] = xy[:3]; sm[-3:] = xy[-3:]
        xy = sm
    return xy


def along(g, p):
    hs = np.array([g["H"][q] for q in p])
    xy = np.array([(g["X"][q], g["Y"][q]) for q in p])
    seg = np.r_[0, np.cumsum(np.hypot(*np.diff(xy, axis=0).T))]
    return hs, seg


def window_grade(hs, seg, win=100.0):
    """Grade over ~win metres at each point."""
    out = np.zeros(len(hs))
    j = 0
    for i in range(len(hs)):
        while j < len(hs) - 1 and seg[j] - seg[i] < win:
            j += 1
        if seg[j] - seg[i] > 1:
            out[i] = abs(hs[j] - hs[i]) / (seg[j] - seg[i])
    return out


def flat_routes(g, n_want=4):
    H = g["H"]; c = (N2 // 2, N2 // 2)
    dist, prev = dijkstra(H, c, 3.0, 20, g["water"])
    R = g["R"]
    scored = []
    for i in range(2, N2 - 2, 4):
        for j in range(2, N2 - 2, 4):
            if not (1500 < R[i, j] < 2450) or not np.isfinite(dist[i, j]):
                continue
            p = trace(prev, (i, j))
            hs, seg = along(g, p)
            if seg[-1] > 1.5 * R[i, j]:
                continue
            wg = window_grade(hs, seg)
            bad = np.where(wg > 0.08)[0]
            n = bad[0] if len(bad) else len(p)
            scored.append((seg[max(n - 1, 0)], math.atan2(g["Y"][i, j], g["X"][i, j]), p[:n]))
    scored.sort(key=lambda z: -z[0])
    out = []
    for Lm, ang, p in scored:
        if Lm < 750:
            break
        if any(abs(((ang - a2 + math.pi) % (2 * math.pi)) - math.pi) < math.radians(60) for _, a2, _ in out):
            continue
        out.append((Lm, ang, p))
        if len(out) >= n_want:
            break
    return out


def climb_routes(g, n_want=3):
    H = g["H"]; c = (N2 // 2, N2 // 2)
    dist, prev = dijkstra(H, c, 12.0, 28, g["water"])
    R = g["R"]
    cand = []
    ok = np.isfinite(dist) & (R < 2300) & (H > FOG_TOP + 120)
    ang_all = np.arctan2(g["Y"], g["X"])
    for sec in range(12):
        a0 = -math.pi + sec * math.pi / 6
        m_ = ok & (ang_all >= a0) & (ang_all < a0 + math.pi / 6)
        if not m_.any():
            continue
        sc = np.where(m_, H / (1 + R / 1500), -1e9)
        e = np.unravel_index(np.argmax(sc), sc.shape)
        cand.append((sc[e], e))
    cand.sort(key=lambda z: -z[0])
    out = []
    for _, e in cand:
        ang = math.atan2(g["Y"][e], g["X"][e])
        if any(abs(((ang - o[1] + math.pi) % (2 * math.pi)) - math.pi) < math.radians(70) for o in out):
            continue
        p = trace(prev, e)
        hs, seg = along(g, p)
        steep = float(np.degrees(np.arctan(window_grade(hs, seg, 60).max())))
        out.append((e, ang, p, steep, float(H[e]), seg[-1]))
        if len(out) >= n_want:
            break
    return out, (dist, prev)


def find_passes(g, climb_dp, n_want=3):
    dist, prev = climb_dp
    out = []
    for px, py, ph in g["passes"]:
        j = int((px + WORLD / 2) / CELL); i = int((py + WORLD / 2) / CELL)
        if np.isfinite(dist[i, j]) and math.hypot(px, py) < 2350:
            out.append((px, py, float(g["H"][i, j])))
    return out


def find_passes_old(g, climb_dp, n_want=3):
    """Cheapest way over the ranges: the high point of a low-climb route = a pass."""
    dist, prev = climb_dp
    H, R = g["H"], g["R"]
    out = []
    for t in np.linspace(-math.pi, math.pi, 24, endpoint=False):
        x, y = 2400 * math.cos(t), 2400 * math.sin(t)
        j = int((x + WORLD / 2) / CELL); i = int((y + WORLD / 2) / CELL)
        if not np.isfinite(dist[i, j]):
            continue
        p = trace(prev, (i, j))
        hs = np.array([H[q] for q in p])
        k = int(np.argmax(hs)); q = p[k]
        if g["mt"][q] < 0.25 or hs[k] < FOG_TOP + 40 or k in (0, len(p) - 1):
            continue
        if hs[k] - hs[-1] < 40:
            continue
        px, py = g["X"][q], g["Y"][q]
        if any(math.hypot(px - a, py - b) < 700 for a, b, _ in out):
            continue
        out.append((px, py, float(hs[k])))
        if len(out) >= n_want:
            break
    return out


def up(a, n):
    return np.asarray(Image.fromarray(a.astype(np.float32), "F").resize((n, n), Image.BICUBIC))


def shade_png(g, size_px):
    n = size_px
    H = up(g["H"], n); cell = WORLD / n
    gy, gx = np.gradient(H, cell)
    az, alt = math.radians(315), math.radians(35)
    slope = np.arctan(np.hypot(gx, gy)); aspect = np.arctan2(gy, -gx)
    hs = np.sin(alt) * np.cos(slope) + np.cos(alt) * np.sin(slope) * np.cos(az - aspect)
    hs = np.clip(hs, 0, 1)
    hn = np.clip(H / 700, 0, 1)
    base = 238 - 110 * hn ** 0.8
    img = np.clip(base * (0.55 + 0.5 * hs), 55, 248)
    rgb = np.stack([img, img * 1.005, img * 1.02], -1)
    t = up(g["tundra"], n)[..., None]
    rgb = rgb * (1 - 0.35 * t) + np.array([238, 236, 228]) * 0.35 * t
    rgb[up(g["water"].astype(float), n) > 0.5] = [198, 212, 222]
    steep = np.degrees(slope) > 30
    rgb[steep] = rgb[steep] * 0.78
    im = Image.fromarray(np.clip(rgb[::-1], 0, 255).astype(np.uint8))   # north at the top
    buf = io.BytesIO(); im.save(buf, "PNG")
    return base64.b64encode(buf.getvalue()).decode()


def best_section(g):
    """Cross-section through the start that shows the most up and down."""
    best = None
    for deg in range(0, 180, 15):
        t = math.radians(deg)
        d = np.linspace(-2400, 2400, 241)
        hs = sample_line(g, d * math.cos(t), d * math.sin(t))
        score = min(hs[:120].max(), hs[121:].max()) + 0.2 * (hs.max() - hs.min())
        if best is None or score > best[0]:
            best = (score, deg, d, hs)
    return best[1:]


def sample_line(g, xs, ys):
    j = np.clip(((xs + WORLD / 2) / CELL - 0.5), 0, N2 - 1.001); i = np.clip(((ys + WORLD / 2) / CELL - 0.5), 0, N2 - 1.001)
    i0 = i.astype(int); j0 = j.astype(int); fi = i - i0; fj = j - j0
    H = g["H"]
    return (H[i0, j0] * (1 - fi) * (1 - fj) + H[i0 + 1, j0] * fi * (1 - fj) + H[i0, j0 + 1] * (1 - fi) * fj + H[i0 + 1, j0 + 1] * fi * fj)


COMPASS = ["east", "north-east", "north", "north-west", "west", "south-west", "south", "south-east"]


def compass(deg):
    return COMPASS[int(((deg % 360) + 22.5) // 45) % 8]


def picture2():
    g = gen_land(LAND_SEEDS[0]); g2 = gen_land(LAND_SEEDS[1])
    fr = flat_routes(g); cr, cdp = climb_routes(g); ps = find_passes(g, cdp)
    fr2 = flat_routes(g2, 3); cr2, _ = climb_routes(g2, 2)
    M, ox, oy = 820, 24, 104
    k = M / WORLD
    tx = lambda x, y: (ox + M / 2 + x * k, oy + M / 2 - y * k)
    SW = 400; sx, sy = ox + M + 36, oy + 40
    k2 = SW / WORLD
    tx2 = lambda x, y: (sx + SW / 2 + x * k2, sy + SW / 2 - y * k2)
    W = sx + SW + 24
    prof_y = oy + M + 74; prof_h = 250
    H_ = prof_y + prof_h + 250
    FLATC = "#4f7590"; CLIMBC = "#1f2428"
    s = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H_}" width="{W}" height="{H_}" {FONT}>',
         f'<rect width="{W}" height="{H_}" fill="#e9ecee"/>',
         text(ox, 34, "Picture 2: the wider land, 5 km across (one seed, plus a small second seed)", 22, weight="700", halo=False),
         text(ox, 60, "Heights in metres above the start (0 m). Darker grey = higher; height lines every 100 m; north up.", 16, fill=MID, halo=False),
         text(ox, 82, "Drawn by a sketch generator (noise + rules), not the game's code. Heights are my guesses.", 16, fill=MID, halo=False)]
    s.append(f'<image x="{ox}" y="{oy}" width="{M}" height="{M}" href="data:image/png;base64,{shade_png(g, M)}"/>')
    s.append(f'<rect x="{ox}" y="{oy}" width="{M}" height="{M}" fill="none" stroke="#9aa4ab"/>')
    for lev, pts in contour_paths(g["X"], g["Y"], g["H"], np.arange(100, 1000, 100), tx):
        s.append(f'<polyline points="{pts}" fill="none" stroke="#4b545b" stroke-opacity="0.4" stroke-width="{1.4 if lev % 500 == 0 else 0.8}"/>')
    for _, pts in contour_paths(g["X"], g["Y"], g["H"], [FOG_TOP], tx):
        s.append(f'<polyline points="{pts}" fill="none" stroke="#ffffff" stroke-width="2.2" stroke-dasharray="1 4"/>')
    L = Labels(); bounds = (ox + 4, oy + 4, ox + M - 4, oy + M - 4)
    # cross-section line
    sdeg, sd, shs = best_section(g)
    t = math.radians(sdeg)
    a0 = tx(-2400 * math.cos(t), -2400 * math.sin(t)); a1 = tx(2400 * math.cos(t), 2400 * math.sin(t))
    s.append(f'<line x1="{a0[0]:.1f}" y1="{a0[1]:.1f}" x2="{a1[0]:.1f}" y2="{a1[1]:.1f}" stroke="{INK}" stroke-width="1.4" stroke-dasharray="12 6"/>')
    amarks = []
    for (x, y), nm in ((a0, "A"), (a1, "A'")):
        amarks.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="13" fill="{PAPER}" stroke="{INK}" stroke-width="1.5"/>')
        amarks.append(text(x, y + 6, nm, 16, anchor="middle", weight="700", halo=False))
        L.block_pt(x, y, 22)
    d = np.linspace(-2400, 2400, 40)
    for v in d:
        L.block_pt(*tx(v * math.cos(t), v * math.sin(t)), 3)
    # routes
    def poly(xy, f):
        return " ".join(f"{f(*q)[0]:.1f},{f(*q)[1]:.1f}" for q in xy)
    for Lm, ang, p in fr:
        pts = poly(path_xy(g, p), tx)
        s.append(f'<polyline points="{pts}" fill="none" stroke="#ffffff" stroke-width="9" stroke-opacity="0.75" stroke-linejoin="round" stroke-linecap="round"/>')
        s.append(f'<polyline points="{pts}" fill="none" stroke="{FLATC}" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"/>')
        for q in path_xy(g, p)[::3]:
            L.block_pt(*tx(*q), 6)
    for e, ang, p, steep, top, ln in cr:
        pts = poly(path_xy(g, p), tx)
        s.append(f'<polyline points="{pts}" fill="none" stroke="#ffffff" stroke-width="7" stroke-opacity="0.65" stroke-linejoin="round"/>')
        s.append(f'<polyline points="{pts}" fill="none" stroke="{CLIMBC}" stroke-width="3" stroke-dasharray="9 5" stroke-linejoin="round"/>')
        for q in path_xy(g, p)[::3]:
            L.block_pt(*tx(*q), 5)
    cx, cy = tx(0, 0)
    s.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="9" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
    L.block_pt(cx, cy, 11)
    marks = []
    for e, ang, p, steep, top, ln in cr:
        x, y = tx(g["X"][e], g["Y"][e])
        marks.append(f'<path d="M{x - 10:.1f},{y + 8:.1f} L{x:.1f},{y - 10:.1f} L{x + 10:.1f},{y + 8:.1f} Z" fill="#ffffff" stroke="{INK}" stroke-width="2"/>')
        L.block_pt(x, y, 12)
    for px, py, ph in ps:
        x, y = tx(px, py)
        marks.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="6" fill="#ffffff" stroke="{INK}" stroke-width="2"/>')
        L.block_pt(x, y, 8)
    s.extend(marks)
    s.extend(amarks)
    lab = []
    lab.append(L.place(cx, cy, "start: middle, low", 16, bounds, fill=FIRE_D, weight="700",
                       cands=[(14, -12), (14, 26), (-170, -12), (-170, 26), (-80, -20), (-80, 36)]))
    for e, ang, p, steep, top, ln in cr:
        x, y = tx(g["X"][e], g["Y"][e])
        two = [f"climb to +{top:.0f} m (max {steep:.0f}°)", "long view over the fog"]
        w = max(L.size(z, 15)[0] for z in two)
        best = None
        for dx, dy in [(16, -4), (-16 - w, -4), (-w / 2, -40), (-w / 2, 34), (16, 26), (-16 - w, 26)]:
            b = (x + dx, y + dy - 14, x + dx + w, y + dy + 22)
            pen = L.hits(b) * 10 + (100 if (b[0] < bounds[0] or b[2] > bounds[2] or b[1] < bounds[1] or b[3] > bounds[3]) else 0)
            if best is None or pen < best[0]:
                best = (pen, dx, dy, b)
        _, dx, dy, b = best; L.block(*b)
        lab.append(text(x + dx, y + dy, two[0], 15, weight="700"))
        lab.append(text(x + dx, y + dy + 19, two[1], 15, fill=MID))
    for Lm, ang, p in fr:
        xy = path_xy(g, p); q = xy[int(len(xy) * 0.62)]
        x, y = tx(*q)
        lab.append(L.place(x, y, f"flat for {Lm / 1000:.1f} km", 15, bounds, fill="#2f4d63", weight="700"))
    for px, py, ph in ps:
        x, y = tx(px, py)
        lab.append(L.place(x, y, f"pass +{ph:.0f} m", 15, bounds, fill=INK))
    # landform names from the fields
    R = g["R"]
    named = []
    def name_at(mask_score, label, n, mind, fill, rmin=0, rmax=2350):
        sc = np.where((R > rmin) & (R < rmax), mask_score, -1)
        got = 0
        order = np.argsort(sc, axis=None)[::-1]
        for idx in order[:4000]:
            i, j = np.unravel_index(idx, sc.shape)
            if sc[i, j] <= 0:
                break
            x0, y0 = g["X"][i, j], g["Y"][i, j]
            if any(math.hypot(x0 - a, y0 - b) < mind for a, b in named):
                continue
            x, y = tx(x0, y0)
            t_ = L.place(x, y, label, 15, bounds, fill=fill, weight="700", must=False,
                         cands=[(-L.size(label, 15)[0] / 2, 5), (-L.size(label, 15)[0] / 2, 26), (-L.size(label, 15)[0] / 2, -16), (8, 5), (-8 - L.size(label, 15)[0], 5)])
            if t_ is None:
                continue
            named.append((x0, y0)); lab.append(t_)
            got += 1
            if got >= n:
                break
    name_at(g["tundra"] - 0.95, "wide flat tundra", 2, 1400, "#55513f", 900)
    name_at(np.where(g["Hm"] > 250, g["Hm"], 0), "big range", 3, 1300, INK, 1400)
    name_at(np.where((g["Hm"] > 25) & (g["Hm"] < 160), g["Hm"], 0), "low hills", 2, 900, INK, 400, 1300)
    for lx, ly in g["lakes"]:
        x, y = tx(lx, ly)
        lab.append(L.place(x, y, "frozen lake", 15, bounds, fill="#2f4d63"))
    s.extend(lab)
    bx, by = ox + 16, oy + M - 18
    s.append(f'<rect x="{bx - 8}" y="{by - 22}" width="{1000 * k + 170:.0f}" height="34" fill="{PAPER}" fill-opacity="0.9" rx="3"/>')
    s.append(f'<path d="M{bx},{by} L{bx + 1000 * k:.1f},{by}" stroke="{INK}" stroke-width="3"/>')
    s.append(text(bx + 1000 * k + 8, by + 5, "1 km = 14 min walk", 15, halo=False))
    # ---- small second seed
    s.append(text(sx, sy - 14, "Seed 2 (small): same rule, other land", 18, weight="700", halo=False))
    s.append(f'<image x="{sx}" y="{sy}" width="{SW}" height="{SW}" href="data:image/png;base64,{shade_png(g2, SW)}"/>')
    s.append(f'<rect x="{sx}" y="{sy}" width="{SW}" height="{SW}" fill="none" stroke="#9aa4ab"/>')
    for lev, pts in contour_paths(g2["X"], g2["Y"], g2["H"], np.arange(100, 1000, 100), tx2):
        s.append(f'<polyline points="{pts}" fill="none" stroke="#4b545b" stroke-opacity="0.35" stroke-width="0.7"/>')
    for Lm, ang, p in fr2:
        pts = poly(path_xy(g2, p), tx2)
        s.append(f'<polyline points="{pts}" fill="none" stroke="#ffffff" stroke-width="6" stroke-opacity="0.75"/>')
        s.append(f'<polyline points="{pts}" fill="none" stroke="{FLATC}" stroke-width="3.5" stroke-linecap="round"/>')
    for e, ang, p, steep, top, ln in cr2:
        pts = poly(path_xy(g2, p), tx2)
        s.append(f'<polyline points="{pts}" fill="none" stroke="{CLIMBC}" stroke-width="2.2" stroke-dasharray="7 4"/>')
        x, y = tx2(g2["X"][e], g2["Y"][e])
        s.append(f'<path d="M{x - 7:.1f},{y + 5:.1f} L{x:.1f},{y - 7:.1f} L{x + 7:.1f},{y + 5:.1f} Z" fill="#fff" stroke="{INK}" stroke-width="1.6"/>')
    c2 = tx2(0, 0)
    s.append(f'<circle cx="{c2[0]:.1f}" cy="{c2[1]:.1f}" r="6" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
    s.append(text(sx, sy + SW + 22, f"{len(fr2)} flat ways out, {len(cr2)} climb{'s' if len(cr2) != 1 else ''}; highest point +{g2['H'].max():.0f} m", 15, fill=MID, halo=False))
    # legend
    ly = sy + SW + 66
    s.append(text(sx, ly, "Key", 18, weight="700", halo=False))
    items = [
        (f'<line x1="{sx}" y1="@y" x2="{sx + 34}" y2="@y" stroke="{FLATC}" stroke-width="5"/>', "nearly flat way (under 8 % slope, ~4.5°)"),
        (f'<line x1="{sx}" y1="@y" x2="{sx + 34}" y2="@y" stroke="{CLIMBC}" stroke-width="3" stroke-dasharray="9 5"/>', "a climb you choose (under 28° on the way)"),
        (f'<path d="M{sx + 7},@y8 L{sx + 17},@ym10 L{sx + 27},@y8 Z" fill="#fff" stroke="{INK}" stroke-width="2"/>', "top with a long view over the fog"),
        (f'<circle cx="{sx + 17}" cy="@y" r="6" fill="#fff" stroke="{INK}" stroke-width="2"/>', "pass (the low way over a range)"),
        (f'<line x1="{sx}" y1="@y" x2="{sx + 34}" y2="@y" stroke="#fff" stroke-width="2.5" stroke-dasharray="1 4"/><line x1="{sx}" y1="@y" x2="{sx + 34}" y2="@y" stroke="#9aa4ab" stroke-width="0.5"/>', f"top of the low fog, +{FOG_TOP:.0f} m (guess)"),
        (f'<rect x="{sx + 4}" y="@ym7" width="26" height="14" fill="#c6d4de" stroke="{WATER_D}"/>', "frozen lake"),
        (f'<rect x="{sx + 4}" y="@ym7" width="26" height="14" fill="#e6e4dc" stroke="#b9b6aa"/>', "wide flat tundra"),
        (f'<rect x="{sx + 4}" y="@ym7" width="26" height="14" fill="#6f767b"/>', "steeper than 30° (no fair walk)"),
        (f'<circle cx="{sx + 17}" cy="@y" r="8" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>', "start"),
    ]
    for i, (sym, lb) in enumerate(items):
        y = ly + 30 + i * 28
        s.append(sym.replace("@ym10", str(y - 10)).replace("@ym7", str(y - 7)).replace("@y8", str(y + 8)).replace("@y", str(y)))
        s.append(text(sx + 46, y + 5, lb, 15, halo=False))
    # ---- cross-section
    global RING1
    RING1 = float(np.median(g["H"][(g["R"] > 950) & (g["R"] < 1050)]))
    pw, px0 = M, ox
    hmin = min(-20.0, shs.min() - 10); hmax = max(200.0, shs.max() * 1.12 + 20)
    vy = lambda h: prof_y + prof_h - (h - hmin) / (hmax - hmin) * prof_h
    vx = lambda dd: px0 + (dd + 2400) / 4800 * pw
    stretch = (prof_h / (hmax - hmin)) / (pw / 4800)
    s.append(text(ox, prof_y - 24, f"Cross-section A to A' through the start ({compass(sdeg + 180)} to {compass(sdeg)}). Heights stretched x{stretch:.0f}.", 18, weight="700", halo=False))
    s.append(f'<rect x="{px0}" y="{prof_y}" width="{pw}" height="{prof_h}" fill="{PAPER}" stroke="#c3cad0"/>')
    poly_ = " ".join(f"{vx(a):.1f},{vy(h):.1f}" for a, h in zip(sd, shs))
    s.append(f'<polygon points="{vx(-2400):.1f},{prof_y + prof_h} {poly_} {vx(2400):.1f},{prof_y + prof_h}" fill="#a9b1b7" stroke="{INK}" stroke-width="1.6"/>')
    s.append(f'<rect x="{px0}" y="{vy(FOG_TOP):.1f}" width="{pw}" height="{prof_y + prof_h - vy(FOG_TOP):.1f}" fill="#ffffff" fill-opacity="0.55"/>')
    s.append(f'<line x1="{px0}" y1="{vy(FOG_TOP):.1f}" x2="{px0 + pw}" y2="{vy(FOG_TOP):.1f}" stroke="{MID}" stroke-dasharray="4 4"/>')
    for hv in range(0, int(hmax) + 1, 100):
        yv = vy(hv)
        s.append(f'<line x1="{px0}" y1="{yv:.1f}" x2="{px0 + pw}" y2="{yv:.1f}" stroke="#d5dadd" stroke-width="0.8"/>')
        s.append(text(px0 + pw + 6, yv + 5, f"{hv} m", 15, fill=MID, halo=False))
    for xv in range(-2000, 2001, 1000):
        s.append(f'<line x1="{vx(xv):.1f}" y1="{prof_y + prof_h}" x2="{vx(xv):.1f}" y2="{prof_y + prof_h + 6}" stroke="{INK}"/>')
        s.append(text(vx(xv), prof_y + prof_h + 24, (f"{xv / 1000:+.0f} km" if xv else "start"), 15, anchor="middle", halo=False))
    s.append(f'<circle cx="{vx(0):.1f}" cy="{vy(shs[len(shs) // 2]):.1f}" r="7" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
    s.append(text(px0 + 12, prof_y + 22, "A", 16, weight="700", halo=False))
    s.append(text(px0 + pw - 12, prof_y + 22, "A'", 16, weight="700", anchor="end", halo=False))
    # mark highest points either side + fog note
    PL = Labels()
    PL.block(px0, prof_y, px0 + 30, prof_y + 30); PL.block(px0 + pw - 30, prof_y, px0 + pw, prof_y + 30)
    for side in (sd < 0, sd > 0):
        idx = np.where(side)[0]; i = idx[np.argmax(shs[idx])]
        if shs[i] > FOG_TOP + 30:
            s.append(PL.place(vx(sd[i]), vy(shs[i]), f"+{shs[i]:.0f} m: above the fog", 15, cands=[(-90, -10), (-180, -10), (0, -10)], weight="700"))
        else:
            s.append(PL.place(vx(sd[i]), vy(shs[i]), f"+{shs[i]:.0f} m", 15, cands=[(-20, -10), (-60, -10)], weight="700"))
    s.append(PL.place(vx(0), vy(FOG_TOP), f"low fog fills the valleys up to about +{FOG_TOP:.0f} m (guess)", 15,
                      cands=[(-215, -10), (-215, 22)], fill=MID))
    # rule list
    ry = prof_y + prof_h + 66
    rules2 = [
        "THE RULE (start values; all heights are my guesses):",
        f"1. Start in the middle, on the lowest ground near by, but only gently: about {RING1:.0f} m below the land 1 km out.",
        "2. Hills near the start are small (tens of metres); ranges grow with distance: up to +300 to +700 m about 2 km out.",
        "3. Ranges are long broken bands that run one main way, with passes; between them lie valleys and wide flat tundra.",
        "4. So some ways out stay nearly flat for 2-3 km (valley floors, tundra, frozen lakes) and the land never just climbs.",
        "5. A climb is a choice next to a flat way round; its walkable line stays under 28° (30° is the fair limit).",
        "6. Tops above the low fog give the long view: the reward for choosing the climb.",
    ]
    for i, r in enumerate(rules2):
        s.append(text(ox, ry + i * 24, r, 17 if i == 0 else 15, weight="700" if i == 0 else "400", halo=False))
    s.append("</svg>")
    info = dict(flat=[(round(L_), round(math.degrees(a))) for L_, a, _ in fr],
                climbs=[(round(t_), round(m_), round(l_)) for _, _, _, m_, t_, l_ in cr],
                passes=[round(h) for _, _, h in ps], section=(sdeg, round(shs.min()), round(shs.max())),
                hmax=round(g["H"].max()), lakes=len(g["lakes"]), stretch=round(stretch),
                within1km=round(float(g["H"][g["R"] < 1000].min())), ring1km=round(float(np.median(g["H"][(g["R"] > 950) & (g["R"] < 1050)]))))
    print(info)
    return "\n".join(s), W, H_, info


LAND_SEEDS = (5, 29)



def render_png(svg_path, png_path, W, H):
    wrap = svg_path.replace(".svg", "_wrap.html")
    with open(wrap, "w", encoding="utf-8") as f:
        f.write(f'<html><body style="margin:0;overflow:hidden"><img src="{os.path.basename(svg_path)}" width="{W}" height="{H}"></body></html>')
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", f"--window-size={W},{H}",
                    f"--screenshot={png_path}", "file:///" + wrap.replace("\\", "/")], check=True,
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=120)
    os.remove(wrap)


PAGE_HEAD = """<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>Land rules v01</title>
<style>
  body { margin: 0; background: #e9ecee; color: #2b3136; font-family: "Segoe UI", Arial, sans-serif; }
  .wrap { max-width: 1540px; margin: 0 auto; padding: 18px 14px 40px; }
  h1 { font-size: 24px; margin: 0 0 4px; }
  h2 { font-size: 19px; margin: 28px 0 8px; }
  .sub { font-size: 16px; color: #5a646c; margin: 0 0 12px; }
  svg { width: 100%; height: auto; display: block; border: 1px solid #c3cad0; border-radius: 6px; }
  table { border-collapse: collapse; width: 100%; font-size: 15px; }
  th, td { text-align: left; padding: 6px 8px; border-bottom: 1px solid #cfd5da; vertical-align: top; }
  th { background: #dde2e6; }
  li { font-size: 15px; margin-bottom: 5px; }
</style>
</head>
<body>
<div class="wrap">
<h1>Land rules v01: the beat as a generation rule, and the wider land</h1>
<p class="sub">Level Designer, Mon 14 Dec 2026, job LAND-RULES-1. Pictures only: rules for procedural generation, not a hand-made layout. Made by <code>tools/level/ld_land_rules_v01.py</code> (a sketch generator, not the game's code).</p>
"""

PAGE_NOTES = """
<h2>What follows from his words, and what is my guess</h2>
<table>
<tr><th style="width:50%">From his words (or the Lead's fixed numbers)</th><th>My guess (start values, to tune)</th></tr>
<tr><td>The beat is a RULE between all places, not a ring; things are scattered all round.</td><td>The rule as "every place 22-28 m from its nearest place" (the Lead's start value), grown outward from the spawn.</td></tr>
<tr><td>Important things sit further from other places, after an empty stretch ("should I push on").</td><td>50-65 m of empty ground round them; 90-140 m from spawn so they need a second fire (from sketch v01).</td></tr>
<tr><td>Big trees as PATCHES round the ring so every direction reaches some; thin trees too.</td><td>Patches 40-55 m out, never more than 70° apart; 6-9 m patches; thin trees 5 m apart, thickest 8-28 m.</td></tr>
<tr><td>A big pond inside the 38 m sight, known at once; "all of the snow is going down".</td><td>The pond is the lowest point and the spawn is beside it (15-21 m away, 13-16 m long); the ground tilts gently to it.</td></tr>
<tr><td>Sight 38 m, warm bar 70 m, walk 1.16 m/s, snags 8-28 m, big trees 40-52 m, world 5 km, start in the middle and low.</td><td>All used as given.</td></tr>
<tr><td>Up and down, not a constant climb; low hills near, bigger mountains further; ranges, valleys, passes; a lot of flat tundra; climbing a range is a choice.</td><td>All heights: about +40 m 1 km out, ranges to +300..+700 m about 2 km out; passes about +120..+250 m; ranges run one main way; "nearly flat" = under 8 % over every 100 m.</td></tr>
<tr><td>(Lead's idea, not approved) height gives a longer view.</td><td>A low fog filling the valleys up to about +60 m, so tops above it see far. The fog height is pure guess.</td></tr>
</table>

<h2>Things to look at before the director sees it</h2>
<ul>
<li><b>The beat makes a lot of places.</b> At 22-28 m, a 300 m square holds about 115 places. Either that is the real content load (every 20 s of walk shows something), or many "places" are small (a stump, a rock, a dead bush) and only some are real finds. Worth a call before anyone builds the generator.</li>
<li><b>The home basin</b> (approved: irregular rim 80-300 m) is not drawn in picture 1. Picture 1 shows only the spacing rule; the basin rim, cliffs and ways out still come from the landform layer.</li>
<li><b>Flat ways in picture 2 come from a path search</b> (least climbing). In this seed four flat ways leave the start in four directions and run 3.3-3.6 km. With fewer tundra fields, a seed could have only one or two; a rule of "at least two flat ways out" would catch that (my guess).</li>
<li><b>Climbs</b> are the easiest line to the highest point you can reach under 28°. The steepest 60 m on each is 21-26°, inside the 30° fair limit. Most of a big range is steeper than 30° (dark grey): that is real, and it makes the passes and shoulders matter.</li>
<li>Heights in picture 2 are a sketch. The game's terrain (wedge landforms, step 1c) would make its own; these pictures only show what the rule asks for.</li>
</ul>
</div>
</body>
</html>
"""


def write_page(svgs):
    html = PAGE_HEAD
    html += "<h2>Picture 1: the starter area, 300 m across, three seeds</h2>\n" + svgs["1"] + "\n"
    html += "<h2>Picture 2: the wider land, 5 km across</h2>\n" + svgs["2"] + "\n"
    html += PAGE_NOTES
    with open(os.path.join(OUT, "land_rules_v01.html"), "w", encoding="utf-8") as f:
        f.write(html)


def main():
    os.makedirs(OUT, exist_ok=True)
    res = {"1": picture1(), "2": picture2()}
    names = {"1": "land_rules_p1_starter_v01", "2": "land_rules_p2_land_v01"}
    svgs = {}
    for key, r in res.items():
        svg, W, H = r[:3]
        sp = os.path.join(OUT, names[key] + ".svg")
        with open(sp, "w", encoding="utf-8") as f:
            f.write(svg)
        render_png(sp, os.path.join(OUT, names[key] + ".png"), W, H)
        os.remove(sp)
        svgs[key] = svg.replace(f'width="{W}" height="{H}"', "", 1)
        print("wrote", names[key] + ".png")
    write_page(svgs)
    print("wrote land_rules_v01.html")


if __name__ == "__main__":
    main()
