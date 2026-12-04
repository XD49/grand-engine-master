"""Logistics 3D mock-up v03: GM review round 1 fixes on v02 (signed look rules, look brief v03).
Same staging, three options, loop, Jib, 5 s timing and third-person view as v02. Changed:
  1 no brass and no rust: the Master's steel is forged grey, and his only colour is the yellow/black hazard stripe #F2B226 (rims, handles, booms, counterweight)
  2 bolted, not smooth: riveted plates, angle-iron corners, rivet rows, seam straps, patch plates with bolts
  3 no wood: towers, legs, props, sleepers, portal frames and the crane mast are steel lattice / angle iron
  4 cold world: frost and ash on the ground beyond the yard; the yard is a warm patch inside the frost line
  5 ore reads: ore is heaped in a mound above the bucket / cart / bin rims, lighter in value than the steel
  6 the hooded Master is a placeholder figure (labelled on the GIFs and sheet by compose_v03.py)
  (also fixed: v02 built the feed bin, pick tray, cradle and wagon at the world origin instead of their places)
  A  buckets : ore rides in buckets hanging from an overhead cable on steel lattice towers
  B  carts   : ore rides in small riveted carts on rails between tunnel portals with steel frames
  C  chutes  : ore pours from a bin on a lattice frame down a chute to a pick tray; bars slide down an out-chute into a wagon; a lattice yard crane slews behind
Run: blender.exe -b --factory-startup --python reports/art/logistics-mockup-v03/logistics_mockup_v03.py -- <A|B|C> [quick]
Writes (refuses to overwrite): PH_Logistics_mockup_v03_<opt>.blend, frames_v03_<opt>/f###.png (third person 960x540), iso_v03_<opt>.png (build-mode iso 960x600)
The GIFs and the sheet are made by compose_v03.py (labels need Pillow).
"""
import bpy, bmesh, os, sys, math, time, random
from mathutils import Vector
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OPT = ARGS[0].upper() if ARGS else "A"; QUICK = "quick" in ARGS
assert OPT in "ABC"
SUF = ("quick_" if QUICK else "") + "v03_" + OPT
BLEND = os.path.join(HERE, "PH_Logistics_mockup_%s.blend" % SUF); FDIR = os.path.join(HERE, "frames_%s" % SUF); ISO = os.path.join(HERE, "iso_%s.png" % SUF)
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
    ring(name + "_Rim", -sx - 0.05, -sy - 0.05, sx + 0.05, sy + 0.05, z1, z1 + 0.035, 0.1, STRIPE, parent)
    pts = []; e = wall + 0.02
    for z in (z1 - 0.05, z0 + 0.03):
        for x in run(-sx + 0.08, sx - 0.08, 0.12): pts += [(x, -sy - e, z), (x, sy + e, z)]
        for y in run(-sy + 0.08, sy - 0.08, 0.12): pts += [(-sx - e, y, z), (sx + e, y, z)]
    studs(name + "_Rivets", pts, 0.04, parent=parent)

# ---------------- ground: frost + ash outside, the worked yard is a warm patch inside the frost line (no tile grid) ----------------
box("Ground", (-40, -40, -0.05), (40, 40, 0), GROUND)
for (a, b) in (((-0.1, 1.2), (3.1, 3.9)), ((1.4, 3.6), (2.6, 4.5)), ((0.4, 0.5), (1.6, 1.5))):
    box("Paving", (a[0], a[1], 0), (b[0], b[1], 0.03), STONE, metal=0, rough=0.9)
for i in range(40):   # stones and frost / ash drifts beyond the yard
    x, y = rnd.uniform(-8, 16), rnd.uniform(-8, 16); s = rnd.uniform(0.1, 0.4)
    if math.hypot(x - 1.5, y - 2.6) < 6.5: continue
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=1, location=(x, y, 0)); o = bpy.context.object
    o.scale = (s * rnd.uniform(1.5, 3.0), s * rnd.uniform(1.0, 2.0), s * 0.45); o.rotation_euler = (0, 0, rnd.uniform(0, 3))
    o.data.materials.append(mat(rnd.choice(("#DCE2E8", "#C9D0D7", "#6E6A66", "#5E5A55")), metal=0, rough=0.9))
