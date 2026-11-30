# Grand Engine - relic style exploration. One quarter of the relic (one side) in four looks.
# Run: blender --background --factory-startup --python tools/blender/make_relic_styles.py -- [style ...]
# Output: ArtSource/_RelicStyles/relic_<style>.png
import bpy, math, sys, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "_RelicStyles")
os.makedirs(OUT, exist_ok=True)
N, PITCH = 6, 1.45
PX = [-(N - 1) * PITCH / 2 + i * PITCH for i in range(N)]
PHASE = [0.0, 0.55, 0.9, 0.2, 0.75, 0.4]  # 0 = top of stroke

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    sc.render.engine = 'CYCLES'
    try:
        prefs = bpy.context.preferences.addons['cycles'].preferences
        prefs.compute_device_type = 'CUDA'; prefs.get_devices()
        for d in prefs.devices: d.use = True
        sc.cycles.device = 'GPU'
    except Exception: pass
    sc.cycles.samples = 64; sc.cycles.use_denoising = True
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sc.view_settings.view_transform = 'Standard'; sc.view_settings.look = 'Medium High Contrast'
    return sc

def mat(name, col, rough=0.6, metal=0.0, emit=None, strength=0.0, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1)
    b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    if emit:
        b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = strength
    if alpha < 1:
        b.inputs["Alpha"].default_value = alpha
    return m

def put(o, m, name):
    o.name = name
    if m: o.data.materials.append(m)
    return o

def box(name, loc, size, m, rot=(0, 0, 0), bevel=0.0):
    bpy.ops.mesh.primitive_cube_add(location=loc, rotation=rot)
    o = bpy.context.object; o.scale = (size[0] / 2, size[1] / 2, size[2] / 2)
    if bevel:
        bpy.ops.object.transform_apply(scale=True)
        md = o.modifiers.new("b", 'BEVEL'); md.width = bevel; md.segments = 2
    return put(o, m, name)

def cyl(name, loc, r, depth, m, rot=(0, 0, 0), verts=32):
    bpy.ops.mesh.primitive_cylinder_add(location=loc, radius=r, depth=depth, rotation=rot, vertices=verts)
    return put(bpy.context.object, m, name)

def cone(name, loc, r1, r2, depth, m, rot=(0, 0, 0), verts=32):
    bpy.ops.mesh.primitive_cone_add(location=loc, radius1=r1, radius2=r2, depth=depth, rotation=rot, vertices=verts)
    return put(bpy.context.object, m, name)

