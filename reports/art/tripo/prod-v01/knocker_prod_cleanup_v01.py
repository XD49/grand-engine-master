"""Knocker A production route v01, step 1: clean-up + repaint + PS2 pass of the director's Tripo Studio model.
Input: reports/art/tripo/studio-director-v01/knocker_a_tripo_studio_director_v01.glb (256 segmented parts, 9,323 tris, 4K texture).
Opens ArtSource/Creatures/Knocker/PH_KnockerA_s1_v02.blend (never saved over) for its cameras, lights and the 1.8 m Master.
Steps (all per part, never across parts, so the segmentation and the hammer column stay their own pieces):
  scale to 5.3 m (s1 v02 size B), feet at the origin, front = Blender -Y (project convention: FBX -Z fwd / Y up -> Unity +Z)
  weld inside each part, drop loose bits and parts under 10 cm, fill small holes, consistent normals,
  decimate every part by one shared ratio to about 5,000 tris (UV seams kept), smooth by angle 35 deg,
  join into one mesh with one vertex group per part (for rigid weights later),
  new UV (smart project + pack) into a 1024 px atlas (~64 px/m, stage 1), bake the Tripo colour into it (Cycles, bake only),
  PS2 pass: quantize to the Knocker 16-colour palette, slit red -> #FF3B2E, point filtered.
Renders the 4 s1 views in Eevee (object turned to +X only for the cameras, then turned back).
Run: blender.exe -b <s1 blend> --python reports/art/tripo/prod-v01/knocker_prod_cleanup_v01.py [-- dryrun]
Writes (refuses to overwrite): prod-v01/PH_KnockerA_prod_clean_v01.blend, prod-v01/T_KnockerA_prod_v01.png,
  prod-v01/renders/KnA_prod_clean_v01_{front,side,back,threeq}.png, prod-v01/stats_prod_clean_v01.json
"""
import bpy, bmesh, os, sys, json, math, time
import numpy as np
from mathutils import Vector, Matrix

T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__))
TRIPO = os.path.dirname(HERE)
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
DRY = "dryrun" in ARGS
SRC = os.path.join(TRIPO, "studio-director-v01", "knocker_a_tripo_studio_director_v01.glb")
RDIR = os.path.join(HERE, "renders")
OUT_BLEND = os.path.join(HERE, "PH_KnockerA_prod_clean_v01.blend")
OUT_TEX = os.path.join(HERE, "T_KnockerA_prod_v01.png")
OUT_STATS = os.path.join(HERE, "stats_prod_clean_v01.json")
if not DRY and any(os.path.exists(p) for p in (OUT_BLEND, OUT_TEX, OUT_STATS)): sys.exit("exists: never overwrite, bump the version")

HEIGHT = 5.3            # m, Knocker A s1 v02 (size B)
TRI_BUDGET = 5000
LOOSE = 0.10            # m: loose bits / parts smaller than this (box diagonal) go
WELD = 0.002            # m, inside a part only
HOLE_SIDES, HOLE_PERIM = 24, 1.5   # fill holes up to 24 edges and 1.5 m around
TEX = 1024              # px atlas: ~64 px/m (stage 1)
# Knocker 16-colour palette (sRGB). Style Guide v0 tokens where they exist; nothing under value 0.25 except the slit's black-free red.
PAL = {"hide_dark": "#4A2622", "gleaner": "#6A2E28", "hide": "#7A3A30", "hide_worn": "#8A4A3A", "hide_hi": "#A0604A",
       "sack_dark": "#5E4C3A", "sack": "#6E5A44", "sack_hi": "#8A7458",
       "steel_lo": "#4C4F57", "steel": "#6B6E78", "steel_hi": "#8E9199", "blued": "#4E5A6E", "burnished": "#A39784",
       "rock": "#5F5A54", "brass": "#D8A24A", "slit": "#FF3B2E"}
def hx(h): h = h.lstrip("#"); return [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
def s2l(x): return x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4

sc = bpy.context.scene
for o in sc.objects:   # hide the s1 Knocker and its slit light
    root = o
    while root.parent: root = root.parent
    if root.name.startswith("Knocker") or o.name == "SlitLight": o.hide_render = True; o.hide_viewport = True

# ---------------- import, one object per part ----------------
before = set(bpy.data.objects)
bpy.ops.import_scene.gltf(filepath=SRC)
new = [o for o in bpy.data.objects if o not in before]
parts = [o for o in new if o.type == "MESH"]
raw_tris = sum(len(p.vertices) - 2 for o in parts for p in o.data.polygons)
for o in parts:
    mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
for o in new:
    if o.type != "MESH": bpy.data.objects.remove(o)
for o in parts:   # make every part's mesh single-user before applying transforms
    if o.data.users > 1: o.data = o.data.copy()
bpy.ops.object.select_all(action="DESELECT")
for o in parts: o.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

# overall scale and feet at the origin (front already faces -Y: checked on the v04 sheet, rot 90 turned it to +X)
allv = [o.matrix_world @ v.co for o in parts for v in o.data.vertices]
mn = Vector((min(v.x for v in allv), min(v.y for v in allv), min(v.z for v in allv)))
mx = Vector((max(v.x for v in allv), max(v.y for v in allv), max(v.z for v in allv)))
s = HEIGHT / (mx.z - mn.z); off = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mn.z))
M = Matrix.Diagonal((s, s, s, 1)) @ Matrix.Translation(-off)
for o in parts: o.data.transform(M); o.data.update()

