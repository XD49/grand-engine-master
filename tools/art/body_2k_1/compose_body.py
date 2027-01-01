# BODY-2K-1 BODY-FROM-MH sheet (phone): row 1 front three-quarter, row 2 game camera from behind, row 3 wire.
# args: no_wire_dir wire_dir out.jpg
import sys
from PIL import Image, ImageDraw, ImageFont
nw, wd, out = sys.argv[1:4]
COLS = [("v03", "v03 as it is", "870 tris"), ("a", "(a) MakeHuman, tool-reduced", "2,190 tris"), ("b", "(b) our loops on MakeHuman", "1,715 tris")]
W = 640; f1 = ImageFont.truetype("arialbd.ttf", 34); f2 = ImageFont.truetype("arial.ttf", 28)
rows = [("q34", nw, (30, 40, 670, 960), "front three-quarter, flat shaded"), ("game", nw, (120, 80, 880, 840), "game camera, behind"),
        ("q34", wd, (30, 40, 670, 960), "wire")]
hs = [int((b[3] - b[1]) * W / (b[2] - b[0])) for _, _, b, _ in rows]
S = Image.new("RGB", (3 * W, 110 + sum(hs) + 40 * len(rows)), (40, 42, 46)); d = ImageDraw.Draw(S)
for c, (k, name, t) in enumerate(COLS):
    d.text((c * W + 20, 14), name, font=f1, fill=(235, 235, 235)); d.text((c * W + 20, 56), t, font=f2, fill=(200, 200, 120))
y = 110
for (shot, src, box, lab), h in zip(rows, hs):
    d.text((20, y + 4), lab, font=f2, fill=(170, 170, 170)); y += 40
    for c, (k, _, _) in enumerate(COLS):
        S.paste(Image.open(f"{src}/{k}_{shot}.png").convert("RGB").crop(box).resize((W, h)), (c * W, y))
    y += h
S.save(out, quality=88); print(S.size)
