# BODY-2K-1 HAND-FROM-MH phone sheet: 4 hands across (MakeHuman target, (a) decimate, (b) our loops on MH, D2 as sent),
# rows open palm, open back, grip with finger joints fitted, grip on the frozen joints. args: fit_dir frozen_dir d2_dir out
import sys, os
from PIL import Image, ImageDraw, ImageFont
FIT, FRZ, D2, OUT = sys.argv[1:5]
F = lambda n: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", n)
A, B = os.environ.get("A_TRIS", "299"), os.environ.get("B_TRIS", "278")
cols = ["MakeHuman hand 3,356", "(a) decimate %s" % A, "(b) our loops %s" % B, "D2 as sent 338"]
rows = [("OPEN - palm", [(FIT, "mh_open_palm"), (FIT, "a_open_palm"), (FIT, "b_open_palm"), (FIT, "d2_open_palm")]),
        ("OPEN - back", [(FIT, "mh_open_back"), (FIT, "a_open_back"), (FIT, "b_open_back"), (FIT, "d2_open_back")]),
        ("GRIP 32 mm - finger joints moved onto the real hand (same bones)", [(FIT, "mh_grip_side"), (FIT, "a_grip_side"), (FIT, "b_grip_side"), (D2, "hand_grip_side")]),
        ("GRIP 32 mm - frozen joints as they are now", [(FRZ, "mh_grip_side"), (FRZ, "a_grip_side"), (FRZ, "b_grip_side"), (D2, "hand_grip_q")])]
W, pad, tile, lab, rl = 1920, 12, 465, 0, 64
head = 300; H = head + 70 + len(rows) * (tile + rl) + pad
im = Image.new("RGB", (W, H), (24, 26, 30)); d = ImageDraw.Draw(im)
d.text((40, 28), "BODY-2K-1  HAND FROM MAKEHUMAN (left, grey)", font=F(70), fill=(240, 240, 240))
d.text((40, 125), "Real hand (CC0 MakeHuman) taken down to ~300 tris two ways  |  bar 32 mm", font=F(42), fill=(255, 200, 90))
d.text((40, 185), "Our finger bones sit 2-4.5 cm past a real hand's joints: D2 grew 1.6x long fingers on them", font=F(42), fill=(255, 200, 90))
y = head
for i, c in enumerate(cols): d.text((pad + i * (tile + pad) + 8, y + 10), c, font=F(40), fill=(230, 230, 230))
y += 70
for title, tiles in rows:
    d.text((pad + 8, y + 10), title, font=F(44), fill=(150, 210, 255)); y += rl
    for i, (dd, fn) in enumerate(tiles):
        im.paste(Image.open(os.path.join(dd, fn + ".png")).convert("RGB").resize((tile, tile)), (pad + i * (tile + pad), y))
    y += tile
im.save(OUT, quality=90); print(OUT, im.size)
