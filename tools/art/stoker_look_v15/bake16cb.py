# BAKE-1 step 2 (v16cb): bake the data maps of the v16c low, unchanged (same set as tex16c.py, the UV is NOT redone), then bake the
# pass-3 high onto it: tangent normal, AO and a convex / concave curvature mask (high-poly pointiness), part by part, each part only from its own
# high pieces (the part, its welds, rivets, ribs, bolts, hubs, ...), plus a height map (high surface minus low surface along the low normal, metres). Cycles, for baking only. The right twins share the left islands: left only.
# The grade (grade_proc.py) reads: normal = the high normal, ao = low AO x high AO (x concave), edge = max(low bevel edge x 0.5, high convex).
# usage: blender -b <v16c data/rig_uv.blend> --python bake16cb.py -- <datadir> <high.blend> <v16c bake_info.json> [SRC=2048]
import bpy, bmesh, math, sys, os, json
import numpy as np
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT, HIGH, OLDINFO = A[0], A[1], A[2]; SRC = int(A[3]) if len(A) > 3 else 2048
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects; sc.frame_set(1)
PH = "D:/Game Dev/Dopamine Factory/ArtSource/_PhotoSource/ambientCG/Metal063/Metal063_1K-JPG_"
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import uv16c
ALLMESH = sorted([o for o in OB if o.type == "MESH" and not o.hide_render and o.name != "embers"], key=lambda o: o.name)
TW = {}
for b_ in uv16c.SHARE:
    l, r = OB.get(b_ + "_L"), OB.get(b_ + "_R")
    if l and r: TW[r.name] = l.name
MESH = [o for o in ALLMESH if o.name not in TW]                     # bake the left twins only
SAVED_PI = {o.name: o.pass_index for o in OB if o.type == "MESH"}
for o in OB:
    if o.type == "MESH": o.pass_index = 0
for i, o in enumerate(MESH): o.pass_index = i + 1
PART = {o.name: o.pass_index for o in MESH}
# ---- 2. bake helpers
sc.render.engine = "CYCLES"; sc.cycles.device = "CPU"; sc.render.bake.margin = 8; sc.render.bake.use_clear = True
MATS = sorted({m for o in MESH for m in o.data.materials if m is not None}, key=lambda m: m.name)
for m in MATS:                                                     # snow on up faces off
    for n in m.node_tree.nodes:
        if n.type == "MAP_RANGE" and n.inputs[0].is_linked and n.inputs[0].links[0].from_node.type == "MATH" and n.inputs[0].links[0].from_node.operation == "MULTIPLY_ADD":
            n.inputs[3].default_value = 0.0; n.inputs[4].default_value = 0.0
IM = bpy.data.images.new("bk", SRC, SRC, alpha=False, float_buffer=True); IM.colorspace_settings.name = "Non-Color"
for m in MATS:
    nt = m.node_tree; tn = nt.nodes.new("ShaderNodeTexImage"); tn.name = "BAKE_T"; tn.image = IM; tn.select = True; nt.nodes.active = tn
def out_node(nt): return [n for n in nt.nodes if n.type == "OUTPUT_MATERIAL"][0]
def bake(name, typ="EMIT", samples=4, **kw):
    sc.cycles.samples = samples; bpy.ops.object.select_all(action="DESELECT")
    for o in MESH: o.select_set(True)
    bpy.context.view_layer.objects.active = MESH[0]; bpy.ops.object.bake(type=typ, **kw)
    a = np.array(IM.pixels[:], dtype=np.float32).reshape(SRC, SRC, 4)[..., :3]; np.save(f"{OUT}/{name}.npy", a.astype(np.float16)); print("BAKED", name, a.mean(axis=(0, 1)))
def emit_from(builder):
    """builder(m, nt) -> output socket (colour/vector/float) or None for a constant 0.5 grey; wires it to an Emission for the bake."""
    keep = []
    for m in MATS:
        nt = m.node_tree; out = out_node(nt); old = out.inputs["Surface"].links[0].from_socket if out.inputs["Surface"].is_linked else None
        em = nt.nodes.new("ShaderNodeEmission"); em.name = "BAKE_E"; s = builder(m, nt)
        if s is None: em.inputs["Color"].default_value = (0.5, 0.5, 0.5, 1)
        elif isinstance(s, tuple): em.inputs["Color"].default_value = (*s, 1)
        else: nt.links.new(s, em.inputs["Color"])
        nt.links.new(em.outputs[0], out.inputs["Surface"]); keep.append((m, old, em))
    return keep
