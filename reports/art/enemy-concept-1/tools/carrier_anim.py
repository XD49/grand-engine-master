"""SHEPHERD-5: MOTION of the cross carrier, block animation (Eevee, headless, own work, no AI).
Every frame the machine is rebuilt from boxes and rods from a handful of numbers (pose), then rendered.
Run: blender -b -P carrier_anim.py -- <anim_side|anim_tq|ids_anim> <outdir> [step]
  anim_*  : PNG frames f0000.png ... at 24 fps, 1280x720, our fog
  ids_anim: six flat side key frames + key points (json) for the mechanism sheet
Timeline (s): 0 walk 2 steps | 3.0 brace | 3.7 rail slides up in the sleeve | 4.6 piston tips it upright |
6.6 rail drops, spike bites | 7.1 hoist 1.2 s | 8.3 drop | 8.7 BLOW 1 | 9.1 hoist | 10.3 drop | 10.7 BLOW 2 | 13.0 end"""
import bpy, sys, os, math, json, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'carrier.py'), encoding='utf-8').read()
A_, B_ = '# ------------------------------------------------------------------ the cross carrier', '# ------------------------------------------------------------------ roller, man, scene'
exec(src[:src.index(A_)]); exec(src[src.index(B_):src.index('rng = random.Random(4)')])
FOGLEN = 19.0
STEP = int(argv[2]) if len(argv) > 2 else 1
FPS, END = 24, 13.0
L, RL, TK, TN, COLLAR, HX = 1.6, 6.4, 0.5, 0.72, 3.8, 0.14
OFF = set(); STATE = dict(hoist='ok', walk='ok')        # plates taken off, module states (ok | burnt | out)
def MOD(st): return mat('module', base=(0.11, 0.10, 0.085), rust=0.15, snow=False, view=(0.05, 0.62, 0.55)) if st == 'ok' else mat('burnt', base=(0.004, 0.004, 0.004), metal=0.0, rough=1.0, rust=0.0, snow=False, view=(0.03, 0.03, 0.03))
def sm(t, a, b):
    x = min(1.0, max(0.0, (t - a) / (b - a))); return x * x * (3 - 2 * x)
def lerp(a, b, k): return a + (b - a) * k
T_B1, T_B2 = 8.7, 10.7

def pose(t):
    p = dict(sa=42.0, hz=1.75, ra=48.0, hk=0.0, X=0.0, clen=2.8, sway=0.0, slide=None, plant=0.0)
    # ---- walk: two heavy steps of 0.9 m, 1.5 s each
    s = min(t, 3.0) / 1.5; p['X'] = -1.8 + 0.9 * (min(s, 2.0) - 0.08 * math.sin(2 * math.pi * min(s, 2.0)))
    def sw(k): return lerp(-0.45, 0.45, sm(k, 0.1, 0.8)), 0.22 * math.sin(math.pi * min(1, max(0, (k - 0.1) / 0.7))) 
    if s < 1: fl = sw(s); fr = (lerp(0.45, -0.45, s), 0.0)
    elif s < 2: fl = (lerp(0.45, -0.45, s - 1), 0.0); fr = sw(s - 1)
    else: fl, fr = (-0.45, 0.0), (0.45, 0.0)
    p['hz'] -= 0.05 * abs(math.sin(math.pi * min(s, 2.0))); p['sway'] = 0.12 * math.sin(2 * math.pi * t / 2.6) * (1 - 0.6 * sm(t, 3.0, 7.0))
    # ---- brace: rear sled steps back, knees settle
    b = sm(t, 3.0, 3.7); fl = (fl[0] - 0.35 * b, fl[1] + 0.12 * math.sin(math.pi * b)); fr = (fr[0] + 0.12 * b, fr[1]); p['hz'] -= 0.12 * b
    p['FL'], p['FR'] = fl, fr
    p['up'] = sm(t, 3.7, 4.6); p['ra'] = lerp(48, 90, sm(t, 4.6, 6.6)); p['plant'] = sm(t, 6.6, 7.0) ** 2
    p['clen'] = lerp(2.8, 2.0, sm(t, 4.6, 6.6))
    # ---- hoist and drop
    for t0 in (7.1, 9.1):
        if t0 <= t < t0 + 1.2: p['hk'] = sm(t, t0, t0 + 1.2)
        elif t0 + 1.2 <= t < t0 + 1.6: p['hk'] = 1 - ((t - t0 - 1.2) / 0.4) ** 2
    for tb in (7.0, T_B1, T_B2):
        if 0 <= t - tb < 0.25: p['hz'] -= (0.015 if tb == 7.0 else 0.04) * math.sin(math.pi * (t - tb) / 0.25)
    return p

