# python sheet_scatter.py <stills> <out.jpg>
import sys; from PIL import Image, ImageDraw, ImageFont; D, O = sys.argv[1:3]; f = lambda s: ImageFont.truetype("arial.ttf", s)
GR, YE, RE = (120, 200, 130), (240, 176, 84), (225, 110, 95)
N = [("tail", "Tail end with both small wings", "USE", GR), ("nose", "Nose with its windows", "USE", GR), ("engine", "Whole engine", "USE", GR), ("hull", "Slice of the hull", "USE", GR), ("blades", "Propeller alone", "USE, but it must face him", YE), ("fin", "Tail fin", "USE, but its side must face him", YE), ("leg", "Landing leg, upside down", "WEAK", YE), ("wing2", "Broken wing, lying", "NO: a plank", RE), ("wing", "End of a wing, on end", "NO: a slab, or a pole from the side", RE), ("ribs", "Bare ribs", "NO: a cage", RE)]
C = (("9_0", 1), ("40_0", 3), ("60_90", 3), ("80_0", 3)); w0, h0 = 440, 248; W = Image.new("RGB", (4*(w0+10)+30, 124+len(N)*(h0+38)), (24, 26, 29)); d = ImageDraw.Draw(W); d.text((20, 12), "ART-PLANE-1: ten torn pieces of aircraft A to scatter", font=f(30), fill="white")
d.text((20, 52), "Blender, not the game. The three far pictures are ENLARGED 3 times. The man is 1.8 m.", font=f(20), fill=(190, 195, 200))
for i, t in enumerate(("9 m", "40 m, clear air", "60 m, from another side, clear air", "80 m, the game's fog")): d.text((20+i*(w0+10), 88), t, font=f(20), fill=(150, 190, 220))
for j, (k, t, v, c) in enumerate(N):
    y = 120+j*(h0+38); d.text((20, y), f"{j+1}. {t}", font=f(20), fill=(235, 235, 230)); d.text((470, y), v, font=f(20), fill=c)
    for i, (n, z) in enumerate(C): m = Image.open(f"{D}/{k}_{n}.png").convert("RGB"); w, h = m.width/z, m.height/z; cy = m.height*(.5 if z == 1 else .47); W.paste(m.crop((int(m.width/2-w/2), int(cy-h/2), int(m.width/2+w/2), int(cy+h/2))).resize((w0, h0)), (20+i*(w0+10), y+28))
W.save(O, quality=88)
