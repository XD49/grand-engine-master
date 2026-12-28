# blender -b --factory-startup -P test1_still.py -- <report dir> <out dir> : Art's kit files on the ground of test1.py, to see if anything shows that should not. Blender, not the game.
import bpy,csv,json,sys,os,numpy as np,math; from mathutils import Vector,Matrix
R,O=sys.argv[sys.argv.index('--')+1:][:2]; K=os.path.abspath(os.path.join(os.path.dirname(__file__),'../../../ArtSource/Props/CliffKit'))
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(); sc=bpy.context.scene; J=json.load(open(R+'/ground.json')); nx,nz=J['nx'],J['nz']; G=np.fromfile(R+'/ground.bin','<f4').reshape(nz,nx,2)[:,:,0]
def snow(n,v):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=[x for x in m.node_tree.nodes if x.type=='BSDF_PRINCIPLED'][0]; b.inputs['Base Color'].default_value=(v,v*1.01,v*1.03,1); b.inputs['Roughness'].default_value=.95; return m
SN=snow('snow',.55)
xs=J['x0']+np.arange(nx)*J['cell']; zs=J['z0']+np.arange(nz)*J['cell']; X,Z=np.meshgrid(xs,zs); V=np.stack([X,Z,G],2).reshape(-1,3); i=np.arange(nz*nx).reshape(nz,nx); F=np.stack([i[:-1,:-1],i[:-1,1:],i[1:,1:],i[1:,:-1]],2).reshape(-1,4)
me=bpy.data.meshes.new('ground'); me.from_pydata(V.tolist(),[],F.tolist()); me.materials.append(SN); me.polygons.foreach_set('use_smooth',[True]*len(me.polygons)); bpy.context.collection.objects.link(bpy.data.objects.new('ground',me))
def h(x,z):
    a=np.clip((x-J['x0'])/J['cell'],0,nx-1.01); b=np.clip((z-J['z0'])/J['cell'],0,nz-1.01); p,q=int(a),int(b); a-=p; b-=q; return (G[q,p]*(1-a)+G[q,p+1]*a)*(1-b)+(G[q+1,p]*(1-a)+G[q+1,p+1]*a)*b
lib={}
def get(n):
    if n in lib: return lib[n]
    f=[p for v in('v08_game','v11_step','v14_turn15','v15_turn15b') for p in[f'{K}/{v}/fbx/{n}.fbx'] if os.path.exists(p)][0]; bpy.ops.object.select_all(action='DESELECT'); bpy.ops.import_scene.fbx(filepath=f); o=None
    for q in list(bpy.context.selected_objects):
        if q.type=='MESH' and not q.name.startswith('COL_'): o=q
    M=o.data.copy(); M.transform(o.matrix_world)
    if len(lib)<40: print('MAT',n,[(m.name if m else None,[t.image.name+(' ok' if t.image.has_data or os.path.exists(bpy.path.abspath(t.image.filepath)) else ' MISSING') for t in (m.node_tree.nodes if m and m.use_nodes else []) if t.type=='TEX_IMAGE' and t.image]) for m in M.materials])
    for q in list(bpy.context.selected_objects): bpy.data.objects.remove(q)
    if 'Snow' in n or 'Cone' in n: M.materials.clear(); M.materials.append(SN)
    lib[n]=M; return M
for p in csv.DictReader(open(R+'/pieces.csv')):
    M=get(p['file']); a=-math.radians(float(p['turn'])-180); T=Matrix.Translation((float(p['x']),float(p['z']),float(p['height'])))@Matrix.Rotation(a,4,'Z')
    if 'Skirt' in p['file']:   # lay it on the ground, 3 cm above
        M=M.copy(); Q=Matrix.Translation((float(p['x']),float(p['z']),0))@Matrix.Rotation(a,4,'Z'); M.transform(Q); lo=0
        for v in M.vertices: v.co.z+=h(v.co.x,v.co.y)
        T=Matrix()
    o=bpy.data.objects.new(p['file'],M); o.matrix_world=T; bpy.context.collection.objects.link(o)
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.60,.63,.67,1); w.node_tree.nodes['Background'].inputs[1].default_value=.75
s=bpy.data.lights.new('sun','SUN'); s.energy=1.6; s.angle=.25; so=bpy.data.objects.new('sun',s); so.rotation_euler=(math.radians(52),0,math.radians(-50)); bpy.context.collection.objects.link(so)
m=bpy.data.meshes.new('man'); import bmesh; bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=10,radius1=.28,radius2=.2,depth=1.8,matrix=Matrix.Translation((0,0,.9))); bm.to_mesh(m); m.materials.append(snow('man',.02))
for x,z in((13,171),(82,152),(-74,180),(38,166),(-144,186)): o=bpy.data.objects.new('man',m); o.location=(x,z,h(x,z)); bpy.context.collection.objects.link(o)
sc.render.engine=[e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items if 'EEVEE' in e.identifier][0]; sc.render.resolution_x,sc.render.resolution_y=1600,900; sc.view_settings.view_transform='Standard'
c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); bpy.context.collection.objects.link(co); sc.camera=co; c.clip_end=2000
def shot(n,p,t,fov=70,up=None):
    z=p[2] if up is None else h(p[0],p[1])+up; co.location=(p[0],p[1],z); co.rotation_euler=(Vector(t)-co.location).to_track_quat('-Z','Y').to_euler(); c.angle=math.radians(fov); sc.render.filepath=f'{O}/{n}.png'; bpy.ops.render.render(write_still=True)
if len(sys.argv)>sys.argv.index('--')+3:   # a list of other views: name, place, target, angle, height over the ground
    for a in json.load(open(sys.argv[-1])): shot(a[0],a[1],a[2],a[3],*a[4:])
    sys.exit()
shot('air',(-30,30,75),(-20,190,8),80)
shot('footA',(2,132),(13,182,16),70,2.2); shot('footB',(72,115),(84,164,18),70,2.2); shot('step',(40,140),(47,173,18),70,2.2)
shot('gate',(-82,142),(-66,215,16),70,2.2); shot('top',(20,212),(12,185,26),70,3.5); shot('behind',(75,235,55),(30,185,28),75); shot('endW',(-140,178),(-160,199,12),75,2.2); shot('endE',(92,146),(116,158,14),75,2.2)
