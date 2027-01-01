# MASK-1 CHANGED (2 Jan 2027): the director sent three reference shapes ("make it our own"). Shape + how much face is hidden only.
# 1 FULL COVER: tight fabric skin over the whole head (egg outline, centre seam, real wrinkles, a small tear), big round insect goggles,
#   mesh breathing panel over nose + mouth, into the approved collar. No skin. Pale and suit-tint (via the suit's T-mask rule).
# 2 METAL DOME: forged worn steel dome from the crown to the nose bridge, a hard straight lower edge that shades the eyes,
#   nose/mouth/jaw bare. NO fins (director: "Remove the tall fin").
# 3 BROW + EYES SHELL: dull black lacquered steel over forehead + eyes, centre seam, perforated eye band; lower face + ears bare;
#   back of the head = close knit cap (our pick, see the report).
# Bare skin = stock face 5 (shape key face_old, PS2 256 texture us6/tex_ps2h on UVMap_v06). Head x0.92, collar untouched.
# Shares the shell / bake / skin code of make_mask1.py (exec'd up to its build section).
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask1b.py -- <work dir>
import os, math
_lib = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "make_mask1.py"), encoding="utf8").read().split("# ---------------- build all three")[0]
exec(_lib)
# ---------------- stock face 5 on the head, and the skull every cover is fitted to
for kb in HO.data.shape_keys.key_blocks[1:]: kb.value = 1. if kb.name == "face_old" else 0.
TEX5 = "D:/Game Dev/art-out/body-own-1/us6/tex_ps2h"
for m in HO.data.materials:
    for nd in m.node_tree.nodes:
        if nd.type == "TEX_IMAGE" and nd.image:
            nm = os.path.basename(nd.image.filepath)
            if os.path.exists(f"{TEX5}/{nm}"):
                cs = nd.image.colorspace_settings.name; nd.image = bpy.data.images.load(f"{TEX5}/{nm}", check_existing=True); nd.image.colorspace_settings.name = cs
        if nd.type == "UVMAP": nd.uv_map = "UVMap_v06"
        if nd.type == "NORMAL_MAP": nd.uv_map = "UVMap_v06"
HO.data.uv_layers["UVMap_v06"].active_render = True
dg = bpy.context.evaluated_depsgraph_get(); dg.update()
HB, HME = bvh(HO)
HKD = KDTree(len(HME.vertices))
for i, v in enumerate(HME.vertices): HKD.insert(v.co, i)
HKD.balance()
EYES = [V((.0304, -.1174, 1.6833)), V((-.0304, -.1174, 1.6833))]     # face 5 eyeballs (measured after x0.92): z 1.671..1.696
def ray_r(th, el, B=None):
    d = dirn(th, RAD(el)); h = (B or HB).ray_cast(C + d * .35, -d, .35); return ((h[0] - C).length if h[0] is not None else .1), d
def wrapd(th): return abs(((th + math.pi) % (2 * math.pi)) - math.pi)
# ---------------- rim-bounded dome (option 2 dome, option 3 cap)
def dome(zrim, off, NU, TT, smooth, extra=lambda k, j, th, t: 0., lip=.006, lipz=.002, B=None, clamp=.004):
    K = len(TT); R = np.zeros((K, NU)); D = [[None] * NU for _ in range(K)]
    for j in range(NU):
        th = 2 * math.pi * j / NU; el_r = -60
        for el in np.arange(88, -60, -.5):
            r, d = ray_r(th, el, B)
            if C.z + d.z * r <= zrim(th): el_r = el; break
        for k, t in enumerate(TT):
            el = 90 - (90 - el_r) * t; r, d = ray_r(th, el, B); R[k, j] = r; D[k][j] = d
    R0 = R.copy()
    for _ in range(smooth):
        R = .5 * R + .25 * (np.roll(R, 1, 1) + np.roll(R, -1, 1)); R[1:-1] = .6 * R[1:-1] + .2 * (R[:-2] + R[2:]); R = np.maximum(R, R0 - clamp)
    P = np.zeros((K, NU, 3))
    for k in range(K):
        for j in range(NU):
            th = 2 * math.pi * j / NU; P[k, j] = np.array(C + D[k][j] * (R[k, j] + off + extra(k, j, th, TT[k])))
    inner = []
    for j in range(NU):
        p = V(P[-1, j]); h = V((C.x, C.y, p.z)) - p; h.normalize(); inner.append(p + h * lip + V((0, 0, lipz)))
    top = C + V((0, 0, 1)) * (ray_r(0, 90, B)[0] + off + extra(0, 0, 0, 0))
    verts, faces = grid_mesh(P, True, pole_top=top)
    n0 = len(verts); verts += [tuple(p) for p in inner]
    lipf = [((K - 1) * NU + j, (K - 1) * NU + (j + 1) % NU, n0 + (j + 1) % NU, n0 + j) for j in range(NU)]
    return verts, faces, lipf, P
