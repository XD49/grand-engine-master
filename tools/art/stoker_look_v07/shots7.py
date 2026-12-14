# MOB-LOOK-5b / stoker_look_v07 (mech joints + realism; copy of shots6 with DET = the _mech blend):
# MOB-LOOK-5 / stoker_look_v06: the director's Stoker (his proportions, locked) with added detail, in the v02-v04 scenes.
# usage: blender -b --python shots6.py -- <shot> <opt> <outdir>
#   shot: look | turn | edge | night | frozen | fog25 | fog38 | core | grilles | ortho_front | ortho_side
#   opt : his | det | detv (det = detailed, no vent; detv = detailed with the vent stub) ; for core shots: variant A..E
import bpy, math, sys, os
from mathutils import Vector, Euler, Matrix
V4 = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v04/stoker4.py"
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v06"
ROOTD = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G"
HIS, DET = f"{ROOTD}/stoker_G_director_v01.blend", f"{ROOTD}/stoker_G_director_v01_mech.blend"
src = open(V4, encoding="utf-8").read(); src = src[:src.index("exec(open(\"D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v03/fpart.py\"")]
__file__ = V4; exec(src)                                    # world, fog pass, sky/ground/campfire/trees/smoke/camera/render
exec(open(HERE + "/lib6.py", encoding="utf-8").read())
OPT = LOOK; VARIANT = os.environ.get("VARIANT", "A")
n_load = [0]
def load(kind="detv", loc=(0, 0, 0), yaw=0.0, core_in=True, glow=1.0, frozen=False, snow=None):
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
    root.location = loc; root.rotation_euler = (0, 0, math.radians(yaw)); bpy.context.view_layer.update()
    return root, objs
def vent_tip(objs):
    t = [o for o in objs if o.name.startswith("vent_tip")]
    return t[0].matrix_world.translation.copy() if t else None

K6 = 0.076 / 0.14
DUSK = dict(col=(0.36, 0.40, 0.50), strength=0.55, sun_e=1.0, sun_col=(0.80, 0.84, 0.95), sun_rot=(math.radians(78), 0, math.radians(-35)))
if SHOT == "look":            # close-up of chest and head, front 3/4, plus a side 3/4 (two frames)
    sky(**DUSK); ground(disp=0.01)
    r, objs = load(OPT, (0, 0, 0), yaw=-28)
    camera((0.36, -0.95, 0.70), (0.0, 0.0, 0.58), lens=55, res=(1000, 1000)); render(f"{OPT}_look_chest.png")
    r.rotation_euler.z = math.radians(-150); bpy.context.view_layer.update()
    camera((0.36, -0.95, 0.70), (0.0, 0.0, 0.58), lens=55, res=(1000, 1000)); render(f"{OPT}_look_back.png")
elif SHOT == "mech":          # joint + realism close-ups: shoulder (back 3/4), hip + knee (side low), firebox door open (front low)
    sky(**DUSK); ground(disp=0.01)
    r, objs = load(OPT, (0, 0, 0), yaw=0)
    for o in objs:
        if o.name.startswith("firebox_door") and o.type == "EMPTY": door = o
    camera((-0.55, 0.42, 0.78), (-0.14, 0.0, 0.60), lens=60, res=(900, 900)); render(f"{OPT}_mech_shoulder.png")
    camera((0.75, -0.45, 0.30), (0.09, 0.0, 0.26), lens=50, res=(900, 900)); render(f"{OPT}_mech_hipknee.png")
    door.rotation_euler.z = math.radians(-105); bpy.context.view_layer.update()
    camera((0.22, -0.70, 0.36), (0.0, -0.06, 0.40), lens=55, res=(900, 900)); render(f"{OPT}_mech_door.png")
elif SHOT == "turn":
    sky(**DUSK); ground(disp=0.02)
    for i, a in enumerate((0, -40, -90, 180)): load(OPT, (-1.2 + 0.8 * i, 0, 0), yaw=a)
    camera((0, -6.0, 0.55), (0, 0, 0.42), lens=68, res=(1400, 560)); render(f"{OPT}_turn.png")
