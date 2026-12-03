# Art, 2026-12-03: PLAINWORK AS RAMS WOULD DESIGN IT, trial pass v01 (director: "as close as Dieter Rams Braun as possible...
# a systematic scale where parts line up and there are same size or same corner rounding size").
# ONE-TIME EXCEPTION: for this pass the earlier art rules are set aside (worn look, materials, L13/L21, Plainwork v01/v02).
# The kit system is written in reports/explore/Art - Plainwork Rams system v01.md; every size below comes from it.
# Shapes and textures are Blender only (procedural shaders), rendered in Eevee.
# Run: blender -b --factory-startup --python tools/blender/make_art_plainwork_rams_v01.py
import bpy, bmesh, math, os, json
from mathutils import Vector, Euler

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUTD = os.path.join(ROOT, "ArtSource", "Environment", "PlainworkRams")
RD = os.path.join(OUTD, "renders")
BLEND = os.path.join(OUTD, "ART_PlainworkRams_v01.blend")
TAG = "ART_PlainworkRams_%s_v01.png"
SHOTS = ("lineup", "elev", "iso", "thirdp", "plan")
CAMJ = os.path.join(RD, "ART_PlainworkRams_cams_v01.json")
TEST = os.environ.get("PWR_TEST")                     # test run: half-size renders to a scratch folder, no .blend
if TEST: RD, BLEND, CAMJ = TEST, os.path.join(TEST, "t.blend"), os.path.join(TEST, "cams.json")
for p in [BLEND, CAMJ] + [os.path.join(RD, TAG % s) for s in SHOTS]:
    if os.path.exists(p) and not TEST: raise SystemExit("EXISTS, not overwriting: " + p)
os.makedirs(RD, exist_ok=True)

# ================= THE KIT (all from the system sheet) =================
U = 0.25                     # grid unit; every size is a whole number of U
R1 = U / 2                   # body corner radius (0.125)
R2 = 0.03                    # panel / plate / strip / bar corner radius
HOLE_D, PITCH = U / 4, U / 2  # grille: 62.5 mm holes at 125 mm pitch
K1_D, K2_D, K_DEPTH = U, 3 * U, U / 2   # knob 0.25, wheel 0.75, both 0.125 deep
LABEL_H, TYPE = U / 4, 0.040            # label strip 62.5 mm, type 40 mm (cap height)
GAP = 0.010                  # panel gap; bodies inset GAP/2 from their grid cell
PLINTH_H, PLINTH_IN = U, U / 2
WORK, LABEL_Z, CTRL_Z = 1.0, 0.75, 0.5  # datum lines: work line, label strip bottom, control centre line

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene

