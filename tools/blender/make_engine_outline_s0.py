# Stage-0 GAME MODEL of the grey engine outline (the 1.5x layout stand-in) for Unity:
# GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v01.fbx. Art, 2026-12-02. Rule 17: no layout geometry in code; this replaces
# EngineCore.MakeOutline + LayoutMarks.Build (steps). NOT the relic (the director's model).
# Sizes from the code at engine_scale 1.5 (R 23): W = 2R+1 = 47 m; 4 steps of 2.2 m, each 10 m narrower (47/37/27/17);
# Intake_0..3 rims (Grid.Dirs order N, E, S, W) on the ground at the face; Core pit disc d 5.6 at 8.85 m; 6 sockets r 0.3 on a 3.4 m ring
# at 9.1 m; empties FireAt (10 m) and CoreLight (12 m).
# NEW: the LD's Z2 tray recess in every face of the bottom step: x -11.5..+11.5, 1.6 m deep (face 23.5 -> 21.9), 1.9 m high
# (a 0.3 m lintel above it). The Pulpit deck (3.6-3.9 m, 22.9..25.15 out) clears the outline without a slot: step 0 tops out at 2.2 m
# and step 1's face is at 18.5 m.
# Format = the Gasket's: 1 m, Y up, forward -Z / up Y, FBX_SCALE_ALL, Bake Axis Conversion; pivot = engine centre on the ground,
# world-aligned (built in world x/y = Unity X/Z, then turned 180 deg because these exports map Blender -Y to Unity +Z).
# Colliders: COL_* boxes (hidden): the core block + the recess sides and lintels to 3 m, the same 3 m as today's BoxCollider.
# v02 (2026-12-02, Systems + LD tray v02: basins sunk, plates 0.5 m): recess 2.0 m deep, OPEN-TOPPED notch (no lintel) so the sky lights
# the basins and plates; the GM's mouth arch goes on the notch back wall (not modelled here yet).
# v03 (2026-12-02): the GM intake arches in the recess back walls (see AX/AR below). v02 = -- --ver v02 --arches 0
# Run: blender -b --factory-startup --python tools/blender/make_engine_outline_s0.py [-- --ver v01 --depth 1.6 --lintel 1 --arches 0]
import bpy, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_forecourt_s0 as FC
R, P = FC.R, FC.P
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v13")      # v12: Casting Wheel notch run out to the face under the deck grate (LD + Systems + Lead); v11: = v10 with the deck 2.0 deep (Lead), COL roof cut o -2.0; v10: plate bay filled (P2 shelf) + stair slots + COL cut under flight/landing/deck (D-in); v09: hood top 1.80 (LD); v08: intake A (trays out): recess = plate bay +-5, Lips mouths +-11.5/+-13.5 in the outer face + hood brows; v07: + the 8 intake mouths cut out of COL_Engine (Lead); v06: COL_Engine cut round the two slots (LD grey box clash); v05 rebuild: -- --ver v05; v01: 1.6 m recess + 0.3 m lintel; v02: 2.0 m open notch (Systems + LD v02); v03: + the GM intake arches; v04: GM fixes (chute lip, deep dark, smaller valve)
GM4 = VER >= "v04"
COLCUT = VER >= "v06"
MOUTHCOL = VER >= "v07"
SLOTS = VER >= "v05"                                         # v05: Casting Wheel slot + flywheel bay (Systems parts list A7/A8)                                           # v03 rebuild: -- --ver v03
ARCHES = arg("--arches", "1") == "1"                         # v01/v02: -- --arches 0
DEPTH = float(arg("--depth", "2.0")); LINTEL = arg("--lintel", "0") == "1"
ROOT = R.ROOT
OUTDIR = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout"); os.makedirs(OUTDIR, exist_ok=True)
SRC = os.path.join(ROOT, "ArtSource", "Environment", "EngineOutline"); RD = os.path.join(SRC, "renders"); os.makedirs(RD, exist_ok=True)
LAYOUT = OUTDIR
if VER >= "v13": OUTDIR = SRC                                 # v13+: Art does not write into Unity Assets; the Coder copies it in
RR = 23; W = 2 * RR + 1; H = W / 2.0                       # 47 m, face at 23.5
STEP_H, SHRINK = 2.2, 2 * round(RR * 0.22)                  # 2.2 m, 10 m
RX, RD_, RH, LH = 11.5, DEPTH, (1.9 if LINTEL else STEP_H), STEP_H                     # recess half width, depth, height; lintel top = step top
IN = H - RD_                                                 # 21.9: recess back wall
R.PAL.update(arch_deep="#34302D", arch_dark="#4A4542", band="#9A948A", valve="#5E5F66", brass="#C9973F", eng0="#6B6B70", eng1="#78787D", eng2="#85858A", eng3="#929297", rim="#8C8C8C", core="#402114", sock="#26202E")
MATN = {"eng0": "M_PH_EngineStep0", "eng1": "M_PH_EngineStep1", "eng2": "M_PH_EngineStep2", "eng3": "M_PH_EngineStep3",
        "rim": "M_PH_EngineRim", "core": "M_PH_EngineCore", "sock": "M_PH_EngineSocket",
        "arch_dark": "M_PH_IntakeDark", "arch_deep": "M_PH_IntakeDeep", "band": "M_PH_IntakeBand", "valve": "M_PH_IntakeValve", "brass": "M_PH_Brass"}
