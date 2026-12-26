# UI-CRAFT-1: a bench, and a heap of dead machines with drops, to lay into a real still of the combined world. Reads Art's models, changes nothing.
# blender -b --factory-startup -P ui_craft_1_render.py -- <out folder>
# Per scene: _obj (things only, clear behind), _with and _without (a grey floor with and without them: the shadow), _z (distance / 100)
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
__file__ = HERE + '/ui_drop_1_render.py'
exec(open(__file__, encoding='utf8').read().split('def set_out')[0])
h = lambda x, y: 0.
from mathutils import Quaternion as Q_, Euler
sc.eevee.taa_render_samples = 32
for o in list(bpy.data.objects):
    if o.type == 'LIGHT':
        o.hide_render = True
bpy.ops.mesh.primitive_plane_add(size=300)
FLOOR = bpy.context.object
FLOOR.data.materials.append(mat('floor', (.5, .5, .5), 1, 0, 0, 1, 0))
DEAD, EYE = mat('gdead', (.030, .031, .034), .85, 0, .15), mat('geye', (.02, .02, .02))
sun = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN'))
sc.collection.objects.link(sun)
sun.data.energy, sun.data.angle, sun.rotation_euler = 1.6, .6, (math.radians(38), 0, math.radians(-30))
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
BG = w.node_tree.nodes['Background']
sc.view_settings.view_transform, sc.view_settings.exposure = 'Standard', 0
c = sc.camera
c.location, c.rotation_euler = (0, 0, 2.3), (math.radians(90 - 16), 0, 0)
c.data.sensor_fit, c.data.angle, c.data.clip_start, c.data.clip_end = 'VERTICAL', math.radians(60), .05, 400
ZM = bpy.data.materials.new('dz'); ZM.use_nodes = True
q = ZM.node_tree
cd, dv, em = q.nodes.new('ShaderNodeCameraData'), q.nodes.new('ShaderNodeMath'), q.nodes.new('ShaderNodeEmission')
dv.operation, dv.inputs[1].default_value = 'DIVIDE', 100
q.links.new(cd.outputs['View Distance'], dv.inputs[0]); q.links.new(dv.outputs[0], em.inputs[0]); q.links.new(em.outputs[0], q.nodes['Material Output'].inputs[0])


def dead(x, y, yaw, roll=1, z=1.5, up=0., tilt=0):
    """the game's own dead machine: SwarmRig.cs, corpses: on its back (170 deg), four short legs in the air. Its numbers x size 1.5"""
    L_, W_, H_ = .7 * z, .42 * z, .22 * z
    R = Euler((0, 0, math.radians(yaw))).to_quaternion() @ Euler((math.radians(tilt), math.radians(170 * roll), 0)).to_quaternion()
    C = V((x, y, H_ * .5 + .02 + up))
    b = box((0, 0, 0), (1, 1, 1), DEAD)
    b.scale, b.rotation_mode, b.rotation_quaternion, b.location = (W_, L_, H_), 'QUATERNION', R, C
    o = [b]
    for hx, hy in ((-.5, .38), (.5, .38), (-.5, -.38), (.5, -.38)):
        a = C + R @ V((hx * W_, hy * L_, -H_ * .5))
        o.append(rod(tuple(a), tuple(a + R @ V((hx * .25, hy * .12, -.3)) * z), .022 * z, DEAD))
    return o


def shots(name, obs, extra):
    bpy.context.view_layer.update()
    m = sc.camera.calc_matrix_camera(bpy.context.evaluated_depsgraph_get(), x=1920, y=1080) @ sc.camera.matrix_world.inverted()
    json.dump(dict(m=[list(r) for r in m], cam=list(sc.camera.location), **extra), open(f'{OUT}/{name}.json', 'w'))
    s = sc.render.image_settings
    for t in ('obj', 'with', 'without', 'z'):
        FLOOR.hide_render = t == 'obj'
        sc.render.film_transparent = t == 'obj'
        for o in obs:
            o.hide_render = t == 'without'
        sc.view_layers[0].material_override = ZM if t == 'z' else None
        sc.view_settings.view_transform = 'Raw' if t == 'z' else 'Standard'
        s.color_depth, s.color_mode = ('16', 'BW') if t == 'z' else ('8', 'RGBA' if t == 'obj' else 'RGB')
        BG.inputs[0].default_value = (1, 1, 1, 1) if t == 'z' else (.62, .65, .69, 1)
        BG.inputs[1].default_value = 1 if t == 'z' else .8
        sc.render.filepath = f'{OUT}/{name}_{t}.png'
        bpy.ops.render.render(write_still=True)
    for o in obs:
        o.hide_render = True


