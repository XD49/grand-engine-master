# Reference file for the director to model the relic in: game-true sizes and a rig template.
#   - 1 Blender unit = 1 m = 1 game tile. Tile centres sit on whole numbers (as in Grid.ToWorld).
#   - The Grand Engine footprint is 31 x 31 tiles: -15.5 .. +15.5 m (EngineCore.R = 15, Half = 15.5).
#   - Belt track 0.92 m wide, 1 m long, 0.12 m tall. Player capsule 1.8 m tall, radius 0.35.
#   - Blender +Y = north (Unity +Z), +X = east. South (-Y) is side 2, the first side to open.
# Also holds RIG_EXAMPLE: names and pivots the game code drives (crank, pins, pistons, rods,
# flywheel, flames) and a preview script (Text editor: rig_preview.py -> Run Script, then play).
# Run: blender --background --factory-startup --python tools/blender/make_relic_reference.py
import bpy, bmesh, math, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "_RelicReference")
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
S = bpy.context.scene
S.unit_settings.system = "METRIC"; S.unit_settings.scale_length = 1.0
R, HALF = 15, 15.5

def coll(name, parent=None):
    c = bpy.data.collections.new(name); (parent or S.collection).children.link(c); return c
REF = coll("REF_DoNotEdit"); RIG = coll("RIG_EXAMPLE"); MODEL = coll("MODEL_HERE")
CUR = [REF]
def link(o):
    for c in o.users_collection: c.objects.unlink(o)
    CUR[0].objects.link(o); return o

def mat(name, col, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    m.diffuse_color = (*col, alpha)                       # what Solid view shows
    b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*col, 1)
    return m
M_T1 = mat("ref_tile_a", (0.32, 0.33, 0.35)); M_T2 = mat("ref_tile_b", (0.27, 0.28, 0.3))
M_EDGE = mat("ref_edge_ring", (0.85, 0.45, 0.12)); M_CENTRE = mat("ref_centre", (0.8, 0.15, 0.1))
M_BELT = mat("ref_belt", (0.2, 0.42, 0.46)); M_CHEV = mat("ref_chevron", (1.0, 0.85, 0.3))
M_ORE = mat("ref_ore", (0.55, 0.35, 0.2)); M_BAR = mat("ref_bar", (0.9, 0.75, 0.3))
M_PLAYER = mat("ref_player", (0.95, 0.7, 0.15)); M_OUT = mat("ref_outside", (0.14, 0.15, 0.16))
M_RIG = mat("rig_steel", (0.55, 0.56, 0.6)); M_PIN = mat("rig_pin", (0.9, 0.2, 0.2)); M_FLAME = mat("rig_flame", (1.0, 0.55, 0.2))

def mesh_obj(name, verts, faces, m_list, face_mats=None):
    me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.update()
    for m in m_list: me.materials.append(m)
    if face_mats:
        for p, i in zip(me.polygons, face_mats): p.material_index = i
    o = bpy.data.objects.new(name, me); CUR[0].objects.link(o); return o
def box(name, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(m); return link(o)
def cyl(name, r, h, loc, m, rot=(0, 0, 0), v=12):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=loc, rotation=rot)
    o = bpy.context.object; o.name = name; o.data.materials.append(m); return link(o)
def text(name, body, loc, size=0.8, rot=(0, 0, 0)):
    cu = bpy.data.curves.new(name, "FONT"); cu.body = body; cu.size = size; cu.align_x = "CENTER"
    o = bpy.data.objects.new(name, cu); o.location = loc; o.rotation_euler = rot; CUR[0].objects.link(o); return o
def parent_keep(child, parent):
    bpy.context.view_layer.update()
    w = child.matrix_world.copy(); child.parent = parent
    child.matrix_parent_inverse = parent.matrix_world.inverted(); child.matrix_world = w

def empty(name, loc, kind="PLAIN_AXES", size=0.3, parent=None):
    o = bpy.data.objects.new(name, None); o.empty_display_type = kind; o.empty_display_size = size
    o.location = loc; CUR[0].objects.link(o)
    if parent: parent_keep(o, parent)
    return o

