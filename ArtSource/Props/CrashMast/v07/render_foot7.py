# blender -b --factory-startup -P render_foot7.py -- <out> foot S <rise> <degrees ...>      ART-MAST-6: the mast's foot on an even slope, no flat place under it. Blender, not the game
import sys, os; HF6 = os.path.dirname(os.path.abspath(__file__)); AF = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HF6, HF6+"/../v06"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AF[0], "none", AF[2], AF[3]]
from render_mast6 import *; from mathutils.bvhtree import BVHTree; import mast7; MODE6[0] = 1; TOP = 40.
for A in AF[4:]:
    a = float(A); g = math.tan(math.radians(a)); clear(); H = lambda x, y: g*y+.05*math.sin(x*.7+y*.4); N = 81; q = [(-60+1.5*i, -60+1.5*j) for i in range(N) for j in range(N)]
    me = bpy.data.meshes.new("slope"); me.from_pydata([(x, y, H(x, y)) for x, y in q], [], [(i*N+j, i*N+N+j, i*N+N+j+1, i*N+j+1) for i in range(N-1) for j in range(N-1)]); me.materials.append(MATS["snow"]); o = bpy.data.objects.new("slope", me); sc.collection.objects.link(o); OBJ.append(o)
    T = mk(LK5, RI5, MT, sc.collection.objects.link)[0]; mast7.foot7(T); OBJ.extend(T); bpy.context.view_layer.update()
    w = next(o for o in T if "Snow" in o.name); E = {}
    for e in w.data.polygons:
        for k in e.edge_keys: E[k] = E.get(k, 0)+1
    R_ = [w.data.vertices[i].co for k, n in E.items() if n == 1 for i in k]; print("FOOT", LK5, RI5, A, "deg | ground under the skid's front end %.2f m below it, over its back end %.2f m" % (-.17-H(0, -2.3), H(0, 2.0)), "| foot snow's rim off the ground: highest %.2f lowest %.2f" % (max(v.z-H(v.x, v.y) for v in R_), min(v.z-H(v.x, v.y) for v in R_)), "| ground 15 m behind %.1f" % H(0, 15), "| rim x", round(min(v.x for v in R_), 1), round(max(v.x for v in R_), 1), "y", round(min(v.y for v in R_), 1), round(max(v.y for v in R_), 1))
    st_ = [v.co for v in T[0].data.vertices]; print("STAY", LK5, RI5, A, "deg | the wire's end under (-) or over the ground:", " ".join("%s %.2f" % (n, min([v.z-H(v.x, v.y) for v in st_ if f(v)] or [9])) for n, f in (("back", lambda v: v.y > 9), ("right", lambda v: v.x > 9), ("left", lambda v: v.x < -9))))
    b = body(3.2, -1.2, .4); b.location.z = H(3.2, -1.2)
    for o in OBJ: o.location.z += TOP          # out of the thick air near z = 0
    air("clear"); sync6()
    for n, c, l, f in (("side", (-8.5, -.6, 1.6), (0, .1, .7), 55), ("low", (-5.2, -7.0, 1.7), (0, 0, .9), 55), ("all", (-26, -4, 5), (0, 3, 6.5), 60)): aim((c[0], c[1], c[2]+H(c[0], c[1])*(n != "all")+TOP), (l[0], l[1], l[2]+TOP), f); shoot(f"{OUT}/{LK5}{RI5}_{A}_{n}.png")
