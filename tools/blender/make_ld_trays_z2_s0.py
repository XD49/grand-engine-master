# Stage-0 grey box (mechanic model): the Z2 twin-basin trays on ONE engine face (south), for the Coder to import.
# Level Designer, 2026-12-02. Lead rule 17: layout geometry comes from the Level Designer / Art, not from code.
# Numbers: reports/engine-brief/Systems - Engine trays.md (LOCKED Z2 section) + GrandEngine/Assets/_Game/Resources/Data/trays.csv.
# v02: Systems' mechanic review (reports/engine-brief/Systems - Z2 trays grey box review.md): inserters and ground belts
#      must reach, so the basins sink (rim +0.10, floor -0.45) and the plates drop to 0.50, all inside a 2 m open recess.
# v04: director picked trays-out A (reports/engine-brief/Systems - Intake trays out of the outline.md): one 4x2 twin tray
#      per side, OUT of the outline: fuel tiles +-11..12, ore +-13..14, rows 0-1 (o 0..2); sunk pit, lit lip on the 3 open sides.
#      Fed from the front (row 2) and the sides (columns +-10 and +-15). The plates stay in the centre bay (outline recess x +-5).
# Sheet: reports/Level Designer - Z2 trays grey box s0.md
#
# Frame: metres, pivot = engine centre (0,0,0). Blender: x = along the south face (east +), -y = south (out), z = up.
# The south face line is y = -23.5 (EngineCore.Half at 1.5x). Tiles are centred on whole metres (Grid.ToWorld), so
# tray tile a spans x = a-0.5 .. a+0.5. "o" below = metres out from the face line (o > 0 outside the engine).
# Exported: collection "Export" only (render meshes + COL_ collider meshes + the Lever_pivot empty). The ghost engine
# face, the Driver, belts, the inserter and the items are context for the renders, not exported.
#
# Run: blender -b --factory-startup --python tools/blender/make_ld_trays_z2_s0.py
import bpy, bmesh, math, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
VER = "v04"
FBX_DIR = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout")
SRC = os.path.join(ROOT, "ArtSource", "Environment", "Trays")
RD = os.path.join(SRC, "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
for d in (FBX_DIR, SRC, RD): os.makedirs(d, exist_ok=True)

FACE = 23.5          # face line, m from the centre
PULPIT_H = 3.9       # pulpit_h (Systems knob)
RIM, FLOOR, PLATE_TOP = 0.10, -0.45, 0.50  # basin rim / basin floor / plate pick height (Systems v02)
TRAY_IN, TRAY_OUT = -2.0, 0.0              # the plates sit inside the 2 m centre bay (x +-5)
PIT_O = (0.0, 2.0)                         # v04: the intake twin trays stick out 2 m (rows 0-1)
RISER, TREAD, N_RISE = 0.195, 0.25, 20     # 20 x 0.195 = 3.9 m; tread 0.25 m (38 deg) so rows 0-1 keep 2.2 m clear at x +-5.5
FLIGHT_O = (0.45, 1.65)                    # the flight runs along the face, 1.2 m wide (unchanged place)
FOOT_X = 8.5                               # the flight starts at the outer edge of the stair-foot tiles (+-7..8)

PAL = {"stone": "#8E877D", "stone2": "#A49C90", "iron": "#4A4C52", "brass": "#C9A227", "brass2": "#9C7A1E",
       "fuel": "#2B2B2E", "ore": "#9A5530", "hazard": "#E8C020", "bay": "#7FA7C9", "deck": "#6E6A64",
       "ghost": "#B8B0A4", "ground": "#5E5A55", "belt": "#3A3A3E", "driver": "#E8C860", "col": "#FF00FF",
       "lip": "#FFD34A", "arch": "#151313", "valve": "#B88A2A", "bar": "#E09A3A", "coal": "#1A1A1C",
       "orelump": "#A0522D", "ins": "#6B6E78", "insarm": "#F2B226"}


def hexcol(h, a=1.0):
    h = h.lstrip("#"); return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)) + (a,)


