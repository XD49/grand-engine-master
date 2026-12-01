# Grey-box colour plan mockups (Milestone 1, task #6). Art Director, 2026-12-01. DRAFT until the director answers.
# Shows the factory + raid loop in today's colours and in the draft plan, plus line-ups and a colour-jobs sheet.
# Run: blender -b --factory-startup --python tools/blender/make_colour_plan.py
# Output: ArtSource/Board/Colours/*.png (1000 px wide) + PH_ColourPlan_*.blend (never overwritten)
import bpy, math, os, sys
import numpy as np
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
R = V.R

OUT = os.path.join(V.ROOT, "ArtSource", "Board", "Colours")
VER = "v03"   # v03: "now" sack fixed (the game already colours it by ore, Gleaner.cs ShowSack); v02: Systems answers for #6

# ---------- the two colour sets: today's game (from the C# code) and the draft plan ----------
# "now" values are the Color() literals in GrandEngine/Assets/_Game/Scripts (sRGB floats -> hex)
NOW = dict(
    ground="#333638", ground2="#3A3D40", rock="#4A4644",
    relic="#6B6E78", field="#4DBFFF",
    player="#F2B226", helmet="#EBEBE6", visor="#40CCD9", pack="#4D5257", ring=None,
    foe="#211C26", foe2="#211C26", lantern="#FF8C26", breach_lantern="#FF8C26", caller_lantern="#FF8C26",
    brute="#3D2121", brute_arm="#331C1C", plate=None, brute_eye="#FF3326",
    machine="#4D525C", band=None, belt="#336B75", smelter="#59403A", assembler="#47576B", lab="#4D5266",
    wall="#6B6E75", wall_cap="#998040", lamp_ok="#4DFF73",
    soot=None, crack=None, wreck="#171414", repair=None,
    ore_iron="#8C9199", ore_copper="#D97333", coal="#212124", charge="#CC73FF", hoard="#FFD94D", carry_ring=None,
    tracer="#FFCC66", knock_ring=None, tell=None, mend=None,
)
DRAFT = dict(
    ground="#7A6C5A", ground2="#736654", rock="#5F5A54",
    relic="#6B6E78", field="#73B3FF",
    player="#F2B226", helmet="#E6DDC8", visor="#40CCD9", pack="#5E6168", ring="#F2B226",
    foe="#6A2E28", foe2="#5A2722", lantern="#FF7040", breach_lantern="#FF3B2E", caller_lantern="#FFF1C0",
    brute="#7A3A2E", brute_arm="#6A3027", plate=None, brute_eye="#FF3B2E",   # pale plates wait for armour (not in M1)
    machine="#6B6E78", band="#F2B226", belt="#55575C", smelter="#7A6A60", assembler="#68707C", lab="#707890",
    wall="#8A8478", wall_cap="#8E9199", lamp_ok="#5ED16A",
    soot="#4E4943", crack="#FF5A2E", wreck="#5E4E44", repair="#5ED16A",
    ore_iron="#8C9199", ore_copper="#D97333", coal="#4A4A4E", charge="#B47CFF", hoard="#FFD94D", carry_ring=None,
    tracer="#FFCC66", knock_ring="#FF3B2E", tell="#FF7040", mend="#5ED16A",
)
GLOWS = {"field", "visor", "lantern", "breach_lantern", "caller_lantern", "brute_eye", "lamp_ok", "crack", "repair",
         "charge", "tracer", "ring", "carry_ring", "knock_ring", "tell", "mend"}

C = {}
def k(name):
    """material key for a named colour job in the active set; glows become emissive"""
    hx = C[name]
    key = ("G" if name in GLOWS else "") + hx
    V.PAL[key] = hx
    return key

def setup_glows():
    V.GLOW = tuple(x for x in V.PAL if x.startswith("G#")) + ("ember", "heat", "eye", "top_blue")

def box(name, mn, mx, job): return V.obj(name, [R.p_box(mn, mx)], k(job))
def cyl(name, a, b, r, job, n=10, r2=None): return V.obj(name, [R.p_cyl(a, b, r, n, r2)], k(job))
def ring(name, c, ro, ri, job, n=32): return V.obj(name, [R.p_ring(c, "z", ro, ri, 0.04, n)], k(job))

def sphere(name, loc, r, job, sc=(1, 1, 1)):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=r, location=loc)
    o = bpy.context.active_object; o.name = name; o.scale = sc
    o.data.materials.append(V.mat(k(job)))
    return o

