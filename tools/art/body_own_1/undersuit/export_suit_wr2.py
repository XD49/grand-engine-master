# SUIT + ZIPPER HANDOVER for the Coder (after WRINKLE-2, Lead 2 Jan 2027): PL_UnderSuit (cloth-run fold bake, silhouette loops, zip tube
# up the collar front with slider + pull tab, collar-front Head weight moved to the chest) as FBX with the mixamorig armature, skinned,
# rest pose; both texture sets (256 recommended, 512 spare), the tiling weave detail normal, a facts file. Disk only (no fbx/png in git).
# Run: blender -b <Suit_wr2_zip_cw0.blend> -P export_suit_wr2.py -- <out folder> <tex dir stem, e.g. .../p11/tex> <weave png>
import bpy, sys, os, json, shutil
OUT, TEX, WEAVE = sys.argv[sys.argv.index("--") + 1:][:3]
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
o = bpy.data.objects["PL_UnderSuit"]
bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
bpy.context.view_layer.objects.active = ARM
os.makedirs(OUT, exist_ok=True); fbx = OUT + "/PL_UnderSuit.fbx"
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                         path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
maps = {}
for r in ("256", "512"):
    d = f"{OUT}/tex_{r}"; os.makedirs(d, exist_ok=True)
    for m in ("A", "N", "MS", "T"):
        shutil.copyfile(f"{TEX}_{r}/PL_UnderSuit_{m}.png", f"{d}/PL_UnderSuit_{m}.png")
    maps[r] = ["PL_UnderSuit_A (albedo, sRGB)", "PL_UnderSuit_N (tangent normal, OpenGL / Unity)", "PL_UnderSuit_MS (RGB metal, A smoothness)", "PL_UnderSuit_T (tint mask, linear)"]
shutil.copyfile(WEAVE, OUT + "/PL_SuitWeave_DN.png")
vg = {g.index: g.name for g in o.vertex_groups}; used = {}
for v in o.data.vertices:
    for g in v.groups:
        if g.weight > .001: used[vg[g.group]] = used.get(vg[g.group], 0) + 1
F = {"object": "PL_UnderSuit", "armature": ARM.name, "rig": "mixamorig", "units": "metres, FBX_SCALE_ALL, -Z forward, Y up",
     "tris": sum(len(p.vertices) - 2 for p in o.data.polygons), "verts": len(o.data.vertices), "bones_used (verts)": used,
     "textures": {"recommended": "tex_256", "spare": "tex_512", "maps": maps["256"]},
     "detail_normal": {"file": "PL_SuitWeave_DN.png", "tiling": 49.2, "strength": .25, "note": "URP Lit detail normal, UV0; plain weave, no direction"},
     "tint": "albedo x (suit colour x 2) where the T mask is white (MULTIPLY); dirt and frost already lower T, so they stay in any colour",
     "per_player": True}
json.dump(F, open(OUT + "/HANDOVER_facts.json", "w"), indent=1)
print("SUIT HANDOVER", fbx, F["tris"], "tris")
