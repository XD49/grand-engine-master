# ART-1 batch 1: scrap pile (making spot) s1 v02 = v01 rebuilt as a real heap (Lead 9 Dec: v01 read as a dark dome with plates on top).
#   v02: no dome; plates lean in three rings from the snow up (steep outer ring touching the ground, middle ring, near-flat top),
#   a small dark filler only deep inside; three big upright gears at the back-top (the silhouette); pipes + rods low and radial
#   at the sides; ~40 % of plates rust-orange (this building's accent); snow only on up-facing plate tops; stump bark painted warm
#   brown with a pale cut top AFTER the 16-colour step (exempt). Same Tripo anvil + stump/vice, same kit file layout.
#   Tripo: anvil + stump/vice (clean source pictures made from concept A, seedream; image-to-model smart low poly, decimated).
#   Blender: mound core, steel plates (3 shapes), gears (2 sizes, tapered teeth), pipes (2 + flange), loose bolts, snow skirt.
#   One 256 atlas: anvil 128 + stump 128 tiles (baked AO/edges + 16 colours) + hand-painted tiles (scrap, plate, steel, brass, frost, dark).
#   Footprint 2.2 x 2.0 m, at most ~0.9 m tall. Front (anvil + vice side) = Blender +Y = Unity -Z, as the grey boxes.
#   Out: ScrapPile_{V}.fbx = root "Scrap" + SCR_Pile (one static mesh) + SCR_Make (on the anvil: the make-here prompt).
#        ScrapKit_{V}.fbx  = the loose pieces (KIT_*) in a row, each at its own origin, for wrecks / ruins / expedition dressing.
# blender -b --python art_scrappile_v01.py -- <anvil fbx> <stumpvice fbx> <out dir> [V=s1_v01] [N=256] [tripo_tris=600] [render=1] [seed=3]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from art_rigid_common import _pixels, _resize_lanczos
from mathutils import Vector, Matrix, Euler

a = sys.argv[sys.argv.index("--") + 1:]; F_ANV, F_STV, out = a[0], a[1], os.path.abspath(a[2]); os.makedirs(out, exist_ok=True)
KV = dict(x.split("=", 1) for x in a[3:]); V = KV.get("V", "s1_v02"); N = int(KV.get("N", 256)); TT = int(KV.get("tripo_tris", 600))
RENDER = KV.get("render", "1") == "1"; SEED = int(KV.get("seed", 3)); R = math.radians
rng = np.random.default_rng(SEED)
bpy.ops.wm.read_factory_settings(use_empty=True)

