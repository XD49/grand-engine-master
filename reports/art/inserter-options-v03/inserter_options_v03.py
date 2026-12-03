"""Inserter options mock-up v03 = v02 + GM round 2: the D (Nodder) close-up camera sits square to the beam's rocking plane (side-on silhouette).
A, B, C passed in v02 and are not re-rendered.
v02 = v01 + GM round 1 presentation fixes (designs unchanged):
  close-up hero frame per option at mid-transfer with the grey-box Master beside the inserter and a 1.6 m gauge line,
  close-up 5.4 s loops (wide loops kept as a second set), max-height check printed, Ram housing bolted to a bed + tie plate with its cylinder and rod exposed.
v01 brief: four ways to move items belt -> 2x2 machine -> belt, same style as logistics v03.
  A Jib    : short swing crane, hook + tongs, swings 180 deg
  B Ram    : squat cylinder box, a telescoping ram punches the item straight across (eject ports on the machine), engine-beat rhythm
  C Wheel  : upright wheel with SIX buckets turning steadily, scoops at the bottom, tips out past the top into a chute
  D Nodder : see-saw beam on a post, tongs one end, counterweight the other, dips, rocks over in the vertical plane, drops
Common: flat walkable riveted slat belts in and out (flush top, ankle-high rails, rollers at the ends), reach 1, 0.9 s per item,
everything under 1.6 m, forged grey bolted steel, stripe only at danger + hand points (rims bare steel), frost + ash, ore heaped,
grey-box Master = PLACEHOLDER. Loop = 6 items = 5.4 s, seamless.
Run: blender.exe -b --factory-startup --python reports/art/inserter-options-v03/inserter_options_v03.py -- <A|B|C|D> [quick]
Writes (refuses to overwrite): PH_Inserter_options_v02_<opt>.blend, frames_v02_<opt>/ (wide third person 960x540), frames_close_v02_<opt>/ (close-up 960x540),
close_v02_<opt>.png (hero close-up at mid-transfer, 1280x720), iso_v02_<opt>.png (build view 960x600), meta_v02_<opt>.json (max heights, gauge label pixel)
"""
import bpy, bmesh, os, sys, math, time, random, json
from bpy_extras.object_utils import world_to_camera_view
from mathutils import Vector
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OPT = ARGS[0].upper() if ARGS else "A"; QUICK = "quick" in ARGS
assert OPT == "D", "v03 only re-shoots D"
SUF = ("quick_" if QUICK else "") + "v03_" + OPT
BLEND = os.path.join(HERE, "PH_Inserter_options_%s.blend" % SUF); FDIR = os.path.join(HERE, "frames_%s" % SUF); ISO = os.path.join(HERE, "iso_%s.png" % SUF)
FDIRC = os.path.join(HERE, "frames_close_%s" % SUF); CLOSE = os.path.join(HERE, "close_%s.png" % SUF); META = os.path.join(HERE, "meta_%s.json" % SUF)
if not QUICK and any(os.path.exists(p) for p in (BLEND, FDIR, ISO, FDIRC, CLOSE, META)): sys.exit("exists: never overwrite, bump the version")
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
    ring(name + "_Rim", -sx - 0.05, -sy - 0.05, sx + 0.05, sy + 0.05, z1, z1 + 0.035, 0.1, STEEL_L, parent)   # GM r2 note: rims bare steel
    pts = []; e = wall + 0.02
    for z in (z1 - 0.05, z0 + 0.03):
        for x in run(-sx + 0.08, sx - 0.08, 0.12): pts += [(x, -sy - e, z), (x, sy + e, z)]
        for y in run(-sy + 0.08, sy - 0.08, 0.12): pts += [(-sx - e, y, z), (sx + e, y, z)]
    studs(name + "_Rivets", pts, 0.04, parent=parent)


# ================= scene common to all options =================
P, LOOP, BV = 0.9, 5.4, 1.0          # 0.9 s per item, loop = 6 items, belt speed 1 m/s
BZ = 0.12                            # belt top (flush, walkable)
box("Ground", (-40, -40, -0.05), (40, 40, 0), GROUND)
for i in range(40):
    x, y = rnd.uniform(-8, 16), rnd.uniform(-8, 16); s = rnd.uniform(0.1, 0.4)
    if math.hypot(x - 1.5, y - 2.6) < 6.5: continue
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=1, location=(x, y, 0)); o = bpy.context.object
    o.scale = (s * rnd.uniform(1.5, 3.0), s * rnd.uniform(1.0, 2.0), s * 0.45); o.rotation_euler = (0, 0, rnd.uniform(0, 3))
    o.data.materials.append(mat(rnd.choice(("#DCE2E8", "#C9D0D7", "#6E6A66", "#5E5A55")), metal=0, rough=0.9))
