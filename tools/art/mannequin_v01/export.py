import bpy, os, sys, json
from mathutils import Vector
H=os.path.dirname(os.path.abspath(__file__)); OUT=sys.argv[sys.argv.index("--")+1]
bpy.ops.wm.open_mainfile(filepath=os.path.join(H,"manq_v01.blend"))
arm=bpy.data.objects["Armature"]; body=bpy.data.objects["Body_Mannequin"]
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
for o in bpy.context.selected_objects: o.select_set(False)
arm.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,"Mannequin_v01.blend"), copy=True)
fbx=os.path.join(OUT,"Mannequin_v01.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", add_leaf_bones=False,
    bake_anim=False, path_mode="STRIP", mesh_smooth_type="FACE", use_armature_deform_only=False)
# round trip: compare bones with A2b
def bones(p):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=p)
    a=[o for o in bpy.data.objects if o.type=="ARMATURE"][0]; m=[o for o in bpy.data.objects if o.type=="MESH"]
    return {b.name:(a.matrix_world@b.head_local, b.parent.name if b.parent else None) for b in a.data.bones}, [(o.name,len(o.data.vertices),len(o.data.polygons),len(o.vertex_groups),[round(x,3) for x in o.dimensions]) for o in m]
A,_=bones("D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A2b/BodyA2b.fbx")
B,mm=bones(fbx)
d=max((A[n][0]-B[n][0]).length for n in A if n in B)
print("ROUNDTRIP bones", len(A), len(B), "same names", set(A)==set(B), "same parents", all(A[n][1]==B[n][1] for n in A if n in B), "max head delta m", round(d,6), "mesh", mm)
