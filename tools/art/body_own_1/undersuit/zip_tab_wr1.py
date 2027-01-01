# SUIT-WRINKLE-1 zipper mesh: the chest zip tube continued UP THE FRONT OF THE TALL COLLAR to under its top edge (at 256 the painted
# teeth on the collar are under one pixel wide and vanish into the black knit, so the teeth strip is mesh, like the chest zip already is),
# plus the slider and pull tab at the top (the zip is closed all the way up). Tube 11 x 7 mm in 10 sections that alternate metal tooth /
# dark tape texels (chunky PS2 teeth); slider 10 x 12 x 4 mm; tab 8 x 20 x 1.6 mm hanging down the collar front, following its slope.
# Joined into PL_UnderSuit (same material, UVs on single texels of the painted set), weights from the nearest suit vertex.
# Tape and the painted teeth on the cloth below stay in the texture (paint_undersuit8.py).
# Run: blender -b <blend with PL_UnderSuit> -P zip_tab_wr1.py -- <suit tex dir> <out .blend>
import bpy, bmesh, sys
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
TEXD, OUT = sys.argv[sys.argv.index("--") + 1:][:2]
su = bpy.data.objects["PL_UnderSuit"]; me = su.data; mw = su.matrix_world
P = np.array([mw @ v.co for v in me.vertices])
fr = (np.abs(P[:, 0]) < .02) & (P[:, 1] < -.05) & (P[:, 2] > 1.50); ztop = P[fr, 2].max()                # collar top at the front centre
bm0 = bmesh.new(); bm0.from_mesh(me); bm0.transform(mw); bvh = BVHTree.FromBMesh(bm0)
def surf(z):
    hit = bvh.ray_cast(V((0, -.5, z)), V((0, 1, 0))); return hit[0], hit[1]
(p1, n1), (p2, n2) = surf(ztop - .008), surf(ztop - .034)
print("COLLAR TOP", round(ztop, 4), "front y", round(p1.y, 4), round(p2.y, 4))
up = (p1 - p2).normalized(); nrm = ((n1 + n2) / 2).normalized(); side = up.cross(nrm).normalized()
bm = bmesh.new(); grp = {"metal": [], "tape": []}
ZS = [1.437 + (ztop - .016 - 1.437) * i / 10 for i in range(11)]          # from the chest tube's top to under the slider
ring = []
for z in ZS:
    q, nq = surf(z); r_ = []
    for k in range(4):
        import math; a_ = math.pi / 4 + k * math.pi / 2
        r_.append(bm.verts.new(q + V((math.cos(a_) * .0055, 0, 0)) + nq * (.0015 + math.sin(a_) * .0035)))
    ring.append(r_)
for i in range(10):
    for k in range(4):
        f = bm.faces.new([ring[i][k], ring[i][(k + 1) % 4], ring[i + 1][(k + 1) % 4], ring[i + 1][k]]); grp["metal" if i % 2 == 0 else "tape"].append(f)
def box(c, w, h, d):                        # w across, h along the collar slope, d out of the surface
    vs = [bm.verts.new(c + side * (sx * w / 2) + up * (sy * h / 2) + nrm * (sz * d / 2)) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
s0 = p1 + nrm * .0035 - up * .001
box(s0, .010, .012, .004)                                                  # slider on the teeth, just under the collar's top edge
box(s0 - up * .017 + nrm * .0022, .008, .020, .0016)                       # pull tab hanging down from it
bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
tape_ids = {f.index for f in grp["tape"]}; bm.faces.index_update(); tape_ids = {f.index for f in grp["tape"]}
tab = bpy.data.meshes.new("zip_tab"); bm.to_mesh(tab); bm.free(); to = bpy.data.objects.new("zip_tab", tab); bpy.context.scene.collection.objects.link(to)
to.matrix_world = mw.copy(); tab.transform(mw.inverted())
# UV: one metal tooth texel (3x3 all metal in _MS) nearest the collar front
ms = bpy.data.images.load(TEXD + "/PL_UnderSuit_MS.png"); n = ms.size[0]; a = np.array(ms.pixels[:]).reshape(n, n, 4)[..., 0]
al = np.array(bpy.data.images.load(TEXD + "/PL_UnderSuit_A.png").pixels[:]).reshape(n, n, 4)[..., :3]
def pick(ok):
    ok3 = ok.copy()
    for dy in (-1, 0, 1):
        for dx in (-1, 0, 1): ok3 &= np.roll(ok, (dy, dx), (0, 1))
    ys, xs = np.nonzero(ok3 if ok3.any() else ok); return ((xs[0] + .5) / n, (ys[0] + .5) / n)
grey = np.abs(al[..., 0] - al[..., 2]) < .04
uvm = pick((a > .6) & grey & (al.mean(2) > .3)); uvt = pick((a < .05) & grey & (al.mean(2) < .12) & (al.mean(2) > .04))
print("UV metal", uvm, "tape", uvt)
uvl = tab.uv_layers.new(name=me.uv_layers.active.name)
for p in tab.polygons:
    for l in p.loop_indices: uvl.data[l].uv = uvt if p.index in tape_ids else uvm
tab.materials.append(me.materials[0])
# weights: nearest collar vertex
kd = __import__("mathutils").kdtree.KDTree(len(me.vertices))
for i, v in enumerate(me.vertices): kd.insert(v.co, i)
kd.balance(); names = [g.name for g in su.vertex_groups]
for g in names: to.vertex_groups.new(name=g)
for v in tab.vertices:
    _, j, _ = kd.find(v.co)                                   # nearest suit vertex (collar up top, chest below)
    for ge in me.vertices[j].groups: to.vertex_groups[names[ge.group]].add([v.index], ge.weight, "REPLACE")
for o in bpy.context.selected_objects: o.select_set(False)
to.select_set(True); su.select_set(True); bpy.context.view_layer.objects.active = su; bpy.ops.object.join()
me.calc_loop_triangles(); print("SUIT TRIS", len(me.loop_triangles))
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("ZIP TAB DONE", OUT)
