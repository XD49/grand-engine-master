# The WORKING grey box of the engine (step 2): every working part of one face, mirrored to 4, plus see-through
# clearance volumes, so a test shows nothing blocks anything. Level Designer, 2026-12-02.
# Parts list: reports/engine-brief/Systems - Engine grey box parts list.md (Systems leads). Sheet: reports/Level Designer - Engine working grey box s0.md
#
# Solids are the team's own exported files (not rebuilt here):
#   Art   PH_EngineOutline_s0_<newest>.fbx (steps, recess, mouth arches, valves)
#   LD    LD_Trays_Z2_s0.fbx (basins, plates, gutter, stairs, Pulpit)  -> mirrored to E, N, W here
#   Art   PH_Gasket_s0_<v>.fbx for the row (49 -> v05, 73 -> v06; director locked reading 1 = row 73). The sealed-port
#         rubble (Seal_*) is dropped: the grey box shows every face open. Other rows: a placeholder wall.
#   LD    the flywheel drive (parts list A7/A8, Systems 2026-12-02): flywheel, hub, bevels, shaft, Casting Wheel, axle.
#         Built here as Drive_*_S and mirrored; Art reviews, it is not in the outline.
# Volumes (B1..B12 + the two reserves) are built here for the south face, then mirrored for the renders and the
# clash check. Exported: the south-face volumes only -> GrandEngine/Assets/_Game/Art/Layout/LD_EngineGB_Volumes_s0.fbx
# (trigger-only, no colliders; the Coder rotates them with Grid.Rot like the trays).
#
# Frame (import space, the same as Art's files): metres, origin = engine centre, Blender +Y = south (Unity -Z),
# Blender -X = east (Unity +X), z up. a = along the south face (east +), o = out from the face line (23.5).
# Run: blender -b --factory-startup --python tools/blender/make_ld_engine_greybox_s0.py   (GASKET_ROW=73 default)
import bpy, bmesh, math, os, glob, json, re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
LAY = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout")
SRC = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(SRC, "renders")
for d in (SRC, RD): os.makedirs(d, exist_ok=True)
VER = "v08"          # v08: trays v06 hoppers (director yes 2026-12-02); v07c files untouched
TRAYS_FBX = os.path.join(ROOT, "ArtSource", "Environment", "Trays", "LD_Trays_Z2_s0_v06b_hopper.fbx")   # v08 (trays v06b: hoppers + bar mouths) (was LAY/LD_Trays_Z2_s0.fbx)
VOL_DIR = SRC      # v08: volumes go to ArtSource first (team rule); the Coder moves them into Assets/_Game/Art/Layout
ROW = int(os.environ.get("GASKET_ROW", "73"))
FACE, PULPIT_H = 23.5, 3.9
RISER, TREAD, N_RISE, FOOT_X, FLIGHT_O = 0.195, 0.25, 20, 7.5, (-1.55, -0.35)   # v06: stairs moved in (face slot)
DECK_O, LEVER_O, LEVER_A, LB_O = (-2.0, 0.0), -1.55, 0.74, -1.45   # v06b: lever box at the deck's back, face out; lever boss (a 0.74, o -1.55)
# was: DECK_O, LEVER_O = (-2.0, 0.0), -0.75     # v06b: deck D-in LOCKED (director 2026-12-02), 2.0 m deep (Systems: clear of the Casting Wheel reserve)
FACES = (("S", 0), ("E", 90), ("N", 180), ("W", 270))

MOUTH_IN = []      # v03: the intake trays are a SLOT (director: trays 2x2 and out of the outline; Systems redo card).
                   # Was [-12, -11, -10, 10, 11, 12]. The slot volume VOL_TraySlot marks where any option goes.
