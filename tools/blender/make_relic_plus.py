# Relic "plus" layout: four copies of the liked inline-6 mockup engine arranged as a plus.
# Flywheels at the inner ends face each other around a central gap (the beam rises there);
# lever stands at the outer tips. Side pipes and side exhausts added. Renders three ancient
# steel finishes for an overview and for the x-ray side view, plus a top-down plan.
# Run: blender --background --factory-startup --python tools/blender/make_relic_plus.py
import bpy, bmesh, math, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "_RelicPlus")
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
S = bpy.context.scene

# ---------------- materials (steel ones get rebuilt per finish) ----------------
def simple(name, col, metal=0.0, rough=0.5, emit=None, estr=0.0, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1)
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = (*emit, 1)
        b.inputs["Emission Strength"].default_value = estr
    if alpha < 1:
        b.inputs["Alpha"].default_value = alpha
    return m

CASE = bpy.data.materials.new("case"); CASE.use_nodes = True     # casing, walls
IRON = bpy.data.materials.new("iron"); IRON.use_nodes = True     # liners, stacks, flywheel rim
STEEL = bpy.data.materials.new("steel"); STEEL.use_nodes = True  # moving parts, polished
TRIM = bpy.data.materials.new("trim"); TRIM.use_nodes = True     # rails and bands (was brass)
DARK = simple("dark", (0.03, 0.032, 0.036), 0.6, 0.6)
CUT = simple("cut", (0.9, 0.32, 0.06), 0.2, 0.5)
GROUND = simple("ground", (0.05, 0.05, 0.055), 0.0, 0.9)
LINE = simple("line", (0.25, 0.19, 0.06), 0.0, 0.8)
HOT = simple("hot", (0.2, 0.03, 0.01), 0.6, 0.4, (1.0, 0.18, 0.02), 6.0)
FIRE = simple("fire", (1, 0.6, 0.35), 0, 1, (1.0, 0.62, 0.35), 3.0)
FIREC = simple("firecore", (1, 0.9, 0.75), 0, 1, (1.0, 0.88, 0.7), 6.0)
BANG = simple("bang", (1, 0.5, 0.15), 0, 1, (1.0, 0.42, 0.08), 6.0, alpha=0.8)
SUIT = simple("suit", (0.85, 0.42, 0.08), 0.0, 0.6)
VISOR = simple("visor", (0.05, 0.08, 0.1), 0.9, 0.15)
BLUR = simple("blur", (0.3, 0.31, 0.33), 0.8, 0.4, alpha=0.35)
GHOST = simple("ghost", (0.5, 0.7, 0.9), 0.0, 0.3, (0.35, 0.6, 1.0), 0.25, alpha=0.08)
BEAM = simple("beam", (1, 0.85, 0.6), 0, 1, (1.0, 0.75, 0.4), 1.2, alpha=0.2)
BEAMC = simple("beamcore", (1, 1, 1), 0, 1, (1.0, 0.95, 0.85), 25.0)

def node(nt, kind, **inputs):
    n = nt.nodes.new(kind)
    for k, v in inputs.items():
        try: n.inputs[k].default_value = v
        except Exception: pass
    return n

