"""Turntable v07 CHAIN TONG + VISIBLE DRIVE (GM round 1 on v06: the arm is right; the telescoping ram still reads as stretching, and the
  joints move with nothing pushing them).
  - The tong hangs on a short CHAIN from a WINCH DRUM under the wrist: the drum turns as the chain pays out and in; the tong rides tight up
    under the drum (still 0.93 m) between two guide prongs that stop it swinging or spinning. No tube stack: the ram is gone.
  - The DRIVE: a fixed, bolted CROWN over the hub (it does not turn). Its rim carries two toothed tracks only at the grab and drop
    stations (a plain locking band everywhere else). Each hinge pin carries two pinions above the rim: the upper one rolls on the upper teeth
    and swings the shoulder link; the lower one rolls on the lower teeth and drives a roller chain along the shoulder link to a sprocket fixed
    to the forearm (a parallel chain drive), which swings the elbow. Every joint has a visible reason to move.
  - The rotor sits at hub 1.40 (v06 1.28) to fit the drum under the wrist; the crown top is the peak (about 1.57, <= 1.6).
v06 header follows.
Turntable v06 RIGID ARM (director on v05: "make the arm stay the same length .. it looks not mechanical when the arm is stretching in
  and out .. make it realistically mechanical"). Nothing changes length any more:
  - the stretching finger is now TWO FORGED LINKS on pins (shoulder hinge at the rim socket, elbow pin, wrist collar), fixed lengths
    L1 = L2 = 0.42 m. Folded, the shoulder link lies along a chord of the rim and the forearm folds back under it. Out, the elbow (always on
    the trailing side) lets the wrist sit still over the station while the ring keeps turning: the reach comes from the joint angles only.
  - the stretching drop rod is now a 4-stage sliding ram (fixed-length tubes that slide inside each other), standing above the wrist when
    the tong rides and running out down through the collar to the grab / drop.
  - the rotor sits 0.06 m higher (hub 1.28) so the forearm passes under the shoulder link; the tong rides at the same height as v05 (0.93),
    so the item still clears the 0.92 m hopper rim. Timing, sizes, speed, the sim and the per-tier drop timing are as v05.
v05 header follows.
Turntable v05 CALM DROP, PER-TIER WAIT (GM review of v04, round 1: the 20 deg wait still reads as rushed; Systems OK with caps:
  window < 360/tongs; the tong can only hold over the station while the hinge is within +-30 deg of it (finger 0.65 m, not lengthened)).
  Wait per tier (knob turntable_drop_wait_deg per tier): 1-2 tongs 60 (centred, -30..+30), 3 tongs 45, 6 tongs 20 (v04).
  3 tongs (rendered): arrive -45..-30 (glide in, down to hover), HOLD STILL -30..+15 (45 deg = 0.31 s), dip 0.1 m +15..+20, jaws open +20,
  low to +23, rod up by +30, then the finger folds (30..70). Window -45..+30 = 75 deg (< 100, < 120).
  The jaws open 20 deg (0.14 s) after the station: Systems may move the sim's land moment to the jaw-open angle (visual note only).
v04 header follows.
Turntable v04 CALM DROP (director via the Lead: "doesn't need to rush .. wait for the ore to rotate over the destination first and extend
  the arm out a bit so it feels like a drop more"; Systems' Turntable rules v03, office/systems 40cf8048). Meshing A only; 2.5 s per turn kept.
  Drop station only (the grab is unchanged from v03). Ring angle r = degrees past the drop station, in the turning direction:
    arrive  r -35 .. -20  finger fully out, the tong glides in onto the drop point and comes down to HOVER (the target + 0.3 m, never above riding height)
    wait    r -20 ..   0  the tong holds still over the target (the finger swings under it), 20 deg = 0.14 s (knob turntable_drop_wait_deg, Systems 10, max ~35)
    drop    r   0 .. +10  the rod lowers 0.1 m (knob turntable_drop_dip_m), the jaws open at +5, the ore falls the last 0.2 m
    lift    r +10 .. +20  the rod lifts back; the finger then folds
    window  55 deg (0.38 s) at the station (knob turntable_drop_window_deg <= 55, cap 60). The sim is unchanged: the item lands as its tong passes ~0.
  Loops render at 30 fps (v03: 15) so the 0.14 s wait reads.
v03 header follows.
Turntable v03: Systems' Turntable rules (office/systems 5ba132ad, gear-sync confirmed 724b66c2) + GM's look notes + director's A/B ask.
  1x1: squat forged post + bolted gear box on ONE tile; CLOSED rim r 0.45 (HARD limit <= 0.5, stays inside its own tile) on 6 open spokes,
  hub/rim at 1.22 m. Only the tongs on their hinged fingers reach the neighbour tiles, never the rim. Tong head 0.24 m wide (HARD limit <= 0.25).
  Sockets fixed at the 6 spoke ends: 1 tong (Crude) = 0 + bolted counterweight in socket 3 / 2 = 0,3 / 3 = 0,2,4 (default) / 6 = all;
  empty sockets = bare bolted lugs. Never 4 or 8.
  Each tong hangs on a short drop rod from a HINGED FINGER that lies folded along the rim and swings out to the neighbour tile's centre
  only at the grab station (back) and the drop station (front 180, or a side 90), then folds back.
  One global angle, fixed 2.5 s per turn (director's speed idea, Systems confirming), never stops; tiers add tongs: s per item = 2.5 / tongs.
  A MESHING : (x+y) even turns clockwise, odd anticlockwise, odd tiles' sockets +30 deg; neighbours mesh like gears.
  B SAME WAY: every Turntable turns clockwise, sockets in step; smaller ring (Systems rules v02 s5, 94925bf5): rim 0.35, tongs ride
              within 0.39, neighbours are separate discs with >= 0.25 m gap. Every frame is checked: tongs closer than a head width or
              fingers closer than a finger width get a red CLASH ring (shown honestly, never hidden).
  Stripe only on the tong jaws (the pinch point). Faint tile grid on the ground. Grey-box Master = PLACEHOLDER. Peak under 1.6 m.
Run: blender.exe -b --factory-startup --python turntable_v03.py -- [t1|t2|t6] [row|pair] [same] [quick]
  default    : single unit on the loop (belt -> 180 deg -> machine -> 90 deg corner -> belt): build view, hero close-up, corner still,
               close-up / wide / build loops (7.5 s = 3 turns), .blend
  t1/t2/t6   : tier strip stills: close-up + build view
  row [same] : four Turntables on every tile between a belt and a machine row: build view, close-up, build-view loop
  pair [same]: two neighbouring Turntables, each a 90 deg corner drop (back belts -> left / right out belts): build, close-up, build loop
Writes (refuses to overwrite) *_v03[_t1|_t2|_t6][_row|_pair][_mesh|_same].*
"""
import bpy, bmesh, os, sys, math, time, random, json
from bpy_extras.object_utils import world_to_camera_view
from mathutils import Vector, Matrix
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
QUICK = "quick" in ARGS; NT = 1 if "t1" in ARGS else (2 if "t2" in ARGS else (6 if "t6" in ARGS else 3))
LAY = "row" if "row" in ARGS else ("pair" if "pair" in ARGS else "single"); ROW, PAIR, SINGLE = LAY == "row", LAY == "pair", LAY == "single"
SAME = "same" in ARGS
SUF = ("quick_" if QUICK else "") + "v07" + ("" if NT == 3 else "_t%d" % NT) + ("" if SINGLE else "_" + LAY + ("_same" if SAME else "_mesh"))
def OUT(pat): return os.path.join(HERE, pat % SUF)
if not QUICK and any(os.path.exists(OUT(p)) for p in ("meta_%s.json", "iso_%s.png", "close_%s.png", "frames_build_%s")): sys.exit("exists: never overwrite, bump the version")
GFPS, W, H = 30, 960, 600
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


