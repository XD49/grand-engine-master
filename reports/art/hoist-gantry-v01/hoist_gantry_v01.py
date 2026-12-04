"""Hoist + Gantry production models v01 (hand-built in Blender; no AI 3D, no credits). Belt levels option D (director pick 12-04).
Systems' locked numbers: Gantry deck underside 2.2 m (Master 1.8 m + 0.4 m clear), slat top 2.42, truss top 2.66, spans 1-5 tiles from a
tiling 1-tile span piece + end caps; Hoist = 1-tile bucket lift, head top 2.94, a Turntable drops into its ground-side hopper at the tile centre.
Style = belt pieces v02 (forged grey bolted steel, riveted) + the PS2 look: 128 px textures at 128 px/m, point-filtered, flat-shaded. No glow.
Hazard stripes on the Hoist mouths = OPTION parts only (hidden by default, shown on their own stills).
Pieces (each one mesh, origin at its tile centre / tile edge, scale 1, box-projected UVs, Wall layer property):
  Gantry_Span     1 m module, x -0.5..0.5; modules butt-join (two half joint plates make one bolted plate)
  Gantry_EndCap   at a span end, sits in the 0.08 m between the tile edge and the Hoist head face (local x -0.08..0, Hoist at -x)
  Hoist_Body      tower + boot + head box (mouth on +x at slat top), Hoist_Wheel (head + boot sprockets), Hoist_Bucket (16 on the chain)
  Hoist_Hopper    ground-side intake (up Hoist, -x); Hoist_Chute = ground-side outlet (down Hoist, -x); same body both ways
Run: blender.exe -b --factory-startup --python reports/art/hoist-gantry-v01/hoist_gantry_v01.py -- [quick]
Writes (refuses to overwrite): PH_HoistGantry_v01.blend, frames_tt_v01/, frames_scene_v01/, frames_hoist_v01/, stills, meta_v01.json, export_v01/*.fbx
"""
import bpy, bmesh, os, sys, math, time, random, json
from mathutils import Vector, Matrix
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
QUICK = "quick" in ARGS
SUF = ("quick_" if QUICK else "") + "v01"
P = lambda n: os.path.join(HERE, n)
BLEND = P("PH_HoistGantry_%s.blend" % SUF); FTT, FSC, FHO, EXP = P("frames_tt_" + SUF), P("frames_scene_" + SUF), P("frames_hoist_" + SUF), P("export_" + SUF)
META = P("meta_%s.json" % SUF)
if any(os.path.exists(p) for p in (BLEND, FTT, FSC, FHO, EXP, META)): sys.exit("exists: never overwrite, bump the version")
for d in (FTT, FSC, FHO, EXP): os.makedirs(d)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
rnd = random.Random(11)

# ---------------- numbers (Systems / belt levels v02 meta) ----------------
CLEAR, PLATE, SLAT_TOP, TOPC, HEAD_TOP = 2.2, 2.30, 2.42, 2.66, 2.94
MASTER_H = 1.8
ZB, ZT, R, CXC = 0.34, 2.55, 0.12, 0.24          # bucket chain: boot / head sprocket centres, sprocket radius, chain column x (legs at y = +-R)
NB = 16; LEG = ZT - ZB; CH = 2 * LEG + 2 * math.pi * R; PITCH = CH / NB; BPS = 2.0; VCH = PITCH * BPS   # 2 buckets a second (= v02 blockout)
V = 1.0; LOOP = 8.0; GFPS = 15; NF = int(LOOP * GFPS)                                                   # belt 1 m/s; 8 s loop = 1 chain turn
assert abs(LOOP * VCH - CH) < 1e-6

# ---------------- materials: 128 px textures, point-filtered, tinted to the belt v02 palette ----------------
STEEL, STEEL_D, STEEL_L, BOLT, RECESS = "#6F716F", "#5A5C5B", "#858783", "#525453", "#4F5150"
ORE = "#E6A66C"
HAM = os.path.join(REPO, "ArtSource", "_RelicV8", "tex", "hammered_albedo.png")
GUN = os.path.join(REPO, "ArtSource", "_RelicV8", "tex", "gunmetal_albedo.png")
ROCK = os.path.join(REPO, "ArtSource", "Concept", "T19_Calib", "tex", "v17", "P_rock_albedo.png")
def lin(h): return [(int(h[i:i + 2], 16) / 255) ** 2.2 for i in (1, 3, 5)]
IM = {}
def img(path):
    if path not in IM:
        im = bpy.data.images.load(path); px = list(im.pixels); n = len(px) // 4
        avg = [sum(px[c::4]) / n for c in range(3)]
        IM[path] = (im, [max(1e-4, a) ** 2.2 if path != "_stripe" else a for a in avg])
    return IM[path]
