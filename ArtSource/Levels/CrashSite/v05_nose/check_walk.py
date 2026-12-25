# Walks him from the wood pile into the nose and back, on seed 1 as it really lies, with a body that moves as Unity's CharacterController does.
#   blender -b --factory-startup -P check_walk.py -- <walks_seed1_holds_and_way_lost.txt> <scratch folder>      writes check.json here and top5.json (for top_view.py) there
# The log is the office's (branch office/walks-2, reports/office/walks-2/). It gives the ground (where he stood), the lean of the steel (where he touched it) and the push tests the body is checked against.
# In short, what the body does: up 0.3 m, along, down. If his foot comes down on steel steeper than 55 degrees, the move is done again with no step, and then every slope counts as a wall. That is what held him.
import sys, os, re, json, math, random; H=os.path.dirname(os.path.abspath(__file__)); LOG,OUT=sys.argv[sys.argv.index("--")+1:][:2]; sys.dont_write_bytecode=True; sys.path.insert(0,H+"/../v04_nose"); from lay import *
K=("HULL_Nose","COL_BERM_Wedge_Nose","COL_BERM_E_08","COL_BERM_W_06","COL_BERM_NoseBank")
C=H+"/../"; F={"v03":("v03_drifts/CrashSite_v03.fbx","v03_drifts/CrashDrifts_col.fbx"),"v04":("v04_nose/CrashSite_v04.fbx","v04_nose/CrashDrifts_col.fbx"),"v05":("v05_nose/CrashSite_v05.fbx","v05_nose/CrashDrifts_col.fbx")}
RAW={k:load([C+x for x in f]) for k,f in F.items()}; S={k:{a:v for a,v in o.items() if a.startswith(K)} for k,o in RAW.items()}
c15,s15=math.cos(math.radians(15)),math.sin(math.radians(15))
def mod(x,y,z): dx,dz=x-8.2,z+129.5; return np.array((-(dx*c15-dz*s15),-(dx*s15+dz*c15),y-17.5))
def wor(p): a,b=-p[0],-p[1]; return a*c15+b*s15+8.2,-a*s15+b*c15-129.5
T_=open(LOG,encoding="utf8").read(); pts={}
for m in re.finditer(r"at \((-?[\d.]+), (-?[\d.]+), (-?[\d.]+)\)[^\n]*?touching (?:now: )?([^\n;]*)",T_): pts[tuple(map(float,m.groups()[:3]))]=m.group(4)
P=[(mod(*p),k) for p,k in pts.items()]
R=.39
def capz(b,x,y):                       # lowest foot height at which a round-bottomed body rests on the surface b
    best=-9
    for r,n in ((0,1),(.13,8),(.26,8),(.36,8)):
        for i in range(n):
            a=2*math.pi*i/n; h=b.ray_cast(V((x+r*math.cos(a),y+r*math.sin(a),9)),V((0,0,-1)))
            if h[0] is not None: best=max(best,h[0].z-(R-math.sqrt(R*R-r*r)))
    return best
bank=B.FromPolygons(*S["v03"]["COL_BERM_Wedge_Nose_Open"]); E8=B.FromPolygons(*S["v03"]["COL_BERM_E_08"])
A=[];y=[];tag=[]
for p,k in P:
    if "HULL" in k: continue
    if "Wedge" in k:
        h=capz(bank,p[0],p[1]); 
        if h<0: continue
    elif "E_08" in k: h=max(0,capz(E8,p[0],p[1]))
    else: h=0
    A.append((p[0],p[1])); y.append(p[2]-h); tag.append(k[:12])
A=np.array(A); y=np.array(y); O=np.array((24.,31.)); q=A-O
def basis(u): return np.c_[np.ones(len(u)),u[:,0],u[:,1],u[:,0]**2,u[:,0]*u[:,1],u[:,1]**2]
# robust fit, curve kept small
X=basis(q); w=np.ones(len(y))
for _ in range(20): L=np.diag([0,0,0,.3,.3,.3]); co=np.linalg.solve(X.T*w@X+L,X.T*w@y); r=y-X@co; w=1/np.maximum(.03,abs(r))*.03
G_=lambda x,y_:float((basis(np.array([[x-O[0],y_-O[1]]]))@co)[0])
r_g=r.std()
def laid(kind,adj=(0,0,0)):
    g=(co[1]+2*co[3]*0,co[2]); o=S[kind]; L,_,i=lay(o,(co[1],co[2])); T=i[2]
    c=V((22.7,32.5,0)); 
    out={}
    for n,(v,t) in o.items():
        if n.startswith("COL"): out[n]=([V((a.x,a.y,a.z+G_(a.x,a.y))) for a in v],t)
        else:
            M2=M.Translation((0,0,adj[2]))@M.Translation(c)@M.Rotation(adj[0],4,"X")@M.Rotation(adj[1],4,"Y")@M.Translation(-c)
            w=[M2@V((a.x,a.y,a.z+co[0]-co[1]*O[0]-co[2]*O[1])) for a in L[n][0]]; out[n]=(w,t)
    return out
