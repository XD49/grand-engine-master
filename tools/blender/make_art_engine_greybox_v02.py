# Art, 2026-12-03: ENGINE GREY BOX v02, the whole current engine for the director's sign-off (Lead brief 12-03).
# Built on make_art_engine_shape_gb_v03.py (grey box v01 sheet, d0e2ef8). Adds: the crown (D3) with a HOLLOW post, the beam (D4)
# straight up through it from the beam mouth, 3 states (idle / full rev / shift), Lectern + Inspection Port proxies,
# label anchors per view (JSON). Eevee only, light from the top only (L14). Plan: reports/explore/Art - Engine grey box v02 plan.md
# v02b outputs: the first run (v02 names) had no outlines and was over-bright; kept as is.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_greybox_v02.py
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "ArtSource", "Environment")
OUTLINE = os.path.join(SRC, "EngineOutline", "PH_EngineOutline_s0_v13.fbx")
GB = os.path.join(SRC, "EngineGreyBox", "LD_EngineGB_s0_row73_v08.fbx")
BLEND = os.path.join(SRC, "EngineGreyBox", "ART_EngineGreyBox_v02b.blend")
RD = os.path.join(SRC, "EngineGreyBox", "renders")
TAG = "ART_EngineGreyBox_%s_v02b.png"
LABJ = os.path.join(RD, "ART_EngineGreyBox_labels_v02b.json")
for p in [BLEND, LABJ] + [os.path.join(RD, TAG % v) for v in ("idle_thirdp", "idle_front", "rev_thirdp", "rev_front", "rev_iso", "shift_thirdp", "shift_front")]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

# ---- locked numbers (GM cylinder crest A) ----
CRANK_H, CYL_R, BORE, STROKE = 4.5, (4.5, 7.5, 10.5, 13.5), 1.8, 2.7
JK, HD, JZ0, HZ0, HZ1 = 1.3, 1.45, 7.3, 12.45, 13.05          # jacket / head half width; jacket bottom, head plate
CASE = (2.1, 3.4, 14.9, 0.45, 7.3)                             # crankcase a half, r0, r1, z0, z1 (mostly inside the steps)
STEP_H, TOP = 2.2, 8.8
# ---- Art's proposals ----
PTOP_TDC, PTOP_BDC = 11.7, 9.0                                 # piston top at TDC / BDC (GM swept 7.5-11.7)
TAIL = 5.2                                                     # tail rod top = piston top + TAIL -> 16.9 / 14.2
PHASE = (1, 0, 0, 1)                                           # inline 4, 1-3-4-2: cylinders 1 and 4 up, 2 and 3 down
RAIL_Z, RAIL_R = (17.3, 17.6), (3.0, 15.0)
CAP = ((2.9, TOP, TOP + STEP_H), (1.9, TOP + STEP_H, TOP + 2 * STEP_H))   # pyramid top: half width, z0, z1 -> 13.2 m
TOWER = (8.5, 1.6, TOP, 15.2)                                  # DRAFT corner tower: corner, radius, z0, z1

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene

def mat(name, rgb, emit=0.0, alpha=1.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, 1.0); m.use_nodes = True
    p = m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value = (*rgb, 1.0); p.inputs["Roughness"].default_value = 0.85
    if emit:
        p.inputs["Emission Color"].default_value = (*rgb, 1.0); p.inputs["Emission Strength"].default_value = emit
    if alpha < 1.0:
        p.inputs["Alpha"].default_value = alpha
    return m
M = {"lock": mat("A_lock", (0.60, 0.60, 0.61)), "new": mat("A_new", (0.78, 0.73, 0.64)), "draft": mat("A_draft", (0.55, 0.63, 0.74)),
     "dark": mat("A_dark", (0.10, 0.09, 0.09)), "master": mat("A_master", (0.95, 0.70, 0.15)), "ground": mat("A_ground", (0.86, 0.87, 0.88)), "rod": mat("A_rod", (0.36, 0.32, 0.27)),
     "brass": mat("A_brass", (0.55, 0.42, 0.20)), "bronze": mat("A_bronze", (0.43, 0.32, 0.21)),
     "beam": mat("A_beam", (1.0, 0.86, 0.62), emit=40.0), "halo": mat("A_halo", (1.0, 0.80, 0.50), emit=6.0, alpha=0.25)}
STEPG = [mat("A_step%d" % i, (g, g, g * 0.98)) for i, g in enumerate((0.50, 0.55, 0.60, 0.65))]

def imp(path):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path)
    return [o for o in bpy.data.objects if o not in before]

def paint(o, m):
    if o.type != "MESH": return
    o.data.materials.clear(); o.data.materials.append(m)

