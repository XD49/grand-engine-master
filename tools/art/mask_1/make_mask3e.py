# MASK-3e (director: "Please fix the goggle frost too. It too even."): frost as on real cold glass, one-sided and uneven: builds from the
# bottom edge and the outer low corner, thin or none under the brow; crystal fingers of different lengths, loose specks, a breath-fog
# patch low toward the nose on one lens, crystals along one scratch; left and right lens differ (own seeds). Clear dark centre.
# The glass UV islands are scaled up before packing so the frost gets texels (goggles stay one 512 set). Writes Mask3e_head_cover.blend.
# Was: MASK-3d FINISH (director picked M: "I like M"; Lead's finish pass): M only, becomes PL_Goggles_01. Lens rim 16 sides (was 12 on a
# squircle: read as an eight-sided ring), goggles on a 512 set (balaclava stays 256), crown pinch removed (top rows pulled onto the
# fitted dome, in and out), knit rib deeper + uneven stitches + cavity shade so it reads at game distance. Two parts, ids, colour
# inputs as built. Writes Mask3d_head_cover.blend; export_mask3d.py makes the Coder's FBX handover from it.
# Was: MASK-3c (director on MASK-3: goggles "Too big. Alot smaller"): a SIZE LADDER S / M / L of the MASK-3b goggles on the same balaclava,
# fractions of head width (silhouette at lens height) given by the Lead, ref keeps only the idea. One goggles object per size
# (PL_Goggles_01_S/M/L, all id EYES.GOGGLES.BAND_01 until he picks), balaclava, ids and colour inputs as built.
# Was: MASK-3b (Lead, 2 Jan 2027): lens frames wrap outward and sink into a thick band (rim a little proud, thinner at the temple),
# glass that explains itself (dark lens, crisp broken rime from the rim, few scratches, one cold sky reflection), goggle normal map
# (band stitch line, rim bevel), smoother crown; tris <= 968. Everything else as MASK-3 below.
# Was: MASK-3 (2 Jan 2027, director's verdict on MASK-2): the knit balaclava + goggles IS the head cover. "Tucked inside. And i like the
# color. Please fix. The eye glasses. Wrong proportion compare to reference. Also i like people can choose color of their suite and
# their balaclava differently. We might have different design of balaclava and goggle. As character customization."
# - join a (knit tucked inside the collar) only
# - goggles rebuilt to ref 4's measured proportions (fractions of head width W at lens height, see GOG below)
# - TWO swappable parts, each its own mesh + 256 texture set + lasting id, both per player (co-op):
#     PL_Balaclava_01  gear_id HEAD.BALACLAVA.KNIT_01   knit, its OWN tint mask + colour input (not the suit's)
#     PL_Goggles_01    gear_id EYES.GOGGLES.BAND_01     padded band + lenses + studs + strap, 100% on mixamorig:Head
# - rounder egg, rib with stitch depth (normal map, uneven), rime on the lens rims and over the mouth
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask3e.py -- <work dir>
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
    rows = [("el", e) for e in (85, 76, 65, 52, 37, 16, -8, -28)]
    def th_(k, j, th, val): return .0045 + RIB * (j % 2) * sstep(-val, -62, -40)
    P, _ = shell(rows, NU, th_, smooth=8)
    # rounder egg: fill the dents toward a fitted ellipsoid above the lens line (push out only, never in)
    Q = P.reshape(-1, 3); up = Q[:, 2] > LZ
    ax = (Q[up, 0].max() - Q[up, 0].min()) / 2; ay = (Q[up, 1].max() - Q[up, 1].min()) / 2; cy = (Q[up, 1].max() + Q[up, 1].min()) / 2
    top = C.z + ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + .0055); az = top - LZ
    for k in range(P.shape[0]):
        for j in range(NU):
            p = P[k, j]; d = p - np.array((0, cy, LZ)); w = sstep(p[2], LZ - .01, LZ + .03)
            if w <= 0: continue
            s = 1 / math.sqrt((d[0] / ax) ** 2 + (d[1] / ay) ** 2 + (max(d[2], 0) / az) ** 2 + 1e-9)
            cw = (1.0, .85, .45)[k] if k < 3 else 0.                             # MASK-3d: top rows ON the dome (in and out): no pinch
            if cw > 0: P[k, j] = p + d * (s - 1) * max(cw, .8 * w * (s > 1))
            elif s > 1: P[k, j] = p + d * (s - 1) * .8 * w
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
LENS = []; NAR = 1.
def build_goggles():
    b = Build(); NC = 18; TB = [RAD(-100 + 200 * q / NC) for q in range(NC + 1)]
    def ztop(a): return LZ + W * (GOG["top"] * 1.11 - .10 * NAR * sstep(a, RAD(55), RAD(98)))
    def zbot(a):
        mid = GOG["bot_mid"] + (GOG["bot"] - GOG["bot_mid"]) * sstep(a, RAD(3), RAD(16))
        return LZ - W * (mid * 1.11 - .10 * NAR * sstep(a, RAD(55), RAD(98)))
    band = []
    FR = ((0, .0010), (.06, .0078), (.5, .0090), (.94, .0078), (1, .0010))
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
    for de, off in ((-.055, .0032), (0, .0050), (.055, .0032)):
        strap.append([on_knit(th, LZ + W * (.03 + de), off) for th in TS_])
    v, f = loft(strap, closed_ring=False); b.add(v, f, 5)
    # lenses v2: each frame is its own plane, wrapped outward WRAP deg and tipped down TIP deg; rim points are cast along the frame axis
    # onto the band, so the rim sinks INTO the band and stands only RIMH proud of it (thinner at the temple); glass sits below the rim top.
    SIL = 1.11                                                         # silhouette at lens height / knit width (band thickness): ref fractions are of the silhouette
    NL = 16; a0 = GOG["lens_w"] * SIL * W / 2 / .93; b0 = GOG["lens_h"] * SIL * W / 2 / .985; cx = GOG["gap"] * SIL * W / 2 + a0 * .94
    WRAP, TIP, RIMH = 18, 4, .0036
    def shape(i, sc_):
        t_ = 2 * math.pi * i / NL; c, s = math.cos(t_), math.sin(t_); e = 2.6; r = (abs(c) ** e + abs(s) ** e) ** (-1 / e)
        x, z = a0 * r * c, b0 * r * s; tear = max(0, c) * max(0, -s); x *= 1 + .10 * tear; z *= 1 + .10 * tear
        return x * sc_, z * sc_, c                                     # c > 0 = temple side
    LENS.clear()
    for sx in (1, -1):
        h = BB.ray_cast(V((sx * cx, -.5, LZ - .004)), V((0, 1, 0)), .6); pc = h[0]
        ax = V((sx * math.sin(RAD(WRAP)), -math.cos(RAD(WRAP)), -math.sin(RAD(TIP)))).normalized()
        side = V((0, 0, 1)).cross(ax).normalized(); upv = ax.cross(side).normalized()
        def cast(x, z):
            q = pc + side * (sx * x) + upv * z; hh = BB.ray_cast(q + ax * .08, -ax, .16)
            if hh[0] is None: hh = KBV.ray_cast(q + ax * .08, -ax, .16)
            return hh[0] if hh[0] is not None else q
        base, rim, inner, glass = [], [], [], []
        # every ring follows the band along the frame axis: the rim base sinks into the band, the rim top stands only RIMH proud of it
        # (less at the temple), the glass sits just below the rim top; the wrapped axis keeps the outer lens close to the head
        for i in range(NL):
            x, z, c = shape(i, 1); tmp = max(0, c); p = cast(x, z)
            base.append(p - ax * .0018); rim.append(p + ax * (RIMH - .0014 * tmp))
            sc_in = .88 + .04 * tmp; x, z, _ = shape(i, sc_in); p = cast(x, z); inner.append(p + ax * (RIMH - .0004 - .0014 * tmp))
            x, z, _ = shape(i, sc_in - .02); p = cast(x, z); glass.append(p + ax * (RIMH - .0016 - .0010 * tmp))
        for rr in ([base, rim], [rim, inner], [inner, glass]):
            v, f = loft(rr); b.add(v, f, 3)
        v, f = loft([glass], cap=cast(0, 0) + ax * (RIMH - .0012)); b.add(v, f, 4)
        LENS.append((pc, ax, side * sx, upv, a0 * .87, b0 * .87))
        for dz in (.07 * NAR, -.08 * NAR):                                        # two studs at each temple, set into the band
            dh = hd(RAD(sx * 84)); o_ = V((0, C.y, LZ + dz * W)); hs = BB.ray_cast(o_ + dh * .3, -dh, .3)   # on the band at the temple, clear of the lens
            p, n = hs[0], (hs[1] if hs[1].dot(dh) > 0 else -hs[1])
            s0 = ring_pts(p - n * .0008, n, V((0, 0, 1)), .0040, .0040, 5); s1 = ring_pts(p + n * .0020, n, V((0, 0, 1)), .0034, .0034, 5)
            v, f = loft([s0, s1], cap=p + n * .0027); b.add(v, f, 6)
    bpy.data.objects.remove(bo)
    return b
