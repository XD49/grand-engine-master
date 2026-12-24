# blender -b Crag_v01.blend -P export.py      fbx/: the whole crag and the four loose lumps, each rock with its snow. The rock itself is the collision (static mesh collider)
import bpy, os
H = os.path.dirname(os.path.abspath(__file__)); os.makedirs(H+"/fbx", exist_ok=True)
for n in ("Crag_A", "Crag_P1", "Crag_P2", "Crag_P3", "Crag_P4"):
    bpy.ops.object.select_all(action="DESELECT"); [bpy.data.objects[n+e].select_set(True) for e in ("", "_Snow")]
    bpy.ops.export_scene.fbx(filepath=f"{H}/fbx/{n}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_ALL", bake_anim=False); print("OUT", n, [sum(len(p.vertices)-2 for p in bpy.data.objects[n+e].data.polygons) for e in ("", "_Snow")], [round(q, 1) for q in bpy.data.objects[n].dimensions])