def restore(keep):
    for m, old, em in keep:
        out = out_node(m.node_tree)
        if old: m.node_tree.links.new(old, out.inputs["Surface"])
        for n in [n for n in m.node_tree.nodes if n.name.startswith("BAKE_E") or n.name.startswith("TMP_")]: m.node_tree.nodes.remove(n)
def psock(name):
    def f(m, nt):
        b = nt.nodes.get("Principled BSDF")
        if b is None: return None
        s = b.inputs[name]
        if s.is_linked: return s.links[0].from_socket
        v = s.default_value; return (v, v, v) if isinstance(v, float) else tuple(v[:3])
    return f
def remap(nt, sock, mul=0.5, add=0.5):
    v = nt.nodes.new("ShaderNodeVectorMath"); v.name = "TMP_m"; v.operation = "MULTIPLY_ADD"; nt.links.new(sock, v.inputs[0])
    v.inputs[1].default_value = (mul, mul, mul); v.inputs[2].default_value = (add, add, add); return v.outputs[0]
def geo(nt):
    g = nt.nodes.new("ShaderNodeNewGeometry"); g.name = "TMP_g"; return g
def b_pos(m, nt): return remap(nt, geo(nt).outputs["Position"])
def b_nrmw(m, nt): return remap(nt, geo(nt).outputs["Normal"])
def b_edge(m, nt):
    bv = nt.nodes.new("ShaderNodeBevel"); bv.name = "TMP_b"; bv.samples = 8; bv.inputs["Radius"].default_value = 0.006
    d = nt.nodes.new("ShaderNodeVectorMath"); d.name = "TMP_d"; d.operation = "DOT_PRODUCT"; nt.links.new(bv.outputs[0], d.inputs[0]); nt.links.new(geo(nt).outputs["Normal"], d.inputs[1])
    s = nt.nodes.new("ShaderNodeMath"); s.name = "TMP_s"; s.operation = "SUBTRACT"; s.inputs[0].default_value = 1.0; nt.links.new(d.outputs["Value"], s.inputs[1])
    k = nt.nodes.new("ShaderNodeMath"); k.name = "TMP_k"; k.operation = "MULTIPLY"; k.inputs[1].default_value = 8.0; k.use_clamp = True; nt.links.new(s.outputs[0], k.inputs[0])
    return k.outputs[0]
def b_height(m, nt):
    bp = [n for n in nt.nodes if n.type == "BUMP"]
    if not bp or not bp[0].inputs["Height"].is_linked: return None
    return remap(nt, bp[0].inputs["Height"].links[0].from_socket, 0.25, 0.5)
def b_part(m, nt):
    oi = nt.nodes.new("ShaderNodeObjectInfo"); oi.name = "TMP_o"; d = nt.nodes.new("ShaderNodeMath"); d.name = "TMP_p"; d.operation = "DIVIDE"; d.inputs[1].default_value = 64.0
    nt.links.new(oi.outputs["Object Index"], d.inputs[0]); return d.outputs[0]
def photo(kind):
    def f(m, nt):
        tc = nt.nodes.new("ShaderNodeTexCoord"); tc.name = "TMP_tc"; mp = nt.nodes.new("ShaderNodeMapping"); mp.name = "TMP_mp"; mp.inputs["Scale"].default_value = (1.6, 1.6, 1.6)
        nt.links.new(tc.outputs["Object"], mp.inputs[0]); t = nt.nodes.new("ShaderNodeTexImage"); t.name = "TMP_ph"
        t.image = bpy.data.images.get(f"ph_{kind}") or bpy.data.images.load(PH + ("Color.jpg" if kind == "c" else "Roughness.jpg")); t.image.name = f"ph_{kind}"
        t.image.colorspace_settings.name = "sRGB" if kind == "c" else "Non-Color"; t.projection = "BOX"; t.projection_blend = 0.25; nt.links.new(mp.outputs[0], t.inputs[0])
        return t.outputs[0]
    return f
