"""SHEPHERD-7: the ONE-ARMED Cross Carrier. Block model in four proportions and the staff swing.
Self-contained. Run headless:
  blender -b -P cc7.py -- sil <outdir>                 black-on-fog silhouettes of the four proportions (side, front, planted)
  blender -b -P cc7.py -- anim_side|anim_tq <outdir> <A|B|C|D> [step]    the swing clip frames
The machine is rebuilt every frame from pose(V, t). Eevee, our fog (FOGLEN 19 m) mixed inside the materials."""
import bpy, bmesh, sys, os, math, random
from mathutils import Vector, Matrix
argv = sys.argv[sys.argv.index('--') + 1:]
MODE, OUT = argv[0], argv[1]
VAR = argv[2] if len(argv) > 2 else 'A'
STEP = int(argv[3]) if len(argv) > 3 else 1
os.makedirs(OUT, exist_ok=True)
R = math.radians
FPS, FOGLEN = 24, 60.0          # fog thinned from our 19 m to 60 m on the near things so the black shape reads
FOG = tuple(((c / 255) ** 2.2) for c in (203, 207, 214))
TI = 4.72                       # the staff hits the ground
TBS = dict(plant=[5.8, 7.8, 9.8], pound=[6.72, 8.72, 10.72])     # blows, 2.0 s apart
ENDS = dict(plant=11.4, pound=12.3)
BURST = [(4.4, -3.0), (-1.6, -3.4), (4.8, 0.8)]      # where a roller comes up at each blow
PLAYER = (7.4, -0.9)

V_ALL = dict(
    A=dict(mo='pound', name='A OX', hz=1.55, th=0.95, sh=0.95, lt=0.50, sw=0.80, Lt=1.7, sp=40, Wt=1.1, Dt=1.0, shr=0.55, L1=1.9, L2=1.7, at=0.42, Ls=5.5, head=0.75, cw=True),
    B=dict(mo='plant', name='B CRANE', hz=2.00, th=1.20, sh=1.15, lt=0.42, sw=0.65, Lt=1.9, sp=58, Wt=0.9, Dt=0.8, shr=0.50, L1=2.3, L2=2.0, at=0.34, Ls=6.5, head=0.60, cw=False),
    C=dict(mo='pound', name='C HUNCHBACK', hz=1.50, th=0.90, sh=0.90, lt=0.55, sw=0.70, Lt=2.1, sp=28, Wt=1.2, Dt=1.25, shr=0.70, L1=2.0, L2=1.6, at=0.50, Ls=5.0, head=0.90, cw=False),
    D=dict(mo='plant', name='D GATE', hz=1.45, th=0.95, sh=0.85, lt=0.60, sw=1.05, Lt=1.4, sp=50, Wt=1.5, Dt=0.9, shr=0.60, L1=2.0, L2=1.8, at=0.45, Ls=6.0, head=0.70, cw=True))

# ------------------------------------------------------------------ scene, materials
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
try: scene.render.engine = 'BLENDER_EEVEE'
except Exception: scene.render.engine = 'BLENDER_EEVEE_NEXT'
scene.render.fps = FPS; scene.render.image_settings.file_format = 'PNG'; scene.render.image_settings.color_mode = 'RGB'
scene.view_settings.view_transform = 'Standard'
world = bpy.data.worlds.new('w'); scene.world = world; world.use_nodes = True
bgn = world.node_tree.nodes['Background']; bgn.inputs[0].default_value = (*FOG, 1); bgn.inputs[1].default_value = 1.0

