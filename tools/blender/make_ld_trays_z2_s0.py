# Stage-0 grey box (mechanic model): the Z2 twin-basin trays on ONE engine face (south), for the Coder to import.
# Level Designer, 2026-12-02. Lead rule 17: layout geometry comes from the Level Designer / Art, not from code.
# Numbers: reports/engine-brief/Systems - Engine trays.md (LOCKED Z2 section) + GrandEngine/Assets/_Game/Resources/Data/trays.csv.
# Sheet: reports/Level Designer - Z2 trays grey box s0.md
#
# Frame: metres, pivot = engine centre (0,0,0). Blender: x = along the south face (east +), -y = south (out), z = up.
# The south face line is y = -23.5 (EngineCore.Half at 1.5x). Tiles are centred on whole metres (Grid.ToWorld), so
# tray tile a spans x = a-0.5 .. a+0.5. "o" below = metres out from the face line (o > 0 outside the engine).
# Exported: collection "Export" only (render meshes + COL_ collider meshes + the Lever_pivot empty). The ghost engine
# face, the Driver and the belt stubs are context for the render, not exported.
#
# Run: blender -b --factory-startup --python tools/blender/make_ld_trays_z2_s0.py
import bpy, bmesh, math, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
VER = "v01"
FBX_DIR = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout")
SRC = os.path.join(ROOT, "ArtSource", "Environment", "Trays")
RD = os.path.join(SRC, "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
for d in (FBX_DIR, SRC, RD): os.makedirs(d, exist_ok=True)

FACE = 23.5          # face line, m from the centre
PULPIT_H = 3.9       # pulpit_h (Systems knob)
TRAY_TOP = 1.0       # basins and plates: top at 1 m, 0.4 m proud of the face, 1.6 m into it (as LayoutMarks today)
TRAY_IN, TRAY_OUT = -1.6, 0.4
RISER, TREAD, N_RISE = 0.195, 0.28, 20     # 20 x 0.195 = 3.9 m; tread 0.28 m (34.9 deg): walkable (CharacterController step 0.3)
FLIGHT_O = (0.45, 1.65)                    # the flight runs along the face, 1.2 m wide, just in front of the trays (o 0.4)
FOOT_X = 8.5                               # the flight starts at the outer edge of the stair-foot tiles (+-7..8)

PAL = {"stone": "#8E877D", "stone2": "#A49C90", "iron": "#4A4C52", "brass": "#C9A227", "brass2": "#9C7A1E",
       "fuel": "#2B2B2E", "ore": "#9A5530", "hazard": "#E8C020", "bay": "#7FA7C9", "deck": "#6E6A64",
       "ghost": "#B8B0A4", "ground": "#5E5A55", "belt": "#3A3A3E", "driver": "#E8C860", "col": "#FF00FF"}


def hexcol(h, a=1.0):
    h = h.lstrip("#"); return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)) + (a,)


MATS = {}
def mat(key):
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new("M_LD_" + key); m.diffuse_color = hexcol(PAL[key])
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf: bsdf.inputs["Base Color"].default_value = hexcol(PAL[key]); bsdf.inputs["Roughness"].default_value = 0.8
    MATS[key] = m; return m


def coll(name, parent=None):
    c = bpy.data.collections.new(name); (parent or bpy.context.scene.collection).children.link(c); return c


def box(x0, x1, y0, y1, z0, z1):
    return (min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), min(z0, z1), max(z0, z1))


def S(a0, a1, o0, o1, z0, z1):
    """a box in south-face coords: along a0..a1, out o0..o1 from the face line, z0..z1"""
    return box(a0, a1, -FACE - o0, -FACE - o1, z0, z1)


