"""SHEPHERD-10 item 1: the block CRANE as a game model for the fight room.
Every plate, module and the core is its OWN named object; legs, arm, staff and weight hang on named pivots;
rough clips are baked on one timeline. Poses come from cc7.py (variant B), so the motion is the approved clip.
Run headless:  blender -b -P crane_rig.py -- <fbx_out_dir> <picture_out_dir>
Machine faces -Y in Blender (= +Z forward in Unity), its left is +X, metres, feet on z = 0."""
import bpy, bmesh, sys, os, math, json, re
from collections import defaultdict
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view
argv = sys.argv[sys.argv.index('--') + 1:]
FBXDIR, PICDIR = argv[0], argv[1]
os.makedirs(FBXDIR, exist_ok=True); os.makedirs(PICDIR, exist_ok=True)
NAME = 'PH_ShepherdCrane_s0_v01'
R = math.radians; FPS = 24; TI = 4.72
TBS = dict(plant=[5.8, 7.8, 9.8], pound=[6.72, 8.72, 10.72])
V = dict(mo='plant', name='B CRANE', hz=2.00, th=1.20, sh=1.15, lt=0.42, sw=0.65, Lt=1.9, sp=58, Wt=0.9, Dt=0.8, shr=0.50, L1=2.3, L2=2.0, at=0.34, Ls=6.5, head=0.60, cw=False)

# the primitives, the helpers and pose() are taken from cc7.py as they are, so this body moves exactly like the clip
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'cc7.py'), encoding='utf-8').read()
a = src.index('BM = {}'); b = src.index('# ------------------------------------------------------------------ the machine')
exec(src[a:b])
BM = defaultdict(bmesh.new)

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene; scene.render.fps = FPS; coll = scene.collection
C = Matrix.Rotation(-math.pi / 2, 3, 'Z')            # cc7 space (+x forward, +y left) -> Blender (-Y forward, +X left)
def cv(p): return C @ Vector(p)
def P3(xz, y=0.0): return Vector((xz[0], y, xz[1]))

Lt, Wt, Dt, lt, sw, at, shr = V['Lt'], V['Wt'], V['Dt'], V['lt'], V['sw'], V['at'], V['shr']
yo = sw + lt / 2; ya = -(max(Wt / 2, yo) + at / 2 + 0.06); ys = ya - at / 2 - 0.30
SIDES = ((1, 'L'), (-1, 'R'))
PARENT = dict(Crane=None, Hips='Crane', Body='Hips', Module_WalkDrive='Hips', Thigh_L='Hips', Thigh_R='Hips', Shin_L='Thigh_L', Shin_R='Thigh_R', Foot_L='Shin_L', Foot_R='Shin_R',
              UpperArm='Body', Forearm='UpperArm', Staff='Forearm', Weight='Staff', Censer='UpperArm')
STATIC = dict(Cage='Body', Core='Body', Rags='Body', Plate_1_Hood='Body', Plate_2_BodyFront='Body', Plate_3_BodyBack='Body', Plate_4_FlankRight='Body', Plate_5_FlankLeft='Body',
              Module_ArmDrive='Body', Plate_6_ShoulderGuard='Body', HipShaft='Hips', Plate_7_HipGuardLeft='Hips', Censer_Fire='Censer')