SIDE = {0: ("W", "E"), 1: ("S", "N"), 2: ("E", "W"), 3: ("N", "S")}   # local x < 0 / > 0 of face k, in compass words
FACES = "SENW"
# GM intake arch (reports/engine-brief/GM - Trays, forecourt and smoke fronts v0.md section 4; Systems limits): one per basin at
# x +-10.5, cut into the recess back wall only; opening 1.6 x 1.8 m, round head r 0.8, sill 0.15 m; 0.6 m straight in, then the floor
# slopes down into a dark chute (dark, not near-black); 0.2 m carved band (outer 2.0 m) with 16 tick notches + the open-valve keystone;
# a lifted poppet valve head (0.8 m disc) in the top of the opening, its own node so the code can drop it shut later. Visual only.
AX, AR, ASILL, ASPRING = 10.5, 0.8, 0.15, 1.15                # centre x, head radius, sill, spring line (sill + 1.8 - r)
# v08 (2026-12-02, sys-trays-out A locked): the trays stick 2 m OUT of the face, so the intake recess goes. The recess shrinks to the
# plate bay (x +-5, 2 m deep, open top); the face is solid behind the trays and carries the GM "Lips" mouths: one arch per basin,
# centred x +-11.5 (fuel) and +-13.5 (ore), cut into the OUTER face; one hood brow over both per side (projects 0.3 m, top ~1.85 m,
# over the back 0.3 m strip only). Arches are smaller so the brow stays at ~1.8 m: 1.4 m wide, sill 0.1 (the brass lip), crown 1.3.
TRAYA = VER >= "v08"
AXS, FY = (AX,), (H if TRAYA else IN)                        # arch centres (local x > 0) and the wall plane (|y|) they are cut into
if TRAYA:
    RX = 5.0; AXS = (11.5, 13.5); AR, ASILL, ASPRING = 0.7, 0.1, 0.6