def rot(o, deg):
    o.rotation_euler = (0, 0, math.radians(deg))

# ---------- actors (shapes copy the game's primitives) ----------
def player(x, y, face=0.0, fight=True):
    g = []
    g.append(cyl("Torso", (x, y, 0.4), (x, y, 1.2), 0.35, "player", 10))
    g.append(sphere("Helmet", (x, y, 1.62), 0.25, "helmet"))
    d = Vector((math.cos(math.radians(face)), math.sin(math.radians(face)), 0))
    s = Vector((-d.y, d.x, 0))
    g.append(V.obj("Visor", [R.p_box(tuple(Vector((x, y, 1.55)) + d * 0.17 - s * 0.18), tuple(Vector((x, y, 1.69)) + d * 0.27 + s * 0.18))], k("visor")))
    g.append(V.obj("Pack", [R.p_box(tuple(Vector((x, y, 0.75)) - d * 0.55 - s * 0.25), tuple(Vector((x, y, 1.25)) - d * 0.3 + s * 0.25))], k("pack")))
    g.append(cyl("Legs", (x, y, 0), (x, y, 0.45), 0.25, "pack", 8))
    g.append(V.obj("Gun", [R.p_cyl(tuple(Vector((x, y, 1.0)) + s * 0.3), tuple(Vector((x, y, 1.05)) + s * 0.3 + d * 0.9), 0.07, 6)], "steel_lo"))
    if fight and C["ring"]:
        ring("Ring", (x, y, 0.03), 1.0, 0.85, "ring")
    return g

def gleaner(x, y, face=180.0, lantern="lantern", stripe=False, caller=False, sack=None):
    M = Matrix.Translation((x, y, 0)) @ Matrix.Rotation(math.radians(face - 90), 4, "Z")
    s = 1.35 if caller else 1.0
    P = [R.p_cyl((0, -0.45 * s, 0.55), (0, 0.5 * s, 0.55), 0.3 * s, 8, r2=0.22 * s)]
    for i in range(4):
        P.append(R.p_box(((-0.36 if i < 2 else 0.28) * s, (-0.29 if i % 2 == 0 else 0.21) * s, 0), ((-0.28 if i < 2 else 0.36) * s, (-0.21 if i % 2 == 0 else 0.29) * s, 0.45)))
    pole = 2.2 if caller else 0.45
    P.append(R.p_box((-0.025, 0.28 * s, 0.75), (0.025, 0.33 * s, 0.75 + pole)))
    V.obj("Gleaner", [V.xf(p, M) for p in P], k("foe"))
    if stripe:
        V.obj("Stripe", [V.xf(R.p_box((-0.08, -0.4, 0.84), (0.08, 0.45, 0.9)), M)], k("breach_lantern"))
    lr = 0.24 if caller else 0.13
    sphere("Lantern", tuple(M @ Vector((0, 0.32 * s, 0.75 + pole + lr * 0.8))), lr, lantern)
    if sack:   # stolen ore rides on its back in the ore's colour
        V.obj("Sack", [V.xf(R.p_box((-0.2, -0.55, 0.8), (0.2, -0.15, 1.2)), M)], k(sack))   # both sets: the game already colours the sack by ore (Gleaner.cs ShowSack)
    if caller and C["ring"]:
        V.obj("Halo", [V.xf(R.p_ring((0, 0.32 * s, 0.75 + pole + lr), "y", 0.55, 0.45, 0.04, 20), M)], k(lantern))

def brute(x, y, face=180.0):
    M = Matrix.Translation((x, y, 0)) @ Matrix.Rotation(math.radians(face - 90), 4, "Z")
    B = [R.p_box((-0.75, -0.6, 0.45), (0.75, 0.6, 1.85))]
    A = [R.p_box((-1.18, -0.2, 0.1), (-0.73, 0.25, 1.4)), R.p_box((0.73, -0.2, 0.1), (1.18, 0.25, 1.4))]
    L = [R.p_box((-0.55, -0.4, 0), (0.55, 0.4, 0.5))]
    V.obj("Hulk", [V.xf(p, M) for p in B], k("brute"))
    V.obj("Arms", [V.xf(p, M) for p in A], k("brute_arm"))
    V.obj("Legs", [V.xf(p, M) for p in L], k("brute_arm"))
    V.obj("Eyes", [V.xf(R.p_box((-0.55, 0.6, 1.45), (0.55, 0.66, 1.65)), M)], k("brute_eye"))
    if C["knock_ring"]:   # Knocker = danger red, the only enemy with a ground ring: spot it first
        ring("KnockRing", (x, y, 0.03), 1.75, 1.55, "knock_ring", 32)
    if C["plate"]:   # pale armour plates: "aim for the red" (SD-007 armour reads at a glance)
        V.obj("Plates", [V.xf(p, M) for p in (R.p_box((-0.8, -0.3, 1.6), (-0.1, 0.4, 1.95)), R.p_box((0.1, -0.3, 1.6), (0.8, 0.4, 1.95)),
                                              R.p_box((-0.55, 0.6, 0.6), (0.55, 0.68, 1.35)))], k("plate"))

