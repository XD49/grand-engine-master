# UI-WIND-1: the cliff on three winds from home and from nearer, and the first steps on top. Reads Art's cliff kit and mast, changes nothing in them.
# blender -b --factory-startup -P ui_wind_1_render.py -- <out folder> [only these names]
import sys, os, math, json
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
sys.path.insert(0, ROOT + '/ArtSource/Props/CliffKit/v10_far')
import render10 as G
from render10 import V, sc, body, shoot, OUT, bpy, np, R8
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
sc.eevee.taa_render_samples = 48
ONLY = G.A10[1:]
G.lift(12.)                                                     # the cliff's foot stands about 12 m over the crash on seed 1: thinner fog
WIND = V((.62, -.78, 0))                                        # where it blows to: off the edge, towards him and to the right


def ray(x, y):
    return sc.ray_cast(bpy.context.evaluated_depsgraph_get(), V((x, y, 60)), V((0, 0, -1)))[1]


def mast(x, y):
    """Art's mast with its cloths taken off. The loose cloth is mine"""
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=ROOT + '/ArtSource/Props/CrashMast/v04/fbx/Crash_Mast_B_TS.fbx')
    top = ray(x, y)
    hi = 0
    for o in set(bpy.data.objects) - old:
        if o.type != 'MESH' or o.name.startswith('COL'):
            bpy.data.objects.remove(o)
            continue
        import bmesh
        b = bmesh.new()
        b.from_mesh(o.data)
        t = [i for i, m in enumerate(o.data.materials) if m and 'Tarp' in m.name]
        bmesh.ops.delete(b, geom=[f for f in b.faces if f.material_index in t], context='FACES')
        b.to_mesh(o.data)
        for i, m in enumerate(o.data.materials):
            o.data.materials[i] = G.MATS['snow'] if m and 'Snow' in m.name else STEEL
        o.location = top
        G.OBJ.append(o)
        bpy.context.view_layer.update()
        hi = max(hi, max((o.matrix_world @ v.co).z for v in o.data.vertices))
    return V((top.x, top.y, hi))


def cloth(top, lift, wave, ln=5.2, wd=1.5):
    """a torn strip on the mast. lift 0 = hangs, 1 = stands straight out"""
    n, m = 26, 5
    vs, fs = [], []
    p = V((top.x, top.y, top.z - .5))
    for i in range(n + 1):
        t = i / n
        a = math.radians(-86 + 84 * lift) + math.sin(t * 9 + 1) * wave * (.3 + t)
        w = wd * (1 - .45 * t) * (1 if i % 5 else .8)
        d = WIND * math.cos(a) + V((0, 0, math.sin(a)))
        up = WIND * -math.sin(a) + V((0, 0, math.cos(a)))
        s = V((-WIND.y, WIND.x, 0))
        for j in range(m + 1):
            v = j / m
            vs.append(tuple(p - up * (w * v) + s * (math.sin(t * 11 + v * 1.5) * .28 * t * (.4 + lift))))
        p = p + d * (ln / n)
    r = np.random.default_rng(3)
    for i in range(n):
        for j in range(m):
            if i > n * .55 and r.random() < .22:
                continue
            q = i * (m + 1) + j
            fs.append((q, q + 1, q + m + 2, q + m + 1))
    me = bpy.data.meshes.new('cloth')
    me.from_pydata(vs, [], fs)
    me.materials.append(RAG)
    o = bpy.data.objects.new('cloth', me)
    sc.collection.objects.link(o)
    return o


def man(x, y, turn, hug=False, blow=.12):
    """Art's body with a grey coat hem of mine. hug = arms held tight, shoulders up. blow = how far the wind lifts the hem"""
    top = ray(x, y)
    b = body(x, y, turn)
    if hug:
        for v in b.data.vertices:
            s = 1 if v.co.x > 0 else -1
            if abs(v.co.x) > (.205 if v.co.z < .95 else .165) and .60 < v.co.z < 1.30:   # upper arms out a little, forearms folded in front
                if v.co.z < 1.12:
                    t = 1.12 - v.co.z
                    v.co.x, v.co.y, v.co.z = s * (.30 - .62 * t), v.co.y - .24 - .10 * t, 1.12 + .10 * t
                else:
                    k = (1.30 - v.co.z) / .18
                    v.co.x += s * .07 * k
                    v.co.y -= .22 * k
            elif abs(v.co.x) > .09 and v.co.z > 1.28:            # shoulders up
                v.co.z += .055
            if v.co.z > 1.46 and abs(v.co.x) < .13:              # head down and forward
                v.co.z -= .06
                v.co.y -= .07
    b.location.z = top.z
    n, m, vs, fs = 40, 14, [], []
    for j in range(m + 1):
        z = 1.36 - .80 * j / m
        t = max(0, (1.04 - z) / .48)                              # 0 down to the belt, then the hem
        w = max(0, (z - 1.04) / .32)
        for i in range(n):
            a = 2 * math.pi * i / n
            q = V((math.cos(a) * (.172 + .020 * w + .105 * t), math.sin(a) * (.135 + .005 * w + .095 * t), z))
            f = blow * t ** 1.6 * (1 + .35 * math.sin(3 * a + 5 * t))
            q += WIND * f + V((0, 0, f * .45))
            q += V((math.cos(a), math.sin(a), 0)) * (.018 * math.sin(7 * a + 1) * t)
            vs.append(tuple(q + V((x, y, top.z))))
    for j in range(m):
        for i in range(n):
            if j == m - 1 and i % 7 in (2, 3):                    # the hem is torn
                continue
            k = (i + 1) % n
            fs.append((j * n + i, j * n + k, j * n + n + k, j * n + n + i))
    me = bpy.data.meshes.new('hem')
    me.from_pydata(vs, [], fs)
    me.materials.append(COAT)
    for p in me.polygons:
        p.use_smooth = True
    o = bpy.data.objects.new('hem', me)
    sc.collection.objects.link(o)
    G.OBJ.append(o)
    HEM.append(o)
    return b, top


