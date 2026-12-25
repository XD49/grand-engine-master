# LD-TIERS-1: the land cut into 8 tiers. LDGEN2_DATA=<net dumps m_N.bin, m_N.edge> python tiers.py <folder with r1..r5_0.bin and l1_0.bin: the game's own Height and WaterLevel every 4 m> <out.json> r1 r2 ... l1
# rN = the round 8 km land, seed N. l1 = the land the game runs today, seed 1
import sys,json,os; _t=sys.argv; sys.argv=[_t[0],'','']
from check8 import *; sys.argv=_t
C=4; EIGHT=np.ones((3,3)); R=float(os.environ.get("R","30")); K=int(R/C)+1   # R: a guardian holds a round place of 60 m across (my guess)
def land(F,name):
    s=int(name[1:]); big=name[0]=='r'; n=2000 if big else 1250; h,w,ice=np.fromfile(f'{F}/{name}_0.bin','<f4').reshape(3,n,n).astype(float); top=np.maximum(h,w)
    if big: d=load8('m',str(s)); st=d['start']; org=(-round(st[0]),-round(st[1])); seat,peak=d['S']['seat'],d['S']['peak']
    else: d=load(f'live_{s}.bin'); st=(d['start'][0]+8,d['start'][1]-130); seat,peak=[(d['start'][0]+a,d['start'][1]+b) for a,b in((1798,1192),(2448,1672))]
    g=np.arange(n)*C; X,Z=np.meshgrid(g,g)   # metres from the corner of the land's grid
    L=np.ones((n,n),bool); e=np.full((n,n),1e9)
    if big: e=map_coordinates(d['E8'].astype(float),[Z/d['cell']-.5,X/d['cell']-.5],order=1,mode='nearest'); L=e>0
    gz,gx=np.gradient(top,C); sl=np.degrees(np.arctan(np.hypot(gx,gz))); i=(int(round(st[1]/C)),int(round(st[0]/C))); q=slice(i[0]-3,i[0]+4),slice(i[1]-3,i[1]+4)
    return dict(name=name,n=n,H=top,W=(w>h)&L,open=(w>h)&(ice<.05)&L,L=L,e=e,sl=sl,X=X,Z=Z,st=st,i=i,h0=float(np.median(top[q])),seat=seat,peak=peak)
def reach(ok,i):   # everything joined to the start
    lab,_=label(ok,EIGHT); k=lab[i]
    if k==0: z=np.argwhere(lab[i[0]-8:i[0]+9,i[1]-8:i[1]+9]); k=lab[i[0]-8+z[0][0],i[1]-8+z[0][1]]
    return lab==k
def border(up,lim_ok,L):   # the length of the line between two bands, and how much of it he can cross
    tot=ok=0
    for a,b in((np.s_[1:],np.s_[:-1]),(np.s_[:,1:],np.s_[:,:-1])):
        x=(up[a]!=up[b])&L[a]&L[b]; tot+=x.sum(); ok+=(x&lim_ok[a]&lim_ok[b]).sum()
    return tot,ok
def ways(up,ok,L):   # separate stretches of the line where he can cross
    m=ok&L&up&binary_dilation(~up&ok&L,EIGHT); lab,n=label(binary_dilation(m,iterations=2),EIGHT); z=np.bincount(lab[m],minlength=n+1)[1:]*C; return z[z>=8]
