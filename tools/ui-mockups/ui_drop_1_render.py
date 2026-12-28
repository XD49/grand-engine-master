# UI-DROP-1: snow with five pieces of gear, small things, a dead machine and a dead crewman, at 5 m and at 30 m from him. Reads Art's models, changes nothing in them.
# blender -b --factory-startup -P ui_drop_1_render.py -- <out folder> [only these names]
# Per view: _day, _night (clear air; fog is laid on later from the depth) and _z (distance from the eye / 100, 16 bit)
import sys, os, math, json
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
sys.path.insert(0, ROOT + '/ArtSource/Props/CliffKit/v10_far')
import render10 as G
from render10 import V, sc, body, OUT, bpy, np
from mathutils import noise
ONLY = G.A10[1:]
A = ROOT + '/ArtSource/'
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
sc.eevee.taa_render_samples = 48
for o in list(bpy.data.objects):
    if o.name in sc.collection.all_objects:
        o.hide_render = True
rnd = np.random.default_rng(8)


def mat(n, col, rough=.85, metal=0., var=.3, scale=9., bump=.3):
    m = bpy.data.materials.new(n)
    m.use_nodes = True
    N, L = m.node_tree.nodes, m.node_tree.links
    b = N['Principled BSDF']
    b.inputs['Roughness'].default_value, b.inputs['Metallic'].default_value = rough, metal
    t, r, c = N.new('ShaderNodeTexNoise'), N.new('ShaderNodeValToRGB'), N.new('ShaderNodeTexCoord')
    t.inputs['Scale'].default_value, t.inputs['Detail'].default_value = scale, 7
    L.new(c.outputs['Object'], t.inputs['Vector'])
    L.new(t.outputs['Fac'], r.inputs[0])
    e = r.color_ramp.elements
    e[0].position, e[1].position = .32, .68
    e[0].color, e[1].color = (*[x * (1 - var) for x in col], 1), (*[min(1, x * (1 + var)) for x in col], 1)
    L.new(r.outputs[0], b.inputs['Base Color'])
    p = N.new('ShaderNodeBump')
    p.inputs['Strength'].default_value = bump
    L.new(t.outputs['Fac'], p.inputs['Height'])
    L.new(p.outputs[0], b.inputs['Normal'])
    return m


SNOW = mat('dsnow', (.60, .63, .67), .95, 0, .06, 1.4, .25)
STEEL, DARK, COAT = mat('dsteel', (.10, .105, .115), .5, .5), mat('ddark', (.035, .037, .042), .6, .3), mat('dcoat', (.075, .078, .075), .95)
WOOD, STONE, CLOTH, SCRAP = mat('dwood', (.10, .074, .052)), mat('dstone', (.11, .11, .11)), mat('dcloth', (.16, .15, .13)), mat('dscrap', (.12, .10, .09), .6, .5)


def h(x, y):                                                     # the lie of the snow
    return .10 * noise.noise(V((x * .16, y * .16, 3))) + .035 * noise.noise(V((x * .7, y * .7, 9))) + max(0, y - 34) ** 1.5 * .010


def ground():
    xs = np.r_[np.linspace(-90, -9, 40)[:-1], np.linspace(-9, 9, 150), np.linspace(9, 90, 40)[1:]]
    ys = np.r_[np.linspace(-8, 12, 170)[:-1], np.linspace(12, 180, 190)]
    vs = [(x, y, h(x, y)) for y in ys for x in xs]
    n = len(xs)
    me = bpy.data.meshes.new('g')
    me.from_pydata(vs, [], [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(len(ys) - 1) for j in range(n - 1)])
    me.materials.append(SNOW)
    me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
    o = bpy.data.objects.new('g', me)
    sc.collection.objects.link(o)


def group(obs, x, y, turn=0, lay=(0, 0, 0), dz=0., s=1.):
    """put parts on the snow: turned, then set down on their lowest point"""
    p = bpy.data.objects.new('p', None)
    sc.collection.objects.link(p)
    bpy.context.view_layer.update()
    for o in obs:
        if o.parent is None or o.parent not in obs:
            w = o.matrix_world.copy()
            o.parent = p
            o.matrix_world = w
    p.rotation_mode = 'XYZ'
    p.rotation_euler = (*[math.radians(a) for a in lay[:2]], math.radians(turn))
    p.scale = (s, s, s)
    bpy.context.view_layer.update()
    c = [o.matrix_world @ v.co for o in obs if o.type == 'MESH' for v in o.data.vertices]
    lo, hi = [min(q[i] for q in c) for i in range(3)], [max(q[i] for q in c) for i in range(3)]
    p.location = (x - (lo[0] + hi[0]) / 2, y - (lo[1] + hi[1]) / 2, h(x, y) - lo[2] + dz)
    return obs + [p]


