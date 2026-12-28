# FROST-BODY v05b pack fix (bake + back-view strip) (Art and Layout, 2026-12-13). Run headless:
#   blender -b --factory-startup -P frost_mockup_v05.py
# v05: no windward term; game number goes through a curve (see the v05 recipe) so frost reads from game 10 %.
# SAMPLE=1 env: render a cover-measuring sweep only.
# v04 = the v01 look unchanged (director: 'I like the 1st art pass more'); only the game number is rescaled:
# shader F = 0.6 * game F, so the coldest state (game 1.0) stops at v01's 60 % look. Textures, priority, pieces: ../v01.
# 1. opens Body A (ArtSource/Characters/AnimCheck/A/BodyA_gate3.blend, read only; saves nothing over it)
# 2. bakes the freeze priority per vertex and writes it in Body A's own UV space:
#      frost_prio_BodyA_256.png  R = static priority (edges + open to the sky/wind + pack, 1 = first)
#                                G = breath zone (respirator / mask edge / hood rim near the mouth)
#                                B = openness (1 = open, 0 = sheltered: under the arms, inner legs)
# 3. builds 4 small rime pieces (clumps, feather vane, icicles) -> rime_pieces_v01.fbx
# 4. renders growth 10/30/60/100 % by day and under a flashlight at night, plus the old noise look, Eevee only.
import bpy, bmesh, math, os, random
import numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

HERE = os.path.dirname(os.path.abspath(__file__))
TEX = os.path.join(os.path.dirname(HERE), "v01")
BODY = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A/BodyA_gate3.blend"
OUT = os.path.join(HERE, "renders")
os.makedirs(OUT, exist_ok=True)
WIND = Vector((-0.6, -0.8, 0.0)).normalized()   # wind comes FROM the front-left (feather rime grows towards it)
random.seed(3)

bpy.ops.wm.open_mainfile(filepath=BODY)
sc = bpy.context.scene
for o in list(bpy.data.objects):
    if o.name == "Mannequin" or o.type in {"CAMERA", "LIGHT"}:
        o.hide_render = True
        o.hide_viewport = True
body = bpy.data.objects["Body_A"]
dg = bpy.context.evaluated_depsgraph_get()
ev = body.evaluated_get(dg)
me = ev.to_mesh()
Wm = body.matrix_world.copy()
Wn = Wm.to_3x3().inverted().transposed()
P = np.array([tuple(Wm @ v.co) for v in me.vertices])
Nn = np.array([tuple((Wn @ v.normal).normalized()) for v in me.vertices])
nv = len(P)

# ---- per-vertex terms ------------------------------------------------------------------------------------
# convexity: neighbours below the tangent plane = an edge, seam or fold ridge (vapour reaches it first)
nbr = [[] for _ in range(nv)]
for e in me.edges:
    a, b = e.vertices
    nbr[a].append(b); nbr[b].append(a)
conv = np.zeros(nv)
for i in range(nv):
    if nbr[i]:
        d = P[nbr[i]] - P[i]
        d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-6)
        conv[i] = -np.mean(d @ Nn[i])
conv = np.clip(conv * 4.0, 0, 1)

# openness: share of short rays (25 cm) that escape = not sheltered by the body itself
verts_w = [Vector(p) for p in P]
polys = [tuple(p.vertices) for p in me.polygons]
bvh = BVHTree.FromPolygons(verts_w, polys)
dirs = []
for k in range(24):                                   # fixed hemisphere set (golden spiral)
    z = 1 - (k + 0.5) / 24
    r = math.sqrt(1 - z * z); a = k * 2.39996
    dirs.append(Vector((r * math.cos(a), r * math.sin(a), z)))
openv = np.zeros(nv)
for i in range(nv):
    n = Vector(Nn[i])
    rot = n.to_track_quat("Z", "Y").to_matrix()
    o = Vector(P[i]) + n * 0.004
    free = 0
    for d in dirs:
        hit = bvh.ray_cast(o, rot @ d, 0.25)
        if hit[0] is None:
            free += 1
    openv[i] = free / len(dirs)

