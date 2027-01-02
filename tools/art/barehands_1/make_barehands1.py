# BAREHANDS-1 (director 2 Jan: "Yes start bare hand too. So we need equivalent slot. For hand too."): he starts bare-handed as well as
# barefoot; gloves become hand-slot gear. This builds PL_BareHands (body skin, like PL_BareFeet) and renames the old gloves to a lasting
# gear name (PL_Gloves_01, HANDS.GLOVES.KNIT_01: the first hand-slot item; mesh, weights and maps untouched).
#   * geometry: the CC0 MakeHuman hm08 left hand on our wrist with its CC0 weights mapped to the Mixamo bones (hand_mh.mh_full, the same
#     source and bones as the gloves), reduced by collapse to HB_T tris (knuckles, finger joints, nail beds keep their shape), NOT fattened;
#     mirrored for the right hand (shared UVs), cut 65 mm up the forearm so the edge sits 24-34 mm inside the sleeve;
#   * skin: the same CC0 MakeHuman skin photo as the feet, carried from the fitted hm08 surface's own UVs (nails come with the photo),
#     tone matched to PL_BareFeet_A (per-channel median), cold redness on the knuckles and fingertips, a little grime in the creases;
#   * maps: 256 px (hands sit close to the camera on the rifle; one set shared by both hands), A / N / MS / T (T = 0: skin does not tint).
# Run: blender -b <suit blend> -P make_barehands1.py -- <work dir>
import bpy, bmesh, sys, os, json, math, numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
sys.path.insert(0, "D:/Game Dev/Dopamine Factory/tools/art/body_2k_1")
import hand_mh, mh_base
def imread(f):                                                             # Blender has no PIL: load through bpy, rows top-down like a photo
    im = bpy.data.images.load(f); a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a)
    return a.reshape(im.size[1], im.size[0], 4)[::-1, :, :3].astype(float)
WK = sys.argv[sys.argv.index("--") + 1]; TEX = WK + "/tex"; os.makedirs(TEX, exist_ok=True)
TS = int(os.environ.get("HB_TS", "256")); HB_T = int(os.environ.get("HB_T", "520"))
SKIN = "D:/Game Dev/art-out/body-own-1/src/mh_skins/middleage_lightskinned_male_diffuse.png"
FEET_A = "D:/Game Dev/art-out/body-own-1/us6/tex/PL_BareFeet_A.png"
sc = bpy.context.scene; ARM = bpy.data.objects["Armature"]; col = sc.collection
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
# ---- source hand + guide (the fitted hm08 body mesh stays as an orphan datablock after mh_full: same polygon order as base.obj 'body')
hand_mh.CUT = float(os.environ.get("HB_CUT", ".065"))                                  # 65 mm up the forearm: 24-34 mm inside the sleeve (35 mm left 3 mm; 100 mm pushed through the tight upper sleeve)
mh, L = hand_mh.mh_full(col, ARM, "Left"); body = bpy.data.meshes["MHbody"]
vt, fu, grp = [], [], None
for ln in open(mh_base.SRC + "base.obj", encoding="utf8"):
    if ln.startswith("vt "): vt.append([float(c) for c in ln.split()[1:3]])
    elif ln.startswith("g "): grp = ln.split()[1]
    elif ln.startswith("f ") and grp == "body": fu.append([int(p.split("/")[1]) - 1 for p in ln.split()[1:]])
hb = bmesh.new(); hb.from_mesh(mh.data); HB = BVHTree.FromBMesh(hb)
GP, GU = [], []
for i, p in enumerate(body.polygons):
    c = p.center
    if HB.find_nearest(c, .03)[0] is None: continue
    vs, us = list(p.vertices), fu[i]
    for k in range(1, len(vs) - 1):
        GP.append([body.vertices[j].co.copy() for j in (vs[0], vs[k], vs[k + 1])]); GU.append([vt[j] for j in (us[0], us[k], us[k + 1])])
