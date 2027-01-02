"""SHEPHERD-30: the real model. The lamp neck (SHEPHERD-29, approved) rooted on the machine's LEFT shoulder, animated, exported.
  [NOFBX=1] [NAME=PH_ShepherdCrane_s0_v14_play] blender -b <v13c play.blend> -P neck30.py -- <fbx dir> <work dir>
Director, 2 Jan: "i want to have it on left should instead. So it doesnt hit the staffs and the weight.. and other than that i agree."
The build is neck29.py with the changes of neck30s.py. The motion is a small simulation baked to keys, one pass in play order:
  Neck_1 and Neck_2: each boom's direction is a damped spring chasing a target shape (slow, heavy; the root boom slowest). A jolt of the body kicks them.
  Neck_3 and the lamp: a weight on a rigid link under real gravity, hung from the tip of Neck_2. Limp in the walk (it swings by itself). Awake, a motor holds it against gravity; the motor fades in and out.
  The eye (Lamp_Yoke pan, Lamp_Head tilt): aims at a point that chases its target with a fast spring, so the eye gets there first and the neck follows.
Inside the body's own clips: hang in the walk, swing up at the start of the plant attack, watch through the fight (cranes up during the charge), fold back to the hang in the pull-out.
After frame 1200, four neck-only clips with the body held still (for the Coder to layer on any body state): Neck_SwingUp, Neck_WatchIdle (loop), Neck_LookDown, Neck_PullOut.
After the bake every frame is checked against every other part (CLASH lines) and for sudden turns (STEP lines)."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'neck29.py'), encoding='utf-8').read()
def rep(a, b):
    global src
    assert src.count(a) == 1, a; src = src.replace(a, b)
rep("out = sys.argv[sys.argv.index('--') + 1];", "FBXDIR, WORK = sys.argv[sys.argv.index('--') + 1:][:2]; out = '';")
rep("ROOT_W = Vector((-0.5, -0.55, 3.60))", "ROOT_W = Vector((0.5, -0.55, 3.60))")
rep("box(bf, (-0.09, -0.08, 0.0), (0.16, 0.08, 0.12))", "box(bf, (-0.16, -0.08, 0.0), (0.09, 0.08, 0.12))")
rep("sc.frame_set(790); VL.update(); ROOT_L =", "sc.frame_set(402); VL.update(); _h = BD.matrix_world.inverted() @ CW[402].translation; HOOK_L = Vector((-_h.x, _h.y - float(os.environ.get('HOOKF', 0.25)), _h.z))\nsc.frame_set(790); VL.update(); ROOT_L =")
src = src[:src.index("if not CHECK:")]
exec(compile(src, 'neck29.py', 'exec'))
NAME = E('NAME', 'PH_ShepherdCrane_s0_v14_play'); FPS = 24; NS = 8; DT = 1.0 / (FPS * NS); G = Vector((0, 0, -9.81)); LP = 1.25; Z = Vector((0, 0, 1)); PLAYER = Vector((0, -11, 1.6))
nz = lambda v: v.normalized(); lerp = lambda a, b, t: a + (b - a) * t
def ramp(f, a, b): t = max(0.0, min(1.0, (f - a) / float(b - a))); return t * t * (3 - 2 * t)
# ---------------- the body on every frame (its own clips are not touched)
BM = {}
for f in range(402, 1201): sc.frame_set(f); VL.update(); BM[f] = BD.matrix_world.copy()
REST = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons) and o not in NECK and o is not MT]
def base(Bm): bz = nz(Bm.to_3x3() @ Z); Rw = Bm @ ROOT_L; return bz, Rw, Rw + bz * PIV
def ik(Bm):          # the hang: two booms in an arch out to a point fixed to the body
    bz, Rw, P0 = base(Bm); D = Bm @ HOOK_L - P0; dist = D.length; Dh = D / dist; a = math.acos(min(1.0, dist / (2 * L))); up = nz(Z - Dh * Dh.z); return Dh * math.cos(a) + up * math.sin(a), Dh * math.cos(a) - up * math.sin(a)
def ahead(Bm): bz, Rw, P0 = base(Bm); fw = Bm.to_3x3() @ Vector((0, -1, 0)); fw.z = 0; p = Rw + nz(fw) * 10; p.z = 0.8; return p
PV = {k: [dvec(*x) for x in v[0]] for k, v in POSES.items() if v[0]}
def shape(az, up=0.0):          # the raised neck turned toward a side: left it curves round; right it only leans (the hammer arm is there) and the head does the rest
    k = (0.35, 0.75, 1.0) if az >= 0 else (0.12, 0.25, 0.35); w = [dvec(az * k[i], e) for i, e in enumerate((95, 60, -55))]; return [nz(lerp(w[i], PV['high'][i], up)) for i in range(3)]
# ---------------- what is asked of the neck on each frame
def ctrl_act(f):          # inside the body's clips. In the pull-out the neck stays up until the body is upright again (lowered earlier, the lamp went through the head plate)
    Bm = BM[f]; i1, i2 = ik(Bm); W = shape(0, 0.45 * (ramp(f, 840, 880) - ramp(f, 958, 985)))
    a1 = ramp(f, 578, 610) - ramp(f, 1120, 1165); a2 = ramp(f, 588, 625) - ramp(f, 1114, 1155); k = ramp(f, 596, 635) - ramp(f, 1158, 1188); eye = ramp(f, 573, 590) - ramp(f, 1056, 1085)
    return dict(Bm=Bm, t1=nz(lerp(i1, W[0], a1)), t2=nz(lerp(i2, W[1], a2)), t3=nz(lerp(W[2], -Z, ramp(f, 1112, 1155))), k=k, T=lerp(ahead(Bm), PLAYER, eye))
B0 = BM[1200]; I0 = ik(B0); A0 = ahead(B0)
def still(W, T, k=1.0, a=1.0): return dict(Bm=B0, t1=nz(lerp(I0[0], W[0], a)), t2=nz(lerp(I0[1], W[1], a)), t3=W[2], k=k, T=T)
def ctrl_up(r): W = shape(0); c = still(W, lerp(A0, PLAYER, ramp(r, 2, 19))); c['t1'] = nz(lerp(I0[0], W[0], ramp(r, 7, 39))); c['t2'] = nz(lerp(I0[1], W[1], ramp(r, 17, 54))); c['k'] = ramp(r, 25, 64); return c
def ctrl_idle(r):          # the eye goes first, the neck 12 frames later: left, then right, then back
    e = 38 * (ramp(r, 24, 34) - ramp(r, 90, 106)) - 30 * (ramp(r, 90, 106) - ramp(r, 144, 158)); n = 38 * (ramp(r, 36, 60) - ramp(r, 104, 128)) - 30 * (ramp(r, 104, 128) - ramp(r, 158, 180))
    return still(shape(n), dvec(e, 0) * 11 + Vector((0, 0, 1.6)))
def ctrl_down(r):
    e = ramp(r, 8, 18) - ramp(r, 88, 98); n = ramp(r, 18, 50) - ramp(r, 98, 152); W = shape(0); return still([nz(lerp(W[i], PV['down3'][i], n)) for i in range(3)], lerp(PLAYER, Vector((0, -4.8, 1.5)), e))
def ctrl_out(r): W = shape(0); c = still(W, lerp(PLAYER, A0, ramp(r, 4, 30))); c['t1'] = nz(lerp(W[0], I0[0], ramp(r, 14, 58))); c['t2'] = nz(lerp(W[1], I0[1], ramp(r, 8, 48))); c['t3'] = nz(lerp(W[2], -Z, ramp(r, 6, 48))); c['k'] = 1 - ramp(r, 52, 86); return c
# ---------------- the simulation
W1, Z1, K1 = 2.6, 0.9, 0.1; W2, Z2, K2 = 3.2, 0.8, 0.22; W3, Z3 = 4.5, 0.7; WE, ZE = 7.0, 0.9; AIR = 0.6; AMAX = 30.0
class Sim:
    def __init__(s, c):
        s.d1 = c['t1'].copy(); s.d2 = c['t2'].copy(); s.v1 = Vector(); s.v2 = Vector(); bz, Rw, P0 = base(c['Bm']); s.Rw = Rw.copy(); s.Rv = Vector(); s.piv = P0 + L * (s.d1 + s.d2)
        s.x = s.piv + LP * (nz(lerp(-Z, c['t3'], c['k']))); s.v = Vector(); s.e = c['T'].copy(); s.ev = Vector()
    def copy(s): n = Sim.__new__(Sim); n.__dict__ = {k: (v.copy() if hasattr(v, 'copy') else v) for k, v in s.__dict__.items()}; return n
    def rest(s): s.v1 = Vector(); s.v2 = Vector(); s.v = Vector(); s.ev = Vector(); s.Rv = Vector()
    def frame(s, c):
        bz, Rw, P0 = base(c['Bm']); Rv = (Rw - s.Rw) * FPS; acc = (Rv - s.Rv) * FPS; s.Rv = Rv
        if acc.length > AMAX: acc = acc * (AMAX / acc.length)
        for j in range(NS):
            t = (j + 1.0) / NS; p0 = lerp(s.Rw, Rw, t) + bz * PIV
            for d, v, t_, w, z, kk in ((s.d1, s.v1, c['t1'], W1, Z1, K1), (s.d2, s.v2, c['t2'], W2, Z2, K2)):
                a = w * w * (t_ - d) - 2 * z * w * v - kk * acc; v += a * DT; d += v * DT; d.normalize(); v -= d * v.dot(d)
            piv = p0 + L * (s.d1 + s.d2); pv = (piv - s.piv) / DT; s.piv = piv; k = c['k']
            a = G * (1 - k) + k * (W3 * W3 * (piv + LP * c['t3'] - s.x) - 2 * Z3 * W3 * (s.v - pv)) - AIR * (s.v - pv); s.v += a * DT; s.x += s.v * DT; r = nz(s.x - piv); s.x = piv + LP * r; rel = s.v - pv; s.v = pv + rel - r * rel.dot(r)
            a = WE * WE * (c['T'] - s.e) - 2 * ZE * WE * s.ev; s.ev += a * DT; s.e += s.ev * DT
        s.Rw = Rw.copy(); return dict(Bm=c['Bm'], d=[s.d1.copy(), s.d2.copy(), nz(s.x - s.piv)], e=s.e.copy())
def pin(rec, fr, ref, n):          # the last n frames up to fr are bent to the value ref, so the clip can be cut there
    for j in range(1, n + 1):
        f = fr - n + j; w = ramp(j, 0, n); rec[f]['d'] = [nz(lerp(rec[f]['d'][i], ref['d'][i], w)) for i in range(3)]; rec[f]['e'] = lerp(rec[f]['e'], ref['e'], w)
REC = {}
s = Sim(ctrl_act(402))
for lap in range(3):
    for f in range(402, 571): r = s.frame(ctrl_act(f)); REC[f] = r
    if lap == 1: P570 = r
ORDER = list(range(571, 761)) + list(range(761, 826)) * 2 + list(range(826, 905)) + list(range(905, 936)) * 2 + list(range(936, 1201))
for f in ORDER: REC[f] = s.frame(ctrl_act(f))
print('NECK30 walk loop closes to %.4f' % max((REC[570]['d'][i] - P570['d'][i]).length for i in range(3)))
pin(REC, 570, P570, 20); pin(REC, 1200, P570, 30); pin(REC, 760, REC[825], 20); pin(REC, 1049, REC[825], 20); pin(REC, 904, REC[935], 15)
H0 = dict(Bm=B0, d=P570['d'], e=P570['e'])
def from_state(st, c): s_ = Sim(c); s_.d1 = st['d'][0].copy(); s_.d2 = st['d'][1].copy(); s_.piv = base(B0)[2] + L * (s_.d1 + s_.d2); s_.x = s_.piv + LP * st['d'][2]; s_.e = st['e'].copy(); return s_
s = from_state(H0, ctrl_up(0)); s.k0 = 0
for r in range(0, 400): w0 = s.frame(ctrl_up(r if r < 90 else 90))          # where the raised neck comes to rest on a still body
W0 = dict(Bm=B0, d=w0['d'], e=w0['e'])
CLIPS = [('Neck_SwingUp', 1210, 1300, ctrl_up, H0, W0), ('Neck_WatchIdle', 1310, 1501, ctrl_idle, W0, W0), ('Neck_LookDown', 1510, 1700, ctrl_down, W0, W0), ('Neck_PullOut', 1710, 1840, ctrl_out, W0, H0)]
for nm, a, b, fn, st, en in CLIPS:
    s = from_state(st, fn(0)); REC[a] = dict(Bm=B0, d=[x.copy() for x in st['d']], e=st['e'].copy())
    for f in range(a + 1, b + 1): REC[f] = s.frame(fn(f - a))
    pin(REC, b, en, 24)
LAST = 1840
for f in range(1201, LAST + 1):          # between the clips the neck holds the pose of the clip end before it
    if f not in REC: REC[f] = dict(Bm=B0, d=REC[f - 1]['d'], e=REC[f - 1]['e'])
# ---------------- shapes to matrices (the chain of neck29.solve)
def mats(r):
    Bm = r['Bm']; d = r['d']; bz, Rw, P0 = base(Bm); hd = d[0] + d[1] + d[2]; hd = nz(hd - bz * hd.dot(bz)); tx = nz(bz.cross(hd)); m = {'Neck_Root': frame_of(tx, bz, Rw)}; h = tx; p = P0; prev = bz; bends = []
    for i, nm in enumerate(('Neck_1', 'Neck_2', 'Neck_3')):
        cr = prev.cross(d[i])
        if i and cr.length > 0.05: h2 = nz(cr); h = h2 if h2.dot(h) >= 0 else -h2
        bends.append(math.degrees(prev.angle(d[i])) * (1 if cr.dot(h) >= 0 else -1)); m[nm] = frame_of(h, d[i] if i < 2 else -d[i], p); p = p + d[i] * L; prev = d[i]
    Cm = m['Neck_3']; pin_ = Cm @ Vector((0, 0, ZS + HLOC.z)); tc = nz(Cm.to_3x3().inverted() @ (r['e'] - pin_)); raw = math.atan2(tc.x, -tc.y); w = max(0.0, min(1.0, (math.hypot(tc.x, tc.y) - 0.15) / 0.45)); dp = (raw - PANP[0] + math.pi) % (2 * math.pi) - math.pi          # near the fork's own axis the pan means nothing: it keeps the pan it had
    pan = PANP[0] + w * dp; PANP[0] = pan; ty = Matrix.Rotation(-pan, 3, 'Z') @ tc; tilt = math.atan2(-ty.z, -ty.y)
    m['Lamp_Yoke'] = Cm @ Matrix.Translation((0, 0, ZS)) @ Matrix.Rotation(pan, 4, 'Z'); m['Lamp_Head'] = m['Lamp_Yoke'] @ Matrix.Translation(HLOC) @ Matrix.Rotation(tilt, 4, 'X'); m['Lamp_Lens'] = m['Lamp_Head'] @ LENS_REL
    return m, bends + [math.degrees(pan), math.degrees(tilt), m['Lamp_Head'].translation.z]
M = {}; NUM = {}; PANP = [0.0]
for f in sorted(REC): M[f], NUM[f] = mats(REC[f])
# ---------------- keys
PAR = {'Neck_Root': None, 'Neck_1': 'Neck_Root', 'Neck_2': 'Neck_1', 'Neck_3': 'Neck_2', 'Lamp_Yoke': 'Neck_3', 'Lamp_Head': 'Lamp_Yoke'}; KEYED = [RT, N1, N2, C, YK, HD]; lastq = {}; step = {}
for o in KEYED: o.animation_data_clear(); o.rotation_mode = 'QUATERNION'
for f in [0] + sorted(REC):
    ff = 402 if f == 0 else f; m = M[ff]
    for o in KEYED:
        pm = REC[ff]['Bm'] if PAR[o.name] is None else m[PAR[o.name]]; loc, q, _ = (pm.inverted() @ m[o.name]).decompose()
        if o.name in lastq:
            if q.dot(lastq[o.name]) < 0: q.negate()
            if f > 402: a = math.degrees(q.rotation_difference(lastq[o.name]).angle); e = step.setdefault(o.name, [0, 0]); e[:] = [a, f] if a > e[0] else e
        lastq[o.name] = q.copy(); o.location = loc; o.rotation_quaternion = q; o.keyframe_insert('location', frame=f); o.keyframe_insert('rotation_quaternion', frame=f)
for o in KEYED:
    act = o.animation_data.action
    try: fcl = list(act.fcurves)
    except AttributeError: fcl = [fc for l in act.layers for s_ in l.strips for cb in s_.channelbags for fc in cb.fcurves]
    for fc in fcl:
        for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'
print('STEP biggest turn in one frame (degrees, frame):', {k: (round(v[0], 1), v[1]) for k, v in step.items()})
sc.frame_end = LAST
# ---------------- every frame against every other part
def tree(o, mw): return BVHTree.FromPolygons([mw @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
JOINT = {('Neck_Root', 'Cage'), ('Neck_Root', 'Neck_Mount')}; clash = {}; rt = None
if E('NOCHECK') != '1':
    for f in sorted(REC):
        if f <= 1200 or rt is None: sc.frame_set(min(f, 1200)); VL.update(); rt = {o.name: tree(o, o.matrix_world) for o in REST}
        for o in NECK:
            t = tree(o, M[f][o.name])
            for nme, tb in rt.items():
                n = len(t.overlap(tb))
                if n and (o.name, nme) not in JOINT: e = clash.setdefault('%s|%s' % (o.name, nme), [0, 0, f, f]); e[0] += 1; e[1] = max(e[1], n); e[3] = f
    for k in sorted(clash): print('CLASH', k, 'frames %d max %d first %d last %d' % tuple(clash[k]))
    print('CLASH pairs', len(clash))
# ---------------- numbers
RANGES = [('WalkHeavy', 402, 570), ('State1_PlantAttack', 571, 760), ('State2_DropLoop', 761, 825), ('State2_ChargeHaul', 826, 904), ('State2_ChargeHold', 905, 935), ('State2_ChargeDrop', 936, 1004), ('State2_ChargeToLoop', 1005, 1049), ('PullOut', 1050, 1200)] + [(c[0], c[1], c[2]) for c in CLIPS]
num = {}
for nm, a, b in RANGES:
    v = [NUM[f] for f in range(a, b + 1)]; num[nm] = dict(frames=[a, b], **{k: [round(min(x[i] for x in v), 1), round(max(x[i] for x in v), 1)] for i, k in enumerate(('bend_root', 'bend_2', 'bend_3', 'pan', 'tilt', 'lamp_pin_height'))}); print('NUM', nm, num[nm])
OBJS = kids(O['Crane']); per = {o.name: ntris(o) for o in OBJS if o.type == 'MESH'}
info = dict(name=NAME, objects=len(OBJS), tris=sum(per.values()), per_object=per, parents={o.name: o.parent.name if o.parent else None for o in OBJS}, clips=num, clash={k: v for k, v in clash.items()}, step=step, lengths=dict(post=PIV, boom=L, neck3=-ZS, pendulum=LP), root_body=[round(x, 3) for x in ROOT_L], hook_body=[round(x, 3) for x in HOOK_L],
            sim=dict(W1=W1, Z1=Z1, K1=K1, W2=W2, Z2=Z2, K2=K2, W3=W3, Z3=Z3, WE=WE, ZE=ZE, AIR=AIR))
print('NECK30', info['objects'], 'objects', info['tris'], 'tris'); json.dump(info, open(os.path.join(WORK, NAME + '.json'), 'w'), indent=1)
for o in O: o.select_set(o in OBJS)
VL.objects.active = O['Crane']; sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend'))
if E('NOFBX') != '1':
    bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='OFF', path_mode='COPY', embed_textures=True,
                             bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
