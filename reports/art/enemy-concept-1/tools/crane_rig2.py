"""SHEPHERD-10 item 2: the CRANE, one pass from blocks to a better model. v02.
Same object names, same pivots, same tree, same clip frames as v01 (crane_rig.py): only the shapes and the materials change.
The setup, the pivots and the clips are taken from crane_rig.py as they are; this file holds the new geometry.
Run headless:  blender -b -P crane_rig2.py -- <fbx_out_dir> <work_dir>      (env EIGHT=1 adds Plate_8_HipGuardRight)"""
import bpy, bmesh, sys, os, math, json
from collections import defaultdict
from mathutils import Vector, Matrix
argv = sys.argv[sys.argv.index('--') + 1:]
FBXDIR, PICDIR = argv[0], argv[1]
NAME = 'PH_ShepherdCrane_s0_v02' + ('_8plates' if os.environ.get('EIGHT') == '1' else '')
EIGHT = os.environ.get('EIGHT') == '1'
HERE = os.path.dirname(os.path.abspath(__file__))
v1 = open(os.path.join(HERE, 'crane_rig.py'), encoding='utf-8').read()
def part(a, b): return v1[v1.index(a):v1.index(b)]
exec(part('R = math.radians', '# ------------------------------------------------------------------ rest pose'))
if EIGHT: STATIC['Plate_8_HipGuardRight'] = 'Hips'
STATIC.update(Stack_WalkDrive='Hips', Emit_WalkDrive='Hips', Emit_ArmDrive='Body', Emit_Core='Body')      # v02b: the exhaust stack and three empties where the game puts its effects

# ------------------------------------------------------------------ rest pose (as v01)
p0 = pose(V, 2.45); p0['swing'] = 0.0
N0, X0 = nodes(p0)
sd = (math.cos(R(p0['sp'])), math.sin(R(p0['sp']))); nd = (-sd[1], sd[0]); hz = p0['hz']; Xb = p0['X'] - p0['Xf']
def B(u, n, y=0.0): return Vector((Xb + u * sd[0] + n * nd[0], y, hz + u * sd[1] + n * nd[1]))
PIV = {k: v[0].copy() for k, v in N0.items()}

# ------------------------------------------------------------------ primitives that remember their material
MI = dict(Steel=0, Plate=1, Module=2, Core=3, Glow=4, Fire=5, Frost=6); CUR = ['Steel']
def mset(m): CUR[0] = m
def _mark(fn):
    def f(k, *a, **kw):
        n0 = len(BM[k].faces); fn(k, *a, **kw)
        for i, fc in enumerate(BM[k].faces):
            if i >= n0: fc.material_index = MI[CUR[0]]
    return f
def _hull(k, pts):
    bm_ = BM[k]; vs = [bm_.verts.new(Vector(p)) for p in pts]; r = bmesh.ops.convex_hull(bm_, input=vs)
    junk = [g for g in r.get('geom_interior', []) + r.get('geom_unused', []) if isinstance(g, bmesh.types.BMVert) and g.is_valid and not g.link_faces]
    if junk: bmesh.ops.delete(bm_, geom=junk, context='VERTS')
def _beam(k, p0_, p1_, secs, ch=0.22):
    """a forged bar: eight-sided, lofted through sections (fraction along, width across the machine, thickness in its plane)"""
    M, Ln = frame(p0_, p1_); bm_ = BM[k]; rings = []
    for s, w, t in secs:
        c = ch * min(w, t); hw, ht = w / 2, t / 2; x = (s - 0.5) * Ln
        rings.append([bm_.verts.new(M @ Vector((x, y, z))) for y, z in ((hw - c, ht), (hw, ht - c), (hw, -ht + c), (hw - c, -ht), (-hw + c, -ht), (-hw, -ht + c), (-hw, ht - c), (-hw + c, ht))])
    for a_, b_ in zip(rings, rings[1:]):
        for i in range(8): bm_.faces.new((a_[i], a_[(i + 1) % 8], b_[(i + 1) % 8], b_[i]))
    bm_.faces.new(rings[0]); bm_.faces.new(rings[-1][::-1])
bar, cyl, cube, ball, hull, beam = _mark(bar), _mark(cyl), _mark(cube), _mark(ball), _mark(_hull), _mark(_beam)
def Y(p, y): return Vector((p[0], y, p[2] if len(p) > 2 else p[1]))
def hub(k, c, y0, y1, r, segs=12): cyl(k, Y(c, y0), Y(c, y1), r, segs=segs)
def cbox(k, u0, u1, n0, n1, y0, y1, c=0.05):
    pts = []
    for u, su in ((u0, 1), (u1, -1)):
        for n, sn in ((n0, 1), (n1, -1)):
            for y, sy in ((y0, 1), (y1, -1)): pts += [B(u + su * c, n, y), B(u, n + sn * c, y), B(u, n, y + sy * c)]
    hull(k, pts)
def un(pt): return Vector(pt).normalized()
def fork(k, J, dv, w, r, yc):
    """the parent's end at a joint: two cheeks with round ends, a pin through them"""
    for s in (-1, 1):
        y = yc + s * (w / 2 - w * 0.14); bar(k, Y(J - dv * r * 1.25, y), Y(J, y), w * 0.28, r * 1.5); hub(k, J, y - w * 0.14, y + w * 0.14, r, 10)
    hub(k, J, yc - w * 0.56, yc + w * 0.56, r * 0.34, 6)