# ================= common =================
TURN = 2.5; P = TURN / NT; LOOP, BV = 7.5, 1.0          # director: fixed 2.5 s per turn, tiers add tongs; seconds per item = turn / tongs; loop = 3 turns
OMEGA = 360.0 / TURN; BZ = 0.12; NF = int(round(LOOP * GFPS))
SOCKS = {1: (0,), 2: (0, 3), 3: (0, 2, 4), 6: (0, 1, 2, 3, 4, 5)}[NT]
WEIGHT = (3,) if NT == 1 else ()                         # Crude: plain bolted counterweight opposite the single tong
JAW_HOLD, JAW_OPEN = 0.07, 0.10                          # jaw centres; jaws 0.04 thick -> head 0.18 closed, 0.24 open (HARD limit 0.25)
HEADW = 2 * JAW_OPEN + 0.04
box("Ground", (-40, -40, -0.05), (40, 40, 0), GROUND)
for i in range(40):
    x, y = rnd.uniform(-8, 16), rnd.uniform(-8, 16); s = rnd.uniform(0.1, 0.4)
    if math.hypot(x - 1.5, y - 2.0) < 7.0: continue
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=1, location=(x, y, 0)); o = bpy.context.object
    o.scale = (s * rnd.uniform(1.5, 3.0), s * rnd.uniform(1.0, 2.0), s * 0.45); o.rotation_euler = (0, 0, rnd.uniform(0, 3))
    o.data.materials.append(mat(rnd.choice(("#DCE2E8", "#C9D0D7", "#6E6A66", "#5E5A55")), metal=0, rough=0.9))
cyl("Engine_Tower", (2, 18, 7), 2.6, 14, STEEL_D, n=12, r2=1.8); cyl("Engine_Ring", (2, 18, 9), 2.45, 0.35, GLOW, n=12, metal=0, emit=3.0)
cyl("Engine_Cap", (2, 18, 14.3), 2.0, 0.8, STEEL, n=12)
for (x, y, h, r) in ((24, -6, 9, 2.4), (28, 2, 13, 3.0), (20, 22, 11, 2.6), (-6, 24, 9, 2.4), (30, 16, 12, 3.2), (6, 26, 10, 2.6)):
    cyl("Spire", (x, y, h / 2), r, h, "#4A4642", n=7, r2=0.25, metal=0, rough=0.95)
    cyl("Spire_Frost", (x, y, 0.4), r * 1.25, 0.8, "#D2D8DE", n=7, r2=r * 0.9, metal=0, rough=0.9)
# faint tile grid (tile centres on whole metres, edges on the halves) so the overhang reads
GX, GY = {"single": ((-4.5, 9.5), (-1.5, 5.5)), "row": ((-3.5, 8.5), (-1.5, 5.5)), "pair": ((-4.5, 7.5), (-4.5, 3.5))}[LAY]
for k in range(int(GX[0] - 0.5), int(GX[1] + 0.5)):
    box("Grid_X", (k + 0.5 - 0.008, GY[0], 0), (k + 0.5 + 0.008, GY[1], 0.004), "#8C7A68", metal=0, rough=1)
for k in range(int(GY[0] - 0.5), int(GY[1] + 0.5)):
    box("Grid_Y", (GX[0], k + 0.5 - 0.008, 0), (GX[1], k + 0.5 + 0.008, 0.004), "#8C7A68", metal=0, rough=1)

SLATS = []
def belt(name, x0, x1, y, w=0.8, par=None):
    """runs along x (local x of `par` if given; build at identity, then move / turn the parent); slats move +x"""
    hw = w / 2; pts = []
    for s in (-1, 1):
        box(name + "_Channel", (x0, y + s * hw - 0.05 * (s > 0), 0), (x1, y + s * hw + 0.05 * (s < 0), BZ - 0.01), STEEL_D, par)
        box(name + "_Rail", (x0, y + s * (hw + 0.02) - 0.02, BZ), (x1, y + s * (hw + 0.02) + 0.02, BZ + 0.09), STEEL, par)
        pts += [(x, y + s * (hw + 0.045), BZ + 0.045) for x in run(x0 + 0.1, x1 - 0.1, 0.3)]
        for x in run(x0 + 0.2, x1 - 0.2, 1.2): box(name + "_Foot", (x - 0.05, y + s * hw - 0.06, 0), (x + 0.05, y + s * hw + 0.06, 0.03), STEEL_D, par)
    studs(name + "_Rivets", pts, 0.035, parent=par)
    for x in (x0 + 0.08, x1 - 0.08): cyl(name + "_Roller", (x, y, BZ - 0.06), 0.06, w - 0.04, STEEL_L, axis="Y", n=12, parent=par)
    for i in range(int((x1 - x0 - 0.2) / 0.25)): SLATS.append((box(name + "_Slat", (-0.1, y - hw + 0.03, BZ - 0.025), (0.1, y + hw - 0.03, BZ), STEEL_L, par), x0 + 0.12, x1 - 0.12))
def slats(t):
    for i, (o, a, b) in enumerate(SLATS): L = b - a; o.location.x = a + ((i * 0.25 + BV * t) % L)

# grey-box Master (PLACEHOLDER)
GB = "#7A7A78"; MST = empty("Master")
cyl("Master_Body", (0, 0, 0.66), 0.34, 1.32, GB, parent=MST, n=10, r2=0.17, metal=0, rough=0.9)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.24, location=(0, 0, 1.38)); o = bpy.context.object; o.scale = (0.9, 1.25, 0.6)
o.data.materials.append(mat(GB, metal=0, rough=0.9)); link(o, MST)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.17, location=(0, 0, 1.62)); o = bpy.context.object; o.data.materials.append(mat(GB, metal=0, rough=0.9)); link(o, MST)
h = cyl("Master_Hood", (-0.16, 0, 1.7), 0.15, 0.32, GB, n=8, r2=0.0, metal=0, rough=0.9); h.rotation_euler = (0, math.radians(-62), 0); link(h, MST)

def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)
def lerp(a, b, u): return Vector(a).lerp(Vector(b), u)
def orepiece(i):
    e = empty("OreItem%d" % i); lumps("OreItem%d_L" % i, [(0, 0, 0.07, 0.09), (0.08, 0.05, 0.05, 0.07), (-0.07, 0.05, 0.05, 0.07), (0.0, -0.08, 0.05, 0.07), (0.05, -0.04, 0.12, 0.06)], ORE, e)
    return e
NPOOL = 44
ORES = [orepiece(i) for i in range(NPOOL)]
BARS = []
for i in range(NPOOL if SINGLE else 0):
    e = empty("BarItem%d" % i); box("BarItem%d_B" % i, (-0.16, -0.06, 0), (0.16, 0.06, 0.09), PALE, e, metal=0.7, rough=0.3); BARS.append(e)

