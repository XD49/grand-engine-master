# Board-card visuals (mockups, swatch sheets, before/after) for the Art Director's Approval Board cards.
# Art Director, 2026-12-01. Builds NEW presentation scenes only; never opens the director's relic files.
# Run: blender -b --factory-startup --python tools/blender/make_board_visuals.py -- <palette|culture|all>
# Output: ArtSource/Board/<Card>/*.png (1000 px wide) + PH_ scene blends (never overwritten)
import bpy, math, os, sys
import numpy as np
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R          # reuse mesh helpers (p_box, p_cyl, p_ring, cam); its main() is guarded

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Board")
VER = "v01"
W, H = 1000, 563
FONT = "C:/Windows/Fonts/bahnschrift.ttf"

PAL = dict(R.PAL)
PAL.update(haze="#3A3F46", gleaner="#6A2E28", eye="#F2F0E6", rock="#5F5A54", sand="#9E8F73",
           label_bg="#262A2F", top_blue="#73B3FF")

MATS = {}
def mat(key):
    """key = palette token or a '#RRGGBB' hex"""
    if key not in MATS:
        m = bpy.data.materials.new("M_" + key.strip("#"))
        m.diffuse_color = R.lin(PAL.get(key, key))
        m.roughness = 0.6
        MATS[key] = m
    return MATS[key]

def obj(name, parts, key, coll=None):
    V, F = [], []
    for v, f in parts:
        k = len(V); V += [tuple(p) for p in v]; F += [tuple(i + k for i in fc) for fc in f]
    me = bpy.data.meshes.new(name); me.from_pydata(V, [], F); me.update()
    me.materials.append(mat(key))
    ob = bpy.data.objects.new(name, me)
    (coll or bpy.context.scene.collection).objects.link(ob)
    return ob

def xf(part, M):
    v, f = part
    return [tuple(M @ Vector(p)) for p in v], f

def rbox(cx, cy, w, h, ang=0.0, z0=0.0, z1=0.08):
    """2D box in local XY (rotated by ang degrees), raised from z0 to z1"""
    v, f = R.p_box((-w / 2, -h / 2, z0), (w / 2, h / 2, z1))
    M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(ang), 4, "Z")
    return xf((v, f), M)

def disc(cx, cy, r, z0=0.0, z1=0.08, n=12):
    return R.p_cyl((cx, cy, z0), (cx, cy, z1), r, n)

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    MATS.clear()
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"
    sc.render.resolution_x, sc.render.resolution_y = W, H
    sc.render.resolution_percentage = 100
    sh = sc.display.shading
    sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_cavity = True; sh.cavity_type = "BOTH"
    sh.show_shadows = True; sh.show_object_outline = True
    sc.display.shadow_focus = 0.6
    sc.view_settings.view_transform = "Standard"
    sc.render.film_transparent = False
    sky("haze")
    return sc

def sky(key):
    w = bpy.data.worlds.get("W") or bpy.data.worlds.new("W")
    w.color = R.lin(PAL.get(key, key))[:3]; bpy.context.scene.world = w

def text(body, loc, size, key="bone", align="LEFT", parent=None, z=0.0):
    cu = bpy.data.curves.new("T", "FONT"); cu.body = body; cu.size = size; cu.align_x = align
    try:
        cu.font = bpy.data.fonts.load(FONT, check_existing=True)
    except Exception:
        pass
    cu.materials.append(mat(key))
    ob = bpy.data.objects.new("T_" + body[:12], cu); bpy.context.scene.collection.objects.link(ob)
    if parent: ob.parent = parent
    ob.location = (loc[0], loc[1], z)
    return ob

# ---------- labels parented to the camera, top-left ----------
def label(cam, lines, sc):
    fr = cam.data.view_frame(scene=sc)
    if cam.data.type == "ORTHO":
        d = 1.0; k = 1.0
    else:
        d = 0.5; k = d / -fr[0].z
    xs = [p.x * k for p in fr]; ys = [p.y * k for p in fr]
    left, right, top, bot = min(xs), max(xs), max(ys), min(ys)
    fh = top - bot
    made = []
    y = top - fh * 0.035
    for i, (s, key) in enumerate(lines):
        size = fh * (0.072 if i == 0 else 0.048)
        y -= size * 1.05
        t = text(s, (left + fh * 0.035, y), size, key, parent=cam, z=-d)
        made.append(t); y -= size * 0.35
    bpy.context.view_layer.update()
    wmax = max(t.dimensions.x for t in made)
    plate = obj("LabelPlate", [R.p_box((left, y - fh * 0.02, -d - 0.002), (left + wmax + fh * 0.07, top, -d - 0.001))],
                "label_bg")
    plate.parent = cam
    if bpy.context.scene.render.engine != "BLENDER_WORKBENCH":
        for key in ("bone", "label_bg"):
            if key in MATS: convert_mat(key, MATS[key])
    return made + [plate]

def shoot(cam, lines, path):
    sc = bpy.context.scene
    sc.camera = cam
    made = label(cam, lines, sc) if lines else []
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for o in made:
        bpy.data.objects.remove(o, do_unlink=True)
    print("WROTE", path)

