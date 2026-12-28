"""UI-FRAME-1: item pictures for the slots, from the real models where we have one. Eevee, one angle, one light.
   blender -b -P tools/ui-mockups/ui_frame_1_items.py   -> reports/ui/ui-frame-1/_items/<item>.png (276 x 276, clear back)"""
import math
import os
import sys
import bpy
from mathutils import Matrix, Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
SRC, OUT = os.path.join(ROOT, 'ArtSource'), os.path.join(ROOT, 'reports/ui/ui-frame-1/_items')
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene


def mat(name, col, rough=.75, metal=0.0, img=None):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*col, 1)
    b.inputs['Roughness'].default_value, b.inputs['Metallic'].default_value = rough, metal
    if img:
        t = m.node_tree.nodes.new('ShaderNodeTexImage')
        t.image = bpy.data.images.load(img)
        m.node_tree.links.new(t.outputs['Color'], b.inputs['Base Color'])
    return m


def load(path, names):
    with bpy.data.libraries.load(os.path.join(SRC, path)) as (a, b):
        b.objects = [n for n in a.objects if n in names]
    for o in b.objects:
        sc.collection.objects.link(o)
        o.hide_render = False
        for md in list(o.modifiers):
            o.modifiers.remove(md)
        o.parent = None
        o.matrix_world = Matrix()
    return list(b.objects)


def keep(o, fn, weld=True):
    """keep only the loose parts fn(min, max) says yes to"""
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active = o
    o.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    if weld:
        bpy.ops.mesh.remove_doubles(threshold=.0005)
    bpy.ops.mesh.separate(type='LOOSE')
    bpy.ops.object.mode_set(mode='OBJECT')
    good = []
    for q in list(bpy.context.selected_objects):
        v = [p.co for p in q.data.vertices]
        lo, hi = Vector(map(min, zip(*v))), Vector(map(max, zip(*v)))
        if fn(lo, hi):
            good.append(q)
        else:
            bpy.data.objects.remove(q)
    return good


def prim(kind, m, at=(0, 0, 0), size=(1, 1, 1), rot=(0, 0, 0), n=16, bevel=0):
    if kind == 'box':
        bpy.ops.mesh.primitive_cube_add(size=1, location=at, rotation=rot)
    else:                                       # size = radius, radius at the top, length
        bpy.ops.mesh.primitive_cone_add(vertices=n, radius1=size[0], radius2=size[1], depth=size[2], location=at, rotation=rot)
    o = bpy.context.object
    if kind == 'box':
        o.scale = size
        bpy.ops.object.transform_apply(location=False, rotation=False)
    if bevel:
        b = o.modifiers.new('b', 'BEVEL')
        b.width, b.segments = bevel, 2
    o.data.materials.append(m)
    return o


# ---- each gives its parts and how it is turned before the picture. Long things lie from bottom left to top right
def axe():
    h, b = load('Props/Axe/d0_256_A/AxeA_d0_256.blend', ('AXE_Handle', 'AXE_Head'))
    zs = [v.co.z for v in b.data.vertices]
    top = (min(zs) + max(zs)) / 2
    for v in h.data.vertices:                   # thicker than it is, or the handle is 2 px in a slot
        v.co.x, v.co.y = v.co.x * 1.6, v.co.y * 1.6
    for v in b.data.vertices:
        v.co = Vector((v.co.x * 1.5, v.co.y * 1.5, top + (v.co.z - top) * 1.5))
    return [h, b], (0, 0, 90), 42


def rifle():                                    # the game's own grey boxes: MixBody.BuildRifle
    m = mat('grey', (.16, .165, .175), .5, .3)
    B = [((0, .055, .04), (.05, .075, .30), 0), ((0, .05, .29), (.046, .055, .22), 0), ((0, .06, .52), (.022, .022, .26), 0),
         ((0, .035, -.18), (.04, .10, .14), 0), ((0, -.03, -.035), (.034, .10, .04), 18), ((0, -.055, .09), (.03, .13, .06), -8)]
    # Unity x right, y up, z ahead -> here z ahead lies along x, y up is z
    return [prim('box', m, (c[2], -c[0], c[1]), (s[2], s[0], s[1]), (0, math.radians(t), 0), bevel=.003) for c, s, t in B], (0, 0, 0), 32


