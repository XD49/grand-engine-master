# LD-SLEEPER-FAR-1: sleeper places farther out than 540 m, on the land the game has today, crash places of LD-CRASH-PLACE-1 version 2
# python sleeper_far1.py <folder with liveN_0.bin, 3000x3000 round the crash, and logN.txt> <out.json> <seed> <crash x> <crash z> [x,z of the listed places ...]
import sys,re,json,math; a_=sys.argv; sys.argv=['raid2.py','','']
src=open('tools/level/ld_gen8/raid2.py',encoding='utf8').read(); exec(src[:src.index('F=_y[1]; O=[]')]); src=None
F,s=a_[1],int(a_[3]); OX,OZ=map(float,a_[4:6]); USED=[tuple(map(float,q.split(','))) for q in a_[6:]]; log=open(f'{F}/log{s}.txt').read(); sx,sy,sz=map(float,re.search(r'SEAT (\S+) (\S+) (\S+)',log).groups())
HB=1500; RINGS=((300,540),(540,750),(750,1000),(1000,1400)); L=Land(f'{F}/live{s}_0',-HB,-HB,2*HB,2*HB); L.T=L.T-[OX,OZ]; ex,ez=sx-OX,sz-OZ; k=1-65/math.hypot(ex,ez); eye=(ex*k,sy+925,ez*k); see=lambda x,z:sight(L,eye,x,z)
def land_seen(x,z):   # CrashWatchRocks.LandSeen
    y=float(L.at(L.raw,x,z)[0])+1.6; n=math.ceil(math.hypot(eye[0]-x,eye[2]-z)/10); u=np.arange(1,n)/n; X,Z,Y=x+(eye[0]-x)*u,z+(eye[2]-z)*u,y+(eye[1]-y)*u; k=(X>L.x0)&(X<L.x0+2*HB-1)&(Z>L.z0)&(Z<L.z0+2*HB-1); return bool((L.at(L.raw,X[k],Z[k])<=Y[k]).all())
px,pz=map(float,re.search(r'spawn (\S+) (\S+)',log).groups()); XE=(-px-OX,5000-px-OX); ZE=(-pz-OZ,5000-pz-OZ); inside=lambda x,z:XE[0]+60<=x<=XE[1]-60 and ZE[0]+60<=z<=ZE[1]-60   # the game's map is 5000 m across (ValleyNet.worldM); the ground beyond is only a filler slope
op=L.open; L.open=edt_(~op)<5; D,way,C=routes(L); L.open=op; K=[]; no=dict(looked=0,steep=0,water=0,unseen=0,noway=0)
for z in range(-1400,1401,10):
    for x in range(-1400,1401,10):
        r=math.hypot(x,z)
        if not 300<=r<=1400 or not inside(x,z): continue
        no['looked']+=1
        if L.dw[z+HB,x+HB]<=29: no['water']+=1; continue
        if L.steep(x,z)>19: no['steep']+=1; continue
        if not see(x,z) or not land_seen(x,z): no['unseen']+=1; continue
        v=D[round((z+HB)/C),round((x+HB)/C)]
        if not np.isfinite(v): no['noway']+=1; continue
        t=np.hypot(L.T[:,0]-x,L.T[:,1]-z); n6=int((t<=60).sum()); ring=next(i for i,(a,b) in enumerate(RINGS) if r<=b); K.append((ring,n6<2,v/60-1.2*min(4,n6)-.4*min(8,int((t<=100).sum())),x,z))
P=[]
for ring,_,_,x,z in sorted(K):
    if all(math.hypot(x-u,z-v)>=150 for u,v in USED+[p['xz'] for p in P]):
        o=count(L,float(x),float(z),way(x,z),see); H=L.raw[z+HB-10:z+HB+11,x+HB-10:x+HB+11]; g=np.arange(-10,11); P.append(dict(ring=RINGS[ring][1],faces=round(math.degrees(math.atan2(-(H*g).sum(),-(H*g[:,None]).sum()))%360),easy=o['way_steep']<=20 and o['home_min']<=6 and o['way_water']==0 and o['trees60']>=2 and o['trees100']>=5 and o['late_dirs']<=3,**{q:o[q] for q in('xz','straight','home_m','home_min','home_up','way_steep','way_ice','way_water','steep25','water_m','trees60','trees100','tree_near','late_dirs','dirs_land')}))
json.dump(dict(seed=s,crash_scene_xz=[OX,OZ],edge_x=XE,edge_z=ZE,looked=no,places=P),open(a_[2],'w')); print(s,XE,ZE,no,{b:sum(p['ring']==b for p in P) for _,b in RINGS},flush=True)