def rig(p):
    root = empty('carrier'); sa = p['sa']; hz = p['hz']
    ux, uz = math.cos(R(sa)), math.sin(R(sa)); nx, nz = -uz, ux
    def B(k, n=0.0): return (ux * k + nx * n, hz + uz * k + nz * n)
    MECH = COMPM() if (IDS and not STILLS) else STEEL()
    rod('axle', (HX, -0.78, hz), (HX, 0.78, hz), 0.085, STEEL(), root, segs=8)
    for s, (fx, lift) in ((1, p['FL']), (-1, p['FR'])):
        y = 0.66 * s; tag = 'L' if s > 0 else 'R'
        hip = (HX, y, hz); knee = (HX - 0.42 + fx * 0.45, y, hz - 0.73 + lift * 0.3); ank = (fx + 0.22, y, 0.46 + lift); foot = (fx, y, 0.09 + lift)
        rod('thigh' + tag, hip, knee, 0.065, STEEL(), root); rod('shin' + tag, knee, ank, 0.055, STEEL(), root); rod('cannon' + tag, ank, foot, 0.05, STEEL(), root)
        rod('kneepin' + tag, (knee[0], y - 0.1, knee[2]), (knee[0], y + 0.1, knee[2]), 0.11, STEEL(), root, segs=8)
        rod('piston' + tag, (HX + 0.12, y, hz - 0.13), ((knee[0] + ank[0]) / 2, y, (knee[2] + ank[2]) / 2), 0.03, DARK(), root)
        box('sled' + tag, (0.95, 0.28, 0.06), (fx + 0.12, y, 0.03 + lift), STEEL(), parent=root)
        box('sledtoe' + tag, (0.3, 0.28, 0.05), (fx + 0.70, y, 0.10 + lift), STEEL(), rot=(0, R(-28), 0), parent=root)
        if ('P_hip_' + tag) not in OFF:
            hull('P_hip_' + tag, [(HX + a, 0.84 * s + b, hz - 0.08 + c) for a, c in ((-0.5, 0.2), (-0.28, 0.46), (0.28, 0.46), (0.5, 0.2), (0.5, -0.25), (0.22, -0.5), (-0.22, -0.5), (-0.5, -0.25)) for b in (-0.03, 0.03)], PLATE(), root)
    if STATE['walk'] != 'out':
        m = MOD(STATE['walk']); wa = p['X'] / 0.25
        for s in (-1, 1):                                                                            # one flywheel under each hip guard, on one shaft
            rod('M_walk', (HX, 0.62 * s, hz - 0.08), (HX, 0.72 * s, hz - 0.08), 0.40, m, root, segs=12)
            rod('M_walk', (HX, 0.72 * s, hz - 0.08), (HX, 0.76 * s, hz - 0.08), 0.13, DARK(), root, segs=8)
            for i in range(4): a = wa + i * math.pi / 2; rod('M_walk', (HX + 0.25 * math.cos(a), 0.72 * s, hz - 0.08 + 0.25 * math.sin(a)), (HX + 0.25 * math.cos(a), 0.75 * s, hz - 0.08 + 0.25 * math.sin(a)), 0.08, DARK(), root, segs=6)
        rod('M_walk', (HX, -0.62, hz - 0.08), (HX, 0.62, hz - 0.08), 0.07, m, root, segs=8)
        box('M_walk', (0.34, 0.5, 0.30), (HX + 0.02, 0, hz + 0.36), m, parent=root)                 # gearbox on top of it
        for s in (-1, 1): rod('M_walk', (HX + 0.05, 0.27 * s, hz + 0.36), (HX + 0.05, 0.40 * s, hz + 0.36), 0.12, m, root, segs=8)
    else:
        for s in (-1, 1): box('walkcradle', (0.30, 0.04, 0.50), (HX, 0.20 * s, hz + 0.16), DARK(), parent=root)
    beam('keel', B(-0.1, -0.2), B(L, -0.2), 0.26, 0.16, STEEL(), root); beam('spine', B(-0.15, 0.2), B(L + 0.1, 0.2), 0.18, 0.14, STEEL(), root)
    for k in (0.1, 0.55, 1.05, 1.5):
        for s in (-1, 1): rod('rib', (B(k, -0.2)[0], s * 0.14, B(k, -0.2)[1]), (B(k, 0.2)[0], s * 0.22, B(k, 0.2)[1]), 0.03, STEEL(), root, segs=4)
    c = B(0.82, 0.0); sphere('core', 0.16, (c[0], 0, c[1]), COREM(), root)
    for nm, k0, k1, n0, wd in (('P_back_lo', 0.0, 0.86, 0.32, 0.70), ('P_back_up', 0.78, 1.66, 0.40, 0.66), ('P_chest_lo', 0.08, 0.86, -0.33, 0.62), ('P_chest_up', 0.78, 1.56, -0.39, 0.58)):
        if nm not in OFF: beam(nm, B(k0, n0), B(k1, n0), wd, 0.06, PLATE(), root)
    S0 = B(L + 0.02, 0.0); tipx, tipz = S0[0] + ux * 0.30 + 0.22, S0[1] + uz * 0.30 - 1.05; hp = []
    for n_, yw in ((0.34, 0.33), (-0.28, 0.27)):
        q_ = B(L + 0.02, n_)
        for s in (-1, 1): hp.append((q_[0], s * yw, q_[1]))
    q = B(L + 0.42, 0.28); hp += [(q[0], 0.2, q[1]), (q[0], -0.2, q[1]), (tipx, 0.04, tipz), (tipx, -0.04, tipz), (tipx - 0.25, 0.14, tipz + 0.25), (tipx - 0.25, -0.14, tipz + 0.25)]
    if 'P_hood' not in OFF: hull('P_hood', hp, PLATE(), root)
    for i in range(4):
        if 'P_hood' in OFF: break
        tt = 0.25 + i * 0.15; box('slot', (0.04, 0.02, 0.1), (q[0] + (tipx - q[0]) * tt + 0.03, 0.0, q[1] + (tipz - q[1]) * tt), DARK(), parent=root)
    # ---- THE MECHANISM. A sleeve swings on a pin on the back. The rail slides through the sleeve. No hands.
    T = B(TK, TN); ra = p['ra']; rx, rz = math.cos(R(ra)), math.sin(R(ra)); qx, qz = -rz, rx
    d_walk = (T[1] - 0.06) / math.sin(R(48)); d = lerp(lerp(d_walk, 2.6, p['up']), T[1] + 0.30, p['plant'])
    base = (T[0] - rx * d, T[1] - rz * d)
    def Rp(k, n=0.0): return (base[0] + rx * k + qx * n, base[1] + rz * k + qz * n)
    for s in (-1, 1):
        beam('cheek', B(TK - 0.45, 0.25), T, 0.05, 0.24, STEEL(), root, y=0.36 * s)
        beam('railbeam', Rp(0.0), Rp(RL), 0.07, 0.09, STEEL(), root, y=0.45 * s)
        beam('sleeve', Rp(d - 0.28), Rp(d + 0.28), 0.10, 0.26, MECH, root, y=0.45 * s)
    rod('pin', (T[0], -0.55, T[1]), (T[0], 0.55, T[1]), 0.07, MECH, root, segs=8)
    ce = (T[0] + qx * 0.85, T[1] + qz * 0.85); pb = B(-0.05, 0.28)                               # crank arm on the sleeve, piston from the frame
    for s in (-1, 1): rod('crank', (T[0], 0.40 * s, T[1]), (ce[0], 0.40 * s, ce[1]), 0.045, MECH, root)
    rod('crankbar', (ce[0], -0.42, ce[1]), (ce[0], 0.42, ce[1]), 0.04, MECH, root)
    mid = ((pb[0] + ce[0]) / 2, (pb[1] + ce[1]) / 2) if math.hypot(ce[0] - pb[0], ce[1] - pb[1]) < 1.3 else (pb[0] + (ce[0] - pb[0]) * 0.72, pb[1] + (ce[1] - pb[1]) * 0.72)
    rod('erect_cyl', (pb[0], 0, pb[1]), (pb[0] + (ce[0] - pb[0]) * 0.55, 0, pb[1] + (ce[1] - pb[1]) * 0.55), 0.075, MECH, root, segs=8)
    rod('erect_rod', (pb[0], 0, pb[1]), (ce[0], 0, ce[1]), 0.035, DARK(), root)
    k = COLLAR + 0.1; i = 0
    while k < RL - 0.25:
        a, b = Rp(k), Rp(k + 0.35); rod('rung', (a[0], -0.45 if i % 2 else 0.45, a[1]), (b[0], 0.45 if i % 2 else -0.45, b[1]), 0.022, STEEL(), root, segs=4); k += 0.35; i += 1
    beam('footram', Rp(0.0), Rp(0.5), 0.98, 0.34, STEEL(), root)                                 # heavy cast foot: the counterweight
    sh = Rp(-0.45); rod('shoe', (base[0], 0, base[1]), (sh[0], 0, sh[1]), 0.17, STEEL(), root, segs=6, r2=0.0)
    beam('collar', Rp(COLLAR - 0.08), Rp(COLLAR + 0.04), 0.98, 0.16, MECH, root)                 # anvil collar: the hammer lands here
    hcen = COLLAR + 0.36 + p['hk'] * (RL - 0.55 - COLLAR - 0.36)
    beam('hammer', Rp(hcen - 0.30), Rp(hcen + 0.30), 0.80, 0.44, STEEL(), root)
    tip = Rp(RL); top = Rp(RL - 0.12)
    if STATE['hoist'] != 'out':
        m = MOD(STATE['hoist']); da = p['hk'] * 7.0
        rod('M_hoist', (top[0], -0.40, top[1]), (top[0], 0.40, top[1]), 0.19, m, root, segs=10)           # winch drum
        for s in (-1, 1): rod('M_hoist', (top[0], 0.40 * s, top[1]), (top[0], 0.46 * s, top[1]), 0.30, m, root, segs=10)   # flanges
        for i in range(3): a = da + i * 2.094; rod('M_hoist', (top[0] + 0.2 * math.cos(a), 0.47, top[1] + 0.2 * math.sin(a)), (top[0] + 0.2 * math.cos(a), 0.50, top[1] + 0.2 * math.sin(a)), 0.06, DARK(), root, segs=6)
        mo = Rp(RL - 0.12, -0.42); rod('M_hoist', (mo[0], -0.30, mo[1]), (mo[0], 0.30, mo[1]), 0.15, m, root, segs=8)       # motor, finned
        for yy in (-0.2, -0.07, 0.07, 0.2): rod('M_hoist', (mo[0], yy - 0.015, mo[1]), (mo[0], yy + 0.015, mo[1]), 0.21, DARK(), root, segs=8)
    else:
        for s in (-1, 1): box('hoistcradle', (0.30, 0.04, 0.30), (top[0], 0.40 * s, top[1]), DARK(), rot=(0, -R(ra), 0), parent=root)
    if 'P_hoist' not in OFF:                                                                             # ONE cowl over the winch
        pts = []
        for kk, nn in ((RL - 0.62, 0.36), (RL + 0.30, 0.42), (RL + 0.46, 0.0), (RL + 0.30, -0.72), (RL - 0.62, -0.66)):
            q_ = Rp(kk, nn); pts += [(q_[0], -0.37, q_[1]), (q_[0], 0.37, q_[1])]
        hull('P_hoist', pts, PLATE(), root)
    hm = Rp(hcen + 0.3); rod('cable', (tip[0], 0, tip[1]), (hm[0], 0, hm[1]), 0.015, DARK(), root, segs=4)
    jb = (tip[0] + 0.62, tip[1] + 0.12); rod('jib', (tip[0], 0, tip[1]), (jb[0], 0, jb[1]), 0.04, STEEL(), root)
    cl = p['clen']; sx, sz_ = math.sin(p['sway']), -math.cos(p['sway']); cc = (jb[0] + sx * cl, jb[1] + sz_ * cl)
    for s in (-1, 1): rod('censerchain', (jb[0], 0, jb[1]), (cc[0], 0.1 * s, cc[1] + 0.3), 0.018, DARK(), root, segs=4)
    sphere('censerfire', 0.12, (cc[0], 0, cc[1] + 0.1), FIRE(), root, sub=2)
    for i in range(6):
        a = math.pi * 2 * i / 6; rod('censerbar', (cc[0] + 0.17 * math.cos(a), 0.17 * math.sin(a), cc[1] + 0.22), (cc[0] + 0.13 * math.cos(a), 0.13 * math.sin(a), cc[1] - 0.06), 0.02, STEEL(), root, segs=4)
    rod('censerlid', (cc[0], 0, cc[1] + 0.22), (cc[0], 0, cc[1] + 0.46), 0.19, STEEL(), root, segs=6, r2=0.02); rod('censerfoot', (cc[0], 0, cc[1] - 0.06), (cc[0], 0, cc[1] - 0.2), 0.14, STEEL(), root, segs=6, r2=0.05)
    if not IDS:
        ld = bpy.data.lights.new('censerlight', 'POINT'); ld.energy = 130; ld.color = (1.0, 0.45, 0.14); ld.shadow_soft_size = 0.3; ld.use_shadow = False
        lo = bpy.data.objects.new('censerlight', ld); coll.objects.link(lo); lo.location = (cc[0], 0, cc[1] + 0.1); lo.parent = root
    for kk, ln, yy in ((0.9, 0.9, 0.45), (1.7, 1.2, -0.45), (2.4, 0.8, 0.45)):
        pt = Rp(kk)
        if pt[1] > 0.5: chain('railchain', (pt[0], yy, pt[1]), min(ln, pt[1] - 0.1), root)
    for kk, ln, yy, w in ((0.25, 0.85, 0.12, 0.2), (0.5, 1.1, -0.1, 0.16), (0.8, 0.7, 0.05, 0.22), (1.1, 0.95, -0.14, 0.15), (1.35, 0.6, 0.1, 0.18)):
        pt = B(kk, -0.34); rag('rag', (pt[0], yy, pt[1]), w, ln, root)
    for yy, ln in ((0.3, 0.7), (-0.3, 1.0)): chain('bodychain', (B(1.5, -0.1)[0], yy, B(1.5, -0.1)[1]), ln, root)
    root.location.x = p['X']
    return dict(T=T, base=base, tip=tip, crank=ce, piston=pb, hammer=Rp(hcen), collar=Rp(COLLAR), fire=cc, d=d, X=p['X'], hz=hz, top=max(tip[1] + 0.3, T[1]))

