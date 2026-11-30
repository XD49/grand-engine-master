# Engine 3rd-person mockup: an open, cut-away inline-6 with pistons, crank, flywheel,
# exhaust stacks with flames, and a 1.8 m person for scale. Renders two stills:
#   A: over-the-shoulder at the engine   B: cinematic cut-away side shot
# Run: blender --background --factory-startup --python tools/blender/make_engine_mockup.py
import bpy, bmesh, math, os
from mathutils import Vector, Euler

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "_EngineMockup")
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
S = bpy.context.scene

def mat(name, col, metal=0.0, rough=0.5, emit=None, estr=0.0, alpha=1.0):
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

IRON = mat("iron", (0.10, 0.105, 0.115), 0.85, 0.45)
DARK = mat("dark", (0.04, 0.042, 0.048), 0.6, 0.6)
STEEL = mat("steel", (0.55, 0.56, 0.58), 1.0, 0.25)
BRASS = mat("brass", (0.62, 0.45, 0.18), 1.0, 0.3)
CUT = mat("cut", (0.9, 0.32, 0.06), 0.2, 0.5)        # cut-away edges painted orange, like an engineering drawing
PAINT = mat("paint", (0.075, 0.095, 0.085), 0.4, 0.5)  # engine casing green-grey
GROUND = mat("ground", (0.06, 0.06, 0.065), 0.0, 0.9)
LINE = mat("line", (0.6, 0.45, 0.1), 0.0, 0.6)
HOT = mat("hot", (0.2, 0.03, 0.01), 0.6, 0.4, (1.0, 0.18, 0.02), 6.0)
FIRE = mat("fire", (1, 0.3, 0.05), 0, 1, (1.0, 0.22, 0.02), 5.0)
FIREC = mat("firecore", (1, 0.7, 0.3), 0, 1, (1.0, 0.65, 0.15), 9.0)
BANG = mat("bang", (1, 0.5, 0.15), 0, 1, (1.0, 0.42, 0.08), 6.0, alpha=0.8)
SUIT = mat("suit", (0.85, 0.42, 0.08), 0.0, 0.6)
SKIN = mat("visor", (0.05, 0.08, 0.1), 0.9, 0.15)
BLUR = mat("blur", (0.3, 0.31, 0.33), 0.8, 0.4, alpha=0.35)

def box(name, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.scale = size; o.data.materials.append(m); return o
def cyl(name, r, h, loc, m, rot=(0, 0, 0), v=48):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m)
    bpy.ops.object.shade_smooth(); return o
def cone(name, r1, r2, h, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=32, radius1=r1, radius2=r2, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o
def sph(name, r, loc, m, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=loc)
    o = bpy.context.object; o.name = name; o.scale = scale; o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o
def tube(name, r_out, r_in, h, loc, m, v=48, half=False, cut=None):
    me = bpy.data.meshes.new(name); o = bpy.data.objects.new(name, me); S.collection.objects.link(o)
    bm = bmesh.new(); n = v // 2 + 1 if half else v
    ang = [ (math.pi * i / (n - 1)) if half else (2 * math.pi * i / v) for i in range(n) ]
    ring = lambda r, z: [bm.verts.new((r * math.cos(a), r * math.sin(a), z)) for a in ang]
    ob, ot, ib, it = ring(r_out, -h/2), ring(r_out, h/2), ring(r_in, -h/2), ring(r_in, h/2)
    segs = range(n - 1) if half else range(n)
    for i in segs:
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
    o = box(name, (w, w * 0.6, d.length), (a + b) / 2, m)
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized()); return o

# ---------------- ground ----------------
box("Ground", (120, 120, 0.2), (0, 0, -0.1), GROUND)
for i in range(-8, 9):  # floor lines
    box(f"gl{i}", (0.06, 120, 0.01), (i * 6, 0, 0.005), LINE).hide_render = abs(i) > 6