# ================= materials (procedural textures) =================
def lin(hexs):
    def c(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return (c(int(hexs[0:2], 16)), c(int(hexs[2:4], 16)), c(int(hexs[4:6], 16)))

def newmat(name):
    m = bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; b = nt.nodes.get("Principled BSDF")
    return m, nt, b

class N:
    """tiny node helper: math on sockets/floats"""
    def __init__(s, nt): s.nt = nt
    def _in(s, sock, v):
        if isinstance(v, (int, float)): sock.default_value = v
        elif isinstance(v, tuple): sock.default_value = v
        else: s.nt.links.new(v, sock)
    def m(s, op, a, b=None, c=None):
        n = s.nt.nodes.new("ShaderNodeMath"); n.operation = op
        s._in(n.inputs[0], a)
        if b is not None: s._in(n.inputs[1], b)
        if c is not None: s._in(n.inputs[2], c)
        return n.outputs[0]
    def coord(s):
        t = s.nt.nodes.new("ShaderNodeTexCoord"); sep = s.nt.nodes.new("ShaderNodeSeparateXYZ")
        s.nt.links.new(t.outputs["Object"], sep.inputs[0]); return sep.outputs
    def mix(s, fac, a, b):
        n = s.nt.nodes.new("ShaderNodeMix"); n.data_type = "RGBA"
        s._in(n.inputs["Factor"], fac); n.inputs[6].default_value = (*a, 1); n.inputs[7].default_value = (*b, 1)
        return n.outputs[2]
    def noise(s, scale, detail=2.0, stretch=None):
        t = s.nt.nodes.new("ShaderNodeTexCoord"); n = s.nt.nodes.new("ShaderNodeTexNoise")
        n.inputs["Scale"].default_value = scale; n.inputs["Detail"].default_value = detail
        if stretch:
            mp = s.nt.nodes.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = stretch
            s.nt.links.new(t.outputs["Object"], mp.inputs[0]); s.nt.links.new(mp.outputs[0], n.inputs[0])
        else:
            s.nt.links.new(t.outputs["Object"], n.inputs[0])
        return n.outputs["Fac"]
    def bump(s, height, strength, bsdf):
        n = s.nt.nodes.new("ShaderNodeBump"); n.inputs["Strength"].default_value = strength
        s._in(n.inputs["Height"], height); s.nt.links.new(n.outputs[0], bsdf.inputs["Normal"])

C_BODY, C_DARK, C_PLINTH = lin("E4E3DF"), lin("3A3B3D"), lin("2A2B2D")
C_ACC, C_ALU, C_RUB, C_HOLE = lin("F2B226"), lin("C9CBCD"), lin("202122"), lin("141414")

def mat_body(name="K_body", col=C_BODY):          # powder coat: flat colour, very fine grain
    m, nt, b = newmat(name); n = N(nt)
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = 0.42
    n.bump(n.noise(900.0, 2.0), 0.03, b); return m
def mat_plain(name, col, rough, metal=0.0):
    m, nt, b = newmat(name)
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal; return m
def mat_alu():                                       # brushed aluminium: streaked roughness + fine bump
    m, nt, b = newmat("K_alu"); n = N(nt)
    b.inputs["Base Color"].default_value = (*C_ALU, 1); b.inputs["Metallic"].default_value = 1.0
    st = n.noise(40.0, 8.0, stretch=(1.0, 30.0, 30.0))
    nt.links.new(n.m("MULTIPLY_ADD", st, 0.18, 0.22), b.inputs["Roughness"])
    n.bump(st, 0.04, b); return m
def mat_grille():                                    # body colour with round holes: Ø U/4 at U/2 pitch (object space, plane XY)
    m, nt, b = newmat("K_grille"); n = N(nt); x, y, _ = n.coord()
    fx = n.m("SUBTRACT", n.m("FRACT", n.m("DIVIDE", x, PITCH)), 0.5)
    fy = n.m("SUBTRACT", n.m("FRACT", n.m("DIVIDE", y, PITCH)), 0.5)
    d = n.m("SQRT", n.m("ADD", n.m("MULTIPLY", fx, fx), n.m("MULTIPLY", fy, fy)))
    hole = n.m("LESS_THAN", d, (HOLE_D / 2) / PITCH)
    nt.links.new(n.mix(hole, C_BODY, C_HOLE), b.inputs["Base Color"])
    nt.links.new(n.m("MULTIPLY_ADD", hole, 0.5, 0.42), b.inputs["Roughness"])
    n.bump(n.m("SUBTRACT", 1.0, hole), 0.25, b); return m
def mat_rubber():                                    # belt: cross ribs every U/2 along local X
    m, nt, b = newmat("K_rubber"); n = N(nt); x, _, _ = n.coord()
    rib = n.m("LESS_THAN", n.m("FRACT", n.m("DIVIDE", x, PITCH)), 0.22)
    nt.links.new(n.mix(rib, C_RUB, lin("3A3B3C")), b.inputs["Base Color"])
    b.inputs["Roughness"].default_value = 0.8; n.bump(rib, 0.3, b); return m
def mat_floor():                                     # light concrete with the grid: 1 m lines and faint U lines
    m, nt, b = newmat("K_floor"); n = N(nt); x, y, _ = n.coord()
    def dist(v, step):                               # distance to the nearest multiple of step
        return n.m("MULTIPLY", n.m("ABSOLUTE", n.m("SUBTRACT", n.m("FRACT", n.m("ADD", n.m("DIVIDE", v, step), 0.5)), 0.5)), step)
    big = n.m("MAXIMUM", n.m("LESS_THAN", dist(x, 4 * U), 0.012), n.m("LESS_THAN", dist(y, 4 * U), 0.012))
    small = n.m("MAXIMUM", n.m("LESS_THAN", dist(x, U), 0.004), n.m("LESS_THAN", dist(y, U), 0.004))
    base = n.mix(n.m("MULTIPLY", n.noise(3.0, 6.0), 0.35), lin("B4B3AF"), lin("9E9D99"))
    mx1 = nt.nodes.new("ShaderNodeMix"); mx1.data_type = "RGBA"; nt.links.new(small, mx1.inputs["Factor"])
    nt.links.new(base, mx1.inputs[6]); mx1.inputs[7].default_value = (*lin("8C8B87"), 1)
    mx2 = nt.nodes.new("ShaderNodeMix"); mx2.data_type = "RGBA"; nt.links.new(big, mx2.inputs["Factor"])
    nt.links.new(mx1.outputs[2], mx2.inputs[6]); mx2.inputs[7].default_value = (*lin("5E5D5A"), 1)
    nt.links.new(mx2.outputs[2], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 0.85
    return m
def mat_stripe():                                    # the Master's chest band (figure only, not a part)
    m, nt, b = newmat("F_stripe"); n = N(nt); x, y, z = n.coord()
    s = n.m("LESS_THAN", n.m("FRACT", n.m("DIVIDE", n.m("ADD", n.m("ADD", x, y), z), 0.09)), 0.5)
    nt.links.new(n.mix(s, lin("F2B226"), lin("151515")), b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 0.6
    return m

M = {"body": mat_body(), "dark": mat_plain("K_dark", C_DARK, 0.5), "plinth": mat_plain("K_plinth", C_PLINTH, 0.6),
     "acc": mat_plain("K_accent", C_ACC, 0.35), "alu": mat_alu(), "grille": mat_grille(), "rubber": mat_rubber(),
     "hole": mat_plain("K_slot", C_HOLE, 0.7), "ink": mat_plain("K_ink", lin("2E2F31"), 0.6), "floor": mat_floor(),
     "coat": mat_plain("F_coat", lin("4A4C48"), 0.85), "steel": mat_plain("F_steel", lin("8E9296"), 0.38, 1.0),
     "scarf": mat_plain("F_scarf", lin("6E5E4A"), 0.9), "boot": mat_plain("F_boot", lin("222222"), 0.7),
     "face": mat_plain("F_face", lin("121212"), 0.9), "stripe": mat_stripe()}

# ================= geometry helpers =================
CUR = [None]
def link(ob):
    (CUR[0] or sc.collection).objects.link(ob); return ob
def from_bm(name, bm, m):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.materials.append(m); return link(bpy.data.objects.new(name, me))
def smooth_by_angle(bm, deg):
    for f in bm.faces: f.smooth = True
    for e in bm.edges:
        if len(e.link_faces) == 2: e.smooth = e.link_faces[0].normal.angle(e.link_faces[1].normal) < math.radians(deg)
        else: e.smooth = False

def rbox(name, x0, x1, y0, y1, z0, z1, m, r=R1):
    """a body box with every edge rounded at r (R1 or R2): verts at true size, bevel modifier, hardened normals"""
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = Vector((x0 if v.co.x < 0 else x1, y0 if v.co.y < 0 else y1, z0 if v.co.z < 0 else z1))
    for f in bm.faces: f.smooth = True
    ob = from_bm(name, bm, m)
    bv = ob.modifiers.new("R", "BEVEL"); bv.width = r; bv.segments = 6 if r >= R1 else 4
    bv.limit_method = "NONE"; bv.harden_normals = True
    return ob

FACE_ROT = {"-Y": (90, 0, 0), "+X": (90, 0, 90), "-X": (90, 0, -90), "+Y": (90, 0, 180), "+Z": (0, 0, 0)}
FACE_N = {"-Y": (0, -1, 0), "+X": (1, 0, 0), "-X": (-1, 0, 0), "+Y": (0, 1, 0), "+Z": (0, 0, 1)}
def orient(ob, face, p):
    ob.location = p; ob.rotation_euler = Euler([math.radians(a) for a in FACE_ROT[face]])

def plate(name, face, p, w, h, depth, m, r=R2):
    """a plate on a face: rounded rectangle w x h (corners r) standing out 'depth' from point p on the face"""
    bm = bmesh.new(); r = min(r, w / 2 - 1e-4, h / 2 - 1e-4); seg = 6
    pts = []
    for cx, cy, a0 in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)):
        for i in range(seg + 1):
            a = math.radians(a0 + 90 * i / seg); pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    vs = [bm.verts.new((x, y, 0)) for x, y in pts]; f = bm.faces.new(vs)
    if f.normal.z < 0: f.normal_flip()
    ex = bmesh.ops.extrude_face_region(bm, geom=[f])
    for v in [g for g in ex["geom"] if isinstance(g, bmesh.types.BMVert)]: v.co.z += depth
    bm.normal_update(); smooth_by_angle(bm, 50)
    ob = from_bm(name, bm, m); orient(ob, face, p); return ob

def grille(name, face, p, w, h):
    """a grille field: w and h are whole numbers of U, so holes start and end clean at the field edge"""
    bm = bmesh.new()
    vs = [bm.verts.new(c) for c in ((-w / 2, -h / 2, 0), (w / 2, -h / 2, 0), (w / 2, h / 2, 0), (-w / 2, h / 2, 0))]
    bm.faces.new(vs); ob = from_bm(name, bm, M["grille"]); orient(ob, face, p); return ob

def cyl(name, p0, p1, r, m, seg=40):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=seg, radius1=r, radius2=r, depth=d.length)
    bm.normal_update(); smooth_by_angle(bm, 30)
    ob = from_bm(name, bm, m); ob.location = (p0 + p1) / 2
    ob.rotation_mode = "QUATERNION"; ob.rotation_quaternion = d.to_track_quat("Z", "Y"); return ob

