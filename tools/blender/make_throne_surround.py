# #26 Throne surround grey boxes (stage 0). Art, 2026-12-01. Brief: reports/Mechanist - Throne surround v0.md section 3.
# Opens PH_RelicOpt2_FlywheelThrone_s0_v02.blend (never saves over it), adds one surround option, saves a NEW file
# and renders the same 6 cameras as v02.
# Run: blender -b ArtSource/Relic/Options/PH_RelicOpt2_FlywheelThrone_s0_v02.blend --python tools/blender/make_throne_surround.py -- <A|B|C|D|AB>
import bpy, math, os, sys
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Relic", "Options", "Surround")
RD = os.path.join(ROOT, "ArtSource", "Relic", "Options", "renders")
VER = "v01"
R.PAL.update(coolant="#9CC9A8", ice="#E4EEF0")
for m in bpy.data.materials:                     # reuse the blend's PH_ materials instead of making .001 copies
    if m.name.startswith("PH_"): R.MATS[m.name[3:]] = m

DECK = 1.4
ROT = [Matrix.Rotation(math.radians(90 * k), 4, "Z") for k in range(4)]   # SE quadrant -> NE -> NW -> SW
SUF = ["", "_E", "_N", "_W"]

def rot_parts(parts, M):
    return [([tuple(M @ Vector(p)) for p in v], f) for v, f in parts]

def quad(name, parts, key, coll):
    """build SE-quadrant parts, then the 3 rotated copies"""
    return [R.obj(name + SUF[k], rot_parts(parts, ROT[k]), key, coll=coll) for k in range(4)]

def slab(a, b, z0, z1, t):
    """wall slab along a->b (axis-aligned), thickness t"""
    (x0, y0), (x1, y1) = a, b
    if abs(x1 - x0) > abs(y1 - y0):
        return R.p_box((min(x0, x1) - t / 2, y0 - t / 2, z0), (max(x0, x1) + t / 2, y0 + t / 2, z1))
    return R.p_box((x0 - t / 2, min(y0, y1) - t / 2, z0), (x0 + t / 2, max(y0, y1) + t / 2, z1))

def cut(target, boxes):
    R.bake_bool(bpy.data.objects[target], [R.cutter([b], "liner") for b in boxes])

def grate(x0, x1, y0, y1, z0, z1, step=0.7, w=0.14):
    parts, y = [], y0 + step / 2
    while y < y1:
        parts.append(R.p_box((x0, y - w / 2, z0), (x1, y + w / 2, z1))); y += step
    for x in (x0 + w / 2, x1 - w / 2):            # end frame
        parts.append(R.p_box((x - w / 2, y0, z0 - 0.1), (x + w / 2, y1, z1)))
    return parts

# ---------- A: feed hopper + chute + belt stub + ash pit per quadrant ----------
def opt_A(coll):
    cx, cy, top = 5.5, -12.7, 4.9                 # hopper centre (SE quadrant, below Header_4 at z 5.6)
    hop = []
    lo, hi = 0.8, 1.5                             # bottom / top half width: tapered open-top box
    v = [(cx - lo, cy - lo, DECK), (cx + lo, cy - lo, DECK), (cx + lo, cy + lo, DECK), (cx - lo, cy + lo, DECK),
         (cx - hi, cy - hi, top), (cx + hi, cy - hi, top), (cx + hi, cy + hi, top), (cx - hi, cy + hi, top)]
    t = 0.18
    vi = [(x + (t if x < cx else -t), y + (t if y < cy else -t), z + (t if z < top else 0)) for x, y, z in v]
    V = v + vi
    F = [(0, 3, 2, 1), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7),
         (8, 9, 10, 11), (9, 8, 12, 13), (10, 9, 13, 14), (11, 10, 14, 15), (8, 11, 15, 12),
         (4, 5, 13, 12), (5, 6, 14, 13), (6, 7, 15, 14), (7, 4, 12, 15)]
    hop.append((V, F))
    for sx in (-1, 1):                            # 2 legs/feet
        hop.append(R.p_box((cx + sx * 1.1 - 0.15, cy - 0.15, DECK), (cx + sx * 1.1 + 0.15, cy + 0.15, 2.6)))
    quad("Hopper", hop, "steel", coll)
    quad("HopperFill", [R.p_box((cx - 1.2, cy - 1.2, top - 0.6), (cx + 1.2, cy + 1.2, top - 0.45))], "liner", coll)
    # chute: hopper side -> S block flank (x 1.35, y -10.5), sloping down into the block
    quad("Chute", [R.p_cyl((cx - 0.9, cy + 0.9, 2.9), (1.4, -10.6, 2.3), 0.35, n=8)], "steel_lo", coll)
    # belt stub: ground beyond the plinth edge, up over the edge, into the hopper top
    # comes in from the SE ground, behind the lever-station camera, so it never blocks that view
    a, b = Vector((10.0, -20.5, 0.35)), Vector((cx + 0.2, cy - 0.7, top + 0.25))
    d = (b - a).normalized(); side = d.cross(Vector((0, 0, 1))).normalized() * 0.45
    up = side.cross(d).normalized() * 0.18
    belt = [([tuple(a - side), tuple(a + side), tuple(b + side), tuple(b - side),
              tuple(a - side + up), tuple(a + side + up), tuple(b + side + up), tuple(b - side + up)],
             [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)])]
    for t in (0.2, 0.5):                          # two trestles
        p = a + (b - a) * t
        belt.append(R.p_box((p.x - 0.12, p.y - 0.12, 0), (p.x + 0.12, p.y + 0.12, p.z)))
    quad("BeltStub", belt, "belt", coll)
    # ash pit: sunken box at the outer corner by the tower, grate on top
    ax0, ax1, ay0, ay1 = 11.6, 14.0, -14.0, -11.6
    boxes = []
    for k in range(4):
        p, q = ROT[k] @ Vector((ax0, ay0, 0.55)), ROT[k] @ Vector((ax1, ay1, 2.0))
        boxes.append(R.p_box((min(p.x, q.x), min(p.y, q.y), p.z), (max(p.x, q.x), max(p.y, q.y), q.z)))
    cut("Deck", boxes)
    quad("AshFloor", [R.p_box((ax0, ay0, 0.55), (ax1, ay1, 0.62))], "pit", coll)
    quad("AshGrate", grate(ax0, ax1, ay0, ay1, 1.22, 1.4, step=0.45, w=0.1), "steel_lo", coll)

