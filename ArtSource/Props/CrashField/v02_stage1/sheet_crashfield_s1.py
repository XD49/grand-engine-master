# ART-CRASH-2 sheet.  python sheet_crashfield_s1.py <render folder> <out.png>
import sys, json, os
from PIL import Image, ImageDraw, ImageFont
R, OUT = sys.argv[1:3]; H = os.path.dirname(os.path.abspath(__file__)); D = json.load(open(H+"/stats.json")); G = json.load(open(H+"/../v01_grey/stats.json"))
f = lambda s, b="": ImageFont.truetype(f"C:/Windows/Fonts/arial{b}.ttf", s); C, NI, HD, TOP = 345, 345, 62, 118; CW = 2*C+2*NI+24
N = ["CF_KitBag", None, "CF_AmmoCase_Closed", "CF_AmmoCase_Open", "CF_Locker_Standing", "CF_Locker_Standing_Closed", "CF_Locker_Down", "CF_Locker_Down_Closed", "CF_Crewman_Slumped", "CF_Crewman_Slumped_NoCoat", "CF_Crewman_Side", "CF_Crewman_Side_NoCoat"]
im = Image.new("RGB", (2*CW+72, TOP+6*(HD+NI+14)), (32, 34, 37)); d = ImageDraw.Draw(im)
d.text((24, 16), "ART-CRASH-2   crash field props: approved grey vs stage 1", font=f(38, "bd"), fill=(235, 238, 240))
d.text((24, 68), "Left to right: grey by day, stage 1 by day, grey at night, stage 1 at night. Night: 15 m away, one fire 3.5 m to the left, cut from a 1920 x 1080 frame and enlarged 1.5x.", font=f(23), fill=(175, 180, 185))
for i, n in enumerate(N):
    x, y = 24+(i % 2)*(CW+24), TOP+i//2*(HD+NI+14)
    if not n:
        t = ["All steel and cloth is painted from CC0 photo surfaces.", "Snow lies only on faces that look up.", "Rime sits only on hard edges and round snow.", "", "Crewmen without coat and the closed lockers are new,", "so their grey half shows the nearest approved shape."]
        for k, s in enumerate(t): d.text((x+30, y+90+k*38), s, font=f(26), fill=(205, 208, 212))
        continue
    s = D[n]; new = n not in G; d.text((x, y), n+("   (new)" if new else ""), font=f(27, "bd"), fill=(235, 238, 240))
    d.text((x, y+32), f'{s["tris"]} tris'+("" if new else f' (grey {G[n]["tris"]})')+f',  texture {s["tex"]} px,  {s["px_per_m"]} px per metre,  size {" x ".join("%.2f" % v for v in s["size"])} m', font=f(21), fill=(175, 180, 185))
    for k, (t, w) in enumerate((("grey_front", C), ("s1_front", C), ("grey_night", NI), ("s1_night", NI))):
        p = Image.open(f"{R}/{n}_{t}.png").convert("RGB").resize((NI, NI), Image.LANCZOS); p = p.crop(((NI-w)//2, 0, (NI+w)//2, NI)); im.paste(p, (x+[0, C+6, 2*C+18, 2*C+NI+24][k], y+HD))
im.save(OUT, optimize=True); print(im.size)