# ------------------------------------------------------------------ the scene that stays
rng = random.Random(7)
PLAYER = (5.2, -0.6); SHELLS = [((2.6, 2.6), T_B1), ((-2.8, 2.2), T_B2)]
CAMS = {'side': (-90, 11.0, (0.6, 0, 3.0)), 'tq': (-40, 11.0, (0.3, 0, 3.0))}
STILLS = 'plates' in SET
if STILLS: FOGLEN = 19.0 if SET == 'plates_fog' else 70.0
if not IDS:
    VIEW = 'tq' if STILLS else SET.split('_')[1]; ang, dist, aim = CAMS[VIEW]
    box('ground', (400, 400, 0.02), (0, 0, -0.01), SNOWM()); man(PLAYER, R(170))
    for pos, yaw in (((-5.2, 3.4), 2.0), ((6.4, 3.2), 4.0), ((-4.2, -2.6), 0.7)): roller(pos, yaw, eye=0)
    k = 0
    while k < 30:
        a = rng.uniform(0, 6.283); rr = rng.uniform(17, 55); pt = Vector((rr * math.cos(a), rr * math.sin(a))); v = R(ang)
        if abs(pt.dot(Vector((-math.sin(v), math.cos(v))))) < 7.5 and pt.dot(Vector((math.cos(v), math.sin(v)))) > -6: continue
        rod('trunk', (pt.x, pt.y, 0), (pt.x, pt.y, 14), 0.17, BARK(), segs=6, r2=0.09); k += 1
    w = bpy.data.worlds.new('w'); scene.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (*FOGC, 1); bg.inputs[1].default_value = 0.85
    sd = bpy.data.lights.new('sun', 'SUN'); sd.energy = 0.55; sd.angle = R(40); so = bpy.data.objects.new('sun', sd); coll.objects.link(so); so.rotation_euler = (R(50), 0, R(-140))
    cd = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cd); coll.objects.link(cam); scene.camera = cam; cd.angle = R(70); cd.clip_end = 500
    for eng in ('BLENDER_EEVEE_NEXT', 'BLENDER_EEVEE'):
        try: scene.render.engine = eng; break
        except Exception: pass
    try: scene.eevee.taa_render_samples = 16
    except Exception: pass
    scene.view_settings.view_transform = 'Standard'; scene.render.image_settings.file_format = 'PNG'; scene.render.resolution_x, scene.render.resolution_y = 1280, 720
