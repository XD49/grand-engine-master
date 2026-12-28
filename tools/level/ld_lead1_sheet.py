# LD-LEAD-1 sheets: one sheet per option (plan + night still + notes) and a compare sheet with the pick.
# Run tools/blender/make_ld_lead1.py first. Out: reports/level/ld-lead-1/LD-LEAD-1_option_A/B/C.png, LD-LEAD-1_compare.png
import os, json, math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "reports", "level", "ld-lead-1")
RAW = os.path.join(OD, "_raw")
INFO = json.load(open(os.path.join(RAW, "lead1.json")))
PTS = {p["name"]: p for p in json.load(open(os.path.join(RAW, "points.json")))["points"]}
INK, GREY, BG, SNOW = (30, 30, 32), (95, 95, 100), (246, 246, 244), (236, 238, 239)
FIRE, COLD, LINE = (215, 100, 25), (70, 110, 150), (40, 40, 44)


def F(sz, bold=False):
    return ImageFont.truetype("arialbd.ttf" if bold else "arial.ttf", sz)


PL = INFO["plan"]; PS = 900 / PL["W"]


def w2p(x, y):
    s = PL["W"] / PL["ortho"]
    return ((x - PL["cx"]) * s + PL["W"] / 2) * PS, ((PL["cy"] - y) * s + PL["H"] / 2) * PS


ST = INFO["still"]


def proj(q):
    e = ST["eye"]; l = ST["look"]
    fx, fy, fz = l[0] - e[0], l[1] - e[1], l[2] - e[2]; n = math.sqrt(fx * fx + fy * fy + fz * fz); fx, fy, fz = fx / n, fy / n, fz / n
    rx, ry, rz = fy, -fx, 0.0; n = math.hypot(rx, ry); rx, ry = rx / n, ry / n
    ux, uy, uz = ry * fz - rz * fy, rz * fx - rx * fz, rx * fy - ry * fx
    dx, dy, dz = q[0] - e[0], q[1] - e[1], q[2] - e[2]
    zc = dx * fx + dy * fy + dz * fz
    if zc <= 0.1: return None
    f = ST["lens"] / 36.0 * ST["W"]
    return ST["W"] / 2 + f * (dx * rx + dy * ry + dz * rz) / zc, ST["H"] / 2 - f * (dx * ux + dy * uy + dz * uz) / zc


def label(d, x, y, t, col=INK, sz=17, bold=True, box=True):
    f = F(sz, bold); w = d.textlength(t, font=f)
    if box: d.rectangle((x - 3, y - 2, x + w + 3, y + sz + 3), fill=(250, 250, 250))
    d.text((x, y), t, font=f, fill=col)


def arrow(d, a, b, col, w=3, head=12):
    d.line((a, b), fill=col, width=w)
    ang = math.atan2(b[1] - a[1], b[0] - a[0])
    for s in (-1, 1):
        d.line((b, (b[0] - head * math.cos(ang + s * 0.45), b[1] - head * math.sin(ang + s * 0.45))), fill=col, width=w)


def dashed(d, a, b, col, w=3, step=10):
    L = math.hypot(b[0] - a[0], b[1] - a[1]); n = max(1, int(L / step))
    for i in range(0, n, 2):
        d.line(((a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n),
                (a[0] + (b[0] - a[0]) * min(n, i + 1) / n, a[1] + (b[1] - a[1]) * min(n, i + 1) / n)), fill=col, width=w)


TXT = {
 "A": dict(title="Option A  -  a cold lamp left burning in the nose",
   first="A cold white square of light far ahead in the black: the inside of the nose, lit by an emergency lamp, 41 m.",
   pull="It is the only light that is not fire: steady, cold, man-made. He is alone, so who left it on? Dread and hope at once. The hull around it reads as a roof.",
   wrong="East to F1 and the hold: warm, but the hold is open at both ends and the wind runs through it. South down the trail: fires lead to the tail and the impact, 60 m+ from any roof. West and north: black trees, nothing. The lamp stays in sight from most of the site, so he can always find the way back.",
   cost="Art: an emergency lamp and a cable (small). Coder: one light with a slow flicker that dies at about 21:00, so it is not a beacon for ever. The light must read through 41 m of fog (a halo or volume; Unity fog may hide it).",
   cons="Reads closest to a game beacon. Asks a story question (who lit it?) we must answer or keep as a mystery. Strongest pull of the three."),
 "B": dict(title="Option B  -  smouldering crate wood, a trail of embers to the pile",
   first="F1's warm light at his right; at his feet a broken line of small orange embers on the snow, going into the dark towards the nose. The nearest is 3.7 m away.",
   pull="The need. Each ember is a piece of dry crate wood he can pick up: fire material. Picking them up walks him, piece by piece, to the wood pile by the nose. Every pick-up answers (sound, wood in hand). Story: the burst cargo crates flung their slats; most of them lie by the nose.",
   wrong="He can still see the line from F1 and from the trail. South down the trail there are only heavy logs, no dry wood. The embers die after about 15-20 min: the line goes dark, and the night teaches him to move while he can still see.",
   cost="Art: 2-3 crate-slat pieces (the crash-only wood, already needed) with an ember glow. Coder: a smoulder state on wood (glow + small light, goes out on a timer); 9 small lights, so only the nearest 3 cast light. LD: places 9 pieces.",
   cons="Looks like a breadcrumb line if spaced too evenly: it must be a scattered fan. Embers on wet snow should die fast in real life; 15-20 min is a stretch."),
 "C": dict(title="Option C  -  wind, drifts and a banging hatch",
   first="Almost nothing: dark drift ridges at the edge of F1's light. Then a metal hatch slams somewhere ahead to the left, again every 4-8 s.",
   pull="The sound (mystery, dread) and the wind at his back. Between the two drifts he is out of the wind; the funnel narrows to the nose's mouth.",
   wrong="Into the wind (south-west) he gets colder faster. Over the drifts the snow is deep and slow. Nothing he can see tells him why; he must feel it.",
   cost="Art: a hatch piece. LD: two drift ridges (grey-box now, terrain later). Sound: a hatch slam and wind (Sound department). Coder: wind direction feeding the cold, plus a 3D sound source.",
   cons="In the dark the ground shape cannot be seen (see the still): the funnel only works once he is in it. Sound direction in third person on stereo is weak. Depends on work from Sound."),
}


