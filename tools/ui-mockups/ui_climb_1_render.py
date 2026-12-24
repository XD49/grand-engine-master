# UI-CLIMB-1: the rock of ART-CLIFF-4 from the game's camera distance. Reads Art's kit, changes nothing in it.
# blender -b --factory-startup -P ui_climb_1_render.py -- <out folder> [quick]
import sys, os, math
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
KIT = ROOT + '/ArtSource/Props/CliffKit/v08_game'
sys.path.insert(0, KIT)
import render8 as K
from render8 import V, np, sc, body, light, look, shoot, scene, ground
OUT, QUICK = K.OUT, 'quick' in sys.argv
import bpy
sc.render.resolution_x, sc.render.resolution_y = (960, 540) if QUICK else (1920, 1080)
sc.eevee.taa_render_samples = 16 if QUICK else 48
scene('A')
bpy.context.view_layer.update()


def cast(o, d):
    ok, p, n, *_ = sc.ray_cast(bpy.context.evaluated_depsgraph_get(), V(o), V(d))
    return (p, n) if ok else (None, None)


X = -8.3
print('PROFILE', [(z / 2, round(cast((X, -30, z / 2), (0, 1, 0))[0].y, 2)) for z in range(2, 50)])
front = lambda x, z: cast((x, -30, z), (0, 1, 0))[0]
light('day')


def man(x, y, turn, lie=False):
    top = cast((x, y, 40), (0, 0, -1))[0]
    b = body(x, y, turn)
    b.location.z = top.z
    if lie:
        b.rotation_euler = (math.radians(84), 0, turn)
        b.location.z = top.z + .13
    return b, top


# 1 on the way, between two rests
p = front(X, 9.4)
print('HANG', p)
look(p + V((.35, -2.5, 1.15)), p + V((.25, .3, .38)))
shoot(OUT + '/climb_day.png')
light('night')
K.fire.location = p + V((1.9, -2.4, -1.2))
light('night', 170)
shoot(OUT + '/climb_night.png')
light('day')
# 2 on the rest at 11.9
y = next(q for q in np.arange(-2, 12, .1) if (cast((X, q, 13.6), (0, 0, -1))[0] or V((0, 0, 0))).z > 11.5)
b, top = man(X, float(y) + .75, math.pi)
print('REST', top)
look(top + V((.55, -2.9, 2.1)), top + V((.4, .8, 1.15)))
shoot(OUT + '/rest_day.png')
bpy.data.objects.remove(b); K.OBJ.remove(b) if b in K.OBJ else None
# 3 on the snow at the foot, after a fall
b, top = man(-3.4, -5.2, math.radians(115), True)
print('FOOT', top)
look(top + V((.9, -3.1, 2.1)), top + V((.2, 1.2, .55)))
shoot(OUT + '/fell_day.png')
bpy.data.objects.remove(b)
# 4 he looks at the hand way from the foot, 12 m and 25 m away
for n, (bx, by) in dict(near=(-6.4, -13.), mid=(-3., -26.)).items():
    b, top = man(bx, by, math.pi)
    d = (V((-8, 4, 12)) - top).normalized()
    look(top + V((.9, -4.0, 2.2)), top + V((-.35 if n == 'near' else -.6, 6, 5.2 if n == 'near' else 3.6)))
    shoot(f'{OUT}/foot_{n}_day.png')
    if n == 'near':
        light('night'); K.fire.location = top + V((-1.0, 1.4, 1.1)); light('night', 700)
        shoot(OUT + '/foot_near_night.png'); light('day')
    bpy.data.objects.remove(b)
