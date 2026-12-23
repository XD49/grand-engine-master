# blender -b VEH1_s0_v01.blend -P render_veh1.py -- <out> [quick] : riders on the seats, head room, sheets' pictures. Eevee + ray tracing.
import bpy, sys, os, math, json
from math import radians
from mathutils import Vector as V, Matrix as M
from mathutils.bvhtree import BVHTree
a = sys.argv[sys.argv.index("--")+1:]; OUT = a[0]; quick = "quick" in a; os.makedirs(OUT, exist_ok=True)
HERE = os.path.dirname(os.path.abspath(__file__)); sc = bpy.context.scene
def T(p): return V((-p[0], -p[2], p[1]))
def inv(p): return V((-p[0], p[2], -p[1]))
D = bpy.data.objects; N = ("Sled", "Crawler", "Truck")
rm = bpy.data.materials.new("rider"); rm.use_nodes = True; rm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.62, .36, .16, 1); rm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9
FB = os.path.join(HERE, "../../../Characters/BaseMesh/v03/mixamo/Mannequin_v03_rigged_tpose.fbx")
def rider(seat, how, hands=None, feet=None, lean=0):
    """the game's 1.80 m body with his hips on the cushion; feet and hands put where they go"""
    old = set(D); bpy.ops.import_scene.fbx(filepath=FB); new = [o for o in D if o not in old]
    arm = [o for o in new if o.type == "ARMATURE"][0]; mesh = [o for o in new if o.type == "MESH"][0]; mesh.data.materials.clear(); mesh.data.materials.append(rm)
    pb = arm.pose.bones; up = bpy.context.view_layer.update; B = lambda n: pb["mixamorig:"+n]
    if arm.animation_data: arm.animation_data_clear()
    W = arm.matrix_world.copy(); up()
    def head(n): return W @ B(n).head
    def point(n, d):
        up(); b = B(n); m = W @ b.matrix; cur = (m.to_3x3() @ V((0, 1, 0))).normalized(); q = cur.rotation_difference(V(d).normalized())
        p = m.translation; b.matrix = W.inverted() @ (M.Translation(p) @ q.to_matrix().to_4x4() @ M.Translation(-p) @ m); up()
    def ik(u, l, e, goal, pole):
        up(); p0 = head(u); L1 = (head(l)-p0).length; L2 = (head(e)-head(l)).length; g = V(goal)-p0; d = min(g.length, (L1+L2)*.995); g.normalize()
        c = (L1*L1+d*d-L2*L2)/(2*L1*d); pv = V(pole); pv = (pv-g*pv.dot(g)).normalized(); k = p0+g*L1*c+pv*L1*math.sqrt(max(0, 1-c*c))
        point(u, k-p0); point(l, p0+g*d-head(l))
    # hips: bone .10 over the cushion
    h = B("Hips"); m = W @ h.matrix; t = T(seat)+V((0, 0, .10)); h.matrix = W.inverted() @ (M.Translation(t-m.translation) @ m); up()
    for n in ("Spine", "Spine1"):
        up(); b = B(n); m = W @ b.matrix; p = m.translation; b.matrix = W.inverted() @ (M.Translation(p) @ M.Rotation(radians(lean/2), 4, "X") @ M.Translation(-p) @ m); up()
    for s, k in (("Left", -1), ("Right", 1)):
        f = T((k*feet[0], feet[1]+.10, feet[2])); ik(s+"UpLeg", s+"Leg", s+"Foot", f, T((k*(.6 if how == "straddle" else .05), 1, .5))); point(s+"Foot", T((k*.05, -.10, .16)))
        g = T((k*hands[0], hands[1], hands[2])); ik(s+"Arm", s+"ForeArm", s+"Hand", g, T((k*.8, -1, -.2)))
    up(); ev = mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = ev.to_mesh(); P = [inv(ev.matrix_world @ v.co) for v in me.vertices]
    bt = BVHTree.FromPolygons([T(p) for p in P], [tuple(p.vertices) for p in me.polygons])
    for o in new: o.name = "rider_"+o.name
    return new, P, bt
R = {}; info = {}
for n, seats in (("Sled", [("straddle", (.36, 1.02, .05), (.37, .335, -.02), 14), ("straddle", (.17, .98, -.58), (.37, .335, -.60), 6)]),
                 ("Crawler", [("sit", (.15, 1.30, 1.0), (.12, .50, 1.05), 4)] + [("sit", (.12, 1.08, -.12), (.10, .50, -.02), 0)]*3),
                 ("Truck", [("sit", (.15, 1.30, .92), (.13, .54, 1.12), 4)])):
    R[n] = []; body = D[n+"_Body"]; bt = BVHTree.FromPolygons([body.matrix_world @ v.co for v in body.data.vertices], [tuple(p.vertices) for p in body.data.polygons])
    for i, (how, ha, fe, le) in enumerate(seats):
        s = inv(D[n+("_seat" if i == 0 else f"_seat_{i+1}")].matrix_world.translation)
        if n == "Crawler" and i: ha = (ha[0], ha[1], ha[2]); 
        def sh(q): return q
        new, P, rb = rider(s, how, ha, fe, le) if not (n == "Crawler" and i) else rider((0, s.y, s.z), how, ha, fe, le)
        if n == "Crawler" and i:
            for o in new:
                if o.type == "ARMATURE": o.location.x -= s.x
            P = [p+V((s.x, 0, 0)) for p in P]
        c = max(P, key=lambda p: p.y); hit = bt.ray_cast(T((c.x, c.y+.002, c.z)), V((0, 0, 1)))
        info[f"{n} seat {i+1}"] = dict(crown=round(c.y, 3), over_cushion=round(c.y-s.y, 3), roof_above=round(hit[3], 3) if hit[0] else None, shoulders=[round(min(p.x for p in P), 2), round(max(p.x for p in P), 2)])
        R[n] += new