# ================= the Turntable (Systems rules v01 + GM look notes) =================
RIM, REACH, AZ = (0.35 if SAME else 0.45), 1.0, 1.40
L1, L2, DZ2 = 0.42, 0.42, 0.075                    # v06: shoulder link, forearm (fixed lengths); the forearm runs DZ2 under the shoulder link   # Systems v02 s5: A rim 0.45 (tongs mesh), B rim 0.35 (separate discs, >= 0.25 gap); finger reaches 1 tile; hub 1.22 m
FZ = AZ - 0.07; REST = 0.93          # finger plane under the rim; tong grip height when riding (item clears the 0.92 m hopper rim)
FOLD = 2 * math.degrees(math.asin(L1 / (2 * RIM)))   # folded finger lies along a chord of the rim, tip on the rim this far behind its socket
def wrap(d): return (d + 180.0) % 360.0 - 180.0
# v04 calm drop (Systems rules v03): degrees past the drop station
WAIT_BY_TIER = {1: 60.0, 2: 60.0, 3: 45.0, 6: 20.0}                    # GM + Systems: per-tier wait; the hold must sit inside hinge -30..+30
D_HOLD = WAIT_BY_TIER[NT]
if D_HOLD >= 60: D_WAIT, D_HOLD_END = -30.0, 30.0                         # 1-2 tongs: centred on the station
elif D_HOLD >= 40: D_WAIT, D_HOLD_END = -30.0, -30.0 + D_HOLD             # 3 tongs: -30 .. +15
else: D_WAIT, D_HOLD_END = -D_HOLD, 0.0                                   # 6 tongs: as v04 (-20 .. 0)
D_ARRIVE = D_WAIT - 15.0
D_OPEN = D_HOLD_END + 5.0; D_LOW = D_OPEN + 3.0 if D_HOLD < 60 else D_OPEN; D_LIFT = D_LOW + 7.0
if D_HOLD < 40: D_OPEN, D_LOW, D_LIFT = 5.0, 10.0, 20.0                   # 6 tongs: v04 timing
RAM_L = 0.34                                                              # (v06 ram; unused in v07)
RD, RS, NCH, CP, NLOOP = 0.045, 0.035, 24, 0.036, 16                     # v07: drum radius, chain-drive sprocket radius, chain links, chain pitch, drive-loop links
TR = RIM - 0.045 - 0.012                                                  # the crown tracks: just inside the pinions on the hinge pins
ZPA, ZPB, ZCR = AZ + 0.07, AZ + 0.115, AZ + 0.15                           # pinion A (shoulder), pinion B (elbow chain), the crown ring
ZCH = FZ - 0.04                                                           # the drive chain runs between link 1 and the forearm
def DRUMZ(fz): return fz - DZ2 - 0.02 - RD - 0.01                           # drum axis under the wrist
def gear(name, r, h, nt, col=STEEL_L, tooth=(0.02, 0.016)):
    """a gear / sprocket / ribbed drum as one mesh around the origin, axis Z; placed each frame with matrix_world"""
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=r, radius2=r, depth=h)
    for i in range(nt):
        q = 2 * math.pi * i / nt; t_ = bmesh.ops.create_cube(bm, size=1.0)
        bmesh.ops.scale(bm, vec=Vector((tooth[0], tooth[1], h * 0.92)), verts=t_["verts"])
        bmesh.ops.translate(bm, vec=Vector((r + tooth[0] * 0.3, 0, 0)), verts=t_["verts"])
        bmesh.ops.rotate(bm, cent=Vector((0, 0, 0)), matrix=Matrix.Rotation(q, 3, "Z"), verts=t_["verts"])
    bm.to_mesh(me); bm.free(); return obj(name, me, col, None, metal=0.7, rough=0.4)
def chainlink(name):
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    for (lo, hi) in (((-0.016, -0.004, -0.022), (0.016, 0.004, -0.014)), ((-0.016, -0.004, 0.014), (0.016, 0.004, 0.022)),
                     ((-0.016, -0.004, -0.022), (-0.009, 0.004, 0.022)), ((0.009, -0.004, -0.022), (0.016, 0.004, 0.022))):   # an oval-ish open link
        c_ = bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector([hi[i] - lo[i] for i in range(3)]), verts=c_["verts"])
        bmesh.ops.translate(bm, vec=Vector([(hi[i] + lo[i]) / 2 for i in range(3)]), verts=c_["verts"])
    bm.to_mesh(me); bm.free(); return obj(name, me, CABLE, None, metal=0.8, rough=0.35)
def wristframe(name, fz):
    """fixed to the wrist (turns with the forearm): two cheeks holding the drum axle, and two guide prongs either side of the tong head"""
    me = bpy.data.meshes.new(name); bm = bmesh.new(); zt = fz - DZ2 - 0.02; zd = DRUMZ(fz)
    parts = [((-0.075, -0.035, zd - 0.03), (-0.06, 0.035, zt)), ((0.06, -0.035, zd - 0.03), (0.075, 0.035, zt)),   # cheeks (drum axle along local x)
             ((-0.11, -0.012, REST + 0.13), (-0.095, 0.012, zt)), ((0.095, -0.012, REST + 0.13), (0.11, 0.012, zt))]   # prongs: the tong head (x +-0.09) rides between them
    for lo, hi in parts:
        c_ = bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=Vector([hi[i] - lo[i] for i in range(3)]), verts=c_["verts"])
        bmesh.ops.translate(bm, vec=Vector([(hi[i] + lo[i]) / 2 for i in range(3)]), verts=c_["verts"])
    bm.to_mesh(me); bm.free(); return obj(name, me, STEEL_D, None)
