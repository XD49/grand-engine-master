# BAREHANDS-1: export PL_BareHands (body part, no gear id, like PL_BareFeet), PL_Gloves_01 (was PL_UnderHands: same mesh, weights and maps;
# material + maps renamed PL_Gloves_01; gear_id HANDS.GLOVES.KNIT_01, slot HANDS) and PL_UnderSuit (handover_sc + the cuff lift: 2 left-cuff
# verts moved out, max 4.6 mm). Skinned FBX on the mixamorig armature, rest pose, same FBX options as the other parts. HELD until the Lead releases it.
# Run: blender -b Suit_bh1.blend -P export_barehands1.py -- <work dir> <out dir>
import bpy, sys, os, shutil, json
WK, OUT = sys.argv[sys.argv.index("--") + 1:]; os.makedirs(OUT + "/tex", exist_ok=True)
US6 = "D:/Game Dev/art-out/body-own-1/us6/tex"
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
g = bpy.data.objects["PL_Gloves_01"]; gm = g.data.materials[0]; gm.name = "PL_Gloves_01"
def exp(o):
    bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
    bpy.context.view_layer.objects.active = ARM
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/{o.name}.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                             path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
    print("EXPORTED", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), "tris", len(o.data.vertices), "verts")
for n in ("PL_BareHands", "PL_Gloves_01", "PL_UnderSuit"): exp(bpy.data.objects[n])
for k in ("A", "N", "MS", "T"):
    shutil.copyfile(f"{WK}/tex/PL_BareHands_{k}.png", f"{OUT}/tex/PL_BareHands_{k}.png")
    shutil.copyfile(f"{US6}/PL_UnderHands_{k}.png", f"{OUT}/tex/PL_Gloves_01_{k}.png")               # same pixels, lasting name
F = json.load(open(WK + "/BAREHANDS_facts.json"))
F["suit"] = "PL_UnderSuit = handover_sc + cuff lift (2 left-cuff verts pushed out over the skin, max 4.6 mm); maps unchanged: use handover_sc tex_256/tex_512"
F["gloves"]["maps"] = "PL_Gloves_01_A/N/MS/T = the old PL_UnderHands_A/N/MS/T pixels, renamed; material renamed PL_UnderHands -> PL_Gloves_01"
json.dump(F, open(OUT + "/BAREHANDS_facts.json", "w"), indent=1); print("DONE")
