"""World Book ch 4 lead picture: the L2 court with the heat reach shown as thawed ground, not as a ring. 2D only (Pillow + numpy), no GPU.

GM pages plan ch 2-4, missing picture 6. Frostpunk check: no orange heat circle, no ring; the warm ground is a noisy patch of dark
wet earth with a damp edge that fades into frost, wider on the south (open) side, which thaws first.
Positions come from the LD's map (reports/board/img/Level Designer - map L2.png): the ore squares, the nest, the raid spawn arc
and the engine are copied pixel for pixel from it (scaled 1.5x), so nothing moves. The LD's distance rings are left out;
the ore distances become small tags. No stripes anywhere.
Output: reports/board/img/Art - L2 map heat as ground v01.png (exits if it exists).
"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - L2 map heat as ground v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
SRC = Image.open(os.path.join(ROOT, "reports", "board", "img", "Level Designer - map L2.png")).convert("RGB")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)

X0, Y0, X1, Y1 = 76, 74, 1023, 1022          # LD map frame
K = 1.5                                       # scale
src = np.asarray(SRC.crop((X0, Y0, X1, Y1))).astype(int)
H, W = src.shape[:2]
rng = np.random.default_rng(7)


def near(col, tol=18):
    return (np.abs(src - np.array(col)).sum(axis=2) < tol * 3)


def value_noise(h, w, cell, seed):
    r = np.random.default_rng(seed)
    g = r.random((h // cell + 2, w // cell + 2))
    im = Image.fromarray((g * 255).astype(np.uint8)).resize((w + cell, h + cell), Image.BICUBIC)
    return np.asarray(im)[:h, :w] / 255.0


# --- heat field: distance from the engine square, the threshold larger to the south (open side), plus noise
ys, xs = np.mgrid[0:H, 0:W]
ex0, ey0, ex1, ey1 = 450 - X0, 448 - Y0, 652 - X0, 650 - Y0   # engine square in frame px
dx = np.maximum(np.maximum(ex0 - xs, xs - ex1), 0)
dy = np.maximum(np.maximum(ey0 - ys, ys - ey1), 0)
dist = np.hypot(dx, dy)
south = np.clip((ys - ey1) / 120.0, 0, 1) * np.clip(1 - (np.abs(xs - (ex0 + ex1) / 2) - 90) / 90.0, 0, 1)   # the south field thaws first, soft sides
reach = 38 + 70 * south
n = value_noise(H, W, 40, 1) * 0.65 + value_noise(H, W, 12, 2) * 0.35
edge = dist - reach - (n - 0.5) * 46
warm = np.clip(1 - edge / 10, 0, 1)            # 1 = thawed earth
damp = np.clip(1 - (edge - 10) / 26, 0, 1)     # the damp fringe beyond it

frost = np.array([214, 222, 228]); frost_dk = np.array([190, 200, 210])
damp_col = np.array([118, 108, 96]); earth = np.array([70, 58, 48]); earth_hi = np.array([88, 74, 60])
spk = value_noise(H, W, 3, 3)
ground = frost + (frost_dk - frost) * (spk > 0.62)[..., None]
ground = ground + (damp_col - ground) * damp[..., None]
mud = earth + (earth_hi - earth) * (spk > 0.55)[..., None]
ground = ground + (mud - ground) * warm[..., None]
# smoke haze toward the map edge (the danger band), as darkening, not a ring band
edge_d = np.minimum(np.minimum(xs, W - 1 - xs), np.minimum(ys, H - 1 - ys))
haze = np.clip(1 - edge_d / 150.0, 0, 1) ** 1.6 * (0.55 + 0.45 * value_noise(H, W, 60, 4))
ground = ground + (np.array([92, 80, 72]) - ground) * (haze * 0.75)[..., None]

out = np.clip(ground, 0, 255).astype(np.uint8)
# copy from the LD map: ore squares, nest, raid arc + arrows, the engine
from scipy import ndimage
keep = np.zeros((H, W), bool)
for col in [(91, 127, 166), (58, 58, 58), (200, 116, 58), (214, 178, 60)]:   # ore: solid squares only (drops text and dashes)
    lab, nl = ndimage.label(near(col))
    for i, sl in enumerate(ndimage.find_objects(lab), 1):
        hh, ww = sl[0].stop - sl[0].start, sl[1].stop - sl[1].start
        if (lab[sl] == i).sum() >= 60 and min(hh, ww) >= 7 and max(hh, ww) <= 40:
            keep[sl] |= lab[sl] == i
for col in [(171, 79, 64), (163, 58, 42)]:                                      # nest + raid arc and arrows
    keep |= near(col)
eng = np.zeros((H, W), bool); eng[ey0 - 2:ey1 + 3, ex0 - 2:ex1 + 3] = True
keep |= eng
keep[:70, :] = False                           # drop the LD's top label
keep = np.asarray(Image.fromarray(keep.astype(np.uint8) * 255).filter(ImageFilter.MaxFilter(3))) > 0
keep &= ~(np.abs(src - np.array((216, 202, 187))).sum(axis=2) < 12)   # but never the LD's flat ground
out[keep] = src[keep].astype(np.uint8)
mapimg = Image.fromarray(out).resize((int(W * K), int(H * K)), Image.NEAREST)

# --- sheet
PAD, TOP = 40, 120
SW = mapimg.width + PAD * 2 + 560
SH = TOP + mapimg.height + 90
img = Image.new("RGB", (SW, SH), BG); d = ImageDraw.Draw(img)
d.text((PAD, 20), "Ch 4 lead: the L2 court, heat shown as ground (no rings)", font=F(34, True), fill=AMBER)
d.text((PAD, 66), "Heat is the map: where the ground has thawed, you can build. LD's L2 layout (ore, nest, raid arc, engine copied as is); Art's ground.", font=F(18), fill=SUB)
img.paste(mapimg, (PAD, TOP)); d.rectangle([PAD, TOP, PAD + mapimg.width, TOP + mapimg.height], outline=(70, 70, 74), width=2)
md = ImageDraw.Draw(img)
P = lambda x, y: (PAD + (x - X0) * K, TOP + (y - Y0) * K)    # LD px -> sheet px


def tag(x, y, t):
    px, py = P(x, y); w = md.textlength(t, font=F(17, True))
    md.rectangle([px - 6, py - 4, px + w + 6, py + 22], fill=(34, 34, 36)); md.text((px, py), t, font=F(17, True), fill=TXT)


tag(222, 250, "ore 45-55 m"); tag(262, 440, "ore 30-38 m"); tag(330, 626, "ore 14-20 m")
tag(500, 78, "N  ·  smoke at the edge: nests, the Cold Smoke")
tag(470, 760, "thawed first: the open south side")
tag(890, 880, "nest")
sx0, sy = P(100, 997); md.line([sx0, sy, sx0 + 87 * K, sy], fill=TXT, width=4); md.text((sx0, sy - 28), "20 m", font=F(17, True), fill=TXT)

# legend + notes
lx, ly = PAD + mapimg.width + 40, TOP
md.text((lx, ly), "Read it like this", font=F(24, True), fill=AMBER)
items = [((70, 58, 48), "Thawed earth: warm ground. You can build here."),
         ((118, 108, 96), "Damp edge: the heat is reaching it."),
         ((214, 222, 228), "Frost: too cold to build, for now."),
         ((92, 80, 72), "Smoke at the map edge: the danger band.")]
for i, (c, t) in enumerate(items):
    yy = ly + 50 + i * 44
    md.rectangle([lx, yy, lx + 32, yy + 28], fill=c, outline=(120, 120, 124)); md.text((lx + 46, yy + 3), t, font=F(18), fill=TXT)
ore = [((58, 58, 58), "coal"), ((91, 127, 166), "iron"), ((200, 116, 58), "copper"), ((214, 178, 60), "aurite")]
yy = ly + 50 + 4 * 44 + 10
for i, (c, t) in enumerate(ore):
    xx = lx + i * 120
    md.rectangle([xx, yy, xx + 24, yy + 24], fill=c); md.text((xx + 32, yy + 2), t, font=F(18), fill=TXT)
notes = ["The warm ground grows as the engine wakes;", "it never shrinks. Frost only creeps in as a", "look during a meltdown.",
         "", "No heat circle and no ring: the thaw edge is", "uneven, like real ground, so it never reads", "as an overlay.",
         "", "Ore sits where the LD put it (ring 0 south", "only, ring 1 south half, ring 2 all round);", "the distances are tags here.",
         "", "Start state shown. The exact build edge is", "the Systems heat value, not this drawing."]
for i, t in enumerate(notes):
    md.text((lx, yy + 60 + i * 27), t, font=F(18), fill=TXT if t else TXT)
md.text((PAD, SH - 46), "Script: tools/art2d/draw_l2_heat_ground_v01.py. Layout from LD's 'Level Designer - map L2.png' (pixels copied, scale 1.5). No GPU.", font=F(15), fill=SUB)
img.save(OUT); print("wrote", OUT, img.size)
