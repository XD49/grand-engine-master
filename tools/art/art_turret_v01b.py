# ART-1 turret s1 v01b (Lead, 9 Dec): same Tripo parts as v01, but
#   - 360 deg yaw, NO stops: TUR_StopL/R + TUR_StopPin removed
#   - a toothed ring gear on the yaw ring (TUR_RingGear, turns with the head) + a slow drive on the plate:
#     TUR_YawDrive (gear box + drum, static) with TUR_YawPinion (spins on local Z, RATIO turns per head turn, opposite way)
#   - worn brass (dark, steel edges) from the atlas for gear, pinion and flag; the flag is a thin plate on a pin
#   - TUR_Mantlet: a lighter steel plate + collar at the front of the gun (pitches with it) so the front reads at 20 m
#   - dark inner plates: hopper floor (TUR_HopperFloor), gun body holes, wreck holes
#   - turned to MATCH THE GREY BOX (tools/blender/make_ld_turret_s0.py): barrel along Blender +Y, ammo side +X,
#     origin = footprint centre on the ground. TUR_Muzzle local +Y = shot direction.
# blender -b --python art_turret_v01b.py -- <seg glb> <out dir> <pistol .blend> [atlas N=256] [render 0/1] [V=s1_v01b] [resample box|lanczos] [ps2 0|q|1]
#   PS2 pass (Lead 9 Dec, fixes a+b): ... <pistol s1_v01b .blend> 512 0 s1_v01c lanczos 1   (1 = bake cavity/edges + 16 colours, q = 16 colours only)
import bpy, bmesh, sys, os, math, json, random
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector, Matrix, Euler

a = sys.argv[sys.argv.index("--") + 1:]; glb, out, pistol = a[0], os.path.abspath(a[1]), os.path.abspath(a[2])
N = int(a[3]) if len(a) > 3 else 256; RENDER = (a[4] == "1") if len(a) > 4 else False
V = a[5] if len(a) > 5 else "s1_v01b"; RES = a[6] if len(a) > 6 else "box"; PS2 = a[7] if len(a) > 7 else "0"
KCOL = int(a[8]) if len(a) > 8 else 16; BEV = float(a[9]) if len(a) > 9 else 0.012; MED = int(a[10]) if len(a) > 10 else 0
os.makedirs(out, exist_ok=True); R = math.radians
K = 2.1; YAW0 = Vector((-0.088, 0.005, -0.425))
P = load_seg(glb)
MT = Matrix.Rotation(R(90), 4, 'Z') @ Matrix.Scale(K, 4) @ Matrix.Translation(-YAW0)     # barrel -> +Y (grey box)
transform_all(P, MT)
def tp(x, y, z): return MT @ Vector((x, y, z))
for i in (7, 8): bpy.data.objects.remove(P.pop(i))

# ---- hand-made atlas tiles
rng = np.random.default_rng(7)
def tile(s, rgb, var, edge_rgb=None, edge=1, specks=0.0, rivets=False):
    t = np.ones((s, s, 4), np.float32); n = 1 + var * (rng.random((s, s)) * 2 - 1)
    for c in range(3): t[..., c] = rgb[c] * n
    if specks: m = rng.random((s, s)) < specks; t[m, :3] *= 0.55
    if edge_rgb is not None:
        e = np.zeros((s, s), bool); e[:edge] = e[-edge:] = True; e[:, :edge] = e[:, -edge:] = True
        jag = rng.random((s, s)) < 0.35; e2 = np.zeros((s, s), bool); e2[edge] = e2[-edge - 1] = True; e2[:, edge] = e2[:, -edge - 1] = True
        t[e | (e2 & jag), :3] = np.array(edge_rgb) * (1 + 0.1 * (rng.random(((e | (e2 & jag)).sum(), 1)) - 0.5))
    if rivets:
        for (y, x) in ((2, 2), (2, s - 3), (s - 3, 2), (s - 3, s - 3)): t[y, x, :3] *= 0.45
    t[..., :3] = np.clip(t[..., :3], 0, 1); t[..., 3] = 1; return t
