# MANNEQUIN-3b: Mixamo-rigged Mannequin_v03 -> finger/thumb loops moved onto Mixamo's finger joints + rigid per-segment
# finger weights (bones untouched), split into 15 hideable skinned zones on the frozen armature, 5-clip seam test,
# rifle-proxy stills. blender -b --factory-startup --python split_zones_v03b.py -- <mixamo_dir> <out_dir>
import bpy, os, sys, math
from mathutils import Vector, Matrix

MIX, OUT = sys.argv[sys.argv.index("--") + 1:][:2]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0
sc = bpy.context.scene
bpy.ops.import_scene.fbx(filepath=os.path.join(MIX, "Mannequin_v03_rigged_tpose.fbx"))
arm = next(o for o in sc.objects if o.type == "ARMATURE")
body = next(o for o in sc.objects if o.type == "MESH")
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
arm.animation_data_clear()
bones_before = [(b.name, tuple(round(c, 6) for c in b.head_local), tuple(round(c, 6) for c in b.tail_local)) for b in arm.data.bones]
ZONES = ["Head", "Torso", "Hips"] + [z + s for z in ("UpperArm", "ForeArm", "Hand", "UpperLeg", "LowerLeg", "Foot") for s in ("_L", "_R")]
mats = [m.name for m in body.data.materials]
assert sorted(mats) == sorted("Zone_" + z for z in ZONES), mats
REPORT = ["Mixamo kept the 15 zone material slots: yes"]

# ---------------------------------------------------------------- finger block + thumb: loops onto joints, rigid weights
mw = body.matrix_world; mwi = mw.inverted()
V = body.data.vertices
def W(i): return mw @ V[i].co
def setW(i, p): V[i].co = mwi @ p
def head(n): return arm.matrix_world @ arm.data.bones["mixamorig:" + n].head_local
def vg(n):
    n = "mixamorig:" + n
    return body.vertex_groups.get(n) or body.vertex_groups.new(name=n)
def assign(i, pairs):
    for g in body.vertex_groups:
        g.remove([i])
    for n, w in pairs: vg(n).add([i], w, "REPLACE")
JT = 0.006   # a vertex within 6 mm of a joint is a joint-loop vertex: 50/50 between the two bones
def chain_weights(t, joints, bones):
    for k, j in enumerate(joints):
        if abs(t - j) < JT: return [(bones[k], 0.5), (bones[k + 1], 0.5)]
    return [(bones[sum(1 for j in joints if t > j)], 1.0)]