# the ladder (Lead): lens w, lens h, band total height, gap; band split 53/47 above/below the lens centre, nose arch at .55 of the bottom
LADDER = {"M": (.28, .28, .42, .11)}            # director: "I like M"
GOGS = {}; LENS_BY = {}; OURS_BY = {}
for nm, (lw, lh, bh, gp) in LADDER.items():
    GOG.update(lens_w=lw, lens_h=lh, gap=gp + .011, top=bh * .53, bot=bh * .47, bot_mid=bh * .47 * .55); NAR = bh / .60
    o = build_goggles().obj("PL_Goggles_01"); GOGS[nm] = o; LENS_BY[nm] = list(LENS)
    GV = np.array([v.co[:] for v in o.data.vertices]); GP = np.array([a.value for a in o.data.attributes["pid"].data])
    bandv = GV[GP == 2]; lensv = GV[(GP == 3) & (GV[:, 0] > 0)]; lensv2 = GV[(GP == 3) & (GV[:, 0] < 0)]; S_ = (bandv[:, 0].max() - bandv[:, 0].min())
    OURS_BY[nm] = dict(lens_w=(lensv[:, 0].max() - lensv[:, 0].min()) / S_, lens_h=(lensv[:, 2].max() - lensv[:, 2].min()) / S_,
                       band_h=(bandv[:, 2].max() - bandv[:, 2].min()) / S_, gap=(lensv[:, 0].min() - lensv2[:, 0].max()) / S_)
    print("SIZE", nm, "asked", (lw, lh, bh, gp), "ours", {k: round(float(x), 3) for k, x in OURS_BY[nm].items()},
          "tris", sum(len(p.vertices) - 2 for p in o.data.polygons))
