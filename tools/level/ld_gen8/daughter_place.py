# LD-FORTRESS-1: which ground holds a daughter with Art's true sizes. python daughter_place.py <bio> <spots folder with 'off'> <out> <seed>
# Nothing here is a circle with plots in it. A place counts only when one whole drawing stands on it: every station, the wall all the way round, the loading yard with its track out through the rail gate, and the main gate with open ground before it.
# COMPOUND = one of Art's 40 layouts (ART-COMPOUND-1 v2, seeds 1-40, compound_art40.json), turned to 16 headings. FORTRESS = Art's one fortress, turned to 24 headings, rail to the left or to the right, its four terraces set to the ground that is there.
# STATIONS STAND ON POSTS, AND THE WAY BETWEEN TWO STATIONS TAKES THE STEPS. A floor lies level at the highest ground under it, so nothing is dug in. A fortress floor is one whole terrace, set at the highest ground under the whole terrace and not only under its stations, as in Art's fortress_v02, where the track comes in on posts about 14 m high. LIMIT = the steepest ground a station may stand on, at any point under it.
import sys,json,time; _q=sys.argv; import numpy as np; from compound_fit import *; import compound_fit as CF, os
HERE=os.path.dirname(os.path.abspath(__file__)); ART=json.load(open(f'{HERE}/compound_art40.json')); LEVEL=11.3; GENTLE=25.   # degrees. LEVEL = the old rule, 4 m of fall in 20 m; GENTLE = Art's own line between compound and fortress
LINKS=(('LOAD','BREAK'),('BREAK','MAKE'),('MAKE','STORE'),('STORE','JOIN'),('JOIN','WAKE'),('WAKE','COLD'),('MAKE','CAST'),('CAST','MELT'),('MAKE','POWER'),('JOIN','WATCH'))
TRACK=(10,20,30,40,50,60); GRADE=.25; BANK=4.; TRESTLE=dict(C=10.,F=16.); WALLMAX=60.   # the track outside the gate: m from the gate, its steepest grade, the most it may be cut in and stand over the ground. Over 60 degrees the cliff is the wall, because bare hands stop there
TER=((-3,20),(26,40),(46,63),(69,103)); PUT=dict(LOAD=(0,1,4,37,17),WAKE=(0,45,0,23,21),JOIN=(1,21,26,45,15),WATCH=(1,2,27,13,13),CAST=(2,2,46,33,18),MAKE=(2,47,47,19,17),MELT=(3,31,69,35,35),POWER=(3,2,69,23,13)); RISE=(4.,45.)   # Art's fortress.py; the least and the most one terrace stands over the one below
def pts(x0,y0,x1,y1,g=7.): n=lambda a,b:np.linspace(a,b,max(2,int(np.ceil((b-a)/g))+1)); x,y=np.meshgrid(n(x0,x1),n(y0,y1)); return np.stack([x.ravel(),y.ravel()],-1)
def turned(p,o,a): p=np.asarray(p,float)-o; q=np.stack([p[:,1]*np.cos(a)+p[:,0]*np.sin(a),p[:,0]*np.cos(a)-p[:,1]*np.sin(a)],-1); return np.unique(np.round(q/C_).astype(int),axis=0)   # rows, columns of cells
def true(p,o,a): p=np.asarray(p,float)-o; return np.stack([p[:,1]*np.cos(a)+p[:,0]*np.sin(a),p[:,0]*np.cos(a)-p[:,1]*np.sin(a)],-1)/C_   # the same, not rounded to cells
def ground(H,at,q,n):   # lowest and highest ground under a shape, read between the cells: H at the places `at` plus the true offsets q
    f=np.floor(q).astype(int); w=(q-f).astype('f4'); hi=np.full(len(at),-1e9,'f4'); lo=-hi
    for (z,x),(v,u) in zip(f,w): i=at+z*n+x; h=(H[i]*(1-u)+H[i+1]*u)*(1-v)+(H[i+n]*(1-u)+H[i+n+1]*u)*v; hi=np.maximum(hi,h); lo=np.minimum(lo,h)
    return lo,hi
