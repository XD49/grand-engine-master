# blender -b --factory-startup -P export.py -- <name ...>     one FBX for each piece with its own skin: v01's steel, solids and points, one UV (the skin, as UV0), one material
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HV, HV+"/../v01"]; import bpy, skin, pieces; from pieces import *; from mathutils import Vector as V; HV = os.path.dirname(os.path.abspath(__file__))
def drawn(name, mat, link):
    """v01's mesh face for face; only the picture's place is new"""
    s, _ = pieces.make(name); v, F = list(s.v), list(s.F); k, _ = skin.build(name); pieces._C.clear(); assert F == k.F, name; me = bpy.data.meshes.new(name); me.from_pydata([tuple(p) for p in v], [], F); me.materials.append(mat); u = me.uv_layers.new(name="skin"); u.data.foreach_set("uv", [c for f in k.auv for p in f for c in p]); o = bpy.data.objects.new(name, me); link(o); return o
if __name__ == "__main__":
    O = HV+"/fbx"; os.makedirs(O, exist_ok=True); bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link
    for n in sys.argv[sys.argv.index("--")+1:]:
        [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; m = "Hull_Skin_"+(n[7:] if n in HULLS else "Small"); o = drawn(n, bpy.data.materials.get(m) or bpy.data.materials.new(m), L); c, parts = solid(n, L); _, info = make(n); E = [o, c]
        for k in ("fire", "stand"):
            if k in info: e = bpy.data.objects.new("PLACE_"+k.capitalize(), None); e.empty_display_size = .3; e.location = (info[k][0]-info["cx"], info[k][1], DECK+LIFT); L(e); E.append(e)
        for q in (o, c): q.data.transform(MV(0, 0, lift(n))); q.data.update()
        for k, p in slide(n).items(): e = bpy.data.objects.new("PLACE_"+k, None); e.empty_display_size = .3; e.location = p; L(e); E.append(e)
        bpy.ops.object.select_all(action="DESELECT"); [q.select_set(True) for q in E]
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False, colors_type="LINEAR")
        # read both files back and compare: same objects, same places, same triangles
        def back(f): [bpy.data.objects.remove(q) for q in list(bpy.data.objects)]; bpy.ops.import_scene.fbx(filepath=f); bpy.context.view_layer.update(); return {q.name.split(".")[0]: ([tuple(round(x, 3) for x in q.matrix_world @ v.co) for v in q.data.vertices] if q.type == "MESH" else tuple(round(x, 3) for x in q.matrix_world.translation), [tuple(p.vertices) for p in q.data.polygons] if q.type == "MESH" else 0) for q in bpy.data.objects}
        a, b = back(f"{HV}/../v01/fbx/{n}.fbx"), back(f"{O}/{n}.fbx"); me = bpy.data.objects[n].data; print("PIECE", n, "same as v01:", a == b, sorted(b), "tris", tris(me), "uv layers", [u.name for u in me.uv_layers], "materials", [q.name for q in me.materials])
