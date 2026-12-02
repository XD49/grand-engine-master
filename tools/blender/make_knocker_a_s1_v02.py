"""Knocker A stage 1 model v02 (director 12-03 CHANGE: move the giant right arm out so it clears the body and the right leg).
v02 = v01 with the hammer arm centre 1.78 m out (was 1.18 m): the block clears the right leg by 0.15 m, the shaft and collar
clear the frame by 0.44 m (see reports/board/img/Art - Knocker A overlap check v01.png), + a riveted shoulder bracket to the yoke.
Everything else as v01:
Knocker A stage 1 model v01 (DECIDED 12-03: one giant hammer arm, claw arm kept). Office Art Director, 2026-12-03.
Built from the Knocker A refined v01 build guide (reports/board/img/Art - Knocker A refined v01.png): size B, ~5.3 m to the
shoulder spikes, slit ~3.1 m up, hammer arm on its RIGHT as tall as the body with a ~1.4 m spiked block resting on the
ground, piston shaft ~0.8 m thick, thin two-pin claw arm on its LEFT reaching the knee, front plate from the hood rim to the
knees (~1.4 m wide, riveted, torn lower edge), dark round hood with one thin red slit, open frame back (the weak side),
sack + junk (rods, a small wheel) strapped high on the back, short thick banded legs, wide stance.
+X forward, +Y = its left, Z up. Flat palette colours (stepped noise for the painted PS2 feel); one light only, the slit.
Renders (Eevee + ray tracing, never Cycles), ortho, the Master (1.8 m, no gun) beside it:
  KnA_s1_{front,side,back,threeq}_v02.png  + KnA_s1_turnaround_v02.png (the four side by side, made in Blender's own
  compositor-free way: four renders, joined by tools/art2d afterwards).
Saves ArtSource/Creatures/Knocker/PH_KnockerA_s1_v02.blend (+ .fbx beside it, NOT in GrandEngine/Assets).
Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_knocker_a_s1_v02.py
"""
import bpy, math, os, sys, random
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R

VER = "v02"
DIR = os.path.join(R.ROOT, "ArtSource", "Creatures", "Knocker")
BLEND = os.path.join(DIR, "PH_KnockerA_s1_%s.blend" % VER)
RDIR = os.path.join(DIR, "renders", "s1A_" + VER)
if os.path.exists(BLEND) or os.path.exists(RDIR):
    sys.exit("exists: bump VER, never overwrite")
os.makedirs(RDIR)

R.PAL.update(
    kn_body="#7A3A2E", kn_worn="#8A4A3A", kn_rust="#A45A3C", kn_recess="#4A2620", kn_plate="#6A2E28", kn_hood="#2A1A1C",
    kn_rivet="#8A6A5A", kn_slit="#FF3B2E", kn_steel="#4C4F57", kn_shaft="#5C5852", kn_iron="#3E3A40", sack="#6E5A44",
    sack_hi="#8C7656", strap="#4A2620", m_steel="#6B6E78", m_steel_hi="#8E9199", m_dark="#4C4F57", m_yours="#F2B226",
    floor="#383838")
EMIT = {"kn_slit": 14.0}
METAL = {"kn_steel", "kn_shaft", "kn_rivet", "kn_iron", "m_steel", "m_steel_hi", "m_dark"}


def finish_materials():
    for key, m in R.MATS.items():
        m.use_nodes = True; nt = m.node_tree; ns = nt.nodes; bsdf = ns.get("Principled BSDF")
        col = list(m.diffuse_color)
        bsdf.inputs["Roughness"].default_value = 0.4 if key in ("kn_shaft", "m_steel_hi") else 0.8
        if key in METAL: bsdf.inputs["Metallic"].default_value = 0.55
        if key in EMIT:
            bsdf.inputs["Base Color"].default_value = col; bsdf.inputs["Emission Color"].default_value = col
            bsdf.inputs["Emission Strength"].default_value = EMIT[key]; continue
        noise = ns.new("ShaderNodeTexNoise"); noise.inputs["Scale"].default_value = 3.0; noise.inputs["Detail"].default_value = 2.0
        ramp = ns.new("ShaderNodeValToRGB"); ramp.color_ramp.interpolation = "CONSTANT"     # stepped, painted PS2 feel
        ramp.color_ramp.elements[0].color = [c * 0.82 for c in col[:3]] + [1]
        ramp.color_ramp.elements[1].color = [min(1, c * 1.12) for c in col[:3]] + [1]
        nt.links.new(noise.outputs["Fac"], ramp.inputs["Fac"]); nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])


def group(name, loc=(0, 0, 0)):
    g = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(g); g.location = loc; return g