# distant engine tower + rock spires with frost on their feet
cyl("Engine_Tower", (13, 9, 7), 2.6, 14, STEEL_D, n=12, r2=1.8); cyl("Engine_Ring", (13, 9, 9), 2.45, 0.35, GLOW, n=12, metal=0, emit=3.0)
cyl("Engine_Cap", (13, 9, 14.3), 2.0, 0.8, STEEL, n=12)
for (x, y, h, r) in ((24, -6, 9, 2.4), (28, 2, 13, 3.0), (20, 22, 11, 2.6), (-6, 24, 9, 2.4), (30, 16, 12, 3.2), (6, 26, 10, 2.6)):
    cyl("Spire", (x, y, h / 2), r, h, "#4A4642", n=7, r2=0.25, metal=0, rough=0.95)
    cyl("Spire_Frost", (x, y, 0.4), r * 1.25, 0.8, "#D2D8DE", n=7, r2=r * 0.9, metal=0, rough=0.9)

# ---------------- machine, 2 x 2 tiles (x 1..2, y 2..3): hopper on (1,2), press on (1,3), out tray on (2,3) ----------------
armor("Mach_Body", (0.55, 1.55, 0), (2.45, 3.45, 0.55), pitch=0.15)
box("Mach_Deck", (0.56, 1.56, 0.55), (2.44, 3.44, 0.6), STEEL_D); ring("Mach_Trim", 0.53, 1.53, 2.47, 3.47, 0.55, 0.62, 0.09)
for (a, b) in (((0.68, 1.68), (1.32, 1.74)), ((0.68, 2.26), (1.32, 2.32)), ((0.68, 1.68), (0.74, 2.32)), ((1.26, 1.68), (1.32, 2.32))):
    box("Mach_Hopper", (a[0], a[1], 0.62), (b[0], b[1], 0.92), STEEL_D)
studs("Mach_HopperBolts", [(x, y, 0.9) for x in (0.71, 1.29) for y in run(1.71, 2.29, 0.14)], 0.04)
armor("Mach_Press", (0.65, 2.65, 0.62), (1.35, 3.35, 1.7), pitch=0.14); box("Mach_PressCap", (0.62, 2.62, 1.7), (1.38, 3.38, 1.77), STEEL_D)
press = box("Mach_PressHead", (0.8, 2.5, 0.75), (1.2, 2.66, 1.05), STRIPE)
cyl("Mach_Stack", (2.2, 2.2, 1.05), 0.12, 0.9, STEEL_D); cyl("Mach_StackBand", (2.2, 2.2, 0.9), 0.135, 0.06, STEEL)
cyl("Mach_StackCap", (2.2, 2.2, 1.52), 0.17, 0.08, STEEL)
box("Mach_Tray", (1.68, 2.68, 0.62), (2.32, 3.32, 0.66), STEEL_D)
box("Mach_Window", (0.9, 1.54, 0.18), (1.4, 1.56, 0.42), GLOW, metal=0, rough=0.5, emit=2.5)
box("Mach_Handle", (1.55, 1.5, 0.3), (1.75, 1.53, 0.34), STRIPE)

