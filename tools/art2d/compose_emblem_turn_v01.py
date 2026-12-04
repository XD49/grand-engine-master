# Art, 2026-12-03: EMBLEM SHEET v01, "the Turn" (GM's emblem story, PROPOSED). The Ancient circle + plus becomes the brand mark.
# 7 candidate shapes, all drawn here from simple geometry (no AI). Each row shows the same shape as:
#   a one-colour flat mark | 32 px and 16 px icons (real size, and blown up x4) | the progress meter, 0-4 arms lit |
#   a hand-cut carving at mural scale (the constant chisel line, L37) with a 1.8 m person | cast in dark bronze (L35) |
#   the box / logo lock-up beside the title | notes and look-alike risks.
# Run:  python tools/art2d/compose_emblem_turn_v01.py
import os, math
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Emblem the Turn v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, PANEL = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (42, 42, 45)
BRONZE, GOLD, UNLIT, BONE = (59, 44, 32), (214, 160, 72), (74, 62, 52), (216, 210, 196)

# ---------- geometry: unit space, centre (0,0), radius 1 = half the box ----------
def rot(pts, k):  # rotate by k * 90 deg (k=0 top arm, clockwise)
    a = k * math.pi / 2; c, s = math.cos(a), math.sin(a)
    return [(x * c - y * s, x * s + y * c) for x, y in pts]
def bar(w, r0, r1):  # an arm pointing up (y negative is up), square ends
    return [(-w / 2, -r0), (w / 2, -r0), (w / 2, -r1), (-w / 2, -r1)]

CANDS = {
 "A": dict(name="A  THE PLAIN TURN", note="Ring, four thick square arms that break out through it, a solid hub.\nThe simplest: draws from memory in 3 s. Reads as an engine plan from above.",
           risk="Risk: HIGH. An equal cross through a ring with the arms\nout past it IS the Celtic / sun-cross form, also used as a\nhate symbol. Thick arms do not fix it. Not recommended."),
 "B": dict(name="B  THE BANKED TURN", note="Each arm is a pair of bars, like a bank of cylinders. Ring and hub.\nMost 'engine'; the twin bars echo the engine's cylinder arms.",
           risk="Risk: MED-HIGH. Same ring-and-cross outline as A at a\ndistance (Celtic / sun cross), and the twin bars merge at 16 px."),
 "C": dict(name="C  THE TICK TURN", note="No solid ring: 16 chisel ticks (the flywheel's 16 fires), a TDC\nnotch in the top arm, a hollow hub. Ties straight to the Run walls.",
           risk="Risk: LOW-MED. Ticks can read as a clock or a compass\nrose; the thick arms keep it an engine."),
 "D": dict(name="D  THE QUARTERED DISC", note="A disc cut into four quarters by a thick plus; the quarters light.\nVery bold, a strong stamp; the arms are the gaps.",
           risk="Risk: HIGH. Reads as a sun cross / Celtic wheel cross and\nclose to some flag and road signs. Not recommended."),
 "E": dict(name="E  THE FOUR BORES", note="Four bore rings on four short arms round a hub, in a thin ring.\nEach bore lights: the god's four cylinders.",
           risk="Risk: MED. Can read as a molecule, a d-pad or a\nquatrefoil. Least 'cross', most fussy at 16 px."),
 "F": dict(name="F  THE RUN ROSETTE", note="Two tick rings (a small Run wall), thick arms, hub, and the 1-3-4-2\ndots hidden in the quarters (clockwise from top right).",
           risk="Risk: LOW for crosses, but the busiest: the dots and\ninner ring are lost under 32 px. Best as the carved version."),
 "G": dict(name="G  THE BROKEN RING", note="Thick square arms round a ringed hub; the outer ring is four\nseparate arcs between the arms. Open, calm, very carvable.",
           risk="Risk: LOW. The broken ring stops any sight / medical\nreading. Arms must stay straight (never hooked)."),
}