outline, gb = imp(OUTLINE), imp(GB)
for o in outline + gb:
    if o.name.startswith("COL_") or o.type != "MESH": o.hide_render = True; continue
    paint(o, M["lock"])
for i in range(4):
    s = bpy.data.objects.get("Step%d" % i)
    if s: paint(s, STEPG[i])
for k in (1, 2, 3):                                             # the south module to E, N, W (looks only)
    R = Matrix.Rotation(math.radians(90 * k), 4, "Z")
    for o in gb:
        if o.type == "MESH" and not o.name.startswith("COL_"):
            c = o.copy(); c.parent = None; c.matrix_world = R @ o.matrix_world; sc.collection.objects.link(c)

def link(me, name, m):
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); ob.data.materials.append(m); return ob

def box(name, x0, x1, y0, y1, z0, z1, m):
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector(((x0 + x1) / 2 + v.co.x * (x1 - x0), (y0 + y1) / 2 + v.co.y * (y1 - y0), (z0 + z1) / 2 + v.co.z * (z1 - z0)))
    bm.to_mesh(me); bm.free(); return link(me, name, m)

def cyl(name, p0, p1, r, m, n=16):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=n, radius1=r, radius2=r, depth=d.length)
    bm.to_mesh(me); bm.free(); ob = link(me, name, m)
    ob.location = (p0 + p1) / 2; ob.rotation_mode = "QUATERNION"; ob.rotation_quaternion = d.to_track_quat("Z", "Y"); return ob

def sphere(name, c, r, m):
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=r); bm.to_mesh(me); bm.free()
    ob = link(me, name, m); ob.location = c; return ob

def arm(k):
    """one face's arm, built at the south (a = -x, r = y) and turned k x 90 deg"""
    parts = []
    def B(n, a0, a1, r0, r1, z0, z1, m): parts.append(box(n, -a1, -a0, r0, r1, z0, z1, m))
    def C(n, a, r, z0, z1, rad, m, nn=16): parts.append(cyl(n, (-a, r, z0), (-a, r, z1), rad, m, nn))
    a, r0, r1, z0, z1 = CASE
    B("Crankcase", -a, a, r0, r1, z0, z1, M["new"])
    for i, r in enumerate(CYL_R):
        B("Jacket_%d" % (i + 1), -JK, JK, r - JK, r + JK, JZ0, HZ0, M["new"])
        B("Head_%d" % (i + 1), -HD, HD, r - HD, r + HD, HZ0, HZ1, M["new"])
        for bx in (-1, 1):
            for by in (-1, 1): C("Bolt_%d" % (i + 1), bx * 1.15, r + by * 1.15, HZ1, HZ1 + 0.2, 0.12, M["new"], 6)
        ptop = PTOP_TDC if PHASE[i] else PTOP_BDC
        C("TailRod_%d" % (i + 1), 0, r, HZ1, ptop + TAIL, 0.38, M["rod"], 10)
        C("Gland_%d" % (i + 1), 0, r, HZ1, HZ1 + 0.45, 0.42, M["new"], 8)
        B("Crosshead_%d" % (i + 1), -0.6, 0.6, r - 0.6, r + 0.6, ptop + TAIL - 0.45, ptop + TAIL + 0.35, M["rod"])
    for s in (-1, 1): B("GuideRail", s * 0.5 - 0.15, s * 0.5 + 0.15, RAIL_R[0], RAIL_R[1], *RAIL_Z, M["new"])
    for rr in RAIL_R:
        for s in (-1, 1): B("GuidePost", s * 0.5 - 0.15, s * 0.5 + 0.15, rr - 0.15, rr + 0.15, HZ1 if rr > 4 else TOP + 2 * STEP_H, RAIL_Z[0], M["new"])
    parts.append(cyl("ExhaustCollector", (-2.6, CYL_R[0], 11.8), (-2.6, CYL_R[-1], 11.8), 0.45, M["draft"], 12))
    for r in CYL_R: parts.append(cyl("ExhaustStub", (-HD, r, 11.8), (-2.6, r, 11.8), 0.3, M["draft"], 8))
    parts.append(cyl("ExhaustToTower", (-2.6, 9.0, 11.8), (-(TOWER[0] - 1.2), TOWER[0] - 1.2, 12.6), 0.45, M["draft"], 12))
    R = Matrix.Rotation(math.radians(90 * k), 4, "Z")
    for o in parts: o.matrix_world = R @ o.matrix_basis; o.name = "%s_%s" % (o.name, "SENW"[k])

