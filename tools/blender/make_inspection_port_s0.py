# Stage-0 GAME MODEL of the Inspection Port: the cast-bronze grate in the Pulpit deck's centre strip (Art, 2026-12-02; the Lead's go).
# Spec: GM - Trays, forecourt and smoke fronts v0.md ("cast bronze ... its bars cut as the four-stroke glyph in four panels ... framed by a
# tick ring"); GM - Engine details lore list.md (the glyph reads CLOCKWISE like the crank: intake, squeeze, POWER, breathe);
# Systems - P2 shelf and the stair moved in.md (D-in locked: deck x +-2, o -2.0..0, top 3.9; centre strip x +-1.2 see-through, solid collider).
# It replaces the LD's grey-box PulpitGrate slats (make_ld_trays_z2_s0.py) in the same hole: x +-1.2, o -2.0..0, top 3.9, 0.06-0.08 deep.
#   - The lever box already stands on the back half (root o -1.45, plinth o -1.84..-1.06), so the back metre is a SOLID bronze pad.
#   - The front metre (o -1.0..0), where the Master stands at the F eye, is the Port: a tick ring (16 ticks = 16 fires) round the
#     four-stroke glyph as cast bars in a 2 x 2 square (see-through between the bars). Read from where the Master stands (facing the face):
#     far left intake (a down chevron, pointing at you), far right squeeze (two bars), near right POWER (a solid plate), near left
#     breathe (an up chevron). Plain slats fill the rest of the front metre, so you look down through it at the Casting Wheel's gate.
# Frame: 1 m, Z up, the face (north, into the engine) = +Y, out (south) = -Y, the same as LeverBox_root. Pivot = the strip's centre on top,
# i.e. world (a 0, o -1.0, z 3.9) on the south face: put it at (0, -FACE + 1.0, 3.9) = (0, -22.5, 3.9) with no rotation (other faces: yaw).
# Visual only: no collider (the LD's deck collider stays). Export: ArtSource/Props/InspectionPort/ (never into Assets; the Coder places it).
# Run: blender -b --factory-startup --python tools/blender/make_inspection_port_s0.py [-- --ver v01]
import bpy, math, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_playtest1 as P
R = P.R
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v01")
RONLY = "--renders-only" in argv                       # card renders of an existing version: no export, no blend save
ROOT = R.ROOT
SRC = os.path.join(ROOT, "ArtSource", "Props", "InspectionPort"); RD = os.path.join(SRC, "renders"); os.makedirs(RD, exist_ok=True)

COL = dict(bronze="#A57A3E", bronze_lo="#7A5A30", bronze_hi="#C99A52", deck="#6E6A64", stone="#8E877D", pit="#2A2624",
           wheel="#8A6A40", driver="#EDEDED", floor="#5E5A55")
NAMES = dict(bronze="M_IP_Bronze", bronze_lo="M_IP_BronzeDark", bronze_hi="M_IP_BronzeWorn", deck="M_Deck", stone="M_Stone",
             pit="M_Pit", wheel="M_Wheel", driver="M_Driver", floor="M_Floor")
MATS = {}
def mat(k):
    if k not in MATS:
        m = bpy.data.materials.new(NAMES[k]); h = COL[k]; c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
        m.diffuse_color = [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c] + [1]; m.use_nodes = True
        b = m.node_tree.nodes.get("Principled BSDF")
        if b: b.inputs["Base Color"].default_value = c + [1]; b.inputs["Roughness"].default_value = 0.5; b.inputs["Metallic"].default_value = 0.6
        MATS[k] = m
    return MATS[k]

def box(mn, mx):
    v, f = R.p_box(tuple(min(a, b) for a, b in zip(mn, mx)), tuple(max(a, b) for a, b in zip(mn, mx))); return v, f
