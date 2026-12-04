"""Knocker design explore v01 (Codex base + Art pass). 2D only (Pillow + scipy), no GPU, no Blender.

Inputs (raw Codex, _codex/, not tracked): codex_knocker_silhouettes_v01.png (8 silhouettes, one sheet),
  reports/art/codex/codex_knocker_design{3,5,4}_artpass_v01.png (Codex colour designs after tools/art2d/codex_artpass_v01.py).
Today's look: _codex/in_b.png (copy of the Knocker v04 hero render, final look v03).
Silhouettes: every non-white pixel goes pure black (the far-away night read); Codex drew them ~5x the human, so all
eight are scaled by ONE common factor that puts the upright ones (2 and 5) at 5 m beside our 1.8 m Master. 1 m grid.
Output: reports/board/img/Art - Knocker codex design explore v01.png (exits if it exists).
"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy import ndimage

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Knocker codex design explore v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
CX = os.path.join(ROOT, "_codex")
ART = os.path.join(ROOT, "reports", "art", "codex")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)

# ---------- silhouettes from the Codex sheet ----------
sheet = np.array(Image.open(os.path.join(CX, "codex_knocker_silhouettes_v01.png")).convert("L"))
ROWS = [(0, 407), (512, 922)]  # strips above each grey ground line (y 409 / 925)
sil = {}
for r, (y0, y1) in enumerate(ROWS):
    m = sheet[y0:y1] < 170
    lab, n = ndimage.label(m, structure=np.ones((3, 3)))
    objs = ndimage.find_objects(lab)
    big = []
    for i, s in enumerate(objs):
        a = int((lab[s] == i + 1).sum())
        if a > 20000:
            big.append((s[1].start, i + 1, s))
    big.sort()
    for k, (_, li, s) in enumerate(big):
        num = r * 4 + k + 1
        ys, xs = s
        # the creature plus any small bits inside its box that are not a human figure (area > 30)
        box = lab[ys, xs]
        keep = box == li
        for j in np.unique(box):
            if j and j != li:
                js = objs[j - 1]
                h = js[0].stop - js[0].start
                a = int((lab[js] == j).sum())
                if a > 30 and not (45 < h < 80 and a < 1300):
                    keep |= box == j
        sil[num] = Image.fromarray(np.where(keep, 0, 255).astype(np.uint8))
assert sorted(sil) == list(range(1, 9)), sorted(sil)

MPX = 30  # 1 m = 30 px, Master 1.8 m = 54 px
K = 5.0 * MPX / np.mean([sil[2].height, sil[5].height])  # one common factor: upright 2 and 5 -> 5 m

TAGS = {0: "today: v03 block", 1: "gorilla hunch", 2: "upright, top-heavy", 3: "one giant hammer arm",
        4: "boiler-ram head", 5: "piston legs", 6: "four legs, tank", 7: "stolen engine on back", 8: "spikes + chimney"}
PICKS = {3: "A", 5: "B", 4: "C"}
NOTES = {1: "hunch = the Siphon's outline", 6: "4 legs = the Glowplug's", 7: "engine hump = the Seizer's",
         2: "close to today's block", 8: "noisy at night"}


def master(d, x, gy, col=(0, 0, 0)):
    """Our Master, 1.8 m, blocky side-on with a rifle (54 px)."""
    d.rectangle([x + 6, gy - 54, x + 16, gy - 46], fill=col)        # head
    d.rectangle([x + 3, gy - 45, x + 19, gy - 24], fill=col)        # body + pack
    d.rectangle([x + 5, gy - 24, x + 10, gy], fill=col)             # legs
    d.rectangle([x + 12, gy - 24, x + 17, gy], fill=col)
    d.rectangle([x + 17, gy - 38, x + 34, gy - 35], fill=col)       # rifle


def today_block():
    """Today's v03 build in front view, from the model sizes: 3 m wide, 5 m tall, side ram box, plain arm."""
    W, H = int(4.6 * MPX), int(5.2 * MPX)
    im = Image.new("L", (W, H), 255)
    d = ImageDraw.Draw(im)
    g = H
    ox = int(0.8 * MPX)
    d.rectangle([ox, g - 5.0 * MPX, ox + 3.0 * MPX, g - 1.7 * MPX], fill=0)                      # body + plate
    d.rectangle([ox + 0.4 * MPX, g - 1.7 * MPX, ox + 1.2 * MPX, g], fill=0)                      # legs
    d.rectangle([ox + 1.8 * MPX, g - 1.7 * MPX, ox + 2.6 * MPX, g], fill=0)
    d.rectangle([ox + 3.0 * MPX, g - 4.3 * MPX, ox + 3.5 * MPX, g - 2.3 * MPX], fill=0)          # arm
    d.rectangle([0, g - 3.9 * MPX, ox, g - 3.1 * MPX], fill=0)                                    # ram box
    for sx in (0.5, 1.5, 2.5):                                                                    # spikes
        d.polygon([(ox + sx * MPX - 4, g - 5.0 * MPX), (ox + sx * MPX + 4, g - 5.0 * MPX), (ox + sx * MPX, g - 5.35 * MPX)], fill=0)
    return im


