# MOB-RIG-2: Stoker v12 rig = v11c tex1024 rig + the parts the director's board v02 showed (no new look decisions):
#  - torso: sooted socket liner (open tube, inward faces) joined into the body; the old glowing firebox face re-slotted to soot.
#  - core_drum: solid dark dome + single ember lozenge removed; open cage basket (bars, two hoops, sooted back plate) joined into the drum,
#    so grille + fan + basket swing and lift off as one.
#  - core_embers: own mesh + own material (glow = vertex colour R x heat), child of core_drum; hide it (and core_fuel) = empty basket.
#  - core_fuel: two sticks lying in the basket, own mesh, child of core_drum.
#  - named pivots: pivot_core_hinge (child of torso, on the door pin, local Z = pin axis), pivot_core_lift (child of core_drum, on the carry handle).
# usage: blender -b stoker_G_v11c_tex1024_rig.blend --python rig12.py -- <out.blend> <joints_dir>
import bpy, bmesh, math, sys, os, json, random
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, JD = A[0], A[1]; os.makedirs(JD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene; random.seed(7)
sc.frame_set(1)
def upd(): bpy.context.view_layer.update()
def tris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
T0 = sum(tris(o) for o in OB if o.type == "MESH")
def pmat(n, c, r=0.85, metal=0.0, e=None):
    m = bpy.data.materials.get(n) or bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = metal
    return m
# ---- drum rest, so all local maths is in the rest pose
D = OB["core_drum"]; TO = OB["torso"]
if D.animation_data: DACT = D.animation_data.action; D.animation_data.action = None
else: DACT = None
from mathutils import Quaternion
D.rotation_mode = "QUATERNION"; D.rotation_quaternion = Quaternion(D["rest_q"]); D.location = Vector(D["rest_loc"]); upd()
# ---- torso: liner + soot slot for the old firebox face
soot = pmat("m12_soot", (0.016, 0.014, 0.013), 0.97)
tm = TO.data; tm.materials.append(soot); SI = len(tm.materials) - 1
FB = [i for i, m in enumerate(tm.materials) if m and m.name == "m11c_atlas_m6firebox"]
nfb = 0
for p in tm.polygons:
    if p.material_index in FB: p.material_index = SI; nfb += 1
bm = bmesh.new(); bm.from_mesh(tm); TI = TO.matrix_world.inverted()
SEG, RL, YA, YB, ZC = 12, 0.098, -0.113, -0.044, 0.71              # world: socket r 0.102, y -0.108..-0.044, centre z 0.71
ra = [bm.verts.new(TI @ Vector((RL * math.cos(2 * math.pi * i / SEG), YA, ZC + RL * math.sin(2 * math.pi * i / SEG)))) for i in range(SEG)]
rb = [bm.verts.new(TI @ Vector((RL * math.cos(2 * math.pi * i / SEG), YB, ZC + RL * math.sin(2 * math.pi * i / SEG)))) for i in range(SEG)]
LIN = []
for i in range(SEG):
    j = (i + 1) % SEG; f = bm.faces.new((ra[i], rb[i], rb[j], ra[j])); f.material_index = SI; LIN.append(f)
bmesh.ops.recalc_face_normals(bm, faces=LIN)
cen = TI @ Vector((0, (YA + YB) / 2, ZC))
for f in LIN:                                                         # faces point inward (seen from the open front)
    if f.normal.dot(cen - f.calc_center_median()) < 0: f.normal_flip()
bm.to_mesh(tm); bm.free()
# ---- drum: cut dome + lozenge, add the cage basket
me = D.data; bm = bmesh.new(); bm.from_mesh(me)
cut = {i for i, m in enumerate(me.materials) if m and m.name.startswith(("c6dark", "c6emb"))}
cf = [f for f in bm.faces if f.material_index in cut]; T_CUT = sum(len(f.verts) - 2 for f in cf)
bmesh.ops.delete(bm, geom=cf, context="FACES"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
iron = pmat("c12_basket_iron", (0.035, 0.033, 0.032), 0.7, 0.6); bsoot = pmat("c12_basket_soot", (0.015, 0.013, 0.012), 0.95)
me.materials.append(iron); II = len(me.materials) - 1; me.materials.append(bsoot); BI = len(me.materials) - 1
CX, Y0, Y1, R = -0.124, -0.022, 0.10, 0.082
def P(x, y, z): return bm.verts.new((x, y, z))
BAS = []
for i in range(8):                                                    # bars: open triangular prisms along the drum axis
    a = 2 * math.pi * (i + 0.5) / 8; c = (CX + R * math.cos(a), R * math.sin(a))
    cs = [(c[0] + 0.006 * math.cos(a + k * 2.0944), c[1] + 0.006 * math.sin(a + k * 2.0944)) for k in range(3)]
    va = [P(x, Y0, z) for x, z in cs]; vb = [P(x, Y1, z) for x, z in cs]
    for k in range(3): BAS.append((bm.faces.new((va[k], va[(k + 1) % 3], vb[(k + 1) % 3], vb[k])), II))
for yh in (Y0 + 0.012, Y1 - 0.004):                                   # hoops: thin closed square-section rings
    rings = []
    for (rr, dy) in ((R + 0.004, -0.004), (R + 0.004, 0.004), (R - 0.004, 0.004), (R - 0.004, -0.004)):
        rings.append([P(CX + rr * math.cos(2 * math.pi * i / 8), yh + dy, rr * math.sin(2 * math.pi * i / 8)) for i in range(8)])
    for s in range(4):
        r0, r1 = rings[s], rings[(s + 1) % 4]
        for i in range(8): BAS.append((bm.faces.new((r0[i], r0[(i + 1) % 8], r1[(i + 1) % 8], r1[i])), II))
bp = [P(CX + R * 0.98 * math.cos(2 * math.pi * i / 8), Y0, R * 0.98 * math.sin(2 * math.pi * i / 8)) for i in range(8)]
BAS.append((bm.faces.new(bp), BI))                                    # sooted back plate behind the grille
for f, mi in BAS: f.material_index = mi
bf = [f for f, _ in BAS]; bmesh.ops.recalc_face_normals(bm, faces=bf); bmesh.ops.triangulate(bm, faces=[f for f in bf if len(f.verts) > 4])
bm.to_mesh(me); bm.free()
# ---- embers (own mesh, own material, vertex colour R = glow share) and fuel sticks
em = pmat("c12_embers", (0.05, 0.02, 0.01), 0.7)
nt = em.node_tree; b = nt.nodes["Principled BSDF"]; at = nt.nodes.new("ShaderNodeAttribute"); at.attribute_name = "glow"
hv = nt.nodes.new("ShaderNodeValue"); hv.name = hv.label = "heat"; hv.outputs[0].default_value = 1.0
mu = nt.nodes.new("ShaderNodeMath"); mu.operation = "MULTIPLY"; nt.links.new(at.outputs["Fac"], mu.inputs[0]); nt.links.new(hv.outputs[0], mu.inputs[1])
b.inputs["Emission Color"].default_value = (1.0, 0.20, 0.02, 1); nt.links.new(mu.outputs[0], b.inputs["Emission Strength"])
def octa(bm, c, r, sc_):
    vs = [bm.verts.new(c + Vector(d) * r * Vector(sc_)) for d in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))]
    F = [(0, 2, 4), (2, 1, 4), (1, 3, 4), (3, 0, 4), (2, 0, 5), (1, 2, 5), (3, 1, 5), (0, 3, 5)]
    return vs, [bm.faces.new([vs[i] for i in f]) for f in F]
