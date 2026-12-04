# Art, 2026-12-03: ENGINE GREY BOX v05: the flywheel (L12) bigger? Director on v04: "can the fly wheel at the front be a bit bigger?"
# v05 = v04 unchanged (crown E, Lectern moved back) + the half-round flywheel at 1.0x, 1.25x and 1.5x, scaled in its own plane
# about the hub, rendered from the ground (third person), from the Pulpit, and front-on. Plan: reports/explore/Art - Engine grey box v05 plan.md
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_greybox_v05.py
# ---- v04 header ----
# Art, 2026-12-03: ENGINE GREY BOX v04, after the director's crown pick ("Try A's ribs on C's wide base").
# v04 changes on v03: crown option E = A's 12 ribs on C's wide tapered base (5.2 m); the Lectern (lever box), its slant,
# quadrant and throw lever moved back so the Lectern's back lines up with the back edge of the Pulpit deck (21.1).
# Plan: reports/explore/Art - Engine grey box v04 plan.md
# Built on make_art_engine_greybox_v03.py (v03 header below), which is built on make_art_engine_greybox_v02.py. Director OK in principle: piston shafts, pyramid top, the hollow crown idea.
# v03 changes: crown OPTIONS A-D (see-through post, light from inside, above the steps: L14), corner towers carried down
# to step 2, tray intake with NO opening in the wall, stairs and Pulpit the SAME width (3.0 m), Pulpit 7.0 x 3.0 m.
# Plan: reports/explore/Art - Engine grey box v03 plan.md
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_greybox_v03.py
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "ArtSource", "Environment")
OUTLINE = os.path.join(SRC, "EngineOutline", "PH_EngineOutline_s0_v13.fbx")
GB = os.path.join(SRC, "EngineGreyBox", "LD_EngineGB_s0_row73_v08.fbx")
BLEND = os.path.join(SRC, "EngineGreyBox", "ART_EngineGreyBox_v05.blend")
RD = os.path.join(SRC, "EngineGreyBox", "renders")
TAG = "ART_EngineGreyBox_%s_v05.png"
LABJ = os.path.join(RD, "ART_EngineGreyBox_labels_v05.json")
FLY = {"100": 1.0, "125": 1.25, "150": 1.5}                   # v05: flywheel scale options (key = % size)
FLY_MAIN = "125"                                               # saved in the .blend (Art's pick, see the plan)
for p in [BLEND, LABJ] + [os.path.join(RD, TAG % ("fly%s_%s" % (k, v))) for k in FLY for v in ("thirdp", "pulpit", "front")]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

# ---- locked numbers (GM cylinder crest A) ----
CRANK_H, CYL_R, BORE, STROKE = 4.5, (4.5, 7.5, 10.5, 13.5), 1.8, 2.7
JK, HD, JZ0, HZ0, HZ1 = 1.3, 1.45, 7.3, 12.45, 13.05          # jacket / head half width; jacket bottom, head plate
CASE = (2.1, 3.4, 14.9, 0.45, 7.3)                             # crankcase a half, r0, r1, z0, z1 (mostly inside the steps)
STEP_H, TOP = 2.2, 8.8
# ---- Art's proposals ----
LEC_DY = -0.55                                                 # v04: Lectern back 21.65 -> 21.1, the deck's back edge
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
# v03: drop LD v08 stairs / Pulpit / landing, the arched tray throats, the old Step0 and the LD collision boxes (rebuilt below)
HIDE = ("COL_", "Stair", "Landing", "Pulpit", "Apron", "Arch_", "Hood_", "Valve_", "Step0")
_kill = [o for o in outline + gb if o.type == "MESH" and o.name.startswith(HIDE)]
outline = [o for o in outline if o not in _kill]; gb = [o for o in gb if o not in _kill]
for o in _kill: bpy.data.objects.remove(o, do_unlink=True)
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
# v03: the closed post is gone; the post is one of the crown options A-D below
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
    piv = Vector((0.95, 22.0 + LEC_DY, 4.75)); ang = math.radians(-25 if st != "shift" else 60)
    tip = piv + Vector((0, math.sin(ang), math.cos(ang))) * 1.5
    objs.append(cyl("Lever_" + st, piv, tip, 0.07, M["brass"], 8)); objs.append(sphere("LeverKnob_" + st, tip, 0.13, M["brass"]))
    if st == "shift":                                   # DRAFT D4: the beam, straight up through the hollow post
        objs.append(cyl("Beam_core", (0, 0, ZT - 0.2), (0, 0, ZT + 70), 0.75, M["beam"], 24))
        objs.append(cyl("Beam_halo", (0, 0, ZT + 9.5), (0, 0, ZT + 70), 1.5, M["halo"], 24))
    move_to(objs, c)