# ---------------- jibs (same motion as v01/v02), now bolted steel ----------------
def jib(name, x, y):
    armor(name + "_Base", (x - 0.3, y - 0.3, 0), (x + 0.3, y + 0.3, 0.12), STEEL_D, edges=False, patch=False, pitch=0.12)
    ring(name + "_BaseRim", x - 0.31, y - 0.31, x + 0.31, y + 0.31, 0.12, 0.15, 0.08)
    cyl(name + "_Post", (x, y, 0.7), 0.11, 1.1, STEEL); cyl(name + "_Flange", (x, y, 0.18), 0.17, 0.05, STEEL_D)
    studs(name + "_FlangeBolts", [(x + 0.14 * math.cos(a * math.pi / 4), y + 0.14 * math.sin(a * math.pi / 4), 0.215) for a in range(8)], 0.04)
    piv = empty(name + "_Pivot"); piv.location = (x, y, 0); bpy.context.view_layer.update()
    armor(name + "_Housing", (x - 0.17, y - 0.17, 1.15), (x + 0.17, y + 0.17, 1.42), STEEL, piv, pitch=0.1, s=0.035, patch=False)
    cyl(name + "_Crank", (x + 0.2, y, 1.28), 0.05, 0.08, STRIPE, axis="X", parent=piv)
    box(name + "_Boom", (x - 0.06, y - 0.88, 1.24), (x + 0.06, y + 0.12, 1.36), STEEL, piv)
    box(name + "_BoomTip", (x - 0.065, y - 1.06, 1.235), (x + 0.065, y - 0.88, 1.365), STRIPE, piv)
    studs(name + "_BoomRivets", [(x + sx * 0.08, yy, z) for sx in (-1, 1) for yy in run(y - 0.85, y + 0.08, 0.12) for z in (1.27, 1.33)], 0.03, parent=piv)
    rope = cyl(name + "_Rope", (0, 0, 0), 0.015, 1.0, CABLE, metal=0.8)
    hook = empty(name + "_Hook"); box(name + "_HookBlock", (-0.12, -0.12, -0.05), (0.12, 0.12, 0.05), STRIPE, hook)
    for s in (-1, 1): box(name + "_Claw", (s * 0.11 - 0.02, -0.03, -0.17), (s * 0.11 + 0.02, 0.03, -0.05), STEEL_D, parent=hook)
    return dict(x=x, y=y, piv=piv, rope=rope, hook=hook)
J1 = jib("Jib1", 1.0, 1.0); J2 = jib("Jib2", 2.0, 4.0)

# ---------------- hooded Master (1.8 m), PLACEHOLDER figure: his look waits on the director's story pick ----------------
MX, MY = -2.6, 4.4
cyl("Master_Robe", (MX, MY, 0.66), 0.34, 1.32, CLOTH, n=10, r2=0.17, metal=0, rough=0.9)
cyl("Master_Cape", (MX - 0.05, MY, 0.95), 0.30, 0.9, CLOTH2, n=10, r2=0.22, metal=0, rough=0.9)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.24, location=(MX, MY, 1.38)); o = bpy.context.object
o.scale = (0.9, 1.25, 0.6); o.data.materials.append(mat(CLOTH, metal=0, rough=0.9))
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.17, location=(MX, MY, 1.62)); o = bpy.context.object
o.data.materials.append(mat(CLOTH, metal=0, rough=0.9))
hood = cyl("Master_HoodTip", (MX - 0.16, MY, 1.7), 0.15, 0.32, CLOTH, n=8, r2=0.0, metal=0, rough=0.9); hood.rotation_euler = (0, math.radians(-62), 0)
box("Master_Face", (MX + 0.12, MY - 0.09, 1.55), (MX + 0.175, MY + 0.09, 1.7), "#141012", metal=0, rough=1)
box("Master_Belt", (MX - 0.27, MY - 0.27, 0.98), (MX + 0.27, MY + 0.27, 1.03), LEATHER, metal=0, rough=0.8)
cyl("Master_Staff", (MX + 0.32, MY - 0.28, 0.95), 0.025, 1.9, STEEL_D)

ORES = []
for _ in range(12):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.14, location=(0, 0, -5)); o = bpy.context.object; o.name = "Ore"; o.scale = (1.1, 0.95, 0.8)
    o.data.materials.append(mat(ORE, metal=0.1, rough=0.75, emit=0.25)); ORES.append(o)
BARS = [box("Bar", (-0.18, -0.09, -0.07), (0.18, 0.09, 0.07), PALE, metal=0.7, rough=0.3) for _ in range(8)]
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)

# ---------------- option transport ----------------
OUT_Z = 0.6    # bucket / cart origin height
def carriers(t, n, S, L, tref, sref):
    return [(V * (t - tref) + sref + i * S) % L for i in range(n)]