# ---------- B: firing-order floor dial ----------
def opt_B(coll):
    z0, z1, r_in, r_out, gap = 0.05, 0.16, 2.95, 5.0, 0.12
    order = [1, 3, 4, 2]                          # SE, NE, NW, SW (anticlockwise) -> firing 1-3-4-2
    for k in range(4):
        parts, n = [], 10
        a0, a1 = math.radians(-90 + 90 * k) + gap / r_out, math.radians(90 * k) - gap / r_out
        V = []
        for z in (z0, z1):
            for i in range(n + 1):
                t = a0 + (a1 - a0) * i / n
                V += [(r_in * math.cos(t), r_in * math.sin(t), z), (r_out * math.cos(t), r_out * math.sin(t), z)]
        F, m = [], 2 * (n + 1)
        for i in range(n):
            a, b, c, d = 2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2
            F += [(a, d, c, b), (m + a, m + b, m + c, m + d), (b, c, m + c, m + b), (d, a, m + a, m + d)]
        F += [(0, 1, m + 1, m), (2 * n + 1, 2 * n, m + 2 * n, m + 2 * n + 1)]
        lit = order[k] == 1
        R.obj("DialSector_%d" % order[k], [(V, F)], "ember" if lit else "brass", coll=coll)
        # number, flat on the sector
        cu = bpy.data.curves.new("n", "FONT"); cu.body = str(order[k]); cu.size = 1.1
        cu.align_x = "CENTER"; cu.align_y = "CENTER"; cu.extrude = 0.02
        to = bpy.data.objects.new("t", cu); bpy.context.scene.collection.objects.link(to)
        am = math.radians(-45 + 90 * k); rr = (r_in + r_out) / 2
        to.location = (rr * math.cos(am), rr * math.sin(am), z1 + 0.02)
        to.rotation_euler = (0, 0, am + math.pi / 2)
        dg = bpy.context.evaluated_depsgraph_get()
        me = bpy.data.meshes.new_from_object(to.evaluated_get(dg)); me.name = "DialNum_%d" % order[k]
        me.materials.clear(); me.materials.append(R.mat("liner" if not lit else "heat"))
        no = bpy.data.objects.new("DialNum_%d" % order[k], me); no.matrix_world = to.matrix_world.copy()
        coll.objects.link(no); bpy.data.objects.remove(to); bpy.data.curves.remove(cu)
    R.obj("DialRim", [R.p_ring((0, 0, (z0 + z1) / 2), "z", r_out + 0.12, r_out - 0.02, z1 - z0 + 0.04, n=32)], "burnished", coll=coll)

