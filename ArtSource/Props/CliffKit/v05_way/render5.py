# blender -b --factory-startup -P render5.py -- <out folder>      a 72 m line with one hand way, A or B, from 150 m at the true view, and close
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
OUT = sys.argv[-1]; os.makedirs(OUT, exist_ok=True); D = {}
for f in (H+"/CliffWay_v05.blend", H+"/../v04_ledge/CliffLedge_v04.blend", H+"/../v03_hand/CliffHand_v03.blend", H+"/../v02/CliffSteep_v02.blend"):
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects})
seen = set()
for o in [o for o in D.values() if len(o.data.materials)]:
    m = o.data.materials[0]
    if m.name not in seen: seen.add(m.name); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0): o = D[n if n.startswith("Cliff") else ("Cliff_" if n[:4] == "Hand" else "Cliff_Steep_")+n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
FOGD = [k.inputs[1] for k, _ in FOG]
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
def line(k):
    L = {"A": [["End_L", "B", "Ledge_6", "A", None, "C", "B", "Ledge_6", "End_R"], ["End_L", "C", "B", "Ledge_4", None, "A", "Ledge_4", "C", "End_R"], ["End_L", "Top_D", "A", "Top_E", None, "Top_D", "B", "Top_E", "End_R"]]}["A"]
    for r in range(3):
        for i, n in enumerate(L[r]): put(n or f"Hand_{k}{r+1}", 8*i-32, 2*r, 8*r)
    put("Hand_Cone_"+k)
R = lambda x, y: (setattr(sc.render, "resolution_x", x), setattr(sc.render, "resolution_y", y))
for k in "AB":
    line(k); body(8.5, -4, .3); R(1600, 900); day(); look((-14, -150, 3), (0, 0, 12), 60); shoot(f"{OUT}/{k}_far150_eye.png"); look((-14, -75, 3), (0, 0, 12), 60); shoot(f"{OUT}/{k}_far75_eye.png"); look((-14, -150, 3), (0, 0, 12), 22); shoot(f"{OUT}/{k}_far150.png")
    R(1600, 1200); look((-5, -27, 3), (0, 2, 11), 62); shoot(f"{OUT}/{k}_near.png"); look((-7, -14, 2.2), (0, 1, 4.5), 55); shoot(f"{OUT}/{k}_foot.png")
    fire.location = (6, -7, .7); light("night", 900); look((-5, -27, 3), (0, 2, 11), 62); shoot(f"{OUT}/{k}_night.png"); clear()
R(900, 960)
for n in [f"Hand_{k}{r}" for k in "AB" for r in (1, 2, 3)]: put(n); body(-3.2, -3.4, .3); day(); look((-6, -19, 6), (0, 1, 4.0), 32); shoot(f"{OUT}/{n}.png"); clear()