def steel(m, finish, part):
    """Rebuild material m as an ancient steel. part: case|iron|steel|trim."""
    nt = m.node_tree; nt.nodes.clear(); L = nt.links
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    b = nt.nodes.new("ShaderNodeBsdfPrincipled"); L.new(b.outputs[0], out.inputs[0])
    b.inputs["Metallic"].default_value = 1.0
    tc = nt.nodes.new("ShaderNodeTexCoord")
    noise = node(nt, "ShaderNodeTexNoise", Scale=3.5, Detail=8.0, Roughness=0.6)
    L.new(tc.outputs["Object"], noise.inputs["Vector"])
    geo = nt.nodes.new("ShaderNodeNewGeometry")
    wear = nt.nodes.new("ShaderNodeValToRGB")          # bright worn edges from pointiness
    wear.color_ramp.elements[0].position = 0.52; wear.color_ramp.elements[1].position = 0.6
    L.new(geo.outputs["Pointiness"], wear.inputs[0])
    bump = node(nt, "ShaderNodeBump", Strength=0.12, Distance=0.02)
    L.new(noise.outputs["Fac"], bump.inputs["Height"]); L.new(bump.outputs[0], b.inputs["Normal"])

    if finish == "forged":   # black forged steel: near-black, blotchy, bright edges
        lo, hi, edge = (0.025, 0.026, 0.03), (0.07, 0.07, 0.075), (0.45, 0.45, 0.47)
        r_lo, r_hi = 0.35, 0.65
        pat = noise.outputs["Fac"]
    elif finish == "watered":  # watered (damascus-like) steel: flowing light/dark bands
        lo, hi, edge = (0.06, 0.065, 0.075), (0.17, 0.175, 0.19), (0.6, 0.6, 0.62)
        r_lo, r_hi = 0.28, 0.5
        wave = node(nt, "ShaderNodeTexWave", Scale=0.9, Distortion=6.0, Detail=4.0)
        wave.wave_type = "BANDS"; wave.bands_direction = "DIAGONAL"
        L.new(tc.outputs["Object"], wave.inputs["Vector"])
        pat = wave.outputs["Fac"]
    else:                    # weathered: grey steel with dark patina blotches, never rust
        lo, hi, edge = (0.045, 0.04, 0.035), (0.2, 0.2, 0.21), (0.5, 0.5, 0.5)
        r_lo, r_hi = 0.5, 0.75
        pat = noise.outputs["Fac"]
        noise.inputs["Scale"].default_value = 1.6

    if part == "steel":       # moving parts read brighter and smoother in every finish
        lo = tuple(c * 2.2 + 0.05 for c in lo); hi = tuple(min(1, c * 1.6 + 0.1) for c in hi); r_lo, r_hi = 0.2, 0.35
    elif part == "iron":
        lo = tuple(c * 0.8 for c in lo); hi = tuple(c * 0.8 for c in hi)
    elif part == "trim":      # old pale bronze bands
        lo, hi, r_lo, r_hi = (0.25, 0.17, 0.07), (0.55, 0.42, 0.2), 0.35, 0.55

    ramp = nt.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].position = 0.35; ramp.color_ramp.elements[0].color = (*lo, 1)
    ramp.color_ramp.elements[1].position = 0.65; ramp.color_ramp.elements[1].color = (*hi, 1)
    L.new(pat, ramp.inputs[0])
    mix = nt.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"
    ca = [i for i in mix.inputs if i.type == "RGBA" and i.name == "A"][0]
    cb = [i for i in mix.inputs if i.type == "RGBA" and i.name == "B"][0]
    cr = [o for o in mix.outputs if o.type == "RGBA"][0]
    cb.default_value = (*edge, 1)
    L.new(ramp.outputs[0], ca); mix.inputs["Factor"].default_value = 0.0  # pointiness wear smeared over low-poly faces; off
    L.new(cr, b.inputs["Base Color"])
    rr = node(nt, "ShaderNodeMapRange", **{"To Min": r_lo, "To Max": r_hi})
    L.new(pat, rr.inputs["Value"]); L.new(rr.outputs[0], b.inputs["Roughness"])

def set_finish(f):
    steel(CASE, f, "case"); steel(IRON, f, "iron"); steel(STEEL, f, "steel"); steel(TRIM, f, "trim")

# ---------------- geometry helpers ----------------
def bevel(o, w=0.04):
    md = o.modifiers.new("bev", "BEVEL"); md.width = w; md.segments = 2; md.limit_method = "ANGLE"
def box(name, size, loc, m, rot=(0, 0, 0), bev=True):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(m)
    if bev and min(size) > 0.1: bevel(o)
    return o
