# Frost crust, round 3: look B (hoarfrost) only. The director picked B on 2026-12-02: "I like the idea, but the looks still need
# fixing". Asks: crisper frost crystals, better contrast with the ore, a nicer edge where frost meets ground. Art, 2026-12-02.
# What changed from round 2 (make_frostcrust_tex.py v02):
#   - frost is one painted decal over the slot (UV-mapped, 128 px = 1 m, Closest), not a tiled noise: crisp dendrites drawn with
#     a lit white edge and a blue shadow edge, so every crystal reads at PS2 size
#   - frost is blue-white with BLUE shadows (#7FA6C8), the copper is brighter (#D9773A): complementary colours, so the ore pops
#   - the edge: ferns grow out from the vein and thin out within 1 m (LD), over a faint cold damp halo that frames the frost
#   - the white cones become faceted ice shards (6-sided, leaning outward), clustered, not a carpet of teeth
# Three variants of B, frozen, each on its own row; one thawed slot for reference:
#   B1 Crystal crust  plates of frost with cracks between them; about half of each vein still shows through open windows
#   B2 Fern lace      no solid crust: dense ferns lace over the ore; the most ore colour, the lightest look
#   B3 Frost crown    the vein centres stay open and glowing; a thick crust and a crown of tall shards frame each vein
# Run: blender -b --factory-startup --python tools/blender/make_frostcrust_r3.py
import bpy, math, os, sys, random
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_frostcrust_tex as FT
FC0, R, P, SF, BT, V = FT.FC0, FT.R, FT.P, FT.SF, FT.BT, FT.V
VER = "v03"; FT.VER = VER
RD, TEXD = FT.RD, FT.TEXD
PXM = 128                                                     # px per metre
DW, DH = 7.5, 4.125                                           # decal size (m) -> 960 x 528 px
ROWS = {"B1": 16.0, "B2": 0.0, "B3": -16.0}
FROST_HI, FROST, FROST_SH, FROST_DEEP = "#F4F8FC", "#CFE0EE", "#7FA6C8", "#5E86A8"
hexf = lambda h: np.array(BT.hexc(h))

# ---------------- textures ----------------
def ore_tex():
    """round 3 ore: darker bed, brighter and bigger copper nuggets with a patina rim (contrast against the blue frost)"""
    N = 256
    bed = BT.grain("rock", BT.hexc("#4A3E38"), N)[:N, :N] * (0.85 + 0.25 * FT.noise(N, 10, 4))[..., None]
    nm, nh = FT.blobs(N, 34, 8, 17, 5)
    cu = hexf("#D9773A") * (0.8 + 0.5 * nh)[..., None]
    rim = (nm > 0) & (FT.blur(nm, 2) < 0.75)
    ore = np.where(nm[..., None] > 0, cu, bed); ore[rim] = ore[rim] * 0.4 + hexf("#5E9A7A") * 0.6
    return FT.save("ore_r3", np.maximum(FT.shade(ore, nh * 3 + FT.noise(N, 3, 6) * 0.3, 1.0), 0.26), seed=2)

def world_grid(cx, cy):
    """world (x, y) of every decal pixel; row 0 is the top (max y), as V.write expects"""
    W, H = int(DW * PXM), int(DH * PXM)
    xs = cx - DW / 2 + (np.arange(W) + 0.5) / PXM; ys = cy + DH / 2 - (np.arange(H) + 0.5) / PXM
    return np.meshgrid(xs, ys)

def vein_dist(X, Y, cx, cy):
    """metres outside the union of the two 2 x 2 m veins (0 inside), and metres inside (depth from the vein edge)"""
    out, inside = np.full(X.shape, 9.0), np.zeros(X.shape)
    for vx, vy in FC0.veins(cx, cy):
        dx, dy = np.abs(X - vx) - 1, np.abs(Y - vy) - 1
        o = np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)); out = np.minimum(out, o)
        inside = np.maximum(inside, np.clip(-np.maximum(dx, dy), 0, None))
    return out, inside

def to_px(x, y, cx, cy): return ((x - cx + DW / 2) * PXM, (cy + DH / 2 - y) * PXM)