# v05: director picked trays-out A. One 4x2 twin tray per side (fuel tiles +-11..12, ore +-13..14, rows 0-1), from
#      LD_Trays_Z2_s0.fbx v04. 8 feed points per side: front row 2 on columns +-11..14 (pick row 3), inner side column
#      +-10 rows 0-1 (pick +-9), outer side column +-15 rows 0-1 (pick +-16).
TRAY_FRONT = (11, 12, 13, 14)
TRAY_PORT_COLS = (11, 12)         # front belts that run on out through the port (tiles -12..+12); 13/14 stop before the piers
MOUTH_BAR = []     # v06: the three plates are replaced by the P2 shelf (x +-4.5, rows 0-1), volumes in volumes()
SHELF_FRONT = range(-4, 5)                # 9 front picks on row 2
SHELF_ZONES = (-3, 0, 3)                  # iron / any / copper zone centres (hand + bot output lanes)
VCOL = {"Insert": "#F2D530", "Mouth": "#F28A30", "Belt": "#9A9A9A", "Walk": "#4CCB6A", "Hand": "#38C8E0",
        "Lever": "#3C78F0", "IsoLimit": "#FFFFFF", "Cam3p": "#E6E6FF", "NoBuild": "#E03C3C", "Bot": "#A050E0",
        "Reserve": "#FF60C0", "TraySlot": "#20B0A0", "BarDrop": "#FF8C1A"}


def hexcol(h, a=1.0):
    h = h.lstrip("#"); return [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)] + [a]


MATS = {}
def vmat(kind):
    if kind in MATS: return MATS[kind]
    m = bpy.data.materials.new("M_VOL_" + kind); m.diffuse_color = hexcol(VCOL[kind], 0.22)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b: b.inputs["Base Color"].default_value = hexcol(VCOL[kind]); b.inputs["Alpha"].default_value = 0.22
    try: m.surface_render_method = "BLENDED"
    except Exception: pass
    MATS[kind] = m; return m


def smat(name, col):
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name); m.diffuse_color = hexcol(col); MATS[name] = m; return m


def coll(name, parent=None):
    c = bpy.data.collections.new(name); (parent or bpy.context.scene.collection).children.link(c); return c


def F(a0, a1, o0, o1, z0, z1):
    """south-face box in import space: east = -X, south = +Y"""
    xs = sorted((-a0, -a1)); ys = sorted((FACE + o0, FACE + o1))
    return (xs[0], xs[1], ys[0], ys[1], min(z0, z1), max(z0, z1))


def mesh_from(name, verts, faces, c, mat):
    me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.update()
    o = bpy.data.objects.new(name, me); c.objects.link(o); o.data.materials.append(mat); return o


