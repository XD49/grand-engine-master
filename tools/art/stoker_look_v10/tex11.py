# MOB-LOOK-8 v11 texture test (Lead 12-15): bake the v10b fire maker's procedural look into one real PBR atlas.
# All parts share one UV atlas. Cycles bake (texture baking only) at SRC px: albedo, roughness, metallic, tangent normal
# (the shader's seams, weld beads, rivets, dents, scratches -> normal map), AO. Snow-on-up-faces is switched off for the bake.
# Albedo grade: washed-out grey (saturation x0.3, dark lift so forged steel never goes near-black) x baked AO.
# Core materials (c6*) and the wood stick are NOT re-materialed: the core stays the only saturated thing.
# Outputs <texdir>/stoker_v11_<map>_<res>.png for res in SRC, 512, 128, and <out.blend> wired to the RES maps (bilinear).
# usage: blender -b stoker_G_v10b_rig.blend --python tex11.py -- <texdir> <out.blend> [SRC=1024] [RES=128]
import bpy, bmesh, math, sys, os, json
import numpy as np
A = sys.argv[sys.argv.index("--") + 1:]; TEX, OUTB = A[0], A[1]; SRC = int(A[2]) if len(A) > 2 else 1024; RES = int(A[3]) if len(A) > 3 else 128
os.makedirs(TEX, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
MESH = [o for o in OB if o.type == "MESH" and not o.hide_render and not o.name.startswith("REF_")]
CORE = lambda m: m is not None and m.name.startswith(("c6", "m6wood"))      # kept as is: the core (only saturated thing) and the wooden stick
CUT = sorted({md.object for o in MESH for md in o.modifiers if md.type == "BOOLEAN" and md.object}, key=lambda o: o.name)   # socket cutter: its faces end up in the torso
for c in CUT: c.hide_render = False                                   # baked like a part, hidden again before saving
MESH += CUT
print("MESH", len(MESH))
# ---- 1. one atlas UV over every part
for o in MESH:
    uv = o.data.uv_layers.get("atlas") or o.data.uv_layers.new(name="atlas"); o.data.uv_layers.active = uv; uv.active_render = True
bpy.ops.object.select_all(action="DESELECT")
for o in MESH: o.select_set(True)
bpy.context.view_layer.objects.active = MESH[0]
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(50), island_margin=0.004, scale_to_bounds=False, correct_aspect=True)
# small loose pieces (bolts, lugs, pins: < SMALL m2 each) get SHRINK x the texel density so the shell and limbs get the space
SMALL, SHRINK = 0.0035, 0.4
bpy.ops.object.mode_set(mode="OBJECT"); NSMALL = 0
for o in MESH:
    bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv["atlas"]; bm.faces.ensure_lookup_table(); seen = set(); S = o.matrix_world.to_scale()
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
print("SMALL pieces shrunk", NSMALL)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
bpy.ops.uv.pack_islands(rotate=True, margin=0.003)
bpy.ops.object.mode_set(mode="OBJECT")
# texel density: world area vs uv area
A3 = AUV = 0.0; PER = {}
dg = bpy.context.evaluated_depsgraph_get()
for o in MESH:
    a3o = auo = 0.0
    me = o.data; M = o.matrix_world; uvl = me.uv_layers["atlas"].data
    for p in me.polygons:
        vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uvl[li].uv for li in p.loop_indices]
        for k in range(1, len(vs) - 1):
            t3 = ((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2
            a, b = us[k] - us[0], us[k + 1] - us[0]; tu = abs(a.x * b.y - a.y * b.x) / 2; A3 += t3; AUV += tu; a3o += t3; auo += tu
    PER[o.name] = round(math.sqrt(auo / max(a3o, 1e-9)) * 1024, 1)
DENS = {r: round(math.sqrt(AUV * r * r / A3), 1) for r in (SRC, 1024, 512, 256, 128)}
print("PER-PART texels/m at 1024", PER)
print("AREA m2", round(A3, 3), "uv used", round(AUV, 3), "texels/m", DENS)
# ---- 2. bake setup
sc.render.engine = "CYCLES"; sc.cycles.device = "CPU"; sc.cycles.samples = 12; sc.render.bake.margin = 6; sc.render.bake.use_clear = True
MATS = sorted({m for o in MESH for m in o.data.materials if m is not None}, key=lambda m: m.name)
for m in MATS:                                                     # snow on up faces off (it belongs to the world, not the steel)
    for n in m.node_tree.nodes:
        if n.type == "MAP_RANGE" and n.inputs[0].is_linked and n.inputs[0].links[0].from_node.type == "MATH" and n.inputs[0].links[0].from_node.operation == "MULTIPLY_ADD":
            n.inputs[3].default_value = 0.0; n.inputs[4].default_value = 0.0
IMG = {}
def target(name, noncolor):
    im = bpy.data.images.new(f"bk_{name}", SRC, SRC, alpha=False, float_buffer=True); im.colorspace_settings.name = "Non-Color" if noncolor else "Linear Rec.709"
    for m in MATS:
        nt = m.node_tree; tn = nt.nodes.get("BAKE_T") or nt.nodes.new("ShaderNodeTexImage"); tn.name = "BAKE_T"; tn.image = im
        tn.select = True; nt.nodes.active = tn
    IMG[name] = im; return im
def to_np(im): a = np.array(im.pixels[:], dtype=np.float32).reshape(SRC, SRC, 4); return a[..., :3]
def bake(name, typ, noncolor=False, **kw):
    target(name, noncolor); bpy.ops.object.select_all(action="DESELECT")
    for o in MESH: o.select_set(True)
    bpy.context.view_layer.objects.active = MESH[0]
    bpy.ops.object.bake(type=typ, **kw); print("BAKED", name); return to_np(IMG[name])
# swap a principled input into emission for passes Cycles cannot bake directly
def via_emit(sock_name):
    saved = []
    for m in MATS:
        nt = m.node_tree; b = nt.nodes.get("Principled BSDF"); out = [n for n in nt.nodes if n.type == "OUTPUT_MATERIAL"][0]
        old = out.inputs["Surface"].links[0].from_socket if out.inputs["Surface"].is_linked else None
        em = nt.nodes.new("ShaderNodeEmission"); em.name = "BAKE_E"
        s = b.inputs[sock_name]
        if s.is_linked: nt.links.new(s.links[0].from_socket, em.inputs["Color"])
        else:
            v = s.default_value; em.inputs["Color"].default_value = (v, v, v, 1) if isinstance(v, float) else tuple(v)
        nt.links.new(em.outputs[0], out.inputs["Surface"]); saved.append((m, old, em))
    return saved
def unswap(saved):
    for m, old, em in saved:
        out = [n for n in m.node_tree.nodes if n.type == "OUTPUT_MATERIAL"][0]
        if old: m.node_tree.links.new(old, out.inputs["Surface"])
        m.node_tree.nodes.remove(em)
sv = via_emit("Base Color"); alb = bake("albedo", "EMIT"); unswap(sv)
sv = via_emit("Roughness"); rgh = bake("rough", "EMIT", True); unswap(sv)
sv = via_emit("Metallic"); met = bake("metal", "EMIT", True); unswap(sv)
nrm = bake("normal", "NORMAL", True, normal_space="TANGENT")
sc.cycles.samples = 32; ao = bake("ao", "AO", True)
# ---- 3. grade + write
def lin2srgb(x): x = np.clip(x, 0, 1); return np.where(x <= 0.0031308, x * 12.92, 1.055 * np.power(x, 1 / 2.4) - 0.055)
lum = (alb * np.array([0.2126, 0.7152, 0.0722])).sum(-1, keepdims=True)
g = lum + (alb - lum) * 0.3                                            # washed out: 30% saturation
g = 0.085 + g * 0.9                                                    # dark lift: 0.05 (old near-black) -> 0.13 linear
g = g * (0.62 + 0.38 * ao[..., :1])                                    # baked cavity / contact shade, PS2 style
met = np.clip(met * 0.85, 0, 0.75); rgh = np.clip(rgh, 0.3, 0.95)
from_lin = lambda a: (lin2srgb(a) * 255 + 0.5).astype(np.uint8)
MAPS = {"albedo": from_lin(g), "rough": (np.clip(rgh, 0, 1) * 255 + 0.5).astype(np.uint8), "metal": (met * 255 + 0.5).astype(np.uint8),
        "normal": (np.clip(nrm, 0, 1) * 255 + 0.5).astype(np.uint8), "ao": (np.clip(ao, 0, 1) * 255 + 0.5).astype(np.uint8)}
INFO = {"per_part_texels_per_m_at_1024": PER, "src": SRC, "area_m2": round(A3, 3), "uv_used": round(AUV, 3), "texels_per_m": DENS, "files": []}
for k, a in MAPS.items():
    a = np.flipud(a)                                                   # blender pixels start bottom-left
    for r in sorted({SRC, 1024, 512, 128}, reverse=True):
        im = bpy.data.images.new(f"o_{k}_{r}", SRC, SRC, alpha=False); fp = f"{TEX}/stoker_v11_{k}_{r}.png"
        rgba = np.concatenate([np.flipud(a).astype(np.float32) / 255, np.ones((SRC, SRC, 1), np.float32)], -1)
        im.pixels.foreach_set(rgba.ravel()); im.scale(r, r); im.filepath_raw = fp; im.file_format = "PNG"; im.save(); INFO["files"].append(fp)
print("WROTE", len(INFO["files"]))
# ---- 4. game material: one atlas material for every non-core slot, bilinear
def load(k, r, nc):
    im = bpy.data.images.load(f"{TEX}/stoker_v11_{k}_{r}.png"); im.colorspace_settings.name = "Non-Color" if nc else "sRGB"; return im
m11 = bpy.data.materials.new("m11_atlas"); m11.use_nodes = True; nt = m11.node_tree; b = nt.nodes["Principled BSDF"]
def tex(k, nc, x):
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = load(k, RES, nc); t.interpolation = "Linear"; t.name = f"T_{k}"; t.location = (-600, x); return t
nt.links.new(tex("albedo", False, 300).outputs[0], b.inputs["Base Color"])
nt.links.new(tex("rough", True, 0).outputs[0], b.inputs["Roughness"])
nt.links.new(tex("metal", True, -300).outputs[0], b.inputs["Metallic"])
nm = nt.nodes.new("ShaderNodeNormalMap"); nm.uv_map = "atlas"; nt.links.new(tex("normal", True, -600).outputs[0], nm.inputs["Color"]); nt.links.new(nm.outputs[0], b.inputs["Normal"])
GLOWM = {}
for o in MESH:
    for i, m in enumerate(o.data.materials):
        if m is None or CORE(m): continue
        bb = m.node_tree.nodes.get("Principled BSDF"); es = bb.inputs["Emission Strength"].default_value if bb else 0.0
        if es > 0:                                                     # firebox / visor faint glow: keep it as a copy of the atlas mat with that emission
            key = (m.name, es)
            if key not in GLOWM:
                g2 = m11.copy(); g2.name = f"m11_atlas_{m.name}"; b2 = g2.node_tree.nodes["Principled BSDF"]
                b2.inputs["Emission Color"].default_value = bb.inputs["Emission Color"].default_value[:]; b2.inputs["Emission Strength"].default_value = es; GLOWM[key] = g2
            o.data.materials[i] = GLOWM[key]
        else: o.data.materials[i] = m11
for m in MATS:
    t = m.node_tree.nodes.get("BAKE_T")
    if t: m.node_tree.nodes.remove(t)
for im in list(bpy.data.images):
    if im.name.startswith(("bk_", "o_")): bpy.data.images.remove(im)
for c in CUT: c.hide_render = True
sc.render.engine = "BLENDER_EEVEE"
INFO["game_res"] = RES; INFO["materials"] = sorted({m.name for o in MESH for m in o.data.materials if m})
json.dump(INFO, open(f"{TEX}/tex_v11_info.json", "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, relative_remap=False, copy=False)
print("SAVED", OUTB, INFO["texels_per_m"])