# locked L09 Lectern + L10 Inspection Port, as plain proxies (LD v08 has the deck, not these two)
# v04: the Lectern group moved back by LEC_DY (0.55 m) so its back sits on the deck's back edge (21.1)
lec = box("Lectern", -0.7, 0.7, 21.65 + LEC_DY, 22.25 + LEC_DY, 3.9, 4.85, M["lock"]); lec.rotation_euler = (0, 0, 0)
box("LecternSlant", -0.75, 0.75, 21.9 + LEC_DY, 22.5 + LEC_DY, 4.75, 4.95, M["lock"])
box("Quadrant", 0.85, 1.05, 21.1, 22.7 + LEC_DY, 3.9, 4.6, M["brass"])   # trimmed at the back edge (was 21.3-22.7)
LEC_FRONT = 22.5 + LEC_DY                                                 # 21.95: the slant's front lip, the nearest part to the player
box("InspectionPort", -1.2, 1.2, 22.35, 23.45, 3.9, 3.96, M["bronze"])
for i in range(5): box("PortBar", -1.2, 1.2, 22.4 + i * 0.25, 22.48 + i * 0.25, 3.96, 4.0, M["bronze"])

# ===== grey box v03 (director notes on v02, 12-03): plain Step0, wide stairs + Pulpit, towers to step 2, crown options =====
def bake(ob):
    """apply the modifier stack into the mesh (works in background mode)"""
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
    ob.modifiers.clear(); ob.data = me; return ob

def boxes_mesh(name, items):
    """one hidden cutter mesh from many boxes: (x0, x1, y0, y1, z0, z1, turn_deg)"""
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for x0, x1, y0, y1, z0, z1, t in items:
        g = bmesh.ops.create_cube(bm, size=1.0)["verts"]; R = Matrix.Rotation(math.radians(t), 3, "Z")
        for v in g: v.co = R @ Vector(((x0 + x1) / 2 + v.co.x * (x1 - x0), (y0 + y1) / 2 + v.co.y * (y1 - y0), (z0 + z1) / 2 + v.co.z * (z1 - z0)))
    bm.to_mesh(me); bm.free(); ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); return ob

def cut(ob, cutter):
    b = ob.modifiers.new("cut", "BOOLEAN"); b.operation = "DIFFERENCE"; b.object = cutter
    try: b.solver = "EXACT"; b.use_self = True; b.use_hole_tolerant = True
    except Exception: pass
    bake(ob); bpy.data.objects.remove(cutter, do_unlink=True); return ob

def four(objs):
    """copy south-face parts to E, N, W (every face the same, L02)"""
    out = list(objs)
    for k in (1, 2, 3):
        R = Matrix.Rotation(math.radians(90 * k), 4, "Z")
        for o in objs:
            c = o.copy(); c.matrix_world = R @ o.matrix_basis
            for u in o.users_collection: u.objects.link(c)
            out.append(c)
    return out

