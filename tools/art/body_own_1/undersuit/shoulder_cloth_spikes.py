# Cloth hunt (director: "2 shoulder vertices (texture yellow) rise up"): for suit cloth verts near each shoulder, how far each vertex sticks
# out of its ring of neighbours (umbrella offset along the normal) in a pose, minus the same at rest. A lone vertex lifted in a pose = a spike.
# Lists the worst per pose (Mixamo set + the game's 18 poses) and prints ids, so a fix can target them.
# Run: blender -b <suit blend> -P shoulder_cloth_spikes.py [-- ids to watch, comma list]
import bpy, bmesh, os, sys, numpy as np
from mathutils import Vector as V
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import shoulder_pad_poses as SP
SU = bpy.data.objects["PL_UnderSuit"]; ARM = bpy.data.objects["Armature"]; me = SU.data
pad = set(i for p in me.polygons if p.material_index == 1 for i in p.vertices) if len(me.materials) > 1 else set()
b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table()
NB = {v.index: [e.other_vert(v).index for e in v.link_edges] for v in b.verts}
def zone(p): return p.z > 1.36 and abs(p.x) > .07 and abs(p.x) < .34 and abs(p.y) < .16
SP.reset(ARM); P0 = [v.co.copy() for v in me.vertices]
ids = [i for i in range(len(P0)) if i not in pad and zone(P0[i]) and len(NB[i]) >= 3]
def umb(P, N):
    return {i: (P[i] - sum((P[j] for j in NB[i]), V()) / len(NB[i])).dot(N[i]) for i in ids}
dg = bpy.context.evaluated_depsgraph_get()
def grab():
    dg.update(); e = SU.evaluated_get(dg); m = e.to_mesh(); P = [v.co.copy() for v in m.vertices]; N = [v.normal.copy() for v in m.vertices]; e.to_mesh_clear(); return P, N
U0 = umb(*grab()); worst = {}
print("SPIKE zone verts", len(ids))
for name, setp in SP.poses(ARM):
    setp(); U = umb(*grab()); d = sorted(((U[i] - U0[i]) * 1000, i) for i in ids)[::-1][:4]
    for mm, i in d: worst.setdefault(i, []).append((round(mm, 1), name))
    print(f"SPIKE {name:22s} " + "  ".join(f"v{i}({'L' if P0[i].x > 0 else 'R'}) +{mm:.1f}" for mm, i in d))
print("SPIKE most often:", sorted(((len(v), k, max(x for x, _ in v)) for k, v in worst.items()), reverse=True)[:8])
print("SPIKE rest umbrella (mm) of the top ones:", {k: round(U0[k] * 1000, 1) for _, k, _ in sorted(((len(v), k, 0) for k, v in worst.items()), reverse=True)[:8]})