print("PART", KNIT.name, "tris", sum(len(p.vertices) - 2 for p in KNIT.data.polygons))
# ---------------- MASK-3e: more texels on the glass (and a little on the rim) before the bake
def uv_boost(o):
    if not o.name.startswith("PL_Goggles"): return
    me = o.data; pid = [round(a.value) for a in me.attributes["pid"].data]; uvl = me.uv_layers[0].data
    for want, k in ((4, 2.6), (3, 1.5)):
        for side in (1, -1):
            loops = [li for pg in me.polygons if all(pid[v] == want for v in pg.vertices) and (me.vertices[pg.vertices[0]].co.x * side > 0) for li in pg.loop_indices]
            if not loops: continue
            cu = sum(uvl[li].uv[0] for li in loops) / len(loops); cv = sum(uvl[li].uv[1] for li in loops) / len(loops)
            for li in loops: u, v = uvl[li].uv; uvl[li].uv = (cu + (u - cu) * k, cv + (v - cv) * k)
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
    bpy.ops.uv.pack_islands(rotate=False, scale=True, margin=.02); bpy.ops.object.mode_set(mode="OBJECT")
_l1 = open(os.path.join(_here, "make_mask1.py"), encoding="utf8").read(); _f = _l1[_l1.index("def uv_and_maps(o):"):_l1.index("def noise(")]
_k = 'scale_to_bounds=True); bpy.ops.object.mode_set(mode="OBJECT")'; assert _k in _f
exec(_f.replace(_k, _k + "; uv_boost(o)"))
# ---------------- paint
def knit_height(p, q, th, rh):
    """knit relief in metres: ribs (uneven) + stitch Vs along each rib."""
    NRIB = 40; j = noise(p, 22, 7) * .55
    ph = th * NRIB + j; u = (ph / (2 * np.pi)) % 1.0; ridx = np.floor(ph / (2 * np.pi))
    rib = .5 + .5 * np.cos(ph)
    elv = np.degrees(np.arcsin(np.clip(q[..., 2] / (np.linalg.norm(q, axis=-1) + 1e-6), -1, 1)))
    rib = .5 + (rib - .5) * (1 - .75 * np.clip((elv - 72) / 12, 0, 1))                      # MASK-3d: ribs calm down into the crown, no blotch at the pole
    v = p[..., 2] / .0042 + .9 * np.abs(u - .5); st = np.abs((v % 1.0) - .5) * 2            # chevron stitches
    sid = np.floor(v) + ridx * 7.31; unev = .75 + .5 * (np.sin(sid * 12.9898) * 43758.5453 % 1.0)   # each stitch a little different
    return .0016 * rib + .0008 * rib * (1 - st) * unev, rib, ridx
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
    st = np.clip((h0 - .0016 * rib) / .0008, 0, 1.3)
    base = .50 * (.42 + .62 * rib ** .7 + .14 * st) * yarn * (1 + .05 * n1 + .04 * n2)   # deeper valley shade: rib reads at distance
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
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3); n4 = noise(p, 520, 4)
    col = np.zeros((TS, TS, 3)); rough = np.full((TS, TS), .75); metal = np.zeros((TS, TS)); npert = n.copy()
    # lens-local coords: xl toward the temple, zl up, in units of the glass half size; rl = 1 at the glass edge
    xl = np.zeros((TS, TS)); zl = np.zeros((TS, TS)); er = np.zeros((TS, TS, 3))
    for (pc, ax, sd, up, ga, gb) in LENS:
        m = (np.sign(p[..., 0]) == np.sign(pc.x)); d = p - np.array(pc)
        xl[m] = (d @ np.array(sd))[m] / ga; zl[m] = (d @ np.array(up))[m] / gb
        rv = d - (d @ np.array(ax))[..., None] * np.array(ax); er[m] = (rv / (np.linalg.norm(rv, axis=-1, keepdims=True) + 1e-6))[m]
    rl = (np.abs(xl) ** 2.6 + np.abs(zl) ** 2.6) ** (1 / 2.6)
    # band: dark padded fabric, stitch groove near both edges (normal), scuffs, frost on top faces
    band = pid == 2; fr = uv[..., 1]
    col[band] = (np.array([.060, .056, .052]) * (1 + .15 * n1 + .1 * n2)[..., None])[band]; rough[band] = .74
    for f0 in (.11, .89):
        g = (fr - f0) / .018; dg = -2 * g * np.exp(-g * g) / .018 * .0012                         # groove profile slope
        sgn_up = np.array([0, 0, 1.]); npert[band] -= (dg[..., None] * sgn_up * 4)[band]; col[band & (np.abs(g) < .9)] *= .62
    wear = band & (np.clip(n3 + .3 * n2, 0, 1) > .55); col[wear] = col[wear] * 1.5 + .015
    col[pid == 5] = (np.array([.055, .050, .046]) * (1 + .12 * n1)[..., None])[pid == 5]; rough[pid == 5] = .7
    # rim: worn steel with a rolled bevel (normal leans out at the outer edge, in at the inner edge)
    rimm = pid == 3; col[rimm] = (np.array([.29, .30, .31]) * (1 + .15 * n2)[..., None])[rimm]; rough[rimm] = .40; metal[rimm] = .85
    tb = np.clip((rl - 1.0) / .17, 0, 1); bev = (2 * tb - 1) * .55; npert[rimm] += (er * bev[..., None])[rimm]
    col[rimm & (np.abs(tb - .5) < .18)] *= 1.35                                                  # polished crest of the bevel
    # glass: dark, one cold sky reflection (crisp band), a few long scratches, rime creeping in from the rim with a broken crisp edge
    lens = pid == 4
    col[lens] = [.040, .046, .052]; rough[lens] = .12; metal[lens] = .25
    refl = lens & (np.abs((xl * .55 + zl) - .42) < .13) & (rl < .95)
    col[refl] = col[refl] + np.array([.16, .19, .23]) * (1 - np.clip(np.abs((xl * .55 + zl) - .42)[..., None] / .13, 0, 1) * .3)[refl]
    scr = np.zeros((TS, TS), bool)                                                               # two short near-parallel scratches, faint
    for (c_, x0, x1) in ((.15, -.55, .15), (-.05, -.25, .35)):
        scr |= (np.abs(.8 * xl + .6 * zl - c_) < .018) & (xl > x0) & (xl < x1)
    col[lens & scr] = [.15, .16, .18]
    ang = np.arctan2(zl, xl); dd = 1 - rl                                                       # dd: 0 at the glass edge, 1 at the centre
    lid = (p[..., 0] < 0).astype(int)                                                            # 0 = his left lens (+x), 1 = his right
    n5 = noise(p, 1500, 5); n6 = noise(p, 700, 6)
    reach = np.zeros((TS, TS))
    for L in (0, 1):                                                                             # own seed per lens: not mirrored
        r_ = np.random.default_rng(31 + 17 * L); m = lens & (lid == L); a_ = ang[m]
        low = np.clip(-np.sin(a_), 0, 1) ** 1.2                                                  # bottom edge: coldest
        cor = np.clip(np.cos(a_ - (-.55 if L == 0 else -.30)), 0, 1) ** 4                         # outer low (windward) corner
        brow = np.clip(np.sin(a_), 0, 1) ** .6                                                   # under the brow: face warmth keeps it clear
        side = (.03 + (.26 if L == 0 else .20) * low + (.24 if L == 0 else .30) * cor) * (1 - .92 * brow)
        fing = np.zeros_like(a_)
        for _ in range(7):
            fing += r_.uniform(.3, 1) * np.sin(a_ * r_.integers(6, 26) + r_.random() * 6.3)
        fing = np.clip(fing / 3.2 + .45, 0, 1) ** 2.4                                            # crystal fingers, all different lengths
        reach[m] = side * (.30 + 1.5 * fing)
    reach = np.minimum(reach, .46)                                                               # clear dark centre: eyes stay hidden, glass reads as glass
    lim = reach * (.74 + .42 * n5 + .14 * n6)                                                    # feathery, broken front
    fr_ = lens & (dd < lim)
    dens = np.clip(1 - dd / (lim + 1e-4), 0, 1) ** .55 * np.clip(.65 + .5 * n5, 0, 1)             # dense at the edge, thin at the tips
    sline = (np.abs(.8 * xl + .6 * zl - .15) < .028) & (xl > -.60) & (xl < .20) & (lid == 0) & lens # crystals grow along one scratch
    scry = sline & (n5 > .25); dens = np.where(scry, np.maximum(dens, .55 + .3 * n5), dens); fr_ |= scry
    spk = lens & (rl > .25) & (rl < .95) & (np.random.default_rng(77).random((TS, TS)) > .9992)   # a few loose specks
    dens = np.where(spk, np.maximum(dens, .8), dens); fr_ |= spk
    fcol = np.array([.64, .69, .76]); k_ = (.9 * np.clip(dens, 0, 1) * fr_)[..., None]
    col = col * (1 - k_) + fcol * k_; rough = np.where(fr_, .35 + .35 * dens, rough); metal = np.where(fr_, metal * (1 - dens), metal)
    fog = lens & (lid == 1); fg = np.exp(-(((xl + .42) / .32) ** 2 + ((zl + .48) / .24) ** 2)) * (.75 + .25 * n6)   # breath fog, low toward the nose, one lens
    fk = (.55 * fg * fog)[..., None]; col = col * (1 - fk) + np.array([.30, .32, .35]) * fk; rough = np.where(fog, rough + .5 * fg, rough)
    col[pid == 6] = [.46, .46, .45]; rough[pid == 6] = .38; metal[pid == 6] = .9
    grime = np.clip(1 - ao, 0, 1) * .5 + .1 * np.clip(n3, 0, 1); dirt = ~lens
    col[dirt] = (col * (1 - .4 * grime)[..., None] * (.6 + .4 * ao)[..., None])[dirt]
    top = np.clip(n[..., 2], 0, 1)
    frost = np.clip((top - .4) * 2, 0, 1) * np.clip(.2 + .8 * n1, 0, 1) * .55 * (band | (pid == 5))
    frost += rimm * np.clip((top - .55) * 3, 0, 1) * (n4 > .05) * .45                                  # MASK-3d: thin rime on the rim's upper face only (patches read as a cog)
    frost = np.clip(frost, 0, 1); fcol = np.array([.80, .85, .91])
    col = col * (1 - .7 * frost)[..., None] + fcol * (.7 * frost)[..., None]; rough = rough * (1 - frost) + .7 * frost; metal *= (1 - frost)
    npert /= np.linalg.norm(npert, axis=-1, keepdims=True) + 1e-6
    Tn = TAN - (TAN * n).sum(-1, keepdims=True) * n; Tn /= np.linalg.norm(Tn, axis=-1, keepdims=True) + 1e-6; Bn = np.cross(n, Tn)
    NM = np.stack([(npert * Tn).sum(-1), (npert * Bn).sum(-1), (npert * n).sum(-1)], -1) * .5 + .5
    return np.clip(col, 0, 1), np.zeros((TS, TS)), rough, metal, NM
