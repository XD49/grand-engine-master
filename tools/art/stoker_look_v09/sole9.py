# MOB-LOOK-6b: sole outline of foot_L + toes_L (bottom faces, ground contact) in foot-local mm; JSON + numbers for the PNG
import bpy, sys, json
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1]; OB = bpy.data.objects; bpy.context.scene.frame_set(1)
f = OB["foot_L"]; Fi = f.matrix_world.inverted(); polys = []
for n in ("foot_L", "toes_L"):
    o = OB[n]; M = o.matrix_world; N3 = M.to_3x3().inverted().transposed()
    for p in o.data.polygons:
        nz = (N3 @ p.normal).normalized().z; ws = [M @ o.data.vertices[v].co for v in p.vertices]
        if nz < -0.9 and max(w.z for w in ws) < 0.004:
            polys.append({"part": n, "pts_mm": [[round((Fi @ w).x * 1000, 1), round((Fi @ w).y * 1000, 1)] for w in ws]})
toe = OB["toes_L"]["pivot_world"]; tp = Fi @ Vector(toe)
json.dump({"frame": "foot_L local: origin = roll pin (on the ankle axis, 30 mm above ground), +X = robot left, -Y = forward; mm",
           "toe_pin_mm": [round(tp.x * 1000, 1), round(tp.y * 1000, 1)], "ground_below_origin_mm": round(OB["foot_L"].matrix_world.translation.z * 1000, 1),
           "contact_polys": polys, "right_foot": "mirror X"}, open(OUT + "/sole_v09.json", "w"), indent=1)
print("SOLE", len(polys))
