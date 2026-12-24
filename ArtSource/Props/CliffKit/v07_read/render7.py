# blender -b --factory-startup -P render7.py -- <out folder> [far]      before (v05) and after (v07) at the game's 70 degrees, and way B close
import sys, os; A7 = sys.argv[sys.argv.index("--")+1:]; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
OUT = A7[0]; os.makedirs(OUT, exist_ok=True); D = {}
for tag, f in (("new", H+"/CliffRead_v07.blend"), ("old", H+"/../v05_way/CliffWay_v05.blend"), ("", H+"/../v04_ledge/CliffLedge_v04.blend"), ("", H+"/../v06_top/CliffTop_v06.blend"), ("", H+"/../v02/CliffSteep_v02.blend")):
    with bpy.data.libraries.load(f) as (s, d): names = list(s.objects); d.objects = names[:]
    D.update({tag+n: o for n, o in zip(names, d.objects)})
seen = set()
for o in [o for o in D.values() if len(o.data.materials)]:
    m = o.data.materials[0]
    if m not in seen: seen.add(m); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0): o = D[n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
FOGD = [k.inputs[1] for k, _ in FOG]
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
def line(k, tag):
    L = [["End_L", "B", "C", "A", None, "C", "B", "Ledge_6", "End_R"], ["End_L", "C", "B", "A", None, "A", "Ledge_4", "C", "End_R"], ["End_L", "Top_D", "Top_A", "Top_E", None, "Top_D", "Top_B", "Top_E", "End_R"]]       # two plain pieces each side in row 1
    for r in range(3):
        for i, n in enumerate(L[r]): put(f"{tag}Cliff_Hand_{k}{r+1}" if n is None else "Cliff_Steep_"+n, 8*i-32, 2*r, 8*r)
    put(f"{tag}Cliff_Hand_Cone_{k}")
R = lambda x, y: (setattr(sc.render, "resolution_x", x), setattr(sc.render, "resolution_y", y))
for k in "AB":
    for tag in ("old", "new"):
        line(k, tag); body(8.5, -4, .3); R(1600, 900); day()
        for d in (150, 75): look((-14, -d, 3), (0, 0, 12), 70); shoot(f"{OUT}/{k}_{tag}_{d}.png")
        if tag == "new" and "far" not in A7:
            R(1600, 1200); look((-5, -27, 3), (0, 2, 11), 62); shoot(f"{OUT}/{k}_near.png"); look((-10, -13, 14), (0, 3, 13), 60); shoot(f"{OUT}/{k}_mid.png")
            fire.location = (6, -7, .7); light("night", 900); look((-5, -27, 3), (0, 2, 11), 62); shoot(f"{OUT}/{k}_night.png")
        clear()
if "far" not in A7:
    R(900, 960); day()
    for n in ("B1", "B2", "B3"): put("newCliff_Hand_"+n); body(-3.2, -3.4, .3); look((-6, -19, 6), (0, 1, 4.0), 32); shoot(f"{OUT}/{n}.png"); clear()