def mat(name, base, emit=None, rough=0.85, fog=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new
    out = N('ShaderNodeOutputMaterial'); mix = N('ShaderNodeMixShader'); em = N('ShaderNodeEmission'); em.inputs[0].default_value = (*FOG, 1)
    sh = N('ShaderNodeBsdfPrincipled'); sh.inputs['Base Color'].default_value = (*(base or (0, 0, 0)), 1); sh.inputs['Roughness'].default_value = rough
    if emit: sh.inputs['Emission Color'].default_value = (*emit[:3], 1); sh.inputs['Emission Strength'].default_value = emit[3]
    cd = N('ShaderNodeCameraData'); m1 = N('ShaderNodeMath'); m1.operation = 'MULTIPLY'; m1.inputs[1].default_value = -1.0 / (FOGLEN / fog)
    m2 = N('ShaderNodeMath'); m2.operation = 'EXPONENT'; m3 = N('ShaderNodeMath'); m3.operation = 'SUBTRACT'; m3.inputs[0].default_value = 1.0
    L(cd.outputs['View Distance'], m1.inputs[0]); L(m1.outputs[0], m2.inputs[0]); L(m2.outputs[0], m3.inputs[1])
    L(m3.outputs[0], mix.inputs[0]); L(sh.outputs[0], mix.inputs[1]); L(em.outputs[0], mix.inputs[2]); L(mix.outputs[0], out.inputs[0]); return m
BLACK = MODE == 'sil'
MATS = dict(dark=mat('dark', (0.0, 0.0, 0.0) if BLACK else (0.010, 0.010, 0.012)), steel=mat('steel', (0.0, 0.0, 0.0) if BLACK else (0.022, 0.022, 0.026), rough=0.6),
            fire=mat('fire', None, emit=(1.0, 0.33, 0.05, 6.0), fog=0.5), eye=mat('eye', None, emit=(1.0, 0.16, 0.02, 5.0), fog=0.5),
            chunk=mat('chunk', (0.42, 0.46, 0.55)), groove=mat('groove', (0.30, 0.33, 0.40)), man=mat('man', (0.0, 0.0, 0.0) if BLACK else (0.05, 0.045, 0.04)))
SNOW = mat('snow', (0.80, 0.82, 0.86), rough=1.0)
coll = scene.collection
def static_obj(name, bm, m):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); me.materials.append(m); coll.objects.link(o); return o
bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=300); static_obj('ground', bm, SNOW)
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sun.data.energy = 1.6; sun.data.angle = R(25); sun.rotation_euler = (R(50), 0, R(35)); coll.objects.link(sun)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); coll.objects.link(cam); scene.camera = cam; cam.data.clip_end = 400
DYN = {k: bpy.data.objects.new('dyn_' + k, bpy.data.meshes.new('m_' + k)) for k in MATS}
for k, o in DYN.items(): coll.objects.link(o)

# ------------------------------------------------------------------ primitives into per-material bmeshes
BM = {}
def frame(p0, p1, axis='X'):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0; Ln = max(d.length, 1e-5); x = d / Ln; up = Vector((0, 1, 0))
    if abs(x.dot(up)) > 0.99: up = Vector((1, 0, 0))
    z = x.cross(up).normalized(); y = z.cross(x)
    cols = (x, y, z) if axis == 'X' else (y, z, x)
    return Matrix.Translation((p0 + p1) / 2) @ Matrix(cols).transposed().to_4x4(), Ln
def bar(k, p0, p1, w, t):
    M, Ln = frame(p0, p1); bmesh.ops.create_cube(BM[k], size=1.0, matrix=M @ Matrix.Diagonal((Ln, w, t, 1)))
def cyl(k, p0, p1, r, segs=10, r2=None):
    M, Ln = frame(p0, p1, 'Z'); bmesh.ops.create_cone(BM[k], cap_ends=True, segments=segs, radius1=r, radius2=r if r2 is None else r2, depth=Ln, matrix=M)
def cube(k, c, size, rot=None):
    M = Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix.Identity(4)) @ Matrix.Diagonal((*size, 1)); bmesh.ops.create_cube(BM[k], size=1.0, matrix=M)
def ball(k, c, r): bmesh.ops.create_icosphere(BM[k], subdivisions=1, radius=r, matrix=Matrix.Translation(c))
def hull(k, pts):
    vs = [BM[k].verts.new(p) for p in pts]; bmesh.ops.convex_hull(BM[k], input=vs)
def V2(x, z, y=0.0): return Vector((x, y, z))

