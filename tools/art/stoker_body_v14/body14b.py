# MOB-BODY-2 v14b (director 12-15: "the fire maker need to have back wall closed ... or else the heat escape"): v14 with the fire tube's back bars replaced by a closed back wall
#  (sooted inside, two stiffening ribs outside); smoke leaves by the chimney. Everything else = v14.
# MOB-BODY-2: Stoker v14 = v13 shape pass (director 12-15: likes v13; old grille back, thinner ring, body a bit thinner).
#  - grille_door: the v12b grille design again (rim, glowing segment ring with steel dividers, 8 spokes bent over a low dome,
#    mid ring, top boss, side hinge, latch), fitted to the open chest and still swinging open. No fan or heater disc, so you still see in.
#  - fire tube wall 23 -> 14 mm, flanges 20 -> 12 mm wide and smaller; chest 22 -> 17 cm deep front to back.
#  - lower body softer (2-step bevels) and a little shallower. Everything else as v13 (same joints, pivots, keys).
# usage: blender -b stoker_G_v12b_rig.blend --python body14.py -- <out.blend> <out_dir>
import bpy, bmesh, math, sys, os, json, random
from mathutils import Vector, Matrix, Quaternion
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v10/lib10.py", encoding="utf-8").read())
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD = A[0], A[1]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene; random.seed(14)
def upd(): bpy.context.view_layer.update()
sc.frame_set(1); upd()
TORSO = OB["torso"]
# ---------------------------------------------------------------- materials
M_BODY = mat6("m14_body", (0.13, 0.13, 0.127), 0.45, 0.6, snow=0.0, dent=1.0, scratch=1.0)
M_IRON = mat6("m14_iron", (0.09, 0.09, 0.095), 0.8, 0.42, snow=0.0, dent=0.5)
M_SOOT = bpy.data.materials["m12_soot"]; M_BASK = bpy.data.materials["c12_basket_iron"]; M_WOOD = bpy.data.materials["c12_fuel_wood"]
M_EMB = bpy.data.materials.new("m14_embers"); M_EMB.use_nodes = True
_b = M_EMB.node_tree.nodes["Principled BSDF"]; _b.inputs["Base Color"].default_value = (0.05, 0.02, 0.01, 1); _b.inputs["Roughness"].default_value = 0.7
_b.inputs["Emission Color"].default_value = (1.0, 0.32, 0.06, 1); _b.inputs["Emission Strength"].default_value = 6.0
M_SEG = bpy.data.materials.new("m14_grille_glow"); M_SEG.use_nodes = True
_b = M_SEG.node_tree.nodes["Principled BSDF"]; _b.inputs["Base Color"].default_value = (0.16, 0.045, 0.015, 1); _b.inputs["Roughness"].default_value = 0.5
_b.inputs["Emission Color"].default_value = (1.0, 0.36, 0.08, 1); _b.inputs["Emission Strength"].default_value = 0.45
MATS = [M_BODY, M_IRON, M_SOOT, M_BASK, M_EMB, M_WOOD, M_SEG]; BODY, IRON, SOOT, BASK, EMB, WOOD, SEG = range(7)
# ---------------------------------------------------------------- geometry helpers (world coords at rest; converted to local at the end)
def rotZto(ax): return Vector((0, 0, 1)).rotation_difference(Vector(ax).normalized()).to_matrix().to_4x4()
def tag(bm, verts, mi):
    vs = set(verts)
    for f in bm.faces:
        if all(v in vs for v in f.verts): f.material_index = mi
def cyl(bm, c, ax, r, L, n, mi, r2=None, caps=True):
    g = bmesh.ops.create_cone(bm, cap_ends=caps, cap_tris=False, segments=n, radius1=r, radius2=(r if r2 is None else r2), depth=L,
                              matrix=Matrix.Translation(Vector(c)) @ rotZto(ax))
    tag(bm, g["verts"], mi); return g["verts"]