def save_blend(path):
    if os.path.exists(path):
        print("EXISTS, not overwriting:", path)
    else:
        bpy.ops.wm.save_as_mainfile(filepath=path, copy=True)

# ---------- image compositing (numpy, sRGB bytes as floats) ----------
def load(path):
    im = bpy.data.images.load(path, check_existing=False)
    a = np.array(im.pixels[:], dtype=np.float32).reshape(im.size[1], im.size[0], 4)
    bpy.data.images.remove(im)
    return a[::-1]                                    # top row first

def write(a, path):
    h, w = a.shape[:2]
    im = bpy.data.images.new("out", w, h, alpha=True)
    im.pixels.foreach_set(np.ascontiguousarray(a[::-1]).ravel())
    im.filepath_raw = path; im.file_format = "PNG"; im.save()
    bpy.data.images.remove(im)
    print("WROTE", path)

def half(a):
    h, w = a.shape[0] // 2 * 2, a.shape[1] // 2 * 2
    a = a[:h, :w]
    return (a[0::2, 0::2] + a[1::2, 0::2] + a[0::2, 1::2] + a[1::2, 1::2]) / 4

def grid2x2(paths, out, gap=6):
    ims = [load(p) for p in paths]
    h, w = ims[0].shape[:2]
    g = np.ones((2 * h + gap, 2 * w + gap, 4), np.float32); g[..., :3] = 0.08
    for i, a in enumerate(ims):
        r, c = divmod(i, 2)
        g[r * (h + gap):r * (h + gap) + h, c * (w + gap):c * (w + gap) + w] = a
    write(half(g), out)

def stack(paths, out, gap=4):
    ims = [load(p) for p in paths]
    h, w = ims[0].shape[:2]
    g = np.ones((len(ims) * h + (len(ims) - 1) * gap, w, 4), np.float32); g[..., :3] = 0.08
    for i, a in enumerate(ims):
        g[i * (h + gap):i * (h + gap) + h] = a
    write(g, out)

# ---------- shared props ----------
def ground(key="dust"):
    obj("Ground", [R.p_box((-200, -200, -0.1), (200, 200, 0))], key)

def player(x, y):
    obj("Player", [R.p_cyl((x, y, 0), (x, y, 1.4), 0.27, 8), R.p_box((x - .13, y - .13, 1.45), (x + .13, y + .13, 1.75))],
        "player")

# =====================================================================
# PALETTE card
# =====================================================================
NOW = dict(sky="#14171A", gleaner="#3D2121", lever="#1F1F21")
LIFT = dict(sky="haze", gleaner="gleaner", lever="burnished")

def gleaner(x, y, z, s=1.0, ang=0.0, key="gleaner"):
    M = Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(ang), 4, "Z") @ Matrix.Scale(s, 4)
    parts = []
    body = R.p_cyl((0, -0.9, 0.9), (0, 0.9, 0.9), 0.55, 7, r2=0.35)          # tapered torso along y
    parts.append(xf(body, M))
    parts.append(xf(R.p_box((-.32, 0.85, 0.75), (.32, 1.5, 1.25)), M))       # head
    for sx, sy, ex, ey in ((-.3, -.6, -.75, -.9), (.3, -.6, .8, -1.0), (-.3, .5, -.85, .8), (.3, .5, .75, .95)):
        parts.append(xf(R.p_cyl((sx, sy, 0.8), (ex, ey, 0.0), 0.12, 5, r2=0.04), M))   # legs
    for i, (sy, hgt) in enumerate(((-.6, .7), (-.2, 1.0), (.2, .8), (.55, .55))):      # back spikes, lopsided
        parts.append(xf(R.p_cyl((0.08 * (i % 2), sy, 1.3), (0.25 * (i % 2) - 0.1, sy - 0.25, 1.3 + hgt), 0.18, 5, r2=0.0), M))
    o = [obj("Gleaner", parts, key)]
    o.append(obj("Eyes", [xf(R.p_box((-.25, 1.48, 1.05), (-.1, 1.53, 1.15)), M),
                          xf(R.p_box((.1, 1.48, 1.05), (.25, 1.53, 1.15)), M)], "eye"))
    return o

