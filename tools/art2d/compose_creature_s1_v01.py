"""Creature stage 1 board sheet (any creature): the four Blender renders (Eevee + ray tracing) side by side with the Master. 2D only.
Run: python tools/art2d/compose_creature_s1_v01.py tools/art2d/creature_s1/<name>.json
Config keys: rdir (renders folder, from the repo root), prefix (e.g. "SiA_s1"), ver, out (file name in reports/board/img/),
title, sub, captions {front, side, back, threeq}, notes (lines; "%s" is replaced by stats.txt), footer.
Exits if the output exists (never overwrite)."""
import json, os, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = json.load(open(sys.argv[1], encoding="utf-8"))
OUT = os.path.join(ROOT, "reports", "board", "img", C["out"])
if os.path.exists(OUT): sys.exit("exists: " + OUT)
RD = os.path.join(ROOT, C["rdir"])
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)
S = 560
W = 40 + 4 * (S + 16) + 24
H = 120 + S + 60 + 30 * len(C["notes"]) + 70
img = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(img)
d.text((40, 20), C["title"], font=F(34, True), fill=AMBER)
d.text((40, 66), C["sub"], font=F(18), fill=SUB)
for i, n in enumerate(("front", "side", "back", "threeq")):
    x = 40 + i * (S + 16)
    img.paste(Image.open(os.path.join(RD, "%s_%s_%s.png" % (C["prefix"], n, C["ver"]))).convert("RGB").resize((S, S), Image.LANCZOS), (x, 110))
    d.rectangle([x, 110, x + S, 110 + S], outline=(70, 70, 74), width=2)
    d.text((x, 110 + S + 10), C["captions"][n], font=F(19, True), fill=AMBER)
y = 110 + S + 50
STATS = open(os.path.join(RD, "stats.txt"), encoding="utf-8").read().strip()
for i, t in enumerate(C["notes"]):
    d.text((40, y + i * 30), "- " + (t % STATS if "%s" in t else t), font=F(18), fill=TXT)
d.text((40, H - 40), C["footer"], font=F(15), fill=SUB)
img.save(OUT); print("wrote", OUT, img.size)
