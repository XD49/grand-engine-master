# SUIT-IN-1: PL_UnderHands and PL_BareFeet out of Art's suit blend, each as its own FBX, with the same settings as Art's
# export_suit_wr2.py. Art's handover holds no hands and no feet; these are the meshes in the pictures the director approved.
# Run: blender -b <Suit_ch5.blend> -P export_hands_feet.py -- <out folder>
import bpy, sys
OUT = sys.argv[sys.argv.index("--") + 1]
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
for n in ("PL_UnderHands", "PL_BareFeet"):
    o = bpy.data.objects[n]
    bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
    bpy.context.view_layer.objects.active = ARM
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/{n}.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                             path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
    print("SUIT-IN-1 exported", n, sum(len(p.vertices) - 2 for p in o.data.polygons), "tris")