# ---------------- REF: tiles ----------------
verts, faces, fm = [], [], []
for ty in range(-R, R + 1):
    for tx in range(-R, R + 1):
        b = len(verts)
        verts += [(tx - 0.5, ty - 0.5, 0), (tx + 0.5, ty - 0.5, 0), (tx + 0.5, ty + 0.5, 0), (tx - 0.5, ty + 0.5, 0)]
        faces.append((b, b + 1, b + 2, b + 3))
        edge = abs(tx) == R or abs(ty) == R
        fm.append(3 if (tx, ty) == (0, 0) else 2 if edge else (tx + ty) % 2)
tiles = mesh_obj("Tiles_31x31_1m", verts, faces, [M_T1, M_T2, M_EDGE, M_CENTRE], fm)
tiles.location.z = -0.001
# a ring of outside tiles where belts stand to feed a side
verts, faces = [], []
for ty in range(-R - 3, R + 4):
    for tx in range(-R - 3, R + 4):
        if max(abs(tx), abs(ty)) <= R: continue
        b = len(verts)
        verts += [(tx - 0.48, ty - 0.48, 0), (tx + 0.48, ty - 0.48, 0), (tx + 0.48, ty + 0.48, 0), (tx - 0.48, ty + 0.48, 0)]
        faces.append((b, b + 1, b + 2, b + 3))
mesh_obj("Tiles_Outside_Belt_Rows", verts, faces, [M_OUT]).location.z = -0.002
# footprint outline as a wire box (31 x 31, 20 m tall for a sense of the volume)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 10)); fb = bpy.context.object
fb.name = "Footprint_31x31m_Volume"; fb.scale = (31, 31, 20); bpy.ops.object.transform_apply(scale=True)
fb.display_type = "WIRE"; fb.hide_render = True; link(fb)
cyl("Pit_Guide_r3m", 3.0, 0.02, (0, 0, 0.01), M_CENTRE, v=24).display_type = "WIRE"

# labels (lying on the ground outside each side)
for name, body, loc, rz in (
        ("Label_S", "SOUTH  side 2  (Unity -Z)\nopens first, faces the factory", (0, -HALF - 8.5, 0.02), 0),
        ("Label_N", "NORTH  side 0  (Unity +Z)", (0, HALF + 4.5, 0.02), 0),
        ("Label_E", "EAST  side 1  (Unity +X)", (HALF + 4.5, 0, 0.02), math.pi / 2),
        ("Label_W", "WEST  side 3  (Unity -X)", (-HALF - 4.5, 0, 0.02), math.pi / 2)):
    text(name, body, loc, 0.9, (0, 0, rz))
text("Label_Size", "31 x 31 tiles = 31 x 31 m   (1 tile = 1 m, centre tile at 0,0)", (0, -HALF - 11, 0.02), 0.7)

# belts at the south edge: two feeding in, one carrying bars out
def belt(name, tx, ty, dir_deg):
    b = box(name, (0.92, 1.0, 0.12), (tx, ty, 0.06), M_BELT, rot=(0, 0, math.radians(dir_deg)))
    for sx in (-0.15, 0.15):
        c = box(name + "_chev", (0.06, 0.45, 0.03), (tx + sx * math.cos(math.radians(dir_deg)), ty + sx * math.sin(math.radians(dir_deg)), 0.135), M_CHEV,
                rot=(0, 0, math.radians(dir_deg) + (-1 if sx < 0 else 1) * math.radians(45)))
    return b
for i, ty in enumerate((-19, -18, -17, -16)):
    belt(f"Belt_In_A_{i}", -6, ty, 0)
    belt(f"Belt_In_B_{i}", -9, ty, 0)
    belt(f"Belt_Out_{i}", 7, ty, 180)
for k in range(3):
    box(f"Ore_Item_{k}", (0.3, 0.3, 0.3), (-6, -19 + k * 1.0, 0.27), M_ORE)
    box(f"Bar_Item_{k}", (0.42, 0.22, 0.16), (7, -16 - k * 1.0, 0.2), M_BAR)
text("Label_Belts", "belt 0.92 w x 1 l x 0.12 h  |  items about 0.3 m\nthe last belt tile (row -16) feeds the edge tile (row -15)",
     (0, -HALF - 5.2, 0.02), 0.45)
# a pipe-mouth size guide on the edge, centred on a tile column
bpy.ops.mesh.primitive_cube_add(size=1, location=(-6, -HALF, 0.6)); mg = bpy.context.object
mg.name = "MouthGuide_min_1.0w_x_1.2h"; mg.scale = (1.0, 0.2, 1.2); bpy.ops.object.transform_apply(scale=True)
mg.display_type = "WIRE"; mg.hide_render = True; link(mg)

