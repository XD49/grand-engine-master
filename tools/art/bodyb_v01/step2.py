# BODY-B step 2: panel weights (height bands + rim match), UVs, join into the body; pack keeps its weights; socket empty.
import bpy, bmesh, os, math
from mathutils import Vector, kdtree, Matrix
H=os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.open_mainfile(filepath=os.path.join(H,"bodyb_stage1.blend"))
arm=bpy.data.objects["Armature"]; body=bpy.data.objects["Body_A2b"]; back=bpy.data.objects["BackPanel"]; pack=bpy.data.objects["PackA"]
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A2b/BodyA2b.fbx")
orig=[o for o in bpy.data.objects if o.type=="MESH" and o.name.startswith("Body_A2b") and o!=body][0]
oarm=[o for o in bpy.data.objects if o.type=="ARMATURE" and o!=arm][0]
# --- height bands from bone heads (world z)
chain=["Hips","Spine","Chest","UpperChest","Neck"]
hz=[(arm.matrix_world@arm.data.bones[n].head_local).z for n in chain]; print("BONE Z", [round(z,3) for z in hz])
def band(z):
    w={}
    if z<=hz[0]: return {chain[0]:1.0}
    for k in range(len(chain)-1):
        if hz[k]<=z<hz[k+1]:
            t=(z-hz[k])/(hz[k+1]-hz[k]); t=t*t*(3-2*t); return {chain[k]:1-t, chain[k+1]:t}
    return {chain[-1]:1.0}
# --- rim weights: k-nearest body verts (current body, which has the cut)
gname={g.index:g.name for g in body.vertex_groups}
kd=kdtree.KDTree(len(body.data.vertices))
for v in body.data.vertices: kd.insert(v.co, v.index)
kd.balance()
def near(co,k=6):
    acc={}; tot=0
    for (p,idx,d) in kd.find_n(co,k):
        wd=1/(d+0.01)
        for g in body.data.vertices[idx].groups: acc[gname[g.group]]=acc.get(gname[g.group],0)+g.weight*wd
        tot+=wd
    return {k:v/tot for k,v in acc.items()}
na=back.data.attributes["node"]
for n in set(gname.values()): back.vertex_groups.new(name=n)
for v in back.data.vertices:
    d=na.data[v.index].vector[2]; a=max(0.0,min(1.0,1-d/4.0)); a=a*a*(3-2*a)
    w={}
    for k,x in band(v.co.z).items(): w[k]=w.get(k,0)+x*(1-a)
    for k,x in near(v.co).items(): w[k]=w.get(k,0)+x*a
    s=sum(w.values())
    for k,x in w.items():
        if x/s>0.01: back.vertex_groups[k].add([v.index], x/s, "REPLACE")
# --- UVs: (theta, z) grid into a plain quilted-coat patch of the atlas
U0,U1,V0,V1=0.668,0.732,0.268,0.328
uvl=back.data.uv_layers.new(name=body.data.uv_layers.active.name)
for p in back.data.polygons:
    for li in p.loop_indices:
        vi=back.data.loops[li].vertex_index; t,z,_=na.data[vi].vector
        uvl.data[li].uv=(U0+(U1-U0)*t, V0+(V1-V0)*z)
back.data.attributes.remove(back.data.attributes["node"])
# --- join panel into body
for o in bpy.context.selected_objects: o.select_set(False)
back.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active=body
bpy.ops.object.join()
body.name="Body_B"; body.data.name="Body_B"
for p in body.data.polygons: pass
# --- pack piece: name + socket empty on UpperChest (pack contact point at the back)
pack.name="Pack_A2b"; pack.data.name="Pack_A2b"
ys=[(pack.matrix_world@v.co) for v in pack.data.vertices]
core=[p for p in ys if abs(p.x)<0.12 and 1.05<p.z<1.5]
cy=min(p.y for p in core); cz=sum(p.z for p in core)/len(core)
sock=bpy.data.objects.new("PackSocket", None); bpy.context.scene.collection.objects.link(sock)
sock.empty_display_type="ARROWS"; sock.empty_display_size=0.08
sock.parent=arm; sock.parent_type="BONE"; sock.parent_bone="UpperChest"
bpy.context.view_layer.update()
wm=Matrix.Translation(Vector((0,cy,cz)))
sock.matrix_world=wm
bpy.context.view_layer.update()
uc=arm.matrix_world@arm.data.bones["UpperChest"].matrix_local
print("SOCKET world", [round(x,4) for x in (0,cy,cz)], "UpperChest head", [round(x,4) for x in uc.translation], "local", [round(x,4) for x in (uc.inverted()@Vector((0,cy,cz)))])
# delete the temp import
names={o.name for o in bpy.data.objects if o.parent==oarm}|{orig.name,oarm.name}
for n in names:
    o=bpy.data.objects.get(n)
    if o: bpy.data.objects.remove(o)
print("BODY verts", len(body.data.vertices), "faces", len(body.data.polygons), "groups", len(body.vertex_groups), "PACK verts", len(pack.data.vertices), "mods", [m.type for m in body.modifiers], [m.type for m in pack.modifiers], "parent", body.parent.name if body.parent else None, pack.parent.name if pack.parent else None)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(H,"bodyb_stage2.blend"))
