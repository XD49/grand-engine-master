# CUTW=<wide.npz> blender -b --factory-startup -P mast16_still.py -- <report dir of ld-cliff-test-2> <out dir> <A.json> <B.json> : Art's 16 m mast beside hand ways A and B, with the wide land behind (the test ground ends at 300 m). Blender, not the game
import os,sys; H_=os.path.dirname(os.path.abspath(__file__)); AR=sys.argv[sys.argv.index('--')+1:]; code=open(H_+'/test1_still.py',encoding='utf8').read().replace('os.path.dirname(__file__)',repr(H_)); a,b=code.split('if len(sys.argv)>sys.argv.index'); exec(a)
D=np.load(os.environ['CUTW']); bx,bz,bh=D['x'],D['z'],D['H']; i=np.where((bx>-900)&(bx<900))[0]; k=np.where((bz>-60)&(bz<1300))[0]; A=bh[np.ix_(k,i)]; X2,Z2=np.meshgrid(bx[i],bz[k])
inn=(X2>J['x0']-2)&(X2<J['x0']+J['cell']*(nx-1)+2)&(Z2>J['z0']-2)&(Z2<J['z0']+J['cell']*(nz-1)+2); n=np.arange(A.size).reshape(A.shape); F=np.stack([n[:-1,:-1],n[:-1,1:],n[1:,1:],n[1:,:-1]],2).reshape(-1,4); F=F[~inn.reshape(-1)[F].all(1)]
me=bpy.data.meshes.new('wide'); me.from_pydata(np.stack([X2,Z2,A-.05],2).reshape(-1,3).tolist(),[],F.tolist()); me.materials.append(SN); me.polygons.foreach_set('use_smooth',[True]*len(me.polygons)); bpy.context.collection.objects.link(bpy.data.objects.new('wide',me))
P={}
for nm,f,u in(('A',AR[2],10),('B',AR[3],-10)):
    r=[r for r in json.load(open(f)) if r['side']==u and r['behind']==14][0]; P[nm]=r; bpy.ops.object.select_all(action='DESELECT'); bpy.ops.import_scene.fbx(filepath=H_+'/../../../ArtSource/Props/CrashMast/v04/fbx/Crash_Mast_B_TS.fbx'); q=list(bpy.context.selected_objects); T=Matrix.Translation((r['x'],r['z'],r['foot']))
    for o in q:
        if o.type!='MESH' or o.name.startswith('COL_'): o.hide_render=True
        if o.parent is None: o.matrix_world=T@o.matrix_world
        if nm=='A' and o.type=='MESH': print('MASTFILE',o.name,[round(v,1) for v in o.dimensions],[(m.name,[t.image.name for t in m.node_tree.nodes if t.type=='TEX_IMAGE' and t.image]) for m in o.data.materials if m])
for m in bpy.data.materials:
    v=.02 if 'Steel' in m.name else .035 if 'Tarp' in m.name else .55 if 'Snow_Ground' in m.name else None
    if v:
        m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); e=nt.nodes.new('ShaderNodeBsdfPrincipled'); e.inputs['Base Color'].default_value=(v,v,v*1.05,1); e.inputs['Roughness'].default_value=.9; nt.links.new(e.outputs[0],nt.nodes.new('ShaderNodeOutputMaterial').inputs[0])
g0=float(A[np.argmin(abs(bz[k])),np.argmin(abs(bx[i]))]); a,b=P['A'],P['B']; L=lambda t:(a['x']*t,a['z']*t,h(a['x']*t,a['z']*t)+1.7)
shot('eye',(0,0,g0+1.7),(48,185,24),70); shot('A0',(0,0,g0+1.7),(a['x'],a['z'],a['foot']+6),16); shot('B0',(0,0,g0+1.7),(b['x'],b['z'],b['foot']+6),16); t=.62; shot('Btop',(b['x']-22,b['z']+4,b['foot']+9),(b['x']-3,b['z']-1,b['foot']+4),60); shot('A70',L(t),(a['x'],a['z'],a['foot']+2),50); shot('B70',(b['x']*.62,b['z']*.62,h(b['x']*.62,b['z']*.62)+1.7),(b['x'],b['z'],b['foot']+2),50)
