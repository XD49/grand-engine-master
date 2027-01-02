"""SHEPHERD-31: the head weak place as a brain in a glass canister, plain shapes and plain colours, on a COPY of the v14 play model (nothing exported).
  STATE=alive|hit|dead  [FROST=1 frost on every upward face but the glass, and a faint haze]  [HOOD=1 keep the cowl plate]  [CHECK=1 print from which sides the glass shows]
  STATE=alive blender -b <v14 play.blend> -P brain31.py -- <out.blend>
Parts (children of Body): Brain_Glass (0.25 m across, 0.30 tall), Brain (inside), Brain_Cradle (black, on the nose of the head block), Brain_Wires. Bubbles and haze are effects, not model."""
import bpy, bmesh, sys, os, math
from mathutils import Vector, Matrix
OUT = sys.argv[sys.argv.index('--') + 1]; STATE = os.environ.get('STATE', 'alive'); FROST = os.environ.get('FROST') == '1'; sc = bpy.context.scene; O = bpy.data.objects; BD = O['Body']; F0 = 790
sc.frame_set(F0); bpy.context.view_layer.update(); ROT = BD.matrix_world.to_quaternion().to_matrix().to_4x4()
E = lambda k, d: float(os.environ.get(k, d)); C = Vector((0.0, E('CY', -1.87), E('CZ', 3.81))); R = 0.125; H = E('HH', 0.14); ROT = ROT @ Matrix.Rotation(math.radians(E('LEAN', 14.0)), 4, 'X')                                      # world place of the glass middle on frame 790; the glass stands proud of the nose, its axis along the body's up
M = Matrix.Translation(C) @ ROT; TRIS = {}
def mat(name, col, e=0.0, alpha=1.0, rough=0.6):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*col, 1); b.inputs['Emission Color'].default_value = (*col, 1); b.inputs['Emission Strength'].default_value = e
    b.inputs['Alpha'].default_value = alpha; b.inputs['Roughness'].default_value = rough
    if alpha < 1: m.surface_render_method = 'BLENDED'
    return m
def obj(name, bm, m, smooth=False, shadow=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=bm.faces); TRIS[name] = len(bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(m)
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.visible_shadow = shadow; o.parent = BD; o.matrix_parent_inverse = BD.matrix_world.inverted(); return o
def box(bm, lo, hi, T):
    vs = [bm.verts.new(T @ Vector((x, y, z))) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in q])
def ringv(bm, r, z, n, T): return [bm.verts.new(T @ Vector((r * math.cos(i * 2 * math.pi / n), r * math.sin(i * 2 * math.pi / n), z))) for i in range(n)]
def skin(bm, a, b):
    n = len(a)
    for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
def tube(bm, pts, r, n=3):                                                               # a wire: a three-sided tube through the points
    rings = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); u = d.cross(Vector((0.3, 0.2, 1))).normalized(); v = d.cross(u)
        rings.append([bm.verts.new(p + r * (math.cos(k * 2 * math.pi / n) * u + math.sin(k * 2 * math.pi / n) * v)) for k in range(n)])
    for a, b in zip(rings, rings[1:]): skin(bm, a, b)
def sag(a, b, drop, n=4): return [a.lerp(b, i / n) + Vector((0, 0, -drop * math.sin(math.pi * i / n))) for i in range(n + 1)]
# ---- the glass: twelve sides, a low dome on top
GL = {'alive': ((0.40, 0.74, 0.92), 0.95, 0.80), 'hit': ((0.55, 0.86, 1.0), 1.05, 0.88), 'dead': ((0.13, 0.17, 0.20), 0.0, 0.50)}[STATE]
bm = bmesh.new(); n = 12; a = ringv(bm, R, -H, n, M); b = ringv(bm, R, H - 0.04, n, M); c = ringv(bm, R * 0.62, H, n, M); skin(bm, a, b); skin(bm, b, c); bm.faces.new(c); bm.faces.new(a[::-1]); obj('Brain_Glass', bm, mat('M_Brain_Fluid', *GL, rough=0.25), smooth=True)
# ---- the brain: two lobes and a stem, plain
bm = bmesh.new()
for sx in (-1, 1): bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1.0, matrix=M @ Matrix.Translation((sx * 0.036, 0.0, 0.005)) @ Matrix.Diagonal((0.036, 0.082, 0.055, 1)))
bmesh.ops.create_cone(bm, cap_ends=True, segments=5, radius1=0.014, radius2=0.022, depth=0.09, matrix=M @ Matrix.Translation((0, 0.035, -0.07)) @ Matrix.Rotation(math.radians(-20), 4, 'X'))
obj('Brain', bm, mat('M_Brain', (0.50, 0.42, 0.40) if STATE != 'dead' else (0.42, 0.38, 0.37), rough=0.8), smooth=True)
# ---- the cradle: two black hoops, three thin stays, a yoke back into the nose of the head block
bm = bmesh.new()
for z0, z1 in ((-H - 0.035, -H + 0.03), (H - 0.075, H - 0.035)):
    i0 = ringv(bm, R + 0.004, z0, n, M); o0 = ringv(bm, R + 0.032, z0, n, M); i1 = ringv(bm, R + 0.004, z1, n, M); o1 = ringv(bm, R + 0.032, z1, n, M); skin(bm, o0, o1); skin(bm, i1, i0); skin(bm, i0, o0); skin(bm, o1, i1)