# ================= 1 FULL COVER
def build_1():
    rows = [("el", e) for e in (78, 60, 42, 24, 8, -8, -22)] + [("z", z) for z in (1.628, 1.604, 1.582, 1.560)]   # no el row near the first neck ring: that folded the hood over the mouth
    NU = 20
    def th_(k, j, th, val):
        t = .0045
        if j in (0, 10) and rows[k][0] == "el" and val > -6: t -= .0016                     # sewn centre seam, brow to nape
        if rows[k][0] == "z" or val < -20:                                                   # loose fabric gathers under the jaw: real wrinkles
            t += .0022 * max(0, math.sin(th * 7 + .8)) * (1 if abs(math.sin(th)) > .35 else .3)
        return t
    P, TH = shell(rows, NU, th_, smooth=7)
    top = C + V((0, .004, 1)) * ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + .0042)
    verts, faces = grid_mesh(P, True, pole_top=top)
    b = Build(); b.add(verts, faces, 1, uvgrid(len(rows), NU) + [(0, 0)])
    hood = b.obj("tmp1"); HBo = objBVH(hood)
    # insect goggles: big round cups, convex dark lenses
    for E in EYES:
        Ex = V((E.x * 1.18, E.y, E.z + .002)); d = (Ex - C).normalized(); p0 = HBo.ray_cast(C + d * .25, -d, .25)[0]
        n = V((Ex.x * 2.4, -1, .06)).normalized()
        r0 = [onto(HBo, q, n, .05) for q in ring_pts(p0, n, V((0, 0, 1)), .0265, .0255, 12)]
        c1 = p0 + n * .016; r1 = ring_pts(c1, n, V((0, 0, 1)), .0255, .0245, 12); r2 = ring_pts(c1 + n * .002, n, V((0, 0, 1)), .0205, .0195, 12)
        v, f = loft([r0, r1]); b.add(v, f, 2)
        v, f = loft([r1, r2]); b.add(v, f, 3)
        v, f = loft([r2], cap=c1 + n * .008); b.add(v, f, 4)
    # strap: thin band round the back at eye height
    NS = 12; rs = []
    for dz, o_ in ((-.006, 0), (0, .0022), (.006, 0)):
        ring = []
        for q in range(NS + 1):
            th = RAD(70 + 220 * q / NS); d = dirn(th, math.asin(((EYES[0].z + .002 + dz) - C.z) / .11)); h = HBo.ray_cast(C + d * .25, -d, .25); ring.append(h[0] + d * (o_ + .0006))
        rs.append(ring)
    v, f = loft(rs, closed_ring=False); b.add(v, f, 5)
    # mesh breathing panel: nose bridge to chin, narrow at the top, raised 2 mm with a rolled edge
    ELs = [-12, -20, -28, -36, -44, -52]; NC = 8; grid = []
    for i, el in enumerate(ELs):
        w = 12 + 24 * (i / (len(ELs) - 1)) ** .8; row = []
        for q in range(NC + 1):
            th = RAD(-w + 2 * w * q / NC); d = dirn(th, RAD(el)); h = HBo.ray_cast(C + d * .25, -d, .25)
            edge = q in (0, NC) or i in (0, len(ELs) - 1); row.append(h[0] + d * (.0030 if edge else .0060))
        grid.append(row)
    v, f = loft(grid, closed_ring=False); b.add(v, f, 6, [(q / NC, i / (len(ELs) - 1)) for i in range(len(ELs)) for q in range(NC + 1)])
    bpy.data.objects.remove(hood)
    return b
# ================= 2 METAL DOME (no fins)
def build_2():
    def zrim(th): a = wrapd(th); return 1.664 - .020 * sstep(a, RAD(70), RAD(165))          # straight, level across the brow; dips behind to cover the skull
    def extra(k, j, th, t):
        a = wrapd(th); e = .015 * (1 - sstep(a, RAD(25), RAD(80))) * t ** 2.2               # the front pushes out over the eyes: a brim that throws shadow
        if j in (0, 12) and t < .9: e += .0024                                              # forge weld bead, front to back
        return e
    verts, faces, lipf, P = dome(zrim, .011, 24, [.10, .26, .44, .62, .80, .94, 1.0], 12, extra, lip=.007, lipz=.0015)
    b = Build(); b.add(verts, faces + lipf, 1, None)
    return b
