# LD-FOUNDRY-1: the holy foundry on the 12 km land. The mother's wall, the front in the main valley, the daughters' state, the lines, the ring, the sites. No chance: the same land always gives the same places
# LDGEN2_DATA=<lands> python foundry.py <biome cache> <out folder> <seeds...>   writes f<seed>.json and f<seed>.npz
import sys,json; _f=sys.argv; sys.argv=[_f[0]]; import numpy as np, cross; from biomes12 import *; from eight import way,PLACES,sector; from landform import forms; from eight_sight import rays; from scipy.spatial import cKDTree; from scipy.sparse.csgraph import dijkstra; from scipy.sparse import coo_matrix
from eight import dam,MOUTH,TOPWALL   # the wall, shared with the place picker
sys.argv=_f
KILL=(.45,600,900); LAST=250; WIDE_=450; OVER=45   # kill ground: share of the way gate to start, least and most m; the oldest trench lies this far inside the start; the front reaches this far to each side and this far up from the valley's line, m
ACTIVE=4000   # m on foot from the start: nearer sleeps, farther runs
RINGIN=500; MAST=200; GRADE=.06; HUBS=(0,300,600,900,1200,1500,1800,2100); STOP=(60,150,300,500,750,1000,1500,2200,3200); WORK=float(__import__("os").environ.get("WORK",8))   # the ring of masts, m inside the edge; m between masts; the two steepest rails tried; deepest cut and highest pylon, m
# code: (name, size, radius m). 1xx = the front, 2xx = human scenes, 3xx = machine sites, 4xx = rare
SITE_={101:('Wall and breach','great',0),102:('Kill ground','front',0),103:('Trench 3, the newest','front',0),104:('Trench 2','front',0),105:('Trench 1, the oldest','front',0),106:('Old town','base',210),107:('Staging ground','base',230),108:('Ridge battery','post',70),
 201:('Dead at the wire gap','post',110),202:('Field hospital','post',90),203:('Dead column of war machines','post',120),204:('Trench facing backwards','post',110),205:('Camp round dead fires','post',80),206:('Line of the retreat','post',130),
 301:('Machine base','base',150),302:('Relay post','post',55),303:('Sleeping post','post',70),401:('Hot vent field','rare',200),402:('Aircraft graveyard','rare',260),403:('Big frozen lake','rare',300)}
def xy2cell(d,x,z): c=d['cell']; return int(np.clip(z/c,0,d['n']-1)),int(np.clip(x/c,0,d['n']-1))
def walkfrom(d,i,block=None):   # metres on foot from a spot, and the way back
    cross.C=d['cell']; foot=(d['sl']<=42)&d['L']; foot=foot&~block if block is not None else foot
    if not foot[i]: a=np.argwhere(foot); i=tuple(a[np.hypot(*(a-np.array(i)).T).argmin()])
    e=dict(d,i=tuple(int(v) for v in i)); 
    if block is not None: e['sl']=np.where(block,89.,d['sl'])
    t,k=cross.walkdist(e); return np.where(k==1,t,np.inf),e['i']
CLIMB=(.06,.10,.15,.25); DEEP=float(__import__('os').environ.get('DEEP',25)); RAIL=__import__('os').environ.get('RAIL','25')   # LEAD'S PICK, not decided: the rail climbs up to 25 % and starts at the gate. RAIL=6 lays the other one, at the outpost trains' grade with stations short of the daughters
REACH=800   # how far a daughter's patrols go, m: a working figure
HOMEGAP=250   # the rail keeps this far from home if it can, m
SIDES=(40,80,120)   # sides of the square a works could stand on, m
SHORE=200   # Still Lake's daughter stands on the dry shore, in the place or up to this far beside it, m
def works(d,B,k,b,spot):   # where a works stands in its place: the flattest square of 80 m, dry, on foot, not far from the middle. And how flat the best square of each size is
    c=d['cell']; H=d['H']; m=(B==b)&d['L']; m=m if b!=18 else (EDT(~m)*c<=SHORE)&d['L']&((B==b)|(B<17)|~np.isin(B,[*PLACES,50])); firm=d['icethick']<=.4; dry=m&firm&(k==1); o={}; at=None; zz,xx=np.indices(m.shape); far=np.hypot(zz-spot[0],xx-spot[1])*c
    for w in SIDES:
        q=int(round(w/c))|1; step=maximum_filter(H,q)-minimum_filter(H,q); whole=uniform_filter((m&firm).astype('f4'),q); ok=dry&(whole>=.9); o['kept' if w==80 else f'kept{w}']=bool(ok.any()); ok=ok if ok.any() else dry&(whole>=whole[dry].max()-.02) if dry.any() else dry; v=np.where(ok,step+.01*far,np.inf); i=np.unravel_index(v.argmin(),m.shape); o[w]=round(float(step[i]),1) if np.isfinite(v[i]) else None
        if w==80 and np.isfinite(v[i]): at=[int(i[0]),int(i[1])]
    return at or [int(v) for v in spot],o
