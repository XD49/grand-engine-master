import bpy,sys,glob,os,mathutils
for f in sorted(glob.glob(sys.argv[-1]+"/*.fbx")):
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=f); o=bpy.context.selected_objects[0]; me=o.data; me.calc_loop_triangles(); vol=sum(mathutils.Vector(me.vertices[t.vertices[0]].co).dot(mathutils.Vector(me.vertices[t.vertices[1]].co).cross(me.vertices[t.vertices[2]].co)) for t in me.loop_triangles)/6
    print("BACK",os.path.basename(f),len(bpy.context.selected_objects),len(me.loop_triangles),[round(v,2) for v in o.dimensions],"mats",[m.name for m in me.materials],"vol %.1f"%vol,"scale",tuple(o.scale))