def palette_scene(v):
    sc = reset()
    sky(v["sky"])
    ground("dust")
    # relic arm chunk (steel), with one open bore showing the liner
    obj("RelicBlock", [R.p_box((-4, 5, 0), (4, 15, 5.5))], "steel")
    heads = []
    for i, y in enumerate((6.5, 9.0, 11.5, 14.0)):
        heads.append(R.p_box((-1.2, y - 1.0, 5.5), (1.2, y + 1.0, 6.4)))
    obj("Heads", heads, "steel_hi")
    obj("BoreRim", [R.p_ring((2.9, 7.0, 5.52), "z", 0.85, 0.65, 0.1, 16)], "steel_hi")
    obj("BoreLiner", [R.p_cyl((2.9, 7.0, 5.0), (2.9, 7.0, 5.56), 0.66, 16)], "#29292E")
    obj("Stack", [R.p_cyl((2.0, 13.0, 5.5), (2.0, 13.0, 11.0), 0.6, 10)], "blued")
    obj("Flame", [R.p_cyl((2.0, 13.0, 11.0), (2.0, 13.0, 13.6), 0.55, 8, r2=0.05)], "ember")
    obj("FlameCore", [R.p_cyl((2.0, 12.6, 11.0), (2.0, 12.6, 12.5), 0.3, 8, r2=0.02)], "heat")
    # lever box (code-made in the game: pedestal + gate, rail, knob, grip)
    lx, ly = 4.6, -0.6
    obj("LeverPedestal", [R.p_box((lx - .5, ly - .35, 0), (lx + .5, ly + .35, 1.0))], "steel")
    obj("LeverParts", [R.p_box((lx - .45, ly - .3, 1.0), (lx + .45, ly + .3, 1.08)),      # gate plate
                       R.p_box((lx - .42, ly - .02, 1.08), (lx + .42, ly + .02, 1.12)),   # gate slot rail
                       R.p_box((lx - .55, ly - .4, 0.9), (lx - .5, ly + .4, 1.15)),       # rail
                       R.p_box((lx + .5, ly - .4, 0.9), (lx + .55, ly + .4, 1.15)),
                       R.p_cyl((lx + .1, ly, 1.08), (lx - .05, ly - .1, 1.75), 0.04, 6),    # lever
                       R.p_cyl((lx - .07, ly - .12, 1.7), (lx - .07, ly - .12, 1.88), 0.09, 8),  # knob
                       R.p_cyl((lx - .35, ly + .2, 1.08), (lx - .35, ly + .2, 1.5), 0.05, 6),    # throttle grip
                       R.p_box((lx - .43, ly + .12, 1.5), (lx - .27, ly + .28, 1.62))], v["lever"])
    obj("Lamp", [R.p_cyl((lx + .35, ly + .2, 1.08), (lx + .35, ly + .2, 1.25), 0.07, 8)], "ember")
    # gleaners: one on the block top and one on a rock against the sky, two on the ground
    gleaner(2.6, 8.0, 5.5, 1.2, 205, v["gleaner"])
    gleaner(11.6, 19.6, 3.0, 1.1, 215, v["gleaner"])
    gleaner(-2.8, 1.5, 0, 1.0, 230, v["gleaner"])
    gleaner(7.0, 9.5, 0, 1.1, 190, v["gleaner"])
    player(3.9, 0.6)
    # some rocks for depth
    obj("Rocks", [R.p_cyl((x, y, 0), (x, y, h), r, 6, r2=r * .6) for x, y, h, r in
                  ((-14, 12, 2.2, 2.0), (12, 20, 3.0, 3.0), (-20, 30, 4.0, 4.0), (18, 4, 1.5, 1.4))], "rock")
    eevee(v["sky"])
    return R.cam("C_third", (8.2, -4.2, 1.9), look=(-0.5, 8, 3.6), vfov=55)

UNLIT = ("bone", "label_bg")
GLOW = ("ember", "heat", "eye", "top_blue")
def eevee(sky_key):
    """honest lighting for colour judgement: sun + neutral ambient; the sky colour is only what the camera sees"""
    sc = bpy.context.scene
    for eng in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try:
            sc.render.engine = eng; break
        except TypeError:
            continue
    try:
        sc.eevee.taa_render_samples = 32
    except Exception:
        pass
    sc.view_settings.view_transform = "Standard"; sc.view_settings.look = "None"
    w = sc.world; w.use_nodes = True; nt = w.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputWorld")
    lp = nt.nodes.new("ShaderNodeLightPath")
    amb = nt.nodes.new("ShaderNodeBackground"); amb.inputs[0].default_value = (0.42, 0.42, 0.44, 1); amb.inputs[1].default_value = 0.55
    vis = nt.nodes.new("ShaderNodeBackground"); vis.inputs[0].default_value = R.lin(PAL.get(sky_key, sky_key)); vis.inputs[1].default_value = 1.0
    mix = nt.nodes.new("ShaderNodeMixShader")
    nt.links.new(lp.outputs["Is Camera Ray"], mix.inputs[0])
    nt.links.new(amb.outputs[0], mix.inputs[1]); nt.links.new(vis.outputs[0], mix.inputs[2])
    nt.links.new(mix.outputs[0], out.inputs[0])
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.2; sun.color = (1.0, 0.93, 0.82); sun.angle = math.radians(3)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so)
    so.rotation_euler = (math.radians(52), 0, math.radians(-35))
    for key, m in MATS.items():
        convert_mat(key, m)

def convert_mat(key, m):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    col = R.lin(PAL.get(key, key))
    if key in UNLIT or key in GLOW:
        em = nt.nodes.new("ShaderNodeEmission"); em.inputs[0].default_value = col
        em.inputs[1].default_value = 1.0 if key in UNLIT else 2.5
        nt.links.new(em.outputs[0], out.inputs[0])
    else:
        b = nt.nodes.new("ShaderNodeBsdfPrincipled")
        b.inputs["Base Color"].default_value = col; b.inputs["Roughness"].default_value = 0.6
        b.inputs["Metallic"].default_value = 0.0
        nt.links.new(b.outputs[0], out.inputs[0])

