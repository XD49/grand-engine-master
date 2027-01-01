# BODY-SUIT-2 step 1 (Blender): v03 as it is (870 tris, flat). Fresh UV layout cut ON the mesh's own edges,
# then dump per-triangle UV / 3D / polygon data for the numpy painter (suit2_paint.py).
# run: blender -b ArtSource/Characters/BaseMesh/v03/Mannequin_v03.blend --python suit2_data.py -- <work dir>
import bpy, bmesh, sys, os, math
import numpy as np
W = sys.argv[sys.argv.index("--") + 1]; os.makedirs(W, exist_ok=True)
src = bpy.data.objects["Mannequin_v03"]; sm = src.data
# the 5.1 build crashes adding a UV layer to this file's mesh, so copy it into a fresh mesh (same verts, faces, materials)
me = bpy.data.meshes.new("v03_suit")
me.from_pydata([v.co[:] for v in sm.vertices], [], [list(p.vertices) for p in sm.polygons])
for m in sm.materials: me.materials.append(m)
for p, q in zip(me.polygons, sm.polygons): p.material_index = q.material_index; p.use_smooth = False
ob = bpy.data.objects.new("v03_suit", me); bpy.context.scene.collection.objects.link(ob); bpy.data.objects.remove(src)
bpy.context.view_layer.objects.active = ob; ob.select_set(True)
uv = me.uv_layers.new(name="SuitUV"); me.uv_layers.active = uv
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(50), island_margin=0.006, area_weight=0.0, correct_aspect=True, scale_to_bounds=False)
bpy.ops.object.mode_set(mode="OBJECT")
me.calc_loop_triangles()
bm = bmesh.new(); bm.from_mesh(me); bm.edges.ensure_lookup_table()
ang = {}
for e in bm.edges:
    k = tuple(sorted(v.index for v in e.verts))
    ang[k] = math.degrees(e.calc_face_angle(math.pi))
bm.free()
V = np.array([v.co[:] for v in me.vertices])
tri_v, tri_uv, tri_p = [], [], []
for lt in me.loop_triangles:
    tri_v.append(list(lt.vertices)); tri_uv.append([uv.data[l].uv[:] for l in lt.loops]); tri_p.append(lt.polygon_index)
# polygon outline edges (real mesh edges, not the triangulation diagonals) + their fold angle
P = len(me.polygons); maxn = max(len(p.vertices) for p in me.polygons)
pe = np.full((P, maxn, 2), -1); pa = np.zeros((P, maxn)); pn = np.array([p.normal[:] for p in me.polygons]); pc = np.array([p.center[:] for p in me.polygons])
for p in me.polygons:
    vs = list(p.vertices)
    for i in range(len(vs)):
        a, b = vs[i], vs[(i + 1) % len(vs)]; pe[p.index, i] = (a, b); pa[p.index, i] = ang[tuple(sorted((a, b)))]
np.savez(os.path.join(W, "mesh.npz"), V=V, tri_v=np.array(tri_v), tri_uv=np.array(tri_uv), tri_p=np.array(tri_p),
         pe=pe, pa=pa, pn=pn, pc=pc, mat=np.array([p.material_index for p in me.polygons]), matnames=np.array([m.name for m in me.materials]))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(W, "v03_suituv.blend"))
print("DATA polys", P, "tris", len(tri_v), "maxn", maxn)
