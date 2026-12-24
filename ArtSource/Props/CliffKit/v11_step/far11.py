# ART-CLIFF-6: far twins of the step pieces and their caps, made by the same code as v10_far. blender -b --factory-startup -P far11.py
import sys, os; H11 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H11, H11+"/../v10_far"]; import far as FR; from far import *; import step as ST
FR.HF = H11; os.makedirs(H11+"/fbx", exist_ok=True); FR.OUT.clear()
for o in list(bpy.context.scene.collection.objects): bpy.data.objects.remove(o)
def read(p, ok):
    with bpy.data.libraries.load(p) as (s, d): n = [q for q in s.objects if ok(q)]; d.objects = n[:]
    return dict(zip(n, d.objects))
LEV = read(H11+"/CliffStep_level.blend", lambda n: n in ST.KIT); G = read(H11+"/CliffStepGame_v11.blend", lambda n: not n.startswith("COL_")); W0, H0 = 512, 256; AT = np.zeros((H0, W0, 3)); m = None; one = lambda x, y, z: V((x, y, z)); L = []; RM = {}
for k, (n, s) in enumerate(sorted(ST.KIT.items())):
    q = ST.LOOKS[s["look"]]; X, Y, Z = C.grid(s); fixed, lines = edgekeys(X, Y, Z, "top" in s, (q["c"]-q["w"], q["c"], q["c"]+q["w"]), crest=.05 if s["look"] == "Nose" else .16); vp, fs, err = fit(X, Y, Z, fixed, lines, max(N1, len(fixed)+10)); flat = [V((X[p], Y[p], Z[p])) for p in vp]; fs = front(fs, flat)
    cx, cy = (k % 4)*TW, (k//4)*TH; tu = lambda x, z: ((cx+2+(x+4)/8*(TW-4))/W0, (cy+2+(z-Z0)/(Z1-Z0)*(TH-4))/H0); uv = [tu(p.x, p.z) for p in flat]; i = len(flat); yb = float(Y[:, 0].max())+.15; flat += [V((-4, yb, -.9)), V((4, yb, -.9)), V((4, yb, .8)), V((-4, yb, .8))]; uv += [tu(-4, 0), tu(4, 0), tu(4, .8), tu(-4, .8)]; fs += [(i, i+1, i+2), (i, i+2, i+3)]
    xs, tz = X[:, 0], Z[:, -1]; AT[cy:cy+TH, cx:cx+TW] = bake(catch([(LEV[n], (0, 0, 0))]), one, -4-8*2/(TW-4), 4+8*2/(TW-4), lambda x: float(wave(x)), lambda x: float(np.interp(x, xs, tz)), Z0-(Z1-Z0)*2/(TH-4), Z1+(Z1-Z0)*2/(TH-4), TW, TH)
    for t, d in (("Up", 1), ("Down", -1)):
        up = lambda x: float(ST.lift(x, s["look"], d)); nm = f"Cliff_Step_{s['look']}_{t}{s['row']+1}"; L.append(mesh(nm+"_Far", [V((p.x, p.y, p.z+up(p.x))) for p in flat], fs, uv)); print("FAR", nm, "tris", len(fs), "worst error %.2f m" % err)
        if s["row"] == 2: RM[s["look"], t] = [(float(X[p]), float(Y[p]), float(Z[p])+up(float(X[p]))) for p in sorted(p for p in fixed if p[1] == X.shape[1]-1)]
png = H11+"/CliffStepFar_512x256.png"; save(AT, png); m = material("CliffStepFar", png); [o.data.materials.append(m) for o in L]
for (look, t), rim in RM.items():
    d = 1 if t == "Up" else -1; n = f"Cliff_Snow_Cap_Step_{look}_{t}"; T = catch([(G[n], (0, 0, 0)), (G[f"Cliff_Step_{look}_{t}3"], (0, 0, 0))]); vs, bd, fs = [], [], []; ye = np.interp
    for x, y, z in rim:
        top, low = rimline(T, one, min(max(x, -3.98), 3.98), z); line = float(np.interp(x, (rim[0][0], rim[-1][0]), (rim[0][1], rim[-1][1]))); vs += [V((x, y-.15, min(low, z-.05))), V((x, y-.05, max(top, z+.10))), V((x, max(y, line)+5.6, 7.67+float(ST.lift(x, look, d, ST.wide(look, 5.6)))))]; bd += [.25, -.1, 0]
    for i in range(len(rim)-1):
        for j in range(2): a, c = i*3+j, i*3+j+3; fs += [(a, c, c+1), (a, c+1, a+1)]
    o = mesh(n+"_Far", vs, fs, [(1, 1)]*len(vs)); u = o.data.uv_layers.new(name="bend"); [u.data[l.index].__setattr__("uv", (bd[l.vertex_index], 0)) for l in o.data.loops]; o.data.uv_layers[0].name = "cover"; o.data.polygons.foreach_set("use_smooth", [True]*len(fs)); o.data.materials.append(bpy.data.materials["Snow_GroundShader"]); print("FAR", n, "tris", len(fs)); L.append(o)
for o in L: bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f"{H11}/fbx/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
[bpy.data.objects.remove(o) for o in list(LEV.values())+list(G.values())+list(NEAR.values())]; bpy.ops.wm.save_as_mainfile(filepath=H11+"/CliffStepFar_v11.blend")