def sphere(name, c, r, m, sx=1, sy=1, sz=1):
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=12, radius=r)
    for v in bm.verts: v.co = Vector((v.co.x * sx, v.co.y * sy, v.co.z * sz))
    for f in bm.faces: f.smooth = True
    ob = from_bm(name, bm, m); ob.location = c; return ob

def label(name, face, p, w, text):
    """the one label strip (U/4 high, aluminium) with 40 mm lower-case type, left aligned at U/4 in"""
    n = FACE_N[face]; d = 0.004
    plate(name + "_strip", face, p, w, LABEL_H, d, M["alu"])
    cu = bpy.data.curves.new(name + "_type", "FONT"); cu.body = text; cu.font = FONT
    cu.size = TYPE / 0.716; cu.align_x = "LEFT"; cu.align_y = "CENTER"; cu.extrude = 0.0003
    ob = link(bpy.data.objects.new(name + "_type", cu)); ob.data.materials.append(M["ink"])
    rot = Euler([math.radians(a) for a in FACE_ROT[face]])
    u = rot.to_matrix() @ Vector((1, 0, 0))
    orient(ob, face, Vector(p) + Vector(n) * (d + 0.0006) - u * (w / 2 - U / 4)); return ob

def knob(name, face, p, m, d=K1_D):
    n = Vector(FACE_N[face]); return cyl(name, p, Vector(p) + n * K_DEPTH, d / 2, m)

