# #29 God Engine look and reveal: stage-0 grey boxes + fog shots. Art, 2026-12-01.
# Brief: reports/Mechanist - God Engine look and reveal v0.md section 5.
# Run:
#   blender -b --factory-startup --python tools/blender/make_godengine.py -- looks     (L1/L2/L3 flat silhouettes, alpha)
#   blender -b --factory-startup --python tools/blender/make_godengine.py -- horizon   (R1 x4, R3, lightning extra)
#   blender -b ArtSource/Relic/Options/Surround/PH_RelicOpt2_SurroundD_s0_v01.blend --python tools/blender/make_godengine.py -- home   (R2 x2)
#   blender -b ArtSource/Relic/Options/PH_RelicOpt2_FlywheelThrone_s0_v02.blend --python tools/blender/make_godengine.py -- ge   (Grand Engine side silhouette)
# Units are metres. God Engine at x100 the Grand Engine: about 3 km long, 700 m flywheel.
import bpy, math, os, sys, random
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Concept", "GodEngine")
RD = os.path.join(OUT, "renders")
VER = "v01"
os.makedirs(RD, exist_ok=True)

def lin(h): return R.lin(h)

# ---------------- fog shading (distance fog + a mist layer that lifts top-down) ----------------
FOG = {}
def fog_group():
    if "Fog" in bpy.data.node_groups: return bpy.data.node_groups["Fog"]
    g = bpy.data.node_groups.new("Fog", "ShaderNodeTree")
    g.interface.new_socket("Fac", in_out="OUTPUT", socket_type="NodeSocketFloat")
    g.interface.new_socket("Color", in_out="OUTPUT", socket_type="NodeSocketColor")
    N, L = g.nodes, g.links
    out = N.new("NodeGroupOutput")
    cam = N.new("ShaderNodeCameraData"); geo = N.new("ShaderNodeNewGeometry")
    sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sep.inputs[0])
    def val(name, v):
        n = N.new("ShaderNodeValue"); n.name = name; n.outputs[0].default_value = v; FOG[name] = n; return n.outputs[0]
    def m(op, a, b=None, clamp=False):
        n = N.new("ShaderNodeMath"); n.operation = op; n.use_clamp = clamp
        for i, s in enumerate((a, b)):
            if s is None: continue
            if isinstance(s, (int, float)): n.inputs[i].default_value = s
            else: L.new(s, n.inputs[i])
        return n.outputs[0]
    d = cam.outputs["View Distance"]; z = sep.outputs[2]
    k, H, ms, soft = val("k", 2e-4), val("H", 0.0), val("mist", 0.0), val("soft", 150.0)
    near = m("DIVIDE", d, 1500.0, clamp=True)
    hz = m("DIVIDE", m("SUBTRACT", H, z), soft); hz = m("MAXIMUM", m("MINIMUM", hz, 1.0), 0.0)
    tau = m("ADD", m("MULTIPLY", k, d), m("MULTIPLY", m("MULTIPLY", ms, hz), near))
    f = m("SUBTRACT", 1.0, m("EXPONENT", m("MULTIPLY", tau, -1.0)))
    L.new(f, out.inputs["Fac"])
    col = N.new("ShaderNodeRGB"); col.name = "fogcol"; FOG["fogcol"] = col
    L.new(col.outputs[0], out.inputs["Color"])
    return g

def fog_mat(name, hexcol, emit=None, estr=0.0, rough=0.85):
    if name in bpy.data.materials: m_ = bpy.data.materials[name]
    else: m_ = bpy.data.materials.new(name)
    m_.use_nodes = True; nt = m_.node_tree; nt.nodes.clear(); N, L = nt.nodes, nt.links
    out = N.new("ShaderNodeOutputMaterial")
    bs = N.new("ShaderNodeBsdfPrincipled"); bs.inputs["Base Color"].default_value = lin(hexcol); bs.inputs["Roughness"].default_value = rough
    if emit:
        bs.inputs["Emission Color"].default_value = lin(emit); bs.inputs["Emission Strength"].default_value = estr
    m_.diffuse_color = lin(hexcol)
    gi = N.new("ShaderNodeGroup"); gi.node_tree = fog_group()
    em = N.new("ShaderNodeEmission"); L.new(gi.outputs["Color"], em.inputs["Color"])
    mix = N.new("ShaderNodeMixShader"); L.new(gi.outputs["Fac"], mix.inputs[0])
    L.new(bs.outputs[0], mix.inputs[1]); L.new(em.outputs[0], mix.inputs[2]); L.new(mix.outputs[0], out.inputs[0])
    return m_

def set_fog(k, H=0.0, mist=0.0, col="#9C948F", soft=150.0):
    fog_group()
    FOG["k"].outputs[0].default_value = k; FOG["H"].outputs[0].default_value = H
    FOG["mist"].outputs[0].default_value = mist; FOG["soft"].outputs[0].default_value = soft
    FOG["fogcol"].outputs[0].default_value = lin(col)

