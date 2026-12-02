# Stage-0 grey box (mechanic model): the Z2 twin-basin trays on ONE engine face (south), for the Coder to import.
# Level Designer, 2026-12-02. Lead rule 17: layout geometry comes from the Level Designer / Art, not from code.
# Numbers: reports/engine-brief/Systems - Engine trays.md (LOCKED Z2 section) + GrandEngine/Assets/_Game/Resources/Data/trays.csv.
# v02: Systems' mechanic review (reports/engine-brief/Systems - Z2 trays grey box review.md): inserters and ground belts
#      must reach, so the basins sink (rim +0.10, floor -0.45) and the plates drop to 0.50, all inside a 2 m open recess.
# v04: director picked trays-out A (reports/engine-brief/Systems - Intake trays out of the outline.md): one 4x2 twin tray
#      per side, OUT of the outline: fuel tiles +-11..12, ore +-13..14, rows 0-1 (o 0..2); sunk pit, lit lip on the 3 open sides.
#      Fed from the front (row 2) and the sides (columns +-10 and +-15). The plates stay in the centre bay (outline recess x +-5).
# v05: director picked bar plates P2 (one 9x2 brass shelf out front, x -4.5..4.5, rows 0-1) and the stairs moved IN
#      (reports/engine-brief/Systems - P2 shelf and the stair moved in.md): flights o -1.55..-0.35 in a face slot, foot +-7.5,
#      top +-2.75, landing +-2..2.75. Deck: env DECK = "in" (team pick: x +-2, o -2.25..0, centre grate) or "balcony" (as v04).
# v06 (hopper draft, director playtest 2026-12-02: "the intake tray should act more like a hopper ... it takes the ore into the
#      underground system"): each 2x2 tray cell becomes a square funnel. Same footprint and feed points as v05c (fuel +-10.5..12.5,
#      ore +-12.5..14.5, o 0..2, rim +0.10 so belts tip over the front and inserters on +-10/+-15 and row 2 still drop in).
#      Sloped walls (45 deg, two-tone) fall from the rim to a 0.7 m square throat at -0.45, then a dark shaft to -2.4 that reads as a hole
#      into the ground. Empties HopperMouth_* (rim centre) and HopperThroat_* (throat centre) are for the Coder's drop-in particles.
#      Exported to ArtSource (team rule: the Coder moves layout FBX into Assets). v05c is untouched (make_ld_trays_z2_s0.py).
# v06b (director locked 2026-12-02, Systems "Bar shoot-out landing options" top section): bars drop onto the P2 shelf from
#      3 bar mouths in the face, one per zone (iron a -3, any 0, copper +3). Side mouths: 0.6 x 0.4 m opening, sill 1.1, brass
#      frame + a lip out to o +0.3 tipping down; the hole is a black plate just proud of the face (Art cuts the real hole in the
#      outline). Any = the Casting Wheel notch (Art's outline). Empties BarMouth_Iron/Any/Copper + BarSpout (fountain, VFX only).
#      The face gutter + its 3 spouts are REMOVED: they were the old bar route and sat in the bars' drop path under each mouth.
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
VER = "v06b"
FBX_DIR = os.path.join(ROOT, "ArtSource", "Environment", "Trays")    # v06: ArtSource first; the Coder moves it into Assets/_Game/Art/Layout
SRC = os.path.join(ROOT, "ArtSource", "Environment", "Trays")
RD = os.path.join(SRC, "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
for d in (FBX_DIR, SRC, RD): os.makedirs(d, exist_ok=True)

FACE = 23.5          # face line, m from the centre
PULPIT_H = 3.9       # pulpit_h (Systems knob)
RIM, FLOOR, PLATE_TOP = 0.10, -0.45, 0.50  # basin rim / basin floor / plate pick height (Systems v02)
TRAY_IN, TRAY_OUT = -2.0, 0.0              # the plates sit inside the 2 m centre bay (x +-5)
PIT_O = (0.0, 2.0)                         # v04: the intake twin trays stick out 2 m (rows 0-1)
HOP_RIM_IN = 0.90                          # v06: rim flat ring 0.10 wide (cell half 1.0 -> 0.90)
THROAT_H, THROAT_Z = 0.35, -0.45           # v06: 0.7 m square throat at -0.45 (old basin floor depth); slope run 0.55 over 0.55 = 45 deg
MID_F = 0.5                                # v06: the slope is two-tone, darker on its lower half (the read: down into the dark)
SHAFT_Z = -2.4                             # v06: the dark shaft ends here (black cap: reads as a hole into the ground)
SHELL = 0.12                               # v06: funnel wall thickness
BAR_MOUTHS = (("Iron", -3.0, 1.3), ("Any", 0.0, 1.5), ("Copper", 3.0, 1.3))   # v06b: (zone, a, empty height); empties at o -0.3
BAR_SIDE = (-3.0, 3.0)                     # v06b: the two cut openings (Any uses the Casting Wheel notch)
BAR_W, BAR_SILL, BAR_TOP, BAR_LIP_O = 0.6, 1.1, 1.5, 0.3
BAR_SPOUT = (0.0, -1.0, 7.0)               # v06b: the sparks-only fountain (a, o, height)
RISER, TREAD, N_RISE = 0.195, 0.25, 20     # 20 x 0.195 = 3.9 m; tread 0.25 m (38 deg) so rows 0-1 keep 2.2 m clear at x +-5.5
FLIGHT_O = (-1.55, -0.35)                  # v05: the flight runs IN a face slot (2 rows in), 1.2 m wide
FOOT_X = 7.5                               # v05: foot +-7.5 (ground landing +-7.5..8.5 in the slot), top +-2.75
SHELF_O = (0.0, 2.0)                       # v05: the P2 bar shelf, rows 0-1, x +-4.5
DECK = os.environ.get("DECK", "in")        # "in": deck x +-2, o -2.25..0 (team pick); "balcony": o -0.6..1.65 (v04)
DECK_O = (-2.0, 0.0) if DECK == "in" else (-0.6, 1.65)
LEVER_O = -0.75 if DECK == "in" else 0.9
# v05b: the lever box (Art PH_LeverBox_s0_v01: root = floor centre, front -Y, lever boss at local (0.74, 0.1, 0.16)).
# Placed at the BACK of the D-in deck, face out to the south: the factory camera sees its face, the F eye stands in front of it,
# and its view-shadow falls back into the face instead of over the Inspection Port's line to the Casting Wheel's gate.
LB_O = -1.45                               # root o (body back edge at o -1.9, just inside the back rail)
if DECK == "in": LEVER_O = LB_O - 0.1      # lever boss: (a +0.74, o -1.55)
LEVER_A = 0.74 if DECK == "in" else 0.0
LB_FBX = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "GrandEngine", "Assets", "_Game", "Art", "Props", "PH_LeverBox_s0_v01.fbx")
# v05c: Art's Inspection Port (cast bronze, visual only) fills the centre strip x +-1.2, o -2..0; pivot = strip centre top (o -1.0)
_R = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
IP_FBX = next((f for f in (os.path.join(_R, "GrandEngine", "Assets", "_Game", "Art", "Props", "PH_InspectionPort_s0_v01.fbx"),
                           os.path.join(_R, "ArtSource", "Props", "InspectionPort", "PH_InspectionPort_s0_v01.fbx")) if os.path.exists(f)), None)