def cyl(name, r, h, loc, m, rot=(0, 0, 0), v=48):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o
def cone(name, r1, r2, h, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=32, radius1=r1, radius2=r2, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o
def sph(name, r, loc, m, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=loc)
    o = bpy.context.object; o.name = name; o.scale = scale; o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o
def tube(name, r_out, r_in, h, loc, m, v=48, half=False, cut=None):
    me = bpy.data.meshes.new(name); o = bpy.data.objects.new(name, me); S.collection.objects.link(o)
    bm = bmesh.new(); n = v // 2 + 1 if half else v
    ang = [(math.pi * i / (n - 1)) if half else (2 * math.pi * i / v) for i in range(n)]
    ring = lambda r, z: [bm.verts.new((r * math.cos(a), r * math.sin(a), z)) for a in ang]
    ob, ot, ib, it = ring(r_out, -h / 2), ring(r_out, h / 2), ring(r_in, -h / 2), ring(r_in, h / 2)
    for i in (range(n - 1) if half else range(n)):
        j = (i + 1) % n
        bm.faces.new((ob[i], ob[j], ot[j], ot[i])); bm.faces.new((it[i], it[j], ib[j], ib[i]))
        bm.faces.new((ot[i], ot[j], it[j], it[i])); bm.faces.new((ib[i], ib[j], ob[j], ob[i]))
    if half:
        for k in (0, n - 1):
            f_ = bm.faces.new((ob[k], ot[k], it[k], ib[k])); f_.material_index = 1
    bm.to_mesh(me); bm.free(); o.location = loc; me.materials.append(m); me.materials.append(cut or m)
    for p in me.polygons: p.use_smooth = True
    return o
def rod(name, a, b, w, m):
    a, b = Vector(a), Vector(b); d = b - a
    o = box(name, (w, w * 0.6, d.length), (a + b) / 2, m, bev=False)
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized()); return o
def pipe(name, pts, r, m):
    """Straight pipe runs through pts with ball joints."""
    for k in range(len(pts) - 1):
        a, b = Vector(pts[k]), Vector(pts[k + 1]); d = b - a
        o = cyl(f"{name}_{k}", r, d.length, (a + b) / 2, m)
        o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
        if k: sph(f"{name}_j{k}", r * 1.25, a, m)
        cyl(f"{name}_f{k}", r * 1.35, 0.12, a + d.normalized() * 0.08, TRIM).rotation_euler = o.rotation_quaternion.to_euler()

# ---------------- one arm (the liked inline-6), built in its own local frame ----------------
# Local frame = the original mockup: engine along x, flywheel at x=-5.6, lever at the +x tip,
# window face toward -y, stacks behind (+y). The arm is then shifted so the flywheel sits at the hub.
N, PITCH, BORE = 6, 1.45, 0.62
X0 = -(N - 1) * PITCH / 2
CRANK_Z, THROW, ROD_L = 2.0, 0.55, 1.75
FIRE_ORDER = [1, 5, 3, 6, 2, 4]
HUB_R = 3.4                      # flywheel distance from the centre of the plus
SHIFT = Vector((HUB_R + 5.6, -0.6, 0))

