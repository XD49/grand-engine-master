# is anything through the camp's cloth? least distance, and how far each point of a prop is in front of it
import sys, os, bpy; HN = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HN]; import signs3, signs2, torn, math; from signs3 import *; from mathutils.bvhtree import BVHTree
v, F, _ = torn.sheet(**ARG["camp"]); T = BVHTree.FromPolygons(v, F)
with bpy.data.libraries.load(HN+"/../../CrashField/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = [n for n in KEEP]
S = {o.name: o for o in b.objects}
for n, p, t in signs2.build("camp")[2]:
    if n in S:
        Q = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"); z = []
        for q in S[n].data.vertices: c = Q @ q.co; h = T.ray_cast(V((c.x, -4, c.z)), V((0, 1, 0)))[0]; z.append(h.y-c.y if h else 9)
        print("FRONT", n, "least room before the cloth %.2f m" % min(z), "points behind it", sum(q < 0 for q in z))
print("CLOTH lowest", {k: round(min(q.z for q in torn.sheet(**ARG[k])[0]), 2) for k in ARG})
