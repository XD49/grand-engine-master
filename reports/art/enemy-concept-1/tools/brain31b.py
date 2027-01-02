"""SHEPHERD-31b: the brain canister with real texture and shader (mockup on a COPY of v14, nothing exported). brain31.py with the glass and the brain rebuilt.
Director, 2 Jan: "The brain need better texture and shader. Cant see the brain at all. Maybe it need to be up lighted (baked) like the brain been lighted from under"
  STATE=alive|hit|dead [FROST=1] [HOOD=1] [CHECK=1] [TEX=<dir for the three textures, default beside the out.blend>]   blender -b <v14 play.blend> -P brain31b.py -- <out.blend>
What is new (all children of Body):
  Brain          folded two-lobe brain, small brain behind, stem. Texture brain31b_brain.png (128: folds, already shaded as lit from under) + brain31b_brain_n.png (normal).
                 The up-light is BAKED into the vertex colour: the brain is drawn unlit (texture x vertex colour), so it needs no real-time light and shows in the dark.
  Brain_Fluid    the inside of the far glass wall, faces turned inward, OPAQUE and unlit: bright cold at the base, dark at the top (vertex colour). The brain always has lit fluid behind it.
  Brain_Base     the emissive puck in the cradle base: the light itself.
  Brain_Glass    the front glass, see-through: texture brain31b_glass.png (128, RGBA: frost at the rims, dirt runs, scratches) + a rim that closes toward the edge (fresnel).
The textures are made here from numbers (seeded noise): no outside picture, no AI tool."""
import os
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); L_ = open(os.path.join(HERE, 'brain31.py'), encoding='utf-8').read().split('\n')
assert L_[34].startswith("GL = {'alive'") and L_[35].startswith("bm = bmesh.new(); n = 12") and L_[37].startswith("bm = bmesh.new()") and L_[40].startswith("obj('Brain', bm")
NEW = r'''
n = 12; TEXDIR = os.environ.get('TEX') or os.path.dirname(OUT); TS = 128
# ---------------------------------------------------------------- textures, from numbers
def band(nn, k0, k1, seed, sx=1.0, sy=1.0):
    f = np.fft.fft2(np.random.default_rng(seed).standard_normal((nn, nn))); k = np.fft.fftfreq(nn) * nn; K = np.hypot(*np.meshgrid(k * sx, k * sy)); f[(K < k0) | (K > k1)] = 0; r = np.real(np.fft.ifft2(f)); return r / r.std()
def image(name, rgba):                                                                   # rgba: rows bottom to top, floats 0..1
    im = bpy.data.images.new(name, rgba.shape[1], rgba.shape[0], alpha=True); im.pixels.foreach_set(np.clip(rgba, 0, 1).astype(np.float32).ravel()); im.filepath_raw = os.path.join(TEXDIR, name + '.png'); im.file_format = 'PNG'; im.save(); im.pack(); return im
f = band(TS, 7.0, 11.0, 31); hgt = np.clip(np.abs(f) / 0.75, 0, 1) ** 0.55; hgt = hgt * (0.9 + 0.1 * band(TS, 2, 4, 5))                          # folds: where the noise crosses zero is a groove, so the grooves wander like a maze
dv = np.gradient(hgt, axis=0); du = np.gradient(hgt, axis=1); lit = np.clip(0.62 + 2.6 * dv, 0.25, 1.25)                                     # lit from under: the side of each fold that looks down is bright, the side that looks up is dark
alb = np.stack([0.92 * np.ones_like(hgt), 0.82 + 0.0 * hgt, 0.78 + 0.0 * hgt], -1) * (0.22 + 0.78 * hgt)[..., None]; alb[..., 2] += 0.05 * (1 - hgt)      # pale grey-pink, preserved, no red; grooves dark and a little cold
T_BRAIN = image('brain31b_brain', np.concatenate([alb * lit[..., None], np.ones((TS, TS, 1))], -1))
nx, ny = -du * 3.0, -dv * 3.0; nl = np.sqrt(nx * nx + ny * ny + 1); T_BRAIN_N = image('brain31b_brain_n', np.stack([nx / nl * 0.5 + 0.5, ny / nl * 0.5 + 0.5, 1 / nl * 0.5 + 0.5, np.ones_like(nl)], -1)); T_BRAIN_N.colorspace_settings.name = 'Non-Color'
vv = (np.arange(TS) + 0.5)[:, None] / TS * np.ones((1, TS)); n1 = band(TS, 3, 14, 7); rim = np.maximum(1 - (vv - 0.10) / 0.20, (vv - 0.56) / 0.20); frost = np.clip((rim + 0.34 * n1 - 0.30) * 1.8, 0, 1) * (0.75 + 0.25 * band(TS, 20, 50, 8))       # frost creeps in from the two rims, past the hoops (they cover the glass below 0.11 and from 0.73 to 0.88 of its height)
run = np.clip(band(TS, 3, 9, 11, sx=1.0, sy=9.0) - 0.7, 0, 1) * np.clip(1.25 - vv, 0, 1); dirt = np.clip(run * 0.9 + 0.10 * np.clip(band(TS, 2, 6, 12), 0, 1), 0, 0.6)                                                  # dirt that ran down the glass
scr = np.zeros((TS, TS)); rg = np.random.default_rng(3)
for _ in range(13):
    x0, y0 = rg.uniform(0, TS, 2); a_ = rg.uniform(-0.5, 0.5) + (math.pi / 2 if rg.uniform() < 0.3 else 0); ln = rg.uniform(10, 34)
    for t in np.arange(0, ln, 0.5): scr[int(y0 + t * math.sin(a_)) % TS, int(x0 + t * math.cos(a_)) % TS] = rg.uniform(0.35, 0.7)
ga = np.clip(np.maximum.reduce([frost * 0.92, dirt, scr]), 0, 1); w_f = frost / np.maximum(frost + dirt + 1e-4, 1e-4); gc = np.stack([0.80 * w_f + 0.17 * (1 - w_f), 0.86 * w_f + 0.15 * (1 - w_f), 0.93 * w_f + 0.12 * (1 - w_f)], -1); gc[scr > 0] = (0.75, 0.80, 0.85)
T_GLASS = image('brain31b_glass', np.concatenate([gc, ga[..., None]], -1))
# ---------------------------------------------------------------- materials
COLD = {'alive': (0.10, 0.55, 0.95), 'hit': (0.03, 0.22, 1.0), 'dead': (0.0, 0.0, 0.0)}[STATE]; GLOW = {'alive': 1.0, 'hit': 1.5, 'dead': 0.0}[STATE]
def nmat(name): m = bpy.data.materials.new(name); m.use_nodes = True; return m, m.node_tree.nodes['Principled BSDF'], m.node_tree.nodes.new, m.node_tree.links.new
def m_brain():                                                                           # unlit: texture x baked up-light. Dead: the light is out, the brain is lit by the world, with the normal map
    m, b, N, L = nmat('M_Brain'); t = N('ShaderNodeTexImage'); t.image = T_BRAIN; t.interpolation = 'Closest'; a = N('ShaderNodeAttribute'); a.attribute_name = 'Col'; x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs['Factor'].default_value = 1.0
    L(t.outputs['Color'], x.inputs['A']); L(a.outputs['Color'], x.inputs['B']); L(x.outputs['Result'], b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = {'alive': 1.0, 'hit': 1.5, 'dead': 0.0}[STATE]; b.inputs['Roughness'].default_value = 0.55
    if STATE == 'dead':
        L(t.outputs['Color'], b.inputs['Base Color']); tn = N('ShaderNodeTexImage'); tn.image = T_BRAIN_N; tn.interpolation = 'Closest'; nm = N('ShaderNodeNormalMap'); nm.inputs['Strength'].default_value = 1.5; L(tn.outputs['Color'], nm.inputs['Color']); L(nm.outputs['Normal'], b.inputs['Normal'])
    else: b.inputs['Base Color'].default_value = (0.0, 0.0, 0.0, 1)
    return m
def m_unlit(name, k, dead=(0.02, 0.03, 0.04)):                                            # vertex colour x the cold light colour, unlit
    m, b, N, L = nmat(name); a = N('ShaderNodeAttribute'); a.attribute_name = 'Col'; x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs['Factor'].default_value = 1.0; x.inputs['B'].default_value = (*COLD, 1)
    L(a.outputs['Color'], x.inputs['A']); L(x.outputs['Result'], b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = k * GLOW; b.inputs['Base Color'].default_value = (*(dead if STATE == 'dead' else (0, 0, 0)), 1); b.inputs['Roughness'].default_value = 0.7; m.use_backface_culling = True; return m
def m_glass():                                                                           # see-through: alpha = the dirt and frost texture, or the rim (fresnel), or a little everywhere (the fluid tint)
    m, b, N, L = nmat('M_Brain_Fluid_Glass'); t = N('ShaderNodeTexImage'); t.image = T_GLASS; t.interpolation = 'Closest'; lw = N('ShaderNodeLayerWeight'); lw.inputs['Blend'].default_value = 0.72
    r = N('ShaderNodeMath'); r.operation = 'MULTIPLY'; r.inputs[1].default_value = 0.38; L(lw.outputs['Facing'], r.inputs[0]); mx = N('ShaderNodeMath'); mx.operation = 'MAXIMUM'; L(t.outputs['Alpha'], mx.inputs[0]); L(r.outputs[0], mx.inputs[1])
    ad = N('ShaderNodeMath'); ad.operation = 'ADD'; ad.use_clamp = True; ad.inputs[1].default_value = 0.04 if STATE != 'dead' else 0.16; L(mx.outputs[0], ad.inputs[0]); L(ad.outputs[0], b.inputs['Alpha'])
    c = N('ShaderNodeMix'); c.data_type = 'RGBA'; c.inputs['A'].default_value = (0.10, 0.22, 0.30, 1) if STATE != 'dead' else (0.03, 0.045, 0.055, 1); L(t.outputs['Alpha'], c.inputs['Factor']); L(t.outputs['Color'], c.inputs['B']); L(c.outputs['Result'], b.inputs['Base Color'])
    b.inputs['Roughness'].default_value = 0.18; m.surface_render_method = 'BLENDED'; m.use_backface_culling = True; return m
def obj2(name, bm, m, smooth=False, flip=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if flip: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bmesh.ops.triangulate(bm, faces=bm.faces); TRIS[name] = len(bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(m)
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.visible_shadow = False; o.parent = BD; o.matrix_parent_inverse = BD.matrix_world.inverted(); return o
Mi = M.inverted()
def paint(bm, fn):                                                                       # vertex colour from a function of the place inside the canister and the normal
    bm.normal_update(); cl = bm.loops.layers.color.new('Col')
    for f_ in bm.faces:
        for l in f_.loops: v = fn(Mi @ l.vert.co, (Mi.to_3x3() @ l.vert.normal).normalized()); l[cl] = (v, v, v, 1) if not isinstance(v, tuple) else (*v, 1)
def cyl_uv(bm, z0, z1, rep=1.0, Mi=Mi):                                                         # u around, v up; the seam is mended face by face
    uv = bm.loops.layers.uv.new('UV')
    for f_ in bm.faces:
        us = []
        for l in f_.loops: p = Mi @ l.vert.co; us.append(math.atan2(p.y, p.x) / (2 * math.pi) + 0.5)
        if max(us) - min(us) > 0.5: us = [u + 1 if u < 0.5 else u for u in us]
        for l, u in zip(f_.loops, us): l[uv].uv = (u * rep, ((Mi @ l.vert.co).z - z0) / (z1 - z0))
# ---- the light: a puck in the cradle base. The far wall, seen from inside: lit at the base, dark at the top
ZB = -H + 0.006; bm = bmesh.new(); a = ringv(bm, R * 0.86, ZB, n, M); b = ringv(bm, R * 0.80, ZB + 0.022, n, M); skin(bm, a, b); bm.faces.new(b); paint(bm, lambda p, nr: 1.0); obj2('Brain_Base', bm, m_unlit('M_Brain_Fluid_Base', 3.2, dead=(0.03, 0.035, 0.04)))
bm = bmesh.new(); Ri = R - 0.003; rs = [ringv(bm, Ri, z, n, M) for z in (-H, -H + 0.055, -H + 0.13, H - 0.04)] + [ringv(bm, Ri * 0.62, H - 0.002, n, M)]
for a, b in zip(rs, rs[1:]): skin(bm, a, b)
bm.faces.new(rs[-1]); paint(bm, lambda p, nr: min(1.0, 0.16 + 0.95 * math.exp(-(p.z + H) / 0.085))); obj2('Brain_Fluid', bm, m_unlit('M_Brain_Fluid_Back', 1.7), smooth=True, flip=True)
# ---- the brain: two folded lobes with the long groove between them, the small brain behind and under, the stem. Lit from the puck, baked
# It sits PROFILE-ON to the front (its long side faces the player, its face end to the machine's right): the side view is the shape everyone knows as a brain
MB = M @ Matrix.Translation((0.008, -0.004, 0.026)) @ Matrix.Rotation(math.radians(E('BTURN', 90.0)), 4, 'Z') @ Matrix.Rotation(math.radians(-8), 4, 'X') @ Matrix.Scale(E('BSCALE', 1.12), 4); MBi = MB.inverted(); bm = bmesh.new()
for sx in (-1, 1): bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1.0, matrix=MB @ Matrix.Translation((sx * 0.036, 0.0, 0.0)) @ Matrix.Diagonal((0.040, 0.090, 0.056, 1)))
for v in bm.verts: p = MBi @ v.co; v.co = MB @ (p * (1 + 0.07 * math.sin(41 * p.x + 3) * math.sin(37 * p.y) + 0.05 * math.sin(53 * p.z + 1)) + Vector((0, 0, -0.22 * max(0.0, p.y - 0.01) - 0.10 * max(0.0, -p.y - 0.05))))          # the back drops a little, the front lobe is full
bmesh.ops.create_icosphere(bm, subdivisions=1, radius=1.0, matrix=MB @ Matrix.Translation((0, 0.056, -0.050)) @ Matrix.Diagonal((0.050, 0.034, 0.024, 1)))
bmesh.ops.create_cone(bm, cap_ends=True, segments=5, radius1=0.011, radius2=0.019, depth=0.075, matrix=MB @ Matrix.Translation((0, 0.030, -0.074)) @ Matrix.Rotation(math.radians(-22), 4, 'X'))
bmesh.ops.recalc_face_normals(bm, faces=bm.faces); cyl_uv(bm, -0.115, 0.060, rep=1.0, Mi=MBi); LP_ = Vector((0, 0, ZB + 0.02))
def uplight(p, nr):
    d = LP_ - p; k = max(0.0, nr.dot(d.normalized())) / (1 + (d.length / 0.14) ** 2); side = 0.16 * max(0.0, 0.4 - nr.z); v = min(1.25, 0.05 + side + 3.4 * k); return (0.86 * v, 0.96 * v, 1.0 * v) if STATE != 'dead' else (1.0, 1.0, 1.0)
paint(bm, uplight); obj2('Brain', bm, m_brain(), smooth=True)
# ---- the front glass: twelve sides, a low dome on top, see-through
bm = bmesh.new(); a = ringv(bm, R, -H, n, M); b = ringv(bm, R, H - 0.04, n, M); c = ringv(bm, R * 0.62, H, n, M); skin(bm, a, b); skin(bm, b, c); bm.faces.new(c); bm.faces.new(a[::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); cyl_uv(bm, -H, H, rep=2.0); obj2('Brain_Glass', bm, m_glass(), smooth=True)
'''.split('\n')
src = '\n'.join(L_[:4] + ['import numpy as np'] + L_[4:34] + NEW + L_[41:])
src = src.replace("(0.10, 0.36, 0.62), 0.6))", "(0.25, 0.60, 1.0), 1.4))")          # the hit bubbles: cold blue, lit
__file__ = os.path.join(HERE, 'brain31.py'); exec(compile(src, 'brain31b.py', 'exec'))
