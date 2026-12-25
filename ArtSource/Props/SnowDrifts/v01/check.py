# blender -b --factory-startup -P check.py       reads the FBX files back: do joints meet (place and shading), how steep, any face the game's shader could turn to rock
import bpy, os, sys, math, json, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../../../Levels/CrashSite/v03_drifts"); sys.dont_write_bytecode = True; from keep_snow import risk
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); [bpy.ops.import_scene.fbx(filepath=H+"/"+f) for f in ("SnowDrifts_v01.fbx", "SnowInside_v01.fbx")]; O = {o.name: o for o in bpy.data.objects if o.type == "MESH"}
def data(o, tilt=(0, 0)):                                              # corners that share place AND uv stay one corner, as after an import in Unity
    M = np.array(o.matrix_world); v = np.array([q.co for q in o.data.vertices])@M[:3, :3].T+M[:3, 3]; v[:, 2] += v[:, 0]*tilt[0]+v[:, 1]*tilt[1]; return v, np.array([list(p.vertices) for p in o.data.polygons])
def normals(v, f, how):
    n = np.zeros_like(v); e = np.cross(v[f[:, 1]]-v[f[:, 0]], v[f[:, 2]]-v[f[:, 0]]); u = e/np.linalg.norm(e, axis=1)[:, None]
    for k in range(3):
        a, b = v[f[:, (k+1) % 3]]-v[f[:, k]], v[f[:, (k+2) % 3]]-v[f[:, k]]; w = np.arccos(np.clip((a*b).sum(1)/np.linalg.norm(a, axis=1)/np.linalg.norm(b, axis=1), -1, 1))[:, None]; np.add.at(n, f[:, k], u*w if how == "angle" else e)
    return n/np.linalg.norm(n, axis=1)[:, None]
R = {}
for n, o in O.items():
    v, f = data(o); e = np.cross(v[f[:, 1]]-v[f[:, 0]], v[f[:, 2]]-v[f[:, 0]]); ar = np.linalg.norm(e, axis=1); sl = np.degrees(np.arccos(np.clip(np.abs(e[:, 2])/ar, -1, 1))); c = v[f].mean(1); wind = (np.sign(e[:, 1]) < 0) & (np.abs(e[:, 1]) > 0)
    back = np.abs(v[f][:, :, 1]).max(1) < 1e-4; lee = ~wind & ~back; edge = max(np.linalg.norm(v[f[:, i]]-v[f[:, (i+1) % 3]], axis=1).max() for i in range(3)); R[n] = dict(tris=len(f), longest_edge=round(float(edge), 2), flat_back=round(float(v[:, 1].max()), 4))
    if n.startswith("DRIFT"):
        mid = np.abs(c[:, 0]) < .2*np.ptp(v[:, 0]); R[n].update(windward_deg_middle=round(float(np.average(sl[wind & mid], weights=ar[wind & mid]))), windward_deg_steepest=round(float(sl[wind].max())), lee_deg_middle=round(float(np.average(sl[lee & mid], weights=ar[lee & mid]))) if (lee & mid).any() else None, rock_m2=round(risk(o.data)[1], 3), rock_m2_ground_10_steeper=round(risk(o.data, 26, 36)[1], 3), facing_out=bool((e[wind][:, 2] > 0).all() and (e[back][:, 1] > 0).all()))
    print(n, R[n])
J = {"right": ["DRIFT_S_Join", "DRIFT_M_Join", "DRIFT_L_Join", "DRIFT_End_Left"], "left": ["DRIFT_S_Join", "DRIFT_M_Join", "DRIFT_L_Join", "DRIFT_End_Right"]}; W = [0, 0]
for how in ("angle", "area"):
    for tilt in ((0, 0), (.18, .18)):
        E = {}
        for s, L in J.items():
            for n in L:
                v, f = data(O[n], tilt); N = normals(v, f, how); x = v[:, 0]; end = x.max() if s == "right" else x.min(); i = np.where(np.abs(x-end) < 1e-4)[0]; p = v[i].copy(); p[:, 2] -= end*tilt[0]; E[s, n] = (p, N[i])
        for a in J["right"]:
            for b in J["left"]:
                (p, m), (q, k) = E["right", a], E["left", b]
                if len(p) != len(q): print("JOINT corners differ", a, b, len(p), len(q)); continue
                gap = np.abs(p[:, 1:]-q[:, 1:]).max(); ang = np.degrees(np.arccos(np.clip((m*k).sum(1), -1, 1))).max(); W = [max(W[0], gap), max(W[1], ang)]
R["joints, all 16 pairs"] = dict(worst_gap_mm=round(float(W[0])*1000, 3), worst_shading_step_deg=round(float(W[1]), 2)); print("JOINTS", R["joints, all 16 pairs"]); json.dump(R, open(H+"/check.json", "w"), indent=1)
