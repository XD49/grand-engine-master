# blender -b --factory-startup -P holes.py -- <report dir> <out.npz> : looks at the test stretch from many places in front and keeps every ray that finds snow ground or sky where rock should be. After test1_still.py (same scene)
import sys,os; A=sys.argv; i=A.index('--'); src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'test1_still.py'),encoding='utf8').read(); src=src[:src.index("sc.render.engine=")]; OUT=A[i+2]; exec(compile(src,'scene','exec'))
P=[p for p in csv.DictReader(open(R+'/pieces.csv'))]; bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); res=[]; n=0
for o in list(bpy.data.objects):
    if o.name.startswith('man'): bpy.data.objects.remove(o)
bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get()
first=[p for p in P if p['row']=='1' and 'Snow' not in p['file'] and 'Cone' not in p['file'] and 'Skirt' not in p['file']]
for p in first:
    x,z,y,t=float(p['x']),float(p['z']),float(p['height']),math.radians(float(p['turn'])); f=np.array((math.sin(t),math.cos(t))); s=np.array((f[1],-f[0]))   # f = out of the wall
    if f[1]>0: f=-f
    for dist in (12,30,60):
        for side in (-40,-15,0,15,40):
            e=np.array((x,z))+f*dist+s*side; E_=Vector((e[0],e[1],h(*e)+1.7))
            for u in np.arange(-4,4,.2):
                for k in np.arange(1.,23.,.4):
                    b=2.*int(k//8); q=np.array((x,z))+s*u-f*b; T_=Vector((q[0],q[1],y+k)); d=(T_-E_).normalized(); n+=1; hit,loc,nor,idx,ob,_=sc.ray_cast(dg,E_,d)
                    if hit and ob.name!='ground': continue
                    if hit and ((loc.x-x)*-f[0]+(loc.y-z)*-f[1]<3 or loc.z<y+.5): continue   # a bank or the foot in front, not a hole
                    if not any((lambda H:H[0] and H[4].name!='ground' and 'Snow' not in H[4].name)(sc.ray_cast(dg,E_,(Vector((q[0],q[1],y+v))-E_).normalized())) for v in np.arange(k+.4,25,.4)): continue   # nothing but sky above it: the jagged top edge
                    res.append((*E_,*T_,int(p['column']),1 if hit else 0,0 if p['stretch']=='West' else 1,k,u,*(loc if hit else (0,0,0)),dist,side))
np.savez(OUT,r=np.array(res),n=n); print('RAYS',n,'BAD',len(res))
