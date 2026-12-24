# ART-MAST-5: the 16 m mast on ground that rises behind it. Same mast; the back stay is tied higher and 15 m back, the foot gets two level skids on props, the snow at the foot follows the slope.
#   RISE = how much higher the ground is 15 m behind the mast (0, 3, 6). A file fits its own rise and more: a steeper hill only buries the stay's end sooner. It does not fit less: the end would hang in the air.
# Export: blender -b --factory-startup -P mast5.py -- <folder> <S|X> <rise>
import sys, os, inspect; H7 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H7+"/../v04"]; import mast4; from mast4 import *
RISE = 0.; BACK = 15.; rise = lambda y: RISE/BACK*y
src = inspect.getsource(mast3.look3); old = "a = a-V((0, 0, .7)); g = g-V((0, 0, .0));"; assert src.count(old) == 1
def tie(a, g, c):
    if not RISE: return a-V((0, 0, .7)), g
    a = a-V((0, 0, .7)); e = V((BACK-c.y+c.x, -.8, RISE)); return a, e+(e-a).normalized()*2.2
mast3.tie = tie; exec(compile(src.replace(old, "a, g = tie(a, g, c);"), "look3_rise", "exec"), mast3.__dict__); look3x = mast3.look3
def look5(k, dist=False):
    s, li, n, boxes, w = look3x(k, dist)
    if not RISE: return s, li, n, boxes, w
    o = Shape(); o.warp = lambda p: p
    for f, u, m in list(zip(s.F, s.uv, s.mi))[:n]: o.face([V(s.v[i]) for i in f], u, m)
    q = RISE/6
    for x in (-1.45, 1.45):                                          # the skids: level, dug in behind, propped in front
        o.beam((x, -2.3, -.06), (x*.98, 2.0, -.02), .22, v0=.01)
        if q > .4: o.beam((x, -2.05, -.1), (x*1.04, -2.25, -2.1*q-.5), .17, v0=.03, ends=False); o.beam((x, -1.0, -.15), (x*1.02, -2.15, -1.05*q-.35), .10, v0=.03, ends=False)
    o.beam((-1.75, -2.0, .1), (1.75, -2.0, .13), .17, v0=.03); n2 = len(o.F)
    for f, u, m in list(zip(s.F, s.uv, s.mi))[n:]: o.face([V(s.v[i])+V((0, 0, rise(s.v[i][1]))) for i in f], u, m)
    return o, li, n2, boxes, w
mast3.look3 = look5
def make5(k, r, mats, link, dist=False):
    global RISE; RISE = float(r); T, li, so = mast4.make4(k, mats, link, dist)
    for o in T: o.name = o.name.replace("_T"+k, f"_T{k}_R{r}") if r else o.name
    return T, li, so
if __name__ == "__main__":
    import bpy; O, k, r = sys.argv[sys.argv.index("--")+1:][:3]; r = int(r); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; Lk = bpy.context.scene.collection.objects.link; nm = f"Crash_Mast_B_T{k}_R{r}"
    for d in (False, True):
        T, li, so = make5(k, r, ms, Lk, d)
        if not d:
            me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e); print("LIGHT", [round(q, 2) for q in li])
            cl = next(i for i, m in enumerate(T[0].data.materials) if "Tarp" in m.name); P = {v for p in T[0].data.polygons if p.material_index == cl for v in p.vertices}; P = [T[0].data.vertices[i].co for i in P]
            for up in (0, 1.5, 3): print("CLOTH over the snow, rise %.1f m:" % (r+up), " | ".join("side ground %+d m: least %.2f" % (sd, min(p.z-(r+up)/15*p.y-sd/15*p.x for p in P)) for sd in (-2, 0, 2)))
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+([] if d else [c, e])]; bpy.context.view_layer.objects.active = T[0]
        for o in T: o.data.calc_loop_triangles(); print("MAST", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{nm}{'_Far' if d else ''}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