HOOD = (10.3, 14.7, 0.3, 1.55, 1.85)                         # v08 brow: x0, x1, projection, bottom, top
# v09 (LD v05 rule: the hood stays <= 1.8 m): brow slab 1.52..1.58, sloped cap to 1.66 at the front and 1.80 at the wall
if VER >= "v09": HOOD = (10.3, 14.7, float(arg("--hoodpj", "0.3")), 1.52, 1.68)
# v10 (2026-12-02, director: bar plates P2 + deck D-in; Systems final numbers, LD grey box v06): per face (local south, o = metres
#   into the face from the face line, so o -1.55..0 = y -H..-H+1.55):
#   - the plate bay recess (x +-5) is FILLED solid: the face is flat; the bars go out to the 9 x 2 brass shelf (LD model).
#   - stair slot per side: x +-4.6..8.5, o -1.55..0, from below the ground up through step 0 (2.2), open to the sky.
#   - COL_Engine (solid to 3.0) cut under the flight, the landing and the deck: x -8.5..8.5, o -2.25..0, 2.2..3.0 on the step 0
#     roof, plus the stair slots down to the ground. The deck itself (x +-2, top 3.9, bronze grate x +-1.2) is the LD's model.
FILL = STAIRS = VER >= "v10"
# v12 (2026-12-02, LD, OK Systems + Lead): the Casting Wheel slot runs out to the face under the deck grate, so the grate looks
#   down onto the wheel's gate: x +-1.2, o -2.0..0, from z 1.3 (clear of the face gutter top 1.2) up through the step 0 roof (2.2)
NOTCH = VER >= "v12"
# v13 (2026-12-02, Lead): the two side bar mouths of LD grey box v08 (iron x -3, copper x +3; x 0 = the Casting Wheel notch) cut
#   into each face: 0.6 m wide, sill 1.1, top 1.5, 0.6 m deep, dark inside. Visual only (the collider stays solid; the bars spawn
#   at the LD's BarMouth_* empties, 0.3 m out). v13+ export to ArtSource/Environment/EngineOutline (the Coder imports; not into Assets).
BARM = VER >= "v13"
BARM_X, BARM_W, BARM_SILL, BARM_TOP, BARM_D = (-3.0, 3.0), 0.6, 1.1, 1.5, 0.6
SLOT_X, SLOT_O, DECK_X, DECK_O, COL_TOP = (4.6, 8.5), 1.55, 8.5, float(arg("--decko", "2.0" if VER >= "v11" else "2.25")), 3.0

def rotk(parts, k):                                          # k = 0 south (face at y = -H), 1 east, 2 north, 3 west (world axes)
    return FC.rot(parts, k)

def step0_parts():
    """bottom step with a recess in each face, as non-overlapping boxes"""
    p = [R.p_box((-IN, -IN, 0), (IN, IN, STEP_H))]          # core square
    for k in range(4):
        side = [R.p_box((-IN, -H, 0), (-RX, -IN, STEP_H)), R.p_box((RX, -H, 0), (IN, -IN, STEP_H))]   # beside the recess
        if LINTEL: side.append(R.p_box((-RX, -H, RH), (RX, -IN, STEP_H)))                              # v01 lintel
        p += rotk(side, k)
        p += rotk([R.p_box((IN, -H, 0), (H, -IN, STEP_H))], k)                                         # one corner square per face
    return p

def arch_ring(x0, y, sill, r=AR, n=14):
    pts = [(x0 - r, y, sill), (x0 + r, y, sill)]
    pts += [(x0 + r * math.cos(math.pi * i / n), y, ASPRING + r * math.sin(math.pi * i / n)) for i in range(n + 1)]
    return pts

