# ART-1 batch 1: pick s1 v01 (concept A, director GO 9 Dec). Tripo smart low poly FBX (one piece, rigid) -> decimate to <= 1,000 tris,
#   128 atlas + PS2 pass (bake + 16 colours), FBX for the hand.
#   Size: 0.6 m from head top to handle butt (Art list). Origin = the grip (middle of the leather wrap, on the handle axis).
#   Axes (FBX forward -Z, up Y): handle up = Unity +Y (head on top), spike forward = Unity +Z, hammer face = Unity -Z.
#   Empties: PICK_Tip (spike point: the hit / spark point), PICK_Head (head centre: swing weight, sound).
# blender -b --python art_pick_v01.py -- <tripo model.fbx> <out dir> [V=s1_v01] [N=128] [tris=1000] [ps2=1] [render=1]
import bpy, sys, os, math, json
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector, Matrix
a = sys.argv[sys.argv.index("--") + 1:]; fbx, out = a[0], os.path.abspath(a[1]); os.makedirs(out, exist_ok=True)
KV = dict(x.split("=", 1) for x in a[2:]); V = KV.get("V", "s1_v01"); N = int(KV.get("N", 128)); TMAX = int(KV.get("tris", 1000))
PS2 = KV.get("ps2", "1"); RENDER = KV.get("render", "1") == "1"
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=fbx)
o = [x for x in bpy.data.objects if x.type == 'MESH'][0]
for x in list(bpy.data.objects):
    if x is not o: bpy.data.objects.remove(x)
mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
# Tripo: handle along +Y (butt at +0.49), head at y ~ -0.4 across X, spike at +X. Grip = y 0.3 (wrap middle), handle axis x 0, z ~ -0.03
K = 0.6 / 0.99
Rm = Matrix(((0, 0, 1), (-1, 0, 0), (0, -1, 0))).to_4x4()      # +X -> -Y (spike forward), +Y -> -Z (head up), +Z -> +X
o.matrix_world = Rm @ Matrix.Scale(K, 4) @ Matrix.Translation(Vector((0, -0.30, 0.03))) @ o.matrix_world
bpy.context.view_layer.objects.active = o; o.select_set(True)
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
t0 = sum(len(p.vertices) - 2 for p in o.data.polygons)
if t0 > TMAX:
    bpy.ops.object.modifier_add(type='TRIANGULATE'); bpy.ops.object.modifier_apply(modifier=o.modifiers[-1].name)
    d = o.modifiers.new("dec", 'DECIMATE'); d.ratio = (TMAX * 0.97) / t0; bpy.ops.object.modifier_apply(modifier="dec")
rename(o, "PICK"); P = {0: o}
APATH = os.path.join(out, f"Pick_{V}_atlas_{N}.png")
# one part: the whole 128 is its tile (atlas() caps a part at N/2), Tripo UVs kept
import numpy as np
from art_rigid_common import _pixels, _resize_lanczos
src = [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]
A = _resize_lanczos(_pixels(src), N); A[..., :3] = np.clip(A[..., :3] * 1.15, 0, 1); A[..., 3] = 1
im = bpy.data.images.new(f"Pick_atlas_{N}", N, N, alpha=False); im.pixels.foreach_set(A.ravel()); im.filepath_raw = APATH; im.file_format = 'PNG'; im.save()
M = bpy.data.materials.new(f"Pick_M_{N}"); M.use_nodes = True; bs = M.node_tree.nodes["Principled BSDF"]
tx = M.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = im; tx.interpolation = 'Closest'; M.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"])
bs.inputs["Roughness"].default_value = 0.6; bs.inputs["Metallic"].default_value = 0.55
o.data.materials.clear(); o.data.materials.append(M)
info_atlas = dict(N=N, used=1.0, px_per_m=round(N / math.sqrt(area(o))), resample="lanczos", part_slots={"0": (0, 0, N)})
img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]; ps2_info = None
if PS2 != "0":
    ps2_info = ps2_pass([o], M, img, info_atlas["part_slots"], APATH, bake=(PS2 == "1"), bevel_r=0.004, debug=os.path.join(out, f"Pick_{V}_dbg"))
vs = [v.co for v in o.data.vertices]; ymin = min(v.y for v in vs)
tipv = [v for v in vs if v.y < ymin + 0.01]; tip = sum(tipv, Vector()) / len(tipv)
zmax = max(v.z for v in vs); headv = [v for v in vs if v.z > zmax - 0.10]; head = sum(headv, Vector()) / len(headv)
eT = empty("PICK_Tip", tip, o, 0.03); eH = empty("PICK_Head", head, o, 0.03)
lo, hi = bbox(o); v_, t_ = stats([o])
info = dict(version=V, tris_tripo=t0, verts=v_, tris=t_, size_m=[round(x, 3) for x in hi - lo], atlas=info_atlas, ps2=ps2_info,
            pivots={"PICK (grip)": [0, 0, 0], "PICK_Tip": [round(x, 3) for x in tip], "PICK_Head": [round(x, 3) for x in head]})
print("INFO", json.dumps(info))
export_fbx([o, eT, eH], os.path.join(out, f"Pick_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Pick_{V}.blend"))
json.dump(info, open(os.path.join(out, f"Pick_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
cz = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, (lo.z + hi.z) / 2))
turntable([o], os.path.join(out, "turntable", f"Pick_{V}_tt"), 0.75, cz, res=700, ground_z=lo.z - 0.002,
          views=(("side", 90), ("threeq", 40), ("front", 0), ("back_threeq", 220)), el=15, dist=1.9)