box("Pad", (16, 9, 0.25), (0, 0.6, 0.125), DARK)
for x in (-7.8, 7.8):
    box(f"PadEdge{x}", (0.25, 9, 0.3), (x, 0.6, 0.15), CUT)

# ---------------- engine: inline six, 10 m long, open top, front cut away ----------------
N, PITCH, BORE = 6, 1.45, 0.62
X0 = -(N - 1) * PITCH / 2
CRANK_Z, THROW, ROD_L = 2.0, 0.55, 1.75
FIRE_ORDER = [1, 5, 3, 6, 2, 4]
crank_angle = math.radians(25)

box("Sump", (9.6, 3.2, 1.0), (0, 0.6, 0.75), PAINT)
box("CrankcaseBack", (9.6, 0.35, 1.9), (0, 2.05, 1.95), PAINT)
box("BlockBack", (9.6, 0.4, 2.6), (0, 2.0, 4.1), PAINT)
box("BlockBackRib", (9.8, 0.12, 0.25), (0, 1.75, 5.35), BRASS)
for x in (-4.95, 4.95):
    box(f"BlockEnd{x}", (0.35, 3.0, 4.5), (x, 0.65, 3.1), PAINT)
box("FrontRailLow", (9.6, 0.3, 0.25), (0, -0.85, 1.35), CUT)      # cut edge of the front wall
box("FrontRailTop", (9.6, 0.3, 0.2), (0, -0.85, 5.3), CUT)
box("HeadRail", (9.6, 1.0, 0.3), (0, 1.5, 5.6), IRON)                # what is left of the head: a rail with the valve gear
for i in range(N):
    x = X0 + i * PITCH
    box(f"Web{i}", (0.18, 2.7, 4.0), (x + PITCH / 2, 0.6, 3.3), PAINT).hide_render = i == N - 1
    for k, dx in enumerate((-0.25, 0.25)):
        cyl(f"Valve{i}{k}", 0.07, 0.6, (x + dx, 1.25, 5.9), STEEL)
        sph(f"Spring{i}{k}", 0.13, (x + dx, 1.25, 6.15), BRASS, (1, 1, 0.7))
    box(f"Rocker{i}", (0.9, 0.12, 0.12), (x, 1.3, 6.35), STEEL)

# crankshaft and pistons
cyl("CrankMain", 0.22, 10.4, (0, 0.6, CRANK_Z), STEEL, rot=(0, math.pi / 2, 0))
for i in range(N):
    x = X0 + i * PITCH
    phase = crank_angle + math.radians(120 * ((FIRE_ORDER.index(i + 1)) % 3)) + (math.pi if FIRE_ORDER.index(i + 1) >= 3 else 0)
    pin = Vector((x, 0.6 + THROW * math.sin(phase), CRANK_Z + THROW * math.cos(phase)))
    pz = CRANK_Z + THROW * math.cos(phase) + math.sqrt(ROD_L ** 2 - (THROW * math.sin(phase)) ** 2) + 0.95
    for dx in (-0.25, 0.25):
        box(f"Cheek{i}{dx}", (0.12, 0.5, 1.2), ((x + dx), 0.6 + THROW * 0.5 * math.sin(phase), CRANK_Z + THROW * 0.5 * math.cos(phase)), STEEL,
            rot=(-phase, 0, 0))
    cyl(f"Pin{i}", 0.16, 0.5, pin, STEEL, rot=(0, math.pi / 2, 0))
    rod(f"Rod{i}", pin, (x, 0.6, pz - 0.35), 0.22, STEEL)
    cyl(f"Piston{i}", BORE, 0.75, (x, 0.6, pz), STEEL)
    for r in range(3):
        cyl(f"Ring{i}{r}", BORE + 0.012, 0.04, (x, 0.6, pz + 0.22 - r * 0.1), DARK)
    tube(f"Liner{i}", BORE + 0.1, BORE + 0.02, 2.6, (x, 0.6, 4.05), IRON, half=True, cut=CUT)
    # combustion: the cylinders near the top of their stroke are firing (glow above the piston)
    if pz > 4.25:
        cyl(f"Bang{i}", BORE * 0.95, max(0.1, 5.3 - pz - 0.4), (x, 0.6, (pz + 0.4 + 5.3) / 2), BANG)
        bpy.ops.object.light_add(type="POINT", location=(x, 0.0, pz + 0.8)); L = bpy.context.object; L.data.energy = 900; L.data.color = (1, 0.5, 0.15); L.data.shadow_soft_size = 0.4

