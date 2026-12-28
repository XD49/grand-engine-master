# UI-RADAR-3: the charger of the first raid comes at him, for the strip of what the map hides. Reads Art's model, changes nothing in it.
# blender -b --factory-startup -P ui_radar_3_render.py -- <out folder>
import sys, os
sys.dont_write_bytecode = True
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
__file__ = ROOT + '/ArtSource/Props/SleeperSite/charger_v01/render_charger.py'
_n, __name__ = __name__, 'lib'
exec(open(__file__, encoding='utf-8').read())
#        name, metres from its brow to him, how bright the vent is
for n, d, glow in (('walk', 26, 2), ('windup', 20, 60), ('charge', 10, 40), ('hit', 1.2, 40)):
    clear()
    frost(0)
    ground(3, False)
    pose = dict(CH.STAND)
    if n != 'walk':
        pose['at'] = (0, 0, .42)                                    # it lowers on its legs
    s, c, ax, J = CH.build(pose)
    put(s)
    y = c.y - d
    man(-.62, y, math.pi)
    air('game')
    fogsync()
    lamp(c + ax * .5, glow)
    R(1280, 720)
    persp((.35, y - 3.4, 2.1), (.15, y + 4, 1.25), 66)
    shoot(f'{OUT}/{n}.png')
