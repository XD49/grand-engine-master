# UI-KIT-1: a picture of every piece of the build menu, and ghosts to lay into a real still. Reads Art's kit, changes nothing in it.
# blender -b --factory-startup -P ui_kit_1_render.py -- <out folder>
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
_src = open(HERE + '/ui_craft_1_render.py', encoding='utf8').read().split("for n, f in (('bench'")[0]
__file__ = HERE + '/ui_craft_1_render.py'
exec(_src)
KIT = ROOT + '/ArtSource/Buildings/TwoSides/v03/TwoSides_Kit_v03.blend'
with bpy.data.libraries.load(KIT, link=False) as (a, b):
    b.objects = [n for n in a.objects if n.startswith(('Bolted_', 'Poured_'))]
SRC = {o.name.split('.')[0]: o for o in b.objects if o}
print('# kit', sorted(SRC))
BROWN = mat('wood', (.115, .062, .038), .9, 0, .25, 6, .2)


def kit(n, x=0, y=0, yaw=0, z=0):
    o = SRC[n].copy()
    sc.collection.objects.link(o)
    o.parent = None
    o.location, o.rotation_euler, o.scale, o.hide_render = (x, y, z), (0, 0, math.radians(yaw)), (1, 1, 1), False
    return [o]


def wood(k, x=0, y=0, yaw=0):
    """grey boxes after the build's own pieces (GridWall, GridFloor): a post with arms, a plate, four steps, a box, a flat stone"""
    B = dict(wall=[((0, 0, .5), (.24, .24, 1)), ((0, 0, .47), (1, .14, .9))],
             floor=[((0, 0, .94), (1, 1, .1))],
             stair=[((0, .375 - .25 * i, (1 - .25 * i) / 2), (1, .25, 1 - .25 * i)) for i in range(4)],
             box=[((0, 0, .22), (.8, .5, .44)), ((0, 0, .47), (.84, .54, .06))],
             slab=[((0, 0, .05), (.9, .9, .1))])[k]
    m = dict(box=DARK, slab=STONE).get(k, BROWN)
    o = [box(p, s, m, bev=.012) for p, s in B]
    for q in o:
        q.matrix_world = Euler((0, 0, math.radians(yaw))).to_matrix().to_4x4()
        q.location = (x, y, 0)
    return o


def icons():
    s = sc.render.image_settings
    s.color_mode, s.color_depth, sc.view_settings.view_transform = 'RGBA', '8', 'Standard'
    FLOOR.hide_render, sc.render.film_transparent, sc.view_layers[0].material_override = True, True, None
    BG.inputs[0].default_value, BG.inputs[1].default_value = (.7, .74, .8, 1), 1.5
    old = c.matrix_world.copy(), c.data.type, c.data.sensor_fit
    c.data.type, c.data.sensor_fit = 'ORTHO', 'AUTO'
    sc.render.resolution_x = sc.render.resolution_y = 320
    I = {n: (lambda n=n: kit(n)) for n in SRC}
    I.update({'Wood_' + k: (lambda k=k: wood(k)) for k in ('wall', 'floor', 'stair', 'box', 'slab')})
    for n, f in I.items():
        obs, _ = since(f)
        bpy.context.view_layer.update()
        P = [o.matrix_world @ V(k) for o in obs for k in o.bound_box]
        mid = sum(P, V()) / len(P)
        E_ = Euler((math.radians(90 - 24), 0, math.radians(-32)))
        R = E_.to_matrix()
        c.data.ortho_scale = 1.08 * max(max(abs((R.inverted() @ (p - mid))[i]) for p in P) for i in (0, 1)) * 2
        c.location, c.rotation_euler = mid + R @ V((0, 0, 30)), E_
        sc.render.filepath = f'{OUT}/icon_{n}.png'
        bpy.ops.render.render(write_still=True)
        for o in obs:
            o.hide_render = True
    c.data.type, c.data.sensor_fit = old[1:]
    c.location, c.rotation_euler = (0, 0, 2.3), (math.radians(90 - 16), 0, 0)
    c.data.angle = math.radians(60)
    sc.render.resolution_x, sc.render.resolution_y = 1920, 1080


# a corner of a hut right of the fire: what stands, and what he is about to set
Y = -12
d = lambda i, X=2.2, Z=7.4: (X + i * math.cos(math.radians(Y)), Z + i * math.sin(math.radians(Y)))
SCENES = dict(
    steel=lambda: kit('Bolted_Wall_1x2', *d(0), Y) + kit('Bolted_Wall_1x2', *d(1), Y),
    steel_g=lambda: kit('Bolted_Window_1x2', *d(2), Y),
    wood=lambda: wood('wall', *d(0), Y) + wood('wall', *d(1), Y),
    wood_g=lambda: wood('wall', *d(2), Y),
    pour=lambda: kit('Poured_Wall_Plain_2x3', *d(.5, 2.2, 8.4), Y),
    pour_g=lambda: kit('Poured_Wall_Plain_1x3', *d(2, 2.2, 8.4), Y))
if not ONLY or 'icons' in ONLY:
    icons()
for n, f in SCENES.items():
    if not ONLY or n in ONLY:
        obs, _ = since(f)
        shots(n, obs, {})
