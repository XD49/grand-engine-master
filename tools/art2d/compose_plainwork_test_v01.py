# Art, 2026-12-03: the "PLAINWORK" test sheet (director GO): one machine 3 ways + a UI strip. Codex base + Art pass.
# Run after the art passes in reports/art/codex/plainwork/:
#   python tools/art2d/compose_plainwork_test_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "reports", "art", "codex", "plainwork")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Plainwork test v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
VER = {"uistrip": "v02"}                 # v01 UI strip had fantasy icons; re-run with machine pictograms
def pic(n, w, h): return Image.open(os.path.join(SRC, "codex_plainwork_%s_artpass_%s.png" % (n, VER.get(n, "v01")))).convert("RGB").resize((w, h), Image.NEAREST)

PAD, HEAD = 24, 150
BW, BH = 1920, 1280                     # the main 3-way view
SW, SH = 624, 416                      # the smaller views
TXW = 900
W = PAD + BW + PAD + TXW + PAD
H = HEAD + 44 + BH + PAD + 44 + SH + 120
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "PLAINWORK test v01: one machine, 3 ways   (Codex base + Art pass)", font=F(54, True), fill=AMB)
d.text((PAD, 94), "A tray feeder control box. Third person at eye height. Director's materials: Master = worn enamelled steel, printed labels and yellow, welded repairs. "
       "Ancient = stone, ceramic, dark bronze, glyph marks, worn smooth.", font=F(26), fill=TXT)
def cap(x, y, t, c=AMB, s=30): d.text((x, y), t, font=F(s, True), fill=c)
y = HEAD
cap(PAD, y, "THE SAME MACHINE 3 WAYS:  1) Master, new    2) Master, after 100 years    3) Ancient, \"Old Plainwork\"")
sheet.paste(pic("triptych", BW, BH), (PAD, y + 44))
y2 = y + 44 + BH + PAD; x = PAD
for n, t in (("100y", "2) after 100 years, close: the repair layer"), ("ancient", "3) Ancient, close: worn smooth, no welds"), ("uistrip", "UI strip: D1's plate as a nameplate")):
    cap(x, y2, t, s=26); sheet.paste(pic(n, SW, SH), (x, y2 + 44)); x += SW + PAD
# right column: the rules and how each one is met
x = PAD + BW + PAD; ty = HEAD
d.rectangle((x - 10, ty - 6, x + TXW, H - 90), fill=(42, 42, 45))
BLOCKS = [
 ("THE FAMILY (one grammar)", AMB, True, 30),
 ("Big soft-cornered box on short feet, a grille grid\nof round holes, ONE big round knob, a small round\ngauge window, a thin label strip across the top,\neverything on one grid.", TXT, False, 24),
 ("1) MASTER, NEW", AMB, True, 28),
 ("Clean slate-grey enamelled steel. Printed label\nstrip: pictograms, no words. #F2B226 on the one\nknob only.", TXT, False, 24),
 ("2) MASTER, AFTER 100 YEARS", AMB, True, 28),
 ("Same shell: enamel chipped to bare steel, rust\nruns, labels faded, soot on top, frost low down.\nRepair layer = the Master (L21): rough bolted\npatch plates, lumpy welds, a hazard-stripe patch.", TXT, False, 24),
 ("3) ANCIENT, \"OLD PLAINWORK\"", AMB, True, 28),
 ("Same grid, proportions and round controls in\ncarved stone, a crazed ceramic grille and dark\nbronze knob and gauge rim. Glyph marks, no words.\nWorn smooth; no welds, no bolts, no yellow.", TXT, False, 24),
 ("UI STRIP", AMB, True, 28),
 ("D1's plate shape kept (heavy, bolted, chunky at\nsmall size) but in the Master's enamel: tray,\nhopper, heat and frost pictograms, one gauge,\none yellow button and a hazard bar. D1 was cast\niron + brass: see note.", TXT, False, 24),
 ("RULES CHECKED", AMB, True, 28),
 ("No white plastic. No TE orange. No iron or bronze\non the Master's machine. Hazard stripes only on the\nrepair patch and the UI bar. PS2-sharp: plain\nshapes, detail in the textures. No Victorian or Frostpunk look.", TXT, False, 24),
]
for t, c, b, s in BLOCKS:
    d.multiline_text((x, ty), t, font=F(s, b), fill=c, spacing=6); ty += (t.count("\n") + 1) * (s + 8) + (6 if b else 18)
d.text((PAD, H - 70), "Note for UI: the director's material pick puts the UI strip in enamelled steel, not D1's cast iron and brass. "
       "If D1 must stay iron, the strip keeps this shape and layout in iron. Art, 2026-12-03. Test only, not a lock.", font=F(24), fill=DIM)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
