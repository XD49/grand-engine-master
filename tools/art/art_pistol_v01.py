# ART-1 pistol v01: Tripo segment GLB -> rigid parts Frame / Bolt / Mag / Trigger, one atlas, FBX, turntable.
# blender -b --python art_pistol_v01.py -- <seg glb> <out dir> [dissolve deg] [key=value ...]
#   keys (defaults = the v01 build): N=128 V=s1_v01 resample=box|lanczos ps2=0|q|1 (q = 16 colours only, 1 = bake + 16 colours) render=1|0
#   PS2 pass (Lead 9 Dec): ... -- <glb> <out> 0 V=s1_v01b resample=lanczos ps2=1 render=0
# Tripo axes (GLB in Blender): length Y (muzzle +Y), up Z, 1.0 = whole length. We scale to 0.30 m and turn 180 deg
# so the muzzle points to Blender -Y = Unity +Z with the Raider4 FBX settings (forward -Z, up Y).
import bpy, sys, os, math, json
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector, Matrix

a = sys.argv[sys.argv.index("--") + 1:]; glb, out = a[0], os.path.abspath(a[1]); DIS = float(a[2]) if len(a) > 2 else 0.0; os.makedirs(out, exist_ok=True)
KV = dict(x.split("=", 1) for x in a[3:])
N = int(KV.get("N", 128)); V = KV.get("V", "s1_v01"); RES = KV.get("resample", "box"); PS2 = KV.get("ps2", "0"); RENDER = KV.get("render", "1") == "1"
K = int(KV.get("k", 16)); BEV = float(KV.get("bevel", 0.003))
L = 0.30
P = load_seg(glb)
transform_all(P, Matrix.Rotation(math.pi, 4, 'Z') @ Matrix.Scale(L, 4))

info = {}
# 128 px atlas = the game one (PS2 look). The Tripo 1024-512 px source textures stay in tripo-out for later stages.
APATH = os.path.join(out, f"Pistol_{V}_atlas_{N}.png")
M, info["atlas128"] = atlas(P, N, f"Pistol_atlas_{N}", APATH, gain=1.15, resample=RES)

# parts (Tripo part numbers, see the hand-over note)
frame = join(P, 0, 1, 2, 4, 5, 14, 15, 16, 18, 19); rename(frame, "PIS_Frame")
bolt = join(P, 3, 7, 8, 10, 11, 12, 13); rename(bolt, "PIS_Bolt")
mag = P[6]; rename(mag, "PIS_Mag")
trig = P[9]; rename(trig, "PIS_Trigger")
for o in (bolt, mag, trig): fill_holes(o)   # moving parts closed; frame left open (filling it streaked the texture)
if DIS > 0:
    for o in (frame, bolt, mag, trig): dissolve(o, DIS)
bpy.context.view_layer.update()

# pivots
glo, ghi = bbox(frame)
mlo, mhi = bbox(mag); tlo, thi = bbox(trig); blo, bhi = bbox(bolt)
# grip point: where the hand's web sits = top of the grip, behind the trigger
grip_y = thi.y + 0.020   # just behind the trigger (back = +Y)
grip = Vector((0, grip_y, thi.z))
root = bpy.data.objects.new("Pistol", None); root.empty_display_type = 'PLAIN_AXES'; root.empty_display_size = 0.05; bpy.context.scene.collection.objects.link(root)
root.location = grip; bpy.context.view_layer.update()
set_origin(frame, grip); parent_keep(frame, root)
set_origin(bolt, Vector((0, blo.y, (blo.z + bhi.z) / 2))); parent_keep(bolt, frame)          # slides along local +Y (back)
set_origin(mag, Vector((0, (mlo.y + mhi.y) / 2, mhi.z))); parent_keep(mag, frame)           # drops along local -Z
set_origin(trig, Vector((0, (tlo.y + thi.y) / 2, thi.z))); parent_keep(trig, frame)         # rotates about local X
muz = empty("PIS_Muzzle", Vector((0, glo.y, 0)), frame)
# muzzle at the barrel tip, on the bore line: bore centre = barrel part's centre height
bz = [frame.matrix_world @ v.co for v in frame.data.vertices if (frame.matrix_world @ v.co).y < glo.y + 0.01]
muz.location = Vector((0, 0, 0)); muz.matrix_world = Matrix.Translation(Vector((0, glo.y, sum(p.z for p in bz) / len(bz))))
muz.rotation_euler = (0, 0, math.pi)   # arrow (+Y) points out of the muzzle (-Y world)
grip_e = empty("PIS_Grip", grip, frame)
ej = empty("PIS_MagOut", Vector((0, (mlo.y + mhi.y) / 2, mlo.z - 0.06)), frame)

# move the root to the world origin so the FBX pivot = the grip
root.location = (0, 0, 0)
bpy.context.view_layer.update()
parts = [frame, bolt, mag, trig]
v, t = stats(parts)
info.update(parts={o.name: dict(verts=len(o.data.vertices), tris=len(o.data.loop_triangles)) for o in parts}, verts=v, tris=t)
lo = Vector((1e9,) * 3); hi = Vector((-1e9,) * 3)
for o in parts:
    l, h = bbox(o); lo = Vector([min(lo[i], l[i]) for i in range(3)]); hi = Vector([max(hi[i], h[i]) for i in range(3)])
info["size_m"] = [round(x, 3) for x in (hi - lo)]
info["surface_m2"] = round(sum(area(o) for o in parts), 4)
info["density_v_per_m"] = round(math.sqrt(v / info["surface_m2"]), 1)
info["pivots"] = {o.name: [round(x, 4) for x in o.matrix_world.translation] for o in parts + [muz, grip_e, ej]}
if PS2 != "0":
    img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]
    info["ps2"] = ps2_pass(parts, M, img, info["atlas128"]["part_slots"], APATH, bake=(PS2 == "1"), bevel_r=BEV, ao_dist=0.04, k=K,
                           debug=os.path.join(out, f"Pistol_{V}_dbg"))
print("INFO", json.dumps(info))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Pistol_{V}.blend"))
export_fbx([root] + parts + [muz, grip_e, ej], os.path.join(out, f"Pistol_{V}.fbx"))
json.dump(info, open(os.path.join(out, f"Pistol_{V}_numbers.json"), "w"), indent=1)
if not RENDER: print("NO RENDER"); sys.exit(0)

# turntable: lift so it rests on the grey ground (lowest point at z=0)
root.location = (0, 0, -lo.z); bpy.context.view_layer.update()
c = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, (hi.z - lo.z) / 2))
turntable(parts, os.path.join(out, "turntable", f"Pistol_{V}_tt"), max(hi - lo), c, res=700,
          views=(("left", 90), ("threeq", 40), ("right", 270), ("back34", 210)), el=15)

# moving-parts check: bolt back 3 cm, mag dropped 6 cm, trigger pulled 20 deg (render only, not saved)
root.location.z += 0.07; bolt.location.y += 0.03; mag.location.z -= 0.06; trig.rotation_euler.x = math.radians(-20)
sc = bpy.context.scene; cam = sc.camera; r = math.radians(90); e = math.radians(10); d = max(hi - lo) * 1.9
cam.location = (c.x - d * math.sin(r) * math.cos(e), c.y - d * math.cos(r) * math.cos(e), c.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
sc.render.filepath = os.path.join(out, "turntable", f"Pistol_{V}_tt_parts_moved.png"); bpy.ops.render.render(write_still=True)
