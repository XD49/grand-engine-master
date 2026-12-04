"""v02: same as v01 with the bigger shoulder joint (Codex edits of the v01 views). Contact sheet of the Knocker A Codex multi-view set (front, left side, back, 3/4) made as Meshy multi-image input.
Copies the four raw Codex images from _codex/ to reports/art/meshy/multiview/ (unchanged: these are the Meshy inputs,
so no Art pass) and draws one sheet with a shared foot line and top line to check that the views agree in scale.
Run: python reports/art/meshy/compose_knocker_a_codex_multiview_v02.py   (Pillow only, no GPU)
"""
import os, shutil
import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
RAW = os.path.join(ROOT, "_codex", "codex_knocker_a_mv_%s_v02.png")
MV = os.path.join(HERE, "multiview"); os.makedirs(MV, exist_ok=True)
OUT = os.path.join(HERE, "art-knocker-a-codex-multiview-v02.png")
if os.path.exists(OUT): raise SystemExit("exists: " + OUT)
VIEWS = [("front", "Front"), ("side", "Left side (claw side)"), ("back", "Back (the weak side: open frame)"), ("threeq", "3/4 front (hammer side)")]

F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 32); sub = ImageFont.truetype(F + "arial.ttf", 18); lab = ImageFont.truetype(F + "arialbd.ttf", 20)
body = ImageFont.truetype(F + "arial.ttf", 18)
BG, ORA, TXT, DIM = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160)


def extent(im):
    """Top and bottom row of the creature (pixels clearly darker than the light grey background)."""
    a = np.asarray(im.convert("L")).astype(int)
    rows = np.where((a < 170).sum(axis=1) > 3)[0]
    return int(rows[0]), int(rows[-1])


T = 560; PAD = 40; GAP = 16
W = PAD * 2 + 4 * T + 3 * GAP
sheet = Image.new("RGB", (W, 1000), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 26), "Knocker A: new multi-view set for Meshy (v02). Bigger shoulder joint, same design, same scale", font=title, fill=ORA)
d.text((PAD, 72), "Codex base, no Art pass (these go to Meshy as they are). Flat light background, even light, no text, no scale figure, "
       "no ground shadow. v02: thick riveted shoulder bracket with a big pivot hub. Orange lines: front view top and feet.", font=sub, fill=DIM)
y = 140; ext = {}
for i, (k, cap) in enumerate(VIEWS):
    shutil.copyfile(RAW % k, os.path.join(MV, "codex_knocker_a_mv_%s_v02.png" % k))
    im = Image.open(RAW % k).convert("RGB"); ext[k] = extent(im)
    x = PAD + i * (T + GAP)
    sheet.paste(im.resize((T, T), Image.LANCZOS), (x, y))
    d.text((x, y - 28), cap, font=lab, fill=ORA)
s = T / 1024.0
for row in ext["front"]:
    yy = y + int(row * s); d.line((PAD - 10, yy, W - PAD + 10, yy), fill=ORA, width=2)
y += T + 24
for i, (k, cap) in enumerate(VIEWS):
    t, b = ext[k]
    d.text((PAD + i * (T + GAP), y), "top %d px, feet %d px, height %d px" % (t, b, b - t), font=body, fill=TXT)
y += 40
d.text((PAD, y), "Files: reports/art/meshy/multiview/codex_knocker_a_mv_{front,side,back,threeq}_v02.png (1024 x 1024). "
       "Script: compose_knocker_a_codex_multiview_v02.py. Nothing sent to Meshy yet.", font=sub, fill=DIM)
sheet = sheet.crop((0, 0, W, y + 44)); sheet.save(OUT); print("WROTE", OUT, sheet.size, ext)