def box_geo(b):
    x0, x1, y0, y1, z0, z1 = b
    v = [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0), (x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return v, f


def cyl_axis(p0, p1, r, n=16, teeth=0):
    """cylinder between two import-space points; teeth > 0 cuts that many chunky notches (Art: read as gears)"""
    if teeth: n = teeth * 4
    from mathutils import Vector
    a, b = Vector(p0), Vector(p1); d = (b - a).normalized()
    u = d.cross(Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((1, 0, 0))).normalized(); w = d.cross(u)
    rr = [r * (0.8 if teeth and i % 4 >= 2 else 1.0) for i in range(n)]
    v = [tuple(q + rr[i] * (math.cos(2 * math.pi * i / n) * u + math.sin(2 * math.pi * i / n) * w)) for q in (a, b) for i in range(n)]
    f = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f


def P(a, o, h): return (-a, FACE + o, h)                                   # south-face point (a, o, height) -> import space


def drive(c):
    """flywheel drive, south face (parts list A7/A8): returns the meshes"""
    from mathutils import Vector
    mf = smat("M_GB_flywheel", "#8A8F96"); mb = smat("M_GB_brass", "#B8923A"); mc = smat("M_GB_castwheel", "#A0705A")
    s0, s1 = Vector(P(0.0, -6.8, 4.5)), Vector(P(0.6, -4.2, 3.0)); d = (s1 - s0).normalized(); L = (s1 - s0).length   # A8: top end on the flywheel axis; d = (s1 - s0).normalized(); L = (s1 - s0).length
    parts = [("Flywheel", P(0, -7.9, 4.5), P(0, -7.1, 4.5), 3.4, mf, 48),          # D 6.8, 0.8 thick, bay o -8..-7
             ("FlyHub", P(0, -8.0, 4.5), P(0, -7.0, 4.5), 0.5, mf, 16),           # hub D 1.0
             ("HubBevel", P(0, -7.0, 4.5), P(0, -6.8, 4.5), 0.25, mb, 16),        # pinion D 0.5 on the hub
             ("Shaft", tuple(s0), tuple(s0 + d * (L - 0.4)), 0.1, mf, 12),        # D 0.2 (Art: reads from the factory view; Systems had 0.15)
             ("ShaftBevelTop", tuple(s0), tuple(s0 + d * 0.2), 0.25, mb, 16),     # D 0.5 (1:1 with the hub pinion, axes meet)
             ("ShaftBevelLow", tuple(s0 + d * (L - 0.6)), tuple(s0 + d * (L - 0.4)), 0.2, mb, 16),   # D 0.4
             ("CastWheel", P(-0.4, -4.2, 3.0), P(0.4, -4.2, 3.0), 1.75, mc, 40),  # D 3.5, 0.8 wide, axle along a
             ("CastAxle", P(-1.15, -4.2, 3.0), P(1.15, -4.2, 3.0), 0.1, mf, 12),
             ("AxleBevel", P(0.8, -4.2, 3.0), P(1.0, -4.2, 3.0), 0.4, mb, 16)]    # D 0.8 on the axle (2:1, wheel slower)
    out = []
    mid = s0 + d * (L / 2)
    parts.append(("ShaftBearing", tuple(mid - d * 0.18), tuple(mid + d * 0.18), 0.25, mf, 4))   # Art: a bearing block halfway
    teeth = {"HubBevel": 10, "ShaftBevelTop": 10, "ShaftBevelLow": 8, "AxleBevel": 16}            # 1:1 top pair, 2:1 low pair
    for nm, a, b, r, m, n in parts:
        v, f = cyl_axis(a, b, r, n, teeth.get(nm, 0)); o = mesh_from("Drive_%s_S" % nm, v, f, c, m); o["solid"] = "drive"; out.append(o)
    return out


def cyl_geo(cx, cy, r, z0, z1, n=24):
    v = [(cx + r * math.cos(2 * math.pi * i / n), cy + r * math.sin(2 * math.pi * i / n), z) for z in (z0, z1) for i in range(n)]
    f = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f


SHAPES = {}          # volume name -> analytic shape (for the clash check), south face; mirrored copies added later


def vol_box(name, kind, b, c):
    v, f = box_geo(b); o = mesh_from(name, v, f, c, vmat(kind))
    o["vol_kind"] = kind; SHAPES[name] = {"kind": kind, "shape": "box", "b": list(b)}; return o


def vol_cyl(name, kind, a, oo, r, z0, z1, c):
    cx, cy = -a, FACE + oo
    v, f = cyl_geo(cx, cy, r, z0, z1); o = mesh_from(name, v, f, c, vmat(kind))
    o["vol_kind"] = kind; SHAPES[name] = {"kind": kind, "shape": "cyl", "c": [cx, cy], "r": r, "z": [z0, z1]}; return o


def tid(a): return ("m%d" % -a) if a < 0 else ("p%d" % a)


def volumes(c, wall_in_o):
    for a in MOUTH_IN + MOUTH_BAR:
        vol_box("VOL_Insert_%s_S" % tid(a), "Insert", F(a - 0.5, a + 0.5, -1.0, 2.0, 0.1, 1.0), c)          # B1
        vol_box("VOL_Mouth_%s_S" % tid(a), "Mouth", F(a - 0.5, a + 0.5, 0.0, 1.0, 0.0, 0.05), c)           # B2
        vol_cyl("VOL_Hand_%s_S" % tid(a), "Hand", a, 0.5, 3.0, 0.0, 2.0, c)                                 # B5 (= B6 today)
    for a in MOUTH_IN:                                                                                     # B3 out to the port and 5 m past
        vol_box("VOL_Belt_%s_S" % tid(a), "Belt", F(a - 0.5, a + 0.5, 1.0, wall_in_o + 6.0, 0.0, 0.12), c)
    for a in MOUTH_BAR:                                                                                    # B3 bars out through the low bay
        vol_box("VOL_Belt_%s_S" % tid(a), "Belt", F(a - 0.5, a + 0.5, 1.0, 4.5, 0.0, 0.12), c)
    # B4 walk: the row-2 lane, both stairs (tread top + 2.0 m), the landings and the deck
    for sd in (-1, 1):                                                                                    # v05 tray feeds (A)
        for a in TRAY_FRONT:                                                                              # front: own row 2, pick row 3, drop row 1
            a = sd * a
            vol_box("VOL_Insert_tf%s_S" % tid(a), "Insert", F(a - 0.5, a + 0.5, 1.0, 4.0, 0.1, 1.0), c)
            end = wall_in_o + 6.0 if abs(a) in TRAY_PORT_COLS else wall_in_o - 2.0
            vol_box("VOL_Belt_tf%s_S" % tid(a), "Belt", F(a - 0.5, a + 0.5, 3.0, end, 0.0, 0.12), c)
        for a, a_pick, a_drop in ((10, 9, 11), (15, 16, 14)):                                              # sides: rows 0 and 1
            for r in (0, 1):
                lo, hi = sorted((sd * (a_pick), sd * (a_drop)))
                vol_box("VOL_Insert_ts%s_r%d_S" % (tid(sd * a), r), "Insert", F(lo - 0.5, hi + 0.5, r, r + 1.0, 0.1, 1.0), c)
        vol_box("VOL_Mouth_tray%s_S" % ("L" if sd < 0 else "R"), "Mouth", F(sd * 10.5, sd * 14.5, 0.0, 2.0, -0.45, 0.05), c)   # the pit = drop area
        vol_cyl("VOL_Hand_tray%s_S" % ("L" if sd < 0 else "R"), "Hand", sd * 12.5, 1.0, 3.0, 0.0, 2.0, c)
    # v06 P2 shelf: 9 front picks (row 2), 4 side picks (column +-5 rows 0-1, drop on +-6), lanes out of the low bay
    for a in SHELF_FRONT:
        vol_box("VOL_Insert_sf%s_S" % tid(a), "Insert", F(a - 0.5, a + 0.5, 1.0, 4.0, 0.1, 1.0), c)
        vol_box("VOL_Belt_sf%s_S" % tid(a), "Belt", F(a - 0.5, a + 0.5, 3.0, 5.0, 0.0, 0.12), c)
    for sd in (-1, 1):
        for r in (0, 1):
            lo, hi = sorted((sd * 4, sd * 6))
            vol_box("VOL_Insert_ss%s_r%d_S" % (tid(sd * 5), r), "Insert", F(lo - 0.5, hi + 0.5, r, r + 1.0, 0.1, 1.0), c)
        vol_box("VOL_Belt_ss%s_S" % tid(sd * 6), "Belt", F(sd * 5.5, sd * 6.5, 0.0, 5.0, 0.0, 0.12), c)
    vol_box("VOL_Mouth_shelf_S", "Mouth", F(-4.5, 4.5, 0.0, 2.0, 0.42, 0.5), c)
    for nm, a, sill, top in (("Iron", -3.0, 1.1, 1.5), ("Any", 0.0, 1.3, 1.7), ("Copper", 3.0, 1.1, 1.5)):  # v08: the bar drop, mouth -> shelf
        vol_box("VOL_BarDrop_%s_in_S" % nm, "BarDrop", F(a - 0.3, a + 0.3, -0.3, 0.0, sill, top), c)        # inside the opening (the hole)
        vol_box("VOL_BarDrop_%s_out_S" % nm, "BarDrop", F(a - 0.3, a + 0.3, 0.0, 0.6, 0.55, top), c)       # the fall onto the shelf
    for a in SHELF_ZONES:
        vol_cyl("VOL_Hand_shelf%s_S" % tid(a), "Hand", a, 1.0, 3.0, 0.0, 2.0, c)
    # v06 walk: the face lane on row 5, the walk-in to each stair foot (tile +-8, rows 0-4) and the foot landing in the slot
    vol_box("VOL_Walk_face_S", "Walk", F(-8.5, 8.5, 5.0, 6.0, 0.0, 2.0), c)
    for sd, nm in ((-1, "L"), (1, "R")):
        vol_box("VOL_Walk_in%s_S" % nm, "Walk", F(sd * 7.5, sd * 8.5, 0.0, 5.0, 0.0, 2.0), c)
        vol_box("VOL_Walk_foot%s_S" % nm, "Walk", F(sd * 7.5, sd * 8.5, FLIGHT_O[0], 0.0, 0.0, 2.0), c)
    for side, nm in ((-1, "L"), (1, "R")):
        for i in range(N_RISE - 1):
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1); z = RISER * (i + 1)
            vol_box("VOL_Walk_stair%s_%02d_S" % (nm, i), "Walk", F(side * xi, side * xo, FLIGHT_O[0] + 0.1, FLIGHT_O[1] - 0.1, z, z + 2.0), c)   # inside the two rails
        x_top = FOOT_X - TREAD * (N_RISE - 1)
        vol_box("VOL_Walk_landing%s_S" % nm, "Walk", F(side * 2.0, side * x_top, FLIGHT_O[0] + 0.1, FLIGHT_O[1] - 0.1, PULPIT_H, PULPIT_H + 2.0), c)
        # B9 3rd-person camera: 1 m either side of the flight centreline, from head height (tread + 1.8) up to tread + 4.4
        for i in range(0, N_RISE - 1, 3):
            j = min(i + 3, N_RISE - 1); xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * j; z = RISER * (i + 1)
            vol_box("VOL_Cam3p_%s_%02d_S" % (nm, i), "Cam3p", F(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[1] + 0.8, z + 1.8, z + 4.4), c)   # v06: biased out front
        # B11 stair-foot no-build (tiles +-6..8, rows 0-2)
        vol_box("VOL_NoBuild_stair%s_S" % nm, "NoBuild", F(side * 7.5, side * 8.5, 0.0, 5.0, 0.0, 0.3), c)  # v06: tile +-8, rows 0-4 (the walk-in)
    vol_box("VOL_Walk_deck_S", "Walk", F(-2.0, 2.0, DECK_O[0] + 0.06, DECK_O[1] - 0.06, PULPIT_H, PULPIT_H + 2.0), c)
    vol_cyl("VOL_Lever_S", "Lever", LEVER_A, LEVER_O, 1.5, PULPIT_H, PULPIT_H + 1.8, c)                          # B7 (= B6 target)
    vol_box("VOL_IsoLimit_bay_S", "IsoLimit", F(-6.5, 6.5, 0.0, 5.0, 1.0, 12.0), c)                          # v06: low bay, nothing over 1.0
    vol_box("VOL_IsoLimit_face_S", "IsoLimit", F(-5, 5, 0.0, 7.0, 4.9, 12.0), c)                             # B8: nothing over 4.9 within 7 m
    vol_box("VOL_NoBuild_bay_S", "NoBuild", F(-6.5, 6.5, 0.0, 5.0, 0.0, 0.3), c)                             # B11 low parts only (v06 +-6.5, rows 0-4)
    for a, oo in ((-16, 2.5), (-9, 2.5), (-5, 3.5), (5, 3.5), (9, 2.5), (16, 2.5)):                        # B12 bot spots (Systems A)
        vol_cyl("VOL_Bot_%s_S" % (("m%g" % -a) if a < 0 else ("p%g" % a)).replace(".", "_"), "Bot", a, oo, 0.35, 0.0, 1.8, c)
    vol_box("VOL_Reserve_CastWheel_S", "Reserve", F(-1.2, 1.2, -7.1, -2.0, 1.0, 4.8), c)                      # A7 slot
    vol_box("VOL_Reserve_Flywheel_S", "Reserve", F(-3.5, 3.5, -8.0, -7.0, 1.0, 8.0), c)                       # A8


