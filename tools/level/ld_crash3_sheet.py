# LD-CRASH-3 sheets: the field plan (pieces, fires, warmth rings, hop routes, reach), the night shrinking in four
# steps, and the two night stills. Run tools/blender/make_ld_crash3.py first.
# Out: reports/level/ld-crash-3/LD-CRASH-3_field_plan.png, _night_shrink.png, _stills.png, reach.json
import os, json, math, heapq
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "reports", "level", "ld-crash-3")
RAW = os.path.join(OD, "_raw")
INFO = json.load(open(os.path.join(RAW, "crash3.json")))
INK, GREY, BG, SNOW = (30, 30, 32), (95, 95, 100), (246, 246, 244), (236, 238, 239)
FIRE, FIRE_L, COLD = (215, 100, 25), (250, 205, 160), (70, 110, 150)

# ---------------- placeholder warmth model (Coder 3 sends real numbers; these are guesses)
BUDGET, BUDGET_COATS = 25.0, 40.0          # metres of cold walking between heat stops
BIG_R = 10.0                                 # his big fire in the nose
SEE = 45.0                                   # a fire reads as a flame in the night fog up to about here (stills: 50 m faint)
LOS = {}
for h in INFO["hops"]:
    LOS[(h["a"], h["b"])] = h["ab"]["clear"] and h["dist"] <= SEE
    LOS[(h["b"], h["a"])] = h["ba"]["clear"] and h["dist"] <= SEE


def ring(size): return 2.5 + 3.5 * size     # warmth ring radius of a crash fire (m)


def tmin(s):
    h, m = map(int, s.split(":")); return (h + (24 if h < 12 else 0)) * 60 + m


FIRES = {f["id"]: dict(f, r=ring(f["size"])) for f in INFO["fires"]}
BIG = dict(id="BF", x=INFO["nose_in"][0], y=INFO["nose_in"][1], r=BIG_R, dies="07:00", note="his big fire")
PIECES = INFO["pieces"]


def solve(fires, budget, start):
    """0-1 search over heat stops: a cold crossing between two rings (gap <= budget) costs one hop; overlapping
    rings cost nothing. A piece is reached from a stop when it lies within budget/2 of that ring (out and back)."""
    D = {k: 1e9 for k in fires}; D[start] = 0; pq = [(0, start)]; prev = {}
    while pq:
        d, a = heapq.heappop(pq)
        if d > D[a]: continue
        A = fires[a]
        for b, B in fires.items():
            gap = math.hypot(B["x"] - A["x"], B["y"] - A["y"]) - A["r"] - B["r"]
            if b == a or gap > budget: continue
            if gap > 0 and not LOS.get((a, b), False): continue      # a hop only counts if he can see the next fire
            w = 0 if gap <= 0 else 1
            if d + w < D[b]: D[b] = d + w; prev[b] = (a, round(gap, 1)); heapq.heappush(pq, (d + w, b))
    reach = {}
    for p in PIECES:
        best = None
        for k, f in fires.items():
            if D[k] > 99: continue
            g = math.hypot(p["x"] - f["x"], p["y"] - f["y"]) - f["r"]
            if g <= budget / 2 and (best is None or D[k] < best[0]): best = (D[k], k, round(max(g, 0), 1))
        reach[p["id"]] = best
    return D, prev, reach


D0, PREV0, R0 = solve(FIRES, BUDGET, "F1")
_, _, RBF = solve(dict(FIRES, BF=BIG), BUDGET, "F1")
_, _, RCO = solve(dict(FIRES, BF=BIG), BUDGET_COATS, "F1")
CLASS = {}
for p in PIECES:
    i = p["id"]
    if R0[i] is not None: CLASS[i] = str(min(R0[i][0], 2)) if R0[i][0] <= 2 else "3"
    elif RBF[i] is not None: CLASS[i] = "BF"
    elif RCO[i] is not None: CLASS[i] = "coats"
    else: CLASS[i] = "day"
CLS_TXT = {"0": "no hop", "1": "1 hop", "2": "2 hops", "3": "3 hops", "BF": "after big fire", "coats": "with coats", "day": "day only"}
CLS_FILL = {"0": (255, 255, 255), "1": (205, 214, 224), "2": (150, 166, 188), "3": (110, 126, 150),
            "BF": (255, 255, 255), "coats": (90, 90, 96), "day": (30, 30, 32)}
