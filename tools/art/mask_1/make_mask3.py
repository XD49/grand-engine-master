# MASK-3 (2 Jan 2027, director's verdict on MASK-2): the knit balaclava + goggles IS the head cover. "Tucked inside. And i like the
# color. Please fix. The eye glasses. Wrong proportion compare to reference. Also i like people can choose color of their suite and
# their balaclava differently. We might have different design of balaclava and goggle. As character customization."
# - join a (knit tucked inside the collar) only
# - goggles rebuilt to ref 4's measured proportions (fractions of head width W at lens height, see GOG below)
# - TWO swappable parts, each its own mesh + 256 texture set + lasting id, both per player (co-op):
#     PL_Balaclava_01  gear_id HEAD.BALACLAVA.KNIT_01   knit, its OWN tint mask + colour input (not the suit's)
#     PL_Goggles_01    gear_id EYES.GOGGLES.BAND_01     padded band + lenses + studs + strap, 100% on mixamorig:Head
# - rounder egg, rib with stitch depth (normal map, uneven), rime on the lens rims and over the mouth
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask3.py -- <work dir>
import os, math
_here = os.path.dirname(os.path.abspath(__file__))
exec(open(os.path.join(_here, "make_mask2.py"), encoding="utf8").read().split("# ---------------- build the three joins")[0])
# ---------------- ref 4 measured (front photo, px at one scale; W = head width at lens height = 730)
#   band width 700 (.96 W, runs to the temples), band top .31 W above the lens centre, bottom .29 W below under the lenses,
#   .14 W below between the eyes (it rises over the nose); lens rim 265 wide x 287 tall (.36 W x .39 W), gap between rims 79 (.11 W),
#   glass .29 W wide; studs at .07 W in from the silhouette, .07 W above and .08 W below the lens centre.
GOG = dict(band_w=.96, top=.31, bot=.29, bot_mid=.14, lens_w=.36, lens_h=.39, gap=.11, glass=.29, stud_in=.07)
NU = 24; TH = [2 * math.pi * j / NU for j in range(NU)]; COL = [collar_at(th) for th in TH]
LZ = 1.686                                                          # lens centre height (face 5 eyes 1.683)
def knit_shell():
    rows = [("el", e) for e in (80, 64, 48, 32, 16, 0, -14, -28)]
    def th_(k, j, th, val): return .0045 + RIB * (j % 2) * (val < 76)
    P, _ = shell(rows, NU, th_, smooth=6)
    # rounder egg: fill the dents toward a fitted ellipsoid above the lens line (push out only, never in)
    Q = P.reshape(-1, 3); up = Q[:, 2] > LZ
    ax = (Q[up, 0].max() - Q[up, 0].min()) / 2; ay = (Q[up, 1].max() - Q[up, 1].min()) / 2; cy = (Q[up, 1].max() + Q[up, 1].min()) / 2
    top = C.z + ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + .0055); az = top - LZ
    for k in range(P.shape[0]):
        for j in range(NU):
            p = P[k, j]; d = p - np.array((0, cy, LZ)); w = sstep(p[2], LZ - .01, LZ + .03)
            if w <= 0: continue
            s = 1 / math.sqrt((d[0] / ax) ** 2 + (d[1] / ay) ** 2 + (max(d[2], 0) / az) ** 2 + 1e-9)
            if s > 1: P[k, j] = p + d * (s - 1) * .8 * w
    N_ = neck_rows("a"); PP = np.concatenate([P, N_], 0)
    verts, faces = grid_mesh(PP, True, pole_top=V((0, cy + .004, top)))
    b = Build(); b.add(verts, faces, 1, uvgrid(len(PP), NU) + [(0, 0)]); return b