# pack / kit: not warmed by the body, so its outer face freezes early (back side, chest height and up)
pack = ((P[:, 1] > 0.10) & (P[:, 2] > 0.75)).astype(float)
# breath zone: around the respirator front (moist breath freezes on the mask, its edges and the hood rim)
mouth = Vector((1.215, -0.385, 1.60))
dm = np.linalg.norm(P - np.array(mouth), axis=1)
breath = np.clip(1 - dm / 0.16, 0, 1) ** 1.5

def smooth(a, it=2):
    for _ in range(it):
        a = np.array([(a[i] + (np.mean(a[nbr[i]]) if nbr[i] else a[i])) * 0.5 for i in range(nv)])
    return a
conv, openv = smooth(conv), smooth(openv, 1)
prio = np.clip(0.35 * conv + 0.35 * openv + 0.30 * pack, 0, 1)
r = np.empty(nv); r[np.argsort(prio)] = np.linspace(0, 1, nv); prio = r      # rank-even: 0..1 spread evenly over the body
if os.environ.get("PACKFIX") == "1":
    # v05b: the pack no longer jumps the queue. It freezes top-down like the body:
    # top edge/rim first, then down the back face. prio = 0.25 + 0.6 * top^2 (+ small edge bonus)
    pk = pack > 0
    zt = P[pk, 2]; top = np.clip((zt - zt.min()) / (zt.max() - zt.min()), 0, 1)
    prio[pk] = np.clip(0.25 + 0.6 * top ** 2 + 0.08 * conv[pk], 0, 1)

# store as a colour attribute (for the mockup) and rasterise into UV space (for the game)
src = body.data
attr = src.color_attributes.get("FrostPrio") or src.color_attributes.new("FrostPrio", "FLOAT_COLOR", "POINT")
for i in range(nv):
    attr.data[i].color = (prio[i], breath[i], openv[i], conv[i])

R = 256
img = np.zeros((R, R, 3), np.float32); wgt = np.zeros((R, R), np.float32)
uv = src.uv_layers.active.data
src.calc_loop_triangles()
vals = np.stack([prio, breath, openv], 1)
for t in src.loop_triangles:
    U = np.array([tuple(uv[l].uv) for l in t.loops]) * R
    V = vals[list(t.vertices)]
    x0, y0 = np.floor(U.min(0)).astype(int); x1, y1 = np.ceil(U.max(0)).astype(int)
    x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, R - 1), min(y1, R - 1)
    if x1 < x0 or y1 < y0:
        continue
    xs, ys = np.meshgrid(np.arange(x0, x1 + 1) + 0.5, np.arange(y0, y1 + 1) + 0.5)
    (ax, ay), (bx, by), (cx, cy) = U
    den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
    if abs(den) < 1e-9:
        continue
    l1 = ((by - cy) * (xs - cx) + (cx - bx) * (ys - cy)) / den
    l2 = ((cy - ay) * (xs - cx) + (ax - cx) * (ys - cy)) / den
    l3 = 1 - l1 - l2
    ins = (l1 >= -0.02) & (l2 >= -0.02) & (l3 >= -0.02)
    val = l1[..., None] * V[0] + l2[..., None] * V[1] + l3[..., None] * V[2]
    yy, xx = (ys[ins] - 0.5).astype(int), (xs[ins] - 0.5).astype(int)
    img[yy, xx] = val[ins]; wgt[yy, xx] = 1
for _ in range(4):                                   # dilate 4 px past the UV island edges
    m = wgt > 0
    acc = np.zeros_like(img); cnt = np.zeros_like(wgt)
    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        acc += np.roll(np.roll(img * m[..., None], dy, 0), dx, 1); cnt += np.roll(np.roll(m, dy, 0), dx, 1)
    fill = (~m) & (cnt > 0)
    img[fill] = acc[fill] / cnt[fill][:, None]; wgt[fill] = 1
