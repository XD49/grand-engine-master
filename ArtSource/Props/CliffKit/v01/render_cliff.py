# blender -b --factory-startup -P render_cliff.py -- <out folder> [grey]
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
a = sys.argv[sys.argv.index("--")+1:]; OUT = a[0]; os.makedirs(OUT, exist_ok=True); GREY = "grey" in a; NAMES = ["Cliff_Wall_A", "Cliff_Wall_B", "Cliff_Wall_C", "Cliff_Corner_Out", "Cliff_Corner_In"]
with bpy.data.libraries.load(H+"/CliffKit_v01.blend") as (s, d): d.objects = list(NAMES)
D = {o.name: o for o in d.objects}
for o in D.values():
    if GREY: o.data.materials.clear(); o.data.materials.append(flat("grey", (.14, .14, .145)))
    else: m = o.data.materials[0]; fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, yaw=0): o = D[n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, 0); o.rotation_euler = (0, 0, math.radians(yaw)); return o
FOGD = [k.inputs[1] for k, _ in FOG]; sc.render.resolution_x, sc.render.resolution_y = 1200, 1000
def day(f=-.0077): light("day"); [setattr(x, "default_value", f) for x in FOGD]
for n in NAMES:
    put(n); body(-2.6, -3.2, math.radians(-15)); day(); look((-6, -17, 3.2) if "Corner_In" not in n else (-11, -13, 3.2), (0, 0, 3.7), 32); shoot(f"{OUT}/{n}.png"); clear()
# the line: C, A, inner corner, B, outer corner, A
sc.render.resolution_x, sc.render.resolution_y = 1920, 860
def line():
    p, yaw = V((0, 0, 0)), 0
    for n in ("Cliff_Wall_C", "Cliff_Wall_A", "Cliff_Corner_Out", "Cliff_Wall_B", "Cliff_Corner_In", "Cliff_Wall_C", "Cliff_Wall_A", "Cliff_Wall_B"):
        g = lambda: V((math.cos(math.radians(yaw)), math.sin(math.radians(yaw)), 0)); p = p+g()*4; put(n, p.x, p.y, yaw); yaw += 90 if n.endswith("Out") else -90 if n.endswith("In") else 0; p = p+g()*4
line(); [body(x, y, math.radians(r)) for x, y, r in ((9, -4.2, 20), (24, 3, -60))]; day(); look((36, -22, 6), (17, 4, 3.4), 30); shoot(OUT+"/line_day.png")
if not GREY:
    day(); look((8, -15, 2.2), (8, 0, 3.8), 24); shoot(OUT+"/seam_day.png")
    fire.location = (8, -4.6, .7); light("night", 900); look((-3, -14, 3), (9, 0, 3.4), 28); shoot(OUT+"/line_night.png")
    clear(); sc.render.resolution_x, sc.render.resolution_y = 1440, 1300      # three rows as one 25 m hand way
    for k, row in enumerate(("CAB", "BCA", "ABC")):
        for i, n in enumerate(row): put("Cliff_Wall_"+n, i*8-8, 4*k, 0).location.z = 8*k
    body(-3, -3.6, .3); body(1, 2.1, .5).location.z = 8.2; day(); look((-20, -42, 7), (0, 3, 11.6), 32); shoot(OUT+"/stack_day.png")
