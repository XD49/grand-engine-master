# ART-1 turret v01: Tripo segment GLB -> rigid parts with yaw / pitch / recoil pivots, 3 clips (the pistol's own
# magazine mesh), yaw stops, frost shells, a wreck copy; one atlas; FBX x2; turntables.
# blender -b --python art_turret_v01.py -- <seg glb> <out dir> <pistol .blend> [atlas N=256]
# Tripo axes (GLB in Blender): barrel +X, up Z, height 0.85. We scale x2.1 (1.79 m tall, plate 1.68 x 1.72 m),
# put the yaw axis on the origin and the plate bottom on z=0, and turn the barrel to Blender -Y (= Unity +Z).
import bpy, bmesh, sys, os, math, json, random
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector, Matrix, Euler

a = sys.argv[sys.argv.index("--") + 1:]; glb, out, pistol = a[0], os.path.abspath(a[1]), os.path.abspath(a[2]); N = int(a[3]) if len(a) > 3 else 256
os.makedirs(out, exist_ok=True); R = math.radians
K = 2.1; YAW0 = Vector((-0.088, 0.005, -0.425))     # yaw axis (ring centre) and plate bottom, Tripo units
P = load_seg(glb)
MT = Matrix.Rotation(R(-90), 4, 'Z') @ Matrix.Scale(K, 4) @ Matrix.Translation(-YAW0)
transform_all(P, MT)
def tp(x, y, z): return MT @ Vector((x, y, z))       # Tripo point -> final point

for i in (7, 8): bpy.data.objects.remove(P.pop(i))    # Tripo's clip lumps; replaced by 3 real clips below
M, info_atlas = atlas(P, N, f"Turret_atlas_{N}", os.path.join(out, f"Turret_s1_v01_atlas_{N}.png"), gain=1.1)

def mat(name, rgb, metal=0.5, rough=0.6):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    m.diffuse_color = (*rgb, 1); return m
TRIM = mat("Turret_Trim_brass", (0.42, 0.33, 0.17), 0.7, 0.45)     # the 'precious' mark + the yaw stops
FROST = mat("Turret_Frost", (0.86, 0.9, 0.95), 0.0, 0.85)
SOCK = mat("Turret_Socket_dark", (0.12, 0.12, 0.13), 0.3, 0.8)

# ---- parts
base = P[0]; rename(base, "TUR_Base")
yawring = join(P, 2, 10, 12, 13, 14, 21, 9); rename(yawring, "TUR_YawRing")
cheekR = P[3]; rename(cheekR, "TUR_CheekR")
flue = join(P, 4, 11, 15, 16, 17, 18, 19, 20, 22, 23); rename(flue, "TUR_Flue")
feed = P[6]; rename(feed, "TUR_FeedBox")
gun = P[1]; rename(gun, "TUR_GunBody")
barrel = cut(gun, tp(0.20, 0, 0), (MT.to_3x3() @ Vector((1, 0, 0))).normalized(), "TUR_Barrel")
barrel = join({0: barrel, 5: P[5]}, 0, 5); rename(barrel, "TUR_Barrel")
for o in (feed, cheekR, flue, barrel): fill_holes(o)

# ---- pivots (empties) and hierarchy
root = empty("Turret", Vector((0, 0, 0)), None, 0.4); root.empty_display_type = 'PLAIN_AXES'
yaw_z = tp(0, 0, -0.315).z
piv = empty("TUR_Pivot", Vector((0, 0, yaw_z)), root, 0.5); piv.empty_display_type = 'CIRCLE'; piv.empty_display_size = 0.6   # yaw: rotate local Z
cra = empty("TUR_Cradle", tp(-0.05, 0.005, 0.07), piv, 0.3); cra.rotation_euler = (0, 0, 0)    # pitch: rotate local X
for o, p in ((base, root), (yawring, piv), (cheekR, piv), (flue, piv), (feed, piv)):
    set_origin(o, p.matrix_world.translation); parent_keep(o, p)
