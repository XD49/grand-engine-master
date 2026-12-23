# the real locker from the crash field, in the HUD's own light, to hold the HUD's metal against.   blender -b ../../../Props/CrashField/v02_stage1/CrashField_v02_stage1.blend -P render_prop.py -- <out folder>
import bpy, sys, os, math; from mathutils import Vector as V
O = sys.argv[-1]; H = os.path.dirname(os.path.abspath(__file__)); T = H+"/../../../Props/CrashField/v03_frontier/tex/"; sc = bpy.context.scene
src = open(H+"/render_hud.py").read(); hud = src[src.index("w = bpy.data.worlds.new"):src.index("cam = bpy.data")]
for o in list(sc.objects):
    if o.name != "CF_Locker_Standing_Closed": bpy.data.objects.remove(o)
o = sc.objects["CF_Locker_Standing_Closed"]; o.hide_render = o.hide_viewport = False; o.hide_set(False); print("AT", o.location[:], o.dimensions[:])
for m in o.data.materials:
    for n in m.node_tree.nodes:
        if n.type == "TEX_IMAGE" and n.image:
            f = T+os.path.basename(bpy.path.abspath(n.image.filepath).replace("\\", "/")); print(f, os.path.exists(f))
            if os.path.exists(f): cs, am = n.image.colorspace_settings.name, n.image.alpha_mode; n.image = bpy.data.images.load(f); n.image.colorspace_settings.name = cs; n.image.alpha_mode = am
exec(hud); r = sc.render; r.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64; r.film_transparent = True; r.image_settings.color_mode = "RGBA"; sc.view_settings.view_transform = "Standard"; r.use_border = False; r.resolution_percentage = 100
c = [o.matrix_world@V(v) for v in o.bound_box]; mid = sum(c, V())/8
# the HUD is lit for a camera looking straight down: turn that light so it falls on the locker's front the same way
from mathutils import Matrix as M
rot = M.Rotation(math.radians(90), 4, "X"); s.rotation_euler = (rot@s.rotation_euler.to_matrix().to_4x4()).to_euler()
for n in t.nodes:
    if n.type == "VECT_MATH" and n.operation == "DOT_PRODUCT": n.inputs[1].default_value = rot.to_3x3()@V(n.inputs[1].default_value)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
for name, d, sz in (("front", V((0, -1, 0)), (700, 1150)), ("angle", V((.55, -1, .35)), (900, 1150))):
    cam.location = mid+d.normalized()*6; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler(); cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.0; r.resolution_x, r.resolution_y = sz; r.filepath = f"{O}/prop_{name}.png"; bpy.ops.render.render(write_still=True)
