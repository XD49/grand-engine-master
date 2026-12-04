"""The engine, 20 concept pictures: contact sheet (5 x 4) with numbers and short captions. 2D only (Pillow), no GPU.

Run: python tools/art2d/compose_engine_contact_v01.py
Inputs: reports/art/codex/engine/engine_concepts_v01.json and the pictures it lists (Codex base + Art pass).
Output: reports/art/codex/engine/codex_ge_contact_v01.png (exits if it exists: keep every version).
"""
import json
import os
import sys
import textwrap

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
EN = os.path.join(ROOT, "reports", "art", "codex", "engine")
OUT = os.path.join(EN, "codex_ge_contact_v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
J = json.load(open(os.path.join(EN, sys.argv[1] if len(sys.argv)>1 else "engine_concepts_v01.json"), encoding="utf-8"))
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG, FLAG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36), (200, 150, 110)
TW, TH, PAD, COLS, CAP = 480, 320, 16, 5, 86
items = J["items"]
rows = (len(items) + COLS - 1) // COLS
W = PAD + COLS * (TW + PAD)
H = 80 + rows * (TH + CAP + PAD) + 40
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((PAD, 18), J["title"], font=F(30, True), fill=AMBER)
for i, it in enumerate(items):
    x = PAD + (i % COLS) * (TW + PAD)
    y = 70 + (i // COLS) * (TH + CAP + PAD)
    img.paste(Image.open(os.path.join(ROOT, it["file"])).convert("RGB").resize((TW, TH), Image.NEAREST), (x, y))
    d.rectangle((x, y, x + 40, y + 30), fill=(10, 10, 14))
    d.text((x + 6, y + 3), "%02d" % it["n"], font=F(22, True), fill=AMBER)
    lines = textwrap.wrap(it["caption"], 62)[:3]
    for k, ln in enumerate(lines):
        d.text((x, y + TH + 6 + k * 19), ln, font=F(15), fill=TXT)
    if it["departs"]:
        d.text((x, y + TH + 6 + 3 * 19), "Departs: " + textwrap.shorten(it["departs"], 58), font=F(14), fill=FLAG)
d.text((PAD, H - 34), J["note"], font=F(17), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
