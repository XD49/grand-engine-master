# python sheet13.py <foot render folder> <render8 folder> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont; R, G, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, box, w): i = Image.open(n+".png").convert("RGB").crop(box); return i.resize((w, round(i.height*w/i.width)), Image.LANCZOS)
f = lambda t, k, d, o: cut(f"{R}/{t}_{k}_game{d}_{o}", (480, 200, 1920, 800), 960); g = lambda n: cut(f"{G}/{n}", (0, 0, 1600, 900), 960)
rows = [("Way A, 40 m along the wall and 25 m out from it. Before, now", [f("today", "A", 40, 25), f("double", "A", 40, 25)]), ("Way B, the same", [f("today", "B", 40, 25), f("double", "B", 40, 25)]),
 ("Way A, 60 m along. Before, now", [f("today", "A", 60, 25), f("double", "A", 60, 25)]), ("Way A, 80 m along. Before, now: almost nothing left", [f("today", "A", 80, 25), f("double", "A", 80, 25)]),
 ("The weak case, 40 m along but only 7 m from the wall. Before, now", [f("today", "A", 40, 7), f("double", "A", 40, 7)]), ("The notch from below, from 20 m away. Way A, way B", [g("A_lip"), g("B_lip")]), ("From behind, standing in the dip. Way A, way B", [g("A_notch"), g("B_notch")])]
W = Image.new("RGB", (1933, 96+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 8), "ART-CLIFF-1f: the double notch, real pieces", font=F(30), fill=(235, 235, 235)); d.text((8, 52), "Blender, not the game. Eyes 1.7 m up, the crash world's own day fog, 1.3 times closer than the game's view.", font=F(21), fill=(170, 170, 170)); y = 92
for t, L in rows: d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (973*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O+"/ART-CLIFF-1f_sheet.png")
for k in "AB":
    a, b = (Image.open(f"{R}/{t}_{k}_game40_25.png").convert("RGB") for t in ("today", "double")); W = Image.new("RGB", (1920, 2164)); W.paste(a, (0, 0)); W.paste(b, (0, 1084)); W.save(f"{O}/foot40_way{k}_before_now.png")