# ---------------- atlas tiles
def tile(s, rgb, var, edge_rgb=None, edge=1, specks=0.0, rivets=False, blotch=0.0):
    t = np.ones((s, s, 4), np.float32); n = 1 + var * (rng.random((s, s)) * 2 - 1)
    if blotch:   # low-frequency patches (rust / soot) so big faces are not flat
        c = rng.random((s // 8 + 1, s // 8 + 1)); c = np.kron(c, np.ones((8, 8)))[:s, :s]; n *= 1 + blotch * (c * 2 - 1)
    for c in range(3): t[..., c] = rgb[c] * n
    if specks: m = rng.random((s, s)) < specks; t[m, :3] *= 0.55
    if edge_rgb is not None:
        e = np.zeros((s, s), bool); e[:edge] = e[-edge:] = True; e[:, :edge] = e[:, -edge:] = True
        t[e, :3] = np.array(edge_rgb) * (1 + 0.1 * (rng.random((e.sum(), 1)) - 0.5))
    if rivets:
        for (y, x) in ((3, 3), (3, s - 4), (s - 4, 3), (s - 4, s - 4)): t[y - 1:y + 1, x - 1:x + 1, :3] *= 0.4
    t[..., :3] = np.clip(t[..., :3], 0, 1); t[..., 3] = 1; return t
SL = {"anvil": (0, 0, 128), "stump": (128, 0, 128), "scrap": (0, 128, 64), "plate": (64, 128, 32), "steel": (96, 128, 32),
      "brass": (64, 160, 32), "frost": (96, 160, 32), "dark": (128, 128, 16), "rust": (160, 128, 32)}
A = np.zeros((N, N, 4), np.float32); A[..., 3] = 1
HAND = {"scrap": tile(64, (0.20, 0.19, 0.19), 0.22, specks=0.08, blotch=0.35),
        "plate": tile(32, (0.31, 0.32, 0.34), 0.07, edge_rgb=(0.55, 0.56, 0.58), edge=1, rivets=True, blotch=0.15),
        "steel": tile(32, (0.30, 0.31, 0.33), 0.08, edge_rgb=(0.48, 0.49, 0.51), blotch=0.1),
        "brass": tile(32, (0.30, 0.22, 0.10), 0.12, edge_rgb=(0.40, 0.40, 0.41), specks=0.06),
        "frost": tile(32, (0.80, 0.84, 0.89), 0.05),
        "dark": tile(16, (0.10, 0.10, 0.11), 0.08),
        "rust": tile(32, (0.40, 0.22, 0.12), 0.10, edge_rgb=(0.36, 0.30, 0.27), edge=1, rivets=True, blotch=0.18)}
for k, t in HAND.items():
    x, y, s = SL[k]; A[y:y + s, x:x + s] = t
img = bpy.data.images.new(f"Scrap_atlas_{N}", N, N, alpha=False)
M = bpy.data.materials.new(f"Scrap_M_{N}"); M.use_nodes = True; bs = M.node_tree.nodes["Principled BSDF"]
tx = M.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = img; tx.interpolation = 'Closest'; M.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"])
bs.inputs["Roughness"].default_value = 0.65; bs.inputs["Metallic"].default_value = 0.5

# ---------------- Tripo pieces
def load_tripo(path, name, slot, target, how):
    """how = 'long' (longest horizontal extent = target) or 'tall' (height = target). Decimate to TT tris, remap UVs into slot."""
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path); new = [o for o in bpy.data.objects if o not in before]
    o = [x for x in new if x.type == 'MESH'][0]
    for x in new:
        if x is not o: bpy.data.objects.remove(x)
    mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = o; o.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    src = [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]
    x, y, s = slot; A[y:y + s, x:x + s] = _resize_lanczos(_pixels(src), s); A[y:y + s, x:x + s, :3] = np.clip(A[y:y + s, x:x + s, :3] * 1.1, 0, 1)
    t0 = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if t0 > TT:
        m = o.modifiers.new("tri", 'TRIANGULATE'); bpy.ops.object.modifier_apply(modifier="tri")
        d = o.modifiers.new("dec", 'DECIMATE'); d.ratio = TT * 0.97 / t0; bpy.ops.object.modifier_apply(modifier="dec")
    keep = next((u for u in o.data.uv_layers if u.active_render), o.data.uv_layers.active)
    for u in [u for u in o.data.uv_layers if u.name != keep.name]: o.data.uv_layers.remove(u)
    o.data.uv_layers[0].name = "UVMap"
    uv = o.data.uv_layers[0].data; c = np.empty(len(uv) * 2, np.float32); uv.foreach_get("uv", c); c = np.clip(c.reshape(-1, 2), 0, 1)
    uv.foreach_set("uv", ((np.array([x, y]) + 0.5 + c * (s - 1)) / N).astype(np.float32).ravel())
    o.data.materials.clear(); o.data.materials.append(M)
    lo, hi = bbox(o); ext = hi - lo
    k = target / (max(ext.x, ext.y) if how == 'long' else ext.z)
    o.matrix_world = Matrix.Scale(k, 4) @ Matrix.Translation(-Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if ext.y > ext.x and how == 'long':   # long axis -> X
        o.rotation_euler = (0, 0, R(90)); bpy.ops.object.transform_apply(rotation=True)
    rename(o, name); return o, t0
anvil, anv_t0 = load_tripo(F_ANV, "KIT_Anvil", SL["anvil"], 0.55, 'long')
stump, stv_t0 = load_tripo(F_STV, "KIT_StumpVice", SL["stump"], 0.55, 'tall')

# ---------------- Blender pieces
def bm_obj(name, bm, slot):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    me.materials.append(M); uv_tile(o, SL[slot], N) if slot else None
    o.data.uv_layers[0].name = "UVMap"; return o
def prism(bm, pts, z0, z1):
    """Extrude a closed 2D outline (counter-clockwise) from z0 to z1."""
    b = [bm.verts.new((p[0], p[1], z0)) for p in pts]; t = [bm.verts.new((p[0], p[1], z1)) for p in pts]; n = len(pts)
    bm.faces.new(b[::-1]); bm.faces.new(t)
    for i in range(n): bm.faces.new((b[i], b[(i + 1) % n], t[(i + 1) % n], t[i]))

# mound height field (also used to place things on it)
MC = Vector((0.0, -0.12)); MRX, MRY, MH = 0.72, 0.62, 0.42      # v02: a small filler, hidden under the plates
BUMP = [(rng.uniform(-0.7, 0.7), rng.uniform(-0.6, 0.6), rng.uniform(0.05, 0.12), rng.uniform(0.25, 0.45)) for _ in range(7)]
def h(x, y):
    u = ((x - MC.x) / MRX) ** 2 + ((y - MC.y) / MRY) ** 2
    z = MH * max(0.0, 1 - u) ** 0.7
    for bx, by, bh, br in BUMP: z += bh * math.exp(-((x - MC.x - bx) ** 2 + (y - MC.y - by) ** 2) / br ** 2) * (u < 1)
    return z
def nrm(x, y, e=0.05):
    return Vector((h(x - e, y) - h(x + e, y), h(x, y - e) - h(x, y + e), 2 * e)).normalized()
bm = bmesh.new(); RINGS, SEG = 5, 14; rows = []
for r in range(RINGS + 1):
    f = r / RINGS; row = []
    for s_ in range(SEG if r else 1):
        ang = 2 * math.pi * s_ / SEG + (r % 2) * math.pi / SEG; jit = 1 + (0.08 * rng.uniform(-1, 1) if 0 < r < RINGS else 0)
        x = MC.x + MRX * f * jit * math.cos(ang); y = MC.y + MRY * f * jit * math.sin(ang)
        row.append(bm.verts.new((x, y, h(x, y) if r < RINGS else -0.02)))
    rows.append(row)
for s_ in range(SEG): bm.faces.new((rows[0][0], rows[1][s_], rows[1][(s_ + 1) % SEG]))
for r in range(1, RINGS):
    A_, B_ = rows[r], rows[r + 1]
    for s_ in range(SEG): bm.faces.new((A_[s_], B_[s_], B_[(s_ + 1) % SEG], A_[(s_ + 1) % SEG]))
mound = bm_obj("KIT_Mound", bm, "dark")
# snow cap: top faces that face up -> frost tile
bmm = bmesh.new(); bmm.from_mesh(mound.data); uvl = bmm.loops.layers.uv.verify(); fx, fy, fs = SL["frost"]
for f in bmm.faces:
    c = f.calc_center_median()
    if False:
        for l in f.loops: l[uvl].uv = ((fx + 0.5 + rng.random() * (fs - 1)) / N, (fy + 0.5 + rng.random() * (fs - 1)) / N)
bmm.to_mesh(mound.data); bmm.free()

PLATES = {"A": [(-0.35, -0.22), (0.35, -0.22), (0.35, 0.10), (0.20, 0.22), (-0.35, 0.22)],
          "B": [(-0.25, -0.20), (0.25, -0.20), (0.25, 0.20), (-0.25, 0.20)],
          "C": [(-0.40, -0.12), (0.40, -0.15), (0.32, 0.15), (-0.36, 0.13)]}
kit = {}
for k, pts in PLATES.items():
    bm = bmesh.new(); prism(bm, pts, -0.012, 0.012); kit[f"Plate{k}"] = bm_obj(f"KIT_Plate{k}", bm, "plate")
    bm = bmesh.new(); prism(bm, pts, -0.012, 0.012); kit[f"Plate{k}_rust"] = bm_obj(f"KIT_Plate{k}_rust", bm, "rust")
def gear_outline(r_root, r_tip, teeth):
    p = []; pitch = 2 * math.pi / teeth
    for k in range(teeth):
        a0 = k * pitch
        for da, r in ((-0.30, r_root), (-0.16, r_tip), (0.16, r_tip), (0.30, r_root)): p.append((r * math.cos(a0 + da * pitch), r * math.sin(a0 + da * pitch)))
    return p
def hub(bm, r, z0, z1, seg=8):
    g = bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=z1 - z0)["verts"]; bmesh.ops.translate(bm, vec=(0, 0, (z0 + z1) / 2), verts=g)
for nm, rr, rt, n, th, slot in (("GearL", 0.22, 0.25, 16, 0.05, "steel"), ("GearS", 0.13, 0.155, 12, 0.04, "brass")):
    bm = bmesh.new(); prism(bm, gear_outline(rr, rt, n), -th / 2, th / 2); g = bm_obj(f"KIT_{nm}", bm, slot)
    bm = bmesh.new(); hub(bm, rr * 0.3, -th / 2 - 0.02, th / 2 + 0.02); hb = bm_obj(f"KIT_{nm}_hub", bm, "brass" if slot == "steel" else "steel")
    kit[nm] = join({0: g, 1: hb}, 0, 1); rename(kit[nm], f"KIT_{nm}")
for nm, L, fl in (("PipeL", 0.7, True), ("PipeS", 0.45, False)):
    bm = bmesh.new(); g = bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=0.065, radius2=0.065, depth=L)["verts"]
    if fl:
        g2 = bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=0.10, radius2=0.10, depth=0.03)["verts"]; bmesh.ops.translate(bm, vec=(0, 0, L / 2 - 0.015), verts=g2)
    p = bm_obj(f"KIT_{nm}", bm, "steel")
    bmp = bmesh.new(); bmp.from_mesh(p.data); uvl = bmp.loops.layers.uv.verify(); dx, dy, ds = SL["dark"]   # open-looking dark end caps
    for f in bmp.faces:
        if abs(f.normal.z) > 0.9 and f.calc_area() < 0.02:
            for l in f.loops: l[uvl].uv = ((dx + 0.5 + rng.random() * (ds - 1)) / N, (dy + 0.5 + rng.random() * (ds - 1)) / N)
    bmp.to_mesh(p.data); bmp.free(); kit[nm] = p