# ------------------------------------------------------------------ helpers
def sm(u): u = max(0.0, min(1.0, u)); return u * u * (3 - 2 * u)
def seg(t, a, b): return max(0.0, min(1.0, (t - a) / (b - a)))
def kf(t, keys):
    if t <= keys[0][0]: return keys[0][1]
    for (t0, v0), (t1, v1) in zip(keys, keys[1:]):
        if t <= t1: return v0 + (v1 - v0) * sm((t - t0) / (t1 - t0))
    return keys[-1][1]
def ik2(P, Q, a, b, bend):
    """two-bone IK in the XZ plane: joint position. bend = +1 / -1 picks the side."""
    dx, dz = Q[0] - P[0], Q[1] - P[1]; d = max(1e-4, min(a + b - 1e-3, math.hypot(dx, dz))); ang = math.atan2(dz, dx)
    ca = max(-1.0, min(1.0, (a * a + d * d - b * b) / (2 * a * d))); th = ang + bend * math.acos(ca)
    K = (P[0] + a * math.cos(th), P[1] + a * math.sin(th)); e = (P[0] + dx / math.hypot(dx, dz) * d, P[1] + dz / math.hypot(dx, dz) * d); return K, e
def kick(t, t0, amp, decay, freq): tau = t - t0; return amp * math.exp(-decay * tau) * math.sin(freq * tau) if tau > 0 else 0.0
def dip(t, t0, amp, decay): tau = t - t0; return amp * math.exp(-decay * tau) if tau > 0 else 0.0

