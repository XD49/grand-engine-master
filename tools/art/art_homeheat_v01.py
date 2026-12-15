# ART-1 batch 1: home heat s1 v01 (concept C, director GO 9 Dec). Tripo segment -> rigid parts, PS2 pass (512 + bake + 16 colours).
#   Front (dial + fuel lever, the side the concept shows) -> Blender +Y = Unity -Z, as the ring 1 grey box (needle at the -Z face).
#   Footprint ~1.6 x 1.6 m (grey box 1.6 x 1.2 x 1.6), origin = footprint centre on the ground.
#   States:
#     HH_FuelNeedle  the big lever on the quarter-circle scale; origin = its hub; spins about the axis out of the front face
#                    (Blender +Y = Unity -Z). Rest = straight up; the game's Stove.DrawNeedle(+80 empty .. -80 full) fits as is.
#     lit / out      texture swap: _atlas_512.png = lit, _atlas_512_out.png = embers turned to ash, _emit_512.png = emission
#                    mask (black = none). Lit: emission on; out: out atlas, emission off.
#     empties        HH_Ember (on the top grate: the grey box's ember + light), HH_FireMouth (the firebox arch, fuel goes in here),
#                    HH_Smoke (chimney top).
# blender -b --python art_homeheat_v01.py -- <seg glb> <out dir> [V=s1_v01] [N=512] [ps2=1] [render=1]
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
FOOT = 1.6; K = FOOT / max(hi.x - lo.x, hi.y - lo.y)
c0 = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
MT = Matrix.Rotation(R(90), 4, 'Z') @ Matrix.Scale(K, 4) @ Matrix.Translation(-c0)      # Tripo +X (dial side) -> +Y front
transform_all(P, MT)
def tp(x, y, z): return MT @ Vector((x, y, z))

APATH = os.path.join(out, f"HomeHeat_{V}_atlas_{N}.png")
M, info_atlas = atlas(P, N, f"HomeHeat_atlas_{N}", APATH, gain=1.1, resample="lanczos")

# ---- parts: the fuel lever alone, everything else is one static body
lever = P.pop(6); rename(lever, "HH_FuelNeedle")
ids = sorted(P); body = join(P, ids[0], *ids[1:]); rename(body, "HH_Body")
root = empty("HomeHeat", Vector((0, 0, 0)), None, 0.4); root.empty_display_type = 'PLAIN_AXES'
set_origin(body, Vector((0, 0, 0))); parent_keep(body, root)
# lever hub = its lowest end (the lever rises from the hub on the scale); rest pose turned to straight up
vw = [lever.matrix_world @ v.co for v in lever.data.vertices]
zmin = min(v.z for v in vw); zmax = max(v.z for v in vw)
hub_pts = [v for v in vw if v.z < zmin + 0.06 * K]; hub = sum(hub_pts, Vector()) / len(hub_pts)
tip_pts = [v for v in vw if v.z > zmax - 0.04 * K]; tip = sum(tip_pts, Vector()) / len(tip_pts)
a0 = math.atan2(tip.x - hub.x, tip.z - hub.z)                                         # lean in the front (X-Z) plane
set_origin(lever, hub)
lever.rotation_euler.y = -a0; bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT'); lever.select_set(True); bpy.context.view_layer.objects.active = lever
bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
parent_keep(lever, root)
print("LEVER hub", tuple(round(x, 3) for x in hub), "lean was", round(math.degrees(a0), 1))

# ---- empties from the original Tripo parts (part centres measured in seg_list: grate 10, arch 18, chimney 3)
ember = empty("HH_Ember", tp(-0.007, 0.023 + 0.0, -0.13), root, 0.2)                    # top grate (part 10 c(-0.007,-0.227,-0.134) is the plate; grate centre)
ember.location = (MT @ Vector((-0.007, -0.227, -0.12))); bpy.context.view_layer.update()
mouth = empty("HH_FireMouth", MT @ Vector((0.007, -0.40, -0.33)), root, 0.2)           # firebox arch (part 18), just outside
smoke = empty("HH_Smoke", MT @ Vector((-0.008, 0.039, 0.50)), root, 0.2)               # chimney top (part 3)

live = [body, lever]
ps2_info = None
img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]
if PS2 != "0":
    ps2_info = ps2_pass(live, M, img, info_atlas["part_slots"], APATH, bake=(PS2 == "1"), median=1, debug=os.path.join(out, f"HomeHeat_{V}_dbg"))