bm = bmesh.new(); g = bmesh.ops.create_cone(bm, cap_ends=True, segments=4, radius1=0.016, radius2=0.016, depth=0.75)["verts"]
bmesh.ops.translate(bm, vec=(0, 0, 0.3), verts=g); kit["Rod"] = bm_obj("KIT_Rod", bm, "steel")
bm = bmesh.new()
for i in range(14):
    ang = rng.uniform(0, 2 * math.pi); rad = rng.uniform(0.95, 1.15); c = Vector((MC.x + rad * math.cos(ang) * MRX, MC.y + rad * math.sin(ang) * MRY, 0.015))
    if i % 2: g = bmesh.ops.create_cube(bm, size=1.0)["verts"]; bmesh.ops.scale(bm, vec=(0.13, 0.024, 0.024), verts=g)
    else: g = bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=0.028, radius2=0.028, depth=0.022)["verts"]
    bmesh.ops.rotate(bm, verts=g, cent=(0, 0, 0), matrix=Matrix.Rotation(rng.uniform(0, 6.3), 3, 'Z')); bmesh.ops.translate(bm, vec=c, verts=g)
bolts = bm_obj("KIT_Bolts", bm, "steel")
bm = bmesh.new(); SK = 16; cen = bm.verts.new((MC.x, MC.y + 0.1, 0.012)); ring = []
for s_ in range(SK):
    ang = 2 * math.pi * s_ / SK; rr = rng.uniform(1.08, 1.22)
    ring.append(bm.verts.new((MC.x + rr * math.cos(ang) * 1.02, MC.y + 0.1 + rr * math.sin(ang) * 0.95, 0.0)))
