"""Final-look renders, GPU job (c), v01. Office Art Director, 2026-12-02.
One creature per run, option A sizes (Systems' ladder v0): Siphon 1.3 m (lantern ~1.5), Glowplug 2.5 m long / 1.2 m shoulder,
Knocker 4 m tall / 2.5 m wide with an armoured front, the nest (with its herald Knocker). The Master (1.8 m) beside each for scale.
Renders (Eevee + ray tracing only, never Cycles):
  FL_<c>_iso_v01.png    the game iso camera (35 deg pitch, 45 deg yaw, ortho), day state
  FL_<c>_hero_v01.png   a third-person 3/4 shot at dusk (the base for the ComfyUI paint-over)
  FL_<c>_hero_depth_v01.png  same camera, depth as emission (white = near) for the depth ControlNet
Saves FL_<c>_scene_v01.blend. Out: ArtSource/Creatures/<C>/final_v01/ (nest: ArtSource/Creatures/Nest/final_v01/).
Run: blender -b --factory-startup --python tools/blender/make_final_look_v01.py -- glowplug|siphon|knocker|nest
"""
import bpy, math, os, sys, random
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R

VER = "v06"   # v06: Glowplug at option B, 3 m long (x1.2 of v02). v05: v05: Seizer hero from the 3/4 side so the long body + hump read (head-on read as a cube). v04: v04: option B picked (director): Knocker 5 m tall x 3 m wide; new Seizer giant (8-10 m). v03: v03: Knocker hero from the armoured front 3/4, nest camera higher with the herald moved off the middle. v02: brighter dusk + cool fill, closer hero camera, tighter depth range (v01 kept)
WHO = sys.argv[sys.argv.index("--") + 1].lower()
FOLDER = {"glowplug": "Glowplug", "siphon": "Siphon", "knocker": "Knocker", "nest": "Nest", "seizer": "Seizer"}[WHO]
OUT = os.path.join(R.ROOT, "ArtSource", "Creatures", FOLDER, "final_" + VER)
if os.path.exists(OUT): sys.exit("exists: bump VER, never overwrite")
os.makedirs(OUT)
P = lambda kind: os.path.join(OUT, "FL_%s_%s_%s.png" % (WHO, kind, VER))

# ---------- palette (World palette v01 + ch 5 Art; lantern amber is PROPOSED) ----------
R.PAL.update(
    gp_body="#6A2E28", gp_plate="#8A4A3A", gp_recess="#4A2620", gp_leg="#4E5A6E", gp_rod="#A39784",
    gp_iron="#5C5852", gp_hex="#7E7A72", gp_cable="#4A4646", gp_copper="#D9773A", gp_eye="#B8452E",
    gp_tip_dull="#5C5852", gp_tell="#FF7040", gp_white="#FFD98A", gp_ember="#FF7A26", gp_ring_cold="#6A2E28", gp_ring_hot="#FF7040",
    m_steel="#6B6E78", m_steel_hi="#8E9199", m_dark="#4C4F57", m_yours="#F2B226", m_visor="#F2B226",
    kn_body="#7A3A2E", kn_armour="#5A3A34", kn_rivet="#8A6A5A", kn_slit="#FF3B2E",
    sack="#6E5A44", sz_fire="#A86CFF", sz_frame="#3E3A40", lantern="#FFB04A", lant_cage="#4A4646", tent="#6E5A4C", patch="#8A7A62", fire="#FF7A2E", flame="#FFB04A",
    frost="#C9CED6", frost_hi="#D8DCE0", thaw="#8E8274", damp="#6E665C", stone="#8A8070", stone_dk="#6E6862", wall="#6B6E78", rim="#5A4C44")
EMIT = {"gp_eye": 0.7, "gp_tell": 12.0, "gp_white": 30.0, "gp_ember": 18.0, "gp_ring_hot": 10.0,
        "m_visor": 1.5, "kn_slit": 14.0, "lantern": 16.0, "sz_fire": 40.0, "fire": 20.0, "flame": 30.0}
ROUGH = {"gp_hex": 0.35, "gp_rod": 0.3, "gp_copper": 0.35, "gp_iron": 0.5, "m_steel_hi": 0.4, "frost_hi": 0.35}
METAL = {"gp_rod", "gp_hex", "gp_copper", "m_steel", "m_steel_hi", "m_dark", "kn_rivet", "wall", "lant_cage"}

