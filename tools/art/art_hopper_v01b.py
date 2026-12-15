# ART-1 batch 1 fix: hopper s1_v01b = s1_v01 + a fill that drops + a level gauge readable from outside + the painted band (Lead 9 Dec, no credits).
#   Fill level k (0..1), all in the Hopper root's local space:
#     HOP_Fill.localPosition = lerp(HOP_FillEmpty, HOP_FillFull, k); HOP_Fill.localScale = (s, s, max(k, 0.05)) with s = 0.6 + 0.4 k; hide at k = 0.
#     HOP_LevelMark.localPosition = lerp(HOP_LevelMarkEmpty, HOP_LevelMarkFull, k)   (the white float on the side gauge)
#   Gauge: a dark rail with 3 pale ticks (0 / half / full) on the -X wall (Unity +X after the FBX mirror? no: FBX keeps handedness, see notes).
#   Accent: an ochre painted band just under the rim, outside walls only.
# blender -b <s1_v01 .blend> --python art_hopper_v01b.py -- <out dir> [V=s1_v01b] [render=1]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector

a = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(a[0])
KV = dict(x.split("=", 1) for x in a[1:]); V = KV.get("V", "s1_v01b"); RENDER = KV.get("render", "1") == "1"
os.makedirs(out, exist_ok=True); R = math.radians
body = bpy.data.objects["HOP_Body"]; fill = bpy.data.objects["HOP_Fill"]; root = bpy.data.objects["Hopper"]
M = body.active_material; nt = M.node_tree
tex = [n for n in nt.nodes if n.type == 'TEX_IMAGE'][0]
src_dir = os.path.dirname(bpy.data.filepath)
img = bpy.data.images.load(os.path.join(src_dir, "Hopper_s1_v01_atlas_512.png"), check_existing=False); N = img.size[0]
A = np.empty(N * N * 4, np.float32); img.pixels.foreach_get(A); A = A.reshape(N, N, 4)
def col(c): return np.array(c, np.float32)
DARK = col((0.11, 0.105, 0.10)); PALE = col((0.92, 0.88, 0.76)); BONE = col((0.95, 0.92, 0.82))

# ---- free atlas block (448..511, 480..511): rail strip with ticks, dark, bone
BX, BY = 448, 480
A[BY:BY + 32, BX:BX + 64, :3] = DARK
RAIL_U = (BX + 2, BX + 14); RAIL_V = (BY + 1, BY + 31)             # the rail's outer face strip
for t in (0.0, 0.5, 1.0):
    y = int(round(RAIL_V[0] + 2 + t * (RAIL_V[1] - RAIL_V[0] - 5)))
    A[y:y + 2, RAIL_U[0]:RAIL_U[1], :3] = PALE
A[BY + 4:BY + 28, BX + 40:BX + 60, :3] = BONE
def uvp(px, py): return ((px + 0.5) / N, (py + 0.5) / N)
UV_DARK = uvp(BX + 24, BY + 16); UV_BONE = uvp(BX + 50, BY + 16)

# ---- measure the -X wall
bl, bh = bbox(body); TOP = bh.z
vw = [body.matrix_world @ v.co for v in body.data.vertices]
def wall_x(z, band=0.03):
    xs = [v.x for v in vw if abs(v.z - z) < band and abs(v.y) < 0.2]
    return min(xs)
ZR0, ZR1 = TOP - 0.50, TOP - 0.10                                     # rail bottom / top
XR = wall_x(TOP - 0.12) - 0.035                                       # rail just outside the upper wall (walls slope in lower down)
WX1, WX0 = wall_x(TOP - 0.12), wall_x(ZR0)
def wall_at(z): return WX0 + (WX1 - WX0) * (z - ZR0) / ((TOP - 0.12) - ZR0)
print("WALL x top", round(wall_x(TOP - 0.12), 3), "x low", round(wall_x(ZR0), 3), "rail x", round(XR, 3))

