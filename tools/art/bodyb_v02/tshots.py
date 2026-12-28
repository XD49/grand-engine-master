# textured shots: day light, game follow camera + close back. args: blend outdir tag
import bpy, os, math, sys
from mathutils import Vector
a=sys.argv[sys.argv.index("--")+1:]; BL,OUT,TAG=a
bpy.ops.wm.open_mainfile(filepath=BL)
sc=bpy.context.scene; sc.render.engine="BLENDER_EEVEE"; sc.view_settings.view_transform="Standard"
pack=bpy.data.objects["Pack_A2b"]; pack.hide_render=True
w=bpy.data.worlds.new("W"); sc.world=w; w.use_nodes=True; bg=w.node_tree.nodes["Background"]
bg.inputs["Color"].default_value=(0.62,0.65,0.7,1); bg.inputs["Strength"].default_value=0.9
sun=bpy.data.objects.new("S",bpy.data.lights.new("S","SUN")); sc.collection.objects.link(sun); sun.data.energy=1.2; sun.rotation_euler=(math.radians(55),0,math.radians(140))
g=bpy.data.meshes.new("G"); g.from_pydata([(-20,-20,0),(20,-20,0),(20,20,0),(-20,20,0)],[],[(0,1,2,3)]); go=bpy.data.objects.new("G",g); sc.collection.objects.link(go)
sm=bpy.data.materials.new("snow"); sm.use_nodes=True; sm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value=(0.75,0.77,0.8,1); g.materials.append(sm)
cam=bpy.data.objects.new("C",bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera=cam
def shoot(fn,loc,tgt,lens,res):
    sc.render.resolution_x,sc.render.resolution_y=res; cam.location=loc; cam.data.sensor_fit="VERTICAL"; cam.data.angle_y=math.radians(lens)
    cam.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat("-Z","Y").to_euler()
    sc.render.filepath=os.path.join(OUT,f"{TAG}_{fn}.png"); bpy.ops.render.render(write_still=True)
shoot("game",(0.35,3.2,2.1),(0.15,0,1.15),32,(640,360))
shoot("close",(0.15,1.35,1.45),(0,0,1.2),40,(420,520))
shoot("side",(1.3,1.0,1.4),(0,0,1.15),40,(420,520))