for name, b, smp in (("proc", psock("Base Color"), 12), ("rough", psock("Roughness"), 4), ("metal", psock("Metallic"), 4), ("pos", b_pos, 1), ("nrmw", b_nrmw, 1),
                     ("edge", b_edge, 16), ("height", b_height, 8), ("part", b_part, 1), ("phc", photo("c"), 4), ("phr", photo("r"), 4)):
    k = emit_from(b); bake(name, samples=smp); restore(k)
bake("normal", "NORMAL", 12, normal_space="TANGENT")
k = emit_from(lambda m, nt: geo(nt).outputs["Position"]); bake("pos_tmp", samples=1); restore(k)
PLO = np.array(IM.pixels[:], dtype=np.float32).reshape(SRC, SRC, 4)[..., :3].copy(); os.remove(f"{OUT}/pos_tmp.npy")
bake("ao", "AO", 32)
# ---- 3. the high (pass 3), appended into its own collection
with bpy.data.libraries.load(HIGH, link=False) as (src, dst): dst.objects = list(src.objects)
HC = bpy.data.collections.new("HIGH"); sc.collection.children.link(HC); HI = {}
low_names = sorted(PART, key=len, reverse=True)
for o in dst.objects:
    if o is None: continue
    HC.objects.link(o)
    if o.type != "MESH": continue
    nm = o.name.rsplit(".", 1)[0] if o.name[-4:-3] == "." and o.name[-3:].isdigit() else o.name
    own = next((p for p in low_names if nm == p or nm.startswith(p + "_")), None)
    if own is None: continue
    HI.setdefault(own, []).append(o)
print("HIGH pieces", {k: len(v) for k, v in HI.items()})
dg = bpy.context.evaluated_depsgraph_get()
CURV = bpy.data.materials.new("HI_curv"); CURV.use_nodes = True; nt = CURV.node_tree; out = out_node(nt)
gn = nt.nodes.new("ShaderNodeNewGeometry"); sep = nt.nodes.new("ShaderNodeCombineColor"); em = nt.nodes.new("ShaderNodeEmission")
cx = nt.nodes.new("ShaderNodeMapRange"); cx.inputs[1].default_value = 0.51; cx.inputs[2].default_value = 0.58; cx.clamp = True
cv = nt.nodes.new("ShaderNodeMapRange"); cv.inputs[1].default_value = 0.49; cv.inputs[2].default_value = 0.42; cv.clamp = True
nt.links.new(gn.outputs["Pointiness"], cx.inputs[0]); nt.links.new(gn.outputs["Pointiness"], cv.inputs[0])
nt.links.new(cx.outputs[0], sep.inputs[0]); nt.links.new(cv.outputs[0], sep.inputs[1]); nt.links.new(sep.outputs[0], em.inputs[0]); nt.links.new(em.outputs[0], out.inputs["Surface"])
POSM = bpy.data.materials.new("HI_pos"); POSM.use_nodes = True; nt = POSM.node_tree; out = out_node(nt)
pg = nt.nodes.new("ShaderNodeNewGeometry"); pe = nt.nodes.new("ShaderNodeEmission"); nt.links.new(pg.outputs["Position"], pe.inputs[0]); nt.links.new(pe.outputs[0], out.inputs["Surface"])
PLAIN = bpy.data.materials.new("HI_plain"); PLAIN.use_nodes = True     # the high's own materials carry v16c normal/bump maps: they must not reach the bake
for o in HC.objects:
    if o.type != "MESH": continue
    if not o.material_slots: o.data.materials.append(PLAIN)
    for s_ in o.material_slots: s_.link = "OBJECT"; s_.material = PLAIN
HMAT = {o.name: [s.material for s in o.material_slots] for o in HC.objects if o.type == "MESH"}
partmap = np.rint(np.load(f"{OUT}/part.npy").astype(np.float32)[..., 0] * 64).astype(int)
def bake_part(P, typ, samples, **kw):
    sc.cycles.samples = samples; bpy.ops.object.select_all(action="DESELECT")
    for h in HI.get(P.name, []): h.select_set(True)
    P.select_set(True); bpy.context.view_layer.objects.active = P
    bpy.ops.object.bake(type=typ, use_selected_to_active=True, cage_extrusion=0.025, max_ray_distance=0.045, margin=8, use_clear=True, **kw)
    return np.array(IM.pixels[:], dtype=np.float32).reshape(SRC, SRC, 4)[..., :3]
