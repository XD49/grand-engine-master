# UI-COAL-1: a hut at night with the open fire and with the home heater, wood and coal burning down. Reads Art's fire, heater and body, changes nothing in them.
# blender -b --factory-startup -P ui_coal_1_render.py -- <out folder> [only these names]
import sys, os, math, json
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
sys.path.insert(0, ROOT + '/ArtSource/Props/CliffKit/v10_far')
import render10 as G
from render10 import V, sc, body, OUT, bpy, np
from mathutils import noise
ONLY = [a for a in G.A10[1:] if not a.startswith('turn')]
HTURN = float(next((a[4:] for a in G.A10 if a.startswith('turn')), 0))
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
sc.eevee.taa_render_samples = 32
A = ROOT + '/ArtSource/Buildings/'
for o in list(bpy.data.objects):
    if o.name in sc.collection.all_objects:
        o.hide_render = True
rng = np.random.default_rng(4)


def mat(name, col, rough=.9, noise_=.35, scale=6., glow=0, gcol=(1, .22, .03), metal=0, stretch=None):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    n, l = m.node_tree.nodes, m.node_tree.links
    b = n['Principled BSDF']
    b.inputs['Roughness'].default_value = rough
    b.inputs['Metallic'].default_value = metal
    t, r, c, p = n.new('ShaderNodeTexNoise'), n.new('ShaderNodeValToRGB'), n.new('ShaderNodeTexCoord'), n.new('ShaderNodeMapping')
    t.inputs['Scale'].default_value, t.inputs['Detail'].default_value = scale, 6
    if stretch:
        p.inputs['Scale'].default_value = stretch
    l.new(c.outputs['Object'], p.inputs[0]); l.new(p.outputs[0], t.inputs['Vector']); l.new(t.outputs['Fac'], r.inputs[0])
    lo, hi = [x * (1 - noise_) for x in col], [min(1, x * (1 + noise_)) for x in col]
    e = r.color_ramp.elements
    e[0].position, e[1].position, e[0].color, e[1].color = .32, .68, (*lo, 1), (*hi, 1)
    l.new(r.outputs[0], b.inputs['Base Color'])
    if glow:
        q = n.new('ShaderNodeValToRGB')
        q.color_ramp.elements[0].position, q.color_ramp.elements[1].position = .38, .66
        q.color_ramp.elements[0].color, q.color_ramp.elements[1].color = (.02, 0, 0, 1), (*gcol, 1)
        l.new(t.outputs['Fac'], q.inputs[0]); l.new(q.outputs[0], b.inputs['Emission Color'])
        b.inputs['Emission Strength'].default_value = glow
    bp = n.new('ShaderNodeBump')
    bp.inputs['Strength'].default_value = .5
    l.new(t.outputs['Fac'], bp.inputs['Height']); l.new(bp.outputs[0], b.inputs['Normal'])
    return m


WOOD = [mat(f'wood{i}', (c, c * .74, c * .52), .92, .45, 5, stretch=(1, 9, 9)) for i, c in enumerate((.115, .092, .14))]
WOODY = [mat(f'woody{i}', (c, c * .74, c * .52), .92, .45, 5, stretch=(9, 1, 9)) for i, c in enumerate((.115, .092, .14))]
EARTH, STONE = mat('earth', (.085, .072, .06), 1, .4, 3), mat('stone', (.12, .118, .115), .95, .4, 5)
SNOW = mat('snowy', (.62, .65, .70), .9, .05, 1.2)
COAL = mat('coal', (.0045, .0045, .005), .55, .4, 22)
HALF = mat('coalhalf', (.03, .025, .024), .8, .5, 14, glow=1.5, gcol=(1, .10, .008))
RED = mat('coalred', (.10, .03, .015), .9, .4, 9, glow=2.6, gcol=(1, .17, .014))
ASH = mat('ash', (.13, .123, .118), 1, .3, 14)
ASHR = mat('ashred', (.10, .085, .078), 1, .35, 12, glow=.22, gcol=(1, .06, .004))
for q in (COAL, HALF, RED, ASH, ASHR):
    q.node_tree.nodes['Principled BSDF'].inputs['Specular IOR Level'].default_value = .12
COAT = mat('coat', (.075, .078, .075), .95, .25, 14)
KEEP = []


def box(cx, cy, cz, sx, sy, sz, m, keep=None, rot=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(cx, cy, cz), rotation=(0, 0, rot))
    o = bpy.context.object
    o.scale = (sx, sy, sz)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    b = o.modifiers.new('b', 'BEVEL')
    b.width, b.segments = .012, 1
    o.data.materials.append(m)
    if keep is not None:
        keep.append(o)
    return o


