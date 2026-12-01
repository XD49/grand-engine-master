# Style calibration "how real is our PS2?" (work list #19). Art Director, 2026-12-01.
# One subject (a bore tower + two Siphons, cold dusk) rendered at true PS2 resolution (500 x 282, sharp pixels)
# with the SAME models and light, only the textures change. All textures are 128 px tiles, point-filtered, box-projected:
#   128 px/m on the tower and creatures (stage 2), 64 px/m on the ground (stage 1).
#   A = photo-real: fine grit, cracks, pits, strong normal map (the "too real" end)
#   B = realistic but simplified, slightly painted: broad value shapes, few tones, soft normal (the sweet spot?)
#   C = painted and stylised: 3-4 flat tones, brush-stroke direction, no normal map
# Run: blender -b --factory-startup --python tools/blender/make_style_calib.py -- render
#      blender -b --factory-startup --python tools/blender/make_style_calib.py -- cards   (after the Meshy concept frames)
# Output: ArtSource/Concept/T19_Calib/ (renders, textures, .blend) and reports/board/img/Art - PS2 calib *.png
# Never overwrites: existing files are skipped.
import bpy, math, os, sys, random, zlib
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_creatures_s0 as Cr
import make_firstlook as FL
R = V.R

OUT = os.path.join(V.ROOT, "ArtSource", "Concept", "T19_Calib")
VER = "v02"                                          # v01: B/C read as camo blobs, dots blown out
TEX = os.path.join(OUT, "tex", VER)
IMG = os.path.join(V.ROOT, "reports", "board", "img")
os.makedirs(TEX, exist_ok=True)
PW, PH = 500, 282                                    # PS2-like internal picture
N = 128                                              # tile size
LEVELS = ("A", "B", "C")
KIND = dict(stone="stone", rock="stone", frost="ground", steel="metal", steel_lo="metal", liner="metal",
            scrap="metal", Hide="hide", HideDark="hide")
DENS = dict(frost=64)                                 # px per metre; default 128

def srgb(c):
    c = max(0.0, min(1.0, c))
    return 12.92 * c if c < 0.0031308 else 1.055 * c ** (1 / 2.4) - 0.055

# ---------- tileable noise ----------
def band(rng, f, w=0.5):
    """periodic band-limited noise, about f features per tile, std 1"""
    k = np.fft.fftfreq(N) * N
    r = np.sqrt(k[:, None] ** 2 + k[None, :] ** 2)
    filt = np.exp(-((r - f) / max(1.0, f * w)) ** 2)
    a = np.real(np.fft.ifft2(np.fft.fft2(rng.standard_normal((N, N))) * filt))
    return (a - a.mean()) / (a.std() + 1e-6)

def fbm(rng, f0, octs, g=0.55):
    a = sum(band(rng, f0 * 2 ** i) * g ** i for i in range(octs))
    return a / a.std()

def streak(rng, f, ang):
    """directional noise: brush strokes running at angle ang"""
    k = np.fft.fftfreq(N) * N
    kx, ky = np.meshgrid(k, k)
    u = kx * math.cos(ang) + ky * math.sin(ang); v = -kx * math.sin(ang) + ky * math.cos(ang)
    filt = np.exp(-(u / (f * 0.25)) ** 2 - (v / f) ** 2) * (np.sqrt(kx ** 2 + ky ** 2) > 0.5)
    a = np.real(np.fft.ifft2(np.fft.fft2(rng.standard_normal((N, N))) * filt))
    return (a - a.mean()) / (a.std() + 1e-6)

def tint(base, m, cool=0.06, warm=0.04):
    """value multiplier m (around 1) -> RGB, darks drift cool (blue), lights drift warm"""
    d = np.clip(m - 1.0, -1, 1)[..., None]
    c = np.array(base)[None, None, :] * m[..., None]
    shift = np.where(d < 0, np.array([-cool, -cool * 0.3, cool])[None, None, :] * -d,
                     np.array([warm, warm * 0.4, -warm])[None, None, :] * d)
    return np.clip(c + shift, 0, 1)

