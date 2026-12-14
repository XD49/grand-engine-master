# MOB-LOOK-7a v10b (Lead 12-15): raised right forearm out of the snow, gripper open (25 m marker); flue vent kept clear; real socket in the rig.
# was MOB-LOOK-7a v10: the dead / cold-out fire maker, lying FACE UP in the snow, core reachable. Same parts as the v10 rig, posed; only new mesh = snow.
# States: shut (core dark, shut) | fed (core swung open, player stand-in feeding a stick) | gone (no core, empty hinge, dark firebox).
# Checks: open drum vs both arms (BVH overlap) and vs the snow (drum underside above the snow everywhere).
# usage: blender -b stoker_G_v10_rig.blend --python dead10.py -- <outdir>
import bpy, bmesh, math, sys, json
import numpy as np
from mathutils import Vector, Matrix, Quaternion
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index("--") + 1]; sc = bpy.context.scene; OB = bpy.data.objects
for o in OB: o.animation_data_clear()
sc.timeline_markers.clear()
PARTS = [o for o in OB if "rest_q" in o]
for o in PARTS: o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Quaternion(o["rest_q"]); o.location = Vector(o["rest_loc"])
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def pose(n, deg):
    o = OB[n]; a = o["joint_axis"]; v = AX[a[1]] * (1 if a[0] == "+" else -1)
    o.rotation_quaternion = Quaternion(o["rest_q"]) @ Quaternion(v, math.radians(deg))
def upd(): bpy.context.view_layer.update()
def meshes(names=None): return [o for o in OB if o.type == "MESH" and (names is None or o.name in names)]
def wverts(o):
    dg = bpy.context.evaluated_depsgraph_get(); e = o.evaluated_get(dg); me = e.to_mesh(); M = o.matrix_world
    P = [M @ v.co for v in me.vertices]; e.to_mesh_clear(); return P
def minz(objs): return min(p.z for o in objs for p in wverts(o))
def bvh(o):
    dg = bpy.context.evaluated_depsgraph_get(); bm = bmesh.new(); bm.from_object(o, dg); bm.transform(o.matrix_world); t = BVHTree.FromBMesh(bm); bm.free(); return t
ROBOT = [o for o in meshes() if o.name != "stick"]
if "stick" in OB: OB["stick"].hide_render = True; OB["stick"].hide_viewport = True     # the held stick is dropped
ROBOT = [o for o in ROBOT if not o.hide_render]
# ---- lie face up: root -90 deg about X (front -Y turns to +Z, head toward +Y), back sunk 4 cm into the snow
root = OB["root"]; root.rotation_mode = "XYZ"; root.rotation_euler = (math.radians(-90), 0, 0); upd()
SINK = 0.04
root.location.z -= minz(meshes(["torso"])) + SINK; upd()
# limbs drop to the ground: swing backward (+) until the lowest point reaches the snow line (search, inside the rig limits)
REP = {}
def settle(names, limit, chain):
    best = 0
    for a in range(0, limit + 1, 5):
        for n in names: pose(n, a)
        upd()
        if minz(meshes(chain)) <= -SINK + 0.01: best = a; break
        best = a
    REP[names[0]] = best; return best
for sd in ("L", "R"):
    settle([f"upper_arm_{sd}"], 90, [f"upper_arm_{sd}", f"forearm_{sd}", f"hand_{sd}"]); pose(f"forearm_{sd}", 20)
    settle([f"thigh_{sd}"], 60, [f"thigh_{sd}", f"shin_{sd}", f"ankle_{sd}", f"foot_{sd}"]); pose(f"ankle_{sd}", 35 if sd == "L" else 25)
    pose(f"foot_{sd}", 20 if sd == "L" else -20)
pose("head", 25)
RAISE = {"upper_arm_R": -80, "forearm_R": -45, "hand_R": 0, "finger_a1_R": 40, "finger_b1_R": 40, "finger_a2_R": 10, "finger_b2_R": 10, "thumb1_R": -15, "thumb2_R": -20}
for n, a in RAISE.items():
    if n in OB: pose(n, a)
upd(); print("RAISED top z", round(max(p.z for n in ("hand_R", "forearm_R") for p in wverts(OB[n])), 3))
print("SETTLE", REP)
# ---- materials: cold (no glow)
GLOW = {}
for o in (OB["core_drum"], OB["torso"]):
    for m in o.data.materials:
        b = m.node_tree.nodes.get("Principled BSDF")
        if b and b.inputs["Emission Strength"].default_value > 0: GLOW[m.name] = (m, b.inputs["Emission Strength"].default_value)
def cold(on):
    for n, (m, s) in GLOW.items(): m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 0.0 if on else s