TS = max(1, N // 256)   # hand-made tiles scale with the atlas so their texel density stays the same
EXTRA = {"brass": tile(16 * TS, (0.30, 0.22, 0.10), 0.12, edge_rgb=(0.36, 0.36, 0.37), edge=TS, specks=0.06),
         "mantlet": tile(16 * TS, (0.40, 0.41, 0.43), 0.08, edge_rgb=(0.52, 0.53, 0.55), edge=TS, rivets=True),
         "dark": tile(8 * TS, (0.11, 0.11, 0.12), 0.08)}
APATH = os.path.join(out, f"Turret_{V}_atlas_{N}.png")
M, info_atlas = atlas(P, N, f"Turret_atlas_{N}", APATH, gain=1.1, extra=EXTRA, resample=RES)
SL = info_atlas["extra"]
def brass(o): uv_tile(o, SL["brass"], N); o.data.materials.clear(); o.data.materials.append(M)
FROST = bpy.data.materials.new("Turret_Frost"); FROST.use_nodes = True
fb = FROST.node_tree.nodes["Principled BSDF"]; fb.inputs["Base Color"].default_value = (0.86, 0.9, 0.95, 1); fb.inputs["Roughness"].default_value = 0.85

# ---- parts
base = P[0]; rename(base, "TUR_Base")
yawring = join(P, 2, 10, 12, 13, 14, 21, 9); rename(yawring, "TUR_YawRing")
cheekR = P[3]; rename(cheekR, "TUR_CheekR")
flue = join(P, 4, 11, 15, 16, 17, 18, 19, 20, 22, 23); rename(flue, "TUR_Flue")
feed = P[6]; rename(feed, "TUR_FeedBox")
gun = P[1]; rename(gun, "TUR_GunBody")
fwd = (MT.to_3x3() @ Vector((1, 0, 0))).normalized()
barrel = cut(gun, tp(0.20, 0, 0), fwd, "TUR_Barrel")
barrel = join({0: barrel, 5: P[5]}, 0, 5); rename(barrel, "TUR_Barrel")
for o in (feed, cheekR, flue, barrel): fill_holes(o)
n_gun_fill = fill_holes_tile(gun, SL["dark"], N)

# ---- pivots
root = empty("Turret", Vector((0, 0, 0)), None, 0.4); root.empty_display_type = 'PLAIN_AXES'
yaw_z = tp(0, 0, -0.315).z
piv = empty("TUR_Pivot", Vector((0, 0, yaw_z)), root, 0.5); piv.empty_display_type = 'CIRCLE'; piv.empty_display_size = 0.6   # yaw: local Z, 360
cra = empty("TUR_Cradle", tp(-0.05, 0.005, 0.07), piv, 0.3)                                                                    # pitch: local X
for o, p in ((base, root), (yawring, piv), (cheekR, piv), (flue, piv), (feed, piv)):
    set_origin(o, p.matrix_world.translation); parent_keep(o, p)
set_origin(gun, cra.matrix_world.translation); parent_keep(gun, cra)
blo, bhi = bbox(barrel); bz = tp(0, 0.006, 0.136).z
set_origin(barrel, Vector((0, blo.y, bz))); parent_keep(barrel, gun)          # breech end; recoil = local -Y
mz = empty("TUR_Muzzle", Vector((0, bhi.y, bz)), barrel, 0.3)                    # local +Y = shot direction (as the grey box)
bpy.context.view_layer.update()

# ---- measure the ring: outer radius of the yaw ring near its foot, and the base top under the drive
def radial_max(o, z0, z1):
    r = 0.0
    for v in o.data.vertices:
        w = o.matrix_world @ v.co
        if z0 <= w.z <= z1: r = max(r, math.hypot(w.x, w.y))
    return r
# the base has a raised collar round the ring (to r ~0.72, top ~0.3 m); the yaw ring's flange sits on it to r ~0.67.
# So the gear sits ON the collar top, hugging the flange edge (inside the collar it would be buried - v01's torus was).
collar_top = max((base.matrix_world @ v.co).z for v in base.data.vertices if 0.55 < math.hypot(*(base.matrix_world @ v.co).xy) < 0.75)
ring_r = radial_max(yawring, collar_top - 0.05, collar_top + 0.03) or 0.272 * K
print("RING_R", round(ring_r, 3), "COLLAR_TOP", round(collar_top, 3))

def bm_obj(name, bm, parent=None):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o); me.materials.append(M); bpy.context.view_layer.update()
    if parent: parent_keep(o, parent)
    return o
