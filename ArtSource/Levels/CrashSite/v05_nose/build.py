# ART-NOSE-2: v04 (the snow wedge ends short of the nose's right wall) plus one change to the steel: the end of the right wall is torn back on a slant.
#   blender -b --factory-startup -P build.py       runs ../v03_drifts/drifts.py with both changes; writes CrashSite_v05.fbx, CrashDrifts_col.fbx (same as v04's), CrashSite_v05.blend here
# Why: the wall's end leaned back with the hull, his foot landed on it, and Unity then takes every slope for a wall, so he stood still. A slanting end hangs over instead: nothing there to land on.
# The profile must only ever go back towards the snow (each s bigger than the next one up): a step the other way is a ledge he lands on again.
import os, sys; H = os.path.dirname(os.path.abspath(__file__)); D3 = os.path.join(H, "..", "v03_drifts"); sys.path.insert(0, D3); sys.dont_write_bytecode = True
s = open(os.path.join(D3, "drifts.py"), encoding="utf8").read()
def r(a, b): global s; assert s.count(a) == 1, a; s = s.replace(a, b)
r("side, H=1.55, sill=.42):", "side, H=1.55, sill=.42, low=(-3.3, -1.9)):"); r("float(sm(-3.3, -1.9, t))", "float(sm(*low, t))")
r('mouth("BERM_Wedge_Nose_Open", "HULL_Nose", 0, -1, 1)', 'mouth("BERM_Wedge_Nose_Open", "HULL_Nose", 0, -1, 1, low=(-.8, .5))')
TEAR = [(-1., 1.78), (.12, 1.62), (.5, 1.5), (.72, 1.25), (1.25, 1.14), (1.5, .9), (2.15, .78), (2.4, .52), (3.05, .42), (3.3, .2), (4.2, .02)]   # (height, how far the wall's end goes back)
def tear():
    o = D["HULL_Nose"]; bpy.context.view_layer.update(); W = o.matrix_world.copy(); b = bmesh.new(); b.from_mesh(o.data); b.transform(W); open0 = {e for e in b.edges if len(e.link_faces) < 2}; n0 = len(open0)
    E0 = V((24.07, 29.58, 0)); dw = V((.19, .98, 0)).normalized(); rw = V((dw.y, -dw.x, 0)); up = V((0, 0, 1))
    def cut(co, no, F): bmesh.ops.bisect_plane(b, geom=list({e for f in F for e in f.edges} | {v for f in F for v in f.verts})+F, plane_co=co, plane_no=no, dist=1e-4)
    near = lambda: [f for f in b.faces if max((v.co-E0).dot(rw) for v in f.verts) > -.45 and min((v.co-E0).dot(dw) for v in f.verts) < 1.9]
    cut(E0-rw*.45, rw, near())
    for z, _ in TEAR[1:]: cut(V((0, 0, z)), up, near())
    kill = []
    for (z0, a), (z1, c) in zip(TEAR, TEAR[1:]):
        band = lambda: [f for f in near() if z0-1e-3 < f.calc_center_median().z < z1+1e-3 and f.calc_center_median().dot(rw) > E0.dot(rw)-.45]
        p = E0+dw*a+up*z0; no = (up*(z1-z0)+dw*(c-a)).cross(rw).normalized(); no = no if no.dot(dw) > 0 else -no; cut(p, no, band()); kill += [f for f in band() if (f.calc_center_median()-p).dot(no) < -1e-4]
    kill = list(set(kill)); bmesh.ops.delete(b, geom=kill, context="FACES"); bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4); E = [e for e in b.edges if len(e.link_faces) == 1 and min((v.co-E0).dot(dw) for v in e.verts) < 2 and min((v.co-E0).dot(rw) for v in e.verts) > -.5]
    new = bmesh.ops.holes_fill(b, edges=E, sides=0)["faces"]; bmesh.ops.triangulate(b, faces=[f for f in b.faces if len(f.verts) > 4]); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update()
    print("TEAR open edges before %d, after %d; faces off %d, caps %d, faces %d" % (n0, sum(len(e.link_faces) == 1 for e in b.edges), len(kill), len(new), len(b.faces)))
    b.transform(W.inverted()); b.to_mesh(o.data); b.free(); o.data.update()
r("def export(objs, f):", "tear()\ndef export(objs, f):")
r('"CrashSite_v03.fbx"', '"CrashSite_v05.fbx"'); r('H+"/CrashSite_v03.blend"', 'H+"/CrashSite_v05.blend"')
import types; g = {"__file__": os.path.abspath(__file__), "__name__": "v05", "TEAR": TEAR}; g["tear"] = types.FunctionType(tear.__code__, g)      # tear() sees what drifts.py loads
exec(compile(s, "drifts.py", "exec"), g)
