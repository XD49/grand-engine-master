# Frost crust, round 2 (director: "Nothing looks nice right now... maybe it needs textures"). Art, 2026-12-02.
# Same three looks and the same slot as make_frostcrust_s0.py, now with PS2 textures (128 px = 1 m, 16 colours, Closest filter)
# built from the photo sets (Rock064 ground and ore bed, Snow015 frost) plus painted masks:
#   ground   dusty earth with pebbles            ore      dark rock bed, copper nuggets with green patina edges
#   wet      the same, darker and bluer (thaw)   ice      blue-white with white cracks and bubbles (look A, on a clear slab)
#   rime     feathery frost ferns with gaps so the ore peeks through (look B, a decal over the ore + frost spikes)
#   grey ore the ore bed drained of colour, frost speckle (look C, with the low haze)
# Renders at PS2 size (640 x 360, shown 2x on the card). Run: blender -b --factory-startup --python tools/blender/make_frostcrust_tex.py
import bpy, math, os, sys, random
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_bigtex as BT
import make_frostcrust_s0 as FC0
T, V, S = BT.T, BT.V, BT.S
SF, R, P = FC0.SF, FC0.R, FC0.P
VER = "v02"
TEXD = os.path.join(FC0.OUT, "tex"); os.makedirs(TEXD, exist_ok=True)
RD = FC0.RD

def blur(a, r):
    k = np.ones(2 * r + 1) / (2 * r + 1); o = a
    for ax in (0, 1): o = np.apply_along_axis(lambda m: np.convolve(np.pad(m, r, mode="wrap"), k, "valid"), ax, o)
    return o

def noise(n, s, seed):
    rng = np.random.default_rng(seed); return blur(rng.random((n, n)), s)

def blobs(n, count, rmin, rmax, seed):
    rng = np.random.default_rng(seed); yy, xx = np.mgrid[0:n, 0:n]; m = np.zeros((n, n)); h = np.zeros((n, n))
    for _ in range(count):
        cx, cy, r = rng.integers(0, n), rng.integers(0, n), rng.uniform(rmin, rmax)
        dx = (xx - cx + n / 2) % n - n / 2; dy = (yy - cy + n / 2) % n - n / 2
        d = np.hypot(dx * rng.uniform(0.7, 1.3), dy) / r
        inside = d < 1; m[inside] = 1; h = np.maximum(h, np.clip(1 - d, 0, 1))
    return m, h

def shade(c, h, k=1.0):
    """light from the up-left on a height field: lit and shadowed rims"""
    gy, gx = np.gradient(h); l = 1 + k * (-gx - gy) * 6
    return c * np.clip(l, 0.5, 1.6)[..., None]

def col(hexs): return np.array(BT.hexc(hexs))

def save(name, rgb, alpha=None, seed=1):
    p = os.path.join(TEXD, "%s_%s.png" % (name, VER))
    if os.path.exists(p): os.remove(p)
    q = T.reduce16(np.clip(rgb, 0, 1), seed)
    V.write(np.dstack([q, np.ones(q.shape[:2]) if alpha is None else alpha]).astype(np.float32), p)
    return bpy.data.images.load(p, check_existing=True)

