# LD-CRASH-3 update 5: the lesson moves from DISTANCE to TIME IN THE OPEN (director, 12-22).
# No change to the cold rule, the wind or the clock. Today's tight field (140 x 140 m). Things to collect lie in the
# open between and beyond the fire rings; each outing from a fire is timed against Coder 3's numbers (WORLD-CW-14).
# Out: reports/level/ld-crash-3/LD-CRASH-3_v5_collect.png. Run make_ld_crash3.py and ld_crash3_sheet.py first.
import os, math, itertools
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, "ld_crash3_sheet.py"), encoding="utf-8").read()
src = src[:src.index("SHIVER = BUDGET / 2")]
G = {"__file__": os.path.join(HERE, "ld_crash3_sheet.py")}
exec(compile(src, "ld_crash3_sheet_head", "exec"), G)
for k in ("FIRES", "PIECES", "F", "label", "dashed", "para", "INK", "GREY", "BG", "SNOW", "FIRE", "FIRE_L",
          "COLD", "OD", "tmin", "base_plan", "mapper", "wrap", "arrow"):
    globals()[k] = G[k]
GLOW = (150, 40, 25)

# ---------------- rules (Coder 3, measured) and placeholders (Lead / me)
CLOCK = 50.0                      # s of play a game hour
V = 1.7                           # walk m/s (Lead)
PICK, SEARCH, CUT = 3.0, 6.0, 6.0 # s: pick-up and search (Lead placeholders); one axe cut (my guess, = a search)
REFILL = 1.75                     # warmth/s at a fire, evening
SHIVER, DANGER = 45.0, 25.0
HP_RATE = 1.0                     # health/s once warmth is 0 (my guess; Coder 3 to measure)
POLICY = os.environ.get("V5_POLICY", "rate")         # rate: most value a second (outing + refill); fill: fill each outing


def gm(s): return 20 * 60 + s * 60.0 / CLOCK          # play s from 20:00 -> game minute


def loss(s):
    m = gm(s)
    return 0.2 if m < 20 * 60 + 45 else (1.65 if m < 22 * 60 else 1.9)


def drain(s0, dur, step=0.5):
    t, out = 0.0, 0.0
    while t < dur - 1e-9:
        dt = min(step, dur - t); out += loss(s0 + t) * dt; t += dt
    return out