pim = bpy.data.images.new("frost_prio", R, R, alpha=True)
rgba = np.dstack([img, np.ones((R, R, 1), np.float32)])        # Blender images are bottom-up = UV space as is
pim.pixels = rgba.ravel().tolist()
pim.filepath_raw = os.path.join(HERE, "frost_prio_BodyA_v05b_256.png") if os.environ.get("PACKFIX") == "1" else "C:/Users/User/AppData/Local/Temp/claude/8e4063593a6fe97b/d45c1f05-1232-43ea-8a6c-639a6e55ecb6/scratchpad/frost/prio_v05_rebake_old.png"; pim.file_format = "PNG"; pim.save()
print("prio baked: mean", float(prio.mean()), "breath verts", int((breath > 0.05).sum()))

# ---- rime pieces (stage 2) ---------------------------------------------------------------------------------
def cone(bm, base, axis, rad, length, sides=5, tilt=Vector((0, 0, 0))):
    axis = (axis + tilt).normalized()
    q = axis.to_track_quat("Z", "Y").to_matrix()
    ring = [bm.verts.new(base + q @ Vector((math.cos(a) * rad, math.sin(a) * rad, 0))) for a in
            [k * 2 * math.pi / sides for k in range(sides)]]
    tip = bm.verts.new(base + axis * length)
    for k in range(sides):
        bm.faces.new((ring[k], ring[(k + 1) % sides], tip))
    return ring, tip

def make_piece(name, build):
    bm = bmesh.new(); build(bm)
    m = bpy.data.meshes.new(name); bm.to_mesh(m); bm.free()
    o = bpy.data.objects.new(name, m); sc.collection.objects.link(o)
    return o

def b_clump(bm):        # squat crust of 4 leaning crystal cones, ~20 tris
    for (x, y, h, r) in ((0, 0, 0.045, 0.022), (0.02, 0.01, 0.03, 0.016), (-0.018, 0.012, 0.028, 0.015), (0.004, -0.02, 0.034, 0.017)):
        cone(bm, Vector((x, y, 0)), Vector((0, 0, 1)), r, h, 5, Vector((0.35, 0, 0)))
def b_feather(bm):      # feather rime vane growing into the wind (+X), 2-sided plate with jagged edge, ~24 tris
    pts = [Vector((0, 0, 0)), Vector((0.02, 0, 0.012)), Vector((0.04, 0, 0.02)), Vector((0.06, 0, 0.022)), Vector((0.075, 0, 0.016))]
    top = [p + Vector((0.004, 0, 0.012 + 0.006 * (i % 2))) for i, p in enumerate(pts)]
    for side in (-0.002, 0.002):
        lo = [bm.verts.new(p + Vector((0, side, 0))) for p in pts]
        hi = [bm.verts.new(p + Vector((0, side, 0))) for p in top]
        for i in range(len(pts) - 1):
            bm.faces.new((lo[i], lo[i + 1], hi[i + 1], hi[i]))
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
def b_icicle(bm):       # short icicle, 6 sides, two rings, ~18 tris
    top = [bm.verts.new(Vector((math.cos(a) * 0.008, math.sin(a) * 0.008, 0))) for a in [k * math.pi / 3 for k in range(6)]]
    mid = [bm.verts.new(Vector((math.cos(a) * 0.005, math.sin(a) * 0.005, -0.03))) for a in [k * math.pi / 3 + 0.3 for k in range(6)]]
    tip = bm.verts.new(Vector((0.002, 0, -0.065)))
    for k in range(6):
        bm.faces.new((top[k], top[(k + 1) % 6], mid[(k + 1) % 6], mid[k]))
        bm.faces.new((mid[k], mid[(k + 1) % 6], tip))
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
def b_icicle_row(bm):   # three icicles, lengths 3-6 cm, ~45 tris
    for x, L in ((-0.02, 0.04), (0.0, 0.06), (0.022, 0.03)):
        ring = [bm.verts.new(Vector((x + math.cos(a) * 0.006, math.sin(a) * 0.006, 0))) for a in [k * 2 * math.pi / 5 for k in range(5)]]
        mid = [bm.verts.new(Vector((x + math.cos(a) * 0.004, math.sin(a) * 0.004, -L * 0.45))) for a in [k * 2 * math.pi / 5 + 0.3 for k in range(5)]]
        tip = bm.verts.new(Vector((x, 0.001, -L)))
        for k in range(5):
            bm.faces.new((ring[k], ring[(k + 1) % 5], mid[(k + 1) % 5], mid[k]))
            bm.faces.new((mid[k], mid[(k + 1) % 5], tip))
    bmesh.ops.triangulate(bm, faces=bm.faces[:])

