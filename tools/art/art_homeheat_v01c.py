# ART-1 batch 1 fix: home heat s1_v01c = s1_v01b with the fuel dial + needle removed and the fuel shown by the machine itself.
#   Director 9 Dec: the dial looked comicky -> no gauge face, no needle. Lead 9 Dec: geometry only, NO painting on the Tripo atlas.
#   Every new piece is a hand-built mesh with its own clean planar UVs on a new small texture (HH_Parts_128, bilinear).
#   Both variants are built into one .blend; one FBX per variant:
#   (a) VENTS: a riveted steel cover box over the old dial (front) + the same on the back; 5 stove vent slots per side with lips.
#       HH_Fuel_1 (bottom) .. HH_Fuel_5 (top) = one object each (front + back slot). Material HH_Glow = on, HH_GlowOff = off.
#       Fuel = how many are on, bottom up. Coder: swap the material (or emission) per object; pulse HH_Fuel_1 when nearly empty.
#   (b) COAL WINDOW: plain cover plate over the old dial + a coal bunker box on the -X side of the hood with a tall barred window.
#       HH_Coal = the coal pile inside (origin at the bunker floor). HH_CoalFull / HH_CoalEmpty empties: same rule as the hopper:
#       pos = lerp(Empty, Full, k); scale = (0.85 + 0.15k, 0.85 + 0.15k, max(k, 0.05)); hide at 0. HH_CoalGlow = the grate under it.
#   Brick base, lit/out atlas pair and all other nodes are kept from v01b.
# blender -b <s1_v01b .blend> --python art_homeheat_v01c.py -- <out dir> [V=s1_v01c] [render=1]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector

a = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(a[0])
KV = dict(x.split("=", 1) for x in a[1:]); V = KV.get("V", "s1_v01c"); RENDER = KV.get("render", "1") == "1"
os.makedirs(out, exist_ok=True); os.makedirs(os.path.join(out, "turntable"), exist_ok=True); R = math.radians
rng = np.random.default_rng(7)
body = bpy.data.objects["HH_Body"]; root = bpy.data.objects["HomeHeat"]
needle = bpy.data.objects["HH_FuelNeedle"]; bpy.data.objects.remove(needle, do_unlink=True)
M = body.active_material; nt = M.node_tree; bs = nt.nodes["Principled BSDF"]
tex_lit = [n for n in nt.nodes if n.type == 'TEX_IMAGE' and n.image and "_emit" not in n.image.name and "emit" not in n.image.filepath][0]
src_dir = os.path.dirname(bpy.data.filepath)
img_lit = tex_lit.image; img_out = bpy.data.images.load(os.path.join(src_dir, "HomeHeat_s1_v01b_atlas_512_out.png"), check_existing=True)
def set_lit(lit): tex_lit.image = img_lit if lit else img_out; bs.inputs["Emission Strength"].default_value = 4.0 if lit else 0.0
dg = bpy.context.evaluated_depsgraph_get(); sc = bpy.context.scene
def ray(o, d):
    h = sc.ray_cast(dg, Vector(o), Vector(d)); return h[1] if h[0] else None

# ---------------- new texture: 128 px, tiles. Display (sRGB) values. Bilinear.
T = 128; IMG = np.zeros((T, T, 4), np.float32); IMG[..., 3] = 1
TILE = {"soot": (0, 0, 64), "plate": (64, 0, 32), "iron": (96, 0, 32), "lining": (64, 32, 32), "coal": (96, 32, 32),
        "glow": (0, 64, 32), "grate": (32, 64, 32), "off": (64, 64, 32)}