# flywheel at the left end (spinning: the spokes show blurred)
FX = -5.6
cyl("FlyRim", 2.6, 0.55, (FX, 0.6, 2.9), IRON, rot=(0, math.pi / 2, 0), v=96)
cyl("FlyFace", 2.25, 0.6, (FX, 0.6, 2.9), DARK, rot=(0, math.pi / 2, 0), v=96)
cyl("FlyBlur", 2.2, 0.66, (FX, 0.6, 2.9), BLUR, rot=(0, math.pi / 2, 0), v=96)
cyl("FlyHub", 0.55, 0.9, (FX, 0.6, 2.9), STEEL, rot=(0, math.pi / 2, 0))
for k in range(6):
    a = k * math.pi / 3 + 0.2
    for b in range(3):   # three faint copies = motion blur
        aa = a - b * 0.09
        o = box(f"Spoke{k}{b}", (0.25, 0.25, 2.0), (FX - 0.35, 0.6 + 1.1 * math.sin(aa), 2.9 + 1.1 * math.cos(aa)), STEEL, rot=(-aa, 0, 0))
        if b: o.data.materials[0] = BLUR
box("FlyGuard", (0.15, 0.7, 5.6), (FX - 0.05, -2.0, 2.9), CUT).hide_render = True

# exhaust: six stacks out of the back, rising high, glowing at the base, flames on top
for i in range(N):
    x = X0 + i * PITCH
    cyl(f"Port{i}", 0.28, 1.0, (x, 2.6, 4.6), HOT, rot=(math.pi / 2, 0, 0))
    cyl(f"Stack{i}", 0.3, 5.4, (x, 3.1, 7.0), IRON)
    cyl(f"StackHot{i}", 0.305, 1.6, (x, 3.1, 5.0), HOT)
    tube(f"Lip{i}", 0.38, 0.28, 0.2, (x, 3.1, 9.75), DARK)
    lit = i in (0, 2, 3, 5)
    h = 2.6 if lit else 1.0
    sph(f"FlameBase{i}", 0.4, (x, 3.1, 9.95), FIRE, (1, 1, 0.6))
    cone(f"Flame{i}", 0.4, 0.0, h, (x, 3.1, 9.95 + h / 2), FIRE)
    cone(f"FlameCore{i}", 0.2, 0.0, h * 0.6, (x, 3.1, 9.9 + h * 0.3), FIREC)
    bpy.ops.object.light_add(type="POINT", location=(x, 3.1, 10.6)); L = bpy.context.object; L.data.energy = 2500 if lit else 600; L.data.color = (1, 0.45, 0.12)

# side details: oil lines, gearbox, lever stand (where the engineer stands in shot B)
box("Gearbox", (1.6, 2.6, 2.4), (5.9, 0.6, 1.7), PAINT)
cyl("Output", 0.35, 1.6, (7.3, 0.6, 1.9), STEEL, rot=(0, math.pi / 2, 0))
for k in range(3):
    cyl(f"Oil{k}", 0.08, 9.0, (0, 2.35, 2.9 + k * 0.25), BRASS, rot=(0, math.pi / 2, 0))
box("LeverStand", (1.0, 0.8, 1.1), (6.6, -2.6, 0.8), IRON)
for k, a in enumerate((0.35, -0.2)):
    rod(f"Lever{k}", (6.4 + k * 0.4, -2.6, 1.3), (6.4 + k * 0.4 + 0.1, -2.6 - 0.9 * math.sin(a), 2.3), 0.07, STEEL)
    sph(f"Knob{k}", 0.1, (6.5 + k * 0.4, -2.6 - 0.9 * math.sin(a), 2.32), CUT)