def wheel(name, face, p):
    """K2 hand-wheel, the accent: rim + 4 spokes in accent, hub K1 in dark"""
    n = Vector(FACE_N[face]); c = Vector(p) + n * (K_DEPTH + U / 4)
    cyl(name + "_hub", Vector(p), Vector(p) + n * (K_DEPTH + U / 4 + 0.03), K1_D / 2, M["dark"])
    bpy.ops.mesh.primitive_torus_add(major_radius=K2_D / 2 - U / 8, minor_radius=U / 8 * 0.6, major_segments=48, minor_segments=12)
    t = bpy.context.active_object; t.name = name + "_rim"; t.data.materials.append(M["acc"])
    for f in t.data.polygons: f.use_smooth = True
    for c0 in t.users_collection: c0.objects.unlink(t)
    link(t); t.location = c; t.rotation_mode = "QUATERNION"; t.rotation_quaternion = n.to_track_quat("Z", "Y")
    rot = t.rotation_quaternion.to_matrix()
    for k in range(4):
        a = math.radians(45 + 90 * k); v = rot @ Vector((math.cos(a), math.sin(a), 0))
        cyl("%s_spoke%d" % (name, k), c + v * (K1_D / 2 - 0.01), c + v * (K2_D / 2 - U / 8), U / 16 * 0.7, M["acc"], 12)

def slot(name, face, p, w, h):
    return plate(name, face, p, w, h, 0.003, M["hole"])

FONT = bpy.data.fonts.load("C:/Windows/Fonts/arial.ttf")

def plinth(name, x0, x1, y0, y1, inset=PLINTH_IN):
    return rbox(name, x0 + inset, x1 - inset, y0 + inset, y1 - inset, 0, PLINTH_H, M["plinth"], R1)
