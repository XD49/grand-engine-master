# MANNEQUIN v01: Quaternius UAL1 (CC0) mannequin mesh conformed onto the A2b 67-bone rig, auto-weighted.
import bpy, os, math
from mathutils import Vector, Matrix
H=os.path.dirname(os.path.abspath(__file__))
A2B="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A2b/BodyA2b.fbx"
UAL="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/_ref/UAL1_Standard_RM.fbx"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=A2B)
arm=bpy.data.objects["Armature"]
for o in [o for o in bpy.data.objects if o.type=="MESH"]: bpy.data.objects.remove(o)
if arm.animation_data: arm.animation_data.action=None
for pb in arm.pose.bones: pb.matrix_basis=Matrix.Identity(4)
AH={b.name:arm.matrix_world@b.head_local for b in arm.data.bones}
before={o.name for o in bpy.data.objects}
bpy.ops.import_scene.fbx(filepath=UAL)
new=[o for o in bpy.data.objects if o.name not in before]
ua=[o for o in new if o.type=="ARMATURE"][0]; um=[o for o in new if o.type=="MESH"][0]
RZ=Matrix.Rotation(math.pi,4,"Z")
UH={b.name:RZ@(ua.matrix_world@b.head_local) for b in ua.data.bones}
def seg(u0,u1,a0,a1):
    du=(u1-u0); da=(a1-a0); s=da.length/du.length; n=du.normalized()
    S=Matrix.Identity(4)
    for i in range(3):
        for j in range(3): S[i][j]+= (s-1)*n[i]*n[j]
    R=n.rotation_difference(da.normalized()).to_matrix().to_4x4()
    return Matrix.Translation(a0)@R@S@Matrix.Translation(-u0)
T={}
st=(AH["Neck"]-AH["Hips"]).length/(UH["neck_01"]-UH["pelvis"]).length
du=(UH["neck_01"]-UH["pelvis"]).normalized(); da=(AH["Neck"]-AH["Hips"]).normalized()
Tt=Matrix.Translation(AH["Hips"])@du.rotation_difference(da).to_matrix().to_4x4()@Matrix.Scale(st,4)@Matrix.Translation(-UH["pelvis"])
print("TORSO lean deg", round(math.degrees(du.angle(da)),1))
for n in ("root","pelvis","spine_01","spine_02","spine_03","neck_01","Head"): T[n]=Tt
for s,S in (("l","Left"),("r","Right")):
    T[f"clavicle_{s}"]=Tt; print("SHOULDER gap", s, [round(x,3) for x in (Tt@UH[f"upperarm_{s}"]-AH[f"{S}_UpperArm"])])
    T[f"upperarm_{s}"]=seg(UH[f"upperarm_{s}"],UH[f"lowerarm_{s}"],AH[f"{S}_UpperArm"],AH[f"{S}_LowerArm"])
    T[f"lowerarm_{s}"]=seg(UH[f"lowerarm_{s}"],UH[f"hand_{s}"],AH[f"{S}_LowerArm"],AH[f"{S}_Hand"])
    Th=seg(UH[f"hand_{s}"],UH[f"middle_01_{s}"],AH[f"{S}_Hand"],AH[f"{S}_MiddleProximal"])
    for b in ua.data.bones:
        if b.name==f"hand_{s}" or (b.name.endswith(f"_{s}") and any(f in b.name for f in ("thumb","index","middle","ring","pinky"))): T[b.name]=Th
    T[f"thigh_{s}"]=seg(UH[f"thigh_{s}"],UH[f"calf_{s}"],AH[f"{S}_UpperLeg"],AH[f"{S}_LowerLeg"])
    T[f"calf_{s}"]=seg(UH[f"calf_{s}"],UH[f"foot_{s}"],AH[f"{S}_LowerLeg"],AH[f"{S}_Foot"])
    T[f"foot_{s}"]=seg(UH[f"foot_{s}"],UH[f"ball_{s}"],AH[f"{S}_Foot"],AH[f"{S}_Toes"])
    T[f"ball_{s}"]=seg(UH[f"ball_{s}"],UH[f"ball_leaf_{s}"],AH[f"{S}_Toes"],AH[f"{S}_ToesEnd"])
    T[f"ball_leaf_{s}"]=T[f"ball_{s}"]