IP_O = -1.0

PAL = {"stone": "#8E877D", "stone2": "#A49C90", "iron": "#4A4C52", "brass": "#C9A227", "brass2": "#9C7A1E",
       "fuel": "#2B2B2E", "ore": "#9A5530", "hazard": "#E8C020", "bay": "#7FA7C9", "deck": "#6E6A64",
       "ghost": "#B8B0A4", "ground": "#5E5A55", "belt": "#3A3A3E", "driver": "#E8C860", "col": "#FF00FF",
       "lip": "#FFD34A", "arch": "#151313", "valve": "#B88A2A", "bar": "#E09A3A", "coal": "#1A1A1C",
       "orelump": "#A0522D", "ins": "#6B6E78", "insarm": "#F2B226", "throat": "#0A0909", "soil": "#3E3630", "stonedk": "#5C564F"}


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


def funnel(name, cx, oc, c, keys=("stone", "stonedk", "throat"), shaft=True):
    """v06: one square hopper cell (south-face coords): rim ring at RIM, sloped walls to the throat, dark shaft (or a cap at the
    throat for the collider). Built as an inner surface, then thickened outward/down by SHELL."""
    import mathutils
    def ring(h, z):
        return [(cx - h, oc - h, z), (cx + h, oc - h, z), (cx + h, oc + h, z), (cx - h, oc + h, z)]
    hm, zm = HOP_RIM_IN + (THROAT_H - HOP_RIM_IN) * MID_F, RIM + (THROAT_Z - RIM) * MID_F
    lo_i = min(1, len(keys) - 1); sh_i = len(keys) - 1
    rings = [(ring(1.0, RIM), 0), (ring(HOP_RIM_IN, RIM), 0), (ring(hm, zm), 0), (ring(THROAT_H, THROAT_Z), lo_i)]
    if shaft: rings.append((ring(THROAT_H, SHAFT_Z), sh_i))
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    vr = [[bm.verts.new(S(a, a, o, o, z, z)[0::2]) for (a, o, z) in r] for r, _ in rings]
    axis = mathutils.Vector(S(cx, cx, oc, oc, 0, 0)[0::2])
    def orient(f, up=1.0):
        f.normal_update(); ctr = f.calc_center_median()
        want = mathutils.Vector((axis.x - ctr.x, axis.y - ctr.y, up))
        if f.normal.dot(want) < 0: f.normal_flip()
    for k in range(len(rings) - 1):
        A, B, mi = vr[k], vr[k + 1], rings[k + 1][1]
        for i in range(4):
            j = (i + 1) % 4
            f = bm.faces.new([A[i], A[j], B[j], B[i]]); f.material_index = mi
            orient(f, 0.0 if (shaft and k == len(rings) - 2) else 1.0)
    cap = bm.faces.new(vr[-1]); cap.material_index = sh_i if shaft else 0; orient(cap)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); c.objects.link(o)
    for k in keys: o.data.materials.append(mat(k))
    m = o.modifiers.new("shell", "SOLIDIFY"); m.thickness = SHELL; m.offset = -1.0
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.modifier_apply(modifier="shell")
    return o


