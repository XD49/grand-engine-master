"""Prep the Tripo Test A input: the Knocker A alone, cut from the left (3/4 action pose) panel of
reports/art/codex/codex_knocker_a_pose_artpass_v02.png. Pillow + numpy only, no GPU, nothing sent anywhere.
- background: the concept's flat navy (27,34,54) is flood-filled from the panel edges and made transparent / white
- the ground line (rows 916-923) and the Master figure (bottom-left box) are removed
- cropped to the creature with a margin, centred on a square canvas, upscaled with nearest-neighbour (keeps the pixel look)
Run: python reports/art/tripo/prep_knocker_a_tripo_input_v01.py
Writes input/knocker_a_concept_threeq_v01_{rgba,white}.png (refuses to overwrite).
"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "..", "codex", "codex_knocker_a_pose_artpass_v02.png")
OD = os.path.join(HERE, "input"); os.makedirs(OD, exist_ok=True)
OUT = {k: os.path.join(OD, "knocker_a_concept_threeq_v01_%s.png" % k) for k in ("rgba", "white")}
for p in OUT.values():
    if os.path.exists(p): sys.exit("exists: " + p)
SIZE = 1536          # final square size (pixels)
MARGIN = 0.08        # free space around the creature, as a share of the square

im = Image.open(SRC).convert("RGB").crop((0, 0, 960, 1024))
a = np.asarray(im).astype(int)
BG = np.array([27, 34, 54])
a[916:924, :] = BG                                   # ground line
a[680:930, 0:205] = BG                               # the Master (stands left of the creature's feet)
isbg = (np.abs(a - BG).sum(2) <= 6)
# flood-fill from the border through background-coloured pixels only (inner gaps, e.g. between arm and body, also open to the border)
seed = Image.fromarray((isbg * 255).astype(np.uint8))
mark = seed.copy()
w, h = mark.size
for x, y in [(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)]:
    if mark.getpixel((x, y)) == 255: ImageDraw.floodfill(mark, (x, y), 128)
outside = np.asarray(mark) == 128
# enclosed background-coloured areas: big ones are real see-through gaps (chain loops, arm gaps); small specks are
# the art's own dark shadow tone, so they stay solid and get the dark outline colour
from scipy import ndimage
lab, n = ndimage.label(isbg & ~outside)
sizes = ndimage.sum(np.ones_like(lab), lab, range(1, n + 1))
HOLE_MIN = 300
hole = np.isin(lab, 1 + np.where(sizes >= HOLE_MIN)[0])
speck = (lab > 0) & ~hole
a[speck] = [42, 26, 28]
alpha = np.where(outside | hole, 0, 255).astype(np.uint8)
ys, xs = np.where(alpha > 0)
y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
print("creature box", (x0, y0, x1, y1), "holes px", int(hole.sum()))
rgba = np.dstack([a.astype(np.uint8), alpha])[y0:y1, x0:x1]
side = int(max(y1 - y0, x1 - x0) / (1 - 2 * MARGIN))
canvas = np.zeros((side, side, 4), np.uint8)
oy, ox = (side - (y1 - y0)) // 2, (side - (x1 - x0)) // 2
canvas[oy:oy + y1 - y0, ox:ox + x1 - x0] = rgba
out = Image.fromarray(canvas, "RGBA").resize((SIZE, SIZE), Image.NEAREST)
out.save(OUT["rgba"])
white = Image.new("RGB", out.size, (255, 255, 255)); white.paste(out, mask=out.split()[3]); white.save(OUT["white"])
print("WROTE", OUT, out.size)
