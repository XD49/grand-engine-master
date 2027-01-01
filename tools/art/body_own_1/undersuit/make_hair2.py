# BODY-OWN-1 / UNDER-4 hair, the real set: groomed clumps + alpha hairline/nape cards + one RGBA strand texture, on the UNDER-4 head.
#   blender -b <us4>/UnderSuit_v04.blend -P make_hair2.py -- <work folder> <render folder> [piece ...]
# Each clump = a ridged ribbon (3 verts across: edge, raised centre, edge) marched over the scalp from a root along the style's
# direction field, lifted more towards the tip (volume, broken silhouette). UV: across the ribbon = u, root -> tip = v, so the
# strands of the texture follow every clump (no object-space bands, no moire). The texture's lock edges and tips are alpha
# (cut-out at .45): clumps end in strand tips, not in a cut. Hairline + nape = short alpha cards lying on the skin, sparse at the
# root. A thin base shell under the clumps (root colour) keeps the scalp from showing through. One material, tint x texture.
import bpy, bmesh, sys, os, math, json, random
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
A = sys.argv[sys.argv.index("--") + 1:]; W, R = A[0], A[1]; ONLY = A[2:]; os.makedirs(R, exist_ok=True); sc = bpy.context.scene
HEAD = bpy.data.objects["PL_UnderHead"]; ARM = bpy.data.objects["Armature"]
if ARM.animation_data: ARM.animation_data.action = None
for pb in ARM.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
me0 = bpy.data.meshes.new_from_object(HEAD.evaluated_get(bpy.context.evaluated_depsgraph_get())); me0.transform(HEAD.matrix_world)
bm = bmesh.new(); bm.from_mesh(me0)
bmesh.ops.delete(bm, geom=[f for f in bm.faces if (f.calc_center_median() - V((0, -.13, 1.69))).length < .0 or f.material_index < 0], context="FACES")
eyes = json.load(open(W + "/head_info.json"))["eyes"]
bmesh.ops.delete(bm, geom=[f for f in bm.faces if any((f.calc_center_median() - V(e)).length < .0125 for e in eyes.values())], context="FACES")   # no eyeballs in the scalp
bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=1, use_grid_fill=True, smooth=.6); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.normal_update()
BVH = BVHTree.FromBMesh(bm); BASE = bpy.data.meshes.new("base"); bm.to_mesh(BASE); bm.free()
def snap(p, lift):                                                  # onto the head surface + lift along its normal
    q, n, _, _ = BVH.find_nearest(p); return q + n * lift, n

# ---------------- hairline (as make_hair.py), style helpers
jag = lambda c: .0045 * math.sin(c.x * 420 + c.y * 95) * math.sin(c.y * 300 - c.x * 170 + c.z * 60)
def zline(y, lo=0.):
    return float(np.interp(y, [-.18, -.09, -.045, -.02, .0, .025, .045, .07], [1.752, 1.748, 1.738, 1.728, 1.724, 1.675, 1.618, 1.585])) - lo
X = lambda c: abs(c.x)
EAR = lambda c: X(c) > .072 and -.038 < c.y < .032 and c.z < 1.737
JAGK = [1.0]                                                        # hairline raggedness per style (combed-back hair has a soft line)
inside = lambda c, lo=0.: c.z - zline(c.y, lo) + jag(c) * JAGK[0]
scalp = lambda c, lo=0.: inside(c, lo) > 0 and not EAR(c)