GB = BVHTree.FromPolygons([q for t in GP for q in t], [(3 * i, 3 * i + 1, 3 * i + 2) for i in range(len(GP))])
print("GUIDE tris", len(GP))
# ---- reduce
h = hand_mh.reduce_tool(col, mh, HB_T, "PL_BareHands"); h.modifiers.clear()
me = h.data; me.polygons.foreach_set("use_smooth", [True] * len(me.polygons))
# wrist edge: how far inside the sleeve? (suit sleeve end along the forearm axis)
SU = bpy.data.objects["PL_UnderSuit"]; mw = ARM.matrix_world
W0 = mw @ ARM.data.bones["mixamorig:LeftHand"].head_local; A2 = (mw @ ARM.data.bones["mixamorig:LeftHandIndex2"].head_local - W0).normalized()
FA = (W0 - mw @ ARM.data.bones["mixamorig:LeftForeArm"].head_local).normalized()
sl = [((SU.matrix_world @ v.co) - W0).dot(FA) for v in SU.data.vertices if ((SU.matrix_world @ v.co) - W0).cross(FA).length < .06 and ((SU.matrix_world @ v.co) - W0).dot(FA) > -.12]
he = [((h.matrix_world @ v.co) - W0).dot(FA) for v in me.vertices]
print("SEAM sleeve end along forearm mm", round(max(sl) * 1000, 1), "hand edge mm", round(min(he) * 1000, 1), "overlap mm", round((max(sl) - min(he)) * 1000, 1))
# ---- UVs: one island set for the left hand, packed
bpy.context.view_layer.objects.active = h; h.select_set(True)
for o in bpy.context.selected_objects:
    if o is not h: o.select_set(False)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=.02, area_weight=0.0, scale_to_bounds=True)
bpy.ops.uv.pack_islands(margin=.015); bpy.ops.object.mode_set(mode="OBJECT")
uvl = me.uv_layers.active.data
# ---- paint
ph = imread(SKIN); PH, PW = ph.shape[:2]
col_ = np.zeros((TS, TS, 3)); hit = np.zeros((TS, TS), bool); pos = np.zeros((TS, TS, 3)); nrm = np.zeros((TS, TS, 3))
P = [v.co.copy() for v in me.vertices]; N_ = [v.normal.copy() for v in me.vertices]
def bary(p, a, b, c):
    v0, v1, v2 = b - a, c - a, p - a; d00, d01, d11, d20, d21 = v0.dot(v0), v0.dot(v1), v1.dot(v1), v2.dot(v0), v2.dot(v1); dn = d00 * d11 - d01 * d01
    if abs(dn) < 1e-16: return (1 / 3, 1 / 3, 1 / 3)
    v = (d11 * d20 - d01 * d21) / dn; w = (d00 * d21 - d01 * d20) / dn; return (1 - v - w, v, w)
for poly in me.polygons:
    li = list(poly.loop_indices)
    for k in range(1, len(li) - 1):
        t = (li[0], li[k], li[k + 1]); vi = [me.loops[x].vertex_index for x in t]
        uv = [np.array(uvl[x].uv) * TS for x in t]; x0, y0 = np.floor(np.min(uv, 0)).astype(int) - 1; x1, y1 = np.ceil(np.max(uv, 0)).astype(int) + 1
        A_ = uv[1] - uv[0]; B_ = uv[2] - uv[0]; den = A_[0] * B_[1] - A_[1] * B_[0]
        if abs(den) < 1e-12: continue
        for y in range(max(0, y0), min(TS, y1 + 1)):
            for x in range(max(0, x0), min(TS, x1 + 1)):
                q = np.array((x + .5, y + .5)) - uv[0]; s = (q[0] * B_[1] - q[1] * B_[0]) / den; u = (A_[0] * q[1] - A_[1] * q[0]) / den
                e = .6 / max(1.0, math.sqrt(abs(den)))                                                     # dilate by ~1 texel so edges have no seams
                if s < -e or u < -e or s + u > 1 + e: continue
                s_, u_ = min(max(s, 0), 1), min(max(u, 0), 1)
                p3 = P[vi[0]] + (P[vi[1]] - P[vi[0]]) * s_ + (P[vi[2]] - P[vi[0]]) * u_; n3 = (N_[vi[0]] * (1 - s_ - u_) + N_[vi[1]] * s_ + N_[vi[2]] * u_).normalized()
                g = GB.find_nearest(p3)
                if g[0] is None: continue
                gi = g[2]; b3 = bary(g[0], *GP[gi]); gu = sum((np.array(GU[gi][j]) * b3[j] for j in range(3)), np.zeros(2))
                px = ph[int(np.clip((1 - gu[1]) * PH, 0, PH - 1)), int(np.clip(gu[0] * PW, 0, PW - 1))]
                col_[y, x] = px; hit[y, x] = True; pos[y, x] = p3; nrm[y, x] = n3
