"""Raider design explore sheet v01 (Codex base + Art pass), any raider. 2D only (Pillow + scipy), no GPU, no Blender.

Run: python tools/art2d/draw_raider_codex_explore_v01.py <config.json>
Config (tools/art2d/raider_explore/<raider>_v01.json): name, silhouettes (raw Codex sheet, 4 x 2, black creatures,
SOLID BLUE human for scale, no text), target_m (median creature height in metres after scaling), mpx (px per metre),
today (render path + caption), keep_l / keep_r (must-keep lines), tags / notes (1..8), picks {num: letter},
designs [[letter, num, title, less-plain line, watch line, art-passed image]], out.
Silhouettes: blue pixels = the human, all other non-white pixels = the creature, shown pure black. All eight are scaled
by ONE factor so their median height is target_m beside our 1.8 m Master (Codex's own scale is not trusted).
"""
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy import ndimage

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = json.load(open(sys.argv[1], encoding="utf-8"))
OUT = os.path.join(ROOT, C["out"])
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)

# ---------- silhouettes ----------
rgb = np.array(Image.open(os.path.join(ROOT, C["silhouettes"])).convert("RGB")).astype(np.int16)
r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
blue = (b > 120) & (b - r > 60) & (b - g > 30)
ink = (rgb.sum(-1) < 3 * 200) & ~blue
lab, n = ndimage.label(ink, structure=np.ones((3, 3)))
objs = ndimage.find_objects(lab)
areas = ndimage.sum(np.ones_like(lab), lab, index=range(1, n + 1))
big = [i for i in range(n) if areas[i] > 0.15 * areas.max()]
Hh = rgb.shape[0]
big.sort(key=lambda i: (0 if (objs[i][0].start + objs[i][0].stop) / 2 < Hh / 2 else 1, objs[i][1].start))
assert len(big) == 8, "found %d creatures" % len(big)
sil = {}
for k, i in enumerate(big):
    ys, xs = objs[i]
    keep = lab[ys, xs] == i + 1
    # small detached bits inside the box (chains, spikes) belong to the creature
    for j in np.unique(lab[ys, xs]):
        if j and j != i + 1 and areas[j - 1] > 20 and (j - 1) not in big:
            keep |= lab[ys, xs] == j
    sil[k + 1] = Image.fromarray(np.where(keep, 0, 255).astype(np.uint8))

MPX = C["mpx"]
med = float(np.median([s.height for s in sil.values()]))
K = C["target_m"] * MPX / med
MH = int(1.8 * MPX)


def master(d, x, gy):
    """Our Master, 1.8 m: round helmet, boxy plated torso, the yellow/black band, no gun. 15u wide."""
    u = MH / 54.0
    R = lambda a, b_, c, e, f=(0, 0, 0): d.rectangle([x + a * u, gy - b_ * u, x + c * u, gy - e * u], fill=f)
    d.ellipse([x + 4.5 * u, gy - 54 * u, x + 10.5 * u, gy - 47 * u], fill=(0, 0, 0))
    R(3, 47, 12, 44); R(3.5, 44, 11.5, 27)            # shoulder plates, torso
    R(0.5, 46, 3, 30); R(12, 46, 14.5, 30)            # arms
    R(4, 27, 7.2, 0); R(7.8, 27, 11, 0)               # legs
    for k in range(4):                                 # yellow/black band across the chest
        R(3.5 + k * 2, 39, 4.5 + k * 2, 37, (242, 178, 38))


MW = int(15 * MH / 54.0) + 12  # room the Master takes in a cell


# ---------- page ----------
W = 2300
CELL_W = 236
cells = [s.resize((max(1, int(s.width * K)), max(1, int(s.height * K))), Image.LANCZOS).point(lambda v: 0 if v < 128 else 255)
         for s in (sil[i] for i in range(1, 9))]
CELL_H = max(max(c.height for c in cells), MH) + 50
DES_W = (W - 80 - 2 * 40) // 3
DES_H = int(DES_W * 1024 / 1536)
H = 120 + 250 + 70 + CELL_H + 110 + 60 + DES_H + 170 + 50
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 20), "%s design explore v01: same job, stronger shape (Codex base + Art pass)" % C["name"], font=F(36, True), fill=AMBER)
d.text((40, 68), C["subtitle"], font=F(18), fill=SUB)

y = 110
d.rectangle([40, y, W - 40, y + 240], outline=(90, 90, 96), width=2)
d.text((60, y + 12), "Must keep (locked or decided)", font=F(24, True), fill=AMBER)
for i, t in enumerate(C["keep_l"]):
    d.text((60, y + 50 + i * 36), "- " + t, font=F(17), fill=TXT)
