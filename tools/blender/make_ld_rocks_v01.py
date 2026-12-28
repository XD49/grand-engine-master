# LD-ROCK-1: three grey-box climbing rocks for the traverse playground.
# Run: blender -b --factory-startup --python tools/blender/make_ld_rocks_v01.py
# Out: ArtSource/Levels/TraversePlayground/Rocks_v01/ (Rock_*.fbx, Rocks_v01.blend, _raw_*.png, rocks.json)
# One closed mesh per rock (a subdivided cube bent into shape: no holes, no inside faces).
# Pivot = centre of the footprint on the ground. Blender +Z up; FBX axis_up Y, scale 1 (FBX_SCALE_ALL).
# The steep face always faces -Y (the front). Unity: Blender -Y = Unity -Z.
import bpy, bmesh, math, os, json, random
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Levels", "TraversePlayground", "Rocks_v01")
os.makedirs(OD, exist_ok=True)
CUTS = 5  # 6 x 6 quads per side -> 216 quads -> 432 tris


def tilt(deg): return math.tan(math.radians(deg))


# Each rock: base footprint x0..x1, y0..y1 (m); taper = metres inward per metre up per side;
# H(x, y) = top height over the base point (x, y); noise for side / top.
def H_waist(x, y):
    return 0.88 + tilt(15) * x + 0.03 * math.sin(3.1 * y + 1.0) + 0.02 * math.cos(4.3 * x)


def H_mid(x, y):
    # crest at the front (y = -0.8) falls 20 deg to the back; bumps along the crest so hands sit at different heights
    crest = 1.52 + 0.13 * math.sin(2.6 * x + 0.4) + 0.06 * math.sin(6.1 * x)
    return crest - tilt(20) * (y + 0.8)


def H_tall(x, y):
    # left half (x < 0.2): gentle, standable; right half falls steeply; crest bumps at the front edge
    crest = 2.8 + 0.15 * math.sin(2.2 * x + 0.7) + 0.07 * math.sin(5.3 * x)
    h = crest - tilt(8) * (y + 1.0)
    if x > 0.2:
        h -= tilt(42) * (x - 0.2)
    return h


ROCKS = [
    dict(name="Rock_Waist", x0=-0.75, x1=0.75, y0=-0.6, y1=0.6, t=dict(xn=0.25, xp=0.25, yn=0.2, yp=0.3),
         H=H_waist, ns=0.05, nt=0.015, seed=11),
    dict(name="Rock_Mid", x0=-1.0, x1=1.0, y0=-0.8, y1=0.9, t=dict(xn=0.3, xp=0.35, yn=0.04, yp=0.35),
         H=H_mid, ns=0.05, nt=0.03, seed=22),
    # back (+Y) side = the 45 deg hands-on-ground slope: taper 1.0 m per m
    dict(name="Rock_Tall", x0=-1.5, x1=1.5, y0=-1.0, y1=2.9, t=dict(xn=0.22, xp=0.12, yn=0.04, yp=1.0),
         H=H_tall, ns=0.06, nt=0.04, seed=33),
]


def build(r):
    rnd = random.Random(r["seed"])
    me = bpy.data.meshes.new(r["name"])
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=2.0)
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=CUTS, use_grid_fill=True)
    t = r["t"]
    cache = {}
    for v in bm.verts:
        u, w_, z_ = v.co.x, v.co.y, v.co.z
        a, b, c = (u + 1) / 2, (w_ + 1) / 2, (z_ + 1) / 2
        bx = r["x0"] + a * (r["x1"] - r["x0"]); by = r["y0"] + b * (r["y1"] - r["y0"])
        top = r["H"](bx, by)
        z = c * top
        xl, xr = r["x0"] + t["xn"] * z, r["x1"] - t["xp"] * z
        yl, yr = r["y0"] + t["yn"] * z, r["y1"] - t["yp"] * z
        x = xl + a * (xr - xl); y = yl + b * (yr - yl)
        key = (round(u, 4), round(w_, 4), round(z_, 4))
        side = 0.0 if c < 1e-4 else 1.0
        ns = r["ns"] * (0.6 if (abs(w_ + 1) < 1e-4 and t["yn"] < 0.1) else 1.0)  # keep the steep front fairly flat
        x += rnd.uniform(-ns, ns) * (0.5 + 0.5 * side); y += rnd.uniform(-ns, ns) * (0.5 + 0.5 * side)
        if c > 1e-4: z += rnd.uniform(-r["nt"], r["nt"]) * c
        v.co = Vector((x, y, max(0.0, z)))
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(r["name"], me)
    bpy.context.scene.collection.objects.link(ob)
    # pivot = centre of the base footprint at z 0
    vs = [v.co for v in me.vertices if v.co.z < 1e-4]
    cx = (min(v.x for v in vs) + max(v.x for v in vs)) / 2; cy = (min(v.y for v in vs) + max(v.y for v in vs)) / 2
    for v in me.vertices: v.co.x -= cx; v.co.y -= cy
    return ob


