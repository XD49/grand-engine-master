# LD-SLEEPER-GAME-2: the sleeper rule on the land the game has today, any seed. Same rule and same count as raid2.py's second half.
# Dumps: patch/raid_game.cs.txt with SCALE=0.75 EDGE=5000, box -592 -730 1200 1200 -> <folder>/liveN_0.bin and its printed lines in <folder>/logN.txt
# python sleeper_game2.py <folder> <out.json> <seed> [x,z ...]   the last: spots the game's own sight line refuses because of land outside the dumped box (printed SEEN ... False); none within 30 m of them is taken
#   OXZ=x,z in the environment: the crash's place in the scene when it is not (8,-130)
#   keep=x,z,e   a place the seed had before, e = 1 if it was easy: it stays when it still passes everything (and is still easy)
#   avoid=x,z   a place used before: nothing within 150 m of it. all   goes on until no place is left inside 540 m and lists them in 'more'
import sys,re,json,math; a_=sys.argv; sys.argv=['raid2.py','','']
src=open('tools/level/ld_gen8/raid2.py',encoding='utf8').read(); exec(src[:src.index('F=_y[1]; O=[]')])
import os; OX,OZ=map(float,os.environ.get('OXZ','8,-130').split(',')); F,s=a_[1],int(a_[3]); log=open(f'{F}/log{s}.txt').read(); sx,sy,sz=map(float,re.search(r'SEAT (\S+) (\S+) (\S+)',log).groups())
L=Land(f'{F}/live{s}_0',-600,-600,1200,1200); L.T=L.T-[OX,OZ]; ex,ez=sx-OX,sz-OZ; k=1-65/math.hypot(ex,ez); eye=(ex*k,sy+925,ez*k); 
def land_seen(x,z):   # CrashWatchRocks.LandSeen: 10 m samples from 1.6 m up, no grace
    y=float(L.at(L.raw,x,z)[0])+1.6; n=math.ceil(math.hypot(eye[0]-x,eye[2]-z)/10); u=np.arange(1,n)/n; X,Z,Y=x+(eye[0]-x)*u,z+(eye[2]-z)*u,y+(eye[1]-y)*u; k=(X>L.x0)&(X<L.x0+1199)&(Z>L.z0)&(Z<L.z0+1199); return bool((L.at(L.raw,X[k],Z[k])<=Y[k]).all())
see=lambda x,z:sight(L,eye,x,z)
c=L.at(L.open.astype(float),0,0,0)[0]>.5; i=L.at(L.ice.astype(float),0,0,0)[0]>.5; crash=dict(steep25=round(L.steep(0,0),1),slope=float(re.search(r'slope (\S+)',log)[1]),on='open water' if c else 'ice' if i else 'land')
op=L.open; shut=edt_(~op)<(1 if s<4 else 5)
if shut[600,600]:   # the crash stands in or beside open water: the way starts with a straight wade to the nearest shore
    r2,ij=edt_(shut,return_indices=True); sj,si=ij[:,600,600]; n=int(r2[600,600])+1; crash['shore_m']=round(float(r2[600,600])); crash['water_deep_m']=round(float(L.h[600,600]-L.raw[600,600]),1)
    for q in np.linspace(0,1,4*n+1): j_,i_=round(600+(sj-600)*q),round(600+(si-600)*q); shut[max(0,j_-4):j_+5,max(0,i_-4):i_+5]=False
L.open=shut; D,way,C=routes(L); L.open=op   # seeds 4 on: the way keeps 5 m off open water (seeds 1 to 3 stay as LD-RAID-GROUND-1 has them)
def easy(o): return o['way_steep']<=20 and o['home_min']<=6 and o['way_water']==0 and o['trees60']>=2 and o['trees100']>=5 and o['late_dirs']<=3
def still(x,z,e):
    if not 300<=math.hypot(x,z)<=540 or max(abs(x),abs(z))>530 or float(L.at(L.dw,x,z)[0])<=29 or L.steep(x,z)>19 or not see(x,z) or not land_seen(x,z) or any(math.hypot(x-u,z-v)<=30 for u,v in BAD) or not np.isfinite(D[round((z+600)/C),round((x+600)/C)]): return None
    o=count(L,x,z,way(x,z),see); return None if e and not easy(o) else (-99,x,z,o)