gn={g.index:g.name for g in um.vertex_groups}
me=um.data; MW=RZ@um.matrix_world
co=[]
miss=set()
for v in me.vertices:
    p=MW@v.co; acc=Vector((0,0,0)); tw=0
    for g in v.groups:
        n=gn[g.group]
        if n not in T: miss.add(n); continue
        acc+= g.weight*(T[n]@p); tw+=g.weight
    co.append(acc/tw if tw>0 else Tt@p)
print("MISSING maps", miss, "st", round(st,3))
nm=me.copy(); nm.name="Body_Mannequin"
for i,v in enumerate(nm.vertices): v.co=co[i]
nm.materials.clear()
mat=bpy.data.materials.new("Mannequin_Grey"); mat.use_nodes=True; mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value=(0.42,0.43,0.45,1); mat.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value=0.8
nm.materials.append(mat)
for p in nm.polygons: p.material_index=0
body=bpy.data.objects.new("Body_Mannequin",nm); bpy.context.scene.collection.objects.link(body)
MAP={"pelvis":"Hips","spine_01":"Spine","spine_02":"Chest","spine_03":"UpperChest","neck_01":"Neck","Head":"Head"}
for s_,S in (("l","Left"),("r","Right")):
    MAP.update({f"clavicle_{s_}":f"{S}_Shoulder",f"upperarm_{s_}":f"{S}_UpperArm",f"lowerarm_{s_}":f"{S}_LowerArm",f"hand_{s_}":f"{S}_Hand",
                f"thigh_{s_}":f"{S}_UpperLeg",f"calf_{s_}":f"{S}_LowerLeg",f"foot_{s_}":f"{S}_Foot",f"ball_{s_}":f"{S}_Toes"})
    for f,F in (("thumb","Thumb"),("index","Index"),("middle","Middle"),("ring","Ring"),("pinky","Pinky")):
        for k,K in (("01","Proximal"),("02","Intermediate"),("03","Distal")): MAP[f"{f}_{k}_{s_}"]=f"{S}_{F}{K}"
W=os.environ.get("W","ual")
for o in new:
    if o.name in bpy.data.objects and o!=um: bpy.data.objects.remove(o)
if W=="ual":
    for g in list(body.vertex_groups): body.vertex_groups.remove(g)
    for b in arm.data.bones: body.vertex_groups.new(name=b.name)
    for v in me.vertices:
        for g in v.groups:
            n=MAP.get(gn[g.group])
            if n is None: raise SystemExit("unmapped "+gn[g.group])
            if g.weight>0: body.vertex_groups[n].add([v.index], g.weight, "ADD")
    bpy.data.objects.remove(um)
    body.parent=arm; mod=body.modifiers.new("Armature","ARMATURE"); mod.object=arm
    for g in list(body.vertex_groups):
        if not any(g.index==vg.group for v in nm.vertices for vg in v.groups): body.vertex_groups.remove(g)
    bpy.context.view_layer.objects.active=body; body.select_set(True)
    bpy.ops.object.vertex_group_normalize_all(lock_active=False)
zero=sum(1 for v in nm.vertices if not v.groups or sum(g.weight for g in v.groups)<0.5)
xs=[v.co for v in nm.vertices]
print("BODY verts",len(nm.vertices),"groups",len(body.vertex_groups),"unweighted",zero,"height",round(max(c.z for c in xs),3),"width",round(max(c.x for c in xs)-min(c.x for c in xs),3),"islands?","mods",[m.type for m in body.modifiers])
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(H,"manq_v01.blend"))