# fill empty texels (outside islands) with the mean so mip/nearest never shows black
col_[~hit] = col_[hit].mean(0)
# tone match to the feet (per channel median of the feet skin texels)
fa = imread(FEET_A); fm = fa.reshape(-1, 3); fm = fm[(fm.sum(1) > .3)]
k = np.median(fm, 0) / np.median(col_[hit], 0); col_ = np.clip(col_ * k, 0, 1); print("TONE feet/hand median ratio", np.round(k, 3))
# cold redness: knuckles (back of hand near K2..K5 and finger joints) and fingertips; grime in the palm creases
def near(pts, r):
    d = np.full((TS, TS), 9.0)
    for p in pts: d = np.minimum(d, np.linalg.norm(pos - np.array(p), axis=2))
    return np.clip(1 - d / r, 0, 1) * hit
back = np.array(list((L["K2"] - L["W"]).cross(L["K5"] - L["W"]).normalized()))   # normal of the back of the hand (sign checked below)
if np.dot(back, np.array(list(N_[0]))) == 0: pass
kn = [L["K%d" % f] for f in (2, 3, 4, 5)] + [L["P%d" % f] for f in (2, 3, 4, 5)] + [L["D%d" % f] for f in (2, 3, 4, 5)] + [L["t2"], L["t3"]]
tips = [L["T%d" % f] for f in (2, 3, 4, 5)] + [L["t4"]]
side = np.clip(np.einsum("ijk,k->ij", nrm, back) * (1 if (L["K3"] - L["W"]).cross(L["K5"] - L["W"]).dot(V(back)) >= 0 else -1), -1, 1)
red = np.clip(.75 * near(kn, .011) * np.clip(side + .3, 0, 1) + .9 * near(tips, .016), 0, 1)
RED = np.array([.62, .30, .28]); col_ = col_ * (1 - .45 * red[..., None]) + (col_ * RED / RED.mean() * col_.mean()) * (.45 * red[..., None])
rng = np.random.default_rng(5); n1 = rng.random((TS, TS))
grime = hit & (side < -.2) & (n1 > .55); col_[grime] *= .88
col_[hit] *= (.94 + .12 * n1[hit])[:, None]                                                           # a little texel noise so it is not clean
# normal: tangent flat + high-pass of the photo luminance (nail edges, knuckle creases) at low strength
lum = col_.mean(2); hp = lum - (np.roll(lum, 1, 0) + np.roll(lum, -1, 0) + np.roll(lum, 1, 1) + np.roll(lum, -1, 1)) / 4
gx = np.roll(lum, -1, 1) - np.roll(lum, 1, 1); gy = np.roll(lum, -1, 0) - np.roll(lum, 1, 0)
nm = np.dstack([-gx * 1.2, -gy * 1.2, np.ones((TS, TS))]); nm /= np.linalg.norm(nm, axis=2, keepdims=True)
sm = np.full((TS, TS), .44); sm[red > .5] = .48                                    # feet base smoothness is .44 (same skin material)
nailish = near(tips, .009) * np.clip(side + .2, 0, 1) > .35; sm[nailish] = .62
def save(a, nm_, alpha=None, lin=True):
    img = np.ones((TS, TS, 4), np.float32); img[..., :3] = a if a.ndim == 3 else a[..., None]
    if alpha is not None: img[..., 3] = alpha
    im = bpy.data.images.new(nm_, TS, TS, alpha=True)
    if lin: im.colorspace_settings.name = "Non-Color"
    im.pixels.foreach_set(np.clip(img, 0, 1).ravel()); im.filepath_raw = f"{TEX}/{nm_}.png"; im.file_format = "PNG"; im.save()