# ---------- buildings ----------
def band(name, mn, mx):
    if C["band"]:
        box(name, mn, mx, "band")

def lamp(x, y, z, job="lamp_ok"):
    cyl("Lamp", (x, y, z), (x, y, z + 0.14), 0.09, job, 8)

def drill(x, y, state="ok"):
    sq = 0.35 if state == "wreck" else 1.0
    body = "wreck" if state == "wreck" and C["wreck"] else "machine"
    box("DrillFrame", (x - 0.9, y - 0.9, 0), (x + 0.9, y + 0.9, 0.4 * sq), body)
    box("DrillTower", (x - 0.45, y - 0.45, 0.4 * sq), (x + 0.45, y + 0.45, 1.8 * sq), body)
    if state != "wreck":
        band("DrillBand", (x - 0.47, y - 0.47, 1.55), (x + 0.47, y + 0.47, 1.68))
        lamp(x + 0.6, y - 0.6, 0.4)
    damage(x, y, 1.8 * sq, 0.9, state)

def damage(x, y, top, half, state):
    if state == "damaged" and C["soot"]:
        box("Soot", (x - half * 0.7, y - half - 0.01, top * 0.45), (x + half * 0.3, y - half + 0.02, top * 0.9), "soot")
        box("Soot2", (x + half * 0.1, y - half * 0.6, top - 0.01), (x + half * 0.5, y + half * 0.2, top + 0.02), "soot")
    if state == "damaged" and C["crack"]:     # under half: soot + hot cracks + a thin smoke
        for i, (a, b) in enumerate(((-0.6, 0.35), (0.1, 0.7), (-0.2, 0.15))):
            box("Crack", (x + a * half, y - half - 0.03, top * b), (x + a * half + 0.5, y - half + 0.0, top * b + 0.07), "crack")
        cyl("Smoke", (x, y, top), (x + 0.2, y + 0.15, top + 1.1), 0.15, "rock", 8, r2=0.32)
    if state == "wreck" and C["crack"]:
        box("Crack", (x - half * 0.5, y - half - 0.03, top * 0.4), (x + half * 0.4, y - half, top * 0.6), "crack")
    if state in ("wreck",) and C["repair"]:
        ring("RepairRing", (x, y, 0.03), half + 0.6, half + 0.45, "repair", 24)
    if state == "repair" and C["mend"]:      # being mended: green glow bands + sparks while the Driver is close
        for z in (0.5, 1.1):
            box("Scan", (x - half - 0.02, y - half - 0.02, top * z / 1.8), (x + half + 0.02, y + half + 0.02, top * z / 1.8 + 0.035), "mend")
        for i in range(7):
            a = 1.9 * i; r = half + 0.15 + 0.1 * (i % 3)
            sphere("Spark", (x + r * math.cos(a), y + r * math.sin(a), top * (0.3 + 0.1 * (i % 6))), 0.05, "mend")

def wall(x, y, state="ok"):
    sq = 0.35 if state == "wreck" else 1.0
    body = "wreck" if state == "wreck" and C["wreck"] else "wall"
    box("Wall", (x - 0.5, y - 0.5, 0), (x + 0.5, y + 0.5, 1.4 * sq), body)
    if state != "wreck":
        box("Cap", (x - 0.52, y - 0.52, 1.4), (x + 0.52, y + 0.52, 1.52), "wall_cap")
        band("WBand", (x - 0.53, y - 0.53, 1.3), (x + 0.53, y + 0.53, 1.36))
    damage(x, y, 1.4 * sq, 0.5, state)

def machine(x, y, job, h=1.1, dome=False):
    box("Machine", (x - 0.5, y - 0.5, 0), (x + 0.5, y + 0.5, h), job)
    band("MBand", (x - 0.52, y - 0.52, h - 0.15), (x + 0.52, y + 0.52, h - 0.04))
    if dome:
        sphere("Dome", (x, y, h), 0.32, "field", (1, 1, 0.7))
    lamp(x + 0.3, y - 0.3, h)