def rifle_side():                               # for the gun block: flat, not on the slant
    return rifle()[0], (0, 0, 0), .01


def stick():
    o = load('Props/SticksBundle/d0_256_A/SticksBundleA_d0.blend', ('SticksBundleA_Body',))[0]
    k = keep(o, lambda a, b: b.x - a.x > .5)
    k.sort(key=lambda q: min(v.co.z for v in q.data.vertices))
    for q in k[1:]:
        bpy.data.objects.remove(q)
    for q in k[:1]:                             # ONE stick, thicker than it is, or it is 2 px in a slot
        c = sum((v.co for v in q.data.vertices), Vector()) / len(q.data.vertices)
        for v in q.data.vertices:
            v.co.y, v.co.z = c.y + (v.co.y - c.y) * 2.6, c.z + (v.co.z - c.z) * 2.6
    return k[:1], (0, 0, 0), 42


def tin():
    o = load('Props/Pickups/Ration/d0_256_A/RationA_d0_256.blend', ('RationA_Body',))[0]
    return keep(o, lambda a, b: a.z > .18), (0, 0, 20), 0


def coat():
    o = load('Board/Cold/pack_on_coat_v01/pack_on_coat_v01.blend', ('Body_B',))[0]
    g = {v.index: v.name for v in o.vertex_groups}
    import bmesh
    bm = bmesh.new()
    bm.from_mesh(o.data)
    dl = bm.verts.layers.deform.active
    bad = []
    for v in bm.verts:
        w = v[dl]
        n = g[max(w.keys(), key=lambda k: w[k])] if len(w) else ''
        if any(k in n for k in ('Head', 'Neck_', 'Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Pinky', 'LowerLeg', 'Foot', 'Toe')) or v.co.z < .72:
            bad.append(v)
    bmesh.ops.delete(bm, geom=bad, context='VERTS')
    bm.to_mesh(o.data)
    return [o], (0, 0, 18), 0


def injector():                                 # NO MODEL: mine
    d, s, r = mat('dark', (.055, .06, .068), .5, .4), mat('steel', (.42, .44, .47), .35, .9), mat('band', (.62, .63, .62), .7)
    q = (0, math.radians(90), 0)
    return [prim('cyl', d, (0, 0, 0), (.017, .017, .085), q, bevel=.002), prim('cyl', r, (-.012, 0, 0), (.0178, .0178, .018), q), prim('cyl', s, (.053, 0, 0), (.012, .009, .022), q),
            prim('cyl', s, (.082, 0, 0), (.0022, .0016, .04), q), prim('cyl', s, (-.053, 0, 0), (.007, .007, .022), q), prim('cyl', d, (-.067, 0, 0), (.015, .015, .008), q)], (0, 0, 0), 40


def flare():                                    # NO MODEL: mine
    b, c, w = mat('tube', (.17, .175, .17), .8), mat('cap', (.16, .165, .17), .5, .6), mat('band', (.62, .26, .06), .8)
    q = (0, math.radians(90), 0)
    return [prim('cyl', b, (0, 0, 0), (.016, .016, .17), q), prim('cyl', w, (-.03, 0, 0), (.0166, .0166, .04), q), prim('cyl', c, (.098, 0, 0), (.0185, .0185, .032), q, bevel=.002), prim('cyl', c, (-.09, 0, 0), (.0172, .0172, .014), q)], (0, 0, 0), 40