MATS = {}
def mat(key):
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new("M_LD_" + key); m.diffuse_color = hexcol(PAL[key])
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = hexcol(PAL[key]); bsdf.inputs["Roughness"].default_value = 0.8
        if key == "lip":                       # the lit brass lip: what reads in the shaded recess
            bsdf.inputs["Emission Color"].default_value = hexcol(PAL[key]); bsdf.inputs["Emission Strength"].default_value = 1.5
    MATS[key] = m; return m


def coll(name, parent=None):
    c = bpy.data.collections.new(name); (parent or bpy.context.scene.collection).children.link(c); return c


def box(x0, x1, y0, y1, z0, z1):
    return (min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), min(z0, z1), max(z0, z1))


def S(a0, a1, o0, o1, z0, z1):
    """a box in south-face coords: along a0..a1, out o0..o1 from the face line, z0..z1"""
    return box(a0, a1, -FACE - o0, -FACE - o1, z0, z1)


def mesh_obj(name, boxes, key, c):
    """boxes: (x0,x1,y0,y1,z0,z1) or with an 8th/7th item: tops (z at x0y0,x1y0,x1y1,x0y1) and bottoms, for slopes"""
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for bx in boxes:
        x0, x1, y0, y1, z0, z1 = bx[:6]
        zt = bx[6] if len(bx) > 6 else (z1, z1, z1, z1)
        zb = bx[7] if len(bx) > 7 else (z0, z0, z0, z0)
        vs = [bm.verts.new(v) for v in [(x0, y0, zb[0]), (x1, y0, zb[1]), (x1, y1, zb[2]), (x0, y1, zb[3]),
                                         (x0, y0, zt[0]), (x1, y0, zt[1]), (x1, y1, zt[2]), (x0, y1, zt[3])]]
        for f in [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]:
            bm.faces.new([vs[i] for i in f])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); c.objects.link(o)
    o.data.materials.append(mat(key))
    return o


def part(name, boxes, key, c, colliders=True, col_boxes=None):
    o = mesh_obj(name, boxes, key, c)
    if colliders:
        k = mesh_obj("COL_" + name, col_boxes or boxes, "col", c)
        k.hide_render = True; k.display_type = "WIRE"
    return o