def add(g, nm, parts, key):
    o = R.obj(g.name + "_" + nm, parts, key); o.parent = g; o.matrix_parent_inverse = Matrix.Identity(4); return o
def cyl(a, b, r, n=8, r2=None): return R.p_cyl(a, b, r, n, r2)
def cone(a, b, r, n=6): return R.p_cyl(a, b, r, n, r2=0.01)
def box(a, b): return R.p_box(a, b)
def ring(c, axis, ro, ri, w, n=12): return R.p_ring(c, axis, ro, ri, w, n)


def ellipsoid(c, rx, ry, rz, nu=10, nv=6, lump=0.0, seed=1):
    """low-poly lumpy ellipsoid (the sack)"""
    rnd = random.Random(seed)
    v = [(c[0], c[1], c[2] - rz)]
    for j in range(1, nv):
        ph = math.pi * j / nv - math.pi / 2
        for i in range(nu):
            th = 2 * math.pi * i / nu; k = 1 + rnd.uniform(-lump, lump)
            v.append((c[0] + k * rx * math.cos(ph) * math.cos(th), c[1] + k * ry * math.cos(ph) * math.sin(th), c[2] + k * rz * math.sin(ph)))
    v.append((c[0], c[1], c[2] + rz)); top = len(v) - 1
    f = [(0, 1 + (i + 1) % nu, 1 + i) for i in range(nu)]
    for j in range(nv - 2):
        a, b = 1 + j * nu, 1 + (j + 1) * nu
        f += [(a + i, a + (i + 1) % nu, b + (i + 1) % nu, b + i) for i in range(nu)]
    a = 1 + (nv - 2) * nu
    f += [(a + i, a + (i + 1) % nu, top) for i in range(nu)]
    return v, f


def prism_x(poly_yz, x0, x1):
    """a flat plate: polygon in the YZ plane, extruded from x0 to x1 (convex or star-shaped around its first point is fine
    for an n-gon face; used for the torn front plate)"""
    n = len(poly_yz)
    v = [(x0, y, z) for y, z in poly_yz] + [(x1, y, z) for y, z in poly_yz]
    f = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f