def islands(bm):
    seen = set(); out = []
    for v in bm.verts:
        if v in seen: continue
        st = [v]; g = []; seen.add(v)
        while st:
            x = st.pop(); g.append(x)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y not in seen: seen.add(y); st.append(y)
        out.append(g)
    return out
def diag(vs):
    xs = [v.co for v in vs]
    return (Vector((max(c.x for c in xs), max(c.y for c in xs), max(c.z for c in xs))) - Vector((min(c.x for c in xs), min(c.y for c in xs), min(c.z for c in xs)))).length
def boundary_loops(bm):
    edges = {e for e in bm.edges if e.is_boundary}; loops = []
    while edges:
        e0 = edges.pop(); lp = {e0}; st = [e0]
        while st:
            e = st.pop()
            for v in e.verts:
                for e2 in v.link_edges:
                    if e2 in edges: edges.discard(e2); lp.add(e2); st.append(e2)
        loops.append(lp)
    return loops

# ---------------- per-part clean-up ----------------
log = dict(parts_in=len(parts), parts_dropped=0, bits_dropped=0, welded_verts=0, holes_found=0, holes_filled=0)
keep = []
for o in parts:
    bm = bmesh.new(); bm.from_mesh(o.data)
    nv = len(bm.verts); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=WELD); log["welded_verts"] += nv - len(bm.verts)
    isl = islands(bm)
    if diag(bm.verts) < LOOSE: log["parts_dropped"] += 1; bm.free(); bpy.data.objects.remove(o); continue
    drop = [g for g in isl if diag(g) < LOOSE]
    if drop and len(drop) < len(isl):
        log["bits_dropped"] += len(drop); bmesh.ops.delete(bm, geom=[v for g in drop for v in g], context="VERTS")
    bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0001)
    loops = boundary_loops(bm); log["holes_found"] += len(loops)
    for lp in loops:
        if len(lp) <= HOLE_SIDES and sum(e.calc_length() for e in lp) <= HOLE_PERIM:
            r = bmesh.ops.holes_fill(bm, edges=list(lp), sides=HOLE_SIDES)
            if r["faces"]: log["holes_filled"] += 1
    ng = [f for f in bm.faces if len(f.verts) > 4]
    if ng: bmesh.ops.triangulate(bm, faces=ng)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data); o.data.update(); bm.free()
    keep.append(o)
parts = keep

# ---------------- shared-ratio decimate to the budget ----------------
def ntris(me): return sum(len(p.vertices) - 2 for p in me.polygons)
base = {o.name: ntris(o.data) for o in parts}
small = sum(t for t in base.values() if t < 40)
mods = []
for o in parts:
    if base[o.name] < 40: continue
    md = o.modifiers.new("dec", "DECIMATE"); md.decimate_type = "COLLAPSE"; md.delimit = {"UV", "SEAM"}; md.use_collapse_triangulate = True
    mods.append((o, md))
ratio = (TRI_BUDGET - small) / max(1, sum(base.values()) - small)
dg = bpy.context.evaluated_depsgraph_get()
for _ in range(8):
    for o, md in mods: md.ratio = min(1.0, ratio)
    dg.update()
    tot = small + sum(ntris(o.evaluated_get(dg).data) for o, _ in mods)
    if abs(tot - TRI_BUDGET) < 0.02 * TRI_BUDGET: break
    ratio *= (TRI_BUDGET - small) / max(1, tot - small)
for o, md in mods:
    bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier=md.name)
log["decimate_ratio"] = round(ratio, 3)

# ---------------- join with one vertex group per part ----------------
for o in parts:
    vg = o.vertex_groups.new(name="part_" + o.name.replace("tripo_part_", "")); vg.add(list(range(len(o.data.vertices))), 1.0, "REPLACE")
