"""SHEPHERD-4: the CROSS CARRIER as a 3D block model with a first real look (Eevee, headless).
Own work, built from primitives. A concept instrument, NOT the game model.
Run: blender -b -P carrier.py -- <set> <outdir>
  set: look_walk | look_plant | fog_walk | wall_plant | ids_walk | ids_plant
Units are metres. The machine faces +X, Z is up."""
import bpy, bmesh, sys, math, json, random, os
from mathutils import Vector

argv = sys.argv[sys.argv.index('--') + 1:]
SET, OUT = argv[0], argv[1]
POSE = 'plant' if 'plant' in SET else 'walk'
IDS = SET.startswith('ids')
R = math.radians
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene; coll = scene.collection
FOGC = tuple((c / 255) ** 2.2 for c in (203, 207, 214))
FOGLEN = 19.0 if SET in ('fog_walk', 'wall_plant') else 70.0

# ------------------------------------------------------------------ materials
MATS = {}
def mat(name, base=(0.045, 0.048, 0.055), metal=0.85, rough=0.6, rust=0.35, snow=True, emit=None, view=(0.2, 0.2, 0.22)):
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name); m.diffuse_color = (*view, 1); MATS[name] = m
    if IDS: return m
    m.use_nodes = True; nt = m.node_tree; N = nt.nodes; Lk = nt.links.new
    for n in list(N): N.remove(n)
    out = N.new('ShaderNodeOutputMaterial'); mix = N.new('ShaderNodeMixShader'); fogE = N.new('ShaderNodeEmission')
    fogE.inputs['Color'].default_value = (*FOGC, 1); fogE.inputs['Strength'].default_value = 1.0
    cam = N.new('ShaderNodeCameraData'); d1 = N.new('ShaderNodeMath'); d1.operation = 'DIVIDE'; d1.inputs[1].default_value = -FOGLEN
    ex = N.new('ShaderNodeMath'); ex.operation = 'EXPONENT'; sub = N.new('ShaderNodeMath'); sub.operation = 'SUBTRACT'; sub.inputs[0].default_value = 1.0
    Lk(cam.outputs['View Distance'], d1.inputs[0]); Lk(d1.outputs[0], ex.inputs[0]); Lk(ex.outputs[0], sub.inputs[1])
    if emit:
        sh = N.new('ShaderNodeBsdfPrincipled'); sh.inputs['Base Color'].default_value = (*emit[0], 1); sh.inputs['Emission Color'].default_value = (*emit[0], 1); sh.inputs['Emission Strength'].default_value = emit[1]
        half = N.new('ShaderNodeMath'); half.operation = 'MULTIPLY'; half.inputs[1].default_value = 0.45; Lk(sub.outputs[0], half.inputs[0]); fac = half.outputs[0]
    else:
        sh = N.new('ShaderNodeBsdfPrincipled'); tc = N.new('ShaderNodeTexCoord'); fac = sub.outputs[0]
        def noise(scale, detail=6.0):
            n = N.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value = scale; n.inputs['Detail'].default_value = detail; Lk(tc.outputs['Object'], n.inputs['Vector']); return n
        def ramp(src, lo, hi):
            r = N.new('ShaderNodeMapRange'); r.inputs[1].default_value = lo; r.inputs[2].default_value = hi; Lk(src, r.inputs[0]); return r.outputs[0]
        def mixc(f, a, b):
            x = N.new('ShaderNodeMix'); x.data_type = 'RGBA'
            if isinstance(f, float): x.inputs[0].default_value = f
            else: Lk(f, x.inputs[0])
            for i, v in ((6, a), (7, b)):
                if isinstance(v, tuple): x.inputs[i].default_value = (*v, 1)
                else: Lk(v, x.inputs[i])
            return x.outputs[2]
        n1 = noise(3.5); n2 = noise(22.0, 3.0); n3 = noise(9.0)
        col = mixc(ramp(n1.outputs[0], 0.60 - rust * 0.10, 0.76 - rust * 0.10), base, (0.13, 0.05, 0.022) if rust > 0 else base)          # rust patches
        col = mixc(ramp(n2.outputs[0], 0.35, 0.75), col, tuple(c * 0.35 for c in base))                               # soot
        col = mixc(ramp(n3.outputs[0], 0.58, 0.95), col, (0.30, 0.34, 0.40) if metal > 0 else base)                                          # hoar frost film
        if snow:
            geo = N.new('ShaderNodeNewGeometry'); sep = N.new('ShaderNodeSeparateXYZ'); Lk(geo.outputs['Normal'], sep.inputs[0])
            ad = N.new('ShaderNodeMath'); ad.operation = 'ADD'; Lk(sep.outputs['Z'], ad.inputs[0])
            sc = N.new('ShaderNodeMath'); sc.operation = 'MULTIPLY'; sc.inputs[1].default_value = 0.35; Lk(n3.outputs[0], sc.inputs[0]); Lk(sc.outputs[0], ad.inputs[1])
            sf = ramp(ad.outputs[0], 0.42, 0.58); col = mixc(sf, col, (0.80, 0.84, 0.90))
            mm = N.new('ShaderNodeMath'); mm.operation = 'SUBTRACT'; mm.inputs[0].default_value = 1.0; Lk(sf, mm.inputs[1])
            m2 = N.new('ShaderNodeMath'); m2.operation = 'MULTIPLY'; m2.inputs[1].default_value = metal; Lk(mm.outputs[0], m2.inputs[0]); Lk(m2.outputs[0], sh.inputs['Metallic'])
        else: sh.inputs['Metallic'].default_value = metal
        Lk(col, sh.inputs['Base Color']); sh.inputs['Roughness'].default_value = rough
    Lk(fac, mix.inputs[0]); Lk(sh.outputs[0], mix.inputs[1]); Lk(fogE.outputs[0], mix.inputs[2]); Lk(mix.outputs[0], out.inputs['Surface'])
    return m