# ================= 3 BROW + EYES SHELL (+ knit cap)
def build_3():
    b = Build()
    def zcap(th): a = wrapd(th); return 1.735 - .018 * sstep(a, RAD(50), RAD(90)) - .070 * sstep(a, RAD(95), RAD(175))
    v, f, lipf, _ = dome(zcap, .0050, 20, [.15, .35, .55, .72, .86, 1.0], 3, lip=.0025, lipz=.0, clamp=.001)
    b.add(v, f + lipf, 7)
    cap = Build(); cap.add(v, f, 7); cobj = cap.obj("tmpcap"); CB = objBVH(cobj)
    NUc = 14; THs = [RAD(-80 + 160 * j / NUc) for j in range(NUc + 1)]; TT = [0, .14, .28, .44, .60, .76, .90, 1.0]; K = len(TT)
    R = np.zeros((K, NUc + 1)); D = [[None] * (NUc + 1) for _ in range(K)]; ELk = np.zeros((K, NUc + 1))
    for j, th in enumerate(THs):
        a = abs(th); elb = -25 + 30 * sstep(a, RAD(35), RAD(78))
        for k, t in enumerate(TT):
            el = elb + (86 - elb) * t; ELk[k, j] = el; r, d = ray_r(th, el, CB); r2, _ = ray_r(th, el); R[k, j] = r if r < .099 else r2; D[k][j] = d
    for _ in range(8):
        R[:, 1:-1] = .5 * R[:, 1:-1] + .25 * (R[:, :-2] + R[:, 2:]); R[1:-1] = .6 * R[1:-1] + .2 * (R[:-2] + R[2:])
    P = np.zeros((K, NUc + 1, 3))
    for k in range(K):
        for j, th in enumerate(THs):
            e = .0062
            if j == NUc // 2 and -3 < ELk[k, j] < 70: e -= .0013                                     # centre seam
            if -8 < ELk[k, j] < -3: e -= .0012                                                  # step above the perforated eye band
            P[k, j] = np.array(C + D[k][j] * (R[k, j] + e))
    verts, faces = grid_mesh(P, False)
    bnd = [(0, j) for j in range(NUc + 1)] + [(k, NUc) for k in range(1, K)] + [(K - 1, j) for j in range(NUc - 1, -1, -1)] + [(k, 0) for k in range(K - 2, 0, -1)]
    n0 = len(verts); inner = []
    for k, j in bnd:
        p = V(P[k, j]); inner.append(tuple(p + (C - p).normalized() * .0075))
    verts += inner; NB = len(bnd)
    lip = [(k * (NUc + 1) + j, n0 + i, n0 + (i + 1) % NB, bnd[(i + 1) % NB][0] * (NUc + 1) + bnd[(i + 1) % NB][1]) for i, (k, j) in enumerate(bnd)]
    b.add(verts, faces + lip, 1, [(j / NUc, k / (K - 1)) for k in range(K) for j in range(NUc + 1)] + [(0, 0)] * NB)
    bpy.data.objects.remove(cobj)
    return b
