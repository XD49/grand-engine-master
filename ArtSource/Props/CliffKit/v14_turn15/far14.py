# ART-CLIFF-7: far twins of the 15 degree pieces, by the code of v10_far, on the far kit's own picture. blender -b --factory-startup -P far14.py
import sys, os; H14 = os.path.dirname(os.path.abspath(__file__)); OUT14 = os.environ.get("OUT15", H14); BL14 = os.environ.get("BL15", H14+"/CliffTurn15_v14"); sys.argv = sys.argv[:1]; sys.path[:0] = [H14, H14+"/../v10_far"]; os.environ["OUTF"] = OUT14+"/fbx"
import turn14 as TN, bpy
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
import far as FR; from far import *
with bpy.data.libraries.load(BL14+".blend") as (s, d): n = [q for q in s.objects if not q.startswith("COL_")]; d.objects = n[:]
G = dict(zip(n, d.objects)); rocks = sorted(n for n in NEAR if "Snow" not in n and "Cone" not in n); png = HF+"/CliffFar_1024x512.png"; m = material("CliffFar", png); L = []      # the same order as far.main, so the same place in the picture
for tag, (a, looks) in TN.LOOKS.items():
    for row, src in enumerate(looks):
        src = "Cliff_"+src; s = dict(ALL[src], bend=("corner", a)); k = rocks.index(src); f = bend(s, row); X, Y, Z = C.grid(s); fixed, lines = edgekeys(X, Y, Z, "top" in s, (0,)); vp, fs, err = fit(X, Y, Z, fixed, lines, max(N1, len(fixed)+8)); flat = [V((X[p], Y[p], Z[p])) for p in vp]; fs = front(fs, flat)
        cx, cy = (k % 8)*TW, (k//8)*TH; tu = lambda x, z: ((cx+2+(x+4)/8*(TW-4))/1024, (cy+2+(z-Z0)/(Z1-Z0)*(TH-4))/512); vs = [f(*p) for p in flat]; uv = [tu(p.x, p.z) for p in flat]; i = len(vs); yb = float(Y[:, 0].max())+.15
        for x in (-4, 0, 4): vs += [f(x, yb, -.9), f(x, yb, .8)]; uv += [tu(x, 0), tu(x, .8)]
        fs += [(i, i+2, i+3), (i, i+3, i+1), (i+2, i+4, i+5), (i+2, i+5, i+3)]; nm = f"Cliff_Steep_Turn15_{tag}_Row{row+1}"; o = mesh(nm+"_Far", vs, fs, uv); o.data.materials.append(m); L.append(o); print("FAR", nm, "tris", len(fs), "worst error %.2f m" % err)
    rim = [(float(X[p]), float(Y[p]), float(Z[p])) for p in sorted(q for q in fixed if q[1] == X.shape[1]-1)]; n = f"Cliff_Snow_Cap_Turn15_{tag}"; T = catch([(G[n], (0, 0, 0)), (G[nm], (0, 0, 0))]); vs, bd, fs = [], [], []
    for x, y, z in rim: top, low = rimline(T, f, min(max(x, -3.98), 3.98), z); vs += [f(x, y-.15, min(low, z-.05)), f(x, y-.05, max(top, z+.10)), f(x, y+5.6, 7.67)]; bd += [.25, -.1, 0]
    for i in range(len(rim)-1):
        for j in range(2): p, q = i*3+j, i*3+j+3; fs += [(p, q, q+1), (p, q+1, p+1)]
    o = mesh(n+"_Far", vs, fs, [(1, 1)]*len(vs)); u = o.data.uv_layers.new(name="bend"); [u.data[l.index].__setattr__("uv", (bd[l.vertex_index], 0)) for l in o.data.loops]; o.data.uv_layers[0].name = "cover"; o.data.polygons.foreach_set("use_smooth", [True]*len(fs)); o.data.materials.append(bpy.data.materials["Snow_GroundShader"]); L.append(o); print("FAR", n, "tris", len(fs))
for o in L: bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f"{OUT14}/fbx/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
[bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o not in L]; bpy.ops.wm.save_as_mainfile(filepath=BL14.replace("Turn15", "Turn15Far")+".blend")