def new_obj(name, mat):
    m = bpy.data.meshes.new(name); o = OB.new(name, m); sc.collection.objects.link(o); o.parent = D; o.matrix_parent_inverse = Matrix(); m.materials.append(mat); return o
EO = new_obj("core_embers", em); bm = bmesh.new(); GLOW = []
for i in range(10):
    r = random.uniform(0.012, 0.02); a = random.uniform(math.radians(200), math.radians(340)); rr = random.uniform(0.0, R - r - 0.01)
    c = Vector((CX + rr * math.cos(a), random.uniform(Y0 + 0.02, Y1 - 0.012), max(rr * math.sin(a), -R + r + 0.008)))
    vs, fs = octa(bm, c, r, (1, random.uniform(0.7, 1.2), random.uniform(0.6, 0.9))); GLOW.append((fs, random.choice((1.0, 0.45, 0.45, 0.0))))
STK = ((-0.02, -0.035, 15, 8), (0.025, -0.02, -20, -12))
def stick_axis(dx, z, ry, rz):
    M = Matrix.Translation((CX + dx, (Y0 + Y1) / 2 + 0.01, z)) @ Matrix.Rotation(math.radians(rz), 4, "Z") @ Matrix.Rotation(math.radians(90 + ry), 4, "X")
    return M