for s_ in range(SK): bm.faces.new((cen, ring[s_], ring[(s_ + 1) % SK]))
skirt = bm_obj("KIT_SnowSkirt", bm, "frost")

# ---------------- composition v02: a heap of leaning plates (concept A), gears up at the back, pipes low at the sides
def place(src, loc, rot, name, sink=0.0, on_mound=True, scale=1.0):
    o = src.copy(); o.data = src.data.copy(); o.name = name; bpy.context.scene.collection.objects.link(o)
    z = h(loc[0], loc[1]) if on_mound else 0.0
    o.matrix_world = Matrix.Translation((loc[0], loc[1], z + loc[2] - sink)) @ Euler(rot, 'XYZ').to_matrix().to_4x4() @ Matrix.Scale(scale, 4); return o
def lean_plate(k, r, phi, z0, tilt, scale, name, rust):
    """Plate standing on its bottom edge at ring radius r (ellipse), azimuth phi, rising toward the heap centre at tilt deg."""
    src = kit[f"Plate{k}" + ("_rust" if rust else "")]; ymin = min(p[1] for p in PLATES[k])
    o = src.copy(); o.data = src.data.copy(); o.name = name; bpy.context.scene.collection.objects.link(o)
    x = MC.x + r * math.cos(phi) * 1.0; y = MC.y + r * math.sin(phi) * 0.9
    roll = R(rng.uniform(-14, 14)); twist = R(rng.uniform(-18, 18))
    o.matrix_world = (Matrix.Translation((x, y, z0)) @ Matrix.Rotation(phi + R(90) + twist, 4, 'Z') @ Matrix.Rotation(R(tilt), 4, 'X')
                      @ Matrix.Rotation(roll, 4, 'Y') @ Matrix.Scale(scale, 4) @ Matrix.Translation((0, -ymin, 0)))
    return o