def linetree(d,i):   # the masts' line: from the gate to everywhere, along the ground a man can walk, but it does not mind height much and takes the open valley
    foot=reach((d['sl']<=42)&d['L'],d['i']); cross.C=d['cell']; ix,no,r,c,w=cross.edges(foot,uniform_filter(d['H'],5)); D,P=dijkstra(coo_matrix((w,(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[tuple(i)],return_predecessors=True)
    def line(e):
        a=np.argwhere(foot[max(0,e[0]-40):e[0]+41,max(0,e[1]-40):e[1]+41])+(max(0,e[0]-40),max(0,e[1]-40)); j=no[tuple(a[np.hypot(*(a-np.array(e)).T).argmin()])]; q=[j]
        if not np.isfinite(D[j]): return None
        while P[q[-1]]>=0: q.append(P[q[-1]])
        return np.stack(np.divmod(ix[q],d['n']),-1)
    return line
def rails(d,line,ends,most):   # ONE system at the player's train grades: no metre steeper than GRADE, cuts and pylons of WORK m at most. It starts at the first spot down the valley from the gate where it works best, and ends at a station as near each daughter as it can come
    n,c,st,I,R,Cc,W,Gr=track(d); N=n*n*16; G=GRADE; hz,hx=np.divmod(np.arange(n*n),n); cz,cx=hz*st+1,hx*st+1; hm=np.hypot(cz-d['i'][0],cx-d['i'][1])*d['cell']<HOMEGAP; foot=np.isfinite(np.where(d['k']==1,d['t'],np.inf))[cz,cx]; f=lambda i:(min(n-1,int(i[0])//st),min(n-1,int(i[1])//st)); best=None; seen=set()
    dist={b:np.where(foot,np.hypot(cz-h[0],cx-h[1])*d['cell'],np.inf) for b,h in ends.items()}
    def path(P,e):
        q=[e]
        while P[q[-1]]>=0 and P[q[-1]]!=N: q.append(int(P[q[-1]]))
        return q
    def test(q):
        z,x=np.divmod(np.array(q[::-1])//16,n); X=(x*st+1.5)*d['cell']; Z=(z*st+1.5)*d['cell']; l=np.r_[0,np.cumsum(np.hypot(np.diff(X),np.diff(Z)))]
        L=np.arange(0,l[-1]+1,10.); y=map_coordinates(d['H'],[np.interp(L,l,Z)/d['cell']-.5,np.interp(L,l,X)/d['cell']-.5],order=1); a,u=y-G*L,y+G*L; work=max((np.maximum.accumulate(-a)+a).max(),(np.maximum.accumulate(u)-u).max())/2
        return work,L,y,l,X,Z
    def run(hub,LESS,used,only,Ks):
        o={}
        for K in Ks:
            go=np.unique(np.concatenate([int(I[min(n-1,f(hub)[0]+u),min(n-1,f(hub)[1]+v)])*16+np.arange(16) for u in(-2,0,2) for v in(-2,0,2)])); r=np.r_[R,np.full(len(go),N)]; q=np.r_[Cc,go]; w=np.r_[W*np.where(used[R//16]&used[Cc//16],LESS,1)*np.where(hm[Cc//16],8,1)*(1+K*np.maximum(0,Gr-G*.8)/G),np.full(len(go),1e-3)]; D,P=dijkstra(coo_matrix((w,(r,q)),shape=(N+1,)*2).tocsr(),directed=True,indices=N,return_predecessors=True); D=D[:N].reshape(-1,16); e_=D.argmin(1); Dm=D.min(1)
            for b in only:
                for lo,hi in zip((0,)+STOP,STOP):
                    if b in o and lo>=o[b][0]: break
                    m=np.flatnonzero((dist[b]>=lo)&(dist[b]<hi)&np.isfinite(Dm))
                    if not len(m): continue
                    hit=None
                    for j in m[np.argsort(Dm[m])[np.unique(np.linspace(0,len(m)-1,min(len(m),60)).astype(int))]]:
                        q=path(P,int(j)*16+int(e_[j])); 
                        if len(q)<4: continue
                        v=test(q); 
                        if v[0]<=WORK and v[1][-1]<=3*most[b] and (hit is None or dist[b][j]<hit[0]): hit=(float(dist[b][j]),q,v)
                    if hit: 
                        if b not in o or hit[0]<o[b][0]: o[b]=hit
                        break
        return o
    dl=np.r_[0,np.cumsum(np.hypot(*np.diff(line,axis=0).T))*d['cell']]
    for down in HUBS:
        if down>dl[-1]: break
        hub=[int(round(float(np.interp(down,dl,line[:,k])))) for k in(0,1)]
        if np.hypot(hub[0]-d["i"][0],hub[1]-d["i"][1])*d["cell"]<HOMEGAP: continue
        o=run(hub,1,np.zeros(n*n,bool),list(ends),(8,40)); cost=sum(o[b][0] if b in o else 6000. for b in ends)+.5*down
        if best is None or cost<best[0]: best=(cost,down,hub,o)
    _,down,hub,o=best; used=np.zeros(n*n,bool); out={}
    for b in sorted(ends,key=lambda b:len(o[b][1]) if b in o else 9e9):   # then one line after another, the near ones first; a later line rides on a bed that is already there
        v=run(hub,.4,used,[b],(8,40,200)).get(b); v=o.get(b) if v is None or (b in o and v[0]>o[b][0]+150) else v
        if v is None: continue
        far,q,(work,L,y,l,X,Z)=v; y_,x_=np.divmod(np.array(q)//16,n)
        for u in(-1,0,1):
            for u2 in(-1,0,1): used[np.clip(y_+u,0,n-1)*n+np.clip(x_+u2,0,n-1)]=True
        lo=np.minimum(np.minimum.accumulate((y+G*L)[::-1])[::-1]-G*L,np.minimum.accumulate(y-G*L)+G*L); hi=np.maximum(np.maximum.accumulate(y+G*L)-G*L,np.maximum.accumulate((y-G*L)[::-1])[::-1]+G*L); up=(lo+hi)/2; w_=np.abs(up-y).max(); g_=np.abs(np.diff(up)).max()/10; assert w_<=WORK+1e-6 and g_<=G+1e-6
        cut=[int((up-y).argmax()),int((y-up).argmax())]; br=[[round(float(np.interp(L[j],l,V)/d['cell']-.5),1) for V in(Z,X)] for j,m in zip(cut,((up-y).max(),(y-up).max())) if m>2]
        out[b]=dict(km=round(float(L[-1]/1000),2),station=round(far),worst=round(float(g_*100),1),work=round(float(w_),1),cut_pct=round(float((y-up>.5).mean()*100)),pylon_pct=round(float((up-y>.5).mean()*100)),broken=br,line=[[round(float(v),1),round(float(w),1)] for v,w in zip(Z/d['cell']-.5,X/d['cell']-.5)])
    return down,hub,out
def rails25(d,i,ends,most):   # from the gate to each daughter: first at 6 %, then at 10 %, with cuts and pylons of DEEP m or less. One search each, so lines that go the same way share a bed
    n,c,st,I,R,Cc,W,Gr=track(d); N=n*n*16; f=lambda i:(min(n-1,i[0]//st),min(n-1,i[1]//st)); o={}; part={}; used=np.zeros(n*n,bool); hz,hx=np.divmod(np.arange(n*n),n); hm=np.hypot((hz*st+1.5)-d['i'][0],(hx*st+1.5)-d['i'][1])*d['cell']<HOMEGAP   # a later line rides on a bed that is already there
    for G in CLIMB:
        for K,LESS in((8,.4),(8,1),(40,.4),(40,1),(200,1)):
            if len(o)==len(ends): return o
            go=np.unique(np.concatenate([int(I[min(n-1,f(i)[0]+u),min(n-1,f(i)[1]+v)])*16+np.arange(16) for u in(-2,0,2) for v in(-2,0,2)])); r=np.r_[R,np.full(len(go),N)]; q=np.r_[Cc,go]; w=np.r_[W*np.where(used[R//16]&used[Cc//16],LESS,1)*np.where(hm[Cc//16],8,1)*(1+K*np.maximum(0,Gr-G*.8)/G),np.full(len(go),1e-3)]; D,P=dijkstra(coo_matrix((w,(r,q)),shape=(N+1,)*2).tocsr(),directed=True,indices=N,return_predecessors=True)
            for b,h in ends.items():
                if b in o: continue
                z,x=f(h); k=2; zz,xx=np.mgrid[max(0,z-k):z+k+1,max(0,x-k):x+k+1]; e=(I[np.minimum(zz,n-1),np.minimum(xx,n-1)].ravel()[:,None]*16+np.arange(16)).ravel(); e=int(e[D[e].argmin()])   # within 60 m of its heart
                if not np.isfinite(D[e]): continue
                q=[e]
                while P[q[-1]]>=0 and P[q[-1]]!=N: q.append(int(P[q[-1]]))
                z,x=np.divmod(np.array(q[::-1])//16,n); X=(x*st+1.5)*d['cell']; Z=(z*st+1.5)*d['cell']; l=np.r_[0,np.cumsum(np.hypot(np.diff(X),np.diff(Z)))]
                if len(l)<4: continue
                L=np.arange(0,l[-1]+1,10.); y=map_coordinates(d['H'],[np.interp(L,l,Z)/d['cell']-.5,np.interp(L,l,X)/d['cell']-.5],order=1); a,u=y-G*L,y+G*L; work=np.maximum(np.maximum.accumulate(np.maximum.accumulate(-a)+a),np.maximum.accumulate(np.maximum.accumulate(u)-u))/2; m=int((work<=DEEP).sum()); full=bool(m==len(L) and L[-1]<=2.2*most[b]); share=m/len(L)
                if not full and (G<CLIMB[-1] or (b in part and part[b][0]>=share)): continue
                m=min(m,int(2.2*most[b]/10)); L,y=L[:m],y[:m]; lo=np.minimum(np.minimum.accumulate((y+G*L)[::-1])[::-1]-G*L,np.minimum.accumulate(y-G*L)+G*L); hi=np.maximum(np.maximum.accumulate(y+G*L)-G*L,np.maximum.accumulate((y-G*L)[::-1])[::-1]+G*L); up=(lo+hi)/2; w_=np.abs(up-y).max(); assert w_<=DEEP+1e-6 and (m<2 or np.abs(np.diff(up)).max()<=10*G+1e-6),(b,w_)
                e_=l<=L[-1]+15; v=dict(climb=G,steep_pct=round(float((np.abs(np.diff(up))>1.0).mean()*100)) if m>1 else 0,km=round(float(L[-1]/1000),2),full=full,lift_km=0. if full else round(float(np.hypot(*(np.array(h)-(Z[e_][-1]/d['cell']-.5,X[e_][-1]/d['cell']-.5)))*d['cell']/1000),2),work=round(float(w_),1),cut_pct=round(float((y-up>.5).mean()*100)),pylon_pct=round(float((up-y>.5).mean()*100)),broken=[[round(float(np.interp(L[j],l,V)/d['cell']-.5),1) for V in(Z,X)] for j,m_ in((int((up-y).argmax()),(up-y).max()),(int((y-up).argmax()),(y-up).max())) if m_>2],station=0 if full else round(float(np.hypot(*(np.array(h)-(Z[e_][-1]/d['cell']-.5,X[e_][-1]/d['cell']-.5)))*d['cell'])),line=[[int(v),int(w)] for v,w in zip(Z[e_]/d['cell']-.5,X[e_]/d['cell']-.5)])
                if full:
                    o[b]=v; part.pop(b,None); y_,x_=np.divmod(np.array(q)//16,n)
                    for u in(-1,0,1):
                        for u2 in(-1,0,1): used[np.clip(y_+u,0,n-1)*n+np.clip(x_+u2,0,n-1)]=True
                else: part[b]=(share,v)
    o.update({b:v[1] for b,v in part.items()})
    return o
def build(F,s,say=False):
    d=field('n',s); c=d['cell']; n=d['n']; L=d['L']; up=d['up']; ha=c*c/1e4; sh=L.shape; z=np.load(f'{F}/b{s}.npz'); B=z['B'].copy(); k=z['k']; J=json.load(open(f'{F}/b{s}.json')); t=np.where(d['k']==1,d['t'],np.inf); st=d['i']; zz,xx=np.indices(sh); flat=uniform_filter(d['sl'].reshape(sh).astype('f4'),int(160/c)|1); rel_=rel(d); M=np.zeros(sh,'i2'); O=dict(seed=s,sites=[]); far=lambda i:np.hypot(zz-i[0],xx-i[1])*c; kw=np.where(np.isfinite(t),1,0); W8={int(b):works(d,B,kw,int(b),v['spot']) for b,v in J['eight'].items()}; great={b:v[0] for b,v in W8.items()}; big=np.isin(B,[*PLACES,50])
    # 1 the wall and the gate
    w,a,b,g,floor,al,out,tall=dam(d); out=out/np.hypot(*out); seg=np.stack([a+(b-a)*q for q in np.linspace(0,1,200)]); T=cKDTree(seg); P=np.stack([(xx+.5)*c,(zz+.5)*c],-1); near=np.hypot(P[...,0]-g[0],P[...,1]-g[1])<w+200; dw=np.full(sh,9e9); dw[near]=T.query(P[near])[0]; wall=(dw<=14)&L; O['wall']=dict(long=round(w),tall=tall,floor=round(floor),ends=[[round(float(v)) for v in q] for q in(a,b)],gate=list(xy2cell(d,*g)))
    foot=(d['sl']<=42)&L; e=[xy2cell(d,*(g+out*r)) for r in(25,40,60)]; gate=min(e,key=lambda i:(not np.isfinite(t[i]),0)); a_=np.argwhere(np.isfinite(t)&(dw>14)&(((P-g)@out)>0)&near); gate=gate if np.isfinite(t[gate]) else tuple(int(v) for v in a_[np.hypot(*(a_-np.array(gate)).T).argmin()]); tg,gate=walkfrom(d,gate); O['gate']=[int(v) for v in gate]; O['gate_walk']=round(float(t[gate]))
    tb,_=walkfrom(d,st,wall); hi=np.isfinite(t)&(k>=3); O['closed']=dict(tier34_lost=round(float((hi&~np.isfinite(tb)).sum()/max(1,hi.sum())*100)),pocket_round=None); inside=min((xy2cell(d,*(g-out*q)) for q in(150,120,180,90,210,240,300)),key=lambda i:not np.isfinite(t[i])); O['closed']['pocket_round']=round(float(tb[inside])) if np.isfinite(tb[inside]) else None; O['closed']['pocket_walk']=round(float(t[inside])) if np.isfinite(t[inside]) else None
    # 2 the main valley: rim to start to gate
    edge=EDT(L)*c; rim=np.isfinite(t)&(edge<=560)&(edge>=440)&(up<95); q=np.where(rim&(tg>=t[gate]+.75*t),t+8*np.maximum(0,flat-12)*10,np.inf); 
    if not np.isfinite(q).any(): q=np.where(rim,t,np.inf)
    r=np.unravel_index(q.argmin(),sh); out_=way(d,r)[::-1]; e=dict(d,t=tg); in_=way(e,st)[::-1]; ax=np.concatenate([in_[:-1],out_]); l=np.r_[0,np.cumsum(np.hypot(*np.diff(ax,axis=0).T))*c]; S0=float(l[len(in_)-1]); f=np.arange(0,l[-1],15.); line=np.c_[np.interp(f,l,ax[:,0]),np.interp(f,l,ax[:,1])]; line=np.c_[gaussian(line[:,0]),gaussian(line[:,1])]; D_,i_=cKDTree(line).query(np.c_[zz.ravel(),xx.ravel()]); lat=(D_*c).reshape(sh); pos=f[i_].reshape(sh); ay=uniform_filter(up,9)[tuple(np.clip(line.round().astype(int),0,n-1).T)]; val=L&(lat<=WIDE_*(1+.45*noise(d,s,350,77)))&(up<=ay[i_].reshape(sh)+OVER)&foot; lab,_=label(val,np.ones((3,3))); keep=np.unique(lab[tuple(np.clip(line.round().astype(int),0,n-1).T)]); val&=np.isin(lab,keep[keep>0])
    K=float(np.clip(KILL[0]*S0,KILL[1],KILL[2])); T1=S0-LAST; T3=K; T2=(T1+T3)/2; O['axis']=dict(long=round(float(l[-1])),start_at=round(S0),kill=round(K),trench=[round(v) for v in(T3,T2,T1)],line=[[int(v) for v in q] for q in ax[::6]])
    ins=near&(((P-g)@out)<0); v=val&~ins&~big; M[v&(pos<=K)&(dw>14)]=102
    for code,q in((103,T3),(104,T2),(105,T1)):   # scraps of a trench are left out
        m=v&(np.abs(pos-q-25*np.sin(lat/60))<=22); lab,_=label(m,np.ones((3,3))); u=np.bincount(lab.ravel()); u[0]=0; M[m&(u[lab]>=.4*u.max())]=code
    M[wall]=101; stump=v&(pos<=T1)   # no standing tree inside the oldest trench
    O['width']={str(code):round(float((M==code).sum()*c*c/ln)) for code,ln in((102,K),(103,44),(104,44),(105,44))}
    # 3 sites: one at a time, each at the best ground that is far enough from the ones before
    S=[]; ends=[((gate[0]),(gate[1]),0)]
    def put(code,score,ok,gap,like=None,need=True):
        name,size,r0=SITE_[code]; a_=np.where(ok&~big&L,score,-np.inf)
        for ease in(1.,.7,.45,.25):
            m=np.where(np.isfinite(a_),1.,0.)>0
            for o in S:
                rr=max(gap*ease,(o['r']+r0)*.9); y0,y1,x0,x1=[int(v) for v in(max(0,o['at'][0]-rr/c-1),o['at'][0]+rr/c+2,max(0,o['at'][1]-rr/c-1),o['at'][1]+rr/c+2)]; m[y0:y1,x0:x1]&=np.hypot(zz[y0:y1,x0:x1]-o['at'][0],xx[y0:y1,x0:x1]-o['at'][1])*c>=rr
            if m.any(): break
        else: O.setdefault('missing',[]).append(code); return None
        i=np.unravel_index(np.where(m,a_,-np.inf).argmax(),sh); q=dict(code=code,name=name,size=size,at=[int(v) for v in i],r=r0,walk=round(float(t[i])) if np.isfinite(t[i]) else None,up=round(float(up[i])),tier=int(k[i]),ease=ease); S.append(q); D=far(i); bend=1+.28*noise(d,s,max(60,r0*.9),int(code)); m=(D<=r0*bend)&L&~big&((M==0)|(D<r0*.5)); M[m]=code; q['ha']=round(float(m.sum()*ha),1); return q
    sees=np.zeros(sh,bool); D0=far(st); cand=np.argwhere(L&(D0>=250)&(D0<=850)&(up>=30)&(maximum_filter(up,9)==up)); 
    if not len(cand): cand=np.argwhere(L&(D0>=250)&(D0<=1100)&(up>=15))
    sees[tuple(cand[rays(d,tuple(st),cand,2.)].T)]=True; O['battery_sees_home']=bool(sees.any()); put(108,up-.03*np.abs(D0-450),sees if sees.any() else np.isin(zz*n+xx,cand[:,0]*n+cand[:,1]),0)
    put(106,-flat*4-lat*.02-np.abs(pos-S0-900)*.01,val&(pos>=S0+500)&(pos<=S0+1900)&np.isfinite(t),500); Tn=S[-1]; pt=float(pos[tuple(Tn['at'])]) if Tn['code']==106 else S0+900
    put(107,-flat*4-lat*.02,val&(pos>=pt+500)&(pos<=l[-1]-250)&np.isfinite(t),500)
    W=np.isfinite(t)&(flat<=22); side=W&(lat>=350); lee=np.stack([shiftup(up,int(round(120*np.cos(a)/c)),int(round(120*np.sin(a)/c)))-up for a in np.arange(8)*np.pi/4]).max(0); A_=lambda lo,hi:side&(t>=lo)&(t<=hi); near2=lambda x:-np.abs(t-x)*.02
    sec=sector(d,zz,xx); flow=traffic(d,st); busy=4*np.log2(1+maximum_filter(flow,13)/200.); main={int(sec[tuple(np.clip(line[int(np.clip(np.searchsorted(f,S0+q),0,len(f)-1))].round().astype(int),0,n-1))]) for q in(-1000,1000)}; arms=[q for q in range(6) if q not in main]; O['main_sectors']=sorted(main); O['arms']={}
    near2=lambda lo,hi:side&(t>=lo)&(t<=hi)
    room=sorted(arms,key=lambda q:-(near2(600,1900)&(sec==q)).sum()); todo=[(202,np.minimum(lee,40)-flat*2),(204,-np.abs(rel_)*.4-flat),(205,np.minimum(lee,30)-flat),(203,-flat*2-rel_*.4)]   # each arm shows another piece of the front, beside the way most walks take
    for j,(code,v) in enumerate(todo):
        q=room[j%len(room)]; m=near2(600,1300)&(sec==q); m=m if m.any() else near2(500,2300)&(sec==q); m=m if m.any() else near2(500,2300); put(code,v+busy,m,400); O['arms'][str(q)]=code
    for q in room[:5]:
        m=near2(1500,2300)&(sec==q)
        if m.any(): put(303,-flat*2+busy,m,450)
    sc=lambda v:v+busy
    u=[great[b] for b in(17,28,27) if b in great]; dg=np.minimum.reduce([far(q) for q in u]); put(201,sc(-np.abs(dg-420)*.1-flat),side&(dg>=300)&(dg<=700),450); put(206,sc(-np.abs(dg-800)*.05-flat*2),side&(dg>=550)&(dg<=1300),450)
    lk=d['icethick']>.4; ll,m_=label(lk); sz=np.bincount(ll.ravel())*ha; sz[0]=0; own=ll[tuple(great[18])] if 18 in great else 0; sz[own]=0; inl=EDT(lk)*c; ok=L&(sz[ll]>=8)&(inl>=60)&(edge>=600); ok=ok if ok.any() else L&(sz[ll]>=4)&(inl>=40)&(edge>=500); O['lakes8']=int((sz>=8).sum()); got=put(403,inl+sz[ll]*.5,ok,600)
    if got is None:   # no large lake has room: a smaller one
        O['missing'].remove(403); put(403,inl+sz[ll]*.5,L&(sz[ll]>=3)&(inl>=30)&(edge>=450),500)
    pk=np.hypot(P[...,0]-d['S']['peak'][0],P[...,1]-d['S']['peak'][1]); put(401,-flat*3-np.abs(rel_)*.1,np.isfinite(t)&(k==2)&(pk<=3000)&(dw>300),700); put(402,-flat*4-t*.002,np.isfinite(t)&(k==1)&(t>=2800)&(edge>=600),900)
    # 4 machine bases: one on the ring in each sector, two in each of tiers 2, 3 and 4
    for q in range(6): put(301,-flat*3-np.abs(edge-RINGIN-120)*.1,np.isfinite(t)&(edge>=RINGIN)&(edge<=RINGIN+500)&(sec==q),1200)
    for q in(2,2,3,3,4,4): put(301,-flat*3+rel_*.1,np.isfinite(t)&(k==q)&(dw>400)&(edge>=900),1400)
    # 5 lines
    ln=linetree(d,gate); mast={}; 
    for b_,h in great.items(): v=ln(h); mast[b_]=v
    way8={b_:way(d,h) for b_,h in great.items()}; most={b_:float(np.hypot(*np.diff(v,axis=0).T).sum()*c)+300 for b_,v in mast.items() if v is not None}; O['hub_down'],O['hub'],rl=rails(d,ax,great,most) if RAIL=='6' else (0,[int(v) for v in gate],rails25(d,gate,great,most)); O['rail_kind']=RAIL; O['mast']={str(b_):dict(km=round(float(np.hypot(*np.diff(v,axis=0).T).sum()*c/1000),2),gap=round(float(np.hypot(*(v[0]-np.array(great[b_])))*c)),line=v[::4].tolist()+[v[-1].tolist()]) if v is not None else None for b_,v in mast.items()}; O['rail']={str(b_):v for b_,v in rl.items()}
    lm=np.zeros(sh,bool); lr=np.zeros(sh,bool)
    for v in mast.values():
        if v is not None: lm[tuple(v.T)]=True
    for v in rl.values():
        q=np.array(v['line']); m=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; x=np.arange(0,m[-1],.7); lr[tuple(np.stack([np.interp(x,m,q[:,0]),np.interp(x,m,q[:,1])]).round().astype(int))]=True
    ml=EDT(~lm)*c; O['net_km']=dict(mast=round(float(sum(length(lm)*c/1000 for _ in(0,))),1),rail=round(float(length(lr)*c/1000),1)); 
    for _ in range(40):   # a relay post on high ground beside the line, about every 1.2 km
        if put(302,rel_-.05*ml,np.isfinite(t)&(ml<=130)&(far(st)>500)&(flat<=30)&~np.isin(M,[101,102]),1200,need=False) is None: break
        if S[-1]['ease']<1: M[M==302]=np.where(far(S[-1]['at'])[M==302]<=80,0,302); S.pop(); break
    O['missing']=[v for v in O.get('missing',[]) if v!=302]
    # 6 the ring of masts
    import contourpy; q=max(contourpy.contour_generator(z=edge).lines(RINGIN),key=len); m=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))*c]; x=np.linspace(0,m[-1],int(m[-1]/MAST)+1)[:-1]; R=np.stack([np.interp(x,m,q[:,1]),np.interp(x,m,q[:,0])],-1); O['ring']=dict(km=round(float(m[-1]/1000),1),masts=len(R),steep=int((d['sl'][tuple(np.clip(R.round().astype(int),0,n-1).T)]>42).sum()),at=R.round(1).tolist())
    # 7 state, trees, sizes
    for o in S: o['state']='dead' if o['code'] in range(102,108) or 200<=o['code']<300 or o['code']>=400 else 'sleeps' if o['code']==303 else ('runs' if (o['walk'] if o['walk'] is not None else 9e9)>=ACTIVE else 'sleeps')
    O['daughters']={str(b_):dict(place=PLACES[b_][0],walk=J['eight'][str(b_)]['walk'],at=h,ground=W8[b_][1],from_middle=round(float(np.hypot(*(np.array(h)-J['eight'][str(b_)]['spot']))*c))) for b_,h in great.items()}
    tree=L&(d['sl'].reshape(sh)<=25)&(up<=190)&(d['icethick']<=.4)&~stump&~np.isin(M,[101,102,103,104,105,106,107]); O['wood']={str(r):round(float((tree&(D0<=r)).sum()*ha),1) for r in(200,300,500)}; O['wood_share']=round(float((tree&(D0<=300)).sum()/(L&(D0<=300)).sum()*100)); O['stump_ha']=round(float(stump.sum()*ha)); O['start_stump']=round(float(np.where(stump,D0,9e9).min()))
    B2=uneven(d,s,B,t,st); O['uneven']=B2[1]; B2=B2[0]; O['sight']=sight(d,st,mast,rl); entries(O,d,great,way8,mast,rl); O['walks']=walks(d,s,B,B2,M,lm|lr,t,st,J); O['sites']=S; O['wall_seen']=round(float(rays(d,tuple(st),np.argwhere(wall),tall*.6).mean()*100))
    np.savez_compressed(f'{_f[2]}/f{s}.npz',M=M,B=B2,lm=lm,lr=lr,tree=tree,stump=stump,val=val,pos=pos.astype('f4'),lat=lat.astype('f4')); json.dump(O,open(f'{_f[2]}/f{s}.json','w')); return O,d
def sight(d,st,mast,rl):   # without fog: which daughters' masts (30 m, each 200 m) he sees from home, and from the best of 25 spots within 300 m of it; masts within 2 km only
    c=d['cell']; o={}; E=[tuple(st)]+[(int(st[0]+r*np.sin(a)/c),int(st[1]+r*np.cos(a)/c)) for r in(100,200,300) for a in np.arange(8)*np.pi/4]; E=[e for e in E if d['L'][e] and d['k'][e]==1]
    for b,v in mast.items():
        if v is None: continue
        T=v[::int(200/c)]; T=T[np.hypot(*(T-np.array(st)).T)*c<=2000]; n=[int(rays(d,e,T,30.).sum()) if len(T) else 0 for e in E]; o[str(b)]=[n[0],max(n)]
    return o
def entries(O,d,great,way8,mast,rl):   # the gate faces the way he comes on foot. Bearings in degrees, 0 = up on the map, clockwise
    c=d['cell']; h0=np.array(d['i']); q=lambda a,b:round(float(np.degrees(np.arctan2(b[1]-a[1],b[0]-a[0])))%360)
    for b,h in great.items():
        w=np.array(way8[b]); w=w if np.hypot(*(w[0]-np.array(h)))<np.hypot(*(w[-1]-np.array(h))) else w[::-1]; j=min(len(w)-1,int(120/c)); v=O['daughters'][str(b)]; v['gate_side']=q(h,w[j]); m=mast.get(b); v['mast_in']=None if m is None else q(h,(m if np.hypot(*(m[0]-np.array(h)))<np.hypot(*(m[-1]-np.array(h))) else m[::-1])[min(len(m)-1,int(120/c))]); r=rl.get(b); v['rail_in']=None if r is None else q(h,r['line'][-1] if r['station']>40 else r['line'][-3]); v['home_in_reach']=bool(np.hypot(*(np.array(h)-h0))*c<=REACH); v['on_foot']=bool(d['k'][h[0],h[1]]==1)
def traffic(d,i):   # over how many cells' shortest walk home (cells 1 to 3 km out) each cell lies
    foot=reach((d['sl']<=42)&d['L'],d['i']); cross.C=d['cell']; ix,no,r,c,w=cross.edges(foot,d['H']); D,P=dijkstra(coo_matrix((w,(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[tuple(i)],return_predecessors=True,limit=3000); w=((D>=1000)&(D<=3000)).astype('i8')
    for j in np.argsort(-np.where(np.isfinite(D),D,-1)):
        if P[j]>=0: w[P[j]]+=w[j]
    o=np.zeros(d['n']**2,'f4'); o[ix]=w; return o.reshape(d['L'].shape)
def gaussian(v):
    from scipy.ndimage import gaussian_filter1d; return gaussian_filter1d(v,3,mode='nearest')
def shiftup(H,dx,dz): z=np.clip(np.arange(len(H))+dz,0,len(H)-1); x=np.clip(np.arange(len(H))+dx,0,len(H)-1); return H[np.ix_(z,x)]
def length(m):   # cells along a one-cell line, a diagonal step as 1.41
    r=(m[1:]&m[:-1]).sum()+(m[:,1:]&m[:,:-1]).sum(); q=(m[1:,1:]&m[:-1,:-1]&~m[1:,:-1]&~m[:-1,1:]).sum()+(m[1:,:-1]&m[:-1,1:]&~m[1:,1:]&~m[:-1,:-1]).sum(); return r+1.414*q
def uneven(d,s,B,t,st):   # one patch about 1.5 km across for each of the three kinds near home; the other patches stay small
    c=d['cell']; ha=c*c/1e4; B=B.copy(); g=np.isin(B,(11,12,13)); zz,xx=np.indices(B.shape); w=int(1300/c)|1; room=uniform_filter(g.astype('f4'),w); C=[]; o={}
    for b in(11,12,13):
        v=uniform_filter((B==b).astype('f4'),w)+1.2*room; m=g&(np.hypot(zz-st[0],xx-st[1])*c>=1500)
        for y,x in C: m&=np.hypot(zz-y,xx-x)*c>=1700
        if not m.any(): continue
        i=np.unravel_index(np.where(m,v,-1).argmax(),B.shape); C.append(i); D=np.hypot(zz-i[0],xx-i[1])*c; q=g&(D<=780*(1+.35*noise(d,s,500,60+b))); lab,_=label(q); q=lab==lab[i]; old=B.copy(); B[q]=b
        if any((B==a).sum()*ha<100 or not enough(B,a,ha) for a in(11,12,13)): B=old; o[b]=None; continue
    for b in(11,12,13):
        lab,_=label(B==b,np.ones((3,3))); z=np.sort(np.bincount(lab.ravel())[1:]*ha)[::-1]; o[b]=dict(largest=round(float(z[0]),1),n=int((z>=1).sum()),median=round(float(np.median(z[z>=1])),1),km2=round(float(z.sum()/100),2))
    return B,o
def walks(d,s,B,B2,M,ln,t,st,J):   # four ways of 2 km from home: which kinds of place he passes, before and after
    c=d['cell']; p=d['S']['peak']; zz,xx=np.indices(B.shape); a0=np.arctan2(p[1]-d['st'][1],p[0]-d['st'][0]); an=np.arctan2(zz-st[0],xx-st[1])-a0; o=[]
    for q,name in enumerate(('to the mountain','left','away','right')):
        v=np.abs((an-q*np.pi/2+np.pi)%(2*np.pi)-np.pi); m=np.abs(t-2000)<=30; i=np.unravel_index(np.where(m,v,9).argmin(),B.shape); w=way(d,i)[::-1]; l=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))*c]; f=np.arange(0,l[-1],20.); y,x=np.interp(f,l,w[:,0]).round().astype(int),np.interp(f,l,w[:,1]).round().astype(int); r=int(100/c); R=dict(way=name,off=round(float(np.degrees(v[i]))),line=w[::5].tolist())
        for key,K,extra in(('before',B,False),('after',B2,True)):
            seq=[]
            for a,b in zip(y,x):
                h=M[a-r:a+r+1,b-r:b+r+1] if extra else None; e={int(K[a,b])}|{int(u) for u in np.unique(B[a-r:a+r+1,b-r:b+r+1]) if u%10 in(7,8)} ; 
                if extra:
                    e|={int(u) for u in np.unique(h) if u>0}
                    if ln[a-r:a+r+1,b-r:b+r+1].any(): e.add(900)
                seq.append(e)
            allk=set().union(*seq)-{0}; w1=int(1000/20); one=max((len(set().union(*seq[j:j+w1])-{0})==1 for j in range(max(1,len(seq)-w1+1))),default=False); places_=[u for u in allk if u>=100 or u%10 in(7,8)]; g=[j for j,e in enumerate(seq) if any(u>=100 or u%10 in(7,8) for u in e)]; g=[0]+g+[len(seq)-1]; R[key]=dict(kinds=len(allk),places=len(places_),list=sorted(allk),one_kind_km=bool(one),longest_empty=round(float(max(np.diff(g))*20)))
        o.append(R)
    return o
if __name__=='__main__':
    from scipy.ndimage import maximum_filter,minimum_filter
    for s in _f[3:]:
        O,_=build(_f[1],int(s)); print(s,json.dumps({k:v for k,v in O.items() if k not in('sites','mast','rail','ring','axis','walks','daughters')}),'axis',{k:v for k,v in O['axis'].items() if k!='line'},'ring',O['ring']['km'],O['ring']['masts'],O['ring']['steep'],'mast',{b:(v and v['km']) for b,v in O['mast'].items()},'rail',O['hub_down'],{b:(v['km'],v['station'],v['work'],v['worst']) for b,v in O['rail'].items()},'sites',[(o['code'],o['walk'],o['tier'],o['ease'],o['state'][0]) for o in O['sites']],'walks',[(w['off'],w['before']['kinds'],w['after']['kinds'],w['before']['places'],w['after']['places'],w['before']['one_kind_km'],w['after']['one_kind_km'],w['before']['longest_empty'],w['after']['longest_empty']) for w in O['walks']],flush=True)