def build_arm(idx, crank_deg):
    before = set(bpy.data.objects)
    parts = {}
    box("Sump", (9.6, 3.2, 1.0), (0, 0.6, 0.75), CASE)
    box("CrankcaseBack", (9.6, 0.35, 1.9), (0, 2.05, 1.95), CASE)
    box("BlockBack", (9.6, 0.4, 2.6), (0, 2.0, 4.1), CASE)
    box("BlockBackRib", (9.8, 0.12, 0.25), (0, 1.75, 5.35), TRIM)
    for x in (-4.95, 4.95):
        box(f"BlockEnd{x}", (0.35, 3.0, 4.5), (x, 0.65, 3.1), CASE)
    box("FrontRailLow", (9.6, 0.3, 0.25), (0, -0.85, 1.35), TRIM)
    box("FrontRailTop", (9.6, 0.3, 0.2), (0, -0.85, 5.3), TRIM)
    parts["wall"] = box("FrontWall", (9.6, 0.2, 3.75), (0, -0.85, 3.32), CASE)   # x-ray: this wall ghosts out
    box("HeadRail", (9.6, 1.0, 0.3), (0, 1.5, 5.6), IRON)
    box("HeadCover", (9.8, 2.9, 0.35), (0, 0.65, 5.45), CASE).name = f"HeadCover{idx}"
    for i in range(N):
        x = X0 + i * PITCH
        if i < N - 1: box(f"Web{i}", (0.18, 2.7, 4.0), (x + PITCH / 2, 0.6, 3.3), CASE)
        for k, dx in enumerate((-0.25, 0.25)):
            cyl(f"Valve{i}{k}", 0.07, 0.6, (x + dx, 1.25, 5.9), STEEL)
            sph(f"Spring{i}{k}", 0.13, (x + dx, 1.25, 6.15), TRIM, (1, 1, 0.7))
        box(f"Rocker{i}", (0.9, 0.12, 0.12), (x, 1.3, 6.35), STEEL)
    cyl("CrankMain", 0.22, 10.4, (0, 0.6, CRANK_Z), STEEL, rot=(0, math.pi / 2, 0))
    ca = math.radians(crank_deg)
    for i in range(N):
        x = X0 + i * PITCH
        fo = FIRE_ORDER.index(i + 1)
        phase = ca + math.radians(120 * (fo % 3)) + (math.pi if fo >= 3 else 0)
        pin = Vector((x, 0.6 + THROW * math.sin(phase), CRANK_Z + THROW * math.cos(phase)))
        pz = CRANK_Z + THROW * math.cos(phase) + math.sqrt(ROD_L ** 2 - (THROW * math.sin(phase)) ** 2) + 0.95
        for dx in (-0.25, 0.25):
            box(f"Cheek{i}{dx}", (0.12, 0.5, 1.2), (x + dx, 0.6 + THROW * 0.5 * math.sin(phase), CRANK_Z + THROW * 0.5 * math.cos(phase)), STEEL, rot=(-phase, 0, 0))
        cyl(f"Pin{i}", 0.16, 0.5, pin, STEEL, rot=(0, math.pi / 2, 0))
        rod(f"Rod{i}", pin, (x, 0.6, pz - 0.35), 0.22, STEEL)
        cyl(f"Piston{i}", BORE, 0.75, (x, 0.6, pz), STEEL)
        for r in range(3):
            cyl(f"Ring{i}{r}", BORE + 0.012, 0.04, (x, 0.6, pz + 0.22 - r * 0.1), DARK)
        tube(f"Liner{i}", BORE + 0.1, BORE + 0.02, 2.6, (x, 0.6, 4.05), IRON, half=True, cut=CUT)
        if pz > 4.25:
            cyl(f"Bang{i}", BORE * 0.95, max(0.1, 5.3 - pz - 0.4), (x, 0.6, (pz + 0.4 + 5.3) / 2), BANG)
            bpy.ops.object.light_add(type="POINT", location=(x, 0.0, pz + 0.8)); L = bpy.context.object
            L.data.energy = 700; L.data.color = (1, 0.5, 0.15); L.data.shadow_soft_size = 0.4
    # flywheel at the inner end
    FX = -5.6
    cyl("FlyRim", 2.6, 0.55, (FX, 0.6, 2.9), IRON, rot=(0, math.pi / 2, 0), v=96)
    cyl("FlyFace", 2.25, 0.6, (FX, 0.6, 2.9), DARK, rot=(0, math.pi / 2, 0), v=96)
    cyl("FlyBlur", 2.2, 0.66, (FX, 0.6, 2.9), BLUR, rot=(0, math.pi / 2, 0), v=96)
    cyl("FlyHub", 0.55, 0.9, (FX, 0.6, 2.9), STEEL, rot=(0, math.pi / 2, 0))
    tube("FlyBand", 2.66, 2.5, 0.2, (FX, 0.6, 2.9), TRIM).rotation_euler = (0, math.pi / 2, 0)
    for k in range(6):
        a = k * math.pi / 3 + 0.2
        for b in range(3):
            aa = a - b * 0.09
            o = box(f"Spoke{k}{b}", (0.25, 0.25, 2.0), (FX - 0.35, 0.6 + 1.1 * math.sin(aa), 2.9 + 1.1 * math.cos(aa)), STEEL, rot=(-aa, 0, 0))
            if b: o.data.materials[0] = BLUR
    # six stacks out of the back with flames
    for i in range(N):
        x = X0 + i * PITCH
        cyl(f"Port{i}", 0.28, 1.0, (x, 2.6, 4.6), HOT, rot=(math.pi / 2, 0, 0))
        cyl(f"Stack{i}", 0.3, 5.4, (x, 3.1, 7.0), IRON)
        cyl(f"StackHot{i}", 0.305, 1.6, (x, 3.1, 5.0), HOT)
        tube(f"Lip{i}", 0.38, 0.28, 0.2, (x, 3.1, 9.75), TRIM)
        lit = (i + idx) % 3 != 1
        h = 2.0 if lit else 0.9
        sph(f"Flame{i}", 0.42, (x, 3.1, 9.85 + h * 0.45), FIRE, (1, 1, h * 0.55 / 0.42))
        sph(f"FlameCore{i}", 0.26, (x, 3.1, 9.85 + h * 0.4), FIREC, (1, 1, h * 0.4 / 0.26))
        bpy.ops.object.light_add(type="POINT", location=(x, 3.1, 10.6)); L = bpy.context.object
        L.data.energy = 1800 if lit else 400; L.data.color = (1, 0.45, 0.12)
    # NEW: side pipes out of the back wall, down into the ground
    for k, x in enumerate((-3.3, 0.0, 3.3)):
        pipe(f"SidePipe{k}", [(x, 2.2, 3.0), (x, 3.9, 3.0), (x, 3.9, 0.3)], 0.32, IRON)
    pipe("OilLine", [(-4.6, 2.3, 2.3), (4.6, 2.3, 2.3)], 0.1, TRIM)
    # NEW: side exhausts at the outer end, angled out, glowing and smoking
    for k, z in enumerate((2.0, 3.4)):
        pipe(f"SideExh{k}", [(5.1, 1.6, z), (6.3, 1.6, z), (6.9, 2.6, z + 1.4)], 0.26, IRON)
        sph(f"SideExhGlow{k}", 0.3, (6.95, 2.68, z + 1.5), FIRE, (1, 1, 0.7))
        bpy.ops.object.light_add(type="POINT", location=(7.1, 2.9, z + 1.9)); L = bpy.context.object
        L.data.energy = 500; L.data.color = (1, 0.45, 0.12)
    # NEW: low intake pipes on the window side, under the window
    for k, x in enumerate((-3.6, -1.2, 1.2, 3.6)):
        pipe(f"Intake{k}", [(x, -0.9, 0.95), (x, -1.6, 0.95), (x, -1.6, 0.3)], 0.16, IRON)
    # gearbox and lever stand at the outer tip
    box("Gearbox", (1.6, 2.6, 2.4), (5.9, 0.6, 1.7), CASE)
    box("LeverStand", (1.0, 0.8, 1.1), (6.6, -2.6, 0.8), CASE)
    for k, a in enumerate((0.35, -0.2)):
        rod(f"Lever{k}", (6.4 + k * 0.4, -2.6, 1.3), (6.4 + k * 0.4 + 0.1, -2.6 - 0.9 * math.sin(a), 2.3), 0.07, STEEL)
        sph(f"Knob{k}", 0.1, (6.5 + k * 0.4, -2.6 - 0.9 * math.sin(a), 2.32), CUT)

    new = [o for o in bpy.data.objects if o not in before]
    bpy.ops.object.empty_add(location=(0, 0, 0)); root = bpy.context.object; root.name = f"Arm{idx}"
    for o in new:
        if o.parent is None:
            o.location = o.location + SHIFT
            o.parent = root
    root.rotation_euler = (0, 0, idx * math.pi / 2)
    parts["root"] = root
    return parts