elif SHOT == "edge":
    sky((0.30, 0.34, 0.44), 0.32, 0.45, (0.75, 0.80, 0.95), (math.radians(84), 0, math.radians(-35))); ground(); FOGD = 0.07
    for x, y, h in ((-3, 12, 8), (2.5, 15, 9), (5, 9, 7), (-6, 18, 9), (0.8, 24, 10), (-9, 10, 7), (8, 20, 9)): dead_tree((x, y, 0), h)
    campfire((-0.55, 1.5, 0), 0.95, 70)
    r, objs = load(OPT, (0.45, 7.5, 0), yaw=-10)
    if vent_tip(objs) is not None and OPT != "det": smoke(vent_tip(objs), 1.0)
    camera((0.10, -1.2, 0.80), (0.10, 7.5, 0.25), lens=40); render(f"{OPT}_edge.png")
elif SHOT == "night":
    sky((0.05, 0.07, 0.13), 0.22, 0.12, (0.6, 0.7, 1.0), (math.radians(55), 0, math.radians(40))); ground(); FOGD = 0.05
    for x, y, h in ((-3, 6, 8), (3, 8, 9), (6, 4, 7), (-6, 10, 9)): dead_tree((x, y, 0), h)
    campfire((0, 0, 0), 0.75, 35)
    for i, a in enumerate((90, 210, 330)):
        p = (math.cos(math.radians(a)) * 0.75, math.sin(math.radians(a)) * 0.75, 0)
        r, objs = load(OPT, p, yaw=a - 90)                       # all face the fire (front = -Y)
        if vent_tip(objs) is not None and OPT != "det": smoke(vent_tip(objs), 0.8, 8)
    camera((1.15, -2.35, 1.15), (0, 0.05, 0.3), lens=38); render(f"{OPT}_night.png")
elif SHOT == "frozen":
    sky((0.38, 0.41, 0.48), 0.55, 0.55, (0.85, 0.87, 0.95), (math.radians(70), 0, math.radians(-60))); ground(disp=0.03); FOGD = 0.04
    for x, y, h in ((-4, 9, 8), (3.5, 12, 9)): dead_tree((x, y, 0), h)
    r, objs = load(OPT, (0, 0.0, 0.0), yaw=20, frozen=True)
    r.rotation_euler = (math.radians(-78), 0, math.radians(20)); r.location = (0, 0.0, 0.13); bpy.context.view_layer.update()   # fallen on its back
    footprints((2.4, 5.5, 0), (0.6, 0.9, 0)); drift((0.15, 0.25, 0), 20, 1.0)
    camera((1.35, -1.55, 0.85), (0.0, 0.25, 0.12), lens=36); render(f"{OPT}_frozen.png")
elif SHOT.startswith("fog"):
    D = int(SHOT[3:]); sky(**DUSK); ground(); FOGD = 0.028
    for i, k in enumerate(("his", "detv")): load(k, (-0.8 + 1.6 * i, D, 0), yaw=-15 + 8 * i)
    camera((0, -1.0, 1.55), (0, D, 0.5), lens=55); render(f"fog_{D}m.png")
elif SHOT == "grilles":       # five grille designs on the same core (his socket size), lit (top) and unlit (bottom)
    sky(**DUSK); ground(disp=0.0)
    for j, W in enumerate((1.0, 0.0)):
        for i, v in enumerate(VARIANTS):
            c = core6(None, (-0.36 + 0.18 * i, 0, 0.085 + 0.19 * (1 - j)), v, W, K6, (math.radians(-4), 0, 0), name=f"g{v}{j}")
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0.05, 0.13)); st_ = bpy.context.object; st_.scale = (0.95, 0.04, 0.012)
    st_.data.materials.append(emat("shelf", (0.30, 0.31, 0.32), 0.6))
    camera((0, -1.25, 0.20), (0, 0, 0.18), lens=50, res=(1400, 640)); render(f"grilles.png")
