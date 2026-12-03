"""Flat walkable belt pieces mock-up v02 (GM APPROVED v01; v02 carries GM notes: caption "fits the Turntable", one short stripe at each
roller end (pinch point) and nowhere else, corner rails ankle-high all round, and a Turntable check at both belt heights).
Riveted steel slat conveyor: flush slat top 0.12 m, 0.8 m wide, ankle-high rails (0.09 m), rollers at both ends of every piece, ore heaped, 1 m/s.
Pieces on one continuous path: STRAIGHT (3 tiles) -> CORNER (90 deg, centre radius 0.5 m) -> RAMP (2 tiles, rises 0.5 m, lattice-braced legs) -> short RAISED run -> catch bin.
Same mock-up style as logistics v03: forged grey bolted steel, frost + ash beyond a warm yard, the grey-box Master (PLACEHOLDER, about 1.8 m) standing beside the straight for scale.
Two Turntables (1x1, hub 1.22 m, 3 tongs, 2.5 s per turn): one beside the straight (slat top 0.12 m), one beside the raised run (0.62 m).
Run: blender.exe -b --factory-startup --python reports/art/belt-pieces-v02/belt_pieces_v02.py -- [quick]
Writes (refuses to overwrite): PH_Belt_pieces_v02.blend, frames_orbit_v02/f###.png (7.5 s 360 deg turnaround, 960x540),
still_<straight|corner|ramp|tt_straight|tt_raised>_v02.png (1280x720), iso_v02.png (build view 960x600), meta_v02.json
"""
import bpy, bmesh, os, sys, math, time, random, json
from mathutils import Vector, Matrix
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
QUICK = "quick" in ARGS
SUF = ("quick_" if QUICK else "") + "v02"
BLEND = os.path.join(HERE, "PH_Belt_pieces_%s.blend" % SUF); FDIR = os.path.join(HERE, "frames_orbit_%s" % SUF); ISO = os.path.join(HERE, "iso_%s.png" % SUF)
if not QUICK and any(os.path.exists(p) for p in (BLEND, FDIR, ISO)): sys.exit("exists: never overwrite, bump the version")
V = 1.0; TA = 1.25; TB = 2.5; LOOP = 5.0; GFPS = 15; W, H, TH = 960, 600, 540
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
rnd = random.Random(7)

# ---------------- materials ----------------
STEEL, STEEL_D, STEEL_L, BOLT = "#6F716F", "#5A5C5B", "#858783", "#525453"     # forged grey: never near-black, never rust-orange
STRIPE, GROUND = "STRIPE", "GROUND"
ORE, PALE, STONE, CABLE, GLOW, CLOTH, CLOTH2, LEATHER = "#E6A66C", "#D2CCBF", "#5E5A55", "#2E2E2E", "#FF7A2E", "#3A2F35", "#2A2228", "#3E3029"
MATS = {}
def lin(hexc): return [(int(hexc[i:i + 2], 16) / 255) ** 2.2 for i in (1, 3, 5)] + [1]
def mat(hexc, metal=0.55, rough=0.55, emit=0.0):
    key = (hexc, metal, rough, emit)
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new("M_" + hexc.strip("#")); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
    if hexc == STRIPE:   # 45 degree yellow/black hazard bands in the object's own metres (band 0.07 m)
        tc = nt.nodes.new("ShaderNodeTexCoord"); sp = nt.nodes.new("ShaderNodeSeparateXYZ"); nt.links.new(tc.outputs["Object"], sp.inputs[0])
        a1 = nt.nodes.new("ShaderNodeMath"); a1.operation = "ADD"; nt.links.new(sp.outputs[0], a1.inputs[0]); nt.links.new(sp.outputs[1], a1.inputs[1])
        a2 = nt.nodes.new("ShaderNodeMath"); a2.operation = "ADD"; nt.links.new(a1.outputs[0], a2.inputs[0]); nt.links.new(sp.outputs[2], a2.inputs[1])
        mu = nt.nodes.new("ShaderNodeMath"); mu.operation = "MULTIPLY"; mu.inputs[1].default_value = 1 / 0.14; nt.links.new(a2.outputs[0], mu.inputs[0])
        fr = nt.nodes.new("ShaderNodeMath"); fr.operation = "FRACT"; nt.links.new(mu.outputs[0], fr.inputs[0])
        cr = nt.nodes.new("ShaderNodeValToRGB"); cr.color_ramp.interpolation = "CONSTANT"
        cr.color_ramp.elements[0].position = 0.0; cr.color_ramp.elements[0].color = lin("#1C1C1C")
        cr.color_ramp.elements[1].position = 0.5; cr.color_ramp.elements[1].color = lin("#F2B226")
        nt.links.new(fr.outputs[0], cr.inputs[0]); nt.links.new(cr.outputs[0], b.inputs["Base Color"])
        b.inputs["Metallic"].default_value = 0.2; b.inputs["Roughness"].default_value = 0.6; m.diffuse_color = lin("#F2B226")
    elif hexc == GROUND:   # warm worked yard inside a frost line: earth -> ash -> frost by distance from the works, broken up by noise
        g = nt.nodes.new("ShaderNodeNewGeometry"); dv = nt.nodes.new("ShaderNodeVectorMath"); dv.operation = "DISTANCE"
        dv.inputs[1].default_value = (1.5, 2.6, 0.0); nt.links.new(g.outputs["Position"], dv.inputs[0])
        nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 0.35; nt.links.new(g.outputs["Position"], nz.inputs["Vector"])
        nm = nt.nodes.new("ShaderNodeMath"); nm.operation = "MULTIPLY_ADD"; nm.inputs[1].default_value = 4.0; nm.inputs[2].default_value = -2.0
        nt.links.new(nz.outputs["Fac"], nm.inputs[0])
        ad = nt.nodes.new("ShaderNodeMath"); ad.operation = "ADD"; nt.links.new(dv.outputs["Value"], ad.inputs[0]); nt.links.new(nm.outputs[0], ad.inputs[1])
        mr = nt.nodes.new("ShaderNodeMapRange"); mr.inputs["From Min"].default_value = 5.0; mr.inputs["From Max"].default_value = 10.0
        nt.links.new(ad.outputs[0], mr.inputs["Value"])
        cr = nt.nodes.new("ShaderNodeValToRGB"); el = cr.color_ramp.elements
        el[0].position = 0.0; el[0].color = lin("#4A3C31"); el[1].position = 1.0; el[1].color = lin("#D6DCE2")
        e2 = el.new(0.3); e2.color = lin("#5E5853"); e3 = el.new(0.5); e3.color = lin("#77736F"); e4 = el.new(0.68); e4.color = lin("#B9C1C9")
        nt.links.new(mr.outputs["Result"], cr.inputs[0]); nt.links.new(cr.outputs[0], b.inputs["Base Color"])
        b.inputs["Metallic"].default_value = 0.0; b.inputs["Roughness"].default_value = 0.85; m.diffuse_color = lin("#77736F")
    else:
        c = lin(hexc); b.inputs["Base Color"].default_value = c; b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
        if emit: b.inputs["Emission Color"].default_value = c; b.inputs["Emission Strength"].default_value = emit
        m.diffuse_color = c
    MATS[key] = m; return m

