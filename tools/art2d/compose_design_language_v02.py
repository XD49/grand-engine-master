# Art, 2026-12-03: DESIGN LANGUAGE v02, Ancient vs the Master, one sheet built on GM's look brief v02 (8 one-look rules + the quick test).
# Adds: the director's signed answers (L34-L37), the CARVING RULE drawn to scale (same chisel line on a 1 m and a 12 m carving, a person beside each),
# the Run wall mural (GM story, PROPOSED) as a Codex image + Art pass, and the LOCK MAP (what is locked, what is free: the pyramid volume is D10, soft).
# The v01 pages (Ancient / Master) still hold for swatches, rivet scale and references; v02 replaces their carving lines.
# Run after the Art pass:  python tools/art2d/compose_design_language_v02.py
import os, math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
AP = os.path.join(ROOT, "reports", "art", "codex", "design_language")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Design language v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, PANEL = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (42, 42, 45)

RULES = [  # GM look brief v02 section 3, shortened
 ("1", "FEW, HUGE PIECES: each block or casting is bigger than a person.", "MANY SMALL PIECES: most parts smaller than an arm."),
 ("2", "CARVINGS CAN BE GIANT, THE CHISEL STAYS HUMAN (SIGNED): one line width\nand depth everywhere, a hand's width at most, a finger deep.", "Detail big and blunt: bolt heads, rivet rows,\nstraps you can count."),
 ("3", "CARVED AND CAST: curves, rings, domes, all one piece.", "CUT AND BOLTED: flat plates, boxes, angle iron, frames."),
 ("4", "JOINS YOU CAN'T SEE: dry-fit seams, sunk bronze cramps, pins,\nkeyed joints. NO bolts, rivets or welds, ever (SIGNED, L34).", "JOINS YOU CAN'T MISS: bolts, rivets, welds, straps."),
 ("5", "STONE + DARK BRONZE: dark all over, green only in streaks under\ndrips, gold only where touched (SIGNED, L35).", "FORGED GREY STEEL + the stripe; paint only in stripe\ncolours, worn at handles, else bare (SIGNED, L36)."),
 ("6", "RUINED BY TIME (~1000 years, SIGNED): missing pieces, rounded edges,\ncracks in rays from the burn, frost in every crack, ash at the feet.", "WORN BY USE: fresh fixes on old dents, scorch near\nfires, chipped paint at handles."),
 ("7", "CIRCLES, PLUSES, TICK RINGS. Never a face, figure or letter.", "NO ANCIENT MARKS: only the stripe, plain stencils."),
 ("8", "SYMMETRIC AND SACRED: built to a plan round the circle and plus.", "ASYMMETRIC AND PRACTICAL: built where it was needed."),
]

def person(d, x, y, h, col=(28, 28, 30)):
    w = h * 0.26
    d.ellipse((x - w * .42, y - h, x + w * .42, y - h + w * .84), fill=col)
    d.rectangle((x - w / 2, y - h + w * .84, x + w / 2, y), fill=col)
    d.rectangle((x - w / 2, y - h * .62, x + w / 2, y - h * .55), fill=AMB)

def wall(d, x0, y0, x1, y1, pxm, tone=(92, 86, 80)):
    d.rectangle((x0, y0, x1, y1), fill=tone)
    yy = y1; row = 0
    while yy > y0:
        top = max(y0, yy - 2.2 * pxm)
        d.line((x0, top, x1, top), fill=(62, 58, 54), width=2)
        xx = x0 + ((row * 1.7) % 4.0) * pxm
        while xx < x1:
            d.line((xx, top, xx, yy), fill=(62, 58, 54), width=2); xx += 4.0 * pxm
        yy = top; row += 1

CUT = (40, 37, 34)
def turn_carving(d, cx, cy, r, lw):
    """a circle quartered by a plus: outline only, one chisel line"""
    d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=CUT, width=lw)
    d.line((cx - r, cy, cx + r, cy), fill=CUT, width=lw); d.line((cx, cy - r, cx, cy + r), fill=CUT, width=lw)

