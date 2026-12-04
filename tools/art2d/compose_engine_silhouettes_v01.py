# Art, 2026-12-03: ENGINE SILHOUETTES step 2 sheet. The grey box v05 at 1.25x is SIGNED (L30); step 2 explores the
# DRAFT top (crown D3, beam D4, corner towers, exhaust) as silhouettes, then paints 3 picks. Codex base + Art pass.
# Run after tools/blender/make_art_engine_silhouette_v01.py and the art passes:
#   python tools/art2d/compose_engine_silhouettes_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
SRC = os.path.join(ROOT, "reports", "art", "codex", "engine")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine silhouettes v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
def img(p, w, h, nearest=True): return Image.open(p).convert("RGB").resize((w, h), Image.NEAREST if nearest else Image.LANCZOS)

PAD, HEAD, CW = 24, 150, 1000
W = PAD + 3 * CW + 2 * PAD + PAD
R1W, R1H = 2 * CW + PAD, int((2 * CW + PAD) * 1024 / 1536)
BH = 625
PH = int(CW * 1024 / 1536)
H = HEAD + 44 + BH + PAD + 44 + R1H + PAD + 44 + PH + 144
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE SILHOUETTES, step 2: the DRAFT top on the signed base   (Codex base + Art pass)", font=F(54, True), fill=AMB)
d.text((PAD, 94), "The director signed grey box v05 at 1.25x (L30). Black = signed and fixed. Grey = DRAFT, open (crown D3, beam D4, corner towers, exhaust). "
       "Blue = the 1.8 m Master.", font=F(27), fill=TXT)
def cap(x, y, t, s=30, c=AMB): d.text((x, y), t, font=F(s, True), fill=c)
y = HEAD
cap(PAD, y, "THE SIGNED BASE (Blender, exact): far front, 110 m out")
sheet.paste(img(os.path.join(RD, "ART_EngineSil_far_front_v01.png"), CW, BH, False), (PAD, y + 44))
cap(PAD + CW + PAD, y, "Three-quarter from the ground, 60 m out")
sheet.paste(img(os.path.join(RD, "ART_EngineSil_mid_threeq_v01.png"), CW, BH, False), (PAD + CW + PAD, y + 44))
tx = PAD + 2 * (CW + PAD); ty = y
d.rectangle((tx - 10, ty - 6, W - PAD, HEAD + 44 + BH + PAD + 44 + R1H), fill=(42, 42, 45))
BLOCKS = [
 ("HOW", AMB, True, 30),
 ("Same method as the raiders. Blender renders\nthe signed grey box as a flat silhouette. Codex\ndraws 8 tops on that base (round 1). Art picks 3\nand Codex paints them in third person from\nthe grey box view.", TXT, False, 24),
 ("ROUND 1: ART PICKS 1, 4, 7", AMB, True, 30),
 ("1  thin spindle crown, stubby towers: the\n   Governor reads as one clean upright mark.", TXT, False, 24),
 ("4  tall towers above a small crown: the\n   \"piston shafts\" the director missed, the\n   strongest outline from far away.", TXT, False, 24),
 ("7  ring crown, beam up its middle, tapered\n   chimneys: a circle on top (the Ancients'\n   shape, D8) with the beam (D4).", TXT, False, 24),
 ("LEFT OUT", AMB, True, 30),
 ("2  low stepped cap: the top reads flat again.\n3  thin stacks: lost from far away.\n5  balls on long arms: wide and fragile.\n6  horns: reads as a monster, like a raider.\n8  ring of pipes reads as a gear (no\n   decorative gears).", TXT, False, 24),
 ("All 8 keep the base and stay mirror\nsymmetrical (L02). Codex simplified the base a\nlittle; the Blender render is the true shape.", DIM, False, 22),
]
for t, c, b, s in BLOCKS:
    d.multiline_text((tx, ty), t, font=F(s, b), fill=c, spacing=6); ty += (t.count("\n") + 1) * (s + 8) + (6 if b else 14)
y2 = y + 44 + BH + PAD
cap(PAD, y2, "ROUND 1: 8 tops on the signed base (picks outlined)")
r1 = img(os.path.join(SRC, "codex_engine_sil_r1_artpass_v01.png"), R1W, R1H)
sheet.paste(r1, (PAD, y2 + 44)); cw, ch = R1W / 4, R1H / 2
for n in range(8):
    cx, cy = PAD + (n % 4) * cw, y2 + 44 + (n // 4) * ch
    pick = n + 1 in (1, 4, 7)
    d.rectangle((cx + 10, cy + 10, cx + 70, cy + 64), fill=AMB if pick else (90, 90, 92))
    d.text((cx + 28, cy + 14), str(n + 1), font=F(40, True), fill=(20, 20, 20) if pick else TXT)
    if pick: d.rectangle((cx + 4, cy + 4, cx + cw - 4, cy + ch - 4), outline=AMB, width=6)
y3 = y2 + 44 + R1H + PAD
for i, (k, t) in enumerate((("pick1", "PICK 1: spindle crown"), ("pick4", "PICK 4: tall towers, small crown"), ("pick7", "PICK 7: ring crown + beam, tapered chimneys"))):
    x = PAD + i * (CW + PAD)
    cap(x, y3, t + "  (third person)", s=28)
    sheet.paste(img(os.path.join(SRC, "codex_engine_sil_%s_artpass_v01.png" % k), CW, PH), (x, y3 + 44))
d.text((PAD, H - 100), "Known slips in the paintings: Codex simplified the cylinder frames (the base is fixed by L30 and the grey box, not by these); "
       "pick 1 has a brass tip on the spindle (L13: brass only on rails and the lever).", font=F(24), fill=DIM)
d.text((PAD, H - 66), "Everything in grey/the picks is DRAFT; only the black base is locked (L30). Base: tools/blender/make_art_engine_silhouette_v01.py. "
       "Art, 2026-12-03. PROPOSAL: the director picks one top (or none) for the next pass.", font=F(24), fill=DIM)
sheet.save(OUT); print("SHEET", OUT, sheet.size)
