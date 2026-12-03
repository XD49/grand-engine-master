# Art, 2026-12-03: the "PLAINWORK" test v02 sheet (director: "one more pass"): machine scale, greyer, used-new,
# 4 options on scale and detail, each with its Ancient twin, + a scale line-up. Codex base + Art pass.
# Run after the art passes in reports/art/codex/plainwork/:
#   python tools/art2d/compose_plainwork_test_v02.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "reports", "art", "codex", "plainwork")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Plainwork test v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
def pic(n, w, h): return Image.open(os.path.join(SRC, "codex_plainwork2_%s_artpass_v01.png" % n)).convert("RGB").resize((w, h), Image.NEAREST)

PAD, HEAD = 24, 186
LW, LH = 1440, 960            # the scale line-up
TW, TH = 1200, 800            # each option tile
GW = 2 * TW + PAD             # grid width
W = PAD + GW + PAD
H = HEAD + 44 + LH + PAD + 3 * (44 + TH + PAD) + 110
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "PLAINWORK test v02: machine scale, 6 options   (Codex base + Art pass)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 90), "Director on v01: \"looks like a giant Dieter Rams product... adjust the scale... base colour more grey... the new looks too new... more options\".\n"
       "Same Rams grammar (soft box, grille grid, one big round control, label plate), proportioned like plant.", font=F(26), fill=TXT)
def cap(x, y, t, c=AMB, s=30): d.text((x, y), t, font=F(s, True), fill=c)
y = HEAD
cap(PAD, y, "SCALE LINE-UP: options A-D in the Master's grey, with the 1.8 m Master")
sheet.paste(pic("lineup", LW, LH), (PAD, y + 44))
# right of the line-up: what changed and how each point is met
x = PAD + LW + PAD; ty = y
d.rectangle((x - 10, ty - 6, W - PAD, y + 44 + LH), fill=(42, 42, 45))
BLOCKS = [
 ("WHAT CHANGED FROM v01", AMB, True, 30),
 ("SCALE: 2.2-6 m tall, not 1.5 m. Machine detail in\nplace of gadget detail: welded panel seams,\nbolted hatches, bolt rows, a kick plate and step,\nconduits into the ground, a hand-wheel for a\ngloved hand.", TXT, False, 24),
 ("COLOUR: neutral mid grey enamel (~#6E6F70),\nno blue-slate.", TXT, False, 24),
 ("FURNITURE SCALE (E, F): director: \"look at Rams'\nfurniture\". An exposed frame and slotted rails,\nplain modules hung on pins, visible joints,\nbig panels, nothing tiny.", TXT, False, 24),
 ("NOT TOO NEW: the newest is in service already:\nscuffed edges, grime and soot in the seams, oil\nstreaks, frost at the foot. No 100-year state\nhere; v01's stays as the old state.", TXT, False, 24),
 ("ANCIENT TWIN beside each: darker stone so it\nreads apart from far away; ceramic grille, dark\nbronze wheel, glyph band; worn smooth, no welds,\nno bolts, no yellow.", TXT, False, 24),
 ("THE FIGURE: the director's new Master pick as a\nstand-in (hood, long padded coat, scarf, steel\nshoulder and arm plates, stripe band). Not a\nturnaround.", TXT, False, 24),
 ("RULES CHECKED", AMB, True, 30),
 ("#F2B226 on the one big control; hazard stripes only on\nkick plates, steps and edges. No white plastic, no TE\norange, no iron or bronze on the Master's\nmachines. PS2-sharp, detail in the textures.", TXT, False, 24),
]
for t, c, b, s in BLOCKS:
    s = s - 2                                   # v02 column is long: one size down
    d.multiline_text((x, ty), t, font=F(s, b), fill=c, spacing=5); ty += (t.count("\n") + 1) * (s + 7) + (6 if b else 12)
OPT = [("a", "A  CABINET: 2.6 m, low detail, 0.6 m hand-wheel"),
       ("b", "B  PLANT UNIT: 4 m, medium detail, 1 m hand-wheel"),
       ("c", "C  PLANT BLOCK: 6 m, high detail, ladder + landing"),
       ("d", "D  LONG FEEDER: 2.2 m tall, 7 m long, medium detail"),
       ("e", "E  RAIL FRAME: 4.5 m slotted rails, modules hung on pins"),
       ("f", "F  OPEN FRAME: 2.6 m table-like frame, hung modules")]
y2 = y + 44 + LH + PAD
for i, (k, t) in enumerate(OPT):
    tx = PAD + (i % 2) * (TW + PAD); ty2 = y2 + (i // 2) * (44 + TH + PAD)
    cap(tx, ty2, t + "   (left: Master; right: Ancient)", s=26)
    sheet.paste(pic(k, TW, TH), (tx, ty2 + 44))
d.text((PAD, H - 90), "Sizes are as asked of Codex; read them against the 1.8 m figure. Known slips: in C the figure's hood is down; in the line-up C's lever handle is "
       "yellow too (only the hand-wheel should be). Fixed in the pass the director picks.", font=F(24), fill=DIM)
d.text((PAD, H - 56), "Art, 2026-12-03. Test only, not a lock. v01 (new / 100 years / Ancient + UI strip) is kept: reports/board/img/Art - Plainwork test v01.png.", font=F(24), fill=DIM)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