D_DIP, D_HOVER = 0.10, 0.30                                               # rod dip; hover height above the drop target
def hover(zd): return min(REST, zd + D_HOVER)
class Turntable:
    """tile (tx, ty); grabs from the BACK station, drops at the front (180) or a side (90 / 270). Global angle, checkerboard direction, odd tiles +30 deg."""
    def __init__(s, name, tx, ty, back, drop, zgrab, zdrop):
        s.c = Vector((tx, ty, 0)); odd = (tx + ty) % 2 == 1
        if SAME: s.sgn, s.off = -1, 0.0                                # B: every Turntable clockwise, sockets in step (no phase sync needed)
        else: s.sgn = 1 if odd else -1; s.off = 30.0 if odd else 0.0  # A (Systems): (x+y) even turns clockwise, odd anticlockwise; odd sockets offset 30
        s.tx, s.ty = tx, ty
        s.g, s.d, s.zg, s.zd = back, drop, zgrab, zdrop
        s.turn = (s.sgn * (drop - back)) % 360.0
        s.ph = ((s.sgn * (back - 2 * s.sgn - s.off)) / OMEGA) % P     # first moment a tong's hinge is 2 deg short of the back station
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
        cyl(name + "_Shaft", (cx, cy, 1.22), 0.07, 0.26, STEEL_L, parent=s.rot, n=12)
        cyl(name + "_Hub", (cx, cy, AZ), 0.15, 0.13, STEEL_D, parent=s.rot, n=18)
        cyl(name + "_HubCap", (cx, cy, AZ + 0.085), 0.1, 0.04, STEEL, parent=s.rot, n=18)
        studs(name + "_HubBolts", [(cx + 0.125 * math.cos(a * math.pi / 6), cy + 0.125 * math.sin(a * math.pi / 6), AZ + 0.07) for a in range(12)], 0.028, parent=s.rot)
        bpy.ops.mesh.primitive_torus_add(major_radius=RIM, minor_radius=0.035, major_segments=48, minor_segments=8, location=(cx, cy, AZ))
        o = bpy.context.object; o.name = name + "_Rim"; o.data.materials.append(mat(STEEL_D)); link(o, s.rot)   # CLOSED rim
        for k in range(6):   # always 6 open spokes; sockets fixed at the spoke ends (built at angle 0 = socket 0 at t = 0, rotor adds sgn w t + off)
            a = math.radians(k * 60); u = Vector((math.cos(a), math.sin(a), 0)); e = s.c + u * RIM
            strut(name + "_Spoke", (cx + u.x * 0.14, cy + u.y * 0.14, AZ), (e.x, e.y, AZ), 0.05, STEEL, s.rot)
            studs(name + "_SpokeRivets", [(cx + u.x * r, cy + u.y * r, AZ + 0.032) for r in (0.22, 0.33)], 0.026, parent=s.rot)
            if k in SOCKS: cyl(name + "_HingePin", (e.x, e.y, (FZ - 0.02 + ZPB + 0.02) / 2), 0.026, ZPB + 0.04 - FZ, STEEL_L, parent=s.rot, n=10)   # tong socket: hinge pin, up through the rim to the pinions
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
            def link_(nm, L, w):                                                                                              # a forged link: a bar with a round boss at each pin
                o = box(nm, (0, -w / 2, -0.02), (L, w / 2, 0.02), STEEL); o.data.transform(Matrix.Translation((L / 2, 0, 0))); o.location = (0, 0, 0)
                for xx in (0.0, L):
                    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=w * 0.75, depth=0.048, location=(xx, 0, 0)); b_ = bpy.context.object
                    b_.data.materials.append(mat(STEEL_D)); link(b_, o)
                return o
            fing = link_(name + "_Link1", L1, 0.06)                                                                           # shoulder link (pivots on the hinge pin)
            fore = link_(name + "_Link2", L2, 0.05)                                                                           # forearm (elbow pin -> wrist)
            knuck = cyl(name + "_Elbow", (0, 0, 0), 0.022, DZ2 + 0.05, STEEL_L, n=10)                                         # elbow pin through both links
            wrist = wristframe(name + "_WristFrame", fz)                                                                       # drum cheeks + the two guide prongs
            drum = gear(name + "_Drum", RD, 0.09, 10, STEEL_D, tooth=(0.014, 0.012))                                         # winch drum (ribs show it turning)
            chain = [chainlink(name + "_Chain") for _ in range(NCH)]
            pa = gear(name + "_PinionA", 0.045, 0.03, 10); pb = gear(name + "_PinionB", 0.045, 0.03, 10, STEEL_L)           # shoulder / elbow pinions above the rim
            sp = [gear(name + "_Sprocket", RS, 0.02, 8, STEEL_D) for _ in (0, 1)]                                            # chain drive: shoulder sprocket, elbow sprocket
            loop = [box(name + "_LoopLink", (-0.012, -0.008, -0.008), (0.012, 0.008, 0.008), CABLE) for _ in range(NLOOP)]
            rod = None
            tg = empty(name + "_Tongs%d" % i); box(name + "_TongHead", (-0.09, -0.06, 0.15), (0.09, 0.06, 0.19), STEEL_D, tg)
            jaws = [box(name + "_Jaw", (-0.02, -0.035, 0.0), (0.02, 0.035, 0.17), STRIPE, tg) for _ in (-1, 1)]               # stripe: the pinch point only
            s.T.append(dict(k=k, fz=fz, fing=fing, fore=fore, knuck=knuck, wrist=wrist, drum=drum, chain=chain, pa=pa, pb=pb, sp=sp, loop=loop, tg=tg, jaws=jaws))
        s.S = {"g": s.c + Vector((math.cos(math.radians(back)), math.sin(math.radians(back)), 0)) * REACH,
               "d": s.c + Vector((math.cos(math.radians(drop)), math.sin(math.radians(drop)), 0)) * REACH}
        s.crown(name)
    def crown(s, name):
        """the FIXED crown: a bolted ring over the hub on a fixed mast; toothed only where the joints move (found from the arm itself)"""
        def wr_(x): return (x + math.pi) % (2 * math.pi) - math.pi
        prev = None; movA, movB = [], []
        for i in range(721):
            a = (i % 720) * 0.5; H, E, W_, p1, p2 = s.arm(a, FZ); ar = math.radians(a); q = (wr_(p1 - ar), wr_(p2 - ar))
            if prev is not None:
                movA.append((a, abs(wr_(q[0] - prev[0])) > 1e-4)); movB.append((a, abs(wr_(q[1] - prev[1])) > 1e-4))
            prev = q
        def arcs(mov):
            on = [a for a, m in mov if m]; out = []
            for a in sorted(on):
                if out and a - out[-1][1] <= 1.0: out[-1][1] = a
                else: out.append([a, a])
            if len(out) > 1 and out[0][0] <= 0.5 and out[-1][1] >= 359.0: out[0][0] = out[-1][0] - 360.0; out.pop()
            return [[a0 - 1.0, a1 + 1.0] for a0, a1 in out]
        s.arcs = {"A": arcs(movA), "B": arcs(movB)}
        cx, cy = s.c.x, s.c.y
        cyl(name + "_CrownMast", (cx, cy, (AZ + 0.105 + ZCR) / 2), 0.055, ZCR - AZ - 0.105, STEEL_D, n=12)                   # fixed mast up through the hub
        bpy.ops.mesh.primitive_torus_add(major_radius=TR, minor_radius=0.02, major_segments=48, minor_segments=6, location=(cx, cy, ZCR))
        o = bpy.context.object; o.name = name + "_CrownRing"; o.data.materials.append(mat(STEEL))
        for j in range(3):
            q = math.radians(j * 120 + 90); strut(name + "_CrownArm", (cx, cy, ZCR), (cx + TR * math.cos(q), cy + TR * math.sin(q), ZCR), 0.04, STEEL)
        studs(name + "_CrownBolts", [(cx + TR * math.cos(math.radians(j * 30)), cy + TR * math.sin(math.radians(j * 30)), ZCR + 0.02) for j in range(12)], 0.03)
        me = bpy.data.meshes.new(name + "_CrownBand"); bm = bmesh.new()             # the two plain locking bands (hang from the ring), radius TR
        for zc in (ZPA, ZPB):
            seg = bmesh.ops.create_cone(bm, cap_ends=False, segments=64, radius1=TR, radius2=TR, depth=0.026)
            bmesh.ops.translate(bm, vec=Vector((cx, cy, zc)), verts=seg["verts"])
        for j in range(8):                                                           # hangers from the ring down to the bands
            q = math.radians(j * 45 + 22.5); h_ = bmesh.ops.create_cube(bm, size=1.0)
            bmesh.ops.scale(bm, vec=Vector((0.02, 0.02, ZCR - ZPA + 0.02)), verts=h_["verts"])
            bmesh.ops.translate(bm, vec=Vector((cx + (TR - 0.005) * math.cos(q), cy + (TR - 0.005) * math.sin(q), (ZCR + ZPA) / 2)), verts=h_["verts"])
        bm.to_mesh(me); bm.free(); obj(name + "_CrownBand", me, STEEL_D, None)
        for trk, zc, col in (("A", ZPA, STEEL_L), ("B", ZPB, STEEL_L)):               # the toothed tracks: only at the stations
            me = bpy.data.meshes.new(name + "_Teeth" + trk); bm = bmesh.new()
            for a0, a1 in s.arcs[trk]:
                n = max(2, int((a1 - a0) / 3.2) + 1)
                for j in range(n):
                    q = math.radians(a0 + (a1 - a0) * j / (n - 1)); t_ = bmesh.ops.create_cube(bm, size=1.0)
                    bmesh.ops.scale(bm, vec=Vector((0.022, 0.012, 0.024)), verts=t_["verts"])
                    bmesh.ops.rotate(bm, cent=Vector((0, 0, 0)), matrix=Matrix.Rotation(q, 3, "Z"), verts=t_["verts"])
                    bmesh.ops.translate(bm, vec=Vector((cx + (TR + 0.012) * math.cos(q), cy + (TR + 0.012) * math.sin(q), zc)), verts=t_["verts"])
                    k_ = bmesh.ops.create_cube(bm, size=1.0)                                   # raised rack backing under each tooth
                    bmesh.ops.scale(bm, vec=Vector((0.01, TR * math.radians((a1 - a0) / (n - 1)) + 0.002, 0.034)), verts=k_["verts"])
                    bmesh.ops.rotate(bm, cent=Vector((0, 0, 0)), matrix=Matrix.Rotation(q, 3, "Z"), verts=k_["verts"])
                    bmesh.ops.translate(bm, vec=Vector((cx + (TR + 0.004) * math.cos(q), cy + (TR + 0.004) * math.sin(q), zc)), verts=k_["verts"])
            bm.to_mesh(me); bm.free(); obj(name + "_Teeth" + trk, me, col, None, metal=0.7, rough=0.4)
    def hinge_ang(s, t, k): return s.sgn * OMEGA * t + s.off + k * 60.0
    def rel(s, a, st): return s.sgn * wrap(a - st)   # degrees past the station, in the turning direction
    def arm(s, a, fz):
        """v06: two rigid links. Returns hinge H, elbow E, wrist p (z = the forearm plane). Folded joint angles blend to the IK angles that put
           the wrist on the station; both links keep their length in every frame"""
        ar = math.radians(a); H = s.c + Vector((math.cos(ar), math.sin(ar), 0)) * RIM
        fa = math.radians(a - s.sgn * FOLD); F = s.c + Vector((math.cos(fa), math.sin(fa), 0)) * RIM     # folded: link 1 along the chord, behind the socket
        p1f = math.atan2(F.y - H.y, F.x - H.x)
        def wr(x): return (x + math.pi) % (2 * math.pi) - math.pi
        BS = -s.sgn                                            # the elbow bend sign (the same folded and out, so the blend never swings through)
        r1, bend = wr(p1f - ar), BS * math.radians(165)    # folded: link 1 along the chord, the forearm folded back under it on the hub side (it swings through straight as it opens)
        p1 = ar + r1; p2 = p1 + bend
        Fw = H + Vector((math.cos(p1), math.sin(p1), 0)) * L1 + Vector((math.cos(p2), math.sin(p2), 0)) * L2   # the folded wrist
        W = []
        r = s.rel(a, s.g)
        if -75 < r < 65: W.append((ss(-75, -30, r) if r < -30 else (1.0 if r <= 25 else 1 - ss(25, 65, r)), s.S["g"]))          # grab: as v03
        r = s.rel(a, s.d)
        if D_ARRIVE - 25 < r < D_LIFT + 40: W.append((ss(D_ARRIVE - 25, D_WAIT, r) if r < D_WAIT else (1.0 if r <= D_LIFT else 1 - ss(D_LIFT, D_LIFT + 40, r)), s.S["d"]))   # drop
        W = [(w_, S) for w_, S in W if w_ > 0]
        if W:                                               # the wrist runs in a straight line from its folded spot to the station (as v05's tip); the joints follow
            e = max(w_ for w_, S in W); sw = sum(w_ for w_, S in W); St = sum((S * (w_ / sw) for w_, S in W), Vector((0, 0, 0)))
            T_ = Fw + (St - Fw) * e; v = T_ - H; v.z = 0; d = min(max(v.length, 0.02), L1 + L2 - 0.002); base = math.atan2(v.y, v.x)
            al = math.acos(max(-1.0, min(1.0, (L1 * L1 + d * d - L2 * L2) / (2 * L1 * d))))
            p1 = base - BS * al; E = H + Vector((math.cos(p1), math.sin(p1), 0)) * L1
            Tq = H + Vector((math.cos(base), math.sin(base), 0)) * d; p2 = math.atan2(Tq.y - E.y, Tq.x - E.x)
        E = H + Vector((math.cos(p1), math.sin(p1), 0)) * L1; p = E + Vector((math.cos(p2), math.sin(p2), 0)) * L2
        H.z = fz; E.z = fz; p.z = fz - DZ2; return H, E, p, p1, p2
    def tip(s, a, fz):
        H, E, p, p1, p2 = s.arm(a, fz); return H, p
    def gz(s, a):
        z = REST
        r = s.rel(a, s.g)
        if -28 < r < 24: z = REST + (s.zg - REST) * (ss(-28, -12, r) if r < -12 else (1.0 if r <= 8 else 1 - ss(8, 24, r)))   # grab: as v03
        r = s.rel(a, s.d); hv = hover(s.zd); lo = hv - D_DIP
        if D_ARRIVE - 15 < r < D_LIFT + 30:
            if r < D_HOLD_END: z = REST + (hv - REST) * ss(D_ARRIVE - 15, D_WAIT, r)   # come down to hover while arriving, then hold
            elif r < D_LOW: z = hv + (lo - hv) * ss(D_HOLD_END, D_OPEN, r)           # the dip, then hold low past the open
            elif r < D_LIFT: z = lo + (hv - lo) * ss(D_LOW, D_LIFT, r)     # rod back up
            else: z = hv + (REST - hv) * ss(D_LIFT, D_LIFT + 30, r)        # back to riding height as it folds
        return z
    def grip(s, a, fz=FZ):
        H, p = s.tip(a, fz); return Vector((p.x, p.y, s.gz(a)))
    def pose(s, t):
        a0 = s.sgn * OMEGA * t + s.off; s.rot.rotation_euler = (0, 0, math.radians(a0))
        for d in s.T:
            a = s.hinge_ang(t, d["k"]); H, E, p, p1, p2 = s.arm(a, d["fz"]); g = Vector((p.x, p.y, s.gz(a)))
            d["fing"].location = H; d["fing"].rotation_euler = (0, 0, p1)                       # rigid: never scaled
            d["fore"].location = E - Vector((0, 0, DZ2)); d["fore"].rotation_euler = (0, 0, p2)
            d["knuck"].location = E - Vector((0, 0, DZ2 / 2)); d["wrist"].location = p
            d["wrist"].location = (p.x, p.y, 0); d["wrist"].rotation_euler = (0, 0, p2)
            zd = DRUMZ(d["fz"]); top = g.z + 0.19; paid = max(0.0, (zd - RD) - top)                 # chain paid out below the drum
            d["drum"].matrix_world = Matrix.Translation((p.x, p.y, zd)) @ Matrix.Rotation(p2, 4, "Z") @ Matrix.Rotation(math.pi / 2, 4, "Y") @ Matrix.Rotation(paid / RD, 4, "Z")
            for j, o in enumerate(d["chain"]):
                zc = top + 0.012 + j * CP + 0.018; on = zc + 0.018 < zd - RD + 0.01
                o.hide_render = not on; o.location = (p.x, p.y, zc) if on else (0, 0, -5); o.rotation_euler = (0, 0, p2 + (math.pi / 2 if j % 2 else 0))
            d["pa"].matrix_world = Matrix.Translation((H.x, H.y, ZPA)) @ Matrix.Rotation(p1, 4, "Z")      # pinion A is fixed to link 1
            d["pb"].matrix_world = Matrix.Translation((H.x, H.y, ZPB)) @ Matrix.Rotation(p2, 4, "Z")      # pinion B turns the shoulder sprocket
            d["sp"][0].matrix_world = Matrix.Translation((H.x, H.y, ZCH)) @ Matrix.Rotation(p2, 4, "Z")
            d["sp"][1].matrix_world = Matrix.Translation((E.x, E.y, ZCH)) @ Matrix.Rotation(p2, 4, "Z")   # elbow sprocket fixed to the forearm
            nv = Vector((-math.sin(p1), math.cos(p1), 0)); dv = Vector((math.cos(p1), math.sin(p1), 0)); run_ = RS * (p2 - p1)
            for j, o in enumerate(d["loop"]):
                u_ = (j * 2 * L1 / NLOOP + run_) % (2 * L1)
                q_ = (H + dv * u_ + nv * RS) if u_ < L1 else (H + dv * (2 * L1 - u_) - nv * RS)
                o.location = (q_.x, q_.y, ZCH); o.rotation_euler = (0, 0, p1)
            d["tg"].location = g; d["tg"].rotation_euler = (0, 0, p2)
            sweep = (s.sgn * (a - (s.g - 2 * s.sgn))) % 360.0; hold = sweep < s.turn + 2 + D_OPEN           # tongs close at the grab, open at the drop
            w = JAW_HOLD if hold else JAW_OPEN
            for j, sx in zip(d["jaws"], (-1, 1)): j.location = (sx * w, 0, 0.085)
    def carry(s, dt):
        """item gripped at dt = 0 (hinge 2 deg short of the back station); rides `turn` degrees; returns None once let go"""
        sweep = OMEGA * dt
        if sweep < s.turn + 2 + D_OPEN: return s.grip(s.g - 2 * s.sgn + s.sgn * sweep) + Vector((0, 0, 0.02))
        return None
    def dur(s): return (s.turn + 2 + D_OPEN) / OMEGA                    # let go at +5 past the drop station (v03: 2 short of it)
    def rel_pt(s): return s.grip(s.d + s.sgn * D_OPEN) + Vector((0, 0, 0.02))
    def fall(s, tf, p1):
        """free fall from the let-go point to p1; None once landed"""
        p0 = s.rel_pt(); h = max(0.01, p0.z - p1.z); tl = math.sqrt(2 * h / 9.81)
        if tf >= tl: return None
        u = (tf / tl) ** 2; return Vector((p0.x + (p1.x - p0.x) * tf / tl, p0.y + (p1.y - p0.y) * tf / tl, p0.z - h * u))
    def grabs(s, t0, t1):
        k0 = math.floor((t0 - s.ph) / P); return [s.ph + k * P for k in range(k0, k0 + int((t1 - t0) / P) + 2)]