STEEL = lambda: mat('steel')
PLATE = lambda: mat('plate', base=(0.075, 0.08, 0.09), rust=0.6, view=(0.62, 0.66, 0.72))
DARK = lambda: mat('dark', base=(0.012, 0.012, 0.014), metal=0.3, rough=0.9, rust=0.0, view=(0.05, 0.05, 0.06))
CLOTH = lambda: mat('cloth', base=(0.03, 0.024, 0.02), metal=0.0, rough=1.0, rust=0.2, view=(0.12, 0.1, 0.09))
FIRE = lambda: mat('fire', emit=((1.0, 0.36, 0.05), 14.0), view=(1.0, 0.5, 0.1))
COREM = lambda: mat('corem', emit=((1.0, 0.16, 0.03), 2.2), view=(0.9, 0.1, 0.1))
EYE = lambda: mat('eye', emit=((1.0, 0.20, 0.02), 2.2), view=(1.0, 0.5, 0.1))
SNOWM = lambda: mat('snowm', base=(0.80, 0.84, 0.90), metal=0.0, rough=0.9, rust=0.0, snow=False, view=(0.9, 0.9, 0.92))
GROOVE = lambda: mat('groove', base=(0.50, 0.57, 0.68), metal=0.0, rough=0.9, rust=0.0, snow=False, view=(0.6, 0.65, 0.75))
BARK = lambda: mat('bark', base=(0.035, 0.032, 0.03), metal=0.0, rough=1.0, rust=0.0, view=(0.1, 0.1, 0.1))
MANM = lambda: mat('man', base=(0.10, 0.085, 0.07), metal=0.0, rough=1.0, rust=0.0, view=(0.4, 0.35, 0.3))
COMPM = lambda: mat('comp', view=(0.95, 0.55, 0.1))

# ------------------------------------------------------------------ primitives
def fin(name, bm, m, parent):
    me = bpy.data.meshes.new(name); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); coll.objects.link(o); me.materials.append(m)
    if parent: o.parent = parent
    return o