def gates(d,ok,re,band,lo,hi):   # the places of 60 m across that shut off the most of the next band
    s=3; n=d['n']; A=band&re; tot=A.sum()
    if tot*C*C<1e4: return None
    # shortest ways on a 12 m grid give the candidates: a place that shuts something off must lie on the shortest way to it
    m=n//s; o=ok[:m*s,:m*s].reshape(m,s,m,s).mean((1,3))>=.34; a=A[:m*s,:m*s].reshape(m,s,m,s).sum((1,3)).ravel().astype(float); I=np.arange(m*m).reshape(m,m); r=[];c=[];w=[]
    for dz,dx in((0,1),(1,0),(1,1),(1,-1)):
        p=I[:m-dz,max(0,-dx):m-max(0,dx)].ravel(); q=p+dz*m+dx; k=o.ravel()[p]&o.ravel()[q]; r+=[p[k],q[k]]; c+=[q[k],p[k]]; w+=[np.full(k.sum()*2,np.hypot(dz,dx))]
    G=coo_matrix((np.concatenate(w),(np.concatenate(r),np.concatenate(c))),shape=(m*m,m*m)).tocsr(); i0=(d['i'][0]//s)*m+d['i'][1]//s; t,pr=dijkstra(G,indices=i0,return_predecessors=True)
    f=np.where(np.isfinite(t),a,0.); od=np.argsort(-np.where(np.isfinite(t),t,-1))
    for v in od:
        if pr[v]<0: continue
        f[pr[v]]+=f[v]
    zz,xx=np.divmod(np.arange(m*m),m); hh=d['H'][np.minimum(zz*s+1,n-1),np.minimum(xx*s+1,n-1)]; far=np.hypot(zz*s-d['i'][0],xx*s-d['i'][1])*C>150
    cand=np.where((f>=.02*tot)&(hh>=lo-60)&(hh<=hi)&far)[0]; cand=cand[np.argsort(-f[cand])]; keep=[]
    for v in cand:
        if all(np.hypot(zz[v]-zz[k],xx[v]-xx[k])*12>30 for k in keep): keep.append(v)
    res=[]; yy,xq=np.mgrid[-K:K+1,-K:K+1]; disc=np.hypot(yy,xq)*C<=R
    for v in keep:
        z,x=zz[v]*s+1,xx[v]*s+1; b=ok.copy(); zs,xs=slice(max(z-K,0),z+K+1),slice(max(x-K,0),x+K+1); b[zs,xs]&=~disc[:b[zs,xs].shape[0],:b[zs,xs].shape[1]]; q=reach(b,d['i']); res.append(((A&~q).sum()/tot,int(z),int(x),A&~q))
    res.sort(key=lambda r:-r[0]); best=[]
    for r in res:   # three places that shut off different ground
        if r[0]<.005: break
        if all((r[3]&q[3]).sum()<.5*r[3].sum() for q in best): best.append(r)
        if len(best)==3: break
    b=ok.copy()
    for _,z,x,_m in best: b[max(z-K,0):z+K+1,max(x-K,0):x+K+1]&=~disc
    al=(A&~reach(b,d['i'])).sum()/tot if best else 0.
    return dict(tried=len(keep),of=len(keep),all3=round(float(al)*100,1),best=[dict(z=z*C,x=x*C,up=round(float(d['H'][z,x]-d['h0'])),shuts=round(float(q)*100,1)) for q,z,x,_ in best])
def table(d,edges,gate=False,mask=None):
    H,L,sl=d['H']-d['h0'],d['L'],d['sl']; foot,hand=d['foot'],d['hand']; ok1,ok2=(sl<=42)&L,(sl<=60)&L; T=L.sum(); rows=[]
    for k in range(len(edges)-1):
        lo,hi=edges[k],edges[k+1]; b=L&(H>=lo)&((H<hi) if k<len(edges)-2 else True); lab,n=label(b,EIGHT); z=np.bincount(lab.ravel())[1:]*C*C; A=b.sum()
        r=dict(band=k+1,lo=round(float(lo)),hi=round(float(hi)),share=round(b.sum()/T*100,1),km2=round(A*C*C/1e6,2),walk=round((b&ok1).sum()/A*100),hand50=round((b&(sl<=50)).sum()/A*100),hand=round((b&ok2).sum()/A*100),pieces=int((z>=1e4).sum()),crumbs=int((z<1e4).sum()),biggest=round(z.max()/z.sum()*100),foot=round((b&foot).sum()/A*100),hands=round((b&hand).sum()/A*100))
        if k:
            up=H>=lo; t1,o1=border(up,ok1,L); t2,o2=border(up,ok2,L); w1,w2=ways(up,ok1&foot,L),ways(up,ok2&hand,L); r['line']=dict(km=round(t1*C*.785/1000,1),walk=round(o1/t1*100),hand=round(o2/t2*100),ways_foot=len(w1),widest_foot=int(w1.max()) if len(w1) else 0,ways_hand=len(w2),widest_hand=int(w2.max()) if len(w2) else 0)
            if gate: r['gate_foot']=gates(d,ok1,foot,b,lo+d['h0'],hi+d['h0']); r['gate_hand']=gates(d,ok2,hand,b,lo+d['h0'],hi+d['h0'])
        rows.append(r)
    return rows
def one(F,name,gate=True):
    d=land(F,name); H,L=d['H']-d['h0'],d['L']; d['foot']=reach((d['sl']<=42)&L,d['i']); d['hand']=reach((d['sl']<=60)&L,d['i']); h=H[L]; top=float(h.max()); low=float(h.min()); km=L.sum()*C*C/1e6
    o=dict(name=name,km2=round(float(km),1),start_asl=round(d['h0'],1),low=round(low),top=round(top),below=round(float((h<0).mean()*100),1),median=round(float(np.median(h))),over42=round(float((d['sl'][L]>42).mean()*100),1),over60=round(float((d['sl'][L]>60).mean()*100),1),foot=round(float(d['foot'][L].mean()*100),1),hand=round(float(d['hand'][L].mean()*100),1),foot_to=round(float(H[d['foot']].max())),hand_to=round(float(H[d['hand']].max())),water=round(float(d['W'][L].mean()*100),1),open=round(float(d['open'][L].mean()*100),2),seat_up=round(float(H[int(d['seat'][1]/C),int(d['seat'][0]/C)])))
    e=np.arange(np.floor(low/50)*50,top+50,50); o['fifty']=[(int(a),round(float(((h>=a)&(h<a+50)).mean()*100),2)) for a in e[:-1]]
    o['A']=table(d,np.linspace(0,top,9),gate); q=np.quantile(h,np.linspace(0,1,9)); o['B']=table(d,q); o['Bedges']=[round(float(x)) for x in q]; q2=np.quantile(h[h>=0],np.linspace(0,1,9)); o['Bup']=[round(float(x)) for x in q2]
    m=L&(d['e']>400); o['Bin400']=[round(float(x)) for x in np.quantile(H[m],np.linspace(0,1,9))]
    return o
if __name__=='__main__':
    try: O=json.load(open(_t[2]))
    except OSError: O={}
    for k in _t[3:]: O[k]=one(_t[1],k); print(k,json.dumps({a:b for a,b in O[k].items() if a not in('A','B')})); [print('  A',json.dumps(r)) for r in O[k]['A']]; print('  B',[(r['lo'],r['hi'],r['km2']) for r in O[k]['B']],flush=True); json.dump(O,open(_t[2],'w'),indent=1)
