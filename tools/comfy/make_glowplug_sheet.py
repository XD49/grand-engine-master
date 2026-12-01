# Board sheet for the GM's hunter brief (reports/Mechanist - Hunter name v0.md): Glowplug v0 grey box. Art, 2026-12-01.
# Run: python tools/comfy/make_glowplug_sheet.py   (after tools/blender/make_glowplug.py)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Creatures", "Glowplug", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, "GP_%s_v01.png" % n)).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=18, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Glowplug v0 (grey box): the hunter that pounces", font=F(28), fill=ORANGE)
# side view, cropped to the figures
x, y = 10, 54
img.paste(ld("side", 1040, 340, (180, 170, 1560, 620)), (x, y))
cap(d, (x + 10, y + 8), "Side view, 1 m tiles: Driver 1.8 m, Siphon, Glowplug 1.8 m long, 0.9 m high")
for lx, t in ((60, "Driver"), (420, "Siphon"), (790, "Glowplug")): cap(d, (x + lx, y + 300), t, 16, ORANGE)
# pack iso
x2 = 1060
img.paste(ld("pack_iso", 530, 298), (x2, y))
cap(d, (x2 + 8, y + 8), "Pack of 3 at 7 m, game camera", 16)
d.text((x2 + 4, y + 308), "2 circle, 1 crouches with its head lit (top left)", font=F(16), fill=ORANGE)
# pounce strip
y = 410
d.text((16, y), "Pounce: crouch 0.5 s with the head lit, leap 4 m, then stuck 1.5 s (a sidestep dodges it)", font=F(21), fill=TXT)
for i, (n, t) in enumerate((("pounce_1_crouch", "1  Crouch: tip goes orange-white"), ("pounce_2_leap", "2  Leap: 4 m, still hot"),
                           ("pounce_3_stuck", "3  Stuck: nose in the dirt, tip dark"))):
    xx = 10 + i * 530
    img.paste(ld(n, 520, 416), (xx, y + 40)); cap(d, (xx + 10, y + 50), t, 17, ORANGE if i == 0 else TXT)
y = 880
for j, t in enumerate(("Read: a flat, long dart (Siphon is a tall hunch). Rust red, no sack, no lantern. The only bright light is the plug tip.",
                       "Head: hex body + threads + tip, like a real glow plug. Legs: coiled pistons (it springs). Tail: a cut cable with copper ends.",
                       "Grey box only: shapes and sizes, not final art. Workbench render, no glow effect yet (the tip uses a bright colour).")):
    d.text((16, y + j * 34), t, font=F(18, False), fill=TXT if j < 2 else GREY)
p = os.path.join(IMG, "Art - Glowplug v0.png"); img.save(p); print("WROTE", p)
