# Stage-0 grey boxes (Level Designer, 2026-12-05): the Caller (~2 m) and the ranged raider (~2.5 m), working names.
# Sizes from Systems "Fight specs E3 ammo turrets v01" sections 7-8. Two poses each (walk / plant). Eye shots from
# third person at 25 m (4.5 m behind the Master, 2.4 m up, 28 mm), Workbench.
# Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_raiders_caller_ranged_s0.py
import bpy, math, os
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CR = os.path.join(ROOT, "ArtSource", "Creatures")
RD = os.path.join(CR, "Caller", "renders")
for d in (os.path.join(CR, "Caller"), os.path.join(CR, "Ranged"), RD, os.path.join(CR, "Ranged", "renders")):
    os.makedirs(d, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
BODY, DARK, GLOW, GLOW_DIM, RED = "#7a736b", "#5c5751", "#ffb040", "#8a6a40", "#e03020"


def hexcol(h):
    h = h.lstrip("#"); return [(int(h[i:i + 2], 16) / 255) ** 1.2 for i in (0, 2, 4)] + [1.0]


def new_coll(name):
    c = bpy.data.collections.new(name); sc.collection.children.link(c); return c


def put(ob, coll, col, name):
    for c in ob.users_collection: c.objects.unlink(ob)
    coll.objects.link(ob); ob.color = hexcol(col); ob.name = name; return ob


def rod(coll, name, a, b, r0, r1, col, verts=12):
    a, b = Vector(a), Vector(b); d = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r0, radius2=r1, depth=d.length, location=(a + b) / 2)
    ob = bpy.context.active_object
    ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); return put(ob, coll, col, name)


def blob(coll, name, loc, scale, col, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=1, location=loc)
    ob = bpy.context.active_object; ob.scale = scale; ob.rotation_euler = rot; return put(ob, coll, col, name)


def disc(coll, name, loc, r, col, depth=0.02):
    bpy.ops.mesh.primitive_cylinder_add(vertices=32, radius=r, depth=depth, location=loc)
    return put(bpy.context.active_object, coll, col, name)


def ring(coll, name, loc, r, w, col):
    bpy.ops.mesh.primitive_torus_add(major_radius=r, minor_radius=w, major_segments=48, minor_segments=6, location=loc)
    ob = bpy.context.active_object; ob.scale = (1, 1, 0.15); return put(ob, coll, col, name)


def rotate_about(p, origin, axis, deg):
    return tuple(Matrix.Rotation(math.radians(deg), 3, axis) @ (Vector(p) - Vector(origin)) + Vector(origin))


# ---------------------------------------------------------------- Caller: thin upright body + a flared horn (siren bell)
def caller(name, calling):
    c = new_coll(name)
    hip = 0.8 if calling else 0.95
    foot_r = 0.85 if calling else 0.28
    for i, a in enumerate((90, 210, 330)):                                    # three legs: tripod when planted
        fx, fy = foot_r * math.cos(math.radians(a)), foot_r * math.sin(math.radians(a))
        if not calling and i > 0: fy += (0.25 if i == 1 else -0.25)        # walking stride
        rod(c, name + "_Leg%d" % i, (0.08 * math.cos(math.radians(a)), 0.08 * math.sin(math.radians(a)), hip), (fx, fy, 0), 0.08, 0.05, DARK)
    lean = 0 if calling else 12
    top = rotate_about((0, 0, hip + 0.75), (0, 0, hip), "X", -lean)
    rod(c, name + "_Body", (0, 0, hip), top, 0.3, 0.2, BODY)
    blob(c, name + "_Head", (top[0], top[1] + 0.22, top[2] + 0.05), (0.16, 0.2, 0.14), BODY)
    for s in (-1, 1):                                                         # thin arms, clawing the ground / raised
        sh = (s * 0.26, top[1], top[2] - 0.12)
        hand = (s * 0.7, 0.2, hip + 1.15) if calling else (s * 0.35, top[1] + 0.35, hip + 0.15)
        rod(c, name + "_Arm%d" % (s + 1), sh, hand, 0.05, 0.035, DARK, 8)
    base = (0, top[1] - 0.18, top[2] - 0.15)
    ang = 0 if calling else 35                                                # horn up when calling, laid back when walking
    tip = rotate_about((0, base[1], base[2] + 0.95), base, "X", ang)
    rod(c, name + "_Horn", base, tip, 0.09, 0.5, DARK, 16)
    d = Vector(tip) - Vector(base); d.normalize()
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.46, depth=0.04, location=Vector(tip) - d * 0.03)
    ob = bpy.context.active_object; ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    put(ob, c, GLOW if calling else GLOW_DIM, name + "_HornMouth")
    bpy.ops.mesh.primitive_torus_add(major_radius=0.5, minor_radius=0.07, major_segments=32, minor_segments=8, location=Vector(tip) - d * 0.03)
    ob = bpy.context.active_object; ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    put(ob, c, GLOW if calling else GLOW_DIM, name + "_HornRim")   # the rim reads from the side
    if calling:
        rod(c, name + "_Core", (0, 0.05, hip + 0.2), (0, 0.12, hip + 0.65), 0.31, 0.22, GLOW)   # glowing chest core while calling
    if calling:
        ring(c, name + "_CallRing", (0, 0, 0.03), 1.6, 0.16, GLOW)          # the call tell on the ground
    return c