# ---------------------------------------------------------------- the hut: plank walls 3 m high, 6 x 7 m, a hole in the roof over the fire
HUT = []
W2, Y0, Y1, H = 2.9, -4.4, 2.5, 2.9


def hut():
    for i in range(12):
        z = .125 + i * .245
        j = lambda: rng.normal(0, .012)
        k = int(rng.integers(3))
        box(0 + j(), Y1 + j(), z, W2 * 2 + .3, .16, .235, WOOD[k], HUT)
        for s in (-1, 1):
            box(s * W2 + j(), (Y0 + Y1) / 2, z, .16, Y1 - Y0, .235, WOODY[int(rng.integers(3))], HUT)
        for s in (-1, 1):                                          # the front, with a doorway
            box(s * (W2 + .62) / 2, Y0 + j(), z, W2 - .62, .16, .235, WOOD[int(rng.integers(3))], HUT)
    for x in (-W2 + .16, -1.0, 1.0, W2 - .16):
        box(x, Y1 - .16, H / 2, .19, .17, H, WOODY[1], HUT)
    for s in (-1, 1):
        for y in (-3., -1., 1.):
            box(s * (W2 - .16), y, H / 2, .17, .19, H, WOOD[1], HUT)
    n = 26
    for i in range(n):                                             # roof boards run across, open over the fire
        y = Y0 + (i + .5) * (Y1 - Y0) / n
        if abs(y) < .36:
            for s in (-1, 1):
                box(s * (W2 + .45) / 2, y, H + .06, W2 - .30, .25, .07, WOOD[int(rng.integers(3))], HUT)
        else:
            box(rng.normal(0, .03), y, H + .06, W2 * 2 + .5, .25, .07, WOOD[int(rng.integers(3))], HUT)
    for y in (-2.6, .75, 2.2):
        box(0, y, H - .06, W2 * 2, .16, .17, WOOD[0], HUT)
    # a few things of his: logs along the wall and a crate
    for i, (x, z) in enumerate(((-2.45, .13), (-2.20, .13), (-2.33, .35))):
        bpy.ops.mesh.primitive_cylinder_add(radius=.125, depth=1.5, vertices=9, location=(x, .7, z), rotation=(math.pi / 2, 0, i))
        bpy.context.object.data.materials.append(WOODY[i % 3])
        HUT.append(bpy.context.object)
    for i in range(3):
        box(2.3, 1.75, .11 + i * .2, .72, .62, .185, WOOD[i], HUT)


def ground(m, size=60):
    n = 90
    vs = [((i / n - .5) * size, (j / n - .5) * size, 0) for j in range(n + 1) for i in range(n + 1)]
    vs = [(x, y, .05 * noise.noise(V((x * .5, y * .5, 1)))) for x, y, _ in vs] if m is SNOW else [(x, y, 0) for x, y, _ in vs]
    me = bpy.data.meshes.new('ground')
    me.from_pydata(vs, [], [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(n) for i in range(n)])
    me.materials.append(m)
    for p in me.polygons:
        p.use_smooth = True
    o = bpy.data.objects.new('ground', me)
    sc.collection.objects.link(o)
    return o


def lump(at, r, m, seed, flat=.8):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=r, location=at, rotation=tuple(np.random.default_rng(seed).uniform(0, 6, 3)))
    o = bpy.context.object
    for v in o.data.vertices:
        d = v.co.normalized()
        q = noise.cell(d * 1.1 + V((seed * 3.1, 0, 0))) * .14 + noise.noise(d * 1.5 + V((seed, 5, 0))) * .42
        v.co *= 1 + q
        v.co.z *= flat
    o.data.materials.append(m)
    return o


def stones():
    o = []
    for i in range(13):
        a = i * 2 * math.pi / 13 + .1
        r = .66 + .03 * math.sin(i * 5)
        o.append(lump((math.cos(a) * r, math.sin(a) * r, .07), .135 + .02 * math.sin(i * 3), STONE, 100 + i, .75))
    return o


def pad(r, z, m):
    bpy.ops.mesh.primitive_cone_add(vertices=24, radius1=r, radius2=r * .3, depth=z, location=(0, 0, z / 2))
    o = bpy.context.object
    for v in o.data.vertices:
        v.co.z += .02 * noise.noise(v.co * 6)
    o.data.materials.append(m)
    return o