def search(lo,hi,need):
    K=[]; no=dict(ring=0,steep=0,water=0,unseen=0,noway=0,wood=0)
    for z in range(-hi,hi+1,10):
        for x in range(-hi,hi+1,10):
            if not lo<=math.hypot(x,z)<=hi or max(abs(x),abs(z))>530: continue   # 530: the count needs 62 m of land on every side
            no['ring']+=1
            if any(math.hypot(x-u,z-v)<=30 for u,v in BAD): no['unseen']+=1; continue
            if any(math.hypot(x-u,z-v)<150 for u,v in USED): continue
            t=np.hypot(L.T[:,0]-x,L.T[:,1]-z)
            if float(L.at(L.dw,x,z)[0])<=29: no['water']+=1; continue
            if L.steep(x,z)>19: no['steep']+=1; continue
            if not see(x,z) or not land_seen(x,z): no['unseen']+=1; continue
            v=D[round((z+600)/C),round((x+600)/C)]
            if not np.isfinite(v): no['noway']+=1; continue
            if (t<=60).sum()<need: no['wood']+=1
            K.append((v/60-1.2*min(4,int((t<=60).sum()))-.4*min(8,int((t<=100).sum())),x,z))
    R=[]
    for v,x,z in sorted(K):
        if any(math.hypot(x-r[1],z-r[2])<20 for r in R): continue
        T=np.hypot(L.T[:,0]-x,L.T[:,1]-z)
        if (T<=60).sum()<need: continue
        o=count(L,float(x),float(z),way(x,z),see); R.append((o['late_dirs']*.5+max(0,40-o['first_min'])*.1+max(0,o['way_steep']-12)*.15+o['way_over15']*.03+o['way_ice']*.015+o['home_min']*.5-1.2*min(5,o['trees60'])-.4*min(9,o['trees100']),x,z,o))
    R.sort(key=lambda r:r[:3]); return R,no,len(K)
ALL='all' in a_; USED=[tuple(map(float,q[6:].split(','))) for q in a_[4:] if q.startswith('avoid=')]; BAD=[tuple(map(float,q.split(','))) for q in a_[4:] if q!='all' and not q.startswith(('avoid=','keep='))]; best=None; tried=[]; KEEP=[r for r in (still(*map(float,q[5:].split(','))) for q in a_[4:] if q.startswith('keep=')) if r]
for lo,hi,need in((300,460,2),(300,540,2),(300,540,1),(300,540,0)):   # nearer first; then farther; then with less wood
    R,no,n=search(lo,hi,need); P=list(KEEP)
    for gap in(250,150):
        for r in R:
            if len(P)<3 and all(math.hypot(r[1]-q[1],r[2]-q[2])>=gap for q in P): P.append(r)
    tried.append(dict(ring=[lo,hi],trees60=need,good=n,refused=no,places=len(P)))
    if best is None or len(P)>len(best[0]): best=(P,[lo,hi],need)
    if len(P)==3: break
M=[]
if ALL:   # what is left after the first three, nearer and better wooded first
    for lo,hi,need in((300,460,2),(300,540,2),(300,540,1),(300,540,0)):
        for r in search(lo,hi,need)[0]:
            if all(math.hypot(r[1]-q[1],r[2]-q[2])>=150 for q in best[0]+M): M.append(r)
O=[]
for r in best[0]:
    o=r[3]; x,z=o['xz']; i,j=round(x+600),round(z+600); w=L.raw[j-10:j+11,i-10:i+11]; g=np.arange(-10,11); gx=(w*g).sum(); gz=(w*g[:,None]).sum(); O.append(dict(place=len(O)+1,easy=easy(o),faces=round(math.degrees(math.atan2(-gx,-gz))%360),**o))
json.dump(dict(seed=s,crash=crash,ring=best[1],trees60_at_least=best[2],tried=tried,places=O,more=[dict(xz=r[3]['xz'],easy=easy(r[3]),trees60=r[3]['trees60'],home_min=r[3]['home_min'],way_steep=r[3]['way_steep']) for r in M]),open(a_[2],'w'))
print(s,crash,'ring',best[1],'wood',best[2],[(o['xz'],'E' if o['easy'] else '-',o['trees60'],o['trees100'],o['way_steep'],o['way_ice'],o['home_min'],o['late_dirs']) for o in O],tried[-1]['refused'],tried[-1]['good'],flush=True)
