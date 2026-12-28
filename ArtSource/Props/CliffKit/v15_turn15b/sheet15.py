# python sheet15.py <render folder> <step render folder (height11.py)> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont; R, T, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, box, d=None, w=990): i = Image.open(f"{d or R}/{n}.png").convert("RGB").crop(box); return i.resize((w, round(i.height*w/i.width)), Image.LANCZOS)
sw = (640, 400, 1280, 620)
rows = [("A long bend towards him: today's one look repeated six times, then both looks in turn", [cut(f"in_{k}", (420, 250, 1520, 680)) for k in (0, 1)]), ("A long bend away from him: one look, then both looks", [cut(f"out_{k}", (640, 400, 1280, 660)) for k in (0, 1)]),
 ("From closer, both looks in turn", [cut(f"{k}_near", (0, 0, 1920, 1080)) for k in ("in", "out")]), ("The same bends in the game's day fog, 60 m, both looks", [cut(f"{k}_1_fog", (320, 200, 1600, 740)) for k in ("in", "out")]),
 ("Both looks at the swap, 210 m, foot 30 m up, day fog, enlarged: near pieces, far pieces (bend towards him)", [cut(f"far_in_front_30_{k}", sw) for k in ("near", "far")]), ("The same for the bend away from him", [cut(f"far_out_front_30_{k}", sw) for k in ("near", "far")])]
rows += [(f"Step piece of ART-CLIFF-6, {t}, at 210 m, foot 30 m up, day fog, enlarged: near, far", [cut(f"{n}_front_210_30_{k}", sw, T) for k in (0, 1)]) for t, n in (("gully, wall steps up", "GullyUp"), ("gully, wall steps down", "GullyDown"), ("nose, wall steps up", "NoseUp"), ("nose, wall steps down", "NoseDown"))]
W = Image.new("RGB", (1993, 56+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 10), "ART-CLIFF-10: a second look for the walls that turn 15 degrees. Blender, not the game", font=F(28), fill=(235, 235, 235)); y = 56
for t, L in rows: d.text((8, y+4), t, font=F(23), fill=(215, 215, 215)); y += 40; [W.paste(i, (1003*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O)
