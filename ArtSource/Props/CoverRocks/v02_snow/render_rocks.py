# blender -b --factory-startup -P render_rocks.py -- <out folder> [grey]      each rock with the 1.79 m body beside it, white day with fog and firelight; Eevee
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
a = sys.argv[sys.argv.index("--")+1:]; OUT = a[0]; os.makedirs(OUT, exist_ok=True); GREY = "grey" in a; NAMES = ["CoverRock_"+n for n in ("A", "B", "C", "D", "E", "Low_A", "Low_B")]
with bpy.data.libraries.load(H+"/CoverRocks_v02.blend") as (s, d): d.objects = list(NAMES)
D = {o.name: o for o in d.objects}; done = set()
for o in D.values():
    if GREY: o.data.materials.clear(); o.data.materials.append(flat("grey", (.14, .14, .145)))
    else:
        m = o.data.materials[0]
        if m.name not in done: fog(m, m.node_tree.nodes["Principled BSDF"]); done.add(m.name)
def put(n, x=0, y=0, yaw=0, k=1): o = D[n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, 0); o.rotation_euler = (0, 0, yaw); o.scale = (k,)*3; return o
sc.render.resolution_x, sc.render.resolution_y = 1200, 900
if __name__ == "__main__":
    for n in NAMES:
        o = put(n); w = max(v.co.x for v in o.data.vertices); lo = "Low" in n; body(w+.5, -1.2, math.radians(-20)); d = 6.2 if lo else 9.5
        for tag, az in (("front", -25), ("back", 150)):
            if tag == "back" and GREY: continue
            g = math.radians(az); p = (d*math.sin(g), -d*math.cos(g), 2.0)
            for lt in ("day",)+(("night",) if tag == "front" and not GREY else ()): fire.location = (-w-.6, -3.0, .7); light(lt, 330); [setattr(k.inputs[1], "default_value", -.0077) for k, _ in FOG if lt == "day"]; look(p, (.35, 0, .9 if lo else 1.5), 42); shoot(f"{OUT}/{n[10:]}_{tag}_{lt}.png")
        clear()
    if not GREY:                                                       # the proof: a man behind each big rock, on ground cover.py calls hidden; the Watcher's angle (24.5 degrees down, windward side), then from behind
        import bmesh; from mathutils.bvhtree import BVHTree; e = math.radians(27); eye = V((0, -math.cos(e), math.sin(e))); men = []
        for i, n in enumerate(NAMES[:5]):
            o = put(n, (i-2)*8.6); b = bmesh.new(); b.from_mesh(o.data); bv = BVHTree.FromBMesh(b); b.free(); hid = []
            for ix in range(-40, 41):
                for iy in range(0, 60):
                    p = V((ix*.1, iy*.1, 0))
                    if bv.find_nearest(p+V((0, 0, .5)))[3] < .35 or bv.ray_cast(p+V((0, 0, 9)), V((0, 0, -1)), 8.9)[0]: continue
                    if all(bv.ray_cast(p+V((s, 0, z)), eye)[0] for s in (-.3, .3) for z in (.15, 1.1, 1.45)) and bv.ray_cast(p+V((.12, 0, 1.85)), eye)[0] and bv.ray_cast(p-V((.12, 0, -1.85)), eye)[0]: hid.append(p)
            c = sum(hid, V())/len(hid); p = min(hid, key=lambda q: (q-c).length); men.append(p); m = body(p.x+(i-2)*8.6, p.y, math.radians(180)); m.data.materials.clear(); m.data.materials.append(flat("marker", (.75, .16, .02))); print("MAN", n, [round(v, 2) for v in p], len(hid))
        a = math.radians(24.5); sc.render.resolution_x, sc.render.resolution_y = 1920, 700
        light("day"); [setattr(k.inputs[1], "default_value", 0) for k, _ in FOG]; look((0, -150*math.cos(a), 150*math.sin(a)), (0, 1, 1), 6.6); shoot(f"{OUT}/proof_watcher.png")
        light("day"); [setattr(k.inputs[1], "default_value", -.0077) for k, _ in FOG]; look((-3, 34, 7), (0, 0, 1.4), 27); shoot(f"{OUT}/proof_behind.png")