# ---------------- geometry helpers (all sizes baked into the mesh: object scale stays 1) ----------------
def link(o, parent):
    if parent: bpy.context.view_layer.update(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o
def obj(name, me, col, parent, **k):
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.data.materials.append(mat(col, **k)); return o
def box(name, lo, hi, col, parent=None, **k):
    d = [hi[i] - lo[i] for i in range(3)]
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector(d), verts=bm.verts)
    bm.to_mesh(me); bm.free(); o = obj(name, me, col, parent, **k); o.location = [(hi[i] + lo[i]) / 2 for i in range(3)]
    return link(o, parent)
def cyl(name, c, r, h, col, axis="Z", parent=None, n=16, r2=None, **k):
    if r2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=n, radius=r, depth=h, location=c)
    else: bpy.ops.mesh.primitive_cone_add(vertices=n, radius1=r, radius2=r2, depth=h, location=c)
    o = bpy.context.object; o.name = name
    if axis == "X": o.rotation_euler = (0, math.pi / 2, 0)
    if axis == "Y": o.rotation_euler = (math.pi / 2, 0, 0)
    o.data.materials.append(mat(col, **k)); return link(o, parent)
def empty(name):
    """always made at the origin: build its children in local coordinates, then move it"""
    e = bpy.data.objects.new(name, None); sc.collection.objects.link(e); bpy.context.view_layer.update(); return e
def studs(name, pts, s=0.045, col=BOLT, parent=None):
    """many rivet / bolt heads in one mesh"""
    if not pts: return None
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for p in pts:
        r = bmesh.ops.create_cube(bm, size=s); bmesh.ops.translate(bm, vec=Vector(p), verts=r["verts"])
    bm.to_mesh(me); bm.free(); o = obj(name, me, col, parent, metal=0.7, rough=0.45); return link(o, parent)
def strut(name, p0, p1, t, col=STEEL_D, parent=None):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector((t, t, d.length)), verts=bm.verts)
    bm.to_mesh(me); bm.free(); o = obj(name, me, col, parent); o.location = (p0 + p1) / 2
    o.rotation_euler = d.normalized().to_track_quat("Z", "Y").to_euler(); return link(o, parent)
def run(a, b, pitch):
    n = max(2, int(abs(b - a) / pitch) + 1); return [a + (b - a) * i / (n - 1) for i in range(n)]
def armor(name, lo, hi, col=STEEL, parent=None, pitch=0.16, s=0.045, edges=True, patch=True, rows=True):
    """a riveted plate box: angle iron on the vertical corners, rivet rows top + bottom on every side, a seam strap on wide faces, a bolted patch plate"""
    o = box(name, lo, hi, col, parent); x0, y0, z0 = lo; x1, y1, z1 = hi; e = s / 2; pts = []; hz = z1 - z0
    if edges:
        for (x, y) in ((x0, y0), (x0, y1), (x1, y0), (x1, y1)):
            box(name + "_Angle", (x - 0.035, y - 0.035, z0), (x + 0.035, y + 0.035, z1), STEEL_D, parent)
    if rows:
        zs = [z1 - 0.05] + ([z0 + 0.05] if hz > 0.22 else [])
        for z in zs:
            for x in run(x0 + 0.08, x1 - 0.08, pitch): pts += [(x, y0 - e, z), (x, y1 + e, z)]
            for y in run(y0 + 0.08, y1 - 0.08, pitch): pts += [(x0 - e, y, z), (x1 + e, y, z)]
        for (ax, a0, a1, f0, f1) in (("x", x0, x1, y0, y1), ("y", y0, y1, x0, x1)):
            if a1 - a0 > 0.9 and hz > 0.3:   # vertical seam strap + rivets
                m = (a0 + a1) / 2
                for f, sg in ((f0, -1), (f1, 1)):
                    if ax == "x": box(name + "_Strap", (m - 0.05, f + sg * 0.012 - 0.008, z0), (m + 0.05, f + sg * 0.012 + 0.008, z1), STEEL_L, parent)
                    else: box(name + "_Strap", (f + sg * 0.012 - 0.008, m - 0.05, z0), (f + sg * 0.012 + 0.008, m + 0.05, z1), STEEL_L, parent)
                    for z in run(z0 + 0.1, z1 - 0.1, pitch): pts.append((m, f + sg * (e + 0.02), z) if ax == "x" else (f + sg * (e + 0.02), m, z))
    if patch and hz > 0.3 and min(x1 - x0, y1 - y0) > 0.4:
        side = rnd.choice(("x0", "y1")); w, hh = 0.26, min(0.24, hz * 0.4); zc = z0 + hz * rnd.uniform(0.35, 0.6)
        if side == "x0":
            yc = rnd.uniform(y0 + 0.2, y1 - 0.2); box(name + "_Patch", (x0 - 0.02, yc - w / 2, zc - hh / 2), (x0, yc + w / 2, zc + hh / 2), STEEL_L, parent)
            pts += [(x0 - 0.02 - e, yc + sy * (w / 2 - 0.04), zc + sz * (hh / 2 - 0.04)) for sy in (-1, 1) for sz in (-1, 1)]
        else:
            xc = rnd.uniform(x0 + 0.2, x1 - 0.2); box(name + "_Patch", (xc - w / 2, y1, zc - hh / 2), (xc + w / 2, y1 + 0.02, zc + hh / 2), STEEL_L, parent)
            pts += [(xc + sx * (w / 2 - 0.04), y1 + 0.02 + e, zc + sz * (hh / 2 - 0.04)) for sx in (-1, 1) for sz in (-1, 1)]
    studs(name + "_Rivets", pts, s, parent=parent); return o
