"""Re-render the 4 s1 views of the cleaned Knocker (PH_KnockerA_prod_clean_v01.blend) with the object really turned to +X.
Why: knocker_prod_cleanup_v01.py set rotation_euler, but the glTF import left rotation_mode = QUATERNION, so the turn was ignored
and its renders came out 90 deg off (moved to renders/_wrong_rot/). The saved mesh itself is unturned (front = Blender -Y), as intended.
Run: blender.exe -b reports/art/tripo/prod-v01/PH_KnockerA_prod_clean_v01.blend --python reports/art/tripo/prod-v01/knocker_prod_render4_v01.py
Writes (refuses to overwrite): prod-v01/renders/KnA_prod_clean_v01r_{front,side,back,threeq}.png. Never saves the .blend.
"""
import bpy, os, sys, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); RDIR = os.path.join(HERE, "renders")
outs = {v: os.path.join(RDIR, "KnA_prod_clean_v01r_%s.png" % v) for v in ("front", "side", "back", "threeq")}
if any(os.path.exists(p) for p in outs.values()): sys.exit("exists: never overwrite, bump the version")
sc = bpy.context.scene
K = bpy.data.objects["KnockerA_prod"]; K.rotation_mode = "XYZ"; K.rotation_euler = (0, 0, math.radians(90))
LO = bpy.data.objects.get("SlitLightProd")
if LO:  # it was saved at the unturned slit (-Y side): turn it with the object
    p = LO.location.copy(); LO.location = Vector((-p.y, p.x, p.z)) + Vector((0.25, 0, 0))
MASTER_AT = {"front": (0.0, 2.9, 0), "side": (2.0, 0.0, 0), "back": (0.0, 3.1, 0), "threeq": (1.6, 2.6, 0)}
VIEWS = {"front": (1, 0), "side": (0, 1), "back": (-1, 0), "threeq": (1, -0.8)}
Ms = bpy.data.objects.get("Master")
for nm, dv in VIEWS.items():
    if Ms: Ms.location = MASTER_AT[nm]; Ms.rotation_euler = (0, 0, math.atan2(dv[1], dv[0]))
    sc.camera = bpy.data.objects["C_" + nm]; sc.render.filepath = outs[nm]
    bpy.ops.render.render(write_still=True); print("WROTE", outs[nm])