# ---------------- paint (our world: worn, frosted, nothing clean)
def paint2(opt, M):
    pid = np.round(M["prm"][..., 2] * 10).astype(int); u, v = M["prm"][..., 0], M["prm"][..., 1]; p = M["pos"]; n = M["nrm"]; ao = np.clip(M["ao"], 0, 1)
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3); n4 = noise(p, 700, 4)
    q = p - np.array(C); rr = np.linalg.norm(q, axis=-1) + 1e-6; EL = np.degrees(np.arcsin(np.clip(q[..., 2] / rr, -1, 1))); TH = np.degrees(np.arctan2(q[..., 0], -q[..., 1]))
    col = np.zeros((TS, TS, 3)); T = np.zeros((TS, TS)); rough = np.full((TS, TS), .8); metal = np.zeros((TS, TS)); top = np.clip(n[..., 2], 0, 1)
    def put(m, c, r=.8, mt=0., t=0.):
        col[m] = c if np.ndim(c) == 1 else c[m]; rough[m] = r if np.ndim(r) == 0 else r[m]; metal[m] = mt; T[m] = t
    if opt == "1":
        fab = np.array([.50, .50, .485]) * (1 + .05 * n1 + .03 * n2)[..., None]                       # mid grey: pale by a pale tint, suit colour by the suit tint
        tear = (np.abs(TH + 92) < 6) & (np.abs(EL - 2) < 4) & (noise(p, 1400, 9) > -.2)
        fray = (np.abs(TH + 92) < 7.5) & (np.abs(EL - 2) < 5.5) & ~tear
        put(pid == 1, fab, .85, 0, 1.); col[tear & (pid == 1)] = [.05, .045, .04]; T[tear & (pid == 1)] = 0; col[fray & (pid == 1)] *= 1.18
        ribs = 1 - .22 * (np.sin(p[..., 2] * 1570) > .2)                                              # breathing mesh, 4 mm ribs (no aliasing at 256)
        put(pid == 6, np.array([.20, .20, .195]) * ribs[..., None] * (1 + .04 * n1)[..., None], .9, 0, 0.)   # dark, untinted: reads in both colours
        put(pid == 2, np.array([.04, .04, .038]) * (1 + .15 * n1)[..., None], .55)
        put(pid == 3, np.array([.20, .20, .19]) * (1 + .2 * n2)[..., None], .4, .8)
        put(pid == 4, np.array([.035, .040, .040]) + .015 * n2[..., None], .06, .3)
        put(pid == 5, np.array([.07, .068, .065]) * (1 + .2 * n1)[..., None], .7)
    elif opt == "2":
        cells = np.abs(noise(p, 420, 11)); steel = np.array([.42, .43, .44]) * (1 + .06 * n3 - .10 * (cells < .12))[..., None]   # forged: hammer facets as darker dents
        edge = np.clip((EL - (EL.min() if False else -90)), 0, 1)
        put(pid == 1, steel, .30 + .12 * np.clip(n3, 0, 1) + .15 * (cells < .12), .92)
        rub = (pid == 1) & (ao > .9) & (n3 > .45); col[rub] *= 1.18
    else:
        lac = np.array([.040, .040, .043]) * (1 + .12 * n1)[..., None]
        band = (EL > -27) & (EL < -7) & (np.abs(TH) < 78)
        holes = band & (np.sin(TH * 2.2 * np.pi / 180 * 60) > .55) & (np.sin(EL * np.pi / 180 * 95) > .55)
        put(pid == 1, lac, .42, .25); sb = (pid == 1) & band; col[sb] = [.075, .075, .078]; rough[sb] = .6
        col[sb & holes] = [.006, .006, .007]; rough[sb & holes] = .95
        scuff = (pid == 1) & (n2 + .5 * n1 > .95); col[scuff] *= 1.9                                # rubbed lacquer, not chipped holes
        rib = 1 + .12 * (np.sin(np.radians(TH) * 60) > 0)
        put(pid == 7, np.array([.13, .125, .105]) * rib[..., None] * (1 + .1 * n1)[..., None], .95)
    grime = np.clip(1 - ao, 0, 1) * .55 + .12 * np.clip(n3, 0, 1)
    col = col * (1 - .45 * grime)[..., None] * (.55 + .45 * ao)[..., None]
    frost = np.clip((top - .45) * 2.0, 0, 1) * np.clip(.2 + .8 * n1 + .3 * n3, 0, 1) * .75 * (pid != 4)
    fcol = np.array([.78, .82, .88]); col = col * (1 - .55 * frost)[..., None] + fcol * (.55 * frost)[..., None]
    rough = rough * (1 - frost) + .7 * frost; metal = metal * (1 - frost); T = T * (1 - frost)
    col = np.clip(col, 0, 1)
    def save(a, name, ch3=True):
        im = bpy.data.images.new(name, TS, TS); px = np.ones((TS, TS, 4), np.float32)
        px[..., :3] = a if ch3 else a[..., None]
        im.pixels[:] = px.ravel(); im.filepath_raw = f"{OUT}/tex/{name}.png"; im.file_format = "PNG"; im.save(); return im
    return save(col, f"PL_Mask{opt}_A"), save(T, f"PL_Mask{opt}_T", False), save(rough, f"PL_Mask{opt}_R", False), save(metal, f"PL_Mask{opt}_M", False)
# ---------------- build
OBJS = {"1": build_1().obj("PL_Mask1_FullCover"), "2": build_2().obj("PL_Mask2_Dome"), "3": build_3().obj("PL_Mask3_BrowShell")}
for k, o in OBJS.items():
    print("OPTION", k, o.name, "tris", sum(len(p.vertices) - 2 for p in o.data.polygons), "verts", len(o.data.vertices))
for k, o in OBJS.items():
    for o2 in OBJS.values(): o2.hide_render = o2 is not o; o2.hide_viewport = o2 is not o
    HO.hide_render = k == "1"
    M = uv_and_maps(o); material(o, k, paint2(k, M))
HO.hide_render = False
for k, o in OBJS.items():
    skin(o); o.hide_render = False; o.hide_viewport = False
    col = bpy.data.collections.new(f"MASK_{k}"); sc.collection.children.link(col); sc.collection.objects.unlink(o); col.objects.link(o)
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/Mask1b_options.blend", copy=True)
print("MASK1B BUILT", OUT + "/Mask1b_options.blend")