def do_palette():
    d = os.path.join(OUT, "Palette"); os.makedirs(d, exist_ok=True)
    variants = [
        ("now", dict(NOW), [("NOW: today's colours", "bone"), ("Sky #14171A, gleaners #3D2121, lever box #1F1F21", "bone")]),
        ("some", dict(NOW, gleaner="gleaner", lever="burnished"),
         [("LIFT OBJECTS, KEEP THE DARK SKY", "bone"), ("Gleaners #6A2E28, lever box #A39784, sky stays #14171A", "bone")]),
        ("yes", dict(LIFT), [("LIFT ALL (recommended)", "bone"), ("Haze #3A3F46, gleaners #6A2E28, lever box #A39784", "bone")]),
    ]
    paths = []
    for tag, v, lines in variants:
        c = palette_scene(v)
        p = os.path.join(d, "palette_%s_%s.png" % (tag, VER)); shoot(c, lines, p); paths.append(p)
        save_blend(os.path.join(d, "PH_PaletteMock_%s_s0_%s.blend" % (tag, VER)))
    stack(paths, os.path.join(d, "palette_compare_%s.png" % VER))
    swatch_sheet(os.path.join(d, "palette_swatches_%s.png" % VER))

def swatch_sheet(path):
    sc = reset()
    sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
    sh = sc.display.shading
    sh.light = "FLAT"; sh.show_cavity = False; sh.show_shadows = False; sh.show_object_outline = False
    sky("haze")
    T = lambda s, x, y, size=0.17, key="bone", al="LEFT": text(s, (x, y), size, key, al)
    def chip(x, y, w, h, key, border=True):
        obj("Chip", [R.p_box((x, y - h, 0), (x + w, y, 0.01))], key)
        if border:
            b = 0.025
            obj("ChipBorder", [R.p_box((x - b, y - h - b, -0.01), (x + w + b, y + b, 0.0))], "#8E9199")
    T("(chips have a thin grey border so the haze chip shows on the haze page)", -4.8, 4.2, 0.12, "sand")
    T("Palette v0: nothing you look at is darker than #404040", -4.8, 4.5, 0.27)
    T("WHAT CHANGES", -4.8, 3.85, 0.2, "brass")
    T("now", -1.45, 3.85, 0.15, "bone"); T("after", 1.25, 3.85, 0.15, "bone")
    rows = [("Background / fog", "#14171A", "#3A3F46", "dusty haze"),
            ("Gleaner hide", "#3D2121", "#6A2E28", "dark rust red"),
            ("Lever box gate, rail, knob, grip", "#1F1F21", "#A39784", "burnished steel"),
            ("Relic steel", "#6B6E78", "#6B6E78", "no change"),
            ("Bore liner (a hole)", "#29292E", "#29292E", "no change, allowed")]
    y = 3.55
    for name, a, b, note in rows:
        T(name, -4.8, y - 0.38, 0.16)
        chip(-1.45, y, 1.0, 0.55, a); T(a, -0.38, y - 0.38, 0.13)
        T(">", 0.65, y - 0.4, 0.2, "brass")
        chip(1.25, y, 1.0, 0.55, b); T(b, 2.32, y - 0.3, 0.13); T(note, 2.32, y - 0.5, 0.12, "sand")
        y -= 0.72
    # value ruler
    T("VALUE RULER (0 = black, 1 = white)", -4.8, -0.15, 0.2, "brass")
    n = 20; x0, x1 = -4.8, 4.8; yr = -0.35
    for i in range(n):
        v = i / (n - 1); hx = "#%02X%02X%02X" % ((round(v * 255),) * 3)
        chip(x0 + (x1 - x0) * i / n, yr, (x1 - x0) / n, 0.45, hx, False)
    for v, s in ((0.16, "0.16 holes only"), (0.25, "0.25 floor #404040")):
        x = x0 + (x1 - x0) * v
        obj("Mark", [R.p_box((x - 0.02, yr - 0.6, 0.02), (x + 0.02, yr + 0.05, 0.03))], "ember")
        T(s, x, yr - 0.78 - (0.2 if v < 0.2 else 0), 0.13, "ember", "CENTER")
    # full palette
    T("FULL PALETTE", -4.8, -1.75, 0.2, "brass")
    toks = [("steel", "#6B6E78"), ("steel_hi", "#8E9199"), ("steel_lo", "#4C4F57"), ("blued", "#4E5A6E"),
            ("burnished", "#A39784"), ("dust", "#7A6C5A"), ("sand", "#9E8F73"), ("rock", "#5F5A54"),
            ("ember", "#FF7A26"), ("white_heat", "#FFD98A"), ("top_blue", "#73B3FF"), ("gleaner", "#6A2E28"),
            ("eye", "#F2F0E6"), ("brass", "#D8A24A"), ("bone", "#E6DDC8"), ("haze", "#3A3F46")]
    for i, (nm, hx) in enumerate(toks):
        r, c = divmod(i, 4)
        x = -4.8 + c * 2.45; yy = -2.0 - r * 0.75
        chip(x, yy, 0.9, 0.55, hx)
        T(nm, x + 1.0, yy - 0.22, 0.15); T(hx, x + 1.0, yy - 0.45, 0.12, "sand")
    c = R.cam("C_sheet", (0, 0, 10), look=(0, 0.0001, 0), ortho=10)
    sc.camera = c; sc.render.filepath = path
    bpy.ops.render.render(write_still=True); print("WROTE", path)

