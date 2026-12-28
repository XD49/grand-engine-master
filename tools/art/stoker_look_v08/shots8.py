# MOB-LOOK-6 / stoker_look_v08: the reworked low-poly Stoker at 1.0 m (player waist), dome core8 on a side hinge.
# shots: look | close | coremech | turn | edge | night | frozen | fog25 | fog38 | grilles | core | ortho_front | ortho_side
# was: MOB-LOOK-5b / stoker_look_v07 (mech joints + realism; copy of shots6 with DET = the _mech blend):
# MOB-LOOK-5 / stoker_look_v06: the director's Stoker (his proportions, locked) with added detail, in the v02-v04 scenes.
# usage: blender -b --python shots6.py -- <shot> <opt> <outdir>
#   shot: look | turn | edge | night | frozen | fog25 | fog38 | core | grilles | ortho_front | ortho_side
#   opt : his | det | detv (det = detailed, no vent; detv = detailed with the vent stub) ; for core shots: variant A..E
import bpy, math, sys, os
from mathutils import Vector, Euler, Matrix
V4 = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v04/stoker4.py"
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v08"
ROOTD = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G"
HIS, DET = f"{ROOTD}/stoker_G_director_v01.blend", f"{ROOTD}/stoker_G_v08_mech.blend"
src = open(V4, encoding="utf-8").read(); src = src[:src.index("exec(open(\"D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v03/fpart.py\"")]
__file__ = V4; exec(src)                                    # world, fog pass, sky/ground/campfire/trees/smoke/camera/render
exec(open(HERE + "/lib8.py", encoding="utf-8").read())
OPT = LOOK; VARIANT = os.environ.get("VARIANT", "A")
n_load = [0]
def load(kind="detv", loc=(0, 0, 0), yaw=0.0, core_in=True, glow=1.0, frozen=False, snow=None, his_s=1.25, stick=True):
    """append the robot (his file or the detailed copy) as one rigid group under its root, placed at loc/yaw."""
    path = HIS if kind == "his" else DET
    with bpy.data.libraries.load(path, link=False) as (s_, d_):
        names = [n for n in s_.objects if not n.startswith("REF_")]; d_.objects = list(names)
    col = bpy.data.collections.new(f"robot{n_load[0]}"); sc.collection.children.link(col); n_load[0] += 1
    for o in d_.objects:
        if o is None: continue
        col.objects.link(o)
    objs = [o for o in d_.objects if o]; BYN = {n: o for n, o in zip(names, d_.objects) if o}   # names get renumbered on a 2nd append
    root = [o for n, o in BYN.items() if n.startswith("root_G")][0]
    if kind == "his":                                         # his torso is unparented: carry it with the robot
        tor = BYN["Cube.013"]; bd = [o for n, o in BYN.items() if n.startswith("body_G")][0]; setp(tor, bd)
    for o in objs:
        d6 = o.get("d6", "")
        if kind == "det" and d6 == "vent": o.hide_render = True
        if d6 == "stick" and not stick: o.hide_render = True
        if not core_in and (d6 == "core" or (o.parent and o.parent.get("d6") == "core")): o.hide_render = True
        if o.type == "LIGHT":
            o.data.energy = o.data.energy if (core_in and glow > 0 and not frozen) else 0.0
    if kind != "his" and (frozen or glow == 0 or not core_in):
        for o in objs:
            if o.type == "MESH":
                for sl in o.material_slots:
                    m = sl.material
                    if m and m.name.startswith("c6"): m = m.copy(); sl.link = "OBJECT"; sl.material = m
                    if m and m.name.startswith("c6") and "Emission Strength" in m.node_tree.nodes["Principled BSDF"].inputs:
                        b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Emission Strength"].default_value = 0.0
                        b.inputs["Base Color"].default_value = (0.07, 0.065, 0.065, 1)
    if frozen and kind != "his":
        cp = {}
        for o in objs:
            if o.type != "MESH": continue
            for sl in o.material_slots:
                m0 = sl.material
                if m0 and m0.name.startswith("m6"):
                    if m0.name not in cp: cp[m0.name] = m0.copy()
                    sl.link = "OBJECT"; sl.material = cp[m0.name]
        for m in cp.values():
            N = m.node_tree.nodes; b = N["Principled BSDF"]
            if not b.inputs["Base Color"].links:
                c_ = b.inputs["Base Color"].default_value; b.inputs["Base Color"].default_value = [c_[i] * 0.65 + (0.74, 0.78, 0.84, 1)[i] * 0.35 for i in range(4)]; continue
            lk = b.inputs["Base Color"].links[0]
            mx = N.new("ShaderNodeMix"); mx.data_type = "RGBA"; mx.inputs[0].default_value = 0.35; mx.inputs[7].default_value = (0.74, 0.78, 0.84, 1)
            m.node_tree.links.new(lk.from_socket, mx.inputs[6]); m.node_tree.links.new(mx.outputs[2], b.inputs["Base Color"])
    if kind == "his": root.scale = tuple(v * his_s for v in root.scale)        # his 80 cm model, shown at the new 1.0 m size unless his_s=1
    root.location = loc; root.rotation_euler = (0, 0, math.radians(yaw)); bpy.context.view_layer.update()
    return root, objs