def stripe_img():   # 128 px, 45 deg yellow/black bands 8 px (0.0625 m at 128 px/m), tiles seamlessly
    path = os.path.join(EXP, "tex_stripe_v01.png"); im = bpy.data.images.new("tex_stripe_v01", 128, 128); px = []
    y, k = [c ** (1 / 2.2) for c in lin("#F2B226")], [c ** (1 / 2.2) for c in lin("#1C1C1C")]
    for j in range(128):
        for i in range(128): px += (y if ((i + j) // 8) % 2 else k) + [1.0]
    im.pixels = px; im.filepath_raw = path; im.file_format = "PNG"; im.save(); return path
MAT = {}
def tmat(key, hexc, tex, metal, rough):
    im, avg = img(tex); m = bpy.data.materials.new("M_HG_" + key); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
    ti = nt.nodes.new("ShaderNodeTexImage"); ti.image = im; ti.interpolation = "Closest"
    vm = nt.nodes.new("ShaderNodeVectorMath"); vm.operation = "MULTIPLY"
    vm.inputs[1].default_value = [c / a for c, a in zip(lin(hexc), avg)] if hexc else (1, 1, 1)
    nt.links.new(ti.outputs["Color"], vm.inputs[0])
    if hexc and tex != ROCK:   # steel: keep only a faint pixel grain so it reads as flat painted steel like belt v02
        mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = "RGBA"; ins = [i for i in mx.inputs if i.type == "RGBA"]
        mx.inputs[0].default_value = 0.3; ins[0].default_value = lin(hexc) + [1]; nt.links.new(vm.outputs[0], ins[1])
        nt.links.new([o for o in mx.outputs if o.type == "RGBA"][0], b.inputs["Base Color"])
    else: nt.links.new(vm.outputs[0], b.inputs["Base Color"])
    b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    m.diffuse_color = (lin(hexc) if hexc else [0.8, 0.6, 0.1]) + [1]; MAT[key] = m
tmat("steel", STEEL, HAM, 0.55, 0.6); tmat("dark", STEEL_D, HAM, 0.55, 0.62); tmat("light", STEEL_L, HAM, 0.55, 0.55)
tmat("bolt", BOLT, HAM, 0.7, 0.45); tmat("recess", RECESS, HAM, 0.5, 0.7); tmat("gun", STEEL_L, GUN, 0.6, 0.45)
tmat("ore", ORE, ROCK, 0.1, 0.8)
SP = stripe_img(); IM["_stripe"] = (bpy.data.images["tex_stripe_v01"], [1, 1, 1]); tmat("stripe", None, "_stripe", 0.2, 0.6)

# ---------------- mesh builder: everything for one piece goes into one bmesh ----------------
def Tr(c): return Matrix.Translation(Vector(c))
def Dg(x, y, z): return Matrix.Diagonal((x, y, z, 1.0))
class MB:
    def __init__(s): s.bm = bmesh.new(); s.mats = []
    def _m(s, verts, key):
        if key not in s.mats: s.mats.append(key)
        i = s.mats.index(key)
        for f in {f for v in verts for f in v.link_faces}: f.material_index = i
    def box(s, lo, hi, key):
        d = [hi[i] - lo[i] for i in range(3)]; c = [(hi[i] + lo[i]) / 2 for i in range(3)]
        r = bmesh.ops.create_cube(s.bm, size=1.0, matrix=Tr(c) @ Dg(*d)); s._m(r["verts"], key)
    def strut(s, p0, p1, sz, key):
        """box from p0 to p1; sz = (size across, horizontal; size across, in the vertical plane through the bar)"""
        p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
        Rm = d.normalized().to_track_quat("Z", "Y").to_matrix().to_4x4()
        r = bmesh.ops.create_cube(s.bm, size=1.0, matrix=Tr((p0 + p1) / 2) @ Rm @ Dg(sz[0], sz[1], d.length)); s._m(r["verts"], key)
    def cyl(s, c, r, h, key, axis="Z", n=8, r2=None):
        Rm = {"Z": Matrix(), "X": Matrix.Rotation(math.pi / 2, 4, "Y"), "Y": Matrix.Rotation(math.pi / 2, 4, "X")}[axis]
        o = bmesh.ops.create_cone(s.bm, cap_ends=True, cap_tris=False, segments=n, radius1=r, radius2=r if r2 is None else r2, depth=h, matrix=Tr(c) @ Rm)
        s._m(o["verts"], key)
    def prism(s, prof, a0, a1, key, axis="Y"):
        """a convex profile extruded between a0 and a1 along axis; prof in (x, z) for axis Y, in (y, z) for axis X"""
        def P3(p, a): return (p[0], a, p[1]) if axis == "Y" else (a, p[0], p[1])
        A = [s.bm.verts.new(P3(p, a0)) for p in prof]; B = [s.bm.verts.new(P3(p, a1)) for p in prof]; n = len(prof)
        s.bm.faces.new(A[::-1]); s.bm.faces.new(B)
        for i in range(n): s.bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i]))
        s._m(A + B, key)
    def frustum(s, top, bot, th, key, rim_key=None):
        """hollow open-top funnel: top / bot = (x0, x1, y0, y1, z); wall thickness th"""
        def ring(r, e): x0, x1, y0, y1, z = r; return [(x0 - e, y0 - e, z), (x1 + e, y0 - e, z), (x1 + e, y1 + e, z), (x0 - e, y1 + e, z)]
        Ot = [s.bm.verts.new(p) for p in ring(top, th)]; It = [s.bm.verts.new(p) for p in ring(top, 0)]
        Ob = [s.bm.verts.new(p) for p in ring(bot, th)]; Ib = [s.bm.verts.new(p) for p in ring(bot, 0)]
        for i in range(4):
            j = (i + 1) % 4
            s.bm.faces.new((Ob[i], Ob[j], Ot[j], Ot[i])); s.bm.faces.new((Ib[j], Ib[i], It[i], It[j]))
            s.bm.faces.new((Ot[i], Ot[j], It[j], It[i])); s.bm.faces.new((Ib[i], Ib[j], Ob[j], Ob[i]))
        s._m(Ot + It + Ob + Ib, key)
    def studs(s, pts, sz=0.04, key="bolt"):
        for p in pts:
            r = bmesh.ops.create_cube(s.bm, size=sz, matrix=Tr(p)); s._m(r["verts"], key)
    def lump(s, c, r, key="ore"):
        o = bmesh.ops.create_icosphere(s.bm, subdivisions=1 if r > 0.075 else 0, radius=r,
                                       matrix=Tr(c) @ Dg(rnd.uniform(0.85, 1.15), rnd.uniform(0.85, 1.15), rnd.uniform(0.65, 0.85)))
        s._m(o["verts"], key)
    def obj(s, name, coll=None, wall=True):
        bm = s.bm; bm.normal_update(); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bm.normal_update()
        uv = bm.loops.layers.uv.new("UVMap")
        for f in bm.faces:   # box projection, 1 UV unit = 1 m = one 128 px tile -> 128 px/m
            n = f.normal; a = max(range(3), key=lambda i: abs(n[i]))
            for l in f.loops:
                c = l.vert.co; l[uv].uv = (c.y, c.z) if a == 0 else ((c.x, c.z) if a == 1 else (c.x, c.y))
        me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
        for k in s.mats: me.materials.append(MAT[k])
        for p in me.polygons: p.use_smooth = False
        o = bpy.data.objects.new(name, me); (coll or sc.collection).objects.link(o)
        if wall: o["layer"] = "Wall"
        return o
def tris(me): return sum(len(p.vertices) - 2 for p in me.polygons)
def inst(name, src, M, coll=None, hide=False):
    o = bpy.data.objects.new(name, src.data); (coll or sc.collection).objects.link(o); o.matrix_world = M
    for k in src.keys(): o[k] = src[k]
    o.hide_render = hide; return o
WALLC = bpy.data.collections.new("Wall_layer"); sc.collection.children.link(WALLC)
LIB = bpy.data.collections.new("Pieces_library"); sc.collection.children.link(LIB); LIB.hide_render = True