pieces = {n: make_piece(n, f) for n, f in (("rime_clump", b_clump), ("rime_feather", b_feather), ("icicle_short", b_icicle), ("icicle_row3", b_icicle_row))}
for n, o in pieces.items():
    o.data.calc_loop_triangles(); print("piece", n, len(o.data.loop_triangles), "tris")
    o.location = (5 + list(pieces).index(n) * 0.2, 0, 0)
bpy.ops.object.select_all(action="DESELECT")
for o in pieces.values():
    o.select_set(True)
bpy.context.view_layer.objects.active = pieces["rime_clump"]
bpy.ops.export_scene.fbx(filepath="C:/Users/User/AppData/Local/Temp/claude/8e4063593a6fe97b/d45c1f05-1232-43ea-8a6c-639a6e55ecb6/scratchpad/frost/pieces_v05_same.fbx", use_selection=True, apply_unit_scale=True)

# ---- materials --------------------------------------------------------------------------------------------
def img(name):
    return bpy.data.images.load(os.path.join(TEX, name), check_existing=True)
alb, nrm, rgh, grw = img("rime_albedo_128.png"), img("rime_normal_128.png"), img("rime_rough_128.png"), img("rime_grow_128.png")
for i in (nrm, rgh, grw):
    i.colorspace_settings.name = "Non-Color"
suit_tex = [n for n in body.active_material.node_tree.nodes if n.type == "TEX_IMAGE"][0].image