# ---------- the Glowplug s1 v02 builder, reused verbatim from its sheet script ----------
_src = open(os.path.join(os.path.dirname(__file__), "make_glowplug_sheet_s1_v02.py"), encoding="utf-8").read()
exec(_src[_src.index("def place(o, root):"):_src.index("# ---------- materials")], globals())

DONE = set()
def finish_materials():
    for key, m in R.MATS.items():
        if m.name in DONE: continue
        DONE.add(m.name)
        m.use_nodes = True; nt = m.node_tree; ns = nt.nodes; bsdf = ns.get("Principled BSDF")
        col = list(m.diffuse_color)
        bsdf.inputs["Roughness"].default_value = ROUGH.get(key, 0.78)
        if key in METAL: bsdf.inputs["Metallic"].default_value = 0.6
        if key in EMIT:
            bsdf.inputs["Base Color"].default_value = col; bsdf.inputs["Emission Color"].default_value = col
            bsdf.inputs["Emission Strength"].default_value = EMIT[key]; continue
        noise = ns.new("ShaderNodeTexNoise"); noise.inputs["Scale"].default_value = 6.0 if key in ("frost", "thaw", "damp") else 9.0
        noise.inputs["Detail"].default_value = 3.0
        ramp = ns.new("ShaderNodeValToRGB"); ramp.color_ramp.interpolation = "CONSTANT"     # stepped, painted PS2 feel
        ramp.color_ramp.elements[0].color = [c * 0.8 for c in col[:3]] + [1]
        ramp.color_ramp.elements[1].color = [min(1, c * 1.15) for c in col[:3]] + [1]
        nt.links.new(noise.outputs["Fac"], ramp.inputs["Fac"]); nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])

def group(name, loc, yaw=0.0):
    root = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(root)
    root.location = loc; root.rotation_euler = (0, 0, math.radians(yaw)); return root
def add(root, nm, parts, key):
    o = R.obj(root.name + "_" + nm, parts, key); o.parent = root; o.matrix_parent_inverse = Matrix.Identity(4); return o
def cone(a, b, r, n=6): return R.p_cyl(a, b, r, n, r2=0.004)

# ---------- the Master (stage-1 style stand-in, 1.8 m; steel suit, yellow = yours) ----------
def master(loc, yaw=0.0):
    g = group("Master", loc, yaw)
    for s in (-1, 1):
        add(g, "Leg%d" % s, [R.p_box((-0.09, s * 0.06 - 0.07, 0.08), (0.07, s * 0.06 + 0.07, 0.86))], "m_dark")
        add(g, "Boot%d" % s, [R.p_box((-0.1, s * 0.06 - 0.08, 0), (0.14, s * 0.06 + 0.08, 0.1))], "m_steel")
        add(g, "Arm%d" % s, [R.p_cyl((0.0, s * 0.27, 1.42), (0.12, s * 0.25, 1.1), 0.055, 6), R.p_cyl((0.12, s * 0.25, 1.1), (0.34, s * 0.12, 1.16), 0.05, 6)], "m_steel")
    add(g, "Hips", [R.p_box((-0.12, -0.17, 0.82), (0.1, 0.17, 0.98))], "m_dark")
    add(g, "Torso", [R.p_box((-0.14, -0.22, 0.96), (0.13, 0.22, 1.48))], "m_steel")
    add(g, "Band", [R.p_box((-0.145, -0.225, 1.1), (0.135, 0.225, 1.16))], "m_yours")
    add(g, "Pack", [R.p_box((-0.34, -0.17, 1.0), (-0.14, 0.17, 1.45))], "m_steel_hi")
    add(g, "Neck", [R.p_cyl((0, 0, 1.48), (0, 0, 1.54), 0.07, 8)], "m_dark")
    add(g, "Helmet", [R.p_cyl((0, 0, 1.53), (0, 0, 1.75), 0.135, 8), R.p_cyl((0, 0, 1.75), (0, 0, 1.8), 0.11, 8)], "m_steel_hi")
    add(g, "Visor", [R.p_box((0.08, -0.1, 1.6), (0.14, 0.1, 1.68))], "m_visor")
    add(g, "Gun", [R.p_box((0.2, -0.04, 1.1), (0.78, 0.04, 1.2)), R.p_box((0.25, -0.03, 1.0), (0.33, 0.03, 1.1))], "m_dark")
    return g