cold(True)
# ---- core open angle: largest of 120..80 where the drum clears both arms and the ground
ARMS = [f"{p}_{s}" for p in ("upper_arm", "forearm", "hand") for s in ("L", "R")] + [n for n in OB.keys() if n.startswith(("finger_", "thumb")) and OB[n].type == "MESH"]
def drum_hits():
    t = bvh(OB["core_drum"]); return [n for n in ARMS if t.overlap(bvh(OB[n]))]
CHK = {}
for a in (140, 130, 120, 110, 100, 90, 80):
    pose("core_drum", a); upd(); h = drum_hits(); mz = minz([OB["core_drum"]]); CHK[a] = {"arm_hits": h, "drum_min_z": round(mz, 3)}
    if not h and mz > 0.06: OPEN = a; break
else: OPEN = 80
print("OPEN", OPEN, CHK)
pose("core_drum", OPEN); upd()
dc = OB["core_drum"].matrix_world; DRUM_OPEN = [p for p in wverts(OB["core_drum"])]
pose("core_drum", 0); upd(); DRUM_SHUT = wverts(OB["core_drum"])
# ember basket centre (fuel target) at the open angle
pose("core_drum", OPEN); upd()
me = OB["core_drum"].data; ei = [i for i, m in enumerate(me.materials) if m and m.name.startswith("c6emb")]
EV = {v for p in me.polygons if p.material_index in ei for v in p.vertices}
EMB = sum((OB["core_drum"].matrix_world @ me.vertices[i].co for i in EV), Vector()) / max(len(EV), 1)
pose("core_drum", 0); upd()
print("EMB", tuple(round(v, 3) for v in EMB))
# ---- snow: one drift mesh over a flat snow field. Legs + body sides banked, the core and the drum's swing kept clear.
N, SZ = 96, 3.2; xs = np.linspace(-SZ / 2, SZ / 2, N); ys = np.linspace(-SZ / 2, SZ / 2, N) + 0.35
TOP = np.full((N, N), -1.0); KIND = np.zeros((N, N), int)
dg = bpy.context.evaluated_depsgraph_get()
legs = {o.name for o in meshes() if o.name.startswith(("thigh", "shin", "ankle", "foot", "heel", "hip_"))}
for j, y in enumerate(ys):
    for i, x in enumerate(xs):
        hit, loc, nr, idx, ob, mt = sc.ray_cast(dg, Vector((x, y, 3)), Vector((0, 0, -1)))
        if hit and ob.name in {o.name for o in ROBOT}:
            TOP[j, i] = loc.z; KIND[j, i] = 2 if ob.name in legs else (1 if ob.name == "torso" else 3)
HL = np.where(KIND == 2, np.minimum(TOP + 0.01, 0.13), 0.0)                         # legs: buried
HS = np.where(KIND == 1, np.minimum(TOP, 0.08), 0.0) + np.where(KIND == 3, np.minimum(TOP, 0.05), 0.0)   # sides: banked low
def blur(a, r):
    k = np.exp(-np.linspace(-2, 2, 2 * r + 1) ** 2); k /= k.sum(); b = np.pad(a, r, mode="edge")
    b = np.apply_along_axis(lambda m: np.convolve(m, k, "valid"), 0, b); return np.apply_along_axis(lambda m: np.convolve(m, k, "valid"), 1, b)
def grow(a, r):
    b = a.copy()
    for _ in range(r): b = np.maximum.reduce([b, np.roll(b, 1, 0), np.roll(b, -1, 0), np.roll(b, 1, 1), np.roll(b, -1, 1)]) * 0.97
    return b
H = np.maximum(blur(grow(HL, 2), 2), blur(grow(HS, 4), 2)) + 0.008 * np.sin(xs[None, :] * 9 + ys[:, None] * 5)   # drifted, a little wind ripple
UP = (KIND == 1) | (KIND == 3)
H[UP] = np.minimum(H[UP], np.maximum(0.04, TOP[UP] - 0.06))      # the shell, arms and head stay readable above the drift
# keep the core reachable: nothing within 9 cm of the shut drum or under the open drum's swing
pts = DRUM_SHUT + DRUM_OPEN
for p in pts:
    i = int(round((p.x + SZ / 2) / SZ * (N - 1))); j = int(round((p.y - 0.35 + SZ / 2) / SZ * (N - 1)))
    for dj in range(-3, 4):
        for di in range(-3, 4):
            if 0 <= i + di < N and 0 <= j + dj < N: H[j + dj, i + di] = min(H[j + dj, i + di], p.z - 0.09)
