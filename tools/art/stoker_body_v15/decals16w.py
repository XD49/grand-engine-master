# SLIM-1: world spots of the removed nuts/pins (decals16.json, part-local) at the bake pose (frame 1) of the slim rig -> decals16w.json for grade16.py
# usage: blender -b <slim rig.blend> --python decals16w.py -- <decals16.json> <decals16w.json>
import bpy, sys, json
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; D = json.load(open(A[0])); bpy.context.scene.frame_set(1)
for d in D:
    M = bpy.data.objects[d["part"]].matrix_world
    d["c_world"] = [round(v, 5) for v in M @ Vector(d["c"])]; d["ax_world"] = [round(v, 4) for v in (M.to_3x3() @ Vector(d["ax"])).normalized()]
json.dump(D, open(A[1], "w"), indent=1); print("DECALS", len(D))
