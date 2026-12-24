# python sheet12.py <render folder> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, box, w, h, k=1): return Image.open(f"{R}/{n}.png").convert("RGB").crop(box).resize((w, h), Image.LANCZOS).point(lambda v: min(255, int(v*k)))
Z = lambda d: {150: (720, 440, 1120, 610), 120: (640, 400, 1140, 612)}[d]
rows = [("150 m, the game's own day fog, enlarged 2.4 times. Way A: today, double notch and cone", [cut(f"A_{t}_day150", Z(150), 960, 408) for t in ("before", "both")]),
 ("The same for way B", [cut(f"B_{t}_day150", Z(150), 960, 408) for t in ("before", "both")]),
 ("120 m, enlarged 1.9 times. Way A: today, double", [cut(f"A_{t}_day120", Z(120), 960, 407) for t in ("before", "both")]),
 ("60 m with no fog, only to show the shape. Way A: today, double (the rock is only bent, not a finished piece)", [cut(f"A_{t}_clear60", (300, 300, 1620, 760), 960, 334) for t in ("before", "both")]),
 ("Night, 25 m away, picture made 3 times brighter. The top line is almost gone. From 35 m almost nothing is left", [cut(f"A_{t}_night25", (0, 0, 1920, 1080), 960, 540, 3) for t in ("before", "both")])]
W = Image.new("RGB", (1933, 56+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 10), "ART-CLIFF-1e: the far sign, shape only", font=F(28), fill=(235, 235, 235)); y = 56
for t, L in rows:
    d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (973*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O+"/ART-CLIFF-1e_sheet.png")
for k in "AB":                                                             # whole view, not enlarged, for the board
    a, b = (Image.open(f"{R}/{k}_{t}_day150.png").convert("RGB") for t in ("before", "both")); W = Image.new("RGB", (1920, 2164)); W.paste(a, (0, 0)); W.paste(b, (0, 1084)); W.save(f"{O}/far150_way{k}_today_double.png")