def lattice(name, x0, y0, x1, y1, z0, z1, t=0.05, bay=0.6, parent=None):
    """a square steel lattice column: angle posts, girts at each bay, alternating diagonals, a bolt at each joint"""
    cs = ((x0, y0), (x1, y0), (x1, y1), (x0, y1)); n = max(1, round((z1 - z0) / bay)); zs = [z0 + (z1 - z0) * i / n for i in range(n + 1)]; pts = []
    for (x, y) in cs: strut(name + "_Post", (x, y, z0), (x, y, z1), t * 1.3, STEEL_D, parent)
    for i, z in enumerate(zs):
        for k in range(4):
            a, b = cs[k], cs[(k + 1) % 4]
            if i > 0: strut(name + "_Girt", (a[0], a[1], z), (b[0], b[1], z), t * 0.8, STEEL, parent)
            if i < n:
                zz = zs[i + 1]; (p, q) = (a, b) if (i + k) % 2 == 0 else (b, a)
                strut(name + "_Brace", (p[0], p[1], z), (q[0], q[1], zz), t * 0.6, STEEL, parent)
            pts.append((a[0], a[1], z))
    studs(name + "_Bolts", pts, t * 1.6, parent=parent)
def lumps(name, pts, col=ORE, parent=None):
    """an ore heap: one mesh of rough rock lumps (x, y, z, r)"""
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for (x, y, z, r) in pts:
        g = bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r)
        for v in g["verts"]: v.co = Vector((v.co.x * rnd.uniform(0.8, 1.15), v.co.y * rnd.uniform(0.8, 1.15), v.co.z * rnd.uniform(0.65, 0.9))) + Vector((x, y, z))
    bm.to_mesh(me); bm.free(); o = obj(name, me, col, parent, metal=0.1, rough=0.75, emit=0.25); return link(o, parent)
def mound(name, sx, sy, zr, parent=None, cx=0.0, cy=0.0, k=1.0):
    """heaped ore whose top stands well above a container rim at zr"""
    pts = [(cx, cy, zr + 0.13 * k, 0.13 * k)]
    for i in range(7):
        a = 2 * math.pi * i / 7 + 0.3; pts.append((cx + 0.62 * sx * math.cos(a), cy + 0.62 * sy * math.sin(a), zr + 0.03 * k, 0.1 * k))
    for i in range(4):
        a = 2 * math.pi * i / 4 + 1.0; pts.append((cx + 0.3 * sx * math.cos(a), cy + 0.3 * sy * math.sin(a), zr + 0.09 * k, 0.11 * k))
    return lumps(name, pts, ORE, parent)
def barstack(name, zr, parent=None, rows=(3, 2, 1), L=0.36):
    pts = []
    for j, n in enumerate(rows):
        for i in range(n): pts.append(((i - (n - 1) / 2) * 0.13, 0.0, zr + 0.05 + j * 0.09))
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for p in pts:
        r = bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector((0.11, L, 0.08)), verts=r["verts"]); bmesh.ops.translate(bm, vec=Vector(p), verts=r["verts"])
    bm.to_mesh(me); bm.free(); o = obj(name, me, PALE, parent, metal=0.7, rough=0.3); return link(o, parent)
def ring(name, x0, y0, x1, y1, z0, z1, w, col=STRIPE, parent=None):
    """a rectangular frame band (open in the middle)"""
    box(name, (x0, y0, z0), (x1, y0 + w, z1), col, parent); box(name, (x0, y1 - w, z0), (x1, y1, z1), col, parent)
    box(name, (x0, y0 + w, z0), (x0 + w, y1 - w, z1), col, parent); box(name, (x1 - w, y0 + w, z0), (x1, y1 - w, z1), col, parent)
