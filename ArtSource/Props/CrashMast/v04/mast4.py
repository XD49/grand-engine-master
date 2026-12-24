# ART-MAST-4: the two crossed cloths look like a tent from the corner. Same mast as ../v03 look X; only the SECOND cloth changes, its bare stay stays.
#   S = the second cloth is short: only the top third of its stay, in long strips     L = it tore off its stay and flies from the mast itself, a torn flag
# Export: blender -b --factory-startup -P mast4.py -- <folder> <S|L>
import sys, os, math, random; H5 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H5+"/../v03"]; import mast3; from mast3 import *
MODE = "X"; rag0 = mast2.rag
def sheet(s, g, gone, k, far):
    N, M = len(g)-1, len(g[0])-1
    for i in range(N):
        j = 0
        while j < M:
            j1 = j
            while far and j1 < M and not {(i, j1, 0), (i, j1, 1)} & gone: j1 += 1
            if j1 > j: P = [g[i][j1], g[i+1][j1], g[i+1][j], g[i][j]]; U = [(i*k, j1*k), (i*k+k, j1*k), (i*k+k, j*k), (i*k, j*k)]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL); j = j1; continue
            c = [g[i][j+1], g[i+1][j+1], g[i+1][j], g[i][j]]; w = [(i*k, j*k+k), (i*k+k, j*k+k), (i*k+k, j*k), (i*k, j*k)]
            for t, q in enumerate(((0, 1, 3), (1, 2, 3)) if (i+j) % 2 else ((0, 1, 2), (0, 2, 3))):
                if (i, j, t) not in gone: P, U = [c[a] for a in q], [w[a] for a in q]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL)
            j += 1
def rag(s, top, foot, seed=5, far=False):
    if seed != 11 or MODE == "X": return rag0(s, top, foot, seed, far)
    r = random.Random(4); A, B = V(top), V(foot); g = []
    if MODE == "S":
        N, M = 6, 5; E = [.95, .62, 1., .45, .78, .36, .5]
        for i in range(N+1): a = A.lerp(B, .56*i/N); L = 6.6*E[i]*(1-.35*i/N); g.append([a+V((.35*v*v+r.uniform(-.1, .1)*v, .5*math.sin(2.2*v)+.22*math.sin(9*i/N)*v, -L*v-.15*math.sin(math.pi*((i/N*2) % 1))*(1-v))) for v in [j/M for j in range(M+1)]])
        gone = {(1, 4, 0), (1, 4, 1), (1, 3, 1), (3, 3, 0), (3, 4, 0), (3, 4, 1), (4, 4, 1), (5, 3, 0), (5, 4, 0), (2, 1, 1), (3, 1, 0)}
    else:                                                           # i runs out from the mast, j runs down it
        N, M = 7, 5; E = [1., .72, .95, .60, .86, .5]
        for i in range(N+1):
            u = i/N; g.append([V((A.x+4.6*E[j]*u+.12*r.uniform(-1, 1)*u, A.y+.55*math.sin(5.5*u+.7*v)*u**.7, A.z-.35-5.2*v*(1-.30*u)-(1.5+.5*v)*u*u*1.25-.25*math.sin(3*u)*u)) for j, v in enumerate([j/M for j in range(M+1)])])
        gone = {(6, 1, 0), (6, 1, 1), (5, 1, 1), (6, 3, 0), (6, 3, 1), (5, 3, 0), (4, 3, 1), (2, 2, 0), (3, 2, 0), (3, 2, 1), (6, 4, 1), (5, 4, 1), (4, 1, 0)}
    sheet(s, g, gone, .72, False)                                  # whole in the far file too: merged, it showed (4.4 at 210 m)
mast2.rag = rag
def make4(k, mats, link, dist=False):
    global MODE; MODE = k; T, li, so = mast3.make3("X", mats, link, dist)
    for o in T: o.name = o.name.replace("_TX", "_T"+k)
    return T, li, so
if __name__ == "__main__":
    import bpy; O, k = sys.argv[sys.argv.index("--")+1:][:2]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; Lk = bpy.context.scene.collection.objects.link; nm = "Crash_Mast_B_T"+k
    for d in (False, True):
        T, li, so = make4(k, ms, Lk, d)
        if not d: me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e)
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+([] if d else [c, e])]; bpy.context.view_layer.objects.active = T[0]
        for o in T: o.data.calc_loop_triangles(); print("MAST", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{nm}{'_Far' if d else ''}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
