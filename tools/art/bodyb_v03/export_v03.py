# CHAR-COAT-1 export: BodyB_v03.fbx = Armature + Body_B (coat back closed) + Straps_B (own skinned mesh, on with the pack). Round-trip check.
import bpy
D = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB"
bpy.ops.wm.open_mainfile(filepath=D + "/BodyB_v03.blend")
a = bpy.data.objects["Armature"]; keep = (a, bpy.data.objects["Body_B"], bpy.data.objects["Straps_B"])
ref = [(x.name, x.parent.name if x.parent else None) for x in a.data.bones]
for o in bpy.context.view_layer.objects: o.select_set(o in keep)
bpy.context.view_layer.objects.active = a
bpy.ops.export_scene.fbx(filepath=D + "/BodyB_v03.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                         add_leaf_bones=False, mesh_smooth_type="FACE", use_armature_deform_only=False, bake_anim=False, path_mode="COPY", embed_textures=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=D + "/BodyB_v03.fbx")
A = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]; M = [o for o in bpy.data.objects if o.type == "MESH"]
got = [(x.name, x.parent.name if x.parent else None) for x in A.data.bones]
print("CHECK bones", len(got), "same", sorted(got) == sorted(ref), "meshes", [(m.name, len(m.data.vertices), [s.name for s in m.data.materials], len(m.vertex_groups), [md.type for md in m.modifiers]) for m in M])
