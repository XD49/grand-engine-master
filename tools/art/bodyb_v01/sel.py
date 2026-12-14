# shared selection: returns set of face indices = pack (rules) + hose tubes grown through thin faces
import bmesh
from mathutils.bvhtree import BVHTree
RULES=[dict(x0=0,x1=0.26,z0=1.0,z1=1.47,y=0.04),dict(x0=0,x1=0.31,z0=1.47,z1=1.7,y=0.17),dict(x0=0,x1=0.36,z0=0.55,z1=1.0,y=0.16)]
def pack_faces(bm, thin_d=0.03, zmax_grow=1.05):
    bm.faces.ensure_lookup_table(); bvh=BVHTree.FromBMesh(bm)
    seed=set()
    for f in bm.faces:
        c=f.calc_center_median()
        for r in RULES:
            if r["x0"]<=abs(c.x)<r["x1"] and r["z0"]<c.z<r["z1"] and c.y>r["y"]: seed.add(f.index); break
    def thin(f):
        c=f.calc_center_median(); n=f.normal
        if n.length<0.5: return False
        hit=bvh.ray_cast(c-n*0.002, -n, thin_d)
        return hit[0] is not None
    sel=set(seed); front=list(seed); tcache={}
    while front:
        fi=front.pop(); f=bm.faces[fi]
        for e in f.edges:
            for g in e.link_faces:
                if g.index in sel: continue
                if g.calc_center_median().z>zmax_grow: continue
                if g.index not in tcache: tcache[g.index]=thin(g)
                if tcache[g.index]: sel.add(g.index); front.append(g.index)
    return seed, sel