def build(exp):
    W = 0.15                                                               # stone wall thickness
    # ---------- intake twin trays (A, locked) as HOPPERS (v06): per side a fuel funnel (inner) + an ore funnel (outer), rows 0-1 ----------
    for side, tid in ((-1, "inL"), (1, "inR")):
        lo, hi = sorted((side * 10.5, side * 14.5))                          # x span of the 4x2 twin (unchanged)
        o0, o1 = PIT_O; oc = (o0 + o1) / 2
        for kind, ac in (("fuel", side * 11.5), ("ore", side * 13.5)):
            funnel("Hopper_%s_%s" % (kind, tid), ac, oc, exp)                # rim + slopes (stone) + dark shaft (throat)
            k = funnel("COL_Hopper_%s_%s" % (kind, tid), ac, oc, exp, keys=("col",), shaft=False)   # collider: slopes + a floor at the throat
            k.hide_render = True; k.display_type = "WIRE"
            t, b = THROAT_H, 0.08
            part("HopperCollar_%s_%s" % (kind, tid),                         # iron band round the throat mouth (the "into the ground" read)
                 [S(ac - t - b, ac + t + b, oc - t - b, oc - t, THROAT_Z - 0.12, THROAT_Z + 0.02),
                  S(ac - t - b, ac + t + b, oc + t, oc + t + b, THROAT_Z - 0.12, THROAT_Z + 0.02),
                  S(ac - t - b, ac - t, oc - t, oc + t, THROAT_Z - 0.12, THROAT_Z + 0.02),
                  S(ac + t, ac + t + b, oc - t, oc + t, THROAT_Z - 0.12, THROAT_Z + 0.02)],
                 "iron", exp, colliders=False)
            part("HopperTag_%s_%s" % (kind, tid),                            # what goes in: a coloured band on the back rim (fuel dark, ore rust)
                 [S(ac - 0.6, ac + 0.6, o0, o0 + 0.1, RIM, RIM + 0.03)], kind, exp, colliders=False)
            for nm, z in (("HopperMouth", RIM), ("HopperThroat", THROAT_Z)):  # particle targets for the Coder
                e = bpy.data.objects.new("%s_%s_%s" % (nm, kind, tid), None); e.empty_display_type = "SPHERE"; e.empty_display_size = 0.15
                e.location = S(ac, ac, oc, oc, z, z)[0::2]; exp.objects.link(e)
        mid = side * 12.5
        part("HopperRidge_" + tid, [S(mid - 0.1, mid + 0.1, o0, o1, RIM, RIM + 0.05)], "iron", exp, colliders=False)   # shared rim: the fuel | ore split
        part("HopperLip_" + tid, [S(lo, hi, o1 - 0.1, o1, RIM, RIM + 0.02),     # lit lip on the 3 open sides (as v05c)
                                  S(lo, lo + 0.1, o0, o1, RIM, RIM + 0.02), S(hi - 0.1, hi, o0, o1, RIM, RIM + 0.02)], "lip", exp, colliders=False)

    # ---------- P2 bar shelf (LOCKED): one 9x2 brass dish on a low plinth, pick height 0.50, rows 0-1 ----------
    lo, hi = -4.5 + 0.025, 4.5 - 0.025; o0, o1 = SHELF_O; L = 0.06
    part("Plinth_shelf", [S(lo, hi, o0, o1, 0, PLATE_TOP - 0.1)], "stone2", exp, col_boxes=[S(lo, hi, o0, o1, 0, PLATE_TOP)])
    part("Plate_shelf", [S(lo, hi, o0, o1, PLATE_TOP - 0.1, PLATE_TOP - 0.08),            # dish floor at 0.42
                         S(lo, hi, o0, o0 + L, PLATE_TOP - 0.08, PLATE_TOP)], "brass", exp, colliders=False)   # back lip
    part("PlateLip_shelf", [S(lo, hi, o1 - 0.1, o1, PLATE_TOP - 0.08, PLATE_TOP),         # lit lip, front + both ends
                            S(lo, lo + 0.1, o0, o1, PLATE_TOP - 0.08, PLATE_TOP), S(hi - 0.1, hi, o0, o1, PLATE_TOP - 0.08, PLATE_TOP)],
         "lip", exp, colliders=False)
    part("PlateRib_shelf", [S(x - 0.03, x + 0.03, o0 + L, o1 - 0.1, PLATE_TOP - 0.08, PLATE_TOP - 0.01) for x in (-1.5, 1.5)],
         "brass2", exp, colliders=False)                                                   # zone ribs: iron | any | copper
    for zn, a0, a1, key in (("iron", -4.5, -1.5, "iron"), ("any", -1.5, 1.5, "brass2"), ("copper", 1.5, 4.5, "ore")):
        part("PlateZone_" + zn, [S(max(a0, lo) + 0.05, min(a1, hi) - 0.05, o0 + 0.15, o0 + 0.35, PLATE_TOP - 0.08, PLATE_TOP - 0.075)],
             key, exp, colliders=False)                                                    # a coloured strip at the back of each zone

    # ---------- v06b: bar mouths (the gutter is gone; the bars come out of the face, one mouth per zone) ----------
    for a in BAR_SIDE:
        nm = "Iron" if a < 0 else "Copper"; h, fw = BAR_W / 2, 0.06
        part("BarHole_" + nm, [S(a - h, a + h, 0.005, 0.015, BAR_SILL, BAR_TOP)], "throat", exp, colliders=False)   # reads as the opening
        part("BarFrame_" + nm, [S(a - h - fw, a + h + fw, 0.0, 0.06, BAR_TOP, BAR_TOP + fw),                       # brass frame, proud of the face
                                S(a - h - fw, a - h, 0.0, 0.06, BAR_SILL, BAR_TOP), S(a + h, a + h + fw, 0.0, 0.06, BAR_SILL, BAR_TOP)],
             "brass", exp, colliders=False)
        lip = S(a - h, a + h, 0.0, BAR_LIP_O, 0, 0)
        part("BarLip_" + nm, [lip[:6] + ((BAR_SILL, BAR_SILL, BAR_SILL - 0.1, BAR_SILL - 0.1),                      # tips down 0.1 over 0.3
                                         (BAR_SILL - 0.04, BAR_SILL - 0.04, BAR_SILL - 0.14, BAR_SILL - 0.14))],
             "brass", exp, colliders=False)
    for zn, a, z in BAR_MOUTHS:
        e = bpy.data.objects.new("BarMouth_" + zn, None); e.empty_display_type = "SPHERE"; e.empty_display_size = 0.12
        e.location = S(a, a, -0.3, -0.3, z, z)[0::2]; exp.objects.link(e)
    e = bpy.data.objects.new("BarSpout", None); e.empty_display_type = "SPHERE"; e.empty_display_size = 0.3
    e.location = S(BAR_SPOUT[0], BAR_SPOUT[0], BAR_SPOUT[1], BAR_SPOUT[1], BAR_SPOUT[2], BAR_SPOUT[2])[0::2]; exp.objects.link(e)

    # ---------- the Pulpit deck + lever pivot (v05: DECK "in" or "balcony") ----------
    d0, d1 = DECK_O; top, bot = PULPIT_H, PULPIT_H - 0.3
    if DECK == "in":     # solid sides, bronze Inspection Port grate over x +-1.2 (see-through look, solid collider)
        pan = [] if IP_FBX else [S(-1.2, 1.2, d0, d1, bot, bot + 0.05)]   # v05c: open under the Port, you see the Casting Wheel notch
        part("Pulpit", [S(-2.0, -1.2, d0, d1, bot, top), S(1.2, 2.0, d0, d1, bot, top)] + pan,
             "deck", exp, col_boxes=[S(-2.0, 2.0, d0, d1, bot, top)])
        slats = [S(-1.2, 1.2, o, o + 0.05, top - 0.06, top) for o in [d0 + 0.05 + 0.2 * k for k in range(int((d1 - d0) / 0.2))]]
        if not IP_FBX: part("PulpitGrate", slats + [S(-1.2, -1.15, d0, d1, top - 0.06, top), S(1.15, 1.2, d0, d1, top - 0.06, top)], "valve", exp, colliders=False)
        part("PulpitPost", [S(x - 0.15, x + 0.15, o - 0.15, o + 0.15, 2.2, bot) for x in (-1.85, 1.85) for o in (d0 + 0.15, d1 - 0.15)],
             "stone", exp)                                                                 # stands on step 0's roof (2.2)
        rails = [(d1 - 0.06, d1), (d0, d0 + 0.06)]                                         # front and back rails
    else:
        part("Pulpit", [S(-2.0, 2.0, d0, d1, bot, top)], "deck", exp)
        rails = [(d1 - 0.06, d1)]
    rail, rcol = [], []
    for r0, r1 in rails:
        rail += [S(-2.0, 2.0, r0, r1, top + 0.92, top + 1.0)] + [S(x - 0.03, x + 0.03, r0, r1, top, top + 0.92) for x in (-2.0 + 0.03, -0.7, 0.7, 2.0 - 0.03)]
        rcol.append(S(-2.0, 2.0, r0, r1, top, top + 1.0))
    part("PulpitRail", rail, "iron", exp, col_boxes=rcol)
    lev = bpy.data.objects.new("Lever_pivot", None); lev.empty_display_type = "ARROWS"; lev.empty_display_size = 0.5
    lev.location = (LEVER_A, -FACE - LEVER_O, PULPIT_H + (0.16 if DECK == "in" else 0.0)); exp.objects.link(lev)
    if DECK == "in":     # v05b: where the Coder parents Art's lever box (zero local transform); its +Z turn faces the box south
        lb = bpy.data.objects.new("LeverBox_root", None); lb.empty_display_type = "SINGLE_ARROW"; lb.empty_display_size = 0.8
        lb.location = (0.0, -FACE - LB_O, PULPIT_H); exp.objects.link(lb)
        ip = bpy.data.objects.new("InspectionPort_root", None); ip.empty_display_type = "SINGLE_ARROW"; ip.empty_display_size = 0.6
        ip.location = (0.0, -FACE - IP_O, PULPIT_H); exp.objects.link(ip)   # v05c: Art's Port, same turn as the lever box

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
        x_top = FOOT_X - TREAD * (N_RISE - 1)                          # v05: 2.75 m: the flight's top end
        part("Stair_" + nm, treads, "stone2", exp, col_boxes=cols)
        part("StairStringer_" + nm, strg, "iron", exp, colliders=False)
        part("Landing_" + nm, [S(side * 2.0, side * x_top, FLIGHT_O[0], FLIGHT_O[1], PULPIT_H - 0.3, PULPIT_H)], "deck", exp)
        rail, rcol = [], []
        for r0, r1 in ((FLIGHT_O[1] - 0.06, FLIGHT_O[1]), (FLIGHT_O[0], FLIGHT_O[0] + 0.06)):   # v05: rails on both sides
            for i in range(N_RISE // 2, N_RISE - 1):
                xo, xi = FOOT_X - TREAD * i, FOOT_X - TREAD * (i + 1); z = RISER * (i + 1)
                rail.append(S(side * xi, side * xo, r0, r1, z + 0.92, z + 1.0))
                if (i - N_RISE // 2) % 3 == 0:
                    rail.append(S(side * (xo - 0.06), side * xo, r0, r1, z, z + 0.92))
                rcol.append(S(side * xi, side * xo, r0, r1, z, z + 1.0))
            rail.append(S(side * 2.0, side * x_top, r0, r1, PULPIT_H + 0.92, PULPIT_H + 1.0))
            rail.append(S(side * (x_top - 0.06), side * x_top, r0, r1, PULPIT_H, PULPIT_H + 0.92))
            rcol.append(S(side * 2.0, side * x_top, r0, r1, PULPIT_H, PULPIT_H + 1.0))
        part("StairRail_" + nm, rail, "iron", exp, col_boxes=rcol)
        # v05: foot landing in the slot (ground, x +-7.5..8.5) and the no-build walk-in: tile +-8, rows 0-4
        part("StairFoot_" + nm, [S(side * 7.5, side * 8.5, FLIGHT_O[0], 0.0, 0.0, 0.02)], "stone2", exp, colliders=False)
        part("Apron_" + nm, [S(side * 7.5, side * 8.5, 0.0, 5.0, 0.0, 0.02)], "hazard", exp, colliders=False)

    # ---------- the low centre bay (v05): edges +-6.5, rows 0-4 (parts up to 1.0 m); a thin ground outline ----------
    part("LowBay", [S(-6.5, 6.5, 4.92, 5.0, 0, 0.015), S(-6.5, -6.42, 0.0, 5.0, 0, 0.015), S(6.42, 6.5, 0.0, 5.0, 0, 0.015)],
         "bay", exp, colliders=False)


def context(ctx):
    # ghost of the engine's bottom step (2.2 m), with the 2.0 m deep open-topped notch at x +-11.5 (no lintel)
    mesh_obj("GhostEngineStep", [S(-23.5, -8.5, -5.0, 0.0, 0, 2.2), S(-8.5, -4.6, -5.0, FLIGHT_O[0], 0, 2.2), S(-4.6, 4.6, -5.0, 0.0, 0, 2.2),
                                 S(4.6, 8.5, -5.0, FLIGHT_O[0], 0, 2.2), S(8.5, 23.5, -5.0, 0.0, 0, 2.2)], "ghost", ctx)   # v05: stair slots +-4.6..8.5
    mesh_obj("GhostEngineStep2", [S(-18.5, 18.5, -12.0, -5.0, 2.2, 4.4)], "ghost", ctx)
    # ground (with the recess floor), leaving the two basin pits open
    mesh_obj("Ground", [S(-30, 30, 2.0, 14.0, -0.05, 0), S(-30, -14.5, 0.0, 2.0, -0.05, 0), S(-10.5, 10.5, 0.0, 2.0, -0.05, 0),
                        S(14.5, 30, 0.0, 2.0, -0.05, 0), S(-8.5, -4.6, FLIGHT_O[0], 0.0, -0.05, 0), S(4.6, 8.5, FLIGHT_O[0], 0.0, -0.05, 0)], "ground", ctx)   # the pits stay open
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
    # v06: the drop-in read: chunks falling from the feed points down the funnel into the throat (the Coder's particles do this live)
    for (x, o, z) in ((-11.0, 1.75, 0.75), (-11.25, 1.4, 0.3), (-11.45, 1.1, -0.1), (-11.5, 1.0, -0.6)):
        mesh_obj("CoalIn", [S(x - 0.12, x + 0.12, o - 0.12, o + 0.12, z, z + 0.22)], "coal", ctx)
    for (x, o, z) in ((-14.45, 1.5, 0.8), (-14.05, 1.3, 0.35), (-13.75, 1.1, -0.05), (-13.55, 1.0, -0.6)):
        mesh_obj("OreIn", [S(x - 0.13, x + 0.13, o - 0.13, o + 0.13, z, z + 0.24)], "orelump", ctx)
    # soil under the ground, open over the 4x2 footprints (only the section view sees it)
    mesh_obj("Soil", [S(-30, 30, -12.0, 0.0, -3.0, -0.05), S(-30, 30, 2.0, 14.0, -3.0, -0.05), S(-30, -14.5, 0.0, 2.0, -3.0, -0.05), S(-10.5, 10.5, 0.0, 2.0, -3.0, -0.05),
                      S(14.5, 30, 0.0, 2.0, -3.0, -0.05), S(-14.5, -10.5, 0.0, 2.0, -3.0, SHAFT_Z - SHELL - 0.02),
                      S(10.5, 14.5, 0.0, 2.0, -3.0, SHAFT_Z - SHELL - 0.02)], "soil", ctx)
    # v05: a front pick on row 2 (x 3) lifting bars from shelf row 1 onto a belt out from row 3; a side pick on +5 dropping on +6
    x = 3.0
    mesh_obj("Inserter", [S(x - 0.35, x + 0.35, 2.15, 2.85, 0, 0.3), S(x - 0.08, x + 0.08, 2.42, 2.58, 0.3, 0.8)], "ins", ctx)
    arm = S(x - 0.05, x + 0.05, 1.5, 2.5, 0, 0)
    mesh_obj("InserterArm", [arm[:6] + ((0.62, 0.62, 0.8, 0.8), (0.54, 0.54, 0.72, 0.72)),
                             S(x - 0.13, x + 0.13, 1.38, 1.62, 0.5, 0.64)], "insarm", ctx)
    mesh_obj("BeltOut", [S(3.0 - 0.45, 3.0 + 0.45, 3.0, 13.0, 0, 0.12)], "belt", ctx)
    for k in range(3):
        mesh_obj("BarOut", [S(2.8, 3.2, 3.4 + 1.6 * k, 3.9 + 1.6 * k, 0.12, 0.24)], "bar", ctx)
    mesh_obj("InserterSide2", [S(4.65, 5.35, 1.15, 1.85, 0, 0.3), S(4.92, 5.08, 1.42, 1.58, 0.3, 0.8)], "ins", ctx)
    mesh_obj("BeltSide", [S(5.55, 6.45, 0.0, 13.0, 0, 0.12)], "belt", ctx)
    for (xx, oo) in ((-3.8, 0.4), (-3.3, 1.0), (-2.6, 0.6), (-0.4, 0.5), (0.3, 1.2), (2.4, 0.5), (3.0, 1.3), (3.7, 0.8)):   # bars on the shelf
        mesh_obj("Bar", [S(xx, xx + 0.4, oo, oo + 0.25, PLATE_TOP - 0.08, PLATE_TOP + 0.04)], "bar", ctx)
    x, y = 8.0, -FACE - 2.5                                           # the Driver (1.8 m) on the east walk-in tile
    mesh_obj("Driver", [box(x - 0.25, x + 0.25, y - 0.15, y + 0.15, 0, 1.45), box(x - 0.14, x + 0.14, y - 0.14, y + 0.14, 1.45, 1.8)], "driver", ctx)
    x, y, z = (0.0, -FACE + 0.4, PULPIT_H) if DECK == "in" else (0.0, -FACE - LEVER_O, PULPIT_H)   # v05b: stands in front of the box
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
    if DECK == "in" and os.path.exists(LB_FBX):     # context only: Art's model under the root (not exported here)
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=LB_FBX, axis_forward="-Z", axis_up="Y")
        lbroot = bpy.data.objects["LeverBox_root"]
        for o in set(bpy.data.objects) - before:
            o["art"] = 1
            for cl in list(o.users_collection): cl.objects.unlink(o)
            ctx.objects.link(o)
            if o.parent is None: o.parent = lbroot; o.matrix_parent_inverse.identity()
    if DECK == "in" and IP_FBX:                     # context only: Art's Inspection Port under its root
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=IP_FBX, axis_forward="-Z", axis_up="Y")
        iproot = bpy.data.objects["InspectionPort_root"]
        for o in set(bpy.data.objects) - before:
            o["art"] = 1
            for cl in list(o.users_collection): cl.objects.unlink(o)
            ctx.objects.link(o)
            if o.parent is None: o.parent = iproot; o.matrix_parent_inverse.identity()

    # ---- renders (Workbench) ----
    sc.render.engine = "BLENDER_WORKBENCH"
    w = bpy.data.worlds.new("W"); sc.world = w; w.color = (0.55, 0.62, 0.70)
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = True; sh.show_cavity = True
    tgt = (0.0, -FACE - 1.5, 1.0)
    c1 = cam("C_iso", (0, 0, 0), (0, 0, 0), ortho=30)                     # factory camera: ortho, pitch 35, yaw 45
    c1.location = (tgt[0] + 45, tgt[1] - 45, tgt[2] + 44.5); aim(c1, tgt)
    shot(c1, os.path.join(RD, "LD_Trays_Z2_iso_%s%s.png" % (VER, "" if DECK == "in" else "_balcony")))
    c2 = cam("C_front", (0, -FACE - 26, 6.0), (0, 0, 0), lens=40); aim(c2, (0, -FACE, 2.0))
    shot(c2, os.path.join(RD, "LD_Trays_Z2_front_%s%s.png" % (VER, "" if DECK == "in" else "_balcony")))
    c3 = cam("C_stair", (9.0, -FACE - 7.0, 1.7), (0, 0, 0), lens=24); aim(c3, (4.0, -FACE + 0.5, 1.6))
    shot(c3, os.path.join(RD, "LD_Trays_Z2_eye_%s%s.png" % (VER, "" if DECK == "in" else "_balcony")))
    c5 = cam("C_basin", (0, 0, 0), (0, 0, 0), ortho=8)                    # close iso on the west basin + belts
    bt = (-12.5, -FACE - 1.0, 0.0); c5.location = (bt[0] + 20, bt[1] - 20, bt[2] + 19.8); aim(c5, bt)
    shot(c5, os.path.join(RD, "LD_Trays_Z2_basin_%s%s.png" % (VER, "" if DECK == "in" else "_balcony")))
    c4 = cam("C_plan", (0, -FACE - 3.0, 60), (0, 0, 0), ortho=34); aim(c4, (0, -FACE - 3.0, 0))
    shot(c4, os.path.join(RD, "LD_Trays_Z2_plan_%s%s.png" % (VER, "" if DECK == "in" else "_balcony")), 1600, 700)
    c6 = cam("C_section", (-12.5, -FACE - 1.0 - 12.0, -0.6), (90, 0, 0), ortho=7.2)   # v06: cut at o 1.0 (both cells' centre line)
    c6.data.clip_start = 12.0; shot(c6, os.path.join(RD, "LD_Trays_Z2_section_%s.png" % VER))

    # ---- world-aligned (Coder 2026-12-02): turn 180 deg about the centre so the south face lands at Unity -Z.
    # Same as Art's Gasket: the turn is applied into the mesh data, so every node exports with an identity rotation.
    for o in bpy.data.objects:
        if o.get("art"): continue                                    # Art's lever box rides on its root
        if o.name in ("LeverBox_root", "InspectionPort_root"): o.rotation_euler.z += math.pi
        if o.type == "MESH":
            for v in o.data.vertices: v.co.x, v.co.y = -v.co.x, -v.co.y
            o.data.update()
        elif o.type == "EMPTY":
            o.location.x, o.location.y = -o.location.x, -o.location.y
    # ---- save + export (Export collection only) ----
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "LD_Trays_Z2_s0_%s%s.blend" % (VER, "" if DECK == "in" else "_balcony")))
    bpy.ops.object.select_all(action="DESELECT")
    for o in exp.objects: o.hide_set(False); o.select_set(True)
    path = os.path.join(FBX_DIR, "LD_Trays_Z2_s0_%s_hopper.fbx" % VER)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False)
    print("EXPORTED", path, len(exp.objects), "objects")


main()