def noise(s, k=4):
    c = rng.random((s // k + 2, s // k + 2)); c = np.kron(c, np.ones((k, k)))[:s, :s]; return c
def put(name, rgb):
    x, y, s = TILE[name]; IMG[y:y + s, x:x + s, :3] = np.clip(rgb, 0, 1)
def steel(s, base, var=0.06, rivets=True, edge=True):
    t = np.ones((s, s, 3), np.float32) * np.array(base, np.float32)
    t *= (1 + var * (rng.random((s, s, 1)) * 2 - 1)) * (0.92 + 0.16 * noise(s)[..., None])
    if edge:
        e = np.zeros((s, s), bool); e[:1] = e[-1:] = True; e[:, :1] = e[:, -1:] = True; t[e] *= 1.35
    if rivets:
        for (yy, xx) in ((3, 3), (3, s - 4), (s - 4, 3), (s - 4, s - 4)): t[yy - 1:yy + 1, xx - 1:xx + 1] *= 1.6
    return t
put("plate", steel(32, (0.30, 0.31, 0.33)))
put("iron", steel(32, (0.20, 0.20, 0.21), rivets=False))
put("lining", steel(32, (0.06, 0.05, 0.05), var=0.1, rivets=False, edge=False))
put("off", steel(32, (0.025, 0.022, 0.02), var=0.1, rivets=False, edge=False))
c = steel(32, (0.07, 0.065, 0.06), var=0.25, rivets=False, edge=False); hl = rng.random((32, 32)) < 0.08; c[hl] *= 2.6
emb = rng.random((32, 32)) < 0.07; c[emb] = np.array((0.75, 0.25, 0.05)) * (0.5 + 0.5 * rng.random((emb.sum(), 1)))   # hot specks
c[:8] = c[:8] * 0.4 + np.array((0.55, 0.20, 0.05)) * 0.6 * rng.random((8, 32, 1))          # bottom rows warm (lit from the grate)
put("coal", c)
yy, xx = np.mgrid[0:32, 0:32] / 31.0
g = 1 - np.abs(xx - 0.5) * 1.5; g = np.clip(g, 0, 1) ** 0.7 * (0.75 + 0.25 * noise(32, 3)) * (0.8 + 0.2 * (1 - np.abs(yy - 0.5) * 2))
put("glow", np.stack([0.35 + 0.65 * g, 0.06 + 0.42 * g ** 1.6, 0.02 + 0.10 * g ** 3], -1))
gr = np.stack([0.9 * np.ones((32, 32)), 0.35 * np.ones((32, 32)), 0.06 * np.ones((32, 32))], -1) * (0.6 + 0.4 * noise(32, 2))[..., None]
gr[(np.arange(32) % 6) < 2] *= 0.15; put("grate", gr)
SLOTS = []          # filled below; soot tile is drawn after the slot layout is known

# ---------------- materials
pimg = bpy.data.images.new("HH_Parts_128", T, T, alpha=False)
def mat(name, emit=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = pimg; t.interpolation = 'Linear'
    m.node_tree.links.new(t.outputs[0], b.inputs["Base Color"])
    b.inputs["Roughness"].default_value = 0.7; b.inputs["Metallic"].default_value = 0.0 if emit else 0.45
    if emit:
        m.node_tree.links.new(t.outputs[0], b.inputs["Emission Color"]); b.inputs["Emission Strength"].default_value = emit
    return m
M_PARTS = mat("HH_Parts"); M_GLOW = mat("HH_Glow", 6.0); M_OFF = mat("HH_GlowOff"); M_COAL = mat("HH_CoalMat", 2.5)
_b = M_OFF.node_tree.nodes["Principled BSDF"]
for l_ in list(M_OFF.node_tree.links): M_OFF.node_tree.links.remove(l_)
_b.inputs["Base Color"].default_value = (0.012, 0.010, 0.009, 1); _b.inputs["Roughness"].default_value = 0.9      # dead black slot

# ---------------- mesh helpers (clean planar UVs per face, inside one tile, 2 px inset for bilinear)
def tile_uv(name, u, v):
    x, y, s = TILE[name]; i = 2.0
    return ((x + i + u * (s - 2 * i)) / T, (y + i + v * (s - 2 * i)) / T)
class Mesh:
    def __init__(s, name): s.name = name; s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new("UVMap"); s.mi = []
    def box(s, x0, x1, y0, y1, z0, z1, tile, face_tile=None, inward=False, skip=()):
        """Axis box; per face planar UV over the box bounds. face_tile: {'+y': 'soot', ...}. skip: faces not built."""
        P = {}
        for ix, x in enumerate((x0, x1)):
            for iy, y in enumerate((y0, y1)):
                for iz, z in enumerate((z0, z1)): P[ix, iy, iz] = Vector((x, y, z))
        F = {"-x": [(0, 0, 0), (0, 0, 1), (0, 1, 1), (0, 1, 0)], "+x": [(1, 0, 0), (1, 1, 0), (1, 1, 1), (1, 0, 1)],
             "-y": [(0, 0, 0), (1, 0, 0), (1, 0, 1), (0, 0, 1)], "+y": [(0, 1, 0), (0, 1, 1), (1, 1, 1), (1, 1, 0)],
             "-z": [(0, 0, 0), (0, 1, 0), (1, 1, 0), (1, 0, 0)], "+z": [(0, 0, 1), (1, 0, 1), (1, 1, 1), (0, 1, 1)]}
        lo = Vector((x0, y0, z0)); ext = Vector((x1 - x0, y1 - y0, z1 - z0))
        for k, idx in F.items():
            if k in skip: continue
            vs = [s.bm.verts.new(P[i]) for i in idx]
            if inward: vs = vs[::-1]
            f = s.bm.faces.new(vs); ax = "xyz".index(k[1]); a1, a2 = [i for i in range(3) if i != ax]
            t = (face_tile or {}).get(k, tile)
            for l in f.loops:
                p = l.vert.co; u = (p[a1] - lo[a1]) / max(ext[a1], 1e-6); v = (p[a2] - lo[a2]) / max(ext[a2], 1e-6)
                if k in ("-y",): u = u                       # keep z up on the side faces (a2 = z for x/y faces)
                l[s.uv].uv = tile_uv(t, u, v)
    def quad_y(s, x0, x1, z0, z1, y, out_sign, tile):
        vs = [Vector((x0, y, z0)), Vector((x1, y, z0)), Vector((x1, y, z1)), Vector((x0, y, z1))]
        if out_sign < 0: vs = vs[::-1]
        f = s.bm.faces.new([s.bm.verts.new(v) for v in vs])
        for l in f.loops: l[s.uv].uv = tile_uv(tile, (l.vert.co.x - x0) / (x1 - x0), (l.vert.co.z - z0) / (z1 - z0))
    def ring_x(s, x, y0, y1, z0, z1, hy0, hy1, hz0, hz1, tile, out_sign=-1):
        """Frame in the plane x with a rectangular hole; faces toward out_sign * X."""
        for (a0, a1, b0, b1) in ((y0, y1, z0, hz0), (y0, y1, hz1, z1), (y0, hy0, hz0, hz1), (hy1, y1, hz0, hz1)):
            vs = [Vector((x, a0, b0)), Vector((x, a0, b1)), Vector((x, a1, b1)), Vector((x, a1, b0))]
            if out_sign > 0: vs = vs[::-1]
            f = s.bm.faces.new([s.bm.verts.new(v) for v in vs])
            for l in f.loops: l[s.uv].uv = tile_uv(tile, (l.vert.co.y - y0) / (y1 - y0), (l.vert.co.z - z0) / (z1 - z0))
    def obj(s, mat_=None, origin=None):
        me = bpy.data.meshes.new(s.name); bmesh.ops.remove_doubles(s.bm, verts=s.bm.verts, dist=1e-5); s.bm.to_mesh(me); s.bm.free()
        for p in me.polygons: p.use_smooth = False
        o = bpy.data.objects.new(s.name, me); me.materials.append(mat_ or M_PARTS)
        for c_ in body.users_collection: c_.objects.link(o)
        if origin is not None:
            me.transform(__import__("mathutils").Matrix.Translation(-Vector(origin))); o.location = Vector(origin)
        o.parent = root; o.matrix_parent_inverse = root.matrix_world.inverted(); return o

# ---------------- layout (measured on s1_v01b: hood front y~0.46, back y~-0.49, -X wall x~-0.57; old dial centre x -0.168 z 0.895 r 0.27)
X0, X1, Z0, Z1 = -0.46, 0.12, 0.80, 1.19           # cover plate, covers the old painted dial
YF0, YF1 = 0.42, 0.55                               # front cover box (behind the face to 13 cm proud of the hub bump)
YB0, YB1 = -0.615, -0.44                            # back cover box
SX0, SX1 = -0.27, -0.066                            # slot width 0.20 m
SH = 0.026; ZS = [0.86 + i * 0.064 for i in range(5)]   # slot centres, bottom up
for zc in ZS: SLOTS.append(((SX0 - X0) / (X1 - X0), (SX1 - X0) / (X1 - X0), (zc - Z0) / (Z1 - Z0)))
# soot tile (64 px over the whole cover face): grey plate, dark soot that rises above each slot
s_ = 64; st = steel(64, (0.30, 0.31, 0.33)); vv, uu = np.mgrid[0:s_, 0:s_] / (s_ - 1.0)
soot = np.zeros((s_, s_), np.float32)
for u0, u1, v in SLOTS:
    du = np.clip(1 - np.maximum(u0 - uu, uu - u1) / 0.06, 0, 1) * ((uu > u0 - 0.06) & (uu < u1 + 0.06))
    dv = np.where(vv >= v, np.exp(-(vv - v) / 0.05), np.exp(-(v - vv) / 0.015))
    soot = np.maximum(soot, du * dv)
soot = np.clip(soot * (0.75 + 0.5 * noise(64, 3)), 0, 1)
st *= (1 - 0.82 * soot)[..., None]; IMG[0:64, 0:64, :3] = np.clip(st, 0, 1)

vents_front = Mesh("HH_VentPlate"); plain = Mesh("HH_CoverPlate")
vents_front.box(X0, X1, YF0, YF1, Z0, Z1, "plate", {"+y": "soot"})
vents_front.box(X0, X1, YB0, YB1, Z0, Z1, "plate", {"-y": "soot"})
for zc in ZS:                                       # vent lips: a short ledge over each slot, front and back
    vents_front.box(SX0 - 0.012, SX1 + 0.012, YF1, YF1 + 0.028, zc + SH / 2 + 0.002, zc + SH / 2 + 0.010, "iron")
    vents_front.box(SX0 - 0.012, SX1 + 0.012, YB0 - 0.028, YB0, zc + SH / 2 + 0.002, zc + SH / 2 + 0.010, "iron")
    vents_front.box(SX0 - 0.012, SX1 + 0.012, YF1, YF1 + 0.006, zc - SH / 2 - 0.006, zc - SH / 2, "iron")   # sill
    vents_front.box(SX0 - 0.012, SX1 + 0.012, YB0 - 0.006, YB0, zc - SH / 2 - 0.006, zc - SH / 2, "iron")
plain.box(X0, X1, YF0, YF1 - 0.06, Z0, Z1, "plate")
fuel = []
for i, zc in enumerate(ZS):
    m_ = Mesh(f"HH_Fuel_{i + 1}")
    m_.quad_y(SX0, SX1, zc - SH / 2, zc + SH / 2, YF1 + 0.0015, +1, "glow")
    m_.quad_y(SX0, SX1, zc - SH / 2, zc + SH / 2, YB0 - 0.0015, -1, "glow")
    fuel.append(m_.obj(M_GLOW, origin=(-0.168, 0.0, zc)))
vent_plate = vents_front.obj(); cover_plate = plain.obj()

# coal bunker on the -X side, standing on the base ledge
zb = ray((-0.68, 0.0, 2.5), (0, 0, -1)); ZB_ = (zb.z if zb else 0.70) + 0.002
BX0, BX1, BY0, BY1 = -0.79, -0.565, -0.15, 0.15; BZ0, BZ1 = ZB_, min(ZB_ + 0.42, 1.08)
WY0, WY1 = -0.075, 0.075; WZ0, WZ1 = BZ0 + 0.06, BZ1 - 0.05            # tall narrow window
bk = Mesh("HH_Bunker")
bk.box(BX0, BX1, BY0, BY1, BZ0, BZ1, "plate", skip=("-x",))
bk.ring_x(BX0, BY0, BY1, BZ0, BZ1, WY0, WY1, WZ0, WZ1, "plate", out_sign=-1)
bk.box(BX0 + 0.012, BX1 - 0.005, BY0 + 0.012, BY1 - 0.012, BZ0 + 0.012, BZ1 - 0.012, "lining", inward=True, skip=("-x",))
bk.ring_x(BX0 + 0.012, BY0 + 0.012, BY1 - 0.012, BZ0 + 0.012, BZ1 - 0.012, WY0, WY1, WZ0, WZ1, "lining", out_sign=+1)
for (a0, a1, b0, b1) in ((BY0 + 0.012, WY0, None, None), (WY1, BY1 - 0.012, None, None)):
    pass
for y in (WY0, WY1):                                 # window jambs (inside the wall thickness)
    bk.box(BX0, BX0 + 0.012, y - 0.001, y + 0.001, WZ0, WZ1, "lining")
for y in (-0.025, 0.025):                            # two bars
    bk.box(BX0 - 0.012, BX0 + 0.004, y - 0.009, y + 0.009, WZ0 - 0.01, WZ1 + 0.01, "iron")
bk.box(BX0 - 0.016, BX0, WY0 - 0.02, WY1 + 0.02, WZ1 + 0.004, WZ1 + 0.02, "iron")     # lintel
bk.box(BX0 - 0.016, BX0, WY0 - 0.02, WY1 + 0.02, WZ0 - 0.02, WZ0 - 0.004, "iron")     # sill
bk.box(BX0 - 0.01, BX1 + 0.01, BY0 - 0.01, BY1 + 0.01, BZ1, BZ1 + 0.02, "iron")       # lid rim
bunker = bk.obj()
gl = Mesh("HH_CoalGlow")
FZ = BZ0 + 0.014
gl.box(BX0 + 0.02, BX1 - 0.02, BY0 + 0.02, BY1 - 0.02, FZ, FZ + 0.006, "grate", skip=("-z",))
coal_glow = gl.obj(M_GLOW)
# coal pile: lumpy height field over the bunker floor, full height 0.28 m; origin at the floor centre
cm = Mesh("HH_Coal"); NX_, NY_ = 6, 8; CX0, CX1, CY0, CY1 = BX0 + 0.02, BX1 - 0.02, BY0 + 0.02, BY1 - 0.02; CH = WZ1 - FZ - 0.04
grid = {}
for i in range(NX_ + 1):
    for j in range(NY_ + 1):
        x = CX0 + (CX1 - CX0) * i / NX_; y = CY0 + (CY1 - CY0) * j / NY_
        edge = i in (0, NX_) or j in (0, NY_); hz = FZ + 0.006 + CH * (0.82 + 0.18 * rng.random()) * (0.92 if edge else 1.0)
        grid[i, j] = cm.bm.verts.new((x, y, hz))
for i in range(NX_):
    for j in range(NY_):
        f = cm.bm.faces.new((grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1]))
        for l in f.loops: l[cm.uv].uv = tile_uv("coal", (l.vert.co.y - CY0) / (CY1 - CY0), 0.35 + 0.6 * rng.random())
ring_ = [grid[i, 0] for i in range(NX_ + 1)] + [grid[NX_, j] for j in range(1, NY_ + 1)] + [grid[i, NY_] for i in range(NX_ - 1, -1, -1)] + [grid[0, j] for j in range(NY_ - 1, 0, -1)]
low = [cm.bm.verts.new((v.co.x, v.co.y, FZ + 0.006)) for v in ring_]
for k in range(len(ring_)):
    a_, b_ = ring_[k], ring_[(k + 1) % len(ring_)]; c_, d_ = low[(k + 1) % len(ring_)], low[k]
    f = cm.bm.faces.new((d_, c_, b_, a_))
    for l in f.loops: l[cm.uv].uv = tile_uv("coal", rng.random(), 0.05 + 0.25 * (l.vert.co.z - FZ) / CH)
bmesh.ops.recalc_face_normals(cm.bm, faces=cm.bm.faces)
floor_c = ((CX0 + CX1) / 2, (CY0 + CY1) / 2, FZ + 0.006)
coal = cm.obj(M_COAL, origin=floor_c)
cfull = empty("HH_CoalFull", Vector(floor_c), root, 0.05); cempty = empty("HH_CoalEmpty", Vector(floor_c) - Vector((0, 0, 0.02)), root, 0.05)
pimg.pixels.foreach_set(IMG.ravel()); pimg.filepath_raw = os.path.join(out, f"HomeHeat_{V}_parts_128.png"); pimg.file_format = 'PNG'; pimg.save()

def coal_level(k):
    coal.hide_render = k <= 0.0; f_ = (0.85 + 0.15 * k)
    coal.location = cempty.location.lerp(cfull.location, k); coal.scale = (f_, f_, max(k, 0.05))
def fuel_level(n):
    for i, o in enumerate(fuel): o.data.materials[0] = M_GLOW if i < n else M_OFF

# ---------------- export: one FBX per variant, one .blend with both
empties = [o for o in bpy.data.objects if o.type == 'EMPTY' and o.name not in ("HH_CoalFull", "HH_CoalEmpty")]
VA = [body, vent_plate] + fuel; VB = [body, cover_plate, bunker, coal, coal_glow]
info = dict(version=V, from_="s1_v01b", removed=["HH_FuelNeedle"],
            vents=dict(tris=stats(VA)[1], parts=[o.name for o in VA[1:]], slot_centres_z=[round(z, 3) for z in ZS],
                       rule="HH_Fuel_1..5 bottom up: material HH_Glow = on, HH_GlowOff = off; pulse HH_Fuel_1 when nearly empty"),
            coal=dict(tris=stats(VB)[1], parts=[o.name for o in VB[1:]], full=[round(x, 3) for x in cfull.location], empty=[round(x, 3) for x in cempty.location],
                      rule="HH_Coal (material HH_CoalMat glows faintly; swap to plain when the fire is out) pos = lerp(HH_CoalEmpty, HH_CoalFull, k); scale = (0.85+0.15k, 0.85+0.15k, max(k,0.05)); hide at 0; HH_CoalGlow off when the fire is out"),
            new_texture=f"HomeHeat_{V}_parts_128.png (bilinear)", bunker_box=[BX0, BX1, BY0, BY1, round(BZ0, 3), round(BZ1, 3)])
print("INFO", json.dumps(info))
export_fbx(VA + [root] + empties, os.path.join(out, f"HomeHeat_{V}_vents.fbx"))
export_fbx(VB + [root] + empties + [cfull, cempty], os.path.join(out, f"HomeHeat_{V}_coal.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"HomeHeat_{V}.blend"))
json.dump(info, open(os.path.join(out, f"HomeHeat_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)

# ---------------- renders: night-ish, ~10 m, each variant at full / half / nearly empty / out
lo, hi = bbox(body); cz = Vector((0, 0, hi.z / 2))
turntable([body], os.path.join(out, "turntable", f"HomeHeat_{V}_setup"), 2.2, cz, res=800, views=())
for L_ in [o for o in bpy.data.objects if o.type == 'LIGHT']: L_.data.energy *= 0.10
w = sc.world
if w and w.use_nodes:
    for n in w.node_tree.nodes:
        if n.type == 'BACKGROUND': n.inputs[0].default_value = (0.20, 0.24, 0.32, 1); n.inputs[1].default_value = 0.10
mouth = bpy.data.objects["HH_FireMouth"]
lamp = bpy.data.objects.new("HH_Lamp", bpy.data.lights.new("HH_Lamp", 'POINT')); lamp.data.energy = 120; lamp.data.color = (1, 0.5, 0.2)
lamp.location = mouth.location + Vector((0.4, 0, 0.2)); sc.collection.objects.link(lamp)
M_COAL_OUT = mat("HH_CoalMat_out")
blamp = bpy.data.objects.new("HH_BunkerLamp", bpy.data.lights.new("HH_BunkerLamp", 'POINT')); blamp.data.energy = 6; blamp.data.color = (1, 0.45, 0.15)
blamp.data.shadow_soft_size = 0.05; blamp.location = Vector((((BX0 + BX1) / 2), 0, FZ + 0.03)); sc.collection.objects.link(blamp)
cam = sc.camera
def shot(name, ang, el=14, d=10.0, centre=None, lens=105):
    centre = centre or cz; r = R(ang); e = R(el); cam.data.type = 'PERSP'; cam.data.lens = lens
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"HomeHeat_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
sc.render.resolution_x = sc.render.resolution_y = 640
def show(objs, on):
    for o in objs: o.hide_render = not on
STATES = (("full", 1.0, 5), ("half", 0.5, 3), ("low", 0.15, 1), ("out", 0.0, 0))
show(VB[1:], False); show(VA[1:], True)
for nm, k, n in STATES:
    set_lit(n > 0); lamp.hide_render = n == 0; fuel_level(n); shot(f"vents_{nm}", 200)
show(VA[1:], False); show(VB[1:], True)
for nm, k, n in STATES:
    set_lit(k > 0); lamp.hide_render = k == 0; blamp.hide_render = k == 0; coal_glow.data.materials[0] = M_GLOW if k > 0 else M_OFF
    coal.data.materials[0] = M_COAL if k > 0 else M_COAL_OUT
    coal_level(k if k > 0 else 0.0); shot(f"coal_{nm}", 125)
coal.data.materials[0] = M_COAL; coal_level(0.5); set_lit(True); lamp.hide_render = False; blamp.hide_render = False; coal_glow.data.materials[0] = M_GLOW
shot("coal_close_half", 115, el=12, d=3.2, centre=Vector(((BX0 + BX1) / 2, 0, (BZ0 + BZ1) / 2)), lens=50)
show(VB[1:], False); show(VA[1:], True); fuel_level(3)
shot("vents_close_half", 190, el=8, d=3.2, centre=Vector((-0.168, 0.5, 1.0)), lens=50)