def loft(a, b):
    n = len(a); v = a + b
    f = [tuple(reversed(range(n))), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f

def arch_cutters(k):
    out = []
    for sx, ax in [(a, b) for a in (-1, 1) for b in AXS]:
        x0 = sx * ax
        out.append(loft(arch_ring(x0, -FY - 0.3, ASILL), arch_ring(x0, -FY + 0.6, ASILL)))       # 0.6 m straight in
        if GM4:   # v04: a 0.5 m lip at the 0.6 m mark, then the floor slopes down below the ground, out of sight
            out.append(loft(arch_ring(x0, -FY + 0.59, -0.35), arch_ring(x0, -FY + 2.0, -0.9)))
        else:
            out.append(loft(arch_ring(x0, -FY + 0.55, ASILL), arch_ring(x0, -FY + 2.0, 0.03)))     # the chute, floor sloping down
    return rotk(out, k)

def band_parts(x0, k):
    """carved band round the head and sides (0.2 m, outer 2.0 m), proud 0.04 of the back wall; 16 ticks; keystone"""
    y0, y1 = -FY - 0.04, -FY + 0.001
    band, ticks, key = [], [], []
    band.append(R.p_box((x0 - AR - 0.2, y0, ASILL), (x0 - AR, y1, ASPRING)))
    band.append(R.p_box((x0 + AR, y0, ASILL), (x0 + AR + 0.2, y1, ASPRING)))
    n = 16
    for i in range(n):
        a0, a1 = math.pi * i / n, math.pi * (i + 1) / n
        p = [(x0 + rr * math.cos(a), yy, ASPRING + rr * math.sin(a)) for a in (a0, a1) for rr in (AR, AR + 0.2) for yy in (y0, y1)]
        band.append((p, [(0, 2, 6, 4), (1, 5, 7, 3), (0, 4, 5, 1), (2, 3, 7, 6), (0, 1, 3, 2), (4, 6, 7, 5)]))
    for sx in (-1, 1):                                                     # 4 ticks up each side + 8 round the head = 16 fires
        for j in range(4):
            z = (ASILL + 0.1 + j * (ASPRING - ASILL - 0.15) / 3) if TRAYA else (ASILL + 0.18 + j * 0.27); xc = x0 + sx * (AR + 0.1)
            ticks.append(R.p_box((xc - 0.07, y0 - 0.012, z - 0.025), (xc + 0.07, y0 + 0.01, z + 0.025)))
    for i in range(8):
        a = math.pi * (i + 0.5) / 8
        xc, zc = x0 + (AR + 0.1) * math.cos(a), ASPRING + (AR + 0.1) * math.sin(a)
        ticks.append(R.p_box((xc - 0.03, y0 - 0.012, zc - 0.03), (xc + 0.03, y0 + 0.01, zc + 0.03)))
    kz = ASPRING + AR + 0.1                                                # keystone: the open-valve mark (a dot over an open notch)
    key.append(R.p_box((x0 - 0.12, y0 - 0.05, kz - 0.13), (x0 + 0.12, y0, kz + 0.14)))
    key.append(R.p_cyl((x0, y0 - 0.05, kz + 0.07), (x0, y0 - 0.08, kz + 0.07), 0.035, 10))
    ticks.append(R.p_box((x0 - 0.03, y0 - 0.062, kz - 0.11), (x0 + 0.03, y0 - 0.049, kz + 0.01)))
    return rotk(band, k), rotk(ticks, k), rotk(key, k)

def valve_parts(x0, k):
    zc, vr = (ASPRING + 0.4, 0.22) if TRAYA else ((1.68, 0.28) if GM4 else (1.45, 0.4))                          # v04: up in the arch head (crown 1.95), 0.56 m disc
    return rotk([R.p_cyl((x0, -FY + 0.25, zc), (x0, -FY + 0.33, zc), vr, 16),             # lifted poppet head
                 R.p_cyl((x0, -FY + 0.33, zc), (x0, -FY + 0.45, zc), vr, 16, r2=vr * 0.3), # fillet
                 R.p_cyl((x0, -FY + 0.45, zc), (x0, -FY + 1.4, zc), 0.05, 8)], k)        # stem into the chute

def cut_step0(step0):
    """v03: Step0 = one box minus the recesses (open top) and the 8 arch tunnels (EXACT boolean; new faces take the cutter material)"""
    import bmesh
    coll = bpy.data.collections.new("Cutters"); bpy.context.scene.collection.children.link(coll)
    rec = []
    for k in range(4):
        rec += rotk([R.p_box((-RX, -H - 0.2, (-1.1 if GM4 else -0.2)), (RX, -IN, (RH if LINTEL else STEP_H + 0.2)))], k)
    objs = [] if FILL else [R.obj("CUT_Recess", rec, "eng0", coll=coll)]
    for k in range(4): objs.append(R.obj("CUT_Arch_%d" % k, arch_cutters(k), "arch_dark", coll=coll))
    for o in objs:
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()
    m = step0.modifiers.new("Cut", "BOOLEAN"); m.operation = "DIFFERENCE"; m.solver = "EXACT"
    m.operand_type = "COLLECTION"; m.collection = coll
    if hasattr(m, "material_mode"): m.material_mode = "TRANSFER"
    bpy.ops.object.select_all(action="DESELECT"); step0.select_set(True); bpy.context.view_layer.objects.active = step0
    bpy.ops.object.modifier_apply(modifier="Cut")
    for o in objs: bpy.data.objects.remove(o)
    bpy.data.collections.remove(coll)
    # the tunnel faces (behind the back wall, inside an arch) get the dark material; the boolean does not carry it over here
    me = step0.data
    if R.mat("arch_dark").name not in [m.name for m in me.materials if m]: me.materials.append(R.mat("arch_dark"))
    di = [i for i, m in enumerate(me.materials) if m and m.name == R.mat("arch_dark").name][0]
    me.materials.append(R.mat("arch_deep")); dd = len(me.materials) - 1
    for poly in me.polygons:
        c = poly.center
        for k in range(4):                                      # undo FC.rot k: local = R(-k) * world
            cs, sn = [(1, 0), (0, 1), (-1, 0), (0, -1)][k]
            lx, ly = c.x * cs + c.y * sn, -c.x * sn + c.y * cs
            if ly < -FY + 0.005 and ly > -H: continue
            if min(abs(abs(lx) - a) for a in AXS) <= AR + 0.01 and -FY + 0.005 < ly < -FY + 2.05 and c.z < STEP_H - 0.1:
                poly.material_index = dd if (GM4 and ly > -FY + 0.62) else di; break

def cut_slots(obj, mat):
    """v05, per face (local south, ly = -r): the notch's open top runs back over the Casting Wheel and the bevel shaft to the
    flywheel bay (slot x +-1.2, r 21.6..16.4), and the flywheel bay x +-3.5, r 16.5..15.5; both from y 1.0 up through step 1"""
    import bmesh
    coll = bpy.data.collections.new("SlotCutters"); bpy.context.scene.collection.children.link(coll); cuts = []
    for k in range(4):                                       # one object per box (overlapping boxes in one mesh break EXACT)
        for j, bx in enumerate((((-1.2, -IN - 0.1, 1.0), (1.2, -16.4, 2 * STEP_H + 0.3)), ((-3.5, -16.5, 1.0), (3.5, -15.5, 2 * STEP_H + 0.3)))):
            c = R.obj("CUT_Slot_%d_%d" % (k, j), rotk([R.p_box(*bx)], k), mat, coll=coll)
            bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(c.data); bm.free(); cuts.append(c)
    m = obj.modifiers.new("Slots", "BOOLEAN"); m.operation = "DIFFERENCE"; m.solver = "EXACT"
    m.operand_type = "COLLECTION"; m.collection = coll
    bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier="Slots")
    for c in cuts: bpy.data.objects.remove(c)
    bpy.data.collections.remove(coll)

