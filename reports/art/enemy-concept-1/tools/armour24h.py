"""SHEPHERD-24h GEOMETRY pass 2 (24g was held by the Lead: soft rounded lumps): HARD SURFACE shells. Flat machined faces, wide chamfers, one belt line and one rake on every plate, upper plate over lower, more frame showing. PLAIN FLAT COLOURS. Stills first: builds in memory on the v11b .blend, saves nothing.
  VIEWS=... blender -b <v11b.blend> -P armour24h.py -- <outdir> <prefix>        COVERJSON=<out.json> ... -- x x   writes the 8-direction cover numbers instead of rendering
Director, 2 Jan: "I like the armor. Before version more. We just need to cover the weakpoint but showing black body structure is cool design. Dont cover everything"; "Only the core and the module is glowing";
"It felt like pieces of mesh place together. Not one armor piece"; "Can the core chamber looks cooler. Like wire attach to the core"; "the shepherd head need to have the bare structure inside too"; "plain shape and plain color first".
Every plate is ONE lofted shell (a section swept along the plate: chamfered rim, a crest, cut grooves, a real thickness), still the same eight shoot-off objects. The crane work light (armour21.py) and the hoist cable stay."""
import bpy, bmesh, sys, os, math, json
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['NOLOOK'] = '1'; os.environ['OPT'] = 'after'; os.environ['WRAP'] = '1'
exec(compile(open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read(), 'armour21.py', 'exec'))          # gives the lamp, Drive_Pan, and the helpers Bf, hull, box, rod, wbox
TV11B = T0
def clear(n, keep=None):
    me = O[n].data; bm = bmesh.new()
    if keep:
        bm.from_mesh(me); ki = [m.name for m in me.materials].index(keep); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index == ki], context='FACES')
    bm.to_mesh(me); bm.free()
for n_ in [o.name for o in O if o.name.startswith('Plate_')] + ['Rags']: clear(n_)          # the eight plates are rebuilt; the chest bars (Rags) are left out of this pass
clear('Cage', GLOW)                                                                          # 3: no glowing seams on the core structure
def ip(keys, u):
    if u <= keys[0][0]: return keys[0][1]
    for (a, va), (b, vb) in zip(keys, keys[1:]):
        if u <= b: return va + (vb - va) * (u - a) / (b - a)
    return keys[-1][1]
def loft(obj, rings, th, ctr, mat=ARM, closed=False):
    """one shell: rings of world points on the OUTER surface; the inner surface is th nearer to ctr(p); rim and end faces close it"""
    o = O[obj]; me = o.data; names = [m.name for m in me.materials]; mi = names.index(mat) if mat in names else (me.materials.append(MAT[mat]) or len(me.materials) - 1)
    inv = o.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(me); R_, M_ = len(rings), len(rings[0]); fs = []
    out = [[bm.verts.new(inv @ p) for p in r] for r in rings]; inn = [[bm.verts.new(inv @ (p + th * (ctr(p) - p).normalized())) for p in r] for r in rings]
    def q(*v):
        try: fs.append(bm.faces.new(v))
        except ValueError: pass
    J = M_ if closed else M_ - 1
    for i in range(R_ - 1):
        for j in range(J): k = (j + 1) % M_; q(out[i][j], out[i][k], out[i + 1][k], out[i + 1][j]); q(inn[i][j], inn[i + 1][j], inn[i + 1][k], inn[i][k])
        if not closed: q(out[i][0], out[i + 1][0], inn[i + 1][0], inn[i][0]); q(out[i][M_ - 1], inn[i][M_ - 1], inn[i + 1][M_ - 1], out[i + 1][M_ - 1])
    for i in (0, R_ - 1):
        for j in range(J): k = (j + 1) % M_; q(out[i][j], inn[i][j], inn[i][k], out[i][k])
    for f in fs: f.material_index = mi; f.smooth = False
    bmesh.ops.recalc_face_normals(bm, faces=fs); bm.to_mesh(me); bm.free()
def sweep(sec, ctr, u0, u1, mids=(), grooves=(), ch=0.04, gd=0.022, gw=0.02):
    """rings along a plate: chamfered ends, plain stations, and cut grooves (a V cut into the surface)"""
    st = [(u0, ch), (u0 + (ch if u1 > u0 else -ch), 0)] + [(m, 0) for m in mids] + [(u1 - (ch if u1 > u0 else -ch), 0), (u1, ch)]
    for g in grooves: st += [(g - gw, 0), (g, gd), (g + gw, 0)]
    st.sort(key=lambda s: s[0] * (1 if u1 > u0 else -1)); return [[p + d * (ctr(p) - p).normalized() for p in sec(u)] for u, d in st]
