# SHOULDER-PAD restore (director 2 Jan: "No please bring the shoulder pad back. I like it.. but please make sure its edge is not jagged").
# The old pads were rigid 73-vert domes over the shoulder bend: they bridged it (8-10 mm gap, arm hanging) and sank with the arms up.
# New pad = a layer that rides ON the cloth: a smooth oval outline (the old footprint, low-passed), a polar grid denser than the cloth under it,
# every grid point projected onto the cloth and lifted by a height profile (raised dome, a rolled welt at the rim, a short wall down to the
# cloth, tucked 3 mm under it), and skinned with the cloth's own weights at that point (barycentric, max 4 bones). So it bends exactly where the cloth bends.
# Look (no light speckle: it read as stippling): its own 128 px leather set (polar UVs: crisp stitched rim at any suit texture size), material PL_ShoulderPad, not tinted.
# Cloth maps go back to the pre-bake set (handover_ch): the painted patch is dropped.
# Run: blender -b <base suit blend (no caps)> -P shoulder_pad_restore.py -- <Suit_ch5.blend (old caps)> <pre-bake tex dir> <work dir>
import bpy, bmesh, sys, os, shutil, math, json, numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
CH5, TIN, WK = sys.argv[sys.argv.index("--") + 1:]; os.makedirs(WK + "/pad_tex", exist_ok=True)
HC = float(os.environ.get("PAD_HC", "9")) / 1000; HR = float(os.environ.get("PAD_HR", "2.4")) / 1000; SEG = int(os.environ.get("PAD_SEG", "24"))
RINGS = [0, .35, .62, .82, .93, 1.0]                                              # top rings; a wall ring follows the last one
SU = bpy.data.objects["PL_UnderSuit"]; me = SU.data; ARM = bpy.data.objects["Armature"]
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
# ---- old caps (reference only: footprint, height, leather colour)
with bpy.data.libraries.load(CH5, link=False) as (src, dst): dst.objects = ["PL_UnderSuit"]
old = dst.objects[0]; om = old.data
ob = bmesh.new(); ob.from_mesh(om); ob.verts.ensure_lookup_table(); seen = set(); caps = []
for v in ob.verts:
    if v.index in seen: continue
    st = [v]; c = []; seen.add(v.index)
    while st:
        x = st.pop(); c.append(x.index)
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); st.append(y)
    if len(c) == 73 and abs(om.vertices[c[0]].co.x) > .1: caps.append(c)
OP = [v.co.copy() for v in om.vertices]
# ---- cloth
P = [v.co.copy() for v in me.vertices]; TRI = []
for p in me.polygons:
    for k in range(1, len(p.vertices) - 1): TRI.append((p.vertices[0], p.vertices[k], p.vertices[k + 1]))
CB = BVHTree.FromPolygons(P, TRI)
def bary(p, a, b, c):
    v0, v1, v2 = b - a, c - a, p - a; d00, d01, d11, d20, d21 = v0.dot(v0), v0.dot(v1), v1.dot(v1), v2.dot(v0), v2.dot(v1); dn = d00 * d11 - d01 * d01
    if abs(dn) < 1e-16: return (1 / 3, 1 / 3, 1 / 3)
    v = (d11 * d20 - d01 * d21) / dn; w = (d00 * d21 - d01 * d20) / dn; return (1 - v - w, v, w)
VW = [{SU.vertex_groups[g.group].name: g.weight for g in v.groups} for v in me.vertices]
VN = [v.normal.copy() for v in me.vertices]
def cloth_at(p, N):
    h = CB.ray_cast(p + N * .06, -N, .12)
    if h[0] is None: h = CB.find_nearest(p)
    t = TRI[h[2]]; b = bary(h[0], *[P[i] for i in t]); w = {}
    for i, bi in zip(t, b):
        for k, x in VW[i].items(): w[k] = w.get(k, 0) + x * max(0, bi)
    n = sum((VN[i] * max(0, bi) for i, bi in zip(t, b)), V()).normalized()
    top = sorted(w.items(), key=lambda kv: -kv[1])[:4]; s = sum(x for _, x in top)
    return h[0], n, {k: x / s for k, x in top}
