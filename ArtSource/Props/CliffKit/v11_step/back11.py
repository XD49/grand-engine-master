# reads the FBX files back and saves their SOLID shapes under the rocks' own names, so check11 can test what the game will use. blender -b --factory-startup -P back11.py -- <out blend>
import bpy, bmesh, sys, os, glob; H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); BAD = 0
for p in sorted([p for p in glob.glob(H+"/fbx/*.fbx") if "_Far" not in p]):
    n = os.path.basename(p)[:-4]; b = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=p); q = {o.name: o for o in bpy.data.objects if o not in b}; BAD += sorted(q) != sorted([n, "COL_"+n]); bpy.context.view_layer.update()
    for o in q.values(): o.data.transform(o.matrix_world); o.matrix_world.identity()
    c = q["COL_"+n]; m = bmesh.new(); m.from_mesh(c.data); bmesh.ops.remove_doubles(m, verts=m.verts, dist=1e-4); op = sum(not e.is_manifold for e in m.edges); BAD += op > 0 or m.calc_volume(signed=True) <= 0; m.free(); bpy.data.objects.remove(q[n]); c.name = n
    if "Snow" in n: bpy.data.objects.remove(c)
print("BACK", "PASS, every file has the piece and one closed solid shape" if not BAD else "FAULT %d" % BAD); bpy.ops.wm.save_as_mainfile(filepath=sys.argv[-1])
