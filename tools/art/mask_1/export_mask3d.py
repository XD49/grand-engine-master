# MASK-3d HANDOVER export for the Coder (Lead, 2 Jan 2027): the two head-cover parts as FBX, each with the mixamorig armature
# (skinned, rest pose), their texture sets, and a facts file (ids, tris, bones, colour inputs, cover-worn switch).
# Files go on disk only (git holds no fbx/png, 29 Dec rule): <work>/handover/.  No Unity work here.
# Run: blender -b <work>/Mask3d_head_cover.blend -P export_mask3d.py -- <work>
import bpy, sys, os, json, shutil
args = sys.argv[sys.argv.index("--") + 1:]; WK = args[0]; OUT = WK + "/handover"; os.makedirs(OUT + "/tex", exist_ok=True)
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
FACTS = {"armature": ARM.name, "rig": "mixamorig (same as PL_UnderSuit)", "units": "metres, FBX_SCALE_ALL, -Z forward, Y up",
         "cover_worn_switch": "while PL_Balaclava_01 is worn, hide the head mesh PL_UnderHead (renderer off); the collar and body stay",
         "parts": {}}
for name in ("PL_Balaclava_01", "PL_Goggles_01"):
    o = bpy.data.objects[name]
    bpy.ops.object.select_all(action="DESELECT"); o.hide_set(False); o.hide_viewport = False; o.select_set(True); ARM.select_set(True)
    bpy.context.view_layer.objects.active = ARM
    fbx = f"{OUT}/{name}.fbx"
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, use_custom_props=True,
                             path_mode="STRIP", embed_textures=False, mesh_smooth_type="FACE", use_armature_deform_only=True)
    mat = o.data.materials[0]; maps = {}
    for nd in mat.node_tree.nodes:
        if nd.type == "TEX_IMAGE" and nd.image:
            src = bpy.path.abspath(nd.image.filepath); dst = f"{OUT}/tex/{os.path.basename(src)}"; shutil.copyfile(src, dst)
            maps[os.path.basename(src)] = f"{nd.image.size[0]}x{nd.image.size[1]}"
    vg = {g.index: g.name for g in o.vertex_groups}; used = {}
    for v in o.data.vertices:
        for g in v.groups:
            if g.weight > .001: used[vg[g.group]] = used.get(vg[g.group], 0) + 1
    tint = [nd.name for nd in mat.node_tree.nodes if nd.type == "MIX" and nd.blend_type == "MULTIPLY"]
    FACTS["parts"][name] = {"gear_id": o.get("gear_id"), "per_player": bool(o.get("per_player")), "material": mat.name,
                            "tris": sum(len(p.vertices) - 2 for p in o.data.polygons), "verts": len(o.data.vertices),
                            "bones_used (verts)": used, "maps": maps, "tint_node": tint, "fbx": os.path.basename(fbx)}
    print("EXPORTED", fbx, FACTS["parts"][name]["tris"], "tris", used)
json.dump(FACTS, open(f"{OUT}/HANDOVER_facts.json", "w"), indent=1)
print("HANDOVER DONE", OUT)
