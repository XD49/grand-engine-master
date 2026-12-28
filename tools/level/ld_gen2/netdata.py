import numpy as np, struct, os
DATA=os.environ.get('LDGEN2_DATA','out')
from scipy.ndimage import map_coordinates
def load(f):
    b=open(DATA+'/'+f.split('/')[-1],'rb').read(); N,cell,has,sx,sz,out=struct.unpack_from('<ififfi',b,0); o=24; a=[]
    for _ in range(3): a.append(np.frombuffer(b,'<f4',N*N,o).reshape(N,N)); o+=N*N*4
    nj,=struct.unpack_from('<i',b,o); o+=4; J=[]
    for _ in range(nj): J.append(struct.unpack_from('<fffi',b,o)); o+=16
    nr,=struct.unpack_from('<i',b,o); o+=4; R=[]
    for _ in range(nr):
        c,fr,to=struct.unpack_from('<iii',b,o); o+=12; R.append((fr,to,np.frombuffer(b,'<f4',c*4,o).reshape(c,4))); o+=c*16
    return dict(N=N,cell=cell,start=(sx,sz),out=out,H=a[0],W=a[1],A=a[2],J=J,R=R)
def hat(d,x,z,f='H'):
    return map_coordinates(d[f],[np.asarray(z)/d['cell']-.5,np.asarray(x)/d['cell']-.5],order=1,mode='reflect')
if __name__=='__main__':
    for s in range(1,9):
        d=load(f'out/live_{s}.bin'); sx,sz=d['start']; W=d['N']*d['cell']
        g=np.arange(-5000,5001,64.); X,Z=np.meshgrid(sx+g,sz+g); D=np.hypot(X-sx,Z-sz); h=hat(d,X,Z)
        m=np.where((D<=4000)&(D>=500),h,-9e9); k=np.unravel_index(m.argmax(),m.shape); px,pz=X[k],Z[k]
        q=np.arange(-64,65,8.); QX,QZ=np.meshgrid(px+q,pz+q); hh=hat(d,QX,QZ); k=hh.argmax(); px,pz,ph=QX.flat[k],QZ.flat[k],hh.flat[k]
        h0=float(hat(d,[sx],[sz])[0]); dist=np.hypot(px-sx,pz-sz); ux,uz=(sx-px)/dist,(sz-pz)/dist
        t=np.arange(0,min(dist-300,900)+.1,8.); hs=hat(d,px+ux*t,pz+uz*t); i=hs.argmin()
        x,z=px+ux*t[i],pz+uz*t[i]
        print(s,f'start {sx:.0f},{sz:.0f} h {h0:.0f} peak {px:.0f},{pz:.0f} h {ph-h0:.0f} over spawn, {dist:.0f} m; seat {np.hypot(x-sx,z-sz):.0f} m, {ph-hs[i]:.0f} below; seat {x:.0f},{z:.0f}','OUTSIDE' if not(0<x<W and 0<z<W) else 'inside', 'peak outside' if not(0<px<W and 0<pz<W) else '')