def nodes(p, spin=0.0):
    """pivot position (cc7 space, walk taken out so the model stays over its root) and plane angle of every moving part"""
    xf = p['Xf']; X = p['X'] - xf; hz = p['hz']; hip = (X, hz); n = {}
    n['Crane'] = (Vector((0, 0, 0)), 0.0); n['Hips'] = (P3(hip), 0.0); n['Body'] = (P3(hip), R(p['sp']))
    n['Module_WalkDrive'] = (P3(hip, yo + 0.06), spin)
    for s, nm in SIDES:
        fx, lift = p['feet'][s]; fx -= xf; ank = (fx - 0.05, 0.22 + lift); K, _ = ik2(hip, ank, V['th'], V['sh'], -1); y = s * sw
        n['Thigh_' + nm] = (P3(hip, y), math.atan2(K[1] - hz, K[0] - X)); n['Shin_' + nm] = (P3(K, y), math.atan2(ank[1] - K[1], ank[0] - K[0])); n['Foot_' + nm] = (P3(ank, y), 0.0)
    S = (p['S'][0] - xf, p['S'][1]); Ht = (p['H'][0] - xf, p['H'][1]); E, H = ik2(S, Ht, V['L1'], V['L2'], 1)
    ph = R(p['ph']); d = Vector((math.cos(ph), 0, math.sin(ph))); G = P3(H, ys); foot = G - d * p['gl']
    n['UpperArm'] = (P3(S, ya), math.atan2(E[1] - S[1], E[0] - S[0])); n['Forearm'] = (P3(E, ya), math.atan2(H[1] - E[1], H[0] - E[0]))
    n['Staff'] = (G, ph); n['Weight'] = (foot + d * p['wf'], ph); n['Censer'] = (P3(E, ya + at), -math.pi / 2 - p['swing'])
    return n, dict(S=S, E=E, H=H, foot=foot, d=d, K={nm: n['Shin_' + nm][0] for _, nm in SIDES})

# ------------------------------------------------------------------ rest pose: standing, staff carried
p0 = pose(V, 2.45); p0['swing'] = 0.0
N0, X0 = nodes(p0)
sd = (math.cos(R(p0['sp'])), math.sin(R(p0['sp']))); nd = (-sd[1], sd[0]); hz = p0['hz']; Xb = p0['X'] - p0['Xf']
def B(u, n, y=0.0): return Vector((Xb + u * sd[0] + n * nd[0], y, hz + u * sd[1] + n * nd[1]))
def box(k, u0, u1, n0, n1, y0, y1): hull(k, [B(u, n, y) for u in (u0, u1) for n in (n0, n1) for y in (y0, y1)])
PIV = {k: v[0].copy() for k, v in N0.items()}          # rest pivot of every object, cc7 space

# torso cage and what hangs in it
box('Cage', -0.25, 0.17 * Lt, -Dt * 0.34, Dt * 0.40, -Wt * 0.40, Wt * 0.40); box('Cage', 0.74 * Lt, Lt + 0.25, -Dt * 0.42, Dt * 0.55, -Wt * 0.47, Wt * 0.47)
cyl('Cage', B(0.0, Dt * 0.30), B(Lt, Dt * 0.30), 0.15, segs=8)
for n_ in (-Dt * 0.40, Dt * 0.52):
    for y in (-Wt * 0.44, Wt * 0.44): cyl('Cage', B(0.1 * Lt, n_, y), B(0.8 * Lt, n_, y), 0.055, segs=6)
for u in (0.31 * Lt, 0.60 * Lt):
    q = [B(u, -Dt * 0.40, -Wt * 0.44), B(u, -Dt * 0.40, Wt * 0.44), B(u, Dt * 0.52, Wt * 0.44), B(u, Dt * 0.52, -Wt * 0.44)]
    for i in range(4): cyl('Cage', q[i], q[(i + 1) % 4], 0.045, segs=6)