def body_mat(name, mode):
    m = bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; N = nt.nodes; L = nt.links; N.clear()
    out = N.new("ShaderNodeOutputMaterial"); bs = N.new("ShaderNodeBsdfPrincipled"); L.new(bs.outputs[0], out.inputs[0])
    uvm = N.new("ShaderNodeTexImage"); uvm.image = suit_tex
    tc = N.new("ShaderNodeTexCoord"); mp = N.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = (6, 6, 6)  # ~0.17 m tiles
    L.new(tc.outputs["Object"], mp.inputs[0])
    def box(image):
        t = N.new("ShaderNodeTexImage"); t.image = image; t.projection = "BOX"; t.projection_blend = 0.25
        L.new(mp.outputs[0], t.inputs[0]); return t
    ta, tn, tr, tg = box(alb), box(nrm), box(rgh), box(grw)
    F = N.new("ShaderNodeValue"); F.name = "F"; F.outputs[0].default_value = 0.5
    def math_(op, a, b=None, clamp=False):
        n = N.new("ShaderNodeMath"); n.operation = op; n.use_clamp = clamp
        for k, v in enumerate((a, b)):
            if v is None: continue
            if isinstance(v, (int, float)): n.inputs[k].default_value = v
            else: L.new(v, n.inputs[k])
        return n.outputs[0]
    if mode == "new":
        at = N.new("ShaderNodeVertexColor"); at.layer_name = "FrostPrio"
        sep = N.new("ShaderNodeSeparateColor"); L.new(at.outputs["Color"], sep.inputs[0])
        geo = N.new("ShaderNodeNewGeometry")
        sxyz = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sxyz.inputs[0])
        dotw = N.new("ShaderNodeVectorMath"); dotw.operation = "DOT_PRODUCT"; L.new(geo.outputs["Normal"], dotw.inputs[0]); dotw.inputs[1].default_value = tuple(-WIND)
        up = math_("MAXIMUM", sxyz.outputs[2], 0.0)
        wind = math_("MAXIMUM", dotw.outputs["Value"], 0.0)
        # P = static + 0.25 up + 0.15 windward ; g = clamp((F - 0.75(1-P)) / 0.35) ; breath: g = max(g, 4 F breath)
        p = math_("ADD", sep.outputs[0], math_("MULTIPLY", up, 0.25), True)   # v05: no windward term
        # each area STARTS when F passes s = 0.75 * (1 - P), then fills in over 0.35 of F
        s0 = math_("MULTIPLY", math_("SUBTRACT", 1.0, p), 0.75)
        g = math_("DIVIDE", math_("SUBTRACT", F.outputs[0], s0), 0.35)
        g = math_("MAXIMUM", g, 0.0)
        g = math_("MINIMUM", g, 1.0)
        g = math_("MAXIMUM", g, math_("MULTIPLY", math_("MULTIPLY", F.outputs[0], 4.0), sep.outputs[1], True))
        # frost where the texture's threshold is below g (soft 0.04 edge)
        cov = math_("SUBTRACT", g, tg.outputs["Color"])
        cov = math_("MULTIPLY", math_("ADD", cov, 0.02), 25.0, True)
    else:
        # the old look, for comparison: noise patches rising from the feet (as in the current BodyFrost shader)
        nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 19.0
        gs = N.new("ShaderNodeNewGeometry"); sx = N.new("ShaderNodeSeparateXYZ"); L.new(gs.outputs["Position"], sx.inputs[0])
        L.new(gs.outputs["Position"], nz.inputs["Vector"])
        h = math_("SUBTRACT", math_("MULTIPLY", F.outputs[0], 1.75), sx.outputs[2])
        below = math_("MULTIPLY", math_("ADD", h, 0.0), 3.0, True)
        cov = math_("MULTIPLY", math_("MULTIPLY", math_("SUBTRACT", nz.outputs["Fac"], 0.45), 12.0, True), below, True)
        cov = math_("MULTIPLY", cov, 0.75)
    mixc = N.new("ShaderNodeMix"); mixc.data_type = "RGBA"
    L.new(cov, mixc.inputs["Factor"]); L.new(uvm.outputs["Color"], mixc.inputs[6])
    if mode == "new":
        L.new(ta.outputs["Color"], mixc.inputs[7])
    else:
        mixc.inputs[7].default_value = (0.75, 0.85, 0.95, 1)
    L.new(mixc.outputs[2], bs.inputs["Base Color"])
    mixr = N.new("ShaderNodeMix"); mixr.data_type = "FLOAT"; L.new(cov, mixr.inputs["Factor"])
    mixr.inputs[2].default_value = 0.75
    if mode == "new": L.new(tr.outputs["Color"], mixr.inputs[3])
    else: mixr.inputs[3].default_value = 0.6
    L.new(mixr.outputs[0], bs.inputs["Roughness"])
    if mode == "new":
        mixn = N.new("ShaderNodeMix"); mixn.data_type = "RGBA"; L.new(cov, mixn.inputs["Factor"])
        mixn.inputs[6].default_value = (0.5, 0.5, 1, 1); L.new(tn.outputs["Color"], mixn.inputs[7])
        nm = N.new("ShaderNodeNormalMap"); nm.inputs["Strength"].default_value = 1.2; L.new(mixn.outputs[2], nm.inputs["Color"])
        L.new(nm.outputs[0], bs.inputs["Normal"])
    return m

