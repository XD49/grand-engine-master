# UI-VEH-2: a firebox on the vehicle that shows the engine's heat and fuel, seen from the game's riding camera. Reads Art's hulls and body, changes nothing in them.
# blender -b ArtSource/Vehicles/VEH1/s0_v01/VEH1_s0_v01.blend -P ui_veh_2_render.py -- <out folder> [only these names]
import sys, os, math, json, random
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
SRC = ROOT + '/ArtSource/Vehicles/VEH1/s0_v01/render_veh1.py'
ONLY = sys.argv[sys.argv.index('--') + 2:]
g = dict(__file__=SRC, __name__='veh')
exec(compile(open(SRC, encoding='utf8').read().split('\nR = {}; info')[0], SRC, 'exec'), g)      # Art's own axes and seated body
bpy, V, M, T, rider, sc, D, OUT = (g[k] for k in ('bpy', 'V', 'M', 'T', 'rider', 'sc', 'D', 'OUT'))
radians = math.radians
sc.render.engine = 'BLENDER_EEVEE'
sc.eevee.use_raytracing = True
sc.eevee.taa_render_samples = 40
sc.view_settings.view_transform = 'Standard'
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
FOG = {'day': (.60, .64, .69), 'night': (.010, .013, .019)}
MATS = []


def mat(n, col, rough=.8, metal=0., dirt=0., rust=1., glow=0., gcol=(1, .27, .03), fog=True, snow=0.):
    m = bpy.data.materials.new(n)
    m.use_nodes = True
    t = m.node_tree
    b = t.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*col, 1)
    b.inputs['Roughness'].default_value = rough
    b.inputs['Metallic'].default_value = metal
    c = None
    if dirt:
        co = t.nodes.new('ShaderNodeTexCoord')
        z = t.nodes.new('ShaderNodeTexNoise')
        z.inputs['Scale'].default_value = 7
        z.inputs['Detail'].default_value = 9
        z.inputs['Roughness'].default_value = .68
        r = t.nodes.new('ShaderNodeValToRGB')
        e = r.color_ramp.elements
        e[0].position, e[1].position = .36, .66
        e[0].color = (*[q * .45 for q in col], 1)
        e[1].color = (*[q * 1.25 for q in col], 1)
        k = r.color_ramp.elements.new(.60)
        k.color = (col[0] * (1 + .7 * rust), col[1], col[2] * (1 - .38 * rust), 1)                                 # a little rust
        t.links.new(co.outputs['Object'], z.inputs['Vector'])
        t.links.new(z.outputs[0], r.inputs[0])
        c = r.outputs[0]
        if snow:                                                                                 # snow lies on what looks up
            ge = t.nodes.new('ShaderNodeNewGeometry')
            s = t.nodes.new('ShaderNodeSeparateXYZ')
            t.links.new(ge.outputs['Normal'], s.inputs[0])
            a = t.nodes.new('ShaderNodeMath')
            a.operation = 'MULTIPLY_ADD'
            a.inputs[1].default_value = 3.2 * min(snow, 1)
            t.links.new(s.outputs[2], a.inputs[0])
            w = t.nodes.new('ShaderNodeMath')
            w.operation = 'MULTIPLY_ADD'
            w.inputs[1].default_value = 4.
            w.inputs[2].default_value = -4.6
            t.links.new(z.outputs[0], w.inputs[0])
            t.links.new(w.outputs[0], a.inputs[2])
            a.use_clamp = True
            x = t.nodes.new('ShaderNodeMix')
            x.data_type = 'RGBA'
            x.inputs[7].default_value = (.62, .66, .70, 1)
            t.links.new(a.outputs[0], x.inputs[0])
            t.links.new(c, x.inputs[6])
            c = x.outputs[2]
        t.links.new(c, b.inputs['Base Color'])
    if glow:
        b.inputs['Emission Color'].default_value = (*gcol, 1)
        b.inputs['Emission Strength'].default_value = glow
    if fog:                                                                                      # plain distance fog, so there is no hard horizon
        out = t.nodes['Material Output']
        cd = t.nodes.new('ShaderNodeCameraData')
        f = t.nodes.new('ShaderNodeMapRange')
        f.inputs[1].default_value, f.inputs[2].default_value = 12, 95
        e = t.nodes.new('ShaderNodeEmission')
        x = t.nodes.new('ShaderNodeMixShader')
        t.links.new(cd.outputs['View Distance'], f.inputs[0])
        t.links.new(f.outputs[0], x.inputs[0])
        t.links.new(b.outputs[0], x.inputs[1])
        t.links.new(e.outputs[0], x.inputs[2])
        t.links.new(x.outputs[0], out.inputs[0])
        MATS.append(e)
    return m


