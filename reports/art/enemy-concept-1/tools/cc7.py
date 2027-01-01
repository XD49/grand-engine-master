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
FPS, FOGLEN = 24, (1e5 if sys.argv[sys.argv.index('--') + 1] in ('plates', 'armour') else 60.0)          # fog thinned from our 19 m to 60 m on the near things so the black shape reads
FOG = tuple(((c / 255) ** 2.2) for c in (203, 207, 214))
TI = 4.72                       # the staff hits the ground
TBS = dict(plant=[5.8, 7.8, 9.8], pound=[6.72, 8.72, 10.72])     # blows, 2.0 s apart
ENDS = dict(plant=11.4, pound=12.3)
BURST = [(4.4, -3.0), (-1.6, -3.4), (4.8, 0.8)]      # where a roller comes up at each blow
PLAYER = (6.6, 3.0)

V_ALL = dict(
    A=dict(mo='pound', name='A OX', hz=1.55, th=0.95, sh=0.95, lt=0.50, sw=0.80, Lt=1.7, sp=40, Wt=1.1, Dt=1.0, shr=0.55, L1=1.9, L2=1.7, at=0.42, Ls=5.5, head=0.75, cw=True),
    B=dict(mo='plant', name='B CRANE', hz=2.00, th=1.20, sh=1.15, lt=0.42, sw=0.65, Lt=1.9, sp=58, Wt=0.9, Dt=0.8, shr=0.50, L1=2.3, L2=2.0, at=0.34, Ls=6.5, head=0.60, cw=False),
    C=dict(mo='pound', name='C HUNCHBACK', hz=1.50, th=0.90, sh=0.90, lt=0.55, sw=0.70, Lt=2.1, sp=28, Wt=1.2, Dt=1.25, shr=0.70, L1=2.0, L2=1.6, at=0.50, Ls=5.0, head=0.90, cw=False),
    D=dict(mo='plant', name='D GATE', hz=1.45, th=0.95, sh=0.85, lt=0.60, sw=1.05, Lt=1.4, sp=50, Wt=1.5, Dt=0.9, shr=0.60, L1=2.0, L2=1.8, at=0.45, Ls=6.0, head=0.70, cw=True))
_B = V_ALL['B']          # SHEPHERD-8: the director chose B. Three variants of it: thicker legs, the cross out in front, a cleaner front view.
V_ALL.update(B1=dict(_B, name='B1 THICK CRANE', lt=0.58, ext=1.5, Ls=6.8),
             B2=dict(_B, name='B2 CENTRE ARM', lt=0.60, ext=1.5, Ls=6.8, ctr=True, Wt=0.8, sw=0.75),
             B3=dict(_B, name='B3 HEAVY CRANE', lt=0.66, ext=1.6, Ls=7.2, phc=40.0, Wt=1.1, Dt=1.0, shr=0.62, at=0.42, sw=0.78))
