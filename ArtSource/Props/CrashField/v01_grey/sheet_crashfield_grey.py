# Lays out ART-CRASH-1_sheet.png: python sheet_crashfield_grey.py <render folder> <out png>
import sys, os, json
from PIL import Image, ImageDraw, ImageFont
S, OUT = sys.argv[1:3]
st = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "stats.json")))
N = list(st); C = 400; M = 40; W = 7*C+2*M
CAP = ["Kit bag", "Ammo case, closed", "Ammo case, open", "Locker, standing", "Locker, on its back", "Crewman, slumped", "Crewman, on his side"]
F = lambda z, b=False: ImageFont.truetype("C:/Windows/Fonts/arial%s.ttf" % ("bd" if b else ""), z)
night = Image.open(S+"/night.png").convert("RGB")
crop = night.crop((140, 410, 1800, 670)); nh = int(260*(W-2*M)/1660)
H = 130+70+3*(C+46)+60+nh+60+260+50
im = Image.new("RGB", (W, H), (244, 244, 242)); d = ImageDraw.Draw(im); y = 28
d.text((M, y), "ART-CRASH-1   Crash-field props, grey box (stage 0)", font=F(44, True), fill=(25, 25, 25))
d.text((M, y+56), "Shape, size and silhouette only. No textures. Triangle counts and sizes are measured from the exported meshes.", font=F(24), fill=(90, 90, 90)); y += 104
for i, n in enumerate(N):
    x = M+i*C; z = st[n]["size"]
    d.text((x+4, y), CAP[i], font=F(26, True), fill=(25, 25, 25))
    d.text((x+4, y+32), f"{st[n]['tris']} triangles   {z[0]:.2f} x {z[1]:.2f} x {z[2]:.2f} m", font=F(20), fill=(90, 90, 90))
y += 66
for k, t in (("ref_", "Beside a 1.8 m block"), ("close_", "Close, front three-quarter"), ("back_", "Close, from behind")):
    d.text((M+4, y+10), t, font=F(24, True), fill=(60, 60, 60)); y += 44
    for i, n in enumerate(N): im.paste(Image.open(f"{S}/{k}{n}.png").convert("RGB").resize((C-6, C-6), Image.LANCZOS), (M+i*C, y))
    y += C+2
y += 14
d.text((M+4, y), "Night, every prop 15 m from the camera (42 degree view, camera 2 m up), enlarged %.1f times" % ((W-2*M)/1660), font=F(24, True), fill=(60, 60, 60)); y += 40
im.paste(crop.resize((W-2*M, nh), Image.LANCZOS), (M, y)); y += nh+14
d.text((M+4, y), "The same picture at true size on a 1080p screen", font=F(24, True), fill=(60, 60, 60)); y += 40
im.paste(crop, ((W-1660)//2, y)); y += 260+30
im.crop((0, 0, W, y)).save(OUT, optimize=True); print(im.size)
