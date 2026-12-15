# ART-1 batch 1 fix: home heat s1_v01b = s1_v01 + a readable fuel dial + the brick accent (Lead 9 Dec, no credits).
#   - HH_FuelNeedle replaced: the Tripo lever was a bar through its hub, so +80 and -80 looked the same. New needle is hand-built:
#     a bone-white tapered blade from the hub + a brass hub cap; same pivot, same rest (straight up), same +80 empty / -80 full.
#     Its UVs reuse the old lever's atlas slot (painted flat, no 16-colour step).
#   - Dial face painted by hand in world space on the atlas (lit + out): dark face, 5 bold pale ticks, red zone at the empty end.
#   - Accent: the brick base tinted red-orange (iron and snow left as they are).
# blender -b <s1_v01 .blend> --python art_homeheat_v01b.py -- <out dir> [V=s1_v01b] [render=1]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector

a = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(a[0])
KV = dict(x.split("=", 1) for x in a[1:]); V = KV.get("V", "s1_v01b"); RENDER = KV.get("render", "1") == "1"
os.makedirs(out, exist_ok=True); R = math.radians
body = bpy.data.objects["HH_Body"]; old = bpy.data.objects["HH_FuelNeedle"]; root = bpy.data.objects["HomeHeat"]
M = body.active_material; nt = M.node_tree; bs = nt.nodes["Principled BSDF"]
texs = [n for n in nt.nodes if n.type == 'TEX_IMAGE']
lit_img = [n.image for n in texs if n.image and "_emit" not in n.image.name and not n.image.name.startswith("HH_")][0]
src_dir = os.path.dirname(bpy.data.filepath)
def load_np(path):
    im = bpy.data.images.load(path, check_existing=False); N = im.size[0]
    A = np.empty(N * N * 4, np.float32); im.pixels.foreach_get(A); return im, A.reshape(N, N, 4)
img_lit, L = load_np(os.path.join(src_dir, "HomeHeat_s1_v01_atlas_512.png"))
img_out, O = load_np(os.path.join(src_dir, "HomeHeat_s1_v01_atlas_512_out.png"))
img_emit, E = load_np(os.path.join(src_dir, "HomeHeat_s1_v01_emit_512.png"))
N = L.shape[0]
def lin(c): return np.array([x ** 2.2 for x in c], np.float32)       # images load as linear float in Blender for sRGB PNG? keep sRGB maths below
is_srgb = img_lit.colorspace_settings.name == 'sRGB'
def col(c): return np.array(c, np.float32)                           # pixel buffers of sRGB images are display values in Blender

# ---- 1. the old lever's UV slot -> new needle colours
uvl = old.data.uv_layers.active.data
us = np.array([d.uv[:] for d in uvl]); u0, v0 = us.min(0); u1, v1 = us.max(0)
px0, py0, px1, py1 = int(u0 * N) + 1, int(v0 * N) + 1, int(u1 * N) - 1, int(v1 * N) - 1
mid = (px0 + px1) // 2
BONE = col((0.90, 0.86, 0.74)); BRASS = col((0.80, 0.60, 0.26))
for A in (L, O):
    A[py0:py1, px0:mid, :3] = BONE; A[py0:py1, mid:px1, :3] = BRASS