def add_box(bm, c, size, rotz=0.0):
    g = bmesh.ops.create_cube(bm, size=1.0)["verts"]
    bmesh.ops.scale(bm, vec=size, verts=g); bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(rotz, 3, 'Z'))
    bmesh.ops.translate(bm, vec=c, verts=g)
def add_cyl(bm, c, r, h, seg, axis='Z', r2=None):
    g = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=seg, radius1=r, radius2=r if r2 is None else r2, depth=h)["verts"]
    if axis != 'Z': bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(R(90), 3, 'X' if axis == 'Y' else 'Y'))
    bmesh.ops.translate(bm, vec=c, verts=g)
def gear(bm, c, r_root, r_tip, z0, z1, teeth, band_seg=None, hub=None):
    """A spur gear: a band (cylinder) + box teeth. c = centre (x, y); z0..z1 = face width."""
    h = z1 - z0; zc = (z0 + z1) / 2
    add_cyl(bm, Vector((c[0], c[1], zc)), r_root, h, band_seg or teeth * 2)
    pitch = 2 * math.pi / teeth; w = 2 * r_tip * math.sin(pitch / 4) * 1.15; d = r_tip - r_root + 0.01
    for k in range(teeth):
        ang = k * pitch; rr = r_root + d / 2 - 0.01
        add_box(bm, Vector((c[0] + math.cos(ang) * rr, c[1] + math.sin(ang) * rr, zc)), (d, w, h * 0.92), ang)

def toothed_ring(bm, c, r_in, r_root, r_tip, z0, z1, teeth, phase=0.0, slot=None):
    """One joined spur gear: tapered teeth on a band (r_in..r_root), flat top/bottom, all one mesh.
    UVs into the brass tile: body = brass, tooth tips land on the tile's steel border (edge wear). Returns the new faces."""
    uvl = bm.loops.layers.uv.verify(); x, y, sz = slot; p = 2 * math.pi / teeth; h = z1 - z0
    def U(uf, vf): return ((x + 0.5 + uf * (sz - 1)) / N, (y + 0.5 + vf * (sz - 1)) / N)
    rad = lambda r: 0.3 + 0.7 * (r - r_in) / (r_tip - r_in)
    o_ang, o_r = [], []                                                    # outer profile: 4 points per tooth
    for k in range(teeth):
        th = phase + k * p
        for da, r in ((-0.30, r_root), (-0.16, r_tip), (0.16, r_tip), (0.30, r_root)): o_ang.append(th + da * p); o_r.append(r)
    i_ang = [phase + k * p - 0.30 * p for k in range(teeth)]               # inner: 1 point per tooth
    def V(a, r, z): return bm.verts.new((c[0] + math.cos(a) * r, c[1] + math.sin(a) * r, z))
    OT = [V(a, r, z1) for a, r in zip(o_ang, o_r)]; OB = [V(a, r, z0) for a, r in zip(o_ang, o_r)]
    IT = [V(a, r_in, z1) for a in i_ang]; IB = [V(a, r_in, z0) for a in i_ang]
    new = []
    def face(vs, uvs):
        f = bm.faces.new(vs); new.append(f)
        for l, uv in zip(f.loops, uvs): l[uvl].uv = U(*uv)
        return f
    n = 4 * teeth
    for k in range(teeth):
        k1 = (k + 1) % teeth; oi = [4 * k + j for j in range(4)] + [(4 * k + 4) % n]
        ts = [((o_ang[i] - i_ang[k]) % (2 * math.pi)) / p for i in oi]
        top = [IT[k]] + [OT[i] for i in oi] + [IT[k1]]
        tuv = [(0.25, 0.3)] + [(0.25 + 0.5 * t, rad(o_r[i])) for t, i in zip(ts, oi)] + [(0.75, 0.3)]
        face(top[::-1], tuv[::-1])                                         # top faces up (ccw seen from above)
        face([IB[k]] + [OB[i] for i in oi] + [IB[k1]], tuv)
        face([IT[k], IT[k1], IB[k1], IB[k]], [(0.25, 0.3), (0.75, 0.3), (0.75, 0.3), (0.25, 0.3)])
    for i in range(n):                                                     # outer side: flanks brass->steel, tips steel
        j = (i + 1) % n; a, b = rad(o_r[i]), rad(o_r[j])
        face([OB[i], OB[j], OT[j], OT[i]], [(0.3, a), (0.3, b), (0.7, b), (0.7, a)])
    bmesh.ops.recalc_face_normals(bm, faces=new)
    return new

