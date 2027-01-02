# SHOULDER-PAD export: PL_UnderSuit with the restored pads (material slot 1 = PL_ShoulderPad, own 128 px set, not tinted) and the
# shoulder cloth spike fix. Skinned FBX on the mixamorig armature, rest pose, same FBX options as the other parts. HELD until the Lead releases it.
# Maps: suit = the pre-bake set (handover_ch tex_256 / tex_512: the painted patch is gone), pads = PL_ShoulderPad_A/N/MS/T.
# Run: blender -b Suit_pd4.blend -P export_shoulderpad.py -- <work dir (p17)> <out dir>
import bpy, sys, os, shutil, json
WK, OUT = sys.argv[sys.argv.index("--") + 1:]
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
o = bpy.data.objects["PL_UnderSuit"]; print("MATS", [m.name for m in o.data.materials])
bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True); bpy.context.view_layer.objects.active = ARM
bpy.ops.export_scene.fbx(filepath=f"{OUT}/PL_UnderSuit.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                         path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
for r in ("256", "512"):
    os.makedirs(f"{OUT}/tex_{r}", exist_ok=True)
    for f in os.listdir(f"{WK}/tex_{r}"): shutil.copyfile(f"{WK}/tex_{r}/{f}", f"{OUT}/tex_{r}/{f}")
os.makedirs(f"{OUT}/tex_pad", exist_ok=True)
for f in os.listdir(f"{WK}/pad_tex"): shutil.copyfile(f"{WK}/pad_tex/{f}", f"{OUT}/tex_pad/{f}")
F = json.load(open(WK + "/PAD_facts.json")); tr = sum(len(p.vertices) - 2 for p in o.data.polygons)
F.update({"export_suit_tris": tr, "export_suit_verts": len(o.data.vertices), "materials": [m.name for m in o.data.materials],
          "pad_material": "PL_ShoulderPad: maps tex_pad/PL_ShoulderPad_A (sRGB), _N (OpenGL), _MS (RGB metal 0, A smoothness), _T (black: no tint)",
          "suit_maps": "tex_256 / tex_512 = the pre-bake set (handover_ch): the painted cap patch is gone"})
json.dump(F, open(OUT + "/SHOULDERPAD_facts.json", "w"), indent=1); print("EXPORTED", tr, "tris", len(o.data.vertices), "verts")
