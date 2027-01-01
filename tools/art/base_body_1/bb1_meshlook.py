# BASE-BODY-1 mesh check: grey close-ups of the hip/leg joint and the shoulder, shaded as the game shades it.
# blender -b <blend> --python bb1_meshlook.py -- <out.png> [pose]
import bpy, os, sys, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import importlib, bb1_lib as L; importlib.reload(L)
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; POSE = a[1] if len(a) > 1 else "relaxed"
arm, body = L.base_objects()
grey = L.flat_mat("grey", (0.45, 0.45, 0.45), 0.7)
L.pose_relaxed(arm)
if POSE == "stride":
    L.aim(arm, "mixamorig:LeftUpLeg", (0.05, -0.55, -1)); L.aim(arm, "mixamorig:RightUpLeg", (-0.05, 0.45, -1))
    L.aim(arm, "mixamorig:LeftArm", (0.2, -0.85, -0.3)); L.aim(arm, "mixamorig:RightArm", (-0.9, 0, 0.3))
# 4 clones: front 3/4, side, back, back 3/4 arm raised
views = [((-1.5, 0, 0), 0), ((-0.5, 0, 0), math.pi / 2), ((0.5, 0, 0), math.pi), ((1.5, 0, 0), math.pi * 0.78)]
for i, (loc, rz) in enumerate(views):
    c, b = L.clone_character(arm, body, loc, f"v{i}")
    c.rotation_euler.z += rz + 0.45 * (i == 0)
    for o in b.values(): o.data.materials.clear(); o.data.materials.append(grey)
arm.hide_render = True
for o in body.values(): o.hide_render = True
L.snow_scene((2400, 1250))
L.camera((0.0, -4.6, 1.05), (0.0, 0, 0.98), 42)
L.render(OUT)
print("DONE")