def gasket(c, row):
    """placeholder Gasket on tile row `row` (footing 0.6, sill 0.06, piers on tiles +-13..14), all 4 faces"""
    m = smat("M_GB_wall", "#CFC6B8"); ms = smat("M_GB_sill", "#9C958A")
    t0, t1 = row - 0.5, row + 0.5; pe, ce = 12.5, row - 3.5
    parts = []
    for s in (-1, 1):
        parts.append(("Wall_%s" % ("E" if s > 0 else "W"), (min(s * pe, s * ce), max(s * pe, s * ce), t0, t1, 0, 0.6), m))
        parts.append(("Pier_%s" % ("E" if s > 0 else "W"), (min(s * pe, s * 14.5), max(s * pe, s * 14.5), t0 - 0.3, t1 + 0.3, 0, 3.4), m))
    parts.append(("Sill", (-12.5, 12.5, t0, t1, 0, 0.06), ms))
    for fn, deg in FACES:
        r = math.radians(deg)
        for nm, b, mm in parts:
            v, f = box_geo(b)
            v = [(x * math.cos(r) - y * math.sin(r), x * math.sin(r) + y * math.cos(r), z) for x, y, z in v]
            o = mesh_from("GBWall_%s_%s" % (nm, fn), v, f, c, mm); o["solid"] = "gasket_sill" if nm == "Sill" else "gasket"