IDS = MODE in ('plates', 'armour'); OFF = set(); FALL = set(); LAB = {}
EXTRA = os.environ.get('EXTRA') == '1'
def PK(k): return k if IDS else dict(plate='dark', plate2='dark', module='dark', core='fire')[k]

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
if IDS: MATS.update(dark=mat('dark', (0.06, 0.06, 0.065)), steel=mat('steel', (0.10, 0.10, 0.11)), plate=mat('plate', (0.30, 0.47, 0.75)), plate2=mat('plate2', (0.85, 0.42, 0.08)), module=mat('module', (0.02, 0.55, 0.42)), core=mat('core', None, emit=(1.0, 0.05, 0.03, 4.0)))
SNOW = mat('snow', (0.80, 0.82, 0.86), rough=1.0)
coll = scene.collection
def static_obj(name, bm, m):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); me.materials.append(m); coll.objects.link(o); return o
bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=300); static_obj('ground', bm, SNOW)
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sun.data.energy = 3.0 if IDS else 1.6; sun.data.angle = R(25); sun.rotation_euler = (R(50), 0, R(35)); coll.objects.link(sun)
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
FALLS = [(-1.2, -1), (0.0, 1), (1.2, -1), (2.4, 1)]           # footfalls of the walk (pose time, which foot)
def pose(V, t):
    S_, P_, TW = 0.9, 2.4, 2.4
    tw = min(t, TW); X = -1.8 + (2 * S_ / P_) * tw
    feet = {}
    for s, o in ((1, 0.0), (-1, 0.5)):
        u = (tw / P_ + o) % 1.0
        if u < 0.5: rel, lift = S_ / 2 - 2 * S_ * u, 0.0
        else: v = (u - 0.5) / 0.5; rel, lift = -S_ / 2 + S_ * (v ** 1.6), 0.42 * math.sin(math.pi * v ** 0.7)          # the foot is hauled up slowly and comes down hard
        if t >= TW: rel, lift = (S_ / 2, 0.0) if s == 1 else (-S_ / 2, 0.0)
        if s == -1: v = seg(t, 2.55, 3.1); rel -= 0.30 * sm(v); lift += 0.22 * math.sin(math.pi * v)          # rear foot steps back: brace
        if s == 1: v = seg(t, 4.25, TI); rel += 0.38 * sm(v); lift += 0.30 * math.sin(math.pi * v)           # counter-step lands with the hit
        feet[s] = (X + rel, lift)
    sp0, hz0 = V['sp'], V['hz']; Xf = X
    if t < TW: X -= 0.13 * math.sin(2 * math.pi * tw / 1.2)                       # the body stalls after each footfall, then heaves on
    if V['mo'] == 'plant': X += kf(t, [(2.5, 0.0), (3.25, -0.32), (4.25, -0.15), (TI, 0.42), (5.8, 0.28)])          # the body pulls back, then is thrown into the swing
    sp = kf(t, [(2.5, sp0), (3.2, sp0 - 16), (3.5, sp0 - 17), (4.2, sp0 + 24), (TI, sp0 - 16), (5.6, sp0 + 5)] if V['mo'] == 'plant' else [(2.5, sp0), (3.4, sp0 - 12), (4.25, sp0 + 20), (TI, sp0 - 12), (5.5, sp0 + 5)]) - 7.0 * (1 - sm(seg(t, 2.2, 2.7))) - sum(dip(t, tf, 5.0, 3.5) for tf, _ in FALLS)
    hz = kf(t, [(2.5, hz0), (3.2, hz0 - 0.32), (3.5, hz0 - 0.34), (4.3, hz0 + 0.05), (TI, hz0 - 0.20), (5.6, hz0 - 0.08)] if V['mo'] == 'plant' else [(2.5, hz0), (3.4, hz0 - 0.28), (4.3, hz0 + 0.03), (TI, hz0 - 0.16), (5.6, hz0 - 0.08)]) - sum(dip(t, tf, 0.20, 3.2) for tf, _ in FALLS)
    hz -= dip(t, TI, 0.34, 3.0) + sum(dip(t, tb, 0.26, 4.0) for tb in TBS[V['mo']])
    sp -= sum(dip(t, tb, 9.0, 4.0) for tb in TBS[V['mo']])
    sd = (math.cos(R(sp)), math.sin(R(sp)))
    Sx, Sz = X + V['Lt'] * 0.9 * sd[0], hz + V['Lt'] * 0.9 * sd[1]
    F = (0.0, 0.0); mo = V['mo']; TB = TBS[mo]; Ls = V['Ls']; Sx0 = V['Lt'] * 0.9 * math.cos(R(sp0))
    if mo == 'plant':
        gl = Ls - V.get('ext', 0.5); phc = V.get('phc', 30.0); back = gl * math.cos(R(phc)) - (Sx0 + 1.0); Hx_p = Sx0 + 0.9
        if t < 3.5:                                            # carry and wind-up: the foot drags on the snow
            ph = kf(t, [(2.5, phc), (3.2, phc - 9)]); F = (Xf - back, 0.0); H = (F[0] + gl * math.cos(R(ph)), F[1] + gl * math.sin(R(ph)))
        elif t < TI:                                           # the twirl: the light foot end goes up behind, over the top and down in front
            ph0 = phc - 9; u = seg(t, 3.5, 4.6); ph = ph0 + (-270 - ph0) * (u ** 2.6)
            H0 = (-back + gl * math.cos(R(ph0)), gl * math.sin(R(ph0))); e = sm(u); top = gl + 0.15
            H = (H0[0] + (Hx_p - H0[0]) * e - 0.9 * math.sin(math.pi * u) * (1 - u), H0[1] + (top - H0[1]) * e)
            if t > 4.6: H = (H[0], top + (gl - 0.80 - top) * (seg(t, 4.6, TI) ** 2))
        else:
            ph = -270 + kick(t, TI, 6.0, 2.6, 20) + sum(kick(t, tb, 3.4, 3.8, 26) for tb in TB)
            F = (Hx_p, -0.80 - sum(0.16 * min(1.0, (t - tb) / 0.06) for tb in TB if t >= tb)); H = (F[0] + gl * math.cos(R(ph)), F[1] + gl * math.sin(R(ph)))
        wt, wb = 0.80, gl - 1.70; w = wt                       # the weight: distance from the grip toward the foot
        if t >= 5.3:
            w = wt + (wb - wt) * seg(t, 5.3, TB[0]) ** 2.6
            for tb in TB:
                if t >= tb: w = wb + (wt - wb) * sm(seg(t, tb + 0.3, tb + 1.5)) + (wb - wt) * seg(t, tb + 1.5, tb + 2.0) ** 2.6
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
    swing = kick(t, TI, 1.0, 1.2, 5.0) + sum(kick(t, tb, 0.75, 1.4, 5.0) for tb in TB) + sum(kick(t, tf, 0.22, 1.5, 5.0) for tf, _ in FALLS) + 0.9 * math.sin(math.pi * seg(t, 3.4, TI))
    return dict(X=X, feet=feet, sp=sp, hz=hz, sd=sd, S=(Sx, Sz), H=H, F=F, ph=ph, wf=wf, gl=gl, swing=swing, back=back, TB=TB, mo=mo, Xf=Xf)