Lt, Wt, Dt = V['Lt'], V['Wt'], V['Dt']
# ================================================================== TORSO: a cage of forged members round the core
mset('Steel')
hull('Cage', [B(0.02 + 0.36 * math.cos(i * math.pi / 4 + math.pi / 8), 0.02 + 0.36 * math.sin(i * math.pi / 4 + math.pi / 8), y) for i in range(8) for y in (-0.38, 0.38)])      # pelvis casting round the hip shaft
cbox('Cage', 0.16, 0.36, -0.30, 0.40, -0.40, 0.40, 0.05)                                   # cage floor
cbox('Cage', 0.76 * Lt, 1.95, -0.30, 0.44, -0.43, 0.43, 0.07)                              # shoulder yoke
hub('Cage', B(0.9 * Lt, 0.0), -0.43, -0.62, 0.15, 8)                                       # the stub the arm drive sits on
beam('Cage', B(0.10, 0.27), B(0.80 * Lt, 0.27), [(0, 0.30, 0.22), (1, 0.26, 0.20)], 0.28)  # spine
for u in (0.45, 0.80, 1.15): beam('Cage', B(u - 0.05, 0.27), B(u + 0.05, 0.27), [(0, 0.38, 0.28), (1, 0.38, 0.28)], 0.25)
CORN = ((-0.30, 0.36), (-0.30, -0.36), (0.40, 0.36), (0.40, -0.36))
for n_, y in CORN: beam('Cage', B(0.30, n_, y), B(0.78 * Lt, n_, y), [(0, 0.09, 0.09), (1, 0.09, 0.09)], 0.2)
for u in (0.31 * Lt, 0.60 * Lt):
    q = [B(u, -0.30, -0.36), B(u, -0.30, 0.36), B(u, 0.40, 0.36), B(u, 0.40, -0.36)]
    for i in range(4): cyl('Cage', q[i], q[(i + 1) % 4], 0.04, segs=4)
c = B(Lt * 0.455, Dt * 0.04); PIV['Core'] = c.copy(); PIV['Cage'] = PIV['Body'].copy()
cyl('Cage', c + Vector((0, -0.36, 0)), c + Vector((0, -0.31, 0)), 0.05, segs=5); cyl('Cage', c + Vector((0, 0.31, 0)), c + Vector((0, 0.36, 0)), 0.05, segs=5); cyl('Cage', B(Lt * 0.455, 0.17), B(Lt * 0.455, 0.27), 0.06, segs=5)
for u in (0.55, 1.25):                                                                       # standoffs: the armour is held OFF the body on posts, with a gap you can see through
    for y in (-0.30, 0.30): cyl('Cage', B(u, -0.33, y), B(u, -0.48, y), 0.035, segs=5); cyl('Cage', B(u, 0.43, y), B(u, 0.54, y), 0.035, segs=5)
for u in (0.62, 1.28):
    for n_ in (-0.14, 0.24): cyl('Cage', B(u, n_, -0.39), B(u, n_, -0.51), 0.035, segs=5); cyl('Cage', B(u, n_, 0.39), B(u, n_, 0.54), 0.035, segs=5)
mset('Glow')                                                                                # the seam glow: a hot strip on each corner post, seen in the gaps between the body plates
for n_, y in CORN:
    o = Vector((0, 0.045 * (1 if y > 0 else -1), 0)) + (B(0, 1) - B(0, 0)) * (0.045 if n_ > 0 else -0.045)
    beam('Cage', B(0.34, n_, y) + o, B(0.76 * Lt, n_, y) + o, [(0, 0.05, 0.05), (1, 0.05, 0.05)], 0.2)
# the CORE: an ember ball in two iron hoops
mset('Core'); bmesh.ops.create_icosphere(BM['Core'], subdivisions=2, radius=0.27, matrix=Matrix.Translation(c))
for fc in BM['Core'].faces: fc.material_index = MI['Core']
mset('Steel')
for ax in (0, 1):
    for i in range(8):
        a0, a1 = i * math.pi / 4, (i + 1) * math.pi / 4; f = (lambda a_: c + (Vector((0, math.cos(a_), 0)) + (B(0, 1) - B(0, 0)) * math.sin(a_)) * 0.31) if ax == 0 else (lambda a_: c + ((B(1, 0) - B(0, 0)) * math.cos(a_) + (B(0, 1) - B(0, 0)) * math.sin(a_)) * 0.31)
        cyl('Core', f(a0), f(a1), 0.035, segs=4)

# ================================================================== PLATES: each its own readable shape, each one convex
mset('Plate')
def dark_edge(nm, n0, inn):
    """every face that touches the inner outline (the back and the bevel band) is bare dark steel: the plate shows its thickness"""
    for fc in list(BM[nm].faces)[n0:]:
        if any(min((v.co - q).length for q in inn) < 1e-5 for v in fc.verts): fc.material_index = MI['Steel']
def bolt(nm, p, r=0.045):
    mset('Steel'); hull(nm, [p + Vector(q) * r for q in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))]); mset('Plate')
def slab(nm, outline, to3, inner, outer, inset, extra=(), piv=None, bolts=0.84):
    """a cast plate: an outline on the inner face, the same pulled in on the outer face, ridge points, a bolt at every corner"""
    cx = sum(p[0] for p in outline) / len(outline); cy = sum(p[1] for p in outline) / len(outline)
    inn = [to3(a_, b_, inner) for a_, b_ in outline]
    pts = inn + [to3(cx + (a_ - cx) * (1 - inset), cy + (b_ - cy) * (1 - inset), outer) for a_, b_ in outline] + [to3(*e) for e in extra]
    PIV[nm] = piv if piv is not None else to3(cx, cy, (inner + outer) / 2); mset('Plate'); n0 = len(BM[nm].faces); hull(nm, pts); dark_edge(nm, n0, inn)
    if bolts:
        for a_, b_ in outline: bolt(nm, to3(cx + (a_ - cx) * (1 - inset) * bolts, cy + (b_ - cy) * (1 - inset) * bolts, outer + (outer - inner) * 0.15))