def belt(x0, y0, x1, y1, items=()):
    if x0 == x1:
        box("Belt", (x0 - 0.3, min(y0, y1) - 0.5, 0), (x0 + 0.3, max(y0, y1) + 0.5, 0.12), "belt")
    else:
        box("Belt", (min(x0, x1) - 0.5, y0 - 0.3, 0), (max(x0, x1) + 0.5, y0 + 0.3, 0.12), "belt")
    for (x, y, job) in items:
        box("Item", (x - 0.13, y - 0.13, 0.12), (x + 0.13, y + 0.13, 0.36), job)

def pile(x, y, job, n=7, ringjob=None, r=0.6):
    for i in range(n):
        a = 2.4 * i; rr = r * (0.3 + 0.7 * ((i * 37) % 10) / 10)
        box("Chunk", (x + rr * math.cos(a) - 0.14, y + rr * math.sin(a) - 0.14, 0), (x + rr * math.cos(a) + 0.14, y + rr * math.sin(a) + 0.14, 0.26), job)
    if ringjob and C[ringjob]:
        ring("PileRing", (x, y, 0.03), r + 0.45, r + 0.32, ringjob, 20)

# ---------- the raid scene ----------
def ground_checker():
    box("Ground", (-60, -60, -0.1), (60, 60, 0), "ground")
    tiles = []
    for i in range(-24, 24):
        for j in range(-20, 24):
            if (i + j) % 2 == 0:
                tiles.append(R.p_box((i, j, 0), (i + 1, j + 1, 0.003)))
    V.obj("Checker", tiles, k("ground2"))

def raid_scene():
    V.reset()
    ground_checker()
    # relic corner + power field
    box("Relic", (-26, 9, 0), (-12, 24, 1.4), "relic")
    box("RelicArm", (-22, 9, 1.4), (-17, 24, 5.0), "relic")
    for y in (11, 14, 17, 20):
        cyl("Head", (-19.5, y, 5.0), (-19.5, y, 6.0), 0.8, "relic", 10)
    ring("Field", (-19, 16, 0.02), 24.0, 23.75, "field", 96)
    # ore patch + drills, belts to the relic
    for (x, y) in ((-6, -1), (-4, 0), (-2, -1), (-5, 2), (-3, 2), (-1, 1), (-7, 1)):
        box("Ore", (x - 0.4, y - 0.4, 0), (x + 0.4, y + 0.4, 0.12), "ore_iron")
    drill(-5.5, 1.0); drill(-2.5, 1.0); drill(-5.5, -2.0, "damaged")
    belt(-8, 3, -1, 3, items=((-7.5, 3, "ore_iron"), (-5, 3, "ore_iron"), (-3, 3, "ore_copper")))
    belt(-9, 3, -9, 8, items=((-9, 5, "ore_iron"),))
    belt(-11, 8, -9, 8)
    # machines row
    machine(1.5, 6, "smelter"); machine(3.0, 6, "assembler", 1.0); machine(4.5, 6, "lab", 0.7, dome=True)
    belt(1.5, 4.5, 4.5, 4.5, items=((2, 4.5, "coal"), (3.5, 4.5, "ore_copper")))
    # the wall line with damage states where the raid hits
    states = {-3: "damaged", 1: "wreck", 3: "repair"}
    for y in range(-7, 10):
        wall(9.0, y, states.get(y, "ok"))
    # the player defending, tracer to a gleaner
    player(6.5, 0.5, face=0)
    cyl("Tracer", (7.4, 0.8, 1.05), (12.8, 1.6, 0.6), 0.03, "tracer", 6)
    # the engine's own wall: Siphons with nothing to take bite it; integrity shows as cracks
    gleaner(-10.6, 12.5, 180); gleaner(-10.8, 15.0, 170)
    if C["crack"]:
        for (y0, z0) in ((11.8, 0.4), (12.9, 0.8), (14.6, 0.3), (15.4, 0.9)):
            box("RelicCrack", (-12.03, y0, z0), (-11.98, y0 + 0.6, z0 + 0.08), "crack")
    # the tell: enemy-orange light pillars on the horizon on the raid's side (5-8 s before the swoop)
    if C["tell"]:
        for (x, y) in ((30, -6), (33, 1), (31, 7), (36, -2), (34, 11)):
            cyl("Tell", (x, y, 0), (x, y, 14), 0.35, "tell", 8, r2=0.06)
    # the raid
    for (x, y, f) in ((12.8, 1.6, 180), (14, -2.5, 160), (15.5, 3.5, 200), (13.5, 6, 190), (16.5, -0.5, 175)):
        gleaner(x, y, f)
    gleaner(18.0, 2.2, 0, sack="ore_copper"); gleaner(17.0, 7.5, 20, sack="ore_iron")   # running home with ore
    gleaner(11.0, -5.0, 150); gleaner(12.5, -6.5, 160)
    brute(10.6, -1.0, 180)   # the Knocker
    # pickups: ore only, the same piles as the factory's own spills
    pile(-1.0, -3.2, "ore_iron", 5, None, 0.45)                 # surge spill by the drills (a lure)
    pile(13.8, -3.6, "ore_copper", 6, None, 0.5)                # kill drop from a dead Siphon
    pile(5.0, -3.5, "ore_iron", 4, None, 0.4)                   # raid bounty landing

