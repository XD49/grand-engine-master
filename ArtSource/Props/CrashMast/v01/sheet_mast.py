# python sheet_mast.py <render folder> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, box=(0, 0, 1920, 1080)): i = Image.open(f"{R}/{n}.png").convert("RGB").crop(box); return i.resize((960, round(i.height*960/i.width)), Image.LANCZOS)
rows = [("Look A, plated ship's mast. Look B, lattice radio mast. No fog, a man of 1.79 m beside it", "close", (240, 60, 1680, 870)), ("From the other side", "close2", (240, 60, 1680, 870)), ("From the crash, 300 m away and 25 m lower, the game's day fog, whole view", "day300", (0, 0, 1920, 1080)),
 ("The same picture, enlarged 4 times", "day300", (720, 400, 1200, 600)), ("400 m, enlarged 4 times", "day400", (720, 400, 1200, 600)), ("From 50 m, the game's day fog", "foot50", (0, 0, 1920, 1080)), ("Night, 300 m, whole view. Only the lamp shows; its glow is drawn over the fog", "night300", (0, 0, 1920, 1080))]
L = [(t, [cut(f"{k}_{n}", b) for k in "AB"]) for t, n, b in rows]; W = Image.new("RGB", (1933, 96+sum(r[1][0].height+44 for r in L)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 8), "ART-MAST-1: a broken mast to mark the nearest hand way, two looks", font=F(30), fill=(235, 235, 235)); d.text((8, 52), "A proposal. Blender, not the game. Look A left, look B right.", font=F(21), fill=(170, 170, 170)); y = 92
for t, I in L: d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (973*j, y)) for j, i in enumerate(I)]; y += I[0].height+4
W.save(O+"/ART-MAST-1_sheet.png")
