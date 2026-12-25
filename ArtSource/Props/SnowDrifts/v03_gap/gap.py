# WITHDRAWN: see reports/art/art-drift-3/ART-DRIFT-3.md. The game's gaps are not two upright walls.
# ART-DRIFT-3: a bank that lies ACROSS a closed gap and stays between its two walls (the v02 banks go 0.7 to 1.75 m into them).
#   blender -b --factory-startup -P gap.py       writes SnowGap_v03.fbx, SnowGap_v03.blend, stats.json here
# x = across the gap, 1.0 m wide: scale x to (measured gap + 0.06 m). y = along the passage, y 0 = the middle of the closed cells. z 0 = the ground. Snow climbs a little at both walls.
import bpy, math, os, json, random, sys; H = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; sys.path.insert(0, H+"/../../../Levels/CrashSite/v03_drifts"); from keep_snow import risk
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); S = bpy.data.materials.new("GroundSnow"); X = [-.5, -.28, 0, .28, .5]
def gap(name, flat, seed, hi=.8):                                       # flat: length of the level top
    r = random.Random(seed); a, b, f = 1.0, .85, flat/2; Y = [(-f-a, -.15), (-f-a*.62, .22), (-f-a*.25, .62), (-f, .78)]+([(0, .8)] if flat > .6 else [])+[(f, .78), (f+b*.3, .58), (f+b*.65, .2), (f+b, -.15)]
    if not flat: Y = Y[:3]+[(0, .8)]+Y[5:] if False else [(-a, -.15), (-a*.62, .22), (-a*.25, .62), (0, .8), (b*.3, .58), (b*.65, .2), (b, -.15)]
    vs = []; k = r.uniform(0, 6)
    for y, z in Y:
        for x in X:
            top = max(0, z)/hi; vs.append((x, y+(.10*math.sin(k+x*4)+.05*x)*(top > 0), z*(hi/.8)+(.42*x*x*top)+.02*r.uniform(-1, 1)*(top > 0)))
    n = len(X); F = []
    for j in range(len(Y)-1):
        for i in range(n-1): p, q, s, t = j*n+i, j*n+i+1, (j+1)*n+i+1, (j+1)*n+i; F += [(p, q, s), (p, s, t)] if (i < 2) == (j < len(Y)/2) else [(p, q, t), (q, s, t)]
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], F); me.polygons.foreach_set("use_smooth", [True]*len(F)); u, w = me.uv_layers.new(name="cover"), me.uv_layers.new(name="bend")
    for l in me.loops: u.data[l.index].uv = (1, 1); w.data[l.index].uv = (-.3, 0)
    me.materials.append(S); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
P = [gap("LOW_Gap_S", 0, 3), gap("LOW_Gap_M", .5, 6), gap("LOW_Gap_L", 1.25, 8)]
bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in P]; bpy.context.view_layer.objects.active = P[0]
bpy.ops.export_scene.fbx(filepath=H+"/SnowGap_v03.fbx", use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False, path_mode="STRIP")
J = {}
for o in P:
    v = [q.co for q in o.data.vertices]; sl = [math.degrees(math.acos(p.normal.z)) for p in o.data.polygons]; mid = [q.z for q in v if abs(q.x) < .01]
    J[o.name] = dict(tris=len(o.data.polygons), across=round(o.dimensions.x, 2), along=round(o.dimensions.y, 2), top_middle=round(max(mid), 2), top_at_walls=round(max(q.z for q in v), 2), steepest_deg=round(max(sl)), faces_up=min(p.normal.z for p in o.data.polygons) > 0, rock_m2=round(risk(o.data)[1], 3), rock_m2_ground_10_steeper=round(risk(o.data, 26, 36)[1], 3))
json.dump(J, open(H+"/stats.json", "w"), indent=1); print(json.dumps(J)); bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=H+"/SnowGap_v03.blend")
