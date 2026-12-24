# blender -b --factory-startup -P check_drifts.py      reads the two FBX files back and checks them against the old site
import sys, bpy, bmesh, os, math; from mathutils import Vector as V; from mathutils.bvhtree import BVHTree as T
H = os.path.dirname(os.path.abspath(__file__)); S = []; sys.path.insert(0, H); from keep_snow import risk; RISK = {}
for f in ("/../v02b_faces/CrashSite_v02.fbx", "/CrashSite_v03.fbx", "/CrashDrifts_col.fbx"):
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=H+f); d = {}
    for o in bpy.data.objects:
        d[o.name] = dict(m=o.matrix_world.copy(), v=[o.matrix_world @ v.co for v in o.data.vertices] if o.type == "MESH" else [], f=[tuple(p.vertices) for p in o.data.polygons] if o.type == "MESH" else [], uv=[[tuple(l.uv) for l in u.data] for u in o.data.uv_layers] if o.type == "MESH" else [])
        if o.type == "MESH" and o.name.startswith("BERM_") and len(o.data.uv_layers) == 2: RISK[o.name] = [round(risk(o.data, a, a+10)[1], 2) for a in (36, 30)]
        if o.type == "MESH": b = bmesh.new(); b.from_mesh(o.data); d[o.name]["open"] = sum(not e.is_manifold for e in b.edges); d[o.name]["vol"] = b.calc_volume(signed=True)*o.matrix_world.determinant(); b.free()
    S.append(d)
A, B, C = S; new = sorted(set(B)-set(A)); print("GONE", sorted(set(A)-set(B)), "NEW", new); bad = [n for n in A if n in B and not n.startswith("BERM_") and (len(A[n]["v"]) != len(B[n]["v"]) or max([(p-q).length for p, q in zip(A[n]["v"], B[n]["v"])]+[(A[n]["m"].translation-B[n]["m"].translation).length]) > 1e-3)]; print("CHANGED other parts", bad)
up = lambda t, x, y: (lambda h: h[0].z if h[0] else None)(t.ray_cast(V((x, y, 9)), V((0, 0, -1)))); tot = [0, 0]; TR = {}
for n in sorted(B):
    if not n.startswith("BERM_"): continue
    b, c = B[n], C["COL_"+n]; t, k = T.FromPolygons(b["v"], b["f"]), T.FromPolygons(c["v"], c["f"]); TR[n] = t; e = max((b["v"][i]-b["v"][j]).length for f in b["f"] for i, j in zip(f, f[1:]+f[:1])); df = [up(k, v.x, v.y)-v.z for v in b["v"] if v.z > .12 and up(k, v.x, v.y) is not None]; st = max(math.degrees(math.acos(min(1, abs((b["v"][f[1]]-b["v"][f[0]]).cross(b["v"][f[2]]-b["v"][f[0]]).normalized().z)))) for f in b["f"]); tot[0] += len(b["f"]); tot[1] += len(c["f"])
    print(f"{n:24s} tris {len(b['f']):4d} solid {len(c['f']):3d}  longest edge {e:.2f}  top {max(v.z for v in b['v']):.2f}  steepest {st:.0f}  solid minus look {min(df):+.2f}..{max(df):+.2f}  solid open edges {c['open']} volume {c['vol']:.1f}  uv sets {len(b['uv'])}")
print("TRIS look", tot[0], "solid", tot[1])
P = {n: B[n]["m"].translation for n in B if n.startswith("PT_")}; P.update({f"game{i}": V((*q, 0)) for i, q in enumerate([(2, -1.8), (13.5, -27.4), (25, -16.5), (19.02, -31.61), (15, 20), (24.24, 27.77), (4.2, -5.9), (13.5, 2), (16.5, 3), (19.5, 37.5), (22, 36.5), (31, -8), (8.3, -32.5), (17.5, 6.5), (15.6, -43.2), (17, -95), (-25, -12.5), (52, -2), (-7, -34.5), (40, 24), (-22, -37), (61, -12)])})
print("ROCK RISK m2: worst on flat ground", max(v[0] for v in RISK.values()), "| worst on ground 6 degrees steeper", max(v[1] for v in RISK.values()))
print("SNOW OVER A POINT", [(n, k, round(up(t, p.x, p.y), 2)) for n, p in P.items() for k, t in TR.items() if (up(t, p.x, p.y) or 0) > .05])
for h, x0, o, s, w in (("Mid", 0, -1, 1, "Mid_Rear"), ("Mid", 15, 1, -1, "Mid_Front"), ("Nose", 0, -1, 1, "Nose_Open"), ("Tail", 0, -1, -1, "Tail_Open")):
    M = B["HULL_"+h]["m"]; M = M.normalized() if hasattr(M, "normalized") else M; L = []
    for u in [i*.2 for i in range(-16, 18)]: q = M @ V((x0+o*u, -s*1.0, 0)); L.append(max(0, up(TR["BERM_Wedge_"+w], q.x, q.y) or 0))
    print("WALK IN", w, "highest", round(max(L), 2), "steepest", round(max(math.degrees(math.atan(abs(a-b)/.2)) for a, b in zip(L, L[1:]))))
    low = [t for t in [i*.05 for i in range(-44, 45)] if max(up(TR["BERM_Wedge_"+w], q.x, q.y) or 0 for q in [M @ V((x0+o*u, -s*t, 0)) for u in [i*.2 for i in range(-16, 18)]]) <= .5]; print("   part of the 4.4 m opening with snow of 0.5 m or less:", round(.05*len(low), 1), "m wide")