save(col_, "PL_BareHands_A", lin=False); save(nm * .5 + .5, "PL_BareHands_N"); save(np.zeros((TS, TS, 3)), "PL_BareHands_MS", alpha=sm); save(np.zeros((TS, TS, 3)), "PL_BareHands_T")
# ---- material like the feet's (same node layout, new images)
fmat = bpy.data.objects["PL_BareFeet"].data.materials[0]; mat = fmat.copy(); mat.name = "PL_BareHands"
for nd in mat.node_tree.nodes:
    if nd.type == "TEX_IMAGE" and nd.image:
        s = os.path.basename(nd.image.filepath).replace("PL_BareFeet", "PL_BareHands"); cs = nd.image.colorspace_settings.name
        nd.image = bpy.data.images.load(f"{TEX}/{s}"); nd.image.colorspace_settings.name = cs; nd.interpolation = "Closest"
me.materials.clear(); me.materials.append(mat)
# ---- mirror to the right hand (same UVs), join
r = h.copy(); r.data = me.copy(); col.objects.link(r)
for v in r.data.vertices: v.co.x = -v.co.x
bm = bmesh.new(); bm.from_mesh(r.data); bmesh.ops.reverse_faces(bm, faces=bm.faces[:]); bm.to_mesh(r.data); bm.free()
for vg in r.vertex_groups: vg.name = vg.name.replace("Left", "Right")
bpy.ops.object.select_all(action="DESELECT"); h.select_set(True); r.select_set(True); bpy.context.view_layer.objects.active = h; bpy.ops.object.join()
h.name = "PL_BareHands"; h.data.name = "PL_BareHands"
# ---- taper: the suit's forearm is coarse (~30 verts a side, not mirror-symmetric: the right sleeve ends 9 mm higher than the left, cuff
# crumpled inward), so the forearm's cut ring showed beside the cuff. Inside the sleeve the forearm narrows toward its section centre:
# from 4 mm above each side's own sleeve end, to 70 % radius 20 mm further up; then any skin vert there still outside the sleeve is pulled to 3 mm under it. Skin below the sleeve end is untouched.
hw = h.matrix_world; hi = hw.inverted(); moved = {}; tucked = {}
sb = bmesh.new(); sb.from_mesh(SU.data); sb.transform(SU.matrix_world); ST_ = BVHTree.FromBMesh(sb)
for s in ("Left", "Right"):
    Wb = mw @ ARM.data.bones[f"mixamorig:{s}Hand"].head_local; Fb = (Wb - mw @ ARM.data.bones[f"mixamorig:{s}ForeArm"].head_local).normalized()
    se = max(((SU.matrix_world @ v.co) - Wb).dot(Fb) for v in SU.data.vertices if -.15 < ((SU.matrix_world @ v.co) - Wb).dot(Fb) < 0 and ((SU.matrix_world @ v.co) - Wb).cross(Fb).length < .06)
    gi = {vg.index for vg in h.vertex_groups if s in vg.name}
    vs = [v for v in h.data.vertices if sum(g.weight for g in v.groups if g.group in gi) > .5 and ((hw @ v.co) - Wb).dot(Fb) < se - .004]
    if not vs: continue
    cen = sum((hw @ v.co for v in vs), V()) / len(vs)
    for v in vs:
        p3 = hw @ v.co; d = (p3 - Wb).dot(Fb); ax = cen + Fb * (d - (cen - Wb).dot(Fb)); k_ = min(1.0, (se - .004 - d) / .020); k_ = k_ * k_ * (3 - 2 * k_)
        v.co = hi @ (ax + (p3 - ax) * (1 - .30 * k_))
        q3 = hw @ v.co; sp = ST_.find_nearest(q3)[0]                                                     # tuck: outside = farther from the axis than the nearest sleeve point
        if sp is not None:
            rs = (sp - ax) - Fb * (sp - ax).dot(Fb); rq = q3 - ax
            if rq.length > rs.length - .003: v.co = hi @ (ax + rq.normalized() * max(.005, rs.length - .003)); tucked[s] = tucked.get(s, 0) + 1
    moved[s] = (round(se * 1000, 1), len(vs))
