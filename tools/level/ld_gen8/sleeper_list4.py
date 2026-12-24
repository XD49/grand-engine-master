# LD-SLEEPER-LIST-4: list 3 and one more rule: no ground on place 1's straight line that he cannot walk without gear. python sleeper_list4.py <dump folder> <old list.txt> <out folder> seed...   (S = scratch folder with patch/M/raid.dll)
# 1. dry way at most 50 m longer than the straight line (dry = 8 m from open water: the page's 3 m and the 5 m my edges can be wrong; ice of 7.2 cm or more, what he needs with a full pack), 2. open water on the straight line is written down, 3. place 1: straight line 5 m clear of open water. Seed 1 is not touched.
# 4. place 1's straight line: at most 35 degrees along it and at most 39 degrees of ground under it. The game (MoveSettings.asset): walks up to 42 in loose snow (hands from 42, refused over 50); packed snow slides from 39 (33 x 50/42).
#    Seeds 14 and 21: a place 1 whose line is 20 m clear of open water, at most 50 m farther and 110 m nearer than the old one, if there is one.
# 5. a new place: 60 degrees away from the others seen from the crash if it can be, else 30, else any (a wish, not a rule).
#    LD-SLEEPER-LIST-5: TURN=30 in the environment makes it a rule: no two places of a seed nearer than that in direction.
#    PLACES='x,z;x,z;x,z' sets the three places by hand (LD-SLEEPER-LIST-5: seeds 8, 9 and 35, where no three are 30 degrees apart); every number and the game's check still run.
# The game takes the easy places first, so place 1 must be easy unless no place of the seed is.
import sys,json,os,re,math,subprocess,numpy as np; sys.path.insert(0,'tools/level/ld_gen8'); import dry1 as d
D_,LIST,OUT=sys.argv[1:4]; SEEDS=list(map(int,sys.argv[4:])); S=os.environ['S']; T={int(l.split()[0]):l.split() for l in open(LIST) if l[0].isdigit()}; SRC=open('tools/level/ld_gen8/sleeper_game2.py',encoding='utf8').read(); SRC=SRC[:SRC.index("ALL='all'")]
def game(s,x,z,lst):
    e=dict(os.environ,EDGE='5000',SCALE='0.75',SLEEPERS=lst,OX=str(x),OZ=str(z)); return subprocess.run(["C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data/DotNetSdk/dotnet.exe","exec",S+"/patch/M/raid.dll",".claude/worktrees/coder3-crash-watcher-460f05/GrandEngine/Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset",str(s),f"{OUT}/live{s}",str(x-600),str(z-600),"1200","1200"],env=e,capture_output=True,text=True).stdout