def draw_cand(d, key, S, ox, oy, base, arm_fill, bg):
    """draw candidate `key` in an S x S box at (ox, oy). base = colour of fixed parts; arm_fill(k) = colour of lit unit k; bg = hole colour"""
    R = S / 2.0; cx, cy = ox + R, oy + R
    P = lambda pts: [(cx + x * R, cy + y * R) for x, y in pts]
    def disc(r, col): d.ellipse((cx - r * R, cy - r * R, cx + r * R, cy + r * R), fill=col)
    def ring(r, w, col): d.ellipse((cx - r * R, cy - r * R, cx + r * R, cy + r * R), outline=col, width=max(1, int(round(w * R))))
    def tick(a, r0, r1, w, col):
        c, s = math.sin(a), -math.cos(a)
        d.line((cx + c * r0 * R, cy + s * r0 * R, cx + c * r1 * R, cy + s * r1 * R), fill=col, width=max(1, int(round(w * R))))
    if key == "A":
        ring(.74, .13, base)
        for k in range(4): d.polygon(P(rot(bar(.30, .18, .99), k)), fill=arm_fill(k))
        disc(.24, base)
    elif key == "B":
        ring(.70, .10, base)
        for k in range(4):
            for off in (-.12, .12):
                d.polygon(P(rot([(x + off, y) for x, y in bar(.15, .22, .99)], k)), fill=arm_fill(k))
        disc(.22, base)
    elif key == "C":
        for i in range(16):
            if i % 4: tick(i * math.pi / 8, .64, .84, .075, base)
        for k in range(4):
            d.polygon(P(rot(bar(.28, .26, .99), k)), fill=arm_fill(k))
        d.polygon(P([(-.07, -.99), (.07, -.99), (0, -.86)]), fill=bg)       # TDC notch, top arm only
        ring(.20, .08, base); disc(.07, base)
    elif key == "D":
        for k in range(4):
            a0 = -90 + k * 90
            d.pieslice((cx - .80 * R, cy - .80 * R, cx + .80 * R, cy + .80 * R), a0, a0 + 90, fill=arm_fill(k))
        for k in range(2): d.polygon(P(rot(bar(.24, -1.0, 1.0), k)), fill=bg)
        for k in range(4): d.polygon(P(rot(bar(.24, .84, .99), k)), fill=base)
        disc(.17, base)
    elif key == "E":
        ring(.92, .06, base)
        for k in range(4): d.polygon(P(rot(bar(.14, .15, .40), k)), fill=base)
        disc(.18, base)
        for k in range(4):
            bx, by = rot([(0, -.60)], k)[0]
            d.ellipse((cx + (bx - .22) * R, cy + (by - .22) * R, cx + (bx + .22) * R, cy + (by + .22) * R), fill=arm_fill(k))
            d.ellipse((cx + (bx - .11) * R, cy + (by - .11) * R, cx + (bx + .11) * R, cy + (by + .11) * R), fill=bg)
    elif key == "F":
        for i in range(24): tick(i * math.pi / 12 + math.pi / 24, .56, .66, .045, base)
        for i in range(16):
            if i % 4: tick(i * math.pi / 8, .76, .92, .06, base)
        for k in range(4): d.polygon(P(rot(bar(.24, .20, .99), k)), fill=arm_fill(k))
        ring(.18, .07, base); disc(.06, base)
        for q, n in enumerate((1, 3, 4, 2)):        # quarters clockwise from top right
            a = math.radians(45 + 90 * q)
            for j in range(n):
                r = .38 if n < 3 else (.32 + .07 * (j % 2))
                aa = a + (j - (n - 1) / 2) * .26 / max(1, n - 1) * (1 if n > 1 else 0)
                x, y = math.sin(aa) * (.40 if n < 3 else r + .03), -math.cos(aa) * (.40 if n < 3 else r + .03)
                disc_r = .035
                d.ellipse((cx + (x - disc_r) * R, cy + (y - disc_r) * R, cx + (x + disc_r) * R, cy + (y + disc_r) * R), fill=base)
    elif key == "G":
        for k in range(4):
            a0 = -90 + k * 90 + 24
            d.arc((cx - .80 * R, cy - .80 * R, cx + .80 * R, cy + .80 * R), a0, a0 + 42, fill=base, width=max(1, int(round(.13 * R))))
        for k in range(4): d.polygon(P(rot(bar(.30, .30, .99), k)), fill=arm_fill(k))
        ring(.26, .10, base); disc(.09, base)