def cut_mouths(obj):
    """v07: the intake mouths (arch x AX +-AR, sill to crown, 2 m deep into the chute) cut out of the collider, one box per mouth"""
    import bmesh
    coll = bpy.data.collections.new("MouthCutters"); bpy.context.scene.collection.children.link(coll); cuts = []
    for k in range(4):
        for sx, ax in [(a, b) for a in (-1, 1) for b in AXS]:
            x0 = sx * ax
            c = R.obj("CUT_Mouth_%d_%d_%d" % (k, sx, int(ax * 10)), rotk([R.p_box((x0 - AR, -FY - 0.1, ASILL), (x0 + AR, -FY + 2.0, ASPRING + AR))], k), "eng0", coll=coll)
            bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(c.data); bm.free(); cuts.append(c)
    m = obj.modifiers.new("Mouths", "BOOLEAN"); m.operation = "DIFFERENCE"; m.solver = "EXACT"
    m.operand_type = "COLLECTION"; m.collection = coll
    bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier="Mouths")
    for c in cuts: bpy.data.objects.remove(c)
    bpy.data.collections.remove(coll)

def stair_boxes(col):
    """v10, per face (local south): the two stair slots (ground up through step 0, open top); for the collider also the roof cut
    under the flight, landing and deck (2.2 .. above 3.0)"""
    bx = []
    for sx in (-1, 1):
        a0, a1 = sorted((sx * SLOT_X[0], sx * SLOT_X[1]))
        bx.append(((a0, -H - 0.2, -1.2), (a1, -H + SLOT_O, (COL_TOP + 0.2) if col else STEP_H + 0.3)))
    if col: bx.append(((-DECK_X, -H - 0.2, STEP_H), (DECK_X, -H + DECK_O, COL_TOP + 0.2)))
    if NOTCH: bx.append(((-1.2, -H - 0.2, 1.3), (1.2, -IN + 0.1, (COL_TOP + 0.2) if col else STEP_H + 0.3)))   # meets the slot at -IN - 0.1
    return bx