kb = knit_shell(); KNIT = kb.obj("PL_Balaclava_01"); KBV = objBVH(KNIT)
KX = np.array([v.co[:] for v in KNIT.data.vertices]); near = np.abs(KX[:, 2] - LZ) < .012
W = float(KX[near, 0].max() - KX[near, 0].min()); print("HEAD WIDTH W at lens height", round(W, 4))
# ---------------- goggles: band by cylinder casts onto the knit, lenses by front casts onto the band
def on_knit(th, z, off):
    o = V((0, C.y, z)); d = hd(th); h = KBV.ray_cast(o + d * .3, -d, .3)
    return (h[0] + h[1] * off) if h[0] is not None else o + d * .09
def build_goggles():
    b = Build(); NC = 18; TB = [RAD(-100 + 200 * q / NC) for q in range(NC + 1)]
    def ztop(a): return LZ + W * (GOG["top"] - .10 * sstep(a, RAD(55), RAD(98)))
    def zbot(a):
        mid = GOG["bot_mid"] + (GOG["bot"] - GOG["bot_mid"]) * sstep(a, RAD(3), RAD(16))
        return LZ - W * (mid - .10 * sstep(a, RAD(55), RAD(98)))
    band = []
    FR = ((0, .0022), (.15, .0075), (.5, .0085), (.85, .0075), (1, .0022))
    for fr, off in FR: band.append([on_knit(th, zbot(abs(th)) + (ztop(abs(th)) - zbot(abs(th))) * fr, off) for th in TB])
    AX = V((0, C.y, 0))
    for r_ in band:                                                # even out over the knit facets: no saw on the edges
        rad = [math.hypot(q.x, q.y - C.y) for q in r_]
        for _ in range(3): rad = [rad[0]] + [max(rad[i], .25 * rad[i - 1] + .5 * rad[i] + .25 * rad[i + 1]) for i in range(1, len(rad) - 1)] + [rad[-1]]
        for i, q in enumerate(r_):
            h = V((q.x, q.y - C.y, 0)); hl = h.length or 1; r_[i] = V((0, C.y, q.z)) + h * (rad[i] / hl)
    uvb = [(q / NC, fr) for fr, _ in FR for q in range(NC + 1)]
    v, f = loft(band, closed_ring=False); b.add(v, f, 2, uvb)
    bt = Build(); bt.add(v, f, 2); bo = bt.obj("tmp_band"); BB = objBVH(bo)
    # strap round the back
    NS = 8; TS_ = [RAD(96 + 168 * q / NS) for q in range(NS + 1)]; strap = []
    for de, off in ((-.055, .0015), (0, .0045), (.055, .0015)):
        strap.append([on_knit(th, LZ + W * (.03 + de), off) for th in TS_])
    v, f = loft(strap, closed_ring=False); b.add(v, f, 5)
    # lenses: rounded-square outline, a soft teardrop toward the outer-lower corner, projected from the front onto the band
    NL = 12; a0 = GOG["lens_w"] * W / 2; b0 = GOG["lens_h"] * W / 2; cx = (GOG["gap"] / 2 + GOG["lens_w"] / 2) * W
    def outline(sx, sc_):
        pts = []
        for i in range(NL):
            t = 2 * math.pi * i / NL; c, s = math.cos(t), math.sin(t)
            e = 2.6; r = (abs(c) ** e + abs(s) ** e) ** (-1 / e)
            x, z = a0 * r * c, b0 * r * s
            tear = max(0, c) * max(0, -s); x *= 1 + .10 * tear; z *= 1 + .10 * tear      # outer-lower corner pulled out a little
            pts.append((sx * (cx + x * sc_), LZ + z * sc_ - .004))
        return pts
    def front_hit(x, z):
        h = BB.ray_cast(V((x, -.5, z)), V((0, 1, 0)), .6)
        if h[0] is None: h = KBV.ray_cast(V((x, -.5, z)), V((0, 1, 0)), .6)
        n = h[1] if h[1].y < 0 else -h[1]; return h[0], n
    for sx in (1, -1):
        base, rim, inner, glass = [], [], [], []
        for (x, z), (xi, zi), (xg, zg) in zip(outline(sx, 1), outline(sx, .84), outline(sx, .80)):
            p, n = front_hit(x, z); base.append(p + n * .0008); rim.append(p + n * .0072)
            p, n = front_hit(xi, zi); inner.append(p + n * .0070)
            p, n = front_hit(xg, zg); glass.append(p + n * .0035)
        pc, nc = front_hit(sx * cx, LZ - .004)
        for rr, pid in (([base, rim], 3), ([rim, inner], 3), ([inner, glass], 3)):
            v, f = loft(rr); b.add(v, f, pid)
        v, f = loft([glass], cap=pc + nc * .0048); b.add(v, f, 4)
        for dz in (GOG["stud_in"] * .0 + .07, -.08):                 # two studs at each temple
            x = sx * (W / 2 - GOG["stud_in"] * W); p, n = front_hit(x, LZ + dz * W)
            s0 = ring_pts(p - n * .0005, n, V((0, 0, 1)), .0042, .0042, 6); s1 = ring_pts(p + n * .0024, n, V((0, 0, 1)), .0036, .0036, 6)
            v, f = loft([s0, s1], cap=p + n * .0031); b.add(v, f, 6)
    bpy.data.objects.remove(bo)
    return b