def stats(ob):
    me = ob.data
    xs = [v.co.x for v in me.vertices]; ys = [v.co.y for v in me.vertices]; zs = [v.co.z for v in me.vertices]
    bm = bmesh.new(); bm.from_mesh(me)
    closed = all(e.is_manifold for e in bm.edges)
    groups = {"front (-Y)": [0, 0], "back (+Y)": [0, 0], "left (-X)": [0, 0], "right (+X)": [0, 0]}
    top_flat = top_mid = top_steep = 0.0
    for f in bm.faces:
        n, A = f.normal, f.calc_area()
        slope = math.degrees(math.acos(max(-1, min(1, n.z))))
        if n.z < -0.99: continue  # base
        if slope < 50:  # counts as top
            if slope <= 30: top_flat += A
            elif slope <= 45: top_mid += A
            else: top_steep += A
            continue
        k = max((("front (-Y)", -n.y), ("back (+Y)", n.y), ("left (-X)", -n.x), ("right (+X)", n.x)), key=lambda q: q[1])[0]
        groups[k][0] += slope * A; groups[k][1] += A
    bm.free()
    face_ang = {k: round(s / A, 1) if A else None for k, (s, A) in groups.items()}
    # the back 45 deg face is a slope < 50, so it falls in 'top': measure it from the profile instead
    return dict(name=ob.name, tris=len(me.polygons), closed=closed,
                height=round(max(zs), 2), width_x=round(max(xs) - min(xs), 2), depth_y=round(max(ys) - min(ys), 2),
                side_slope_deg=face_ang, top_area_m2=dict(up_to_30=round(top_flat, 2), d30_45=round(top_mid, 2),
                                                           d45_50=round(top_steep, 2)))


def profile_angle(ob, side):
    # mean angle of the back slope: faces with normal y > 0.4 and 30..60 deg slope
    s = A_ = 0
    for p in ob.data.polygons:
        n = p.normal
        if side == "back" and n.y > 0.4:
            sl = math.degrees(math.acos(n.z))
            if 30 < sl < 65: s += sl * p.area; A_ += p.area
    return round(s / A_, 1) if A_ else None


def figure(x, y):
    m = bpy.data.materials.new("Fig"); m.diffuse_color = (0.32, 0.33, 0.35, 1)
    parts = []
    bpy.ops.mesh.primitive_cylinder_add(radius=0.2, depth=1.45, location=(x, y, 0.725)); parts.append(bpy.context.object)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.14, location=(x, y, 1.66)); parts.append(bpy.context.object)
    for p in parts: p.data.materials.append(m); p.name = "FIG_1.8m"
    return parts


def ground():
    bpy.ops.mesh.primitive_plane_add(size=40, location=(0, 0, 0)); g = bpy.context.object; g.name = "Ground"
    m = bpy.data.materials.new("G"); m.diffuse_color = (0.95, 0.95, 0.96, 1); g.data.materials.append(m)
    lm = bpy.data.materials.new("Grid"); lm.diffuse_color = (0.72, 0.73, 0.75, 1)
    for i in range(-8, 9):  # 1 m grid lines
        for along in (0, 1):
            bpy.ops.mesh.primitive_cube_add(size=1, location=((i, 0, 0.002) if along == 0 else (0, i, 0.002)))
            c = bpy.context.object; c.scale = ((0.015, 16, 0.002) if along == 0 else (16, 0.015, 0.002)); c.data.materials.append(lm)
    return g