placed = []; n_rust = 0; tops = []
FRONT = R(90)                                                         # +Y = front (anvil + vice): outer ring pulled in there
RINGS_ = (  # (radius, base z, tilt range, count, scale range)
    (1.00, -0.02, (46, 66), 10, (1.0, 1.3)),
    (0.82, 0.06, (36, 56), 8, (0.9, 1.2)),
    (0.62, 0.18, (38, 55), 9, (0.95, 1.2)),
    (0.30, 0.40, (14, 30), 5, (0.8, 1.05)))
for ri, (rr, z0, tr, cnt, sr) in enumerate(RINGS_):
    for i in range(cnt):
        phi = 2 * math.pi * i / cnt + rng.uniform(-0.18, 0.18) + ri * 0.35
        r_ = rr * (0.78 if (ri == 0 and abs(math.atan2(math.sin(phi - FRONT), math.cos(phi - FRONT))) < R(40)) else 1.0) * (0.85 if (ri == 1 and abs(math.atan2(math.sin(phi - FRONT), math.cos(phi - FRONT))) < R(40)) else 1.0) * rng.uniform(0.93, 1.07)
        rust = rng.random() < 0.35; n_rust += rust
        o = lean_plate("ABC"[(i + ri) % 3], r_, phi, z0, rng.uniform(*tr), rng.uniform(*sr), f"pl{ri}_{i}", rust)
        placed.append(o); tops.append((o, ri))
# gears: big and upright at the back-top, the "scrap" silhouette from 20 m
GB = MC.y - 0.30
placed.append(place(kit["GearL"], (-0.30, GB, 0.52), (R(84), 0, R(8)), "gL0", on_mound=False, scale=1.55))
placed.append(place(kit["GearL"], (0.18, GB - 0.08, 0.46), (R(80), 0, R(-12)), "gL1", on_mound=False, scale=1.2))
placed.append(place(kit["GearS"], (-0.02, GB + 0.12, 0.50), (R(76), 0, R(18)), "gS0", on_mound=False, scale=1.4))
# pipes + rods: low, radial, sticking out of the sides near the snow
for i, (nm, phi, rr, el) in enumerate((("PipeL", R(5), 0.92, 8), ("PipeS", R(-28), 0.95, 12), ("PipeS", R(160), 0.92, 6), ("PipeL", R(205), 0.85, 10))):
    x = MC.x + rr * math.cos(phi); y = MC.y + rr * math.sin(phi) * 0.9
    placed.append(place(kit[nm], (x, y, 0.08), (R(90 - el), 0, phi - R(90)), f"p{i}", on_mound=False))