def body(name, x0, x1, y0, y1, z0, z1, m=None):
    g = GAP / 2; return rbox(name, x0 + g, x1 - g, y0 + g, y1 - g, z0, z1, m or M["body"], R1)

# ================= the 6 parts (cell = grid footprint, min corner ox, oy) =================
def part_belt(t, ox, oy):                    # 4 x 8U, top on the work line
    x0, x1, y0, y1 = ox, ox + 8 * U, oy, oy + 4 * U; g = GAP / 2
    plinth(t + "_plinth", x0, x1, y0, y1)
    body(t + "_body", x0, x1, y0, y1, PLINTH_H, WORK - U / 2)
    rbox(t + "_railF", x0 + g, x1 - g, y0 + g, y0 + U / 2 + g, WORK - U / 2, WORK + U / 4, M["alu"], R2)
    rbox(t + "_railB", x0 + g, x1 - g, y1 - U / 2 - g, y1 - g, WORK - U / 2, WORK + U / 4, M["alu"], R2)
    rbox(t + "_band", x0 + g, x1 - g, y0 + U / 2 + g + 0.004, y1 - U / 2 - g - 0.004, WORK - U / 2, WORK, M["rubber"], R2)
    label(t + "_lab", "-Y", (x0 + 2 * U, y0 + g, LABEL_Z + LABEL_H / 2), 4 * U, "belt   2 m")
    knob(t + "_stop", "-Y", (x1 - U, y0 + g, CTRL_Z), M["acc"])

def part_inserter(t, ox, oy, ang=0.0):       # 4 x 4U base to the work line, turret Ø 2U, arm U/2 square
    x0, x1, y0, y1 = ox, ox + 4 * U, oy, oy + 4 * U; cx, cy = ox + 2 * U, oy + 2 * U; g = GAP / 2
    plinth(t + "_plinth", x0, x1, y0, y1)
    body(t + "_body", x0, x1, y0, y1, PLINTH_H, WORK)
    label(t + "_lab", "-Y", (cx, y0 + g, LABEL_Z + LABEL_H / 2), 3 * U, "inserter")
    knob(t + "_k", "-Y", (cx + U, y0 + g, CTRL_Z), M["acc"])
    cyl(t + "_turret", (cx, cy, WORK), (cx, cy, WORK + 2 * U), U, M["alu"])
    # the arm is built pointing -X from the turret, then turned by ang about the turret axis
    piv = bpy.data.objects.new(t + "_armPivot", None); link(piv); piv.location = (cx, cy, 0)
    a = [cyl(t + "_shoulder", (0, -U, WORK + 2.5 * U), (0, U, WORK + 2.5 * U), U / 2, M["dark"]),
         rbox(t + "_arm1", -6 * U, 0, -U / 4, U / 4, WORK + 2.25 * U, WORK + 2.75 * U, M["alu"], R2),
         cyl(t + "_elbow", (-6 * U, -U, WORK + 2.5 * U), (-6 * U, U, WORK + 2.5 * U), U / 2, M["dark"]),
         rbox(t + "_arm2", -6 * U - U / 4, -6 * U + U / 4, -U / 4, U / 4, WORK + 1.5 * U, WORK + 2.5 * U, M["alu"], R2),
         rbox(t + "_grip", -6 * U - U, -6 * U + U, -U / 2, U / 2, WORK + 0.5 * U, WORK + 1.5 * U, M["dark"], R2)]
    for o in a: o.parent = piv
    piv.rotation_euler = (0, 0, math.radians(ang))