for n in [o.name for o in meshes() if o.name.startswith("vent")]:
    for p in wverts(OB[n]):
        i = int(round((p.x + SZ / 2) / SZ * (N - 1))); j = int(round((p.y - 0.35 + SZ / 2) / SZ * (N - 1)))
        for dj in range(-2, 3):
            for di in range(-2, 3):
                if 0 <= i + di < N and 0 <= j + dj < N: H[j + dj, i + di] = min(H[j + dj, i + di], p.z - 0.05)
H = np.maximum(H, 0.0)
bm = bmesh.new(); V = [[bm.verts.new((xs[i], ys[j], H[j, i])) for i in range(N)] for j in range(N)]
for j in range(N - 1):
    for i in range(N - 1): bm.faces.new((V[j][i], V[j][i + 1], V[j + 1][i + 1], V[j + 1][i]))
sm = bpy.data.meshes.new("snow_drift"); bm.to_mesh(sm); bm.free(); snow = bpy.data.objects.new("snow_drift", sm); sc.collection.objects.link(snow)
for p in snow.data.polygons: p.use_smooth = True
def emat(n, c, r=0.7, e=None, es=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
snowm = emat("snow", (0.6, 0.62, 0.66), 0.85); snow.data.materials.append(snowm)
bpy.ops.mesh.primitive_plane_add(size=200, location=(0, 0, 0)); fl = bpy.context.object; fl.name = "snow_field"; fl.data.materials.append(snowm)
# drum vs snow check (open and shut): every drum vertex above the snow surface under it
def snow_at(x, y):
    i = (x + SZ / 2) / SZ * (N - 1); j = (y - 0.35 + SZ / 2) / SZ * (N - 1)
    if not (0 <= i < N - 1 and 0 <= j < N - 1): return 0.0
    return float(H[int(round(j)), int(round(i))])
CLR = {"open_min_gap_m": round(min(p.z - snow_at(p.x, p.y) for p in DRUM_OPEN), 3), "shut_min_gap_m": round(min(p.z - snow_at(p.x, p.y) for p in DRUM_SHUT), 3)}
print("CLEAR", CLR)
TO = OB["torso"]; tm_ = TO.data; fbi = [i for i, m in enumerate(tm_.materials) if m and m.name.startswith("m6firebox")][0]
C0_ = sum(DRUM_SHUT, Vector()) / len(DRUM_SHUT); RD = 0.92 * max((Vector((p.x, p.y)) - Vector((C0_.x, C0_.y))).length for p in DRUM_SHUT)
SEAT = [p.index for p in tm_.polygons if (lambda w: (Vector((w.x, w.y)) - Vector((C0_.x, C0_.y))).length < RD and w.z > C0_.z - 0.08)(TO.matrix_world @ p.center)]
SEAT_OLD = {i: tm_.polygons[i].material_index for i in SEAT}
def seat(dark): pass                                                   # v10b: the rig has a real recessed socket
print("SEAT faces", len(SEAT), "r", round(RD, 3))
# ---- light, world, camera rigs
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.42, 0.45, 0.5, 1)
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 1.6; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(140))
cd = bpy.data.cameras.new("c"); cam = bpy.data.objects.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 1400, 900; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
C0 = sum(DRUM_SHUT, Vector()) / len(DRUM_SHUT)
def shot(name, loc, tgt, lens):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True)
# ---- player stand-in (Body B) for the fed state: stands on the open side, bows, right hand to the basket with a stick
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB.fbx"); PB = list(bpy.context.selected_objects)
PARM = [o for o in PB if o.type == "ARMATURE"][0]; grey = emat("player", (0.30, 0.31, 0.33), 0.8)
for o in PB:
    if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(grey)
dside = 1.0 if EMB.x > C0.x else -1.0                            # the side the open drum swings to
PARM.location = (EMB.x + dside * 0.45, EMB.y - 0.05, 0.0); PARM.rotation_euler = (0, 0, math.radians(-90 if dside > 0 else 90)); upd()
bpy.context.view_layer.objects.active = PARM; bpy.ops.object.mode_set(mode="POSE")
def brot(bn, axis, deg):
    pb = PARM.pose.bones[bn]; hd = pb.head.copy(); pb.matrix = Matrix.Translation(hd) @ Matrix.Rotation(math.radians(deg), 4, axis) @ Matrix.Translation(-hd) @ pb.matrix; upd()
