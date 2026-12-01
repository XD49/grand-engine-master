# art-ps2-try round 2 (board round 8, Revise). Art, 2026-12-01. Director (via the Lead): dirt must follow the architecture
# (where water falls and flows), course lines must continue into the door, every added element needs its own depth and grime.
# Same SE corner of engine v1 at 1.5x as v13, plus a door close-up.
# What changed from v13 (make_ps2_bigtex.py):
#   1. every sheet element writes a HEIGHT map -> per-element bevel light, cavity AO and a short cast shadow (no extra polygons)
#   2. grime is EMITTED by the elements: water streaks from the cornice and every ledge, rust from iron clamps/bands/hinges,
#      soot from vents and the exhaust laps; streaks stop on the next ledge top and collect there; damp pools at the plinth.
#   3. masonry courses are laid around doors and plates: the door top sits on a course line, jamb stones share the courses.
#   4. the 3D dirt bake keeps only contact shadow, splash band and worn edges (the global noise streaks are switched off).
#   5. script = firing-order marks (dots in groups 1-3-4-2 and notches), not made-up runes (draft; the GM confirms the list).
# Run: blender -b --factory-startup --python tools/blender/make_ps2_bigtex_r2.py
import bpy, math, os, sys
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_bigtex as BT
G4, T, S, V = BT.G4, BT.T, BT.S, BT.V
VER = "v15"
T.VER = VER; T.TEX = os.path.join(S.OUT, "tex", VER); os.makedirs(T.TEX, exist_ok=True)
OUTR = BT.OUTR
STEP_H = 2.6 * BT.SC
# grime knobs (round 2 = these defaults; round 3 "more grime, same method" raises them in make_ps2_bigtex_r3.py)
GAIN, DENS, LEN, OPAC, JOINT = 1.0, 0.0, 1.0, 0.85, 0.0                                  # riser height in metres (tier spacing 2.6 local)

# ---------------- helpers ----------------
def blur(a, r):
    if r <= 0: return a
    k = 2 * r + 1; p = np.pad(a, r, mode="edge")
    c = np.cumsum(p, 0); c = np.vstack([np.zeros((1, c.shape[1])), c]); p = (c[k:] - c[:-k]) / k
    c = np.cumsum(p, 1); c = np.hstack([np.zeros((c.shape[0], 1)), c]); return (c[:, k:] - c[:, :-k]) / k

