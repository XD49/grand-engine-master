# Board card: frost crust on sealed-side ore, looks A / B / C, frozen vs thawed. Art, 2026-12-02.
# Run after tools/blender/make_frostcrust_s0.py (v01).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, n)).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=15, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Frost crust on the sealed sides' ore: three looks, frozen (left) and thawed (right)", font=F(26), fill=ORANGE)
W, H = 1000, 232
LOOKS = (("A", "A. Ice sheet", "Clear blue ice slab over the vein, cracked; the ore shows dimly through. Reads as 'sealed in'."),
         ("B", "B. Hoarfrost  (my pick)", "White rime spikes grow on the ore and creep onto the ground; the ore colour still peeks out."),
         ("C", "C. Cold Smoke cap", "A low pale haze sits on the vein and drains the ore to grey; colour comes back on thaw."))
for i, (k, t, s) in enumerate(LOOKS):
    y = 50 + i * (H + 8)
    img.paste(ld("crust_%s_iso_v01.png" % k, W, H, (0, 230, 1600, 230 + int(1600 * H / W))), (8, y))
    cap(d, (18, y + 8), "Frozen", 15, ORANGE); cap(d, (8 + W // 2 + 30, y + 8), "Thawed", 15, ORANGE)
    d.text((W + 24, y + 6), t, font=F(19), fill=ORANGE if k == "B" else TXT)
    words, line, ly = s.split(), "", y + 36
    for wd in words:
        if d.textlength(line + " " + wd, font=F(15, False)) > 560: d.text((W + 24, ly), line, font=F(15, False), fill=TXT); line, ly = wd, ly + 21
        else: line = (line + " " + wd).strip()
    d.text((W + 24, ly), line, font=F(15, False), fill=TXT)
gy = 50 + 3 * (H + 8)
img.paste(ld("crust_all_game_v01.png", 336, 196, (342, 172, 1288, 724)), (1600 - 8 - 336, gy))
cap(d, (1600 - 336, gy + 6), "Game zoom: A top, B mid, C bottom", 13)
y = 50 + 3 * (H + 8) + 8
for j, t in enumerate(("One ore slot = a ring-0 pair, two 2 x 2 m flush veins (copper shown).",
                       "Thawed (all looks) = wet dark ground, meltwater puddles, the ore at full colour.",
                       "",
                       "Why B: at game zoom it reads as 'frozen' and 'which ore' at once, it is plain geometry (cheap on PS2-class hardware),",
                       "and on thaw the spikes can shrink away in a few seconds, a clear 'the side is open' moment.")):
    d.text((16, y + j * 22), t, font=F(15, False), fill=TXT)
d.text((16, 972), "Stage 0 (Eevee, grey boxes). Files: tools/blender/make_frostcrust_s0.py, ArtSource/Environment/FrostCrust/.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Frost crust looks v0.png"); img.save(p); print("WROTE", p)
