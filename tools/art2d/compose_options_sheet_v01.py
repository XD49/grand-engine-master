"""Options sheet: a grid of labelled pictures with one caption and a "Departs:" line each. 2D only (Pillow), no GPU.

Used for the overnight gap blocks (the Master, the Siphons, the mend, endgame, first hour).
Run: python tools/art2d/compose_options_sheet_v01.py <config.json>
Config (JSON): {"title": str, "note": str, "out": repo-relative png, "cols": int, "tile": [w, h],
                "items": [{"file": repo-relative png, "label": str, "caption": str, "departs": str,
                           "crop": [x0, y0, x1, y1] (optional, raw pixels)}]}
The output exits if it exists (keep every version).
"""
import json
import os
import sys
import textwrap

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = json.load(open(sys.argv[1], encoding="utf-8"))
OUT = os.path.join(ROOT, C["out"])
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG, FLAG = (242, 178, 38), (236, 236, 236), (160, 160, 160), (34, 34, 36), (200, 150, 110)
TW, TH = C.get("tile", [760, 506])
PAD, COLS = 20, C.get("cols", 2)
WRAP = max(40, TW // 9)
items = C["items"]


def cap_lines(it):
    lines = textwrap.wrap(it["caption"], WRAP)
    if it.get("departs"):
        lines += ["\x00" + l for l in textwrap.wrap("Departs: " + it["departs"], WRAP)]
    return lines


CAP = 40 + 21 * max(len(cap_lines(it)) for it in items)
rows = (len(items) + COLS - 1) // COLS
W = PAD + COLS * (TW + PAD)
H = 84 + rows * (TH + CAP + PAD) + 44
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((PAD, 20), C["title"], font=F(32, True), fill=AMBER)
for i, it in enumerate(items):
    x = PAD + (i % COLS) * (TW + PAD)
    y = 76 + (i // COLS) * (TH + CAP + PAD)
    im = Image.open(os.path.join(ROOT, it["file"])).convert("RGB")
    if it.get("crop"):
        im = im.crop(tuple(it["crop"]))
    s = min(TW / im.width, TH / im.height)
    im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.NEAREST)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(20, 22, 30))
    img.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    d.text((x, y + TH + 6), it["label"], font=F(20, True), fill=AMBER)
    for k, ln in enumerate(cap_lines(it)):
        flag = ln.startswith("\x00")
        d.text((x, y + TH + 34 + k * 21), ln.lstrip("\x00"), font=F(16), fill=FLAG if flag else TXT)
d.text((PAD, H - 36), C["note"], font=F(17), fill=SUB)
os.makedirs(os.path.dirname(OUT), exist_ok=True)
img.save(OUT)
print("wrote", OUT, img.size)
