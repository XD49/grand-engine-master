"""UI pass v01 for the Codex UI paint-overs, plus the board card sheet. 2D only (Pillow), no GPU.
- crop the Codex image to 16:9 (centre), box-shrink to the P2 grid 960 x 540,
- 32 colours per frame, HUD + scene together (octree, no dither: hard flat planes; 16 by median cut greyed the scene lights), danger red #E8553C held where Codex drew a strong red,
- point-scale x2 back to 1920 x 1080, so one HUD pixel = 2 x 2 screen pixels.
Input: _codex/ui_<dir>_<frame>_v01.png (raw, not tracked). Output: reports/board/img/UI Designer - Codex UI <dir> <frame> v01.png
and the card sheet reports/board/img/UI Designer - Codex UI directions card v01.png. Exits if an output exists.
"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.join(ROOT, "_codex")
OUT = os.path.join(ROOT, "reports", "board", "img")
RED = (0xE8, 0x55, 0x3C)
DIRS = [("cast", "D1 Cast plate"), ("tag", "D2 Field tags"), ("glass", "D3 Gauge glass")]
FRAMES = [("hud", "In-game HUD"), ("log", "Log: raider entry"), ("build", "Build menu")]
FONT = os.path.join(ROOT, "fonts")


def ui_pass(im):
    im = im.convert("RGB")
    w, h = im.size
    if w / h > 16 / 9:
        nw = round(h * 16 / 9); im = im.crop(((w - nw) // 2, 0, (w - nw) // 2 + nw, h))
    else:
        nh = round(w * 9 / 16); im = im.crop((0, (h - nh) // 2, w, (h - nh) // 2 + nh))
    small = im.resize((960, 540), Image.BOX)
    q = small.quantize(colors=32, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.NONE).convert("RGB")
    a = np.array(small, dtype=np.int16)
    red = (a[..., 0] > 190) & (a[..., 1] < 110) & (a[..., 2] < 100)
    qa = np.array(q)
    qa[red] = RED
    return Image.fromarray(qa.astype(np.uint8)).resize((1920, 1080), Image.NEAREST)


def font(name, px):
    for root, _, files in os.walk(FONT):
        for f in files:
            if f.startswith(name) and f.endswith(".ttf"):
                return ImageFont.truetype(os.path.join(root, f), px)
    return ImageFont.load_default()


def main():
    done = {}
    for d, _ in DIRS:
        for f, _ in FRAMES:
            src = os.path.join(RAW, "ui_%s_%s_v01.png" % (d, f))
            out = os.path.join(OUT, "UI Designer - Codex UI %s %s v01.png" % (d, f))
            if not os.path.exists(src):
                print("missing", src); continue
            if not os.path.exists(out):
                ui_pass(Image.open(src)).save(out)
            done[(d, f)] = out
    card = os.path.join(OUT, "UI Designer - Codex UI directions card v01.png")
    if os.path.exists(card):
        sys.exit("exists: " + card)
    tw, th, pad, lw, top = 640, 360, 16, 220, 120
    W = lw + 3 * (tw + pad) + pad
    H = top + 4 * (th + 40) + 60
    sheet = Image.new("RGB", (W, H), (0x14, 0x16, 0x1C))
    dr = ImageDraw.Draw(sheet)
    fb, fs = font("BarlowCondensed-Bold", 34), font("BarlowCondensed-SemiBold", 22)
    dr.text((pad, 20), "UI art direction, Codex try: 3 directions on 3 screens (Codex base + UI pass, PROPOSED)", font=fb, fill=(0xE8, 0xE0, 0xD0))
    dr.text((pad, 66), "UI pass: 960 x 540 grid shown x2, 32 colours per frame (HUD + scene), no dither, danger red #E8553C held. Codex letters are not final: real text is re-set in our fonts after a pick.", font=fs, fill=(0xA8, 0xA0, 0x90))
    rows = [("now", "Now: H2 worn")] + DIRS
    olds = {"hud": "UI Designer - H2 PS2 P2 960x540 at 1080p.png", "log": "UI Designer - PS2 screens - Log raider entry 1080p.png",
            "build": "UI Designer - PS2 screens - Build menu 1080p.png"}
    for r, (d, dl) in enumerate(rows):
        y = top + r * (th + 40)
        dr.text((pad, y + th // 2 - 20), dl, font=fb, fill=(0xD8, 0xA2, 0x4A) if d != "now" else (0x9C, 0xA4, 0xB0))
        for c, (f, fl) in enumerate(FRAMES):
            x = lw + pad + c * (tw + pad)
            p = os.path.join(OUT, olds[f]) if d == "now" else done.get((d, f))
            if p and os.path.exists(p):
                sheet.paste(Image.open(p).convert("RGB").resize((tw, th), Image.BOX), (x, y))
            dr.text((x, y + th + 6), fl + ("" if d == "now" else "  ·  Codex base + UI pass"), font=fs, fill=(0xA8, 0xA0, 0x90))
    sheet.save(card)
    print("wrote", card, sheet.size)


if __name__ == "__main__":
    main()