# ---- v03 numbers (Art proposal, for Home LD) ----
WALK_W = 3.0                       # stairs AND Pulpit, the same clear width (m): no corner where they meet
DECK_Y = (21.1, 21.1 + WALK_W)     # 21.1 clears the Casting Wheel (edge 21.05); overhangs the wall face (23.5) by 0.6 m
DECK_X = 3.5                       # Pulpit 7.0 m long (was 4.0 x 2.0)
DECK_Z = 3.9                       # deck top, as LD v08
N_RISE, RISE, TREAD = 20, DECK_Z / 20, 0.28    # 0.195 m rise, 0.28 m tread, about 35 deg
FOOT_X = DECK_X + (N_RISE - 1) * TREAD + TREAD  # 9.1: the stair foot on the ground
TRENCH = (5.6, 9.5)                # cut into Step0 where the treads drop below its top (2.2)

# Step0 rebuilt as one plain block: only the locked cuts + the new stair trenches. NO tray throats in the wall (director).
st0 = box("Step0_v03", -23.5, 23.5, -23.5, 23.5, -1.0, 2.2, STEPG[0])
items = []
for k in range(4):
    t = 90 * k
    items += [(-1.2, 1.2, 16.5, 21.6, 1.0, 2.4, t), (-1.2, 1.2, 21.55, 23.7, 1.3, 2.4, t),       # L05 Casting Wheel slot
              (-3.5, 3.5, 15.5, 16.5, 1.0, 2.4, t)]                                                # L12 flywheel pocket
    for s in (-1, 1):
        items += [(s * 3.0 - 0.3, s * 3.0 + 0.3, 23.2, 23.7, 1.1, 1.5, t)]                          # L07 bar openings
        items += [(min(s * TRENCH[0], s * TRENCH[1]), max(s * TRENCH[0], s * TRENCH[1]), DECK_Y[0], 23.7, -1.2, 2.4, t)]
cut(st0, boxes_mesh("Step0_cutter", items))

# the stairs + Pulpit, south face, then x4
P = []
P.append(box("Pulpit_v03", -DECK_X, DECK_X, DECK_Y[0], DECK_Y[1], DECK_Z - 0.3, DECK_Z, M["new"]))
for x in (-DECK_X + 0.2, -1.1, 1.1, DECK_X - 0.2):
    P.append(cyl("PulpitPost_v03", (x, DECK_Y[0] + 0.2, 2.2), (x, DECK_Y[0] + 0.2, DECK_Z - 0.3), 0.12, M["new"], 8))
    P.append(cyl("PulpitPost_v03", (x, DECK_Y[1] - 0.2, 0.0), (x, DECK_Y[1] - 0.2, DECK_Z - 0.3), 0.12, M["new"], 8))
for y in (DECK_Y[0] + 0.05, DECK_Y[1] - 0.05):                     # rails on the two long edges only; the stair ends stay open
    P.append(cyl("PulpitRail_v03", (-DECK_X, y, DECK_Z + 1.0), (DECK_X, y, DECK_Z + 1.0), 0.05, M["new"], 6))
    for x in (-DECK_X + 0.1, -1.7, 0.0, 1.7, DECK_X - 0.1):
        P.append(cyl("PulpitRailPost_v03", (x, y, DECK_Z), (x, y, DECK_Z + 1.0), 0.04, M["new"], 6))
for s in (-1, 1):
    for i in range(1, N_RISE):
        top = DECK_Z - i * RISE; xa, xb = DECK_X + (i - 1) * TREAD, DECK_X + i * TREAD
        P.append(box("Tread_v03", min(s * xa, s * xb), max(s * xa, s * xb), DECK_Y[0], DECK_Y[1], top - 0.08, top, M["new"]))
    for y in (DECK_Y[0] + 0.1, DECK_Y[1] - 0.1):
        P.append(cyl("Stringer_v03", (s * DECK_X, y, DECK_Z - 0.3), (s * FOOT_X, y, -0.25), 0.13, M["new"], 6))
        P.append(cyl("StairRail_v03", (s * DECK_X, y - 0.05 if y < 22 else y + 0.05, DECK_Z + 1.0), (s * FOOT_X, y - 0.05 if y < 22 else y + 0.05, 1.0), 0.05, M["new"], 6))