# ------------------------------------------------------------------ the pose
def pose(V, t):
    S_, P_, TW = 0.9, 2.4, 2.4
    tw = min(t, TW); X = -1.8 + (2 * S_ / P_) * tw
    feet = {}
    for s, o in ((1, 0.0), (-1, 0.5)):
        u = (tw / P_ + o) % 1.0
        if u < 0.5: rel, lift = S_ / 2 - 2 * S_ * u, 0.0
        else: v = (u - 0.5) / 0.5; rel, lift = -S_ / 2 + S_ * sm(v), 0.30 * math.sin(math.pi * v)
        if t >= TW: rel, lift = (S_ / 2, 0.0) if s == 1 else (-S_ / 2, 0.0)
        if s == -1: v = seg(t, 2.55, 3.1); rel -= 0.30 * sm(v); lift += 0.22 * math.sin(math.pi * v)          # rear foot steps back: brace
        if s == 1: v = seg(t, 4.25, TI); rel += 0.38 * sm(v); lift += 0.30 * math.sin(math.pi * v)           # counter-step lands with the hit
        feet[s] = (X + rel, lift)
    sp0, hz0 = V['sp'], V['hz']
    sp = kf(t, [(2.5, sp0), (3.4, sp0 - 12), (4.25, sp0 + 20), (TI, sp0 - 12), (5.5, sp0 + 5)]) + 1.5 * math.sin(2 * math.pi * tw / P_ * 2) * (t < TW)
    hz = kf(t, [(2.5, hz0), (3.4, hz0 - 0.28), (4.3, hz0 + 0.03), (TI, hz0 - 0.16), (5.6, hz0 - 0.08)]) - 0.05 * abs(math.sin(2 * math.pi * tw / P_)) * (t < TW)
    hz -= dip(t, TI, 0.22, 4.0) + sum(dip(t, tb, 0.10, 6.0) for tb in TBS[V['mo']])
    sp -= sum(dip(t, tb, 3.0, 6.0) for tb in TBS[V['mo']])
    sd = (math.cos(R(sp)), math.sin(R(sp)))
    Sx, Sz = X + V['Lt'] * 0.9 * sd[0], hz + V['Lt'] * 0.9 * sd[1]
    F = (0.0, 0.0); mo = V['mo']; TB = TBS[mo]; Ls = V['Ls']; Sx0 = V['Lt'] * 0.9 * math.cos(R(sp0))
    if mo == 'plant':
        gl = Ls - 0.5; phc = 30.0; back = gl * math.cos(R(phc)) - (Sx0 + 1.0); Hx_p = Sx0 + 0.9
        if t < 3.4:                                            # carry and wind-up: the foot drags on the snow
            ph = kf(t, [(2.5, phc), (3.4, phc - 9)]); F = (X - back, 0.0); H = (F[0] + gl * math.cos(R(ph)), F[1] + gl * math.sin(R(ph)))
        elif t < TI:                                           # the twirl: the light foot end goes up behind, over the top and down in front
            ph0 = phc - 9; u = seg(t, 3.4, 4.6); ph = ph0 + (-270 - ph0) * (u ** 2.1)
            H0 = (-back + gl * math.cos(R(ph0)), gl * math.sin(R(ph0))); e = sm(u); top = gl + 0.15
            H = (H0[0] + (Hx_p - H0[0]) * e - 0.9 * math.sin(math.pi * u) * (1 - u), H0[1] + (top - H0[1]) * e)
            if t > 4.6: H = (H[0], top + (gl - 0.55 - top) * (seg(t, 4.6, TI) ** 2))
        else:
            ph = -270 + kick(t, TI, 3.5, 3.5, 24) + sum(kick(t, tb, 1.6, 5.0, 30) for tb in TB)
            F = (Hx_p, -0.55); H = (F[0] + gl * math.cos(R(ph)), F[1] + gl * math.sin(R(ph)))
        wt, wb = 0.80, gl - 1.70; w = wt                       # the weight: distance from the grip toward the foot
        if t >= 5.3:
            w = wt + (wb - wt) * seg(t, 5.3, TB[0]) ** 2
            for tb in TB:
                if t >= tb: w = wb + (wt - wb) * sm(seg(t, tb + 0.3, tb + 1.5)) + (wb - wt) * seg(t, tb + 1.5, tb + 2.0) ** 2
            if t >= TB[-1]: w = wb + (wt - wb) * sm(seg(t, TB[-1] + 0.3, TB[-1] + 1.5))
        wf = gl - w
    else:                                                      # POUND: the tower leans on the back, is thrown over the top, and its heavy head beats the ground
        gl = 0.38 * Ls; Lh = Ls - gl; back = 0.0; wf = Ls - 0.55
        phe = -12.0; He = (Sx0 + 1.5, Lh * math.sin(R(-phe)) + 0.30); Hc = (Sx0 + 0.25, V['hz'] + 0.95); Htop = (Sx0 + 0.5, V['hz'] + V['Lt'] * 0.9 * math.sin(R(sp0)) + 1.5)
        if t < TI:
            ph = kf(t, [(2.5, 112), (3.4, 140)]) + 2.0 * math.sin(2 * math.pi * tw / P_ * 2) * (t < TW)
            H = (kf(t, [(2.5, Hc[0]), (3.4, Hc[0] - 0.45), (4.15, Htop[0]), (TI, He[0])]), kf(t, [(2.5, Hc[1]), (3.4, Hc[1] - 0.25), (4.15, Htop[1]), (TI, He[1])]))
            if t > 3.4: ph = 140 + (phe - 140) * seg(t, 3.4, TI) ** 2.3
            H = (X + H[0], H[1])
        else:
            t0 = max([TI] + [tb for tb in TB if t >= tb]); tau = t - t0
            up = sm(seg(tau, 0.35, 1.5)); dn = seg(tau, 1.5, 2.0) ** 2.3 if t0 < TB[-1] else 0.0; e = up * (1 - dn)
            ph = phe + 74 * e; H = (X + He[0] + (Htop[0] + 0.5 - He[0]) * e, He[1] + (Htop[1] - 0.5 - He[1]) * e)
            sp += -14 + 24 * e; hz += -0.10 + 0.12 * e
        F = (H[0] - gl * math.cos(R(ph)), H[1] - gl * math.sin(R(ph)))
        if t >= 3.4:
            if t < TI: sp += -14 * seg(t, 4.3, TI)
        sd = (math.cos(R(sp)), math.sin(R(sp))); Sx, Sz = X + V['Lt'] * 0.9 * sd[0], hz + V['Lt'] * 0.9 * sd[1]
    swing = kick(t, TI, 0.55, 1.6, 5.0) + sum(kick(t, tb, 0.30, 1.8, 5.0) for tb in TB) + 0.10 * math.sin(2 * math.pi * tw / P_ * 2) * (t < TW) + 0.9 * math.sin(math.pi * seg(t, 3.4, TI))
    return dict(X=X, feet=feet, sp=sp, hz=hz, sd=sd, S=(Sx, Sz), H=H, F=F, ph=ph, wf=wf, gl=gl, swing=swing, back=back, TB=TB, mo=mo)

