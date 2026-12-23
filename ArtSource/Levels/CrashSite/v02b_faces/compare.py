# blender -b --factory-startup -P compare.py -- old.fbx new.fbx      same parts, places and shapes? which faces look inward?
import bpy, bmesh, sys; from mathutils.bvhtree import BVHTree; from mathutils import Vector as V
def rd(f):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f); D = {}
    for o in bpy.data.objects:
        m = o.matrix_world; d = [o.type, o.parent and o.parent.name, [round(x, 4) for r in m for x in r]]; neg = None
        if o.type == "MESH":
            d += [sorted(tuple(round(x, 4) for x in v.co) for v in o.data.vertices), [x.name for x in o.data.materials], sorted(tuple(sorted(tuple(round(x, 4) for x in o.data.vertices[i].co) for i in p.vertices)) for p in o.data.polygons)]
            b = bmesh.new(); b.from_mesh(o.data); neg = b.calc_volume(signed=True)*m.determinant() < 0
        D[o.name] = (d, neg)
    return D
a, b = (rd(f) for f in sys.argv[-2:]); print("CMP names same", list(a) == list(b) or sorted(a) == sorted(b), len(a), len(b)); print("CMP changed (place, shape, material):", [n for n in a if a[n][0] != b[n][0]]); print("CMP inside out before", sum(bool(x[1]) for x in a.values()), "after", [n for n in b if b[n][1]])