def empty(name, loc=(0, 0, 0), rot=(0, 0, 0), parent=None):
    o = bpy.data.objects.new(name, None); coll.objects.link(o); o.location = loc; o.rotation_euler = rot
    if parent: o.parent = parent
    return o
def box(name, size, loc, m, rot=(0, 0, 0), parent=None):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, verts=bm.verts, vec=size)
    o = fin(name, bm, m, parent); o.location = loc; o.rotation_euler = rot; return o
def rod(name, a, b, r, m, parent=None, segs=6, r2=None):
    a, b = Vector(a), Vector(b); d = b - a; bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r, radius2=r if r2 is None else r2, depth=d.length)
    o = fin(name, bm, m, parent); o.location = (a + b) / 2; o.rotation_mode = 'QUATERNION'
    o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized()); return o
def sphere(name, r, loc, m, parent=None, sub=1):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=r); o = fin(name, bm, m, parent); o.location = loc; return o
def beam(name, a, b, wy, th, m, parent=None, y=0.0, off=0.0):
    """box from a to b (x,z pairs) in the XZ plane; wy wide in Y, th thick; off = shift along the plane normal"""
    dx, dz = b[0] - a[0], b[1] - a[1]; Lg = math.hypot(dx, dz); ang = math.atan2(dz, dx); nx, nz = -math.sin(ang), math.cos(ang)
    return box(name, (Lg, wy, th), ((a[0] + b[0]) / 2 + nx * off, y, (a[1] + b[1]) / 2 + nz * off), m, rot=(0, -ang, 0), parent=parent)
def hull(name, pts, m, parent=None):
    bm = bmesh.new()
    for p in pts: bm.verts.new(p)
    bmesh.ops.convex_hull(bm, input=bm.verts); return fin(name, bm, m, parent)
def chain(name, top, length, parent, r=0.022):
    return rod(name, top, (top[0], top[1], top[2] - length), r, DARK(), parent, segs=4)
def rag(name, top, w, length, parent, along='y'):
    x, y, z = top; sz = (0.012, w, length) if along == 'y' else (w, 0.012, length)
    return hull(name, [(x - sz[0] / 2, y - sz[1] / 2, z), (x + sz[0] / 2, y + sz[1] / 2, z), (x - sz[0] / 2, y + sz[1] / 2, z), (x + sz[0] / 2, y - sz[1] / 2, z),
                       (x - sz[0] * 0.3, y - sz[1] * 0.3, z - length), (x + sz[0] * 0.3, y + sz[1] * 0.1, z - length * 0.8)], CLOTH(), parent)