mat_new, mat_old = body_mat("frost_new", "new"), body_mat("frost_old", "old")
ice = bpy.data.materials.new("rime_piece"); ice.use_nodes = True
pb = ice.node_tree.nodes["Principled BSDF"]
t = ice.node_tree.nodes.new("ShaderNodeTexImage"); t.image = alb
ice.node_tree.links.new(t.outputs["Color"], pb.inputs["Base Color"]); pb.inputs["Roughness"].default_value = 0.7
for o in pieces.values():
    o.data.materials.append(ice)
    uvl = o.data.uv_layers.new()

# ---- place stage-2 pieces on the body (only shown at 100 %) -----------------------------------------------
placed = []
cand = [i for i in range(nv) if Nn[i][2] > 0.55 and prio[i] > 0.5 and P[i][2] > 1.15]
random.shuffle(cand)
chosen = []
for i in cand:
    if all(np.linalg.norm(P[i] - P[j]) > 0.07 for j in chosen):
        chosen.append(i)
    if len(chosen) >= 14: break
for k, i in enumerate(chosen):
    src_o = pieces["rime_clump"] if k % 2 == 0 else pieces["rime_feather"]
    o = src_o.copy(); o.data = src_o.data; sc.collection.objects.link(o)
    n = Vector(Nn[i]); q = n.to_track_quat("Z", "X")
    o.matrix_world = Matrix.Translation(Vector(P[i]) - n * 0.004) @ q.to_matrix().to_4x4() @ Matrix.Rotation(math.atan2(-WIND.y, -WIND.x), 4, "Z")
    o.scale = (0.8, 0.8, 0.8); placed.append(o)
down = [i for i in range(nv) if Nn[i][2] < -0.6 and (pack[i] > 0 or breath[i] > 0.3)]
random.shuffle(down); chosen = []
for i in down:
    if all(np.linalg.norm(P[i] - P[j]) > 0.06 for j in chosen): chosen.append(i)
    if len(chosen) >= 4: break
for k, i in enumerate(chosen):
    src_o = pieces["icicle_row3"] if k == 0 else pieces["icicle_short"]
    o = src_o.copy(); o.data = src_o.data; sc.collection.objects.link(o)
    o.location = Vector(P[i]) + Vector((0, 0, 0.003)); placed.append(o)
print("placed", len(placed), "pieces")
for o in pieces.values():
    o.hide_render = True

