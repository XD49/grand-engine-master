# LD-RAID-GROUND-1: the nine proof places counted on the game's own ground (1 m, patch/raid.cs.txt) with the swarm's own step rule. LDGEN2_DATA=<dumps> python raid1.py <raid dump folder> <out.json>
import sys; _y=sys.argv; sys.argv=[_y[0],'','']
from sleeper1 import *; import json,heapq
from free3 import sees
sys.argv=_y; UP,DOWN,CC=.9,2.5,4   # SwarmSettings: maxStepM a cell up, dropM down, climbCost. Water closed. 1 m cells, window 128 m
R0,R1,R2=40,55,64
W=[w for w in json.load(open('reports/level/ld-sleeper-1/sleepers.json'))['worlds'] if w['seed'] in(1,2,3)]
BOX={1:((-150,-150,633,496),(-150,-424,456,574),(-571,-179,721,329)),2:((-150,-159,721,309),(-365,-375,515,525),(-355,-150,505,662)),3:((-150,-150,309,623),(-150,-346,672,496),(-581,-218,731,368))}
N8=[(-1,-1),(-1,0),(-1,1),(0,-1),(0,1),(1,-1),(1,0),(1,1)]; DIR=['N','NE','E','SE','S','SW','W','NW']
def flow(h,op):   # steps to the middle from every cell, by the swarm's cost (all steps cost 1 + 4 x rise, corners too)
    n=h.shape[0]; D=np.full((n,n),np.inf); c=n//2; D[c,c]=0; Q=[(0,c,c)]
    while Q:
        v,j,i=heapq.heappop(Q)
        if v>D[j,i]: continue
        for a,b in N8:
            y,x=j+a,i+b
            if 0<=y<n and 0<=x<n and op[y,x]:
                r=h[j,i]-h[y,x]   # the machine goes from (y,x) down the flow to (j,i)
                if r>UP or r<-DOWN: continue
                q=v+1+round(max(0,r)*CC)
                if q<D[y,x]: D[y,x]=q; heapq.heappush(Q,(q,y,x))
    return D
def clear(h,x0,y0,x1,y1,e0,e1):   # sight over the ground from an eye e0 up to a thing e1 up
    m=max(2,int(math.hypot(x1-x0,y1-y0))); t=np.arange(1,m)/m; g=lambda x,y:map_coordinates(h,[np.atleast_1d(y),np.atleast_1d(x)],order=1); a,b=g(x0,y0)[0]+e0,g(x1,y1)[0]+e1
    return bool((a+(b-a)*t>=g(x0+(x1-x0)*t,y0+(y1-y0)*t)-.02).all())
import math; from scipy.ndimage import map_coordinates
O=[]
for w in W:
    s=w['seed']; q=plain(s); d=q['d']; eye=q['eye']
    for k,p in enumerate(w['proof_places']):
        x0,z0,nx,nz=BOX[s][k]; h,wl=np.fromfile(f'{_y[1]}/g{s}_{k}.bin','<f4').reshape(2,nz,nx); T=np.loadtxt(f'{_y[1]}/g{s}_{k}.txt',ndmin=2); sx,sz=p['sleeper_from_crash_xz']; px,pz=sx-x0,sz-z0
        t=np.sort(np.hypot(T[:,0]-sx,T[:,1]-sz)); c,r=int(round(px)),int(round(pz)); H=h[r-R2:r+R2+1,c-R2:c+R2+1]; op=~(wl>h)[r-R2:r+R2+1,c-R2:c+R2+1]; D=flow(H,op)
        A=[]
        for a in range(0,360,10):
            u,v=math.sin(math.radians(a)),math.cos(math.radians(a)); C=[]; V=[]; first=0; wet=False
            for m in range(R0,R1+1,5): i,j=int(round(R2+u*m)),int(round(R2+v*m)); C.append(D[j,i]/m); V.append(clear(H,R2,R2,i,j,1.6,.8)); wet|=not op[j,i]
            for m in range(55,4,-1):
                if clear(H,R2,R2,R2+u*m,R2+v*m,1.6,.8): first=m; break
            hm=np.array([H[int(round(R2+v*m)),int(round(R2+u*m))] for m in range(0,56)]); A.append(dict(a=a,cost=round(float(np.median(C)),2) if np.isfinite(C).any() else None,open=bool(np.isfinite(C).any()),sees=sum(V),first=first,rise=round(float(hm[40:].mean()-hm[0]),1),wet=wet,steep=round(float(np.degrees(np.arctan(np.abs(np.diff(hm)).max()))))))
        way=np.array(p['way']); L=np.r_[0,np.cumsum(np.hypot(*np.diff(way,axis=0).T))]; g=np.arange(0,L[-1],1.); wx,wz=np.interp(g,L,way[:,0])-x0,np.interp(g,L,way[:,1])-z0; hh=map_coordinates(h,[wz,wx],order=1); ice=map_coordinates((wl>h).astype(float),[wz,wx],order=0)>.5
        st=np.degrees(np.arctan((hh[5:]-hh[:-5])/5)); b=int(np.abs(st).argmax()); home=hh[::-1]; dh=np.diff(home); vis=[bool(q['vis'][min(d['N']-1,int((d['start'][1]+z)/d['cell'])),min(d['N']-1,int((d['start'][0]+x)/d['cell']))]) for x,z in way]
        near=g>=L[-1]-150   # his last 150 m from the place: the escape
        O.append(dict(seed=s,place=k+1,from_crash=[sx,sz],bearing=p['bearing_from_crash'],straight=p['straight'],faces=p['faces'],easy_v31=p['easy'],tree_near=round(float(t[0])),trees60=int((t<=60).sum()),trees100=int((t<=100).sum()),tree_list=[round(float(v)) for v in t[:8]],trees_xz=[[round(float(a_),1),round(float(b_),1)] for a_,b_ in T[np.hypot(T[:,0]-sx,T[:,1]-sz)<=130]],
          dirs=A,open_dirs=sum(a['open'] for a in A),hard_dirs=sum(a['open'] and a['cost']>2.5 for a in A),seen_at_start=sum(a['sees']>=2 for a in A),first_min=min(a['first'] for a in A),first_med=int(np.median([a['first'] for a in A])),above=sum(a['rise']>3 for a in A),below=sum(a['rise']<-3 for a in A),
          home_m=round(float(L[-1])),home_min=p['walk_min'],home_up=round(float(dh[dh>0].sum())),home_down=round(float(-dh[dh<0].sum())),steepest_way_deg=round(float(abs(st[b]))),steepest_at_from_place=round(float(L[-1]-g[b])),steep15_m=int((np.abs(st)>15).sum()),steepest_escape_deg=round(float(np.abs(st[near[:-5]]).max())),ice_m=int(ice.sum()),
          watcher_sees_place=bool(vis[-1]),watcher_sees_way=round(100*float(np.mean(vis))),steep25=round(max(float(np.degrees(np.arctan(np.abs(np.diff([h[int(round(pz+math.cos(math.radians(a))*m)),int(round(px+math.sin(math.radians(a))*m))] for m in range(26)])).max()))) for a in range(0,360,10)),1)))
        o=O[-1]; print(s,k+1,{a:b for a,b in o.items() if a not in('dirs','trees_xz','seed','place','from_crash','tree_list')},o['tree_list']); print('    first',[a['first'] for a in A],'\n    rise',[a['rise'] for a in A],'\n    cost',[a['cost'] for a in A])
json.dump(O,open(_y[2],'w'))