else:
    w = bpy.data.worlds.new('w'); scene.world = w; w.color = (0.86, 0.88, 0.90)
    scene.render.engine = 'BLENDER_WORKBENCH'; sh_ = scene.display.shading; sh_.light = 'FLAT'; sh_.color_type = 'MATERIAL'; sh_.show_object_outline = True
    scene.view_settings.view_transform = 'Standard'; scene.render.image_settings.file_format = 'PNG'
    cd = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cd); coll.objects.link(cam); scene.camera = cam; cd.type = 'ORTHO'; cd.ortho_scale = 14.0
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720; cam.rotation_euler = (R(90), 0, 0); cam.location = (-0.4, -30, 3.3)
    box('groundline', (40, 0.5, 0.03), (0, 3, -0.015), DARK()); man((4.2, 2.0), R(180))
STATIC = set(o.name for o in coll.objects)

def extras(t, info):
    # the groove the rail foot cuts, up to where the foot left the snow
    gx = pose(min(t, 3.7)); T0 = (math.cos(R(42)) * TK - math.sin(R(42)) * TN, gx['hz'] + math.sin(R(42)) * TK + math.cos(R(42)) * TN)
    fx = gx['X'] + T0[0] - (T0[1] - 0.06) / math.tan(R(48)); box('groove', (30.0, 0.5, 0.02), (fx - 15.0, 0, 0.004), GROOVE())
    foot = (info['X'] + info['T'][0], 0.0)
    for tb, big in ((7.0, 0.4), (T_B1, 1.0), (T_B2, 1.0)):
        tau = t - tb
        if 0 <= tau < 0.9:
            r = 0.6 + tau * 8.0 * big; wd = 0.45 * big * (1 - tau / 0.9)
            rod('ringo', (foot[0], 0, 0.004), (foot[0], 0, 0.010), r, GROOVE(), segs=40); rod('ringi', (foot[0], 0, 0.006), (foot[0], 0, 0.014), max(0.01, r - wd), SNOWM(), segs=40)
            rr = random.Random(int(tb * 10))
            for i in range(int(14 * big)):
                a = rr.uniform(0, 6.283); v = rr.uniform(1.0, 3.2) * big; vz = rr.uniform(2.0, 4.5) * big; z = vz * tau - 4.9 * tau * tau
                if z > 0: sphere('chunk', rr.uniform(0.05, 0.13), (foot[0] + math.cos(a) * (0.5 + v * tau), math.sin(a) * (0.5 + v * tau), z), SNOWM())
    for (pos, tw) in SHELLS:
        tau = t - tw - 0.15                                   # the shock reaches it a beat late
        if tau < 0:
            m = sphere('mound', 0.85, (pos[0], pos[1], 0.05), SNOWM(), sub=2); m.scale = (1, 1, 0.78); roller(pos, 0.0, eye=0)
        else:
            dvec = Vector((PLAYER[0] - pos[0], PLAYER[1] - pos[1])); yaw = math.atan2(dvec.y, dvec.x); u = max(0.0, tau - 0.45)
            s = u * u if u < 1 else 1 + 2 * (u - 1); s = min(s, dvec.length - 1.2)
            r = roller((pos[0] + math.cos(yaw) * s, pos[1] + math.sin(yaw) * s), 0.0, eye=min(1.0, tau / 0.3)); r.rotation_euler = (0, s / 0.5, yaw)
            if tau < 0.3: r.location.z = 0.5 + 0.25 * math.sin(math.pi * tau / 0.3)
            rr = random.Random(int(tw * 10))
            for i in range(9):
                a = 6.283 * i / 9; v = rr.uniform(0.8, 1.8); rad = 0.35 * max(0.0, 1 - tau / 1.2)
                if rad > 0.03: sphere('clod', rad, (pos[0] + math.cos(a) * (0.5 + v * min(tau, 0.7)), pos[1] + math.sin(a) * (0.5 + v * min(tau, 0.7)), max(0.05, 0.45 + 1.5 * tau - 4.9 * tau * tau)), SNOWM())

