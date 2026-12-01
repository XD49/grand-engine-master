# Universe first look (work list #18, second round). Art Director with the Grand Mechanist, 2026-12-01.
# Grey boxes of the two first-look scenes from the GM's lore v0, lit to the GM's rule: a cold blue-grey dusk where
# the ONLY warm light is engine fire. These renders are the layout input for the ComfyUI paint-over.
#   wilds = the bore-temple circle: 8 towers (one broken), dead small engine, crater pool, Siphon nest, smoke wall
#   home  = the Waking Engine (generic relic option 2 as a stand-in, the pick is still open), player builds, shrines
# Test scenes only, not culture designs (detail waits for lore #15).
# Run: blender -b --factory-startup --python tools/blender/make_firstlook.py -- <wilds|home|all>
# Output: ArtSource/Concept/FirstLook/FL_<scene>_grey_v01.png + .blend (never overwritten)
import bpy, math, os, sys, random
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_creatures_s0 as Cr
import make_colour_plan as P
import make_buildings_s0 as B
R = V.R

VER = "v01"
OUT = os.path.join(V.ROOT, "ArtSource", "Concept", "FirstLook")
os.makedirs(OUT, exist_ok=True)
W, H = 1280, 704                                      # Wan 2.2 5B native size
V.PAL.update(dust="#8E8B84", frost="#A7A6A2", rock="#6F6C67", stone="#A39C90", steel="#7A7D86",
             smoke="#5E554D", dots="#4A4741", dotlit="#FF9A4A", glow="#FF8A3A", pool="#1C232C", scrap="#6E6258")
GLOWS = ("ember", "heat", "pit", "glow", "dotlit", "lantern", "flame")

# carved dot rows: dark notches, except where LIT is set (the god stirring)
LIT = [False]
def _carve(f):
    def g(*a, **k):
        return {(("dotlit" if LIT[0] else "dots") if key == "ember" else key): v for key, v in f(*a, **k).items()}
    return g
V.sym_dots = _carve(V.sym_dots); V.sym_glyph = _carve(V.sym_glyph)

def eevee_mats():
    for m in bpy.data.materials:
        if m.name.startswith("M_PH_") or m.name.startswith("M_Haze"):          # creature/building jobs already set
            continue
        c = tuple(m.diffuse_color)
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial")
        if any(g in m.name.lower() for g in GLOWS):
            em = nt.nodes.new("ShaderNodeEmission"); em.inputs[0].default_value = c; em.inputs[1].default_value = 4.0
            nt.links.new(em.outputs[0], out.inputs[0])
        else:
            b = nt.nodes.new("ShaderNodeBsdfPrincipled"); b.inputs["Base Color"].default_value = c
            b.inputs["Roughness"].default_value = 0.25 if "pool" in m.name.lower() else 0.7
            nt.links.new(b.outputs[0], out.inputs[0])

def light(kind, loc, energy, col, size=0.5):
    l = bpy.data.lights.new(kind, kind); l.energy = energy; l.color = col
    try: l.shadow_soft_size = size
    except Exception: pass
    o = bpy.data.objects.new(kind, l); bpy.context.scene.collection.objects.link(o); o.location = loc
    return o

def cold_dusk(sc, haze_box, density):
    for eng in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try: sc.render.engine = eng; break
        except TypeError: continue
    try: sc.eevee.taa_render_samples = 64
    except Exception: pass
    sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = W, H, 100
    sc.view_settings.view_transform = "Standard"
    try: sc.view_settings.look = "None"
    except Exception: pass
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; nt = w.node_tree; nt.nodes.clear()
    tc = nt.nodes.new("ShaderNodeTexCoord"); sep = nt.nodes.new("ShaderNodeSeparateXYZ")
    nt.links.new(tc.outputs["Generated"], sep.inputs[0])
    ramp = nt.nodes.new("ShaderNodeValToRGB"); cr = ramp.color_ramp
    cr.elements[0].position = 0.0; cr.elements[0].color = R.lin("#9AA0A8")
    cr.elements[1].position = 0.45; cr.elements[1].color = R.lin("#232A38")
    e = cr.elements.new(0.12); e.color = R.lin("#6E7888")
    nt.links.new(sep.outputs["Z"], ramp.inputs[0])
    bg = nt.nodes.new("ShaderNodeBackground"); bg.inputs[1].default_value = 0.9
    nt.links.new(ramp.outputs[0], bg.inputs[0])
    out = nt.nodes.new("ShaderNodeOutputWorld"); nt.links.new(bg.outputs[0], out.inputs["Surface"])
    m = bpy.data.materials.new("M_Haze"); m.use_nodes = True; mt = m.node_tree; mt.nodes.clear()
    pv = mt.nodes.new("ShaderNodeVolumePrincipled")
    pv.inputs["Color"].default_value = R.lin("#9AA3B0"); pv.inputs["Density"].default_value = density
    mo = mt.nodes.new("ShaderNodeOutputMaterial"); mt.links.new(pv.outputs[0], mo.inputs["Volume"])
    v, f = R.p_box(*haze_box)
    me = bpy.data.meshes.new("Haze"); me.from_pydata(v, [], f); me.materials.append(m)
    ob = bpy.data.objects.new("Haze", me); sc.collection.objects.link(ob)
    for k, val in (("volumetric_end", 600.0), ("volumetric_tile_size", "4"), ("volumetric_samples", 96)):
        try: setattr(sc.eevee, k, val)
        except Exception as ex: print("eevee", k, ex)
    s = bpy.data.lights.new("Sun", "SUN"); s.energy = 1.4; s.color = (0.66, 0.74, 0.92); s.angle = math.radians(4)
    so = bpy.data.objects.new("Sun", s); sc.collection.objects.link(so)
    so.rotation_euler = (math.radians(-78), 0, math.radians(-25))