HULL = mat('m_hull', (.115, .122, .130), .62, .5, 1, snow=1)
RUN = mat('m_run', (.030, .031, .034), .85, 0, 1, snow=.5)
IRON = mat('m_iron', (.050, .050, .053), .55, .7, 1)
DARK = mat('m_dark', (.006, .006, .007), .9)
COAT = mat('m_coat', (.085, .088, .092), .95, 0, 1, 0)
WOOD = mat('m_wood', (.115, .088, .066), .95, 0, 1, 0, snow=.6)
CUT = mat('m_cut', (.36, .28, .19), .9, 0, 1, 0)
SNOW = mat('m_snow', (.70, .73, .77), .95)
for o in D:
    if o.type == 'MESH':
        for s in o.material_slots:
            if s.material:
                s.material = {'VEH_Hull': HULL, 'VEH_Run': RUN}.get(s.material.name.split('.')[0], s.material)
g['bpy'].data.materials['rider'].node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.085, .088, .092, 1)
if 'VEH_Glass' in bpy.data.materials:
    bpy.data.materials['VEH_Glass'].surface_render_method = 'BLENDED'


# ---------------------------------------------------------------- ground: snow with the track he leaves
def ground(w):
    import numpy as np
    nx, nz = 240, 340
    xs = np.concatenate([np.linspace(-90, -4, 60, endpoint=False), np.linspace(-4, 4, nx - 120), np.linspace(4, 90, 60)])
    zs = np.concatenate([np.linspace(-14, 14, nz - 60, endpoint=False), np.linspace(14, 140, 60)])
    X, Z = np.meshgrid(xs, zs)
    r = np.random.default_rng(5)
    Y = np.zeros_like(X)
    for k in range(26):
        a, q = r.uniform(0, 6.3), r.uniform(.12, 1.7)
        Y += .012 / q ** .8 * np.sin(q * (X * np.cos(a) + Z * np.sin(a)) + r.uniform(0, 6.3))
    near = np.exp(-(X / 1.4) ** 2)
    Y = Y * (1 - .8 * near) + np.clip(np.abs(X) - 9, 0, 80) ** 1.35 * .035
    back = 1 / (1 + np.exp((Z + w['z']) * 8))
    for x, hw, dp in w['ruts']:
        d = np.abs(X - x)
        Y -= dp * back / (1 + np.exp((d - hw) * 30))
        Y += dp * .28 * back * np.exp(-((d - hw - .07) / .06) ** 2)
    vs = [T((float(a), float(b), float(c))) for a, b, c in zip(X.ravel(), Y.ravel(), Z.ravel())]
    n = len(xs)
    fs = [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(len(zs) - 1) for j in range(n - 1)]
    me = bpy.data.meshes.new('ground')
    me.from_pydata(vs, [], fs)
    me.materials.append(SNOW)
    me.polygons.foreach_set('use_smooth', [True] * len(fs))
    o = D.new('ground', me)
    sc.collection.objects.link(o)
    return o


def box(x0, x1, y0, y1, z0, z1, m, bev=.008, tilt=0., piv=None):
    p = [T((x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
    me = bpy.data.meshes.new('b')
    me.from_pydata(p, [], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)])
    me.materials.append(m)
    o = D.new('b', me)
    sc.collection.objects.link(o)
    if tilt:
        q = T(piv)
        o.matrix_world = M.Translation(q) @ M.Rotation(tilt, 4, 'X') @ M.Translation(-q)
    if bev:
        k = o.modifiers.new('b', 'BEVEL')
        k.width = bev
        k.segments = 2
    NEW.append(o)
    return o


def rod(p, q, r, m, n=16):
    p, q = T(p), T(q)
    bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=(q - p).length, vertices=n, location=(p + q) / 2, rotation=(q - p).to_track_quat('Z', 'Y').to_euler())
    o = bpy.context.object
    o.data.materials.append(m)
    NEW.append(o)
    return o


NEW = []
GLOWS = {}


def glow(h, red=False):
    """how hot: 0 = black, 1 = running. Amber means heat"""
    k = round(h, 2)
    if k not in GLOWS:
        GLOWS[k] = DARK if k <= 0 else mat(f'm_glow{k}', (.05, .02, .01), .8, glow=(.30 + 1.0 * k), gcol=(1, .06 + .24 * k, .006 + .030 * k), fog=False)
    return GLOWS[k]


def light(p, e, r=.12, aim=None):
    l = D.new('fl', bpy.data.lights.new('fl', 'POINT'))
    l.data.energy, l.data.color, l.data.shadow_soft_size = e, (1, .42, .12), r
    l.location = T(p)
    sc.collection.objects.link(l)
    NEW.append(l)