c = B(Lt * 0.455, Dt * 0.04); PIV['Core'] = c.copy(); ball('Core', c, 0.27)
cyl('Cage', c + Vector((0, -Wt * 0.44, 0)), c + Vector((0, Wt * 0.44, 0)), 0.05, segs=6); cyl('Cage', B(Lt * 0.455, Dt * 0.30), c, 0.06, segs=6)
PIV['Cage'] = PIV['Body'].copy()
def plate(nm, u0, u1, n0, n1, y0, y1): PIV[nm] = B((u0 + u1) / 2, (n0 + n1) / 2, (y0 + y1) / 2); box(nm, u0, u1, n0, n1, y0, y1)
plate('Plate_2_BodyFront', 0.10 * Lt, 0.80 * Lt, -Dt * 0.60, -Dt * 0.48, -Wt * 0.50, Wt * 0.50)
plate('Plate_3_BodyBack', 0.06 * Lt, 0.84 * Lt, Dt * 0.58, Dt * 0.70, -Wt * 0.52, Wt * 0.52)
plate('Plate_4_FlankRight', 0.12 * Lt, 0.78 * Lt, -Dt * 0.46, Dt * 0.56, -Wt * 0.50 - 0.12, -Wt * 0.50)
plate('Plate_5_FlankLeft', 0.12 * Lt, 0.78 * Lt, -Dt * 0.46, Dt * 0.56, Wt * 0.50, Wt * 0.50 + 0.12)
PIV['Plate_1_Hood'] = B(Lt + 0.40, -Dt * 0.4)
hull('Plate_1_Hood', [B(u, n_, y) for u, n_, wd in ((Lt * 0.82, -Dt * 0.50, Wt * 0.8), (Lt + 0.55, -Dt * 0.62, Wt * 0.45), (Lt + 0.75, -Dt * 0.1, Wt * 0.4), (Lt + 0.3, Dt * 0.2, Wt * 0.8), (Lt + 0.25, -Dt * 0.95, Wt * 0.3)) for y in (-wd / 2, wd / 2)])
PIV['Rags'] = B(Lt * 0.5, -Dt * 0.62)
for i in range(5):
    u = Lt * (0.15 + 0.2 * i); top = B(u, -Dt * 0.62, (i % 3 - 1) * Wt * 0.3); ln = 0.5 + 0.22 * ((i * 7) % 4); bar('Rags', top, top + Vector((0, 0, -ln)), 0.16, 0.03)
# hips: one shaft; the WALK DRIVE flywheel on the LEFT hip only, behind a round guard. The right hip has a bare bearing cap, no guard.
PIV['HipShaft'] = PIV['Hips'].copy()
cyl('HipShaft', (Xb, -yo, hz), (Xb, yo, hz), 0.16); cyl('HipShaft', (Xb, -yo, hz), (Xb, -(yo + 0.10), hz), 0.30, segs=10)
cyl('Module_WalkDrive', (Xb, yo, hz), (Xb, yo + 0.12, hz), 0.46 + lt * 0.2, segs=12)
for i in range(4): a_ = i * math.pi / 2; cyl('Module_WalkDrive', (Xb + 0.3 * math.cos(a_), yo + 0.12, hz + 0.3 * math.sin(a_)), (Xb + 0.3 * math.cos(a_), yo + 0.16, hz + 0.3 * math.sin(a_)), 0.08, segs=6)
PIV['Plate_7_HipGuardLeft'] = Vector((Xb, yo + 0.25, hz)); cyl('Plate_7_HipGuardLeft', (Xb, yo + 0.20, hz), (Xb, yo + 0.30, hz), 0.58 + lt * 0.3, segs=8)
# legs
for s, nm in SIDES:
    y = s * sw; K = X0['K'][nm]; ank = N0['Foot_' + nm][0]; fx = ank[0] + 0.05; lift = ank[2] - 0.22
    bar('Thigh_' + nm, (Xb, y, hz), K, lt, lt * 1.15); cyl('Thigh_' + nm, (K[0], y - lt * 0.55, K[2]), (K[0], y + lt * 0.55, K[2]), lt * 0.62, segs=8)
    bar('Shin_' + nm, K, ank, lt * 0.8, lt * 0.85)
    hull('Foot_' + nm, [(fx + a_, y + b_, lift + cz) for a_, cz in ((-0.55, 0.0), (0.75, 0.0), (0.95, 0.16), (-0.45, 0.24), (0.35, 0.30)) for b_ in (-lt * 0.75, lt * 0.75)])