GOGO = build_goggles().obj("PL_Goggles_01")
# measure ours the same way as the ref (front projection, fractions of W)
GV = np.array([v.co[:] for v in GOGO.data.vertices]); GP = np.array([a.value for a in GOGO.data.attributes["pid"].data])
bandv = GV[GP == 2]; lensv = GV[(GP == 3) & (GV[:, 0] > 0)]; lensv2 = GV[(GP == 3) & (GV[:, 0] < 0)]
OURS = dict(band_w=(bandv[:, 0].max() - bandv[:, 0].min()) / W, top=(bandv[:, 2].max() - LZ) / W, bot=(LZ - bandv[:, 2].min()) / W,
            lens_w=(lensv[:, 0].max() - lensv[:, 0].min()) / W, lens_h=(lensv[:, 2].max() - lensv[:, 2].min()) / W,
            gap=(lensv[:, 0].min() - lensv2[:, 0].max()) / W)
print("PROPORTIONS ref", GOG); print("PROPORTIONS ours", {k: round(float(x), 3) for k, x in OURS.items()})
for o in (KNIT, GOGO): print("PART", o.name, "tris", sum(len(p.vertices) - 2 for p in o.data.polygons), "verts", len(o.data.vertices))
# ---------------- paint
def knit_height(p, q, th, rh):
    """knit relief in metres: ribs (uneven) + stitch Vs along each rib."""
    NRIB = 40; j = noise(p, 22, 7) * .55
    ph = th * NRIB + j; u = (ph / (2 * np.pi)) % 1.0; ridx = np.floor(ph / (2 * np.pi))
    rib = .5 + .5 * np.cos(ph)
    v = p[..., 2] / .0042 + .9 * np.abs(u - .5); st = np.abs((v % 1.0) - .5) * 2            # chevron stitches
    return .0011 * rib + .00045 * rib * (1 - st), rib, ridx