# ---- build both pads
bm = bmesh.new(); dl = bm.verts.layers.deform.verify(); uvl = bm.loops.layers.uv.new("UVMap"); GI = {vg.name: vg.index for vg in SU.vertex_groups}
facts = {}
for c in caps:
    cp = [OP[i] for i in c]; ce = sum(cp, V()) / len(cp)
    q0, N, _ = cloth_at(ce, (ce - V((0, 0, 1.2))).normalized()); N = sum((VN[i] for i in range(len(P)) if (P[i] - q0).length < .05), V()).normalized()
    X = np.array([list(p - q0) for p in cp]); X -= X.mean(0); Nn = np.array(list(N)); X -= np.outer(X @ Nn, Nn)
    ev, evec = np.linalg.eigh(X.T @ X); a = V(evec[:, 2]); b = N.cross(a).normalized(); a = b.cross(N).normalized()
    uv2 = [((p - q0).dot(a), (p - q0).dot(b)) for p in cp]; cu = np.mean([u for u, _ in uv2]); cv = np.mean([v for _, v in uv2])
    th = np.array([math.atan2(v - cv, u - cu) for u, v in uv2]); rr = np.array([math.hypot(u - cu, v - cv) for u, v in uv2])
    bins = np.linspace(-math.pi, math.pi, 25); ext = []
    for k in range(24):
        m = (th >= bins[k]) & (th < bins[k + 1]); ext.append(rr[m].max() if m.any() else np.nan)
    ext = np.array(ext); ok = ~np.isnan(ext); mid = (bins[:-1] + bins[1:]) / 2
    # low-pass the radial extent (mean + 2 harmonics) = a smooth, even oval
    A_ = np.column_stack([np.ones(ok.sum())] + [f(k * mid[ok]) for k in (1, 2) for f in (np.cos, np.sin)]); co_, *_ = np.linalg.lstsq(A_, ext[ok], rcond=None)
    R = lambda t: co_[0] + sum(co_[1 + 2 * (k - 1)] * math.cos(k * t) + co_[2 + 2 * (k - 1)] * math.sin(k * t) for k in (1, 2))
    cen3 = q0 + a * cu + b * cv
    def hprof(rho):                                                              # dome + rolled welt at the rim
        dome = HR + (HC - HR) * max(0, 1 - (rho / .9) ** 2) ** .7
        welt = .0009 * math.exp(-((rho - .955) / .03) ** 2)
        return max(dome, HR) + welt if rho < .999 else HR
    ring_v = []
    for ri, rho in enumerate(RINGS + [1.0]):
        row = []
        n_ = 1 if rho == 0 else SEG
        for k in range(n_):
            t = 2 * math.pi * k / SEG; pp = cen3 + (a * math.cos(t) + b * math.sin(t)) * R(t) * rho
            q, n, w = cloth_at(pp, N); h = hprof(rho) if ri < len(RINGS) else -.003     # the wall is a skirt tucked 3 mm under the cloth: a small lift never opens a gap
            v = bm.verts.new(q + n * h)
            for g, x in w.items(): v[dl][GI[g]] = x
            row.append((v, t, rho if ri < len(RINGS) else 1.08))
        ring_v.append(row)
    def uvp(t, rho): r_ = .42 * min(rho, 1.0) + (.06 if rho > 1 else 0); return (.5 + r_ * math.cos(t), .5 + r_ * math.sin(t))
    def face(vs, smooth=True):
        f = bm.faces.new([x[0] for x in vs]); f.smooth = smooth; f.material_index = 1
        for lo, x in zip(f.loops, vs): lo[uvl].uv = uvp(x[1], x[2]) if x[2] > 0 else (.5, .5)
        return f
    c0 = ring_v[0][0]
    for k in range(SEG): face([c0, ring_v[1][k], ring_v[1][(k + 1) % SEG]])
    for ri in range(1, len(ring_v) - 1):
        for k in range(SEG):
            k2 = (k + 1) % SEG; face([ring_v[ri][k], ring_v[ri + 1][k], ring_v[ri + 1][k2], ring_v[ri][k2]], smooth=ri < len(ring_v) - 2)
    side = "L" if ce.x > 0 else "R"; facts[side] = {"radius_mm": [round(R(t) * 1000) for t in (0, math.pi / 2, math.pi, -math.pi / 2)]}
bm.normal_update()
# face winding: outward = along the cloth normal
for f in bm.faces:
    q, n, _ = cloth_at(f.calc_center_median(), f.normal)
    if f.normal.dot(n) < 0: f.normal_flip()