def cut_barmouths(obj):
    import bmesh
    coll = bpy.data.collections.new("BarMouthCutters"); bpy.context.scene.collection.children.link(coll); cuts = []
    for k in range(4):
        for j, x0 in enumerate(BARM_X):
            c = R.obj("CUT_BarMouth_%d_%d" % (k, j), rotk([R.p_box((x0 - BARM_W / 2, -H - 0.2, BARM_SILL), (x0 + BARM_W / 2, -H + BARM_D, BARM_TOP))], k), "arch_dark", coll=coll)
            bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(c.data); bm.free(); cuts.append(c)
    if R.mat("arch_dark").name not in [m.name for m in obj.data.materials if m]: obj.data.materials.append(R.mat("arch_dark"))
    m = obj.modifiers.new("BarMouths", "BOOLEAN"); m.operation = "DIFFERENCE"; m.solver = "EXACT"
    m.operand_type = "COLLECTION"; m.collection = coll
    if hasattr(m, "material_mode"): m.material_mode = "TRANSFER"
    bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier="BarMouths")
    for c in cuts: bpy.data.objects.remove(c)
    bpy.data.collections.remove(coll)

def cut_stairs(obj, mat, col=False):
    import bmesh
    coll = bpy.data.collections.new("StairCutters"); bpy.context.scene.collection.children.link(coll); cuts = []
    for k in range(4):
        for j, b in enumerate(stair_boxes(col)):              # one object per box (overlapping boxes in one mesh break EXACT)
            c = R.obj("CUT_Stair_%d_%d" % (k, j), rotk([R.p_box(*b)], k), mat, coll=coll)
            bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(c.data); bm.free(); cuts.append(c)
    m = obj.modifiers.new("Stairs", "BOOLEAN"); m.operation = "DIFFERENCE"; m.solver = "EXACT"
    m.operand_type = "COLLECTION"; m.collection = coll
    bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier="Stairs")
    for c in cuts: bpy.data.objects.remove(c)
    bpy.data.collections.remove(coll)