# =====================================================================
# CULTURE card
# =====================================================================
def m_surface(origin, yaw):
    """local XY plane of a wall face -> world. local x = along the wall, local y = up, local z = out of the wall"""
    return (Matrix.Translation(origin) @ Matrix.Rotation(math.radians(yaw), 4, "Z")
            @ Matrix(((1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1))))

# --- C symbols, built in local 2D (x right, y up, z out); return {key: [parts]} ---
def sym_dots(s=1.0):
    P = {"ember": [], "steel_lo": []}
    for i in range(4):
        x = (i - 1.5) * 0.55 * s
        P["ember"].append(disc(x, 0.12 * s, 0.17 * s, 0, 0.06))
        P["steel_lo"].append(rbox(x, -0.22 * s, 0.07 * s, 0.22 * s, 0, 0, 0.04))
    return P

def sym_ticks(R0=1.0, n=32, needle=True):
    P = {"steel_lo": [], "brass": []}
    for i in range(n):
        a = 90 - 360 * i / n; long_ = i % 4 == 0
        L = (0.28 if long_ else 0.15) * R0
        rr = R0 - L / 2
        P["steel_lo"].append(rbox(rr * math.cos(math.radians(a)), rr * math.sin(math.radians(a)),
                                  L, (0.07 if long_ else 0.04) * R0, a, 0, 0.05))
    if needle:
        P["brass"].append(rbox(0.3 * R0 * math.cos(math.radians(50)), 0.3 * R0 * math.sin(math.radians(50)),
                               0.7 * R0, 0.06 * R0, 50, 0.02, 0.09))
        P["brass"].append(disc(0, 0, 0.1 * R0, 0.02, 0.1))
    return P

def sym_glyph(s=1.0):
    """four-stroke glyph, read CLOCKWISE like the crank (GM 2026-12-02): intake top left (down chevron), squeeze top right (two bars),
    fire/power bottom right (ember disc), breathe bottom left (up chevron)"""
    P = {"steel_lo": [], "ember": []}
    q = 0.5 * s
    for cx, cy in ((-q, q), (q, q), (-q, -q), (q, -q)):                  # panel frames
        for (dx, dy, w, h) in ((0, .45 * s, .9 * s, .06 * s), (0, -.45 * s, .9 * s, .06 * s),
                               (.45 * s, 0, .06 * s, .9 * s), (-.45 * s, 0, .06 * s, .9 * s)):
            P["steel_lo"].append(rbox(cx + dx, cy + dy, w, h, 0, 0, 0.04))
    k = 0.16 * s
    P["steel_lo"] += [rbox(-q - k * .7, q + 0.05 * s, .38 * s, .08 * s, -40), rbox(-q + k * .7, q + 0.05 * s, .38 * s, .08 * s, 40)]
    P["steel_lo"] += [rbox(q, q + .12 * s, .5 * s, .08 * s), rbox(q, q - .12 * s, .5 * s, .08 * s)]
    P["ember"].append(disc(q, -q, .18 * s, 0, 0.06))
    P["steel_lo"] += [rbox(-q - k * .7, -q - 0.05 * s, .38 * s, .08 * s, 40), rbox(-q + k * .7, -q - 0.05 * s, .38 * s, .08 * s, -40)]
    return P

def sym_plus(s=1.0, key="steel_lo"):
    return {key: [rbox(0, 0, 1.0 * s, 0.3 * s, 0, 0, 0.06), rbox(0, 0, 0.3 * s, 1.0 * s, 0, 0, 0.06)]}

def place(P, M, name="Sym"):
    for key, parts in P.items():
        if parts:
            obj(name, [xf(p, M) for p in parts], key)