# ---- ring gear on the yaw ring (turns with the head): 48 real teeth joined to the band (Lead 9 Dec)
T_RING = 48
g0, g1 = collar_top + 0.002, collar_top + 0.060
R_PITCH = ring_r + 0.0175; T_DEPTH = 0.035
dang = R(135)                                                              # drive at the front-left diagonal (-X, +Y)
bm = bmesh.new(); toothed_ring(bm, (0, 0), ring_r - 0.012, R_PITCH - T_DEPTH / 2, R_PITCH + T_DEPTH / 2, g0, g1, T_RING, phase=dang, slot=SL["brass"])
ringgear = bm_obj("TUR_RingGear", bm); parent_keep(ringgear, piv)

# ---- yaw drive on the plate: gear box + drum (static) and the pinion (spins). Front-left diagonal (-X, +Y).
T_PIN = 8
RP_PITCH = R_PITCH * T_PIN / T_RING                                       # same tooth size as the ring -> they mesh
cdist = R_PITCH + RP_PITCH + 0.003
pc = Vector((math.cos(dang) * cdist, math.sin(dang) * cdist, 0))
def base_top_at(x, y, rad=0.12):
    z = 0.0
    for v in base.data.vertices:
        w = base.matrix_world @ v.co
        if math.hypot(w.x - x, w.y - y) < rad: z = max(z, w.z)
    return z
bt = min(max(base_top_at(pc.x, pc.y, 0.05), 0.08), g0 - 0.10); print("BASE_TOP_AT_DRIVE", round(bt, 3))   # plate top is ~0.082 m
bm = bmesh.new()
hb = g0 - 0.012 - bt                                                     # box from the plate up to just under the pinion
add_box(bm, Vector((pc.x, pc.y, bt + hb / 2)), (0.26, 0.26, hb), dang)
ta = dang + R(90); tv = Vector((math.cos(ta), math.sin(ta), 0))          # tangent: the drum (worm casing) lies along it
oc = pc + Vector((math.cos(dang), math.sin(dang), 0)) * 0.13            # outer side of the box
g = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=10, radius1=0.065, radius2=0.065, depth=0.34)["verts"]
bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(R(90), 3, 'X'))
bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(ta - R(90), 3, 'Z'))
bmesh.ops.translate(bm, vec=Vector((oc.x, oc.y, bt + 0.075)), verts=g)
for s in (-1, 1):                                                        # drum end caps (flanges)
    fc = oc + tv * (0.17 * s)
    g = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=10, radius1=0.08, radius2=0.08, depth=0.03)["verts"]
    bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(R(90), 3, 'X'))
    bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(ta - R(90), 3, 'Z'))
    bmesh.ops.translate(bm, vec=Vector((fc.x, fc.y, bt + 0.075)), verts=g)
drive = bm_obj("TUR_YawDrive", bm)
# the drive takes its look from the base's own steel: copy base UVs is not possible on new mesh -> use the mantlet steel tile, darker read
uv_tile(drive, SL["mantlet"], N); set_origin(drive, Vector((pc.x, pc.y, bt))); parent_keep(drive, base)
bm = bmesh.new()
toothed_ring(bm, (0, 0), 0.032, RP_PITCH - T_DEPTH / 2, RP_PITCH + T_DEPTH / 2, -(g1 - g0) / 2, (g1 - g0) / 2, T_PIN,
             phase=dang + math.pi + math.pi / T_PIN, slot=SL["brass"])   # a gap faces the ring tooth at the contact point