def rot_obj_copy(o, deg, suffix, c):
    r = math.radians(deg); me = o.data.copy()
    for v in me.vertices:
        x, y = v.co.x, v.co.y; v.co.x, v.co.y = x * math.cos(r) - y * math.sin(r), x * math.sin(r) + y * math.cos(r)
    n = bpy.data.objects.new(o.name[:-2] + "_" + suffix if o.name.endswith("_S") else o.name + "_" + suffix, me)
    for k in o.keys(): n[k] = o[k]
    c.objects.link(n); return n


def rot_shape(sh, deg):
    r = math.radians(deg); ca, sa = round(math.cos(r)), round(math.sin(r))
    def p(x, y): return (x * ca - y * sa, x * sa + y * ca)
    s = dict(sh)
    if sh["shape"] == "box":
        x0, x1, y0, y1, z0, z1 = sh["b"]; pts = [p(x0, y0), p(x1, y1)]
        s["b"] = [min(pts[0][0], pts[1][0]), max(pts[0][0], pts[1][0]), min(pts[0][1], pts[1][1]), max(pts[0][1], pts[1][1]), z0, z1]
    else:
        s["c"] = list(p(*sh["c"]))
    return s


def import_fbx(path, c):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path, axis_forward="-Z", axis_up="Y")
    new = [o for o in bpy.data.objects if o not in before]
    for o in new:
        for uc in list(o.users_collection): uc.objects.unlink(o)
        c.objects.link(o)
    # bake parents so mesh data is in world space (simple clash maths later)
    for o in new:
        if o.type == "MESH":
            mw = o.matrix_world.copy(); o.parent = None; o.data.transform(mw); o.matrix_world.identity()
    for o in new:
        if o.type == "EMPTY" and not o.children: pass
    return new


