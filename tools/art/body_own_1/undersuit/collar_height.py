# SUIT COLLAR-HEIGHT: visible collar height per direction. Horizontal rays from outside in toward the neck axis, stepping z by 2 mm:
# the collar is "visible" at z when the first suit face hit belongs to the collar (verts 728-839). Prints base z, top z, height mm.
# Run: blender -b <suit blend> -P collar_height.py [-- json_out]
import bpy, bmesh, math, sys, json
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
dg = bpy.context.evaluated_depsgraph_get(); o = bpy.data.objects["PL_UnderSuit"].evaluated_get(dg)
b = bmesh.new(); b.from_mesh(o.to_mesh()); b.transform(o.matrix_world); b.faces.ensure_lookup_table()
col = {f.index for f in b.faces if all(728 <= v.index < 840 for v in f.verts)}; t = BVHTree.FromBMesh(b)
CN = V((0, -.030, 0)); res = {}
for a in (0, 30, 60, 90, 120, 150, 180):
    d = V((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); vis = []
    for i in range(0, 110):
        z = 1.45 + i * .002; s = V((CN.x, CN.y, z)) + d * .4
        h = t.ray_cast(s, -d, .4)
        if h[0] is not None and h[2] in col: vis.append(z)
    if vis: res[a] = (min(vis), max(vis), (max(vis) - min(vis)) * 1000)
    print("HEIGHT", a, "base %.3f top %.3f visible %.0f mm" % res[a] if vis else "none")
if "--" in sys.argv: json.dump(res, open(sys.argv[sys.argv.index("--") + 1], "w"))
