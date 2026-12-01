# PS2-method textures from real photos (work list #19, round 2). Art Director, 2026-12-01.
# The director: level B, but game textures must come from real photos, made the way PS2-era games made them,
# painting in the detail the model can't show, at low pixel resolution. The steps, per material:
#   1 photo:   a CC0 photo scan (ambientCG, ArtSource/_PhotoSource), the 1 m tile
#   2 grade:   pulled to our palette colour, contrast and colour compressed, rust and hue removed
#   3 bake:    the photo's AO multiplied in, plus light from above baked from the photo's normal map
#              (PS2 games had no normal maps: light and shadow were painted or baked into the texture)
#   4 paint:   detail the low-poly model can't show: stone courses and joints with lit top edges, steel seams
#              and rivets with edge wear, plated hide bands
#   5 reduce:  area-averaged to 128 px, then 16 colours (a 4-bit palette, like PS2 textures in the 8 KB cache)
# No normal map in the game material; point filtering; 128 px/m on the tower and creatures, 64 px/m on the ground.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_tex.py -- render   then   -- cards
# Output: ArtSource/Concept/T19_Calib/tex/v03/, T19_P_ingame_v03.png, reports/board/img/Art - PS2 calib v2 *.png
import bpy, math, os, sys, zlib
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_style_calib as S
V = S.V

VER = "v05"                                           # v04: seams crossed the door, snow too speckled, zoom half empty                                           # v03: the grade flattened the photo; seams and rivets too thin
TEX = os.path.join(S.OUT, "tex", VER)
os.makedirs(TEX, exist_ok=True)
SRC = os.path.join(V.ROOT, "ArtSource", "_PhotoSource", "ambientCG")
PHOTO = dict(stone="Concrete047A", rock="Rock064", frost="Snow015", steel="Metal063", steel_lo="Metal063",
             liner="Metal063", scrap="Metal063", Hide="Leather037", HideDark="Leather037")
PAINT = dict(stone="courses", steel="plates", Hide="bands", HideDark="bands")
NCOL = 16
CONTRAST = dict(stone=1.4, rock=1.0, frost=0.3, steel=1.3, steel_lo=1.2, liner=1.2, scrap=1.2, Hide=1.8, HideDark=1.8)
BIG = 1024

def jpg(set_id, kind):
    f = os.path.join(SRC, set_id, "%s_1K-JPG_%s.jpg" % (set_id, kind))
    if not os.path.exists(f):                                                  # some scans have no AO map
        return np.ones((BIG, BIG, 3), np.float32)
    a = V.load(os.path.join(SRC, set_id, "%s_1K-JPG_%s.jpg" % (set_id, kind)))
    return a[..., :3] if a.ndim == 3 else a

def lum(c):
    return c[..., 0] * 0.3 + c[..., 1] * 0.59 + c[..., 2] * 0.11

def grade(photo, base, k=0.65, keep=0.15):
    l = lum(photo); v = l / l.mean()
    v = 1 + (v - 1) * k
    g = np.array(base)[None, None, :] * v[..., None]
    hue = photo / (l[..., None] + 1e-4) * np.mean(base)                       # a trace of the photo's own colour
    return np.clip(g * (1 - keep) + hue * v[..., None] * keep, 0, 1)

def bake(c, ao, nrm):
    up = nrm[..., 1] * 2 - 1                                                  # GL normal: +G faces up the tile
    light = 1 + 0.30 * up
    return np.clip(c * (ao[..., None] ** 0.9) * light[..., None], 0, 1)

