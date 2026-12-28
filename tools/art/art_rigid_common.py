# ART-1 shared helpers for Tripo-segment -> rigid-part props (pistol, turret).
# Import from a Blender script:  sys.path.append(<tools/art>); from art_rigid_common import *
# Same method as tools/art_kindler_rigid_v01.py (Z-order atlas of power-of-two tiles), but tile sizes come
# from each part's SURFACE AREA, so texel density is the same on every part (the density lock).
import bpy, bmesh, math, numpy as np
from mathutils import Vector, Matrix

def load_seg(glb):
    """Import a Tripo segment GLB; returns {part index: object}, transforms applied, no parents."""
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=glb)
    P = {int(o.name.rsplit("_", 1)[1]): o for o in bpy.data.objects if o.type == 'MESH'}
    for o in list(bpy.data.objects):
        if o.type == 'MESH':
            mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    for o in list(bpy.data.objects):
        if o.type != 'MESH': bpy.data.objects.remove(o)
    return P

def transform_all(P, mat):
    for o in P.values():
        o.matrix_world = mat @ o.matrix_world
    bpy.ops.object.select_all(action='SELECT'); bpy.context.view_layer.objects.active = next(iter(P.values()))
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

def area(o):
    return sum(p.area for p in o.data.polygons) * 1.0

def _pixels(im):
    w, h = im.size; p = np.empty(w * h * 4, dtype=np.float32); im.pixels.foreach_get(p); return p.reshape(h, w, 4)