# ---------- the Siphon s1 (tall hunch, 1.3 m body, lantern on a stalk ~1.5 m; +X forward) ----------
def siphon(loc, yaw=0.0, k=1.0):
    g = group("Siphon", loc, yaw); g.scale = (k, k, k)
    add(g, "Body", [hull([(-0.28, 0.16, 0.55, 0.95), (-0.12, 0.22, 0.5, 1.2), (0.08, 0.22, 0.55, 1.3), (0.24, 0.17, 0.7, 1.22), (0.32, 0.1, 0.82, 1.08)])], "gp_body")
    add(g, "Plates", [R.p_box((-0.2 + 0.14 * i, -0.2, 0.95 + 0.06 * i), (-0.08 + 0.14 * i, 0.2, 1.02 + 0.07 * i)) for i in range(3)], "gp_plate")
    add(g, "Spikes", [cone((-0.16 + 0.12 * i, 0.0, 1.18 + 0.04 * i), (-0.26 + 0.12 * i, 0.0, 1.36 + 0.03 * i), 0.035) for i in range(3)], "gp_recess")
    add(g, "Sack", [R.p_cyl((-0.44, 0, 0.72), (-0.44, 0, 1.12), 0.2, 8, r2=0.15)], "sack")
    add(g, "Strap", [R.p_box((-0.3, -0.21, 0.95), (-0.24, 0.21, 1.0))], "gp_cable")
    h0, h1, h2, h3 = Vector((0.3, 0, 0.98)), Vector((0.52, 0, 0.9)), Vector((0.64, 0, 0.68)), Vector((0.66, 0, 0.5))
    add(g, "Hose", [R.p_cyl(h0, h1, 0.06, 8), R.p_cyl(h1, h2, 0.055, 8), R.p_cyl(h2, h3, 0.05, 8, r2=0.035)], "gp_cable")
    add(g, "HoseRings", [R.p_cyl(h0.lerp(h1, t), h0.lerp(h1, t + 0.08), 0.07, 8) for t in (0.2, 0.55, 0.85)], "gp_iron")
    add(g, "Eyes", [R.p_box((0.27, s * 0.09 - 0.02, 1.08), (0.31, s * 0.09 + 0.02, 1.12)) for s in (-1, 1)], "gp_eye")
    s0, s1, s2 = Vector((0.0, 0, 1.28)), Vector((0.04, 0, 1.46)), Vector((0.2, 0, 1.52))
    add(g, "Stalk", [R.p_cyl(s0, s1, 0.018, 5), R.p_cyl(s1, s2, 0.016, 5)], "gp_iron")
    add(g, "Lantern", [R.p_cyl((0.22, 0, 1.36), (0.22, 0, 1.5), 0.055, 6)], "lantern")
    add(g, "Cage", [R.p_cyl((0.22, 0, 1.5), (0.22, 0, 1.54), 0.07, 6), R.p_cyl((0.22, 0, 1.33), (0.22, 0, 1.36), 0.07, 6)], "lant_cage")
    for s in (-1, 1):
        hip, knee, foot = Vector((-0.04, s * 0.13, 0.58)), Vector((0.12, s * 0.15, 0.3)), Vector((-0.02, s * 0.15, 0.02))
        add(g, "Thigh%d" % s, [R.p_cyl(hip, knee, 0.06, 6)], "gp_leg")
        add(g, "Rod%d" % s, [R.p_cyl(knee, foot, 0.03, 6)], "gp_rod")
        add(g, "Foot%d" % s, [R.p_box((foot.x - 0.08, foot.y - 0.06, 0), (foot.x + 0.12, foot.y + 0.06, 0.05))], "gp_hex")
    a0, a1, a2 = Vector((0.15, 0.2, 0.98)), Vector((0.32, 0.26, 0.78)), Vector((0.46, 0.22, 0.62))
    add(g, "Arm", [R.p_cyl(a0, a1, 0.035, 6), R.p_cyl(a1, a2, 0.028, 6)], "gp_rod")
    add(g, "Claw", [R.p_cyl(a2, a2 + Vector((0.08, s * 0.03, -0.08)), 0.012, 4) for s in (-1, 1)], "gp_rod")
    return g