set_origin(gun, cra.matrix_world.translation); parent_keep(gun, cra)
blo, bhi = bbox(barrel)
set_origin(barrel, Vector((0, bhi.y, tp(0, 0.006, 0.136).z))); parent_keep(barrel, gun)     # breech end; recoil = +local Y
mz = empty("TUR_Muzzle", Vector((0, blo.y, tp(0, 0.006, 0.136).z)), barrel, 0.3); mz.rotation_euler = (0, 0, math.pi)
bpy.context.view_layer.update()

# ---- yaw stops: brass pin on the ring front, two lugs on the plate at +-66 deg (arc 120 deg incl. the pin)
ring_r = 0.272 * K   # ring outer radius
pin = box("TUR_StopPin", (-0.05, -ring_r - 0.07, yaw_z + 0.02), (0.05, -ring_r + 0.02, yaw_z + 0.12), TRIM); parent_keep(pin, piv)
stops = []
for s, nm in ((1, "TUR_StopL"), (-1, "TUR_StopR")):
    ang = R(66) * s; rr = ring_r + 0.03
    o = box(nm, (-0.06, -0.06, yaw_z - 0.02), (0.06, 0.06, yaw_z + 0.16), TRIM)
    o.location = (math.sin(ang) * rr, -math.cos(ang) * rr, 0); o.rotation_euler = (0, 0, ang)
    bpy.context.view_layer.update(); parent_keep(o, base); stops.append(o)
# brass band on the yaw ring (the 'precious' mark, and it shows the ring turning)
bpy.ops.mesh.primitive_torus_add(major_radius=ring_r - 0.01, minor_radius=0.018, major_segments=24, minor_segments=6, location=(0, 0, yaw_z + 0.035))
band = bpy.context.active_object; rename(band, "TUR_RingBand"); band.data.materials.append(TRIM); parent_keep(band, piv)

# ---- clips: the pistol's own magazine, 3 standing in sockets on the feed box top
with bpy.data.libraries.load(pistol, link=False) as (src, dst): dst.objects = ["PIS_Mag"]
pm = dst.objects[0]; pm.parent = None
flo, fhi = bbox(feed); top = fhi.z
mag_lo, mag_hi = bbox(pm, world=False)
clips = []; socks = []
cx, cy = (flo.x + fhi.x) / 2, (flo.y + fhi.y) / 2
for k in range(3):
    # clips stand in a row across the box (row along world X), long side along Y like in the pistol
    x = cx + (k - 1) * 0.11
    c = pm.copy(); c.data = pm.data; bpy.context.scene.collection.objects.link(c); c.name = f"TUR_Clip_{k + 1}"
    c.location = (x, cy, top - 0.025 - mag_lo.z + (mag_lo.z - mag_hi.z) * 0.0 + (mag_hi.z - mag_lo.z) * 0.0)
    # mag origin is at its TOP; stand it so its bottom sits 2.5 cm inside the box top
    c.location.z = top - 0.025 + (mag_hi.z - mag_lo.z); bpy.context.view_layer.update(); parent_keep(c, feed); clips.append(c)
    so = box(f"TUR_ClipSocket_{k + 1}", (x - 0.045, cy - 0.055, top - 0.004), (x + 0.045, cy + 0.055, top + 0.012), SOCK); parent_keep(so, feed); socks.append(so)
