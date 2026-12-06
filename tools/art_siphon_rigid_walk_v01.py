import bpy,sys,math
from mathutils import Vector
a=sys.argv[sys.argv.index("--")+1:]; f,blend,out=a[0],a[1],a[2]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=f)
P={o.name.replace("tripo_part_",""):o for o in bpy.data.objects if o.type=='MESH'}
names={"0":"Body_Sack","1":"Arm_L","3":"Arm_R","2":"Leg_L","4":"Leg_R","5":"Claw_R","7":"Claw_L","6":"Lantern","8":"Pauldron_R","9":"Pauldron_L","10":"Bit"}
for k,o in P.items():
    mw=o.matrix_world.copy(); o.parent=None; o.matrix_world=mw
bpy.context.view_layer.update()
def bbox(o):
    bb=[o.matrix_world@Vector(c) for c in o.bound_box]
    return Vector([min(v[i] for v in bb) for i in range(3)]),Vector([max(v[i] for v in bb) for i in range(3)])
def ctr(o): mn,mx=bbox(o); return (mn+mx)/2
def set_origin(o,p):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o
    bpy.context.scene.cursor.location=p; bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
piv={}
piv["1"]=ctr(P["9"]); piv["3"]=ctr(P["8"])
for leg in ("2","4"):
    mn,mx=bbox(P[leg]); piv[leg]=Vector(((mn.x+mx.x)/2,(mn.y+mx.y)/2,mx.z-0.02))
for claw in ("5","7"):
    mn,mx=bbox(P[claw]); piv[claw]=Vector(((mn.x+mx.x)/2-0.02,(mn.y+mx.y)/2,mx.z-0.01))
mn,mx=bbox(P["6"]); piv["6"]=Vector(((mn.x+mx.x)/2,(mn.y+mx.y)/2,mn.z))
piv["0"]=Vector((0.03,-0.03,-0.09))
for k,p in piv.items(): set_origin(P[k],p)
def parent(c,p):
    mw=c.matrix_world.copy(); c.parent=p; c.matrix_parent_inverse=p.matrix_world.inverted(); c.matrix_world=mw
B=P["0"]
for k in ("1","3","2","4","6","8","9","10"): parent(P[k],B)
parent(P["5"],P["3"]); parent(P["7"],P["1"])
for k,o in P.items(): o.name="Siphon_"+names[k]; o.rotation_mode='XYZ'
sc=bpy.context.scene; N=24; sc.frame_start=1; sc.frame_end=N; sc.render.fps=24
bz=B.location.z
for fr in range(1,N+2):
    t=(fr-1)/N*2*math.pi
    s=math.sin(t)
    # machine timing: legs move in a held-then-snap way (rounded square wave)
    sq=math.tanh(2.2*s)/math.tanh(2.2)
    P["4"].rotation_euler.y= math.radians(24)*sq; P["2"].rotation_euler.y=-math.radians(24)*sq
    P["3"].rotation_euler.y=-math.radians(16)*sq; P["1"].rotation_euler.y= math.radians(16)*sq
    P["5"].rotation_euler.y= math.radians(10)*sq; P["7"].rotation_euler.y=-math.radians(10)*sq
    B.location.z=bz+0.012*abs(math.cos(t)); B.rotation_euler.y=math.radians(2.5)*math.cos(2*t); B.rotation_euler.x=math.radians(2)*s
    P["6"].rotation_euler.y=math.radians(9)*math.sin(2*t-1.0); P["6"].rotation_euler.x=math.radians(5)*math.sin(t-0.8)
    for o in (P["4"],P["2"],P["3"],P["1"],P["5"],P["7"],P["6"],B):
        o.keyframe_insert("rotation_euler",frame=fr)
    B.keyframe_insert("location",frame=fr)
sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=sc.render.resolution_y=420
sc.world=bpy.data.worlds.new("w"); sc.world.use_nodes=True; bg=sc.world.node_tree.nodes["Background"]; bg.inputs[0].default_value=(0.42,0.43,0.46,1); bg.inputs[1].default_value=1.1
sun=bpy.data.objects.new("s",bpy.data.lights.new("s",'SUN')); sun.data.energy=3; sun.rotation_euler=(math.radians(55),0,math.radians(-30)); sc.collection.objects.link(sun)
cam=bpy.data.objects.new("c",bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=1.3
ang=math.radians(-25)   # camera from the -y side, a little to the front
cam.location=(0.0+4*math.sin(-ang),-4*math.cos(ang),0.0); cam.rotation_euler=(math.pi/2,0,-ang)
bpy.ops.wm.save_as_mainfile(filepath=blend)
for fr in range(1,N+1,2):
    sc.frame_set(fr); sc.render.filepath=f"{out}_{fr:02d}.png"; bpy.ops.render.render(write_still=True)
