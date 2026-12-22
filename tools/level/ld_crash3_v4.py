# LD-CRASH-3 update 4: the field against Coder 3's real warmth numbers (WORLD-CW-14, seed 1), in two variants.
#   V1 "wide field, rules as they are": hops sized to the evening numbers (about 62-74 m of cold).
#   V2 "tight field, colder evening": today's field (hops 16-27 m) and the cold it would need.
# Plus a fire-life strip (flames, warm embers 40 min, red glow 1.2 h more) shared by both.
# Run tools/blender/make_ld_crash3.py and tools/level/ld_crash3_sheet.py first (helpers are taken from the latter).
import os, math
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, "ld_crash3_sheet.py"), encoding="utf-8").read()
src = src[:src.index("SHIVER = BUDGET / 2")]
V2_DANGER = 19.0                                   # V2: one way from a full bar to danger (walking, evening)
src = src.replace("BUDGET, BUDGET_COATS = 25.0, 40.0", "BUDGET, BUDGET_COATS = %.1f, 30.0" % V2_DANGER)
G = {"__file__": os.path.join(HERE, "ld_crash3_sheet.py")}
exec(compile(src, "ld_crash3_sheet_head", "exec"), G)
for k in ("FIRES", "PIECES", "F", "label", "dashed", "para", "draw_field", "INK", "GREY", "BG", "SNOW", "FIRE", "FIRE_L",
          "COLD", "OD", "RAW", "PL", "tmin", "ring", "base_plan", "mapper", "fire_labels", "wrap"):
    globals()[k] = G[k]
GLOW = (150, 40, 25)
CLOCK = 50.0                                       # seconds of play per game hour today (Coder 3)
WALK, RUN = 1.85, 2.92


def gap(a, b):
    return math.hypot(a["x"] - b["x"], a["y"] - b["y"]) - a["r"] - b["r"]