def collider_parts():
    p = [R.p_box((-IN, -IN, 0), (IN, IN, 3.0))]
    for k in range(4):
        if FILL: p += rotk([R.p_box((-IN, -H, 0), (IN, -IN, 3.0)), R.p_box((IN, -H, 0), (H, -IN, 3.0))], k); continue
        p += rotk([R.p_box((-IN, -H, 0), (-RX, -IN, 3.0)), R.p_box((RX, -H, 0), (IN, -IN, 3.0)), R.p_box((IN, -H, 0), (H, -IN, 3.0))]
                  + ([R.p_box((-RX, -H, RH), (RX, -IN, 3.0))] if LINTEL else []), k)
    return p

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    root = bpy.data.objects.new("EngineOutline", None); bpy.context.scene.collection.objects.link(root)
    if ARCHES:
        st0 = R.obj("Step0", [R.p_box((-H, -H, (-1.0 if GM4 else 0)), (H, H, STEP_H))], "eng0"); st0.parent = root; cut_step0(st0)   # v04: box goes 1 m below ground so the chute drops out of sight
        for k in range(4):
            for i, sx, ax in [(i, sx, ax) for i, sx in enumerate((-1, 1)) for ax in AXS]:
                b, t, kk = band_parts(sx * ax, k); nm = "%s_%s" % (FACES[k], SIDE[k][i]) + (("_Fuel" if ax < 12.5 else "_Ore") if TRAYA else "")
                parts = [R.obj("ArchBand_" + nm, b, "band"), R.obj("ArchTicks_" + nm, t, "arch_dark"), R.obj("ArchKey_" + nm, kk, "brass")]
                bpy.ops.object.select_all(action="DESELECT")
                for o in parts: o.select_set(True)
                bpy.context.view_layer.objects.active = parts[0]; bpy.ops.object.join()
                a = bpy.context.view_layer.objects.active; a.name = a.data.name = "Arch_" + nm; a.parent = root
                R.obj("Valve_" + nm, valve_parts(sx * ax, k), "valve").parent = root
            if TRAYA:                                        # v08: one hood brow per side over both Lips mouths (a slab + a sloped cap)
                for i, sx in enumerate((-1, 1)):
                    x0, x1, pj, zb, zt = HOOD; a0, a1 = sorted((sx * x0, sx * x1))
                    slab = R.p_box((a0, -H - pj, zb), (a1, -H + 0.001, zt - 0.1))
                    cap = ([(a0, -H - pj, zt - 0.1), (a1, -H - pj, zt - 0.1), (a1, -H + 0.001, zt - 0.1), (a0, -H + 0.001, zt - 0.1),
                            (a0, -H - pj, zt - 0.02), (a1, -H - pj, zt - 0.02), (a1, -H + 0.001, zt + 0.12), (a0, -H + 0.001, zt + 0.12)],
                           [(0, 3, 2, 1), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7)])
                    R.obj("Hood_%s_%s" % (FACES[k], SIDE[k][i]), rotk([slab, cap], k), "band").parent = root
    else:
        R.obj("Step0", step0_parts(), "eng0").parent = root
    for i in range(1, 4):
        w = W / 2.0 - i * SHRINK / 2.0
        so = R.obj("Step%d" % i, [R.p_box((-w, -w, i * STEP_H), (w, w, (i + 1) * STEP_H))], "eng%d" % i); so.parent = root
        if SLOTS and i == 1: cut_slots(so, "eng1")
    if SLOTS: cut_slots(bpy.data.objects["Step0"], "eng0")
    if STAIRS: cut_stairs(bpy.data.objects["Step0"], "eng0")
    if BARM: cut_barmouths(bpy.data.objects["Step0"])
    # Intake rims, code order Grid.Dirs = N, E, S, W: on the ground just inside the face line (Half - 0.22, 0.3 deep, 0.05 high)
    for i, k in enumerate((2, 1, 0, 3)):                      # Dirs index -> rotk face
        c = -(H - 0.22)
        R.obj("Intake_%d" % i, rotk([R.p_box((-(W - 1) / 2, c - 0.15, 0), ((W - 1) / 2, c + 0.15, 0.05))], k), "rim").parent = root
    R.obj("Core", [R.p_cyl((0, 0, 8.82), (0, 0, 8.88), 2.8, 24)], "core").parent = root
    for i in range(6):
        a = (i + 0.5) / 6 * math.pi * 2
        bpy.ops.mesh.primitive_uv_sphere_add(segments=8, ring_count=6, radius=0.3, location=(math.sin(a) * 3.4, math.cos(a) * 3.4, 9.1))
        s = bpy.context.active_object; s.name = "Socket_%d" % i; s.data.name = s.name
        s.data.materials.append(R.mat("sock")); s.parent = root
        bpy.context.view_layer.update(); s.data.transform(s.matrix_basis); s.matrix_basis.identity(); s.parent = root
    if COLCUT:                                               # v06: the core box gets the same slot cut as the steps, then the side boxes join it
        col = R.obj("COL_Engine", collider_parts()[:1], "eng0"); cut_slots(col, "eng0")
        if MOUTHCOL: cut_mouths(col)
        if STAIRS:                                           # v10: cut the core and each face's front box on their own, then join
            cut_stairs(col, "eng0", col=True); parts = collider_parts()[1:]; rest_objs = []
            for k in range(4):
                fr = R.obj("COL_front_%d" % k, [parts[2 * k]], "eng0"); cut_stairs(fr, "eng0", col=True); rest_objs.append(fr)
                rest_objs.append(R.obj("COL_corner_%d" % k, [parts[2 * k + 1]], "eng0"))
            bpy.ops.object.select_all(action="DESELECT")
            for o in rest_objs: o.select_set(True)
            bpy.context.view_layer.objects.active = rest_objs[0]; bpy.ops.object.join(); rest = bpy.context.view_layer.objects.active
        else:
            rest = R.obj("COL_rest", collider_parts()[1:], "eng0")
        bpy.ops.object.select_all(action="DESELECT"); col.select_set(True); rest.select_set(True); bpy.context.view_layer.objects.active = col
        bpy.ops.object.join(); col = bpy.context.view_layer.objects.active; col.name = col.data.name = "COL_Engine"
    else:
        col = R.obj("COL_Engine", collider_parts(), "eng0")
    col.data.materials.clear(); col.parent = root; col.hide_render = True
    for nm, z in (("FireAt", 10.0), ("CoreLight", 12.0)):
        e = bpy.data.objects.new(nm, None); e.location = (0, 0, z); bpy.context.scene.collection.objects.link(e); e.parent = root
    for m in bpy.data.materials:
        for key, nm in MATN.items():
            if m.name in ("M_" + key, "PH_" + key): m.name = nm
    for o in bpy.data.objects:                                # world x/y -> 180 deg so Unity X/Z = world x/y
        if o.type == "MESH":
            for v in o.data.vertices: v.co.x, v.co.y = -v.co.x, -v.co.y
            o.data.update()
    return root