# ------------------------------------------------------------------ the cross carrier
def carrier(pose='walk', ham=None):
    root = empty('carrier')
    sa = 42 if pose == 'walk' else 64
    ux, uz = math.cos(R(sa)), math.sin(R(sa)); nx, nz = -uz, ux
    H = (0.0, 1.75); L = 1.6
    def B(k, n=0.0): return (H[0] + ux * k + nx * n, H[1] + uz * k + nz * n)       # a point k along the spine, n off it
    # ---- legs: two iron trestle legs on a wide axle, knees bent backwards, sled feet. Nothing like a man's hips.
    rod('axle', (0, -0.78, 1.75), (0, 0.78, 1.75), 0.085, STEEL(), root, segs=8)
    for s, fx in ((1, 0.55 if pose == 'walk' else 0.40), (-1, -0.45 if pose == 'walk' else -0.55)):
        y = 0.66 * s; tag = 'L' if s > 0 else 'R'
        hip = (0.0, y, 1.75); knee = (-0.42 + fx * 0.45, y, 1.02); ank = (fx + 0.22, y, 0.46); foot = (fx, y, 0.09)
        rod('thigh' + tag, hip, knee, 0.065, STEEL(), root); rod('shin' + tag, knee, ank, 0.055, STEEL(), root); rod('cannon' + tag, ank, foot, 0.05, STEEL(), root)
        rod('kneepin' + tag, (knee[0], y - 0.1, knee[2]), (knee[0], y + 0.1, knee[2]), 0.11, STEEL(), root, segs=8)
        rod('piston' + tag, (0.12, y, 1.62), ((knee[0] + ank[0]) / 2, y, (knee[2] + ank[2]) / 2), 0.03, DARK(), root)
        box('sled' + tag, (0.95, 0.30, 0.06), (fx + 0.12, y, 0.03), STEEL(), parent=root)
        box('sledtoe' + tag, (0.3, 0.30, 0.05), (fx + 0.70, y, 0.10), STEEL(), rot=(0, R(-28), 0), parent=root)
        box('P_hip_' + tag, (0.46, 0.05, 0.52), (-0.04, y + 0.10 * s, 1.62), PLATE(), rot=(0, R(8), 0), parent=root)
        km = ((knee[0] + ank[0]) / 2, (knee[2] + ank[2]) / 2); ang = math.atan2(ank[2] - knee[2], ank[0] - knee[0])
        box('P_shin_' + tag, (0.62, 0.05, 0.20), (km[0], y + 0.08 * s, km[1]), PLATE(), rot=(0, -ang, 0), parent=root)
    # ---- body: a narrow open spine frame, narrower than a man's shoulders, three times as long as it is wide
    beam('keel', B(-0.1, -0.2), B(L, -0.2), 0.26, 0.16, STEEL(), root); beam('spine', B(-0.15, 0.2), B(L + 0.1, 0.2), 0.18, 0.14, STEEL(), root)
    for k in (0.1, 0.55, 1.05, 1.5):
        for s in (-1, 1): rod('rib', (*B(k, -0.2)[:1], s * 0.14, B(k, -0.2)[1]), (B(k, 0.2)[0], s * 0.22, B(k, 0.2)[1]), 0.03, STEEL(), root, segs=4)
    c = B(0.8, 0.0); sphere('core', 0.13, (c[0], 0, c[1]), COREM(), root)
    for i, (k0, k1) in enumerate(((0.0, 0.62), (0.5, 1.14), (1.02, 1.68))):
        beam('P_back_%d' % (i + 1), B(k0, 0.30 + 0.05 * i), B(k1, 0.36 + 0.05 * i), 0.66 - 0.06 * i, 0.045, PLATE(), root)
    for s in (-1, 1):
        beam('P_flank_' + ('L' if s > 0 else 'R'), B(0.32, 0.03), B(1.18, 0.03), 0.045, 0.40, PLATE(), root, y=0.29 * s)
    beam('P_chest_1', B(0.18, -0.31), B(0.82, -0.31), 0.50, 0.045, PLATE(), root); beam('P_chest_2', B(0.90, -0.31), B(1.50, -0.31), 0.44, 0.045, PLATE(), root)
    # ---- hood: a drooping plough wedge with a slot row. No neck, no skull, no eyes.
    S0 = B(L + 0.02, 0.0); tipx, tipz = S0[0] + ux * 0.30 + 0.22, S0[1] + uz * 0.30 - 1.05
    hp = []
    for n_, yw in ((0.34, 0.33), (-0.28, 0.27)):
        p = B(L + 0.02, n_)
        for s in (-1, 1): hp.append((p[0], s * yw, p[1]))
    q = B(L + 0.42, 0.28); hp += [(q[0], 0.2, q[1]), (q[0], -0.2, q[1]), (tipx, 0.04, tipz), (tipx, -0.04, tipz), (tipx - 0.25, 0.14, tipz + 0.25), (tipx - 0.25, -0.14, tipz + 0.25)]
    hull('P_hood', hp, PLATE(), root)
    for i in range(4):
        t = 0.25 + i * 0.15; box('slot', (0.04, 0.02, 0.1), (q[0] + (tipx - q[0]) * t + 0.03, 0.0, q[1] + (tipz - q[1]) * t), DARK(), parent=root)
    # ---- trunnion: the rail is hinged on the back like a crane boom. No arm, no hand.
    T = B(L - 0.5, 0.62)
    for s in (-1, 1): beam('cheek', B(L - 0.8, 0.25), T, 0.05, 0.22, STEEL(), root, y=0.27 * s)
    rod('pivot', (T[0], -0.33, T[1]), (T[0], 0.33, T[1]), 0.07, STEEL(), root, segs=8)
    RL = 5.1
    if pose == 'walk':
        ra = 48; rx, rz = math.cos(R(ra)), math.sin(R(ra)); d = (T[1] - 0.06) / rz; base = (T[0] - rx * d, 0.06)
    else:
        ra = 90; rx, rz = 0.0, 1.0; base = (1.95, 0.0)
        for s in (-1, 1): rod('link', (T[0], 0.27 * s, T[1]), (base[0], 0.17 * s, T[1] + 0.25), 0.045, STEEL(), root)
    qx, qz = -rz, rx
    def Rp(k, n=0.0): return (base[0] + rx * k + qx * n, base[1] + rz * k + qz * n)
    for s in (-1, 1): beam('railbeam', Rp(0.0), Rp(RL), 0.06, 0.08, STEEL(), root, y=0.17 * s)
    k = 0.2; i = 0
    while k < RL - 0.2:
        a, b = Rp(k), Rp(k + 0.3); rod('rung', (a[0], -0.17 if i % 2 else 0.17, a[1]), (b[0], 0.17 if i % 2 else -0.17, b[1]), 0.022, STEEL(), root, segs=4); k += 0.3; i += 1
    sh = Rp(-0.42); rod('shoe', (base[0], 0, base[1]), (sh[0], 0, sh[1]), 0.16, STEEL(), root, segs=6, r2=0.0)
    st = B(0.55, 0.3); se = Rp(2.0 if pose == 'walk' else 1.7); rod('strut', (st[0], 0, st[1]), (se[0], 0, se[1]), 0.05, DARK(), root)
    hk = ham if ham is not None else (0.86 if pose == 'walk' else 0.93); hc = Rp(0.45 + hk * (RL - 1.2), 0.0)
    beam('hammer', Rp(0.45 + hk * (RL - 1.2) - 0.36, 0.0), Rp(0.45 + hk * (RL - 1.2) + 0.30, 0.0), 0.50, 0.40, STEEL(), root)
    hn = Rp(0.45 + hk * (RL - 1.2) - 0.5); rod('hammerface', (hc[0], 0, hc[1]), (hn[0], 0, hn[1]), 0.17, STEEL(), root, segs=6)
    tip = Rp(RL); rod('drum', (tip[0], -0.22, tip[1]), (tip[0], 0.22, tip[1]), 0.2, STEEL(), root, segs=10)
    mo = Rp(RL - 0.1, -0.32); box('hoistmotor', (0.3, 0.3, 0.3), (mo[0], 0, mo[1]), DARK(), rot=(0, -R(ra), 0), parent=root)
    for s in (-1, 1): box('P_guard_' + ('L' if s > 0 else 'R'), (0.62, 0.045, 0.62), (Rp(RL - 0.05, -0.1)[0], 0.27 * s, Rp(RL - 0.05, -0.1)[1]), PLATE(), rot=(0, -R(ra) + R(20), 0), parent=root)
    hm = Rp(0.45 + hk * (RL - 1.2) + 0.3); rod('cable', (tip[0], 0, tip[1]), (hm[0], 0, hm[1]), 0.015, DARK(), root, segs=4)
    # ---- the censer: the only warm light. It hangs from a short jib at the rail tip.
    jb = (tip[0] + 0.62, tip[1] + 0.12); rod('jib', (tip[0], 0, tip[1]), (jb[0], 0, jb[1]), 0.04, STEEL(), root)
    cl = 1.95 if pose == 'walk' else 1.15; cz = jb[1] - cl
    for s in (-1, 1): rod('censerchain', (jb[0], 0, jb[1]), (jb[0], 0.1 * s, cz + 0.3), 0.018, DARK(), root, segs=4)
    sphere('censerfire', 0.12, (jb[0], 0, cz + 0.1), FIRE(), root, sub=2)
    for i in range(6):
        a = math.pi * 2 * i / 6; rod('censerbar', (jb[0] + 0.17 * math.cos(a), 0.17 * math.sin(a), cz + 0.22), (jb[0] + 0.13 * math.cos(a), 0.13 * math.sin(a), cz - 0.06), 0.02, STEEL(), root, segs=4)
    rod('censerlid', (jb[0], 0, cz + 0.22), (jb[0], 0, cz + 0.46), 0.19, STEEL(), root, segs=6, r2=0.02); rod('censerfoot', (jb[0], 0, cz - 0.06), (jb[0], 0, cz - 0.2), 0.14, STEEL(), root, segs=6, r2=0.05)
    if not IDS:
        ld = bpy.data.lights.new('censerlight', 'POINT'); ld.energy = 130; ld.color = (1.0, 0.45, 0.14); ld.shadow_soft_size = 0.3; ld.use_shadow = False
        lo = bpy.data.objects.new('censerlight', ld); coll.objects.link(lo); lo.location = (jb[0], 0, cz + 0.1); lo.parent = root
    # ---- hanging chains and rags: they sway a beat late, and they hold the frost
    for kk, ln, yy in ((1.2, 0.9, 0.17), (2.0, 1.3, -0.17), (2.9, 0.8, 0.17), (3.5, 0.6, -0.17)):
        p = Rp(kk); chain('railchain', (p[0], yy, p[1]), min(ln, p[1] - 0.1), root)
    for kk, ln, yy, w in ((0.25, 0.85, 0.12, 0.2), (0.5, 1.1, -0.1, 0.16), (0.8, 0.7, 0.05, 0.22), (1.1, 0.95, -0.14, 0.15), (1.35, 0.6, 0.1, 0.18)):
        p = B(kk, -0.34); rag('rag', (p[0], yy, p[1]), w, ln, root)
    for yy, ln in ((0.3, 0.7), (-0.3, 1.0)): chain('bodychain', (B(1.5, -0.1)[0], yy, B(1.5, -0.1)[1]), ln, root)
    # ---- components under the plates (built only for the plate pictures)
    comps = {'C_core': (B(0.8), (0.30, 0.30, 0.30)), 'C_coil': (B(0.25, 0.05), (0.26, 0.24, 0.24)), 'C_pump': (B(1.35, 0.08), (0.30, 0.24, 0.24)),
             'C_walkdrive': ((0.0, 1.62), (0.34, 1.10, 0.30)), 'C_hoistmotor': (Rp(RL - 0.1, -0.32), (0.34, 0.34, 0.34)), 'C_catch': (Rp(RL - 0.45, 0.0), (0.24, 0.3, 0.24))}
    for nme, (p, sz) in comps.items():
        o = box(nme, sz, (p[0], 0, p[1]), COMPM(), parent=root); o.hide_render = not IDS
        if IDS: o.display_type = 'SOLID'
    return root, dict(base=base, tip=tip, T=T, censer=(jb[0], cz), pose=pose)

