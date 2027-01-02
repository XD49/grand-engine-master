# SUIT COLLAR-HEIGHT: export the balaclava with the lowered back hem (balaclava_hem_fit.py) the same way as the MASK-3d/3f handover
# (skinned FBX on the mixamorig armature, rest pose, same FBX options, its texture maps copied). Replaces PL_Balaclava_01.fbx of
# mask3f/handover ONLY if the Lead accepts it; textures, UVs, weights and counts are unchanged, only hem verts moved.
# Run: blender -b <suit blend> -P export_balaclava_ch.py -- <out dir>
import bpy, sys, os, shutil
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT + "/tex", exist_ok=True)
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
o = bpy.data.objects["PL_Balaclava_01"]
bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
bpy.context.view_layer.objects.active = ARM
bpy.ops.export_scene.fbx(filepath=f"{OUT}/PL_Balaclava_01.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                         path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
for nd in o.data.materials[0].node_tree.nodes:
    if nd.type == "TEX_IMAGE" and nd.image:
        src = bpy.path.abspath(nd.image.filepath); shutil.copyfile(src, f"{OUT}/tex/{os.path.basename(src)}")
print("BALACLAVA EXPORTED", OUT, sum(len(p.vertices) - 2 for p in o.data.polygons), "tris", len(o.data.vertices), "verts")