def vent_tip(objs):
    t = [o for o in objs if o.name.startswith("vent_tip")]
    return t[0].matrix_world.translation.copy() if t else None


S = 1.25; KC = 0.11 / 0.14          # world core: 22 cm drum
DUSK = dict(col=(0.36, 0.40, 0.50), strength=0.55, sun_e=1.0, sun_col=(0.80, 0.84, 0.95), sun_rot=(math.radians(78), 0, math.radians(-35)))
def find(objs, prefix): return [o for o in objs if o.name.startswith(prefix)][0]
def player(loc, yaw=0.0, grey=True):
    """Body B, the stand-in player (1.81 m), rest pose."""
    bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB.fbx")
    objs = list(bpy.context.selected_objects); sil = emat("player", (0.30, 0.31, 0.33), 0.8)
    for o in objs:
        if o.type == "MESH" and grey: o.data.materials.clear(); o.data.materials.append(sil)
    rt = [o for o in objs if o.parent is None][0]; bpy.context.view_layer.update()
    ms = [o for o in objs if o.type == "MESH"]
    zmin = min((o.matrix_world @ Vector(c)).z for o in ms for c in o.bound_box); h = max((o.matrix_world @ Vector(c)).z for o in ms for c in o.bound_box) - zmin
    rt.location.z -= zmin; rt.location.x += loc[0]; rt.location.y += loc[1]; rt.rotation_euler.z += math.radians(yaw); bpy.context.view_layer.update()
    return rt, objs, h
if SHOT == "look":
    sky(**DUSK); ground(disp=0.01)
    r, objs = load(OPT, (0, 0, 0), yaw=-28)
    camera((0.45, -1.19, 0.88), (0.0, 0.0, 0.72), lens=55, res=(1000, 1000)); render(f"{OPT}_look_chest.png")
    r.rotation_euler.z = math.radians(-150); bpy.context.view_layer.update()
    camera((0.45, -1.19, 0.88), (0.0, 0.0, 0.72), lens=55, res=(1000, 1000)); render(f"{OPT}_look_back.png")
elif SHOT == "close":         # shoulder (back 3/4), hand with a stick, knee/ankle/foot, back with vent and hatches
    sky(**DUSK); ground(disp=0.01)
    r, objs = load(OPT, (0, 0, 0), yaw=0)
    camera((-0.66, 0.50, 0.98), (-0.17, 0.0, 0.76), lens=60, res=(900, 900)); render(f"{OPT}_c_shoulder.png")
    camera((-0.80, -0.55, 0.62), (-0.21, 0.0, 0.44), lens=50, res=(900, 900)); render(f"{OPT}_c_hand.png")
    camera((0.80, -0.62, 0.30), (0.12, -0.03, 0.17), lens=50, res=(900, 900)); render(f"{OPT}_c_leg.png")
    camera((0.40, 1.05, 0.95), (0.0, 0.05, 0.72), lens=45, res=(900, 900)); render(f"{OPT}_c_back.png")
elif SHOT == "coremech":      # the core door: shut, swung open with wood going in, lifted off its pins
    sky(**DUSK); ground(disp=0.01)
    r, objs = load(OPT, (0, 0, 0), yaw=0, stick=False)
    sw = find(objs, "core_swing"); bp = find(objs, "basket_ref") if False else None
    wood = emat("m6wood", (0.20, 0.15, 0.10), 0.9)
    cam = ((0.55, -0.95, 0.95), (0.03, -0.05, 0.70), 45)
    camera(cam[0], cam[1], lens=cam[2], res=(900, 900)); render(f"{OPT}_m_shut.png")
    sw.rotation_euler.z = math.radians(115); bpy.context.view_layer.update()
    cr = find(objs, "heat_core8"); bc = cr.matrix_world @ Vector((0, 0.085, 0))          # basket centre in world
    sticks = []
    for i, (dx, dz, a, b) in enumerate(((0.0, 0.13, 20, 70), (-0.02, 0.0, 70, 90))):
        bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.018, depth=0.30, location=bc + Vector((dx, 0, dz)), rotation=(math.radians(b), 0, math.radians(a)))
        o = bpy.context.object; o.data.materials.append(wood); sticks.append(o)
    camera(cam[0], cam[1], lens=cam[2], res=(900, 900)); render(f"{OPT}_m_open.png")
    for o in sticks: bpy.data.objects.remove(o)
    sw.rotation_euler.z = math.radians(100); sw.location = (0.0, -0.03, 0.10); bpy.context.view_layer.update()   # lifted straight up the hinge pin
    camera(cam[0], cam[1], lens=cam[2], res=(900, 900)); render(f"{OPT}_m_lift.png")
