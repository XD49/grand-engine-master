# Frost crust, round 4 (director on round 3: build on B1 Crystal crust and add a bit of the frost crown; "I think the ice is nice
# now"; but "the ore patch is a square... it makes this feel very cheap. The ore patch needs to change."). Art, 2026-12-02.
# The ore is now its own painted decal with a natural outline, defined as a signed distance field (metres; < 0 inside).
# Gameplay is unchanged (LD, Phase 1 build line symmetric): drills sit on the 2 x 2 vein squares; only the look changes.
# LD's shape rule (patch_look): 1 = blob: one ragged outline round all the veins of a patch, an ellipse round the vein box with
# 2-3 lobes of noise (patch_noise 0.15), at most patch_pad_m of spill past the veins, never cut into a vein; the veins read as the
# richest ore, the pad as thinner ore bed; patch_scatter_n 4 loose stones in the spill. 2 = cluster: each vein its own lumpy mound.
# LD rule for this card: the outline holds every vein square whole with >= 0.25 m margin and spills at most 1.0 m past the veins.
# Three pictures: O1 blob (LD pick, patch_look 1) / O2 pebble pools (one per vein + a bridging pool) / O3 cluster (patch_look 2).
# Frost = round 3's B1 crystal plates + ferns over the patch, plus a frost crown: two arcs of tall leaning shards on the outline.
# Run: blender -b --factory-startup --python tools/blender/make_frostcrust_r4.py
import bpy, math, os, sys, random
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_frostcrust_r3 as F3
FT, FC0, R, P, SF, BT, V = F3.FT, F3.FC0, F3.R, F3.P, F3.SF, F3.BT, F3.V
VER = "v04"; FT.VER = VER
RD, TEXD, PXM = F3.RD, F3.TEXD, F3.PXM
F3.DW, F3.DH = 10.0, 6.0                                                 # bigger decal for the pads (1280 x 768 px)
ROWS = {"O1": 16.0, "O2": 0.0, "O3": -16.0}
PAD = {"O1": 1.0, "O2": 1.0, "O3": 0.7}
FX, TX = FC0.FX - 0.5, FC0.TX + 0.5
hexf = F3.hexf

# ---------------- outlines as signed distance fields ----------------
def box_sdf(X, Y, x0, y0, x1, y1):
    cx, cy, hx, hy = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2
    dx, dy = np.abs(X - cx) - hx, np.abs(Y - cy) - hy
    return np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)) + np.minimum(np.maximum(dx, dy), 0)

def vein_sdf(X, Y, cx, cy):
    return np.minimum(*[box_sdf(X, Y, vx - 1, vy - 1, vx + 1, vy + 1) for vx, vy in FC0.veins(cx, cy)])

def sdf(opt, X, Y, cx, cy, seed):
    """< 0 inside the painted patch; veins always inside (>= 0.1 m), spill never past PAD"""
    rnd = np.random.default_rng(seed); pad = PAD[opt]
    fine = FT.noise(max(X.shape), 2, seed + 1)[:X.shape[0], :X.shape[1]]; fine = (fine - fine.mean()) / fine.std()
    vs = vein_sdf(X, Y, cx, cy)
    if opt == "O2":                                                          # a pool per vein + a bridging pool
        pools = [(vx - cx, vy - cy, 1.72) for vx, vy in FC0.veins(cx, cy)] + [(0.0, rnd.uniform(-0.3, 0.3), 1.05)]
        d = np.full(X.shape, 9.0)
        for px, py, r in pools:
            th = np.arctan2(Y - cy - py, X - cx - px); ph = rnd.uniform(0, 6.3)
            d = np.minimum(d, np.hypot(X - cx - px, (Y - cy - py) * 1.08) - r * (1 + 0.07 * np.sin(3 * th + ph)))
    elif opt == "O1":
        a, b = 3.4, 1.95                                                     # superellipse (n 3) round the 5 x 2 m vein box: holds the
        th = np.arctan2(Y - cy, X - cx); k = int(rnd.integers(2, 4)); ph = rnd.uniform(0, 6.3, 2)   # corners with 0.25 m, spills < 1 m
        lobes = 0.08 * (np.sin(k * th + ph[0]) + 0.5 * np.sin((k + 2) * th + ph[1]))
        d = ((np.abs((X - cx) / a) ** 3 + np.abs((Y - cy) / b) ** 3) ** (1 / 3) - 1 - lobes) * min(a, b)
    else:                                                                    # cluster: a lumpy mound per vein
        d = np.full(X.shape, 9.0)
        for vx, vy in FC0.veins(cx, cy):
            th = np.arctan2(Y - vy, X - vx); ph = rnd.uniform(0, 6.3, 2)
            q = (np.abs(X - vx) ** 3 + np.abs(Y - vy) ** 3) ** (1 / 3)        # rounded mound (superellipse) round each 2 x 2 vein
            r = q - 1.62 * (1 + 0.07 * np.sin(3 * th + ph[0]) + 0.04 * np.sin(5 * th + ph[1]))
            d = np.minimum(d, r)
    d = d + 0.04 * fine
    d = np.minimum(d, vs - 0.25)                                             # never cut into a vein: >= 0.25 m margin (LD)
    d = np.maximum(d, vs - pad)                                              # spill at most PAD past the veins
    return d, vs

