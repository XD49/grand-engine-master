# LD-CRASH-3 update 6: the update 5 sheet on Coder 3's measured values (WORLD-CW-16/17, 12-23) and on the laid
# model: the tail and F5 are where CrashSite_v02 has them, fight spots he can get onto (Space climb 1.10 m),
# real walk / pick / cut / search times, the real evening cold (not free at 20:00), armful of 10 sticks, the patrol.
# Out: reports/level/ld-crash-3/LD-CRASH-3_v6_collect.png. Run make_ld_crash3.py first (ld_crash3_v5.py no longer
# reproduces the update 5 sheet: the plan under it has changed).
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
V = 1.9                           # walk m/s (measured 1.8-2.0)
PICK, CUT, SEARCH = 1.0, 3.0, 1.5 # s: pick-up (instant in game, 1 s for a person), axe cut (2 swings), search hold
ARMFUL = 10                       # cut sticks in one armful (measured)
END = 180.0                       # 23:36: the blizzard starts, the open field is over
SHIVER, DANGER = 45.0, 25.0
HP_RATE = 1.0                     # health/s once warmth is 0 (my guess; not measured)
POLICY = os.environ.get("V5_POLICY", "rate")
FIGHT_S, FIGHT_AT = 15.0, 71.0    # a fight (bot: 13.5-17.5 s); the units are 25 m from him 71 s after waking (axe taken)


def gm(s): return 20 * 60 + s * 60.0 / CLOCK          # play s from 20:00 -> game minute


def interp(m, pts):
    if m <= pts[0][0]: return pts[0][1]
    for (a, va), (b, vb) in zip(pts, pts[1:]):
        if m <= b: return va + (vb - va) * (m - a) / (b - a)
    return pts[-1][1]


LOSS_T = [(1200, 1.40), (1245, 1.56), (1290, 1.71), (1350, 1.87), (1410, 1.98)]     # measured, CW-16/17
FILL_T = [(1200, 2.9), (1230, 2.9), (1245, 1.77), (1290, 1.62), (1350, 1.49), (1410, 1.34)]   # 55 / refill seconds


def loss(s): return 0.0 if s < 5 else (3.0 if s >= END else interp(gm(s), LOSS_T))


def refill(s): return interp(gm(s), FILL_T)


REFILL = 1.6                      # only for rough words; the simulation uses refill(s)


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
add("ammo", 15.6, -43.2, "tail: ammo case")
for x, y, n in [(17.5, 6.5, "hold: ammo case"), (40, 24, "thrown ammo case"), (-22, -37, "thrown ammo case"),
                (61, -12, "thrown ammo case")]:
    add("ammo", x, y, n)
for x, y, n in [(33, -27, "gloves"), (-31, -40, "scarf"), (46, -5, "tins"), (5, -84, "matches"), (-46, -20, "goggles"),
                (59, 27, "flare")]:
    add("bag", x, y, "kit bag: " + n, new="new art + use")
TIME = {"piece": CUT + PICK, "cut": 3 * CUT + PICK, "body": SEARCH, "bag": SEARCH, "locker": SEARCH, "ammo": PICK}
WOOD = {"piece": 2, "cut": 6}          # sticks: a piece cuts into 2 (measured); a crate into 6 (guess)
FINDK = ("body", "bag", "locker", "ammo")
VAL = lambda it: WOOD.get(it["kind"], 0) / 2.0 + (2 if it["kind"] in FINDK else 0)


def d2f(it, f): return max(0.0, math.hypot(it["x"] - f["x"], it["y"] - f["y"]) - f["r"])


for it in IT:   # sanity: nothing inside a ring unless meant
    for k, f in FI.items():
        if math.hypot(it["x"] - f["x"], it["y"] - f["y"]) < f["r"]: print("inside ring", k, it["note"])
print("items", len(IT), "wood pieces", sum(WOOD.get(i["kind"], 0) for i in IT),
      "finds", sum(1 for i in IT if i["kind"] in FINDK),
      "handling s", sum(TIME[i["kind"]] for i in IT))


def warm_at(k, s): return k in FI and gm(s) < WARM_UNTIL[k]