def sym(h): return h + [(u, -y) for u, y in reversed(h)]
# 2 breastplate: a shield with a keel, pointed at the bottom
slab('Plate_2_BodyFront', sym([(1.52, 0.44), (1.05, 0.46), (0.55, 0.40), (0.19, 0.10)]), lambda u, y, n: B(u, n, y), -0.47, -0.58, 0.09, extra=[(1.42, 0.0, -0.69), (0.32, 0.0, -0.66)], piv=B(0.45 * Lt, -0.54 * Dt))
# 3 back plate: an arched slab, a gravestone
slab('Plate_3_BodyBack', sym([(0.12, 0.47), (1.35, 0.47), (1.55, 0.34), (1.62, 0.12)]), lambda u, y, n: B(u, n, y), 0.53, 0.63, 0.08, extra=[(0.40, 0.0, 0.69), (1.30, 0.0, 0.69)], piv=B(0.45 * Lt, 0.64 * Dt))
# 4, 5 flank doors: eight-sided, with a boss over the core
FL = [(0.42, -0.10), (0.42, 0.30), (0.70, 0.44), (1.30, 0.44), (1.48, 0.20), (1.48, -0.20), (1.25, -0.36), (0.65, -0.36)]
for s, nm in ((-1, 'Plate_4_FlankRight'), (1, 'Plate_5_FlankLeft')):
    fi, fo, fb = (0.50, 0.585, 0.61) if s < 0 else (0.53, 0.63, 0.69)          # the right door sits closer: the arm drive is just outside it
    slab(nm, FL, lambda u, n, y: B(u, n, y), s * fi, s * fo, 0.10, extra=[(0.86, 0.04, s * fb)], piv=B(0.45 * Lt, 0.05 * Dt, s * (Wt * 0.5 + 0.06)))
# 1 hood: a beaked cowl on top of the yoke. It hides nothing.
PIV['Plate_1_Hood'] = B(Lt + 0.40, -Dt * 0.4)
hull('Plate_1_Hood', [B(u, n, s * w) for u, n, w in ((1.97, -0.36, 0.40), (1.97, 0.42, 0.40), (2.30, 0.30, 0.30), (2.62, -0.15, 0.16), (2.45, -0.80, 0.10), (2.00, -0.62, 0.34)) for s in (-1, 1)])
mset('Steel'); PIV['Rags'] = B(Lt * 0.5, -Dt * 0.62)
for i in range(5):
    u = 0.42 + 0.22 * i; y = (i % 3 - 1) * 0.26; top = B(u, -0.60 - 0.09 * (1 - abs(y) / 0.44), y); ln = 0.5 + 0.22 * ((i * 7) % 4)
    beam('Rags', top, top + Vector((0, 0, -ln)), [(0, 0.15, 0.025), (0.8, 0.13, 0.025), (1, 0.03, 0.02)], 0.1)

# ================================================================== HIPS
yo = V['sw'] + V['lt'] / 2                                         # 0.86: the outer face of the thigh hub
HP = Vector((Xb, 0, hz)); PIV['HipShaft'] = PIV['Hips'].copy()
hub('HipShaft', HP, -0.90, 1.05, 0.13, 8); hub('HipShaft', HP, -0.96, -0.87, 0.27, 10); hub('HipShaft', HP, -1.00, -0.96, 0.12, 6)          # shaft, the right bearing cap
for i in range(4): a_ = i * math.pi / 2 + 0.6; cyl('HipShaft', Vector((Xb + 0.19 * math.cos(a_), -0.96, hz + 0.19 * math.sin(a_))), Vector((Xb + 0.19 * math.cos(a_), -0.985, hz + 0.19 * math.sin(a_))), 0.035, segs=5)
# WALK DRIVE: a spoked flywheel with a crank and a counterweight, on the LEFT hip
mset('Module'); yw0, yw1 = yo + 0.045, yo + 0.155
for i in range(12):
    a0, a1 = i * math.pi / 6, (i + 1) * math.pi / 6; q0 = Vector((Xb + 0.49 * math.cos(a0), (yw0 + yw1) / 2, hz + 0.49 * math.sin(a0))); q1 = Vector((Xb + 0.49 * math.cos(a1), (yw0 + yw1) / 2, hz + 0.49 * math.sin(a1)))
    bar('Module_WalkDrive', q0 + (q0 - q1) * 0.04, q1 + (q1 - q0) * 0.04, yw1 - yw0, 0.11)
