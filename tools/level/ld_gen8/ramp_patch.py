# LD-MAP8-1 still, part 1: a 0.5 m patch of seed 5 round its highest ramp (33 m), before and after. python ramp_patch.py <out.npz>
from fan import *; from scipy.ndimage import gaussian_filter
d=load8('m','5'); o,big,z=ramps(d); r=max((r for r in o if r['steep']<=70),key=lambda r:r['steep']); _,tops=build(d,r,5); t=max(tops,key=lambda t:t[3]); c=d['cell']; x0,z0,h0,rise=t
q=r['path']; X1,Z1=d['X'].ravel()[q],d['Z'].ravel()[q]; near=np.argmin(np.hypot(X1-x0,Z1-z0)); hq=d['H'].ravel()[q]; 
at=lambda A,X,Z,o=3: map_coordinates(A,[Z/c-.5,X/c-.5],order=o,mode='nearest')
# downhill: the side of the way that ends low; mean direction of the 60-140 m ring's lowest ground
an=np.radians(np.arange(0,360,3)); low=[np.mean([at(d['H'],np.array([x0+R*np.cos(a)]),np.array([z0+R*np.sin(a)]),1)[0] for R in(50,80,110,140)]) for a in an]; a=an[int(np.argmin(low))]; n=np.array([np.cos(a),np.sin(a)])
R=260.; st=.5; g=np.arange(-R,R,st); U,V=np.meshgrid(g,g); f=60.                 # V = back uphill, U across; the top sits at V=+f
X=x0+n[0]*(f-V)-n[1]*U; Z=z0+n[1]*(f-V)+n[0]*U
B=at(gaussian_filter(np.maximum(d['H'],d['ice']),.55),X,Z); gz,gx=np.gradient(B,st); sl=np.degrees(np.arctan(np.hypot(gx,gz))); k=np.clip((sl-14)/18,0,1); k=gaussian_filter(k,8)
N=lambda s,L:noise(s,X,Z,L)
B=B+N(11,34)*1.1+N(12,15)*.45*(1+k)+k*(N(13,7)*.75+np.abs(N(14,11))*-1.5+N(15,3)*.28)+N(16,2.2)*.05
F=fan(X,Z,(x0,z0,h0),rise,5); rr=np.hypot(X-x0,Z-z0); ang=np.arctan2(Z-z0,X-x0)-a; ang=(ang+np.pi)%(2*np.pi)-np.pi; Ln=length(rise)
# old stream beds: shallow, wandering, starting at the top; low banks beside them
def bed(a0,wob,w,dep,seed):
    p=ang-a0-wob*noise(seed,rr,rr*0+3.,46.)-.4*wob*noise(seed+1,rr,rr*0+7.,17.); y=p*np.maximum(rr,14); W=w*(.7+rr/Ln*.9); f=np.clip(rr/12,0,1)*np.clip((Ln*1.25-rr)/50,0,1); return f*(-dep*np.exp(-(y/W)**2)+dep*.42*np.exp(-((np.abs(y)-W*2.)/(W*.8))**2))
F=F+bed(.32,.34,3.6,1.5,31)+bed(-.42,.30,3.0,1.1,35)+bed(-.05,.42,2.2,.6,39)+N(21,26)*.75*np.clip(rr/40,0,1)+N(22,9)*.24+N(23,3.2)*.07
kk=2.2+1.3*N(24,30); A=np.where(F>B-kk*3,np.maximum(B,F)+np.maximum(kk-np.abs(F-B),0)**2/(4*kk),B)
ab=A-B; on=ab>.6; ss=gaussian_filter(A,10); gz,gx=np.gradient(ss,st); s2=np.degrees(np.arctan(np.hypot(gx,gz)))
# the sled's line: easiest way from the foot to the pass over 5 m squares
m=10; Q=ss[::m,::m]; nn=Q.shape[0]; S2=s2[::m,::m]; D2=dict(N=nn,cell=st*m); hh=Q.ravel(); 
def wt(p,q,L): t=np.abs(hh[q]-hh[p])/L; return L*(1+40*np.maximum(t-.16,0)*10+np.where(S2.ravel()[q]>19,30,0)+3*t)
i=lambda u,v:int((v+R)/(st*m))*nn+int((u+R)/(st*m)); _,pr=dijkstra(graph(D2,wt),indices=i(-92,f-Ln*.98),return_predecessors=True); p=path(pr,i(0,f+18)); pu,pv=(p%nn)*st*m-R,(p//nn)*st*m-R
sg=np.degrees(np.arctan(np.abs(np.diff(hh[p]))/np.hypot(np.diff(pu),np.diff(pv)))); print('top',x0,z0,'rise',rise,'fan length',Ln,'added max',ab.max(),'area ha',on.sum()*st*st/1e4,'| fan slope p50 %.0f p90 %.0f p99 %.0f'%tuple(np.percentile(s2[on&(rr<Ln)],[50,90,99])),'| way: length %.0f, steepest 5 m step %.1f deg, mean %.1f'%(np.hypot(np.diff(pu),np.diff(pv)).sum(),sg.max(),sg.mean()),'| before, straight down: steepest %.0f'%sl[int((f-60+R)/st):int((f+5+R)/st),int(R/st)].max())
np.savez(sys.argv[1],B=B.astype('f4'),A=A.astype('f4'),R=R,st=st,f=f,Ln=Ln,pu=pu,pv=pv,on=on)
