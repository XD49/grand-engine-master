# ART-1 batch 1: bunk s1 v01 (concept A, director GO 9 Dec). Tripo segment -> one rigid body, PS2 pass (512 + bake + 16 colours).
#   Grey box: 1 x 0.45 x 2.1 m. Long axis = Unity Z. Hooded head end = Unity -Z, foot end = Unity +Z. Origin = footprint centre on the ground.
#   No moving parts. Empties: BUNK_Lie (on the mattress, head-end third: where the body lies), BUNK_Use (beside the bed, the side to stand at).
# blender -b --python art_bunk_v01.py -- <seg glb> <out dir> [V=s1_v01] [N=512] [ps2=1] [render=1]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector, Matrix

a = sys.argv[sys.argv.index("--") + 1:]; glb, out = a[0], os.path.abspath(a[1])
KV = dict(x.split("=", 1) for x in a[2:]); V = KV.get("V", "s1_v01"); N = int(KV.get("N", 512)); PS2 = KV.get("ps2", "1"); RENDER = KV.get("render", "1") == "1"
os.makedirs(out, exist_ok=True); R = math.radians
P = load_seg(glb)
lo = Vector((9, 9, 9)); hi = -lo
for o in P.values():
    l, h = bbox(o); lo = Vector(map(min, lo, l)); hi = Vector(map(max, hi, h))
FOOT = 2.1; K = FOOT / max(hi.x - lo.x, hi.y - lo.y)
c0 = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
MT = Matrix.Rotation(R(-90), 4, 'Z') @ Matrix.Scale(K, 4) @ Matrix.Translation(-c0)      # Tripo -X (hood) -> +Y = Unity -Z (back); foot end = Unity +Z
transform_all(P, MT)
def tp(x, y, z): return MT @ Vector((x, y, z))

APATH = os.path.join(out, f"Bunk_{V}_atlas_{N}.png")
M, info_atlas = atlas(P, N, f"Bunk_atlas_{N}", APATH, gain=1.1, resample="lanczos")
ids = sorted(P); body = join(P, ids[0], *ids[1:]); rename(body, "BUNK_Body")
root = empty("Bunk", Vector((0, 0, 0)), None, 0.4); root.empty_display_type = 'PLAIN_AXES'
set_origin(body, Vector((0, 0, 0))); parent_keep(body, root)
bl, bh = bbox(body)
# mattress top: highest vertex near the middle of the bed
fv = [body.matrix_world @ v.co for v in body.data.vertices]
mid = [v for v in fv if abs(v.y) < 0.15 and abs(v.x) < 0.2]; mz = sorted(v.z for v in mid)[int(len(mid) * 0.9)] if mid else bh.z * 0.5
lie = empty("BUNK_Lie", Vector((0, bh.y * 0.3, mz)), root, 0.2)
use = empty("BUNK_Use", Vector((bh.x + 0.35, 0, 0)), root, 0.2)
live = [body]
img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]; ps2_info = None
if PS2 != "0":
    ps2_info = ps2_pass(live, M, img, info_atlas["part_slots"], APATH, bake=(PS2 == "1"), median=1, debug=os.path.join(out, f"Bunk_{V}_dbg"))
v, t = stats(live); surf = sum(area(o) for o in live)
lo, hi = bl, bh
empties = [root, lie, use]
info = dict(version=V, atlas=info_atlas, ps2=ps2_info, verts=v, tris=t, size_m=[round(x, 3) for x in (hi - lo)], surface_m2=round(surf, 2),
            density_v_per_m=round(math.sqrt(v / surf), 1), parts={o.name: len(o.data.loop_triangles) for o in live},
            pivots={o.name: [round(x, 3) for x in o.matrix_world.translation] for o in empties})
print("INFO", json.dumps(info))
col = bpy.data.collections.new("Bunk"); bpy.context.scene.collection.children.link(col)
for o in live + empties:
    for c in o.users_collection: c.objects.unlink(o)
    col.objects.link(o)
export_fbx(live + empties, os.path.join(out, f"Bunk_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Bunk_{V}.blend"))
json.dump(dict(info, rendered=RENDER), open(os.path.join(out, f"Bunk_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
cz = Vector((0, 0, hi.z / 2))
paths, rig = turntable(live, os.path.join(out, "turntable", f"Bunk_{V}_tt"), 2.3, cz, res=800,
                       views=(("foot", 0), ("threeq", 35), ("side", 90), ("head_threeq", 215)), el=25, dist=1.9)
