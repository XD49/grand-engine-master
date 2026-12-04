"""Relabel old board pictures that use retired names (ch1 World Book §6 GAP 1). 2D text fixes only (Pillow), no GPU.

Retired -> now: "the Waking Engine" -> the Grand Engine; "the Grand Ignition" -> the Great Burnout; "the Last Exhaust" -> the Cold Smoke;
"Driver" -> the Master; "each arm you wake" -> each face you open; Glowplug "leap 4 m" -> locked pounce from up to 10 m.
The cross-section's engine box is redrawn as a small stepped pyramid (2D). Shapes inside renders are NOT fixed here
(region strip panel 1 and the Home dusk sheets show the old relic engine: they need a GPU paint-over, ch1 sheet 1-D).

Each fix: the old words are found inside a rough box (pixels far from the local background), wiped with a row-by-row
blend of the background at the box's left and right edges, and the new words are drawn in the old colour and size.
Originals are kept; outputs get new names and a footer line. Exits if an output exists (keep every version).
Run: python tools/art2d/relabel_old_pictures_v01.py
"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
SUB, FOOT_BG = (160, 160, 160), (34, 34, 36)


def wipe_and_write(im, tight, text, size, bold=False, align="center", colour=None, pad=4, pady=1):
    """tight = the old words' box (measured on the original). Wipe it with a row-by-row blend of the background
    just left and right of it, then write text at the same top, in the old colour (the pixel furthest from the background)."""
    a = np.asarray(im).astype(int)
    tx0, ty0, tx1, ty1 = tight
    wx0, wy0, wx1, wy1 = tx0 - pad, ty0 - pady, tx1 + pad + 1, ty1 + pady + 1
    l, r = a[wy0:wy1, max(wx0 - 2, 0)], a[wy0:wy1, min(wx1 + 1, a.shape[1] - 1)]
    tt = np.linspace(0, 1, wx1 - wx0)[None, :, None]
    bg = l[:, None, :] * (1 - tt) + r[:, None, :] * tt
    reg = a[wy0:wy1, wx0:wx1]
    if colour is None:
        dist = np.abs(reg - bg).sum(2)
        colour = tuple(int(v) for v in reg.reshape(-1, 3)[dist.argmax()])
    out = a.copy()
    out[wy0:wy1, wx0:wx1] = bg
    im2 = Image.fromarray(out.astype(np.uint8))
    d = ImageDraw.Draw(im2)
    f = F(size, bold)
    w = d.textlength(text, font=f)
    x = (tx0 + tx1) / 2 - w / 2 if align == "center" else tx0
    top = d.textbbox((0, 0), text, font=f)[1]
    d.text((x, ty0 - top), text, font=f, fill=colour)
    return im2


def label(im, xy, text, size, fg, cover=None, bg=(20, 18, 20)):
    """Black caption box (the style of the old sheets), over the old one."""
    d = ImageDraw.Draw(im)
    if cover:
        d.rectangle(cover, fill=bg)
    x, y = xy
    d.rectangle([x - 5, y - 3, x + d.textlength(text, font=F(size, True)) + 5, y + size + 5], fill=bg)
    d.text((x, y), text, font=F(size, True), fill=fg)
    return im


def footer(im, text):
    out = Image.new("RGB", (im.width, im.height + 40), FOOT_BG)
    out.paste(im, (0, 0))
    ImageDraw.Draw(out).text((16, im.height + 10), text, font=F(17), fill=SUB)
    return out


def save(im, name):
    p = os.path.join(IMG, name)
    if os.path.exists(p):
        sys.exit("exists: " + p)
    im.save(p)
    print("wrote", p, im.size)


def load(name):
    return Image.open(os.path.join(IMG, name)).convert("RGB")


jobs = []

# 1) GM's world cross-section: names + the engine box redrawn as a stepped pyramid
def cross_section():
    src = "Mechanist - world cross-section.png"
    im = load(src)
    im = wipe_and_write(im, (110, 325, 228, 337), "the Grand Engine", 13, True)
    im = wipe_and_write(im, (47, 465, 286, 475), "warm ring: grows with each face you open", 12, True, align="left")
    # wipe the old box engine (rows above the ground line blend the sky/glow at its sides), then a 4-step pyramid
    a = np.asarray(im).astype(int).copy()
    x0, y0, x1, y1 = 118, 340, 224, 430
    l, r = a[y0:y1, x0 - 3], a[y0:y1, x1 + 2]
    t = np.linspace(0, 1, x1 - x0)[None, :, None]
    a[y0:y1, x0:x1] = l[:, None, :] * (1 - t) + r[:, None, :] * t
    im = Image.fromarray(a.astype(np.uint8))
    d = ImageDraw.Draw(im)
    cx, base = 170, 430
    for i, (hw, h) in enumerate([(56, 16), (44, 16), (32, 16), (20, 14)]):
        yb = base - sum(s for _, s in [(56, 16), (44, 16), (32, 16), (20, 14)][:i])
        d.rectangle((cx - hw, yb - h, cx + hw, yb), fill=(52, 48, 48), outline=(40, 37, 37))
    d.rectangle((cx - 6, base - 12, cx + 6, base), fill=(236, 110, 60))  # the south mouth, lit
    im = footer(im, "Relabelled 12-03 by Art (2D text fix, GM's diagram): the Grand Engine (a stepped pyramid), each face you open. Original kept: %s" % src)
    save(im, "Art - world cross-section relabelled v01.png")


# 2) GM's lore timeline
def timeline():
    src = "Mechanist - lore timeline.png"
    im = load(src)
    im = wipe_and_write(im, (314, 145, 486, 156), "THE GREAT BURNOUT", 16, True)
    im = wipe_and_write(im, (60, 279, 203, 291), "and the Grand Engine.", 13)
    im = wipe_and_write(im, (584, 263, 755, 275), "the edge: the Cold Smoke.", 13)
    im = wipe_and_write(im, (861, 247, 1017, 259), "Grand Engine and learn", 13)
    im = wipe_and_write(im, (866, 263, 1012, 275), "the rites. Each face you", 13)
    im = wipe_and_write(im, (874, 279, 1006, 291), "open warms the land.", 13)
    im = footer(im, "Relabelled 12-03 by Art (2D text fix, GM's diagram): Great Burnout, Grand Engine, Cold Smoke. Original kept: %s" % src)
    save(im, "Art - lore timeline relabelled v01.png")


# 3) GM's lore region map
def region_map():
    src = "Mechanist - lore region map.png"
    im = load(src)
    im = wipe_and_write(im, (378, 59, 522, 69), "THE COLD SMOKE", 14, True, colour=(229, 227, 219))
    # the centre label sits across the HOME ring line: rebuild that band as inside / outside fill + the ring line
    a = np.asarray(im).astype(int).copy()
    ins, outs = a[530, 450].copy(), a[509, 300].copy()
    ring = a[555, 450].copy()
    yy, xx = np.mgrid[497:522, 360:541]
    rr = np.hypot(xx - 450, yy - 470)
    a[497:522, 360:541] = np.where((rr < 85)[..., None], ins, outs)
    im = Image.fromarray(a.astype(np.uint8))
    ImageDraw.Draw(im).ellipse((365, 385, 535, 555), outline=tuple(int(v) for v in ring), width=2)
    d = ImageDraw.Draw(im)
    t = "the Grand Engine"
    d.text((450 - d.textlength(t, font=F(12, True)) / 2, 503 - d.textbbox((0, 0), t, font=F(12, True))[1]), t, font=F(12, True), fill=(245, 190, 90))
    im = wipe_and_write(im, (932, 382, 1145, 394), "the Grand Engine, lever-box shrines", 12, align="left")
    im = wipe_and_write(im, (932, 557, 1059, 566), "THE COLD SMOKE", 13, True, align="left")
    im = wipe_and_write(im, (933, 615, 1337, 627), "Siphons come in from the Cold Smoke, drawn by your engine's noise.", 12, align="left")
    im = footer(im, "Relabelled 12-03 by Art (2D text fix, GM's diagram): Grand Engine, Cold Smoke. Original kept: %s" % src)
    save(im, "Art - lore region map relabelled v01.png")


# 4) Glowplug v0 sheet: Driver -> the Master; the 4 m leap marked as old (locked: up to 10 m)
def glowplug():
    src = "Art - Glowplug v0.png"
    im = load(src)
    OR, TX = (255, 176, 74), (240, 236, 228)
    label(im, (70, 355), "Master", 16, OR, cover=(62, 348, 126, 378), bg=(20, 18, 20))
    label(im, (20, 64), "Side view, 1 m tiles: the Master 1.8 m, Siphon, Glowplug 1.8 m long, 0.9 m high", 18, TX, cover=(14, 60, 662, 88))
    im = wipe_and_write(im, (16, 414, 895, 432), "Pounce: crouch 0.5 s with the head lit, leap (4 m in this grey box; locked now: up to 10 m), then stuck 1.5 s",
                        18, True, align="left")
    label(im, (550, 462), "2  Leap: 4 m here (now up to 10 m), still hot", 16, TX, cover=(544, 456, 726, 486))
    im = footer(im, "Relabelled 12-03 by Art (2D text fix): 'Driver' is the Master; the pounce is from up to 10 m (locked). Original kept: %s" % src)
    save(im, "Art - Glowplug v0 relabelled v01.png")


# 5) First look v03 region strip: panel 5 name only (panel 1's old engine needs a GPU paint-over: sheet 1-D)
def region_strip():
    src = "Art - first look v03 region strip.png"
    im = load(src)
    label(im, (8, 2311), "5  The Cold Smoke: soot-snow over buried engine parts", 22, (240, 236, 228), cover=(0, 2302, 560, 2344))
    im = footer(im, "Relabelled 12-03 (panel 5 name only). Panel 1 still shows the old relic engine: needs GPU (ch1 sheet 1-D). Original kept.")
    save(im, "Art - first look v03 region strip relabelled v01.png")


for fn in (cross_section, timeline, region_map, glowplug, region_strip):
    fn()
