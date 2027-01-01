# BODY-2K-1 route C: load the MakeHuman hm08 base mesh (CC0, released Sept 2020, makehumancommunity/makehuman
# commit 3c701a8e5, makehuman/data/3dobjs/base.obj) with male targets, as a FORM GUIDE only.
# Our low-poly loops are snapped onto its surface; none of its topology is kept.
import bpy, bmesh
from mathutils import Vector
SRC = "D:/Game Dev/art-out/body-2k-1/src/makehuman/"
TARGETS = [("caucasian-male-young.target", 1.0), ("universal-male-young-maxmuscle-averageweight.target", 0.5),
           ("chin-prominent-incr.target", 0.7), ("chin-height-incr.target", 0.5), ("chin-jaw-drop-incr.target", 0.5),
           ("chin-width-incr.target", 0.4), ("head-square.target", 0.6), ("nose-scale-depth-incr.target", 0.3)]   # strong male jaw + chin (all CC0)

def load(col, name="MH"):
    vs, faces, grp, helpers = [], [], None, {}
    for ln in open(SRC + "base.obj", encoding="utf8"):
        if ln.startswith("v "): vs.append([float(c) for c in ln.split()[1:4]])
        elif ln.startswith("g "): grp = ln.split()[1]
        elif ln.startswith("f ") and grp == "body": faces.append([int(p.split("/")[0]) - 1 for p in ln.split()[1:]])
        elif ln.startswith("f ") and grp in ("joint-l-eye", "joint-r-eye"): helpers.setdefault(grp, set()).update(int(p.split("/")[0]) - 1 for p in ln.split()[1:])
    for fn, w in TARGETS:
        for ln in open(SRC + fn, encoding="utf8"):
            if ln.startswith("#") or not ln.strip(): continue
            i, dx, dy, dz = ln.split(); i = int(i)
            vs[i][0] += w * float(dx); vs[i][1] += w * float(dy); vs[i][2] += w * float(dz)
    used = sorted({i for f in faces for i in f}); remap = {o: n for n, o in enumerate(used)}
    co = [Vector((vs[i][0], -vs[i][2], vs[i][1])) for i in used]            # obj y-up, faces +z  ->  z-up, faces -y
    me = bpy.data.meshes.new(name); me.from_pydata(co, [], [[remap[i] for i in f] for f in faces]); me.update()
    ob = bpy.data.objects.new(name, me); col.objects.link(ob)
    ob["n_used"] = len(used); load.remap = remap; load.vs = vs
    load.helpers = {g: Vector((sum(vs[i][0] for i in ix), -sum(vs[i][2] for i in ix), sum(vs[i][1] for i in ix))) / len(ix) for g, ix in helpers.items()}
    return ob

def fit(ob, top, chin):
    """Uniform scale about the origin + z move so the head top and the chin bottom (menton) land on ours.
    Also moves load.helpers the same way. Returns the scale."""
    V = ob.data.vertices; H = load.helpers
    def apply(s, dz):
        for v in V: v.co = v.co * s; v.co.z += dz
        for g in H: H[g] = H[g] * s; H[g].z += dz
    # pass 1 (MH units, dm): rough head height from the lowest front point of the head region
    ztop = max(v.co.z for v in V); head = [v.co for v in V if v.co.z > ztop - 2.6]
    ymin = min(c.y for c in head); zch = min(c.z for c in head if c.y < ymin + 0.9 and abs(c.x) < 0.3)
    s = (top - chin) / (ztop - zch); apply(s, 0.0); apply(1.0, top - max(v.co.z for v in V))
    # pass 2 (metres): true menton = lowest centre-line point that is still in front of the neck
    zch = min(v.co.z for v in V if abs(v.co.x) < 0.004 and v.co.y < -0.08 and v.co.z > top - 0.26)
    k = (top - chin) / (top - zch); s *= k
    apply(k, 0.0); apply(1.0, top - max(v.co.z for v in V))
    return s
