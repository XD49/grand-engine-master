# Art's block Crane (ArtSource/Creatures/Shepherd/*.blend, on disk only) -> one text file the game reads: every part's mesh and its place in each frame.
# blender -b <file.blend> --python crane_to_text.py -- <out.json>
import bpy, sys, json
from mathutils import Matrix
out = sys.argv[sys.argv.index("--") + 1]; sc = bpy.context.scene
C = Matrix(((-1,0,0,0),(0,0,1,0),(0,-1,0,0),(0,0,0,1))); Ci = C.inverted()  # Blender faces -Y, Z up -> Unity faces +Z, Y up
root = bpy.data.objects["Crane"]; order = []
def walk(o):
    order.append(o)
    for c in sorted(o.children, key=lambda x: x.name): walk(c)
walk(root); F0, F1 = 0, 229
parts = []; idx = {o.name: i for i, o in enumerate(order)}
for o in order:
    p = dict(name=o.name, parent=idx[o.parent.name] if o.parent and o is not root else -1, mat="", v=[], t=[])
    if o.type == "MESH":
        me = o.data; me.calc_loop_triangles(); mats = [m.name for m in me.materials]
        p["mat"] = mats[me.loop_triangles[0].material_index] if mats else ""
        if len({t.material_index for t in me.loop_triangles}) > 1: print("MORE THAN ONE MATERIAL", o.name, mats)
        for v in me.vertices:
            u = C.to_3x3() @ v.co; p["v"] += [round(x, 4) for x in u]
        for t in me.loop_triangles: a, b, c = t.vertices; p["t"] += [a, c, b]
    parts.append(p)
pos = [[] for _ in order]; rot = [[] for _ in order]; scl = 0
for f in range(F0, F1 + 1):
    sc.frame_set(f)
    for i, o in enumerate(order):
        m = o.matrix_world if o is root else o.parent.matrix_world.inverted() @ o.matrix_world
        l, q, s = (C @ m @ Ci).decompose(); scl = max(scl, max(abs(x - 1) for x in s))
        pos[i].append([round(x, 4) for x in l]); rot[i].append([round(x, 5) for x in (q.x, q.y, q.z, q.w)])
for i, p in enumerate(parts):  # a part that never moves in its parent keeps one frame
    still = lambda a: all(max(abs(x - y) for x, y in zip(k, a[0])) < 2e-4 for k in a)
    p["p"] = sum(pos[i][:1] if still(pos[i]) else pos[i], []); p["r"] = sum(rot[i][:1] if still(rot[i]) else rot[i], [])
json.dump(dict(fps=24, frames=F1 - F0 + 1, parts=parts), open(out, "w"), separators=(",", ":"))
print("CRANE parts", len(parts), "tris", sum(len(p["t"]) // 3 for p in parts), "scale off by", round(scl, 5))
for p in parts: print(p["name"], p["mat"], len(p["p"]) // 3, len(p["r"]) // 4)