elif SHOT == "turn":          # player (1.8 m) | his v01 (0.8 m) | mine at 1.0 m in four views
    sky(**DUSK); ground(disp=0.02)
    load("his", (-2.35, 0, 0), yaw=0, his_s=1.0)
    player((-1.45, 0.05), 0)
    for i, a in enumerate((0, -40, -90, 180)): load(OPT, (-0.5 + 0.85 * i, 0, 0), yaw=a)
    bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.004, depth=4.6, location=(-0.15, 0.35, 1.0), rotation=(0, math.pi / 2, 0))
    bpy.context.object.data.materials.append(emat("mark", (0.6, 0.15, 0.1), 0.6, (0.6, 0.15, 0.1), 0.6))   # 1.0 m line
    camera((-0.15, -8.6, 0.95), (-0.15, 0, 0.85), lens=50, res=(1600, 760)); render(f"{OPT}_turn.png")
elif SHOT == "edge":
    sky((0.30, 0.34, 0.44), 0.32, 0.45, (0.75, 0.80, 0.95), (math.radians(84), 0, math.radians(-35))); ground(); FOGD = 0.07
    for x, y, h in ((-3, 12, 8), (2.5, 15, 9), (5, 9, 7), (-6, 18, 9), (0.8, 24, 10), (-9, 10, 7), (8, 20, 9)): dead_tree((x, y, 0), h)
    campfire((-0.55, 1.5, 0), 0.95, 70)
    r, objs = load(OPT, (0.45, 7.5, 0), yaw=-10)
    if vent_tip(objs) is not None and OPT != "det": smoke(vent_tip(objs), 1.0)
    camera((0.10, -1.2, 0.85), (0.10, 7.5, 0.32), lens=40); render(f"{OPT}_edge.png")
elif SHOT == "night":
    sky((0.05, 0.07, 0.13), 0.22, 0.12, (0.6, 0.7, 1.0), (math.radians(55), 0, math.radians(40))); ground(); FOGD = 0.05
    for x, y, h in ((-3, 6, 8), (3, 8, 9), (6, 4, 7), (-6, 10, 9)): dead_tree((x, y, 0), h)
    campfire((0, 0, 0), 0.75, 35)
    for i, a in enumerate((90, 210, 330)):
        p = (math.cos(math.radians(a)) * 0.95, math.sin(math.radians(a)) * 0.95, 0)
        r, objs = load(OPT, p, yaw=a - 90)
        if vent_tip(objs) is not None and OPT != "det": smoke(vent_tip(objs), 0.8, 8)
    camera((1.45, -2.9, 1.4), (0, 0.05, 0.38), lens=38); render(f"{OPT}_night.png")
elif SHOT == "frozen":
    sky((0.38, 0.41, 0.48), 0.55, 0.55, (0.85, 0.87, 0.95), (math.radians(70), 0, math.radians(-60))); ground(disp=0.03); FOGD = 0.04
    for x, y, h in ((-4, 9, 8), (3.5, 12, 9)): dead_tree((x, y, 0), h)
    r, objs = load(OPT, (0, 0.0, 0.0), yaw=20, frozen=True)
    r.rotation_euler = (math.radians(-78), 0, math.radians(20)); r.location = (0, 0.0, 0.16); bpy.context.view_layer.update()
    footprints((2.4, 5.5, 0), (0.6, 0.9, 0)); drift((0.15, 0.25, 0), 20, 1.0)
    camera((1.65, -1.9, 1.0), (0.0, 0.3, 0.15), lens=36); render(f"{OPT}_frozen.png")
elif SHOT.startswith("fog"):
    D = int(SHOT[3:]); sky(**DUSK); ground(); FOGD = 0.028
    for i, k in enumerate(("his", "detv")): load(k, (-0.9 + 1.8 * i, D, 0), yaw=-15 + 8 * i)
    camera((0, -1.0, 1.55), (0, D, 0.6), lens=55); render(f"fog_{D}m.png")
