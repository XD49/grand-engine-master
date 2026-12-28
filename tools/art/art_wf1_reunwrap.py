# ART-1 WF-1: new art workflow test (director "Agree with new art workflow", 9 Dec). One model folder in, a clean re-textured model out.
#   1. Source = the model's s1_v01 .blend geometry + the RAW Tripo segment textures (no 16-colour step anywhere): the raw part
#      textures are re-packed into a 4x atlas on the exact v01 slot layout (numbers.json atlas.part_slots), so the old UVs read them.
#   2. Re-unwrap: Smart UV Project (one UV space for all kept meshes, even texel density) + pack -> new UV layer "UVMap" (old -> "UV_tripo").
#   3. Bake old UV -> new UV into a 1024 master (Cycles EMIT bake of the base colour; Cycles is used for this bake only).
#   4. Value fix by per-texel world position + normal (rasterised from the new UVs): steel lifted to mid grey (linear ~0.28),
#      brick below brick_z, the baked Tripo snow blotches removed, clean snow only on up-facing texels, fire kept (emission mask).
#   5. Downsize the master with a box (area) filter to 512 / 256 / 128 (never baked small); emission mask at half the albedo size.
#   6. Details = separate hand-built parts appended from another .blend (their own clean UVs + small texture), steel tiles lifted too.
#   7. Everything BILINEAR. Exports <Name>_wf1.fbx (atlas <pick>) + .blend, all PNG sizes, numbers.json (texels/m per size, minutes).
# blender -b --python art_wf1_reunwrap.py -- <model dir> [src=s1_v01] [out=<model dir>/wf1] [pick=256] [drop=a,b] [brick_z=]
#        [details=<blend>] [detail_objs=a,b] [compare=<blend of the old version>] [render=1]
import bpy, bmesh, sys, os, math, json, glob, time
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from art_rigid_common import _pixels
from mathutils import Vector, Matrix

T0 = time.time(); TM = {}; _t = [time.time()]
def lap(k): TM[k] = round((time.time() - _t[0]) / 60, 2); _t[0] = time.time(); print("STEP", k, TM[k], "min")
a = sys.argv[sys.argv.index("--") + 1:]; MD = os.path.abspath(a[0]); NAME = os.path.basename(MD.rstrip("/\\"))
KV = dict(x.split("=", 1) for x in a[1:]); SRC = KV.get("src", "s1_v01"); OUT = os.path.abspath(KV.get("out", os.path.join(MD, "wf1")))
PICK = int(KV.get("pick", 256)); DROP = [x for x in KV.get("drop", "").split(",") if x]; BZ = float(KV["brick_z"]) if KV.get("brick_z") else None
for k_ in ("details", "compare"):
    if KV.get(k_): KV[k_] = os.path.abspath(KV[k_])
MARG = float(KV.get("margin", 0.002)); ANG = float(KV.get("angle", 66)); WELD = float(KV.get("weld", 0.001))
RENDER = KV.get("render", "1") != "0"; os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True); R = math.radians
V = KV.get("v", "wf1"); MASTER = int(KV.get("master", 1024))
UNEVEN = KV.get("uneven") == "1"                                            # home heat slot recipe (bottom slot first)
SSTR = [7.5, 4.4, 6.2, 2.6, 5.0]; SLEN = [1.0, 0.80, 0.93, 0.58, 0.72]; SOFF = [0.0, 0.018, -0.008, -0.030, 0.014]
SSOOT = [0.35, 0.75, 0.45, 1.0, 0.30]; SDRIFT = [0.0, 0.04, -0.03, 0.10, 0.0]; SCALE = 4
srcblend = os.path.join(MD, SRC, f"{NAME}_{SRC}.blend"); nums = json.load(open(os.path.join(MD, SRC, f"{NAME}_{SRC}_numbers.json")))
N0 = nums["atlas"]["N"]; SLOTS = {int(k): v for k, v in nums["atlas"]["part_slots"].items()}
glb = sorted(glob.glob(os.path.join(MD, "tripo_v01", "seg", "tripo-out", "*", "model.glb")))[0]
bpy.ops.wm.open_mainfile(filepath=srcblend)
sc = bpy.context.scene
for nm in DROP:
    if nm in bpy.data.objects: bpy.data.objects.remove(bpy.data.objects[nm], do_unlink=True)
MESHES = [o for o in bpy.data.objects if o.type == 'MESH']
root = [o for o in bpy.data.objects if o.parent is None and o.type == 'EMPTY'][0]
old_img = [n.image for o in MESHES for n in o.active_material.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image and "emit" not in n.image.name.lower() and "out" not in n.image.name.lower()][0]

# ---------------- 1. raw Tripo textures -> 4x atlas on the v01 slot layout
before = set(bpy.data.objects); bpy.ops.import_scene.gltf(filepath=glb); new = [o for o in bpy.data.objects if o not in before]
raw = {}
for o in new:
    if o.type == 'MESH':
        try: pid = int(o.name.rsplit("_", 1)[1])
        except ValueError: continue
        raw[pid] = [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]
for o in new: bpy.data.objects.remove(o, do_unlink=True)
HR = N0 * SCALE
base = _pixels(old_img)                                                    # fallback for texels outside part slots (extra tiles)
A = np.kron(base, np.ones((SCALE, SCALE, 1), np.float32))
def sample(P, cx, cy):
    h, w = P.shape[:2]; x = np.clip(cx * (w - 1), 0, w - 1); y = np.clip(cy * (h - 1), 0, h - 1)
    x0 = np.floor(x).astype(int); y0 = np.floor(y).astype(int); x1 = np.minimum(x0 + 1, w - 1); y1 = np.minimum(y0 + 1, h - 1); fx = (x - x0)[..., None]; fy = (y - y0)[..., None]
    return (P[y0, x0] * (1 - fx) + P[y0, x1] * fx) * (1 - fy) + (P[y1, x0] * (1 - fx) + P[y1, x1] * fx) * fy
for pid, (x, y, s) in SLOTS.items():
    if pid not in raw: continue
    P = _pixels(raw[pid]); px = np.arange(x * SCALE, (x + s) * SCALE); py = np.arange(y * SCALE, (y + s) * SCALE)
    cx = ((px + 0.5) / SCALE - x - 0.5) / max(s - 1, 1); cy = ((py + 0.5) / SCALE - y - 0.5) / max(s - 1, 1)
    CX, CY = np.meshgrid(cx, cy); A[py[0]:py[-1] + 1, px[0]:px[-1] + 1] = sample(P, CX, CY)
A[..., 3] = 1
hr_img = bpy.data.images.new(f"{NAME}_raw_{HR}", HR, HR, alpha=False); hr_img.pixels.foreach_set(A.ravel())
hr_img.filepath_raw = os.path.join(OUT, f"{NAME}_{V}_raw_tripo_{HR}.png"); hr_img.file_format = 'PNG'; hr_img.save()
print("RAW parts", len(raw), "of", len(SLOTS)); lap("1_raw_atlas")

# ---------------- 2. re-unwrap (all kept meshes in one UV space)
OLDUV = {}; WELDED = 0
for o in MESHES:                                                           # Tripo splits verts at every seam: weld so islands can grow
    bm = bmesh.new(); bm.from_mesh(o.data); n0 = len(bm.verts); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=WELD)
    WELDED += n0 - len(bm.verts); bm.to_mesh(o.data); bm.free()
for o in MESHES:
    uvs = o.data.uv_layers; keep = uvs.active; keep.name = "UV_tripo"; OLDUV[o.name] = keep.name
    nu = uvs.new(name="UVMap"); uvs.active = nu; nu.active_render = True
