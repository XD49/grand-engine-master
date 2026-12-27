# The Lead's table (12-27): the wide "too soon" as built against the pair (slope over 10 degrees + share 0.87 + margin 15 % in the first 120 s, then 10 %, at least 15 s), on ALL fires with the mend. Nothing here is built.
# usage: pair.py <20 calm fires: roll_new_0.log roll_new_17.log> <wind: wide5_1.log wide5_2.log wide5_apart.log>. Dawn at ONE moment after the laying; words kept as the code keeps them (three states).
# The first two logs (b153983fe) have no "a stick burns" mark: the first 330 s stand for it. The others (18de41a87) carry the gate's own mark. The first 120 s count from the laying: no fire is fed later.
import re,sys,math
F={}
for i,f in enumerate(sys.argv[1:]):
    for l in open(f,encoding='utf-8',errors='replace'):
        m=re.search(r'TWO EACH (.*?)\|(\w+)\|([\d.]+)\|(.*)',l)
        if m: F.setdefault((i,m[1]),{}).update(lives=m[2]=='lives',end=float(m[3]),cs=[[float(x) for x in c.split(',')] for c in m[4].split() if re.match(r'^[\d.,-]+$',c)])
        m=re.search(r'TWO MOVES (.*?)\|.*?falls ([\d.]+) cm in a metre',l)
        if m: F.setdefault((i,m[1]),{})['slope']=math.degrees(math.atan(float(m[2])/100))
F={k:v for k,v in F.items() if v.get('cs')}
for v in F.values(): v['cs']=[c if len(c)!=4 else [c[0],c[1],c[1],c[1],c[1],c[2],c[3]] for c in v['cs']] # TWO_GAPS=two: the plain count, the one 30 cm apart, the mark
N=['calm 1','calm 2','wind 3','wind 6','wind 6, apart']; nm=lambda k:f"{N[k[0]]}: {re.sub('^wind [0-9], ','',k[1])}"
print(len(F),'fires;',sum(v['lives'] for v in F.values()),'lasted 40 min; the others:'); [print(f"  {nm(k)}: out at {v['end']:.0f} s, ground {v.get('slope',-1):.0f} deg") for k,v in F.items() if not v['lives']]
stick=lambda k,c: (c[6]>0.5) if len(c)>6 else c[0]<330
SH=lambda s:(lambda t,H:max(15,H*s)); P1510=lambda t,H:max(15,H*(.15 if t<120 else .10)); FLAT=lambda t,H:15
R=[('no guard, share 0.92, 15 s',.92,FLAT,lambda v:False),('AS BUILT: guard always, 0.92, 15 s',.92,FLAT,lambda v:True),('slope over 10 deg only, 0.92, 15 s',.92,FLAT,lambda v:v.get('slope',0)>10),
   ('share 0.87 + margin only, no guard',.87,P1510,lambda v:False),('THE PAIR: slope over 10, 0.87, margin',.87,P1510,lambda v:v.get('slope',0)>10),('guard always + 0.87 + margin',.87,P1510,lambda v:True)]
def run(D,share,mar,trig,G=None):
    n=wy=wn=un=0; wf={}; uf=set(); nf=set()
    for k,v in F.items():
        if G is not None and k[0] not in G: continue
        ok=v['lives'] or v['end']>=D; was='no'
        for c in v['cs']:
            H=D-c[0]
            if H<=0 or len(c)<2: continue
            n+=1; sure=c[1]*share; wide=c[5]*share if stick(k,c) and trig(v) else None; need=H+(0 if was=='yes' else mar(c[0],H))
            if sure>=need and (wide is None or wide>=need): s='yes'
            elif wide is not None and sure>=H+(mar(c[0],H) if was=='no' else 0): s='too'
            else: s='no'
            if s=='yes' and not ok: wy+=1; wf[k]=wf.get(k,0)+1
            if s=='no' and ok: wn+=1; nf.add(k)
            if s=='too': un+=1; uf.add(k)
            was=s
    return n,wy,wf,wn,len(nf),un,len(uf)
for G,g in ((None,'all fires'),((0,1),'the 20 calm fires (the rule was chosen on these)'),((2,3,4),'the NEW fires, in wind')):
    c=sum(1 for k in F if G is None or k[0] in G); print(f'\n{g}: {c}')
    for D in (400,550,600,1200,1800):
        print(f' dawn {D} s: wrong yes (fires) | wrong no (fires) | too soon (fires), of counts')
        for name,a,b,t in R: n,wy,wf,wn,nf,un,uf=run(D,a,b,t,G); print(f'   {name:40} {wy:4} ({len(wf)}) | {wn:4} ({nf}) | {un:4} ({uf})  of {n}')
print('\nevery dawn from 400 to 1800 s in steps of 25: wrong yes, by which fire')
for name,a,b,t in R:
    o={}
    for D in range(400,1801,25):
        for k,x in run(D,a,b,t)[2].items(): o.setdefault(k,[]).append((D,x))
    print(f'  {name}: '+('none' if not o else '; '.join(f"{nm(k)} (out {F[k]['end']:.0f} s): dawns {x[0][0]} to {x[-1][0]}, up to {max(y[1] for y in x)} counts" for k,x in o.items())))
