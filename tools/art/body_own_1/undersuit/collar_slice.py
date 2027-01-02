# SUIT COLLAR-BACK: horizontal slices of the collar and of the neck (head mesh + balaclava) at a few heights -> json, for the sheet.
# Run: blender -b <suit blend> -P collar_slice.py -- <out.json>
import bpy, bmesh, sys, json
from mathutils import Vector as V
OUT = sys.argv[sys.argv.index("--") + 1]; ZS = (1.53, 1.555, 1.58)
def segs(o, z, keep=None):
    m = o.matrix_world; me = o.data; out = []
    for e in me.edges:
        a, b = m @ me.vertices[e.vertices[0]].co, m @ me.vertices[e.vertices[1]].co
        if keep and not (keep(e.vertices[0]) and keep(e.vertices[1])): continue
        if (a.z - z) * (b.z - z) < 0:
            t = (z - a.z) / (b.z - a.z); p = a.lerp(b, t); out.append((p.x, p.y))
    return out
res = {}
for z in ZS:
    res[str(z)] = {"collar": segs(bpy.data.objects["PL_UnderSuit"], z, lambda i: 728 <= i < 840),
                   "neck": segs(bpy.data.objects["PL_UnderHead"], z) + segs(bpy.data.objects["PL_Balaclava_01"], z)}
json.dump(res, open(OUT, "w")); print("SLICE DONE", OUT)
