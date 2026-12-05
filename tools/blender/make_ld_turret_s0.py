# Stage-0 grey box of the basic Gun turret (working name), Level Designer 2026-12-05.
# Spec: Systems "Fight specs E3 ammo turrets v01" section 9 (2x2, needs heat, 18 m range, 10 clips, inserter feed).
# Origin = footprint centre on the ground. The barrel rests along +Y (Blender). Empties for the Coder:
#   TUR_Pivot  = the yaw pivot of the turning head (head + barrel are its children)
#   TUR_Muzzle = the muzzle point (child of TUR_Pivot), +Y = shot direction
#   TUR_AmmoIn = where the inserter drops clips (the ammo hatch on the +X side)
# Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_turret_s0.py
import bpy, math, os
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
TD = os.path.join(ROOT, "ArtSource", "Buildings", "Turret")
RD = os.path.join(TD, "renders")
os.makedirs(RD, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
STEEL, STEEL_D, STEEL_L, COPPER, HATCH, FLOOR, PAD, WALL, MASTER, RANGE = (
    "#8a8378", "#5e5952", "#a8a196", "#b8703c", "#d8b040", "#c4bdb0", "#dcd5c6", "#8f897f", "#3f6fa0", "#e8c020")


def hexcol(h):
    h = h.lstrip("#"); return [(int(h[i:i + 2], 16) / 255) ** 1.2 for i in (0, 2, 4)] + [1.0]


def new_coll(name):
    c = bpy.data.collections.new(name); sc.collection.children.link(c); return c


def put(ob, coll, col, name):
    for c in ob.users_collection: c.objects.unlink(ob)
    coll.objects.link(ob); ob.color = hexcol(col); ob.name = name; ob.data.name = name; return ob


def box(coll, name, lo, hi, col):
    lo, hi = Vector(lo), Vector(hi)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(lo + hi) / 2)
    ob = bpy.context.active_object; ob.scale = hi - lo
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); return put(ob, coll, col, name)


def cyl(coll, name, a, b, r, col, verts=12, r2=None):
    a, b = Vector(a), Vector(b); d = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r, radius2=r if r2 is None else r2, depth=d.length, location=(a + b) / 2)
    ob = bpy.context.active_object; ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True); return put(ob, coll, col, name)


def empty(coll, name, loc, size=0.3, kind="ARROWS"):
    e = bpy.data.objects.new(name, None); e.empty_display_type = kind; e.empty_display_size = size
    e.location = loc; coll.objects.link(e); return e


def parent_keep(child, par):
    mw = child.matrix_world.copy(); child.parent = par; child.matrix_world = mw


# ---------------------------------------------------------------- the turret (2 x 2 m footprint, ~1.9 m tall)
PIV_Z = 1.0          # yaw pivot height (top of the pedestal)
BARREL_Z = 1.3       # barrel axis height
MUZZLE_Y = 1.85      # muzzle point, 0.85 m past the footprint edge