def box(bm, c, s, mi, rot=None, bev=0.0, bseg=1):
    M = Matrix.Translation(Vector(c)) @ (rot or Matrix()) @ Matrix.Diagonal((*s, 1))
    g = bmesh.ops.create_cube(bm, size=1.0, matrix=M); vs = g["verts"]
    if bev > 0:
        es = list({e for v in vs for e in v.link_edges})
        r = bmesh.ops.bevel(bm, geom=vs + es, offset=bev, segments=bseg, affect="EDGES", profile=0.5); vs = vs + r["verts"]
        vs = list({v for v in vs if v.is_valid})
    tag(bm, vs, mi); return vs
def bar(bm, p0, p1, w, mi):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    return box(bm, (p0 + p1) / 2, (w, w, d.length + w * 0.6), mi, rot=rotZto(d))
def sph(bm, c, r, mi, u=10, v=6):
    g = bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=r, matrix=Matrix.Translation(Vector(c))); tag(bm, g["verts"], mi); return g["verts"]
def tube(bm, c, ax, ro, ri, L, n, mi_out, mi_in, mi_rim=None, a0=0.0):
    M = Matrix.Translation(Vector(c)) @ rotZto(ax); mi_rim = mi_out if mi_rim is None else mi_rim
    angs = [a0 + 2 * math.pi * k / n for k in range(n)]
    rings = [[bm.verts.new(M @ Vector((r * math.cos(a), r * math.sin(a), z))) for a in angs] for r, z in ((ro, -L / 2), (ro, L / 2), (ri, L / 2), (ri, -L / 2))]
    for k, mi in enumerate((mi_out, mi_rim, mi_in, mi_rim)):
        A_, B_ = rings[k], rings[(k + 1) % 4]
        for i in range(n):
            j = (i + 1) % n; f = bm.faces.new((A_[i], A_[j], B_[j], B_[i])); f.material_index = mi
def new_obj(name, bm, parent, origin_world, rot_world=None):
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); W = Matrix.Translation(Vector(origin_world)) @ (rot_world or Matrix())
    bm.transform(W.inverted()); bm.to_mesh(me); bm.free()
    for m in MATS: me.materials.append(m)
    for p in me.polygons: p.use_smooth = False
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); place(o, parent, W); return o
def place(o, parent, W):
    upd(); o.parent = parent; o.matrix_parent_inverse = Matrix(); o.rotation_mode = "QUATERNION"
    o.matrix_basis = parent.matrix_world.inverted() @ W; upd()
    o["rest_q"] = list(o.rotation_quaternion); o["rest_loc"] = list(o.location); o["pivot_world"] = list(W.translation); o["newpart"] = "v14"
def tris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
# ---------------------------------------------------------------- key numbers (world, rest; robot faces -Y, left = +X)
W_PIV = Vector((0.0, 0.0, 0.53))            # waist ball centre
C_FB = Vector((0.0, 0.0, 0.705))            # fire tube centre (axis Y)
RO, RI, LT = 0.126, 0.112, 0.17             # fire tube outer/inner radius (wall 14 mm), length (y -0.085..0.085)
SH = {s: Vector((0.1867 * s, -0.0109, 0.8034)) for s in (1, -1)}   # shoulder pins (L = +1)
HP = {s: Vector((0.1163 * s, 0.0026, 0.3835)) for s in (1, -1)}    # hip swivel axes
YD = -0.091                                # grille rim centre plane (rim y -0.097..-0.085)
H_PIN = Vector((0.143, YD, 0.705))         # grille door hinge pin (+Z)
# ---------------------------------------------------------------- delete old body parts
for n in ("core_embers", "core_fuel", "emberL_G", "pivot_core_lift", "core_drum", "pivot_core_hinge", "hatch_ash", "hatch_fan", "vent_tip", "vent"):
    if n in OB: bpy.data.objects.remove(OB[n], do_unlink=True)
