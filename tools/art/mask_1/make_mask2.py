# MASK-2 (2 Jan 2027, director): "For the mask. Can we try something like the photo attached ? The knitting can be the same color as
# the suit. And. We need to work how the neck collar meet the mask too."  Ref 4 = ribbed knit balaclava + padded goggle band (shape and
# coverage only, made ours). Knit takes the suit tint (T mask). Rib: the big rib direction is modelled into the silhouette (alternating
# columns), the rest is in the 256 texture + a tangent-space normal map (MASK-1b's shared weak point was the flat look).
# Three collar joins, one object each:  a = knit neck tucked INSIDE the collar,  b = knit neck flared OVER the collar,
#                                        c = rolled knit edge sitting ON the collar rim.
# Head x0.92 (shared code), collar + body untouched, no skin drawn under the knit.
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask2.py -- <work dir>
import os, math
_lib = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "make_mask1.py"), encoding="utf8").read().split("# ---------------- build all three")[0]
exec(_lib)
O = V((0, -.009, 0))                                              # collar axis (measured: collar x +-.0726, y -.0905..+.0605)
def hdir(th): return V((math.sin(th), -math.cos(th), 0))
def collar_at(th):
    """rim z and wall radius (from the collar axis) at angle th; the collar is one thin wall (~1.5 mm at the rim)."""
    d = hdir(th)
    for z in np.arange(1.640, 1.540, -.001):
        o = V((O.x, O.y, z)); h = SB.ray_cast(o + d * .2, -d, .2)
        if h[0] is not None and (h[0] - o).length < .095: return float(z), (h[0] - o).length
    return 1.56, .08
def wall_r(th, z):
    d = hdir(th); o = V((O.x, O.y, z)); h = SB.ray_cast(o + d * .2, -d, .2)
    return (h[0] - o).length if h[0] is not None and (h[0] - o).length < .095 else None
def skin_r(th, z):
    d = hdir(th); o = V((O.x, O.y, z)); h = HB.ray_cast(o + d * .3, -d, .3)
    return (h[0] - o).length if h[0] is not None else .03
NU = 20; TH = [2 * math.pi * j / NU for j in range(NU)]
RIB = .0013                                                        # modelled big rib: every other column stands out
COL = [collar_at(th) for th in TH]
def neck_rows(join):
    """rows of points below the head shell, per column; returns K x NU x 3."""
    rows = []
    def ring(fn):
        r_ = []
        for j, th in enumerate(TH):
            z, r = fn(j, th); r += RIB * (j % 2); r_.append(np.array((O.x, O.y, z)) + np.array(hdir(th)) * r)
        rows.append(r_)
    T = .0042
    ring(lambda j, th: (COL[j][0] + .016, skin_r(th, COL[j][0] + .016) + T))
    if join == "a":                                                # tucked inside: hugs the neck down into the collar
        for dz in (.002, -.014, -.030):
            def f(j, th, dz=dz):
                z = COL[j][0] + dz; s = skin_r(th, z) + T; w = wall_r(th, z)
                return z, (min(s, w - .003) if w else s) if s + .0 < (w or 1) else max(skin_r(th, z) + .0015, (w or s) - .003)
            ring(f)
    elif join == "b":                                              # flared over: bridges out over the rim and hangs outside the wall
        ring(lambda j, th: (COL[j][0] + .007, max(skin_r(th, COL[j][0] + .007) + T, COL[j][1] + .006)))
        for dz, add in ((-.008, .0065), (-.020, .010), (-.032, .016)):
            ring(lambda j, th, dz=dz, add=add: (COL[j][0] + dz, (wall_r(th, COL[j][0] + dz) or COL[j][1]) + add))
        ring(lambda j, th: (COL[j][0] - .034, (wall_r(th, COL[j][0] - .034) or COL[j][1]) + .008))          # lip turned in: shows the thickness
    else:                                                          # rolled edge: goes in over the rim, rolls back out and sits on it
        ring(lambda j, th: (COL[j][0] + .003, COL[j][1] - .004))
        RR = .0075
        for ph in (200, 130, 65, 5, -45):
            p_ = math.radians(ph)
            ring(lambda j, th, p_=p_: (COL[j][0] + .005 + RR * math.sin(p_), COL[j][1] + .0005 + RR * math.cos(p_)))
    return np.array(rows)