def build(t):
    for o in list(coll.objects):
        if o.name not in STATIC: bpy.data.objects.remove(o, do_unlink=True)
    for blk in (bpy.data.meshes, bpy.data.lights):
        for m in list(blk):
            if m.users == 0: blk.remove(m)
    info = rig(pose(t))
    if not IDS: extras(t, info)
    return info

def bbox_json(name):
    bpy.context.view_layer.update(); data = {}
    for o in coll.objects:
        if o.type != 'MESH' or o.name in STATIC: continue
        key = o.name.split('.')[0]
        if not (key.startswith(('P_', 'M_')) or key == 'core'): continue
        cs = [o.matrix_world @ Vector(c_) for c_ in o.bound_box]; e = data.setdefault(key, [9, 9, 9, -9, -9, -9])
        for i in range(3): e[i] = min(e[i], min(c_[i] for c_ in cs)); e[3 + i] = max(e[3 + i], max(c_[i] for c_ in cs))
    json.dump(data, open(os.path.join(OUT, name), 'w'))
def shoot(name, ang_, dist_, aim_, res=(1600, 1200), eye=1.6, lens=60):
    a_ = R(ang_); cam.data.angle = R(lens); cam.location = (aim_[0] + dist_ * math.cos(a_), aim_[1] + dist_ * math.sin(a_), eye)
    cam.rotation_mode = 'QUATERNION'; cam.rotation_quaternion = (Vector(aim_) - cam.location).to_track_quat('-Z', 'Y')
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = os.path.join(OUT, name + '.png'); bpy.ops.render.render(write_still=True)
ONLYMOD = bool(os.environ.get('ONLYMOD'))
ALLP = {'P_hood', 'P_chest_up', 'P_chest_lo', 'P_back_up', 'P_back_lo', 'P_hoist', 'P_hip_L', 'P_hip_R'}
if STILLS and not IDS:
    TW, TP = 1.0, 8.0
    if SET == 'plates_look':
        for tag_, t_ in (() if ONLYMOD else (('walk', TW), ('plant', TP))):
            for off_, nm in ((set(), 'on'), (ALLP, 'off')):
                OFF.clear(); OFF.update(off_); i_ = build(t_); ax = i_['X'] + 0.2; top_ = 5.2 if tag_ == 'walk' else 6.4
                shoot('c6_%s_%s_front34' % (tag_, nm), -40, 9.5 if tag_ == 'walk' else 11.0, (ax, 0, top_ / 2 + 0.3), res=(1300, 1500))
                shoot('c6_%s_%s_back34' % (tag_, nm), 140, 9.5 if tag_ == 'walk' else 11.0, (ax, 0, top_ / 2 + 0.3), res=(1300, 1500))
        # the two modules, three states each, plate off, close
        for st in ('ok', 'burnt', 'out'):
            OFF.clear(); OFF.update(ALLP); STATE['hoist'] = STATE['walk'] = st; i_ = build(TW)
            shoot('c6_mod_walk_%s' % st, -112, 3.2, (i_['X'] + HX, -0.4, 1.65), res=(900, 800), eye=1.7, lens=50)
            tp = i_['tip']; shoot('c6_mod_hoist_%s' % st, -62, 3.4, (i_['X'] + tp[0] - 0.1, 0, tp[1] - 0.2), res=(900, 800), eye=tp[1] - 0.5, lens=50)
    if SET == 'plates_fog':
        for tag_, t_ in (('walk', TW), ('plant', TP)):
            OFF.clear(); STATE['hoist'] = STATE['walk'] = 'ok'; i_ = build(t_)
            for dd in (15, 30): shoot('c6_fog%d_%s' % (dd, tag_), -55, float(dd), (i_['X'] + 0.2, 0, 3.0), res=(1280, 720), lens=40)
