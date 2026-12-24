# LD-RAID-GROUND-1: sleeper places counted on 1 m ground (dumps of patch/raid.cs.txt: height, water level, ice), two lands with one count.
#   new  = the round 8 km land, the nine proof places of LD-SLEEPER-1 v3.1
#   game = the land the crash world runs today (Coder 3's branch, start (8,-130)): three places a seed found here with the game's own check
# LDGEN2_DATA=<dumps> python raid2.py <raid dump folder> <out.json>
import re,os; src=open('tools/level/ld_gen8/raid1.py').read(); exec(src[:src.index('import math; from scipy')])
import math; from scipy.ndimage import map_coordinates,distance_transform_edt as edt_
A36=np.radians(np.arange(0,360,10)); ICE=.05
class Land:
    def __init__(L,f,x0,z0,nx,nz):
        L.x0,L.z0=x0,z0; h,w,i=np.fromfile(f+'.bin','<f4').reshape(3,nz,nx).astype(float); wet=w>h; L.raw=h; L.ice=wet&(i>=ICE); L.open=wet&(i<ICE); L.h=np.where(wet,w,h); L.T=np.loadtxt(f+'.txt',ndmin=2); L.dw=edt_(~wet)
    def at(L,F,x,z,o=1): return map_coordinates(F,[np.atleast_1d(z)-L.z0,np.atleast_1d(x)-L.x0],order=o,mode='nearest')
    def steep(L,x,z):   # CrashWatchSleepers.Steepest: 36 rays of 25 m, 1 m steps, on the bare ground
        r=np.arange(26); p=L.at(L.raw,(x+np.sin(A36)[:,None]*r).ravel(),(z+np.cos(A36)[:,None]*r).ravel()).reshape(36,-1); return float(np.degrees(np.arctan(np.abs(np.diff(p,axis=1)).max())))
def sight(L,eye,x,z):   # CrashWatchRig.Sight: 12 m samples, 1 m of grace, inside the dumped box (beyond it the line is over 80 m up)
    ex,ey,ez=eye; y=float(L.at(L.h,x,z)[0])+1; n=max(8,int(math.dist(eye,(x,y,z))/12)); t=np.arange(1,n)/n; X,Z,Y=ex+(x-ex)*t,ez+(z-ez)*t,ey+(y-ey)*t; k=(X>L.x0)&(X<L.x0+L.h.shape[1]-1)&(Z>L.z0)&(Z<L.z0+L.h.shape[0]-1); return bool((L.at(L.h,X[k],Z[k])<=Y[k]+1).all())
def routes(L,C=4):   # the easiest walk from the crash to every cell: 1.7 m/s on the flat, slower with the square of the slope (fits the v3.1 minutes), none over 42 degrees, none on open water, ice at twice the cost
    H=L.h[::C,::C]; N,M=H.shape; op=L.open[::C,::C]; ic=L.ice[::C,::C]; D=np.full(H.shape,np.inf); P=-np.ones(H.shape,int); j0,i0=round(-L.z0/C),round(-L.x0/C); D[j0,i0]=0; Q=[(0.,j0,i0)]
    while Q:
        v,j,i=heapq.heappop(Q)
        if v>D[j,i]: continue
        for a,b in N8:
            y,x=j+a,i+b
            if 0<=y<N and 0<=x<M and not op[y,x]:
                m=C*math.hypot(a,b); g=math.degrees(math.atan(abs(H[y,x]-H[j,i])/m))
                if g>42: continue
                q=v+m/1.7*(1+(g/20)**2)*(2 if ic[y,x] else 1)
                if q<D[y,x]: D[y,x]=q; P[y,x]=j*M+i; heapq.heappush(Q,(q,y,x))
    def way(x,z):
        j,i=round((z-L.z0)/C),round((x-L.x0)/C); W=[(x,z)]
        while P[j,i]>=0: j,i=divmod(P[j,i],M); W.append((i*C+L.x0,j*C+L.z0))
        return np.array(W[::-1])
    return D,way,C
