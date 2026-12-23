# blender -b --factory-startup -P render4.py -- <out folder>      the 48 m line with hand way, ledges, new tops and both ends; ledges never straight above each other
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
OUT = sys.argv[-1]; os.makedirs(OUT, exist_ok=True); D = {}
for f in (H+"/CliffLedge_v04.blend", H+"/../v03_hand/CliffHand_v03.blend", H+"/../v02/CliffSteep_v02.blend"):
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects})
seen = set()
for o in [o for o in D.values() if len(o.data.materials)]:
    m = o.data.materials[0]
    if m.name not in seen: seen.add(m.name); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0): o = D[n if n.startswith("Cliff") else ("Cliff_" if n[:4] == "Hand" else "Cliff_Steep_")+n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
FOGD = [k.inputs[1] for k, _ in FOG]
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
G = [["End_L", "Hand_1", "B", "Ledge_6", "C", "End_R"], ["End_L", "Hand_2", "C", "A", "Ledge_4", "End_R"], ["End_L", "Hand_3", "Top_E", "Ledge_2", "Top_D", "End_R"]]
def line():
    for r in range(3):
        for i, n in enumerate(G[r]): put(n, 8*i-20, 2*r, 8*r)
line(); body(1, -3, .3); body(3.4, 1.2, .5).location.z = 5.6; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
day(); look((-14, -150, 3), (0, 0, 12), 60); shoot(OUT+"/far150_eye.png"); look((-14, -150, 3), (0, 0, 12), 22); shoot(OUT+"/far150.png")
look((-8, -46, 5), (0, 2, 11), 58); shoot(OUT+"/line.png"); look((-3, -15, 3), (5, 1, 7), 55); shoot(OUT+"/near.png")
fire.location = (2.5, -5, .7); light("night", 900); look((-3, -20, 2.0), (4, 2, 8), 60); shoot(OUT+"/night.png"); clear()
sc.render.resolution_x, sc.render.resolution_y = 900, 960
for n in ("Ledge_6", "Ledge_4", "Ledge_2", "Top_D", "Top_E"): put(n); body(-3.2, -3.4, .3); day(); look((-6, -19, 6), (0, 1, 4.0), 32); shoot(f"{OUT}/{n}.png"); clear()
