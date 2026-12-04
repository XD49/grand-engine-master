# Art, 2026-12-03 (JOB 4 step 1): the engine SHAPE grey box v03 (v02 fix: round arm parts used a stale matrix and piled at the centre; v01 + thicker dark piston shafts, co-op third-person shot, thick ground). The outline v13 + LD grey box v08 (mirrored to 4 faces)
# + the GM cylinder crest (12-02 gm-cylinder-camera A, locked numbers) + Art's proposals: piston tail rods in a guide rail,
# a stepped pyramid top + DRAFT crown (Governor) and DRAFT corner towers with exhaust. Renders 4 ortho views for the sheet.
# Plan: reports/explore/Art - Engine shape grey box v01 plan.md. Look only: exports nothing to GrandEngine/Assets.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_shape_gb_v03.py
# Frame after FBX import (as GM's mockup): south face at +Y (r = y), a (east +) = -x, h = z.
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "ArtSource", "Environment")
OUTLINE = os.path.join(SRC, "EngineOutline", "PH_EngineOutline_s0_v13.fbx")
GB = os.path.join(SRC, "EngineGreyBox", "LD_EngineGB_s0_row73_v08.fbx")
BLEND = os.path.join(SRC, "EngineGreyBox", "ART_EngineShapeGB_v03.blend")
RD = os.path.join(SRC, "EngineGreyBox", "renders")
TAG = "ART_EngineShapeGB_%s_v03.png"
for p in [BLEND] + [os.path.join(RD, TAG % v) for v in ("front", "side", "threeq", "top", "thirdp")]:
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

def mat(name, rgb):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, 1.0); return m
M = {"lock": mat("A_lock", (0.60, 0.60, 0.61)), "new": mat("A_new", (0.78, 0.73, 0.64)), "draft": mat("A_draft", (0.55, 0.63, 0.74)),
     "dark": mat("A_dark", (0.10, 0.09, 0.09)), "master": mat("A_master", (0.95, 0.70, 0.15)), "ground": mat("A_ground", (0.86, 0.87, 0.88)), "rod": mat("A_rod", (0.36, 0.32, 0.27))}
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
# DRAFT: the crown (the Governor): spindle, collar, 4 arms + balls, top cap
z = CAP[-1][2]
cyl("Crown_Spindle", (0, 0, z), (0, 0, z + 9.0), 0.5, M["draft"], 16)
cyl("Crown_Collar", (0, 0, z + 5.6), (0, 0, z + 6.4), 0.9, M["draft"], 16)
cyl("Crown_Cap", (0, 0, z + 9.0), (0, 0, z + 9.5), 1.3, M["draft"], 16)
for j in range(4):
    t = math.radians(45 + 90 * j); bx, by = math.cos(t) * 2.6, math.sin(t) * 2.6
    cyl("Crown_Arm", (0, 0, z + 8.6), (bx, by, z + 4.6), 0.14, M["draft"], 6)
    cyl("Crown_Link", (0, 0, z + 6.0), (bx * 0.55, by * 0.55, z + 6.6), 0.1, M["draft"], 6)
    sphere("Crown_Ball", (bx, by, z + 4.6), 0.9, M["draft"])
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

# ---- render: workbench, flat, outlines ----
sc.render.engine = "BLENDER_WORKBENCH"
sh = sc.display.shading
sh.light, sh.color_type, sh.show_cavity, sh.show_object_outline = "STUDIO", "MATERIAL", True, True
sh.cavity_type, sh.object_outline_color = "WORLD", (0.08, 0.08, 0.08)
sc.render.resolution_x, sc.render.resolution_y, sc.render.film_transparent = 1400, 1000, False
sc.world = bpy.data.worlds.new("W"); sc.world.color = (0.93, 0.93, 0.92)

def shot(view, loc, target, scale, lens=None):
    cd = bpy.data.cameras.new(view); cd.clip_end = 500
    if lens: cd.type, cd.lens = "PERSP", lens
    else: cd.type, cd.ortho_scale = "ORTHO", scale
    cam = bpy.data.objects.new("Cam_" + view, cd); sc.collection.objects.link(cam)
    cam.location = loc; cam.rotation_mode = "QUATERNION"
    cam.rotation_quaternion = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y")
    sc.camera = cam; sc.render.filepath = os.path.join(RD, TAG % view)
    bpy.ops.render.render(write_still=True); print("RENDERED", sc.render.filepath)

shot("front", (0, 150, 11.5), (0, 0, 11.5), 60)
shot("side", (150, 0, 11.5), (0, 0, 11.5), 60)
shot("threeq", (95, 95, 80), (0, 0, 6), 82)
# 2026-12-03 locked rule: third person is the main view. Camera over the ground Master's shoulder (~2.3 m), looking up at the crest.
shot("thirdp", (-5.0, 34.0, 2.3), (2.0, 0, 10.0), 0, lens=20)
cd = bpy.data.cameras.new("top"); cd.type = "ORTHO"; cd.ortho_scale = 62; cd.clip_end = 500
cam = bpy.data.objects.new("Cam_top", cd); sc.collection.objects.link(cam)
cam.location = (0, 0, 150); cam.rotation_euler = (0, 0, math.pi)  # north up, south at the bottom
sc.camera = cam; sc.render.filepath = os.path.join(RD, TAG % "top"); bpy.ops.render.render(write_still=True); print("RENDERED top")
bpy.ops.wm.save_as_mainfile(filepath=BLEND); print("SAVED", BLEND)
