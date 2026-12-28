# ART-SIGN-2: the small finds again. wing = lies low, no longer a fin. chute = as in v01. camp = half buried on the wind side (the wind comes from +Y), snow over his boots. Each has a far version: ONE mesh, props included.
# Export: blender -b --factory-startup -P signs2.py -- <folder>
import sys, os, math, random; HJ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HJ+"/../v01"]; import signs; from signs import *; from mathutils.bvhtree import BVHTree
SINK = {"CF_Crewman_Slumped": .13, "CF_KitBag": .12, "CF_AmmoCase_Open": .10, "FIRE": .11}
def s_wing2():
    """5.6 m of wing, its root under the snow, its torn tip 2 m up; the flap lies flat beside it"""
    s, w = Shape(), Shape(); wing(s, (-2.3, 0, -.15), 5.6, 1.7, 1.0, 66, math.radians(12), seed=7)
    Q = Matrix.Rotation(math.radians(-20), 3, "Z"); slab(s, [V((-.6, -2.0, 0))+Q @ V(p) for p in ((0, 0, .10), (1.7, .1, .20), (1.6, .62, .26), (.1, .55, -.10))], .05)
    g = []; r = random.Random(3)                                     # the snow: a long tail on the wind side, thin in the lee
    for i in range(13):
        x = -4.6+i*.62
        for y in (-2.0, -1.1, -.45, .15, .8, 1.7, 2.9): e = math.exp(-((x+1.7)/1.7)**2); yy = (y-.15); h = .62*e*(math.exp(-(yy/1.25)**2) if yy > 0 else math.exp(-(yy/.7)**2)); edge = i in (0, 12) or y in (-2.0, 2.9); g.append(V((x+r.uniform(-.1, .1), y+.2*(x+2.3)*(abs(y) < 1)+r.uniform(-.1, .1), -.35 if edge else h-.05+r.uniform(0, .03))))
    grid(w, g, 13, 7); return s, w, [("CF_KitBag", (.55, -.75), .5)], dict(tall=2.2)
def grid(w, g, n, m):
    for i in range(n-1):
        for j in range(m-1): w.face([g[i*m+j], g[(i+1)*m+j], g[(i+1)*m+j+1], g[i*m+j+1]], [(0, 0)]*4, SN)
def yc(x): return .42+(x+1.55)/1.57*.44 if x < .02 else .86-(x-.02)/1.4*.24          # where the sheet stands
def s_camp2():
    s, _, props, f = s_camp(); w = Shape(); r = random.Random(6); X = (-4.9, -3.9, -3.1, -2.45, -1.85, -1.3, -.6, .1, .8, 1.35, 1.9, 2.6, 3.4, 4.4); D = (-2.9, -2.1, -1.4, -.8, -.35, .0, .30, .75, 1.3, 2.3, 3.5, 4.8); g = []
    for x in X:
        end = math.exp(-(max(0, abs(x+.25)-.9)/1.35)**2); top = (1.32-.17*x)*end
        for d in D:
            if d > 0: h = top*math.exp(-(max(0, d-.45)/1.75)**2)
            else: h = .17*math.exp(-((d+.2)/1.5)**2)+.42*math.exp(-((x-1.25)/.5)**2-(d/.75)**2)+.50*math.exp(-((abs(x)-1.95)/.45)**2-(d/.8)**2)
            edge = x in (X[0], X[-1]) or d in (D[0], D[-1]); g.append(V((x+(0 if abs(d) < .3 else r.uniform(-.09, .09)), yc(max(-1.6, min(1.45, x)))+d, -.40 if edge else h-.03+r.uniform(-.02, .03))))
    grid(w, g, 14, 12); return s, w, props, f
SIGN2 = dict(wing=s_wing2, chute=s_chute, camp=s_camp2); NAME2 = dict(wing="Sign_Wing2", chute="Sign_Chute", camp="Sign_Camp2")
def rest2(w, props):
    T = BVHTree.FromPolygons(w.v, w.F); up = lambda x, y: max(0, (T.ray_cast(V((x, y, 5)), V((0, 0, -1)))[0] or V((0, 0, 0))).z); return [(n, (*p, up(*p)-SINK.get(n, .03)), t) for n, p, t in props]