nut = bmesh.new(); add_cyl(nut, Vector((0, 0, 0.05)), 0.03, 0.07, 8); add_box(nut, Vector((0, 0, 0.09)), (0.07, 0.07, 0.025))
nuto = bm_obj("TUR_PinionNut_tmp", nut); uv_tile(nuto, SL["mantlet"], N)   # steel nut on the brass gear
pin = bm_obj("TUR_YawPinion", bm)
bpy.ops.object.select_all(action='DESELECT'); pin.select_set(True); nuto.select_set(True); bpy.context.view_layer.objects.active = pin; bpy.ops.object.join()
pin.location = (pc.x, pc.y, (g0 + g1) / 2); bpy.context.view_layer.update(); parent_keep(pin, drive)
RATIO = T_RING / T_PIN   # pinion turns per head turn (opposite direction)

# ---- mantlet: lighter steel plate + collar at the gun's front (child of the gun, pitches with it)
glo, ghi = bbox(gun); front_y = blo.y
bm = bmesh.new()
add_box(bm, Vector((0, front_y + 0.025, bz)), (0.44, 0.05, 0.38))
add_cyl(bm, Vector((0, front_y + 0.09, bz)), 0.085, 0.09, 10, axis='Y')
mant = bm_obj("TUR_Mantlet", bm); uv_tile(mant, SL["mantlet"], N); set_origin(mant, cra.matrix_world.translation); parent_keep(mant, gun)

# ---- clips (the pistol's own magazine) + hopper floor + flag
with bpy.data.libraries.load(pistol, link=False) as (src, dst): dst.objects = ["PIS_Mag"]
pm = dst.objects[0]; pm.parent = None
flo, fhi = bbox(feed); top = fhi.z
mag_lo, mag_hi = bbox(pm, world=False)
cx, cy = (flo.x + fhi.x) / 2, (flo.y + fhi.y) / 2
bm = bmesh.new(); add_box(bm, Vector((cx, cy, top - 0.035)), (fhi.x - flo.x - 0.04, fhi.y - flo.y - 0.04, 0.02))
hfloor = bm_obj("TUR_HopperFloor", bm); uv_tile(hfloor, SL["dark"], N); parent_keep(hfloor, feed)
clips = []; socks = []
SOCK = bpy.data.materials.new("Turret_Socket_dark"); SOCK.diffuse_color = (0.12, 0.12, 0.13, 1)
for k in range(3):
    x = cx + (k - 1) * 0.11
    c = pm.copy(); c.data = pm.data; bpy.context.scene.collection.objects.link(c); c.name = f"TUR_Clip_{k + 1}"
    c.location = (x, cy, top - 0.025 + (mag_hi.z - mag_lo.z)); bpy.context.view_layer.update(); parent_keep(c, feed); clips.append(c)
    so = box(f"TUR_ClipSocket_{k + 1}", (x - 0.045, cy - 0.055, top - 0.025), (x + 0.045, cy + 0.055, top + 0.012), M); parent_keep(so, feed); socks.append(so)
socket_all = join({i: o for i, o in enumerate(socks)}, 0, 1, 2); rename(socket_all, "TUR_ClipSockets"); uv_tile(socket_all, SL["dark"], N)
# empty flag: a thin brass plate on a pin, hinged at the box's outer (+X, loading) side. Rotate local Y: 0 = clips in (up), +100 = empty (down, out)
hx = fhi.x + 0.02
bm = bmesh.new()
add_cyl(bm, Vector((hx, cy, top + 0.10)), 0.008, 0.30, 6)                # the pin
add_box(bm, Vector((hx, cy, top + 0.20)), (0.008, 0.15, 0.11))           # the plate (8 mm)
add_cyl(bm, Vector((hx, cy, top - 0.045)), 0.02, 0.03, 6, axis='X')      # hinge knuckle
flag = bm_obj("TUR_EmptyFlag", bm); brass(flag); set_origin(flag, Vector((hx, cy, top - 0.045))); parent_keep(flag, feed)
ammo = empty("TUR_AmmoIn", Vector((cx, cy, top + 0.15)), feed, 0.2); ammo.rotation_euler = (math.pi, 0, 0)
fl_lo, fl_hi = bbox(flue)
flue_top = empty("TUR_FlueTop", Vector(((fl_lo.x + fl_hi.x) / 2, (fl_lo.y + fl_hi.y) / 2, fl_hi.z)), flue, 0.2)
bpy.data.objects.remove(pm)

