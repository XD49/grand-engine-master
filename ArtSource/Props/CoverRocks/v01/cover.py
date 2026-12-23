# blender -b --factory-startup -P cover.py      how much ground behind each rock is out of the Watcher's sight? Its eye looks down at 22 to 27 degrees (LD-GEN-2). Body: 0.6 m wide, 1.8 m standing, 1.1 m crouching.
import bpy, bmesh, math, os; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.open_mainfile(filepath=H+"/CoverRocks_v01.blend"); C = .1
for o in sorted(bpy.data.objects, key=lambda o: o.name):
    b = bmesh.new(); b.from_mesh(o.data); bv = BVHTree.FromBMesh(b); vs = [v.co for v in b.verts]
    for tall, w in ((1.8, "stand"), (1.1, "crouch")):
        for el in (22, 27):
            res = []
            for az in range(0, 360, 30):                               # az = the side the Watcher looks from; 0 = the windward side
                a = math.radians(az); e = math.radians(el); eye = V((math.sin(a)*math.cos(e), -math.cos(a)*math.cos(e), math.sin(e))); back = V((-math.sin(a), math.cos(a), 0)); side = V((back.y, -back.x, 0)); n = 0; ws = set(); dep = 0
                for i in range(-45, 46):
                    for j in range(0, 80):
                        p = side*i*C+back*j*C
                        if bv.find_nearest(p+V((0, 0, .5)))[3] < .3 or bv.ray_cast(p+V((0, 0, 9)), V((0, 0, -1)), 8.9)[0]: continue      # no room for a body, or on the rock
                        if all(bv.ray_cast(p+side*s+V((0, 0, z)), eye)[0] for s in (-.3, .3) for z in (.15, tall*.6)) and bv.ray_cast(p+side*.12+V((0, 0, tall)), eye)[0] and bv.ray_cast(p-side*.12+V((0, 0, tall)), eye)[0]: n += 1; ws.add(i)
                res.append((round(n*C*C, 1), round(len(ws)*C, 1)))
            print("COVER", o.name[10:], w, el, "area worst/best", min(r[0] for r in res), max(r[0] for r in res), "wide worst/best", min(r[1] for r in res), max(r[1] for r in res), "| from windward, lee, sides", res[0], res[6], res[3], res[9])