# ---------- the Knocker s1 (block, 4 m tall, 2.5 m wide, armoured front, piston ram; +X forward) ----------
def knocker(loc, yaw=0.0):
    g = group("Knocker", loc, yaw)
    for s in (-1, 1):
        add(g, "Leg%d" % s, [R.p_box((-0.45, s * 0.75 - 0.32, 0.0), (0.35, s * 0.75 + 0.32, 1.35))], "gp_leg")
        add(g, "Knee%d" % s, [R.p_box((0.3, s * 0.75 - 0.22, 0.7), (0.48, s * 0.75 + 0.22, 1.0))], "gp_hex")
        add(g, "Foot%d" % s, [R.p_box((-0.55, s * 0.75 - 0.4, 0.0), (0.6, s * 0.75 + 0.4, 0.22))], "gp_iron")
    add(g, "Body", [R.p_box((-1.0, -1.25, 1.25), (1.0, 1.25, 4.0))], "kn_body")
    add(g, "Seams", [R.p_box((-1.02, -1.27, z), (1.02, 1.27, z + 0.06)) for z in (2.1, 3.0, 3.9)], "gp_recess")
    add(g, "Armour", [R.p_box((1.0, -1.32, 1.3), (1.34, 1.32, 3.05)), R.p_box((1.0, -1.1, 3.05), (1.22, 1.1, 3.3))], "kn_armour")
    add(g, "Rivets", [R.p_cyl((1.34, y, z), (1.39, y, z), 0.05, 6) for y in (-1.1, -0.55, 0, 0.55, 1.1) for z in (1.5, 2.2, 2.85)], "kn_rivet")
    add(g, "SlitBox", [R.p_box((0.95, -0.9, 3.38), (1.08, 0.9, 3.72))], "gp_iron")
    add(g, "Slit", [R.p_box((1.06, -0.75, 3.48), (1.1, 0.75, 3.6))], "kn_slit")
    add(g, "Spikes", [cone((x, y, 4.0), (x - 0.2, y, 4.45), 0.1) for x in (-0.6, 0.0, 0.6) for y in (-0.8, 0.8)], "gp_recess")
    add(g, "Sack", [R.p_cyl((-1.45, 0, 1.7), (-1.45, 0, 3.4), 0.55, 8, r2=0.42)], "sack")
    # the piston ram on its right side: cylinder + rod + hammer head
    add(g, "RamCyl", [R.p_cyl((-0.2, -1.55, 2.4), (0.9, -1.55, 2.4), 0.3, 8)], "gp_leg")
    add(g, "RamRod", [R.p_cyl((0.9, -1.55, 2.4), (1.6, -1.55, 2.4), 0.13, 8)], "gp_rod")
    add(g, "RamHead", [R.p_box((1.6, -1.85, 2.05), (2.0, -1.25, 2.75))], "gp_iron")
    add(g, "RamMount", [R.p_box((-0.3, -1.4, 2.1), (0.3, -1.25, 2.7))], "gp_iron")
    add(g, "LeftArm", [R.p_cyl((0.2, 1.35, 3.2), (0.8, 1.55, 2.2), 0.2, 6), R.p_cyl((0.8, 1.55, 2.2), (1.1, 1.5, 1.4), 0.16, 6)], "gp_leg")
    return g