bm.faces.new(ringv(bm, R + 0.004, -H - 0.035, n, M)[::-1])
for ang in (40, 140):                                                                    # two stays on the back quarters: the whole front half of the glass is clear
    T = M @ Matrix.Rotation(math.radians(ang), 4, 'Z'); box(bm, (R + 0.006, -0.011, -H), (R + 0.028, 0.011, H - 0.05), T)
box(bm, (-0.07, R, -H - 0.02), (0.07, R + 0.20, -H + 0.05), M); box(bm, (-0.05, R, H - 0.09), (0.05, R + 0.16, H - 0.04), M)
obj('Brain_Cradle', bm, bpy.data.materials['M_Crane_Frame'], shadow=True)
# ---- the wires: out of the top and the base, sagging back into the head; three thin ones inside, down to the brain
W = lambda x, y, z: M @ Vector((x, y, z)); bm = bmesh.new()
for a_, b_, d_ in ((W(0.05, 0.02, H), W(0.16, 0.42, H + 0.10), 0.07), (W(-0.04, 0.03, H), W(-0.19, 0.40, H + 0.02), 0.10), (W(0.0, 0.05, H), W(0.02, 0.46, H + 0.16), 0.05),
                   (W(0.10, 0.06, -H - 0.03), W(0.21, 0.36, -H - 0.12), 0.09), (W(-0.09, 0.05, -H - 0.03), W(-0.23, 0.33, -H - 0.02), 0.12)): tube(bm, sag(a_, b_, d_), 0.011)
obj('Brain_Wires', bm, mat('M_Brain_Wire', (0.015, 0.015, 0.017), rough=0.5), shadow=True)
bm = bmesh.new()
for a_, b_ in ((W(0.05, 0.02, H - 0.01), W(0.04, 0.01, 0.055)), (W(-0.04, 0.03, H - 0.01), W(-0.035, -0.02, 0.055)), (W(0.0, 0.05, H - 0.01), W(0.0, 0.05, 0.04))): tube(bm, [a_, a_.lerp(b_, 0.5) + M.to_3x3() @ Vector((0.012, 0, 0)), b_], 0.004)
obj('Brain_WiresIn', bm, bpy.data.materials['M_Brain_Wire'])
if STATE == 'hit':                                                                       # the answer to a hit: the fluid flashes white, a burst of bubbles goes up (an effect, not model)
    bm = bmesh.new()
    for i, (x, y, z, r) in enumerate(((0.05, -0.08, -0.05, 0.016), (-0.06, -0.07, 0.0, 0.012), (0.02, -0.10, 0.04, 0.02), (-0.03, -0.09, 0.09, 0.013), (0.07, -0.06, 0.08, 0.010), (-0.08, -0.04, -0.09, 0.011), (0.0, -0.105, -0.10, 0.014), (0.085, 0.0, 0.02, 0.012), (-0.09, 0.02, 0.06, 0.015))):
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r, matrix=M @ Matrix.Translation(Vector((x, y, 0)).normalized() * (R + 0.004) + Vector((0, 0, z))))
    obj('FX_Bubbles', bm, mat('M_FX_Bubble', (0.10, 0.36, 0.62), 0.6))
if STATE == 'dead':
    for nme in ('M_Crane_Lens', 'M_Lamp_Lens', 'M_Crane_Core', 'M_Crane_Glow'):
        m = bpy.data.materials.get(nme)
        if m: b = m.node_tree.nodes.get('Principled BSDF'); b.inputs['Emission Strength'].default_value = 0.0; b.inputs['Base Color'].default_value = (0.05, 0.05, 0.055, 1)
