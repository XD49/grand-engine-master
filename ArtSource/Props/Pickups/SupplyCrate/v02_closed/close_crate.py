# SupplyCrateA v02: closes the open bottom, straightens the dented lower edge, exports with the axis turn baked in.
# blender -b --factory-startup -P close_crate.py
import bpy,bmesh,os
from mathutils import Matrix
H=os.path.dirname(os.path.abspath(__file__));SRC=os.path.join(H,'..','d0_256_A','SupplyCrateA_d0_256.fbx')
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=SRC)
ob=[o for o in bpy.data.objects if o.type=='MESH'][0]
bm=bmesh.new();bm.from_mesh(ob.data);bm.transform(ob.matrix_world);uv=bm.loops.layers.uv.active
bm.verts.ensure_lookup_table()
# the body is the biggest connected part
best=[];seen=set()
for v in bm.verts:
    if v in seen:continue
    st=[v];c=[];seen.add(v)
    while st:
        a=st.pop();c.append(a)
        for e in a.link_edges:
            b=e.other_vert(a)
            if b not in seen:seen.add(b);st.append(b)
    if len(c)>len(best):best=c
X0,X1,Y0,Y1=-.488,.372,-.797,.742
n=0
for v in best:
    c=v.co
    if c.z>.42:continue
    was=c.copy()
    # dents of up to 7 cm in the outer walls go back onto the wall plane; corners keep their small bevel
    if X0+.012<c.x<X0+.07:c.x=X0
    if X1-.07<c.x<X1-.012:c.x=X1
    if Y0+.012<c.y<Y0+.07:c.y=Y0
    if Y1-.07<c.y<Y1-.012:c.y=Y1
    # a corner has a 1 cm bevel: a point on both planes goes back to the plane it was on
    if (abs(c.x-X0)<.004 or abs(c.x-X1)<.004) and (abs(c.y-Y0)<.004 or abs(c.y-Y1)<.004):
        if abs(was.y-c.y)<.004:c.x=X0+.01 if c.x<0 else X1-.01
        else:c.y=Y0+.011 if c.y<0 else Y1-.011
    if c.z<.06 and any(len(e.link_faces)==1 for e in v.link_edges):c.z=.012
    if (c-was).length>1e-3:n+=1;print('moved',[round(k,3) for k in was],'->',[round(k,3) for k in c])
print('moved',n)
# the two carrying handles are open at the back: close them with dark metal
bm.verts.ensure_lookup_table();hv=[v for v in bm.verts if -.22<v.co.x<.1 and .3<v.co.z<.48 and (v.co.y<-.785 or v.co.y>.728) and v not in set(best)]
he=[e for e in {e for v in hv for e in v.link_edges} if len(e.link_faces)==1]
new=bmesh.ops.holes_fill(bm,edges=he,sides=0)['faces'];print('handle backs',len(new),'of open edges',len(he))
for f in new:
    f.smooth=False
    for l in f.loops:l[uv].uv=(29/256,1-105/256)
# base board: a closed slab under walls and corner feet
m=.006;lo=(min(v.co.x for v in bm.verts if v.co.z<.2)-m,min(v.co.y for v in bm.verts if v.co.z<.2)-m,0.)
hi=(max(v.co.x for v in bm.verts if v.co.z<.2)+m,max(v.co.y for v in bm.verts if v.co.z<.2)+m,.03)
r=bmesh.ops.create_cube(bm,size=1,matrix=Matrix.Translation([(a+b)/2 for a,b in zip(lo,hi)])@Matrix.Diagonal([b-a for a,b in zip(lo,hi)]+[1]))
fs={f for v in r['verts'] for f in v.link_faces}
px=lambda x,y:(x/256,1-y/256)
for f in fs:
    f.material_index=0;f.smooth=False
    k=max(range(3),key=lambda i:abs(f.normal[i]))
    for l in f.loops:
        c=l.vert.co;a=(c.y-lo[1])/(hi[1]-lo[1]);b=(c.x-lo[0])/(hi[0]-lo[0])
        if k==2:l[uv].uv=px(2+a*110,80+b*56)            # the crate's own back wall: boards and bands
        else:l[uv].uv=px(2+(a if k==0 else b*.55)*110,131+(1-c.z/.03)*3)   # dark dirty foot of that wall
bmesh.ops.triangulate(bm,faces=[f for f in bm.faces if len(f.verts)>3])
me=bpy.data.meshes.new('SupplyCrateA_Body');bm.to_mesh(me)
mat=ob.data.materials[0];me.materials.append(mat);mat.use_nodes=True
for o in list(bpy.data.objects):bpy.data.objects.remove(o)
new=bpy.data.objects.new('SupplyCrateA',me);bpy.context.scene.collection.objects.link(new)
print('tris',len(me.polygons),'size',new.dimensions[:])
new.select_set(True);bpy.context.view_layer.objects.active=new
bpy.ops.export_scene.fbx(filepath=os.path.join(H,'SupplyCrateA_v02.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',bake_space_transform=True,apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',add_leaf_bones=False,path_mode='STRIP')
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(H,'SupplyCrateA_v02.blend'),compress=True)