for s in STK:                                                         # glowing tip on each stick end
    M = stick_axis(*s); vs, fs = octa(bm, M @ Vector((0, 0, -0.07)), 0.014, (1, 1, 1)); GLOW.append((fs, 1.0))
bm.to_mesh(EO.data); bm.free()
ca = EO.data.color_attributes.new("glow", "FLOAT_COLOR", "CORNER")
for fs_i, (fs, g) in enumerate(GLOW):
    pass
fi = 0
for fs, g in GLOW:
    for _ in fs:
        p = EO.data.polygons[fi]
        for li in p.loop_indices: ca.data[li].color = (g, g, g, 1)
        fi += 1
wood = pmat("c12_fuel_wood", (0.16, 0.10, 0.06), 0.85)
FO = new_obj("core_fuel", wood); bm = bmesh.new()
for s in STK:
    M = stick_axis(*s); r = 0.012
    va = [bm.verts.new(M @ Vector((r * math.cos(k * 2.0944), r * math.sin(k * 2.0944), -0.075))) for k in range(3)]
    vb = [bm.verts.new(M @ Vector((r * math.cos(k * 2.0944), r * math.sin(k * 2.0944), 0.075))) for k in range(3)]
    for k in range(3): bm.faces.new((va[k], va[(k + 1) % 3], vb[(k + 1) % 3], vb[k]))
    bm.faces.new(va[::-1]); bm.faces.new(vb)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bm.to_mesh(FO.data); bm.free()
for o in (EO, FO):
    o["joint_parent"] = "core_drum"; o["joint_kind"] = "fixed"; o["joint_axis"] = "+Z"
# ---- named pivots
dmw = D.matrix_world
H = OB.new("pivot_core_hinge", None); sc.collection.objects.link(H); H.empty_display_type = "SINGLE_ARROW"; H.empty_display_size = 0.12
H.parent = TO; H.matrix_world = dmw.copy(); H["note"] = "door pin of core_drum: local Z = pin axis; 0 = shut, opens to 150 deg (same as core_drum's joint)"
hv_ = [v.co for v in me.vertices if v.co.z > 0.115]
hc = sum(hv_, Vector()) / len(hv_); hc.z = max(v.z for v in hv_)
L = OB.new("pivot_core_lift", None); sc.collection.objects.link(L); L.empty_display_type = "PLAIN_AXES"; L.empty_display_size = 0.05
L.parent = D; L.matrix_parent_inverse = Matrix(); L.location = hc; L["note"] = "carry handle top: grip point when the core is lifted off (unparent core_drum from torso, parent to the hand here)"
upd()
if DACT: D.animation_data.action = DACT
sc.frame_set(1); upd()
T1 = sum(tris(o) for o in OB if o.type == "MESH"); TS = tris(OB["stick"])
CNT = {"tris_v11c": T0, "tris_v12": T1, "tris_v12_without_held_stick": T1 - TS, "cut_dome_and_lozenge": T_CUT, "basket": sum(len(f.vertices) - 2 for f in me.polygons if f.material_index in (II, BI)),
       "liner": SEG * 2, "embers": tris(EO), "fuel": tris(FO), "firebox_faces_to_soot": nfb, "player_budget": 7452,
       "hinge_world": [round(v, 4) for v in H.matrix_world.translation], "lift_world": [round(v, 4) for v in L.matrix_world.translation]}
