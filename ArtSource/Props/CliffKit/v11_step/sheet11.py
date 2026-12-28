# python sheet11.py <render folder> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); N = ("Gully_Up", "Gully_Down", "Nose_Up", "Nose_Down")
def cut(n, box, w): i = Image.open(f"{R}/{n}.png").convert("RGB").crop(box); return i.resize((w, round(i.height*w/i.width)), Image.LANCZOS)
rows = [("From the front, 34 m away, no fog. Gully Up, Gully Down", [cut(N[i]+"_front", (60, 180, 1540, 780), 990) for i in (0, 1)]), ("Nose Up, Nose Down. The same rock, pushed up on the other side", [cut(N[i]+"_front", (60, 180, 1540, 780), 990) for i in (2, 3)]),
 ("On foot at the step: Gully Up, Nose Down", [cut(N[i]+"_walk", (0, 0, 1600, 900), 990) for i in (0, 3)]), ("The top line close: Gully Down, Nose Down", [cut(N[i]+"_lip", (0, 250, 1600, 900), 990) for i in (1, 3)]),
 ("From 110 m in the game's day fog, enlarged: Gully Up, Nose Down", [cut(N[i]+"_far", (400, 220, 1200, 620), 990) for i in (0, 3)])]
W = Image.new("RGB", (1993, 56+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 10), "ART-CLIFF-6: two step pieces, where one stretch of cliff meets the next one 2 m higher or lower", font=F(28), fill=(235, 235, 235)); y = 56
for t, L in rows:
    d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (1003*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O)