# ---------------- the plus ----------------
box("Ground", (200, 200, 0.2), (0, 0, -0.1), GROUND, bev=False)
for i in range(-10, 11):
    box(f"glx{i}", (0.06, 200, 0.01), (i * 6, 0, 0.005), LINE, bev=False)
    box(f"gly{i}", (200, 0.06, 0.01), (0, i * 6, 0.005), LINE, bev=False)
for a in range(2):   # plus-shaped plinth under the arms
    box(f"Plinth{a}", (36, 7.0, 0.3) if a == 0 else (7.0, 36, 0.3), (0, 0, 0.15), DARK)
cyl("HubRing", 3.0, 0.35, (0, 0, 0.18), TRIM)
cyl("HubPit", 2.5, 0.4, (0, 0, 0.2), HOT)
ARMS = [build_arm(i, 25 + i * 40) for i in range(4)]
beam = [cyl("BeamOuter", 1.6, 80, (0, 0, 40), BEAM), cyl("BeamCore", 0.45, 80, (0, 0, 40), BEAMC)]
bpy.ops.object.light_add(type="POINT", location=(0, 0, 3)); L = bpy.context.object; L.data.energy = 30000; L.data.color = (1, 0.8, 0.5); beam.append(L)

def person(loc, yaw):
    x, y, z = loc; parts = []
    parts.append(cyl("Leg_L", 0.11, 0.85, (x - 0.13, y, z + 0.43), SUIT))
    parts.append(cyl("Leg_R", 0.11, 0.85, (x + 0.13, y, z + 0.43), SUIT))
    parts.append(sph("Torso", 0.3, (x, y, z + 1.2), SUIT, (1, 0.7, 1.35)))
    parts.append(box("Pack", (0.45, 0.25, 0.55), (x, y + 0.25, z + 1.25), DARK))
    parts.append(sph("Head", 0.16, (x, y, z + 1.68), SUIT))
    parts.append(sph("Visor", 0.13, (x, y - 0.07, z + 1.69), VISOR, (1, 0.6, 0.7)))
    parts.append(cyl("Arm_L", 0.07, 0.7, (x - 0.38, y, z + 1.15), SUIT))
    parts.append(cyl("Arm_R", 0.07, 0.7, (x + 0.38, y - 0.15, z + 1.25), SUIT, rot=(0.6, 0, 0)))
    bpy.ops.object.empty_add(location=loc); root = bpy.context.object; root.name = "Engineer"
    for p in parts:
        p.parent = root; p.matrix_parent_inverse = root.matrix_world.inverted()
    root.rotation_euler = (0, 0, yaw); return root
