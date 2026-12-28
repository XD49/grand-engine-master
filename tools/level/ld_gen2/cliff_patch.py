# LD-CLIFF-1 still, part 1: a 0.5 m patch of seed 1 round the bare-hand way nearest the crash. python cliff_patch.py <out.npz>
from cliff import *; from scipy.ndimage import map_coordinates, gaussian_filter
d=world(1); c=d['cell']; N=d['N']; st=d['start']
z,x=min(d['b'],key=lambda q:d['D'][q]); wx,wz=d['X'][z,x],d['Z'][z,x]; R=170.; st_=.5; g=np.arange(-R,R,st_); U,V=np.meshgrid(g,g)
at=lambda A,X,Z,o=3: map_coordinates(A,[np.atleast_1d(Z/c-.5),np.atleast_1d(X/c-.5)],order=o,mode='nearest')
rel=gaussian_filter(d['rel'],1.0); gz0,gx0=np.gradient(rel,c); n=np.array([at(gx0,wx,wz,1),at(gz0,wx,wz,1)],float).ravel(); n/=np.hypot(*n)   # uphill across the line
X=wx+U*n[1]+V*n[0]; Z=wz-U*n[0]+V*n[1]      # V = uphill, U = along the cliff
H=at(gaussian_filter(d['H'],.6),X,Z); r=at(rel,X,Z)
sd=np.where(r>0,edt(r>0),-edt(r<=0))*st_
def nz(L,k): return field(900+k,X,Z,L)-.5
sd=sd+nz(38,1)*9+nz(13,2)*6+nz(5.5,3)*3.2*(np.abs(U)>9)+nz(5.5,3)*1.0*(np.abs(U)<=9)
# where the way sits on the line in this patch: the row where sd=0 at U=0
def stair(s,faces,run,shelf):   # 0..1 over the climb, centred on s=0
    tot=faces*run+(faces-1)*shelf; t=s+tot/2; o=np.zeros_like(s)
    for i in range(faces): o+=np.clip((t-i*(run+shelf))/run,0,1)/faces
    return o
wall=stair(sd+nz(9,5)*3.4+nz(3.2,9)*1.4,3,1.9,np.clip(1.0+nz(26,6)*5,.05,3))   # the steep wall: ledges come and go
s0=sd-nz(4.5,3)*.6; way=stair(s0,4,4.4,3.0); w=np.clip((11-np.abs(U+nz(20,7)*5))/4,0,1); w=w*w*(3-2*w)
lift=LIFT*(wall*(1-w)+way*w)
flat=np.clip(1-np.abs(sd)/16,0,1)*w      # on the way the land's own slope is taken out, so the shelves lie level
Hs=gaussian_filter(H,12); H=H*(1-.55*flat)+(at(gaussian_filter(d['H'],.6),X-n[0]*sd,Z-n[1]*sd)+np.clip(sd,-16,16)*.25)*.55*flat
rough=(nz(2.6,8)*1.3+nz(1.3,11)*.5)*np.clip(1-np.abs(sd)/11,0,1)*(1-w*.75)
Y=H+lift+rough; print('way at',wx-st[0],wz-st[1],'cliff height near the way',Y[int(R/st_)+36,int(R/st_)]-Y[int(R/st_)-36,int(R/st_)]); np.savez(sys.argv[1],Y=Y.astype('f4'),sd=sd.astype('f4'),w=w.astype('f4'),R=R,st=st_)