four(P)

# DRAFT corner towers: carried DOWN to step 2 (6.6 m) on a plinth, so they no longer sit half off the top step
c, tr, t0, t1 = TOWER
TB0 = TOP - STEP_H                                   # 6.6, step 2 top
for sx in (-1, 1):
    for sy in (-1, 1):
        cyl("TowerFoot", (sx * c, sy * c, TB0), (sx * c, sy * c, t0 + 0.01), tr, M["draft"], 16)
        box("TowerPlinth", sx * c - tr - 0.5, sx * c + tr + 0.5, sy * c - tr - 0.5, sy * c + tr + 0.5, TB0, TB0 + 0.9, M["draft"])

# scale: two Masters side by side on the west-hand stair of the south face (co-op)
for nm, y in (("Master_stairA", DECK_Y[0] + 0.8), ("Master_stairB", DECK_Y[1] - 0.8)):
    i = math.ceil((5.2 - DECK_X) / TREAD); master(nm, -5.2, y, DECK_Z - i * RISE)

# ---- DRAFT D3 crown options: the centre post made partly see-through (director: "too closed in") ----
CROWN_OPTS = {"E": "A ribs on C base"}   # v04: the director's pick (A-D are in v03)
CROWN_MAIN = "E"
CROWN_C = {}
def polar(r, a, z): return Vector((r * math.cos(a), r * math.sin(a), z))
for k in CROWN_OPTS:
    cc = coll("Crown_" + k); CROWN_C[k] = cc; objs = []
    if k == "A":      # 12 flat ribs + 3 hoops, wide gaps
        for i in range(12):
            o = box("CrA_rib", 1.0, 1.3, -0.13, 0.13, ZT + 0.35, ZT + 8.2, M["draft"]); o.rotation_euler = (0, 0, 2 * math.pi * i / 12); objs.append(o)
        for z0, z1 in ((0.35, 0.75), (2.6, 2.9), (7.0, 7.3)): objs.append(solid_tube("CrA_hoop", ZT + z0, ZT + z1, 1.32, 0.3, M["draft"]))
    if k == "B":      # the v02 pipe with 3 tiers of 8 tall window slots
        o = solid_tube("CrB_post", ZT + 0.35, ZT + 8.2, 1.30, 0.35, M["draft"]); bake(o)
        it = []
        for z0, z1 in ((0.8, 3.0), (3.6, 5.8), (6.4, 7.8)):
            for i in range(8): it.append((0.7, 1.9, -0.32, 0.32, ZT + z0, ZT + z1, 22.5 + 45 * i))
        objs.append(cut(o, boxes_mesh("CrB_cutter", it)))
    if k == "C":      # a wider base tapering to the pipe: stacked rings with open gaps
        rz = lambda h: 2.6 - 1.3 * min(h, 4.0) / 4.0
        h = 0.35
        while h < 7.9:
            objs.append(solid_tube("CrC_ring", ZT + h, ZT + h + 0.5, rz(h + 0.25), 0.25, M["draft"])); h += 0.85
        for i in range(4):
            a = math.radians(90 * i)
            objs.append(cyl("CrC_spine", polar(rz(0) - 0.3, a, ZT + 0.35), polar(rz(4.0) - 0.3, a, ZT + 4.0), 0.12, M["draft"], 6))
            objs.append(cyl("CrC_spine", polar(rz(4.0) - 0.3, a, ZT + 4.0), polar(rz(4.0) - 0.3, a, ZT + 8.2), 0.12, M["draft"], 6))
    if k == "D":      # diamond lattice between 3 hoops
        for z0, z1 in ((0.35, 0.7), (3.2, 3.5), (7.3, 7.6)): objs.append(solid_tube("CrD_hoop", ZT + z0, ZT + z1, 1.32, 0.3, M["draft"]))
        for z0, z1 in ((0.7, 3.2), (3.5, 7.3), (7.6, 8.2)):
            for i in range(8):
                a = 2 * math.pi * i / 8
                for d in (1, -1): objs.append(cyl("CrD_bar", polar(1.17, a, ZT + z0), polar(1.17, a + d * math.pi / 8 * (2 if z1 - z0 > 1 else 1), ZT + z1), 0.09, M["draft"], 6))
    if k == "E":      # v04: A's 12 flat ribs, following C's profile: 5.2 m wide at the base, in to the pipe at 4 m up
        rz = lambda h: 2.6 - 1.3 * min(max(h, 0.0), 4.0) / 4.0
        def rib(h0, h1, depth=0.3, half=0.13):
            me = bpy.data.meshes.new("CrE_rib"); bm = bmesh.new(); vs = []
            for h in (h0, h1):
                for r in (rz(h), rz(h) - depth):
                    for t in (-half, half): vs.append(bm.verts.new((r, t, ZT + h)))
            for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
            bm.normal_update(); bm.to_mesh(me); bm.free()
            ob = bpy.data.objects.new("CrE_rib", me); sc.collection.objects.link(ob); ob.data.materials.append(M["draft"]); return ob
        for i in range(12):
            for h0, h1 in ((0.35, 4.0), (4.0, 8.2)):
                o = rib(h0, h1); o.rotation_euler = (0, 0, 2 * math.pi * i / 12); objs.append(o)
        for z0, z1 in ((0.35, 0.75), (2.0, 2.3), (3.9, 4.2), (7.0, 7.3)):
            objs.append(solid_tube("CrE_hoop", ZT + z0, ZT + z1, rz(z0) + 0.02, 0.3, M["draft"], 32))
    move_to(objs, cc)