bpy.ops.object.select_all(action='DESELECT')
for o in MESHES: o.select_set(True)
bpy.context.view_layer.objects.active = MESHES[0]
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(angle_limit=R(ANG), island_margin=MARG, area_weight=0.0, correct_aspect=True, scale_to_bounds=False)
bpy.ops.uv.pack_islands(rotate=True, margin=MARG, shape_method='CONCAVE')
bpy.ops.object.mode_set(mode='OBJECT')
# islands + coverage + texel density
uv_area = 0.0; surf = 0.0; n_isl = 0
for o in MESHES:
    me = o.data; me.calc_loop_triangles(); uv = me.uv_layers["UVMap"].data; mw = o.matrix_world
    for t in me.loop_triangles:
        (u0, v0), (u1, v1), (u2, v2) = [uv[l].uv for l in t.loops]; uv_area += abs((u1 - u0) * (v2 - v0) - (u2 - u0) * (v1 - v0)) / 2
        p = [mw @ me.vertices[i].co for i in t.vertices]; surf += ((p[1] - p[0]).cross(p[2] - p[0])).length / 2
    bm = bmesh.new(); bm.from_mesh(me); lay = bm.loops.layers.uv["UVMap"]; seen = set()
    for f in bm.faces:
        if f.index in seen: continue
        n_isl += 1; stack = [f]; seen.add(f.index)
        while stack:
            g = stack.pop()
            for e in g.edges:
                for h in e.link_faces:
                    if h.index in seen: continue
                    l1 = [l for l in g.loops if l.edge == e][0]; l2 = [l for l in h.loops if l.edge == e][0]
                    if (l1[lay].uv - l2.link_loop_next[lay].uv).length < 1e-5 and (l1.link_loop_next[lay].uv - l2[lay].uv).length < 1e-5:
                        seen.add(h.index); stack.append(h)
    bm.free()
TPM = {n: round(n * math.sqrt(uv_area / surf), 1) for n in (128, 256, 512, 1024, 2048)}
print("WELDED", WELDED, "UV islands", n_isl, "uv cover", round(uv_area, 3), "surface m2", round(surf, 2), "texels/m", TPM); lap("2_unwrap")

# ---------------- 2b. optional: the original Tripo FBX (one 2048 texture) as the bake source, aligned onto our mesh
SRCO = None; SRCINFO = {}
if KV.get("srcfbx"):
    from mathutils.kdtree import KDTree
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.abspath(KV["srcfbx"])); new = [o for o in bpy.data.objects if o not in before]
    SRCO = [o for o in new if o.type == 'MESH'][0]; mw_ = SRCO.matrix_world.copy(); SRCO.parent = None; SRCO.data.transform(mw_); SRCO.matrix_world = Matrix()
    for o in new:
        if o is not SRCO: bpy.data.objects.remove(o, do_unlink=True)
    BV = np.concatenate([np.array([o.matrix_world @ v.co for v in o.data.vertices]) for o in MESHES]); SV0 = np.array([v.co[:] for v in SRCO.data.vertices])
    kd = KDTree(len(BV))
    for i, q in enumerate(BV): kd.insert(q, i)
    kd.balance(); best = None
    for k in range(4):
        a_ = k * math.pi / 2; Rz = np.array([[math.cos(a_), -math.sin(a_), 0], [math.sin(a_), math.cos(a_), 0], [0, 0, 1]])
        S_ = SV0 @ Rz.T; sc_k = np.ptp(BV[:, 2]) / np.ptp(S_[:, 2]); S_ = S_ * sc_k; S_ += (BV.min(0) + BV.max(0)) / 2 - (S_.min(0) + S_.max(0)) / 2
        d_ = float(np.mean([kd.find(q)[2] for q in S_[::5]]))
        if best is None or d_ < best[0]: best = (d_, k, S_)
    for v, q in zip(SRCO.data.vertices, best[2]): v.co = q
    SRCO.data.update(); SRCO.data.calc_loop_triangles()
    SM = SRCO.active_material; simg = [n.image for n in SM.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0]
    for n in SM.node_tree.nodes:
        if n.type == 'TEX_IMAGE': n.interpolation = 'Linear'
    SRCINFO = dict(tris=len(SRCO.data.loop_triangles), texture=list(simg.size), rot_deg=best[1] * 90, fit_mean_m=round(best[0], 4),
                   fbx_MB=round(os.path.getsize(os.path.abspath(KV["srcfbx"])) / 1e6, 2))
    SEM = bpy.data.materials.new("WF_srcemit"); SEM.use_nodes = True; snt = SEM.node_tree
    for n in list(snt.nodes): snt.nodes.remove(n)
    stx = snt.nodes.new("ShaderNodeTexImage"); stx.image = simg; stx.interpolation = 'Linear'; sem = snt.nodes.new("ShaderNodeEmission"); sout = snt.nodes.new("ShaderNodeOutputMaterial")
    snt.links.new(stx.outputs[0], sem.inputs[0]); snt.links.new(sem.outputs[0], sout.inputs[0]); SRCO.material_slots[0].material = SEM
    print("SRC", json.dumps(SRCINFO))

# ---------------- 3. bake old UV (raw 4x atlas) -> new UV, 1024 master, EMIT bake of the colour
master = bpy.data.images.new(f"{NAME}_master", MASTER, MASTER, alpha=False)
BM = bpy.data.materials.new("WF_bake"); BM.use_nodes = True; nt = BM.node_tree
for n in list(nt.nodes): nt.nodes.remove(n)
uvn = nt.nodes.new("ShaderNodeUVMap"); uvn.uv_map = "UV_tripo"
tx = nt.nodes.new("ShaderNodeTexImage"); tx.image = hr_img; tx.interpolation = 'Linear'; nt.links.new(uvn.outputs[0], tx.inputs[0])
em = nt.nodes.new("ShaderNodeEmission"); nt.links.new(tx.outputs[0], em.inputs[0]); outn = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(em.outputs[0], outn.inputs[0])
tgt = nt.nodes.new("ShaderNodeTexImage"); tgt.image = master; nt.nodes.active = tgt
keep_mats = {o.name: [s.material for s in o.material_slots] for o in MESHES}
for o in MESHES:
    for s in o.material_slots: s.material = BM
bpy.ops.object.select_all(action='DESELECT')
for o in MESHES: o.select_set(True)
bpy.context.view_layer.objects.active = MESHES[0]
sc.render.engine = 'CYCLES'; sc.cycles.samples = 4; sc.cycles.device = 'CPU'
sc.render.bake.margin = 6; sc.render.bake.margin_type = 'EXTEND'; sc.render.bake.use_clear = True
if SRCO is not None:                                                        # selected-to-active from the original model
    SRCO.select_set(True); bpy.context.view_layer.objects.active = MESHES[0]
    bpy.ops.object.bake(type='EMIT', margin=6, use_selected_to_active=True, cage_extrusion=0.02, max_ray_distance=0.06)
    SRCO.select_set(False); SRCO.hide_render = True; SRCO.material_slots[0].material = SM
else:
    bpy.ops.object.bake(type='EMIT', margin=6)
M = np.empty(MASTER * MASTER * 4, np.float32); master.pixels.foreach_get(M); M = M.reshape(MASTER, MASTER, 4)
master.filepath_raw = os.path.join(OUT, f"{NAME}_{V}_master_raw_{MASTER}.png"); master.file_format = 'PNG'; master.save()
AOK = float(KV.get("ao", 0))                                                # crevice darkening (AO multiply), 0 = off
AO = np.ones((MASTER, MASTER), np.float32)
if AOK > 0:
    aoi = bpy.data.images.new(f"{NAME}_ao", MASTER, MASTER, alpha=False); tgt.image = aoi; sc.cycles.samples = 24
    bpy.ops.object.bake(type='AO', margin=6); A_ = np.empty(MASTER * MASTER * 4, np.float32); aoi.pixels.foreach_get(A_); AO = A_.reshape(MASTER, MASTER, 4)[..., 0]
    aoi.filepath_raw = os.path.join(OUT, f"{NAME}_{V}_ao_{MASTER}.png"); aoi.file_format = 'PNG'; aoi.save()