for i in range(6): a_ = i * math.pi / 3; bar('Module_WalkDrive', Vector((Xb + 0.12 * math.cos(a_), (yw0 + yw1) / 2, hz + 0.12 * math.sin(a_))), Vector((Xb + 0.46 * math.cos(a_), (yw0 + yw1) / 2, hz + 0.46 * math.sin(a_))), 0.06, 0.07)
hub('Module_WalkDrive', HP, yw0 - 0.005, yw1 + 0.03, 0.15, 10)
hull('Module_WalkDrive', [Vector((Xb + r_ * math.cos(a_), y, hz + r_ * math.sin(a_))) for r_, aa in ((0.16, (2.4, 3.9)), (0.43, (2.5, 3.14, 3.8))) for a_ in aa for y in (yw1, yw1 + 0.05)])      # counterweight lobe
cyl('Module_WalkDrive', Vector((Xb + 0.34, yw1 - 0.02, hz)), Vector((Xb + 0.34, yw1 + 0.07, hz)), 0.055, segs=6)                                                                     # crank pin
mset('Glow'); hub('Module_WalkDrive', HP, yw1 + 0.03, yw1 + 0.06, 0.11, 8)                 # hot hub cap: the cue under the hip guard
# the exhaust of the walk drive: a band over the wheel and two stacks that stand up BEHIND the hip guard, so the smoke shows with the plate on
mset('Steel'); ysk = yo + 0.10; PIV['Stack_WalkDrive'] = Vector((Xb, ysk, hz))
def wp(a_, r_=0.60): return Vector((Xb + r_ * math.cos(R(a_)), ysk, hz + r_ * math.sin(R(a_))))
for a_ in range(60, 150, 18): bar('Stack_WalkDrive', wp(a_), wp(a_ + 18), 0.13, 0.05)
tp = Vector((Xb - 0.56, ysk, hz + 1.24)); cyl('Stack_WalkDrive', wp(126), tp, 0.075, segs=6); cyl('Stack_WalkDrive', tp - (tp - wp(126)).normalized() * 0.16, tp, 0.105, segs=6)
tp2 = Vector((Xb - 0.24, ysk, hz + 1.02)); cyl('Stack_WalkDrive', wp(100), tp2, 0.055, segs=5)
PIV['Emit_WalkDrive'] = tp.copy(); PIV['Emit_Core'] = c.copy()
mset('Steel'); hub('HipShaft', HP, 1.05, 1.335, 0.07, 6); hub('HipShaft', HP, 1.27, 1.335, 0.15, 6)          # the bolt and nut the hip guard hangs on
# 7 hip guard: a five-sided tasset, point down, with a keel
mset('Plate')
TAS = [(-0.55, 0.55), (0.55, 0.55), (0.68, -0.05), (0.0, -0.85), (-0.68, -0.05)]
slab('Plate_7_HipGuardLeft', TAS, lambda x, z, y: Vector((Xb + x, y, hz + z)), yo + 0.245, yo + 0.335, 0.12, extra=[(0.0, 0.40, yo + 0.395), (0.0, -0.55, yo + 0.395)], piv=Vector((Xb, yo + 0.25, hz)))
if EIGHT: slab('Plate_8_HipGuardRight', TAS, lambda x, z, y: Vector((Xb + x, y, hz + z)), -1.02, -1.09, 0.10, piv=Vector((Xb, -(yo + 0.25), hz)))      # Systems' plain right hip plate

# ================================================================== LEGS: hub at the hip, fork at the knee, hub and lugs at the ankle
mset('Steel'); lt = V['lt']
for s, nm in SIDES:
    y = s * V['sw']; K = X0['K'][nm]; ank = N0['Foot_' + nm][0]; hip = Y(HP, y); T, S_, Fo = 'Thigh_' + nm, 'Shin_' + nm, 'Foot_' + nm
    dv = un(K - hip); hub(T, hip, y - lt / 2, y + lt / 2, 0.34, 12); hub(T, hip, y - lt / 2 - 0.0, y + lt / 2, 0.20, 8)
    beam(T, hip + dv * 0.20, hip + dv * 0.58, [(0, 0.40, 0.50), (0.8, 0.40, 0.46), (1, 0.48, 0.44)], 0.2)          # solid upper thigh
    for sy in (-1, 1):                                                                            # below it a two-rail fork: the shin folds up INTO the slot (a 1 m step needs the knee shut to about 35 degrees)
        yr_ = y + sy * 0.195; beam(T, Y(hip + dv * 0.54, yr_), Y(K, yr_), [(0, 0.09, 0.44), (1, 0.09, 0.38)], 0.2); hub(T, K, yr_ - 0.045, yr_ + 0.045, 0.24, 10)
    hub(T, K, y - 0.27, y + 0.27, 0.08, 6)
    pn = -Vector((-dv[2], 0, dv[0])); beam(T, hip + dv * 0.30 + pn * 0.30, K - dv * 0.38 + pn * 0.26, [(0, 0.10, 0.10), (1, 0.10, 0.10)], 0.3)          # the ram on the back of the thigh
    beam(T, hip + dv * 0.30 + pn * 0.18, hip + dv * 0.44 + pn * 0.33, [(0, 0.16, 0.12), (1, 0.16, 0.12)], 0.2); beam(T, K - dv * 0.52 + pn * 0.16, K - dv * 0.38 + pn * 0.30, [(0, 0.16, 0.12), (1, 0.16, 0.12)], 0.2)
    dv2 = un(ank - K); hub(S_, K, y - 0.145, y + 0.145, 0.225, 10)
    beam(S_, K, ank - dv2 * 0.10, [(0, 0.26, 0.30), (0.30, 0.28, 0.34), (0.55, 0.28, 0.30), (1, 0.26, 0.24)], 0.22); hub(S_, ank, y - 0.15, y + 0.15, 0.12, 8)
    if nm == 'R':                                                                                 # an old repair: a splint bar clamped to the right shin
        m2 = Vector((-dv2[2], 0, dv2[0])); m2 = -m2 if m2.dot(hip - K) > 0 else m2                    # the face of the shin that looks away from the thigh: the splint must not block the fold
        beam(S_, K + dv2 * 0.30 + m2 * 0.215, ank - dv2 * 0.28 + m2 * 0.175, [(0, 0.13, 0.07), (1, 0.13, 0.07)], 0.2)
        for f_ in (0.36, 0.70): q = K + (ank - K) * f_ + m2 * 0.035; beam(S_, q - dv2 * 0.04, q + dv2 * 0.04, [(0, 0.29, 0.41), (1, 0.29, 0.41)], 0.2)
    fx = ank[0] + 0.05; b_ = 0.33
    hull(Fo, [(fx + a_, y + sb * (b_ - (0.05 if cz > 0 else 0.0)), cz) for a_, cz in ((0.06, 0.0), (0.80, 0.0), (0.97, 0.04), (0.93, 0.10), (0.06, 0.10)) for sb in (-1, 1)])                  # sole, from the ankle forward
    hull(Fo, [(fx + a_, y + sb * w_, cz) for a_, cz, w_ in ((0.40, 0.10, 0.30), (0.93, 0.10, 0.28), (0.90, 0.19, 0.22), (0.52, 0.25, 0.24)) for sb in (-1, 1)])                                   # toe cap
    for sb in (-1, 1):                                                                            # a forked heel: two prongs with a slot between, so the shin can lie flat (foot up on a high step)
        hull(Fo, [(fx + a_, y + sb * w_, cz) for a_, cz in ((-0.52, 0.0), (0.10, 0.0), (0.10, 0.10), (-0.48, 0.10)) for w_ in (0.175, b_ - (0.05 if cz > 0 else 0.0))])
        hull(Fo, [(fx + a_, y + sb * (0.25 + d_ * w_), cz) for a_, cz, w_ in ((-0.48, 0.0, 0.07), (-0.48, 0.10, 0.07), (-0.68, 0.0, 0.02), (-0.64, 0.05, 0.02)) for d_ in (-1, 1)])                 # heel spurs
    for sb in (-1, 1):
        yl = y + sb * 0.21; hull(Fo, [(ank[0] + a_, yl + d_, cz) for a_, cz in ((-0.20, 0.10), (0.20, 0.10), (0.12, 0.30), (-0.12, 0.30)) for d_ in (-0.045, 0.045)]); hub(Fo, ank, yl - 0.045, yl + 0.045, 0.13, 8)
    hub(Fo, ank, y - 0.27, y + 0.27, 0.045, 6)