upd()
# ---------------------------------------------------------------- LOWER BODY (replaces torso mesh data; object, pivot and keys kept)
bm = bmesh.new()
box(bm, (0, 0.003, 0.432), (0.27, 0.076, 0.045), BODY, bev=0.016, bseg=2)                       # hip beam
for s in (1, -1):
    h = HP[s]
    cyl(bm, (h.x, h.y, 0.413), (0, 0, 1), 0.066, 0.056, 12, IRON)                         # hip housing cup (z 0.385..0.441), race top at 0.392 sits 7 mm inside
    cyl(bm, (h.x, h.y, 0.448), (0, 0, 1), 0.044, 0.018, 8, BODY)                          # bolted cap
    for dy in (-0.05, 0.05): bar(bm, (h.x * 0.45, dy * 0.8, 0.47), (h.x * 0.92, h.y + dy * 0.7, 0.425), 0.016, IRON)   # tie rods to the gearbox
box(bm, (0, 0.0, 0.474), (0.165, 0.11, 0.058), BODY, bev=0.022, bseg=2)                         # gearbox
tube(bm, (0, 0, 0.517), (0, 0, 1), 0.088, 0.068, 0.05, 12, IRON, IRON)                    # waist cup (z 0.492..0.542)
cyl(bm, (0, 0, 0.497), (0, 0, 1), 0.07, 0.012, 12, IRON)                                  # cup floor
box(bm, (0, -0.062, 0.462), (0.12, 0.016, 0.05), BODY, bev=0.006)                       # front guard plate
box(bm, (0, 0.058, 0.41), (0.09, 0.016, 0.06), BODY, bev=0.006)                          # back plate
old = TORSO.data; me = bpy.data.meshes.new("torso_v14")
W = TORSO.matrix_world.copy(); bm.transform(W.inverted()); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
for m in MATS: me.materials.append(m)
TORSO.data = me; bpy.data.meshes.remove(old)
TORSO["note"] = "v14 lower body: hip beam, hip housings (bearing cups the hip races sit in), gearbox, waist cup. Free body as before; the chest rides on it through the waist ball."
# ---------------------------------------------------------------- UPPER BODY (chest)
bm = bmesh.new()
sph(bm, W_PIV, 0.071, IRON, 12, 6)                                                        # waist ball (r 0.071 > cup lip 0.068: always seated)
cyl(bm, (0, 0, 0.567), (0, 0, 1), 0.056, 0.05, 10, BODY, r2=0.09)                         # ash funnel, ball -> fire tube
tube(bm, C_FB, (0, 1, 0), RO, RI, LT, 10, BODY, SOOT, a0=math.pi / 10)                   # the open fire tube
tube(bm, C_FB + Vector((0, -0.079, 0)), (0, 1, 0), 0.136, RI - 0.001, 0.012, 10, BODY, SOOT, a0=math.pi / 10)   # front flange (door seat), thin
tube(bm, C_FB + Vector((0, 0.08, 0)), (0, 1, 0), 0.133, RI - 0.001, 0.01, 10, BODY, SOOT, a0=math.pi / 10)      # back flange, thin
bw = cyl(bm, C_FB + Vector((0, 0.08, 0)), (0, 1, 0), 0.133, 0.012, 10, BODY)            # v14b: closed back wall (heat stays in, smoke goes up the chimney)
bmesh.ops.rotate(bm, verts=bw, cent=C_FB + Vector((0, 0.08, 0)), matrix=Matrix.Rotation(math.pi / 10, 3, "Y"))
for f in {f for v in bw for f in v.link_faces}:
    f.normal_update()
    if f.normal.y < -0.9: f.material_index = SOOT                                         # sooted inside face
for dz in (-0.05, 0.05): box(bm, (0, 0.092, C_FB.z + dz), (0.2, 0.012, 0.016), IRON, bev=0.003)   # stiffening ribs outside
for s in (1, -1):
    box(bm, (0.128 * s, 0.0, 0.725), (0.022, 0.13, 0.24), BODY, bev=0.008)               # side cheek plates (z 0.605..0.845)
    sp = SH[s]
    cyl(bm, (0.152 * s, sp.y, sp.z), (1, 0, 0), 0.047, 0.07, 10, IRON)                   # shoulder boss: x 0.117..0.187, into the arm knuckle
    cyl(bm, (0.158 * s, sp.y, sp.z), (1, 0, 0), 0.062, 0.02, 10, BODY)                   # shoulder collar (x 0.148..0.168), arm face at 0.167
    bar(bm, (0.14 * s, sp.y - 0.03, sp.z - 0.03), (0.135 * s, -0.05, 0.64), 0.018, IRON)   # front strut boss -> cheek foot
