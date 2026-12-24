# ART-CLIFF-9: what changed between two builds of the kit, and are the 45 degree corners' solid shapes right now? blender -b --factory-startup -P corner9.py -- <old fbx folder> <new fbx folder>
import bpy, bmesh, glob, os, sys, math, numpy as np; from mathutils import Matrix, Vector as V; from mathutils.bvhtree import BVHTree; O, N = sys.argv[-2:]; BAD = []
def rd(f):
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=f); bpy.context.view_layer.update(); D = {}
    for o in bpy.context.selected_objects: m = o.data; m.transform(o.matrix_world); D[o.name.split(".")[0]] = (np.array([v.co[:] for v in m.vertices]), [tuple(p.vertices) for p in m.polygons], [np.array([c.uv[:] for c in u.data]) for u in m.uv_layers], [q.name.split(".")[0] for q in m.materials])
    return D
same = lambda a, b: a[0].shape == b[0].shape and a[1] == b[1] and np.abs(a[0]-b[0]).max() < 1e-4 and len(a[2]) == len(b[2]) and all(np.abs(p-q).max() < 1e-4 for p, q in zip(a[2], b[2])) and a[3] == b[3]
def side(d, x, a, r):
    t = -math.radians(a) if x > 0 else 0; c, s = math.cos(t), math.sin(t); P = d[0]+[0, 2*r, 0]; X, Y = P[:, 0]*c-P[:, 1]*s, P[:, 0]*s+P[:, 1]*c; m = (np.abs(X-x) < 3e-3) & (Y-2*r < 2.6) & (P[:, 2] > -.01); return np.array(sorted({(round(float(z), 3), round(float(y-2*r), 3)) for y, z in zip(Y[m], P[m, 2])}))
A = rd(N+"/Cliff_Steep_A.fbx"); chg = []
for f in sorted(glob.glob(O+"/*.fbx")):
    n = os.path.basename(f)[:-4]; o, w = rd(f), rd(f"{N}/{n}.fbx"); d = [k for k in o if not same(o[k], w.get(k, o[k]))]; chg += d; BAD += [] if sorted(o) == sorted(w) else [(n, "names")]
    if n[:-1] in ("Cliff_Steep_In_Row", "Cliff_Steep_Out_Row"):
        a, r = (45 if "Out" in n else -45), int(n[-1])-1
        for lab, q in (("old", o), ("new", w)):
            c = q["COL_"+n]; g = []
            for x in (-4, 4): p, e = side(c, x, a, r), side(A["COL_Cliff_Steep_A"], x, 0, 0); g.append(float(np.abs(p-e).max()) if p.shape == e.shape else 9.)
            b = bmesh.new(); vs = [b.verts.new(v) for v in c[0]]; [b.faces.new([vs[i] for i in p]) for p in c[1]]; bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4); op = sum(not e.is_manifold for e in b.edges); vol = b.calc_volume(signed=True); b.free()
            T = BVHTree.FromPolygons([V(v) for v in c[0]], c[1]); dr = q[n]; far = max(T.find_nearest(V(v))[3] for v in dr[0]); print(f"{n} {lab}: left {g[0]:.3f} right {g[1]:.3f} (9 = other points), open edges {op}, volume {vol:.0f}, triangles {len(c[1])}, drawn rock at most {far:.2f} m from it")
            if lab == "new" and (max(g) > .003 or op or vol <= 0): BAD.append((n, g, op))
print("CHANGED", chg); print("RESULT", "PASS" if not BAD else BAD)