def tub(name, sx, sy, z0, z1, parent, wall=0.04):
    """open-top riveted container around the local origin: floor at z0, walls up to z1, hazard-striped rim"""
    box(name + "_Floor", (-sx, -sy, z0 - wall), (sx, sy, z0), STEEL_D, parent)
    for s in (-1, 1):
        box(name + "_WX", (s * sx - wall, -sy, z0), (s * sx + wall, sy, z1), STEEL, parent)
        box(name + "_WY", (-sx, s * sy - wall, z0), (sx, s * sy + wall, z1), STEEL, parent)
    for (x, y) in ((-sx, -sy), (-sx, sy), (sx, -sy), (sx, sy)): box(name + "_Angle", (x - 0.04, y - 0.04, z0 - wall), (x + 0.04, y + 0.04, z1), STEEL_D, parent)
    ring(name + "_Rim", -sx - 0.05, -sy - 0.05, sx + 0.05, sy + 0.05, z1, z1 + 0.035, 0.1, STEEL_L, parent)   # rims bare steel (GM)
    pts = []; e = wall + 0.02
    for z in (z1 - 0.05, z0 + 0.03):
        for x in run(-sx + 0.08, sx - 0.08, 0.12): pts += [(x, -sy - e, z), (x, sy + e, z)]
        for y in run(-sy + 0.08, sy - 0.08, 0.12): pts += [(-sx - e, y, z), (sx + e, y, z)]
    studs(name + "_Rivets", pts, 0.04, parent=parent)


# ================= belt pieces: one continuous path, each piece its own slat loop with rollers at its ends =================
BZ, HW, V, T, SP = 0.12, 0.4, 1.0, 7.5, 0.27    # belt top, half width, item speed m/s, loop s (= 3 Turntable turns), nominal slat pitch
GFPS = 15; NF = int(round(T * GFPS))
box("Ground", (-40, -40, -0.05), (40, 40, 0), GROUND)
for i in range(40):
    x, y = rnd.uniform(-10, 14), rnd.uniform(-10, 14); s = rnd.uniform(0.1, 0.4)
    if math.hypot(x - 1.5, y - 2.6) < 6.5: continue
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=1, location=(x, y, 0)); o = bpy.context.object
    o.scale = (s * rnd.uniform(1.5, 3.0), s * rnd.uniform(1.0, 2.0), s * 0.45); o.rotation_euler = (0, 0, rnd.uniform(0, 3))
    o.data.materials.append(mat(rnd.choice(("#DCE2E8", "#C9D0D7", "#6E6A66", "#5E5A55")), metal=0, rough=0.9))
for (x, y, h, r) in ((14, -6, 9, 2.4), (16, 6, 12, 3.0), (6, 16, 11, 2.6), (-8, 12, 9, 2.4), (-10, -4, 10, 2.6)):
    cyl("Spire", (x, y, h / 2), r, h, "#4A4642", n=7, r2=0.25, metal=0, rough=0.95)
    cyl("Spire_Frost", (x, y, 0.4), r * 1.25, 0.8, "#D2D8DE", n=7, r2=r * 0.9, metal=0, rough=0.9)

RISE = 0.5
class Piece:
    def __init__(s, name, kind, a, b=None, c=None, ang=None):
        s.name, s.kind = name, kind
        if kind == "line": s.a, s.b = Vector(a), Vector(b); s.L = (s.b - s.a).length
        else: s.c, s.r, s.a0, s.a1, s.z = Vector(c), a, ang[0], ang[1], BZ; s.L = abs(math.radians(s.a1 - s.a0)) * s.r
    def at(s, u):
        """position and unit tangent at distance u along the piece"""
        if s.kind == "line":
            d = (s.b - s.a).normalized(); return s.a + d * u, d
        th = math.radians(s.a0 + (s.a1 - s.a0) * u / s.L); sg = 1 if s.a1 > s.a0 else -1
        p = s.c + Vector((s.r * math.cos(th), s.r * math.sin(th), 0)); p.z = s.z
        return p, Vector((-math.sin(th) * sg, math.cos(th) * sg, 0))
PIECES = [Piece("Straight", "line", (0.0, 0.0, BZ), (3.0, 0.0, BZ)),
          Piece("Corner", "arc", 0.5, c=(3.0, 0.5, 0), ang=(-90, 0)),
          Piece("Ramp", "line", (3.5, 0.5, BZ), (3.5, 2.5, BZ + RISE)),
          Piece("Raised", "line", (3.5, 2.5, BZ + RISE), (3.5, 3.6, BZ + RISE))]
TOT = sum(p.L for p in PIECES)
def path(u):
    for p in PIECES:
        if u <= p.L: return p.at(max(0, u))
        u -= p.L
    return PIECES[-1].at(PIECES[-1].L)
def side(t): return Vector((-t.y, t.x, 0)).normalized()
def seg(name, p0, p1, w, h, col, z0off=0.0, parent=None):
    """a box running from p0 to p1 (its bottom face centre line), w wide, h tall"""
    d = p1 - p0; L = d.length; me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector((w, L, h)), verts=bm.verts); bmesh.ops.translate(bm, vec=Vector((0, 0, h / 2 + z0off)), verts=bm.verts)
    bm.to_mesh(me); bm.free(); o = obj(name, me, col, parent); o.location = (p0 + p1) / 2
    o.rotation_euler = d.normalized().to_track_quat("Y", "Z").to_euler(); return o

