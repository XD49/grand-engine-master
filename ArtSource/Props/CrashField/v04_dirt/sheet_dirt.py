import sys
from PIL import Image, ImageDraw, ImageFont
S, OUT = sys.argv[1]+"/", sys.argv[2]; F = lambda s, b=0: ImageFont.truetype("C:/Windows/Fonts/segoeui"+("b" if b else "")+".ttf", s)
BG, INK, DIM = (24, 26, 29), (236, 238, 240), (166, 172, 178)
P = [("CF_Locker_Standing", "Locker, open"), ("CF_Locker_Standing_Closed", "Locker, closed"), ("CF_Locker_Down", "Fallen locker, open"), ("CF_Locker_Down_Closed", "Fallen locker, closed"), ("CF_AmmoCase_Open", "Ammo case, open"), ("CF_AmmoCase_Closed", "Ammo case, closed"),
     ("CF_KitBag", "Kit bag"), ("CF_Crewman_Slumped", "Crewman, slumped"), ("CF_Crewman_Slumped_NoCoat", "Crewman, slumped, coat taken"), ("CF_Crewman_Side", "Crewman, on his side"), ("CF_Crewman_Side_NoCoat", "Crewman, on his side, coat taken")]
c = 400; H = 130; im = Image.new("RGB", (190+4*c+40, H+len(P)*(c+8)+10), BG); d = ImageDraw.Draw(im)
d.text((20, 14), "ART-CRASH-3: dirt pass on the crash props", font=F(36, 1), fill=INK); d.text((20, 62), "Blender pictures, not the game. Same model, light and camera in each pair.", font=F(19), fill=DIM)
for j, t in enumerate(("cold day, before", "cold day, now", "by a fire, before", "by a fire, now")): d.text((190+j*(c+8), 98), t, font=F(20, 1), fill=INK)
for i, (p, n) in enumerate(P):
    y = H+i*(c+8); w = n.split(); l = [""]
    for q in w: l = l[:-1]+[(l[-1]+" "+q).strip()] if d.textlength(l[-1]+" "+q, font=F(20)) < 160 else l+[q]
    d.multiline_text((20, y+10), "\n".join(l), font=F(20), fill=INK)
    for j, (t, k) in enumerate((("old", "day"), ("new", "day"), ("old", "night"), ("new", "night"))): im.paste(Image.open(f"{S}{p}_{t}_close_{k}.png").convert("RGB").resize((c, c), Image.LANCZOS), (190+j*(c+8), y))
im.save(OUT, optimize=True)