def best_outing(start, s0, w0, left, limit, maxn=4, pool=11, policy="rate"):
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
                if not warm_at(e, s0 + dur) or s0 + dur > END: continue
                if sum(WOOD.get(IT[i]["kind"], 0) for i in seq) > ARMFUL: continue
                w = w0 - drain(s0, dur)
                if limit >= 0 and w < limit: continue
                hp = 0.0
                if limit < 0:
                    if w < 0:
                        hp = -w / loss(s0 + dur) * HP_RATE
                        if hp > -limit: continue
                    w = max(w, 0)
                val = sum(VAL(IT[i]) for i in seq)
                ref = (100 - w) / refill(s0 + dur)
                score = ((val, -dur) if policy == "fill" else (val / (dur + ref), -dur)) if n else (-1, -dur)
                if best is None or score > best[0]:
                    best = (score, seq, e, dur, w, hp, ref)
    return best


def evening(limit, label_, fight, policy):
    left = set(range(len(IT))); s, w, at, hp = 0.0, 100.0, "F1", 0.0
    log, wood, finds, ammo, curve, fought = [], 0, 0, 0, [(0.0, 100.0)], None
    while s < END:
        if fought is None and s >= FIGHT_AT - (14 if fight == "fire" else 30):
            # patrol 1. Careful: he sees them coming, waits by the fire and fights there (no warmth lost, measured).
            # Greedy: caught in the open, he stays out until they come and fights there.
            if fight == "open":
                dur = max(FIGHT_AT - s, 0) + FIGHT_S
                for t_ in range(1, int(dur) + 1): curve.append((s + t_, max(w - drain(s, t_), 0)))
                w -= drain(s, dur); s += dur
                if w < 0: hp += -w / loss(s) * HP_RATE; w = 0
            else:
                if s < FIGHT_AT: curve.append((FIGHT_AT, w)); s = FIGHT_AT
                w = min(100, w + refill(s) * FIGHT_S); s += FIGHT_S; curve.append((s, w))
            fought = hm(gm(FIGHT_AT))
            r_ = (100 - w) / refill(s); curve.append((s + r_, 100.0)); s += r_; w = 100.0
            continue
        b = best_outing(at, s, w, left, limit, policy=policy)
        if b is None: break
        sc, seq, e, dur, w_end, hpl, ref = b
        if not seq and sc[0] < 0 and log and log[-1][2] == e: break
        log.append((hm(gm(s)), [IT[i]["note"] for i in seq], e, round(dur), round(w_end), round(hpl)))
        for i in seq:
            left.discard(i); wood += WOOD.get(IT[i]["kind"], 0); finds += IT[i]["kind"] in FINDK; ammo += IT[i]["kind"] == "ammo"
        for t_ in range(1, int(dur) + 1): curve.append((s + t_, max(w - drain(s, t_), 0)))
        s += dur; w = w_end; hp += hpl; at = e
        ref = min((100 - w) / refill(s), max(END - s, 0))
        curve.append((s + ref, w + ref * refill(s))); w = min(100.0, w + ref * refill(s)); s += ref
    print(label_, "sticks", wood, "finds", finds, "ammo", ammo, "hp", round(hp), "ends at", at, "fight", fought)
    for r in log: print("  ", r)
    return dict(log=log, wood=wood, finds=finds, ammo=ammo, hp=hp, at=at, curve=curve, left=left, fought=fought)


CAREFUL = evening(SHIVER, "careful", "fire", "rate")
GREEDY = evening(-10.0, "greedy", "open", "fill")

# ---------------- one outing from each fire at 21:00 (full bar, 1.65 a second): what it takes, and one more
S21 = (21 * 60 - 20 * 60) * CLOCK / 60.0; L21 = 1.62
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
            w = 100 - L21 * dur
            if w < SHIVER or sum(WOOD.get(IT[i]["kind"], 0) for i in seq) > ARMFUL: continue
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
    ONE[k] = dict(seq=seq, dur=dur, w=w, more=more[0], extra=more[1], w2=w - L21 * more[1])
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
OFF = {"F1": (-385, -20), "F3": (-290, -30), "F4": (50, -30), "F5": (45, 20), "F6": (-245, -40), "F7": (-420, -70),
       "F9": (-225, 48), "F10": (25, 22), "F8": (40, -10)}