# ================================================================== THE ARM, on its right: drum shoulder, fork elbow, rotary wrist
at = V['at']; S, E, H = X0['S'], X0['E'], X0['H']; S3, E3, H3 = Vector((S[0], ya, S[1])), Vector((E[0], ya, E[1])), Vector((H[0], ya, H[1]))
# ARM DRIVE: a cable drum and a toothed ring, inboard of the arm hub
mset('Module'); PIV['Module_ArmDrive'] = Vector((S[0], (-Wt / 2 + ya - at / 2 - 0.05) / 2, S[1]))
hub('Module_ArmDrive', S3, -0.62, -0.655, 0.50, 12); hub('Module_ArmDrive', S3, -0.655, -0.76, 0.36, 12); hub('Module_ArmDrive', S3, -0.76, -0.905, 0.55, 12)
for i in range(12):
    a_ = i * math.pi / 6; q = Vector((S[0] + 0.585 * math.cos(a_), -0.8325, S[1] + 0.585 * math.sin(a_))); cube('Module_ArmDrive', q, (0.13, 0.145, 0.12), Matrix.Rotation(-a_, 3, 'Y'))
mset('Steel')
for i in range(3): hub('Module_ArmDrive', S3, -0.665 - 0.03 * i, -0.685 - 0.03 * i, 0.385, 12)                    # the cable on the drum
mset('Glow'); yr = ya - at / 2 - 0.03
for i in range(12):
    a0, a1 = i * math.pi / 6, (i + 1) * math.pi / 6; bar('Module_ArmDrive', Vector((S[0] + 0.585 * math.cos(a0), yr, S[1] + 0.585 * math.sin(a0))), Vector((S[0] + 0.585 * math.cos(a1), yr, S[1] + 0.585 * math.sin(a1))), 0.05, 0.07)