PHI = PLO.copy(); NH = np.load(f"{OUT}/normal.npy").astype(np.float32); AH = np.ones((SRC, SRC), np.float32); CX = np.zeros((SRC, SRC), np.float32); CV = np.zeros((SRC, SRC), np.float32)
for o in ALLMESH:                                                  # the low parts must not shadow the high in its AO
    o.visible_diffuse = o.visible_glossy = o.visible_shadow = o.visible_transmission = o.visible_volume_scatter = False
import time; t0 = time.time()
ONLYP = [x for x in os.environ.get("ONLYPART", "").split(",") if x]
for P in MESH:
    if ONLYP and P.name not in ONLYP: continue
    if P.name not in HI: print("NO HIGH for", P.name); continue
    m = partmap == PART[P.name]
    a = bake_part(P, "NORMAL", 1, normal_space="TANGENT"); NH[m] = a[m]
    print("CHK", P.name, int(m.sum()), a[m].mean(0).round(3), round(float((a[m][:, 2] > 0.9).mean()), 3), "img mean", a.reshape(-1, 3).mean(0).round(3))
    a = bake_part(P, "AO", 24); AH[m] = a[m][:, 0]
    for h in HI[P.name]:
        for s in h.material_slots: s.material = CURV
        if not h.material_slots: h.data.materials.append(CURV)
    a = bake_part(P, "EMIT", 1); CX[m] = a[m][:, 0]; CV[m] = a[m][:, 1]
    for h in HI[P.name]:
        for s_ in h.material_slots: s_.material = POSM
    a = bake_part(P, "EMIT", 1); PHI[m] = a[m]
    for h in HI[P.name]:
        for s, mt in zip(h.material_slots, HMAT[h.name]): s.material = mt
    print("BAKED_HI", P.name, round(time.time() - t0, 1), "s")
np.save(f"{OUT}/normal_lo.npy", np.load(f"{OUT}/normal.npy")); np.save(f"{OUT}/ao_lo.npy", np.load(f"{OUT}/ao.npy")); np.save(f"{OUT}/edge_lo.npy", np.load(f"{OUT}/edge.npy"))
NW = np.load(f"{OUT}/nrmw.npy").astype(np.float32) * 2 - 1; NW /= np.maximum(np.linalg.norm(NW, axis=-1, keepdims=True), 1e-6)
HT = ((PHI - PLO) * NW).sum(-1); HT = np.clip(HT, -0.03, 0.03)          # metres, + = the high stands out of the low surface
np.save(f"{OUT}/height_hi.npy", HT.astype(np.float32)); print("HEIGHT range mm", float(np.percentile(HT, 1)) * 1000, float(np.percentile(HT, 99)) * 1000)
np.save(f"{OUT}/normal_hi.npy", NH.astype(np.float16)); np.save(f"{OUT}/ao_hi.npy", AH.astype(np.float16)); np.save(f"{OUT}/curv_hi.npy", np.stack([CX, CV, np.zeros_like(CX)], -1).astype(np.float16))
for o in ALLMESH:
    o.visible_diffuse = o.visible_glossy = o.visible_shadow = o.visible_transmission = o.visible_volume_scatter = True
for o in list(HC.objects): bpy.data.objects.remove(o)
bpy.data.collections.remove(HC)
for m in MATS:
    t = m.node_tree.nodes.get("BAKE_T")
    if t: m.node_tree.nodes.remove(t)
bpy.data.images.remove(IM); sc.render.engine = "BLENDER_EEVEE"
OI = json.load(open(OLDINFO)); UVI = {}
try: UVI = {}
except Exception: pass
ORG = {o.name: [round(v, 4) for v in o.matrix_world.translation] for o in MESH}
json.dump({"ring": OI["ring"], "src": SRC, "part_index": PART, "origins": ORG, "per_part_texels_per_m_at_1024": UVI.get("per_part_texels_per_m_at_1024", OI["per_part_texels_per_m_at_1024"]),
           "uv_used": UVI.get("footprint", OI.get("uv_used")), "twins": sorted(TW), "mesh_names": sorted(o.name for o in MESH)}, open(f"{OUT}/bake_info.json", "w"), indent=1)
for o in OB:
    if o.type == "MESH": o.pass_index = SAVED_PI.get(o.name, 0)
for i, o in enumerate(MESH): o.pass_index = i + 1
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/rig_uv.blend", copy=True)
print("DONE")
