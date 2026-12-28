# ART-CRASH-FIX: turns the faces of every inside-out part of CrashSite_v02 the right way. Nothing moves, nothing is renamed.
#   blender -b --factory-startup -P flip_faces.py          reads ../v02/CrashSite_v02.blend, writes CrashSite_v02.fbx + .blend here
import bpy, bmesh, os
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.open_mainfile(filepath=H+"/../v02/CrashSite_v02.blend"); flipped = []
C = [bpy.data.collections[n] for n in ("Geo", "Points", "Markers")]
for o in bpy.data.collections["Geo"].objects:
    if not o.name.startswith(("HULL_", "BERM_")): continue
    b = bmesh.new(); b.from_mesh(o.data)
    if b.calc_volume(signed=True)*o.matrix_world.determinant() < 0: bmesh.ops.reverse_faces(b, faces=b.faces); b.to_mesh(o.data); flipped.append(o.name)
    b.free()
print("FLIPPED", len(flipped), flipped); bpy.ops.object.select_all(action="DESELECT")
for c in C:
    for o in c.objects: o.hide_set(False); o.select_set(True)
bpy.context.view_layer.objects.active = C[0].objects[0]
bpy.ops.export_scene.fbx(filepath=H+"/CrashSite_v02.fbx", use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=H+"/CrashSite_v02.blend")
