# SUIT SHOULDER-CAP fix: each cap vertex takes the weights of the cloth point right under it (nearest point on the rest cloth, the face's
# corner weights blended by inverse distance), so the cap rides on the cloth instead of lifting off it when the arm hangs or swings.
# Optional CAP_DROP (mm): lower the dome that much along the cloth normal (keeps >= 2 mm clear). Run:
#   blender -b <suit blend> -P shoulder_cap_weights.py -- <out .blend>
import bpy, bmesh, os, sys
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index("--") + 1]; DROP = float(os.environ.get("CAP_DROP", "0")) / 1000
SU = bpy.data.objects["PL_UnderSuit"]; me = SU.data
b0 = bmesh.new(); b0.from_mesh(me); b0.verts.ensure_lookup_table(); seen = set(); CAPV = []
for v in b0.verts:
    if v.index in seen: continue
    st = [v]; comp = []; seen.add(v.index)
    while st:
        x = st.pop(); comp.append(x.index)
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); st.append(y)
    if len(comp) == 73 and abs(me.vertices[comp[0]].co.x) > .1: CAPV += comp
cs = set(CAPV); P = [v.co.copy() for v in me.vertices]
polys = [p for p in me.polygons if not any(i in cs for i in p.vertices)]
t = BVHTree.FromPolygons(P, [list(p.vertices) for p in polys]); ng = len(SU.vertex_groups); moved = 0
for i in CAPV:
    q, n, fi, dd = t.find_nearest(P[i]); corners = list(polys[fi].vertices)
    ws = [1 / max(1e-5, (P[c] - q).length) for c in corners]; s = sum(ws); acc = [0.] * ng
    for c, w in zip(corners, ws):
        for g in me.vertices[c].groups: acc[g.group] += g.weight * w / s
    for g in list(me.vertices[i].groups): SU.vertex_groups[g.group].remove([i])
    for gi, w in enumerate(acc):
        if w > .002: SU.vertex_groups[gi].add([i], w, "REPLACE")
    if DROP:
        side = (P[i] - q).dot(n); me.vertices[i].co = q + n * max(.002, side - DROP); moved += 1
print("CAP WEIGHTS", len(CAPV), "verts reweighted, dropped", moved)
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("CAP SAVED", OUT)
