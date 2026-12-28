# blender -b --factory-startup -P render_signs2.py -- <out folder> close|count|far [distances]      ART-SIGN-2 stills. Blender, not the game
import sys, os, math; HK = os.path.dirname(os.path.abspath(__file__)); ARG2 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HK, HK+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[ARG2[0]]
from render_signs import *; import signs2, numpy as np
ALL = [22.5*i for i in range(16)]
def lay2(k, turn=0., far=False, slope=0.):
    """slope = degrees, rising to the left of the find (across the wind)"""
    clear(); RW.ground_(); g = math.tan(math.radians(slope))
    if slope:
        for v in OBJ[-1].data.vertices: v.co.z += -g*v.co.x+.10*math.sin(v.co.x*.9+v.co.y*.35)
    n0 = len(OBJ)
    if k and far: OBJ.extend(signs2.far2(k, SRC, MT6, sc.collection.objects.link))
    elif k:
        T, props, f = signs2.make2_(k, MT6, sc.collection.objects.link); OBJ.extend(T)
        for n, p, t in props:
            if n == "FIRE":
                m0 = len(OBJ); RW.camp(*p)
                for o in OBJ[m0:]:
                    if o.type == "MESH" and "Ember" in o.name: o.hide_render = True
                    elif o.type == "MESH": q = o.data.materials[0].node_tree; b = q.nodes["Principled BSDF"]; l = b.inputs["Base Color"].links[0]; h = q.nodes.new("ShaderNodeHueSaturation"); h.inputs["Value"].default_value = .35; h.inputs["Saturation"].default_value = .4; q.links.new(l.from_socket, h.inputs["Color"]); q.links.new(h.outputs[0], b.inputs["Base Color"])
            else: o = SRC[n].copy(); o.parent = None; o.matrix_world = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"); sc.collection.objects.link(o); OBJ.append(o)
    Q = Matrix.Rotation(math.radians(turn), 4, "Z")
    for o in OBJ[n0:]: o.matrix_world = Q @ o.matrix_world
    bpy.context.view_layer.update()
R(1920, 1080); W = ARG2[1]; KK = [q for q in ("wing", "chute", "camp") if q in ARG2] or ["wing", "chute", "camp"]
if W == "close":
    for k, sl, man, C in (("wing", 0, (-2.6, -1.6), dict(front=((-3.4, -7.0, 1.9), (.3, 0, .9)), end=((8.0, -3.5, 1.9), (0, 0, .9)), find=((1.7, -3.6, 1.6), (.4, -.6, .4)))), ("camp", 5, (2.6, -1.4), dict(front=((-2.6, -5.6, 2.0), (.0, .2, .8)), wind=((-5.5, 7.0, 2.4), (0, .8, .7)), side=((-7.5, .2, 1.9), (0, .9, .7)), find=((1.3, -3.4, 1.7), (-.1, -.2, .5))))):
        lay2(k, slope=sl); b = body(*man, .4); b.location.z = -math.tan(math.radians(sl))*man[0]; air2("clear")
        for n, (c, t) in C.items(): aim((c[0], c[1], c[2]-math.tan(math.radians(sl))*c[0]*.8), t, 60); shoot(f"{OUT}/{k}_{n}.png")
DD = [int(q) for q in ARG2[2:] if q.isdigit()]
if W == "count":
    for d in DD:
        lay2(None); air2("game"); aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/n_{d}.png"); a = px(f"{OUT}/n_{d}.png")
        for k in ("wing", "camp"):
            C = []
            for t in ALL[::2]: lay2(k, t); air2("game"); aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/c_{k}_{d}_{t:g}.png"); m = np.abs(a-px(f"{OUT}/c_{k}_{d}_{t:g}.png")) >= 3; C.append((int(m.sum()), int(np.ptp(np.nonzero(m)[0]))+1 if m.any() else 0))
            print("COUNT", k, d, "m, 8 sides, (pixels, tall):", C)
if W == "far":
    for k in KK:
        O = {}
        for t in ALL:
            for f in (0, 1):
                lay2(k, t, bool(f)); air2("game")
                for d in DD: aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/f_{k}_{d}_{t:g}_{f}.png")
            for d in DD: O.setdefault(d, []).append(change(f"{OUT}/f_{k}_{d}_{t:g}_0.png", f"{OUT}/f_{k}_{d}_{t:g}_1.png")[2])
        for d in DD: print("FAR", k, d, "m:", " ".join("%.1f" % q for q in O[d]), "worst %.1f" % max(O[d]), "over 3:", sum(q > 3 for q in O[d]))
