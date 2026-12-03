"""Animation reference v02, step 3: put the Wan clips side by side for the director to check the videos first (no animation is made from them).
Run (ComfyUI venv python, Pillow): python compose_wan_v02.py
Reads animref2/refs/<move>_<view>_s<seed>/frame_*.png. Writes (refuses to overwrite):
  sbs_v02/wan_<move>_v02.gif  one GIF per move, the views side by side (front | 3/4 | third person), 12 fps, 320 px each
  sbs_v02/wan_contact_v02.png one sheet: a row per clip, 7 frames across the clip, labelled
"""
import os, sys, glob, json
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "sbs_v02")
if os.path.exists(OUT): sys.exit("exists: never overwrite " + OUT)
VIEWS = (("front", "front"), ("threeq", "3/4"), ("tp", "third person"))
MOVES = ("smash", "punch", "walk"); S = 320
def clip(move, view):
    d = sorted(glob.glob(os.path.join(HERE, "refs", "%s_%s_s*" % (move, view))))
    return [(os.path.basename(x), sorted(glob.glob(os.path.join(x, "*.png")))) for x in d]
def label(im, text):
    dr = ImageDraw.Draw(im); dr.rectangle((0, 0, im.width, 16), fill=(20, 20, 24)); dr.text((4, 2), text, fill=(235, 225, 200)); return im
os.makedirs(OUT)
rows = []
for m in MOVES:
    sets = [(lab, c) for v, lab in VIEWS for c in clip(m, v)[:1]]
    if not sets: continue
    n = min(len(f) for _, (_, f) in sets); frames = []
    for i in range(0, n, 2):
        im = Image.new("RGB", (S * len(sets), S))
        for j, (lab, (tag, f)) in enumerate(sets):
            im.paste(label(Image.open(f[i]).convert("RGB").resize((S, S)), "%s  %s" % (lab, tag)), (j * S, 0))
        frames.append(im)
    p = os.path.join(OUT, "wan_%s_v02.gif" % m); frames[0].save(p, save_all=True, append_images=frames[1:], duration=83, loop=0); print("WROTE", p)
    for lab, (tag, f) in sets: rows.append((tag, f))
T = 160; K = 7
sheet = Image.new("RGB", (T * K, T * len(rows)), (30, 30, 34))
for r, (tag, f) in enumerate(rows):
    for k in range(K):
        im = Image.open(f[round(k * (len(f) - 1) / (K - 1))]).convert("RGB").resize((T, T))
        if k == 0: label(im, tag)
        sheet.paste(im, (k * T, r * T))
p = os.path.join(OUT, "wan_contact_v02.png"); sheet.save(p); print("WROTE", p, sheet.size)
