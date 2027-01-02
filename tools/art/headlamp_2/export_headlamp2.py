# HEADLAMP-2 (one size per run: HeadLamp_v02_L1.5 or _L2): export PL_HeadLamp_01 like the MASK-3d/3f parts (skinned FBX on the mixamorig armature, rest pose, same FBX options),
# copy its 128 px maps and the facts json (beam origin/direction in head-bone space, ids, counts). HELD until the Lead releases it.
# Run: blender -b HeadLamp_v0X_L<s>.blend -P export_headlamp2.py -- <work dir> <out dir> <s> [facts tag, e.g. _v03]
import bpy, sys, os, shutil
A = sys.argv[sys.argv.index("--") + 1:]; WK, OUT, LS = A[:3]; FT = A[3] if len(A) > 3 else ""; os.makedirs(OUT + "/tex", exist_ok=True)
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
o = bpy.data.objects["PL_HeadLamp_01"]
bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
bpy.context.view_layer.objects.active = ARM
bpy.ops.export_scene.fbx(filepath=f"{OUT}/PL_HeadLamp_01.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                         path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
TD = WK + f"/tex{FT}_L{LS}" if FT and os.path.isdir(WK + f"/tex{FT}_L{LS}") else WK + "/tex"   # versioned maps (tex_v05_L2) win over the shared v02/v03 set
print("TEXDIR", TD)
for f in os.listdir(TD):
    if f.startswith("PL_HeadLamp_01"): shutil.copyfile(f"{TD}/{f}", f"{OUT}/tex/{f}")
shutil.copyfile(WK + f"/HEADLAMP_facts{FT}_L{LS}.json", OUT + "/HEADLAMP_facts.json")
print("LAMPMATS", [m.name for m in o.data.materials]); print("LAMP EXPORTED", OUT, sum(len(p.vertices) - 2 for p in o.data.polygons), "tris", len(o.data.vertices), "verts")