def count(L,x,z,way,see):
    T=L.T; t=np.sort(np.hypot(T[:,0]-x,T[:,1]-z)); c,r=round(x-L.x0),round(z-L.z0); cut=lambda F:F[r-R2:r+R2+1,c-R2:c+R2+1]; H,op,ic=cut(L.h),~cut(L.open),cut(L.ice); D=flow(H,op); A=[]
    for a in range(0,360,10):
        u,v=math.sin(math.radians(a)),math.cos(math.radians(a)); ij=lambda m:(round(R2+v*m),round(R2+u*m)); ring=[ij(m) for m in range(R0,R1+1,5)]; first=next((m for m in range(55,4,-1) if clear(H,R2,R2,R2+u*m,R2+v*m,1.6,.8)),0); hm=np.array([H[ij(m)] for m in range(56)]); K=[D[q]/m for q,m in zip(ring,range(R0,R1+1,5))]; good=[k for k in K if np.isfinite(k)]
        why='open' if good else 'open water' if any(not op[q] for q in ring) else 'steep'; A.append(dict(a=a,state='ice' if good and any(ic[ij(m)] for m in range(5,56)) else why,cost=round(float(np.median(good)),1) if good else None,first=first,rise=round(float(hm[40:].mean()-hm[0]),1)))
    d=np.r_[0,np.cumsum(np.hypot(*np.diff(way,axis=0).T))]; g=np.arange(0,d[-1],1.); wx,wz=np.interp(g,d,way[:,0]),np.interp(g,d,way[:,1]); hh=L.at(L.h,wx,wz); ice=L.at(L.ice.astype(float),wx,wz,0)>.5; opn=L.at(L.open.astype(float),wx,wz,0)>.5; s=np.degrees(np.arctan((hh[5:]-hh[:-5])/5)); b=int(np.abs(s).argmax()); sec=(1+(np.degrees(np.arctan(np.abs(np.gradient(hh))))/20)**2).sum()/1.7; home=np.diff(hh[::-1])
    n=lambda q:sum(a['state']==q for a in A); m=lambda f:sum(1 for a in A if f(a))
    return dict(xz=[round(x,1),round(z,1)],straight=round(math.hypot(x,z)),bearing=round(math.degrees(math.atan2(x,z))%360),tree_near=round(float(t[0])),trees60=int((t<=60).sum()),trees100=int((t<=100).sum()),trees_xz=[[round(float(p),1),round(float(q),1)] for p,q in T[np.hypot(T[:,0]-x,T[:,1]-z)<=150]],dirs=A,dirs_land=n('open'),dirs_ice=n('ice'),dirs_water=n('open water'),dirs_steep=n('steep'),first_min=min(a['first'] for a in A),late_dirs=m(lambda a:a['first']<40),higher=m(lambda a:a['rise']>3),lower=m(lambda a:a['rise']<-3),steep25=round(L.steep(x,z),1),water_m=round(float(L.at(L.dw,x,z)[0])),
        home_m=round(float(d[-1])),home_min=round(float(sec/60),1),home_up=round(float(home[home>0].sum())),home_down=round(float(-home[home<0].sum())),way_steep=round(float(abs(s[b]))),way_steep_at=round(float(d[-1]-g[b])),way_over15=int((np.abs(s)>15).sum()),way_ice=int(ice.sum()),way_water=int(opn.sum()),watcher_place=see(x,z),watcher_way=round(100*float(np.mean([see(p,q) for p,q in zip(wx[::10],wz[::10])]))),way=[[round(float(p),1),round(float(q),1)] for p,q in way])
F=_y[1]; O=[]
for w in W:
    s=w['seed']; q=plain(s); d=q['d']; see=lambda x,z:bool(q['vis'][int((d['start'][1]+z)/d['cell']),int((d['start'][0]+x)/d['cell'])])
    for k,p in enumerate(w['proof_places']):   # the way is found again on the fine ground: v3.1's was planned on 9.8 m cells and could not see creeks
        L=Land(f'{F}/g{s}_{k}',*BOX[s][k]); x,z=p['sleeper_from_crash_xz']; D,way,C=routes(L); old=count(L,x,z,np.array(p['way']),see); O.append(dict(land='new',seed=s,place=k+1,old_way={a:old[a] for a in('home_m','home_min','way_steep','way_ice','way_water')},**count(L,x,z,way(x,z),see)))
SEAT={1:((1798.0,201.4,1192.0),17.3),2:((1779.1,152.2,1187.9),-14.1),3:((-2377.0,305.6,580.7),10.4)}
for s,((sx,sy,sz),h0) in SEAT.items():
    L=Land(f'{F}/live{s}_0',-600,-600,1200,1200); L.T=L.T-[8,-130]; ex,ez=sx-8,sz+130; k=1-65/math.hypot(ex,ez); eye=(ex*k,sy+925,ez*k); D,way,C=routes(L); see=lambda x,z:sight(L,eye,x,z); K=[]; no=dict(ring=0,steep=0,water=0,unseen=0,noway=0)
    for z in range(-460,461,10):
        for x in range(-460,461,10):
            if not 300<=math.hypot(x,z)<=460: continue
            no['ring']+=1; t=np.hypot(L.T[:,0]-x,L.T[:,1]-z)
            if float(L.at(L.dw,x,z)[0])<=29: no['water']+=1; continue
            if L.steep(x,z)>19: no['steep']+=1; continue
            if not see(x,z): no['unseen']+=1; continue
            v=D[round((z+600)/C),round((x+600)/C)]
            if not np.isfinite(v): no['noway']+=1; continue
            K.append((v/60-1.2*min(4,int((t<=60).sum()))-.4*min(8,int((t<=100).sum())),x,z))
    # the picks: first by what a first fight needs (he sees them come, wood, a gentle way), then 150 m apart, 250 m if possible
    R=[]
    for v,x,z in sorted(K):
        if any(math.hypot(x-r[1],z-r[2])<20 for r in R): continue
        T=np.hypot(L.T[:,0]-x,L.T[:,1]-z)
        if (T<=60).sum()<2: continue
        o=count(L,float(x),float(z),way(x,z),see); R.append((o['late_dirs']*.5+max(0,40-o['first_min'])*.1+max(0,o['way_steep']-12)*.15+o['way_over15']*.03+o['way_ice']*.015+o['home_min']*.5-1.2*min(5,o['trees60'])-.4*min(9,o['trees100']),x,z))
    R.sort(); P=[]
    for gap in(250,150):
        for v,x,z in R:
            if len(P)<3 and all(math.hypot(x-a,z-b)>=gap for a,b in P): P.append((x,z))
    print('seed',s,no,'good',len(K),'picked',P)
    for k,(x,z) in enumerate(P): O.append(dict(land='game',seed=s,place=k+1,found=len(K),looked=no['ring'],**count(L,float(x),float(z),way(x,z),see)))
for o in O: print(o['land'],o['seed'],o['place'],{k:v for k,v in o.items() if k not in('land','seed','place','trees_xz','dirs','way')})
json.dump(O,open(_y[2],'w'))