hand_mat = {s: mats.index("Zone_Hand_" + ("L" if s > 0 else "R")) for s in (1, -1)}
for s, side in ((1, "Left"), (-1, "Right")):
    hf = [p for p in body.data.polygons if p.material_index == hand_mat[s]]
    hv = {i for p in hf for i in p.vertices}
    other = {i for p in body.data.polygons if p.material_index != hand_mat[s] for i in p.vertices}
    ring = [W(i) for i in hv & other]; wc = sum(ring, Vector()) / len(ring)
    el = [W(v.index) for v in V if abs(s * W(v.index).x - 0.4908) < 0.002 and W(v.index).z > 1.25]; ec = sum(el, Vector()) / len(el)
    a = (wc - ec).normalized(); v_ = (Vector((0, 0, 1)) - a * a.z).normalized()
    u = Vector((0, -1, 0)); u = (u - a * u.dot(a) - v_ * u.dot(v_)).normalized()
    def d(i): return (W(i) - wc).dot(a)
    thumb = [i for i in hv if (W(i) - wc).dot(u) > 0.05]
    fing = [i for i in hv if i not in thumb and d(i) > 0.045]
    J = [(head(side + "HandIndex%d" % k) - wc).dot(a) for k in (1, 2, 3, 4)]
    # finger loops (design: 0.100 knuckle, 0.145 middle, 0.173 tip): move onto Index2, Index3, and halfway Index3-Index4
    moves = {0.100: J[1], 0.145: J[2], 0.173: (J[2] + J[3]) / 2}
    before = {k: k for k in moves}
    for i in fing:
        for k, tgt in moves.items():
            if abs(d(i) - k) < 0.002: setW(i, W(i) + a * (tgt - k)); break
    REPORT.append(f"{side}: Index1..4 at {', '.join(f'{x*1000:.0f}' for x in J)} mm from the wrist; finger loops moved 100->{J[1]*1000:.0f}, 145->{J[2]*1000:.0f}, 173->{moves[0.173]*1000:.0f} mm (mid-palm loop at 60 mm stays, {abs(60 - J[0]*1000):.0f} mm from Index1)")
    for i in fing:
        if (W(i) - wc).dot(u) > 0.03 and d(i) < 0.07:     # front of the mid-palm loop = thumb base: stays with the hand
            assign(i, [(side + "Hand", 1.0)]); continue
        assign(i, chain_weights(d(i), J[:3], [side + "Hand", side + "HandIndex1", side + "HandIndex2", side + "HandIndex3"]))
    # thumb: rings along the thumb axis; move the rings nearest Thumb2 and Thumb3 onto them
    T = [head(side + "HandThumb%d" % k) for k in (1, 2, 3, 4)]
    tip = max(thumb, key=lambda i: (W(i) - wc).dot(u))
    tdir = (T[3] - T[0]).normalized()
    ts = sorted(thumb, key=lambda i: (W(i) - T[0]).dot(tdir))
    rings = [[ts[0]]]
    for i in ts[1:]:
        if (W(i) - T[0]).dot(tdir) - (W(rings[-1][-1]) - T[0]).dot(tdir) < 0.006: rings[-1].append(i)
        else: rings.append([i])
    cen = [sum((W(i) for i in r), Vector()) / len(r) for r in rings]
    used = set(); offs = []
    for bj in (T[1], T[2]):
        k = min((k for k in range(len(rings)) if len(rings[k]) > 1 and k not in used), key=lambda k: (cen[k] - bj).length)
        used.add(k); off = bj - cen[k]; offs.append(off.length)
        for i in rings[k]: setW(i, W(i) + off)
    tj = [(T[1] - T[0]).dot(tdir), (T[2] - T[0]).dot(tdir)]
    for i in thumb:
        assign(i, chain_weights((W(i) - T[0]).dot(tdir), tj, [side + "HandThumb1", side + "HandThumb2", side + "HandThumb3"]))
    REPORT.append(f"{side}: thumb rings {[len(r) for r in rings]}, rings moved onto Thumb2/Thumb3 by {offs[0]*1000:.0f}/{offs[1]*1000:.0f} mm")
print("\n".join(REPORT))

# ---------------------------------------------------------------- split by material
for p in body.data.polygons: p.use_smooth = False
bpy.ops.object.select_all(action="DESELECT"); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.separate(type="MATERIAL"); bpy.ops.object.mode_set(mode="OBJECT")
zobjs = {}
for o in [o for o in sc.objects if o.type == "MESH"]:
    keep = o.data.materials[o.data.polygons[0].material_index]
    o.data.materials.clear(); o.data.materials.append(keep)
    for p in o.data.polygons: p.material_index = 0
    z = keep.name[5:]; o.name = o.data.name = "Body_" + z; zobjs[z] = o
    for g in list(o.vertex_groups):
        if not any(g.index in [x.group for x in v.groups] for v in o.data.vertices): o.vertex_groups.remove(g)
zc = {z: len(o.data.polygons) for z, o in zobjs.items()}
print("ZONE OBJECTS", zc)
pos = {}
for z, o in zobjs.items():
    for v in o.data.vertices:
        pos.setdefault(tuple(round(c, 5) for c in (o.matrix_world @ v.co)), []).append((z, v.index))
seams = [l for l in pos.values() if len({z for z, _ in l}) > 1]
wdiff = 0.0
for l in seams:
    ws = [{zobjs[z].vertex_groups[g.group].name: g.weight for g in zobjs[z].data.vertices[i].groups if g.weight > 1e-4} for z, i in l]
    for w in ws[1:]:
        for k in set(w) | set(ws[0]): wdiff = max(wdiff, abs(w.get(k, 0) - ws[0].get(k, 0)))
REPORT.append(f"zones {len(zobjs)}, faces {sum(zc.values())}, seam vertex sets {len(seams)}, max seam weight difference {wdiff:.5f}")

