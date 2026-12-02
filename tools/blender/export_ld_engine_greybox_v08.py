# Level Designer, 2026-12-02: grey box v08 as one FBX for the Coder = v07c with the trays v06 HOPPERS (director yes).
# One south-face module, world-aligned exactly like v07c (pivot = engine centre, Y up, south = -Z, east = +X, 1 unit = 1 m).
# Turn it 90 degrees per face with LayoutModels.FaceRot(s), the same as the trays.
# Contents: the trays module v06 (twin hoppers + HopperMouth_*/HopperThroat_* empties + COL_Hopper_*, P2 shelf (no gutter since v06b), stairs in
#           the slot, Pulpit deck IN, rails, COL_ colliders, empties) + the flywheel drive (Drive_*), visual only.
#         + the bar mouths (trays v06b): BarMouth_Iron/Any/Copper + BarSpout empties, BarHole_/BarFrame_/BarLip_ Iron|Copper.
# Not inside (Art's own files, already in Unity): outline v12, Gasket v07, lever box v02, Inspection Port v01.
# Run: blender -b --factory-startup --python tools/blender/export_ld_engine_greybox_v08.py
#      (after make_ld_trays_z2_s0_v06.py has saved ArtSource/Environment/Trays/LD_Trays_Z2_s0_v06b.blend)
import bpy, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
TRAYS_BLEND = os.path.join(ROOT, "ArtSource", "Environment", "Trays", "LD_Trays_Z2_s0_v06b.blend")
GB_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_ld_engine_greybox_s0.py")
OUT = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "LD_EngineGB_s0_row73_v08.fbx")
FACE = 23.5

# Bar mouth (Systems' spec, pending): ("BarMouth_<name>", a along the face (east +), o out from the face line, height) -> an empty.
# Mesh parts for the mouth, if the spec needs any, go in BAR_MOUTH_BOXES as (name, a0, a1, o0, o1, z0, z1).
BAR_MOUTH = []          # v08 final: the mouths come from the trays v06b blend; these stay empty (extra parts only)
BAR_MOUTH_BOXES = []

bpy.ops.wm.open_mainfile(filepath=TRAYS_BLEND)
exp = bpy.data.collections["Export"]
root = bpy.data.objects["Trays_S"]

# the drive from the grey box script (its functions only, not its main())
src = open(GB_SCRIPT, encoding="utf-8").read().rsplit("\nmain()", 1)[0]
ns = {"__file__": GB_SCRIPT, "__name__": "gb_v08"}
exec(compile(src, GB_SCRIPT, "exec"), ns)
for o in ns["drive"](exp):                       # already in the world-aligned frame (P(a, o, h) = (-a, 23.5 + o, h))
    o.name = o.name[:-2] if o.name.endswith("_S") else o.name
    o.parent = root

P = ns["P"]                                      # south-face point -> world-aligned frame
for name, a, o, h in BAR_MOUTH:
    e = bpy.data.objects.new(name, None); e.empty_display_type = "SPHERE"; e.empty_display_size = 0.15
    e.location = P(a, o, h); exp.objects.link(e); e.parent = root
for name, a0, a1, o0, o1, z0, z1 in BAR_MOUTH_BOXES:
    xs = sorted((P(a0, 0, 0)[0], P(a1, 0, 0)[0])); ys = sorted((P(0, o0, 0)[1], P(0, o1, 0)[1]))
    me = ns["box_geo"]((xs[0], xs[1], ys[0], ys[1], z0, z1))
    ob = ns["mesh_from"](name, *me, exp, ns["smat"]("M_GB_barmouth", "#C9A227")); ob.parent = root

root.name = "EngineGB_S"
bpy.ops.object.select_all(action="DESELECT")
for o in exp.objects: o.hide_set(False); o.select_set(True)
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                         bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                         add_leaf_bones=False, bake_anim=False)
names = sorted(o.name for o in exp.objects)
print("EXPORTED", OUT, len(names), "objects;", sum(n.startswith("HopperMouth_") for n in names), "mouths,",
      sum(n.startswith("HopperThroat_") for n in names), "throats,", sum(n.startswith("COL_Hopper_") for n in names), "hopper colliders,",
      sum(n.startswith("BarMouth_") for n in names), "bar mouths,", int("BarSpout" in names), "spout")