def mesh_obj(name, boxes, key, c):
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for x0, x1, y0, y1, z0, z1 in boxes:
        vs = [bm.verts.new(v) for v in [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0),
                                         (x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)]]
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
    # ---------- intake basins (split: inner column fuel, outer column ore) ----------
    for side, tid in ((-1, "inL"), (1, "inR")):
        inner, outer = side * 10, side * 11
        lo, hi = min(inner, outer) - 0.5, max(inner, outer) + 0.5          # x span of the 2x2 tray
        W, FL = 0.15, TRAY_TOP - 0.45                                      # wall thickness, sunk floor at 0.55 m
        walls = [S(lo, hi, TRAY_IN, TRAY_OUT, 0, FL),                          # body up to the sunk floor
                 S(lo, hi, TRAY_OUT - W, TRAY_OUT, FL, TRAY_TOP),             # front wall
                 S(lo, hi, TRAY_IN, TRAY_IN + W, FL, TRAY_TOP),               # back wall (the carved mouth is behind it)
                 S(lo, lo + W, TRAY_IN, TRAY_OUT, FL, TRAY_TOP),              # side walls
                 S(hi - W, hi, TRAY_IN, TRAY_OUT, FL, TRAY_TOP)]
        part("Basin_" + tid, walls, "stone", exp, col_boxes=[S(lo, hi, TRAY_IN, TRAY_OUT, 0, TRAY_TOP)])
        mid = (inner + outer) / 2
        part("BasinDivider_" + tid, [S(mid - 0.05, mid + 0.05, TRAY_IN, TRAY_OUT, FL, TRAY_TOP + 0.05)], "iron", exp, colliders=False)
        part("BasinRim_" + tid, [S(lo - 0.05, hi + 0.05, TRAY_OUT - 0.2, TRAY_OUT + 0.05, TRAY_TOP, TRAY_TOP + 0.1)], "iron", exp, colliders=False)
        # the two halves' floors, coloured by what they take (fuel inner, ore outer): the slots the Coder fills with items
        part("BasinFuel_" + tid, [S(inner - 0.5 + (W if side > 0 else 0.05), inner + 0.5 - (0.05 if side > 0 else W), TRAY_IN + W, TRAY_OUT - W, FL, FL + 0.02)], "fuel", exp, colliders=False)
        part("BasinOre_" + tid, [S(outer - 0.5 + (0.05 if side > 0 else W), outer + 0.5 - (W if side > 0 else 0.05), TRAY_IN + W, TRAY_OUT - W, FL, FL + 0.02)], "ore", exp, colliders=False)

    # ---------- offering plates (out): raised brass plate on a short plinth ----------
    for tid, a0, a1 in (("outL", -4, -3), ("out", -1, 1), ("outR", 3, 4)):
        lo, hi = a0 - 0.5 + 0.025, a1 + 0.5 - 0.025
        part("Plinth_" + tid, [S(lo, hi, TRAY_IN, TRAY_OUT - 0.1, 0, TRAY_TOP - 0.15)], "stone2", exp,
             col_boxes=[S(lo, hi, TRAY_IN, TRAY_OUT, 0, TRAY_TOP)])
        part("Plate_" + tid, [S(lo, hi, TRAY_IN, TRAY_OUT, TRAY_TOP - 0.15, TRAY_TOP)], "brass", exp, colliders=False)

    # ---------- the brass gutter along the face (part of the face; bars roll out to the side plates) ----------
    part("Gutter", [S(-4.5, 4.5, -0.05, 0.25, 1.55, 1.7)], "brass2", exp, colliders=False)

    # ---------- the Pulpit deck + lever pivot ----------
    part("Pulpit", [S(-2.0, 2.0, -0.6, FLIGHT_O[1], PULPIT_H - 0.3, PULPIT_H)], "deck", exp)
    part("PulpitRail", [S(-2.0, 2.0, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H + 0.92, PULPIT_H + 1.0)] +
         [S(x - 0.03, x + 0.03, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 0.92) for x in (-2.0 + 0.03, -0.7, 0.7, 2.0 - 0.03)],
         "iron", exp, col_boxes=[S(-2.0, 2.0, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 1.0)])
    lev = bpy.data.objects.new("Lever_pivot", None); lev.empty_display_type = "ARROWS"; lev.empty_display_size = 0.5
    lev.location = (0.0, -FACE - 0.9, PULPIT_H); exp.objects.link(lev)

    # ---------- two walkable stairs: feet at +-7..8, climbing inward along the face to the Pulpit ----------
    for side, nm in ((-1, "L"), (1, "R")):
        treads, cols, strg = [], [], []
        for i in range(N_RISE - 1):                                   # 19 treads; the 20th riser lands on the landing
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1)
            z = RISER * (i + 1)
            treads.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[1], z - 0.08, z))
            cols.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[1], max(0.0, z - RISER), z))   # one step block per tread
        x_top = FOOT_X - TREAD * (N_RISE - 1)                          # 3.18 m: the flight's top end
        # a sloped stringer under the treads, as stepped blocks 0.25 m deep under each tread (open below, so inserters fit)
        for i in range(N_RISE - 1):
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1)
            z = RISER * (i + 1)
            strg.append(S(side * xi, side * xo, FLIGHT_O[0], FLIGHT_O[0] + 0.12, max(0.0, z - 0.45), z - 0.08))
            strg.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.12, FLIGHT_O[1], max(0.0, z - 0.45), z - 0.08))
        part("Stair_" + nm, treads, "stone2", exp, col_boxes=cols)
        part("StairStringer_" + nm, strg, "iron", exp, colliders=False)
        part("Landing_" + nm, [S(side * 2.0, side * x_top, FLIGHT_O[0], FLIGHT_O[1], PULPIT_H - 0.3, PULPIT_H)], "deck", exp)
        # the outer rail of the flight's top half (where the drop is > 2 m) and of the landing
        rail, rcol = [], []
        for i in range(N_RISE // 2, N_RISE - 1):
            xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1); z = RISER * (i + 1)
            rail.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z + 0.92, z + 1.0))      # top bar, stepped
            if (i - N_RISE // 2) % 3 == 0:
                rail.append(S(side * (xo - 0.06), side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z, z + 0.92))   # post
            rcol.append(S(side * xi, side * xo, FLIGHT_O[1] - 0.06, FLIGHT_O[1], z, z + 1.0))
        rail.append(S(side * 2.0, side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H + 0.92, PULPIT_H + 1.0))
        rail.append(S(side * (x_top - 0.06), side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 0.92))
        rcol.append(S(side * 2.0, side * x_top, FLIGHT_O[1] - 0.06, FLIGHT_O[1], PULPIT_H, PULPIT_H + 1.0))
        part("StairRail_" + nm, rail, "iron", exp, col_boxes=rcol)
        # the stair-foot apron: no-build, 2 along x 3 out on tiles +-7..8 (a flat ground marking)
        part("Apron_" + nm, [S(side * 6.5, side * 8.5, 0.0, 3.0, 0.0, 0.02)], "hazard", exp, colliders=False)

    # ---------- the low centre bay: tiles -5..+5, 4 out (only low things); a thin ground outline ----------
    t = 0.08
    part("LowBay", [S(-5.5, 5.5, 3.92, 4.0, 0, 0.015), S(-5.5, -5.42, TRAY_OUT, 4.0, 0, 0.015), S(5.42, 5.5, TRAY_OUT, 4.0, 0, 0.015)],
         "bay", exp, colliders=False)


def context(ctx):
    # ghost of the engine's bottom step (2.2 m high, 5 m deep) around the trays, cut where the trays and plates sit
    gb = [S(-23.5, -11.5, -5.0, 0.0, 0, 2.2), S(11.5, 23.5, -5.0, 0.0, 0, 2.2),
          S(-11.5, 11.5, -5.0, TRAY_IN, 0, 2.2), S(-11.5, 11.5, TRAY_IN, 0.0, TRAY_TOP + 0.9, 2.2)]
    for a0, a1 in ((-9.5, -4.5), (-2.5, -1.5), (1.5, 2.5), (4.5, 9.5)):
        gb.append(S(a0, a1, TRAY_IN, 0.0, 0, TRAY_TOP + 0.9))
    mesh_obj("GhostEngineStep", gb, "ghost", ctx)
    mesh_obj("GhostEngineStep2", [S(-18.5, 18.5, -12.0, -5.0, 2.2, 4.4)], "ghost", ctx)
    mesh_obj("Ground", [box(-30, 30, -FACE - 14, -FACE + 3, -0.05, 0)], "ground", ctx)
    for a in (-11, -10, 10, 11):                                      # belt lanes out to the port (Art v04: +-10 fuel, +-11 ore)
        mesh_obj("Belt", [S(a - 0.45, a + 0.45, TRAY_OUT, 13.0, 0, 0.3)], "belt", ctx)
    x, y = 7.5, -FACE - 2.2                                           # the Driver (1.8 m) at the right stair foot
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

    # ---- renders (Workbench) ----
    sc.render.engine = "BLENDER_WORKBENCH"
    w = bpy.data.worlds.new("W"); sc.world = w; w.color = (0.55, 0.62, 0.70)
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = True; sh.show_cavity = True
    tgt = (0.0, -FACE - 1.5, 1.5)
    c1 = cam("C_iso", (0, 0, 0), (0, 0, 0), ortho=30)                     # factory camera: ortho, pitch 35, yaw 45
    yaw, pitch, dist = math.radians(45 + 180), math.radians(35), 80
    c1.location = (tgt[0] + dist * math.cos(pitch) * math.sin(yaw), tgt[1] + dist * math.cos(pitch) * -math.cos(yaw) * -1, tgt[2] + dist * math.sin(pitch))
    c1.location = (tgt[0] + 45, tgt[1] - 45, tgt[2] + 44.5); aim(c1, tgt)
    shot(c1, os.path.join(RD, "LD_Trays_Z2_iso_%s.png" % VER))
    c2 = cam("C_front", (0, -FACE - 26, 6.0), (0, 0, 0), lens=40); aim(c2, (0, -FACE, 2.2))
    shot(c2, os.path.join(RD, "LD_Trays_Z2_front_%s.png" % VER))
    c3 = cam("C_stair", (13.0, -FACE - 6.5, 1.7), (0, 0, 0), lens=24); aim(c3, (4.0, -FACE - 0.5, 2.6))
    shot(c3, os.path.join(RD, "LD_Trays_Z2_eye_%s.png" % VER))
    c4 = cam("C_plan", (0, -FACE - 3.0, 60), (0, 0, 0), ortho=27); aim(c4, (0, -FACE - 3.0, 0))
    shot(c4, os.path.join(RD, "LD_Trays_Z2_plan_%s.png" % VER), 1600, 700)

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