if OPT == "A":
    CZ = OUT_Z + 2.0
    def bucket(name, kind):
        e = empty(name)
        tub(name, 0.27, 0.27, -0.2, 0.14, e)
        box(name + "_Rod", (-0.34, -0.025, 0.1), (-0.29, 0.025, 2.0), STEEL_D, e)
        box(name + "_Arm", (-0.34, -0.025, 0.06), (-0.26, 0.025, 0.12), STEEL_D, e)
        cyl(name + "_Trolley", (-0.315, 0, 2.0), 0.08, 0.06, STEEL_D, axis="Y", parent=e)
        load = mound(name + "_Ore", 0.27, 0.27, 0.15, e) if kind == "ore" else barstack(name + "_Bars", 0.12, e)
        return e, load
    def ropeway(name, xa, xb, y, yret, kind):
        for yy in (y, yret): cyl(name + "_Cable", ((xa + xb) / 2, yy, CZ + 0.02), 0.022, xb - xa, CABLE, axis="X", n=8, metal=0.8)
        for xe in (xa, xb):
            for yy in (y + 0.45, yret - 0.45):
                lattice(name + "_Tower", xe - 0.14, yy - 0.14, xe + 0.14, yy + 0.14, 0, CZ + 0.35, t=0.045, bay=0.55)
            armor(name + "_Beam", (xe - 0.1, min(y, yret) - 0.6, CZ + 0.35), (xe + 0.1, max(y, yret) + 0.6, CZ + 0.52), STEEL, pitch=0.13, s=0.04, patch=False)
            cyl(name + "_Sheave", (xe, (y + yret) / 2, CZ + 0.02), abs(y - yret) / 2 + 0.03, 0.08, STEEL_D, n=20)
            cyl(name + "_Hub", (xe, (y + yret) / 2, CZ + 0.02), 0.12, 0.12, STRIPE, n=12)
        B = [bucket(name + "_Bkt%d" % i, kind) for i in range(8)]
        return dict(xa=xa, xb=xb, y=y, yret=yret, L=2 * (xb - xa), B=[b[0] for b in B], LD=[b[1] for b in B])
    RA = ropeway("RopeIn", -3.0, 2.0, 0.0, -0.75, "ore")
    RB = ropeway("RopeOut", 1.0, 6.0, 5.0, 5.75, "bars")
    fb = empty("FeedBinE"); tub("FeedBin", 0.45, 0.45, CZ + 0.55, CZ + 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, CZ + 1.02, fb, k=1.5)
    fb.location = (-3.0, -0.38, 0)
    def runpos(R, s):
        half = R["xb"] - R["xa"]
        return (R["xa"] + s, R["y"]) if s < half else (R["xb"] - (s - half), R["yret"])
    def transport(t):
        ores, bars = [], []
        for i, s in enumerate(carriers(t, 8, 1.25, RA["L"], 0.05, 4.0)):
            x, y = runpos(RA, s); RA["B"][i].location = (x, y, OUT_Z); RA["LD"][i].hide_render = not (s < 4.0)
        for i, s in enumerate(carriers(t, 8, 1.25, RB["L"], 1.18, 1.0)):
            x, y = runpos(RB, s); RB["B"][i].location = (x, y, OUT_Z); RB["LD"][i].hide_render = not (i % 2 == 0 and 1.0 <= s < 5.0)
        return ores, bars
    J1_LO, J2_DROP = OUT_Z + 0.22, OUT_Z + 0.22