def mark(key, S, base=(20, 20, 20), bg=(0, 0, 0, 0), lit=4, unlit=None, litc=None, ss=4):
    """render a mark at S px with supersampling; returns RGBA"""
    big = S * ss
    im = Image.new("RGBA", (big, big), bg); d = ImageDraw.Draw(im)
    holes = bg if bg[3] else (0, 0, 0, 0)
    draw_cand(d, key, big, 0, 0, base, lambda k: (litc if k < lit else unlit) if litc else base, holes)
    return im.resize((S, S), Image.LANCZOS)

def mask(key, S):
    im = Image.new("L", (S * 2, S * 2), 0); d = ImageDraw.Draw(im)
    draw_cand(d, key, S * 2, 0, 0, 255, lambda k: 255, 0)
    return im.resize((S, S), Image.LANCZOS)

# ---------- the carving: a stone wall, the mark cut with a CONSTANT chisel line, a person for scale ----------
def stone_wall(W, H, pxm):
    im = Image.new("RGB", (W, H), (88, 82, 76)); d = ImageDraw.Draw(im)
    import random; rnd = random.Random(7)
    y = H; row = 0
    while y > 0:
        ch = 2.2 * pxm; y0 = y - ch
        x = -(row % 2) * 2.0 * pxm
        while x < W:
            bw = rnd.uniform(3.0, 4.5) * pxm; t = rnd.randint(-8, 8)
            d.rectangle((x + 2, y0 + 2, x + bw - 2, y - 2), fill=(88 + t, 82 + t, 76 + t))
            x += bw
        y = y0; row += 1
    return im

def carve(im, m, ox, oy, line_px, step_px):
    """cut mark mask m into im at (ox, oy): an outline + hatching, every line the same width"""
    S = m.size[0]
    hard = m.point(lambda v: 255 if v > 127 else 0)
    edge = ImageChops.subtract(hard, hard.filter(ImageFilter.MinFilter(3)))
    hatch = Image.new("L", (S, S), 0); hd = ImageDraw.Draw(hatch)
    for t in range(-S, 2 * S, step_px): hd.line((t, 0, t - S, S), fill=255, width=line_px)
    cuts = ImageChops.lighter(ImageChops.multiply(hatch, hard), edge.filter(ImageFilter.MaxFilter(max(1, line_px | 1))) if line_px > 1 else edge)
    dark = Image.new("RGB", (S, S), (40, 37, 34))
    im.paste(dark, (ox, oy), cuts)
    lit = Image.new("RGB", (S, S), (130, 124, 116))
    im.paste(lit, (ox + 1, oy + 1), ImageChops.subtract(cuts, cuts.transform(cuts.size, Image.AFFINE, (1, 0, -1, 0, 1, -1))))

def person(d, x, y, h, col=(30, 30, 32)):
    w = h * 0.26
    d.ellipse((x - w * .42, y - h, x + w * .42, y - h + w * .84), fill=col)
    d.rectangle((x - w / 2, y - h + w * .84, x + w / 2, y), fill=col)
    d.rectangle((x - w / 2, y - h * .62, x + w / 2, y - h * .55), fill=AMB)

def carving_panel(key, W, H):
    pxm = H / 13.0
    im = stone_wall(W, H, pxm); d = ImageDraw.Draw(im)
    big = int(10 * pxm); m = mask(key, big)
    carve(im, m, W - big - 14, int(H - 1.2 * pxm - big), 2, 7)        # giant: 10 m across
    small = int(1.0 * pxm); ms = mask(key, small * 4).resize((small, small), Image.LANCZOS)
    carve(im, mask(key, small), 18, int(H - 2.6 * pxm), 2, 7)          # small: 1 m across, same line
    person(d, int(18 + 1.6 * pxm), H - 2, 1.8 * pxm)
    person(d, int(W - big / 2), H - 2, 1.8 * pxm)
    d.text((6, 4), "1 m and 10 m, same chisel line", font=F(15, True), fill=(235, 225, 205))
    return im