EYE_EL = math.degrees(math.asin((EYES[0].z - C.z) / .11))
def build(join):
    rows = [("el", e) for e in (78, 56, 34, 14, -6, -24)]
    def th_(k, j, th, val): return .0042 + RIB * (j % 2) * (val < 74)
    P, _ = shell(rows, NU, th_, smooth=3)
    N = neck_rows(join); PP = np.concatenate([P, N], 0)
    top = C + V((0, .004, 1)) * ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + .0045)
    verts, faces = grid_mesh(PP, True, pole_top=top)
    b = Build(); b.add(verts, faces, 1, uvgrid(len(PP), NU) + [(0, 0)])
    hood = b.obj("tmp"); HBo = objBVH(hood)
    def on_hood(th, el, off):
        d = dirn(th, RAD(el)); h = HBo.ray_cast(C + d * .3, -d, .3); return (h[0] if h[0] is not None else C + d * .1) + d * off
    # padded band: dips over the nose bridge, widest round the lenses, narrows to the temples
    NC = 14; TB = [RAD(-100 + 200 * q / NC) for q in range(NC + 1)]
    def el_hi(a): return EYE_EL + 21 - 9 * sstep(a, RAD(50), RAD(100))                              # v2: wide padded band, lenses sit inside it
    def el_lo(a): return EYE_EL - 23 + 12 * (1 - sstep(a, RAD(4), RAD(22))) + 9 * sstep(a, RAD(55), RAD(100))
    band = []
    for fr, off in ((0, .0020), (.25, .0068), (.75, .0068), (1, .0020)):
        band.append([on_hood(th, el_lo(abs(th)) + (el_hi(abs(th)) - el_lo(abs(th))) * fr, off) for th in TB])
    for r_ in band:                                                # v2: even out the band over the hood facets (no saw on its edges)
        rad = [ (q - C).length for q in r_ ]
        for _ in range(3): rad = [rad[0]] + [max(rad[i], .25 * rad[i - 1] + .5 * rad[i] + .25 * rad[i + 1]) for i in range(1, len(rad) - 1)] + [rad[-1]]
        for i, q in enumerate(r_): r_[i] = C + (q - C).normalized() * rad[i]
    v, f = loft(band, closed_ring=False); b.add(v, f, 2)
    # strap round the back of the head (carries the back view with the rib)
    NS = 8; TS_ = [RAD(100 + 160 * q / NS) for q in range(NS + 1)]; strap = []
    for de, off in ((-4.5, .0012), (0, .0042), (4.5, .0012)):
        strap.append([on_hood(th, EYE_EL + 1 + de, off) for th in TS_])
    v, f = loft(strap, closed_ring=False); b.add(v, f, 5)
    bobj = Build(); bobj.add([q for r in band for q in r], loft(band, closed_ring=False)[1], 2); bo = bobj.obj("tmpb"); BB = objBVH(bo)
    # two big round lenses in steel-grey rims, set into the band
    for sx in (1, -1):
        th = RAD(27 * sx); d = dirn(th, RAD(EYE_EL - 1)); p0 = BB.ray_cast(C + d * .3, -d, .3)[0]
        n = (d + V((0, -.9, 0))).normalized()
        r0 = ring_pts(p0 - n * .001, n, V((0, 0, 1)), .0255, .0235, 10); c1 = p0 + n * .0045
        r1 = ring_pts(c1, n, V((0, 0, 1)), .0245, .0225, 10); r2 = ring_pts(c1 - n * .0015, n, V((0, 0, 1)), .0200, .0182, 10)
        v, f = loft([r0, r1]); b.add(v, f, 3)
        v, f = loft([r1, r2]); b.add(v, f, 3)
        v, f = loft([r2], cap=c1 + n * .0012); b.add(v, f, 4)
        for de in (6, -8):                                          # press studs at the temple
            ts = RAD(92 * sx); ds = dirn(ts, RAD(EYE_EL + de)); ps = BB.ray_cast(C + ds * .3, -ds, .3)[0]
            if ps is None: ps = on_hood(ts, EYE_EL + de, .006)
            s0 = ring_pts(ps - ds * .0005, ds, V((0, 0, 1)), .0042, .0042, 5); s1 = ring_pts(ps + ds * .0022, ds, V((0, 0, 1)), .0036, .0036, 5)
            v, f = loft([s0, s1], cap=ps + ds * .0028); b.add(v, f, 6)
    for o in (hood, bo): bpy.data.objects.remove(o)
    return b
