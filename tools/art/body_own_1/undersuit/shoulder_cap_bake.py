# SUIT SHOULDER-CAP fix (director 2 Jan: "bone weight painting on the shoulder ... rise some vertices up"). Cause: the leather shoulder caps
# are rigid loose shells (73 verts each) draped over the shoulder joint; when the arm hangs they bridge the bend and lift ~10 mm off the
# cloth (the dark raised oval in game), and with the arm raised they sink under the cloth. Re-weighting cannot fix a rigid dome over a bend.
# Fix: the caps' look is copied into the cloth's own texels under them (albedo, metal/smooth, tint mask; the cloth keeps its fold normals),
# a 1-texel dark seam drawn round the patch, then the two shells are deleted. The patch now bends exactly with the cloth.
# Run: blender -b <suit blend> -P shoulder_cap_bake.py -- <tex dir in (has tex_256, tex_512)> <tex dir out> <out .blend>
import bpy, bmesh, sys, os, shutil, numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
a = sys.argv[sys.argv.index("--") + 1:]; TIN, TOUT, OUT = a
SU = bpy.data.objects["PL_UnderSuit"]; me = SU.data; uvl = me.uv_layers.active.data
b0 = bmesh.new(); b0.from_mesh(me); b0.verts.ensure_lookup_table(); seen = set(); CAPV = []
for v in b0.verts:
    if v.index in seen: continue
    st = [v]; comp = []; seen.add(v.index)
    while st:
        x = st.pop(); comp.append(x.index)
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); st.append(y)
    if len(comp) == 73 and abs(me.vertices[comp[0]].co.x) > .1: CAPV += comp
cs = set(CAPV); P = [v.co.copy() for v in me.vertices]
tri = lambda p: [(p.loop_indices[0], p.loop_indices[k], p.loop_indices[k + 1]) for k in range(1, len(p.loop_indices) - 1)]
capT, clothT = [], []
for p in me.polygons: (capT if p.vertices[0] in cs else clothT).extend(tri(p))
lv = lambda li: me.loops[li].vertex_index
capbvh = BVHTree.FromPolygons(P, [[lv(i) for i in t] for t in capT])
cen = [sum((P[i] for i in CAPV if (P[i].x > 0) == s), V()) / 73 for s in (True, False)]
def bary(p, a, b, c):
    v0, v1, v2 = b - a, c - a, p - a; d00, d01, d11, d20, d21 = v0.dot(v0), v0.dot(v1), v1.dot(v1), v2.dot(v0), v2.dot(v1)
    dn = d00 * d11 - d01 * d01
    if abs(dn) < 1e-14: return None
    v = (d11 * d20 - d01 * d21) / dn; w = (d00 * d21 - d01 * d20) / dn; return 1 - v - w, v, w
def load(f):
    im = bpy.data.images.load(f); n = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(n); return im, n.reshape(im.size[1], im.size[0], 4)
os.makedirs(TOUT, exist_ok=True)
for r in ("256", "512"):
    src, dst = f"{TIN}/tex_{r}", f"{TOUT}/tex_{r}"; os.makedirs(dst, exist_ok=True)
    for f in os.listdir(src): shutil.copyfile(f"{src}/{f}", f"{dst}/{f}")
    maps = {m: load(f"{dst}/PL_UnderSuit_{m}.png") for m in ("A", "MS", "T")}; R = int(r); hit = np.zeros((R, R), bool)
    for t in clothT:
        vs = [P[lv(i)] for i in t]
        if min(min((v - c).length for c in cen) for v in vs) > .09: continue
        uv = [np.array(uvl[i].uv) * R for i in t]; x0, y0 = np.floor(np.min(uv, 0)).astype(int); x1, y1 = np.ceil(np.max(uv, 0)).astype(int)
        A2 = (uv[1] - uv[0]); B2 = (uv[2] - uv[0]); den = A2[0] * B2[1] - A2[1] * B2[0]
        if abs(den) < 1e-9: continue
        nrm = (vs[1] - vs[0]).cross(vs[2] - vs[0]).normalized()
        for y in range(max(0, y0), min(R, y1 + 1)):
            for x in range(max(0, x0), min(R, x1 + 1)):
                q = np.array((x + .5, y + .5)) - uv[0]; s = (q[0] * B2[1] - q[1] * B2[0]) / den; u = (A2[0] * q[1] - A2[1] * q[0]) / den
                if s < -.02 or u < -.02 or s + u > 1.02: continue
                p3 = vs[0] + (vs[1] - vs[0]) * s + (vs[2] - vs[0]) * u
                best = None
                for d in (nrm, -nrm):
                    h = capbvh.ray_cast(p3 - d * .012, d, .04)
                    if h[0] is not None and (best is None or h[3] < best[3]): best = h
                if best is None: continue
                ct = capT[best[2]]; bc = bary(best[0], *[P[lv(i)] for i in ct])
                if bc is None: continue
                cuv = sum((np.array(uvl[i].uv) * w for i, w in zip(ct, bc)), np.zeros(2)) * R
                cx, cy = int(np.clip(cuv[0], 0, R - 1)), int(np.clip(cuv[1], 0, R - 1))
                for m, (im, px) in maps.items(): px[y, x] = px[cy, cx]
                hit[y, x] = True
    ring = hit & ~(np.roll(hit, 1, 0) & np.roll(hit, -1, 0) & np.roll(hit, 1, 1) & np.roll(hit, -1, 1))   # 1-texel seam round each patch
    maps["A"][1][ring, :3] *= .55
    for m, (im, px) in maps.items(): im.pixels.foreach_set(px.ravel()); im.filepath_raw = f"{dst}/PL_UnderSuit_{m}.png"; im.file_format = "PNG"; im.save()
    print("CAP BAKE", r, "texels", int(hit.sum()), "seam", int(ring.sum()))
bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
bmesh.ops.delete(bm, geom=[bm.verts[i] for i in CAPV], context="VERTS"); bm.to_mesh(me); me.update()
print("CAPS DELETED", len(CAPV), "verts; tris now", sum(len(p.vertices) - 2 for p in me.polygons))
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("CAP BAKE SAVED", OUT)