def run_wall(d, cx, cy, R, pxm, lw):
    """GM's Run wall (PROPOSED): a quartered circle ringed by tick rings; every tick the same chisel cut"""
    r0 = R * 0.22; turn_carving(d, cx, cy, r0, lw)
    tick = 0.30 * pxm; gap = 0.55 * pxm; r = r0 + gap; ring = 0
    while r < R:
        n = int(2 * math.pi * r / (0.42 * pxm * (1.0 if r < R * 0.8 else 0.62)))
        stop = 1.0 if r < R * 0.88 else 0.62                   # the newest ring stops part-way: the Burnout
        for i in range(int(n * stop)):
            if ring % 3 == 1 and i % 37 == 5: continue         # a missed beat
            a = 2 * math.pi * i / n - math.pi / 2
            d.line((cx + math.cos(a) * r, cy + math.sin(a) * r, cx + math.cos(a) * (r + tick), cy + math.sin(a) * (r + tick)), fill=CUT, width=lw)
        r += gap; ring += 1
    for k in range(4):  # the plus runs out through the rings, quartering them
        a = k * math.pi / 2
        d.line((cx + math.cos(a) * r0, cy + math.sin(a) * r0, cx + math.cos(a) * R, cy + math.sin(a) * R), fill=CUT, width=lw)

def carving_rule(W, H):
    im = Image.new("RGB", (W, H), PANEL); d = ImageDraw.Draw(im)
    pxm = (H - 110) / 14.0; gy = H - 40
    d.text((20, 12), "THE CARVING RULE (SIGNED, L37): same chisel line at every size. Drawn to scale, 1 px = %d cm." % round(100 / pxm), font=F(26, True), fill=AMB)
    # left: right way, 1 m and 12 m, same 2 px (about 7 cm) line
    x1 = int(W * 0.64)
    wall(d, 20, gy - 13.5 * pxm, x1, gy, pxm)
    turn_carving(d, 20 + 2.4 * pxm, gy - 1.6 * pxm, 0.5 * pxm, 2)
    person(d, 20 + 1.0 * pxm, gy, 1.8 * pxm)
    run_wall(d, (20 + x1) / 2 + 2.5 * pxm, gy - 7.0 * pxm, 6.0 * pxm, pxm, 2)
    person(d, (20 + x1) / 2 + 2.5 * pxm, gy, 1.8 * pxm)
    d.text((28, 58), "RIGHT: a 1 m carving and a 12 m Run wall, the SAME hand-cut line", font=F(22, True), fill=(235, 225, 205))
    # right: wrong way, one scaled-up groove
    x2 = x1 + 30
    wall(d, x2, gy - 13.5 * pxm, W - 20, gy, pxm)
    cx, cy, r = (x2 + W - 20) / 2, gy - 7.0 * pxm, 5.0 * pxm
    lw = int(0.7 * pxm)
    d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=CUT, width=lw)
    d.line((cx - r, cy, cx + r, cy), fill=CUT, width=lw); d.line((cx, cy - r, cx, cy + r), fill=CUT, width=lw)
    person(d, cx - 3.5 * pxm, gy, 1.8 * pxm)
    d.text((x2 + 8, 58), "WRONG: one scaled-up 70 cm groove", font=F(22, True), fill=(235, 140, 110))
    d.text((x2 + 8, 86), "= a giant's mark, reads as a toy", font=F(22, True), fill=(235, 140, 110))
    d.line((0, gy, W, gy), fill=(150, 150, 150), width=2)
    return im

W, PAD = 3400, 30
LW = 1640; RX = PAD + LW + 40; RW = W - RX - PAD
sheet = Image.new("RGB", (W, 4000), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 22), "DESIGN LANGUAGE v02: ANCIENT vs THE MASTER, the one-look rules", font=F(62, True), fill=AMB)
d.text((PAD, 104), "Built on GM's look brief v02 (8 rules, the quick test) and the director's 12-03 answers. Art, 2026-12-03. v01 pages still hold for swatches, rivet scale and references.", font=F(27), fill=TXT)
d.rectangle((PAD, 150, W - PAD, 230), fill=(58, 46, 22))
d.text((PAD + 20, 168), "THE QUICK TEST:  if the joints are hidden and only the edges are worn, it's ANCIENT.   If you can count the bolts, it's THE MASTER'S.", font=F(36, True), fill=AMB)
# ---- left: the 8 rules ----
y = 262
d.text((PAD, y), "#", font=F(28, True), fill=DIM); d.text((PAD + 50, y), "ANCIENT", font=F(30, True), fill=AMB); d.text((PAD + 1010, y), "THE MASTER'S", font=F(30, True), fill=AMB); y += 48
for n, a, m in RULES:
    hgt = max(a.count("\n"), m.count("\n")) * 31 + 62
    d.rectangle((PAD, y, PAD + LW, y + hgt - 8), fill=PANEL)
    d.text((PAD + 12, y + 12), n, font=F(30, True), fill=AMB)
    d.multiline_text((PAD + 50, y + 14), a, font=F(23), fill=TXT, spacing=7)
    d.multiline_text((PAD + 1010, y + 14), m, font=F(23), fill=TXT, spacing=7)
    y += hgt