for k, o in ONE.items():
    f = FI[k]; x, y = W2(f["x"], f["y"]); dx, dy = OFF[k]
    wood = sum(WOOD.get(IT[i]["kind"], 0) for i in o["seq"]); fd = sum(1 for i in o["seq"] if IT[i]["kind"] in FINDK)
    what = ", ".join(x_ for x_ in (("%d sticks" % wood) if wood else "", ("%d find%s" % (fd, "s" if fd > 1 else "")) if fd else "") if x_)
    if k in ("F1", "F7"): d.line((x + dx + 200, y + dy + 30, x - f["r"] * s, y), fill=FIRE, width=2)
    label(d, x + dx, y + dy, "%s  out %s" % (k, f["dies"]), FIRE, 16)
    label(d, x + dx, y + dy + 22, "%s: %.0f s, back at %.0f" % (what, o["dur"], o["w"]), COLD, 15)
    label(d, x + dx, y + dy + 42, "one more: +%.0f s, %.0f" % (o["extra"], o["w2"]), GLOW, 15)
# ---- first-night action (director 12-22): patrol routes, fight spots
ROUTES = [("A", [(53, 44), (38, 33), (20, 14), (9, 4)], "PATROL 1: 4 units appear here, 69 m from him",
           "45 s after he takes the axe (or 75 s after waking)", (60, -70)),
          ("B", [(90, -14), (58, -6), (36, 2), (22, 4)], "GROUP 2: 7 units at 22:30, route B",
           "past F10 (built, OFF by default)", (-330, 62)),
          ("C", [(10, -104), (18, -80), (18, -52), (16, -40)], "route C (spare): up the skid trail;", "dark for 58 m between F8 and F5", (-300, 70))]
for k_, pts, t1, t2, (ox, oy) in ROUTES:
    q = [W2(*p_) for p_ in pts]
    for a_, b_ in zip(q[:-2], q[1:-1]): dashed(d, a_, b_, INK, 4, 12)
    arrow(d, q[-2], q[-1], INK, 4, 16)
    x0, y0 = q[0]; x0 = min(max(x0, 20), P - 20); y0 = min(max(y0, 20), P - 20)
    lx_, ly_ = min(max(x0 + ox, 10), P - 20 - max(d.textlength(t1, font=F(16, True)), d.textlength(t2, font=F(15, True)))), min(max(y0 + oy, 10), P - 60)
    label(d, lx_, ly_, t1, INK, 16); label(d, lx_, ly_ + 22, t2, GREY, 15)
FIGHT = [((10.6, 6.0), "FIGHT SPOT 1: the bench stack by the hold", "0.9 m up: one Space climb. Hull wall behind,", "ammo case 7 m away; 8 m out of F1's ring", (300, -40)),
         ((33.0, 32.0), "FIGHT SPOT 2: the nose's snow bank", "1.9 m up, a walk-up slope, on route A;", "4 m out of F7's ring, ammo case 10 m", (150, 45)),
         ((3.5, 0.2), "WARM SPOT: beside F1 (or any fire)", "a fight by a fire costs no warmth (measured);", "flat ground, no cover", (-560, 420))]
for (fx_, fy_), t1, t2, t3, (ox, oy) in FIGHT:
    x, y = W2(fx_, fy_)
    d.polygon([(x, y - 16), (x + 14, y + 10), (x - 14, y + 10)], fill=INK, outline=(255, 255, 255))
    d.line((x, y, x + ox + 10, y + oy + 30), fill=INK, width=2)
    label(d, x + ox, y + oy, t1, INK, 16); label(d, x + ox, y + oy + 22, t2, GREY, 15); label(d, x + ox, y + oy + 42, t3, GREY, 15)
# fire labels again, on top of the patrol routes
for k, o in ONE.items():
    f = FI[k]; x, y = W2(f["x"], f["y"]); dx, dy = OFF[k]
    wood = sum(WOOD.get(IT[i]["kind"], 0) for i in o["seq"]); fd = sum(1 for i in o["seq"] if IT[i]["kind"] in FINDK)
    what = ", ".join(x_ for x_ in (("%d sticks" % wood) if wood else "", ("%d find%s" % (fd, "s" if fd > 1 else "")) if fd else "") if x_)
    label(d, x + dx, y + dy, "%s  out %s" % (k, f["dies"]), FIRE, 16)
    label(d, x + dx, y + dy + 22, "%s: %.0f s, back at %.0f" % (what, o["dur"], o["w"]), COLD, 15)
    label(d, x + dx, y + dy + 42, "one more: +%.0f s, %.0f" % (o["extra"], o["w2"]), GLOW, 15)
bx, by = 30, P - 40; d.line((bx, by, bx + 20 * s, by), fill=INK, width=4); label(d, bx, by - 26, "20 m", INK, 16, box=False)

