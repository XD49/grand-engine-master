# blender -b --factory-startup -P lumps.py -- [name ...]      ART-CLIFF-REAL-2: eight lumps for a whole valley side. The rock is made by ../v01/crag.py (beds, cracks, fallen blocks), nothing in its look is changed.
# New here: every lump is made for a hill of 48 degrees, not for a gentle one. Its foot goes 4 m under the snow in front, its back runs into the hill, and it is open underneath.   Metres, Z up, looks to -Y, pivot on the hill's surface at the middle of its foot
import sys, os, math, bpy, random, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../v01"); import crag; from mathutils import Vector as V
SL = math.tan(math.radians(48)); crag.ground = lambda x, y: np.asarray(y, float)*SL+0*np.asarray(x, float)
# buttress: middle x and y of its foot (y also lifts it, the hill climbs), turned, width, height over its foot, lean back per metre, seed.   A foot at y stands y*SL up the hill
# lump: its buttresses, triangles of rock and of snow, seed of the layers
LUMPS = {
 "Wall":   ([(0, 0, 4, 11, 15, .34, 101), (-9, 1.5, -20, 8, 11.5, .38, 102), (9.5, 1.8, 26, 7, 12.5, .38, 103), (4.8, -1.6, 34, 3.6, 6, .34, 104)], 4600, 1900, 31),
 "Tower":  ([(0, 0, -8, 8, 17, .30, 111), (5.4, 1.8, 30, 5, 10.5, .36, 112), (-4.8, 1.5, -40, 4.5, 8, .40, 113)], 3000, 1200, 32),
 "Broad":  ([(-5, .4, -12, 8.5, 10, .40, 121), (4, 0, 12, 9, 12, .38, 122), (11, 2.2, 32, 5.5, 7.5, .42, 123)], 3400, 1500, 33),
 "Step":   ([(-7, .8, -16, 7, 6, .42, 131), (0, 0, 4, 8, 7.5, .42, 132), (7.5, 1, 20, 7, 5.5, .44, 133)], 2400, 1200, 34),
 "Fin":    ([(0, 0, 16, 5, 12.5, .34, 141), (-3.4, 1.6, -36, 4.6, 8.5, .40, 142)], 1700, 700, 35),
 "Corner": ([(0, 0, -34, 8, 11, .36, 151), (4.6, .6, 28, 7.5, 9, .40, 152)], 2300, 1000, 36),
 "Low":    ([(0, 0, 8, 8, 5.2, .44, 161), (5.4, 1.2, 36, 5, 4, .44, 162)], 1200, 600, 37),
 "Knob":   ([(0, 0, -14, 4.6, 5, .40, 171)], 600, 260, 38),
}
def build(n):
    bu, rock, snow, bs = LUMPS[n]; crag.BUT = [(f"b{i}", *b) for i, b in enumerate(bu)]
    # crag.blocks() keeps every buttress's foot at height 0, so a buttress standing up the hill is made longer below instead of being lifted: its foot is under the snow anyway
    r = random.Random(bs); z, L = -5.6, []
    while z < 22: L.append(z); z += r.choice((.55, .8, 1.15, 1.5, 1.9, 2.3))*r.uniform(.85, 1.15)
    crag.BEDS = L; top = max(b[4] for b in bu); w = max(abs(b[0])+b[3]/2 for b in bu); crag.VX = .12 if w < 9 else .145
    crag.LO = np.array((-w-3.5, -5.5, -5.2)); crag.HI = np.array((w+3.5, 15., top+2.6)); crag.N = np.round((crag.HI-crag.LO)/crag.VX).astype(int); G = crag.ground; only = [b[0] for b in crag.BUT]
    f, ax = crag.field(only); R = crag.mesh(crag.blur(f), "Rock_"+n, rock, lambda c: c[:, 2] > G(c[:, 0], c[:, 1])-4.)
    s = crag.blur(np.minimum.reduce([crag.shift(f, k) for k in (1, 2, 3)]), 2)+.15; at = lambda c, h: h[tuple(np.clip(np.round((c-crag.LO)/crag.VX).astype(int), 0, crag.N-1).T)]
    S = crag.mesh(s, "Rock_"+n+"_Snow", snow, lambda c: (at(c, f) > -.05) & (c[:, 2] > G(c[:, 0], c[:, 1])-1.5), 160)
    c = np.array([v.co for v in R.data.vertices]); g = c[:, 2]-G(c[:, 0], c[:, 1]); print("LUMP", n, "rock", len(R.data.polygons), "snow", len(S.data.polygons), "size", (c.max(0)-c.min(0)).round(1), "highest over its foot %.1f" % c[:, 2].max(), "over the hill %.1f" % g.max())
    for e, k in (("_Mid", .36), ("_Far", .14)):                          # the same lump with a third, and with a seventh of the triangles
        for o in (R, S): q = o.copy(); q.data = o.data.copy(); q.name = o.name+e; bpy.context.scene.collection.objects.link(q); m = q.modifiers.new("d", "DECIMATE"); m.ratio = k; m.use_collapse_triangulate = True; dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(q.evaluated_get(dg)); q.modifiers.clear(); q.data = me
    return R, S
if __name__ == "__main__":
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); A = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
    for n in A or LUMPS: build(n)
    bpy.ops.wm.save_as_mainfile(filepath=H+"/Lumps_v02.blend", compress=True)