elif OPT == "B":
    def cart(name, kind):
        e = empty(name)
        tub(name, 0.34, 0.27, -0.22, 0.1, e)
        box(name + "_Chassis", (-0.3, -0.2, -0.38), (0.3, 0.2, -0.26), STEEL_D, e)
        for sx in (-0.2, 0.2):
            for sy in (-0.22, 0.22): cyl(name + "_Wheel", (sx, sy, -0.47), 0.13, 0.05, STEEL_D, axis="Y", parent=e, n=12)
        box(name + "_Band", (-0.36, -0.29, -0.06), (0.36, 0.29, -0.02), STEEL_D, e)
        studs(name + "_BandBolts", [(x, sg * 0.3, -0.04) for x in run(-0.3, 0.3, 0.1) for sg in (-1, 1)], 0.035, parent=e)
        load = mound(name + "_Ore", 0.34, 0.27, 0.11, e) if kind == "ore" else barstack(name + "_Bars", 0.08, e)
        return e, load
    def portal(name, face, y, out):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=1.0, location=(face + out * 0.55, y, 0.2))
        rk = bpy.context.object; rk.name = name + "_Rock"; rk.scale = (0.9, 1.25, 1.25); rk.rotation_euler = (0.3, 0.2, 0.5)
        rk.data.materials.append(mat("#4A4642", metal=0, rough=0.95))
        box(name + "_Mouth", (face - 0.02, y - 0.5, 0), (face + 0.02, y + 0.5, 1.05), "#0B0908", metal=0, rough=1)
        armor(name + "_Lintel", (face - 0.08, y - 0.62, 1.05), (face + 0.08, y + 0.62, 1.22), STEEL, pitch=0.12, s=0.04, patch=False)
        box(name + "_Clearance", (face - 0.085, y - 0.5, 1.07), (face + 0.085, y + 0.5, 1.12), STRIPE)
        for s in (-1, 1): armor(name + "_Post", (face - 0.08, y + s * 0.55 - 0.07, 0), (face + 0.08, y + s * 0.55 + 0.07, 1.05), STEEL, pitch=0.14, s=0.04, edges=False, patch=False)
    def railway(name, xa, xb, y, pa, pb, kind):
        for s in (-1, 1): box(name + "_Rail", (xa - 1, y + s * 0.22 - 0.025, 0.06), (xb + 1, y + s * 0.22 + 0.025, 0.12), STEEL_D, metal=0.8, rough=0.35)
        x = xa - 0.8; pts = []
        while x < xb + 1:
            box(name + "_Sleeper", (x - 0.07, y - 0.36, 0), (x + 0.07, y + 0.36, 0.06), STEEL_D); pts += [(x, y + s * 0.3, 0.07) for s in (-1, 1)]; x += 0.45
        studs(name + "_SleeperBolts", pts, 0.04)
        portal(name + "_PortalA", pa + 0.9, y, -1); portal(name + "_PortalB", pb - 0.9, y, 1)
        C = [cart(name + "_Cart%d" % i, kind) for i in range(4)]
        return dict(xa=xa, y=y, C=[c[0] for c in C], LD=[c[1] for c in C])
    RA = railway("RailIn", -3.0, 2.0, 0.0, -3.5, 2.5, "ore")     # visible between the portal faces x -2.6 .. 1.6
    RB = railway("RailOut", 1.0, 6.0, 5.0, 0.5, 6.5, "bars")     # visible x 1.4 .. 5.6
    def transport(t):
        for i, s in enumerate(carriers(t, 4, 1.25, 5.0, 0.05, 4.0)):
            RA["C"][i].location = (RA["xa"] + s, 0.0, OUT_Z); RA["LD"][i].hide_render = not (s < 4.0)
        for i, s in enumerate(carriers(t, 4, 1.25, 5.0, 1.18, 1.0)):
            RB["C"][i].location = (RB["xa"] + s, 5.0, OUT_Z); RB["LD"][i].hide_render = not (i % 2 == 0 and s >= 1.0)
        return [], []
    J1_LO, J2_DROP = OUT_Z + 0.2, OUT_Z + 0.2