# a few props for scale and mood
for k, (x, y) in enumerate(((-9, -4), (-10.2, -3.2), (9.5, 5), (-9.5, 6))):
    box(f"Crate{k}", (1.2, 1.2, 1.2), (x, y, 0.6), mat(f"crate{k}", (0.25, 0.18, 0.1), 0, 0.8))
for k in range(5):
    box(f"Belt{k}", (3.0, 1.0, 0.3), (-14 + k * 3.05, -6.5, 0.45), DARK)

# ---------------- the engineer (1.8 m) ----------------
def person(loc, yaw):
    x, y, z = loc
    parts = []
    parts.append(cyl("Leg_L", 0.11, 0.85, (x - 0.13, y, z + 0.43), SUIT))
    parts.append(cyl("Leg_R", 0.11, 0.85, (x + 0.13, y, z + 0.43), SUIT))
    parts.append(sph("Torso", 0.3, (x, y, z + 1.2), SUIT, (1, 0.7, 1.35)))
    parts.append(box("Pack", (0.45, 0.25, 0.55), (x, y + 0.25, z + 1.25), DARK))
    parts.append(sph("Head", 0.16, (x, y, z + 1.68), SUIT))
    parts.append(sph("Visor", 0.13, (x, y - 0.07, z + 1.69), SKIN, (1, 0.6, 0.7)))
    parts.append(cyl("Arm_L", 0.07, 0.7, (x - 0.38, y, z + 1.15), SUIT))
    parts.append(cyl("Arm_R", 0.07, 0.7, (x + 0.38, y - 0.15, z + 1.25), SUIT, rot=(0.6, 0, 0)))
    bpy.ops.object.empty_add(location=loc); root = bpy.context.object; root.name = "Engineer"
    for p in parts:
        p.parent = root; p.matrix_parent_inverse = root.matrix_world.inverted()
    root.rotation_euler = (0, 0, yaw)
    return root
ENG = person((-4.0, -5.4, 0.25), math.radians(144))

# ---------------- light and world ----------------
w = bpy.data.worlds.new("World"); S.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.025, 0.03, 0.05, 1); bg.inputs[1].default_value = 1.0
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(62), 0, math.radians(-35))); sun = bpy.context.object; sun.data.energy = 1.6; sun.data.color = (0.75, 0.8, 1.0)
bpy.ops.object.light_add(type="AREA", location=(0, -14, 12), rotation=(math.radians(55), 0, 0)); a = bpy.context.object; a.data.energy = 9000; a.data.size = 14; a.data.color = (0.55, 0.65, 1.0)
bpy.ops.object.light_add(type="AREA", location=(0, 10, 3), rotation=(math.radians(-90), 0, 0)); a = bpy.context.object; a.data.energy = 5000; a.data.size = 12; a.data.color = (1.0, 0.45, 0.15)

# ---------------- render ----------------
S.render.engine = "CYCLES"
S.cycles.samples = 96
S.cycles.use_denoising = True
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
S.view_settings.look = "AgX - Punchy" if "AgX - Punchy" in [l.name for l in []] else "None"

def shoot(name, loc, target, lens):
    bpy.ops.object.camera_add(location=loc); c = bpy.context.object; c.data.lens = lens
    d = Vector(target) - Vector(loc); c.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    S.camera = c; S.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)

# A: over the shoulder, a little above and behind the engineer, the whole engine in frame
shoot("frameA_shoulder", (-7.4, -11.6, 4.4), (0.4, 0.8, 4.0), 22)
# B: cinematic cut-away: straight at the open front, low and wide, the engineer at the levers
ENG.location = (6.6, -3.4, 0.25); ENG.rotation_euler = (0, 0, math.radians(180))
shoot("frameB_cutaway", (-0.3, -13.5, 1.9), (-0.3, 0.6, 4.8), 23)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GrandEngine_EngineMockup.blend"))
print("MOCKUP DONE")
