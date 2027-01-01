# BODY-2K-1 step 1: compose the two phone pictures (1920 wide, big labels, tri counts). args: render_dir out_dir
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; os.makedirs(O, exist_ok=True)
F = lambda n: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", n)
def sheet(title, sub, rows, out):
    W, tile, pad, lab = 1920, 940, 13, 70; subs = sub if isinstance(sub, list) else [sub]; head = 150 + 60 * len(subs) + 40
    H = head + len(rows) * (tile + lab) + pad
    im = Image.new("RGB", (W, H), (24, 26, 30)); d = ImageDraw.Draw(im)
    d.text((40, 30), title, font=F(74), fill=(240, 240, 240)); [d.text((40, 130 + 60 * k), t, font=F(44), fill=(255, 200, 90)) for k, t in enumerate(subs)]
    y = head
    for row in rows:
        for i, (fn, label) in enumerate(row):
            x = pad + i * (tile + pad)
            d.text((x + 10, y + 8), label, font=F(48), fill=(230, 230, 230))
            im.paste(Image.open(os.path.join(R, fn)).convert("RGB").resize((tile, tile)), (x, y + lab))
        y += tile + lab
    im.save(out, quality=90); print(out, im.size)
HT, HA = os.environ.get("HEAD_TRIS", "518"), os.environ.get("HAND_TRIS", "270"); V = os.environ.get("VER", "b")
sheet("BODY-2K-1  HEAD, route %s (grey, on v03 body)" % V.upper(), ["Head %s tris  |  our loops, snapped onto a CC0 MakeHuman male head" % HT,
      "Level cap line + 8-side neck ring for helmet, mask, wrap"],
      [[("head_q34.png", "Front 3/4 - wire"), ("head_q34_smooth.png", "Front 3/4 - smooth")],
       [("head_front_smooth.png", "Front - smooth"), ("head_side_smooth.png", "Profile - smooth")],
       [("head_back_smooth.png", "Behind - smooth"), ("head_game.png", "Behind at game camera")]],
      os.path.join(O, "BODY_2K_1_head_%s.jpg" % V))
sheet("BODY-2K-1  HAND, pass %s (left, grey, own build)" % V.upper(), ["Hand %s tris each  |  flat fingers, 3 segments, cupped palm  |  bar 32 mm" % HA,
      "All 4 fingers ride the Index bones (no bones added): they curl together"],
      [[("hand_open_back.png", "Open back - wire"), ("hand_open_palm_smooth.png", "Open palm - smooth")],
       [("hand_grip_q.png", "Grip, finger side - wire"), ("hand_grip_q_smooth.png", "Grip, finger side - smooth")],
       [("hand_grip_side.png", "Grip side - wire"), ("hand_grip_side_smooth.png", "Grip side - smooth")]],
      os.path.join(O, "BODY_2K_1_hand_%s.jpg" % V))