# ---------- the Seizer (option B giant: ~9.5 m tall, 5 m wide, 9 m long, long body + high hump; +X forward) ----------
def seizer(loc, yaw=0.0):
    g = group("Seizer", loc, yaw)
    for sx in (-3.0, 2.6):
        for sy in (-1.9, 1.9):
            add(g, "Leg%d%d" % (sx, sy), [R.p_box((sx - 0.7, sy - 0.6, 0.3), (sx + 0.7, sy + 0.6, 2.8))], "gp_leg")
            add(g, "Foot%d%d" % (sx, sy), [R.p_box((sx - 1.0, sy - 0.85, 0.0), (sx + 1.1, sy + 0.85, 0.35))], "gp_iron")
            add(g, "Rod%d%d" % (sx, sy), [R.p_cyl((sx, sy * 1.25, 1.0), (sx, sy * 1.25, 3.2), 0.18, 8)], "gp_rod")
    add(g, "Body", [R.p_box((-4.5, -2.5, 2.6), (4.5, 2.5, 6.0))], "kn_body")
    add(g, "Seams", [R.p_box((x, -2.53, 2.6), (x + 0.12, 2.53, 6.0)) for x in (-3.0, -1.0, 1.0, 3.0)], "gp_recess")
    add(g, "Hump", [R.p_box((-0.6, -2.0, 6.0), (4.2, 2.0, 7.8))], "kn_body")
    add(g, "Heads", [R.p_box((-0.4 + 1.2 * i, -1.6, 7.8), (0.6 + 1.2 * i, 1.6, 8.9 + 0.2 * (i % 2))) for i in range(4)], "kn_armour")
    add(g, "Stacks", [R.p_cyl((-0.1 + 1.2 * i, 0, 8.9), (-0.3 + 1.2 * i, 0, 9.6), 0.22, 8) for i in range(4)], "gp_iron")
    add(g, "Armour", [R.p_box((4.5, -2.6, 4.2), (4.9, 2.6, 6.1)), R.p_box((4.2, -2.1, 6.0), (4.5, 2.1, 7.6))], "kn_armour")
    add(g, "Rivets", [R.p_cyl((4.9, y, z), (4.96, y, z), 0.07, 6) for y in (-2.2, -1.1, 0, 1.1, 2.2) for z in (4.5, 5.2, 5.8)], "kn_rivet")
    # the firebox: door at chest height or lower, the brightest thing on the body (violet, PROPOSED #A86CFF)
    add(g, "FireFrame", [R.p_box((4.5, -1.3, 2.4), (4.85, 1.3, 4.3))], "sz_frame")
    add(g, "Firebox", [R.p_box((4.84, -1.0, 2.65), (4.9, 1.0, 4.05))], "sz_fire")
    add(g, "Grate", [R.p_box((4.9, y - 0.05, 2.65), (4.96, y + 0.05, 4.05)) for y in (-0.6, -0.2, 0.2, 0.6)], "sz_frame")
    for s_ in (-1, 1):                                     # hooked grabbing arms
        a0, a1, a2 = Vector((3.2, s_ * 2.7, 5.4)), Vector((5.2, s_ * 3.0, 4.2)), Vector((6.2, s_ * 2.6, 2.2))
        add(g, "Arm%d" % s_, [R.p_cyl(a0, a1, 0.35, 8), R.p_cyl(a1, a2, 0.28, 8)], "gp_leg")
        add(g, "Hook%d" % s_, [R.p_cyl(a2, a2 + Vector((0.7, -s_ * 0.5, -0.5)), 0.16, 6), R.p_cyl(a2, a2 + Vector((-0.2, -s_ * 0.7, -0.6)), 0.14, 6)], "gp_hex")
    add(g, "Sacks", [R.p_cyl((-4.9, y, 3.4), (-4.9, y, 5.4), 0.7, 8, r2=0.5) for y in (-1.4, 1.4)], "sack")
    return g

# ---------- ground, wall, sky ----------
def ground(cx, cy, thaw_r, frost_size=90, thaw_center=None):
    R.obj("G_frost", [R.p_box((cx - frost_size, cy - frost_size, -0.06), (cx + frost_size, cy + frost_size, 0))], "frost")
    tc = Vector(thaw_center or (cx, cy, 0)); random.seed(4); n = 48
    ring = [(tc.x + (thaw_r + random.uniform(-0.6, 0.6)) * math.cos(2 * math.pi * i / n), tc.y + (thaw_r + random.uniform(-0.6, 0.6)) * math.sin(2 * math.pi * i / n)) for i in range(n)]
    def disc(rs, z, key, name):
        v = [(tc.x, tc.y, z)] + [(tc.x + (x - tc.x) * rs, tc.y + (y - tc.y) * rs, z) for x, y in ring]
        f = [(0, 1 + i, 1 + (i + 1) % n) for i in range(n)]
        R.obj(name, [(v, f)], key)
    disc(1.0, 0.004, "damp", "G_damp"); disc(0.93, 0.008, "thaw", "G_thaw")
    for i in range(60):                                   # frost crust bits just past the line
        a = random.uniform(0, 2 * math.pi); r = thaw_r + random.uniform(0.3, 3.0); x, y = tc.x + r * math.cos(a), tc.y + r * math.sin(a)
        R.obj("G_shard", [cone((x, y, 0), (x + random.uniform(-0.05, 0.05), y, random.uniform(0.05, 0.16)), 0.04, 5)], "frost_hi")

