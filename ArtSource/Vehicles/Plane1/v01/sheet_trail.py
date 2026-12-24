# python sheet_trail.py <stills> <out.jpg>
import sys; from PIL import Image, ImageDraw, ImageFont; D, O = sys.argv[1:]; f = lambda s: ImageFont.truetype("arial.ttf", s)
N = [("prop", "1. Engine front with its propeller"), ("wing", "2. End of a wing"), ("ribs", "3. Bare ribs of the hull"), ("side", "4. Hull wall with three windows"), ("stab", "5. Half of the tailplane"), ("ski", "6. Landing ski with its wheels")]
W = Image.new("RGB", (1640, 110+6*350), (24, 26, 29)); d = ImageDraw.Draw(W); d.text((20, 14), "ART-PLANE-1: torn pieces of aircraft A for the trail", font=f(30), fill="white"); d.text((20, 58), "Blender, not the game. Left: 9 m, man 1.8 m. Middle and right: 50 m, in clear air and in the game's fog, both ENLARGED 3 times.", font=f(20), fill=(190, 195, 200))
for j, (k, t) in enumerate(N):
    y = 110+j*350; d.text((20, y), t, font=f(22), fill=(240, 215, 160))
    for i, (n, z) in enumerate((("9_clear", 1), ("50_clear", 3), ("50_game", 3))): m = Image.open(f"{D}/{k}_{n}.png").convert("RGB"); w, h = m.width/z, m.height/z; cy = m.height*(.5 if z == 1 else .49); W.paste(m.crop((int(m.width/2-w/2), int(cy-h/2), int(m.width/2+w/2), int(cy+h/2))).resize((526, 296)), (20+i*536, y+34))
W.save(O, quality=88)