def paint(c, style, seed):
    rng = np.random.default_rng(seed)
    h, w = c.shape[:2]; y, x = np.mgrid[0:h, 0:w]
    m = np.ones((h, w))
    if style == "courses":                                                    # 2 courses of dressed blocks per metre
        ch = h // 2; row = y // ch; yy = y % ch
        xx = (x + (row % 2) * (w // 4)) % (w // 2)
        joint = (yy < 14) | (xx < 14)
        m = np.where(joint, 0.52, m)
        m = np.where((yy >= 10) & (yy < 22) & ~(xx < 10), 1.16, m)             # lit top edge of each block
        m = np.where((xx >= 10) & (xx < 18) & ~(yy < 10), 1.07, m)             # lit left edge
        m = np.where((yy > ch - 14), m * 0.86, m)                                # shade under the next joint
    elif style == "plates":                                                   # 1 m plates, rivet rows, worn edges
        seam = (x < 16) | (y < 16)
        m = np.where(seam, 0.68, m)
        m = np.where(((x >= 16) & (x < 30)) | ((y >= 16) & (y < 30)), 1.2, m)
        for cx in range(128, w, 256):
            for cy in (72,):
                d = np.hypot(x - cx, y - cy); m = np.where(d < 22, np.where(y < cy, 1.35, 0.7), m)
                d = np.hypot(y - cx, x - cy); m = np.where(d < 22, np.where(y < cx, 1.35, 0.7), m)
    elif style == "bands":                                                    # overlapping hide plates, 4 per metre
        bh = h // 4; yy = y % bh
        m = 1.12 - 0.35 * (yy / bh) ** 1.5                                     # each plate lit on top, shaded below
        m = np.where(yy < 7, 0.55, m)
    return np.clip(c * m[..., None], 0, 1)

def shrink(a, n=S.N):
    k = a.shape[0] // n
    return a.reshape(n, k, n, k, -1).mean(axis=(1, 3))

def sharpen(a, k=0.7):
    """after the downscale, like a PS2 artist's unsharp pass: keeps the photo's character at 128 px"""
    b = sum(np.roll(np.roll(a, dy, 0), dx, 1) for dy in (-1, 0, 1) for dx in (-1, 0, 1)) / 9
    return np.clip(a + k * (a - b), 0, 1)

def reduce16(a, seed):
    px = a.reshape(-1, 3); l = lum(px)
    cent = np.array([px[np.argsort(l)[int(i)]] for i in np.linspace(0, len(px) - 1, NCOL)])
    for _ in range(25):
        idx = np.argmin(((px[:, None, :] - cent[None]) ** 2).sum(-1), 1)
        for j in range(NCOL):
            s = idx == j
            if s.any(): cent[j] = px[s].mean(0)
    return cent[idx].reshape(a.shape)

def make(key, base):
    sid = PHOTO[key]; seed = zlib.crc32(key.encode())
    photo = jpg(sid, "Color"); ao = lum(jpg(sid, "AmbientOcclusion")); nrm = jpg(sid, "NormalGL")
    st = [photo]
    g = grade(photo, base, CONTRAST[key], 0.25); st.append(g)
    b = bake(g, ao, nrm); st.append(b)
    p = paint(b, PAINT[key], seed) if key in PAINT else b; st.append(p)
    f = reduce16(sharpen(shrink(p), 0.2 if key == "frost" else 0.7), seed); st.append(f)
    return [shrink(s) for s in st[:-1]] + [f]

def save(a, name):
    p = os.path.join(TEX, name + ".png")
    if not os.path.exists(p): V.write(np.dstack([a, np.ones(a.shape[:2])]).astype(np.float32), p)
    return p

def texture_scene():
    for m in list(bpy.data.materials):
        key = m.name[5:] if m.name.startswith("M_PH_") else m.name[2:]
        if key not in PHOTO: continue
        base = [S.srgb(c) for c in m.diffuse_color[:3]]
        steps = make(key, base)
        for i, s in enumerate(steps[:-1]): save(s, "P_%s_step%d" % (key, i + 1))
        im = bpy.data.images.load(save(steps[-1], "P_%s_albedo" % key), check_existing=True)
        sc = S.DENS.get(key, 128) / S.N
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
        b.inputs["Roughness"].default_value = 0.85
        try: b.inputs["Specular IOR Level"].default_value = 0.25
        except Exception: pass
        nt.links.new(b.outputs[0], out.inputs[0])
        nt.links.new(S.tex_node(nt, im, sc, 0).outputs["Color"], b.inputs["Base Color"])

def render():
    p = os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER)
    sc = S.build(); texture_scene()
    if os.path.exists(p): print("EXISTS", p)
    else: sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
    bl = os.path.join(S.OUT, "T19_P_scene_%s.blend" % VER)
    if not os.path.exists(bl): V.save_blend(bl)

def cards():
    P = V.load(os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER))
    B = V.load(os.path.join(S.OUT, "T19_B_ingame_v02.png"))
    con = S.small(os.path.join(S.OUT, "meshy_B_v01", "image_0.png"), S.PW, S.PH)
    S.out(S.frame(S.up(P, 2), S.ORANGE), "Art - PS2 calib v2 photo method in-game.png")
    # side by side at 1:1 PS2 pixels: old B (noise) | new (photo method) / B concept target | zoom
    g = np.zeros((S.PH * 2, S.PW * 2, 4), np.float32); g[..., 3] = 1
    y0, x0, h, w = 130, 110, 141, 250                                          # tower base, door, a Siphon: x2
    zoom = S.up(P[y0:y0 + h, x0:x0 + w], 2)[:S.PH, :S.PW]
    for i, t in enumerate((B, S.frame(P, S.ORANGE, 4), con, zoom)):
        r, c = divmod(i, 2); hh, ww = t.shape[:2]
        g[r * S.PH:r * S.PH + hh, c * S.PW:c * S.PW + ww] = t
    S.out(g, "Art - PS2 calib v2 compare.png")
    # how a texture is made: 5 steps for stone, steel and hide, 128 px tiles shown x1.5 -> use x1 + x2 final
    rows = []
    for key in ("stone", "steel", "Hide"):
        tiles = [V.load(os.path.join(TEX, "P_%s_step%d.png" % (key, i))) for i in (1, 2, 3, 4)]
        tiles.append(V.load(os.path.join(TEX, "P_%s_albedo.png" % key)))
        row = np.zeros((272, 1000, 4), np.float32); row[..., :3] = 0.08; row[..., 3] = 1
        for i, t in enumerate(tiles):                                         # steps x1.5 is not integer: show 4 steps x1, final x2
            if i < 4: row[72:200, 8 + i * 150:8 + i * 150 + 128] = t
            else: row[8:264, 690:946] = S.up(t, 2)
        rows.append(row)
    S.out(np.concatenate(rows, 0), "Art - PS2 calib v2 how a texture is made.png")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "render"
    render() if arg == "render" else cards()