def since(f):
    old = set(bpy.data.objects)
    r = f()
    return [o for o in bpy.data.objects if o not in old and o.type == 'MESH'], r


def bench():
    group(fbx('Buildings/Bench/d0_512_A/BenchA_d0_512.fbx'), 5.0, 7.2, -14)


def near():
    """the bench again, with a chest and a piece of loose cloth within 5 m. The chest is Art's old grey box, a stand-in"""
    bench()
    group(fbx('Buildings/Chest/PH_Chest_s0_v01.fbx'), 6.15, 6.75, -32)
    rag(4.15, 6.45, 25)


def loot():
    r = np.random.default_rng(4)
    P = [(2.9, 6.0), (4.1, 5.6), (3.4, 7.0), (4.7, 6.9), (5.6, 6.1), (2.3, 7.6), (3.7, 8.4), (5.2, 8.2), (6.5, 7.4), (4.4, 9.6), (6.2, 9.4), (2.9, 9.9), (7.4, 8.8)]
    for i, (x, y) in enumerate(P):
        dead(x, y, r.uniform(0, 360), 1 if i % 2 else -1, 1.5, 0, r.uniform(-8, 8))
    for x, y, u in ((3.75, 6.35, .33), (4.95, 7.45, .33), (3.1, 6.5, .30)):       # some lie on others
        dead(x, y, r.uniform(0, 360), 1, 1.5, u, 14)
    dead(4.55, 6.05, 28, 1, 2.35)                                 # the bigger one, twice: my stand-in, the same shape only larger
    dead(2.0, 8.6, 110, -1, 2.35)
    drops = dict(rare=(3.35, 4.35), normal=(1.45, 6.7))
    group(rifle(), *drops['rare'], 24, (82, 0, 0))
    group(fbx('Props/CrashField/v02_stage1/CF_KitBag.fbx'), *drops['normal'], 20, s=.75)
    small = []
    for k, x, y in (('mag', 2.25, 4.9), ('mag', 2.45, 5.05), ('mag', 2.2, 5.15), ('metal', 4.55, 4.55), ('metal', 4.8, 4.75), ('metal', 4.6, 4.85)):
        dict(mag=magazine, metal=scrap)[k](x, y, 40 * len(small))
        small.append([k, x, y, 0.])
    return dict(drops={k: [*v, 0.] for k, v in drops.items()}, small=small, fire=[0, 5, 0])


for n, f in (('bench', bench), ('near', near), ('loot', loot)):
    if not ONLY or n in ONLY:
        obs, e = since(f)
        shots(n, obs, e or {})


def figure():
    """the grey test body with the heat pack on, from behind and to one side, for the gear page"""
    obs = list(fbx('Characters/AnimCheck/BodyB/BodyB.fbx')) + list(fbx('Characters/AnimCheck/BodyB/PackA.fbx'))
    g_ = mat('fig', (.17, .18, .19), .9, 0, .15, 4, .1)
    bpy.context.view_layer.update()
    ms = [o for o in obs if o.type == 'MESH']
    for o in ms:
        o.data.materials.clear(); o.data.materials.append(g_)
    P = [o.matrix_world @ V(k) for o in ms for k in o.bound_box]
    print('# figure', [(o.name, [round(q, 2) for q in o.matrix_world.translation], [round(q, 2) for q in o.dimensions]) for o in ms], [round(min(p[i] for p in P), 2) for i in range(3)], [round(max(p[i] for p in P), 2) for i in range(3)])
    FLOOR.hide_render, sc.render.film_transparent = True, True
    sc.view_layers[0].material_override = None
    c.location, c.rotation_euler, c.data.type, c.data.ortho_scale = (6 * math.sin(math.radians(150)), -6 * math.cos(math.radians(150)), .95), (math.radians(90), 0, math.radians(150)), 'ORTHO', 2.05
    s = sc.render.image_settings
    s.color_mode, s.color_depth = 'RGBA', '8'
    sc.view_settings.view_transform = 'Standard'
    sc.render.resolution_x, sc.render.resolution_y = 560, 700
    BG.inputs[0].default_value, BG.inputs[1].default_value = (.62, .65, .69, 1), .5
    sc.render.filepath = f'{OUT}/figure.png'
    bpy.ops.render.render(write_still=True)


if not ONLY or 'figure' in ONLY:
    figure()