socket_all = join({i: o for i, o in enumerate(socks)}, 0, 1, 2); rename(socket_all, "TUR_ClipSockets")
# empty flag: a brass plate on a hinge at the feed box's outer side. Up = clips in, swings down/out 100 deg when empty
hx = flo.x - 0.012
f1 = box("TUR_EmptyFlag", (hx - 0.015, cy - 0.015, top - 0.06), (hx + 0.005, cy + 0.015, top + 0.26), TRIM)
f2 = box("f2", (hx - 0.018, cy - 0.08, top + 0.14), (hx + 0.008, cy + 0.08, top + 0.30), TRIM)
flag = join({0: f1, 1: f2}, 0, 1); rename(flag, "TUR_EmptyFlag")
set_origin(flag, Vector((hx, cy, top - 0.04))); parent_keep(flag, feed)   # rotate local Y: 0 = loaded (up), -100 deg = empty (down, outward)
ammo = empty("TUR_AmmoIn", Vector((cx, cy, top + 0.15)), feed, 0.2); ammo.rotation_euler = (math.pi, 0, 0)
fl_lo, fl_hi = bbox(flue)
flue_top = empty("TUR_FlueTop", Vector(((fl_lo.x + fl_hi.x) / 2, (fl_lo.y + fl_hi.y) / 2, fl_hi.z)), flue, 0.2)
bpy.data.objects.remove(pm)

# ---- frost shells: up-facing faces copied 5 mm out along the normal (hidden when warm; the Coder fades them)
def frost(src_objs, name, parent):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); inv = parent.matrix_world.inverted()
    for o in src_objs:
        tmp = bmesh.new(); tmp.from_mesh(o.data); tmp.transform(inv @ o.matrix_world); tmp.normal_update()
        kill = [f for f in tmp.faces if f.normal.z < 0.55]; bmesh.ops.delete(tmp, geom=kill, context='FACES')
        for v in tmp.verts: v.co += v.normal * 0.005
        t2 = bpy.data.meshes.new("t"); tmp.to_mesh(t2); tmp.free(); bm.from_mesh(t2); bpy.data.meshes.remove(t2)
    bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    me.materials.append(FROST); o.parent = parent; return o
fr = [frost([base] + stops, "TUR_Frost_Base", root), frost([yawring, cheekR, flue, feed], "TUR_Frost_Yaw", piv), frost([gun, barrel], "TUR_Frost_Gun", gun)]

live = [base, yawring, cheekR, flue, feed, gun, barrel, pin, band, socket_all, flag] + stops + clips
empties = [root, piv, cra, mz, ammo, flue_top]
bpy.context.view_layer.update()
v, t = stats(live); fv, ft = stats(fr)
lo = Vector((1e9,) * 3); hi = Vector((-1e9,) * 3)
for o in live:
    l, h = bbox(o); lo = Vector([min(lo[i], l[i]) for i in range(3)]); hi = Vector([max(hi[i], h[i]) for i in range(3)])
surf = sum(area(o) for o in live)
info = dict(atlas=info_atlas, verts=v, tris=t, frost_tris=ft, size_m=[round(x, 3) for x in (hi - lo)], surface_m2=round(surf, 2),
            density_v_per_m=round(math.sqrt(v / surf), 1),
            parts={o.name: len(o.data.loop_triangles) for o in live + fr},
            pivots={o.name: [round(x, 3) for x in o.matrix_world.translation] for o in empties + [barrel]})
print("INFO", json.dumps(info))
col = bpy.data.collections.new("Turret"); bpy.context.scene.collection.children.link(col)
for o in live + fr + empties:
    for c in o.users_collection: c.objects.unlink(o)
    col.objects.link(o)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, "Turret_s1_v01.blend"))
export_fbx(live + fr + empties, os.path.join(out, "Turret_s1_v01.fbx"))

# ---- turntable (frost hidden = warm), then a frozen one, then the clip states
for o in fr: o.hide_render = True
c0 = Vector((0, 0, (hi.z) / 2))
paths, rig = turntable(live, os.path.join(out, "turntable", "Turret_s1_v01_tt"), 2.2, c0, res=800,
                       views=(("front", 0), ("threeq", 40), ("side", 90), ("back", 205)), el=20, dist=1.9)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el=20, dist=1.9):
    r = R(ang); e = R(el); d = 2.2 * dist
    cam.location = (-d * math.sin(r) * math.cos(e), -d * math.cos(r) * math.cos(e), c0.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"Turret_s1_v01_{name}.png"); bpy.ops.render.render(write_still=True)
