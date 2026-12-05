# Gym grey boxes v01 (Level Designer, 2026-12-05): Fight Gym arena, Build Gym B1 placement yard, B2 layout field.
# Numbers come from tools/level/ld_gyms_layout.py (PROPOSED). Workbench renders: third-person eye shots + a B2 iso.
# Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_gyms_v01.py
import bpy, math, os, sys
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
sys.path.insert(0, os.path.join(ROOT, "tools", "level"))
import ld_gyms_layout as G

OUT = os.path.join(ROOT, "ArtSource", "Environment", "Gyms")
RD = os.path.join(OUT, "renders")
os.makedirs(RD, exist_ok=True)
OFFSET = {"Fight": (0, 0), "B1": (400, 0), "B2": (600, 0)}

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene


def hexcol(h):
    h = h.lstrip("#")
    return [((int(h[i:i + 2], 16) / 255) ** 1.2) for i in (0, 2, 4)] + [1.0]


def mesh_obj(name, verts, faces, col, coll):
    me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.update()
    ob = bpy.data.objects.new(name, me); ob.color = hexcol(col); coll.objects.link(ob)
    return ob


def box_geo(cx, cy, z0, sx, sy, sz, rot, base=0):
    c, s = math.cos(math.radians(rot)), math.sin(math.radians(rot))
    v = []
    for z in (z0, z0 + sz):
        for (a, b) in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            x, y = a * sx / 2, b * sy / 2
            v.append((cx + x * c - y * s, cy + x * s + y * c, z))
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return v, [tuple(i + base for i in q) for q in f]


def disc_geo(cx, cy, r0, r1, z, n=96):
    v, f = [], []
    for i in range(n):
        a = 2 * math.pi * i / n
        v += [(cx + r0 * math.cos(a), cy + r0 * math.sin(a), z), (cx + r1 * math.cos(a), cy + r1 * math.sin(a), z)]
    for i in range(n):
        j = (i + 1) % n
        f.append((2 * i, 2 * i + 1, 2 * j + 1, 2 * j))
    return v, f


def build(mapname):
    fn, _ = G.MAPS[mapname]
    ox, oy = OFFSET[mapname]
    coll = bpy.data.collections.new("GYM_" + mapname); sc.collection.children.link(coll)
    for it in fn():
        n = "%s_%s" % (mapname, it["name"])
        if it["t"] == "box":
            cx, cy, z0 = it["c"]; sx, sy, sz = it["s"]
            if it.get("tag") == "disc":
                v, f = disc_geo(cx + ox, cy + oy, 0, sx / 2, 0.005); mesh_obj(n, v, f, it["col"], coll)
            else:
                v, f = box_geo(cx + ox, cy + oy, z0, sx, sy, sz, it["rot"]); mesh_obj(n, v, f, it["col"], coll)
        elif it["t"] == "ring":
            cx, cy = it["c"]; r, w = it["r"], it["w"]
            v, f = disc_geo(cx + ox, cy + oy, r - w / 2, r + w / 2, 0.02); mesh_obj(n, v, f, it["col"], coll)
        elif it["t"] == "pt":
            e = bpy.data.objects.new(n, None); e.empty_display_type = "ARROWS"; e.empty_display_size = 1.5
            x, y, z = it["c"]; e.location = (x + ox, y + oy, z); e["note"] = it.get("note", ""); coll.objects.link(e)
        elif it["t"] in ("grid", "kerb"):
            x0, y0, x1, y1 = it["b"]
            if it["t"] == "kerb":
                for (cx, cy, sx, sy) in (((x0 + x1) / 2, y0, x1 - x0 + 0.6, 0.3), ((x0 + x1) / 2, y1, x1 - x0 + 0.6, 0.3),
                                         (x0, (y0 + y1) / 2, 0.3, y1 - y0), (x1, (y0 + y1) / 2, 0.3, y1 - y0)):
                    v, f = box_geo(cx + ox, cy + oy, 0, sx, sy, it["h"], 0); mesh_obj(n + "_%d" % len(coll.objects), v, f, G.COL["kerb"], coll)
                continue
            for bold in (False, True):
                V, F = [], []
                for k in range(int(x0), int(x1) + 1):
                    if (k % it["bold"] == 0) != bold: continue
                    w = 0.12 if bold else 0.04
                    v, f = box_geo(k + ox, (y0 + y1) / 2 + oy, 0.003, w, y1 - y0, 0.002, 0, len(V)); V += v; F += f
                for k in range(int(y0), int(y1) + 1):
                    if (k % it["bold"] == 0) != bold: continue
                    w = 0.12 if bold else 0.04
                    v, f = box_geo((x0 + x1) / 2 + ox, k + oy, 0.003, x1 - x0, w, 0.002, 0, len(V)); V += v; F += f
                mesh_obj(n + ("_8m" if bold else "_1m"), V, F, G.COL["grid8" if bold else "grid"], coll)
    return coll


