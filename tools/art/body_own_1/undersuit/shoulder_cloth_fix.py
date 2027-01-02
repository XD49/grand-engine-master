# Cloth fix for the shoulder spikes: cloth verts near the shoulders that stick out of their ring of neighbours in a pose by more than
# SPK mm beyond their rest offset get new bone weights (max 4, >= 0, sum 1, pulled toward their old weights by REG) that best keep them at
# "posed ring centre + rest offset along the posed normal" over the training poses. Two passes (a fixed vertex can unmask a neighbour).
# Run: blender -b <suit blend> -P shoulder_cloth_fix.py -- <out .blend>
import bpy, bmesh, os, sys, itertools, numpy as np
from mathutils import Vector as V, Matrix
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import shoulder_pad_poses as SP
OUT = sys.argv[sys.argv.index("--") + 1]; SPK = float(os.environ.get("SPK", "8")) / 1000; REG = float(os.environ.get("REG", ".004"))
SU = bpy.data.objects["PL_UnderSuit"]; ARM = bpy.data.objects["Armature"]; me = SU.data
pad = set(i for p in me.polygons if p.material_index == 1 for i in p.vertices) if len(me.materials) > 1 else set()
b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); NB = {v.index: [e.other_vert(v).index for e in v.link_edges] for v in b.verts}
def zone(p): return p.z > 1.36 and abs(p.x) > .07 and abs(p.x) < .34 and abs(p.y) < .16
SP.reset(ARM); P0 = [v.co.copy() for v in me.vertices]; ids = [i for i in range(len(P0)) if i not in pad and zone(P0[i]) and len(NB[i]) >= 3]
SW = SU.matrix_world.inverted(); BN = [x.name for x in ARM.data.bones if x.use_deform]; GI = {vg.name: vg.index for vg in SU.vertex_groups}
POS = SP.poses(ARM, train=True); dg = bpy.context.evaluated_depsgraph_get()
def grab():
    dg.update(); e = SU.evaluated_get(dg); m = e.to_mesh(); P = [v.co.copy() for v in m.vertices]; N = [v.normal.copy() for v in m.vertices]; e.to_mesh_clear(); return P, N
def W(i): return {SU.vertex_groups[g.group].name: g.weight for g in me.vertices[i].groups if g.weight > 1e-4}
for ps in (1, 2):
    SP.reset(ARM); P, N = grab(); U0 = {i: (P[i] - sum((P[j] for j in NB[i]), V()) / len(NB[i])).dot(N[i]) for i in ids}
    data = []
    for name, setp in POS:
        setp(); P, N = grab(); M = {n: (SW @ ARM.matrix_world @ ARM.pose.bones[n].matrix @ ARM.data.bones[n].matrix_local.inverted() @ ARM.matrix_world.inverted() @ SU.matrix_world) for n in BN}; data.append((P, N, M))
    spk = [i for i in ids if max(((P[i] - sum((P[j] for j in NB[i]), V()) / len(NB[i])).dot(N[i]) - U0[i]) for P, N, M in data) > SPK]
    print(f"CLOTHFIX pass {ps}: {len(spk)} spike verts > {SPK*1000:g} mm:", sorted(spk))
    newW = {}
    for i in spk:
        cs = sorted({n for j in [i] + NB[i] for n in W(j) if n in BN}); w0 = np.array([W(i).get(c, 0) for c in cs])
        A = np.vstack([np.array([list(M[c] @ P0[i]) for c in cs]).T for P, N, M in data])
        y = np.concatenate([np.array(sum((P[j] for j in NB[i]), V()) / len(NB[i]) + N[i] * U0[i]) for P, N, M in data])
        e_old = np.abs((A @ w0 - y).reshape(-1, 3)).max() * 1000
        best = (None, 1e18)
        for k in range(1, min(4, len(cs)) + 1):
            for idx in itertools.combinations(range(len(cs)), k):
                idx = list(idx); Ak = A[:, idx]; R = np.sqrt(REG) * np.eye(k)
                K = np.zeros((k + 1, k + 1)); K[:k, :k] = Ak.T @ Ak + R.T @ R; K[:k, k] = 1; K[k, :k] = 1
                r = np.zeros(k + 1); r[:k] = Ak.T @ y + R.T @ R @ w0[idx]; r[k] = 1
                w = np.linalg.solve(K, r)[:k]
                if (w < -1e-6).any(): continue
                e = np.sum((Ak @ w - y) ** 2) + REG * np.sum((w - w0[idx]) ** 2) + REG * np.sum(np.delete(w0, idx) ** 2)
                if e < best[1]: full = np.zeros(len(cs)); full[idx] = w; best = (full, e)
        full = best[0]; newW[i] = {cs[j]: float(full[j]) for j in range(len(cs)) if full[j] > 1e-3}
        print(f"CLOTHFIX  v{i}: worst miss {e_old:.1f} -> {np.abs((A @ full - y).reshape(-1, 3)).max() * 1000:.1f} mm  {dict((k.replace('mixamorig:', ''), round(x, 2)) for k, x in W(i).items())} -> {dict((k.replace('mixamorig:', ''), round(x, 2)) for k, x in newW[i].items())}")
    for i, w in newW.items():
        for g in list(me.vertices[i].groups): SU.vertex_groups[g.group].remove([i])
        s = sum(w.values())
        for n, x in w.items(): SU.vertex_groups[GI[n]].add([i], x / s, "REPLACE")
SP.reset(ARM); bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("CLOTHFIX SAVED", OUT)