def box(at, size, m, rot=(0, 0, 0), bev=.003):
    bpy.ops.mesh.primitive_cube_add(size=1, location=at, rotation=[math.radians(a) for a in rot])
    o = bpy.context.object
    o.scale = size
    b = o.modifiers.new('b', 'BEVEL')
    b.width, b.segments = bev, 2
    o.data.materials.append(m)
    bpy.context.view_layer.update()
    o.data.transform(o.matrix_world)
    o.matrix_world.identity()
    return o


def rod(p, q, r, m, n=8):
    p, q = V(p), V(q)
    bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=(q - p).length, vertices=n, location=(p + q) / 2, rotation=(q - p).to_track_quat('Z', 'Y').to_euler())
    o = bpy.context.object
    o.data.materials.append(m)
    return o


def fbx(path):
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=A + path)
    new = [o for o in bpy.data.objects if o not in old]
    for o in [o for o in new if o.name.startswith('COL')]:
        new.remove(o)
        bpy.data.objects.remove(o)
    return new


def rifle(long=1., scope=False):                                 # the game's own grey boxes: MixBody.BuildRifle
    B = [((0, .055, .04), (.05, .075, .30), 0), ((0, .05, .29), (.046, .055, .22), 0), ((0, .06, .40 + .12 * long), (.022, .022, .26 * long), 0), ((0, .035, -.18), (.04, .10, .14), 0), ((0, -.03, -.035), (.034, .10, .04), 18), ((0, -.055, .09), (.03, .13, .06), -8)]
    o = [box((c[2], -c[0], c[1]), (s[2], s[0], s[1]), STEEL, (0, t, 0)) for c, s, t in B]
    return o + ([box((.05, 0, .125), (.20, .04, .04), DARK)] if scope else [])


def magazine(x, y, turn):
    return group([box((0, 0, 0), (.13, .06, .03), STEEL)], x, y, turn, dz=.01)


def rag(x, y, turn):
    vs = [(i * .06, j * .06, .035 * noise.noise(V((i * .5, j * .5, turn)))) for i in range(9) for j in range(7)]
    me = bpy.data.meshes.new('rag')
    me.from_pydata(vs, [], [(i * 7 + j, i * 7 + j + 1, i * 7 + j + 8, i * 7 + j + 7) for i in range(8) for j in range(6) if (i, j) not in ((0, 0), (7, 5), (7, 4), (3, 0))])
    me.materials.append(CLOTH)
    o = bpy.data.objects.new('rag', me)
    sc.collection.objects.link(o)
    return group([o], x, y, turn, dz=.03)


def scrap(x, y, turn):
    return group([box((0, 0, 0), (.22, .13, .012), SCRAP, (6, 4, 0)), box((.12, .07, .02), (.10, .16, .012), SCRAP, (-14, 10, 30)), rod((-.12, 0, .02), (.05, .15, .03), .014, SCRAP)], x, y, turn)


def machine(x, y, turn, s=1.):
    """a dead machine of mine: a stand-in, no design"""
    o = [box((0, 0, .30), (.62, .46, .30), DARK, (18, 8, 0), .06), box((.33, 0, .33), (.16, .30, .17), STEEL, (18, 0, 0), .03)]
    for i in range(6):
        a = (i % 3 - 1) * .24
        d = 1 if i < 3 else -1
        k = (a * 1.7, d * (.48 + .06 * (i % 2)), .50 if d > 0 else .20)
        o += [rod((a, d * .2, .30), k, .030, DARK), rod(k, (a * 2.2, d * .80, .22 if d > 0 else .02), .022, STEEL)]
    return group(o, x, y, turn, s=s, dz=-.05)


