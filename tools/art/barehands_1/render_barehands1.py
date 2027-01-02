# BAREHANDS-1 renders (Eevee): hands open (back / palm), fist (back / palm), on the rifle from the game camera (wide + close), wrist seam
# close-ups (rest + aiming, both sides), gloves worn for comparison. The rifle is a grey stand-in box like the game's placeholder.
# Run: blender -b Suit_bh1.blend -P render_barehands1.py -- <out dir>
import bpy, math, os, sys
from mathutils import Vector as V, Matrix
sys.path.insert(0, "D:/Game Dev/Dopamine Factory/tools/art/body_2k_1")
import hand_mh
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; ARM = bpy.data.objects["Armature"]; O = bpy.data.objects
for n in ("PL_Gloves_01", "PL_UnderHead", "BodyOwn_v01"): O[n].hide_render = True
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"
sc.world = bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (.62, .65, .70, 1); sc.world.node_tree.nodes["Background"].inputs[1].default_value = .9
sun = O.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3.2; sun.data.angle = .2; sun.rotation_euler = (math.radians(50), 0, math.radians(-35)); sc.collection.objects.link(sun)
# suit a plain warm brown like the game's current suit colour (the suit texture set is not the subject here)
for ob in (O["PL_UnderSuit"],):
    for m in ob.data.materials:
        b = next((n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
        if b and not b.inputs["Base Color"].is_linked: b.inputs["Base Color"].default_value = (.23, .11, .06, 1)
cam = O.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
def look(loc, tgt, lens=None, osz=None, rx=600, ry=600, name="x"):
    cam.location = V(loc); cam.rotation_euler = (V(tgt) - V(loc)).to_track_quat("-Z", "Y").to_euler()
    if osz: cam.data.type = "ORTHO"; cam.data.ortho_scale = osz
    else: cam.data.type = "PERSP"; cam.data.lens = lens
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def rest():
    if ARM.animation_data: ARM.animation_data.action = None
    hand_mh.reset_pose(ARM)
J = lambda b: ARM.matrix_world @ ARM.pose.bones["mixamorig:" + b].head
def hands(tag):
    for s in ("Left", "Right"):
        W = J(s + "Hand"); K = J(s + "HandIndex2"); c = W + (K - W) * .9
        look(c + V((0, 0, .6)), c, osz=.24, name=f"{tag}_{s}_back"); look(c + V((0, 0, -.6)), c, osz=.24, name=f"{tag}_{s}_palm")
        look(c + V((0, -.6, .05)), c, osz=.24, name=f"{tag}_{s}_front")
def wrist(tag):                                                                  # seam close-ups round the forearm at the sleeve end, 4 sides, gloves hidden
    for s in ("Left", "Right"):
        W = J(s + "Hand"); F = (W - J(s + "ForeArm")).normalized(); C = W - F * .035; up = V((0, 0, 1)); sd = F.cross(up).normalized(); up = sd.cross(F).normalized()
        for k, a in enumerate((0, 90, 180, 270)):
            d = (up * math.cos(math.radians(a)) + sd * math.sin(math.radians(a))).normalized(); look(C + d, C, osz=.13, rx=400, ry=400, name=f"wrist_{tag}_{s}_{k}")
rest(); hands("open"); wrist("rest")
O["PL_Gloves_01"].hide_render = False; O["PL_BareHands"].hide_render = True
W = J("LeftHand"); c = W + (J("LeftHandIndex2") - W) * .9; look(c + V((0, 0, .6)), c, osz=.24, name="gloves_Left_back"); look(c + V((0, -.6, .05)), c, osz=.24, name="gloves_Left_front")
O["PL_Gloves_01"].hide_render = True; O["PL_BareHands"].hide_render = False
def curl(s, f, th):                                                           # local +X curls into the palm on this rig (probed; hand_mh.grip bends backwards here)
    for b, d in zip(("HandIndex1", "HandIndex2", "HandIndex3", "HandIndex4", "HandThumb2", "HandThumb3", "HandThumb4"), f + th):
        pb = ARM.pose.bones[f"mixamorig:{s}{b}"]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (math.radians(d), 0, 0)
    bpy.context.view_layer.update()
for s in ("Left", "Right"): curl(s, (5, 70, 80, 45), (35, 25, 25))                 # 250 deg folded the tips back; a real fist is ~195 on this shared chain
hands("fist")
# ---- rifle hold
ROOT = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49/"
old = set(O); bpy.ops.import_scene.fbx(filepath=ROOT + "idle aiming.fbx"); new = [o for o in O if o not in old]
act = next(o for o in new if o.type == "ARMATURE").animation_data.action
for o in new: O.remove(o)
for ly in getattr(act, "layers", []):
    for st in ly.strips:
        for cb in st.channelbags:
            for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale") or "HandIndex" in fc.data_path or "HandThumb" in fc.data_path]: cb.fcurves.remove(fc)
rest(); ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]; r0, r1 = act.frame_range; sc.frame_set(int(r0 + (r1 - r0) * .3)); bpy.context.view_layer.update()
curl("Right", (10, 70, 75, 45), (30, 25, 25)); curl("Left", (5, 50, 50, 30), (25, 20, 20))
def palm(s):                                                                    # palm centre: 3/4 to the knuckles, 25 mm off the palm (rest palm faces -z)
    pb = ARM.pose.bones[f"mixamorig:{s}Hand"]; R3 = (ARM.matrix_world.to_3x3() @ pb.matrix.to_3x3() @ pb.bone.matrix_local.to_3x3().inverted() @ ARM.matrix_world.to_3x3().inverted())
    return J(s + "Hand") + (J(s + "HandIndex2") - J(s + "Hand")) * .75 + (R3 @ V((0, 0, -1))).normalized() * .025
rg, lg = palm("Right"), palm("Left")
pbR = ARM.pose.bones["mixamorig:RightHandIndex2"]; ax = (ARM.matrix_world.to_3x3() @ pbR.matrix.to_3x3() @ V((1, 0, 0))).normalized()   # the grip hole's axis = the curl axis
if ax.dot(lg - rg) < 0: ax = -ax
rg = rg + (J("RightHandIndex3") - J("RightHand")).normalized() * .0                      # grip point stays at the palm centre
off = (lg - rg) - ax * (lg - rg).dot(ax); print("RIFLE left palm off the grip axis mm", round(off.length * 1000), "hands apart mm", round((lg - rg).length * 1000))
bx = O.new("rifle", bpy.data.meshes.new("rifle")); sc.collection.objects.link(bx)
import bmesh
bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bm.to_mesh(bx.data); bm.free()
ln = max(.25, (lg - rg).dot(ax)) + .55; up = V((0, 0, 1)); sd = ax.cross(up).normalized(); up = sd.cross(ax).normalized()
bx.matrix_world = Matrix.Translation(rg + ax * (ln / 2 - .2)) @ Matrix((sd, ax, up)).transposed().to_4x4() @ Matrix.Diagonal((.035, ln, .075, 1))
mt = bpy.data.materials.new("grey"); mt.use_nodes = True; mt.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.55, .55, .55, 1); bx.data.materials.append(mt)
# the game camera: over the right shoulder, behind and above (matches the current in-game aiming view), plus a closer crop
hd = J("Head"); fw = V((0, -1, 0))
look(hd + V((-.55, 1.55, .35)), hd + fw * 3 + V((0, 0, -.25)), lens=32, rx=960, ry=540, name="rifle_game")
look(hd + V((-.45, .95, .25)), (rg + lg) / 2, lens=40, rx=960, ry=540, name="rifle_game_close")
look((rg + lg) / 2 + V((-.5, -.35, .25)), (rg + lg) / 2, osz=.5, rx=800, ry=600, name="rifle_side")
look((rg + lg) / 2 + V((.2, -.6, .1)), (rg + lg) / 2, osz=.5, rx=800, ry=600, name="rifle_front")
for s in ("Right", "Left"):
    c = J(s + "Hand") + (J(s + "HandIndex2") - J(s + "Hand")) * .8
    look(hd + V((-.45, .95, .25)) + (c - hd) * .75, c, lens=50, rx=600, ry=600, name=f"rifle_{s}_game")
O["rifle"].hide_render = True; wrist("aim")
print("RENDER DONE")