# ================= GANTRY SPAN: one 1 m module, Warren side trusses, the belt rides on its deck plate =================
def span(mb):
    for s in (-1, 1):
        yy = s * 0.45; f0, f1 = sorted((yy + s * 0.04, yy + s * 0.052))
        mb.box((-0.5, yy - 0.04, CLEAR + 0.012), (0.5, yy + 0.04, CLEAR + 0.08), "dark")         # bottom chord
        mb.box((-0.5, yy - 0.05, CLEAR), (0.5, yy + 0.05, CLEAR + 0.012), "light")               # its flange
        mb.box((-0.5, yy - 0.04, TOPC - 0.08), (0.5, yy + 0.04, TOPC - 0.012), "dark")          # top chord
        mb.box((-0.5, yy - 0.05, TOPC - 0.012), (0.5, yy + 0.05, TOPC), "light")                 # its flange (cap)
        mb.strut((-0.46, yy, CLEAR + 0.08), (0.0, yy, TOPC - 0.08), (0.03, 0.05), "steel")      # Warren V: tiled modules give the W
        mb.strut((0.0, yy, TOPC - 0.08), (0.46, yy, CLEAR + 0.08), (0.03, 0.05), "steel")
        mb.box((-0.02, yy - 0.015, CLEAR + 0.08), (0.02, yy + 0.015, TOPC - 0.08), "steel")     # centre vertical
        mb.box((-0.1, f0, TOPC - 0.21), (0.1, f1, TOPC - 0.03), "light")                         # gusset at the apex
        pts = [(x, yy + s * 0.062, z) for x in (-0.06, 0.06) for z in (TOPC - 0.17, TOPC - 0.07)]
        for e in (-1, 1):                                                                        # half joint plates: two modules = one bolted plate
            xa, xb = sorted((e * 0.5, e * 0.39)); mb.box((xa, f0, CLEAR + 0.015), (xb, f1, CLEAR + 0.21), "light")
            pts += [(e * 0.445, yy + s * 0.062, z) for z in (CLEAR + 0.06, CLEAR + 0.16)]
            pts += [(e * 0.25, yy + s * 0.05, CLEAR + 0.045)]                                     # crossbeam bolts
        mb.studs(pts, 0.035)
    for x in (-0.25, 0.25): mb.box((x - 0.03, -0.41, CLEAR), (x + 0.03, 0.41, PLATE - 0.02), "dark")
    for e in (-1, 1): xa, xb = sorted((e * 0.5, e * 0.47)); mb.box((xa, -0.41, CLEAR), (xb, 0.41, PLATE - 0.02), "dark")
    mb.box((-0.5, -0.41, PLATE - 0.02), (0.5, 0.41, PLATE), "steel")                              # deck plate (belt sits on it)
    mb.strut((-0.44, -0.36, CLEAR + 0.03), (0.44, 0.36, CLEAR + 0.03), (0.05, 0.012), "steel")     # plan brace strap
def endcap(mb):
    for s in (-1, 1):
        yy = s * 0.45; f0, f1 = sorted((yy + s * 0.04, yy + s * 0.052))
        mb.box((-0.08, yy - 0.04, CLEAR), (0.0, yy + 0.04, TOPC - 0.012), "dark")               # end post closes the last Warren panel
        mb.box((-0.08, yy - 0.05, TOPC - 0.012), (0.0, yy + 0.05, TOPC), "light")
        mb.box((-0.08, f0, CLEAR + 0.015), (0.0, f1, TOPC - 0.03), "light")                      # end joint plate (meets the span's half plate)
        mb.prism([(-0.08, CLEAR), (0.0, CLEAR), (-0.08, CLEAR - 0.26)], yy - 0.012, yy + 0.012, "steel")   # knee onto the Hoist (inside the Hoist tile)
        mb.box((-0.08, yy - 0.06, CLEAR - 0.04), (-0.01, yy + 0.06, CLEAR), "light")              # bearing shoe on the Hoist head
        mb.studs([(-0.04, yy + s * 0.062, z) for z in (CLEAR + 0.08, CLEAR + 0.23, CLEAR + 0.38)] +
                 [(-0.03, yy + s * 0.02, CLEAR - 0.07), (-0.065, yy + s * 0.02, CLEAR - 0.17)], 0.035)
    mb.box((-0.07, -0.41, CLEAR), (-0.01, 0.41, PLATE - 0.02), "dark")                           # end tie
    mb.box((-0.08, -0.41, PLATE - 0.02), (0.0, 0.41, PLATE), "steel")                             # transfer plate to the Hoist mouth

# ================= HOIST: 1-tile bucket lift. Mouth on +x at slat top; ground side (hopper or chute) on -x =================
ZS = [0.08, 0.58, 0.92, 1.34, 1.77, CLEAR]   # lattice bays; -x face bays 1-2 open: the hopper and the Turntable tong window (z 0.92-1.34)
def lattice(mb, h=0.4):
    cs = ((-h, -h), (h, -h), (h, h), (-h, h)); pts = []
    for (x, y) in cs: mb.box((x - 0.035, y - 0.035, ZS[0]), (x + 0.035, y + 0.035, ZS[-1]), "dark")
    for i, z in enumerate(ZS):
        for k in range(4):
            a, b = cs[k], cs[(k + 1) % 4]
            if i > 0 and not (k == 3 and i == 2):
                lo = (min(a[0], b[0]) - 0.02, min(a[1], b[1]) - 0.02, z - 0.04); hi = (max(a[0], b[0]) + 0.02, max(a[1], b[1]) + 0.02, z)
                mb.box(lo, hi, "steel")
            if i < len(ZS) - 1 and not (k == 3 and i in (1, 2)):
                zz = ZS[i + 1]; (p, q) = (a, b) if (i + k) % 2 == 0 else (b, a)
                mb.strut((p[0], p[1], z), (q[0], q[1], zz - 0.04), (0.02, 0.045), "steel")
            pts.append((a[0] * 1.1, a[1] * 1.1, z - 0.02))
    mb.studs(pts, 0.045)
