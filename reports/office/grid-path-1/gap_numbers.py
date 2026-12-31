# the swarm map's rule (SwarmRig.Walls 227-247, WallAhead 249-259) worked out outside the game
import math,random
random.seed(7)
def boxpiece(cx,cz,yaw,lx=1.0,lz=.375):
    c,s=abs(math.cos(yaw)),abs(math.sin(yaw)); hx=(lx*c+lz*s)/2; hz=(lx*s+lz*c)/2
    return (cx-hx,cz-hz,cx+hx,cz+hz)
def corners(cx,cz,yaw,lx=1.0,lz=.375):
    c,s=math.cos(yaw),math.sin(yaw); return [(cx+u*lx/2*c-v*lz/2*s, cz+u*lx/2*s+v*lz/2*c) for u,v in((1,1),(1,-1),(-1,-1),(-1,1))]
def pd(p,a,b):
    dx,dz=b[0]-a[0],b[1]-a[1]; t=max(0,min(1,((p[0]-a[0])*dx+(p[1]-a[1])*dz)/(dx*dx+dz*dz))); return math.hypot(p[0]-a[0]-t*dx,p[1]-a[1]-t*dz)
def polyd(P,Q):
    return min(min(pd(p,Q[i],Q[(i+1)%4]) for p in P for i in range(4)),min(pd(q,P[i],P[(i+1)%4]) for q in Q for i in range(4)))
def scene(base,rel,g,n=7):
    ox,oz=random.random(),random.random(); L=[];d=(math.cos(base),math.sin(base))
    for i in range(n): L.append((ox-(i+.5)*d[0],oz-(i+.5)*d[1],base))
    e=(math.cos(base+rel),math.sin(base+rel))
    def right(t): return [(ox+t*d[0]+(i+.5)*e[0],oz+t*d[1]+(i+.5)*e[1],base+rel) for i in range(n)]
    lo,hi=0,4
    for _ in range(18):
        m=(lo+hi)/2; r=right(m)[0]
        if polyd(corners(*L[0]),corners(*r))<g: lo=m
        else: hi=m
    return L,right(hi),(ox+hi/2*d[0],oz+hi/2*d[1]),base+rel/2
def cells(ps):
    m={}
    for k,p in enumerate(ps):
        b=boxpiece(*p)
        for i in range(math.floor(b[0]),math.floor(b[2])+1):
            for j in range(math.floor(b[1]),math.floor(b[3])+1): m.setdefault((i,j),k)
    return m
def opened(L,R,mid,ang):
    m=cells(L+R); n=(-math.sin(ang),math.cos(ang)); R0=4
    st=[];side=lambda c:(c[0]+.5-mid[0])*n[0]+(c[1]+.5-mid[1])*n[1]
    ok=lambda c: c not in m and math.hypot(c[0]+.5-mid[0],c[1]+.5-mid[1])<R0
    ci,cj=math.floor(mid[0]),math.floor(mid[1])
    al=[(i,j) for i in range(ci-5,ci+6) for j in range(cj-5,cj+6) if ok((i,j))]
    st=[c for c in al if side(c)<-2.0]; seen=set(st)
    while st:
        c=st.pop()
        if side(c)>2.0: return True
        for d in((1,0),(-1,0),(0,1),(0,-1)):
            q=(c[0]+d[0],c[1]+d[1])
            if q not in seen and ok(q): seen.add(q); st.append(q)
    return False
N=1500
print("share of placings where the map shows a way through; rel angle down, gap m across")
G=[.1,.25,.5,.75,.95,1.0,1.05,1.25,1.5,1.75,2.0,2.25,2.5,3.0]; print("rel  "+" ".join(f"{g:5.2f}" for g in G))
for name,bases,rels in [("world grid, all square",[0],[0]),("90 base, rel 45",[0],[45]),("both 15 steps, rel 15",range(0,360,15),[15]),("rel 30",range(0,360,15),[30]),("rel 45",range(0,360,15),[45]),("rel 60",range(0,360,15),[60]),("rel 90",range(0,360,15),[90]),("rel 0 turned any",range(15,90,15),[0])]:
    out=[]
    for g in G:
        k=0
        for _ in range(N):
            b=math.radians(random.choice(list(bases))); r=math.radians(random.choice(rels))*random.choice((1,-1)); k+=opened(*scene(b,r,g))
        out.append(k/N)
    print(f"{name:24s}"+" ".join(f"{100*o:5.1f}" for o in out))
# stands without gnawing: at a wall cell's border (entry over one side), the piece the map keeps is farther than sqrt(1.4^2-0.5^2)
lim=math.sqrt(1.4*1.4-.25)
def noreach(ps,near=None):
    m=cells(ps); bad=tot=0
    for (i,j),k in m.items():
        if near and math.hypot(i+.5-near[0],j+.5-near[1])>1.6: continue
        b=boxpiece(*ps[k])
        for (di,dj) in((1,0),(-1,0),(0,1),(0,-1)):
            if (i+di,j+dj) in m: continue
            for q in range(5):
                f=(q+.5)/5; x,z=((i+1 if di==1 else i),j+f) if di else (i+f,(j+1 if dj==1 else j))
                cx=max(b[0],min(b[2],x)); cz=max(b[1],min(b[3],z)); tot+=1; bad+=math.hypot(cx-x,cz-z)>=lim
    return bad,tot
print("border places from which the kept piece is out of gnawing reach, %")
for name,bases,rels,gaps in [("one straight wall, square",[0],[0],None),("one wall, 15",[15],[0],None),("one wall, 30",[30],[0],None),("one wall, 45",[45],[0],None),("square, gap 0-1",[0],[0],1),("wedge rel 15, gap 0-1",range(0,360,15),[15],1),("wedge rel 30, gap 0-1",range(0,360,15),[30],1),("wedge rel 45, gap 0-1",range(0,360,15),[45],1),("45 steps only, rel 45",range(0,360,45),[45],1)]:
    B=T=0
    for _ in range(3000):
        b=math.radians(random.choice(list(bases))); r=math.radians(rels[0])*random.choice((1,-1)); L,R,mid,a=scene(b,r,random.random() if gaps else 0)
        x,y=noreach(L+R,mid if gaps else None); B+=x;T+=y
    print(f"{name:28s} {100*B/T:.2f}  ({T} places)")
for a in (0,15,30,45):
    b=boxpiece(0,0,math.radians(a)); p=boxpiece(0,0,math.radians(a),.5,.5); print(a,"deg: world box of a straight piece",round(b[2]-b[0],2),"x",round(b[3]-b[1],2),"post",round(p[2]-p[0],2))