def kindling():                                 # MINE: a loose crumbled heap, dropped and left where it falls. Art's ground model replaces it
    import random
    rnd = random.Random(11)
    woods = [mat(f'split wood {i}', c, .95) for i, c in enumerate(((.42, .29, .15), (.33, .215, .11), (.50, .37, .21), (.20, .135, .08)))]
    bpy.ops.mesh.primitive_plane_add(size=80, location=(0, 0, 0))
    floor = bpy.context.object
    bpy.ops.rigidbody.object_add(type='PASSIVE')
    floor.rigid_body.friction = 1
    out = []
    for i in range(46):
        chip = i % 3 == 2
        L, w, t = (rnd.uniform(.5, 1.1), rnd.uniform(.35, .6), rnd.uniform(.09, .16)) if chip else (rnd.uniform(1.6, 3.6), rnd.uniform(.17, .36), rnd.uniform(.14, .28))
        a, q = rnd.uniform(0, 6.28), rnd.uniform(0, .9)
        o = prim('box', rnd.choice(woods), (q * math.cos(a), q * math.sin(a), .5 + i * .22), (L, w, t), (rnd.uniform(-.5, .5), rnd.uniform(-.6, .6), rnd.uniform(0, 6.28)))
        for v in o.data.vertices:               # split, not sawn: one end thin, corners broken
            k = rnd.uniform(.15, .75) if v.co.x > 0 else rnd.uniform(.6, 1.15)
            v.co = Vector((v.co.x * rnd.uniform(.82, 1.08), v.co.y * k, v.co.z * k))
        bpy.ops.rigidbody.object_add(type='ACTIVE')
        o.rigid_body.friction, o.rigid_body.angular_damping, o.rigid_body.linear_damping = 1, .5, .2
        out.append(o)
    sc.rigidbody_world.point_cache.frame_end = 260
    for f in range(1, 241):
        sc.frame_set(f)
    dg = bpy.context.evaluated_depsgraph_get()
    pose = [o.evaluated_get(dg).matrix_world.copy() for o in out]
    bpy.ops.rigidbody.world_remove()
    bpy.data.objects.remove(floor)
    keepers = []
    for o, m in zip(out, pose):
        o.matrix_world = m
        if math.hypot(*m.translation[:2]) < 2.6:
            keepers.append(o)
        else:
            bpy.data.objects.remove(o)
    return keepers, (0, 0, 20), 0


def match():                                    # NO MODEL: mine. The box, half open
    c, k, w, h = mat('card', (.13, .16, .19), .9), mat('strike', (.03, .03, .033), .9), mat('match wood', (.58, .44, .27), .9), mat('match head', (.07, .045, .04), .9)
    pale = mat('label', (.50, .51, .50), .9)
    out = [prim('box', c, (0, 0, 0), (.036, .054, .016), bevel=.0008), prim('box', k, (0, -.0272, 0), (.034, .0008, .011)), prim('box', pale, (0, 0, .0082), (.022, .034, .0006))]
    out += [prim('box', pale, (.026, 0, -.0055), (.026, .050, .002)), prim('box', pale, (.0385, 0, -.001), (.0015, .050, .011)),
            prim('box', pale, (.026, -.0245, -.001), (.026, .0015, .011)), prim('box', pale, (.026, .0245, -.001), (.026, .0015, .011))]
    for i in range(7):
        y = -.0195 + i * .0065
        out += [prim('box', w, (.018, y, .001), (.028, .0032, .0032)), prim('cyl', h, (.033, y, .001), (.0027, .002, .007), (0, math.radians(90), 0), 8)]
    return out, (0, 0, -28), 0


def rock(seed, squash, col, sharp):
    import random
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1 if sharp else 3, radius=1)
    o = bpy.context.object
    rnd = random.Random(seed)
    for v in o.data.vertices:
        v.co *= rnd.uniform(.72, 1.1) if sharp else 1 + .10 * math.sin(v.co.x * 2.3 + 1) * math.cos(v.co.y * 2.9)
        v.co = Vector((v.co.x * squash[0], v.co.y * squash[1], v.co.z * squash[2]))
    if not sharp:
        bpy.ops.object.shade_smooth()
    o.data.materials.append(mat('stone', col, .85))
    return [o]