lap("3_bake")

# ---------------- 4. value fix by world position + normal per texel (rasterised from the new UVs)
POS = np.zeros((MASTER, MASTER, 3), np.float32); NZ = np.full((MASTER, MASTER), -2.0, np.float32); COV = np.zeros((MASTER, MASTER), bool)
for o in MESHES:
    me = o.data; uv = me.uv_layers["UVMap"].data; mw = o.matrix_world; n3 = mw.to_3x3()
    VW = np.array([mw @ v.co for v in me.vertices], np.float64)
    for t in me.loop_triangles:
        W = VW[list(t.vertices)]; nz = (n3 @ t.normal).normalized().z; U = np.array([uv[l].uv[:] for l in t.loops]) * MASTER
        x0, y0 = np.floor(U.min(0)).astype(int) - 1; x1, y1 = np.ceil(U.max(0)).astype(int) + 1
        xs, ys = np.meshgrid(np.arange(max(x0, 0), min(x1, MASTER)), np.arange(max(y0, 0), min(y1, MASTER)))
        if xs.size == 0: continue
        Pp = np.stack([xs.ravel() + 0.5, ys.ravel() + 0.5], 1)
        Tm = np.array([[U[0, 0] - U[2, 0], U[1, 0] - U[2, 0]], [U[0, 1] - U[2, 1], U[1, 1] - U[2, 1]]])
        if abs(np.linalg.det(Tm)) < 1e-10: continue
        l12 = np.linalg.solve(Tm, (Pp - U[2]).T).T; bc = np.column_stack([l12, 1 - l12.sum(1)])
        ok = (bc > -1.0 / max(4.0, float(np.ptp(U, 0).max()))).all(1)
        X = xs.ravel()[ok]; Y = ys.ravel()[ok]
        if len(X) == 0: continue
        POS[Y, X] = bc[ok] @ W; NZ[Y, X] = nz; COV[Y, X] = True
lin = M[..., :3] ** 2.2                                                     # 8-bit sRGB buffers hold display values
LC = np.array([0.2126, 0.7152, 0.0722], np.float32); L = lin @ LC + 1e-5
srgb = M[..., :3]; sat = srgb.max(-1) - srgb.min(-1)
FLUE = None; flue_m = np.zeros((MASTER, MASTER), bool)
if KV.get("flue") == "1":                                                   # chimney mouth = the highest vertex ring
    VV = np.concatenate([np.array([o.matrix_world @ v.co for v in o.data.vertices]) for o in MESHES]); ZT = float(VV[:, 2].max())
    ring = VV[VV[:, 2] > ZT - 0.004]; c0 = ring[:, :2].mean(0); d_ = np.linalg.norm(ring[:, :2] - c0, axis=1)
    inner = ring[d_ < d_.min() + 0.03]; FC = inner[:, :2].mean(0); RIN = float(np.linalg.norm(inner[:, :2] - FC, axis=1).mean())
    FLUE = (FC, ZT, RIN, inner)
    rr_ = np.linalg.norm(POS[..., :2] - FC, axis=-1)
    flue_m = COV & (((POS[..., 2] > ZT - 0.11) & (rr_ < RIN + 0.10)) | ((POS[..., 2] > ZT - 0.6) & (rr_ < RIN - 0.01)))   # rim band + anything inside the mouth
    print("FLUE centre", FC.round(3), "rim z", round(ZT, 3), "inner r", round(RIN, 3))
fire = COV & (srgb[..., 0] > 0.30) & (srgb[..., 0] > 1.45 * srgb[..., 1]) & (srgb[..., 0] > 1.8 * srgb[..., 2]) & ~flue_m
up = COV & ~fire & (NZ > 0.55)
blot = COV & ~fire & ~up & (srgb @ np.array([0.3, 0.59, 0.11]) > 0.58) & (sat < 0.10)            # baked Tripo snow on walls
brick = COV & ~fire & (POS[..., 2] < BZ) if BZ is not None else np.zeros_like(COV)
steel = COV & ~fire & ~brick
rng = np.random.default_rng(5); nse = 1 + 0.06 * (rng.random((MASTER, MASTER)) * 2 - 1)
out = lin.copy()
def lift(mask, target, gamma=0.6, lo=0.10, hi=0.55, knee=None):
    ref = np.median(L[mask & ~blot]) if (mask & ~blot).any() else 0.1
    x = (L / ref) ** gamma
    if knee is not None: x = np.where(x > 1, 1 + (x - 1) * knee, x)      # multiply below the median, compress Tripo's painted highlights above
    return np.clip(target * x, lo, hi), ref
ST = float(KV.get("steel", 0.24)); BR = float(KV.get("brick", 0.11)); CURVE = KV.get("curve") == "1"
cool = np.array([0.96, 1.0, 1.07], np.float32); cool /= cool @ LC
hue = lin / L[..., None]
bc_ = np.array([2.1, 0.62, 0.36], np.float32) if not CURVE else np.array([2.3, 0.40, 0.22], np.float32); bc_ /= bc_ @ LC
WASH = KV.get("wash") == "1"; KEEP = KV.get("keep") is not None
if KEEP:                                                                    # Tripo texture as delivered, one global multiply; only wall snow blotches patched
    G = float(KV["keep"]); good = steel & ~blot
    med = np.median(lin[good], axis=0) if good.any() else np.array([0.04, 0.042, 0.045], np.float32)
    out = lin * G; out[blot] = med * G * nse[blot, None]; Ls = L * G; Lb = L * G
    ref_s = float(np.median(L[good])) if good.any() else 0.0; ref_b = ref_s
elif WASH:                                                                    # washed-out frozen palette: narrow value range, cool grey, dusty brick, floor 0.05
    gry = lambda h, k: (1 - k) * np.ones_like(h) + k * h                     # k = how much Tripo hue survives
    Ls, ref_s = lift(steel, ST, 0.6, 0.05, 1.8 * ST, knee=0.30); Ls[blot & steel] = ST * nse[blot & steel]
    out[steel] = gry(hue[steel], 0.30) * cool * Ls[steel, None]
    if brick.any():
        bd = np.array([1.35, 0.92, 0.85], np.float32); bd /= bd @ LC        # dusty grey-red
        Lb, ref_b = lift(brick, BR, 0.6, 0.05, 1.8 * BR, knee=0.30); Lb[blot & brick] = BR * nse[blot & brick]
        out[brick] = gry(hue[brick], 0.20) * bd * Lb[brick, None]
    out *= (1 - AOK + AOK * AO)[..., None]
    out = np.maximum(out, 0.05)
elif CURVE:                                                                   # plain multiply: keeps every Tripo streak, seam and rivet ring
    Ls, ref_s = lift(steel, ST, 1.0, 0.012, 2.6 * ST, knee=0.35); Ls[blot & steel] = ST * nse[blot & steel]
    out[steel] = (0.8 * hue[steel] + 0.2 * cool) * Ls[steel, None]
    if brick.any():
        Lb, ref_b = lift(brick, BR, 1.0, 0.008, 2.4 * BR, knee=0.35); Lb[blot & brick] = BR * nse[blot & brick]
        out[brick] = (0.3 * hue[brick] + 0.7 * bc_) * Lb[brick, None]
    out *= (1 - AOK + AOK * AO)[..., None]
else:
    Ls, ref_s = lift(steel, ST, 0.85, 0.06, 0.55); Ls[blot & steel] = ST * nse[blot & steel]
    out[steel] = (0.7 * hue[steel] + 0.3 * cool) * Ls[steel, None]
    if brick.any():
        Lb, ref_b = lift(brick, BR, 0.9, 0.03, 0.30); Lb[blot & brick] = BR * nse[blot & brick]; out[brick] = bc_ * Lb[brick, None]