# ------------------------------------------------------------------ the machine
def build_machine(V, p):
    X, hz, sd = p['X'], p['hz'], p['sd']; nd = (-sd[1], sd[0]); Lt, Wt, Dt, lt, sw = V['Lt'], V['Wt'], V['Dt'], V['lt'], V['sw']
    def B(u, n, y=0.0): return Vector((X + u * sd[0] + n * nd[0], y, hz + u * sd[1] + n * nd[1]))
    # torso: one heavy hull, wider and deeper toward the shoulders; a hump on the back, a drooping hood with no face
    pts = []
    for u, wd, n0, n1 in ((-0.25, Wt * 0.70, -Dt * 0.30, Dt * 0.35), (Lt * 0.55, Wt, -Dt * 0.45, Dt * 0.62), (Lt, Wt * 0.95, -Dt * 0.40, Dt * 0.55), (Lt + 0.25, Wt * 0.6, -Dt * 0.2, Dt * 0.3)):
        pts += [B(u, n, y) for n in (n0, n1) for y in (-wd / 2, wd / 2)]
    hull('dark', pts)
    hull('dark', [B(u, n, y) for u, n, wd in ((Lt * 0.72, -Dt * 0.40, Wt * 0.7), (Lt + 0.55, -Dt * 0.62, Wt * 0.45), (Lt + 0.75, -Dt * 0.1, Wt * 0.4), (Lt + 0.2, Dt * 0.1, Wt * 0.7), (Lt + 0.25, -Dt * 0.95, Wt * 0.3)) for y in (-wd / 2, wd / 2)])
    for i in range(5):                                                       # rags and chains under the belly and the hood
        u = Lt * (0.15 + 0.2 * i); top = B(u, -Dt * 0.42, (i % 3 - 1) * Wt * 0.3); ln = 0.5 + 0.22 * ((i * 7) % 4)
        bar('dark', top, top + Vector((-0.25 * p['swing'] * ln, 0, -ln)), 0.16, 0.03)
    c = B(Lt * 0.5, 0.0)                                                     # the core: fire seen through a slot on each flank
    for s in (-1, 1): cube('fire', c + Vector((0, s * (Wt / 2 + 0.01), 0)), (0.42, 0.04, 0.16), Matrix.Rotation(-R(p['sp']), 3, 'Y'))
    if V['cw']: cube('dark', B(Lt * 0.8, Dt * 0.2, Wt / 2 + 0.3), (0.7, 0.6, 0.8), Matrix.Rotation(-R(p['sp']), 3, 'Y'))       # counterweight on the far shoulder
    # hips: one shaft, a flywheel with its guard on each side (the walk drive)
    cyl('dark', (X, -sw - lt / 2, hz), (X, sw + lt / 2, hz), 0.16)
    for s in (-1, 1): cyl('dark', (X, s * (sw + lt / 2), hz), (X, s * (sw + lt / 2 + 0.12), hz), 0.50 + lt * 0.3, segs=10)
    # legs: thick, knees backward, wide feet
    for s in (-1, 1):
        fx, lift = p['feet'][s]; y = s * sw; ank = (fx - 0.05, 0.22 + lift)
        K, _ = ik2((X, hz), ank, V['th'], V['sh'], -1)
        bar('dark', (X, y, hz), (K[0], y, K[1]), lt, lt * 1.15); bar('dark', (K[0], y, K[1]), (ank[0], y, ank[1]), lt * 0.8, lt * 0.85)
        cyl('dark', (K[0], y - lt * 0.55, K[1]), (K[0], y + lt * 0.55, K[1]), lt * 0.62, segs=8)
        hull('dark', [(fx + a, y + b, lift + cz) for a, cz in ((-0.55, 0.0), (0.75, 0.0), (0.95, 0.16), (-0.45, 0.24), (0.35, 0.30)) for b in (-lt * 0.75, lt * 0.75)])
    # the ONE arm: slew-ring shoulder, high elbow, rotary wrist with a clamp. No hand.
    at = V['at']; ya = -(max(Wt / 2, sw + lt / 2) + at / 2 + 0.06); ys = ya - at / 2 - 0.30
    S, H = p['S'], p['H']; E, H = ik2(S, H, V['L1'], V['L2'], 1)
    cyl('dark', (S[0], -Wt / 2, S[1]), (S[0], ya - at / 2 - 0.05, S[1]), V['shr'], segs=12)                 # shoulder drum: the arm drive
    cyl('steel', (S[0], ya - at / 2 - 0.05, S[1]), (S[0], ya - at / 2 - 0.12, S[1]), V['shr'] * 0.55, segs=8)
    bar('dark', (S[0], ya, S[1]), (E[0], ya, E[1]), at, at * 1.5); bar('dark', (E[0], ya, E[1]), (H[0], ya, H[1]), at * 0.8, at * 1.1)
    cyl('dark', (E[0], ya - at * 0.6, E[1]), (E[0], ya + at * 0.6, E[1]), at * 0.85, segs=10)
    cyl('steel', (H[0], ya + at * 0.4, H[1]), (H[0], ys - 0.25, H[1]), 0.30, segs=10)                       # the rotary wrist
    cyl('steel', (S[0], ya - at * 0.45, S[1] + V['shr'] * 0.8), (E[0], ya - at * 0.45, E[1] + at * 0.9), 0.035, segs=5)
    cyl('steel', (E[0], ya - at * 0.45, E[1] + at * 0.9), (H[0], ya - at * 0.45, H[1] + 0.3), 0.035, segs=5)
    # the censer: hangs from the elbow, swings on every hit
    ln = 1.5; a = p['swing']; cb = Vector((E[0] - ln * math.sin(a), ya + at, E[1] - ln * math.cos(a)))
    cyl('steel', (E[0], ya + at, E[1]), cb, 0.03, segs=5); cube('fire', cb - Vector((0, 0, 0.16)), (0.22, 0.22, 0.26)); hull('dark', [cb + Vector(q) for q in ((-.16, -.16, 0), (.16, -.16, 0), (-.16, .16, 0), (.16, .16, 0), (0, 0, 0.18))])
    hull('dark', [cb + Vector((a_, b_, -0.34)) for a_ in (-.14, .14) for b_ in (-.14, .14)] + [cb + Vector((0, 0, -0.5))])
    # the staff: clamped near its heavy top. d points from the foot to the head.
    ph = R(p['ph']); d = Vector((math.cos(ph), 0, math.sin(ph))); n = Vector((-math.sin(ph), 0, math.cos(ph))); G = Vector((H[0], ys, H[1])); gl = p['gl']; hd = V['head']; Ls = V['Ls']
    foot = G - d * gl; headend = foot + d * Ls; W_ = foot + d * p['wf']
    bar('steel', foot + d * 0.5, headend, 0.30, 0.30)
    cyl('steel', foot + d * 0.55, foot, 0.24, segs=8, r2=0.02)                                               # spike on the light end
    bar('dark', G - d * 0.28, G + d * 0.28, 0.55, 0.55)                                                      # clamp
    bar('dark', W_ - d * 0.45, W_ + d * 0.45, hd, hd)                                                        # the WEIGHT
    if p['mo'] == 'plant':
        bar('dark', foot + d * 1.05, foot + d * 1.55, hd * 0.95, hd * 0.95)                                  # anvil collar
        cb_ = headend - d * 0.18; bar('dark', headend - d * 0.2, headend + d * 0.12, 0.5, 0.5)
    else:
        cb_ = foot + d * (Ls - 1.6); bar('dark', headend - d * 0.12, headend + d * 0.10, hd * 1.15, hd * 1.15)     # striking face
    bar('dark', cb_ - n * 0.85, cb_ + n * 0.85, 0.26, 0.24)                                                  # crossbar: the cross
    for s in (-1, 1):
        tp = cb_ + n * 0.8 * s; bar('steel', tp, tp + Vector((-0.5 * math.sin(a), 0, -0.7)), 0.05, 0.05)
    hit = foot if p['mo'] == 'plant' else headend
    return dict(foot=foot, G=G, hit=hit)