for k in range(4): arm(k)
for hw, z0, z1 in CAP: box("PyramidTop", -hw, hw, -hw, hw, z0, z1, M["new"])
cyl("BeamMouth", (0, 0, CAP[-1][2] - 0.05), (0, 0, CAP[-1][2] + 0.02), 1.1, M["dark"], 24)
# DRAFT: corner towers on the top-step corners
c, tr, t0, t1 = TOWER
for sx in (-1, 1):
    for sy in (-1, 1):
        cyl("Tower", (sx * c, sy * c, t0), (sx * c, sy * c, t1), tr, M["draft"], 16)
        cyl("TowerCap", (sx * c, sy * c, t1), (sx * c, sy * c, t1 + 0.5), tr + 0.3, M["draft"], 16)
        for h in (10.5, 12.5): cyl("TowerBand", (sx * c, sy * c, h), (sx * c, sy * c, h + 0.3), tr + 0.12, M["draft"], 16)

def master(name, x, y, z):
    cyl(name + "_body", (x, y, z), (x, y, z + 1.45), 0.3, M["master"], 10); sphere(name + "_head", (x, y, z + 1.6), 0.22, M["master"])
master("Master_deck", 0.25, 23.1, 3.9)          # on the south Pulpit, by the lever
master("Master_ground", -6.0, 29.5, 0.0)        # on the ground, off the south shelf
master("Master_deckW", 23.1, -0.25, 3.9)        # on the west Pulpit (for the side view)
master("Master_coop", -1.5, 26.5, 0.0)           # a second player (co-op 2-4 planned), in the third-person shot
box("Ground", -60, 60, -60, 60, -12.0, 0.0, M["ground"])  # thick: hides below-grade posts in the ortho views

# ===== grey box v02 (12-03 Lead/director brief): hollow crown, beam, 3 states, labels, Eevee =====
ZT = CAP[-1][2]                                   # pyramid top 13.2 m
def solid_tube(name, z0, z1, r, th, m, n=24):
    ob = cyl(name, (0, 0, z0), (0, 0, z1), r, m, n)
    bm = bmesh.new(); bm.from_mesh(ob.data)
    for f in [f for f in bm.faces if abs(f.normal.z) > 0.9]: bm.faces.remove(f)       # open both ends
    bm.to_mesh(ob.data); bm.free()
    s = ob.modifiers.new("hollow", "SOLIDIFY"); s.thickness = th; s.offset = -1; s.use_rim = True
    return ob
# DRAFT D3: the crown (Governor) with a HOLLOW centre post; the beam (D4) runs up its middle
solid_tube("Crown_HollowPost", ZT, ZT + 9.0, 1.30, 0.35, M["draft"])
solid_tube("Crown_TopCollar", ZT + 8.2, ZT + 8.8, 1.70, 0.40, M["draft"])
solid_tube("Crown_Cap", ZT + 9.0, ZT + 9.5, 1.90, 0.50, M["draft"])
solid_tube("BeamMouthRing", ZT, ZT + 0.35, 1.9, 0.6, M["new"])

def coll(name):
    c = bpy.data.collections.new(name); sc.collection.children.link(c); return c
def move_to(objs, c):
    for o in objs:
        for u in list(o.users_collection): u.objects.unlink(o)
        c.objects.link(o)

HZ_ = ZT + 8.4; ARM_L, LINK_L, HR = 4.0, 2.0, 1.4      # hinge height, arm / link length, hinge radius
THETA = {"idle": 10.0, "rev": 55.0, "shift": 55.0}      # balls hang low at idle, swing out at full rev
STATE_C = {}
for st in ("idle", "rev", "shift"):
    c = coll("State_" + st); STATE_C[st] = c; objs = []
    th = math.radians(THETA[st]); P = Vector((HR + 2.0 * math.sin(th), 0, HZ_ - 2.0 * math.cos(th)))
    sz = P.z - math.sqrt(LINK_L ** 2 - (P.x - HR) ** 2)   # the sleeve rises as the balls swing out (a real governor)
    objs.append(solid_tube("Crown_Sleeve_" + st, sz - 0.3, sz + 0.3, 1.65, 0.3, M["draft"]))
    for j in range(4):
        t = math.radians(45 + 90 * j); u = Vector((math.cos(t), math.sin(t), 0))
        hinge = Vector((0, 0, HZ_)) + u * HR
        ball = hinge + u * (ARM_L * math.sin(th)) - Vector((0, 0, ARM_L * math.cos(th)))
        mid = hinge + u * (2.0 * math.sin(th)) - Vector((0, 0, 2.0 * math.cos(th)))
        objs.append(cyl("Crown_Arm_%s" % st, hinge, ball, 0.14, M["draft"], 6))
        objs.append(cyl("Crown_Link_%s" % st, Vector((0, 0, sz)) + u * HR, mid, 0.1, M["draft"], 6))
        objs.append(sphere("Crown_Ball_%s" % st, ball, 0.75, M["draft"]))
    # the throw lever on the Lectern (L09): up before the throw, pulled for the shift
    piv = Vector((0.95, 22.0, 4.75)); ang = math.radians(-25 if st != "shift" else 60)
    tip = piv + Vector((0, math.sin(ang), math.cos(ang))) * 1.5
    objs.append(cyl("Lever_" + st, piv, tip, 0.07, M["brass"], 8)); objs.append(sphere("LeverKnob_" + st, tip, 0.13, M["brass"]))
    if st == "shift":                                   # DRAFT D4: the beam, straight up through the hollow post
        objs.append(cyl("Beam_core", (0, 0, ZT - 0.2), (0, 0, ZT + 70), 0.75, M["beam"], 24))
        objs.append(cyl("Beam_halo", (0, 0, ZT + 9.5), (0, 0, ZT + 70), 1.5, M["halo"], 24))
    move_to(objs, c)