def build(exp):
    W = 0.15                                                               # stone wall thickness
    # ---------- intake twin trays (A, locked): sunk pits OUT of the outline, rows 0-1 (o 0..2); inner fuel 2x2, outer ore 2x2 ----------
    for side, tid in ((-1, "inL"), (1, "inR")):
        lo, hi = sorted((side * 10.5, side * 14.5))                          # x span of the 4x2 twin
        fl, fh = sorted((side * 10.5, side * 12.5)); ol, oh = sorted((side * 12.5, side * 14.5))
        o0, o1 = PIT_O
        walls = [S(lo, hi, o0, o1, FLOOR - 0.1, FLOOR),                       # floor slab
                 S(lo, hi, o1 - W, o1, FLOOR, RIM),                           # front wall (row 2 feeds over it)
                 S(lo, hi, o0, o0 + W, FLOOR, RIM),                           # back wall, against the engine face
                 S(lo, lo + W, o0, o1, FLOOR, RIM),                           # side walls (columns +-10 / +-15 feed over them)
                 S(hi - W, hi, o0, o1, FLOOR, RIM)]
        part("Basin_" + tid, walls, "stone", exp)                            # collider = the pit itself (floor + rim walls)
        mid = side * 12.5
        part("BasinDivider_" + tid, [S(mid - 0.05, mid + 0.05, o0 + W, o1 - W, FLOOR, RIM + 0.05)], "iron", exp, colliders=False)
        part("BasinLip_" + tid, [S(lo, hi, o1 - 0.1, o1, RIM, RIM + 0.02),     # lit lip on the 3 open sides
                                 S(lo, lo + 0.1, o0, o1, RIM, RIM + 0.02), S(hi - 0.1, hi, o0, o1, RIM, RIM + 0.02)], "lip", exp, colliders=False)
        part("BasinFuel_" + tid, [S(fl + 0.08, fh - 0.08, o0 + W, o1 - W, FLOOR, FLOOR + 0.02)], "fuel", exp, colliders=False)
        part("BasinOre_" + tid, [S(ol + 0.08, oh - 0.08, o0 + W, o1 - W, FLOOR, FLOOR + 0.02)], "ore", exp, colliders=False)
        # (the hopper hood and the mouth arch on the face behind each tray are Art's / the GM's look: not in this file)

    # ---------- offering plates: brass dishes (8 cm lip) on a low plinth, pick height 0.50, inside the recess ----------
    for tid, a0, a1 in (("outL", -4, -3), ("out", -1, 1), ("outR", 3, 4)):
        lo, hi = a0 - 0.5 + 0.025, a1 + 0.5 - 0.025
        part("Plinth_" + tid, [S(lo, hi, TRAY_IN, TRAY_OUT, 0, PLATE_TOP - 0.1)], "stone2", exp,
             col_boxes=[S(lo, hi, TRAY_IN, TRAY_OUT, 0, PLATE_TOP)])
        L = 0.06
        part("Plate_" + tid, [S(lo, hi, TRAY_IN, TRAY_OUT, PLATE_TOP - 0.1, PLATE_TOP - 0.08),        # dish floor at 0.42
                              S(lo, hi, TRAY_IN, TRAY_IN + L, PLATE_TOP - 0.08, PLATE_TOP),           # back lip
                              S(lo, lo + L, TRAY_IN, TRAY_OUT, PLATE_TOP - 0.08, PLATE_TOP),          # side lips
                              S(hi - L, hi, TRAY_IN, TRAY_OUT, PLATE_TOP - 0.08, PLATE_TOP)], "brass", exp, colliders=False)
        part("PlateLip_" + tid, [S(lo, hi, TRAY_OUT - 0.1, TRAY_OUT, PLATE_TOP - 0.08, PLATE_TOP)], "lip", exp, colliders=False)

    # ---------- brass gutter on the recess back wall: 1.2 m at the centre falling to 0.6 m at the side plates' backs ----------
    for sx, nm in ((-1, "L"), (1, "R")):
        x0, x1 = (0.0, 4.5) if sx > 0 else (-4.5, 0.0)
        z_x0, z_x1 = (1.2, 0.6) if sx > 0 else (0.6, 1.2)
        b = S(x0, x1, TRAY_IN, TRAY_IN + 0.3, 0, 0)
        top = (z_x0, z_x1, z_x1, z_x0); bot = tuple(z - 0.15 for z in top)
        part("Gutter_" + nm, [b[:6] + (top, bot)], "brass2", exp, colliders=False)

    # ---------- the Pulpit deck + lever pivot (unchanged) ----------
    part("Pulpit", [S(-2.0, 2.0, -0.6, FLIGHT_O[1], PULPIT_H - 0.3, PULPIT_H)], "deck", exp)
    part("PulpitRail", [S(-2.0, 2.0, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H + 0.92, PULPIT_H + 1.0)] +
         [S(x - 0.03, x + 0.03, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 0.92) for x in (-2.0 + 0.03, -0.7, 0.7, 2.0 - 0.03)],
         "iron", exp, col_boxes=[S(-2.0, 2.0, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 1.0)])
    lev = bpy.data.objects.new("Lever_pivot", None); lev.empty_display_type = "ARROWS"; lev.empty_display_size = 0.5
    lev.location = (0.0, -FACE - 0.9, PULPIT_H); exp.objects.link(lev)

    # ---------- two walkable stairs (same place): feet at +-8.5, climbing inward along the face to the Pulpit ----------
    for side, nm in ((-1, "L"), (1, "R")):
        treads, cols, strg = [], [], []
        for i in range(N_RISE - 1):                                   # 19 treads; the 20th riser lands on the landing
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1)
            z = RISER * (i + 1)
            treads.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[1], z - 0.08, z))
            cols.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[1], max(0.0, z - RISER), z))   # one step block per tread
            # thin side boards, 0.12 m under the tread top (keeps the clear height under the flight)
            strg.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[0] + 0.08, max(0.0, z - 0.12), z - 0.08))
            strg.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.08, FLIGHT_O[1], max(0.0, z - 0.12), z - 0.08))
        x_top = FOOT_X - TREAD * (N_RISE - 1)                          # 3.75 m: the flight's top end
        part("Stair_" + nm, treads, "stone2", exp, col_boxes=cols)
        part("StairStringer_" + nm, strg, "iron", exp, colliders=False)
        part("Landing_" + nm, [S(side * 2.0, side * x_top, FLIGHT_O[0], FLIGHT_O[1], PULPIT_H - 0.3, PULPIT_H)], "deck", exp)
        rail, rcol = [], []
        for i in range(N_RISE // 2, N_RISE - 1):
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1); z = RISER * (i + 1)
            rail.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z + 0.92, z + 1.0))
            if (i - N_RISE // 2) % 3 == 0:
                rail.append(S(side * (xo - 0.06), side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z, z + 0.92))
            rcol.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z, z + 1.0))
        rail.append(S(side * 2.0, side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H + 0.92, PULPIT_H + 1.0))
        rail.append(S(side * (x_top - 0.06), side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 0.92))
        rcol.append(S(side * 2.0, side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 1.0))
        part("StairRail_" + nm, rail, "iron", exp, col_boxes=rcol)
        # no-build stair-foot apron: tiles +-6..8, rows 0-2 (stair_apron_along 3, Systems yes); flat ground marking
        part("Apron_" + nm, [S(side * 5.5, side * 8.5, 0.0, 3.0, 0.0, 0.02)], "hazard", exp, colliders=False)

    # ---------- the low centre bay: tiles -5..+5, 4 out (only low things); a thin ground outline ----------
    part("LowBay", [S(-5.5, 5.5, 3.92, 4.0, 0, 0.015), S(-5.5, -5.42, 0.0, 4.0, 0, 0.015), S(5.42, 5.5, 0.0, 4.0, 0, 0.015)],
         "bay", exp, colliders=False)


