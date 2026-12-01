# Lever box board sheet, glyphs v04 (Art, 2026-12-02; the v02 model with the GM-checked glyphs v04; the v02 sheet is superseded): the face at F-eye distance, the throw side, the glyph atlas at hotbar sizes.
# For the director's card (the glyph look is a visual call). Refuses to overwrite.
import os, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Props", "LeverBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Lever box glyphs v04 and red zone.png")
if os.path.exists(OUT): print("EXISTS, not overwriting:", OUT); sys.exit(0)
def font(sz, bold=False):
    for f in (("segoeuib.ttf" if bold else "segoeui.ttf"), "arial.ttf"):
        try: return ImageFont.truetype(f, sz)
        except OSError: pass
    return ImageFont.load_default()
W, H = 2400, 1500
bg, ink, dim, acc = (28, 30, 36), (236, 228, 210), (160, 160, 168), (240, 170, 70)
s = Image.new("RGB", (W, H), bg); d = ImageDraw.Draw(s)
d.text((40, 24), "Lever box: the Ancients' marks on brass + the moving red zone", fill=acc, font=font(44, True))
d.text((40, 82), "Same box as the locked v01. Only the paint changes. Every mark is from the GM's Lexicon (timing marks, no pictures); the UI style check passed.",
       fill=dim, font=font(26))
def put(path, box, label):
    im = Image.open(path).convert("RGB"); x0, y0, x1, y1 = box
    k = min((x1 - x0) / im.width, (y1 - y0 - 40) / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
    s.paste(im, (x0, y0)); d.text((x0, y0 + im.height + 6), label, fill=ink, font=font(26)); return im.size
put(os.path.join(RD, "LB_close_v02_g04.png"), (40, 140, 1300, 980), "A  The face at F-eye distance: Thirst Glass, revs, ratio, Offering Tally. Drums show 0.")
put(os.path.join(RD, "LB_lever_v02_g04.png"), (1340, 140, 2360, 980), "B  The Throw: the four-stroke mark (clockwise, power filled) on the box front.")
gp = Image.open(os.path.join(RD, "LB_glyphs_preview_v04.png")).convert("RGB")
gp = gp.crop((0, 0, gp.width, gp.height)); k = 430 / gp.height; gp = gp.resize((int(gp.width * k), 430), Image.LANCZOS)
s.paste(gp, (40, 1020)); d.text((40, 1456), "C  The marks: hotbar line style, stamped into brass. At 64 / 44 / 32 px on the right.", fill=ink, font=font(26))
# the red zone diagram: one full arc, the engine sets where red starts
x0, y0 = 1020, 1030
d.text((x0, y0), "D  The red zone moves with the engine", fill=acc, font=font(30, True))
cx, cy, r0, r1 = x0 + 230, y0 + 330, 150, 190
for (st, lab, yy) in ((0.78, "red from 78% of the dial", 0), (0.62, "red from 62% of the dial", 1)):
    ox = cx + yy * 560
    d.arc((ox - r1, cy - r1, ox + r1, cy + r1), 180, 360, fill=(70, 74, 82), width=r1 - r0)
    d.arc((ox - r1, cy - r1, ox + r1, cy + r1), 180 + int(180 * st), 360, fill=(208, 64, 48), width=r1 - r0)
    d.text((ox - 150, cy + 16), lab, fill=ink, font=font(24))
d.text((x0, y0 + 400), "The whole arc is on the model; a small shader shows only the red part.", fill=dim, font=font(24))
os.makedirs(os.path.dirname(OUT), exist_ok=True); s.save(OUT); print("WROTE", OUT)