# (the ring above)                       # hot ring under the rim of the shoulder guard
# 6 shoulder guard: a round boss, a buckler
mset('Plate'); PIV['Plate_6_ShoulderGuard'] = Vector((S[0], ya - at / 2 - 0.13, S[1])); yg = ya - at / 2
def ring6(r_, y): return [Vector((S[0] + r_ * math.cos(i * math.pi / 6), y, S[1] + r_ * math.sin(i * math.pi / 6))) for i in range(12)]
n0 = len(BM['Plate_6_ShoulderGuard'].faces); inn = ring6(0.675, yg - 0.065); hull('Plate_6_ShoulderGuard', inn + ring6(0.62, yg - 0.093) + ring6(0.38, yg - 0.103)); dark_edge('Plate_6_ShoulderGuard', n0, inn)
for i in range(6): bolt('Plate_6_ShoulderGuard', Vector((S[0] + 0.51 * math.cos(i * math.pi / 3), yg - 0.097, S[1] + 0.51 * math.sin(i * math.pi / 3))), 0.024)
PIV['Emit_ArmDrive'] = Vector((S[0] + 0.32, -0.83, S[1] - 0.54))
mset('Steel'); U, Fa = 'UpperArm', 'Forearm'
dv = un(E3 - S3); pn = Vector((-dv[2], 0, dv[0])); pn = pn if pn[2] > 0 else -pn
hub(U, S3, ya - at / 2, ya + at / 2, 0.40, 12); hub(U, S3, ya - at / 2 - 0.060, ya - at / 2, 0.16, 8)
beam(U, S3 + dv * 0.25, E3 - dv * 0.28, [(0, 0.32, 0.50), (0.35, 0.30, 0.38), (1, 0.32, 0.34)], 0.2); fork(U, E3, dv, 0.34, 0.24, ya)
cyl(U, S3 + dv * 0.1 + pn * 0.52, E3 - dv * 0.30 + pn * 0.30, 0.03, segs=4); beam(U, S3 + dv * 0.02 + pn * 0.30, S3 + dv * 0.12 + pn * 0.56, [(0, 0.12, 0.12), (1, 0.08, 0.08)], 0.2); beam(U, E3 - dv * 0.32 + pn * 0.12, E3 - dv * 0.30 + pn * 0.34, [(0, 0.10, 0.10), (1, 0.07, 0.07)], 0.2)
hub(U, E3, ya + 0.19, ya + at + 0.04, 0.04, 5)                                                                  # the pin the lamp hangs on
dv2 = un(H3 - E3); pn2 = Vector((-dv2[2], 0, dv2[0])); pn2 = pn2 if pn2[2] > 0 else -pn2
hub(Fa, E3, ya - 0.06, ya + 0.06, 0.225, 10); beam(Fa, E3, H3 - dv2 * 0.05, [(0, 0.11, 0.28), (0.16, 0.26, 0.32), (1, 0.22, 0.22)], 0.22)
hub(Fa, H3, ya - 0.14, ya + 0.14, 0.20, 10); hub(Fa, H3, ya - 0.14, ys + 0.18, 0.10, 8)                            # rotary wrist and its axle into the staff clamp
cyl(Fa, E3 + dv2 * 0.40 + pn2 * 0.26, H3 - dv2 * 0.25 + pn2 * 0.19, 0.03, segs=4); beam(Fa, E3 + dv2 * 0.38 + pn2 * 0.12, E3 + dv2 * 0.40 + pn2 * 0.30, [(0, 0.09, 0.09), (1, 0.06, 0.06)], 0.2); beam(Fa, H3 - dv2 * 0.27 + pn2 * 0.08, H3 - dv2 * 0.25 + pn2 * 0.23, [(0, 0.09, 0.09), (1, 0.06, 0.06)], 0.2)
# the lamp on its chain
cb = Vector((E[0], ya + at, E[1] - 1.5)); top = Vector((E[0], ya + at, E[1]))
for i in range(5): z0 = -0.02 - i * 0.265; bar('Censer', top + Vector((0, 0, z0)), top + Vector((0, 0, z0 - 0.23)), 0.05 if i % 2 else 0.018, 0.018 if i % 2 else 0.05)
hull('Censer', [cb + Vector(q) for q in ((-.17, -.17, 0), (.17, -.17, 0), (-.17, .17, 0), (.17, .17, 0), (-.06, -.06, 0.20), (.06, -.06, 0.20), (-.06, .06, 0.20), (.06, .06, 0.20))])
hull('Censer', [cb + Vector((a_, b_, -0.34)) for a_ in (-.15, .15) for b_ in (-.15, .15)] + [cb + Vector((0, 0, -0.55))] + [cb + Vector((a_, b_, -0.38)) for a_ in (-.15, .15) for b_ in (-.15, .15)])
for a_ in (-.14, .14):
    for b_ in (-.14, .14): cyl('Censer', cb + Vector((a_, b_, 0)), cb + Vector((a_, b_, -0.34)), 0.02, segs=4)
mset('Fire'); PIV['Censer_Fire'] = cb - Vector((0, 0, 0.16)); cube('Censer_Fire', cb - Vector((0, 0, 0.17)), (0.20, 0.20, 0.26))

# ================================================================== THE STAFF and its sliding weight
mset('Steel'); G = N0['Staff'][0]; d = X0['d']; nrm = Vector((-d[2], 0, d[0])); foot = X0['foot']; Ls = V['Ls']; Wp = N0['Weight'][0]
def along(a_): return foot + d * a_
cyl('Staff', along(0.62), foot, 0.17, segs=4, r2=0.0)                                                                        # a four-sided forged spike
# the DRAG SHOE: a wedge under the spike whose sole lies flat on the ground when the staff is dragged at 30 degrees; two runners, notched by wear
gd = Vector((1, 0, 0)); gn = Vector((0, 0, -1))                                               # the ground under the dragged staff, and down
def sole(s_, y, dn=0.0): return foot + gd * s_ + gn * dn + Vector((0, y, 0))
hull('Staff', [sole(0.02, sy * 0.05) for sy in (-1, 1)] + [sole(0.30, sy * 0.19) for sy in (-1, 1)] + [sole(0.86, sy * 0.21) for sy in (-1, 1)] + [sole(1.00, sy * 0.17) + Vector((0, 0, 0.10)) for sy in (-1, 1)]
     + [along(0.30) + Vector((0, sy * 0.10, 0)) for sy in (-1, 1)] + [along(0.95) + Vector((0, sy * 0.20, 0)) for sy in (-1, 1)])
for sy in (-1, 1):
    for s0, s1 in ((0.10, 0.36), (0.40, 0.58), (0.63, 0.88)): beam('Staff', sole(s0, sy * 0.13, 0.015), sole(s1, sy * 0.13, 0.015), [(0, 0.07, 0.05), (1, 0.07, 0.05)], 0.2)      # the runners, worn through in two places
    for a_ in (0.42, 0.74): q = along(a_) + Vector((0, sy * (0.12 + 0.10 * a_), -0.10 - 0.16 * a_)); hull('Staff', [q + Vector(v_) * 0.04 for v_ in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))])