def context(ctx):
    # ghost of the engine's bottom step (2.2 m), with the 2.0 m deep open-topped notch at x +-11.5 (no lintel)
    mesh_obj("GhostEngineStep", [S(-23.5, -5.0, -5.0, 0.0, 0, 2.2), S(5.0, 23.5, -5.0, 0.0, 0, 2.2),
                                 S(-5.0, 5.0, -5.0, TRAY_IN, 0, 2.2)], "ghost", ctx)          # v04: only the centre bay is recessed
    mesh_obj("GhostEngineStep2", [S(-18.5, 18.5, -12.0, -5.0, 2.2, 4.4)], "ghost", ctx)
    # ground (with the recess floor), leaving the two basin pits open
    mesh_obj("Ground", [S(-30, 30, 2.0, 14.0, -0.05, 0), S(-30, -14.5, 0.0, 2.0, -0.05, 0), S(-10.5, 10.5, 0.0, 2.0, -0.05, 0),
                        S(14.5, 30, 0.0, 2.0, -0.05, 0), S(-5.0, 5.0, TRAY_IN, 0.0, -0.05, 0)], "ground", ctx)   # the pits stay open
    # ground belts (0.2 m) into the west basin: fuel lane -10, ore lane -11, ending on the mouth tile (row 0, o 0..1)
    # front feeds (row 2 out): a fuel belt on column -11 and an ore belt on column -13 tip over the front lip
    mesh_obj("BeltFuel", [S(-11.45, -10.55, 2.0, 13.0, 0, 0.12)], "belt", ctx)
    mesh_obj("BeltOre", [S(-13.45, -12.55, 2.0, 13.0, 0, 0.12)], "belt", ctx)
    for a in (11, 13):
        mesh_obj("BeltEast", [S(a - 0.45, a + 0.45, 2.0, 13.0, 0, 0.12)], "belt", ctx)
    # a side feed: an inserter on column -15 (row 1) picks ore from -16 and drops into the ore half
    x = -15.0
    mesh_obj("InserterSide", [S(x - 0.35, x + 0.35, 1.15, 1.85, 0, 0.3), S(x - 0.08, x + 0.08, 1.42, 1.58, 0.3, 0.8)], "ins", ctx)
    for k in range(5):
        mesh_obj("CoalBelt", [S(-11.15, -10.85, 2.6 + 2.0 * k, 2.9 + 2.0 * k, 0.12, 0.32)], "coal", ctx)
        mesh_obj("OreBelt", [S(-13.15, -12.85, 3.4 + 2.0 * k, 3.7 + 2.0 * k, 0.12, 0.34)], "orelump", ctx)
    for (x, o) in ((-11.2, 0.6), (-11.8, 1.1), (-11.1, 1.6)):
        mesh_obj("CoalIn", [S(x - 0.15, x + 0.15, o - 0.15, o + 0.15, FLOOR, FLOOR + 0.25)], "coal", ctx)
    for (x, o) in ((-13.1, 0.6), (-13.8, 1.4)):
        mesh_obj("OreIn", [S(x - 0.15, x + 0.15, o - 0.15, o + 0.15, FLOOR, FLOOR + 0.3)], "orelump", ctx)
    # an inserter on the mouth tile in front of the east side plate (x 3, row 0): base to 0.3, arm 0.7 back to the plate
    x = 3.0
    mesh_obj("Inserter", [S(x - 0.35, x + 0.35, 0.15, 0.85, 0, 0.3), S(x - 0.08, x + 0.08, 0.42, 0.58, 0.3, 0.8)], "ins", ctx)
    arm = S(x - 0.05, x + 0.05, -0.5, 0.5, 0, 0)
    mesh_obj("InserterArm", [arm[:6] + ((0.62, 0.62, 0.8, 0.8), (0.54, 0.54, 0.72, 0.72)),
                             S(x - 0.13, x + 0.13, -0.62, -0.38, 0.5, 0.64)], "insarm", ctx)
    mesh_obj("BeltOut", [S(3.0 - 0.45, 3.0 + 0.45, 1.0, 13.0, 0, 0.2)], "belt", ctx)     # takes bars away down row 1+
    for k in range(3):
        mesh_obj("BarOut", [S(2.8, 3.2, 1.4 + 1.6 * k, 1.9 + 1.6 * k, 0.2, 0.32)], "bar", ctx)
    for tid, a0, a1 in (("outL", -4, -3), ("out", -1, 1), ("outR", 3, 4)):  # bars piled in the dishes
        n = 5 if tid == "out" else 3
        for j in range(n):
            xx = a0 - 0.3 + 0.45 * j
            mesh_obj("Bar", [S(xx, xx + 0.4, -1.6 + 0.3 * (j % 2), -1.1 + 0.3 * (j % 2), PLATE_TOP - 0.08, PLATE_TOP + 0.04 + 0.06 * (j % 2))], "bar", ctx)
    x, y = 7.0, -FACE - 2.4                                           # the Driver (1.8 m) at the east stair foot
    mesh_obj("Driver", [box(x - 0.25, x + 0.25, y - 0.15, y + 0.15, 0, 1.45), box(x - 0.14, x + 0.14, y - 0.14, y + 0.14, 1.45, 1.8)], "driver", ctx)
    x, y, z = 0.0, -FACE - 0.9, PULPIT_H
    mesh_obj("DriverPulpit", [box(x - 0.25, x + 0.25, y - 0.15, y + 0.15, z, z + 1.45), box(x - 0.14, x + 0.14, y - 0.14, y + 0.14, z + 1.45, z + 1.8)], "driver", ctx)