def tree(o):
    yield o
    for c in o.children: yield from tree(c)

if __name__ == "__main__":
    root = build()
    path = os.path.join(OUTDIR, "PH_EngineOutline_s0_%s.fbx" % VER)
    if os.path.exists(path): print("EXISTS, not overwriting:", path); sys.exit(0)
    bpy.ops.object.select_all(action="DESELECT")
    for o in tree(root): o.select_set(True)
    for m in bpy.data.materials:                                   # FBX carries the node Base Color, not diffuse_color: copy it (fixed 2026-12-02; earlier exports came in 0.8 grey)
        m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
        if b: b.inputs["Base Color"].default_value = [((c * 12.92) if c <= 0.0031308 else (1.055 * c ** (1 / 2.4) - 0.055)) for c in m.diffuse_color[:3]] + [1.0]   # sRGB hex values, like the LD files (Unity reads FBX colours as sRGB)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
    print("EXPORTED", path)
    ms = [o for o in tree(root) if o.type == "MESH" and not o.name.startswith("COL_")]
    print("STATS verts %d tris %d nodes %d" % (sum(len(o.data.vertices) for o in ms),
          sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in ms), len(list(tree(root)))))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "PH_EngineOutline_s0_%s.blend" % VER))
    # check: re-import with the Gasket and the LD's trays, print Unity-axis bounds, render
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for f in ("PH_EngineOutline_s0_%s.fbx" % VER, "PH_Gasket_s0_v04.fbx") + (() if TRAYA else ("LD_Trays_Z2_s0.fbx",)):   # v08: the old in-recess trays no longer fit
        fp = os.path.join(OUTDIR if f.startswith("PH_EngineOutline") else LAYOUT, f)
        if os.path.exists(fp): bpy.ops.import_scene.fbx(filepath=fp, axis_forward="-Z", axis_up="Y")
    for o in bpy.data.objects:
        if o.type == "MESH" and (o.name.startswith(("Step", "Intake_", "COL_Engine", "Core", "Basin_inL", "Plate_out"))):
            ws = [o.matrix_world @ v.co for v in o.data.vertices]
            print("NODE %-14s unityX %7.2f..%7.2f unityZ %7.2f..%7.2f y %5.2f..%5.2f" % (o.name, min(-p.x for p in ws), max(-p.x for p in ws),
                  min(-p.y for p in ws), max(-p.y for p in ws), min(p.z for p in ws), max(p.z for p in ws)))
        if o.name.startswith("COL_"): o.hide_render = True
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    R.obj("Ground", [R.p_box((-90, -90, -0.2), (90, 90, 0))], "fc_ground")
    FC.RD, FC.VER = RD, VER
    FC.shot("EO_iso", FC.iso_cam("C_eo", (0, 0, 3), 70))
    FC.shot("EO_recess_south", FC.iso_cam("C_rs", (0, 23.5, 1.5), 22))      # Blender +Y = Unity -Z (south)
    FC.shot("EO_recess_north_trays", FC.iso_cam("C_rn", (0, -23.5, 1.5), 22, yaw=225))
    if TRAYA:                                                   # which side faces the camera depends on the import; render both
        FC.shot("EO_lips_a", FC.iso_cam("C_la", (-12.5, 23.5, 0.9), 9, yaw=225))
        FC.shot("EO_lips_b", FC.iso_cam("C_lb", (12.5, -23.5, 0.9), 9, yaw=45))
    if BARM:
        FC.shot("EO_barmouths_a", FC.iso_cam("C_ba", (0, 23.5, 1.3), 9, yaw=225))
        FC.shot("EO_barmouths_b", FC.iso_cam("C_bb", (0, -23.5, 1.3), 9, yaw=45))
    if STAIRS:
        FC.shot("EO_stairs_a", FC.iso_cam("C_sa", (0, 23.5, 1.5), 14, yaw=225))
        FC.shot("EO_stairs_b", FC.iso_cam("C_sb", (0, -23.5, 1.5), 14, yaw=45))