def flake():                                    # NO MODEL: mine
    return rock(4, (1.25, .22, .62), (.075, .08, .09), True), (0, 0, 12), 38


def cobble():                                   # NO MODEL: mine
    return rock(2, (1.05, .85, .75), (.23, .23, .225), False), (0, 0, 0), 0


def bench():
    path = os.path.join(SRC, 'Buildings/Bench/d0_512_A/BenchA_d0_512.blend')
    with bpy.data.libraries.load(path) as (a, b):
        names = [n for n in a.objects if n.lower().startswith('bench')]
    o = load('Buildings/Bench/d0_512_A/BenchA_d0_512.blend', names)
    for q in [q for q in o if q.type != 'MESH']:
        bpy.data.objects.remove(q)
    return [q for q in sc.objects if q.type == 'MESH'], (0, 0, 20), 0


def cloth():                                    # NO MODEL: mine. A folded rag of coat cloth, torn on one side
    from mathutils import noise
    col, out_ = ((.33, .31, .27), (.27, .26, .235), (.37, .35, .305)), []
    for k in range(3):
        m = mat(f'rag{k}', col[k], .98)
        N = 26
        w, d = .30 - .012 * k, .21 - .010 * k
        vs = []
        for i in range(N + 1):
            for j in range(N + 1):
                u, v = i / N - .5, j / N - .5
                z = .016 * k + .012 * noise.noise(Vector((u * 5, v * 5, k * 3))) + .006 * noise.noise(Vector((u * 16, v * 16, k)))
                z -= .02 * max(0, abs(v) - .40) * 10 * (abs(v) > .40)                      # the fold rolls over
                x = u * w * (1 + .05 * noise.noise(Vector((v * 6, k, 0))))
                vs.append((x, v * d + .008 * noise.noise(Vector((u * 7, k, 5))), z))
        def there(i, j):                                                                   # the torn side: teeth and one long rip
            e = N - 2 - 2.6 * abs(noise.noise(Vector((j * .55, k * 7, 1)))) * 2 - (6 if (j + 5 * k) % 11 == 4 else 0)
            return i < e
        fs = [(i * (N + 1) + j, (i + 1) * (N + 1) + j, (i + 1) * (N + 1) + j + 1, i * (N + 1) + j + 1) for i in range(N) for j in range(N) if there(i, j)]
        me = bpy.data.meshes.new('rag')
        me.from_pydata(vs, [], fs)
        me.materials.append(m)
        me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
        o = bpy.data.objects.new('rag', me)
        q = o.modifiers.new('t', 'SOLIDIFY')
        q.thickness = .007
        o.rotation_euler = (0, 0, (.0, .10, -.07)[k])
        sc.collection.objects.link(o)
        out_.append(o)
    bpy.context.view_layer.update()
    return out_, (0, 0, 24), 0


def deadwood():                                 # NO MODEL: mine. One bent dead branch with a broken fork: what he carries to the bench
    m, c = mat('dead', (.20, .165, .135), .95), mat('core', (.44, .35, .25), .9)
    pts = [(-.62, 0, .0), (-.30, .02, .05), (.02, 0, .035), (.34, -.02, .09), (.66, .01, .07)]
    r, o = (.072, .064, .058, .048, .040), []
    def seg(a, b, ra, rb):
        a, b = Vector(a), Vector(b)
        bpy.ops.mesh.primitive_cone_add(vertices=9, radius1=ra, radius2=rb, depth=(b - a).length * 1.04, location=(a + b) / 2, rotation=(b - a).to_track_quat('Z', 'Y').to_euler())
        q = bpy.context.object
        q.data.materials.append(m)
        q.data.materials.append(c)
        for p in q.data.polygons:
            if len(p.vertices) > 4:
                p.material_index = 1
        o.append(q)
    for i in range(4):
        seg(pts[i], pts[i + 1], r[i], r[i + 1])
    seg((.05, 0, .04), (.30, .06, .26), .036, .022)
    seg((-.34, .01, .05), (-.46, -.05, .20), .026, .016)
    return o, (0, 0, 16), 0