def paint_balaclava(M, TAN):
    pid = np.round(M["prm"][..., 2] * 10).astype(int); p = M["pos"]; n = M["nrm"]; ao = np.clip(M["ao"], 0, 1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6
    q = p - np.array(C); th = np.arctan2(q[..., 0], -q[..., 1]); rh = np.hypot(q[..., 0], q[..., 1]) + 1e-4
    h0, rib, ridx = knit_height(p, q, th, rh)
    e_th = np.stack([np.cos(th), np.sin(th), np.zeros_like(th)], -1); dl = .0006
    pt = p + e_th * dl; ht, _, _ = knit_height(pt, pt - np.array(C), np.arctan2(pt[..., 0], -(pt[..., 1] - C.y)), rh)
    pz = p + np.array([0, 0, dl]); hz, _, _ = knit_height(pz, pz - np.array(C), th, rh)
    g_th = (ht - h0) / dl; g_z = (hz - h0) / dl
    npert = n - g_th[..., None] * e_th - g_z[..., None] * np.array([0, 0, 1.]); npert /= np.linalg.norm(npert, axis=-1, keepdims=True) + 1e-6
    Tn = TAN - (TAN * n).sum(-1, keepdims=True) * n; Tn /= np.linalg.norm(Tn, axis=-1, keepdims=True) + 1e-6; Bn = np.cross(n, Tn)
    NM = np.stack([(npert * Tn).sum(-1), (npert * Bn).sum(-1), (npert * n).sum(-1)], -1) * .5 + .5
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3)
    yarn = 1 + .06 * np.sin(ridx * 2.3) + .04 * np.sin(ridx * 5.1)                          # each rib a slightly different yarn tone
    st = (h0 - .0011 * rib) / .00045
    base = .50 * (.60 + .42 * rib + .10 * st) * yarn * (1 + .05 * n1 + .04 * n2)
    col = np.stack([base] * 3, -1); T = np.ones((TS, TS)); rough = np.full((TS, TS), .9); metal = np.zeros((TS, TS))
    grime = np.clip(1 - ao, 0, 1) * .5 + .10 * np.clip(n3, 0, 1)
    col = col * (1 - .4 * grime)[..., None] * (.6 + .4 * ao)[..., None]
    fuzz = np.clip(.5 + n2, 0, 1) * .06; col = col + fuzz[..., None] * .4                  # pilling / wear
    top = np.clip(n[..., 2], 0, 1); frost = np.clip((top - .45) * 2, 0, 1) * np.clip(.2 + .8 * n1 + .3 * n3, 0, 1) * .6
    el = np.degrees(np.arcsin(np.clip(q[..., 2] / (np.linalg.norm(q, axis=-1) + 1e-6), -1, 1)))
    breath = np.exp(-((th / .55) ** 2)) * np.exp(-(((el + 36) / 12) ** 2)) * np.clip(.6 + .8 * n2, 0, 1)   # breath rime over the mouth
    frost = np.clip(frost + breath * (.55 + .45 * rib), 0, 1) * (pid == 1)
    fcol = np.array([.82, .86, .92]); col = col * (1 - .65 * frost)[..., None] + fcol * (.65 * frost)[..., None]
    rough = rough * (1 - frost) + .7 * frost; T *= (1 - frost)
    return np.clip(col, 0, 1), T, rough, metal, NM