SNOW = np.array([0.70, 0.75, 0.82], np.float32)
SW, ST0, SWD = (0.42, 0.84, 0.12) if CURVE else (0.92, 0.55, 0.25)
if WASH: SW, ST0, SWD = 0.80, 0.50, 0.35
if KEEP: SW = 0.0                                                           # keep Tripo's own frost, add none                                     # dusting on every up-face, soft by normal
_sn = np.kron(rng.random((MASTER // 16, MASTER // 16)), np.ones((16, 16)))
if WASH:                                                                    # smooth the patch noise so it is never blotchy
    for _ in range(3): _sn = (_sn + np.roll(_sn, 4, 0) + np.roll(_sn, -4, 0) + np.roll(_sn, 4, 1) + np.roll(_sn, -4, 1)) / 5                 # soft patchy edge, not salt noise
w = np.clip((NZ - ST0) / SWD, 0, 1) * SW * np.clip(0.6 + 0.6 * _sn, 0, 1)
if WASH: up = COV & ~fire & (NZ > ST0)
w[~up | flue_m] = 0; out = out * (1 - w[..., None]) + SNOW * w[..., None]
if flue_m.any():                                                            # soot band: darker toward the rim, no brass/tan, no snow
    k_ = np.clip((POS[..., 2] - (FLUE[1] - 0.11)) / 0.11, 0, 1); k_[rr_ < FLUE[2] - 0.01] = 1.0
    Lf = (0.09 - 0.065 * k_) * nse; out[flue_m] = np.array([1.0, 0.97, 0.94], np.float32) * Lf[flue_m, None]
# dilate covered texels outward so bilinear never pulls unlifted margin colour
cov = COV.copy()
for _ in range(10):
    acc = np.zeros_like(out); cnt = np.zeros((MASTER, MASTER), np.float32)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        sh = np.roll(np.roll(out * cov[..., None], dy, 0), dx, 1); sc_ = np.roll(np.roll(cov, dy, 0), dx, 1)
        acc += sh; cnt += sc_
    grow = ~cov & (cnt > 0); out[grow] = acc[grow] / cnt[grow, None]; cov |= grow
FINAL = np.ones((MASTER, MASTER, 4), np.float32); FINAL[..., :3] = np.clip(out, 0, 1) ** (1 / 2.2)
E = np.zeros_like(FINAL); E[..., 3] = 1; E[..., :3] = np.where(fire[..., None], srgb, 0)
O = FINAL.copy(); lo_ = (FINAL[..., :3] @ np.array([0.3, 0.59, 0.11], np.float32))[..., None]
O[..., :3] = np.where(fire[..., None], np.clip(lo_ * 0.35 + 0.02, 0, 1) * np.array([1.0, 0.97, 0.95], np.float32), FINAL[..., :3])
STATS = dict(steel_ref_linear=round(float(ref_s), 3), steel_median_after=round(float(np.median(Ls[steel])), 3),
             brick_median_after=round(float(np.median(Lb[brick])), 3) if brick.any() else None,
             px=dict(steel=int(steel.sum()), brick=int(brick.sum()), snow_up=int(up.sum()), blotch_removed=int(blot.sum()), fire=int(fire.sum())))
print("VALUES", json.dumps(STATS)); lap("4_value_fix")

# ---------------- 5. box downsizes, save
def down(P):
    l_ = P[..., :3] ** 2.2; l_ = (l_[0::2, 0::2] + l_[1::2, 0::2] + l_[0::2, 1::2] + l_[1::2, 1::2]) / 4
    r = np.ones(l_.shape[:2] + (4,), np.float32); r[..., :3] = l_ ** (1 / 2.2); return r
IM = {}
def save(P, name):
    n = P.shape[0]; im = bpy.data.images.new(name, n, n, alpha=False); im.pixels.foreach_set(P.ravel())
    im.filepath_raw = os.path.join(OUT, f"{name}.png"); im.file_format = 'PNG'; im.save(); IM[name] = im; return im
F, Ou, Em = FINAL, O, E
for n in [MASTER >> i for i in range(8) if (MASTER >> i) >= 64]:
    if n < MASTER: F, Ou, Em = down(F), down(Ou), down(Em)
    save(F, f"{NAME}_{V}_atlas_{n}"); save(Ou, f"{NAME}_{V}_atlas_{n}_out")
    if n < MASTER: save(Em, f"{NAME}_{V}_emit_{n}")
lap("5_downsize")

# ---------------- final material (bilinear), lit / out swap
FM = bpy.data.materials.new(f"{NAME}_{V}_M"); FM.use_nodes = True; fn = FM.node_tree; fb = fn.nodes["Principled BSDF"]
ftx = fn.nodes.new("ShaderNodeTexImage"); ftx.interpolation = 'Linear'; fn.links.new(ftx.outputs[0], fb.inputs["Base Color"])
fex = fn.nodes.new("ShaderNodeTexImage"); fex.interpolation = 'Linear'; fn.links.new(fex.outputs[0], fb.inputs["Emission Color"])
fb.inputs["Roughness"].default_value = 0.72; fb.inputs["Metallic"].default_value = 0.15
if KV.get("curve") == "1":                                                  # matte: no white sheen washing the brick and steel out
    fb.inputs["Roughness"].default_value = 0.82; fb.inputs["Metallic"].default_value = 0.0; fb.inputs["Specular IOR Level"].default_value = 0.3
STATE = {"size": PICK, "lit": True}
def apply():
    n = STATE["size"]; ftx.image = IM[f"{NAME}_{V}_atlas_{n}" + ("" if STATE["lit"] else "_out")]; fex.image = IM[f"{NAME}_{V}_emit_{n // 2}"]
    fb.inputs["Emission Strength"].default_value = 4.0 if STATE["lit"] else 0.0
apply()
_old = []
for o in MESHES:
    me = o.data; me.calc_loop_triangles(); uv = me.uv_layers["UV_tripo"].data; _old += [[uv[l].uv[:] for l in t.loops] for t in me.loop_triangles]
np.save(os.path.join(OUT, f"{NAME}_{V}_uv_old.npy"), np.array(_old, np.float32))
for o in MESHES:
    o.data.materials.clear(); o.data.materials.append(FM)
    o.data.uv_layers.remove(o.data.uv_layers["UV_tripo"])

# ---------------- 6. details appended from another blend (own clean UVs), steel tiles lifted
DET = []
if KV.get("details"):
    names = [x for x in KV.get("detail_objs", "").split(",") if x]
    def _wm(o):                                                             # appended parents are not evaluated yet: walk the chain by hand
        return ((_wm(o.parent) @ o.matrix_parent_inverse) if o.parent else Matrix()) @ o.matrix_basis
    with bpy.data.libraries.load(KV["details"], link=False) as (src, dst): dst.objects = [n for n in src.objects if n in names]
    for o in dst.objects:
        if o is None: continue
        sc.collection.objects.link(o); mw = _wm(o); o.parent = root; o.matrix_parent_inverse = root.matrix_world.inverted(); o.matrix_world = mw; DET.append(o)
    bpy.context.view_layer.update()
    for o in list(bpy.data.objects):                                        # parents dragged in by the append
        if o.name not in bpy.context.view_layer.objects: bpy.data.objects.remove(o, do_unlink=True)
    pim = bpy.data.images.get("HH_Parts_128")
    if pim:
        Pp = _pixels(pim).copy()
        D0P = KV.get("d0") and SRCO is not None
        for (x, y, s), k in (((0, 0, 64), 1.85), ((64, 0, 32), 1.85), ((96, 0, 32), 1.7)):
            if not D0P: Pp[y:y + s, x:x + s, :3] = np.clip(Pp[y:y + s, x:x + s, :3] * k, 0, 1)
        if D0P:                                                             # plate steel = a real patch of the body's own Tripo steel (same lift), plus rivets
            G0p = float(KV["d0"]); sme_ = SRCO.data; uvp = sme_.uv_layers.active.data; best_ = None
            for pf in sme_.polygons:
                c_ = pf.center
                if pf.normal.y > 0.95 and 1.18 < c_.z < 1.50 and (best_ is None or pf.area > best_.area): best_ = pf
            SP = _pixels(simg)[..., :3]; NS = SP.shape[0]
            us = np.array([uvp[l].uv[:] for l in best_.loop_indices]); u0, v0 = (us.min(0) * NS).astype(int); u1, v1 = (us.max(0) * NS).astype(int)
            cu, cv_ = (u0 + u1) // 2, (v0 + v1) // 2; hw = max(8, min(u1 - u0, v1 - v0) // 2 - 2)
            crop = SP[cv_ - hw:cv_ + hw, cu - hw:cu + hw]; ky = np.linspace(0, crop.shape[0] - 1, 64).astype(int); kx = np.linspace(0, crop.shape[1] - 1, 64).astype(int)
            patch = crop[ky][:, kx]; patch = np.clip((patch ** 2.2) * G0p, 0, 1) ** (1 / 2.2)
            yy_, xx_ = np.mgrid[0:64, 0:64]
            for rx, ry in ((6, 6), (57, 6), (6, 57), (57, 57), (32, 6), (32, 57)):
                rr2 = (xx_ - rx) ** 2 + (yy_ - ry) ** 2
                patch[rr2 <= 9] = patch[rr2 <= 9] * 0.45; patch[rr2 <= 3] = np.clip(patch[rr2 <= 3] * 1.9 + 0.05, 0, 1)
            Pp[0:64, 0:64, :3] = patch
            print("D0 plate patch from face", best_.index, "uv", (u0, v0, u1, v1), "mean", patch.mean(axis=(0, 1)).round(3))
        if UNEVEN:                                                          # glow tile: hot core, edges fall off to dull red (orange-red, not yellow-white)
            gy, gx = np.mgrid[0:32, 0:32] / 31.0; gg = np.clip((1 - np.abs(2 * gx - 1) ** 3) * (1 - np.abs(2 * gy - 1) ** 2), 0, 1)
            gg *= 0.85 + 0.15 * np.kron(np.random.default_rng(3).random((8, 8)), np.ones((4, 4)))
            dull = np.array([0.30, 0.035, 0.01]); hot = np.array([1.0, 0.36, 0.07]); core = np.array([1.0, 0.52, 0.16])
            gc = dull + (hot - dull) * np.clip(gg / 0.75, 0, 1)[..., None]; gc = gc + (core - gc) * np.clip((gg - 0.75) / 0.25, 0, 1)[..., None]
            Pp[64:96, 0:32, :3] = gc
        if UNEVEN:                                                          # extra soot, different per slot + one big drifting smear
            vv, uu = np.mgrid[0:64, 0:64] / 63.0; rr = np.random.default_rng(11)
            blot_ = np.kron(rr.random((8, 8)), np.ones((8, 8))); ex = np.zeros((64, 64))
            for i in range(5):
                v = (0.86 + 0.064 * i - 0.80) / 0.39; c = 0.5035 + SOFF[i] / 0.58; hw = 0.175 * SLEN[i]; rise = np.clip((vv - v) / 0.35, 0, 1)
                du = np.clip(1 - np.abs(uu - (c + SDRIFT[i] * rise)) / (hw * (1 - 0.45 * rise) + 1e-3), 0, 1)
                ex = np.maximum(ex, SSOOT[i] * du * (vv >= v) * np.exp(-(vv - v) / (0.05 + 0.10 * SSOOT[i])))
            ex *= 0.7 + 0.6 * blot_; Pp[0:64, 0:64, :3] *= (1 - 0.8 * np.clip(ex, 0, 1))[..., None]
        pim.pixels.foreach_set(Pp.ravel()); pim.filepath_raw = os.path.join(OUT, f"{NAME}_{V}_parts_128.png"); pim.file_format = 'PNG'; pim.save()
        for m in bpy.data.materials:
            if m.use_nodes:
                for n in m.node_tree.nodes:
                    if n.type == 'TEX_IMAGE': n.interpolation = 'Linear'
GLOW = bpy.data.materials.get("HH_Glow")
OFF = bpy.data.materials.new("HH_SlotDead"); OFF.use_nodes = True; _ob = OFF.node_tree.nodes["Principled BSDF"]       # dead slot: sooty black, own material
_ob.inputs["Base Color"].default_value = (0.014, 0.012, 0.011, 1); _ob.inputs["Roughness"].default_value = 0.95; _ob.inputs["Specular IOR Level"].default_value = 0.1
FUEL_ = sorted([o for o in DET if o.name.startswith("HH_Fuel_")], key=lambda o: o.name); GL = [GLOW] * len(FUEL_)
if UNEVEN and FUEL_:                                                        # each slot: own strength + length + offset = a stove, not LEDs
    GL = []
    for i, o in enumerate(FUEL_):
        m = GLOW.copy(); m.name = f"HH_Glow_{i + 1}"; m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = SSTR[i]; GL.append(m)
        cx = sum(v.co.x for v in o.data.vertices) / len(o.data.vertices)
        for v in o.data.vertices: v.co.x = cx + SOFF[i] + (v.co.x - cx) * SLEN[i]
    vp = bpy.data.objects.get("HH_VentPlate")                               # one lip knocked askew (rigid tilt, the iron is not bent)
    if vp:
        zc = 0.86 + 0.064 * 2; zl = zc + 0.013 + 0.002; piv = Vector((0, 0.55, zl + 0.004))
        from mathutils import Matrix
        Mr = Matrix.Translation(piv) @ Matrix.Rotation(R(4), 4, 'Y') @ Matrix.Rotation(R(-16), 4, 'X') @ Matrix.Translation(-piv)
        n_ = 0
        for v in vp.data.vertices:
            if -0.283 < v.co.x < -0.053 and 0.5499 < v.co.y < 0.5781 and zl - 0.001 < v.co.z < zl + 0.0091: v.co = Mr @ v.co; n_ += 1
        print("LIP verts tilted", n_)
if FLUE is not None:                                                        # sooty inside: an inward tube down the chimney + a dark floor
    FC, ZT, RIN, inner = FLUE; ang = np.arctan2(inner[:, 1] - FC[1], inner[:, 0] - FC[0]); ring_ = inner[np.argsort(ang)]
    _u = []
    for q in ring_:
        if not _u or np.linalg.norm(q[:2] - _u[-1][:2]) > 1e-3: _u.append(q)
    ring_ = np.array(_u); bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); DEP = 0.22
    top = [bm.verts.new((float(q[0]), float(q[1]), ZT - 0.001)) for q in ring_]; bot = [bm.verts.new((float(q[0]), float(q[1]), ZT - DEP)) for q in ring_]
    nR = len(ring_)
    for i in range(nR):
        j = (i + 1) % nR; f = bm.faces.new((top[i], bot[i], bot[j], top[j]))
        for l, (uu_, vv_) in zip(f.loops, ((i / nR, 1), (i / nR, 0), ((i + 1) / nR, 0), ((i + 1) / nR, 1))): l[uvl].uv = (uu_, vv_)
    fbot = bm.faces.new(bot)
    for l in fbot.loops: l[uvl].uv = (0.5, 0.5)
    bm.normal_update(); cen = Vector((float(FC[0]), float(FC[1]), ZT - DEP / 2))
    for f in bm.faces:
        if f.normal.dot(f.calc_center_median() - cen) > 0 and len(f.verts) == 4: f.normal_flip()
    fbot.normal_update()
    if fbot.normal.z < 0: fbot.normal_flip()
    me_ = bpy.data.meshes.new("HH_FlueSoot"); bm.to_mesh(me_); bm.free(); fs = bpy.data.objects.new("HH_FlueSoot", me_); sc.collection.objects.link(fs)
    fs.parent = root; fs.matrix_parent_inverse = root.matrix_world.inverted()
    ms = bpy.data.materials.new("HH_Soot"); ms.use_nodes = True; bs_ = ms.node_tree.nodes["Principled BSDF"]
    bs_.inputs["Base Color"].default_value = (0.022, 0.019, 0.017, 1); bs_.inputs["Roughness"].default_value = 0.95; me_.materials.append(ms); DET.append(fs)
    sm = bpy.data.objects.get("HH_Smoke")
    if sm: sm.matrix_world = Matrix.Translation((float(FC[0]), float(FC[1]), ZT)); sm.rotation_euler = (0, 0, 0)
    bpy.context.view_layer.update(); print("SMOKE at", tuple(round(x, 3) for x in sm.matrix_world.translation) if sm else None)
FUEL = sorted([o for o in DET if o.name.startswith("HH_Fuel_")], key=lambda o: o.name)
def fuel(n):
    for i, o in enumerate(FUEL): o.data.materials[0] = GL[i] if i < n else OFF
lap("6_details")

# ---------------- export
VENTS = [o for o in DET if o.name.startswith("HH_Vent") or o.name.startswith("HH_Fuel") or o.name == "HH_FlueSoot"]
COAL = [o for o in DET if o.name in ("HH_CoverPlate", "HH_Bunker", "HH_Coal", "HH_CoalGlow")]
empties = [o for o in bpy.data.objects if o.type == 'EMPTY' and o.name in bpy.context.view_layer.objects]
info = dict(version=V, model=NAME, from_=SRC, tris=stats(MESHES + VENTS)[1], uv_islands=n_isl, uv_cover=round(uv_area, 3), surface_m2=round(surf, 2),
            texels_per_m=TPM, pick=PICK, emit=PICK // 2, filter="BILINEAR (Unity: Filter Mode Bilinear, no mipmap bias); never Point",
            values=STATS, minutes=TM, dropped=DROP, details=[o.name for o in DET])
export_fbx(MESHES + VENTS + empties, os.path.join(OUT, f"{NAME}_{V}.fbx"))
if COAL: export_fbx(MESHES + COAL + empties, os.path.join(OUT, f"{NAME}_{V}_coal.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_{V}.blend"))
# UV dumps for the before/after picture
def dump(path, layer_objs):
    tris = []
    for o, lay in layer_objs:
        me = o.data; me.calc_loop_triangles(); uv = me.uv_layers[lay].data
        tris += [[uv[l].uv[:] for l in t.loops] for t in me.loop_triangles]
    np.save(path, np.array(tris, np.float32))
dump(os.path.join(OUT, f"{NAME}_{V}_uv_new.npy"), [(o, "UVMap") for o in MESHES])
lap("7_export"); info["minutes"] = TM
json.dump(info, open(os.path.join(OUT, f"{NAME}_{V}_numbers.json"), "w"), indent=1)
print("INFO", json.dumps(info))
if not RENDER: sys.exit(0)

# ---------------- renders (Eevee, bilinear): compare with the old version, slots, sizes
cmp_obj = []
if KV.get("compare"):
    with bpy.data.libraries.load(KV["compare"], link=False) as (src, dst): dst.objects = [n for n in src.objects if n == "HH_Body"]
    for o in dst.objects:
        sc.collection.objects.link(o); mw_ = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw_; o.name = "OLD_Body"; cmp_obj.append(o)
    bpy.context.view_layer.update()
    for o in list(bpy.data.objects):
        if o not in cmp_obj and o.name not in bpy.context.view_layer.objects: bpy.data.objects.remove(o, do_unlink=True)
    for m in {s.material for o in cmp_obj for s in o.material_slots}:
        for n in m.node_tree.nodes:
            if n.type == 'TEX_IMAGE': n.interpolation = 'Linear'
    om = cmp_obj[0].active_material; otex = [n for n in om.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image and "emit" not in (n.image.filepath + n.image.name).lower()][0]
    old_lit = otex.image; old_out = bpy.data.images.load(KV["compare"].replace(".blend", "_atlas_512_out.png"), check_existing=True)
    obs = om.node_tree.nodes["Principled BSDF"]
def old_state(lit):
    if cmp_obj: otex.image = old_lit if lit else old_out; obs.inputs["Emission Strength"].default_value = 4.0 if lit else 0.0
lo, hi = bbox(MESHES[0]); cz = Vector((0, 0, hi.z * 0.48))
MINI = KV.get("render") == "mini"
turntable(MESHES, os.path.join(OUT, "turntable", f"{NAME}_{V}_setup"), 2.2, cz, res=640, views=())
mouth = bpy.data.objects.get("HH_FireMouth")
lamp = bpy.data.objects.new("WF_Lamp", bpy.data.lights.new("WF_Lamp", 'POINT')); lamp.data.energy = 60; lamp.data.color = (1, 0.55, 0.25)
lamp.location = (mouth.location if mouth else cz) + Vector((0.3, 0, 0.2)); sc.collection.objects.link(lamp)
cam = sc.camera; cam.data.type = 'PERSP'; cam.data.lens = 35
def shot(name, d, ang=205, el=14, res=640, centre=None):
    centre = centre or cz; r = R(ang); e = R(el); sc.render.resolution_x = sc.render.resolution_y = res
    cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_{V}_{name}.png"); bpy.ops.render.render(write_still=True)
def show(objs, on):
    for o in objs: o.hide_render = not on
NEW = MESHES + VENTS; show(COAL, False)
if MINI:                                                                    # 5 light setups x the asked atlas sizes + a close crop
    suns = [o for o in bpy.data.objects if o.type == 'LIGHT' and o.data.type == 'SUN']; bg = sc.world.node_tree.nodes["Background"]
    E0 = [o.data.energy for o in suns]; W0 = (tuple(bg.inputs[0].default_value), bg.inputs[1].default_value)
    def light(kind):
        for o, e in zip(suns, E0): o.data.energy = e; o.hide_render = False
        bg.inputs[0].default_value = W0[0]; bg.inputs[1].default_value = W0[1]
        if kind == "noon":
            suns[0].data.energy = 7.0; bg.inputs[0].default_value = (0.80, 0.84, 0.90, 1); bg.inputs[1].default_value = 1.3
        if kind == "night":
            for o in suns: o.hide_render = True
            bg.inputs[0].default_value = (0.010, 0.013, 0.025, 1); bg.inputs[1].default_value = 0.35
    show(cmp_obj, False); show(NEW, True)
    for n in [int(x) for x in KV.get("sizes", str(PICK)).split(",")]:
        STATE["size"] = n
        for nm, lit, d_, kind in (("2m_lit", True, 2.6, "day"), ("2m_out", False, 2.6, "day"), ("10m_lit", True, 10, "day"), ("noon", True, 2.6, "noon"), ("night", True, 2.6, "night")):
            light(kind); STATE["lit"] = lit; apply(); fuel(5 if lit else 0); lamp.hide_render = not lit; shot(f"m{n}_{nm}", d_)
        light("day"); STATE["lit"] = True; apply(); fuel(4); lamp.hide_render = False
        shot(f"m{n}_close", 1.25, ang=200, el=10, centre=Vector((-0.17, 0.45, 1.15)))
    if SRCO is not None and KV.get("d0"):                                   # D0: original mesh + UVs + texture, box-downsized, one multiply, our parts added
        G0 = float(KV["d0"]); show(NEW, False); show(VENTS, True); SRCO.hide_render = False
        sme = SRCO.data; mw0 = SRCO.matrix_world
        bm0 = bmesh.new(); bm0.from_mesh(sme); bm0.faces.ensure_lookup_table()
        kill = [f for f in bm0.faces if (lambda c: c.y > float(KV.get("d0y", 0.575)) and -0.50 < c.x < 0.32 and 0.70 < c.z < 1.65)(mw0 @ f.calc_center_median())]
        seen = set(); ks = set(kill)
        for f0 in bm0.faces:                                                # loose leftovers of the dial/lever (small separate shells in front of the plate)
            if f0.index in seen: continue
            comp = []; st_ = [f0]; seen.add(f0.index)
            while st_:
                f_ = st_.pop(); comp.append(f_)
                for e_ in f_.edges:
                    for g_ in e_.link_faces:
                        if g_.index not in seen: seen.add(g_.index); st_.append(g_)
            if len(comp) < 300:
                cc = sum((mw0 @ f_.calc_center_median() for f_ in comp), Vector()) / len(comp)
                if cc.y > 0.50 and -0.75 < cc.x < 0.45 and 0.7 < cc.z < 1.75: ks.update(comp)
                if len(comp) < 300 and cc.y > 0.45 and cc.z > 1.0: print("D0 shell", len(comp), tuple(round(v, 2) for v in cc))
        for bx in [b_ for b_ in KV.get("d0cut", "").split(";") if b_]:          # extra boxes x0,x1,y0,y1,z0,z1 (e.g. the fused lever knob)
            x0b, x1b, y0b, y1b, z0b, z1b = map(float, bx.split(","))
            for f_ in bm0.faces:
                c_ = mw0 @ f_.calc_center_median()
                if x0b < c_.x < x1b and y0b < c_.y < y1b and z0b < c_.z < z1b: ks.add(f_)
        kill = list(ks)
        cand = sorted([(round((mw0 @ f_.calc_center_median()).y, 3), tuple(round(v, 2) for v in (mw0 @ f_.calc_center_median())), f_.index) for f_ in bm0.faces if f_ not in ks and (mw0 @ f_.calc_center_median()).y > 0.45 and (mw0 @ f_.calc_center_median()).z > 1.0], reverse=True)[:25]
        for c_ in cand: print("D0 near", c_)
        if KV.get("probe"): sys.exit(0)
        print("D0 dial faces removed", len(kill)); bmesh.ops.delete(bm0, geom=kill, context='FACES'); bm0.to_mesh(sme); bm0.free(); sme.update()
        sme.calc_loop_triangles(); suv = sme.uv_layers.active.data
        A3 = sum(t.area for t in sme.loop_triangles); A2 = 0.0
        for t in sme.loop_triangles:
            (u0, v0), (u1, v1), (u2, v2) = [suv[l].uv for l in t.loops]; A2 += abs((u1 - u0) * (v2 - v0) - (u2 - u0) * (v1 - v0)) / 2
        Ssrc = _pixels(simg)[..., :3].astype(np.float32); N0 = Ssrc.shape[0]
        FCx, ZTx, RINx = (FLUE[0], FLUE[1], FLUE[2]) if FLUE is not None else (None, None, None)
        if FCx is not None:                                                 # darken the rim region straight in the 2048 texture (rows bottom-up, as Blender)
            mk = np.zeros((N0, N0), np.float32)
            for t in sme.loop_triangles:
                c = mw0 @ Vector(t.center)
                if not (c.z > ZTx - 0.11 and math.hypot(c.x - FCx[0], c.y - FCx[1]) < RINx + 0.10): continue
                P_ = np.array([suv[l].uv[:] for l in t.loops]) * N0
                x0_, y0_ = np.floor(P_.min(0)).astype(int) - 1; x1_, y1_ = np.ceil(P_.max(0)).astype(int) + 1
                x0_, y0_ = max(x0_, 0), max(y0_, 0); x1_, y1_ = min(x1_, N0 - 1), min(y1_, N0 - 1)
                if x1_ < x0_ or y1_ < y0_: continue
                yy_, xx_ = np.mgrid[y0_:y1_ + 1, x0_:x1_ + 1] + 0.5
                (ax, ay), (bx, by), (cx_, cy_) = P_; den = (by - cy_) * (ax - cx_) + (cx_ - bx) * (ay - cy_)
                if abs(den) < 1e-9: continue
                w1 = ((by - cy_) * (xx_ - cx_) + (cx_ - bx) * (yy_ - cy_)) / den; w2 = ((cy_ - ay) * (xx_ - cx_) + (ax - cx_) * (yy_ - cy_)) / den
                ins = (w1 >= -0.02) & (w2 >= -0.02) & (1 - w1 - w2 >= -0.02); mk[y0_:y1_ + 1, x0_:x1_ + 1][ins] = 1.0
            print("D0 rim texels darkened", int(mk.sum()))
            lin0 = Ssrc ** 2.2; lin0 = lin0 * (1 - mk[..., None]) + np.array([0.030, 0.028, 0.026]) * mk[..., None]; Ssrc = lin0 ** (1 / 2.2)
        lin0 = (Ssrc ** 2.2) * G0
        cov0 = np.zeros((N0, N0), bool)                                     # island padding: fill every empty texel from its nearest island (no re-bake)
        for t in sme.loop_triangles:
            P_ = np.array([suv[l].uv[:] for l in t.loops]) * N0
            x0_, y0_ = np.floor(P_.min(0)).astype(int); x1_, y1_ = np.ceil(P_.max(0)).astype(int)
            x0_, y0_ = max(x0_, 0), max(y0_, 0); x1_, y1_ = min(x1_, N0 - 1), min(y1_, N0 - 1)
            if x1_ < x0_ or y1_ < y0_: continue
            yy_, xx_ = np.mgrid[y0_:y1_ + 1, x0_:x1_ + 1] + 0.5
            (ax, ay), (bx_, by), (cx_, cy_) = P_; den = (by - cy_) * (ax - cx_) + (cx_ - bx_) * (ay - cy_)
            if abs(den) < 1e-12: continue
            w1 = ((by - cy_) * (xx_ - cx_) + (cx_ - bx_) * (yy_ - cy_)) / den; w2 = ((cy_ - ay) * (xx_ - cx_) + (ax - cx_) * (yy_ - cy_)) / den
            cov0[y0_:y1_ + 1, x0_:x1_ + 1] |= (w1 >= -0.05) & (w2 >= -0.05) & (1 - w1 - w2 >= -0.05)
        PAD = lin0.copy(); cv = cov0.copy(); passes = 0
        while not cv.all() and passes < 64:
            acc = np.zeros_like(PAD); cnt = np.zeros((N0, N0), np.float32)
            for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, -1), (1, -1), (-1, 1)):
                acc += np.roll(np.roll(PAD * cv[..., None], dy, 0), dx, 1); cnt += np.roll(np.roll(cv, dy, 0), dx, 1)
            g_ = ~cv & (cnt > 0); PAD[g_] = acc[g_] / cnt[g_, None]; cv |= g_; passes += 1
        PAD[~cv] = np.median(lin0[cov0], axis=0); lin0 = PAD
        print("D0 padding: covered", round(float(cov0.mean()), 3), "passes", passes)
        fire0 = (Ssrc[..., 0] > 0.30) & (Ssrc[..., 0] > 1.45 * Ssrc[..., 1]) & (Ssrc[..., 0] > 1.8 * Ssrc[..., 2])
        def boxd(P, n):
            k = P.shape[0] // n; return P.reshape(n, k, n, k, -1).mean(axis=(1, 3))
        D0IM = {}
        for n in sorted({int(x) for x in KV.get("d0sizes", "2048,512,256").split(",")}):
            a = boxd(lin0, n) if n < N0 else lin0; e = boxd((Ssrc ** 2.2) * fire0[..., None], n // 2) if n // 2 < N0 else (Ssrc ** 2.2) * fire0[..., None]
            for nm, P in ((f"d0_{n}", a), (f"d0e_{n}", e)):
                im = bpy.data.images.new(nm, P.shape[1], P.shape[0], alpha=False); px = np.ones((P.shape[0], P.shape[1], 4), np.float32)
                px[..., :3] = np.clip(P, 0, 1) ** (1 / 2.2); im.pixels.foreach_set(px.ravel()); im.filepath_raw = os.path.join(OUT, f"{NAME}_{V}_{nm}.png"); im.file_format = 'PNG'; im.save(); D0IM[nm] = im
        DM = bpy.data.materials.new("D0_M"); DM.use_nodes = True; dn = DM.node_tree; dbs = dn.nodes["Principled BSDF"]
        dtx = dn.nodes.new("ShaderNodeTexImage"); dtx.interpolation = 'Linear'; dn.links.new(dtx.outputs[0], dbs.inputs["Base Color"])
        dex = dn.nodes.new("ShaderNodeTexImage"); dex.interpolation = 'Linear'; dn.links.new(dex.outputs[0], dbs.inputs["Emission Color"])
        dbs.inputs["Roughness"].default_value = 0.82; dbs.inputs["Metallic"].default_value = 0.0; dbs.inputs["Specular IOR Level"].default_value = 0.3
        SRCO.material_slots[0].material = DM
        info_d0 = dict(tris=len(sme.loop_triangles), uv_cover=round(A2, 3), surface_m2=round(A3, 2), dial_faces_removed=len(kill),
                       texels_per_m={n: round(n * math.sqrt(A2 / A3), 1) for n in (256, 512, 1024, 2048)}, lift=G0)
        print("D0INFO", json.dumps(info_d0)); json.dump(info_d0, open(os.path.join(OUT, f"{NAME}_{V}_d0_numbers.json"), "w"), indent=1)
        for n in sorted({int(x) for x in KV.get("d0sizes", "2048,512,256").split(",")}):
            dtx.image = D0IM[f"d0_{n}"]; dex.image = D0IM[f"d0e_{n}"]
            for nm, lit, d_, kind in (("2m_lit", True, 2.6, "day"), ("2m_out", False, 2.6, "day"), ("10m_lit", True, 10, "day"), ("night", True, 2.6, "night")):
                if n == 2048 and nm != "2m_lit": continue
                light(kind); dbs.inputs["Emission Strength"].default_value = 4.0 if lit else 0.0; fuel(5 if lit else 0); lamp.hide_render = not lit; shot(f"d0_{n}_{nm}", d_)
            light("day"); dbs.inputs["Emission Strength"].default_value = 4.0; fuel(4); lamp.hide_render = False
            shot(f"d0_{n}_close", 1.25, ang=200, el=10, centre=Vector((-0.17, 0.45, 1.15)))
        if KV.get("d0export"):                                              # FBX + textures with the v01c node names (Coder 3 import unchanged)
            ne = int(KV["d0export"]); dtx.image = D0IM[f"d0_{ne}"]; dex.image = D0IM[f"d0e_{ne}"]
            for _n in (f"{NAME}_M_{ne}", "HH_GlowOff", "HH_Glow"):
                _m = bpy.data.materials.get(_n)
                if _m and _m not in (DM, OFF, GLOW): _m.name = _n + "_old"
            DM.name = f"{NAME}_M_{ne}"; OFF.name = "HH_GlowOff"; GLOW.name = "HH_Glow"
            for o in FUEL: o.data.materials[0] = GLOW
            for o in MESHES + COAL:
                if o.name in bpy.data.objects: bpy.data.objects.remove(o, do_unlink=True)
            SRCO.name = "HH_Body"; SRCO.data.name = "HH_Body"; SRCO.parent = root; SRCO.matrix_parent_inverse = root.matrix_world.inverted()
            dex.image.filepath_raw = os.path.join(OUT, f"{NAME}_d0_emit_{ne // 2}.png"); dex.image.save()
            dtx.image.filepath_raw = os.path.join(OUT, f"{NAME}_d0_atlas_{ne}.png"); dtx.image.save()
            bpy.ops.object.select_all(action='DESELECT')
            keep_ = [root] + [o for o in bpy.data.objects if o.parent == root and o.name in bpy.context.view_layer.objects]
            for o in keep_: o.hide_render = False; o.select_set(True)
            fbxp = os.path.join(OUT, f"{NAME}_d0_{ne}.fbx")
            bpy.ops.export_scene.fbx(filepath=fbxp, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                                     path_mode='COPY', embed_textures=False, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
            open(os.path.join(OUT, "VERSION.txt"), "w").write(f"d0_{ne}")
            trs = sum(len(o.data.loop_triangles) for o in keep_ if o.type == 'MESH' and (o.data.calc_loop_triangles() or True))
            ex_ = dict(fbx=os.path.basename(fbxp), objects=sorted(o.name for o in keep_), tris=trs, atlas=f"{NAME}_d0_atlas_{ne}.png", emit=f"{NAME}_d0_emit_{ne // 2}.png",
                       parts="parts_128 (HH_Parts)", materials=sorted({m.name for o in keep_ if o.type == 'MESH' for m in o.data.materials if m} | {"HH_GlowOff"}),
                       rule="HH_Fuel_1..5 bottom up: HH_Glow = on, HH_GlowOff = off; HH_Smoke = chimney mouth, +Z up (Unity +Y)", filter="Bilinear", body=info_d0)
            json.dump(ex_, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(ex_))
            bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0_{ne}.blend")); print("RENDERS done"); sys.exit(0)
        SRCO.material_slots[0].material = SM; show(VENTS, False)
    if SRCO is not None:                                                    # H2: the original Tripo model, its own 2048 texture, nothing of ours
        show(NEW, False); SRCO.hide_render = False
        for nm, lit, d_, kind in (("2m_lit", True, 2.6, "day"), ("2m_out", False, 2.6, "day"), ("10m_lit", True, 10, "day"), ("noon", True, 2.6, "noon"), ("night", True, 2.6, "night")):
            light(kind); lamp.hide_render = not lit; shot(f"src_{nm}", d_)
        light("day"); lamp.hide_render = False; shot("src_close", 1.25, ang=200, el=10, centre=Vector((-0.17, 0.45, 1.15)))
        print("SRCINFO", json.dumps(SRCINFO))
    print("RENDERS done"); sys.exit(0)
for lit in (True, False):
    s_ = "lit" if lit else "out"; lamp.hide_render = not lit
    STATE["lit"] = lit; apply(); fuel(5 if lit else 0); old_state(lit)
    show(cmp_obj, False); show(NEW, True)
    shot(f"new_2m_{s_}", 2.6); shot(f"new_10m_{s_}", 10)
    if cmp_obj:
        show(NEW, False); show(cmp_obj, True); shot(f"old_2m_{s_}", 2.6); shot(f"old_10m_{s_}", 10)
show(cmp_obj, False); show(NEW, True); STATE["lit"] = True; apply(); lamp.hide_render = False
for nm, n in (("full", 5), ("half", 3), ("low", 1)):
    fuel(n); shot(f"slots_{nm}", 2.6, ang=195, el=8)
if FLUE is not None:
    fc_ = Vector((float(FLUE[0][0]), float(FLUE[0][1]), FLUE[1] - 0.15))
    shot("flue_lit", 1.6, ang=205, el=42, centre=fc_); STATE["lit"] = False; apply(); fuel(0); lamp.hide_render = True
    shot("flue_out", 1.6, ang=205, el=42, centre=fc_); shot("slots_out", 2.6, ang=195, el=8)
    vc_ = Vector((-0.168, 0.55, 0.99)); shot("slots_close_out", 1.0, ang=180, el=4, centre=vc_)
    STATE["lit"] = True; apply(); lamp.hide_render = False
    for nm, n in (("full", 5), ("half", 3), ("low", 1)): fuel(n); shot(f"slots_close_{nm}", 1.0, ang=180, el=4, centre=vc_)
fuel(5); ftx.interpolation = 'Closest'; fex.interpolation = 'Closest'; shot("closest_2m", 2.6); ftx.interpolation = fex.interpolation = 'Linear'
for n in (128, 256, 512):
    STATE["size"] = n; apply(); shot(f"size{n}_3m", 3.2); shot(f"size{n}_10m", 10); shot(f"size{n}_3m_hi", 3.2, res=1280)
STATE["size"] = PICK; apply()
print("RENDERS done")
