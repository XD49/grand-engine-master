# compose the v08 board images. usage: python compose8.py <render dir> <board dir>
import sys, os, subprocess
from PIL import Image, ImageDraw
R, D = sys.argv[1:3]; os.makedirs(D, exist_ok=True)
POST = os.path.join(os.path.dirname(os.path.abspath(__file__)), "post.py")
TMP = os.path.join(R, "_post"); os.makedirs(TMP, exist_ok=True)
def post(src):   # post.py <in_dir> <out_dir> <name>: fog from the _T pass + washed-out grade
    subprocess.run([sys.executable, "-I", POST, R, TMP, src], check=True, stdout=subprocess.DEVNULL)
    return Image.open(f"{TMP}/{src}").convert("RGB")
def lab(im, t, xy=(12, 10)):
    d = ImageDraw.Draw(im); d.rectangle((xy[0] - 6, xy[1] - 4, xy[0] + 7 * len(t), xy[1] + 16), fill=(20, 20, 24)); d.text(xy, t, fill=(240, 240, 240)); return im
def grid(items, out, cols):
    ims = [lab(post(f + ".png"), l) for f, l in items]; w, h = ims[0].size; rows = (len(ims) + cols - 1) // cols
    c = Image.new("RGB", (w * cols, h * rows), (20, 20, 24))
    for i, im in enumerate(ims): c.paste(im.resize((w, h)), ((i % cols) * w, (i // cols) * h))
    c.save(f"{D}/{out}", quality=90)
grid([("detv_turn", "his v01 (80 cm)  |  player stand-in (1.81 m)  |  v08 at 1.0 m: front, 3/4, side, back  (red line = 1.0 m)")], "turnaround_beside_player.jpg", 1)
grid([("detv_c_shoulder", "shoulder: flange, bearing housing on the yoke shaft, push rod"), ("detv_c_hand", "gripper: two fingers + thumb, pinned, holding a stick"),
      ("detv_c_leg", "knee ram, ankle pin + spring, three splayed toes"), ("detv_c_back", "back: spine, yoke, flue pipe + capped vent, two hatches")], "closeups.jpg", 2)
grid([("detv_m_shut", "1 shut: dome grille, fan behind, hinge right, latch left"), ("detv_m_open", "2 swung open: sticks dropped into the ember basket"),
      ("detv_m_lift", "3 lifted up off the hinge pin: the part the player carries")], "core_mechanic.jpg", 3)
grid([("his_look_chest", "his v01 (scaled to 1.0 m)"), ("detv_look_chest", "v08")], "closeup_chest_his_vs_v08.jpg", 2)
grid([("detv_look_back", "v08 back")], "closeup_back.jpg", 1)
for a, b in (("detv_edge", "scene_edge"), ("detv_night", "scene_night"), ("detv_frozen", "scene_frozen"), ("fog_25m", "fog_25m"), ("fog_38m", "fog_38m"),
             ("grilles", "grille_lead_and_alt"), ("core_L", "core_on_pack")):
    post(a + ".png").save(f"{D}/{b}.jpg", quality=90)
for v in ("front", "side"):
    Image.open(f"{R}/proof_{v}_detv.jpg").save(f"{D}/compare_overlay_{v}.jpg", quality=92)
print("COMPOSED", sorted(os.listdir(D)))