HP=[p for p,k in P if "HULL_Nose" in k and "Mid" not in k]; 
def res(a):
    b=B.FromPolygons(*laid("v03",a)["HULL_Nose"]); e=[]
    for p in HP: e.append(min(b.find_nearest(V((p[0],p[1],p[2]+z)))[3] for z in np.arange(R,1.8-R+.01,.1))-R)
    return e
r0=np.array(res((0,0,0))); print("as laid: gap to the steel at his touching points",r0.round(2))
x=np.zeros(3); f=lambda a: np.array(res(a)); lam=1.
cost=lambda r:np.sum(np.sqrt(1+(r/.03)**2)-1)
r=f(x)
for it in range(14):
    J=np.stack([(f(x+d)-r)/s for d,s in ((np.eye(3)[i]*h,h) for i,h in enumerate((.004,.004,.01)))],1); w=1/np.sqrt(1+(r/.03)**2)
    dx=-np.linalg.solve(J.T*w@J+np.eye(3)*1e-3*lam,J.T*w@r); r2=f(x+dx)
    if cost(r2)<cost(r): x,r=x+dx,r2; lam*=.3
    else: lam*=10
print("adj",x.round(4),r.round(2)); adj=list(x)
RR,CO,STEP,HT=.35,.04,.30,1.8; UP=V((0,0,1))
class PX:
    lim=math.cos(math.radians(55)); wexstep=False; flat=True; hf=True; slack=0.
    def __init__(s,L):
        s.b=[(n,B.FromPolygons(v,t),v,t) for n,(v,t) in L.items()]
        gv=[];gt=[];n=60;x0,x1,y0,y1=20,30,27,39                 # the ground as a mesh, 0.25 m cells like the game's
        for j in range(n+1):
            for i in range(n+1): x=x0+(x1-x0)*i/n; y_=y0+(y1-y0)*j/n; gv.append(V((x,y_,G_(x,y_))))
        for j in range(n):
            for i in range(n): a=j*(n+1)+i; gt+=[(a,a+1,a+n+2),(a,a+n+2,a+n+1)]
        s.b.append(("ground",B.FromPolygons(gv,gt),gv,gt)); s.zs=np.linspace(RR,HT-RR,9)
        s.flatn={"ground"}
    def near(s,p,maxd):
        m=None
        for n,b,v,t in s.b:
            for cz in s.zs:
                q=V((p.x,p.y,p.z+cz)); h=b.find_nearest(q,maxd+RR)
                if h[0] is not None and (m is None or h[3]<m[0]): m=(h[3],q-h[0],h[0],h[1],n,h[2],v,t)
        return m
    def sweep(s,p,d,l):                 # distance to first touch, the hit
        t=0; pm=None
        for _ in range(60):
            c=p+d*t; m=s.near(c,l-t+.02)
            if m is None: return None
            gap=m[0]-RR
            if gap<.0008:
                if m[1].dot(d)<-1e-5: return t,m
                t+=.002                # moving off or along: creep past
            else: t+=gap
            if t>l: return None
        return t,m
    def rec(s,p):                       # overlap recovery
        for _ in range(6):
            m=s.near(p,0)
            if m is None or m[0]>=RR-1e-4: break
            p=p+m[1].normalized()*(RR-m[0]+.0005)
        return p
    def dosweep(s,p,disp,it,kind,wex):
        s.tri=None
        if disp.length<1e-7: return p,0
        tgt=p+disp; od=disp.normalized(); n=0
        while it>0:
            it-=1; d=tgt-p; l=d.length
            if l<=.0005: break
            d.normalize()
            if d.dot(od)<=0: break
            r=s.sweep(p,d,l+CO)
            if r is None: p=tgt; break
            t,m=r; n+=1; s.tri=m; s.touched.add(m[4])
            if t>CO: p=p+d*min(l,t-CO)
            if t>=l+CO: break
            N=m[1].normalized()
            if kind=="side" and wex and s.flat:
                N=V((N.x,N.y,0)); 
                if N.length<1e-4: N=m[1].normalized()
                N.normalize()
            rem=(tgt-p).length; T=d-N*d.dot(N); tgt=p+T*rem if kind!="down" or not s.hf else p+T*rem
        return p,n
    def pas(s,p,disp,wex):
        z0=p.z; side=V((disp.x,disp.y,0)); up=V((0,0,max(0,disp.z))); dn=V((0,0,min(0,disp.z)))
        st=STEP if side.length>0 and not (wex and not s.wexstep) else 0
        p,_=s.dosweep(p,up+UP*st,1,"up",wex); 
        p,_=s.dosweep(p,side,10,"side",wex)
        dn=dn-UP*st
        if wex and p.z>z0+st: dn=dn-UP*(p.z-z0-st)
        p,n=s.dosweep(p,dn,1,"down",wex); hit=False
        if n and s.tri:
            m=s.tri; N=m[3]; tz=max(m[6][i].z for i in m[7][m[5]])
            if tz-z0>STEP and abs(N.z)<s.lim: hit=True
        return p,hit
    def move(s,p,disp):
        s.touched=set(); p=s.rec(p); q,h=s.pas(p,disp,False); s.wx=h
        if h: q,_=s.pas(p,disp,True)
        return q
