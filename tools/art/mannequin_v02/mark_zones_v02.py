# MANNEQUIN-2 zones: mark 15 body zones on the joined Mannequin_v02 as material slots (survive the Mixamo round trip)
# plus same-named vertex groups (Blender only). Mesh stays one watertight piece. Then re-export and render a zone still.
# blender -b <v01>/Mannequin_v02.blend --python mark_zones_v02.py -- <out_dir>
import bpy, bmesh, os, sys, math
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1]
sc = bpy.context.scene
body = bpy.data.objects["Mannequin_v02"]
for o in list(sc.objects):                      # drop the review leftovers, keep only the body
    if o is not body: bpy.data.objects.remove(o)

# zone cut heights / widths (metres, on existing edge loops; character faces -Y, its left = +X)
NECK_HALF = 0.085
NECK, WAIST, CROTCH, KNEE, ANKLE = 1.495, 1.03, 0.925, 0.48, 0.139
SHOULDER, ELBOW, WRIST = 0.205, 0.491, 0.738

def zone(c):
    ax, side = abs(c.x), ("_L" if c.x > 0 else "_R")
    if c.z > 1.25 and ax > SHOULDER:
        return ("Hand" if ax > WRIST else "ForeArm" if ax > ELBOW else "UpperArm") + side
    if c.z > NECK and ax < NECK_HALF: return "Head"
    if c.z > WAIST: return "Torso"
    if c.z > CROTCH: return "Hips"
    if c.z > KNEE: return "UpperLeg" + side
    if c.z > ANKLE: return "LowerLeg" + side
    return "Foot" + side

ZONES = ["Head", "Torso", "Hips"] + [z + s for z in ("UpperArm", "ForeArm", "Hand", "UpperLeg", "LowerLeg", "Foot") for s in ("_L", "_R")]
grey = body.data.materials[0]
body.data.materials.clear()
mats = {}
for z in ZONES:
    m = grey.copy(); m.name = "Zone_" + z; body.data.materials.append(m); mats[z] = len(mats)
me = body.data
counts = {z: 0 for z in ZONES}
for p in me.polygons:
    z = zone(p.center); p.material_index = mats[z]; counts[z] += 1
for g in list(body.vertex_groups): body.vertex_groups.remove(g)
for z in ZONES:
    g = body.vertex_groups.new(name="Zone_" + z)
    vs = {v for p in me.polygons if p.material_index == mats[z] for v in p.vertices}
    g.add(list(vs), 1.0, "REPLACE")
print("ZONES", counts)

bpy.ops.object.select_all(action="DESELECT"); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v02_zoned.fbx"), use_selection=True, object_types={"MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                         mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
bpy.ops.wm.obj_export(filepath=os.path.join(OUT, "Mannequin_v02_zoned.obj"), export_selected_objects=True,
                      forward_axis="NEGATIVE_Z", up_axis="Y", export_materials=True, export_uv=True, export_normals=True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v02_zoned.blend"))
with open(os.path.join(OUT, "zones.txt"), "w") as f:
    f.write("Zone material slots (index: name, faces). Same names as vertex groups in the .blend.\n")
    for z in ZONES: f.write(f"{mats[z]}: Zone_{z}, {counts[z]} faces\n")

# coloured zone stills (render only, not saved)
cols = [(0.9, 0.75, 0.1), (0.15, 0.4, 0.85), (0.5, 0.2, 0.7), (0.85, 0.15, 0.15), (0.95, 0.5, 0.1),
        (0.1, 0.6, 0.25), (0.45, 0.85, 0.2), (0.95, 0.9, 0.2), (0.55, 0.45, 0.1), (0.1, 0.65, 0.7), (0.4, 0.85, 0.95),
        (0.8, 0.2, 0.55), (0.95, 0.55, 0.8), (0.25, 0.25, 0.25), (0.6, 0.6, 0.6)]
for z, c in zip(ZONES, cols):
    bpy.data.materials["Zone_" + z].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*c, 1)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x, sc.render.resolution_y = 1200, 1200
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cd.ortho_scale = 2.2
cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
for name, az in (("zones_front", 0), ("zones_back", 180), ("zones_34", 40)):
    a = math.radians(az); cam.location = (10 * math.sin(a), -10 * math.cos(a), 0.95); cam.rotation_euler = (math.radians(90), 0, a)
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