SLATS = []
for p in PIECES:
    n = max(3, round(p.L / SP)); step = p.L / n; m = max(1, round(V * T / step)); p.vs = m * step / T   # slat speed: seamless over the loop, ~1 m/s
    ds = 0.06 if p.kind == "arc" else 0.1
    us = [p.L * i / max(1, int(p.L / ds)) for i in range(int(p.L / ds) + 1)]
    pts, rv = [], []
    for k in range(len(us) - 1):
        (a, ta), (b, tb) = p.at(us[k]), p.at(us[k + 1])
        for sg in (-1, 1):
            na, nb = side(ta) * sg, side(tb) * sg
            seg(p.name + "_Rail", a + na * (HW + 0.02) + Vector((0, 0, 0)), b + nb * (HW + 0.02), 0.04, 0.09, STEEL)          # ankle-high rail on the slat line
            seg(p.name + "_Channel", a + na * (HW - 0.02) - Vector((0, 0, 0.11)), b + nb * (HW - 0.02) - Vector((0, 0, 0.11)), 0.09, 0.1, STEEL_D)
        if k % 3 == 0:
            for sg in (-1, 1): rv.append(a + side(ta) * sg * (HW + 0.045) + Vector((0, 0, 0.045)))
    studs(p.name + "_Rivets", rv, 0.035)
    for u in (0.06, p.L - 0.06):   # rollers at both ends of every piece + a joint plate
        q, t = p.at(u); r = cyl(p.name + "_Roller", q - Vector((0, 0, 0.06)), 0.06, 2 * HW - 0.04, STEEL_L, n=12)
        r.rotation_euler = side(t).to_track_quat("Z", "Y").to_euler()
        for sg in (-1, 1):   # GM: one short stripe at each roller end (the pinch point), on the outside of the rail + channel
            o_ = side(t) * sg * (HW + 0.047); seg(p.name + "_PinchStripe", q + o_ - t * 0.07 - Vector((0, 0, 0.13)), q + o_ + t * 0.07 - Vector((0, 0, 0.13)), 0.012, 0.15, STRIPE)   # short: 0.14 long, top flush with the slats
    # supports: feet on the ground pieces, lattice-braced legs where the top is raised
    for u in [p.L * (i + 0.5) / max(1, round(p.L / 0.9)) for i in range(max(1, round(p.L / 0.9)))]:
        q, t = p.at(u); ax = side(t)
        if q.z > BZ + 0.12:
            for sg in (-1, 1):
                f = q + ax * sg * (HW - 0.02); strut(p.name + "_Leg", (f.x, f.y, 0), (f.x, f.y, q.z - 0.12), 0.07)
                box(p.name + "_LegFoot", (f.x - 0.09, f.y - 0.09, 0), (f.x + 0.09, f.y + 0.09, 0.03), STEEL_D)
            a_, b_ = q + ax * (HW - 0.02), q - ax * (HW - 0.02)
            strut(p.name + "_Brace", (a_.x, a_.y, 0.08), (b_.x, b_.y, q.z - 0.16), 0.045, STEEL)
            strut(p.name + "_Tie", (a_.x, a_.y, q.z - 0.14), (b_.x, b_.y, q.z - 0.14), 0.05, STEEL)
        else:
            for sg in (-1, 1):
                f = q + ax * sg * HW; box(p.name + "_Foot", (f.x - 0.06, f.y - 0.06, 0), (f.x + 0.06, f.y + 0.06, 0.03), STEEL_D)
    # the slats: one 8-vertex mesh each, re-laid every frame along the piece (true trapezoids on the corner)
    for i in range(n):
        me = bpy.data.meshes.new(p.name + "_Slat"); bm = bmesh.new()
        vs = [bm.verts.new((0, 0, 0)) for _ in range(8)]
        for f in ((0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)): bm.faces.new([vs[j] for j in f])
        bm.to_mesh(me); bm.free(); o = obj(p.name + "_Slat", me, STEEL_L, None); SLATS.append((o, p, i * step, step))
def lay(t):
    for (o, p, u0, step) in SLATS:
        u = (u0 + p.vs * t) % p.L; u1 = min(p.L, u + step * 0.82)
        if u1 - u < 0.05: o.hide_render = True; continue
        o.hide_render = False; (a, ta), (b, tb) = p.at(u), p.at(u1)
        na, nb = side(ta) * (HW - 0.03), side(tb) * (HW - 0.03); dz = Vector((0, 0, 0.025))
        P = [a - na, a + na, b + nb, b - nb]; co = [q - dz for q in P] + [q for q in P]
        for j, v in enumerate(o.data.vertices): v.co = co[j]
        o.data.update()
        # rivet heads on each slat: skipped (too small to read at this scale)

# feed bin at the start, catch bin under the raised end, the grey-box Master for scale
fb = empty("FeedBin"); tub("FeedBin", 0.45, 0.45, 0.55, 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, 1.02, fb, k=1.6)
lattice("FeedBin_Frame", -0.38, -0.38, 0.38, 0.38, 0, 0.5, t=0.045, bay=0.5, parent=fb); fb.location = (-0.55, 0, 0)
cb = empty("CatchBin"); tub("CatchBin", 0.45, 0.45, 0.05, 0.45, cb); mound("CatchBin_Ore", 0.45, 0.45, 0.47, cb, k=1.2); cb.location = (3.5, 4.1, 0)
GB = "#7A7A78"; MST = empty("Master")
cyl("Master_Body", (0, 0, 0.66), 0.34, 1.32, GB, parent=MST, n=10, r2=0.17, metal=0, rough=0.9)
for (r, z, sc_) in ((0.24, 1.38, (0.9, 1.25, 0.6)), (0.17, 1.62, (1, 1, 1))):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=r, location=(0, 0, z)); o = bpy.context.object; o.scale = sc_
    o.data.materials.append(mat(GB, metal=0, rough=0.9)); link(o, MST)
h = cyl("Master_Hood", (-0.16, 0, 1.7), 0.15, 0.32, GB, n=8, r2=0.0, metal=0, rough=0.9, parent=MST); h.rotation_euler = (0, math.radians(-62), 0)
MST.location = (1.4, -1.0, 0)   # beside the straight (ore would ride through him if he stood on the running belt)
MST.rotation_euler = (0, 0, math.radians(110))


