"""Tripo v02 (= v01 + FBX/OBJ import, quad/tri face counts; new output names *_v02-tagged by the caller)
Tripo v01 (from the Meshy compare v02): a Tripo GLB through the SAME cameras, lights and Master as the Blender s1 v02.
Opens ArtSource/Creatures/Knocker/PH_KnockerA_s1_v02.blend (never saved over), hides the s1 Knocker, imports the GLB,
turns it to face +X, scales it to 5.0 m tall, origin at the feet, recolours it to our palette (flat steps, PS2 feel).
Tripo paints the slit salmon, not pure red, so the slit test also takes strong red-over-green texels.
Mode "parts" (4th arg): keeps the GLB's parts (tripo_part_N) apart, gives each big part its own flat colour and the tiny
ones grey, and counts them: shows whether segmentation cut the hammer arm off. Eevee + ray tracing, never Cycles.
Run: blender.exe -b <s1 blend> --python reports/art/tripo/make_knocker_a_tripo_compare_v02.py -- <glb> <tag> [rot_deg|auto] [parts]
  writes reports/art/tripo/renders/KnA_tripo_<tag>_{view}.png, renders/stats_<tag>.json, PH_KnockerA_tripo_<tag>.blend
  (refuses an existing tag; tag "dryrun" = no render, nothing saved).
"""
import bpy, bmesh, os, sys, json, math
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
GLB = os.path.abspath(ARGS[0])
TAG = ARGS[1] if len(ARGS) > 1 else "test"
ROT = float(ARGS[2]) if len(ARGS) > 2 and ARGS[2] != "auto" else None
PARTS = len(ARGS) > 3 and ARGS[3] == "parts"
RDIR = os.path.join(HERE, "renders"); os.makedirs(RDIR, exist_ok=True)
OUT_BLEND = os.path.join(HERE, "PH_KnockerA_tripo_%s.blend" % TAG)
if TAG != "dryrun" and (os.path.exists(OUT_BLEND) or os.path.exists(os.path.join(RDIR, "stats_%s.json" % TAG))): sys.exit("exists: pick a new tag, never overwrite")
HEIGHT = 5.0

sc = bpy.context.scene
assert sc.render.engine != "CYCLES"
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64

# hide the s1 Knocker (group empty "Knocker..." and its children) and its slit light
for o in sc.objects:
    root = o
    while root.parent: root = root.parent
    if root.name.startswith("Knocker") or o.name == "SlitLight":
        o.hide_render = True; o.hide_viewport = True

before = set(bpy.data.objects)
ext_ = os.path.splitext(GLB)[1].lower()
if ext_ == ".fbx": bpy.ops.import_scene.fbx(filepath=GLB)
elif ext_ == ".obj": bpy.ops.wm.obj_import(filepath=GLB)
else: bpy.ops.import_scene.gltf(filepath=GLB)
new = [o for o in bpy.data.objects if o not in before]
meshes = [o for o in new if o.type == "MESH"]
# parts as they come from the GLB (before the join): count and triangles
def ntris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
part_tris = sorted(((ntris(o), o.name) for o in meshes), reverse=True)
print("PARTS", len(meshes), part_tris[:8])
PCOL = ["#E6194B", "#3CB44B", "#4363D8", "#F58231", "#911EB4", "#42D4F4", "#F032E6", "#BFEF45"]
if PARTS:  # one flat material per big part (>= 150 tris), grey for the small bits; set before the join so faces keep it
    for i, (t, nm) in enumerate(part_tris):
        o = bpy.data.objects[nm]; m = bpy.data.materials.new("P_%02d" % i); m.use_nodes = True
        b = m.node_tree.nodes.get("Principled BSDF")
        c = PCOL[i] if (t >= 150 and i < len(PCOL)) else "#8C8C8C"
        hx = c.lstrip("#"); rgb = [int(hx[k:k + 2], 16) / 255 for k in (0, 2, 4)]
        b.inputs["Base Color"].default_value = [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in rgb] + [1]
        b.inputs["Roughness"].default_value = 0.7
        o.data.materials.clear(); o.data.materials.append(m)
