# Board card for art-ps2-try round 3: "make more grime (follow the same method)". Art, 2026-12-02.
# Run after tools/blender/make_ps2_bigtex_r3.py (v16). Round 2 = v15.
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(p, w, h, box=None):
    im = Image.open(p).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.NEAREST)
def cap(d, xy, t, s=17, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
B = os.path.join(C, "bigtex")

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "PS2 texture test, round 3: more grime, same method (every stain still starts at an element)", font=F(26), fill=ORANGE)
W, H = 788, 300
for r, (n, box) in enumerate((("close", None), ("door", (0, 80, 500, 270)))):
    for c, (v, t) in enumerate((("v15", "Round 2"), ("v16", "Round 3: more grime"))):
        x, y = 8 + c * (W + 8), 50 + r * (H + 8)
        img.paste(ld(os.path.join(B, "BT_%s_R2_%s.png" % (n, v)), W, H, box), (x, y)); cap(d, (x + 10, y + 8), t, 17, ORANGE if c else TXT)
y = 666
d.text((16, y), "Sheets, round 2 vs round 3 (tower, step 3, step 1)", font=F(18), fill=TXT)
x = 8
for v in ("v15", "v16"):
    T = os.path.join(C, "tex", v)
    img.paste(ld(os.path.join(T, "SHEET_tower.png"), 140, 280), (x, y + 28)); img.paste(ld(os.path.join(T, "SHEET_step3.png"), 136, 136), (x + 146, y + 28))
    img.paste(ld(os.path.join(T, "SHEET_step1.png"), 136, 136), (x + 146, y + 172))
    d.text((x, y + 312), "Round 2" if v == "v15" else "Round 3", font=F(15), fill=GREY if v == "v15" else ORANGE); x += 300
x0 = 620
d.text((x0, y), "What is more", font=F(18), fill=ORANGE)
for j, t in enumerate(("1. Stronger stains: rain, rust, soot and damp all about 1.5x darker.",
                       "2. More streaks per ledge, and they run about a third longer.",
                       "3. New source, same rule: every course lip (bed joint) sheds a little water,",
                       "    so the walls stain course by course, not as one wash.",
                       "4. Damp climbs higher at each plinth and at the tower foot.",
                       "5. Rust is darker brown, so the heavier rust reads as rust, not orange paint.",
                       "",
                       "Not changed: streaks still stop on the next ledge and collect there; nothing",
                       "is splatted. One knob set (GAIN, DENS, LEN) controls the amount, so it can be",
                       "set per region later (wetter in the Wilds, drier near the engine's heat).")):
    d.text((x0, y + 32 + j * 26), t, font=F(16, False), fill=TXT if j < 6 else GREY)
p = os.path.join(IMG, "Art - PS2 texture test round 3.png"); img.save(p); print("WROTE", p)