cyl("Engine_Tower", (2, 18, 7), 2.6, 14, STEEL_D, n=12, r2=1.8); cyl("Engine_Ring", (2, 18, 9), 2.45, 0.35, GLOW, n=12, metal=0, emit=3.0)
cyl("Engine_Cap", (2, 18, 14.3), 2.0, 0.8, STEEL, n=12)
for (x, y, h, r) in ((24, -6, 9, 2.4), (28, 2, 13, 3.0), (20, 22, 11, 2.6), (-6, 24, 9, 2.4), (30, 16, 12, 3.2), (6, 26, 10, 2.6)):
    cyl("Spire", (x, y, h / 2), r, h, "#4A4642", n=7, r2=0.25, metal=0, rough=0.95)
    cyl("Spire_Frost", (x, y, 0.4), r * 1.25, 0.8, "#D2D8DE", n=7, r2=r * 0.9, metal=0, rough=0.9)

# ---- flat walkable riveted slat belts: flush top, ankle-high rails, rollers at the ends ----
SLATS = []
def belt(name, x0, x1, y, w=0.8, gap=None):
    """gap = (side, xa, xb): leave that rail open where a ram pushes items across"""
    hw = w / 2; pts = []
    for s in (-1, 1):
        box(name + "_Channel", (x0, y + s * hw - 0.05 * (s > 0), 0), (x1, y + s * hw + 0.05 * (s < 0), BZ - 0.01), STEEL_D)   # side channels
        segs = [(x0, gap[1]), (gap[2], x1)] if (gap and gap[0] == s) else [(x0, x1)]
        for (a, b) in segs: box(name + "_Rail", (a, y + s * (hw + 0.02) - 0.02, BZ), (b, y + s * (hw + 0.02) + 0.02, BZ + 0.09), STEEL)       # ankle-high rail
        pts += [(x, y + s * (hw + 0.045), BZ + 0.045) for x in run(x0 + 0.1, x1 - 0.1, 0.3)]
        for x in run(x0 + 0.2, x1 - 0.2, 1.2): box(name + "_Foot", (x - 0.05, y + s * hw - 0.06, 0), (x + 0.05, y + s * hw + 0.06, 0.03), STEEL_D)
    studs(name + "_Rivets", pts, 0.035)
    for x in (x0 + 0.08, x1 - 0.08): cyl(name + "_Roller", (x, y, BZ - 0.06), 0.06, w - 0.04, STEEL_L, axis="Y", n=12)
    n = int((x1 - x0 - 0.2) / 0.25)
    for i in range(n): SLATS.append((box(name + "_Slat", (-0.1, y - hw + 0.03, BZ - 0.025), (0.1, y + hw - 0.03, BZ), STEEL_L), x0 + 0.12, x1 - 0.12))
belt("BeltIn", -5.6, 1.5, 0.0, gap=(1, 0.66, 1.34) if OPT == "B" else None); belt("BeltOut", 1.5, 8.2, 5.0, gap=(-1, 1.66, 2.34) if OPT == "B" else None)
# feed bin at the start of the in-belt, catch bin at the end of the out-belt
fb = empty("FeedBin"); tub("FeedBin", 0.45, 0.45, 0.55, 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, 1.02, fb, k=1.6)
lattice("FeedBin_Frame", -0.38, -0.38, 0.38, 0.38, 0, 0.5, t=0.045, bay=0.5, parent=fb); fb.location = (-5.9, 0, 0)
cb = empty("CatchBin"); tub("CatchBin", 0.45, 0.5, 0.05, 0.5, cb); barstack("CatchBin_Bars", 0.3, cb, rows=(3, 2), L=0.5); cb.location = (8.65, 5.0, 0)
def slats(t):
    for i, (o, a, b) in enumerate(SLATS):
        L = b - a; o.location.x = a + ((i * 0.25 + BV * t) % L)

# ---- the 2 x 2 machine (same as logistics v03; bare steel trim, stripe only on the press head + handle) ----
armor("Mach_Body", (0.55, 1.55, 0), (2.45, 3.45, 0.55), pitch=0.15)
box("Mach_Deck", (0.53, 1.53, 0.55), (2.47, 3.47, 0.62), STEEL_D)
for (a, b) in (((0.68, 1.68), (1.32, 1.74)), ((0.68, 2.26), (1.32, 2.32)), ((0.68, 1.68), (0.74, 2.32)), ((1.26, 1.68), (1.32, 2.32))):
    box("Mach_Hopper", (a[0], a[1], 0.62), (b[0], b[1], 0.92), STEEL_D)
studs("Mach_HopperBolts", [(x, y, 0.9) for x in (0.71, 1.29) for y in run(1.71, 2.29, 0.14)], 0.04)
armor("Mach_Press", (0.65, 2.65, 0.62), (1.35, 3.35, 1.45), pitch=0.14); box("Mach_PressCap", (0.62, 2.62, 1.45), (1.38, 3.38, 1.52), STEEL_D)
press = box("Mach_PressHead", (0.8, 2.5, 0.75), (1.2, 2.66, 1.05), STRIPE)
cyl("Mach_Stack", (2.2, 2.2, 1.0), 0.11, 0.8, STEEL_D); cyl("Mach_StackCap", (2.2, 2.2, 1.43), 0.16, 0.08, STEEL)
box("Mach_Tray", (1.68, 2.68, 0.62), (2.32, 3.32, 0.66), STEEL_D)
box("Mach_Window", (1.6, 1.54, 0.18), (2.1, 1.56, 0.42), GLOW, metal=0, rough=0.5, emit=2.5)
box("Mach_Handle", (2.46, 2.2, 0.3), (2.49, 2.5, 0.34), STRIPE)