def hm(t):                                         # minutes from midnight-of-day -> "hh:mm"
    t = int(round(t)) % (24 * 60); return "%02d:%02d" % (t // 60, t % 60)


def column(d, X, y, items, width, sz=17):
    for head, body in items:
        if head.startswith("#"):
            y += 6; d.text((X, y), head[1:], font=F(23, True), fill=INK); y += 34; continue
        if head:
            d.text((X, y), head, font=F(18, True), fill=INK); y += 25
        y = para(d, X, y, body, width, sz) + 9
    return y


# ============================================================ V2: tight field, colder evening
FI = FIRES
g = {k: round(gap(FI[a], FI[b]), 1) for k, (a, b) in dict(first=("F1", "F6"), f1f3=("F1", "F3"), f3f5=("F3", "F5"),
                                                          f5f4=("F5", "F4"), f3f4=("F3", "F4"), f1f4=("F1", "F4"),
                                                          f5f8=("F5", "F8"), f1f9=("F1", "F9")).items()}
print("V2 gaps", g)
SH2, DA2, EM2 = 14.0, V2_DANGER, 25.0               # V2 needs: shiver / danger / empty, one way, walking
LOSS2 = 55.0 / (SH2 / WALK)                          # warmth a second away from a fire
print("V2 loss a second %.1f (today 1.65)" % LOSS2)


def arrive(m, loss=LOSS2, v=WALK, start=100.0): return start - loss * m / v


P = 1300
im, d, W2, s, fires, reach = draw_field(P, list(FI), "F1", budget=DA2, detail=True)
# lesson 1: the first hop, shiver point
f1, f6, f3, f4, f5 = FI["F1"], FI["F6"], FI["F3"], FI["F4"], FI["F5"]


def along(a, b, m):
    ang = math.atan2(b["y"] - a["y"], b["x"] - a["x"])
    return W2(a["x"] + (a["r"] + m) * math.cos(ang), a["y"] + (a["r"] + m) * math.sin(ang))


def seg(a, b):
    return along(a, b, 0), along(a, b, gap(a, b))


p0, p1 = seg(f1, f6); d.line((p0, p1), fill=COLD, width=6)
ps = along(f1, f6, SH2); d.ellipse((ps[0] - 7, ps[1] - 7, ps[0] + 7, ps[1] + 7), fill=COLD)
label(d, ps[0] - 300, ps[1] - 30, "LESSON 1: first hop %.0f m cold" % g["first"], COLD, 17)
label(d, ps[0] - 300, ps[1] - 8, "shivers from here (%.0f m), arrives at %.0f" % (SH2, arrive(g["first"])), COLD, 15)
# lesson 2: way home from the tail, F3 is a red glow
a, b = seg(f5, f3); d.line((a, b), fill=FIRE, width=6)
x3, y3 = W2(f3["x"], f3["y"]); rr = f3["r"] * s
for k_ in range(3): d.ellipse((x3 - rr - k_ * 5, y3 - rr - k_ * 5, x3 + rr + k_ * 5, y3 + rr + k_ * 5), outline=GLOW, width=3)
label(d, x3 - 345, y3 + 30, "LESSON 2: way home from the tail,", FIRE, 17)
label(d, x3 - 345, y3 + 52, "F3 is a red glow after 22:40: no warmth", GLOW, 15)
label(d, x3 - 345, y3 + 72, "feed it a carried piece, or go on to F4", INK, 15)
xf, yf = W2(f1["x"], f1["y"]); label(d, xf - 175, yf - 10, "F1 out 23:30", FIRE, 16)
S = Image.new("RGB", (P + 1120, P + 120), BG); e = ImageDraw.Draw(S)
e.text((24, 16), "LD-CRASH-3 update 4   V2: tight field (140 x 140 m), colder evening", font=F(32, True), fill=INK)
e.text((24, 60), "Today's field, hops 16-27 m. Plan at 20:45. Rings: crash fire warmth. Dashed circles: out and back before danger (%.1f m past the ring). Hops: one way up to %.0f m." % (DA2 / 2, DA2), font=F(17), fill=GREY)
S.paste(im.convert("RGB"), (20, 100)); e.rectangle((20, 100, 20 + P, 100 + P), outline=INK, width=2)
X, Wc = P + 50, 1120 - 70
V2TXT = [
 ("#What the cold rule must give (one way, walking, evening)", ""),
 ("", "Shivering from %.0f m, danger from %.0f m, bar empty at %.0f m. That is a loss of about %.1f warmth a second away from a fire: %.1f times today's 1.65 at 20:45 (by the 0.104 rule, a felt %.0f)." % (SH2, DA2, EM2, LOSS2, LOSS2 / 1.65, -LOSS2 / 0.104)),
 ("The catch", "Today an open fire already fails at a felt -30 (from midnight). So a colder air alone breaks every crash fire. V2 needs the cold to bite only away from the fires: a crash-site wind that the fire's own heat and the wreck pieces block within the ring, or a fire that refills at least 5 a second (full from danger in about 15 s). Question for Coder 3: which of those is cheaper?"),
 ("Running", "At 1.55 times the reach, a runner shivers from %.0f m: the %.0f m first hop teaches him nothing. Running must cost (tire him, or the cold reads running)." % (SH2 * 1.55, g["first"])),
 ("#The two lessons", ""),
 ("1  Leaving a fire is dangerous", "First hop F1 to F6, %.0f m of cold: he shivers for the last %.0f m and arrives at %.0f warmth. F1 to F3 (%.0f m) arrives at %.0f, at the edge of danger. From F5, F8 burns %.0f m away: out of reach without a plan." % (g["first"], g["first"] - SH2, arrive(g["first"]), g["f1f3"], arrive(g["f1f3"]), g["f5f8"])),
 ("2  Fires do not last the night", "F3's flames end 22:00 (thin wood, about 1.3 cm), its embers warm until 22:40, then glow red until 23:52 and give nothing. He goes south at about 21:00 (two hops, two refills: about 1 game hour today) and loots the tail. Back at F3 after 22:40 he finds a red glow that looks alive and is cold."),
 ("What he does then", "Right: he lays a wreck piece he carried on the embers; it catches within 30 s and he refills. Or he goes on to F4, %.0f m on, still in flames until 23:00. Misread: he stands at the glow and waits; at %.1f a second his bar is gone in 5 s, and the %.0f m to F4 costs health. It scares and hurts; it kills only if he then heads for F1 (%.0f m)." % (g["f3f4"], LOSS2, g["f3f4"], g["f1f3"])),
 ("#The evening and the night", ""),
 ("20:00-20:45, nearly free (37 s of play today)", "He spends it in the core: the axe (2 m from him), the seat-row coat, the hold. The cold comes on while he is still near F1, so his first look out is already a cold one."),
 ("Midnight: the field shrinks to the hull", "The blizzard does it: from 00:00 no open fire keeps him warm, so every crash fire stops counting at once, lit or not. Only his fed fire in the nose holds. The fire lives are set so the last flames (F7 at the nose break) end at midnight too."),
 ("#Costs", ""),
 ("", "Small field, few lights, the stills already show the next fire at these distances. Needs one cold-rule change (the bite away from fire), and running fixed. Walking a hop takes 9-15 s; a refill 15 s if the fire refills at 5 a second."),
]
column(e, X, 104, V2TXT, Wc)
S.save(os.path.join(OD, "LD-CRASH-3_v4_V2_tight.png")); print("V2 sheet", S.size)

# ============================================================ V1: wide field, rules as they are
LOSS_E, LOSS_L = 1.65, 1.9                           # 20:45-21:30, 22:00-23:30 (Coder 3)
SH1 = 55.0 / LOSS_E * WALK                           # about 62 m
V1F = {"F1": (2.0, -1.8, 0.4, "23:30"), "F7": (FI["F7"]["x"], FI["F7"]["y"], 0.7, "00:00"),
       "F3": (10.0, -83.0, 0.8, "22:00"), "F4": (32.0, -72.0, 0.9, "23:00"), "F5": (15.0, -155.0, 0.7, "22:30"),
       "F8": (15.0, -240.0, 0.5, "21:30"), "F9": (-78.0, -25.0, 0.6, "21:45"), "F10": (80.0, 15.0, 0.6, "22:15")}
V1F = {k: dict(id=k, x=v[0], y=v[1], size=v[2], r=ring(v[2]), dies=v[3]) for k, v in V1F.items()}
CORE = [1, 2, 3, 4, 10]
V1P = {5: (40, -62), 6: (14, -90), 7: (16, -161), 8: (-83, -31), 9: (86, 21), 11: (-42, -58), 12: (150, -110),
       13: (-120, -150), 14: (15, -247)}
for p in PIECES:
    if p["id"] in CORE: V1P[p["id"]] = (p["x"], p["y"])
h = {k: round(gap(V1F[a], V1F[b]), 1) for k, (a, b) in dict(f1f3=("F1", "F3"), f3f5=("F3", "F5"), f1f9=("F1", "F9"),
                                                          f1f10=("F1", "F10"), f3f4=("F3", "F4"), f5f4=("F5", "F4"),
                                                          f5f8=("F5", "F8"), f1f7=("F1", "F7")).items()}
print("V1 gaps", h, "shiver %.0f" % SH1)
X0, X1, Y0, Y1 = -135.0, 165.0, 55.0, -262.0          # metres shown
P1 = 1300; sc1 = P1 / (Y0 - Y1)
W1 = lambda x, y: (20 + (x - X0) * sc1, 100 + (Y0 - y) * sc1)
S1 = Image.new("RGB", (P1 + 1120, P1 + 120), BG); e1 = ImageDraw.Draw(S1)
e1.rectangle((20, 100, 20 + (X1 - X0) * sc1, 100 + P1), fill=SNOW, outline=INK, width=2)
# core: crop of the plan render at true scale
cx0, cy0, cx1, cy1 = -22.0, 50.0, 42.0, -14.0
ppm = PL["W"] / PL["ortho"]
plan = Image.alpha_composite(Image.new("RGBA", (PL["W"], PL["W"]), SNOW + (255,)), Image.open(os.path.join(RAW, "plan.png")).convert("RGBA")).convert("RGB")
box = (int((cx0 - PL["cx"]) * ppm + PL["W"] / 2), int((PL["cy"] - cy0) * ppm + PL["W"] / 2),
       int((cx1 - PL["cx"]) * ppm + PL["W"] / 2), int((PL["cy"] - cy1) * ppm + PL["W"] / 2))
core = plan.crop(box).resize((int((cx1 - cx0) * sc1), int((cy0 - cy1) * sc1)), Image.LANCZOS)
S1.paste(core, tuple(int(v) for v in W1(cx0, cy0)))
# fog sight circle around F1
fx, fy = W1(V1F["F1"]["x"], V1F["F1"]["y"]); R = 45 * sc1
for a_ in range(0, 360, 6): e1.arc((fx - R, fy - R, fx + R, fy + R), a_, a_ + 3, fill=GREY, width=2)
label(e1, fx - 80, fy - R - 24, "45 m: the last fire he can see at night", GREY, 15)
# outlying pieces (grey blocks)
for i, (x, y) in V1P.items():
    if i in CORE: continue
    px, py = W1(x, y); e1.rectangle((px - 9, py - 6, px + 9, py + 6), fill=(110, 110, 112))
ov = Image.new("RGBA", S1.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
for k, f in V1F.items():
    x, y = W1(f["x"], f["y"]); r = max(f["r"] * sc1, 6)
    od.ellipse((x - r, y - r, x + r, y + r), fill=FIRE_L + (160,), outline=FIRE + (255,), width=2)
    rr = (f["r"] + SH1 / 2) * sc1
    for a_ in range(0, 360, 8): od.arc((x - rr, y - rr, x + rr, y + rr), a_, a_ + 4, fill=(150, 120, 100, 110), width=1)
S1.paste(Image.alpha_composite(S1.convert("RGBA"), ov).convert("RGB")); e1 = ImageDraw.Draw(S1)


def seg1(a, b):
    A, B = V1F[a], V1F[b]; ang = math.atan2(B["y"] - A["y"], B["x"] - A["x"])
    return (W1(A["x"] + A["r"] * math.cos(ang), A["y"] + A["r"] * math.sin(ang)),
            W1(B["x"] - B["r"] * math.cos(ang), B["y"] - B["r"] * math.sin(ang)))


for a_, b_ in (("F1", "F3"), ("F3", "F5"), ("F1", "F9"), ("F1", "F10")):
    p, q = seg1(a_, b_); dashed(e1, p, q, INK, 3, 9)
    label(e1, (p[0] + q[0]) / 2 + 8, (p[1] + q[1]) / 2 - 9, "%.0f m" % gap(V1F[a_], V1F[b_]), INK, 15)
p, q = seg1("F1", "F3"); e1.line((p, q), fill=COLD, width=6)
A, B = V1F["F1"], V1F["F3"]; ang = math.atan2(B["y"] - A["y"], B["x"] - A["x"])
sp = W1(A["x"] + (A["r"] + SH1) * math.cos(ang), A["y"] + (A["r"] + SH1) * math.sin(ang))
e1.ellipse((sp[0] - 7, sp[1] - 7, sp[0] + 7, sp[1] + 7), fill=COLD)
label(e1, sp[0] - 300, sp[1] - 20, "LESSON 1: first hop %.0f m cold" % h["f1f3"], COLD, 17)
label(e1, sp[0] - 300, sp[1] + 2, "shivers from %.0f m, arrives at %.0f" % (SH1, 100 - LOSS_E * h["f1f3"] / WALK), COLD, 15)
dashed(e1, *seg1("F5", "F8"), COLD, 3, 7)
q8 = seg1("F5", "F8"); label(e1, q8[0][0] + 14, (q8[0][1] + q8[1][1]) / 2, "F8 %.0f m: out of reach" % h["f5f8"], COLD, 15)
x3, y3 = W1(V1F["F3"]["x"], V1F["F3"]["y"])
for k_ in range(3): e1.ellipse((x3 - 12 - k_ * 5, y3 - 12 - k_ * 5, x3 + 12 + k_ * 5, y3 + 12 + k_ * 5), outline=GLOW, width=3)
label(e1, x3 - 330, y3 - 12, "LESSON 2: F3 glows red, cold,", FIRE, 17)
label(e1, x3 - 330, y3 + 10, "when he wants his second refill", GLOW, 15)
for k, f in V1F.items():
    x, y = W1(f["x"], f["y"])
    ox_ = {"F1": -150, "F3": -150}.get(k, 14); oy_ = {"F1": -8, "F3": 34}.get(k, 8)
    label(e1, x + ox_, y + oy_, "%s out %s" % (k, f["dies"]), FIRE, 15)
for i, (x, y) in V1P.items():
    px, py = W1(x, y); R_ = 12
    e1.ellipse((px - R_, py - R_, px + R_, py + R_), fill=(255, 255, 255), outline=INK, width=2)
    t = str(i); w = e1.textlength(t, font=F(14, True)); e1.text((px - w / 2, py - 8), t, font=F(14, True), fill=INK)
# scale bar
bx, by = 40, 100 + P1 - 40; e1.line((bx, by, bx + 50 * sc1, by), fill=INK, width=4); label(e1, bx, by - 26, "50 m", INK, 16, box=False)
e1.text((24, 16), "LD-CRASH-3 update 4   V1: wide field (about 290 x 310 m), warmth rules as they are", font=F(32, True), fill=INK)
e1.text((24, 60), "Hops sized to Coder 3's evening numbers. The hull core (wake, hold, nose, seat row, pallets, cabin floor) is one warm zone; dashed circles: out and back before shivering (%.0f m past a ring)." % (SH1 / 2), font=F(17), fill=GREY)
# a tail trip at today's clock
t = 20 * 60 + 45; log = []
for leg, m, loss in (("F1 to F3", h["f1f3"], LOSS_E), ("F3 to F5", h["f3f5"], LOSS_L)):
    walk = m / WALK; arr = 100 - loss * walk; fill = (100 - arr) / 1.75
    t += (walk + fill) / CLOCK * 60; log.append((leg, walk, arr, fill, hm(t)))
print("V1 trip", log)
X = (X1 - X0) * sc1 + 60; Wc = S1.width - X - 30
V1TXT = [
 ("#What it costs, honestly", ""),
 ("Field size", "About 290 x 310 m instead of 140 x 140. The hull core stays as it is (all of it inside the free out-and-back of F1); every outlying piece moves out 60-160 m. Each hop stop needs its own light and its own art."),
 ("Can he see the next fire?", "No. Hops are %.0f-%.0f m; my stills read a flame to about 45-50 m in the night fog and the nose goes at 41 m. He would walk 30 m blind on every hop. It needs a beacon that carries 80 m: a tall lit smoke column, or a fuel fire flaring every so often." % (min(h["f1f3"], h["f3f5"], h["f1f10"]), max(h["f1f3"], h["f1f9"]))),
 ("Walking time and the clock", "A hop is %.0f s of walking and a refill %.0f s: %.1f game hours a stop at 50 s an hour. Leaving at 20:45, he reaches F3 and refills by %s and the tail (F5) by %s. A tail trip and the way home do not fit before midnight at all. V1 only works with a much slower night clock." % (log[0][1], log[0][3], (log[0][1] + log[0][3]) / CLOCK, log[0][4], log[1][4])),
 ("Running", "A runner covers the %.0f m first hop in %.0f s and arrives at about %.0f warmth, no shiver. Lesson 1 is lost on anyone who runs." % (h["f1f3"], h["f1f3"] / RUN, 100 - LOSS_E * h["f1f3"] / RUN)),
 ("#The two lessons in V1", ""),
 ("1  Leaving a fire is dangerous", "First hop F1 to F3, %.0f m of cold: shivering from %.0f m, arrives at %.0f. Ring 1 (F3, F9, F10) is one hop each, ring 2 (the tail, F5) two, the impact scar (F8, %.0f m past F5) out of reach." % (h["f1f3"], SH1, 100 - LOSS_E * h["f1f3"] / WALK, h["f5f8"])),
 ("2  Fires do not last the night", "There is no time for a way home through a dead stop. The lesson moves: he refills at F3 at 21:30, loots the engine, and wants a second refill before the long walk home; by then F3's flames are out (22:00) and soon only glow red. He sets off home low, or feeds the embers a piece he cut."),
 ("20:00-20:45, nearly free", "In V1 he could walk the first 70 m hop in it for free. So the free time must be used in the core (axe, coat, wood to the nose), or the lesson is lost to whoever leaves at once."),
 ("Midnight", "As in V2: the blizzard ends all hopping; the field shrinks to his fed fire in the nose."),
]
column(e1, X, 104, V1TXT, Wc)
S1.save(os.path.join(OD, "LD-CRASH-3_v4_V1_wide.png")); print("V1 sheet", S1.size)

# ============================================================ fire lives (both variants)
ORDER = sorted(FI, key=lambda k: tmin(FI[k]["dies"]))
T0, T1 = 20 * 60, 26 * 60 + 30
LW, RW, RH = 240, 1500, 46
S3 = Image.new("RGB", (LW + RW + 60, 140 + RH * len(ORDER) + 200), BG); e3 = ImageDraw.Draw(S3)
e3.text((24, 16), "LD-CRASH-3 update 4   Fire lives (both variants; flames set by wood thickness, Coder 3)", font=F(28, True), fill=INK)
e3.text((24, 56), "Orange: flames (warm). Light orange: embers still warm him (about 40 min). Dark red: glows, gives nothing (1.2 h). Grey band: blizzard, no open fire holds.", font=F(17), fill=GREY)
TX = lambda t: LW + (t - T0) / (T1 - T0) * RW
top = 100
e3.rectangle((TX(24 * 60), top, TX(T1), top + RH * len(ORDER) + 10), fill=(215, 218, 222))
for hh in range(20, 27):
    x = TX(hh * 60); e3.line((x, top, x, top + RH * len(ORDER) + 10), fill=(200, 200, 204), width=1)
    e3.text((x - 20, top + RH * len(ORDER) + 16), "%02d:00" % (hh % 24), font=F(16), fill=INK)
THICK = lambda k: 1.1 + (tmin(FI[k]["dies"]) - (21 * 60 + 30)) / 150.0 * 0.8
for i, k in enumerate(ORDER):
    y = top + 8 + i * RH; out = tmin(FI[k]["dies"])
    NM = {"F1": "his wake fire", "F6": "fuel drums", "F7": "nose break", "F4": "wing fuel"}
    e3.text((24, y + 6), "%s  %s" % (k, NM.get(k, FI[k].get("note", ""))), font=F(16, True), fill=INK)
    e3.rectangle((TX(T0), y + 4, TX(out), y + RH - 12), fill=FIRE)
    e3.rectangle((TX(out), y + 4, TX(min(out + 40, T1)), y + RH - 12), fill=FIRE_L)
    e3.rectangle((TX(out + 40), y + 4, TX(min(out + 40 + 72, T1)), y + RH - 12), fill=GLOW)
    e3.text((TX(out) - 130, y + 8), "out %s  %.1f cm" % (FI[k]["dies"], THICK(k)), font=F(15, True), fill=(255, 255, 255))
yb = top + RH * len(ORDER) + 50
para(e3, 24, yb, "Thickness is my estimate from Coder 3's two ends (1.1 cm = 21:30, 1.9 cm = 24:00). One fed piece adds 3.3-3.8 game hours to any fire, so a fire he feeds outlasts every crash fire. At today's 50 s a game hour, the whole bar from 20:00 to midnight is 3 min 20 s of play.", LW + RW, 17)
S3 = S3.crop((0, 0, S3.width, yb + 70)); S3.save(os.path.join(OD, "LD-CRASH-3_v4_fire_lives.png")); print("fire lives", S3.size)