def hoist(mb, body=True, front=True):
    if front:   # the -y panels (split out so the sheet can show a cut-away)
        mb.box((-0.38, -0.42, CLEAR), (0.38, -0.38, 2.84), "steel")                                                   # head front
        mb.studs([(x, -0.432, z) for x in (-0.3, -0.15, 0.0, 0.15, 0.3) for z in (CLEAR + 0.06, 2.78)], 0.035)
        mb.box((-0.04, -0.3, 0.08), (0.38, -0.26, 0.55), "steel")                                                      # boot front
        mb.box((0.02, -0.315, 0.16), (0.3, -0.3, 0.46), "light")                                                       # boot inspection door
        mb.studs([(x, -0.322, z) for x in (0.05, 0.27) for z in (0.19, 0.43)], 0.03); mb.box((0.12, -0.34, 0.29), (0.2, -0.315, 0.33), "dark")
    if not body: return
    mb.box((-0.45, -0.45, 0.0), (0.45, 0.45, 0.08), "dark")                                                           # base plate
    mb.studs([(x, y, 0.1) for x in (-0.36, 0.36) for y in (-0.36, 0.36)], 0.06)
    lattice(mb)
    # boot (closed; sprocket at ZB inside)
    mb.box((-0.08, -0.3, 0.08), (-0.04, 0.3, 0.55), "steel"); mb.box((0.38, -0.3, 0.08), (0.42, 0.3, 0.55), "steel")
    mb.box((-0.04, 0.26, 0.08), (0.38, 0.3, 0.55), "steel")
    for (x, y) in ((-0.08, -0.3), (-0.08, 0.3), (0.42, -0.3), (0.42, 0.3)): mb.box((x - 0.03, y - 0.03, 0.08), (x + 0.03, y + 0.03, 0.58), "dark")
    for (lo, hi) in (((-0.1, 0.28, 0.55), (0.44, 0.32, 0.58)), ((-0.1, -0.32, 0.55), (0.44, -0.28, 0.58)), ((-0.1, -0.28, 0.55), (-0.06, 0.28, 0.58)), ((0.4, -0.28, 0.55), (0.44, 0.28, 0.58))):
        mb.box(lo, hi, "dark")                                                                                         # boot top flange
    mb.cyl((0.445, 0, ZB), 0.06, 0.05, "gun", axis="X", n=8)                                                           # boot bearing
    mb.studs([(0.425, y, z) for y in (-0.2, 0.2) for z in (0.2, 0.45)], 0.03)
    # chain column: guides + chain strands (the buckets ride these)
    for x in (CXC - 0.135, CXC + 0.135):
        for y in (-R, R):
            mb.box((x - 0.012, y - 0.025, 0.58), (x + 0.012, y + 0.025, CLEAR), "dark")
            mb.box((x - 0.006 + (0.012 if x < CXC else -0.012), y - 0.01, ZB), (x + 0.006 + (0.012 if x < CXC else -0.012), y + 0.01, ZT), "gun")
    # head box: closed; mouth on +x at the slat top; the drive on -x
    mb.box((-0.42, -0.42, CLEAR), (-0.38, 0.42, 2.84), "steel")
    mb.box((-0.38, 0.38, CLEAR), (0.38, 0.42, 2.84), "steel")
    mb.box((0.38, -0.42, CLEAR), (0.42, 0.42, 2.40), "steel"); mb.box((0.38, -0.42, 2.62), (0.42, 0.42, 2.84), "steel")
    for s in (-1, 1): mb.box((0.38, min(s * 0.36, s * 0.42), 2.40), (0.42, max(s * 0.36, s * 0.42), 2.62), "steel")
    mb.box((0.42, -0.4, 2.62), (0.45, 0.4, 2.68), "dark")                                                             # mouth frame
    for s in (-1, 1): mb.box((0.42, min(s * 0.36, s * 0.4), 2.36), (0.45, max(s * 0.36, s * 0.4), 2.62), "dark")
    mb.box((0.38, -0.36, 2.36), (0.45, 0.36, 2.40), "light")                                                          # mouth lip (pinch point)
    mb.box((0.12, -0.40, 2.37), (0.38, -0.28, 2.40), "recess")                                                        # throat floor beside the chain (ore exits here)
    for (lo, hi) in (((-0.38, -0.38, CLEAR), (0.08, 0.38, CLEAR + 0.04)), ((0.08, 0.28, CLEAR), (0.38, 0.38, CLEAR + 0.04)), ((0.08, -0.28, CLEAR), (0.38, -0.38, CLEAR + 0.04))):
        mb.box((min(lo[0], hi[0]), min(lo[1], hi[1]), lo[2]), (max(lo[0], hi[0]), max(lo[1], hi[1]), hi[2]), "dark")  # head floor (chain slot open)
    mb.box((-0.42, -0.42, 2.84), (0.42, 0.42, 2.88), "dark")                                                          # roof
    mb.box((-0.45, -0.45, 2.88), (0.45, 0.45, 2.91), "steel"); mb.box((-0.3, -0.3, 2.91), (0.3, 0.3, HEAD_TOP), "dark")   # hood, top 2.94
    for (x, y) in ((-0.42, -0.42), (-0.42, 0.42), (0.42, -0.42), (0.42, 0.42)): mb.box((x - 0.03, y - 0.03, CLEAR), (x + 0.03, y + 0.03, 2.88), "dark")
    pts = []
    for z in (CLEAR + 0.06, 2.78):
        pts += [(-0.432, y, z) for y in (-0.3, -0.15, 0.0, 0.15, 0.3)] + [(x, 0.432, z) for x in (-0.3, -0.15, 0.0, 0.15, 0.3)]
    pts += [(0.452, y, 2.65) for y in (-0.3, -0.1, 0.1, 0.3)]
    mb.studs(pts, 0.035)
    mb.cyl((-0.45, 0, ZT), 0.17, 0.05, "steel", axis="X", n=12); mb.cyl((-0.48, 0, ZT), 0.06, 0.03, "gun", axis="X", n=8)   # drive gear cover on the axle end
    mb.studs([(-0.48, 0.13 * math.cos(a), ZT + 0.13 * math.sin(a)) for a in [k * math.pi / 3 for k in range(6)]], 0.03)
    mb.box((-0.5, -0.12, 2.26), (-0.42, 0.12, 2.36), "dark")                                                          # drive box under it
def wheel(mb):
    mb.cyl((0, 0, 0), 0.03, 0.34, "gun", axis="X", n=8)
    for x in (-0.123, 0.123):
        mb.cyl((x, 0, 0), R, 0.02, "dark", axis="X", n=10); mb.cyl((x, 0, 0), 0.05, 0.04, "light", axis="X", n=8)
def bucket(mb):   # mount at the origin (on the chain), body outward +y, opening +z, 0.24 wide in x
    mb.box((-0.12, 0.0, -0.06), (0.12, 0.012, 0.06), "dark")
    for x in (-0.12, 0.12): mb.prism([(0.0, -0.06), (0.0, 0.06), (0.145, 0.045), (0.1, -0.06)], x - 0.006, x + 0.006, "steel", axis="X")
    mb.box((-0.12, 0.006, -0.066), (0.12, 0.1, -0.054), "steel")
    mb.strut((0, 0.1, -0.06), (0, 0.145, 0.045), (0.24, 0.012), "light")
    mb.studs([(x, -0.006, 0.0) for x in (-0.07, 0.07)], 0.03)
def bucket_ore(mb):
    for p in ((-0.06, 0.07, 0.03), (0.05, 0.075, 0.035), (0.0, 0.06, 0.06)): mb.lump(p, 0.05)
def hopper(mb):   # ground-side intake on -x; the Turntable drops at the tile centre (x 0) from z ~0.9
    mb.frustum((-0.42, 0.06, -0.3, 0.3, 0.92), (-0.04, 0.08, -0.12, 0.12, 0.58), 0.025, "steel")
    mb.box((-0.46, -0.33, 0.92), (0.09, -0.29, 0.95), "light"); mb.box((-0.46, 0.29, 0.92), (0.09, 0.33, 0.95), "light")
    mb.box((-0.46, -0.29, 0.92), (-0.42, 0.29, 0.95), "light"); mb.box((0.05, -0.29, 0.92), (0.09, 0.29, 0.95), "light")   # hopper lip
    for s in (-1, 1):
        mb.strut((-0.4, s * 0.4, 0.62), (-0.3, s * 0.24, 0.86), (0.02, 0.04), "dark")
        mb.box((-0.43, min(s * 0.33, s * 0.37), 0.86), (-0.37, max(s * 0.33, s * 0.37), 0.95), "dark")                 # brackets to the posts
    mb.studs([(x, y, 0.965) for x in (-0.36, -0.18, 0.0) for y in (-0.31, 0.31)], 0.03)