def torus(name, loc, R, r, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_torus_add(location=loc, major_radius=R, minor_radius=r, rotation=rot, major_segments=64, minor_segments=12)
    return put(bpy.context.object, m, name)

def sphere(name, loc, r, m, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_uv_sphere_add(location=loc, radius=r, segments=24, ring_count=12)
    o = bpy.context.object; o.scale = scale
    return put(o, m, name)

def person(loc, m):
    x, y = loc
    cyl("leg", (x, y, 0.45), 0.16, 0.9, m); box("body", (x, y, 1.2), (0.5, 0.3, 0.65), m)
    sphere("head", (x, y, 1.68), 0.14, m)

def light_area(loc, rot, size, energy, col=(1, 1, 1)):
    bpy.ops.object.light_add(type='AREA', location=loc, rotation=rot)
    l = bpy.context.object.data; l.size = size; l.energy = energy; l.color = col

def point(loc, energy, col):
    bpy.ops.object.light_add(type='POINT', location=loc)
    l = bpy.context.object.data; l.energy = energy; l.color = col; l.shadow_soft_size = 0.4

def world(col, strength):
    w = bpy.data.worlds.new("w"); bpy.context.scene.world = w; w.use_nodes = True
    bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (*col, 1); bg.inputs[1].default_value = strength

def camera(loc, look, lens):
    bpy.ops.object.camera_add(location=loc)
    c = bpy.context.object; c.data.lens = lens
    d = [look[i] - loc[i] for i in range(3)]
    c.rotation_euler = (math.atan2(math.hypot(d[0], d[1]), -d[2]), 0, math.atan2(d[1], d[0]) - math.pi / 2)
    bpy.context.scene.camera = c

# shared mechanism: crank, rods, pistons, glow in firing cylinders
def mechanism(S):
    cyl("crank", (0, 0, 1.55), 0.22, N * PITCH + 0.6, S["metal"], rot=(0, math.pi / 2, 0))
    for i, x in enumerate(PX):
        ph = PHASE[i] * 2 * math.pi
        pz = 3.2 + 0.55 * math.cos(ph) + 0.25
        cz, cx2 = 1.55 + 0.5 * math.cos(ph), 0.5 * math.sin(ph)
        box(f"rod{i}", (x, 0, (cz + pz) / 2), (0.16, 0.16, pz - cz), S["metal"], rot=(math.atan2(cx2, pz - cz) * 0, 0, 0))
        S["piston"](i, x, pz)
        if PHASE[i] < 0.25:
            box(f"fire{i}", (x, 0.25, pz + 0.75), (0.7, 0.5, 0.45), S["fire"])
            point((x, -0.2, pz + 0.7), 280, S["firecol"])

def flywheel_and_beam(S):
    S["flywheel"]((0, 3.4, 6.2))
    cyl("beam", (0, 11, 22), 1.0, 44, S["beam"], verts=24)
    cyl("beamcore", (0, 11, 22), 0.22, 44, S["beamcore"], verts=16)
    point((0, 9, 5), 4000, S["firecol"])

def ground(m):
    bpy.ops.mesh.primitive_plane_add(size=120, location=(0, 0, 0)); put(bpy.context.object, m, "ground")

# ---------------- styles ----------------
def style_stone():
    stone = mat("stone", (0.42, 0.36, 0.29), 0.85)
    dark = mat("stone_dark", (0.2, 0.17, 0.14), 0.9)
    bronze = mat("bronze", (0.55, 0.33, 0.14), 0.35, 1.0)
    glyph = mat("glyph", (0.1, 0.06, 0.02), 0.5, emit=(1.0, 0.55, 0.15), strength=6)
    fire = mat("fire", (1, 0.5, 0.1), emit=(1.0, 0.45, 0.08), strength=25)
    S = dict(metal=bronze, fire=fire, firecol=(1, 0.55, 0.2),
             beam=mat("beam", (1, 0.7, 0.3), emit=(1, 0.6, 0.25), strength=3, alpha=0.25),
             beamcore=mat("beamc", (1, 1, 1), emit=(1, 0.9, 0.7), strength=40))
    S["piston"] = lambda i, x, z: (cyl(f"p{i}", (x, -0.2, z), 0.58, 0.8, bronze), torus(f"pr{i}", (x, 0, z + 0.2), 0.5, 0.05, glyph))
    def fly(c):
        torus("fly", c, 3.4, 0.45, stone, rot=(math.pi / 2, 0, 0))
        torus("flyglyph", (c[0], c[1] - 0.1, c[2]), 3.4, 0.12, glyph, rot=(math.pi / 2, 0, 0))
    S["flywheel"] = fly
    ground(mat("sand", (0.32, 0.27, 0.2), 0.95)); world((0.25, 0.22, 0.2), 0.6)
    # stepped plinth
    for k, (w, d, h) in enumerate([(13.5, 6.4, 0.5), (12.6, 5.6, 0.5)]):
        box(f"step{k}", (0, 0, 0.25 + 0.5 * k), (w, d, h), stone, bevel=0.03)
    box("back", (0, 1.6, 3.2), (10.4, 0.6, 4.8), stone, bevel=0.04)
    box("roof", (0, 0.1, 5.85), (11.2, 3.8, 0.7), stone, bevel=0.05)
    box("roof2", (0, 0.4, 6.5), (9.6, 3.0, 0.6), dark, bevel=0.05)
    box("roofglyph", (0, -1.66, 5.85), (10.6, 0.06, 0.18), glyph)
    for i in range(N + 1):
        x = -(N) * PITCH / 2 + i * PITCH
        box(f"pillar{i}", (x, -1.2, 3.2), (0.26, 0.9, 4.8), stone, bevel=0.03)
        box(f"pglyph{i}", (x, -1.66, 3.2), (0.1, 0.04, 3.6), glyph)
    for s in (-1, 1):  # stepped corner towers (exhaust)
        for k in range(5):
            w = 2.6 - 0.35 * k
            box(f"tw{s}{k}", (s * 6.9, 0, 1.0 + 2.0 * k), (w, w, 2.0), stone if k % 2 == 0 else dark, bevel=0.04)
        cone(f"twfire{s}", (s * 6.9, 0, 11.4), 0.7, 0.0, 1.8, fire)
    box("lever_base", (0, -3.3, 0.9), (1.0, 0.8, 0.8), dark, bevel=0.04)
    cyl("lever", (0, -3.3, 1.8), 0.06, 1.2, bronze, rot=(0.35, 0, 0))
    person((1.4, -3.9), mat("fig", (0.85, 0.6, 0.25), 0.5))
    light_area((-8, -10, 14), (math.radians(50), 0, math.radians(-35)), 12, 2500, (1, 0.9, 0.8))
    return S

def style_brass():
    brass = mat("brass", (0.72, 0.52, 0.22), 0.3, 1.0)
    copper = mat("copper", (0.6, 0.28, 0.16), 0.4, 1.0)
    iron = mat("iron", (0.08, 0.08, 0.09), 0.5, 0.8)
    glass = mat("glass", (0.3, 0.12, 0.04), 0.3, emit=(1.0, 0.5, 0.15), strength=2)
    fire = mat("fire", (1, 0.5, 0.1), emit=(1.0, 0.5, 0.12), strength=25)
    S = dict(metal=iron, fire=fire, firecol=(1, 0.6, 0.25),
             beam=mat("beam", (1, 0.8, 0.4), emit=(1, 0.7, 0.3), strength=3, alpha=0.25),
             beamcore=mat("beamc", (1, 1, 1), emit=(1, 0.9, 0.7), strength=40))
    S["piston"] = lambda i, x, z: (cyl(f"p{i}", (x, -0.2, z), 0.58, 0.8, brass), cyl(f"pc{i}", (x, 0, z + 0.38), 0.52, 0.06, copper))
    def fly(c):
        torus("fly", c, 3.4, 0.3, brass, rot=(math.pi / 2, 0, 0))
        for k in range(12):
            a = k * math.pi / 6
            box(f"spoke{k}", (c[0] + 1.7 * math.cos(a), c[1], c[2] + 1.7 * math.sin(a)), (3.4, 0.15, 0.15), copper, rot=(0, -a, 0))
    S["flywheel"] = fly
    ground(mat("floor", (0.12, 0.11, 0.1), 0.7, 0.3)); world((0.08, 0.07, 0.07), 0.6)
    box("plinth", (0, 0, 0.5), (12.8, 5.6, 1.0), iron, bevel=0.05)
    box("back", (0, 1.6, 3.2), (10.4, 0.5, 4.8), copper, bevel=0.03)
    for i in range(N):  # stained glass in the back wall
        box(f"win{i}", (PX[i] + 0.55, 1.33, 4.4), (0.3, 0.05, 1.6), glass)
    for i in range(N + 1):  # gothic ribs
        x = -(N) * PITCH / 2 + i * PITCH
        box(f"rib{i}", (x, -1.2, 3.1), (0.18, 0.6, 4.6), brass, bevel=0.03)
        cone(f"spire{i}", (x, -1.2, 6.6), 0.22, 0.0, 1.4, brass, verts=4)
    for i in range(N):  # pointed arches over each cylinder
        x = PX[i]
        for s in (-1, 1):
            box(f"arch{i}{s}", (x + s * 0.32, -1.25, 5.35), (0.12, 0.3, 1.0), brass, rot=(0, s * 0.55, 0))
    box("head", (0, 0.2, 5.75), (10.8, 3.0, 0.5), iron, bevel=0.04)
    for s in (-1, 1):  # organ-pipe towers
        for k, (dx, h) in enumerate([(-0.7, 9), (0, 12), (0.7, 10)]):
            cyl(f"pipe{s}{k}", (s * 6.9 + dx, 0, h / 2), 0.32, h, brass)
            cone(f"bell{s}{k}", (s * 6.9 + dx, 0, h + 0.4), 0.32, 0.6, 0.8, copper)
            cone(f"pf{s}{k}", (s * 6.9 + dx, 0, h + 1.5), 0.45, 0.0, 1.6, fire)
        box(f"towerbase{s}", (s * 6.9, 0, 1.2), (2.6, 2.6, 2.4), iron, bevel=0.05)
    box("lever_base", (0, -3.3, 0.9), (1.0, 0.8, 0.8), iron, bevel=0.04)
    cyl("lever", (0, -3.3, 1.8), 0.06, 1.2, brass, rot=(0.35, 0, 0))
    person((1.4, -3.9), mat("fig", (0.85, 0.6, 0.25), 0.5))
    light_area((-8, -10, 14), (math.radians(50), 0, math.radians(-35)), 12, 1800, (1, 0.85, 0.7))
    return S

def style_monolith():
    obs = mat("obsidian", (0.025, 0.025, 0.03), 0.15, 0.2)
    seam = mat("seam", (0.0, 0.1, 0.12), 0.3, emit=(0.15, 0.85, 1.0), strength=10)
    fire = mat("fire", (0.4, 0.9, 1), emit=(0.3, 0.85, 1.0), strength=25)
    S = dict(metal=obs, fire=fire, firecol=(0.3, 0.8, 1),
             beam=mat("beam", (0.4, 0.9, 1), emit=(0.3, 0.85, 1), strength=3, alpha=0.25),
             beamcore=mat("beamc", (1, 1, 1), emit=(0.85, 1, 1), strength=40))
    def piston(i, x, z):  # floating slab pistons with a light gap
        box(f"p{i}", (x, 0, z + 0.15), (0.9, 0.9, 0.5), obs, bevel=0.04)
        box(f"pg{i}", (x, 0, z - 0.2), (0.7, 0.7, 0.05), seam)
    S["piston"] = piston
    def fly(c):
        torus("fly", c, 3.4, 0.22, obs, rot=(math.pi / 2, 0, 0))
        torus("fly2", c, 3.0, 0.07, seam, rot=(math.pi / 2, 0, 0))
        torus("fly3", c, 2.2, 0.05, seam, rot=(math.pi / 2, 0, 0))
    S["flywheel"] = fly
    ground(mat("floor", (0.05, 0.05, 0.06), 0.4)); world((0.02, 0.03, 0.05), 0.8)
    box("plinth", (0, 0, 0.4), (13, 5.2, 0.8), obs, bevel=0.02)
    box("plinthseam", (0, -2.61, 0.8), (12.6, 0.04, 0.05), seam)
    box("back", (0, 1.6, 3.2), (10.4, 0.5, 4.8), obs)
    box("head", (0, 0.0, 6.0), (11, 3.6, 0.9), obs, bevel=0.02)
    box("headseam", (0, -1.81, 5.7), (10.6, 0.04, 0.05), seam)
    for i in range(N + 1):
        x = -(N) * PITCH / 2 + i * PITCH
        box(f"blade{i}", (x, -1.0, 3.2), (0.14, 1.4, 4.8), obs)
        box(f"bseam{i}", (x, -1.72, 3.2), (0.03, 0.03, 4.6), seam)
    for s in (-1, 1):  # tapering obelisks, floating cap
        cone(f"obel{s}", (s * 6.9, 0, 5.5), 1.4, 0.5, 11, obs, verts=4)
        box(f"oseam{s}", (s * 6.9 - 0.0, -0.98, 5.0), (0.05, 0.05, 9.5), seam, rot=(0, 0, 0))
        cone(f"ocap{s}", (s * 6.9, 0, 12.0), 0.6, 0.0, 1.2, obs, verts=4)
        sphere(f"oglow{s}", (s * 6.9, 0, 11.3), 0.35, seam)
    box("lever_base", (0, -3.3, 0.7), (0.6, 0.6, 1.4), obs)
    sphere("lever_orb", (0, -3.3, 1.7), 0.22, seam)
    person((1.4, -3.9), mat("fig", (0.85, 0.6, 0.25), 0.5))
    light_area((-8, -10, 14), (math.radians(50), 0, math.radians(-35)), 12, 900, (0.7, 0.8, 1))
    return S

def style_ruin():
    rust = mat("rust", (0.3, 0.13, 0.06), 0.9, 0.4)
    iron = mat("iron", (0.12, 0.11, 0.1), 0.7, 0.7)
    moss = mat("moss", (0.12, 0.22, 0.06), 0.95)
    patch = mat("patch", (0.85, 0.45, 0.1), 0.5, 0.2)
    plank = mat("plank", (0.4, 0.28, 0.15), 0.9)
    fire = mat("fire", (1, 0.5, 0.1), emit=(1.0, 0.45, 0.08), strength=25)
    S = dict(metal=iron, fire=fire, firecol=(1, 0.55, 0.2),
             beam=mat("beam", (1, 0.7, 0.3), emit=(1, 0.6, 0.25), strength=3, alpha=0.25),
             beamcore=mat("beamc", (1, 1, 1), emit=(1, 0.9, 0.7), strength=40))
    S["piston"] = lambda i, x, z: cyl(f"p{i}", (x, -0.2, z), 0.58, 0.8, iron if i % 3 else patch)
    def fly(c):
        torus("fly", c, 3.4, 0.45, rust, rot=(math.pi / 2, 0, 0))
        for k in range(6):
            a = k * math.pi / 3 + 0.3
            box(f"spoke{k}", (c[0] + 1.7 * math.cos(a), c[1], c[2] + 1.7 * math.sin(a)), (3.4, 0.25, 0.3), iron, rot=(0, -a, 0))
    S["flywheel"] = fly
    ground(mat("dirt", (0.16, 0.14, 0.1), 0.95)); world((0.18, 0.2, 0.22), 0.7)
    sphere("mound", (0, 2.5, -1.0), 1, moss, scale=(9, 4, 2.4))
    for k, (x, y, s) in enumerate([(-6, -2.5, 1.2), (5.5, -3.0, 0.9), (-3, -3.6, 0.6), (7.5, 1.0, 1.5)]):
        sphere(f"rock{k}", (x, y, 0.2), s, moss, scale=(1.3, 1, 0.7))
    box("plinth", (0, 0, 0.5), (12.4, 5.4, 1.0), rust, rot=(0, 0.02, 0), bevel=0.05)
    box("back", (0, 1.6, 3.1), (10.4, 0.6, 4.6), rust, rot=(0.0, -0.03, 0), bevel=0.04)
    box("head", (0.2, 0.1, 5.7), (10.6, 3.4, 0.8), rust, rot=(0.02, -0.04, 0), bevel=0.05)
    sphere("mosscap", (-2.5, 0.4, 6.15), 1, moss, scale=(3.5, 1.6, 0.35))
    for i in range(N + 1):
        x = -(N) * PITCH / 2 + i * PITCH
        box(f"rib{i}", (x, -1.2, 3.1), (0.26, 0.8, 4.6), rust if i % 2 else iron, rot=(0, 0.02 * (i - 3), 0), bevel=0.03)
        for k in range(5):
            sphere(f"rivet{i}{k}", (x, -1.62, 1.4 + k * 0.9), 0.07, iron)
    box("patchplate", (PX[1], -1.25, 5.3), (1.3, 0.1, 0.9), patch)
    box("patchplate2", (PX[4], -1.25, 1.2), (1.2, 0.1, 0.6), patch)
    for k in range(3):  # scaffold planks: your repairs
        box(f"plank{k}", (3.5, -2.1, 2.0 + k * 1.3), (4.5, 0.5, 0.08), plank)
    for x in (1.4, 5.6):
        box(f"pole{x}", (x, -2.3, 2.6), (0.12, 0.12, 5.2), plank)
    for s, h in ((-1, 9.5), (1, 6.0)):  # one tower whole, one broken
        cyl(f"stack{s}", (s * 6.9, 0, h / 2), 0.9, h, rust, rot=(0.0, 0.05 * s, 0))
        torus(f"band{s}", (s * 6.9, 0, h * 0.6), 0.95, 0.1, iron)
        cone(f"sfire{s}", (s * 6.9, 0, h + 0.9), 0.7, 0.0, 1.8, fire)
    box("lever_base", (0, -3.3, 0.9), (1.0, 0.8, 0.8), patch, bevel=0.04)
    cyl("lever", (0, -3.3, 1.8), 0.06, 1.2, iron, rot=(0.35, 0, 0))
    person((1.4, -3.9), mat("fig", (0.85, 0.6, 0.25), 0.5))
    light_area((-8, -10, 14), (math.radians(50), 0, math.radians(-35)), 12, 2200, (1, 0.92, 0.85))
    return S

STYLES = dict(stone=style_stone, brass=style_brass, monolith=style_monolith, ruin=style_ruin)

def build(name):
    reset()
    S = STYLES[name]()
    mechanism(S); flywheel_and_beam(S)
    camera((-9.5, -15.5, 4.2), (0.2, 0.5, 4.6), 24)
    bpy.context.scene.render.filepath = os.path.join(OUT, f"relic_{name}.png")
    bpy.ops.render.render(write_still=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"relic_{name}.blend"))

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
for s in (args or list(STYLES)):
    build(s)