# locked L09 Lectern + L10 Inspection Port, as plain proxies (LD v08 has the deck, not these two)
lec = box("Lectern", -0.7, 0.7, 21.65, 22.25, 3.9, 4.85, M["lock"]); lec.rotation_euler = (0, 0, 0)
box("LecternSlant", -0.75, 0.75, 21.9, 22.5, 4.75, 4.95, M["lock"])
box("Quadrant", 0.85, 1.05, 21.3, 22.7, 3.9, 4.6, M["brass"])
box("InspectionPort", -1.2, 1.2, 22.35, 23.45, 3.9, 3.96, M["bronze"])
for i in range(5): box("PortBar", -1.2, 1.2, 22.4 + i * 0.25, 22.48 + i * 0.25, 3.96, 4.0, M["bronze"])

# ---- Eevee: light from the top only (sun high, sky fill); nothing lights from below (L14) ----
eng = [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items]
sc.render.engine = "BLENDER_EEVEE" if "BLENDER_EEVEE" in eng else "BLENDER_EEVEE_NEXT"
try: sc.eevee.use_raytracing = True
except Exception: pass
try: sc.eevee.taa_render_samples = 96
except Exception: pass
sc.render.use_freestyle = True; sc.render.line_thickness_mode = "ABSOLUTE"; sc.render.line_thickness = 1.1
fs = bpy.context.view_layer.freestyle_settings; ls = fs.linesets[0] if len(fs.linesets) else fs.linesets.new("Lines")
ls.linestyle = bpy.data.linestyles.new("Outline"); ls.linestyle.color = (0.08, 0.08, 0.08); ls.linestyle.thickness = 1.1
ls.select_by_visibility = True; ls.select_silhouette = ls.select_border = ls.select_crease = True
sc.view_settings.view_transform = "Standard"
sc.render.resolution_x, sc.render.resolution_y, sc.render.film_transparent = 1600, 1000, False
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs[0].default_value = (0.62, 0.64, 0.67, 1); bg.inputs[1].default_value = 0.45
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 2.4; sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(38), 0, math.radians(200))

def set_state(st):
    for k, c in STATE_C.items():
        bpy.context.view_layer.layer_collection.children[c.name].exclude = (k != st)
    bpy.context.view_layer.update()