# --- A: bore temple ---
def temple_A(cx, cy, r=3.0, h=7.0, marks=False, throws=True):
    n = 12
    obj("Plinth", [R.p_cyl((cx, cy, 0), (cx, cy, 0.5), r + 1.4, n)], "stone")
    for a in (0, 90, 180, 270):                                         # plus-shaped steps to the doors
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
        obj("Step", [xf(R.p_box((r + 1.3, -1.2, 0), (r + 2.4, 1.2, 0.25)), M)], "stone")
    obj("Tower", [R.p_cyl((cx, cy, 0.5), (cx, cy, h), r, n)], "stone")
    obj("Grooves", [R.p_cyl((cx, cy, z), (cx, cy, z + 0.14), r + 0.04, n) for z in (h - 1.4, h - 1.0, h - 0.6)], "steel_lo")
    obj("Crown", [R.p_cyl((cx, cy, h), (cx, cy, h + 0.5), r + 0.2, n),
                  R.p_cyl((cx, cy, h + 0.5), (cx, cy, h + 1.2), r + 0.2, n, r2=r * 0.72),
                  R.p_cyl((cx, cy, h + 1.2), (cx, cy, h + 1.45), r * 0.72, n, r2=r * 0.55)], "steel")
    face = r * math.cos(math.pi / n)
    for a in (0, 90, 180, 270):
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
        obj("Door", [xf(R.p_box((face - 0.3, -0.75, 0.5), (face + 0.04, 0.75, 3.3)), M)], "liner")
        obj("DoorFrame", [xf(R.p_box((face - 0.1, -1.0, 0.5), (face + 0.18, -0.75, 3.55)), M),
                          xf(R.p_box((face - 0.1, 0.75, 0.5), (face + 0.18, 1.0, 3.55)), M),
                          xf(R.p_box((face - 0.1, -1.0, 3.3), (face + 0.18, 1.0, 3.6)), M)], "steel")
        if marks:
            Ms = m_surface(tuple(Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z") @
                                 Vector((face + 0.02, 0, 4.4))), a + 90)
            place(sym_dots(1.0), Ms)
    if marks:
        # tick ring round the tower (carved notches, every 4th long) + glyph panels between doors
        for i in range(48):
            a = 360 * i / 48
            M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
            L = 0.55 if i % 4 == 0 else 0.3
            obj("Tick", [xf(R.p_box((r - 0.02, -0.05, h - 2.0 - L), (r + 0.06, 0.05, h - 2.0)), M)], "steel_lo")
        for a in (45, 135, 225, 315):
            pos = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z") @ Vector((r * math.cos(math.radians(15)) + 0.02, 0, 2.3))
            place(sym_glyph(0.75), m_surface(tuple(pos), a + 90))
    if throws:                                                           # colonnade of crank throws
        for i in range(8):
            a = 360 * i / 8 + 22.5
            M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
            rr = r + 5.0
            obj("Throw", [xf(R.p_box((rr - 0.3, -1.1, 0), (rr + 0.3, -0.6, 3.6)), M),
                          xf(R.p_box((rr - 0.3, 0.6, 0), (rr + 0.3, 1.1, 3.6)), M),
                          xf(R.p_cyl((rr, -1.1, 3.0), (rr, 1.1, 3.0), 0.32, 8), M)], "steel")

def dead_relic(cx, cy, s=1.0):
    parts = []
    for a in (0, 90, 180, 270):
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
        parts.append(xf(R.p_box((2.2 * s, -1.3 * s, 0), (9 * s, 1.3 * s, 2.6 * s)), M))
    parts.append(R.p_cyl((cx, cy, 0), (cx, cy, 0.6), 2.2 * s, 16))
    obj("DeadRelic", parts, "steel")

# --- B: gear plaza + seal door ---
def plaza_B(cx, cy, marks=False):
    obj("Plaza", [R.p_cyl((cx, cy, 0), (cx, cy, 0.4), 10, 48)], "stone")
    teeth = []
    for i in range(40):
        a = 360 * i / 40
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z")
        teeth.append(xf(R.p_box((9.6, -0.38, 0), (10.9, 0.38, 0.7)), M))
    obj("Teeth", teeth, "steel")
    obj("Ring", [R.p_ring((cx, cy, 0.45), "z", 7.0, 6.4, 0.1, 40)], "steel_lo")
    obj("Hub", [R.p_cyl((cx, cy, 0.4), (cx, cy, 1.1), 2.2, 16)], "steel")
    spokes = []
    for i in range(6):
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(60 * i + 30), 4, "Z")
        spokes.append(xf(R.p_box((2.2, -0.35, 0.4), (6.4, 0.35, 0.75)), M))
    obj("Spokes", spokes, "steel_hi")
    # drum temple behind the plaza (+y), round seal door facing the plaza
    dy = cy + 15
    obj("Drum", [R.p_cyl((cx, dy, 0), (cx, dy, 6.5), 4.5, 24), R.p_cyl((cx, dy, 6.5), (cx, dy, 7.2), 4.8, 24)], "stone")
    face = dy - 4.5 * math.cos(math.pi / 24)
    Mdoor = m_surface((cx, face - 0.02, 2.5), 0)     # local z points -y (out of the wall towards the plaza)
    door = {"steel": [disc(0, 0, 1.7, 0, 0.3, 24)], "steel_hi": [disc(0, 0, 0.5, 0.3, 0.45, 12)], "steel_lo": []}
    for i in range(16):
        a = 360 * i / 16
        door["steel_hi"].append(rbox(2.15 * math.cos(math.radians(a)), 2.15 * math.sin(math.radians(a)), 0.6, 0.35, a, 0, 0.2))
    for i in range(4):
        a = 45 + 90 * i
        door["steel_lo"].append(rbox(1.05 * math.cos(math.radians(a)), 1.05 * math.sin(math.radians(a)), 0.9, 0.08, a, 0.3, 0.34))
    place(door, Mdoor, "SealDoor")
    obj("DoorSill", [R.p_box((cx - 2.6, face - 1.0, 0), (cx + 2.6, face + 0.3, 0.6))], "stone")
    if marks:
        place(sym_ticks(1.6, 32, needle=False), m_surface((cx, face - 0.34, 2.5), 0))
        place(sym_dots(1.3), m_surface((cx, face - 0.02, 5.4), 0))
        for x in (-3.0, 3.0):
            place(sym_glyph(0.7), m_surface((cx + x, face + 0.6 - 0.02, 3.0), 0))