pm = bpy.data.meshes.new("pads"); bm.to_mesh(pm); pad = bpy.data.objects.new("pads", pm); bpy.context.scene.collection.objects.link(pad)
for vg in SU.vertex_groups: pad.vertex_groups.new(name=vg.name)
# ---- leather texture (128 px, polar): base from the old caps' leather, grain, scuffs, stitched rim, dark welt and wall
TS = 128; rng = np.random.default_rng(11)
yy, xx = np.mgrid[0:TS, 0:TS]; U = (xx + .5) / TS - .5; Vv = (yy + .5) / TS - .5; rad = np.hypot(U, Vv); TH = np.arctan2(Vv, U); RHO = rad / .42
def noise(s):
    n = rng.random((TS // s + 2, TS // s + 2)); n = np.kron(n, np.ones((s, s)))[:TS, :TS]
    k = np.ones(s) / s
    for ax in (0, 1): n = np.apply_along_axis(lambda m: np.convolve(m, k, "same"), ax, n)
    return n
def img(f):
    im = bpy.data.images.load(f); a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(im.size[1], im.size[0], 4)
A0 = img(TIN + "/tex_256/PL_UnderSuit_A.png"); ou = om.uv_layers.active.data; cs_ = set(i for c in caps for i in c)
samp = [A0[int(ou[li].uv.y * 255) % 256, int(ou[li].uv.x * 255) % 256, :3] for p in om.polygons if p.vertices[0] in cs_ for li in p.loop_indices]
LB = np.median(np.array(samp), 0); print("LEATHER base (old caps)", np.round(LB, 3))
grain = .75 * noise(2) + .25 * noise(6); scuff = np.clip((noise(10) - .5) * 3, 0, 1) * np.clip(1 - RHO, 0, 1)
col = LB[None, None, :] * (.9 + .18 * grain[..., None]); col = col * (1 - .22 * scuff[..., None]) + np.array([.30, .24, .19]) * (.22 * scuff[..., None])
edge = np.clip((RHO - .90) / .06, 0, 1); col *= (1 - .45 * edge[..., None])
wall = RHO > 1.0; col[wall] = LB * .42
ST_R = .86; dash = (np.mod(TH / (2 * math.pi) * 30, 1) < .62); thr = (np.abs(RHO - ST_R) < .018) & dash & (RHO < 1)
hole = (np.abs(RHO - ST_R) < .02) & ~dash & (np.abs(np.mod(TH / (2 * math.pi) * 30, 1) - .81) < .07)
col[thr] = np.array([.40, .34, .26]) * (.9 + .2 * grain[thr][:, None]); col[hole] *= .45
ht = .25 * grain + .8 * np.exp(-((RHO - .955) / .03) ** 2) - .6 * (np.abs(RHO - ST_R) < .02) + .4 * thr
gx = np.roll(ht, -1, 1) - np.roll(ht, 1, 1); gy = np.roll(ht, -1, 0) - np.roll(ht, 1, 0)
nm = np.dstack([-gx * .8, -gy * .8, np.ones((TS, TS))]); nm /= np.linalg.norm(nm, axis=2, keepdims=True)
sm = .34 + .12 * scuff - .06 * edge; sm[thr] = .18
def save(a, name, alpha=None, lin=True):
    px = np.ones((TS, TS, 4), np.float32); px[..., :3] = a if a.ndim == 3 else a[..., None]
    if alpha is not None: px[..., 3] = alpha
    im = bpy.data.images.new(name, TS, TS, alpha=True)
    if lin: im.colorspace_settings.name = "Non-Color"
    im.pixels.foreach_set(np.clip(px, 0, 1).ravel()); im.filepath_raw = f"{WK}/pad_tex/{name}.png"; im.file_format = "PNG"; im.save(); return im
IA = save(col, "PL_ShoulderPad_A", lin=False); IN = save(nm * .5 + .5, "PL_ShoulderPad_N"); IMS = save(np.zeros((TS, TS, 3)), "PL_ShoulderPad_MS", alpha=sm); save(np.zeros((TS, TS, 3)), "PL_ShoulderPad_T")
# material: a copy of the suit's node layout with the pad maps (no tint)
mat = SU.data.materials[0].copy(); mat.name = "PL_ShoulderPad"
for nd in mat.node_tree.nodes:
    if nd.type == "TEX_IMAGE" and nd.image:
        bn = os.path.basename(nd.image.filepath)
        for k, im in (("_A", IA), ("_N", IN), ("_MS", IMS)):
            if bn.startswith("PL_UnderSuit" + k + "."): nd.image = bpy.data.images.load(f"{WK}/pad_tex/PL_ShoulderPad{k}.png"); nd.image.colorspace_settings.name = im.colorspace_settings.name; nd.interpolation = "Closest"
        if bn.startswith("PL_UnderSuit_T."): nd.image = bpy.data.images.load(f"{WK}/pad_tex/PL_ShoulderPad_T.png"); nd.image.colorspace_settings.name = "Non-Color"
# ---- cloth maps back to the pre-bake set, join pads into the suit
for r in ("256", "512"):
    d = f"{WK}/tex_{r}"; os.makedirs(d, exist_ok=True)
    for f in os.listdir(f"{TIN}/tex_{r}"): shutil.copyfile(f"{TIN}/tex_{r}/{f}", f"{d}/{f}")
for im in bpy.data.images:
    if im.filepath and os.path.basename(im.filepath).startswith("PL_UnderSuit_"):
        r = "512" if "512" in im.filepath else "256"; im.filepath = f"{WK}/tex_{r}/{os.path.basename(im.filepath)}"; im.reload()
if len(SU.data.materials) < 2: SU.data.materials.append(mat)
pad.data.materials.append(SU.data.materials[0]); pad.data.materials.append(mat)
bpy.ops.object.select_all(action="DESELECT"); pad.select_set(True); SU.select_set(True); bpy.context.view_layer.objects.active = SU; bpy.ops.object.join()
bpy.data.objects.remove(old)
tr = sum(len(p.vertices) - 2 for p in SU.data.polygons); padtr = sum(len(p.vertices) - 2 for p in SU.data.polygons if p.material_index == 1)
facts.update({"suit_tris": tr, "suit_verts": len(SU.data.vertices), "pad_tris_both": padtr, "pad_height_mm": [HR * 1000, HC * 1000], "segments": SEG})
json.dump(facts, open(WK + "/PAD_facts.json", "w"), indent=1); print("PAD", json.dumps(facts))
bpy.ops.wm.save_as_mainfile(filepath=WK + "/Suit_pd1.blend", copy=True); print("PAD SAVED")