def V2(q,z=0): a=mod(q[0],0,q[1]); return V((a[0],a[1],z))
SD=(-.866,-.483); OF=[-.30,-.15,0,.15,.30]; END=(-23.3,-157.8); IN=(-22.6,-154.3)
def plans():
    out=[]
    for i in range(14):
        o=OF[i%5]; sh=lambda p:(p[0]+SD[0]*o,p[1]+SD[1]*o)
        if i%2==0: pts=[sh(p) for p in ((-24.71,-152.06),(-23.21,-151.31),(-22.46,-151.81),(-22.46,-152.56))]+[IN]
        else: pts=[sh((-22.8,-151.7)),sh((-22.6,-152.3)),IN]
        out.append((i+1,sh((-25.7,-152.6)),pts))      # he starts about 0.9 m from the pile's middle
    return out
def ground(w,q):
    p=V2(q,G_(*V2(q)[:2])+1.0); r=w.sweep(p,-UP,2); p=p-UP*(r[0]-CO if r else 0); return p
def go(w,start,pts,tmax=25,v=1.9,fps=30,trace=None):
    p=ground(w,start); T=0;i=0;stops=[];hist=[];best=9e9;tb=0; ar=.35; back=0
    while T<tmax and i<len(pts):
        a=V2(pts[i])-p; a.z=0
        if a.length<(ar if i<len(pts)-1 else .5): i+=1; best=9e9; tb=T; hist=[]; continue
        d=a.normalized()
        if back>0: d=-d; back-=1/fps
        q=w.move(p,d*v/fps-UP*4/fps); T+=1/fps; p=q; hist.append(p.copy())
        if trace is not None: trace.append((*wor(p),p.z+17.5))
        if a.length<best-.05: best=a.length; tb=T
        n=int(2.5*fps)
        if len(hist)>n and (hist[-1]-hist[-n]).length<.3 and back<=0: stops.append(("STOP",wor(p),sorted(w.touched),i)); hist=[]; back=1.; tb=T+2
        elif T-tb>3: stops.append(("slid",wor(p),sorted(w.touched),i)); i+=1; best=9e9; tb=T; hist=[]
    return i>=len(pts),stops,p,T
def show(s): return "; ".join("%s (%.2f, %.2f) at %s"%(a,b[0],b[1],"+".join(n.replace("COL_BERM_","").replace("HULL_","") for n in c)) for a,b,c,_ in s)
T2=re.findall(r"from \((-?[\d.]+), (-?[\d.]+), (-?[\d.]+)\): CharacterController[^\n]*\n[^\n]*north\): ([^\n]*)",T_); w=PX(laid("v03",adj))
def push(w,at,a,show=False):
    p=V(mod(*at)); p0=p.copy(); d=V(mod(at[0]+math.sin(math.radians(a)),at[1],at[2]+math.cos(math.radians(a))))-p
    for k in range(20):
        p=w.move(p,d*.03-UP*.01)
        if show and k<4: print("   ",k,wor(p),round(p.z+17.5,3),w.touched,w.wx)
    return math.hypot(p.x-p0.x,p.y-p0.y)
def cut(v,t,zf):          # segments where a mesh crosses the height function
    out=[]
    for a in t:
        p=[v[i] for i in a]; d=[q.z-zf(q) for q in p]; e=[]
        for i in range(3):
            j=(i+1)%3
            if (d[i]<0)!=(d[j]<0): k=d[i]/(d[i]-d[j]); e.append((p[i]+(p[j]-p[i])*k)[:2])
        if len(e)==2: out.append([list(e[0]),list(e[1])])
    return out
