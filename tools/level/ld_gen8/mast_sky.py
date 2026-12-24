# python mast_sky.py <report dir of ld-cliff-test-2> <wide.npz> : metres of a 16 m mast above the skyline (minus: the hill behind it is that much higher), along both walls, seen from the crash; and on the walk to hand way A. Ground numbers only, the rock's edge is checked in mast16.py
import sys,json,csv,numpy as np; R=sys.argv[1]; J=json.load(open(R+'/ground.json')); nx,nz=J['nx'],J['nz']; G=np.fromfile(R+'/ground.bin','<f4').reshape(nz,nx,2)[:,:,0]; D=np.load(sys.argv[2]); bx,bz,bh=D['x'],D['z'],D['H']
def grid(H,x0,z0,cx,x,z): a=np.clip((x-x0)/cx,0,H.shape[1]-1.01); b=np.clip((z-z0)/cx,0,H.shape[0]-1.01); p,q=a.astype(int),b.astype(int); a=a-p; b=b-q; return (H[q,p]*(1-a)+H[q,p+1]*a)*(1-b)+(H[q+1,p]*(1-a)+H[q+1,p+1]*a)*b
def h(x,z): i=(x>J['x0'])&(x<J['x0']+J['cell']*(nx-1))&(z>J['z0'])&(z<J['z0']+J['cell']*(nz-1)); return np.where(i,grid(G,J['x0'],J['z0'],J['cell'],x,z),grid(bh,bx[0],bz[0],bx[1]-bx[0],x,z))
def over(e,q,m=16.,near=6):
    e,q=np.array(e,float),np.array(q,float); y=float(h(*[np.array([v]) for v in e])[0])+1.7; v=q-e; r=np.hypot(*v); v=v/r; s=np.arange(r+near,3000,6.); t=(h(e[0]+v[0]*s,e[1]+v[1]*s)-y)/s; k=t.argmax(); return float(h(np.array([q[0]]),np.array([q[1]]))[0])+m-(y+t[k]*r),float(s[k]-r)
P=[p for p in csv.DictReader(open(R+'/pieces.csv')) if p['row']=='1' and 'Snow' not in p['file'] and 'Cone' not in p['file'] and 'Skirt' not in p['file']]; o=None
for p in P:
    t=np.radians(float(p['turn'])); f=np.array((np.sin(t),np.cos(t))); f=-f if f[1]>0 else f; q=np.array((float(p['x']),float(p['z'])))-f*10; v,d=over((0,0),q); print(p['stretch'],p['column'],p['file'][:16],'at',q.round(),'from the crash: mast over the hill behind %.1f m, hill %.0f m behind; mast needed for 3 m of sky %.0f m'%(v,d,16-v+3))
    if p['file']=='Cliff_Hand_A1': s=np.array((f[1],-f[0])); o=q; oo=[q+s*u for u in(-5.5,5.5)]; foot=np.array((float(p['x']),float(p['z'])))+f*10
for k,q in zip(('one side','other side'),oo): print(k,[(int(a),round(over(foot*a/np.hypot(*foot),q)[0],1)) for a in range(0,171,10)])