def cam(name, loc, rot_deg, ortho=None, lens=35):
    c = bpy.data.cameras.new(name)
    if ortho: c.type = "ORTHO"; c.ortho_scale = ortho
    else: c.lens = lens
    c.clip_end = 2000
    o = bpy.data.objects.new(name, c); bpy.context.scene.collection.objects.link(o)
    o.location = loc; o.rotation_euler = [math.radians(r) for r in rot_deg]
    return o


def aim(o, target):
    from mathutils import Vector
    d = Vector(target) - o.location; o.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()


def shot(c, path, w=1600, h=900):
    sc = bpy.context.scene; sc.camera = c
    sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = path; bpy.ops.render.render(write_still=True); print("WROTE", path)


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene; sc.unit_settings.system = "METRIC"; sc.unit_settings.scale_length = 1.0
    exp = coll("Export"); ctx = coll("Context")
    build(exp); context(ctx)
    root = bpy.data.objects.new("Trays_S", None); exp.objects.link(root)            # one root, like Art's "Gasket"
    for o in list(exp.objects):
        if o is not root: o.parent = root

    # ---- renders (Workbench) ----
    sc.render.engine = "BLENDER_WORKBENCH"
    w = bpy.data.worlds.new("W"); sc.world = w; w.color = (0.55, 0.62, 0.70)
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = True; sh.show_cavity = True
    tgt = (0.0, -FACE - 1.5, 1.0)
    c1 = cam("C_iso", (0, 0, 0), (0, 0, 0), ortho=30)                     # factory camera: ortho, pitch 35, yaw 45
    c1.location = (tgt[0] + 45, tgt[1] - 45, tgt[2] + 44.5); aim(c1, tgt)
    shot(c1, os.path.join(RD, "LD_Trays_Z2_iso_%s.png" % VER))
    c2 = cam("C_front", (0, -FACE - 26, 6.0), (0, 0, 0), lens=40); aim(c2, (0, -FACE, 2.0))
    shot(c2, os.path.join(RD, "LD_Trays_Z2_front_%s.png" % VER))
    c3 = cam("C_stair", (9.0, -FACE - 7.0, 1.7), (0, 0, 0), lens=24); aim(c3, (2.5, -FACE - 0.2, 0.9))
    shot(c3, os.path.join(RD, "LD_Trays_Z2_eye_%s.png" % VER))
    c5 = cam("C_basin", (0, 0, 0), (0, 0, 0), ortho=8)                    # close iso on the west basin + belts
    bt = (-12.5, -FACE - 1.0, 0.0); c5.location = (bt[0] + 20, bt[1] - 20, bt[2] + 19.8); aim(c5, bt)
    shot(c5, os.path.join(RD, "LD_Trays_Z2_basin_%s.png" % VER))
    c4 = cam("C_plan", (0, -FACE - 3.0, 60), (0, 0, 0), ortho=34); aim(c4, (0, -FACE - 3.0, 0))
    shot(c4, os.path.join(RD, "LD_Trays_Z2_plan_%s.png" % VER), 1600, 700)

    # ---- world-aligned (Coder 2026-12-02): turn 180 deg about the centre so the south face lands at Unity -Z.
    # Same as Art's Gasket: the turn is applied into the mesh data, so every node exports with an identity rotation.
    for o in bpy.data.objects:
        if o.type == "MESH":
            for v in o.data.vertices: v.co.x, v.co.y = -v.co.x, -v.co.y
            o.data.update()
        elif o.type == "EMPTY":
            o.location.x, o.location.y = -o.location.x, -o.location.y
    # ---- save + export (Export collection only) ----
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "LD_Trays_Z2_s0_%s.blend" % VER))
    bpy.ops.object.select_all(action="DESELECT")
    for o in exp.objects: o.hide_set(False); o.select_set(True)
    path = os.path.join(FBX_DIR, "LD_Trays_Z2_s0.fbx")
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False)
    print("EXPORTED", path, len(exp.objects), "objects")


main()