def coal(left):
    """a crate, 20 lumps, with this many of its 100 still-air minutes left. In the game the count for the night decides when the last black lump goes red (SYS-COAL-2); 17 here is only for the picture"""
    size = .62 + .38 * left / 100
    o = [pad(.50, .05, ASH)]
    r = np.random.default_rng(11)
    lay = [(i * 2 * math.pi / 11 + .1, .335, .085) for i in range(11)] + [(i * 2 * math.pi / 6 + .4, .185, .20) for i in range(6)] + [(i * 2 * math.pi / 3 + .9, .085, .315) for i in range(3)]
    lay = [(a, q + r.normal(0, .012), z, r.uniform(.098, .125)) for a, q, z in lay]
    order = [int(i) for i in np.argsort([-z + r.normal(0, .035) for a, q, z, s in lay])]    # the top is the last to burn
    nb = math.ceil(17 * (left - 17) / 83) if left > 17 else 0
    kind = {}
    for j, i in enumerate(order):
        kind[i] = COAL if j < nb else HALF if j < nb + 2 and left > 17 else RED if left >= 5 else ASH
    if 5 <= left <= 12:
        for j, i in enumerate(order):
            kind[i] = (ASH, ASH, ASHR, ASH, RED, ASH, ASH)[j % 7]
    if 0 < left < 5:
        for j, i in enumerate(order):
            kind[i] = (ASHR, ASH, ASH)[j % 3]
    for i, (a, q, z, s) in enumerate(lay):
        k = {COAL: 1, HALF: .97, RED: .90, ASHR: .72, ASH: .58}[kind[i]]
        o.append(lump((math.cos(a) * q, math.sin(a) * q, .03 + z * size), s * k, kind[i], i, .85))
    if left:
        o.append(pad(.33, .21 * size, RED if left > 12 else ASH))
    return o


def wood(state):
    """Art's own fire: FIRE_Full, FIRE_Half, FIRE_Embers. The glow of its coals is set as the export note says"""
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=A + 'Fire/d0_256_A/FireA_d0.fbx')
    o = [q for q in bpy.data.objects if q not in old]
    show = dict(full=('FIRE_Full', 'FIRE_Coals'), half=('FIRE_Half', 'FIRE_Coals'), embers=('FIRE_Embers', 'FIRE_Embers_Ash', 'FIRE_Embers_Stubs', 'FIRE_Coals'))[state]
    for q in o:
        q.hide_render = q.type != 'MESH' or not any(q.name.split('.')[0] == s for s in show)
        if q.type == 'MESH' and q.name.startswith('FIRE_Coals'):
            for m in q.data.materials:
                b = m.node_tree.nodes.get('Principled BSDF')
                im = bpy.data.images.load(A + 'Fire/d0_256_A/FIRE_Coals_emit_64.png', check_existing=True)
                t = m.node_tree.nodes.new('ShaderNodeTexImage')
                t.image = im
                m.node_tree.links.new(t.outputs[0], b.inputs['Emission Color'])
                b.inputs['Emission Strength'].default_value = dict(full=9, half=7, embers=3)[state]
    root = [q for q in o if q.parent is None]
    for q in root:
        q.scale = tuple(s * 1.05 for s in q.scale)
    return o + [pad(.5, .03, ASH)]


def heater(on):
    """Art's home heater with this many of its five slots lit"""
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=A + 'HomeHeat/d0_512/HomeHeat_d0_512.fbx')
    o = [q for q in bpy.data.objects if q not in old]
    for q in o:
        nm = q.name.split('.')[0]
        if nm.startswith('HH_Fuel_') and q.type == 'MESH':
            lit = int(nm[-1]) <= on
            m = mat('slot', (.02, .02, .02), .8, .1, 5) if not lit else mat('sloton', (.3, .08, .01), .8, .3, 7, glow=3.2)
            if lit:
                m.node_tree.nodes['Principled BSDF'].inputs['Emission Color'].default_value = (1, .20, .018, 1)
                for l in list(m.node_tree.nodes['Principled BSDF'].inputs['Emission Color'].links):
                    m.node_tree.links.remove(l)
            q.data.materials.clear()
            q.data.materials.append(m)
        if q.type == 'MESH' and q.name.startswith(('HH_Ember', 'HH_FireMouth')):
            print('PART', q.name, [m.name for m in q.data.materials])
    return o


def man(x, y, turn):
    b = body(x, y, turn)
    b.location.z = 0
    b.hide_render = False
    b.data = b.data.copy()
    b.data.materials.clear()
    b.data.materials.append(COAT)
    return b


FIRE = bpy.data.objects.new('firelight', bpy.data.lights.new('firelight', 'POINT'))
sc.collection.objects.link(FIRE)
FIRE.data.shadow_soft_size = .22
FIRE.data.color = (1, .43, .13)
FILL = bpy.data.objects.new('fill', bpy.data.lights.new('fill', 'AREA'))      # what the walls throw back
sc.collection.objects.link(FILL)
FILL.data.size, FILL.location, FILL.data.color = 4, (0, -2.4, 2.75), (.86, .88, 1)


