# ART-1 batch 1: receiving hopper s1 v01 (concept A, director GO 9 Dec). Tripo segment -> rigid parts, PS2 pass (512 + bake + 16 colours).
#   One 1 m tile (the grey box is ChestView 0.86 m). Origin = footprint centre on the ground.
#   Belt-out side = Blender -Y = Unity +Z = the hopper's Front tile when dir = 0 (Grid.Dirs[0] = (0, 1)).
#   States:
#     HOP_Fill      the ore pile in the top; origin = the pile's base. Fill = localScale along the up axis (0..1), hide at 0.
#                   Tripo painted it coal-black: tint per ore type if wanted.
#     HOP_BeltOut   empty at the feeder lip, over the Front tile edge: where each ore drops onto the belt.
#     HOP_PourIn    empty over the open top: where the sack / sledge pours.
# blender -b --python art_hopper_v01.py -- <seg glb> <out dir> [V=s1_v01] [N=512] [ps2=1] [render=1]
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
FOOT = 0.95; K = FOOT / max(hi.x - lo.x, hi.y - lo.y)
c0 = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
MT = Matrix.Rotation(R(-90), 4, 'Z') @ Matrix.Scale(K, 4) @ Matrix.Translation(-c0)      # Tripo +X (feeder) -> -Y = Unity +Z = the Front tile at dir 0
transform_all(P, MT)
def tp(x, y, z): return MT @ Vector((x, y, z))

APATH = os.path.join(out, f"Hopper_{V}_atlas_{N}.png")
M, info_atlas = atlas(P, N, f"Hopper_atlas_{N}", APATH, gain=1.1, resample="lanczos")
fill = P.pop(2); rename(fill, "HOP_Fill")
ids = sorted(P); body = join(P, ids[0], *ids[1:]); rename(body, "HOP_Body")
root = empty("Hopper", Vector((0, 0, 0)), None, 0.4); root.empty_display_type = 'PLAIN_AXES'
set_origin(body, Vector((0, 0, 0))); parent_keep(body, root)
fl, fh = bbox(fill); set_origin(fill, Vector(((fl.x + fh.x) / 2, (fl.y + fh.y) / 2, fl.z))); parent_keep(fill, root)
bl, bh = bbox(body)
# feeder lip: the -Y end of the feeder (parts 5/9/10 were at Tripo +X, low)
fv = [body.matrix_world @ v.co for v in body.data.vertices]; low = [v for v in fv if v.z < bh.z * 0.45]
ymin = min(v.y for v in low); lip = [v for v in low if v.y < ymin + 0.04]
beltout = empty("HOP_BeltOut", Vector((sum(v.x for v in lip) / len(lip), ymin, sum(v.z for v in lip) / len(lip))), root, 0.2)
pourin = empty("HOP_PourIn", Vector((0, 0, bh.z + 0.15)), root, 0.2)
live = [body, fill]
img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]; ps2_info = None
if PS2 != "0":
    ps2_info = ps2_pass(live, M, img, info_atlas["part_slots"], APATH, bake=(PS2 == "1"), median=1, debug=os.path.join(out, f"Hopper_{V}_dbg"))
v, t = stats(live); surf = sum(area(o) for o in live)
lo = Vector((9, 9, 9)); hi = -lo
for o in live:
    l, h = bbox(o); lo = Vector(map(min, lo, l)); hi = Vector(map(max, hi, h))
empties = [root, beltout, pourin]
info = dict(version=V, atlas=info_atlas, ps2=ps2_info, verts=v, tris=t, size_m=[round(x, 3) for x in (hi - lo)], surface_m2=round(surf, 2),
            density_v_per_m=round(math.sqrt(v / surf), 1), parts={o.name: len(o.data.loop_triangles) for o in live},
            pivots={o.name: [round(x, 3) for x in o.matrix_world.translation] for o in empties + [fill]})
print("INFO", json.dumps(info))
col = bpy.data.collections.new("Hopper"); bpy.context.scene.collection.children.link(col)
for o in live + empties:
    for c in o.users_collection: c.objects.unlink(o)
    col.objects.link(o)
export_fbx(live + empties, os.path.join(out, f"Hopper_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Hopper_{V}.blend"))
json.dump(dict(info, rendered=RENDER), open(os.path.join(out, f"Hopper_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
cz = Vector((0, 0, hi.z / 2))
# a belt stub on the Front tile so the out side reads (render only, not exported)
bm_ = bpy.data.meshes.new("belt_stub"); import bmesh as _b; bb = _b.new(); _b.ops.create_cube(bb, size=1.0)
for vv in bb.verts: vv.co = Vector((vv.co.x * 0.5, vv.co.y * 1.0 - 1.0, vv.co.z * 0.08 + 0.12))
bb.to_mesh(bm_); bb.free(); stub = bpy.data.objects.new("belt_stub", bm_); bpy.context.scene.collection.objects.link(stub)
sm = bpy.data.materials.new("stub"); sm.diffuse_color = (0.15, 0.15, 0.16, 1); sm.use_nodes = True; sm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.08, 0.08, 0.09, 1); bm_.materials.append(sm)
paths, rig = turntable(live + [stub], os.path.join(out, "turntable", f"Hopper_{V}_tt"), 1.6, cz, res=800,
                       views=(("belt_side", 0), ("threeq", 35), ("side", 90), ("back", 200)), el=22, dist=2.0)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el=20, dist=2.0, size=1.6, centre=None):
    centre = centre or cz; r = R(ang); e = R(el); d = size * dist
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"Hopper_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
for nm, k in (("fill_full", 1.0), ("fill_half", 0.5), ("fill_empty", 0.0)):
    fill.scale.z = max(k, 0.001); fill.hide_render = (k == 0); shot(nm, 35, el=55, dist=1.6)
fill.scale.z = 1; fill.hide_render = False