CLS_TEXTC = {"0": INK, "1": INK, "2": INK, "3": (255, 255, 255), "BF": FIRE, "coats": (255, 255, 255), "day": (255, 255, 255)}


def F(sz, bold=False):
    return ImageFont.truetype("arialbd.ttf" if bold else "arial.ttf", sz)


PL = INFO["plan"]


def mapper(size):
    PS = size / PL["W"]; s = PL["W"] / PL["ortho"] * PS
    return (lambda x, y: ((x - PL["cx"]) * s + size / 2, (PL["cy"] - y) * s + size / 2)), s


def label(d, x, y, t, col=INK, sz=16, bold=True, box=True):
    f = F(sz, bold); w = d.textlength(t, font=f)
    if box: d.rectangle((x - 3, y - 2, x + w + 3, y + sz + 3), fill=(250, 250, 250))
    d.text((x, y), t, font=f, fill=col); return w


def dashed(d, a, b, col, w=3, step=10):
    L = math.hypot(b[0] - a[0], b[1] - a[1]); n = max(1, int(L / step))
    for i in range(0, n, 2):
        d.line(((a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n),
                (a[0] + (b[0] - a[0]) * min(n, i + 1) / n, a[1] + (b[1] - a[1]) * min(n, i + 1) / n)), fill=col, width=w)


def arrow(d, a, b, col, w=3, head=12):
    d.line((a, b), fill=col, width=w); ang = math.atan2(b[1] - a[1], b[0] - a[0])
    for sg in (-1, 1):
        d.line((b, (b[0] - head * math.cos(ang + sg * 0.45), b[1] - head * math.sin(ang + sg * 0.45))), fill=col, width=w)


def wrap(d, text, f, width):
    out, line = [], ""
    for wd in text.split():
        t = (line + " " + wd).strip()
        if d.textlength(t, font=f) > width and line: out.append(line); line = wd
        else: line = t
    out.append(line); return out


def para(d, x, y, text, width, sz=17, col=INK, bold=False, gap=4):
    f = F(sz, bold)
    for ln in wrap(d, text, f, width):
        d.text((x, y), ln, font=f, fill=col); y += sz + gap
    return y


def base_plan(size):
    im = Image.new("RGBA", (size, size), SNOW + (255,))
    pl = Image.open(os.path.join(RAW, "plan.png")).convert("RGBA").resize((size, size), Image.LANCZOS)
    im.alpha_composite(pl); return im