# ================= Turntable check (GM v01 note 3): one beside the straight, one beside the raised run =================
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)
def lerp(a, b, u): return Vector(a).lerp(Vector(b), u)
NT, TURN = 3, 2.5; P = TURN / NT; OMEGA = 360.0 / TURN; SOCKS = (0, 2, 4); WEIGHT = ()
JAW_HOLD, JAW_OPEN = 0.07, 0.10; HEADW = 2 * JAW_OPEN + 0.04
RIM, REACH, LF, AZ = 0.45, 1.0, 0.65, 1.22   # Systems v02 s5: A rim 0.45 (tongs mesh), B rim 0.35 (separate discs, >= 0.25 gap); finger reaches 1 tile; hub 1.22 m
FZ = AZ - 0.07; REST = FZ - 0.03 - 0.19          # finger plane under the rim; tong grip height when riding (item clears the 0.92 m hopper rim)
FOLD = 2 * math.degrees(math.asin(LF / (2 * RIM)))   # folded finger lies along a chord of the rim, tip on the rim this far behind its socket
def wrap(d): return (d + 180.0) % 360.0 - 180.0
class Turntable:
    """tile (tx, ty); grabs from the BACK station, drops at the front (180) or a side (90 / 270). Global angle, checkerboard direction, odd tiles +30 deg."""
    def __init__(s, name, tx, ty, back, drop, zgrab, zdrop, t0=0.0):
        s.c = Vector((tx, ty, 0)); odd = (tx + ty) % 2 == 1
        s.sgn, s.off, s.t0 = -1, 0.0, t0                             # lone units: clockwise; t0 shifts its clock so the grabs meet the ore
        s.tx, s.ty = tx, ty
        s.g, s.d, s.zg, s.zd = back, drop, zgrab, zdrop
        s.turn = (s.sgn * (drop - back)) % 360.0
        s.ph = ((s.sgn * (back - 2 * s.sgn - s.off)) / OMEGA + t0) % P     # first moment a tong's hinge is 2 deg short of the back station
        cx, cy = tx, ty
        armor(name + "_Base", (cx - 0.42, cy - 0.42, 0), (cx + 0.42, cy + 0.42, 0.1), STEEL_D, edges=False, patch=False, pitch=0.12)   # one tile
        studs(name + "_Anchors", [(cx + sx * 0.34, cy + sy * 0.34, 0.12) for sx in (-1, 1) for sy in (-1, 1)], 0.07)
        cyl(name + "_Flange", (cx, cy, 0.13), 0.27, 0.06, STEEL_D, n=16)
        studs(name + "_FlangeBolts", [(cx + 0.22 * math.cos(a * math.pi / 4), cy + 0.22 * math.sin(a * math.pi / 4), 0.17) for a in range(8)], 0.04)
        cyl(name + "_Post", (cx, cy, 0.48), 0.21, 0.7, STEEL, n=16, r2=0.17)   # squat, tapering
        cyl(name + "_Band", (cx, cy, 0.4), 0.215, 0.05, STEEL_L, n=16)
        armor(name + "_GearBox", (cx - 0.2, cy - 0.2, 0.83), (cx + 0.2, cy + 0.2, 1.06), STEEL, pitch=0.1, s=0.035)
        box(name + "_GearLid", (cx - 0.22, cy - 0.22, 1.06), (cx + 0.22, cy + 0.22, 1.1), STEEL_D)
        s.rot = empty(name + "_Rotor"); s.rot.location = (cx, cy, 0); bpy.context.view_layer.update()
        cyl(name + "_Shaft", (cx, cy, 1.13), 0.07, 0.08, STEEL_L, parent=s.rot, n=12)
        cyl(name + "_Hub", (cx, cy, AZ), 0.15, 0.13, STEEL_D, parent=s.rot, n=18)
        cyl(name + "_HubCap", (cx, cy, AZ + 0.085), 0.1, 0.04, STEEL, parent=s.rot, n=18)
        studs(name + "_HubBolts", [(cx + 0.125 * math.cos(a * math.pi / 6), cy + 0.125 * math.sin(a * math.pi / 6), AZ + 0.07) for a in range(12)], 0.028, parent=s.rot)
        bpy.ops.mesh.primitive_torus_add(major_radius=RIM, minor_radius=0.035, major_segments=48, minor_segments=8, location=(cx, cy, AZ))
        o = bpy.context.object; o.name = name + "_Rim"; o.data.materials.append(mat(STEEL_D)); link(o, s.rot)   # CLOSED rim
        for k in range(6):   # always 6 open spokes; sockets fixed at the spoke ends (built at angle 0 = socket 0 at t = 0, rotor adds sgn w t + off)
            a = math.radians(k * 60); u = Vector((math.cos(a), math.sin(a), 0)); e = s.c + u * RIM
            strut(name + "_Spoke", (cx + u.x * 0.14, cy + u.y * 0.14, AZ), (e.x, e.y, AZ), 0.05, STEEL, s.rot)
            studs(name + "_SpokeRivets", [(cx + u.x * r, cy + u.y * r, AZ + 0.032) for r in (0.22, 0.33)], 0.026, parent=s.rot)
            if k in SOCKS: cyl(name + "_HingePin", (e.x, e.y, (AZ + FZ) / 2), 0.03, 0.16, STEEL_L, parent=s.rot, n=10)          # tong socket: hinge pin
            elif k in WEIGHT:                                                                                                   # Crude: plain bolted counterweight block
                q = s.c + u * (RIM - 0.06); v = Vector((-u.y, u.x, 0))
                cw = box(name + "_Weight", (-0.13, -0.1, -0.09), (0.13, 0.1, 0.09), STEEL_L, s.rot); cw.location = (q.x, q.y, AZ + 0.03); cw.rotation_euler = (0, 0, a)   # sits on the spoke end, reads from above
                studs(name + "_WeightBolts", [(q.x + v.x * d2, q.y + v.y * d2, AZ + 0.125) for d2 in (-0.06, 0.06)], 0.035, parent=s.rot)
            else:                                                                                                               # empty socket: bare bolted lug
                box(name + "_Lug", (e.x - 0.045, e.y - 0.045, AZ - 0.07), (e.x + 0.045, e.y + 0.045, AZ - 0.02), STEEL_D, s.rot)
                studs(name + "_LugBolt", [(e.x, e.y, AZ - 0.08)], 0.03, parent=s.rot)
        s.T = []
        for i, k in enumerate(SOCKS):
            fz = FZ - (0.04 if (NT == 6 and k % 2) else 0.0)                                                                  # 6 tongs: alternate finger heights so folded fingers clear
            fing = box(name + "_Finger", (0, -0.025, -0.02), (1.0, 0.025, 0.02), STEEL)                                       # scaled in x to the hinge-tip length
            fing.data.transform(Matrix.Translation((0.5, 0, 0))); fing.location = (0, 0, 0)                                     # mesh runs 0..1 from the hinge
            knuck = cyl(name + "_Knuckle", (0, 0, 0), 0.035, 0.06, STEEL_D, n=10)
            rod = cyl(name + "_Rod", (0, 0, 0), 0.02, 1.0, STEEL_L, n=8, metal=0.8, rough=0.3)
            tg = empty(name + "_Tongs%d" % i); box(name + "_TongHead", (-0.09, -0.06, 0.15), (0.09, 0.06, 0.19), STEEL_D, tg)
            jaws = [box(name + "_Jaw", (-0.02, -0.035, 0.0), (0.02, 0.035, 0.17), STRIPE, tg) for _ in (-1, 1)]               # stripe: the pinch point only
            s.T.append(dict(k=k, fz=fz, fing=fing, knuck=knuck, rod=rod, tg=tg, jaws=jaws))
        s.S = {"g": s.c + Vector((math.cos(math.radians(back)), math.sin(math.radians(back)), 0)) * REACH,
               "d": s.c + Vector((math.cos(math.radians(drop)), math.sin(math.radians(drop)), 0)) * REACH}
    def hinge_ang(s, t, k): return s.sgn * OMEGA * (t - s.t0) + s.off + k * 60.0
    def rel(s, a, st): return s.sgn * wrap(a - st)   # degrees past the station, in the turning direction
    def tip(s, a, fz):
        H = s.c + Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0)) * RIM
        fa = math.radians(a - s.sgn * FOLD); F = s.c + Vector((math.cos(fa), math.sin(fa), 0)) * RIM     # folded: tip on the rim, behind the socket
        T = Vector(F)
        for key, st in (("g", s.g), ("d", s.d)):
            r = s.rel(a, st); e = ss(-75, -30, r) if r < -30 else (1.0 if r <= 25 else 1 - ss(25, 65, r))
            if -75 < r < 65: T += (s.S[key] - F) * e
        v = T - H; v.z = 0
        if v.length > LF: v = v.normalized() * LF
        p = H + v; p.z = fz; H.z = fz; return H, p
    def gz(s, a):
        z = REST
        for st, lo in ((s.g, s.zg), (s.d, s.zd)):
            r = s.rel(a, st)
            if -28 < r < 24: z = REST + (lo - REST) * (ss(-28, -12, r) if r < -12 else (1.0 if r <= 8 else 1 - ss(8, 24, r)))
        return z
    def grip(s, a, fz=FZ):
        H, p = s.tip(a, fz); return Vector((p.x, p.y, s.gz(a)))
    def pose(s, t):
        a0 = s.sgn * OMEGA * (t - s.t0) + s.off; s.rot.rotation_euler = (0, 0, math.radians(a0))
        for d in s.T:
            a = s.hinge_ang(t, d["k"]); H, p = s.tip(a, d["fz"]); g = Vector((p.x, p.y, s.gz(a)))
            v = p - H; L = max(0.02, v.length); ang = math.atan2(v.y, v.x)
            d["fing"].location = H; d["fing"].rotation_euler = (0, 0, ang); d["fing"].scale = (L, 1, 1)
            d["knuck"].location = p
            top = g.z + 0.19; d["rod"].location = (p.x, p.y, (top + p.z) / 2); d["rod"].scale = (1, 1, max(0.01, p.z - top))
            d["tg"].location = g; d["tg"].rotation_euler = (0, 0, ang)
            sweep = (s.sgn * (a - (s.g - 2 * s.sgn))) % 360.0; hold = sweep < s.turn            # tongs close at the grab, open at the drop
            w = JAW_HOLD if hold else JAW_OPEN
            for j, sx in zip(d["jaws"], (-1, 1)): j.location = (sx * w, 0, 0.085)
    def carry(s, dt):
        """item gripped at dt = 0 (hinge 2 deg short of the back station); rides `turn` degrees; returns None once let go"""
        sweep = OMEGA * dt
        if sweep < s.turn: return s.grip(s.g - 2 * s.sgn + s.sgn * sweep) + Vector((0, 0, 0.02))
        return None
    def dur(s): return s.turn / OMEGA
    def grabs(s, t0, t1):
        k0 = math.floor((t0 - s.ph) / P); return [s.ph + k * P for k in range(k0, k0 + int((t1 - t0) / P) + 2)]