# ---- scene: ground, camera, lights -----------------------------------------------------------------------
bpy.ops.mesh.primitive_plane_add(size=80, location=(1.27, -0.07, -0.04))
gnd = bpy.context.active_object
gm = bpy.data.materials.new("snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.62, 0.64, 0.66, 1)
gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = 0.95
gnd.data.materials.append(gm)
cam = bpy.data.objects.new("MockCam", bpy.data.cameras.new("MockCam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens = 50
tgt = Vector((1.27, -0.07, 1.05))
cam.location = tgt + Vector((1.7, -2.6, 1.0))
cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun)
sun.data.energy = 2.2; sun.data.color = (0.92, 0.95, 1.0); sun.rotation_euler = (math.radians(55), 0, math.radians(-40))
spot = bpy.data.objects.new("Flashlight", bpy.data.lights.new("Flashlight", "SPOT")); sc.collection.objects.link(spot)
spot.data.energy = 140; spot.data.spot_size = math.radians(32); spot.data.spot_blend = 0.4; spot.data.color = (1.0, 0.97, 0.9)
spot.location = cam.location + Vector((0.15, 0, -0.15)); spot.rotation_euler = cam.rotation_euler
world = bpy.data.worlds.new("W"); sc.world = world; world.use_nodes = True
bg = world.node_tree.nodes["Background"]

for name in ("BLENDER_EEVEE_NEXT", "BLENDER_EEVEE"):
    try: sc.render.engine = name; break
    except TypeError: pass
sc.render.resolution_x, sc.render.resolution_y = 520, 700
try: sc.eevee.taa_render_samples = 24
except Exception: pass
sc.view_settings.view_transform = "AgX" if "AgX" in [i.identifier for i in sc.view_settings.bl_rna.properties["view_transform"].enum_items] else "Filmic"

def set_light(day):
    sun.hide_render = not day; spot.hide_render = day
    bg.inputs["Color"].default_value = (0.55, 0.58, 0.62, 1) if day else (0.004, 0.005, 0.007, 1)
    bg.inputs["Strength"].default_value = 1.0
def shoot(mat, F, day, show_pieces, tag):
    body.data.materials.clear(); body.data.materials.append(mat)
    mat.node_tree.nodes["F"].outputs[0].default_value = F
    for o in placed: o.hide_render = not show_pieces
    set_light(day)
    sc.render.filepath = os.path.join(OUT, f"{tag}_{'day' if day else 'night'}.png")
    bpy.ops.render.render(write_still=True)

if os.environ.get("BACK"):
    tag = "new" if os.environ.get("PACKFIX") == "1" else "old"
    OUT = os.path.join(HERE, "renders_v05b"); os.makedirs(OUT, exist_ok=True)
    tgt = Vector((1.27, -0.07, 1.3))
    cam.location = tgt + Vector((0.35, 2.5, 0.45)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    spot.location = cam.location + Vector((0.15, 0, -0.1)); spot.rotation_euler = cam.rotation_euler; spot.data.energy = 140 * (2.55 / 3.2) ** 2
    for gp, Fs in zip((10, 30, 60, 100), (0.23, 0.333, 0.44, 0.60)):
        for day in (True, False):
            shoot(mat_new, Fs, day, False, f"back_{tag}_{gp:03d}")
    print("done"); raise SystemExit
if os.environ.get("SAMPLE"):
    OUT = os.path.join("C:/Users/User/AppData/Local/Temp/claude/8e4063593a6fe97b/d45c1f05-1232-43ea-8a6c-639a6e55ecb6/scratchpad/frost", "sweep"); os.makedirs(OUT, exist_ok=True)
    for k in range(0, 16):
        Fs = k * 0.04
        shoot(mat_new, Fs, True, False, f"s{int(round(Fs * 100)):03d}")
    print("done"); raise SystemExit
FS = [float(x) for x in os.environ["FS"].split(",")]      # shader F for game 10/30/60/100 (from the curve)
GAME = (10, 30, 60, 100)
for gp, Fs in zip(GAME, FS):
    for day in (True, False):
        shoot(mat_new, Fs, day, False, f"game_{gp:03d}")
for day in (True, False):
    shoot(mat_old, 0.6, day, False, "old_060")
# play distance: from behind, character ~1/6 of the frame height
tgt = Vector((1.27, -0.07, 0.9))
cam.location = tgt + Vector((1.2, 14.5, 2.6)); cam.rotation_euler = (Vector((1.27, -0.07, 1.3)) - cam.location).to_track_quat("-Z", "Y").to_euler()
spot.location = cam.location + Vector((0.2, 0, -0.3)); spot.rotation_euler = (tgt - spot.location).to_track_quat("-Z", "Y").to_euler()
spot.data.energy = 140 * (14.8 / 3.2) ** 2; spot.data.spot_size = math.radians(12)
for gp, Fs in zip(GAME, FS):
    for day in (True, False):
        shoot(mat_new, Fs, day, False, f"play_{gp:03d}")
# close-up at the end state
tgt = Vector((1.27, -0.12, 1.47))
cam.location = tgt + Vector((0.75, -1.3, 0.28)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
spot.location = cam.location + Vector((0.1, 0, -0.1)); spot.rotation_euler = cam.rotation_euler; spot.data.energy = 40; spot.data.spot_size = math.radians(32)
for day in (True, False):
    shoot(mat_new, FS[-1], day, False, "close_game100")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "frost_mockup_v05.blend"), copy=True)
print("done")