else:
    # ore bin on a lattice frame, pour chute to a pick tray at (1, 0); out-chute from a cradle at (2, 5) into a wagon; lattice yard crane behind
    armor("Bin_Body", (-2.95, -0.5, 1.95), (-1.95, 0.5, 2.75), pitch=0.15)
    ring("Bin_Rim", -3.0, -0.55, -1.9, 0.55, 2.75, 2.8, 0.1)
    mound("Bin_Ore", 0.5, 0.5, 2.8, None, cx=-2.45, k=2.0)
    lattice("Bin_Frame", -2.88, -0.43, -2.02, 0.43, 0, 1.95, t=0.05, bay=0.65)
    box("Bin_Gate", (-1.97, -0.22, 1.98), (-1.9, 0.22, 2.3), STRIPE)
    def chute(name, p0, p1, w):
        d = Vector(p1) - Vector(p0); L = d.length; e = empty(name)
        box(name + "_Floor", (0, -w, -0.03), (L, w, 0), STEEL_D, e)
        for s in (-1, 1): box(name + "_Side", (0, s * w - 0.03, 0), (L, s * w + 0.03, 0.16), STEEL, e)
        for s in (-1, 1): box(name + "_Lip", (0, s * w - 0.045, 0.16), (L, s * w + 0.045, 0.19), STEEL_D, e)
        box(name + "_Mouth", (L - 0.12, -w - 0.05, 0.0), (L, w + 0.05, 0.2), STRIPE, e)
        studs(name + "_Rivets", [(x, s * (w + 0.04), z) for x in run(0.08, L - 0.15, 0.14) for s in (-1, 1) for z in (0.05, 0.12)], 0.035, parent=e)
        e.location = p0; e.rotation_euler = (0, math.atan2(-d.z, math.hypot(d.x, d.y)), math.atan2(d.y, d.x)); return e
    P0, P1 = Vector((-1.9, 0, 2.0)), Vector((0.72, 0, 0.5))
    chute("ChuteIn", P0, P1, 0.2)
    for x in (-1.0, 0.0):
        zt = P0.z + (P1.z - P0.z) * (x - P0.x) / (P1.x - P0.x) - 0.03
        for s in (-1, 1): strut("Chute_Prop", (x, s * 0.25, 0), (x, s * 0.25, zt), 0.06)
        strut("Chute_PropX", (x, -0.25, 0.05), (x, 0.25, zt - 0.05), 0.04, STEEL); strut("Chute_PropTop", (x, -0.28, zt), (x, 0.28, zt), 0.05, STEEL)
    pt = empty("PickTrayE"); tub("PickTray", 0.25, 0.25, 0.33, 0.45, pt); box("PickTray_Leg", (-0.1, -0.1, 0), (0.1, 0.1, 0.29), STEEL_D, pt); pt.location = (1.0, 0, 0)
    Q0, Q1 = Vector((2.25, 5, 0.85)), Vector((4.5, 5, 0.45))
    cr_ = empty("CradleE"); tub("Cradle", 0.25, 0.22, 0.78, 0.9, cr_); lattice("Cradle_Leg", -0.1, -0.1, 0.1, 0.1, 0, 0.74, t=0.04, bay=0.37, parent=cr_)
    cr_.location = (2.0, 5, 0)
    chute("ChuteOut", Q0, Q1, 0.17)
    strut("ChuteOut_Prop", (3.35, 5.0, 0), (3.35, 5.0, 0.6), 0.07)
    wag = empty("Wagon"); tub("Wagon", 0.5, 0.4, 0.25, 0.7, wag)
    for sx in (-0.32, 0.32):
        for sy in (-0.42, 0.42): cyl("Wagon_Wheel", (sx, sy, 0.17), 0.17, 0.06, STEEL_D, axis="Y", parent=wag, n=12)
    barstack("Wagon_Bars", 0.66, wag, rows=(4, 3, 2), L=0.6)
    box("Wagon_Handle", (-0.62, -0.06, 0.45), (-0.5, 0.06, 0.5), STRIPE, wag)
    wag.location = (5.0, 5.0, 0)
    # yard crane: steel lattice mast, slewing lattice boom with striped counterweight, hanging plate bundle
    CX, CY = 5.2, 1.0
    box("Crane_Base", (CX - 0.6, CY - 0.6, 0), (CX + 0.6, CY + 0.6, 0.3), STONE, metal=0, rough=0.9)
    studs("Crane_BaseBolts", [(CX + sx * 0.4, CY + sy * 0.4, 0.32) for sx in (-1, 0, 1) for sy in (-1, 0, 1) if sx or sy], 0.06)
    lattice("Crane_Mast", CX - 0.25, CY - 0.25, CX + 0.25, CY + 0.25, 0.3, 4.6, t=0.06, bay=0.72)
    slew = empty("Crane_Slew"); slew.location = (CX, CY, 0); bpy.context.view_layer.update()
    armor("Crane_Cab", (CX - 0.35, CY - 0.35, 4.6), (CX + 0.35, CY + 0.35, 5.1), STEEL, slew, pitch=0.13, s=0.04)
    for zc in (4.95, 5.25):   # boom chords + zig-zag lacing
        for yc in (-0.13, 0.13): strut("Crane_Chord", (CX, CY + yc, zc), (CX + 3.4, CY + yc, zc), 0.06, STEEL_D, slew)
    xs = run(CX + 0.1, CX + 3.3, 0.4)
    for i in range(len(xs) - 1):
        for yc in (-0.13, 0.13): strut("Crane_Lace", (xs[i], CY + yc, 4.95 if i % 2 == 0 else 5.25), (xs[i + 1], CY + yc, 5.25 if i % 2 == 0 else 4.95), 0.035, STEEL, slew)
    studs("Crane_BoomBolts", [(x, CY + yc, z) for x in xs for yc in (-0.13, 0.13) for z in (4.95, 5.25)], 0.07, parent=slew)
    box("Crane_BoomTip", (CX + 3.3, CY - 0.17, 4.9), (CX + 3.5, CY + 0.17, 5.3), STRIPE, slew)
    armor("Crane_Tail", (CX - 1.4, CY - 0.1, 4.95), (CX, CY + 0.1, 5.1), STEEL, slew, pitch=0.14, s=0.04, edges=False, patch=False)
    box("Crane_Weight", (CX - 1.5, CY - 0.3, 4.6), (CX - 0.9, CY + 0.3, 5.0), STRIPE, slew)
    cyl("Crane_Line", (CX + 3.2, CY, 3.8), 0.015, 2.3, CABLE, parent=slew, metal=0.8)
    armor("Crane_Load", (CX + 2.95, CY - 0.25, 2.3), (CX + 3.45, CY + 0.25, 2.65), STEEL_L, slew, pitch=0.1, s=0.04, edges=False, patch=False)
    box("Crane_LoadBand", (CX + 2.94, CY - 0.26, 2.45), (CX + 3.46, CY + 0.26, 2.5), STRIPE, slew)
    SLIDE = 1.3
    def transport(t):
        ores, bars = [], []
        slew.rotation_euler = (0, 0, math.radians(150 + 35 * math.sin(2 * math.pi * t / LOOP)))
        for k in range(-6, 8):
            tk = k * TA + 0.05; t0 = tk - 1.85
            if t0 <= t < t0 + SLIDE:
                u = (t - t0) / SLIDE; p = P0 + (P1 - P0) * (u * u) + Vector((0, 0, 0.14)); ores.append(tuple(p))
            elif t0 + SLIDE <= t < t0 + SLIDE + 0.2:
                u = (t - t0 - SLIDE) / 0.2; p = (P1 + Vector((0, 0, 0.14))).lerp(Vector((1.0, 0, 0.47)), u); p.z += 0.12 * math.sin(math.pi * u); ores.append(tuple(p))
            elif t0 + SLIDE + 0.2 <= t < tk: ores.append((1.0, 0.0, 0.47))
        for j in range(-4, 5):
            tj = j * TB + 0.65; ta = tj + 0.53
            if ta <= t < ta + 0.15: bars.append((2.0, 5.0, 0.97))
            elif ta + 0.15 <= t < ta + 1.45:
                u = (t - ta - 0.15) / 1.3; bars.append(tuple(Q0.lerp(Q1, u * u) + Vector((0, 0, 0.1))))
            elif ta + 1.45 <= t < ta + 1.75:
                u = (t - ta - 1.45) / 0.3; bars.append(tuple((Q1 + Vector((0, 0, 0.1))).lerp(Vector((4.9, 5.0, 0.9)), u)))
        return ores, bars
    J1_LO, J2_DROP = 0.47, 0.97

