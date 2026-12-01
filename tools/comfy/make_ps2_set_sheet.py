# Board card: art-ps2-try full set. Director: grime BETWEEN round 2 and round 3, then the full set. Art, 2026-12-02.
# Run after tools/blender/make_ps2_bigtex_r4.py (v17). Round 2 = v15, round 3 = v16.
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib"); B = os.path.join(C, "bigtex"); TX = os.path.join(C, "tex", "v17")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(p, w, h, box=None):
    im = Image.open(p).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.NEAREST)
def cap(d, xy, t, s=15, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "PS2 textures, the full set: grime between round 2 and round 3", font=F(26), fill=ORANGE)
W, H = 524, 296
for c, (v, t) in enumerate((("v15", "Round 2"), ("v17", "Full set (between)"), ("v16", "Round 3"))):
    x = 8 + c * (W + 6)
    img.paste(ld(os.path.join(B, "BT_close_R2_%s.png" % v), W, H), (x, 50)); cap(d, (x + 10, 58), t, 16, ORANGE if v == "v17" else TXT)
y = 356
img.paste(ld(os.path.join(B, "BT_door_R2_v17.png"), 524, 200, (0, 80, 500, 271)), (8, y)); cap(d, (18, y + 8), "Door close-up, full set", 14, ORANGE)
img.paste(ld(os.path.join(B, "BT_iso_R2_v17.png"), 524, 296, None).crop((0, 48, 524, 248)), (8, y + 206)); cap(d, (18, y + 214), "Game camera, full set", 14, ORANGE)
x0 = 548; d.text((x0, y), "The sheets (128 px = 1 m, 16 colours)", font=F(17), fill=TXT)
sx = x0
for k, lab in (("step1", "Step 1 intake"), ("step2", "Step 2 compr."), ("step3", "Step 3 power"), ("step4", "Step 4 exhaust"), ("steel", "Exhaust stack")):
    img.paste(ld(os.path.join(TX, "SHEET_%s.png" % k), 150, 150), (sx, y + 28)); d.text((sx, y + 182), lab, font=F(13, False), fill=GREY); sx += 158
sx = x0
for k, lab in (("tower", "Tower S (1 dot)"), ("tower_E", "Tower E (3)"), ("tower_N", "Tower N (4)"), ("tower_W", "Tower W (2)")):
    img.paste(ld(os.path.join(TX, "SHEET_%s.png" % k), 110, 220), (sx, y + 206)); d.text((sx, y + 430), lab, font=F(13, False), fill=GREY); sx += 118
nx = x0 + 4 * 118 + 12
for j, t in enumerate(("Amount: halfway between the two rounds,", "same water-flow method (stains start at", "ledges, clamps, vents, drains).", "",
                       "Rust: halfway too, so it still reads", "as rust, not paint.", "",
                       "Tower: all four sides, each with its", "order mark (S1, E3, N4, W2) and its", "own crack and stain pattern.", "",
                       "One knob set (GAIN, DENS, LEN) still", "sets the amount per region later.")):
    d.text((nx, y + 206 + j * 19), t, font=F(14, False), fill=TXT if t else TXT)
d.text((16, 972), "Same SE corner and door test wall as rounds 2 and 3 (engine v1 at 1.5x), PS2 size 500 x 282. Files: tools/blender/make_ps2_bigtex_r4.py, tex/v17, bigtex/*_v17.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - PS2 texture full set.png"); img.save(p); print("WROTE", p)