def ustation(pt):
    pt = Vector(pt); best = min(range(int(TOT * 200)), key=lambda k: (path(k / 200.0)[0].to_2d() - pt.to_2d()).length); return best / 200.0
HS = V * P / 2                                   # ore spacing: two ores per grab interval
USA, USB = ustation((1.0, 0.0)), ustation((3.5, 3.0))
def bin_(name, x, y):
    e = empty(name); tub(name, 0.4, 0.4, 0.05, 0.45, e); mound(name + "_Ore", 0.4, 0.4, 0.47, e, k=1.2); e.location = (x, y, 0); return e
bin_("BinA", 1.0, 2.0); bin_("BinB", 1.5, 3.0)
def ph0(back): return ((-(back + 2)) / OMEGA) % P              # unshifted first grab time of a clockwise unit (sgn -1, off 0)
TA_ = Turntable("TTA", 1.0, 1.0, -90.0, 90.0, BZ, 0.5, t0=((USA - HS) / V - ph0(-90.0)) % P)        # beside the straight: grabs the odd ores at slat top 0.12, drops 180 into a bin
TB_ = Turntable("TTB", 2.5, 3.0, 0.0, 180.0, BZ + RISE, 0.5, t0=(USB / V - ph0(0.0)) % P)         # beside the raised run: grabs the even ores at slat top 0.62
TTS = [TA_, TB_]