def firebox(w, lit, heat, look='slots', open_=False, night=False):
    """the box at the tail: plate with five slots (as on the home heater) or a ring (as on his back). The plate is the door."""
    x, y0, y1, z, s = w['box']                                   # half width, bottom, top, the hull's back, size of the marks
    d = .16 * s
    box(-x, x, y0, y1, z - d, z, IRON)
    tl = -radians(16)
    pv = (0, y0, z - d)
    H = (y1 - y0)
    def pl(a, b, c, e, f, h, m, bv=.004):
        return box(a, b, y0 + c, y0 + e, z - d - h, z - d - f, m, bv, tl, pv)
    if open_:
        q = box(-x * .92, x * .92, y0 + H * .10, y0 + H * .92, z - d - .004, z - d + .002, glow(max(heat, .55)), 0)
        for i in range(3):                                       # what burns inside
            rod((-x * .7 + .03 * i, y0 + H * (.22 + .13 * i), z - d - .012), (x * .7 - .05 * i, y0 + H * (.28 + .12 * i), z - d - .012), .028 * s, DARK if i % 2 else WOOD, 8)
        a = radians(104)                                         # the door hangs open to the left
        hx = -x
        door = box(-x, x, y0 + .01, y1 - .01, z - d - .03, z - d, IRON, .006)
        q = T((hx, 0, z - d))
        door.matrix_world = M.Translation(q) @ M.Rotation(-a, 4, 'Z') @ M.Translation(-q)
        light((0, y0 + H * .5, z - d - .25), 9 * s, .15)
        return
    pl(-x * 1.03, x * 1.03, .0, H * 1.04, 0, .030, IRON, .006)
    for a in (-1, 1):
        for b in (.08, .95):
            pl(a * x * .88 - .011, a * x * .88 + .011, H * b - .011, H * b + .011, .028, .040, HULL, .004)
    pl(x * .90, x * 1.12, H * .42, H * .58, .02, .055, HULL, .004)   # handle
    if look == 'slots':
        n, w2 = 5, x * .70
        p = H * .80 / n
        for i in range(n):
            y = H * .12 + p * (i + .5)
            pl(-w2 - .012, w2 + .012, y - p * .36, y + p * .36, .026, .034, DARK, 0)
            pl(-w2, w2, y - p * .27, y + p * .27, .030, .038, glow(heat) if i < lit else DARK, .003)
            pl(-w2 - .02, w2 + .02, y + p * .34, y + p * .46, .028, .058, IRON, .003)
    else:
        n, r0, r1 = 12, H * .24, H * .42
        m0 = M.Translation(T(pv)) @ M.Rotation(tl, 4, 'X') @ M.Translation(-T(pv))
        for i in range(n):
            a0, a1 = [math.pi / 2 - 2 * math.pi * (i + q) / n for q in (.10, .90)]
            ps = []
            for a, r in ((a0, r0), (a0, r1), ((a0 + a1) / 2, r1 * 1.01), (a1, r1), (a1, r0)):
                ps.append(T((r * math.cos(a), y0 + H * .52 + r * math.sin(a), z - d - .036)))
            me = bpy.data.meshes.new('seg')
            me.from_pydata(ps, [], [(0, 1, 2, 3, 4)])
            me.materials.append(glow(heat) if i < round(lit * n / 5) else DARK)
            o = D.new('seg', me)
            sc.collection.objects.link(o)
            o.matrix_world = m0
            NEW.append(o)
    if lit and heat > 0:
        light((0, y0 + H * .45, z - d - .22), (.40 if night else .30) * lit * heat * s * s, .16)


def pack(z, y, warm, lean=0):
    """his heater: a small pack of mine with the ring of twelve on it"""
    box(-.15, .15, y - .20, y + .20, z - .16, z, COAT, .02)
    rod((0, y, z - .16), (0, y, z - .172), .105, IRON, 24)
    for i in range(12):
        a0, a1 = [math.pi / 2 - 2 * math.pi * (i + q) / 12 for q in (.10, .90)]
        me = bpy.data.meshes.new('seg')
        me.from_pydata([T((r * math.cos(a), y + r * math.sin(a), z - .176)) for a, r in ((a0, .055), (a0, .092), (a1, .092), (a1, .055))], [], [(0, 1, 2, 3)])
        me.materials.append(glow(.85) if i < warm else DARK)
        o = D.new('seg', me)
        sc.collection.objects.link(o)
        NEW.append(o)