H = P + 1000
SH = Image.new("RGB", (P + 1140, H), BG); e = ImageDraw.Draw(SH)
e.text((24, 16), "LD-CRASH-3 update 6   Time in the open, on measured values and the laid model", font=F(32, True), fill=INK)
e.text((24, 60), "Tail and F5 now where the laid model has them. Plan at 21:00, full bar (34 s to shivering), walking 1.9 m/s. Blue loop: the best single outing from each fire. Red dashes: the one more that tempts him.", font=F(17), fill=GREY)
SH.paste(im.convert("RGB"), (20, 100)); e.rectangle((20, 100, 20 + P, 100 + P), outline=INK, width=2)
# legend under the plan
ly = 100 + P + 16; lx = 24
LEG = [("piece", "loose wreck piece: cut + take 4 s, 2 sticks"), ("cut", "crate or pallet: 3 cuts, 10 s, 6 sticks (guess)"),
       ("body", "dead crewman: search 1.5 s"), ("bag", "kit bag: 1.5 s (goes if Systems is approved)"), ("locker", "locker: search 1.5 s"), ("ammo", "ammo case: tap, 1 s, 1 magazine"), ("fight", "fight spot")]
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
e.rectangle((cx0 + END / 200.0 * cw, cy0 + 1, cx0 + cw - 1, cy0 + ch - 1), fill=(215, 218, 222)); e.text((cx0 + END / 200.0 * cw + 6, cy0 + 6), "blizzard", font=F(15), fill=GREY)
xf_ = cx0 + FIGHT_AT / 200.0 * cw; e.line((xf_, cy0, xf_, cy0 + ch), fill=INK, width=2); e.text((xf_ + 5, cy0 + ch - 22), "patrol 1 on him", font=F(15), fill=INK)
TX = lambda t: cx0 + min(t, 200.0) / 200.0 * cw; TY = lambda w: cy0 + ch - w / 100.0 * ch
for wv, col, t_ in ((SHIVER, COLD, "shiver 45"), (DANGER, GLOW, "danger 25")):
    e.line((cx0, TY(wv), cx0 + cw, TY(wv)), fill=col, width=1); e.text((cx0 + 6, TY(wv) - 20), t_, font=F(15), fill=col)
for hh in range(20, 25):
    x = TX((hh - 20) * CLOCK); e.line((x, cy0 + ch, x, cy0 + ch + 6), fill=INK, width=2)
    e.text((x - 20, cy0 + ch + 8), "%02d:00" % (hh % 24), font=F(15), fill=INK)
for run, col in ((CAREFUL, COLD), (GREEDY, GLOW)):
    pts = [(TX(t), TY(w)) for t, w in run["curve"] if t <= 200]
    e.line(pts, fill=col, width=3)
e.text((cx0, cy0 - 50 + 0), "blue: careful, %d sticks + %d finds, no health lost" % (CAREFUL["wood"], CAREFUL["finds"]), font=F(15, True), fill=COLD)
e.text((cx0 + 560, cy0 - 50), "red: greedy, %d sticks + %d finds, back at 3 warmth, no health lost" % (GREEDY["wood"], GREEDY["finds"]), font=F(15, True), fill=GLOW)
e.text((cx0, cy0 + ch + 30), "Play time: 20:00 to the blizzard (23:36) is 180 s. Careful waits by the fire for the patrol and fights there; greedy is caught in the open.", font=F(15), fill=GREY)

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