# ---- grey-box Master (PLACEHOLDER, labelled in the outputs) ----
MX, MY = 0.0, 0.0; GB = "#7A7A78"; MST = empty("Master")
cyl("Master_Body", (MX, MY, 0.66), 0.34, 1.32, GB, parent=MST, n=10, r2=0.17, metal=0, rough=0.9)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.24, location=(MX, MY, 1.38)); o = bpy.context.object; o.scale = (0.9, 1.25, 0.6)
o.data.materials.append(mat(GB, metal=0, rough=0.9)); link(o, MST)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.17, location=(MX, MY, 1.62)); o = bpy.context.object; o.data.materials.append(mat(GB, metal=0, rough=0.9)); link(o, MST)
h = cyl("Master_Hood", (MX - 0.16, MY, 1.7), 0.15, 0.32, GB, n=8, r2=0.0, metal=0, rough=0.9); h.rotation_euler = (0, math.radians(-62), 0); link(h, MST)
MST.location = (-2.3, -1.4, 0)   # wide view spot; the close-up moves him beside the inserter

# ---- item pools: ore heaps (lighter than the steel) and pale bars ----
def orepiece(i):
    e = empty("OreItem%d" % i); lumps("OreItem%d_L" % i, [(0, 0, 0.07, 0.09), (0.08, 0.05, 0.05, 0.07), (-0.07, 0.05, 0.05, 0.07), (0.0, -0.08, 0.05, 0.07), (0.05, -0.04, 0.12, 0.06)], ORE, e)
    return e
ORES = [orepiece(i) for i in range(16)]
BARS = []
for i in range(16):
    e = empty("BarItem%d" % i); box("BarItem%d_B" % i, (-0.16, -0.06, 0), (0.16, 0.06, 0.09), PALE, e, metal=0.7, rough=0.3); BARS.append(e)
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)
def lerp(a, b, u): return Vector(a).lerp(Vector(b), u)
def arc(a, b, u, hgt): p = lerp(a, b, u); p.z += hgt * math.sin(math.pi * u); return p

# in: ore reaches the pick point (1, 0) at tk = k P + IN0; out: a bar is ready at the out pick point at tj = j P + OUT0
IN0, OUT0 = 0.0, 0.45
PICK_IN, HOP = Vector((1.0, 0.0, BZ)), Vector((1.0, 2.0, 0.7))
TRAY, DROP_OUT = Vector((2.0, 3.0, 0.66)), Vector((2.0, 5.0, BZ))

# ================= the four options =================
class Jib:
    """A: short swing crane, hook drops, lifts, swings 180 deg about the mast, lowers, releases"""
    def __init__(s, name, x, y, pick, drop):
        s.x, s.y, s.pick, s.drop = x, y, pick, drop
        armor(name + "_Base", (x - 0.28, y - 0.28, 0), (x + 0.28, y + 0.28, 0.12), STEEL_D, edges=False, patch=False, pitch=0.12)
        cyl(name + "_Post", (x, y, 0.65), 0.1, 1.05, STEEL); cyl(name + "_Flange", (x, y, 0.16), 0.16, 0.05, STEEL_D)
        studs(name + "_FlangeBolts", [(x + 0.13 * math.cos(a * math.pi / 4), y + 0.13 * math.sin(a * math.pi / 4), 0.195) for a in range(8)], 0.04)
        s.piv = empty(name + "_Pivot"); s.piv.location = (x, y, 0); bpy.context.view_layer.update()
        armor(name + "_Housing", (x - 0.16, y - 0.16, 1.15), (x + 0.16, y + 0.16, 1.4), STEEL, s.piv, pitch=0.1, s=0.035, patch=False)
        cyl(name + "_Crank", (x + 0.19, y, 1.27), 0.05, 0.08, STRIPE, axis="X", parent=s.piv)
        box(name + "_Boom", (x - 0.055, y - 0.88, 1.25), (x + 0.055, y + 0.1, 1.36), STEEL, s.piv)
        box(name + "_BoomTip", (x - 0.06, y - 1.05, 1.245), (x + 0.06, y - 0.88, 1.365), STRIPE, s.piv)
        studs(name + "_BoomRivets", [(x + sx * 0.075, yy, z) for sx in (-1, 1) for yy in run(y - 0.85, y + 0.06, 0.12) for z in (1.28, 1.33)], 0.03, parent=s.piv)
        s.rope = cyl(name + "_Rope", (0, 0, 0), 0.015, 1.0, CABLE, metal=0.8)
        s.hook = empty(name + "_Hook"); box(name + "_HookBlock", (-0.1, -0.1, -0.04), (0.1, 0.1, 0.04), STRIPE, s.hook)
        for k in (-1, 1): box(name + "_Tong", (k * 0.09 - 0.02, -0.03, -0.16), (k * 0.09 + 0.02, 0.03, -0.04), STEEL_D, s.hook)
    def state(s, u):
        lo, hi, dr = s.pick.z + 0.2, 1.0, s.drop.z + 0.25
        if u < 0.12: a, h = 0.0, lo
        elif u < 0.5: a, h = 180 * ss(0.25, 0.5, u), lo + (hi - lo) * ss(0.12, 0.25, u)
        elif u < 0.6: a, h = 180.0, hi + (dr - hi) * ss(0.5, 0.58, u)
        else: a, h = 180 * (1 - ss(0.62, 0.95, u)), dr + (hi - dr) * ss(0.6, 0.72, u) + (lo - hi) * ss(0.88, 1.0, u)
        tip = Vector((s.x, s.y, 0)) + Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)) * 0.97
        return a, Vector((tip.x, tip.y, h))
    def pose(s, t, ph):
        a, hk = s.state(((t - ph) % P) / P); s.piv.rotation_euler = (0, 0, math.radians(a))
        s.hook.location = hk; s.hook.rotation_euler = (0, 0, math.radians(a))
        s.rope.location = (hk.x, hk.y, (1.25 + hk.z) / 2); s.rope.scale = (1, 1, max(0.01, 1.25 - hk.z))
    def carry(s, dt):
        u = dt / P
        if u < 0.6: return s.state(u)[1] - Vector((0, 0, 0.2))
        if u < 0.72: return lerp(s.state(0.6)[1] - Vector((0, 0, 0.2)), s.drop, ss(0.6, 0.72, u))
        return None