# --- D: exhaust cathedral ---
def cathedral_D(cx, cy, marks=False):
    obj("Nave", [R.p_box((cx - 9, cy - 6.5, 0), (cx + 9, cy + 6.5, 6))], "stone")
    obj("NaveLip", [R.p_box((cx - 9.3, cy - 6.8, 6), (cx + 9.3, cy + 6.8, 6.5))], "steel")
    st, soot, bells, butt = [], [], [], []
    xs, ys = (-6, -2, 2, 6), (-4.5, -1.5, 1.5, 4.5)
    for ix, x in enumerate(xs):
        for iy, y in enumerate(ys):
            h = 27.5 - 2.5 * (abs(ix - 1.5) + abs(iy - 1.5))
            X, Y = cx + x, cy + y
            st.append(R.p_cyl((X, Y, 6.5), (X, Y, h - 2.5), 0.9, 10))
            soot.append(R.p_cyl((X, Y, h - 2.5), (X, Y, h), 0.95, 10))
            bells.append(R.p_cyl((X, Y, h), (X, Y, h + 1.4), 0.95, 10, r2=1.75))
            if ix in (0, 3) or iy in (0, 3):
                d = Vector((x, y, 0)).normalized()
                butt.append(R.p_cyl((X, Y, 13), (cx + x + d.x * 7, cy + y + d.y * 7, 0), 0.42, 8))
    obj("Stacks", st, "blued"); obj("Soot", soot, "steel_lo"); obj("Bells", bells, "blued"); obj("Buttress", butt, "steel")
    obj("Portal", [R.p_box((cx - 1.4, cy - 6.6, 0), (cx + 1.4, cy - 6.3, 4.2))], "liner")
    if marks:
        for x in (-6.0, -2.5, 2.5, 6.0):
            place(sym_dots(1.0), m_surface((cx + x, cy - 6.52, 4.6), 0))
        for i in range(36):
            L = 0.55 if i % 4 == 0 else 0.3
            x = cx - 8.75 + i * 0.5
            obj("Tick", [R.p_box((x - 0.05, cy - 6.88, 6.5 - L), (x + 0.05, cy - 6.78, 6.45))], "steel_lo")
        place(sym_glyph(1.0), m_surface((cx, cy - 6.52, 5.2), 0))

# --- C alone: a carved stele (marks on a plain surface) ---
def stele_C(cx, cy):
    obj("Stele", [R.p_box((cx - 4.5, cy - 0.6, 0), (cx + 4.5, cy + 0.6, 6.5))], "stone")
    obj("SteleCap", [R.p_box((cx - 4.8, cy - 0.8, 6.5), (cx + 4.8, cy + 0.8, 7.0))], "steel")
    f = cy - 0.62
    place(sym_plus(1.6), m_surface((cx, f, 5.4), 0))
    place(sym_dots(1.3), m_surface((cx, f, 3.6), 0))
    place(sym_ticks(1.25), m_surface((cx - 2.8, f, 2.1), 0))
    place(sym_glyph(1.1), m_surface((cx + 2.8, f, 2.1), 0))
    obj("SteleBase", [R.p_box((cx - 5.2, cy - 1.4, 0), (cx + 5.2, cy + 1.4, 0.35))], "stone")

def iso_cam(look, ortho):
    d = Vector((-0.55, -0.70, 0.62)).normalized() * 120
    return R.cam("C_iso", tuple(Vector(look) + d), look=look, ortho=ortho)

