# BODY-OWN-1 / UNDER-3 hair PROPOSAL picture: the same head with each hair piece in a row + the tints on one piece.
#   python sheet_hair.py <hair render folder> <out folder>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; I = json.load(open(f"{R}/hair_info.json")); T = I["tris"]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
L = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def row(tiles, labels, W=1920):
    w = W // len(tiles); im = Image.new("RGB", (W, w + 80), (26, 27, 30)); d = ImageDraw.Draw(im)
    for i, (t, l) in enumerate(zip(tiles, labels)):
        im.paste(t.resize((w, w)), (i * w, 0))
        for j, s in enumerate(l.split("\n")): d.text((i * w + 10, w + 6 + j * 34), s, font=F(28 if j == 0 else 24), fill=(255, 210, 120) if j == 0 else (200, 200, 200))
    return im
names = list(T); r1 = row([L("hair_none")] + [L(f"hair_{i}") for i in range(len(names))], ["bare head\n858 tris"] + [f"{k.split(' (')[0]}\n+{T[k]} tris" for k in names])
r2 = row([L(f"tint_{j}") for j in range(len(I["tints"]))], [f"{k}\nsame mesh, tint" for k in I["tints"]])
H = 190 + r1.height + 6 + r2.height; im = Image.new("RGB", (1920, H), (26, 27, 30)); d = ImageDraw.Draw(im)
d.text((30, 18), "UNDER-3  HAIR PROPOSAL: modelled pieces, swappable on one head", font=F(50), fill=(240, 240, 240))
d.text((30, 88), "shape blocks built by script to show size and cost; the real set gets hand-shaped clumps + an alpha-card hairline", font=F(28), fill=(190, 190, 190))
d.text((30, 128), "beard = crew cut + beard piece; long = slick back + ponytail; tint = one grey texture x a colour, like the suit", font=F(28), fill=(190, 190, 190))
im.paste(r1, (0, 190)); im.paste(r2, (0, 190 + r1.height + 6)); im.save(f"{O}/UNDER3_f_hair_proposal.jpg", quality=90); print("SHEET hair", im.size)
