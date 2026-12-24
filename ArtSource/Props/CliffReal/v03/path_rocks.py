# blender -b --factory-startup -P path_rocks.py      three rocks with a level foot, for the uphill side of a path. The rock is made by ../v01/crag.py like all the others.
# The eight lumps of v02 were made to run down into a steep hill: where such a hill is seen from the side their feet end in points. These stand on the flat of the path: in front of y = 0 the ground is level, behind it the hill climbs 48 degrees.
# Writes PathRocks.blend and rims_path.json.   Metres, Z up, looks to -Y, pivot on the path at the middle of the foot
import sys, os, math, bpy, random, json, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../v01"); import crag
SL = math.tan(math.radians(48)); crag.ground = lambda x, y: np.maximum(np.asarray(y, float)-.6, 0)*SL+0*np.asarray(x, float)
ROCKS = {"PathLong": ([(0, .1, 3, 9, 4.6, .16, 201), (-5.4, .5, -12, 5, 3.4, .20, 202), (5.6, .5, 14, 5, 3.8, .20, 203)], 2200, 800, 41), "PathTall": ([(0, .1, -5, 6, 6.4, .20, 211), (3.6, .5, 14, 4, 4., .22, 212)], 1500, 550, 42), "PathLow": ([(0, .1, 6, 5, 2.7, .16, 221), (-3, .4, -14, 3.4, 1.9, .2, 222)], 800, 320, 43)}
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); O = {}
for n, (bu, rock, snow, bs) in ROCKS.items():
    crag.BUT = [(f"b{i}", *b) for i, b in enumerate(bu)]; r = random.Random(bs); z, L = -5.6, []
    while z < 14: L.append(z); z += r.choice((.55, .8, 1.15, 1.5))*r.uniform(.85, 1.15)
    crag.BEDS = L; w = max(abs(b[0])+b[3]/2 for b in bu); crag.VX = .10; crag.LO = np.array((-w-2.5, -3.5, -5.)); crag.HI = np.array((w+2.5, 11., max(b[4] for b in bu)+2.4)); crag.N = np.round((crag.HI-crag.LO)/crag.VX).astype(int); G = crag.ground
    f, ax = crag.field([b[0] for b in crag.BUT]); R = crag.mesh(crag.blur(f), "Rock_"+n, rock, lambda c: c[:, 2] > G(c[:, 0], c[:, 1])-3.6)
    s = crag.blur(np.minimum.reduce([crag.shift(f, k) for k in (1, 2, 3)]), 2)+.15; at = lambda c, h: h[tuple(np.clip(np.round((c-crag.LO)/crag.VX).astype(int), 0, crag.N-1).T)]
    S = crag.mesh(s, "Rock_"+n+"_Snow", snow, lambda c: (at(c, f) > -.05) & (c[:, 2] > G(c[:, 0], c[:, 1])-1.5), 160)
    for e, k in (("_Mid", .36), ("_Far", .14)):
        for o in (R, S): q = o.copy(); q.data = o.data.copy(); q.name = o.name+e; bpy.context.scene.collection.objects.link(q); m = q.modifiers.new("d", "DECIMATE"); m.ratio = k; m.use_collapse_triangulate = True; me = bpy.data.meshes.new_from_object(q.evaluated_get(bpy.context.evaluated_depsgraph_get())); q.modifiers.clear(); q.data = me
    c = np.array([v.co for v in R.data.vertices]); E = {}
    for p in R.data.polygons:
        for e in p.edge_keys: E[e] = E.get(e, 0)+1
    i = sorted({q for e, k in E.items() if k == 1 for q in e}); rim = c[i]; up = c[c[:, 2] > G(c[:, 0], c[:, 1])+.1]; rim = rim[rim[:, 2] < G(rim[:, 0], rim[:, 1])-1.]; T = lambda e: len(bpy.data.objects["Rock_"+n+e].data.polygons)+len(bpy.data.objects["Rock_"+n+"_Snow"+e].data.polygons)
    O[n] = dict(rim=rim[::3].round(2).tolist(), plan=sorted({(round(x), round(y)) for x, y, _ in up}), w=float(np.ptp(up[:, 0])), tris=T(""), tris_mid=T("_Mid"), tris_far=T("_Far")); print("PATHROCK", n, "tris", T(""), "size", np.ptp(up, 0).round(1), "front y %.2f" % up[:, 1].min(), "lowest rim %.1f to %.1f" % (rim[:, 2].min(), rim[:, 2].max()))
json.dump(O, open(H+"/rims_path.json", "w")); bpy.ops.wm.save_as_mainfile(filepath=H+"/PathRocks.blend", compress=True)