# ---- lit / out textures: fire pixels = saturated orange-red
A = np.empty(N * N * 4, np.float32); img.pixels.foreach_get(A); A = A.reshape(N, N, 4); s = A[..., :3] ** (1 / 2.2)
fire = (s[..., 0] > 0.30) & (s[..., 0] > 1.45 * s[..., 1]) & (s[..., 0] > 1.8 * s[..., 2])
E = np.zeros_like(A); E[..., 3] = 1; E[..., :3] = np.where(fire[..., None], A[..., :3], 0)
O = A.copy(); lum = (A[..., :3] @ np.array([0.3, 0.59, 0.11], np.float32))[..., None]
O[..., :3] = np.where(fire[..., None], np.clip(lum * 0.35 + 0.02, 0, 1) * np.array([1.0, 0.97, 0.95], np.float32), A[..., :3])
def save_px(px, path, name):
    im = bpy.data.images.new(name, N, N, alpha=False); im.pixels.foreach_set(px.ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save(); return im
EPATH = os.path.join(out, f"HomeHeat_{V}_emit_{N}.png"); OPATH = os.path.join(out, f"HomeHeat_{V}_atlas_{N}_out.png")
emit_img = save_px(E, EPATH, "HH_emit"); out_img = save_px(O, OPATH, "HH_out")
nt = M.node_tree; bs = nt.nodes["Principled BSDF"]; ex = nt.nodes.new("ShaderNodeTexImage"); ex.image = emit_img; ex.interpolation = 'Closest'
ex.location = (-300, -300); nt.links.new(ex.outputs[0], bs.inputs["Emission Color"]); bs.inputs["Emission Strength"].default_value = 4.0
tex = [n for n in nt.nodes if n.type == 'TEX_IMAGE' and n.image == img][0]
def set_lit(lit):
    tex.image = img if lit else out_img; bs.inputs["Emission Strength"].default_value = 4.0 if lit else 0.0

v, t = stats(live); surf = sum(area(o) for o in live)
lo = Vector((9, 9, 9)); hi = -lo
for o in live:
    l, h = bbox(o); lo = Vector(map(min, lo, l)); hi = Vector(map(max, hi, h))
empties = [root, ember, mouth, smoke]
info = dict(version=V, atlas=info_atlas, ps2=ps2_info, verts=v, tris=t, size_m=[round(x, 3) for x in (hi - lo)], surface_m2=round(surf, 2),
            density_v_per_m=round(math.sqrt(v / surf), 1), fire_px=int(fire.sum()), lever_lean_deg=round(math.degrees(a0), 1),
            parts={o.name: len(o.data.loop_triangles) for o in live},
            pivots={o.name: [round(x, 3) for x in o.matrix_world.translation] for o in empties + [lever]})
print("INFO", json.dumps(info))
col = bpy.data.collections.new("HomeHeat"); bpy.context.scene.collection.children.link(col)
for o in live + empties:
    for c in o.users_collection: c.objects.unlink(o)
    col.objects.link(o)
export_fbx(live + empties, os.path.join(out, f"HomeHeat_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"HomeHeat_{V}.blend"))
json.dump(dict(info, rendered=RENDER), open(os.path.join(out, f"HomeHeat_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)

# ---- renders: front = +Y (camera angle 180)
cz = Vector((0, 0, hi.z / 2))
lamp = bpy.data.objects.new("HH_Lamp", bpy.data.lights.new("HH_Lamp", 'POINT')); lamp.data.energy = 60; lamp.data.color = (1, 0.55, 0.25)
lamp.location = mouth.location + Vector((0.3, 0, 0.2)); bpy.context.scene.collection.objects.link(lamp)
paths, rig = turntable(live, os.path.join(out, "turntable", f"HomeHeat_{V}_tt"), 2.2, cz, res=800,
                       views=(("front", 180), ("threeq", 220), ("side", 270), ("back", 20)), el=20, dist=1.9)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el=20, dist=1.9, size=2.2, centre=None):
    centre = centre or cz; r = R(ang); e = R(el); d = size * dist
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"HomeHeat_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
shot("fire_side", 245, el=15)
set_lit(False); lamp.hide_render = True
shot("out_threeq", 220); shot("out_fire_side", 245, el=15)
set_lit(True); lamp.hide_render = False
hubw = lever.matrix_world.translation
for nm, ang in (("needle_empty", 80), ("needle_full", -80)):
    lever.rotation_euler.y = R(ang); shot(nm, 180, el=10, dist=1.2, size=0.9, centre=hubw + Vector((0, 0, 0.1)))
lever.rotation_euler.y = 0
