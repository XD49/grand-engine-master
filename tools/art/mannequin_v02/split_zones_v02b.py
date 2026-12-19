# MANNEQUIN-2b: split the Mixamo-rigged Mannequin_v02 into 15 hideable skinned zone meshes on the one frozen armature,
# test five rifle-pack clips for seam gaps, render stills, export Mannequin_v02_zoned.fbx.
# blender -b --factory-startup --python split_zones_v02b.py -- <mixamo_dir> <out_dir>
import bpy, bmesh, os, sys, math
from mathutils import Vector

MIX, OUT = sys.argv[sys.argv.index("--") + 1:][:2]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0
sc = bpy.context.scene
bpy.ops.import_scene.fbx(filepath=os.path.join(MIX, "Mannequin_v02_rigged_tpose.fbx"))
arm = next(o for o in sc.objects if o.type == "ARMATURE")
body = next(o for o in sc.objects if o.type == "MESH")
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
arm.animation_data_clear()
bones_before = [b.name for b in arm.data.bones]

# --- zone rules (same cuts as mark_zones_v02.py; metres in rest pose, faces -Y, character left = +X)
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

# Mixamo's Left bones must sit at +X for the names to agree
lh = arm.matrix_world @ arm.data.bones["mixamorig:LeftHand"].head_local
print("CHECK LeftHand x", round(lh.x, 3))

grey = body.data.materials[0]
body.data.materials.clear()
for z in ZONES:
    m = grey.copy(); m.name = "Zone_" + z; body.data.materials.append(m)
mw = body.matrix_world
for p in body.data.polygons:
    p.material_index = ZONES.index(zone(mw @ p.center))
for p in body.data.polygons: p.use_smooth = False

# separate by material: seam verts are duplicated with identical positions and weights
bpy.ops.object.select_all(action="DESELECT"); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.separate(type="MATERIAL"); bpy.ops.object.mode_set(mode="OBJECT")
zobjs = {}
for o in [o for o in sc.objects if o.type == "MESH"]:
    z = o.data.materials[o.data.polygons[0].material_index].name[5:]
    # keep only its own material slot
    keep = o.data.materials[o.data.polygons[0].material_index]
    o.data.materials.clear(); o.data.materials.append(keep)
    for p in o.data.polygons: p.material_index = 0
    o.name = o.data.name = "Body_" + z; zobjs[z] = o
    for g in list(o.vertex_groups):          # drop groups with no weights in this zone
        if not any(g.index in [x.group for x in v.groups] for v in o.data.vertices): o.vertex_groups.remove(g)
print("ZONE OBJECTS", {z: len(o.data.polygons) for z, o in zobjs.items()})

# seam map: pairs of verts in different zones at the same rest position
pos = {}
for z, o in zobjs.items():
    for v in o.data.vertices:
        pos.setdefault(tuple(round(c, 5) for c in (o.matrix_world @ v.co)), []).append((z, v.index))
seams = [l for l in pos.values() if len({z for z, _ in l}) > 1]
wdiff = 0.0
for l in seams:
    ws = []
    for z, i in l:
        o = zobjs[z]; ws.append({o.vertex_groups[g.group].name: round(g.weight, 4) for g in o.data.vertices[i].groups if g.weight > 1e-4})
    for w in ws[1:]:
        for k in set(w) | set(ws[0]): wdiff = max(wdiff, abs(w.get(k, 0) - ws[0].get(k, 0)))
print(f"SEAM verts {len(seams)}, max weight difference across a seam {wdiff:.5f}")

# --- clip test
CLIPS = ["idle aiming", "run forward", "sprint forward", "walk crouching forward", "jump up"]
acts = {}
for c in CLIPS:
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(MIX, "Rifle_Pack_49", c + ".fbx"))
    new = [o for o in bpy.data.objects if o not in before]
    a = next(o for o in new if o.type == "ARMATURE").animation_data.action
    a.name = c; a.use_fake_user = True; acts[c] = a
    for o in new: bpy.data.objects.remove(o)
arm.animation_data_create()
dg = bpy.context.evaluated_depsgraph_get()
def seam_gap():
    cache = {}
    for z, o in zobjs.items():
        m = o.evaluated_get(dg).to_mesh(); cache[z] = [o.matrix_world @ v.co for v in m.vertices]; o.evaluated_get(dg).to_mesh_clear()
    return max(max((cache[a][i] - cache[b][j]).length for (a, i) in l for (b, j) in l) for l in seams)
