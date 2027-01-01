# UNDER-10 step 1: re-lay PL_UnderHead UV so the face front gets the big share of the texture (all faces).
# Face island = front of the head from the hairline to under the chin, ear-front to ear-front; own seam; scaled up before packing.
# Old UV kept as "UVMap_v06". Saves us7/UnderSuit_v07_uv.blend and prints the new px/m on the face front at 256 px.
import bpy, bmesh, sys, os, math
import numpy as np
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; FACE_K = float(a[1]) if len(a) > 1 else 3.2
ho = bpy.data.objects["PL_UnderHead"]; me = ho.data; mw = ho.matrix_world
old = me.uv_layers.active; old_name = old.name
cp = me.uv_layers.new(name="UVMap_v06"); [setattr(cp.data[i], "uv", old.data[i].uv) for i in range(len(old.data))]
me.uv_layers.active = old
bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table()
def isface(f):
    c = mw @ f.calc_center_median()
    hl = 1.748 + .012 * min(1., abs(c.x) / .06)          # hairline, a little higher at the temples
    return c.y < -.055 and abs(c.x) < .066 and 1.574 < c.z < hl
F = {f.index for f in bm.faces if isface(f)}
# grow/shrink once to smooth the boundary (no single stray faces)
for _ in range(1):
    add = {f.index for f in bm.faces if f.index not in F and sum(g.index in F for e in f.edges for g in e.link_faces if g != f) >= 2}
    F |= add
n0 = 0
for e in bm.edges:
    lf = e.link_faces
    if len(lf) == 2 and ((lf[0].index in F) != (lf[1].index in F)): e.seam = True; n0 += 1
print("face faces", len(F), "new seam edges", n0)
bm.to_mesh(me); bm.free()
bpy.context.view_layer.objects.active = ho; ho.select_set(True)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.unwrap(method="CONFORMAL", margin=0.0)
bpy.ops.object.mode_set(mode="OBJECT")
# scale islands: face xK, the rest x1 (neck/back lower parts a bit smaller)
uv = me.uv_layers.active
def area3(p): v = [mw @ me.vertices[i].co for i in p.vertices]; return sum(((v[0] - v[i]).cross(v[0] - v[i + 1])).length / 2 for i in range(1, len(v) - 1))
def area2(p): u = [uv.data[l].uv for l in p.loop_indices]; return abs(sum(u[i - 1].x * u[i].y - u[i].x * u[i - 1].y for i in range(len(u)))) / 2
# normalise every polygon's UV scale per island by 3D area, then weight
bm = bmesh.new(); bm.from_mesh(me); ul = bm.loops.layers.uv.active; bm.faces.ensure_lookup_table()
seen = set(); islands = []
for f in bm.faces:
    if f.index in seen: continue
    st = [f]; isl = []; seen.add(f.index)
    while st:
        g = st.pop(); isl.append(g)
        for e in g.edges:
            if e.seam: continue
            for h in e.link_faces:
                if h.index not in seen: seen.add(h.index); st.append(h)
    islands.append(isl)
for isl in islands:
    a3 = sum(f.calc_area() for f in isl); a2 = 0.
    for f in isl:
        u = [l[ul].uv for l in f.loops]; a2 += abs(sum(u[i - 1].x * u[i].y - u[i].x * u[i - 1].y for i in range(len(u)))) / 2
    fr = sum(f.index in F for f in isl) / len(isl)
    cz = np.mean([(mw @ f.calc_center_median()).z for f in isl])
    w = FACE_K if fr > .5 else (.55 if cz < 1.57 else 1.)
    s = math.sqrt(a3 / max(a2, 1e-12)) * w
    cen = sum((l[ul].uv for f in isl for l in f.loops), start=bpy.types.Object.bl_rna and __import__("mathutils").Vector((0, 0))) / sum(len(f.loops) for f in isl)
    for f in isl:
        for l in f.loops: l[ul].uv = cen + (l[ul].uv - cen) * s
print("islands", len(islands), "sizes", sorted([len(i) for i in islands], reverse=True)[:6])
bm.to_mesh(me); bm.free()
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
bpy.ops.uv.pack_islands(rotate=False, scale=True, margin_method="FRACTION", margin=.012, shape_method="CONCAVE")
bpy.ops.object.mode_set(mode="OBJECT")
# report face density at 256 px
fa3 = sum(area3(p) for p in me.polygons if p.index in F); fa2 = sum(area2(p) for p in me.polygons if p.index in F)
ppm = 256 * math.sqrt(fa2 / fa3)
us = [uv.data[l].uv for p in me.polygons if p.index in F for l in p.loop_indices]
w = (max(u.x for u in us) - min(u.x for u in us)) * 256; h = (max(u.y for u in us) - min(u.y for u in us)) * 256
ta2 = sum(area2(p) for p in me.polygons)
print(f"FACE px/m at 256: {ppm:.0f}  face island {w:.0f} x {h:.0f} px  face share of texture {fa2:.3f}  used {ta2:.3f}")
np.save(OUT + "/uv7_polys.npy", np.array([[tuple(uv.data[l].uv) for l in p.loop_indices] for p in me.polygons], dtype=object), allow_pickle=True)
np.save(OUT + "/uv7_isface.npy", np.array([p.index in F for p in me.polygons]))
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/UnderSuit_v07_uv.blend")
print("UV7 DONE")
