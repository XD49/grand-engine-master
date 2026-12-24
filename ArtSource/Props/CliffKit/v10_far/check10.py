# reads the far FBX files back: same names as the near kit, same size of outline, sides that meet, triangle counts. blender -b --factory-startup -P check10.py
import bpy, os, glob; H = os.path.dirname(os.path.abspath(__file__)); BAD = 0; N = {}
def load(p): b = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=p); return [o for o in bpy.data.objects if o not in b]
def box(o): c = [o.matrix_world @ v.co for v in o.data.vertices]; return [f(p[i] for p in c) for f in (min, max) for i in (0, 2)]
near = {os.path.basename(p)[:-4]: p for p in glob.glob(H+"/../v08_game/fbx/*.fbx")}; far = {os.path.basename(p)[:-8]: p for p in glob.glob(H+"/fbx/*_Far.fbx")}
print("NO FAR VERSION", sorted(set(near)-set(far))); print("ONLY FAR", sorted(set(far)-set(near))); E = {}
for n, p in sorted(far.items()):
    o = load(p)[0]; o.data.calc_loop_triangles(); N[n] = len(o.data.loop_triangles); w = 0
    if n in near:
        q = next(o for o in load(near[n]) if not o.name.startswith("COL_")); a, b = box(o), box(q); w = max(abs(i-j) for i, j in zip(a, b))
    if "Snow" not in n and "Block" not in n and "End" not in n and "Out" not in n and "In_" not in n:
        for x in (-4, 4): E[n, x] = sorted({(round((o.matrix_world @ v.co).z, 3), round((o.matrix_world @ v.co).y, 3)) for v in o.data.vertices if abs((o.matrix_world @ v.co).x-x) < 1e-3})
    print("FAR", n, "triangles", N[n], "| outline differs from the near piece by at most %.2f m" % w, "| uv sets", len(o.data.uv_layers))
e = list(E.values()); r = [p for p in e[0] if p in e[1]]; miss = [k for k, v in E.items() if not {p for p in e[0]} <= set(v) and "Top" not in k[0]]; print("SIDES", len(e), "sides; pieces whose side misses a shared point:", miss)
rock = [v for n, v in N.items() if "Snow" not in n and "Block" not in n]; cap = [v for n, v in N.items() if "Snow" in n]; print("COLUMN three rocks and a cap: %d to %d triangles" % (3*min(rock)+min(cap), 3*max(rock)+max(cap)))