for i, t in enumerate(C["keep_r"]):
    d.text((1180, y + 50 + i * 36), "- " + t, font=F(17), fill=TXT)

y = 110 + 250 + 20
d.text((40, y), "Round 1: 8 silhouettes (Codex), pure black at the same scale. Master 1.8 m, 1 m grid. Amber frame = Art's pick", font=F(24, True), fill=TXT)
d.text((40, y + 32), C["scale_note"] % {"K": K}, font=F(17), fill=SUB)
y += 70
PICKS = {int(k): v for k, v in C["picks"].items()}
for idx in range(9):
    x = 40 + idx * (CELL_W + 6)
    d.rectangle([x, y, x + CELL_W, y + CELL_H], fill=(220, 216, 208))
    gy = y + CELL_H - 24
    if idx == 0:
        t = Image.open(os.path.join(ROOT, C["today"])).convert("RGB")
        t.thumbnail((CELL_W - 8, CELL_H - 8))
        img.paste(t, (x + (CELL_W - t.width) // 2, y + (CELL_H - t.height) // 2))
        d.text((x + 4, y + CELL_H + 8), "0  today", font=F(17, True), fill=TXT)
        d.text((x + 4, y + CELL_H + 32), C["today_caption"], font=F(15), fill=SUB)
        continue
    for m in range(1, int((gy - y - 4) / MPX) + 1):
        d.line([x + 2, gy - m * MPX, x + CELL_W - 2, gy - m * MPX], fill=(200, 196, 188))
    d.line([x, gy, x + CELL_W, gy], fill=(120, 116, 110), width=2)
    master(d, x + 6, gy)
    s = cells[idx - 1]
    room = CELL_W - MW - 6
    if s.width > room:
        s = s.crop(((s.width - room) // 2, 0, (s.width - room) // 2 + room, s.height))
    sx = x + MW + (room - s.width) // 2
    img.paste((0, 0, 0), (sx, gy - s.height), s.point(lambda v: 255 - v))
    if idx in PICKS:
        d.rectangle([x - 3, y - 3, x + CELL_W + 3, y + CELL_H + 3], outline=AMBER, width=5)
        d.text((x + CELL_W - 30, y + 6), PICKS[idx], font=F(24, True), fill=(180, 90, 20))
    d.text((x + 4, y + CELL_H + 8), "%d  %s" % (idx, C["tags"][str(idx)]), font=F(17, True), fill=AMBER if idx in PICKS else TXT)
    if str(idx) in C["notes"]:
        d.text((x + 4, y + CELL_H + 32), C["notes"][str(idx)], font=F(15), fill=SUB)

y += CELL_H + 80
d.text((40, y), "Round 2: Art's 3 picks in colour, %s (Codex base + Art pass: 16-colour palette, 1 texel = 3 px, chunky lines)" % C.get("views", "front + 3/4"), font=F(24, True), fill=TXT)
y += 44
for i, (lab_, num, title, line, watch, pic) in enumerate(C["designs"]):
    x = 40 + i * (DES_W + 40)
    p = Image.open(os.path.join(ROOT, pic)).convert("RGB").resize((DES_W, DES_H), Image.NEAREST)
    img.paste(p, (x, y))
    d.rectangle([x, y, x + DES_W, y + DES_H], outline=(70, 70, 74), width=2)
    d.text((x, y + DES_H + 10), "%s  %s (silhouette %d)" % (lab_, title, num), font=F(22, True), fill=AMBER)
    words, rows, cur = ("Stronger: " + line).split(), [], ""
    for wd in words:
        if d.textlength(cur + " " + wd, font=F(17)) > DES_W and cur:
            rows.append(cur); cur = wd
        else:
            cur = (cur + " " + wd).strip()
    rows.append(cur)
    for j, t in enumerate(rows):
        d.text((x, y + DES_H + 42 + j * 24), t, font=F(17), fill=TXT)
    d.text((x, y + DES_H + 46 + len(rows) * 24), "Watch: " + watch, font=F(16), fill=SUB)
    d.text((x, y + DES_H + 70 + len(rows) * 24), os.path.basename(pic), font=F(14), fill=SUB)

d.text((40, H - 46), "Scripts: tools/art2d/draw_raider_codex_explore_v01.py (+ %s), codex_artpass_v02.py. Prompts: reports/Art - source log.md. "
                     "Ideas only; the chosen one goes back to Blender for shapes." % os.path.basename(sys.argv[1]), font=F(16), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size, "K", round(K, 3))