def draw_field(size, alive, start, budget=BUDGET, big=False, detail=True):
    """Plan with warmth rings of the live fires, hop routes, piece badges by reach for this moment."""
    im = base_plan(size); W2, s = mapper(size)
    fires = {k: v for k, v in FIRES.items() if k in alive}
    if big: fires["BF"] = BIG
    D, prev, reach = solve(fires, budget, start)
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
    for k, f in fires.items():
        cx, cy = W2(f["x"], f["y"]); r = f["r"] * s
        od.ellipse((cx - r, cy - r, cx + r, cy + r), fill=FIRE_L + (110,), outline=FIRE + (255,), width=3 if k == "BF" else 2)
        if detail or True:
            rr = (f["r"] + budget / 2) * s
            for a in range(0, 360, 8):
                a0, a1 = math.radians(a), math.radians(a + 4)
                od.arc((cx - rr, cy - rr, cx + rr, cy + rr), a, a + 4, fill=(150, 120, 100, 95), width=1)
    im.alpha_composite(ov); d = ImageDraw.Draw(im)
    # dead fires: a grey cross
    for k, f in FIRES.items():
        if k in alive: continue
        cx, cy = W2(f["x"], f["y"]); d.line((cx - 7, cy - 7, cx + 7, cy + 7), fill=GREY, width=3); d.line((cx - 7, cy + 7, cx + 7, cy - 7), fill=GREY, width=3)
    # hop routes actually used (shortest-hop tree), cold gap written on them
    for b, (a, gap) in prev.items():
        if gap <= 0: continue
        A, B = fires[a], fires[b]
        ang = math.atan2(B["y"] - A["y"], B["x"] - A["x"])
        p0 = W2(A["x"] + A["r"] * math.cos(ang), A["y"] + A["r"] * math.sin(ang))
        p1 = W2(B["x"] - B["r"] * math.cos(ang), B["y"] - B["r"] * math.sin(ang))
        dashed(d, p0, p1, INK, 3 if detail else 2, 9)
        if detail:
            mx, my = (p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2
            label(d, mx + 6, my - 9, "%.0f m" % gap, INK, 15)
    fire_labels(d, W2, s, fires, 16 if detail else 15, with_time=detail)
    # pieces (drawn last, on top)
    for p in PIECES:
        x, y = W2(p["x"], p["y"])
        r_ = reach[p["id"]]
        if r_ is None:
            cl = "BF" if (not big and CLASS[p["id"]] == "BF") else ("coats" if CLASS[p["id"]] == "coats" else "day")
            if detail is False: cl = "day" if CLASS[p["id"]] not in ("BF", "coats") or big else CLASS[p["id"]]
        else:
            cl = str(min(r_[0], 3))
        R = 14 if detail else 11
        d.ellipse((x - R, y - R, x + R, y + R), fill=CLS_FILL[cl], outline=FIRE if cl == "BF" else INK, width=3 if cl == "BF" else 2)
        t = str(p["id"]); f = F(16 if detail else 15, True); w = d.textlength(t, font=f)
        d.text((x - w / 2, y - 9), t, font=f, fill=CLS_TEXTC[cl])
    return im, d, W2, s, fires, reach


ALL = list(FIRES)


def fire_labels(d, W2, s, fires, sz=16, with_time=True):
    SIDE = {"F1": "BL", "F2": "R", "F3": "L", "F4": "R", "F5": "R", "F6": "R", "F7": "R", "F8": "R", "F9": "B",
            "F10": "B", "BF": "BLL"}
    for k, f in fires.items():
        if k == "F1" and with_time:
            continue        # the detail plans carry F1 in the LESSON 2 label
        x, y = W2(f["x"], f["y"]); r = f["r"] * s
        t = "his big fire" if k == "BF" else (k + ("  out %s" % f["dies"] if with_time else ""))
        w = d.textlength(t, font=F(sz, True)); m = SIDE.get(k, "R")
        lx, ly = {"R": (x + r + 6, y - sz / 2), "L": (x - r - w - 8, y - r), "B": (x - w / 2, y + r + 5),
                  "BL": (x - w + 4, y + r + 5), "T": (x - w / 2, y - r - sz - 8),
                  "BLL": (x - r - w - 8, y + r * 0.3)}[m]
        label(d, lx, ly, t, FIRE, sz)


SHIVER = BUDGET / 2      # guess: shivering starts half-way through the budget (= the turn-back point)


def lesson_marks(d, W2, s, k=1.0):
    """Lesson 1: the first hop (F1 -> F6) and the shiver line round the wake fire; the fire seen but out of reach.
    Lesson 2: the way home from the tail, where F3 has gone cold."""
    f1, f6, f5, f8 = FIRES["F1"], FIRES["F6"], FIRES["F5"], FIRES["F8"]
    cx, cy = W2(f1["x"], f1["y"]); rr = (f1["r"] + SHIVER) * s
    for a in range(0, 360, 10): d.arc((cx - rr, cy - rr, cx + rr, cy + rr), a, a + 5, fill=COLD, width=int(3 * k))
    ang = math.atan2(f6["y"] - f1["y"], f6["x"] - f1["x"])
    p0 = W2(f1["x"] + f1["r"] * math.cos(ang), f1["y"] + f1["r"] * math.sin(ang))
    p1 = W2(f6["x"] - f6["r"] * math.cos(ang), f6["y"] - f6["r"] * math.sin(ang))
    d.line((p0, p1), fill=COLD, width=int(6 * k))
    gap = math.hypot(f6["x"] - f1["x"], f6["y"] - f1["y"]) - f1["r"] - f6["r"]
    ps = W2(f1["x"] + (f1["r"] + SHIVER) * math.cos(ang), f1["y"] + (f1["r"] + SHIVER) * math.sin(ang))
    d.ellipse((ps[0] - 7 * k, ps[1] - 7 * k, ps[0] + 7 * k, ps[1] + 7 * k), fill=COLD)
    label(d, ps[0] - 250 * k, ps[1] - 12 * k, "LESSON 1: first hop %.0f m cold" % gap, COLD, int(17 * k))
    label(d, ps[0] - 250 * k, ps[1] + 10 * k, "shivers from here (%.1f m out)" % SHIVER, COLD, int(15 * k))
    label(d, cx - 130 * k, cy - rr - 22 * k, "shiver line round the wake fire", COLD, int(15 * k))
    label(d, cx + 40 * k, cy - 2 * k, "F1  his wake fire, out 23:30", FIRE, int(15 * k))
    # lesson 2: the return route from the tail; F3 has gone cold
    f3, f4 = FIRES["F3"], FIRES["F4"]
    def edge(a, b):
        g = math.atan2(b["y"] - a["y"], b["x"] - a["x"])
        return (W2(a["x"] + a["r"] * math.cos(g), a["y"] + a["r"] * math.sin(g)),
                W2(b["x"] - b["r"] * math.cos(g), b["y"] - b["r"] * math.sin(g)))
    p, q = edge(f5, f4); d.line((p, q), fill=FIRE, width=int(6 * k))
    p2, q2 = edge(f4, f1); d.line((p2, q2), fill=FIRE, width=int(4 * k))
    x3, y3 = W2(f3["x"], f3["y"]); c = 16 * k
    d.line((x3 - c, y3 - c, x3 + c, y3 + c), fill=INK, width=int(5 * k)); d.line((x3 - c, y3 + c, x3 + c, y3 - c), fill=INK, width=int(5 * k))
    g54 = math.hypot(f4["x"] - f5["x"], f4["y"] - f5["y"]) - f4["r"] - f5["r"]
    mx_, my_ = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2
    label(d, mx_ - 330 * k, my_ + 22 * k, "LESSON 2: way home at 22:00,", FIRE, int(17 * k))
    label(d, mx_ - 330 * k, my_ + 44 * k, "F3 is ash: %.0f m cold to F4" % g54, FIRE, int(15 * k))
    label(d, x3 - 250 * k, y3 + 20 * k, "F3 cold ash by 21:45", INK, int(15 * k))
    sx_, sy_ = W2(0, 0); d.regular_polygon((sx_, sy_, 9 * k), 5, fill=INK)
    # seen but out of reach without a plan: F8 from F5
    a5, b8 = W2(f5["x"], f5["y"] - f5["r"]), W2(f8["x"], f8["y"] + f8["r"])
    dashed(d, (a5[0] - 12 * k, a5[1]), (b8[0] - 12 * k, b8[1]), COLD, int(3 * k), 7)
    g8 = math.hypot(f8["x"] - f5["x"], f8["y"] - f5["y"]) - f5["r"] - f8["r"]
    mid = ((a5[0] + b8[0]) / 2, (a5[1] + b8[1]) / 2)
    label(d, mid[0] - 330 * k, mid[1] - 10 * k, "seen, out of reach: F8 %.0f m cold" % g8, COLD, int(15 * k))


# =========================================================== sheet 1: the field plan
P = 1400
im, d, W2, s, fires, reach0 = draw_field(P, ALL, "F1", detail=True)
# wake spot, facing, sight line to the nose
sx, sy = W2(0, 0); mo = INFO["mouth"]; mx, my = W2(mo[0], mo[1])
dashed(d, (sx, sy), (mx, my), (60, 60, 64), 2, 8)
yaw = math.radians(INFO["wake_yaw"]); arrow(d, (sx, sy), (sx + 55 * math.cos(yaw), sy - 55 * math.sin(yaw)), INK, 4, 14)
d.regular_polygon((sx, sy, 11), 5, fill=INK)
label(d, sx - 150, sy + 14, "S wake, facing the nose", INK, 16)
label(d, (sx + mx) / 2 - 330, (sy + my) / 2 - 40, "straight line 37 m, clear (no trees now)", (60, 60, 64), 15)
lesson_marks(d, W2, s, 1.0)
# hold = exposed, nose = big fire
h0, h1 = INFO["hold"]; hx, hy = W2((h0[0] + h1[0]) / 2, (h0[1] + h1[1]) / 2)
label(d, hx + 26, hy + 12, "hold: open both ends = exposed", INK, 15)
nx, ny = W2(INFO["nose_in"][0], INFO["nose_in"][1])
label(d, nx + 40, ny - 36, "NOSE: the only roof", INK, 16)
# north + scale + field size
arrow(d, (P - 60, 110), (P - 60, 50), INK, 3, 12); label(d, P - 66, 118, "N", INK, 17, box=False)
bx0, by0 = 40, P - 50; d.line((bx0, by0, bx0 + 20 * s, by0), fill=INK, width=4); label(d, bx0, by0 - 26, "20 m", INK, 16, box=False)
xs = [p["x"] for p in PIECES] + [f["x"] for f in INFO["fires"]]; ys = [p["y"] for p in PIECES] + [f["y"] for f in INFO["fires"]]
FW, FH = max(xs) - min(xs), max(ys) - min(ys)
SHEET = Image.new("RGB", (P + 1000, P + 130), BG); dd = ImageDraw.Draw(SHEET)
dd.text((24, 16), "LD-CRASH-3  The crash site as a debris field  -  plan at 20:00 (wake)", font=F(32, True), fill=INK)
dd.text((24, 60), "Field about %.0f x %.0f m. Ship pieces scattered between crash fires; the fires are the warm stepping stones. Proposal only, nothing built." % (round(FW, -1), round(FH, -1)), font=F(18), fill=GREY)
SHEET.paste(im.convert("RGB"), (20, 96)); dd.rectangle((20, 96, 20 + P, 96 + P), outline=INK, width=2)
# right column: legend + piece table
X = P + 50; y = 100; Wc = 1000 - 70
dd.text((X, y), "How to read it", font=F(22, True), fill=INK); y += 34
dd.ellipse((X, y, X + 26, y + 26), fill=FIRE_L, outline=FIRE, width=2)
y = para(dd, X + 38, y, "Warmth ring of a crash fire (guess: 2.5 m + 3.5 m per fire size, 4-6 m). Inside it he warms up.", Wc - 40, 16)
for a in range(0, 360, 16): dd.arc((X, y + 2, X + 26, y + 28), a, a + 8, fill=(150, 120, 100), width=2)
y = para(dd, X + 38, y + 4, "Out-and-back edge: %.1f m past the ring. Placeholder budget %d m of cold walking between heat stops (until Coder 3's numbers): half out, half back, or all of it one way into the next ring." % (BUDGET / 2, BUDGET), Wc - 40, 16)
dashed(dd, (X, y + 12), (X + 26, y + 12), INK, 3, 6)
y = para(dd, X + 38, y + 2, "A hop: a cold walk from one ring to the next, cold metres written on it. A hop only counts if he can see the next fire from the ring: nothing in the way (ray check in Blender) and under %d m (night fog)." % SEE, Wc - 40, 16) + 6
for cl in ("0", "1", "2", "BF", "coats", "day"):
    dd.ellipse((X, y, X + 26, y + 26), fill=CLS_FILL[cl], outline=FIRE if cl == "BF" else INK, width=3 if cl == "BF" else 2)
    expl = {"0": "reach from the fire he wakes at (F1)", "1": "one hop to another fire first", "2": "two hops",
            "BF": "out of reach until his big fire burns in the nose", "coats": "out of reach until better clothes (budget 40 m, guess)",
            "day": "too far tonight: a day trip"}[cl]
    dd.text((X + 38, y + 3), "%s: %s" % (CLS_TXT[cl], expl), font=F(16), fill=INK); y += 32
y += 10
dd.text((X, y), "The pieces (TONIGHT = the night loop; TOMORROW = day finds)", font=F(20, True), fill=INK); y += 32
KC = {"wood": "wood", "cloth": "cloth", "scrap": "scrap", "rifle": "rifle/ammo", "parts": "craft parts"}
for p in PIECES:
    cl = CLASS[p["id"]]
    dd.ellipse((X, y, X + 26, y + 26), fill=CLS_FILL[cl], outline=FIRE if cl == "BF" else INK, width=3 if cl == "BF" else 2)
    t = str(p["id"]); w = dd.textlength(t, font=F(15, True)); dd.text((X + 13 - w / 2, y + 4), t, font=F(15, True), fill=CLS_TEXTC[cl])
    head = "%s  (%s)" % (p["name"], CLS_TXT[cl]) + ("  -  " + p["note"] if p["note"] else "")
    dd.text((X + 38, y + 2), head, font=F(16, True), fill=INK); y += 22
    night = "; ".join("%s: %s" % (KC[k], w_) for w_, k, when in p["holds"] if when == "night")
    day = "; ".join("%s: %s" % (KC[k], w_) for w_, k, when in p["holds"] if when == "day")
    if night: y = para(dd, X + 38, y, "TONIGHT  " + night, Wc - 40, 15, INK)
    if day: y = para(dd, X + 38, y, "TOMORROW  " + day, Wc - 40, 15, GREY)
    y += 6
SHEET = SHEET.crop((0, 0, SHEET.width, max(P + 130, y + 20)))
SHEET.save(os.path.join(OD, "LD-CRASH-3_field_plan.png")); print("plan sheet", SHEET.size, "table end", y)

# =========================================================== sheet 2: the night shrinks toward the nose
STEPS = [("20:00  he wakes by his fire", "20:00", "F1", False),
         ("22:00  F3, F8, F9 out: the south way home is cold", "22:00", "F1", False),
         ("23:00  the south and east are out", "23:00", "F1", False),
         ("00:30  only the nose break and his big fire", "00:30", "BF", True)]
Q = 760
S2 = Image.new("RGB", (2 * Q + 60, 2 * Q + 320), BG); d2 = ImageDraw.Draw(S2)
d2.text((24, 16), "LD-CRASH-3  The night shrinks toward the nose", font=F(32, True), fill=INK)
d2.text((24, 60), "Every fire lasts 1.5-4.5 hours, none the whole night; the far ones go first, the fuel by the nose lasts longest (times are guesses).", font=F(18), fill=GREY)
d2.text((24, 84), "Badges = reach at that hour from the fire he is at (black = out of reach then; dark grey = needs coats; orange ring = needs his big fire).", font=F(18), fill=GREY)
for i, (title, t, start, big) in enumerate(STEPS):
    alive = [k for k, f in FIRES.items() if tmin(f["dies"]) > tmin(t)]
    im2, dq, W2q, sq, fq, rq = draw_field(Q, alive, start, big=big, detail=False)
    ox, oy = 20 + (i % 2) * (Q + 20), 120 + (i // 2) * (Q + 60)
    S2.paste(im2.convert("RGB"), (ox, oy)); d2.rectangle((ox, oy, ox + Q, oy + Q), outline=INK, width=2)
    d2.text((ox, oy + Q + 8), title, font=F(20, True), fill=INK)
    nreach = sum(1 for v in rq.values() if v is not None)
    d2.text((ox + Q - 250, oy + Q + 10), "%d of %d pieces in reach" % (nreach, len(PIECES)), font=F(17), fill=GREY)
y2 = 120 + 2 * (Q + 60) + 4
para(d2, 24, y2, "F1 at the wake spot goes out at 23:30, F6 at 00:30, F7 at the nose break at 02:00. From then on his own fire is the only heat in the field until dawn. Anything he has not carried to the nose by then waits for day.", 2 * Q, 18)
S2.save(os.path.join(OD, "LD-CRASH-3_night_shrink.png")); print("shrink sheet", S2.size)

# =========================================================== sheet 3: the two night stills


def projector(st):
    e, l = st["eye"], st["look"]
    fx, fy, fz = l[0] - e[0], l[1] - e[1], l[2] - e[2]; n = math.sqrt(fx * fx + fy * fy + fz * fz); fx, fy, fz = fx / n, fy / n, fz / n
    rx, ry = fy, -fx; n = math.hypot(rx, ry); rx, ry = rx / n, ry / n; rz = 0.0
    ux, uy, uz = ry * fz - rz * fy, rz * fx - rx * fz, rx * fy - ry * fx

    def proj(q):
        dx, dy, dz = q[0] - e[0], q[1] - e[1], q[2] - e[2]; zc = dx * fx + dy * fy + dz * fz
        if zc <= 0.1: return None
        f = st["lens"] / 36.0 * st["W"]
        u = st["W"] / 2 + f * (dx * rx + dy * ry + dz * rz) / zc; v = st["H"] / 2 - f * (dx * ux + dy * uy + dz * uz) / zc
        return (u, v) if 0 <= u <= st["W"] and 0 <= v <= st["H"] else None
    return proj


SW = 1180; sc_ = SW / 1600; SH = int(900 * sc_)
S3 = Image.new("RGB", (2 * SW + 60, SH + 520), BG); d3 = ImageDraw.Draw(S3)
d3.text((24, 16), "LD-CRASH-3  Two eye-level night stills (20:00, eye 1.7 m, fire light only, fog about 38 m)", font=F(30, True), fill=INK)
TEXT3 = {
    "wake": ("1  From the wake spot, facing the nose (37 m)",
             "He now wakes facing the nose (turned 54 degrees left from v02), beside F1, his low fire (out of frame). Ahead two flames read: F6 at 25 m, the first hop (17 m of it cold), and F7 at the nose's torn end (37 m). The trees on the line are gone: the forest round the wreck is burnt flat, stumps only. The nose itself does not read at 37 m without a light inside: F7 does the leading."),
    "tail": ("2  From the tail, the farthest piece in reach tonight (2 hops), looking back up the field",
             "F5 is beside him (out of frame). Ahead: F3 (27 m) and F4 (39 m) clearly, F1 and F9 (54-57 m) faintly, small and low. The hold and the nose are gone in the fog. By 21:45 F3, his stop on the way down, is out; the way home is F4, 27 m of cold. F5 goes at 22:30, F4 at 23:00: stay too long at the tail and he is cut off.")}
for i, nm in enumerate(("wake", "tail")):
    st = INFO["stills"][nm]; proj = projector(st)
    im3 = Image.open(os.path.join(RAW, "still_%s.png" % nm)).convert("RGB").resize((SW, SH), Image.LANCZOS)
    dq = ImageDraw.Draw(im3)
    marks = [(k, (f["x"], f["y"], 2.6 * f["size"] + 0.4)) for k, f in FIRES.items()]
    marks += [("nose", (INFO["mouth"][0], INFO["mouth"][1], 4.6)), ("hold", tuple(INFO["hold"][0]) + (4.6,)),
              ("tail", (INFO["pieces"][6]["x"], INFO["pieces"][6]["y"], 4.4))]
    used = []
    for k, q in marks:
        pr = proj(q)
        if pr is None: continue
        dist = math.hypot(q[0] - st["eye"][0], q[1] - st["eye"][1])
        if nm == "tail" and k == "tail": continue
        x, y = pr[0] * sc_, pr[1] * sc_
        t = "%s, %.0f m" % (k, dist)
        while any(abs(x - ux) < 95 and abs(y - uy) < 22 for ux, uy in used): y -= 24
        used.append((x, y)); label(dq, x - 30, y - 30, t, FIRE if k.startswith("F") else INK, 15)
    ox = 20 + i * (SW + 20); S3.paste(im3, (ox, 70))
    yy = para(d3, ox, 70 + SH + 14, TEXT3[nm][0], SW, 20, INK, True)
    para(d3, ox, yy + 4, TEXT3[nm][1], SW, 17)
S3 = S3.crop((0, 0, S3.width, 70 + SH + 130)); S3.save(os.path.join(OD, "LD-CRASH-3_stills.png")); print("stills sheet", S3.size)

LESSON_TXT = [
 ("#Lesson 1: leaving a fire is dangerous", ""),
 ("Where", "He wakes by F1, a small fire with nothing warm near it. Every first hop out is long: F6 17 m of cold (on the line to the nose), F4 18 m, F3 19 m, F9 21 m. The hold's mouth is cold (no fire), so the hold is no warm shortcut."),
 ("What he feels", "Shivering starts half-way through the budget (12.5 m out, guess). On the first hop he shivers for the last 4-5 m, then steps into F6's ring with about 8 m to spare. He arrives, but he felt it."),
 ("Later hops", "Longer or more open: F3 to F5 is 16 m down the bare skid trail. From F5 he can see F8 burning 41 m away, but 32 m of it is cold: seen, out of reach without a plan (coats, or a fire of his own)."),
 ("If he misreads it", "He walks on past the shiver into the dark. Proposal for the first evening: past the budget he shivers hard, the view greys, he slows and loses health; he dies only at about twice the budget (50 m) from any heat. So turning back scares him and costs some health; only walking on and on kills him."),
 ("#Lesson 2: fires do not last the night", ""),
 ("The rule", "Every crash fire burns a good while (1.5 to 4.5 hours), long enough to trust it and go exploring, and none lasts the night. Each has its own out-by time on the plan. Nothing dies in front of him on purpose: he finds out when he comes back."),
 ("The return route", "About 21:00 he goes south for the tail: F1 to F3 (19 m cold), F3 to F5 (16 m). He loots the tail and the torn engine. Heading home about 22:00, he looks for F3, his stop on the way down: it went out at 21:45. Cold ash, and F5 to F1 is 54 m, far over."),
 ("What he does then", "He sees F4 burning off to the side (38 m, clear line) and goes for it: 27 m of cold, 2 m over the budget. He arrives shivering hard with some health gone, warms up, then F4 to F1 (18 m) home. The lesson costs him on the way back; it is not a show."),
 ("If he misreads it", "He waits at F5 instead: it goes out at 22:30 and F4 at 23:00, so waiting only makes it worse. If he dawdles past 23:00 the south has no way home and the cold kills him. On the first evening the fires give him an hour's slack, so a first misread costs health, not his life."),
]


# =========================================================== sheet 4: the two lessons
P4 = 1400
im4, d4, W4, s4, f4, r4 = draw_field(P4, ALL, "F1", detail=True)
lesson_marks(d4, W4, s4, 1.0)
x0, y0 = W4(-32, 34); x1, y1 = W4(42, -100)
crop = im4.crop((int(x0), int(y0), int(x1), int(y1))).convert("RGB")
k4 = 1.0
L4 = Image.new("RGB", (crop.width + 1060, max(crop.height + 120, 1200)), BG); e4 = ImageDraw.Draw(L4)
e4.text((24, 16), "LD-CRASH-3  The two lessons of the first evening (no text, no UI)", font=F(32, True), fill=INK)
e4.text((24, 60), "Blue = lesson 1 (leaving a fire is dangerous). Orange = lesson 2 (fires do not last the night: he finds out on the way back). Numbers are placeholders until Coder 3's.", font=F(18), fill=GREY)
L4.paste(crop, (20, 96)); e4.rectangle((20, 96, 20 + crop.width, 96 + crop.height), outline=INK, width=2)
X4, W4c = crop.width + 50, 1060 - 70; y = 100
for head, body in LESSON_TXT:
    if head.startswith("#"):
        e4.text((X4, y), head[1:], font=F(24, True), fill=COLD if "1" in head[:10] else FIRE); y += 36; continue
    e4.text((X4, y), head, font=F(18, True), fill=INK); y += 26
    y = para(e4, X4, y, body, W4c, 17) + 10
L4 = L4.crop((0, 0, L4.width, max(96 + crop.height + 20, y + 20)))
L4.save(os.path.join(OD, "LD-CRASH-3_lessons.png")); print("lessons sheet", L4.size, "text end", y)

json.dump(dict(budget=BUDGET, budget_coats=BUDGET_COATS, big_ring=BIG_R, rings={k: round(v["r"], 2) for k, v in FIRES.items()},
               hops_20=dict((k, v) for k, v in D0.items() if v < 99), class_={str(k): v for k, v in CLASS.items()},
               reach_20={str(k): v for k, v in R0.items()}, routes_20={k: v for k, v in PREV0.items()}, los=INFO["hops"],
               wake_los=INFO["wake_los"]),
          open(os.path.join(OD, "reach.json"), "w"), indent=1)
print("classes", CLASS)