def set_crown(k):
    for kk, cc in CROWN_C.items(): bpy.context.view_layer.layer_collection.children[cc.name].exclude = (kk != k)

# the light INSIDE the post (shift only): it sits above the pyramid top, so nothing glows from below (L14)
M["glow"] = mat("A_glow", (1.0, 0.78, 0.48), emit=10.0, alpha=0.45)
inner = [cyl("Crown_InnerGlow", (0, 0, ZT + 0.4), (0, 0, ZT + 8.6), 0.95, M["glow"], 24)]
for z in (1.6, 4.4, 7.2):
    ld = bpy.data.lights.new("CrownLight", "POINT"); ld.energy = 5000; ld.color = (1.0, 0.76, 0.45); ld.shadow_soft_size = 0.4
    lo = bpy.data.objects.new("CrownLight", ld); sc.collection.objects.link(lo); lo.location = (0, 0, ZT + z); inner.append(lo)
for o in inner + [o for o in STATE_C["shift"].objects if o.name.startswith("Beam_")]:
    try: o.visible_shadow = False
    except Exception: pass
move_to(inner, STATE_C["shift"])
set_crown(CROWN_MAIN)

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

def light(mode):
    """day = the v02 grey box light; dusk = a dim sky so the light inside the crown reads (crown sheet only)"""
    bg.inputs[1].default_value, sun.energy = (0.45, 2.4) if mode == "day" else (0.10, 0.35)