def noise1(n, step, rng):
    pts = rng.random(n // step + 2); x = np.arange(n) / step
    i = x.astype(int); f = x - i; f = f * f * (3 - 2 * f); return pts[i] * (1 - f) + pts[i + 1] * f

GRIME = {"burn": ("lerp", (0.30, 0.34, 0.46)), "water": ("mul", (0.50, 0.53, 0.50)), "damp": ("mul", (0.55, 0.62, 0.50)),
         "coolant": ("lerp", (0.52, 0.68, 0.56)), "salt": ("lerp", (0.88, 0.88, 0.83)),
         "rust": ("lerp", (0.46, 0.22, 0.09)), "soot": ("lerp", (0.07, 0.065, 0.06))}

class Sheet2:
    """albedo + height + per-kind grime; arrays top row first, 128 px = 1 m; heights in px"""
    def __init__(s, stone, iron, seed):
        s.c = stone.copy(); s.ir = iron; s.H, s.W = stone.shape[:2]
        s.h = np.zeros((s.H, s.W)); s.tone = np.ones((s.H, s.W)); s.iron = np.zeros((s.H, s.W), bool)
        s.g = {k: np.zeros((s.H, s.W)) for k in GRIME}; s.rng = np.random.default_rng(seed); s.joints = []
    def _r(s, x0, y0, x1, y1): return slice(max(0, y0), max(0, min(s.H, y1))), slice(max(0, x0), max(0, min(s.W, x1)))
    def block(s, x0, y0, x1, y1, ht=0.0, mortar=2):
        ys, xs = s._r(x0, y0, x1, y1); s.h[ys, xs] = ht; s.tone[ys, xs] = s.rng.uniform(0.9, 1.07)
        ys, xs = s._r(x0, y0, x1, y0 + mortar); s.h[ys, xs] = ht - 1.6
        ys, xs = s._r(x0, y0, x0 + mortar, y1); s.h[ys, xs] = ht - 1.6
        if 0 < x0 < s.W: s.joints.append((x0, y0, y1))
    def plate(s, x0, y0, x1, y1, ht=1.5):                          # iron element
        ys, xs = s._r(x0, y0, x1, y1); s.c[ys, xs] = s.ir[ys, xs]; s.h[ys, xs] = ht; s.iron[ys, xs] = True; s.tone[ys, xs] = 1.0
    def raise_(s, x0, y0, x1, y1, d):
        ys, xs = s._r(x0, y0, x1, y1); s.h[ys, xs] += d
    def set_h(s, x0, y0, x1, y1, ht):
        ys, xs = s._r(x0, y0, x1, y1); s.h[ys, xs] = ht
    def rivet(s, x, y):
        s.raise_(x - 1, y - 1, x + 2, y + 2, 1.0); s.raise_(x, y, x + 1, y + 1, 0.6)
    def dot(s, x, y, r=2):
        s.raise_(x - r, y - r, x + r, y + r, -1.8)
    def metal(s, mask, src, ht):                                   # paste a metal (iron or bronze grain) through a mask
        s.c[mask] = src[mask]; s.h[mask] = ht; s.iron[mask] = True; s.tone[mask] = 1.0
    def disc(s, cx, cy, r0, r1=None):
        yy, xx = np.mgrid[0:s.H, 0:s.W]; d = np.hypot(xx - cx, yy - cy); a = np.arctan2(yy - cy, xx - cx)
        return ((d < r0) if r1 is None else ((d >= r0) & (d < r1))), d, a
    def rise(s, x0, x1, y, kind, amt, L, density=0.6, step=4):
        """soot going UP from a hot opening (heat rises)"""
        x0, x1 = max(0, x0), min(s.W, x1); nz = noise1(x1 - x0, step, s.rng); nz2 = noise1(x1 - x0, 3, s.rng)
        for i, x in enumerate(range(x0, x1)):
            dn = min(0.95, density + DENS); w = amt * GAIN * max(0.0, (nz[i] - (1 - dn)) / dn) ** 1.2
            if w <= 0.01: continue
            Lx = int(L * LEN * (0.5 + 0.7 * nz2[i])); ya = max(0, y - Lx)
            t = np.arange(y - ya)[::-1] / max(1, Lx); s.g[kind][ya:y, x] += w * (1 - t) ** 0.8
    def plus_mark(s, cx, cy, arm, w, filled_side, ht=-2.0):
        """the plus (the Grand Engine), carved; the arm of this side is filled (sunk deeper, darker)"""
        s.set_h(cx - w // 2, cy - arm, cx + w // 2, cy + arm, ht); s.set_h(cx - arm, cy - w // 2, cx + arm, cy + w // 2, ht)
        x0, y0, x1, y1 = {"S": (cx - w // 2, cy, cx + w // 2, cy + arm), "N": (cx - w // 2, cy - arm, cx + w // 2, cy),
                          "E": (cx, cy - w // 2, cx + arm, cy + w // 2), "W": (cx - arm, cy - w // 2, cx, cy + w // 2)}[filled_side]
        s.set_h(x0, y0, x1, y1, ht - 1.5); ys, xs = s._r(x0, y0, x1, y1); s.tone[ys, xs] *= 0.55
    def drip(s, x0, x1, y, kind, amt, L, density=0.5, step=6):
        """water/rust/soot leaving the bottom edge of an element at row y and running down; stops on the next ledge top"""
        x0, x1 = max(0, x0), min(s.W, x1)
        if x1 <= x0 or y >= s.H: return
        nz = noise1(x1 - x0, step, s.rng); nz2 = noise1(x1 - x0, 3, s.rng)
        for i, x in enumerate(range(x0, x1)):
            dn = min(0.95, density + DENS); w = amt * GAIN * max(0.0, (nz[i] - (1 - dn)) / dn) ** 1.5
            if w <= 0.01: continue
            Lx = int(L * LEN * (0.45 + 0.8 * nz2[i])); y1 = min(s.H, y + Lx)
            col = s.h[y:y1, x]; base = np.percentile(col[:16], 75)    # mortar joints don't stop it; a ledge top does
            up = col > base + 0.9; up[:3] = False
            stop = int(np.argmax(up)) if up.any() else len(col)
            t = np.arange(stop) / max(1, Lx); s.g[kind][y:y + stop, x] += w * (1 - t) ** 0.8
            if stop < len(col): s.g[kind][y + stop - 2:y + stop + 1, x] += w * 0.6
    def pool(s, y0, y1, kind, amt, rag=20):
        """damp rising from a ledge or the ground: ragged top, strongest at the bottom"""
        rag = int(rag * LEN); y0 = int(y1 - (y1 - y0) * LEN); amt = amt * GAIN
        top = (y0 + noise1(s.W, 10, s.rng) * rag).astype(int)
        for x in range(s.W):
            if top[x] < y1: s.g[kind][top[x]:y1, x] += amt * np.linspace(0.25, 1.0, y1 - top[x])
    def done(s, seed):
        hb = blur(s.h, 1); gy, gx = np.gradient(hb)
        n = np.dstack([-gx * 0.9, -gy * 0.9, np.ones_like(hb)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
        L = np.array([-0.35, -0.75, 0.56]); L /= np.linalg.norm(L)
        shade = np.clip((n @ L) / L[2] * 1.0, 0.35, 1.7)
        ao = np.clip((blur(s.h, 6) - s.h) * 0.07, 0, 0.45)
        sh = np.zeros_like(s.h)
        for d in range(1, 6):                                    # short cast shadow down-right of anything that projects
            sft = np.roll(np.roll(s.h, d, 0), d // 2, 1); sft[:d] = s.h[:d]
            sh = np.maximum(sh, np.clip(sft - s.h - d * 0.45, 0, 1))
        col = s.c * (s.tone * shade * (1 - ao) * (1 - 0.5 * sh))[..., None]
        wear_n = s.rng.random(s.h.shape)                         # worn arrises: bare iron on iron edges, chipped stone lips
        edge = np.hypot(gx, gy) > 0.5
        bare = edge & s.iron & (wear_n > 0.45); col[bare] = col[bare] * 0.4 + np.array([0.62, 0.6, 0.57]) * 0.6
        chip = edge & ~s.iron & (gy < -0.3) & (wear_n > 0.8); col[chip] *= 1.18
        for k, (mode, tint) in GRIME.items():
            a = np.clip(blur(s.g[k], 1), 0, 1)[..., None] * OPAC; tint = np.array(tint)
            col = col * (1 - a + a * tint) if mode == "mul" else col * (1 - a) + tint * a
        return T.reduce16(np.clip(col, 0, 1), seed)

def masonry(s, y0, y1, heights, lengths, keep=(), off_max=96):
    """courses from y0 down to y1; blocks are cut at the edges of keep-out rects (doors, plates), so joints line up with them"""
    y, row, rows = y0, 0, []
    while y < y1:
        ch = heights[row % len(heights)]; ch = min(ch, y1 - y)
        edges = sorted({0, s.W} | {e for (kx0, ky0, kx1, ky1) in keep if ky0 < y + ch and ky1 > y for e in (kx0, kx1)})
        for a, b in zip(edges[:-1], edges[1:]):
            if any(kx0 <= a and b <= kx1 and ky0 < y + ch and ky1 > y for (kx0, ky0, kx1, ky1) in keep): continue
            x = a - (int(s.rng.integers(0, off_max)) if a == 0 else 0)
            while x < b:
                Lb = int(s.rng.choice(lengths)); e = min(x + Lb, b)
                if b - e < 24: e = b                              # no slivers next to a frame
                s.block(max(x, a), y, e, y + ch); x = e
        rows.append((y, y + ch)); y += ch; row += 1
    return rows

def script_band(s, x0, x1, y, h=24, big=False):
    """the 1-3-4-2 dot row (the prayer): dot groups stacked 1, 3, 4, 2, a notch after each verse, tick lines above and below"""
    s.raise_(x0, y - 4, x1, y - 2, -1.2); s.raise_(x0, y + h + 2, x1, y + h + 4, -1.2)
    r = 4 if big else 2; dx = 22 if big else 10; dy = (h - 2 * r - 2) / 3
    x = x0 + dx // 2; i = 0
    while x < x1 - dx // 2:
        n = (1, 3, 4, 2)[i % 4]
        for k in range(n): s.dot(x, int(y + r + 1 + (k + (4 - n) / 2) * dy), r)
        x += dx
        if i % 4 == 3: s.raise_(x - dx // 2 + 2, y, x - dx // 2 + 4, y + h, -2.0); x += dx // 2
        i += 1

def valve_band(s, x0, x1, y, h, open_):
    """step 1 intake = open-valve marks (a dot over an open notch); step 2 compression = closed-valve marks (dot over a bar)"""
    s.raise_(x0, y - 4, x1, y - 2, -1.2); s.raise_(x0, y + h + 2, x1, y + h + 4, -1.2)
    for x in range(x0 + 12, x1 - 12, 32):
        s.dot(x, y + 6, 3)
        if open_:
            s.set_h(x - 8, y + 13, x - 5, y + h - 2, -1.8); s.set_h(x + 5, y + 13, x + 8, y + h - 2, -1.8)
            s.set_h(x - 8, y + h - 4, x + 8, y + h - 1, -1.8)
        else: s.set_h(x - 9, y + 15, x + 9, y + 19, -1.8)

def tick_edge(s, y):
    """the step edge as a dial: a tick every 16 px (12.5 cm), a long tick every 4th"""
    for i, x in enumerate(range(0, s.W, 16)): s.set_h(x, y, x + 2, y + (9 if i % 4 == 0 else 5), -1.8)

STROKES = {1: ("intake", 64), 2: ("compression", 52), 3: ("power", 46), 4: ("exhaust", 40)}   # courses get tighter going up

def step_sheet(stone, iron, k, seed=3):
    """riser k (1..4) = one stroke. Cornice with the step's band and a tick edge, ashlar courses (tighter each step up),
    plinth with a dot every 4th block. Water off the cornice, rust under clamps (step 3), coolant + salt from drains (step 1),
    soot rising from the vent slots (step 4)"""
    s = Sheet2(stone, iron, seed + k); W, H = s.W, s.H
    cor = 52
    s.block(0, 0, W, cor, 3.0, 0); s.set_h(0, cor - 6, W, cor, 4.0); tick_edge(s, 0)
    if k == 1: valve_band(s, 4, W - 4, 14, 26, True)
    elif k == 2: valve_band(s, 4, W - 4, 14, 26, False)
    elif k == 4: script_band(s, 4, W - 4, 14, 24)
    plinth = H - 56; ch = STROKES[k][1]
    y0 = cor
    if k == 3:                                                       # the prayer, big, along the whole face
        s.block(0, cor, W, cor + 72, 1.0); script_band(s, 6, W - 6, cor + 14, 44, True); y0 = cor + 72
    keep = [(x, y0 + 30, x + 56, y0 + 62) for x in range(24, W, 128)] if k == 4 else []
    rows = masonry(s, y0, plinth, (ch,), (96, 128, 160, 192) if k < 3 else (80, 112, 144), keep)
    x = -32; nb = 0
    while x < W:                                                     # plinth blocks; a dot every 4th (the stroke count)
        s.block(x, plinth, x + 128, H, 2.0)
        if nb % 4 == 3: s.dot(x + 64, plinth + 26, 4)
        nb += 1; x += 128
    if k == 3:
        js = [j for j in s.joints if j[1] >= y0 and j[2] <= plinth]
        for idx in s.rng.permutation(len(js))[:6]:
            jx, j0, j1 = js[idx]
            cy = (j0 + j1) // 2 - 6; s.plate(jx - 14, cy, jx + 14, cy + 12, 1.6); s.rivet(jx - 8, cy + 5); s.rivet(jx + 7, cy + 5)
            s.drip(jx - 14, jx + 14, cy + 12, "rust", 1.1, 80, 0.7, 3)
    if k == 4:
        for (x0_, y0_, x1_, y1_) in keep:                             # vent slots: real dark openings, soot climbing up
            s.set_h(x0_, y0_, x1_, y1_, -5.0); ys, xs = s._r(x0_, y0_, x1_, y1_); s.tone[ys, xs] = 0.25
            s.rise(x0_ - 4, x1_ + 4, y0_, "soot", 1.0, 150, 0.75, 3)
    s.drip(0, W, cor, "water", 1.2, 240, 0.55, 5)                   # rain over the cornice
    if JOINT:                                                        # weathered bed joints: each course lip sheds a little water
        for (_, yb) in rows: s.drip(0, W, yb, "water", JOINT, 60, 0.35, 4)
    if k == 1:
        for vx in (88, 344):                                         # coolant drains: pale-green stain, white salt crust
            s.set_h(vx, plinth + 8, vx + 48, plinth + 26, -3.0)
            for bx in range(vx + 6, vx + 44, 10): s.plate(bx, plinth + 9, bx + 3, plinth + 25, -1.0)
            s.drip(vx - 6, vx + 54, plinth + 26, "salt", 1.0, 34, 0.75, 3)
            s.drip(vx + 4, vx + 44, plinth + 26, "coolant", 1.3, 40, 0.85, 3)
    s.pool(plinth - 6, plinth + 4, "water", 0.6, 8)
    s.pool(H - 40, H, "damp", 1.0, 22)
    return s.done(seed + k)

def tower_sheet(stone, iron, bronze, seed=5, side="S"):
    """4 m x 8 m tower face (bore tower, culture A): cast-iron liner bands on course lines; louvre under the cap with soot;
    the side's order mark (plus, this side's arm filled, its number in dots) set into two courses; the round seal-door
    (culture B: bronze toothed ring, 1-3-4-2 lock dots, plus at the centre) whose ring stones sit in the courses;
    heat-blued burn rays and cracks at the top (the Burnout blew out of the top)"""
    s = Sheet2(stone, iron, seed); W, H = s.W, s.H
    ch = 80
    lv = (W // 2 - 96, 40, W // 2 + 96, 120)
    gp = (W // 2 - 64, 320, W // 2 + 64, 480)
    rows = masonry(s, 0, H, (ch,), (128, 192, 256), [lv, gp], 120)   # courses run right up to the door ring
    for by in (160, 560):
        s.plate(0, by, W, by + 28, 2.2)
        for rx in range(16, W, 32): s.rivet(rx, by + 8); s.rivet(rx, by + 20)
        s.drip(0, W, by + 28, "rust", 0.9, 100, 0.6, 4); s.drip(0, W, by + 28, "water", 0.9, 160, 0.5, 5)
    s.plate(*lv, -2.5)
    for ly in range(lv[1] + 6, lv[3] - 4, 12): s.set_h(lv[0] + 4, ly, lv[2] - 4, ly + 5, 0.5)
    s.drip(lv[0], lv[2], lv[3], "soot", 0.9, 260, 0.75, 4)
    s.block(*gp, 1.2, 0); s.set_h(gp[0] + 6, gp[1] + 6, gp[2] - 6, gp[3] - 6, 0.6)
    s.plus_mark(W // 2, gp[1] + 66, 44, 18, side)
    n = {"S": 1, "E": 3, "N": 4, "W": 2}[side]
    for i in range(n): s.dot(int(W // 2 + (i - (n - 1) / 2) * 14), gp[3] - 22, 4)
    s.drip(gp[0], gp[2], gp[3], "water", 1.0, 140, 0.6, 5)
    cx, cy, r = W // 2, H - 118, 118
    vs, d, ang = s.disc(cx, cy, r, r + 40)                            # ring stones (voussoirs), 14 radial joints
    s.h[vs] = 1.2; s.tone[vs] = 0.97
    s.h[vs & (np.abs(((ang + np.pi) / (2 * np.pi) * 14) % 1 - 0.5) > 0.46)] = -0.4
    s.h[vs & (np.abs(d - (r + 40)) < 1.5)] = -0.4                    # the ring's outer joint against the courses
    teeth = (d >= r) & (d < r + 10) & (((ang + np.pi) / (2 * np.pi) * 48) % 1 < 0.55)
    ring = (d >= r - 14) & (d < r)
    s.metal(ring | teeth, bronze, 2.0)
    leaf = d < r - 14; s.metal(leaf, iron, -1.5)
    s.plus_mark(cx, cy, 52, 16, side, -2.6)
    for q in range(4):                                               # the lock: 1-3-4-2 dots at the four quarters of the ring
        a0 = q * np.pi / 2 - np.pi / 2; m = (1, 3, 4, 2)[q]
        for j in range(m):
            aa = a0 + (j - (m - 1) / 2) * 0.09; s.dot(int(cx + (r - 7) * np.cos(aa)), int(cy + (r - 7) * np.sin(aa)), 2)
    s.drip(cx - 40, cx + 40, cy - r - 40, "water", 1.0, 60, 0.6, 4)  # water off the ring crown
    s.drip(cx - r + 20, cx + r - 20, cy + 10, "rust", 0.7, 100, 0.5, 4)
    yy, xx = np.mgrid[0:H, 0:W]; a = np.arctan2(yy + 200.0, xx - W / 2.0); dd = np.hypot(yy + 200.0, xx - W / 2.0)
    s.g["burn"] += (np.sin(a * 23 + 1.3) * 0.5 + 0.5) ** 3 * np.clip(1 - (dd - 200) / 380, 0, 1) * 0.6
    for _ in range(7):                                               # cracks from the top edge
        x = float(s.rng.integers(20, W - 20)); y = 0
        for _ in range(int(s.rng.integers(60, 130))):
            s.set_h(int(x), y, int(x) + 2, y + 2, -2.2); y += 2; x += s.rng.normal(0, 1.1)
            if not 2 < x < W - 4: break
    if JOINT:
        for (_, yb) in rows: s.drip(0, W, yb, "water", JOINT, 60, 0.35, 4)
    s.pool(H - 48, H, "damp", 1.0, 26)
    return s.done(seed)

def steel_sheet(steel, seed=7):
    """the exhaust stack (cast iron, ancient): lapped rings, each lap a ledge that drips soot; heat-blued at the mouth"""
    s = Sheet2(steel, steel, seed); W, H = s.W, s.H; s.iron[:] = True
    for r, y in enumerate(range(0, H, 64)):
        off = 0 if r % 2 else 64
        for x in range(-off, W, 128):
            s.plate(x, y, x + 128, y + 64, 1.0 + 0.3 * (r % 2)); s.set_h(x, y + 58, x + 128, y + 64, 2.2)
            s.tone[s._r(x, y, x + 128, y + 64)] = s.rng.uniform(0.88, 1.1)
            for rx in range(x + 8, x + 124, 16): s.rivet(rx, y + 6)
        s.drip(0, W, y + 64, "soot", 0.65, 70, 0.55, 5)
    s.g["soot"][:40] += np.linspace(1.0, 0.0, 40)[:, None] * 0.7
    s.g["burn"][:120] += np.linspace(0.9, 0.0, 120)[:, None]
    return s.done(seed)

def sheets():
    stone_base = BT.hexc(S.R.PAL["stone"]); iron_base = BT.hexc("#77736E"); bronze_base = BT.hexc("#8C6A3C")
    st = BT.grain("stone", stone_base); ir = BT.grain("steel_lo", iron_base)
    out = {"step%d" % k: step_sheet(st, ir, k) for k in (1, 2, 3, 4)}
    out["tower"] = tower_sheet(BT.grain("stone", stone_base, 512, 1024), BT.grain("steel_lo", iron_base, 512, 1024),
                               BT.grain("scrap", bronze_base, 512, 1024))
    out["steel"] = steel_sheet(BT.grain("steel_lo", iron_base))
    for k, a in out.items():
        p = os.path.join(T.TEX, "SHEET_%s.png" % k)
        if os.path.exists(p): os.remove(p)                       # T.save never overwrites
        T.save(a, "SHEET_%s" % k)
    return {k: bpy.data.images.load(os.path.join(T.TEX, "SHEET_%s.png" % k), check_existing=True) for k in out}

def mask_group_r2():
    """round 4 bake mask with the global noise streaks off and a lighter splash band: the sheets carry the flow grime now"""
    ng = G4.mask_group()
    for n in ng.nodes:
        if n.type == "MATH" and n.operation == "MULTIPLY" and not n.inputs[1].is_linked:
            v = n.inputs[1].default_value
            if abs(v - 0.45) < 1e-6: n.inputs[1].default_value = 0.0
            elif abs(v - 0.55) < 1e-6: n.inputs[1].default_value = 0.3
    return ng

DW = (80.0, 8.0)                                     # door test wall: 4 m wide, 6 m tall, on open ground, facing south

def door_wall(img):
    """a free-standing test wall carrying the bottom 6 m of the tower sheet (seal-door, order mark), to show the door up close"""
    x0, y0 = DW
    o = S.R.obj("DoorWall", [S.R.p_box((x0, y0, 0), (x0 + 4.0, y0 + 0.8, 6.0))], "stone")
    m = bpy.data.materials.new("PH_DoorWallSheet"); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
    b.inputs["Roughness"].default_value = 0.85; nt.links.new(b.outputs[0], out.inputs[0])
    t = S.tex_node(nt, img, 1.0, 0); mp = t.inputs["Vector"].links[0].from_node
    mp.inputs["Scale"].default_value = (0.25, 0.25, 1 / 8.0); mp.inputs["Location"].default_value = (-x0 * 0.25, 0, 0)
    nt.links.new(t.outputs["Color"], b.inputs["Base Color"])
    o.data.materials.clear(); o.data.materials.append(m)
    return o

def door_cam(objs):
    x0, y0 = DW
    c = S.R.cam("C_bt_door", (x0 + 3.6, y0 - 6.5, 1.6), look=(x0 + 2.0, y0, 2.0), lens=30); c.data.clip_end = 2000
    return ("door", c)

def door_cam_old(objs):
    t = next(o for o in objs if o.name.split(".")[0] == "CornerTower")
    bb = [t.matrix_world @ Vector(b) for b in t.bound_box]
    x0, x1 = min(b.x for b in bb), max(b.x for b in bb); y0 = min(b.y for b in bb); z0 = min(b.z for b in bb)
    print("TOWER bbox x %.2f..%.2f y0 %.2f z0 %.2f" % (x0, x1, y0, z0))
    cx = (x0 + x1) / 2
    c = S.R.cam("C_bt_door", (cx + 2.2, y0 - 7.5, z0 + 1.7), look=(cx, y0, z0 + 1.6), lens=30); c.data.clip_end = 2000
    return ("door", c)

def run():
    sc = S.build(); T.texture_scene()
    objs = BT.append(); BT.TRY.texture_new()
    bpy.context.view_layer.update()
    for o in objs:
        mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    cl = BT.cams() + [door_cam(objs)]
    for o in bpy.data.objects:
        if o.name.startswith("Script"): o.hide_render = True          # the old white placeholder strips: the sheets carry the script now
    eevee = sc.render.engine; sc.render.engine = "CYCLES"; sc.cycles.samples = 64
    try: sc.cycles.device = "GPU"
    except Exception: pass
    ng = mask_group_r2()
    for o in objs:
        if any(G4.grimeable(m) for m in o.data.materials): print("BAKED", G4.bake(o, ng))
    sc.render.engine = eevee
    BT.SC = 1.0
    im = sheets()
    for o in objs:
        n = o.name.split(".")[0]
        if n.startswith("Step"): i = int(n[4]) - 1; BT.sheet_map(o, im["step%d" % (i + 1)], STEP_H, BT.TIER_Z0[i] * 1.5)
        elif n == "CornerTower": BT.sheet_map(o, im["tower"], 8.0, 1.4 * 1.5, (12.9 - 1.3) * 1.5, (-12.9 - 1.3) * 1.5)
        elif n == "Exhaust": BT.sheet_map(o, im["steel"], 4.0, 0.0)
        elif n == "Deck": BT.sheet_map(o, im["step1"], STEP_H, 0.0)
    door_wall(im["tower"])
    BT.OUTR = OUTR; BT.VER = VER
    BT.render_all(cl, "R2")
    V.save_blend(os.path.join(OUTR, "BT_scene_%s.blend" % VER))

if __name__ == "__main__":
    run()