# ---------------------------------------------------------------- clips + seam test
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
def play(a):
    arm.animation_data.action = a
    if hasattr(arm.animation_data, "action_slot") and a.slots: arm.animation_data.action_slot = a.slots[0]
def evald(z):
    o = zobjs[z]; m = o.evaluated_get(dg).to_mesh(); P = [o.matrix_world @ v.co for v in m.vertices]; o.evaluated_get(dg).to_mesh_clear(); return P
def seam_gap():
    cache = {z: evald(z) for z in zobjs}
    return max(max((cache[a][i] - cache[b][j]).length for (a, i) in l for (b, j) in l) for l in seams)
for c, a in acts.items():
    play(a); f0, f1 = map(int, a.frame_range); g = 0.0; curl = 0.0
    for f in range(f0, f1 + 1, 2):
        sc.frame_set(f); dg.update(); g = max(g, seam_gap())
        curl = max(curl, max(math.degrees(arm.pose.bones["mixamorig:RightHandIndex%d" % k].matrix_basis.to_quaternion().angle) for k in (1, 2, 3)))
    REPORT.append(f"{c}: frames {f0}-{f1}, max seam gap {g * 1000:.3f} mm, largest right finger-bone rotation {curl:.0f} deg")

# ---------------------------------------------------------------- stills with a rifle proxy
cols = [(0.9, 0.75, 0.1), (0.15, 0.4, 0.85), (0.5, 0.2, 0.7), (0.85, 0.15, 0.15), (0.95, 0.5, 0.1),
        (0.1, 0.6, 0.25), (0.45, 0.85, 0.2), (0.95, 0.9, 0.2), (0.55, 0.45, 0.1), (0.1, 0.65, 0.7), (0.4, 0.85, 0.95),
        (0.8, 0.2, 0.55), (0.95, 0.55, 0.8), (0.25, 0.25, 0.25), (0.6, 0.6, 0.6)]
def colour(on):
    for z, c in zip(ZONES, cols):
        bpy.data.materials["Zone_" + z].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*(c if on else (0.42, 0.43, 0.45)), 1)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); sun = bpy.context.object; sun.data.energy = 1.5
bpy.ops.mesh.primitive_plane_add(size=30); fl = bpy.context.object
fm = bpy.data.materials.new("floor"); fm.use_nodes = True
fm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.62, 1); fl.data.materials.append(fm)
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x = sc.render.resolution_y = 1100
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, az, t, scale=None, el=0, dist=10):
    a, e = math.radians(az), math.radians(el)
    dvec = Vector((math.sin(a) * math.cos(e), -math.cos(a) * math.cos(e), math.sin(e)))
    fl.hide_render = bool(scale)            # close-ups: no floor (low cameras would see its underside)
    if scale: cd.type = "ORTHO"; cd.ortho_scale = scale; cam.location = t + dvec * 10
    else: cd.type = "PERSP"; cd.lens = 50; cam.location = t + dvec * dist
    cam.rotation_euler = dvec.to_track_quat("Z", "Y").to_euler()
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
rm = bpy.data.materials.new("rifle"); rm.use_nodes = True
rm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.12, 0.12, 0.13, 1)
def box(name, size):
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; o.name = name; o.scale = size; o.data.materials.append(rm); return o
rifle = box("Rifle_Proxy", (0.05, 0.9, 0.10)); grip = box("Rifle_Grip", (0.035, 0.045, 0.11))
def place_rifle():
    R = sum(evald("Hand_R"), Vector()) / len(evald("Hand_R")); L = sum(evald("Hand_L"), Vector()) / len(evald("Hand_L"))
    ax = (L - R).normalized(); up = (Vector((0, 0, 1)) - ax * ax.z).normalized(); side = ax.cross(up)
    rot = Matrix((side, ax, up)).transposed().to_4x4()
    top_r = R + up * 0.085                                   # receiver centre: grip hangs 8.5 cm below it into the right fist
    rifle.matrix_world = Matrix.Translation(top_r + ax * 0.20) @ rot @ Matrix.Diagonal((0.05, 0.9, 0.10, 1))   # 0.25 m behind the grip, 0.65 m ahead
    grip.matrix_world = Matrix.Translation(R + up * 0.03) @ rot @ Matrix.Diagonal((0.035, 0.045, 0.11, 1))
    lgap = ((L + up * 0.0) - (top_r + ax * (L - top_r).dot(ax))).dot(up)   # left palm below the rifle's centre line
    shoulder = arm.matrix_world @ arm.pose.bones["mixamorig:RightArm"].head; stock = top_r - ax * 0.25
    fwd = Vector((ax.x, ax.y, 0)).normalized()
    return dict(hands_apart=(L - R).length, left_below=-lgap, stock_to_shoulder=(stock - shoulder).length,
                yaw=math.degrees(math.atan2(fwd.x, -fwd.y)), pitch=math.degrees(math.asin(max(-1, min(1, ax.z)))))
