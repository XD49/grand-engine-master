# MOB-MESH-1 check: in the six poses, every joint pair (part, its rig parent): gap (mm, 0 = touching) and penetration depth (mm, how
# far one mesh goes inside the other; 0 = none). Then every other pair of parts whose boxes meet: penetration (a clash).
# Penetration = deepest vertex / face centre of one part that is inside the other (3-ray parity), surface contact (< 0.2 mm) ignored.
# usage: blender -b <rig.blend> --python check15.py -- <out.json>
import bpy, bmesh, sys, json, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_body_v15/lib15.py", encoding="utf-8").read())
OUT = sys.argv[sys.argv.index("--") + 1]
POSES = {1: "stand", 21: "mid_stride", 41: "crouch_pick", 61: "feed", 81: "sit_on_log", 101: "dead_face_up"}
SKIP = {"stick", "fuel", "embers"}
parts = [o for o in bpy.data.objects if o.type == "MESH" and "rest_q" in o and o.name not in SKIP and not o.hide_render]
def fam(a, b):
    return a.parent == b or b.parent == a
res = {"joints": {}, "clash": {}}
for fr, pn in POSES.items():
    bpy.context.scene.frame_set(fr); bpy.context.view_layer.update()
    T = {o.name: bvh_world(o) for o in parts}
    bb = {}
    for o in parts:
        ws = [o.matrix_world @ Vector(c) for c in o.bound_box]
        bb[o.name] = (Vector([min(w[i] for w in ws) for i in range(3)]), Vector([max(w[i] for w in ws) for i in range(3)]))
    for o in parts:
        p = o.parent
        if p is None or p.name not in T: continue
        ta, pa = T[o.name]; tb, pb = T[p.name]
        g = gap(ta, pa, tb, pb); pen = penetration(ta, pa, tb, pb)
        res["joints"].setdefault(o.name + " / " + p.name, {})[pn] = {"gap_mm": round(g * 1000, 2), "pen_mm": round(pen * 1000, 2)}
    for i, a in enumerate(parts):
        for b in parts[i + 1:]:
            if fam(a, b): continue
            (a0, a1), (b0, b1) = bb[a.name], bb[b.name]
            if any(a1[k] < b0[k] or b1[k] < a0[k] for k in range(3)): continue
            pen = penetration(*T[a.name], *T[b.name])
            if pen > 0.0005: res["clash"].setdefault(a.name + " x " + b.name, {})[pn] = round(pen * 1000, 2)
    print("POSE", pn, "done")
json.dump(res, open(OUT, "w"), indent=1)
for k, v in res["joints"].items():
    print("J %-28s gap max %5.2f  pen max %5.2f" % (k, max(x["gap_mm"] for x in v.values()), max(x["pen_mm"] for x in v.values())))
for k, v in res["clash"].items(): print("C %-30s %s" % (k, v))
