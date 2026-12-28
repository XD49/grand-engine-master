# blender -b --factory-startup -P chk_up.py      do all triangles of the exported snow, seen and solid, look up? the game draws and stands on one side only
import bpy, glob, os; from mathutils import Vector as V
for f in sorted(glob.glob(os.path.dirname(os.path.abspath(__file__))+"/fbx/*_Snow_*.fbx")):
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=f)
    for o in bpy.context.scene.objects:
        if o.type != "MESH": continue
        me = o.data; me.transform(o.matrix_world); me.calc_loop_triangles(); n = []
        for t in me.loop_triangles: a, b, c = [me.vertices[i].co for i in t.vertices]; k = (b-a).cross(c-a); n.append((k.normalized().z, k.length/2))
        d = [q for q in n if q[0] < -.001]; print("UP", o.name, "triangles", len(n), "| down", len(d), "area %.3f m2" % sum(q[1] for q in d), "| upright (within 1 degree)", sum(abs(q[0]) < .017 for q in n), "| four-sided faces", sum(len(p.vertices) > 3 for p in me.polygons))