class Ram:
    """B: squat cylinder box, a telescoping ram punches the item straight across (no swing), then pulls back; fires on the beat"""
    def __init__(s, name, x, y0, y1, ylo, z, side=0.0, carry_to=None):
        """ram travels along +Y from y0 (retracted) to y1; the housing sits behind y0 (ylo .. y0); side = x offset of the barrel"""
        s.x, s.y0, s.y1, s.z = x, y0, y1, z
        bx = x + side
        armor(name + "_Bed", (bx - 0.3, ylo, 0), (bx + 0.3, y0 - 0.02, 0.1), STEEL_D, pitch=0.13, s=0.04, edges=False, patch=False)   # bolted bed, cylinder sits on top
        armor(name + "_Tie", (bx - 0.3, y0 - 0.02, 0), (bx + 0.3, y0 + 0.3, 0.05), STEEL_D, pitch=0.1, s=0.035, edges=False, patch=False)   # tie plate under the belt / machine frame
        studs(name + "_Anchors", [(bx + sx * 0.24, yy, 0.12) for sx in (-1, 1) for yy in run(ylo + 0.06, y0 + 0.24, 0.18)], 0.06)
        for yy in (ylo + 0.1, y0 - 0.14):
            box(name + "_Saddle", (bx - 0.2, yy - 0.05, 0.1), (bx + 0.2, yy + 0.05, z + 0.12), STEEL)
            box(name + "_Strap", (bx - 0.17, yy - 0.04, z + 0.12), (bx + 0.17, yy + 0.04, z + 0.29), STEEL_L)
        cyl(name + "_Gland", (bx, y0 - 0.04, z + 0.12), 0.17, 0.06, STEEL_L, axis="Y", n=14)
        cyl(name + "_Barrel", (bx, (ylo + y0) / 2, z + 0.12), 0.14, y0 - ylo - 0.04, STEEL_D, axis="Y", n=14)
        for yy in run(ylo + 0.06, y0 - 0.08, 0.2): cyl(name + "_Hoop", (bx, yy, z + 0.12), 0.155, 0.04, STEEL_L, axis="Y", n=14)
        s.rod1 = cyl(name + "_Rod1", (0, 0, 0), 0.07, 1.0, STEEL_L, axis="Y", n=12, metal=0.8, rough=0.3)
        s.rod2 = cyl(name + "_Rod2", (0, 0, 0), 0.05, 1.0, STEEL_L, axis="Y", n=12, metal=0.8, rough=0.3)
        s.head = empty(name + "_Head"); box(name + "_HeadPlate", (-0.28, -0.03, -0.15), (0.28, 0.03, 0.15), STRIPE, s.head)
        if side: box(name + "_HeadArm", (min(0, side) - 0.05, -0.03, -0.04), (max(0, side) + 0.05, 0.03, 0.04), STEEL_D, s.head)
        s.bx, s.ylo = bx, ylo
    def hy(s, u):
        if u < 0.3: return s.y0 + (s.y1 - s.y0) * (min(1, u / 0.3) ** 2)     # punch: accelerates into the stroke
        if u < 0.4: return s.y1
        return s.y1 + (s.y0 - s.y1) * ss(0.4, 0.92, u)
    def pose(s, t, ph):
        y = s.hy(((t - ph) % P) / P); s.head.location = (s.x, y, s.z + 0.12)
        for r, f in ((s.rod1, 0.0), (s.rod2, 0.5)):
            a = s.ylo + 0.1 + (y - s.ylo - 0.1) * f; b = y
            r.location = (s.bx, (a + b) / 2, s.z + 0.12); r.scale = (1, 1, max(0.01, b - a))
    def carry_y(s, dt, ystart):
        return max(ystart, s.hy(min(dt / P, 0.3)) + 0.05) if dt / P < 0.35 else None
