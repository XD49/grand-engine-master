# blender -b --factory-startup -P render2.py -- <out folder> [part]
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
a = sys.argv[sys.argv.index("--")+1:]; OUT = a[0]; os.makedirs(OUT, exist_ok=True); PART = a[1] if len(a) > 1 else ""; P = "Cliff_Steep_"
with bpy.data.libraries.load(H+"/CliffSteep_v02.blend") as (s, d): d.objects = [n for n in s.objects]
D = {o.name: o for o in d.objects}; seen = set()
for o in [o for o in D.values() if len(o.data.materials)]:
    m = o.data.materials[0]
    if m.name not in seen: seen.add(m.name); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0, yaw=0): o = D[P+n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z); o.rotation_euler = (0, 0, math.radians(yaw)); return o
FOGD = [k.inputs[1] for k, _ in FOG]
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
C = math.cos(math.pi/4)
def cliff():
    """three rows: end, A, shelves, B, outer corner, C, inner corner, A, end"""
    for r in range(3):
        k = 2*r; z = 8*r; w = lambda i: "ABC"[(i+r) % 3]; put("End_L", 0, k, z); put(w(0), 8, k, z); put(("Shelf_6", "Shelf_4", "Shelf_2")[r], 16, k, z); put(w(1), 24, k, z); put(f"Out_Row{r+1}", 32, k, z); X = 32+8*C; put(w(2), X-k*C, 8*C+k*C, z, 45); X += 8*C; put(f"In_Row{r+1}", X-k*C, 16*C+k*C, z, 45); put(w(0), X+8, 16*C+k, z); put("End_R", X+16, 16*C+k, z)
if PART == "test":
    sc.render.resolution_x, sc.render.resolution_y = 1600, 1200
    for r in range(2):
        for i, n in enumerate("AB" if r else "BA"): put(n, 8*i, 2*r, 8*r)
    body(2, -3, .3); day(); look((-2, -26, 4), (4, 1, 7), 32); shoot(OUT+"/test.png"); clear()
if PART in ("", "pieces"):
    sc.render.resolution_x, sc.render.resolution_y = 900, 960
    for n in ("A", "B", "C", "Shelf_6", "Shelf_4", "Shelf_2", "Out_Row1", "In_Row1", "End_R", "End_L"): put(n); body(-3.2, -3.0, math.radians(-15)); day(); look((-6, -19, 3.4), (0, 1, 4.0), 32); shoot(f"{OUT}/{n}.png"); clear()
if PART in ("", "big"):
    cliff(); body(14, -3, .3); body(15.5, 1.9, .5).location.z = 5.75; sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
    day(); look((14, -52, 9), (24, 4, 11.5), 34); shoot(OUT+"/cliff_day.png"); look((6, -17, 2.0), (14.5, 1, 7.5), 24); shoot(OUT+"/near_day.png")
    fire.location = (15, -5, .7); light("night", 900); look((2, -20, 3), (15, 0, 6), 26); shoot(OUT+"/cliff_night.png")