beam('Staff', along(0.55), along(0.85), [(0, 0.30, 0.30), (0.3, 0.36, 0.36), (1, 0.34, 0.34)], 0.29)
beam('Staff', along(0.85), along(1.25), [(0, 0.50, 0.50), (0.18, 0.64, 0.64), (0.82, 0.64, 0.64), (1, 0.56, 0.56)], 0.29)      # the anvil the weight lands on
beam('Staff', along(1.25), along(Ls - 0.10), [(0, 0.26, 0.26), (1, 0.26, 0.26)], 0.29)                                        # the shaft
for a_ in (2.55, 3.55, 4.55): beam('Staff', along(a_), along(a_ + 0.09), [(0, 0.32, 0.32), (1, 0.32, 0.32)], 0.29)
gl = p0['gl']; beam('Staff', along(gl - 0.28), along(gl + 0.28), [(0, 0.30, 0.38), (0.18, 0.36, 0.46), (0.82, 0.36, 0.46), (1, 0.30, 0.38)], 0.25)      # the clamp the wrist holds
beam('Staff', along(Ls - 0.10), along(Ls), [(0, 0.34, 0.34), (1, 0.30, 0.30)], 0.29)
cbp = along(Ls - 0.12); beam('Staff', cbp - nrm * 0.85, cbp + nrm * 0.85, [(0, 0.16, 0.16), (0.08, 0.22, 0.22), (0.92, 0.22, 0.22), (1, 0.16, 0.16)], 0.25)      # the crossbar: the cross
for s in (-1, 1):
    tp = cbp + nrm * 0.74 * s; cyl('Staff', tp, tp - d * 0.62, 0.022, segs=4); cube('Staff', tp - d * 0.68, (0.10, 0.10, 0.12))
beam('Weight', Wp - d * 0.45, Wp + d * 0.45, [(0, 0.28, 0.54), (0.10, 0.30, 0.66), (0.90, 0.30, 0.66), (1, 0.28, 0.54)], 0.2)          # slim across, deep in its plane: it passes the shoulder guard with air
for a_ in (-0.27, 0.27): beam('Weight', Wp + d * (a_ - 0.045), Wp + d * (a_ + 0.045), [(0, 0.32, 0.70), (1, 0.32, 0.70)], 0.2)

