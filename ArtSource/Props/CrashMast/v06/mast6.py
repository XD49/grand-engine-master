# ART-SIGN-3: the 16 m mast of ../v05 with cloth that looks torn. Only the cloth changes: the steel, the stays, the skids, the snow and the lamp are v05's.
# Export: blender -b --factory-startup -P mast6.py -- <folder> <S|X> <rise>        S = the second cloth is short, X = it is big
import sys, os, math; H8 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H8+"/../v05", H8+"/../../TornCloth/v01"]; import mast5, torn; from mast5 import *
CALL = {}
def note(s, top, foot, seed=5, far=False): CALL[seed] = (V(top), V(foot))
mast2.rag = note                                                      # the old cloths are not built any more; only their ropes are asked for
def big(A, B, turn=1.):
    def pos(u, v): a = A.lerp(B, u); L = (.70*(a.z-.7)+.4)*(1-.30*u); return a+V((-.55*u*v+.16*math.sin(5*u+4*v)*v, turn*(.60*math.sin(math.pi*min(u*1.1, 1))*math.sin(2.2*v)+.20*math.sin(10*u)*v), -L*v-.24*math.sin(math.pi*((u*3.5) % 1))*(1-v)))
    return pos
def short(A, B):
    def pos(u, v): a = A.lerp(B, .56*u); return a+V((.35*v*v, .5*math.sin(2.2*v)+.22*math.sin(9*u)*v, -6.6*(1-.35*u)*v-.18*math.sin(math.pi*((u*3) % 1))*(1-v)))
    return pos
def cloths(k, r, far=False):
    mast5.RISE = float(r); mast4.MODE = k; look5("X", False); lift = Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))) @ V((0, 0, UPM)); c = V(mast.look_b()[4](V((0, 0, 8.3))))+lift; R_ = lambda p: V((c.x-(p.y-c.y), c.y+(p.x-c.x), p.z))
    st = (1, 2) if far else (1, 1); p1 = big(*CALL[5]); q = (short if k == "S" else big)(*CALL[11]); P = [(torn.sheet("mast", p1, (-.3, 1, 0), 1.5, .5, 3, st), "Cloth_Torn_B"), (torn.sheet("mast2" if k == "S" else "mast", lambda u, v: R_(q(u, v)), (-1, -.3, 0), 1.3, .5, 7, st), "Cloth_Torn_B")]; return P
def make6(k, r, mats, cm, link, dist=False): T, li, so = mast5.make5(k, r, mats, link, dist); nm = f"Crash_Mast_B_T{k}_R{r}"; return T+[torn.cloth_obj(cloths(k, r, dist), nm+"_Cloth"+("_Far" if dist else ""), cm, link)], li, so
if __name__ == "__main__":
    import bpy; O, k, r = sys.argv[sys.argv.index("--")+1:][:3]; r = int(r); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; cm = {"Cloth_Torn_B": bpy.data.materials.new("Cloth_Torn_B")}; Lk = bpy.context.scene.collection.objects.link; nm = f"Crash_Mast_B_T{k}_R{r}"
    for d in (False, True):
        T, li, so = make6(k, r, ms, cm, Lk, d); E = []
        if not d:
            me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e); E = [c, e]
            for n, (p, m) in zip(("first", "second"), cloths(k, r)):
                for up in (0, 1.5, 3): print("CLOTH", k, r, n, "over the snow, rise %.1f m:" % (r+up), " | ".join("side ground %+d m: least %.2f" % (sd, min(q.z-(r+up)/15*q.y-sd/15*q.x for q in p[0])) for sd in (-2, 0, 2)))
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+E]; bpy.context.view_layer.objects.active = T[0]
        for o in T: o.data.calc_loop_triangles(); print("MAST", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{nm}{'_Far' if d else ''}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