# the one arm, on its RIGHT: drum shoulder = the ARM DRIVE behind the shoulder guard
S, E, H = X0['S'], X0['E'], X0['H']
PIV['Module_ArmDrive'] = Vector((S[0], (-Wt / 2 + ya - at / 2 - 0.05) / 2, S[1])); cyl('Module_ArmDrive', (S[0], -Wt / 2, S[1]), (S[0], ya - at / 2 - 0.05, S[1]), shr, segs=12)
PIV['Plate_6_ShoulderGuard'] = Vector((S[0], ya - at / 2 - 0.13, S[1])); cyl('Plate_6_ShoulderGuard', (S[0], ya - at / 2 - 0.06, S[1]), (S[0], ya - at / 2 - 0.20, S[1]), shr * 1.35, segs=8)
bar('UpperArm', (S[0], ya, S[1]), (E[0], ya, E[1]), at, at * 1.5); cyl('UpperArm', (E[0], ya - at * 0.6, E[1]), (E[0], ya + at * 0.6, E[1]), at * 0.85, segs=10)
cyl('UpperArm', (S[0], ya - at * 0.45, S[1] + shr * 0.8), (E[0], ya - at * 0.45, E[1] + at * 0.9), 0.035, segs=5)
bar('Forearm', (E[0], ya, E[1]), (H[0], ya, H[1]), at * 0.8, at * 1.1); cyl('Forearm', (E[0], ya - at * 0.45, E[1] + at * 0.9), (H[0], ya - at * 0.45, H[1] + 0.3), 0.035, segs=5)
cyl('Forearm', (H[0], ya + at * 0.4, H[1]), (H[0], ys - 0.25, H[1]), 0.30, segs=10)
cb = Vector((E[0], ya + at, E[1] - 1.5))
cyl('Censer', (E[0], ya + at, E[1]), cb, 0.03, segs=5); hull('Censer', [cb + Vector(q) for q in ((-.16, -.16, 0), (.16, -.16, 0), (-.16, .16, 0), (.16, .16, 0), (0, 0, 0.18))])
hull('Censer', [cb + Vector((a_, b_, -0.34)) for a_ in (-.14, .14) for b_ in (-.14, .14)] + [cb + Vector((0, 0, -0.5))])
PIV['Censer_Fire'] = cb - Vector((0, 0, 0.16)); cube('Censer_Fire', cb - Vector((0, 0, 0.16)), (0.22, 0.22, 0.26))
# the staff and its sliding weight
G = N0['Staff'][0]; d = X0['d']; nrm = Vector((-d[2], 0, d[0])); foot = X0['foot']; headend = foot + d * V['Ls']; hd = V['head']; Wp = N0['Weight'][0]
bar('Staff', foot + d * 0.5, headend, 0.30, 0.30); cyl('Staff', foot + d * 0.55, foot, 0.24, segs=8, r2=0.02); bar('Staff', G - d * 0.28, G + d * 0.28, 0.55, 0.55)
bar('Staff', foot + d * 1.05, foot + d * 1.55, hd * 0.95, hd * 0.95); cb_ = headend - d * 0.18; bar('Staff', headend - d * 0.2, headend + d * 0.12, 0.5, 0.5); bar('Staff', cb_ - nrm * 0.85, cb_ + nrm * 0.85, 0.26, 0.24)
for s in (-1, 1): tp = cb_ + nrm * 0.8 * s; bar('Staff', tp, tp - d * 0.7, 0.05, 0.05)
bar('Weight', Wp - d * 0.45, Wp + d * 0.45, hd, hd)