ITEMS = [bench, axe, rifle, rifle_side, stick, tin, coat, injector, flare, kindling, match, flake, cobble, cloth, deadwood]      # no log: it is hauled, never in a slot
if '--' in sys.argv:                            # only some: ... -P this.py -- stick match
    ITEMS = [f for f in ITEMS if f.__name__ in sys.argv]

# ---- one camera, one light
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))
cam.data.type = 'ORTHO'
cam.data.clip_start, cam.data.clip_end = .01, 100
sc.collection.objects.link(cam)
sc.camera = cam
D = Vector((-.32, -1, .42)).normalized()        # from a little left and above
cam.rotation_euler = (-D).to_track_quat('-Z', 'Y').to_euler()
for name, way, power, col in (('key', (-.7, -.6, 1), 4.2, (1, 1, 1)), ('rim', (.9, .5, .5), 4.5, (.80, .88, 1)), ('fill', (.5, -1, -.2), 1.1, (.9, .95, 1))):
    l = bpy.data.objects.new(name, bpy.data.lights.new(name, 'SUN'))
    l.data.energy, l.data.color, l.data.angle = power, col, .3
    l.rotation_euler = Vector(way).to_track_quat('Z', 'Y').to_euler()
    sc.collection.objects.link(l)
sc.world = bpy.data.worlds.new('w')
sc.world.use_nodes = True
sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.55, .60, .66, 1)
sc.world.node_tree.nodes['Background'].inputs[1].default_value = .55
sc.render.engine = 'BLENDER_EEVEE'
sc.eevee.use_raytracing = True
sc.render.film_transparent = True
sc.render.resolution_x = sc.render.resolution_y = 276
sc.view_settings.view_transform = 'Standard'
sc.render.image_settings.color_mode = 'RGBA'

for fn in ITEMS:
    parts, first, roll = fn()
    bpy.context.view_layer.update()
    # first a turn of its own, then the roll in the picture plane
    T = Matrix.Rotation(math.radians(roll), 4, D * -1) @ Matrix.Rotation(math.radians(first[2]), 4, 'Z')
    if fn is axe:                               # upright model: lay the blade flat to the camera
        T = Matrix.Rotation(math.radians(roll), 4, D * -1) @ Matrix.Rotation(math.radians(-90), 4, 'Z')
    if roll and fn is not axe:
        T = Matrix.Rotation(math.radians(-roll), 4, D * -1) @ Matrix.Rotation(math.radians(first[2]), 4, 'Z')
    for o in parts:
        o.matrix_world = T @ o.matrix_world
    bpy.context.view_layer.update()
    R = cam.rotation_euler.to_matrix().inverted()
    dg = bpy.context.evaluated_depsgraph_get()
    pts = [R @ (o.evaluated_get(dg).matrix_world @ v.co) for o in parts for v in o.data.vertices]
    lo, hi = Vector(map(min, zip(*pts))), Vector(map(max, zip(*pts)))
    c = (lo + hi) / 2
    cam.data.ortho_scale = max(hi.x - lo.x, hi.y - lo.y) * 1.06
    far = (hi.z - lo.z) + 1
    cam.location = R.inverted() @ Vector((c.x, c.y, hi.z + 1))
    cam.data.clip_end = far + 5
    sc.render.filepath = os.path.join(OUT, fn.__name__ + '.png')
    bpy.ops.render.render(write_still=True)
    print('#', fn.__name__, len(parts), (hi - lo)[:])
    for o in parts:
        bpy.data.objects.remove(o)