def logs(n, y, z, x=.40, r=.075):
    for i in range(n):
        q = z + (i % 2) * r * 2.05
        h = y + r + (i // 2) * r * 1.95
        rod((-x, h, q), (x, h + .01, q), r, WOOD)
        for a in (-1, 1):
            rod((a * x, h, q), (a * (x + .004), h, q), r * .86, CUT)


def smoke(p, d, k, night):
    """soft pale puffs from the pipe, low and to the side: behind him is the camera"""
    random.seed(4)
    m = bpy.data.materials.new('sm')
    m.use_nodes = True
    m.surface_render_method = 'BLENDED'
    t = m.node_tree
    t.nodes.remove(t.nodes['Principled BSDF'])
    co = t.nodes.new('ShaderNodeTexCoord')
    gr = t.nodes.new('ShaderNodeTexGradient')
    gr.gradient_type = 'SPHERICAL'
    nz = t.nodes.new('ShaderNodeTexNoise')
    nz.inputs['Scale'].default_value = 2.2
    nz.inputs['Detail'].default_value = 6
    mu = t.nodes.new('ShaderNodeMath')
    mu.operation = 'MULTIPLY'
    m2 = t.nodes.new('ShaderNodeMath')
    m2.operation = 'MULTIPLY'
    oi = t.nodes.new('ShaderNodeObjectInfo')
    em = t.nodes.new('ShaderNodeEmission')
    em.inputs[0].default_value = (.055, .058, .064, 1) if night else (.50, .52, .55, 1)
    tr = t.nodes.new('ShaderNodeBsdfTransparent')
    mx = t.nodes.new('ShaderNodeMixShader')
    L = t.links.new
    L(co.outputs['Object'], gr.inputs[0])
    L(co.outputs['Object'], nz.inputs[0])
    L(gr.outputs[1], mu.inputs[0])
    L(nz.outputs[0], mu.inputs[1])
    L(mu.outputs[0], m2.inputs[0])
    L(oi.outputs['Alpha'], m2.inputs[1])
    L(m2.outputs[0], mx.inputs[0])
    L(tr.outputs[0], mx.inputs[1])
    L(em.outputs[0], mx.inputs[2])
    L(mx.outputs[0], t.nodes['Material Output'].inputs[0])
    for i in range(9):
        q = i / 8
        c = [p[j] + d[j] * q + random.uniform(-.04, .04) * q for j in range(3)]
        bpy.ops.mesh.primitive_plane_add(size=2, location=T(c))
        o = bpy.context.object
        o.data.materials.append(m)
        o.scale = [.07 + .30 * q] * 3
        o.rotation_euler = CAM.rotation_euler
        o.color = (1, 1, 1, k * (1 - .82 * q))
        o.visible_shadow = False
        NEW.append(o)


# ---------------------------------------------------------------- the places
W = {'Sled': dict(box=(.25, .32, .64, -1.38, 1.), z=1.3, ruts=[(0, .20, .07), (-.468, .09, .045), (.468, .09, .045)], back=5.5, up=2.),
     'Crawler': dict(box=(.46, .50, 1.06, -2.12, 1.7), z=2.1, ruts=[(-.938, .30, .10), (.938, .30, .10)], back=8., up=3.)}
CAM = D.new('cam', bpy.data.cameras.new('cam'))
sc.collection.objects.link(CAM)
sc.camera = CAM
CAM.data.sensor_fit = 'VERTICAL'
sun = D.new('sun', bpy.data.lights.new('sun', 'SUN'))
sc.collection.objects.link(sun)
sun.rotation_euler = (radians(52), 0, radians(-28))
sun.data.angle = .2
wd = bpy.data.worlds.new('w')
sc.world = wd
wd.use_nodes = True
GR = {n: ground(W[n]) for n in W}


def cam(frm, to, fov):
    f, t = T(frm), T(to)
    CAM.location = f
    CAM.rotation_euler = (t - f).to_track_quat('-Z', 'Y').to_euler()
    CAM.data.angle = radians(fov)


def shot(name, n='Sled', lit=4, heat=1., look='slots', night=False, ride=True, tow=False, rack=3, door=False, view='ride', sm=.35, hot=8, two=False):
    if ONLY and name not in ONLY:
        return
    global NEW
    w = W[n]
    for o in D:
        if o.type == 'MESH' and o.name.split('_')[0] in ('Sled', 'Crawler', 'Truck'):
            o.hide_render = o.name.split('_')[0] != n
    for k, o in GR.items():
        o.hide_render = k != n
    fog = FOG['night' if night else 'day']
    for e in MATS:
        e.inputs[0].default_value = (*fog, 1)
    b = wd.node_tree.nodes['Background']
    b.inputs[0].default_value = (*fog, 1)
    b.inputs[1].default_value = 1.
    sun.data.energy = .10 if night else 1.7
    sun.data.color = (.55, .7, 1) if night else (1, .97, .93)
    people = []
    seat = (0, .76, -.336)
    if ride and n == 'Sled':
        people += rider(seat, 'straddle', (.36, 1.02, .05), (.37, .335, -.02), 14)[0]
        pack(-.60, 1.24, hot)
    if two:
        people += rider((0, .80, -.86), 'straddle', (.17, .98, -.58), (.37, .335, -.60), 6)[0]
    if ride and n == 'Crawler':
        people += rider((0, .95, .552), 'sit', (.15, 1.30, 1.0), (.12, .50, 1.05), 4)[0]
    if n == 'Sled':
        logs(rack, .67, -1.305, .40, .059)
        px = (.33, .50, -1.30)
        rod((.25, .47, -1.20), px, .028, IRON)
        rod(px, (.38, .50, -1.50), .030, IRON)
    else:
        logs(rack, 1.36, -2.0, .55, .10)
        px = (.70, 1.0, -2.2)
        rod((.62, .9, -2.0), (.70, 1.0, -2.36), .045, IRON)
    firebox(w, lit, heat, look, door, night)
    if tow:                                                      # a plain sledge of mine behind the hitch, loaded
        for a in (-1, 1):
            box(a * .36 - .03, a * .36 + .03, 0, .07, -4.0, -2.35, WOOD, .01)
        box(-.42, .42, .20, .24, -3.95, -2.45, WOOD, .01)
        for a in (-1, 1):
            for z in (-3.8, -2.6):
                box(a * .36 - .025, a * .36 + .025, .06, .21, z - .03, z + .03, WOOD, .005)
            rod((a * .34, .10, -2.4), (0, .30, -1.45), .02, WOOD)
        logs(4, .24, -3.55, .42, .11)
        logs(4, .24, -2.95, .42, .11)
    if view == 'ride':
        bk = w['back'] + (1.5 if tow else 0)
        cam((0, w['up'], -bk), (0, w['up'] - .142 * 10, -bk + 10), 74)
    elif view == 'stand':
        new = rider((0, .84, -2.30), 'sit', (.20, .93, -1.92), (.11, 0, -2.22), 16)[0]
        for o in new:
            if o.type == 'ARMATURE':
                o.location.x += .46
        people += new
        if door:
            rod((-.80, .95, -1.90), (-.12, .95, -1.90), .062, WOOD)
            for q in (-.80, -.12):
                rod((q - .002, .95, -1.90), (q + .002, .95, -1.90), .054, CUT)
        cam((.38, 1.9, -4.3), (-.10, .85, -1.3), 50)
    elif view == 'side':
        cam((3.1, 1.35, -3.6), (0, .70, -.75), 42)
    elif view == 'near':
        cam((.45, 1.15, -2.75), (0, .52, -1.4), 34)
    bpy.context.view_layer.update()
    if sm:
        smoke((px[0] + .05, px[1], px[2] - .20), ((.55, .22, -.75) if view == 'ride' and ride else (.18, 1.1, -.12)), sm, night)
    sc.render.image_settings.file_format = 'PNG'
    sc.render.filepath = os.path.join(OUT, name + '.png')
    bpy.ops.render.render(write_still=True)
    print('SHOT', name)
    for o in NEW + people:
        try:
            bpy.data.objects.remove(o)
        except ReferenceError:
            pass
    NEW = []


shot('day')
shot('night', night=True, hot=6)
shot('day_ring', look='ring')
shot('night_ring', look='ring', night=True, hot=6)
for i, (l, h, s) in enumerate(((0, 0, 0), (4, .25, .9), (4, 1., .35), (2, 1., .35), (1, .4, .15))):
    shot(f'near{i}', lit=l, heat=h, view='near', ride=False, sm=s, night=False)
    shot(f'nnear{i}', lit=l, heat=h, view='near', ride=False, sm=s, night=True)
    shot(f'ride{i}', lit=l, heat=h, sm=s)
    shot(f'nride{i}', lit=l, heat=h, sm=s, night=True, hot=6)
shot('side', view='side')
shot('two', two=True)
shot('tow', tow=True)
shot('feed', view='stand', ride=False, lit=1, heat=.5, sm=.15)
shot('feed_open', view='stand', ride=False, lit=1, heat=.7, sm=.2, door=True, night=True)
shot('crawler', n='Crawler', rack=4)
shot('crawler_night', n='Crawler', rack=4, night=True)