def knocker_a():
    g = group("KnockerA")
    # --- legs: short, thick, banded plates, wide stance ---
    for s in (-1, 1):
        y = s * 0.55
        add(g, "Foot%d" % s, [box((-0.45, y - 0.38, 0), (0.55, y + 0.38, 0.26))], "kn_iron")
        add(g, "Toes%d" % s, [cone((0.55, y + d, 0.12), (0.8, y + d, 0.06), 0.09, 5) for d in (-0.22, 0, 0.22)], "kn_iron")
        add(g, "Shin%d" % s, [cyl((0, y, 0.24), (0.02, y, 0.72), 0.33, 8, 0.3)], "kn_body")
        add(g, "Thigh%d" % s, [cyl((0.02, y, 0.72), (-0.04, y, 1.12), 0.3, 8, 0.33)], "kn_plate")
        add(g, "Bands%d" % s, [ring((0.0, y, z), "z", 0.37, 0.28, 0.1, 8) for z in (0.38, 0.6, 0.92)], "kn_worn")
        add(g, "Knee%d" % s, [box((0.24, y - 0.2, 0.62), (0.42, y + 0.2, 0.86))], "kn_rust")
    # --- pelvis + open frame torso (the bare back is the weak side) ---
    add(g, "Pelvis", [box((-0.55, -0.75, 1.05), (0.45, 0.75, 1.38))], "kn_iron")
    add(g, "Core", [cyl((-0.1, 0, 1.3), (-0.1, 0, 3.0), 0.5, 8, 0.58)], "kn_recess")
    bars = []
    for i in range(10):
        t = 2 * math.pi * (i + 0.5) / 10
        bars.append(cyl((-0.1 + 0.68 * math.cos(t), 0.72 * math.sin(t), 1.3), (-0.1 + 0.74 * math.cos(t), 0.8 * math.sin(t), 2.98), 0.06, 5))
    add(g, "FrameBars", bars, "kn_body")
    add(g, "FrameHoops", [ring((-0.1, 0, z), "z", 0.86, 0.72, 0.12, 12) for z in (1.45, 2.05, 2.65)], "kn_worn")
    add(g, "BackPipes", [cyl((-0.78, y, 1.35), (-0.82, y, 2.9), 0.07, 6) for y in (-0.3, 0.05, 0.38)], "kn_steel")
    add(g, "Yoke", [box((-0.75, -0.95, 2.9), (0.55, 0.95, 3.3))], "kn_plate")
    add(g, "YokeRivets", [cyl((0.55, y, 3.1), (0.6, y, 3.1), 0.045, 6) for y in (-0.8, -0.4, 0.4, 0.8)], "kn_rivet")
    # --- head: dark round hood, one thin red slit ~3.1 m up ---
    add(g, "Hood", [cyl((0.35, 0, 2.72), (0.35, 0, 3.42), 0.56, 10, 0.5), cyl((0.35, 0, 3.42), (0.3, 0, 3.62), 0.5, 10, 0.18)], "kn_hood")
    add(g, "HoodRim", [ring((0.35, 0, 2.76), "z", 0.62, 0.5, 0.1, 10)], "kn_iron")
    add(g, "Slit", [box((0.83, -0.28, 3.07), (0.9, 0.28, 3.15))], "kn_slit")
    # --- front plate: hood rim to knees, ~1.4 m wide, riveted, torn lower edge, leaning out a little ---
    torn = [(-0.7, 2.78), (0.7, 2.78), (0.72, 1.55), (0.55, 1.1), (0.38, 1.28), (0.18, 0.92), (-0.02, 1.16),
            (-0.22, 0.84), (-0.42, 1.08), (-0.6, 0.9), (-0.72, 1.3)]
    plate = prism_x([(y, z) for y, z in torn], 0.86, 0.96)
    lean = lambda p: (p[0] + 0.1 * (2.78 - p[2]) / 1.9, p[1], p[2])
    plate = ([lean(p) for p in plate[0]], plate[1])
    add(g, "FrontPlate", [plate], "kn_plate")
    add(g, "PlateRivets", [cyl(lean((0.96, y, z)), lean((1.0, y, z)), 0.045, 6) for y in (-0.55, -0.18, 0.18, 0.55) for z in (2.6, 2.1, 1.6)], "kn_rivet")
    add(g, "PlateHinge", [cyl((0.9, -0.62, 2.8), (0.9, 0.62, 2.8), 0.06, 6)], "kn_iron")
    # --- hammer arm on its RIGHT (-Y): as tall as the body, block resting on the ground ---
    ya = -1.78  # v02: was -1.18 (block sat 0.45 m inside the right leg)
    # v02: shoulder bracket from the yoke out to the moved shoulder, so the arm doesn't float
    add(g, "ShoulderBracket", [box((-0.3, -1.38, 3.0), (0.3, -0.85, 4.3))], "kn_iron")
    add(g, "BracketRivets", [cyl((0.3, y, z), (0.35, y, z), 0.045, 6) for y in (-1.25, -0.98) for z in (3.2, 3.7, 4.15)], "kn_rivet")
    add(g, "Shoulder", [cyl((0.0, ya, 4.15), (0.0, ya, 4.7), 0.52, 10, 0.46)], "kn_plate")
    add(g, "ShoulderSpikes", [cone((0.0 + dx, ya + dy, 4.65), (0.0 + dx * 1.3, ya + dy * 1.3, 5.3 - abs(dx)), 0.12, 6)
                              for dx, dy in ((0.0, 0.0), (0.3, -0.15), (-0.32, -0.12), (0.1, 0.32))], "kn_iron")
    add(g, "ShoulderBands", [ring((0.0, ya, z), "z", 0.56, 0.44, 0.1, 10) for z in (4.25, 4.55)], "kn_worn")
    add(g, "Housing", [cyl((0.05, ya, 4.15), (0.08, ya, 2.75), 0.42, 10, 0.4)], "kn_body")
    add(g, "HousingBands", [ring((0.07, ya, z), "z", 0.47, 0.36, 0.12, 10) for z in (3.85, 3.3, 2.85)], "kn_worn")
    add(g, "Shaft", [cyl((0.08, ya, 2.8), (0.1, ya, 1.35), 0.4, 10)], "kn_shaft")
    add(g, "ShaftCollar", [ring((0.1, ya, 1.45), "z", 0.48, 0.36, 0.14, 10)], "kn_iron")
    add(g, "Brace", [box((-0.45, -1.0, 2.95), (0.4, -0.72, 4.05)), box((-0.3, -0.95, 4.0), (0.3, -0.7, 4.35))], "kn_iron")
    add(g, "Chain", [ring((0.2 + 0.0 * k, -0.85, 2.7 - 0.16 * k), "x" if k % 2 else "y", 0.09, 0.05, 0.03, 6) for k in range(6)], "kn_steel")
    add(g, "Hammer", [box((-0.6, ya - 0.7, 0.0), (0.8, ya + 0.7, 1.4))], "kn_plate")
    add(g, "HammerBand", [box((-0.62, ya - 0.72, 0.6), (0.82, ya + 0.72, 0.78))], "kn_worn")
    hs = []
    for (cx, cy, cz, dx, dy, dz) in [(0.8, ya + yy, zz, 0.38, 0, 0) for yy in (-0.4, 0.4) for zz in (0.35, 1.05)] + \
            [(-0.6, ya + yy, zz, -0.38, 0, 0) for yy in (-0.4, 0.4) for zz in (0.35, 1.05)] + \
            [(xx, ya - 0.7, zz, 0, -0.38, 0) for xx in (-0.25, 0.45) for zz in (0.35, 1.05)] + \
            [(xx, ya + yy, 1.4, 0, 0, 0.32) for xx in (-0.3, 0.5) for yy in (-0.35, 0.35)]:
        hs.append(cone((cx, cy, cz), (cx + dx, cy + dy, cz + dz), 0.12, 6))
    add(g, "HammerSpikes", hs, "kn_iron")
    add(g, "HammerRivets", [cyl((0.8, ya + yy, zz), (0.85, ya + yy, zz), 0.05, 6) for yy in (-0.5, 0, 0.5) for zz in (0.2, 1.22)], "kn_rivet")
    # --- claw arm on its LEFT (+Y): thin, two-pin claw, reaches the knee ---
    s0, e, w = Vector((0.05, 1.0, 3.05)), Vector((0.2, 1.18, 2.15)), Vector((0.32, 1.16, 1.15))
    add(g, "ClawShoulder", [cyl((0.05, 0.88, 3.05), (0.05, 1.12, 3.05), 0.2, 8)], "kn_iron")
    add(g, "UpperArm", [cyl(s0, e, 0.12, 6)], "kn_body")
    add(g, "Forearm", [cyl(e, w, 0.09, 6)], "kn_steel")
    add(g, "Wrist", [ring((w.x, w.y, w.z + 0.05), "z", 0.15, 0.07, 0.1, 8)], "kn_iron")
    add(g, "ClawPins", [cyl(w, w + Vector((0.18, 0, -0.18)), 0.05, 5), cyl(w + Vector((0.18, 0, -0.18)), w + Vector((0.12, 0, -0.42)), 0.04, 5, 0.01),
                        cyl(w, w + Vector((-0.18, 0, -0.18)), 0.05, 5), cyl(w + Vector((-0.18, 0, -0.18)), w + Vector((-0.12, 0, -0.42)), 0.04, 5, 0.01)], "kn_iron")
    # --- sack + junk strapped high on the back ---
    add(g, "Sack", [ellipsoid((-0.75, 0.3, 3.65), 0.9, 1.05, 0.68, 12, 7, 0.07, 3)], "sack")
    add(g, "SackTop", [ellipsoid((-0.7, 0.45, 4.15), 0.5, 0.55, 0.3, 10, 5, 0.1, 7)], "sack_hi")
    add(g, "Straps", [ring((-0.75, y, 3.65), "y", 0.95 - 0.25 * abs(y - 0.3), 0.88 - 0.25 * abs(y - 0.3), 0.14, 12) for y in (-0.2, 0.8)], "strap")
    add(g, "Rods", [cyl((-0.9, 0.2, 3.9), (-1.2, 0.35, 4.95), 0.06, 6), cyl((-0.6, 0.6, 3.9), (-0.45, 0.8, 4.85), 0.05, 6),
                    cyl((-1.1, -0.2, 3.8), (-1.5, -0.3, 4.6), 0.05, 6)], "kn_steel")
    add(g, "Wheel", [ring((-0.85, 1.05, 4.55), "y", 0.38, 0.3, 0.08, 12)] +
        [cyl((-0.85, 1.05, 4.55), (-0.85 + 0.32 * math.cos(t), 1.05, 4.55 + 0.32 * math.sin(t)), 0.025, 4) for t in (0, 1.05, 2.1, 3.14, 4.19, 5.24)], "kn_iron")
    add(g, "BackSpikes", [cone((-0.5, y, 3.2), (-0.75, y * 1.1, 3.75), 0.09, 5) for y in (-0.7, 0.7)], "kn_iron")
    return g


