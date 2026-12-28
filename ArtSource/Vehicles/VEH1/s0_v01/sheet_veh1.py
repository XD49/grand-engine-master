import sys, os, json
from PIL import Image, ImageDraw, ImageFont
S, OUT = sys.argv[1], sys.argv[2]; H = os.path.dirname(os.path.abspath(__file__)); st = json.load(open(H+"/stats.json")); rd = json.load(open(H+"/riders.json"))
F = lambda s, b=0: ImageFont.truetype("C:/Windows/Fonts/segoeui"+("b" if b else "")+".ttf", s)
def pic(n, w, h):
    a = Image.open(f"{S}/{n}.png").convert("RGB"); k = (min if n.endswith("_front") or n.endswith("_side") else max)(w/a.width, h/a.height); a = a.resize((round(a.width*k), round(a.height*k)), Image.LANCZOS); x, y = (a.width-w)//2, (a.height-h)//2; b = Image.new("RGB", (w, h), a.getpixel((2, 2))); b.paste(a, (-x, -y)); return b
W = 1800; BG, INK, DIM = (24, 26, 29), (236, 238, 240), (166, 172, 178)
T = {"Sled": ("SLED", ["Two seats. Logs lie across the rack at the back.", "Skis (2) turn and slide up and down. The track slides up and down."]),
     "Crawler": ("CRAWLER", ["Four seats: driver in the middle, a bench for three. Log deck behind.", "Two tracks slide up and down under the guards."]),
     "Truck": ("TRUCK", ["One seat, open bed. The low back board is the loading side.", "Four wheels turn on their hubs. The front two steer."])}
im = Image.new("RGB", (W, 90+720+3*770+20), BG); d = ImageDraw.Draw(im)
d.text((30, 18), "ART-VEH-1: three grey hulls, stage 0", font=F(38, 1), fill=INK)
d.text((30, 66), "GREY BOXES, NOT FINAL ART. Blender pictures, not the game. Orange riders are the 1.80 m body, for size only.", font=F(20), fill=DIM)
im.paste(pic("all", W-60, 690), (30, 104)); y = 818
for n in T:
    s = st[n]; d.text((30, y), T[n][0], font=F(32, 1), fill=INK); q = s["size_LWH"]
    r = [v for k, v in rd.items() if k.startswith(n)]; gap = [v["roof_above"] for v in r if v["roof_above"]]
    head = f"Head room over a bare head: {min(gap)*100:.0f} cm." if gap else "Open: no roof."
    d.text((250, y+2), f"{q[0]:.2f} long, {q[1]:.2f} wide, {q[2]:.2f} m high.  {s['tris_all']} triangles.  {head}", font=F(21), fill=INK)
    d.text((250, y+32), "  ".join(T[n][1]), font=F(19), fill=DIM); y0 = y+66
    for v, x, w, h, yy, cap in (("front34", 30, 560, 400, 0, ""), ("back34", 600, 560, 400, 0, ""), ("parts", 1170, 600, 400, 0, "parts apart"), ("side", 30, 560, 270, 408, "side"), ("front", 600, 560, 270, 408, "front"), ("travel", 1170, 600, 270, 408, "one side full up, other full down"+("" if n == "Crawler" else ", full steer"))):
        im.paste(pic(n+"_"+v, w, h), (x, y0+yy))
        if cap: b = d.textlength(cap, font=F(17)); d.rectangle((x, y0+yy, x+b+16, y0+yy+26), fill=BG); d.text((x+8, y0+yy+1), cap, font=F(17), fill=INK)
    y += 770
im.save(OUT, optimize=True); print(im.size)