def sheet(k):
    W, H = 1820, 1520
    S = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(S)
    d.text((20, 14), "LD-LEAD-1  " + TXT[k]["title"], font=F(28, True), fill=INK)
    d.text((20, 54), "Spawn to the nose: 37 m to the torn end, 41 m to the bulkhead door. Night 20:00, fog about 38 m, no UI, no text. Proposal only; nothing built into the site.",
           font=F(17), fill=GREY)
    ox, oy = 20, 90
    plan = Image.new("RGBA", (900, 900), SNOW + (255,))
    raw = Image.open(os.path.join(RAW, "plan_%s.png" % k)).convert("RGBA").resize((900, 900), Image.LANCZOS)
    plan.alpha_composite(raw); S.paste(plan.convert("RGB"), (ox, oy)); d.rectangle((ox, oy, ox + 900, oy + 900), outline=GREY)
    P = lambda x, y: (ox + w2p(x, y)[0], oy + w2p(x, y)[1])
    sp = P(0, 0); door = P(*INFO["door"]); mouth = P(*INFO["mouth"])
    # sight line
    dashed(d, sp, door, LINE, 4)
    mx, my = sp[0] + (door[0] - sp[0]) * 0.42, sp[1] + (door[1] - sp[1]) * 0.42
    label(d, mx + 22, my - 6, "sight line 41 m: no hull in the way", LINE, 16)
    # wake facing now (east) and proposed (to the nose)
    arrow(d, sp, (sp[0] + 70, sp[1]), GREY, 3)
    label(d, sp[0] + 20, sp[1] + 12, "faces east now", GREY, 15, False)
    ang = math.atan2(door[1] - sp[1], door[0] - sp[0])
    arrow(d, sp, (sp[0] + 80 * math.cos(ang), sp[1] + 80 * math.sin(ang)), INK, 4)
    label(d, sp[0] - 210, sp[1] - 74, "wake facing: turn to the nose", INK, 15)
    d.polygon([(sp[0] + 13 * math.cos(a * math.pi / 5 - math.pi / 2) * (1 if a % 2 == 0 else 0.45),
                sp[1] + 13 * math.sin(a * math.pi / 5 - math.pi / 2) * (1 if a % 2 == 0 else 0.45)) for a in range(10)], fill=INK)
    label(d, sp[0] - 60, sp[1] + 18, "S wake", INK, 16)
    label(d, mouth[0] - 210, mouth[1] - 40, "NOSE: the only roof", INK, 17)
    for nm, t in (("PT_Fire_01", "F1"), ("PT_Fire_02", "F2"), ("PT_Fire_06", "F6"), ("PT_Fire_07", "F7")):
        q = P(PTS[nm]["x"], PTS[nm]["y"]); label(d, q[0] + 12, q[1] - 10, t, FIRE, 16)
    h = P(14.0, 3.0); label(d, h[0] - 40, h[1] + 34, "hold: open at both ends, wind runs through", GREY, 15)
    pile = P(INFO["door"][0] - 3.2, INFO["door"][1] - 1.5)
    # Watcher far off (direction only)
    arrow(d, (ox + 150, oy + 860), (ox + 40, oy + 890), (120, 120, 130), 3)
    label(d, ox + 30, oy + 828, "Watcher's beam: far off south-west (keep it out of this view)", (110, 110, 120), 15, False)
    if k == "A":
        q = P(*INFO["options"]["A"]["lamp"][:2]); d.ellipse((q[0] - 9, q[1] - 9, q[0] + 9, q[1] + 9), outline=COLD, width=4)
        label(d, q[0] + 14, q[1] - 8, "cold lamp inside", COLD, 16)
    if k == "B":
        path = INFO["options"]["B"]["path"]
        for i, (x, y) in enumerate(path):
            q = P(x, y); d.ellipse((q[0] - 6, q[1] - 6, q[0] + 6, q[1] + 6), fill=FIRE)
        a, b = P(*path[0]), P(*path[-1])
        label(d, a[0] + 14, a[1] - 4, "first ember 3.7 m", FIRE, 15)
        label(d, b[0] - 250, b[1] + 6, "wood pile (crash-only wood)", FIRE, 15)
        m = P(*path[2]); label(d, m[0] - 230, m[1] - 10, "9 pieces, 3.4-4.5 m apart", FIRE, 15)
    if k == "C":
        for (x, y) in ((-11, 16), (-11, 25), (-11, 34)):
            a = P(x, y); b = P(x + 5, y + 7); arrow(d, a, b, COLD, 4, 14)
        label(d, P(-12, 15)[0], P(-12, 15)[1] + 10, "night wind from the south-west", COLD, 15)
        q = P(*INFO["options"]["C"]["hatch"][:2])
        for r in (20, 40, 60):
            d.ellipse((q[0] - r, q[1] - r, q[0] + r, q[1] + r), outline=COLD, width=2)
        label(d, q[0] - 270, q[1] - 70, "sound: loose hatch bangs (4-8 s)", COLD, 15)
        w = P(-1.0, 9.0); label(d, w[0] - 160, w[1], "drift 1.4 m (west)", GREY, 15)
        e = P(11.5, 16.0); label(d, e[0] + 20, e[1] - 6, "drift 1.0 m (east)", GREY, 15)
    # scale bar
    s10 = (w2p(10, 0)[0] - w2p(0, 0)[0])
    d.line((ox + 640, oy + 880, ox + 640 + s10, oy + 880), fill=INK, width=4); d.text((ox + 640, oy + 856), "10 m", font=F(15, True), fill=INK)
    d.text((ox, oy + 908), "Top-down, north up, cut at 2.3 m so the insides show. Grey = hulls and berms, orange = fires.", font=F(15), fill=GREY)
    # still
    sx, sy, sw = 940, 90, 860
    st = Image.open(os.path.join(RAW, "still_%s.png" % k)).convert("RGB"); sc_ = sw / st.width
    S.paste(st.resize((sw, int(st.height * sc_)), Image.LANCZOS), (sx, sy)); sh = int(st.height * sc_)
    def SL(q, t, col=INK):
        p = proj(q)
        if p and 0 < p[0] < ST["W"] and 0 < p[1] < ST["H"]:
            label(d, sx + p[0] * sc_ + 8, sy + p[1] * sc_ - 30, t, col, 15)
    SL((INFO["mouth"][0], INFO["mouth"][1], 4.3), "nose, 37 m")
    if k == "A": SL(tuple(INFO["options"]["A"]["lamp"]), "lamp", COLD)
    if k == "B": SL((2.5, 2.8, 0.2), "ember 3.7 m", FIRE)
    if k == "C": SL((7.0, 11.5, 1.5), "drift", GREY)
    d.text((sx, sy + sh + 6), "Eye-level night still from the wake spot (eye 1.7 m), looking at the nose. Fire light only.", font=F(15), fill=GREY)
    # notes
    y = sy + sh + 40
    for head, key in (("What he sees first", "first"), ("What pulls him", "pull"), ("If he walks the other way", "wrong"),
                      ("Cost to build", "cost"), ("Cons", "cons")):
        d.text((sx, y), head, font=F(18, True), fill=INK); y += 26
        words = TXT[k][key].split(); line = ""
        for wd in words:
            if d.textlength(line + " " + wd, font=F(17)) > sw - 10:
                d.text((sx, y), line.strip(), font=F(17), fill=INK); y += 23; line = ""
            line += " " + wd
        d.text((sx, y), line.strip(), font=F(17), fill=INK); y += 32
    S = S.crop((0, 0, W, max(y, oy + 940) + 10))
    S.save(os.path.join(OD, "LD-LEAD-1_option_%s.png" % k))
    return y


