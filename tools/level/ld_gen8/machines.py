# BIOME-LAYERS-2, layer 3 for the forest start: war dead, ritual places, scavenger nests, rebel bases, older crash sites. No chance: every kind takes the ground that suits it best. All counts and distances are the Level Designer's guesses
import numpy as np
from scipy.ndimage import map_coordinates
from phenom import mean
CALM,RIT,RITGAP,RITSPECIAL=10,10,1800,10    # degrees; ritual places; m between two; every tenth one looks only inside the special places
NESTS,NESTGAP,BESIDE=12,900,60              # nests, dealt in turns to burning ground, geysers and iron; m between two; m a nest may lie outside the area
BASES,BASEGAP=8,1200; VIEW=(350,600)        # m from the daughter
CRASH,CRASHGAP=8,1500; NEARCRASH=(1200,2000)
SAFE=1000                                   # m round the start with none of these kinds
def sees(up,c,a,ha,T,hb):   # which cells T, hb m over their ground, are in line with a point ha m over cell a
    n=max(60,int(np.hypot(T[:,0]-a[0],T[:,1]-a[1]).max()*c/8)); z0=up[tuple(a)]+ha; z1=up[T[:,0],T[:,1]]+hb; v=np.ones(len(T),bool)
    for q in np.array_split(np.linspace(0,1,n+2)[1:-1],max(1,n//60)):
        i=np.flatnonzero(v)
        if not len(i): break
        Y=a[0]+(T[i,0]-a[0])*q[:,None]; X=a[1]+(T[i,1]-a[1])*q[:,None]; far=(np.hypot(Y-T[i,0],X-T[i,1])>1.5)&(np.hypot(Y-a[0],X-a[1])>1.5); h=map_coordinates(up,[Y,X],order=1,mode='nearest'); v[i]=((h<=z0+(z1[i]-z0)*q[:,None]+.3)|~far).all(0)
    return v
def layer3(d,f,B,O,st,DD,gates):   # d = the land with walks from the new start; f = facts of the land; DD = daughters with 'at' and 'state'; gates = their gate cells
    C=f['C']; L=f['L']; I=np.indices(L.shape); D=lambda a:np.hypot(I[0]-a[0],I[1]-a[1])*C; up=d['up'].astype(float); walk=(d['k']==1)&L&(d['icethick']<=.4)&(d['A']<25e4); R=D(st); nd=np.min([D(q['at']) for q in DD],0); out=[]; st_=f['steep']; sl=mean(d['sl'],L,40,C); safe=R>=SAFE
    def add(kind,i,**k): i=[int(v) for v in i]; out.append(dict(layer=kind,at=i,**k)); return i
    for q,g in zip(DD,gates):   # one field of war dead before each gate: the walkable spot nearest to 150 m out from the gate
        v=np.array(g,float)-q['at']; v/=max(np.hypot(*v),1e-6); a=np.array(g)+v*150/C; w=np.where(walk&(nd>=60),D(a),1e9); i=np.unravel_index(w.argmin(),L.shape); add('war',i,by=q['kind'],off=round(float(w[i])))
    # ritual places: calm, flat, sheltered, natural ground that sees the top of the massif or a daughter within 2.5 km
    T=np.argwhere(L&walk&(st_<=CALM)&safe&(nd>=700)&(f['edge']>=450)); p=d['S']['peak']; top=(int(p[1]/C),int(p[0]/C)); b=np.s_[top[0]-3:top[0]+4,top[1]-3:top[1]+4]; q=np.unravel_index(up[b].argmax(),(7,7)); top=(top[0]-3+q[0],top[1]-3+q[1]); m1=np.zeros(L.shape,bool); m1[tuple(T.T)]=sees(up,C,top,3,T,1.7); m2=np.zeros(L.shape,bool)
    for q in DD:
        u=T[np.hypot(*(T-np.array(q['at'])).T)*C<=2500]
        if len(u): v=sees(up,C,q['at'],20,u,1.7); m2[tuple(u[v].T)]=True
    calm=mean(-st_/CALM+np.minimum(f['shel'],20)/20,L,100,C); R_=[]; info=dict(calm_ha=round(len(T)*C*C/1e4),sees_top_pct=round(float(m1[tuple(T.T)].mean()*100)),sees_daughter_pct=round(float(m2[tuple(T.T)].mean()*100)))
    from scipy.ndimage import distance_transform_edt as EDT
    dsp=EDT(O==0)*C
    for j in range(RIT):
        sp=(j+1)%RITSPECIAL==0; m=(m1|m2)&(np.isin(O,(1,2,3)) if sp else dsp>=100)
        for a in R_: m&=D(a)>=RITGAP*(.7 if sp else 1)
        if not m.any(): continue
        i=np.unravel_index(np.where(m,calm,-1e9).argmax(),L.shape); R_.append(add('ritual',i,sees=[n for n,v in(('massif',m1[i]),('daughter',m2[i])) if v]))
    N_=[]; full=set(); turn=0; hol=-f['rel']/40+f['shel']/20-sl/20
    while len(N_)<NESTS and len(full)<3:
        kind=(1,5,3)[turn%3]; turn+=1
        if kind in full: continue
        m=walk&safe&(sl<=20)&(EDT(O!=kind)*C<=BESIDE)&(nd>=300)
        for a in N_: m&=D(a)>=NESTGAP
        if not m.any(): full.add(kind); continue
        i=np.unravel_index(np.where(m,hol,-1e9).argmax(),L.shape); N_.append(add('nest',i,at_heat=kind))
    V=[]   # old rebel bases: of each daughter the lookout within reach that sees most of her
    ang=np.arange(12)*np.pi/6
    for n,q in enumerate(DD):
        e=D(q['at']); m=walk&safe&(sl<=32)&(e>=VIEW[0])&(e<=VIEW[1])&(up>=up[tuple(q['at'])]+20)&(f['rel']>0); a=np.argwhere(m&(I[0]%2==0)&(I[1]%2==0))
        if not len(a): continue
        a=a[np.argsort(-(up[tuple(a.T)]-.05*e[tuple(a.T)]))[:80]]; Y=np.concatenate([[q['at']],np.stack([q['at'][0]+7*np.sin(ang),q['at'][1]+7*np.cos(ang)],-1)]).round().astype(int); s=[(round(100*float(sees(up,C,i,1.7,Y,10).mean())),-float(e[tuple(i)]),tuple(int(v) for v in i)) for i in a]; b_=max(s)
        if b_[0]>=30: V.append((*b_,n))
    B_=[]; info['daughters_with_a_lookout']=len(V)
    for v in sorted(V,reverse=True):
        if len(B_)<BASES and all(np.hypot(v[2][0]-a[0],v[2][1]-a[1])*C>=BASEGAP for a in B_): B_.append(add('rebel',v[2],over=v[3],share=v[0],away=round(-v[1])))
    # older crash sites: open flat ground. The first within a short trip, then each as far as can be from the start, the daughters and the ones before
    K=[]; ok=walk&(st_<=12)&(f['edge']>=450)&(dsp>=100)&(nd>=600)&safe
    for q in out: ok&=D(q['at'])>=500   # no crash site lies on another mark
    for j in range(CRASH):
        m=ok&(R>=NEARCRASH[0])&(R<=NEARCRASH[1]) if j==0 else ok&(R>=NEARCRASH[1]); e=np.minimum(nd,R); 
        for a in K: e=np.minimum(e,D(a)); m&=D(a)>=CRASHGAP
        if not m.any(): break
        i=np.unravel_index(np.where(m,e if j else calm,-1e9).argmax(),L.shape); K.append(add('crash',i,warm=False))
    if len(K)>1: w=min((q for q in out if q['layer']=='crash' and R[tuple(q['at'])]>=2000),key=lambda q:R[tuple(q['at'])]); w['warm']=True
    return out,info
