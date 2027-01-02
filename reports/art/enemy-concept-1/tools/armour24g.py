"""SHEPHERD-24 GEOMETRY pass (replaces the detail-texture order): one-piece armour shells over a visible black frame, shown in PLAIN FLAT COLOURS. Stills first: builds in memory on the v11b .blend, saves nothing.
  VIEWS=... blender -b <v11b.blend> -P armour24g.py -- <outdir> <prefix>        COVERJSON=<out.json> ... -- x x   writes the 8-direction cover numbers instead of rendering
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
# ---------------- 2 CHEST: a keeled shell with side lips that wrap the front corners of the frame
def chest(sg):
    wk = [(-0.60, 0.26), (-0.34, 0.47), (0.30, 0.50), (0.62, 0.36)]
    def sec(u):
        w = ip(wk, u); return [Bf(x, u, sg * n) for x, n in ((-w - 0.09, 0.28), (-w - 0.09, 0.52), (-w + 0.02, 0.63), (-w * 0.55, 0.715), (w * 0.55, 0.715), (w - 0.02, 0.63), (w + 0.09, 0.52), (w + 0.09, 0.28))]
    return sweep(sec, axis, -0.60, 0.62, mids=(-0.34, 0.30), grooves=(0.0,))
loft('Plate_2_BodyFront', chest(1), 0.05, axis)
# ---------------- 3 BACK: the same family, flatter, two cuts
def back():
    wk = [(-0.64, 0.30), (-0.36, 0.47), (0.30, 0.49), (0.66, 0.36)]
    def sec(u):
        w = ip(wk, u); return [Bf(x, u, -n) for x, n in ((-w - 0.09, 0.28), (-w - 0.09, 0.52), (-w + 0.02, 0.61), (-w * 0.5, 0.67), (w * 0.5, 0.67), (w - 0.02, 0.61), (w + 0.09, 0.52), (w + 0.09, 0.28))]
    return sweep(sec, axis, -0.64, 0.66, mids=(-0.36, 0.30), grooves=(-0.10, 0.40))
loft('Plate_3_BodyBack', back(), 0.05, axis)
# ---------------- 4, 5 FLANKS: a shallow shell each side, its edges over the lips of chest and back
for P_, s in (('Plate_4_FlankRight', -1), ('Plate_5_FlankLeft', 1)):
    xb = 0.735
    def sec(u, s=s):
        k = ip([(-0.44, 0.55), (-0.24, 1.0), (0.34, 1.0), (0.54, 0.60)], u); return [Bf(s * x, u, n * k) for n, x in ((-0.44, xb - 0.08), (-0.34, xb + 0.02), (0.34, xb + 0.02), (0.44, xb - 0.08))]
    loft(P_, sweep(sec, axis, -0.44, 0.54, mids=(-0.24, 0.34), grooves=(0.05,)), 0.045, axis)
# ---------------- 6 SHOULDER GUARD: a faceted dome over the arm drive with a skirt, cut away where the arm leaves
cu, cn = 0.845, 0.035
def ringp(x, r, a0=0.0, a1=360.0, n=10): return [Bf(x, cu + r * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cn + r * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + (0 if a1 - a0 >= 360 else 1))]
sctr = lambda p: Bf(max(p.x, -1.0) if False else -0.95, cu, cn)
loft('Plate_6_ShoulderGuard', [ringp(-1.31, 0.80), ringp(-1.39, 0.74), ringp(-1.45, 0.50), ringp(-1.47, 0.48), ringp(-1.45, 0.46), ringp(-1.50, 0.20), ringp(-1.50, 0.04)], 0.05, sctr, closed=True)
loft('Plate_6_ShoulderGuard', [ringp(x, 0.80, 35, 325) for x in (-1.31, -1.27, -0.98, -0.94)], 0.05, lambda p: Vector((p.x, 0, 0)) + (Bf(0, cu, cn) - Vector((0, 0, 0))) * 1.0 if False else Bf(p.x, cu, cn))
# ---------------- 7, 8 HIP GUARDS: a shield each, turned in at the top and at both edges, narrowing downward
for P_, s in (('Plate_7_HipGuardLeft', 1), ('Plate_8_HipGuardRight', -1)):
    xo = 1.30 if s > 0 else -1.24
    def sec(z, s=s, xo=xo):
        hw = ip([(1.18, 0.30), (1.48, 0.64), (2.34, 0.64), (2.52, 0.50)], z); t_ = ip([(2.38, 0.0), (2.52, 0.20)], z)
        return [Vector((xo + s * (dx - t_), y, z)) for y, dx in ((-hw, -0.26), (-hw, -0.04), (-hw + 0.11, 0.05), (hw - 0.11, 0.05), (hw, -0.04), (hw, -0.26))]
    loft(P_, sweep(sec, lambda p, s=s: Vector((s * 0.85, 0, p.z)), 1.18, 2.52, mids=(1.48, 2.34), grooves=(1.72,)), 0.05, lambda p, s=s: Vector((s * 0.85, 0, p.z)))
    # how it holds: a black hinge bar under the turned-in top, two arms from the hips, two black fixings on the face
    rod('HipShaft', STEEL, (xo - s * 0.12, -0.50, 2.40), (xo - s * 0.12, 0.50, 2.40), 0.05)
    for y_ in (-0.32, 0.32): rod('HipShaft', STEEL, (s * 0.95, y_, 2.30), (xo - s * 0.12, y_, 2.40), 0.04, 4); rod(P_, STEEL, (xo + s * 0.03, y_, 2.12), (xo + s * 0.085, y_, 2.12), 0.055)
# ---------------- mounts on the body (black, on the frame: they stay when a plate is shot off)
for sg in (1, -1):
    for x_ in (-0.28, 0.28):
        rod('Cage', STEEL, Bf(x_, 0.80, sg * 0.40), Bf(x_, 0.69, sg * 0.66), 0.04, 4); rod('Cage', STEEL, Bf(x_ - 0.10, 0.695, sg * 0.67), Bf(x_ + 0.10, 0.695, sg * 0.67), 0.055)       # hinge arms and barrels over the top edge
    box('Cage', STEEL, (-0.07, 0.07), (-0.74, -0.61), (min(sg * 0.42, sg * 0.66), max(sg * 0.42, sg * 0.66)))                                                                     # the latch under the bottom edge
for s in (-1, 1):
    for u0 in (-0.30, 0.22): rod('Cage', STEEL, Bf(s * 0.70, u0, -0.47), Bf(s * 0.70, u0 + 0.20, -0.47), 0.05); rod('Cage', STEEL, Bf(s * 0.52, u0 + 0.10, -0.40), Bf(s * 0.70, u0 + 0.10, -0.47), 0.035, 4)
for P_, sg in (('Plate_2_BodyFront', 1), ('Plate_3_BodyBack', -1)):
    for x_ in (-0.36, 0.36):
        for u_ in (-0.24, 0.44): rod(P_, STEEL, Bf(x_ * 0.5, u_, sg * 0.64), Bf(x_ * 0.5, u_, sg * (0.735 if sg > 0 else 0.69)), 0.05)                                                                               # black fixings through the shell
rod('Plate_6_ShoulderGuard', STEEL, Bf(-1.49, cu, cn), Bf(-1.535, cu, cn), 0.13, 8)
# ---------------- 4 THE CORE CHAMBER: a cradle ring, four claws on the core, cables and two feed pipes from the frame
def cable(a, b, r, sag=0.10, n=3):
    a, b = Vector(a), Vector(b); pts = [a + (b - a) * i / n + Vector((0, 0, -sag * math.sin(math.pi * i / n))) for i in range(n + 1)]
    for p, q_ in zip(pts, pts[1:]): rod('Cage', STEEL, p, q_, r, 5)
for sg in (1, -1):
    rp = [Bf(0.45 * math.cos(math.radians(22.5 + 45 * i)), 0.45 * math.sin(math.radians(22.5 + 45 * i)), sg * 0.10) for i in range(8)]
    for p, q_ in zip(rp, rp[1:] + rp[:1]): rod('Cage', STEEL, p, q_, 0.035, 5)
    for i in range(4):
        a = math.radians(45 + 90 * i); rod('Cage', STEEL, Bf(0.46 * math.cos(a), 0.46 * math.sin(a), sg * 0.10), Bf(0.25 * math.cos(a), 0.25 * math.sin(a), sg * 0.27), 0.045, 4); rod('Cage', STEEL, Bf(0.46 * math.cos(a), 0.46 * math.sin(a), sg * 0.10), Bf(0.52 * math.cos(a) / abs(math.cos(a)), 0.62 * math.sin(a) / abs(math.sin(a)), sg * 0.34), 0.04, 4)
    for x_, u_, xe, ue, r in ((-0.50, 0.55, -0.16, 0.24, 0.028), (0.50, 0.50, 0.20, 0.18, 0.022), (-0.48, -0.55, -0.22, -0.16, 0.022), (0.48, -0.58, 0.14, -0.25, 0.028), (-0.30, 0.62, 0.02, 0.31, 0.02), (0.34, -0.62, -0.04, -0.30, 0.02)):
        cable(Bf(x_, u_, sg * 0.42), Bf(xe, ue, sg * 0.27), r, 0.12)
    for x_ in (-0.13, 0.13): rod('Cage', STEEL, Bf(x_, 0.66, sg * 0.30), Bf(x_, 0.28, sg * 0.16), 0.05, 6)
# ---------------- 5 THE HEAD: black structure (neck, skull frame, sensor drum with two lenses, actuators, jaw bar, cables) with a cowl over the top and back only
rod('Cage', STEEL, Bf(0, 1.02, 0.02), Bf(0, 1.26, 0.14), 0.15, 6); box('Cage', STEEL, (-0.19, 0.19), (1.22, 1.50), (-0.22, 0.48)); rod('Cage', STEEL, Bf(-0.25, 1.34, 0.56), Bf(0.25, 1.34, 0.56), 0.115, 8)
box('Cage', STEEL, (-0.25, 0.25), (1.13, 1.19), (0.26, 0.64))
for s in (-1, 1):
    rod('Cage', STEEL, Bf(s * 0.11, 1.34, 0.56), Bf(s * 0.11, 1.34, 0.715), 0.065, 6); rod('Cage', STEEL, Bf(s * 0.27, 1.08, -0.26), Bf(s * 0.27, 1.45, 0.30), 0.03, 4); rod('Cage', STEEL, Bf(s * 0.27, 1.08, -0.26), Bf(s * 0.27, 1.27, 0.03), 0.05, 6)
    cable(Bf(s * 0.12, 1.30, -0.22), Bf(s * 0.20, 0.98, -0.44), 0.022, 0.05)
def cowl():
    def sec(n):
        hw = ip([(-0.42, 0.27), (-0.30, 0.34), (0.20, 0.36), (0.62, 0.33), (0.84, 0.20)], n); ub = ip([(-0.42, 1.30), (-0.30, 1.24), (0.20, 1.40), (0.62, 1.46), (0.84, 1.52)], n); ut = ip([(-0.42, 1.58), (-0.30, 1.67), (0.20, 1.75), (0.62, 1.70), (0.84, 1.60)], n)
        return [Bf(x, u, n) for x, u in ((-hw, ub), (-hw, ub + 0.14), (-hw * 0.5, ut), (hw * 0.5, ut), (hw, ub + 0.14), (hw, ub))]
    hc = lambda p: Bf(0, 1.36, (p - C).dot(N)); return sweep(sec, hc, -0.42, 0.84, mids=(-0.30, 0.20, 0.62), grooves=(0.40,)), hc
_r, _c = cowl(); loft('Plate_1_Hood', _r, 0.045, _c)
for s in (-1, 1): rod('Cage', STEEL, Bf(s * 0.20, 1.50, -0.05), Bf(s * 0.20, 1.66, -0.05), 0.035, 4)                                 # the posts the cowl sits on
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
    if n == ARM: flat(m, (0.80, 0.76, 0.66))
    elif 'Core' in n or 'Glow' in n: flat(m, (1.0, 0.30, 0.05), 4.0)
    elif 'Fire' in n: flat(m, (1.0, 0.95, 0.55), 3.0)
    else: flat(m, (0.022, 0.022, 0.025))
T2 = tris(); per = {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in O if o.type == 'MESH'}
print('ARMOUR24G tris v11b %d, now %d' % (TV11B, T2), {k: per[k] for k in sorted(per) if k.startswith(('Plate_', 'Cage', 'Core'))})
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
        print('COVER24G', w, res[w])
    res['tris'] = [TV11B, T2]; json.dump(res, open(os.environ['COVERJSON'], 'w'), indent=1)
else: exec(compile(open(os.path.join(HERE, 'look21.py'), encoding='utf-8').read(), 'look21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look21.py')))