def smoke_wall(y, x0, x1, h0, h1, key="smoke"):
    parts = []
    x = x0
    while x < x1:
        r = random.uniform(10, 18); h = random.uniform(h0, h1)
        parts.append(R.p_cyl((x, y + random.uniform(-15, 15), -2), (x, y, h), r, 10, r2=r * 0.75))
        parts.append(R.p_cyl((x, y, h - r * 0.4), (x, y, h + r * 0.5), r * 0.9, 10, r2=r * 0.5))
        x += r * 1.2
    V.obj("SmokeWall", parts, key)

def scrap_heap(cx, cy, n, spread, hmax):
    parts = []
    for i in range(n):
        a = random.uniform(0, 6.283); d = random.uniform(0, spread)
        x, y = cx + d * math.cos(a), cy + d * math.sin(a)
        sx, sy, sz = random.uniform(0.3, 1.2), random.uniform(0.2, 0.9), random.uniform(0.15, 0.6)
        z = random.uniform(0, hmax * (1 - d / spread))
        v, f = R.p_box((-sx, -sy, -sz), (sx, sy, sz))
        M = Matrix.Translation((x, y, z)) @ Matrix.Rotation(random.uniform(-0.6, 0.6), 4, "X") @ Matrix.Rotation(random.uniform(0, 3), 4, "Z")
        parts.append(V.xf((v, f), M))
    V.obj("Scrap", parts, "scrap")

def siphon(x, y, yaw, s=1.2, carry=True):
    root, _ = Cr.siphon()
    root.location = (x, y, 0); root.rotation_euler = (0, 0, math.radians(yaw)); root.scale = (s, s, s)
    for o in Cr.tree(root):
        if o.name.startswith("Sack"):
            o.data.materials[0] = V.mat("scrap"); o.scale = (0.42, 0.55, 0.32)  # a bundle of scrap on its back
    bpy.context.view_layer.update()
    lan = [o for o in Cr.tree(root) if o.name.startswith("Lantern")][0]
    light("POINT", lan.matrix_world.translation, 25, (1.0, 0.55, 0.25), 0.1)

def save(sc, name):
    p = os.path.join(OUT, "FL_%s_grey_%s.png" % (name, VER))
    if os.path.exists(p): print("EXISTS, not overwriting:", p)
    else:
        sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
    V.save_blend(os.path.join(OUT, "FL_%s_%s.blend" % (name, VER)))

# =====================================================================
def wilds():
    sc = V.reset(); Cr.MAT.clear(); random.seed(81)
    V.obj("Ground", [R.p_box((-600, -600, -0.1), (600, 900, 0))], "frost")
    for i in range(16):
        x, y = random.uniform(-200, 200), random.uniform(70, 260)
        V.obj("Mound", [R.p_cyl((x, y, -2), (x, y, random.uniform(2, 6)), random.uniform(16, 36), 9, r2=random.uniform(6, 12))], "dust")
    cx, cy, rr = 2.0, 36.0, 14.0
    for i in range(8):
        a = math.radians(100 + 45 * i)
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a)
        if i == 5:                                            # the broken tower: a stump, its top lying beside it
            V.obj("Stump", [R.p_cyl((x, y, 0), (x, y, 0.5), 2.7, 12), R.p_cyl((x, y, 0.5), (x, y, 2.6), 1.3, 12)], "stone")
            V.obj("Break", [R.p_cyl((x, y, 2.6), (x, y, 3.0), 1.25, 7, r2=0.7)], "stone")
            bx, by = x + 3.5, y - 2.0
            V.obj("FallenTop", [R.p_cyl((bx, by, 1.3), (bx + 3.6, by - 1.5, 1.3), 1.3, 12),
                                R.p_cyl((bx + 3.6, by - 1.5, 1.3), (bx + 4.6, by - 1.9, 1.3), 1.5, 12, r2=1.0)], "stone")
            continue
        LIT[0] = (i == 2)
        V.temple_A(x, y, r=1.3, h=random.choice((5.6, 6.0, 6.4)), marks=True, throws=False)
        LIT[0] = False
    V.dead_relic(cx, cy, s=0.42)
    # crater with a dark meltwater pool, right of the circle; a Siphon nest glowing on its rim
    kx, ky, kr = 24.0, 22.0, 8.0
    V.obj("CraterRim", [R.p_cyl((kx, ky, 0), (kx, ky, 0.9), kr + 3.0, 16, r2=kr)], "dust")
    V.obj("Pool", [R.p_cyl((kx, ky, 0.0), (kx, ky, 0.5), kr - 0.3, 16)], "pool")
    nx, ny = kx - 6.5, ky - 6.0
    scrap_heap(nx, ny, 70, 3.2, 2.6)
    V.obj("NestGlow", [R.p_cyl((nx, ny, 0.6), (nx, ny, 1.8), 1.2, 8, r2=0.6)], "glow")
    light("POINT", (nx, ny, 2.2), 900, (1.0, 0.5, 0.2), 1.0)
    for (x, y, yaw) in ((12.0, 12.0, 120), (9.0, 16.5, 150), (14.5, 9.0, 100)):
        siphon(x, y, yaw)
    for i in range(36):
        x, y = random.uniform(-45, 50), random.uniform(3, 80)
        if (x - cx) ** 2 + (y - cy) ** 2 < 18 ** 2 or (x - kx) ** 2 + (y - ky) ** 2 < 12 ** 2: continue
        s = random.uniform(0.3, 1.3)
        V.obj("Rock", [R.p_cyl((x, y, 0), (x, y, s * 0.8), s, 6, r2=s * 0.5)], "rock")
    smoke_wall(190.0, -400, 400, 8, 16)
    cam = R.cam("C_wilds", (-6.0, -8.0, 2.2), look=(6.0, 40.0, 5.0), lens=24); cam.data.clip_end = 3000
    sc.camera = cam
    eevee_mats(); cold_dusk(sc, ((-400, -30, -1), (400, 400, 90)), 0.0045)
    save(sc, "wilds")

