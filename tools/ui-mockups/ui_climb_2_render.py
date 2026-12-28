# UI-CLIMB-1, second round: way A with the notch of ART-CLIFF-1e (twice as big) and today's cone, from where the player stands, in the game's own fog. Reads Art's kit, changes nothing in it.
# blender -b --factory-startup -P ui_climb_2_render.py -- <out folder> [old]
import sys, os, math
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
sys.path.insert(0, ROOT + '/ArtSource/Props/CliffKit/v12_sign')
import sign as G
from sign import V, sc, body, light, air, shoot, show, OUT
import bpy
aim = G.aim
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
sc.eevee.taa_render_samples = 48
WAY = V((-8, 4, 12))


def man(x, y, turn):
    top = sc.ray_cast(bpy.context.evaluated_depsgraph_get(), V((x, y, 40)), V((0, 0, -1)))[1]
    b = body(x, y, turn)
    b.location.z = top.z
    bpy.context.view_layer.update()
    return b, top


def view(name, x, y, kind, to=None, fire=0, up=5.2):
    """over his shoulder. to None: at the way, else a point beside it, so the way is not in the middle"""
    b, top = man(x, y, math.pi)
    air(kind)
    if fire:
        G.R8.fire.location = top + V((-1.0, 1.4, 1.1))
        light('night', fire)
    d = ((V(to) if to else WAY) - top)
    d.z = 0
    d.normalize()
    s = V((d.y, -d.x, 0))
    aim(top - d * 4.0 + s * .9 + V((0, 0, 2.2)), top + d * 10 + s * .35 + V((0, 0, up)))
    shoot(f'{OUT}/{name}.png')
    if b in G.OBJ:
        G.OBJ.remove(b)
    bpy.data.objects.remove(b)


for n in ((0,) if 'old' in sys.argv + G.A12 else (1, 0)):
    show('A', n, 0)
    bpy.context.view_layer.update()
    t = 'new' if n else 'old'
    if n:
        view('foot13_day', -6.4, -13., 'game', up=8.5)
        view('foot26_day', -3., -26., 'game', up=5)
        view('foot13_night', -6.4, -13., 'night', fire=700, up=8.5)
        view('foot25_night', -3., -25., 'night', up=5)
    for m in (60, 90, 120, 150):
        view(f'far{m}_{t}', 14., -float(m), 'game', to=(6, 4, 12), up=3.2 if m > 60 else 4)