class Wheel:
    """C: upright bucket wheel, SIX buckets (never four), turning steadily: scoops low on the feed side, tips out over the far side"""
    def __init__(s, name, x, cy, cz, R, phis, phit, ph, z0=0.0):
        s.x, s.cy, s.cz, s.R, s.phis, s.phit, s.ph = x, cy, cz, R, phis, phit, ph; s.w = 360.0 / (6 * P)     # 6 buckets per turn, one per 0.9 s
        for sx in (-1, 1):   # A-frame legs both sides to the axle
            for sy in (-1, 1): strut(name + "_Leg", (x + sx * 0.3, cy + sy * 0.55, z0), (x + sx * 0.3, cy, cz), 0.06)
            strut(name + "_Tie", (x + sx * 0.3, cy - 0.32, z0 + (cz - z0) * 0.42), (x + sx * 0.3, cy + 0.32, z0 + (cz - z0) * 0.42), 0.045, STEEL)
            box(name + "_Foot", (x + sx * 0.3 - 0.08, cy - 0.65, z0), (x + sx * 0.3 + 0.08, cy + 0.65, z0 + 0.05), STEEL_D)
        cyl(name + "_Axle", (x, cy, cz), 0.04, 0.7, STEEL_L, axis="X", n=10)
        s.rot = empty(name + "_Rotor"); s.rot.location = (x, cy, cz); bpy.context.view_layer.update()
        for ox in (-0.2, 0.2):
            bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=0.035, major_segments=36, minor_segments=6, location=(x + ox, cy, cz), rotation=(0, math.pi / 2, 0))
            o = bpy.context.object; o.name = name + "_Rim"; o.data.materials.append(mat(STEEL_D)); link(o, s.rot)
            for i in range(6):
                a = math.radians(i * 60); strut(name + "_Spoke", (x + ox, cy, cz), (x + ox, cy - R * math.sin(a), cz - R * math.cos(a)), 0.04, STEEL, s.rot)
        cyl(name + "_Hub", (x, cy, cz), 0.11, 0.5, STEEL_D, axis="X", parent=s.rot, n=12)
        studs(name + "_HubBolts", [(x + ox, cy + 0.07 * math.cos(a * math.pi / 3), cz + 0.07 * math.sin(a * math.pi / 3)) for ox in (-0.26, 0.26) for a in range(6)], 0.035, parent=s.rot)
        s.B = []
        for i in range(6):
            e = empty(name + "_Bkt%d" % i); tub(name + "_Bkt%d" % i, 0.15, 0.12, -0.1, 0.06, e); box(name + "_Lip", (-0.16, 0.12, 0.05), (0.16, 0.16, 0.08), STRIPE, e); s.B.append(e)
    def at(s, phi):
        r = math.radians(phi); return Vector((s.x, s.cy - s.R * math.sin(r), s.cz - s.R * math.cos(r)))
    def ang(s, i, t): return (s.phis + s.w * (t - s.ph) + i * 60) % 360
    def pose(s, t, ph=None):
        a0 = s.w * (t - s.ph); s.rot.rotation_euler = (math.radians(-a0), 0, 0)
        for i, b in enumerate(s.B):
            phi = s.ang(i, t); b.location = s.at(phi)
            d = (phi - s.phit) % 360; tilt = 80 * (ss(0, 12, d) if d < 40 else 1 - ss(40, 70, d)) if d < 70 else 0
            b.rotation_euler = (math.radians(-tilt), 0, 0)
    def carry(s, dt, src, dst):
        if dt < 0.12: return lerp(src, s.at(s.phis + s.w * dt), dt / 0.12)
        phi = s.phis + s.w * dt
        if phi < s.phit: return s.at(phi) + Vector((0, 0, -0.02))
        tf = (phi - s.phit) / s.w
        if tf < 0.35: return arc(s.at(s.phit), dst, tf / 0.35, 0.03)
        return None
