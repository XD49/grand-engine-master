# MOB-LOOK-4 overlay: draw the model's outline (from the ortho silhouette masks, 1200 px/m) over the director's sketch
# at the sketch's own scale. usage: python overlay.py <mask dir> <out dir>
# Sketch registration (read off the photo grid): front centre x 1258, ground y 1245, 1200 px/m;
# side leg line x 597, ground y 1225, 1235 px/m (side drawn ~3 % bigger; front wins for heights).
import sys, os
import numpy as np
from PIL import Image, ImageFilter, ImageDraw, ImageFont
IN, OUT = sys.argv[1], sys.argv[2]; os.makedirs(OUT, exist_ok=True)
YAW = sys.argv[3] if len(sys.argv) > 3 else ""      # e.g. 12 -> uses G_ortho_front_y12_*.png (model turned 12 deg)
FTAG = f"_y{YAW}" if YAW else ""
SK = "D:/Game Dev/Dopamine Factory/ArtSource/Board/Mob/director_sketch/stoker_director_sketch_front_side_2026-12-15.jpg"
COL = {"all": (230, 40, 30), "torso": (40, 120, 255), "core": (255, 150, 0), "head": (20, 170, 60), "arm": (170, 40, 200)}
REG = {"front": (1258, 1245, 1200), "side": (597, 1225, 1235)}
try: F = ImageFont.truetype("arial.ttf", 30)
except Exception: F = ImageFont.load_default()

def edge(alpha, w=4):
    m = Image.fromarray(((alpha > 127) * 255).astype(np.uint8))
    d = np.asarray(m.filter(ImageFilter.MaxFilter(w * 2 + 1))) > 127
    return d & ~(np.asarray(m) > 127)

sk = Image.open(SK).convert("RGB")
fade = Image.blend(sk, Image.new("RGB", sk.size, (255, 255, 255)), 0.35)
out = fade.copy()
def torso_mid(view):
    t = np.asarray(Image.open(f"{IN}/G_ortho_{view}{FTAG}_torso.png").split()[-1]) > 127
    rows = [r for r in range(998 - 660, 998 - 300) if t[r].any()]
    return round(np.mean([(np.nonzero(t[r])[0][0] + np.nonzero(t[r])[0][-1]) / 2 for r in rows]) - 600)
SHIFT = torso_mid("front")
for view, (cx, gy, ppm) in REG.items():
    k = ppm / 1200.0
    for part in ("all", "torso", "arm", "core", "head"):
        p = f"{IN}/G_ortho_{view}{FTAG if view == 'front' else ''}_{part}.png"
        a = Image.open(p).split()[-1]
        if k != 1: a = a.resize((round(a.size[0] * k), round(a.size[1] * k)), Image.LANCZOS)
        e = edge(np.asarray(a), 2 if part != "all" else 3)
        # mask: model x = 0 at col 600*k, ground z = 0 at row 998*k (ortho centre z 0.415, half height 0.4167 m)
        ox, oy = cx - round(600 * k), gy - round(998.3 * k)
        if view == "front": ox -= SHIFT   # turned model: centre its torso outline on his drawn torso centre
        ys, xs = np.nonzero(e)
        px = out.load()
        for y, x in zip(ys, xs):
            X, Y = x + ox, y + oy
            if 0 <= X < out.size[0] and 0 <= Y < out.size[1]: px[X, Y] = COL[part]
d = ImageDraw.Draw(out)
d.rectangle((0, 0, 1220, 120), fill=(255, 255, 255))
d.text((14, 8), f"Director's sketch with model G on top, same scale (80 cm). Right drawing matched with the model turned {YAW or 0} deg", fill=(0, 0, 0), font=F)
d.text((14, 48), "red = whole outline   blue = torso   orange = core   green = head   purple = arm", fill=(60, 60, 60), font=F)
d.text((14, 84), "left: side view (front of the robot faces left)   right: front view", fill=(60, 60, 60), font=F)
out.save(f"{OUT}/G_overlay{FTAG}.jpg", quality=90)
out.crop((300, 150, 860, 1300)).save(f"{OUT}/G_overlay{FTAG}_side.jpg", quality=92)
out.crop((880, 180, 1620, 1300)).save(f"{OUT}/G_overlay{FTAG}_front.jpg", quality=92)
print("overlay done")
