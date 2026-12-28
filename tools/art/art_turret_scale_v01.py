# ART-1: turret beside the player (1.8 m) and the Raider4 walker (~2.1 m across the legs), Eevee, game-ish eye height.
# blender -b --python art_turret_scale_v01.py -- <turret .blend> <player fbx> <raider fbx> <out png prefix>
import bpy, sys, os, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; tb, pf, rf, out = [os.path.abspath(x) for x in a[:4]]
bpy.ops.wm.read_factory_settings(use_empty=True)
with bpy.data.libraries.load(tb, link=False) as (s, d): d.collections = ["Turret"]
col = d.collections[0]; bpy.context.scene.collection.children.link(col)
for o in col.objects:
    if o.name.startswith("TUR_Frost"): o.hide_render = True
def imp(f):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); return [o for o in bpy.data.objects if o not in before]
pl = imp(pf); r = bpy.data.objects.new("PlayerRoot", None); bpy.context.scene.collection.objects.link(r)
for o in pl:
    if o.parent is None: o.parent = r
r.scale = (1.8, 1.8, 1.8); r.location = (1.75, 0.2, 0.9); r.rotation_euler = (0, 0, math.radians(-30))
rd = imp(rf); r2 = bpy.data.objects.new("RaiderRoot", None); bpy.context.scene.collection.objects.link(r2)
for o in rd:
    if o.parent is None: o.parent = r2
r2.location = (-1.2, -4.2, 0); r2.rotation_euler = (0, 0, math.radians(200))
bpy.context.view_layer.update()
paths, rig = turntable([], out, 6.0, Vector((0, -1.2, 1.0)), res=1100, views=(("scale_threeq", 35),), el=12, dist=1.45)
sc = bpy.context.scene; cam = sc.camera
cam.data.lens = 35
# second: third-person-like over-the-shoulder from behind the base, looking out at the raider
cam.location = (2.6, 4.2, 2.1); cam.rotation_euler = (math.radians(80), 0, math.radians(155))
sc.render.filepath = out + "_scale_from_base.png"; bpy.ops.render.render(write_still=True)