# ---------- C: coolant moat ----------
def opt_C(coll):
    i, o, dz = 15.5, 17.5, 1.0
    strips = [((-o, -o), (o, -i)), ((i, -i), (o, i)), ((-o, i), (o, o)), ((-o, -i), (-i, i))]   # S E N W
    cut("Ground", [R.p_box((a[0], a[1], -dz), (b[0], b[1], 0.5)) for a, b in strips])
    R.obj("MoatBed", [R.p_box((a[0], a[1], -dz), (b[0], b[1], -dz + 0.05)) for a, b in strips], "liner", coll=coll)
    walls = []
    for r in (i, o):
        for a, b in [((-r, -r), (r, -r)), ((r, -r), (r, r)), ((r, r), (-r, r)), ((-r, r), (-r, -r))]:
            walls.append(slab(a, b, -dz, 0.12, 0.2))
    R.obj("MoatLip", walls, "stone", coll=coll)
    zs = -0.3
    R.obj("Coolant", [R.p_box((a[0], a[1], zs - 0.05), (b[0], b[1], zs)) for a, b in strips[:2]], "coolant", coll=coll)
    R.obj("Ice", [R.p_box((a[0], a[1], zs - 0.05), (b[0], b[1], zs + 0.08)) for a, b in strips[2:]], "ice", coll=coll)
    br = [R.p_box((-2.0, -o - 0.8, 0.0), (2.0, -i + 0.6, 0.3))]
    for x in (-1.9, 1.9):                         # low curbs, not rails: keeps the lever-station view clear
        br.append(R.p_box((x - 0.1, -o - 0.8, 0.3), (x + 0.1, -i + 0.6, 0.55)))
    for k, s in enumerate(SUF):
        R.obj("Bridge" + ("_S" if k == 0 else s), rot_parts(br, ROT[k]), "steel_lo", coll=coll)

# ---------- D: Deep Grate ----------
def opt_D(coll):
    rects = [(5.6, 12.2, -12.2, -2.0), (2.0, 5.6, -12.2, -5.6)]      # L-shape per quadrant, clear of the centre pit
    depth = -4.8
    boxes = []
    for k in range(4):
        for x0, x1, y0, y1 in rects:
            p, q = ROT[k] @ Vector((x0, y0, depth - 0.2)), ROT[k] @ Vector((x1, y1, 2.0))
            boxes.append(R.p_box((min(p.x, q.x), min(p.y, q.y), p.z), (max(p.x, q.x), max(p.y, q.y), q.z)))
    cut("Deck", boxes); cut("Ground", boxes)
    poly = [(2.0, -5.6), (5.6, -5.6), (5.6, -2.0), (12.2, -2.0), (12.2, -12.2), (2.0, -12.2), (2.0, -5.6)]
    walls = [slab(poly[j], poly[j + 1], depth, DECK, 0.2) for j in range(len(poly) - 1)]
    quad("ShaftWall", walls, "liner", coll)
    quad("ShaftFloor", [R.p_box((x0, y0, depth - 0.1), (x1, y1, depth)) for x0, x1, y0, y1 in rects], "liner", coll)
    quad("ShaftGlow", [R.p_box((x0 + 0.3, y0 + 0.3, DECK - 6.0), (x1 - 0.3, y1 - 0.3, DECK - 5.97))
                       for x0, x1, y0, y1 in rects], "pit", coll)
    g = grate(5.6, 12.2, -12.2, -2.0, 1.12, DECK) + grate(2.0, 5.6, -12.2, -5.6, 1.12, DECK)
    for x in (7.8, 10.0):                         # cross beams under the bars (tower sits on these)
        g.append(R.p_box((x - 0.2, -12.2, 0.6), (x + 0.2, -2.0, 1.12)))
    quad("Grate", g, "steel_lo", coll)

# ---------- render (same 6 cameras as v02, saved in the blend) ----------
def render(tag_name):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    beam, cut_s = bpy.data.objects["Beam"], bpy.data.objects["Cut_S"]
    south_xray = [o for o in bpy.data.objects if o.name == "Block" or (o.name.startswith("Stack_") and "_" not in o.name[6:])]
    shots = [("1_top", "C_top", True, False), ("2_iso", "C_iso", True, False), ("3_third", "C_third", False, False),
             ("4_xray", "C_ref", False, True), ("5_station", "C_station", False, False), ("6_centre", "C_centre", True, False)]
    for tag, cname, show_beam, xray in shots:
        sc.camera = bpy.data.objects[cname]
        beam.hide_render = not show_beam; cut_s.hide_render = not xray
        for o in south_xray: o.hide_render = xray
        sc.render.filepath = os.path.join(RD, "PH_RelicOpt2_Surround%s_s0_%s_%s.png" % (tag_name, VER, tag))
        bpy.ops.render.render(write_still=True)
    for o in south_xray: o.hide_render = False
    cut_s.hide_render = True; beam.hide_render = False

if __name__ == "__main__":
    which = sys.argv[sys.argv.index("--") + 1]
    coll = bpy.data.collections.new("Surround_" + which); bpy.context.scene.collection.children.link(coll)
    for ch in which:
        {"A": opt_A, "B": opt_B, "C": opt_C, "D": opt_D}[ch](coll)
    os.makedirs(OUT, exist_ok=True)
    render(which)
    path = os.path.join(OUT, "PH_RelicOpt2_Surround%s_s0_%s.blend" % (which, VER))
    if os.path.exists(path) and "overwrite" not in sys.argv:
        print("EXISTS, not overwriting:", path)
    else:
        bpy.ops.wm.save_as_mainfile(filepath=path, copy=True)
    print("DONE surround", which, "verts/tris", R.stats())