# ---------- page ----------
W = 2300
CELL_W, CELL_H = 236, 230
DES_W = (W - 80 - 2 * 40) // 3
DES_H = int(DES_W * 1024 / 1536)
H = 120 + 250 + 70 + CELL_H + 110 + 60 + DES_H + 170 + 50
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 20), "Knocker design explore v01: less plain, same job (Codex base + Art pass)", font=F(36, True), fill=AMBER)
d.text((40, 68), "The director: today's Knocker is 'too blocky, too plain, too simple'. Round 1: 8 Codex silhouettes. Round 2: Art's 3 picks in colour, "
                 "graded to our palette + PS2 pass. No GPU, no Blender. Ideas only, not game assets.", font=F(18), fill=SUB)

# must-keep box + today's render
y = 110
d.rectangle([40, y, W - 40, y + 240], outline=(90, 90, 96), width=2)
d.text((60, y + 12), "Must keep (locked or decided)", font=F(24, True), fill=AMBER)
KEEP_L = ["Raider family: scrap + rust + spikes + asymmetry; never Ancient stone/brass, never the Master's bolted steel",
          "Dark rust body #6A2E28 family (Knocker #7A3A2E); one light only: the slit, danger red #FF3B2E (the Knocker's alone)",
          "Hidden breath: a felt, pitched-down breath inside its metal sounds, never an animal roar (Sound)",
          "Size B: ~5 m tall, ~3 m wide, taller than the 4 m wall; the Master is 1.8 m",
          "Armoured front plate guards the front 90 degrees (x0.25 damage); the sides and the back are weak and bare"]
KEEP_R = ["One-sided piston ram / hammer arm: reads 'go round to the other side' (Systems)",
          "Knocks walls and buildings down (5 per hit); 0.45 s wind-up, the slit flares #FF8A70",
          "Charges the Master when hit: 3 s at 6 m/s; Sound's 3-knock charge tell",
          "A loot sack on its back, like the Siphon",
          "Its top line must differ from Siphon (hunch), Glowplug (low wedge), Seizer (cylinder hump)"]
for i, t in enumerate(KEEP_L):
    d.text((60, y + 50 + i * 36), "- " + t, font=F(17), fill=TXT)
for i, t in enumerate(KEEP_R):
    d.text((1180, y + 50 + i * 36), "- " + t, font=F(17), fill=TXT)

# silhouettes row
y = 110 + 250 + 20
d.text((40, y), "Round 1: 8 silhouettes (Codex), pure black at the same scale. Master 1.8 m, 1 m grid. Amber frame = Art's pick", font=F(24, True), fill=TXT)
d.text((40, y + 32), "Codex drew them about 1.5x too big (near Seizer size); all eight are scaled by one factor so 2 and 5 stand 5 m tall. "
                     "Hunched ones come out lower: same body, different pose.", font=F(17), fill=SUB)