def roller(c, spin, eye_on, toward):
    ball('dark', c, 0.36); Rm = Matrix.Rotation(spin, 3, 'Y')
    g = (1 + 5 ** 0.5) / 2; dirs = [Vector(q).normalized() for q in ((0, 1, g), (0, -1, g), (0, 1, -g), (0, -1, -g), (1, g, 0), (-1, g, 0), (1, -g, 0), (-1, -g, 0), (g, 0, 1), (-g, 0, 1), (g, 0, -1), (-g, 0, -1))]
    dirs += [Vector((a, b, c_)).normalized() for a in (-1, 1) for b in (-1, 1) for c_ in (-1, 1)]
    for dv in dirs: dv = Rm @ dv; cyl('dark', Vector(c) + dv * 0.30, Vector(c) + dv * 0.50, 0.10, segs=4, r2=0.0)
    if eye_on: tv = Vector((toward[0], toward[1], 0.15)).normalized(); ball('eye', Vector(c) + tv * 0.33, 0.11)
def man(x, y):
    cube('man', (x, y, 0.45), (0.28, 0.40, 0.9)); cube('man', (x, y, 1.20), (0.32, 0.52, 0.62)); cube('man', (x - 0.12, y, 1.15), (0.2, 0.4, 0.5)); cube('man', (x, y, 1.66), (0.22, 0.22, 0.26))