# ---------------- sky ----------------
def sky(stops, noise=0.04, strength=1.0):
    """stops: list of (pos 0..1 on view z, hex)"""
    w = bpy.context.scene.world or bpy.data.worlds.new("W"); bpy.context.scene.world = w
    w.use_nodes = True; nt = w.node_tree; nt.nodes.clear(); N, L = nt.nodes, nt.links
    tc = N.new("ShaderNodeTexCoord"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(tc.outputs["Generated"], sep.inputs[0])
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 3.0; nz.inputs["Detail"].default_value = 6
    L.new(tc.outputs["Generated"], nz.inputs["Vector"])
    a = N.new("ShaderNodeMath"); a.operation = "SUBTRACT"; L.new(nz.outputs["Fac"], a.inputs[0]); a.inputs[1].default_value = 0.5
    b = N.new("ShaderNodeMath"); b.operation = "MULTIPLY"; L.new(a.outputs[0], b.inputs[0]); b.inputs[1].default_value = noise
    zz = N.new("ShaderNodeMath"); zz.operation = "MULTIPLY_ADD"; L.new(sep.outputs[2], zz.inputs[0])
    zz.inputs[1].default_value = 0.5; zz.inputs[2].default_value = 0.5           # view z -1..1 -> 0..1 (0.5 = horizon)
    c = N.new("ShaderNodeMath"); c.operation = "ADD"; L.new(zz.outputs[0], c.inputs[0]); L.new(b.outputs[0], c.inputs[1])
    ramp = N.new("ShaderNodeValToRGB"); L.new(c.outputs[0], ramp.inputs[0])
    el = ramp.color_ramp.elements
    while len(el) > 1: el.remove(el[-1])
    el[0].position = stops[0][0]; el[0].color = lin(stops[0][1])
    for p, h in stops[1:]:
        e = el.new(p); e.color = lin(h)
    bg = N.new("ShaderNodeBackground"); bg.inputs["Strength"].default_value = strength
    L.new(ramp.outputs[0], bg.inputs[0]); out = N.new("ShaderNodeOutputWorld"); L.new(bg.outputs[0], out.inputs[0])

# ---------------- shapes ----------------
def ob(name, parts, matname, coll=None):
    o = R.obj(name, parts, "steel", coll=coll)
    o.data.materials.clear(); o.data.materials.append(bpy.data.materials[matname]); return o

def dome(c, r, h, n=16, steps=4):
    """stacked frustums: a rough dome on top of point c"""
    parts, z = [], c[2]
    for i in range(steps):
        a0, a1 = math.pi / 2 * i / steps, math.pi / 2 * (i + 1) / steps
        r0, r1 = r * math.cos(a0), r * math.cos(a1) + 0.01
        z0, z1 = c[2] + h * math.sin(a0), c[2] + h * math.sin(a1)
        parts.append(R.p_cyl((c[0], c[1], z0), (c[0], c[1], z1), r0, n=n, r2=r1))
    return parts

def tower(x, y, r, h, n=16):
    return [R.p_cyl((x, y, -40), (x, y, h), r, n=n)] + dome((x, y, h), r * 1.05, r * 0.8, n=n) + \
           [R.p_ring((x, y, h * 0.92), "z", r * 1.12, r * 0.9, h * 0.03, n=n)]

def L1(x0=0, y0=0, mat="god"):
    """Standing Wheel: flywheel on edge (axis Y), cylinder bank ridge to +X, exhaust towers on top"""
    P = []
    cz, ro, ri, w = 300, 350, 290, 90
    P.append(R.p_ring((x0, y0, cz), "y", ro, ri, w, n=48))
    P.append(R.p_cyl((x0, y0 - 70, cz), (x0, y0 + 70, cz), 70, n=16))
    for i in range(8):
        t = 2 * math.pi * i / 8
        a = Vector((x0 + 60 * math.cos(t), y0, cz + 60 * math.sin(t))); b = Vector((x0 + 295 * math.cos(t), y0, cz + 295 * math.sin(t)))
        P.append(R.p_cyl(a, b, 22, n=6))
    P.append(R.p_cyl((x0 + 40, y0, cz), (x0 + 420, y0, cz), 190, n=20, r2=150))          # bell housing
    P.append(R.p_box((x0 + 380, y0 - 160, -40), (x0 + 2450, y0 + 160, 250)))               # crankcase ridge
    for i in range(8):
        x = x0 + 560 + 250 * i
        P.append(R.p_cyl((x, y0, 240), (x, y0, 500 + (i % 2) * 20), 95, n=16))
        P.append(R.p_box((x - 115, y0 - 120, 500 + (i % 2) * 20), (x + 115, y0 + 120, 545 + (i % 2) * 20)))
        if i % 2 == 0:
            P.append(R.p_cyl((x + 125, y0 + 60, 520), (x + 125, y0 + 60, 900 - 40 * (i // 2)), 28, n=10, r2=20))
    P.append(R.p_box((x0 + 2450, y0 - 120, -40), (x0 + 2620, y0 + 120, 180)))              # nose
    return ob("GodL1", P, mat)

def L2(x0=0, y0=0, mat="god"):
    """Crown: flat radial engine, bore temple on its hub"""
    P = [R.p_cyl((x0, y0, -40), (x0, y0, 230), 270, n=32)]
    for i in range(9):
        t = 2 * math.pi * (i + 0.25) / 9
        a = Vector((x0 + 240 * math.cos(t), y0 + 240 * math.sin(t), 115)); b = Vector((x0 + 950 * math.cos(t), y0 + 950 * math.sin(t), 115))
        P.append(R.p_cyl(a, b, 105, n=14))
        for j in range(5):                                                                  # cooling fins
            p = a + (b - a) * (0.45 + j * 0.1)
            q = (b - a).normalized()
            P.append(R.p_cyl(tuple(p - q * 8), tuple(p + q * 8), 135, n=14))
        P.append(R.p_cyl(tuple(b), tuple(b + (b - a).normalized() * 60), 120, n=14, r2=80))
    P += tower(x0, y0, 95, 620)
    for i in range(6):
        t = 2 * math.pi * i / 6
        P += tower(x0 + 190 * math.cos(t), y0 + 190 * math.sin(t), 32, 380, n=10)
    return ob("GodL2", P, mat)

def L3(x0=0, y0=0, mat="god"):
    """Buried God: row of cylinder heads breaking the ground, one arc of flywheel rim"""
    P = [R.p_ring((x0, y0, -170), "y", 380, 330, 100, n=64)]
    rnd = random.Random(3)
    for i in range(8):
        x = x0 + 520 + 250 * i; hgt = 90 + rnd.uniform(0, 90)
        P.append(R.p_box((x - 110, y0 - 130, -60), (x + 110, y0 + 130, hgt)))
        P.append(R.p_box((x - 70, y0 - 100, hgt), (x + 70, y0 + 100, hgt + 35)))
        P.append(R.p_cyl((x + 60, y0 + 40, hgt), (x + 60, y0 + 40, hgt + 70), 18, n=8))
    return ob("GodL3", P, mat)

def temples(x0=0, y0=0, mat="god"):
    P, rnd = [], random.Random(7)
    for x, y, r, h in [(0, 0, 90, 520), (-300, 150, 55, 360), (280, 120, 60, 400), (-560, -60, 40, 250), (560, -40, 45, 290), (120, 420, 35, 220)]:
        P += tower(x0 + x, y0 + y, r, h)
    for i in range(16):                                                                     # colonnade ring
        t = 2 * math.pi * i / 16
        P.append(R.p_cyl((x0 + 190 * math.cos(t), y0 + 190 * math.sin(t), -10), (x0 + 190 * math.cos(t), y0 + 190 * math.sin(t), 110), 9, n=6))
    P.append(R.p_ring((x0, y0, 115), "z", 205, 175, 14, n=32))
    return ob("Temples", P, mat)

def mounds(n, rmin, rmax, size, seed, mat, avoid=None):
    P, rnd = [], random.Random(seed)
    for i in range(n):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(rmin, rmax)
        x, y = r * math.cos(a), r * math.sin(a)
        if avoid and avoid(x, y): continue
        s = size * rnd.uniform(0.4, 1.3)
        P.append(R.p_cyl((x, y, -s * 0.3), (x, y, s * rnd.uniform(0.15, 0.35)), s, n=7, r2=s * 0.35))
    return ob("Mounds%d" % seed, P, mat)

def driver(x, y, mat):
    return ob("Driver", [R.p_box((x - 0.25, y - 0.15, 0), (x + 0.25, y + 0.15, 1.45)),
                         R.p_cyl((x, y, 1.45), (x, y, 1.8), 0.14, n=8)], mat)

def cam(name, loc, look, lens=None, ortho=None, vfov=None):
    c = R.cam(name, loc, look=look, lens=lens, ortho=ortho, vfov=vfov)
    c.data.clip_start, c.data.clip_end = 0.5, 80000     # R.cam clips at 400 m
    return c

def eevee():
    sc = bpy.context.scene
    for e in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try: sc.render.engine = e; break
        except TypeError: pass
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sc.view_settings.view_transform = "Standard"
    try: sc.eevee.taa_render_samples = 32
    except Exception: pass
    sc.render.film_transparent = False

def shot(name):
    bpy.context.scene.render.filepath = os.path.join(RD, "GE_%s_%s.png" % (name, VER))
    bpy.ops.render.render(write_still=True)

def sun(rot_deg, strength, hexcol, name="Sun"):
    if name in bpy.data.objects: s = bpy.data.objects[name]
    else:
        s = bpy.data.objects.new(name, bpy.data.lights.new(name, "SUN")); bpy.context.scene.collection.objects.link(s)
    s.data.energy = strength; s.data.color = lin(hexcol)[:3]; s.data.angle = math.radians(2)
    s.rotation_euler = [math.radians(a) for a in rot_deg]
    return s

# ---------------- modes ----------------
def mode_looks():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    fog_mat("god", "#3E3C42")
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "SINGLE"; sh.single_color = lin("#000000")[:3]
    sc.render.film_transparent = True
    objs = {"L1": L1(), "L2": L2(), "L3": L3(), "T": temples()}
    for o in objs.values(): o.hide_render = True
    # ortho side view, 3200 m wide frame (0.5 px per metre), ground line at z=0 -> 2/3 down the frame
    for k, o in objs.items():
        o.hide_render = False
        bb = [o.matrix_world @ Vector(c) for c in o.bound_box]
        cx = (min(v.x for v in bb) + max(v.x for v in bb)) / 2
        c = cam("C_" + k, (cx, -5000, 300), (cx, 0, 300), ortho=3200); sc.camera = c
        sc.render.filepath = os.path.join(RD, "GE_sil_%s_%s.png" % (k, VER)); bpy.ops.render.render(write_still=True)
        o.hide_render = True

def mode_ge():
    """Grand Engine side silhouette from the -Y side, 40 px per metre (ortho 40 m over 1600 px)"""
    sc = bpy.context.scene
    for o in bpy.data.objects:
        if o.name in ("Ground", "Beam", "PH_BeltScale", "PH_PlayerScale") or o.name.startswith("_cut"): o.hide_render = True
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "SINGLE"; sh.single_color = (0, 0, 0)
    sh.show_cavity = False; sh.show_shadows = False; sh.show_object_outline = False
    sc.render.film_transparent = True
    c = cam("C_geside", (0, -200, 7.5), (0, 0, 7.5), ortho=40); sc.camera = c
    sc.render.filepath = os.path.join(RD, "GE_sil_GrandEngine_%s.png" % VER); bpy.ops.render.render(write_still=True)

def mode_horizon():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    eevee()
    fog_mat("god", "#4A4850"); fog_mat("ground", "#7A6C5A"); fog_mat("rock", "#6E6862"); fog_mat("driver", "#2E2E34")
    fog_mat("lantern", "#FFB04A", emit="#FFB04A", estr=8)
    fog_mat("homewall", "#6B6E78")
    sc = bpy.context.scene
    ob("Ground", [R.p_box((-40000, -40000, -5), (40000, 40000, 0))], "ground")
    camp = Vector((-170, -11000, 2.2))
    god = L1(-1300, 0)                                       # wheel left, ridge to the right; centred in frame
    T = temples(0, 1000); T.hide_render = True
    mounds(90, 1500, 9500, 260, 1, "rock", avoid=lambda x, y: (y < -9800 and abs(x + 170) < 1200) or (abs(y) < 600 and -1700 < x < 1500))
    rx, ry = camp.x, camp.y
    ob("NearRocks", [R.p_cyl((rx + x, ry + y, -2), (rx + x, ry + y, h), r, n=7, r2=r * 0.4)
                     for x, y, r, h in [(2, 26, 5, 0.6), (-20, 60, 14, 2.5), (30, 80, 12, 2.0), (-6, 40, 4, 0.8)]], "rock")
    # Home edge marker: a lantern post beside the Driver (the Driver reads as tall as the god from here)
    ob("LanternPost", [R.p_box((rx - 4.1, ry + 30 - 0.1, 0), (rx - 3.9, ry + 30 + 0.1, 3.0))], "homewall")
    ob("Lantern", [R.p_box((rx - 4.25, ry + 30 - 0.15, 3.0), (rx - 3.75, ry + 30 + 0.15, 3.4))], "lantern")
    driver(rx + 1.5, ry + 26, "driver")
    c = cam("C_horizon", tuple(camp), (camp.x, 0, 300), vfov=14); sc.camera = c
    smoky = [(0.0, "#5A504A"), (0.49, "#948B82"), (0.505, "#9C948F"), (0.56, "#8E857C"), (0.7, "#7A7068"), (0.9, "#6B5A4A")]
    # R1: 0h -> side 1 -> side 3 -> Awakening
    sky(smoky, noise=0.05); sun((80, 0, 180), 1.2, "#D9A985")
    set_fog(2.6e-4, H=1100, mist=0.6, col="#968E86", soft=500); shot("R1_0_0h")
    set_fog(1.6e-4, H=560, mist=3.0, col="#968E86", soft=60); shot("R1_1_side1")
    set_fog(0.9e-4, H=230, mist=3.0, col="#9C948F", soft=60); shot("R1_2_side3")
    sky([(0.0, "#9A9283"), (0.49, "#C9CAC6"), (0.505, "#D2D3D0"), (0.56, "#B8C4D0"), (0.8, "#8AA2BE")], noise=0.02)
    sun((84, 0, 180), 3.0, "#F5EFE3")                       # low sun behind the god: rim, mostly silhouette
    set_fog(3.5e-5, H=40, mist=1.5, col="#B3B2AC", soft=60); shot("R1_3_awakening")
    # Art extra: lightning behind the god at 0 h night; for one frame the smoke is lit from behind
    sky([(0.0, "#343C52"), (0.49, "#5A6378"), (0.503, "#BFC9DA"), (0.53, "#9AA6BE"), (0.6, "#474A5C"), (0.8, "#343C52")], noise=0.08, strength=1.0)
    sun((80, 0, 180), 0.15, "#BFC9DA")
    set_fog(1.0e-4, H=150, mist=1.5, col="#3A4052"); shot("X_lightning")
    # R3: bore-temple towers on the horizon from Home (dusk)
    god.hide_render = True; T.hide_render = False
    T.location = (-170, -5000, 0)
    sky(smoky, noise=0.05); sun((82, 0, 200), 1.5, "#E08A5A")
    set_fog(1.4e-4, H=120, mist=2.0, col="#9C948F", soft=80); shot("R3_temples")
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GE_GodEngine_horizon_s0_%s.blend" % VER))

def mode_home():
    """runs on the Surround D blend: R2 frames"""
    sc = bpy.context.scene; eevee()
    pal = {k: R.PAL[k] for k in R.PAL}
    for m_ in list(bpy.data.materials):
        if m_.name.startswith("PH_"):
            key = m_.name[3:]
            h = pal.get(key, "#6B6E78")
            if key == "pit": fog_mat(m_.name, "#8A3A10", emit="#FF7A2E", estr=6)
            elif key in ("ember", "heat"): fog_mat(m_.name, h, emit=h, estr=3)
            else: fog_mat(m_.name, h)
    for n in ("Beam", "PH_BeltScale", "PH_PlayerScale"):
        if n in bpy.data.objects: bpy.data.objects[n].hide_render = True
    # extend the ground as a ring round the original 120 m tile (scaling it would cover the grate shafts)
    fog_mat("farground", R.PAL["dust"])
    E, G = 3000, 60
    ob("FarGround", [R.p_box((-E, -E, -0.2), (E, -G, 0)), R.p_box((-E, G, -0.2), (E, E, 0)),
                     R.p_box((-E, -G, -0.2), (-G, G, 0)), R.p_box((G, -G, -0.2), (E, G, 0))], "farground")
    # frame 1: 0 h dusk, cold ground, the Deep Grate glowing under Home
    sky([(0.0, "#474A5C"), (0.49, "#6A6670"), (0.505, "#A97B63"), (0.56, "#6A6670"), (0.8, "#48556E")], noise=0.03)
    sun((78, 0, 210), 0.6, "#E08A5A")
    set_fog(1.5e-3, col="#6A6670")
    for k, (x, y) in enumerate([(8, -8), (8, 8), (-8, 8), (-8, -8)]):      # glow light inside each shaft
        l = bpy.data.objects.new("ShaftLight%d" % k, bpy.data.lights.new("ShaftLight%d" % k, "POINT"))
        l.data.energy = 6000; l.data.color = lin("#FF7A2E")[:3]; l.data.shadow_soft_size = 3; l.location = (x, y, -3.5)
        sc.collection.objects.link(l)
    c1 = cam("C_grate", (-6, -24, 30), (2, -2, 0), lens=24); sc.camera = c1
    shot("R2_0_grate_glow")
    # frame 2: Awakening: the god's flywheel rim breaks the ground beside the base
    P = [R.p_ring((40, 260, -190), "y", 360, 315, 80, n=72)]
    rnd = random.Random(5)
    for i in range(46):                                          # broken ground along the rim
        t = rnd.uniform(-1, 1); x = 40 + t * 300; y = 260 + rnd.uniform(-70, 70)
        s = rnd.uniform(6, 22)
        P.append(R.p_cyl((x, y, -3), (x, y, s * rnd.uniform(0.3, 0.8)), s, n=6, r2=s * 0.3))
    fog_mat("godrim", "#5A5A62"); ob("GodRim", P, "godrim")
    fog_mat("crack", "#2A1C14", emit="#FF7A2E", estr=1.5)
    ob("Crack", [R.p_box((40 - 300, 220, -1), (40 + 300, 300, 0.15))], "crack")
    for k in range(4): bpy.data.objects["ShaftLight%d" % k].data.energy = 2500
    sky([(0.0, "#9A9283"), (0.49, "#C9CAC6"), (0.505, "#D2D3D0"), (0.56, "#B8C4D0"), (0.8, "#8AA2BE")], noise=0.02)
    sun((62, 0, 200), 3.0, "#F5EFE3")
    set_fog(6e-4, col="#B3B2AC")
    c2 = cam("C_rim", (-34, -60, 14), (20, 180, 70), lens=20); sc.camera = c2
    shot("R2_1_rim_awakening")
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GE_GodEngine_home_s0_%s.blend" % VER), copy=True)

# ======================= v02: GM final picks (section 7): ~40x, Ring / Cathedral / Sleeper, barrier =======================
def arc(c, r_out, r_in, w, a0, a1, n=40):
    """ring segment in the XZ plane (axis Y), angles in degrees, 0 = +X, 90 = up"""
    c = Vector(c); V, F = [], []
    for i in range(n + 1):
        t = math.radians(a0 + (a1 - a0) * i / n)
        for r in (r_out, r_in):
            for y in (-w / 2, w / 2):
                V.append(tuple(c + Vector((r * math.cos(t), y, r * math.sin(t)))))
    for i in range(n):
        b, q = 4 * i, 4 * (i + 1)
        F += [(b, b + 1, q + 1, q), (b + 2, q + 2, q + 3, b + 3), (b, q, q + 2, b + 2), (b + 1, b + 3, q + 3, q + 1)]
    F += [(0, 2, 3, 1), (4 * n, 4 * n + 1, 4 * n + 3, 4 * n + 2)]
    return V, F

def ring_god(x0=0, y0=0, mat="god"):
    """RING: one giant flywheel on edge, half sunk, rim broken: a moon arch (1.15 km across at the ground)"""
    cz, ro, ri, w = -120, 600, 520, 140
    P = [arc((x0, y0, cz), ro, ri, w, 10, 118), arc((x0, y0, cz), ro, ri, w, 131, 170)]   # gap = the break
    P.append(R.p_box((x0 - 470, y0 - 80, 420), (x0 - 330, y0 + 80, 470)))                 # broken chunk resting on the rim
    for t in (35, 62, 90, 145):                                                          # spoke stubs from the buried hub
        a = math.radians(t)
        P.append(R.p_cyl((x0, y0, cz), (x0 + 520 * math.cos(a), y0, cz + 520 * math.sin(a)), 30, n=6))
    P.append(R.p_cyl((x0, y0 - 90, cz), (x0, y0 + 90, cz), 150, n=20))
    for t in range(15, 170, 11):                                                         # rim teeth
        if 118 < t < 131: continue
        a = math.radians(t)
        p = Vector((x0 + ro * math.cos(a), y0, cz + ro * math.sin(a)))
        P.append(R.p_cyl(tuple(p), tuple(p + Vector((math.cos(a), 0, math.sin(a))) * 28), 24, n=6))
    return ob("GodRing", P, mat)

def cathedral(x0=0, y0=0, mat="god"):
    """CATHEDRAL: a row of colossal cylinders with stacks: a mountain range with a too-regular rhythm"""
    P = [R.p_box((x0 - 620, y0 - 120, -40), (x0 + 620, y0 + 120, 140))]
    for i in range(7):
        x = x0 - 510 + 170 * i; h = 430 + (40 if i in (2, 3, 4) else 0) + (30 if i == 3 else 0)
        P.append(R.p_cyl((x, y0, 120), (x, y0, h), 68, n=16))
        P.append(R.p_box((x - 80, y0 - 85, h), (x + 80, y0 + 85, h + 30)))
        P.append(R.p_cyl((x + 40, y0 + 30, h + 30), (x + 40, y0 + 30, h + 230 + (60 if i == 3 else 0)), 18, n=8, r2=12))
    P.append(R.p_cyl((x0 - 700, y0, 160), (x0 - 620, y0, 160), 150, n=20))
    return ob("GodCathedral", P, mat)

def sleeper(x0=0, y0=0, mat="god", rod=True):
    """SLEEPER: low crank-case ridge, one con-rod standing up like a fallen tower"""
    P = [R.p_cyl((x0 - 620, y0, -60), (x0 + 620, y0, -60), 260, n=18, r2=230)]
    for i in range(6):
        x = x0 - 500 + 200 * i
        P.append(R.p_cyl((x, y0 - 270, -60), (x, y0 + 270, -60), 230 + (i % 2) * 15, n=14))
    if rod:
        a = Vector((x0 + 260, y0 - 60, 120)); b = a + Vector((math.sin(math.radians(-18)) * 560, 0, math.cos(math.radians(18)) * 560))
        P.append(R.p_cyl(tuple(a), tuple(b), 40, n=8, r2=30))
        P.append(arc(tuple(b), 95, 45, 60, 0, 360, n=24))
    return ob("GodSleeper", P, mat)

def puff(c, mat):
    rnd = random.Random(11); P = []
    for i in range(9):
        r = rnd.uniform(40, 110); p = Vector(c) + Vector((rnd.uniform(-120, 120), rnd.uniform(-40, 40), rnd.uniform(0, 160)))
        P += dome(tuple(p - Vector((0, 0, r * 0.4))), r, r * 0.9, n=12, steps=3)
    return ob("DustPuff", P, mat)

def mode_v2():
    global VER
    VER = "v02"
    bpy.ops.wm.read_factory_settings(use_empty=True)
    eevee()
    fog_mat("god", "#4A4850"); fog_mat("ground", "#7A6C5A"); fog_mat("plateau", "#6E6862"); fog_mat("rock", "#6E6862")
    fog_mat("ice", "#D6DEE2", rough=0.8); fog_mat("cliff", "#5E5853"); fog_mat("driver", "#2E2E34")
    fog_mat("puff", "#B8B0A6"); fog_mat("homewall", "#6B6E78"); fog_mat("lantern", "#FFB04A", emit="#FFB04A", estr=8)
    sc = bpy.context.scene
    EDGE, PZ = -3480.0, 60.0                         # Home plateau edge (y) and height
    ob("Plateau", [R.p_box((-20000, -30000, -5), (20000, EDGE, PZ))], "plateau")
    ob("CliffFace", [R.p_box((-20000, EDGE - 2, -5), (20000, EDGE + 18, PZ * 0.55)), R.p_box((-20000, EDGE - 1, PZ * 0.55), (20000, EDGE + 8, PZ * 0.9))], "cliff")
    ob("FrozenSea", [R.p_box((-20000, EDGE, -5), (20000, -650, 0.5))], "ice")
    ob("FarShore", [R.p_box((-20000, -650, -5), (20000, 30000, 12))], "ground")
    rnd = random.Random(2)
    ob("IceRidges", [R.p_box((x, y, 0.5), (x + rnd.uniform(40, 200), y + rnd.uniform(3, 8), rnd.uniform(1.5, 4)))
                     for x, y in [(rnd.uniform(-3000, 3000), rnd.uniform(EDGE + 100, -800)) for _ in range(60)]], "ice")
    mounds(80, 900, 9000, 220, 4, "rock", avoid=lambda x, y: y < -500 or (abs(x) < 800 and y < 500))
    camp = Vector((0, EDGE - 25, PZ + 2.2))
    ob("Driver", [R.p_box((2.75, EDGE - 5.15, PZ), (3.25, EDGE - 4.85, PZ + 1.45)),
                  R.p_cyl((3, EDGE - 5, PZ + 1.45), (3, EDGE - 5, PZ + 1.8), 0.14, n=8)], "driver")
    ob("LanternPost", [R.p_box((-4.1, EDGE - 6.1, PZ), (-3.9, EDGE - 5.9, PZ + 3.0))], "homewall")
    ob("Lantern", [R.p_box((-4.25, EDGE - 6.15, PZ + 3.0), (-3.75, EDGE - 5.85, PZ + 3.4))], "lantern")
    gods = {"ring": ring_god(0, 0), "cathedral": cathedral(0, 0), "sleeper": sleeper(0, 0)}
    P = puff((60, 0, 520), "puff"); P.hide_render = True
    c = cam("C_home", tuple(camp), (0, 0, 230), vfov=20); sc.camera = c
    smoky = [(0.0, "#5A504A"), (0.49, "#948B82"), (0.505, "#9C948F"), (0.56, "#8E857C"), (0.7, "#7A7068"), (0.9, "#6B5A4A")]
    clear = [(0.0, "#9A9283"), (0.49, "#E6D9C4"), (0.505, "#F0D9B8"), (0.53, "#C9CCCC"), (0.6, "#A9B8C8"), (0.8, "#8AA2BE")]
    def only(k):
        for n, o in gods.items(): o.hide_render = (n != k)
    # (1) three silhouettes, same fog: tops through the smoke, base in ground mist
    sky(smoky, noise=0.05); sun((86, 0, 180), 1.2, "#D9A985")
    for k in ("ring", "cathedral", "sleeper"):
        only(k); set_fog(5.5e-4, H=180, mist=2.5, col="#968E86", soft=120); shot("S_%s" % k)
    # (3) reveal strip with the Ring: fog (+ the daily dust puff) / half-lift (top first) / clear + barrier
    only("ring")
    P.hide_render = False; set_fog(8.5e-4, H=700, mist=0.8, col="#968E86", soft=400); shot("V_0_fog")
    P.hide_render = True;  set_fog(4.5e-4, H=300, mist=3.0, col="#968E86", soft=80); shot("V_1_halflift")
    sky(clear, noise=0.02); sun((87, 0, 180), 3.0, "#F0C49A")
    set_fog(1.2e-4, H=70, mist=1.2, col="#C9C4BA", soft=50); shot("V_2_clear")
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GE_GodEngine_v2_s0_%s.blend" % VER))

def mode_lineup():
    """ortho side silhouettes of the three v02 shapes for the size line-up (0.5 px per metre, ground at row 600)"""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    fog_mat("god", "#3E3C42")
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "SINGLE"; sh.single_color = (0, 0, 0)
    sc.render.film_transparent = True
    objs = {"ring": ring_god(), "cathedral": cathedral(), "sleeper": sleeper()}
    for k, o in objs.items():
        for o2 in objs.values(): o2.hide_render = o2 is not o
        c = cam("C_" + k, (0, -5000, 300), (0, 0, 300), ortho=3200); sc.camera = c
        sc.render.filepath = os.path.join(RD, "GE_sil_%s_v02.png" % k); bpy.ops.render.render(write_still=True)

def mode_home2():
    """R2 v02 on the Surround D blend: frame 2 uses the Sleeper (ridge + con-rod) breaking the ground beside the base"""
    sc = bpy.context.scene; eevee()
    for m_ in list(bpy.data.materials):
        if m_.name.startswith("PH_"):
            key = m_.name[3:]; h = R.PAL.get(key, "#6B6E78")
            if key == "pit": fog_mat(m_.name, "#8A3A10", emit="#FF7A2E", estr=6)
            elif key in ("ember", "heat"): fog_mat(m_.name, h, emit=h, estr=3)
            else: fog_mat(m_.name, h)
    for n in ("Beam", "PH_BeltScale", "PH_PlayerScale"):
        if n in bpy.data.objects: bpy.data.objects[n].hide_render = True
    fog_mat("farground", R.PAL["dust"]); E, G = 6000, 60
    ob("FarGround", [R.p_box((-E, -E, -0.2), (E, -G, 0)), R.p_box((-E, G, -0.2), (E, E, 0)),
                     R.p_box((-E, -G, -0.2), (-G, G, 0)), R.p_box((G, -G, -0.2), (E, G, 0))], "farground")
    for k, (x, y) in enumerate([(8, -8), (8, 8), (-8, 8), (-8, -8)]):
        l = bpy.data.objects.new("ShaftLight%d" % k, bpy.data.lights.new("ShaftLight%d" % k, "POINT"))
        l.data.energy = 2500; l.data.color = lin("#FF7A2E")[:3]; l.data.shadow_soft_size = 3; l.location = (x, y, -3.5)
        sc.collection.objects.link(l)
    fog_mat("godrim", "#5A5A62"); fog_mat("crack", "#2A1C14", emit="#FF7A2E", estr=1.5); fog_mat("rubble", "#6E6862")
    g = sleeper(0, 420, mat="godrim"); g.location.z = -120
    rnd = random.Random(5); P = []
    for i in range(70):
        x = rnd.uniform(-650, 650); y = 420 + rnd.choice((-1, 1)) * rnd.uniform(140, 230); s_ = rnd.uniform(6, 26)
        P.append(R.p_cyl((x, y, -3), (x, y, s_ * rnd.uniform(0.3, 0.8)), s_, n=6, r2=s_ * 0.3))
    ob("Rubble", P, "rubble")
    ob("Crack", [R.p_box((-650, 180, -1), (650, 200, 0.15)), R.p_box((-500, 640, -1), (600, 660, 0.15))], "crack")
    sky([(0.0, "#9A9283"), (0.49, "#E6D9C4"), (0.505, "#F0D9B8"), (0.53, "#C9CCCC"), (0.6, "#A9B8C8"), (0.8, "#8AA2BE")], noise=0.02)
    sun((62, 0, 200), 3.0, "#F5EFE3"); set_fog(5e-4, col="#C9C4BA")
    c2 = cam("C_rim2", (-70, -170, 22), (60, 320, 170), lens=16); sc.camera = c2
    sc.render.filepath = os.path.join(RD, "GE_R2_1_sleeper_awakening_v02.png")
    bpy.ops.render.render(write_still=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GE_GodEngine_home_s0_v02.blend"), copy=True)


if __name__ == "__main__":
    m = sys.argv[sys.argv.index("--") + 1]
    {"looks": mode_looks, "horizon": mode_horizon, "home": mode_home, "ge": mode_ge, "v2": mode_v2, "lineup": mode_lineup, "home2": mode_home2}[m]()
    print("DONE", m)