elif not IDS:
    a = R(ang)
    for f in range(0, int(END * FPS), STEP):
        t = f / FPS; outp = os.path.join(OUT, 'f%04d.png' % (f // STEP))
        if os.path.exists(outp): continue
        build(t); shake = 0.0
        for tb, amp in ((7.0, 0.02), (T_B1, 0.06), (T_B2, 0.06)):
            if 0 <= t - tb < 0.3: shake += amp * math.sin((t - tb) * 60) * (1 - (t - tb) / 0.3)
        cam.location = (aim[0] + dist * math.cos(a), aim[1] + dist * math.sin(a), 1.6 + shake)
        cam.rotation_mode = 'QUATERNION'; cam.rotation_quaternion = (Vector(aim) - Vector((cam.location.x, cam.location.y, 1.6))).to_track_quat('-Z', 'Y')
        scene.render.filepath = outp; bpy.ops.render.render(write_still=True)
elif STILLS:
    cd.ortho_scale = 8.5; scene.render.resolution_x = scene.render.resolution_y = 1500
    for o in list(coll.objects):
        if o.name.split('.')[0] in ('man', 'leg', 'torso', 'pack', 'head'): bpy.data.objects.remove(o, do_unlink=True)
    STATIC = set(o.name for o in coll.objects)
    for tag_, t_ in (('walk', 1.0), ('plant', 8.0)):
        i_ = build(t_); bbox_json('c6_boxes_%s.json' % tag_); json.dump(i_, open(os.path.join(OUT, 'c6_info_%s.json' % tag_), 'w'))
        for vn, loc, rot in (('side', (i_['X'] + 0.2, -30, 3.45), (R(90), 0, 0)), ('front', (30, 0, 3.45), (R(90), 0, R(90))), ('back', (-30, 0, 3.45), (R(90), 0, R(-90)))):
            cam.location = loc; cam.rotation_euler = rot; scene.render.filepath = os.path.join(OUT, 'c6_flat_%s_%s.png' % (tag_, vn)); bpy.ops.render.render(write_still=True)
else:
    data = {}
    for f in range(0, int(END * FPS), STEP):
        t = f / FPS; info = build(t); data[f // STEP] = info
        scene.render.filepath = os.path.join(OUT, 'f%04d.png' % (f // STEP)); bpy.ops.render.render(write_still=True)
    json.dump(data, open(os.path.join(OUT, 'points.json'), 'w'))
print('ANIM DONE', SET)