def burst(k, c, tau, n, speed, seed, size=0.16):
    rnd = random.Random(seed)
    for i in range(n):
        a = rnd.uniform(0, 2 * math.pi); el = rnd.uniform(0.7, 1.35); sp_ = speed * rnd.uniform(0.45, 1.0); sz = size * rnd.uniform(0.5, 1.5)
        vx, vy, vz = sp_ * math.cos(a) * math.cos(el), sp_ * math.sin(a) * math.cos(el), sp_ * math.sin(el)
        tl = 2 * vz / 9.8; tt = min(tau, tl); z = vz * tt - 4.9 * tt * tt
        cube(k, (c[0] + vx * tt, c[1] + vy * tt, max(z, 0) + sz * 0.3), (sz, sz, sz), Matrix.Rotation(tau * 6 * (i % 3 + 1) * (tau < tl), 3, 'X'))
def wave(c, tau, rmax, h):
    if tau <= 0 or tau > 1.0: return
    r = rmax * (1 - (1 - tau) ** 2); hh = h * (1 - tau) ** 1.5
    for i in range(28):
        a = i * 2 * math.pi / 28; q = (c[0] + r * math.cos(a), c[1] + r * math.sin(a), hh / 2); cube('chunk', q, (0.5, 0.35, hh), Matrix.Rotation(a, 3, 'Z'))