# the player
bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=0.35, depth=1.1, location=(0, -HALF - 2.5, 0.9))
pc = link(bpy.context.object); pc.name = "Player_1.8m_capsule"; pc.data.materials.append(M_PLAYER)
for z in (0.35, 1.45):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=12, ring_count=6, radius=0.35, location=(0, -HALF - 2.5, z))
    s_ = link(bpy.context.object); s_.data.materials.append(M_PLAYER); s_.name = "Player_cap"
text("Label_Player", "player 1.8 m", (0, -HALF - 3.4, 0.02), 0.4)
for o in REF.objects: o.hide_select = True

# ---------------- RIG_EXAMPLE (one bank of a south arm, beside the platform) ----------------
CUR[0] = RIG
OX, CZ = 26.0, 2.3                         # off to the east so it never overlaps your model
CY = -8.6                                  # crank centre (arm runs along Y like the south arm)
crank = cyl("Crank", 0.24, 7.2, (OX, CY, CZ), M_RIG, rot=(math.pi / 2, 0, 0), v=8)
bpy.ops.object.select_all(action="DESELECT"); crank.select_set(True); bpy.context.view_layer.objects.active = crank
bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)           # unrotated object: spins about its local Y
crank["rod_length"] = 1.6
PIN_DEG = [0, 90, 270, 180]; YS = [-6.1 + 4.5, -4.6 + 4.5, -3.1 + 4.5, -1.6 + 4.5]   # cylinder spacing 1.5 m
THROW = 0.5
cyl_y = [CY - 2.5 + i * 1.5 + 0.25 for i in range(4)]
for i, y in enumerate(cyl_y):
    a = math.radians(PIN_DEG[i])
    p = empty(f"Pin_{i + 1}", (OX + THROW * math.sin(a), y, CZ + THROW * math.cos(a)), "SPHERE", 0.18, parent=crank)
fly = cyl("Flywheel", 1.6, 0.3, (OX, CY + 4.0, CZ), M_RIG, rot=(math.pi / 2, 0, 0), v=12)
bpy.ops.object.select_all(action="DESELECT"); fly.select_set(True); bpy.context.view_layer.objects.active = fly
bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
parent_keep(fly, crank)
for k in range(6):   # spokes so you can see it spin
    ang = k * math.pi / 3
    sp = box(f"Flywheel_spoke{k}", (0.2, 0.32, 1.5), (OX + 0.75 * math.sin(ang), CY + 4.0, CZ + 0.75 * math.cos(ang)), M_RIG, rot=(0, ang, 0))
    parent_keep(sp, fly)
# one bank (L = leaning toward -X), pistons modelled anywhere along their bore, origin at the wrist pin
for side, s in (("L", -1), ("R", 1)):
    d = Vector((s * math.sqrt(0.5), 0, math.sqrt(0.5)))
    tilt = (0, s * math.pi / 4, 0)
    for i, y in enumerate(cyl_y):
        wp = Vector((OX, y, CZ)) + d * 2.2
        pis = cyl(f"Piston_{i + 1}{side}", 0.55, 0.7, wp + d * 0.25, M_RIG, rot=tilt, v=12)
        # put the origin on the wrist pin (the rod's small end)
        bpy.ops.object.select_all(action="DESELECT"); pis.select_set(True); bpy.context.view_layer.objects.active = pis
        S.cursor.location = wp; bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
        rod = box(f"Rod_{i + 1}{side}", (0.16, 0.12, 1.6), (OX, y, CZ + 0.8), M_RIG)   # points up local +Z from its origin
        bpy.ops.object.select_all(action="DESELECT"); rod.select_set(True); bpy.context.view_layer.objects.active = rod
        S.cursor.location = (OX, y, CZ); bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
        # exhaust stack with its flame point
        base = Vector((OX + s * 2.7, y, 5.0))
        cyl(f"Stack_{i + 1}{side}", 0.33, 1.5, base + Vector((0, 0, 0.75)), M_RIG, v=8)
        fl = empty(f"Flame_{i + 1}{side}", base + Vector((0, 0, 1.55)), "SINGLE_ARROW", 0.8)
        bpy.ops.mesh.primitive_uv_sphere_add(segments=8, ring_count=5, radius=0.35, location=fl.location + Vector((0, 0, 0.5)))
        fm_ = link(bpy.context.object); fm_.name = f"FlameMesh_{i + 1}{side}"; fm_.scale = (1, 1, 1.8); fm_.data.materials.append(M_FLAME)
        parent_keep(fm_, fl)
