# Level Designer, 2026-12-02: the director-approved grey box v07c as one FBX for the Coder ("final grey box look").
# One south-face module, world-aligned exactly like LD_Trays_Z2_s0.fbx (pivot = engine centre, Y up, south = -Z, east = +X, 1 unit = 1 m).
# Turn it 90 degrees per face with LayoutModels.FaceRot(s), the same as the trays.
# Contents: the trays module v05c (basins, P2 shelf, gutter, stairs in the slot, Pulpit deck IN, rails, COL_ colliders, empties)
#         + the flywheel drive (Drive_*: flywheel, hub, bevels, shaft, bearing, Casting Wheel + axle), visual only.
# Not inside (Art's own files, already in Unity): outline v12, Gasket v07, lever box v02, Inspection Port v01.
# Run: blender -b --factory-startup --python tools/blender/export_ld_engine_greybox_v07c.py
#      (after make_ld_trays_z2_s0.py has saved ArtSource/Environment/Trays/LD_Trays_Z2_s0_v05c.blend)
import bpy, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
TRAYS_BLEND = os.path.join(ROOT, "ArtSource", "Environment", "Trays", "LD_Trays_Z2_s0_v05c.blend")
GB_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_ld_engine_greybox_s0.py")
OUT = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "LD_EngineGB_s0_row73_v07c.fbx")

bpy.ops.wm.open_mainfile(filepath=TRAYS_BLEND)
exp = bpy.data.collections["Export"]
root = bpy.data.objects["Trays_S"]

# the drive from the grey box script (its functions only, not its main())
src = open(GB_SCRIPT, encoding="utf-8").read().rsplit("\nmain()", 1)[0]
ns = {"__file__": GB_SCRIPT, "__name__": "gb_v07c"}
exec(compile(src, GB_SCRIPT, "exec"), ns)
for o in ns["drive"](exp):                       # already in the world-aligned frame (P(a, o, h) = (-a, 23.5 + o, h))
    o.name = o.name[:-2] if o.name.endswith("_S") else o.name
    o.parent = root

root.name = "EngineGB_S"
bpy.ops.object.select_all(action="DESELECT")
for o in exp.objects: o.hide_set(False); o.select_set(True)
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                         bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                         add_leaf_bones=False, bake_anim=False)
print("EXPORTED", OUT, len(exp.objects), "objects")
