# Relic, director's concept rebuilt low poly (PS2 style): four V8s in a plus on a square platform.
# Pulley ends face the centre pit (beam), bellhousing + lever box at each outer end, 4 velocity
# stacks per bank, headers sweep out of both banks and run to the platform edge, where the pipe
# mouths are the ore/fuel inputs (dark) and the smelted-ore outputs (glowing).
# One engine gets a real section cut (cut faces, half bores, pistons inside).
# Textures: 128 px forged-steel sets made here with numpy (albedo/roughness/normal), nearest filter.
# Run: blender --background --factory-startup --python tools/blender/make_relic_v8.py
import bpy, math, os
import numpy as np
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "_RelicV8")
TEX = os.path.join(OUT, "tex")
os.makedirs(TEX, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
S = bpy.context.scene
RES = 128

# ============================ textures ============================
rng = np.random.default_rng(7)
def vnoise(f, seed):
    g = np.random.default_rng(seed).random((f, f))
    t = np.arange(RES) * f / RES; i0 = np.floor(t).astype(int); fr = t - i0; i1 = (i0 + 1) % f
    a = g[i0][:, i0]; b = g[i0][:, i1]; c = g[i1][:, i0]; d = g[i1][:, i1]
    fx = fr[None, :]; fy = fr[:, None]
    return (a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy
def fbm(base, octs, seed):
    out = np.zeros((RES, RES)); amp = 1; tot = 0
    for o in range(octs):
        out += vnoise(base * 2 ** o, seed + o) * amp; tot += amp; amp *= 0.5
    return out / tot
def voronoi(n, seed):
    p = np.random.default_rng(seed).random((n, 2)) * RES
    yy, xx = np.mgrid[0:RES, 0:RES]
    d = []
    for (px, py) in p:
        dx = np.abs(xx - px); dx = np.minimum(dx, RES - dx)
        dy = np.abs(yy - py); dy = np.minimum(dy, RES - dy)
        d.append(np.sqrt(dx * dx + dy * dy))
    d = np.sort(np.stack(d), axis=0)
    return d[0], d[1]
def normal_from(h, strength):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * strength
    dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * strength
    n = np.stack([-dx, -dy, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True)
    return n * 0.5 + 0.5
def c255(*c): return np.array(c) / 255.0

def recipe(name):
    """Returns albedo (RES,RES,3 sRGB 0-1), roughness (RES,RES), height (RES,RES)."""
    n1 = fbm(4, 4, 11); n2 = fbm(8, 3, 23); n3 = fbm(2, 3, 37)
    if name == "gunmetal":      # forge scale: blue-grey with darker flaking patches
        base = c255(98, 104, 114)
        flake = np.clip((n2 - 0.55) * 6, 0, 1)
        alb = base[None, None] * (0.8 + 0.4 * n1)[..., None]
        alb = alb * (1 - 0.35 * flake[..., None]) + c255(60, 66, 80)[None, None] * 0.0
        rough = 0.45 + 0.3 * flake + 0.1 * n1
        h = n1 * 0.6 + flake * 0.4
    elif name == "hammered":    # hand-hammered iron: dimples with bright rims
        f1, f2 = voronoi(26, 5)
        rim = np.clip(1 - (f2 - f1) / 4.0, 0, 1)
        dimple = np.clip(f1 / 14.0, 0, 1)
        base = c255(108, 103, 97)
        alb = base[None, None] * (0.78 + 0.25 * n2 + 0.3 * rim)[..., None]
        rough = 0.55 - 0.25 * rim + 0.1 * n1
        h = dimple + n2 * 0.2
    elif name == "blued":       # heat-blued steel: blue/purple patches, straw near edges of patches
        base = c255(78, 86, 104)
        band = np.sin(n3 * 14.0) * 0.5 + 0.5
        purple = c255(84, 70, 108); straw = c255(128, 112, 78)
        alb = base[None, None] * (1 - band[..., None] * 0.6) + purple[None, None] * band[..., None] * 0.6
        straw_m = np.clip((n1 - 0.62) * 5, 0, 1)[..., None]
        alb = alb * (1 - straw_m) + straw[None, None] * straw_m
        alb *= (0.85 + 0.3 * n2)[..., None]
        rough = 0.32 + 0.2 * n2
        h = n2 * 0.5
    else:                       # burnished: grey steel with drawn streaks and scratches
        streak = vnoise(64, 51)[:, :]  # rows vary fast
        streak = np.repeat(np.random.default_rng(3).random((RES, 1)), RES, 1) * 0.6 + streak * 0.4
        yy, xx = np.mgrid[0:RES, 0:RES]
        scratch = np.zeros((RES, RES))
        r = np.random.default_rng(9)
        for _ in range(26):
            x0, y0, a, L = r.random() * RES, r.random() * RES, r.random() * math.pi, 10 + r.random() * 40
            dist = np.abs((xx - x0) * math.sin(a) - (yy - y0) * math.cos(a))
            along = (xx - x0) * math.cos(a) + (yy - y0) * math.sin(a)
            scratch = np.maximum(scratch, ((dist < 0.7) & (np.abs(along) < L)).astype(float))
        base = c255(94, 95, 99)
        alb = base[None, None] * (0.8 + 0.25 * streak + 0.15 * n1)[..., None] + scratch[..., None] * 0.18
        rough = 0.4 + 0.2 * streak - 0.2 * scratch
        h = streak * 0.3 + n1 * 0.3 - scratch * 0.3
    return np.clip(alb, 0, 1), np.clip(rough, 0, 1), h

def save_img(name, rgb, noncolor=False):
    img = bpy.data.images.new(name, RES, RES, alpha=False)
    if noncolor: img.colorspace_settings.name = "Non-Color"
    rgba = np.concatenate([rgb, np.ones((RES, RES, 1))], -1).astype(np.float32)
    img.pixels.foreach_set(rgba.ravel())
    img.filepath_raw = os.path.join(TEX, name + ".png"); img.file_format = "PNG"; img.save()
    return img

TEXSETS = {}
for tname in ("gunmetal", "hammered", "blued", "burnished"):
    alb, rough, h = recipe(tname)
    TEXSETS[tname] = (save_img(f"{tname}_albedo", alb),
                      save_img(f"{tname}_rough", np.repeat(rough[..., None], 3, -1), True),
                      save_img(f"{tname}_normal", normal_from(h, 2.5), True))
# platform stone (one set, not part of the comparison)
n = fbm(4, 4, 99); sp = fbm(32, 1, 98)
stone = c255(74, 72, 70)[None, None] * (0.8 + 0.3 * n + 0.15 * (sp > 0.7))[..., None]
STONE = (save_img("stone_albedo", np.clip(stone, 0, 1)), save_img("stone_rough", np.full((RES, RES, 3), 0.85), True),
         save_img("stone_normal", normal_from(n, 1.5), True))

# ============================ materials ============================
def simple(name, col, metal=0.0, rough=0.5, emit=None, estr=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = estr
    return m

def textured(m, texset, tint=1.0, rough_mul=1.0, metal=0.7, scale=0.45):
    nt = m.node_tree; nt.nodes.clear(); L = nt.links
    out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
    L.new(b.outputs[0], out.inputs[0]); b.inputs["Metallic"].default_value = metal
    tc = nt.nodes.new("ShaderNodeTexCoord"); mp = nt.nodes.new("ShaderNodeMapping")
    mp.inputs["Scale"].default_value = (scale, scale, scale); L.new(tc.outputs["Object"], mp.inputs["Vector"])
    def img(i):
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = i; t.projection = "BOX"; t.projection_blend = 0.0
        t.interpolation = "Closest"; L.new(mp.outputs[0], t.inputs["Vector"]); return t
    a, r, nm = (img(i) for i in texset)
    mul = nt.nodes.new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"
    mul.inputs["Factor"].default_value = 1.0
    ca = [i for i in mul.inputs if i.type == "RGBA" and i.name == "A"][0]
    cb = [i for i in mul.inputs if i.type == "RGBA" and i.name == "B"][0]
    cb.default_value = (tint, tint, tint, 1); L.new(a.outputs[0], ca)
    L.new([o for o in mul.outputs if o.type == "RGBA"][0], b.inputs["Base Color"])
    rm = nt.nodes.new("ShaderNodeMath"); rm.operation = "MULTIPLY"; rm.inputs[1].default_value = rough_mul
    L.new(r.outputs[0], rm.inputs[0]); L.new(rm.outputs[0], b.inputs["Roughness"])
    nn = nt.nodes.new("ShaderNodeNormalMap"); nn.inputs["Strength"].default_value = 0.8
    L.new(nm.outputs[0], nn.inputs["Color"]); L.new(nn.outputs[0], b.inputs["Normal"])

CASE = simple("case", (0.2, 0.2, 0.2)); STEEL = simple("steel", (0.5, 0.5, 0.5))
PIPE = simple("pipe", (0.2, 0.2, 0.2)); PLAT = simple("platform", (0.2, 0.2, 0.2))
def set_texture(t):
    ts = TEXSETS[t]
    textured(CASE, ts); textured(PIPE, ts, tint=0.85); textured(STEEL, ts, tint=1.9, rough_mul=0.6, metal=0.85)
textured(PLAT, STONE, metal=0.0, scale=0.25)
TRIM = simple("trim", (0.42, 0.3, 0.14), 0.9, 0.45)
DARK = simple("dark", (0.02, 0.02, 0.022), 0.2, 0.8)
BORE = simple("bore", (0.55, 0.55, 0.56), 1.0, 0.25)
KNOB = simple("knob", (0.85, 0.3, 0.06), 0.1, 0.55)
# section faces: classic drawing hatch, bright raw-cut steel with dark diagonal lines
yy, xx = np.mgrid[0:RES, 0:RES]
hatch = (((xx + yy) % 16) < 3).astype(float)
hatch_rgb = c255(172, 168, 160)[None, None] * (1 - hatch[..., None] * 0.45)
HATCH = (save_img("section_hatch", hatch_rgb), save_img("section_rough", np.full((RES, RES, 3), 0.45), True),
         save_img("section_normal", np.full((RES, RES, 3), (0.5, 0.5, 1.0)), True))
CUTF = simple("cutface", (0.6, 0.6, 0.6)); textured(CUTF, HATCH, metal=0.3, scale=0.5)
HOT = simple("hot", (0.25, 0.04, 0.01), 0.5, 0.5, (1.0, 0.25, 0.04), 4.0)
MOLTEN = simple("molten", (1, 0.45, 0.1), 0, 0.6, (1.0, 0.42, 0.08), 8.0)
BANG = simple("bang", (1, 0.6, 0.25), 0, 1, (1.0, 0.55, 0.2), 10.0)
BELT = simple("belt", (0.03, 0.03, 0.03), 0, 0.9)
SUIT = simple("suit", (0.85, 0.42, 0.08), 0, 0.6)
VISOR = simple("visor", (0.05, 0.08, 0.1), 0.9, 0.15)
BEAM = simple("beam", (1, 0.85, 0.6), 0, 1, (1.0, 0.8, 0.5), 3.0)

# ============================ helpers (low poly, flat) ============================
CUR_PARENT = [None]
def own(o):
    if CUR_PARENT[0] is not None: o.parent = CUR_PARENT[0]
    return o
def box(name, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(m); return own(o)
def cyl(name, r, h, loc, m, rot=(0, 0, 0), v=10):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m); return own(o)
X_AXIS = (0, math.pi / 2, 0)
def rod(name, a, b, w, m):
    a, b = Vector(a), Vector(b); d = b - a
    o = box(name, (w, w * 0.7, d.length), (a + b) / 2, m)
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized()); return o
def empty(name, loc=(0, 0, 0), rot=(0, 0, 0)):
    bpy.ops.object.empty_add(location=loc, rotation=rot); o = bpy.context.object; o.name = name; return own(o)
def pipe(name, pts, r, m):
    cu = bpy.data.curves.new(name, "CURVE"); cu.dimensions = "3D"
    cu.bevel_depth = r; cu.bevel_resolution = 1; cu.use_fill_caps = True; cu.resolution_u = 3
    sp = cu.splines.new("BEZIER"); sp.bezier_points.add(len(pts) - 1)
    for bp, p in zip(sp.bezier_points, pts):
        bp.co = p; bp.handle_left_type = bp.handle_right_type = "AUTO"
    o = bpy.data.objects.new(name, cu); S.collection.objects.link(o); cu.materials.append(m); own(o)
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.convert(target="MESH"); return o

# ============================ one V8 (engine frame: crank along +x) ============================
CZ, THROW, ROD = 2.3, 0.5, 1.6
CYL_X = [1.6, 3.1, 4.6, 6.1]
A = math.sqrt(0.5)
R0, H = 4.5, 15.5                    # engine starts R0 from the centre; platform half size
PIN_DEG = [0, 90, 270, 180]

def build_engine(k, crank_deg):
    root = empty(f"Engine{k}", rot=(0, 0, k * math.pi / 2))
    CUR_PARENT[0] = root
    frame = empty(f"E{k}Frame", loc=(R0, 0, 0)); CUR_PARENT[0] = frame
    E = dict(static=[], moving={1: [], -1: [], 0: []}, pipes={1: [], -1: []}, frame=frame, bores={})
    st = E["static"].append
    st(box("OilPan", (7.0, 2.4, 0.8), (4.1, 0, 0.7), CASE))
    st(box("Crankcase", (7.0, 3.4, 1.8), (4.1, 0, 2.0), CASE))
    st(box("Valley", (6.6, 1.5, 1.0), (4.1, 0, 4.2), CASE))
    for r_ in range(5):
        st(box(f"ValleyRib{r_}", (0.18, 1.7, 1.1), (1.4 + r_ * 1.35, 0, 4.25), TRIM))
    st(box("FrontCover", (0.4, 3.6, 3.2), (0.4, 0, 2.9), CASE))
    st(cyl("Bell", 2.1, 1.0, (8.1, 0, CZ), CASE, rot=X_AXIS, v=12))
    st(cyl("BellFace", 1.6, 1.06, (8.1, 0, CZ), CASE, rot=X_AXIS, v=12))
    for b_ in range(12):
        a_ = b_ * math.pi / 6
        st(cyl(f"Bolt{b_}", 0.09, 1.12, (8.1, 1.85 * math.sin(a_), CZ + 1.85 * math.cos(a_)), TRIM, rot=X_AXIS, v=6))
    # pulleys and belt at the centre end
    pul = [((0.05, 0, CZ), 0.55), ((0.05, 1.7, 4.3), 0.42), ((0.05, -1.7, 4.3), 0.42), ((0.05, 0, 3.4), 0.3)]
    for i, (p, r_) in enumerate(pul):
        st(cyl(f"Pulley{i}", r_, 0.25, p, TRIM if i else CASE, rot=X_AXIS, v=10))
    loop = [pul[0], pul[1], pul[3], pul[2], pul[0]]
    for i in range(4):
        st(rod(f"Belt{i}", loop[i][0], loop[i + 1][0], 0.12, BELT))
    # banks
    for s in (1, -1):
        th = -s * math.pi / 4
        bank = empty(f"Bank{s}", loc=(0, 0, CZ), rot=(th, 0, 0)); CUR_PARENT[0] = bank
        blk = box("Block", (7.0, 1.9, 2.1), (4.1, 0, 1.95), CASE); st(blk)
        st(box("Head", (7.0, 2.1, 0.6), (4.1, 0, 3.3), CASE))
        st(box("Cover", (6.6, 1.5, 0.4), (4.1, 0, 3.8), CASE))
        st(box("CoverBand", (6.8, 1.6, 0.12), (4.1, 0, 3.62), TRIM))
        bores = [cyl(f"Bore{i}", 0.62, 2.6, (x, 0, 1.7), BORE, v=12) for i, x in enumerate(CYL_X)]
        for b_ in bores: b_.hide_render = True; b_.display_type = "WIRE"
        E["bores"][s] = (blk, bores)
        CUR_PARENT[0] = frame
        # stacks: vertical, on a plenum above each bank
        st(box("Plenum", (6.4, 1.3, 0.5), (4.1, s * 2.7, 5.0), CASE))
        for i, x in enumerate(CYL_X):
            st(cyl(f"Stack{i}", 0.33, 1.5, (x, s * 2.7, 5.95), PIPE, v=8))
            st(cyl(f"StackLip{i}", 0.42, 0.14, (x, s * 2.7, 6.7), TRIM, v=8))
    # crank, pistons, rods
    mv = E["moving"]
    mv[0].append(cyl("Crank", 0.24, 7.2, (4.1, 0, CZ), STEEL, rot=X_AXIS, v=8))
    for i, x in enumerate(CYL_X):
        ph = math.radians(crank_deg + PIN_DEG[i])
        pin = Vector((x, THROW * math.sin(ph), CZ + THROW * math.cos(ph)))
        mv[0].append(cyl(f"Pin{i}", 0.17, 0.7, pin, STEEL, rot=X_AXIS, v=8))
        for dx in (-0.36, 0.36):
            mv[0].append(rod(f"Cheek{i}{dx}", (x + dx, 0, CZ), (x + dx, pin.y * 1.25, CZ + (pin.z - CZ) * 1.25), 0.5, STEEL))
        for s in (1, -1):
            d = Vector((0, s * A, A)); py, pz = pin.y, pin.z - CZ
            proj = py * d.y + pz * d.z; perp = py * d.z - pz * d.y
            t = proj + math.sqrt(ROD ** 2 - perp ** 2)
            wp = Vector((x, 0, CZ)) + d * t
            mv[s].append(rod(f"Rod{i}{s}", pin, wp, 0.2, STEEL))
            pc = wp + d * 0.35
            pis = cyl(f"Piston{i}{s}", 0.58, 0.75, pc, STEEL, rot=(-s * math.pi / 4, 0, 0), v=12); mv[s].append(pis)
            for rr in range(2):
                mv[s].append(cyl(f"Ring{i}{s}{rr}", 0.595, 0.05, pc + d * (0.22 - rr * 0.12), DARK, rot=(-s * math.pi / 4, 0, 0), v=12))
            if t > 2.0:  # near the top: firing
                top = Vector((x, 0, CZ)) + d * 3.0
                mv[s].append(cyl(f"Bang{i}{s}", 0.5, max(0.1, (top - (pc + d * 0.38)).length), ((pc + d * 0.38) + top) / 2, BANG, rot=(-s * math.pi / 4, 0, 0), v=10))
    # headers: two pipes per cylinder out of the outer side of each bank
    for s in (1, -1):
        for i, x in enumerate(CYL_X):
            for kk, dx in enumerate((-0.28, 0.28)):
                px = x + dx
                lane = 3.3 + (3 - i) * 2.2 + (1 - kk) * 0.85
                port = (px, s * 2.37, 3.33)
                st(cyl(f"Port{i}{kk}{s}", 0.36, 0.5, (px, s * 2.2, 3.5), HOT, rot=(s * math.pi / 4, 0, 0), v=8))
                if s == 1:   # low run along the platform
                    pts = [port, (px, s * 3.1, 2.4), (px, s * 3.9, 0.7), (px + 0.2, s * (lane - 0.6), 0.6),
                           (px + 1.0, s * lane, 0.6), (H - R0, s * lane, 0.6)]
                else:        # high run that crosses over the neighbour's low run, dropping at the edge
                    pts = [port, (px, s * 3.1, 2.9), (px, s * (lane - 0.7), 2.4),
                           (px + 1.0, s * lane, 2.4), (H - R0 - 2.4, s * lane, 2.4), (H - R0 - 0.8, s * lane, 0.7), (H - R0, s * lane, 0.6)]
                p = pipe(f"Header{i}{kk}{s}", pts, 0.3, PIPE); E["pipes"][s].append(p)
                st(cyl(f"Mouth{i}{kk}{s}", 0.4, 0.2, (H - R0 - 0.08, s * lane, 0.6), TRIM, rot=X_AXIS, v=8))
                st(cyl(f"MouthIn{i}{kk}{s}", 0.26, 0.04, (H - R0 + 0.03, s * lane, 0.6), DARK if s == 1 else MOLTEN, rot=X_AXIS, v=8))
    # lever box at the outer end
    st(box("LeverBox", (0.9, 0.9, 0.9), (9.9, -2.0, 0.7), CASE))
    st(rod("Lever", (9.9, -2.0, 1.1), (10.1, -2.2, 2.1), 0.08, STEEL))
    st(box("LeverKnob", (0.2, 0.2, 0.2), (10.1, -2.2, 2.12), KNOB))
    CUR_PARENT[0] = None
    return E

# ============================ scene ============================
box("Ground", (300, 300, 0.2), (0, 0, -0.1), simple("ground", (0.09, 0.095, 0.1), 0, 0.95))
box("Platform", (2 * H + 0.6, 2 * H + 0.6, 0.3), (0, 0, 0.0), PLAT)
cyl("Pit", 2.6, 0.2, (0, 0, 0.12), HOT, v=12)
cyl("PitRim", 3.0, 0.15, (0, 0, 0.1), TRIM, v=12)
ENGINES = [build_engine(k, 20 + k * 35) for k in range(4)]
BEAMS = [cyl("Beam", 1.6, 90, (0, 0, 45), BEAM, v=12)]

# bores: hollow the blocks (always on)
for E in ENGINES:
    for s, (blk, bores) in E["bores"].items():
        for b_ in bores:
            md = blk.modifiers.new("bore", "BOOLEAN"); md.object = b_; md.operation = "DIFFERENCE"; md.material_mode = "TRANSFER"
# crank cavity in crankcase
for E in ENGINES:
    cc = [o for o in E["frame"].children if o.name.startswith("Crankcase")][0]
    CUR_PARENT[0] = E["frame"]; cav = cyl("Cavity", 1.15, 7.4, (4.1, 0, CZ), BORE, rot=X_AXIS, v=10); CUR_PARENT[0] = None
    cav.hide_render = True; cav.display_type = "WIRE"
    md = cc.modifiers.new("cav", "BOOLEAN"); md.object = cav; md.operation = "DIFFERENCE"; md.material_mode = "TRANSFER"

# section cut on engine 0: remove everything on the (0,-a,+a) side of the far bank's axis plane
E0 = ENGINES[0]
CUR_PARENT[0] = E0["frame"]
cutter = box("SectionCutter", (14, 60, 60), Vector((4.1, 0, CZ)) + Vector((0, -A, A)) * 30, CUTF, rot=(math.pi / 4, 0, 0))
CUR_PARENT[0] = None
cutter.hide_render = True; cutter.display_type = "WIRE"
CUT_TARGETS = E0["static"] + E0["pipes"][-1] + E0["pipes"][1]
CUT_TARGETS = [o for o in CUT_TARGETS if not o.name.startswith(("Lever", "LeverBox", "LeverKnob"))]
SECTION_MODS = []
for o in CUT_TARGETS:
    if o.type != "MESH": continue
    md = o.modifiers.new("section", "BOOLEAN"); md.object = cutter; md.operation = "DIFFERENCE"; md.material_mode = "TRANSFER"
    SECTION_MODS.append(md)
def section(on):
    for md in SECTION_MODS: md.show_render = on; md.show_viewport = on
    for o in E0["moving"][-1]: o.hide_render = on          # the removed bank's pistons and rods

def person(loc, yaw):
    x, y, z = loc; parts = [cyl("LegL", 0.11, 0.85, (x - 0.13, y, z + 0.43), SUIT, v=6), cyl("LegR", 0.11, 0.85, (x + 0.13, y, z + 0.43), SUIT, v=6),
        box("Torso", (0.5, 0.32, 0.7), (x, y, z + 1.2), SUIT), box("Pack", (0.45, 0.22, 0.5), (x, y + 0.26, z + 1.25), DARK),
        box("Head", (0.3, 0.3, 0.32), (x, y, z + 1.7), SUIT), box("Visor", (0.24, 0.05, 0.12), (x, y - 0.16, z + 1.72), VISOR)]
    root = empty("Engineer", loc=(0, 0, 0))
    for p in parts: p.parent = root
    root.rotation_euler = (0, 0, yaw); return root
# engineer at engine 0's outer end, facing out (world +x)
ENG = person((0, 0, 0), 0); ENG.location = (R0 + 9.3, -1.0, 0.15); ENG.rotation_euler = (0, 0, math.pi / 2)

# ============================ light, render ============================
w = bpy.data.worlds.new("World"); S.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.11, 0.12, 0.14, 1); bg.inputs[1].default_value = 1.0
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(50), 0, math.radians(-40))); sun = bpy.context.object
sun.data.energy = 3.2; sun.data.color = (1.0, 0.95, 0.88); sun.data.angle = math.radians(2)
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(60), 0, math.radians(140))); fill = bpy.context.object
fill.data.energy = 0.8; fill.data.color = (0.6, 0.7, 1.0)
bpy.ops.object.light_add(type="POINT", location=(0, 0, 4)); pit = bpy.context.object; pit.data.energy = 7000; pit.data.color = (1, 0.6, 0.3)

