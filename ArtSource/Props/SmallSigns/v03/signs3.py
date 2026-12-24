# ART-SIGN-3: the camp's windbreak and the chute with cloth that looks torn. Everything but the cloth is ../v01 and ../v02 as it was.
# Export: blender -b --factory-startup -P signs3.py -- <folder>
import sys, os, inspect, math; HL = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HL+"/../v02", HL+"/../v01", HL+"/../../TornCloth/v01"]; import signs, signs2, torn; from signs2 import *
def pos_camp(u, v):
    a, b, c = V((-1.55, .42, 2.15)), V((1.42, .62, 1.75)), V((.02, .86, 1.98)); k = u*2; q = a.lerp(c, k) if k < 1 else c.lerp(b, k-1); free = min(1, 6*u, 6*(1-u)); x = q.x
    q = q-V((0, .05, .06+((.10 if .25 < u < .5 else .065)*abs(math.sin(4*math.pi*u))**.8+.07*math.sin(math.pi*(k % 1)))*(1-v)**1.5)); load = math.exp(-(max(0, abs(x+.25)-.7)/.7)**2)          # it sags between its ties, and the snow behind it pushes its lower half in; the soldier's back pushes it out again
    return q+V((.015*math.sin(9*u+5*v), free*(-.03-.07*load*math.exp(-((v-.66)/.27)**2)+.035*math.sin(17*u+2*v)*min(1, 3*v)+.13*math.exp(-((x+.36)/.34)**2)*min(1, max(0, (v-.42)/.3))), -(q.z+.05)*v))
HANG = [V((-.62, -.10, 3.02)), V((-.05, -.16, 3.95)), V((.55, -.14, 3.78)), V((1.08, -.12, 4.08))]
def pos_chute(u, v):
    w = min(u, .9999)*3; k = int(w); t = w-k; a = HANG[k].lerp(HANG[k+1], t)-V((0, 0, .36*math.sin(math.pi*t)*(1-.4*v)))
    return a+V((.95*v*v+(u-.5)*.75*v, -.55*math.sin(1.9*v)+(.17*math.sin(9*u+2)+.05*math.sin(23*u))*v**.7, -2.95*v*(1-.12*v)))
ARG = dict(camp=dict(k="camp", pos=pos_camp, out=(.10, -1, 0), blow=.55, curl=.16, seed=4), chute=dict(k="chute", pos=pos_chute, out=(.55, -.8, 0), blow=.60, curl=.22, seed=6)); FAR = dict(camp=(3, 3), chute=(2, 2))
torn.sheet(**ARG["chute"]); src = inspect.getsource(signs.s_chute); old = "s.beam(g[i][M], W(*k)"; assert src.count(old) == 1
exec(src.replace(old, "s.beam(TIP_(i), W(*k)").replace("def s_chute", "def s_chute3"), signs.__dict__); signs.TIP_ = lambda i: torn.TIP["chute", {1: 1, 3: 2, 5: 3, 7: 4}[i]]
def bare(f):                                                          # the find without its old cloth; the soldier sits 16 cm further out, so his back is not through the new one
    def g():
        s, w, p, d = f(); p = [(n, (q[0], q[1]-.16), t) if n == "CF_Crewman_Slumped" else (n, q, t) for n, q, t in p]; o = Shape(); o.warp = lambda q: q; [o.face([V(s.v[i]) for i in q], u, m) for q, u, m in zip(s.F, s.uv, s.mi) if m != CL]; return o, w, p, d
    return g
signs2.SIGN2 = dict(chute=bare(signs.s_chute3), camp=bare(signs2.s_camp2)); signs2.NAME2 = NAME3 = dict(chute="Sign_Chute3", camp="Sign_Camp3")
build2 = signs2.build
def deep(k):                                                          # the snow's outer edge goes 1.05 m deeper and about 1.5 m further out, so it stays under the ground on slopes up to 12 degrees
    s, w, p, f = build2(k); c = sum((V(q) for q in w.v), V((0, 0, 0)))/len(w.v); w.v = [V((c.x+(q[0]-c.x)*1.35, c.y+(q[1]-c.y)*1.35, q[2]-1.05)) if q[2] < -.3 else q for q in w.v]; return s, w, p, f
signs2.build = deep
def cloth3(k, mats, link, far=False): return torn.cloth_obj([(torn.sheet(**ARG[k], step=FAR[k] if far else (1, 1)), "Cloth_Torn_A")], NAME3[k]+"_Cloth"+("_Far" if far else ""), mats, link)
def near3(k, mats, cm, link): T, p, f = signs2.make2_(k, mats, link); return T+[cloth3(k, cm, link)], p, f
def far3(k, src, mats, cm, link): return signs2.far2(k, src, mats, link)+[cloth3(k, cm, link, True)]
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow", "Bark_Frosted")]; cm = {"Cloth_Torn_A": bpy.data.materials.new("Cloth_Torn_A")}; Lk = bpy.context.scene.collection.objects.link
    with bpy.data.libraries.load(HL+"/../../CrashField/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = list(KEEP)
    src = {o.name: o for o in b.objects}
    def out(T, n):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("SIGN", n, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    def col(v, F, n): me = bpy.data.meshes.new("COL"); me.from_pydata(v, [], F); c = bpy.data.objects.new(n, me); Lk(c); return c
    for k, n in NAME3.items():
        T, props, f = near3(k, ms, cm, Lk); s = signs2.build(k)[0]; v, F, _ = torn.sheet(**ARG[k], step=(3, 3), solid=True); E = [col(s.v, s.F, "COL_"+n), col(v, F+[q[::-1] for q in F], "COL_"+n+"_Cloth"), col(signs2.build(k)[1].v, signs2.build(k)[1].F, "COL_"+n+"_Snow")]          # the heap is solid too: he walks over it
        for i, (m, p, t) in enumerate(props): e = bpy.data.objects.new(f"PLACE_{n}_{i}_{m}", None); e.location = p; e.rotation_euler.z = t; Lk(e); E.append(e)
        out(T+E, n); F = far3(k, src, ms, cm, Lk); bpy.data.objects.remove(F.pop(1)); out(F, n+"_Far")
    signs2.SIGN2["wing"], signs2.NAME2["wing"] = s_wing2, "Sign_Wing3"; T, props, f = signs2.make2_("wing", ms, Lk); q = signs2.build("wing"); E = [col(q[0].v, q[0].F, "COL_Sign_Wing3"), col(q[1].v, q[1].F, "COL_Sign_Wing3_Snow")]          # v02's wing, only its snow is solid now
    for i, (m, p, t) in enumerate(props): e = bpy.data.objects.new(f"PLACE_Sign_Wing3_{i}_{m}", None); e.location = p; e.rotation_euler.z = t; Lk(e); E.append(e)
    out(T+E, "Sign_Wing3")
