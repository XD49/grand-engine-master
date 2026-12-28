# MOB-LOOK-1 (Lead 12-15) step 1 of 3 = unwrap + bake data maps for the approved v15 mesh (v15e: hands centred). Cycles for baking only.
# Same as tex14.py, but every body part goes into ONE atlas (one UV set "atlas"): all faces on m14_body, m14_iron, m12_soot and the basket bars.
# The clean grille ring's glow faces (front face of the 24 recessed spans) are put back on m14_grille_glow first (the weld left them on m14_body).
# Embers, fuel and the stick keep their own small materials and are not baked.
# usage: blender -b stoker_G_v15e_rig.blend --python tex15.py -- <outdir> [SRC=2048]
import bpy, bmesh, math, sys, os, json
import numpy as np
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT = A[0]; SRC = int(A[1]) if len(A) > 1 else 2048
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
PH = "D:/Game Dev/Dopamine Factory/ArtSource/_PhotoSource/ambientCG/Metal063/Metal063_1K-JPG_"
sc.frame_set(1)
NOBAKE = {"embers"}                                                # v15f (MOB-LOOK-1b): the fuel and the stick go on the atlas too
MESH = sorted([o for o in OB if o.type == "MESH" and not o.hide_render and o.name not in NOBAKE], key=lambda o: o.name)
# ---- 0. glow faces on the grille ring -> m14_grille_glow
G = OB["grille_door"]; me = G.data
if "m14_grille_glow" not in [m.name for m in me.materials if m]: me.materials.append(bpy.data.materials["m14_grille_glow"])
GI = [m.name if m else "" for m in me.materials].index("m14_grille_glow"); NG = 0
for p in me.polygons:
    c = p.center; r = math.hypot(c.x + 0.143, c.z)
    if p.normal.y < -0.99 and -0.0085 < c.y < -0.0075 and 0.091 < r < 0.1235: p.material_index = GI; NG += 1
print("GLOW faces", NG)
GW = G.matrix_world; RING = {"c": [round(v, 5) for v in GW @ Vector((-0.143, 0, 0))], "axis": [round(v, 5) for v in (GW.to_3x3() @ Vector((0, 1, 0))).normalized()],
                         "r_in": 0.0920, "r_out": 0.1225}                                   # the glow ring (world, rest) for the grade's glow map
# ---- 0b. wrist collars smooth-shaded: a flat collar facet caught the sun's mirror angle and lit up as one white square (MOB-LOOK-1b)
for s_ in "LR":
    F = OB["forearm_" + s_]; hp = OB["hand_" + s_].location; fm = F.data
    ax = (fm.polygons[min(range(len(fm.polygons)), key=lambda i: (fm.polygons[i].center - hp).length)].normal).normalized()   # the collar's end cap
    sel = {p.index for p in fm.polygons if (p.center - hp).length < 0.04 and abs(p.normal.dot(ax)) < 0.45 and p.area > 1e-4}
    for p in fm.polygons: p.use_smooth = p.index in sel
    for e in fm.edges:
        fs = [p.index for p in fm.polygons if e.key in p.edge_keys]
        if sum(f in sel for f in fs) == 1: e.use_edge_sharp = True
    print("COLLAR", s_, "smooth faces", len(sel))
    hm = OB["hand_" + s_].data                                                       # v15g: the hand's wrist turntable (12 sides + 2 chamfer rings) too:
    hs = {p.index for p in hm.polygons if p.center.z < 0.006 and abs(p.normal.z) < 0.8}   # a flat side facet glinted as a bright sliver below the collar
    for p in hm.polygons: p.use_smooth = p.index in hs
    for e in hm.edges:
        fs = [p.index for p in hm.polygons if e.key in p.edge_keys]
        if sum(f in hs for f in fs) == 1: e.use_edge_sharp = True
    print("TURNTABLE", s_, "smooth faces", len(hs))
CUT = []
for c in CUT: c.hide_render = False
MESH += CUT
SAVED_PI = {o.name: o.pass_index for o in OB if o.type == "MESH"}
for o in OB:
    if o.type == "MESH": o.pass_index = 0