ENG = person((6.6 + SHIFT.x, -3.4 + SHIFT.y, 0.3), math.radians(180))

# ---------------- light, world, render ----------------
w = bpy.data.worlds.new("World"); S.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.025, 0.03, 0.05, 1)
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(55), 0, math.radians(-35))); sun = bpy.context.object; sun.data.energy = 2.0; sun.data.color = (0.75, 0.8, 1.0)
bpy.ops.object.light_add(type="AREA", location=(0, -30, 25), rotation=(math.radians(50), 0, 0)); a = bpy.context.object; a.data.energy = 30000; a.data.size = 30; a.data.color = (0.55, 0.65, 1.0)
KEY = a

S.render.engine = "CYCLES"; S.cycles.samples = 64; S.cycles.use_denoising = True
try:
    prefs = bpy.context.preferences.addons["cycles"].preferences
    for t in ("OPTIX", "CUDA"):
        try:
            prefs.compute_device_type = t; prefs.get_devices()
            for d in prefs.devices: d.use = True
            S.cycles.device = "GPU"; break
        except Exception: pass
except Exception: pass
S.render.resolution_x, S.render.resolution_y = 1600, 900
S.view_settings.view_transform = "Standard"
try: S.view_settings.look = "Medium High Contrast"
except Exception: pass

def camera(loc, target, lens=None, ortho=None):
    bpy.ops.object.camera_add(location=loc); c = bpy.context.object
    if ortho: c.data.type = "ORTHO"; c.data.ortho_scale = ortho
    else: c.data.lens = lens
    c.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    c.data.clip_end = 500; return c
CAM_OVER = camera((-30, -34, 34), (1.5, 0.5, 1.5), 30)
CAM_PLAN = camera((0, 0, 60), (0, 0.001, 0), ortho=44)
# x-ray side shot of arm 0: same framing as the liked mockup, shifted to the arm's place
CAM_XRAY = camera((-0.3 + SHIFT.x + 0.8, -13.5 + SHIFT.y, 1.9), (-0.3 + SHIFT.x + 0.8, 0.6 + SHIFT.y, 4.8), 23)

def shoot(name, cam):
    S.camera = cam; S.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)
def show_beam(on):
    for o in beam: o.hide_render = not on
def xray(on):
    ARMS[0]["wall"].data.materials[0] = GHOST if on else CASE
    for o in ARMS[0]["root"].children:
        if o.name.startswith("HeadCover"): o.hide_render = on

FINISHES = ["forged", "watered", "weathered"]
for f in FINISHES:
    set_finish(f)
    show_beam(True); xray(False); shoot(f"plus_{f}_overview", CAM_OVER)
    show_beam(False); xray(True); shoot(f"plus_{f}_xray", CAM_XRAY)
set_finish("forged"); show_beam(False); xray(False); S.render.resolution_x, S.render.resolution_y = 1200, 1200
shoot("plus_plan", CAM_PLAN)
S.render.resolution_x, S.render.resolution_y = 1600, 900
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GrandEngine_RelicPlus.blend"))
print("RELIC PLUS DONE")