for i in range(6):
    phi = R(rng.choice([-50, -20, 15, 150, 185, 220]) + rng.uniform(-10, 10)); rr = rng.uniform(0.82, 0.95)
    x = MC.x + rr * math.cos(phi); y = MC.y + rr * math.sin(phi) * 0.9
    placed.append(place(kit["Rod"], (x, y, 0.05), (R(90 - rng.uniform(12, 28)), 0, phi - R(90)), f"rod{i}", on_mound=False))
anv = place(anvil, (0.38, 0.88, 0.0), (0, 0, R(-20)), "anv", on_mound=False)
stv = place(stump, (-0.38, 0.80, 0.0), (0, 0, R(200)), "stv", on_mound=False)
for o in (mound, bolts, skirt): placed.append(o)
placed += [anv, stv]
bpy.context.view_layer.update()
# snow: a soft cap on the up-facing sides of plates (top ring all, middle ring most, outer ring some)
fx, fy, fs = SL["frost"]; n_snow = 0
for o, ri in tops:
    me_ = o.data; n3 = o.matrix_world.to_3x3(); bmp = bmesh.new(); bmp.from_mesh(me_); uvl = bmp.loops.layers.uv.verify()
    for f in bmp.faces:
        nz = (n3 @ f.normal).normalized().z
        p_ = (0.3, 0.35, 0.55, 0.75)[ri]                                          # outer ring some, top ring all
        if nz > 0.55 and f.calc_area() > 0.01 and rng.random() < p_:
            for l in f.loops: l[uvl].uv = ((fx + 0.5 + rng.random() * (fs - 1)) / N, (fy + 0.5 + rng.random() * (fs - 1)) / N)
            n_snow += 1
    bmp.to_mesh(me_); bmp.free()
print("PLATES", len(tops), "rust", n_rust, "snow faces", n_snow)

# ---------------- bake (Tripo tiles only) + palette, save atlas
img.pixels.foreach_set(A.ravel()); img.filepath_raw = os.path.join(out, f"ScrapPile_{V}_atlas_{N}.png"); img.file_format = 'PNG'; img.save()
for o in kit.values(): o.hide_render = True
for o in (anvil, stump): o.hide_render = True
ps2_info = ps2_pass([anv, stv], M, img, {"anvil": SL["anvil"], "stump": SL["stump"]}, img.filepath_raw, bake=True, bevel_r=0.006, median=1,
                    debug=os.path.join(out, f"ScrapPile_{V}_dbg"))

# ---------------- stump: warm bark + pale cut top, painted after the 16-colour step (world space, stump tile only)
A2 = np.empty(N * N * 4, np.float32); img.pixels.foreach_get(A2); A2 = A2.reshape(N, N, 4)
mw = stv.matrix_world; n3 = mw.to_3x3(); me_ = stv.data; me_.calc_loop_triangles(); uvd = me_.uv_layers[0].data
vw_ = [mw @ v.co for v in me_.vertices]; lo_s, hi_s = bbox(stv); cx, cy = (lo_s.x + hi_s.x) / 2, (lo_s.y + hi_s.y) / 2
zb = {}
for v in vw_: k = int(v.z / 0.02); zb[k] = max(zb.get(k, 0), math.hypot(v.x - cx, v.y - cy))
rmax = max(zb.values()); WOOD_TOP = max(k for k, r in zb.items() if r > 0.75 * rmax) * 0.02 + 0.02
BARK = np.array((0.36, 0.23, 0.13), np.float32); CUT = np.array((0.74, 0.62, 0.44), np.float32)
sx, sy, ss = SL["stump"]; n_bark = 0
for t in me_.loop_triangles:
    W = np.array([vw_[i] for i in t.vertices]); U = np.array([uvd[l].uv[:] for l in t.loops]) * N
    if W[:, 2].mean() > WOOD_TOP: continue                                   # the vice stays steel
    nz = (n3 @ t.normal).normalized().z
    x0, y0 = np.floor(U.min(0)).astype(int); x1, y1 = np.ceil(U.max(0)).astype(int)
    xs, ys = np.meshgrid(np.arange(max(x0, sx), min(x1 + 1, sx + ss)), np.arange(max(y0, sy), min(y1 + 1, sy + ss)))
    if xs.size == 0: continue
    Pp = np.stack([xs.ravel() + 0.5, ys.ravel() + 0.5], 1)
    T = np.array([[U[0, 0] - U[2, 0], U[1, 0] - U[2, 0]], [U[0, 1] - U[2, 1], U[1, 1] - U[2, 1]]])
    if abs(np.linalg.det(T)) < 1e-12: continue
    l12 = np.linalg.solve(T, (Pp - U[2]).T).T; bc = np.column_stack([l12, 1 - l12.sum(1)])
    ok = (bc > -1.0 / max(4.0, float(np.ptp(U, 0).max()))).all(1)
    X = xs.ravel()[ok]; Y = ys.ravel()[ok]
    if len(X) == 0: continue
    lum = A2[Y, X, :3] @ np.array([0.3, 0.59, 0.11], np.float32)
    if nz > 0.75:                                                            # cut top: pale wood with rings
        Pw = bc[ok] @ W; rr = np.hypot(Pw[:, 0] - cx, Pw[:, 1] - cy); ring = 0.88 + 0.12 * (np.sin(rr * 2 * math.pi / 0.025) > 0)
        A2[Y, X, :3] = np.clip(CUT[None] * ring[:, None] * (0.8 + 0.4 * lum[:, None]), 0, 1)
    else:
        A2[Y, X, :3] = np.clip(BARK[None] * (0.55 + 0.9 * lum[:, None]), 0, 1)
    n_bark += 1