# label anchors: (id, kind, text, world point); kind lock / new / draft
LAB = [
 ("L01", "lock", "L01 Stepped pyramid, 4 steps", (-14.0, 18.6, 3.6)),
 ("L02", "lock", "L02 Every face the same", (-19.0, 23.5, 1.2)),
 ("L04", "lock", "L04 Trays: plain wall, no opening (v03)", (-12.5, 24.5, 0.12)),
 ("L05", "lock", "L05 Casting Wheel", (0.0, 21.0, 2.9)),
 ("L06", "lock", "L06 Bar shelf", (-2.0, 25.5, 0.45)),
 ("L07", "lock", "L07 Bar openings", (-3.0, 23.6, 1.35)),
 ("L08", "new", "L08 Stairs, 3.0 m wide (v03)", (-7.0, 23.0, 1.5)),
 ("L08b", "new", "L08 Pulpit 7.0 x 3.0 m (v03)", (-2.6, 24.1, 3.75)),
 ("L09", "lock", "L09 Lectern, moved back 0.55 m (v04)", (0.95, 22.0 + LEC_DY, 5.4)),
 ("L10", "lock", "L10 Inspection Port (bronze)", (-0.6, 23.4, 3.98)),
 ("L11", "lock", "L11 Cylinders, 4 per face", (0.6, 14.85, 10.5)),
 ("L12", "lock", "L12 Flywheel", (-2.5, 16.45, 6.0)),
 ("L13", "lock", "L13 Shelf top: brass? (director)", (3.2, 25.5, 0.5)),
 ("L28", "lock", "L28 Drive End (west): crank exit not drawn", (23.5, 0.0, 4.5)),
 ("P1", "lock", "Piston shafts, 1-3-4-2 (OK in principle)", (0.0, 13.9, 15.0)),
 ("P2", "new", "PROPOSAL Guide rail ~17 m", (0.0, 9.0, 17.6)),
 ("P3", "lock", "Pyramid top to 13.2 m (OK in principle)", (2.9, 2.9, 12.0)),
 ("D3", "draft", "DRAFT D3 Crown E: A ribs on C base", (0.0, 1.3, ZT + 1.8)),
 ("D3b", "draft", "DRAFT D3 Governor balls", None),
 ("D4", "draft", "DRAFT D4 Beam, straight up", (0.0, 1.52, ZT + 15.0)),
 ("T", "draft", "DRAFT Corner towers, now down to step 2", (-8.5, 10.1, 7.8)),
 ("X", "draft", "DRAFT Exhaust", (2.6, 9.0, 11.8)),
 ("D7", "draft", "DRAFT D7 The Master, 1.8 m", None),
]
# dimension lines for the sheet: (text, p0, p1), all in metres
DIMS = [("stairs %.1f m" % WALK_W, (-7.6, DECK_Y[0], 0.05), (-7.6, DECK_Y[1], 0.05)),
        ("Pulpit %.1f m" % WALK_W, (3.0, DECK_Y[0], DECK_Z), (3.0, DECK_Y[1], DECK_Z)),
        ("Pulpit %.1f m" % (2 * DECK_X), (-DECK_X, DECK_Y[1] + 0.6, DECK_Z), (DECK_X, DECK_Y[1] + 0.6, DECK_Z)),
        ("clear %.2f m" % (DECK_Y[1] - LEC_FRONT), (-0.3, LEC_FRONT, DECK_Z), (-0.3, DECK_Y[1], DECK_Z)),
        ("run %.1f m, 20 x 0.195 m rise" % (FOOT_X - DECK_X), (DECK_X, DECK_Y[0] - 0.6, 0.05), (FOOT_X, DECK_Y[0] - 0.6, 0.05))]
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
    for text, p0, p1 in DIMS:
        a, b = world_to_camera_view(sc, cam, Vector(p0)), world_to_camera_view(sc, cam, Vector(p1))
        if all(0 < q.x < 1 and 0 < q.y < 1 and q.z > 0 for q in (a, b)):
            out.append({"id": "DIM", "kind": "dim", "text": text, "x": a.x, "y": 1 - a.y, "x2": b.x, "y2": 1 - b.y, "vis": True})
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
        "iso": shot2("iso", (95, 95, 85), (0, 0, 8), scale=86),
        "stairs_tp": shot2("stairs_tp", (-10.5, 32.0, 2.6), (-5.0, 22.6, 2.2), lens=20),       # behind a Master, eye height
        "stairs_top": shot2("stairs_top", (0.0, 22.0, 60.0), (0.0, 22.0, 0.0), scale=32),     # plan view, for the widths
        "crown_tp": shot2("crown_tp", (-12.0, 31.0, 2.4), (0.0, 0.0, 17.0), lens=30),          # on the ground, eye height, between arm and tower
        "crown_close": shot2("crown_close", (6.5, 11.5, 8.6), (0.0, 0.0, 17.5), lens=24),     # a Master's eye on step 2 (6.6 m)
        "pulpit_eye": shot2("pulpit_eye", (0.7, 26.2, 6.6), (0.0, 0.0, 13.0), lens=24),     # v05: third person behind the Master on the Pulpit, looking at the engine
        "pulpit_tp": shot2("pulpit_tp", (-3.4, 27.0, 6.0), (0.3, 21.6, 4.3), lens=22)}          # v04: on the deck, eye height, off to one side so the Master does not hide the Lectern