E[py0:py1, px0:px1, :3] = 0
def uv_px(px, py): return ((px + 0.5) / N, (py + 0.5) / N)
UV_BONE = uv_px((px0 + mid) // 2, (py0 + py1) // 2); UV_BRASS = uv_px((mid + px1) // 2, (py0 + py1) // 2)
print("LEVER slot px", px0, py0, px1, py1)

hub = old.matrix_world.translation.copy()
bpy.data.objects.remove(old, do_unlink=True)
# needle: blade in the X-Z plane at y just in front of the dial, pointing +Z (rest = up), hub cap disc toward the viewer (+Y)
bm = bmesh.new(); uvk = bm.loops.layers.uv.new("UVMap")
def quad_prism(pts2d, y0, y1, uv):
    """pts2d: (x, z) outline (convex, ccw seen from +Y); extruded from y0 (back) to y1 (front)."""
    f = [bm.verts.new((x, y1, z)) for x, z in pts2d]; b = [bm.verts.new((x, y0, z)) for x, z in pts2d]
    faces = [bm.faces.new(f), bm.faces.new(b[::-1])]
    n = len(pts2d)
    for i in range(n):
        j = (i + 1) % n; faces.append(bm.faces.new((b[i], b[j], f[j], f[i])))
    for fc in faces:
        for lp in fc.loops: lp[uvk].uv = uv
BL, BW, TW = 0.30, 0.045, 0.006                         # blade length, root width, tip width (m)
quad_prism([(-BW / 2, -0.05), (BW / 2, -0.05), (TW / 2, BL), (-TW / 2, BL)], -0.035, -0.02, UV_BONE)
quad_prism([(0.05 * math.sin(R(a)), 0.05 * math.cos(R(a))) for a in range(0, 360, 45)][::-1], -0.04, -0.005, UV_BRASS)
me = bpy.data.meshes.new("HH_FuelNeedle"); bm.to_mesh(me); bm.free()
for p in me.polygons: p.use_smooth = False
needle = bpy.data.objects.new("HH_FuelNeedle", me); me.materials.append(M)
for c in body.users_collection: c.objects.link(needle)
needle.location = hub; needle.parent = root; needle.matrix_parent_inverse = root.matrix_world.inverted()
bpy.context.view_layer.update()
# the needle faces must point outward: recalc normals
bpy.context.view_layer.objects.active = needle; bpy.ops.object.select_all(action='DESELECT'); needle.select_set(True)
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT')

# ---- 2. paint texels of body faces in world space
mw = body.matrix_world; n3 = mw.to_3x3(); me = body.data; me.calc_loop_triangles(); uvd = me.uv_layers.active.data
def paint(sel, shade):
    """sel(tri world verts, world normal) -> bool; shade(P world (k,3) array, rgb (k,3)) -> rgb or None, applied to L and O."""
    hit = 0
    for t in me.loop_triangles:
        W = np.array([mw @ me.vertices[i].co for i in t.vertices], np.float64); nrm = (n3 @ t.normal).normalized()
        if not sel(W, nrm): continue
        U = np.array([uvd[l].uv[:] for l in t.loops], np.float64) * N
        x0, y0 = np.floor(U.min(0)).astype(int); x1, y1 = np.ceil(U.max(0)).astype(int)
        xs, ys = np.meshgrid(np.arange(max(x0 - 1, 0), min(x1 + 1, N)), np.arange(max(y0 - 1, 0), min(y1 + 1, N)))
        Pp = np.stack([xs.ravel() + 0.5, ys.ravel() + 0.5], 1)
        T = np.array([[U[0, 0] - U[2, 0], U[1, 0] - U[2, 0]], [U[0, 1] - U[2, 1], U[1, 1] - U[2, 1]]])
        if abs(np.linalg.det(T)) < 1e-9: continue
        l12 = np.linalg.solve(T, (Pp - U[2]).T).T; bc = np.column_stack([l12, 1 - l12.sum(1)])
        ok = (bc > -0.6 / max(1.0, np.abs(T).max())).all(1)                # inside + a hair of padding
        if not ok.any(): continue
        bc = bc[ok]; Pw = bc @ W; X = xs.ravel()[ok]; Y = ys.ravel()[ok]
        for A in (L, O):
            r = shade(Pw, A[Y, X, :3])
            if r is not None: A[Y, X, :3] = r
        hit += 1
    return hit
# dial: +Y-facing faces near the hub, upper half circle (the scale plate), radius up to RD
RD = 0.27
def dial_sel(W, n):
    c = W.mean(0); r = math.hypot(c[0] - hub.x, c[2] - hub.z)
    return n.y > 0.6 and 0.38 < c[1] < 0.52 and r < RD + 0.03 and c[2] > hub.z - 0.06
DARK = col((0.10, 0.095, 0.09)); PALE = col((0.92, 0.88, 0.76)); RED = col((0.72, 0.10, 0.05))
TICKS = [-80, -40, 0, 40, 80]
def dial_shade(P, rgb):
    dx = P[:, 0] - hub.x; dz = P[:, 2] - hub.z; r = np.hypot(dx, dz); ang = np.degrees(np.arctan2(dx, dz))   # +ang = +X = empty side
    o = rgb.copy(); face = (r < RD) & (dz > -0.04)
    o[face] = DARK
    red = face & (ang > 52) & (r > 0.17) & (r < RD - 0.015); o[red] = RED
    for tk in TICKS:
        w = 4.5 if tk in (-80, 80) else 3.5
        m = face & (np.abs(ang - tk) < w) & (r > 0.16) & (r < RD - 0.01); o[m] = PALE
    arc = face & (r > RD - 0.03) & (r < RD - 0.012) & (np.abs(ang) < 84); o[arc] = PALE
    return o
nd = paint(dial_sel, dial_shade); print("DIAL tris", nd)
# brick accent: faces of the base (below the grate top), stone texels tinted brick red-orange; dark iron and snow kept
ZB = 0.62
def base_sel(W, n): return W[:, 2].mean() < ZB
BR = col((1.30, 0.62, 0.42))
def base_shade(P, rgb):
    lum = rgb @ np.array([0.3, 0.59, 0.11], np.float32)
    sat = rgb.max(1) - rgb.min(1)
    m = (lum > 0.13) & (lum < 0.68) & (sat < 0.12) & (P[:, 2] < ZB)
    o = rgb.copy(); o[m] = np.clip(lum[m, None] * BR * 1.05, 0, 1)
    return o
nb = paint(base_sel, base_shade); print("BASE tris", nb)

# ---- save + rebind
def save(im, A, name):
    path = os.path.join(out, f"HomeHeat_{V}_{name}.png"); im.pixels.foreach_set(A.ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save(); return path
PL = save(img_lit, L, "atlas_512"); PO = save(img_out, O, "atlas_512_out"); PE = save(img_emit, E, "emit_512")
for n in texs:
    if n.image is None: continue
    if "_emit" in n.image.filepath or n.image.name.startswith("HH_emit"): n.image = img_emit
    else: n.image = img_lit
tex = [n for n in texs if n.image == img_lit][0]
def set_lit(lit): tex.image = img_lit if lit else img_out; bs.inputs["Emission Strength"].default_value = 4.0 if lit else 0.0

live = [body, needle]; empties = [o for o in bpy.data.objects if o.type == 'EMPTY']
v, t = stats(live)
info = dict(version=V, from_="s1_v01", tris=t, needle_tris=len(needle.data.loop_triangles) if needle.data.loop_triangles else None,
            dial_tris=nd, base_tris=nb, hub=[round(x, 3) for x in hub], lever_slot_px=[px0, py0, px1, py1])
needle.data.calc_loop_triangles(); info["needle_tris"] = len(needle.data.loop_triangles)
print("INFO", json.dumps(info))
export_fbx(live + empties, os.path.join(out, f"HomeHeat_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"HomeHeat_{V}.blend"))
json.dump(info, open(os.path.join(out, f"HomeHeat_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)

lo, hi = bbox(body); cz = Vector((0, 0, hi.z / 2))
mouth = bpy.data.objects["HH_FireMouth"]
lamp = bpy.data.objects.new("HH_Lamp", bpy.data.lights.new("HH_Lamp", 'POINT')); lamp.data.energy = 60; lamp.data.color = (1, 0.55, 0.25)
lamp.location = mouth.location + Vector((0.3, 0, 0.2)); bpy.context.scene.collection.objects.link(lamp)
turntable(live, os.path.join(out, "turntable", f"HomeHeat_{V}_tt"), 2.2, cz, res=800, views=(("front", 180), ("threeq", 220)), el=20, dist=1.9)
sc = bpy.context.scene; cam = sc.camera
def shot(name, ang, el=20, dist=1.9, size=2.2, centre=None):
    centre = centre or cz; r = R(ang); e = R(el); d = size * dist
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"HomeHeat_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
for nm, ang in (("needle_empty", 80), ("needle_mid", 0), ("needle_full", -80)):
    needle.rotation_euler.y = R(ang); shot(nm, 180, el=10, dist=1.2, size=0.9, centre=hub + Vector((0, 0, 0.1)))
needle.rotation_euler.y = R(40); shot("far_10m", 200, el=12, dist=4.5, size=2.2)
needle.rotation_euler.y = 0
set_lit(False); lamp.hide_render = True; shot("out_threeq", 220)