def master(loc, yaw=0.0):
    """The Master, 1.8 m stand-in (no gun): bolted steel, round helmet, the yellow/black band."""
    g = group("Master", loc); g.rotation_euler = (0, 0, math.radians(yaw))
    for s in (-1, 1):
        add(g, "Leg%d" % s, [box((-0.09, s * 0.08 - 0.07, 0.08), (0.07, s * 0.08 + 0.07, 0.86))], "m_dark")
        add(g, "Boot%d" % s, [box((-0.1, s * 0.08 - 0.08, 0), (0.14, s * 0.08 + 0.08, 0.1))], "m_steel")
        add(g, "Arm%d" % s, [cyl((0.0, s * 0.27, 1.42), (0.03, s * 0.29, 0.95), 0.055, 6)], "m_steel")
    add(g, "Hips", [box((-0.12, -0.17, 0.82), (0.1, 0.17, 0.98))], "m_dark")
    add(g, "Torso", [box((-0.14, -0.22, 0.96), (0.13, 0.22, 1.48))], "m_steel")
    add(g, "Band", [box((-0.145, -0.225, 1.2), (0.135, 0.225, 1.28))], "m_yours")
    add(g, "BandBlack", [box((-0.146, -0.226 + i * 0.09, 1.199), (0.136, -0.226 + i * 0.09 + 0.045, 1.281)) for i in range(5)], "m_dark")
    add(g, "Neck", [cyl((0, 0, 1.48), (0, 0, 1.54), 0.07, 8)], "m_dark")
    add(g, "Helmet", [cyl((0, 0, 1.53), (0, 0, 1.75), 0.135, 8), cyl((0, 0, 1.75), (0, 0, 1.8), 0.11, 8)], "m_steel_hi")
    return g