# label anchors: (id, kind, text, world point); kind lock / new / draft
LAB = [
 ("L01", "lock", "L01 Stepped pyramid, 4 steps", (-14.0, 18.6, 3.6)),
 ("L02", "lock", "L02 Every face the same", (-19.0, 23.5, 1.2)),
 ("L03", "lock", "L03 Face layout (grey box v08)", (6.2, 23.5, 1.7)),
 ("L04", "lock", "L04 Trays (arched throats)", (-11.5, 23.6, 1.0)),
 ("L05", "lock", "L05 Casting Wheel", (0.0, 21.0, 2.9)),
 ("L06", "lock", "L06 Bar shelf", (-2.0, 25.5, 0.45)),
 ("L07", "lock", "L07 Bar openings", (-3.0, 23.6, 1.35)),
 ("L08", "lock", "L08 Stairs, both sides", (-5.2, 23.1, 1.9)),
 ("L08b", "lock", "L08 Pulpit deck", (-1.9, 23.5, 3.75)),
 ("L09", "lock", "L09 Lectern + throw lever", (0.95, 22.0, 5.4)),
 ("L10", "lock", "L10 Inspection Port (bronze)", (-0.6, 23.4, 3.98)),
 ("L11", "lock", "L11 Cylinders, 4 per face", (0.6, 14.85, 10.5)),
 ("L12", "lock", "L12 Flywheel", (-2.5, 16.45, 6.0)),
 ("L13", "lock", "L13 Shelf top: brass? (director)", (3.2, 25.5, 0.5)),
 ("L28", "lock", "L28 Drive End (west): crank exit not drawn", (23.5, 0.0, 4.5)),
 ("P1", "new", "PROPOSAL Piston shafts, 1-3-4-2", (0.0, 13.9, 15.0)),
 ("P2", "new", "PROPOSAL Guide rail ~17 m", (0.0, 9.0, 17.6)),
 ("P3", "new", "PROPOSAL Pyramid top to 13.2 m", (2.9, 2.9, 12.0)),
 ("P4", "new", "PROPOSAL Beam mouth", (1.9, 0.0, ZT + 0.3)),
 ("D3", "draft", "DRAFT D3 Crown, hollow post", (0.0, 1.32, ZT + 7.2)),
 ("D3b", "draft", "DRAFT D3 Governor balls", None),
 ("D4", "draft", "DRAFT D4 Beam, straight up", (0.0, 1.52, ZT + 15.0)),
 ("T", "draft", "DRAFT Corner towers", (-8.5, 10.1, 13.0)),
 ("X", "draft", "DRAFT Exhaust", (2.6, 9.0, 11.8)),
 ("D7", "draft", "DRAFT D7 The Master, 1.8 m", None),
]
from bpy_extras.object_utils import world_to_camera_view
def anchors(cam, st):
    dg = bpy.context.evaluated_depsgraph_get(); out = []
    th = math.radians(THETA[st]); u = Vector((math.cos(math.radians(135)), math.sin(math.radians(135)), 0))
    ballS = Vector((0, 0, HZ_)) + u * (HR + ARM_L * math.sin(th)) - Vector((0, 0, ARM_L * math.cos(th)))
    fwd = cam.matrix_world.to_quaternion() @ Vector((0, 0, -1))
    for lid, kind, text, p in LAB:
        if lid == "D3b": p = ballS + Vector((0, 0.75, 0))
        if lid == "D7": p = Vector((-6.0, 29.5, 1.6))
        if lid == "D4" and st != "shift": continue
        p = Vector(p); co = world_to_camera_view(sc, cam, p)
        if not (0 < co.x < 1 and 0 < co.y < 1 and co.z > 0): continue
        o = (p - fwd * 300) if cam.data.type == "ORTHO" else cam.location.copy()
        d = (p - o); dist = d.length; hit, loc, *_ = sc.ray_cast(dg, o, d.normalized(), distance=dist + 1)
        vis = (not hit) or (loc - p).length < 0.9
        out.append({"id": lid, "kind": kind, "text": text, "x": co.x, "y": 1 - co.y, "vis": vis})
    return out

def shot2(name, loc, target, scale=None, lens=None):
    cd = bpy.data.cameras.new(name); cd.clip_end = 600
    if lens: cd.type, cd.lens = "PERSP", lens
    else: cd.type, cd.ortho_scale = "ORTHO", scale
    cam = bpy.data.objects.new("Cam_" + name, cd); sc.collection.objects.link(cam)
    cam.location = loc; cam.rotation_mode = "QUATERNION"
    cam.rotation_quaternion = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y"); return cam

CAMS = {"thirdp": shot2("thirdp", (-5.0, 34.0, 2.3), (2.0, 0, 11.5), lens=20),
        "front": shot2("front", (0, 150, 13.0), (0, 0, 13.0), scale=64),
        "iso": shot2("iso", (95, 95, 85), (0, 0, 8), scale=86)}
LABELS = {}
import json
for st, views in (("idle", ("thirdp", "front")), ("rev", ("thirdp", "front", "iso")), ("shift", ("thirdp", "front"))):
    set_state(st)
    for v in views:
        cam = CAMS[v]; sc.camera = cam
        if v == "iso": sc.render.resolution_x, sc.render.resolution_y = 1200, 900
        else: sc.render.resolution_x, sc.render.resolution_y = 1600, 1000
        LABELS["%s_%s" % (st, v)] = anchors(cam, st)
        sc.render.filepath = os.path.join(RD, TAG % ("%s_%s" % (st, v)))
        bpy.ops.render.render(write_still=True); print("RENDERED", st, v)
json.dump(LABELS, open(LABJ, "w"), indent=1); print("LABELS", LABJ)
set_state("rev")
bpy.ops.wm.save_as_mainfile(filepath=BLEND); print("SAVED", BLEND)