if FROST:                                                                                # the machine is cold and dead: frost on every face that looks up, on everything but the glass (the fluid was kept warm)
    for m in bpy.data.materials:
        if not (m.use_nodes and m.node_tree) or m.name.startswith('M_Brain_Fluid') or m.name == 'M_Brain': continue
        b = m.node_tree.nodes.get('Principled BSDF')
        if not b or b.inputs['Base Color'].links: continue
        nt = m.node_tree; N = nt.nodes.new; L = nt.links.new; g = N('ShaderNodeNewGeometry'); s = N('ShaderNodeSeparateXYZ'); nz = N('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value = 9.0; ad = N('ShaderNodeMath'); ad.operation = 'ADD'
        mr = N('ShaderNodeMapRange'); mr.inputs['From Min'].default_value = 0.55; mr.inputs['From Max'].default_value = 0.95; mx = N('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.inputs['A'].default_value = b.inputs['Base Color'].default_value; mx.inputs['B'].default_value = (0.80, 0.84, 0.90, 1)
        L(g.outputs['Normal'], s.inputs[0]); L(s.outputs['Z'], ad.inputs[0]); L(nz.outputs['Fac'], ad.inputs[1]); L(ad.outputs[0], mr.inputs['Value']); L(mr.outputs['Result'], mx.inputs['Factor']); L(mx.outputs['Result'], b.inputs['Base Color'])
    bm = bmesh.new()
    for x, y, z, r in ((0.0, -0.02, H + 0.08, 0.09), (0.03, 0.0, H + 0.17, 0.10), (-0.02, 0.03, H + 0.27, 0.12), (0.02, 0.05, H + 0.38, 0.13), (-0.03, 0.06, H + 0.50, 0.14)): bmesh.ops.create_icosphere(bm, subdivisions=3, radius=r, matrix=M @ Matrix.Translation((x, y, z)))
    obj('FX_Haze', bm, mat('M_FX_Haze', (0.9, 0.93, 0.97), 0.6, 0.035), smooth=True)
if os.environ.get('HOOD') != '1': O['Plate_1_Hood'].hide_render = True; O['Plate_1_Hood'].hide_viewport = True
print('TRIS', {k: v for k, v in TRIS.items() if not k.startswith('FX')}, 'added', sum(v for k, v in TRIS.items() if not k.startswith('FX')))
if os.environ.get('CHECK') == '1':                                                        # from which sides does the glass show? 61 points on the glass, rays from 10 m, every 15 degrees, eye at 1.65 m; and with the cowl on
    bpy.context.view_layer.update(); mine = {'Brain_Glass', 'Brain', 'Brain_WiresIn', 'FX_Bubbles'}
    pts = [M @ Vector((R * math.cos(a), R * math.sin(a), z)) for z in [-H + 0.01 + i * (2 * H - 0.06) / 7 for i in range(8)] for a in [i * math.pi / 6 for i in range(12)]] + [M @ Vector((0, 0, H))]
    M0 = M.copy(); P0 = BD.matrix_world.copy(); ROT0 = ROT.copy()
    for hood, fr in ((False, 790), (True, 790), (False, 486), (False, 444)):
        sc.frame_set(fr); O['Plate_1_Hood'].hide_viewport = not hood; bpy.context.view_layer.update(); D_ = BD.matrix_world @ P0.inverted(); M = D_ @ M0; ROT = D_.to_quaternion().to_matrix().to_4x4() @ ROT0; pts = [M @ (M0.inverted() @ p) for p in pts]; M0 = M.copy(); P0 = BD.matrix_world.copy(); ROT0 = ROT.copy(); dg = bpy.context.evaluated_depsgraph_get(); res = []
        for az in range(0, 360, 15):
            eye = Vector((10 * math.sin(math.radians(az)), -10 * math.cos(math.radians(az)), 1.65)); seen = 0; facing = 0; block = {}
            for p in pts:
                nrm = (p - (M @ Vector((0, 0, (M.inverted() @ p).z)))).normalized() if (M.inverted() @ p).z < H else ROT.to_3x3() @ Vector((0, 0, 1))
                if nrm.dot(eye - p) <= 0: continue
                facing += 1; d = (p - eye); r = sc.ray_cast(dg, eye, d.normalized(), distance=d.length - 0.004)
                while r[0] and r[4].name in mine: r = sc.ray_cast(dg, r[1] + d.normalized() * 0.002, d.normalized(), distance=(p - r[1]).length - 0.006)
                if not r[0]: seen += 1
                else: block[r[4].name] = block.get(r[4].name, 0) + 1
            res.append((az, round(100 * seen / max(facing, 1)), max(block, key=block.get) if block else ''))
        print('SIDES hood %s frame %d (az 0 = front, 90 = the machine\'s left): ' % ('ON' if hood else 'off', fr), res)
    O['Plate_1_Hood'].hide_viewport = os.environ.get('HOOD') != '1'
bpy.ops.wm.save_as_mainfile(filepath=OUT); print('SAVED', OUT)