# ---------------------------------------------------------------- ranged raider: wide hunched shell + a mortar tube
def ranged(name, planted):
    c = new_coll(name)
    zb = 0.95 if planted else 1.15
    blob(c, name + "_Shell", (0, 0, zb), (0.85, 1.0, 0.55), BODY)
    blob(c, name + "_Head", (0, 0.95, zb - 0.2), (0.25, 0.25, 0.2), BODY)
    spread = 1.15 if planted else 0.8
    for sx in (-1, 1):
        for sy in (-1, 1):
            fy = sy * spread + (0 if planted else 0.2 * sx * sy)
            rod(c, name + "_Leg%d%d" % (sx + 1, sy + 1), (sx * 0.6, sy * 0.55, zb - 0.1), (sx * spread, fy, 0), 0.13, 0.09, DARK)
    base = (0, -0.25, zb + 0.35)
    ang = -22 if planted else -40                                             # tube near-upright when planted (tilts toward the target)
    tip = rotate_about((0, base[1], base[2] + 1.45), base, "X", ang)
    tip = (tip[0], -tip[1] + 2 * base[1], tip[2]) if planted else tip         # planted: leans forward; walking: laid back
    rod(c, name + "_Tube", base, tip, 0.27, 0.23, DARK, 16)
    disc(c, name + "_Ring", base, 0.36, DARK, 0.25)
    d = Vector(tip) - Vector(base); d.normalize()
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.2, depth=0.04, location=Vector(tip) - d * 0.02)
    ob = bpy.context.active_object; ob.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    put(ob, c, "#ff6a3a" if planted else GLOW_DIM, name + "_Muzzle")
    return c


def shell_tell(name):
    c = new_coll(name)
    ring(c, name + "_Ring", (0, 0, 0.03), 2.5, 0.12, RED)                    # splash 2.5 m, shows 1.0 s before impact
    disc(c, name + "_Fill", (0, 0, 0.012), 2.45, "#8a3a30", 0.004)
    return c


def stand_in(coll, name, x, y, w, d, h, col):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x, y, h / 2))
    ob = bpy.context.active_object; ob.scale = (w, d, h); return put(ob, coll, col, name)


C_WALK, C_CALL = caller("LD_Caller_s0_Walk", False), caller("LD_Caller_s0_Call", True)
R_WALK, R_PLANT = ranged("LD_Ranged_s0_Walk", False), ranged("LD_Ranged_s0_Plant", True)
TELL = shell_tell("LD_Ranged_s0_ShellTell")
ENV = new_coll("ENV")
bpy.ops.mesh.primitive_plane_add(size=400, location=(0, 0, 0)); put(bpy.context.active_object, ENV, "#a39d92", "Ground")
drv = stand_in(ENV, "Master", 0, 0, 0.5, 0.35, 1.8, "#d8c8a0")
CROWD = new_coll("Crowd")                                                     # Siphon stand-ins (1.3 m) for the in-a-pack read
for i, (x, y) in enumerate(((-3, 1), (-1.5, -1), (1.8, 0.5), (3.2, -1.5), (-4.5, -2), (0.2, 2.5), (4.8, 1.8), (-2.6, 3.5))):
    stand_in(CROWD, "Siphon_%d" % i, x, y, 0.6, 1.0, 1.3, "#6a645c")