box(bm, (0, -0.011, 0.846), (0.29, 0.062, 0.036), BODY, bev=0.01)                        # shoulder beam over the tube
cyl(bm, (0, 0, 0.868), (0, 0, 1), 0.07, 0.05, 12, IRON)                                   # neck collar (z 0.843..0.893), head ring sits on it
cyl(bm, (0.075, 0.05, 0.862), (0, 0, 1), 0.021, 0.12, 8, BODY)                            # chimney
cyl(bm, (0.075, 0.05, 0.928), (0, 0, 1), 0.032, 0.014, 8, IRON)                           # chimney cap
cyl(bm, H_PIN, (0, 0, 1), 0.014, 0.05, 8, IRON)                                           # chest-side hinge knuckle (middle)
for dz in (-0.07, 0.07): bar(bm, (0.124, -0.08, C_FB.z + dz), (H_PIN.x, H_PIN.y, C_FB.z + dz), 0.013, IRON)
CH = new_obj("chest", bm, TORSO, W_PIV)
CH["joint_parent"] = "torso"; CH["joint_kind"] = "ball"; CH["joint_axis"] = "+X pitch / +Z yaw / +Y roll"
CH["note"] = "upper body on the waist ball. Pose = rest_q @ yaw(Z) @ pitch(X) @ roll(Y). Comes off at the waist as one piece with head, arms, door, basket."
# ---------------------------------------------------------------- grille door: the v12b design (core8 "L") fitted to the open chest
bm = bmesh.new(); Cz = C_FB.z
def ring(y, r, w, d, n, mi): tube(bm, (0, y, Cz), (0, 1, 0), r, r - w, d, n, mi, mi, a0=math.pi / n)
ring(YD, 0.135, 0.013, 0.012, 16, IRON)                                                  # rim (thin)
for i in range(12):                                                                       # glowing segment ring + steel dividers
    a = math.radians(15 + 30 * i); b_ = a + math.radians(15); r = 0.112
    box(bm, (-r * math.sin(a), YD - 0.003, Cz + r * math.cos(a)), (0.047, 0.01, 0.024), SEG, rot=Matrix.Rotation(-a, 4, "Y"))
    box(bm, (-r * math.sin(b_), YD - 0.004, Cz + r * math.cos(b_)), (0.007, 0.014, 0.034), IRON, rot=Matrix.Rotation(-b_, 4, "Y"))
ring(YD - 0.005, 0.098, 0.006, 0.008, 14, IRON)                                          # dome foot ring
DR, DH, Y0 = 0.096, 0.048, YD - 0.007                                                    # low dome: 4.8 cm proud of the rim
def dome(r): return Y0 - DH * math.sqrt(max(0.0, 1 - (r / DR) ** 2))
for i in range(8):                                                                        # 8 spokes bent over the dome
    a = math.radians(22.5 + 45 * i); P = []
    for j in range(5):
        rr = DR * (1 - j / 4.0) ** 0.9; P.append(Vector((rr * math.sin(a), dome(rr), Cz + rr * math.cos(a))))
    for p, q in zip(P[:-1], P[1:]): bar(bm, p, q, 0.009, IRON)
rr = DR * 0.62; ring(dome(rr), rr + 0.004, 0.008, 0.007, 12, IRON)                        # mid ring
cyl(bm, (0, Y0 - DH - 0.004, Cz), (0, 1, 0), 0.02, 0.012, 8, IRON)                        # top boss
for dz in (-0.075, 0.075):                                                                # hinge knuckles + leaves (pin on the chest side)
    cyl(bm, (H_PIN.x, H_PIN.y, Cz + dz), (0, 0, 1), 0.013, 0.034, 8, IRON)
    box(bm, (0.134, YD, Cz + dz), (0.022, 0.012, 0.03), IRON)