bpy.ops.object.select_all(action="DESELECT")
for o in parts: o.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
K = bpy.context.view_layer.objects.active; K.name = "KnockerA_prod"; K.data.name = "KnockerA_prod_mesh"
K.rotation_mode = "XYZ"   # added after the v01 run: glTF import leaves QUATERNION, so the render turn below was ignored (see knocker_prod_render4_v01.py)
if K.data.has_custom_normals: bpy.ops.mesh.customdata_custom_splitnormals_clear()
bpy.ops.object.shade_smooth_by_angle(angle=math.radians(35))

# ---------------- new UV atlas + bake the Tripo colour ----------------
me = K.data; old_uv = me.uv_layers[0].name
new_uv = me.uv_layers.new(name="UVps2"); me.uv_layers.active = new_uv
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004, scale_to_bounds=False)
bpy.ops.uv.select_all(action="SELECT")
bpy.ops.uv.pack_islands(shape_method="CONCAVE", margin_method="FRACTION", margin=0.003, rotate=True)
bpy.ops.object.mode_set(mode="OBJECT")
img = bpy.data.images.new("T_KnockerA_prod_v01", TEX, TEX, alpha=False)
for m in me.materials:
    nt = m.node_tree; ns = nt.nodes
    tex = next((n for n in ns if n.type == "TEX_IMAGE" and n.image and n.image != img), None)
    uvn = ns.new("ShaderNodeUVMap"); uvn.uv_map = old_uv
    if tex: nt.links.new(uvn.outputs["UV"], tex.inputs["Vector"])
    em = ns.new("ShaderNodeEmission"); out = next(n for n in ns if n.type == "OUTPUT_MATERIAL")
    if tex: nt.links.new(tex.outputs["Color"], em.inputs["Color"])
    nt.links.new(em.outputs["Emission"], out.inputs["Surface"])
    tgt = ns.new("ShaderNodeTexImage"); tgt.image = img; ns.active = tgt; tgt.select = True
eng = sc.render.engine
sc.render.engine = "CYCLES"; sc.cycles.samples = 4; sc.cycles.device = "CPU"
bpy.ops.object.select_all(action="DESELECT"); K.select_set(True); bpy.context.view_layer.objects.active = K
bpy.ops.object.bake(type="EMIT", margin=4, use_clear=True)
sc.render.engine = eng

# ---------------- PS2 pass: 16 colours, slit, point filter ----------------
px = np.array(img.pixels[:], dtype=np.float32).reshape(TEX, TEX, 4)
rgb = px[..., :3]
P = np.array([hx(v) for v in PAL.values()], dtype=np.float32); names = list(PAL.keys())
w = np.array([0.30, 0.59, 0.11], dtype=np.float32) ** 0.5
d = (((rgb[..., None, :] - P[None, None, :, :]) * w) ** 2).sum(-1)
d[..., names.index("slit")] = 1e9               # the slit only by its own rule
idx = d.argmin(-1)
r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
slit = ((r > 0.6) & (g < 0.2) & (b < 0.2)) | ((r > 0.85) & (r - g > 0.3) & (r - b > 0.3))
idx[slit] = names.index("slit")
q = P[idx]
px[..., :3] = q; px[..., 3] = 1.0
img.pixels[:] = px.ravel().tolist()
use = {names[i]: int((idx == i).sum()) for i in range(len(names))}
img.filepath_raw = OUT_TEX; img.file_format = "PNG"
if not DRY: img.save()

# final material: one material, the atlas, point filtered, slit emissive by mask
for m in list(me.materials): pass
mat = bpy.data.materials.new("M_KnockerA_prod_v01"); mat.use_nodes = True
nt = mat.node_tree; ns = nt.nodes; bsdf = ns.get("Principled BSDF")
t = ns.new("ShaderNodeTexImage"); t.image = img; t.interpolation = "Closest"
uvn = ns.new("ShaderNodeUVMap"); uvn.uv_map = "UVMap"; nt.links.new(uvn.outputs["UV"], t.inputs["Vector"])
nt.links.new(t.outputs["Color"], bsdf.inputs["Base Color"])
sep = ns.new("ShaderNodeSeparateColor"); nt.links.new(t.outputs["Color"], sep.inputs["Color"])
c1 = ns.new("ShaderNodeMath"); c1.operation = "GREATER_THAN"; c1.inputs[1].default_value = 0.9; nt.links.new(sep.outputs["Red"], c1.inputs[0])
c2 = ns.new("ShaderNodeMath"); c2.operation = "LESS_THAN"; c2.inputs[1].default_value = 0.1; nt.links.new(sep.outputs["Green"], c2.inputs[0])
mk = ns.new("ShaderNodeMath"); mk.operation = "MULTIPLY"; nt.links.new(c1.outputs[0], mk.inputs[0]); nt.links.new(c2.outputs[0], mk.inputs[1])
st = ns.new("ShaderNodeMath"); st.operation = "MULTIPLY"; st.inputs[1].default_value = 3.0; nt.links.new(mk.outputs[0], st.inputs[0])
nt.links.new(st.outputs[0], bsdf.inputs["Emission Strength"]); bsdf.inputs["Emission Color"].default_value = [s2l(x) for x in hx(PAL["slit"])] + [1]
bsdf.inputs["Metallic"].default_value = 0.2; bsdf.inputs["Roughness"].default_value = 0.8
me.materials.clear(); me.materials.append(mat)
me.uv_layers.remove(me.uv_layers[old_uv]); me.uv_layers["UVps2"].name = "UVMap"
for im in list(bpy.data.images):
    if im is not img and im.users == 0: bpy.data.images.remove(im)

