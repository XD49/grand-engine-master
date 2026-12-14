# compose the v06 board images. usage: python compose6.py <render dir> <board dir>
import sys, os, subprocess
from PIL import Image, ImageDraw
R, D = sys.argv[1:3]; os.makedirs(D, exist_ok=True)
POST = os.path.join(os.path.dirname(os.path.abspath(__file__)), "post.py")
TMP = os.path.join(R, "_post"); os.makedirs(TMP, exist_ok=True)
def post(src, dst):   # post.py <in_dir> <out_dir> <name>: fog from the _T pass + washed-out grade, same file name
    subprocess.run([sys.executable, "-I", POST, R, TMP, src], check=True, stdout=subprocess.DEVNULL)
    Image.open(f"{TMP}/{src}").convert("RGB").save(f"{D}/{dst}", quality=90)
def lab(im, t, xy=(12, 10)):
    d = ImageDraw.Draw(im); d.rectangle((xy[0] - 6, xy[1] - 4, xy[0] + 8 * len(t), xy[1] + 16), fill=(20, 20, 24)); d.text(xy, t, fill=(240, 240, 240)); return im
def stack(files, out, labels, horiz=False):
    ims = [Image.open(f"{D}/{f}").convert("RGB") for f in files]
    W = sum(i.width for i in ims) if horiz else max(i.width for i in ims); H = max(i.height for i in ims) if horiz else sum(i.height for i in ims)
    c = Image.new("RGB", (W, H), (20, 20, 24)); o = 0
    for i, l in zip(ims, labels):
        c.paste(lab(i, l), (o, 0) if horiz else (0, o)); o += i.width if horiz else i.height
    c.save(f"{D}/{out}", quality=90)
for s in ("his_turn", "detv_turn", "his_look_chest", "detv_look_chest", "detv_look_back", "det_look_back", "detv_edge", "detv_night", "detv_frozen", "fog_25m", "fog_38m", "grilles", "core_A", "detv_mech_shoulder", "detv_mech_hipknee", "detv_mech_door"):
    post(f"{s}.png", f"_{s}.jpg")
stack(["_his_turn.jpg", "_detv_turn.jpg"], "turnaround_his_vs_detailed.jpg", ["DIRECTOR'S MODEL (plain, untouched)", "DETAILED + MECHANICAL (his proportion as a guide)"])
stack(["_his_look_chest.jpg", "_detv_look_chest.jpg"], "closeup_chest_head.jpg", ["his", "detailed"], horiz=True)
stack(["_detv_mech_shoulder.jpg", "_detv_mech_hipknee.jpg", "_detv_mech_door.jpg"], "mech_joints_and_firebox.jpg", ["shoulder trunnion + push rod", "hip bracket, knee clevis, snow foot", "firebox door open (wood in)"], horiz=True)
stack(["_det_look_back.jpg", "_detv_look_back.jpg"], "vent_without_with.jpg", ["without vent stub", "with vent stub"], horiz=True)
for a, b in (("detv_edge", "scene_edge"), ("detv_night", "scene_night"), ("detv_frozen", "scene_frozen"), ("fog_25m", "fog_25m"), ("fog_38m", "fog_38m"), ("grilles", "grille_row"), ("core_A", "core_out_on_pack"), ("detv_look_chest", "closeup_detailed")):
    os.replace(f"{D}/_{a}.jpg", f"{D}/{b}.jpg")
for f in os.listdir(D):
    if f.startswith("_"): os.remove(f"{D}/{f}")
for v in ("front", "side"):
    for m in ("det", "detv"):
        Image.open(f"{R}/proof_{v}_{m}.jpg").save(f"{D}/compare_overlay_{v}_{'with' if m == 'detv' else 'without'}_vent.jpg", quality=92)
print("COMPOSED", sorted(os.listdir(D)))