def finish(sky_key):
    setup_glows()
    V.eevee(sky_key)
    for key, m in V.MATS.items():          # coloured glows a bit lower so they keep their hue
        if key.startswith("G#") and m.node_tree:
            for n in m.node_tree.nodes:
                if n.type == "EMISSION": n.inputs[1].default_value = 1.4

def iso():
    return V.iso_cam((5.0, 0.5, 0), 27)

def third():
    return R.cam("C_third", (2.6, -1.8, 3.3), look=(14, 1.5, 0.8), vfov=60)

# ---------- line-ups ----------
def lineup_actors(sky_key):
    V.reset(); box("Ground", (-40, -40, -0.1), (40, 40, 0), "ground")
    xs = (-6.6, -3.6, -0.8, 2.6, 6.4)
    player(xs[0], 0, face=-90)
    gleaner(xs[1], 0, face=-90)
    gleaner(xs[2], 0, face=0, sack="ore_copper")
    brute(xs[3], 0, face=-90)
    gleaner(xs[4], 0.3, face=-90, lantern="caller_lantern", caller=True)
    return xs

def lineup_states():
    V.reset(); box("Ground", (-40, -40, -0.1), (40, 40, 0), "ground")
    xs = (-6.0, -3.0, 0.0, 3.0, 6.0)
    for x, s in zip(xs[:4], ("ok", "damaged", "wreck", "repair")):
        drill(x, 0, s)
    # the engine wall shows integrity as cracks
    box("EngineWall", (xs[4] - 1.0, -0.6, 0), (xs[4] + 1.0, 0.6, 1.4), "relic")
    if C["crack"]:
        for (a, z0) in ((-0.8, 0.3), (-0.1, 0.8), (0.3, 0.2), (0.5, 1.05)):
            box("WallCrack", (xs[4] + a, -0.63, z0), (xs[4] + a + 0.45, -0.6, z0 + 0.07), "crack")
    return xs

def floor_labels(xs, names, y=-1.7):
    for x, n in zip(xs, names):
        t = V.text(n, (x, y), 0.32, "bone", "CENTER", z=0.02)
        t.rotation_euler = (math.radians(70), 0, 0)
        t.location = (x, y, 0.05)

def render(cam, lines, path, w=V.W, h=V.H):
    sc = bpy.context.scene
    sc.render.resolution_x, sc.render.resolution_y = w, h
    V.shoot(cam, lines, path)

def grey(path, out):
    a = V.load(path)
    g = a[..., 0] * 0.2126 + a[..., 1] * 0.7152 + a[..., 2] * 0.0722
    b = a.copy(); b[..., 0] = b[..., 1] = b[..., 2] = g
    V.write(b, out)