# =====================================================================
def home():
    O, beam, cut = R.build(2)                            # generic stand-in: relic option 2 (spoked flywheels, exhaust towers)
    sc = bpy.context.scene; V.MATS.clear(); Cr.MAT.clear(); random.seed(18)
    for o in list(sc.objects):
        if o.name.startswith("Ground") or o.name.startswith("PH_"): bpy.data.objects.remove(o, do_unlink=True)
    V.obj("Ground", [R.p_box((-600, -600, -0.2), (600, 900, 0))], "frost")
    # the player's crude builds, south-east of the engine: drill on ore, belt, two smelters, a chest
    P.C.clear(); P.C.update(P.DRAFT)
    def at(r, x, y, yaw=0.0, z=0.0): r.location = (x, y, z); r.rotation_euler = (0, 0, math.radians(yaw))
    d, _ = B.drill(2); at(d, 22, -24, 0, 0.5)
    n0 = set(sc.objects); B.deposit(2)
    for o in set(sc.objects) - n0: o.location = (22, -24, 0)
    for k in range(8):
        V.obj("Belt", [R.p_box((23.5 + k - 0.5, -24.46, 0), (23.5 + k + 0.5, -23.54, 0.12))], "steel_lo")
    for k, x in enumerate((28.0, 30.2)):
        s, _ = B.smelter(); at(s, x, -22.0, 180)
    V.obj("Chest", [R.p_box((25.0, -27.0, 0), (26.0, -26.2, 0.7))], "scrap")
    light("POINT", (29, -21, 1.2), 120, (1.0, 0.5, 0.2), 0.3)
    # small A shrines round the plateau
    for (x, y) in ((-24, -16), (27, 9), (-19, 25)):
        V.temple_A(x, y, r=1.0, h=3.6, marks=True, throws=False)
    # a shallow crater in the middle distance, the smoke wall far off
    V.obj("CraterRim", [R.p_cyl((-40, 70, 0), (-40, 70, 1.2), 16, 16, r2=12)], "dust")
    V.obj("Pool", [R.p_cyl((-40, 70, 0), (-40, 70, 0.7), 11.7, 16)], "pool")
    for i in range(14):
        x, y = random.uniform(-250, 250), random.uniform(90, 300)
        V.obj("Mound", [R.p_cyl((x, y, -2), (x, y, random.uniform(2, 8)), random.uniform(18, 40), 9, r2=random.uniform(6, 14))], "dust")
    smoke_wall(330.0, -600, 600, 10, 22)
    # the figure at the lever box (the scale reference)
    P.player(1.5, -16.4, face=0)
    # warm light only from the engine: the centre pit and the exhaust mouths
    light("POINT", (0, 0, 3.0), 6000, (1.0, 0.55, 0.22), 2.0)
    for dg in (0, 90, 180, 270):
        Rz = Matrix.Rotation(math.radians(dg), 4, "Z")
        light("POINT", tuple(Rz @ Vector((0, -9.0, 9.0))), 900, (1.0, 0.5, 0.2), 1.0)
    cam = R.cam("C_home", (34.0, -44.0, 12.0), look=(-2.0, 4.0, 3.0), lens=28); cam.data.clip_end = 3000
    sc.camera = cam
    eevee_mats(); cold_dusk(sc, ((-500, -200, -1), (500, 500, 120)), 0.0035)
    save(sc, "home")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    if arg in ("wilds", "all"): wilds()
    if arg in ("home", "all"): home()