class Nodder:
    """D: see-saw beam on a post, tongs on one end, counterweight on the other: dips, grips, rocks up and over in the vertical plane, drops"""
    def __init__(s, name, x, y, thp, thd, L=0.8, PZ=0.75):
        s.x, s.y, s.thp, s.thd, s.L, s.PZ = x, y, thp, thd, L, PZ
        lattice(name + "_Post", x - 0.12, y - 0.12, x + 0.12, y + 0.12, 0, PZ - 0.08, t=0.045, bay=0.34)
        armor(name + "_Base", (x - 0.26, y - 0.26, 0), (x + 0.26, y + 0.26, 0.1), STEEL_D, edges=False, patch=False, pitch=0.12)
        for sx in (-1, 1): box(name + "_Cheek", (x + sx * 0.13 - 0.03, y - 0.1, PZ - 0.14), (x + sx * 0.13 + 0.03, y + 0.1, PZ + 0.08), STEEL_D)
        cyl(name + "_Pin", (x, y, PZ), 0.045, 0.36, STEEL_L, axis="X", n=10)
        s.beam = empty(name + "_Beam"); armor(name + "_BeamBar", (-0.07, -0.5, -0.06), (0.07, L, 0.06), STEEL, s.beam, pitch=0.12, s=0.03, patch=False)
        box(name + "_TipCap", (-0.08, L - 0.1, -0.07), (0.08, L + 0.02, 0.07), STRIPE, s.beam)
        box(name + "_Weight", (-0.17, -0.62, -0.17), (0.17, -0.36, 0.13), STRIPE, s.beam)
        s.beam.location = (x, y, PZ)
        s.tong = empty(name + "_Tongs"); box(name + "_TongHead", (-0.07, -0.07, -0.05), (0.07, 0.07, 0.02), STEEL_D, s.tong)
        for k in (-1, 1): box(name + "_Jaw", (k * 0.1 - 0.02, -0.03, -0.17), (k * 0.1 + 0.02, 0.03, -0.04), STRIPE, s.tong)
    def th(s, u):
        if u < 0.12: return s.thp
        if u < 0.55: return s.thp + (s.thd - s.thp) * ss(0.12, 0.55, u)
        if u < 0.62: return s.thd
        return s.thd + (s.thp - s.thd) * ss(0.62, 1.0, u)
    def tip(s, th): r = math.radians(th); return Vector((s.x, s.y + s.L * math.cos(r), s.PZ + s.L * math.sin(r)))
    def pose(s, t, ph):
        th = s.th(((t - ph) % P) / P); s.beam.rotation_euler = (math.radians(th), 0, 0); s.tong.location = s.tip(th)
    def carry(s, dt, dst):
        u = dt / P
        if u < 0.6: return s.tip(s.th(u)) - Vector((0, 0, 0.2))
        if u < 0.72: return arc(s.tip(s.thd) - Vector((0, 0, 0.2)), dst, ss(0.6, 0.72, u), 0.0)
        return None

# machine input / output ports for the Ram (the systems flag: an eject port)
if OPT == "B":
    box("Port_In", (0.75, 1.52, BZ), (1.25, 1.56, 0.46), "#141414", metal=0, rough=1); box("Port_InBar", (0.72, 1.5, 0.46), (1.28, 1.57, 0.52), STRIPE)
    box("Port_Out", (1.75, 3.44, BZ), (2.25, 3.48, 0.42), "#141414", metal=0, rough=1); box("Port_OutBar", (1.72, 3.43, 0.42), (2.28, 3.5, 0.48), STRIPE)
    armor("RamIn_Plate", (0.7, 0.44, BZ - 0.06), (1.3, 1.52, BZ), STEEL_D, edges=False, patch=False, pitch=0.14, s=0.035)
    for sx in (-1, 1): box("RamIn_Guide", (1 + sx * 0.32 - 0.02, 0.44, BZ), (1 + sx * 0.32 + 0.02, 1.52, BZ + 0.1), STEEL)
    armor("RamOut_Deck", (1.65, 3.48, BZ - 0.06), (2.35, 4.58, BZ), STEEL_D, edges=False, patch=False, pitch=0.14, s=0.035)
    INS = Ram("RamIn", 1.0, -0.62, 1.45, -1.45, BZ, 0.0)
    OUTS = Ram("RamOut", 2.0, 3.62, 4.78, 2.7, BZ, 0.75)
elif OPT == "A":
    INS, OUTS = Jib("JibIn", 1.0, 1.0, PICK_IN + Vector((0, 0, 0.1)), HOP), Jib("JibOut", 2.0, 4.0, TRAY + Vector((0, 0, 0.05)), DROP_OUT + Vector((0, 0, 0.05)))