def chute(mb):    # ground-side outlet on -x onto a ground belt (slat top 0.12)
    mb.strut((-0.06, 0, 0.32), (-0.5, 0, 0.18), (0.56, 0.02), "steel")
    for s in (-1, 1):
        mb.strut((-0.06, s * 0.28, 0.38), (-0.5, s * 0.28, 0.24), (0.02, 0.12), "dark")
        mb.strut((-0.4, s * 0.2, 0.0), (-0.4, s * 0.2, 0.2), (0.04, 0.04), "dark")
    mb.box((-0.12, -0.3, 0.24), (-0.08, 0.3, 0.46), "light")                                                          # boot outlet frame
    mb.studs([(-0.13, y, z) for y in (-0.24, 0.24) for z in (0.28, 0.42)], 0.03)
def stripes_hopper(mb):
    for (lo, hi) in (((-0.465, -0.335, 0.95), (0.095, -0.285, 0.958)), ((-0.465, 0.285, 0.95), (0.095, 0.335, 0.958)),
                     ((-0.465, -0.285, 0.95), (-0.415, 0.285, 0.958)), ((0.045, -0.285, 0.95), (0.095, 0.285, 0.958))):
        mb.box(lo, hi, "stripe")
def stripes_mouth(mb): mb.box((0.45, -0.36, 2.36), (0.456, 0.36, 2.40), "stripe"); mb.box((0.42, -0.36, 2.40), (0.45, 0.36, 2.405), "stripe")
def stripes_chute(mb): mb.strut((-0.44, 0, 0.21), (-0.5, 0, 0.186), (0.56, 0.026), "stripe")

def build(fn, name, **k):
    mb = MB(); fn(mb, **k) if k else fn(mb); o = mb.obj(name, LIB); return o
SRC = {"span": build(span, "Gantry_Span"), "endcap": build(endcap, "Gantry_EndCap"),
       "hoist": build(hoist, "Hoist_Body"), "hoist_nofront": build(hoist, "Hoist_Body_cut", front=False),
       "hoist_front": build(hoist, "Hoist_Front_cut", body=False),
       "wheel": build(wheel, "Hoist_Wheel"), "bucket": build(bucket, "Hoist_Bucket"), "bucket_ore": build(bucket_ore, "Hoist_BucketOre"),
       "hopper": build(hopper, "Hoist_Hopper"), "chute": build(chute, "Hoist_Chute"),
       "st_hopper": build(stripes_hopper, "Hoist_StripeOpt_Hopper"), "st_mouth": build(stripes_mouth, "Hoist_StripeOpt_Mouth"),
       "st_chute": build(stripes_chute, "Hoist_StripeOpt_Chute")}
SRC["bucket_ore"]["layer"] = "Default"   # ore stays solid (not on the Wall layer)

# ---------------- scene helpers (belt v02 style) ----------------
def mbox(name, lo, hi, key, coll=None):
    mb = MB(); mb.box(lo, hi, key); return mb.obj(name, coll, wall=False)