def part_feeder(t, ox, oy):                  # 8 x 4U, top 1.5 m, hopper recess, output slot on the work line
    x0, x1, y0, y1 = ox, ox + 8 * U, oy, oy + 4 * U; g = GAP / 2
    plinth(t + "_plinth", x0, x1, y0, y1)
    body(t + "_body", x0, x1, y0, y1, PLINTH_H, 6 * U)
    plate(t + "_hopper", "+Z", (x0 + 4 * U, y0 + 2 * U, 6 * U - 0.002), 6 * U, 2 * U, 0.006, M["hole"], R1)
    rbox(t + "_rim", x0 + U - 0.02, x1 - U + 0.02, y0 + U - 0.02, y1 - U + 0.02, 6 * U - 0.004, 6 * U + 0.012, M["alu"], R2)
    plate(t + "_hopper2", "+Z", (x0 + 4 * U, y0 + 2 * U, 6 * U + 0.010), 6 * U, 2 * U, 0.004, M["hole"], R1)
    grille(t + "_gr", "-Y", (x0 + 3 * U, y0 + g - 0.002, 4.75 * U), 4 * U, U)
    label(t + "_lab", "-Y", (x0 + 3 * U, y0 + g, LABEL_Z + LABEL_H / 2), 4 * U, "tray feeder")
    for i, xx in enumerate((x0 + 2 * U, x0 + 3 * U)): knob("%s_k%d" % (t, i), "-Y", (xx, y0 + g, CTRL_Z), M["dark"])
    knob(t + "_go", "-Y", (x0 + 6 * U, y0 + g, CTRL_Z), M["acc"])
    slot(t + "_out", "+X", (x1 - g, y0 + 2 * U, WORK), 2 * U, U)
    plate(t + "_lip", "+X", (x1 - g, y0 + 2 * U, WORK - U / 2 - U / 8), 2 * U, U / 4, U / 2, M["alu"])

def part_smelter(t, ox, oy):                 # 12 x 12U, top 3.0 m, lid module above a 10 mm gap, round door, flue Ø 2U to 5 m
    x0, x1, y0, y1 = ox, ox + 12 * U, oy, oy + 12 * U; cx, cy = ox + 6 * U, oy + 6 * U; g = GAP / 2
    plinth(t + "_plinth", x0, x1, y0, y1)
    body(t + "_body", x0, x1, y0, y1, PLINTH_H, 10 * U - g)
    body(t + "_lid", x0, x1, y0, y1, 10 * U + g, 12 * U)
    cyl(t + "_door", (cx, y0 + g, 7 * U), (cx, y0 + g - U / 4, 7 * U), 3 * U, M["dark"], 64)
    wheel(t + "_wheel", "-Y", (cx, y0 + g - U / 4, 7 * U))
    label(t + "_lab", "-Y", (x0 + 3 * U, y0 + g, LABEL_Z + LABEL_H / 2), 4 * U, "smelter")
    grille(t + "_grW", "-X", (x0 + g - 0.002, cy, 8 * U), 8 * U, 4 * U)
    slot(t + "_in", "-X", (x0 + g, cy, WORK), 2 * U, U)
    slot(t + "_out", "+X", (x1 - g, cy, WORK), 2 * U, U)
    cyl(t + "_flueFoot", (x1 - 2 * U, y1 - 2 * U, 12 * U), (x1 - 2 * U, y1 - 2 * U, 12 * U + U / 2), 1.5 * U, M["dark"])
    cyl(t + "_flue", (x1 - 2 * U, y1 - 2 * U, 12 * U), (x1 - 2 * U, y1 - 2 * U, 20 * U), U, M["alu"])

def part_storage(t, ox, oy):                 # 8 x 8U, top 2.0 m, two doors with a 10 mm gap, latch
    x0, x1, y0, y1 = ox, ox + 8 * U, oy, oy + 8 * U; g = GAP / 2
    plinth(t + "_plinth", x0, x1, y0, y1)
    body(t + "_body", x0, x1, y0, y1, PLINTH_H, 8 * U)
    for i, (a, b) in enumerate(((x0 + U / 2, x0 + 4 * U - g), (x0 + 4 * U + g, x1 - U / 2))):
        plate("%s_door%d" % (t, i), "-Y", ((a + b) / 2, y0 + g, 4 * U + 3 * U / 2), b - a, 3 * U - U / 4, 0.02, M["body"])
        gx = b - U / 4 if i == 0 else a + U / 4
        plate("%s_grip%d" % (t, i), "-Y", (gx, y0 + g - 0.02, 4 * U + 3 * U / 2), U / 8, 2 * U, 0.003, M["hole"])
    label(t + "_lab", "-Y", (x0 + 3 * U, y0 + g, LABEL_Z + LABEL_H / 2), 4 * U, "storage")
    knob(t + "_latch", "-Y", (x0 + 6 * U, y0 + g, CTRL_Z), M["acc"])
    slot(t + "_in", "-X", (x0 + g, y0 + 2 * U, WORK), 2 * U, U)