# ore heaps riding the path, HS apart; picked ones ride the tongs and drop into the bins
def orepiece(i):
    e = empty("Ore%d" % i); lumps("Ore%d_L" % i, [(0, 0, 0.07, 0.09), (0.08, 0.05, 0.05, 0.07), (-0.07, 0.05, 0.05, 0.07), (0.0, -0.08, 0.05, 0.07), (0.05, -0.04, 0.12, 0.06)], ORE, e)
    return e
NO = int(round(V * T / HS)); assert abs(NO * HS - V * T) < 1e-6 and NO % 2 == 0 and NO * HS > TOT, (NO, HS, TOT)
ORES = [orepiece(i) for i in range(NO)]
def frame(t):
    lay(t)
    for T_ in TTS: T_.pose(t)
    for i, e in enumerate(ORES):
        u = (i * HS + V * t) % (NO * HS); T_, us = (TA_, USA) if i % 2 else (TB_, USB)
        if u > us:
            dt = (u - us) / V; q = T_.carry(dt)
            if q is None:
                tf = dt - T_.dur()
                if tf < 0.2: e.location = lerp(T_.grip(T_.d - 2 * T_.sgn), (T_.S["d"].x, T_.S["d"].y, 0.45), ss(0, 0.2, tf)); continue
                e.location = (0, 0, -5); continue
            e.location = q; continue
        if u > TOT - 0.05: e.location = (0, 0, -5); continue
        q, tg = path(u); e.location = q; e.rotation_euler = (0, 0, math.atan2(tg.y, tg.x) + i)

# ================= light, cameras, render =================
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.24, 0.19, 0.16, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.7
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.6; sun.color = (1.0, 0.82, 0.62); sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(58), 0, math.radians(-50))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 24; sc.view_settings.view_transform = "AgX"
try: sc.eevee.use_raytracing = True
except AttributeError: pass
CEN = Vector((2.3, 1.5, 0.35))
def cam(name, loc, look, lens=24):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 200; co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); return co
orb = cam("C_orbit", (0, 0, 0), CEN, 26)
def orbit(k):
    a = math.radians(-120 + 360 * k / NF); orb.location = CEN + Vector((6.4 * math.cos(a), 6.4 * math.sin(a), 2.6))
    orb.rotation_euler = (CEN - orb.location).to_track_quat("-Z", "Y").to_euler()
STILLS = {"straight": cam("C_straight", (-1.3, -3.5, 1.7), (1.5, 0.0, 0.3), 28),
          "corner": cam("C_corner", (5.4, -1.7, 1.6), (3.2, 0.3, 0.2), 30),
          "ramp": cam("C_ramp", (6.0, 1.2, 1.2), (3.5, 2.2, 0.45), 28),
          "tt_straight": cam("C_ttA", (-1.0, -2.4, 2.1), (1.0, 0.6, 0.55), 26),
          "tt_raised": cam("C_ttB", (5.7, 1.2, 2.3), (3.0, 3.0, 0.8), 26)}
TSTILL = {"straight": 0.3, "corner": 0.3, "ramp": 0.3, "tt_straight": TA_.ph + 0.01, "tt_raised": TB_.ph + 0.01}   # tong down on the ore at each station
yaw, pitch = math.radians(45), math.radians(35)
dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
cd = bpy.data.cameras.new("C_build"); cd.type = "ORTHO"; cd.clip_end = 200; cb_ = bpy.data.objects.new("C_build", cd); sc.collection.objects.link(cb_)
cb_.location = CEN - dvec * 40; cb_.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler(); cd.ortho_scale = 8.4
dg = None; PKZ = 0.0
for i in range(0, NF, 3):
    frame(i / GFPS); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith("TT"): PKZ = max(PKZ, max((o.matrix_world @ v.co).z for v in o.evaluated_get(dg).data.vertices))
print("TT PEAK", round(PKZ, 3), flush=True)
json.dump({"turn_s": TURN, "tongs": NT, "hub_z": AZ, "tt_peak_z": round(PKZ, 3), "grab_z": {"straight": BZ, "raised": BZ + RISE},
           "rest_tong_z": round(REST, 3), "rim_r": RIM, "tong_head_w": round(HEADW, 3)}, open(os.path.join(HERE, "meta_%s.json" % SUF), "w"), indent=1)
frame(0.0); print("OBJECTS", len(bpy.data.objects), "PATH m", round(TOT, 2), "SLAT speeds", [round(p.vs, 3) for p in PIECES], flush=True)
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND)
sc.render.resolution_percentage = 100
sc.camera = cb_; sc.render.resolution_x, sc.render.resolution_y = 960, 600; sc.render.filepath = ISO; bpy.ops.render.render(write_still=True)
sc.render.resolution_x, sc.render.resolution_y = 1280, 720
for k, c in STILLS.items():
    frame(TSTILL[k]); sc.camera = c; sc.render.filepath = os.path.join(HERE, "still_%s_%s.png" % (k, SUF)); bpy.ops.render.render(write_still=True)
sc.camera = orb; sc.render.resolution_x, sc.render.resolution_y = 960, 540
for i in ([0, 30] if QUICK else range(NF)):
    frame(i / GFPS); orbit(i); sc.render.filepath = os.path.join(FDIR, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
print("FRAMES DONE", round(time.time() - T0, 1), "s", flush=True)