def compounds():
    o=[]
    for A in ART:
        w=np.array(A['wall'],float); mid=(w.min(0)+w.max(0))/2; R=A['stations']; r=A['rail']; g=A['gates']['main']; e=[(g[0],(g[1]+g[3])/2),(g[2],(g[1]+g[3])/2)] if g[2]-g[0]>g[3]-g[1] else [((g[0]+g[2])/2,g[1]),((g[0]+g[2])/2,g[3])]; W=R['WAKE']; c=np.array([(W[0]+W[2])/2,(W[1]+W[3])/2]); e=np.array(sorted(e,key=lambda p:np.hypot(*(np.array(p)-c)))); u=(e[1]-e[0])/np.hypot(*(e[1]-e[0])); hw=np.abs((w-e[0])@np.array([-u[1],u[0]]))<2; out=((w[hw]-e[0])@u).max()+12
        run=[max(l[2]-l[0],l[3]-l[1])+1 for l in A['links']]
        for h in range(16):
            a=h*np.pi/8; o.append(dict(form='C',art=A['seed'],turn=h*22.5,st={n:turned(pts(*q),mid,a) for n,q in R.items()},ft={n:true(pts(q[0],q[1],q[2]+1,q[3]+1,4.),mid,a) for n,q in R.items()},wall=turned(w,mid,a),track=[turned([(-t-r_,2.5) for r_ in(0,)],mid,a) for t in TRACK],gate=turned([e[0]+u*out],mid,a),run=run,W=float(np.ptp(w,0).max())))
    return o
def fortresses():
    o=[]; x0,x1,y0,y1=-1.,68.,-4.,104.; mid=np.array([(x0+x1)/2,(y0+y1)/2]); w=np.concatenate([[(x,y) for x in np.arange(x0,x1+.1,3) for y in(y0,y1)],[(x,y) for y in np.arange(y0,y1+.1,3) for x in(x0,x1)]])
    for side in(-1,1):
        f=lambda p:[((q[0] if side<0 else x0+x1-q[0]),q[1]) for q in p]
        for h in range(24):
            a=h*np.pi/12; o.append(dict(form='F',art=0,side=side,turn=h*15.,st={n:turned(f(pts(x,y,x+w_-1,y+d_-1)),mid,a) for n,(t,x,y,w_,d_) in PUT.items()},ft={n:true(f(pts(x,y,x+w_,y+d_,4.)),mid,a) for n,(t,x,y,w_,d_) in PUT.items()},deck=[true(f(pts(x0,p,x1,q,4.)),mid,a) for p,q in TER],wall=turned(f(w),mid,a),track=[turned(f([(-t,8.)]),mid,a) for t in TRACK],gate=turned(f([(56.,-16.)]),mid,a),W=109.))
    return o
def fields(d):
    H=d['H']; gz,gx=np.gradient(H,d['cell']); a=np.degrees(np.arctan(np.hypot(gz,gx))); dry=d['L']&(d['icethick']<=.4); return dict(H=H.ravel(),slope=a.ravel(),dry=dry,firm=dry&(d['A']<25e4),wall=dry,walk=(d['k']==1)&dry,cliff=a>WALLMAX,river=d['A']>=25e4,shore=EDT(~(d['icethick']>.4))*d['cell']<=20)