def turret(name, x=0.0, y=0.0, yaw=0.0):
    c = new_coll(name)
    box(c, name + "_Footing", (-1, -1, 0), (1, 1, 0.1), STEEL_D)                    # the full 2x2 tile footing
    box(c, name + "_Base", (-0.9, -0.9, 0.1), (0.9, 0.9, 0.38), STEEL)              # plinth
    cyl(c, name + "_Pedestal", (0, 0, 0.38), (0, 0, PIV_Z - 0.05), 0.42, STEEL_D, 12, 0.36)
    cyl(c, name + "_SlewRing", (0, 0, PIV_Z - 0.06), (0, 0, PIV_Z), 0.6, STEEL_L, 16)   # static ring the head turns on
    # ammo bin + hatch on the +X side (inserter feeds from the east tile edge)
    box(c, name + "_AmmoBin", (0.3, -0.36, 0.38), (0.86, 0.36, 0.86), STEEL)
    box(c, name + "_AmmoHatch", (0.86, -0.28, 0.46), (0.93, 0.28, 0.8), HATCH)
    box(c, name + "_FeedLip", (0.86, -0.3, 0.38), (1.0, 0.3, 0.44), STEEL_L)
    cyl(c, name + "_FeedChute", (0.45, 0, 0.86), (0.18, 0, PIV_Z - 0.06), 0.09, STEEL_D, 8)
    # copper heat fins on the -X side: "it needs heat" reads from the build
    for i in range(4):
        yy = -0.45 + i * 0.3
        box(c, name + "_HeatFin%d" % i, (-0.98, yy - 0.05, 0.12), (-0.9, yy + 0.05, 0.36), COPPER)
    # turning head (children of the pivot)
    piv = empty(c, "TUR_Pivot" if name == "Turret" else name + "_Pivot", (0, 0, PIV_Z), 0.5)
    head = [box(c, name + "_Head", (-0.42, -0.55, PIV_Z), (0.42, 0.35, PIV_Z + 0.55), STEEL_L),
            box(c, name + "_HeadRoof", (-0.36, -0.5, PIV_Z + 0.55), (0.36, 0.2, PIV_Z + 0.66), STEEL),
            box(c, name + "_Shield", (-0.44, 0.35, PIV_Z + 0.12), (0.44, 0.43, PIV_Z + 0.5), STEEL),
            cyl(c, name + "_Jacket", (0, 0.45, BARREL_Z), (0, 1.05, BARREL_Z), 0.12, STEEL_D, 10),
            cyl(c, name + "_Barrel", (0, 1.05, BARREL_Z), (0, MUZZLE_Y - 0.1, BARREL_Z), 0.075, STEEL_D, 8),
            cyl(c, name + "_Brake", (0, MUZZLE_Y - 0.12, BARREL_Z), (0, MUZZLE_Y, BARREL_Z), 0.11, STEEL_D, 8),
            box(c, name + "_Sight", (-0.3, -0.1, PIV_Z + 0.66), (-0.16, 0.12, PIV_Z + 0.78), STEEL_D)]
    for h in head: parent_keep(h, piv)
    mz = empty(c, "TUR_Muzzle" if name == "Turret" else name + "_Muzzle", (0, MUZZLE_Y, BARREL_Z), 0.25, "SINGLE_ARROW")
    mz.rotation_euler = (-math.pi / 2, 0, 0)                                          # arrow points +Y
    parent_keep(mz, piv)
    ai = empty(c, "TUR_AmmoIn" if name == "Turret" else name + "_AmmoIn", (1.0, 0, 0.6), 0.25, "SINGLE_ARROW")
    ai.rotation_euler = (0, -math.pi / 2, 0)                                          # arrow points -X (into the bin)
    root = [o for o in c.objects if o.parent is None]
    piv.rotation_euler = (0, 0, math.radians(yaw))
    for o in root: o.location = Vector(o.location) + Vector((x, y, 0))
    return c, piv


T_MAIN, _ = turret("Turret")
mesh = [o for o in T_MAIN.objects if o.type == "MESH"]
tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in mesh)
verts = sum(len(o.data.vertices) for o in mesh)
print("TURRET verts", verts, "tris", tris)

# FBX for the Coder (turret only, empties included)
bpy.ops.object.select_all(action="DESELECT")
for o in T_MAIN.objects: o.select_set(True)
bpy.ops.export_scene.fbx(filepath=os.path.join(TD, "PH_Turret_s0_v01.fbx"), use_selection=True, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"EMPTY", "MESH"},
                         use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)

# ---------------------------------------------------------------- scene dressing for the shots
SET = new_coll("Set")
box(SET, "Floor", (-120, -120, -0.05), (120, 120, 0), FLOOR)


def master(coll, name, x, y):
    cyl(coll, name, (x, y, 0), (x, y, 1.5), 0.25, MASTER, 12)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=12, ring_count=6, radius=0.15, location=(x, y, 1.66))
    put(bpy.context.active_object, coll, MASTER, name + "_Head")


def range_ring(coll, name, x, y, r):
    bpy.ops.mesh.primitive_torus_add(major_radius=r, minor_radius=0.12, major_segments=96, minor_segments=4, location=(x, y, 0.02))
    ob = bpy.context.active_object; ob.scale = (1, 1, 0.1); put(ob, coll, RANGE, name)


