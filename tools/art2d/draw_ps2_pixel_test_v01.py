"""PS2 pixel test v01: what the director's 'pixelate PS2 style' does to an existing picture.

2D only (Pillow), no GPU. Takes the Glowplug v06 Eevee hero render and its paint-over,
and shows: as rendered | 480 lines | 480 lines + 32-colour screen cut | paint-over (the wrong finish).
PS2 pass = shrink to 480 lines (box filter), point-scale back up. Panel 3 adds a 32-colour screen cut to show why not.
Output: reports/board/img/Art - PS2 pixel test v01.png (exits if it exists).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - PS2 pixel test v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
SRC = os.path.join(ROOT, "ArtSource", "Creatures", "Glowplug", "final_v06")
hero = Image.open(os.path.join(SRC, "FL_glowplug_hero_v06.png")).convert("RGB")
paint = Image.open(os.path.join(SRC, "paint", "FL_glowplug_paint_v01_s23.png")).convert("RGB")

PW, PH = 960, 549  # 1344x768 scaled to panel


def ps2(im, lines, colours=None):
    w = round(im.width * lines / im.height)
    small = im.resize((w, lines), Image.BOX)
    if colours:
        small = small.quantize(colours, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.NONE).convert("RGB")
    return small


def fit(im):
    # point scale for pixel images, so pixels stay hard
    return im.resize((PW, PH), Image.NEAREST)


F = "C:/Windows/Fonts/"
TT, TH, TB = (ImageFont.truetype(F + "arialbd.ttf", 38), ImageFont.truetype(F + "arialbd.ttf", 24),
              ImageFont.truetype(F + "arial.ttf", 18))
W, H = 2 * PW + 120, 2 * PH + 360
img = Image.new("RGB", (W, H), (34, 34, 36))
d = ImageDraw.Draw(img)
d.text((40, 22), "PS2 pixel test v01: the director's 'pixelate PS2 style' on an existing render", font=TT, fill=(242, 166, 70))
d.text((40, 72), "Glowplug v06 Eevee hero (option B, 3 m). 2D pass only, no GPU. Judge the hard pixels and the read of the shape, not the model.",
       font=TB, fill=(150, 150, 150))

panels = [
    (hero.resize((PW, PH), Image.LANCZOS), "1  As rendered (Eevee, smooth)", "Today's board pictures. Too clean for the new note."),
    (fit(ps2(hero, 480)), "2  480 lines, point scaled (Art recommends)", "Low resolution only; colours come from the 16-colour textures. Shape and yellow stripe read."),
    (fit(ps2(hero, 480, 32)), "3  480 lines + 32-colour screen cut (don't)", "Cutting colours on the whole screen bands the glow and turns the yellow stripe brown."),
    (paint.resize((PW, PH), Image.LANCZOS), "4  AI paint-over (the wrong finish)", "Soft, photo-like. Keep as idea/reference only, never the target look."),
]
for i, (pic, title, note) in enumerate(panels):
    x = 40 + (i % 2) * (PW + 40)
    y = 120 + (i // 2) * (PH + 100)
    img.paste(pic, (x, y))
    d.rectangle([x, y, x + PW, y + PH], outline=(70, 70, 74), width=2)
    d.text((x, y + PH + 10), title, font=TH, fill=(236, 236, 236))
    d.text((x, y + PH + 42), note, font=TB, fill=(150, 150, 150))
# zoom inset on panel 2: the Glowplug nose at 480 lines, x3 point scaled, so the hard pixels show
sm = ps2(hero, 480)
cw, ch = sm.width, sm.height
crop = sm.crop((int(cw * 0.47), int(ch * 0.50), int(cw * 0.62), int(ch * 0.68))).resize(
    (int(cw * 0.15) * 3, int(ch * 0.18) * 3), Image.NEAREST)
ix, iy = 40 + PW + 40 + 8, 120 + PH - crop.height - 8
img.paste(crop, (ix, iy))
d.rectangle([ix, iy, ix + crop.width, iy + crop.height], outline=(242, 166, 70), width=2)
d.text((ix + 6, iy + 4), "x3 zoom", font=TB, fill=(242, 166, 70))
d.text((40, H - 40), "Script: tools/art2d/draw_ps2_pixel_test_v01.py. Internal game resolution is Tech's call; 480 lines is Art's proposal.",
       font=TB, fill=(150, 150, 150))
img.save(OUT)
print("wrote", OUT, img.size)