HEM = []


def off(b):
    for o in [b] + HEM:
        G.OBJ.remove(o)
        bpy.data.objects.remove(o)
    HEM.clear()


def fires(at):
    """a small ring of sticks, so the smoke has a foot"""
    for i in range(7):
        a = i * .9
        bpy.ops.mesh.primitive_cylinder_add(radius=.045, depth=.8, vertices=7, location=at + V((math.cos(a) * .16, math.sin(a) * .16, .16)), rotation=(math.radians(62), 0, a + 1.57))
        o = bpy.context.object
        o.data.materials.append(RAG)
        G.OBJ.append(o)


def save(name, extra=None):
    bpy.context.view_layer.update()
    m = sc.camera.calc_matrix_camera(bpy.context.evaluated_depsgraph_get(), x=1920, y=1080) @ sc.camera.matrix_world.inverted()
    xs = np.arange(-44, 44.1, .5)
    edge = [tuple(ray(float(x), 4.6 if abs(x + 8.2) > 3.4 else 9.)) for x in xs]
    json.dump(dict(m=[list(r) for r in m], cam=list(sc.camera.location), edge=edge, wind=list(WIND), **(extra or {})), open(f'{OUT}/{name}.json', 'w'))


LIFT = dict(normal=(.10, .05), windy=(.52, .16), bad=(.97, .20))
G.lay(False)
STEEL, RAG = G.R8.flat('mast', (.09, .09, .095)), G.R8.flat('rag', (.045, .042, .038))
# flat() was made after the fog was set up, so these two take the fog of one of Art's own materials
src = G.MATS['snow']
for nm, c in (('STEEL', (.09, .09, .095, 1)), ('RAG', (.05, .046, .042, 1)), ('COAT', (.085, .088, .085, 1))):
    q = src.copy()
    q.name = nm
    b = q.node_tree.nodes['Principled BSDF']
    for l in list(b.inputs['Base Color'].links):
        q.node_tree.links.remove(l)
    b.inputs['Base Color'].default_value = c
    globals()[nm] = q
MT = mast(4.5, 12.)
G.air('game')
for nm in ('STEEL', 'RAG', 'COAT'):
    b = globals()[nm].node_tree.nodes['Principled BSDF']
    b.inputs['Emission Strength'].default_value = 0
    a, z = globals()[nm].node_tree.nodes, src.node_tree.nodes
    for n in z:                                                 # copy the live fog values
        for i, s in enumerate(n.inputs):
            if n.name in a and n.type != 'BSDF_PRINCIPLED' and hasattr(s, 'default_value') and not s.is_linked:
                try: a[n.name].inputs[i].default_value = s.default_value
                except Exception: pass
        if n.type == 'VALUE': a[n.name].outputs[0].default_value = n.outputs[0].default_value
want = lambda n: not ONLY or any(n.startswith(o) for o in ONLY)
for name, x, y, up in (('home182', 6., -182., 3.4), ('near110', 6., -110., 4.4), ('near60', 4., -60., 6.5)):
    if not want(name):
        continue
    fire = ray(x, y) + V((2.3, 3.4, 0))
    n0 = len(G.OBJ)
    if name == 'home182':
        fires(fire)
    for k, (l, w) in LIFT.items():
        n1 = len(G.OBJ)
        b, top = man(x, y, math.pi, blow={'normal': .06, 'windy': .16, 'bad': .16}[k])
        d = (V((0, 6, 0)) - V((top.x, top.y, 0))).normalized()
        s = V((d.y, -d.x, 0))
        G.look(top - d * 4.0 + s * .9 + V((0, 0, 2.2)), top + d * 10 + s * .35 + V((0, 0, up)))
        c = cloth(MT, l, w)
        shoot(f'{OUT}/{name}_{k}.png')
        save(name, dict(fire=list(fire)))
        bpy.data.objects.remove(c)
        off(b)
    for o in G.OBJ[n0:]:
        bpy.data.objects.remove(o)
    del G.OBJ[n0:]
# looking up at the way from its foot, and the first steps on top
if want('foot'):
    b, top = man(-6.4, -13., math.pi, blow=.16)
    d = (V((-8, 4, 0)) - V((top.x, top.y, 0))).normalized()
    s = V((d.y, -d.x, 0))
    G.look(top - d * 4 + s * .9 + V((0, 0, 2.2)), top + d * 10 + s * .35 + V((0, 0, 9.5)))
    c = cloth(MT, .5, .16)
    shoot(f'{OUT}/foot13.png')
    save('foot13')
    bpy.data.objects.remove(c)
    off(b)
if want('top'):
    for k, hug in (('up', False), ('hug', True)):
        b, top = man(-7., 19., math.pi, hug, .42)
        d = V((.25, 1, 0)).normalized()
        s = V((d.y, -d.x, 0))
        G.look(top - d * 4 + s * .9 + V((0, 0, 2.2)), top + d * 10 + s * .35 + V((0, 0, .9)))
        c = cloth(MT, .5, .16)
        shoot(f'{OUT}/top_{k}.png')
        save('top', dict(man=list(top)))
        bpy.data.objects.remove(c)
        off(b)
