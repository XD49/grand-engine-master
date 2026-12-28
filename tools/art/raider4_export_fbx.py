# Raider4: export the model parts (collection "Raider4", no camera, no scale dummy) as FBX for Unity.
import bpy, sys
out = sys.argv[sys.argv.index("--")+1]
bpy.ops.object.select_all(action='DESELECT')
n = 0
for o in bpy.data.collections["Raider4"].all_objects:
    if o.type == 'MESH' and not o.name.startswith("Scale_"):
        o.select_set(True); n += 1
print("EXPORT", n)
bpy.ops.export_scene.fbx(filepath=out, use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y', bake_space_transform=False, use_custom_props=True, mesh_smooth_type='FACE')