# ------------------------------------------------------------------ objects, materials, UVs at 64 px a metre
TEXDIR = os.path.join(FBXDIR, 'textures')
def mat(name, tex=None, col=(0.1, 0.1, 0.1), emit=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; s = nt.nodes['Principled BSDF']; s.inputs['Base Color'].default_value = (*col, 1); s.inputs['Roughness'].default_value = 0.78; s.inputs['Metallic'].default_value = 0.0
    if tex:
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(os.path.join(TEXDIR, tex + '.png')); t.interpolation = 'Linear'; nt.links.new(t.outputs['Color'], s.inputs['Base Color'])
    if emit: s.inputs['Emission Color'].default_value = (*col, 1); s.inputs['Emission Strength'].default_value = emit
    m.diffuse_color = (*col, 1); return m
MATS = dict(Steel=mat('M_Crane_Frame', 'T_Crane_Steel'), Plate=mat('M_Crane_Plate', 'T_Crane_Plate'), Module=mat('M_Crane_Module', 'T_Crane_Module'), Frost=mat('M_Crane_Frost', 'T_Crane_Frost'),
            Core=mat('M_Crane_Core', col=(1.0, 0.13, 0.02), emit=1.7), Glow=mat('M_Crane_Glow', col=(1.0, 0.22, 0.03), emit=1.25), Fire=mat('M_Crane_Fire', col=(1.0, 0.55, 0.16), emit=1.6))
IM = {v: k for k, v in MI.items()}
WARM = ('Cage', 'Core', 'Stack_WalkDrive', 'HipShaft')          # warm from the works: no frost lies here
ALLP = dict(PARENT); ALLP.update(STATIC)
OBJ = {}; TRIS = {}
for n in ALLP:
    if n in BM:
        bm_ = BM[n]; bmesh.ops.recalc_face_normals(bm_, faces=bm_.faces); bmesh.ops.triangulate(bm_, faces=bm_.faces); uv = bm_.loops.layers.uv.new('UVMap')
        for fc in bm_.faces:
            nz = fc.normal
            if IM[fc.material_index] in ('Steel', 'Plate') and nz[2] > 0.55 and n not in WARM: fc.material_index = MI['Frost']          # snow and frost lie on what faces up
            ax = max(range(3), key=lambda i: abs(nz[i])); i0, i1 = [i for i in range(3) if i != ax]
            for lp in fc.loops: lp[uv].uv = (lp.vert.co[i0] / 2.0, lp.vert.co[i1] / 2.0)                                        # a 128 px tile every 2 m
            fc.smooth = True
        used = sorted({fc.material_index for fc in bm_.faces})
        for fc in bm_.faces: fc.material_index = used.index(fc.material_index)
        bmesh.ops.transform(bm_, matrix=Matrix.Translation(-cv(PIV[n])) @ C.to_4x4(), verts=bm_.verts)
        me = bpy.data.meshes.new(n); bm_.to_mesh(me); TRIS[n] = len(bm_.faces); bm_.free()
        for i in used: me.materials.append(MATS[IM[i]])
        try: me.set_sharp_from_angle(angle=R(38))
        except Exception as e: print('sharp', e)
        o = bpy.data.objects.new(n, me)
    else: o = bpy.data.objects.new(n, None); o.empty_display_size = 0.3
    coll.objects.link(o); OBJ[n] = o
for n, par in ALLP.items():
    o = OBJ[n]; o.rotation_mode = 'XYZ'
    if par: o.parent = OBJ[par]; o.location = cv(PIV[n]) - cv(PIV[par])
A0 = {k: v[1] for k, v in N0.items()}

# ------------------------------------------------------------------ WalkHeavy: the director's heavier walk. A NEW clip after frame 229, so frames 0 to 229 stay exactly v01's
HT, HL, HD, HN = 3.5, 1.8, 0.64, 84                 # one cycle: seconds, metres, share of it a foot stands, frames
HFALL = (0.5, 2.25)                                # footfalls in the cycle: left, right (frames 12 and 54 of the clip)
PB = pose(V, 0.0); HA = HD * HL / 2; JW = (0.28, 0.62); JA = 0.45; HOFF = (p0['H'][0] - p0['S'][0], p0['H'][1] - p0['S'][1]); _k = max(1.0, 0.92 / math.hypot(*HOFF)); HOFF = (HOFF[0] * _k, HOFF[1] * _k)          # hand from shoulder: as in the rest pose, but never under 0.92 m (the wrist axle must clear the shoulder guard)
def _per(fn, q, n=4): return sum(fn(q + i * HT / 2) for i in range(n))
def p_heavy(tau):
    feet = {}
    for s_, tf in ((1, HFALL[0]), (-1, HFALL[1])):
        u = ((tau - tf) / HT) % 1.0
        if u < HD: rel, lift = HA - HL * u, 0.0                                            # standing: the ground carries it back
        else:
            v = (u - HD) / (1 - HD); rel = -HA + 2 * HA * sm(seg(v, 0.14, 0.93))               # peeled up first, then carried forward
            lift = 0.50 * (sm(v / 0.56) if v < 0.72 else 1 - ((v - 0.72) / 0.28) ** 2.4)       # hauled up with effort, held, dropped with weight
        feet[s_] = (rel, lift)
    q = (tau - HFALL[0]) % (HT / 2)                                                         # seconds since the last footfall
    env = lambda x: sm(x / 0.11) * math.exp(-2.2 * max(0.0, x - 0.11))                       # sink in three frames, settle slowly
    shud = lambda x: math.exp(-4.5 * x) * math.sin(2 * math.pi * 4.6 * x) if x > 0.08 else 0.0
    hz_ = V['hz'] - _per(lambda x: 0.25 * env(x) + 0.035 * shud(x), q); sp_ = V['sp'] - 7.0 - _per(lambda x: 6.5 * env(x) + 0.8 * shud(x), q)
    X_ = -0.15 * math.sin(2 * math.pi * q / (HT / 2))                                       # the body stalls on the footfall, then heaves on
    S_ = (X_ + Lt * 0.9 * math.cos(R(sp_)), hz_ + Lt * 0.9 * math.sin(R(sp_)))
    # the staff: its shoe sticks in the snow while the body walks on, then the arm jerks it forward after each footfall. The hand never comes nearer the shoulder than in the rest pose.
    if JW[0] <= q < JW[1]: j = JA * sm((q - JW[0]) / (JW[1] - JW[0]))
    else: j = JA * (1 - ((q - JW[1]) % (HT / 2)) / (HT / 2 - (JW[1] - JW[0])))
    gl_ = PB['gl']; H_ = (S_[0] + HOFF[0] + j, S_[1] + HOFF[1]); ph_ = math.degrees(math.asin(H_[1] / gl_))
    assert 0.85 < math.hypot(H_[0] - S_[0], H_[1] - S_[1]) < V['L1'] + V['L2'] - 0.05, 'arm out of reach in WalkHeavy'
    return dict(X=X_, Xf=0.0, hz=hz_, sp=sp_, feet=feet, S=S_, H=H_, ph=ph_, gl=gl_, wf=gl_ - 0.80, swing=_per(lambda x: kick(x, 0.16, 0.34, 1.3, 4.6), q))
_clips = part('# ------------------------------------------------------------------ clips, all on one timeline', '# ------------------------------------------------------------------ export')
_a = "('Crippled', [0.0, 0.0], p_crippled)]"; _b = "if cname == 'Walk' else 0.0"; assert _clips.count(_a) == 1 and _clips.count(_b) == 1
_clips = _clips.replace(_a, _a + " + [('WalkHeavy', [HT * i / HN for i in range(HN + 1)], p_heavy)]").replace(_b, "if cname == 'Walk' else -2 * math.pi * t / HT if cname == 'WalkHeavy' else 0.0")
# ------------------------------------------------------------------ clips and sizes: v01's code, plus the one new clip
exec(_clips.replace("'crane_rig.json'", "'crane_rig2.json'" if not EIGHT else "'crane_rig2_8.json'"))
json.dump({n: [round(x, 4) for x in (cv(PIV[n]))] for n in ALLP}, open(os.path.join(PICDIR, 'crane_piv2.json'), 'w'))

# ------------------------------------------------------------------ export
for o in bpy.data.objects: o.select_set(o.name in OBJ)
bpy.context.view_layer.objects.active = OBJ['Crane']
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='OFF', path_mode='COPY', embed_textures=True,
                         bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
print('EXPORTED', NAME, 'tris', sum(TRIS.values()), 'frames', frame, RANGES)
print('TRIS', json.dumps(TRIS))
