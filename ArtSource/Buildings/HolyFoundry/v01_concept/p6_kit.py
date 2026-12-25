# The kit: twelve pieces, on two shelves. A dead soldier (0.9 m high as he sits) stands by for size. Also writes where each piece is in the frame, for the labels.
import sys, os, json; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from kit import *
from bpy_extras.object_utils import world_to_camera_view as wv
O = sys.argv[sys.argv.index("--")+1]; G = ground(); land(lambda X, Y: .10*fbm(X, Y, 9, 4), -130, 130, -60, 200, 400, 400, G, lambda X, Y: 0*X+.12); dd = dead(); rd = raider()
def shelf(tag, P, cam_, to, fov, size, soldier, fires):
    objs = []; lab = []
    for n, b, x, y, a in P: o = b.build(n); o.location = (x, y, -.05); o.rotation_euler = (0, 0, a); objs.append(o); lab.append((n, x, y, [round(d, 1) for d in o.dimensions], len(b.f)))
    objs += [put(dd[1], (x, y, h_), a) for x, y, h_, a in soldier]+[fire(p, e, 1.5) for p, e in fires]; light("day", .0016, 0, 1, 0, 1.); r.resolution_x, r.resolution_y = size; look(cam_, to, fov); bpy.context.view_layer.update(); J = [(n, round(wv(sc, cam, V((x, y, 0))).x, 4), round(1-wv(sc, cam, V((x, y-3, 0))).y, 4), d, f) for n, x, y, d, f in lab]; json.dump(J, open(f"{O}/6{tag}.json", "w")); shoot(f"{O}/6{tag}.png"); [bpy.data.objects.remove(o) for o in objs]
shelf("a", [("gate", gate(), -58, 40, .10), ("stack", stack(), -31, 40, 0), ("crane", crane(), -13, 44, .75), ("pylon", pylon(), 6, 40, .1), ("furnace", furnace(), 27, 40, -.10), ("wall", wall(), 49, 40, -.14), ("bridge", bridge(), 70, 40, -.2)], (6, -72, 17), (6, 40, 14.5), 33, (2400, 900), [(-44, 33, -.05, .2), (15.5, 32, -.05, .2)], [((27, 33, 5), 6000), ((-58, 38, 3), 6000)])
shelf("b", [("shrine", shrine(), -18.5, 10, .12), ("cables", cables(), -4, 11, .08), ("pipe", pipe(), 11.5, 10.5, -.08), ("lamp", lamp(), 19.6, 10, .5), ("mule", mule(), 23, 9, -.4), ("strider", strider(), 27.4, 10, -.3)], (4.5, -40, 6.5), (4.5, 10, 3.0), 22, (2400, 760), [(-13.6, 6.5, -.02, .2), (30.6, 8.6, -.02, .2)], [((-18.6, 7.6, 1.8), 70), ((19.2, 8.5, 4.4), 120)])