LINE = new_coll("Lineup")                                                     # scale line-up: Master, Siphon, Caller, Glowplug, ranged, Knocker
for x, w, h, col, n in ((-6, 0.5, 1.8, "#d8c8a0", "Master"), (-4, 0.6, 1.3, "#6a645c", "Siphon"), (2, 1.2, 3.0, "#6a645c", "Glowplug"),
                        (7, 2.2, 5.0, "#6a645c", "Knocker")):
    stand_in(LINE, "Line_" + n, x, 0, w, w, h, col)

# ---- render
sc.render.engine = "BLENDER_WORKBENCH"
sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_shadows = True; sh.shadow_intensity = 0.35
sc.render.resolution_x, sc.render.resolution_y = 1600, 900
w = bpy.data.worlds.new("W"); w.color = hexcol("#b8c2c8")[:3]; sc.world = w; sc.view_settings.view_transform = "Standard"
cd = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cd); sc.collection.objects.link(cam); sc.camera = cam
ALL = [C_WALK, C_CALL, R_WALK, R_PLANT, TELL, CROWD, LINE]


def place(coll, x, y, yaw=180):
    for ob in coll.objects:
        ob.matrix_world = Matrix.Translation((x, y, 0)) @ Matrix.Rotation(math.radians(yaw), 4, "Z") @ ob.matrix_world


def shot(name, show, dist=25.0, folder=RD):
    for c in ALL: c.hide_render = c not in show
    p = Vector((0, -dist, 0)); fwd = Vector((0, 1, 0))
    drv.location = p
    cd.type = "PERSP"; cd.lens = 28
    cam.location = p - fwd * 4.5 + Vector((0, 0, 2.4))
    cam.rotation_euler = (Vector((0, 0, 1.2)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = os.path.join(folder, "LD_%s.png" % name); bpy.ops.render.render(write_still=True)


# raiders face the Master (yaw 180 = facing -y)
for c in (C_WALK, C_CALL, R_WALK, R_PLANT): place(c, 0, 0)
shot("Caller_s0_walk_25m", [C_WALK])
shot("Caller_s0_call_25m", [C_CALL])
RRD = os.path.join(CR, "Ranged", "renders")
shot("Ranged_s0_walk_25m", [R_WALK], folder=RRD)
place(TELL, -3, -16, 0)                                                       # a shell ring landing near the Master
shot("Ranged_s0_plant_35m_tell", [R_PLANT, TELL], dist=35.0, folder=RRD)
place(TELL, 3, 16, 0)
# in a pack: the Caller planted at the front edge of a Siphon group, the ranged raider behind
place(C_CALL, 0, 0, 0); place(C_CALL, -1.5, -3.5, 0)
place(R_PLANT, 0, 0, 0); place(R_PLANT, 5, 8, 0)
shot("Raiders_s0_pack_25m", [C_CALL, R_PLANT, CROWD])
# scale line-up (side ortho)
place(C_WALK, 0, 0, 0); place(C_WALK, -1, 0, 90); place(R_WALK, 0, 0, 0); place(R_WALK, 4.5, 0, 90)
for c in ALL: c.hide_render = c not in (C_WALK, R_WALK, LINE)
drv.hide_render = True
cd.type = "ORTHO"; cd.ortho_scale = 17; cam.location = (0.5, -40, 2.6); cam.rotation_euler = (math.radians(90), 0, 0)
sc.render.filepath = os.path.join(RD, "LD_Raiders_s0_lineup.png"); bpy.ops.render.render(write_still=True)
drv.hide_render = False
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(CR, "Caller", "LD_Caller_Ranged_s0_v01.blend"))
print("RAIDERS DONE")
