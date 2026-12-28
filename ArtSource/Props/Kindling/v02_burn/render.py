# blender -b --factory-startup -P render.py -- <out folder>      the stages side by side, day and night (night: only their own glow and a weak moon, then firelight)
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *; import kindling_burn as B
O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); K = B.K; FM, BM = K.material(), B.material()
for m in (FM, BM): fog(m, m.node_tree.nodes["Principled BSDF"])
def put(o, x, y=0, yaw=.4): sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, -.01); o.rotation_euler = (0, 0, yaw); return o
def rod(x):                                                               # what the game draws today for a hot piece: one straight charred rod, 0.5 m long, 2 cm thick
    n = 6; vs = [(z*.25, math.cos(i*math.tau/n)*.01, .012+math.sin(i*math.tau/n)*.01) for z in (-1, 1) for i in range(n)]; me = bpy.data.meshes.new("rod"); me.from_pydata(vs, [], [(i, (i+1) % n, n+(i+1) % n, n+i) for i in range(n)]+[tuple(range(n-1, -1, -1)), tuple(range(n, 2*n))]); me.materials.append(flat("char", (.012, .011, .011))); return put(bpy.data.objects.new("rod", me), x)
def row(h): put(K.build("Kindling_Heap"+h, FM), -1.5); [put(B.build(h, g, BM), x) for g, x in (("Lit", -.75), ("Half", 0), ("Embers", .75), ("Cold", 1.5))]
for h in "AB":
    clear(); row(h); fire.location = (0, -1.9, .6)
    for lt in ("day", "night"): light(lt, 60 if lt == "night" else 75); look((0, -2.9, 1.9), (0, 0, .05), 42); shoot(f"{O}/row_{h}_{lt}.png", (60, 380, 1860, 760))
for i, g in enumerate(("Lit", "Half", "Embers", "Cold")):
    clear(); put(B.build("A", g, BM), 0); fire.location = (-.6, -1.2, .5)
    for lt in ("day", "night"): light(lt, 25 if lt == "night" else 75); look((0, -1.15, .95), (0, 0, .05), 28); shoot(f"{O}/close_{g}_{lt}.png", (420, 200, 1500, 960))
clear(); rod(-.35); put(B.build("A", "Half", BM), .35); light("day", 75); look((0, -1.7, 1.2), (0, 0, .05), 42); shoot(f"{O}/rod_day.png", (460, 380, 1460, 760))
