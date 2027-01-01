# BASE-BODY-1 part 1: the three unclothed-state concepts (A underwear, B rebel under-suit, C drop-uniform remains).
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python bb1_states.py -- <out_dir> <view>
# view: front | back (all three, A B C left to right) | A_front, B_back ... (one figure, close, for the sheets)
import bpy, os, sys, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import importlib, bb1_lib as L; importlib.reload(L)

args = sys.argv[sys.argv.index("--") + 1:]
OUT = args[0]; VIEW = args[1] if len(args) > 1 else "front"
os.makedirs(OUT, exist_ok=True)
arm, body = L.base_objects()
L.pose_relaxed(arm)

TONE = (0.55, 0.36, 0.27)
SUIT = (0.035, 0.040, 0.046)        # charcoal flight-crew base layer
OLIVE = (0.075, 0.075, 0.045)       # drop uniform
BAND = (0.55, 0.16, 0.05)           # rebel rust band / back bars
SUIT_Z = ["Torso", "Hips", "UpperArm_L", "UpperArm_R", "ForeArm_L", "ForeArm_R", "UpperLeg_L", "UpperLeg_R", "LowerLeg_L", "LowerLeg_R"]

def collar(ymax, zmax):
    """keep rule for a suit that includes the head zone: only a collar up the neck survives."""
    return lambda c: not (c.y > 1.50 and abs(c.x) < 0.09 and not (c.y < ymax and c.z < zmax))

def dress(tag, b2, state):
    skin = L.skin_mat(f"{tag}_skin", TONE, cold=1.0, soot=0.35, beard=(0.05, 0.04, 0.035, 0.25),
                      hair=((0.035, 0.028, 0.022), 1.715, 1.62))
    for z, o in b2.items(): L.set_mat(o, skin)
    if state == "A":     # plain issue briefs, grey cotton, grimy; nothing else
        m = L.cloth_mat(f"{tag}_briefs", (0.40, 0.38, 0.34), wear=0.5, cuts=[("y_gt", 0.80, 0.004)], sheen=0.2, hole_seed=1)
        L.garment([b2[z] for z in ("Hips", "UpperLeg_L", "UpperLeg_R")], 0.004, m, f"{tag}_briefs", keep=lambda c: c.y > 0.76)
    elif state == "B":   # thin flight-crew base layer: torn, scorched, sleeves ragged at the wrist, legs above the ankle
        m = L.cloth_mat(f"{tag}_suit", SUIT, holes=0.10, scorch=(0.75, -0.02), wear=0.6,
                        cuts=[("xabs_lt", 0.67, 0.025), ("y_gt", 0.17, 0.03)], band=(BAND, 0.20, 0.30), number=BAND,
                        sheen=0.45, hole_seed=2)
        L.garment([b2[z] for z in SUIT_Z] + [b2["Head"]], 0.003, m, f"{tag}_suit", keep=collar(1.545, 0.11))
    elif state == "C":   # drop-uniform remains: burnt, right sleeve gone, harness, barefoot
        under = L.cloth_mat(f"{tag}_under", SUIT, wear=0.5, cuts=[("xabs_lt", 0.67, 0.025)], sheen=0.4, hole_seed=4)
        L.garment([b2[z] for z in ("Torso", "UpperArm_L", "ForeArm_L")], 0.003, under, f"{tag}_under")
        m = L.cloth_mat(f"{tag}_unif", OLIVE, holes=0.10, scorch=(1.0, 0.02, -0.9), wear=0.9,
                        cuts=[("x_gt", -0.235, 0.02), ("y_gt", 0.19, 0.035)], straps=True, pockets=True,
                        band=(BAND, 0.20, 0.30), sheen=0.15, hole_seed=3)
        L.garment([b2[z] for z in SUIT_Z if z != "ForeArm_R"] + [b2["Head"]], 0.007, m, f"{tag}_unif", keep=collar(1.55, 0.10))

if __name__ == "__main__":
    SP = 1.15
    single = "_" in VIEW
    for i, st in enumerate("ABC"):
        if single and st != VIEW[0]: continue
        x = 0.0 if single else (i - 1) * SP * (1 if VIEW == "front" else -1)
        a2, b2 = L.clone_character(arm, body, (x, 0, 0), st)
        dress(st, b2, st)
    arm.hide_render = True
    for o in body.values(): o.hide_render = True
    gnd = L.snow_scene((1920, 1080) if not single else (1080, 1350))
    gnd.location.z = 0.015
    back = VIEW.endswith("back")
    if single: L.camera((0.0, 3.4 if back else -3.4, 1.0), (0, 0, 0.93), 50)
    else: L.camera((0.0, 5.6 if back else -5.6, 1.15), (0, 0, 0.92), 50)
    L.render(os.path.join(OUT, f"states_{VIEW}.png"))
    print("DONE")