# ================= the layouts =================
if SINGLE:
    # single unit on the loop: in-belt -> Turntable (180 deg) -> 2x2 machine -> Turntable (90 deg corner) -> out-belt
    belt("BeltIn", -5.6, 1.5, 0.0); belt("BeltOut", 2.6, 8.2, 4.0)
    fb = empty("FeedBin"); tub("FeedBin", 0.45, 0.45, 0.55, 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, 1.02, fb, k=1.6)
    lattice("FeedBin_Frame", -0.38, -0.38, 0.38, 0.38, 0, 0.5, t=0.045, bay=0.5, parent=fb); fb.location = (-5.9, 0, 0)
    cb = empty("CatchBin"); tub("CatchBin", 0.45, 0.5, 0.05, 0.5, cb); barstack("CatchBin_Bars", 0.3, cb, rows=(3, 2), L=0.5); cb.location = (8.65, 4.0, 0)
    armor("Mach_Body", (0.55, 1.55, 0), (2.45, 3.45, 0.55), pitch=0.15); box("Mach_Deck", (0.53, 1.53, 0.55), (2.47, 3.47, 0.62), STEEL_D)
    for (a, b) in (((0.68, 1.68), (1.32, 1.74)), ((0.68, 2.26), (1.32, 2.32)), ((0.68, 1.68), (0.74, 2.32)), ((1.26, 1.68), (1.32, 2.32))):
        box("Mach_Hopper", (a[0], a[1], 0.62), (b[0], b[1], 0.92), STEEL_D)
    studs("Mach_HopperBolts", [(x, y, 0.9) for x in (0.71, 1.29) for y in run(1.71, 2.29, 0.14)], 0.04)
    armor("Mach_Press", (0.65, 2.65, 0.62), (1.35, 3.35, 1.45), pitch=0.14); box("Mach_PressCap", (0.62, 2.62, 1.45), (1.38, 3.38, 1.52), STEEL_D)
    press = box("Mach_PressHead", (0.8, 2.5, 0.75), (1.2, 2.66, 1.05), STRIPE)
    cyl("Mach_Stack", (2.2, 1.8, 1.0), 0.11, 0.8, STEEL_D); cyl("Mach_StackCap", (2.2, 1.8, 1.43), 0.16, 0.08, STEEL)
    box("Mach_Tray", (1.68, 2.68, 0.62), (2.32, 3.32, 0.66), STEEL_D)
    box("Mach_Window", (1.6, 1.54, 0.18), (2.1, 1.56, 0.42), GLOW, metal=0, rough=0.5, emit=2.5)
    box("Mach_Handle", (2.46, 2.2, 0.3), (2.49, 2.5, 0.34), STRIPE)
    HOP, TRAY = Vector((1.0, 2.0, 0.7)), Vector((2.0, 3.0, 0.66))
    TTS = [Turntable("TTIn", 1, 1, -90.0, 90.0, BZ, 0.85),        # back = belt tile (1, 0); front drop into the hopper (180 deg)
           Turntable("TTOut", 3, 3, 180.0, 90.0, TRAY.z, BZ)]     # back = machine tray (2, 3); side drop onto the out-belt at (3, 4) (90 deg corner)
    TI, TO = TTS