box(bm, (-0.142, YD - 0.002, Cz), (0.02, 0.026, 0.04), IRON, bev=0.003)                  # latch: cam lever over the rim
box(bm, (-0.152, YD - 0.018, Cz), (0.011, 0.011, 0.055), IRON, rot=Matrix.Rotation(math.radians(-10), 4, "Y"))
DOOR = new_obj("grille_door", bm, CH, H_PIN)
DOOR["joint_parent"] = "chest"; DOOR["joint_kind"] = "hinge"; DOOR["joint_axis"] = "+Z"; DOOR["limits_deg"] = [0, 150]
DOOR["note"] = "v12b grille (rim, glow segment ring = m14_grille_glow, spokes over a low dome) on a vertical pin at the chest's left edge; 0 = shut, + opens outward, 150 max. Drive m14_grille_glow emission from heat."
# ---------------------------------------------------------------- fire basket (fixed in the tube)
bm = bmesh.new(); RB = 0.088
def arcp(y, a): return Vector((RB * math.cos(a), y, C_FB.z + RB * math.sin(a)))
A_ = [math.radians(d) for d in (200, 235, 270, 305, 340)]
for y in (-0.058, 0.0, 0.058):
    for a, b in zip(A_[:-1], A_[1:]): bar(bm, arcp(y, a), arcp(y, b), 0.011, BASK)
    for a in (A_[0], A_[-1]):
        p = arcp(y, a); q = Vector((math.copysign(RI - 0.004, p.x), y, C_FB.z + 0.03)); bar(bm, p, q, 0.011, BASK)   # hangers to the wall
for a in A_[1:-1] + [math.radians(218), math.radians(322)]: bar(bm, arcp(-0.066, a), arcp(0.066, a), 0.01, BASK)
BAS = new_obj("basket", bm, CH, C_FB)
BAS["joint_parent"] = "chest"; BAS["joint_kind"] = "fixed"; BAS["note"] = "fire basket hung inside the open tube; logs go in through the open grille door; v14b: the back of the tube is a closed wall."
bm = bmesh.new(); zb = C_FB.z - RB + 0.012
for i in range(7):
    x, y = random.uniform(-0.045, 0.045), random.uniform(-0.045, 0.045); s = random.uniform(0.018, 0.03)
    box(bm, (x, y, zb + s * 0.3), (s, s * 1.2, s * 0.6), EMB, rot=Matrix.Rotation(random.uniform(0, 3), 4, "Z"))
EMBERS = new_obj("embers", bm, BAS, C_FB); EMBERS["note"] = "glowing coals; hide = cold, empty basket"
bm = bmesh.new()
for x, a in ((-0.02, 0.25), (0.025, -0.3)): box(bm, (x, 0, zb + 0.03), (0.034, 0.15, 0.034), WOOD, rot=Matrix.Rotation(a, 4, "Z"))
FUEL = new_obj("fuel", bm, BAS, C_FB); FUEL["note"] = "two logs in the basket; hide = no wood"
ld = bpy.data.lights.new("emberL", "POINT"); ld.energy = 2.5; ld.color = (1.0, 0.45, 0.15); ld.shadow_soft_size = 0.03
LI = bpy.data.objects.new("emberL", ld); sc.collection.objects.link(LI); place(LI, BAS, Matrix.Translation(C_FB + Vector((0, -0.02, -0.05))))
# ---------------------------------------------------------------- re-parent head + arms onto the chest (same world pose at every frame while waist rests)
for n in ("head", "upper_arm_L", "upper_arm_R"):
    o = OB[n]; upd()
    mpi = CH.matrix_world.inverted() @ TORSO.matrix_world @ o.matrix_parent_inverse
    o.parent = CH; o.matrix_parent_inverse = mpi; o["joint_parent"] = "chest"
upd()
# ---------------------------------------------------------------- report
TOT = {o.name: tris(o) for o in OB if o.type == "MESH" and o.name != "stick"}
print("TRIS", sum(TOT.values()), {k: v for k, v in TOT.items() if k in ("torso", "chest", "grille_door", "basket", "embers", "fuel")})
json.dump({"tris_total_without_stick": sum(TOT.values()), "tris": TOT}, open(os.path.join(OD, "tris_v14.json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