POSE_F = {"idle aiming": 0.5, "run forward": 0.3, "walk crouching forward": 0.4}
colour(False)
for c in POSE_F:
    a = acts[c]; play(a); f0, f1 = a.frame_range; sc.frame_set(int(f0 + (f1 - f0) * POSE_F[c])); dg.update()
    info = place_rifle()
    REPORT.append(f"{c} (frame {sc.frame_current}): hands {info['hands_apart']*100:.0f} cm apart, rifle line yaw {info['yaw']:.0f} deg from straight ahead, pitch {info['pitch']:.0f} deg, "
                  f"stock end {info['stock_to_shoulder']*100:.0f} cm from the right shoulder joint")
    hips = arm.matrix_world @ arm.pose.bones["mixamorig:Hips"].head
    chest = arm.matrix_world @ arm.pose.bones["mixamorig:Spine2"].head
    nm = c.replace(" ", "_")
    shot(nm + "_rifle_behind34_5m", 200, Vector((hips.x, hips.y, chest.z - 0.25)), el=12, dist=5)
    R = sum(evald("Hand_R"), Vector()) / len(evald("Hand_R")); L = sum(evald("Hand_L"), Vector()) / len(evald("Hand_L"))
    shot(nm + "_rifle_hands_close_below", 250, (R + L) / 2, scale=0.55, el=-35)
    shot(nm + "_rifle_hand_R_close", 270, R, scale=0.30, el=-10)
    ang = {n: round(math.degrees(arm.pose.bones["mixamorig:Right" + n].matrix_basis.to_quaternion().angle)) for n in
           ("HandIndex1", "HandIndex2", "HandIndex3", "HandThumb1", "HandThumb2", "HandThumb3")}
    REPORT.append(f"  right-hand finger bone rotations at this frame (deg): {ang}")
    if c == "idle aiming":
        shot(nm + "_shoulder_close", 300, arm.matrix_world @ arm.pose.bones["mixamorig:RightArm"].head, scale=0.55, el=10)
        shot(nm + "_rifle_front34", 330, Vector((hips.x, hips.y, chest.z - 0.2)), el=5, dist=5)
    if c == "walk crouching forward":
        shot(nm + "_hip_close_side", 270, arm.matrix_world @ arm.pose.bones["mixamorig:RightUpLeg"].head, scale=0.7)
bpy.data.objects.remove(rifle); bpy.data.objects.remove(grip)
arm.animation_data.action = None
for b in arm.pose.bones: b.matrix_basis.identity()
sc.frame_set(1); dg.update()
colour(True); shot("zones_front", 0, Vector((0, 0, 0.95)), scale=2.3); shot("zones_back", 180, Vector((0, 0, 0.95)), scale=2.3); colour(False)
print("\n".join(REPORT))
with open(os.path.join(OUT, "test_report.txt"), "w") as f: f.write("\n".join(REPORT) + "\n")

# ---------------------------------------------------------------- export
for o in list(sc.objects):
    if o not in zobjs.values() and o is not arm: bpy.data.objects.remove(o)
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True)
for o in zobjs.values(): o.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v03_zoned.fbx"), use_selection=True, object_types={"ARMATURE", "MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False,
                         add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v03_zoned.blend"))
assert [(b.name, tuple(round(c, 6) for c in b.head_local), tuple(round(c, 6) for c in b.tail_local)) for b in arm.data.bones] == bones_before
print("DONE")
