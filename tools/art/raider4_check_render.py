# Check renders of a Raider4 blend (Eevee, a sun and a grey world added for the render only; nothing is saved).
import bpy, sys
from mathutils import Vector
out=sys.argv[sys.argv.index("--")+1]
sc=bpy.context.scene
sc.render.engine='BLENDER_EEVEE'
sc.render.resolution_x=1280; sc.render.resolution_y=720
w=bpy.data.worlds.new("chk"); sc.world=w; w.use_nodes=True
bg=w.node_tree.nodes["Background"]; bg.inputs[0].default_value=(0.32,0.35,0.4,1); bg.inputs[1].default_value=0.9
sd=bpy.data.lights.new("chk_sun",'SUN'); sd.energy=3.5; so=bpy.data.objects.new("chk_sun",sd); sc.collection.objects.link(so); so.rotation_euler=(0.9,0.1,0.6)
cam=bpy.data.objects["Cam"]; sc.camera=cam
views=[((3.2,-4.2,2.2),(0,0,0.6)),((0,-5.5,1.0),(0,0,0.7)),((2.0,-2.4,0.7),(0.8,-0.8,0.4)),((0.9,-2.6,1.3),(0,0,1.0))]
for i,(p,t) in enumerate(views):
    cam.location=p; cam.rotation_euler=(Vector(t)-Vector(p)).to_track_quat('-Z','Y').to_euler()
    sc.render.filepath=out+f"_{i}.png"; bpy.ops.render.render(write_still=True)
