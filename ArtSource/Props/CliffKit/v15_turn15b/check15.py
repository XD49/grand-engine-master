# ART-CLIFF-10: v14's check14.py for both looks of the 15 degree pieces, also mixed. Reads the game files back: do they meet every neighbour, can a bare hand climb them, does rock stick out of the caps? blender -b --factory-startup -P check15.py
import sys, os, glob, math; H = os.path.dirname(os.path.abspath(__file__)); KB = H+"/../v08_game/CliffGame_v08.blend"; sys.path[:0] = [H+"/../v02"]; sys.argv += [KB]
import bpy, bmesh, numpy as np; import check2 as K; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree
ALL = dict(K.D); BAD = []; N = {}
O15 = os.environ.get("OUT15", H); TAGS = (("Out", 15), ("In", -15), ("OutB", 15), ("InB", -15))
for f in sorted(glob.glob(H+"/../v14_turn15/fbx/*.fbx")+glob.glob(O15+"/fbx/*.fbx")):
    n = os.path.basename(f)[:-4]
    if n.endswith("_Far"): continue
    bpy.ops.object.select_all(action="DESELECT"); bpy.ops.import_scene.fbx(filepath=f); q = {o.name: o for o in bpy.context.selected_objects}; BAD += [] if sorted(q) == sorted([n, "COL_"+n]) else [(n, sorted(q))]; bpy.context.view_layer.update()
    for m, o in q.items(): o.data.transform(o.matrix_world); o.matrix_world.identity(); ALL[m] = o; N[m] = o
    b = bmesh.new(); b.from_mesh(q["COL_"+n].data); bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4); op = sum(not e.is_manifold for e in b.edges); vol = b.calc_volume(signed=True); b.free(); print("SOLID", n, "open", op, "volume %.0f" % vol, "| uv sets", len(q[n].data.uv_layers), "| materials", [m.name for m in q[n].data.materials]); BAD += [(n, "solid")] if op or vol <= 0 else []
def side(o, x, a=0, row=0, snow=False):
    """the points of one side, seen in the neighbour's own frame: that neighbour stands past the crease, turned by a"""
    t = math.radians(a); M = Matrix.Rotation(-t, 4, "Z") if x > 0 else Matrix.Identity(4); P = []
    for v in o.data.vertices:
        p = M @ (v.co+V((0, row*K.math.fabs(2), 0)))
        if abs(p.x-x) < 2e-3 and (snow or (p.y-row*2 < 2.6 and p.z > -.01)): P.append((round(p.z, 3), round(p.y-row*2, 3)))
    return np.array(sorted(set(P)))
for pre in ("", "COL_"):
    for tag, a in TAGS:
        for r in range(3):
            n = f"{pre}Cliff_Steep_Turn15_{tag}_Row{r+1}"; ref = [side(ALL[pre+"Cliff_Steep_"+m], x) for m in ("A", "B", "C", "Top_A", "Top_D") for x in (-4, 4)]; w = max(np.abs(side(N[n], x, a, r)-e).max() if side(N[n], x, a, r).shape == e.shape else 9 for x in (-4, 4) for e in ref); print("SIDES", n, "worst gap to every wall %.4f m" % w); BAD += [(n, "sides", w)] if w > .003 else []
        n = f"{pre}Cliff_Snow_Cap_Turn15_{tag}"; ref = [side(ALL[pre+"Cliff_Snow_Cap_"+m], x, snow=True) for m in ("A", "D", "Plain") for x in (-4, 4)]
        if not pre: w = max(np.abs(side(N[n], x, a, 2, True)-e).max() if side(N[n], x, a, 2, True).shape == e.shape else 9 for x in (-4, 4) for e in ref); print("SIDES", n, "worst gap to every cap %.4f m" % w); BAD += [(n, "sides", w)] if w > .003 else []
dn = V((0, 0, -1)); T = lambda o: BVHTree.FromPolygons([v.co for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons])
for tag, _ in TAGS:
    A, B = T(N[f"Cliff_Steep_Turn15_{tag}_Row3"]), T(N[f"Cliff_Snow_Cap_Turn15_{tag}"]); n = up = 0; m = 0.
    for x in np.arange(-3.9, 3.8, .1):
        for y in np.arange(-2, 7, .1):
            h, bk = A.ray_cast(V((x, y, 20)), dn)[0], A.ray_cast(V((x, y-.8, 20)), dn)[0]
            if h is None or h.z < 5.6 or bk is None or bk.z < h.z-1: continue
            k = B.ray_cast(V((x, y, 20)), dn)[0]; n += 1; q = h.z-(k.z if k else -9); up += q > .02; m = max(m, min(q, 9) if q > .02 else 0)
    print("COVER", tag, "rock showing %.1f%%, highest %.2f m" % (100*up/n, m)); BAD += [(tag, "cover")] if up > .01*n else []
for pre in ("", "COL_"):                                                   # the hold test of v02, on the drawn and on the solid shapes: a run of turns between straight walls
    K.D = {k[len(pre):]: o for k, o in ALL.items() if k.startswith(pre) and (pre or not k.startswith("COL_"))}; K.BAD = 0
    for nm, seq in [(t, (t,)) for t in ("OutB", "InB")]+[(f"{p} {q}", (p, q)) for p, _ in TAGS for q, _ in TAGS if "B" in p+q]:
        L = [0, *(dict(TAGS)[t] for t in seq), 0]; name = [0, *seq, 0]; p, h, at = V((0, 0, 0)), 0., []
        for i, a in enumerate(L):
            d = V((math.cos(math.radians(h)), math.sin(math.radians(h)), 0)); c = p+d*4; at.append((c, h, a)); h += a; p = c+V((math.cos(math.radians(h)), math.sin(math.radians(h)), 0))*4
        it = []
        for i, (c, h, a) in enumerate(at):
            nv = V((-math.sin(math.radians(h)), math.cos(math.radians(h)), 0))
            for r in range(3): q = c+nv*2*r; it.append((f"Turn15_{name[i]}_Row{r+1}" if a else ("Top_" if r == 2 else "")+"ABC"[(i+r) % 3], q.x, q.y, 8*r, h))
        for i, (c, h, a) in enumerate(at):
            if a:
                for y in (h, h+a/2, h+a): K.report(f"{pre}{nm}, piece {i}, seen {y:.0f} degrees round", it, -4.2, 4.2, 24, yaw=y, org=(c.x, c.y))
    print("HOLDS", pre or "drawn", K.BAD); BAD += [("holds", pre, K.BAD)] if K.BAD else []
print("RESULT", "PASS" if not BAD else BAD)
