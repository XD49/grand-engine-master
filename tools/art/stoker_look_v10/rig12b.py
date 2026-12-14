# MOB-RIG-3: Stoker v12b = v12 rig with
#  - feed pose (frame 61): the held stick re-aimed so its far end sits in the open basket (as on director's board v02); key on the stick only.
#  - ember light emberL_G moved from the torso onto core_drum, inside the basket; its power driven by the c12_embers "heat" value (2.5 W x heat).
#  - the drum's grille-ring glow (c6seg1.0, c6hot1.0) also driven by heat, so a cold core shows no glow anywhere.
#  - FBX export (meshes, pivots, light, baked object animation 1..81, textures embedded).
# usage: blender -b stoker_G_v12_rig.blend --python rig12b.py -- <out.blend> <out_dir>
import bpy, math, sys, os
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD = A[0], A[1]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene
def upd(): bpy.context.view_layer.update()
D = OB["core_drum"]; ST = OB["stick"]; EM = bpy.data.materials["c12_embers"]
CX, YC = -0.124, 0.039                                                    # basket centre, drum local
# ---- feed pose
sc.frame_set(61); upd()
ys = [v.co.y for v in ST.data.vertices]; y_lo, y_hi = min(ys), max(ys)
MW = ST.matrix_world; e_lo, e_hi = MW @ Vector((0, y_lo, 0)), MW @ Vector((0, y_hi, 0))
fa = OB["finger_a1_L"].matrix_world.translation
grip, far_local = (e_lo, y_hi) if (e_lo - fa).length < (e_hi - fa).length else (e_hi, y_lo)
tgt = D.matrix_world @ Vector((CX, YC, -0.02))
d = (tgt - fa).normalized(); ax = Vector((0, 1 if far_local > 0 else -1, 0))
q = ax.rotation_difference(d); Mn = q.to_matrix().to_4x4(); Mn.translation = tgt - (q @ Vector((0, far_local, 0)))
ST.matrix_world = Mn; upd()
ST.keyframe_insert("rotation_quaternion", frame=61); ST.keyframe_insert("location", frame=61)
sc.frame_set(60); sc.frame_set(61); upd()
tip = ST.matrix_world @ Vector((0, far_local, 0)); g2 = ST.matrix_world @ Vector((0, y_lo if far_local == y_hi else y_hi, 0))
print("FEED tip to basket centre", round((tip - tgt).length, 4), "grip end to finger", round((g2 - fa).length, 4))
# ---- heat driver helper
def heat_driver(id_, path, k, idx=-1):
    fc = id_.driver_add(path, idx) if idx >= 0 else id_.driver_add(path)
    dr = fc.driver; dr.type = "SCRIPTED"; v = dr.variables.new(); v.name = "heat"; v.type = "SINGLE_PROP"
    v.targets[0].id_type = "MATERIAL"; v.targets[0].id = EM; v.targets[0].data_path = 'node_tree.nodes["heat"].outputs[0].default_value'
    dr.expression = f"{k} * max(heat, 0)"
# ---- ember light onto the drum
L = OB["emberL_G"]; sc.frame_set(1); upd()
L.parent = D; L.matrix_parent_inverse = Matrix(); L.location = (CX, YC, 0.0)
L["note"] = "ember light inside the basket; power = 2.5 W x heat (driver on c12_embers heat). Empty or cold basket: heat 0 = no light."
heat_driver(L.data, "energy", 2.5)
for n in ("c6seg1.0", "c6hot1.0"):
    m = bpy.data.materials[n]; b = [x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED"][0]
    k = round(b.inputs["Emission Strength"].default_value, 4)
    heat_driver(b.inputs["Emission Strength"], "default_value", k); print("RING", n, k)
upd()
for hv in (1.0, 0.0):
    EM.node_tree.nodes["heat"].outputs[0].default_value = hv; sc.frame_set(1); upd()
    print("HEAT", hv, "light W", round(L.data.energy, 3))
EM.node_tree.nodes["heat"].outputs[0].default_value = 1.0; sc.frame_set(1); upd()
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
# ---- FBX
sc.frame_start, sc.frame_end = 1, 81
bpy.ops.object.select_all(action="DESELECT")
for o in OB:
    if o.type in ("MESH", "EMPTY", "LIGHT") and o.name in bpy.context.view_layer.objects: o.select_set(True)
fbx = os.path.join(OD, "stoker_G_v12b.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"MESH", "EMPTY", "LIGHT"}, apply_scale_options="FBX_SCALE_ALL",
    axis_forward="-Z", axis_up="Y", use_custom_props=True, colors_type="LINEAR", mesh_smooth_type="FACE",
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.0, path_mode="COPY", embed_textures=True)
print("FBX", fbx, os.path.getsize(fbx))
