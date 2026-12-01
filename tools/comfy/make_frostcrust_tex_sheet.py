# Board card: frost crust round 2, textured (director: "maybe it needs textures"). Art, 2026-12-02.
# Run after tools/blender/make_frostcrust_tex.py (v02).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FCD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def cap(d, xy, t, s=15, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Frost crust, round 2: now textured (PS2 size, 16 colours). Frozen left, thawed right", font=F(26), fill=ORANGE)
W, H = 512, 288
LOOKS = (("A", "A. Ice sheet", ("Clear blue ice over the vein, white cracks", "and bubbles; the copper glows through.", "Thaw: the ice is gone, wet ground.")),
         ("B", "B. Hoarfrost", ("Frost ferns and rime spikes over the vein,", "gaps where the copper peeks out.", "Stays within 1 m of the slot (LD).")),
         ("C", "C. Cold Smoke cap", ("The ore drained to grey under a low haze,", "frost speckle; colour comes back on thaw.", "")))
for i, (k, t, lines) in enumerate(LOOKS):
    y = 50 + i * (H + 6)
    for j, st in enumerate(("frozen", "thawed")):
        im = Image.open(os.path.join(FCD, "renders", "crust_%s_%s_tex_v02.png" % (k, st))).convert("RGB").resize((W, H), Image.NEAREST)
        img.paste(im, (8 + j * (W + 6), y)); cap(d, (18 + j * (W + 6), y + 8), st.capitalize(), 14, ORANGE)
    x = 8 + 2 * (W + 6) + 16
    d.text((x, y + 6), t, font=F(20), fill=TXT)
    for j, s in enumerate(lines): d.text((x, y + 40 + j * 22), s, font=F(15, False), fill=TXT)
    if k == "A":
        sw = Image.open(os.path.join(FCD, "tex", "ice_v02.png")).convert("RGB").resize((96, 96), Image.NEAREST); img.paste(sw, (x, y + 120))
        sw = Image.open(os.path.join(FCD, "tex", "ore_v02.png")).convert("RGB").resize((96, 96), Image.NEAREST); img.paste(sw, (x + 104, y + 120))
        d.text((x, y + 222), "ice            copper ore bed", font=F(13, False), fill=GREY)
    if k == "B":
        sw = Image.open(os.path.join(FCD, "tex", "rime_v02.png")).convert("RGB").resize((96, 96), Image.NEAREST); img.paste(sw, (x, y + 120))
        sw = Image.open(os.path.join(FCD, "tex", "wet_v02.png")).convert("RGB").resize((96, 96), Image.NEAREST); img.paste(sw, (x + 104, y + 120))
        d.text((x, y + 222), "frost ferns    wet ground (thaw)", font=F(13, False), fill=GREY)
d.text((16, 940), "Textures from the photo sets (rock, snow) reduced to 16 colours at 128 px per metre, Closest filter, rendered at 640 x 360 (shown at 0.8x).", font=F(14, False), fill=TXT)
d.text((16, 966), "One ring-0 pair (two 2 x 2 m copper veins); the Driver is 1.8 m. Files: tools/blender/make_frostcrust_tex.py, ArtSource/Environment/FrostCrust/.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Frost crust round 2 textured.png"); img.save(p); print("WROTE", p)