elif SHOT == "grilles":       # lead L and alternative M, lit (top) and unlit (bottom), 22 cm drum, front 3/4
    sky(**DUSK); ground(disp=0.0)
    for j, W in enumerate((1.0, 0.0)):
        for i, v in enumerate(CORE8):
            core8(None, (-0.16 + 0.32 * i, 0, 0.13 + 0.30 * (1 - j)), v, W, KC, (math.radians(-4), 0, math.radians(-18)), name=f"g{v}{j}")
    camera((0.25, -1.45, 0.42), (0, 0, 0.28), lens=50, res=(1100, 900)); render("grilles.png")
elif SHOT == "core":          # robot with the drum off | drum on the snow | the same drum on the player's pack
    sky(**DUSK); ground(disp=0.02)
    load("detv", (-1.15, 0, 0), yaw=-20, core_in=False, stick=False)
    core8(None, (-0.2, -0.05, 0.11), VARIANT if VARIANT in CORE8 else "L", 1.0, KC, (math.radians(-90), 0, math.radians(-25)), name="core_alone")
    rt, pobjs, hgt = player((1.1, 0.3), 0)
    ms = [o for o in pobjs if o.type == "MESH"]
    yback = max((o.matrix_world @ Vector(c)).y for o in ms for c in o.bound_box if (o.matrix_world @ Vector(c)).z > 1.1)
    pk = bpy.data.objects.new("pack", None); sc.collection.objects.link(pk); pk.location = (1.1, 0.3, 0)
    steel = emat("packsteel", (0.28, 0.29, 0.30), 0.45, metal=0.8); cloth = emat("packcloth", (0.30, 0.29, 0.26), 0.95)
    def pbox(m, size, loc):
        bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.scale = size; o.data.materials.append(m); setp(o, pk); return o
    yb = yback - 0.02; zc = 1.30
    pbox(cloth, (0.30, 0.14, 0.42), (1.1, yb + 0.07, 1.25))                              # pack body (smaller: the 22 cm drum)
    pbox(steel, (0.27, 0.025, 0.27), (1.1, yb + 0.152, zc))                               # mounting plate
    bpy.ops.mesh.primitive_cylinder_add(vertices=20, radius=0.105, depth=0.02, location=(1.1, yb + 0.168, zc), rotation=(math.pi / 2, 0, 0)); o = bpy.context.object
    o.data.materials.append(emat("m6firebox", (0.02, 0.018, 0.017), 0.9, (1.0, 0.28, 0.05), 0.25)); setp(o, pk)
    hx = 1.1 + 0.158 * KC                                                                  # the same hinge pin as on the chest (core +X side faces away: drum is turned)
    pc = core8(None, (1.1, yb + 0.165 + 0.035 * KC + 0.02, zc), "L", 1.0, KC, (0, 0, math.pi), name="core_pack"); setp(pc, pk)
    for z in (-0.075, 0.075):
        pbox(steel, (0.02, 0.022, 0.012), (1.1 - 0.158 * KC, yb + 0.175, zc + (z - math.copysign(0.03, z)) * KC))
    bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.0035 * S, depth=0.215 * KC, location=(1.1 - 0.158 * KC, yb + 0.175 + 0.02 + 0.0, zc)); o = bpy.context.object
    o.data.materials.append(steel); setp(o, pk)
    rt.parent = pk; rt.matrix_parent_inverse = pk.matrix_world.inverted()
    pk.rotation_euler.z = math.radians(180 + 30)
    camera((0.1, -4.0, 1.05), (0.1, 0, 0.65), lens=40, res=(1280, 800)); render(f"core_{VARIANT}.png")
elif SHOT.startswith("ortho"):   # silhouette masks at 1.0 m: 1000 px per 1.25 m (1 px = 1.25 mm); his v01 scaled x1.25 to compare shape
    sc.render.film_transparent = True; sky((1, 1, 1), 1.0, 0.0, (1, 1, 1), (0, 0, 0))
    r, objs = load(OPT, (0, 0, 0), stick=False)
    c = bpy.data.objects.new("ocam", bpy.data.cameras.new("ocam")); sc.collection.objects.link(c); sc.camera = c
    c.data.type = "ORTHO"; c.data.ortho_scale = 1.25; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
    if SHOT == "ortho_front": c.location = (0, -5, 0.525); c.rotation_euler = (math.radians(90), 0, 0)
    else: c.location = (5, 0, 0.525); c.rotation_euler = (math.radians(90), 0, math.radians(90))
    sc.eevee.taa_render_samples = 4; render(f"{OPT}_{SHOT}.png")
print("SHOT DONE", SHOT, OPT)