for bn in ("Right_UpperLeg", "Left_UpperLeg"): brot(bn, "X", -50)                  # squat: thighs forward
for bn in ("Right_LowerLeg", "Left_LowerLeg"): brot(bn, "X", 85)                   # shins back
for bn in ("Spine", "Chest", "UpperChest"): brot(bn, "X", 14)                     # lean in
brot("Right_UpperArm", "X", -60); brot("Right_LowerArm", "X", -20)
bpy.ops.object.mode_set(mode="OBJECT"); upd()
PB_Z = min(p.z for o in PB if o.type == "MESH" for p in wverts(o)); PARM.location.z -= PB_Z - 0.02; upd()
hand = PARM.matrix_world @ PARM.pose.bones["Right_Hand"].tail
dv = EMB - hand; L = dv.length + 0.04
bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.022, depth=L, location=hand + dv.normalized() * (L / 2 - 0.02))
stick = bpy.context.object; stick.name = "feed_stick"; stick.rotation_euler = dv.to_track_quat("Z", "Y").to_euler(); stick.data.materials.append(emat("wood", (0.33, 0.22, 0.13), 0.8))
INFO = {"raised_arm": RAISE, "raised_top_z": round(max(p.z for n in ("hand_R", "forearm_R") for p in wverts(OB[n])), 3), "settle_deg": REP, "core_open_deg": OPEN, "open_checks": CHK, "snow_clearance": CLR, "basket_world": [round(v, 3) for v in EMB],
        "player_hand_to_basket_m": round(dv.length, 3), "sink_m": SINK, "robot_top_lying_m": round(max(p.z for o in ROBOT for p in wverts(o)), 3)}
print("INFO", INFO)
def player(on):
    for o in PB + [stick]: o.hide_render = not on
# ---- the three states, each: close 3/4, top, and 25 m in fog
def set_state(st):
    OB["core_drum"].hide_render = st == "gone"; seat(st != "shut"); pose("core_drum", OPEN if st == "fed" else 0); player(st == "fed"); cold(True); upd()
VIEWS = lambda: (("close", (C0.x - 1.7, C0.y - 1.3, 1.3), (C0.x + 0.1, C0.y - 0.1, 0.2), 45), ("top", (C0.x + 0.05, C0.y - 0.3, 3.0), (C0.x, C0.y - 0.25, 0.0), 40))
for st in ("shut", "fed", "gone"):
    set_state(st)
    for vn, loc, tgt, lens in VIEWS(): shot(f"dead_{st}_{vn}", loc, tgt, lens)
# fog at 25 m: beauty + a transmittance pass T = exp(-0.035 * distance) (sky = 0); composited by fog10.py
tm = bpy.data.materials.new("Tpass"); tm.use_nodes = True; nt = tm.node_tree; bs = nt.nodes["Principled BSDF"]
bs.inputs["Base Color"].default_value = (0, 0, 0, 1); bs.inputs["Roughness"].default_value = 1; bs.inputs["Specular IOR Level"].default_value = 0; bs.inputs["Emission Color"].default_value = (1, 1, 1, 1)
cdn = nt.nodes.new("ShaderNodeCameraData"); mth = nt.nodes.new("ShaderNodeMath"); mth.operation = "MULTIPLY"; mth.inputs[1].default_value = -0.035
ex = nt.nodes.new("ShaderNodeMath"); ex.operation = "EXPONENT"
nt.links.new(cdn.outputs["View Z Depth"], mth.inputs[0]); nt.links.new(mth.outputs[0], ex.inputs[0]); nt.links.new(ex.outputs[0], bs.inputs["Emission Strength"])
for st in ("shut", "fed", "gone"):
    set_state(st); sc.render.image_settings.file_format = "PNG"; shot(f"dead_{st}_25m", (C0.x + 17.0, C0.y - 18.0, 1.6), (C0.x, C0.y, 0.15), 85)
SAVED = {}
for o in sc.objects:
    if o.type == "MESH":
        SAVED[o.name] = [sl.material for sl in o.material_slots]
        if not o.material_slots: o.data.materials.append(tm)
        for sl in o.material_slots: sl.link = "OBJECT"; sl.material = tm
bg = w.node_tree.nodes["Background"].inputs[0].default_value[:]; w.node_tree.nodes["Background"].inputs[0].default_value = (0, 0, 0, 1); su.hide_render = True
sc.view_settings.view_transform = "Standard"
for st in ("shut", "fed", "gone"):
    set_state(st); shot(f"dead_{st}_25m_T", (C0.x + 17.0, C0.y - 18.0, 1.6), (C0.x, C0.y, 0.15), 85)

for n, ms in SAVED.items():
    for sl, m in zip(sc.objects[n].material_slots, ms): sl.material = m; sl.link = "DATA"
w.node_tree.nodes["Background"].inputs[0].default_value = bg; sc.view_settings.view_transform = "AgX"; su.hide_render = False
json.dump(INFO, open(OUT + "/dead_info.json", "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/dead_scene_v10b.blend", copy=True)
print("DONE")