def gasket_wall(x0, x1, y, h=4.0):
    for i, x in enumerate(range(int(x0), int(x1), 2)):
        R.obj("W_stone", [R.p_box((x, y - 0.6, 0), (x + 1.96, y + 0.6, 0.8))], "stone" if i % 2 else "stone_dk")
        R.obj("W_steel", [R.p_box((x, y - 0.25, 0.8), (x + 1.96, y + 0.25, h))], "wall")
        R.obj("W_band", [R.p_box((x, y - 0.27, 1.0), (x + 1.96, y + 0.27, 1.2))], "m_yours")

def world(top, strength):
    w = bpy.context.scene.world or bpy.data.worlds.new("W"); bpy.context.scene.world = w; w.use_nodes = True
    bg = w.node_tree.nodes["Background"]; bg.inputs["Color"].default_value = (*R.lin(top)[:3], 1); bg.inputs["Strength"].default_value = strength

def sun(energy, elev, azim, color="#FFFFFF"):
    for o in [o for o in bpy.data.objects if o.name.startswith("Sun")]: bpy.data.objects.remove(o)
    l = bpy.data.lights.new("Sun", "SUN"); l.energy = energy; l.angle = math.radians(2); l.color = R.lin(color)[:3]
    o = bpy.data.objects.new("Sun", l); bpy.context.scene.collection.objects.link(o)
    o.rotation_euler = (math.radians(90 - elev), 0, math.radians(azim))

def point(name, loc, color, energy, radius=0.1):
    l = bpy.data.lights.new(name, "POINT"); l.energy = energy; l.color = R.lin(color)[:3]; l.shadow_soft_size = radius
    o = bpy.data.objects.new(name, l); bpy.context.scene.collection.objects.link(o); o.location = loc; return o

def light_at(objname, color, energy, off=(0, 0, 0.2)):
    bpy.context.view_layer.update(); o = bpy.data.objects[objname]
    ws = [o.matrix_world @ v.co for v in o.data.vertices]; c = sum(ws, Vector()) / len(ws)
    return point("L_" + objname, c + Vector(off), color, energy)

def iso_cam(tgt, ortho):
    p, yw = math.radians(35), math.radians(45)
    d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    c = R.cam("C_iso", tuple(Vector(tgt) - d * 200), look=tgt, ortho=ortho); c.data.clip_end = 2000; return c

def shot(cam, path, w, h):
    sc = bpy.context.scene; sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = path; bpy.ops.render.render(write_still=True); print("WROTE", path)

def depth_pass(cam, path, near, far):
    sc = bpy.context.scene
    m = bpy.data.materials.new("FL_depth"); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    cd = nt.nodes.new("ShaderNodeCameraData"); mr = nt.nodes.new("ShaderNodeMapRange"); em = nt.nodes.new("ShaderNodeEmission")
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    mr.inputs["From Min"].default_value = near; mr.inputs["From Max"].default_value = far
    mr.inputs["To Min"].default_value = 1.0; mr.inputs["To Max"].default_value = 0.06
    nt.links.new(cd.outputs["View Z Depth"], mr.inputs["Value"]); nt.links.new(mr.outputs["Result"], em.inputs["Color"])
    nt.links.new(em.outputs[0], out.inputs["Surface"])
    sc.view_layers[0].material_override = m
    for o in bpy.data.objects:
        if o.type == "LIGHT": o.hide_render = True
    world("#000000", 0.0)
    shot(cam, path, sc.render.resolution_x, sc.render.resolution_y)

# ================= build =================
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64
sc.view_settings.view_transform = "AgX"