def walks():
    rnd=random.Random(5); a=[(s,p) for _,s,p in plans()]; b=[]; c=[]
    for i in range(60):
        st=(-25.6+rnd.uniform(-.6,.8),-152.2+rnd.uniform(-.8,1.4)); b.append((st,[(-22.62+rnd.uniform(-.35,.35),-151.85+rnd.uniform(-.35,.35)),(-22.5+rnd.uniform(-.2,.2),-152.9+rnd.uniform(-.3,.3)),IN]))
    for i in range(40):
        st=(-22.5+rnd.uniform(-.2,.2),-154.+rnd.uniform(-.3,.3)); c.append((st,[(-22.5+rnd.uniform(-.2,.2),-152.7),(-22.75+rnd.uniform(-.35,.35),-151.7+rnd.uniform(-.35,.35)),(-25.4,-152.0)]))
    return a,b,c

w.wexstep=False; E=[]; seen=set()                                          # 1. does this body move like the game's? the office's push tests (8 sides at every held place) against mine
for x,y_,z,r_ in T2:
    if (x,z) in seen: continue
    seen.add((x,z)); at=tuple(map(float,(x,y_,z))); E+=[a-b for a,b in zip([push(w,at,a) for a in range(0,360,45)],[float(v.split(":")[1]) for v in r_.split()])]
R_={"ground fit rms m":round(float(r_g),3),"steel fit rms m":round(float(np.sqrt(np.mean(r**2))),3),"pushes":len(E),"mean miss m":round(float(np.mean(np.abs(E))),3),"within 0.1 m":int(sum(abs(e)<.1 for e in E))}; print(R_,flush=True)
TOP={}
for k in F:                                                  # 2. the walks on seed 1
    L=laid(k,adj); w=PX(L); R_[k]={}
    for nm,ws in zip(("office 14","in 60","out 40"),walks()):
        ar=st=0; tr=[]
        for s0,pts in ws:
            t=[]; ok,s,p,T=go(w,s0,pts,14,trace=t); q=[x for x in s if x[0]=="STOP"]; ar+=ok; st+=bool(q); tr.append({"line":[[float(c) for c in mod(a,0,b)[:2]] for a,b,_ in t],"stops":[[float(c) for c in mod(x[1][0],0,x[1][1])[:2]] for x in q[:1]]})
        R_[k][nm]={"arrive":ar,"stop":st}
        if nm[0]=="o" and "14" in nm: TOP[k]={"steel":{"%.1f"%h:[[list(e) for e in q] for n,(v,t) in L.items() if n.startswith("HULL") for q in cut(v,t,lambda q:G_(q.x,q.y)+h)] for h in (.3,1.,1.7)},"walks":tr,"snow":{n:[[[p.x,p.y,p.z-G_(p.x,p.y)] for p in v],t] for n,(v,t) in L.items() if n.startswith("COL")}}
    b=B.FromPolygons(*L["HULL_Nose"]); cb=B.FromPolygons(*L["COL_BERM_Wedge_Nose_Open"]); g=9      # 3. the free way: solid snow over 5 cm to the right wall, 0.1 to 1.8 m up
    for x in np.arange(21.5,26,.05):
        for y_ in np.arange(28,33.5,.1):
            h=cb.ray_cast(V((x,y_,9)),V((0,0,-1)))
            if h[0] is not None and h[0].z>G_(x,y_)+.05:
                for u in (.1,.6,1.2,1.8):
                    f=b.ray_cast(V((x,y_,h[0].z+u)),V((1,0,0)),4)
                    if f[0] is not None and f[0].x>24: g=min(g,f[3])
    R_[k]["solid snow to the right wall m"]=round(g,2); print(k,R_[k],flush=True)
same=lambda a,b:len(a[0])==len(b[0]) and all((p-q).length<1e-4 for p,q in zip(a[0],b[0]))
R_["parts that differ v03 -> v05"]=sorted(n for n in set(RAW["v03"])|set(RAW["v05"]) if n not in RAW["v03"] or n not in RAW["v05"] or not same(RAW["v03"][n],RAW["v05"][n])); R_["parts that differ v04 -> v05"]=sorted(n for n in set(RAW["v04"])|set(RAW["v05"]) if n not in RAW["v04"] or n not in RAW["v05"] or not same(RAW["v04"][n],RAW["v05"][n])); R_["hull triangles"]=[len(RAW[k]["HULL_Nose"][1]) for k in F]
print({k:v for k,v in R_.items() if "parts" in k or "tri" in k}); json.dump(R_,open(H+"/check.json","w"),indent=1); json.dump(TOP,open(OUT+"/top5.json","w"))
