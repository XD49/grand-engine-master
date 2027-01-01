# BASE-BODY-1 parts 2 + 3: six creator variants in the B under-suit (lineup, heads close-up) and the co-op read from behind.
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python bb1_creator.py -- <out_dir> lineup|heads|behind|behind_coats
import bpy, os, sys, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import importlib, bb1_lib as L; importlib.reload(L)
from mathutils import Vector

args = sys.argv[sys.argv.index("--") + 1:]
OUT = args[0]; VIEW = args[1] if len(args) > 1 else "lineup"
os.makedirs(OUT, exist_ok=True)
arm, body = L.base_objects()
L.pose_relaxed(arm)

SUIT = (0.035, 0.040, 0.046)
SUIT_Z = ["Torso", "Hips", "UpperArm_L", "UpperArm_R", "ForeArm_L", "ForeArm_R", "UpperLeg_L", "UpperLeg_R", "LowerLeg_L", "LowerLeg_R"]
# six rebels: body type, skin tone, hair (style, colour), face marks, co-op colour
REBELS = [
    dict(body=1, tone=(0.60, 0.42, 0.33), hair=("crop", (0.045, 0.032, 0.022)), beard=0.30, marks=None, band=(0.55, 0.16, 0.05), name="rust"),
    dict(body=2, tone=(0.19, 0.105, 0.065), hair=("shaved", None), beard=0.0, marks="burn_neck", band=(0.04, 0.32, 0.33), name="teal"),
    dict(body=1, tone=(0.40, 0.255, 0.16), hair=("shaved", None), beard=0.85, marks="scar", band=(0.62, 0.45, 0.06), name="mustard"),
    dict(body=2, tone=(0.62, 0.44, 0.35), hair=("bun", (0.20, 0.075, 0.03)), beard=0.0, marks="scar", band=(0.20, 0.36, 0.06), name="moss"),
    dict(body=1, tone=(0.11, 0.065, 0.045), hair=("crop", (0.012, 0.010, 0.009)), beard=0.15, marks="burn_face", band=(0.40, 0.035, 0.04), name="oxblood"),
    dict(body=2, tone=(0.50, 0.36, 0.24), hair=("long", (0.010, 0.009, 0.009)), beard=0.0, marks=None, band=(0.10, 0.17, 0.42), name="slate"),
]

def collar(ymax, zmax):
    return lambda c: not (c.y > 1.50 and abs(c.x) < 0.09 and not (c.y < ymax and c.z < zmax))

def make(i, r, loc, coat=False):
    a2, b2 = L.clone_character(arm, body, loc, f"R{i}")
    if r["body"] == 2: L.body_type_2(b2)
    style, hc = r["hair"]
    burn = {"burn_neck": (-0.07, 1.50, 0.02, 0.09), "burn_face": (-0.06, 1.63, 0.11, 0.06)}.get(r["marks"])
    scar = [(1.64, 0.10, 0.16, -0.045), (1.625, 0.11, 0.165, -0.04)] if r["marks"] == "scar" else None
    hair = (hc, 1.715, 1.62) if style == "crop" else (hc, 1.705, 1.60) if style in ("bun", "long") else None
    skin = L.skin_mat(f"R{i}_skin", r["tone"], cold=1.0, soot=0.3, burn=burn, scar=scar,
                      beard=((0.03, 0.024, 0.02) if not hc else tuple(t * 0.8 for t in hc)) + (r["beard"],) if r["beard"] else None,
                      stubble=0.55 if style == "shaved" else 0.0, hair=hair)
    for o in b2.values(): L.set_mat(o, skin)
    if style == "bun":
        L.bun(a2, L.hair_mat(f"R{i}_bun", hc), f"R{i}_bun")
    if style == "long":   # tied back: a short tail at the nape
        L.bun(a2, L.hair_mat(f"R{i}_tail", hc), f"R{i}_tail", p=(0.0, 1.60, -0.075), r=0.030, scale=(0.7, 0.7, 1.9))
    band = r["band"]
    m = L.cloth_mat(f"R{i}_suit", SUIT, holes=0.08, scorch=(0.55, -0.03), wear=0.6,
                    cuts=[("xabs_lt", 0.67, 0.025), ("y_gt", 0.17, 0.03)], band=None if coat else (band, 0.20, 0.30),
                    number=band, sheen=0.45, hole_seed=10 + i * 3)
    L.garment([b2[z] for z in SUIT_Z] + [b2["Head"]], 0.003, m, f"R{i}_suit", keep=collar(1.545, 0.11))
    if coat:   # stand-in for a later garment (crude padded coat) + the band as its own small mesh worn over anything
        cm = L.cloth_mat(f"R{i}_coat", (0.09, 0.075, 0.055), holes=0.0, wear=0.9, cuts=[("xabs_lt", 0.64, 0.01)], sheen=0.1,
                         hole_seed=40 + i)
        L.garment([b2[z] for z in ("Torso", "Hips", "UpperArm_L", "UpperArm_R", "ForeArm_L", "ForeArm_R", "UpperLeg_L", "UpperLeg_R")],
                  0.022, cm, f"R{i}_coat", keep=lambda c: c.y > 0.70)
        bm_ = L.cloth_mat(f"R{i}_bandm", band, wear=0.3, sheen=0.1, hole_seed=60 + i)
        L.garment([b2["UpperArm_L"]], 0.030, bm_, f"R{i}_band_L", keep=lambda c: 0.20 < c.x < 0.31)
        L.garment([b2["UpperArm_R"]], 0.030, bm_, f"R{i}_band_R", keep=lambda c: -0.31 < c.x < -0.20)
    return a2, b2

scene_res = (1920, 1080)
if VIEW.startswith("head"):
    scene_res = (800, 1000)
    make(int(VIEW[4:]), REBELS[int(VIEW[4:])], (0, 0, 0))
elif VIEW == "lineup":
    SP = 0.74
    for i, r in enumerate(REBELS):
        make(i, r, ((i - 2.5) * SP, 0, 0))
elif VIEW in ("behind", "behind_coats"):
    # four players walking away across the snow, seen from the game camera (behind-right, 5 m to the nearest)
    spots = [(0.6, 4.0), (-1.9, 8.5), (2.6, 11.5), (-0.6, 16.0)]
    picks = [0, 1, 3, 4]
    for k, (x, y) in enumerate(spots):
        a2, _ = make(picks[k], REBELS[picks[k]], (x, y, 0), coat=(VIEW == "behind_coats" and k % 2 == 1))
        a2.rotation_euler.z = math.radians([8, -12, 20, -5][k]) + math.pi   # facing away from the camera
arm.hide_render = True
for o in body.values(): o.hide_render = True

gnd = L.snow_scene(scene_res, fog=0.0)
if VIEW.startswith("behind"): L.fog_box(70, 0.012, (0, 10, 0))
gnd.location.z = 0.015
if VIEW == "lineup":
    L.camera((0.0, -6.6, 1.1), (0, 0, 0.9), 50)
elif VIEW.startswith("head"):
    L.camera((-0.95, -0.95, 1.68), (0, 0, 1.6), 85)
else:
    L.camera((1.9, -0.9, 2.05), (0.6, 4.0, 1.25), 40)   # third-person: behind-right, above shoulder height
L.render(os.path.join(OUT, f"creator_{VIEW}.png"))
print("DONE")