for o in fr: o.hide_render = False
shot("frozen", 40)
for o in fr: o.hide_render = True
for o in clips: o.hide_render = True
flag.rotation_euler.y = R(-100)
piv.rotation_euler.z = R(55); cra.rotation_euler.x = R(12); barrel.location.y += 0.08
shot("empty_aimed", 40)
piv.rotation_euler.z = 0; cra.rotation_euler.x = 0; barrel.location.y -= 0.08; flag.rotation_euler.y = 0
for o in clips: o.hide_render = False
shot("top_arc", 0, el=89, dist=1.6)

# ---- wreck: the same parts, broken apart and fallen (static copy, own FBX)
wr = bpy.data.objects.new("TurretWreck", None); bpy.context.scene.collection.objects.link(wr)
def wcopy(o, loc, rot, drop_to_ground=True):
    n = o.copy(); n.data = o.data; n.parent = None; n.hide_render = False; bpy.context.scene.collection.objects.link(n); n.name = o.name.replace("TUR_", "WRK_")
    n.matrix_world = o.matrix_world.copy(); n.location = n.location + Vector(loc); n.rotation_euler = Euler([n.rotation_euler[i] + R(rot[i]) for i in range(3)])
    bpy.context.view_layer.update()
    if drop_to_ground:
        l, h = bbox(n); n.location.z -= l.z
    bpy.context.view_layer.update(); parent_keep(n, wr); return n
for o in live: o.hide_render = True
W = []
W.append(wcopy(base, (0, 0, 0), (0, 2, 0), False))
W += [wcopy(s, (0, 0, 0), (0, 0, 0), False) for s in stops]
W.append(wcopy(yawring, (0.10, 0.05, -0.02), (9, -6, 25), False))     # ring knocked off its seat, tilted
W.append(wcopy(band, (0.10, 0.05, -0.02), (9, -6, 25), False))
W.append(wcopy(pin, (0.10, 0.05, -0.04), (9, -6, 25), False))
W.append(wcopy(cheekR, (0.95, 0.25, 0), (-88, 0, 35)))                  # right cheek torn off, lying on its side
W.append(wcopy(gun, (-0.35, -0.95, 0), (8, 85, 150)))                  # gun body thrown forward-left, on its side
W.append(wcopy(barrel, (0.35, -1.45, 0), (0, 8, 70)))                 # barrel separate, flat on the snow
W.append(wcopy(feed, (-0.55, 0.45, 0), (0, -100, 15)))                 # feed box tipped over
W.append(wcopy(socket_all, (-0.55, 0.45, 0), (0, -100, 15)))
W.append(wcopy(flag, (-0.6, -0.4, 0), (0, 90, 30)))
W.append(wcopy(flue, (-0.15, 0.95, 0), (88, 0, 115)))                  # flue snapped off behind
random.seed(3)
for k, cobj in enumerate(clips):
    W.append(wcopy(cobj, (-0.95 + 0.25 * k + random.uniform(-0.1, 0.1), 0.75 + random.uniform(-0.2, 0.2), 0), (90, random.uniform(-20, 20), random.uniform(0, 180))))
bpy.context.view_layer.update()
wv, wt = stats(W); print("WRECK", wv, wt, len(W))
wcol = bpy.data.collections.new("TurretWreck"); bpy.context.scene.collection.children.link(wcol)
for o in W + [wr]:
    for c in o.users_collection: c.objects.unlink(o)
    wcol.objects.link(o)
for o in W: o.data = o.data.copy()   # own mesh data (wreck can get its own scorch later)
export_fbx([wr] + W, os.path.join(out, "TurretWreck_s1_v01.fbx"))
for nm, ang in (("wreck_threeq", 40), ("wreck_back", 220)):
    shot(nm, ang, el=35, dist=3.1)
for o in W: o.hide_render = True
for o in live: o.hide_render = False
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, "Turret_s1_v01.blend"))
json.dump(dict(info, wreck=dict(verts=wv, tris=wt, parts=len(W))), open(os.path.join(out, "Turret_s1_v01_numbers.json"), "w"), indent=1)
