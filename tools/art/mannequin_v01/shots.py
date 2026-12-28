import bpy, os, math, json
from mathutils import Vector, Matrix
H=os.path.dirname(os.path.abspath(__file__)); OUT=os.path.join(H,"r")
bpy.ops.wm.open_mainfile(filepath=os.path.join(H,"manq_v01.blend"))
sc=bpy.context.scene; sc.render.engine="BLENDER_EEVEE"; sc.view_settings.view_transform="Standard"
arm=bpy.data.objects["Armature"]; body=bpy.data.objects["Body_Mannequin"]; pack=body
arm.animation_data_clear() if arm.animation_data else None
print("BONES", [b.name for b in arm.data.bones if "Arm" in b.name or "Leg" in b.name])
g=bpy.data.materials.new("grey"); g.use_nodes=True; bs=g.node_tree.nodes["Principled BSDF"]; bs.inputs["Base Color"].default_value=(0.42,0.43,0.45,1); bs.inputs["Roughness"].default_value=0.8

w=bpy.data.worlds.new("W"); sc.world=w; w.use_nodes=True; bg=w.node_tree.nodes["Background"]
sun=bpy.data.objects.new("S",bpy.data.lights.new("S","SUN")); sc.collection.objects.link(sun)
lamp=bpy.data.objects.new("L",bpy.data.lights.new("L","SPOT")); sc.collection.objects.link(lamp); lamp.data.spot_size=math.radians(60); lamp.data.energy=60
ground=bpy.data.meshes.new("G"); ground.from_pydata([(-20,-20,0),(20,-20,0),(20,20,0),(-20,20,0)],[],[(0,1,2,3)]); go=bpy.data.objects.new("G",ground); sc.collection.objects.link(go)
sm=bpy.data.materials.new("snow"); sm.use_nodes=True; sm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value=(0.6,0.62,0.66,1); ground.materials.append(sm)
cam=bpy.data.objects.new("C",bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera=cam
def light(mode):
    if mode=="day":
        bg.inputs["Color"].default_value=(0.55,0.58,0.62,1); bg.inputs["Strength"].default_value=0.45
        sun.data.energy=1.6; sun.rotation_euler=(math.radians(55),0,math.radians(140)); lamp.data.energy=0
    else:
        bg.inputs["Color"].default_value=(0.015,0.02,0.035,1); bg.inputs["Strength"].default_value=1.0
        sun.data.energy=0.08; sun.rotation_euler=(math.radians(60),0,math.radians(200)); lamp.data.energy=40
        lamp.location=(-0.5,1.2,1.9); lamp.rotation_euler=(Vector((0,0,1.1))-Vector(lamp.location)).to_track_quat("-Z","Y").to_euler()
def rest():
    for pb in arm.pose.bones: pb.matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
def rot(n, axis, deg):
    pb=arm.pose.bones[n]; Mw=arm.matrix_world@pb.matrix; h=Mw.translation
    R=Matrix.Translation(h)@Matrix.Rotation(math.radians(deg),4,axis)@Matrix.Translation(-h)
    pb.matrix=arm.matrix_world.inverted()@R@Mw; bpy.context.view_layer.update()
X,Z,Y="X","Z","Y"
def pose(name):
    rest()
    if name=="walk_l":
        rot("Spine",Z,6); rot("Left_UpperArm",X,-30); rot("Right_UpperArm",X,30); rot("Left_LowerArm",X,-20)
        rot("Left_UpperLeg",X,-25); rot("Right_UpperLeg",X,18); rot("Right_LowerLeg",X,25)
    if name=="walk_r":
        rot("Spine",Z,-6); rot("Right_UpperArm",X,-30); rot("Left_UpperArm",X,30); rot("Right_LowerArm",X,-20)
        rot("Right_UpperLeg",X,-25); rot("Left_UpperLeg",X,18); rot("Left_LowerLeg",X,25)
    if name=="run":
        rot("Spine",X,12); rot("Chest",Z,10); rot("Left_UpperArm",X,-55); rot("Right_UpperArm",X,50); rot("Left_LowerArm",X,-75); rot("Right_LowerArm",X,-60)
        rot("Left_UpperLeg",X,-45); rot("Left_LowerLeg",X,40); rot("Right_UpperLeg",X,30); rot("Right_LowerLeg",X,60)
    if name=="arms_up":
        rot("Left_UpperArm",X,-85); rot("Right_UpperArm",X,-85); rot("Left_LowerArm",X,-30); rot("Right_LowerArm",X,-30)
    if name=="reach_across":
        rot("Chest",Z,-15); rot("Left_UpperArm",X,-60); rot("Left_UpperArm",Z,-45); rot("Left_LowerArm",X,-40); rot("Right_UpperArm",X,35)
def shoot(fn, loc, tgt=None, rotd=None, lens=None, ortho=None, res=(480,560)):
    sc.render.resolution_x,sc.render.resolution_y=res
    cam.location=loc
    if ortho: cam.data.type="ORTHO"; cam.data.ortho_scale=ortho
    else: cam.data.type="PERSP"; cam.data.sensor_fit="VERTICAL"; cam.data.angle_y=math.radians(lens)
    if rotd: cam.rotation_euler=[math.radians(a) for a in rotd]
    else: cam.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat("-Z","Y").to_euler()
    sc.render.filepath=os.path.join(OUT,fn); bpy.ops.render.render(write_still=True)
JOB=os.environ.get("JOB","all")
if JOB in("all","turn"):
    light("day"); rest()
    for k in range(8):
        a=math.radians(k*45); d=Vector((math.sin(a),math.cos(a),0))
        shoot(f"turn_{k}.png", Vector((0,0,0.95))+d*5+Vector((0,0,0.2)), tgt=(0,0,0.92), ortho=2.1, res=(300,560))
if JOB in("all","game"):
    for mode in ("day","night"):
        light(mode)
        for p in ("rest","walk_l","run"):
            pose(p); shoot(f"game_{mode}_{p}.png",(-0.4,1.85,1.8),rotd=(78,0,180),lens=70,res=(640,360))
if JOB in("all","close"):
    light("day")
    for p in ("rest","walk_l","walk_r","run","arms_up","reach_across"):
        pose(p); shoot(f"close_{p}.png",(0.15,1.35,1.45),tgt=(0,0,1.25),lens=40,res=(420,520))
if JOB in("all","size"):
    light("day"); rest()
    before={o.name for o in bpy.data.objects}
    bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A2b/BodyA2b.fbx")
    na=[o for o in bpy.data.objects if o.name not in before]
    aa=[o for o in na if o.type=="ARMATURE"][0]
    if aa.animation_data: aa.animation_data.action=None
    aa.location.x+=1.25; arm.location.x-=0.0
    for o in na:
        if o.type=="MESH": o.data.materials.clear(); o.data.materials.append(g)
    shoot("size_front.png",(0.62,-6,0.95),tgt=(0.62,0,0.92),ortho=2.6,res=(700,700))
    shoot("size_side.png",(6,0,0.95),tgt=(0,0,0.92),ortho=2.3,res=(700,700))
    aa.location.x-=0.95; aa.location.y+=0.0