for m in G.MAPS:
    build(m)

# 300 Swarmling stand-ins in the swarm box (one mesh), a few pen raiders for scale
coll = bpy.data.collections["GYM_Fight"]
bx0, by0, bx1, by1 = G.SWARM_BOX
V, F = [], []
for i in range(20):
    for j in range(15):
        v, f = box_geo(bx0 + 0.9 + i * 1.8, by0 + 0.9 + j * 1.73, 0, 0.7, 0.7, 0.7, 0, len(V)); V += v; F += f
mesh_obj("Fight_Swarm300_StandIn", V, F, G.COL["swarm"], coll)

# ---- render setup
sc.render.engine = "BLENDER_WORKBENCH"
sh = sc.display.shading
sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_shadows = True; sh.shadow_intensity = 0.35; sh.show_cavity = False
sc.render.resolution_x, sc.render.resolution_y = 1600, 900
w = bpy.data.worlds.new("W"); w.color = hexcol("#b8c2c8")[:3]; sc.world = w
sc.view_settings.view_transform = "Standard"

drv = mesh_obj("Driver", *box_geo(0, 0, 0, 0.5, 0.35, 1.8, 0), "#d8c8a0", sc.collection)
cam_d = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cam_d); sc.collection.objects.link(cam); sc.camera = cam


def third(mapname, px, py, pz, tx, ty, shot):
    ox, oy = OFFSET[mapname]
    p = Vector((px + ox, py + oy, pz)); t = Vector((tx + ox, ty + oy, pz))
    fwd = (t - p); fwd.z = 0; fwd.normalize()
    yaw = math.atan2(fwd.y, fwd.x)
    drv.location = p; drv.rotation_euler = (0, 0, yaw + math.pi / 2)
    cam_d.type = "PERSP"; cam_d.lens = 28; cam_d.clip_end = 2000
    cam.location = p - fwd * 4.5 + Vector((0, 0, 2.4))
    aim = p + fwd * 30 + Vector((0, 0, 1.2))
    cam.rotation_euler = (aim - cam.location).to_track_quat("-Z", "Y").to_euler()
    drv.hide_render = False
    sc.render.filepath = os.path.join(RD, "LD_Gyms_v01_%s.png" % shot); bpy.ops.render.render(write_still=True)


def iso(mapname, scale, shot):
    ox, oy = OFFSET[mapname]
    cam_d.type = "ORTHO"; cam_d.ortho_scale = scale; cam_d.clip_end = 3000
    pitch, yaw = math.radians(35), math.radians(45)
    d = Vector((math.cos(pitch) * math.sin(yaw), -math.cos(pitch) * math.cos(yaw), math.sin(pitch)))
    target = Vector((ox, oy, 0)); cam.location = target + d * 600
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    drv.location = (ox, oy, 0)
    sc.render.filepath = os.path.join(RD, "LD_Gyms_v01_%s.png" % shot); bpy.ops.render.render(write_still=True)


third("Fight", -4.5, G.WALL_Y - G.STEP_D / 2, G.STEP_H, -4.5, 200, "fight_lane_from_step")
third("Fight", 10, -4, 0, -45, 2, "fight_pen_gates_west")
third("Fight", 0, 30, 0, 0, 0, "fight_pen_from_north")
third("B1", 0, 0, 0, 0, 30, "b1_yard_eye")
third("B2", 0, 0, 0, 40, 40, "b2_field_eye")
iso("B2", 170, "b2_field_iso")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "LD_Gyms_s0_v01.blend"))
print("GYMS DONE")
