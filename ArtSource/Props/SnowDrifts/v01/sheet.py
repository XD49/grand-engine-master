# python sheet.py <render folder> <report folder>     one day | 20:00 picture for each view
import sys; from PIL import Image, ImageDraw, ImageFont; S, R = sys.argv[1:3]; F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 24)
for n, f, t in (("S", "1_small", "DRIFT_S"), ("M", "2_medium", "DRIFT_M"), ("L", "3_long", "DRIFT_L"), ("row", "4_joined_row", "Five pieces joined"), ("crest", "5_crest", "Along the crest"), ("inside", "6_inside", "SNOW_Inside, a closed hull with one hole")):
    o = Image.new("RGB", (1930, 590), (30, 32, 35)); d = ImageDraw.Draw(o); d.text((10, 10), f"{t}, day. Blender, not the game", font=F, fill=(225, 225, 220)); d.text((980, 10), "the same at 20:00, my own night with a fire", font=F, fill=(225, 225, 220))
    for j, k in enumerate(("day", "night")): o.paste(Image.open(f"{S}/{n}_{k}.png").convert("RGB").resize((960, 540), 1), (j*970, 50))
    o.save(f"{R}/{f}.jpg", quality=90)
N = (("SJ", "DRIFT_S_Join"), ("MJ", "DRIFT_M_Join"), ("LJ", "DRIFT_L_Join"), ("EL", "DRIFT_End_Left"), ("ER", "DRIFT_End_Right")); o = Image.new("RGB", (1450, 5*450), (30, 32, 35)); d = ImageDraw.Draw(o)
for i, (n, t) in enumerate(N):
    d.text((10, i*450+8), f"{t}, day. Blender, not the game", font=F, fill=(225, 225, 220)); d.text((735, i*450+8), "the same at 20:00, my own night", font=F, fill=(225, 225, 220))
    for j, k in enumerate(("day", "night")): o.paste(Image.open(f"{S}/{n}_{k}.png").convert("RGB").resize((720, 405), 1), (j*730, i*450+42))
o.save(f"{R}/7_joining_pieces.jpg", quality=90)