for k in "ABC":
    print(k, sheet(k))

# compare sheet: base + three stills with one-line verdicts and the pick
W, H = 1820, 1180
S = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(S)
d.text((20, 14), "LD-LEAD-1  compare: what he sees on waking, facing the nose (41 m), night, fire light only", font=F(26, True), fill=INK)
cells = [("base", "Now (no lead): F7 is a speck at 37 m; the nose cannot be seen.", INK),
         ("A", "A  cold lamp: reads at once, 41 m away. Strongest, most 'gamey'.", INK),
         ("B", "B  ember trail: a line of fire wood at his feet into the dark.  PICK", FIRE),
         ("C", "C  wind + drifts + sound: the ground shape is invisible at night.", INK)]
for i, (k, t, col) in enumerate(cells):
    x, y = 20 + (i % 2) * 900, 60 + (i // 2) * 560
    im = Image.open(os.path.join(RAW, "still_%s.png" % k)).convert("RGB").resize((880, 495), Image.LANCZOS)
    S.paste(im, (x, y))
    if k == "B": d.rectangle((x - 4, y - 4, x + 884, y + 499), outline=FIRE, width=5)
    d.text((x, y + 502), t, font=F(19, True), fill=col)
S.save(os.path.join(OD, "LD-LEAD-1_compare.png"))
print("ok")