elif SHOT == "core":          # core out: body with the empty socket, core alone on the snow, core on the player's pack
    sky(**DUSK); ground(disp=0.02)
    load("detv", (-1.05, 0, 0), yaw=-20, core_in=False)
    c = core6(None, (0, -0.02, 0.078), VARIANT, 1.0, K6, (0, 0, math.radians(-15)), name="core_alone")
    bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/Mannequin/Mannequin_v01.fbx")
    objs = list(bpy.context.selected_objects); sil = emat("player", (0.30, 0.31, 0.33), 0.8)
    for o in objs:
        if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(sil)
    rt = [o for o in objs if o.parent is None][0]; bpy.context.view_layer.update()
    h = max((o2.matrix_world @ Vector(cc)).z for o2 in objs if o2.type == "MESH" for cc in o2.bound_box); f = 1.8 / h
    rt.scale = tuple(v * f for v in rt.scale); rt.location = (1.25, 0.25, 0); bpy.context.view_layer.update()
    yback = max((o2.matrix_world @ Vector(cc)).y for o2 in objs if o2.type == "MESH" for cc in o2.bound_box)
    pk = bpy.data.objects.new("pack", None); sc.collection.objects.link(pk); pk.location = (1.25, 0.25, 0)
    steel = emat("packsteel", (0.28, 0.29, 0.30), 0.45, metal=0.8)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(1.25, yback + 0.10, 1.25)); pb = bpy.context.object; pb.scale = (0.34, 0.20, 0.50); pb.data.materials.append(emat("packcloth", (0.30, 0.29, 0.26), 0.95)); setp(pb, pk)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(1.25, yback + 0.215, 1.31)); pp = bpy.context.object; pp.scale = (0.32, 0.03, 0.31); pp.data.materials.append(steel); setp(pp, pk)
    # the pack bay is the approved 28 cm; the 15 cm core sits in an adapter plate
    bpy.ops.mesh.primitive_torus_add(major_radius=0.14, minor_radius=0.01, location=(1.25, yback + 0.232, 1.31), rotation=(math.pi / 2, 0, 0)); tb = bpy.context.object; tb.data.materials.append(steel); setp(tb, pk)
    bpy.ops.mesh.primitive_cylinder_add(radius=0.135, depth=0.01, location=(1.25, yback + 0.234, 1.31), rotation=(math.pi / 2, 0, 0)); ad = bpy.context.object; ad.data.materials.append(emat("adapter", (0.22, 0.22, 0.23), 0.6, metal=0.6)); setp(ad, pk)
    pc = core6(None, (1.25, yback + 0.25, 1.31), VARIANT, 1.0, K6, (0, 0, math.pi), name="core_pack"); setp(pc, pk)
    rt.parent = pk; rt.matrix_parent_inverse = pk.matrix_world.inverted()
    pk.rotation_euler.z = math.radians(180 + 25)
    camera((0.15, -3.6, 1.0), (0.15, 0, 0.6), lens=40, res=(1280, 800)); render(f"core_{VARIANT}.png")
elif SHOT.startswith("ortho"):   # silhouette masks, 1000 px/m, for the proof overlay (his vs detailed)
    sc.render.film_transparent = True; sky((1, 1, 1), 1.0, 0.0, (1, 1, 1), (0, 0, 0))
    r, objs = load(OPT, (0, 0, 0))
    c = bpy.data.objects.new("ocam", bpy.data.cameras.new("ocam")); sc.collection.objects.link(c); sc.camera = c
    c.data.type = "ORTHO"; c.data.ortho_scale = 1.0; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
    if SHOT == "ortho_front": c.location = (0, -5, 0.42); c.rotation_euler = (math.radians(90), 0, 0)
    else: c.location = (5, 0, 0.42); c.rotation_euler = (math.radians(90), 0, math.radians(90))
    for o in objs:
        if o.type == "MESH" and not o.hide_render: o.data.materials.clear() if False else None
    sc.eevee.taa_render_samples = 4; render(f"{OPT}_{SHOT}.png")
print("SHOT DONE", SHOT, OPT)