def make_set(lvl, key, base):
    """returns (albedo HxWx3 sRGB, height or None, roughness)"""
    kind = KIND[key]; rng = np.random.default_rng(zlib.crc32((lvl + key).encode()))
    if lvl == "A":                                   # photo-real: many octaves, grit, cracks, pits, grime
        h = fbm(rng, 3, 5, 0.62)
        m = 1 + 0.16 * h + 0.10 * band(rng, 40, 0.8)
        if kind == "stone":
            cr = np.abs(band(rng, 5, 0.6)) < 0.07; m = m - 0.35 * cr; h = h - 2.5 * cr
            m = m - 0.12 * np.clip(band(rng, 2) - 0.6, 0, None)
        if kind == "metal":
            pits = rng.random((N, N)) < 0.015; m = m - 0.3 * pits; h = h - 2 * pits
            m = m + 0.07 * streak(rng, 30, 1.57)
        if kind == "hide":
            m = m + 0.14 * (band(rng, 14, 0.3) > 1.0)
        if kind == "ground":
            m = m + 0.10 * band(rng, 50, 0.9) - 0.2 * (rng.random((N, N)) < 0.02)
        rough = 0.55 + 0.25 * band(rng, 8) * 0.5
        return tint(base, m, 0.02, 0.02), h * 1.0, np.clip(rough, 0.2, 1)
    if lvl == "B":                                   # simplified realism: 2 octaves, ~6 tones, soft edges
        h = fbm(rng, 4, 2)
        m = 1 + 0.07 * h
        if kind == "stone": m = m + 0.06 * fbm(rng, 6, 1)
        if kind == "metal": m = m + 0.05 * streak(rng, 6, 1.57)
        if kind == "hide": m = m + 0.08 * (band(rng, 6, 0.3) > 0.8)
        m = np.round((m - 1) * 24) / 24 + 1           # posterise to a few painted tones
        return tint(base, m, 0.07, 0.05), h * 0.35, np.full((N, N), 0.7)
    # C: painted, stylised: 3-4 flat tones, brush direction, top-light bias baked in, no normal
    ang = {"stone": 0.0, "metal": 1.57, "hide": 0.8, "ground": 0.3}[kind]
    s = 0.4 * fbm(rng, 3, 1) + 0.8 * streak(rng, 6, ang)
    m = 1 + 0.07 * np.select([s < -1.1, s < 0.9], [-1.0, 0.0], 1.0)     # mostly one flat tone, sparse strokes
    return tint(base, m, 0.12, 0.08), None, np.full((N, N), 0.85)