# ---------------- tangent bake (for the tangent-space normal map)
def bake_tan(o):
    m = o.data.materials[0]; nt = m.node_tree; em = next(nd for nd in nt.nodes if nd.type == "EMISSION"); tx = nt.nodes.active
    for l in list(nt.links):
        if l.to_node == em: nt.links.remove(l)
    tg = nt.nodes.new("ShaderNodeTangent"); tg.direction_type = "UV_MAP"; tg.uv_map = o.data.uv_layers[0].name
    vm = nt.nodes.new("ShaderNodeVectorMath"); vm.operation = "MULTIPLY_ADD"; vm.inputs[1].default_value = (.5, .5, .5); vm.inputs[2].default_value = (.5, .5, .5)
    nt.links.new(tg.outputs[0], vm.inputs[0]); nt.links.new(vm.outputs[0], em.inputs[0])
    img = bpy.data.images.new("tan", TS, TS, float_buffer=True); tx.image = img; sc.cycles.samples = 1
    bpy.ops.object.bake(type="EMIT", margin=4, margin_type="EXTEND")
    return np.array(img.pixels[:], np.float32).reshape(TS, TS, 4)[..., :3] * 2 - 1
# ---------------- paint: suit-coloured rib knit, padded band, frosted lenses; our world = worn + frosted (breath rime at the mouth)
def paint_knit(name, M, TAN):
    pid = np.round(M["prm"][..., 2] * 10).astype(int); p = M["pos"]; n = M["nrm"]; ao = np.clip(M["ao"], 0, 1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3)
    q = p - np.array(C); th = np.arctan2(q[..., 0], -q[..., 1]); rh = np.hypot(q[..., 0], q[..., 1]) + 1e-4
    NRIB = 40; ph = th * NRIB; hgt = .5 + .5 * np.cos(ph)                                   # rib height 0..1 (ribs follow the skull, meet at the crown)
    knit = pid == 1
    col = np.zeros((TS, TS, 3)); T = np.zeros((TS, TS)); rough = np.full((TS, TS), .85); metal = np.zeros((TS, TS))
    course = .5 + .5 * np.sin(p[..., 2] * 2 * np.pi / .0035)                                 # knit courses: small stitch bumps along each rib
    base = .50 * (.62 + .50 * hgt) * (1 + .05 * n1 + .03 * n2) * (.94 + .06 * course)
    col[knit] = np.stack([base] * 3, -1)[knit]; T[knit] = 1.
    col[pid == 2] = (np.array([.055, .050, .046]) * (1 + .12 * n1 + .08 * n2)[..., None])[pid == 2]; rough[pid == 2] = .7
    col[pid == 5] = (np.array([.050, .046, .042]) * (1 + .12 * n1)[..., None])[pid == 5]; rough[pid == 5] = .7
    col[pid == 3] = (np.array([.33, .34, .35]) * (1 + .15 * n2)[..., None])[pid == 3]; rough[pid == 3] = .45; metal[pid == 3] = .85
    lens = pid == 4; scr = np.abs(np.sin((p[..., 0] * 1.3 + p[..., 2]) * 1100 + 5 * n1)) > .97
    col[lens] = (np.array([.36, .38, .40]) * (1 + .25 * np.clip(n2, 0, 1))[..., None])[lens]; col[lens & scr] *= 1.5; rough[lens] = .32; metal[lens] = .55
    col[pid == 6] = [.45, .45, .44]; rough[pid == 6] = .4; metal[pid == 6] = .9
    # normal map: rib slope across the rib (around the head), stitch courses along it
    e_th = np.stack([np.cos(th), np.sin(th), np.zeros_like(th)], -1)
    A_RIB = .0011; slope = -A_RIB * (-.5 * NRIB * np.sin(ph)) / rh * knit
    e_z = np.array([0, 0, 1.]); cslope = -.0004 * (.5 * 2 * np.pi / .0035 * np.cos(p[..., 2] * 2 * np.pi / .0035)) * knit
    npert = n - slope[..., None] * e_th - cslope[..., None] * e_z
    npert /= np.linalg.norm(npert, axis=-1, keepdims=True) + 1e-6
    Tn = TAN - (TAN * n).sum(-1, keepdims=True) * n; Tn /= np.linalg.norm(Tn, axis=-1, keepdims=True) + 1e-6; Bn = np.cross(n, Tn)
    nts = np.stack([(npert * Tn).sum(-1), (npert * Bn).sum(-1), (npert * n).sum(-1)], -1); NM = nts * .5 + .5
    # wear + frost
    grime = np.clip(1 - ao, 0, 1) * .5 + .10 * np.clip(n3, 0, 1)
    col = col * (1 - .45 * grime)[..., None] * (.55 + .45 * ao)[..., None]
    top = np.clip(n[..., 2], 0, 1)
    frost = np.clip((top - .45) * 2.0, 0, 1) * np.clip(.2 + .8 * n1 + .3 * n3, 0, 1) * .7
    el = np.degrees(np.arcsin(np.clip(q[..., 2] / (np.linalg.norm(q, axis=-1) + 1e-6), -1, 1)))
    breath = knit * np.exp(-((th / .45) ** 2)) * np.exp(-(((el + 34) / 11) ** 2)) * np.clip(.55 + .7 * n2, 0, 1)        # breath rime over the mouth
    rim = (pid == 3) * np.clip(.3 + .9 * n2, 0, 1) * .6 + lens * np.clip(n2 - .2, 0, 1) * .8
    frost = np.clip(frost + breath * .9 * hgt + rim, 0, 1)                                                           # rime sits on the raised ribs
    fcol = np.array([.80, .84, .90]); col = col * (1 - .6 * frost)[..., None] + fcol * (.6 * frost)[..., None]
    rough = rough * (1 - frost) + .75 * frost; metal *= (1 - frost); T *= (1 - frost)
    col = np.clip(col, 0, 1)
    def save(a, nm, ch3=True):
        im = bpy.data.images.new(nm, TS, TS); px = np.ones((TS, TS, 4), np.float32); px[..., :3] = a if ch3 else a[..., None]
        im.pixels[:] = px.ravel(); im.filepath_raw = f"{OUT}/tex/{nm}.png"; im.file_format = "PNG"; im.save(); return im
    return [save(col, f"{name}_A"), save(T, f"{name}_T", False), save(rough, f"{name}_R", False), save(metal, f"{name}_M", False), save(NM, f"{name}_N")]
