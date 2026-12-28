# blender -b --factory-startup -P render3.py -- <out folder>      a 24 m line, three rows: steep, hand way, steep; then the same hand way in a 72 m line
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
OUT = sys.argv[-1]; os.makedirs(OUT, exist_ok=True); D = {}
for f in (H+"/CliffHand_v03.blend", H+"/../v02/CliffSteep_v02.blend"):
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects})
seen = set()
for o in [o for o in D.values() if len(o.data.materials)]:
    m = o.data.materials[0]
    if m.name not in seen: seen.add(m.name); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0): o = D[n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
FOGD = [k.inputs[1] for k, _ in FOG]
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
def line(cols):
    for r in range(3):
        for i in cols:
            if i == 0: put(f"Cliff_Hand_{r+1}", 0, 2*r, 8*r)
            elif abs(i) == cols[-1] and len(cols) > 3: put("Cliff_Steep_End_"+"LR"[i > 0], 8*i, 2*r, 8*r)
            else: put("Cliff_Steep_"+"ABC"[(i+r) % 3], 8*i, 2*r, 8*r)
sc.render.resolution_x, sc.render.resolution_y = 1600, 1200
line([-1, 0, 1]); body(4.6, -3, .3); day(); look((-4, -20, 2.0), (0, 2, 10.0), 68); shoot(OUT+"/near20.png"); look((-6, -9, 2.2), (.3, 1, 4.5), 55); shoot(OUT+"/close.png")
fire.location = (2, -5, .7); light("night", 900); look((-4, -20, 2.0), (0, 2, 8), 60); shoot(OUT+"/night20.png"); clear()
line(list(range(-4, 5))); body(4.6, -3, .3); sc.render.resolution_x, sc.render.resolution_y = 1600, 900
day(); look((-14, -150, 3), (0, 0, 13), 60); shoot(OUT+"/far150_eye.png"); look((-14, -150, 3), (0, 0, 12), 22); shoot(OUT+"/far150.png"); clear()
sc.render.resolution_x, sc.render.resolution_y = 900, 960
for n in (1, 2, 3): put(f"Cliff_Hand_{n}"); body(-3.2, -3.0, .3); day(); look((-6, -19, 6), (0, 1, 4.0), 32); shoot(f"{OUT}/Hand_{n}.png"); clear()