def normal_from(h, strength):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 0.5 * strength
    dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 0.5 * strength
    n = np.dstack([-dx, dy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    return n * 0.5 + 0.5

def save_tex(a, name, colour=True):
    p = os.path.join(TEX, name + ".png")
    if not os.path.exists(p):
        rgba = np.dstack([a, np.ones((N, N))]) if a.ndim == 3 else np.dstack([a, a, a, np.ones((N, N))])
        V.write(np.clip(rgba, 0, 1).astype(np.float32), p)
    im = bpy.data.images.load(p, check_existing=True)
    if not colour: im.colorspace_settings.name = "Non-Color"
    return im

def tex_node(nt, im, scale, loc):
    tc = nt.nodes.new("ShaderNodeTexCoord"); mp = nt.nodes.new("ShaderNodeMapping")
    mp.inputs["Scale"].default_value = (scale, scale, scale)
    nt.links.new(tc.outputs["Object"], mp.inputs["Vector"])
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Closest"
    t.projection = "BOX"; t.projection_blend = 0.0
    nt.links.new(mp.outputs[0], t.inputs["Vector"])
    return t

def texture_scene(lvl):
    for m in list(bpy.data.materials):
        key = m.name[5:] if m.name.startswith("M_PH_") else m.name[2:]
        if key not in KIND: continue
        base = [srgb(c) for c in m.diffuse_color[:3]]
        alb, h, rough = make_set(lvl, key, base)
        stem = "%s_%s" % (lvl, key)
        ia = save_tex(alb, stem + "_albedo"); ir = save_tex(rough, stem + "_rough", False)
        sc = DENS.get(key, 128) / N                 # tile metres = N / density
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
        nt.links.new(b.outputs[0], out.inputs[0])
        nt.links.new(tex_node(nt, ia, sc, 0).outputs["Color"], b.inputs["Base Color"])
        nt.links.new(tex_node(nt, ir, sc, 0).outputs["Color"], b.inputs["Roughness"])
        if h is not None:
            inm = save_tex(normal_from(h, 1.0), stem + "_normal", False)
            nm = nt.nodes.new("ShaderNodeNormalMap"); nm.inputs["Strength"].default_value = 1.6 if lvl == "A" else 0.6
            nt.links.new(tex_node(nt, inm, sc, 0).outputs["Color"], nm.inputs["Color"])
            nt.links.new(nm.outputs[0], b.inputs["Normal"])

# ---------- the subject ----------
def build():
    sc = V.reset(); Cr.MAT.clear(); random.seed(19)
    V.obj("Ground", [R.p_box((-300, -300, -0.1), (300, 600, 0))], "frost")
    FL.LIT[0] = True
    V.temple_A(0.0, 8.0, r=1.3, h=6.0, marks=True, throws=False)
    FL.LIT[0] = False
    FL.siphon(-1.3, 3.2, 200, s=1.2)
    FL.siphon(2.2, 4.6, 150, s=1.2)
    for (x, y, s) in ((-3.5, 6.0, 0.9), (3.6, 9.5, 1.3), (-2.0, 12.0, 0.6), (1.2, 2.0, 0.35), (5.5, 4.0, 0.7)):
        V.obj("Rock", [R.p_cyl((x, y, 0), (x, y, s * 0.8), s, 6, r2=s * 0.5)], "rock")
    for (x, y) in ((-14, 30), (12, 26), (-30, 48)):                         # far towers fading in the haze
        V.temple_A(x, y, r=1.3, h=6.0, marks=False, throws=False)
    random.seed(7); FL.smoke_wall(160.0, -300, 300, 8, 16)
    cam = R.cam("C_calib", (2.4, -3.2, 1.9), look=(0.0, 8.0, 3.4), lens=24); cam.data.clip_end = 2000
    sc.camera = cam
    FL.eevee_mats(); FL.cold_dusk(sc, ((-300, -20, -1), (300, 300, 80)), 0.004)
    for m in bpy.data.materials:                                             # dot rows glow orange, not white-hot
        if m.name == "M_dotlit": m.node_tree.nodes["Emission"].inputs[1].default_value = 1.6
    sc.render.resolution_x, sc.render.resolution_y = PW, PH
    sc.render.filter_size = 0.6                                              # little AA, like the console
    try: sc.eevee.taa_render_samples = 16
    except Exception: pass
    return sc

def render():
    for lvl in LEVELS:
        p = os.path.join(OUT, "T19_%s_ingame_%s.png" % (lvl, VER))
        sc = build(); texture_scene(lvl)
        if os.path.exists(p): print("EXISTS", p)
        else: sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
        bl = os.path.join(OUT, "T19_%s_scene_%s.blend" % (lvl, VER))
        if not os.path.exists(bl): V.save_blend(bl)
        # a 1000 px nearest copy as the Meshy reference
        ref = os.path.join(OUT, "T19_%s_ingame_x2_%s.png" % (lvl, VER))
        if not os.path.exists(ref): V.write(up(V.load(p), 2), ref)

# ---------- board pictures ----------
def up(a, k):
    return np.repeat(np.repeat(a, k, axis=0), k, axis=1)

def small(path, w, h):
    im = bpy.data.images.load(path, check_existing=False); im.scale(w, h)
    a = np.array(im.pixels[:], np.float32).reshape(h, w, 4)[::-1].copy(); bpy.data.images.remove(im)
    return a

def out(a, name):
    p = os.path.join(IMG, name)
    if os.path.exists(p): print("EXISTS", p)
    else: V.write(np.ascontiguousarray(a, np.float32), p)

def frame(a, col, t=6):
    a = a.copy(); c = np.array(col + (1.0,), np.float32)
    a[:t] = c; a[-t:] = c; a[:, :t] = c; a[:, -t:] = c
    return a

PICK = "B"
ORANGE = (1.0, 0.6, 0.25)
def cards():
    ing = {l: V.load(os.path.join(OUT, "T19_%s_ingame_%s.png" % (l, VER))) for l in LEVELS}
    con = {}
    for l in LEVELS + ("D",):
        p = os.path.join(OUT, "meshy_%s_v01" % l, "image_0.png")
        if os.path.exists(p): con[l] = small(p, PW, PH)                     # concept frame shown at PS2 resolution
    sw = ("stone", "steel", "Hide")
    for l in LEVELS:
        a = up(ing[l], 2)
        bar = np.zeros((272, 1000, 4), np.float32); bar[..., :3] = 0.08; bar[..., 3] = 1
        for i, k in enumerate(sw):                                            # 128 px tiles shown x2
            t = V.load(os.path.join(TEX, "%s_%s_albedo.png" % (l, k)))
            x = 116 + i * 262; bar[8:264, x:x + 256] = up(t, 2)
        g = np.concatenate([a, bar], 0)
        out(frame(g, ORANGE) if l == PICK else g, "Art - PS2 calib %s in-game.png" % l)
        if l in con:
            c = up(con[l], 2); out(frame(c, ORANGE) if l == PICK else c, "Art - PS2 calib %s concept.png" % l)
    if "D" in con: out(up(con["D"], 2), "Art - PS2 calib D concept.png")
    # overview: A, B, C in-game + D concept, each at 1:1 PS2 pixels
    tiles = [ing["A"], ing["B"], ing["C"], con.get("D", np.zeros_like(ing["A"]))]
    g = np.zeros((PH * 2, PW * 2, 4), np.float32); g[..., 3] = 1
    for i, t in enumerate(tiles):
        r, c = divmod(i, 2)
        t = frame(t, ORANGE, 4) if i == 1 else frame(t, (0.08, 0.08, 0.08), 2)
        g[r * PH:(r + 1) * PH, c * PW:(c + 1) * PW] = t
    out(g, "Art - PS2 calib compare.png")
    # zoom: the same patch (Siphon + tower base) at x4 so single texels show
    y0, x0, h, w = 182, 100, 94, 83                                        # front Siphon, lantern and steps
    z = np.zeros((h * 4, 1000, 4), np.float32); z[..., 3] = 1; z[..., :3] = 0.08
    for i, l in enumerate(LEVELS):
        z[:, i * 334:i * 334 + w * 4] = up(ing[l][y0:y0 + h, x0:x0 + w], 4)
    out(z, "Art - PS2 calib zoom ABC.png")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "render"
    render() if arg == "render" else cards()