elif ROW:
    # a full row: belt / Turntables on every tile / machine row (Systems' tightest legal layout), all 180 deg drops
    NROW = 4                                                    # Systems v02: a row of 3-4 side by side
    belt("BeltIn", -3.6, NROW - 0.4, 0.0)
    fb = empty("FeedBin"); tub("FeedBin", 0.45, 0.45, 0.55, 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, 1.02, fb, k=1.6)
    lattice("FeedBin_Frame", -0.38, -0.38, 0.38, 0.38, 0, 0.5, t=0.045, bay=0.5, parent=fb); fb.location = (-3.9, 0, 0)
    for m in range(NROW // 2):   # 2x2 machines, each with an intake over both of its front tiles
        x0 = 2 * m - 0.45; armor("Mach_Body", (x0, 1.55, 0), (x0 + 1.9, 3.45, 0.55), pitch=0.15); box("Mach_Deck", (x0 - 0.02, 1.53, 0.55), (x0 + 1.92, 3.47, 0.62), STEEL_D)
        for cx in (2 * m, 2 * m + 1):
            for (a, b) in (((cx - 0.32, 1.68), (cx + 0.32, 1.74)), ((cx - 0.32, 2.26), (cx + 0.32, 2.32)), ((cx - 0.32, 1.68), (cx - 0.26, 2.32)), ((cx + 0.26, 1.68), (cx + 0.32, 2.32))):
                box("Mach_Hopper", (a[0], a[1], 0.62), (b[0], b[1], 0.92), STEEL_D)
        armor("Mach_Press", (x0 + 0.5, 2.65, 0.62), (x0 + 1.4, 3.35, 1.3), pitch=0.14); box("Mach_PressCap", (x0 + 0.47, 2.62, 1.3), (x0 + 1.43, 3.38, 1.36), STEEL_D)
        box("Mach_Window", (x0 + 0.6, 1.54, 0.18), (x0 + 1.3, 1.56, 0.42), GLOW, metal=0, rough=0.5, emit=2.5)
    TTS = [Turntable("TT%d" % x, x, 1, -90.0, 90.0, BZ, 0.85) for x in range(NROW)]
else:
    # two neighbouring Turntables, each a 90 deg corner drop: back belts run in along +y, out belts leave left (-x) and right (+x)
    for nm, x in (("BeltInA", 1), ("BeltInB", 2)):
        e = empty(nm); belt(nm, -4.4, 0.4, 0.0, par=e); e.location = (x, 0, 0); e.rotation_euler = (0, 0, math.pi / 2)
    e = empty("BeltOutL"); belt("BeltOutL", -0.4, 4.4, 0.0, par=e); e.location = (0, 1, 0); e.rotation_euler = (0, 0, math.pi)
    belt("BeltOutR", 2.6, 7.4, 1.0)
    TTS = [Turntable("TTA", 1, 1, -90.0, 180.0, BZ, BZ),         # back = belt tile (1, 0); left drop onto the out belt at (0, 1)  (90 deg)
           Turntable("TTB", 2, 1, -90.0, 0.0, BZ, BZ)]           # back = belt tile (2, 0); right drop onto the out belt at (3, 1) (90 deg, or 270 the long way in B)
NB = [(A, B) for i, A in enumerate(TTS) for B in TTS[i + 1:] if abs(A.tx - B.tx) + abs(A.ty - B.ty) == 1]   # neighbours

# ================= motion =================
def items(t):
    ores, bars = [], []
    for T in TTS:
        if SINGLE and T is not TTS[0]: continue
        dst = Vector((T.c.x, 2.0, 0.7))
        for tk in T.grabs(t - 12.0, t + 9.0):
            dt = t - tk
            if dt < 0:
                if PAIR:
                    y = T.S["g"].y - BV * (-dt)
                    if y > -4.25: ores.append(Vector((T.S["g"].x, y, BZ)))
                else:
                    x = T.S["g"].x - BV * (-dt)
                    if x > (max(-3.5, T.S["g"].x - 1.3) if ROW else -5.5): ores.append(Vector((x, 0.0, BZ)))
                continue
            p = T.carry(dt)
            if p is not None: ores.append(p); continue
            tf = dt - T.dur()
            if PAIR:
                land = Vector((T.S["d"].x, T.S["d"].y, BZ + 0.02)); f = T.fall(tf, land)
                if f is not None: ores.append(f); continue
                tl = tf - math.sqrt(2 * max(0.01, T.rel_pt().z - land.z) / 9.81)
                sx = 1 if T.S["d"].x > T.c.x else -1; x = T.S["d"].x + sx * BV * tl
                if -4.25 < x < 7.25: ores.append(Vector((x, T.S["d"].y, BZ)))
            else:
                f = T.fall(tf, dst)
                if f is not None: ores.append(f)
    if SINGLE:
        for tj in TO.grabs(t - 7.0, t + 1.0):
            dt = t - tj
            if -0.55 <= dt < 0:   # the bar comes out of the machine onto the tray
                e = 1 - (-dt) / 0.55; bars.append(Vector((TRAY.x, TRAY.y - 0.25 * (1 - e), 0.42 + (TRAY.z - 0.42) * ss(0, 0.6, e)))); continue
            if dt < 0: continue
            p = TO.carry(dt)
            if p is not None: bars.append(p); continue
            tf = dt - TO.dur(); land = Vector((TO.S["d"].x, TO.S["d"].y, BZ + 0.02)); f = TO.fall(tf, land)
            if f is not None: bars.append(f); continue
            x = TO.S["d"].x + BV * (tf - math.sqrt(2 * max(0.01, TO.rel_pt().z - land.z) / 9.81))
            if x < 8.1: bars.append(Vector((x, TO.S["d"].y, BZ)))
    return ores, bars
def frame(t):
    slats(t)
    for T in TTS: T.pose(t)
    clashes(t)
    if SINGLE:
        ph = ((t - TO.ph + 0.3) % P) / P; press.location.z = 0.9 - 0.12 * math.sin(math.pi * ss(0.0, 1.0, ph / 0.5)) if ph < 0.5 else 0.9
    ores, bars = items(t)
    for pool, vis in ((ORES, ores), (BARS, bars)):
        assert len(vis) <= len(pool), (len(vis), len(pool))
        for i, o in enumerate(pool):
            hide = i >= len(vis); o.location = (0, 0, -5) if hide else vis[i]
            for c in o.children: c.hide_render = hide

# ================= clash check (honest: marks every pass closer than one tong-head width) =================
RINGS = []
for i in range(8):
    bpy.ops.mesh.primitive_torus_add(major_radius=0.2, minor_radius=0.025, major_segments=24, minor_segments=6, location=(0, 0, -5))
    o = bpy.context.object; o.name = "Clash%d" % i; o.data.materials.append(mat("#FF2A1A", metal=0, rough=0.6, emit=4.0)); o.hide_render = True; RINGS.append(o)
def tongpos(T, t):
    out = []
    for d in T.T:
        a = T.hinge_ang(t, d["k"]); H, q = T.tip(a, d["fz"]); out.append(Vector((q.x, q.y, T.gz(a))))
    return out
def fingers(T, t):
    out = []
    for d in T.T:
        a = T.hinge_ang(t, d["k"]); H, E, q, p1, p2 = T.arm(a, d["fz"]); out += [(H.to_2d(), E.to_2d(), d["fz"]), (E.to_2d(), q.to_2d(), d["fz"] - DZ2)]   # both links
    return out
def segd(a, b, c, e):
    """min 2D distance between segments ab and ce (sampled)"""
    return min((a.lerp(b, i / 8.0) - c.lerp(e, j / 8.0)).length for i in range(9) for j in range(9))
FINGW = 0.05
def gaps(t):
    """tong-centre gaps (clash below one head width) + finger gaps (clash below one finger width), neighbours only"""
    res = []
    for A, B in NB:
        for pa in tongpos(A, t):
            for pb in tongpos(B, t):
                if abs(pa.z - pb.z) < 0.25: res.append(((pa - pb).to_2d().length, (pa + pb) / 2))
    return res
def fgaps(t):
    res = []
    for A, B in NB:
        for (a, b, za) in fingers(A, t):
            for (c, e, zb) in fingers(B, t):
                if abs(za - zb) < 0.05: g = segd(a, b, c, e); res.append((g, ((a + b + c + e) / 4).to_3d() + Vector((0, 0, za))))
    return res
def clashes(t):
    hits = [m for g, m in gaps(t) if g < HEADW] + [m for g, m in fgaps(t) if g < FINGW]
    for i, o in enumerate(RINGS):
        on = i < len(hits); o.hide_render = not on
        o.location = (hits[i].x, hits[i].y, hits[i].z + 0.1) if on else (0, 0, -5)
    return len(hits)

# ================= light, cameras =================
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.24, 0.19, 0.16, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.7
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.6; sun.color = (1.0, 0.82, 0.62); sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(58), 0, math.radians(-50))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 24; sc.view_settings.view_transform = "AgX"
try: sc.eevee.use_raytracing = True
except AttributeError: pass
sc.render.resolution_percentage = 100
def pcam(name, loc, look, lens):
    cd = bpy.data.cameras.new(name); cd.clip_end = 200; cd.lens = lens; o = bpy.data.objects.new(name, cd); sc.collection.objects.link(o)
    o.location = loc; o.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); return o