# F4-style context: wall + firing step + 2 pads with turrets (map-local numbers from tools/level/ld_gyms_layout.py, shifted)
CTX = new_coll("Context_F4")
OX, OY = 60.0, 0.0
for sx0, sx1 in ((-20, -2), (2, 20)):
    box(CTX, "Wall_%d" % sx0, (OX + sx0, OY + 50, 0), (OX + sx1, OY + 51, 2.2), WALL)
box(CTX, "Step", (OX - 20, OY + 48.5, 0), (OX + 20, OY + 50, 1.0), PAD)
CTX_T = []
for s in (-1, 1):
    box(CTX, "Pad_%d" % s, (OX + s * 8 - 1.2, OY + 46.5 - 1.2, 0), (OX + s * 8 + 1.2, OY + 46.5 + 1.2, 0.05), PAD)
    tc, tp = turret("CtxTurret%d" % (s + 1), OX + s * 8, OY + 46.5, -s * 20)
    CTX_T.append(tc)
    range_ring(CTX, "Range_%d" % s, OX + s * 8, OY + 46.5, 18.0)
master(CTX, "CtxMaster", OX + 1, OY + 34.5)

LINE = new_coll("Lineup")
master(LINE, "LineMaster", 0.3, -2.6)

# ---------------------------------------------------------------- render
sc.render.engine = "BLENDER_WORKBENCH"
sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_shadows = True; sh.shadow_intensity = 0.35
sh.show_cavity = True; sh.cavity_type = "WORLD"
sc.render.resolution_x, sc.render.resolution_y = 1600, 900
w = bpy.data.worlds.new("W"); w.color = hexcol("#b8c2c8")[:3]; sc.world = w; sc.view_settings.view_transform = "Standard"
cd = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cd); sc.collection.objects.link(cam); sc.camera = cam
ALL = [T_MAIN, SET, CTX, LINE] + CTX_T


def look(eye, target):
    cam.location = eye; cam.rotation_euler = (Vector(target) - Vector(eye)).to_track_quat("-Z", "Y").to_euler()


def shot(name, show, eye, target, lens=28, ortho=None):
    for c in ALL: c.hide_render = c not in show
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    else: cd.type = "PERSP"; cd.lens = lens
    look(eye, target)
    sc.render.filepath = os.path.join(RD, "LD_Turret_s0_%s.png" % name); bpy.ops.render.render(write_still=True)


def third_person(dist, yaw_deg):
    # the Master stands `dist` m from the turret, the camera 4.5 m behind him and 2.4 m up, looking at the turret
    a = math.radians(yaw_deg); d = Vector((math.cos(a), math.sin(a), 0))
    m = d * dist; eye = m + d * 4.5 + Vector((0, 0, 2.4)); return eye, Vector((0, 0, 1.0))


# the head turned 35 deg for the hero shots so the barrel and the hatch both show
piv = bpy.data.objects["TUR_Pivot"]; piv.rotation_euler = (0, 0, math.radians(55))
e, t = third_person(6.0, 20); shot("eye_6m", [T_MAIN, SET], e, t)
e, t = third_person(18.0, 20); shot("eye_18m_range", [T_MAIN, SET], e, t)
shot("hero_34", [T_MAIN, SET, LINE], (4.6, 4.4, 2.6), (0, 0.2, 0.9), lens=40)
piv.rotation_euler = (0, 0, 0)
shot("ortho_side", [T_MAIN, SET, LINE], (12, 0, 0.95), (0, 0, 0.95), ortho=4.6)         # from +X: hatch side, barrel to the left
shot("ortho_top", [T_MAIN, SET], (0, 0.3, 12), (0, 0.3, 0), ortho=4.2)
shot("ortho_front", [T_MAIN, SET], (0, 12, 0.95), (0, 0, 0.95), ortho=3.4)
# F4 context, third person from behind the step, looking north over the wall
shot("f4_context_eye", [SET, CTX] + CTX_T, (OX + 1, OY + 30, 2.4), (OX, OY + 55, 0.6))

piv.rotation_euler = (0, 0, 0)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(TD, "PH_Turret_s0_v01.blend"))
print("DONE")