for k, v in info.items(): print("RIDER", k, v)
json.dump(info, open(os.path.join(HERE, "riders.json"), "w"), indent=1)
# ---------------------------------------------------------------- scene
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 16 if quick else 64; sc.view_settings.view_transform = "Standard"
g = bpy.data.materials.new("snow"); g.use_nodes = True; g.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.62, .64, .67, 1); g.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .95
bpy.ops.mesh.primitive_plane_add(size=400); ground = bpy.context.object; ground.data.materials.append(g)
bpy.data.materials["VEH_Glass"].surface_render_method = "BLENDED"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.74, .78, .84, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .55
sun = D.new("sun", bpy.data.lights.new("sun", "SUN")); sc.collection.objects.link(sun); sun.data.energy = 3.3; sun.data.angle = .15; sun.rotation_euler = (radians(48), 0, radians(-20))
cam = D.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, w_, h_, frm, to, ortho=None, fov=26):
    f, t = T(frm), T(to); cam.location = f; cam.rotation_euler = (t-f).to_track_quat("-Z", "Y").to_euler()
    cam.data.type = "ORTHO" if ortho else "PERSP"
    if ortho: cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = ortho
    else: cam.data.sensor_fit = "VERTICAL"; cam.data.angle = radians(fov)
    k = .5 if quick else 1; sc.render.resolution_x = int(w_*k); sc.render.resolution_y = int(h_*k); sc.render.filepath = os.path.join(OUT, name+".png"); bpy.ops.render.render(write_still=True)
parts = {n: [o for o in D if o.name.startswith(n+"_") and o.type == "MESH"] for n in N}
rest = {o: o.location.copy() for n in N for o in parts[n]}
def only(n, riders=True):
    for k in N:
        for o in parts[k]: o.hide_render = k != n
        for o in R[k]: o.hide_render = k != n or not riders
SP = json.load(open(os.path.join(HERE, "stats.json")))
for n in N:
    L, H = SP[n]["size_LWH"][0], SP[n]["size_LWH"][2]; d = 1 if n != "Sled" else .62; c = (0, H*.46, 0)
    only(n); shot(n+"_front34", 900, 640, (-6.4*d, 3.4*d, 9.6*d), c); shot(n+"_back34", 900, 640, (6.4*d, 4.2*d, -9.6*d), c)
    shot(n+"_side", 1100, 600, (-20, H*.55, 0), (0, H*.55, 0), 5.6); shot(n+"_front", 600, 600, (0, H*.55, 20), (0, H*.55, 0), 3.05)
    # parts pulled apart
    only(n, False)
    for o in parts[n]:
        p = inv(rest[o])
        if o.name.endswith("_Body"): o.location = T((0, .55*d+.25, 0))
        elif abs(p.x) > .01: o.location = T((p.x+math.copysign(.75*d, p.x), p.y, p.z))
        else: o.location = T((p.x, p.y, p.z-1.1))
    shot(n+"_parts", 900, 640, (-7.4*d, 4.6*d, 11.2*d), (0, H*.55, 0))
    for o in parts[n]: o.location = rest[o]
    # most travel up and most steer
    tr = {"Sled": .2}.get(n, .3)
    for o in parts[n]:
        if o.name.endswith("_Body"): continue
        o.location = rest[o]+V((0, 0, tr if inv(rest[o]).x <= 0.01 else -tr))
        if "Ski" in o.name or "Wheel_F" in o.name: o.rotation_euler = (0, 0, radians(-28))
    ground.location.z = -tr
    shot(n+"_travel", 900, 640, (-5.0*d, 2.6*d, 10.4*d), c); ground.location.z = 0
    for o in parts[n]: o.location = rest[o]; o.rotation_euler = (0, 0, 0)
# all three together
for i, n in enumerate(N):
    x = (-2.9, 0, 3.1)[i]
    for o in parts[n]+R[n]:
        o.hide_render = False
        if o.type == "ARMATURE" or o.parent is None or o.name.startswith(n): o.location = o.location+T((x, 0, 0)) if not (o.type == "MESH" and o in R[n] and o.parent) else o.location
shot("all", 1600, 640, (-5.5, 3.6, 14), (.15, .85, 0), fov=22)
