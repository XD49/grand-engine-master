# blender -b --factory-startup -P above_gap.py -- <report dir> <out.npz> : drops a plumb line every 20 cm behind the top edge. A line that falls past the floor of the dips is a gap between cap and ground
import sys,os; A=sys.argv; i=A.index('--'); src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'test1_still.py'),encoding='utf8').read(); src=src[:src.index("sc.render.engine=")]; OUT=A[i+2]; exec(compile(src,'scene','exec'))
P=[p for p in csv.DictReader(open(R+'/pieces.csv'))]; bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); r=[]
for p in P:
    if p['row']!='1' or any(w in p['file'] for w in('Snow','Cone','Skirt')): continue
    x,z,y,t=float(p['x']),float(p['z']),float(p['height']),math.radians(float(p['turn'])); f=np.array((math.sin(t),math.cos(t))); f=-f if f[1]>0 else f; s=np.array((f[1],-f[0]))
    for u in np.arange(-4,4,.2):
        for b in np.arange(5.6,10.6,.2):
            q=np.array((x,z))+s*u-f*b; hit,loc,_,_,ob,_=sc.ray_cast(dg,Vector((q[0],q[1],y+60)),Vector((0,0,-1))); r.append((0 if p['stretch']=='West' else 1,int(p['column']),u,b,loc.z-y,ob.name=='ground'))
r=np.array(r); np.savez(OUT,r=r)
d=r[(r[:,4]<17)&(r[:,3]>5.9)]   # deeper than any floor: he sees or falls down inside the rock
for w in (0,1):
    for c in np.unique(d[d[:,0]==w,1]): g=d[(d[:,0]==w)&(d[:,1]==c)]; print('PIT','East' if w else 'West','col',int(c),'points',len(g),[tuple(v.round(1)) for v in g[:12,2:]])
print('DONE')