if WHO == "glowplug":
    ground(0, 0, 6.0, thaw_center=(-3.0, -2.0, 0)); gasket_wall(-12, 12, 9.0)
    master((-2.2, -1.6, 0), 20)
    gpk = 3.0 / 1.8                                       # option B: 3 m long (A was 2.5)
    gp = glowplug("GP", (1.2, 0.6, 0.6), 200, 9, "crouch", "tell", 3)    # in the tell, facing the Master
    gp.scale = (gpk, gpk, gpk); gp.location.z = 0.3 * gpk
    finish_materials(); light_at("GP_Tip", "#FF7040", 120)
    tgt, ortho = (0, 0, 0.8), 11
    hero_loc, hero_look, near, far = (5.2, -5.0, 1.5), (-0.1, -0.1, 0.9), 2.5, 15
elif WHO == "siphon":
    ground(0, 0, 6.0, thaw_center=(-3.0, -2.0, 0)); gasket_wall(-12, 12, 9.0)
    master((-1.9, -1.4, 0), 25)
    siphon((0.6, 0.4, 0), 205); siphon((2.4, 2.2, 0), 230); siphon((-0.3, 3.0, 0), 250)   # three: it is the swarm
    finish_materials()
    for i, nm in enumerate([o.name for o in bpy.data.objects if o.name.endswith("_Lantern")]): bpy.data.objects[nm].name = "Lant%d" % i
    for nm in [o.name for o in bpy.data.objects if o.name.startswith("Lant")]: light_at(nm, "#FFB04A", 25, (0, 0, 0))
    tgt, ortho = (0.2, 0.6, 0.8), 9
    hero_loc, hero_look, near, far = (4.2, -3.8, 1.4), (0.0, 0.4, 0.8), 2.0, 13
elif WHO == "knocker":
    ground(0, 0, 7.0, thaw_center=(-4.0, -3.0, 0)); gasket_wall(-14, 14, 10.0)
    master((-3.4, -2.8, 0), 30)
    kn = knocker((1.8, 1.4, 0), 215); kn.scale = (1.2, 1.2, 1.25)    # option B: 5 m tall, 3 m wide
    finish_materials(); light_at("Knocker_Slit", "#FF3B2E", 400, (0.0, 0.0, 0.0))
    tgt, ortho = (0.4, 0.6, 2.2), 17
    hero_loc, hero_look, near, far = (-3.0, -9.5, 1.5), (0.0, 0.0, 2.5), 4.0, 26
elif WHO == "seizer":   # the giant pushes through a gap between two of the Master's machines; the Master in front
    ground(0, 0, 9.0, thaw_center=(-6.0, -5.0, 0)); gasket_wall(-20, 20, 16.0, 4.0)
    for y in (-5.2, 5.2):                                  # two 3 m machines with a gap between
        R.obj("B_mach", [R.p_box((2.0, y - 2.2, 0), (6.0, y + 2.2, 3.0))], "m_steel")
        R.obj("B_band", [R.p_box((1.98, y - 2.22, 2.3), (6.02, y + 2.22, 2.5))], "m_yours")
    seizer((5.0, 0.0, 0), 180)                             # facing -X, through the gap toward the Master
    master((-3.5, -1.5, 0), 20)
    siphon((5.6, 1.2, 6.0), 180, 1.0); siphon((3.4, -1.0, 7.8), 160, 1.0)   # Siphons riding the hump, lanterns lit
    finish_materials(); light_at("Seizer_Firebox", "#A86CFF", 1500, (-0.6, 0, 0))
    for nm in [o.name for o in bpy.data.objects if o.name.endswith("_Lantern")]: light_at(nm, "#FFB04A", 25, (0, 0, 0))
    tgt, ortho = (1.5, 0.0, 3.5), 24
    hero_loc, hero_look, near, far = (-7.0, -15.0, 1.6), (3.0, 0.5, 4.2), 7, 32