GROUND_M = bpy.data.materials.new("M_Ground"); GROUND_M.use_nodes = True
nt = GROUND_M.node_tree; b = nt.nodes["Principled BSDF"]
g = nt.nodes.new("ShaderNodeNewGeometry"); dv = nt.nodes.new("ShaderNodeVectorMath"); dv.operation = "DISTANCE"; dv.inputs[1].default_value = (3.0, 0.0, 0.0)
nt.links.new(g.outputs["Position"], dv.inputs[0])
nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 0.35; nt.links.new(g.outputs["Position"], nz.inputs["Vector"])
nm = nt.nodes.new("ShaderNodeMath"); nm.operation = "MULTIPLY_ADD"; nm.inputs[1].default_value = 4.0; nm.inputs[2].default_value = -2.0; nt.links.new(nz.outputs["Fac"], nm.inputs[0])
ad = nt.nodes.new("ShaderNodeMath"); ad.operation = "ADD"; nt.links.new(dv.outputs["Value"], ad.inputs[0]); nt.links.new(nm.outputs[0], ad.inputs[1])
mr = nt.nodes.new("ShaderNodeMapRange"); mr.inputs["From Min"].default_value = 7.0; mr.inputs["From Max"].default_value = 13.0; nt.links.new(ad.outputs[0], mr.inputs["Value"])
cr = nt.nodes.new("ShaderNodeValToRGB"); el = cr.color_ramp.elements
el[0].position = 0.0; el[0].color = lin("#4A3C31") + [1]; el[1].position = 1.0; el[1].color = lin("#D6DCE2") + [1]
e2 = el.new(0.3); e2.color = lin("#5E5853") + [1]; e3 = el.new(0.5); e3.color = lin("#77736F") + [1]; e4 = el.new(0.68); e4.color = lin("#B9C1C9") + [1]
nt.links.new(mr.outputs["Result"], cr.inputs[0]); nt.links.new(cr.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 0.85
bpy.ops.mesh.primitive_plane_add(size=120, location=(3, 0, 0)); GROUND = bpy.context.object; GROUND.name = "Ground"; GROUND.data.materials.append(GROUND_M)
GRID = []
for k in range(-3, 9): GRID.append(mbox("Grid", (k + 0.5 - 0.008, -3.5, 0), (k + 0.5 + 0.008, 3.5, 0.004), "recess"))
for k in range(-3, 4): GRID.append(mbox("Grid", (-3.5, k + 0.5 - 0.008, 0), (8.5, k + 0.5 + 0.008, 0.004), "recess"))
DECOR = []
for (x, y, h, r) in ((16, 10, 9, 2.4), (6, 16, 12, 3.0), (-8, 13, 10, 2.6), (-14, 2, 9, 2.4), (20, -2, 11, 2.6)):
    mb = MB(); mb.cyl((x, y, h / 2), r, h, "recess", n=7, r2=0.25); mb.cyl((x, y, 0.4), r * 1.25, 0.8, "light", n=7, r2=r * 0.9); DECOR.append(mb.obj("Spire", wall=False))

# ---------------- the 3-tile Gantry scene: up Hoist (tile 0) - span tiles 1..3 - down Hoist (tile 4) - ground belt out (tiles 5..7) ----------------
def Rz(a): return Matrix.Rotation(a, 4, "Z")
class HoistInst:
    def __init__(s, name, M, kind, ph, coll, orec=None):
        s.M, s.kind, s.ph = M, kind, ph; s.o = [inst(name + "_Body", SRC["hoist_nofront"], M, coll), inst(name + "_Front", SRC["hoist_front"], M, coll)]
        s.wh = [inst(name + "_WheelHead", SRC["wheel"], M @ Tr((CXC, 0, ZT)), coll), inst(name + "_WheelBoot", SRC["wheel"], M @ Tr((CXC, 0, ZB)), coll)]
        s.side = inst(name + ("_Hopper" if kind == "up" else "_Chute"), SRC["hopper" if kind == "up" else "chute"], M, coll)
        s.st = [inst(name + "_StripeMouth", SRC["st_mouth"], M, coll, hide=True), inst(name + "_StripeSide", SRC["st_hopper" if kind == "up" else "st_chute"], M, coll, hide=True)]
        s.bk = [(inst(name + "_Bucket%02d" % i, SRC["bucket"], M, coll), inst(name + "_BucketOre%02d" % i, SRC["bucket_ore"], M, orec or coll)) for i in range(NB)]
    def pose(s, t):
        for w, z in zip(s.wh, (ZT, ZB)): w.matrix_world = s.M @ Tr((CXC, 0, z)) @ Matrix.Rotation(VCH * t / R, 4, "X")
        for i, (b, o) in enumerate(s.bk):
            u = (i * PITCH + VCH * t + s.ph) % CH; (y, z), (ny, nz) = chain(u)
            Mb = s.M @ Tr((CXC, y, z)) @ Matrix.Rotation(math.atan2(nz, ny), 4, "X")
            if s.kind == "down": Mb = Mb @ Matrix.Rotation(math.pi, 4, "Y")      # down Hoist: buckets mounted the other way (open up on the falling leg)
            b.matrix_world = Mb; o.matrix_world = Mb; o.hide_render = not loaded(s.kind, u)
def chain(u):
    """the chain loop in the y-z plane: rising leg at y +R, over the head sprocket to y -R, falling leg, round the boot sprocket"""
    u %= CH
    if u < LEG: return (R, ZB + u), (1, 0)
    u -= LEG
    if u < math.pi * R: a = u / R; return (R * math.cos(a), ZT + R * math.sin(a)), (math.cos(a), math.sin(a))
    u -= math.pi * R
    if u < LEG: return (-R, ZT - u), (-1, 0)
    u -= LEG; a = math.pi + u / R; return (R * math.cos(a), ZB + R * math.sin(a)), (math.cos(a), math.sin(a))
U_DUMP = LEG + 0.75 * math.pi * R                  # up: bucket tips at 135 deg over the head sprocket, ore pours to -y onto the throat floor
U_PICK = 2 * LEG + math.pi * R + 0.6 * math.pi * R  # up: filled in the boot
U_FILL = LEG + math.pi * R + (ZT - 2.36)            # down: filled from the throat as it starts down the falling leg
U_BDUMP = 2 * LEG + math.pi * R + 0.4 * math.pi * R # down: tips in the boot; the boot floor runs the ore out of the -x chute
def loaded(kind, u):
    return (u >= U_PICK or u <= U_DUMP) if kind == "up" else (U_FILL <= u <= U_BDUMP)
SCN = bpy.data.collections.new("Scene_3tile"); sc.collection.children.link(SCN)
MU, MD = Matrix(), Tr((4, 0, 0)) @ Rz(math.pi)
def lp(M, p): return M @ Vector(p)
PHU = 0.0; PHI_A = ((U_DUMP - PHU) / VCH) % (1 / BPS)
SEG_A = [(0.15, (0.24, -0.14, 2.69), (0.24, -0.33, 2.44), MU), (0.25, None, (0.5, -0.33, 2.43), MU), (0.25, None, (0.75, -0.05, 2.42), MU)]
A_BELT = 2.5                                        # world x 0.75 -> 3.25 at 1 m/s on the Gantry belt
SEG_A2 = [(0.25, (0.75, 0.05, 2.42), (0.5, -0.33, 2.43), MD), (0.25, None, (0.24, -0.33, 2.42), MD), (0.1, None, (0.24, -0.2, 2.36), MD)]
A_END = sum(d for d, *_ in SEG_A) + A_BELT + sum(d for d, *_ in SEG_A2)
PHD = (U_FILL - VCH * (PHI_A + A_END)) % PITCH      # the down chain is phased so a bucket is under the throat as each ore arrives
PHI_B = ((U_BDUMP - PHD) / VCH) % (1 / BPS)
HU = HoistInst("HoistUp", MU, "up", PHU, WALLC, SCN); HD = HoistInst("HoistDown", MD, "down", PHD, WALLC, SCN)
SPANS = [inst("Gantry_Span_%d" % k, SRC["span"], Tr((k, 0, 0)), WALLC) for k in (1, 2, 3)]
CAPS = [inst("Gantry_EndCap_A", SRC["endcap"], Tr((0.5, 0, 0)), WALLC), inst("Gantry_EndCap_B", SRC["endcap"], Tr((3.5, 0, 0)) @ Rz(math.pi), WALLC)]
# belts (belt pieces v02 build: channel, ankle-high rails, slats, rollers at the ends; 0.8 m wide, 1 m/s)
SLATS = []
def belt(name, x0, x1, zt, feet):
    mb = MB()
    for s in (-1, 1):
        mb.box((x0, s * 0.4 - 0.045, zt - 0.11), (x1, s * 0.4 + 0.045, zt - 0.01), "dark")
        mb.box((x0, s * 0.42 - 0.02, zt), (x1, s * 0.42 + 0.02, zt + 0.09), "steel")
        mb.studs([(x, s * 0.465, zt + 0.045) for x in [x0 + 0.1 + 0.3 * k for k in range(int((x1 - x0 - 0.1) / 0.3) + 1)]], 0.035)
        if feet:
            for x in [x0 + 0.5 + k for k in range(int(round(x1 - x0)))]: mb.box((x - 0.06, s * 0.4 - 0.06, 0), (x + 0.06, s * 0.4 + 0.06, zt - 0.11), "dark")
    for x in (x0 + 0.06, x1 - 0.06): mb.cyl((x, 0, zt - 0.06), 0.06, 0.76, "light", axis="Y", n=8)
    o = mb.obj(name, SCN, wall=False)
    n = int(round((x1 - x0) / 0.25))
    for i in range(n):
        sl = mbox(name + "_Slat", (-0.1, -0.37, zt - 0.025), (0.1, 0.37, zt), "light", SCN); SLATS.append((sl, x0, x1, i * 0.25))
    return o
belt("GantryBelt", 0.5, 3.5, SLAT_TOP, False); belt("GroundBeltOut", 4.5, 7.5, 0.12, True)
def tub(name, cx, cy, sx, sy, z0, z1):
    mb = MB(); mb.box((cx - sx, cy - sy, 0), (cx + sx, cy + sy, z0), "dark")
    for s in (-1, 1):
        mb.box((cx + s * sx - 0.04, cy - sy, z0), (cx + s * sx + 0.04, cy + sy, z1), "steel"); mb.box((cx - sx, cy + s * sy - 0.04, z0), (cx + sx, cy + s * sy + 0.04, z1), "steel")
    mb.box((cx - sx - 0.05, cy - sy - 0.05, z1), (cx + sx + 0.05, cy + sy + 0.05, z1 + 0.03), "light")
    for k in range(9): mb.lump((cx + rnd.uniform(-0.6, 0.6) * sx, cy + rnd.uniform(-0.6, 0.6) * sy, z1 + rnd.uniform(0.0, 0.08)), rnd.uniform(0.08, 0.12))
    return mb.obj(name, SCN, wall=False)
tub("CatchBin", 8.0, 0, 0.42, 0.42, 0.05, 0.45)
mb = MB()
for k in range(10): mb.lump((-0.19 + rnd.uniform(-0.17, 0.17), rnd.uniform(-0.2, 0.2), 0.86 + rnd.uniform(0, 0.08)), rnd.uniform(0.07, 0.1))
HOPPER_ORE = mb.obj("HoistUp_HopperOre", SCN, wall=False)
# the wall under the span (Systems' 1.5 m wall; PLACEHOLDER plate wall, not part of this job)
mb = MB(); WX = 2.0
mb.box((WX - 0.25, -2.5, 0), (WX + 0.25, 2.5, 1.44), "recess"); mb.box((WX - 0.29, -2.5, 1.44), (WX + 0.29, 2.5, 1.5), "dark")
for y in (-2.5, -1.5, -0.5, 0.5, 1.5, 2.5): mb.box((WX - 0.28, y - 0.05, 0), (WX + 0.28, y + 0.05, 1.44), "dark")
mb.studs([(WX + s * 0.262, y, z) for s in (-1, 1) for y in (-2.0, -1.0, 0.0, 1.0, 2.0) for z in (0.25, 1.25)], 0.04)
WALL = mb.obj("Wall_PLACEHOLDER", SCN, wall=False)
# the grey-box Master (PLACEHOLDER, 1.8 m) under the span
GB = "#7A7A78"; mbm = MB()
mbm.cyl((0, 0, 0.66), 0.34, 1.32, "recess", n=10, r2=0.17)
o = bmesh.ops.create_uvsphere(mbm.bm, u_segments=10, v_segments=6, radius=0.2, matrix=Tr((0, 0, 1.43)) @ Dg(1.1, 1.4, 0.7)); mbm._m(o["verts"], "recess")
o = bmesh.ops.create_uvsphere(mbm.bm, u_segments=10, v_segments=6, radius=0.17, matrix=Tr((0, 0, MASTER_H - 0.17))); mbm._m(o["verts"], "recess")
MASTER = mbm.obj("Master_PLACEHOLDER", SCN, wall=False); MASTER.location = (1.05, -0.25, 0); MASTER.rotation_euler = (0, 0, math.radians(100))
# ore streams (one heap per bucket, 2 a second): A = up Hoist -> Gantry belt -> down Hoist, B = down Hoist chute -> ground belt -> bin
def heap(name):
    mb = MB()
    for p in ((0, 0, 0.07), (0.08, 0.05, 0.05), (-0.07, 0.05, 0.05), (0.0, -0.08, 0.05)): mb.lump(p, 0.08 if p[2] > 0.06 else 0.065)
    return mb.obj(name, SCN, wall=False)
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)
def walk(segs, tau, start=None):
    p = start
    for (d, a, b_, M) in segs:
        a = Vector(lp(M, a)) if a is not None else p; bb = Vector(lp(M, b_))
        if tau <= d: return a.lerp(bb, ss(0, d, tau))
        tau -= d; p = bb
    return None