def main():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    sc = bpy.context.scene
    rm = bpy.data.materials.new("Rock"); rm.diffuse_color = (0.78, 0.79, 0.8, 1)
    out = []
    obs = []
    for r in ROCKS:
        ob = build(r); ob.data.materials.append(rm); obs.append(ob)
        st = stats(ob); st["back_slope_deg"] = profile_angle(ob, "back"); out.append(st)
        bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
        bpy.ops.export_scene.fbx(filepath=os.path.join(OD, r["name"] + ".fbx"), use_selection=True,
                                 apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                                 bake_space_transform=False, object_types={"MESH"}, use_mesh_modifiers=True,
                                 add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
    json.dump(out, open(os.path.join(OD, "rocks.json"), "w"), indent=1)
    # renders: one rock at a time at the origin with the figure beside it
    ground()
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = True
    sh.shadow_intensity = 0.45; sh.show_cavity = True; sh.cavity_type = "WORLD"
    sc.display.light_direction = (0.45, -0.35, 0.82)
    sc.render.resolution_x, sc.render.resolution_y = 1400, 1000
    sc.render.film_transparent = False
    w = bpy.data.worlds.new("W"); w.color = (0.9, 0.9, 0.91); sc.world = w
    cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 45
    cam = bpy.data.objects.new("Cam", cam_d); sc.collection.objects.link(cam); sc.camera = cam
    shots = {"Rock_Waist": ((3.6, -4.4, 3.0), (-0.3, 0, 0.45), (-1.4, -0.1)),
             "Rock_Mid": ((5.0, -6.0, 4.0), (-0.4, 0, 0.8), (-1.75, -0.2)),
             "Rock_Tall": ((8.0, -8.4, 5.6), (-0.4, 0.3, 1.2), (-2.6, -2.4))}
    for ob in obs: ob.hide_render = True
    figs = []
    for ob in obs:
        for f in figs: bpy.data.objects.remove(f)
        ob.hide_render = False
        eye, look, fp = shots[ob.name]
        figs = figure(*fp)
        cam.location = eye
        cam.rotation_euler = (Vector(look) - Vector(eye)).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(OD, "_raw_%s.png" % ob.name)
        bpy.ops.render.render(write_still=True)
        json.dump(dict(eye=eye, look=look, lens=45, W=1400, H=1000, fig=fp),
                  open(os.path.join(OD, "_raw_%s.json" % ob.name), "w"))
        ob.hide_render = True
    # side elevation of the tall rock (from +X, ortho) for the angles
    for f in figs: bpy.data.objects.remove(f)
    for ob in obs: ob.hide_render = False
    obs[0].location.x = -3.5; obs[1].location.x = 0.0; obs[2].location.x = 4.5  # not saved to FBX (export done)
    figs = figure(-6.2, 0)
    cam_d.type = "ORTHO"; cam_d.ortho_scale = 14
    cam.location = (0.5, -20, 1.6); cam.rotation_euler = (math.radians(90), 0, 0)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 560
    sc.render.filepath = os.path.join(OD, "_raw_lineup.png"); bpy.ops.render.render(write_still=True)
    cam.location = (20, 0.6, 1.6); cam.rotation_euler = (math.radians(90), 0, math.radians(90))
    for ob in obs[:2]: ob.hide_render = True
    obs[2].location.x = 0
    for f in figs: bpy.data.objects.remove(f)
    figs = figure(0, -3.2)
    cam_d.ortho_scale = 9; sc.render.resolution_x, sc.render.resolution_y = 1200, 560
    sc.render.filepath = os.path.join(OD, "_raw_tall_side.png"); bpy.ops.render.render(write_still=True)
    for ob in obs: ob.location.x = 0; ob.hide_render = False
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OD, "Rocks_v01.blend"))
    print(json.dumps(out, indent=1))


main()