report = [f"bones {len(bones_before)} (unchanged), seam vertex sets {len(seams)}, max seam weight difference {wdiff:.5f}"]
for c, a in acts.items():
    arm.animation_data.action = a
    if hasattr(arm.animation_data, "action_slot") and a.slots: arm.animation_data.action_slot = a.slots[0]
    f0, f1 = map(int, a.frame_range); g = 0.0
    for f in range(f0, f1 + 1, 2):
        sc.frame_set(f); dg.update(); g = max(g, seam_gap())
    report.append(f"{c}: frames {f0}-{f1}, max seam gap {g * 1000:.3f} mm")
print("\n".join(report))

# --- stills
cols = [(0.9, 0.75, 0.1), (0.15, 0.4, 0.85), (0.5, 0.2, 0.7), (0.85, 0.15, 0.15), (0.95, 0.5, 0.1),
        (0.1, 0.6, 0.25), (0.45, 0.85, 0.2), (0.95, 0.9, 0.2), (0.55, 0.45, 0.1), (0.1, 0.65, 0.7), (0.4, 0.85, 0.95),
        (0.8, 0.2, 0.55), (0.95, 0.55, 0.8), (0.25, 0.25, 0.25), (0.6, 0.6, 0.6)]
def colour(on):
    for z, c in zip(ZONES, cols):
        bpy.data.materials["Zone_" + z].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*(c if on else (0.42, 0.43, 0.45)), 1)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); sun = bpy.context.object; sun.data.energy = 1.5
bpy.ops.mesh.primitive_plane_add(size=20); fl = bpy.context.object; fl.name = "Review_Floor"
fm = bpy.data.materials.new("floor"); fm.use_nodes = True
fm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.62, 1); fl.data.materials.append(fm)
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x, sc.render.resolution_y = 1100, 1100
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cd.ortho_scale = 2.3
cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, az, cz=0.95, scale=2.3, target=None):
    a = math.radians(az)
    t = target or Vector((0, 0, cz))
    cam.location = (t.x + 10 * math.sin(a), t.y - 10 * math.cos(a), t.z); cam.rotation_euler = (math.radians(90), 0, a); cd.ortho_scale = scale
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
colour(True)
arm.animation_data.action = None
for b in arm.pose.bones: b.matrix_basis.identity()
sc.frame_set(1)
shot("zones_front", 0); shot("zones_back", 180); shot("zones_34", 40)
for z in ("Torso", "UpperArm_L", "UpperArm_R"): zobjs[z].hide_render = True
shot("hide_torso_upperarms_front", 0); shot("hide_torso_upperarms_34", 40)
for z in ("Torso", "UpperArm_L", "UpperArm_R"): zobjs[z].hide_render = False
POSE_F = {"idle aiming": 0.5, "run forward": 0.3, "sprint forward": 0.3, "walk crouching forward": 0.4, "jump up": 0.55}
for c, a in acts.items():
    arm.animation_data.action = a
    if hasattr(arm.animation_data, "action_slot") and a.slots: arm.animation_data.action_slot = a.slots[0]
    f0, f1 = a.frame_range; sc.frame_set(int(f0 + (f1 - f0) * POSE_F[c]))
    hips = arm.matrix_world @ arm.pose.bones["mixamorig:Hips"].head
    t = Vector((hips.x, hips.y, 0.95 if c != "jump up" else hips.z + 0.1))
    shot("pose_" + c.replace(" ", "_") + "_34", 40, target=t); shot("pose_" + c.replace(" ", "_") + "_side", 90, target=t)
    if c == "idle aiming":
        hand = arm.matrix_world @ arm.pose.bones["mixamorig:RightHand"].head
        shot("hands_idle_aiming_close", 40, target=hand, scale=0.7)
        shot("hands_idle_aiming_close_side", 90, target=hand, scale=0.7)
    if c == "walk crouching forward":
        shot("hip_crouch_close_side", 90, target=hips, scale=0.9)
arm.animation_data.action = None
for b in arm.pose.bones: b.matrix_basis.identity()
sc.frame_set(1); colour(False)

with open(os.path.join(OUT, "test_report.txt"), "w") as f: f.write("\n".join(report) + "\n")

# --- export: armature + 15 zone meshes, no animation
for o in list(sc.objects):
    if o not in zobjs.values() and o is not arm: bpy.data.objects.remove(o)
bpy.ops.object.select_all(action="DESELECT")
arm.select_set(True)
for o in zobjs.values(): o.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v02_zoned.fbx"), use_selection=True, object_types={"ARMATURE", "MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False,
                         add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
for a in list(bpy.data.actions): bpy.data.actions.remove(a)        # the clips are Mixamo's; keep them out of our .blend
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v02_zoned.blend"))
assert [b.name for b in arm.data.bones] == bones_before
print("DONE")