NA = int(A_END * BPS) + 2; NB_ = int(3.45 * BPS) + 2
POOL_A = [heap("OreA%02d" % k) for k in range(NA)]; POOL_B = [heap("OreB%02d" % k) for k in range(NB_)]
def ore_a(tau):
    d0 = sum(d for d, *_ in SEG_A)
    if tau < d0: return walk(SEG_A, tau)
    tau -= d0
    if tau < A_BELT: return Vector((0.75 + V * tau, -0.05, SLAT_TOP))
    return walk(SEG_A2, tau - A_BELT)
SEG_B = [(0.3, (-0.06, 0, 0.36), (-0.5, 0, 0.2), MD)]
def ore_b(tau):
    if tau < 0.3: return None                         # inside the closed boot
    if tau < 0.6: return walk(SEG_B, tau - 0.3)
    tau -= 0.6; x = 4.55 + V * tau
    return Vector((x, 0, 0.12)) if x < 7.4 else None
def frame(t):
    HU.pose(t); HD.pose(t)
    for (sl, x0, x1, u0) in SLATS:
        x = x0 + 0.13 + (u0 + V * t) % (x1 - x0 - 0.26); sl.location = (x, 0, 0)
        if x - x0 < 0.2 or x1 - x < 0.2: sl.location = (x, 0, -0.05)
    for pool, ph, fn, end in ((POOL_A, PHI_A, ore_a, A_END), (POOL_B, PHI_B, ore_b, 99)):
        base = (t - ph) % (1 / BPS)
        for j, o in enumerate(pool):
            tau = base + j / BPS; q = fn(tau) if tau < end else None
            if q is None: o.hide_render = True; continue
            o.hide_render = False; o.location = q; o.rotation_euler = (0, 0, j * 1.7)

# ---------------- light, world, cameras (belt v02 lighting) ----------------
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.24, 0.19, 0.16, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.7
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.6; sun.color = (1.0, 0.82, 0.62); sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(58), 0, math.radians(-50))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 6 if QUICK else 16; sc.view_settings.view_transform = "AgX"
def cam(name, loc, look, lens=28, ortho=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 300
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); return co
def render(c, path, rx, ry):
    sc.camera = c; sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.resolution_percentage = 100
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)

# ---------------- measurements + poly counts ----------------
bpy.context.view_layer.update()
def zr(o):
    zs = [(o.matrix_world @ v.co).z for v in o.data.vertices]; return round(min(zs), 4), round(max(zs), 4)
def bb(o):
    cs = [o.matrix_world @ v.co for v in o.data.vertices]; return [round(min(c[i] for c in cs), 3) for i in range(3)] + [round(max(c[i] for c in cs), 3) for i in range(3)]
T = {k: tris(o.data) for k, o in SRC.items()}
frame(0.0); bpy.context.view_layer.update()
span_z, cap_z = zr(SPANS[0]), zr(CAPS[0])
hoist_bb = bb(HU.o[0]); hoist_bb2 = bb(HU.side)
pk = 0.0
for i in range(0, NF, 2):
    frame(i / GFPS); bpy.context.view_layer.update()
    for b, o in HU.bk + HD.bk: pk = max(pk, max((b.matrix_world @ v.co).z for v in b.data.vertices))
meta = dict(deck_underside_m=span_z[0], deck_clear_PASS=span_z[0] >= CLEAR - 1e-4, master_m=MASTER_H, master_headroom_m=round(span_z[0] - MASTER_H, 3),
            truss_top_m=span_z[1], slat_top_m=SLAT_TOP, endcap_z=cap_z, endcap_note="end cap knee + shoe go below 2.2 only inside the Hoist tile (x -0.08..0 from the tile edge)",
            hoist_top_m=hoist_bb[5], hoist_bbox=hoist_bb, hopper_bbox=hoist_bb2, hopper_top_m=0.95, hopper_mouth_x=[-0.42, 0.06], tong_window_z=[0.92, 1.34],
            bucket_peak_m=round(pk, 3), chain=dict(buckets=NB, pitch_m=round(PITCH, 4), speed_mps=round(VCH, 4), buckets_per_s=BPS, loop_s=LOOP, sprocket_r=R, boot_z=ZB, head_z=ZT),
            up_transit_s=round(((CH - U_PICK) + U_DUMP) / VCH, 2), belt_mps=V, wall_m=1.5, span_tiles_shown=3, span_tiles_allowed=[1, 5],
            tris=T, tris_hoist_up_full=T["hoist"] + 2 * T["wheel"] + NB * T["bucket"] + T["hopper"], tris_hoist_down_full=T["hoist"] + 2 * T["wheel"] + NB * T["bucket"] + T["chute"],
            tris_gantry_3tile=3 * T["span"] + 2 * T["endcap"], wall_layer=sorted(o.name for o in WALLC.objects), textures=dict(steel="hammered 128 px", ore="P_rock 128 px", stripe="tex_stripe_v01 128 px", px_per_m=128, filter="Closest"))