def stand(V,n,cells,F,limit):   # cells = middles to try. For each: the drawing that needs the shortest posts, or none
    best=np.full(len(cells),np.inf,'f4'); who=np.full(len(cells),-1); ok=(V['firm']&(V['slope'].reshape(n,n)<=limit)).ravel(); wall=V['wall'].ravel(); walk=V['walk'].ravel(); H=V['H']; info=np.zeros((len(cells),8),'f4'); why=np.zeros(5,int)
    o=lambda q:q[:,0]*n+q[:,1]
    for i,f in enumerate(F):
        j=np.arange(len(cells))
        for q in np.unique(np.concatenate([o(v) for v in f['st'].values()])): j=j[ok[cells[j]+q]]; 
        if not len(j): continue
        why[0]+=len(j)
        for q in o(f['wall']): j=j[wall[cells[j]+q]]
        for q in(o(f['gate']),): j=j[walk[cells[j]+q[0]]]
        if not len(j): continue
        why[1]+=len(j); at=cells[j]; lo={};hi={}
        for nm,q in f['ft'].items(): lo[nm],hi[nm]=ground(H,at,q,n)
        if f['form']=='C': fl=hi; good=np.ones(len(j),bool); post=np.max([hi[k]-lo[k] for k in hi],0)
        else:
            T_=[[k for k,v in PUT.items() if v[0]==t] for t in range(4)]; dk=[ground(H,at,q,n)[1] for q in f['deck']]; tl=[np.maximum(h,np.max([hi[k] for k in t],0)) for h,t in zip(dk,T_)]; fl={k:tl[v[0]] for k,v in PUT.items()}; up=np.diff(tl,axis=0); good=((up>=RISE[0])&(up<=RISE[1])).all(0); post=np.max([u-np.min([lo[k] for k in t],0) for u,t in zip(tl,T_)],0)
        if f['form']=='C':
            for (a,b),r in zip(LINKS,f['run']): good&=np.abs(fl[a]-fl[b])<=r-4   # the steps climb 1 m in 1 m; 4 m stay level at the doors
        why[2]+=good.sum(); y=fl['LOAD']; q0=y; low=high=0
        for t,q in zip(TRACK,f['track']):   # the track may bend up or down by GRADE at every step, and it follows the ground as well as that allows
            h=H[at+o(q)[0]]; want=np.clip(h,q0-GRADE*10,q0+GRADE*10); good&=(h-want<=BANK)&(want-h<=TRESTLE[f['form']])&V['dry'].ravel()[at+o(q)[0]]; q0=want
        why[3]+=good.sum(); j=j[good]; p=post[good]; u=p<best[j]; k=j[u]
        if not len(k): continue
        best[k]=p[u]; who[k]=i; hw=H[cells[k][:,None]+o(f['wall'])]; info[k,0]=hw.max(1)-hw.min(1); info[k,1]=V['cliff'].ravel()[cells[k][:,None]+o(f['wall'])].mean(1); S_=np.unique(np.concatenate([o(v) for v in f['st'].values()])); info[k,2]=V['slope'][cells[k][:,None]+S_].mean(1); info[k,3]=np.ptp(np.stack([fl[a][good][u] for a in fl]),0); g_=V['slope'][cells[k][:,None]+S_]; info[k,4]=(g_>25).mean(1); info[k,5]=(g_>35).mean(1); w_=cells[k][:,None]+o(f['wall']); info[k,6]=V['river'].ravel()[w_].mean(1); info[k,7]=V['shore'].ravel()[w_].mean(1)
    return best,who,info,why
