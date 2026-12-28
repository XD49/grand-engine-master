# Raider4: turn each lower leg into a spike that ends on the ground, and remove the foot part.
# The lower leg keeps a custom property "tip" (its local point that touches the ground) for the leg solver.
import bpy, bmesh, sys
from mathutils import Vector
out = sys.argv[sys.argv.index("--")+1]
D = bpy.data.objects
for tag in ("FL","FR","BL","BR"):
    l, f = D[f"Leg_{tag}_Lower"], D[f"Leg_{tag}_Foot"]
    K, A = l.matrix_world.translation.copy(), f.matrix_world.translation.copy()
    T = K + (A-K)*(K.z/(K.z-A.z)); tipL = l.matrix_world.inverted() @ T
    bm = bmesh.new(); bm.from_mesh(l.data)
    zmin = min((l.matrix_world @ v.co).z for v in bm.verts)
    low = [v for v in bm.verts if (l.matrix_world @ v.co).z < zmin + 0.05]
    for v in low: v.co = tipL
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    bm.to_mesh(l.data); bm.free(); l["tip"] = list(tipL)
    print("SPIKE", tag, "moved", len(low), "tip world", [round(a,3) for a in T], "len", round((T-K).length,3))
    bpy.data.objects.remove(f)
bpy.ops.wm.save_as_mainfile(filepath=out)