# ---------- cast bronze ----------
def bronze_panel(key, S):
    m = mask(key, S)
    h = m.filter(ImageFilter.GaussianBlur(S / 90))
    sh = ImageChops.subtract(h, h.transform(h.size, Image.AFFINE, (1, 0, 2, 0, 1, 2)))     # lit top-left
    dk = ImageChops.subtract(h, h.transform(h.size, Image.AFFINE, (1, 0, -2, 0, 1, -2)))
    im = Image.new("RGB", (S, S), (62, 58, 54))
    body = Image.new("RGB", (S, S), BRONZE); im.paste(body, (0, 0), m)
    im.paste(Image.new("RGB", (S, S), GOLD), (0, 0), sh.point(lambda v: min(255, v * 3)))
    im.paste(Image.new("RGB", (S, S), (24, 18, 14)), (0, 0), dk.point(lambda v: min(255, v * 3)))
    # green streaks below the bottom arm and ring (L35: green only under drips)
    streak = Image.new("L", (S, S), 0); sd = ImageDraw.Draw(streak)
    for xx, ln in ((0.47, .10), (0.53, .07), (0.30, .05), (0.70, .06)):
        sd.line((S * xx, S * .97 - (0 if xx in (0.47, 0.53) else S * .2), S * xx, S * .97 + S * ln), fill=150, width=max(2, S // 70))
    streak = streak.filter(ImageFilter.GaussianBlur(1.2))
    im.paste(Image.new("RGB", (S, S), (78, 140, 116)), (0, 0), ImageChops.multiply(streak, m.point(lambda v: 255 if v > 0 else 90)))
    # one rubbed gold spot on the hub (touched)
    hub = Image.new("L", (S, S), 0); ImageDraw.Draw(hub).ellipse((S * .45, S * .45, S * .55, S * .55), fill=170)
    im.paste(Image.new("RGB", (S, S), (226, 178, 96)), (0, 0), ImageChops.multiply(hub.filter(ImageFilter.GaussianBlur(3)), m))
    return im

# ---------- the sheet ----------
ORDER = "ABCDEFG"
PICK = "G"
COLW = [300, 230, 5 * 120 + 40, 420, 300, 520, 760]
HEADS = ["ONE-COLOUR FLAT MARK", "ICON 32 / 16 px", "PROGRESS: 0-4 ARMS LIT (the Turn meter)", "CARVED (L37): mural scale",
         "CAST DARK BRONZE (L35)", "BOX / LOGO LOCK-UP", "NOTES + LOOK-ALIKE RISK"]
PAD, RH, HEAD = 26, 330, 330
W = PAD + sum(c + PAD for c in COLW)
H = HEAD + len(ORDER) * (RH + PAD) + 230
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "EMBLEM v01: THE TURN, 7 candidate shapes for the brand mark   (all PROPOSED; drawn by Art, no AI)", font=F(58, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Director: \"the symbol needs to be iconic.. it will be our Branding\". GM's story (PROPOSED): the Turn, one god turning through its four strokes; seen from above the Grand Engine IS the Turn,\n"
    "four arms in a plus round one heart. The Master never carves it: he LIGHTS it, one arm per face he wakes (0-4 = the progress meter, the title screen and the save icon).\n"
    "Every option carries: 4 equal straight square-ended arms, a centre hub, units that light one at a time, one constant line. Ancient, so never the stripe. Name and meaning: GM's (PROPOSED).\n"
    "Lit colour here = the gold of touched bronze; unlit = dark bronze. The order the arms light in is only for the picture: any face can open first.", font=F(27), fill=TXT, spacing=8)
x = PAD
for cw, h in zip(COLW, HEADS):
    d.text((x, HEAD - 44), h, font=F(24, True), fill=DIM); x += cw + PAD
y = HEAD
for key in ORDER:
    C = CANDS[key]
    if key == PICK: d.rectangle((PAD - 12, y - 12, W - PAD + 12, y + RH + 12), outline=AMB, width=5)
    x = PAD
    # 1 flat
    p = Image.new("RGB", (COLW[0], RH), BONE); p.paste(mark(key, 250, base=(22, 22, 22)), (25, 50), mark(key, 250, base=(22, 22, 22)))
    ImageDraw.Draw(p).text((10, 8), C["name"], font=F(22, True), fill=(30, 30, 30))
    sheet.paste(p, (x, y)); x += COLW[0] + PAD
    # 2 icons
    p = Image.new("RGB", (COLW[1], RH), PANEL); pd = ImageDraw.Draw(p)
    for i, (sz, yy) in enumerate(((32, 20), (16, 180))):
        ic = mark(key, sz, base=BONE, bg=(42, 42, 45, 255), ss=8).convert("RGB")
        p.paste(ic, (14, yy + 50)); p.paste(ic.resize((sz * 4, sz * 4), Image.NEAREST), (70, yy))
        pd.text((14, yy + 20), "%d px" % sz, font=F(18, True), fill=DIM)
    sheet.paste(p, (x, y)); x += COLW[1] + PAD
    # 3 lit states
    p = Image.new("RGB", (COLW[2], RH), (24, 24, 26)); pd = ImageDraw.Draw(p)
    for n in range(5):
        im = mark(key, 112, base=(120, 104, 88), bg=(24, 24, 26, 255), lit=n, unlit=UNLIT, litc=GOLD).convert("RGB")
        p.paste(im, (20 + n * 120, 80)); pd.text((60 + n * 120, 205), "%d" % n, font=F(28, True), fill=GOLD if n else DIM)
    pd.text((20, 20), "0 = dark engine ... 4 = the Full Turn", font=F(20, True), fill=DIM)
    pd.text((20, 260), "big: title screen + crown;  small: save-file icon", font=F(18), fill=DIM)
    sheet.paste(p, (x, y)); x += COLW[2] + PAD
    # 4 carving
    sheet.paste(carving_panel(key, COLW[3], RH), (x, y)); x += COLW[3] + PAD
    # 5 bronze
    sheet.paste(bronze_panel(key, RH).resize((COLW[4], RH)), (x, y)); x += COLW[4] + PAD
    # 6 box lock-up
    p = Image.new("RGB", (COLW[5], RH), (36, 38, 42)); pd = ImageDraw.Draw(p)
    pd.rectangle((14, 14, COLW[5] - 14, RH - 14), outline=(70, 72, 76), width=2)
    mk = mark(key, 170, base=BONE); p.paste(mk, (36, (RH - 170) // 2), mk)
    pd.text((228, 104), "GRAND ENGINE", font=F(34, True), fill=BONE); pd.text((228, 148), "MASTER", font=F(34, True), fill=BONE)
    pd.text((228, 214), "(title placeholder)", font=F(17), fill=DIM)
    sheet.paste(p, (x, y)); x += COLW[5] + PAD
    # 7 notes
    d.multiline_text((x, y + 10), C["note"], font=F(22), fill=TXT, spacing=6)
    d.multiline_text((x, y + 110), C["risk"], font=F(22, True), fill=(235, 140, 110) if "HIGH" in C["risk"] else AMB, spacing=6)
    if key == PICK: d.text((x, y + 230), "ART PICK", font=F(40, True), fill=AMB)
    y += RH + PAD
READ = ("ART PICK: G, THE BROKEN RING. Thick straight arms round a ringed hub, the outer ring broken into four arcs, so no arm crosses a ring. It reads at 16 px, cuts as a clean mural with the same\n"
        "chisel line, casts as one bronze piece, lights arm by arm, and draws from memory in 3 seconds. Second choice: C (the tick turn), which ties straight to the Run walls. A and B look simplest, but a cross\n"
        "through a ring is the Celtic / sun-cross form (also used as a hate symbol), so Art drops them; D is out for the same reason. F is best kept for carvings, not the logo. All options: straight square-ended\n"
        "arms only (never bent or hooked), no thin cross in a thin ring, no red-on-white. A trademark and symbol search is still needed before the mark is final. Art, 2026-12-03. Name + meaning: GM's, PROPOSED.")
d.multiline_text((PAD, H - 200), READ, font=F(25), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