# ---------------- strand texture: 256 x 512 RGBA. v .5-1: one lock (u across, root at v .5, tip at 1). v 0-.5: card strands (root at 0).
def make_tex(path, seed=3):
    rng = np.random.default_rng(seed); Wd, Hh = 256, 512; u = (np.arange(Wd) + .5) / Wd; img = np.zeros((Hh, Wd, 4))
    # lock: ~90 strands across, each a thin soft line with its own shade and its own end (tips stagger)
    t = np.linspace(0, 1, Hh // 2)[:, None]; L = np.zeros((Hh // 2, Wd)); Aa = np.zeros((Hh // 2, Wd))
    for _ in range(140):
        x0 = rng.uniform(0, 1); wob = .010 * np.sin(t * rng.uniform(2, 5) * math.pi + rng.uniform(0, 6)); w = rng.uniform(.004, .010)
        edge = 1 - abs(x0 - .5) * 2                                   # strands near the lock's edge end sooner -> pointed, broken tip
        end = np.clip(rng.uniform(.55, 1.0) * (.55 + .45 * edge ** .5), .3, 1)
        prof = np.exp(-((u[None, :] - x0 - wob) / w) ** 2) * (t < end) * (1 - np.clip((t - end + .08) / .08, 0, 1))
        L = np.maximum(L, prof * rng.uniform(.65, 1.0)); Aa = np.maximum(Aa, prof)
    body = np.clip(1 - np.abs(u - .5) * 2, 0, 1)[None, :] ** .35 * np.clip((1 - t) / .25, 0, 1) ** .5   # full in the middle of the lock, fading at edges + tip
    lim = .42 + .30 * np.convolve(rng.uniform(0, 1, Wd + 24), np.ones(25) / 25, "valid")[:Wd]; lim = .42 + (lim - lim.min()) / (np.ptp(lim) + 1e-6) * .38   # the lock body ends raggedly
    a_lock = np.clip(np.maximum(Aa, body * (t < lim[None, :])), 0, 1)
    root = np.clip((t - rng.uniform(0, .05, Wd)[None, :]) / .05, 0, 1); a_lock = a_lock * root                        # ragged root end too (no straight cut at the hairline)
    shade = (.70 + .30 * L) * (.80 + .20 * np.clip(t / .35, 0, 1))   # darker at the root, low contrast (no stripes)
    img[Hh // 2:, :, 0] = img[Hh // 2:, :, 1] = img[Hh // 2:, :, 2] = shade; img[Hh // 2:, :, 3] = a_lock
    # cards: sparse strands from the root edge (v 0) upward, denser towards the top; soft hairline
    Lc = np.zeros((Hh // 2, Wd)); Ac = np.zeros((Hh // 2, Wd))
    for _ in range(170):                                               # card: strands only (no solid fill); most end early, few reach the skin end
        x0 = rng.uniform(0, 1); en = .18 + .82 * rng.uniform(0, 1) ** 1.8; w = rng.uniform(.003, .006); wob = .012 * np.sin(t * 4 + rng.uniform(0, 6))
        prof = np.exp(-((u[None, :] - x0 - wob) / w) ** 2) * (t < en) * (1 - np.clip((t - en + .06) / .06, 0, 1)); Lc = np.maximum(Lc, prof * rng.uniform(.6, 1)); Ac = np.maximum(Ac, prof)
    img[:Hh // 2, :, 0] = img[:Hh // 2, :, 1] = img[:Hh // 2, :, 2] = (.70 + .30 * Lc) * .82; img[:Hh // 2, :, 3] = np.clip(Ac, 0, 1)
    img[..., :3] = np.clip(img[..., :3], 0, 1)
    im = bpy.data.images.new("HairStrands", Wd, Hh, alpha=True); im.pixels = img.astype(np.float32).ravel(); im.filepath_raw = path; im.file_format = "PNG"; im.save()
    return im

# ---------------- geometry builders
class Mesh:
    def __init__(s): s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new("UVMap")
    def quad(s, a, b, c, d, ua, ub, uc, ud):
        for tri, uvs in (((a, b, c), (ua, ub, uc)), ((a, c, d), (ua, uc, ud))):
            try: f = s.bm.faces.new(tri)
            except ValueError: continue
            for l, t in zip(f.loops, uvs): l[s.uv].uv = t
    def obj(s, name):
        me = bpy.data.meshes.new(name); s.bm.to_mesh(me); s.bm.free(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
        for p in me.polygons: p.use_smooth = True
        return o
def ribbon(M, pts, nrm, widths, ridge, flip=False, v0=.5, v1=1.):
    """pts along the clump, nrm = outward normals, widths/ridge per point; 3 verts across; UV lock region (v .5-1)."""
    n = len(pts); rows = []
    for i in range(n):
        t = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized(); s_ = t.cross(nrm[i]).normalized(); w = widths[i] / 2
        rows.append([M.bm.verts.new(pts[i] - s_ * w), M.bm.verts.new(pts[i] + nrm[i] * ridge[i]), M.bm.verts.new(pts[i] + s_ * w)])
    U = (1., .5, 0.) if flip else (0., .5, 1.)
    for i in range(n - 1):
        va, vb = v0 + (v1 - v0) * i / (n - 1), v0 + (v1 - v0) * (i + 1) / (n - 1)
        for k in range(2):
            M.quad(rows[i][k], rows[i][k + 1], rows[i + 1][k + 1], rows[i + 1][k], (U[k], va), (U[k + 1], va), (U[k + 1], vb), (U[k], vb))
def march(root, dirf, length, seg, lift0, lift1, jitter=0., curl=0., rng=None):
    """walk over the scalp from root: direction from dirf(p) (+ a fixed random turn), lifted lift0 -> lift1 along the way"""
    p, n = snap(root, lift0); pts, nrm = [p], [n]; ang = rng.uniform(-jitter, jitter) if rng else 0
    for i in range(1, seg + 1):
        f = i / seg; d = dirf(p); d = (d - n * d.dot(n)).normalized()
        if ang: d = (d * math.cos(ang) + n.cross(d) * math.sin(ang)).normalized()
        q = p + d * (length / seg); q2, n2 = snap(q, lift0 + (lift1 - lift0) * f ** 1.5)
        if curl: q2 = q2 + n2 * curl * f ** 2
        pts.append(q2); nrm.append(n2); p, n = q2, n2
    return pts, nrm
def roots(keep, spacing, rng, lo=0.):                                # even-ish root spread over the scalp (dart throwing on the base)
    cand = []
    for p in BASE.polygons:
        c = p.center
        if keep(c): cand.append(c.copy())
    rng.shuffle(cand); out = []
    for c in cand:
        if all((c - o).length > spacing for o in out): out.append(c)
    return out
def hairline_pts(keep, step):                                       # points on the hairline (boundary of the kept scalp), every `step`
    bm = bmesh.new(); bm.from_mesh(BASE); bmesh.ops.delete(bm, geom=[f for f in bm.faces if not keep(f.calc_center_median())], context="FACES")
    bd = [v.co.copy() for v in bm.verts if v.is_boundary and v.link_faces]; bm.free(); out = []
    for c in sorted(bd, key=lambda c: (c.y, c.x)):
        if all((c - o).length > step for o in out): out.append(c)
    return out
C0 = V((0, -.005, 1.70))
def cards(M, pts, dirf, length, width, lift=.0012, back=.7, rng=None, against=False):
    for b in pts:                                                   # from inside the hair (dense end) out over the hairline onto the skin (sparse tips)
        L_, W_, B_ = length, width, back
        if rng:                                                     # irregular: own length, width, reach and a small turn each (no row of teeth)
            if rng.random() < .10: continue
            L_ = length * rng.uniform(.75, 1.3); W_ = width * rng.uniform(.75, 1.0); B_ = back * rng.uniform(.85, 1.1)
        _, n = snap(b, 0); d0 = -dirf(b) if against else b - C0; d0 = (d0 - n * d0.dot(n)).normalized()   # against = from inside the combed hair out to the hairline
        if rng: a_ = rng.uniform(-.12, .12); d0 = (d0 * math.cos(a_) + n.cross(d0) * math.sin(a_)).normalized()
        length, width = L_, W_; r = b - d0 * length * B_
        P_, N_ = [], []; p = r
        for i in range(3):
            q, nn = snap(p, lift + .0015 * i); P_.append(q); N_.append(nn); p = q + d0 * (length / 2)
        rows = []
        for q, nn in zip(P_, N_):
            s_ = d0.cross(nn).normalized(); rows.append((M.bm.verts.new(q - s_ * width / 2), M.bm.verts.new(q + s_ * width / 2)))
        for i in range(2):
            va, vb = .5 * i / 2, .5 * (i + 1) / 2
            M.quad(rows[i][0], rows[i][1], rows[i + 1][1], rows[i + 1][0], (0, va), (1, va), (1, vb), (0, vb))
def base_shell(M, keep, lift=.0012):
    bm = bmesh.new(); bm.from_mesh(BASE); bmesh.ops.delete(bm, geom=[f for f in bm.faces if not keep(f.calc_center_median())], context="FACES")
    bm.normal_update(); me = bpy.data.meshes.new("shell"); 
    for v in bm.verts: v.co += v.normal * lift
    bm.to_mesh(me); bm.free(); o = bpy.data.objects.new("shell", me); sc.collection.objects.link(o)
    dc = o.modifiers.new("d", "DECIMATE"); dc.ratio = 220 / max(1, len(me.polygons)); m2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data = m2
    for v in m2.vertices: v.co = snap(v.co, .003)[0]                 # reduced facets must not dip into the skull
    while m2.uv_layers: m2.uv_layers.remove(m2.uv_layers[0])       # the head's own UVs came along: drop them
    uv = m2.uv_layers.new(name="UVMap")
    for l in m2.loops:
        c = m2.vertices[l.vertex_index].co; uv.data[l.index].uv = (.38 + .24 * ((c.x + .1) / .2), .60 + .08 * ((c.y + .12) / .24))   # the solid middle of the lock (clear of the ragged root and tip)
    for p in m2.polygons: p.use_smooth = True
    return o

# ---------------- styles
CROWN = V((0, .045, 1.785))
def messy_dir(p):                                                   # out from the crown whorl; front falls forward onto the brow, sides down over the ears, back down
    d = p - CROWN; d.z = 0; d = d.normalized() if d.length > 1e-4 else V((0, -1, 0))
    g = V((0, 0, -1)); k = max(0., min(1., (1.76 - p.z) / .06))    # lower on the head -> more gravity
    return (d * (1 - .6 * k) + g * .6 * k).normalized()
TIE = snap(V((0, .15, 1.668)), .009)[0]                           # on the back of the skull + the hair's thickness
def tied_dir(p):                                                    # everything combed back to the tie point
    d = TIE - p; return d.normalized() if d.length > 1e-4 else V((0, 1, 0))
def piece_messy(seed=11):
    rng = random.Random(seed); M = Mesh(); JAGK[0] = 1.0; keep = lambda c: scalp(c, .004)
    shell_keep = lambda c: scalp(c, .018 if c.y < -.03 else .004)    # under the fringe the gaps show hair depth, not forehead
    R0 = roots(lambda c: scalp(c, .008), .025, rng)
    R0.sort(key=lambda c: -c.z)                                       # low roots first, top ones last (they lie on top)
    for r in R0[::-1]:
        L = rng.uniform(.065, .095) * (1.0 if r.y > -.06 else .85); seg = 5
        pts, nrm = march(r, messy_dir, L, seg, .0025 + rng.uniform(0, .002), rng.uniform(.006, .013), jitter=.35, curl=rng.uniform(-.002, .003), rng=rng)
        wd = [rng.uniform(.022, .030) * (1 - .55 * (i / seg) ** 1.3) for i in range(seg + 1)]; rd = [.0035 * (1 - .6 * i / seg) for i in range(seg + 1)]
        ribbon(M, pts, nrm, wd, rd, flip=rng.random() < .5)
    fr = hairline_pts(lambda c: scalp(c, 0), .010)
    cards(M, [b for b in fr if b.y < .03 or b.z < 1.66], messy_dir, .026, .020, back=.75)
    o = M.obj("H_Messy"); sh = base_shell(None, shell_keep); return [o, sh]
def piece_tied(seed=21):
    rng = random.Random(seed); M = Mesh(); JAGK[0] = .15
    PX = .032; part = lambda c: abs(c.x - PX) < .006 and c.y < .035 and c.z > 1.70          # a side parting on his left, front to crown
    keep = lambda c: scalp(c, .004)                                   # shell ends under the cards (the parting shows the dark shell as a shadow line)
    def pdir(p):                                                      # combed back to the tie, and away from the parting at the front
        d = tied_dir(p); k = max(0., min(1., (.03 - p.y) / .09)); side = 1 if p.x > PX else -1
        return (d + V((side * .45 * k, 0, 0))).normalized()
    R0 = [r for r in roots(lambda c: scalp(c, .005), .028, rng) if not part(r)]
    for r in sorted(R0, key=lambda c: (c - TIE).length)[::-1]:        # far roots first; the ones near the tie lie on top
        dist_ = (TIE - r).length
        if dist_ < .03: continue
        seg = 5 if dist_ > .09 else 3
        pts, nrm = march(r, pdir, dist_ * 1.0, seg, .0022, .0045, jitter=.06, rng=rng)
        wd = [rng.uniform(.020, .026) * (1 - .45 * (i / seg)) for i in range(seg + 1)]; rd = [.0022] * (seg + 1)
        ribbon(M, pts, nrm, wd, rd, flip=rng.random() < .5, v0=.5, v1=.78)   # the lock's middle: no tips here, they go into the band
    # the tail: 7 locks from the band down the back, gathered, slightly fanned and twisted
    for k in range(7):                                                # a round bundle: 7 locks round a 1.3 cm core, hanging from the band close over the nape and collar
        a = 2 * math.pi * k / 7 + rng.uniform(-.15, .15); rad = V((math.cos(a), math.sin(a) * .8, 0)); seg = 6; pts, nrm = [], []
        L = rng.uniform(.20, .24)
        for i in range(seg + 1):
            f = i / seg; r_ = .013 * (1 - .45 * f) + .004 * math.sin(f * 2.5 + k)
            zc = TIE.z + .006 - L * f; yc = float(np.interp(zc, [1.40, 1.46, 1.52, 1.58, 1.62, 1.70], [.118, .106, .090, .080, .046, TIE.y + .004]))   # hangs on the nape, over the collar, onto the upper back
            core = V((.004 * math.sin(f * 2 + .5), yc, zc))
            pts.append(core + rad * r_); nrm.append(rad.copy())
        wd = [.020 * (1 - .45 * (i / seg) ** 1.2) for i in range(seg + 1)]; rd = [.003 * (1 - .5 * i / seg) for i in range(seg + 1)]
        ribbon(M, pts, nrm, wd, rd, flip=k % 2 == 1)
    tops = [r for r in R0 if r.z > 1.745 and (TIE - r).length > .07]; rng.shuffle(tops)
    for r in tops[:8]:                                                # a few locks stand off the skull: breaks the smooth cap outline
        dist_ = (TIE - r).length; seg = 5
        pts, nrm = march(r, pdir, dist_ * .9, seg, .004, rng.uniform(.007, .011), jitter=.10, curl=rng.uniform(.001, .003), rng=rng)
        wd = [rng.uniform(.013, .018) * (1 - .4 * (i / seg)) for i in range(seg + 1)]; rd = [.0025] * (seg + 1)
        ribbon(M, pts, nrm, wd, rd, flip=rng.random() < .5, v0=.5, v1=.80)
    hl = hairline_pts(lambda c: scalp(c, 0), .008); hl = [b for b in hl if (b.y < .03 or b.z < 1.66) and not part(b)]
    cards(M, hl, tied_dir, .030, .020, back=.88, rng=rng, against=True)              # inner row: dense, mostly over the hair
    cards(M, hl[::2], tied_dir, .024, .016, back=.72, lift=.0009, rng=rng, against=True)  # outer row: sparse strands thinning onto forehead and temples
    o = M.obj("H_LongTied")
    bb = bmesh.new(); ring = []                                       # the band: a short 8-sided ring round the gathered hair
    for j in range(2):
        ring.append([bb.verts.new(TIE + V((0, .004 + .006 * j, -.006 - .006 * j)) + V((math.cos(2 * math.pi * k / 8) * .016, 0, math.sin(2 * math.pi * k / 8) * .013))) for k in range(8)])
    for k in range(8): bb.faces.new((ring[0][k], ring[0][(k + 1) % 8], ring[1][(k + 1) % 8], ring[1][k]))
    bmesh.ops.triangulate(bb, faces=bb.faces[:]); bme = bpy.data.meshes.new("band"); uvl = bb.loops.layers.uv.new("UVMap")
    for f in bb.faces:
        for l in f.loops: l[uvl].uv = (.5, .52)
    bb.to_mesh(bme); bb.free(); band = bpy.data.objects.new("band", bme); sc.collection.objects.link(band); band["band"] = 1
    sh = base_shell(None, keep); return [o, sh, band]
STY = {"messy medium": piece_messy, "long, tied": piece_tied}

# ---------------- material: tint x strand texture, cut-out alpha
IMG = make_tex(W + "/HairStrands.png")
def hair_mat(name, band=False):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]; m.surface_render_method = "DITHERED"
    tx = nt.nodes.new("ShaderNodeTexImage"); tx.image = IMG; tx.interpolation = "Smart"
    mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = "RGBA"; mx.blend_type = "MULTIPLY"; mx.inputs["Factor"].default_value = 1
    nt.links.new(tx.outputs["Color"], mx.inputs["A"]); nt.links.new(mx.outputs["Result"], b.inputs["Base Color"])
    gt = nt.nodes.new("ShaderNodeMath"); gt.operation = "GREATER_THAN"; gt.inputs[1].default_value = .45; nt.links.new(tx.outputs["Alpha"], gt.inputs[0]); nt.links.new(gt.outputs[0], b.inputs["Alpha"])
    b.inputs["Roughness"].default_value = .55; b.inputs["Specular IOR Level"].default_value = .35
    if band: nt.links.remove(mx.outputs["Result"].links[0]); b.inputs["Base Color"].default_value = (.03, .03, .03, 1); nt.links.remove(gt.outputs[0].links[0])
    return m, mx.inputs["B"]
MAT, TINT_IN = hair_mat("Hair"); BAND, _ = hair_mat("Band", band=True)
TINT = {"black": (.018, .016, .015), "dark brown": (.075, .045, .026), "light brown": (.20, .125, .07), "blond": (.46, .34, .19), "grey": (.38, .37, .35)}
def tint(k): TINT_IN.default_value = (*TINT[k], 1)

P = {}
for k, f in STY.items():
    if ONLY and k not in ONLY: continue
    obs = f()
    for o in obs: o.data.materials.clear(); o.data.materials.append(BAND if "band" in o.keys() else MAT)
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); P[k] = obs[0]
TR = {k: sum(len(p.vertices) - 2 for p in o.data.polygons) for k, o in P.items()}; print("HAIR2 TRIS", TR)

# ---------------- renders: grey world + sun as fit_undersuit4, suit orange
for m in bpy.data.materials:
    if m.use_nodes and m.name not in ("Hair", "Band"):
        for n in m.node_tree.nodes:
            if n.bl_idname == "ShaderNodeMix" and n.blend_type == "MULTIPLY": n.inputs["B"].default_value = (1.72, .60, .10, 1)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .37, 1)
for o in [o for o in sc.objects if o.type == "LIGHT"]: bpy.data.objects.remove(o)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l)
cam = sc.camera or bpy.data.objects.new("c", bpy.data.cameras.new("c"))
if cam.name not in sc.collection.objects: sc.collection.objects.link(cam)
sc.camera = cam
def shot(n, az, t=(0, -.02, 1.67), osz=.34, el=.10, res=520):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 6; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    cam.data.type = "ORTHO"; cam.data.ortho_scale = osz; sc.render.resolution_x = sc.render.resolution_y = res; sc.render.filepath = f"{R}/{n}.png"; bpy.ops.render.render(write_still=True)
for k, o in P.items():
    for q in P.values(): q.hide_render = q is not o
    tg = k.split(",")[0].replace(" ", "_")
    tint("dark brown")
    for az in (0, 35, 90, 160): shot(f"h2_{tg}_{az}", az, t=(0, -.0, 1.64) if "long" in k else (0, -.02, 1.67), osz=.40 if "long" in k else .34, el=.10)
    shot(f"h2_{tg}_far", 30, t=(0, 0, 1.40), osz=1.0, res=180)
    for c in ("black", "blond", "grey"): tint(c); shot(f"h2_{tg}_t_{c}", 35 if "long" not in k else 130, t=(0, -.0, 1.64) if "long" in k else (0, -.02, 1.67), osz=.40 if "long" in k else .34)
json.dump({"tris": TR}, open(f"{R}/hair2_info.json", "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=W + "/Hair_v02.blend"); print("HAIR2 DONE")
