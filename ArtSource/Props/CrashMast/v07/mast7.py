# ART-MAST-6: the mast's foot on ground that slopes right under it. ../v06 with one change: the foot's snow runs out 2 m further and 1.15 m down, so its edge does not stand in the air when the hill is not exactly the file's own. The foot's snow is solid (COL_..._Snow). Also the level file (rise 0) with the new cloth.
# Export: blender -b --factory-startup -P mast7.py -- <folder> <S|X> <0|3|6>
import sys, os; H7_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H7_+"/../v06"]; import mast6; from mast6 import *; import mast5, bmesh
def rim(o, out=2.0, down=1.15):
    b = bmesh.new(); b.from_mesh(o.data); E = [e for e in b.edges if e.is_boundary and min(e.verts[0].co.xy.length, e.verts[1].co.xy.length) > 2]; r = bmesh.ops.extrude_edge_only(b, edges=E)
    for v in r["geom"]:
        if isinstance(v, bmesh.types.BMVert): v.co = (v.co.x*(1+out/v.co.xy.length), v.co.y*(1+out/v.co.xy.length), v.co.z-down)
    b.to_mesh(o.data); b.free(); return o
def foot7(T): [rim(o) for o in T if "Snow" in o.name]; return T
def make7(k, r, mats, cm, link, dist=False): T, li, so = make6(k, r, mats, cm, link, dist); return foot7(T), li, so
if __name__ == "__main__":
    import bpy; O, k, r = sys.argv[sys.argv.index("--")+1:][:3]; r = int(r); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; cm = {"Cloth_Torn_B": bpy.data.materials.new("Cloth_Torn_B")}; Lk = bpy.context.scene.collection.objects.link; nm = f"Crash_Mast_B_T{k}_R{r}"
    for d in (False, True):
        T, li, so = make7(k, r, ms, cm, Lk, d); E = []
        if not d:
            me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e); w_ = next(o for o in T if "Snow" in o.name); cs = bpy.data.objects.new("COL_"+nm+"_Snow", w_.data.copy()); cs.data.materials.clear(); Lk(cs); E = [c, e, cs]
            for n, (p, m) in zip(("first", "second"), cloths(k, r)):
                for up in (0, 1.5, 3): print("CLOTH", k, r, n, "over the snow, rise %.1f m:" % (r+up), " | ".join("side ground %+d m: least %.2f" % (sd, min(q.z-(r+up)/15*q.y-sd/15*q.x for q in p[0])) for sd in (-2, 0, 2)))
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+E]; bpy.context.view_layer.objects.active = T[0]
        for o in T: o.data.calc_loop_triangles(); print("MAST", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{nm}{'_Far' if d else ''}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
