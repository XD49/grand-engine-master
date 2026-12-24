# python mast_foot.py <report dir of ld-cliff-test-2> : how far the ground drops under the mast's snow foot (9.3 x 10 m, and its steel 4 x 4 m), by how far to the side of the notch it stands
import sys,json,csv,numpy as np; R=sys.argv[1]; J=json.load(open(R+'/ground.json')); nx,nz=J['nx'],J['nz']; G=np.fromfile(R+'/ground.bin','<f4').reshape(nz,nx,2)[:,:,0]
def h(x,z): a=(x-J['x0'])/J['cell']; b=(z-J['z0'])/J['cell']; p,q=a.astype(int),b.astype(int); a=a-p; b=b-q; return (G[q,p]*(1-a)+G[q,p+1]*a)*(1-b)+(G[q+1,p]*(1-a)+G[q+1,p+1]*a)*b
for w in 'AB':
    p=[p for p in csv.DictReader(open(R+'/pieces.csv')) if p['file']==f'Cliff_Hand_{w}1'][0]; t=np.radians(float(p['turn'])); f=np.array((np.sin(t),np.cos(t))); f=-f if f[1]>0 else f; s=np.array((f[1],-f[0])); o=np.array((float(p['x']),float(p['z']))); sg=1 if w=='A' else -1
    for b in(8.5,10,12,14):
        r=[]
        for u in(5.5,8,10,12):
            q=o+s*u*sg-f*b; g=h(q[:1],q[1:])[0]; d=[]
            for m in(4.65,2):
                a,c=np.meshgrid(np.arange(-m,m+.1,.25),np.arange(-min(m,b-7.2),m+.1,.25)); d.append(float((h(q[0]+s[0]*a-f[0]*c,q[1]+s[1]*a-f[1]*c)-g).min()))
            r.append(f'{u} m aside: snow {d[0]:.1f} steel {d[1]:.1f}')
        print(w,'behind',b,r)