# ------------------------------------------------------------------ the machine
def build_machine(V, p):
    X, hz, sd = p['X'], p['hz'], p['sd']; nd = (-sd[1], sd[0]); Lt, Wt, Dt, lt, sw = V['Lt'], V['Wt'], V['Dt'], V['lt'], V['sw']; ctr = V.get('ctr', False)
    def B(u, n, y=0.0): return Vector((X + u * sd[0] + n * nd[0], y, hz + u * sd[1] + n * nd[1]))
    rotY = Matrix.Rotation(-R(p['sp']), 3, 'Y')
    # torso: a CAGE (pelvis block, shoulder block, a spine, four posts, two ribs) with the core hung inside; body plates close it all round
    def box(k, u0, u1, n0, n1, y0, y1, off=None):
        o = off or Vector((0, 0, 0)); hull(k, [B(u, n, y) + o for u in (u0, u1) for n in (n0, n1) for y in (y0, y1)])
    box('dark', -0.25, 0.17 * Lt, -Dt * 0.34, Dt * 0.40, -Wt * 0.40, Wt * 0.40); box('dark', 0.74 * Lt, Lt + 0.25, -Dt * 0.42, Dt * 0.55, -Wt * 0.47, Wt * 0.47)
    cyl('dark', B(0.0, Dt * 0.30), B(Lt, Dt * 0.30), 0.15, segs=8)
    for n in (-Dt * 0.40, Dt * 0.52):
        for y in (-Wt * 0.44, Wt * 0.44): cyl('steel', B(0.1 * Lt, n, y), B(0.8 * Lt, n, y), 0.055, segs=6)
    for u in (0.31 * Lt, 0.60 * Lt):
        q = [B(u, -Dt * 0.40, -Wt * 0.44), B(u, -Dt * 0.40, Wt * 0.44), B(u, Dt * 0.52, Wt * 0.44), B(u, Dt * 0.52, -Wt * 0.44)]
        for i in range(4): cyl('steel', q[i], q[(i + 1) % 4], 0.045, segs=6)
    c = B(Lt * 0.455, Dt * 0.04); LAB['C'] = c; ball(PK('core'), c, 0.27)      # the core: a 0.54 m ball of fire in a cradle
    cyl('steel', c + Vector((0, -Wt * 0.44, 0)), c + Vector((0, Wt * 0.44, 0)), 0.05, segs=6); cyl('steel', B(Lt * 0.455, Dt * 0.30), c, 0.06, segs=6)
    outF = B(0, -1) - B(0, 0); outB = -outF
    def pbox(nm, u0, u1, n0, n1, y0, y1, out):                               # an armour plate: one cast slab. Falling = cracked in two and dropping away
        LAB[nm] = B((u0 + u1) / 2, (n0 + n1) / 2, (y0 + y1) / 2)
        if nm in OFF: return
        if nm in FALL:
            um = u0 + (u1 - u0) * 0.55
            box(PK('plate'), u0, um - 0.03, n0, n1, y0, y1, out * 0.55 + Vector((0.10, 0, -0.75))); box(PK('plate'), um + 0.03, u1, n0, n1, y0, y1, out * 0.28 + Vector((-0.06, 0, -0.22)))
        else: box(PK('plate'), u0, u1, n0, n1, y0, y1)
    def disc(nm, c0, c1, r, out):
        LAB[nm] = Vector(c1)
        if nm in OFF: return
        o = (out * 0.40 + Vector((0.12, 0, -0.55))) if nm in FALL else Vector((0, 0, 0)); tl = Vector((0, 0, -0.10)) if nm in FALL else Vector((0, 0, 0))
        cyl(PK('plate'), Vector(c0) + o, Vector(c1) + o + tl, r, segs=8)
        if nm in FALL: cube(PK('plate'), Vector(c1) + out * 0.7 + Vector((0.5, 0, -r * 1.2)), (0.28, 0.10, 0.22))
    pbox('2', 0.10 * Lt, 0.80 * Lt, -Dt * 0.60, -Dt * 0.48, -Wt * 0.50, Wt * 0.50, outF)              # body front: the breastplate
    pbox('3', 0.06 * Lt, 0.84 * Lt, Dt * 0.58, Dt * 0.70, -Wt * 0.52, Wt * 0.52, outB)               # body back
    pbox('4', 0.12 * Lt, 0.78 * Lt, -Dt * 0.46, Dt * 0.56, -Wt * 0.50 - 0.12, -Wt * 0.50, Vector((0, -1, 0)))   # flank, arm side
    pbox('5', 0.12 * Lt, 0.78 * Lt, -Dt * 0.46, Dt * 0.56, Wt * 0.50, Wt * 0.50 + 0.12, Vector((0, 1, 0)))     # flank, far side
    LAB['1'] = B(Lt + 0.45, -Dt * 0.5)
    if '1' not in OFF: hull(PK('plate'), [B(u, n, y) for u, n, wd in ((Lt * 0.82, -Dt * 0.50, Wt * 0.8), (Lt + 0.55, -Dt * 0.62, Wt * 0.45), (Lt + 0.75, -Dt * 0.1, Wt * 0.4), (Lt + 0.3, Dt * 0.2, Wt * 0.8), (Lt + 0.25, -Dt * 0.95, Wt * 0.3)) for y in (-wd / 2, wd / 2)])
    for i in range(5):                                                       # rags and chains under the belly
        u = Lt * (0.15 + 0.2 * i); top = B(u, -Dt * 0.62, (i % 3 - 1) * Wt * 0.3); ln = 0.5 + 0.22 * ((i * 7) % 4)
        if '2' not in OFF and '2' not in FALL: bar('dark', top, top + Vector((-0.25 * p['swing'] * ln, 0, -ln)), 0.16, 0.03)
    if V['cw'] and not ctr: cube('dark', B(Lt * 0.8, Dt * 0.2, Wt / 2 + 0.3), (0.7, 0.6, 0.8), rotY)
    # hips: one shaft with a flywheel on each side = the WALK DRIVE; a round guard plate outside each flywheel
    yo = sw + lt / 2
    cyl(PK('module'), (X, -yo, hz), (X, yo, hz), 0.16); LAB['M2'] = Vector((X, -yo - 0.12, hz))
    for s, nm in ((-1, '8'), (1, '7')):
        cyl(PK('module'), (X, s * yo, hz), (X, s * (yo + 0.12), hz), 0.46 + lt * 0.2, segs=12)
        for i in range(4): a_ = i * math.pi / 2 + p['Xf'] / 0.3; cyl('steel', (X + 0.3 * math.cos(a_), s * (yo + 0.12), hz + 0.3 * math.sin(a_)), (X + 0.3 * math.cos(a_), s * (yo + 0.16), hz + 0.3 * math.sin(a_)), 0.08, segs=6)
        disc(nm, (X, s * (yo + 0.20), hz), (X, s * (yo + 0.30), hz), 0.58 + lt * 0.3, Vector((0, s, 0)))
    # legs: thick, knees backward, wide feet
    for s in (-1, 1):
        fx, lift = p['feet'][s]; y = s * sw; ank = (fx - 0.05, 0.22 + lift)
        K, _ = ik2((X, hz), ank, V['th'], V['sh'], -1)
        bar('dark', (X, y, hz), (K[0], y, K[1]), lt, lt * 1.15); bar('dark', (K[0], y, K[1]), (ank[0], y, ank[1]), lt * 0.8, lt * 0.85)
        cyl('dark', (K[0], y - lt * 0.55, K[1]), (K[0], y + lt * 0.55, K[1]), lt * 0.62, segs=8)
        if EXTRA:                                                            # candidate: a thigh plate on the outer face of each leg
            yo_ = y + s * lt * 0.62; a0 = Vector((X, yo_, hz)); a1 = Vector((K[0], yo_, K[1])); bar(PK('plate2'), a0 + (a1 - a0) * 0.28, a0 + (a1 - a0) * 0.95, 0.09, lt * 1.7); LAB['T' if s == -1 else 'T2'] = a0 + (a1 - a0) * 0.6
        hull('dark', [(fx + a, y + b, lift + cz) for a, cz in ((-0.55, 0.0), (0.75, 0.0), (0.95, 0.16), (-0.45, 0.24), (0.35, 0.30)) for b in (-lt * 0.75, lt * 0.75)])
    # the ONE arm: drum shoulder = the ARM DRIVE, high elbow, rotary wrist with a clamp. No hand.
    at = V['at']; S, H = p['S'], p['H']; E, H = ik2(S, H, V['L1'], V['L2'], 1); shr = V['shr']
    if ctr:                                                                  # arm on the centre line; the wrist axle crosses the body, a counterweight on its far end
        ya = 0.0; ys = -(max(Wt / 2, yo) + 0.42)
        cyl(PK('module'), (S[0], -Wt * 0.42, S[1]), (S[0], Wt * 0.42, S[1]), shr, segs=12); LAB['M1'] = Vector((S[0], -Wt * 0.45, S[1]))
        LAB['6'] = Vector((S[0] - 0.1, 0, S[1] + shr * 1.1))
        if '6' not in OFF: hull(PK('plate'), [Vector((S[0] + a_, b_, S[1] + c_)) for a_, c_ in ((-shr * 1.3, -0.1), (-shr * 1.1, shr * 0.95), (shr * 0.2, shr * 1.25), (shr * 0.5, shr * 1.0), (-shr * 0.2, shr * 0.7)) for b_ in (-Wt * 0.5, Wt * 0.5)])
        cyl('steel', (H[0], -ys * 0.8, H[1]), (H[0], ys - 0.25, H[1]), 0.20, segs=10); cyl('dark', (H[0], -ys * 0.55, H[1]), (H[0], -ys * 0.95, H[1]), 0.46, segs=10)
    else:
        ya = -(max(Wt / 2, yo) + at / 2 + 0.06); ys = ya - at / 2 - 0.30
        cyl(PK('module'), (S[0], -Wt / 2, S[1]), (S[0], ya - at / 2 - 0.05, S[1]), shr, segs=12); LAB['M1'] = Vector((S[0], ya - at / 2 - 0.05, S[1]))
        disc('6', (S[0], ya - at / 2 - 0.06, S[1]), (S[0], ya - at / 2 - 0.20, S[1]), shr * 1.35, Vector((0, -1, 0)))
        cyl('steel', (H[0], ya + at * 0.4, H[1]), (H[0], ys - 0.25, H[1]), 0.30, segs=10)                   # the rotary wrist
    bar('dark', (S[0], ya, S[1]), (E[0], ya, E[1]), at, at * 1.5); bar('dark', (E[0], ya, E[1]), (H[0], ya, H[1]), at * 0.8, at * 1.1)
    cyl('dark', (E[0], ya - at * 0.6, E[1]), (E[0], ya + at * 0.6, E[1]), at * 0.85, segs=10)
    if EXTRA:                                                                # candidate: a long guard on the outer face of the upper arm
        a0 = Vector((S[0], ya - at * 0.58, S[1])); a1 = Vector((E[0], ya - at * 0.58, E[1])); bar(PK('plate2'), a0 + (a1 - a0) * 0.30, a0 + (a1 - a0) * 0.88, 0.09, at * 2.3); LAB['A'] = a0 + (a1 - a0) * 0.6
    cyl('steel', (S[0], ya - at * 0.45, S[1] + shr * 0.8), (E[0], ya - at * 0.45, E[1] + at * 0.9), 0.035, segs=5)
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
        if p['mo'] == 'plant': x1 = min(p['Xf'], -0.0) - p['back']; bar('groove', (-1.8 - p['back'] - 8, ys, 0.012), (x1 if t < 3.4 else -p['back'], ys, 0.012), 0.34, 0.02)
        for i, (tf, fs) in enumerate(FALLS):                       # each footfall: a print, snow shoved out, a few clods
            fc = (-1.8 + 0.75 * tf + 0.55, fs * V['sw']); cube('groove', (fc[0] - 2.0, fc[1], 0.013), (1.5, V['lt'] * 1.7, 0.02))
            if t >= tf: tau = t - tf; cube('groove', (fc[0], fc[1], 0.013), (1.5, V['lt'] * 1.7, 0.02)); burst('chunk', fc, tau, 9, 2.6, 60 + i, 0.13); wave(fc, tau / 0.55, 1.7, 0.22)
        man(*PLAYER); roller((-4.2, 2.6, 0.5), 0.3, True, (1, -0.3)); roller((2.2, 5.0, 0.5), 1.1, True, (1, -0.5))
        if t < TI + 0.05 or not hasattr(build, 'fp'): build.fp = (info['hit'].x, ys)
        fp = build.fp
        if t >= TI:
            tau = t - TI; burst('chunk', fp, tau, 80, 11.5, 1, 0.28); burst('chunk', fp, tau, 18, 6.5, 2, 0.6); wave(fp, tau / 0.8, 9.5, 1.2); wave(fp, (tau - 0.1) / 0.9, 5.0, 0.6); cube('groove', (fp[0], fp[1], 0.015), (2.2, 2.2, 0.03))
            for i in range(9): a_ = i * 0.7 + 0.3; ln = (2.0 + (i * 37 % 10) * 0.25) * min(1.0, tau / 0.12); bar('groove', (fp[0], fp[1], 0.02), (fp[0] + ln * math.cos(a_), fp[1] + ln * math.sin(a_), 0.02), 0.14, 0.03)
        for i, tb in enumerate(TB):
            if t < tb: continue
            tau = t - tb; burst('chunk', fp, tau, 50, 9.0, 10 + i, 0.22); burst('chunk', fp, tau, 10, 5.5, 40 + i, 0.5); wave(fp, tau / 0.7, 7.5, 0.9); wave(fp, (tau - 0.08) / 0.8, 4.0, 0.5)
            bc = BURST[i]; burst('chunk', bc, tau, 30, 7.5, 20 + i, 0.20); burst('chunk', bc, tau, 6, 4.5, 30 + i, 0.5); cube('groove', (bc[0], bc[1], 0.015), (1.3, 1.3, 0.03))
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
    for key in (VAR.split(',') if len(argv) > 2 else 'ABCD'):
        V = V_ALL[key]
        for tag, t in (('carry', 1.0), ('plant', 6.6 if V['mo'] == 'plant' else TI + 0.02)):
            def figs(p): man(p['X'] + 3.6, 2.4); roller((p['X'] + 4.8, 3.4, 0.5), 0.4, True, (0.2, -1))
            def figs_f(p): man(p['X'] + 0.5, 3.2); roller((p['X'] + 0.5, 4.5, 0.5), 0.4, True, (1, -0.2))
            p, info = build(V, t, figs); X = p['X']; top = 3.0
            shoot(os.path.join(OUT, 's7_%s_%s_side.png' % (key, tag)), (X + 1.2, -10, 1.7), (X + 1.2, 0, top), (1300, 1000), 76)
            if tag == 'carry': build(V, t, figs_f); shoot(os.path.join(OUT, 's7_%s_%s_front.png' % (key, tag)), (X + 10, 0.8, 1.7), (X, 0.8, top), (1000, 1000), 66)