print("COUNT", CNT)
# ---- joint table v12 (v10b table + new parts)
J = json.load(open("D:/Game Dev/Dopamine Factory/ArtSource/Board/Mob/stoker_look_v10/v10b/joints_v10b.json"))
J["model"] = "ArtSource/Characters/Stoker/G/stoker_G_v12_rig.blend"; J["tris_total_without_stick"] = T1 - TS; J["tris_total_with_stick"] = T1
for j in J["joints"]:
    if j["part"] in OB and OB[j["part"]].type == "MESH": j["tris"] = tris(OB[j["part"]])
    if j["part"] == "core_drum": j["note"] = "the core is a door: vertical side pin, 0 = shut, opens to 150. Grille + fan + ember basket are one mesh; lift off = unparent from torso at pivot_core_lift."
J["joints"] += [
    {"part": "core_embers", "parent": "core_drum", "kind": "fixed", "local_axis": "-", "limits_deg": None, "tris": tris(EO), "note": "embers in the basket, own material c12_embers: emission = vertex colour R (glow share) x heat. Hide = empty basket."},
    {"part": "core_fuel", "parent": "core_drum", "kind": "fixed", "local_axis": "-", "limits_deg": None, "tris": tris(FO), "note": "two sticks lying in the basket (fed wood). Hide = no fuel."},
    {"part": "pivot_core_hinge", "parent": "torso", "kind": "pivot", "local_axis": "+Z", "limits_deg": [0, 150], "pivot_world_rest_m": CNT["hinge_world"], "tris": 0, "note": "empty on the door pin (same place as core_drum's origin)."},
    {"part": "pivot_core_lift", "parent": "core_drum", "kind": "pivot", "local_axis": "-", "limits_deg": None, "pivot_world_rest_m": CNT["lift_world"], "tris": 0, "note": "empty on the carry handle top: where the hand grips when the core is lifted off."}]
J["joints"].sort(key=lambda j: j["part"]); J["counts_v12"] = CNT
json.dump(J, open(f"{JD}/joints_v12.json", "w"), indent=1)
md = ["# Stoker v12 rig: joint table (MOB-RIG-2)", "", "Units: metres and degrees. Z is up, the robot faces -Y, and left is +X. Each part's origin is on its pivot. Pose = rest_q @ rotation(local axis, angle).", "",
      f"Triangles: {T1 - TS} without the held stick, {T1} with it (player budget 7,452). v11c was {T0}.", "",
      "| Joint (part) | Parent | Kind | Local axis | Limits (deg) | Tris | Note |", "|---|---|---|---|---|---|---|"]
for j in J["joints"]:
    lim = "-" if not j.get("limits_deg") else f"{j['limits_deg'][0]} .. {j['limits_deg'][1]}"
    md.append(f"| {j['part']} | {j['parent']} | {j['kind']} | {j['local_axis']} | {lim} | {j.get('tris', '-')} | {j['note']} |")
md += ["", "## Lengths", "", "| Measure | Value |", "|---|---|"] + [f"| {k} | {v} |" for k, v in J["lengths"].items()]
open(f"{JD}/joints_v12.md", "w", encoding="utf-8").write("\n".join(md) + "\n")
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True)
print("SAVED", OUTB)
