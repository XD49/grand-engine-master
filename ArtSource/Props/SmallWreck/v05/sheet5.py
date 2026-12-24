# python sheet5.py <stills> <out.jpg>
import sys; from PIL import Image, ImageDraw, ImageFont; D, O = sys.argv[1:]; f = lambda s: ImageFont.truetype("arial.ttf", s)
R = [("hump_low", "A made hump of 0.6 m, from down the hill"), ("hollow_door", "A made hollow of 0.6 m, from the door's side"), ("lean_door", "Ground made to lean 0.6 m down toward the door"), ("seed1_low", "Real ground, seed 1, from down the hill"), ("seed3_low", "Real ground, seed 3, from down the hill"), ("seed1_door", "Real ground, seed 1, from the door's side")]
W = Image.new("RGB", (1640, 100+len(R)*490), (24, 26, 29)); d = ImageDraw.Draw(W); d.text((20, 14), "ART-WRECK-FOOT-1: left the snow of version 4, right the new foot", font=f(30), fill="white"); d.text((20, 56), "Blender, not the game. The man is 1.8 m. The thin plate on the right side is the torn-off door.", font=f(20), fill=(190, 195, 200))
for j, (k, t) in enumerate(R):
    y = 100+j*490; d.text((20, y+4), t, font=f(22), fill=(240, 215, 160))
    for i in (0, 1): W.paste(Image.open(f"{D}/{k}_{i}.png").convert("RGB").resize((790, 444)), (20+i*810, y+36))
W.save(O, quality=88)