# ---------------- motion (Jib timing from v01) ----------------
def jib_state(u, T, lo, hi, drop):
    if u < 0.10: a, h = 0.0, lo
    elif u < 0.50: a, h = 180 * ss(0.10, 0.50, u), lo + (hi - lo) * ss(0.10, 0.30, u)
    elif u < 0.60: a, h = 180.0, hi + (drop - hi) * ss(0.50, 0.58, u)
    elif u < 1.00: a, h = 180 * (1 - ss(0.60, 1.00, u)), drop + (hi - drop) * ss(0.60, 0.75, u)
    else: a, h = 0.0, hi + (lo - hi) * ss(T - 0.12, T - 0.02, u)
    return a, h, 0.05 <= u < 0.58
def place_jib(J, a, h):
    J["piv"].rotation_euler = (0, 0, math.radians(a))
    tip = Vector((J["x"], J["y"], 0)) + Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)) * 1.0
    hz = h + 0.17; J["hook"].location = (tip.x, tip.y, hz); J["hook"].rotation_euler = (0, 0, math.radians(a))
    J["rope"].location = (tip.x, tip.y, (1.24 + hz) / 2); J["rope"].scale = (1, 1, max(0.01, 1.24 - hz))
    return Vector((tip.x, tip.y, h))
def frame(t):
    ores, bars = transport(t)
    u1 = t % TA; a1, h1, carry1 = jib_state(u1, TA, J1_LO, 1.05, 0.8); p1 = place_jib(J1, a1, h1)
    for k in range(-6, 8):
        tk = k * TA + 0.05
        if tk <= t < tk + 0.53 and carry1: ores.append(tuple(p1))
        elif tk + 0.53 <= t < tk + 0.63: ores.append((1.0, 2.0, 0.8 - (t - tk - 0.53) * 3.0))
    off2 = 0.6; u2 = (t - off2) % TB; a2, h2, carry2 = jib_state(u2, TB, 0.72, 1.05, J2_DROP); p2 = place_jib(J2, a2, h2)
    ph = (t - off2 + 1.4) % TB; press.location.z = 0.9 - 0.12 * math.sin(math.pi * ss(0.0, 1.0, ph / 0.6)) if ph < 0.6 else 0.9
    for j in range(-4, 5):
        tj = j * TB + off2 + 0.05
        if tj - 0.9 <= t < tj: bars.append((2.0, 3.0, 0.42 + 0.30 * ss(tj - 0.9, tj - 0.6, t)))
        elif tj <= t < tj + 0.53 and carry2: bars.append(tuple(p2))
    for pool, vis in ((ORES, ores), (BARS, bars)):
        assert len(vis) <= len(pool), (len(vis), len(pool))
        for i, o in enumerate(pool):
            if i < len(vis): o.location = vis[i]; o.hide_render = False
            else: o.location = (0, 0, -5); o.hide_render = True

