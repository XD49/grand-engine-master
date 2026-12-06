import bpy,sys,math,json
from mathutils import Vector
a=sys.argv[sys.argv.index("--")+1:]; f,out=a[0],a[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
if f.lower().endswith(".fbx"): bpy.ops.import_scene.fbx(filepath=f)
else: bpy.ops.import_scene.gltf(filepath=f)
ms=[o for o in bpy.data.objects if o.type=='MESH']
v=t=q=0
for o in ms:
    v+=len(o.data.vertices); q+=sum(1 for p in o.data.polygons if len(p.vertices)==4)
    o.data.calc_loop_triangles(); t+=len(o.data.loop_triangles)
pts=[o.matrix_world@Vector(c) for o in ms for c in o.bound_box]
mn=Vector([min(p[i] for p in pts) for i in range(3)]); mx=Vector([max(p[i] for p in pts) for i in range(3)])
c=(mn+mx)/2; size=max(mx-mn)
info=dict(file=f,objects=len(ms),verts=v,tris=t,quads=q,size=[round(x,3) for x in (mx-mn)],armatures=sum(1 for o in bpy.data.objects if o.type=='ARMATURE'),images=[i.name+" %dx%d"%tuple(i.size) for i in bpy.data.images],parts=sorted([(len(o.data.polygons),o.name) for o in ms],reverse=True)[:25])
print("INFO",json.dumps(info))
sc=bpy.context.scene; sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=sc.render.resolution_y=700
sc.world=bpy.data.worlds.new("w"); sc.world.use_nodes=True; bg=sc.world.node_tree.nodes["Background"]; bg.inputs[0].default_value=(0.45,0.45,0.47,1); bg.inputs[1].default_value=1.2
sun=bpy.data.objects.new("s",bpy.data.lights.new("s",'SUN')); sun.data.energy=3; sun.rotation_euler=(math.radians(50),0,math.radians(30)); sc.collection.objects.link(sun)
cam=bpy.data.objects.new("c",bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=size*1.2
for nm,ang in [("front",0),("threeq",35),("side",90),("back",180)]:
    r=math.radians(ang); d=size*4
    cam.location=(c.x+d*math.sin(r),c.y-d*math.cos(r),c.z); cam.rotation_euler=(math.pi/2,0,r)
    sc.render.filepath=f"{out}_{nm}.png"; bpy.ops.render.render(write_still=True)
if len(a)>2:  # wire view
    sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.show_object_outline=False
    for o in ms:
        m=o.modifiers.new("w",'WIREFRAME'); m.thickness=size*0.002; m.use_replace=False
    cam.location=(c.x+size*4*math.sin(0.6),c.y-size*4*math.cos(0.6),c.z); cam.rotation_euler=(math.pi/2,0,0.6)
    sc.render.filepath=f"{out}_wire.png"; bpy.ops.render.render(write_still=True)