def ocam(name, look, box_pts, yaw=45, pitch=35, aspect=W / H):
    yaw, pitch = math.radians(yaw), math.radians(pitch)
    dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
    cd = bpy.data.cameras.new(name); cd.type = "ORTHO"; cd.clip_end = 200; o = bpy.data.objects.new(name, cd); sc.collection.objects.link(o)
    look = Vector(look); o.location = look - dvec * 40; o.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler()
    right = Vector((math.cos(yaw), -math.sin(yaw), 0)); up = right.cross(dvec).normalized() * -1
    rr = [(p - look).dot(right) for p in box_pts]; uu = [(p - look).dot(up) for p in box_pts]
    cd.ortho_scale = 0.95 * max(max(rr) - min(rr), (max(uu) - min(uu)) * aspect)
    cd.shift_x = (max(rr) + min(rr)) / 2 / cd.ortho_scale; cd.shift_y = (max(uu) + min(uu)) / 2 / cd.ortho_scale; return o
GZ = 1.6; GC = "#F0F0F0"
if SINGLE:
    co = ocam("C_build", (2.0, 2.0, 0.4), [Vector((x, y, z)) for x in (-0.3, 4.1) for y in (-0.5, 4.3) for z in (0, 1.4)], yaw=30, pitch=55)   # tight + steep so the fingers read
    tc = pcam("C_thirdperson", (-2.7, -3.5, 2.7), (1.7, 2.3, 0.35), 22)
    cl = pcam("C_close", (-1.7, -1.5, 2.3), (1.2, 0.9, 0.65), 28)            # looks down onto the open rim + the finger at the back station
    cn = pcam("C_corner", (5.4, 1.2, 2.6), (2.9, 3.4, 0.6), 27)              # the 90 deg corner drop (out Turntable)
    gauge = [box("Gauge_Bar", (0.99, -1.05, GZ - 0.008), (1.01, 2.1, GZ + 0.008), GC, metal=0, rough=1, emit=1.5),
             box("Gauge_Post", (0.99, -1.05, 0), (1.01, -1.03, GZ), GC, metal=0, rough=1, emit=1.5),
             box("Gauge_Arm", (1.0, -1.05, GZ - 0.008), (1.75, -1.03, GZ + 0.008), GC, metal=0, rough=1, emit=1.5)]
    MST.location = (-2.3, -1.4, 0)