def build(V, t, scale_figs=None):
    for k in MATS: BM[k] = bmesh.new()
    p = pose(V, t); info = build_machine(V, p); ys = info['G'].y
    if scale_figs: scale_figs(p)
    else:
        # groove left by the dragging foot
        TB = p['TB']
        if p['mo'] == 'plant': x1 = min(p['X'], -0.0) - p['back']; bar('groove', (-1.8 - p['back'] - 6, ys, 0.012), (x1 if t < 3.4 else -p['back'], ys, 0.012), 0.34, 0.02)
        man(*PLAYER); roller((-4.2, 2.6, 0.5), 0.3, True, (1, -0.3)); roller((5.6, 3.6, 0.5), 1.1, True, (1, -0.5))
        if t < TI + 0.05 or not hasattr(build, 'fp'): build.fp = (info['hit'].x, ys)
        fp = build.fp
        if t >= TI:
            tau = t - TI; burst('chunk', fp, tau, 34, 8.5, 1, 0.22); wave(fp, tau / 0.8, 7.0, 0.7); cube('groove', (fp[0], fp[1], 0.015), (1.8, 1.8, 0.03))
        for i, tb in enumerate(TB):
            if t < tb: continue
            tau = t - tb; burst('chunk', fp, tau, 16, 6.0, 10 + i, 0.16); wave(fp, tau / 0.7, 5.0, 0.45)
            bc = BURST[i]; burst('chunk', bc, tau, 22, 6.5, 20 + i, 0.18); cube('groove', (bc[0], bc[1], 0.015), (1.3, 1.3, 0.03))
            z = max(0.5, -0.6 + 6.0 * tau - 4.9 * tau * tau); tr = max(0.0, tau - 1.0)
            dx, dy = PLAYER[0] - bc[0], PLAYER[1] - bc[1]; dl = math.hypot(dx, dy); run = min(2.2 * tr, dl - 1.6)
            roller((bc[0] + dx / dl * run, bc[1] + dy / dl * run, z), tau * 5 + run / 0.5, tau > 0.12, (dx, dy))
    for k, o in DYN.items():
        me = bpy.data.meshes.new('m_' + k); BM[k].to_mesh(me); BM[k].free(); old = o.data; o.data = me; me.materials.append(MATS[k]); bpy.data.meshes.remove(old)
    return p, info
def shoot(path, loc, aim, res, lens):
    cam.data.angle = R(lens); cam.location = loc; cam.rotation_mode = 'QUATERNION'; cam.rotation_quaternion = (Vector(aim) - Vector(loc)).to_track_quat('-Z', 'Y')
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = path; bpy.ops.render.render(write_still=True)

if MODE == 'sil':
    for key, V in V_ALL.items():
        for tag, t in (('carry', 1.0), ('plant', 6.6 if V['mo'] == 'plant' else TI + 0.02)):
            def figs(p): man(p['X'] + 3.6, 2.4); roller((p['X'] + 4.8, 3.4, 0.5), 0.4, True, (0.2, -1))
            def figs_f(p): man(p['X'] + 0.5, 3.2); roller((p['X'] + 0.5, 4.5, 0.5), 0.4, True, (1, -0.2))
            p, info = build(V, t, figs); X = p['X']; top = 3.0
            shoot(os.path.join(OUT, 's7_%s_%s_side.png' % (key, tag)), (X + 1.2, -10, 1.7), (X + 1.2, 0, top), (1300, 1000), 76)
            if tag == 'carry': build(V, t, figs_f); shoot(os.path.join(OUT, 's7_%s_%s_front.png' % (key, tag)), (X + 10, 0.8, 1.7), (X, 0.8, top), (1000, 1000), 66)
else:
    V = V_ALL[VAR]; END = ENDS[V['mo']]; TB = TBS[V['mo']]; ang = R(-90 if MODE == 'anim_side' else -42); dist = 13.5
    for f in range(0, int(END * FPS), STEP):
        outp = os.path.join(OUT, 'f%04d.png' % f)
        t = f / FPS; build(V, t)
        shk = sum(kick(t, t0, amp, 6.0, 55) for t0, amp in [(TI, 0.30)] + [(tb, 0.16) for tb in TB]); shk2 = sum(kick(t, t0 - 0.03, amp, 6.0, 43) for t0, amp in [(TI, 0.22)] + [(tb, 0.12) for tb in TB])
        aim = (1.2, 0, 4.3); shoot(outp, (aim[0] + dist * math.cos(ang) + shk2, dist * math.sin(ang), 1.7 + shk), (aim[0] + shk2, 0, aim[2] + shk), (1280, 720), 72)
print('CC7 DONE', MODE, VAR)
