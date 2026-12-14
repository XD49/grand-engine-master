# BODY-B v02: panel onto material slot 0, empty slot removed, panel UVs moved to a painted quilted-coat patch in BodyB_Color.png
import bpy, os
H=os.path.dirname(os.path.abspath(__file__)); D="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB"
bpy.ops.wm.open_mainfile(filepath=D+"/BodyB_v01.blend")
b=bpy.data.objects["Body_B"]; me=b.data; uv=me.uv_layers.active.data
U0,U1,V0,V1=0.668,0.732,0.268,0.328
e=2/2048; N0,N1,M0,M1=0.5009765625+e,0.5517578125-e,0.7216796875+e,0.7724609375-e
pan=[p for p in me.polygons if p.material_index==1]
for p in pan:
    for i in p.loop_indices:
        u,v=uv[i].uv; t=(u-U0)/(U1-U0); z=(v-V0)/(V1-V0)
        uv[i].uv=(N0+(N1-N0)*t, M0+(M1-M0)*z)
    p.material_index=0
b.active_material_index=1; bpy.context.view_layer.objects.active=b
for o in bpy.context.selected_objects: o.select_set(False)
b.select_set(True); bpy.ops.object.material_slot_remove()
img=bpy.data.images.load(os.path.join(D,"BodyB_Color.png")); img.name="BodyB_Color.png"
mat=me.materials[0]
pk=bpy.data.objects["Pack_A2b"]
# body gets its own material copy with the new texture; pack keeps the original
m2=mat.copy(); m2.name="BodyB_Coat"; me.materials[0]=m2
for n in m2.node_tree.nodes:
    if n.type=="TEX_IMAGE": n.image=img
print("PANEL faces",len(pan),"slots",[m.name for m in me.materials],"pack",[m.name for m in pk.data.materials])
bpy.ops.wm.save_as_mainfile(filepath=D+"/BodyB_v02.blend")