bm = bmesh.new(); uvk = bm.loops.layers.uv.new("UVMap")
def box(x0, x1, y0, y1, z0, z1, uv_fn):
    vs = [bm.verts.new((x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
    idx = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]   # -x, +x, -y, +y, -z, +z
    for k, q in enumerate(idx):
        f = bm.faces.new([vs[i] for i in q])
        for lp in f.loops: lp[uvk].uv = uv_fn(k, lp.vert.co)
    return vs
RW = 0.10                                                             # rail width along y
def rail_uv(k, co):
    if k == 0:                                                         # outer (-X) face: the tick strip
        u = RAIL_U[0] + (co.y + RW / 2) / RW * (RAIL_U[1] - RAIL_U[0]); v = RAIL_V[0] + (co.z - ZR0) / (ZR1 - ZR0) * (RAIL_V[1] - RAIL_V[0])
        return ((u) / N, (v) / N)
    return UV_DARK
box(XR - 0.02, XR, -RW / 2, RW / 2, ZR0, ZR1, rail_uv)
for zb in (ZR0 + 0.04, ZR1 - 0.04):                                   # two brackets back to the wall
    box(XR, wall_at(zb) + 0.01, -0.025, 0.025, zb - 0.02, zb + 0.02, lambda k, co: UV_DARK)
me = bpy.data.meshes.new("HOP_Gauge"); bm.to_mesh(me); bm.free()
gauge = bpy.data.objects.new("HOP_Gauge", me); me.materials.append(M)
for c in body.users_collection: c.objects.link(gauge)
# join the gauge into the body (static)
bpy.ops.object.select_all(action='DESELECT'); gauge.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.object.join()

# marker: a chunky white float that slides on the rail face
MH, MD = 0.07, 0.04
bm = bmesh.new(); uvk = bm.loops.layers.uv.new("UVMap")
box(-MD, 0, -0.10, 0.10, -MH / 2, MH / 2, lambda k, co: UV_BONE)
me = bpy.data.meshes.new("HOP_LevelMark"); bm.to_mesh(me); bm.free()
mark = bpy.data.objects.new("HOP_LevelMark", me); me.materials.append(M)
for c in body.users_collection: c.objects.link(mark)
Z_MARK0, Z_MARK1 = ZR0 + 0.035, ZR1 - 0.035
mark.location = (XR - 0.02, 0, Z_MARK1); mark.parent = root
mk_e = empty("HOP_LevelMarkEmpty", Vector((XR - 0.02, 0, Z_MARK0)), root, 0.06)
mk_f = empty("HOP_LevelMarkFull", Vector((XR - 0.02, 0, Z_MARK1)), root, 0.06)

# ---- fill: full = today's pile base; empty = 0.2 m lower
f_full = fill.matrix_world.translation.copy()
fe = empty("HOP_FillEmpty", f_full - Vector((0, 0, 0.20)), root, 0.1)
ff = empty("HOP_FillFull", f_full, root, 0.1)
def set_fill(k):
    fill.location = fe.location.lerp(ff.location, k); s = 0.6 + 0.4 * k; fill.scale = (s, s, max(k, 0.05)); fill.hide_render = (k <= 0)
    mark.location = mk_e.location.lerp(mk_f.location, k)

# ---- painted band under the rim: the walls are single surfaces (inside = outside texels), so the band is a thin strip of
#      geometry 6 mm outside the walls, joined into the body, flat ochre with a little wear (no 16-colour step)
OCHRE = col((0.78, 0.52, 0.12))
B0, B1 = TOP - 0.24, TOP - 0.13
rng = np.random.default_rng(7)
wear = rng.uniform(0.82, 1.0, (24, 16))
A[BY + 4:BY + 28, BX + 18:BX + 34, :3] = OCHRE[None, None] * wear[..., None]
UV_OCHRE = [uvp(BX + 20, BY + 6), uvp(BX + 32, BY + 6), uvp(BX + 32, BY + 26), uvp(BX + 20, BY + 26)]
def extent(z):
    for band in (0.02, 0.04, 0.08):
        S = [v for v in vw if abs(v.z - z) < band]
        xs = [v.x for v in S if abs(v.y) < 0.25]; ys = [v.y for v in S if abs(v.x) < 0.25]
        if len(xs) > 3 and len(ys) > 3: return min(xs), max(xs), min(ys), max(ys)
    raise RuntimeError("no wall at z %.3f" % z)
OFF = 0.006
bm = bmesh.new(); uvk = bm.loops.layers.uv.new("UVMap")
ring = []
for z in (B0, B1):
    x0, x1, y0, y1 = extent(z); x0 -= OFF; x1 += OFF; y0 -= OFF; y1 += OFF
    ring.append([bm.verts.new(p) for p in ((x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z))])
for k in range(4):
    j = (k + 1) % 4
    f = bm.faces.new((ring[0][k], ring[0][j], ring[1][j], ring[1][k]))
    for lp, uv in zip(f.loops, UV_OCHRE): lp[uvk].uv = uv
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
me_b = bpy.data.meshes.new("HOP_Band"); bm.to_mesh(me_b); bm.free()
band = bpy.data.objects.new("HOP_Band", me_b); me_b.materials.append(M)
for c in body.users_collection: c.objects.link(band)
bpy.ops.object.select_all(action='DESELECT'); band.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.object.join()
hit = 4
print("BAND tris", hit)

path = os.path.join(out, f"Hopper_{V}_atlas_512.png"); img.pixels.foreach_set(A.ravel()); img.filepath_raw = path; img.file_format = 'PNG'; img.save()
tex.image = img
live = [body, fill, mark]; empties = [o for o in bpy.data.objects if o.type == 'EMPTY']
v, t = stats(live)
info = dict(version=V, from_="s1_v01", tris=t, band_tris=hit, fill_full=[round(x, 3) for x in ff.location], fill_empty=[round(x, 3) for x in fe.location],
            mark_full=[round(x, 3) for x in mk_f.location], mark_empty=[round(x, 3) for x in mk_e.location], rail_x=round(XR, 3),
            rule="k 0..1: Fill pos = lerp(FillEmpty, FillFull, k), scale = (0.6+0.4k, 0.6+0.4k, max(k,0.05)), hide at 0; LevelMark pos = lerp(LevelMarkEmpty, LevelMarkFull, k)")
print("INFO", json.dumps(info))
set_fill(1.0)
export_fbx(live + empties, os.path.join(out, f"Hopper_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Hopper_{V}.blend"))
json.dump(info, open(os.path.join(out, f"Hopper_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)

cz = Vector((0, 0, TOP / 2))
stub_me = bpy.data.meshes.new("belt_stub"); bb = bmesh.new(); bmesh.ops.create_cube(bb, size=1.0)
for vv in bb.verts: vv.co = Vector((vv.co.x * 0.5, vv.co.y * 1.0 - 1.0, vv.co.z * 0.08 + 0.12))
bb.to_mesh(stub_me); bb.free(); stub = bpy.data.objects.new("belt_stub", stub_me); bpy.context.scene.collection.objects.link(stub)
sm = bpy.data.materials.new("stub"); sm.use_nodes = True; sm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.08, 0.08, 0.09, 1); stub_me.materials.append(sm)
turntable(live + [stub], os.path.join(out, "turntable", f"Hopper_{V}_tt"), 1.6, cz, res=800, views=(("threeq", 35),), el=22, dist=2.0)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el, dist_m, centre=None):
    centre = centre or cz; r = R(ang); e = R(el)
    cam.location = (centre.x - dist_m * math.sin(r) * math.cos(e), centre.y - dist_m * math.cos(r) * math.cos(e), centre.z + dist_m * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"Hopper_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
cam.data.type = 'PERSP'; cam.data.lens = 35
for nm, k in (("6m_full", 1.0), ("6m_half", 0.5), ("6m_empty", 0.0)):
    set_fill(k); shot(nm, 50, 32, 6.0)                                 # third-person: 6 m away, ~3 m above
for nm, k in (("close_full", 1.0), ("close_half", 0.5), ("close_low", 0.15)):
    set_fill(k); shot(nm, 50, 45, 2.6)
set_fill(1.0)