def hm(m): m = int(round(m)) % 1440; return "%02d:%02d" % (m // 60, m % 60)


FI = {k: v for k, v in FIRES.items()}
WARM_UNTIL = {k: tmin(f["dies"]) + 40 for k, f in FI.items()}       # flames + 40 min of warm embers

# ---------------- things to collect tonight. kind: piece (loose wreck piece, burns), cut (crate/pallet: axe, 3 cuts
# -> 3 pieces), body (coat off a dead crewman: search), bag (thrown kit bag: search), locker (search).
# new = needs new art or a decision.
IT = []


def add(kind, x, y, note="", n=1, new=""):
    IT.append(dict(id=len(IT), kind=kind, x=x, y=y, note=note, new=new))


for x, y in [(9, 11), (-4, 15), (31, 7), (41, -21), (36, -36), (-1, -19), (-13, -23), (26, -43), (5, -45), (29, -61),
             (-16, -50), (45, 16), (-19, 1), (7, 28), (37, 41), (23, -77), (66, -16), (-41, -30), (2, -60), (-6, 30)]:
    add("piece", x, y, "loose wreck piece")
for x, y, n in [(-18, 22, "crate"), (41, -49, "crate"), (-39, 6, "crate"), (70, 10, "crate"), (-2, -74, "crate")]:
    add("cut", x, y, "thrown " + n)
for dx, dy in [(-3, 3), (1, 4), (3, 0), (-1, -2), (-4, -1), (2, 7), (-6, 6)]:   # pallet spill (piece 4)
    add("cut", -9 + dx, 4.6 + dy, "pallet spill")
for x, y in [(-30, -19), (-32, -14), (-29, -22), (-34, -18)]:                    # ramp crates (piece 8)
    add("cut", x, y, "ramp crate")
add("cut", 15.5, 5.5, "hold crate"); add("cut", 0, 41, "cabin floor"); add("cut", 5, 42, "cabin floor")
add("body", 13.5, 2.0, "hold: crewman, coat"); add("body", 16.5, 3.0, "hold: crewman, coat")
add("body", 4.2, -5.9, "seat row: C1, coat"); add("body", 31, -8, "under the wing: C5, coat")
add("body", 8.3, -32.5, "by the engine: C4, coat"); add("body", 22, 36.5, "nose: pilot, coat")
add("body", 19.5, 37.5, "nose: radio op, coat"); add("locker", -7, -34.5, "galley: blankets")
add("ammo", 13.5, -61.5, "tail: ammo locker")
for x, y, n in [(17.5, 6.5, "hold: ammo case"), (40, 24, "thrown ammo case"), (-22, -37, "thrown ammo case"),
                (61, -12, "thrown ammo case")]:
    add("ammo", x, y, n)
for x, y, n in [(33, -27, "gloves"), (-31, -40, "scarf"), (46, -5, "tins"), (5, -84, "matches"), (-46, -20, "goggles"),
                (59, 27, "flare")]:
    add("bag", x, y, "kit bag: " + n, new="new art + use")
TIME = {"piece": PICK, "cut": 3 * CUT, "body": SEARCH, "bag": SEARCH, "locker": SEARCH, "ammo": SEARCH}
WOOD = {"piece": 1, "cut": 3}
FINDK = ("body", "bag", "locker", "ammo")
VAL = lambda it: WOOD.get(it["kind"], 0) + (2 if it["kind"] in FINDK else 0)


def d2f(it, f): return max(0.0, math.hypot(it["x"] - f["x"], it["y"] - f["y"]) - f["r"])


for it in IT:   # sanity: nothing inside a ring unless meant
    for k, f in FI.items():
        if math.hypot(it["x"] - f["x"], it["y"] - f["y"]) < f["r"]: print("inside ring", k, it["note"])
print("items", len(IT), "wood pieces", sum(WOOD.get(i["kind"], 0) for i in IT),
      "finds", sum(1 for i in IT if i["kind"] in FINDK),
      "handling s", sum(TIME[i["kind"]] for i in IT))


def warm_at(k, s): return k in FI and gm(s) < WARM_UNTIL[k]


def best_outing(start, s0, w0, left, limit, maxn=4, pool=11):
    """Most value per second (outing + refill) from fire `start`; the walk ends at any fire still warm on arrival.
    limit: lowest warmth he lets himself reach (45 careful) or a negative = seconds of health he gives."""
    f0 = FI[start]
    near = sorted(left, key=lambda i: d2f(IT[i], f0))[:pool]
    best = None
    ends = [k for k in FI if warm_at(k, s0)]
    for n in range(0, maxn + 1):
        for seq in itertools.permutations(near, n):
            walk, hand, px, py, frm = 0.0, 0.0, None, None, f0
            for j, i in enumerate(seq):
                it = IT[i]
                walk += d2f(it, f0) if j == 0 else math.hypot(it["x"] - px, it["y"] - py)
                hand += TIME[it["kind"]]; px, py = it["x"], it["y"]
            for e in ends:
                fe = FI[e]
                if n == 0 and e == start: continue
                back = (math.hypot(px - fe["x"], py - fe["y"]) - fe["r"]) if n else math.hypot(f0["x"] - fe["x"], f0["y"] - fe["y"]) - f0["r"] - fe["r"]
                dur = (walk + max(back, 0)) / V + hand
                if not warm_at(e, s0 + dur) or s0 + dur > 200: continue
                w = w0 - drain(s0, dur)
                if limit >= 0 and w < limit: continue
                hp = 0.0
                if limit < 0:
                    if w < 0:
                        hp = -w / loss(s0 + dur) * HP_RATE
                        if hp > -limit: continue
                    w = max(w, 0)
                val = sum(VAL(IT[i]) for i in seq)
                ref = (100 - w) / REFILL
                score = ((val, -dur) if POLICY == "fill" else (val / (dur + ref), -dur)) if n else (-1, -dur)
                if best is None or score > best[0]:
                    best = (score, seq, e, dur, w, hp, ref)
    return best


def evening(limit, label_):
    left = set(range(len(IT))); s, w, at, hp = 0.0, 100.0, "F1", 0.0
    log, wood, finds, ammo, curve = [], 0, 0, 0, [(0.0, 100.0)]
    while s < 200:
        b = best_outing(at, s, w, left, limit)
        if b is None: break
        sc, seq, e, dur, w_end, hpl, ref = b
        if not seq and sc[0] < 0 and log and log[-1][2] == e: break
        log.append((hm(gm(s)), [IT[i]["note"] for i in seq], e, round(dur), round(w_end), round(hpl)))
        for i in seq:
            left.discard(i); wood += WOOD.get(IT[i]["kind"], 0); finds += IT[i]["kind"] in FINDK; ammo += IT[i]["kind"] == "ammo"
        for t_ in range(1, int(dur) + 1): curve.append((s + t_, max(w - drain(s, t_), 0)))
        s += dur; w = w_end; hp += hpl; at = e
        ref = min((100 - w) / REFILL, 200 - s)
        curve.append((s + ref, w + ref * REFILL)); s += ref; w = w + ref * REFILL
    print(label_, "wood", wood, "finds", finds, "ammo", ammo, "hp", round(hp), "ends at", at)
    for r in log: print("  ", r)
    return dict(log=log, wood=wood, finds=finds, ammo=ammo, hp=hp, at=at, curve=curve, left=left)


CAREFUL = evening(SHIVER, "careful")
GREEDY = evening(-10.0, "greedy")

# ---------------- one outing from each fire at 21:00 (full bar, 1.65 a second): what it takes, and one more
S21 = (21 * 60 - 20 * 60) * CLOCK / 60.0
ONE = {}
for k in ("F1", "F3", "F4", "F5", "F6", "F7", "F9", "F10", "F8"):
    f = FI[k]
    left = set(range(len(IT)))
    best = None
    near = sorted(left, key=lambda i: d2f(IT[i], f))[:10]
    for n in range(1, 5):
        for seq in itertools.permutations(near, n):
            walk, hand, px, py = 0.0, 0.0, f["x"], f["y"]
            for j, i in enumerate(seq):
                it = IT[i]; walk += d2f(it, f) if j == 0 else math.hypot(it["x"] - px, it["y"] - py)
                hand += TIME[it["kind"]]; px, py = it["x"], it["y"]
            dur = (walk + math.hypot(px - f["x"], py - f["y"]) - f["r"]) / V + hand
            w = 100 - 1.65 * dur
            if w < SHIVER: continue
            sc = (sum(VAL(IT[i]) for i in seq), -dur)
            if best is None or sc > best[0]: best = (sc, seq, dur, w)
    # one more: the cheapest extra item added at the end
    _, seq, dur, w = best
    px, py = IT[seq[-1]]["x"], IT[seq[-1]]["y"]; more = None
    for i in near:
        if i in seq: continue
        it = IT[i]
        extra = (math.hypot(it["x"] - px, it["y"] - py) + math.hypot(it["x"] - f["x"], it["y"] - f["y"]) - f["r"]
                 - (math.hypot(px - f["x"], py - f["y"]) - f["r"])) / V + TIME[it["kind"]]
        if more is None or (VAL(it) / extra) > more[2]: more = (i, extra, VAL(it) / extra)
    ONE[k] = dict(seq=seq, dur=dur, w=w, more=more[0], extra=more[1], w2=w - 1.65 * more[1])
    print(k, [IT[i]["note"] for i in seq], "%.0f s -> %.0f" % (dur, w), "| one more:", IT[more[0]]["note"],
          "+%.0f s -> %.0f" % (more[1], ONE[k]["w2"]))

# ============================================================ the sheet
P = 1300
im = base_plan(P); W2, s = mapper(P)
ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
for k, f in FI.items():
    cx, cy = W2(f["x"], f["y"]); r = f["r"] * s
    od.ellipse((cx - r, cy - r, cx + r, cy + r), fill=FIRE_L + (120,), outline=FIRE + (255,), width=2)
im.alpha_composite(ov); d = ImageDraw.Draw(im)
# outing loops (thin) and one-more (dotted)
for k, o in ONE.items():
    f = FI[k]; pts = [W2(f["x"], f["y"])] + [W2(IT[i]["x"], IT[i]["y"]) for i in o["seq"]] + [W2(f["x"], f["y"])]
    d.line(pts, fill=COLD, width=3)
    lx, ly = pts[-2]; m_ = IT[o["more"]]; mx, my = W2(m_["x"], m_["y"])
    dashed(d, (lx, ly), (mx, my), GLOW, 3, 7)
PIECE_GREY = (120, 120, 124)
for it in IT:
    x, y = W2(it["x"], it["y"])
    if it["kind"] == "piece":
        d.rectangle((x - 9, y - 4, x + 9, y + 4), fill=PIECE_GREY, outline=INK)
    elif it["kind"] == "cut":
        d.rectangle((x - 8, y - 8, x + 8, y + 8), fill=(255, 255, 255), outline=INK, width=3)
        d.line((x - 8, y - 8, x + 8, y + 8), fill=INK, width=2)
    elif it["kind"] == "body":
        d.ellipse((x - 9, y - 9, x + 9, y + 9), fill=(255, 255, 255), outline=INK, width=3)
        d.text((x - 5, y - 9), "C", font=F(14, True), fill=INK)
    elif it["kind"] == "ammo":
        d.rectangle((x - 10, y - 8, x + 10, y + 8), fill=(255, 255, 255), outline=INK, width=3)
        d.text((x - 5, y - 9), "A", font=F(14, True), fill=INK)
    elif it["kind"] == "locker":
        d.rectangle((x - 9, y - 9, x + 9, y + 9), fill=INK); d.text((x - 5, y - 9), "L", font=F(14, True), fill=(255, 255, 255))
    else:
        d.ellipse((x - 10, y - 10, x + 10, y + 10), fill=(70, 70, 74), outline=INK, width=2)
        d.text((x - 5, y - 9), "B", font=F(14, True), fill=(255, 255, 255))
# per-fire outing labels
OFF = {"F1": (-385, -20), "F3": (-250, -10), "F4": (40, -10), "F5": (40, -16), "F6": (-245, -40), "F7": (40, -50),
       "F9": (-220, 30), "F10": (25, 22), "F8": (40, -10)}
for k, o in ONE.items():
    f = FI[k]; x, y = W2(f["x"], f["y"]); dx, dy = OFF[k]
    wood = sum(WOOD.get(IT[i]["kind"], 0) for i in o["seq"]); fd = sum(1 for i in o["seq"] if IT[i]["kind"] in FINDK)
    what = ", ".join(x_ for x_ in (("%d wood" % wood) if wood else "", ("%d find%s" % (fd, "s" if fd > 1 else "")) if fd else "") if x_)
    if k == "F1": d.line((x + dx + 200, y + dy + 30, x - f["r"] * s, y), fill=FIRE, width=2)
    label(d, x + dx, y + dy, "%s  out %s" % (k, f["dies"]), FIRE, 16)
    label(d, x + dx, y + dy + 22, "%s: %.0f s, back at %.0f" % (what, o["dur"], o["w"]), COLD, 15)
    label(d, x + dx, y + dy + 42, "one more: +%.0f s, %.0f" % (o["extra"], o["w2"]), GLOW, 15)
# ---- first-night action (director 12-22): patrol routes, fight spots
ROUTES = [("A", [(80, 52), (40, 34), (20, 14), (9, 4)], "PATROL 1  about 21:10, 3-5 weak units",
           "route A: past F7 and F6, in his wake view", (330, -95)),
          ("B", [(90, -14), (58, -6), (36, 2), (22, 4)], "PATROL 2 (maybe)  about 23:00",
           "route B: past F10, or route C", (-300, 120)),
          ("C", [(10, -104), (18, -80), (17, -44), (14, -16)], "route C: up the skid trail,", "past F8, F5 and F3", (-300, 70))]
for k_, pts, t1, t2, (ox, oy) in ROUTES:
    q = [W2(*p_) for p_ in pts]
    for a_, b_ in zip(q[:-2], q[1:-1]): dashed(d, a_, b_, INK, 4, 12)
    arrow(d, q[-2], q[-1], INK, 4, 16)
    x0, y0 = q[0]; x0 = min(max(x0, 20), P - 20); y0 = min(max(y0, 20), P - 20)
    lx_, ly_ = min(max(x0 + ox, 10), P - 330), min(max(y0 + oy, 10), P - 60)
    label(d, lx_, ly_, t1, INK, 16); label(d, lx_, ly_ + 22, t2, GREY, 15)
FIGHT = [((15.5, 4.5), "FIGHT SPOT 1: on the hold's roof", "about 3 m up (guess), hull for cover,", "ammo case below; 10 m out of F1's ring", (278, -121)),
         ((9.5, -28.5), "FIGHT SPOT 2: behind the torn engine", "inside F3's ring: warm, low,", "no height (only while F3 lasts)", (-545, 314))]
for (fx_, fy_), t1, t2, t3, (ox, oy) in FIGHT:
    x, y = W2(fx_, fy_)
    d.polygon([(x, y - 16), (x + 14, y + 10), (x - 14, y + 10)], fill=INK, outline=(255, 255, 255))
    d.line((x, y, x + ox + 10, y + oy + 30), fill=INK, width=2)
    label(d, x + ox, y + oy, t1, INK, 16); label(d, x + ox, y + oy + 22, t2, GREY, 15); label(d, x + ox, y + oy + 42, t3, GREY, 15)
# fire labels again, on top of the patrol routes
for k, o in ONE.items():
    f = FI[k]; x, y = W2(f["x"], f["y"]); dx, dy = OFF[k]
    wood = sum(WOOD.get(IT[i]["kind"], 0) for i in o["seq"]); fd = sum(1 for i in o["seq"] if IT[i]["kind"] in FINDK)
    what = ", ".join(x_ for x_ in (("%d wood" % wood) if wood else "", ("%d find%s" % (fd, "s" if fd > 1 else "")) if fd else "") if x_)
    label(d, x + dx, y + dy, "%s  out %s" % (k, f["dies"]), FIRE, 16)
    label(d, x + dx, y + dy + 22, "%s: %.0f s, back at %.0f" % (what, o["dur"], o["w"]), COLD, 15)
    label(d, x + dx, y + dy + 42, "one more: +%.0f s, %.0f" % (o["extra"], o["w2"]), GLOW, 15)
bx, by = 30, P - 40; d.line((bx, by, bx + 20 * s, by), fill=INK, width=4); label(d, bx, by - 26, "20 m", INK, 16, box=False)

H = P + 1000
SH = Image.new("RGB", (P + 1140, H), BG); e = ImageDraw.Draw(SH)
e.text((24, 16), "LD-CRASH-3 update 5   Time in the open: collect or go back to the fire, and a first small fight", font=F(32, True), fill=INK)
e.text((24, 60), "Today's tight field and cold rule. Plan at 21:00, full bar, walking 1.7 m/s. Blue loop: the best single outing from each fire before shivering. Red dashes: the one more that tempts him.", font=F(17), fill=GREY)
SH.paste(im.convert("RGB"), (20, 100)); e.rectangle((20, 100, 20 + P, 100 + P), outline=INK, width=2)
# legend under the plan
ly = 100 + P + 16; lx = 24
LEG = [("piece", "loose wreck piece: 3 s, 1 wood"), ("cut", "crate or pallet: axe, 3 cuts, 18 s, 3 wood"),
       ("body", "dead crewman: search 6 s, coat"), ("bag", "thrown kit bag: search 6 s (NEW)"), ("locker", "locker: search 6 s"), ("ammo", "ammo case: open 6 s"), ("fight", "fight spot")]
for i, (k_, t_) in enumerate(LEG):
    x = lx + (i % 3) * 430; y = ly + (i // 3) * 34
    fake = dict(kind=k_)
    if k_ == "piece": e.rectangle((x, y + 6, x + 18, y + 14), fill=PIECE_GREY, outline=INK)
    elif k_ == "cut": e.rectangle((x + 1, y + 1, x + 17, y + 17), fill=(255, 255, 255), outline=INK, width=3); e.line((x + 1, y + 1, x + 17, y + 17), fill=INK, width=2)
    elif k_ == "body": e.ellipse((x, y, x + 18, y + 18), fill=(255, 255, 255), outline=INK, width=3); e.text((x + 4, y), "C", font=F(14, True), fill=INK)
    elif k_ == "ammo": e.rectangle((x - 1, y + 1, x + 19, y + 17), fill=(255, 255, 255), outline=INK, width=3); e.text((x + 4, y), "A", font=F(14, True), fill=INK)
    elif k_ == "fight": e.polygon([(x + 9, y - 2), (x + 20, y + 18), (x - 2, y + 18)], fill=INK)
    elif k_ == "locker": e.rectangle((x, y, x + 18, y + 18), fill=INK); e.text((x + 4, y), "L", font=F(14, True), fill=(255, 255, 255))
    else: e.ellipse((x - 1, y - 1, x + 19, y + 19), fill=(70, 70, 74)); e.text((x + 4, y), "B", font=F(14, True), fill=(255, 255, 255))
    e.text((x + 28, y - 1), t_, font=F(16), fill=INK)
# warmth chart: careful vs greedy, 20:00 to midnight
cx0, cy0, cw, ch = 70, ly + 200, P - 80, 220
e.text((24, cy0 - 90), "His warmth through the evening (simulated on this plan, real rule): careful vs greedy", font=F(19, True), fill=INK)
e.rectangle((cx0, cy0, cx0 + cw, cy0 + ch), fill=(255, 255, 255), outline=INK)
TX = lambda t: cx0 + t / 200.0 * cw; TY = lambda w: cy0 + ch - w / 100.0 * ch
for wv, col, t_ in ((SHIVER, COLD, "shiver 45"), (DANGER, GLOW, "danger 25")):
    e.line((cx0, TY(wv), cx0 + cw, TY(wv)), fill=col, width=1); e.text((cx0 + cw - 90, TY(wv) - 20), t_, font=F(15), fill=col)
for hh in range(20, 25):
    x = TX((hh - 20) * CLOCK); e.line((x, cy0 + ch, x, cy0 + ch + 6), fill=INK, width=2)
    e.text((x - 20, cy0 + ch + 8), "%02d:00" % (hh % 24), font=F(15), fill=INK)
for run, col in ((CAREFUL, COLD), (GREEDY, GLOW)):
    pts = [(TX(t), TY(w)) for t, w in run["curve"] if t <= 200]
    e.line(pts, fill=col, width=3)
e.text((cx0, cy0 - 50 + 0), "blue: careful, %d wood + %d finds, no health lost" % (CAREFUL["wood"], CAREFUL["finds"]), font=F(15, True), fill=COLD)
e.text((cx0 + 560, cy0 - 50), "red: greedy, %d wood + %d finds, about %.0f health lost (1 a second at 0: guess)" % (GREEDY["wood"], GREEDY["finds"], GREEDY["hp"]), font=F(15, True), fill=GLOW)
e.text((cx0, cy0 + ch + 30), "Play time: 20:00 to midnight is 200 s. The evening has about half of that in the open whatever he does: the refill (1.75 a second) is as slow as the loss.", font=F(15), fill=GREY)

# text column
tot_w = sum(WOOD.get(i["kind"], 0) for i in IT); tot_f = sum(1 for i in IT if i["kind"] in FINDK)
tot_h = sum(TIME[i["kind"]] for i in IT)
X, Wc = P + 50, SH.width - P - 80


def column(d, X, y, items, width, sz=17):
    for head, body in items:
        if head.startswith("#"):
            y += 6; d.text((X, y), head[1:], font=F(23, True), fill=INK); y += 34; continue
        if head: d.text((X, y), head, font=F(18, True), fill=INK); y += 25
        y = para(d, X, y, body, width, sz) + 9
    return y


TXT = [
 ("#What lies out there tonight (%d things)" % len(IT), ""),
 ("Wood", "20 loose wreck pieces (3 s each) strewn between the rings and beyond, and 19 crates and pallets to cut with the axe (18 s for 3 pieces): the pallet spill by the wake fire, the ramp crates, 5 thrown crates, the hold crate, the cabin floor. %d pieces of wood in all." % tot_w),
 ("Finds", "7 dead crew to search for coats (the hold, the seat row, the wing, the engine, the nose), the galley's blankets, the tail's ammo locker, 4 thrown ammo cases, and 6 thrown kit bags (gloves, scarf, tins, matches, goggles, a flare). %d finds." % tot_f),
 ("All of it", "Taking everything is %.0f s of handling alone, before any walking. The evening has about 100 s in the open. He gets a third at best, so he must choose." % tot_h),
 ("New art or a decision", "Kit bags: new art, and what gloves, scarf, tins, goggles and a flare do is not decided. Thrown crates and loose pieces: today's 48 loose debris pieces and crates can be moved, no new art. Bodies, lockers: in the field already."),
 ("#The choice, from each fire", ""),
 ("One outing", "At 21:00 a full bar gives 33 s before shivering: about 25 m out and back with one pick-up. The blue loops show the best one from each fire; the labels say what it brings and his warmth when back."),
 ("One more", "The red dashes are what lies just past it: a kit bag, a body, a crate. Each costs 5-35 s more: the near ones bring him back shivering (31-44), the far ones in danger (9-14). That is the temptation: it is in sight, and his bar has not yet dropped to shivering."),
 ("Wood or finds", "Wood is safe and close: the pallet spill is 9 m from the wake fire, the ramp crates just beside F9. The finds lie farther out: the kit bags, the tail locker, the galley 16 m past F3."),
 ("#First-night action (small, winnable by anyone)", ""),
 ("Waking", "Rifle and about two magazines. Patrol 1 (3-5 weak units) comes about a minute of play after waking (21:10), by route A: from the north-east past F7 and F6, in front of him as he wakes facing the nose. He sees them in the fire light before they reach him."),
 ("Later", "Maybe a slightly bigger group about 23:00, by route B (past F10, from the east) or route C (up the skid trail past F8, F5, F3, lit all the way). Nothing after midnight: the blizzard ends the action with the hopping."),
 ("Where he fights", "Spot 1, the hold's roof: about 3 m up, the hull as cover, an ammo case below, overlooking routes A and B. It is 10 m outside F1's ring, so a 20 s fight there costs about a third of his bar. Spot 2, behind the torn engine: warm (inside F3's ring) but low and only until 22:40. Height or warmth: he cannot have both."),
 ("How a fight pulls him from the fire", "The good spot is out in the cold; the fallen units and the thrown ammo cases (5 in all: the hold, the tail locker, north-east, east and south-west) lie past the rings, so after a fight he is tempted to gather ammo while already cold. A fight in the cold plus one more case is the greedy outing."),
 ("#How hard it reads", ""),
 ("Careful", "He goes back every time he starts to shiver. The simulation ends the evening with %d wood (about %d to dawn are needed: a fed piece burns 3.3-3.8 h) and %d finds, no health lost." % (CAREFUL["wood"], 3, CAREFUL["finds"])),
 ("Greedy", "He stays for one more every time and walks back with an empty bar: %d wood, %d finds, and about %.0f health lost. He lives. Greed buys only a little more, because the refill takes as long as the outing." % (GREEDY["wood"], GREEDY["finds"], GREEDY["hp"])),
 ("Fires dying on the way back", "Kept as in updates 3 and 4: F8 goes out first (21:30), F3 glows red and cold after 22:40. An outing that ends at a dead fire turns a safe trip into a greedy one."),
 ("#Cons first", ""),
 ("Patrol timing", "'A few minutes after waking' does not fit: the whole evening is 3 min 20 s of play. I put patrol 1 at about 1 minute. The fight numbers (20 s, 3 m roof) are guesses."),
 ("Short evening", "20:00 to midnight is 200 s of play: 3 to 5 outings. The choice comes up only a few times; most of the 10-minute night is spent in the hull, where blizzard outings last about 18 s (shiver at 31-35 m one way)."),
 ("Mild", "Greed buys little and costs little (6 health), because the refill is as slow as the loss. That fits 'not that hard'; the scare comes from a dead fire at the end of an outing, not from the cold."),
 ("Guesses", "6 s a cut and 3 cuts a crate, 1 health a second at 0, no carry limit, every position, the bag contents. I used a 1.75 refill all evening; Coder 3 measured 1.4 by 23:00, so late outings cost more. If a coat slows the loss, the first coats change every number here."),
 ("#Needs", ""),
 ("Coder 3", "Measured pick-up, search and cut times; patrol units' speed, health and damage so the fight stays short and winnable; can he mantle onto the hold's roof; health lost a second at 0; does a coat slow the loss; a carry limit or none; fire lives set by smallOutHours in the order on this plan (no log fires on the crash fires)."),
 ("Art", "One kit-bag prop. The loose pieces and crates are today's 48 debris pieces and crates, moved to these spots."),
 ("Decision", "What gloves, scarf, tins, goggles, matches and a flare do. Until then the bags can hold coats or wood."),
]
yy = column(e, X, 104, TXT, Wc)
SH = SH.crop((0, 0, SH.width, min(H, max(yy + 30, cy0 + ch + 70))))
SH.save(os.path.join(OD, "LD-CRASH-3_v5_collect.png")); print("sheet", SH.size)