def build(k):
    s, w, props, f = SIGN2[k](); return s, w, (rest(w, props) if k == "chute" else rest2(w, props)), f
def make2_(k, mats, link): s, w, props, f = build(k); return [obj(s, NAME2[k], mats, link), smooth(obj(w, NAME2[k]+"_Snow", mats, link))], props, f
KEEP = {"CF_Crewman_Slumped": 110, "CF_KitBag": 36, "CF_AmmoCase_Open": 30}
def far2(k, src, mats, link):
    """one mesh: the find's own shape without its small bars, the props cut down and painted with the find's own pictures"""
    import bpy; s, w, props, f = build(k); o = Shape(); o.warp = lambda p: p
    for q, u, m in zip(s.F, s.uv, s.mi):
        P = [V(s.v[i]) for i in q]; L = max((a-b).length for a in P for b in P); A = sum(((P[i]-P[0]).cross(P[i+1]-P[0])).length/2 for i in range(1, len(P)-1))
        if m == TR and A < .02 and L < .4: continue                  # end caps and thicknesses
        o.face(P, u, m)
    for n, p, t in props:
        if n == "FIRE":
            old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=HJ+"/../../../Buildings/Campfire/d0_256_A/CampfireA_d0_256.fbx"); new = [q for q in bpy.data.objects if q not in old]; bpy.context.view_layer.update()
            for c in new:                                            # the game's own campfire, its logs cut down, as dark as the cloth
                if c.type != "MESH" or "Ember" in c.name: continue
                c.data.calc_loop_triangles(); d = c.modifiers.new("d", "DECIMATE"); d.ratio = min(1, 70/len(c.data.loop_triangles)); bpy.context.view_layer.update(); e = c.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); W = Matrix.Translation(p) @ c.matrix_world
                for g in e.polygons: P = [W @ e.vertices[i].co for i in g.vertices]; o.face(P, [(q.x+q.y+3, q.z) for q in P], CL)
            for c in new: bpy.data.objects.remove(c)
            continue
        c = src[n].copy(); c.data = src[n].data.copy(); bpy.context.scene.collection.objects.link(c); c.data.calc_loop_triangles(); d = c.modifiers.new("d", "DECIMATE"); d.ratio = min(1, KEEP[n]/len(c.data.loop_triangles)); bpy.context.view_layer.update(); e = c.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); Q = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z")
        for g in e.polygons: P = [Q @ e.vertices[i].co for i in g.vertices]; o.face(P, [(q.x+q.y+3, q.z) for q in P], PL)
        bpy.data.objects.remove(c)
    return [obj(o, NAME2[k]+"_Far", mats, link), smooth(obj(w, NAME2[k]+"_Snow", mats, link))]
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow", "Bark_Frosted")]; Lk = bpy.context.scene.collection.objects.link
    with bpy.data.libraries.load(HJ+"/../../CrashField/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = list(KEEP)
    src = {o.name: o for o in b.objects}
    def out(T, n):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("SIGN", n, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    def col(s, n, ok): me = bpy.data.meshes.new("COL"); me.from_pydata(s.v, [], [q for q, m in zip(s.F, s.mi) if ok(m)]); c = bpy.data.objects.new(n, me); Lk(c); return c
    for k in SIGN2:
        if k != "chute":
            T, props, f = make2_(k, ms, Lk); s = build(k)[0]; E = [col(s, "COL_"+NAME2[k], lambda m: m != CL)]
            if k == "camp": E.append(col(s, "COL_"+NAME2[k]+"_Cloth", lambda m: m == CL))
            for i, (n, p, t) in enumerate(props): e = bpy.data.objects.new(f"PLACE_{NAME2[k]}_{i}_{n}", None); e.location = p; e.rotation_euler.z = t; Lk(e); E.append(e)
            out(T+E, NAME2[k])
        F = far2(k, src, ms, Lk); bpy.data.objects.remove(F.pop()); out(F, NAME2[k]+"_Far")
    for n, o in src.items(): o.data.calc_loop_triangles(); print("PROP", n, len(o.data.loop_triangles))
