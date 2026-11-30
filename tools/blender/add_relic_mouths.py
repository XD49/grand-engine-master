# Adds Mouth_S_1..20 empties to the exported south arm at the pipe ends and re-exports the FBX.
# Pipe ends (read from the director's curve): x = -12..-3 and 3..12 (whole tile columns), y = -14.44, pipe radius 0.4.
# Each empty sits at the centre of the opening floor, +Y pointing out of the square (rigging guide).
# Run: blender -b ArtSource/_RelicReference/RelicArm_S_export.blend --python tools/blender/add_relic_mouths.py -- <out.fbx>
import bpy, sys, math
D = bpy.data; O = D.objects
out = sys.argv[sys.argv.index("--") + 1]
root = O["RelicArm_S"]
for o in [o for o in O if o.name.startswith("Mouth_S_")]: D.objects.remove(o)
xs = list(range(-12, -2)) + list(range(3, 13))
for n, x in enumerate(xs, 1):
    e = D.objects.new(f"Mouth_S_{n}", None)
    e.empty_display_type = "SINGLE_ARROW"; e.empty_display_size = 0.6
    root.users_collection[0].objects.link(e)
    e.location = (x, -14.44, 0.01)
    e.rotation_euler = (0, 0, math.pi)          # local +Y points to world -Y: out of the south side
    e.parent = root
bpy.ops.object.select_all(action="DESELECT")
def sel(o):
    o.select_set(True)
    for c in o.children: sel(c)
sel(root)
bpy.ops.export_scene.fbx(filepath=out, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
    bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)
bpy.ops.wm.save_mainfile()
print("MOUTHS", len(xs), "EXPORTED", out)
