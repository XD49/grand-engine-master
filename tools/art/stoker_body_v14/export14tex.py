# MOB-BODY-2 texture: save the textured v14 rig (wire14.py, 1024 maps) into ArtSource and export the FBX (same settings as export14.py; one baked take 1..101).
# usage: blender -b wired.blend --python export14tex.py -- <out.blend> <out_dir> [fbx name=stoker_G_v14tex.fbx]
import bpy, os, sys
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD = A[0], A[1]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene
sc.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
sc.frame_start, sc.frame_end = 1, 101
bpy.ops.object.select_all(action="DESELECT")
for o in OB:
    if o.type in ("MESH", "EMPTY", "LIGHT") and o.name in bpy.context.view_layer.objects: o.select_set(True)
fbx = os.path.join(OD, A[2] if len(A) > 2 else "stoker_G_v14tex.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"MESH", "EMPTY", "LIGHT"}, apply_scale_options="FBX_SCALE_ALL",
    axis_forward="-Z", axis_up="Y", use_custom_props=True, colors_type="LINEAR", mesh_smooth_type="FACE",
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.0, path_mode="COPY", embed_textures=True)
print("FBX", fbx, os.path.getsize(fbx))