new_names = [o.name for o in new]  # names, not objects: the join deletes the merged objects
bpy.ops.object.select_all(action="DESELECT")
for o in meshes: o.select_set(True)
bpy.context.view_layer.objects.active = meshes[0]
if len(meshes) > 1: bpy.ops.object.join()
K = bpy.context.view_layer.objects.active; K.name = "KnockerTripo"
bpy.ops.object.parent_clear(type="CLEAR_KEEP_TRANSFORM")
for nm in new_names:
    o = bpy.data.objects.get(nm)
    if o is not None and o is not K: bpy.data.objects.remove(o)
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

# Face it +X. Rotate the mesh data itself: the glTF importer leaves the object in quaternion mode, so rotation_euler is ignored.
# Job 2 arrived facing -Y (needs +90). Unless ROT is given, find the front from the slit: bright red texels in the upper half.
from mathutils import Matrix
def is_slit(r, g, b):  # display (sRGB) values 0-1: pure red (Meshy) or salmon red (Tripo)
    return (r > 0.6 and g < 0.2 and b < 0.2) or (r > 0.85 and r - g > 0.3 and r - b > 0.3)
def find_red(obj, upper=0.45):
    img = next((n.image for m in obj.data.materials if m and m.use_nodes for n in m.node_tree.nodes if n.type == "TEX_IMAGE" and n.image), None)
    if not img: return None
    W_, H_ = img.size; px_ = img.pixels[:]
    b_ = bmesh.new(); b_.from_mesh(obj.data); uv_ = b_.loops.layers.uv.active
    zs = [v.co.z for v in b_.verts]; z0, z1 = min(zs), max(zs); pts_ = []
    for f in b_.faces:
        for l in f.loops:
            u, v = l[uv_].uv; i = (int((v % 1) * (H_ - 1)) * W_ + int((u % 1) * (W_ - 1))) * 4
            if is_slit(px_[i], px_[i + 1], px_[i + 2]) and l.vert.co.z > z0 + upper * (z1 - z0): pts_.append(l.vert.co.copy())
    cen_ = sum((v.co for v in b_.verts), Vector()) / len(b_.verts); b_.free()
    return (sum(pts_, Vector()) / len(pts_) - cen_) if pts_ else None
if ROT is None:
    d_ = find_red(K)
    ROT = 90.0 if d_ is None else -round(math.degrees(math.atan2(d_.y, d_.x)) / 90.0) * 90.0
print("ROT", ROT)
K.data.transform(Matrix.Rotation(math.radians(ROT), 4, "Z")); K.data.update()
bb = [Vector(c) for c in K.bound_box]
h = max(v.z for v in bb) - min(v.z for v in bb)
s = HEIGHT / h; K.scale = (s, s, s); bpy.ops.object.transform_apply(scale=True)
bb = [Vector(c) for c in K.bound_box]
mn = Vector((min(v.x for v in bb), min(v.y for v in bb), min(v.z for v in bb)))
mx = Vector((max(v.x for v in bb), max(v.y for v in bb), max(v.z for v in bb)))
# origin at the feet: centre of the footprint, z = 0
off = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mn.z))
K.data.transform(__import__("mathutils").Matrix.Translation(-off)); K.location = (0, 0, 0)
dims = mx - mn

# ---- mesh health ----
bm = bmesh.new(); bm.from_mesh(K.data)
tris = sum(len(f.verts) - 2 for f in bm.faces)
face_kinds = dict(tri=sum(1 for f in bm.faces if len(f.verts) == 3), quad=sum(1 for f in bm.faces if len(f.verts) == 4), ngon=sum(1 for f in bm.faces if len(f.verts) > 4))
print("FACES", face_kinds)
nonman = sum(1 for e in bm.edges if not e.is_manifold)
boundary = sum(1 for e in bm.edges if e.is_boundary)
# loose parts (islands)
seen = set(); islands = 0; island_sizes = []
for v in bm.verts:
    if v.index in seen: continue
    islands += 1; stack = [v]; n = 0; seen.add(v.index)
    while stack:
        x = stack.pop(); n += 1
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); stack.append(y)
    island_sizes.append(n)