elif MODE == 'plates':
    import json
    from bpy_extras.object_utils import world_to_camera_view
    V = V_ALL[VAR]; bgn.inputs[0].default_value = (0.78, 0.80, 0.83, 1); ALLP = set('12345678'); PRE = 'p9x' if EXTRA else 'p9'
    for tag, t in (('carry', 1.0), ('plant', 6.6)):
        for nm, off in (('on', set()), ('off', ALLP)):
            OFF.clear(); OFF.update(off)
            for vn, an in (('side', -90), ('front34', -40), ('back34', 150), ('far', 90)):
                if nm == 'off' and vn not in ('side', 'front34'): continue
                p, info = build(V, t, lambda p: man(p['X'] + 3.8, 2.6)); X = p['X']; zc = 2.4 if tag == 'carry' else 3.3; d_ = 9.5 if tag == 'carry' else 11.5
                shoot(os.path.join(OUT, '%s_%s_%s_%s.png' % (PRE, tag, nm, vn)), (X + 0.8 + d_ * math.cos(R(an)), d_ * math.sin(R(an)), 2.2), (X + 0.8, 0, zc), (1300, 1300), 50)
                bpy.context.view_layer.update(); lab = {}
                for k, v in LAB.items(): q = world_to_camera_view(scene, cam, Vector(v)); lab[k] = (q.x * 1300, (1 - q.y) * 1300)
                json.dump(lab, open(os.path.join(OUT, '%s_%s_%s_%s.json' % (PRE, tag, nm, vn)), 'w'))
