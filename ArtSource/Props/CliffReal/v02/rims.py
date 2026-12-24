# blender -b --factory-startup -P rims.py      writes rims.json: each lump's open lower edge, the ground it covers seen from above, its width and triangles
import bpy, os, json, math, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); O = {}
with bpy.data.libraries.load(H+"/Lumps_v02.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_")]
D = {o.name: o for o in b.objects}; SL = math.tan(math.radians(48))
for n in D:
    if n.count("_") != 1: continue
    c = np.array([v.co for v in D[n].data.vertices]); E = {}
    for p in D[n].data.polygons:
        for e in p.edge_keys: E[e] = E.get(e, 0)+1
    i = sorted({q for e, k in E.items() if k == 1 for q in e}); up = c[c[:, 2]-c[:, 1]*SL > .1]; plan = sorted({(round(x*1.0), round(y*1.0)) for x, y, _ in up}); rim = c[i]; rim = rim[rim[:, 2]-rim[:, 1]*SL < -1.]; t = lambda s: len(D[n+s].data.polygons)+len(D[n+"_Snow"+s].data.polygons)
    O[n[5:]] = dict(rim=rim[::3].round(2).tolist(), plan=plan, w=float(np.ptp(up[:, 0])), tris=t(""), tris_mid=t("_Mid"), tris_far=t("_Far")); print("RIM", n, len(rim), "highest rim over its hill %.1f" % (c[i][:, 2]-c[i][:, 1]*SL).max(), "plan", len(plan), "w %.1f" % O[n[5:]]["w"])
json.dump(O, open(H+"/rims.json", "w"))