turn=lambda a,b:abs((math.degrees(math.atan2(*a)-math.atan2(*b))+180)%360-180); TURN=float(os.environ.get('TURN',0)); TRS=[v for v in(60,30,0) if v>=TURN]
for s in SEEDS:
    t=T[s]; cx,cz=float(t[1]),float(t[2]); os.environ['OXZ']=f'{cx},{cz}'; g={}; sys.argv=['x',D_,'',str(s)]; exec(SRC,g); G=d.ground(f'{D_}/live{s}_0.bin'); H=G['h']; GR=np.degrees(np.arctan(np.hypot(*np.gradient(H)))); CLEAR=20 if s in(14,21) else 5; OK=G['ok']=G['walk']&((d.edt(~G['open'])>=8) if G['open'].any() else True)&(~G['ice']|(G['cm']>=7.2)); OK[592:609,592:609]|=~G['open'][592:609,592:609]; _,pB=d.solve(H,G['ok'],0)
    def facts(x,z):
        l=d.facts(G,np.array([[0,0],[x,z]])); sl=int(np.ceil(d.at(GR,*d.sample(np.array([[0.,0.],[x,z]]))[1:]).max())); w=d.way(pB,x,z); n=None if w is None else d.facts(G,d.pull(H,G['ok'],w))['m']; return dict(up=round(float(d.at(G['raw'],x,z)[0]-d.at(G['raw'],0,0)[0]),1),line=l['m'],line_open=l['open_m'],line_from_to=l['open_from_to'],line_near=l['to_open_m'],line_steep=l['steepest'],line_ice=l['ice_m'],line_ice_cm=l['ice_thinnest_cm'],line_ground=sl,longer=None if n is None else n-l['m'])
    ok1=lambda p:p['longer'] is not None and p['longer']<=50; dry=lambda p:p['line_open']==0 and p['line_near']>=CLEAR; flat=lambda p:p['line_steep']<=35 and p['line_ground']<=39; low=lambda p:p['up']<=20; same=lambda p:CLEAR==5 or -110<=p['line']-P0[0]['line']<=50
    P0=[dict(was=k+1,xz=[float(t[3+k*6]),float(t[4+k*6])],row=t[3+k*6:9+k*6],easy=t[6+k*6]=='1',**facts(float(t[3+k*6]),float(t[4+k*6]))) for k in range(3)]; g['BAD']=[]; g['USED']=[]
    def new(keep,first):
        fit=lambda p:dry(p) and flat(p) and same(p); tiers=[lambda p:p['easy'] and fit(p) and low(p),lambda p:p['easy'] and fit(p),lambda p:fit(p) and low(p),fit] if first else [lambda p:p['easy'],lambda p:True] if not keep or keep[0]['easy'] else [lambda p:p['easy'] and dry(p) and flat(p),lambda p:not p['easy']]   # beside a place 1 that is not easy, another easy one would be taken first by the game
        if first and any(p['easy'] for p in keep): tiers=tiers[:2]
        C=[]; seen=set()
        for lo,hi,need in((300,460,2),(300,540,2),(300,540,1),(300,540,0)):
            for r in g['search'](lo,hi,need)[0]:
                if (r[1],r[2]) in seen: continue
                seen.add((r[1],r[2])); C.append(r)
        F={}
        TG=[(tr,ti,ga) for ti in tiers for tr in TRS for ga in(250,150)] if first else [(tr,ti,ga) for tr in TRS for ti in tiers for ga in(250,150)]
        for tr,tier,gap in TG:
            if 1:
                for r in C:
                    if any(turn((r[1],r[2]),q['xz'])<tr for q in keep) or any(math.hypot(r[1]-q['xz'][0],r[2]-q['xz'][1])<gap for q in keep) or any(math.hypot(r[1]-u,r[2]-v)<=30 for u,v in g['BAD']): continue
                    k=(r[1],r[2])
                    if k not in F: F[k]=dict(was=0,xz=r[3]['xz'],easy=g['easy'](r[3]),o=r[3],**facts(*r[3]['xz']))
                    if ok1(F[k]) and tier(F[k]): return F[k]
        return None
    def row(p):
        if 'row' in p: return p['row']
        o=p['o']; x,z=o['xz']; i,j=round(x+600),round(z+600); w=g['L'].raw[j-10:j+11,i-10:i+11]; q=np.arange(-10,11); return [f'{x:.1f}',f'{z:.1f}',str(round(math.degrees(math.atan2(-(w*q).sum(),-(w*q[:,None]).sum()))%360)),str(int(p['easy'])),str(o['way_steep']),str(o['way_ice'])]
    for go in range(12):
        P=list(P0); note=[]
        if s!=1:
            drop=[p['was'] for p in P if not ok1(p)]; P=[p for p in P if ok1(p)]
            if drop: note.append(f'too long a way round: old {drop}')
            anye=any(p['easy'] for p in P); good=[p for p in P if dry(p) and (p['easy'] or not anye)]; good=[p for p in good if flat(p) and same(p)]; head=P0[0] if P0[0] in good else None
            if head is None and good:
                head=sorted(good,key=lambda p:not low(p))[0]
            if head is None:
                rest=[p for p in P if p['was']!=1]; h=new(rest,True)
                if not h:   # nothing fits beside the old places: choose freely, then keep the old ones that are 150 m away
                    h=new([],True); rest=[p for p in rest if h and math.dist(p['xz'],h['xz'])>=150 and (h['easy'] or not p['easy'])]
                if h: P=rest; head=h; note.append('new place 1')
                else: note.append('NO PLACE 1 FOUND: kept'); head=P[0]
            elif head['was']!=1: note.append(f"old {head['was']} is now place 1")
            if head: P=[head]+[p for p in P if p is not head]
            q=[]
            for p in P:
                if all(turn(p['xz'],a['xz'])>=TURN for a in q): q.append(p)
                else: note.append(f"place {p['was']} dropped: direction")
            P=q
            while len(P)<3:
                q=new(P,False)
                if not q: note.append('ONLY %d'%len(P)); break
                P.append(q); note.append(f'new place {len(P)}')
            if head and not head['easy']:
                e=[p for p in P if p['easy'] and dry(p) and flat(p)]
                if e: P=e[:1]+[p for p in P if p is not e[0]]; note.append('the easy one goes first')
        if os.environ.get('PLACES'):
            C={(r[1],r[2]):r[3] for lo,hi,need in((300,460,2),(300,540,2),(300,540,1),(300,540,0)) for r in g['search'](lo,hi,need)[0]}; P=[]; note=['places set by hand']
            for q in os.environ['PLACES'].split(';'):
                x,z=map(float,q.split(',')); o=next((p for p in P0 if p['xz']==[x,z]),None); P.append(o or dict(was=0,xz=[x,z],easy=bool(g['easy'](C[(x,z)])),o=C[(x,z)],**facts(x,z)))
        f=f'{OUT}/list{s}.txt'; open(f,'w',newline='\n').write(' '.join(t[:3]+sum([row(p) for p in P],[]))+'\n'); l=game(s,int(cx),int(cz),f); no=re.findall(r'SEEN (\S+) (\S+) .*False',l)
        if not no: break
        g['BAD']+=[(float(a),float(b)) for a,b in no]
    chk=dict(listed=l.count('as listed'),moved=l.count('moved'),fail=l.count('LEFT'),near=l.count('TOO NEAR'),unseen=len(no)); R=dict(seed=s,crash_scene_xz=[cx,cz],note=note,check=chk,places=[dict({k:v for k,v in p.items() if k not in('o','row')},row=row(p)) for p in P]); json.dump(R,open(f'{OUT}/res{s}.json','w')); print(s,note,chk,[(p['xz'],'E' if p['easy'] else '-',p['up'],p['line_open'],p['line_near'],p['line_steep'],p['line_ground'],p['line_ice'],p['line_ice_cm'],p['longer']) for p in P],flush=True)