elif OPT == "C":
    INS = Wheel("WheelIn", 1.0, 0.0, 0.83, 0.61, 0.0, 200.0, IN0)   # v02: was cz 0.87 / R 0.65, peaked at 1.64 m (over the 1.6 m rule)
    OUTS = Wheel("WheelOut", 2.0, 4.0, 0.85, 0.62, 0.0, 200.0, OUT0)
    def chute(name, x, ya, za, yb, zb, w=0.36):
        L = math.hypot(yb - ya, zb - za); c = box(name, (x - w / 2, -L / 2, -0.015), (x + w / 2, L / 2, 0.015), STEEL_D)
        c.location = (x, (ya + yb) / 2, (za + zb) / 2); c.rotation_euler = (math.atan2(zb - za, yb - ya), 0, 0)
        for sx in (-1, 1):
            r = box(name + "_Side", (x + sx * w / 2 - 0.015, -L / 2, 0), (x + sx * w / 2 + 0.015, L / 2, 0.08), STEEL)
            r.location = c.location; r.rotation_euler = c.rotation_euler
    chute("WheelIn_Chute", 1.0, 0.45, 1.22, 1.85, 0.98)
    for sx in (-1, 1): strut("WheelIn_ChuteProp", (1 + sx * 0.16, 1.35, 0.62), (1 + sx * 0.16, 1.35, 1.08), 0.04)
    box("Port_Out", (1.75, 3.44, 0.3), (2.25, 3.48, 0.56), "#141414", metal=0, rough=1); box("Port_OutBar", (1.72, 3.43, 0.56), (2.28, 3.5, 0.62), STRIPE)
    chute("WheelOut_Chute", 2.0, 3.5, 0.38, 3.92, 0.22)
else:
    INS = Nodder("NodIn", 1.0, 0.95, 190.7, 25.0, L=0.98, PZ=0.55)
    OUTS = Nodder("NodOut", 2.0, 3.95, 159.2, -10.0, L=1.0, PZ=0.55)

# ================= motion =================
def items(t):
    ores, bars = [], []
    for k in range(-14, 14):
        tk = k * P + IN0; dt = t - tk
        if dt < 0:
            x = PICK_IN.x - BV * (-dt)
            if x > -5.5: ores.append(Vector((x, 0.0, BZ)))
            continue
        if OPT == "A": p = INS.carry(dt)
        elif OPT == "B":
            y = INS.carry_y(dt, 0.0); p = None if (y is None or y > 1.62) else Vector((1.0, y, BZ))
        elif OPT == "C": p = INS.carry(dt, PICK_IN, Vector((1.0, 1.95, 0.8)))
        else: p = INS.carry(dt, HOP)
        if p is not None: ores.append(p)
    for j in range(-14, 14):
        tj = j * P + OUT0; dt = t - tj
        if OPT == "B": src = Vector((2.0, 3.72, BZ))
        elif OPT == "C": src = Vector((2.0, 3.95, 0.25))
        else: src = TRAY + Vector((0, 0, 0.0))
        if -0.55 <= dt < 0:   # the bar comes out of the machine
            e = 1 - (-dt) / 0.55
            if OPT == "B": bars.append(Vector((2.0, 3.2 + (src.y - 3.2) * e, BZ))) if e > 0.45 else None
            else: bars.append(Vector((src.x, src.y - 0.25 * (1 - e), 0.42 + (src.z - 0.42) * ss(0, 0.6, e))))
            continue
        if dt < 0: continue
        if OPT == "A": p = OUTS.carry(dt); dur = 0.72 * P
        elif OPT == "B":
            y = OUTS.carry_y(dt, src.y); p = None if y is None else Vector((2.0, min(y, 4.95), BZ)); dur = 0.35 * P
        elif OPT == "C":
            p = OUTS.carry(dt, src, DROP_OUT); dur = (OUTS.phit - OUTS.phis) / OUTS.w + 0.35
        else: p = OUTS.carry(dt, DROP_OUT); dur = 0.72 * P
        if p is not None: bars.append(p); continue
        x = DROP_OUT.x + BV * (dt - dur)   # on the out-belt
        if x < 8.1: bars.append(Vector((x, DROP_OUT.y, BZ)))
    return ores, bars
def frame(t):
    slats(t); INS.pose(t, IN0); OUTS.pose(t, OUT0)
    ph = ((t - OUT0 + 0.3) % P) / P; press.location.z = 0.9 - 0.12 * math.sin(math.pi * ss(0.0, 1.0, ph / 0.5)) if ph < 0.5 else 0.9
    ores, bars = items(t)
    for pool, vis in ((ORES, ores), (BARS, bars)):
        assert len(vis) <= len(pool), (len(vis), len(pool))
        for i, o in enumerate(pool):
            hide = i >= len(vis); o.location = (0, 0, -5) if hide else vis[i]
            for c in o.children: c.hide_render = hide