LABELS = {}
import json
# ---- v05: the flywheel options. Scale each flywheel in its own plane about its hub (south hub 0, 16, 4.5; E/N/W copies rotated) ----
FLYW = [o for o in bpy.data.objects if o.name.startswith("Drive_Flywheel")]
BASE = {o.name: o.matrix_world.copy() for o in FLYW}
def wcen(o, mw):                                                               # world centre of the bounding box (origins sit at 0,0,0)
    return sum((mw @ Vector(cn) for cn in o.bound_box), Vector()) / 8.0
CEN = {o.name: wcen(o, BASE[o.name]) for o in FLYW}
HUB0 = Vector((0.0, 16.0, 4.5))
def set_fly(k):
    f = FLY[k]
    for o in FLYW:
        mw = BASE[o.name]; c = CEN[o.name]
        ang = round(math.degrees(math.atan2(c.x, c.y)) / 90.0) * 90.0          # which face: 0 south (+y), 90 east, ...
        Rz = Matrix.Rotation(math.radians(-ang), 4, "Z"); hub = Rz @ HUB0
        S = Matrix.Diagonal((f, 1.0, f, 1.0))                                   # grow in the wheel's plane (x, z on the south face), not its thickness
        o.matrix_world = Matrix.Translation(hub) @ Rz @ S @ Rz.inverted() @ Matrix.Translation(-hub) @ mw
    bpy.context.view_layer.update()
    w = [o for o in FLYW if abs(CEN[o.name].x) < 1 and CEN[o.name].y > 10][0]
    bb = [w.matrix_world @ Vector(cn) for cn in w.bound_box]
    lo = [min(v[i] for v in bb) for i in range(3)]; hi = [max(v[i] for v in bb) for i in range(3)]
    print("FLY %s dia %.2f m, top %.2f m, x %.2f..%.2f, y %.2f..%.2f" % (k, hi[0] - lo[0], hi[2], lo[0], hi[0], lo[1], hi[1]))
    return {"dia": round(hi[0] - lo[0], 2), "top": round(hi[2], 2), "x": [round(lo[0], 2), round(hi[0], 2)], "y": [round(lo[1], 2), round(hi[1], 2)]}
light("day"); set_state("rev"); sc.render.resolution_x, sc.render.resolution_y = 1600, 1000
LABELS["fly"] = {}
for k in FLY:
    LABELS["fly"][k] = set_fly(k)
    for v, cam in (("thirdp", "thirdp"), ("pulpit", "pulpit_eye"), ("front", "front")):
        sc.camera = CAMS[cam]; sc.render.filepath = os.path.join(RD, TAG % ("fly%s_%s" % (k, v)))
        bpy.ops.render.render(write_still=True); print("RENDERED fly", k, v)
json.dump(LABELS["fly"], open(LABJ, "w"), indent=1); print("LABELS", LABJ)
set_fly(FLY_MAIN)
bpy.ops.wm.save_as_mainfile(filepath=BLEND); print("SAVED", BLEND)