def ore_tiles(opt, cx, cy, seed):
    """gameplay = the vein squares (unchanged): boxes relative to the slot centre"""
    return [(vx - cx - 1, vy - cy - 1, vx - cx + 1, vy - cy + 1) for vx, vy in FC0.veins(cx, cy)]

# ---------------- decals ----------------
def save_rgba(name, col, al):
    rgb = F3.quant16(np.clip(np.maximum(col, 0.26), 0, 1))
    p = os.path.join(TEXD, "%s_%s.png" % (name, VER))
    if os.path.exists(p): os.remove(p)
    V.write(np.dstack([rgb, np.round(al * 3) / 3]).astype(np.float32), p)
    return bpy.data.images.load(p, check_existing=True)

def ore_decal(opt, d, vs, ore, wet=False):
    H, W = d.shape; rng = np.random.default_rng(7)
    tile = np.tile(ore, (H // ore.shape[0] + 1, W // ore.shape[1] + 1, 1))[:H, :W]
    col = tile.copy(); al = (d < 0).astype(float)
    # the pad is thinner ore: fewer nuggets the further from the veins, so the drill spots still read
    pad = (vs > 0) & (d < 0); fn = FT.noise(max(H, W), 3, 62)[:H, :W]; fn = (fn - fn.min()) / (fn.max() - fn.min())
    thin = pad & (fn < 0.45 + 0.4 * np.clip(vs / PAD[opt], 0, 1))
    col[thin] = tile[thin].mean(-1, keepdims=True) * 0.55 + hexf("#5A4C42") * 0.5
    # mound: lit up-left, shadow down-right, from the distance to the edge
    hgt = np.clip(-d, 0, 0.35); gy, gx = np.gradient(hgt); col = col * np.clip(1 + 28 * (-gx + gy), 0.6, 1.35)[..., None]
    rim = (d < 0) & (d > -0.07); col[rim] = col[rim] * 0.7                    # dark lip where the rock bed meets the dust
    spill = (d >= 0) & (d < 0.3) & (FT.noise(max(H, W), 1, 60)[:H, :W] > 0.66 + d)   # loose bits past the edge
    col[spill] = tile[spill]; al[spill] = 1
    halo = (d >= 0) & (d < 0.18) & (al == 0) & (FT.noise(max(H, W), 2, 61)[:H, :W] > 0.45)
    col[halo] = hexf("#5A5048"); al[halo] = 1 / 3                              # darker scuffed ground right around the ore
    if wet: col = col * 0.85
    return col, al

def frost_decal(opt, d, X, Y, cx, cy, rng):
    """round 3 B1 (plates + ferns + lit and shadow edges), driven by the outline instead of the squares"""
    H, W = d.shape; out = np.maximum(d, 0)
    sn = np.tile(BT.grain("frost", BT.hexc("#DCE6EE"), 1024), (2, 2, 1))[:H, :W]
    n = FT.noise(max(H, W), 12, 30)[:H, :W]; reach = 0.5 * (0.55 + 0.45 * n)        # ferns at most ~0.5 m past the outline
    pr = random.Random(int(rng.integers(1e6)))                              # python Random for the round 3 helpers
    cid, de, cpts = F3.voronoi_plates(X, Y, pr)
    keep = np.array([pr.random() < 0.55 for _ in cpts])
    crust = keep[cid] & (d <= 0.02) & (de > 0.025); edge_line = keep[cid] & (d <= 0.02) & (de <= 0.025) & (de > 0.008)
    # ferns grow outward from points on the outline, along the outline's normal
    gy, gx = np.gradient(d); segs = []
    ii, jj = np.nonzero(np.abs(d) < 0.02)
    for k in rng.choice(len(ii), min(70, len(ii)), replace=False):
        i, j = ii[k], jj[k]; a = math.atan2(-gy[i, j], gx[i, j]) + pr.gauss(0, 0.45)   # image rows run down = -y
        F3.fern(None, X[i, j], Y[i, j], a, pr.uniform(0.35, 0.8), pr, 2, gen=segs)
    L = F3.draw_ferns(segs, cx, cy, (W, H))
    fern_on = (L["body"] | L["hi"] | L["sh"]) & (out <= reach)
    tex = 0.9 + 0.2 * (sn.mean(-1) - sn.mean())
    col = hexf(F3.FROST) * tex[..., None] * np.ones((H, W, 1))
    col[L["sh"] & ~L["body"]] = hexf(F3.FROST_SH); col[L["hi"] & ~L["body"]] = hexf(F3.FROST_HI)
    al = np.where(fern_on, 1.0, 0.0)
    cs = FT.blur(crust.astype(float), 3); cgy, cgx = np.gradient(cs); lit = (-cgx - cgy)
    cc = hexf(F3.FROST) * tex[..., None] * (1 + 2.5 * lit)[..., None]
    col = np.where(crust[..., None], cc, col)
    col[crust & (lit > 0.03)] = hexf(F3.FROST_HI); col[crust & (lit < -0.03)] = hexf(F3.FROST_SH)
    al = np.where(crust, 1.0, al)
    col[edge_line] = hexf(F3.FROST_DEEP); al = np.where(edge_line, 1.0, al)
    dust = (FT.noise(max(H, W), 1, 40)[:H, :W] > 0.6) & (d > 0) & (d < 0.3 * (0.6 + 0.8 * n)) & (al == 0)
    col[dust] = hexf(F3.FROST); al = np.where(dust, 2 / 3, al)
    hn = FT.noise(max(H, W), 2, 41)[:H, :W]; hn = (hn - hn.mean()) / hn.std()
    halo = (d > 0.02) & (out < reach * (0.7 + 0.12 * hn)) & (al == 0)
    col[halo] = hexf("#4E5866"); al = np.where(halo, 1 / 3, al)
    return col, al

def stones(tag, d, vs, X, Y, rng, n=4):
    """patch_scatter_n loose ore stones in the spill (between the veins and the outline)"""
    ii, jj = np.nonzero((vs > 0.25) & (d < (0.3 if tag.startswith("O3") else -0.1))); parts = []   # cluster: rubble between the mounds
    for k in rng.choice(len(ii), min(n, len(ii)), replace=False):
        parts.append(FC0.Cr.gem((X[ii[k], jj[k]], Y[ii[k], jj[k]], 0.03), rng.uniform(0.12, 0.22), 6, rng.uniform(0.08, 0.14)))
    if parts: R.obj("Stones_" + tag, parts, "orebed")

def decal_obj(name, im, cx, cy, z):
    o = R.obj(name, [R.p_box((cx - F3.DW / 2, cy - F3.DH / 2, z), (cx + F3.DW / 2, cy + F3.DH / 2, z + 0.001))], "rime")
    FT.put(o, F3.decal_mat("M_" + name, im, cx, cy)); return o

def crown_and_clusters(opt, d, X, Y, cx, cy, rng):
    """B1 shard clusters on the ore + a bit of frost crown: two arcs of tall shards on the outline, leaning out"""
    parts = []; gy, gx = np.gradient(d)
    ii, jj = np.nonzero(d < -0.25)
    for c in range(10):                                                     # clusters of 4 inside the ore
        k = rng.integers(len(ii)); ccx, ccy = X[ii[k], jj[k]], Y[ii[k], jj[k]]
        for _ in range(4):
            parts.append(F3.shard((ccx + rng.normal(0, 0.08), ccy + rng.normal(0, 0.08), 0.05), rng.uniform(0, 6.3),
                                  math.radians(rng.uniform(8, 30)), rng.uniform(0.03, 0.06), rng.uniform(0.14, 0.32), random.Random(int(rng.integers(1e6)))))
    bi, bj = np.nonzero(np.abs(d + 0.08) < 0.015)                           # just inside the outline
    ang = np.arctan2(Y[bi, bj] - cy, X[bi, bj] - cx)
    for a0 in rng.uniform(-math.pi, math.pi, 2):                            # two crown arcs, ~70 deg each
        sel = np.nonzero(np.abs((ang - a0 + math.pi) % (2 * math.pi) - math.pi) < 0.6)[0]
        for k in rng.choice(sel, min(14, len(sel)), replace=False) if len(sel) else []:
            i, j = bi[k], bj[k]; nd = math.atan2(-gy[i, j], gx[i, j])
            parts.append(F3.shard((X[i, j], Y[i, j], 0.05), nd + rng.normal(0, 0.25), math.radians(rng.uniform(12, 32)),
                                  rng.uniform(0.035, 0.07), rng.uniform(0.22, 0.48), random.Random(int(rng.integers(1e6)))))
    o = R.obj("Shards_" + opt, parts, "rime"); o.data.materials.clear(); o.data.materials.append(F3.SM); return o

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(orebed="#4A3A30", wet="#3E3B38", rime="#F2F6FA", frostground="#C9D3DC", ore_grey="#8C8A88", fc_ground="#7A756C")
    TX_ = FT.make_textures(); F3.ore_tex()
    ORE = np.array(bpy.data.images.load(os.path.join(TEXD, "ore_r3_%s.png" % VER)).pixels[:]).reshape(256, 256, 4)[::-1, :, :3]
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.54, 0.6, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.0; sun.angle = math.radians(6)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    F3.SM = F3.shard_mat()
    gnd = R.obj("Ground", [R.p_box((-40, -40, -0.2), (40, 40, 0))], "fc_ground"); FT.put(gnd, FT.tex_mat("T_ground", TX_["ground"], 0.25))
    tiles = {}
    for k, (opt, y) in enumerate(ROWS.items()):
        rng = np.random.default_rng(100 + k)
        for st, cx in (("frozen", FX), ("thawed", TX)):
            X, Y = F3.world_grid(cx, y); d, vs = sdf(opt, X, Y, cx, y, 70 + k)
            oc, oa = ore_decal(opt, d, vs, ORE, wet=(st == "thawed"))
            stones(opt + st, d, vs, X, Y, np.random.default_rng(200 + k))
            decal_obj("Ore_%s_%s" % (opt, st), save_rgba("oredecal_%s_%s" % (opt, st), oc, oa), cx, y, 0.03)
            if st == "frozen":
                fc, fa = frost_decal(opt, d, X, Y, cx, y, rng)
                decal_obj("Frost_" + opt, save_rgba("frost_B1_" + opt, fc, fa), cx, y, 0.055)
                crown_and_clusters(opt, d, X, Y, cx, y, rng)
            else:
                FT.put(R.obj("Wet_" + opt, [FT.blob_poly(cx, y, 3.1 + PAD[opt], 1.6 + PAD[opt], 0.008, random.Random(k))], "wet"), FT.tex_mat("T_wet_" + opt, TX_["wet"], 0.5))
        tiles[opt] = ore_tiles(opt, FX, y, 70 + k)
    with open(os.path.join(RD, "crust_r4_tiles_%s.txt" % VER), "w") as f:
        for opt, t in tiles.items(): f.write("%s %s %s\n" % (opt, PAD[opt], " ".join("%g,%g,%g,%g" % b for b in t)))
    P.driver(0.0, 0.0)
    SF.nodeify()
    sc.render.resolution_x, sc.render.resolution_y = 640, 360
    def snap(name, cam):
        sc.camera = cam; sc.render.filepath = os.path.join(RD, "crust_r4_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    for opt, y in ROWS.items():
        snap(opt + "_frozen", SF.FC.iso_cam("C_%s_f" % opt, (FX, y, 0.1), 9.5, yaw=20))
        snap(opt + "_thawed", SF.FC.iso_cam("C_%s_t" % opt, (TX, y, 0.1), 9.5, yaw=20))
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
    snap("game", SF.FC.iso_cam("C_all", (0, 0, 0.1), 48))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FC0.OUT, "PH_FrostCrust_r4_%s.blend" % VER))