def material2(o, name, imgs):
    material(o, name, imgs[:4]); m = o.data.materials[0]; nt = m.node_tree; bs = nt.nodes["Principled BSDF"]
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = imgs[4]; imgs[4].colorspace_settings.name = "Non-Color"
    nm = nt.nodes.new("ShaderNodeNormalMap"); nm.space = "TANGENT"; nm.uv_map = o.data.uv_layers[0].name
    nt.links.new(t.outputs[0], nm.inputs["Color"]); nt.links.new(nm.outputs[0], bs.inputs["Normal"])
# ---------------- build the three joins
OBJS = {}
for jn in "abc":
    OBJS[jn] = build(jn).obj(f"PL_Mask4{jn}_Knit")
    print("OPTION", jn, OBJS[jn].name, "tris", sum(len(p.vertices) - 2 for p in OBJS[jn].data.polygons), "verts", len(OBJS[jn].data.vertices))
HO.hide_render = True
for k, o in OBJS.items():
    for o2 in OBJS.values(): o2.hide_render = o2 is not o; o2.hide_viewport = o2 is not o
    M = uv_and_maps(o); TAN = bake_tan(o); material2(o, f"PL_Mask4{k}", paint_knit(f"PL_Mask4{k}", M, TAN))
HO.hide_render = False
for k, o in OBJS.items():
    skin(o, over_collar_w=(k != "a")); o.hide_render = False; o.hide_viewport = False
    col = bpy.data.collections.new(f"MASK_{k}"); sc.collection.children.link(col); sc.collection.objects.unlink(o); col.objects.link(o)
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/Mask2_knit.blend", copy=True)
print("MASK2 BUILT", OUT + "/Mask2_knit.blend")