def rbox(cx, cy, L, W, ang, z0, z1):
    """a bar of length L, width W centred at (cx, cy), turned ang deg about Z"""
    a = math.radians(ang); u, w = Vector((math.cos(a), math.sin(a))), Vector((-math.sin(a), math.cos(a)))
    pts = [Vector((cx, cy)) + u * su * L / 2 + w * sw * W / 2 for su, sw in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    v = [(p.x, p.y, z) for z in (z0, z1) for p in pts]
    return v, [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
def ring(cx, cy, r0, r1, z0, z1, n=48):
    v, f = [], []
    for i in range(n):
        a = 2 * math.pi * i / n
        for rr in (r0, r1):
            for z in (z0, z1): v.append((cx + rr * math.cos(a), cy + rr * math.sin(a), z))
    def ix(i, k, j): return (i % n) * 4 + k * 2 + j
    for i in range(n):
        f += [(ix(i, 0, 1), ix(i, 1, 1), ix(i + 1, 1, 1), ix(i + 1, 0, 1)), (ix(i, 0, 0), ix(i + 1, 0, 0), ix(i + 1, 1, 0), ix(i, 1, 0)),
              (ix(i, 1, 0), ix(i + 1, 1, 0), ix(i + 1, 1, 1), ix(i, 1, 1)), (ix(i, 0, 0), ix(i, 0, 1), ix(i + 1, 0, 1), ix(i + 1, 0, 0))]
    return v, f
def obj(name, parts, key, parent=None):
    V, F = [], []
    for v, f in parts:
        k = len(V); V += list(v); F += [tuple(i + k for i in fc) for fc in f]
    me = bpy.data.meshes.new(name); me.from_pydata(V, [], F); me.update(); me.materials.append(mat(key))
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    if parent: ob.parent = parent
    return ob

# ---------- sizes (local: x = along the face, y = into the face, z = 0 on the deck top) ----------
HX, Y0, Y1, YP = 1.2, -1.0, 1.0, 0.0     # strip half width; front edge (o 0), back edge (o -2.0); the pad starts at y 0 (o -1.0)
T, FR = 0.06, 0.05                       # bar depth, frame width
CY, RO, RI = -0.5, 0.48, 0.43            # the ring: centre (o -0.5), outer and inner radius
SQ = 0.29                                # the glyph square half side (corners at r 0.41, inside the ring)
BAR = 0.035                              # slat / glyph bar width

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    root = bpy.data.objects.new("InspectionPort", None); root.empty_display_size = 0.3; bpy.context.scene.collection.objects.link(root)
    # frame round the whole strip + the solid pad under the lever box (back metre)
    obj("IP_Frame", [box((-HX, Y0, -T - 0.02), (HX, Y0 + FR, 0)), box((-HX, Y1 - FR, -T - 0.02), (HX, Y1, 0)),
                     box((-HX, Y0, -T - 0.02), (-HX + FR, Y1, 0)), box((HX - FR, Y0, -T - 0.02), (HX, Y1, 0)),
                     box((-HX, YP - 0.02, -T - 0.02), (HX, YP + 0.02, 0))], "bronze", root)
    obj("IP_Pad", [box((-HX + FR, YP + 0.02, -T), (HX - FR, Y1 - FR, -0.005))], "bronze_lo", root)
    # slats across the front metre (parallel to the face), split round the ring
    sl = []
    y = Y0 + FR + 0.07
    while y < YP - 0.05:
        d = y - CY
        if abs(d) < RO:
            h = math.sqrt(RO * RO - d * d) - 0.005
            sl += [box((-HX + FR, y - BAR / 2, -T), (-h, y + BAR / 2, -0.01)), box((h, y - BAR / 2, -T), (HX - FR, y + BAR / 2, -0.01))]
        else: sl.append(box((-HX + FR, y - BAR / 2, -T), (HX - FR, y + BAR / 2, -0.01)))
        y += 0.12
    sl += [box((x - 0.02, Y0 + FR, -T - 0.02), (x + 0.02, YP - 0.02, -T + 0.02)) for x in (-0.85, 0.85)]   # two bearers under the slats
    obj("IP_Slats", sl, "bronze", root)
    # the tick ring: band + 16 raised ticks (16 fires), the bigger tick at the far side (toward the god)
    tk = []
    for i in range(16):
        a = math.pi / 2 + 2 * math.pi * i / 16; L = 0.05 if i == 0 else 0.03
        rr = (RO + RI) / 2; tk.append(rbox(rr * math.cos(a), CY + rr * math.sin(a), L, 0.012 if i else 0.02, math.degrees(a), 0.0, 0.006))
    obj("IP_Ring", [ring(0, CY, RI, RO, -T - 0.01, 0)], "bronze", root)
    obj("IP_RingTicks", tk, "bronze_hi", root)
    # the four-stroke glyph: a square of 2 x 2 panels, read clockwise from far left (as the Master faces the god)
    g = [box((-SQ, CY + SQ - BAR, -T), (SQ, CY + SQ, 0)), box((-SQ, CY - SQ, -T), (SQ, CY - SQ + BAR, 0)),
         box((-SQ, CY - SQ, -T), (-SQ + BAR, CY + SQ, 0)), box((SQ - BAR, CY - SQ, -T), (SQ, CY + SQ, 0)),
         box((-SQ, CY - BAR / 2, -T), (SQ, CY + BAR / 2, 0)), box((-BAR / 2, CY - SQ, -T), (BAR / 2, CY + SQ, 0))]
    for k in range(4):                                     # short bars tying the square to the ring at the diagonals
        a = math.radians(45 + 90 * k); r0, r1 = SQ * math.sqrt(2) - 0.02, RI + 0.005
        g.append(rbox((r0 + r1) / 2 * math.cos(a), CY + (r0 + r1) / 2 * math.sin(a), r1 - r0, BAR, math.degrees(a), -T, -0.005))
    q = SQ / 2
    cxL, cxR, cyF, cyN = -q, q, CY + q, CY - q             # panel centres: far (+y) / near (-y)
    arm, ang = 0.13, 40
    g += [rbox(cxL - arm * 0.36, cyF + 0.02, arm, BAR, -ang, -T, 0), rbox(cxL + arm * 0.36, cyF + 0.02, arm, BAR, ang, -T, 0)]  # intake: V points at you
    g += [box((cxR - 0.09, cyF + 0.03, -T), (cxR + 0.09, cyF + 0.03 + BAR, 0)), box((cxR - 0.09, cyF - 0.03 - BAR, -T), (cxR + 0.09, cyF - 0.03, 0))]  # squeeze
    g += [rbox(cxL - arm * 0.36, cyN - 0.02, arm, BAR, ang, -T, 0), rbox(cxL + arm * 0.36, cyN - 0.02, arm, BAR, -ang, -T, 0)]  # breathe: points away
    obj("IP_Glyph", g, "bronze", root)
    obj("IP_Glyph_Power", [box((BAR / 2, CY - SQ + BAR, -T + 0.01), (SQ - BAR, CY - BAR / 2, 0.004))], "bronze_hi", root)   # power: the filled panel
    return root

def tree(o):
    yield o
    for c in o.children: yield from tree(c)

if __name__ == "__main__":
    root = build()
    path = os.path.join(SRC, "PH_InspectionPort_s0_%s.fbx" % VER)
    if os.path.exists(path) and not RONLY: print("EXISTS, not overwriting:", path); sys.exit(0)
    if not RONLY:
      bpy.ops.object.select_all(action="DESELECT")
      for o in tree(root): o.select_set(True)
      bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, add_leaf_bones=False, bake_anim=False,
                             mesh_smooth_type="FACE")
      ms = [o for o in tree(root) if o.type == "MESH"]
      print("EXPORTED", path, "STATS verts %d tris %d nodes %d" % (sum(len(o.data.vertices) for o in ms),
          sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in ms), len(list(tree(root)))))
      bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "PH_InspectionPort_s0_%s.blend" % VER))
    # context for the renders only: the deck sides, the lever box v02 (as the LD places it), the Casting Wheel slot below, a 1.8 m Driver
    obj("Deck_L", [box((-2.0, -1.0, -0.3), (-1.2, 1.0, 0))], "deck"); obj("Deck_R", [box((1.2, -1.0, -0.3), (2.0, 1.0, 0))], "deck")
    obj("Pit", [box((-1.2, -1.0, -2.6), (1.2, 1.0, -1.7))], "pit")
    obj("Wheel", [ring(0, -0.2, 0.0, 0.9, -1.75, -1.65, 24)], "wheel")
    obj("Floor", [box((-6, -5, -4.0), (6, 5, -3.9))], "floor")
    lb = os.path.join(ROOT, "ArtSource", "Props", "LeverBox", "PH_LeverBox_s0_v02.fbx")
    if os.path.exists(lb):
        bpy.ops.import_scene.fbx(filepath=lb)
        for o in bpy.context.selected_objects:
            if o.parent is None: o.location = (0, 0.45, 0)            # LB root at o -1.45 = local y +0.45
    drv = P.driver(0.35, -0.55); drv.location.z = 0; drv.data.materials.clear(); drv.data.materials.append(mat("driver"))
    bpy.context.view_layer.update()
    P.workbench(bg=(0.30, 0.31, 0.34)); sc = bpy.context.scene; sc.display.shading.show_cavity = True
    drv.hide_render = True
    shots = [("top", R.cam("C_top", (0, -0.5, 6), look=(0, -0.49, 0), ortho=2.8), 1600, 1400),
             ("eye", R.cam("C_eye", (-0.2, -1.9, 1.75), look=(0, -0.45, -0.3), lens=28), 1600, 1000)]
    for nm, cam, w, h in (shots if not RONLY else []):
        sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
        sc.render.filepath = os.path.join(RD, "IP_%s_%s.png" % (nm, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    drv.hide_render = False
    sc.camera = R.cam("C_iso", (3.6, -4.2, 3.4), look=(0, 0, 0.3), lens=35); sc.render.resolution_x, sc.render.resolution_y = 1600, 1000
    if not RONLY:
        sc.render.filepath = os.path.join(RD, "IP_iso_%s.png" % VER); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    else:   # card views: the Master's own look down (eye 1.65 m, standing at o -0.15, the box behind the ring) and a factory-style iso
        drv.hide_render = True
        for nm, cam in (("card_master", R.cam("C_m", (0.0, -1.45, 1.65), look=(0, -0.35, 0.0), lens=24)),
                        ("card_iso", R.cam("C_i", (-4.2, -5.0, 5.2), look=(0, 0.0, 0.2), lens=40))):
            sc.camera = cam; out = os.path.join(RD, "IP_%s_%s.png" % (nm, VER))
            if os.path.exists(out): print("EXISTS", out); continue
            sc.render.filepath = out; bpy.ops.render.render(write_still=True); print("WROTE", out)
