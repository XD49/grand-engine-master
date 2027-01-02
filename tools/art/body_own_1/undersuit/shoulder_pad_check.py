# SHOULDER-PAD check: how far each pad vertex moves off (lift) or into (sink) the cloth under it, against its rest height, per pose.
# Pad = the suit faces in material slot 1 (new pad) or the two 73-vert shells (old caps, Suit_ch5).
# Poses: shoulder_pad_poses.py (Mixamo idle, aiming, crouch aiming, run, arms up 60, and the game's own 18 exported poses).
# Run: blender -b <suit blend> -P shoulder_pad_check.py [-- label]
import bpy, bmesh, os, sys, math
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
LAB = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "pad"
ROOT = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49/"
sc = bpy.context.scene
def pad_ids(o):
    me = o.data
    if len(me.materials) > 1 and any(p.material_index == 1 for p in me.polygons):
        s = set(i for p in me.polygons if p.material_index == 1 for i in p.vertices); return s
    b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); seen = set(); out = set()
    for v in b.verts:
        if v.index in seen: continue
        st = [v]; c = []; seen.add(v.index)
        while st:
            x = st.pop(); c.append(x.index)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y.index not in seen: seen.add(y.index); st.append(y)
        if len(c) == 73 and abs(me.vertices[c[0]].co.x) > .1: out |= set(c)
    return out
def measure(o, pid, ARM):
    dg = bpy.context.evaluated_depsgraph_get(); e = o.evaluated_get(dg); m = e.to_mesh(); P = [o.matrix_world @ v.co for v in m.vertices]
    tris = [(p.vertices[0], p.vertices[k], p.vertices[k + 1]) for p in m.polygons if not (set(p.vertices) & pid) for k in range(1, len(p.vertices) - 1)]
    e.to_mesh_clear(); T = BVHTree.FromPolygons(P, tris); out = {}
    for i in pid:
        q, n, f, d = T.find_nearest(P[i]); out[i] = (P[i] - q).dot(n)
    return out
def run(o, ARM, poses, tag):
    pid = pad_ids(o)
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    if ARM.animation_data: ARM.animation_data.action = None
    bpy.context.view_layer.update(); r0 = measure(o, pid, ARM)
    print(f"PADCHK {tag} pad verts {len(pid)}; rest height mm min {min(r0.values())*1000:.1f} max {max(r0.values())*1000:.1f}")
    for name, setp in poses:
        setp(); bpy.context.view_layer.update(); r = measure(o, pid, ARM)
        dl = [r[i] - r0[i] for i in pid]; sk = [i for i in pid if r0[i] < 0]; top = [i for i in pid if r0[i] >= 0]
        gap = [r[i] for i in sk if r[i] > 0]; sunk = [i for i in top if r[i] < 0]
        print(f"PADGAP {tag} {name:12s} skirt above cloth (visible gap) {len(gap)}/{len(sk)} max {max(gap, default=0)*1000:.1f} mm | pad top under cloth {len(sunk)}/{len(top)}")
        print(f"PADCHK {tag} {name:12s} lift max {max(dl)*1000:5.1f} mm  sink max {-min(dl)*1000:5.1f} mm  under cloth {sum(1 for i in pid if r[i] < 0)}/{len(pid)} verts (rest {sum(1 for i in pid if r0[i] < 0)})")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import shoulder_pad_poses as SP
SU = bpy.data.objects["PL_UnderSuit"]; ARM = bpy.data.objects["Armature"]
run(SU, ARM, SP.poses(ARM), LAB)