for i, o in enumerate(MESH): o.pass_index = i + 1
PART = {o.name: o.pass_index for o in MESH}
# ---- 1. UVs: unwrap all but the matched R twins, pack, then copy L -> R
TWIN = {}                                                          # v15: no L->R UV copy (same loop counts but not the same loop order: copied UVs came out scrambled)
for o in ([] if True else MESH):
    if o.name.endswith("_R"):
        l = OB.get(o.name[:-2] + "_L")
        if l and len(l.data.loops) == len(o.data.loops) and len(l.data.polygons) == len(o.data.polygons): TWIN[o] = l
UNW = [o for o in MESH if o not in TWIN]
print("TWINS shared", len(TWIN), "unwrapped", len(UNW))
for o in MESH:
    uv = o.data.uv_layers.get("atlas") or o.data.uv_layers.new(name="atlas"); o.data.uv_layers.active = uv; uv.active_render = True
bpy.ops.object.select_all(action="DESELECT")
for o in UNW: o.select_set(True)
bpy.context.view_layer.objects.active = UNW[0]
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.002, scale_to_bounds=False, correct_aspect=True)
bpy.ops.object.mode_set(mode="OBJECT")
SMALL, SHRINK = 0.0035, 0.4; NSMALL = 0
for o in UNW:
    bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv["atlas"]; seen = set(); S = o.matrix_world.to_scale()
    for f0 in bm.faces:
        if f0 in seen: continue
        comp, st = [], [f0]
        while st:
            f = st.pop()
            if f in seen: continue
            seen.add(f); comp.append(f); st += [g for e in f.edges for g in e.link_faces if g not in seen]
        if sum(f.calc_area() for f in comp) * S.x * S.y < SMALL:
            NSMALL += 1; ls = [l for f in comp for l in f.loops]; cen = sum((l[uvl].uv for l in ls), ls[0][uvl].uv * 0) / len(ls)
            for l in ls: l[uvl].uv = cen + (l[uvl].uv - cen) * SHRINK
    bm.to_mesh(o.data); bm.free()
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
try: bpy.ops.uv.pack_islands(rotate=True, margin=0.0015, shape_method="CONCAVE")
except TypeError: bpy.ops.uv.pack_islands(rotate=True, margin=0.0015)
bpy.ops.object.mode_set(mode="OBJECT")
for r, l in TWIN.items():
    a = np.zeros(len(l.data.loops) * 2, np.float32); l.data.uv_layers["atlas"].data.foreach_get("uv", a); r.data.uv_layers["atlas"].data.foreach_set("uv", a)
A3 = AUV = 0.0; PER = {}
for o in MESH:
    me = o.data; M = o.matrix_world; uvl = me.uv_layers["atlas"].data; a3o = auo = 0.0
    for p in me.polygons:
        vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uvl[li].uv for li in p.loop_indices]
        for k in range(1, len(vs) - 1):
            t3 = ((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2; a, b = us[k] - us[0], us[k + 1] - us[0]; tu = abs(a.x * b.y - a.y * b.x) / 2
            a3o += t3; auo += tu
            if o not in TWIN: A3 += t3; AUV += tu
    PER[o.name] = round(math.sqrt(auo / max(a3o, 1e-9)) * 1024, 1)
print("PER-PART texels/m at 1024", PER); print("UV used", round(AUV, 3), "SMALL", NSMALL)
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
bake("ao", "AO", 32)
for m in MATS:
    t = m.node_tree.nodes.get("BAKE_T")
    if t: m.node_tree.nodes.remove(t)
for c in CUT: c.hide_render = True
bpy.data.images.remove(IM); sc.render.engine = "BLENDER_EEVEE"
ORG = {o.name: [round(v, 4) for v in o.matrix_world.translation] for o in MESH}
json.dump({"ring": RING, "src": SRC, "part_index": PART, "origins": ORG, "per_part_texels_per_m_at_1024": PER, "uv_used": round(AUV, 3), "twins": sorted(r.name for r in TWIN),
           "mesh_names": sorted(o.name for o in MESH)},
          open(f"{OUT}/bake_info.json", "w"), indent=1)
for o in OB:
    if o.type == "MESH": o.pass_index = SAVED_PI.get(o.name, 0)
for i, o in enumerate(MESH): o.pass_index = i + 1
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/rig_uv.blend", copy=True)
print("DONE")