def stats(root):
    v = t = 0; area = 0.0
    for o in root.children:
        if o.type == "MESH":
            v += len(o.data.vertices); t += sum(len(p.vertices) - 2 for p in o.data.polygons); area += sum(p.area for p in o.data.polygons)
    return v, t, area


# ================= build =================
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64
sc.view_settings.view_transform = "AgX"
sc.render.film_transparent = False

K = knocker_a()
M = master((0.0, 2.6, 0.0))
R.obj("Floor", [box((-30, -30, -0.05), (30, 30, 0))], "floor")
finish_materials()

w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs["Color"].default_value = (*R.lin("#2C3650")[:3], 1); bg.inputs["Strength"].default_value = 0.9
def sun(name, energy, elev, azim, color):
    l = bpy.data.lights.new(name, "SUN"); l.energy = energy; l.angle = math.radians(3); l.color = R.lin(color)[:3]
    o = bpy.data.objects.new(name, l); sc.collection.objects.link(o); o.rotation_euler = (math.radians(90 - elev), 0, math.radians(azim))
sun("Key", 3.2, 40, 60, "#FFF1E0")     # from the front-left, high
sun("Rim", 2.0, 25, 220, "#9FB4E0")    # cold rim from behind
# the slit's own light
l = bpy.data.lights.new("SlitLight", "POINT"); l.energy = 40; l.color = R.lin("#FF3B2E")[:3]; l.shadow_soft_size = 0.05
lo = bpy.data.objects.new("SlitLight", l); sc.collection.objects.link(lo); lo.location = (1.1, 0, 3.11)

v, t, area = stats(K)
print("STATS verts %d tris %d area %.2f density %.2f" % (v, t, area, math.sqrt(v / area)))

CEN = Vector((0, 0.3, 2.6))
VIEWS = {"front": Vector((1, 0, 0)), "side": Vector((0, 1, 0)), "back": Vector((-1, 0, 0)), "threeq": Vector((1, -0.8, 0)).normalized()}
MASTER_AT = {"front": (0.0, 2.7, 0), "side": (2.0, 0.0, 0), "back": (0.0, 2.9, 0), "threeq": (1.6, 2.4, 0)}  # v02: back-view Master moved to +Y (the hammer block now reaches -2.86 m)
sc.render.resolution_x, sc.render.resolution_y = 1200, 1200
for name, d in VIEWS.items():
    M.location = MASTER_AT[name]; M.rotation_euler = (0, 0, math.atan2(d.y, d.x))
    pos = CEN + d * 40 + Vector((0, 0, 4.0))
    c = R.cam("C_" + name, tuple(pos), look=tuple(CEN), ortho=7.6); c.data.clip_end = 200
    sc.camera = c; sc.render.filepath = os.path.join(RDIR, "KnA_s1_%s_%s.png" % (name, VER))
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
M.location = MASTER_AT["front"]; M.rotation_euler = (0, 0, 0)

bpy.ops.wm.save_as_mainfile(filepath=BLEND)
# FBX of the creature only (ArtSource, not the Unity project)
bpy.ops.object.select_all(action="DESELECT")
for o in K.children: o.select_set(True)
K.select_set(True)
bpy.ops.export_scene.fbx(filepath=BLEND.replace(".blend", ".fbx"), use_selection=True, apply_unit_scale=True, bake_space_transform=True)
print("DONE", BLEND)
