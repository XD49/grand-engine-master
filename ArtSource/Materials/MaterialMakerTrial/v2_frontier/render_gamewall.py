# The coder's trial wall, camera and fire place rebuilt in Blender (Eevee + ray tracing) to judge bumps and shine.
# 1) python render_gamewall.py bake <out folder> [folder with 128/] [old]   2) blender -b --factory-startup -P render_gamewall.py -- <out folder> <tag> ...
import sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); import numpy as np
if "bake" in sys.argv:                                                 # full-wall pictures, 160 px per metre, so Blender needs no mapping rule
    from wall_maps import *; O = sys.argv[2]; SRC = sys.argv[3] if len(sys.argv) > 3 else HERE; old = "old" in sys.argv; os.makedirs(O+"/bake", exist_ok=True); R = 160
    def put(n, c, m, r, nm):
        for k, a in (("colour", srgb(c)), ("mr", np.stack([m, r, m*0], -1)), ("normal", nm)): Image.fromarray((np.clip(a, 0, 1)*255+.5).astype("uint8")).save(f"{O}/bake/{n}_{k}.png")
    ax = lambda w, h, x0: np.meshgrid(x0+(np.arange(int(w*R))+.5)/R, h-(np.arange(int(h*R))+.5)/R)
    for s in ("Dry", "Frosted"):
        t = ("old" if old else "new")+s; X, Y = ax(5.6, 1.875, -2.8); put(t+"_wall", *plate(SRC, s, X, Y, not old))
        for i, x0 in enumerate((-3, 3)): X, Y = ax(.5, 2., -.25); put(f"{t}_post{i}", *(plate(SRC, s, X+x0, Y, False) if old else post(SRC, s, X, Y, i*2)))
    raise SystemExit
import bpy
from mathutils import Vector as V
O, *TAGS = sys.argv[sys.argv.index("--")+1:]; sc = bpy.context.scene; [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x, sc.render.resolution_y = 1280, 720
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
def flat(n, c): m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = .9; return m
def box(x, y, z, sx, sy, sz, m):                                       # front face filled 0..1 by the picture
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x, y, z)); o = bpy.context.object; o.scale = (sx, sy, sz); me = o.data; uv = me.uv_layers[0]
    for p in me.polygons:
        for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = ((c.x if abs(p.normal.x) < .5 else c.y)+.5, (c.z if abs(p.normal.z) < .5 else .49)+.5)
    me.materials.append(m); return o
snow = flat("snow", (.62, .66, .72)); bpy.ops.mesh.primitive_plane_add(size=200); bpy.context.object.data.materials.append(snow)
wallo = box(0, .1875, .9375, 5.6, .375, 1.875, snow); posts = [box(x, .1875, 1, .5, .5, 2, snow) for x in (-3, 3)]
def body(x, y):                                                        # a plain 1.8 m figure for scale
    g = flat("body", (.25, .25, .25)); 
    for px, z, r, h in ((0, 1.66, .10, .27), (0, 1.22, .19, .62), (-.10, .46, .085, .92), (.10, .46, .085, .92), (-.26, 1.12, .06, .66), (.26, 1.12, .06, .66)):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, location=(x+px, y, z)); o = bpy.context.object; o.scale = (r, r, h/2); o.data.materials.append(g); [setattr(p, "use_smooth", True) for p in o.data.polygons]
body(-1.7, -.8)
def mat(n):
    m = bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; L = t.links.new
    def im(k, cs): i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(f"{O}/bake/{n}_{k}.png"); i.image.colorspace_settings.name = cs; return i.outputs[0]
    L(im("colour", "sRGB"), b.inputs["Base Color"]); s = t.nodes.new("ShaderNodeSeparateColor"); L(im("mr", "Non-Color"), s.inputs[0]); L(s.outputs[0], b.inputs["Metallic"]); L(s.outputs[1], b.inputs["Roughness"]); q = t.nodes.new("ShaderNodeNormalMap"); L(im("normal", "Non-Color"), q.inputs["Color"]); L(q.outputs[0], b.inputs["Normal"]); return m
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = "VERTICAL"; cam.data.angle_y = math.radians(70)
def look(a, b, fov=70): cam.location = a; cam.rotation_euler = (V(b)-V(a)).to_track_quat("-Z", "Y").to_euler(); cam.data.angle_y = math.radians(fov)
fl = bpy.data.lights.new("fire", "POINT"); fire = bpy.data.objects.new("fire", fl); sc.collection.objects.link(fire); fire.location = (4, -1.4, .55); fl.color = (1, .36, .09); fl.shadow_soft_size = .22; sl = bpy.data.lights.new("sun", "SUN"); sun = bpy.data.objects.new("sun", sl); sc.collection.objects.link(sun); sl.angle = 1.; sl.color = (.9, .95, 1)
def night(): bg.inputs[0].default_value = (.012, .017, .024, 1); fl.energy = 170; sl.energy = .03
def day(): bg.inputs[0].default_value = (.43, .47, .54, 1); fl.energy = 0; sl.energy = .5; sun.rotation_euler = (math.radians(40), 0, math.radians(-60))
VIEWS = {"3m": ((0, -3, 1.73), (0, 0, 1), 70), "right": ((1.9, -1.9, 1.6), (2.5, 0, 1.0), 62), "15m": ((0, -15, 1.73), (0, 0, 1), 20)}
for t in TAGS:
    wallo.data.materials[0] = mat(t+"_wall")
    for i, p in enumerate(posts): p.data.materials[0] = mat(f"{t}_post{i}")
    for lt, f in (("night", night), ("day", day)):
        f()
        for v, a in VIEWS.items():
            if lt == "day" and v == "15m": continue
            look(*a); sc.render.filepath = f"{O}/{t}_{v}_{lt}.png"; bpy.ops.render.render(write_still=True)
