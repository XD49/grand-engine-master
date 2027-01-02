# SUIT COLLAR-BACK clip check: pose head turns / nod / look-up, then for every collar vertex the gap along a ray out from the neck axis
# to the outermost head-mesh / balaclava surface (negative = they poke through the collar). Prints the worst per pose and the back-half minimum gap.
# Run: blender -b <suit blend> -P collar_clip_check.py
import bpy, bmesh, math
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
ARM = bpy.data.objects["Armature"]; dg = bpy.context.evaluated_depsgraph_get()
def turn(bone, axis, deg):
    pb = ARM.pose.bones[bone]; ax = (ARM.matrix_world.to_3x3().inverted() @ V(axis)).normalized(); h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix; bpy.context.view_layer.update()
def rest():
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
def world(name):
    o = bpy.data.objects[name].evaluated_get(dg); m = o.to_mesh(); b = bmesh.new(); b.from_mesh(m); b.transform(o.matrix_world); o.to_mesh_clear(); return b
POSES = {"rest": [], "turnL+nod": [("mixamorig:Neck", (0, 0, 1), 25), ("mixamorig:Head", (0, 0, 1), 35), ("mixamorig:Head", (1, 0, 0), 15)],
         "turnR+nod": [("mixamorig:Neck", (0, 0, 1), -25), ("mixamorig:Head", (0, 0, 1), -35), ("mixamorig:Head", (1, 0, 0), 15)],
         "lookup": [("mixamorig:Neck", (1, 0, 0), -12), ("mixamorig:Head", (1, 0, 0), -30)],
         "turn60": [("mixamorig:Neck", (0, 0, 1), 25), ("mixamorig:Head", (0, 0, 1), 35)]}
for nm, ops in POSES.items():
    rest()
    for o in ops: turn(*o)
    dg.update(); hb = world("PL_UnderHead"); bb = world("PL_Balaclava_01"); sb = world("PL_UnderSuit"); sb.verts.ensure_lookup_table()
    tH, tB = BVHTree.FromBMesh(hb), BVHTree.FromBMesh(bb)
    hh = ARM.matrix_world @ ARM.pose.bones["mixamorig:Neck"].head; worst = (1, None); back = (1, None)
    for i in range(728 + 32, 840):                          # rings 3-7 (the lower rings sit on the shoulders, below the neck)
        p = sb.verts[i].co; c = V((hh.x, hh.y - .018, p.z)); d = p - c; d.z = 0; rc = d.length; d.normalize(); rn = 0
        for t in (tH, tB):
            h = t.ray_cast(c, d, .2)
            while h[0] is not None:                          # outermost hit of that object along the ray
                rn = max(rn, (h[0] - c).length); h = t.ray_cast(h[0] + d * 1e-4, d, .2)
        s = rc - rn
        if s < worst[0]: worst = (s, i)
        if (p.y > hh.y) and s < back[0]: back = (s, i)
    print("CLIP", nm, "worst signed mm", round(worst[0] * 1000, 1), "at v", worst[1], "| back-half min mm", round(back[0] * 1000, 1), "at v", back[1])