def _resize(p, n):
    h = p.shape[0]; f = max(1, h // n)
    if f > 1: p = p[:h - h % f, :h - h % f].reshape(h // f, f, h // f, f, 4).mean((1, 3))
    h = p.shape[0]
    if h == n: return p
    x = (np.arange(n) + 0.5) * h / n - 0.5; x0 = np.clip(np.floor(x).astype(int), 0, h - 1); x1 = np.clip(x0 + 1, 0, h - 1); fx = np.clip(x - x0, 0, 1)
    r = p[x0] * (1 - fx)[:, None, None] + p[x1] * fx[:, None, None]
    return r[:, x0] * (1 - fx)[None, :, None] + r[:, x1] * fx[None, :, None]

def _lanczos_w(h, n, a=3):
    """(n x h) Lanczos-a weights for resampling h samples to n (down or up)."""
    f = max(h / n, 1.0); x = (np.arange(n) + 0.5) * h / n - 0.5
    j = np.arange(h)[None, :]; d = (j - x[:, None]) / f
    w = np.sinc(d) * np.sinc(d / a) * (np.abs(d) < a)
    return (w / w.sum(1, keepdims=True)).astype(np.float32)

def _resize_lanczos(p, n):
    """Sharper shrink than the box mean (ART-1 PS2 pass, fix b): rivet edges and seams survive."""
    h, w = p.shape[:2]; Wy, Wx = _lanczos_w(h, n), _lanczos_w(w, n)
    r = (Wy @ p.reshape(h, -1)).reshape(n, w, 4)
    return np.clip(np.einsum('jx,ixc->ijc', Wx, r), 0, 1)

def _morton(i):
    x = y = 0
    for b in range(12): x |= ((i >> (2 * b)) & 1) << b; y |= ((i >> (2 * b + 1)) & 1) << b
    return x, y

def atlas(P, N, name, path, gain=1.0, extra=None, resample="box"):
    """Pack every part's own Tripo texture into ONE N x N atlas, tile size by surface area. Returns (material, info).
    extra = {key: s x s x 4 float array}: hand-made tiles (worn brass, dark inner plate) packed after the parts,
    not scaled by gain; their (x, y, s) slots come back in info["extra"]."""
    imgs = {i: [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0] for i, o in P.items()}
    A_ = {i: max(area(o), 1e-6) for i, o in P.items()}; tot = sum(A_.values())
    def sizes(k):
        s = {}
        for i in P:
            want = math.sqrt(A_[i] / tot * N * N * k)
            s[i] = max(4, min(N // 2, 2 ** int(round(math.log2(max(want, 1))))))
        return s
    k = 1.0
    extra = extra or {}; ex_px = sum(a.shape[0] ** 2 for a in extra.values())
    while True:
        S = sizes(k)
        if sum(v * v for v in S.values()) + ex_px <= N * N: break
        k *= 0.9
    A = np.zeros((N, N, 4), dtype=np.float32); cur = 0; slot = {}
    for i in sorted(S, key=lambda q: -S[q]):
        s = S[i]; cur = -(-cur // (s * s)) * (s * s); mx, my = _morton(cur // (s * s)); x, y = mx * s, my * s; cur += s * s
        slot[i] = (x, y, s); A[y:y + s, x:x + s] = (_resize_lanczos if resample == "lanczos" else _resize)(_pixels(imgs[i]), s)
    A[..., :3] = np.clip(A[..., :3] * gain, 0, 1); A[..., 3] = 1
    ex_slot = {}
    for key in sorted(extra, key=lambda q: -extra[q].shape[0]):
        s = extra[key].shape[0]; cur = -(-cur // (s * s)) * (s * s); mx, my = _morton(cur // (s * s)); x, y = mx * s, my * s; cur += s * s
        ex_slot[key] = (x, y, s); A[y:y + s, x:x + s] = extra[key]
    img = bpy.data.images.new(name, N, N, alpha=False); img.pixels.foreach_set(A.ravel())
    img.filepath_raw = path; img.file_format = 'PNG'; img.save()
    M = bpy.data.materials.new(name.replace("atlas", "M")); M.use_nodes = True
    bs = M.node_tree.nodes["Principled BSDF"]; tx = M.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = img; tx.interpolation = 'Closest'
    M.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"]); bs.inputs["Roughness"].default_value = 0.6; bs.inputs["Metallic"].default_value = 0.55
    for i, o in P.items():
        x, y, s = slot[i]; uv = o.data.uv_layers[0].data; c = np.empty(len(uv) * 2, dtype=np.float32); uv.foreach_get("uv", c); c = np.clip(c.reshape(-1, 2), 0, 1)
        uv.foreach_set("uv", ((np.array([x, y]) + 0.5 + c * (s - 1)) / N).astype(np.float32).ravel()); o.data.materials.clear(); o.data.materials.append(M)
    used = cur / (N * N)
    # texel density: pixels per metre = tile side / sqrt(part area)  (Tripo UVs fill each tile only partly, so this is an upper bound)
    dens = {i: slot[i][2] / math.sqrt(A_[i]) for i in P}
    return M, dict(N=N, used=round(used, 2), area_m2=round(tot, 4), px_per_m_min=round(min(dens.values())), px_per_m_max=round(max(dens.values())),
                   px_per_m_main=round(dens[max(A_, key=A_.get)]), extra=ex_slot,
                   resample=resample, part_slots={str(i): slot[i] for i in slot})

def join(P, dst, *srcs):
    bpy.ops.object.select_all(action='DESELECT')
    for s in srcs: P[s].select_set(True)
    P[dst].select_set(True); bpy.context.view_layer.objects.active = P[dst]; bpy.ops.object.join()
    for s in srcs: del P[s]
    return P[dst]

def bbox(o, world=True):
    v = [(o.matrix_world @ x.co) if world else x.co for x in o.data.vertices]
    return Vector([min(p[i] for p in v) for i in range(3)]), Vector([max(p[i] for p in v) for i in range(3)])

def set_origin(o, pivot):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.context.scene.cursor.location = pivot; bpy.ops.object.origin_set(type='ORIGIN_CURSOR'); o.rotation_mode = 'XYZ'

def parent_keep(o, parent):
    mw = o.matrix_world.copy(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted(); o.matrix_world = mw

def rename(o, name):
    o.name = name; o.data.name = name

def empty(name, loc, parent=None, size=0.05):
    e = bpy.data.objects.new(name, None); e.empty_display_type = 'SINGLE_ARROW'; e.empty_display_size = size
    bpy.context.scene.collection.objects.link(e); e.location = loc; bpy.context.view_layer.update()
    if parent: parent_keep(e, parent)
    return e

def cut(o, co, no, name):
    """Bisect o by plane (co, no): o keeps the -no side, the returned new object the +no side, holes filled."""
    n = o.copy(); n.data = o.data.copy()
    for c in o.users_collection: c.objects.link(n)
    rename(n, name)
    for ob, inner, outer in ((o, False, True), (n, True, False)):
        mi = ob.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(ob.data)
        r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=mi @ co, plane_no=(mi.to_3x3() @ no).normalized(), clear_inner=inner, clear_outer=outer)
        ed = [e for e in r["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if ed: bmesh.ops.holes_fill(bm, edges=ed)
        bm.to_mesh(ob.data); bm.free()
    return n

def box(name, lo, hi, mat, uv_xy=(0.02, 0.02)):
    """A simple box part (stops, lugs). UVs all point at one atlas texel area (uv_xy)."""
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector([(lo[i] + hi[i]) / 2 + v.co[i] * (hi[i] - lo[i]) for i in range(3)])
    uvl = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        for k, l in enumerate(f.loops): l[uvl].uv = (uv_xy[0] + 0.01 * (k in (1, 2)), uv_xy[1] + 0.01 * (k in (2, 3)))
    bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(mat)
    return o

def dissolve(o, deg=4.0):
    """Limited dissolve (flat areas only, UV seams kept): removes verts on flat slabs, never moves the silhouette."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(deg), use_dissolve_boundaries=False, verts=bm.verts[:], edges=bm.edges[:], delimit={'UV', 'MATERIAL'})
    bm.to_mesh(o.data); bm.free()

def fill_holes(o, max_sides=64):
    bm = bmesh.new(); bm.from_mesh(o.data)
    ed = [e for e in bm.edges if e.is_boundary]
    n = 0
    if ed: n = len(bmesh.ops.holes_fill(bm, edges=ed, sides=max_sides)["faces"])
    bm.to_mesh(o.data); bm.free(); return n

def stats(objs):
    v = t = 0
    for o in objs:
        if o.type != 'MESH': continue
        o.data.calc_loop_triangles(); v += len(o.data.vertices); t += len(o.data.loop_triangles)
    return v, t

def export_fbx(objs, path):
    """Same settings as tools/art/raider4_export_fbx.py (the import the Coder already did)."""
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'MESH', 'EMPTY'}, apply_scale_options='FBX_SCALE_UNITS',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=False, use_custom_props=True, mesh_smooth_type='FACE',
                             path_mode='COPY', embed_textures=False)

def turntable(objs, out, size, centre, res=640, ground_z=0.0, views=(("front", 0), ("threeq", 40), ("side", 90), ("back", 200)), el=18, ortho=None, dist=1.9):
    """4 Eevee (ray tracing) views on a neutral grey ground; returns list of png paths."""
    sc = bpy.context.scene; sc.render.engine = 'BLENDER_EEVEE'
    try: sc.eevee.use_raytracing = True
    except Exception: pass
    sc.render.resolution_x = sc.render.resolution_y = res; sc.view_settings.view_transform = 'Standard'
    w = bpy.data.worlds.new("grey"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
    gm = bpy.data.materials.new("ground_grey"); gm.use_nodes = True; gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.32, 0.32, 0.33, 1)
    gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = 0.9
    bpy.ops.mesh.primitive_plane_add(size=size * 30, location=(centre.x, centre.y, ground_z)); g = bpy.context.active_object; g.name = "TT_Ground"; g.data.materials.append(gm)
    sun = bpy.data.objects.new("TT_Sun", bpy.data.lights.new("TT_Sun", 'SUN')); sun.data.energy = 3.2; sun.data.angle = math.radians(3)
    sun.rotation_euler = (math.radians(48), 0, math.radians(-35)); sc.collection.objects.link(sun)
    fill = bpy.data.objects.new("TT_Fill", bpy.data.lights.new("TT_Fill", 'SUN')); fill.data.energy = 1.1; fill.rotation_euler = (math.radians(60), 0, math.radians(150)); sc.collection.objects.link(fill)
    cam = bpy.data.objects.new("TT_Cam", bpy.data.cameras.new("TT_Cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.lens = 50; paths = []
    if ortho: cam.data.type = 'ORTHO'; cam.data.ortho_scale = ortho
    for nm, ang in views:
        r = math.radians(ang); e = math.radians(el); d = size * dist
        cam.location = (centre.x - d * math.sin(r) * math.cos(e), centre.y - d * math.cos(r) * math.cos(e), centre.z + d * math.sin(e))
        cam.rotation_euler = (math.pi / 2 - e, 0, -r)
        p = f"{out}_{nm}.png"; sc.render.filepath = p; bpy.ops.render.render(write_still=True); paths.append(p)
    return paths, [g, sun, fill, cam]

def uv_tile(o, slot, N):
    """Map every face of o onto one atlas tile (x, y, s): each face fills the whole tile, so the tile's border = the face's edge
    (worn edges on brass, rivets on plates). Planar projection on the face's dominant axis."""
    x, y, s = slot; bm = bmesh.new(); bm.from_mesh(o.data)
    uvl = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal; ax = max(range(3), key=lambda i: abs(n[i])); a, b = [i for i in range(3) if i != ax]
        pts = [(l.vert.co[a], l.vert.co[b]) for l in f.loops]
        lo = [min(p[i] for p in pts) for i in (0, 1)]; hi = [max(p[i] for p in pts) for i in (0, 1)]
        for l, p in zip(f.loops, pts):
            u = (p[0] - lo[0]) / max(hi[0] - lo[0], 1e-6); v = (p[1] - lo[1]) / max(hi[1] - lo[1], 1e-6)
            l[uvl].uv = ((x + 0.5 + u * (s - 1)) / N, (y + 0.5 + v * (s - 1)) / N)
    bm.to_mesh(o.data); bm.free()

def fill_holes_tile(o, slot, N, max_sides=64):
    """Close open edges with new faces that use one plain atlas tile (dark inner plate); the rest keeps its UVs."""
    x, y, s = slot; bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv.verify()
    ed = [e for e in bm.edges if e.is_boundary]; new = []
    if ed: new = bmesh.ops.holes_fill(bm, edges=ed, sides=max_sides)["faces"]
    c = ((x + s / 2) / N, (y + s / 2) / N)
    for f in new:
        for l in f.loops: l[uvl].uv = c
    bm.to_mesh(o.data); bm.free(); return len(new)


# ---------------------------------------------------------------- ART-1 PS2 pass (fix a + b of "Art - Tripo to PS2 look v01.md")
def quantise(px, k=16, mask=None, iters=12, seed=1):
    """k-means palette on RGB of the masked pixels (h x w x 4), in place. Returns the palette (k x 3)."""
    h, w = px.shape[:2]; m = np.ones((h, w), bool) if mask is None else mask
    rgb = np.clip(px[..., :3][m], 0, 1) ** (1 / 2.2); rng = np.random.default_rng(seed)
    fit = rgb[rng.choice(len(rgb), min(len(rgb), 30000), replace=False)]
    lum = fit @ np.array([0.3, 0.59, 0.11], np.float32); order = np.argsort(lum)
    C = fit[order[np.linspace(0, len(fit) - 1, k).astype(int)]].copy()           # start: spread over the brightness range
    for _ in range(iters):
        lab = np.argmin(((fit[:, None, :] - C[None]) ** 2).sum(-1), 1)
        for c in range(k):
            sel = fit[lab == c]
            if len(sel): C[c] = sel.mean(0)
    out = np.empty_like(rgb)
    for a in range(0, len(rgb), 65536):
        ch = rgb[a:a + 65536]; out[a:a + 65536] = C[np.argmin(((ch[:, None, :] - C[None]) ** 2).sum(-1), 1)]
    px[..., :3][m] = out ** 2.2; return C

def _bake_to(objs, M, img, kind, margin=2, samples=32):
    """Bake into img through M's active image node (every obj in objs uses M)."""
    nt = M.node_tree; node = nt.nodes.new("ShaderNodeTexImage"); node.image = img; nt.nodes.active = node
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = samples; sc.cycles.device = 'CPU'
    sc.render.bake.margin = margin; sc.render.bake.margin_type = 'EXTEND'; sc.render.bake.use_clear = True
    bpy.ops.object.bake(type=kind, margin=margin)
    nt.nodes.remove(node)
    p = np.empty(img.size[0] * img.size[1] * 4, np.float32); img.pixels.foreach_get(p); return p.reshape(img.size[1], img.size[0], 4)

def ps2_pass(objs, M, atlas_img, part_slots, path, bake=True, k=16, ao_dist=0.25, bevel_r=0.012,
             ao_dark=0.45, edge_amt=0.35, edge_rgb=(0.74, 0.75, 0.77), samples=32, ao_gate=0.4, debug=None, median=0):
    """Fix a (baked cavity + worn bright edges, Tripo part tiles only) + fix b (16-colour palette) on an atlas.
    objs: the meshes that use M (rest pose). part_slots: {i: (x, y, s)} from atlas() info - hand-made tiles are left alone.
    Bake = Cycles, allowed for texture baking only. Saves the atlas to path; returns info."""
    W_, H_ = atlas_img.size; A = np.empty(W_ * H_ * 4, np.float32); atlas_img.pixels.foreach_get(A); A = A.reshape(H_, W_, 4)
    mask = np.zeros((H_, W_), bool)
    for (x, y, s) in part_slots.values(): mask[y:y + s, x:x + s] = True
    info = dict(baked=bake, k=k)
    if bake:
        objs = [o for o in objs if o.type == 'MESH' and M.name in [m.name for m in o.data.materials]]
        w = bpy.context.scene.world or bpy.data.worlds.new("W"); bpy.context.scene.world = w; w.light_settings.distance = ao_dist
        ao_img = bpy.data.images.new("bake_ao", W_, H_, alpha=False, float_buffer=True)
        ao = _bake_to(objs, M, ao_img, 'AO', samples=samples)[..., 0]
        # edge mask: 1 - dot(bevelled normal, true normal) -> bright on every hard edge, baked as emission
        nt = M.node_tree; bs = nt.nodes["Principled BSDF"]; outn = nt.nodes["Material Output"]; old = outn.inputs[0].links[0].from_socket
        geo = nt.nodes.new("ShaderNodeNewGeometry"); bev = nt.nodes.new("ShaderNodeBevel"); bev.inputs["Radius"].default_value = bevel_r; bev.samples = 8
        dot = nt.nodes.new("ShaderNodeVectorMath"); dot.operation = 'DOT_PRODUCT'
        inv = nt.nodes.new("ShaderNodeMath"); inv.operation = 'MULTIPLY_ADD'; inv.inputs[1].default_value = -6.0; inv.inputs[2].default_value = 6.0; inv.use_clamp = True
        em = nt.nodes.new("ShaderNodeEmission")
        nt.links.new(geo.outputs["Normal"], dot.inputs[0]); nt.links.new(bev.outputs["Normal"], dot.inputs[1])
        nt.links.new(dot.outputs["Value"], inv.inputs[0]); nt.links.new(inv.outputs[0], em.inputs["Color"]); nt.links.new(em.outputs[0], outn.inputs[0])
        ed_img = bpy.data.images.new("bake_edge", W_, H_, alpha=False, float_buffer=True)
        edge = _bake_to(objs, M, ed_img, 'EMIT', samples=samples)[..., 0]
        nt.links.new(old, outn.inputs[0])
        for n in (geo, bev, dot, inv, em): nt.nodes.remove(n)
        bpy.context.scene.render.engine = 'BLENDER_EEVEE'
        ao = np.clip(ao, 0, 1); edge = np.clip(edge, 0, 1)
        conv = edge * np.clip((ao - ao_gate) / 0.3, 0, 1)                     # bright only on open (convex) edges, not in crevices
        dark = 1 - ao_dark * (1 - ao)
        rgb = A[..., :3] * dark[..., None]
        rgb = rgb * (1 - edge_amt * conv[..., None]) + np.array(edge_rgb, np.float32) * (edge_amt * conv[..., None])
        A[..., :3] = np.where(mask[..., None], np.clip(rgb, 0, 1), A[..., :3])
        if debug:
            for nm, im in (("ao", ao), ("edge", edge), ("conv", conv)):
                d = bpy.data.images.new("dbg_" + nm, W_, H_, alpha=False); q = np.ones((H_, W_, 4), np.float32); q[..., :3] = im[..., None]
                d.pixels.foreach_set(q.ravel()); d.filepath_raw = debug + "_" + nm + ".png"; d.file_format = 'PNG'; d.save(); bpy.data.images.remove(d)
        info.update(ao_mean=round(float(ao[mask].mean()), 3), edge_cover=round(float((conv[mask] > 0.3).mean()), 3))
        for im in (ao_img, ed_img): bpy.data.images.remove(im)
    for _ in range(median):                                               # 3x3 median on part tiles: kills Tripo speckle before the palette
        P_ = np.pad(A[..., :3], ((1, 1), (1, 1), (0, 0)), mode='edge')
        st = np.stack([P_[1 + dy:1 + dy + H_, 1 + dx:1 + dx + W_] for dy in (-1, 0, 1) for dx in (-1, 0, 1)])
        A[..., :3] = np.where(mask[..., None], np.median(st, 0), A[..., :3]); info["median"] = median
    if k: quantise(A, k, mask); info["palette_on"] = "part tiles"
    A[..., 3] = 1; atlas_img.pixels.foreach_set(A.ravel()); atlas_img.filepath_raw = path; atlas_img.file_format = 'PNG'; atlas_img.save()
    return info