else:  # the nest: crater rim, tents on scrap poles, one stolen fire, lanterns, Siphons, the herald Knocker; the Master far left for scale
    ground(0, 0, 5.0, thaw_center=(-14.0, -10.0, 0))
    random.seed(11)
    for i in range(36):                                   # crater rim: heaped rubble and scrap
        a = 2 * math.pi * i / 36; r = 8.0 + random.uniform(-0.4, 0.4); x, y = r * math.cos(a), r * math.sin(a)
        h = random.uniform(0.6, 1.3); w = random.uniform(0.8, 1.4)
        o = R.obj("N_rim", [R.p_box((-w, -0.7, 0), (w, 0.7, h))], "rim" if i % 3 else "stone_dk"); o.location = (x, y, 0); o.rotation_euler = (0, random.uniform(-0.2, 0.2), a + math.pi / 2)
    R.obj("N_floor", [R.p_cyl((0, 0, -0.02), (0, 0, 0.012), 7.6, 24)], "damp")
    for (x, y, rr, hh) in ((-3.2, 1.8, 1.6, 2.4), (2.4, 2.9, 1.9, 2.8), (3.1, -2.4, 1.4, 2.2), (-2.4, -3.0, 1.5, 2.3)):
        R.obj("N_tent", [R.p_cyl((x, y, 0), (x, y, hh), rr, 5, r2=0.08)], "tent")
        R.obj("N_patch", [R.p_box((x + rr * 0.3, y - 0.4, 0.4), (x + rr * 0.75, y + 0.4, 1.1))], "patch")
        R.obj("N_pole", [R.p_cyl((x, y, hh - 0.3), (x + 0.3, y + 0.2, hh + 1.0), 0.06, 5)], "m_dark")
    R.obj("N_pit", [R.p_cyl((0, 0, 0), (0, 0, 0.3), 1.1, 10)], "gp_iron")
    R.obj("N_fire", [R.p_cyl((0, 0, 0.3), (0, 0, 0.38), 0.85, 10)], "fire")
    R.obj("N_flame", [cone((0.1 * i, 0.12 * (i % 2), 0.35), (0.12 * i, 0.1 * (i % 2), 1.4 + 0.3 * (i % 2)), 0.28, 6) for i in (-2, 0, 2)], "flame")
    for i in range(7):                                    # lanterns on poles round the rim
        a = 2 * math.pi * i / 7 + 0.3; x, y = 7.2 * math.cos(a), 7.2 * math.sin(a)
        R.obj("N_lpole", [R.p_cyl((x, y, 0), (x, y, 2.6), 0.05, 5)], "m_dark")
        R.obj("N_lant%d" % i, [R.p_cyl((x, y, 2.6), (x, y, 2.85), 0.09, 6)], "lantern")
    for (x, y, yw) in ((-1.5, 4.8, 250), (4.6, 0.6, 170), (-4.6, -0.4, 10), (0.6, -4.7, 100)): siphon((x, y, 0), yw)
    knocker((-8.6, -4.6, 0), 225)                         # the herald Knocker guards the way in
    master((-14.0, -10.0, 0), 35)
    finish_materials()
    point("L_fire", (0, 0, 1.6), "#FF7A2E", 2500, 0.6)
    for i in range(7): light_at("N_lant%d" % i, "#FFB04A", 60, (0, 0, 0))
    light_at("Knocker_Slit", "#FF3B2E", 300, (0, 0, 0))
    tgt, ortho = (-3.5, -2.5, 1.0), 34
    hero_loc, hero_look, near, far = (-15.0, -17.0, 7.5), (-1.5, -1.0, 0.5), 8, 40

# ---- 1. game iso camera, day state ----
world("#B3B2AC", 0.85); sun(3.0, 40, 200)
shot(iso_cam(tgt, ortho), P("iso"), 1200, 800)
# ---- 2. hero shot at dusk (palette dusk: top #48556E, horizon #A97B63, sun #E08A5A low) ----
world("#6A7088", 0.95); sun(4.0, 12, 150, "#E08A5A")
fl = bpy.data.lights.new("Fill", "SUN"); fl.energy = 0.9; fl.color = R.lin("#8FA2C8")[:3]
flo = bpy.data.objects.new("Fill", fl); bpy.context.scene.collection.objects.link(flo); flo.rotation_euler = (math.radians(55), 0, math.radians(-30))
hero = R.cam("C_hero", hero_loc, look=hero_look, lens=35); hero.data.clip_end = 2000
shot(hero, P("hero"), 1344, 768)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "FL_%s_scene_%s.blend" % (WHO, VER)))
# ---- 3. depth for the paint-over (not saved into the blend) ----
depth_pass(hero, P("hero_depth"), near, far)
print("DONE", OUT)