# ---- frost shells (as v01)
def frost(src_objs, name, parent):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); inv = parent.matrix_world.inverted()
    for o in src_objs:
        tmp = bmesh.new(); tmp.from_mesh(o.data); tmp.transform(inv @ o.matrix_world); tmp.normal_update()
        kill = [f for f in tmp.faces if f.normal.z < 0.55]; bmesh.ops.delete(tmp, geom=kill, context='FACES')
        for v in tmp.verts: v.co += v.normal * 0.005
        t2 = bpy.data.meshes.new("t"); tmp.to_mesh(t2); tmp.free(); bm.from_mesh(t2); bpy.data.meshes.remove(t2)
    bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    me.materials.append(FROST); o.parent = parent; return o
fr = [frost([base, drive], "TUR_Frost_Base", root), frost([yawring, cheekR, flue, feed], "TUR_Frost_Yaw", piv), frost([gun, barrel, mant], "TUR_Frost_Gun", gun)]

live = [base, drive, pin, yawring, ringgear, cheekR, flue, feed, hfloor, gun, mant, barrel, socket_all, flag] + clips
empties = [root, piv, cra, mz, ammo, flue_top]
bpy.context.view_layer.update()
ps2_info = None
if PS2 != "0":   # rest pose, frost shells hidden from the bake (they use their own material anyway)
    img = [n.image for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]
    ps2_info = ps2_pass(live, M, img, info_atlas["part_slots"], APATH, bake=(PS2 == "1"), k=KCOL, bevel_r=BEV, median=MED,
                         debug=os.path.join(out, f"Turret_{V}_dbg"))
v, t = stats(live); fv, ft = stats(fr)
lo = Vector((1e9,) * 3); hi = Vector((-1e9,) * 3)
for o in live:
    l, h = bbox(o); lo = Vector([min(lo[i], l[i]) for i in range(3)]); hi = Vector([max(hi[i], h[i]) for i in range(3)])
surf = sum(area(o) for o in live)
info = dict(version=V, atlas=info_atlas, ps2=ps2_info, verts=v, tris=t, frost_tris=ft, size_m=[round(x, 3) for x in (hi - lo)], surface_m2=round(surf, 2),
            density_v_per_m=round(math.sqrt(v / surf), 1), ring_r=round(ring_r, 3), yaw_drive=dict(ring_teeth=T_RING, pinion_teeth=T_PIN, pinion_turns_per_head_turn=RATIO,
            pinion_dir="opposite to the head"), gun_holes_filled=n_gun_fill,
            parts={o.name: len(o.data.loop_triangles) for o in live + fr},
            pivots={o.name: [round(x, 3) for x in o.matrix_world.translation] for o in empties + [barrel, pin, flag, drive, mant]})
print("INFO", json.dumps(info))
col = bpy.data.collections.new("Turret"); bpy.context.scene.collection.children.link(col)
for o in live + fr + empties:
    for c in o.users_collection: c.objects.unlink(o)
    col.objects.link(o)
export_fbx(live + fr + empties, os.path.join(out, f"Turret_{V}.fbx"))

# ---- wreck: copies thrown apart (v01 layout mirrored for the +Y front), with the open holes closed by dark plates
wr = bpy.data.objects.new("TurretWreck", None); bpy.context.scene.collection.objects.link(wr)
def wcopy(o, loc, rot, drop_to_ground=True, close=False):
    n = o.copy(); n.data = o.data.copy(); n.parent = None; n.hide_render = False; bpy.context.scene.collection.objects.link(n); n.name = o.name.replace("TUR_", "WRK_")
    n.matrix_world = o.matrix_world.copy(); n.location = n.location + Vector(loc); n.rotation_euler = Euler([n.rotation_euler[i] + R(rot[i]) for i in range(3)])
    bpy.context.view_layer.update()
    if close: fill_holes_tile(n, SL["dark"], N)
    if drop_to_ground:
        l, h = bbox(n); n.location.z -= l.z
    bpy.context.view_layer.update(); parent_keep(n, wr); return n