def save(a, nm, ch3=True):
    im = bpy.data.images.new(nm, TS, TS); px = np.ones((TS, TS, 4), np.float32); px[..., :3] = a if ch3 else a[..., None]
    im.pixels[:] = px.ravel(); im.filepath_raw = f"{OUT}/tex/{nm}.png"; im.file_format = "PNG"; im.save(); return im
HO.hide_render = True
ALLG = list(GOGS.values())
jobs = [(KNIT, paint_balaclava, "M")] + [(o, paint_goggles, nm) for nm, o in GOGS.items()]
for o, fn, nm in jobs:
    TS = 512 if o is not KNIT else 256                                          # MASK-3d: goggles 512, balaclava 256
    for o2 in ALLG: o2.hide_render = o2.hide_viewport = o2 is not GOGS[nm]                        # AO sees the balaclava + one goggles
    KNIT.hide_render = KNIT.hide_viewport = False
    LENS[:] = LENS_BY[nm]
    M = uv_and_maps(o); TAN = bake_tan(o); A, T, R, Mt, N_ = fn(M, TAN)
    imgs = [save(A, f"{o.name}_A"), save(T, f"{o.name}_T", False), save(R, f"{o.name}_R", False), save(Mt, f"{o.name}_M", False), save(N_, f"{o.name}_N")]
    material2(o, o.name, imgs); o.data.materials[0].name = o.name
HO.hide_render = False
for nd in KNIT.data.materials[0].node_tree.nodes:
    if nd.type == "MIX" and nd.blend_type == "MULTIPLY": nd.name = nd.label = "BalaclavaTint"
skin(KNIT, over_collar_w=False); KNIT["gear_id"] = "HEAD.BALACLAVA.KNIT_01"; KNIT["per_player"] = True
col_ = bpy.data.collections.new("HEAD_COVER"); sc.collection.children.link(col_); sc.collection.objects.unlink(KNIT); col_.objects.link(KNIT)
for nm, o in GOGS.items():
    vg = o.vertex_groups.new(name="mixamorig:Head"); vg.add(list(range(len(o.data.vertices))), 1.0, "REPLACE")
    o.parent = ARM; o.matrix_parent_inverse = ARM.matrix_world.inverted(); o.modifiers.new("arm", "ARMATURE").object = ARM
    o["gear_id"] = "EYES.GOGGLES.BAND_01"; o["per_player"] = True
    sc.collection.objects.unlink(o); col_.objects.link(o)
    o.hide_render = o.hide_viewport = False
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/Mask3e_head_cover.blend", copy=True)
print("MASK3e BUILT", OUT + "/Mask3e_head_cover.blend")
