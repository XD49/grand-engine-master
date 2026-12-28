# ART-CLOTH-1, the Mantle's face from close by.  blender -b --factory-startup MadeClothes_v01.blend -P render_face.py -- <out folder> [k] [pose,pose]      Blender, not the game
import sys; from math import radians, sin, cos; _a = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")]
import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
src = open(os.path.dirname(os.path.abspath(__file__))+"/made_clothes.py").read().split('if __name__ == "__main__":')[0]; exec(compile(src, os.path.dirname(os.path.abspath(__file__))+"/made_clothes.py", "exec"))
OUT = _a[0]; k = int(_a[1]) if len(_a) > 1 else 2; PS = _a[2].split(",") if len(_a) > 2 else ["idle"]; show(k); PACK.hide_render = True
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.46, .465, .48, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.5; l.data.angle = .6; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 85; sc.render.resolution_x, sc.render.resolution_y = 700, 700
for ps in PS:
    pose(ps); K = skin()[mx+"Head"]; h = K @ V((0, -.05, 1.62)); F_ = K.to_3x3() @ V((0, -1, 0)); yaw = math.atan2(F_.x, -F_.y)
    for n, az, up in (("front", 0, .05), ("left", 50, .05), ("right", -50, .05), ("low", 0, -.55), ("high", 0, .6), ("side", 90, .1)):
        a = radians(az)+yaw; d = V((sin(a), -cos(a), up)).normalized(); cam.location = h+d*1.75; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{OUT}/face_{ps}_{n}.png"; bpy.ops.render.render(write_still=True)