thin = sum(1 for f in bm.faces if f.calc_area() < 1e-5)
# same counts after welding seam duplicates (glTF splits verts at UV seams): the real parts and holes
bw2 = bm.copy(); bmesh.ops.remove_doubles(bw2, verts=bw2.verts, dist=0.0005)
w_open = sum(1 for e in bw2.edges if e.is_boundary); w_nonman = sum(1 for e in bw2.edges if not e.is_manifold)
bw2.verts.index_update(); seen2 = set(); w_islands = 0; w_sizes = []
for v in bw2.verts:
    if v.index in seen2: continue
    w_islands += 1; stack = [v]; n = 0; seen2.add(v.index)
    while stack:
        x = stack.pop(); n += 1
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen2: seen2.add(y.index); stack.append(y)
    w_sizes.append(n)
bw2.free()

# ---- find the slit from the Meshy texture (bright red texels) ----
img = None
for m in K.data.materials:
    if m and m.use_nodes:
        for n in m.node_tree.nodes:
            if n.type == "TEX_IMAGE" and n.image: img = n.image; break
slit = Vector((dims.x / 2, 0, 0.58 * HEIGHT))
if img:
    W, H = img.size; px = img.pixels[:]
    uvl = bm.loops.layers.uv.active; pts = []
    for f in bm.faces:
        for l in f.loops:
            u, v = l[uvl].uv; i = (int((v % 1) * (H - 1)) * W + int((u % 1) * (W - 1))) * 4
            r, g, b = px[i], px[i + 1], px[i + 2]
            if is_slit(r, g, b) and l.vert.co.z > 0.45 * HEIGHT and l.vert.co.x > 0: pts.append(l.vert.co.copy())
    if pts: slit = sum(pts, Vector()) / len(pts)
bm.free()

# brightness steps from the texture itself (percentiles of its linear luminance), so the palette lands on the right parts
def s2l(x): return x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4
Q = [0.012, 0.03, 0.06, 0.12]
if img:
    W, H = img.size; px = img.pixels[:]
    lum = []
    for i in range(0, W * H * 4, 4 * 7):
        if px[i + 3] < 0.5: continue
        r, g, b = px[i:i + 3]
        if r + g + b < 0.02: continue
        lum.append(0.2126 * s2l(r) + 0.7152 * s2l(g) + 0.0722 * s2l(b))
    lum.sort(); P = lambda q: lum[int(q * (len(lum) - 1))]
    Q = [P(0.06), P(0.25), P(0.65), P(0.90)]
print("STEPS", Q)

