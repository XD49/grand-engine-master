# BODY-2K-1 proxy test sheet (phone): v03 | proxy741 as is | proxy741 fitted + route C head | male1591 as is.
# Rows: front three-quarter, game camera behind, wire, face close-up (wire), hand close-up (wire).
# args: no_wire_dir wire_dir close_dir out.jpg
import sys
from PIL import Image, ImageDraw, ImageFont
nw, wd, cd, out = sys.argv[1:5]
COLS = [("v03", "v03 as it is", "870 tris"), ("p741", "proxy741 as is", "1,460 tris, A-pose"),
        ("fit", "proxy741 fitted + our head", "1,598 tris, T-pose"), ("m1591", "male1591 as is", "3,140 tris, A-pose")]
W = 480; f1 = ImageFont.truetype("arialbd.ttf", 28); f2 = ImageFont.truetype("arial.ttf", 24)
rows = [("q34", nw, (60, 60, 640, 960), "front three-quarter, flat shaded (head smooth)"), ("game", nw, (120, 60, 880, 860), "game camera, behind"),
        ("q34", wd, (60, 60, 640, 960), "wire"), ("face", cd, (0, 0, 800, 800), "face + neck"), ("hand", cd, (0, 0, 800, 800), "left hand")]
hs = [int((b[3] - b[1]) * W / (b[2] - b[0])) for _, _, b, _ in rows]
S = Image.new("RGB", (4 * W, 100 + sum(hs) + 36 * len(rows)), (40, 42, 46)); d = ImageDraw.Draw(S)
for c, (k, name, t) in enumerate(COLS):
    d.text((c * W + 14, 14), name, font=f1, fill=(235, 235, 235)); d.text((c * W + 14, 52), t, font=f2, fill=(200, 200, 120))
y = 100
for (shot, src, box, lab), h in zip(rows, hs):
    d.text((14, y + 4), lab, font=f2, fill=(170, 170, 170)); y += 36
    for c, (k, _, _) in enumerate(COLS):
        S.paste(Image.open(f"{src}/{k}_{shot}.png").convert("RGB").crop(box).resize((W, h)), (c * W, y))
    y += h
S.save(out, quality=88); print(S.size)