def fern(d, x, y, a, L, rng, w, depth=0, gen=None):
    """one frost dendrite in world metres: a trunk with side branches at +-60 deg (ice crystal angle), recursive"""
    steps = max(2, int(L * PXM / 3)); pts = [(x, y)]
    for k in range(steps):
        x += math.cos(a) * L / steps; y += math.sin(a) * L / steps; a += rng.gauss(0, 0.05); pts.append((x, y))
        if depth < 2 and k % 2 == 1 and k < steps - 1:
            for s in (-1, 1):
                if rng.random() < 0.85: fern(d, x, y, a + s * math.pi / 3, L * (1 - k / steps) * 0.42, rng, max(1, w - 1), depth + 1, gen)
    gen.append((pts, w))

def draw_ferns(segs, cx, cy, size):
    """lit edge up-left in white, shadow down-right in blue, body in frost: crisp at 128 px/m"""
    W, H = size; layers = {}
    for name, off in (("sh", (1, 1)), ("hi", (-1, -1)), ("body", (0, 0))):
        m = np.zeros((H, W), bool)
        for pts, w in segs:
            pp = np.array([to_px(x, y, cx, cy) for x, y in pts]) + off
            for (x0, y0), (x1, y1) in zip(pp[:-1], pp[1:]):
                n = int(max(abs(x1 - x0), abs(y1 - y0)) * 2) + 1
                xs = np.linspace(x0, x1, n); ys = np.linspace(y0, y1, n)
                for dx in range(w):
                    for dy in range(w):
                        xi = (xs + dx - w // 2).astype(int); yi = (ys + dy - w // 2).astype(int)
                        ok = (xi >= 0) & (xi < W) & (yi >= 0) & (yi < H); m[yi[ok], xi[ok]] = True
        layers[name] = m
    return layers

def quant16(col, seed=0):
    """16 colours: k-means on a sample, then assign every pixel (numpy only; Blender has no PIL)"""
    px = col.reshape(-1, 3); rng = np.random.default_rng(seed)
    smp = px[rng.choice(len(px), 20000, replace=False)]
    cent = smp[np.argsort(smp.sum(1))[np.linspace(0, len(smp) - 1, 16).astype(int)]].copy()
    for _ in range(20):
        idx = np.argmin(((smp[:, None] - cent[None]) ** 2).sum(-1), 1)
        for j in range(16):
            if (idx == j).any(): cent[j] = smp[idx == j].mean(0)
    out = np.empty_like(px)
    for i in range(0, len(px), 50000):
        c = px[i:i + 50000]; out[i:i + 50000] = cent[np.argmin(((c[:, None] - cent[None]) ** 2).sum(-1), 1)]
    return out.reshape(col.shape)

def voronoi_plates(X, Y, rng, cell=0.32):
    """frost plates: Voronoi cells about `cell` m across; returns cell id and distance to the nearest cell edge (m)"""
    pts = np.array([(rng.uniform(X.min(), X.max()), rng.uniform(Y.min(), Y.max())) for _ in range(int(DW * DH / cell ** 2))])
    m1 = np.full(X.shape, 99.0); m2 = np.full(X.shape, 99.0); cid = np.zeros(X.shape, int)
    for i, (px, py) in enumerate(pts):
        d = np.hypot(X - px, Y - py); closer = d < m1
        m2 = np.where(closer, m1, np.minimum(m2, d)); cid = np.where(closer, i, cid); m1 = np.where(closer, d, m1)
    return cid, (m2 - m1) / 2, pts

def frost_decal(var, cx, cy, rng):
    X, Y = world_grid(cx, cy); H, W = X.shape
    out, inside = vein_dist(X, Y, cx, cy)
    sn = BT.grain("frost", BT.hexc("#DCE6EE"), 1024)[:H, :W]
    col = np.zeros((H, W, 3)); al = np.zeros((H, W))
    crust = np.zeros((H, W), bool); edge_line = np.zeros((H, W), bool)
    n = FT.noise(max(H, W), 12, 30 + len(var))[:H, :W]
    reach = 1.0 * (0.55 + 0.45 * n)                                         # ragged edge, never past 1 m from the vein (LD)
    segs = []
    if var == "B1":
        cid, de, cpts = voronoi_plates(X, Y, rng)
        keep = np.array([rng.random() < 0.55 for _ in cpts])
        crust = keep[cid] & (out <= 0.02) & (de > 0.025)
        edge_line = keep[cid] & (out <= 0.02) & (de <= 0.025) & (de > 0.008)
        grow = [(rng.uniform(cx - 2.5, cx + 2.5), cy + s * 1.0, s * math.pi / 2 + rng.gauss(0, 0.5)) for s in (-1, 1) for _ in range(18)]
        grow += [(cx + s * 2.5, rng.uniform(cy - 1, cy + 1), (0 if s > 0 else math.pi) + rng.gauss(0, 0.5)) for s in (-1, 1) for _ in range(8)]
        for x, y, a in grow: fern(None, x, y, a, rng.uniform(0.35, 0.8), rng, 2, gen=segs)
    elif var == "B2":
        for _ in range(110):                                                # lace over the veins
            vx, vy = FC0.veins(cx, cy)[rng.randrange(2)]
            fern(None, vx + rng.uniform(-1, 1), vy + rng.uniform(-1, 1), rng.uniform(0, 2 * math.pi), rng.uniform(0.25, 0.55), rng, 2, gen=segs)
        grow = [(rng.uniform(cx - 2.5, cx + 2.5), cy + s * 1.0, s * math.pi / 2 + rng.gauss(0, 0.6)) for s in (-1, 1) for _ in range(22)]
        grow += [(cx + s * 2.5, rng.uniform(cy - 1, cy + 1), (0 if s > 0 else math.pi) + rng.gauss(0, 0.6)) for s in (-1, 1) for _ in range(9)]
        for x, y, a in grow: fern(None, x, y, a, rng.uniform(0.4, 0.9), rng, 2, gen=segs)
    else:                                                                   # B3 crown
        n2 = FT.noise(max(H, W), 4, 50)[:H, :W]; n2 = (n2 - n2.mean()) / n2.std()
        crust = (out <= 0.02) & ((inside < 0.36 + 0.09 * n2) | (np.abs(X - cx) < 0.5 + 0.08 * n2))
        edge_line = (out <= 0.02) & ~crust & (FT.blur(crust.astype(float), 2) > 0.05)
        grow = [(rng.uniform(cx - 2.5, cx + 2.5), cy + s * 1.0, s * math.pi / 2 + rng.gauss(0, 0.5)) for s in (-1, 1) for _ in range(20)]
        grow += [(cx + s * 2.5, rng.uniform(cy - 1, cy + 1), (0 if s > 0 else math.pi) + rng.gauss(0, 0.5)) for s in (-1, 1) for _ in range(8)]
        for x, y, a in grow: fern(None, x, y, a, rng.uniform(0.25, 0.6), rng, 2, gen=segs)
    L = draw_ferns(segs, cx, cy, (W, H))
    lim = out <= reach
    fern_on = (L["body"] | L["hi"] | L["sh"]) & lim
    # colours: deep blue shadow < blue shadow < frost body < white highlight; texture from the snow photo kept faint
    tex = 0.9 + 0.2 * (sn.mean(-1) - sn.mean())
    body = hexf(FROST) * tex[..., None]
    col[:] = body
    col[L["sh"] & ~L["body"]] = hexf(FROST_SH)
    col[L["hi"] & ~L["body"]] = hexf(FROST_HI)
    al = np.where(fern_on, 1.0, 0.0)
    if crust.any():
        cs = FT.blur(crust.astype(float), 3)                               # raised plate: lit top-left rim, blue shadow bottom-right
        gy, gx = np.gradient(cs); lit = (-gx - gy)
        cc = hexf(FROST) * tex[..., None] * (1 + 2.5 * lit)[..., None]
        col = np.where(crust[..., None], cc, col)
        col[crust & (lit > 0.03)] = hexf(FROST_HI); col[crust & (lit < -0.03)] = hexf(FROST_SH)
        al = np.where(crust, 1.0, al)
    col[edge_line] = hexf(FROST_DEEP); al = np.where(edge_line, 1.0, al)
    # faint frost dust right at the vein (2/3 alpha speckle), fades out by 0.3 m: softens the vein's straight edge
    dust = (FT.noise(max(H, W), 1, 40)[:H, :W] > 0.6) & (out > 0) & (out < 0.3 * (0.6 + 0.8 * n)) & (al == 0)
    col[dust] = hexf(FROST); al = np.where(dust, 2 / 3, al)
    # cold damp halo: a darker, bluer ground ring under the frost edge (1/3 alpha) that frames the frost against the dust
    hn = FT.noise(max(H, W), 2, 41)[:H, :W]; hn = (hn - hn.mean()) / hn.std()
    halo = (out > 0.02) & (out < reach * (0.7 + 0.12 * hn)) & (al == 0)            # ragged, stays under the fern tips
    col[halo] = hexf("#4E5866"); al = np.where(halo, 1 / 3, al)
    col = np.maximum(col, 0.26)
    # 16 colours (k-means), alpha in 4 steps
    rgb = quant16(np.clip(col, 0, 1))
    p = os.path.join(TEXD, "frost_%s_%s.png" % (var, VER))
    if os.path.exists(p): os.remove(p)
    V.write(np.dstack([rgb, np.round(al * 3) / 3]).astype(np.float32), p)
    return bpy.data.images.load(p, check_existing=True)

# ---------------- scene ----------------
def decal_mat(name, im, cx, cy):
    m = bpy.data.materials.new(name); m.surface_render_method = "BLENDED"; nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new("ShaderNodeOutputMaterial"); pb = nt.nodes.new("ShaderNodeBsdfPrincipled"); pb.inputs["Roughness"].default_value = 0.55
    tc = nt.nodes.new("ShaderNodeTexCoord"); mp = nt.nodes.new("ShaderNodeMapping")
    mp.inputs["Scale"].default_value = (1 / DW, 1 / DH, 1); mp.inputs["Location"].default_value = (-(cx - DW / 2) / DW, -(cy - DH / 2) / DH, 0)
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Closest"; t.extension = "CLIP"
    nt.links.new(tc.outputs["Object"], mp.inputs["Vector"]); nt.links.new(mp.outputs[0], t.inputs["Vector"])
    nt.links.new(t.outputs["Color"], pb.inputs["Base Color"])
    mix = nt.nodes.new("ShaderNodeMixShader"); tr = nt.nodes.new("ShaderNodeBsdfTransparent")
    nt.links.new(t.outputs["Alpha"], mix.inputs[0]); nt.links.new(tr.outputs[0], mix.inputs[1]); nt.links.new(pb.outputs[0], mix.inputs[2])
    nt.links.new(mix.outputs[0], o.inputs[0]); return m

def shard_mat():
    m = bpy.data.materials.new("M_shard"); nt = m.node_tree; pb = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    c = (*R.lin("#DCEBF7")[:3], 1); pb.inputs["Base Color"].default_value = c; pb.inputs["Roughness"].default_value = 0.18
    pb.inputs["Emission Color"].default_value = (*R.lin("#73B3FF")[:3], 1); pb.inputs["Emission Strength"].default_value = 0.08
    return m

def shard(base, lean_dir, lean, r, h, rng):
    """6-sided ice prism with a pointed tip, leaning away from the vein centre"""
    bx, by, bz = base; ax, ay = math.cos(lean_dir), math.sin(lean_dir)
    top = (bx + ax * math.sin(lean) * h, by + ay * math.sin(lean) * h, bz + math.cos(lean) * h)
    mid = (bx + (top[0] - bx) * 0.72, by + (top[1] - by) * 0.72, bz + (top[2] - bz) * 0.72)
    ph = rng.uniform(0, 1); v = []
    for c, rr in ((base, r), (mid, r * 0.9)):
        for k in range(6):
            a = 2 * math.pi * (k + ph) / 6; v.append((c[0] + rr * math.cos(a), c[1] + rr * math.sin(a), c[2]))
    v.append(top); f = [tuple(range(5, -1, -1))]
    for k in range(6):
        f.append((k, (k + 1) % 6, 6 + (k + 1) % 6, 6 + k)); f.append((6 + k, 6 + (k + 1) % 6, 12))
    return v, f

def shards(var, cx, cy, rng):
    parts = []
    spec = {"B1": (70, 0.03, 0.06, 0.14, 0.32), "B2": (24, 0.02, 0.04, 0.08, 0.16), "B3": (90, 0.035, 0.07, 0.2, 0.46)}[var]
    n, r0, r1, h0, h1 = spec; vs = FC0.veins(cx, cy)
    for i in range(n):
        vx, vy = vs[i % 2]
        if var == "B3":                                                    # crown: on the vein rim, leaning out
            side = rng.randrange(4); t = rng.uniform(-0.95, 0.95)
            px, py = [(vx + t, vy + 0.82), (vx + t, vy - 0.82), (vx + 0.82, vy + t), (vx - 0.82, vy + t)][side]
        else:                                                              # clusters of 3-5
            if i % 4 == 0: ccx, ccy = vx + rng.uniform(-0.85, 0.85), vy + rng.uniform(-0.85, 0.85)
            px, py = ccx + rng.gauss(0, 0.08), ccy + rng.gauss(0, 0.08)
        ld = math.atan2(py - vy, px - vx) + rng.gauss(0, 0.4)
        parts.append(shard((px, py, 0.05), ld, math.radians(rng.uniform(8, 35)), rng.uniform(r0, r1), rng.uniform(h0, h1), rng))
    o = R.obj("Shards_" + var, parts, "rime"); o.data.materials.clear(); o.data.materials.append(SM); return o

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(orebed="#4A3A30", wet="#3E3B38", rime="#F2F6FA", frostground="#C9D3DC", ore_grey="#8C8A88", fc_ground="#7A756C")
    TX = FT.make_textures(); ORE = ore_tex()
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.54, 0.6, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.0; sun.angle = math.radians(6)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    SM = shard_mat(); rng = random.Random(23)
    gnd = R.obj("Ground", [R.p_box((-40, -40, -0.2), (40, 40, 0))], "fc_ground"); FT.put(gnd, FT.tex_mat("T_ground", TX["ground"], 0.25))
    ore_m = FT.tex_mat("T_ore3", ORE, 0.5); wet_m = FT.tex_mat("T_wet", TX["wet"], 0.5); orew_m = FT.tex_mat("T_ore_wet", TX["ore_wet"], 0.5)
    for var, y in ROWS.items():
        FC0.ore(FC0.FX, y, "ore_cu", rng, var); FT.put(bpy.data.objects["OreBed_" + var], ore_m); bpy.data.objects["Ore_" + var].hide_render = True
        im = frost_decal(var, FC0.FX, y, random.Random({"B1": 31, "B2": 32, "B3": 33}[var]))
        dec = R.obj("Frost_" + var, [R.p_box((FC0.FX - DW / 2, y - DH / 2, 0.055), (FC0.FX + DW / 2, y + DH / 2, 0.056))], "rime")
        FT.put(dec, decal_mat("T_frost_" + var, im, FC0.FX, y))
        shards(var, FC0.FX, y, rng)
    # one thawed slot for reference (row B2)
    FC0.ore(FC0.TX, 0.0, "ore_cu", rng, "T"); FT.put(bpy.data.objects["OreBed_T"], ore_m); bpy.data.objects["Ore_T"].hide_render = True
    FT.put(R.obj("Wet_T", [FT.blob_poly(FC0.TX, 0.0, 3.7, 1.9, 0.008, rng)], "wet"), wet_m)
    P.driver(0.0, 0.0)
    SF.nodeify()
    sc.render.resolution_x, sc.render.resolution_y = 640, 360
    def snap(name, cam):
        sc.camera = cam; sc.render.filepath = os.path.join(RD, "crust_r3_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    for var, y in ROWS.items():
        snap(var, SF.FC.iso_cam("C_" + var, (FC0.FX, y, 0.1), 9.0, yaw=20))
        snap(var + "_close", SF.FC.iso_cam("C_%s_c" % var, (FC0.FX + 1.5, y, 0.1), 3.6, yaw=20))
    snap("thawed", SF.FC.iso_cam("C_thaw", (FC0.TX, 0.0, 0.1), 9.0, yaw=20))
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
    snap("game", SF.FC.iso_cam("C_all", (0, 0, 0.1), 48))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FC0.OUT, "PH_FrostCrust_r3_%s.blend" % VER))