# ------------------------------------------------------------------ roller, man, scene
DIRS = []
for i in range(40):
    z = 1 - 2 * (i + 0.5) / 40; r = math.sqrt(1 - z * z); a = i * 2.39996; DIRS.append(Vector((r * math.cos(a), r * math.sin(a), z)))
def roller(loc, yaw=0.0, eye=1.0):
    root = empty('roller', (loc[0], loc[1], 0.50), (0, 0, yaw))
    sphere('ball', 0.45, (0, 0, 0), STEEL(), root, sub=2)
    for dv in DIRS:
        if dv.x > 0.80: continue
        rod('spike', dv * 0.42, dv * 0.60, 0.085, STEEL(), root, segs=4, r2=0.0)
    rod('port', (0.40, 0, 0), (0.455, 0, 0), 0.17, DARK(), root, segs=6)
    if eye > 0: rod('iris', (0.45, 0, 0), (0.462, 0, 0), 0.03 + 0.10 * eye, EYE(), root, segs=6)
    return root
def man(loc, yaw=0.0):
    root = empty('man', (loc[0], loc[1], 0), (0, 0, yaw))
    for s in (-1, 1): box('leg', (0.16, 0.16, 0.9), (0, 0.11 * s, 0.45), MANM(), parent=root)
    box('torso', (0.28, 0.46, 0.62), (0, 0, 1.2), MANM(), parent=root); box('pack', (0.2, 0.4, 0.5), (-0.24, 0, 1.25), MANM(), parent=root); sphere('head', 0.12, (0, 0, 1.68), MANM(), root)
    return root