# ================= light, cameras, render =================
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.24, 0.19, 0.16, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.7
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.6; sun.color = (1.0, 0.82, 0.62); sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(58), 0, math.radians(-50))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 24; sc.view_settings.view_transform = "AgX"
try: sc.eevee.use_raytracing = True
except AttributeError: pass
sc.render.resolution_x, sc.render.resolution_percentage = W, 100
yaw, pitch = math.radians(45), math.radians(35)
dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
look = Vector((1.4, 2.4, 0.4)); cd = bpy.data.cameras.new("C_build"); cd.type = "ORTHO"; cd.clip_end = 200
co = bpy.data.objects.new("C_build", cd); sc.collection.objects.link(co); co.location = look - dvec * 40
co.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler()
right = Vector((math.cos(yaw), -math.sin(yaw), 0)); up = right.cross(dvec).normalized() * -1
pts = [Vector((x, y, z)) for x in (-3.4, 6.4) for y in (-1.6, 6.0) for z in (0, 1.6)]
rr = [(p - look).dot(right) for p in pts]; uu = [(p - look).dot(up) for p in pts]
cd.ortho_scale = 0.95 * max(max(rr) - min(rr), (max(uu) - min(uu)) * W / H)
cd.shift_x = (max(rr) + min(rr)) / 2 / cd.ortho_scale; cd.shift_y = (max(uu) + min(uu)) / 2 / cd.ortho_scale
td = bpy.data.cameras.new("C_thirdperson"); td.clip_end = 200; tc = bpy.data.objects.new("C_thirdperson", td); sc.collection.objects.link(tc)
tc.location = (-2.7, -3.5, 2.7); td.lens = 22; tc.rotation_euler = (Vector((1.7, 2.6, 0.35)) - tc.location).to_track_quat("-Z", "Y").to_euler()
NF = int(round(LOOP * GFPS))
# ---- 1.6 m gauge (thin pale line at 1.6 m through the in-inserter's plane x = 1, a post down at the Master's side) ----
GZ = 1.6; GC = "#F0F0F0"
gauge = [box("Gauge_Bar", (0.99, -1.05, GZ - 0.008), (1.01, 2.1, GZ + 0.008), GC, metal=0, rough=1, emit=1.5),
         box("Gauge_Post", (0.99, -1.05, 0), (1.01, -1.03, GZ), GC, metal=0, rough=1, emit=1.5),
         box("Gauge_Arm", (1.0, -1.05, GZ - 0.008), (1.75, -1.03, GZ + 0.008), GC, metal=0, rough=1, emit=1.5)]
for g in gauge: g.hide_render = True
cc = bpy.data.cameras.new("C_close"); cc.clip_end = 200; cl = bpy.data.objects.new("C_close", cc); sc.collection.objects.link(cl)
cl.location = (-3.3, 0.55, 1.45); cc.lens = 27; cl.rotation_euler = (Vector((1.0, 0.55, 0.72)) - cl.location).to_track_quat("-Z", "Y").to_euler()   # v03: looking along +X, square to the Nodder's YZ rocking plane
HERO = {"A": 0.33, "B": 0.25, "C": 0.525, "D": 0.26}[OPT]   # v03 D: beam on the diagonal while rocking over (vertical reads as a pole side-on)   # mid-transfer: jib swinging, ram fully out, bucket tipping, nodder at the top
# ---- max height of the inserters + items over the loop (spec: everything under 1.6 m) ----
SKIP = ("Sphere", "Ground", "Engine", "Spire", "Master", "Gauge", "Mach_", "C_", "Sun", "FeedBin", "CatchBin", "Belt")
def maxz(prefixes=None):
    dg = bpy.context.evaluated_depsgraph_get(); m = {}
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith(SKIP) or o.location.z < -1: continue
        if any(c.hide_render for c in [o]): continue
        if o.parent and o.parent.name == "Master": continue
        mw = o.matrix_world; z = max((mw @ v.co).z for v in o.evaluated_get(dg).data.vertices); k = o.name.split("_")[0].rstrip("0123456789")
        m[k] = max(m.get(k, 0), z)
    return m
HZ = {}
for i in range(NF):
    frame(i / GFPS); bpy.context.view_layer.update()
    for k, v in maxz().items(): HZ[k] = round(max(HZ.get(k, 0), v), 3)
print("MAXZ", HZ, flush=True)
[frame(i / GFPS) for i in range(NF)]; frame(0.3)
print("OBJECTS", len(bpy.data.objects), flush=True)
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND)
sc.camera = co; sc.render.resolution_y = H; sc.render.filepath = ISO; bpy.ops.render.render(write_still=True)
FR = [4, 10] if QUICK else range(NF)
sc.camera = tc; sc.render.resolution_y = TH
for i in FR:
    frame(i / GFPS); sc.render.filepath = os.path.join(FDIR, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
# ---- close-up: Master beside the inserter, gauge on, hero still + loop ----
MST.location = (1.15, -1.25, 0)   # v03: same depth as the beam plane, left of the post
for g in gauge: g.hide_render = False
sc.camera = cl; sc.render.resolution_x, sc.render.resolution_y = 1280, 720
frame(HERO); bpy.context.view_layer.update(); sc.render.filepath = CLOSE; bpy.ops.render.render(write_still=True)
px = world_to_camera_view(sc, cl, Vector((1.0, -1.05, GZ)))
sc.render.resolution_x, sc.render.resolution_y = W, TH
for i in FR:
    frame(i / GFPS); sc.render.filepath = os.path.join(FDIRC, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
json.dump({"opt": OPT, "max_z": HZ, "hero_t": HERO, "gauge_label_uv": [px.x, 1 - px.y]}, open(META, "w"), indent=1)
print("FRAMES", len(FR), "DONE", round(time.time() - T0, 1), "s", flush=True)