S.cursor.location = (0, 0, 0)
text("Label_Rig", "RIG EXAMPLE: names + pivots the code drives\n(see rig_preview.py in the Text editor)", (OX, CY - 6.5, 0.02), 0.6)

# ---------------- preview script (same maths the game will use) ----------------
PREVIEW = '''# Rig preview: Run Script, then press Play (Space). Uses the same maths the game will use.
# The crank spins about its local Y. Each Piston_<n><side> slides along the line from the crank
# axis to its own origin (the wrist pin), held by a rod of crank["rod_length"] to Pin_<n>.
# Rod_<n><side> sits on Pin_<n> and points (local +Z) at the wrist pin.
# Flame_<n><side> lights up just after its piston passes the top.
import bpy, math
from mathutils import Vector, Matrix

def rig_update(scene, depsgraph=None):
    crank = bpy.data.objects.get("Crank")
    if not crank: return
    ang = scene.frame_current * 0.25
    crank.rotation_euler = (0, ang, 0)
    M = Matrix.Translation(crank.location) @ crank.rotation_euler.to_matrix().to_4x4()   # fresh, not last frame's
    axis = (M.to_3x3() @ Vector((0, 1, 0))).normalized()
    c0 = M.translation
    L = crank.get("rod_length", 1.6)
    for o in bpy.data.objects:
        if not o.name.startswith("Piston_"): continue
        tag = o.name[len("Piston_"):]
        n = "".join(ch for ch in tag if ch.isdigit())
        pin = bpy.data.objects.get("Pin_" + n)
        if pin is None: continue
        if "rest" not in o:
            o["rest"] = list(o.matrix_world.translation)
        rest = Vector(o["rest"])
        foot = c0 + axis * (rest - c0).dot(axis)          # crank-axis point under this cylinder
        d = (rest - foot).normalized()                     # bore direction
        pin_w = (M @ pin.matrix_parent_inverse @ pin.matrix_basis).translation
        p = pin_w - foot
        along = p.dot(d); off = (p - d * along).length
        t = along + math.sqrt(max(0.0, L * L - off * off))
        wp = foot + d * t
        o.location = wp
        rod = bpy.data.objects.get("Rod_" + tag)
        if rod:
            rod.location = pin_w
            dirv = (wp - pin_w).normalized()
            rod.rotation_euler = dirv.to_track_quat("Z", "Y").to_euler()
        flame = bpy.data.objects.get("Flame_" + tag)
        if flame:
            top = math.sqrt(max(0.0, L * L)) + 0.5         # near the top of the stroke
            fire = min(1.0, max(0.0, 1.0 - (top - t) / 0.35))
            flame.scale = (1, 1, 0.2 + 1.6 * fire)

for h in list(bpy.app.handlers.frame_change_pre):
    if getattr(h, "__name__", "") == "rig_update": bpy.app.handlers.frame_change_pre.remove(h)
bpy.app.handlers.frame_change_pre.append(rig_update)
rig_update(bpy.context.scene)
'''
t = bpy.data.texts.new("rig_preview.py"); t.write(PREVIEW)
S.frame_start, S.frame_end = 1, 400

# viewport: solid with material colours, top view framing
for area in []: pass
S.display.shading.color_type = "MATERIAL"
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "GrandEngine_RelicReference.blend"))

# quick check render (workbench)
S.render.engine = "BLENDER_WORKBENCH"; S.display.shading.light = "STUDIO"; S.display.shading.color_type = "MATERIAL"
S.render.resolution_x = S.render.resolution_y = 900
bpy.ops.object.camera_add(location=(5, -5, 70)); cam = bpy.context.object; cam.data.type = "ORTHO"; cam.data.ortho_scale = 62
cam.rotation_euler = (0, 0, 0); S.camera = cam
S.render.filepath = os.path.join(OUT, "reference_top.png"); bpy.ops.render.render(write_still=True)
bpy.data.objects.remove(cam)
print("REFERENCE DONE")