rng = random.Random(4)
root, info = carrier(POSE)
if not IDS:
    box('ground', (400, 400, 0.02), (0, 0, -0.01), SNOWM())
    if POSE == 'walk': box('groove', (7.0, 0.34, 0.02), (info['base'][0] - 3.5, 0, 0.004), GROOVE())
    CAMS = {'side': -90, 'front': 0, 'tq': -38, 'flank': 0}
    if SET.startswith('look'): man((1.6, 2.8), R(200))
    if SET in ('fog_walk', 'wall_plant'):
        placed = []
        if SET == 'wall_plant':
            for zc, ys in ((0, (-1.0, 0.0, 1.0)), (0.87, (-0.5, 0.5)), (1.74, (0.0,))):
                for xx in ys:
                    r = roller((0.7 + xx, -2.3), R(-90), eye=rng.choice((1.0, 0.4, 1.0))); r.location.z = 0.5 + zc
        n = 20 if SET == 'fog_walk' else 14
        while len(placed) < n:
            a = rng.uniform(0, 6.283); rr = rng.uniform(2.6, 9.5); p = (rr * math.cos(a) + 0.5, rr * math.sin(a))
            if SET == 'wall_plant' and p[1] < -1.2 and abs(p[0] - 0.7) < 2.2: continue
            if all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > 1.4 for q in placed): placed.append(p); roller(p, rng.uniform(0, 6.283), eye=rng.choice((0, 0, 1.0)))
        k = 0
        while k < 34:
            a = rng.uniform(0, 6.283); rr = rng.uniform(13, 55); p = Vector((rr * math.cos(a), rr * math.sin(a)))
            if any(abs(p.dot(Vector((-math.sin(R(v)), math.cos(R(v)))))) < 2.8 and p.dot(Vector((math.cos(R(v)), math.sin(R(v))))) > 0 for v in CAMS.values()): continue
            rod('trunk', (p.x, p.y, 0), (p.x, p.y, 14), 0.17, BARK(), segs=6, r2=0.09); k += 1
    # world and light: a white overcast day. The fog colour is the sky.
    w = bpy.data.worlds.new('w'); scene.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (*FOGC, 1); bg.inputs[1].default_value = 0.85
    sd = bpy.data.lights.new('sun', 'SUN'); sd.energy = 0.55; sd.angle = R(40); so = bpy.data.objects.new('sun', sd); coll.objects.link(so); so.rotation_euler = (R(50), 0, R(-140))
    cd = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cd); coll.objects.link(cam); scene.camera = cam; cd.angle = R(60); cd.clip_end = 500
    for eng in ('BLENDER_EEVEE_NEXT', 'BLENDER_EEVEE'):
        try: scene.render.engine = eng; break
        except Exception: pass
    try: scene.eevee.taa_render_samples = 24
    except Exception: pass
    scene.view_settings.view_transform = 'Standard'; scene.render.image_settings.file_format = 'PNG'
    def shoot(name, view, dist, res, aim=(0.3, 0, 2.0), eye=1.6):
        a = R(CAMS[view]); cam.location = (aim[0] + dist * math.cos(a), aim[1] + dist * math.sin(a), eye)
        dvec = Vector(aim) - cam.location; cam.rotation_mode = 'QUATERNION'; cam.rotation_quaternion = dvec.to_track_quat('-Z', 'Y')
        scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = os.path.join(OUT, name + '.png'); bpy.ops.render.render(write_still=True)
    if SET == 'look_walk':
        shoot('c4_look_walk_tq', 'tq', 8.5, (1920, 1500), aim=(0.0, 0, 2.0)); shoot('c4_look_walk_side', 'side', 9.0, (1920, 1300), aim=(-0.3, 0, 2.0)); shoot('c4_look_walk_front', 'front', 8.0, (1200, 1300), aim=(0.3, 0, 2.0))
    elif SET == 'look_plant':
        shoot('c4_look_plant_tq', 'tq', 9.5, (1600, 1700), aim=(0.6, 0, 2.7)); shoot('c4_look_plant_front', 'front', 9.5, (1200, 1700), aim=(0.6, 0, 2.7))
    elif SET == 'fog_walk':
        for v in ('side', 'front', 'tq'):
            shoot('c4_fog_walk_%s_10' % v, v, 10.0, (1920, 1400), aim=(0.0, 0, 2.3)); shoot('c4_fog_walk_%s_30' % v, v, 30.0, (1920, 1080), aim=(0.0, 0, 3.0))
    elif SET == 'wall_plant':
        for v in ('side', 'flank'):
            shoot('c4_wall_%s_10' % v, v, 10.0, (1920, 1500), aim=(0.7, 0, 2.8)); shoot('c4_wall_%s_30' % v, v, 30.0, (1920, 1080), aim=(0.7, 0, 3.0))