def jobs_sheet(path):
    sc = V.reset()
    sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
    sh = sc.display.shading
    sh.light = "FLAT"; sh.show_cavity = False; sh.show_shadows = False; sh.show_object_outline = False
    V.sky("haze")
    T = lambda s, x, y, size=0.17, key="bone", al="LEFT": V.text(s, (x, y), size, key, al)
    def chip(x, y, hx, w=0.9, h=0.5):
        V.PAL[hx] = hx
        V.obj("Chip", [R.p_box((x, y - h, 0), (x + w, y, 0.01))], hx)
        V.obj("Border", [R.p_box((x - 0.025, y - h - 0.025, -0.01), (x + w + 0.025, y + 0.025, 0))], "#8E9199")
    T("Grey-box colour plan (DRAFT): one colour, one job", -4.8, 4.5, 0.27)
    T("Built on the palette card's 'lift all'. Glows (*) are the only bright things.", -4.8, 4.15, 0.13, "sand")
    rows = [
        ("YOU AND YOURS", [("#F2B226", "signal yellow *", "the Driver, your ring, bands on your buildings and walls")]),
        ("ENEMIES", [("#6A2E28", "rust red hide", "every enemy body; warm-red family = hostile"),
                     ("#FF7040", "orange light *", "Siphon lanterns, and the tell: light pillars on the raid side"),
                     ("#D97333", "ore on its back", "a fleeing Siphon with your ore, in the ore's colour"),
                     ("#FF3B2E", "danger red *", "Knocker only: eye bar + ground ring. Spot it first"),
                     ("#FFF1C0", "white lantern * (later)", "Blowlamp, when it comes: tallest light")]),
        ("BUILDINGS", [("#6B6E78", "steel body", "machines, drills; shape tells the kind, not colour"),
                       ("#55575C", "belt", "neutral, so the items on it carry the colour")]),
        ("STATE", [("#5ED16A", "green *", "working lamp; being mended: glow + sparks"),
                   ("#FF5A2E", "hot cracks *", "damaged (under half), and engine wall integrity"),
                   ("#5E4E44", "slag", "wrecked: squashed + slag, never black"),
                   ("#73B3FF", "field blue *", "the engine's power field")]),
        ("PICKUPS", [("#D97333", "ore piles", "kill drops + bounty: same as the factory's own spills")]),
    ]
    cols = {0: (-4.8, rows[:2]), 1: (0.2, rows[2:])}
    for ci, (x0, part) in cols.items():
        y = 3.7
        for head, items in part:
            T(head, x0, y - 0.2, 0.18, "brass"); y -= 0.38
            for hx, nm, use in items:
                chip(x0, y, hx, 0.6, 0.45); T(nm, x0 + 0.75, y - 0.17, 0.15); T(use, x0 + 0.75, y - 0.42, 0.13, "sand")
                y -= 0.66
            y -= 0.1
    c = R.cam("C_sheet", (0, 0, 10), look=(0, 0.0001, 0), ortho=10)
    sc.camera = c; sc.render.filepath = path
    bpy.ops.render.render(write_still=True); print("WROTE", path)

def main():
    os.makedirs(OUT, exist_ok=True)
    P = lambda n: os.path.join(OUT, "colours_%s_%s.png" % (n, VER))
    for tag, S, sky in (("now", NOW, "#14171A"), ("draft", DRAFT, "haze")):
        C.clear(); C.update(S)
        raid_scene(); finish(sky)
        lab = ("NOW: today's grey-box colours", "bone") if tag == "now" else ("DRAFT colour plan (lift all)", "bone")
        sub = ("Factory view during a raid. Same scene, same light.", "bone")
        render(iso(), [lab, sub], P("raid_" + tag))
        render(third(), [(lab[0].replace("Factory view", "") + "  (third person)", "bone")], P("third_" + tag))
        V.save_blend(os.path.join(OUT, "PH_ColourPlan_raid_%s_s0_%s.blend" % (tag, VER)))
        xs = lineup_actors(sky)
        floor_labels(xs, ("Driver (you)", "Siphon", "Siphon + ore", "Knocker", "Blowlamp (later)"))
        finish(sky)
        render(R.cam("C_line", (0, -16.5, 2.6), look=(0, 0, 1.2), lens=26), [(("NOW" if tag == "now" else "DRAFT") + ": who is who", "bone")], P("actors_" + tag))
        xs = lineup_states()
        floor_labels(xs, ("Whole", "Damaged", "Wrecked", "Being mended", "Engine wall"))
        finish(sky)
        render(R.cam("C_line", (0, -14.5, 4.0), look=(0, 0, 0.9), lens=28), [(("NOW" if tag == "now" else "DRAFT") + ": building states", "bone")], P("states_" + tag))
    V.stack([P("raid_now"), P("raid_draft")], P("raid_compare"))
    V.stack([P("actors_now"), P("actors_draft")], P("actors_compare"))
    V.stack([P("states_now"), P("states_draft")], P("states_compare"))
    grey(P("raid_draft"), P("raid_draft_grey"))
    jobs_sheet(P("jobs"))

if __name__ == "__main__":
    main()