y += 70
for idx in range(9):
    x = 40 + idx * (CELL_W + 6)
    d.rectangle([x, y, x + CELL_W, y + CELL_H], fill=(220, 216, 208))
    gy = y + CELL_H - 24
    for m in range(1, 7):
        d.line([x + 2, gy - m * MPX, x + CELL_W - 2, gy - m * MPX], fill=(200, 196, 188))
    d.line([x, gy, x + CELL_W, gy], fill=(120, 116, 110), width=2)
    master(d, x + 8, gy)
    if idx == 0:
        s = today_block()
    else:
        s0 = sil[idx]
        s = s0.resize((max(1, int(s0.width * K)), max(1, int(s0.height * K))), Image.LANCZOS).point(lambda v: 0 if v < 128 else 255)
    sx = x + 48 + max(0, (CELL_W - 52 - s.width) // 2)
    if s.width > CELL_W - 52:
        s = s.crop((0, 0, CELL_W - 52, s.height))
    img.paste((0, 0, 0), (sx, gy - s.height), s.point(lambda v: 255 - v))
    if idx in PICKS:
        d.rectangle([x - 3, y - 3, x + CELL_W + 3, y + CELL_H + 3], outline=AMBER, width=5)
        d.text((x + CELL_W - 30, y + 6), PICKS[idx], font=F(24, True), fill=(180, 90, 20))
    d.text((x + 4, y + CELL_H + 8), ("%d  " % idx) + TAGS[idx], font=F(17, True), fill=AMBER if idx in PICKS else TXT)
    if idx in NOTES:
        d.text((x + 4, y + CELL_H + 32), NOTES[idx], font=F(15), fill=SUB)
    if idx == 0:
        d.text((x + 4, y + CELL_H + 32), "drawn from the model sizes", font=F(15), fill=SUB)

# designs row
y += CELL_H + 80
d.text((40, y), "Round 2: Art's 3 picks in colour, front + 3/4 (Codex base + Art pass: 16-colour palette, 1 texel = 3 px, chunky lines)", font=F(24, True), fill=TXT)
y += 44
DES = [("A", 3, "One giant hammer arm", "The arm is half its mass, so the one-sided ram reads from anywhere: the bare side is the side to flank."),
       ("B", 5, "Tall on piston legs", "The body hangs high between pumping pistons: a stride you can time, a belly and back that show."),
       ("C", 4, "Boiler-ram head", "It leads with a riveted boiler head, built to charge and knock; the slit sits low on the head, always in camera.")]
NOTE2 = {3: "Watch: the claw arm is new (keep or drop); slit sits mid-height.",
         5: "Watch: slit ~4 m up, like v03 (camera may cut it); legs are thin targets.",
         4: "Watch: it is lower (~4 m); the head ram + the side ram are two rams."}
for i, (lab_, num, title, line) in enumerate(DES):
    x = 40 + i * (DES_W + 40)
    p = os.path.join(ART, "codex_knocker_design%d_artpass_v01.png" % num)
    pic = Image.open(p).convert("RGB").resize((DES_W, DES_H), Image.NEAREST)
    img.paste(pic, (x, y))
    d.rectangle([x, y, x + DES_W, y + DES_H], outline=(70, 70, 74), width=2)
    d.text((x, y + DES_H + 10), "%s  %s (silhouette %d)" % (lab_, title, num), font=F(22, True), fill=AMBER)
    words, rows, cur = ("Less plain: " + line).split(), [], ""
    for wd in words:
        if d.textlength(cur + " " + wd, font=F(17)) > DES_W and cur:
            rows.append(cur); cur = wd
        else:
            cur = (cur + " " + wd).strip()
    rows.append(cur)
    for j, t in enumerate(rows):
        d.text((x, y + DES_H + 42 + j * 24), t, font=F(17), fill=TXT)
    d.text((x, y + DES_H + 42 + len(rows) * 24 + 4), NOTE2[num], font=F(16), fill=SUB)
    d.text((x, y + DES_H + 42 + len(rows) * 24 + 28), "codex_knocker_design%d_v01 + Art pass" % num, font=F(14), fill=SUB)

d.text((40, H - 46), "Scripts: tools/art2d/draw_knocker_codex_explore_v01.py, codex_artpass_v01.py. Prompts: reports/Art - source log.md. "
                     "Codex base + Art pass: ideas only; the chosen one goes back to Blender for shapes.", font=F(16), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size, "K", round(K, 3))