one = sorted(ONE.items())
TXT = [
 ("#Changed in update 6", ""),
 ("Plan = the laid model", "The tail lies where CrashSite_v02 has it, so F5 is at (19.0, -31.6), 22 m nearer than my plan had it. The tail ammo case sits at the model's tail marker, 45 m from the wake spot. Con: F5's ring now overlaps F3's, so the two read as one warm place, and south of it the field is dark for 58 m to F8."),
 ("No lead, no free start", "LD-LEAD-1 is closed (no lead to the hull). The evening is not free at 20:00: he loses 1.40 a second from five seconds after waking and shivers after 39 s in the open."),
 ("#What lies out there tonight (%d things)" % len(IT), ""),
 ("Wood: %d sticks" % tot_w, "20 loose wreck pieces: 2 swings (3 s) cut one into 2 sticks, 1 s to take them. 19 crates and pallets: 3 cuts and 6 sticks each (my guess). Uncut pieces go one at a time; cut sticks go 10 to an armful, so every outing is capped at 10 sticks."),
 ("Finds: %d" % tot_f, "7 dead crew (1.5 s each), the galley locker, 5 ammo cases (a tap, 1 magazine each, he carries 6 spare at most), 6 kit bags."),
 ("All of it", "%.0f s of handling alone. The open evening is 180 s of play and about half of it is spent refilling. With real times the finds are quick; the walking and the wood are what cost." % tot_h),
 ("Nothing here can be searched today", "Bodies, lockers, cases and kit bags all need building (Coder 3). Ammo cases are stand-in boxes."),
 ("If Systems' proposal is approved (not decided)", "The 6 B marks go: gloves, scarf and goggles are cut, and the tins, matches and flare move onto the C marks (hold and nose crew) and the A marks. The plan loses nothing else."),
 ("#The choice, from each fire", ""),
 ("One outing", "At 21:00 a full bar gives 34 s before shivering: about 30 m out and back with one stop. The blue loops are the best from each fire; he is back at %d-%d warmth." % (min(o["w"] for _, o in one), max(o["w"] for _, o in one))),
 ("One more", "The red dashes: +%d to +%d s more. He comes back at %d-%d: shivering for the near ones, close to empty for the far crates." % (min(o["extra"] for _, o in one), max(o["extra"] for _, o in one), min(o["w2"] for _, o in one), max(o["w2"] for _, o in one))),
 ("#First-night action", ""),
 ("Patrol 1 (built, b9a3bbf39)", "4 units (first play: 3, bite 8) appear 69 m from him on route A, 45 s after he takes the axe or 75 s after waking. At 2.0-2.35 m/s they reach the 25 m line in about 25 s and him about 15 s later. Health 20: two rifle body shots. He walks 1.8-2.1, so he cannot out-walk them; he can outrun them."),
 ("Fight spots he can get onto", "Spot 1, the bench stack by the hold: 0.9 m, one Space climb (limit 1.10 m), hull wall behind, the hold's ammo case 7 m away, 8 m out of F1's ring. Spot 2, the snow bank the nose dug into: 1.9 m, a walk-up slope, right on route A, 4 m out of F7's ring. Both are in the model; Coder 3 must check they are solid in the game."),
 ("The hold's roof", "3.9-4.2 m up: out of reach. One piece would do it: the 14 m left outer wing leaned against the hold as a ramp (about 17 degrees). I would not: the bank gives height for free."),
 ("How a fight pulls him from the fire", "A fight beside a fire costs no warmth (measured), so the warm spot is safe but flat and open. Height means 4-8 m out of a ring: a 15 s fight there costs about 25 warmth, and the ammo cases lie farther out again."),
 ("#How hard it reads", ""),
 ("Careful", "Turns back at the first shiver, waits by the fire when he sees the patrol. Simulated: %d sticks (about 6 keep the hull fire to dawn: 3 pieces of 3.3-3.8 h) and %d finds, %d of them ammo. No health lost." % (CAREFUL["wood"], CAREFUL["finds"], CAREFUL["ammo"])),
 ("Greedy", "Fills every outing and is caught in the open by the patrol: %d sticks, %d finds, back at 3 warmth, no health lost by cold. Greed gains almost nothing: the evening is only two or three long outings." % (GREEDY["wood"], GREEDY["finds"])),
 ("What can kill him", "Not the cold: the patrol. Four units took a bot that did not shoot from 100 to 25 health in about 10 s."),
 ("#Cons first", ""),
 ("", "The evening is 180 s: 5-6 short outings or 2-3 long ones. F3 and F5 are one place now, so the dying-fire lesson rests on F8, F9 and F10. The simulated fight is a flat 15 s with no bites. Crate sticks, every position and the health rate are my guesses."),
 ("#Needs", ""),
 ("Coder 3", "Bodies, lockers and cases that can be searched; a check that the bench stack and the nose bank can be stood on; health lost a second at 0."),
 ("Art", "Ammo case art (stand-ins today). Kit-bag prop only if the bags stay."),
]
yy = column(e, X, 104, TXT, Wc)
SH = SH.crop((0, 0, SH.width, min(H, max(yy + 30, cy0 + ch + 70))))
SH.save(os.path.join(OD, "LD-CRASH-3_v6_collect.png")); print("sheet", SH.size)