img.pixels.foreach_set(A2.ravel()); img.save()
print("STUMP wood top", round(WOOD_TOP, 3), "bark tris", n_bark)

# ---------------- pile = one static mesh; SCR_Make on the anvil
lo_a, hi_a = bbox(anv); make_pt = Vector(((lo_a.x + hi_a.x) / 2, (lo_a.y + hi_a.y) / 2, hi_a.z + 0.25))
for o in placed:
    bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = o; o.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
pile = join({i: o for i, o in enumerate(placed)}, 0, *range(1, len(placed))); rename(pile, "SCR_Pile")
root = empty("Scrap", Vector((0, 0, 0)), None, 0.5); root.empty_display_type = 'PLAIN_AXES'
set_origin(pile, Vector((0, 0, 0))); parent_keep(pile, root); mk = empty("SCR_Make", make_pt, root, 0.15)
lo, hi = bbox(pile); v, t = stats([pile])
info = dict(version=V, verts=v, tris=t, plates=len(tops), rust_plates=int(n_rust), snow_faces=n_snow, stump_wood_top=round(WOOD_TOP, 3), size_m=[round(x, 3) for x in hi - lo], atlas=dict(N=N, slots=SL), ps2=ps2_info,
            tripo_tris={"anvil": anv_t0, "stumpvice": stv_t0}, kit_tris={o.name: stats([o])[1] for o in [anvil, stump] + list(kit.values())},
            pivots={"Scrap": [0, 0, 0], "SCR_Make": [round(x, 3) for x in make_pt]})
print("INFO", json.dumps(info))
export_fbx([root, pile, mk], os.path.join(out, f"ScrapPile_{V}.fbx"))
# kit row (each piece at its own origin, spaced along X)
row = [anvil, stump] + list(kit.values()); xo = 0.0
for o in row:
    o.hide_render = False; l_, h_ = bbox(o); o.location.x += xo - l_.x; xo += (h_.x - l_.x) + 0.15
export_fbx(row, os.path.join(out, f"ScrapKit_{V}.fbx"))
for o in row: o.location.x = 0; o.location.y = -8; o.hide_render = True
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"ScrapPile_{V}.blend"))
json.dump(info, open(os.path.join(out, f"ScrapPile_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
cz = Vector((0, 0, 0.35))
turntable([pile], os.path.join(out, "turntable", f"ScrapPile_{V}_tt"), 2.4, cz, res=800,
          views=(("front", 180), ("threeq", 215), ("side", 270), ("back", 20)), el=24, dist=1.7)
