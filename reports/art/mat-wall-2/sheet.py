# MAT-WALL-2: the phone sheet (1080 px wide). python sheet.py <stills dir> <mood dir> <out.jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
S, M, O = sys.argv[1:4]; W = 1080
F = lambda n, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", n)
rows = []
def text(t, n, col, b=False): i = Image.new("RGB", (W, int(n*1.5)), (24, 26, 28)); ImageDraw.Draw(i).text((20, 4), t, font=F(n, b), fill=col); rows.append(i)
def pic(im, h=None): im = im.convert("RGB"); im = im.resize((W, round(im.height*W/im.width)), Image.LANCZOS); rows.append(im)
def shot(n, crop=None):
    i = Image.open(f"{S}/{n}.jpg")
    if crop: w, h = i.size; i = i.crop((int(w*crop[0]), int(h*crop[1]), int(w*crop[2]), int(h*crop[3])))
    return i
text("Steel plate on our real build wall", 52, (255, 255, 255), True); text("In the game (Unity), 128 px. The real wall parts, 7 x 2 m.", 32, (200, 205, 210))
N = {"now": "Wall as it is now", "dry": "New plate, dry", "frosted": "New plate, frosted"}
MOOD = {"night": ("02_outpost.jpg", (.0, .40, 1, .85)), "day": ("04_blizzard.jpg", (0, .1, 1, .6)), "blizzard": ("04_blizzard.jpg", (0, .1, 1, .6))}
for light, ttl in (("night", "NIGHT, ONE FIRE 4 M TO THE SIDE"), ("day", "WHITE DAY"), ("blizzard", "BLIZZARD, DAY")):
    text(ttl, 46, (255, 196, 84), True)
    f, c = MOOD[light]; i = Image.open(f"{M}/{f}"); w, h = i.size
    if light != "blizzard": text("Target: your mood picture", 32, (200, 205, 210)); pic(i.crop((int(w*c[0]), int(h*c[1]), int(w*c[2]), int(h*c[3]))))
    for m in ("now", "dry", "frosted"): text(f"{N[m]}, 3 m away", 34, (235, 235, 235), True); pic(shot(f"{light}_3m_{m}"))
    text("From 15 m: now, dry, frosted (enlarged)", 34, (235, 235, 235), True)
    for m in ("now", "dry", "frosted"): pic(shot(f"{light}_15m_{m}", (.25, .36, .75, .64)))
    if light == "night":
        text("Over his shoulder: dry, then frosted", 34, (235, 235, 235), True); pic(shot("night_play_dry")); pic(shot("night_play_frosted"))
text("SIZE: A 1 M RULER AND THE BODY", 46, (255, 196, 84), True); text("One big plate is 1.6 x 1.0 m. The body is 1.79 m as he stands.", 32, (200, 205, 210)); pic(shot("scale_dry", (.08, .2, .92, .8)))
text("WHY IT WAS BLACK BY DAY", 46, (255, 196, 84), True)
for t, n in (("A plain mid-grey wall is black too: it is the light", "day_3m_x_grey"), ("The new plate without the day lift", "day_3m_x_dry_noair"), ("The new plate with the day lift", "day_3m_dry")): text(t, 34, (235, 235, 235), True); pic(shot(n))
text("SNOW ON TOP: NONE, HALF, FULL", 46, (255, 196, 84), True)
for n in ("dry", "x_snow50", "frosted"): pic(shot("day_top_" + n))
H = sum(r.height for r in rows); out = Image.new("RGB", (W, H)); y = 0
for r in rows: out.paste(r, (0, y)); y += r.height
out.save(O, quality=88); print(out.size)