print("TAPER sleeve end mm / verts", moved, "tucked", tucked)
# ---- cuff lift (suit edit): a few sleeve-cuff verts crumple inward (13-18 mm from the axis) and cut into the now bare skin; any suit vert
# within 20 mm of the sleeve end that sits under or within 2 mm of the skin (ray from the forearm section's centre) is pushed out to 2 mm over it.
hb_ = bmesh.new(); hb_.from_mesh(h.data); hb_.transform(hw); HT_ = BVHTree.FromBMesh(hb_); lift = {}; smw = SU.matrix_world; smi = smw.inverted()
for s in ("Left", "Right"):
    Wb = mw @ ARM.data.bones[f"mixamorig:{s}Hand"].head_local; Fb = (Wb - mw @ ARM.data.bones[f"mixamorig:{s}ForeArm"].head_local).normalized()
    gi = {vg.index for vg in h.vertex_groups if s in vg.name}
    hv = [hw @ v.co for v in h.data.vertices if sum(g.weight for g in v.groups if g.group in gi) > .5 and -.06 < ((hw @ v.co) - Wb).dot(Fb) < 0]
    cen = sum(hv, V()) / len(hv); se = moved[s][0] / 1000; n = 0; mx = 0.0
    for v in SU.data.vertices:
        p3 = smw @ v.co; d = (p3 - Wb).dot(Fb)
        if not (se - .020 < d <= se + .0005) or (p3 - Wb).cross(Fb).length > .07: continue
        ax = cen + Fb * (d - (cen - Wb).dot(Fb)); r = p3 - ax; L_ = r.length; r.normalize()
        hit = HT_.ray_cast(ax, r, .1)
        if hit[0] is None: continue
        sk = (hit[0] - ax).length
        if L_ < sk + .002: v.co = smi @ (ax + r * (sk + .002)); n += 1; mx = max(mx, (sk + .002 - L_) * 1000)
    lift[s] = (n, round(mx, 1))
print("CUFFLIFT suit verts moved / max mm", lift)
h.parent = ARM; h.matrix_parent_inverse = ARM.matrix_world.inverted(); md = h.modifiers.new("Armature", "ARMATURE"); md.object = ARM
bpy.data.objects.remove(mh)
# ---- gloves: lasting gear name, first hand-slot item
g = bpy.data.objects["PL_UnderHands"]; g.name = "PL_Gloves_01"; g.data.name = "PL_Gloves_01"; g["gear_id"] = "HANDS.GLOVES.KNIT_01"; g["per_player"] = True; g["slot"] = "HANDS"
tr = sum(len(p.vertices) - 2 for p in h.data.polygons)
F = {"name": "PL_BareHands", "tris": tr, "verts": len(h.data.vertices), "texture": f"{TS}x{TS} A/N/MS/T, both hands share one set (mirrored UVs)",
     "bones": sorted(vg.name for vg in h.vertex_groups), "gloves": {"name": "PL_Gloves_01", "gear_id": "HANDS.GLOVES.KNIT_01", "slot": "HANDS", "was": "PL_UnderHands"}}
json.dump(F, open(WK + "/BAREHANDS_facts.json", "w"), indent=1); print("HANDS", json.dumps(F))
bpy.ops.wm.save_as_mainfile(filepath=WK + "/Suit_bh1.blend", copy=True); print("HANDS SAVED")
