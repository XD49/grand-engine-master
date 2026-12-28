import bpy,sys,numpy as np
# the .fbx loses its face materials on import, so read Art's own scene file (nothing is saved)
bpy.ops.wm.open_mainfile(filepath=sys.argv[-2])
PARTS=('chest','grille_door','basket','fuel','embers','pk15_lash','pk15_harness')
T=[];M=[];U=[];names=[]
for o in bpy.data.objects:
    print(o.type,o.name,[round(v,3) for v in o.matrix_world.translation],[round(v,3) for v in o.dimensions],[m.name for m in getattr(o.data,'materials',[]) if m] if o.type=='MESH' else '')
    if o.type!='MESH' or not (o.name in PARTS or o.name.startswith('pk_')): continue
    o=o.evaluated_get(bpy.context.evaluated_depsgraph_get()); me=o.data; me.calc_loop_triangles(); uv=me.uv_layers.active
    for t in me.loop_triangles:
        T.append([list(o.matrix_world@me.vertices[i].co) for i in t.vertices])
        n=o.material_slots[me.polygons[t.polygon_index].material_index].material.name if o.material_slots else o.name
        if n not in names: names.append(n)
        M.append(names.index(n)); U.append([list(uv.data[l].uv) for l in t.loops] if uv else [[0,0]]*3)
for m in bpy.data.materials:
    b=[n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'] if m.node_tree else []
    print('MAT',m.name,[round(v,3) for v in (b[0].inputs['Base Color'].default_value if b else m.diffuse_color)],[n.image.name for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image] if m.node_tree else '')
T=np.array(T); print(names,np.bincount(M)); print(T.reshape(-1,3).min(0),T.reshape(-1,3).max(0),len(T))
np.savez_compressed(sys.argv[-1],T=T,M=M,U=U,names=names)