S.render.engine = "CYCLES"; S.cycles.samples = 48; S.cycles.use_denoising = True; S.cycles.filter_width = 0.6
try:
    prefs = bpy.context.preferences.addons["cycles"].preferences
    for t in ("OPTIX", "CUDA"):
        try:
            prefs.compute_device_type = t; prefs.get_devices()
            for d in prefs.devices: d.use = True
            S.cycles.device = "GPU"; break
        except Exception: pass
except Exception: pass
S.view_settings.view_transform = "Standard"

def camera(loc, target, lens=None, ortho=None):
    bpy.ops.object.camera_add(location=loc); c = bpy.context.object
    if ortho: c.data.type = "ORTHO"; c.data.ortho_scale = ortho
    else: c.data.lens = lens
    c.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); c.data.clip_end = 600; return c
CAM_OVER = camera((-30, -36, 26), (0, 0, 1.0), 33)
CAM_PLAN = camera((0, 0, 80), (0, 0.001, 0), ortho=2 * H + 2)
tgt = Vector((R0 + 4.1, 0.9, CZ + 1.2))
CAM_CUT = camera(tgt + Vector((0, -A, A)) * 17 + Vector((1.5, 0, 0)), tgt + Vector((0.6, 0, 0)), 30)
CAM_END = camera((R0 + 24, 0, 3.2), (R0 + 6, 0, 3.0), 30)

def shoot(name, cam, w_=854, h_=480):
    S.render.resolution_x, S.render.resolution_y = w_, h_
    S.camera = cam; S.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)

for t in ("gunmetal", "hammered", "blued", "burnished"):
    set_texture(t)
    section(False); [setattr(b, "hide_render", False) for b in BEAMS]; shoot(f"v8_{t}_overview", CAM_OVER)
    section(True); [setattr(b, "hide_render", True) for b in BEAMS]; shoot(f"v8_{t}_cut", CAM_CUT)
set_texture("gunmetal"); section(False)
shoot("v8_plan", CAM_PLAN, 720, 720)
shoot("v8_end", CAM_END)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GrandEngine_RelicV8.blend"))
print("RELIC V8 DONE")