def pool(d,k,F,D,keep=3):   # for each of the eight types, the middles that her own rules allow. As pools() in compound_fit, without the compound
    c=d['cell']; n=k.shape[0]; gate=mothergate(d); zz,xx=np.indices(k.shape); st=d['i']; base=(np.hypot(zz-st[0],xx-st[1])*c>=900)&(np.minimum(np.minimum(zz,xx),n-1-np.maximum(zz,xx))>30)&(zz%2==0)&(xx%2==0); far=np.hypot((xx+.5)*c-gate[0],(zz+.5)*c-gate[1]); o=[]
    for b,(nm,kind,least) in PLACES.items():
        if b>99: continue
        G={W:wide(F[kind],(W/2+(100 if b==18 else 0))/c)/least for W in(250,109)}; tier=(k>0) if b==18 else (k==b//10); gw=D['J'][str(b//10*10+7)]['walk']
        for q in D['C'][b]:
            strict=not(q['seen'] is None or q['form']<1 or q['share']<.6 or q['vis']<25 or q['seen']<25 or q['of']<(.8 if b==48 else .6)); eased=q['seen'] is not None and q['form']>=.4 and q['share']>=.4 and q['vis']>=10 and q['seen']>=12 and q['of']>=.4
            if q['edge']<300 or q['walk']<gw or not(strict or eased) or (b in T.OFFT and q['off']<1000): continue
            z,x=q['z'],q['x']; r=int((290+(200 if b==18 else 0))/c)+1; s=np.s_[z-r:z+r+1,x-r:x+r+1]
            if min(z,x)<r or max(z,x)>=n-r: continue
            g=grow(d,kind,(z,x),k==b//10)[s]; g=g if b!=18 else EDT(~g)*c<=200; m={}
            for form,W in(('C',250),('F',109)): m[form]=np.flatnonzero((g&base[s]&tier[s]&(far[s]>=600+W/2)&(G[W][s]>=(1 if strict else .4))).ravel())
            ij=lambda f:(f//(2*r+1)+z-r)*n+f%(2*r+1)+x-r; o.append((b,z,x,q['form'],q['walk'],int(not strict),{f:ij(v) for f,v in m.items()}))
    return o
FORT=(28,38)   # decided: these two are always a fortress
def picks(P,R,n,fort,comp):   # one or more standing drawings for each spot: a compound when one stands there, else a fortress
    o=[]; miss={}
    for b,z,x,form,walk,eased,m in P:
        miss.setdefault(b,[0,0]); miss[b][1]+=1-eased; got=False
        for f,lim in(('C',comp),('F',fort)):
            if lim is None or (f=='C' and b in FORT): continue
            c=m[f]; best,who,info=R[f,lim]; v=c[who[c]>=0]
            if not len(v): continue
            dd=np.hypot(v//n-z,v%n-x)*C_; w=best[v]; i=[int(np.argmin(dd+4*w)),int(np.argmin(dd+20*w))]
            for a in dict.fromkeys(i): o.append((b,z,x,int(v[a])//n,int(v[a])%n,form,walk,eased,0 if f=='C' else 1,int(who[v[a]]),round(float(w[a]),1),*[round(float(t),3) for t in info[v[a]]]))
            got=True; break
        miss[b][0]+=int(got)*(1-eased)
    return o,miss
CASES={'level':(None,LEVEL),'25':(25.,25.),'35':(35.,25.),'40':(40.,25.),'45':(45.,25.)}; SPLITS=((12,7,3,2),(13,7,2,2),(14,6,2,2))
if __name__=='__main__':
    s=int(_q[4]); t0=time.time(); d,k,F,D=setup(_q[1],_q[2],s); n=d['n']; V=fields(d); P=pool(d,k,F,D); say=lambda *a:print(round(time.time()-t0),*a,flush=True); C=compounds(); FO=fortresses(); R={}; out={}
    U={f:np.unique(np.concatenate([p[6][f] for p in P if f=='F' or p[0] not in FORT])) for f in 'CF'}; say('middles',{f:len(v) for f,v in U.items()})
    for f,lims in(('C',(LEVEL,GENTLE)),('F',(25.,35.,40.,45.))):
        for lim in lims:
            b_,w_,i_,why=stand(V,n,U[f],C if f=='C' else FO,lim); full=[np.full(n*n,np.inf,'f4'),np.full(n*n,-1),np.zeros((n*n,8),'f4')]; full[0][U[f]]=b_; full[1][U[f]]=w_; full[2][U[f]]=i_; R[f,lim]=full; say(f,lim,int((w_>=0).sum()),'stations, wall+gate, steps, rail:',why[:4].tolist())
    for nm,(fort,comp) in CASES.items():
        o,miss=picks(P,R,n,fort,comp); r=dict(spots={int(b):v for b,v in miss.items()}); M=model(d,o) if o else None
        kinds={(p[0],p[3],p[4]):p for p in o}
        def dress(g): return [[int(p[0]),int(p[3]),int(p[4]),int(p[7]),*kinds[int(p[0]),int(p[3]),int(p[4])][8:]] for p in g]   # type, row, column, eased, fortress?, which drawing, posts, wall climb, share of cliff, mean slope, floors' spread, share of the station ground over 25 and over 35 degrees, share of the wall on a river bed and within 20 m of ice
        for t in(1,2,3,4): g,pr=solve(M,[99 if u==t else 0 for u in(1,2,3,4)],d['i'],every=False) if M else ([],True); r[f'tier{t}']=dress(g)
        for sp in SPLITS:
            g,pr=solve(M,sp,d['i']) if M else ([],True); loose=sum(kinds[int(p[0]),int(p[3]),int(p[4])][8] for p in g)
            if len(g)==24:   # wide ground is a compound: take the fewest fortresses that 24 can do with
                h,_=solve(M,sp,d['i'],cost=lambda P:np.array([.03*kinds[int(p[0]),int(p[3]),int(p[4])][8] for p in P]),gap=.0004,limit=60)
                if len(h)==24: g=h
            c=[sum(p[0]//10==t for p in g) for t in(1,2,3,4)]; r[' '.join(map(str,sp))]=dict(fits=c==list(sp),proved=pr,got=c,forts_unasked=loose,pick=dress(g))
            if len(g)<24 and nm=='level': g,pr=solve(M,sp,d['i'],every=False) if M else ([],True); r['most '+' '.join(map(str,sp))]=[sum(p[0]//10==t for p in g) for t in(1,2,3,4)]
        out[nm]=r; say(nm,'pool',len(o),'tiers',[len(r[f'tier{t}']) for t in(1,2,3,4)],[r[' '.join(map(str,q))]['got'] for q in SPLITS],{b:v for b,v in r['spots'].items()})
    json.dump(out,open(f'{_q[3]}/f{s}.json','w'))