def part_pole(t, ox, oy):                    # 2 x 2U plinth, pole Ø U to 5 m, cross arm 8U, band on the work line
    cx, cy = ox + U, oy + U; g = GAP / 2
    rbox(t + "_plinth", ox + g, ox + 2 * U - g, oy + g, oy + 2 * U - g, 0, PLINTH_H, M["plinth"], R1)
    cyl(t + "_pole", (cx, cy, PLINTH_H), (cx, cy, 20 * U), U / 2, M["alu"])
    cyl(t + "_band", (cx, cy, WORK), (cx, cy, WORK + U / 2), U / 2 + 0.008, M["acc"])
    rbox(t + "_arm", cx - U / 4, cx + U / 4, cy - 4 * U, cy + 4 * U, 18.5 * U, 19 * U, M["alu"], R2)
    tops = []
    for s in (-1, 1):
        cyl("%s_ins%d" % (t, s), (cx, cy + s * 3.5 * U, 19 * U), (cx, cy + s * 3.5 * U, 20 * U), U / 4, M["dark"])
        tops.append(Vector((cx, cy + s * 3.5 * U, 20 * U)))
    return tops

def master(t, x, y, face_deg):
    """the 1.8 m hooded Master (stand-in): long padded coat, hood up, scarf, steel shoulder and arm plates, stripe band"""
    piv = bpy.data.objects.new(t, None); link(piv); parts = []
    for s in (-1, 1):
        parts.append(cyl("%s_leg%d" % (t, s), (s * 0.1, 0, 0.0), (s * 0.1, 0, 0.42), 0.075, M["boot"], 16))
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=24, radius1=0.30, radius2=0.21, depth=1.0)
    for v in bm.verts: v.co.y *= 0.78
    for f in bm.faces: f.smooth = True
    coat = from_bm(t + "_coat", bm, M["coat"]); coat.location = (0, 0, 0.9); parts.append(coat)
    parts.append(sphere(t + "_chest", (0, 0, 1.38), 0.235, M["coat"], 1.0, 0.75, 0.55))
    parts.append(cyl(t + "_band", (0, 0, 1.2), (0, 0, 1.27), 0.232, M["stripe"], 24))
    parts[-1].scale = (1, 0.8, 1)
    for s in (-1, 1):
        parts.append(cyl("%s_arm%d" % (t, s), (s * 0.27, 0, 1.40), (s * 0.31, -0.02, 0.86), 0.065, M["coat"], 12))
        parts.append(cyl("%s_fore%d" % (t, s), (s * 0.30, -0.015, 1.05), (s * 0.31, -0.02, 0.90), 0.078, M["steel"], 12))
        sp = sphere("%s_shoulder%d" % (t, s), (s * 0.25, 0, 1.43), 0.12, M["steel"], 1.0, 1.0, 0.5); parts.append(sp)
    parts.append(cyl(t + "_scarf", (0, 0, 1.44), (0, 0, 1.53), 0.135, M["scarf"], 20))
    parts.append(sphere(t + "_hood", (0, 0.015, 1.64), 0.155, M["coat"], 1.0, 1.12, 1.0))
    parts.append(sphere(t + "_face", (0, -0.12, 1.62), 0.085, M["face"], 1.0, 0.5, 1.15))
    for o in parts: o.parent = piv
    piv.location = (x, y, 0); piv.rotation_euler = (0, 0, math.radians(face_deg)); return piv

def cable(t, a, b):
    cyl(t, a, b, 0.012, M["dark"], 8)

# ================= build: the floor, the LAYOUT (iso / plan / third person), the LINEUP =================
def coll(name):
    c = bpy.data.collections.new(name); sc.collection.children.link(c); return c

bm = bmesh.new()
vs = [bm.verts.new(c) for c in ((-30, -70, 0), (40, -70, 0), (40, 25, 0), (-30, 25, 0))]; bm.faces.new(vs)
from_bm("Floor", bm, M["floor"])

LAY = coll("Layout"); CUR[0] = LAY
part_feeder("L_feeder", -6, 0)
for i, ox in enumerate((-4, -2, 0)): part_belt("L_belt%d" % i, ox, 0)
part_inserter("L_insA", 2, 0, 0)
part_smelter("L_smelter", 3, -1)
part_inserter("L_insB", 6, 0, 90)
part_storage("L_storage", 7, 0)
pa = part_pole("L_pole1", -1.25, 2.5); pb = part_pole("L_pole2", 4.5, 3.0)
for k in range(2): cable("L_cable%d" % k, pa[k], pb[k])
master("L_master", -2.6, -4.2, 172)
master("L_master2", 5.6, -2.2, 200)          # a second player (co-op)

