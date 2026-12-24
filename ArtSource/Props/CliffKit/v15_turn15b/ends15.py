# ART-CLIFF-10: sides of the second 15 degree look: drawn, solid and far walls, and the caps near, solid and far. blender -b --factory-startup -P ends15.py
import bpy, os, math, numpy as np; from mathutils import Matrix, Vector as V; H = os.path.dirname(os.path.abspath(__file__)); D = {}; BAD = []
def rd(d, n):
    p = f"{H}/{d}/{n}.fbx"
    if not os.path.exists(p): print("MISSING", p); return
    bpy.ops.object.select_all(action="DESELECT"); bpy.ops.import_scene.fbx(filepath=p); bpy.context.view_layer.update()
    for o in bpy.context.selected_objects: k = o.name.split(".")[0]; o.data.transform(o.matrix_world); o.matrix_world.identity(); D[k] = o
def line(k, x, a=0, r=0):
    """the front line of one side: for each height the point furthest out"""
    M = Matrix.Rotation(-math.radians(a), 4, "Z") if x > 0 else Matrix.Identity(4); P = {}
    for v in D[k].data.vertices:
        p = M @ (v.co+V((0, 2*r, 0)))
        if abs(p.x-x) < 3e-3: z = round(p.z, 2); P[z] = min(P.get(z, 99), p.y-2*r)
    z = sorted(P); return np.array(z), np.array([P[q] for q in z])
def gap(a, b): z = np.linspace(.3, 7.0, 135); return float(np.abs(np.interp(z, *a)-np.interp(z, *b)).max()) if len(a[0]) > 1 and len(b[0]) > 1 else 9
rows = [f"{t}_Row{r+1}" for t in ("Turn15_OutB", "Turn15_InB") for r in range(3)]; new = lambda n: "Turn15" in n
rd("../v08_game/fbx", "Cliff_Steep_A"); rd("../v10_far/fbx", "Cliff_Steep_A_Far")
for n in rows: rd("fbx" if new(n) else "../v08_game/fbx", "Cliff_Steep_"+n); rd("fbx" if new(n) else "../v10_far/fbx", "Cliff_Steep_"+n+"_Far")
for n in rows:
    a = (15 if new(n) else 45)*(1 if "Out" in n else -1); r = int(n[-1])-1
    for pre, suf, lab in (("", "", "drawn"), ("COL_", "", "solid"), ("", "_Far", "far")):
        k, ref = pre+"Cliff_Steep_"+n+suf, pre+"Cliff_Steep_A"+suf
        if k in D and ref in D: w = [gap(line(k, x, a, r), line(ref, x)) for x in (-4, 4)]; print("END", n, lab, "left %.3f right %.3f" % tuple(w)); BAD += [(n, lab)] if max(w) > .005 else []
for m in "ABCDE": rd("../v08_game/fbx", "Cliff_Snow_Cap_"+m); rd("../v10_far/fbx", f"Cliff_Snow_Cap_{m}_Far")
def edge(k, x, a=0):
    M = Matrix.Rotation(-math.radians(a), 4, "Z") if x > 0 else Matrix.Identity(4); return np.array(sorted((round(p.y-4, 3), round(p.z, 3)) for p in (M @ (v.co+V((0, 4, 0))) for v in D[k].data.vertices) if abs(p.x-x) < 3e-3))
def off(p, q):
    """how far the points of one side are from the other side's line"""
    if len(p) < 2 or len(q) < 2: return 9.
    a, b = q[:-1], q[1:]; e = b-a; t = np.clip(((p[:, None]-a)*e).sum(2)/np.maximum((e*e).sum(1), 1e-9), 0, 1); return float(np.hypot(*(p[:, None]-a-t[..., None]*e).transpose(2, 0, 1)).min(1).max())
for t, a in (("OutB", 15), ("InB", -15)):
    n = "Cliff_Snow_Cap_Turn15_"+t; rd("fbx", n); rd("fbx", n+"_Far")
    for pre, suf, lab in (("", "", "drawn"), ("COL_", "", "solid"), ("", "_Far", "far")): w = max(off(edge(pre+n+suf, x, a), edge(f"{pre}Cliff_Snow_Cap_{m}{suf}", y)) for m in "ABCDE" for x in (-4, 4) for y in (-4, 4)); print("CAP", t, lab, "worst %.3f" % w); BAD += [(n, lab, w)] if w > (.05 if suf else .005) else []
print("RESULT", "PASS" if not BAD else BAD)