else:
    # flat plate pictures (Workbench, orthographic) and the measured boxes
    w = bpy.data.worlds.new('w'); scene.world = w
    scene.render.engine = 'BLENDER_WORKBENCH'; sh = scene.display.shading; sh.light = 'FLAT'; sh.color_type = 'MATERIAL'; sh.show_object_outline = True
    scene.render.film_transparent = False; w.color = (0.86, 0.88, 0.90); scene.view_settings.view_transform = 'Standard'
    cd = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cd); coll.objects.link(cam); scene.camera = cam; cd.type = 'ORTHO'; cd.ortho_scale = 8.0
    scene.render.resolution_x = scene.render.resolution_y = 1600
    for name, loc, rot in (('side', (0.0, -30, 2.9), (R(90), 0, 0)), ('front', (30, 0.0, 2.9), (R(90), 0, R(90)))):
        cam.location = loc; cam.rotation_euler = rot
        for o in coll.objects:
            if o.name.startswith('C_'): o.hide_render = True
        scene.render.filepath = os.path.join(OUT, 'c4_ids_%s_%s.png' % (POSE, name)); bpy.ops.render.render(write_still=True)
    bpy.context.view_layer.update(); data = {}; tris = 0; parts = 0
    for o in coll.objects:
        if o.type != 'MESH': continue
        if not o.name.startswith('C_'): tris += sum(len(p.vertices) - 2 for p in o.data.polygons); parts += 1
        if o.name.startswith(('P_', 'C_')) or o.name in ('core', 'hammer', 'censerfire', 'drum'):
            cs = [o.matrix_world @ Vector(c) for c in o.bound_box]
            mn = Vector((min(c.x for c in cs), min(c.y for c in cs), min(c.z for c in cs))); mx = Vector((max(c.x for c in cs), max(c.y for c in cs), max(c.z for c in cs)))
            data[o.name] = dict(cz=round((mn.z + mx.z) / 2, 2), w=round(mx.y - mn.y, 2), h=round(mx.z - mn.z, 2), d=round(mx.x - mn.x, 2), fwd=round((mn.x + mx.x) / 2, 2), side=round((mn.y + mx.y) / 2, 2))
    cs = []
    for o in coll.objects:
        if o.type == 'MESH' and not o.name.startswith('C_'): cs += [o.matrix_world @ Vector(c) for c in o.bound_box]
    data['_all'] = dict(x0=round(min(c.x for c in cs), 2), x1=round(max(c.x for c in cs), 2), y0=round(min(c.y for c in cs), 2), y1=round(max(c.y for c in cs), 2), z1=round(max(c.z for c in cs), 2), tris=tris, parts=parts)
    json.dump(data, open(os.path.join(OUT, 'c4_boxes_%s.json' % POSE), 'w'), indent=1)
print('CARRIER DONE', SET)