def cam(name, loc, target, ortho=None, lens=35):
    from mathutils import Vector
    cd = bpy.data.cameras.new(name)
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    else: cd.lens = lens
    cd.clip_end = 3000
    o = bpy.data.objects.new(name, cd); bpy.context.scene.collection.objects.link(o); o.location = loc
    o.rotation_euler = (Vector(target) - o.location).to_track_quat("-Z", "Y").to_euler(); return o


VIEWK = ("Hand", "IsoLimit", "Cam3p")                                     # view/reach volumes: own render, hidden elsewhere


def vols(mode):
    for o in bpy.data.objects:
        k = o.get("vol_kind")
        if k is None: continue
        o.hide_render = (k in VIEWK) if mode == "work" else (k not in VIEWK) if mode == "view" else False


def shot(c, name, w=1600, h=900):
    sc = bpy.context.scene; sc.camera = c; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = os.path.join(RD, "LD_EngineGB_%s_row%d_%s.png" % (name, ROW, VER))
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    cs = coll("Solids"); cv = coll("Volumes"); cvs = coll("Volumes_S_export", cv)
    outline = sorted(glob.glob(os.path.join(LAY, "PH_EngineOutline_s0_v*.fbx")))[-1]
    for o in import_fbx(outline, cs): o["solid"] = "outline"
    print("OUTLINE", os.path.basename(outline))
    trays = import_fbx(TRAYS_FBX, cs)
    meshes = [o for o in trays if o.type == "MESH"]
    # v05: the A twin trays are back in (trays v04)
    for o in meshes:
        o["solid"] = "trays"; o.name = o.name + "_S"
    for fn, deg in FACES[1:]:
        for o in meshes: rot_obj_copy(o, deg, fn, cs)
    for o in trays:
        if o.type == "EMPTY" and o.name.startswith("Lever_pivot"): o.name = "Lever_pivot_S"
    # v06b: Art's lever box (PH_LeverBox_s0_v01) on its root from the trays FBX (south only; a solid for the clash check)
    lbr = [o for o in trays if o.type == "EMPTY" and o.name.startswith("LeverBox_root")]
    lbf = os.path.join(LAY, "..", "Props", "PH_LeverBox_s0_v01.fbx")
    if lbr and os.path.exists(lbf):
        m = lbr[0].matrix_world.copy()
        for o in import_fbx(lbf, cs):
            if o.type != "MESH": bpy.data.objects.remove(o); continue
            o.data.transform(m); o["solid"] = "leverbox"; o.name = "LB_" + o.name + "_S"
            for fn, deg in FACES[1:]: rot_obj_copy(o, deg, fn, cs)      # v07: every face's deck carries one
        print("LEVERBOX at", tuple(round(v, 3) for v in m.translation), round(math.degrees(m.to_euler().z), 1))
    # v07c: Art's Inspection Port (PH_InspectionPort_s0_v01) in the deck's centre strip, every face (visual; the deck collider stays)
    ipr = [o for o in trays if o.type == "EMPTY" and o.name.startswith("InspectionPort_root")]
    ipf = next((f for f in (os.path.join(LAY, "..", "Props", "PH_InspectionPort_s0_v01.fbx"),
                            os.path.join(ROOT, "ArtSource", "Props", "InspectionPort", "PH_InspectionPort_s0_v01.fbx")) if os.path.exists(f)), None)
    if ipr and ipf:
        m = ipr[0].matrix_world.copy()
        for o in import_fbx(ipf, cs):
            if o.type != "MESH": bpy.data.objects.remove(o); continue
            o.data.transform(m); o["solid"] = "port"; o.name = "IP_" + o.name + "_S"
            for fn, deg in FACES[1:]: rot_obj_copy(o, deg, fn, cs)
        print("PORT at", tuple(round(v, 3) for v in m.translation), round(math.degrees(m.to_euler().z), 1))
    gk = {49: "PH_Gasket_s0_v05.fbx", 73: os.path.basename(sorted(glob.glob(os.path.join(LAY, "PH_Gasket_s0_v*.fbx")))[-1])}.get(ROW)   # 73: newest (v07)
    if gk:
        for o in import_fbx(os.path.join(LAY, gk), cs):
            if "Seal" in o.name: bpy.data.objects.remove(o); continue
            if o.type != "MESH": continue
            o["solid"] = "gasket_sill" if o.name.startswith("Sill") else "gasket"
            o.name = ("COL_GBWall_" + o.name[4:]) if o.name.startswith("COL_") else "GBWall_" + o.name
        print("GASKET", gk)
    else:
        gasket(cs, ROW)
    dm = drive(cs)
    for fn, deg in FACES[1:]:
        for o in dm: rot_obj_copy(o, deg, fn, cs)
    volumes(cvs, ROW - 0.5 - FACE)
    for fn, deg in FACES[1:]:
        for o in list(cvs.objects):
            n = rot_obj_copy(o, deg, fn, cv); SHAPES[n.name] = rot_shape(SHAPES[o.name], deg)
    for o in cs.objects:
        if o.type == "MESH" and o.name.startswith("COL_"): o.hide_render = True; o.display_type = "WIRE"
    json.dump({"row": ROW, "face": FACE, "shapes": SHAPES}, open(os.path.join(SRC, "LD_EngineGB_shapes_row%d_%s.json" % (ROW, VER)), "w"), indent=0)

    # ---- renders ----
    sc.render.engine = "BLENDER_WORKBENCH"
    w = bpy.data.worlds.new("W"); sc.world = w; w.color = (0.55, 0.62, 0.70)
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = False; sh.show_cavity = True
    gnd = mesh_from("Ground", *box_geo((-ROW - 15, ROW + 15, -ROW - 15, ROW + 15, -0.06, -0.01)), cs, smat("M_GB_ground", "#5E5A55"))
    s = FACE + 3                                                          # south-face centre of interest (import space +Y)
    d = 200.0; shot(cam("C_iso_all", (-d, d, d * 1.41 * math.tan(math.radians(35))), (0, 0, 0), ortho=ROW * 2.4), "iso_all")
    vols("work"); shot(cam("C_iso_S", (-40, s + 40, 40), (0, s - 2, 1.0), ortho=34), "iso_S")
    vols("view"); shot(bpy.data.objects["C_iso_S"], "iso_S_views"); vols("work")
    shot(cam("C_plan_S", (0, s + 2, 80), (0, s + 2, 0), ortho=34), "plan_S", 1600, 1000)
    shot(cam("C_eye_mouthW", (16.5, s + 6.5, 1.8), (12.5, FACE + 1.0, 0.0), lens=24), "eye_mouth_inL")   # west basin (a = -10.5 -> x +10.5)
    shot(cam("C_eye_mouthE", (-16.5, s + 6.5, 1.8), (-12.5, FACE + 1.0, 0.0), lens=24), "eye_mouth_inR")
    shot(cam("C_eye_plates", (0.0, s + 6.0, 1.7), (0.0, FACE - 1.0, 0.6), lens=24), "eye_plates")
    shot(cam("C_eye_pulpit", (-0.3, FACE - 0.1, PULPIT_H + 1.6), (0.0, FACE + LB_O + 0.025, PULPIT_H + 0.8), lens=24), "eye_pulpit")   # v06b F eye: in front of the box, onto the dial
    ol = [o for o in bpy.data.objects if o.get("solid") == "outline"]          # the drive, outline hidden
    for o in ol: o.hide_render = True
    shot(cam("C_drive_S", (-9.0, FACE + 4.0, 9.0), (0.0, FACE - 5.5, 3.5), lens=30), "drive_S")
    for o in ol: o.hide_render = o.name.startswith("COL_")
    gnd.hide_render = True; vols("all")

    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "LD_EngineGB_s0_row%d_%s.blend" % (ROW, VER)))
    # ---- export: the south-face volumes only (trigger-only), same settings as Art and the trays ----
    bpy.ops.object.select_all(action="DESELECT")
    root = bpy.data.objects.new("GB_Volumes_S", None); cvs.objects.link(root)
    for o in cvs.objects:
        if o is not root: o.parent = root
        o.hide_set(False); o.select_set(True)
    path = os.path.join(VOL_DIR, "LD_EngineGB_Volumes_s0_%s.fbx" % VER)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, add_leaf_bones=False, bake_anim=False)
    print("EXPORTED", path, len(cvs.objects), "objects")


main()