LIN = coll("Lineup"); CUR[0] = LIN
LY = -40.0
part_belt("N_belt", 0, LY)
part_inserter("N_ins", 4.5, LY, 0)
part_feeder("N_feeder", 6.5, LY)
part_smelter("N_smelter", 9.5, LY)
part_storage("N_storage", 13.5, LY)
part_pole("N_pole", 16.5, LY)
master("N_master", 18.25, LY + 0.5, 0)
CUR[0] = None

# ================= Eevee, light, cameras =================
eng = [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items]
sc.render.engine = "BLENDER_EEVEE" if "BLENDER_EEVEE" in eng else "BLENDER_EEVEE_NEXT"
for k, v in (("use_raytracing", True), ("taa_render_samples", 64), ("use_shadows", True)):
    try: setattr(sc.eevee, k, v)
    except Exception: pass
sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs[0].default_value = (0.78, 0.79, 0.80, 1); bg.inputs[1].default_value = 0.85
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.2; sun.angle = math.radians(4)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(42), 0, math.radians(-38))

def cam(name, loc, target=None, lens=None, ortho=None, euler=None):
    cd = bpy.data.cameras.new(name); cd.clip_end = 300; cd.clip_start = 0.05
    if lens: cd.type, cd.lens = "PERSP", lens
    else: cd.type, cd.ortho_scale = "ORTHO", ortho
    ob = bpy.data.objects.new("Cam_" + name, cd); sc.collection.objects.link(ob); ob.location = loc
    if euler: ob.rotation_euler = Euler([math.radians(a) for a in euler])
    else:
        ob.rotation_mode = "QUATERNION"; ob.rotation_quaternion = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y")
    return ob

it = Vector((1.8, 1.0, 1.2)); el, az = math.radians(35.264), math.radians(225)
iso_loc = it + 60 * Vector((math.cos(el) * math.cos(az), math.cos(el) * math.sin(az), math.sin(el)))
ELEV = {"cx": 9.0, "cz": 2.4, "scale": 20.5, "res": (2460, 900)}
PLAN = {"cx": 1.5, "cy": 0.9, "scale": 17.0, "res": (1700, 1100)}
SH = {  # name: (camera, collection shown, resolution)
    "lineup": (cam("lineup", (-3.5, LY - 13.0, 5.2), (8.6, LY + 1.0, 1.3), lens=32), "Lineup", (1600, 1000)),
    "elev": (cam("elev", (ELEV["cx"], LY - 60, ELEV["cz"]), ortho=ELEV["scale"], euler=(90, 0, 0)), "Lineup", ELEV["res"]),
    "iso": (cam("iso", tuple(iso_loc), tuple(it), ortho=19.5), "Layout", (1600, 1000)),
    "thirdp": (cam("thirdp", (-1.2, -8.2, 2.35), (1.0, 1.2, 1.5), lens=24), "Layout", (1600, 1000)),
    "plan": (cam("plan", (PLAN["cx"], PLAN["cy"], 40), ortho=PLAN["scale"], euler=(0, 0, 0)), "Layout", PLAN["res"]),
}
bpy.ops.wm.save_as_mainfile(filepath=BLEND)
for s in SHOTS:
    ob, show, res = SH[s]
    for c in (LAY, LIN): bpy.context.view_layer.layer_collection.children[c.name].exclude = (c.name != show)
    sc.camera = ob; sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.resolution_percentage = 50 if TEST else 100
    sc.render.filepath = os.path.join(RD, TAG % s); bpy.ops.render.render(write_still=True); print("RENDERED", s)
json.dump({"U": U, "R1": R1, "R2": R2, "hole_d": HOLE_D, "pitch": PITCH, "K1": K1_D, "K2": K2_D, "label_h": LABEL_H, "type": TYPE,
           "gap": GAP, "work": WORK, "label_z": LABEL_Z, "ctrl_z": CTRL_Z, "elev": ELEV, "plan": PLAN, "LY": LY},
          open(CAMJ, "w"), indent=1)
print("DONE")