# ---------------- stats ----------------
bm = bmesh.new(); bm.from_mesh(me)
isl = islands(bm)
tris = sum(len(f.verts) - 2 for f in bm.faces)
area = sum(f.calc_area() for f in bm.faces)
uvl = bm.loops.layers.uv.active
uv_area = 0.0
for f in bm.faces:
    uvs = [l[uvl].uv for l in f.loops]
    for i in range(1, len(uvs) - 1):
        a, b_, c = uvs[0], uvs[i], uvs[i + 1]; uv_area += abs((b_.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b_.y - a.y)) / 2
slit_pts = []
for f in bm.faces:
    for l in f.loops:
        u, v = l[uvl].uv
        if idx[min(TEX - 1, int((v % 1) * TEX)), min(TEX - 1, int((u % 1) * TEX))] == names.index("slit"): slit_pts.append(l.vert.co.copy())
stats = dict(source=os.path.basename(SRC), raw_tris=raw_tris, tris=tris, verts=len(bm.verts), parts=len(K.vertex_groups),
             pieces=len(isl), small_pieces_under_20v=sum(1 for g in isl if len(g) < 20),
             open_edges=sum(1 for e in bm.edges if e.is_boundary), non_manifold=sum(1 for e in bm.edges if not e.is_manifold),
             height_m=HEIGHT, size_m=[round(x, 2) for x in K.dimensions], front="Blender -Y (FBX -Z fwd / Y up -> Unity +Z)",
             area_m2=round(area, 1), texture=[TEX, TEX], uv_fill=round(uv_area, 3), texel_px_per_m=round(TEX * math.sqrt(uv_area / area), 1),
             palette=PAL, palette_use_px=use, slit_px=use["slit"], log=log, minutes=None)
bm.free()
slit = sum(slit_pts, Vector()) / len(slit_pts) if slit_pts else Vector((0, -1.0, 0.58 * HEIGHT))
print("STATS", {k: v for k, v in stats.items() if k not in ("palette", "palette_use_px")})
if DRY: print("DRYRUN: nothing saved or rendered"); sys.exit(0)

# ---------------- renders: s1 cameras look at +X, so turn the object +90 deg for the shots only ----------------
K.rotation_euler = (0, 0, math.radians(90))
sl = (Matrix.Rotation(math.radians(90), 4, "Z") @ slit) if slit_pts else Vector((1.0, 0, 0.58 * HEIGHT))
L = bpy.data.lights.new("SlitLightProd", "POINT"); L.energy = 40; L.color = [s2l(x) for x in hx(PAL["slit"])]; L.shadow_soft_size = 0.05
LO = bpy.data.objects.new("SlitLightProd", L); sc.collection.objects.link(LO); LO.location = sl + Vector((0.25, 0, 0))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64
os.makedirs(RDIR, exist_ok=True)
MASTER_AT = {"front": (0.0, 2.9, 0), "side": (2.0, 0.0, 0), "back": (0.0, 3.1, 0), "threeq": (1.6, 2.6, 0)}
VIEWS = {"front": (1, 0), "side": (0, 1), "back": (-1, 0), "threeq": (1, -0.8)}
Ms = bpy.data.objects.get("Master")
sc.render.resolution_x = sc.render.resolution_y = 1200
for nm, dv in VIEWS.items():
    if Ms: Ms.location = MASTER_AT[nm]; Ms.rotation_euler = (0, 0, math.atan2(dv[1], dv[0]))
    sc.camera = bpy.data.objects["C_" + nm]
    sc.render.filepath = os.path.join(RDIR, "KnA_prod_clean_v01_%s.png" % nm)
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
K.rotation_euler = (0, 0, 0); LO.location = slit + Vector((0, -0.25, 0))
if Ms: Ms.location = MASTER_AT["front"]; Ms.rotation_euler = (0, 0, 0)
stats["minutes"] = round((time.time() - T0) / 60, 2)
json.dump(stats, open(OUT_STATS, "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True)
print("DONE", stats["minutes"], "min")