# ---- recolour to our palette: flat steps from the Meshy texture's brightness; red texels -> the slit ----
def lin(hx):
    hx = hx.lstrip("#"); c = [int(hx[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c] + [1]
PAL = ["#2A1A1A", "#6A2E28", "#7A3A30", "#8A4A3A", "#6E5A44"]  # hood dark, body shadow, body, worn, sack
for m in K.data.materials:
    if PARTS or not (m and m.use_nodes): continue
    nt = m.node_tree; ns = nt.nodes; bsdf = next(n for n in ns if n.type == "BSDF_PRINCIPLED")
    tex = next((n for n in ns if n.type == "TEX_IMAGE"), None)
    for l in list(bsdf.inputs["Base Color"].links): nt.links.remove(l)
    for k in ("Metallic", "Roughness"):
        for l in list(bsdf.inputs[k].links): nt.links.remove(l)
    nrm = bsdf.inputs["Normal"]
    for l in list(nrm.links): nt.links.remove(l)
    bsdf.inputs["Metallic"].default_value = 0.3; bsdf.inputs["Roughness"].default_value = 0.8
    if not tex: bsdf.inputs["Base Color"].default_value = lin(PAL[2]); continue
    sep = ns.new("ShaderNodeSeparateColor"); nt.links.new(tex.outputs["Color"], sep.inputs["Color"])
    bw = ns.new("ShaderNodeRGBToBW"); nt.links.new(tex.outputs["Color"], bw.inputs["Color"])
    ramp = ns.new("ShaderNodeValToRGB"); cr = ramp.color_ramp; cr.interpolation = "CONSTANT"
    stops = [(0.0, PAL[0]), (Q[0], PAL[1]), (Q[1], PAL[2]), (Q[3], PAL[3])]  # darkest 10% = hood dark, top 10% = worn
    cr.elements[0].position, cr.elements[0].color = stops[0][0], lin(stops[0][1])
    cr.elements[1].position, cr.elements[1].color = stops[1][0], lin(stops[1][1])
    for p, c in stops[2:]:
        e = cr.elements.new(p); e.color = lin(c)
    nt.links.new(bw.outputs["Val"], ramp.inputs["Fac"])
    # sack/tan areas: green channel close to red -> sack colour
    gsub = ns.new("ShaderNodeMath"); gsub.operation = "SUBTRACT"; nt.links.new(sep.outputs["Red"], gsub.inputs[0]); nt.links.new(sep.outputs["Green"], gsub.inputs[1])
    tan = ns.new("ShaderNodeMath"); tan.operation = "LESS_THAN"; tan.inputs[1].default_value = 0.08; nt.links.new(gsub.outputs[0], tan.inputs[0])
    bright = ns.new("ShaderNodeMath"); bright.operation = "GREATER_THAN"; bright.inputs[1].default_value = Q[2]; nt.links.new(bw.outputs["Val"], bright.inputs[0])
    tanm = ns.new("ShaderNodeMath"); tanm.operation = "MULTIPLY"; nt.links.new(tan.outputs[0], tanm.inputs[0]); nt.links.new(bright.outputs[0], tanm.inputs[1])
    mix1 = ns.new("ShaderNodeMix"); mix1.data_type = "RGBA"; nt.links.new(tanm.outputs[0], mix1.inputs["Factor"])
    nt.links.new(ramp.outputs["Color"], mix1.inputs["A"]); mix1.inputs["B"].default_value = lin(PAL[4])
    # slit: strong red, low green -> #FF3B2E emissive
    red = ns.new("ShaderNodeMath"); red.operation = "GREATER_THAN"; red.inputs[1].default_value = 0.35; nt.links.new(sep.outputs["Red"], red.inputs[0])
    lowg = ns.new("ShaderNodeMath"); lowg.operation = "LESS_THAN"; lowg.inputs[1].default_value = 0.06; nt.links.new(sep.outputs["Green"], lowg.inputs[0])
    slm0 = ns.new("ShaderNodeMath"); slm0.operation = "MULTIPLY"; nt.links.new(red.outputs[0], slm0.inputs[0]); nt.links.new(lowg.outputs[0], slm0.inputs[1])
    rhi = ns.new("ShaderNodeMath"); rhi.operation = "GREATER_THAN"; rhi.inputs[1].default_value = 0.7; nt.links.new(sep.outputs["Red"], rhi.inputs[0])
    rg = ns.new("ShaderNodeMath"); rg.operation = "SUBTRACT"; nt.links.new(sep.outputs["Red"], rg.inputs[0]); nt.links.new(sep.outputs["Green"], rg.inputs[1])
    rgh = ns.new("ShaderNodeMath"); rgh.operation = "GREATER_THAN"; rgh.inputs[1].default_value = 0.45; nt.links.new(rg.outputs[0], rgh.inputs[0])
    sal = ns.new("ShaderNodeMath"); sal.operation = "MULTIPLY"; nt.links.new(rhi.outputs[0], sal.inputs[0]); nt.links.new(rgh.outputs[0], sal.inputs[1])
    slm = ns.new("ShaderNodeMath"); slm.operation = "MAXIMUM"; nt.links.new(slm0.outputs[0], slm.inputs[0]); nt.links.new(sal.outputs[0], slm.inputs[1])
    mix2 = ns.new("ShaderNodeMix"); mix2.data_type = "RGBA"; nt.links.new(slm.outputs[0], mix2.inputs["Factor"])
    nt.links.new(mix1.outputs["Result"], mix2.inputs["A"]); mix2.inputs["B"].default_value = lin("#FF3B2E")
    nt.links.new(mix2.outputs["Result"], bsdf.inputs["Base Color"])
    nt.links.new(slm.outputs[0], bsdf.inputs["Emission Strength"]); bsdf.inputs["Emission Color"].default_value = lin("#FF3B2E")
    # stepped pixels, no smoothing of the texture
    tex.interpolation = "Closest"

# the slit's own light (the only light on the creature)
l = bpy.data.lights.new("SlitLightTripo", "POINT"); l.energy = 40; l.color = lin("#FF3B2E")[:3]; l.shadow_soft_size = 0.05
lo = bpy.data.objects.new("SlitLightTripo", l); sc.collection.objects.link(lo); lo.location = slit + Vector((0.25, 0, 0))

if TAG == "dryrun":  # check import, facing, scale and stats only: no render, nothing saved
    print("DRYRUN", dict(faces=face_kinds, parts=len(meshes), rot=ROT, tris=tris, size=[round(x, 2) for x in dims], slit=[round(x, 2) for x in slit],
                         welded_parts=w_islands, welded_open=w_open)); sys.exit(0)

# ---- render through the s1 cameras ----
MASTER_AT = {"front": (0.0, 2.7, 0), "side": (2.0, 0.0, 0), "back": (0.0, 2.9, 0), "threeq": (1.6, 2.4, 0)}
VIEWS = {"front": (1, 0), "side": (0, 1), "back": (-1, 0), "threeq": (1, -0.8)}
M = bpy.data.objects.get("Master")
sc.render.resolution_x, sc.render.resolution_y = 1200, 1200
for name, d in VIEWS.items():
    if M: M.location = MASTER_AT[name]; M.rotation_euler = (0, 0, math.atan2(d[1], d[0]))
    sc.camera = bpy.data.objects["C_" + name]
    sc.render.filepath = os.path.join(RDIR, "KnA_tripo_%s_%s.png" % (TAG, name))
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
if M: M.location = MASTER_AT["front"]; M.rotation_euler = (0, 0, 0)

st = dict(glb=os.path.basename(GLB), mode="parts" if PARTS else "palette", glb_parts=len(meshes),
          glb_big_parts_150t=sum(1 for t, _ in part_tris if t >= 150), glb_part_tris=[t for t, _ in part_tris[:10]], rot_deg=ROT, faces=len(K.data.polygons), face_kinds=face_kinds, tris=tris, verts=len(K.data.vertices), size_m=[round(dims.x * s, 2) if False else round(x, 2) for x in (dims * 1)],
          height_m=HEIGHT, loose_parts=islands, biggest_parts=sorted(island_sizes, reverse=True)[:6],
          open_edges=boundary, non_manifold_edges=nonman, welded_parts=w_islands, welded_biggest=sorted(w_sizes, reverse=True)[:6],
          welded_small_parts_under_20v=sum(1 for n in w_sizes if n < 20), welded_open_edges=w_open, welded_non_manifold=w_nonman,
          color_steps=[round(q, 4) for q in Q], tiny_faces=thin, slit_at=[round(x, 2) for x in slit],
          texture=list(img.size) if img else None)
json.dump(st, open(os.path.join(RDIR, "stats_%s.json" % TAG), "w"), indent=1); print("STATS", st)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True)
print("DONE")