def do_culture():
    d = os.path.join(OUT, "Culture"); os.makedirs(d, exist_ok=True)
    P = lambda n: os.path.join(d, "culture_%s_%s.png" % (n, VER))
    B = lambda n: save_blend(os.path.join(d, "PH_Culture%s_s0_%s.blend" % (n, VER)))
    third = lambda: R.cam("C_third", (-6.5, -19, 3.2), look=(0, 0, 4.5), vfov=60)

    # A plain: temple close + ring of towers in the factory view
    reset(); ground(); temple_A(0, 0); player(-1.5, -7.5)
    shoot(third(), [("A  BORE TEMPLES", "bone"), ("Shrine: 6 m bore tower, piston-crown roof, ring grooves, crank-throw gates", "bone")], P("A_temple"))
    cA = P("A_temple"); B("A_Temple")
    reset(); ground(); dead_relic(0, 0, 0.8)
    for i in range(8):
        a = math.radians(45 * i + 22.5)
        temple_A(15 * math.cos(a), 15 * math.sin(a), 1.6, 4.5, throws=False)
    player(0, -10)
    shoot(iso_cam((0, 2, 0), 56), [("A  BORE TEMPLES: FACTORY VIEW", "bone"), ("A stone circle of 8 bore towers round a dead relic", "bone")], P("A_ring_iso"))
    B("A_Ring")

    # A + C: the recommended mix
    reset(); ground(); temple_A(0, 0, marks=True); player(-1.5, -7.5)
    shoot(third(), [("A + C  BORE TEMPLE WITH FIRING-ORDER SCRIPT", "bone"), ("Dot rows over the doors, a tick ring round the tower, four-stroke glyphs", "bone")], P("AC_temple"))
    shoot(R.cam("C_door", (1.8, -9.2, 2.4), look=(0, -3.0, 3.3), lens=24),
          [("A + C  DOOR CLOSE-UP", "bone"), ("4 dots light in firing order 1-3-4-2; ticks like a rev dial", "bone")], P("AC_door"))
    B("AC_Temple")

    # B: gear plaza (+C version for the bc option)
    reset(); ground(); plaza_B(0, 0); player(-1.5, -12)
    cB = R.cam("C_third", (-7, -24, 6.5), look=(0, 6, 2.5), vfov=60)
    shoot(cB, [("B  GEAR LITURGY", "bone"), ("20 m flywheel plaza with a toothed rim; round seal door", "bone")], P("B_plaza"))
    B("B_Plaza")
    reset(); ground(); plaza_B(0, 0, marks=True); player(-1.5, -12)
    shoot(iso_cam((0, 6, 0), 44), [("B + C  FACTORY VIEW", "bone"), ("The plaza reads as a giant gear from above", "bone")], P("BC_plaza_iso"))
    shoot(R.cam("C_door", (3.2, 1.5, 2.4), look=(0, 10.5, 4.3), lens=22),
          [("B + C  SEAL DOOR", "bone"), ("Turning round door, toothed halo, tick ring and dot row", "bone")], P("BC_door"))
    B("BC_Plaza")

    # C alone on a stele
    reset(); ground(); stele_C(0, 0); player(-2.0, -4.5)
    shoot(R.cam("C_third", (-3.5, -13, 2.6), look=(0, 0, 3.4), vfov=60),
          [("C  FIRING-ORDER SCRIPT", "bone"), ("Marks on any surface: plus, 1-3-4-2 dots, tick ring, four-stroke glyph", "bone")], P("C_stele"))
    B("C_Stele")

    # D (+C for the dc option)
    reset(); ground(); cathedral_D(0, 0); player(-1.5, -10.5)
    cD = R.cam("C_third", (-9, -30, 3.0), look=(0, 0, 11), vfov=60)
    shoot(cD, [("D  EXHAUST CATHEDRALS", "bone"), ("16 stacks in four rows, tallest 25 m; pipe buttresses", "bone")], P("D_cathedral"))
    B("D_Cathedral")
    reset(); ground(); cathedral_D(0, 0, marks=True); player(-1.5, -10.5)
    shoot(R.cam("C_third", (-9, -30, 3.0), look=(0, 0, 11), vfov=60),
          [("D + C  EXHAUST CATHEDRAL WITH SCRIPT", "bone"), ("Dot rows along the nave, tick band under the lip", "bone")], P("DC_cathedral"))
    shoot(iso_cam((0, 0, 10), 66), [("D + C  FACTORY VIEW", "bone"), ("Strong skyline, busy from above", "bone")], P("DC_iso"))
    B("DC_Cathedral")

    grid2x2([P("A_temple"), P("B_plaza"), P("C_stele"), P("D_cathedral")], P("compare"))
    symbol_sheet(P("symbols"))

def symbol_sheet(path):
    sc = reset()
    sc.render.resolution_x, sc.render.resolution_y = 1000, 625
    sh = sc.display.shading
    sh.light = "FLAT"; sh.show_cavity = False; sh.show_shadows = False; sh.show_object_outline = False
    sky("haze")
    I = Matrix.Identity(4)
    text("C  THE THREE CORE SYMBOLS, AND THE HUD", (-4.8, 2.65), 0.26, "bone")
    tiles = [(-3.6, "Plus: the relic, the holy sign"), (-1.2, "Dot row: lit in order 1-3-4-2"),
             (1.2, "Four strokes: intake, squeeze, fire, breathe"), (3.6, "HUD rev dial: the same ticks")]
    for x, cap in tiles:
        key = "bone" if x > 3 else "stone"
        obj("Tile", [R.p_box((x - 1.05, -1.05 + 0.3, -0.05), (x + 1.05, 1.05 + 0.3, 0))], key)
        words = cap.split(": ")
        text(words[0], (x, -1.15), 0.17, "brass", "CENTER")
        text(words[1], (x, -1.45), 0.12, "bone", "CENTER")
    place(sym_plus(1.4), Matrix.Translation((-3.6, 0.3, 0)))
    place(sym_dots(0.9), Matrix.Translation((-1.2, 0.3, 0)))
    for i, n in enumerate("1342"):
        pass
    for i in range(4):
        text(str(i + 1), (-1.2 + (i - 1.5) * 0.495, 0.75), 0.14, "sand", "CENTER", z=0.02)
    text("lights: 1 > 3 > 4 > 2", (-1.2, -0.3), 0.14, "ember", "CENTER", z=0.02)
    place(sym_glyph(0.95), Matrix.Translation((1.2, 0.3, 0)))
    obj("DialRim", [R.p_ring((3.6, 0.3, 0.02), "z", 0.98, 0.88, 0.04, 32)], "brass")
    place(sym_ticks(0.85), Matrix.Translation((3.6, 0.3, 0.02)))
    text("Carved in stone (left) = the same marks the player reads on the dial (right)", (0, -2.05), 0.15, "sand", "CENTER")
    c = R.cam("C_sheet", (0, 0, 10), look=(0, 0.0001, 0), ortho=10)
    sc.camera = c; sc.render.filepath = path
    bpy.ops.render.render(write_still=True); print("WROTE", path)

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    PAL.setdefault("liner", R.PAL["liner"])
    if arg in ("palette", "all"):
        do_palette()
    if arg in ("culture", "all"):
        do_culture()