print("META", json.dumps({k: meta[k] for k in ("deck_underside_m", "truss_top_m", "hoist_top_m", "bucket_peak_m", "up_transit_s", "tris")}), flush=True)

# ---------------- exports (one FBX per piece; origin at the tile centre / tile edge) ----------------
EXPC = bpy.data.collections.new("Export"); sc.collection.children.link(EXPC)
def export(fname, keys):
    bpy.ops.object.select_all(action="DESELECT"); objs = []
    for k in keys:
        if k == "hoist_full":
            o = bpy.data.objects.new("Hoist_Body", SRC["hoist"].data); o["layer"] = "Wall"
        else:
            o = bpy.data.objects.new(SRC[k].name, SRC[k].data)
            for kk in SRC[k].keys(): o[kk] = SRC[k][kk]
        EXPC.objects.link(o); objs.append(o)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(EXP, fname), use_selection=True, apply_scale_options="FBX_SCALE_UNITS", mesh_smooth_type="FACE",
                             use_custom_props=True, path_mode="COPY", embed_textures=True, bake_anim=False)
    for o in objs: bpy.data.objects.remove(o)
export("Gantry_Span_v01.fbx", ["span"]); export("Gantry_EndCap_v01.fbx", ["endcap"])
export("Hoist_v01.fbx", ["hoist_full", "wheel", "bucket", "bucket_ore", "hopper", "chute", "st_hopper", "st_mouth", "st_chute"])

# ---------------- turntables (each piece alone, ortho, 8 angles + a 36-frame spin) ----------------
TTC = bpy.data.collections.new("Turntables"); sc.collection.children.link(TTC)
def tt_group(key):
    if key == "span": return [inst("TT_span", SRC["span"], Tr((0, 0, 0)), TTC)]
    if key == "endcap": return [inst("TT_endcap", SRC["endcap"], Tr((0, 0, 0)), TTC)]
    kind = "up" if key == "hoist_up" else "down"
    h = HoistInst("TT_" + key, Matrix(), kind, 0.0, TTC); h.o[0].data = SRC["hoist"].data; h.pose(0.6)
    h.o[1].hide_render = True
    return h.o[:1] + h.wh + [h.side] + [b for b, _ in h.bk] + [o for _, o in h.bk if not o.hide_render]
def solo(objs):
    keep = set(objs) | {GROUND}
    st = {o: o.hide_render for o in bpy.data.objects if o.type == "MESH"}
    for o in st: o.hide_render = o not in keep
    return st
TTS = {"span": (0.42, 3.0), "endcap": (0.42, 1.4), "hoist_up": (0.42, 3.9), "hoist_down": (0.42, 3.9)}
for key in ("span", "endcap", "hoist_up", "hoist_down"):
    objs = tt_group(key); bpy.context.view_layer.update()
    cs = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    cen = Vector([(min(c[i] for c in cs) + max(c[i] for c in cs)) / 2 for i in range(3)])
    st = solo(objs); el, osz = TTS[key]
    c = cam("C_tt_" + key, (0, 0, 0), cen, ortho=osz)
    def orbit(a):
        d = Vector((math.cos(a) * math.cos(el), math.sin(a) * math.cos(el), math.sin(el))); c.location = cen + d * 20
        c.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    for k in range(8):
        orbit(math.radians(-90 - 45 * k)); render(c, os.path.join(FTT, "tt_%s_a%d.png" % (key, k)), 420, 420)
    if key != "hoist_down":
        for k in ([0, 9] if QUICK else range(36)):
            orbit(math.radians(-90 - 10 * k)); render(c, os.path.join(FTT, "spin_%s_%03d.png" % (key, k)), 300, 300)
    for o, h in st.items(): o.hide_render = h
    for o in objs: o.hide_render = True
for o in TTC.all_objects: o.hide_render = True
print("TURNTABLES DONE", round(time.time() - T0, 1), "s", flush=True)

# ---------------- scene stills, the stripe option, loops ----------------
CEN = Vector((3.2, 0, 1.3))
HERO = cam("C_hero", (-2.6, -6.4, 4.0), (3.0, 0.2, 1.35), 26)
SIDE = cam("C_side", (3.0, -30, 1.7), (3.0, 0, 1.7), ortho=11.2)
yaw, pitch = math.radians(45), math.radians(35)
dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
ISO = cam("C_iso", tuple(CEN - dvec * 40), tuple(CEN), ortho=10.5)
frame(0.6); bpy.context.view_layer.update()
render(HERO, P("scene_hero_%s.png" % SUF), 1280, 720)
for o in DECOR: o.hide_render = True
render(SIDE, P("scene_side_%s.png" % SUF), 1280, 720)
for o in DECOR: o.hide_render = False
render(ISO, P("scene_iso_%s.png" % SUF), 960, 600)
C_HOP = cam("C_hopper", (-1.9, -1.7, 1.75), (-0.15, 0, 0.8), 32); C_MOUTH = cam("C_mouth", (1.75, -1.55, 3.25), (0.4, 0, 2.45), 32)
for on in (False, True):
    for s in HU.st + HD.st: s.hide_render = not on
    tag = "on" if on else "off"
    render(C_HOP, P("stripes_hopper_%s_%s.png" % (tag, SUF)), 640, 480); render(C_MOUTH, P("stripes_mouth_%s_%s.png" % (tag, SUF)), 640, 480)
for s in HU.st + HD.st: s.hide_render = True
print("STILLS DONE", round(time.time() - T0, 1), "s", flush=True)
meta["side_cam"] = dict(cx=3.0, cz=1.7, ortho=11.2, w=1280, h=720)
json.dump(meta, open(META, "w"), indent=1)
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND, flush=True)
for i in ([0, 30] if QUICK else range(NF)):
    frame(i / GFPS); render(HERO, os.path.join(FSC, "f%03d.png" % i), 960, 540)
MASTER.hide_render = True; HU.o[1].hide_render = True       # cut-away (Master placeholder off so it does not block the view): the up Hoist's -y head + boot panels off
C_CUT = cam("C_cut", (1.15, -3.0, 2.0), (0.1, 0, 1.45), 26)
for i in ([0, 30] if QUICK else range(NF)):
    frame(i / GFPS); render(C_CUT, os.path.join(FHO, "f%03d.png" % i), 720, 800)
HU.o[1].hide_render = False
print("ALL DONE", round(time.time() - T0, 1), "s", flush=True)