def make_textures():
    N = 512
    g = BT.grain("rock", BT.hexc("#857E72"), N)[:N, :N]; g = 0.5 * g + 0.5 * g.mean((0, 1))
    pm, ph = blobs(N, 140, 3, 9, 2)                                         # pebbles
    ground = shade(g * (0.88 + 0.25 * noise(N, 40, 3))[..., None] * np.where(pm[..., None] > 0, 1.05, 1.0), ph, 0.3)
    N2 = 256
    bed = BT.grain("rock", BT.hexc("#4E4038"), N2)[:N2, :N2] * (0.8 + 0.3 * noise(N2, 10, 4))[..., None]
    nm, nh = blobs(N2, 26, 7, 16, 5)                                        # copper nuggets
    cu = col("#C66A36") * (0.75 + 0.5 * nh)[..., None]
    rim = (nm > 0) & (blur(nm, 2) < 0.75)                                    # patina at the nugget edges
    ore = np.where(nm[..., None] > 0, cu, bed); ore[rim] = ore[rim] * 0.4 + col("#5E9A7A") * 0.6
    ore = shade(ore, nh * 3 + noise(N2, 3, 6) * 0.3, 1.0)
    out = {"ground": save("ground", ground, seed=1), "ore": save("ore", ore, seed=2)}
    out["wet"] = save("wet", (ground - ground.mean()) * 1.3 + col("#4C525A"), seed=3)
    out["ore_wet"] = save("ore_wet", ore * 0.85 + col("#202830") * 0.05, seed=4)
    grey = ore.mean(-1, keepdims=True) * np.ones(3) * col("#C4CCD4") / 0.75
    fs = noise(N2, 1, 7) > 0.62
    grey[fs] = grey[fs] * 0.4 + 0.6 * col("#E8EEF4")
    out["ore_grey"] = save("ore_grey", grey * 0.9, seed=5)
    # rime: feathery ferns (branching strokes), gaps where the ore peeks through
    sn = BT.grain("frost", BT.hexc("#DCE6EE"), N2)[:N2, :N2]
    fern = np.zeros((N2, N2)); rng = np.random.default_rng(8)
    for _ in range(70):
        x, y, a = rng.uniform(0, N2), rng.uniform(0, N2), rng.uniform(0, 2 * np.pi)
        for k in range(int(rng.integers(20, 50))):
            x += np.cos(a) * 1.5; y += np.sin(a) * 1.5; a += rng.normal(0, 0.12)
            fern[int(y) % N2, int(x) % N2] = 1
            if k % 4 == 0:
                for s in (-1, 1):
                    bx, by = x, y
                    for _ in range(6): bx += np.cos(a + s * 0.9) * 1.2; by += np.sin(a + s * 0.9) * 1.2; fern[int(by) % N2, int(bx) % N2] = 1
    fern = np.clip(blur(fern, 1) * 2.5, 0, 1)
    cn = noise(N2, 10, 9); cover = (cn > np.percentile(cn, 45)).astype(float)   # ~55% thick crust, the rest open
    a = np.clip(cover + fern * 0.6, 0, 1)
    rime = shade(sn * (0.92 + 0.15 * fern)[..., None], fern * 0.6 + cover * 0.4, 0.6)
    out["rime"] = save("rime", rime, (a > 0.45).astype(float), seed=6)
    # ice: blue-white, white cracks, bubbles
    ice = BT.grain("frost", BT.hexc("#9CC6E4"), N2)[:N2, :N2] * (0.85 + 0.25 * noise(N2, 18, 10))[..., None]
    cr = np.zeros((N2, N2))
    for _ in range(9):
        x, y, a = rng.uniform(0, N2), rng.uniform(0, N2), rng.uniform(0, 2 * np.pi)
        for _ in range(int(rng.integers(40, 110))): x += np.cos(a) * 1.5; y += np.sin(a) * 1.5; a += rng.normal(0, 0.18); cr[int(y) % N2, int(x) % N2] = 1
    bm, bh = blobs(N2, 60, 1.5, 3.5, 11)
    ice = np.where(cr[..., None] > 0, col("#F4F8FC"), ice); ice = np.where((bm > 0)[..., None], ice * 1.15, ice)
    out["ice"] = save("ice", ice, seed=7)
    return out

def tex_mat(name, im, scale, alpha=None, rough=0.9, clear=None):
    """image on Object-coord box projection (Closest); alpha from the image, or a clear mix (ice) at `clear`"""
    m = bpy.data.materials.new(name); nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new("ShaderNodeOutputMaterial"); pb = nt.nodes.new("ShaderNodeBsdfPrincipled")
    pb.inputs["Roughness"].default_value = rough
    t = S.tex_node(nt, im, scale, (0, 0)); nt.links.new(t.outputs["Color"], pb.inputs["Base Color"])
    if alpha or clear:
        m.surface_render_method = "BLENDED"; mix = nt.nodes.new("ShaderNodeMixShader"); tr = nt.nodes.new("ShaderNodeBsdfTransparent")
        if clear: mix.inputs[0].default_value = clear
        else: nt.links.new(t.outputs["Alpha"], mix.inputs[0])
        nt.links.new(tr.outputs[0], mix.inputs[1]); nt.links.new(pb.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], o.inputs[0])
    else: nt.links.new(pb.outputs[0], o.inputs[0])
    return m