def set_out(y0, wide):
    """the same drops at any distance. Returns what lies where"""
    P = {}
    X = [-1.55, -.35, 1.0, 2.45, 4.0]
    at = lambda i, dy=0: (X[i] * wide, y0 + dy)
    p = at(0, -.25)
    group([o for o in fbx('Props/Pistol/s1_v01b/Pistol_s1_v01b.fbx')], *p, 30, (0, 88, 0), s=1.25)
    P['worn'] = p
    p = at(1, .45)
    group(fbx('Props/CrashField/v02_stage1/CF_KitBag.fbx'), *p, 20, s=.75)
    P['normal'] = p
    p = at(2, -.2)
    group(rifle(), *p, 24, (82, 0, 0))
    P['rare'] = p
    p = at(3, .5)
    group(fbx('Props/CrashPilot/v01/fbx/PL_FlightSuit.fbx'), *p, 62, (-90, 0, 0), s=.8, dz=-.06)
    P['special'] = p
    p = at(4, -.1)
    group(rifle(1.7, True), *p, -28, (80, 0, 0))
    P['unique'] = p
    m = (1.75 * wide, y0 + 2.3)
    machine(*m, 25, 1.5)
    P['machine'] = m
    small = []
    for k, x, y in (('mag', .35, -1.0), ('mag', .55, -.86), ('metal', 1.75, -1.05), ('metal', 1.98, -1.2), ('cloth', -.95, -1.0)):
        q = (x * wide, y0 + y)
        dict(mag=magazine, metal=scrap, cloth=rag)[k](*q, 40 * len(small))
        small.append((k, *q))
    return P, small


def man(x, y, turn):
    b = body(x, y, turn)
    b.location.z = h(x, y)
    b.hide_render = False
    b.data = b.data.copy()
    b.data.materials.clear()
    b.data.materials.append(COAT)
    return b


def eye(at, to, fov):
    c = sc.camera
    c.location = at
    c.rotation_euler = (V(to) - V(at)).to_track_quat('-Z', 'Y').to_euler()
    c.data.angle = math.radians(fov)
    c.data.clip_start, c.data.clip_end = .05, 400


def lamp(n, kind, col):
    l = bpy.data.objects.new(n, bpy.data.lights.new(n, kind))
    sc.collection.objects.link(l)
    l.data.color = col
    return l


for o in list(bpy.data.objects):
    if o.type == 'LIGHT':
        o.hide_render = True
SUN, FIRE = lamp('dsun', 'SUN', (1, .98, .95)), lamp('dfire', 'POINT', (1, .43, .13))
SUN.rotation_euler, SUN.data.angle, FIRE.data.shadow_soft_size = (math.radians(58), 0, math.radians(35)), .5, .2
WD = bpy.data.worlds.new('dw')
sc.world = WD
WD.use_nodes = True
BG = WD.node_tree.nodes['Background']
sc.view_settings.exposure = 0
ZM = bpy.data.materials.new('dz')
ZM.use_nodes = True
q = ZM.node_tree
cd, dv, em = q.nodes.new('ShaderNodeCameraData'), q.nodes.new('ShaderNodeMath'), q.nodes.new('ShaderNodeEmission')
dv.operation, dv.inputs[1].default_value = 'DIVIDE', 100
q.links.new(cd.outputs['View Distance'], dv.inputs[0])
q.links.new(dv.outputs[0], em.inputs[0])
q.links.new(em.outputs[0], q.nodes['Material Output'].inputs[0])


def shots(name, P, small, fire, extra=()):
    bpy.context.view_layer.update()
    m = sc.camera.calc_matrix_camera(bpy.context.evaluated_depsgraph_get(), x=1920, y=1080) @ sc.camera.matrix_world.inverted()
    json.dump(dict(m=[list(r) for r in m], cam=list(sc.camera.location), fire=list(fire), drops={k: [*v, h(*v)] for k, v in P.items()}, small=[[k, x, y, h(x, y)] for k, x, y in small]), open(f'{OUT}/{name}.json', 'w'))
    s = sc.render.image_settings
    for t in ('day', 'night', 'z'):
        if ONLY and f'{name}_{t}' not in ONLY and name not in ONLY:
            continue
        sc.view_layers[0].material_override = ZM if t == 'z' else None
        sc.view_settings.view_transform = 'Raw' if t == 'z' else 'Standard'
        s.color_depth, s.color_mode = ('16', 'BW') if t == 'z' else ('8', 'RGB')
        BG.inputs[0].default_value = (1, 1, 1, 1) if t == 'z' else (.50, .53, .57, 1) if t == 'day' else (.020, .027, .040, 1)
        BG.inputs[1].default_value = 1 if t == 'z' else .75 if t == 'day' else .55
        SUN.data.energy, FIRE.data.energy = (.9, 0) if t == 'day' else (.0, 95)
        FIRE.location = (fire[0], fire[1], fire[2] + .45)
        sc.render.filepath = f'{OUT}/{name}_{t}.png'
        bpy.ops.render.render(write_still=True)


