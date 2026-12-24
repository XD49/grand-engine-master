# python sheet14.py <render folder> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, box, w=990): i = Image.open(f"{R}/{n}.png").convert("RGB").crop(box); return i.resize((w, round(i.height*w/i.width)), Image.LANCZOS)
rows = [("From above. Left: 15 degree pieces. Right: the same bends with today's 45 degree corners", [cut(n+"_above", (100, 180, 1550, 760)) for n in ("soft", "hard")]), ("From the ground, about 60 m away, no fog. Left 15, right 45", [cut(n+"_front", (0, 200, 1600, 640)) for n in ("soft", "hard")]),
 ("The two pieces, no fog: turning away from him, turning towards him", [cut(n+"_front", (0, 0, 1600, 900)) for n in ("out", "in")]), ("On foot at the wall", [cut(n+"_walk", (0, 0, 1600, 900)) for n in ("out", "in")]), ("Standing on top, behind the edge", [cut(n+"_top", (0, 100, 1600, 900)) for n in ("out", "in")]),
 ("At the swap, 210 m, foot 30 m over the crash, day fog, enlarged: near pieces, far pieces", [cut("far_front_30_"+n, (560, 380, 1360, 640)) for n in ("near", "far")])]
W = Image.new("RGB", (1993, 56+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 10), "ART-CLIFF-7: walls that turn 15 degrees. Blender, not the game", font=F(28), fill=(235, 235, 235)); y = 56
for t, L in rows: d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (1003*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O)