y += 24
SIGNED = ("SIGNED BY THE DIRECTOR 12-03 (\"yes all four\" + the carving rule), now in the locks file v06:\n"
          "L34  Ancient joins: no bolts, rivets or welds; cramps, pins and keyed joints only (hard rule).\n"
          "L35  Bronze: dark all over, green only in streaks under drips, gold where touched.\n"
          "L36  The Master's steel: forged grey + the stripe; stripe-colour paint only, worn at handles.\n"
          "L37  Carving: any size, up to giant murals; the chisel line is human and constant.\n"
          "Lore: the Burnout was about 1000 years ago (GM, WB).\n\n"
          "v02 REPLACES these v01 lines: \"one 2.5 m glyph per face\", \"nothing carved smaller than 0.5 m\"\n"
          "and \"glyphs at person height\". Big carvings are fine; big CHISEL LINES are not.\n\n"
          "STILL TRUE from v01: Ancient courses 2 m+, blocks 3-5 m (bigger than a person); Master rivets\n"
          "2-4 cm at 10-15 cm pitch, bolt heads 5-8 cm, plates 1-2 m. Never enlarge a rivet to make it read.")
d.multiline_text((PAD, y), SIGNED, font=F(25), fill=TXT, spacing=9); y += SIGNED.count("\n") * 34 + 60
yl = y
# ---- right: carving rule, lock map, Run wall ----
ry = 262
cr = carving_rule(RW, 620); sheet.paste(cr, (RX, ry)); ry += 620 + 40
d.text((RX, ry), "LOCK MAP (locks file v06): what may still move", font=F(30, True), fill=AMB); ry += 46
lw2 = (RW - 20) // 2; lh = int(lw2 * 1024 / 1536)
for i, v in enumerate(("corner", "far")):
    im = Image.open(os.path.join(RD, "ART_EngineLockMap_%s_v01.png" % v)).convert("RGB").resize((lw2, lh), Image.LANCZOS)
    sheet.paste(im, (RX + i * (lw2 + 20), ry))
ry += lh + 14
for i, (col, t) in enumerate((((158, 77, 20), "LOCKED: crown E + balls (L31), towers 19.5 m (L32), beam (L33), flywheel, cylinders, Casting Wheel, trays, shelf, stairs, Pulpit, Lectern (L04-L12, L30)"),
                              ((140, 173, 209), "FREE (D10, soft): the stepped pyramid volume: steps, heights, block sizes, profile, breaks, collapse. May move a bit for the Ancient look"),
                              ((107, 46, 115), "DRAFT: the exhaust"))):
    d.rectangle((RX, ry + i * 40 + 4, RX + 28, ry + i * 40 + 30), fill=col)
    d.text((RX + 40, ry + i * 40), t, font=F(21, True if i < 2 else False), fill=TXT)
ry += 3 * 40 + 30
rh = int(RW * 1024 / 1536)
rw_img = os.path.join(AP, "codex_carving_runwall_artpass_v01.png")
im = Image.open(rw_img).convert("RGB").resize((RW, rh), Image.LANCZOS); sheet.paste(im, (RX, ry))
t = "THE RUN WALL (GM story, PROPOSED)   Codex base + Art pass"
d.rectangle((RX + 8, ry + 8, RX + 22 + d.textlength(t, font=F(24, True)), ry + 44), fill=(20, 20, 22)); d.text((RX + 15, ry + 12), t, font=F(24, True), fill=TXT)
ry += rh + 12
d.multiline_text((RX, ry), "PROPOSED (GM look brief v02 3b): a god's heartbeat in stone, one chisel tick per stroke fired, in rings round a quartered circle.\n"
                 "Gaps = missed beats; bunched ticks = near the redline; the newest wall stops mid-ring at the Burnout, a bronze chisel in the last cut.\n"
                 "From far: one giant rosette. Up close: thousands of identical hand cuts. That is the carving rule made into a story.", font=F(23), fill=AMB, spacing=7)
ry += 3 * 32 + 20
H = max(yl, ry) + 30
sheet = sheet.crop((0, 0, W, H))
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size, "left", yl, "right", ry)