elif MODE == 'armour':
    import json
    from bpy_extras.object_utils import world_to_camera_view
    V = V_ALL[VAR]; bgn.inputs[0].default_value = (0.78, 0.80, 0.83, 1); ALLP = set('12345678')
    def shot(name, off, fall, an, key, d_, lens=50, res=(1300, 1000), h=None, t=6.6):
        OFF.clear(); OFF.update(off); FALL.clear(); FALL.update(fall)
        p, info = build(V, t, lambda p: man(p['X'] - 2.6, 0.0)); a_ = Vector(LAB[key]) if key in LAB else Vector((p['X'] + 0.7, 0, 3.0))
        if key == 'ALL': a_ = Vector((p['X'] + 0.7, 0, 3.1))
        shoot(os.path.join(OUT, name + '.png'), (a_.x + d_ * math.cos(R(an)), a_.y + d_ * math.sin(R(an)), a_.z if h is None else h), tuple(a_), res, lens)
        bpy.context.view_layer.update(); lab = {}
        for k, v in LAB.items(): q = world_to_camera_view(scene, cam, Vector(v)); lab[k] = (q.x * res[0], (1 - q.y) * res[1])
        json.dump(lab, open(os.path.join(OUT, name + '.json'), 'w'))
    for nm, pid, key, an in (('arm', '6', 'M1', -90), ('hip', '8', 'M2', -90), ('coreF', '2', 'C', -38), ('coreS', '5', 'C', 90)):
        for i, (off, fall) in enumerate(((set(), set()), (set(), {pid}), ({pid}, set()))): shot('a10_%s_%d' % (nm, i), off, fall, an, key, 6.5, h=1.3 if nm == 'coreF' else None)
        shot('a10_%s_sight' % nm, {pid}, set(), an, key, 15.0, lens=45, res=(1280, 720), h=1.6)
    for nm, an in (('side', -90), ('tq', -50), ('far', 90)):
        shot('a10_all_%s_on' % nm, set(), set(), an, 'ALL', 11.5); shot('a10_all_%s_off' % nm, ALLP, set(), an, 'ALL', 11.5)