def blob_poly(cx, cy, rx, ry, z, rng, n=32):
    """irregular flat patch (wet ground, frost) instead of a straight-edged box"""
    ph = [rng.uniform(0, 6.3) for _ in range(3)]
    v = [(cx, cy, z)] + [(cx + rx * (1 + 0.12 * math.sin(3 * a + ph[0]) + 0.08 * math.sin(7 * a + ph[1])) * math.cos(a),
                          cy + ry * (1 + 0.12 * math.sin(4 * a + ph[2]) + 0.08 * math.sin(9 * a + ph[0])) * math.sin(a), z)
                         for a in (2 * math.pi * i / n for i in range(n))]
    return v, [(0, 1 + i, 1 + (i + 1) % n) for i in range(n)]

def put(o, m):
    o.data.materials.clear(); o.data.materials.append(m)

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(orebed="#4A3A30", wet="#3E3B38", rime="#F2F6FA", frostground="#C9D3DC", ore_grey="#8C8A88", fc_ground="#7A756C")
    TX = make_textures()
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.54, 0.6, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.0; sun.angle = math.radians(6)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    rng = random.Random(5)
    gnd = R.obj("Ground", [R.p_box((-40, -40, -0.2), (40, 40, 0))], "fc_ground"); put(gnd, tex_mat("T_ground", TX["ground"], 0.25))
    M = {k: tex_mat("T_" + k, TX[k], 0.5) for k in ("ore", "ore_wet", "ore_grey", "wet")}
    rime_m = tex_mat("T_rime", TX["rime"], 0.5, alpha=True); ice_m = tex_mat("T_ice", TX["ice"], 0.5, rough=0.1, clear=0.5)
    for L, y in FC0.ROW.items():
        # frozen slot
        FC0.ore(FC0.FX, y, "ore_grey" if L == "C" else "ore_cu", rng, L + "f")
        put(bpy.data.objects["OreBed_" + L + "f"], M["ore_grey" if L == "C" else "ore"])
        bpy.data.objects["Ore_" + L + "f"].hide_render = True                 # the texture carries the nuggets now
        if L == "A":
            FC0.look_A(FC0.FX, y, rng); put(bpy.data.objects["Ice_A"], ice_m); bpy.data.objects["IceCracks"].hide_render = True
        elif L == "B":
            dec = R.obj("RimeDecal", [blob_poly(FC0.FX, y, 3.5, 1.9, 0.06, rng)], "rime"); put(dec, rime_m)
            R.obj("Rime_B", FC0.rime(FC0.FX, y, rng, 90, (2.5, 1.0), 0.24), "rime")
        else:
            FC0.look_C(FC0.FX, y, rng); bpy.data.objects["FrostGround_C"].hide_render = True
        # thawed slot
        FC0.ore(FC0.TX, y, "ore_cu", rng, L + "t")
        put(bpy.data.objects["OreBed_" + L + "t"], M["ore_wet"]); bpy.data.objects["Ore_" + L + "t"].hide_render = True
        FC0.wet_ring(FC0.TX, y, rng, L); bpy.data.objects.remove(bpy.data.objects["Wet_" + L])
        put(R.obj("Wet_" + L, [blob_poly(FC0.TX, y, 3.7, 1.9, 0.008, rng)], "wet"), M["wet"])
    P.driver(0.0, 0.0)
    SF.nodeify()
    sc.render.resolution_x, sc.render.resolution_y = 640, 360
    for L, y in FC0.ROW.items():
        for st, x in (("frozen", FC0.FX), ("thawed", FC0.TX)):
            sc.camera = SF.FC.iso_cam("C_%s_%s" % (L, st), (x, y, 0.1), 9.0, yaw=20)
            sc.render.filepath = os.path.join(RD, "crust_%s_%s_tex_%s.png" % (L, st, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    c = SF.FC.iso_cam("C_all", (0, 0, 0.1), 60); sc.camera = c
    sc.render.filepath = os.path.join(RD, "crust_all_game_tex_%s.png" % VER); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FC0.OUT, "PH_FrostCrust_tex_%s.blend" % VER))
