# Renders for the ART-CRASH-1 sheet, Eevee + ray tracing.
#   blender -b CrashField_v01_grey.blend -P render_crashfield_grey.py -- <out folder> [quick]
import bpy, sys, os, math
from mathutils import Vector as V
a = sys.argv[sys.argv.index("--")+1:]; OUT = a[0]; quick = "quick" in a
os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True
sc.eevee.taa_render_samples = 16 if quick else 64
sc.view_settings.view_transform = "Standard"
N = ["CF_KitBag", "CF_AmmoCase_Closed", "CF_AmmoCase_Open", "CF_Locker_Standing", "CF_Locker_Down", "CF_Crewman_Slumped", "CF_Crewman_Side"]
O = [bpy.data.objects[n] for n in N]
def mat(n, c):
    m = bpy.data.materials.new(n); m.use_nodes = True; p = m.node_tree.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = (*c, 1); p.inputs["Roughness"].default_value = .95; return m
bpy.ops.mesh.primitive_plane_add(size=400); g = bpy.context.object; g.data.materials.append(mat("snow", (.62, .64, .67)))
def block(name, d, c, m):
    bpy.ops.mesh.primitive_cube_add(size=1, location=c); o = bpy.context.object; o.name = name; o.scale = d; o.data.materials.append(m); return o
man = block("REF_1p8m", (.46, .28, 1.8), (0, 0, .9), mat("ref", (.42, .44, .48)))
wall = block("REF_wall", (1.3, .12, .95), (0, 0, .475), mat("wall", (.52, .53, .55)))
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
def look(p, t): cam.location = p; cam.rotation_euler = (V(t)-V(p)).to_track_quat("-Z", "Y").to_euler()
def shot(n, w_, h_):
    k = .6 if quick else 1
    sc.render.resolution_x, sc.render.resolution_y = int(w_*k), int(h_*k); sc.render.filepath = os.path.join(OUT, n+".png"); bpy.ops.render.render(write_still=True)
def day():
    bg.inputs[0].default_value = (.74, .78, .84, 1); bg.inputs[1].default_value = .55
    sun.data.energy = 2.4; sun.data.angle = .15; sun.rotation_euler = (math.radians(48), 0, math.radians(-52)); sun.data.color = (1, 1, 1)
def bounds(o):
    c = [o.matrix_world @ V(b) for b in o.bound_box]; return V([min(p[i] for p in c) for i in range(3)]), V([max(p[i] for p in c) for i in range(3)])
for o in O: o.location = (0, 0, 0); o.hide_render = True
bpy.context.view_layer.update()
def fit(lo, hi, az, el, fov, asp, pad):
    """camera distance so that every corner of the box is in frame"""
    cam.data.sensor_fit = "VERTICAL"; cam.data.angle = math.radians(fov); c = (lo+hi)/2
    d = V((math.sin(az)*math.cos(el), -math.cos(az)*math.cos(el), math.sin(el))); r = (-d).to_track_quat("-Z", "Y"); R, U = r @ V((1, 0, 0)), r @ V((0, 1, 0))
    t = math.tan(math.radians(fov)/2); D = 0
    for i in range(8):
        p = V([(lo, hi)[i >> k & 1][k] for k in range(3)])-c
        D = max(D, p.dot(d) + max(abs(p.dot(U))/t, abs(p.dot(R))/(t*asp))*pad)
    look(c+d*D, c)
az = {n: math.radians(v) for n, v in zip(N, (-32, 35, 32, -16, 42, 30, -28))}
day()
for o in O:
    o.hide_render = False; n = o.name; lo, hi = bounds(o)
    wall.hide_render = n != "CF_Crewman_Slumped"
    wall.location.y = hi.y + .065 if n == "CF_Crewman_Slumped" else 0
    # 1: with the 1.8 m block at its side
    man.hide_render = False
    side = 1
    man.location = (lo.x-.5, .25, .9)
    blo, bhi = V((min(lo.x-.75, lo.x), min(lo.y, .1), 0)), V((hi.x, max(hi.y, .4), 1.82))
    fit(blo, bhi, az[n], math.radians(13), 28, 1, 1.03); shot("ref_"+n, 560, 560)
    # 2: close, front three-quarter; 3: close, from behind
    man.hide_render = True
    fit(lo, hi, az[n], math.radians(20), 28, 1, 1.08); shot("close_"+n, 560, 560)
    wall.hide_render = True
    fit(lo, hi, az[n]+math.pi*.86, math.radians(24), 28, 1, 1.08); shot("back_"+n, 560, 560)
    o.hide_render = True
man.hide_render = wall.hide_render = True
# night row: all seven on an arc exactly 15 m from the game camera height, dim moon, haze
for o in O: o.hide_render = False
wall.hide_render = False
bg.inputs[0].default_value = (.115, .135, .17, 1); bg.inputs[1].default_value = 1.0
bpy.data.materials["wall"].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.60, .62, .65, 1)
bpy.data.materials["CF_Grey"].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.16, .16, .16, 1)
sun.data.energy = .45; sun.data.color = (.75, .84, 1); sun.rotation_euler = (math.radians(55), 0, math.radians(40))
for i, o in enumerate(O):
    t = math.radians((i-3)*9.2); o.location = (15*math.sin(t), 15*math.cos(t), 0); o.rotation_euler.z = -t + [math.radians(v) for v in (18, -25, -22, 16, -42, -26, 15)][i]
    if o.name == "CF_Crewman_Slumped":
        bpy.context.view_layer.update(); hy = max(v.co.y for v in o.data.vertices)+.065
        p = o.matrix_world @ V((0, hy, .475)); wall.location = p; wall.rotation_euler.z = o.rotation_euler.z
sc.eevee.use_shadows = True
cam.data.sensor_fit = "VERTICAL"; cam.data.angle = math.radians(42); look((0, 0, 2.0), (0, 15, .75))
sc.render.resolution_percentage = 100
q = quick; quick = False; shot("night", 1920, 1080)