else:
    V = V_ALL[VAR]; TB = TBS[V['mo']]
    # real time -> pose time: a slow walk of three steps, a long wind-up, the swing at full speed, a short hit stop on the stab and on every blow
    WARP = [(0.0, -1.2), (5.2, 2.5), (6.9, 3.5)]
    for tk, hold in [(TI, 0.17)] + [(tb, 0.10) for tb in TB] + [(TB[-1] + 0.75, 0.0)]:
        r0, p0 = WARP[-1]; WARP += [(r0 + tk - p0, tk), (r0 + tk - p0 + hold, tk + 0.02)]
    def warp(rt):
        for (r0, p0), (r1, p1) in zip(WARP, WARP[1:]):
            if rt <= r1: return p0 + (p1 - p0) * (rt - r0) / (r1 - r0)
        return WARP[-1][1]
    if MODE == 'warp': print('WARP', [(round(r, 2), round(p_, 2)) for r, p_ in WARP]); sys.exit()
    ANG = dict(anim_side=-90, anim_tq=float(os.environ.get('TQ', '-128')))[MODE]; ang = R(ANG); dist = 15.0 if MODE == 'anim_side' else 18.0
    FR = [int(x) for x in os.environ['FR'].split(',')] if os.environ.get('FR') else range(0, int(WARP[-1][0] * FPS), STEP)
    for f in FR:
        outp = os.path.join(OUT, 'f%04d.png' % f)
        t = warp(f / FPS); build(V, t)
        hits = [(TI, 0.75)] + [(tb, 0.50) for tb in TB] + [(tf, 0.09) for tf, _ in FALLS]
        shk = sum(kick(t, t0, amp, 5.0, 55) for t0, amp in hits); shk2 = sum(kick(t, t0 - 0.03, amp * 0.7, 5.0, 43) for t0, amp in hits)
        aim = (0.6, 0, 4.6); shoot(outp, (aim[0] + dist * math.cos(ang) + shk2, dist * math.sin(ang), 1.7 + shk), (aim[0] + shk2, 0, aim[2] + shk), (1280, 720), 72)
print('CC7 DONE', MODE, VAR)