def uof(p): return (p - C).dot(U)
axis = lambda p: C + uof(p) * U                                                               # the body's own axis: shells on the body get their thickness toward it
# ---------------- the plate builder: a flat machined pan. Front face, a wide chamfer, side walls, a 5 cm rim, hollow behind. Every face planar
def inset(poly, t):
    out = []; n = len(poly)
    for i in range(n):
        p0, p1, p2 = Vector(poly[i - 1]), Vector(poly[i]), Vector(poly[(i + 1) % n]); d1 = (p1 - p0).normalized(); d2 = (p2 - p1).normalized(); n1 = Vector((-d1.y, d1.x)); n2 = Vector((-d2.y, d2.x)); cr = d1.x * d2.y - d1.y * d2.x
        if abs(cr) < 1e-6: out.append(p1 + n1 * t); continue
        a_ = p0 + n1 * t; b_ = p1 + n2 * t; s_ = ((b_ - a_).x * d2.y - (b_ - a_).y * d2.x) / cr; out.append(a_ + d1 * s_)
    return out
def ccw(poly):
    ar = sum(poly[i - 1][0] * poly[i][1] - poly[i][0] * poly[i - 1][1] for i in range(len(poly))); return list(poly) if ar > 0 else list(poly)[::-1]
def sym(right): return ccw(list(right) + [(-a_, b_) for a_, b_ in right[::-1] if abs(a_) > 1e-6])
def pan(obj, fr, outline, h, c, d, th=0.05, keel=0.0, mat=ARM):
    P0, A_, B_, H_ = fr; o = O[obj]; me = o.data; names = [m.name for m in me.materials]; mi = names.index(mat) if mat in names else (me.materials.append(MAT[mat]) or len(me.materials) - 1)
    inv = o.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(me); fs = []; poly = ccw(outline); n = len(poly)
    V = lambda p, z: bm.verts.new(inv @ (P0 + p[0] * A_ + p[1] * B_ + z * H_))
    def f(*v):
        try: fs.append(bm.faces.new(v))
        except ValueError: pass
    fi = inset(poly, c); F = [V(p, h + (keel if keel and abs(p[0]) < 1e-6 else 0)) for p in fi]; Cc = [V(p, h - c) for p in poly]
    if keel:
        ix = [i for i, p in enumerate(fi) if abs(p[0]) < 1e-6]; T, Bt = (ix if fi[ix[0]][1] > fi[ix[1]][1] else ix[::-1])
        for step in (1, -1):
            ch = [T]; i = T
            while i != Bt: i = (i + step) % n; ch.append(i)
            k = len(ch) - 2; m = max(1, (k + 1) // 2)
            for j in range(1, m): f(F[T], F[ch[j]], F[ch[j + 1]])
            f(F[T], F[ch[m]], F[Bt])
            for j in range(m, k): f(F[Bt], F[ch[j]], F[ch[j + 1]])
    else: f(*F)
    for i in range(n): j = (i + 1) % n; f(F[i], F[j], Cc[j], Cc[i])
    if d <= 0: f(*Cc[::-1])
    else:
        W_ = [V(p, h - c - d) for p in poly]; pi = inset(poly, th); Wi = [V(p, h - c - d) for p in pi]; J = [V(p, h - c - th * 0.4) for p in pi]; K = [V(p, h - th) for p in inset(poly, c + th * 0.6)]
        for i in range(n): j = (i + 1) % n; f(Cc[i], Cc[j], W_[j], W_[i]); f(W_[i], W_[j], Wi[j], Wi[i]); f(Wi[i], Wi[j], J[j], J[i]); f(J[i], J[j], K[j], K[i])
        f(*K[::-1])
    for x_ in fs: x_.material_index = mi; x_.smooth = False
    bmesh.ops.recalc_face_normals(bm, faces=fs); bm.to_mesh(me); bm.free()
ZERO = Vector((0, 0, 0)); WY, WZ = Vector((0, 1, 0)), Vector((0, 0, 1))
# THE DESIGN LINE: one BELT LINE round the body at u = 0.12 (upper plate over lower plate, a 5 cm step and a shadow line), one RAKE (about 24 degrees off the body axis) on every lower edge and top corner, 7-9 cm chamfers, a ridge on chest and cowl
# ---------------- 2 CHEST: upper plate with a sharp keel over a lower belly plate with a raised hatch
fr = (C, X, U, N)
pan('Plate_2_BodyFront', fr, sym([(0, 0.20), (0.44, 0.20), (0.44, -0.14), (0.24, -0.60), (0, -0.60)]), 0.71, 0.07, 0.14)
pan('Plate_2_BodyFront', fr, sym([(0, -0.30), (0.16, -0.30), (0.16, -0.40), (0.10, -0.54), (0, -0.54)]), 0.735, 0.025, 0)
pan('Plate_2_BodyFront', fr, sym([(0, 0.66), (0.34, 0.66), (0.50, 0.34), (0.50, 0.14), (0, -0.24)]), 0.76, 0.07, 0.18)
pan('Plate_2_BodyFront', fr, sym([(0, 0.58), (0.08, 0.48), (0.08, 0.02), (0, -0.14)]), 0.81, 0.05, 0)
# ---------------- 3 BACK: the same two plates, flat, with a raised spine panel
fr = (C, X, U, -N)
pan('Plate_3_BodyBack', fr, sym([(0, 0.20), (0.44, 0.20), (0.44, -0.16), (0.26, -0.62), (0, -0.62)]), 0.675, 0.07, 0.11)
pan('Plate_3_BodyBack', fr, sym([(0, 0.68), (0.36, 0.68), (0.50, 0.38), (0.50, 0.14), (0, -0.20)]), 0.72, 0.07, 0.14)
pan('Plate_3_BodyBack', fr, sym([(0, 0.58), (0.11, 0.58), (0.11, 0.24), (0, 0.12)]), 0.75, 0.03, 0)
# ---------------- 4, 5 FLANKS: small plates over the core only; the corners of the torso stay open
for P_, s, hh in (('Plate_4_FlankRight', -1, 0.66), ('Plate_5_FlankLeft', 1, 0.77)):
    fr = (C, N, U, s * X)
    pan(P_, fr, sym([(0, 0.18), (0.32, 0.18), (0.32, -0.10), (0.18, -0.42), (0, -0.42)]), hh - 0.045, 0.06, 0.10)
    pan(P_, fr, sym([(0, 0.50), (0.22, 0.50), (0.36, 0.22), (0.36, 0.14), (0, -0.14)]), hh, 0.06, 0.12)
    rod('Cage', STEEL, Bf(s * 0.48, 0.30, 0), Bf(s * (hh + 0.05), 0.30, 0), 0.13, 8)                                 # one big hub holds each flank plate
# ---------------- 6 SHOULDER GUARD: a raked shield with a raised boss, and a back wing over the arm drive
cu, cn = 0.845, 0.035; fr = (Bf(0, cu, cn), N, U, -X)
pan('Plate_6_ShoulderGuard', fr, sym([(0, 0.84), (0.40, 0.84), (0.72, 0.16), (0.72, -0.26), (0.44, -0.84), (0, -0.84)]), 1.50, 0.08, 0.14)
pan('Plate_6_ShoulderGuard', fr, sym([(0, 0.40), (0.22, 0.40), (0.37, 0.08), (0.37, -0.15), (0.25, -0.40), (0, -0.40)]), 1.54, 0.04, 0)
pan('Plate_6_ShoulderGuard', (C, X, U, -N), [(-0.64, 1.42), (-1.26, 1.42), (-1.40, 1.12), (-1.40, 0.50), (-1.28, 0.24), (-0.64, 0.24)], 0.75, 0.07, 0.10)
rod('Plate_6_ShoulderGuard', STEEL, Bf(-1.40, cu, cn), Bf(-1.60, cu, cn), 0.17, 8)
# ---------------- 7, 8 HIP GUARDS: upper plate over lower plate, the hinge bar in plain sight above
for P_, s, hh in (('Plate_7_HipGuardLeft', 1, 1.34), ('Plate_8_HipGuardRight', -1, 1.28)):
    fr = (ZERO, WY, WZ, Vector((s, 0, 0)))
    pan(P_, fr, sym([(0, 2.06), (0.58, 2.06), (0.58, 1.70), (0.30, 1.10), (0, 1.10)]), hh - 0.045, 0.07, 0.24)
    pan(P_, fr, sym([(0, 2.54), (0.46, 2.54), (0.62, 2.22), (0.62, 2.02), (0, 1.74)]), hh, 0.07, 0.26)
    xb = s * (hh - 0.14); rod('HipShaft', STEEL, (xb, -0.56, 2.60), (xb, 0.56, 2.60), 0.075, 8)
    for y_ in (-0.30, 0.30): rod('HipShaft', STEEL, (s * 0.92, y_, 2.34), (xb, y_, 2.60), 0.055, 6); wbox('HipShaft', STEEL, (min(xb - 0.10, xb + 0.10), y_ - 0.09, 2.46), (max(xb - 0.10, xb + 0.10), y_ + 0.09, 2.70))
# ---------------- mounts on the body: two big hinge knuckles over chest and back, one latch block under each
for sg, nn in ((1, 0.60), (-1, -0.57)):
    for x_ in (-0.24, 0.24):
        rod('Cage', STEEL, Bf(x_ - 0.13, 0.72, nn), Bf(x_ + 0.13, 0.72, nn), 0.085, 8); rod('Cage', STEEL, Bf(x_, 0.92, sg * 0.36), Bf(x_, 0.72, nn), 0.055, 6)
    box('Cage', STEEL, (-0.11, 0.11), (-0.80, -0.62), (min(sg * 0.40, sg * 0.66), max(sg * 0.40, sg * 0.66)))
# ---------------- 4 MORE FRAME: the four open corners of the torso show a chamber rib, an actuator and a cable each
def cable(a, b, r, sag=0.10, n=3, ob='Cage'):
    a, b = Vector(a), Vector(b); pts = [a + (b - a) * i / n + Vector((0, 0, -sag * math.sin(math.pi * i / n))) for i in range(n + 1)]
    for p, q_ in zip(pts, pts[1:]): rod(ob, STEEL, p, q_, r, 5)
for s in (-1, 1):
    for sg in (1, -1):
        rod('Cage', STEEL, Bf(s * 0.57, -0.66, sg * 0.50), Bf(s * 0.57, 0.74, sg * 0.50), 0.05, 6)
        rod('Cage', STEEL, Bf(s * 0.62, -0.58, sg * 0.40), Bf(s * 0.62, -0.02, sg * 0.46), 0.075, 6); rod('Cage', STEEL, Bf(s * 0.62, -0.02, sg * 0.46), Bf(s * 0.62, 0.58, sg * 0.52), 0.04, 6)
        for u_ in (-0.40, 0.10, 0.55): box('Cage', STEEL, (min(s * 0.50, s * 0.64), max(s * 0.50, s * 0.64)), (u_ - 0.035, u_ + 0.035), (min(sg * 0.40, sg * 0.56), max(sg * 0.40, sg * 0.56)))
        cable(Bf(s * 0.60, 0.62, sg * 0.44), Bf(s * 0.66, -0.50, sg * 0.40), 0.03, 0.10, 4)
# ---------------- 4 THE CORE CHAMBER: a cradle ring, four claws gripping the core, four thick cables that plug into it, two feed pipes
for sg in (1, -1):
    rp = [Bf(0.46 * math.cos(math.radians(22.5 + 45 * i)), 0.46 * math.sin(math.radians(22.5 + 45 * i)), sg * 0.12) for i in range(8)]
    for p, q_ in zip(rp, rp[1:] + rp[:1]): rod('Cage', STEEL, p, q_, 0.045, 5)
    for i in range(4):
        a = math.radians(45 + 90 * i); ca, sa = math.cos(a), math.sin(a)
        rod('Cage', STEEL, Bf(0.47 * ca, 0.47 * sa, sg * 0.12), Bf(0.30 * ca, 0.30 * sa, sg * 0.30), 0.065, 5, 0.045); rod('Cage', STEEL, Bf(0.30 * ca, 0.30 * sa, sg * 0.30), Bf(0.20 * ca, 0.20 * sa, sg * 0.27), 0.045, 5, 0.03)
        rod('Cage', STEEL, Bf(0.47 * ca, 0.47 * sa, sg * 0.12), Bf(0.54 * ca / abs(ca), 0.62 * sa / abs(sa), sg * 0.36), 0.05, 5)
    for x_, u_, xe, ue in ((-0.50, 0.52, -0.15, 0.02), (0.50, 0.30, 0.15, 0.04), (-0.46, -0.50, -0.06, -0.17), (0.48, -0.40, 0.08, -0.15)):
        cable(Bf(x_, u_, sg * 0.44), Bf(xe, ue, sg * 0.40), 0.04, 0.13, 4); rod('Cage', STEEL, Bf(xe, ue, sg * 0.41), Bf(xe, ue, sg * 0.27), 0.065, 6)          # the plug and its collar on the core
    for x_ in (-0.13, 0.13): rod('Cage', STEEL, Bf(x_, 0.70, sg * 0.32), Bf(x_, 0.27, sg * 0.20), 0.06, 6)
# ---------------- 5, 6 THE HEAD: black structure (neck, skull frame, sensor drum with two lenses, actuators, jaw bar, cables); the cowl is a ridged roof with a brow, and two cheek guards; the visor cut between them shows the sensor
rod('Cage', STEEL, Bf(0, 1.02, 0.02), Bf(0, 1.26, 0.14), 0.15, 6); box('Cage', STEEL, (-0.19, 0.19), (1.22, 1.50), (-0.22, 0.48)); rod('Cage', STEEL, Bf(-0.25, 1.34, 0.56), Bf(0.25, 1.34, 0.56), 0.115, 8)
box('Cage', STEEL, (-0.25, 0.25), (1.10, 1.17), (0.26, 0.66))
for s in (-1, 1):
    rod('Cage', STEEL, Bf(s * 0.11, 1.34, 0.56), Bf(s * 0.11, 1.34, 0.72), 0.07, 6); rod('Cage', STEEL, Bf(s * 0.27, 1.06, -0.26), Bf(s * 0.27, 1.27, 0.03), 0.055, 6); rod('Cage', STEEL, Bf(s * 0.27, 1.27, 0.03), Bf(s * 0.27, 1.45, 0.30), 0.03, 5)
    cable(Bf(s * 0.12, 1.30, -0.22), Bf(s * 0.20, 0.98, -0.44), 0.03, 0.05); rod('Cage', STEEL, Bf(s * 0.16, 1.50, 0.0), Bf(s * 0.16, 1.62, 0.0), 0.06, 6)
    pan('Plate_1_Hood', (C, N, U, s * X), [(-0.30, 1.46), (0.52, 1.46), (0.68, 1.34), (0.52, 1.14), (-0.12, 1.14), (-0.30, 1.28)], 0.37, 0.05, 0.05, th=0.03)
pan('Plate_1_Hood', (C, X, N, U), sym([(0, 1.02), (0.20, 0.74), (0.37, 0.36), (0.37, -0.22), (0.23, -0.46), (0, -0.46)]), 1.71, 0.07, 0.13)
pan('Plate_1_Hood', (C, X, N, U), sym([(0, 0.90), (0.07, 0.68), (0.07, -0.28), (0, -0.40)]), 1.76, 0.05, 0)
# ---------------- light for the stills only: a crisp key and a rim so flat faces and the dark frame read; a warm light in the chamber (what the core shader should do later)
def lamp(nm, kind, en, col, rot=None, loc=None, ang=3.0):
    l = bpy.data.lights.new(nm, kind); l.energy = en; l.color = col; ob = bpy.data.objects.new(nm, l); bpy.context.scene.collection.objects.link(ob)
    if kind == 'SUN': l.angle = math.radians(ang); ob.rotation_euler = [math.radians(v) for v in rot]
    else: ob.location = loc; l.shadow_soft_size = 0.1
lamp('key24h', 'SUN', float(os.environ.get('KEY', 1.3)), (1.0, 0.97, 0.92), (82, 0, -40))          # low, from the machine's front right: the body leans forward, so chest and belly face down and need a low light (in the game the snow bounce does this)
def _pre(sc, *a_):                                                                                       # the day look's own sun made crisp and the flat sky light turned down, so each flat face gets its own tone
    for w in bpy.data.worlds:
        if w.use_nodes and 'Background' in w.node_tree.nodes: w.node_tree.nodes['Background'].inputs[1].default_value = float(os.environ.get('AMB', 1.0))
    for o_ in bpy.data.objects:
        if o_.type == 'LIGHT' and o_.name == 'sun': o_.data.angle = math.radians(4); o_.data.energy = float(os.environ.get('SUN', 1.9))
bpy.app.handlers.render_pre.append(_pre)
for sg in (1, -1): lamp('chamber24h', 'POINT', 35, (1.0, 0.35, 0.08), loc=Bf(0, 0, sg * 0.56))
for o_ in O:
    if o_.name.startswith('Module') or o_.name in ('Core',): print('MATS', o_.name, [m.name for m in o_.data.materials])
# ---------------- PLAIN FLAT COLOURS: one bone white, one black, one glow (core and kinetic modules). The work light keeps its own pale light
def flat(m, col, emit=0.0):
    if not m.use_nodes: return
    nt = m.node_tree; bs = [n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED']
    if not bs: return
    bs = bs[0]
    for k in ('Base Color', 'Roughness', 'Metallic', 'Emission Color', 'Emission Strength', 'Normal'):
        if k in bs.inputs:
            for l in list(bs.inputs[k].links): nt.links.remove(l)
    bs.inputs['Base Color'].default_value = (*col, 1); bs.inputs['Roughness'].default_value = 0.75; bs.inputs['Metallic'].default_value = 0.0; bs.inputs['Emission Color'].default_value = (*col, 1); bs.inputs['Emission Strength'].default_value = emit
for m in bpy.data.materials:
    n = m.name
    if n == ARM: flat(m, (0.62, 0.595, 0.52))
    elif 'Core' in n or 'Glow' in n: flat(m, (1.0, 0.30, 0.05), 1.6)
    elif 'Fire' in n: flat(m, (1.0, 0.95, 0.55), 3.0)
    else: flat(m, (0.075, 0.078, 0.085))
T2 = tris(); per = {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in O if o.type == 'MESH'}
print('ARMOUR24H tris v11b %d, now %d' % (TV11B, T2), {k: per[k] for k in sorted(per) if k.startswith(('Plate_', 'Cage', 'Core'))})
if os.environ.get('COVERJSON'):
    from mathutils.bvhtree import BVHTree
    WEAK = dict(Core=['Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft'], Module_ArmDrive=['Plate_6_ShoulderGuard'], Module_WalkDrive=['Plate_7_HipGuardLeft'])
    def tris_of(names):
        vs, ps = [], []
        for n in names:
            o = O[n]; me = o.data; me.calc_loop_triangles(); b = len(vs); vs += [o.matrix_world @ v.co for v in me.vertices]; ps += [tuple(b + i for i in t.vertices) for t in me.loop_triangles]
        return vs, ps
    MESH = [o.name for o in O if o.type == 'MESH' and len(o.data.polygons)]; res = {}
    for w, plates in WEAK.items():
        wv, wp = tris_of([w]); selfT = BVHTree.FromPolygons(wv, wp); res[w] = {}
        for tag, off in (('plates_on', []), ('plate_off', plates)):
            ov, op = tris_of([n for n in MESH if n != w and n not in off]); oth = BVHTree.FromPolygons(ov, op); row = []
            for k in range(8):
                az = math.radians(k * 45); eye = Vector((10 * math.sin(az), -10 * math.cos(az), 1.65)); seen = tot = 0.0
                for p in wp:
                    a, b, c = [wv[i] for i in p]; nrm = (b - a).cross(c - a); ar = nrm.length / 2
                    if ar < 1e-9: continue
                    nrm.normalize()
                    for q_ in ((a + b + c) / 3, (4 * a + b + c) / 6, (a + 4 * b + c) / 6, (a + b + 4 * c) / 6):
                        d = q_ - eye; L = d.length; d.normalize(); cs = -nrm.dot(d)
                        if cs <= 0 or selfT.ray_cast(eye, d, L - 0.004)[0] is not None: continue
                        tot += ar * cs / 4
                        if oth.ray_cast(eye, d, L - 0.004)[0] is None: seen += ar * cs / 4
                row.append(round(100 * seen / tot, 1) if tot else 0.0)
            res[w][tag] = row
        print('COVER24H', w, res[w])
    res['tris'] = [TV11B, T2]; json.dump(res, open(os.environ['COVERJSON'], 'w'), indent=1)
else: exec(compile(open(os.path.join(HERE, 'look21.py'), encoding='utf-8').read(), 'look21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look21.py')))