ground()
F0 = (-3.3, 1.6)                                                 # his fire
for i in range(9):
    a = i * .7
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=.13, location=(F0[0] + .42 * math.cos(a), F0[1] + .42 * math.sin(a), h(*F0) + .05), rotation=(a, a * 2, 0))
    bpy.context.object.data.materials.append(STONE)
for i in range(3):
    a = i * 1.05
    rod((F0[0] - .32 * math.cos(a), F0[1] - .32 * math.sin(a), h(*F0) + .06 + .04 * i), (F0[0] + .32 * math.cos(a), F0[1] + .32 * math.sin(a), h(*F0) + .12 + .04 * i), .05, WOOD)
man(-.85, -1.5, math.pi)
P5, S5 = set_out(3.4, 1.)                                        # about 5 m from him
near = set(bpy.data.objects)
eye((.25, -4.6, 2.15), (.75, 3.4, .55), 74)
shots('near', P5, S5, (*F0, h(*F0)))
# the same things 30 m from him. What lay at 5 m is gone
for o in list(near):
    if o.name in sc.collection.all_objects and o.type == 'MESH' and not o.hide_render and o.name.split('.')[0] != 'g':
        w = o.matrix_world @ (sum((V(c) for c in o.bound_box), V((0, 0, 0))) / 8)
        if w.y > 1.9 and w.x > -2.6:
            o.hide_render = True
P30, S30 = set_out(28.5, 2.)
eye((.25, -4.6, 2.15), (.75, 28.5, .9), 74)
shots('far', P30, S30, (*F0, h(*F0)))
# he has searched a dead crewman: what he had lies beside him
for o in list(bpy.data.objects):
    if o not in near and o.type == 'MESH':
        o.hide_render = True
for o in sc.collection.all_objects:                               # he stands within reach of the rifle: 2.3 m
    if o in near and o.type == 'MESH' and o.data.materials and o.data.materials[0] == COAT:
        o.hide_render = True
man(.55, -1.1, math.pi - .5)
group(fbx('Props/CrashField/v02_stage1/CF_Crewman_Side.fbx'), 1.45, 1.5, 12, dz=-.05)
P = dict(rare=(2.15, .55), body=(1.45, 1.5))
TAKE = group(rifle(), *P['rare'], 24, (82, 0, 0))
S = []
for k, x, y in (('mag', 1.22, .42), ('mag', 1.42, .52), ('cloth', 3.25, 1.3)):
    g_ = dict(mag=magazine, cloth=rag)[k](x, y, 40 * len(S))
    TAKE += g_ if k == 'mag' else []
    S.append((k, x, y))
eye((2.0, -4.0, 2.15), (1.15, 1.2, .45), 66)
shots('body', P, S, (*F0, h(*F0)))
for o in TAKE:                                                   # and after he took the rifle and walked over the magazines
    o.hide_render = True
shots('taken', dict(body=P['body']), S[2:], (*F0, h(*F0)))
# UI-NEEDS-1: his camp, first without the bench, then with it (the ghost is cut out from the two depths)
for o in list(bpy.data.objects):
    if o not in near and o.type == 'MESH' and not (o.data.materials and o.data.materials[0] == COAT):
        o.hide_render = True
C = dict(bench=(2.35, 1.1))
eye((2.0, -4.0, 2.15), (1.15, 1.2, .45), 66)
shots('camp', C, [], (*F0, h(*F0)))
B_ = fbx('Buildings/Bench/d0_512_A/BenchA_d0_512.fbx')
group(B_, *C['bench'], -18)
print('# bench', [tuple(round(x, 2) for x in o.dimensions) for o in B_ if o.type == 'MESH'][:3])
shots('bench', C, [], (*F0, h(*F0)))