def paint_goggles(M, TAN):
    pid = np.round(M["prm"][..., 2] * 10).astype(int); p = M["pos"]; n = M["nrm"]; ao = np.clip(M["ao"], 0, 1); uv = M["prm"][..., :2]
    n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-6
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3)
    col = np.zeros((TS, TS, 3)); rough = np.full((TS, TS), .75); metal = np.zeros((TS, TS)); hgt = np.zeros((TS, TS))
    band = pid == 2; fr = uv[..., 1]
    seam = (np.abs(fr - .1) < .025) | (np.abs(fr - .9) < .025)                                # stitched edge lines of the padding
    col[band] = (np.array([.060, .056, .052]) * (1 + .15 * n1 + .1 * n2)[..., None])[band]; col[band & seam] *= .6; rough[band] = .72
    col[pid == 5] = (np.array([.055, .050, .046]) * (1 + .12 * n1)[..., None])[pid == 5]; rough[pid == 5] = .7
    rimm = pid == 3; col[rimm] = (np.array([.30, .31, .32]) * (1 + .18 * n2)[..., None])[rimm]; rough[rimm] = .42; metal[rimm] = .85
    lens = pid == 4                                                  # v2: smooth dark steel-grey glass, frost creeping in from the rim, a few long scratches
    cxl = (GOG["gap"] / 2 + GOG["lens_w"] / 2) * W; rr = np.hypot(np.abs(p[..., 0]) - cxl, p[..., 2] - (LZ - .004)) / (GOG["glass"] * W / 2)
    scr = (np.abs(np.sin((p[..., 0] * .8 + p[..., 2] * 1.6) * 110 + 2 * n3)) > .985) & (np.clip(n1, 0, 1) > .25)
    col[lens] = (np.array([.22, .24, .26]) * (1 + .12 * n3 + .18 * (1 - np.clip(rr, 0, 1)))[..., None])[lens]; col[lens & scr] = [.55, .57, .6]; rough[lens] = .18; metal[lens] = .5
    col[pid == 6] = [.46, .46, .45]; rough[pid == 6] = .38; metal[pid == 6] = .9
    grime = np.clip(1 - ao, 0, 1) * .5 + .1 * np.clip(n3, 0, 1); col = col * (1 - .4 * grime)[..., None] * (.6 + .4 * ao)[..., None]
    wear = band & (np.clip(n3 + .3 * n2, 0, 1) > .55); col[wear] = col[wear] * 1.6 + .02                 # scuffed padding
    top = np.clip(n[..., 2], 0, 1)
    frost = np.clip((top - .4) * 2, 0, 1) * np.clip(.2 + .8 * n1, 0, 1) * .6 * (band | (pid == 5))
    frost += rimm * np.clip(.45 + 1.0 * n2, 0, 1) * .85 + lens * np.clip((rr - .55) * 2.2 + .5 * n1, 0, 1) * .85
    frost = np.clip(frost, 0, 1); fcol = np.array([.80, .85, .91])
    col = col * (1 - .7 * frost)[..., None] + fcol * (.7 * frost)[..., None]; rough = rough * (1 - frost) + .7 * frost; metal *= (1 - frost)
    NM = np.zeros((TS, TS, 3)); NM[..., 2] = 1; NM = NM * .5 + .5
    return np.clip(col, 0, 1), np.zeros((TS, TS)), rough, metal, NM
def save(a, nm, ch3=True):
    im = bpy.data.images.new(nm, TS, TS); px = np.ones((TS, TS, 4), np.float32); px[..., :3] = a if ch3 else a[..., None]
    im.pixels[:] = px.ravel(); im.filepath_raw = f"{OUT}/tex/{nm}.png"; im.file_format = "PNG"; im.save(); return im
HO.hide_render = True
for o, fn in ((KNIT, paint_balaclava), (GOGO, paint_goggles)):
    for o2 in (KNIT, GOGO): o2.hide_render = False; o2.hide_viewport = False                     # AO sees both parts
    M = uv_and_maps(o); TAN = bake_tan(o); A, T, R, Mt, N_ = fn(M, TAN)
    imgs = [save(A, f"{o.name}_A"), save(T, f"{o.name}_T", False), save(R, f"{o.name}_R", False), save(Mt, f"{o.name}_M", False), save(N_, f"{o.name}_N")]
    material2(o, o.name, imgs); o.data.materials[0].name = o.name
HO.hide_render = False
# knit colour input: its own MULTIPLY node, named so the game side and the renders find it (not the suit's)
for nd in KNIT.data.materials[0].node_tree.nodes:
    if nd.type == "MIX" and nd.blend_type == "MULTIPLY": nd.name = nd.label = "BalaclavaTint"
skin(KNIT, over_collar_w=False)
vg = GOGO.vertex_groups.new(name="mixamorig:Head"); vg.add(list(range(len(GOGO.data.vertices))), 1.0, "REPLACE")
GOGO.parent = ARM; GOGO.matrix_parent_inverse = ARM.matrix_world.inverted(); GOGO.modifiers.new("arm", "ARMATURE").object = ARM
KNIT["gear_id"] = "HEAD.BALACLAVA.KNIT_01"; GOGO["gear_id"] = "EYES.GOGGLES.BAND_01"
for o in (KNIT, GOGO): o["per_player"] = True
col_ = bpy.data.collections.new("HEAD_COVER"); sc.collection.children.link(col_)
for o in (KNIT, GOGO): sc.collection.objects.unlink(o); col_.objects.link(o)
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/Mask3_knit_goggles.blend", copy=True)
print("MASK3 BUILT", OUT + "/Mask3_knit_goggles.blend")
