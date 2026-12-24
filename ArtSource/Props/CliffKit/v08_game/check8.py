# reads the game FBX files back and tests their SOLID shapes. blender -b --factory-startup -P check8.py -- <out blend>
# Writes a blend with the solids under the rocks' own names (the cap of a hand way joined to its top piece), so check2, check5 and check6 can run on what the game will really use.
import bpy, bmesh, sys, os, glob, numpy as np; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree
H = os.path.dirname(os.path.abspath(__file__)); BAD = []; R = {}; sys.path.insert(0, H+"/../../../Levels/CrashSite/v03_drifts"); from keep_snow import risk; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
for f in sorted(glob.glob(os.environ.get("OUTF", H+"/fbx")+"/*.fbx")):
    n = os.path.basename(f)[:-4]; bpy.ops.object.select_all(action="DESELECT"); bpy.ops.import_scene.fbx(filepath=f); q = {o.name: o for o in bpy.context.selected_objects}
    if sorted(q) != sorted([n, "COL_"+n]): BAD.append((n, sorted(q))); continue
    for o in q.values(): bpy.context.view_layer.update(); o.data.transform(o.matrix_world); o.matrix_world.identity()
    o, c = q[n], q["COL_"+n]; R[n] = (o, c); snow = "Snow" in n; b = bmesh.new(); b.from_mesh(c.data); bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4); op = sum(not e.is_manifold for e in b.edges); vol = b.calc_volume(signed=True); b.free()
    if op and "Cone" not in n: BAD.append((n, "solid open", op))
    if vol <= 0 and "Cone" not in n: BAD.append((n, "solid inside out", vol))
    if len(o.data.materials) != 1 or len(o.data.uv_layers) != (2 if snow else 1): BAD.append((n, "materials, uv", len(o.data.materials), len(o.data.uv_layers)))
    e = max((o.data.vertices[k.vertices[0]].co-o.data.vertices[k.vertices[1]].co).length for k in o.data.edges)
    if snow and e > 1.95: BAD.append((n, "edge", round(e, 2)))
    if snow and any((l.uv-V((1, 1))).length > 1e-4 for l in o.data.uv_layers[0].data): BAD.append((n, "uv 0"))
Q = {n: risk(o.data, 5, 15)[1] if "Skirt" in n else risk(o.data, 30, 40)[1] for n, (o, c) in R.items() if "Snow" in n}; w = max(Q.values()); print("ROCK RISK on snow, worst piece %.2f m2" % w); BAD += [("rock risk", w)] if w > .02 else []
E = {}                                                                     # do the caps meet?
for n, (o, c) in R.items():
    if "_Cap_" in n and "_In" not in n and "_Out" not in n:
        for s, x in (("L", -4), ("R", 4)):
            if n.endswith("End_"+s): continue
            E[n+s] = np.array(sorted((round(v.co.y, 3), round(v.co.z, 3)) for v in o.data.vertices if abs(v.co.x-x) < 1e-3))
a = next(iter(E.values())); w = max(np.abs(e-a).max() if e.shape == a.shape else 9 for e in E.values()); print("CAP ENDS", len(E), "worst gap %.3f m" % w); BAD += [("cap ends", w)] if w > .005 else []
E = {}                                                                     # do the solid rocks meet, side to side?
for n, (o, c) in R.items():
    if any(k in n for k in ("Snow", "Cone", "_Out", "_In")): continue
    for s, x in (("L", -4), ("R", 4)):
        if not n.endswith("End_"+s): E[n+s] = np.array(sorted({(round(v.co.z, 3), round(v.co.y, 3)) for v in c.data.vertices if abs(v.co.x-x) < 1e-3 and v.co.y < 2.6 and v.co.z > -.01}))
a = next(iter(E.values())); w = max(np.abs(e-a).max() if e.shape == a.shape else 9 for e in E.values()); print("ROCK ENDS", len(E), "worst gap %.3f m" % w, {k: e.shape for k, e in E.items() if e.shape != a.shape}); BAD += [("rock ends", w)] if w > .005 else []
PAIR = {**{f"Cliff_Steep_Top_{k}": f"Cliff_Snow_Cap_{k}" for k in ("A", "B", "C", "D", "E", "End_L", "End_R")}, "Cliff_Hand_A3": "Cliff_Snow_Cap_Hand_A", "Cliff_Hand_B3": "Cliff_Snow_Cap_Hand_B", "Cliff_Steep_Ledge_2": "Cliff_Snow_Cap_Plain", "Cliff_Steep_Ledge_4": "Cliff_Snow_Cap_Plain", "Cliff_Steep_Out_Row3": "Cliff_Snow_Cap_Out", "Cliff_Steep_In_Row3": "Cliff_Snow_Cap_In"}
T = lambda o: BVHTree.FromPolygons([v.co for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons])
for r, c in PAIR.items():                                                  # does bare rock stick out of the cap behind its first hand's width?
    A, B = T(R[r][0]), T(R[c][0]); n = up = 0; m = 0.; bb = [v.co for v in R[r][0].data.vertices]; x0, x1 = min(p.x for p in bb), max(p.x for p in bb); y1 = max(p.y for p in bb)
    for x in np.arange(x0+.05, x1, .1):
        for y in np.arange(0, y1, .1):
            h = A.ray_cast(V((x, y, 20)), V((0, 0, -1)))[0]
            if h is None or h.z < 5.6: continue
            k = B.ray_cast(V((x, y, 20)), V((0, 0, -1)))[0]; back = A.ray_cast(V((x, y-.8, 20)), V((0, 0, -1)))[0]
            if back is None or back.z < h.z-1.0: continue                    # the first 0.8 m behind the edge may show
            n += 1; d = h.z-(k.z if k else -9)
            if d > .02: up += 1; m = max(m, min(d, 9))
    print("COVER", r, "rock showing %.1f%%, highest %.2f m" % (100*up/max(n, 1), m)); BAD += [(r, "rock through the cap", up, m)] if up > .01*n else []
D = bpy.data.objects
for n, (o, c) in R.items():
    if "Hand_A3" in n or "Hand_B3" in n: b = bmesh.new(); b.from_mesh(c.data); b.from_mesh(R[PAIR[n]][1].data); b.to_mesh(c.data); b.free()
    o.name = "DRAWN_"+n; c.name = n
for o in [o for o in D if o.name.startswith("DRAWN_")]: D.remove(o)

with bpy.data.libraries.load(H+"/../v02/CliffSteep_v02.blend") as (s, d): d.objects = [n for n in s.objects if "Shelf" in n]
for o in d.objects: bpy.context.scene.collection.objects.link(o)          # only check2 and the control of check5 ask for them
print("READ BACK", len(R), "files"); print("RESULT", "PASS" if not BAD else BAD); sys.argv[-1].endswith(".blend") and bpy.ops.wm.save_as_mainfile(filepath=sys.argv[-1])          # only with an output name: without one this would overwrite the script