def world(c, s):
    w = sc.world or bpy.data.worlds.new('w')
    sc.world = w
    w.use_nodes = True
    n = w.node_tree.nodes
    for l in list(w.node_tree.links):
        w.node_tree.links.remove(l)
    b, o = n.new('ShaderNodeBackground'), next(q for q in n if q.type == 'OUTPUT_WORLD')
    b.inputs[0].default_value, b.inputs[1].default_value = (*c, 1), s
    w.node_tree.links.new(b.outputs[0], o.inputs[0])


def eye(at, to, fov):
    c = sc.camera
    c.location = at
    c.rotation_euler = (V(to) - V(at)).to_track_quat('-Z', 'Y').to_euler()
    c.data.angle = math.radians(fov)
    c.data.clip_start = .05


def save(name, fire, extra=None):
    bpy.context.view_layer.update()
    sc.render.filepath = f'{OUT}/{name}.png'
    bpy.ops.render.render(write_still=True)
    m = sc.camera.calc_matrix_camera(bpy.context.evaluated_depsgraph_get(), x=1920, y=1080) @ sc.camera.matrix_world.inverted()
    json.dump(dict(m=[list(r) for r in m], cam=list(sc.camera.location), fire=list(fire), **(extra or {})), open(f'{OUT}/{name}.json', 'w'))


def gone(o):
    for q in o:
        bpy.data.objects.remove(q)


want = lambda n: not ONLY or any(n.startswith(o) for o in ONLY)
for o in list(bpy.data.objects):
    if o.type == 'LIGHT' and o not in (FIRE, FILL):
        o.hide_render = True
sc.view_settings.view_transform = 'Standard'
sc.view_settings.exposure = 0
hut()
world((.03, .032, .038), .3)
FILL.data.energy = 9
G_ = ground(EARTH)
RING = stones()
STATES = [('wood_full', lambda: wood('full'), 150, .55), ('wood_half', lambda: wood('half'), 95, .45), ('wood_low', lambda: wood('embers'), 22, .2)] + \
         [(f'coal_{t}', (lambda t: lambda: coal(t))(t), {100: 170, 66: 170, 33: 165, 10: 45, 0: 0}[t], .5 if t > 12 else .3) for t in (100, 66, 33, 10, 0)]
for name, make, watt, z in STATES:
    if not want(name):
        continue
    f = make()
    FILL.data.energy = 130 if name == 'coal_0' else 9            # out: by day, or there would be nothing to see
    FIRE.location, FIRE.data.energy = (0, 0, z + .12), watt
    b = man(-.75, -1.5, math.pi)
    eye((.15, -4.05, 2.05), (.12, 0, .62), 62)
    save('hut_' + name, (0, 0, .30))
    gone([b])
    eye((.25, -1.55, 1.15), (0, 0, .18), 52)
    save('near_' + name, (0, 0, .30))
    gone(f)
gone(RING)
# ---------------------------------------------------------------- the home heater in the same place
for n in range(6):
    if not want(f'heat_{n}'):
        continue
    h = heater(n)
    FILL.data.energy = 130 if n == 0 else 9
    bpy.context.view_layer.update()
    ps = [q.matrix_world @ V(c) for q in h if q.type == 'MESH' for c in q.bound_box]
    print('HEATER', [round(min(p[i] for p in ps), 2) for i in range(3)], [round(max(p[i] for p in ps), 2) for i in range(3)])
    piv = bpy.data.objects.new('piv', None)
    sc.collection.objects.link(piv)
    for q in h:
        if q.parent is None:
            q.parent = piv
    piv.rotation_euler = (0, 0, math.radians(HTURN))
    piv.location = (.35, .95, 0)
    FIRE.location, FIRE.data.energy = (.1, -.55, .9), (0, 22, 30, 38, 42, 45)[n]
    b = man(-.95, -1.5, math.pi)
    eye((.0, -4.05, 2.05), (.12, 0, .95), 62)
    save(f'hut_heat_{n}', (.35, .95, 2.4))
    gone([b] + h + [piv])
# ---------------------------------------------------------------- from outside, by day: the smoke over the roof
if want('out'):
    G_.data.materials.clear()
    G_.data.materials.append(SNOW)
    box(0, (Y0 + Y1) / 2, H + .17, W2 * 2 + .5, Y1 - Y0 + .2, .13, SNOW)
    world((.62, .64, .67), 1.0)
    FIRE.data.energy = FILL.data.energy = 0
    b = man(-6., -13.2, math.pi + .35)
    eye((-6.6, -17.0, 2.3), (-1.2, 0, 2.0), 62)
    save('out', (0, 0, H + .15))
    gone([b])