W = []
W.append(wcopy(base, (0, 0, 0), (0, 2, 0), False))
W.append(wcopy(drive, (0, 0, 0), (0, 0, 0), False))
W.append(wcopy(pin, (-0.05, 0.12, -0.08), (35, 0, 0), True))                  # pinion knocked off its shaft
W.append(wcopy(yawring, (-0.10, -0.05, -0.02), (9, -6, 25), False, close=True))
W.append(wcopy(ringgear, (-0.10, -0.05, -0.02), (9, -6, 25), False))
W.append(wcopy(cheekR, (-0.95, -0.25, 0), (-88, 0, 35), close=True))
W.append(wcopy(gun, (0.35, 0.95, 0), (8, 85, 150), close=True))
W.append(wcopy(mant, (0.60, 1.25, 0), (80, 0, 20)))                           # mantlet torn off, face up
W.append(wcopy(barrel, (-0.35, 1.45, 0), (0, 8, 70)))
W.append(wcopy(feed, (0.55, -0.45, 0), (0, -100, 15)))
W.append(wcopy(hfloor, (0.55, -0.45, 0), (0, -100, 15)))
W.append(wcopy(socket_all, (0.55, -0.45, 0), (0, -100, 15)))
W.append(wcopy(flag, (0.6, 0.4, 0), (0, 90, 30)))
W.append(wcopy(flue, (0.15, -0.95, 0), (88, 0, 115), close=True))
random.seed(3)
for k, cobj in enumerate(clips):
    n = wcopy(cobj, (0.95 - 0.25 * k + random.uniform(-0.1, 0.1), -0.75 + random.uniform(-0.2, 0.2), 0), (90, random.uniform(-20, 20), random.uniform(0, 180)))
    n.data = cobj.data; W.append(n)                                            # clips keep the pistol's mesh
bpy.context.view_layer.update()
wv, wt = stats(W); print("WRECK", wv, wt, len(W))
wcol = bpy.data.collections.new("TurretWreck"); bpy.context.scene.collection.children.link(wcol)
for o in W + [wr]:
    for c in o.users_collection: c.objects.unlink(o)
    wcol.objects.link(o)
export_fbx([wr] + W, os.path.join(out, f"TurretWreck_{V}.fbx"))
for o in W: o.hide_render = True; o.hide_set(True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Turret_{V}.blend"))
json.dump(dict(info, wreck=dict(verts=wv, tris=wt, parts=len(W)), rendered=RENDER), open(os.path.join(out, f"Turret_{V}_numbers.json"), "w"), indent=1)
if not RENDER:
    print("NO RENDER (director playing) - rerun with render=1 later"); sys.exit(0)

# ---- renders (only when released). Front = +Y, so camera angles are +180 from v01.
for o in fr: o.hide_render = True
c0 = Vector((0, 0, hi.z / 2))
paths, rig = turntable(live, os.path.join(out, "turntable", f"Turret_{V}_tt"), 2.2, c0, res=800,
                       views=(("front", 180), ("threeq", 220), ("side", 270), ("back", 25)), el=20, dist=1.9)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el=20, dist=1.9, size=2.2, centre=None):
    centre = centre or c0; r = R(ang); e = R(el); d = size * dist
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"Turret_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
for o in fr: o.hide_render = False
shot("frozen", 220)
for o in fr: o.hide_render = True
for o in clips: o.hide_render = True
flag.rotation_euler.y = R(100); piv.rotation_euler.z = R(-125); pin.rotation_euler.z = R(125 * RATIO)
cra.rotation_euler.x = R(12); barrel.location.y -= 0.08
shot("empty_aimed", 220)
piv.rotation_euler.z = 0; pin.rotation_euler.z = 0; cra.rotation_euler.x = 0; barrel.location.y += 0.08; flag.rotation_euler.y = 0
for o in clips: o.hide_render = False
shot("drive_close", 160, el=28, dist=1.25, size=1.0, centre=Vector((pc.x, pc.y, 0.35)))
shot("top", 180, el=89, dist=1.6)
for o in live: o.hide_render = True
for o in W: o.hide_render = False; o.hide_set(False)
for nm, ang in (("wreck_threeq", 220), ("wreck_back", 40)):
    shot(nm, ang, el=35, dist=3.1)
for o in W: o.hide_render = True
for o in live: o.hide_render = False
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Turret_{V}.blend"))