# ---------------- light, cameras, render ----------------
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
look = Vector((1.4, 2.4, 0.4)); cd = bpy.data.cameras.new("C_iso"); cd.type = "ORTHO"; cd.clip_end = 200
co = bpy.data.objects.new("C_iso", cd); sc.collection.objects.link(co); co.location = look - dvec * 40
co.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler()
right = Vector((math.cos(yaw), -math.sin(yaw), 0)); up = right.cross(dvec).normalized() * -1
pts = [Vector((x, y, z)) for x in (-3.2, 6.2) for y in (-1.0, 6.0) for z in (0, 3.0)]
rr = [(p - look).dot(right) for p in pts]; uu = [(p - look).dot(up) for p in pts]
cd.ortho_scale = 0.9 * max(max(rr) - min(rr), (max(uu) - min(uu)) * W / H)
cd.shift_x = (max(rr) + min(rr)) / 2 / cd.ortho_scale; cd.shift_y = (max(uu) + min(uu)) / 2 / cd.ortho_scale
td = bpy.data.cameras.new("C_thirdperson"); td.clip_end = 200; tc = bpy.data.objects.new("C_thirdperson", td); sc.collection.objects.link(tc)
tc.location = (-5.4, 4.3, 2.5); td.lens = 22; tc.rotation_euler = (Vector((1.2, 1.9, 0.7)) - tc.location).to_track_quat("-Z", "Y").to_euler()
[frame(i / GFPS) for i in range(int(LOOP * GFPS))]; frame(0.0)   # dry run: every frame solves
print("OBJECTS", len(bpy.data.objects), flush=True)
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND)
sc.camera = co; sc.render.resolution_y = H; sc.render.filepath = ISO; bpy.ops.render.render(write_still=True)
FR = [0] if QUICK else range(int(LOOP * GFPS))
sc.camera = tc; sc.render.resolution_y = TH
for i in FR:
    frame(i / GFPS); sc.render.filepath = os.path.join(FDIR, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
print("FRAMES", len(FR), "DONE", round(time.time() - T0, 1), "s", flush=True)
