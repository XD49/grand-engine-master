# blender -b --factory-startup -P render_signs3.py -- <out> close|40|far [chute|camp] [distances]      ART-SIGN-3 stills, old cloth (v02) and new. Blender, not the game
import sys, os, math; HM = os.path.dirname(os.path.abspath(__file__)); ARG3 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HM, HM+"/../v02"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[ARG3[0], "none"]
from render_signs2 import *; OLD = dict(signs2.SIGN2); ON = dict(signs2.NAME2); import signs3, torn; NEW, NN = signs2.SIGN2, signs2.NAME2
fm3 = MT6[3]; CM = {"Cloth_Torn_A": torn.material("Cloth_Torn_A", fm3)}; os.makedirs(OUT, exist_ok=True)
def lay3(k, new=True, turn=0., far=False, slope=0.):
    signs2.SIGN2, signs2.NAME2 = (NEW, NN) if new else (OLD, ON); lay2(k, turn, far, slope)
    if k and new: o = signs3.cloth3(k, CM, sc.collection.objects.link, far); o.matrix_world = Matrix.Rotation(math.radians(turn), 4, "Z") @ o.matrix_world; OBJ.append(o)
    bpy.context.view_layer.update()
def air3(k):
    air2(k); a, c = MT6[3].node_tree, CM["Cloth_Torn_A"].node_tree
    for n in a.nodes:
        q = c.nodes.get(n.name)
        if q and n.type == "VALUE": q.outputs[0].default_value = n.outputs[0].default_value
        if q and n.type == "EMISSION": q.inputs[0].default_value = n.inputs[0].default_value; q.inputs[1].default_value = n.inputs[1].default_value
W3 = ARG3[1]; K3 = [q for q in ("chute", "camp") if q in ARG3] or ["chute", "camp"]; D3 = [int(q) for q in ARG3[2:] if q.isdigit()]
if W3 == "close":
    C = dict(camp=(5, (2.6, -1.4), dict(front=((-1.6, -4.2, 1.8), (.05, .4, 1.05), 60), tear=((1.3, -1.9, 1.55), (.75, .6, 1.15), 50), wind=((-4.2, 5.6, 2.2), (0, .8, .9), 55))), chute=(0, (-1.7, -.9), dict(front=((-3.0, -5.6, 1.9), (.4, -.3, 2.5), 60), tear=((-.6, -3.2, 1.75), (.6, -.5, 2.5), 60), side=((5.2, -2.0, 1.8), (.4, -.3, 2.4), 60))))
    for k in K3:
        for new in (0, 1):
            sl, man, cams = C[k]; lay3(k, new, slope=sl); b = body(*man, .4); b.location.z = -math.tan(math.radians(sl))*man[0]; air3("clear")
            for n, (c, t, f) in cams.items(): aim((c[0], c[1], c[2]-math.tan(math.radians(sl))*c[0]*.8), t, f); shoot(f"{OUT}/{k}_{n}_{new}.png")
if W3 == "40":
    lay3(None); air3("game"); aim((0, -40, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/n40.png"); a = px(f"{OUT}/n40.png")
    for k in K3:
        for new in (0, 1):
            C = []
            for t in ALL[::2]: lay3(k, new, t); air3("game"); aim((0, -40, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/d40_{k}_{new}_{t:g}.png"); m = np.abs(a-px(f"{OUT}/d40_{k}_{new}_{t:g}.png")) >= 3; C.append((int(m.sum()), int(np.ptp(np.nonzero(m)[0]))+1))
            print("COUNT", k, "new" if new else "old", "40 m, 8 sides, (pixels, tall):", C)
if W3 == "far":
    for k in K3:
        O = {}
        for t in ALL:
            for f in (0, 1):
                lay3(k, True, t, bool(f)); air3("game")
                for d in D3: aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/f_{k}_{d}_{t:g}_{f}.png")
            for d in D3: O.setdefault(d, []).append(change(f"{OUT}/f_{k}_{d}_{t:g}_0.png", f"{OUT}/f_{k}_{d}_{t:g}_1.png")[2])
        for d in D3: print("FAR", k, d, "m:", " ".join("%.1f" % q for q in O[d]), "worst %.1f" % max(O[d]), "over 3:", sum(q > 3 for q in O[d]))
if W3 == "slope":                                                      # the camp on 5, 8 and 12 degrees, the hill rising to its left; and how far its snow and posts stand off the ground
    for sl in (5, 8, 12):
        lay3("camp", True, slope=sl); g = math.tan(math.radians(sl)); H = lambda x, y: -g*x+.10*math.sin(x*.9+y*.35); air3("clear"); w = next(o for o in OBJ if o.name.startswith("Sign_Camp3_Snow")); E_ = [v.co for v in w.data.vertices if v.co.z < -.3]
        print("SLOPE", sl, "snow edge over the ground: most %.2f m" % max(v.z-H(v.x, v.y) for v in E_), "| ends at x", round(min(v.x for v in E_), 1), round(max(v.x for v in E_), 1), "| ground at the posts", [round(H(x, .6), 2) for x in (-1.55, 1.42)])
        for n, c, t in (("front", (-2.0, -7.5, 1.9), (.2, .3, .7)), ("wind", (3.5, 7.5, 1.9), (.2, .5, .6))): b = body(2.9, -1.6, .4); b.location.z = H(2.9, -1.6); aim((c[0], c[1], c[2]+H(c[0], c[1])), t, 65); shoot(f"{OUT}/sl{sl}_{n}.png")
