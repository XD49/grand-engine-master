# blender -b --factory-startup -P mast16.py -- <report dir> <out.json> : for a 16 m mast at 12 places behind the edge beside hand way A: metres hidden, and metres that stand against the sky and not against the hill, from the crash, from 100 m and from the foot. The land behind is the generator's, wider than the test ground beside hand way A shows from the crash, past Art's rock and cap
import sys,os; A=sys.argv; i=A.index('--'); src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'test1_still.py'),encoding='utf8').read(); src=src[:src.index("sc.render.engine=")]; OUT=A[i+2]; exec(compile(src,'scene','exec'))
p=[p for p in csv.DictReader(open(R+'/pieces.csv')) if p['file']==os.environ.get('HAND','Cliff_Hand_A1')][0]; t=math.radians(float(p['turn'])); f=np.array((math.sin(t),math.cos(t))); f=-f if f[1]>0 else f; s=np.array((f[1],-f[0])); o=np.array((float(p['x']),float(p['z']))); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); res=[]
D=np.load(os.environ['CUTW']); bx,bz,bh=D['x'],D['z'],D['H']   # the wide land, metres from the crash, heights over it
def far(x,z):
    a=np.clip((x-bx[0])/(bx[1]-bx[0]),0,len(bx)-1.01); c_=np.clip((z-bz[0])/(bz[1]-bz[0]),0,len(bz)-1.01); p,q=a.astype(int),c_.astype(int); a=a-p; c_=c_-q; return (bh[q,p]*(1-a)+bh[q,p+1]*a)*(1-c_)+(bh[q+1,p]*(1-a)+bh[q+1,p+1]*a)*c_
def skyline(E,q):   # angle of the highest land behind the mast, seen from E
    v=np.array((q[0]-E.x,q[1]-E.y)); r=np.hypot(*v); v/=r; s=np.arange(r+6,2600,6.); X_,Z_=E.x+v[0]*s,E.y+v[1]*s; y=np.array([h(x,z) if J['x0']<x<J['x0']+J['cell']*(nx-1) and J['z0']<z<J['z0']+J['cell']*(nz-1) else -99 for x,z in zip(X_,Z_)]); y=np.maximum(y,np.where((X_>bx[0])&(X_<bx[-1])&(Z_>bz[0])&(Z_<bz[-1]),far(X_,Z_),-99)); k=np.argmax((y-E.z)/s); return (y[k]-E.z)/s[k],float(s[k])
for b in (8.5,14):
    for u in (-12,-10,-8,8,10,12):
        q=o+s*u-f*b; g=h(*q); rec=dict(behind=b,side=u,x=float(q[0]),z=float(q[1]),foot=float(g),stay=float(h(*(q+s*np.sign(u)*15))-g),back=float(h(*(q-f*15))-g))
        for name,e in (('crash',(0,0)),('100m',tuple(o*.45)),('50m',tuple(o*.73))):
            E_=Vector((e[0],e[1],(h(*e) if e[1]>110 else far(np.array([e[0]]),np.array([e[1]]))[0])+1.7)); low=16.
            for k in np.arange(0,16.01,.2):
                T_=Vector((q[0],q[1],g+k)); d=T_-E_; hit,*_=sc.ray_cast(dg,E_,d.normalized(),distance=d.length-.05)
                if not hit: low=float(k); break
            m,sd=skyline(E_,q); r=math.hypot(q[0]-E_.x,q[1]-E_.y); sky=E_.z+m*r-g; rec[name]=(round(low,1),round(16-max(low,sky,0),1),round(sd-r))
        res.append(rec); print('MAST',b,u,'stay %.1f back %.1f'%(rec['stay'],rec['back']),{k:rec[k] for k in('crash','100m','50m')})
json.dump(res,open(OUT,'w'))
