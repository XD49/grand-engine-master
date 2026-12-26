# LD-FORTRESS-1: does the mother's rail reach the gate of every daughter that stands? python daughter_rail.py <counts folder> <foundry folder> <out> <seed> <case> <split>
# The line ends 60 m outside her rail gate, where the count's own track begins. Rules of FOUNDRY-RULES-1 lines 20-23: up to 25 %, cuts and pylons up to 25 m, 250 m from home
import sys,json; _r=sys.argv; from daughter_place import *; import foundry; from foundry import *; foundry.RAIL='25'
s=int(_r[4]); d=field('n',s); c=d['cell']; J=json.load(open(f'{_r[1]}/f{s}.json'))[_r[5]][_r[6]]['pick']; gate=tuple(json.load(open(f'{_r[2]}/f{s}.json'))['gate']); L_=(compounds(),fortresses()); ln=linetree(d,gate); e={};most={};seen={}; from biomes12 import RING; from scipy.ndimage import binary_fill_holes as BF,binary_dilation as BD; INS=np.zeros(d['L'].shape,bool); want={}
for p in J:
    b,z,x,_,fo,w=p[:6]; n=seen.get(b,0); seen[b]=n+1; q=L_[fo][w]['track'][-1][0]; a=(int(z+q[0]),int(x+q[1])); k=b*100+n; e[k]=a; u=L_[fo][w]['track']; u=u[0][0]-u[-1][0]; want[a]=np.arctan2(u[0],u[1]); m_=np.zeros_like(INS); m_[tuple((np.array([z,x])+L_[fo][w]['wall']).T)]=True; INS|=BF(BD(m_,np.ones((3,3)))); v=ln((z,x)); v=ln(a) if v is None else v
    most[k]=(float(np.hypot(*np.diff(v,axis=0).T).sum()*c) if v is not None else 1.6*float(np.hypot(z-gate[0],x-gate[1])*c))+300
old=foundry.track
def walled(d,heart=None):   # no line runs through a daughter, and it comes to her gate from outside, within 45 degrees of her own track
    n,c_,st,I,R,Cc,W,Gr=old(d,heart); f=lambda i:np.divmod(i//16,n); z,x=f(R); a,b=f(Cc); w=lambda z,x:INS[(z*st+1.5).astype(int),(x*st+1.5).astype(int)]; bad=np.zeros(len(R),bool)
    for q in np.linspace(0,1,7): bad|=w(z+(a-z)*q,x+(b-x)*q)
    go=np.array([np.arctan2(dz,dx) for dx,dz in RING]); 
    for (ez,ex),h in want.items(): near=(np.abs(a-ez//st)<=2)&(np.abs(b-ex//st)<=2); bad|=near&(np.cos(go[Cc%16]-h)<.7)
    return n,c_,st,I,R[~bad],Cc[~bad],W[~bad],Gr[~bad]
foundry.track=walled
R=rails25(d,gate,e,most); json.dump({str(k):dict(fort=[p[4] for p in J if p[0]==k//100][k%100],climb=R[k]['climb'] if k in R else None,line=R[k]['line'] if k in R else None) for k in e},open(f'{_r[3]}/r{s}.json','w')); print(s,len(R),'of',len(e),{t:sum(v['climb']==t for v in R.values()) for t in(.06,.1,.15,.25)},'none:',[k for k in e if k not in R])