# ------------------------------------------------------------------ objects
def mat(name, col, emit=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; s = m.node_tree.nodes['Principled BSDF']; s.inputs['Base Color'].default_value = (*col, 1); s.inputs['Roughness'].default_value = 0.8
    if emit: s.inputs['Emission Color'].default_value = (*col, 1); s.inputs['Emission Strength'].default_value = emit
    m.diffuse_color = (*col, 1); return m
MATS = dict(Frame=mat('M_Crane_Frame', (0.07, 0.07, 0.075)), Plate=mat('M_Crane_Plate', (0.30, 0.47, 0.75)), Module=mat('M_Crane_Module', (0.02, 0.55, 0.42)), Core=mat('M_Crane_Core', (1.0, 0.06, 0.03), 4.0), Fire=mat('M_Crane_Fire', (1.0, 0.75, 0.2), 3.0))
def mkey(n): return 'Plate' if n.startswith('Plate_') else 'Module' if n.startswith('Module_') else 'Core' if n == 'Core' else 'Fire' if n == 'Censer_Fire' else 'Frame'
ALLP = dict(PARENT); ALLP.update(STATIC)
OBJ = {}; TRIS = {}
for n in ALLP:
    if n in BM:
        bm_ = BM[n]; bmesh.ops.transform(bm_, matrix=Matrix.Translation(-cv(PIV[n])) @ C.to_4x4(), verts=bm_.verts); bmesh.ops.recalc_face_normals(bm_, faces=bm_.faces); bmesh.ops.triangulate(bm_, faces=bm_.faces)
        me = bpy.data.meshes.new(n); bm_.to_mesh(me); TRIS[n] = len(bm_.faces); bm_.free(); me.materials.append(MATS[mkey(n)]); o = bpy.data.objects.new(n, me)
    else: o = bpy.data.objects.new(n, None); o.empty_display_size = 0.3
    coll.objects.link(o); OBJ[n] = o
for n, par in ALLP.items():
    o = OBJ[n]; o.rotation_mode = 'XYZ'
    if par: o.parent = OBJ[par]; o.location = cv(PIV[n]) - cv(PIV[par])
A0 = {k: v[1] for k, v in N0.items()}

# ------------------------------------------------------------------ clips, all on one timeline
def p_at(t): return pose(V, t)
def p_loop(t):                                   # the hammer loop: the staff is hauled back up 0.16 m as the weight rises, so the loop closes
    p = pose(V, t); dz = 0.16 * sm(seg(t, 6.1, 7.3)); p['F'] = (p['F'][0], p['F'][1] + dz); p['H'] = (p['H'][0], p['H'][1] + dz); return p
def p_armdead(t):                                # arm drive broken: the arm hangs, the staff lies in the snow beside it
    p = pose(V, 2.45); S_ = p['S']; Hh = (S_[0] + 0.7, 0.50); ph = math.degrees(math.asin((0.50 - 0.16) / p['gl'])); p.update(H=Hh, ph=ph, swing=0.25 * math.sin(2 * math.pi * t)); return p
def p_crippled(t):                               # walk drive broken: sunk on its legs, leaning on the planted staff. It can still hammer.
    return pose(dict(V, hz=1.50, sp=46), 6.6)
WALK_N = 58
CLIPS = [('Stand', [2.45, 2.45], p_at),
         ('Walk', [-0.4 + 2.4 * i / WALK_N for i in range(WALK_N + 1)], p_at),
         ('WindUp', [2.0 + i / FPS for i in range(37)], p_at),
         ('SwingPlant', [3.5 + i / FPS for i in range(56)], p_at),
         ('HammerLoop', [5.8 + i / FPS for i in range(49)], p_loop),
         ('ArmDead', [i / FPS for i in range(25)], p_armdead),
         ('Crippled', [0.0, 0.0], p_crippled)]
prev = dict(A0); frame = 0; RANGES = []; CHECK = []; KEYF = {}
for cname, times, fn in CLIPS:
    f0 = frame
    for i, t in enumerate(times):
        p = fn(t); spin = -2 * math.pi * ((t + 0.4) / 2.4) if cname == 'Walk' else 0.0
        if cname == 'Stand': p['swing'] = 0.0
        n, ex = nodes(p, spin); ang = {}
        for k, (P, a_) in n.items():
            a_ = prev[k] + ((a_ - prev[k] + math.pi) % (2 * math.pi) - math.pi) if k != 'Module_WalkDrive' else a_
            ang[k] = a_; prev[k] = a_
        for k, par in PARENT.items():
            o = OBJ[k]; th = -(ang[k] - A0[k])
            if par:
                thp = -(ang[par] - A0[par]); o.location = Matrix.Rotation(-thp, 3, 'X') @ (cv(n[k][0]) - cv(n[par][0])); o.rotation_euler = (th - thp, 0, 0)
            else: o.location = (0, 0, 0); o.rotation_euler = (0, 0, 0)
            o.keyframe_insert('location', frame=frame); o.keyframe_insert('rotation_euler', frame=frame)
        CHECK.append((frame, cv(n['Staff'][0]), cv(ex['foot']), cv(n['Shin_L'][0]), cv(n['Weight'][0]), cv(n['Foot_R'][0])))
        KEYF[(cname, i)] = frame; frame += 1
    RANGES.append((cname, f0, frame - 1, (frame - f0) / FPS))
scene.frame_start = 0; scene.frame_end = frame - 1
# check: the rig lands where the pose says
err = 0.0; foot_local = cv(X0['foot']) - cv(PIV['Staff'])
for f, g, ft, k, w, fr in CHECK[::7]:
    scene.frame_set(f); bpy.context.view_layer.update()
    err = max(err, (OBJ['Staff'].matrix_world.translation - g).length, (OBJ['Staff'].matrix_world @ foot_local - ft).length, (OBJ['Shin_L'].matrix_world.translation - k).length, (OBJ['Weight'].matrix_world.translation - w).length, (OBJ['Foot_R'].matrix_world.translation - fr).length)
print('RIG CHECK max error m: %.5f' % err)

# ------------------------------------------------------------------ sizes for the note and the hit shapes
def extents(n, frame_angle):
    o = OBJ[n]; Rm = Matrix.Rotation(frame_angle, 3, 'X'); pts = [Rm @ (o.matrix_world @ v.co) for v in o.data.vertices]
    return [max(q[i] for q in pts) - min(q[i] for q in pts) for i in range(3)]
def world_c(n):
    o = OBJ[n]; pts = [o.matrix_world @ v.co for v in o.data.vertices]; return [(max(q[i] for q in pts) + min(q[i] for q in pts)) / 2 for i in range(3)], [max(q[i] for q in pts) - min(q[i] for q in pts) for i in range(3)]
def whole():
    pts = [o.matrix_world @ v.co for o in OBJ.values() if o.type == 'MESH' for v in o.data.vertices]; return [min(q[i] for q in pts) for i in range(3)], [max(q[i] for q in pts) for i in range(3)]
INFO = dict(name=NAME, fps=FPS, clips=[dict(name=c, first=a_, last=b_, seconds=round(s, 2)) for c, a_, b_, s in RANGES], objects={}, poses={}, tris=sum(TRIS.values()), check_error_m=round(err, 5))
scene.frame_set(0); bpy.context.view_layer.update()
for n, par in ALLP.items():
    o = OBJ[n]; e = dict(parent=par, pivot=[round(x, 3) for x in o.matrix_world.translation], tris=TRIS.get(n, 0))
    if o.type == 'MESH': e['size_along_body' if par == 'Body' else 'size'] = [round(x, 3) for x in extents(n, R(p0['sp']) - math.pi / 2 if par == 'Body' else 0.0)]
    INFO['objects'][n] = e
HITS = ['Core', 'Module_ArmDrive', 'Module_WalkDrive', 'Plate_1_Hood', 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft', 'Plate_6_ShoulderGuard', 'Plate_7_HipGuardLeft']
BLOCK = ['Thigh_L', 'Shin_L', 'Foot_L', 'Thigh_R', 'Shin_R', 'Foot_R', 'UpperArm', 'Forearm', 'Staff', 'Weight', 'Cage']
for pname, key in (('Stand', ('Stand', 0)), ('Walk mid-step', ('Walk', 44)), ('Planted, weight up', ('HammerLoop', 30)), ('Crippled', ('Crippled', 0))):
    scene.frame_set(KEYF[key]); bpy.context.view_layer.update(); lo, hi = whole()
    INFO['poses'][pname] = dict(frame=KEYF[key], whole=dict(lo=[round(x, 2) for x in lo], hi=[round(x, 2) for x in hi]), boxes={n: dict(zip(('centre', 'size'), [[round(x, 2) for x in q] for q in world_c(n)])) for n in HITS + BLOCK})
json.dump(INFO, open(os.path.join(PICDIR, 'crane_rig.json'), 'w'), indent=1)

# ------------------------------------------------------------------ export
for o in bpy.data.objects: o.select_set(o.name in OBJ)
bpy.context.view_layer.objects.active = OBJ['Crane']
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='FACE',
                         bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
print('EXPORTED', NAME, 'tris', sum(TRIS.values()), 'frames', frame, RANGES)

# ------------------------------------------------------------------ pictures of the rig itself (what the Coder gets)
try: scene.render.engine = 'BLENDER_EEVEE'
except Exception: scene.render.engine = 'BLENDER_EEVEE_NEXT'
scene.view_settings.view_transform = 'Standard'; scene.render.image_settings.file_format = 'PNG'
world = bpy.data.worlds.new('w'); scene.world = world; world.use_nodes = True; bg = world.node_tree.nodes['Background']; bg.inputs[0].default_value = (0.62, 0.64, 0.68, 1); bg.inputs[1].default_value = 1.0
bm_ = bmesh.new(); bmesh.ops.create_grid(bm_, x_segments=1, y_segments=1, size=200); me = bpy.data.meshes.new('ground'); bm_.to_mesh(me); bm_.free(); gnd = bpy.data.objects.new('ground', me); me.materials.append(mat('snow', (0.80, 0.82, 0.86))); coll.objects.link(gnd)
bm_ = bmesh.new()
for c_, s_ in (((0, 0, 0.45), (0.40, 0.28, 0.9)), ((0, 0, 1.20), (0.52, 0.32, 0.62)), ((0, 0, 1.66), (0.22, 0.22, 0.26))): bmesh.ops.create_cube(bm_, size=1.0, matrix=Matrix.Translation(c_) @ Matrix.Diagonal((*s_, 1)))
me = bpy.data.meshes.new('man'); bm_.to_mesh(me); bm_.free(); man = bpy.data.objects.new('man', me); me.materials.append(mat('man', (0.05, 0.045, 0.04))); coll.objects.link(man); man.location = (2.6, -3.2, 0)
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sun.data.energy = 3.0; sun.data.angle = R(25); sun.rotation_euler = (R(50), 0, R(35)); coll.objects.link(sun)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); coll.objects.link(cam); scene.camera = cam; cam.data.lens = 50
def shot(name, f, az, dist=11.5, aim=(0, 0.2, 2.5), h=2.6, off=(), res=(1300, 1300), labels=()):
    scene.frame_set(f)
    for n, o in OBJ.items(): o.hide_render = any(n.startswith(x) for x in off)
    a_ = R(az); cam.location = (aim[0] + dist * math.sin(a_), aim[1] - dist * math.cos(a_), h); cam.rotation_euler = (Vector(aim) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = os.path.join(PICDIR, name + '.png'); bpy.context.view_layer.update(); bpy.ops.render.render(write_still=True)
    L = {}
    for n in labels: q = world_to_camera_view(scene, cam, OBJ[n].matrix_world.translation); L[n] = [q.x * res[0], (1 - q.y) * res[1]]
    json.dump(L, open(os.path.join(PICDIR, name + '.json'), 'w'))
LB = HITS
shot('r10_left_on', 0, 78, labels=LB); shot('r10_left_off', 0, 78, off=('Plate_',), labels=LB)
shot('r10_right_on', 0, -78, labels=LB); shot('r10_right_off', 0, -78, off=('Plate_',), labels=LB)
shot('r10_front_on', 0, 25, labels=LB); shot('r10_back_on', 0, 155, labels=LB)
for nm, key in (('walk', ('Walk', 44)), ('windup', ('WindUp', 34)), ('swing', ('SwingPlant', 22)), ('plant', ('SwingPlant', 30)), ('hammer', ('HammerLoop', 30)), ('blow', ('HammerLoop', 48)), ('armdead', ('ArmDead', 0)), ('crippled', ('Crippled', 0))):
    shot('r10_clip_' + nm, KEYF[key], -70, dist=20.0, aim=(0, -0.8, 3.6), h=3.0, res=(1000, 1100))
print('CRANE RIG DONE')