elif ROW:
    co = ocam("C_build", (1.5, 1.2, 0.4), [Vector((x, y, z)) for x in (-1.0, 4.0) for y in (-0.7, 3.6) for z in (0, 1.4)], yaw=20, pitch=58)
    cl = pcam("C_close", (1.5, -3.4, 2.9), (1.5, 1.1, 0.6), 24)
    gauge = [box("Gauge_Bar", (-0.6, 1.0, GZ - 0.008), (NROW - 0.4, 1.02, GZ + 0.008), GC, metal=0, rough=1, emit=1.5),
             box("Gauge_Post", (-0.6, 1.0, 0), (-0.58, 1.02, GZ), GC, metal=0, rough=1, emit=1.5)]
    MST.location = (-1.3, 1.0, 0)
if PAIR:
    co = ocam("C_build", (1.5, 0.3, 0.4), [Vector((x, y, z)) for x in (-1.3, 4.3) for y in (-1.6, 2.3) for z in (0, 1.4)], yaw=20, pitch=58)
    cl = pcam("C_close", (1.5, -2.9, 2.9), (1.5, 0.8, 0.7), 24)
    gauge = [box("Gauge_Bar", (-0.6, 1.0, GZ - 0.008), (3.6, 1.02, GZ + 0.008), GC, metal=0, rough=1, emit=1.5),
             box("Gauge_Post", (-0.6, 1.0, 0), (-0.58, 1.02, GZ), GC, metal=0, rough=1, emit=1.5)]
    MST.location = (-0.9, -0.9, 0)
for g in gauge: g.hide_render = True

# ================= checks + render =================
SKIP = ("Clash", "Sphere", "Ground", "Grid", "Engine", "Spire", "Master", "Gauge", "Mach_", "C_", "Sun", "FeedBin", "CatchBin", "Belt")
def maxz():
    dg = bpy.context.evaluated_depsgraph_get(); m = {}
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith(SKIP) or o.location.z < -1 or o.hide_render: continue
        if o.parent and o.parent.name == "Master": continue
        z = max((o.matrix_world @ v.co).z for v in o.evaluated_get(dg).data.vertices); k = o.name.split("_")[0].rstrip("0123456789")
        m[k] = max(m.get(k, 0), z)
    return m
HZ = {}
for i in range(0, NF, 1 if not QUICK else 5):
    frame(i / GFPS); bpy.context.view_layer.update()
    for k, v in maxz().items(): HZ[k] = round(max(HZ.get(k, 0), v), 3)
print("MAXZ", HZ, flush=True)
def still(cam, path, t, rx=1280, ry=720):
    sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = rx, ry; frame(t); bpy.context.view_layer.update()
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
def loop(cam, d, rx=960, ry=540):
    sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = rx, ry
    for i in ([4, 10] if QUICK else range(NF)):
        frame(i / GFPS); sc.render.filepath = os.path.join(d, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
meta = {"drop_phases_deg": dict(arrive=D_ARRIVE, wait=D_WAIT, hold_end=D_HOLD_END, hold=D_HOLD, open=D_OPEN, low_until=D_LOW, lift_until=D_LIFT, window=D_LIFT - D_ARRIVE),
        "drop_dip_m": D_DIP, "hover_above_target_m": D_HOVER, "wait_s": round(D_HOLD / OMEGA, 3), "open_after_station_s": round(D_OPEN / OMEGA, 3), "window_s": round((D_LIFT - D_ARRIVE) / OMEGA, 3), "gfps": GFPS,
        "nt": NT, "layout": LAY, "same": SAME, "turn_s": TURN, "s_per_item": round(P, 3), "rim_r": RIM, "tong_head_w": round(HEADW, 3), "max_z": HZ}
if NB:
    fg = [min([g for g, m in gaps(i / GFPS)] or [9]) for i in range(NF)]
    ff = [min([g for g, m in fgaps(i / GFPS)] or [9]) for i in range(NF)]
    meta["min_tong_gap"] = round(min(min([g for g, m in gaps(i / 60.0)] or [9]) for i in range(int(TURN * 60))), 3)
    meta["min_finger_gap"] = round(min(min([g for g, m in fgaps(i / 60.0)] or [9]) for i in range(int(TURN * 60))), 3)
    meta["clash_frames"] = sum(1 for g, h in zip(fg, ff) if g < HEADW or h < FINGW)
    sc_ = [min(g / HEADW, h / FINGW) for g, h in zip(fg, ff)]; meta["closest_t"] = sc_.index(min(sc_)) / GFPS
    print("GAP tong", meta["min_tong_gap"], "finger", meta["min_finger_gap"], "CLASH FRAMES", meta["clash_frames"], "/", NF, flush=True)
if not QUICK and NT == 3 and SINGLE: bpy.ops.wm.save_as_mainfile(filepath=OUT("PH_Turntable_%s.blend"), copy=True)
if SINGLE:
    HERO = TI.ph + 0.01                      # in Turntable: finger out over the belt, tongs down on the ore, the others riding
    CORNER = TO.ph + (TO.turn + 2 + (D_WAIT + D_HOLD_END) / 2) / OMEGA   # out Turntable: holding the bar still over the out-belt (the wait)
    meta.update(hero_t=HERO, corner_t=CORNER)
    PT0 = TO.ph + (TO.turn + 2) / OMEGA; plan = []
    for r_ in (-40, -28, 0, 13, 24, 52):
        t_ = PT0 + r_ / OMEGA; tongs = []
        for d in TO.T:
            a = TO.hinge_ang(t_, d["k"]); H_, E_, W_, p1, p2 = TO.arm(a, d["fz"]); tongs.append(dict(H=[H_.x, H_.y], E=[E_.x, E_.y], W=[W_.x, W_.y], z=TO.gz(a)))
        plan.append(dict(r=r_, t=t_, rot=TO.sgn * OMEGA * t_ + TO.off, tongs=tongs))
    meta["plan"] = dict(c=[TO.c.x, TO.c.y], rim=RIM, track_r=TR, arcs=TO.arcs, sd=[TO.S["d"].x, TO.S["d"].y], sg=[TO.S["g"].x, TO.S["g"].y], sgn=TO.sgn, frames=plan, L1=L1, L2=L2)
    dc = pcam("C_detail", (0.05, 0.05, 1.95), (1.0, 0.62, 1.3), 30)
    still(co, OUT("iso_%s.png"), HERO, W, H)
    MST.location = (1.75, -1.0, 0)
    for g in gauge: g.hide_render = False
    still(cl, OUT("close_%s.png"), HERO); px = world_to_camera_view(sc, cl, Vector((1.0, -1.05, GZ))); meta["gauge_label_uv"] = [px.x, 1 - px.y]
    for g in gauge: g.hide_render = True
    still(dc, OUT("detail_%s.png"), HERO)                                       # v07: the drive + the chain tong at the grab
    for g in gauge: g.hide_render = False
    if NT == 3:
        still(cn, OUT("corner_%s.png"), CORNER)
        loop(cl, OUT("frames_close_%s"))
        for g in gauge: g.hide_render = True
        MST.location = (-2.3, -1.4, 0)
        loop(cn, OUT("frames_corner_%s"))                       # v04: the corner drop onto the out-belt (wide / build loops unchanged from v03, not re-rendered)
else:
    HERO = meta["closest_t"]; meta["hero_t"] = HERO          # stills at each version's CLOSEST tong pass in the loop (A: clear; B: shows any clash)
    still(co, OUT("iso_%s.png"), HERO, W, H)
    for g in gauge: g.hide_render = False
    still(cl, OUT("close_%s.png"), HERO); px = world_to_camera_view(sc, cl, Vector((-0.6, 1.0, GZ))); meta["gauge_label_uv"] = [px.x, 1 - px.y]
    for g in gauge: g.hide_render = True
    loop(co, OUT("frames_build_%s"), W, H); loop(cl, OUT("frames_close_%s"))
json.dump(meta, open(OUT("meta_%s.json"), "w"), indent=1)
print("DONE", round(time.time() - T0, 1), "s", flush=True)
